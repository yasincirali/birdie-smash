# Kol eşyaları (Aksesuar.Kol çerçevesi: köken sol ön kolun yüzeyi, +z koldan dışarı, +y bileğe, birim ön kol × 1,7)
from kalip import *
from tuval import *
from pelerin import gauss
from esya import donel, deri_boya, kutu
Z = np.array([0, 0, 1.]); G = 'spine_03'
def halka(s, yer, R, r, K=40, k=12, us=1, vs=1., c=(0, 0, 0), ek=None, ez=1.):
    """torus: eksen z; ek(a, b) boru yarıçapı katsayısı; b=0 dış kenar, çeyrek tur öne"""
    a, b = np.meshgrid(np.linspace(0, 2 * np.pi, K + 1), np.linspace(0, 2 * np.pi, k + 1)); q = r * (ek(a, b) if ek else 1.); X = np.stack([np.sin(a) * (R + q * np.cos(b)), np.cos(a) * (R + q * np.cos(b)), q * np.sin(b) * ez], -1) + np.array(c); V = X.reshape(-1, 3); T = izgara(k + 1, K + 1); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); mer = np.stack([np.sin(a) * R, np.cos(a) * R, 0 * a], -1).reshape(-1, 3) + np.array(c); T = T if (m * (V[T].mean(1) - mer[T].mean(1))).sum() > 0 else T[:, ::-1]; return s.ek(V, s.t.uv(yer, a / (2 * np.pi) * us, b / (2 * np.pi) * vs), T, G)
def cevir(s): [p.update(V=p['V'] * [-1, -1, 1]) for p in s.p]   # yukarısı dirseğe baksın: kol sarkıkken düz durur
def kayislar(s, yer, yr=((-.13, .150), (.13, .122))):
    for p in s.p: p['V'] = p['V'] * .90 + [0, -.065, .035]   # dirseğe yakın, koldan biraz açıkta: geri adım ve backhand'de gövdeye daha az değer (olc.py)
    for yy, r in yr:   # ön kolu saran kayış; bileğe doğru incelir
        z = -r + .004; a, b = np.meshgrid(np.linspace(0, 2 * np.pi, 23), np.arange(4)); pr = np.array([(-.030, -.006), (-.030, .012), (.030, .012), (.030, -.006)]); q = pr[b, 1]; X = np.stack([np.sin(a) * (r + q), yy + pr[b, 0], z + np.cos(a) * (r + q)], -1); V = X.reshape(-1, 3); T = izgara(4, 23); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T = T if (m * (V[T].mean(1) - [0, yy, z])).sum() > 0 else T[:, ::-1]; s.ek(V, s.t.uv(yer, a / (2 * np.pi), np.array([0, .1, .9, 1])[b]), T, G)
def dur():
    t = Tuval(tohum=41); t.bolge('on', 0, 0, 384, 384).bolge('ark', 384, 0, 512, 128).bolge('kenar', 384, 128, 512, 192).bolge('kayis', 0, 384, 512, 440).bolge('civata', 384, 192, 512, 320); s = Urun('dur', t); u, v = t.ag('on'); x, y = (u - .5) * 2, (.5 - v) * 2
    a = np.arctan2(x, y); se = lambda r: np.max([x * np.cos(q) + y * np.sin(q) for q in np.arange(8) * np.pi / 4], 0) - r; t.boya('on', '#f4f6f8'); t.boya('on', gecis([(0, '#e23a34'), (1, '#b81f22')], v), sm(.006, -.006, se(.80))); t.yuk('on', -3 * sm(.012, -.012, se(.80))); t.boya('on', '#f4f6f8', sm(.006, -.006, abs(se(.735)) - .012))
    # açık el: avuç, dört parmak, başparmak
    D = np.maximum(np.maximum(abs(x) - .20, abs(y + .22) - .20), np.hypot(np.maximum(abs(x) - .10, 0), np.maximum(-(y + .22) - .08, 0)) - .14); P = [((-.165, -.06), (-.185, .33)), ((-.055, -.04), (-.060, .46)), ((.055, -.04), (.060, .43)), ((.165, -.06), (.180, .27)), ((-.15, -.30), (-.40, -.02))]
    for p, q in P: D = np.minimum(D, dogru(x, y, p, q) - .053)
    t.boya('on', '#ffffff', sm(.006, -.006, D)); t.yuk('on', 5 * sm(.012, -.012, D)); n = t.gur('on', 8, 8, 5); t.carp('on', .94 + .10 * n); cz = np.minimum.reduce([dogru(x, y, p, q) for p, q in (((.45, .52), (.60, .40)), ((.50, .55), (.58, .49)), ((-.62, -.35), (-.50, -.46)), ((.30, -.62), (.44, -.55)))]); t.boya('on', '#d9b8b0', .6 * sm(.009, .003, cz))
    t.boya('ark', '#9aa3ad'); t.carp('ark', .9 + .2 * t.gur('ark', 10, 10, 4)); t.boya('kenar', '#c4ccd4'); deri_boya(t, 'kayis', '#33363c', '#c8ccd2'); u2, v2 = t.ag('civata'); t.boya('civata', gecis([(0, '#f0f3f6'), (1, '#8a939c')], np.hypot(u2 - .5, v2 - .5) * 2))
    k = np.arange(8) * np.pi / 4 + np.pi / 8; R = .54; H = [(0, .030, 'on'), (.5, .030, 'on'), (.97, .030, 'on'), (1., .020, 'kenar'), (1., -.006, 'kenar'), (.97, -.014, 'ark'), (0, -.014, 'ark')]
    kose = np.stack([np.sin(k), np.cos(k)], -1) * R; yan = np.concatenate([np.stack([kose[i] * (1 - f) + kose[(i + 1) % 8] * f for f in (0, .06, .94)]) * (1 - np.array([.012, 0, 0])[:, None]) for i in range(8)]); K = len(yan)
    for (q0, z0, y0), (q1, z1, y1) in zip(H, H[1:]):
        yy = 'on' if y0 == 'on' and y1 == 'on' else 'ark' if y0 == 'ark' and y1 == 'ark' else 'kenar'; c = np.r_[np.arange(K), 0]; A, C = yan[c] * q0, yan[c] * q1; V = np.concatenate([np.c_[A, np.full(K + 1, z0)], np.c_[C, np.full(K + 1, z1)]]); T = izgara(2, K + 1); al = np.linalg.norm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]), axis=1); T = T[al > 1e-9]; m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T = T if (m * (V[T].mean(1) - [0, 0, .008])).sum() > 0 else T[:, ::-1]
        U = t.uv(yy, .5 + V[:, 0] / R * .5, .5 - V[:, 1] / R * .5) if yy != 'kenar' else t.uv(yy, np.tile(np.linspace(0, 1, K + 1), 2), np.r_[np.zeros(K + 1), np.ones(K + 1)]); s.ek(V, U, T, G)
    for yy in (-.44, .44): s.kure((0, yy, .032), (.030, .030, .016), 'civata', 8, 5, G)
    cevir(s); kayislar(s, 'kayis'); return s
def celenk():
    t = Tuval(tohum=42); t.bolge('cam', 0, 0, 512, 256).bolge('igne', 0, 256, 256, 384).bolge('kir', 256, 256, 384, 384).bolge('top', 384, 256, 512, 320).bolge('altin', 384, 320, 512, 384).bolge('kayis', 0, 384, 512, 432).bolge('koz', 0, 432, 128, 512); s = Urun('celenk', t); from pelerin import kurk
    kurk(t, 'cam', '#0f3a22', '#1f6b3a', '#4fa95a', 2600, .16, 7, 1.7, 1.1); u, v = t.ag('igne'); t.boya('igne', gecis([(0, '#17502c'), (.6, '#2f8a48'), (1, '#8fd07a')], v)); t.carp('igne', 1 - .35 * sm(.10, .02, abs(u - .5))); t.carp('igne', .85 + .3 * (np.sin((u * 5 + v * 9) * 6.283) * .5 + .5))
    u, v = t.ag('kir'); t.boya('kir', gecis([(0, '#e8443e'), (.6, '#c1202a'), (1, '#8c1420')], v)); t.carp('kir', .92 + .12 * np.sin(v * 60)); t.boya('kir', '#ffd98a', sm(.04, .025, abs(abs(u - .5) - .40))); u, v = t.ag('top'); t.boya('top', gecis([(0, '#ffffff'), (.25, '#f2f2f2'), (1, '#b8b8b8')], v)); altin(t, 'altin'); deri_boya(t, 'kayis', '#5a3a22'); u, v = t.ag('koz'); t.boya('koz', '#6b4426'); h = abs(((u * 7 + .5 * np.floor(v * 7)) % 1) - .5) + ((v * 7) % 1); t.carp('koz', .6 + .6 * sm(1.2, .2, h)); t.yuk('koz', 5 * sm(1.2, .2, h))
    r = np.random.default_rng(4); halka(s, 'cam', .44, .125, 44, 11, 1, 1., (0, 0, .075), lambda a, b: 1 + .07 * np.sin(9 * a + 2 * np.sin(b)) + .05 * np.sin(17 * a - b))
    for i in range(96):
        a = 2 * np.pi * (i + .6 * r.random()) / 96; b = [-.3, .5, 1.3, 2.1, 2.9][i % 5] + .35 * r.random(); n = np.array([np.sin(a) * np.cos(b), np.cos(a) * np.cos(b), np.sin(b)]); p = np.array([np.sin(a) * .44, np.cos(a) * .44, .075]) + n * .105; tg = np.array([np.cos(a), -np.sin(a), 0]); d = nr(n * .75 + tg * (.9 if i % 2 else .55)); L = .10 + .05 * r.random(); Q = np.stack([p, p + d * L * .5 + n * .012, p + d * L]); V, U, T = tutam_ag(Q, np.tile(np.cross(d, n), (3, 1)), [.012, .020, .002], [.010, .012, .001]); s.ek(V, t.uv('igne', U[:, 0], U[:, 1]), T if not hac(V, T) else T[:, ::-1], G)
    R_ = ['#e8303a', '#ffc93a', '#3f7fe0', '#e8303a', '#ffc93a', '#ffffff', '#3f7fe0']
    for i, a in enumerate(np.radians([18, 62, 108, 148, 214, 262, 318])): p = np.array([np.sin(a) * .45, np.cos(a) * .45, .195]); s.kure(p, .058, 'kir' if R_[i] == '#e8303a' else 'altin' if R_[i] == '#ffc93a' else 'top', 14, 9, G); s.boru([p + [0, 0, .05], p + [0, 0, .072]], .014, 'altin', 6, 2, G)
    b = np.array([0, -.47, .215])
    for sg in (-1, 1):
        s.boru([b, b + [sg * .12, .10, .05], b + [sg * .23, .06, .03], b + [sg * .20, -.05, .01], b], lambda q: .050 + .026 * np.sin(np.pi * q), 'kir', 8, 15, G, yassi=.35); s.boru([b, b + [sg * .07, -.12, .02], b + [sg * .13, -.27, -.01]], lambda q: .040 + .022 * q, 'kir', 7, 6, G, yassi=.25); s.kure(b + [sg * .33, .02, -.03], (.05, .075, .05), 'koz', 10, 8, G)
    s.kure(b + [0, 0, .025], (.050, .045, .045), 'kir', 12, 8, G); cevir(s); kayislar(s, 'kayis'); return s
def dev_yuzuk():
    t = Tuval(tohum=43); t.bolge('altin', 0, 0, 512, 192).bolge('tas', 0, 192, 256, 448).bolge('yaka', 256, 192, 512, 256).bolge('kucuk', 256, 256, 384, 384); s = Urun('dev_yuzuk', t); u, v = t.ag('altin'); t.boya('altin', gecis([(0, '#c98a1e'), (.22, '#ffd860'), (.32, '#fff3b0'), (.5, '#f2b93a'), (.78, '#b87416'), (1, '#c98a1e')], v)); y = np.sin(u * 2 * np.pi * 14 + 1.5 * np.sin(v * 12)); m = sm(.10, .03, abs(abs(v - .27) - .10)); t.carp('altin', 1 - .22 * m); t.yuk('altin', -3 * m); q = sm(.0, .5, y) * sm(.075, .05, abs(v - .27)); t.carp('altin', 1 - .14 * q); t.yuk('altin', -2.2 * q); t.carp('altin', .95 + .1 * t.gur('altin', 40, 10, 4)); altin(t, 'yaka')
    u, v = t.ag('tas'); x, yy = u * 2 - 1, v * 2 - 1; d = np.hypot(x, yy); an = np.arctan2(x, yy); f = np.floor(an / (np.pi / 8)); r = np.random.default_rng(3); to = r.random(32)[(f.astype(int) + 8 * (d > .5)) % 32]; t.boya('tas', kar(hx('#e01a4a'), hx('#ff6f8f'), to)); t.boya('tas', '#ff9db0', sm(.52, .48, d) * .55); t.boya('tas', '#7a0a2a', .5 * sm(.8, 1., d)); t.boya('tas', '#ffe3ea', .8 * sm(.10, .04, abs(np.hypot(x + .22, yy + .22) - .16)) * sm(.1, .3, -x - yy)); t.boya('kucuk', gecis([(0, '#ffffff'), (.5, '#bfe6ff'), (1, '#6fb4e6')], t.ag('kucuk')[1]))
    # halka kolu sarar (eksen y), taş koldan dışarı bakar
    zc = -.165; R = .225; a, b = np.meshgrid(np.linspace(0, 2 * np.pi, 41), np.linspace(0, 2 * np.pi, 13)); en = .085 + .040 * np.exp(-(np.minimum(a, 2 * np.pi - a) / .55) ** 2); X = np.stack([np.sin(a) * (R + .040 * np.cos(b)), en * np.sin(b), zc + np.cos(a) * (R + .040 * np.cos(b))], -1); V = X.reshape(-1, 3); T = izgara(13, 41); mer = np.stack([np.sin(a) * R, 0 * a, zc + np.cos(a) * R], -1).reshape(-1, 3); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T = T if (m * (V[T].mean(1) - mer[T].mean(1))).sum() > 0 else T[:, ::-1]; s.ek(V, t.uv('altin', a / (2 * np.pi), (b / (2 * np.pi) + .02) % 1.0001), T, G)
    c = np.array([0, 0, .10]); donel(s, [(-.045, .10), (-.03, .150), (.02, .178), (.060, .186), (.075, .170), (.055, .160)], c, Z, 'yaka', 28, w=G, cap=None, us=1, ref=(0, 1, 0))
    # fasetli taş
    K = 16; k = np.arange(K) * 2 * np.pi / K; H = [(.165, .045, 1.), (.185, .085, 1.), (.150, .150, .72), (.095, .178, .48)]; P = [np.stack([np.sin(k + (np.pi / K if i % 2 else 0)) * r_, np.cos(k + (np.pi / K if i % 2 else 0)) * r_, np.full(K, z_)], -1) + c for i, (r_, z_, _) in enumerate(H)]; Uq = [q[:, :2] / .185 * .5 for q in P]
    for i in range(len(H) - 1):
        for j in range(K):
            j1 = (j + 1) % K; A, B2 = P[i], P[i + 1]
            for tri in (([A[j], A[j1], B2[j]], [Uq[i][j], Uq[i][j1], Uq[i + 1][j]]) if i % 2 == 0 else ([A[j], A[j1], B2[j1]], [Uq[i][j], Uq[i][j1], Uq[i + 1][j1]]), (([A[j1], B2[j1], B2[j]], [Uq[i][j1], Uq[i + 1][j1], Uq[i + 1][j]]) if i % 2 == 0 else ([A[j], B2[j1], B2[j]], [Uq[i][j], Uq[i + 1][j1], Uq[i + 1][j]]))):
                V = np.array(tri[0]); n = np.cross(V[1] - V[0], V[2] - V[0]); T = np.array([[0, 1, 2]]) if n @ (V.mean(0) - c) > 0 else np.array([[0, 2, 1]]); n = nr(n) * (1 if n @ (V.mean(0) - c) > 0 else -1); q = np.array(tri[1]); s.ek(V, t.uv('tas', .5 + q[:, 0], .5 - q[:, 1]), T, G, N=np.tile(n, (3, 1)))
    V = np.concatenate([P[-1], [c + [0, 0, .180]]]); q = V[:, :2] / .185 * .5; s.ek(V, t.uv('tas', .5 + q[:, 0], .5 - q[:, 1]), np.array([(j, (j + 1) % K, K) for j in range(K)])[:, ::1 if np.cross(P[-1][1] - P[-1][0], V[K] - P[-1][0])[2] > 0 else -1], G, N=np.tile([0, 0, 1.], (K + 1, 1)))
    for i in range(8): a = i * np.pi / 4 + np.pi / 8; s.boru([c + [np.sin(a) * .172, np.cos(a) * .172, .04], c + [np.sin(a) * .190, np.cos(a) * .190, .085], c + [np.sin(a) * .165, np.cos(a) * .165, .125]], lambda q: .018 - .004 * q, 'yaka', 6, 5, G)
    for sg in (-1, 1): p = np.array([0, 0, zc]) + [np.sin(sg * 1.05) * .265, 0, np.cos(sg * 1.05) * .265]; s.kure(p, (.042, .042, .042), 'kucuk', 10, 7, G)
    return s
def donut():
    t = Tuval(tohum=44); t.bolge('hamur', 0, 0, 512, 192).bolge('sos', 0, 192, 512, 432).bolge('kayis', 0, 432, 384, 480); R_ = ['#ffffff', '#ffd23a', '#4cc3ff', '#8ce05a', '#a864f0']; [t.bolge('s%d' % i, 384 + 24 * i, 432, 408 + 24 * i, 480) for i in range(5)]; s = Urun('donut', t); u, v = t.ag('hamur'); t.boya('hamur', gecis([(0, '#d08a3e'), (.25, '#f4d59a'), (.35, '#e2a75c'), (.6, '#b96f2c'), (1, '#d08a3e')], v)); n = t.gur('hamur', 30, 12, 5); t.carp('hamur', .86 + .28 * n); t.yuk('hamur', n * 6)
    u, v = t.ag('sos'); t.boya('sos', gecis([(0, '#ff6fae'), (.35, '#ff9cc8'), (.6, '#ff7fb8'), (1, '#ea4f94')], v)); t.carp('sos', .96 + .08 * t.gur('sos', 12, 8, 3)); t.boya('sos', '#ffd9ea', .7 * sm(.035, .0, abs(v - .30 - .02 * np.sin(u * 40))) * sm(.2, .6, np.sin(u * 2 * np.pi * 3 + 1))); [t.boya('s%d' % i, c) for i, c in enumerate(R_)]; deri_boya(t, 'kayis', '#8a4a2a')
    R, r, c = .345, .170, (0, 0, .135); halka(s, 'hamur', R, r, 44, 14, 1, 1., c, lambda a, b: 1 + .012 * np.sin(5 * a), ez=.86); aa = lambda a: np.radians(18) - np.radians(26) * (np.sin(6 * a + .7) * .45 + .30 * np.sin(11 * a + 2) + .25)
    K, k = 88, 11; a = np.linspace(0, 2 * np.pi, K + 1); q = np.linspace(0, 1, k); b0 = aa(a); b1 = np.pi - np.radians(8) - np.radians(16) * np.sin(7 * a + 1.) * .5; A, Q = np.meshgrid(a, q); B_ = b0[None] + (b1 - b0)[None] * Q; h = r + .022 * np.sin(np.pi * np.clip(Q, .0, 1)) ** .35 * np.where((Q == 0) | (Q == 1), 0, 1) - .006; X = np.stack([np.sin(A) * (R + h * np.cos(B_)), np.cos(A) * (R + h * np.cos(B_)), c[2] + h * .86 * np.sin(B_)], -1); V = X.reshape(-1, 3); T = izgara(k, K + 1); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]).sum(0)[2]; s.ek(V, t.uv('sos', A / (2 * np.pi), Q), T if m > 0 else T[:, ::-1], G)
    rn = np.random.default_rng(6); yer = []
    while len(yer) < 46:
        a = rn.random() * 2 * np.pi; b = np.radians(48 + 95 * rn.random()); n = np.array([np.sin(a) * np.cos(b), np.cos(a) * np.cos(b), np.sin(b)]); p = np.array([np.sin(a) * R, np.cos(a) * R, c[2]]) + n * [1, 1, .86] * (r + .022)
        if yer and min(np.linalg.norm(p - y) for y in yer) < .075: continue
        yer.append(p); d = nr(np.cross(n, rn.normal(size=3))) * .030; s.boru([p - d, p + d], .0115, 's%d' % (len(yer) % 5), 6, 2, G)
    kayislar(s, 'kayis'); return s
def tuy_kalkan(ham=False):
    """Tüy top kalkanı (2026-12-23, Blender): altın çemberli, ışınları oyulmuş lacivert mine kalkan; üstünde gerçek kaz tüylerinden kabartma tüy top. Pişirme: tool/karakter/blender/kalkan.py"""
    import os; from PIL import Image; BL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'blender'); z = np.load(os.path.join(BL, 'tuy.npz'))
    t = Tuval(tohum=45); t.bolge('on', 0, 0, 256, 256).bolge('tuy', 256, 0, 512, 256).bolge('mantar', 0, 256, 128, 384).bolge('altin', 128, 256, 256, 384).bolge('ark', 256, 256, 384, 384).bolge('bant', 384, 256, 512, 304).bolge('ip', 384, 304, 512, 336).bolge('kayis', 0, 384, 512, 448); s = Urun('tuy_kalkan', t); s.ad = []
    t.boya('on', '#1d4fc0'); t.boya('tuy', '#ffffff'); t.boya('mantar', '#f4ead8'); t.boya('altin', '#e0a92e'); t.boya('ark', '#6b4326'); t.carp('ark', .82 + .30 * t.gur('ark', 3, 40, 4)); u, v = t.ag('bant'); t.boya('bant', '#d8202c'); t.boya('bant', '#ffffff', sm(.10, .05, abs(v - .5) - .07)); deri_boya(t, 'kayis', '#7a4a26', '#e8c890'); u, v = t.ag('ip'); t.boya('ip', '#d8202c'); t.carp('ip', .80 + .28 * (np.sin((u * 26 + v * 2) * 6.283) * .5 + .5))
    R = .50; r_ = np.array([0, .18, .36, .45, .49]); h = lambda r: .115 - .30 * r ** 2   # bombeli gövde
    A, Q = np.meshgrid(np.linspace(0, 2 * np.pi, 33), r_); X = np.stack([np.sin(A) * Q, np.cos(A) * Q, h(Q)], -1); s.ek(X.reshape(-1, 3), t.uv('on', .5 + .5 * (np.sin(A) * Q / R).ravel(), .5 - .5 * (np.cos(A) * Q / R).ravel()), dogrult(X, izgara(5, 33), [0, 0, -9.]), G); s.ad.append('on')
    X = np.stack([np.sin(A) * Q, np.cos(A) * Q, h(Q) - .035], -1); s.ek(X.reshape(-1, 3), t.uv('ark', .5 + .5 * (np.sin(A) * Q / R).ravel(), .5 - .5 * (np.cos(A) * Q / R).ravel()), dogrult(X, izgara(5, 33), [0, 0, 9.]), G); s.ad.append('ark')
    for m in range(8):   # çember: 8 eş dilim, her dilimin ortasında bir perçin (tek pişmiş dilim)
        a, q = np.meshgrid(np.pi / 4 * (m + np.linspace(0, 1, 6)), np.linspace(0, 2 * np.pi, 10)[::-1]); X = cember(a, q); T = izgara(10, 6); V = X.reshape(-1, 3); o = np.stack([np.sin(a), np.cos(a), 0 * a + (h(.5) - .012) / .497], -1).reshape(-1, 3) * .497; n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T = T if (n * (V[T] - o[T]).mean(1)).sum() > 0 else T[:, ::-1]
        s.ek(V, t.uv('altin', (a * 4 / np.pi - m).ravel(), (1 - q / (2 * np.pi)).ravel()), T, G); s.ad.append('altin' if m == 0 else 'es')
    o = np.array([0, -.150]); yer = lambda x, y: h(np.hypot(x, y))   # tüyler: dipte toplu, yukarı yelpaze; arka sıra aralarda, ön sıra üstte
    for kat, L in ((0, (-31, -10.5, 10.5, 31)), (1, (-41, -20.5, 0, 20.5, 41))):
        for i, g in enumerate(L):
            tip = (i + kat) % 2; F, Uf = z['X%d' % tip].astype(float), z['U%d' % tip].astype(float); f = np.radians(g * .95); d = np.array([np.sin(f), np.cos(f)]); e = np.array([d[1], -d[0]]); boy = .500 - .050 * abs(g) / 40 - .030 * (kat == 0); c0 = o + np.array([g / 40 * .050, .010]); k = F[..., 1]; en = .098 / .155
            XY = c0 + (k * boy)[..., None] * d + (F[..., 0] * en)[..., None] * e; H = yer(XY[..., 0], XY[..., 1]) + .020 + .030 * kat + .034 * np.sin(np.pi * np.minimum(1, k * 1.02)) + (F[..., 2] - F[:, 2:3, 2]) * en * 1.4 + .014 * F[..., 0] / .155; X = np.concatenate([XY, H[..., None]], -1)
            s.ek(X.reshape(-1, 3), t.uv('tuy', Uf[..., 0].ravel(), 1 - Uf[..., 1].ravel()), dogrult(X, izgara(*F.shape[:2]), [0, 0, -9.]), G); s.ad.append('tuy')
    for zz in (.150, .225):   # tüyleri bağlayan iki sıra ip
        q = np.linspace(-1, 1, 11); f = np.radians(q * 38); s.boru(np.stack([o[0] + np.sin(f) * (zz + .050), o[1] + np.cos(f) * (zz + .025), yer(np.sin(f) * zz, zz - .1) + .100 - .034 * q ** 2], -1), .0085, 'ip', 5, w=G); s.ad.append('ip')
    s.kure((0, -.215, yer(0, -.2) + .042), (.132, .122, .080), 'mantar', 18, 10, w=G); s.ad.append('mantar'); X = []; q = np.linspace(-np.pi / 2, np.pi / 2, 13)
    for y, rr in ((-.190, .137), (-.183, .143), (-.137, .135), (-.130, .127)): X.append(np.stack([np.sin(q) * rr, np.full(13, y), yer(0, y) + .026 + np.cos(q) * rr * .70], -1))
    X = np.array(X); s.ek(X.reshape(-1, 3), t.uv('bant', np.tile(np.linspace(0, 1, 13), (4, 1)), np.tile(np.array([0, .1, .9, 1])[:, None], (1, 13))), dogrult(X, izgara(4, 13), [0, -.15, .0]), G); s.ad.append('bant')
    if ham: return s
    R_ = lambda a: np.asarray(Image.open(os.path.join(BL, a)).convert('RGB').resize((1024, 1024), Image.LANCZOS), float) / 255.; C, ao, N = R_('kalkan_renk.png'), R_('kalkan_ao.png')[..., 0], R_('kalkan_n.png') * 2 - 1
    for b in ('on', 'mantar', 'altin'): d = t.dil(b); t.C[d] = C[d]
    g = np.ones_like(ao); 
    for b, k in (('on', .85), ('mantar', .8), ('altin', .7), ('ark', .6), ('bant', .7)): d = t.dil(b); g[d] = 1 - k * (1 - ao[d])
    t.C *= np.stack([g ** 1.1, g ** 1.05, g ** .9], -1); d = t.dil('tuy'); I = lambda a: np.asarray(Image.open(os.path.join(BL, a)).convert('RGB').resize((512, 512), Image.LANCZOS), float) / 255.; t.C[d] = I('tuy_renk.png') * .985; N[d] = I('tuy_n.png') * 2 - 1; t.N = N
    cevir(s); kayislar(s, 'kayis'); return s

def cember(a, q, k=1., kab=0.):   # çemberin yüzeyi: a çevre, q kesit açısı; ön yüz geniş ve basık
    r = .040 * k + kab; return np.stack([np.sin(a) * (.497 + np.sin(q) * r), np.cos(a) * (.497 + np.sin(q) * r), .115 - .30 * .25 - .012 + np.cos(q) * r * .92], -1)
def dogrult(X, T, mer):   # üçgenleri merkezden dışa baktır
    V = np.asarray(X).reshape(-1, 3); m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); return T if (m * (V[T].mean(1) - mer)).sum() > 0 else T[:, ::-1]

def b_(P, b): return P[b, 1] / .186
