import os
# Dolaptaki yüz ürünleri, yeniden modellendi (2026-12-22, yasin: "Varolan bıyık sakal yüz itemlerini forma pelerin gibi kaltesix olan
# itemlerin de kalitelerini artırmalısın"). Kullanım: python3 urunler.py [ad ...]  → Resources/karakter/aks/<ad>.bytes (BSA4)
import sys, math, numpy as np
from kit import *
HEP = {}
def urun(f): HEP[f.__name__] = f; return f
def yaprak(W, kok=.55, bel=.4, us=2., uc=.12): return lambda t: W * (kok + (1 - kok) * float(sm(0, bel, t))) * max(uc, 1 - max(0., (t - bel) / (1 - bel)) ** us)
def kil(u, P, h, w, d, mat, HN=8, K=7, yer=None, **a):   # yüz yüzeyini izleyen tutam: P (x, y), h yükseklik
    P = np.array(P, float); t = np.linspace(0, 1, max(HN, 9)); q = cr(P, t); hh = cr(np.array(h, float)[:, None], t)[:, 0]; Q = yz(q[:, 0], q[:, 1], hh)
    return u.tutam(Q, w if callable(w) else yaprak(w), d if callable(d) else yaprak(d, .6), mat, yer, HN, K, **a)

@urun
def biyik():   # Kalın bıyık: burnun altından dudağın üstüne dökülen gür, fırça gibi bıyık
    u = Urun(3); u.kat = 'ust'; m = sac('#4a2c18'); r = u.r
    for s in (1, -1):
        for kat, n, h, w in ((0, 10, .0035, .0062), (1, 9, .0072, .0052), (2, 5, .0100, .0042)):
            for i in range(n):
                f = i / (n - 1); f = f if kat < 2 else .12 + .6 * f; e = lambda k: r.uniform(-k, k)
                x0 = .0015 + .021 * f + e(.0008); y0 = .7625 - .0035 * f - .0012 * kat; x1 = .0045 + .0475 * f ** .92 + e(.0012); y1 = .7345 - .0045 * f ** 2 + e(.0014) + .002 * kat
                xm, ym = x0 + (x1 - x0) * .52 + .003 * f, y0 + (y1 - y0) * .36
                kil(u, [(s * x0, y0), (s * xm, ym), (s * x1, y1)], [h * .45, h * 1.12, h * .62], yaprak(w, .6, .35, 2.4, .2), yaprak(.0036, .6, .4, 2.2, .3), m, 7, 6)
    return u

@urun
def pos_biyik():   # Pos bıyık: ortadan iki yana taranmış, uçları yukarı kıvrık, uzun ve dolgun
    u = Urun(5); u.kat = 'ust'; m = sac('#3a231a'); r = u.r
    for s in (1, -1):
        for i in range(13):
            f = i / 12; k = (i * 7 % 13) / 12; e = lambda q: r.uniform(-q, q); a = f - .5     # f: demetin altından üstüne
            P = [(s * (.0012 + .002 * k), .7525 + .0105 * a), (s * .021, .7475 + .015 * a), (s * .046, .7405 + .0100 * a), (s * (.0640 - .003 * a), .7415 + .0060 * a), (s * (.0765 - .003 * a), .7500 + .0022 * a), (s * (.0785 - .0016 * a), .7605 + .0006 * a), (s * (.0730 + .0012 * k), .7672 - .0010 * k)]   # bütün teller tek kıvrımda toplanır
            h = .0045 + .0065 * math.cos(a * 2.6) + .0012 * k; kil(u, P, [h * .6, h * 1.1, h, h * .85 + .001, .0078 + .0012 * k, .0076 + .0008 * k, .0074], yaprak(.0062, .55, .35, 1.25, .08), yaprak(.0042, .6, .35, 1.3, .14), m, 13, 6)
    return u

@urun
def kecisakal():   # Keçi sakalı: alt dudağın altından çeneye inen, sivri uçlu sakal
    u = Urun(7); u.kat = 'alt'; m = sac('#4a2f1c'); r = u.r
    for i in range(6):    # dudak altı tutamı
        f = i / 5 * 2 - 1; kil(u, [(f * .0075, .7175), (f * .0088, .708), (f * .0075, .697)], [.0008, .0045, .0055], .0046, .003, m, 6, 6)
    # kat 0 dipte ve arkada (çenenin altı), kat 3 en önde: kökler yüzeye gömülü, uçlar tek sivri uçta toplanır
    for kat, n, R, y0, h, uz in ((0, 9, .025, .6860, .002, 0.), (1, 11, .0255, .6935, .0045, .004), (2, 9, .0215, .7015, .0060, .009), (3, 6, .0125, .7075, .0072, .013)):
        for i in range(n):
            f = i / (n - 1) * 2 - 1; x = f * R; y = y0 + .010 * f * f + r.uniform(-.0012, .0012); a = yz(x, y, -.0012); b = yz(x * 1.02, y - .009, h); c = np.array([x * .74, .672 - uz * .3, .1385 + h * .9 - .016 * f * f])
            uc = np.array([x * .16 + r.uniform(-.0015, .0015), .645 - uz + .013 * abs(f) ** 1.7 + r.uniform(-.002, .002), .137 + h * .8]); u.tutam([a, b, c, uc], yaprak(.0062, .5, .35, 1.7, .1), yaprak(.0042, .45, .35, 1.7, .15), m, None, 9, 6, dis=nrm([f * .6, 0, 1]))
    return u

@urun
def noel_sakal():   # Noel Baba sakalı: şakaktan çeneye dolanan, kat kat dalgalı, dolgun ak sakal ve kıvrık bıyık
    u = Urun(9); r = u.r; m = tel('#f6f3ec', .3); YR = lambda a: np.interp(abs(a), [0, 10, 16, 24, 34, 48, 64, 82], [.711, .712, .720, .746, .7625, .7730, .7920, .8180])
    u.kat = 'alt'; T5 = np.linspace(0, 1, 6)
    def orta(a):   # sakal gövdesinin ön eğrisi: kenardan kabarıp aşağı, uçta toplanır
        q = abs(a) / 84; y0 = float(YR(a)); boy = .100 - .016 * q ** 2.2; p0 = yan(a, y0, -.002)[0]; p1 = yan(a * .985, y0 - .010, .0080 - .0015 * q)[0]; p2 = yan(a * .97, y0 - .026, .0135 - .0020 * q)[0]; x = p0[0]; on = .150 - .112 * q ** 1.45
        p2[2] = max(p2[2], on * .98 * (1 - q)); p3 = np.array([x * .93, y0 - boy * .55, on + .006]); p4 = np.array([x * .80, y0 - boy * .80, on + .004]); p5 = np.array([x * .60, y0 - boy, on - .010])
        if q > .5: k = float(sm(.5, .75, q)); z5 = p1[2] + .006;  p3 = p3 * (1 - k) + np.array([x * .985, y0 - boy * .55, z5 + .004]) * k; p4 = p4 * (1 - k) + np.array([x * .95, y0 - boy * .8, z5 + .008]) * k; p5 = p5 * (1 - k) + np.array([x * .88, y0 - boy, z5 + .010]) * k
        return np.array([p0, p1, p2, p3, p4, p5])
    A = np.linspace(-84, 84, 43); G = np.array([orta(a) for a in A]); from scipy.ndimage import gaussian_filter1d as g1; G[:, 2:] = g1(G[:, 2:], 3.2, axis=0, mode='nearest'); G[:, 1] = g1(G[:, 1], 1.5, axis=0, mode='nearest')   # [az][nokta]
    def F(a, t): i = np.clip((np.asarray(a, float) + 84) / 168 * 42, 0, 41.999); k = i.astype(int); f = (i - k)[:, None, None]; g = G[k] * (1 - f) + G[k + 1] * f; return np.array([cr(g[j], np.array([t[j]]))[0] for j in range(len(k))])
    def Nf(a, t): e = F(np.clip(a + 2, -84, 84), t) - F(np.clip(a - 2, -84, 84), t); g = F(a, np.clip(t + .04, 0, 1)) - F(a, np.clip(t - .04, 0, 1)); return nrm(np.cross(g, e)) * 1.
    SA = np.linspace(-84, 84, 29); X, U = [], []; rt = [0, .08, .2, .36, .52, .68, .84, .96]
    for t in rt: X.append(F(SA, np.full(29, t)) - Nf(SA, np.full(29, t)) * (.0025 if t else 0)); U.append([uvyer('orta', abs((x / 9) % 2 - 1), t) for x in SA])
    dip = F(SA, np.full(29, 1.)); X.append(dip + [0, .001, -.006]); U.append(U[-1])
    for t, c in ((.5, .55), (1., 1.)): X.append(dip * (1 - t) + np.stack([dip[:, 0] * .8, np.maximum(dip[:, 1] + .030, np.minimum(YR(0) - .034, dip[:, 1] + .05)), dip[:, 2] * .55 + .01], -1) * t + [0, 0, -.008]); U.append([uvyer('koyu2', abs((x / 9) % 2 - 1), c) for x in SA])
    u.ag(np.array(X), U, False, m)
    for t0, n, boy, h, w in ((.52, 12, .50, .0032, .0108), (.34, 14, .50, .0040, .0104), (.17, 15, .50, .0046, .0100), (.09, 16, .50, .0050, .0096), (.00, 20, .46, .0044, .0084)):
        for i in range(n):   # dalga bütün tutamlarda aynı fazda (yan yana akar, birbirini kesmez); sağ sol eş
            f = i / (n - 1) * 2 - 1; s = 1 if f >= 0 else -1; a = f * (83 if t0 < .5 else 76) + r.uniform(-1.8, 1.8) * (abs(f) < .95); g = r.uniform(0, .10) + .05 * (i % 2) if t0 else r.uniform(0, .035); t = np.linspace(max(0, t0 + g), min(1.08, t0 + boy + g + r.uniform(-.10, .10)), 7); az = np.clip(a * (1 - .16 * (t - t0)) + s * 2.6 * np.sin(t * 9.5 + abs(f) * 1.2) * min(1, abs(f) * 5), -84, 84); tt = np.clip(t, 0, 1); q = np.linspace(0, 1, 7)
            Q = F(az, tt) + nrm(g1(Nf(az, tt), 1.2, axis=0, mode='nearest')) * (np.interp(q, [0, .16, .55, 1], [-.0030, h * .7, h, h * .55])[:, None]); Q[-1, 1] -= max(0, t[-1] - 1) * .12 + .002
            u.tutam(Q, yaprak(w * (1 - .12 * abs(f)) * r.uniform(.85, 1.15), .30, .42, 1.9, .08), yaprak(.0036, .25, .45, 2., .2), m, ['orta', 'acik', 'koyu1', 'acik', 'orta'][r.integers(5)], 6 if t0 > .1 else 7, 5, dis=Nf(az, tt))
    for k in range(5): f = k / 4 * 2 - 1; kil(u, [(f * .011, .7190), (f * .015, .707), (f * .013, .692)], [.000, .0085, .0150], .0062, .0040, m, 7, 6, yer='acik')
    u.kat = 'ust'
    for s in (1, -1):
        for i in range(9):
            f = i / 8 - .5; k = (i * 5 % 9) / 8; L = .066 - .010 * abs(f) - .006 * k; P = [(s * .0012, .7535 + .011 * f), (s * .020, .7495 + .016 * f), (s * .042, .7415 + .010 * f), (s * (L - .006), .7345 + .006 * f), (s * (L + .003 * f), .7265 + .012 * f + .006 * k)]
            h = .008 + .0085 * math.cos(f * 2.8) + .0015 * k; kil(u, P, [h * .6, h * 1.1, h * 1.05, h * .95, h * .8], yaprak(.0078, .55, .4, 1.6, .14), yaprak(.0055, .6, .4, 1.6, .2), m, 10, 6, yer=['orta', 'acik', 'acik'][i % 3])
    return u

@urun
def krema_biyik():   # Krem şanti bıyık: sıkma torbasından çıkmış gibi yivli, burgulu krema; üstünde şeker taneleri
    u = Urun(4); u.kat = 'ust'; m = duz('#fffaf0', .5); r = u.r
    def krema(P, h, R, HN, bog, tur, K=30, yiv=5, uc=.12):
        t = np.linspace(0, 1, HN); q = cr(P, t); hh = cr(np.array(h, float)[:, None], t)[:, 0]; M = yz(q[:, 0], q[:, 1], hh); Tn = nrm(np.gradient(M, axis=0)); n0 = nor(M[:, 0], M[:, 1]); N = nrm(n0 - Tn * (n0 * Tn).sum(1)[:, None]); Bn = np.cross(Tn, N); ph = np.arange(K) * 2 * np.pi / K; X = []
        for i, a in enumerate(t):
            g = R * (max(uc, (1 - max(0, a - .15) ** 1.6 * .92)) if a < .97 else uc) * (.88 + .16 * abs(math.sin(a * bog * math.pi)) if bog else 1) * min(1, .55 + a * 6); y = g * (1 + .17 * np.cos(yiv * (ph - tur * a * 2 * np.pi))); X.append(M[i] + N[i] * (y * np.cos(ph))[:, None] + Bn[i] * (y * np.sin(ph))[:, None])
        u.ag(X, None, True, m, (M[-1] + (M[-1] - M[-2]) * .9, (0, 0)), (M[0], (0, 0))); return M, N, R
    for s in (1, -1):
        M, N, _ = krema([(s * .003, .7505), (s * .020, .7480), (s * .040, .7435), (s * .054, .7470), (s * .0575, .7575)], [.007, .0085, .008, .007, .007], .0115, 30, 2.4, s * .55)
    # ortadaki tepecik: üste doğru sivrilen gül
    a = np.linspace(0, 1, 9); K = 24; ph = np.arange(K) * 2 * np.pi / K; o = yz(0, .7515, .010); X = []
    for t in a: g = .0108 * (1 - t) ** .75 * (.85 + .15 * math.cos(t * 9)) + .0004; y = g * (1 + .20 * np.cos(6 * (ph - t * 1.4))); X.append(o + np.stack([y * np.sin(ph), .0025 * t + y * np.cos(ph), np.full(K, .0145 * t)], -1))
    u.ag(X, None, True, m, (o + [0, .0035, .0160], (0, 0)), ters=True)
    for i, c in enumerate(['#ff5d8f', '#37c5f0', '#ffc531', '#7bd84b', '#ff5d8f', '#9b6bff', '#37c5f0', '#ffc531', '#7bd84b', '#ff7a3d']):
        s = 1 if i % 2 else -1; x = s * (.012 + .0085 * (i // 2)); y = .7490 - .0004 * (x * 1e3) * .12 + r.uniform(-.0035, .0045); c0 = yz(x, y, .0178 - .0012 * (i // 2)); an = r.uniform(0, 3.14); d = np.array([math.cos(an), math.sin(an), 0]) * .0027; u.capa = c0; u.boru([c0 - d, c0 - d * .5, c0 + d * .5, c0 + d], .0012, duz(c, .5), 4, 6); u.capa = None
    return u

def tuy(u, Q, W, dis, HN=12, K=5, kivrim=.18, mat=None, r=None):   # gerçek kaz tüyü: V kesitli iki yüzlü yelek, sapı ve yer yer ayrılmış barbları
    mat = mat or doku('#ffffff', .22); t = np.linspace(0, 1, HN); M = cr(Q, t); Tn = nrm(np.gradient(M, axis=0)); n0 = np.broadcast_to(np.asarray(dis, float), M.shape); N = nrm(n0 - Tn * (n0 * Tn).sum(1)[:, None]); Bn = np.cross(Tn, N); r = r or u.r
    from urun_doku import duv
    k = np.linspace(-1, 1, K); en = np.array([W * (float(sm(.10, .32, a)) * .94 + .06) * math.sqrt(max(.02, 1 - max(0, (a - .62) / .38) ** 2.2)) for a in t]); as_ = np.where(k[None, :] > 0, 1., .78) * (1 - .13 * (r.random((HN, K)) > .72) * (np.abs(k) > .9)); X = M[:, None] + Bn[:, None] * (k[None, :] * as_ * en[:, None])[..., None] - N[:, None] * (kivrim * en[:, None] * np.abs(k[None, :]) ** 1.5)[..., None] - Tn[:, None] * (.45 * en[:, None] * np.abs(k[None, :]))[..., None] * .5
    U = np.array([[duv('tuy', .5 + .5 * j, a) for j in k] for a in t]); on, ar = X + N[:, None] * .0004, X - N[:, None] * .0004; u.ag(on, U, False, mat, ters=True); u.ag(ar, U, False, mat)
    u.boru(M - N * .0001, lambda a: ((.0011 * (1 - .8 * a),) * 2), duz('#e8d9b4', .4), HN, 5, ham=True)

def tuy_bl(u, Q, W, dis, tip, mat, kiv=0., seyrek=1):   # Blender tüyü (tool/karakter/blender/tuy.py) eğriye oturur; iki yüzü de görünür
    z = np.load(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'blender', 'tuy.npz')); X, U = z['X%d' % tip].astype(float), z['U%d' % tip].astype(float); t = X[:, 2, 1]; M = cr(Q, np.clip(t, 0, 1)); Tn = nrm(np.gradient(M, axis=0)); n0 = np.broadcast_to(np.asarray(dis, float), M.shape); N = nrm(n0 - Tn * (n0 * Tn).sum(1)[:, None]); Bn = np.cross(Tn, N); k = W / .155
    b = kiv * t; N, Bn = N * np.cos(b)[:, None] + Bn * np.sin(b)[:, None], Bn * np.cos(b)[:, None] - N * np.sin(b)[:, None]; Y = M[:, None] + Bn[:, None] * X[..., :1] * k + N[:, None] * (X[..., 2:] - X[:, 2:3, 2:]) * k * 1.5; u.ag(Y + N[:, None] * .0003, U, False, mat, ters=True); u.ag(Y - N[:, None] * .0003, U, False, mat)
@urun
def tuy_biyik():   # Tüy bıyık (2026-12-23, Blender): iri kaz tüylerinden gür palabıyık; burnun altından iki yana dökülür, kat kat biner, uçları yukarı kıvrılır
    u = Urun(6); u.kat = 'ust'; m = (5, (255, 255, 255), 1., .25, 0., 0.)
    for s in (1, -1):
        for P, h, W, tip, e, kv in ((((-.001, .7570), (.020, .7585), (.040, .7640), (.0560, .7790)), (.0030, .0060, .0062, .0070), .0100, 0, .55, 0.),    # arkadan öne
                                    (((-.002, .7560), (.022, .7520), (.047, .7530), (.0680, .7730)), (.0040, .0084, .0082, .0090), .0112, 1, .25, 0.),
                                    (((-.002, .7560), (.020, .7450), (.046, .7410), (.0700, .7570)), (.0052, .0108, .0100, .0094), .0116, 0, -.05, 0.),
                                    (((-.001, .7575), (.012, .7470), (.030, .7385), (.0500, .7400)), (.0064, .0134, .0130, .0112), .0108, 1, -.05, 0.),
                                    (((-.001, .7580), (.006, .7490), (.016, .7400), (.0300, .7350)), (.0080, .0156, .0156, .0130), .0098, 0, 0., 0.)):
            Q = [yz(s * x, y, q) for (x, y), q in zip(P, h)]; tuy_bl(u, Q, W, nrm(nor(s * P[2][0] * .75, P[2][1]) + np.array([0, e, 0])), tip, m, kv * s)
    return u

# ---- gözlükler: çerçeve düzlemi yüzün önünde, yana doğru başın çevresini izler; saplar yüzeyi izleyip kulağın üstünden arkasına iner ----
from urun_doku import duv
GY = .822
class Duzlem:
    def __init__(s, z0=.1605, k=3.4, egik=.10): s.z0, s.k, s.e = z0, k, egik
    def __call__(s, p, h=0): p = np.asarray(p, float); x, y = p[..., 0], p[..., 1]; return np.stack([x, y, s.z0 - s.k * x * x + s.e * (y - GY)], -1) + s.n(p) * np.asarray(h, float)[..., None]
    def n(s, p): p = np.asarray(p, float); x = p[..., 0]; return nrm(np.stack([2 * s.k * x, np.full_like(x, -s.e), np.ones_like(x)], -1))
def egri(P, N):   # kapalı düzlem eğrisi: köşe noktalarından yumuşak, eşit aralıklı
    P = np.array(P, float); n = len(P); t = np.linspace(0, n, 400, endpoint=False); i = t.astype(int); f = (t - i)[:, None]; a, b, c, d = (P[(i + k) % n] for k in (-1, 0, 1, 2)); Q = .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(np.r_[Q, Q[:1]], axis=0), axis=1))]; g = np.linspace(0, L[-1], N, endpoint=False); Q = np.r_[Q, Q[:1]]; return np.stack([np.interp(g, L, Q[:, k]) for k in (0, 1)], 1)
def dis2(P):   # düzlem eğrisinin dış normali
    t = np.roll(P, -1, 0) - np.roll(P, 1, 0); n = np.stack([t[:, 1], -t[:, 0]], 1); n /= np.linalg.norm(n, axis=1)[:, None]; alan = (P[:, 0] * np.roll(P[:, 1], -1) - np.roll(P[:, 0], -1) * P[:, 1]).sum(); return n if alan > 0 else -n
def cerceve(u, D, P, en, kal, mat, K=8, uv=None, on=0., kup=3.5):   # en: dışa doğru, kal: derinlik
    n = dis2(P); ph = (np.arange(K) + .5) * 2 * np.pi / K; c, q = np.cos(ph), np.sin(ph); k = (np.abs(c) ** kup + np.abs(q) ** kup) ** (-1 / kup); c, q = c * k, q * k; en = np.broadcast_to(en, (len(P),))
    X = np.array([D(P[i] + n[i] * (en[i] * (.5 + .5 * c))[:, None], on + kal * .5 * q) for i in range(len(P))]); X = np.r_[X, X[:1]]; U = None if uv is None else [[uv(*x[:2]) for x in y] for y in X]; alan = (P[:, 0] * np.roll(P[:, 1], -1) - np.roll(P[:, 0], -1) * P[:, 1]).sum(); u.ag(X, U, True, mat, ters=alan < 0)
def cam(u, D, P, mat, hucre, R=3, bom=.0025, on=0.):
    c = P.mean(0); lo, hi = P.min(0), P.max(0); r = np.linspace(1, 0, R + 1)[:-1]; X = [D(c + (P - c) * a, on + bom * (1 - a * a)) for a in r]; f = lambda x: duv(hucre, (x[0] - lo[0]) / (hi[0] - lo[0]), 1 - (x[1] - lo[1]) / (hi[1] - lo[1])); U = [[f(x) for x in y] for y in X]
    alan = (P[:, 0] * np.roll(P[:, 1], -1) - np.roll(P[:, 0], -1) * P[:, 1]).sum(); o = D(c, on + bom); u.ag(X, U, True, mat, (o, f(o)), ters=alan > 0)
def ayna2(P): return P * [-1, 1]
def sap(u, bas, en, boy, mat, ucmat=None, y=.840, h=.0035, kup=3.5, K=8, uv=None, kalin=1.):   # bas: çerçevedeki menteşe noktası (sağ); simetriği de kurulur
    Q = [np.array(bas)] + [yan(a, yy, hh)[0] for a, yy, hh in ((58, y + .0005, h + .004), (74, y, h + .001), (90, y, h), (103, y - .006, h), (112, y - .024, h - .001), (117, y - .044, h - .001))]; g = np.clip(np.linspace(0, 1, 13) / .24, 0, 1); i0 = len(u.p)
    f = lambda t: (en * (1 if t < .62 else 1 + .15 * kalin), boy * (1 - .25 * min(1, t / .6)) if t < .75 else boy * (.75 + .25 * kalin * float(sm(.75, .9, t))))
    u.kat = 'yok'; u.boru(Q, f, mat, 13, K, kup=kup, ust=(0, 1, 0), goz=g, uv=uv); u.ayna(i0)
def gozluk(u): u.kat = 'yok'; u.goz = 0.
def kopru(u, D, a, b, kalk, r, mat, on=0., kup=0, K=8, HN=8): p, q = np.array(a, float), np.array(b, float); m = (p + q) / 2 + [0, kalk]; u.boru([D(p, on), D(p * .6 + m * .4 + [0, kalk * .3], on), D(m * 1., on), D(q * .6 + m * .4 + [0, kalk * .3], on), D(q, on)], r, mat, HN, K, kup=kup)
def yastik(u, D, mat): [u.kure(yz(s * .0145, .8045, .0045), (.0028, .0052, .0022), mat, 8, 6) for s in (1, -1)]
def mentese(u, D, x, y, mat): [u.kure(D((s * x, y), .0035), .0014, mat, 6, 4) for s in (1, -1)]

@urun
def gunes():   # Güneş gözlüğü: kalın siyah asetat çerçeve, üstten koyu geçişli cam, metal perçin
    u = Urun(1); gozluk(u); D = Duzlem(); P = egri([(.0145, .842), (.034, .8485), (.068, .8505), (.0925, .8505), (.0935, .836), (.0850, .806), (.064, .7945), (.036, .796), (.0205, .810)], 34); m = duz('#17181d', .72); en = .0042 + .0030 * sm(.832, .850, P[:, 1]) + .0018 * sm(.08, .093, P[:, 0])
    for Q in (P, ayna2(P)): cerceve(u, D, Q, en, .0062, m); cam(u, D, Q, doku('#39404f', .85, .99), 'camkoyu')
    kopru(u, D, (-.0150, .8385), (.0150, .8385), .0035, (.0030, .0040), m, kup=3); mentese(u, D, .0965, .8475, duz('#dfe3ea', .8, .9)); sap(u, D((.0975, .8470), -.001), .0020, .0056, m, y=.842); return u

@urun
def yuvarlak():   # Yuvarlak gözlük: ince altın tel çerçeve, saydam cam, burun yastıkları
    u = Urun(1); gozluk(u); D = Duzlem(.1600, 3.0); a = np.linspace(0, 2 * np.pi, 34, endpoint=False); P = np.stack([.0545 + .0365 * np.cos(a), .8215 + .0350 * np.sin(a)], 1); m = duz('#c9963f', .78, .75)
    for Q in (P, ayna2(P)): cerceve(u, D, Q, .0030, .0034, m, 6, kup=2); cam(u, D, Q, doku('#eaf6ff', .92, .99), 'camacik')
    kopru(u, D, (-.0165, .8290), (.0165, .8290), .0065, .0015, m, .0005, K=6); yastik(u, D, duz('#f3e2c8', .6)); [u.boru([D((s * .0175, .815)), D((s * .0155, .809), -.002), yz(s * .0145, .8045, .006)], .0008, m, 4, 5) for s in (1, -1)]
    [u.kure(D((s * .0945, .829)), (.0028, .0032, .0026), m, 8, 5) for s in (1, -1)]; sap(u, D((.0955, .829), -.001), .0012, .0016, m, y=.838, h=.0028, kup=0, K=6); return u

@urun
def kare_gozluk():   # Kalın kare gözlük: bağa desenli kalın çerçeve, saydam cam
    u = Urun(1); gozluk(u); D = Duzlem(.1610); P = egri([(.0165, .8440), (.0215, .8480), (.055, .8490), (.0880, .8485), (.0920, .8440), (.0915, .822), (.0885, .8010), (.0840, .7965), (.054, .7950), (.0240, .7970), (.0190, .8020), (.0165, .822)], 36); m = doku('#ffffff', .75); uv = lambda x, y: duv('kemik', (x * 7) % 1, (y * 9) % 1)
    for Q in (P, ayna2(P)): cerceve(u, D, Q, .0070, .0072, m, uv=lambda x, y: duv('kemik', abs(x) * 9.5, (y - .785) * 11)); cam(u, D, Q, doku('#eaf6ff', .92, .99), 'camacik')
    kopru(u, D, (-.0135, .834), (.0135, .834), .0030, (.0034, .0046), duz('#3a1d0e', .75), kup=3); [u.kure(D((s * x, .8470), .0037), .0014, duz('#e8c887', .8, .8), 6, 4) for s in (1, -1) for x in (.0905, .0955)]
    sap(u, D((.0985, .8440), -.001), .0022, .0062, m, y=.841, uv=lambda a, t: duv('kemik', .1 + .8 * abs(a - .5) * 2, t)); return u

@urun
def pilot():   # Pilot gözlüğü (2026-12-23 yeniden; eskisi Kaptan'ın ikiziydi): eski tip uçuş gözlüğü. Pirinç çift çember, bal rengi bombeli cam, dikişli deri yastık, burun mafsalı, başı saran tokalı deri kayış
    u = Urun(1); gozluk(u); D = Duzlem(.1735, 3.3, .08); P = egri([(.0150, .8300), (.0215, .8475), (.0420, .8560), (.0680, .8560), (.0890, .8470), (.0960, .8290), (.0885, .8100), (.0690, .7985), (.0440, .7965), (.0230, .8085)], 24)
    pr = duz('#c98f35', .80, .85); kop = duz('#8a5a1e', .70, .85); der = doku('#c27a48', .34); dik = duz('#f0d9a8', .3)
    for s, Q in ((1, P), (-1, ayna2(P))):
        nn = dis2(Q); alan = (Q[:, 0] * np.roll(Q[:, 1], -1) - np.roll(Q[:, 0], -1) * Q[:, 1]).sum()
        cam(u, D, Q, doku('#ffb03a', .94, .99), 'camkoyu', R=2, bom=.0062, on=.0010); cerceve(u, D, Q, .0066, .0094, pr, 6, kup=2.2, on=.0006); q = Q + nn * .0012; cerceve(u, D, q, .0022, .0030, duz('#ffd98a', .9, .85), 4, kup=2., on=.0056)
        # deri yastık: çemberin arkasından yüze doğru kabarır
        x = Q[:, 0:1] * s; ic = np.clip((.0265 - x) / .012, 0, 1); X = [D(Q + nn * .0040, -.0020)]; UU = []
        for t, e in ((.15, .0100), (.60, .0124), (1., .0092)): q = Q + nn * e * (1 - .52 * ic); y = yz(q[:, 0], q[:, 1], -.0022 if t == 1 else .0035 * (1 - t)); a = D(Q + nn * e * (1 - .52 * ic), -.0030); X.append(a * (1 - t) + y * t)
        X = np.array(X); X = np.concatenate([X, X[:, :1]], 1); UU = [[duv('deri', (i * 6 / 24.) % 1 if i % 24 else 0, .05 + .9 * k / 3) for i in range(25)] for k in range(4)]; u.ag(X, UU, False, der, ters=alan > 0)
    # burun mafsalı: iki halka, ortada tırtıklı vida
    u.boru([D((-.0165, .8330), .0010), D((0, .8350), .0030), D((.0165, .8330), .0010)], (.0020, .0032), pr, 5, 6); u.boru([D((-.0150, .8240), .0005), D((0, .8252), .0020), D((.0150, .8240), .0005)], .0014, kop, 4, 5); u.boru([D((0, .8210), .0024), D((0, .8395), .0036)], .0029, kop, 2, 8)
    for s in (1, -1):
        u.kure(D((s * .1035, .8290), -.0010), (.0052, .0085, .0046), pr, 7, 5); yol = ((58, .8300), (74, .8365), (92, .8440), (125, .8490), (155, .8475), (180, .8465)); q = [D((s * .1050, .8290), -.003)] + [yan(s * a, y, .0024 if a < 90 else .0010)[0] for a, y in yol]; N = [nrm(D.n(np.array([s * .101, .827])))] + [yan(s * a, y)[1] for a, y in yol]
        serit(u, q, N, .0085, .0026, doku('#a8643a', .32), 10, 2, goz=np.clip(np.linspace(0, 1, 10) / .13, 0, 1))
        # toka: şakakta kayışı saran pirinç çerçeve ve dili
        c, n = yan(s * 70, .8352, .0050); n = nrm(np.asarray(n)); t = nrm(np.cross([0, 1., 0], n)); b = np.cross(n, t); u.goz = 1.; K_ = [c + t * a + b * h for a, h in ((-.0060, -.0105), (.0060, -.0105), (.0060, .0105), (-.0060, .0105))]; [u.boru([K_[i], K_[(i + 1) % 4]], .0015, pr, 2, 4) for i in range(4)]; u.boru([c - t * .006, c + t * .0075 + n * .0010], .0011, pr, 2, 4); u.goz = 0.
    return u

def yildizP(cx, cy, R, r, N, aci=0): return egri([(cx + q * math.sin(a), cy + q * math.cos(a)) for i in range(5) for a, q in ((aci + i * 2 * np.pi / 5 - .13, R * .955), (aci + i * 2 * np.pi / 5 + .13, R * .955), (aci + (i + .5) * 2 * np.pi / 5, r))], N)
@urun
def yildiz_gozluk():   # Yıldız gözlük: tombul sarı yıldız çerçeve, bal rengi saydam cam
    u = Urun(1); gozluk(u); D = Duzlem(.1630, 3.0); P = yildizP(.0535, .8205, .0400, .0235, 50); m = duz('#ffc928', .62)
    for Q in (P, ayna2(P)): cerceve(u, D, Q, .0078, .0088, m, 8, kup=2.3); cam(u, D, Q, doku('#ff9a2e', .88, .99), 'camkoyu')
    kopru(u, D, (-.0085, .8300), (.0085, .8300), .0015, .0030, m, K=8); sap(u, D((.0965, .8345), -.001), .0020, .0036, m, y=.841, kup=0); return u

@urun
def kalp_gozluk():   # Kalp gözlük: parlak pembe kalp çerçeve, gül rengi saydam cam
    u = Urun(1); gozluk(u); D = Duzlem(.1620, 3.1); t = np.linspace(0, 2 * np.pi, 60, endpoint=False); x, y = 16 * np.sin(t) ** 3, 13 * np.cos(t) - 5 * np.cos(2 * t) - 2 * np.cos(3 * t) - np.cos(4 * t); P = egri(np.stack([.0545 + x * .00238, .8235 + y * .00225], 1)[::3], 40); m = duz('#ff3f86', .72)
    for Q in (P, ayna2(P)): cerceve(u, D, Q, .0056, .0074, m, 8, kup=2.3); cam(u, D, Q, doku('#ff86b4', .88, .99), 'camkoyu')
    kopru(u, D, (-.0125, .8330), (.0125, .8330), .0020, .0026, m, K=8); sap(u, D((.0965, .8370), -.001), .0019, .0034, m, y=.841, kup=0); return u

@urun
def spor_gozluk():   # Spor gözlüğü: tek parça sarmal cam (turuncu ayna), beyaz üst çerçeve, kauçuk burunluk ve sap uçları
    u = Urun(1); gozluk(u); D = Duzlem(.1650, 4.2, .16); sag = [(0, .8475), (.030, .8515), (.066, .8540), (.0950, .8520), (.1040, .8420), (.1000, .8180), (.0820, .7995), (.054, .7915), (.030, .7945), (.0165, .8080), (.0060, .8190)]; P = egri(sag + [(-x, y) for x, y in sag[::-1][:-1]], 64)
    c = np.array([0, .824]); m = doku('#ff7a24', .92); n = 25; xs = np.linspace(-.103, .103, n); from scipy.interpolate import interp1d
    ust = lambda x: np.interp(np.abs(x), [0, .030, .066, .0950, .1035], [.8475, .8515, .8540, .8515, .8440]); alt = lambda x: np.interp(np.abs(x), [0, .006, .0165, .030, .054, .082, .100, .1035], [.8195, .8185, .8080, .7950, .7920, .7995, .8180, .8380]); from scipy.ndimage import gaussian_filter1d as g1
    X = []; U = []; T = np.linspace(-.107, .107, 33); a1, u1 = g1(alt(np.linspace(-.107, .107, 129)), 3)[::4], g1(ust(np.linspace(-.107, .107, 129)), 3)[::4]
    for v in (0, .2, .5, .8, 1): p = np.stack([T, u1 + (a1 - u1) * v], 1); X.append(D(p, .0022 * math.sin(math.pi * v))); U.append([duv('camkoyu', (x + .107) / .214, .30 + .70 * v) for x in T])
    u.ag(X, U, False, m); u.ag([x - D.n(x[:, :2]) * .0018 for x in X], U, False, duz('#2a1a12', .4), ters=True); bz = duz('#f7f8fb', .6); si = duz('#20242e', .3)
    K = 33; Q = D(np.stack([T, u1 + .0012], 1), .0006); u.boru(Q, lambda t: (.0036, .0030 + .0022 * abs(2 * t - 1) ** 2), bz, K, 8, kup=2.6, ham=True); k = np.abs(T) < .032; Q = D(np.stack([T[k], a1[k] - .0006], 1), -.0006); u.boru(Q, (.0030, .0016), si, K, 6, ham=True)
    [u.kure(D((s * .1045, .8465), .0010), (.0048, .0058, .0052), bz, 10, 7) for s in (1, -1)]; sap(u, D((.1050, .8465), -.002), .0022, .0056, bz, y=.843); i0 = len(u.p); u.kat = 'yok'; u.boru([yan(a, y, h)[0] for a, y, h in ((92, .842, .0036), (103, .837, .0036), (112, .819, .0026), (118, .797, .0026))], (.0030, .0056), si, 7, 8, kup=3, goz=1.); u.ayna(i0); return u

@urun
def monokl():   # Monokl: işlemeli altın halka, saydam cam, kulağın arkasına giden gerçek zincir
    u = Urun(1); gozluk(u); D = Duzlem(.1570, 3.6); a = np.linspace(0, 2 * np.pi, 34, endpoint=False); P = np.stack([-.0535 + .0345 * np.cos(a), .8215 + .0345 * np.sin(a)], 1); m = duz('#dfae48', .82, .8)
    cerceve(u, D, P, .0044, .0060, m, 8, kup=2.2); cerceve(u, D, P, .0016, .0076, duz('#fff0bf', .8, .7), 6, kup=2, on=.0008); cam(u, D, P, doku('#eaf6ff', .92, .99), 'camacik', bom=.004)
    [u.kure(D((-.0535 + .0372 * math.cos(b), .8215 + .0372 * math.sin(b)), .0030), .0016, m, 6, 4) for b in np.arange(12) * np.pi / 6]
    b0 = math.radians(218); o = np.array([-.0535 + .0400 * math.cos(b0), .8215 + .0400 * math.sin(b0)]); u.kure(D(o), .0028, m, 8, 6); u.kat = 'ten'; Q = np.r_[[D(o, -.001)], [yan(az, y, .0034)[0] for az, y in ((-42, .776), (-54, .761), (-68, .762), (-79, .778), (-86, .800), (-92, .826), (-101, .828), (-108, .812))]]; n = 27; t = np.linspace(0, 1, n); C = cr(Q, t); G = nrm(np.gradient(C, axis=0)); L = np.linalg.norm(np.diff(C, axis=0), axis=1).mean() * .74
    for i in range(n):
        dy = nrm(C[i] * [1, 0, 1]); v = nrm(np.cross(G[i], dy)); w = dy if i % 2 else v; f = np.arange(7) * 2 * np.pi / 7; g = min(1, i / 9.); u.capa = C[i]; u.boru([C[i] + G[i] * L * math.cos(b) + w * L * .62 * math.sin(b) for b in np.r_[f, 2 * np.pi]], .00085, m, 8, 4, ham=True, kapak=False, ust=np.cross(G[i], w), goz=g)
    u.capa = None; n0 = len(u.p); u.ayna(0); u.p = u.p[n0:]; return u

@urun
def korsan():   # Korsan bandı: dikişli deri yama göz çukuruna oturur, ince kayışı başın çevresini dolaşır (saç üstünü örter)
    u = Urun(1); u.kat = 'yok'; cx, cy = -.0530, .8235; K = 28; ph = np.arange(K) * 2 * np.pi / K; ex = lambda b: .0400 * math.cos(b) * (1 + .05 * math.cos(2 * b)); ey = lambda b: (.0315 if math.sin(b) > 0 else .0375) * math.sin(b) * (1 - .06 * math.cos(b)); m = doku('#4a4550', .42); X, U = [], []
    for r, h in ((1.0, .0006), (1.03, .0030), (1.0, .0052), (.90, .0070), (.74, .0092), (.50, .0114), (.25, .0124)): X.append(np.array([yz(cx + r * ex(b), cy + r * ey(b), h + .0014 * (1 - min(1, r)))for b in ph])); U.append([duv('deri', .5 + .47 * min(r, 1) * math.cos(b), .5 - .47 * min(r, 1) * math.sin(b)) for b in ph])
    u.ag(X, U, True, m, (yz(cx, cy, .0140), duv('deri', .5, .5)))
    Q = [yan(a, y, .0014)[0] for a, y in ((-12, .8500), (0, .8690), (13, .8850), (28, .8960), (55, .9080), (100, .9120), (150, .8980), (180, .8820), (-150, .8660), (-110, .8500), (-80, .8420), (-57, .8345), (-35, .8290))]; N = [yan(a, y)[1] for a, y in ((-12, .85), (0, .869), (13, .885), (28, .896), (55, .908), (100, .912), (150, .898), (180, .882), (-150, .866), (-110, .85), (-80, .842), (-57, .8345), (-35, .829))]
    serit(u, Q, N, .0046, .0018, doku('#4a4550', .35), 34, 3); [u.kure(yz(x, y, .0040), (.0030, .0030, .0016), duz('#d9b25a', .75, .8), 8, 5) for x, y in ((-.0290, .8455), (-.0865, .8290))]; return u
def serit(u, Q, N, en, kal, mat, HN, tekrar, uv='kayis', goz=None):   # yüzeyde yatan yassı kayış
    t = np.linspace(0, 1, HN); M = cr(Q, t); Nn = nrm(cr(N, t)); Tn = nrm(np.gradient(M, axis=0)); Nn = nrm(Nn - Tn * (Nn * Tn).sum(1)[:, None]); Bn = np.cross(Tn, Nn); X, U = [], []; K = ((-1, 0, 0), (-.92, 1, .04), (0, 1.05, .5), (.92, 1, .96), (1, 0, 1), (0, -.4, .5))
    for i in range(HN): X.append([M[i] + Bn[i] * en * a + Nn[i] * kal * b for a, b, _ in K]); U.append([duv(uv, abs((t[i] * tekrar * 2) % 2 - 1), c) for _, _, c in K])
    u.ag(X, U, True, mat, (M[-1], U[-1][2]), (M[0], U[0][2]), goz=goz)

@urun
def vizor():   # Robot vizör: başı saran koyu cam bant, içinde camgöbeği ışık çizgisi, iki yanda metal yuva
    u = Urun(1); u.kat = 'yok'; u.goz = 1.; A = np.linspace(-80, 80, 37); on = lambda a: .0170 - .0080 * float(sm(30, 80, abs(a))); boy = lambda a: .0290 - .0090 * float(sm(35, 80, abs(a)))
    c = np.array([yan(a, .8250, 0)[0] for a in A]); from scipy.ndimage import gaussian_filter1d as g1; c = g1(c, 1.5, axis=0, mode='nearest'); N = nrm(np.cross(np.gradient(c, axis=0), [0, 1, 0])); N *= np.sign((N * c).sum(1))[:, None]; g = np.clip((np.abs(A) - 40) / 40, 0, 1)
    def satir(v, h): return c + N * np.array([on(a) + h for a in A])[:, None] + np.stack([0 * A, np.array([boy(a) for a in A]) * v, 0 * A], 1)
    prof = [(-.93, -.0050), (-1., -.0020), (-.97, .0008), (-.80, .0030), (-.30, .0052), (.30, .0052), (.80, .0030), (.97, .0008), (1., -.0020), (.93, -.0050)]; X = [satir(v, h) for v, h in prof]; U = [[duv('vizor', (a + 80) / 160, .5 - v / 2) for a in A] for v, h in prof]; T0 = len(u.p)
    X = np.array(X).transpose(1, 0, 2); U = np.array(U).transpose(1, 0, 2); gg = g; u.ag(X, U, False, doku('#ffffff', .9), ters=False, goz=gg); u.ag(np.array([satir(v, -.0052) for v in (.93, 0, -.93)]).transpose(1, 0, 2), None, False, duz('#11151c', .4), goz=gg)
    k = slice(4, 33); s2 = [(-.10, .0050), (-.13, .0066), (0, .0074), (.13, .0066), (.10, .0050)]; u.ag(np.array([satir(v + .10, h)[k] for v, h in s2]).transpose(1, 0, 2), None, False, duz('#35e6ff', .6, 0, .75), goz=gg[k])
    for v in (.96, -.96): u.boru(satir(v, .0002), (.0022, .0020), duz('#c3cbd8', .75, .7), 37, 6, ham=True, goz=gg)
    for s in (1, -1):
        p, n = yan(s * 77, .8250, .0085); u.capa = p; ta = nrm(np.cross([0, 1, 0], n)); f = np.arange(20) * 2 * np.pi / 20
        for mt, L in ((duz('#8d99ab', .72, .7), ((.0165, -.0090), (.0200, -.0070), (.0205, .0020), (.0180, .0050), (.0135, .0056))), (duz('#2b3340', .5), ((.0135, .0056), (.0125, .0038), (.0085, .0038))), (duz('#35e6ff', .6, 0, .6), ((.0085, .0038), (.0070, .0056), (.0030, .0062)))):
            X = [p + n * h + ta * (r * np.sin(f))[:, None] + np.array([0, 1, 0]) * (r * 1.15 * np.cos(f))[:, None] for r, h in L]; u.ag(X, None, True, mt, (p + n * L[-1][1], (0, 0)), ters=False)
        u.capa = None
    return u

@urun
def dalgic():   # Dalgıç maskesi: burnu alan silikon etekli tek cam, geniş kayış, yandan yükselen şnorkel ve ağızlığı
    u = Urun(1); gozluk(u); D = Duzlem(.1790, 3.2, .06); sag = [(0, .8570), (.034, .8595), (.070, .8590), (.0935, .8490), (.0970, .8270), (.0880, .8020), (.062, .7920), (.034, .7965), (.0185, .8060)]; P = egri(sag + [(-x, y) for x, y in sag[::-1][:-1]], 60); m = duz('#ff8a1f', .55); si = duz('#1d2430', .38)
    cerceve(u, D, P, .0062, .0100, m, 8, kup=3); cerceve(u, D, P, .0022, .0126, duz('#ffe9cf', .5), 6, kup=2.2, on=.0006)
    n = 33; T = np.linspace(-.0968, .0968, n); ii = np.argsort(P[:, 0]); ust = P[P[:, 1] >= .8265]; al = P[P[:, 1] < .8265]; uf = lambda x: np.interp(x, *ust[np.argsort(ust[:, 0])].T); af = lambda x: np.interp(x, *al[np.argsort(al[:, 0])].T); X, U = [], []
    for v in (0, .25, .5, .75, 1): X.append(D(np.stack([T, uf(T) + (af(T) - uf(T)) * v], 1), .0010 * math.sin(math.pi * v))); U.append([duv('camacik', (x + .097) / .194, .02 + .96 * v) for x in T])
    u.ag(X, U, False, doku('#9fe9ff', .94, .99))
    nn = dis2(P); K = [P + nn * a for a in (.0050, .0072, .0085)]; et = [D(P + nn * .0040, -.0040)]
    for t, e in ((.35, .0075), (.72, .0100), (1., .0085)): q = P + nn * e; y = yz(q[:, 0], q[:, 1], -.0015 if t == 1 else .002); a = D(P + nn * .0040, -.0040); et.append(a * (1 - t) + y * t)
    alan = (P[:, 0] * np.roll(P[:, 1], -1) - np.roll(P[:, 0], -1) * P[:, 1]).sum(); u.ag(et, None, True, si, ters=alan > 0); ph = np.linspace(0, np.pi, 15); X = []
    for y, w, d in ((.8200, .0150, .0120), (.8080, .0170, .0190), (.7950, .0200, .0245), (.7800, .0230, .0275), (.7680, .0240, .0250), (.7600, .0225, .0170), (.7560, .0190, .0060), (.7555, .0150, -.0020)): X.append(np.stack([w * np.cos(ph), np.full(15, y), z(w * np.cos(ph), np.full(15, y)) - .003 + (d + .003) * np.sin(ph) ** .8], -1))
    u.ag(X, None, False, si, ters=False)
    for s in (1, -1): q = [D((s * .1010, .8270), -.002)] + [yan(s * a, y, .0024)[0] for a, y in ((56, .8300), (72, .8370), (92, .8460), (125, .8500), (155, .8480), (180, .8470))]; N = [nrm(D.n(np.array([s * .101, .827])))] + [yan(s * a, y)[1] for a, y in ((56, .83), (72, .837), (92, .846), (125, .85), (155, .848), (180, .847))]; serit(u, q, N, .0088, .0026, doku('#39465a', .3), 20, 2, goz=np.clip(np.linspace(0, 1, 20) / .13, 0, 1)); u.kure(D((s * .1035, .8270), .0), (.0065, .0110, .0070), m, 10, 8)
    u.goz = 1.; u.kat = 'yok'; sn = duz('#ff8a1f', .5); Q = [(.020, .7350, .1660), (.050, .7170, .1640), (.0980, .7070, .1360), (.1400, .7230, .0880), (.1570, .7700, .0560), (.1600, .8400, .0400), (.1590, .9200, .0290), (.1560, 1.0000, .0180), (.1530, 1.0550, .0080)]
    u.boru(Q, .0082, sn, 30, 10, ust=(.3, .2, 1)); e = np.array(Q[-1]); d = nrm(np.array(Q[-1]) - np.array(Q[-2])); u.boru([e - d * .034, e + d * .004], .0098, duz('#ff4d3d', .5), 3, 12); u.boru([e + d * .0035, e + d * .0044], .0062, duz('#141414', .2), 2, 10); u.boru([np.array(Q[0]) + [-.026, .001, -.004], np.array(Q[0]) + [-.006, 0, .001], Q[0], np.array(Q[1]) * .4 + np.array(Q[0]) * .6], lambda t: (.0135 - .0045 * t, .0062 + .0030 * t), si, 7, 10)
    c5 = cr(Q, np.array([.60, .66])); u.boru([c5[0], c5[1]], .0105, si, 3, 12); return u

@urun
def duduk():   # Hakem düdüğü: ağızda, bilyeli düdük; halkası ve kısa kordonu
    u = Urun(1); u.kat = 'ust'; o = np.array([-.0060 + .0062 * math.sin(math.radians(38)), .7372, .1485 - .0062 * math.cos(math.radians(38))]); u.capa = o; a = math.radians(-38); c, s = math.cos(a), math.sin(a); M = np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]]).T; W = lambda P: np.asarray(P, float) @ M.T + o   # yerel: z ileri, x en
    m = duz('#ffc61a', .72); w = .0088; R = .0150; oz, oy = .0330, -.0040
    # gövde: yandan kesit (z, y) x boyunca; ağızlık düz kutu, arkası bilye odası
    pr = np.array([(-.0030, .0036), (.0100, .0052), (.0205, .0078), (.0260, .0092)] + [(oz + R * math.sin(b), oy + R * math.cos(b)) for b in np.linspace(math.radians(12), math.radians(262), 16)] + [(.0150, -.0052), (.0060, -.0040), (-.0030, -.0034)]); q = pr.mean(0); X = []
    for x, g in ((-w, .90), (-w * 1.0, .97), (-w * .92, 1.), (w * .92, 1.), (w, .97), (w, .90)): p = q + (pr - q) * g; X.append(W(np.stack([np.full(len(pr), x), p[:, 1], p[:, 0]], 1)))
    u.ag(X, None, True, m, (W([[w * 1.0, oy, oz]])[0], (0, 0)), (W([[-w * 1.0, oy, oz]])[0], (0, 0)))
    for sx in (1, -1): u.kure(W([[sx * w * .98, oy, oz]])[0], (.0022, .0105, .0105), duz('#ffd95a', .7), 16, 8, M=M); u.kure(W([[sx * w * 1.20, oy, oz]])[0], (.0012, .0062, .0062), duz('#2a2d36', .5), 14, 6, M=M)
    si = duz('#23262e', .35); u.boru(W([[0, .0083, .0212], [0, .0106, .0290]]), (w * .74, .0010), si, 3, 8, kup=4, ust=W([[0, 1, 0]])[0] - o); u.boru(W([[0, 0, .0010], [0, .0002, .0065]]), lambda t: (w * 1.10, .0058), si, 3, 8, kup=4, ust=(0, 1, 0))
    hc = np.array([0, oy + .0010, oz + R + .0040]); u.boru(W([hc + [0, .0050 * math.sin(b), .0050 * math.cos(b)] for b in np.linspace(0, 2 * np.pi, 13)]), .0011, duz('#d5dae2', .82, .85), 13, 6, ham=True, kapak=False, ust=M[:, 0]); ko = W([hc + [0, -.0050, .0004]])[0]
    kr = duz('#d8283c', .35); u.boru([ko, ko + [-.001, -.012, .001], ko + [.001, -.026, -.002], ko + [0, -.040, -.004]], .0017, kr, 9, 6); u.kure(ko + [0, -.041, -.004], (.0034, .0036, .0034), duz('#f2f2f2', .4), 10, 6); [u.boru([ko + [0, -.043, -.004], ko + [.0022 * math.sin(b), -.050, -.004 + .0022 * math.cos(b)], ko + [.0034 * math.sin(b), -.060, -.004 + .0034 * math.cos(b)]], lambda t: (.0013 * (1 - .4 * t),) * 2, kr, 4, 4) for b in np.arange(6) * np.pi / 3]; u.capa = None; return u

@urun
def kirmizi_burun():   # Kırmızı burun: pürüzsüz, parlak
    u = Urun(1); u.kat = 'ten'; u.capa = yz(0, .775, 0, True); u.kure((0, .7735, .1610), .0185, duz('#e3202b', .72), 26, 18); u.capa = None; return u
@urun
def vampir_dis():   # Vampir dişleri: üst dudağın altından çıkan kıvrık iki köpek dişi
    u = Urun(1); u.kat = 'ust'
    for x in (-.0215, .0105): y = float(np.interp(x, [-.045, -.029, -.013, .002, .018, .034], [.7468, .7402, .7372, .7370, .7370, .7379])); s = 1 if x > -.005 else -1; u.boru([yz(x, y + .0012, .0012), yz(x + s * .0006, y - .0035, .0026), yz(x + s * .0002, y - .0085, .0026), yz(x - s * .0012, y - .0135, .0018)], lambda t: ((.0040 * (1 - t ** 1.7) + .0004), (.0026 * (1 - t ** 1.7) + .0003)), duz('#fffdf4', .72), 9, 10)
    return u
@urun
def sakiz():   # Sakız balonu: dudaktan şişen pürüzsüz, parlak balon; dibinde büzgüsü
    u = Urun(1); u.kat = 'ust'; o = yz(-.0050, .7340, 0); u.capa = o; K = 30; ph = np.arange(K) * 2 * np.pi / K; X = []; m = duz('#ff7fb4', .82)
    for r, h, b in ((.0060, -.0010, .10), (.0068, .0022, .16), (.0060, .0045, .12), (.0105, .0075, .06), (.0170, .0120, .03)): q = r * (1 + b * np.cos(10 * ph)); X.append(o + np.stack([q * np.sin(ph), q * np.cos(ph) * .92, np.full(K, h)], -1))
    R = .0270; c = .0075 + math.sqrt(R * R - .0170 ** 2) + .0045
    for a in np.linspace(math.pi - math.asin(.0170 / R) - .12, .10, 13): X.append(o + np.stack([R * math.sin(a) * np.sin(ph), R * math.sin(a) * np.cos(ph), np.full(K, c + R * math.cos(a))], -1))
    u.ag(X, None, True, m, (o + [0, 0, c + R], (0, 0)), ters=True); u.capa = None; return u

# ---- yüze oturan ince parçalar: önden (x, y) düzleminde çizilir, yüzeye h kadar üstten giydirilir ----
def yama(u, c, en, boy, aci, mat, hucre, h, nu=14, nv=5, burun=False, uc=0., bicim=None, kenar=0., ayna=False):
    a = math.radians(aci); X, U = [], []; vv = np.linspace(-1, 1, nv); uu = np.linspace(-1, 1, nu)
    for v in vv:
        e = en / 2 - uc + uc * math.sqrt(max(0, 1 - v * v)) if uc else en / 2; x = uu * e; y = v * boy / 2 * (np.ones(nu) if bicim is None else np.array([bicim(q) for q in uu])); px, py = c[0] + x * math.cos(a) - y * math.sin(a), c[1] + x * math.sin(a) + y * math.cos(a)
        X.append(yz(px, py, h, burun)); U.append([duv(hucre, .5 + (-1 if ayna else 1) * q * e / en, .5 - v / 2) for q in uu])
    X = np.array(X); u.ag(X, U, False, mat, ters=False)
    if kenar:   # kalınlık: çevresi tene iner
        cev = np.r_[X[0], X[1:, -1], X[-1, ::-1][1:], X[::-1, 0][1:-1]]; W = np.array(U).reshape(nv, nu, 2); cu = np.r_[W[0], W[1:, -1], W[-1, ::-1][1:], W[::-1, 0][1:-1]]; o = cev.mean(0); n = nor(cev[:, 0], cev[:, 1], burun); u.ag([cev, cev + nrm(cev - o) * kenar * .35 - n * kenar * .5, cev + nrm(cev - o) * kenar * .4 - n * kenar], [cu] * 3, True, mat, ters=True)

@urun
def boya():   # Yüz boyası: yanakta iki fırça darbesi (takım rengi ve beyaz), tenin üstünde
    u = Urun(1)
    for s in (1, -1):
        yama(u, (s * .0680, .7865), .050, .0125, s * -9, forma(.18), 'firca1', .0013, 16, 5, ayna=s < 0); yama(u, (s * .0655, .7720), .046, .0120, s * -9, doku('#ffffff', .18, .99), 'firca2', .0013, 16, 5, ayna=s < 0)
    return u

@urun
def pirilti():   # Peri pırıltısı: elmacık kemiğinde sim tozu ve tene yapışık küçük kesme taşlar
    u = Urun(2); pal = ['#7fe9ff', '#ff8fcb', '#ffe27a', '#ffffff', '#c2a4ff']
    for s in (1, -1):
        yama(u, (s * .0700, .7800), .058, .046, 0, doku('#ffffff', .55, .99), 'sim', .0013, 12, 9, ayna=s < 0)
        for i, (x, y, r) in enumerate(((.0500, .7885, .0026), (.0600, .7855, .0034), (.0705, .7862, .0042), (.0805, .7905, .0034), (.0885, .7975, .0026), (.0655, .7755, .0024), (.0765, .7780, .0026))):
            c = yz(s * x, y, .0004); n = nor(s * x, y); t = nrm(np.cross([0, 1, 0], n)); b = np.cross(n, t); f = np.arange(8) * np.pi / 4; u.capa = c; Rg = lambda q, h: [c + (t * math.cos(a) + b * math.sin(a)) * q + n * h for a in f]; A, B, C = Rg(r, .0003), Rg(r * .92, r * .30), Rg(r * .50, r * .62)
            V, T = [], []
            for P0, P1 in ((A, B), (B, C)):   # düz yüzlü kesim: her yüz kendi köşeleriyle
                for k in range(8): q = [P0[k], P0[(k + 1) % 8], P1[(k + 1) % 8], P1[k]]; V += q; o = len(V) - 4; T += [(o, o + 1, o + 2), (o, o + 2, o + 3)]
            o = len(V); V += C; T += [(o, o + k, o + k + 1) for k in range(1, 7)]; V = np.array(V); T = np.array(T); N = np.zeros_like(V); fn = nrm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]))
            if (fn * (V[T].mean(1) - (c - n * r))).sum() < 0: T = T[:, ::-1]; fn = -fn
            N[T.reshape(-1)] = np.repeat(fn, 3, axis=0); u.koy(V, None, T, duz(pal[(i + (s > 0)) % 5], .88, .15), N); u.capa = None
    return u

@urun
def nefes_bandi():   # Nefes bandı: burun kemerini saran, iki yaylı sporcu bandı
    u = Urun(1); yama(u, (0, .7985), .056, .0130, 0, doku('#f2f5fa', .3), 'nefes', .0024, 25, 7, True, uc=.0045, bicim=lambda q: .80 + .34 * float(sm(.35, .9, abs(q))), kenar=.0022); return u

@urun
def yara_bandi():   # Yara bandı: yanakta çapraz iki bant, yuvarlak uçlu, delikli, ortası pedli
    u = Urun(1); yama(u, (.0690, .7760), .054, .0185, -38, doku('#ffffff', .22), 'yara', .0022, 17, 7, uc=.0092, kenar=.0016); yama(u, (.0690, .7760), .054, .0185, 38, doku('#ffffff', .22), 'yara', .0042, 17, 7, uc=.0092, kenar=.0016); return u

@urun
def kalin_kas():   # Gür kaşlar (2026-12-23 yeniden): çalı gibi kabarık, dağınık kaş; kıllar uçta yukarı kalkar, iki üç tel başına buyruk. Yüzün kendi kaşını örter, kaş mimiklerini izler
    u = Urun(8); u.kat = 'kas'; r = u.r; m = sac('#3a2415'); X = [.0075, .0182, .0303, .0423, .0544, .0664, .0755, .0830, .0905]; ALT = [.8442, .8452, .8502, .8552, .8580, .8592, .8572, .8540, .8515]; UST = [.8590, .8685, .8762, .8812, .8848, .8852, .8805, .8690, .8590]; al, us = lambda x: np.interp(x, X, ALT), lambda x: np.interp(x, X, UST)
    for s in (1, -1):
        gx = np.linspace(.0085, .0905, 15); rows = []; UU = []
        for v, h in ((-1.10, .001), (-1.14, .0070), (-.55, .0104), (.1, .0114), (.65, .0104), (1.14, .0070), (1.10, .001)): c, b = (al(gx) + us(gx)) / 2, (us(gx) - al(gx)) / 2 + .0010; rows.append(yz(s * gx, c + b * v, h * (.45 + .55 * sm(0, .14, (gx - .0085) / .0820) * sm(0, .16, (.0905 - gx) / .0820)) if abs(v) < 1.12 else h)); UU.append([uvyer('koyu1', .5 + .4 * v / 1.2, q) for q in np.linspace(0, 1, 15)])
        u.ag(rows, UU, False, m, ters=s < 0)
        for kat, n, h in ((0, 12, .0100), (1, 12, .0116), (2, 9, .0128)):
            for i in range(n):
                f = (i + .5 * (kat % 2)) / n; x = .0100 + .0690 * f; a, b = float(al(x)), float(us(x)); v = (.12, .40, .66)[kat] + r.uniform(-.08, .08); y = a + (b - a) * v; L = .0280 - .012 * f + r.uniform(-.003, .004); th = math.radians(66 - 58 * float(sm(0, .8, f)) - 22 * float(sm(.62, 1, f)) + (0, 6, 12)[kat]) + r.uniform(-.24, .24)
                x1 = min(.0945 - .0025 * (i % 3), x + L * math.cos(th)); y1 = min(y + L * math.sin(th), float(us(x1)) + (.0030, .0055, .0085)[kat]); y1 = max(y1, float(al(x1)) - .0005); e = 1 + r.uniform(-.12, .20)
                kil(u, [(s * x, y - .001), (s * (x * .55 + x1 * .45), (y + y1) / 2 + .0016), (s * x1, y1)], [h * .80, h * 1.05, h * (1.0 + .12 * (kat == 2))], yaprak(.0058 * e, .40, .42, 1.8, .06), yaprak(.0026, .35, .45, 2, .20), m, 6, 5)
        for x, y, x1, y1, h in ((.018, .864, .0220, .8880, .0150), (.047, .875, .0570, .8960, .0155), (.070, .876, .0850, .8890, .0150)): kil(u, [(s * x, y), (s * (x * .6 + x1 * .4), (y + y1) / 2 + .002), (s * x1, y1)], [.010, h * .9, h], yaprak(.0036, .45, .4, 1.8, .05), yaprak(.0018, .35, .45, 2, .2), m, 6, 5)   # başına buyruk teller
    return u
if __name__ == '__main__':
    for ad in sys.argv[1:] or HEP: print(ad, *yaz(ad, HEP[ad]()))
