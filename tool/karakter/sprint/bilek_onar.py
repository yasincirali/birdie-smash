# Bilek anatomisi onarımı (2026-12-21, yasin: "fiziklere eklemlere özellikle dikkat et el bileği de aynı şekilde insan anatomisi
# dışına çıkılmamalı"). Kullanım (bpy 5.x):
#   BS_MODEL=oyuncak python3 -I bilek_onar.py <giris.fbx> <cikis.fbx> <rapor.json> <Resources/karakter/MODEL_clips.json>
# Ölçüm: sağ bilek 47 klibin çoğunda insan sınırını aşıyordu (en çok ~90°: üstten vuruşlarda raket ön kolla aynı doğrultuda,
# bu tutuşla ancak kırık bilekle olur). Onarım: 1) dirsek omuz-bilek ekseni çevresinde en çok ±30° katı döner (kol katı
# döner, dirsek menteşesi ve açısı aynı kalır); açı kare kare aranır, klip içinde zamanda yumuşatılır. 2) Kalan aşımda kol
# klipteki gibi kalır, el bilekten koninin kenarına en küçük açıyla döner: raket vuruşta öne/yana 0-40° yatar (gerçek
# üstten vuruştaki gibi). Kolu kaydırıp raketi sabit tutan yol denendi: dirsek yüze iniyor ve bazı karelerde ters
# bükülüyordu, bırakıldı. Kol kemikleri önce her kareye anahtarlanır (seyrek anahtarda yeni anahtar komşu klibi bükmesin).
# Sınırlar (AAOS): bükme 80, geri bükme 70, başparmak yanı 20, serçe yanı 30. Oyunda uzanma katmanı raket başını yine
# temas noktasına götürür; Unity PlayerView.BilekAnatomi aynı sınırları her karede uygular.
import sys, os, json, math, bpy, mathutils
from mathutils import Vector, Matrix, Quaternion
src, out, rap, klipjs = sys.argv[1:5]
KLIP = [(c['first'], c['last']) for c in json.load(open(klipjs))['clips']]
BX, BY, BZ, BR = json.load(open(os.path.join(os.path.dirname(klipjs), 'carpisma.json'))).get(os.environ.get('BS_MODEL', 'oyuncak'), {}).get('bas', [0, 0, 0, 0])
FLEX, EXT, RAD, ULN = 80.0, 70.0, 20.0, 30.0          # AAOS: fleksiyon 80, ekstansiyon 70, radyal 20, ulnar 30
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; P = A.pose.bones
f0, f1 = int(act.frame_range[0]), int(act.frame_range[1])
def hand_frame(s):
    W = P['hand_' + s].head.copy(); dh = (P['middle_01_' + s].head - W).normalized()
    k = P['index_01_' + s].head - P['pinky_01_' + s].head; k = (k - dh * k.dot(dh)).normalized(); n = dh.cross(k)
    c = P['middle_03_' + s].head - P['middle_01_' + s].head; c = c - dh * c.dot(dh)
    if c.dot(n) < 0: n = -n
    return W, dh, k, n
def acilar(df, dh, k, n):
    x, y, z = df.dot(k), df.dot(n), df.dot(dh)
    return math.degrees(math.atan2(-y, z)), math.degrees(math.atan2(-x, z))   # fleksiyon (+avuca), radyal (+)
def asim(fl, rd):
    return max(0, fl - FLEX) + max(0, -fl - EXT) + max(0, rd - RAD) + max(0, -rd - ULN)
def hizala(a0, n0, a1, n1):
    def baz(a, n):
        a = a.normalized(); n = (n - a * n.dot(a)).normalized(); return Matrix((a, n, a.cross(n))).transposed()
    return baz(a1, n1) @ baz(a0, n0).inverted()
def burgu(RL, RH, b=None):
    # salınım-burgu ayrışımı: ön kol ekseni el eksenine en kısa dönüşle getirilir, kalan dönüş el ekseni çevresindeki burgudur
    bl = RL.col[1].normalized(); bh = RH.col[1].normalized(); q = bl.rotation_difference(bh)
    x1 = q @ RL.col[0]; x2 = RH.col[0].copy()
    x1 = (x1 - bh * x1.dot(bh)).normalized(); x2 = (x2 - bh * x2.dot(bh)).normalized()
    return math.degrees(math.atan2(x1.cross(x2).dot(bh), x1.dot(x2)))
# ön kol burgusu (pronasyon/supinasyon) sınırı: orijinal kliplerin toplam aralığı (anatomik aralık ~160-170°)
TW = {}; KOL = ('upperarm_r', 'lowerarm_r', 'hand_r', 'upperarm_l', 'lowerarm_l', 'hand_l'); QS = {b: [] for b in KOL}
for f in range(f0, f1 + 1):
    sc.frame_set(f)
    for b in KOL: QS[b].append(P[b].rotation_quaternion.copy())
    for s in 'rl':
        la, ha = P['lowerarm_' + s], P['hand_' + s]; b = (ha.head - la.head).normalized()
        t = burgu(la.matrix.to_3x3().normalized(), ha.matrix.to_3x3().normalized(), b)
        lo, hi = TW.get(s, (999, -999)); TW[s] = (min(lo, t), max(hi, t))
print('BURGU', TW)
# dirsek menteşe ekseni (üst kolun yerel çerçevesinde): bükülü karelerin ortalaması
HREF = {}
for f in range(f0, f1 + 1, 3):
    sc.frame_set(f)
    for s in 'rl':
        ua, la, ha = P['upperarm_' + s], P['lowerarm_' + s], P['hand_' + s]
        a = (la.head - ua.head).normalized(); b = (ha.head - la.head).normalized(); c = a.cross(b)
        if math.degrees(math.asin(min(1.0, c.length))) > 40 and a.dot(b) < 0.9:
            HREF.setdefault(s, Vector((0, 0, 0))); HREF[s] += ua.matrix.to_3x3().normalized().transposed() @ c.normalized()
HREF = {s: v.normalized() for s, v in HREF.items()}
print('HREF', {s: tuple(round(x, 2) for x in v) for s, v in HREF.items()})
# seyrek anahtarlar: yeni bir anahtar komşu klibin ara karelerini bükmesin diye kol kemiklerini her kareye anahtarla
for b in KOL:
    for i, q in enumerate(QS[b]):
        P[b].rotation_quaternion = q; P[b].keyframe_insert('rotation_quaternion', frame=f0 + i)
for fc in act.fcurves if hasattr(act, 'fcurves') else []:
    pass
def burgu_asim(t, s):
    lo, hi = TW[s]; return max(0, lo - t) + max(0, t - hi)
oncekiD = {}
# gövde elipsi (dirsek gövdeye girmesin): leğen-spine_03 arası, yatay kesit
R = {'kare': 0, 'duzeltilen': {}, 'el_kaydi_max': {}, 'once_max': {}, 'sonra_max': {}}
oncekiQ = {}
def kur(s):
    ua, la, ha = P['upperarm_' + s], P['lowerarm_' + s], P['hand_' + s]
    S, E0 = ua.head.copy(), la.head.copy(); W, dh, k, n = hand_frame(s)
    Lu, Lf = (E0 - S).length, (W - E0).length
    D = (W - S).length; u = (W - S) / D; a = (Lu * Lu - Lf * Lf + D * D) / (2 * D); rho = math.sqrt(max(0, Lu * Lu - a * a)); C = S + u * a
    e1 = (E0 - C); e1 = (e1 - u * e1.dot(u)).normalized(); e2 = u.cross(e1)
    return ua, la, ha, S, E0, W, dh, k, n, Lu, Lf, C, e1, e2, rho
def bas_kure():
    hd, nk = P['head'].head, P['neck_01'].head; u = hd - nk; L = u.length; u = u / L
    sv = P['clavicle_r'].head - P['clavicle_l'].head; sv = (sv - u * sv.dot(u)).normalized(); fw = u.cross(sv)
    return hd + (sv * BX + u * BY + fw * BZ) * L, BR * L, L
def bas_gir(Sx, Ex, Wx, kure):
    C0, R0, L = kure; m = 0.0
    for a, b in ((Sx, Ex), (Ex, Wx)):
        for i in range(9):
            p = a + (b - a) * (i / 8); m = max(m, R0 - (p - C0).length)
    return m / L
DD = {'r': {}, 'l': {}}
for f in range(f0, f1 + 1):
    sc.frame_set(f)
    for s in 'rl':
        ua, la, ha, S, E0, W, dh, k, n, Lu, Lf, C, e1, e2, rho = kur(s)
        if asim(*acilar((W - E0).normalized(), dh, k, n)) <= 0.5: DD[s][f] = 0; continue
        pel = P['pelvis'].head; sp3 = P['spine_03'].head; ax = (sp3 - pel).normalized()
        Lm3 = la.matrix.to_3x3().normalized(); Hm3 = ha.matrix.to_3x3().normalized(); nArm0 = (E0 - S).cross(W - E0); best = None
        kure = bas_kure(); g0 = bas_gir(S, E0, W, kure)
        for d in range(-30, 31, 2):
            t = math.radians(d); E = C + (e1 * math.cos(t) + e2 * math.sin(t)) * rho; df = (W - E).normalized()
            v = asim(*acilar(df, dh, k, n)); q = E - pel; h = q.dot(ax); r = (q - ax * h).length
            govde = 3.0 if (-.05 < h < (sp3 - pel).length + .05 and r < .17) else 0.0
            nArm = (E - S).cross(W - E); bt = 0.0
            if nArm0.length > 1e-6 and nArm.length > 1e-6:
                bt = burgu_asim(burgu(hizala(W - E0, nArm0, W - E, nArm) @ Lm3, Hm3, df), s)
            cost = v * 10 + abs(d) / 30 + govde * 100 + max(0.0, bas_gir(S, E, W, kure) - g0) * 2000
            if best is None or cost < best[0]: best = (cost, d)
        DD[s][f] = best[1]
# zamanda yumuşat (klip sınırlarında durur): ani dirsek sıçramaları olmasın
import statistics
def yumusat(seq):
    m = [statistics.median(seq[max(0, i - 2):i + 3]) for i in range(len(seq))]
    g = [math.exp(-x * x / 8.0) for x in range(-4, 5)]; o = []
    for i in range(len(m)):
        sw = sv = 0.0
        for j, w in zip(range(i - 4, i + 5), g):
            if 0 <= j < len(m): sw += w; sv += w * m[j]
        o.append(sv / sw)
    return o
for s in 'rl':
    for a0, a1 in KLIP:
        fr = [f for f in range(a0, a1 + 1) if f in DD[s]]
        for f, v in zip(fr, yumusat([DD[s][f] for f in fr])): DD[s][f] = v
def kok(Rm, eksen_eski, eksen_yeni):
    return eksen_eski.rotation_difference(eksen_yeni).to_matrix() @ Rm
for f in range(f0, f1 + 1):
    sc.frame_set(f)
    for s in 'rl':
        ua, la, ha, S, E0, W, dh, k, n, Lu, Lf, C, e1, e2, rho = kur(s)
        a0 = asim(*acilar((W - E0).normalized(), dh, k, n)); R['once_max'][s] = max(R['once_max'].get(s, 0), a0)
        d = DD[s].get(f, 0)
        if a0 <= 0.5 and abs(d) <= 0.05: continue
        Um3 = ua.matrix.to_3x3().normalized(); Lm3 = la.matrix.to_3x3().normalized(); Hm = ha.matrix.copy(); Hm3 = Hm.to_3x3().normalized()
        tw0 = burgu(Lm3, Hm3)
        u = (W - S).normalized(); Rsw = Quaternion(u, math.radians(d)).to_matrix()
        E = S + Rsw @ (E0 - S)            # dirsek omuz-bilek ekseni çevresinde döner (kol katı döner, menteşe korunur)
        Us = Rsw @ Um3; Ls = Rsw @ Lm3
        df = (W - E).normalized(); fl, rd = acilar(df, dh, k, n); W2 = W.copy(); Eb = E.copy(); U3 = Us.copy(); elDon = None
        if asim(fl, rd) > 0.01:   # kalan aşım: kol yerinde, el bilekten koninin kenarına döner (raket öne/yana biraz yatar)
            tf = math.radians(max(-EXT, min(FLEX, fl))); tr = math.radians(max(-ULN, min(RAD, rd)))
            v_h = Vector((-math.tan(tr), -math.tan(tf), 1.0)).normalized(); dc = (k * v_h.x + n * v_h.y + dh * v_h.z).normalized()
            elDon = dc.rotation_difference(df)
            R['el_dondu'] = R.get('el_dondu', 0) + 1; R['el_dondu_max'] = max(R.get('el_dondu_max', 0), math.degrees(elDon.angle))
        L0 = U3 @ Um3.transposed() @ Lm3   # dirsekteki yerel ilişki korunur, sonra ön kol yeni yönüne salınır
        Lh = kok(L0, L0 @ (Lm3.transposed() @ (W - E0).normalized()), W2 - E)
        U = U3.to_4x4(); U.translation = S; ua.matrix = U; bpy.context.view_layer.update()
        # ön kol burgusu: dirsek dönüşünün getirdiği burgu dirsek ile bilek arasında yarı yarıya paylaşılır (radius dönüşü gibi)
        if elDon is not None: Hm3 = elDon.to_matrix() @ Hm3; tw0 = burgu(Lm3, Hm3)
        tA = burgu(Lh, Hm3); fark = (tw0 - tA + 180) % 360 - 180; hedef = tA + fark / 2
        L3 = Lh
        for _ in range(4):
            dl = (burgu(L3, Hm3) - hedef + 180) % 360 - 180
            if abs(dl) < 0.01: break
            L3t = Quaternion((W2 - E).normalized(), math.radians(dl)).to_matrix() @ L3
            if abs((burgu(L3t, Hm3) - hedef + 180) % 360 - 180) > abs(dl): L3t = Quaternion((W2 - E).normalized(), math.radians(-dl)).to_matrix() @ L3
            L3 = L3t
        L4 = L3.to_4x4(); L4.translation = la.head; la.matrix = L4; bpy.context.view_layer.update()
        Hy = Hm3
        H4 = Hy.to_4x4(); H4.translation = ha.head; ha.matrix = H4; bpy.context.view_layer.update()
        Wn, dhn, kn, nn = hand_frame(s); kal = asim(*acilar((Wn - la.head).normalized(), dhn, kn, nn))
        R['sonra_max'][s] = max(R['sonra_max'].get(s, 0), kal); R['el_kaydi_max'][s] = max(R['el_kaydi_max'].get(s, 0), (Wn - W).length)
        R['duzeltilen'][s] = R['duzeltilen'].get(s, 0) + 1
        for b in (ua, la, ha):
            q = b.rotation_quaternion.copy(); p = oncekiQ.get(b.name)
            if p is not None and q.dot(p) < 0: q.negate(); b.rotation_quaternion = q
            b.keyframe_insert('rotation_quaternion', frame=f)
    for b in KOL: oncekiQ[b] = P[b].rotation_quaternion.copy()
    R['kare'] += 1
sc.frame_start, sc.frame_end = f0, f1
bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
    apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
json.dump(R, open(rap, 'w'), indent=1); print('BITTI', json.dumps(R))
