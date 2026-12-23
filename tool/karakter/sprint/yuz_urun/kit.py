# Yüz ürünlerinin yapı parçaları (2026-12-22). Sprint başının dinlenme uzayında, metre: x figürün sağı, y yukarı, z ön (yuzkafa.py). Ürün bir kez
# burada modellenir; öbür bedenlere ve yüz mimiklerine alan.py'nin ölçtüğü alanlarla oyunda taşınır (Game/YuzAg.cs).
#   tutam : eğri boyunca yassı mercek kesitli gerçek kıl tutamı (dolap saçlarının tel dokusu, dolap/kitap.py YER)
#   cerceve, cam, sap : gözlük; boru, kure, levha : düdük, maske, bant; yama : yüz yüzeyine oturan ince parça (boya, bant)
import os, sys, math, struct, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, B); sys.path.insert(0, os.path.join(B, '..', 'dolap'))
import yuzkafa as kafa; from kitap import uvyer, YUV
from yuzkafa import AKS
def nrm(v): v = np.asarray(v, float); return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
def sm(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
def cr(Q, t):   # Catmull-Rom, t 0..1
    Q = np.asarray(Q, float); n = len(Q); t = np.asarray(t, float)
    if n == 2: return Q[0] + (Q[1] - Q[0]) * t[..., None]
    G = np.r_[[2 * Q[0] - Q[1]], Q, [2 * Q[-1] - Q[-2]]]; X = t * (n - 1); i = np.clip(np.floor(X).astype(int), 0, n - 2); f = (X - i)[..., None]; a, b, c, d = (G[i + k] for k in range(4))
    return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)

# ---- Sprint yüzünün önden yükseklik haritası (burunsuz ten; burun ayrı ada) ----
_z = None
def _hf():
    global _z
    if _z is None:

        import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector; from scipy.ndimage import gaussian_filter; from scipy.interpolate import RectBivariateSpline
        V, T, U = kafa.bas('oyuncak'); A = adalar(V, T); xs = np.linspace(-.12, .12, 121); ys = np.linspace(.67, .95, 141)
        def harita(mask, yum):
            b = BVHTree.FromPolygons([Vector(v) for v in V], T[mask].tolist(), all_triangles=True); Z = np.full((len(xs), len(ys)), np.nan)
            for i, x in enumerate(xs):
                for j, y in enumerate(ys):
                    h = b.ray_cast(Vector((x, y, .5)), Vector((0, 0, -1)))
                    if h[0] is not None and h[0].z > -.05: Z[i, j] = h[0].z
            from scipy.interpolate import NearestNDInterpolator
            ok = ~np.isnan(Z); I = np.stack(np.meshgrid(xs, ys, indexing='ij'), -1); Z = np.where(ok, Z, NearestNDInterpolator(I[ok], Z[ok])(I)); return gaussian_filter(Z, yum) if yum else Z
        _z = (RectBivariateSpline(xs, ys, harita(A == 'bas', 1.6)), RectBivariateSpline(xs, ys, harita((A == 'bas') | (A == 'burun'), .9)))
    return _z
def adalar(V, T):   # üçgen başına: bas, burun, kulak, diğer (göz, kaş, ağız katmanları)
    q = np.unique(np.round(V * 2e5).astype(int), axis=0, return_inverse=True)[1].ravel(); p = np.arange(q.max() + 1)
    def f(a):
        while p[a] != a: p[a] = p[p[a]]; a = p[a]
        return a
    for t in q[T]: a, c, d = map(f, t); p[c] = a; p[d] = a
    r = np.array([f(i) for i in range(len(p))])[q][T[:, 0]]; ad = np.array(['kat'] * len(T), dtype=object); ids, n = np.unique(r, return_counts=True); buyuk = ids[np.argmax(n)]
    for i in ids:
        k = r == i; v = V[np.unique(T[k])]; a, b = v.min(0), v.max(0)
        ad[k] = 'bas' if i == buyuk else 'burun' if abs(a[0] + b[0]) < .004 and b[2] > .15 and b[0] < .02 and a[1] > .74 else 'kulak' if abs(a[0] + b[0]) > .15 else 'boyun' if a[1] < .70 and b[2] < .1 else 'kat'
    return ad
def z(x, y, burun=False): return _hf()[1 if burun else 0].ev(x, y)
def nor(x, y, burun=False): f = _hf()[1 if burun else 0]; return nrm(np.stack([-f.ev(x, y, dx=1), -f.ev(x, y, dy=1), np.ones_like(np.asarray(x, float))], -1))
def yz(x, y, h=0, burun=False):   # yüzeyde (x, y), h kadar dışa
    x, y = np.broadcast_arrays(np.asarray(x, float), np.asarray(y, float)); p = np.stack([x, y, z(x, y, burun)], -1); return p + nor(x, y, burun) * np.asarray(h, float)[..., None]

_y = None
def yan(az, y, h=0):   # başın çevresinde: azimut (0 ön, + sağ), yükseklik; kulaksız ten yüzeyi
    global _y
    if _y is None:
        import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector; from scipy.ndimage import gaussian_filter; from scipy.interpolate import RectBivariateSpline
        V, T, U = kafa.bas('oyuncak'); b = BVHTree.FromPolygons([Vector(v) for v in V], T[adalar(V, T) == 'bas'].tolist(), all_triangles=True); A, Y = np.linspace(-190, 190, 153), np.linspace(.685, .97, 58); R = np.zeros((len(A), len(Y)))
        for i, a in enumerate(np.radians(A)):
            for j, q in enumerate(Y): d = Vector((math.sin(a), 0, math.cos(a))); o = Vector((0, q, 0)) + d * .4; k = b.ray_cast(o, -d); R[i, j] = .4 - k[3] if k[0] is not None else R[i, j - 1]
        _y = RectBivariateSpline(A, Y, gaussian_filter(R, 1.))
    az, y = np.broadcast_arrays(np.asarray(az, float), np.asarray(y, float)); a = np.radians(az); g = lambda a, y: _y.ev(a, np.clip(y, .685, .97)); r = g(az, y); d = np.stack([np.sin(a), 0 * a, np.cos(a)], -1); p = d * r[..., None]; p[..., 1] = y
    ta = np.stack([np.cos(a), 0 * a, -np.sin(a)], -1); e = 1.; dr = (g(az + e, y) - g(az - e, y)) / np.radians(2 * e); dy = (g(az, y + .003) - g(az, y - .003)) / .006; n = nrm(d - ta * (dr / r)[..., None] - np.array([0, 1., 0]) * dy[..., None])
    return p + n * np.asarray(h, float)[..., None], n

# ---- malzeme: (tür, rgb, saydamlık, parlaklık, metal, ışıma). tür: 0 oyuncunun saç rengi × tel, 1 renk × tel, 2 düz, 3 renk × ürün dokusu,
# 4 forma rengi × ürün dokusu. saydamlık < 1 ya da doku alfası ('a') saydam çizilir.
def sac(h='#5a3a24'): return (0, rgb(h), 1., .4, 0., 0.)
def tel(h, p=.4): return (1, rgb(h), 1., p, 0., 0.)
def duz(h, p=.35, m=0., isi=0., a=1.): return (2, rgb(h), a, p, m, isi)
def doku(h='#ffffff', p=.3, a=1., m=0., isi=0.): return (3, rgb(h), a, p, m, isi)      # a: 1 opak, .99 dokunun alfası
def forma(p=.2, a=.99): return (4, (40, 120, 220), a, p, 0., 0.)
KAT = {'yok': 0, 'ten': 1, 'ust': 2, 'alt': 3, 'kas': 4}

class Urun:
    def __init__(s, tohum=1): s.p = []; s.r = np.random.default_rng(tohum); s.kat = 'ten'; s.capa = None; s.goz = 1.
    # kat: hangi mimik alanını izler; capa: parçanın tamamı bu noktayla birlikte kayar (katı parça); goz: 0 gözlük gibi göze oturur, 1 yüzeyi izler
    def koy(s, V, U, T, mat, N=None, goz=None):
        V = np.asarray(V, float).reshape(-1, 3); T = np.asarray(T, int); U = np.zeros((len(V), 2)) if U is None else np.asarray(U, float).reshape(-1, 2)
        o = V if s.capa is None else np.broadcast_to(np.asarray(s.capa, float), V.shape); g = np.broadcast_to(np.asarray(s.goz if goz is None else goz, float), (len(V),))
        k = [KAT[a] for a in s.kat] if isinstance(s.kat, (list, np.ndarray)) else np.full(len(V), KAT[s.kat])
        s.p.append([V, normal(V, T) if N is None else nrm(N), U, T, mat, np.asarray(k), g, np.array(o)]); return s
    def ag(s, X, U, kapali, mat, uc=None, bas=None, ters=False, goz=None):   # ızgara [R][K][3]; kapali: sütunlar halka
        X = np.asarray(X, float); R, K = X.shape[:2]; V = X.reshape(-1, 3); W = np.zeros((R * K, 2)) if U is None else np.asarray(U, float).reshape(-1, 2); T = []; nk = K if kapali else K - 1
        g = np.repeat(np.asarray(goz, float), K) if goz is not None and np.ndim(goz) else goz
        for i in range(R - 1):
            for k in range(nk): a, b, c, d = i * K + k, i * K + (k + 1) % K, (i + 1) * K + (k + 1) % K, (i + 1) * K + k; T += [(a, b, c), (a, c, d)] if (i + k) % 2 else [(a, b, d), (b, c, d)]
        for q, i in ((uc, R - 1), (bas, 0)):
            if q is None: continue
            V = np.r_[V, [q[0]]]; W = np.r_[W, [q[1]]]; n = len(V) - 1
            if g is not None and np.ndim(g): g = np.r_[g, g[i * K]]
            for k in range(nk): e = (i * K + k, i * K + (k + 1) % K, n); T.append(e if i else (e[1], e[0], e[2]))
        T = np.array(T); T = T[:, ::-1] if ters else T; return s.koy(V, W, T, mat, None, g)
    # tutam: Q eğri noktaları. w, d: t → yarı genişlik, yarı kalınlık. dis: dışa bakan yön (nokta başına ya da tek)
    def tutam(s, Q, w, d, mat, yer=None, HN=8, K=7, dis=None, burgu=0, v0=0., v1=1., sivri=.25, alt=.5, goz=None):
        t = np.linspace(0, 1, HN) ** .92; M = cr(Q, t); Tn = nrm(np.gradient(M, axis=0)); w = np.array([w(x) for x in t]); d = np.array([d(x) for x in t]); yer = yer or s.renk()
        if dis is None: n0 = nor(M[:, 0], M[:, 1])
        else: dis = np.asarray(dis, float); n0 = np.broadcast_to(dis, M.shape) if dis.ndim == 1 else cr(dis, t)
        N = nrm(n0 - Tn * (n0 * Tn).sum(1)[:, None]); Bn = np.cross(Tn, N); X, U = [], []; ph = np.arange(K) * 2 * np.pi / K
        for i in range(HN):
            b = burgu * t[i]; c, q = np.cos(b), np.sin(b); n, bb = N[i] * c + Bn[i] * q, Bn[i] * c - N[i] * q; co = np.cos(ph); co = np.where(co > 0, co, co * alt)
            X.append(M[i] + n * (d[i] * co)[:, None] + bb * (w[i] * np.sin(ph))[:, None]); u = np.abs(np.where(ph > np.pi, ph - 2 * np.pi, ph)) / np.pi; U.append([uvyer(yer, x, v0 + (v1 - v0) * t[i]) for x in u])
        return s.ag(X, U, True, mat, (M[-1] + (M[-1] - M[-2]) * sivri, uvyer(yer, .35, v1)), (M[0], uvyer(yer, .35, v0)), goz=goz)
    def renk(s): return YUV[s.r.integers(len(YUV))]
    # boru: eğri boyunca dairesel ya da yassı kesit. r: sayı ya da t → (yan, dik); ust: kesitin dik ekseni
    def boru(s, Q, r, mat, HN=12, K=8, kapali=False, ust=(0, 1, 0), kup=0, uv=None, kapak=True, goz=None, ham=False):
        Q = np.asarray(Q, float); t = np.linspace(0, 1, HN); M = Q if ham else cr(Q, t); HN = len(M); t = np.linspace(0, 1, HN); G = np.gradient(np.r_[M[-2:-1], M, M[1:2]] if kapali else M, axis=0); Tn = nrm(G[1:-1] if kapali else G)
        n0 = np.asarray(ust, float); n0 = np.broadcast_to(n0, M.shape); N = nrm(n0 - Tn * (n0 * Tn).sum(1)[:, None]); Bn = np.cross(Tn, N); ph = (np.arange(K) + .5) * 2 * np.pi / K; co, si = np.cos(ph), np.sin(ph)
        if kup: k = (np.abs(co) ** kup + np.abs(si) ** kup) ** (-1 / kup); co, si = co * k, si * k
        X, U = [], []
        for i in range(HN): a, b = (r(t[i]) if callable(r) else (r if isinstance(r, tuple) else (r, r))); X.append(M[i] + N[i] * (b * co)[:, None] + Bn[i] * (a * si)[:, None]); U.append([(uv(j / K, t[i]) if uv else (0, 0)) for j in range(K)])
        ka = not kapali and kapak; return s.ag(X, U, True, mat, (M[-1], U[-1][0]) if ka else None, (M[0], U[0][0]) if ka else None, goz=goz)
    def kure(s, c, r, mat, K=16, R=10, M=None, uv=None):   # r: (x, y, z) yarıçapları
        r = np.broadcast_to(np.asarray(r, float), (3,)); a = np.linspace(0, np.pi, R + 1)[1:-1]; p = np.arange(K) * 2 * np.pi / K; X = np.array([[(np.sin(i) * np.sin(j), np.cos(i), np.sin(i) * np.cos(j)) for j in p] for i in a]) * r
        q = np.array([[0, r[1], 0], [0, -r[1], 0]]); f = (lambda v: v @ np.asarray(M).T + c) if M is not None else (lambda v: v + c); U = None if uv is None else [[uv(x) for x in y] for y in X / r]
        return s.ag(f(X), U, True, mat, (f(q[1]), (0, 0) if uv is None else uv(np.array([0, -1, 0]))), (f(q[0]), (0, 0) if uv is None else uv(np.array([0, 1, 0]))), ters=True)
    # kapalı levha: ön yüz ızgarası F [R][K][3] dış yön D ile kal kadar kalınlaşır (kenarı yuvarlak)
    def bilgi(s): return sum(len(p[0]) for p in s.p), sum(len(p[3]) for p in s.p)
    def ayna(s, i0=0):   # i0'dan sonraki parçaların x aynası
        for V, N, U, T, m, k, g, o in list(s.p[i0:]): a = np.array([-1, 1, 1]); s.p.append([V * a, N * a, U, T[:, ::-1], m, k, g, o * a])
        return s
def normal(V, T):   # aynı yerdeki köşeler ortak normal alır (dikiş görünmez)
    f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); q = np.unique(np.round(V * 1e6).astype(int), axis=0, return_inverse=True)[1].ravel(); N = np.zeros((q.max() + 1, 3))
    for j in range(3): np.add.at(N, q[T[:, j]], f)
    return nrm(N)[q]
def disa(V, N, T):   # sarım denetimi: oyunda arka yüz çizilmez. Kapalı parça hacmine, açık parça (cam, kabuk, yama) başın ortasına göre dışa bakar
    t = np.unique(np.round(V * 1e6).astype(int), axis=0, return_inverse=True)[1].ravel()[T]; t = t[(t[:, 0] != t[:, 1]) & (t[:, 1] != t[:, 2]) & (t[:, 0] != t[:, 2])]; e = {tuple(x) for x in np.r_[t[:, :2], t[:, 1:], t[:, [2, 0]]].tolist()}
    f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); c = V.mean(0) if sum((b, a) not in e for a, b in e) < 3 else np.array([0, .80, 0]); d = (f * (V[T].mean(1) - c)).sum() < 0
    k = (np.einsum('ij,ij->i', f, N[T].mean(1)).sum() < 0) != d; return (-N if k else N), (T[:, ::-1] if d else T)

# BSA4: 'BSA4', köşe u16, alt ağ u8, kutu 6×f32, konum u16×3, normal i8×3, uv u16×2, kat u8, göz ağırlığı u8, örnek noktası (azimut, yükseklik)
# u16×2; alt ağ: tür u8, rgb u8×3, saydamlık/parlaklık/metal/ışıma u8×4, üçgen u16, dizin u16×3. Sarım Unity'nin (saat yönü ön yüz).
AZ0, AZ1, YB0, YB1 = -180., 180., .60, .96
def azy(o): return np.degrees(np.arctan2(o[:, 0], o[:, 2])), o[:, 1]
def topla(u):
    M = []; [M.append(p[4]) for p in u.p if p[4] not in M]; M.sort(key=lambda m: (m[2] < 1, m[0])); k = 0; A = [[] for _ in range(6)]; I = {m: [] for m in M}
    for V, N, U, T, m, kt, g, o in u.p:
        N, T = disa(V, N, T)
        for a, x in zip(A, (V, N, U, kt, g, o)): a.append(x)
        I[m].append(T + k); k += len(V)
    return [np.concatenate(a) for a in A], [(m, np.concatenate(I[m])) for m in M]
def guvenli(N, V, T):   # Sıfır normal ya da bir üçgende tam karşıt iki normal: ara değer sıfırdan geçer, ekranda NaN olur, son işlem onu siyah lekeye büyütür (şapkalarda görüldü, 2026-12-23)
    N = nrm(N)
    for _ in range(6):
        k = 0
        for a, b in ((0, 1), (1, 2), (2, 0)):
            for i, j in T[(N[T[:, a]] * N[T[:, b]]).sum(1) < -.94][:, (a, b)]:
                if N[i] @ N[j] > -.94: continue
                p = np.cross(N[i], V[j] - V[i]); p = p if np.linalg.norm(p) > 1e-7 else np.cross(N[i], (0, 1, .1)); p = nrm(p); k += 1
                for q in (i, j): N[q] = nrm(N[q] + .3 * p)
        if not k: break
    assert (np.linalg.norm(N, axis=1) > .5).all(); return N
def yaz(ad, u):
    (V, N, U, K, G, O), L = topla(u); n = len(V); N = guvenli(N, V, np.concatenate([t for _, t in L])); a, b = V.min(0), V.max(0); assert n < 65535, n
    az, y = azy(O); q = lambda x, lo, hi: np.round(np.clip((x - lo) / (hi - lo), 0, 1) * 65535).astype('<u2'); u8 = lambda x: int(round(min(1, max(0, x)) * 255))
    with open(AKS + ad + '.bytes', 'wb') as f:
        f.write(b'BSA4' + struct.pack('<BHB', 0, n, len(L)) + a.astype('<f4').tobytes() + b.astype('<f4').tobytes() + np.round((V - a) / np.maximum(b - a, 1e-9) * 65535).astype('<u2').tobytes() + np.round(N * 127).astype('i1').tobytes()
                + np.round(np.clip(U, 0, 1) * 65535).astype('<u2').tobytes() + K.astype('u1').tobytes() + np.round(G * 255).astype('u1').tobytes() + np.stack([q(az, AZ0, AZ1), q(y, YB0, YB1)], 1).tobytes())
        for m, T in L: f.write(struct.pack('<8BH', m[0], *m[1], u8(m[2]), u8(m[3]), u8(m[4]), u8(m[5]), len(T)) + T.astype("<u2").tobytes())
    return n, sum(len(T) for _, T in L), os.path.getsize(AKS + ad + '.bytes')
