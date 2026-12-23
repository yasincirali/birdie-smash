# Bel eşyaları: sırt çerçevesinde, leğen kemiğine bağlı; gövde tablosuyla her bedene uyar (Aksesuar.Bel → SirtAg)
from kalip import *
from tuval import *
from pelerin import gauss, mucevher
from esya import deri_boya, donel
import beden
P_ = 'pelvis'; YB = -.60
def cizgi(y, K):   # y yüksekliğinde gövde çevresi: konum ve dışa yön (K+1, kapalı)
    a = np.linspace(-180, 180, K + 1); po = np.linspace(80, 154, 220); P = np.stack([yuz(np.full(220, x), po, 0) for x in a]); i = abs(P[..., 1] - y).argmin(1); Q = P[np.arange(K + 1), i]; Q[:, 1] = y; Q[-1] = Q[0]; c = np.array([0, y, (Q[:, 2].max() + Q[:, 2].min()) / 2]); return Q, nr((Q - c) * [1, 0, 1.15])
def serit(s, yer, prof, K=48, us=1, uf=0., y=YB, kalin=0., wbel=0.):
    """prof [(dışa, yukarı)]: gövdeyi saran kuşak kesiti"""
    Q, D = cizgi(y, K); pr = np.array(prof, float); X = Q[None] + D[None] * pr[:, None, :1] + np.array([0, 1., 0]) * pr[:, None, 1:]; v = np.r_[0, np.cumsum(np.hypot(*np.diff(pr, axis=0).T))]; v /= v[-1]; a, b = np.meshgrid(np.linspace(0, 1, K + 1) * us + uf, v); s.yuzey(X, s.t.uv(yer, a, b), P_, kalin, ters=isdis(X)); return X
def _sort(L=[]):   # Sprint'in boşta duruşunda kalça ve uyluk köşeleri (sırt çerçevesi): etek bunların önünde kalır
    if not L:
        m = beden.model('oyuncak'); G = [a for a in beden.beden_parca(m) if not a.endswith(('__bant', '__bilek'))]; X = [(beden.yerel('oyuncak', beden.poz(m, a, m.idle)), beden._agirlik(m, a, lambda b: 'thigh' in b or 'pelvis' in b or 'spine_01' in b)) for a in G]; L.append(np.concatenate([x[w > .5] for x, w in X]))
    return L[0]
def bacakla(s, i0, tam, ust, alt, orta=.10):   # i0'dan sonraki parçaların ucu uyluğu izler: koşu ve hamlede bacak eteğin içinden çıkmaz (tür 3)
    s.bacak = True; n = len(KEMIK)
    for p in s.p[i0:]:
        V = p['V']; g = tam * sm(ust, alt, V[:, 1]); sag = sm(-orta, orta, V[:, 0]); W = np.zeros((len(V), n + 2)); W[:, KEMIK.index(P_)] = 1 - g; W[:, n] = g * (1 - sag); W[:, n + 1] = g * sag; p['W'] = W
    return s
def tutu():
    t = Tuval(tohum=51); t.bolge('tul', 0, 0, 512, 256).bolge('tul2', 0, 256, 512, 384).bolge('kemer', 0, 384, 512, 448).bolge('tas', 0, 448, 64, 512); s = Urun('tutu', t)
    for yer, c in (('tul', [(0, '#ff5fa2'), (.35, '#ff8fc0'), (.8, '#ffc2de'), (1, '#ffe6f2')]), ('tul2', [(0, '#e0468c'), (1, '#ff9cc8')])):
        u, v = t.ag(yer); t.boya(yer, gecis(c, v)); k = np.sin(u * 2 * np.pi * 44 + 1.2 * np.sin(v * 5)); t.carp(yer, 1 + .10 * k); t.yuk(yer, 3 * k); a, b = (u * 220) % 1, (v * 110) % 1; t.carp(yer, .95 + .07 * sm(.10, .22, np.minimum(abs(a - .5), abs(b - .5)))); t.boya(yer, '#ffffff', .8 * sm(.05, .03, np.hypot(((u * 26 + .5 * np.floor(v * 5)) % 1) - .5, (((v * 5) % 1) - .5) * .7)) * sm(.3, .5, v)); t.boya(yer, '#ffffff', .7 * sm(.03, .015, 1 - v))
    u, v = t.ag('kemer'); t.boya('kemer', gecis([(0, '#ff9cc8'), (.3, '#ffd0e6'), (.6, '#f0559a'), (1, '#c93578')], v)); t.carp('kemer', .95 + .08 * np.sin(v * 90)); mucevher(t, 'tas', '#ffffff', '#bfe6ff', '#7fb6ea') if False else t.boya('tas', gecis([(0, '#ffffff'), (.5, '#ffe08a'), (1, '#d79a2a')], t.ag('tas')[1]))
    K = 104; Q, D = cizgi(YB, K); a = np.linspace(0, 2 * np.pi, K + 1); r = np.random.default_rng(2)
    for i, (yer, d1, y0, y1, n, g, f) in enumerate((('tul2', .20, -.060, -.175, 15, .026, .4), ('tul', .275, -.050, -.115, 16, .030, 1.3), ('tul', .315, -.040, -.055, 17, .028, 2.1))):
        q = np.linspace(0, 1, 5)[:, None]; dal = np.sin(n * a + f) + .35 * np.sin((2 * n + 1) * a + 2 * f); uc = 1 + .05 * np.sin(5 * a + f) + .035 * np.sign(np.sin(n * a)) * abs(np.sin(n * a)) ** .5; X = Q[None] + D[None] * ((.022 + d1 * q ** .85) * uc[None])[..., None] + np.array([0, 1., 0]) * (y0 + (y1 - y0) * q ** 1.5 + .05 * np.sin(np.pi * q) * (.4 + .3 * i) + g * q ** 1.2 * dal[None])[..., None]; X[:, -1] = X[:, 0]; u_, v_ = np.meshgrid(np.linspace(0, 1, K + 1), q[:, 0]); V = X.reshape(-1, 3); T = izgara(5, K + 1); n_ = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]).sum(0)[1]; T = T if n_ > 0 else T[:, ::-1]; s.ek(V, t.uv(yer, u_, v_), T, P_); s.ek(V - normal(V, T) * .004, t.uv(yer, u_, v_), T[:, ::-1], P_)
    bacakla(s, 0, .55, YB - .03, YB - .17); serit(s, 'kemer', [(.006, -.045), (.030, -.040), (.034, 0), (.030, .042), (.004, .046)], 56); k = Q[K // 2] + D[K // 2] * .055
    for sg in (-1, 1): s.boru([k, k + [sg * .055, .040, .012], k + [sg * .115, .020, .0], k + [sg * .10, -.030, .0], k], lambda q: .022 + .014 * np.sin(np.pi * q), 'kemer', 7, 13, P_, yassi=.4); s.boru([k, k + [sg * .035, -.06, .02], k + [sg * .06, -.115, .035]], lambda q: .018 + .010 * q, 'kemer', 6, 5, P_, yassi=.3)
    s.kure(k + [0, 0, .015], (.024, .024, .020), 'tas', 10, 7, P_); return s
def yaprak_etek():
    t = Tuval(tohum=52); t.bolge('y0', 0, 0, 160, 256).bolge('y1', 160, 0, 320, 256).bolge('y2', 320, 0, 480, 256).bolge('dal', 0, 256, 512, 320).bolge('cicek', 0, 320, 128, 448).bolge('orta', 128, 320, 192, 384).bolge('bos', 192, 320, 512, 512); s = Urun('yaprak_etek', t)
    for yer, c in (('y0', ['#1f6b34', '#2f9a48', '#6cc75a']), ('y1', ['#2a7a34', '#4cae42', '#a4da5e']), ('y2', ['#17583a', '#23855a', '#4fc08a'])):
        u, v = t.ag(yer); x = abs(u - .5) * 2; t.boya(yer, gecis([(0, c[0]), (.5, c[1]), (1, c[2])], v)); t.carp(yer, .9 + .18 * t.gur(yer, 6, 10, 4)); d = abs(((v * 7 - x * 1.6) % 1) - .5) * (1 / 7); t.boya(yer, c[2], .75 * sm(.012, .004, d) * sm(.95, .8, x)); t.yuk(yer, 4 * sm(.03, .0, d)); t.boya(yer, '#e4f2a8', .85 * sm(.055, .025, x)); t.yuk(yer, 6 * sm(.10, .0, x)); t.carp(yer, 1 - .25 * sm(.85, 1, x))
    u, v = t.ag('dal'); t.boya('dal', gecis([(0, '#8a5a2e'), (.5, '#b07a42'), (1, '#5e3a1c')], v)); k = np.sin((u * 36 + v * 2) * 6.283); t.carp('dal', .85 + .2 * k); t.yuk('dal', 4 * k); u, v = t.ag('cicek'); t.boya('cicek', gecis([(0, '#fff0a8'), (.3, '#ff8fc0'), (1, '#e8488e')], v)); t.carp('cicek', .92 + .1 * np.sin(u * 60)); t.boya('orta', '#ffd23a'); t.carp('orta', .85 + .2 * t.gur('orta', 14, 14, 2)); r = np.random.default_rng(5); K = 240; Q, D = cizgi(YB, K)
    # Yapraklar çevre uzunluğuna eşit dağılır (açıya göre dağılınca ön yarı seyrekti) ve her yükseklikte şortun dış çizgisinin önünde kalır.
    cev = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Q, axis=0), axis=1))]; cev /= cev[-1]; YY = np.arange(-.60, -.961, -.03); SO = _sort()
    def onde(X, j0, d, h):   # j0 ± 9 dilimde şortun en dış noktası
        e = np.cross([0, 1., 0], d); so = SO - Q[j0]; a, b = so @ d, so @ e; so = (abs(b) < .075) & (a > -.2); z = np.array([max(a[so & (abs(SO[:, 1] - y) < .035)], default=0) for y in YY]); z = np.maximum.accumulate(z); g = np.interp(-X[..., 1], -YY, z) + h; o = ((X - Q[j0]) * d).sum(-1); return X + np.maximum(g - o, 0)[..., None] * d
    for kat, (n, L, en, d0, d1, y0) in enumerate(((27, .30, .064, .010, .115, -.010), (26, .25, .062, .026, .130, .004), (25, .185, .058, .040, .125, .020))):
        for i in range(n):
            j = np.interp(((i + .5 * (kat % 2) + .12 * (r.random() - .5)) / n) % 1, cev, np.arange(K + 1)); j0 = int(j) % K; p, d = Q[j0], D[j0]; yan = np.cross([0, 1., 0], d); l = L * (.9 + .2 * r.random()); eg = .16 * (r.random() - .5); q = np.array([0, .22, .5, .78, 1]); M = p + d * (d0 + (d1 - d0) * q[:, None] ** .9 + .03 * np.sin(np.pi * q[:, None])) + yan * (eg * l * q[:, None]) + np.array([0, 1., 0]) * (y0 - l * q[:, None] ** 1.05); e = en * np.interp(q, [0, .15, .45, .75, 1], [.45, .85, 1, .66, .03]); x = np.array([-1., 0, 1]); nn = nr(d + [0, .5, 0]); X = M[:, None] + (yan[None, None] * (e[:, None] * x)[..., None]) - nn * (.022 * x[None, :] ** 2 * (e / en)[:, None])[..., None]; X = onde(X, j0, nr(d * [1, 0, 1]), .020 + .014 * kat + .012 * q[:, None]); Uv = t.uv('y%d' % ((i + kat) % 3), np.tile(x * .5 + .5, (5, 1)), np.tile(q[:, None], (1, 3))); V = X.reshape(-1, 3); T = izgara(5, 3); T = T[:, ::-1] if isdis(X) else T; s.ek(V, Uv, T, P_); s.ek(V - normal(V, T) * .004, Uv, T[:, ::-1], P_)
    a = np.linspace(0, 1, 73); Q2, D2 = cizgi(YB, 72)
    for f in (0, np.pi): M = Q2 + D2 * (.052 + .013 * np.cos(a * 2 * np.pi * 15 + f))[:, None] + np.array([0, 1., 0]) * (.032 + .016 * np.sin(a * 2 * np.pi * 15 + f))[:, None]; s.boru(M, .016, 'dal', 6, w=P_, us=1, vs=1, uc=False)
    for az, b in ((8, 1.), (-24, .62), (36, .55)):
        j = int(round((az + 180) / 360 * K)); p = Q[j] + D[j] * .075 + [0, .035, 0]; n = nr(D[j] + [0, .25, 0]); x = nr(np.cross([0, 1, 0], n)); y = np.cross(n, x)
        for i in range(5):
            g = 2 * np.pi * i / 5 + .3; d = x * np.sin(g) + y * np.cos(g); w = x * np.cos(g) - y * np.sin(g); q = np.linspace(0, 1, 5); e = .036 * b * np.array([.35, .9, 1.1, .9, .35]); X = p[None, None] + (d * (.075 * b * q)[:, None] + n * (.026 * b * np.sin(q * 2.4))[:, None])[:, None] + (e[:, None] * np.linspace(-1, 1, 3))[..., None] * w; s.yuzey(X, t.uv('cicek', np.tile(np.linspace(0, 1, 3), (5, 1)), np.tile(q[:, None], (1, 3))), P_, .004, ters=isdis2(X, p - n))
        s.kure(p + n * .012 * b, (.020 * b,) * 3, 'orta', 10, 7, P_)
    return bacakla(s, 0, .85, YB - .02, YB - .24)
def ejderha_kuyruk():
    t = Tuval(tohum=53); t.bolge('pul', 0, 0, 512, 320).bolge('karin', 0, 320, 512, 384).bolge('diken', 0, 384, 128, 448).bolge('kayis', 128, 384, 512, 440).bolge('toka', 0, 448, 64, 512); s = Urun('ejderha_kuyruk', t); u, v = t.ag('pul'); x, y = u * 16, v * 22; x = x + .5 * (np.floor(y) % 2); fx, fy = (x % 1) - .5, y % 1; h = np.hypot(fx, fy * .85); ka = abs(u - .5) * 2; t.boya('pul', gecis([(0, '#1f6b3a'), (.45, '#2f9a4c'), (.8, '#8cc85a'), (1, '#e8d58a')], np.clip(1 - ka, 0, 1) if False else np.clip(ka * 1.05, 0, 1))); t.carp('pul', .72 + .42 * sm(.62, .20, h)); t.yuk('pul', 7 * sm(.62, .1, h)); t.boya('pul', '#c9f08a', .5 * sm(.07, .02, abs(h - .47)) * sm(.6, .3, ka)); t.carp('pul', .92 + .16 * t.gur('pul', 8, 8, 3))
    u, v = t.ag('karin'); t.boya('karin', '#e8c878'); t.boya('diken', gecis([(0, '#d8622a'), (.6, '#f2a03a'), (1, '#ffe9a8')], t.ag('diken')[1])); deri_boya(t, 'kayis', '#5a3a22', '#e8c878'); altin(t, 'toka')
    # kuyruk: sırtın altından arkaya, sonra yukarı kıvrılır (bacakları örtmesin)
    kok = np.array([0, -.66, -.36]); C = np.array([kok, kok + [.0, -.05, -.16], kok + [.03, -.05, -.34], kok + [.09, .05, -.50], kok + [.13, .20, -.56], kok + [.10, .33, -.53], kok + [.03, .39, -.46]]); HN, Kk = 30, 14; q = np.linspace(0, 1, HN); M = cr(C, q); Tn = nr(np.gradient(M, axis=0)); up0 = np.array([0, 1., 0]); N = np.zeros((HN, 3)); N[0] = nr(up0 - Tn[0] * up0.dot(Tn[0]))
    for i in range(1, HN): N[i] = nr(N[i - 1] - Tn[i] * N[i - 1].dot(Tn[i]))
    Bn = np.cross(Tn, N); r = .135 * (1 - q) ** .75 + .018; a = np.linspace(0, 2 * np.pi, Kk + 1); X = M[:, None] + (N[:, None] * np.cos(a)[None, :, None] * .95 + Bn[:, None] * np.sin(a)[None, :, None]) * r[:, None, None]; V = X.reshape(-1, 3); T = izgara(HN, Kk + 1); T = T if not hac(V, T) else T[:, ::-1]; m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); mer = np.repeat(M, Kk + 1, 0)[T].mean(1); T = T if (m * (V[T].mean(1) - mer)).sum() > 0 else T[:, ::-1]
    def ag(p, k): W = np.zeros((p, len(KEMIK) + 2)); k = np.broadcast_to(k, (p,)); W[:, KEMIK.index(P_)] = 1 - k; W[:, len(KEMIK)] = W[:, len(KEMIK) + 1] = k / 2; return W
    ks = sm(.03, .35, q); cap = kok; s.ek(V, t.uv('pul', ((a / (2 * np.pi) + .5) % 1.0001 if False else np.interp(a, [0, np.pi, 2 * np.pi], [.5, 1., 0.]) * 0 + np.where(a <= np.pi, .5 + a / (2 * np.pi), a / (2 * np.pi) - .5))[None].repeat(HN, 0), np.tile(q[:, None], (1, Kk + 1))), T, ag(len(V), np.repeat(ks, Kk + 1)), cap)
    for i in range(1, HN - 3, 2):
        b = .070 * (1 - q[i]) ** .5 + .022; p = M[i] + N[i] * r[i] * .88; A_ = np.array([p - Tn[i] * b * .62 , p + Bn[i] * b * .28, p + Tn[i] * b * .62, p - Bn[i] * b * .28]); tp = p + N[i] * b * 1.35 + Tn[i] * b * .75; V = np.concatenate([A_, [tp]]); T = np.array([(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]); T = T if not hac(V, T) else T[:, ::-1]; s.ek(V[T].reshape(-1, 3), t.uv('diken', np.tile([0, .5, 1], 4) * .9 + .05, np.tile([0.05, 0.05, .97], 4) if True else 0), np.arange(12).reshape(4, 3), ag(12, ks[i]), cap)
    i = HN - 1; e = M[i]; d = Tn[i]   # ok ucu
    for sg in (-1, 1): X = np.array([[e - d * .05, e - d * .05 + Bn[i] * sg * .015], [e - d * .03 + N[i] * .012, e - d * .02 + Bn[i] * sg * .095], [e + d * .05 + N[i] * .010, e + d * .05 + Bn[i] * sg * .055], [e + d * .13, e + d * .13 + Bn[i] * sg * .002]]); V = X.reshape(-1, 3); T = izgara(4, 2); U = t.uv('diken', np.tile([.2, .9], (4, 1)), np.tile(np.linspace(0, .9, 4)[:, None], (1, 2))); s.ek(V, U, T, ag(8, 1.), cap); s.ek(V - N[i] * .012, U, T[:, ::-1], ag(8, 1.), cap)
    serit(s, 'kayis', [(.006, -.040), (.028, -.036), (.028, .036), (.006, .040)], 56); Q, D = cizgi(YB, 48); s.disk(Q[24] + D[24] * .028, D[24], .055, .02, 'toka', K=16, w=P_); s.kanat = dict(tur=1, kok=tuple(kok)); return s
def havlu():
    t = Tuval(tohum=54); t.bolge('hav', 0, 0, 256, 512).bolge('kayis', 256, 0, 512, 64).bolge('bos', 256, 64, 512, 512); s = Urun('havlu', t); u, v = t.ag('hav'); t.boya('hav', '#f7f8fa'); n = t.gur('hav', 60, 120, 3, 4); t.carp('hav', .86 + .22 * n); t.yuk('hav', n * 7)
    for y in (.115, .885):
        for d, c, w in ((0, '#1f6fd6', .026), (.044, '#ffd23a', .009), (-.044, '#ffd23a', .009)): t.boya('hav', c, sm(w + .003, w - .003, abs(v - y - d)))
        k = sm(.062, .056, abs(v - y)); t.H[t.dil('hav')] *= (1 - .7 * k)
    f = sm(.018, .010, np.minimum(v, 1 - v)); t.carp('hav', 1 - .18 * f * (np.sin(u * 6.283 * 40) > 0)); x, y_ = (u - .5) * .5, v - .70; D_ = np.minimum(dogru(x, y_, (-.03, -.035), (-.012, .035)), dogru(x, y_, (.012, -.035), (.03, .035))); t.boya('hav', '#1f6fd6', sm(.010, .006, D_)); deri_boya(t, 'kayis', '#2a2f3a', '#aeb6c4')
    # sol kalçada kemerin üstünden sarkar: arkada kısa, dışta uzun; raket kolu tarafı boş
    K = 360; Q, D = cizgi(YB, K); j0 = int((-118 + 180)); c0, n0 = Q[j0], D[j0]; yan = nr(np.cross([0, 1, 0], n0)); R, Kk = 26, 13; x = np.linspace(-1, 1, Kk); q = np.linspace(0, 1, R); L1, L2 = .27, .37; tL = np.pi * .040; yol = q * (L1 + tL + L2) - L1; X = np.zeros((R, Kk, 3)); r = .040
    for i, l in enumerate(yol):
        if l < 0: dn, y = .012, .055 + l
        elif l < tL: g = l / .040; dn, y = .012 + r - r * np.cos(g), .055 + r * np.sin(g)
        else: dn, y = .012 + 2 * r, .055 - (l - tL)
        s_ = max(0, -y) ; kv = .020 * np.sin(x * 4.2 + 1.2 * (l > 0)) * sm(.0, .22, s_); en = .105 * (1 + .16 * sm(0, .3, s_)) * (1 - .18 * np.exp(-((y - .03) / .05) ** 2)); az = j0 + x * en / .43 * 57.3; k0 = np.clip(az, 0, K).astype(int); X[i] = Q[k0] + D[k0] * (dn + kv + .10 * s_ * (1 if l > 0 else .55))[:, None]; X[i, :, 1] = YB + y + .008 * np.sin(x * 3 + 1)
    U, Vv = np.meshgrid(x * .5 + .5, q); s.yuzey(X, t.uv('hav', U, Vv), P_, .016, ters=False); V = X.reshape(-1, 3); T = izgara(R, Kk); dis_ = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); son = T[:, 0] > (R - 6) * Kk
    if (dis_[son] @ n0).sum() < 0:
        n_ = 2 + 4; [p.update(T=p['T'][:, ::-1]) for p in s.p]
        A_, B_ = s.p[0], s.p[1]; B_['V'] = A_['V'] - normal(A_['V'], A_['T']) * .016
        for q_, p in enumerate(s.p[2:]): h = len(p['V']) // 2; ke = [np.arange(Kk), np.arange(Kk) + (R - 1) * Kk, np.arange(R) * Kk, np.arange(R) * Kk + Kk - 1][q_]; p['V'] = np.concatenate([A_['V'][ke], B_['V'][ke]])
    cp_ = c0 + n0 * .02; [p.update(cap=cp_) for p in s.p]      # katı: yumurta gövdede havlu yamulmasın
    serit(s, 'kayis', [(.006, -.030), (.024, -.027), (.024, .027), (.006, .030)], 56); return s
