# Sprint yüz mimikleri: yüz ağına şekil anahtarları (2026-12-22, yasin: "Animasyon fizik atmosfer ve mimikler gerçekçi ve eğlenceli
# olmalı", "Göz kapaklarının da mükemmel gözükmesi gerek her açıdan hareketleri de garip durmamalı").
# Kullanım (bpy 5.x): python3 -I mimik.py <giris.fbx> <atlas.png> <cikis.fbx> <rapor.json>
#
# Sprint yüzünde göz, kaş ve ağız ten ağının 1-2 mm önünde ince boyalı katmanlar (ayrı adalar). Eski çözüm (Aksesuar göz kapağı)
# gözün önüne ten renkli bir elipsoit koyuyordu: önden örtse de yandan yüzden taşan bir tümsekti. Burada kapak yok, katman katlanır:
#  - Göz: üst kapak çizgisi (kirpiğin alt kenarı) aşağı, alt kapak hafifçe yukarı iner; göz akı, iris ve parıltı bu iki çizginin
#    arasında kırpılır (çizginin üstündeki köşe çizgiye iner, iris ezilmez kesilir). Kirpik kapak çizgisiyle iner, kapalıyken alt kapağın
#    eğrisini alır. Altta kalan ten başın kendi teni: her ten renginde aynı. Kırpma doğrusal değil (köşe çizgi geçince durur), o yüzden
#    kırpan anahtarların ara kareleri var: kirp_sol~25/~50/~75 ve kirp_sol (100). Unity Aksesuar.Ifade ağırlığı karelere böler.
#  - Ağız: eski koyu ağız ve diş adası kaldırılır; yerine dudak hattı eğrileriyle (üst U(t), alt L(t), köşeler) kurulan ızgara: koyu
#    ağız içi, üst diş, alt diş, dil. Nötr eğriler eski ağızdan ölçülür (aynı görünüş). İfade eğrileri değiştirir; açılan ağızda çene
#    ten ağıyla iner.
#  - Bakış: iris grubu göz akının içinde kayar, kenarda göz akının sınırına kırpılır.
#  - Yanak ve çene: ten ağı (ve üstündeki katmanlar) yumuşak alanlarla oynar; katmanlar her anahtarda yeni ten yüzeyine yeniden oturur.
# Sol/sağ karakterin kendi solu/sağı (Blender -x sol: hand_l x<0).
import sys, os, json, math, bpy, bmesh, numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from PIL import Image
src, atlas, out, rap = sys.argv[1:5]
R = {'anahtar': {}}
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
OB = bpy.data.objects['sp_yuz__deri']; ME = OB.data
if ME.shape_keys: OB.shape_key_clear()
TX = np.array(Image.open(atlas).convert('RGB')).astype(float)

def diziler():
    co = np.array([v.co[:] for v in ME.vertices]); n = len(co)
    uv = np.zeros((n, 2)); L = ME.uv_layers.active.data
    for l in ME.loops: uv[l.vertex_index] = L[l.index].uv
    p = list(range(n))
    def f(a):
        while p[a] != a: p[a] = p[p[a]]; a = p[a]
        return a
    for e in ME.edges: a, b = f(e.vertices[0]), f(e.vertices[1]); p[b] = a
    isl = np.unique(np.array([f(i) for i in range(n)]), return_inverse=True)[1]
    H, W = TX.shape[:2]; col = TX[np.clip(((1 - uv[:, 1]) * H).astype(int), 0, H - 1), np.clip((uv[:, 0] * W).astype(int), 0, W - 1)]
    return co, uv, isl, col

def sinifla(co, isl, col):
    """ada -> rol. Kurallar iki Sprint yüzünde (erkek, kadın) aynı adaları verir."""
    ids, say = np.unique(isl, return_counts=True); bas = ids[np.argmax(say)]; S = {}
    for i in ids:
        if i == bas: continue
        m = isl == i; p = co[m]; mn, mx = p.min(0), p.max(0); cx, cz = (mn[0] + mx[0]) / 2, (mn[2] + mx[2]) / 2; c = col[m].mean(0)
        yan = 'sol' if cx < 0 else 'sag'
        if mn[2] < .70 and m.sum() > 100: r = 'boyun'
        elif abs(cx) > .085: r = 'kulak'
        elif abs(cx) < .02 and cz > .755 and mx[1] > .13 and m.sum() >= 60: r = 'burun'
        elif cz < .76:
            if np.linalg.norm(c - (74, 26, 33)) < 50: r = 'agiz'
            elif c.mean() > 200: r = 'dis'
            else: r = 'dudak'
        elif mn[2] > .843: r = 'kas_' + yan
        else: r = 'goz_' + yan
        S[i] = r
    return bas, S

co, uv, isl, col = diziler(); bas, S = sinifla(co, isl, col)
roller = sorted(set(S.values())); print('roller', roller)
assert {'agiz', 'dis', 'dudak', 'kas_sol', 'kas_sag', 'goz_sol', 'goz_sag', 'burun'} <= set(roller), roller

# ---- baş yüzeyi (yalnız baş adası) ----
FC = [list(p.vertices) for p in ME.polygons]
def bas_bvh(P, basm):
    polys = [f for f in FC if basm[f[0]]]
    return BVHTree.FromPolygons([Vector(v) for v in P], polys, all_triangles=False)
def yuzey_y(bvh, x, z, y0=None):
    """(x, z) için baş yüzeyinin önden y'si (ışın +y'den -y'ye)."""
    h = bvh.ray_cast(Vector((x, .6, z)), Vector((0, -1, 0)))
    return h[0].y if h[0] is not None else y0

# ---- eski ağzı ölç, sonra kaldır ----
def kenar_zincir(m):
    p = co[m]; xs = p[:, 0]; iL, iR = np.argmin(xs), np.argmax(xs); a, b = p[iL], p[iR]
    t = (xs - a[0]) / (b[0] - a[0]); kord = a[2] + t * (b[2] - a[2]); ust = p[:, 2] >= kord
    return a, b, p[ust], p[~ust]
def sinir(m, P, yuzler):
    """m adasının dış kenarı (tek yüzlü kenarlar), (x, z) parçaları."""
    from collections import Counter
    c = Counter()
    for f in yuzler:
        if not m[f[0]]: continue
        for i in range(len(f)): a, b = f[i], f[(i + 1) % len(f)]; c[(min(a, b), max(a, b))] += 1
    e = np.array([k for k, v in c.items() if v == 1]); return np.stack([P[e[:, 0]][:, [0, 2]], P[e[:, 1]][:, [0, 2]]], 1)
def zarf(seg, x, ust):
    """dikey x doğrusunun dış kenarı kestiği en üst/en alt z (kesmiyorsa en yakın uç)."""
    v = []
    x0, z0, x1, z1 = seg[:, 0, 0], seg[:, 0, 1], seg[:, 1, 0], seg[:, 1, 1]
    for xx in np.atleast_1d(x):
        k = (np.minimum(x0, x1) <= xx) & (xx <= np.maximum(x0, x1)) & (np.abs(x1 - x0) > 1e-9)
        if k.any():
            z = z0[k] + (xx - x0[k]) / (x1[k] - x0[k]) * (z1[k] - z0[k]); v.append(z.max() if ust else z.min())
        else:
            uc = seg.reshape(-1, 2); j = np.argmin(np.abs(uc[:, 0] - xx)); v.append(uc[j, 1])
    return np.array(v)
NT = 40; T = np.linspace(0, 1, NT + 1)
mA = np.isin(isl, [i for i, r in S.items() if r == 'agiz']); mD = np.isin(isl, [i for i, r in S.items() if r == 'dis'])
a, b, _, _ = kenar_zincir(mA)
XN = a[0] + T * (b[0] - a[0])
FC0 = [list(p.vertices) for p in ME.polygons]; sA, sD = sinir(mA, co, FC0), sinir(mD, co, FC0)
U_N = zarf(sA, XN, True); L_N = np.minimum(zarf(sA, XN, False), U_N)
U_N[0] = L_N[0] = a[2]; U_N[-1] = L_N[-1] = b[2]
dx0, dx1 = co[mD][:, 0].min(), co[mD][:, 0].max()
ZT, ZB = zarf(sD, XN, True), zarf(sD, XN, False); disvar = (XN >= dx0) & (XN <= dx1)
OP_N = np.maximum(U_N - L_N, 1e-6)
UT0 = np.where(disvar, np.clip((U_N - ZT) / OP_N, 0, 1), 0); UT1 = np.where(disvar, np.clip((U_N - ZB) / OP_N, 0, 1), 0)
DIS_H = float(np.median((ZT - ZB)[disvar])); DIS_PENCERE = (float((dx0 - a[0]) / (b[0] - a[0])), float((dx1 - a[0]) / (b[0] - a[0])))
basm0 = isl == bas; bvh0 = bas_bvh(co, basm0)
def ofset(m): return float(np.median([co[i, 1] - yuzey_y(bvh0, co[i, 0], co[i, 2], co[i, 1]) for i in np.where(m)[0]]))
O_KOYU, O_DIS = ofset(mA), ofset(mD)
UV_KOYU, UV_DIS = uv[mA].mean(0), uv[mD].mean(0); UV_DIL = np.array([.5 + 3 / 12 + 1 / 24, 1 - (.5 + 1 / 24)])
R['agiz_olcu'] = dict(sol=a.tolist(), sag=b.tolist(), dis_h=DIS_H, dis_pencere=DIS_PENCERE, ofset_koyu=O_KOYU, ofset_dis=O_DIS)
print('agiz', R['agiz_olcu'])
bm = bmesh.new(); bm.from_mesh(ME); bm.verts.ensure_lookup_table()
bmesh.ops.delete(bm, geom=[bm.verts[i] for i in np.where(mA | mD)[0]], context='VERTS'); bm.to_mesh(ME); bm.free()

# ---- yeni ağız ızgarası ----
KAT = [('koyu', 6), ('ust_dis', 3), ('alt_dis', 3), ('dil', 4)]
def agiz_kur():
    V, F, U, K = [], [], [], []
    for ad, sat in KAT:
        o = len(V)
        for i in range(NT + 1):
            for j in range(sat + 1): V.append((0, 0, 0)); K.append(ad)
        for i in range(NT):
            for j in range(sat):
                q = o + i * (sat + 1) + j; F.append((q, q + sat + 1, q + sat + 2, q + 1))
        U += [UV_KOYU if ad == 'koyu' else UV_DIL if ad == 'dil' else UV_DIS] * ((NT + 1) * (sat + 1))
    me = bpy.data.meshes.new('agiz'); me.from_pydata(V, [], F); uvl = me.uv_layers.new(name=ME.uv_layers.active.name)
    for l in me.loops: uvl.data[l.index].uv = U[l.vertex_index]
    me.materials.append(ME.materials[0]); o = bpy.data.objects.new('agiz', me); sc.collection.objects.link(o)
    o.parent = OB.parent; o.matrix_world = OB.matrix_world.copy(); vg = o.vertex_groups.new(name='head'); vg.add(list(range(len(V))), 1.0, 'REPLACE')
    for p in me.polygons: p.use_smooth = True
    return o, K
AO, AK = agiz_kur(); n0 = len(ME.vertices)
bpy.ops.object.select_all(action='DESELECT'); AO.select_set(True); OB.select_set(True); bpy.context.view_layer.objects.active = OB; bpy.ops.object.join()
co, uv, isl, col = diziler(); n = len(co); YENI = np.arange(n0, n); AK = np.array(AK)
bas2, S2 = sinifla(co[:n0], isl[:n0], col[:n0]); BAS = np.zeros(n, bool); BAS[:n0] = isl[:n0] == bas2
ROL = np.array([''] * n, dtype=object)
for i in range(n0): ROL[i] = 'bas' if BAS[i] else S2[isl[i]]
ROL[YENI] = ['agiz_' + k for k in AK]
FC = [list(p.vertices) for p in ME.polygons]
NR = np.array([v.normal[:] for v in ME.vertices])
R['roller'] = {r: int((ROL == r).sum()) for r in set(ROL)}

def ss(e0, e1, x): t = np.clip((x - e0) / (e1 - e0), 0, 1); return t * t * (3 - 2 * t)
def pencere(t, t0, t1, yum=.06): return ss(t0, t0 + yum, t) * (1 - ss(t1 - yum, t1, t))

# ---- ağız durumu: eğriler -> ızgara köşeleri ----
def agiz_durum(p):
    p = dict(dict(dxL=0, dxR=0, czL=0, czR=0, uc=0, lc=0, kapa=0, ust_h=None, alt_h=0, dil=0, ust_ic=None, yanw=None), **p)
    yw = np.ones_like(T) if p['yanw'] is None else p['yanw']
    x = XN + p['dxL'] * (1 - T) + p['dxR'] * T
    kz = p['czL'] * (1 - T) ** 1.6 + p['czR'] * T ** 1.6; s = np.sin(np.pi * T) ** .8 * yw
    U = U_N + kz + p['uc'] * s; L = L_N + kz + p['lc'] * s
    if p['kapa']: L = L + p['kapa'] * ((U - .0016 * np.sin(np.pi * T) ** .5) - L)
    L = np.minimum(L, U); op = U - L
    if p['ust_h'] is None: u0, u1 = U - UT0 * op, U - UT1 * op    # nötr: eski dişin oranı
    else:
        w = pencere(T, *p.get('dis_t', DIS_PENCERE)); ic = .0007 if p['ust_ic'] is None else p['ust_ic']
        u0 = U - np.minimum(ic, op * .5) * w; u1 = u0 - np.minimum(p['ust_h'] * w, np.maximum(u0 - L, 0) * p.get('ust_cap', .55))
    wl = pencere(T, *p.get('alt_t', (.22, .78)), .1); l0 = L + np.minimum(.0005, op * .2) * wl; l1 = l0 + np.minimum(p['alt_h'] * wl, np.maximum(u1 - l0, 0) * p.get('alt_cap', .45))
    wd = pencere(T, .26, .74, .12); dl = L + np.minimum(p['dil'] * op * np.sqrt(np.maximum(wd, 0)), np.maximum(l1 - L, 0) * 0 + op * .6)
    return dict(x=x, U=U, L=L, katman={'koyu': (U, L), 'ust_dis': (u0, u1), 'alt_dis': (l1, l0), 'dil': (dl, L)})
# eski ağız 3,1 / 4,8 mm öndeydi: yandan dudak gibi taşıyordu (açık ağızda daha çok). Katmanlar tene yaklaştı, sıraları aynı.
OFS = {'koyu': .0012, 'dil': .0016, 'ust_dis': .0020, 'alt_dis': .0022}
def agiz_konum(d, bvh, P):
    """ızgara köşelerini P'ye yazar (baş yüzeyi bvh)."""
    q = n0
    for ad, sat in KAT:
        ust, alt = d['katman'][ad]
        for i in range(NT + 1):
            for j in range(sat + 1):
                z = ust[i] + (alt[i] - ust[i]) * j / sat - 1e-5 * j; x = d['x'][i]   # sıfır yükseklikli katmanda satırlar çakışmasın (Unity köşe kaynaştırması)
                y = yuzey_y(bvh, x, z, None)
                if y is None: y = yuzey_y(bvh, x * .9, z, .14)
                P[q] = (x, y + OFS[ad], z); q += 1
NOTR = agiz_durum({})
bvh_r = bas_bvh(co, BAS)
agiz_konum(NOTR, bvh_r, co)
for i, v in enumerate(ME.vertices):
    if i >= n0: v.co = co[i]
ME.update(); NR = np.array([v.normal[:] for v in ME.vertices])
REST = co.copy()

# ---- katman ofsetleri (önden ışınla, dinlenme yüzeyi) ----
KATMAN = np.array([r.startswith(('goz_', 'kas_')) or r == 'dudak' for r in ROL])
OF = np.zeros(n)
for i in np.where(KATMAN)[0]: OF[i] = REST[i, 1] - yuzey_y(bvh_r, REST[i, 0], REST[i, 2], REST[i, 1])

# ---- göz ölçüsü (her yan) ----
def goz_olc(yan):
    m = ROL == 'goz_' + yan; ids = np.unique(isl[m]); ad = {}
    for i in ids:
        mm = isl == i; c = col[mm].mean(0); w = np.ptp(REST[mm, 0]); ad[i] = (mm, c, w, mm.sum())
    beyaz = [i for i in ids if ad[i][1].mean() > 200 and ad[i][2] > .05]; sk = max(beyaz, key=lambda i: ad[i][3])
    zM = REST[ad[sk][0], 2].max()
    koyu = [i for i in ids if ad[i][1].mean() < 70 and ad[i][2] > .06 and REST[ad[i][0], 2].max() > zM]; kp = max(koyu, key=lambda i: ad[i][3])
    skm, kpm = ad[sk][0], ad[kp][0]; irm = m & ~skm & ~kpm
    xs = np.linspace(REST[skm, 0].min(), REST[skm, 0].max(), 60)
    ss_ = sinir(skm, REST, FC); Tz, Bz = zarf(ss_, xs, True), zarf(ss_, xs, False)
    # kirpiğin alt kenarı (göz akı aralığında), yumuşatılmış
    LB = zarf(sinir(kpm, REST, FC), xs, False); LB = np.convolve(np.pad(LB, 2, mode='edge'), np.ones(5) / 5, mode='valid')
    EU = np.minimum(Tz, np.maximum(LB, Bz + .25 * (Tz - Bz)))
    Hc = float(np.interp(xs.mean(), xs, EU - Bz))
    return dict(skm=skm, kpm=kpm, irm=irm, xs=xs, EU=EU, B=Bz, H=Hc, cx=float(xs.mean()), kas=ROL == 'kas_' + yan)
G = {y: goz_olc(y) for y in ('sol', 'sag')}
R['goz'] = {y: dict(H=G[y]['H'], cx=G[y]['cx'], x=[float(G[y]['xs'][0]), float(G[y]['xs'][-1])]) for y in G}
KAPALI = .2
def goz_cizgi(g, x, cu, cl):
    xc = np.clip(x, g['xs'][0], g['xs'][-1]); EU = np.interp(xc, g['xs'], g['EU']); B = np.interp(xc, g['xs'], g['B']); Cl = B + KAPALI * (EU - B)
    return EU, B, EU + cu * (Cl - EU), B + cl * (Cl - B)
def goz_kapa(P, yan, cu, cl, kas_in=None):
    """üst kapak cu, alt kapak cl (0 açık, 1 kapalı çizgi). Göz katmanı kırpılır, kirpik ve kaş iner."""
    g = G[yan]; m = g['skm'] | g['irm']
    x = P[m, 0]; EU, B, up, lo = goz_cizgi(g, x, cu, cl); P[m, 2] = np.clip(P[m, 2], lo, np.maximum(lo, up))
    k = g['kpm']; EU, B, up, lo = goz_cizgi(g, P[k, 0], cu, cl); P[k, 2] += up - EU
    P[g['kas'], 2] -= (.07 * cu if kas_in is None else kas_in) * g['H']
def goz_bak(P, yan, dx, dz):
    g = G[yan]; m = g['irm']; P[m, 0] += dx; P[m, 2] += dz
    for _ in range(3):
        x = P[m, 0]; EU, B, _, _ = goz_cizgi(g, x, 0, 0); P[m, 2] = np.clip(P[m, 2], B, EU)
        xs = g['xs']; z = P[m, 2]
        for j, i in enumerate(np.where(m)[0]):
            ok = xs[(np.interp(xs, xs, g['B']) <= z[j]) & (z[j] <= g['EU'])]
            if len(ok): P[i, 0] = np.clip(P[i, 0], ok.min(), ok.max())
def goz_iri(P, yan, k):
    g = G[yan]; m = g['skm']; x = P[m, 0]; EU, B, _, _ = goz_cizgi(g, x, 0, 0); M = (EU + B) / 2
    P[m, 2] = M + (P[m, 2] - M) * (1 + .2 * k); P[m, 0] = g['cx'] + (P[m, 0] - g['cx']) * (1 + .03 * k)
    P[g['kpm'], 2] += .1 * k * g['H']
# Saç çizgisi: Sprint saçı (sac_sprint) ve bant (oy_bant) kaşın önündeyse en alt kenarı; kalkan kaş bunun 1,2 mm altında kalır
# (yoksa kaşın üst ucu saçın altına giriyordu). Sütun sütun sınırlanır, kaşın kalınlığı bozulmaz.
def sac_cizgisi():
    MI_ = np.array(OB.matrix_world.inverted()); xs = np.linspace(-.11, .11, 89); H = np.full(len(xs), np.inf)
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name.split('__')[0] not in ('sac_sprint', 'oy_bant'): continue
        M = MI_ @ np.array(o.matrix_world); V = np.array([v.co[:] for v in o.data.vertices]); W = V @ M[:3, :3].T + M[:3, 3]
        for k, x0 in enumerate(xs):
            b = KASTEPE['m'] & (np.abs(REST[:, 0] - x0) < .006)
            if not b.any(): continue
            h = W[(np.abs(W[:, 0] - x0) < .004) & (W[:, 1] > REST[b, 1].max() - .001) & (W[:, 2] > REST[b, 2].max() - .004), 2]
            if len(h): H[k] = min(H[k], h.min())
    H = np.array([H[max(0, k - 2):k + 3].min() for k in range(len(H))])   # ±5 mm en düşük: komşu saç telleri de sayılır
    ok = np.isfinite(H); return (xs[ok], H[ok]) if ok.sum() > 3 else None
def kas(P, yan, kalk=0, cat=0, uzgun=0):
    m = G[yan]['kas']; x = P[m, 0]; ax = np.abs(x); s = (ax - ax.min()) / max(np.ptp(ax), 1e-6); sg = np.sign(G[yan]['cx'])
    dz = kalk * (.85 + .15 * np.sin(np.pi * np.clip(s, 0, 1))) - cat * (.9 * (1 - s) ** 1.3 + .1) + cat * .15 * s + uzgun * ((1 - s) ** 1.2 - .25 * s)
    if SAC is not None:
        q = np.where(m)[0]; tepe = np.array([REST[q[np.abs(REST[q, 0] - v) < .004], 2].max() for v in REST[q, 0]])
        lim = np.interp(REST[q, 0], *SAC) - .0015 - tepe; dz = np.where(dz > 0, np.minimum(dz, np.maximum(lim, 0)), dz)
    P[m, 2] += dz; P[m, 0] -= sg * (cat * .45 + uzgun * .15) * (1 - s) * .009

# ---- ten alanları (baş ve üstündekiler) ----
def on_w(P): return ss(-.03, .07, P[:, 1])
def alan_cene(P, J, yukari=False):
    zm = float(np.interp(0, XN, (U_N + L_N) / 2)); w = ss(zm, zm - .028, P[:, 2]) * np.exp(-(P[:, 0] / .075) ** 2) * on_w(P)
    d = np.zeros_like(P); d[:, 2] = (J if yukari else -J) * w; d[:, 1] = (0 if yukari else -.25 * J) * w; return d
def alan_yanak(P, yan, a, cz=.763, r=.022):
    cx = .058 * (-1 if yan == 'sol' else 1); w = np.exp(-((P[:, 0] - cx) ** 2 + (P[:, 2] - cz) ** 2) / r ** 2) * on_w(P)
    d = np.zeros_like(P); d[:, 2] = a * w; d[:, 1] = .35 * a * w; return d
def alan_sis(P, yan, a):
    """yanak şişirme: ağız hizasında, ağız köşesinin dışında yuvarlak şişlik (önce çene köşesine düşüp köşeli çıkıntı yapıyordu)."""
    # yön: yüzey normali + dışa (yan) + biraz öne; önden bakınca yanak çizgisi dışa taşar, şişlik okunur
    sg = -1 if yan == 'sol' else 1; cx = .052 * sg; r2 = (P[:, 0] - cx) ** 2 / .034 ** 2 + (P[:, 2] - .744) ** 2 / .028 ** 2
    w = np.exp(-r2) * on_w(P); yon = NR + np.array([.7 * sg, .35, 0]); yon /= np.linalg.norm(yon, axis=1, keepdims=True)
    return yon * (a * w)[:, None]

# ---- anahtar tanımları ----
def anahtar(goz=(), bakis=None, iri=0, kaslar=(), agiz=None, alanlar=()):
    return dict(goz=goz, bakis=bakis, iri=iri, kaslar=kaslar, agiz=agiz, alanlar=alanlar)
Y = lambda yan: ('sol', 'sag') if yan == 'iki' else (yan,)
TAN = {}
for yan in ('sol', 'sag'):
    for c in (.25, .5, .75, 1.0):
        nm = 'kirp_' + yan + ('' if c == 1 else '~%d' % round(c * 100))
        TAN[nm] = anahtar(goz=[(yan, c, c)], alanlar=[('yanak', yan, .0012 * c)])
for c in (.5, 1.0):
    TAN['kisik' + ('' if c == 1 else '~50')] = anahtar(goz=[(y, .42 * c, .5 * c, .06 * c) for y in ('sol', 'sag')], alanlar=[('yanak', y, .0026 * c) for y in ('sol', 'sag')])
TAN['gozler_iri'] = anahtar(iri=1)
ODA = {y: (float(np.ptp(G[y]['xs'])) * .5, G[y]['H']) for y in G}
TAN['bak_sol'] = anahtar(bakis=(-.22, 0)); TAN['bak_sag'] = anahtar(bakis=(.22, 0))
TAN['bak_yukari'] = anahtar(bakis=(0, .2)); TAN['bak_asagi'] = anahtar(bakis=(0, -.17))
KASTEPE = {'m': np.isin(ROL, ['kas_sol', 'kas_sag'])}; SAC = sac_cizgisi(); R['sac_cizgisi'] = None if SAC is None else [[round(float(a), 4) for a in v] for v in SAC]
TAN['kas_kalk_sol'] = anahtar(kaslar=[('sol', dict(kalk=.013))]); TAN['kas_kalk_sag'] = anahtar(kaslar=[('sag', dict(kalk=.013))])
TAN['kas_cat'] = anahtar(kaslar=[(y, dict(cat=.011)) for y in ('sol', 'sag')])
TAN['kas_uzgun'] = anahtar(kaslar=[(y, dict(uzgun=.012)) for y in ('sol', 'sag')])
TAN['gulumse'] = anahtar(agiz=dict(dxL=-.005, dxR=.005, czL=.008, czR=.008, uc=.0015, lc=-.004, ust_h=DIS_H * 1.05), alanlar=[('yanak', y, .0028) for y in ('sol', 'sag')])
sol_w = np.clip(1.6 * (1 - T), 0, 1); sag_w = np.clip(1.6 * T, 0, 1)
TAN['sirit_sol'] = anahtar(agiz=dict(dxL=-.006, czL=.011, uc=.001, lc=-.002, yanw=sol_w, ust_h=DIS_H), alanlar=[('yanak', 'sol', .0034)])
TAN['sirit_sag'] = anahtar(agiz=dict(dxR=.006, czR=.011, uc=.001, lc=-.002, yanw=sag_w, ust_h=DIS_H), alanlar=[('yanak', 'sag', .0034)])
TAN['dudak_buk'] = anahtar(agiz=dict(dxL=.006, dxR=-.006, czL=-.007, czR=-.007, uc=.0025, kapa=1, ust_h=0), alanlar=[('cene_yukari', .0025)])
TAN['agiz_ac'] = anahtar(agiz=dict(dxL=.003, dxR=-.003, czL=-.002, czR=-.002, uc=.002, lc=-.022, ust_h=DIS_H, alt_h=DIS_H * .55, alt_t=(.3, .7), dil=.32), alanlar=[('cene', .015)])
TAN['bagir'] = anahtar(agiz=dict(dxL=-.007, dxR=.007, czL=-.004, czR=-.004, uc=.006, lc=-.036, ust_h=DIS_H * 1.1, alt_h=DIS_H * .9, dil=.3, ust_cap=.35, alt_cap=.3), alanlar=[('cene', .026), ('yanak', 'sol', .0015), ('yanak', 'sag', .0015)])
TAN['sasir'] = anahtar(agiz=dict(dxL=.013, dxR=-.013, czL=-.004, czR=-.004, uc=.006, lc=-.02, ust_h=DIS_H * .6, dil=.25, dis_t=(.2, .8)), alanlar=[('cene', .012)])
TAN['dis_sik'] = anahtar(agiz=dict(dxL=-.007, dxR=.007, czL=.001, czR=.001, uc=.003, lc=-.01, ust_h=.02, ust_ic=.0006, ust_cap=.49, alt_h=.02, alt_cap=.96, alt_t=(.1, .9), dis_t=(.1, .9)), alanlar=[('yanak', 'sol', .0012), ('yanak', 'sag', .0012)])
TAN['yanak_sis'] = anahtar(agiz=dict(dxL=.006, dxR=-.006, kapa=1, ust_h=0), alanlar=[('sis', 'sol', .02), ('sis', 'sag', .02)])

def uret(k):
    P = REST.copy(); D = np.zeros_like(P)
    for al in k['alanlar']:
        if al[0] == 'cene': D += alan_cene(REST, al[1])
        elif al[0] == 'cene_yukari': D += alan_cene(REST, al[1], True)
        elif al[0] == 'yanak': D += alan_yanak(REST, al[1], al[2])
        elif al[0] == 'sis': D += alan_sis(REST, al[1], al[2])
    D[YENI] = 0; D[ROL == 'dudak'] = 0
    P += D; bvh = bas_bvh(P, BAS)
    for g in k['goz']: goz_kapa(P, g[0], g[1], g[2], g[3] if len(g) > 3 else None)
    if k['bakis']:
        for y in ('sol', 'sag'): goz_bak(P, y, k['bakis'][0] * ODA[y][0], k['bakis'][1] * ODA[y][1])
    if k['iri']:
        for y in ('sol', 'sag'): goz_iri(P, y, k['iri'])
    for y, a in k['kaslar']: kas(P, y, **a)
    d = agiz_durum(k['agiz'] or {})
    if k['agiz']:   # dudak gölgesi alt dudakla iner
        dm = ROL == 'dudak'; t = np.clip((REST[dm, 0] - XN[0]) / (XN[-1] - XN[0]), 0, 1); P[dm, 2] += np.interp(t, T, d['L'] - L_N)
    for i in np.where(KATMAN)[0]:
        y = yuzey_y(bvh, P[i, 0], P[i, 2], None)
        if y is not None: P[i, 1] = y + OF[i]
    agiz_konum(d, bvh, P)
    dd = P - REST; dd[np.abs(dd).max(1) < 2e-7] = 0; return REST + dd

OB.shape_key_add(name='Basis', from_mix=False)
for nm, k in TAN.items():
    P = uret(k); sk = OB.shape_key_add(name=nm, from_mix=False); sk.data.foreach_set('co', P.ravel()); sk.value = 0
    dd = np.linalg.norm(P - REST, axis=1); R['anahtar'][nm] = dict(kose=int((dd > 0).sum()), en_cok_mm=round(float(dd.max()) * 1000, 2))
    print(nm, R['anahtar'][nm])
ME.update()

# ---- yüz noktaları (yüz eşyaları için): bıyık üst dudağa, sakal çeneye ... bağlanınca mimikle oynar ----
# Noktalar ve her anahtardaki kaymaları Aksesuar'ın mimik çerçevesinde (birim baş: x karakterin sağı, y yukarı, z ön; bas/goz işareti
# ve _clips.json bant ölçüsüyle aynı hesap) <model>_mimik.json'a yazılır; Unity Aksesuar.YuzNoktasi/YuzaBagla.
def cerceve():
    # Unity'deki mimik çerçevesinin merkezi Blender'daki bas__isaret kökeninde değil (Unity işaretleri başka konumda okuyor); merkez,
    # Aksesuar'ın Unity karelerinden ayarlanmış GOZ/AGIZ değerleriyle çözüldü: Sprint gözü (±.05, .82) GOZ y -.36, ağız üstü (.745, ön
    # .153) AGIZ (0, -.87, 1.16) → merkez (0, -.021, .873), eksen ölçüsü bant (yan, üst, (ön+arka)/2) × r. Kadın kafatası aynı.
    ad = os.path.splitext(os.path.basename(out))[0]; bant = json.load(open(os.path.join(os.path.dirname(src), ad + '_clips.json')))['bant']
    c = np.array([0, -.021, .873]); olc = np.array([bant['yan'], bant['ust'], (bant['on'] + bant['arka']) * .5]) * bant['r']
    return ad, lambda P: np.stack([P[..., 0] - c[0], P[..., 2] - c[2], P[..., 1] - c[1]], -1) / olc, lambda D: np.stack([D[..., 0], D[..., 2], D[..., 1]], -1) / olc
def yakin(m, hedef):
    q = np.where(m)[0]; return q[np.argsort(np.linalg.norm(REST[q] - hedef, axis=1))[:3]]
zm = float(np.interp(0, XN, (U_N + L_N) / 2)); ka = lambda ad: ROL == ad
on_y = lambda x, z: yuzey_y(bvh_r, x, z, .14)
ORTA = np.argsort(np.abs(REST[n0 + np.arange(NT + 1) * (KAT[0][1] + 1), 0]))[:3]   # x = 0'a en yakın üç koyu sütun
NOKTA = {
    # dudak noktaları: koyu ızgaranın orta üç sütununun ilk ve son satırı (KAT'ta ilk katman koyu, satır 0 ve son satır dudak çizgilerinde);
    # hangisinin üst dudak olduğu agiz_ac anahtarında yüksekliğe bakılarak seçilir
    **(lambda s0, sN: (lambda ac: {'ust_dudak': s0, 'alt_dudak': sN} if ac[s0, 2].mean() > ac[sN, 2].mean() else {'ust_dudak': sN, 'alt_dudak': s0})(
        np.array([v.co[:] for v in ME.shape_keys.key_blocks['agiz_ac'].data]) @ np.eye(3)))(
        *[np.array([n0 + i * (KAT[0][1] + 1) + j for i in ORTA]) for j in (0, KAT[0][1])]),
    'cene': yakin(BAS, np.array([0, on_y(0, zm - .04), zm - .04])),
    'yanak_sol': yakin(BAS, np.array([-.05, on_y(-.05, .742), .742])), 'yanak_sag': yakin(BAS, np.array([.05, on_y(.05, .742), .742])),
    'kas_sol': np.where(ka('kas_sol'))[0], 'kas_sag': np.where(ka('kas_sag'))[0]}
if out != '-':
    mad, fp, fd = cerceve(); J = {'nokta': [], 'anahtar': []}
    for nm, q in NOKTA.items(): J['nokta'].append({'ad': nm, 'p': [round(float(v), 5) for v in fp(REST[q].mean(0))]})
    for sk in ME.shape_keys.key_blocks[1:]:
        P = np.array([v.co[:] for v in sk.data]); d = []
        for nm, q in NOKTA.items(): d += [round(float(v), 5) for v in fd((P[q] - REST[q]).mean(0))]
        J['anahtar'].append({'ad': sk.name, 'd': d})
    json.dump(J, open(os.path.join(os.path.dirname(out), mad + '_mimik.json'), 'w'), indent=0)
    R['nokta'] = {d['ad']: d['p'] for d in J['nokta']}

sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
R['kose'] = n; R['ucgen'] = sum(len(p.vertices) - 2 for p in ME.polygons)
if out != '-':
    bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
        apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
        use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
        bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False, use_mesh_edges=False)
json.dump(R, open(rap, 'w'), indent=1, default=float); print('BITTI')
