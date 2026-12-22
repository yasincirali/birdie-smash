# Ayak bileği anatomisi (2026-12-22, yasin: "Ayakkabılar el ayak bilekleri ... anatomiye uygun olmalı"; bilek_onar.py'nin ayak karşılığı).
#   python3 -I ayak_onar.py <giris.fbx> <cikis.fbx> <rapor.json> <MODEL_clips.json>
# Ölçüm: ayak kliplerde hep yere paralel ve klibin başındaki yöne bakıyordu. Gövde dönünce (backhand arka saha) ayak baldıra göre 160° ters
# kalıyor, baldır arkaya yatınca (koşu, sıçrama, hamlenin arka ayağı) burun dize 86° yaklaşıyordu. Onarım yalnız ayak kemiğinin dönüşünde:
#   burgu (baldır ekseni çevresinde) ±30, yana ±25, burun aşağı 50, burun yukarı 36 derece (basan ayakta AAOS üst ucu); boşta duruşun 27 derecesi hiç değişmez, dolap ayakkabısı o karede ölçülüyor; sınıra yumuşak yaklaşır.
# Yer kuralı önce gelir: burun yere giriyorsa ayak, tabanı yere değecek kadar geri yatar. Ayak bileğinin yeri, diz, kalça, kol, raket ve
# klip süreleri değişmez; Unity'deki ayak kilidi bileğin yerini kullandığı için etkilenmez.
import sys, os, json, math, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
from mathutils import Matrix, Quaternion, Vector
BURGU, YAN, ASAGI, YUKARI = 30., 25., 50., 36.
def yumusak(x, a, b, m=8.):
    """[a, b] aralığına yumuşak sıkıştırma: kenara m kala bükülür, sınırı aşmaz"""
    if x > b - m: return b - m * math.exp(-(x - b + m) / m)
    if x < a + m: return a + m * math.exp((x - a - m) / m)
    return x
def ayrik(D, u):
    """D = T(u ekseni) · S; döner: burgu açısı (rad), salınım vektörü (rad)"""
    q = D.to_quaternion(); q = q if q.w >= 0 else -q; p = Vector((q.x, q.y, q.z)).dot(u); T = Quaternion((q.w, *(u * p))); T.normalize(); S = T.inverted() @ q; S = S if S.w >= 0 else -S; ax, an = S.to_axis_angle(); return 2 * math.atan2(p, q.w), Vector(ax) * an
if __name__ == '__main__':
    src, out, rap, cj = sys.argv[1:5]; bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; f0, f1 = int(act.frame_range[0]), int(act.frame_range[1]); A.data.pose_position = 'REST'; bpy.context.view_layer.update(); KEM = [b.name for b in A.data.bones]; M = A.matrix_world.to_3x3().normalized(); Mt = A.matrix_world.copy(); ol = A.matrix_world.to_scale().x
    g = Ag.oku(bpy.data.objects['ayk_klasik__ayakkabi'], KEM); z0 = g.V[:, 2].min(); K0 = {}; TAB = {}; clips = json.load(open(cj))['clips']; gizli = [o for o in sc.objects if o.type == 'MESH']
    for s in 'lr':
        for b in ('calf_', 'foot_'): K0[b + s] = M @ A.data.bones[b + s].matrix_local.to_3x3().normalized()
        F = np.array(Mt @ A.data.bones['foot_' + s].head_local); w = g.W[:, [KEM.index('foot_' + s), KEM.index('ball_' + s)]].sum(1) > .5; v = g.V[w & (g.V[:, 2] < z0 + .02)]; v = v[np.unique((v[:, :2] / .012).round().astype(int), axis=0, return_index=True)[1]]; TAB[s] = v - F
    u0 = {s: (Mt @ A.data.bones['foot_' + s].head_local - Mt @ A.data.bones['calf_' + s].head_local).normalized() for s in 'lr'}
    A.data.pose_position = 'POSE'; P = A.pose.bones; Q = {s: [] for s in 'lr'}
    for o in gizli: o.hide_viewport = True
    for f in range(f0, f1 + 1):
        sc.frame_set(f)
        for s in 'lr': Q[s].append((P['foot_' + s].rotation_quaternion.copy(), M @ P['calf_' + s].matrix.to_3x3().normalized(), M @ P['foot_' + s].matrix.to_3x3().normalized(), (Mt @ P['foot_' + s].head).z))
    z0 = min(z + (np.array(Rf @ K0['foot_' + s].inverted())[2] @ TAB[s].T).min() for c in clips for f in range(c['first'], c['last'] + 1) for s in 'lr' for _, _, Rf, z in (Q[s][f - f0],))   # yer: kliplerde basan tabanın yüksekliği (bağlama pozundan ~3 cm yukarıda)
    R = {'klip': {}, 'en_cok_once': {}, 'en_cok_sonra': {}}; YENI = {s: {} for s in 'lr'}
    for c in clips:
        for s in 'lr':
            N = range(c['first'], c['last'] + 1); C0i, F0i = K0['calf_' + s].inverted(), K0['foot_' + s].inverted(); L = []; u = -u0[s]
            for f in N: _, Rc, Rf, z = Q[s][f - f0]; Rc = Rc @ C0i; Rf = Rf @ F0i; t, S = ayrik(Rc.inverted() @ Rf, u); L.append([Rc, Rf, z, t, S])
            i0 = min(range(len(L)), key=lambda i: abs(L[i][3]))   # burgu ±180'de işaret değiştirmesin: en küçük kareden iki yana açılır
            for d in (1, -1):
                i = i0 + d
                while 0 <= i < len(L): L[i][3] = L[i - d][3] + (L[i][3] - L[i - d][3] + math.pi) % (2 * math.pi) - math.pi; i += d
            y = lambda R_: math.atan2(-(R_ @ Vector((0, 1, 0))).x, (R_ @ Vector((0, 1, 0))).y); T = TAB[s].T; enaz = lambda R_, z: z + (np.array(R_)[2] @ T).min()
            def yer(qa, Rf, z):
                """burun yere giriyorsa: yönü qa, eğimi klipteki gibi olan duruşa doğru, taban yere değene kadar"""
                Rn = qa.to_matrix(); duz = Matrix.Rotation(y(Rn) - y(Rf), 3, 'Z') @ Rf; alt = min(z0 - .001, enaz(duz, z)); qb = duz.to_quaternion(); k0, k1 = 0., 1.
                if qa.dot(qb) < 0: qb = -qb
                if enaz(Rn, z) >= alt: return qa
                for _ in range(12):
                    k = (k0 + k1) / 2
                    if enaz(qa.slerp(qb, k).to_matrix(), z) < alt: k0 = k
                    else: k1 = k
                return qa.slerp(qb, k1)
            derece = lambda t, S: (math.degrees(t), math.degrees(S.x), math.degrees(S.y)); as_ = lambda x: max(abs(x[0]) - BURGU, x[1] - YUKARI, -ASAGI - x[1], abs(x[2]) - YAN, 0); top0 = top1 = 0; ya = []
            for Rc, Rf, z, t, S in L:
                a = derece(t, S); Sv = Vector((math.radians(yumusak(a[1], -ASAGI, YUKARI)), math.radians(yumusak(a[2], -YAN, YAN)), S.z)); ya.append(yer((Rc @ Matrix.Rotation(math.radians(yumusak(a[0], -BURGU, BURGU)), 3, u) @ (Matrix.Rotation(Sv.length, 3, Sv.normalized()) if Sv.length > 1e-6 else Matrix.Identity(3))).to_quaternion(), Rf, z))
                if len(ya) > 1 and ya[-1].dot(ya[-2]) < 0: ya[-1] = -ya[-1]
            # zamanda yumuşatma: yalnız düzeltilen kareler çevresinde, dönüş birkaç kareye yayılır (döngü kliplerinde uçlar birbirine bağlanır)
            n = len(ya); don = [min(1., math.degrees(ya[i].rotation_difference(L[i][1].to_quaternion()).angle) / 6) for i in range(n)]; don = [d if d < 1.0001 else 1 for d in don]; dongu = n > 6 and abs(L[0][1].to_quaternion().dot(L[-1][1].to_quaternion())) > .9995 and abs(L[0][0].to_quaternion().dot(L[-1][0].to_quaternion())) > .9995; yb = []
            for i in range(n):
                q = Quaternion((0, 0, 0, 0)); ks = max(don[max(0, i - 3):i + 4])
                for j in range(-5, 6):
                    e = (i + j) % (n - 1) if dongu else i + j
                    if 0 <= e < n: r_ = ya[e]; q = q + r_ * (math.exp(-j * j / 6.) * (1 if r_.dot(ya[i]) >= 0 else -1))
                q.normalize(); yb.append(yer(ya[i].slerp(q, ks), L[i][1], L[i][2]))
            ya = yb
            for f, q, (Rc, Rf, z, t, S) in zip(N, ya, L):
                a, a1 = derece(t, S), derece(*ayrik(Rc.inverted() @ q.to_matrix(), u)); top0 = max(top0, as_(a)); top1 = max(top1, as_(a1))
                for ad, x in (('en_cok_once', a), ('en_cok_sonra', a1)):
                    for m, v in zip(('burgu', 'burun_yukari', 'yan'), x):
                        v = v if m == 'burun_yukari' else abs(v)
                        if v > R[ad].get(m, (-999,))[0]: R[ad][m] = (round(v, 1), c['name'], s, f - c['first'])
            for i, f in enumerate(N): YENI[s][f] = ya[i]
            R['klip'].setdefault(c['name'], {})[s] = [round(top0, 1), round(top1, 1), round(max([math.degrees(ya[i].rotation_difference(ya[i - 1]).angle) for i in range(1, len(ya))] or [0]), 1), round(max([math.degrees(L[i][1].to_quaternion().rotation_difference(L[i - 1][1].to_quaternion()).angle) for i in range(1, len(L))] or [0]), 1)]
    onc = {}
    for f in range(f0, f1 + 1):
        sc.frame_set(f)
        for s in 'lr':
            b = P['foot_' + s]
            if f in YENI[s]: m = (M.inverted() @ YENI[s][f].to_matrix() @ K0['foot_' + s]).to_4x4(); m.translation = b.head; b.matrix = m; q = b.rotation_quaternion.copy()
            else: q = Q[s][f - f0][0]
            if s in onc and q.dot(onc[s]) < 0: q = -q
            onc[s] = q; b.rotation_quaternion = q; b.keyframe_insert('rotation_quaternion', frame=f)
    for o in gizli: o.hide_viewport = False
    sc.frame_start, sc.frame_end = f0, f1; bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', json.dumps({k: R[k] for k in ('en_cok_once', 'en_cok_sonra')})); print('KLIP', {k: v for k, v in R['klip'].items() if max(v['l'][0], v['r'][0]) > 15})
