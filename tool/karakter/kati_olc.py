# Sevinçte katı cisim tablosu (2026-12-28, yasin: "maç sonu sevincinde raket skinler ve oyuncunun vücudu katı obje olarak görmeliyiz.
# Zemin file vb aralarında geçiş olmamalı"). carpisma.json'daki küre ve elipsler kaba kalıyordu (kediyle Tüycük'te el 5-20 cm içeride);
# burada her modelin gerçek yüzeyi okunur. Çıktı Resources/karakter/kati.bytes, okuyan Core/Kati.cs, kullanan Game/PlayerViewKati.cs.
# Bütün uzunluklar L = |baş − boyun| (eklem arası), idle'ın ilk karesi, çerçeve carpisma_olc.py ile aynı: s sağ, u yukarı, f ön.
#   baş    : merkez (carpisma.json "bas"), PO × AZ yönde yüzey uzaklığı (kulak dahil; saç, şapka ve yüz eşyası oyunda eklenir)
#   gövde  : 7 kesit (leğenin altı, 5 eklem, boynun üstü), aralarda ARA satır; her satırda GA yönde yüzey uzaklığı
#   kol    : üst kol ve ön kol yarıçapı, elin iki küresi (merkez bilekten) · bacak: uyluk, baldır yarıçapı · ayak: tabanın uç noktaları
#   python3 -I tool/karakter/kati_olc.py      (depo kökünden, bpy 5.x + numpy)
import bpy, json, os, struct
import numpy as np
D = os.path.dirname(os.path.abspath(__file__)); R = os.path.join(D, '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter')
PO, AZ, GA, ARA, UC = 13, 24, 16, 3, 16
KES = ['pelvis', 'spine_01', 'spine_02', 'spine_03', 'neck_01']; CA = json.load(open(os.path.join(R, 'carpisma.json')))
GOVDE = KES + ['clavicle_l', 'clavicle_r']
def isin(o, d, A, E1, E2):
    """o'dan d yönlerine ışınların üçgenlerle en uzak kesişimi (yoksa 0)."""
    r = np.zeros(len(d))
    for i, v in enumerate(d):
        h = np.cross(v, E2); a = (E1 * h).sum(1); ok = np.abs(a) > 1e-12; f = np.where(ok, 1 / np.where(ok, a, 1), 0); s = o - A
        u = f * (s * h).sum(1); q = np.cross(s, E1); w = f * (q @ v); t = f * (E2 * q).sum(1); m = ok & (u >= -1e-4) & (w >= -1e-4) & (u + w <= 1.0001) & (t > 0)
        if m.any(): r[i] = t[m].max()
    return r
def doldur(g):
    """Kolun ya da boynun açıklığına denk gelen yön: komşu yönlerin ara değeri."""
    n = len(g); dolu = np.where(g > 0)[0]
    return g if len(dolu) in (0, n) else np.interp(np.arange(n), np.r_[dolu - n, dolu, dolu + n], np.r_[g[dolu], g[dolu], g[dolu]])
cikti = []
for dosya in sorted(os.listdir(R)):
    ad = dosya[:-4]
    if not dosya.endswith('.fbx') or ad not in CA: continue
    bpy.ops.wm.read_homefile(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.join(R, dosya)); bpy.context.scene.frame_set(1); dg = bpy.context.evaluated_depsgraph_get()
    arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]; J = lambda n: np.array(arm.matrix_world @ arm.pose.bones[n].head)
    hd, nk = J('head'), J('neck_01'); u = hd - nk; L = np.linalg.norm(u); u /= L; s = J('clavicle_r') - J('clavicle_l'); s -= u * s.dot(u); s /= np.linalg.norm(s); f = np.cross(u, s); Q = np.stack([s, u, f])
    Y = lambda p: (np.asarray(p) - hd) @ Q.T / L   # baş eklemine göre L çerçevesi
    V, B, T, AD, SC = [], [], [], [], []
    for o in bpy.data.objects:
        if o.type != 'MESH' or not o.vertex_groups or o.name.startswith(('raket', 'Cone', 'Sphere')) or '__isaret' in o.name or o.name.endswith(('__bant', '__bilek')) or (o.name.startswith('ayk_') and 'klasik' not in o.name): continue
        g = {x.index: x.name for x in o.vertex_groups}; e = o.evaluated_get(dg); m = e.to_mesh(); m.calc_loop_triangles(); n = len(V)
        for v in m.vertices: V.append(list(e.matrix_world @ v.co)); B.append(g.get(max((x.weight, x.group) for x in v.groups)[1], '') if v.groups else ''); AD.append(o.name.startswith('ayk_')); SC.append(o.name.startswith('sac_'))
        for t in m.loop_triangles: T.append([n + i for i in t.vertices])
        e.to_mesh_clear()
    V = Y(V); B = np.array(B); AD = np.array(AD); T = np.array(T); TB = B[T[:, 0]]; SC = np.array(SC); TB = np.where(SC[T[:, 0]], 'sac', TB); B = np.where(SC, 'sac', B)
    ucg = lambda mask: (V[T[mask, 0]], V[T[mask, 1]] - V[T[mask, 0]], V[T[mask, 2]] - V[T[mask, 0]])
    veri = []
    c = np.array(CA[ad]['bas'][:3] if 'bas' in CA[ad] else [0, 0, 0], float); bas = np.zeros((PO, AZ))
    if 'bas' in CA[ad]:
        uc = ucg(TB == 'head')
        for i in range(PO):
            p = np.pi * i / (PO - 1); a = 2 * np.pi * np.arange(AZ) / AZ; bas[i] = isin(c, np.stack([np.sin(p) * np.sin(a), np.full(AZ, np.cos(p)), np.sin(p) * np.cos(a)], 1), *uc)
            if i in (0, PO - 1): bas[i] = bas[i].max()
            bas[i] = doldur(bas[i])
        for i in range(PO):
            if bas[i].max() == 0: bas[i] = bas[i - 1] if i else 0   # boyun ağzı
    sac = np.zeros((PO, AZ))   # modelin kendi saçı (Sprint): yalnız görünürken baş haritasına eklenir
    if (TB == 'sac').any():
        uc = ucg(TB == 'sac'); a = 2 * np.pi * np.arange(AZ) / AZ
        for i in range(PO):
            p = np.pi * i / (PO - 1); sac[i] = isin(c, np.stack([np.sin(p) * np.sin(a), np.full(AZ, np.cos(p)), np.sin(p) * np.cos(a)], 1), *uc)
            if i in (0, PO - 1): sac[i] = sac[i].max()
    veri += list(c) + list(bas.ravel()) + list(sac.ravel())
    # gövde kesitleri: eklem + kesit elipsinin merkez kayması
    k5 = np.array([Y(J(n)) + np.array([CA[ad]['govde'][i * 5], 0, CA[ad]['govde'][i * 5 + 2]]) for i, n in enumerate(KES)]); gm = np.isin(TB, GOVDE) | (np.char.startswith(TB.astype(str), 'thigh'))
    if 'bas' not in CA[ad]: gm |= TB == 'head'; tepe = V[np.isin(B, GOVDE + ['head'])][:, 1].max()
    else: tepe = k5[4][1] + .6
    K = np.vstack([k5[0] - [0, (k5[1] - k5[0])[1], 0], k5, [k5[4][0], tepe, k5[4][2]]]); uc = ucg(gm); gov = np.zeros((6 * ARA + 1, GA)); a = 2 * np.pi * np.arange(GA) / GA; d = np.stack([np.sin(a), np.zeros(GA), np.cos(a)], 1)
    for r in range(len(gov)):
        i = min(5, r // ARA); t = r / ARA - i; gov[r] = doldur(isin(K[i] + (K[i + 1] - K[i]) * t, d, *uc))
    veri += list(K.ravel()) + list(gov.ravel())
    def yaricap(kemik, a, b, y=80):
        P = V[(B == kemik) & ~AD]; x = b - a; n = np.linalg.norm(x); x /= n; q = P - a; t = q @ x; q = q[(t > .1 * n) & (t < .95 * n)]; t = q @ x; return float(np.percentile(np.linalg.norm(q - np.outer(t, x), axis=1), y)) if len(q) > 5 else .3
    for y in 'lr':
        ua, fa, h = Y(J('upperarm_' + y)), Y(J('lowerarm_' + y)), Y(J('hand_' + y)); veri += [yaricap('upperarm_' + y, ua, fa), yaricap('lowerarm_' + y, fa, h, 92)]
        el = V[np.array([b.endswith('_' + y) and b.startswith(('hand', 'thumb', 'index', 'middle', 'ring', 'pinky')) for b in B])]; ek = Y(J('middle_03_' + y)) - h; ek /= np.linalg.norm(ek); t = (el - h) @ ek; m = np.median(t)
        for P in (el[t <= m], el[t > m]): o = (P.min(0) + P.max(0)) / 2; veri += list(o - h) + [float(np.percentile(np.linalg.norm(P - o, axis=1), 85))]
    for y in 'lr':
        th, kn, ft = Y(J('thigh_' + y)), Y(J('calf_' + y)), Y(J('foot_' + y)); veri += [yaricap('thigh_' + y, th, kn), yaricap('calf_' + y, kn, ft)]
        sec = AD & np.array([b in ('foot_' + y, 'ball_' + y, 'calf_' + y) for b in B]); P = V[sec]; top = B[sec] == 'ball_' + y; bl = Y(J('ball_' + y)); yn = [[x, -1, z] for x in (-1, 0, 1) for z in (-1, 0, 1)] + [[x, -.35, z] for x in (-1, 0, 1) for z in (-1, 0, 1) if x or z][:UC - 9]
        for v in yn: i = np.argmax(P @ np.array(v, float)); veri += list(P[i] - (bl if top[i] else ft)) + [float(top[i])]   # parmak ucu kendi kemiğiyle bükülür
    v16 = np.round(np.array(veri) * 2048); assert np.abs(v16).max() < 32767, ad
    cikti.append(ad.encode().ljust(20, b'\0') + v16.astype('<i2').tobytes()); print(ad, 'saç', sac.max().round(2), 'L', round(L, 4), 'veri', len(veri), 'baş', bas.min().round(2), bas.max().round(2), 'gövde', gov.min().round(2), gov.max().round(2), 'kol', [round(x, 2) for x in veri[-2 * (2 + UC * 4) - 20:-2 * (2 + UC * 4)]])
open(os.path.join(R, 'kati.bytes'), 'wb').write(b'KTI3' + struct.pack('<BBBBBBH', len(cikti), PO, AZ, GA, ARA, UC, len(veri)) + b''.join(cikti))
