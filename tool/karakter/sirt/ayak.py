# Dolap ayakkabıları (Aksesuar.Ayak çerçevesi: köken ekipman ayakkabısının taban ortası, +y yukarı, +z burun, birim ayakkabı boyu).
# Kalıp ../ayakkabi.py ile aynı: bilek ağzı çoraba, konç baldıra, taban zemine #323'te ölçülen yere oturur. Burada yüzeyi dokulanır:
# desen, pikselin ayaktaki gerçek yerine (x, y, z) göre boyanır, dikiş ve şerit her yerde aynı kalınlıkta çıkar. x boy biriminde yazılır,
# bitir() ene böler. Sol ve sağ aynı ağ.
from kalip import *
from tuval import *
from esya import donel, deri_boya
G = 'spine_03'; EN = .53; BZ = -.25; CR = .155; PI = np.pi
YARI = np.array([(-.50, .135), (-.38, .165), (-.22, .175), (-.05, .172), (.12, .200), (.26, .215), (.38, .205), (.50, .165)])
def iz(a, s=1., tas=0.):
    ca, sa = np.cos(a), np.sin(a); z = .5 * np.sign(ca) * abs(ca) ** .82; x = np.interp(z, YARI[:, 0], YARI[:, 1]) * np.sign(sa) * abs(sa) ** .80; x, z = x * s, z * s; nx, nz = x / .04, z / .25; k = np.maximum(np.hypot(nx, nz), 1e-9); return x + nx / k * tas, z + nz / k * tas
class Son:
    def __init__(s, y0=.12, topuk=.44, yan=.40, on=.47, burun=.14, rx=.180, rz=.200, bz=BZ, sis=0., yay=.03, dik=.17): s.__dict__.update(locals())
    def nokta(s, a, t):
        a, t = np.broadcast_arrays(np.asarray(a, float), np.asarray(t, float)); ca, sa = np.cos(a), np.sin(a); f, h = sm(0, 1, ca), sm(0, 1, -ca); v = 1 - f - h; x, z = iz(a); y0 = s.y0 + s.yay * sm(.25, .5, z); d = nr(np.stack([x / .2, 0 * x, z / .5], -1)); S_ = lambda *k: np.stack(np.broadcast_arrays(*k), -1)
        P0 = S_(x, y0, z); P3 = S_(s.rx * sa, f * s.on + h * s.topuk + v * s.yan, s.bz + s.rz * ca); P1 = S_(x, y0 + f * s.burun + (h + v) * s.dik, z) + d * (.02 + s.sis); P2 = S_(P3[..., 0] + v * d[..., 0] * (.02 + s.sis), P3[..., 1] - f * .075 - h * .10 - v * .11, P3[..., 2] + f * .20 - h * (.03 + s.sis * .5)); q = 1 - t
        return sum(w[..., None] * P for w, P in ((q ** 3, P0), (3 * q * q * t, P1), (3 * q * t * t, P2), (t ** 3, P3)))
    def nor(s, a, t): e = 2e-3; a, t = np.broadcast_arrays(np.asarray(a, float), np.asarray(t, float)); return nr(np.cross(s.nokta(a + e, t) - s.nokta(a - e, t), s.nokta(a, np.minimum(1, t + e)) - s.nokta(a, np.maximum(0, t - e))))
    def ust(s, a, t, d=0.): return s.nokta(a, t) + s.nor(a, t) * np.asarray(d, float)[..., None]
    def pik(s, t, yer):
        """bölge pikselleri: açı, yol (0 taban, 1 ağız) ve ayaktaki yer"""
        U, V = t.ag(yer); a = (U - .5) * 2 * PI; b = np.clip(1 - V, 0, 1); n = 4; X = s.nokta(a[::n, ::n], b[::n, ::n]); h, w = U.shape; from scipy.ndimage import map_coordinates as mc; i, j = np.mgrid[0:h, 0:w] / n; X = np.stack([mc(X[..., k], [i, j], order=1, mode='nearest') for k in range(3)], -1); return a, b, X[..., 0], X[..., 1], X[..., 2]
    def saya(s, u, yer, K=36, m=9, d=0.): # ek yeri topukta
        q = np.linspace(-1, 1, K + 1); a = PI * (q - .10 * np.sin(2 * PI * q)); b = np.linspace(0, 1, m + 1); A, T_ = np.meshgrid(a, b); X = s.ust(A, T_, d); return koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, 1 - T_), [0, .2, -.02])
    def agiz(s, u, yer, r=.026, K=28, m=6, dy=0., y=None, dalga=None):   # dolgulu kenar ve çoraba inen iç duvar
        a = np.linspace(-PI, PI, K + 1); c = (s.nokta(a, 1.) if y is None else y) + [0, dy, 0]; d = nr(np.stack([np.sin(a) / s.rx, 0 * a, np.cos(a) / s.rz], -1)); b = -PI * .35 + PI * 1.45 * np.linspace(0, 1, m + 1); X = [c + d * (r * np.cos(q)) + [0, r * np.sin(q), 0] for q in b]; k = CR - .012; X.append(np.stack([np.sin(a) * k, X[-1][:, 1] - .07, BZ + np.cos(a) * k], -1)); X = np.array(X); v = np.r_[np.linspace(0, .7, m + 1), 1]
        A, V = np.meshgrid(a, v); return koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, V), None, yon=np.concatenate([np.tile(d, (m // 2 + 1, 1, 1)), np.tile(d * -.2 + [0, 1, 0], (m + 2 - m // 2 - 1, 1, 1))]))
    def konc(s, u, yer, y1, rx1, rz1, z1, K=32, m=5, bel=0.):
        a = np.linspace(-PI, PI, K + 1); p = s.nokta(a, 1.); X = []
        for t in np.linspace(0, 1, m + 1): g = sm(0, 1, t); e = 1 - bel * np.sin(PI * t); X.append(np.stack([np.sin(a) * (s.rx + (rx1 - s.rx) * g) * e, p[:, 1] + (y1 - p[:, 1]) * t, s.bz + (z1 - s.bz) * g + np.cos(a) * (s.rz + (rz1 - s.rz) * g) * e], -1))
        X = np.array(X); A, V = np.meshgrid(a, np.linspace(1, 0, m + 1)); koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, V), [0, .6, BZ]); return X[-1]
    def yuka(s, u, yer, uc, r=.030, ic=.10, K=28):   # konç ağzı: yastıklı bant, içi baldıra iner
        a = np.linspace(-PI, PI, K + 1); uc = np.stack([np.interp(a, np.linspace(-PI, PI, len(uc)), uc[:, j]) for j in range(3)], -1); d = nr((uc - [0, 0, BZ]) * [1, 0, 1]); X = [uc + d * (r * .75 * np.cos(q)) + [0, r * np.sin(q), 0] for q in np.linspace(-1.3, 2.7, 7)]; X.append(np.stack([uc[:, 0] * .74, uc[:, 1] - ic, BZ + (uc[:, 2] - BZ) * .74], -1)); X = np.array(X); A, V = np.meshgrid(a, np.r_[np.linspace(0, .75, 7), 1]); koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, V), None, yon=np.concatenate([np.tile(d, (4, 1, 1)), np.tile(d * -.2 + [0, 1, 0], (4, 1, 1))]))
    def kabuk(s, u, yer, sinir, d=.012, K=16, m=5):
        """sayanın üstüne oturan parça: sinir(q) → (a, t0, t1), q -1..1; kenarı yuvarlanıp yüzeye iner"""
        q = np.linspace(-1, 1, K + 1); a, t0, t1 = sinir(q); b = np.r_[0, .06, np.linspace(.2, .8, m - 2), .94, 1]; A = np.tile(a, (len(b), 1)); T_ = t0 + (t1 - t0) * b[:, None]; D = np.full(A.shape, d); D[[0, -1]] = -.004; D[:, [0, -1]] = -.004; X = s.ust(A, np.clip(T_, 0, 1), D); return koy(u, X, u.t.uv(yer, np.tile(q * .5 + .5, (len(b), 1)), np.tile(1 - b[:, None], (1, K + 1))), [0, .2, -.02])
    def serit(s, u, yer, Q, en=.016, kal=.008, d=.012, vs=1.):
        """yüzeyi izleyen yassı bağcık: Q [(a, t, ek yükseklik)]"""
        Q = np.array(Q, float); X = s.ust(Q[:, 0], Q[:, 1], d + Q[:, 2]); N = s.nor(Q[:, 0], Q[:, 1]); return kurdele(u, yer, X, N, en, kal, vs)
def kurdele(u, yer, X, N, en, kal, vs=1.):   # altıgen kesitli yassı şerit
    T_ = nr(np.gradient(X, axis=0)); B = nr(np.cross(N, T_)); N = np.cross(T_, B); kes = np.array([(-1, 0), (-.62, 1), (.62, 1), (1, 0), (0, -.6), (-1, 0)]); en = np.broadcast_to(en, (len(X),)); V = X[:, None] + B[:, None] * (kes[None, :, :1] * en[:, None, None]) + N[:, None] * kes[None, :, 1:] * kal; U, W = np.meshgrid(np.linspace(0, 1, 6), np.linspace(0, 1, len(X)) * vs); V2 = V.reshape(-1, 3); Tr = izgara(len(X), 6); m = X[:, None].repeat(6, 1).reshape(-1, 3); n = np.cross(V2[Tr[:, 1]] - V2[Tr[:, 0]], V2[Tr[:, 2]] - V2[Tr[:, 0]]); Tr = Tr if (n * (V2[Tr].mean(1) - m[Tr].mean(1))).sum() > 0 else Tr[:, ::-1]; u.ek(V2, u.t.uv(yer, U, W), Tr, G)
def koy(u, X, U, c, yon=None):   # ızgara; sarım c'den ya da verilen yönden dışa
    V = X.reshape(-1, 3); T = izgara(*X.shape[:2]); n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T, n = T[np.linalg.norm(n, axis=1) > 1e-9], n[np.linalg.norm(n, axis=1) > 1e-9]; D = V[T].mean(1) - np.array(c) if yon is None else yon.reshape(-1, 3)[T].mean(1); u.ek(V, U, T if (n * D).sum() > 0 else T[:, ::-1], G); return X
def taban(u, yan, alt, kat, yay=.03, altyay=.018, K=36, s=1.):
    """kat [(taşma, y)]: yan yüz dokusunda v boyunca; alt yüz düz izdüşümle"""
    q = np.linspace(-1, 1, K + 1); a = PI * (q - .10 * np.sin(2 * PI * q)); X = []
    for i, (t, y) in enumerate(kat): x, z = iz(a, s, t); X.append(np.stack([x, y + (altyay if y <= kat[0][1] + 1e-6 else yay) * sm(.25, .5, z), z], -1))
    X = np.array(X); L = np.r_[0, np.cumsum(np.hypot(*np.diff(np.array(kat, float), axis=0).T))]; A, V = np.meshgrid(a, 1 - L / L[-1]); koy(u, X, u.t.uv(yan, A / (2 * PI) + .5, V), [0, kat[len(kat) // 2][1], 0])
    if alt: R = np.array([np.stack([X[0][:, 0] * r, X[0][:, 1] * 1., X[0][:, 2] * r], -1) for r in (1, .55, 0)]); R[1:, :, 1] = kat[0][1] + altyay * sm(.25, .5, R[1:, :, 2]); koy(u, R, u.t.uv(alt, .5 + R[..., 0] / .46, .5 - R[..., 2] / 1.06), None, yon=np.tile([0, -1., 0], R.shape[:2] + (1,)))
def bitir(u):
    for p in u.p: p['V'] = p['V'] / [EN, 1, 1]; p['cap'] = None
    y = min(p['V'][:, 1].min() for p in u.p); assert y > -.003, (u.id, y); u.ayak = True; return u
def teker_deseni(t, yer, c, k, ad='zikzak'):   # dış taban: tırtık
    u, v = t.ag(yer); t.boya(yer, c); x, y = u * 12, v * 28
    f = abs(((y + abs((x % 2) - 1) * 1.2) % 1) - .5) if ad == 'zikzak' else np.minimum(abs((x % 1) - .5), abs((y % 1) - .5)); o = sm(.10, .16, f); t.boya(yer, k, 1 - o); t.yuk(yer, 5 * o); t.carp(yer, .92 + .14 * t.gur(yer, 9, 18, 4))
def bagla(k, u, yer, tt, a1, en=.016, d=.012, a2=None, fiyonk=True, uc=.13):
    """çapraz bağcık, üstte fiyonk"""
    n = len(tt); a2 = a1 if a2 is None else a2; A = np.linspace(a1, a2, n); q = np.linspace(-1, 1, 6)
    k.serit(u, yer, [(A[0] * x, tt[0], .004 * (1 - x * x)) for x in q], en, d=d, vs=.4)
    for i in range(n - 1):
        for y in (-1, 1): k.serit(u, yer, [(y * (A[i] * (1 - (x + 1) / 2) * 1 - A[i + 1] * (x + 1) / 2) if False else y * (A[i] * (1 - x) / 2 - A[i + 1] * (1 + x) / 2), tt[i] + (tt[i + 1] - tt[i]) * (x + 1) / 2, .004 + .007 * (1 - x * x) * (y > 0)) for x in q], en, d=d, vs=.5)
    if fiyonk:
        p, N = k.ust(0., tt[-1], d + .016), k.nor(0., tt[-1]); x = np.array([1., 0, 0]); up = nr(np.cross(x, N)); up = up if up[1] > 0 else -up; u.kure(p, (.026, .022, .024), yer, 8, 6, G)
        for sg in (-1, 1):
            b = np.linspace(0, 1, 9); w = np.sin(PI * b); L = p + x * sg * (uc * 1.05 * np.sin(PI * b * .5 + 0) * (1 - .0 * b))[:, None] * np.sin(PI * b)[:, None] ** .8 + up * ((.030 * np.sin(2 * PI * b)) - .018 * w)[:, None] + N * (.012 + .018 * w)[:, None]; kurdele(u, yer, L, np.tile(nr(N + up * .3), (9, 1)), en * .8, .007, 1.)
            e = np.linspace(0, 1, 5); L = p + x * sg * (uc * .62 * e)[:, None] - up * (uc * .62 * e ** 1.3)[:, None] + N * (.006 - .012 * e ** 2)[:, None]; kurdele(u, yer, L, np.tile(N, (5, 1)), en * .75, .006, .6)
def bag_boya(t, yer, c='#f7f5ee', k='#c9c6bb'):
    u, v = t.ag(yer); t.boya(yer, c); w = abs((((u * 3 + v * 26) % 1) - .5)) + abs((((-u * 3 + v * 26) % 1) - .5)); t.boya(yer, k, .5 * sm(.35, .75, w)); t.yuk(yer, 3 * w)
def dolgu_boya(t, yer, c, ic='#2a2f45', dik=None):   # yastıklı ağız: dışı kumaş, içi astar
    u, v = t.ag(yer); t.boya(yer, c); t.boya(yer, ic, sm(.62, .70, v)); t.kumas(yer, 160, .06, .8); t.carp(yer, 1 - .45 * sm(.70, 1, v))
    if dik: t.dikis(yer, v - .08, u, dik, .03, 46)
def tuy_top(x, y, r):   # tüy top simgesi: (mantar, tüyler) örtmeleri
    m = np.hypot(x, y + r * .55) - r * .36; t_ = (y + r * .35) / (r * 1.25); g = np.clip(.30 + .50 * t_, 0, 1) * r; e = np.maximum(abs(x) - g, np.maximum(-(y + r * .35), y - r * .9 + .22 * r * abs(np.sin(x / np.maximum(g, 1e-6) * PI * 1.5)))); return m, e
def kutu2(x, y, w, y0, r):   # y0 üstünde, yarı eni w olan köşesi yuvarlak alan
    dx, dy = x - w + r, y0 + r - y; return np.minimum(np.maximum(dx, dy), 0) + np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)) - r
def kanvas():
    """Kanvas: lacivert bez, beyaz kauçuk burun ve taban, kırmızı şerit"""
    t = Tuval(tohum=61); t.bolge('saya', 0, 0, 512, 224).bolge('yan', 0, 224, 512, 304).bolge('burun', 0, 304, 224, 400).bolge('alt', 224, 304, 424, 512).bolge('bag', 424, 304, 480, 512).bolge('agiz', 0, 400, 224, 448).bolge('dil', 0, 448, 128, 512).bolge('arma', 128, 448, 192, 512); u = Urun('kanvas', t); k = Son(y0=.11, burun=.12, dik=.15)
    L, B, K = '#2b4688', '#f5f2ea', '#e2413f'; a, b, x, y, z = k.pik(t, 'saya'); ax = abs(x); t.boya('saya', gecis([(0, '#263f7d'), (.5, '#3355a0'), (1, '#2b4688')], b)); t.kumas('saya', 210, .13, 1.6); t.carp('saya', .90 + .18 * t.gur('saya', 10, 5, 5))
    aa = abs(a); d2 = kutu2(aa * .19, b * .30, .118, .125, .030); band = sm(.004, -.004, d2); t.carp('saya', 1 + .12 * band); t.yuk('saya', 3 * band); t.dikis('saya', d2 + .012, a, B, .0045, 30); t.dikis('saya', d2 + .024, a, B, .0045, 30); t.boya('saya', '#16244c', sm(.004, -.004, kutu2(aa * .19, b * .30, .056, .142, .02)))
    for q in (.50, .60, .70, .80, .90):
        for r, c in ((.0150, '#e9ecef'), (.0075, '#11182e')): t.boya('saya', c, sm(.003, -.003, np.hypot((aa - .46) * .19, (b - q) * .26) - r))
    hz = z + .20; dk = hz + .55 * (y - .2); t.dikis('saya', np.where(b > .02, dk, 9), y, B, .0055, 26); t.dikis('saya', np.where(b > .02, dk + .016, 9), y, B, .0055, 26); t.carp('saya', 1 - .09 * sm(.0, -.012, dk)); hl = ax - .040; ht = sm(.004, -.004, hl) * (z < -.3); t.boya('saya', B, ht); t.dikis('saya', np.where(z < -.3, hl + .008, 9), y, '#9aa3b5', .004, 26); t.boya('saya', K, ht * sm(.030, .024, abs(b - .72))); t.carp('saya', 1 - .28 * sm(.10, 0, b)); t.dikis('saya', b - .955, a / (2 * PI), B, .010, 60)
    U, V = t.ag('yan'); t.boya('yan', B); t.boya('yan', K, sm(.018, .0, abs(V - .40) - .055)); t.boya('yan', '#25356b', sm(.014, .0, abs(V - .60) - .018)); t.yuk('yan', -2 * sm(.03, .01, abs(abs(V - .40) - .075))); o = (V > .70) * abs(np.sin(U * PI * 90)); t.yuk('yan', 2.2 * o); t.carp('yan', 1 - .10 * (V > .70) * (1 - o)); t.carp('yan', .95 + .07 * t.gur('yan', 24, 4, 4)); t.carp('yan', 1 - .16 * sm(.12, 0, V))
    U, V = t.ag('burun'); t.boya('burun', B); w = V; r = sm(.02, .01, abs(w - .86) - .055) * .0; g = (w > .70); p = np.minimum(abs(((U * 44 + w * 16) % 1) - .5), abs(((U * 44 - w * 16) % 1) - .5)); t.yuk('burun', 2.4 * sm(.05, .2, p) * sm(.68, .72, w)); t.carp('burun', 1 - .12 * sm(.2, .05, p) * sm(.68, .72, w)); t.boya('burun', '#25356b', sm(.014, .004, abs(w - .67) - .008)); t.carp('burun', .95 + .07 * t.gur('burun', 8, 5, 4)); t.dikis('burun', w - .06, U, '#b9b4a6', .018, 40)
    teker_deseni(t, 'alt', '#b5703c', '#8a5128'); bag_boya(t, 'bag'); dolgu_boya(t, 'agiz', L, '#dfe4ee', B); t.boya('dil', '#2f4c94'); t.kumas('dil', 60, .10, 1.2); U, V = t.ag('dil'); t.dikis('dil', np.minimum(np.minimum(U, 1 - U), V) - .10, U + V, B, .025, 14)
    U, V = t.ag('arma'); t.boya('arma', B); xx, yy = (U - .5) * 2, (.5 - V) * 2; rr = np.hypot(xx, yy); t.boya('arma', K, sm(.03, -.03, abs(rr - .80) - .055)); m, e = tuy_top(xx, yy + .02, .62); t.boya('arma', L, sm(.03, -.03, e)); t.boya('arma', K, sm(.03, -.03, m)); t.yuk('arma', 3 * sm(.03, -.03, np.minimum(e, m)))
    taban(u, 'yan', 'alt', [(-.006, 0), (.012, .010), (.016, .034), (.016, .066), (.0145, .070), (.0145, .076), (.016, .080), (.014, .122), (.006, .130), (-.03, .130)], .02, .008); k.saya(u, 'saya', 40, 9); k.agiz(u, 'agiz', .021)
    k.kabuk(u, 'burun', lambda q: (q * 1.02, 0 * q, .37 * np.sqrt(np.maximum(0, 1 - (q * .93) ** 2 * .80))), .010, 16, 5); k.kabuk(u, 'dil', lambda q: (q * .22, 0 * q + .50, 0 * q + 1.), .006, 6, 5); q = np.linspace(-.2, .2, 3)
    dl = k.ust(q, 1., .010); C = np.array([dl, dl + [0, .050, -.004], dl + [0, .085, .012], dl + [0, .080, .026], dl + [0, .045, .018], dl + [0, .0, .014]]); C[:, :, 0] *= np.array([1, 1.15, 1.05, 1.05, 1.15, 1])[:, None]; koy(u, C, t.uv('dil', np.tile([0, .5, 1], (6, 1)), np.tile(np.array([.4, .2, 0, 0, .2, .4])[:, None], (1, 3))), None, yon=np.concatenate([np.tile([0, 0, -1.], (2, 3, 1)), np.tile([0, 1., 0], (1, 3, 1)), np.tile([0, .3, 1.], (3, 3, 1))]))
    bagla(k, u, 'bag', (.50, .60, .70, .80, .90), .47, .0135, .010)
    for sg in (-1, 1): p, n = k.ust(sg * 2.05, .60, .002), k.nor(sg * 2.05, .60); u.disk(p, n, .058, .010, 'arma', K=16, bombe=.25, w=G)
    return bitir(u)

def tuy_fircasi(t, yer, koyu, orta, acik, n=1500, boy=.12, tohum=3): kurk(t, yer, koyu, orta, acik, n, boy, tohum, 3.2, .35)
def ordek_terlik():
    """Ördek terlik: peluş sarı ördek, turuncu taban ve gaga"""
    t = Tuval(tohum=62); t.bolge('saya', 0, 0, 512, 192).bolge('bas', 0, 192, 256, 384).bolge('gaga', 256, 192, 384, 288).bolge('yan', 256, 288, 512, 336).bolge('alt', 384, 336, 512, 512).bolge('agiz', 0, 384, 256, 432).bolge('kanat', 0, 432, 128, 512).bolge('goz', 128, 432, 208, 512).bolge('tuy', 256, 336, 384, 400).bolge('ped', 256, 400, 384, 512); u = Urun('ordek_terlik', t); k = Son(y0=.07, burun=.17, dik=.19, topuk=.41, yan=.40, on=.45, sis=.030); S = ('#ffb21c', '#ffd130', '#ffea78')
    for yer, n, L in (('saya', 5200, .085), ('bas', 3200, .075), ('kanat', 900, .20), ('tuy', 500, .3)): tuy_fircasi(t, yer, *S, n, L); t.C[t.dil(yer)] = t.C[t.dil(yer)] * .42 + hx('#ffd52f') * .58; t.H[t.dil(yer)] *= .28
    a, b, x, y, z = k.pik(t, 'saya'); t.boya('saya', '#f59a1a', .45 * sm(.16, 0, b)); t.boya('saya', '#fff0a0', .25 * sm(.5, .9, b) * sm(.3, -.1, z)); U, V = t.ag('bas'); t.boya('bas', '#f59a1a', .35 * sm(.62, 1, V))
    for sg in (-1, 1): t.boya('bas', '#ff9c5a', .55 * sm(.055, .015, np.hypot((U - .5 - sg * .150), (V - .60) * .62)))
    U, V = t.ag('gaga'); t.boya('gaga', gecis([(0, '#ffa53a'), (.5, '#ff8420'), (1, '#d9600f')], V)); t.carp('gaga', .95 + .08 * t.gur('gaga', 5, 5, 3)); [t.boya('gaga', '#a8450a', sm(.030, .012, np.hypot(U - .5 - q * .055, (V - .33) * .6))) for q in (-1, 1)]
    U, V = t.ag('yan'); t.boya('yan', '#ff8a2a'); t.carp('yan', .95 + .08 * t.gur('yan', 30, 4, 3)); t.dikis('yan', V - .34, U, '#ffd9a0', .05, 50); t.carp('yan', 1 - .2 * sm(.6, 1, V)); teker_deseni(t, 'alt', '#ff9a3f', '#d96a16', 'kare'); U, V = t.ag('kanat'); t.dikis('kanat', np.hypot((U - .5) * 2, (V - .5) * 2) - .8, np.arctan2(U - .5, V - .5) / 6.28, '#c98712', .03, 18)
    dolgu_boya(t, 'agiz', '#ffcd38', '#fff3c4'); U, V = t.ag('agiz'); t.yuk('agiz', 4 * t.gur('agiz', 60, 10, 3)); xx, yy = [(q - .5) * 2 for q in t.ag('goz')]; t.boya('goz', '#15131a'); t.boya('goz', '#5a3a20', sm(.75, .45, np.hypot(xx, yy - .25)) * .6); t.boya('goz', '#ffffff', sm(.05, -.05, np.hypot(xx + .28, yy + .34) - .24)); t.boya('goz', '#ffffff', .8 * sm(.04, -.04, np.hypot(xx - .30, yy - .30) - .11))
    taban(u, 'yan', 'alt', [(-.014, 0), (.010, .010), (.018, .034), (.014, .062), (.004, .080), (-.03, .080)], .02, .010); k.saya(u, 'saya', 40, 9); k.agiz(u, 'agiz', .034, 28, 7)
    h = np.array([0, .405, .262]); R = np.array([.158, .150, .152]); a, p = np.meshgrid(np.linspace(-PI, PI, 25), np.linspace(0, PI, 14)); X = np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1) * (1 + .07 * np.exp(-((p - 1.75) / .35) ** 2) * abs(np.sin(a)) ** 1.5 * (np.cos(a) > 0))[..., None] * R + h; koy(u, X, t.uv('bas', a / (2 * PI) + .5, p / PI), h)
    def gaga(y, w, l, k_, eg, ac):   # yassı, ucu kalkık kaşık
        q, b = np.meshgrid(np.linspace(0, 1, 8), np.linspace(0, 2 * PI, 17)); e = w * np.interp(q, [0, .35, .7, .9, 1], [.72, .80, 1, .78, .06]); H = k_ * np.interp(q, [0, .5, .9, 1], [1.25, .75, .5, .1]); X = np.stack([e * np.sin(b), y + H * np.cos(b) + eg * q ** 2, .375 + l * q], -1); koy(u, X, t.uv('gaga', b / (2 * PI), ac + (1 - ac) * (.5 - .5 * np.cos(b))), None, yon=np.stack([np.sin(b) / w, np.cos(b) / k_, 0 * q], -1))
    gaga(.388, .092, .150, .034, .028, 0); gaga(.352, .070, .110, .018, -.006, .5)
    for sg in (-1, 1):
        d = nr([sg * .52, .30, .80]); u.disk(h + d * R * .985, d, .036, .020, 'goz', K=16, bombe=.5, w=G, oran=(.85, 1.1))
        for m_, (yy, zz, r, e) in enumerate(((.265, -.03, .150, 0), (.225, -.07, .125, .0), (.190, -.10, .095, 0))):   # üç katlı kanat
            p = k.ust(sg * (PI / 2 + .12 + m_ * .10), .62 - .14 * m_, .012 + .010 * (2 - m_)); n = k.nor(sg * (PI / 2 + .1), .6); u.disk(p, n, r * .72, .024, 'kanat', up=(0, .25, -1.), K=18, bombe=.5, w=G, oran=(.55, 1.05))
    for j, (x0, y1, z1, r) in enumerate(((0, .470, -.590, .034), (-.045, .430, -.575, .028), (.045, .430, -.575, .028))): u.boru([(x0 * .4, .30, -.455), (x0 * .8, .36, -.535), (x0, y1, z1)], lambda q, r=r: r * (1.5 - 1.25 * q ** 1.5), 'tuy', 8, 6, G)
    for j, (x0, y1) in enumerate(((0, .640), (-.035, .610), (.035, .610))): u.boru([(x0 * .3, .535, .255), (x0 * .8, .59, .245), (x0 * 1.4, y1, .215 - .01 * j)], lambda q: .020 * (1.15 - q), 'tuy', 6, 5, G)
    return bitir(u)
def paten():
    """Tekerlekli paten: kırmızı deri bot, krem yaka ve bağcık, çelik plaka, dört poliüretan teker, burun freni"""
    t = Tuval(tohum=63); t.bolge('saya', 0, 0, 512, 176).bolge('konc', 0, 176, 384, 256).bolge('plaka', 384, 176, 512, 256).bolge('teker', 0, 256, 160, 416).bolge('lastik', 160, 256, 384, 304).bolge('celik', 160, 304, 288, 368).bolge('fren', 288, 304, 384, 400).bolge('bag', 448, 256, 512, 512).bolge('yaka', 160, 400, 448, 464).bolge('dil', 0, 416, 160, 512).bolge('taban', 160, 464, 448, 512).bolge('kosele', 384, 256, 448, 400); u = Urun('paten', t); k = Son(y0=.21, burun=.10, dik=.11, topuk=.46, yan=.45, on=.48, rx=.186, rz=.205, yay=.01); K, KR, B = '#d8322f', '#f6ecd6', '#fdfaf2'
    a, b, x, y, z = k.pik(t, 'saya'); aa = abs(a); t.boya('saya', gecis([(0, '#b72320'), (.45, '#e03a34'), (1, '#d2302c')], b)); g = t.gur('saya', 110, 52, 3); t.carp('saya', .95 + .09 * g); t.yuk('saya', 1.1 * g)
    ax_ = abs(x); kr = z + .5 * abs(y - .26) - .27; t.boya('saya', KR, sm(.004, -.004, -kr) * (b < .60) * 1.); t.dikis('saya', np.where(b < .62, kr + .012, 9), y, '#ffd9c8', .0045, 24); t.dikis('saya', np.where(b < .6, kr - .012, 9), y, '#b99a6a', .0045, 24)
    d2 = kutu2(aa * .19, b * .30, .118, .115, .030); band = sm(.004, -.004, d2); t.boya('saya', '#a81f1f', .55 * band * (z < .25)); t.yuk('saya', 3 * band); t.dikis('saya', d2 + .012, a, '#ffd9c8', .0045, 30); t.boya('saya', KR, sm(.004, -.004, kutu2(aa * .19, b * .30, .052, .135, .02)))
    s_ = abs(z + .10 + .55 * (y - .30)); 
    for q, w_ in ((0., .020), (.055, .012)): e = abs(z + .06 + q + .60 * (y - .30)) - w_; t.boya('saya', KR, sm(.004, -.003, e) * (b > .06) * (aa > .75) * (aa < 2.4)); t.dikis('saya', np.where((aa > .75) & (aa < 2.4), e + .004, 9), y, '#b99a6a', .003, 30)
    tk = z + .36 + .10 * np.sin(PI * np.clip((y - .2) / .28, 0, 1)); t.boya('saya', '#a81f1f', .8 * sm(.004, -.004, tk)); t.dikis('saya', tk + .012, y, '#ffd9c8', .0045, 24); hs = np.where(z < -.3, ax_ - .042, 9); t.boya('saya', KR, sm(.004, -.004, hs) * (y > .40)); t.dikis('saya', np.where(y > .40, hs + .008, 9), y, '#b99a6a', .0035, 24); t.carp('saya', 1 - .30 * sm(.12, 0, b))
    U, V = t.ag('konc'); a2 = abs((U - .5) * 2 * PI); t.boya('konc', K); g = t.gur('konc', 82, 24, 3); t.carp('konc', .95 + .09 * g); t.yuk('konc', 1.1 * g); fo = a2 - .60; t.boya('konc', '#a81f1f', .55 * sm(.02, -.02, fo)); t.dikis('konc', (fo + .07) * .19, V, '#ffd9c8', .0045, 9); t.boya('konc', KR, sm(.02, -.02, a2 - .28)); hs = (PI - a2) * .19 - .042; t.boya('konc', KR, sm(.004, -.004, hs)); t.dikis('konc', hs + .008, V, '#b99a6a', .0035, 12)
    for yer, q0 in (('saya', (.50, .62, .74, .86)), ('konc', (.75, .25))):
        for q in q0:
            D = np.hypot((aa - .46) * .19, (b - q) * .26) if yer == 'saya' else np.hypot((a2 - .46) * .19, (V - q) * .14)
            for r, c in ((.0165, '#e8c25a'), (.0080, '#3a1512')): t.boya(yer, c, sm(.003, -.003, D - r))
    U, V = t.ag('plaka'); t.boya('plaka', gecis([(0, '#d9dee6'), (.5, '#9aa3b0'), (1, '#6c7583')], V)); t.carp('plaka', .93 + .12 * t.gur('plaka', 3, 40, 3)); [t.boya('plaka', '#454d5a', sm(.05, .03, np.hypot((U - p) * 1.6, V - q))) for p in (.2, .8) for q in (.2, .8)]
    xx, yy = [(q - .5) * 2 for q in t.ag('teker')]; r = np.hypot(xx, yy); an = np.arctan2(xx, yy); t.boya('teker', gecis([(0, '#8f98a6'), (.14, '#dfe4ea'), (.20, '#5a6270'), (.24, '#dfe4ea'), (.34, '#aeb6c2'), (.36, '#4a505c'), (.40, '#ffe9b8'), (.86, '#fff3d6'), (1, '#e7cf98')], r)); t.boya('teker', '#3aa7c9', sm(.02, .0, abs(r - .66) - .035)); t.boya('teker', '#454d5a', sm(.03, -.03, np.hypot(r - .29, .29 * np.sin(an * 3)) - .035) * (np.cos(an * 6) > 0)); t.yuk('teker', -6 * sm(.02, .0, abs(r - .38) - .015))
    U, V = t.ag('lastik'); t.boya('lastik', '#fff1d0'); t.carp('lastik', .92 + .12 * t.gur('lastik', 20, 8, 4)); t.boya('lastik', '#c9b488', .35 * sm(.30, .12, abs(V - .5))); t.boya('celik', '#aab2be'); U, V = t.ag('celik'); t.carp('celik', .8 + .4 * abs(np.sin(V * 40)) * .4 + .1); U, V = t.ag('fren'); t.boya('fren', '#e9d9b4'); t.boya('fren', '#c8463c', sm(.02, -.02, V - .55)); t.carp('fren', .9 + .15 * t.gur('fren', 9, 9, 4))
    bag_boya(t, 'bag', B); dolgu_boya(t, 'yaka', KR, '#fff8ea', '#c9a56a'); U, V = t.ag('yaka'); t.yuk('yaka', 5 * abs(np.sin(U * PI * 20)) ** .5); t.carp('yaka', .86 + .16 * abs(np.sin(U * PI * 20)) ** .4); deri_boya(t, 'dil', '#f2e4c8', '#c9a56a'); U, V = t.ag('taban'); t.boya('taban', '#7a4a2a'); t.boya('taban', '#c99a5e', sm(.02, -.02, abs(V - .5) - .16)); t.dikis('taban', V - .5, U, '#fff3d6', .05, 70); t.boya('kosele', '#6a4024')
    def tek(x0, x1, z, r, yy=.085, K=18, yan='teker', sirt='lastik'):
        c = (x0 + x1) / 2; w = (x1 - x0) / 2; an = np.linspace(0, 2 * PI, K + 1); H = [(-.62, .0), (-.70, .30), (-1, .42), (-1, .84), (-.80, .97), (.0, 1.), (.80, .97), (1, .84), (1, .42), (.70, .30), (.62, 0)]
        X = np.array([np.stack([0 * an + c + q * w, yy + r * e * np.cos(an), z + r * e * np.sin(an)], -1) for q, e in H]); E = np.array([e for _, e in H])
        for i0, i1, yer, yo in ((0, 5, yan, -1), (4, 7, sirt, 0), (6, 11, yan, 1)): Y = X[i0:i1]; e = E[i0:i1, None]; Uv = t.uv(yer, .5 + e * np.sin(an) * .5, .5 - e * np.cos(an) * .5) if yo else t.uv(yer, np.tile(an / (2 * PI), (3, 1)), np.tile(np.array([0, .5, 1])[:, None], (1, K + 1))); n = np.stack([0 * an + yo * 2, np.cos(an), np.sin(an)], -1); koy(u, Y, Uv, None, yon=np.tile(n, (len(Y), 1, 1)))
    for z0 in (-.30, .30):
        u.boru([(-.235, .085, z0), (.235, .085, z0)], .016, 'celik', 8, 2, G); u.boru([(-.10, .085, z0), (0, .105, z0), (.10, .085, z0)], lambda q: .030 + .016 * np.sin(PI * q), 'plaka', 8, 5, G); u.boru([(0, .10, z0 - np.sign(z0) * .0), (0, .172, z0 - np.sign(z0) * .06)], lambda q: .040 + .035 * q, 'plaka', 10, 4, G)
        for sg in (-1, 1): tek(sg * .178 - .046, sg * .178 + .046, z0, .0845)
    taban(u, 'plaka', None, [(-.075, .160), (-.050, .158), (-.046, .172), (-.050, .186)], .0, .0, 28); taban(u, 'taban', 'kosele', [(-.010, .180), (.006, .184), (.008, .206), (.0, .216), (-.03, .216)], .01, .01, 36)
    u.boru([(0, .165, .40), (0, .150, .465), (0, .128, .500)], .022, 'celik', 8, 4, G); u.boru([(0, .128, .488), (0, .098, .518), (0, .070, .545)], lambda q: .042 + .006 * np.sin(PI * q), 'fren', 12, 5, G)
    k.saya(u, 'saya', 40, 9); uc = k.konc(u, 'konc', .60, .196, .208, -.25, 32, 4, .02); k.yuka(u, 'yaka', uc, .034, .09, 32)
    bagla(k, u, 'bag', (.50, .62, .74, .86), .47, .0145, .010, fiyonk=False); f = lambda a_, y_: np.array([np.sin(a_) * (.190), y_, BZ + np.cos(a_) * .206])
    for y0, y1 in ((.475, .515), (.515, .555)):
        for yo in (-1, 1): q = np.linspace(-1, 1, 6); X = np.array([f(yo * .46 * e, y0 + (y1 - y0) * (e + 1) / 2) for e in q]); N = nr(np.array([[np.sin(yo * .46 * e), .1, np.cos(e * .46)] for e in q])); kurdele(u, 'bag', X + N * (.010 + .006 * (1 - q[:, None] ** 2) * (yo > 0)), N, .0145, .007, .5)
    p = f(0, .560) + [0, 0, .018]; N = np.array([0, .15, 1.]); u.kure(p, (.024, .020, .018), 'bag', 8, 6, G)
    for sg in (-1, 1): w = np.linspace(0, 1, 9); L = p + np.stack([sg * .125 * np.sin(PI * w) ** .8 * np.sin(PI * w * .5) ** .3, .030 * np.sin(2 * PI * w) - .035 * np.sin(PI * w), .012 + .022 * np.sin(PI * w)], -1); kurdele(u, 'bag', L, np.tile(nr(N), (9, 1)), .012, .006, 1.); w = np.linspace(0, 1, 5); L = p + np.stack([sg * .085 * w, -.12 * w ** 1.2, .010 + .045 * w], -1); kurdele(u, 'bag', L, np.tile(nr(N), (5, 1)), .011, .006, .6)
    return bitir(u)
