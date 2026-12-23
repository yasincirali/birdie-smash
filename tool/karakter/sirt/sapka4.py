# Dolap şapkaları 4: hasır, sombrero, Viking miğferi, Noel Baba şapkası (yalnız oturması düzelecekti; yenilerin yanında köşeli kaldıkları için onlar da yenilendi)
from baslik import *
from sapka1 import _koni_ana
from sapka2 import _hav
from ayak import tutam_ag, hac
def _kenar(u, t, k, yer, ic, Rk, prof, K=64, kal=.035, qs=(0, .18, .4, .62, .80, .92, 1.)):
    """baştan dışa geniş kenar: Rk(açı) yarıçap, prof(q, açı) yükseklik; dış kenar noktalarını ve dış yönü döndürür"""
    b = np.linspace(-PI, PI, K + 1); I = k.nokta(b, 0.); o = np.hypot(I[:, 0], I[:, 2]); e = np.stack([I[:, 0], 0 * o, I[:, 2]], -1) / o[:, None]; Y = np.array([I + e * ((Rk(b) - o) * q)[:, None] + np.array([0, 1., 0]) * np.broadcast_to(prof(q, b), b.shape)[:, None] for q in qs])
    iki_yuz(u, Y, yer, ic, np.meshgrid(b / (2 * PI) + .5, 1 - np.array(qs)), kal); return Y, e
def _hasir_doku(t, yer, ng, nr_, c=('#c99a4a', '#e8c878', '#f6e0a0'), tohum=2, halka=True):   # saman örgü: çevre boyunca iplik, yüksekliğe göre sıra; ilmekler şaşırtmalı
    U_, V_ = t.ag(yer); s = V_ * nr_; i = np.floor(s); f = s - i; g = (U_ * ng + (i % 2) * .5) % 1; dolgun = np.sin(PI * f) ** .5 * (.62 + .38 * np.sin(PI * g) ** .7); n = gurp(t, yer, 90, 40, 3, tohum); m = gurp(t, yer, 9, 14, 3, tohum + 1); t.boya(yer, gecis([(0, c[0]), (.55, c[1]), (1, c[2])], np.clip(dolgun * .75 + .5 * (n - .5) + .35 * (m - .3), 0, 1))); t.yuk(yer, 4.5 * dolgun)
    if halka: t.carp(yer, 1 - .10 * (np.floor(s / 3) % 2))
def hasir():
    """Hasır şapka: örme saman koni, dikişli kenar biyesi, tepede düğüm, içte bez bant"""
    t = Tuval(tohum=110); t.bolge('koni', 0, 0, 512, 288).bolge('alt', 0, 288, 384, 416).bolge('biy', 0, 416, 256, 448).bolge('ban', 0, 448, 256, 512).bolge('ip', 256, 416, 384, 512).bolge('tep', 384, 288, 512, 416); u = Urun('hasir', t); K = 56; a = np.linspace(-PI, PI, K + 1); R = 1.60 - .22 * sm(.0, 1, np.sin(a)); y0 = .22 + .17 * sm(.0, 1, np.sin(a)) - .03 * np.cos(a); y1 = 1.42; f = np.array([0, .04, .12, .22, .33, .45, .57, .69, .80, .90, .96, 1.])
    X = np.array([np.stack([np.sin(a) * R * (1 - q), y0 + (y1 - y0) * (1 - (1 - q) ** 1.22) * 1., np.cos(a) * R * (1 - q) - .02], -1) for q in f]); A, V = np.meshgrid(a, 1 - f); koy(u, X, t.uv('koni', A / (2 * PI) + .5, V), [0, -.4, 0]); _hasir_doku(t, 'koni', 96, 34)
    U_, V_ = t.ag('koni'); w = 1 - V_; d = np.abs(((U_ * 16) % 1) - .5) / 16 * 2 * PI * 1.66 * (1 - w); t.carp('koni', 1 - .22 * sm(.020, .006, d) * sm(.98, .9, w)); t.yuk('koni', 3 * sm(.03, .0, d)); t.carp('koni', .90 + .14 * w); t.carp('koni', 1 - .28 * sm(.045, .0, w))
    # iç yüz: aynı örgü, gölgeli
    g = np.array([0, .10, .30, .42]); L = np.array([np.stack([np.sin(a) * (R * (1 - q) - .02), y0 + (y1 - y0) * (1 - (1 - q) ** 1.22) - .035, np.cos(a) * (R * (1 - q) - .02) - .02], -1) for q in g]); A, V = np.meshgrid(a, g / .42); koy(u, L, t.uv('alt', A / (2 * PI) + .5, V), None, yon=np.tile([0, -1., 0], L.shape[:2] + (1,))); _hasir_doku(t, 'alt', 80, 14, ('#8a6428', '#b98f48', '#d0aa62'), 5); U_, V_ = t.ag('alt'); t.carp('alt', 1 - .45 * V_)
    P = X[0]; e = nr(np.stack([np.sin(a), 0 * a, np.cos(a)], -1)); u.boru(np.r_[P, P[1:2]] - [0, .012, 0], .036, 'biy', 7, None, G, uc=False); U_, V_ = t.ag('biy'); t.boya('biy', '#9a4a2a'); t.kumas('biy', 40, .10, 1.); q_ = np.sin(V_ * PI * 90); t.boya('biy', '#f0d28a', sm(.2, .6, q_) * sm(.10, .04, abs(U_ - .25))); t.yuk('biy', 2 * q_)
    k = Bas(lambda az: .20 - .13 * (.5 - .5 * np.cos(np.radians(az))), lambda az, po: 0 * po + .035); k.kabuk_ag(u, 'ban', K=40, ts=[0, .06, .25, .45]); t.boya('ban', '#b23a2c'); t.kumas('ban', 90, .10, 1.); U_, V_ = t.ag('ban'); t.boya('ban', '#f0d28a', sm(.03, .02, abs(V_ - .82)) + sm(.02, .012, abs(V_ - .72)) * .8); t.carp('ban', .55 + .45 * V_)
    c = np.array([0, y1, -.02]); u.disk(c - [0, .035, 0], np.array([0, 1., 0]), .17, .045, 'tep', up=(0, 0, 1), K=18, bombe=.6, w=G); X_, Y_ = t.ag('tep'); X_, Y_ = X_ * 2 - 1, Y_ * 2 - 1; r = np.hypot(X_, Y_); sp = np.sin(r * 26 + np.arctan2(Y_, X_)); t.boya('tep', gecis([(0, '#a8763a'), (1, '#f0d48c')], sp * .5 + .5)); t.yuk('tep', 4 * sp); u.kure(c + [0, .055, 0], (.075, .062, .075), 'ip', 10, 7, G); t.boya('ip', '#9a4a2a'); t.kumas('ip', 24, .16, 2.); isle(u, len(u.p) - 2, 0, np.array([0, .9, 0]))
    return bitirs(u, 0, .12)
def sombrero():
    """Sombrero: örme saman tepe, kıvrık geniş kenar, işlemeli şerit, kenarda renkli ponponlar"""
    t = Tuval(tohum=111); t.bolge('koni', 0, 0, 320, 224).bolge('ken', 0, 224, 512, 400).bolge('alt', 320, 0, 512, 128).bolge('kem', 0, 400, 512, 448).bolge('pon', 320, 128, 512, 192).bolge('biy', 0, 448, 512, 480); u = Urun('sombrero', t); k = Bas(lambda az: .22 - .15 * (.5 - .5 * np.cos(np.radians(az))), lambda az, po: 0 * po + .070)
    prof_ = lambda q: float(np.interp(q, [0, .12, .30, .55, .72, .84, .92, .97, 1], [1, .98, .90, .70, .575, .47, .35, .19, .008])); X, C, a, T_ = _koni_ana(k, [(0, .80, -.03), (0, 1.42, -.05), (0, 1.74, -.05)], prof_, HN=20, K=48)
    f = sm(.45, 1., T_)[:, None]; X[..., 1] -= f * .10 * np.cos(np.linspace(-PI, PI, 49)) ** 2 * (np.abs(np.linspace(-PI, PI, 49)) < PI / 2)      # ön çöküntü
    A, V = np.meshgrid(a, 1 - T_); koy(u, X, t.uv('koni', A / (2 * PI) + .5, V), None, yon=X - C[:, None] + [0, .05, 0] * sm(.8, 1, T_)[:, None, None] * 20); _hasir_doku(t, 'koni', 84, 42, ('#c98f34', '#ecbf5c', '#fbe09a')); U_, V_ = t.ag('koni'); w = 1 - V_
    x = (U_ - .5) * 2 * PI
    for m, en, c in ((.62, .030, '#d8322c'), (.69, .016, '#2f9e5b')): d = abs(w - m - .022 * (2 * abs(((U_ * 14) % 1) - .5) * 2 - 1)); t.boya('koni', c, sm(en, en * .6, d)); t.yuk('koni', 3 * sm(en, .0, d))
    # kenar: önce hafif iner, uçta kıvrılıp kalkar; raket tarafı dar ve yüksek
    Rk = lambda b: 1.74 - .24 * sm(.0, 1, np.sin(b)); Y, e = _kenar(u, t, k, 'ken', 'alt', Rk, lambda q, b: -.07 * np.sin(PI * min(1, q * 1.5)) + (.30 + .06 * sm(.1, 1, np.sin(b))) * sm(.45, 1., q) ** 1.15 + .10 * q * sm(.0, 1, np.sin(b)), K=64); _hasir_doku(t, 'ken', 150, 22, ('#c98f34', '#ecbf5c', '#fbe09a'), 6)
    U_, V_ = t.ag('ken'); q = 1 - V_; z = 2 * abs(((U_ * 28) % 1) - .5); d = q - .66 - .10 * (z - .5); t.boya('ken', '#d8322c', sm(.040, .030, abs(d))); t.boya('ken', '#fff4dc', sm(.012, .006, abs(d - .055))); t.boya('ken', '#2f9e5b', sm(.026, .018, abs(q - .50))); t.yuk('ken', 4 * sm(.045, .0, abs(d)) + 4 * sm(.03, 0, abs(q - .50)))
    x_ = ((U_ * 28 + .0) % 1 - .5) * 2 * PI * 1.5 / 28; r = np.hypot(x_, (q - .84) * .75); t.boya('ken', '#2a6fc9', sm(.050, .042, r)); t.boya('ken', '#ffd65a', sm(.024, .018, r)); t.yuk('ken', 4 * sm(.05, .02, r)); t.carp('ken', 1 - .35 * sm(.14, .0, q)); _hasir_doku(t, 'alt', 60, 12, ('#7d5a22', '#a97f38', '#c49a50'), 8); U_, V_ = t.ag('alt'); t.carp('alt', .55 + .45 * (1 - V_))
    P = Y[-1]; u.boru(np.r_[P, P[1:2]], .034, 'biy', 6, None, G, uc=False); t.boya('biy', '#d8322c'); V_ = t.ag('biy')[1]; s_ = np.sin(V_ * PI * 160); t.carp('biy', .85 + .2 * abs(s_)); t.yuk('biy', 3 * abs(s_)); N = 22; i0 = len(u.p)
    for i in range(N): j = int(round((i + .5) * 64 / N)) % 64; u.kure(P[j] + e[j] * .050 - [0, .045, 0], (.070, .070, .070), 'pon', 9, 6, G); p = u.p[-1]; r0, r1 = t.uv('pon', (i % 4) / 4 + .02, 0)[0], t.uv('pon', (i % 4) / 4 + .23, 0)[0]; a0, a1 = p['U'][:, 0].min(), p['U'][:, 0].max(); p['U'][:, 0] = r0 + (p['U'][:, 0] - a0) / (a1 - a0) * (r1 - r0); p['cap'] = p['V'].mean(0)
    U_, V_ = t.ag('pon'); R = np.array([hx(c) for c in ('#d8322c', '#fff1d6', '#2f9e5b', '#2a6fc9')]); t.boya('pon', R[np.clip((U_ * 4).astype(int), 0, 3)]); g = t.gur('pon', 90, 22, 2); t.carp('pon', .78 + .40 * g); t.yuk('pon', 5 * g)
    # işlemeli şerit
    P = []
    for h_, d_ in ((.00, .010), (.03, .032), (.12, .036), (.21, .032), (.24, .010)): i = h_ / .085; j = int(min(i, 17)); f = i - j; S_ = X[j] * (1 - f) + X[j + 1] * f; P.append(S_ + nr((S_ - C[0]) * [1, 0, 1]) * d_)
    P = np.array(P); A, V = np.meshgrid(a, np.linspace(1, 0, 5)); koy(u, P, t.uv('kem', A / (2 * PI) + .5, V), None, yon=np.tile(nr((P[2] - C[0]) * [1, 0, 1]), (5, 1, 1))); U_, V_ = t.ag('kem'); t.boya('kem', '#c42a26'); t.kumas('kem', 200, .08, 1.); z = 2 * abs(((U_ * 18) % 1) - .5); el = abs(z) * .5 + abs(V_ - .5) * 1.; t.boya('kem', '#ffd65a', sm(.30, .27, el)); t.boya('kem', '#2f9e5b', sm(.20, .17, el)); t.boya('kem', '#fff4dc', sm(.09, .06, el)); t.boya('kem', '#ffd65a', sm(.05, .035, abs(abs(V_ - .5) - .42))); t.yuk('kem', 4 * sm(.30, .1, el))
    return bitirs(u, 0, .14)
def viking():
    """Viking miğferi: dövme çelik kubbe, çapraz tunç kaburga, perçinli alın bandı, yüze oturan burun siperi, halkalı boynuzlar"""
    t = Tuval(tohum=112); t.bolge('kab', 0, 0, 512, 208).bolge('ban', 416, 344, 512, 512).bolge('kbr', 0, 208, 512, 256).bolge('boy', 0, 312, 256, 440).bolge('hal', 256, 312, 512, 344).bolge('bur', 256, 344, 320, 472).bolge('ic', 320, 344, 416, 408).bolge('bak', 0, 440, 256, 472); u = Urun('viking', t)
    kn = lambda az: .16 - .12 * (.5 - .5 * np.cos(np.radians(az))); h = lambda az, po: .105 + .05 * sm(60, 10, po); k = Bas(kn, h); k.kabuk_ag(u, 'kab', K=52, ts=[0, .08, .20, .34, .48, .62, .75, .86, .94, 1]); a, b, x, y, z = metal(t, 'kab', k, ('#3d4450', '#747f90', '#b9c3cf', '#5d6879', '#98a3b3')); n = gurp(t, 'kab', 40, 17, 1, 9); t.carp('kab', .92 + .14 * n); t.yuk('kab', 9 * n); t.carp('kab', .74 + .26 * sm(.0, .5, b))
    # kaburgalar: önden arkaya ve kulaktan kulağa
    for A0 in (0., PI / 2):
        s = np.linspace(-1, 1, 29); X = []; Y_ = []
        for g in (-1, -.86, -.4, .4, .86, 1):
            L = []
            for q in s: az = A0 if q < 0 else A0 + PI; po = float(k.pr(A0 if q < 0 else (A0 + PI if A0 + PI <= PI else A0 - PI))) * abs(q) * .97; d = tepe_yon(np.degrees(az), max(po, .01)); w = np.array([np.cos(A0), 0, -np.sin(A0)]); D = nr(d + w * g * .105); az2, po2 = np.degrees(np.arctan2(D[0], D[2])), np.degrees(np.arccos(np.clip(D[1], -1, 1))); L.append(MER + D * (Sb(D[None])[0] + h(az2, po2) + (.0 if abs(g) == 1 else .034)))
            X.append(L); Y_.append(g)
        X = np.array(X); U_, V = np.meshgrid((s + 1) / 2, (np.array(Y_) + 1) / 2); koy(u, X, t.uv('kbr', U_, V), MER)
    altin = [(0, '#6e4a18'), (.12, '#e9b95a'), (.3, '#c98e34'), (.5, '#f4d387'), (.7, '#c98e34'), (.88, '#e9b95a'), (1, '#6e4a18')]; U_, V_ = t.ag('kbr'); t.boya('kbr', gecis(altin, V_)); t.carp('kbr', .86 + .26 * t.gur('kbr', 50, 6, 3)); [percin(t, 'kbr', (U_ - q) * 3.0, (V_ - .5) * .22, .036, '#fff0c0', '#6a4414') for q in np.linspace(.06, .94, 13)]
    # alın bandı
    k.bant(u, 'ban', .115, .115, 56, .040, .018); V_, U_ = t.ag('ban'); V_ = np.clip((V_ / .6 - .12) / .76, 0, 1); t.boya('ban', gecis(altin, V_)); t.carp('ban', .86 + .24 * t.gur('ban', 6, 60, 3)); xx = U_ * 26; o = np.minimum(abs(V_ - .5 - .15 * np.sin(xx * PI)), abs(V_ - .5 + .15 * np.sin(xx * PI))); t.boya('ban', '#7a4e18', sm(.050, .030, o)); t.yuk('ban', -5 * sm(.06, .02, o)); [percin(t, 'ban', ((xx + .0) % 2 - 1) * .115, (V_ - .5) * .23, .040, '#fff0c0', '#6a4414')]; k.boru_kenar(u, 'bak', .026, 52, 6, .10); altin_b(t, 'bak'); k.ic_ag(u, 'ic', -.04, 40, (0, .10, .24)); ic_boya(t, 'ic', '#5a3a24')
    # burun siperi: alın bandından buruna yüzü izleyerek iner
    kb = Bas(kn, lambda az, po: 0 * po + .135 - .115 * sm(66, 82, po) + .035 * sm(94, 108, po)); po = np.linspace(63, 106, 10); g = np.linspace(-1, 1, 7); w = np.interp(po, [63, 80, 98, 106], [.15, .085, .125, .05]); X = np.array([[kb.F(np.degrees(gg * ww), p) + [0, 0, .035 * (1 - gg * gg)] for gg in g] for p, ww in zip(po, w)]); koyn = np.meshgrid(np.linspace(0, 1, 7), np.linspace(1, 0, 10)); iki_yuz(u, X, 'bur', 'ic', koyn, .035, ters=isdis2(X, np.array([0, .1, 0])))
    U_, V_ = t.ag('bur'); t.boya('bur', gecis(altin, U_)); t.carp('bur', .86 + .26 * t.gur('bur', 8, 20, 3)); [percin(t, 'bur', (U_ - .5) * .22, (V_ - q) * .5, .030, '#fff0c0', '#6a4414') for q in (.80, .45, .15)]
    # boynuzlar
    for sg in (1, -1):
        s0 = k.F(np.array(90. * sg), np.array(62.)); d = np.array([sg, 0, 0.]); Q = np.array([s0 - d * .10 + [0, -.02, 0], s0 + d * .10 + [0, .02, 0], s0 + d * .32 + [0, .14, .02], s0 + d * .46 + [0, .38, .05], s0 + d * .46 + [0, .66, .06], s0 + d * .34 + [0, .90, .02]]); i0 = len(u.p); u.boru(Q, lambda q: .215 * (1 - q) ** .72 + .012, 'boy', 14, 14, G)
        for q0, r in ((.10, .245), (.18, .222)): M = cr(Q, np.linspace(0, 1, 60)); c = M[int(q0 * 59)]; T = nr(M[int(q0 * 59) + 1] - c); e1 = nr(np.cross(T, [0, 0, 1.])); e2 = np.cross(T, e1); a_ = np.linspace(0, 2 * PI, 21); u.boru(c + (e1 * np.cos(a_)[:, None] + e2 * np.sin(a_)[:, None]) * r, .034, 'hal', 6, None, G, uc=False)
        isle(u, i0, 0, s0)
    U_, V_ = t.ag('boy'); t.boya('boy', gecis([(0, '#8a6a44'), (.18, '#cdb48a'), (.5, '#f2e6c8'), (.80, '#e4d2aa'), (1, '#5a4230')], V_)); r = np.sin(V_ * 70 + 3 * t.gur('boy', 4, 3, 2)); t.carp('boy', .93 + .08 * r * sm(.75, .3, V_)); t.yuk('boy', 3 * r * sm(.8, .3, V_)); t.carp('boy', .90 + .18 * t.gur('boy', 50, 5, 3)); altin_b(t, 'hal'); return bitirs(u, 0, .45)
def noel_sapka():
    """Noel Baba şapkası: kadife külah sola devrilir (raket sağda), tüylü kürk bant, yumuşak ponpon"""
    t = Tuval(tohum=113); t.bolge('koni', 0, 0, 512, 288).bolge('kur', 0, 288, 512, 416).bolge('pon', 0, 416, 128, 512).bolge('ic', 128, 416, 384, 480); u = Urun('noel_sapka', t); k = Bas(lambda az: .17 - .14 * (.5 - .5 * np.cos(np.radians(az))), lambda az, po: 0 * po + .075); uc = [(-.02, .66, -.05), (-.16, 1.16, -.12), (-.52, 1.44, -.20), (-.94, 1.30, -.24), (-1.18, .98, -.24)]; kir = [(.34, .05, .09, .6), (.47, .045, .10, 2.4), (.60, .05, .12, .2), (.74, .05, .12, 1.8)]
    X, C, a, T_ = _koni_ana(k, uc, lambda q: float(np.interp(q, [0, .15, .32, .5, .7, .88, 1], [1, 1.02, .88, .62, .36, .20, .12])), HN=26, K=40, kir=kir); A, V = np.meshgrid(a, 1 - T_); koy(u, X, t.uv('koni', A / (2 * PI) + .5, V), None, yon=X - C[:, None]); U_, V_ = t.ag('koni'); w = 1 - V_; aa = (U_ - .5) * 2 * PI
    t.boya('koni', gecis([(0, '#a80f1c'), (.35, '#d41f2b'), (.8, '#e6333a'), (1, '#c81c28')], w)); t.carp('koni', .84 + .32 * gurp(t, 'koni', 8, 10, 4, 2)); t.carp('koni', .94 + .12 * gurp(t, 'koni', 150, 90, 2, 5)); t.yuk('koni', 1.2 * gurp(t, 'koni', 150, 90, 2, 5))
    for m, g, b, f in kir: d = (w - m - .014 * np.sin(aa * 2 + f)) / g; t.carp('koni', 1 + .18 * np.exp(-(d - .3) ** 2 * 3) - .32 * np.exp(-(d + 1.1) ** 2 * 3)); t.yuk('koni', 5 * np.exp(-d * d * 2))
    d = abs(((U_ + .25) % 1) - .5) * 2 * PI * (1 - w * .85); t.carp('koni', 1 - .28 * sm(.018, .004, d)); t.dikis('koni', d - .035, w, '#7a0a14', .005, 60)
    # kürk bant: kabarık simit ve kısa tutamlar
    K = 64; b = np.linspace(-PI, PI, K + 1); P = k.nokta(b, 0.) + [0, .055, 0]; e = nr((P - MER) * [1, 0, 1]); g = np.random.default_rng(7); kb = np.r_[g.uniform(.0, .030, K), 0]; kb[-1] = kb[0]; X = []
    for q in np.linspace(-2.6, 2.6, 11): X.append(P + e * ((.045 + .105 * np.cos(q)) + kb * np.cos(q))[:, None] + np.array([0, 1., 0]) * ((.165 + kb) * np.sin(q))[:, None])
    X = np.array(X); A, V = np.meshgrid(b, np.linspace(0, 1, 11)); cc = P + e * .03; koy(u, X, t.uv('kur', A / (2 * PI) + .5, V), None, yon=X - cc)
    for i in range(150):
        j = g.random() * K; j0 = int(j); f = j - j0; q = -1.5 + 3.3 * ((i * .618) % 1); p = P[j0] * (1 - f) + P[j0 + 1] * f; ee = nr(e[j0] * (1 - f) + e[j0 + 1] * f); d = nr((ee * np.cos(q) + np.array([0, np.sin(q), 0])) * .55 + np.cross(ee, [0, 1., 0]) * g.choice([-1, 1]) * .5 - np.array([0, .45, 0]) + g.normal(size=3) * .25); s0 = p + ee * (.045 + .100 * np.cos(q)) + np.array([0, .155 * np.sin(q), 0]); yan = nr(np.cross(d, ee * np.cos(q) + np.array([0, np.sin(q), 0]))); r = np.linspace(0, 1, 3)[:, None]; Q = s0 + d * .095 * r + (np.array([0, -.035, 0]) + np.cross(d, yan) * .02) * r * r
        V, UU, T = tutam_ag(Q, np.tile(yan, (3, 1)), .062 * np.array([1, 1.05, .30]), .026 * np.array([.8, .9, .25])); T = T[:, ::-1] if hac(V, T) else T; u.ek(V, t.uv('kur', np.clip(j / K + (UU[:, 0] - .5) * .02, 0, 1), .30 + .5 * UU[:, 1]), T, G)
    n = gurp(t, 'kur', 110, 14, 3, 2); m = gurp(t, 'kur', 26, 7, 3, 4); t.boya('kur', gecis([(0, '#cfd4de'), (.45, '#f1f3f7'), (1, '#ffffff')], np.clip(.15 + .6 * n + .5 * m, 0, 1))); t.yuk('kur', 3 * n + 3 * m); k.ic_ag(u, 'ic', -.03, 40, (0, .10, .22)); ic_boya(t, 'ic', '#f0e6e0')
    c = C[-1] + np.array([-.05, -.16, 0]); i0 = len(u.p); _hav(u, t, 'pon', c, .20, 60, .30, .054, 5); isle(u, i0, 0, C[-1]); U_, V_ = t.ag('pon'); t.boya('pon', gecis([(0, '#ffffff'), (.6, '#f3f5f9'), (1, '#c3cad6')], V_)); f = t.gur('pon', 40, 6, 3); t.carp('pon', .88 + .20 * f); t.yuk('pon', 3 * f); return bitirs(u, 0, .10)
