# Oyunun yaptığı (Game/SirtAg.cs) işin aynısı: ürünü bedene uydurur, klip karesine giydirir.
import numpy as np
from beden import *
from kalip import tablo, C0, R0, KEMIK, normal
def uydur(V, cap, t):
    """Sprint ölçüsündeki köşeleri t bedenine taşır. cap: None köşe köşe, (3,) katı parça çapası, (n, 3) köşe başına çapa (kuyruk halkaları, kazanın dilimleri)"""
    c, R, ky = tablo(t); q = (V if cap is None else np.atleast_2d(cap)) - C0; r = np.linalg.norm(q, axis=1); d = q / np.maximum(r, 1e-9)[:, None]; r0 = ornek(R0, d); d2 = d
    if t == 'tuycuk':   # yumurta gövde: boyun yok, yaka kolların hizasına iner
        p = np.arccos(np.clip(d[:, 1], -1, 1)); a = np.arctan2(d[:, 0], d[:, 2]); P0 = np.radians(66 - 14 * (.5 - .5 * np.cos(a))); p2 = P0 + p * (PM - P0) / PM; d2 = np.stack([np.sin(p2) * np.sin(a), np.cos(p2), np.sin(p2) * np.cos(a)], -1)
    k = 1 - np.clip((r - r0 - .35) / 1.2, 0, 1) if cap is None else 1.; X = c + d2 * (r + (ornek(R, d2) - r0) * k)[:, None]
    X[:, 1] *= np.where(X[:, 1] < 0, ky, 1)
    if cap is not None: X = X + (V - np.atleast_2d(cap)) * np.sqrt(ky)      # katı parça: biçimi bozulmaz, boyu bacak oranının kareköküyle
    return X
YANAS = ('tuycuk',)
def aciklik(V, c, R, ky):   # köşelerin gövde yüzeyine en küçük uzaklığı
    q = np.stack([V[:, 0], np.where(V[:, 1] < 0, V[:, 1] / ky, V[:, 1]), V[:, 2]], -1) - c; r = np.linalg.norm(q, axis=1); d = q / np.maximum(r, 1e-9)[:, None]; return (r - ornek(R, d)).min()
def yanas(V, C, X, t):   # SirtKalip.Yanas ile aynı: katı sırt eşyası Tüycük'ün ve hamamböceğinin sırtına Sprint'teki kadar yakın durur
    c, R, ky = tablo(t); X = X.copy()
    for a in np.unique(C, axis=0):
        k = (C == a).all(1); h = aciklik(V[k], C0, R0, 1.); q = uydur(a[None], a, t)[0] - c; q[1] = 0; q /= max(np.linalg.norm(q), 1e-9)
        for _ in range(3): X[k] -= q * (aciklik(X[k], c, R, ky) - h)
    return X
def _birlestir(u):
    if not hasattr(u, '_b'):
        n = max(p['W'].shape[1] for p in u.p); W = np.concatenate([np.pad(p['W'], ((0, 0), (0, n - p['W'].shape[1]))) for p in u.p]); o = np.cumsum([0] + [len(p['V']) for p in u.p]); u._b = (W, np.concatenate([p['T'] + k for p, k in zip(u.p, o)]), np.concatenate([p['U'] for p in u.p]), o)
    return u._b
def dinlenme(u, t):
    if not hasattr(u, '_d'): u._d = {}
    if t not in u._d:
        W, T, U, o = _birlestir(u); g = 'kedi' if t in ('tavsan', 'panda') and (W.argmax(1) >= KEMIK.index('pelvis')).all() else t; V = np.concatenate([uydur(p['V'], p['cap'], g) for p in u.p])
        if t in YANAS and (W.argmax(1) < KEMIK.index('pelvis')).any():
            C = np.concatenate([np.full((len(p['V']), 3), np.nan) if p['cap'] is None else np.broadcast_to(np.atleast_2d(p['cap']), (len(p['V']), 3)) for p in u.p]); k = ~np.isnan(C[:, 0]); V0 = np.concatenate([p['V'] for p in u.p])
            if k.any(): V[k] = yanas(V0[k], C[k], V[k], t)
        N = normal(V, T)   # g: SirtKalip.Tablo ile aynı, bel eşyası kuyruk topunu görmez
        for p, a in zip(u.p, o):
            if p['N'] is not None: N[a:a + len(p['V'])] = p['N']
        u._d[t] = (V, N, None if u.dugum is None else uydur(u.dugum.reshape(-1, 3), None, t).reshape(u.dugum.shape))
    return u._d[t]
def poz(u, t, f, dug=None, ek=None):
    """köşeler fk dünyasında. dug: {düğüm no: 4×4 (dinlenme → dünya, sırt çerçevesinden)}"""
    m = model(t); W, T, UV, _ = _birlestir(u); V, N, D = dinlenme(u, t); M0 = cerceve(t)[0]; f0 = m.idle; ek = {} if ek is None else ek; n = len(KEMIK); M = np.zeros((W.shape[1], 4, 4))
    for i, b in enumerate(KEMIK): M[i] = ek.get(b, np.eye(4)) @ kemik(m, b, f) @ np.linalg.inv(kemik(m, b, f0)) @ M0
    for i in range(n, W.shape[1]): M[i] = M[0] if dug is None or i - n not in dug else dug[i - n]
    if getattr(u, 'bacak', 0): M[n], M[n + 1] = [ek.get(b, np.eye(4)) @ kemik(m, b, f) @ np.linalg.inv(kemik(m, b, f0)) @ M0 for b in ('thigh_l', 'thigh_r')]
    A = np.einsum('ij,jkl->ikl', W, M); X = np.einsum('ikl,il->ik', A[:, :3, :3], V) + A[:, :3, 3]; Q = np.einsum('ikl,il->ik', A[:, :3, :3], N / (cerceve(t)[1] ** 2)); return X, Q / np.maximum(np.linalg.norm(Q, axis=1)[:, None], 1e-12), UV, T[:, ::-1], None
