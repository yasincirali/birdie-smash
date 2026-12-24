# Panda, Robot, Kedi, Tavşan gövdeleri (2026-12-23, yasin: "kararsız kaldıklarını da iyileştir"). bpy gerekmez: numpy ile kurulur, var olan
# <ad>.fbx'in yalnız gövde, forma ve kulak ağlarına yazılır (yaz.py); iskelet, klip payı, raket, ayakkabı, bant ve bileklik aynı kalır.
# Korunanlar (oyun kodu bunlara göre ayarlı): baş elipsoidi, göz yeri ve boyu, bilek kalınlığı, atlasın alt 3/8'indeki renk hücreleri.
# Gövde gerçek kıyafet giyer: tişört (forma rengi) + şort + şeritler. Eklemler kol ağzında ve paçada gizlenir. x sağ, y ön, z yukarı (metre).
import os, sys, functools, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(B, '..', 'sirt')]
from beden import model, KAR
from scipy.spatial import cKDTree
def nr(v): v = np.asarray(v, float); return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
def sm(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def cr(Q, n):   # Catmull-Rom, n örnek
    Q = np.asarray(Q, float); m = len(Q); X = np.linspace(0, m - 1, n); i = np.clip(np.floor(X).astype(int), 0, m - 2); f = (X - i)[:, None]; P = np.r_[[2 * Q[0] - Q[1]], Q, [2 * Q[-1] - Q[-2]]]; a, b, c, d = (P[i + k] for k in range(4))
    return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)
BAS_C, BAS_R = np.array((0, .015, .895)), np.array((.200, .185, .175))
# atlas (1024²): üstteki 1024 × 640 boyalı bölgeler, altta eski renk hücreleri (8 × 8 düzeninde aynı UV)
YER = dict(bas=(0, 0, 640, 400), kol=(640, 0, 832, 256), bacak=(832, 0, 1024, 256), el=(640, 256, 832, 400), kuyruk=(832, 256, 1024, 400), kulak=(0, 400, 224, 640), sort=(224, 400, 640, 640),
           goz=(640, 400, 768, 528), burun=(768, 400, 896, 528), serit=(896, 400, 1024, 464), serit2=(896, 464, 1024, 528), tel=(640, 528, 896, 640), ek=(896, 528, 1024, 640))
def uv(ad, u, v, pay=3.):
    x0, y0, x1, y1 = YER[ad]; return np.stack([(x0 + pay + np.clip(u, 0, 1) * (x1 - x0 - 2 * pay)) / 1024, 1 - (y0 + pay + np.clip(v, 0, 1) * (y1 - y0 - 2 * pay)) / 1024], -1)
@functools.lru_cache(None)
def kemikler():
    m = model('panda'); K = {}
    for g in m.geo.values():
        for b, (_, _, T) in g['cl'].items(): K.setdefault(b, np.linalg.inv(T)[:3, 3])
    for k in 'lr':
        for f in ('index', 'middle', 'ring', 'pinky', 'thumb'): a, b = K['%s_02_%s' % (f, k)], K['%s_03_%s' % (f, k)]; K['%s_uc_%s' % (f, k)] = b + (b - a) * .95
    return K
H = lambda b: kemikler()[b]
AD_K = sorted(b for b in kemikler() if '_uc_' not in b)
@functools.lru_cache(None)
def _giysi():   # Sprint'in giysi ağırlığı (aynı iskelet, aynı dinlenme pozu): tişört, kolluk, şort, bacak ve kol
    m = model('oyuncak'); V, W = [], []
    for a in ('sp_tisort__forma', 'sp_kolluk__forma', 'sp_sort__sort', 'sp_bacak__deri', 'sp_kol__deri'):
        g = m.geo[a]; w = np.zeros((len(g['V']), len(AD_K)))
        for b, (ix, wt, _) in g['cl'].items():
            if b in AD_K: w[ix, AD_K.index(b)] += wt
        V.append(g['V']); W.append(w)
    return cKDTree(np.concatenate(V)), np.concatenate(W)
def giysi(P, yan=None):   # yan: kol/paça için yalnız o taraf
    t, W = _giysi(); d, i = t.query(P, k=10); q = 1 / (d + .012) ** 2; w = (W[i] * q[..., None]).sum(1)
    if yan: w[:, [j for j, b in enumerate(AD_K) if b.endswith('_' + ('l' if yan == 'r' else 'r'))]] = 0
    return w / w.sum(1)[:, None]
def tek(b, n): w = np.zeros((n, len(AD_K))); w[:, AD_K.index(b)] = 1; return w
class Ag:
    def __init__(s): s.V, s.T, s.U, s.W, s.S, s.n = [], [], [], [], [], 0
    def ek(s, V, T, U, W, duz=False):   # U köşe başına ya da (üçgen, 3, 2)
        V = np.asarray(V, float).reshape(-1, 3); T = np.asarray(T, int); U = np.asarray(U, float); U = U.reshape(-1, 2)[T] if U.shape[:2] != (len(T), 3) else U
        W = tek(W, len(V)) if isinstance(W, str) else np.asarray(W, float); s.V.append(V); s.T.append(T + s.n); s.U.append(U); s.W.append(W); s.S.append(np.full(len(T), duz)); s.n += len(V); return s
    def son(s): return [np.concatenate(a) for a in (s.V, s.T, s.U, s.W, s.S)]
    # halkalı yüzey: X [R, K, 3] sütunlar kapalı; uv'si dikişte ayrı. bas/son: kapak noktası
    def halka(s, X, UV, W, bas=None, son=None, ters=False, dis=None):
        X = np.asarray(X, float); R, K = X.shape[:2]; V = X.reshape(-1, 3); T, U = [], []
        for i in range(R - 1):
            for k in range(K):
                k2 = (k + 1) % K; q = [(i, k, k), (i, k2, k + 1), (i + 1, k2, k + 1), (i + 1, k, k)]
                for t in (((0, 1, 2), (0, 2, 3)) if (i + k) % 2 else ((0, 1, 3), (1, 2, 3))): T.append([q[j][0] * K + q[j][1] for j in t]); U.append([UV(q[j][2] / K, q[j][0] / (R - 1)) for j in t])
        W = W(V) if callable(W) else tek(W, len(V)) if isinstance(W, str) else np.asarray(W, float)
        for p, i, v in ((bas, 0, 0.), (son, R - 1, 1.)):
            if p is None: continue
            V = np.r_[V, [p]]; W = np.r_[W, W[i * K:i * K + K].mean(0)[None]]
            for k in range(K): t = [i * K + k, i * K + (k + 1) % K, len(V) - 1]; w = [UV(k / K, v), UV((k + 1) / K, v), UV((k + .5) / K, v)]; T.append(t if i else t[::-1]); U.append(w if i else w[::-1])
        T, U = np.array(T), np.array(U); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); c = V[T].mean(1); g = (m * (c - (V.mean(0) if dis is None else dis(c)))).sum() < 0
        if g ^ ters: T, U = T[:, ::-1], U[:, ::-1]
        return s.ek(V, T, U, W)
    def boru(s, Q, r, UV, W, K=10, n=None, bas=True, son=True, yassi=1., ust=(0, 0, 1), sivri=.6, ters=False):   # r: sayı dizisi (yol boyunca) ya da işlev
        Q = np.asarray(Q, float); M = cr(Q, n) if n else Q; n = len(M); t = np.linspace(0, 1, n); r = np.array([r(x) for x in t]) if callable(r) else np.interp(t, np.linspace(0, 1, len(r)), r); G = nr(np.gradient(M, axis=0)); u = np.zeros((n, 3)); y = np.asarray(ust, float); u[0] = nr(y - G[0] * (y @ G[0]))
        for i in range(1, n): u[i] = nr(u[i - 1] - G[i] * (u[i - 1] @ G[i]))
        b = np.cross(G, u); a = np.arange(K) * 2 * np.pi / K; X = M[:, None] + (u[:, None] * np.cos(a)[None, :, None] * yassi + b[:, None] * np.sin(a)[None, :, None]) * r[:, None, None]
        D = cKDTree(M); return s.halka(X, UV, W, M[0] - G[0] * r[0] * sivri if bas else None, M[-1] + G[-1] * r[-1] * sivri if son else None, ters, lambda c: M[D.query(c)[1]])
    def top(s, c, r, UV, W, K=12, R=8, eks=None, sekil=None):   # elipsoit; eks satırları x, y, z
        c = np.asarray(c, float); r = np.broadcast_to(np.asarray(r, float), (3,)); E = np.eye(3) if eks is None else np.asarray(eks, float); p = np.linspace(0, np.pi, R + 1)[1:-1]; a = np.arange(K) * 2 * np.pi / K
        X = np.stack([np.outer(np.sin(p), np.sin(a)), np.outer(np.sin(p), np.cos(a)), np.outer(np.cos(p), np.ones(K))], -1); X = X if sekil is None else sekil(X); return s.halka((X * r) @ E + c, lambda u, v: UV(u, (1 + v * (R - 2)) / R), W, (np.array([0, 0, r[2]])) @ E + c, (np.array([0, 0, -r[2]])) @ E + c)
def ayna(ag, i0):   # i0'dan sonraki parçaların sol eşi
    es = [AD_K.index(b[:-1] + {'l': 'r', 'r': 'l'}[b[-1]]) if b[-2:] in ('_l', '_r') else i for i, b in enumerate(AD_K)]
    for V, T, U, W, S in list(zip(ag.V, ag.T, ag.U, ag.W, ag.S))[i0:]: ag.ek(V * [-1, 1, 1], (T - T.min())[:, ::-1], U[:, ::-1], W[:, es], S[0])
def yuz(x, z, e=0.):   # baş yüzeyinin önü ve normali
    x, z = np.broadcast_arrays(np.asarray(x, float), np.asarray(z, float)); y = BAS_R[1] * np.sqrt(np.maximum(0, 1 - (x / BAS_R[0]) ** 2 - ((z - BAS_C[2]) / BAS_R[2]) ** 2)); n = nr(np.stack([x / BAS_R[0] ** 2, y / BAS_R[1] ** 2, (z - BAS_C[2]) / BAS_R[2] ** 2], -1)); return np.stack([x, BAS_C[1] + y, z], -1) + n * np.asarray(e, float)[..., None], n
def yama(ag, x, z, rx, rz, UV, kal=.010, e=0., K=12, R=6):   # yüzeye oturan yassı oval; UV düzlemsel (u sağa, v aşağı)
    c, n = yuz(x, z, e); t1 = nr(np.cross(n, (0, 0, 1))); t2 = np.cross(t1, n); p = np.linspace(0, np.pi / 2 * 1.10, R); a = np.arange(K) * 2 * np.pi / K; X = c + (np.outer(np.sin(p[1:]), np.sin(a))[..., None] * t1 * rx + np.outer(np.sin(p[1:]), np.cos(a))[..., None] * t2 * rz + (np.cos(p[1:]) * kal)[:, None, None] * n)
    V = np.r_[X.reshape(-1, 3), [c + n * kal]]; T = []; r = R - 1
    for i in range(r - 1):
        for k in range(K): A, B_, C, D = i * K + k, i * K + (k + 1) % K, (i + 1) * K + (k + 1) % K, (i + 1) * K + k; T += [(A, B_, C), (A, C, D)]
    T += [(len(V) - 1, (k + 1) % K, k) for k in range(K)]; T = np.array(T); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); g = (m * (V[T].mean(1) - (c - n * kal))).sum(1) < 0; T[g] = T[g][:, ::-1]
    q = V - c; ag.ek(V, T, UV(.5 + q @ t1 / rx * .5, .5 - q @ t2 / rz * .5), 'head'); return ag.n - len(V), ag.n
# ---- baş: elipsoit + yumuşak kabartılar; göz çevresi eski yüzeyde kalır ----
KABARTI = {'kedi': [(.030, .858, .044, .036, .015), (-.030, .858, .044, .036, .015), (0, .822, .040, .022, .006)], 'tavsan': [(.026, .852, .036, .030, .011), (-.026, .852, .036, .030, .011)], 'panda': [(0, .856, .060, .038, .013)], 'robot': []}
YANAK = {'kedi': .012, 'tavsan': .006, 'panda': .014, 'robot': 0.}
def bas_nokta(ad, az, el):   # az 0 ön (+ sağ), el kutuptan (radyan)
    d = np.stack([np.sin(el) * np.sin(az), np.sin(el) * np.cos(az), np.cos(el)], -1)
    if ad == 'robot': d = d / (np.abs(d) ** 2.7).sum(-1, keepdims=True) ** (1 / 2.7); d = d * [.98, .97, .97]
    p = BAS_C + d * BAS_R; n = nr(d / BAS_R); e = np.zeros(p.shape[:-1])
    for x, z, rx, rz, h in KABARTI[ad]: e = e + h * np.exp(-(((p[..., 0] - x) / rx) ** 2 + ((p[..., 2] - z) / rz) ** 2) * 1.2) * (p[..., 1] > 0)
    yk = YANAK[ad] * np.exp(-((p[..., 2] - .835) / .050) ** 2) * sm(.35, .9, abs(np.sin(az))); return p + n * e[..., None] + np.stack([np.sign(d[..., 0]) * yk, 0 * yk, -.3 * yk], -1)
def bas_uv(u, v): a = 2 * u - 1; return a * np.pi * np.abs(a) ** .45, v * np.pi   # yüze daha çok piksel: az = ±π·|a|^1.45
def bas(ag, ad, K=28, R=15):
    a = np.linspace(-1, 1, K + 1)[:-1]; e = np.linspace(0, 1, R + 1)[1:-1]; A, E_ = np.meshgrid(a, e); az, _ = bas_uv((A + 1) / 2, 0); X = bas_nokta(ad, az, E_ * np.pi)
    ag.halka(X, lambda u, v: uv('bas', u, (1 + v * (R - 2)) / R, 1.), 'head', bas_nokta(ad, np.array(0.), np.array(0.)), bas_nokta(ad, np.array(0.), np.array(np.pi)))
# ---- kol, bacak, el ----
def zincir_w(P, kem, har):   # kemik zinciri ağırlığı: köşenin zincir boyunca izdüşümü
    N = np.array([H(k) for k in kem] + [H(kem[-1]) + nr(H(kem[-1]) - H(kem[-2])) * .1]); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(N, axis=0), axis=1))]; en, s = np.full(len(P), 9.), np.zeros(len(P))
    for i in range(len(N) - 1): d = N[i + 1] - N[i]; t = np.clip(((P - N[i]) @ d) / (d @ d), 0, 1); q = np.linalg.norm(P - N[i] - t[:, None] * d, axis=1); k = q < en; en[k] = q[k]; s[k] = L[i] + t[k] * (L[i + 1] - L[i])
    W = np.zeros((len(P), len(AD_K))); W[:, AD_K.index(kem[0])] = 1
    for j in range(1, len(kem)): u = sm(L[j] - har, L[j] + har, s); W *= (1 - u)[:, None]; W[:, AD_K.index(kem[j])] += u
    return W
def kol(ag, r0, rd, r1, K=10, n=8):
    a, b, c = H('upperarm_r'), H('lowerarm_r'), H('hand_r'); ag.boru([a + (b - a) * .10, a + (b - a) * .55, b, b + (c - b) * .5, c + (c - b) * .02], [r0, r0, rd, (rd + r1) / 2 * 1.06, r1], lambda u, v: uv('kol', u, v), lambda V: zincir_w(V, ('upperarm_r', 'lowerarm_r', 'hand_r'), .026), K, n, ust=(0, 1, 0))
def bacak(ag, r0, rd, r1, K=12, n=8):
    a, b, c = H('thigh_r'), H('calf_r'), H('foot_r'); ag.boru([a + (b - a) * .25, a + (b - a) * .70, b, b + (c - b) * .40, c + (c - b) * -.10, c + (c - b) * .10], [r0, r0 * .97, rd, rd * 1.06, r1 * 1.02, r1], lambda u, v: uv('bacak', u, v), lambda V: zincir_w(V, ('thigh_r', 'calf_r', 'foot_r'), .030), K, n, ust=(0, 1, 0))
PARMAK = (('index', .0172), ('middle', .0178), ('ring', .0172), ('pinky', .0156), ('thumb', .0190))
def el(ag, robot=False):
    bil, orta = H('hand_r'), H('middle_01_r'); a = nr(orta - bil); r = H('index_01_r') - H('pinky_01_r'); gen = np.linalg.norm(r); r = nr(r - a * (r @ a)); n = np.cross(a, r); L = np.linalg.norm(orta - bil)
    ag.top(bil + a * L * .50, (gen * .5 + .018, .0255, L * .70), lambda u, v: uv('el', u, .02 + .46 * v), 'hand_r', 11, 6, (r, n, a))
    for f, rr in PARMAK:
        P = np.array([H('%s_%s_r' % (f, k)) for k in ('01', '02', '03', 'uc')]); P[0] = P[0] - nr(P[1] - P[0]) * (.008 if f != 'thumb' else .0); kem = ('%s_01_r' % f, '%s_02_r' % f, '%s_03_r' % f)
        if f == 'thumb': P[0] = P[0] * .75 + (bil + a * L * .45) * .25
        ag.boru(P, [rr * .98, rr * 1.03, rr * 1.0, rr * .92] if not robot else [rr * .95, rr * 1.02, rr * .98, rr * .92], lambda u, v: uv('el', u, .54 + .44 * v), lambda V, kem=kem: zincir_w(V, kem, .007), 7, 5, bas=False, sivri=.75, ust=(0, 0, 1))
# ---- kıyafet ----
def govde_halka(z, sis=1.):
    Z = [.385, .400, .430, .480, .530, .580, .615, .643, .665, .682, .694]; rx = np.interp(z, Z, [.157, .159, .163, .167, .165, .163, .160, .147, .122, .092, .070]); ry = np.interp(z, Z, [.128, .130, .135, .139, .135, .126, .115, .103, .089, .076, .067]); cy = np.interp(z, Z, [-.004, -.003, .001, .004, .002, -.003, -.007, -.008, -.006, .000, .004]); g = 1 + (sis - 1) * np.exp(-((z - .47) / .09) ** 2); return rx * g, ry * g, cy
def govde_w(P):   # gövde kumaşı belden koltuk altına kadar kolu izlemez
    W = giysi(P); a = [j for j, b in enumerate(AD_K) if 'arm' in b or 'hand' in b]; W[:, a] *= sm(.575, .635, P[:, 2])[:, None]; e = 1 - W.sum(1); D = (('pelvis', .37), ('spine_01', .44), ('spine_02', .50), ('spine_03', .62))
    for (p, za), (q, zb) in zip(D, D[1:]): u = sm(za, zb, P[:, 2]); k = (P[:, 2] >= za) & (P[:, 2] < zb) | ((q == 'spine_03') & (P[:, 2] >= zb)); W[k, AD_K.index(p)] += (e * (1 - u))[k]; W[k, AD_K.index(q)] += (e * u)[k]
    return W / W.sum(1)[:, None]
def desen_govde(X, V, T):   # forma deseni yerleşimi (tool/karakter/forma/yerlesim.py): ön panel u 0–.5, arka .5–1, v .17–.98; içe aktarımda UV2'ye geçer
    R, K = X.shape[:2]; k = T % K; dk = k.max(1) - k.min(1) > K // 2; k = np.where(dk[:, None] & (k < K // 2), k + K, k); a = k / K * 2 * np.pi; m = a.mean(1, keepdims=True) % (2 * np.pi); on = np.cos(m) > 0
    q = np.where(on, (a + np.pi) % (2 * np.pi) - np.pi, a % (2 * np.pi) - np.pi) / (np.pi / 2); q = np.where(on, q, -q); z = V[T][..., 2]; h = (z - .392) / (.691 - .392); v = .185 + .775 * h; en = np.interp(v, [.50, .70, .90], [.215, .200, .150]); return np.stack([np.where(on, .25, .75) + np.clip(q, -1, 1) * en, v], -1)
def tisort(ag, sis=1., K=24):
    Z = np.array([.392, .394, .415, .445, .485, .530, .575, .610, .634, .654, .673, .691]); a = np.arange(K) * 2 * np.pi / K; X = []
    for i, z in enumerate(Z):
        rx, ry, cy = govde_halka(z, sis); q = np.sign(np.sin(a)) * np.abs(np.sin(a)) ** .92; f = .0045 * np.sin(5 * a + z * 30) * np.sin(3 * a - z * 47 + 1.) * sm(.66, .60, z) * sm(.39, .43, z)   # hafif kumaş kıvrımı
        if i == 0: rx, ry = rx - .010, ry - .010
        X.append(np.stack([(rx + f) * q, cy + (ry + f) * np.cos(a), np.full(K, z) - (.010 * np.cos(a) - .004) * sm(.46, .40, z) + .016 * np.exp(-((a - np.pi) / .30) ** 2) * sm(.45, .40, z)], -1))
    X = np.array(X); ag.halka(X, lambda u, v: (u, v), govde_w, dis=lambda c: c * [0, 0, 1]); ag.U[-1] = desen_govde(X, ag.V[-1], ag.T[-1] - (ag.n - len(ag.V[-1])))
    # kolluk ve biyesi üst kolla tek parça döner, iç ucu omuz ekleminin çevresinde yuvarlak: kol gövdenin önüne geçince kumaş çökmez, biye kumaşı delmez
    a, b = H('upperarm_r'), H('lowerarm_r'); d = nr(b - a); ag.boru([a - d * .041 - [0, 0, .002], a - d * .008 - [0, 0, .002], a + d * .034, a + d * .074, a + d * .076, a + d * .062], [.042, .0585, .0650, .0705, .0640, .0600], lambda u, v: (.012 + .46 * u, np.interp(v, [0, .6, .8, 1], [.018, .118, .124, .150])), 'upperarm_r', 13, None, son=False, ust=(0, 1, 0), sivri=.42); i = len(ag.V) - 1; ayna(ag, i); ag.U[-1] = ag.U[-1] + [.5, 0]
def serit(ag, X, dis_, kal, UV, W):   # kenar biyesi: X [K, 3] kapalı çizgi, dis_ [K, 3] dışa, yukarı/aşağı eksen e
    e = nr(np.cross(np.roll(X, -1, 0) - np.roll(X, 1, 0), dis_)); P = np.array([X + e * a * kal + dis_ * b * kal for a, b in ((-1.15, -.4), (-.7, .75), (.7, .75), (1.15, -.4))]); ag.halka(P, UV, W, dis=lambda c: X[cKDTree(X).query(c)[1]] - dis_[cKDTree(X).query(c)[1]] * kal * 2)
def boyun(ag, rx, ry, cy, K=16):   # yakayı dolduran boyun: alt iki halka yakanın ağırlığıyla yürür (her duruşta yakaya değer), üst halka başla döner (çenenin altından çıkmaz)
    a = np.arange(K) * 2 * np.pi / K; q = np.stack([np.sin(a), np.cos(a)], -1); X = np.array([np.concatenate([q * (rx * o, ry * p) + (0, c), (z - e * np.cos(a))[:, None]], -1) for o, p, c, z, e in ((.97, .95, cy, .670, .010), (.985, .985, cy, .691, .010)) + BOGAZ])
    G = giysi(X[:2].reshape(-1, 3)); n, h = tek('neck_01', K), tek('head', K); ag.halka(X, lambda u, v: uv('tel', u, .5 + .3 * v), np.concatenate([G, .5 * G[K:] + .5 * n, .5 * n + .5 * h, h]), dis=lambda c: c * [0, 0, 1])
BOGAZ = ((.95, .97, .005, .706, .005), (.99, 1.03, .017, .728, .0), (1.0, 1.04, .020, .752, .0))   # üst üç halka (en, derinlik, öne kayma, yükseklik): neredeyse yaka kadar geniş; baş geriye yatınca külah gibi sivrilmez
def kiyafet(ag, sis=1., dolu=False):   # gövde atlasındaki parçalar: boyun, yaka, kol ağzı, şort. dolu: boyun yakayı doldurur (0: 24 Aralık öncesi ince boyun, yalnız ölçmek için)
    K = 20; a = np.arange(K) * 2 * np.pi / K; rx, ry, cy = govde_halka(.689); X = np.stack([rx * np.sin(a), cy + ry * np.cos(a), .690 - .010 * np.cos(a)], -1); D = nr(np.stack([np.sin(a) / rx, np.cos(a) / ry, 0 * a + 6], -1)); serit(ag, X, D, .0105, lambda u, v: uv('serit', (u * 4) % 1.0001, v), giysi); ag.yaka = ag.n - len(ag.V[-1]), ag.n
    if dolu: boyun(ag, rx, ry, cy)
    else: ag.boru([(0, .0, .660), (0, .006, .705), (0, .012, .760)], [.060, .064, .092], lambda u, v: uv('tel', u, .5 + .3 * v), lambda V: np.stack([tek('neck_01', 1)[0] * w + tek('spine_03', 1)[0] * (1 - w) for w in sm(.655, .70, V[:, 2])]), 12, None, False, False, ust=(0, 1, 0))
    ag.boyun = ag.n - len(ag.V[-1]), ag.n, len(ag.V) - 1
    i0 = len(ag.V); p, b = H('upperarm_r'), H('lowerarm_r'); d = nr(b - p); u = nr(np.cross(d, (0, 1, 0))); w = np.cross(d, u); a = np.arange(13) * 2 * np.pi / 13; D = np.cos(a)[:, None] * w + np.sin(a)[:, None] * u; serit(ag, p + d * .066 + D * .0700, D, .0060, lambda u, v: uv('serit', (u * 3) % 1.0001, v), 'upperarm_r')
    # şort: paçalar + kalça
    a, b = H('thigh_r'), H('calf_r'); Q = [(.070, -.004, .428), (.074, -.003, .392), (.086, -.002, .350), (.0925, .000, .312), (.0935, .000, .306), (.092, .000, .318)]; ag.boru(Q, [.066, .0800, .0815, .0835, .0770, .0720], lambda u, v: uv('sort', .5 * u, v), lambda V: giysi(V, 'r'), 14, None, False, False, ust=(0, 1, 0)); X = ag.V[-1].reshape(6, 14, 3)[3]; m = X.mean(0); serit(ag, X + [0, 0, .003], nr(X - m), .0045, lambda u, v: uv('serit2', (u * 3) % 1.0001, v), lambda V: giysi(V, 'r')); ayna(ag, i0)
    a = np.arange(20) * 2 * np.pi / 20; X = []
    for z, q in ((.432, .95), (.405, .955), (.375, .965), (.352, .90), (.334, .62), (.326, .25)): rx, ry, cy = govde_halka(max(z, .385), 1.); X.append(np.stack([rx * q * np.sin(a) * (1 if z > .36 else .8), cy + ry * q * np.cos(a), np.full(20, z)], -1))
    ag.halka(np.array(X), lambda u, v: uv('sort', .5 + .5 * u, v), giysi, dis=lambda c: np.array([0, 0, .40]))
def yanak(ag, Q, en, kal, K=6, n=5):   # yanak kürkü: yüzden arkaya ve aşağı akan yassı, kıvrık tutam (baş dokusunu sürdürür)
    Q = np.array(Q, float); ag.boru(Q, np.interp(np.linspace(0, 1, n), [0, .25, .5, .75, 1], [en * .70, en, en * .84, en * .50, en * .10]), lambda u, v: uv('tel', .5 - .5 * np.cos(2 * np.pi * u), .05 + .22 * v), 'head', K, n, False, True, kal / en, ust=nr(Q[1] - BAS_C))
KARE = (.25, .5, .75, 1.)
def kirpma(ag, V):   # göz kapağı anahtarları (Aksesuar SekilBagla'nın adları): üst kenar alt kenara iner, kapanınca ince koyu yay kalır
    S = {}
    for sg, (i, n) in zip(('sag', 'sol'), getattr(ag, 'gozler', [])):
        P = V[i:i + n]; c = (P.min(0) + P.max(0)) / 2; rx, rz = np.ptp(P[:, 0]) / 2, np.ptp(P[:, 2]) / 2; q = np.sqrt(np.maximum(0, 1 - ((P[:, 0] - c[0]) / rx) ** 2)); alt, ust = c[2] - rz * q, c[2] + rz * q; e = ((P - yuz(P[:, 0], P[:, 2])[0]) * yuz(P[:, 0], P[:, 2])[1]).sum(1)
        for t in KARE:
            kap = c[2] - rz * (.62 * q + .10) + .0; a2 = np.maximum(alt, kap - .0034); u2 = ust + (np.minimum(ust, kap + .0034) - ust) * t; l2 = alt + (np.minimum(a2, u2) - alt) * t; z = np.clip(P[:, 2], l2, np.maximum(u2, l2)); y, nn = yuz(P[:, 0], z); D = np.zeros_like(V); kn = np.hypot((P[:, 0] - c[0]) / rx, (P[:, 2] - c[2]) / rz); ic = sm(.93, .80, kn); ez = e * (1 - .45 * t) + .0012 * t; ez = ez - ic * (.0050 * (P[:, 2] > u2 + 1e-6) + (.0110 if t == 1 else 0))
            if t == 1:   # kapalı: son iki halkanın üst yarısı koyu kirpik çizgisi olur, gözün kalanı başın içine çekilir
                h = np.arange(n) // 14; ku = (P[:, 2] >= c[2] - 1e-6) & (h >= 3) & (np.arange(n) < n - 1); z = kap + np.where(ku & (h == 4), .0027, -.0027) * (.35 + .65 * q); y, nn = yuz(P[:, 0], z); ez = np.where(ku, .0030, -.0130)
            D[i:i + n] = y + nn * ez[:, None] - P; S['kirp_%s%s' % (sg, '' if t == 1 else '~%d' % round(t * 100))] = D
    return S
def goz_uv(q): return lambda u, v: uv(q, u, v)
def kur(ad, sekil=False, dolu=True):
    g, f, k = Ag(), Ag(), Ag(); sis = {'panda': 1.10, 'kedi': 1.0, 'tavsan': .97, 'robot': 1.0}[ad]; bas(g, ad); R_ = ad == 'robot'
    i0 = len(g.V); kol(g, .047, .045, .039); bacak(g, .066, .055, .043); el(g, R_)
    if R_:   # zırh: dirsek ve diz küresi, ön kol ve baldır kabuğu
        g.top(H('lowerarm_r'), (.054,) * 3, lambda u, v: uv('sort', .55 + .4 * u, .1 + .15 * v), 'lowerarm_r', 10, 6); g.top(H('calf_r'), (.066, .066, .060), lambda u, v: uv('sort', .55 + .4 * u, .1 + .15 * v), 'calf_r', 10, 6)
    ayna(g, i0); tisort(f, sis); kiyafet(g, sis, dolu)
    if not R_:
        i0 = len(g.V); yama(g, .076, .930, .0305 if ad != 'panda' else .0275, .0425 if ad != 'panda' else .0330, goz_uv('goz'), .0115, .0 if ad != 'panda' else .0015, 14, 6); gz = (g.n - len(g.V[-1]), len(g.V[-1])); ayna(g, i0); g.gozler = [gz, (gz[0] + gz[1], gz[1])]
        z, rx, rz, e = {'kedi': (.879, .0165, .0115, .0135), 'tavsan': (.873, .0135, .0095, .0100), 'panda': (.876, .0215, .0150, .0125)}[ad]; yama(g, 0, z, rx, rz, goz_uv('burun'), .0085, e, 10, 4)
    if ad == 'kedi':
        i0 = len(g.V)
        for Q in (((.140, .112, .878), (.181, .078, .862), (.202, .044, .842), (.211, .018, .830)), ((.130, .112, .846), (.172, .080, .826), (.192, .048, .802), (.200, .024, .784)), ((.108, .112, .814), (.148, .084, .792), (.164, .056, .766), (.170, .036, .746))): yanak(g, Q, .034, .012, 6, 4)
        ayna(g, i0)
        g.boru([(0, -.100, .372), (0, -.178, .340), (0, -.250, .368), (0, -.292, .455), (0, -.286, .560), (0, -.240, .645)], [.026, .028, .030, .031, .032, .024], lambda u, v: uv('kuyruk', u, v), 'pelvis', 9, 9, ust=(1, 0, 0), sivri=.9)
        i0 = len(k.V); kulak(k, (.116, .004, 1.015), (.166, -.012, 1.190), .074, .030); ayna(k, i0)
    elif ad == 'tavsan':
        i0 = len(k.V); kulak(k, (.066, -.004, 1.030), (.128, -.050, 1.345), .043, .024, uzun=True); ayna(k, i0)
        i0 = len(g.V); yama(g, .0085, .832, .0085, .0130, lambda u, v: uv('serit', .5 + .1 * u, .15 + .1 * v), .006, .010, 7, 4); ayna(g, i0); ponpon(g, (0, -.150, .362), .049)
    elif ad == 'panda':
        i0 = len(k.V); q = nr(np.array((.150, -.005, 1.030)) - BAS_C); E = np.array([nr(np.cross((0, 1, 0), q)), (0, 1, 0), q]); k.top((.150, -.006, 1.034), (.064, .036, .064), lambda u, v: uv('kulak', u, v), 'head', 14, 9, E, lambda X: X * np.where(X[..., 1:2] > 0, [1, .55, 1], [1, 1, 1])); ayna(k, i0)
        ponpon(g, (0, -.146, .360), .042)
    else: robot(g, k)
    kur.aralik = g.yaka, g.boyun; P = dict(govde=g.son(), forma=f.son(), kulak=k.son()); return (P, kirpma(g, P['govde'][0])) if sekil else P
def ponpon(ag, c, r):
    ag.top(c, (r, r * .92, r), lambda u, v: uv('kuyruk', u, v), 'pelvis', 11, 8, None, lambda X: X * (1 + .09 * np.sin(5 * np.arctan2(X[..., 0], X[..., 2]) + 3 * X[..., 1])[..., None]))
def kulak(ag, p, q, en, kal, uzun=False):   # içi oyuk kulak kabuğu: dış yay + öne bakan çukur iç yüz
    p, q = np.array(p, float), np.array(q, float); z = q - p; L = np.linalg.norm(z); z = nr(z); y = nr(np.array((.22, 1, 0)) - z * (np.array((.22, 1, 0)) @ z)); x = np.cross(y, z); n = 9 if uzun else 7; T_ = np.linspace(0, 1, n); K = 10; a = np.arange(K) * 2 * np.pi / K; X = []
    for t in T_:
        g = en * ((.62 + .38 * np.sin(np.pi * min(1, t * 1.25 + .12))) * (1 - max(0, (t - .72) / .28) ** 2 * .96) if uzun else (1 - t) ** .80 * (1 + .55 * t) + .002); d = kal * (1 - .55 * t) * (g / en) ** .5; c = p + z * L * t + (-y * .030 * np.sin(np.pi * t * .9) if uzun else -y * .012 * t * t)
        r = np.stack([np.sin(a) * g, np.where(np.cos(a) > 0, np.cos(a) * d * .50 - .85 * d * np.cos(a) ** 2 * (1 - abs(np.sin(a))) , np.cos(a) * d)], -1); X.append(c + r[:, :1] * x + r[:, 1:] * y)
    ag.halka(np.array(X), lambda u, v: uv('kulak', u, 1 - v), 'head', son=q + z * .004, dis=lambda c: p + z * ((c - p) @ z)[:, None] - y * kal * .3)
def robot(g, k):
    # ekran yüz: başın önüne gömülü, köşesi yuvarlak cam
    n, m = 17, 9; u, v = np.meshgrid(np.linspace(-1, 1, n), np.linspace(-1, 1, m)); a, b = u * np.sqrt(1 - v ** 2 * .16), v * np.sqrt(1 - u ** 2 * .22); x, z = a * .148, .915 - b * .070; d = np.stack([x, 0 * x, z], -1) - BAS_C; az = np.arcsin(np.clip(x / .196, -1, 1)); X = np.zeros((m, n, 3))
    for i in range(m):
        for j in range(n):   # başın aynı (x, z) noktasındaki öne bakan yüzeyi
            k_ = max(abs(u[i, j]), abs(v[i, j])); q = 1. if k_ < .99 else 1.02; px, pz = x[i, j] * q, BAS_C[2] + (z[i, j] - BAS_C[2]) * q; y = BAS_R[1] * .97 * max(0, 1 - (abs(px) / (BAS_R[0] * .98)) ** 2.7 - (abs(pz - BAS_C[2]) / (BAS_R[2] * .97)) ** 2.7) ** (1 / 2.7); p = np.array((px, BAS_C[1] + y, pz)); X[i, j] = p + nr((p - BAS_C) / BAS_R ** 2) * (.0095 if k_ < .99 else -.010)
    V = X.reshape(-1, 3); T = []; [T.extend([(i * n + j, i * n + j + 1, i * n + n + j + 1), (i * n + j, i * n + n + j + 1, i * n + n + j)]) for i in range(m - 1) for j in range(n - 1)]; T = np.array(T); q = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]])[:, 1].sum() < 0; T = T[:, ::-1] if q else T; g.ek(V, T, uv('kulak', (u + 1) / 2, (v + 1) / 2), 'head')
    i0 = len(g.V); E = np.array([(0, 1, 0), (0, 0, 1), (1, 0, 0)]); g.top((.196, .015, .895), (.066, .066, .034), lambda u, v: uv('sort', .02 + .1 * u, .75 + .1 * v), 'head', 14, 6, E); g.top((.222, .015, .895), (.040, .040, .016), lambda u, v: uv('burun', u, v), 'head', 12, 5, E)
    a, b, c = H('upperarm_r'), H('lowerarm_r'), H('hand_r'); d = c - b; W = lambda V: tek('lowerarm_r', len(V)); g.boru([b + d * t for t in (.33, .35, .55, .74, .76)], [.041, .0530, .0545, .0480, .040], lambda u, v: uv('ek', u, v), W, 12, None, False, False, ust=(0, 1, 0))
    b, c = H('calf_r'), H('foot_r'); d = c - b; g.boru([b + d * t for t in (.33, .35, .52, .72, .74)], [.050, .0660, .0665, .0570, .045], lambda u, v: uv('ek', u, v), 'calf_r', 12, None, False, False, ust=(0, 1, 0)); ayna(g, i0)
    g.boru([(0, -.100, .368), (0, -.176, .338), (0, -.232, .292), (0, -.225, .235), (0, -.170, .215)], [.0125], lambda u, v: uv('kuyruk', u, v), 'pelvis', 7, 8, ust=(1, 0, 0)); g.top((0, -.140, .212), (.021, .036, .021), lambda u, v: uv('burun', u, v), 'pelvis', 9, 5, np.array([(1, 0, 0), (0, 0, 1), (0, -1, 0)]) * 1.)
    k.boru([(0, .012, 1.055), (0, .010, 1.070), (0, .010, 1.076), (0, .008, 1.150)], [.026, .024, .010, .008], lambda u, v: uv('kuyruk', u, .1 + .1 * v), 'head', 9, None, False, ust=(0, 1, 0)); k.top((0, .008, 1.172), (.029,) * 3, lambda u, v: uv('burun', u, v), 'head', 11, 7)
