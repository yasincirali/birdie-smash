# Kaz tüyü: sapı, tek tek barbları ve dipteki hav Blender eğrileri. Düz durur (x yana, y boya, z yukarı; boy 1), düşük ağ üstüne pişer; Tüy bıyık ve
# Tüy top kalkanı aynı tüyü kullanır. python3 tuy.py → tuy.npz (iki tüyün ızgarası), tuy_n.png, tuy_ao.png, tuy_renk.png (256×256, tüy başına 128×256)
import sys, os, numpy as np
B0 = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, B0)
from bl import *
from PIL import Image
sm = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((np.asarray(x, float) - a) / (b - a), 0, 1))
hx = lambda h: np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
EN, HN, K = .155, 15, 5   # yarı en; ızgara
KES = {0: {-1: (.52, .80), 1: (.68,)}, 1: {-1: (.62,), 1: (.46, .76)}}   # barbların ayrıldığı yerler (tüy, yan)
def en(t, yan, tip):   # tüyün yan çizgisi: dipte dar, ortada dolgun, uçta yuvarlak-sivri; ayrılan yerlerde çentik
    w = EN * (1. if yan > 0 else .82) * (.10 + .90 * sm(.03, .34, t)) * np.sqrt(np.maximum(.0, 1 - np.clip((t - .55) / .45, 0, 1) ** 2.1)); d = np.asarray(t, float)
    for c in KES[tip][yan]: w = w * (1 - .34 * np.exp(-((d - c) / .022) ** 2) * (d < c + .05))
    return w
bom = lambda x: -.55 * x * x - .10 * abs(x)   # V kesit
def sap(t): return .035 * np.sin(np.pi * t)
def yuksek(tip):
    r = np.random.default_rng(3 + tip); S = [[(0, y, .012 + sap(y), .0115 * (1 - .85 * y) + .0012, 0) for y in np.linspace(-.02, .985, 9)]]; R = [1.35]; n = 50
    for yan in (-1, 1):
        for i in range(n):
            t0 = .06 + .90 * (i + .4 * r.random()) / n; il = .085 + .10 * (1 - t0); w = float(en(min(.995, t0 + il * .75), yan, tip)); kay = sum(.020 * np.sign(t0 + il * .7 - c) * np.exp(-((t0 + il * .7 - c) / .05) ** 2) for c in KES[tip][yan]); Q = []
            for u in np.linspace(0, 1, 6):
                x = yan * w * u * (1.03 + .03 * r.random() * (u > .9)); y = t0 + il * (u ** .8) + kay * u ** 2; y = min(y, 1.02 - .02 * u); Q.append((x, y, sap(min(1, y)) + bom(x) + .006 * np.sin(np.pi * u) + .003 * r.random(), 0.0142 * (1 - .55 * u ** 2), 0))
            S.append(Q); R.append(.95 + .09 * r.random())
    for i in range(46):   # dipte yumuşak hav
        a = (r.random() - .5) * 2; t0 = .03 + .17 * r.random(); L = .10 + .07 * r.random(); S.append([(a * L * u, t0 + .10 * u + .02 * np.sin(5 * u + i), .02 * r.random() * u + .010 + sap(t0), .0048 * (1 - .5 * u), 0) for u in np.linspace(0, 1, 5)]); R.append(1.02)
    e = egri('barb%d' % tip, S, 1., 4); e.data.bevel_resolution = 1; o = aga(e); bpy.data.objects.remove(e); o.data.shade_smooth(); V = koseler(o); nk = [len(q) for q in S]; pay = [(4 * (q - 1) + 1) for q in nk]; c = len(V) / sum(pay); k = np.repeat(R, [int(round(p * c)) for p in pay])[:len(V)]; k = np.r_[k, np.ones(len(V) - len(k))]
    y = V[:, 1]; C = np.stack([np.interp(y, [0, .14, .32, .8, 1], [hx(h)[j] for h in ('#c9d8ee', '#dfe9f7', '#ffffff', '#ffffff', '#f3f7ff')]) for j in range(3)], 1) * np.minimum(1.06, k)[:, None]; s = np.arange(len(V)) < int(round(pay[0] * c)); C[s] = hx('#d2b878'); boyali(o, C); return o
def izgara(tip):   # düşük tüy: HN × K, (x, y, z) ve doku yeri
    t = np.r_[0, np.linspace(.05, 1, HN - 1)]; c = sorted(KES[tip][-1] + KES[tip][1]); t[1:-1] += [0] * (HN - 2); X = np.zeros((HN, K, 3))
    for q in c: i = int(np.argmin(abs(t[2:-2] - q))) + 2; t[i] = q
    for i, a in enumerate(t):
        for j, u in enumerate(np.linspace(-1, 1, K)): x = u * float(en(min(a, .985), 1 if u > 0 else -1, tip)); X[i, j] = (x, a, sap(a) + bom(x))
    U = np.stack([(tip + .5 + X[..., 0] / (2.15 * EN)) / 2, 1 - (.012 + .976 * (1 - X[..., 1]))], -1); return X, U
def ucgen(R, K):
    T = []
    for i in range(R - 1):
        for k in range(K - 1): a, b, c, d = i * K + k, i * K + k + 1, (i + 1) * K + k + 1, (i + 1) * K + k; T += [(a, b, c), (a, c, d)] if (i + k) % 2 else [(a, b, d), (b, c, d)]
    return np.array(T)
if __name__ == '__main__':
    sifirla(); D = {}; f = None; hi = [yuksek(0), yuksek(1)]; f = Firin(512, .06, (.93, .95, 1.)); T = ucgen(HN, K)
    for tip in (0, 1):
        X, U = izgara(tip); D['X%d' % tip], D['U%d' % tip] = X.astype(np.float32), U.astype(np.float32); V = X.reshape(-1, 3); n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T_ = T if n[:, 2].sum() > 0 else T[:, ::-1]; f.pisir(agyap('lo%d' % tip, V, T_, None, U.reshape(-1, 2)), [hi[tip]], .06, .16)
    n, a, r = f.al(); np.savez_compressed(os.path.join(B0, 'tuy.npz'), **D); g = np.clip(1 - .62 * (1 - a), .3, 1)[..., None]; r[:, 256:] *= (.955, .96, .975); r *= (.84, .86, .90); r = r * np.concatenate([g ** 1.1, g ** 1.0, g ** .80], -1); y = lambda A, ad: Image.fromarray(np.round(np.clip(A, 0, 1) * 255).astype(np.uint8)).resize((256, 256), Image.LANCZOS).save(os.path.join(B0, ad)); y(n, 'tuy_n.png'); y(r, 'tuy_renk.png'); KAR = os.path.join(B0, '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter'); y(n, os.path.join(KAR, 'yuz_tuy_n.png')); y(r, os.path.join(KAR, 'yuz_tuy.png')); print('tüy', [len(o.data.vertices) for o in hi])
