# Sırt ürünü kalıbı: gövde yüzeyi, parça kurucular, ağırlık ve dosya biçimi (BSA4). Çerçeve beden.py'deki sırt çerçevesi (Sprint gövdesi).
import os, struct, functools, numpy as np
from beden import *
from tuval import Tuval, hx, sm, kar, gecis, yildiz, dogru
def _bulanik(R, n=1):
    for _ in range(n): R = (np.roll(R, 1, 1) + 2 * R + np.roll(R, -1, 1)) / 4; Q = np.vstack([R[:1], R, R[-1:]]); R = (Q[:-2] + 2 * Q[1:-1] + Q[2:]) / 4
    return R
@functools.lru_cache(None)
def tablo(t): c, R, ky = yuzey(t); return c, _bulanik(R, 2), ky
C0, R0, _ = tablo('oyuncak'); R0 = (R0 + R0[:, (-np.arange(AZ)) % AZ]) / 2   # kalıp bakışımlı; boştaki duruşun eğriliği uydurmada eklenir
def S(d): return ornek(R0, d)
def dis(V, h):   # yüzeyin en az h dışına al
    V = np.asarray(V, float); q = V - C0; r = np.linalg.norm(q, axis=-1); d = q / r[..., None]; return C0 + d * np.maximum(r, S(d) + h)[..., None]
def yuz(az, po, h=0):   # derece
    a, p = np.radians(az), np.radians(po); d = np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1); return C0 + d * (S(d) + h)[..., None]
def cr(Q, t):   # Catmull-Rom
    Q = np.asarray(Q, float); n = len(Q); X = np.asarray(t, float) * (n - 1); i = np.clip(np.floor(X).astype(int), 0, n - 2); f = (X - i)[..., None]
    g = lambda k: np.where((k < 0)[..., None], 2 * Q[0] - Q[1], np.where((k > n - 1)[..., None], 2 * Q[-1] - Q[-2], Q[np.clip(k, 0, n - 1)])); a, b, c, d = g(i - 1), g(i), g(i + 1), g(i + 2); return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)
def nr(v): v = np.asarray(v, float); return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
def izgara(R, K, kapali=False):
    T = []; n = K if kapali else K - 1
    for i in range(R - 1):
        for k in range(n): a, b, c, d = i * K + k, i * K + (k + 1) % K, (i + 1) * K + (k + 1) % K, (i + 1) * K + k; T += [(a, b, c), (a, c, d)] if (i + k) % 2 else [(a, b, d), (b, c, d)]
    return np.array(T)
KEMIK = ['spine_03', 'clavicle_l', 'clavicle_r', 'upperarm_l', 'upperarm_r', 'neck_01', 'spine_02', 'spine_01', 'pelvis']
@functools.lru_cache(None)
def _deri():
    """Sprint formasının köşeleri ve KEMIK ağırlıkları (omuz ve sırt), en yakın köşeden taşımak için"""
    from scipy.spatial import cKDTree
    m = model('oyuncak'); V, W = [], []
    for a in ('sp_tisort__forma', 'sp_kolluk__forma', 'sp_sort__sort'):
        g = m.geo[a]; w = np.zeros((len(g['V']), len(KEMIK)))
        for b, (ix, wt, _) in g['cl'].items():
            if b in KEMIK: w[ix, KEMIK.index(b)] += wt
            elif 'thigh' in b: w[ix, KEMIK.index('pelvis')] += wt
        V.append(yerel('oyuncak', poz(m, a, m.idle))); W.append(w)
    return cKDTree(np.concatenate(V)), np.concatenate(W)
def deri_agirlik(V, kol=1.):
    t, W = _deri(); d, i = t.query(V, k=8); q = 1 / (d + .02) ** 2; w = (W[i] * q[..., None]).sum(1); w[:, 3:5] *= kol; return w / np.maximum(w.sum(1), 1e-9)[:, None]
class Urun:
    """parçalar: V, UV, T, ağırlık (n, 9 + yumuşak kemik), tür: 0 gövdeye uyar (köşe köşe), 1 katı (çapa noktasıyla kayar)"""
    def __init__(s, id, tuval): s.id = id; s.t = tuval; s.p = []; s.dugum = None; s.kanat = []; s.bel = s.geri = 0.
    def ek(s, V, UV, T, w='deri', cap=None, ters=False, kol=1., N=None):
        V = np.asarray(V, float).reshape(-1, 3) - [0, 0, s.geri if isinstance(w, str) and w == 'spine_03' else 0]; UV = np.asarray(UV, float).reshape(-1, 2); T = np.asarray(T, int); T = T[:, ::-1] if ters else T
        if isinstance(w, str):
            if w == 'deri': W = deri_agirlik(V, kol)
            else:
                W = np.zeros((len(V), len(KEMIK))); W[:, KEMIK.index(w)] = 1
                if w == 'spine_03' and s.bel: W[:, [0, 6]] = 1 - s.bel, s.bel   # katı sırt eşyası: ağırlığı bele inen parça omurganın ortasını da izler
        else: W = np.asarray(w, float)
        s.p.append(dict(V=V, U=UV, T=T, W=W, cap=None if cap is None else np.asarray(cap, float), N=N)); return s
    # ızgara yüzeyi; kalin > 0: arka yüz (ic bölgesi) ve kenar kapağı eklenir
    def yuzey(s, X, U, w='deri', kalin=0., Ui=None, kapali=False, ters=False, cap=None, kol=1.):
        R, K = X.shape[:2]; T = izgara(R, K, kapali); V = X.reshape(-1, 3); T = T[:, ::-1] if ters else T
        s.ek(V, U, T, w, cap, kol=kol)
        if kalin:
            N = normal(V, T); V2 = V - N * kalin; W = s.p[-1]['W']; Ui = U if Ui is None else Ui; s.ek(V2, Ui, T[:, ::-1], W, cap)
            ke = [np.arange(K), np.arange(K) + (R - 1) * K] + ([] if kapali else [np.arange(R) * K, np.arange(R) * K + K - 1]); Uf = np.asarray(U).reshape(-1, 2); yon = [0, 1, 1, 0]
            for q, k in enumerate(ke):   # kenar şeridi
                k = np.r_[k, k[0]] if kapali else k; a = np.concatenate([V[k], V2[k]]); n = len(k); t = np.array([x for i in range(n - 1) for x in ((i, i + n, i + 1), (i + 1, i + n, i + n + 1))]); t = t[:, ::-1] if yon[q] ^ bool(ters) else t; s.ek(a, np.concatenate([Uf[k], Uf[k]]), t, np.concatenate([W[k], W[k]]), cap)
        return s
    def boru(s, Q, r, yer, K=8, HN=None, w='deri', cap=None, us=1, vs=1., uc=True, kol=1., yassi=1., yon=None):
        Q = np.asarray(Q, float); HN = HN or len(Q); M = cr(Q, np.linspace(0, 1, HN)) if HN != len(Q) else Q; t = np.linspace(0, 1, HN); r = np.array([r(x) for x in t]) if callable(r) else np.full(HN, float(r)); Tn = nr(np.gradient(M, axis=0)); n = np.zeros((HN, 3)); y0 = np.array(yon if yon is not None else (0, 1., 0.) if abs(Tn[0][1]) < .9 else (0, 0, 1.)); n[0] = nr(y0 - Tn[0] * y0.dot(Tn[0]))
        for i in range(1, HN): n[i] = nr(n[i - 1] - Tn[i] * n[i - 1].dot(Tn[i]))
        b = np.cross(Tn, n); a = np.linspace(0, 2 * np.pi, K + 1); X = M[:, None] + (n[:, None] * np.cos(a)[None, :, None] * yassi + b[:, None] * np.sin(a)[None, :, None]) * r[:, None, None]; U = s.t.uv(yer, np.tile(a / (2 * np.pi) * us, (HN, 1)), np.tile((t * vs)[:, None], (1, K + 1)))
        T = izgara(HN, K + 1)[:, ::-1]; V = X.reshape(-1, 3); Uv = U.reshape(-1, 2)
        if uc:
            for i, sg in ((0, -1), (HN - 1, 1)): V = np.r_[V, [M[i] + Tn[i] * sg * r[i] * .5]]; Uv = np.r_[Uv, [s.t.uv(yer, .5, t[i] * vs)]]; j = len(V) - 1; q = np.array([(i * (K + 1) + k, i * (K + 1) + k + 1, j) for k in range(K)]); T = np.r_[T, q if sg < 0 else q[:, ::-1]]
        T = T[:, ::-1] if isa(V, T, M) else T; return s.ek(V, Uv, T, w, cap, kol=kol)
    def kure(s, c, r, yer, K=16, HN=10, w='deri', cap=None, R=None, kol=1.):
        a, p = np.meshgrid(np.linspace(0, 2 * np.pi, K + 1), np.linspace(0, np.pi, HN)); X = np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1) * np.asarray(r, float); X = X @ (np.eye(3) if R is None else R).T + np.asarray(c, float); T = izgara(HN, K + 1); T = T[[len(set(map(tuple, np.round(X.reshape(-1, 3)[t], 6)))) == 3 for t in T]]; T = T if isa(X.reshape(-1, 3), T, None) == False else T[:, ::-1]; return s.ek(X, s.t.uv(yer, a / (2 * np.pi), p / np.pi), T, w, cap, kol=kol)
    def disk(s, c, n, r, kal, yer, up=(0, 1, 0), K=20, bombe=.35, w='deri', cap=None, oran=(1, 1), sekil=None):
        """madalyon: yer bölgesi düz izdüşümle; ortası kabarık, kenarı yuvarlak. sekil(açı) yarıçap katsayısı"""
        n = nr(n); x = nr(np.cross(up, n)); y = np.cross(n, x); a = np.arange(K) * 2 * np.pi / K; f = np.array([sekil(q) for q in a]) if sekil else np.ones(K); H = [(0, 1 + bombe), (.45, 1 + bombe * .8), (.8, 1 + bombe * .3), (.96, .75), (1, .3), (.97, -.2)]; V, U = [], []
        for q, h in H:
            d = np.stack([np.sin(a) * q * f, np.cos(a) * q * f], -1); V.append(np.asarray(c, float) + d[:, :1] * r * oran[0] * x + d[:, 1:] * r * oran[1] * y + n * kal * h); U.append(s.t.uv(yer, .5 + d[:, 0] * .5, .5 - d[:, 1] * .5))
        T = izgara(len(H), K, True); V = np.concatenate(V); T = T[[len(set(map(tuple, np.round(V[t], 6)))) == 3 for t in T]]; m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]).sum(0) @ n; T = T if m > 0 else T[:, ::-1]; return s.ek(V, np.concatenate(U), T, w, cap)
    def bilgi(s): return sum(len(p['V']) for p in s.p), sum(len(p['T']) for p in s.p)
def isa(V, T, M):   # kapalı ağın sarımı içe mi bakıyor (hacim eksi)
    P = V[T] - V.mean(0); return float((P[:, 0] * np.cross(P[:, 1], P[:, 2])).sum()) < 0
def normal(V, T, kay=True):
    k = np.unique(np.round(V, 5), axis=0, return_inverse=True)[1].ravel() if kay else np.arange(len(V)); n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros((k.max() + 1, 3))
    for j in range(3): np.add.at(N, k[T[:, j]], n)
    return nr(N)[k]
def tutam_ag(Q, yanlar, en, kalin, uc=.0):
    """yassı tutam (kürk, tüy ucu): Q (n,3) eğri, yanlar (n,3) yana yön, en ve kalin dizileri → V, U(0..1), T; 4 köşe kesit"""
    Q = np.asarray(Q, float); n = len(Q); Tn = nr(np.gradient(Q, axis=0)); Y = nr(yanlar - Tn * (yanlar * Tn).sum(1)[:, None]); N = np.cross(Y, Tn); V, U = [], []
    for i in range(n):
        t = i / (n - 1); V += [Q[i] - Y[i] * en[i], Q[i] + N[i] * kalin[i], Q[i] + Y[i] * en[i], Q[i] - N[i] * kalin[i] * .5]; U += [(0, t), (.5, t), (1, t), (.5, t)]
    T = izgara(n, 4, True); return np.array(V), np.array(U), T
# ---- pelerin kumaşı ----
# Sütunlar (u −1..1) yakadan omzun üstünden aşar, kürek kemiğinden sonra serbest sarkar. v 0 yaka, VS serbest bölümün başı, 1 etek.
VS = .34; DU = np.array([-1, -.5, 0, .5, 1.])
def sutun(boy=-.95, en=.60, yaka=0.):
    """sağ yarının anahtar sütunları: u → denetim noktaları (yaka … etek). boy: etek yüksekliği, en: etekte yarı en"""
    A = {0.0: [(0, .235, -.13), (0, .16, -.25), (0, .03, -.345), (0, -.10, -.385)],
         .25: [(.115, .235, -.115), (.15, .165, -.24), (.17, .035, -.345), (.175, -.10, -.39)],
         .5: [(.215, .225, -.03), (.265, .175, -.16), (.305, .05, -.30), (.315, -.10, -.375)],
         .75: [(.262, .16, .085), (.345, .19, -.03), (.40, .09, -.225), (.405, -.10, -.36)],
         1.0: [(.235, .035, .175), (.355, .172, .085), (.440, .135, -.13), (.465, -.10, -.32)]}
    o = {}
    for u, L in A.items():
        L = [np.array(q, float) for q in L]; g = en * u; b = boy
        zk = -.50 + .05 * u ** 2; x3 = L[3][0]; k = abs(b + .10) / .85
        L += [np.array([x3 + (g - x3) * .38, -.10 + (b + .10) * .34, -.10 * 0 + (-.44 if k > .5 else -.41) + .05 * u ** 2]), np.array([x3 + (g - x3) * .72, -.10 + (b + .10) * .68, zk]), np.array([g, b, zk - .035])]
        o[u] = np.array(L)
    return o
def pelerin(K=33, R=22, boy=-.95, en=.60, kat=5.5, derin=.040, h=.042, etek=None, faz=.4, omuz=1., tohum=3):
    """ızgara X[R, K, 3], u, v ve kıvrım f (−1 çukur … 1 sırt)"""
    A = sutun(boy, en); us = np.array(sorted(A)); P = np.stack([A[u] for u in us]); P = np.concatenate([P[:0:-1] * [-1, 1, 1], P]); vk = np.array([0, .10, .22, VS, VS + (1 - VS) * .34, VS + (1 - VS) * .68, 1.])
    u = np.linspace(-1, 1, K); v = np.r_[np.linspace(0, VS, 8)[:-1], np.linspace(VS, 1, R - 7)]; tv = np.interp(v, vk, np.linspace(0, 1, 7)); X = np.zeros((R, K, 3)); G = np.stack([cr(P[:, i], (u + 1) / 2) for i in range(7)])      # [7, K, 3]
    for k in range(K): X[:, k] = cr(G[:, k], tv)
    U, Vv = np.meshgrid(u, v)
    if etek is not None:   # etek çizgisi: etek(u) → y farkı (birim), serbest bölümde yayılır
        X[..., 1] += np.array([etek(q) for q in u])[None] * sm(VS + .1, 1, Vv) ** 1.5
    X = dis(X, h * (1 - .4 * sm(.25, 0, Vv)) + .055 * sm(VS - .1, VS + .15, Vv) + derin * .5 * sm(VS, 1, Vv))
    r = np.random.default_rng(tohum); a = np.pi * kat * (U + .10 * np.sin(2.3 * U + faz) + .05 * np.sin(5 * U + Vv * 1.5)) + faz; f = np.cos(a); f = np.sign(f) * abs(f) ** .8; g = derin * (sm(.10, VS + .05, Vv) * .35 + sm(VS, 1, Vv) * .9) * (1 - .35 * sm(.8, 1, abs(U)))
    dx = np.gradient(X, axis=1); dy = np.gradient(X, axis=0); N = nr(np.cross(dx, dy)); N = np.where((N[..., 2:3] > 0) & (Vv[..., None] > .2), -N, N); X = X + N * (f * g)[..., None] * np.where(N[..., 2:3] > .5, -1, 1) - np.array([0, 0, 1.]) * (g * .5)[..., None]; X[..., 0] += .35 * g * np.sin(a) * sm(VS, 1, Vv); return X, U, Vv, f
def dugumler(X, u, v, sat=4):
    """yumuşak kemikler: DU sütunları × (0 sabit + sat serbest) satır"""
    vs = np.linspace(VS, 1, sat + 1); o = np.zeros((sat + 1, len(DU), 3)); from scipy.interpolate import RegularGridInterpolator as I
    f = [I((v, u), X[..., k]) for k in range(3)]
    for i, a in enumerate(vs):
        for j, b in enumerate(DU): o[i, j] = [q((a, b)) for q in f]
    return o
def kumas_agirlik(X, U, V, sat=4, kol=.55):
    """v ≤ VS gövdeyle, altı düğümlerle: satırda ve sütunda doğrusal pay (en çok 4)"""
    n = len(KEMIK); W = np.zeros((X.shape[0] * X.shape[1], n + len(DU) * (sat + 1))); D = deri_agirlik(X.reshape(-1, 3), kol); u, v = U.ravel(), V.ravel(); t = np.clip((v - VS) / (1 - VS), 0, 1) * sat; i = np.minimum(t.astype(int), sat - 1); f = t - i; x = (u + 1) / 2 * (len(DU) - 1); j = np.minimum(x.astype(int), len(DU) - 2); g = x - j
    for a, wa in ((0, 1 - f), (1, f)):
        for b, wb in ((0, 1 - g), (1, g)): W[np.arange(len(u)), n + (i + a) * len(DU) + j + b] += wa * wb
    k = v <= VS; W[k] = 0; W[k, :n] = D[k]; return W   # 0. satır düğümü gövdeye sabit (kaskat döner)

class Kumas_yer:
    """kumaş üstündeki (u, v) noktası: konum, dışa normal, aşağı ve yan yön, ağırlık"""
    def __init__(s, X, U, V, sat=4):
        from scipy.interpolate import RegularGridInterpolator as I
        N = nr(np.cross(np.gradient(X, axis=1), np.gradient(X, axis=0))); m = (N * (X - C0)).sum(-1).mean(); N = N if m > 0 else -N; s.N = N; W = kumas_agirlik(X, U, V, sat); s.f = I((V[:, 0], U[0]), np.concatenate([X, N, np.gradient(X, V[:, 0], axis=0), np.gradient(X, U[0], axis=1), W.reshape(X.shape[:2] + (-1,))], -1), bounds_error=False, fill_value=None)
    def __call__(s, u, v): q = s.f((np.clip(u, -1, 1), np.clip(v, 0, 1)) if False else (np.clip(v, 0, 1), np.clip(u, -1, 1))); q = np.atleast_2d(q); return q[:, :3], nr(q[:, 3:6]), nr(q[:, 6:9]), nr(q[:, 9:12]), np.maximum(q[:, 12:], 0)
def yakalik(s, X, U, V, prof, yer, u0=1., HN=29, w='deri', kol=.35, v0=.04, us=(0, 1)):
    """yaka: pelerinin boyun çizgisi boyunca kesit şeridi. prof(|u|) → [(dışa, yukarı), …]"""
    k = Kumas_yer(X, U, V); u = np.linspace(-u0, u0, HN); P = k(u, np.full(HN, v0))[0]; d = nr((P - [0, 0, C0[2] + .06]) * [1, 0, 1]); pr = np.array([prof(abs(a)) for a in u]); Y = P[None] + d[None] * pr[..., 0].T[..., None] + np.array([0, 1., 0]) * pr[..., 1].T[..., None]; a, b = np.meshgrid(us[0] + (us[1] - us[0]) * (u + 1) / 2, np.linspace(0, 1, pr.shape[1])); s.yuzey(Y, s.t.uv(yer, a, b), w, kol=kol, ters=isdis(Y)); return Y
def isdis(Q):   # ızgara dışa bakıyor mu (False: ters çevirme gerekmez)
    V = Q.reshape(-1, 3); T = izgara(*Q.shape[:2]); n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); return float((n * (V[T].mean(1) - C0)).sum()) < 0
def hac(V, T): P = V[T] - V.mean(0); return float((P[:, 0] * np.cross(P[:, 1], P[:, 2])).sum()) < 0
def isdis2(Q, c): V = Q.reshape(-1, 3); T = izgara(*Q.shape[:2]); n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); return float((n * (V[T].mean(1) - c)).sum()) < 0
