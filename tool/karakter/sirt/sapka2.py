# Dolap şapkaları 2: bere, mantar, iki büyücü şapkası, başlıklar, demir miğfer
from baslik import *
from sapka1 import _buyucu, _koni_ana, _yildizlar
def _hav(u, t, yer, c, r, n, boy, en, tohum=1, yassi=1.):   # ponpon: küreden çıkan kısa ip tutamları
    g = np.random.default_rng(tohum); u.kure(c, np.array([r, r * yassi, r]) * .86, yer, 14, 9, G)
    for i in range(n):
        y = 1 - 2 * (i + .5) / n; f = i * 2.39996; d = np.array([np.sqrt(1 - y * y) * np.cos(f), y, np.sqrt(1 - y * y) * np.sin(f)]); e = nr(np.cross(d, nr(g.normal(size=3)))); q = np.linspace(0, 1, 4)[:, None]; Q = c + d * r * [1, yassi, 1] * (.78 + boy * q) + np.cross(d, e) * boy * r * .35 * q * q
        V, U_, T = tutam_ag(Q, np.tile(e, (4, 1)), en * np.array([1, 1.05, .8, .22]), en * np.array([.9, .9, .7, .2])); T = T[:, ::-1] if hac(V, T) else T; u.ek(V, t.uv(yer, .2 + .6 * g.random() + (U_[:, 0] - .5) * .2, 1 - (.25 + .7 * U_[:, 1])), T, G)
def orgu(t, yer, nx, ny, derin=5.):   # düz örgü: her ilmek bir v
    u, v = t.ag(yer); a, b = u * nx, v * ny; x = a % 1 - .5; y = (b + abs(x) * 1.1) % 1 - .5; f = np.clip(1 - (abs(abs(x) - .24) / .23) ** 2, 0, 1) ** .5 * np.clip(1 - (y / .56) ** 2, 0, 1) ** .5; t.carp(yer, .70 + .34 * f); t.yuk(yer, derin * f)
def bere():
    """Bere: kalın örgü, katlı lastik kenar, yün ponpon; örgü forma renginde"""
    t = Tuval(tohum=84); t.bolge('kab', 0, 0, 512, 288).bolge('las', 0, 288, 512, 384).bolge('pon', 0, 384, 128, 512).bolge('ser', 128, 384, 512, 448).bolge('ic', 128, 448, 384, 512).bolge('arm', 384, 448, 448, 512); u = Urun('bere', t)
    kn = lambda az: .12 - .12 * (.5 - .5 * np.cos(np.radians(az))); burgu = lambda az, po: .012 * np.cos(np.radians(12 * az)) * sm(6, 25, po)
    h = lambda az, po: .10 + .25 * sm(95, 40, po) + .06 * sm(110, 160, abs(az)) * sm(80, 40, po) * sm(5, 40, po) + burgu(az, po); k = Bas(kn, h)
    k.kabuk_ag(u, 'kab', K=48, ts=[.10, .22, .34, .46, .58, .70, .80, .89, .96, 1]); a, b, x, y, z = k.pik(t, 'kab'); t.boya('kab', '#f2f2f2'); orgu(t, 'kab', 48, 34); s_ = sm(.024, .018, abs(b - .40)) + sm(.024, .018, abs(b - .52)); t.boya('kab', '#ffffff', s_ * .9); t.carp('kab', 1 - .30 * sm(.055, .045, abs(b - .46)) * (1 - s_)); t.carp('kab', .84 + .16 * sm(.10, .30, b))
    # katlı lastik
    q = np.linspace(-1, 1, 49); A = PI * q; kat = [(0, .10), (-.02, .135), (.02, .160), (.12, .172), (.22, .168), (.28, .150), (.29, .110)]; P0 = k.nokta(A, 0.); d0 = nr((P0 - MER) * [1, 0, 1]); X = []
    for y_, d_ in kat: r = k.F(dr(A), k.pr(A)); X.append(np.array([k.F(dr(A), np.maximum(k.pr(A) - y_ * 58, 1))])[0] + d0 * (d_ - .10))
    X = np.array(X); AA, V = np.meshgrid(A, np.linspace(1, 0, len(kat))); koy(u, X, t.uv('las', AA / (2 * PI) + .5, V), None, yon=np.tile(d0, (len(kat), 1, 1))); U_, V_ = t.ag('las'); t.boya('las', '#d9d9d9'); lb = np.sin(U_ * 2 * PI * 44); t.carp('las', .86 + .16 * lb); t.yuk('las', 5 * lb); t.kumas('las', 200, .05, 1.); t.carp('las', 1 - .3 * sm(.8, 1, V_))
    k.ic_ag(u, 'ic', -.02, 40, (-.0, .10, .2)); ic_boya(t, 'ic', '#4a4f5c'); nb = 2
    tp = k.nokta(0., 1.); _hav(u, t, 'pon', tp + [0, .18, -.02], .26, 110, .34, .046, 3); U_, V_ = t.ag('pon'); t.boya('pon', gecis([(0, '#ffffff'), (.6, '#eef0f4'), (1, '#b9bfcc')], V_)); t.carp('pon', .86 + .22 * t.gur('pon', 40, 6, 3)); t.yuk('pon', 3 * t.gur('pon', 40, 6, 3))
    return bitirs(u, nb, .10)
def mantar():
    """Mantar şapka: parlak kırmızı kubbe, kabarık beyaz benek, altında lamel"""
    t = Tuval(tohum=85); t.bolge('kub', 0, 0, 512, 288).bolge('lam', 0, 288, 288, 512).bolge('boy', 288, 288, 512, 384).bolge('ben', 288, 384, 384, 480); u = Urun('mantar', t); K = 48; a = np.linspace(-PI, PI, K + 1)
    k = Bas(lambda az: .14 - .12 * (.5 - .5 * np.cos(np.radians(az))), lambda az, po: 0 * po + .07); I = k.nokta(a, 0.); o = np.hypot(I[:, 0], I[:, 2]); e = np.stack([np.sin(a), 0 * a, np.cos(a)], -1); Rk = 1.42 - .10 * sm(.4, 1, np.sin(a)) - .06 * abs(np.cos(a)); yk = I[:, 1] + .02 + .10 * sm(.2, 1, np.sin(a)); X = []; f = np.array([0, .06, .16, .28, .41, .54, .67, .79, .90, 1.])
    for q in f: g = np.sin(np.clip(1 - q, 0, 1) * PI / 2) ** .92; X.append(np.stack([np.sin(a) * Rk * g, yk * (1 - q) + (1.30 - .02 * np.cos(a)) * q + (1.14 - yk) * (np.sin(q * PI / 2) - q) * .95, np.cos(a) * Rk * g - .03 * q], -1))
    X = np.array(X); A, V = np.meshgrid(a, 1 - f); koy(u, X, t.uv('kub', A / (2 * PI) + .5, V), [0, .1, 0]); U_, V_ = t.ag('kub'); w = 1 - V_; aa = (U_ - .5) * 2 * PI; t.boya('kub', gecis([(0, '#a8121d'), (.12, '#d11f2a'), (.55, '#ef3b38'), (1, '#ff5a4a')], w)); t.carp('kub', .92 + .16 * gurp(t, 'kub', 8, 6, 4)); t.yuk('kub', .8 * t.gur('kub', 60, 40, 2)); from scipy.interpolate import RegularGridInterpolator as RI; gi = RI((f, a), X); Xp = gi(np.stack([np.clip(w, 0, 1), np.clip(aa, -PI, PI)], -1))
    ben = [(-14, .36, .21), (34, .20, .15), (62, .50, .19), (-58, .22, .19), (-72, .56, .14), (100, .24, .20), (138, .46, .20), (-112, .42, .20), (-150, .20, .16), (176, .28, .13), (-168, .62, .17), (10, .72, .15), (100, .74, .13), (-60, .84, .10), (8, .13, .10), (-32, .14, .08), (80, .10, .08), (160, .10, .09), (-100, .12, .09)]
    for az, q, r in ben:
        c = gi([[q, np.radians(az)]])[0]; D = np.linalg.norm(Xp - c, axis=-1); kr = r * (1 + .10 * np.sin(np.arctan2(Xp[..., 1] - c[1], (Xp[..., 0] - c[0]) * np.cos(np.radians(az)) - (Xp[..., 2] - c[2]) * np.sin(np.radians(az))) * 3 + az)); t.carp('kub', 1 - .30 * sm(kr + .035, kr, D)); t.boya('kub', '#fff8ea', sm(kr + .006, kr - .010, D)); t.carp('kub', 1 - .16 * sm(kr - .05, kr, D) * sm(kr + .01, kr, D)); t.yuk('kub', 9 * sm(kr + .012, kr - .06, D))
        if r > .13:   # kabarık benek gerçek kabartı
            n = nr(np.cross(gi([[q, np.radians(az) + .02 if az < 179 else np.radians(az)]])[0] - gi([[q, np.radians(az) - .02 if az > -179 else np.radians(az)]])[0], gi([[min(1, q + .02), np.radians(az)]])[0] - gi([[max(0, q - .02), np.radians(az)]])[0])); n = n if n @ (c - [0, .1, 0]) > 0 else -n; u.disk(c - n * .012, n, r * .92, .045, 'ben', K=14, bombe=.5, w=G)
    X_, Y_ = t.ag('ben'); q = np.hypot(X_ * 2 - 1, Y_ * 2 - 1); t.boya('ben', gecis([(0, '#fffdf6'), (.7, '#fbf1dd'), (1, '#dcc9a8')], q)); t.carp('ben', .94 + .1 * t.gur('ben', 10, 10, 3))
    L = []; g_ = np.array([0, .10, .55, 1.])
    for q, dy in zip(g_, (0, -.075, .0, .05)): L.append(np.stack([np.sin(a) * (Rk * (1 - q) + (o - .0) * q), yk + dy * 1. + (I[:, 1] + .0 - yk) * q, np.cos(a) * (Rk * (1 - q) + o * q)], -1))
    L = np.array(L); A, V = np.meshgrid(a, g_); koy(u, L, t.uv('lam', A / (2 * PI) + .5, V), None, yon=np.tile([0, -1., 0], L.shape[:2] + (1,))); U_, V_ = t.ag('lam'); t.boya('lam', gecis([(0, '#d8262e'), (.06, '#f7ead0'), (.5, '#f0dcb8'), (1, '#c9a878')], V_)); l = np.cos(U_ * 2 * PI * 60); t.carp('lam', 1 - .22 * sm(.2, .9, l) * sm(.05, .12, V_)); t.yuk('lam', -5 * sm(.2, .9, l) * sm(.05, .12, V_))
    k.boru_kenar(u, 'boy', .030, K, 5, .10); t.boya('boy', '#f6ead2'); t.kumas('boy', 90, .06, .8); return bitirs(u, 0, .42)
def _toka_ay(u, t, c, n):   # kabartma gümüş hilal ve yanında küçük yıldız
    x = nr(np.cross([0, 1., 0], n)); y = np.cross(n, x); g = np.linspace(np.radians(50), np.radians(310), 13); q = np.linspace(-1, 1, 13); u.boru(c + n * .040 + x * .025 + np.cos(g)[:, None] * x * .125 + np.sin(g)[:, None] * y * .150, lambda v: .012 + .042 * np.sin(PI * v) ** .8, 'tok', 8, 13, G)
    u.disk(c + n * .034 + x * .075, n, .070, .024, 'tok', K=10, bombe=.5, w=G, sekil=lambda q: 1. if round(q / (PI / 5)) % 2 == 0 else .48); t.boya('tok', gecis([(0, '#ffffff'), (.35, '#d3dcea'), (.75, '#8b98b0'), (1, '#c3cede')], t.ag('tok')[1]))
def _toka_kare(u, t, c, n):
    x = nr(np.cross([0, 1., 0], n)); y = np.cross(n, x); Q = [c + n * .035 + x * sx * .150 + y * sy * .125 for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1), (-1, -1))]
    for i in range(4): u.boru([Q[i], Q[i + 1]], .030, 'tok', 6, 2, G)
    u.boru([c + n * .035 - x * .15, c + n * .055 + x * .11], .018, 'tok', 6, 2, G); t.boya('tok', gecis([(0, '#fff2b8'), (.4, '#f0bc48'), (.8, '#a86c14'), (1, '#e0a838')], t.ag('tok')[1]))
def yildiz_sapka():
    """Yıldız şapkası: gece mavisi külah, gümüş takımyıldızlar, ucunda sallanan altın yıldız"""
    st = [(.0, .74, .055, 0, .2), (-.32, .60, .045, 0, 0), (.30, .56, .050, 0, .5), (.16, 1.00, .040, 0, -.3), (-.22, 1.04, .045, 0, 0), (.85, .72, .05, 0, 0), (1.10, .46, .045, 0, .3), (.62, .96, .04, 0, 0), (-.86, .58, .055, 0, .1), (-1.15, .80, .045, 0, .2), (-.66, .90, .04, 0, -.2), (1.7, .62, .05, 0, .6), (-1.7, .58, .05, 0, 0), (2.2, .74, .045, 0, .2), (-2.3, .50, .05, 0, 0)] + [(np.cos(i * 2.4) * (.3 + i * .09), .36 + (i * .37) % 1.0, .016, 2, 0) for i in range(26)]
    uc = [(.02, .82, -.04), (.02, 1.28, -.16), (-.06, 1.58, -.46), (-.20, 1.58, -.84), (-.32, 1.34, -1.06)]
    u = _buyucu('yildiz', 86, [(0, '#1f2f74'), (.5, '#2d44a0'), (1, '#4a68d0')], '#151f4a', ('#c9d3e6', '#5a6788'), uc, [(.40, .05, .10, 1.), (.55, .05, .13, 3.)], lambda b: 1.60 - .26 * sm(.1, .9, np.sin(b)) - .12 * abs(np.cos(b)), st, _toka_yb, biye='#dfe7f5', sag=.29, dal=(.04, 2, 1.)); t = u.t
    U_, V_ = t.ag('koni'); w = 1 - V_; x, y = (U_ - .5) * 2 * PI * (1 - w) * .92, w * 2.25      # takımyıldız çizgileri
    for P in ([(-.32, .60), (0, .74), (.30, .56)], [(0, .74), (.16, 1.0), (-.22, 1.04), (0, .74)], [(.62, .96), (.85, .72), (1.10, .46)], [(-.66, .90), (-.86, .58), (-1.15, .80)], [(1.10, .46), (1.7, .62), (2.2, .74)], [(-1.15, .80), (-1.7, .58), (-2.3, .50)]):
        for p, q in zip(P, P[1:]): d = dogru(x, y, p, q); t.boya('koni', '#cfdcf7', .75 * sm(.011, .006, d))
    c = np.array(uc[-1]) + [-.06, -.20, -.10]; u.boru([np.array(uc[-1]), c + [0, .17, 0]], .014, 'biy', 6, 3, G)
    for sg in (-1, 1): u.disk(c, (sg * .0 + 0, 0, sg * 1.), .24, .055, 'tok', K=20, bombe=.5, w=G, sekil=lambda q: .50 + .50 * abs(1 - 2 * ((q / (2 * PI) * 5) % 1)) ** 1.15)
    return u
def _toka_yb(u, t, c, n):
    u.disk(c + n * .010, n, .185, .042, 'tok', K=20, bombe=.5, w=G, sekil=lambda q: .50 + .50 * abs(1 - 2 * ((q / (2 * PI) * 5) % 1)) ** 1.15); X, Y = t.ag('tok'); X, Y = X * 2 - 1, Y * 2 - 1; q = np.hypot(X, Y); t.boya('tok', gecis([(0, '#fff4c0'), (.5, '#ffd052'), (1, '#d08a18')], q)); t.carp('tok', .9 + .2 * sm(.2, -.4, X + Y))
def kemik_buyucu():
    """Gece büyücüsü: lacivert ve bordo, çarpık uzun külah, yamalar, gümüş hilal toka"""
    st = [(.62, .80, .10, 1, 0), (-.60, 1.02, .08, 1, 0), (1.5, .60, .09, 1, 0), (-1.6, .62, .09, 1, 0)] + [(np.cos(i * 2.4) * (.3 + i * .10), .36 + (i * .43) % 1.3, .015, 2, 0) for i in range(18)]
    u = _buyucu('kemik_buyucu', 87, [(0, '#191c46'), (.45, '#22265a'), (1, '#3a2a63')], '#6d1730', ('#6d1f2c', '#e9c9a0'), [(.03, .92, -.05), (.14, 1.44, -.10), (.02, 1.86, -.36), (-.26, 2.14, -.52), (-.62, 2.06, -.62)], [(.32, .05, .13, .4), (.46, .05, .15, 2.2), (.62, .05, .15, 4.), (.76, .04, .10, 1.)], lambda b: 1.56 - .24 * sm(.1, .9, np.sin(b)) - .10 * abs(np.cos(b)) + .035 * np.sin(b * 9) + .03 * np.sin(b * 14 + 1), st, _toka_ay, biye='#a02a42', sark=.13, sag=.30, dal=(.06, 3, 1.2)); t = u.t
    U_, V_ = t.ag('koni'); w = 1 - V_; x, y = (U_ - .5) * 2 * PI * (1 - w) * .92, w * 2.25
    for cx, cy, s_, dn, c in ((-.30, .66, .17, .2, '#7a2036'), (.36, 1.22, .13, -.3, '#4b3a86'), (-1.15, .56, .18, -.1, '#7a2036'), (1.9, .85, .15, .3, '#4b3a86')):
        X, Y = (x - cx) * np.cos(dn) + (y - cy) * np.sin(dn), -(x - cx) * np.sin(dn) + (y - cy) * np.cos(dn); d = np.maximum(abs(X), abs(Y)) - s_; t.carp('koni', 1 - .4 * sm(.03, 0, d) * sm(-.01, 0, d)); t.boya('koni', c, sm(.004, -.004, d)); t.yuk('koni', 4 * sm(.01, -.01, d)); al = np.where(abs(X) > abs(Y), Y, X); t.dikis('koni', d + .022, al * 2, '#e9d9b8', .009, 9)
    return u
def _baslik(id, tohum, dis, ic, sivri, ac, en, biye, dalga, r_biye, gaga=0.):
    """kumaş başlık: yüzü açık bırakan ağız, arkada sivrilen tepe, enseye inen etek"""
    t = Tuval(tohum=tohum); t.bolge('kab', 0, 0, 512, 320).bolge('ic', 0, 320, 256, 416).bolge('biy', 0, 416, 512, 464).bolge('yak', 256, 320, 512, 416).bolge('ek', 0, 464, 256, 512).bolge('ek2', 256, 464, 384, 512).bolge('kur', 384, 464, 512, 512); u = Urun(id, t)
    def kenar(az): a = abs(az); y = -.36 + (ac + .36) * np.sqrt(max(0, 1 - (a / en) ** 2.4)); return y - gaga * np.exp(-(a / 11) ** 2) - .42 * sm(en - 10, en + 10, a) + (0 if a < en else 0)
    def h(az, po):
        a = abs(az); arka = sm(70, 170, a); on = sm(80, 20, a); return .115 + .13 * sm(45, 95, a) * sm(70, 100, po) + .12 * np.exp(-((a - 92) / 22) ** 2) * sm(88, 104, po) + (.08 + sivri * .25) * on * sm(45, 62, po) + sivri * np.exp(-((az * np.sin(np.radians(np.maximum(po, 1))) + 0) / 30) ** 2 * (a <= 90) - ((180 - a) * np.sin(np.radians(np.maximum(po, 1))) / 30) ** 2 * (a > 90)) * np.exp(-((np.where(a > 90, po, -po) - 34) / 26) ** 2) + dalga * (np.sin(np.radians(az) * 9 + po * .05) * sm(50, 100, po) + .8 * np.sin(np.radians(po) * 7 + np.radians(a) * 3) * arka * sm(30, 60, po)) + .07 * sm(100, 128, po) * arka
    k = Bas(kenar, h); g = np.linspace(-1, 1, 61); f = en / 180; q = np.interp(g, [-1, -.50, -.22, .22, .50, 1], [-1, -(f + .09), -(f - .09), f - .09, f + .09, 1]); k.kabuk_ag(u, 'kab', ts=[0, .04, .12, .22, .33, .45, .57, .68, .78, .87, .94, 1], q=q)
    a, b, x, y, z = k.pik(t, 'kab'); az = dr(a); po = k.pr(a) * (1 - b); t.boya('kab', gecis(dis, np.clip((y + .8) / 1.9, 0, 1))); t.carp('kab', .86 + .26 * gurp(t, 'kab', 9, 8, 4)); f_ = np.sin(np.radians(az) * 9 + po * .05) * sm(50, 100, po); t.carp('kab', 1 + .14 * f_); t.kumas('kab', 200, .05, .9); s_ = abs(x); t.carp('kab', 1 - .3 * sm(.014, .004, s_)); t.yuk('kab', -4 * sm(.018, .004, s_)); [t.dikis('kab', s_ - .035, po / 60, biye[1], .006, 30)]
    q3 = np.linspace(-(en + 7) / 180, (en + 7) / 180, 41); k.boru_kenar(u, 'biy', r_biye, 40, 6, .10, q=q3); k.ic_ag(u, 'ic', -.045, 60, (0, .10, .24), q=q); ic_boya(t, 'ic', ic); return u, t, k, q
def _yaka(u, t, k, renk, en=1.16, son=-1.45, uc=0., ters=None):   # başlığın eteğinden boyna, oradan omuza açılan kısa yaka
    b = np.linspace(-PI, PI, 57); al = sm(-.1, .9, np.cos(b)); P0 = k.nokta(b, 0.); r0 = np.hypot(P0[:, 0], P0[:, 2]); L = []
    for s_, y_, r_ in ((0, -.70, None), (.3, -1.04, .88), (.62, -1.28, .96), (1, son, en)):
        kv = 1 + .045 * s_ * np.sin(b * 9); R_ = (r0 - .05) * (1 - al) + .80 * al if r_ is None else r_ * kv; L.append(np.stack([np.sin(b) * R_ * .98, y_ - .40 * al * (1 - s_ * .55) + .03 * s_ * np.sin(b * 9) - uc * s_ ** 3 * abs(np.sin(b * 4.5)), np.cos(b) * R_ * .92 - .06 * (r_ is not None) + .10 * al], -1))
    L = np.array(L); u.yuzey(L, t.uv('yak', *np.meshgrid(b / (2 * PI) + .5, [0, .3, .65, 1])), G, .025, ters=isdis2(L, np.array([0, -1., 0]))); U_, V_ = t.ag('yak'); t.boya('yak', gecis(renk, V_)); t.carp('yak', 1 + .16 * np.sin((U_ - .5) * 2 * PI * 9) * V_); t.kumas('yak', 180, .05, .8); return L, U_, V_
def kapson():
    """Gölge kapşonu: koyu mor pelerin kumaşı, bordo astar, gümüş bağ"""
    u, t, k, q = _baslik('kapson', 88, [(0, '#1f1930'), (.5, '#2f2744'), (1, '#43375f')], '#7c1c38', .36, .42, 58., ('#8d2240', '#6c5d92'), .022, .042, .12); U_, V_ = t.ag('biy'); t.boya('biy', gecis([(0, '#a92b4c'), (.4, '#7c1c38'), (1, '#4c1024')], V_)); t.kumas('biy', 240, .06, .8); ru = abs(((U_ * 34) % 1) - .5); t.boya('biy', '#d9b04c', sm(.22, .16, np.hypot(ru * 1.0, (V_ - .22) * 2.4)) * sm(.5, .42, abs(U_ - .5) + .0)); t.yuk('biy', 3 * sm(.24, .1, np.hypot(ru, (V_ - .22) * 2.4)))
    t.boya('ek', gecis([(0, '#eef3fb'), (.4, '#b9c4d6'), (1, '#5f6c84')], t.ag('ek')[1])); X, Y = t.ag('ek2'); X, Y = X * 2 - 1, Y * 2 - 1; mucevher(t, 'ek2', '#3d0f5c', '#8a35c9', '#d9a0ff')
    L, U_, V_ = _yaka(u, t, k, [(0, '#241d38'), (1, '#33294b')], 1.18, -1.44, .10); t.boya('yak', '#7c1c38', sm(.93, .96, V_)); c = L[1][28] * .55 + L[2][28] * .45; u.disk(c + [0, 0, .03], (0, .25, 1), .15, .045, 'ek2', K=18, bombe=.5, w=G); [u.boru([c + [e * .12, .0, .03], c + [e * .26, .05, -.01], c + [e * .40, .12, -.09]], .022, 'ek', 6, 5, G) for e in (-1, 1)]; return bitirs(u, 0, .14)
def kirmizi_baslik():
    """Kırmızı başlık: yumuşak kırmızı yün, beyaz fırfır biye, çene altında kurdele, omuza inen kısa yaka"""
    u, t, k, q = _baslik('kirmizi_baslik', 89, [(0, '#a5121f'), (.45, '#cf2230'), (1, '#ea4245')], '#f6ead9', .10, .38, 60., ('#ffffff', '#ffd9d0'), .026, .030); U_, V_ = t.ag('biy'); t.boya('biy', '#fff8ef'); fr = np.sin(U_ * 2 * PI * 46); t.carp('biy', .90 + .10 * fr); t.yuk('biy', 4 * fr)
    a = PI * q; P = k.nokta(a, 0.); d = nr((P - MER) * [1, 0, 1]); N = k.nor(a, 0.) * .5 + d * .5; F = .055 * np.sin(np.arange(len(a)) * PI); V = []      # dantel fırfır
    m = abs(a) < np.radians(56); ia = np.where(m)[0]; aa = np.linspace(a[ia[0]], a[ia[-1]], 73); P = k.nokta(aa, 0.); Pi = k.nokta(aa, .06); y_ = nr(P - Pi); n = k.nor(aa, 0.); w = np.where(np.arange(73) % 2, 1, -1); X = np.stack([P + n * .02, P + y_ * .05 + n * (.03 + .020 * w)[:, None], P + y_ * .105 + n * (.035 + .032 * w)[:, None]]); u.yuzey(X, t.uv('ek', *np.meshgrid(np.linspace(0, 1, 73), [1, .5, 0])), G, .012, ters=isdis2(X, MER)); U_, V_ = t.ag('ek'); t.boya('ek', '#fffaf2'); t.carp('ek', .82 + .2 * (1 - V_)); dl = np.hypot(((U_ * 36) % 1 - .5), (V_ - .28) * 1.2); t.boya('ek', '#e9cfc4', sm(.17, .12, dl)); t.yuk('ek', -3 * sm(.2, .1, dl))
    L, U_, V_ = _yaka(u, t, k, [(0, '#a5121f'), (.6, '#cf2230'), (1, '#d92b36')]); t.boya('yak', '#fff8ef', sm(.90, .93, V_)); t.dikis('yak', V_ - .86, U_, '#ffd9d0', .008, 60)
    c = L[1][28] * .6 + L[2][28] * .4 + [0, 0, .05]; mucevher(t, 'ek2', '#a5121f', '#d92b36', '#ff7a70')
    t.boya('kur', '#fffaf2'); t.carp('kur', .86 + .16 * np.sin(PI * t.ag('kur')[0]))
    for sg in (-1, 1):
        g = np.linspace(0, 1, 9); Q = c + np.stack([sg * .30 * np.sin(PI * g) ** .8, .10 * np.sin(2 * PI * g) + .02, .04 + .05 * np.sin(PI * g)], -1); kurdele(u, 'kur', Q, np.tile([0, .1, 1.], (9, 1)), .055, .012, .3); g = np.linspace(0, 1, 5); Q = c + np.stack([sg * .14 * g, -.32 * g, .03 + .02 * g], -1); kurdele(u, 'kur', Q, np.tile([0, .1, 1.], (5, 1)), .045, .010, .3)
    u.kure(c + [0, .01, .06], (.055, .055, .045), 'kur', 8, 6, G); return bitirs(u, 0, .12)
def demir():
    """Demir miğfer: koyu dövme demir, pirinç kaş ve burunluk, ibik sırtı, ensede zincir örgü"""
    t = Tuval(tohum=90); t.bolge('kab', 0, 0, 512, 256).bolge('kas', 0, 256, 384, 304).bolge('biy', 0, 304, 256, 336).bolge('ic', 0, 336, 256, 400).bolge('ibi', 256, 304, 512, 384).bolge('zin', 0, 400, 384, 512).bolge('bur', 384, 256, 448, 304).bolge('per', 384, 384, 448, 448); u = Urun('demir', t)
    def kenar(az): a = abs(az); return .10 + .03 * np.cos(np.radians(a * 2)) - .98 * sm(38, 56, a) + .14 * sm(75, 110, a)
    def h(az, po): a = abs(az); return .100 + .14 * np.exp(-((a - 92) / 28) ** 2) * sm(74, 100, po) + .10 * sm(70, 0, po) + .04 * sm(30, 60, a) * sm(85, 110, po) * sm(100, 60, a)
    k = Bas(kenar, h); g = np.linspace(-1, 1, 65); q = np.interp(g, [-1, -.52, -.18, .18, .52, 1], [-1, -.40, -.18, .18, .40, 1]); k.kabuk_ag(u, 'kab', ts=[0, .03, .10, .20, .32, .45, .58, .70, .81, .90, .96, 1], q=q); a, b, x, y, z = metal(t, 'kab', k, ('#23272f', '#4b535f', '#9aa6b4', '#363d48', '#6d7886'), 5, .14); az = dr(a); po = k.pr(a) * (1 - b); si = np.sin(np.radians(np.maximum(po, 2)))
    dv = t.gur('kab', 26, 16, 2, 9); t.carp('kab', .84 + .32 * dv); t.yuk('kab', 5 * dv); pas = sm(.60, .75, gurp(t, 'kab', 7, 6, 5, 21)); t.boya('kab', '#7a4a2e', .35 * pas); ke = b * np.radians(k.pr(a))
    for m in (45, 135): e = abs(abs(az) - m) * PI / 180 * si; t.boya('kab', '#8d97a5', sm(.048, .042, e) * .75 * (po < 80)); t.yuk('kab', 5 * sm(.055, .040, e) * (po < 80)); [percin(t, 'kab', (abs(az) - m) * PI / 180 * si, np.radians(po - p), .022) for p in np.arange(12, 78, 11.)]
    e = abs(po - 78) * PI / 180; bn = sm(.06, .054, e) * (abs(az) > 50); t.boya('kab', '#8d97a5', bn * .75); t.yuk('kab', 5 * bn); percin(t, 'kab', (((az / 15) % 1) - .5) * 15 * PI / 180 * si * np.where(abs(az) > 50, 1, 9), np.radians(po - 78), .022)
    k.boru_kenar(u, 'biy', .032, 64, 6, .10, q=q); altin_b(t, 'biy'); t.carp('biy', .82); k.ic_ag(u, 'ic', -.045, 64, (0, .10, .24), q=q); ic_boya(t, 'ic', '#3a2a22')
    # pirinç kaş ve kısa burunluk
    qq = np.linspace(-1, 1, 25); A = np.radians(qq * 46); T0 = np.zeros(25); po_ = k.pr(A); X = []
    for w, d_ in ((-.02, .0), (.0, .055), (.05, .075), (.10, .055), (.115, .0)): kv = w + .10 * (1 - abs(qq)) ** 2 * (w > .03) + .035 * abs(qq); X.append(k.ust(A, np.clip(kv / np.radians(po_), 0, 1), d_))
    koy(u, np.array(X), t.uv('kas', *np.meshgrid(qq * .5 + .5, [1, .8, .5, .2, 0])), MER); altin_b(t, 'kas'); U_, V_ = t.ag('kas'); [percin(t, 'kas', ((U_ * 11) % 1 - .5) * .32, (V_ - .5) * .4, .05, '#fff3c0', '#7a4c10')]
    P = k.nokta(0., 0.); N = np.array([0, 0, 1.]); g = np.linspace(0, 1, 6); Q = P + np.stack([0 * g, .05 - .28 * g, .070 + .015 * g], -1); kurdele(u, 'bur', Q, np.tile(N, (6, 1)), np.array([.085, .080, .072, .066, .064, .030]), .022); altin_b(t, 'bur')
    # ibik: alından enseye testere sırt
    s_ = np.linspace(0, 1, 19); az_ = np.where(s_ < .4, 0., 180.); po2 = np.where(s_ < .4, (.4 - s_) / .4 * 62, (s_ - .4) / .6 * 88); C = np.array([k.F(p, r) for p, r in zip(az_, po2)]); D = nr(C - MER); hh = .05 + .17 * np.sin(PI * np.clip(s_ * .94 + .03, 0, 1)) ** .8; X = np.stack([C + [-.055, 0, 0], C + D * (hh * .55)[:, None] + [-.030, 0, 0], C + D * hh[:, None], C + D * (hh * .55)[:, None] + [.030, 0, 0], C + [.055, 0, 0]]); yo = np.stack([np.tile([v, .0, 0], (19, 1)) + D * w for v, w in ((-1, .1), (-1, .2), (0, 1), (1, .2), (1, .1))]); koy(u, X, t.uv('ibi', *np.meshgrid(s_, [0, .3, .5, .7, 1])), None, yon=yo); U_, V_ = t.ag('ibi'); v2 = abs(V_ - .5) * 2; t.boya('ibi', gecis([(0, '#ffe9a0'), (.18, '#d9a136'), (.5, '#96651c'), (1, '#5d3d12')], v2)); t.yuk('ibi', 3 * sm(.3, .1, abs((U_ * 18) % 1 - .5)) * sm(.1, .4, v2))
    # zincir ense
    b_ = np.radians(np.linspace(72, 288, 25)); L = []
    for y_, dd in ((.0, -.02), (-.18, .0), (-.36, .03), (-.50, .05)): p = k.nokta(b_, 0.); d = nr((p - MER) * [1, 0, 1]); L.append(p + d * dd + [0, y_ + .05, 0] + np.array([0, 1., 0]) * (.05 * abs(np.cos(np.arange(25) * PI / 2)) * (y_ < -.4))[:, None])
    L = np.array(L); u.yuzey(L, t.uv('zin', *np.meshgrid(np.linspace(0, 1, 25), [0, .33, .66, 1])), G, .02, ters=isdis2(L, np.array([0, -.9, 0]))); U_, V_ = t.ag('zin'); t.boya('zin', '#1f232b'); X, Y = U_ * 44, V_ * 13; X = X + .5 * (np.floor(Y) % 2); r = np.hypot((X % 1) - .5, ((Y % 1) - .5)); o = sm(.13, .06, abs(r - .36)); t.boya('zin', gecis([(0, '#c9d2dd'), (1, '#68737f')], Y % 1), o); t.yuk('zin', 6 * o); return bitirs(u, 0, .50)
