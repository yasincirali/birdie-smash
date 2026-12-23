# Beş pelerin ve Ruh omuzluğu
from kalip import *
from tuval import *
import os
from PIL import Image
def kumas_doku(t, ad, f, U, V, guc=.30):
    """kıvrım gölgesi: ızgaranın f değeri dokuya işlenir"""
    from scipy.ndimage import map_coordinates
    u, v = t.ag(ad); K, R = f.shape[1], f.shape[0]; vv = V[:, 0]; y = np.interp(v, vv, np.arange(R)); x = (np.clip(u, 0, 1)) * (K - 1); q = map_coordinates(f, [y, x], order=1, mode='nearest'); s = sm(.1, .6, v); t.carp(ad, 1 + guc * q * (.35 + .65 * s))
def serit(t, u, v, d):   # yan ve etek kenarına uzaklık (piksel oranı düzeltilmiş)
    return np.minimum(np.minimum(u, 1 - u) * d, 1 - v)
def gezgin():
    t = Tuval(tohum=1); t.bolge('ana', 0, 0, 512, 352).bolge('ic', 0, 352, 256, 448).bolge('deri', 256, 352, 512, 448).bolge('toka', 0, 448, 64, 512).bolge('ip', 64, 448, 160, 512).bolge('kap', 160, 448, 512, 512)
    s = Urun('gezgin_pelerin', t); X, U, V, f = pelerin(etek=lambda u: .03 * np.sin(7 * u + 1) - .02 * u * u)
    u, v = t.ag('ana'); t.boya('ana', gecis([(0, '#2f7d4d'), (.45, '#27704a'), (1, '#1c5a41')], v)); n = t.gur('ana', 14, 10, 5); t.carp('ana', .88 + .24 * n); t.kumas('ana', 120, .035, .3); kumas_doku(t, 'ana', f, U, V)
    d = serit(t, u, v, 1.45); t.boya('ana', '#c9a25a', sm(.062, .056, d) * sm(.040, .046, d), None); t.boya('ana', '#174634', sm(.040, .034, d)); t.dikis('ana', d - .080, np.where(1 - v < np.minimum(u, 1 - u) * 1.45, u * 1.45, v), '#e8d6a4', .005, 42)
    # yama
    for px, py, w, h, c, a in ((.68, .72, .055, .075, '#3f8f5c', .12), (.27, .55, .045, .055, '#8a6a3c', -.2)):
        x, y = (u - px) * 1.45, v - py; xx, yy = x * np.cos(a) + y * np.sin(a), y * np.cos(a) - x * np.sin(a); q = np.maximum(abs(xx) - w * 1.3, abs(yy) - h); t.boya('ana', c, sm(.004, -.002, q)); t.yuk('ana', sm(.004, -.002, q) * 1.5); t.dikis('ana', q + .014, (np.arctan2(yy, xx) / 6.283) % 1, '#f0e0b0', .004, 22)
    t.boya('ic', '#6d5a3a'); t.kumas('ic', 60, .08, .5); t.boya('deri', '#7a4a26'); t.carp('deri', .8 + .4 * t.gur('deri', 20, 8, 5)); uu, vv = t.ag('deri'); t.dikis('deri', vv - .14, uu, '#e6c88e', .02, 26); t.dikis('deri', vv - .86, uu, '#e6c88e', .02, 26); t.carp('deri', 1 - .35 * sm(.12, 0, np.minimum(vv, 1 - vv)))
    x, y = t.ag('toka'); x, y = (x - .5) * 2, (y - .5) * 2; r = np.hypot(x, y); t.boya('toka', gecis([(0, '#e9c46a'), (.75, '#c8923a'), (1, '#8a5a1e')], r)); yp = np.maximum(np.hypot(x - .42, y) - .72, np.hypot(x + .42, y) - .72); t.boya('toka', '#2f7d4d', sm(.03, -.02, yp), sm(.03, -.02, yp) * -3); t.boya('toka', '#e9c46a', sm(.05, .03, abs(x)) * sm(.02, -.05, yp)); t.boya('ip', '#d8b46a')
    t.boya('kap', gecis([(0, '#1f5f43'), (.16, '#1f5f43'), (.24, '#3a8f58'), (.6, '#2f7d4d'), (1, '#1a4a38')], t.ag('kap')[1])); t.carp('kap', .88 + .24 * t.gur('kap', 24, 5, 5)); t.kumas('kap', 120, .07, .5); a, b = t.ag('kap'); t.boya('kap', '#c9a25a', sm(.10, .07, 1 - b) * sm(.02, .04, 1 - b))
    s.yuzey(X, t.uv('ana', (U + 1) / 2, V), kumas_agirlik(X, U, V), .014, t.uv('ic', (U + 1) / 2, V)); s.dugum = dugumler(X, U[0], V[:, 0])
    # kukuleta: sırta yatmış kapşon (halka kesitli torba)
    az = np.linspace(-150, 150, 25); L = []
    for a in az:
        q = np.radians(a); w = np.cos(q / 2) ** 1.0; g = abs(a) / 150; o = 180 - a; tb = yuz(np.array([180. - a]), np.array([38 + 6 * g ** 2]), 0)[0]; d_ = np.array([np.sin(np.radians(180 - a)), 0, np.cos(np.radians(180 - a))]); ark = .5 + .5 * np.cos(q)
        L.append([tb + [0, .02, 0], tb + d_ * (.03 + .04 * ark) + [0, .045 + .01 * ark, 0], tb + d_ * (.07 + .10 * ark) + [0, .02 - .025 * ark, 0], tb + d_ * (.07 + .115 * ark) + [0, -.05 - .12 * ark, 0], tb + d_ * (.045 + .085 * ark) + [0, -.09 - .22 * ark ** 1.5, 0], tb + d_ * .02 + [0, -.09 - .26 * ark ** 1.5, 0]])
    Q = np.array(L).transpose(1, 0, 2); Q = np.stack([cr(Q[:, k], np.linspace(0, 1, 10)) for k in range(Q.shape[1])], 1); Q[2:] = dis(Q[2:], .035); a, b = np.meshgrid(np.linspace(0, 1, 25), np.linspace(0, 1, 10)); s.yuzey(Q, t.uv('kap', a, b), kol=.4, ters=isdis(Q))
    kemer(s, 'deri'); s.disk(*toka_yer(0), .085, .03, 'toka'); return s
def toka_yer(az, po=None, h=.05):
    po = 47 if po is None else po; p = yuz(np.array([float(az)]), np.array([float(po)]), h)[0]; a = yuz(np.array([az - 8., az + 8, az, az]), np.array([po, po, po - 8., po + 8]), h); n = np.cross(a[1] - a[0], a[3] - a[2]); n = nr(n); n = n if n @ (p - C0) > 0 else -n; return p, n
def kemer(s, yer, en=.055, kal=.022, po=47, az=52):
    """iki pelerin ucunu göğsün üstünde birleştiren kayış"""
    a = np.linspace(-az, az, 15); X = np.stack([yuz(a, po - 7 * (abs(a) / az) ** 2 + q * np.degrees(en) * .9, h) for q, h in ((-.5, .004), (-.5, kal), (.5, kal), (.5, .004))]); u, v = np.meshgrid(np.linspace(0, 1, 15), [0, .06, .94, 1]); s.yuzey(X, s.t.uv(yer, u, v), kol=.3, ters=isdis(X))

def gauss(a, s):
    from scipy.ndimage import gaussian_filter as g
    return np.stack([g(a[..., i], s) for i in range(3)], -1) if a.ndim == 3 else g(a, s)
def ortak(t, s, X, U, V, sat=4, ic='ic', kal=.014):
    s.yuzey(X, t.uv('ana', (U + 1) / 2, V), kumas_agirlik(X, U, V, sat), kal, t.uv(ic, (U + 1) / 2, V)); s.dugum = dugumler(X, U[0], V[:, 0], sat)
def kurk_serit(s, k, v0, boy, dik, yer, r, n=24, u0=1., kabar=.0, taper=.25):
    """kesintisiz kürk katmanı: üstü kumaşa gömülü, altı düzensiz tutam uçlu şerit"""
    K = 3 * n + 1; u = np.linspace(-u0, u0, K); i = np.arange(K); cl = np.where(i % 3 == 0, 0., 1.); cl = np.where(i % 3 == 1, 1., np.where(i % 3 == 2, .62, 0.)); rl = np.repeat(.55 + .75 * r.random(n + 1), 3)[:K]; L = boy * (.50 + .50 * cl * rl) * (1 - taper * abs(u / u0) ** 4); kay = np.repeat((r.random(n + 1) - .5), 3)[:K] * .020 + np.where(i % 3 == 2, -.008, 0); dal = .030 * np.sin(u * 5.5 + 40 * v0) + .018 * np.sin(u * 11 + 90 * v0); P, N, A, Y, W = k(u, np.full(K, v0) + dal * sm(.1, .35, v0)); du = 2 * u0 / (K - 1)
    X = np.stack([P - N * .015, P + A * (L * .30)[:, None] + N * dik * .85, P + A * (L * .68)[:, None] + N * dik + Y * (kay * .5)[:, None], P + A * L[:, None] + N * (dik * .45) + Y * kay[:, None]]); a, b = np.meshgrid(np.linspace(0, 1, K), [0, .30, .68, 1.]); T = izgara(4, K); V = X.reshape(-1, 3); NN = nr(np.stack([N * .8 - A * .5, N * 1. - A * .25, N + A * .15, N * .8 + A * .55]) + .25 * np.where(i % 3 == 1, 0, np.where(i % 3 == 2, .5, -.5))[None, :, None] * Y).reshape(-1, 3)
    n_ = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]).sum(0); s.ek(V, s.t.uv(yer, (a * 1. + r.random() * 0), b), T, np.tile(W, (4, 1)), ters=float((np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]) * NN[T[:, 0]]).sum()) < 0, N=NN)
def on_yaka(s, yer, en, kal, r, dis_, n=22, uzun=74, zik=.35, vs=(0, 1), ic=0.):
    """omuzdan göğse inen ön kenar: önden bakınca da pelerin okunur. dis_ kenar dişinin boyu"""
    for sg in (-1, 1):
        A = cr(np.array([(128, 38), (98, 28), (62, 31), (41, 43), (33, 57), (28, uzun)], float), np.linspace(0, 1, n)); P = yuz(A[:, 0] * sg, A[:, 1], .02); T = nr(np.gradient(P, axis=0)); D = nr(P - C0); Y = nr(np.cross(T, D)); Y = Y * np.sign((Y * [sg, 0, 0]).sum(1).mean()); x = np.linspace(0, 1, n); g = en * (1 - .55 * sm(.72, 1, x)) * (.7 + .3 * sm(0, .2, x)); z = np.where(np.arange(n) % 2, 1 + zik * r.random(n), 1 - zik * .6); X = np.stack([dis(P + Y * (q * g * (z if abs(q) >= 1 else 1))[:, None], np.full(n, h)) for q, h in ((-1 + ic, .012), (-.62, kal), (0, kal * 1.15), (.62, kal), (1 + dis_, .014))]); a, b = np.meshgrid(x, vs[0] + (vs[1] - vs[0]) * np.abs(np.linspace(-1, 1, 5))); s.yuzey(X, s.t.uv(yer, a, b), kol=.35, ters=isdis(X))
def kurk_rulo(s, B, dis, W, R, siralar, r, VN=9, fi=(-.62, 1.12), incel=0.):
    """kürk şerit: B (n,3) çizgisi boyunca yumru yumru halka, kenarından aynı renkte tutamlar taşar. dis dışa yön, W ağırlık, R (n) yarıçap; siralar (sıra, adet, boy, en, dışa, aşağı)"""
    yum = lambda A: np.stack([np.convolve(np.pad(A[:, j], 3, 'edge'), np.hanning(9)[1:-1] / np.hanning(9).sum(), 'valid') for j in range(3)], 1); dis = nr(yum(nr(dis))); B = np.concatenate([B[:1], yum(B)[1:-1], B[-1:]])
    HN = len(B); h = np.linspace(0, 1, HN); L = np.linalg.norm(np.diff(B, axis=0), axis=1).sum(); kz = nr(np.gradient(B, axis=0)); ust = nr(np.cross(dis, kz)); ust *= np.sign(ust[:, 1].mean()); fa = r.random(9) * 6.28; Y = np.zeros((VN, HN, 3)); q = np.linspace(*fi, VN) * np.pi; x = h * L * 9
    for j in range(VN):
        yk = R * (1 + .13 * np.sin(x + q[j] * 2.1 + fa[0]) * np.cos(q[j] * 3 + x * .55 + fa[1]) + .09 * np.sin(x * 2.2 - q[j] * 4 + fa[2]) + .05 * np.sin(x * 3.1 + q[j] * 7 + fa[3])); Y[j] = B + dis * (np.cos(q[j]) * yk)[:, None] + ust * (np.sin(-q[j]) * yk)[:, None]
    a, b = np.meshgrid(h, np.linspace(0, 1, VN)); V = Y.reshape(-1, 3); T = izgara(VN, HN); M = np.tile(B, (VN, 1)); fc = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); s.ek(V, s.t.uv('alt', a, b), T, np.tile(W, (VN, 1)), ters=(fc * (V[T].mean(1) - M[T].mean(1))).sum() < 0)
    for yj, m, boy, en, dk, ay in siralar:
        for i in range(m):
            g = np.clip((i + .5 + .4 * (r.random() - .5)) / m, .012, .988) * (HN - 1); i0 = int(min(g, HN - 2)); g -= i0; p = Y[yj, i0] * (1 - g) + Y[yj, i0 + 1] * g; n = nr(p - B[i0] * (1 - g) - B[i0 + 1] * g); w = kz[i0]; a = nr(n * dk - ust[i0] * ay + w * (r.random() - .5) * .8); l = boy * (.75 + .5 * r.random()); z = 1 - incel * sm(.45, 1., abs(2 * i0 / (HN - 1) - 1)); l *= z; e = en * z * (.8 + .4 * r.random()); t = np.linspace(0, 1, 4)[:, None]; Q = p - n * e * .55 + a * l * t + n * l * .16 * np.sin(np.pi * t)
            V, U, T = tutam_ag(Q, np.tile(w, (4, 1)), e * np.array([1, .95, .60, .06]), e * np.array([.5, .5, .32, .03])); fc = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); s.ek(V, s.t.uv('kurk', (r.integers(6) + U[:, 0]) / 6., U[:, 1]), T, np.tile(W[i0], (16, 1)), ters=(fc * (V[T].mean(1) - Q.mean(0))).sum() < 0, N=nr(nr(V - Q.repeat(4, 0)) * .30 + n + [0, .55, 0]))
def pati(x, y):   # ayı patisi: dört parmak, bir yastık (işaretli uzaklık)
    d = np.maximum(np.hypot(x * .86, (y - .20) * 1.12) - .42, -(np.hypot(x, y + .60) - .52)) ; d = np.minimum(d, np.hypot(abs(x) * 1. - .20, (y - .36)) - .24)
    for c, e, q in ((-.56, -.12, .17), (-.21, -.45, .19), (.21, -.45, .19), (.56, -.12, .17)): d = np.minimum(d, np.hypot((x - c) * 1.12, (y - e) * .88) - q)
    return d
def kurk_pelerin():
    """Kürk yakalı pelerin (2026-12-23 yeniden): koyu süet gövde, sırtında ayı patisi, omuzlarda ve etekte kabarık açık kürk"""
    t = Tuval(tohum=2); t.bolge('ana', 0, 0, 512, 320).bolge('alt', 0, 320, 256, 512).bolge('kurk', 256, 320, 416, 512).bolge('ic', 416, 320, 512, 384).bolge('deri', 416, 384, 512, 424).bolge('dis', 416, 424, 464, 512).bolge('toka', 464, 464, 512, 512)
    s = Urun('ayi_pelerin', t); X, U, V, f = pelerin(boy=-.85, en=.575, kat=4.5, derin=.032, etek=lambda u: -.02 * u * u); r = np.random.default_rng(4)
    u, v = t.ag('ana'); t.boya('ana', gecis([(0, '#5d3a2a'), (.5, '#6b4330'), (1, '#4a2c22')], v)); n = t.gur('ana', 9, 7, 5, 3); t.carp('ana', .82 + .36 * n); t.yuk('ana', t.gur('ana', 90, 60, 3, 9) * 2.4); kumas_doku(t, 'ana', f, U, V, .26)
    for q in (.27, .73): t.carp('ana', 1 - .22 * sm(.012, .0, abs(u - q))); t.dikis('ana', (u - q + .016) * 1.6, v, '#d9b27a', .0042, 34); t.dikis('ana', (u - q - .016) * 1.6, v, '#d9b27a', .0042, 34)
    x, y = (u - .5) / .150, (v - .60) / .205; d = pati(x, y); t.boya('ana', '#f0dfbf', sm(.030, -.010, d), sm(.05, -.05, d) * 3.); t.carp('ana', 1 - .30 * sm(.09, .03, d) * sm(.0, .03, d)); t.dikis('ana', d * .15 + .010, np.arctan2(y, x) / 6.283 % 1, '#8a5a34', .0036, 60)
    # kürk: altı hücre, hücre başına bir tutam; dipte koyu, uçta krem, ince teller
    kurk(t, 'alt', '#b29067', '#d8bf98', '#f8edd6', 2600, .16, 5, 1.7, .5); a, b = t.ag('alt'); g = t.gur('alt', 22, 9, 4, 6); t.carp('alt', .74 + .50 * sm(.30, .62, g)); t.carp('alt', .80 + .22 * sm(1., .55, b)); t.H[t.dil('alt')] *= .8
    kurk(t, 'kurk', '#b29067', '#d8bf98', '#f8edd6', 900, .60, 6, 1.5, .10); a, b = t.ag('kurk'); t.carp('kurk', .97 + .13 * b); t.H[t.dil('kurk')] *= .6
    t.boya('ic', '#a03a2c'); t.carp('ic', .85 + .3 * t.gur('ic', 10, 6, 5)); t.kumas('ic', 40, .06, .4); t.boya('deri', '#5a3319'); t.carp('deri', .8 + .4 * t.gur('deri', 24, 5, 5)); a, b = t.ag('deri'); t.dikis('deri', b - .16, a, '#d9b27a', .025, 24); t.dikis('deri', b - .84, a, '#d9b27a', .025, 24)
    a, b = t.ag('dis'); t.boya('dis', gecis([(0, '#b89a6a'), (.4, '#efe3c4'), (1, '#fff8e6')], b)); altin(t, 'toka'); ortak(t, s, X, U, V); k = Kumas_yer(X, U, V)
    # yaka: ense → omuz → göğüs, iki ucu tokada buluşur; etek aynı kürk şeridin incesi
    u = np.linspace(-1, 1, 23); B, N, _, _, W = k(u, np.full(23, .05)); d = nr((B - [0, 0, C0[2] + .06]) * [1, 0, 1]); B = B + d * .050 + [0, -.030, 0]; q = [toka_yer(z, p_, h_) for z, p_, h_ in ((46, 41, .046), (33, 43.5, .046), (21, 45.5, .044), (10.5, 47, .040))]; Q = np.array([x[0] for x in q]); D_ = np.array([x[1] for x in q]); mx = np.array([-1, 1, 1]); Wq = deri_agirlik(np.concatenate([Q, Q * mx]), .3); Wq = np.pad(Wq, ((0, 0), (0, W.shape[1] - Wq.shape[1])))
    B = np.concatenate([(Q * mx)[::-1], B, Q]); d = np.concatenate([(D_ * mx)[::-1], d, D_]); W = np.concatenate([Wq[4:][::-1], W, Wq[:4]]); L_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(B, axis=0), axis=1))]; g = np.linspace(0, L_[-1], 46); ip = lambda A: np.stack([np.interp(g, L_, A[:, j]) for j in range(A.shape[1])], 1); W = ip(W); h_ = abs(g / L_[-1] * 2 - 1)
    kurk_rulo(s, ip(B), nr(ip(d)), W / W.sum(1)[:, None], .108 - .058 * sm(.30, .98, h_), [(-2, 34, .100, .036, .35, 1.), (-4, 20, .090, .038, .60, .7), (2, 16, .065, .034, .9, -.35)], r, 8, incel=.55)
    u = np.linspace(-1.0, 1.0, 33); B, N, _, _, W = k(u, np.full(33, .968)); kurk_rulo(s, B + N * .012, N, W, .056 + 0 * u, [(-2, 24, .072, .032, .40, 1.)], r, 6, (-.9, .9))
    kemer(s, 'deri'); s.disk(*toka_yer(0, None, .055), .078, .034, 'toka')
    for a, sg in ((-9, -1), (9, 1)): p, n = toka_yer(a, 52, .035); L = .10; s.boru([p, p + [sg * .008, -L * .5, .012], p + [sg * .020, -L, -.002]], lambda q: .020 * (1 - q) ** .7 + .002, 'dis', 7, 5, w='spine_03')
    return s

def mucevher(t, yer, koyu, orta, acik):
    x, y = t.ag(yer); x, y = x * 2 - 1, y * 2 - 1; q = np.hypot(x, y); a = np.arctan2(y, x); f = np.floor(a / (np.pi / 4)) % 2; t.boya(yer, gecis([(0, '#ffe08a'), (.8, '#d99a28'), (1, '#8a5a14')], q)); t.boya(yer, gecis([(0, acik), (.5, orta), (1, koyu)], np.clip((x + y) * .5 + .5, 0, 1)), sm(.70, .66, q)); t.boya(yer, acik, .30 * sm(.70, .66, q) * f * sm(.25, .3, q)); t.boya(yer, '#ffffff', .8 * sm(.16, .10, np.hypot(x + .28, y + .30))); t.yuk(yer, -4 * sm(.05, 0, abs(q - .7)))
def sovalye():
    t = Tuval(tohum=3); t.bolge('ana', 0, 0, 512, 352).bolge('ic', 0, 352, 256, 448).bolge('altin', 256, 352, 512, 400).bolge('yaka', 256, 400, 512, 448).bolge('arma', 0, 448, 64, 512).bolge('plaka', 64, 448, 192, 512).bolge('zincir', 192, 448, 256, 512)
    s = Urun('sovalye_pelerin', t); X, U, V, f = pelerin(boy=-.97, en=.62, kat=5, derin=.044, etek=lambda u: -.02 * np.cos(np.pi * u))
    u, v = t.ag('ana'); t.boya('ana', gecis([(0, '#d8262e'), (.4, '#c41f2a'), (1, '#8e1424')], v)); t.carp('ana', .93 + .14 * t.gur('ana', 12, 9, 4)); t.kumas('ana', 150, .025, .2); kumas_doku(t, 'ana', f, U, V, .34)
    d = serit(t, u, v, 1.45); al = gecis([(0, '#b77a1c'), (.5, '#f2c14e'), (1, '#b77a1c')], np.clip((d - .012) / .062, 0, 1)); b = sm(.076, .071, d) * sm(.010, .015, d); t.boya('ana', al, b, b * 2.5); q = np.where(1 - v < np.minimum(u, 1 - u) * 1.45, u * 1.45, v) * 22; bk = abs((q % 1) - .5) * .045 * 2 + abs(d - .043); t.boya('ana', '#8e1424', sm(.018, .014, bk) * b); t.boya('ana', '#ffe9a8', sm(.004, .001, abs(d - .070)) + sm(.004, .001, abs(d - .017)))
    # arma: kalkan, içinde çapraz raketler ve tüy top
    x, y = (u - .5) * 1.45, v - .60; kl = np.maximum(abs(x) - .150, np.maximum(-y - .150, np.hypot(np.maximum(abs(x) - 0, 0) * 1.05 + .0, np.maximum(y, 0) * .80) - .160)); kl = np.where(y < 0, np.maximum(abs(x) - .150 - .012 * np.cos(y * 18), -y - .150), np.sqrt((abs(x) + .10) ** 2 + (y * .92) ** 2) - .25); g = lambda D, e=.004: sm(e, -e, D); t.boya('ana', '#7a5210', g(kl - .020)); t.boya('ana', '#f2c14e', g(kl - .014), g(kl - .014) * 2.5); t.boya('ana', gecis([(0, '#f7ecd2'), (1, '#e3cfa2')], (y + .15) / .34), g(kl)); t.boya('ana', '#c41f2a', g(kl + .004) * (x * y < 0))
    for sg in (-1, 1):
        cx, cy, sx, sy = sg * .062, -.055, -sg * .080, .105; nx, ny = cx - sx, cy - sy; L = np.hypot(nx, ny); nx, ny = nx / L, ny / L; a_ = (x - cx) * nx + (y - cy) * ny; b_ = (x - cx) * ny - (y - cy) * nx; el = np.hypot(a_ / .052, b_ / .038); t.boya('ana', '#fffaf0', sm(1.02, .96, el)); iz = np.minimum(abs(((a_ / .013) % 1) - .5), abs(((b_ / .013) % 1) - .5)); t.boya('ana', '#b9a37a', sm(1, .95, el) * sm(.14, .06, iz) * .8); t.boya('ana', '#2b1d3a', g(abs(el - 1) * .044 - .0085, .003)); t.boya('ana', '#2b1d3a', g(dogru(x, y, (cx - nx * .052, cy - ny * .052), (sx, sy)) - .0065, .003)); t.boya('ana', '#f2c14e', g(dogru(x, y, (sx, sy), (sx + nx * .045, sy + ny * .045)) - .010, .003))
    t.boya('ic', '#3a1420'); t.carp('ic', .9 + .2 * t.gur('ic', 12, 6, 4)); altin(t, 'altin'); t.boya('yaka', gecis([(0, '#f2c14e'), (.16, '#d99a28'), (.20, '#a81a26'), (1, '#c41f2a')], t.ag('yaka')[1])); altin(t, 'zincir', '#9a6a18', '#f0c050', '#fff0b0'); mucevher(t, 'arma', '#6a0f1c', '#d8262e', '#ff8a7a')
    x, y = t.ag('plaka'); altin(t, 'plaka', '#a87422', '#e8b63e', '#ffeaa6', .06); t.boya('plaka', '#7a4c10', .85 * sm(.05, .02, abs(y - .72))); t.yuk('plaka', -4 * sm(.05, .02, abs(y - .72))); per = np.hypot(((x * 12) % 1 - .5) / 12 * 5.5, y - .88); t.boya('plaka', '#fff0b8', sm(.07, .04, per)); t.yuk('plaka', 4 * sm(.07, .02, per))
    ortak(t, s, X, U, V); yakalik(s, X, U, V, lambda a: [(-.012, -.03), (-.005, .04), (.035, .085 - .03 * a), (.060, .080 - .03 * a), (.060, .02), (.045, -.06)], 'yaka', .985, 29)
    for sg in (-1, 1):   # omuz plakaları: iki katlı altın kubbe, köprücükle döner
        for i, (az, po, r, h) in enumerate(((93, 41, .150, .030), (97, 33, .115, .055))):
            p, n = toka_yer(sg * az, po, h); n = nr(n * [1, .8, 1]); x_ = nr(np.cross([0, 0, 1.], n)); y_ = np.cross(n, x_); a, b = np.meshgrid(np.linspace(0, 2 * np.pi, 21), np.linspace(0, 1, 7)); qq = np.sin(b * 1.45); D = p + (x_ * (np.cos(a) * qq)[..., None] * r * 1.0 + y_ * (np.sin(a) * qq)[..., None] * r * 1.35 + n * ((np.cos(b * 1.45) * .55 - .2) * r)[..., None]); D[-1] -= n * .02; s.yuzey(D, t.uv('plaka', a / 6.2832, b), 'clavicle_r' if sg > 0 else 'clavicle_l', ters=isdis2(D, p - n))
    a = np.linspace(-30, 30, 15)   # göğüs zinciri
    for i in range(13): q = -31 + 62 * i / 12; p, n = toka_yer(q, 46 + 7 * (1 - (q / 31) ** 2), .022); s.kure(p, (.022, .015, .013) if i % 2 else (.015, .020, .013), 'zincir', 8, 5, w='spine_03')
    for sg in (-1, 1): s.disk(*toka_yer(sg * 36, 45), .068, .028, 'arma', w='clavicle_r' if sg > 0 else 'clavicle_l')
    return s
def yildizli():
    t = Tuval(tohum=5); t.bolge('ana', 0, 0, 512, 352).bolge('ic', 0, 352, 256, 448).bolge('altin', 256, 352, 512, 400).bolge('yaka', 256, 400, 512, 448).bolge('toka', 0, 448, 64, 512)
    s = Urun('yildiz_pelerin', t); X, U, V, f = pelerin(K=41, boy=-.93, en=.63, kat=5, derin=.044, etek=lambda u: -.055 * abs(np.cos(np.pi * 2.5 * u)) ** .8 + .02)
    u, v = t.ag('ana'); g_ = t.gur('ana', 4, 3, 4, 2); t.boya('ana', gecis([(0, '#1b1d5e'), (.35, '#2c2c8a'), (.62, '#4b2f9e'), (.82, '#7a3bb0'), (1, '#b04ab0')], np.clip(v + (g_ - .5) * .22, 0, 1))); nb = t.gur('ana', 5, 4, 5, 8); t.boya('ana', '#6a5ad8', .55 * sm(.52, .75, nb) * sm(1, .5, v)); t.kumas('ana', 160, .02, .15); kumas_doku(t, 'ana', f, U, V, .30); r = np.random.default_rng(8)
    x, y = u * 1.45, v
    for _ in range(170): a, b, q = r.random() * 1.45, r.random(), r.random(); t.boya('ana', '#fff6d8', (.45 + .5 * q) * sm(.0045 + .003 * q, .001, np.hypot(x - a, y - b)))
    TK = [(.30, .50), (.45, .41), (.60, .52), (.77, .44), (.93, .56), (1.10, .47), (1.17, .66)]
    for a, b in zip(TK, TK[1:]): t.boya('ana', '#c9c4ff', .55 * sm(.0045, .002, dogru(x, y, a, b)))
    for (a, b), q in zip(TK, (.040, .028, .046, .030, .042, .034, .030)): D = yildiz(x - a, -(y - b), q, .42); t.boya('ana', '#8a5a14', sm(.010, .004, D)); t.boya('ana', gecis([(0, '#fff3b8'), (1, '#f2b838')], np.clip((y - b) / q * .5 + .5, 0, 1)), sm(.003, -.002, D), sm(.003, -.002, D) * 3)
    ay = np.maximum(np.hypot(x - .725, y - .74) - .085, -(np.hypot(x - .765, y - .72) - .072)); t.boya('ana', '#8a5a14', sm(.010, .004, ay)); t.boya('ana', gecis([(0, '#fff3b8'), (1, '#f2b838')], np.clip((y - .66) / .17, 0, 1)), sm(.003, -.002, ay), sm(.003, -.002, ay) * 3)
    d = serit(t, u, v, 1.45); b = sm(.036, .032, d); t.boya('ana', gecis([(0, '#a86f18'), (.5, '#ffd766'), (1, '#c88a24')], np.clip(d / .034, 0, 1)), b, b * 2)
    t.boya('ic', gecis([(0, '#5b2a86'), (1, '#c2509e')], t.ag('ic')[1])); a, b = t.ag('ic'); [t.boya('ic', '#ffe9a8', .7 * sm(.02, .008, np.hypot((a - r.random()) * 2.6, b - r.random()))) for _ in range(26)]; altin(t, 'altin'); a, b = t.ag('yaka'); t.boya('yaka', gecis([(0, '#ffd766'), (.13, '#c88a24'), (.17, '#23246e'), (1, '#33319a')], b)); [t.boya('yaka', '#ffe08a', sm(.012, .0, yildiz((a - (i + .5) / 9) * 5.4, -(b - .55), .17, .42))) for i in range(9)]; mucevher(t, 'toka', '#2a1a7a', '#7a5af0', '#d8ccff')
    ortak(t, s, X, U, V); yakalik(s, X, U, V, lambda a: [(-.012, -.03), (.0, .035), (.045, .085 + .05 * sm(.35, .8, a)), (.075, .080 + .05 * sm(.35, .8, a)), (.065, .02), (.045, -.05)], 'yaka', .97, 29, us=(0, 1))
    yl = lambda q: (lambda D: D)(1 / (1 + 1.05 * (abs(((q * 5 / 6.28318 + .5) % 1) - .5) * 2)))
    p, n = toka_yer(0, 48, .05); s.disk(p, n, .115, .034, 'altin', K=20, sekil=yl); s.disk(p + n * .032, n, .038, .02, 'toka', K=12)
    for sg in (-1, 1): p, n = toka_yer(sg * 62, 37, .045); s.disk(p, n, .105, .034, 'altin', K=20, sekil=yl, w='clavicle_r' if sg > 0 else 'clavicle_l')
    kemer(s, 'altin', .035, .018, 48, 40); return s
def golge():
    t = Tuval(tohum=6); t.bolge('ana', 0, 0, 512, 352).bolge('ic', 0, 352, 256, 448).bolge('metal', 256, 352, 512, 400).bolge('yaka', 256, 400, 512, 448).bolge('toka', 0, 448, 64, 512)
    s = Urun('golge_pelerin', t); K = 49; uc = lambda u: -.11 * (1 - abs(((u * 4.5 + .5) % 1) - .5) * 2) ** 1.0 * (1 - .25 * np.cos(9 * u)) + .035; X, U, V, f = pelerin(K=K, boy=-.92, en=.64, kat=4.5, derin=.050, etek=uc)
    u, v = t.ag('ana'); n = t.gur('ana', 5, 4, 5, 3); t.boya('ana', gecis([(0, '#2c2140'), (.35, '#231a2e'), (.65, '#3a2358'), (.85, '#5d2f86'), (1, '#8a45b8')], np.clip(v + (n - .5) * .35, 0, 1))); du = t.gur('ana', 9, 5, 5, 12); t.boya('ana', '#8f5bd0', .42 * sm(.55, .78, du) * sm(.35, .95, v)); t.boya('ana', '#120c1c', .55 * sm(.52, .30, du) * sm(.9, .3, v)); t.kumas('ana', 150, .03, .2); kumas_doku(t, 'ana', f, U, V, .34); iz = t.gur('ana', 60, 3, 3, 21); t.yuk('ana', (iz - .5) * 3 * sm(.5, 1, v)); t.carp('ana', 1 + (iz - .5) * .35 * sm(.55, 1, v))
    for sg in (-1, 1):   # sırtta belirsiz bir çift göz
        x, y = (u - .5) * 1.45 - sg * .125, v - .56; a_ = x * np.cos(sg * .38) + y * np.sin(sg * .38); b_ = y * np.cos(sg * .38) - x * np.sin(sg * .38); D = np.maximum(np.hypot(a_, b_ + .075) - .115, np.hypot(a_, b_ - .085) - .115); t.boya('ana', '#120c1c', .8 * sm(.035, -.01, D)); t.boya('ana', gecis([(0, '#e8c8ff'), (1, '#a45be0')], np.clip((b_ + .04) / .08, 0, 1)), sm(.004, -.004, D)); t.boya('ana', '#1a1028', sm(.004, -.004, np.hypot(a_ * 2.6, b_) - .034) * sm(.004, -.004, D))
    t.boya('ic', gecis([(0, '#5a1f4e'), (1, '#8a2f6a')], t.ag('ic')[1])); t.carp('ic', .85 + .3 * t.gur('ic', 10, 6, 4)); a, b = t.ag('metal'); t.boya('metal', gecis([(0, '#8d86a8'), (.4, '#5a5276'), (1, '#2c2640')], b)); a, b = t.ag('yaka'); t.boya('yaka', gecis([(0, '#8a45b8'), (.12, '#4a2a70'), (.3, '#2c2140'), (1, '#231a2e')], b)); t.boya('yaka', '#5d2f86', .5 * sm(.04, .01, abs(((a * 14) % 1) - .5) * .5) * sm(.1, .4, b)); mucevher(t, 'toka', '#3a0f5a', '#a045e0', '#f0c8ff')
    ortak(t, s, X, U, V, kal=.010); yakalik(s, X, U, V, lambda a: (lambda h: [(-.012, -.03), (.005, .03), (.05, .06 + h), (.085, .055 + h), (.075, .01), (.05, -.06)])(.13 * max(0, 1 - abs(a - .62) / .30) ** 1.3), 'yaka', .97, 37)
    on_yaka(s, 'yaka', .085, .034, np.random.default_rng(6), .10, 19, 80, .55, (.95, .0)); p, n = toka_yer(0, 48, .06); s.disk(p, n, .062, .032, 'toka', K=14)
    for a in np.radians([35, 90, 145, 215, 270, 325]): x_ = nr(np.cross([0, 1., 0], n)); y_ = np.cross(n, x_); d_ = x_ * np.cos(a) + y_ * np.sin(a); s.boru([p + d_ * .095, p + d_ * .078 + n * .022, p + d_ * .044 + n * .030], lambda q: .013 * (1 - q * .75), 'metal', 6, 4, w='spine_03')
    kemer(s, 'metal', .03, .016, 48, 42); return s

def ruh(ham=False):
    """Ruh omuzluğu (2026-12-23, Blender): kumaşı benzetimle dökülen gece moru pelerin, dikişli kabartma hayalet, omuzlarda yumuşak iki hayalet.
    Biçim ve pişmiş normal/gölge: tool/karakter/blender/ruh.npz, ruh_*.png (ruh.py üretir). ham: yalnız düşük ağ (pişirme girdisi)"""
    BL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'blender'); z = np.load(os.path.join(BL, 'ruh.npz')); X, U, V = (z[k].astype(float) for k in ('X', 'U', 'V'))
    t = Tuval(tohum=7); t.bolge('ana', 0, 0, 512, 312).bolge('ust', 0, 312, 512, 384).bolge('ruh', 0, 384, 128, 512).bolge('toka', 128, 384, 192, 448).bolge('bant', 192, 384, 512, 448).bolge('yaka', 128, 448, 512, 480).bolge('ic', 128, 480, 512, 512); s = Urun('ruh_pelerin', t)
    u, v = t.ag('ana'); n = t.gur('ana', 6, 5, 5, 3); w = np.clip(v + (n - .5) * .20, 0, 1); t.boya('ana', gecis([(0, '#2a1857'), (.38, '#4a2ca8'), (.60, '#6a48d8'), (.75, '#4f97ee'), (.87, '#52ecdc'), (1, '#d4fff6')], w)); gh, goz, isik, ag, dil, yan_ = hayalet_iz(u, v)
    t.boya('ana', '#6fe8da', .45 * sm(.050, .0, gh)); t.boya('ana', gecis([(0, '#ffffff'), (.6, '#effffb'), (1, '#a6f4e6')], np.clip((v - .28) / .42, 0, 1)), sm(.004, -.004, gh)); t.boya('ana', '#1d1440', sm(.004, -.004, goz)); t.boya('ana', '#ffffff', sm(.003, -.003, isik)); t.boya('ana', '#ff9ec4', .8 * yan_); t.boya('ana', '#1d1440', sm(.004, -.004, ag)); t.boya('ana', '#ff7f9f', sm(.004, -.004, dil))
    t.boya('ana', '#7de9db', dikis_iz(gh - .013, u, v)); e = etek_iz(u, v); t.boya('ana', '#e6fffa', sm(.022, .014, e)); t.boya('ana', '#1f8f8a', .85 * dikis_iz(e - .034, u, v, 70)); y = np.minimum(u, 1 - u) * 1.6; t.boya('ana', '#7de9db', .8 * dikis_iz(y - .030, u, v, 70))
    u, v = t.ag('ust'); n = t.gur('ust', 8, 4, 5, 9); t.boya('ust', gecis([(0, '#1f1245'), (.55, '#33206f'), (.78, '#3f63c4'), (1, '#4fd6cc')], np.clip(v + (n - .5) * .16, 0, 1))); t.boya('ust', '#d8fff6', sm(.93, .97, v)); t.boya('ust', '#7de9db', .9 * sm(.030, .016, abs(v - .84)) * (np.sin(u * 2 * np.pi * 62) > -.35))
    t.boya('ic', gecis([(0, '#3a2486'), (.55, '#4a2f9e'), (.80, '#3a7fb4'), (1, '#4fd6c6')], t.ag('ic')[1])); a, b = t.ag('yaka'); t.boya('yaka', gecis([(0, '#7ff5e4'), (.16, '#2f9f96'), (.24, '#33206f'), (1, '#1f1245')], b)); a, b = t.ag('bant'); t.boya('bant', '#33206f'); [t.boya('bant', '#7de9db', sm(.04, .02, abs(b - q)) * (np.sin(a * 2 * np.pi * 20) > -.35)) for q in (.17, .83)]
    k0 = Kumas_yer(X, U, V, 2); K = X.shape[1]; V2 = np.linspace(0, 1, 9)[:, None] * np.ones((1, K)); U2 = np.tile(U[:1], (9, 1)); vm = .262 - .050 * abs(np.cos(np.pi * 3.5 * U2)) ** 1.4; vg = V2 * vm; X2, N2, _, _, _ = k0(U2.ravel(), vg.ravel()); X2 = (X2 + N2 * (.012 + .026 * sm(0, .12, vg.ravel()))[:, None]).reshape(9, K, 3)
    W = kumas_agirlik(X, U, V, 2); s.yuzey(X, t.uv('ana', (U + 1) / 2, V), W, .012, t.uv('ic', (U + 1) / 2, V)); s.dugum = dugumler(X, U[0], V[:, 0], 2); s.ad = ['ana', 'ana_ic'] + ['kenar'] * 4
    W2 = kumas_agirlik(X2, U2, vg, 2); s.yuzey(X2, t.uv('ust', (U2 + 1) / 2, V2), W2, .012, t.uv('ic', (U2 + 1) / 2, V2)); s.ad += ['ust', 'ust_ic'] + ['kenar'] * 4; s.ust = (X2, U2, V2, vg)
    yakalik(s, X2, U2, V2, lambda a: [(-.012, -.03), (.0, .035), (.045, .085), (.075, .075), (.075, .0), (.05, -.06)], 'yaka', .98, 27); s.ad += ['yaka'] * (len(s.p) - len(s.ad)); kemer(s, 'bant', .045, .02, 47, 46); s.ad += ['bant'] * (len(s.p) - len(s.ad))
    p, n = toka_yer(0, 47, .045); s.disk(p, n, .076, .034, 'toka', K=16); s.ad.append('toka'); s.toka = (p, n)
    for sg in (1, -1):
        Q = z['GV' if sg > 0 else 'GV2'].astype(float); s.ek(Q, t.uv('ruh', z['GU'][:, 0], z['GU'][:, 1]), z['GT'], 'clavicle_r' if sg > 0 else 'clavicle_l'); s.ad.append('ruh' if sg > 0 else 'ruh_l')
    if ham: return s
    R = lambda a: np.asarray(Image.open(os.path.join(BL, 'ruh_%s.png' % a)).convert('RGB'), float) / 255.; d = t.dil('ruh'); t.C[d] = R('renk')[d]; d = t.dil('toka'); t.C[d] = R('renk')[d]; ao = R('ao')[..., 0]; g = 1 - .80 * (1 - np.clip(ao, 0, 1)); d = t.dil('ic'); g[d] = np.maximum(g[d], .62); d = t.dil('ana'); g[d] += (1 - g[d]) * np.maximum(.75 * sm(.55, .85, t.ag('ana')[1]), .35 * sm(.02, -.02, gh)); t.C *= np.stack([g ** 1.1, g ** 1.05, g ** .92], -1); t.N = R('n') * 2 - 1
    return s
def hayalet_iz(u, v):   # sırttaki hayalet: gövde, göz, göz ışığı, ağız, dil (işaretli uzaklık) ve yanak
    x, y = (u - .5) * 1.50, v - .50; a_ = abs(x); gv = np.where(y < 0, np.hypot(x, y) - .170, np.maximum(a_ - .170 - .030 * sm(0, .2, y), y - .175 - .030 * np.cos(x * 50))); kl = np.hypot((a_ - .200) / 1.25, y - .040 + .35 * (a_ - .185)) - .040; gh = np.minimum(gv, kl)
    goz = np.hypot((a_ - .064) * 1.25, y + .028) - .041; isik = np.hypot(a_ * np.sign(x) - np.sign(x) * .064 + .011, y + .044) - .013; ag = np.maximum(np.hypot(x * .95, y - .033) - .043, -(y - .037)); dil = np.maximum(np.hypot(x * 1.2, y - .076) - .024, ag + .004); return gh, goz, isik, ag, dil, sm(.028, .010, np.hypot(a_ - .115, (y - .028) * 1.3))
def etek_iz(u, v): return (1 - v) * .62   # eteğe uzaklık
def dikis_iz(d, u, v, n=46): a = np.arctan2(v - .5, (u - .5) * 1.5) * n / (2 * np.pi) * 1.4 if n == 46 else (u + v * .62) * n; return sm(.0052, .0030, abs(d)) * sm(.0, .15, .32 - abs(a % 1 - .5))
