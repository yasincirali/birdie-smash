# Dolap şapkaları 1: kepler, büyücü şapkaları, şövalye kaskı
from baslik import *
def _kep(id, ters):
    t = Tuval(tohum=81); t.bolge('kab', 0, 0, 512, 256).bolge('sip', 0, 256, 256, 400).bolge('alt', 256, 256, 512, 400).bolge('ter', 0, 400, 384, 448).bolge('dug', 384, 400, 432, 448).bolge('arm', 432, 384 + 16, 512, 480).bolge('ic', 0, 448, 256, 512).bolge('kay', 256, 464, 424, 512); u = Urun(id, t); yn = 180. if ters else 0.
    O = lambda az: abs((az - yn + 180) % 360 - 180)      # siperin ortasından açı
    kem = 25.
    def kenar(az): o = O(az); y = .17 - .14 * sm(35, 95, o) - .07 * sm(95, 175, o) if not ters else .10 - .02 * sm(20, 120, 180 - o) - .13 * sm(80, 170, 180 - o); a = 180 - o; return y + (.31 * np.sqrt(max(0, 1 - (a / kem) ** 2)) if a < kem else 0)
    def h(az, po): o = O(az); f = np.cos(np.radians(np.minimum(o, 90))) ** 1.5; pan = abs(np.sin(np.radians(3 * (az - yn)))) ** .7; return .062 + .125 * sm(96, 52, po) + f * .085 * sm(92, 62, po) * sm(8, 46, po) + .016 * pan * sm(4, 40, po) - .014
    k = Bas(kenar, h); q = np.linspace(-1, 1, 61); q = q + (.0 if not ters else -.10 * np.sin(2 * PI * q) / PI * 1.6); k.kabuk_ag(u, 'kab', ts=[0, .05, .14, .26, .38, .5, .62, .73, .83, .91, .97, 1], q=q)
    a, b, x, y, z = k.pik(t, 'kab'); az = dr(a); o = O(az); po = k.pr(a) * (1 - b); t.boya('kab', '#f4f4f4'); t.carp('kab', .90 + .10 * sm(-.1, .8, y) + .06 * (t.gur('kab', 9, 6, 4) - .5)); t.kumas('kab', 230, .05, 1.1); si = np.sin(np.radians(np.maximum(po, 1)))
    d = abs(((az - yn + 30) % 60) - 30) * PI / 180 * si; t.carp('kab', 1 - .34 * sm(.016, .004, d)); t.yuk('kab', -5 * sm(.02, .004, d))
    for e in (-1, 1): t.dikis('kab', d - .036, po / 90, '#ffffff', .006, 34); t.carp('kab', 1 - .10 * sm(.012, .004, abs(d - .036)))
    dl = np.hypot((abs(((az - yn) % 60) - 30)) * PI / 180 * si, np.radians(po - 40)); t.boya('kab', '#dcdcdc', sm(.052, .044, dl)); t.boya('kab', '#1c2130', sm(.026, .020, dl)); t.yuk('kab', 5 * sm(.055, .035, dl) - 7 * sm(.03, .018, dl))
    kd = (y - np.interp(az, k.az, [kenar(v) for v in k.az])); t.dikis('kab', kd - .045, a / (2 * PI), '#ffffff', .006, 60); t.dikis('kab', kd - .085, a / (2 * PI), '#ffffff', .006, 60)
    if ters: m = 180 - o; r = np.hypot(m / kem, (y - .10) / .33); t.yuk('kab', 3 * sm(1.25, 1.2, r)); t.dikis('kab', (r - 1.16) * .3, np.arctan2(y - .1, x) / PI, '#ffffff', .006, 22)
    n1 = len(u.p); X = siper(k, u, 'sip', 'alt', 62., .60, .06, .42, 0., 24, 6, yon=yn); ns = len(u.p)
    U_, V_ = t.ag('sip'); t.boya('sip', '#ececec'); t.kumas('sip', 120, .05, 1.); L = 1 - V_; ke = np.minimum(np.minimum(U_, 1 - U_) * 2.2, V_)
    for i in range(1, 8): t.dikis('sip', (ke - i * .10) * .5, U_, '#ffffff', .006, 34); t.carp('sip', 1 - .12 * sm(.03, .01, abs(ke - i * .10)))
    t.carp('sip', .78 + .24 * sm(0, .5, 1 - V_)); t.yuk('sip', 3 * sm(.05, .0, ke))
    # sıra: boyananlar önde
    u.p = u.p[:1] + [u.p[n1]] + u.p[1:n1] + u.p[n1 + 1:]; nb = 2
    t.boya('alt', '#3a4152'); t.kumas('alt', 110, .07, .9); t.carp('alt', .8 + .3 * t.ag('alt')[1])
    k.boru_kenar(u, 'ter', .017, 60, 5, .09, q=q); U2, V2 = t.ag('ter'); t.boya('ter', '#dfe2e8'); t.boya('ter', '#2c3344', sm(.42, .5, V2)); t.kumas('ter', 300, .06, .7)
    tp = k.nokta(0., 1.); u.kure(tp + [0, .012, 0], (.075, .042, .075), 'dug', 12, 6, G); t.boya('dug', '#f0f0f0'); t.kumas('dug', 20, .08, 1.); u.p.insert(nb, u.p.pop()); nb += 1; ic_boya(t, 'ic')
    if ters:   # ayar kayışı alında
        k2 = Bas(lambda az: .115, h); aa = np.radians(np.linspace(-kem - 5, kem + 5, 15)); k2.serit(u, 'kay', [(v, 0., 0.) for v in aa], .050, .016, -.004); u.p.insert(nb, u.p.pop()); nb += 1; X1, Y1 = t.ag('kay'); t.boya('kay', '#d9dbe2'); t.kumas('kay', 60, .08, 1.); lx = abs((Y1 * 9) % 1 - .5); t.boya('kay', '#8e95a5', sm(.20, .14, np.hypot((X1 - .5) * 2.2, lx * 1.2))); t.yuk('kay', -4 * sm(.22, .14, np.hypot((X1 - .5) * 2.2, lx * 1.2)))
    if not ters:   # önde tüy toplu arma
        arma(u, k, t, 'arm', 0., 60., .20); X_, Y_ = t.ag('arm'); X_, Y_ = X_ * 2 - 1, 1 - Y_ * 2; r = np.hypot(X_, Y_); t.boya('arm', '#1b2747'); t.kumas('arm', 34, .08, 1.); t.boya('arm', '#ffffff', sm(.90, .87, r) * sm(.76, .79, r)); m, e = tuy_top(X_, Y_ + .02, .62); t.boya('arm', '#ffffff', sm(.02, -.02, e)); t.boya('arm', '#e2413f', sm(.02, -.02, m)); t.yuk('arm', 5 * sm(.05, -.05, np.minimum(m, e)) + 4 * sm(.86, .82, r) * sm(.74, .80, r))
        for g in (-.16, 0, .16): t.boya('arm', '#8fa0bf', sm(.030, .012, abs(X_ - g * (1 + Y_ * .9))) * sm(.0, -.05, e) * (Y_ > -.12))
        t.boya('arm', '#8fa0bf', sm(.030, .012, abs(Y_ - .16)) * sm(.0, -.05, e))
    return bitirs(u, nb, .16)
def kep(): return _kep('kep', False)
def kep_ters(): return _kep('kep_ters', True)
# ---- büyücü şapkaları ----
def _koni_ana(k, uc, R, HN=22, K=40, kir=(), sars=0.):
    """başın ağzından büküle büküle tepeye: Q orta çizgi, kesit ağızdan daireye döner"""
    a = np.linspace(-PI, PI, K + 1); T_ = np.linspace(0, 1, HN); A0 = k.nokta(a, 0.); y0 = A0[:, 1].mean(); c0 = np.array([0, y0, A0[:, 2].mean()]); r0 = A0 - c0; C = cr(np.array([c0] + list(uc), float), T_); D = nr(np.gradient(C, axis=0)); x0 = np.array([1., 0, 0]); X = []
    for i, tt in enumerate(T_):
        y = D[i]; xx = nr(x0 - y * x0.dot(y)); zz = np.cross(xx, y); g = sm(0, .45, tt); q = R(tt) * (1 + sum(b * np.exp(-((tt - m) / w) ** 2) * (1 + .5 * np.sin(a * 2 + f)) for m, w, b, f in kir)); o = np.hypot(r0[:, 0], r0[:, 2]); L = (o * (1 - g) + o.mean() * g) * q
        X.append(C[i] + xx * (np.sin(a) * L)[:, None] + zz * (np.cos(a) * L)[:, None] + y * (r0[:, 1] * (1 - sm(0, .35, tt)))[:, None])
    return np.array(X), C, a, T_
def _yildizlar(t, yer, x, y, liste, c='#ffd75e', k='#a9701a'):   # (u, v, yarıçap, tür, dönme); x, y parça birimi
    for (cx, cy, r, tur, dn) in liste:
        X, Y = x - cx, y - cy; d = yildiz(X, Y, r, .46, 5, dn) if tur == 0 else np.maximum(np.hypot(X, Y) - r, -(np.hypot(X - r * .42, Y - r * .1) - r * .80)) if tur == 1 else np.hypot(X, Y) - r
        t.boya(yer, k, sm(.020, .010, d)); t.boya(yer, c, sm(.002, -.006, d)); t.yuk(yer, 4 * sm(.012, -.02, d) + 1.2 * np.sin((X + Y) * 300) * sm(0, -.01, d)); t.boya(yer, '#fff3bf', .6 * sm(-.01, -.03, d) * sm(.02, -.05, X + Y))
def _buyucu(id, tohum, ana, ic, kemer, uc, kir, kenar_r, yildizlar, toka, boya2=None, sark=.10, sag=.27, dal=(.05, 3, .4), kir2=None, biye=None):
    t = Tuval(tohum=tohum); t.bolge('koni', 0, 0, 512, 288).bolge('ken', 0, 288, 320, 512).bolge('alt', 320, 288, 512, 416).bolge('kem', 320, 416, 512, 464).bolge('tok', 320, 464, 368, 512).bolge('biy', 368, 464, 512, 512); u = Urun(id, t)
    k = Bas(lambda az: .19 - .14 * (.5 - .5 * np.cos(np.radians(az))), lambda az, po: 0 * po + .075); X, C, a, T_ = _koni_ana(k, uc, lambda q: (1 - q) ** 1.12 * .985 + .012 + .06 * np.sin(PI * min(1, q * 2.6)) * (1 - q), kir=kir)
    X[0] = k.nokta(a, 0.) - [0, .012, 0]      # külahın ağzı siperin ağzına oturur: önde beşte bir parmak aralık kalıyor, kelde ve maskotta başın rengi görünüyordu (2026-12-23)
    A, V = np.meshgrid(a, 1 - T_); koy(u, X, t.uv('koni', A / (2 * PI) + .5, V), None, yon=X - C[:, None])
    U_, V_ = t.ag('koni'); w = 1 - V_; aa = (U_ - .5) * 2 * PI; t.boya('koni', gecis(ana, w)); n = gurp(t, 'koni', 7, 9, 4, 2); t.carp('koni', .86 + .28 * n); t.kumas('koni', 170, .05, .9)
    for m, g, b, f in kir: d = (w - m - .012 * np.sin(aa * 2 + f)) / g; t.carp('koni', 1 + .16 * np.exp(-(d - .3) ** 2 * 3) - .30 * np.exp(-(d + 1.1) ** 2 * 3)); t.yuk('koni', 5 * np.exp(-d * d * 2))
    yo = aa * (1 - w) * .92; yk = w * 2.25; _yildizlar(t, 'koni', yo, yk, yildizlar)
    # kenar: dalgalı geniş siper; raket tarafı (figürün sağı, +x) yukarı kalkar
    K = 56; b = np.linspace(-PI, PI, K + 1); I = k.nokta(b, 0.); o = np.hypot(I[:, 0], I[:, 2]); Rk = kenar_r(b); Y = []; e = np.stack([I[:, 0], 0 * o, I[:, 2]], -1) / o[:, None]
    for q in (0, .18, .4, .65, .85, 1.): Y.append(I + e * ((Rk - o) * q)[:, None] + np.array([0, 1., 0]) * ((-sark * q ** 1.2 + .03 * np.sin(PI * q) + dal[0] * q * np.sin(dal[1] * b + dal[2]) + sag * q ** 1.6 * sm(.1, 1, np.sin(b)))[:, None]))
    Y = np.array(Y); uv = np.meshgrid(b / (2 * PI) + .5, [1, .82, .6, .35, .15, 0]); iki_yuz(u, Y, 'ken', 'alt', uv, .035); P = Y[-1] - [0, .018, 0]; kurdele(u, 'biy', P + e * .004, e, .030, .016, 1.)
    U_, V_ = t.ag('ken'); t.boya('ken', gecis([(0, ana[1][1]), (.7, ana[0][1]), (1, ana[0][1])], V_)); t.carp('ken', (.84 + .3 * gurp(t, 'ken', 9, 5, 4, 4)) * (1 - .35 * sm(.80, 1, V_))); t.kumas('ken', 150, .05, .9); ic_boya(t, 'alt', ic, 90)
    for q in (.16, .22): t.dikis('ken', (V_ - q) * .5, U_, biye or '#ffd75e', .005, 90)
    U_, V_ = t.ag('biy'); t.boya('biy', biye or '#e8b23e'); t.carp('biy', .8 + .3 * abs(np.sin(V_ * PI * 40))); t.yuk('biy', 2 * abs(np.sin(V_ * PI * 40)))
    # kemer ve toka
    k3 = Bas(lambda az: .19 - .14 * (.5 - .5 * np.cos(np.radians(az))) + .10, lambda az, po: 0 * po + .03); Q = X[:4]; L = np.linalg.norm(Q[:, K // 4] - Q[0, K // 4], axis=1) if False else None; yk_ = np.array([.030, .055, .16, .185]); P = []
    for h_, d_ in ((.02, .012), (.035, .030), (.10, .034), (.165, .030), (.18, .012)): i = np.interp(h_, [0, (X[2] - X[0])[:, 1].mean()], [0, 2]); j = int(min(i, 1)); f = i - j; S_ = X[j] * (1 - f) + X[j + 1] * f; P.append(S_ + nr((S_ - C[0]) * [1, 0, 1]) * d_)
    P = np.array(P); A, V = np.meshgrid(a, np.linspace(1, 0, 5)); koy(u, P, t.uv('kem', A / (2 * PI) + .5, V), None, yon=np.tile(nr((P[2] - C[0]) * [1, 0, 1]), (5, 1, 1))); deri_boya(t, 'kem', *kemer)
    c = P[2][len(a) // 2]; n = nr(np.cross(P[2][len(a) // 2 + 1] - P[2][len(a) // 2 - 1], P[3][len(a) // 2] - P[1][len(a) // 2])); n = n if n[2] > 0 else -n; toka(u, t, c, n); return bitirs(u, 0, .18)
def _toka_yildiz(u, t, c, n):
    u.disk(c + n * .010, n, .175, .040, 'tok', K=20, bombe=.5, w=G, sekil=lambda q: 1. if abs((q / (2 * PI) * 5 + .5) % 1 - .5) < .02 else .50 + .50 * (abs(1 - 2 * ((q / (2 * PI) * 5) % 1))) ** 1.15); X, Y = t.ag('tok'); X, Y = X * 2 - 1, Y * 2 - 1; q = np.hypot(X, Y); t.boya('tok', gecis([(0, '#fff2b8'), (.5, '#f3c04a'), (1, '#b87818')], q)); t.carp('tok', .9 + .2 * sm(.2, -.4, X + Y))
def buyucu():
    """Büyücü şapkası: mor keçe, altın yıldız ve ay işlemesi, uçta kıvrılan külah"""
    st = [(.0, .60, .10, 0, .2), (-.52, .48, .085, 1, 0), (.50, .82, .075, 0, .5), (-.28, .98, .070, 0, -.3), (.22, 1.22, .085, 1, 0), (-.12, 1.52, .055, 0, .4), (1.05, .52, .09, 0, 0), (-1.10, .66, .095, 0, .3), (1.55, .84, .08, 1, 0), (-1.6, .46, .07, 0, .1), (2.2, .55, .10, 0, .2), (-2.2, .80, .08, 0, -.2), (.95, 1.10, .055, 0, .6), (-.85, 1.18, .06, 1, 0), (2.5, .30, .05, 2, 0), (.28, .42, .022, 2, 0), (-.26, .72, .022, 2, 0), (.62, .55, .02, 2, 0), (.0, 1.0, .02, 2, 0)]
    return _buyucu('buyucu', 82, [(0, '#5a35a8'), (.45, '#6c43c2'), (1, '#8a62dd')], '#33205f', ('#d9a431', '#fff0b8'), [(.0, .95, -.06), (-.03, 1.55, -.14), (-.10, 2.02, -.42), (-.22, 2.12, -.86), (-.30, 1.86, -1.10)], [(.34, .05, .10, .4), (.47, .045, .13, 2.2), (.60, .05, .12, 4.)], lambda b: 1.54 - .22 * sm(.1, .9, np.sin(b)) - .10 * abs(np.cos(b)), st, _toka_yildiz)
# ---- şövalye ----
def sovalye():
    """Şövalye kaskı: çelik kubbe, kalkık vizör, yanaklık, altın biye; sorguç forma renginde"""
    t = Tuval(tohum=83); t.bolge('kab', 0, 0, 512, 208).bolge('viz', 0, 208, 256, 336).bolge('alt', 0, 208 + 128, 256, 336 + 48).bolge('sor', 256, 208, 384, 400).bolge('ic', 0, 384, 256, 448).bolge('bak', 0, 448, 256, 480).bolge('men', 384, 208, 512, 336).bolge('ko', 256, 400, 512, 448).bolge('dv', 0, 480, 256, 512).bolge('al2', 256, 448, 512, 512); u = Urun('sovalye', t)
    def kenar(az): a = abs(az); return .20 - .04 * (a / 50) ** 2 - .94 * sm(46, 66, a) + .06 * sm(80, 130, a) + .02 * sm(150, 180, a)
    def h(az, po): a = abs(az); return .105 + .13 * np.exp(-((a - 92) / 26) ** 2) * sm(74, 100, po) + .05 * sm(60, 15, po) + .055 * np.exp(-(az * np.sin(np.radians(np.maximum(po, 2))) / 5.) ** 2) * sm(88, 60, po) * 1 + .10 * sm(100, 126, po) * sm(100, 140, a)
    k = Bas(kenar, h); q = np.linspace(-1, 1, 65); g = np.linspace(-1, 1, 65); q = np.interp(g, [-1, -.62, -.30, -.18, .18, .30, .62, 1], [-1, -.55, -.38, -.24, .24, .38, .55, 1]); i0 = len(u.p); k.kabuk_ag(u, 'kab', ts=[0, .03, .10, .20, .32, .45, .58, .70, .81, .90, .96, 1], q=q)
    a, b, x, y, z = metal(t, 'kab', k); az = dr(a); po = k.pr(a) * (1 - b); si = np.sin(np.radians(np.maximum(po, 2)))
    d = np.abs(np.abs(az) - 90) * PI / 180 * si; e = np.where(po < 72, d, 9); t.carp('kab', 1 - .5 * sm(.012, .003, e)); t.yuk('kab', -4 * sm(.016, .004, e))                 # yan ek yeri
    for p in np.arange(8, 72, 9.): percin(t, 'kab', (abs(az) - 97) * PI / 180 * si, np.radians(po - p), .022)
    yy = np.interp(az, k.az, [kenar(v) for v in k.az]); al = sm(.105, .095, po * 0 + b * np.radians(k.pr(a))); t.boya('kab', gecis([(0, '#fff0b0'), (.4, '#eeb944'), (1, '#9a6415')], np.clip(b * np.radians(k.pr(a)) / .1, 0, 1)), al, al * 5); [percin(t, 'kab', (((a * 9 / PI) % 1) - .5) * PI / 9 * si, (b * np.radians(k.pr(a)) - .055), .020, '#fff3c0', '#7a4c10')]
    # yanak delikleri
    for sx in (-1, 1):
        for i in range(3):
            for j in range(3): dd = np.hypot((az * sx - 72 - i * 5.5) * PI / 180 * si, y + .42 + j * .10); t.boya('kab', '#1a1e28', sm(.028, .020, dd)); t.yuk('kab', -5 * sm(.034, .018, dd))
    k.boru_kenar(u, 'bak', .030, 64, 6, .10, q=q); altin_b(t, 'bak'); k.ic_ag(u, 'ic', -.04, 64, (0, .10, .26), q=q); ic_boya(t, 'ic', '#5a2230')
    # menteşe
    for sx in (-1, 1):
        A_, p = np.radians(sx * 88.), 1 - 76 / k.pr(np.radians(sx * 88.)); c, n = k.nokta(A_, p), k.nor(A_, p); u.disk(c + n * .10, n, .17, .06, 'men', K=20, bombe=.4, w=G)
        u.boru([c - n * .02, c + n * .10], .13, 'dv', 12, 2, G, uc=False)
    X, Y = t.ag('men'); X, Y = X * 2 - 1, Y * 2 - 1; r = np.hypot(X, Y); t.boya('men', gecis([(0, '#ffe9a0'), (.55, '#e0a838'), (1, '#8a5a14')], r)); f = np.cos(np.arctan2(Y, X) * 8); t.carp('men', 1 - .18 * (f > 0) * sm(.35, .4, r) * sm(.85, .8, r)); t.boya('men', '#b9c3d1', sm(.36, .33, r)); t.boya('men', '#5b6474', sm(.07, .05, abs(Y)) * sm(.26, .24, abs(X)) * sm(.33, .3, r)); t.yuk('men', 4 * sm(.40, .30, r) + 3 * f * sm(.35, .4, r) * sm(.9, .8, r)); altin_b(t, 'dv')
    # kalkık vizör: alnın üstünde öne çıkan plaka
    kv = Bas(lambda az: .30, lambda az, po: .20 + .13 * np.exp(-(az / 26) ** 2) * np.exp(-((po - 44) / 17) ** 2) + 0 * po); q2 = np.linspace(-1, 1, 33); P_ = [18, 21, 30, 40, 50, 58, 62]; A_, p = np.meshgrid(q2 * 86, P_); en = 1 - .0 * abs(q2); mid = 47.; dar = 1 - .62 * sm(.35, 1, abs(q2)); po2 = (74 - 34 * sm(1, .2, abs(q2))) + (p - 40) * dar
    Xv = kv.F(A_, po2); iki_yuz(u, Xv, 'viz', 'alt', np.meshgrid((q2 + 1) / 2, np.linspace(0, 1, len(P_))), .035, ters=True); m_ = u.p[-3 if len(u.p) else 0]
    U_, V_ = t.ag('viz'); t.boya('viz', gecis([(0, '#c9d2dd'), (.28, '#eef3f8'), (.5, '#a3aebd'), (.62, '#6b7585'), (.8, '#a9b4c3'), (1, '#dde4ec')], V_)); t.carp('viz', .92 + .16 * t.gur('viz', 90, 10, 3)); s_ = abs(U_ - .5)
    for v0 in (.40, .56): yt = sm(.030, .020, np.maximum(abs(V_ - v0) * 1.0 - .012, s_ - .17)) ; yt = sm(.012, .0, np.maximum(abs(V_ - v0) - .035, s_ - .17)); t.boya('viz', '#171b25', yt); t.yuk('viz', -7 * yt)
    for i in range(-5, 6):
        for v0 in (.74, .84): dd = np.hypot((U_ - .5 - i * .035 - (.0175 if v0 > .8 else 0)) * 2.2, V_ - v0); t.boya('viz', '#1a1e28', sm(.030, .020, dd)); t.yuk('viz', -5 * sm(.036, .02, dd))
    ke = np.minimum(np.minimum(V_, 1 - V_), np.minimum(U_, 1 - U_) * 2.4); t.boya('viz', gecis([(0, '#fff0b0'), (.5, '#e6b040'), (1, '#9a6415')], np.clip(ke / .075, 0, 1)), sm(.078, .070, ke), 4 * sm(.08, .06, ke)); ic_boya(t, 'alt', '#59616f', 40)
    # sorguç: tepeden arkaya dökülen tüyler, forma renginde
    nb0 = len(u.p); r_ = np.random.default_rng(5)
    for i in range(13):
        f = (i - 6) / 6; g_ = np.linspace(0, 1, 9); L = 1. - .22 * abs(f); Q = cr(np.array([(0, .93, -.10), (f * .13, 1.34 - .10 * abs(f), -.16 - .07 * (i % 2)), (f * .40, 1.46 - .26 * abs(f) + .07 * (i % 2), -.70), (f * .56, .98 - .20 * abs(f) + .06 * (i % 2), -1.30 * L - .06), (f * .52, .40 - .10 * abs(f) + .10 * (i % 3), -1.46 * L)]), g_); W_ = (.02 + .165 * np.sin(PI * np.clip(g_ * .80 + .05, 0, 1)) ** .7) * sm(1.04, .80, g_); V_, U_, T_ = tutam_ag(Q, np.tile([1., .25 * f, 0], (9, 1)), W_, .055 * np.sin(PI * np.clip(g_ * .9 + .08, 0, 1)) + .008); u.ek(V_, t.uv('sor', (U_[:, 0] * .92 + .04) / 2 + .5 * (i % 2), 1 - U_[:, 1]), T_, G)
    for p in u.p[nb0:]: p['T'] = p['T'][:, ::-1] if hac(p['V'], p['T']) else p['T']
    sr = u.p[nb0:]; del u.p[nb0:]; u.p[:0] = sr; nb = len(sr)
    X, Y = t.ag('sor'); xx = (X * 2) % 1 - .5; t.boya('sor', gecis([(0, '#ffffff'), (.6, '#f1f1f1'), (1, '#c9c9c9')], Y)); br = np.sin((Y * 26 - abs(xx) * 22) * 2.2 + t.gur('sor', 5, 12, 3) * 5); t.carp('sor', (.93 + .07 * br) * (1 - .25 * sm(.10, .0, abs(xx)) * 0) * (1 - .30 * sm(.36, .5, abs(xx)))); t.boya('sor', '#ffffff', sm(.035, .015, abs(xx))); t.yuk('sor', 1.2 * br + 4 * sm(.05, .01, abs(xx)))
    u.boru([(0, .84, -.10), (0, 1.02, -.12)], lambda q: .105 - .035 * q, 'ko', 14, 4, G); altin_b(t, 'ko'); altin_b(t, 'al2'); return bitirs(u, nb, .55)
