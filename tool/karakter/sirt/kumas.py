# Pelerin kumaşı: 5 sütun × 4 serbest satır nokta, mesafe kısıtı, gövde yüzeyi ve uzuv çarpışması. Game/PelerinKumas.cs ile aynı hesap
# (karşılaştırma: tool/unity_test/KumasOlc.cs). Birim: omuz genişliği w ile ölçeklenen dünya.
import numpy as np, functools
from beden import *
from kalip import tablo, C0, KEMIK, deri_agirlik, DU, nr, sm
from giydir import dinlenme, uydur
YER, SON, ESIN, CEK, PAY, TUR, DALGA = 9.0, 2.6, .55, 5.0, .085, 4, .55      # yerçekimi (w/sn²·), sönüm (1/sn), gövdeyle taşınma payı, duruşa çekme (1/sn), yüzey payı, kısıt turu
UZUV = [('thigh_l', 'calf_l'), ('thigh_r', 'calf_r'), ('calf_l', 'foot_l'), ('calf_r', 'foot_r'), ('upperarm_l', 'lowerarm_l'), ('upperarm_r', 'lowerarm_r'), ('lowerarm_l', 'hand_l'), ('lowerarm_r', 'hand_r')]
@functools.lru_cache(None)
def uzuv_yaricap(t):
    """her uzuv parçasının yarıçapı (w biriminde), boştaki pozda ağın ortalama uzaklığından"""
    m = model(t); f = m.idle; _, w = cerceve(t); R = []
    for a, b in UZUV:
        p, q = kemik(m, a, f)[:3, 3], kemik(m, b, f)[:3, 3]; e = q - p; L = []
        for n in beden_parca(m):
            if n.endswith(('__bant', '__bilek')): continue
            g = m.geo[n]
            if a not in g['cl']: continue
            ix, wt, _ = g['cl'][a]; V = poz(m, n, f)[ix[wt > .6]]
            if not len(V): continue
            s = ((V - p) @ e) / (e @ e); k = (s > .25) & (s < .85); L.append(np.linalg.norm(V[k] - p - s[k, None] * e, axis=1))
        L = np.concatenate(L) if L else np.array([.1 * w]); R.append(float(np.percentile(L, 90 if 'arm' in a else 80)) / w if len(L) else .1)
    return np.array(R)
@functools.lru_cache(None)
def raket_uc(t):
    m = model(t); f = m.idle; P = kemik(m, 'raket_pivot', f); V = poz(m, 'raket_kafa__cerceve', f); c = V.mean(0); q = np.linalg.inv(P) @ np.r_[c, 1]; return q[:3]
def ters4(M): return np.linalg.inv(M)
class Kumas:
    def __init__(s, u, t, azalt=False):
        s.t = t; s.azalt = azalt; V, _, D = dinlenme(u, t); s.D = D; s.R, s.C = D.shape[0] - 1, D.shape[1]; s.M0, s.w = cerceve(t); s.c, s.S, s.ky = tablo(t); m = model(t); f = m.idle; s.rad = np.r_[uzuv_yaricap(t), .10]; s.rk = raket_uc(t)
        s.Bi = {b: ters4(kemik(m, b, f)) @ s.M0 for b in KEMIK}; W = deri_agirlik(u.dugum[0], .55); o = np.argsort(-W, 1)[:, :2]; q = np.take_along_axis(W, o, 1); s.aw = [(tuple(KEMIK[i] for i in a), b / b.sum()) for a, b in zip(o, q)]
        s.zaman = 0.; s.hiz = 0.; s.dik = np.linalg.norm(np.diff(D, axis=0), axis=2) * s.w; s.yat = np.linalg.norm(np.diff(D, axis=1), axis=2)[1:] * s.w; s.p = None
    def kemikler(s, f, ek=None, kok=np.eye(4)):
        m = model(s.t); K = {b: kok @ (ek.get(b, np.eye(4)) if ek else np.eye(4)) @ kemik(m, b, f) for b in set(KEMIK) | {x for p in UZUV for x in p} | {'raket_pivot'}}; return K
    def capa(s, K): return np.array([sum(w * ((K[b] @ s.Bi[b]) @ np.r_[d, 1])[:3] for b, w in zip(*a)) for d, a in zip(s.D[0], s.aw)])
    def basla(s, K): M = K['spine_03'] @ s.Bi['spine_03']; s.p = np.einsum('ij,rcj->rci', M[:3, :3], s.D) + M[:3, 3]; s.v = np.zeros_like(s.p); s.p[0] = s.capa(K); s.o = s.p[0].copy(); s.yon = M[:3, 0].copy(); s.L = s.uz(K); s.G = (M, K['pelvis'] @ s.Bi['pelvis'])
    def uz(s, K): P = K['raket_pivot']; return np.array([[K[a][:3, 3], K[b][:3, 3] + (.55 * (K[b][:3, 3] - K[a][:3, 3]) if 'hand' in b else 0)] for a, b in UZUV] + [[P[:3, 3], P[:3, :3] @ s.rk + P[:3, 3]]])
    def carp(s, p, G, L):
        w = s.w; A, P = G; Ai, Pi = ters4(A), ters4(P); X = p.reshape(-1, 3)
        q = X @ Ai[:3, :3].T + Ai[:3, 3]; k = np.clip((-.25 - q[:, 1] / s.ky) / .40, 0, 1)[:, None]; l = q * (1 - k) + (X @ Pi[:3, :3].T + Pi[:3, 3]) * k      # gövdenin dinlenme çerçevesi (göğüs ↔ leğen)
        ky = np.where(l[:, 1] < 0, s.ky, 1); h = l / np.stack([ky * 0 + 1, ky, ky * 0 + 1], 1) - s.c; r = np.linalg.norm(h, axis=1); d = h / np.maximum(r, 1e-6)[:, None]; R = ornek(s.S, d) + PAY; it = np.where((r < R) & (d[:, 1] > -.93), R - r, 0)
        dl = d * it[:, None]; dl[:, 1] *= ky; X = X + (dl @ A[:3, :3].T) * (1 - k) + (dl @ P[:3, :3].T) * k; geri = -nr(A[:3, 2])
        for (a, b), rr in zip(L, s.rad):
            e = b - a; tt = np.clip(((X - a) @ e) / max(e @ e, 1e-9), 0, 1); n = X - a - tt[:, None] * e; u = np.linalg.norm(n, axis=1); R = (rr + PAY) * w; ic = u < R; n = n / np.maximum(u, 1e-6)[:, None]; g = n @ geri; n = np.where((g < .35)[:, None], nr(n + geri * (-g + .35)[:, None]), n); X = X + n * np.where(ic, R - u, 0)[:, None]
        return X.reshape(p.shape)
    def adim(s, K, dt):
        """bir kare: K kemik dünyaları"""
        M = K['spine_03'] @ s.Bi['spine_03']; P = K['pelvis'] @ s.Bi['pelvis']; c1 = s.capa(K); L1 = s.uz(K); n = max(1, min(4, int(np.ceil(dt * 60 - .01)))); h = dt / n; c0, L0, G0 = s.o, s.L, s.G; w = s.w
        if np.linalg.norm(c1[2] - c0[2]) > 2.5 * w: s.basla(K); return
        esin = 1. if s.azalt else ESIN; yn = nr(M[:3, 0] * [1, 0, 1]); y0 = nr(s.yon * [1, 0, 1]); a = np.arctan2(yn[0] * y0[2] - yn[2] * y0[0], yn @ y0) * esin / n; s.yon = M[:3, 0].copy()
        s.hiz += (min(np.linalg.norm(c1.mean(0) - c0.mean(0)) / max(dt, 1e-4) / w, 8.) - s.hiz) * min(1., dt * 6); s.zaman += dt; geri = -nr(M[:3, 2]); fz = np.arange(1, s.R + 1)[:, None] * -1.25 + np.arange(s.C)[None] * .75; ruz = (geri[None, None] * (np.sin(s.zaman * 11 + fz) * np.arange(1, s.R + 1)[:, None] / s.R)[..., None] * DALGA * s.hiz * w) if not s.azalt else 0.
        for i in range(1, n + 1):
            t = i / n; ce = c0 + (c1 - c0) * t; dc = (c1 - c0).mean(0) / n * esin; o = ce.mean(0); q = s.p[1:]; g = q + dc
            ca, sa = np.cos(a), np.sin(a); r = g - o; g = o + np.stack([r[..., 0] * ca + r[..., 2] * sa, r[..., 1], r[..., 2] * ca - r[..., 0] * sa], -1); v = s.v[1:] * np.exp(-(SON * (3 if s.azalt else 1)) * h); v[..., 1] -= YER * w * h; v = v + ruz * h * 4
            G = tuple(A + (B_ - A) * t for A, B_ in zip(G0, (M, P))); hedef = np.einsum('ij,rcj->rci', G[0][:3, :3], s.D[1:]) + G[0][:3, 3]
            y = g + v * h; ck = 1 - np.exp(-CEK * h); x_ = nr(G[0][:3, 0]); y = y + x_ * (((hedef - y) @ x_) * ck)[..., None] + (hedef - y) * ck * .25; p = np.concatenate([ce[None], y]); L = L0 + (L1 - L0) * t
            for _ in range(TUR):
                for r_ in range(1, s.R + 1): e = p[r_] - p[r_ - 1]; u = np.maximum(np.linalg.norm(e, axis=1), 1e-6); f = s.dik[r_ - 1] / u; f = np.where(f > 1.12, f / 1.12, np.where(f < 1, f, 1)); p[r_] = p[r_ - 1] + e * f[:, None]
                for c in range(s.C - 1):
                    e = p[1:, c + 1] - p[1:, c]; u = np.maximum(np.linalg.norm(e, axis=1), 1e-6); k = (u - s.yat[:, c]) / u * .5 * np.where(u > s.yat[:, c], .9, .35); p[1:, c] += e * k[:, None]; p[1:, c + 1] -= e * k[:, None]
                p[1:] = s.carp(p[1:], G, L)
            s.v[1:] = (p[1:] - g) / h; hz = np.linalg.norm(s.v, axis=2, keepdims=True); mx = 9 * w; s.v *= np.minimum(1, mx / np.maximum(hz, 1e-6)); s.p = p
        s.o = c1; s.L = L1; s.G = (M, P)
    def donusum(s, K):   # fk dünyası sağ elli, sırt çerçevesi sol elli: üçüncü eksen ters (Unity'de ikisi de sol elli)
        """düğüm no → dinlenme çerçevesinden dünyaya 4×4 (0. satır: gövde)"""
        o = {}; f = lambda p, r, c: cer(p[min(r + 1, s.R), c] - p[r - 1, c], p[r, min(c + 1, s.C - 1)] - p[r, max(c - 1, 0)])
        for r in range(1, s.R + 1):
            for c in range(s.C): A = f(s.p, r, c) * [1, 1, -1]; Bq = f(s.D, r, c); R = A @ Bq.T * s.w; T = np.eye(4); T[:3, :3] = R; T[:3, 3] = s.p[r, c] - R @ s.D[r, c]; o[r * s.C + c] = T
        for c in range(s.C): bs, w = s.aw[c]; o[c] = sum(q * (K[b] @ s.Bi[b]) for b, q in zip(bs, w))
        return o
def cer(as_, yan): y = -nr(as_); x = nr(yan - y * (yan @ y)); return np.stack([x, y, np.cross(x, y)], 1)
