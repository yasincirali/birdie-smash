# Yüz ürünlerini öbür bedenlere ve yüz mimiklerine taşıyan alanlar (2026-12-22): python3 alan.py → Resources/karakter/aks/yuz_alan.bytes
# Ürün Sprint erkeğin yüzünde modellenir (kit.py). Bu dosya iki şeyi ölçer ve Game/YuzAg.cs'in yaptığı hesabı burada da yapar (uygula):
#   beden : yüz yüzeyinin (azimut, yükseklik) ızgarasında Sprint'ten bedene kayma. Yükseklik ve azimut, yüz noktalarına (çene, ağız, burun dibi,
#           göz, kaş) göre eşlenir: bıyık her bedende burunla dudak arasında, kaş kaşta kalır. Gözlük bükülmez: göz aralığına göre ölçeklenir ve
#           o yüzün önünde durur (sapları yüzeyi izler).
#   mimik : Sprint yüzünün şekil anahtarlarında (mimik.py) tenin, üst dudağın, alt dudağın ve kaşın kayması. Yalnız Sprint erkek ve kadında var.
import sys, os, math, struct, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, B); sys.path.insert(0, os.path.join(B, '..'))
import yuzkafa as kafa; from kit import adalar, azy, sm, nrm
YOL = kafa.AKS + 'yuz_alan.bytes'; NA, NY, Y0, Y1 = 121, 29, .66, .94; Q = 20000.
KA, KY, KA0, KA1, KY0, KY1 = 32, 36, -62., 62., .66, .885
#        çene, ağız, burun dibi, göz, kaş, tepe | göz x, ağız yarı eni
NOKTA = {'oyuncak': ((.682, .737, .763, .822, .861, .990), .050, .040), 'oyuncak_kadin': ((.682, .737, .763, .822, .861, .990), .050, .040),
         'oyuncak_guclu': ((.685, .733, .755, .811, .850, .954), .037, .030), 'oyuncak_uzun': ((.790, .851, .881, .950, .996, 1.114), .0435, .035),
         'kedi': ((.785, .848, .866, .930, .985, 1.07), .076, .050), 'tavsan': ((.785, .848, .862, .930, .985, 1.07), .076, .050), 'panda': ((.785, .848, .858, .931, .988, 1.07), .078, .050),
         'robot': ((.745, .799, .835, .920, .968, 1.07), .070, .048), 'hamambocegi': ((.742, .789, .814, .893, .975, .998), .077, .044), 'hamambocegi_erkek': ((.742, .789, .814, .893, .975, .998), .077, .044), 'tuycuk': ((.505, .570, .604, .700, .806, .980), .0755, .058)}
# Hamamböceğinin gözü yanağa iner: yanak hizası (Sprint .802) gözün altına eşlenir, boya ve bant göz akına binmez
YANAK = {b: (NOKTA['oyuncak'][0][:3] + (.802,) + NOKTA['oyuncak'][0][3:], NOKTA[b][0][:3] + (.843,) + NOKTA[b][0][3:]) for b in ('hamambocegi', 'hamambocegi_erkek')}
def _tutam(V, T):   # küçük bağlı parçalar (yanak tutamı 42 üçgen)
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
    _, q = np.unique(np.round(V, 5), axis=0, return_inverse=True); t = q.ravel()[T]; n = t.max() + 1
    _, c = connected_components(coo_matrix((np.ones(len(t) * 2), (np.r_[t[:, 0], t[:, 1]], np.r_[t[:, 1], t[:, 2]])), (n, n)), False); c = c[t[:, 0]]; return np.bincount(c)[c] == 42
def _bvh(b, sec=None):
    import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    V, T, _ = kafa.bas(b)
    if b == 'kedi': m = V[T].mean(1); T = T[~((np.abs(V[T][..., 0]).max(1) > .112) & (m[:, 2] < .115) & _tutam(V, T))]   # yanak tutamları yüzeyden sayılmaz: sakal ve maske onların önüne itilirdi
    A = adalar(V, T); k = np.ones(len(T), bool) if sec is None else np.isin(A, sec); return BVHTree.FromPolygons([Vector(v) for v in V], T[k].tolist(), all_triangles=True)
def _r(bv, a, y, yedek=None):   # eksenden dışa en uzak yüzey
    from mathutils import Vector
    d = Vector((math.sin(math.radians(a)), 0, math.cos(math.radians(a)))); k = bv.ray_cast(Vector((0, y, 0)) + d * .5, -d); return .5 - k[3] if k[0] is not None and k[3] < .5 else yedek
def esle(b, a, y):   # Sprint (azimut, yükseklik) → bedeninki
    n0, e0, m0 = NOKTA['oyuncak']; n1, e1, m1 = NOKTA[b]; yy = float(np.interp(y, *YANAK.get(b, (n0, n1)))) if y > n0[0] else n1[0] + (y - n0[0])
    bv = _B[b]; za = lambda x, y, q: math.degrees(math.atan2(x, q)); r0, r1 = .134, max(.05, (_r(bv, 25, n1[3], .13) ** 2 - e1 ** 2)) ** .5 if False else _r(bv, 25, n1[3], .13) * .9
    sg = za(e1, 0, r1) / za(e0, 0, r0); sa = za(m1, 0, _r(bv, 15, n1[1], .13)) / za(m0, 0, .142); t = float(sm(n0[2], n0[3], y)); s = sa + (sg - sa) * t; return a + (s - 1) * a * max(0, 1 - (abs(a) / 90) ** 2), yy
_B = {}
def beden(b):
    from scipy.ndimage import gaussian_filter
    if b not in _B: _B[b] = _bvh(b, None if b not in ('oyuncak', 'oyuncak_kadin') else ['bas', 'burun'])
    if 'oyuncak' not in _B: _B['oyuncak'] = _bvh('oyuncak', ['bas', 'burun'])
    A = np.linspace(-180, 180, NA); Y = np.linspace(Y0, Y1, NY); D = np.zeros((NA, NY, 3)); n = NOKTA['oyuncak'][0]; m = NOKTA[b][0]
    for i, a in enumerate(A):
        for j, y in enumerate(Y):
            ys = max(y, n[0] + .004); r0 = _r(_B['oyuncak'], a, ys, .05); a1, y1 = esle(b, a, ys) if b not in ('oyuncak', 'oyuncak_kadin') else (a, ys); r1 = _r(_B[b], a1, y1, None)
            if r1 is None: r1 = _r(_B[b], a1, m[0] + .02, .05)
            if b not in ('oyuncak', 'oyuncak_kadin'): r1 = max([r1] + [_r(_B[b], a1 + da, y1 + dy, 0) for da in (-1.4, 0, 1.4) for dy in (-.0045, 0, .0045)])   # hücrenin en yükseği: ince parça köşeli yüze gömülmesin
            p, q = math.radians(a), math.radians(a1); D[i, j] = (r1 * math.sin(q) - r0 * math.sin(p), y1 - ys, r1 * math.cos(q) - r0 * math.cos(p))
    D = np.concatenate([D[:-1], D[:1]]); G = gaussian_filter(D[:-1], (.7, .6, 0), mode=('wrap', 'nearest', 'nearest')); D = np.concatenate([G, G[:1]])
    if b in ('robot', 'hamambocegi', 'hamambocegi_erkek'):   # gözdeki parıltı küresi ızgara aralığından küçük: korsan bandını delmesin, çevresindeki düğümler onun önüne çıkar
        V, F, _ = kafa.bas(b); u = np.unique(F); u = u[(V[u, 2] > .08) & (np.abs(V[u, 1] - m[3]) < .05)]; az = np.degrees(np.arctan2(V[u, 0], V[u, 2])); rv = np.hypot(V[u, 0], V[u, 2])
        p0 = np.stack([np.stack([_r(_B['oyuncak'], a, max(y, n[0] + .004), .05) * np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]) + [0, max(y, n[0] + .004), 0] for y in Y]) for a in A]) + D
        ag = np.degrees(np.arctan2(p0[..., 0], p0[..., 2])); rg = np.hypot(p0[..., 0], p0[..., 2]); ek = np.zeros_like(rg)
        for a, y, r in zip(az, V[u, 1], rv):
            t = np.hypot(np.radians(ag - a) * r, p0[..., 1] - y); k = np.unravel_index(t.argmin(), t.shape); f = r + .0008 - rg[k]
            if .0008 < f < .012: ek = np.maximum(ek, f * np.clip(1.6 - t / .0125, 0, 1))
        D = D + ek[..., None] * np.stack([np.sin(np.radians(ag)), 0 * ag, np.cos(np.radians(ag))], -1)
    if b == 'oyuncak': return np.zeros_like(D), 1., np.array([0, .822, .1605]), np.array([0, .822, .1605])
    # gözlük: ölçek göz aralığından; düzlem yüzün (göz ve kaş dahil) en az 4 mm önünde
    s = NOKTA[b][1] / NOKTA['oyuncak'][1]; bv = _bvh(b); E = np.array([0, NOKTA[b][0][3], 0]); from mathutils import Vector; zb = -1
    for x in np.linspace(-.092, .092, 24):
        for y in np.linspace(-.024, .030, 8):
            k = bv.ray_cast(Vector((x * s, E[1] + y * s, .6)), Vector((0, 0, -1)))
            if k[0] is not None: zb = max(zb, k[0].z + .0035 + 3.4 * x * x * s)
    E[2] = zb; return D, s, np.array([0, .822, .1605]), E

# ---- mimik alanları ----
def sekiller(b='oyuncak'):
    from ortak import fbx, ad, KAR
    _, r = fbx.load(KAR + b + '.fbx'); S = {}; n = len(kafa.bas(b)[0])
    for o in r.one('Objects').ch:
        if o.name == 'Geometry' and o.props[2] == 'Shape': d = np.zeros((n, 3)); d[o.one('Indexes').props[0].astype(int)] = kafa.X(o.one('Vertices').props[0].reshape(-1, 3).astype(float)); S[ad(o)] = d
    return S
def mimik():
    import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    V, T, _ = kafa.bas('oyuncak'); A = adalar(V, T); S = sekiller(); tb = T[np.isin(A, ['bas', 'burun'])]; bv = BVHTree.FromPolygons([Vector(v) for v in V], tb.tolist(), all_triangles=True)
    ga, gy = np.linspace(KA0, KA1, KA), np.linspace(KY0, KY1, KY); ix = np.zeros((KA, KY, 3), int); bc = np.zeros((KA, KY, 3)); P = np.zeros((KA, KY, 3))
    for i, a in enumerate(ga):
        for j, y in enumerate(gy):
            d = Vector((math.sin(math.radians(a)), 0, math.cos(math.radians(a)))); k = bv.ray_cast(Vector((0, max(y, .684), 0)) + d * .5, -d); p = k[0]; t = tb[k[2]]; a0, b0, c0 = V[t]; M = np.stack([a0 - c0, b0 - c0], 1); w = np.linalg.lstsq(M, np.array(p) - c0, rcond=None)[0]; ix[i, j] = t; bc[i, j] = (*w, 1 - w.sum()); P[i, j] = p
    n = len(V) - 820; sat = 7; U, L = np.arange(41) * sat + n, np.arange(41) * sat + sat - 1 + n; XU, YU, YL = V[U, 0], V[U, 1], V[L, 1]; kaslar = {}
    for s in (1, -1): kaslar[s] = np.unique(T[(A == 'kat')]); q = V[kaslar[s]]; kaslar[s] = kaslar[s][(q[:, 0] * s > .011) & (q[:, 1] > .8445) & (kaslar[s] < n)]; q = V[kaslar[s]]; kaslar[s] = kaslar[s][q[:, 1] > np.interp(q[:, 0] * s, [.012, .048, .06, .072, .0905], [.844, .8545, .857, .855, .8495])]
    O = {}
    for ad_, d in S.items():
        ten = (d[ix] * bc[..., None]).sum(2); G = {'ten': ten}; x = P[..., 0]; y = np.linspace(KY0, KY1, KY)[None, :] * np.ones((KA, 1)); xx = np.clip(x, XU.min(), XU.max()); tas = np.maximum(0, np.abs(x - xx))
        du = np.stack([np.interp(xx, XU, d[U, k]) for k in range(3)], -1); dl = np.stack([np.interp(xx, XU, d[L, k]) for k in range(3)], -1); yu, yl = np.interp(xx, XU, YU), np.interp(xx, XU, YL)
        wu = np.where(y > yu, np.exp(-((y - yu) / .016) ** 2), 1) * np.exp(-(tas / .022) ** 2); wl = np.where(y < yl, np.exp(-((yl - y) / .026) ** 2), 1) * np.exp(-(tas / .020) ** 2)
        G['ust'] = ten + (du - ten) * wu[..., None]; al = ten + (dl - ten) * wl[..., None]; al[..., 1] = np.minimum(al[..., 1], np.maximum(ten[..., 1], dl[..., 1])) if ad_ not in ('dudak_buk', 'yanak_sis') else ten[..., 1]; G['alt'] = al
        kk = np.zeros_like(ten)
        for s in (1, -1):
            v = kaslar[s]; o = np.argsort(V[v, 0]); v = v[o]; m = x * s > 0
            if len(v):   # kaşın üst kenarı ile alt kenarı ayrı kayar (kalkınca kemer yükselir): örnek noktasının yüksekliğine göre ikisi karışır
                X0, X1 = V[v, 0].min(), V[v, 0].max(); gx = np.linspace(X0, X1, 60); w = np.exp(-((gx[:, None] - V[v, 0]) / .006) ** 2); orta = (w * V[v, 1]).sum(1) / w.sum(1); ust = V[v, 1] > np.interp(V[v, 0], gx, orta); ic = np.clip((x[m] - X0) / (X1 - X0) * 59, 0, 59).round().astype(int)
                e = [np.stack([np.convolve(np.pad(np.interp(gx, V[v[q], 0], d[v[q], k]), 2, mode='edge'), np.ones(5) / 5, 'valid') for k in range(3)], -1) for q in (~ust, ust)]; t = np.clip((y[m] - orta[ic]) / .010 + .5, 0, 1)[:, None]; kk[m] = e[0][ic] * (1 - t) + e[1][ic] * t
        G['kas'] = kk; O[ad_] = {k: g for k, g in G.items() if np.abs(g).max() > .00025}
    return O
KATLAR = ['ten', 'ust', 'alt', 'kas']
def yaz():
    M = {k: g for k, g in mimik().items() if g}; assert M, 'oyuncak.fbx şekil anahtarı taşımıyor (mimik.py): mimik alanı boş yazılırdı'
    i16 = lambda a: np.round(np.asarray(a) * Q).clip(-32767, 32767).astype('<i2').tobytes()
    with open(YOL, 'wb') as f:
        f.write(b'YAL1' + struct.pack('<BBB4f', len(NOKTA), NA, NY, Y0, Y1, 0, 0))
        for b in NOKTA:
            D, s, E0, E1 = beden(b); c, bo = kafa.bant(b); f.write(b.encode().ljust(20, b'\0') + struct.pack('<13f', s, *E0, *E1, *c, *bo) + i16(D)); print(b, round(s, 3), E1.round(4), np.abs(D).max().round(3))
        f.write(struct.pack('<BBB4f', len(M), KA, KY, KA0, KA1, KY0, KY1))
        for ad_, G in M.items():
            f.write(ad_.encode().ljust(20, b'\0') + struct.pack('<B', sum(1 << KATLAR.index(k) for k in G)))
            for k in KATLAR:
                if k in G: m = float(np.abs(G[k]).max()); f.write(struct.pack('<f', m / 127) + np.round(G[k] / m * 127).astype('i1').tobytes())
            print(ad_, {k: round(float(np.abs(g).max()) * 1000, 1) for k, g in G.items()})
    print(os.path.getsize(YOL))
_a = None
def oku():
    global _a
    if _a is None:
        d = open(YOL, 'rb').read(); n, na, ny = struct.unpack_from('<BBB', d, 4); o = 23; Bd = {}; Mm = {}
        for _ in range(n): ad_ = d[o:o + 20].rstrip(b'\0').decode(); f = struct.unpack_from('<13f', d, o + 20); o += 72; g = np.frombuffer(d, '<i2', na * ny * 3, o).reshape(na, ny, 3) / Q; o += na * ny * 6; Bd[ad_] = (f, g)
        k = struct.unpack_from('<BBB4f', d, o); o += 19
        for _ in range(k[0]):
            ad_ = d[o:o + 20].rstrip(b'\0').decode(); m = d[o + 20]; o += 21; G = {}
            for i in range(4):
                if m >> i & 1: s = struct.unpack_from('<f', d, o)[0]; o += 4; G[i + 1] = np.frombuffer(d, 'i1', KA * KY * 3, o).reshape(KA, KY, 3) * s; o += KA * KY * 3
            Mm[ad_] = G
        _a = Bd, Mm
    return _a
def ornek(G, x, y):   # iki doğrusal; x, y ızgara birimi
    i = np.clip(np.floor(x).astype(int), 0, G.shape[0] - 2); j = np.clip(np.floor(y).astype(int), 0, G.shape[1] - 2); f = np.clip(x - i, 0, 1)[:, None]; g = np.clip(y - j, 0, 1)[:, None]
    return (G[i, j] * (1 - f) + G[i + 1, j] * f) * (1 - g) + (G[i, j + 1] * (1 - f) + G[i + 1, j + 1] * f) * g
MIMIK_BOY = {'oyuncak': 1, 'oyuncak_kadin': 1, 'oyuncak_guclu': .88, 'oyuncak_uzun': 1.1}   # YuzAg.MimikBoy
def uygula(A, b, mim=None):   # A: kit.topla'nın dizileri. mim: 'agiz_ac:1+kas_cat:.5' (Güçlü/Uzun'da yalnız göz ve kaş)
    V, N, U, K, G, O = A; Bd, Mm = oku(); az, y = azy(O); f, D = Bd[b]; s, E0, E1 = f[0], np.array(f[1:4]), np.array(f[4:7]); W = V.copy()
    for p in (mim or '').split('+'):
        if not p or b not in MIMIK_BOY: continue
        ad_, _, w = p.partition(':'); w = float(w or 1) * MIMIK_BOY[b]
        for k, g in Mm.get(ad_, {}).items(): m = K == k; W[m] += w * ornek(g, (az[m] - KA0) / (KA1 - KA0) * (KA - 1), (y[m] - KY0) / (KY1 - KY0) * (KY - 1))
    if b != 'oyuncak': W = W + (V + ornek(D, (az + 180) / 360 * (NA - 1), (y - Y0) / (Y1 - Y0) * (NY - 1)) - V) * G[:, None] + (E1 + (V - E0) * s - V) * (1 - G)[:, None]
    return W
if __name__ == '__main__': yaz()
