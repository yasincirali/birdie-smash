# Dolap saçları: python3 tool/karakter/sprint/dolap/saclar.py [id ...] → Resources/karakter/aks/s_<id>.bytes
import sys, os, math, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitap import *
AKS = os.path.join(B, '..', '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter', 'aks'); T = {}
def sac(f): T[f.__name__] = f; return f
def cz(*kp): return lambda a: float(ara(kp, abs(a)))
ERKEK = cz((0, .16), (28, .20), (48, .16), (62, -.02), (74, -.36), (82, -.36), (92, -.27), (104, -.30), (116, -.52), (132, -.66), (180, -.74))   # alın, şakak, favori, kulak üstü, ense

YAN_CIZ = cz((0, .20), (30, .22), (48, .14), (62, -.02), (74, -.36), (82, -.36), (92, -.27), (104, -.30), (116, -.52), (132, -.66), (180, -.74))
def kokte(h0, tepe, uc): return lambda t: h0 + (tepe - h0) * math.sin(math.pi * .5 * min(1, t / .45)) - (tepe - uc) * float(sm(.45, 1, t))   # kök gömülü, bel kabarık, uç iner
def tup(s, Q, r, KN=8, HN=10, mat=SAC, yer='orta', esnek=False, uc=True): return s.tutam(Q, r, r, yer, HN, KN, mat, esnek=esnek, alt=1., sivri=.3)
def halka(s, m, eks, R, r, mat, KN=16, K=6, esnek=False):   # toka: düz renk simit
    e = nrm(eks); a = nrm(np.cross(e, [1, 0, .3])); b = np.cross(e, a); X = [[m + (a * math.cos(q) + b * math.sin(q)) * (R + r * math.cos(p)) + e * r * math.sin(p) for p in np.arange(K) * 2 * np.pi / K] for q in np.linspace(0, 2 * np.pi, KN + 1)]
    return s.ag(X, np.zeros((KN + 1, K, 2)), True, None, mat, esnek, ters=True)

def girdap(s, W, n, enaz, encok, L, h, w=.155, uc=.03, sap=.35, sec=None, d=.065, cek=None, HN=7, K=5, bel=.4, sivri=.6, faz=0):   # tepe girdabından dışa akan, eşit dağılmış (sıra izi yok) tutamlar
    k0 = yon(*W); a = nrm(np.cross(k0, [1, 0, 0])); b = np.cross(k0, a)
    for i, (q0, o) in enumerate(kocan(n)):
        g = math.radians(enaz + (encok - enaz) * o); q0 = math.radians(q0 + faz); dd = nrm(k0 * math.cos(g) + (a * math.cos(q0) + b * math.sin(q0)) * math.sin(g))
        if sec and not sec(*azpo(dd)): continue
        r = s.r.random; sp = sap + (r() - .5) * .6
        def ak(e, t):
            m = e - k0 * e.dot(k0); m = nrm(m) if np.linalg.norm(m) > .05 else a; v = m + np.cross(e, m) * sp + np.array([0, -.35 * t, 0]); return v if cek is None else v + cek(e, t)
        q = s.akit(dd, ak, L(o) * (.88 + .28 * r()), kokte(-.05, h(o) + .03 * r(), uc), HN=HN); s.tutam(q, yaprak(w * (.9 + .25 * r()), .35, bel=bel, us=2.4), yaprak(d, .5), s.renk(), ham=True, K=K, sivri=sivri, acik=True)

@sac
def kisa():      # Kısa kesim: üstü öne taranmış dokulu tutamlar, arkada kısalarak enseye karışır
    s = Sac(3); s.kabuk(ERKEK, lambda a, t: .036 + .07 * sm(.3, .62, t), yer='kazima', us=1.)
    for j, (po, n, L, h, w, dd) in reversed(list(enumerate(((34, 8, .78, .15, .16, .06), (52, 11, .56, .085, .13, .042), (70, 14, .42, .05, .105, .03), (86, 15, .30, .034, .085, .02))))):   # arka ve yan geçiş: kat kat kısalan, incelen tutamlar
        for k in range(n):
            r = s.r.random; x = (k + .5 * (j % 2) + .25 + .3 * (r() - .5)) / n * 2 - 1; a = 180 + x * (100, 104, 106, 84)[j]; g = (r() - .5) * .5 + .12; q = s.akit(yon(a, po + 9 * (r() - .5)), lambda e, t: np.array([g, -1., -.1 + .25 * (abs(x) > .7)]), L * (.85 + .35 * r()), kokte(-.04, h, h * .5), HN=7)
            s.tutam(q, yaprak(w, .5, bel=.45, us=2.0), yaprak(dd, .6), YUV[(k * 2 + j) % 5], ham=True, K=5, acik=True, sivri=.5)
    for sira, (z0, n, gen, L, h) in enumerate(((.55, 7, .86, .54, .15), (.24, 8, .92, .74, .18), (-.10, 8, .92, .86, .20), (-.42, 7, .80, .88, .18), (-.66, 5, .50, .80, .15))):   # üst: öne taranır
        for k in range(n):
            r = s.r.random; x = (k + .5 * (sira % 2) + .25 + .35 * (r() - .5)) / n * 2 - 1; d = nrm(np.array([x * gen, .92 - .28 * abs(x), z0 + .10 * (r() - .5)])); g = (r() - .5) * .35 - x * .12 + .3
            q = s.akit(d, lambda e, t: np.array([g + x * .3 * t, -.1 - .25 * t, 1.]), L * (.88 + .3 * r()), kokte(-.05, h * (1 - .25 * abs(x)) + .03 * r(), .07), HN=8); s.tutam(q, yaprak(.145, .5, bel=.5, us=2.0), yaprak(.07, .5), YUV[(k + sira * 2) % 5], ham=True, K=5, acik=True, sivri=.8)
    return s

@sac
def yan():       # Yandan ayrık: solda çizgi, tutamlar çizgiden kalkıp sağa yatar
    s = Sac(5); s.kabuk(YAN_CIZ, lambda a, t: .04 + .05 * sm(.3, .6, t)); girdap(s, (172, 18), 70, 10, 88, lambda o: 1.0 - .42 * o, lambda o: .12 - .06 * o, w=.15, HN=8, bel=.5, uc=.045, sap=-.3, sec=lambda a, p: abs(a) > 84 and p < 84)
    for k in range(12):   # büyük taraf: çizgi boyunca önden arkaya
        f = k / 11; z0 = .80 - 1.20 * f; d = nrm(np.array([-.52 + .10 * f, .80, z0])); one = .55 * (1 - f) ** 2; L = 1.42 - .2 * f + .1 * s.r.random()
        q = s.akit(d, lambda e, t: np.array([1., -.5 * t, one * (1 - 1.7 * t) - .25 * f - (.30 - .1 * f) * t]), L * (1 - .25 * f), kokte(-.05, .30 - .13 * f + .03 * (k % 2), .05), HN=10)
        s.tutam(q, yaprak(.20, .4, us=2.6), yaprak(.10, .5), YUV[(k * 2 + 1) % 5], ham=True, K=7, sivri=.4)
    for k in range(6):    # ikinci kat, çizginin hemen yanında: parlak üst tutamlar
        f = k / 5; d = nrm(np.array([-.50 + .10 * f, .80, .70 - 1.1 * f])); q = s.akit(d, lambda e, t: np.array([1., -.2, .30 * (1 - f) - .5 * t]), .95, kokte(.05, .37 - .13 * f, .16), HN=8)
        s.tutam(q, yaprak(.12, .5, us=2.2), yaprak(.06, .5), ('acik', 'orta')[k % 2], ham=True, K=6, sivri=.5)
    for k in range(7):    # küçük taraf: aşağı taranmış
        f = k / 6; d = nrm(np.array([-.58, .74, .62 - 1.25 * f])); q = s.akit(d, lambda e, t: np.array([-.25, -1., -.35]), .62, kokte(.0, .10, .035), HN=7); s.tutam(q, yaprak(.15, .6, us=2.4), yaprak(.05, .5), s.renk(), ham=True, K=6)
    return s

@sac
def mullet():    # Mullet: önü ve üstü kısa kabarık, yanlar kazınmış, ensesi uzun
    s = Sac(7); s.kabuk(ERKEK, lambda a, t: .04 + .06 * sm(.35, .6, t), yer='kazima')
    for sira, (po, n, y1, ac) in enumerate(((20, 7, -.82, 50), (32, 7, -1.08, 50), (46, 7, -1.32, 42))):   # ense: tepeden kat kat uzayan, uçları dışa kıvrık
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n * 2 - 1; a = 180 + x * ac; y = y1 + .30 * abs(x) ** 2 + .22 * (s.r.random() - .5); ic = 2 - sira; dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))])
            gz = (s.r.random() - .5) * 12; yn = lambda g: np.array([math.sin(math.radians(a + g)), 0, math.cos(math.radians(a + g))])   # hafif dalga: levha gibi durmasın; uçlar boyna iner
            q = [P(180 + x * ac * 1.2, po, -.03), P(a + gz, po + 26, .15 + .02 * ic), PY(a - gz, -.30, .12 + .035 * ic), np.array([0, (y - .55) / 2, 0]) + yn(gz) * (.90 + .035 * ic), np.array([0, y + .22, 0]) + yn(-gz * .7) * (.84 + .045 * ic), np.array([0, y, 0]) + yn(-gz * .2) * (.80 + .055 * ic)]
            s.tutam(q, yaprak(.20, .3, bel=.45, us=3.4), yaprak(.10, .5, bel=.45, us=3), YUV[(k * 2 + sira) % 5], HN=12, K=6, sivri=.25)
    for sira, (po, n, L, h) in enumerate(((58, 7, .50, .24), (38, 7, .56, .30), (16, 5, .62, .30), (-12, 4, .55, .24))):   # üst: geriye ve yukarı kalkan kısa tutamlar
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n * 2 - 1; d = yon(x * (54 + 16 * sira), po) if po > 0 else nrm(np.array([x * .4, 1, -.25])); q = s.akit(d, lambda e, t: np.array([x * .4, .3, -1.]), L, lambda t: -.04 + h * t ** .75 * (1.12 - .12 * t), HN=7); s.tutam(q, yaprak(.165, .55, us=2.0), yaprak(.085, .7), s.renk(), ham=True, K=6, sivri=.6)
    return s

@sac
def atkuyrugu():  # At kuyruğu: geriye sıkı taranmış, yüksek toka, dolgun kuyruk
    s = Sac(9); KU = (180, 38); m = P(*KU, .10); e = nrm(yon(180, 52)); s.kabuk(YAN_CIZ, lambda a, t: .045 + .035 * math.sin(math.pi * t), kutup=KU, KN=60, RN=10, oluk=.55, olukn=30, us=1)
    for k in range(16):   # tokaya giden iri taranmış tutamlar
        a = -172 + 344 * (k + .5) / 16; y = YAN_CIZ(a) + .03; d0 = nrm(PY(a, y) - MER); d1 = yon(*KU); D = [nrm(d0 * (1 - t) + d1 * t) for t in (0, .33, .66, .93)]; q = [yuz(d, h) for d, h in zip(D, (.015, .055, .07, .09))]
        s.tutam(q, lambda t: .15 * (1 - .62 * t) * float(sm(-.25, .2, t)), lambda t: .045, YUV[k % 5], HN=8, K=6, sivri=.1)
    halka(s, m + e * .05, e, .155, .055, duz('#e8434f')); tb = m + e * .02
    for k in range(9):    # kuyruk: ortada dolgun, dışta yaprak yaprak açılan tutamlar
        a = k * 2 * math.pi / 8; o = 0 if k == 8 else 1; b = np.array([math.cos(a), 0, 0]) * .10 * o + nrm(np.cross(e, [1, 0, 0])) * math.sin(a) * .10 * o; u = -1.02 - .16 * (k % 3) * .5 - (0 if o else .12); g = np.array([math.cos(a) * .17, 0, math.sin(a) * .13]) * o
        q = [tb + b * .8, m + e * .22 + b * 1.4 + [0, .06, 0], np.array([0, .10, -1.32]) + g * 1.25, np.array([0, -.50, -1.28]) + g * 1.35, np.array([.04, u, -1.04]) + g * .8 - [0, 0, .10 * o * abs(math.sin(a))]]
        s.tutam(q, yaprak(.165, .4, bel=.45, us=2.4), yaprak(.13, .5, bel=.45, us=2.4), ('orta', 'koyu1', 'acik', 'koyu2')[k % 4], HN=12, K=7, esnek=False, dis=nrm([math.cos(a) * o, .15, -.6 - math.sin(a) * .4 * o]), sivri=.4)
    return s

def plait(s, Q, R, n, HN, mat=SAC, esnek=False, K=5, son=.75, dis=None):   # üç kollu saç örgüsü: kollar birbirinin üstünden geçer
    t = np.linspace(0, 1, HN); M = cr(Q, t); Tn = nrm(np.gradient(M, axis=0)); N = np.zeros_like(M); a = nrm(M[0] - MER) if dis is None else np.asarray(dis, float); N[0] = nrm(a - Tn[0] * a.dot(Tn[0]))
    for i in range(1, HN): N[i] = nrm(N[i - 1] - Tn[i] * N[i - 1].dot(Tn[i]))
    Bn = np.cross(Tn, N); r = R * (1 - (1 - son) * t)
    for k in range(3): f = 2 * np.pi * (t * n + k / 3); q = M + Bn * (r * .62 * np.sin(f))[:, None] + N * (r * .42 * np.sin(2 * f))[:, None]; s.tutam(q, lambda x: R * .60 * (1 - (1 - son) * x), lambda x: R * .46 * (1 - (1 - son) * x), ('orta', 'acik', 'koyu1')[k], K=K, mat=mat, ham=True, esnek=esnek, alt=.9, sivri=.1, us=.8)

@sac
def orgu():      # Örgülü: önden enseye dokuz sıra kabartma örgü, uçları ensede sarkar
    s = Sac(11); s.kabuk(YAN_CIZ, lambda a, t: .038 + .03 * sm(.4, .8, t), KN=48, RN=10, yer='kazima', us=1.)
    for k in range(9):
        x = (k - 4) / 4; a0 = x * 60; on = nrm(PY(a0, YAN_CIZ(a0) + .03) - MER); L = []
        for t in np.linspace(0, 1, 7):   # önden arkaya yay; yanlarda kulağın üstünden döner
            y = np.array([x * (.86 + .10 * math.sin(math.pi * t)) * (1 - .32 * t), 0, math.cos(math.pi * t)]); h = math.sin(math.pi * min(1, t * 1.0)); d = nrm(on * (1 - t) ** 2 * 1.2 + nrm([x * .72, 1.0 - .35 * abs(x), -.05]) * 2 * t * (1 - t) * 1.15 + yon(180 - x * 46, 96 + 4 * abs(x)) * t ** 2 * 1.2); L.append(d)
        L = np.array(L); q = yuz(L, .045); son = L[-1]; dz = nrm([son[0], 0, son[2]]); e = q[-1]; q = np.r_[q, [e + [0, -.24, 0] + dz * .10, e + [0, -.50 - .12 * (1 - abs(x)), 0] + dz * .12]]
        plait(s, q, .11, 5, 24, K=4, esnek=True, son=.7)
        u = q[-1]; halka(s, u + [0, .02, 0], [0, 1, 0], .05, .028, duz('#f2c14e'), KN=8, K=5); s.tutam([u, u + [0, -.10, 0] + dz * .02], yaprak(.055, .8), yaprak(.045, .8), 'orta', HN=4, K=5)
    return s

@sac
def kut_bob():   # Küt bob: çene hizasında düz kesik, küt kâkül
    s = Sac(13); s.kabuk(YAN_CIZ, lambda a, t: .06 + .09 * sm(.15, .6, t), KN=40, RN=8)
    n = 19
    for kat in (0, 1):
        for k in range(n - kat):   # yan ve arka: tepeden çeneye inen geniş, ucu düz levha tutamlar
            f = (k + .5 * kat) / (n - 1); a = 56 + 248 * f; dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]); yk = abs(f - .5) * 2; y1 = -1.02 + .10 * (1 - yk); r = 1.13 - .03 * yk + .035 * kat; x = np.array([1.0, 0, 1.02])
            q = [P(a, 8, .10), P(a, 38, .17 + .03 * kat), PY(a, .15, .17 + .03 * kat), dz * x * r + [0, -.45, 0], dz * x * (r - .02) + [0, -.80, 0], dz * x * (r - .10) + [0, y1, 0]]
            s.tutam(q, lambda t: (.05 + .16 * float(sm(0, .4, t))) * (1 if t < .97 else .9), lambda t: .05 if t < .97 else .03, YUV[(k * 3 + kat) % 5], HN=9, K=6, dis=dz, sivri=.02, alt=.8)
    for y in (-1, 1):     # yüzün iki yanında içe kıvrılan ince tutam
        for j in range(2): a = y * (52 + 7 * j); dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]); s.tutam([P(a, 30, .12), P(a, 52, .19), PY(a, -.1, .16), dz * 1.10 + [0, -.55, 0], dz * [1.0, 0, 1.06] + [0, -.92 + .12 * j, 0]], yaprak(.12, .4, bel=.5, us=3), yaprak(.06, .5), ('acik', 'orta')[j], HN=9, K=6, dis=dz, sivri=.3)
    for k in range(9):    # kâkül
        a = -50 + 100 * k / 8; d = lambda p, h: P(a, p, h); s.tutam([P(a * .7, 14, .10), P(a * .9, 34, .19), P(a, 52, .17), PY(a, .02 + .03 * abs(k - 4) / 4, .095)], lambda t: .05 + .10 * float(sm(0, .5, t)), lambda t: .05 if t < .97 else .03, YUV[(k * 2 + 1) % 5], HN=8, K=6, sivri=.02, alt=.7)
    return s
def topak(s, m, R, mat=SAC, yer='kivir', KN=10, RN=7, puruz=0., esnek=False, eks=(0, 1, 0), ust=1., v=(0., 1.), u=1.):   # yuvarlak topak (R: tek sayı ya da x, y, z)
    R = np.ones(3) * R; e = nrm(eks); a = nrm(np.cross(e, [.3, .2, 1])); b = np.cross(e, a); X, U = [], []; f = s.r.random(8) * 6.3
    for i in range(RN):
        t = math.pi * (i + .35) / (RN - .3); X.append([]); U.append([])
        for k in range(KN):
            q = 2 * math.pi * k / KN; d = e * -math.cos(t) + (a * math.cos(q) + b * math.sin(q)) * math.sin(t); g = 1 + puruz * (math.sin(5 * d[0] + f[0]) * math.sin(5 * d[1] + f[1]) + math.sin(6 * d[2] + f[2]) * math.sin(6 * d[0] + f[3])); X[-1].append(m + d * R * g); U[-1].append(uvyer(yer, abs(1 - 2 * k / KN) * u, v[0] + (v[1] - v[0]) * i / (RN - 1)) if yer else (0, 0))
    return s.ag(X, U, True, (m + e * R, uvyer(yer, .5 * u, v[1]) if yer else (0, 0)), mat, esnek, bas=(m - e * R, uvyer(yer, .5 * u, v[0]) if yer else (0, 0)))
def geri_tara(s, KU, n=16, cizgi=YAN_CIZ, kal=.045, oluk=.55):   # saç KU'ya sıkı taranır; dönüş: toka yeri ve yönü
    ku = yon(*KU); s.kabuk(cizgi, lambda a, t: kal + .035 * math.sin(math.pi * t), kutup=KU, KN=48, RN=9, oluk=oluk, olukn=24)
    for k in range(n):
        a = -180 + 360 * (k + .5) / n; d0 = nrm(PY(a, cizgi(a) + .03) - MER); D = [nrm(d0 * (1 - t) + ku * t) for t in (0, .33, .66, .93)]; q = [yuz(d, h) for d, h in zip(D, (.012, .055, .07, .085))]
        s.tutam(q, lambda t: .15 * (1 - .62 * t) * float(sm(-.25, .2, t)), .045, YUV[k % 5], HN=7, K=5, acik=True, sivri=.1)
    return P(*KU, .10), ku
def sarmal(s, m, e, R, n=7, kal=.55, mat=SAC, K=6, HN=9, w=.42):   # topuz: topağın çevresine dolanan tutamlar
    e = nrm(e); a = nrm(np.cross(e, [.2, .1, 1])); b = np.cross(e, a); topak(s, m, R * .84, mat, 'kabuk', 12, 7, eks=e, u=.3)
    for k in range(n):
        f = 2 * math.pi * k / n; q = []
        for t in np.linspace(0, 1, 6): th = math.radians(28 + 128 * t); g = f + 2.4 * t; q.append(m - e * math.cos(th) * R * kal * 1.6 + (a * math.cos(g) + b * math.sin(g)) * math.sin(th) * R * .92)
        s.tutam(q, yaprak(R * w, .35, bel=.5, us=2.2), yaprak(R * .26, .6, bel=.5), YUV[k % 5], HN=HN, K=K, mat=mat, esnek=False, dis=nrm(q[2] - m), sivri=.1)

@sac
def kazima():    # Kazıma: makineyle alınmış, keskin çizgili; yanda iki kazınmış şerit
    s = Sac(1); c = cz((0, .20), (34, .22), (46, .17), (50, .02), (64, -.06), (72, -.36), (82, -.37), (92, -.27), (104, -.30), (116, -.52), (132, -.66), (180, -.74))
    s.kabuk(c, lambda a, t: .038 + .02 * sm(.2, .6, t), KN=72, RN=12, yer='kazima', dudak=.02)
    return s

@sac
def topuz():     # Topuz: geriye sıkı taranmış, tepede dolanmış topuz, yüzde iki ince tel
    s = Sac(15); m, e = geri_tara(s, (180, 14)); e = nrm(e + [0, .4, .0]); halka(s, m + e * .06, e, .17, .05, duz('#3a86d8')); sarmal(s, m + e * .33, e, .34, 8)
    for y in (-1, 1): s.tutam([P(y * 34, 60, .02), P(y * 44, 66, .10), PY(y * 52, -.12, .10), PY(y * 56, -.52, .07)], yaprak(.05, .5, bel=.4), yaprak(.03, .6), 'acik', HN=8, K=5, sivri=.4)
    return s

@sac
def anime():     # Anime dikenli: dışa ve geriye savrulan iri dikenler, alna inen sivri perçemler
    s = Sac(17); s.kabuk(YAN_CIZ, lambda a, t: .05 + .08 * sm(.2, .6, t)); girdap(s, (180, 20), 34, 8, 92, lambda o: .95 - .4 * o, lambda o: .20 - .10 * o, w=.18, uc=.12, HN=6, bel=.5, sec=lambda a, p: abs(a) > 60)
    for sira, (po, n, L, w) in enumerate(((88, 9, .46, .24), (64, 10, .62, .30), (38, 7, .74, .34), (12, 4, .76, .34))):
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n; a = (62 + 236 * x) if sira == 0 else (40 + 280 * x) if sira == 1 else 360 * x; d = yon(a, po); L1 = L * (.85 + .35 * s.r.random()); ac = nrm(d + np.array([0, .30, -.62]) + (s.r.random(3) - .5) * .25); p0 = yuz(d, -.02)
            s.tutam([p0, p0 + d * L1 * .30 + ac * L1 * .12, p0 + d * L1 * .42 + ac * L1 * .48, p0 + d * L1 * .40 + ac * L1 * .98], lambda t, w=w: w * (1 - t ** 1.7) * (.8 + .2 * float(sm(0, .3, t))) + .012, lambda t, w=w: w * .55 * (1 - t ** 1.6) + .01, YUV[(k * 2 + sira) % 5], HN=7, K=6, dis=nrm(np.cross(np.cross(d, ac + [.01, 0, 0]), d) * -1 + d * .6), sivri=.6, esnek=sira < 1)
    for k, (a, L, w) in enumerate(((-46, .52, .15), (-24, .60, .17), (-2, .50, .15), (20, .64, .18), (44, .52, .15))):
        s.tutam([P(a * .8, 26, .0), P(a, 46, .20), P(a * 1.05, 60, .20), P(a * 1.15, 60, 0) + [0, -L * .52, .16]], yaprak(w, .5, bel=.4, us=1.5), yaprak(.09, .6), YUV[(k * 2 + 1) % 5], HN=8, K=6, sivri=.7)
    return s

@sac
def rasta():     # Rasta: tepeden dört yana dökülen kalın rastalar, birkaçında altın halka
    s = Sac(19); s.kabuk(YAN_CIZ, lambda a, t: .05 + .05 * sm(.3, .7, t), KN=36, RN=7, yer='kivir'); say = 0
    for sira, (po, n, a0, a1, y) in enumerate(((66, 12, 82, 278, -.70), (44, 13, 68, 292, -.84), (22, 12, 58, 302, -.70), (6, 6, 70, 290, -.42))):
        for k in range(n):
            f = (k + .5 * (sira % 2) + .25) / n; a = a0 + (a1 - a0) * f + 5 * (s.r.random() - .5); y1 = y + .22 * abs(2 * f - 1) + .16 * (s.r.random() - .5); dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]); g = .03 + .04 * sira; ph = s.r.random() * 6
            q = [P(a, po, -.02), P(a, min(86, po + 24), .10 + g), PY(a, -.02, .12 + g), np.array([0, (y1 - .1) / 2 - .05, 0]) + dz * (.98 + g), np.array([0, y1, 0]) + dz * (.93 + g + .04 * s.r.random())]
            rr = lambda t, ph=ph: (.078 + .010 * math.sin(t * 26 + ph)) * (1 if t < .93 else .75); s.tutam(q, rr, rr, YUV[(k + sira) % 5], HN=11, K=5, alt=1., esnek=False, sivri=.12); say += 1
            if say % 7 == 3: v = np.asarray(q[-1]) - q[-2]; halka(s, np.asarray(q[-1]) - v * .28, v, .082, .022, duz('#f2b93c'), KN=8, K=4)
    for k, a in enumerate((-40, -14, 14, 40)):   # alnın üstünden geriye atılmış
        q = [P(a, 58, .0), P(a, 40, .13), P(a * 1.2, 16, .16), P(180 - a, 20, .14)]; rr = lambda t: .076 + .008 * math.sin(t * 24 + k); s.tutam(q, rr, rr, YUV[k], HN=10, K=5, alt=1., sivri=.1)
    return s

@sac
def mohikan():   # Mohikan: yanlar kazınmış, ortada alından enseye yelpaze gibi dikilen ibik
    s = Sac(21); s.kabuk(ERKEK, lambda a, t: .038 + .03 * sm(.3, .7, t), KN=56, RN=9, yer='kazima')
    for kat in (0, 1, 2):
        n = (13, 12, 12)[kat]
        for k in range(n):
            f = (k + (.5 if kat else 0)) / (n - (0 if kat else 1)); g = -62 + 172 * f; d = np.array([0, math.cos(math.radians(g)), -math.sin(math.radians(g))]); d = d * [1, 1, 1]; p0 = yuz(d, -.03) + [(0, .10, -.10)[kat], 0, 0]; L = (.92 if not kat else .70) * (.60 + .40 * math.sin(math.pi * min(1, .28 + f * .62))); yn = nrm(d + np.array([0, .25, -.30])); x = (0, .05, -.05)[kat] + .03 * (s.r.random() - .5)
            s.tutam([p0, p0 + d * L * .45 + [x * .6, 0, 0], p0 + d * L * .55 + yn * L * .48 + [x * -.6, 0, 0]], yaprak(.24 if not kat else .20, .8, bel=.4, us=2.2), yaprak(.12, .8, us=2), ('acik', 'orta', 'koyu1', 'koyu2')[(k + kat) % 4], HN=7, K=6, dis=np.array([1., 0, 0]) if kat != 2 else np.array([-1., 0, 0]), alt=1., esnek=False, sivri=.6)
    return s

@sac
def kirpi():     # Kirpi: bütün başa eşit dağılmış kısa, sivri dikenler
    s = Sac(23); s.kabuk(ERKEK, lambda a, t: .042 + .05 * sm(.2, .5, t), yer='kazima', KN=40, RN=7)
    for i, (q, o) in enumerate(kocan(120)):
        d = nrm(yon(180, 18) * math.cos(math.radians(100 * o)) + 0); k0 = yon(180, 18); a = nrm(np.cross(k0, [1, 0, 0])); b = np.cross(k0, a); g = math.radians(100 * o); d = nrm(k0 * math.cos(g) + (a * math.cos(math.radians(q)) + b * math.sin(math.radians(q))) * math.sin(g)); A, Q = azpo(d)
        y = (MER + d * S(d))[1]
        if y < max(float(YAN_CIZ(A)) + .10, -.42): continue
        L = (.36 - .12 * o) * (.85 + .3 * s.r.random()); e = nrm(d + np.array([0, .18, -.12]) + (s.r.random(3) - .5) * .3); p0 = yuz(d, .0)
        s.tutam([p0, p0 + d * L * .5, p0 + d * L * .35 + e * L * .72], lambda t: .115 * (1 - t) ** .8 + .006, lambda t: .115 * (1 - t) ** .8 + .006, YUV[i % 5], HN=5, K=5, alt=1., sivri=.5)
    return s

@sac
def iki_orgu():  # İki örgü: ortadan ayrık, kulak arkasından omuza inen iki kalın örgü
    s = Sac(25); s.kabuk(YAN_CIZ, lambda a, t: .05 + .04 * sm(.2, .6, t), KN=44, RN=8)
    for y in (-1, 1):
        T0 = P(y * 120, 96, .10)
        for k in range(9):   # ayrımdan tokaya taranmış tutamlar
            f = k / 8; d = nrm(np.array([y * .05, math.cos(math.radians(-58 + 160 * f)), -math.sin(math.radians(-58 + 160 * f))])); e = nrm(T0 - MER); m = nrm(d * .55 + e * .5 + np.array([y * .55, .30 - .5 * abs(f - .45), 0])); D = [d, nrm(d + m * .9), m, nrm(m + e * 1.1), e]
            s.tutam([yuz(v, h) for v, h in zip(D, (.03, .10, .11, .09, .07))], yaprak(.21, .7, bel=.4, us=3), .06, YUV[(k * 2) % 5], HN=9, K=5, acik=True, sivri=.05)
        q = [T0 - [y * .03, 0, 0], T0 + [y * .12, -.15, -.06], [y * 1.02, -.86, -.56], [y * .92, -1.18, -.66], [y * .84, -1.46, -.66]]; plait(s, q, .18, 3.2, 22, K=6, son=.7, dis=np.array([y, 0, .4])); halka(s, T0 + [y * .06, -.05, 0], [y * .8, -.8, .1], .15, .045, duz('#ff5fa2'), KN=12, K=5)
        u = np.array(q[-1]); halka(s, u + [0, .03, 0], u - q[-2], .10, .038, duz('#ff5fa2'), KN=10, K=5)
        for k in range(4): g = k * 1.571; v = np.array([math.cos(g), 0, math.sin(g)]); s.tutam([u, u + [0, -.12, 0] + v * .06, u + [0, -.24, 0] + v * .05], yaprak(.075, .6), yaprak(.05, .6), YUV[k], HN=6, K=5, dis=v, esnek=False, sivri=.4)
    return s

def levha(s, A, hem, r, kat=0, w=.21, kal=.17, HN=9, ic=.10, yer=None, po0=8, d=.05, us=None):   # tepeden inen, ucu düz levha tutamlar
    for k, a in enumerate(A):
        dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]); y1 = hem(a); R = r(a) + .035 * kat; q = [P(a, po0, .10), P(a, 38, kal + .03 * kat)] + ([PY(a, .15, kal + .03 * kat)] if y1 < -.3 else []); y0 = q[-1][1]; q += [dz * R + [0, y0 + (y1 - y0) * .5, 0], dz * (R - ic * .3) + [0, y0 + (y1 - y0) * .85, 0], dz * (R - ic) + [0, y1, 0]]
        s.tutam(q, lambda t: (.05 + (w - .05) * float(sm(0, .4, t))) * (1 if t < .97 else .9), lambda t: d if t < .97 else d * .6, YUV[(k * 3 + kat) % 5], HN=HN, K=6, dis=dz, sivri=.02, alt=.8)

@sac
def kase():      # Kâse kesim: başın çevresinde tek hizada düz kesik
    s = Sac(27); s.kabuk(ERKEK, lambda a, t: .038 + .10 * sm(.2, .5, t), KN=40, RN=8, yer='kazima'); hem = lambda a: .0 - .22 * float(sm(30, 80, abs((a + 180) % 360 - 180))) - .10 * float(sm(120, 180, abs((a + 180) % 360 - 180)))
    r = lambda a: 1.0 + .11 * max(0, math.cos(math.radians(a))) + .03 * max(0, -math.cos(math.radians(a)))
    for kat in (0, 1): levha(s, [(k + .5 * kat) * 18 for k in range(20)], lambda a: hem(a) - .02 * kat, r, kat, w=.215, kal=.17, HN=8, ic=.09)
    return s
def taban(s, tohumsuz=0, n=66, on=True):   # kısa, akan düz saç: yan işinin arkası, bütün başa
    s.kabuk(YAN_CIZ, lambda a, t: .04 + .05 * sm(.3, .6, t)); girdap(s, (180, 8), n, 0, 88, lambda o: .95 - .40 * o, lambda o: .11 - .05 * o, w=.15, uc=.045, sap=.2, HN=7, bel=.5, sec=lambda a, p: p < 40 or abs(a) > 58)

@sac
def dalgali():   # Yandan dalgalı: yan ayrımdan çeneye inen dalga dalga uzun tutamlar
    s = Sac(29); s.kabuk(YAN_CIZ, lambda a, t: .06 + .07 * sm(.15, .6, t), KN=40, RN=8); AY = np.array([-.42, 1.0, .30])
    for kat in (0, 1):
        for k in range(15 - kat):
            f = (k + .5 * kat) / 14; a = 58 + 244 * f; dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))]); ya = np.array([dz[2], 0, -dz[0]]); y1 = -.94 + .12 * abs(2 * f - 1) + .08 * kat; fz = k * 1.3; q = [nrm(AY * [1, 1, 1 - 1.6 * abs(f - .5) * 0 - .9 * (1 - abs(2 * f - 1))]) , nrm(yon(a, 34) + AY * .25), yon(a, 62)]; Q = [yuz(d, h) for d, h in zip(q, (.10, .20 + .03 * kat, .19 + .03 * kat))]
            for j, t in enumerate(np.linspace(0, 1, 6)): Q.append(np.array([0, .05 + (y1 - .05) * t, 0]) + dz * (1.06 + .035 * kat + .04 * math.sin(fz + j * 1.7) - .12 * t) + ya * .075 * math.sin(fz + j * 1.55))
            s.tutam(Q, lambda t: (.05 + .15 * float(sm(0, .3, t))) * (1 if t < .8 else 1 - .75 * ((t - .8) / .2) ** 1.6), lambda t: .065 * (1 if t < .85 else .7), YUV[(k * 3 + kat) % 5], HN=14, K=5, dis=dz, sivri=.3, alt=.8)
    for k in range(7):   # önde büyük dalga: ayrımdan karşı şakağa, alnın üstünden (göz açık); alt kat boşluğu doldurur
        alt_ = k >= 5; f = (k if not alt_ else (k - 5) * 2 + 1) / 4; u = -.08 if alt_ else 0
        q = [yuz(nrm(np.array([-.42 + .05 * f, .9, .60 - .30 * f])), .02), yuz(nrm(np.array([-.05 + .05 * f, .9, .80 - .32 * f])), .20 - .03 * f + u), yuz(nrm(np.array([.45, .72 + .06 * f, .70 - .26 * f])), .17 + u), yuz(nrm(np.array([.84, .40, .40 - .2 * f])), .15 + u), yuz(nrm(np.array([.95, .02, .20 - .2 * f])), .15 + u), np.array([1.02, -.56 + .05 * f, .22 - .22 * f])]
        s.tutam(q, yaprak(.18, .45, bel=.35, us=2.6), yaprak(.08, .6), ('acik', 'orta', 'acik', 'koyu1', 'orta', 'koyu1', 'koyu2')[k], HN=11, K=6, sivri=.3)
    return s

@sac
def perde():     # Orta ayrık perde: ortadan ikiye ayrılıp yüzü çerçeveleyen perçem, arkası kısa ve akan
    s = Sac(31); s.kabuk(YAN_CIZ, lambda a, t: .04 + .06 * sm(.3, .6, t)); girdap(s, (180, 14), 74, 4, 90, lambda o: 1.0 - .40 * o, lambda o: .13 - .06 * o, w=.15, uc=.05, sap=0, HN=8, bel=.5, sec=lambda a, p: abs(a) > 64)
    for y in (-1, 1):
        for k in range(8):
            f = k / 7; z0 = .74 - 1.0 * f; q = [yuz(nrm(np.array([y * .02, .95, z0])), .04), yuz(nrm(np.array([y * .34, .95, z0 + .10 * (1 - f)])), .27 - .08 * f), yuz(nrm(np.array([y * .74, .62, z0 + .10])), .21 - .05 * f), yuz(nrm(np.array([y * .92, .20, (z0 + .02) * .85])), .13)] + ([P(y * (62 + 16 * k), 92, .11 + .02 * (k == 0)) + [0, .05 * k, 0]] if k < 3 else [])
            s.tutam(q, yaprak(.17, .4, bel=.45, us=2.4), yaprak(.075, .5), ('acik', 'orta', 'koyu1', 'orta')[k % 4], HN=9, K=6, sivri=.45)
    return s

@sac
def duz_tepe():  # Düz tepe: yanlar kısa, üstü cetvelle kesilmiş gibi düz
    s = Sac(33); TY = 1.10; c = cz((0, .22), (34, .24), (46, .18), (50, .04), (64, -.06), (72, -.36), (82, -.37), (92, -.27), (104, -.30), (116, -.52), (132, -.66), (180, -.74)); s.kabuk(c, lambda a, t: .030 + .02 * sm(.2, .6, t), KN=56, RN=8, yer='kazima')
    KN = 44; X, U = [], []; az = np.arange(KN) * 360. / KN; sek = lambda a, e: (abs(math.sin(math.radians(a))) ** e + abs(math.cos(math.radians(a))) ** e) ** (-1 / e)   # yukarı çıktıkça köşelenen kare
    for y, r, v, e in ((.16, .90, 0, 2.), (.34, .99, .1, 2.), (.56, 1.01, .3, 2.2), (.82, 1.01, .55, 2.6), (TY - .10, 1.02, .8, 3.), (TY - .03, 1.0, .88, 3.), (TY, .95, .95, 3.), (TY + .012, .80, .97, 2.8), (TY + .02, .45, .99, 2.4)):
        X.append([[math.sin(math.radians(a)) * r * .93 * sek(a, e), y + (.12 * max(0, math.cos(math.radians(a))) if y < .4 else 0), math.cos(math.radians(a)) * r * .96 * sek(a, e) - .02] for a in az]); w = v < .9; U.append([uvyer('kabuk', abs(1 - 2 * k / KN), v * .9) if w else uvyer('kivir', .5 + X[-1][k][0] * .32, .5 + X[-1][k][2] * .45) for k in range(KN)])
    s.ag(X, U, True, ([0, TY + .02, -.02], uvyer('kivir', .5, .5)))
    for k in range(34):   # dik kısa teller: kesim dokusu
        a = 360 * k / 34 + 4; q = lambda r, e: np.array([math.sin(math.radians(a)) * .93, 0, math.cos(math.radians(a)) * .96]) * sek(a, e) * r; y0 = .20 + .10 * (k % 3) + .08 * max(0, math.cos(math.radians(a))); s.tutam([q(.90, 2.) + [0, y0, -.02], q(1.015, 2.2) + [0, y0 + .28, -.02], q(1.03, 2.8) + [0, TY - .02, -.02]], lambda t: .10 * (.45 + .55 * float(sm(0, .35, t))), .032, YUV[k % 5], HN=6, K=5, acik=True, dis=nrm(q(1, 2)), sivri=.02, v0=.1, v1=.9)
    return s

@sac
def daginik():   # Yataktan kalkmış: her tutam ayrı yöne, tepede dikilmiş birkaç inatçı tutam
    s = Sac(35); s.kabuk(YAN_CIZ, lambda a, t: .05 + .07 * sm(.3, .6, t)); r = s.r.random
    for i, (q0, o) in enumerate(kocan(74)):
        g = math.radians(96 * o); k0 = yon(150, 16); a = nrm(np.cross(k0, [1, 0, 0])); b = np.cross(k0, a); d = nrm(k0 * math.cos(g) + (a * math.cos(math.radians(q0)) + b * math.sin(math.radians(q0))) * math.sin(g)); A, Q = azpo(d)
        if (MER + d * S(d))[1] < float(YAN_CIZ(A)) + .16: continue
        sp = (r() - .5) * 2.6; kalk = r() < .34; L = (.95 - .40 * o) * (.8 + .5 * r()); m0 = lambda e, t: nrm(e - k0 * e.dot(k0) + 1e-6) + np.cross(e, nrm(e - k0 * e.dot(k0) + 1e-6)) * sp * (1 - .6 * t) + np.array([0, -.3 * t, .3 * (abs(A) < 60)])
        h = (lambda t: -.04 + (.42 - .15 * o) * t ** 1.3 + .10 * math.sin(math.pi * t)) if kalk else kokte(-.05, .20 - .08 * o, .10); s.tutam(s.akit(d, m0, L, h, HN=8), yaprak(.155, .5, bel=.45, us=2.0), yaprak(.075, .55), s.renk(), ham=True, K=6, burgu=(r() - .5) * 1.4, sivri=.8)
    for a, po, L, e in ((168, 22, .72, (.25, 1, -.35)), (200, 30, .62, (-.5, .8, -.4)), (96, 40, .55, (.9, .6, .1)), (-100, 36, .60, (-1, .55, -.1)), (12, 30, .50, (.3, 1, .5))): p0 = P(a, po, -.02); n = nrm(p0 - MER); e = nrm(e); s.tutam([p0, p0 + n * L * .45, p0 + n * L * .5 + e * L * .5], yaprak(.20, .8, us=2.4), yaprak(.10, .7), 'acik', HN=8, K=6, sivri=.3)
    return s

def yay(s, m, n, R, r, tur=1.25, boy=.10, yer='orta', HN=11, K=5, faz=0, mat=SAC):   # tek kıvırcık bukle: yüzeyden kalkan yay
    n = nrm(n); a = nrm(np.cross(n, [.31, .2, 1])); b = np.cross(n, a); q = [m + (a * math.cos(faz + 6.283 * tur * t) + b * math.sin(faz + 6.283 * tur * t)) * R * (1 - .30 * t) + n * (boy * t) for t in np.linspace(0, 1, HN)]
    s.tutam(q, lambda t: r * (.7 + .3 * float(sm(0, .2, t))) * (1 if t < .85 else .8), lambda t: r * .9, yer, ham=True, K=K, dis=n, alt=1., sivri=.3)

@sac
def kivircik():  # Kıvırcık kısa: sıkı bukleler, boşluksuz
    s = Sac(37); s.kabuk(ERKEK, lambda a, t: .03 + .10 * sm(.15, .5, t), yer='kivir', KN=44, RN=8)
    for i, (q0, o) in enumerate(kocan(132)):
        g = math.radians(102 * o); k0 = yon(180, 12); a = nrm(np.cross(k0, [1, 0, 0])); b = np.cross(k0, a); d = nrm(k0 * math.cos(g) + (a * math.cos(math.radians(q0)) + b * math.sin(math.radians(q0))) * math.sin(g)); A, Q = azpo(d)
        if (MER + d * S(d))[1] < float(ERKEK(A)) + (.10 if abs(A) < 60 else .26): continue
        r = s.r.random; e = nrm(d + (r(3) - .5) * .9); yay(s, yuz(d, .10 - .04 * o + .05 * r()), e, .095 + .03 * r(), .056, .95 + .3 * r(), .10 + .08 * r(), YUV[i % 5], HN=8, K=4, faz=r() * 6.3)
    return s

@sac
def bukle():     # Dev bukle: düz taranmış saçın önünde alna düşen kocaman tek bukle
    s = Sac(39); taban(s); m = P(6, 50, .20); q = [P(180, 16, -.02), P(0, 4, .08), P(4, 24, .14)]; c0 = np.array([.06, .30, 1.10])
    for t in np.linspace(0, 1, 13): g = 1.9 - 2 * math.pi * 1.45 * t; R = .30 * (1 - .70 * t); q.append(c0 + [.10 * t, math.sin(g) * R, math.cos(g) * R * .92])
    for j, (dx, w, y) in enumerate(((0, .19, 'acik'), (-.15, .13, 'orta'), (.15, .13, 'koyu1'))): s.tutam([np.array(p) + [dx, 0, -.02 * abs(dx) * 10 * 0] for p in q], lambda t, w=w: w * (.45 + .55 * float(sm(0, .3, t))) * (1 - .45 * float(sm(.6, 1, t))), lambda t: .075 * (1 - .4 * t), y, HN=24, K=6, esnek=False, dis=None, sivri=.2)
    for k in range(5): x = (k - 2) / 2; s.tutam([P(180 - x * 60, 12, -.02), P(x * 80, 14, .07), P(x * 34, 32, .13), P(x * 20, 47, .13), P(x * 14, 58, .05)], yaprak(.17, .6, bel=.5, us=3), .085, YUV[k], HN=8, K=5, acik=True, sivri=.1)   # lülenin altını dolduran taban
    return s

@sac
def kalp_topuz():  # Kalp topuz: tepede kalp biçiminde topuz, pembe toka
    s = Sac(41); m, e = geri_tara(s, (180, 6)); e = np.array([0, 1., 0]); halka(s, m + e * .05, e, .16, .05, duz('#ff5fa2')); o = m + [0, .52, 0]; KN, RN = 30, 9; X, U = [], []
    for i in range(RN):
        p = math.pi * (i + .5) / RN - math.pi / 2; X.append([]); U.append([])
        for k in range(KN): t = 2 * math.pi * k / KN; hx = 16 * math.sin(t) ** 3 / 16; hy = (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) / 16; c = math.cos(p) ** .6; X[-1].append(o + [hx * .43 * c, (hy * c + .12 * (1 - c)) * .43, math.sin(p) * .21]); U[-1].append(uvyer('orta' if 1 else 0, abs(1 - 2 * k / KN) * .55, i / (RN - 1)))
    s.ag(X, U, True, (o + [0, .05, .215], uvyer('orta', .2, 1)), SAC, False, bas=(o + [0, .05, -.215], uvyer('orta', .2, 0)), ters=True)
    for y in (-1, 1):   # kalbin çevresini saran örtü tutamları
        for j in range(3): L = [o + [y * .03, -.42, (j - 1) * .10], o + [y * .30, -.12, (j - 1) * .15], o + [y * .44, .16, (j - 1) * .12], o + [y * .26, .36, (j - 1) * .10], o + [y * .05, .20, (j - 1) * .15]]; s.tutam(L, yaprak(.10, .5, us=2.4), .045, ('acik', 'koyu1', 'orta')[j], HN=12, K=5, esnek=False, dis=np.array([y, .2, (j - 1) * .8]), sivri=.1)
    return s

@sac
def anten():     # Uğur böceği antenleri: kısa akan saç, kırmızı benekli toplarıyla iki anten
    s = Sac(43); taban(s); SI, KR = duz('#1c1a22'), duz('#e2262f')
    for y in (-1, 1):
        q = [P(y * 60, 22, .02), P(y * 60, 22, .30), P(y * 60, 22, .52) + [y * .06, .10, .10], P(y * 60, 22, .52) + [y * .24, .26, .30]]; s.tutam(q, .038, .038, 'orta', HN=9, K=6, mat=SI, esnek=False, alt=1., sivri=.1); halka(s, P(y * 60, 22, .13), yon(y * 60, 22), .05, .035, SI, KN=10, K=5); c = np.array(q[-1]) + [y * .05, .07, .06]; topak(s, c, .145, KR, None, 14, 9)
        for v in ((0, .5, 1), (.8, .35, .5), (-.8, .35, .5), (.35, 1, -.1), (-.45, -.5, .8), (.6, -.4, .7), (0, .3, -1), (.95, 0, -.4), (-.95, .1, -.4)): v = nrm(v); topak(s, c + v * .128, np.array([.030, .030, .030]), SI, None, 6, 4, eks=v)
    return s
@sac
def brokoli():   # Brokoli: açık yeşil saplardan çıkan, tomurcuklu yeşil çiçek kümeleri
    s = Sac(45); K1, K2, SP = tel('#3f9a3c'), tel('#63bd4a'), tel('#a9d67a'); s.kabuk(cz((0, .30), (40, .30), (62, .12), (78, -.02), (100, -.05), (130, -.30), (180, -.42)), lambda a, t: .05 + .05 * sm(.1, .5, t), yer='kivir', mat=tel('#37893a'), KN=32, RN=6)
    for i, (q, o) in enumerate(kocan(27)):
        d = nrm(yon(q, 92 * o) + np.array([0, .12, -.05])); A, Q = azpo(d); R = .29 - .08 * o + .04 * s.r.random(); c = yuz(d, .20 - .10 * o); 
        if c[1] < (.32 if abs(A) < 60 else -.28): continue
        topak(s, c, np.array([R, R * .86, R]), (K1, K2)[i % 2], 'kivir', 10, 6, puruz=.05, eks=d, u=.45, esnek=o > .75)
        for j in range(3): v = nrm(d * 1.1 + (s.r.random(3) - .5) * 1.8); topak(s, c + v * R * .84, R * .36, K2, 'kivir', 6, 4, puruz=.05, eks=v, u=.16, esnek=o > .75)
    for a in (62, 96, 134, 226, 264, 298): s.tutam([P(a, 78, .02), P(a, 62, .10), P(a, 46, .18)], lambda t: .07 + .07 * t, lambda t: .06 + .04 * t, 'acik', HN=5, K=6, mat=SP, sivri=0)
    return s

@sac
def ibik():      # Tavuk ibiği: kısa akan saç, ortada parlak kırmızı, beş dilimli ibik
    s = Sac(47); taban(s); KN, X = 40, []; pr = lambda f: .10 + .50 * math.sin(math.pi * min(1, max(0, f * .92 + .08))) ** .7 * (1 - .15 * f) + .15 * abs(math.sin(math.pi * 5 * f)) ** .8
    for i in range(9):   # kesit: ince mercek, ortada kalın
        th = math.pi * i / 8 - math.pi / 2; row = []
        for k in range(KN + 1): f = k / KN; g = math.radians(-52 + 112 * f); d = np.array([0, math.cos(g), -math.sin(g)]); h = pr(f) * math.cos(th) ** .35 if abs(th) < 1.5707 else -.02; row.append(yuz(d, max(-.02, h)) + [math.sin(th) * .115 * (.75 + .25 * math.sin(math.pi * f)), 0, 0])
        X.append(row)
    X = np.array(X); s.ag(X, np.zeros(X.shape[:2] + (2,)), False, None, duz('#e3262e'), False, ters=True); return s

@sac
def spagetti():  # Spagetti (2026-12-23, Blender): demet demet makarna, tepede çatala sarılmış yuva, domates sosu, köfteler, fesleğen. Üretim: tool/karakter/blender/spagetti.py
    sys.path.insert(0, os.path.join(B, '..', '..', 'blender')); import spagetti as bl; s = Sac(49); r = s.r.random; c = cz((0, .20), (40, .20), (62, .0), (76, -.30), (100, -.34), (130, -.56), (180, -.66)); ekle = lambda V, U, T: s.p.append([V, U, T, DOKU, False])
    s.kabuk(c, lambda a, t: .05 + .04 * sm(.1, .5, t), mat=DOKU, KN=32, RN=5); p = s.p[-1]; p[4] = False; p[1] = bl.uv('d1', bl.AY(np.r_[np.repeat(np.arange(32)[None], (len(p[0]) - 1) // 32, 0).ravel(), 0] * .5), np.r_[np.repeat(np.linspace(.1, .9, (len(p[0]) - 1) // 32), 32), .95])
    def dem(Q, w, d, ad, HN, v0=0., v1=1., gn=bl.GN, dis=None, uc=True, ayna=None): t = np.linspace(0, 1, HN); M = cr(np.array(Q), t); ekle(*bl.demet(M, nrm(M - MER) if dis is None else dis(M), w * gn(t), d * gn(t), ad, v0, v1, uc, ayna))
    n = 25
    for kat in (0, 1):   # alt kat boşlukları kapatır, üst kat aralara oturur
        m = n if kat else 13
        for i in range(m):
            a = -180 + 360 * (i + .5 * kat) / m; on = abs(a) < 58; y1 = float(c(a)) + (.03 if on else .10 if 66 < abs(a) < 106 else -.08 - .16 * r()) + (.05 if on and i % 2 else 0) - (0 if kat else .02); g = 8 * (r() - .5); h = .085 + .045 * (i % 2) + .01 * r() if kat else .055; A = lambda t: a + g * math.sin(1.7 * t * math.pi + i); y0 = P(a, 24)[1]; q = [P(a + 20, 22, h + .02)]
            for t in (.30, .55, .78, 1.): q.append(PY(A(t) + 20 * (1 - t) ** 2, y0 + (y1 - y0) * t, h + .015 * math.sin(7 * t + i)))
            q.append(PY(A(1.) + (6 if i % 2 else -6), y1 - .05, h * .45)); L = float(np.linalg.norm(np.diff(cr(np.array(q), np.linspace(0, 1, 30)), axis=0), axis=1).sum()); dem(q, .128 if kat else .15, .080 if kat else .05, 'd%d' % ((i * 3 + kat) % 4), 9 if kat else 5, max(0, 1 - L / bl.BOY))
    for i in range(13):   # başıboş teller: uçları kıvrık
        a = -170 + 340 * (i + .3 * r()) / 12.; on = abs(a) < 58; y1 = float(c(a)) + (.15 if 34 < abs(a) < 78 else .04 if abs(a) < 106 else -.20 - .14 * r()); yo = 1 if i % 2 else -1; q = [P(a - 14 * yo, 46, .15)] + [PY(a - 14 * yo * (1 - t) + 4 * math.sin(6 * t + i), P(a, 46)[1] * (1 - t) + y1 * t, .165 + .01 * math.sin(5 * t)) for t in (.35, .7, 1.)] + [PY(a + 9 * yo, y1 - .05, .15), PY(a + 13 * yo, y1 + .02, .15)]
        s.tutam(q, .036, .036, 'orta', HN=9, K=4, mat=DOKU, alt=1., sivri=.02, esnek=False); W = s.p[-1][1]; k = np.r_[np.tile(np.arange(4), 9), 0]; W[:] = bl.uv('tel', bl.AY(k * .5) * .5, np.r_[np.repeat(np.linspace(0, 1, 9), 4), 1.])
    for kat, (R, y, w) in enumerate(((.70, .870, .135), (.55, 1.020, .125), (.38, 1.140, .115))):   # çatala sarılmış yuva: burgulu üç halka
        F = (6, 5, 4)[kat]; f = kat * 1.3; yol = lambda t: np.stack([R * np.sin(t + f), y + .022 * np.sin(3 * t + kat), R * np.cos(t + f) * 1.04 - .10], -1)
        for k in range(F): t = 2 * np.pi * (k + np.linspace(0, 1, 4)) / F; ekle(*bl.demet(yol(t), nrm(np.stack([np.sin(t + f), 1. + 0 * t, np.cos(t + f)], -1)), w, w * .88, 'ip', uc=False, teget=nrm(yol(t + .01) - yol(t - .01))))
    X, A, Q = bl.sos(); V = X.reshape(-1, 3); ekle(V, bl.sos_uv(A, Q).reshape(-1, 2), bl.temiz(V, bl.izgara(*X.shape[:2]), lambda m: m - [0, .9, -.1]))
    X, U = bl.kofte(); X = X.reshape(-1, 3); T = bl.temiz(X, bl.izgara(9, 13), lambda m: m)
    for a, R, y, b in ((-38, .27, 1.415, .20), (88, .27, 1.40, .19), (205, .25, 1.41, .20)): q = math.radians(a); k, z = math.radians(a * 1.7), .25; D = np.array([[math.cos(k), 0, math.sin(k)], [0, 1, 0], [-math.sin(k), 0, math.cos(k)]]) @ np.array([[1, 0, 0], [0, math.cos(z), -math.sin(z)], [0, math.sin(z), math.cos(z)]]); ekle(X @ D.T * b * [1.05, .95, 1.05] + np.array([R * math.sin(q), y, R * math.cos(q) - .10]), U.reshape(-1, 2).copy(), T)
    X, U = bl.yaprak()
    for a, b, e in ((24, .42, .35), (100, .38, .5), (-62, .36, .45), (190, .34, .4)):   # fesleğen: iki yüzü de görünür
        q = math.radians(a); d = nrm(np.array([math.sin(q), e, math.cos(q)])); yan = np.array([math.cos(q), 0, -math.sin(q)]); u = np.cross(d, yan); u = u * np.sign(u[1]); V = np.array([0, 1.47, -.09]) + (X[..., :1] * yan + X[..., 1:2] * d + X[..., 2:] * u).reshape(-1, 3) * b; T = bl.temiz(V, bl.izgara(*X.shape[:2]), lambda m: np.tile(u, (len(m), 1))); ekle(V + u * .004, U.reshape(-1, 2).copy(), T); ekle(V - u * .004, U.reshape(-1, 2).copy(), T[:, ::-1])
    return s

@sac
def gokkusagi():  # Gökkuşağı: alından enseye yedi renk yay yay taranmış kabarık saç, yanlar kısa
    s = Sac(51); s.kabuk(ERKEK, lambda a, t: .040 + .05 * sm(.3, .6, t), yer='kazima', KN=48, RN=8); RK = ['#e8384f', '#f5822a', '#f9d335', '#45b85a', '#2ea9df', '#3f62d6', '#8d4fd0']
    for k, c in enumerate(RK):
        x = (k - 3) / 3; h = .46 * (1 - .42 * abs(x) ** 2)
        for j in range(2):
            u = x * .62 + (j - .5) * .10; q = []
            for t in np.linspace(0, 1, 8): g = math.radians(-52 + 154 * t); d = nrm(np.array([u * (1.0 + .1 * math.sin(math.pi * t)), math.cos(g), -math.sin(g)])); q.append(yuz(d, -.10 + (h + .07 + .03 * j) * math.sin(math.pi * min(1, .03 + t * 1.0)) ** .6 * (1 - .45 * t)))
            q.append(q[-1] + np.array([u * .1, -.20, -.02 + .05])); s.tutam(q, lambda t: .125 * (.75 + .25 * float(sm(0, .2, t))) * max(.05, 1 - max(0, (t - .55) / .45) ** 2), yaprak(.10, .8, bel=.3, us=2.4), ('orta', 'acik')[j], HN=13, K=6, mat=tel(c), dis=[0, .2, 1] if 0 else None, sivri=.4)
    return s

@sac
def bulut():     # Bulut: yumuşak beyaz pofuduk kümeler, altı hafif mavi
    s = Sac(53); B1, B2 = duz('#ffffff'), duz('#dbe9fb'); s.kabuk(cz((0, .20), (40, .20), (62, .0), (80, -.22), (104, -.24), (130, -.44), (180, -.55)), lambda a, t: .08 + .06 * sm(.1, .5, t), mat=B2, KN=32, RN=6)
    for i, (q, o) in enumerate(kocan(38)):
        d = yon(q, 100 * o); A, Q = azpo(d); y = (MER + d * S(d))[1]
        if y < (.24 if abs(A) < 58 else -.30): continue
        R = (.34 - .14 * o) * (.85 + .35 * s.r.random()); topak(s, yuz(d, .10 + .10 * (1 - o)), np.array([R, R * .9, R]), B2 if y < -.05 else B1, None, 11, 7, eks=d, esnek=o > .6)
    for v, R in (((-.18, 1.12, .10), .30), ((.24, 1.16, -.06), .33), ((.02, 1.34, 0), .24)): topak(s, np.array(v), R, B1, None, 12, 8)
    return s

@sac
def tuy_topuz():  # Tüy top topuzu: topuzun üstünde açılan badminton topu tüyleri
    s = Sac(55); m, e = geri_tara(s, (180, 6)); e = np.array([0, 1., -.08]); e = nrm(e); halka(s, m + e * .05, e, .17, .05, duz('#8a5bd6')); sarmal(s, m + e * .24, e, .27, 7, kal=.5); o = m + e * .44; halka(s, o - e * .01, e, .15, .035, duz('#f4f1ea')); a = nrm(np.cross(e, [0, 0, 1])); b = np.cross(e, a); TU, CZ = duz('#fbfaf5'), duz('#d9d4c6')
    for k in range(14):
        g = 2 * math.pi * k / 14; v = a * math.cos(g) + b * math.sin(g); q = [o + v * .12, o + v * .18 + e * .20, o + v * .27 + e * .42, o + v * .37 + e * .66]; s.tutam(q, lambda t: .018 + .075 * float(sm(.30, .55, t)) * (1 - .35 * max(0, (t - .8) / .2) ** 2), .012, 'orta', HN=8, K=6, mat=TU, dis=v, esnek=False, burgu=.25, sivri=.12, alt=1.); s.tutam(q[:3] + [q[3] - e * .02], .013, .016, 'orta', HN=4, K=4, mat=CZ, dis=v, esnek=False, alt=1., sivri=0)
    for h, R in ((.17, .172), (.30, .222)): halka(s, o + e * h, e, R, .010, CZ, KN=20, K=4)
    return s

def simsek(s, YOL, SAT, der, mat, C=9, dal=9, egim=0.):   # şimşek biçimli perçem: SAT satırlar (boy, sol, sağ), der(t) yarı derinlik. Çevresi C kalın tutam, aralarında oluk. Dönüş: yüzeyde (boy, açı, yükseklik) → nokta
    L = []
    for (a, l0, r0), (b, l1, r1) in zip(SAT, SAT[1:]): n = max(1, int(round(abs(b - a) * dal))); L += [(a + (b - a) * k / n, l0 + (l1 - l0) * k / n, r0 + (r1 - r0) * k / n) for k in range(n)]
    L.append(SAT[-1]); YOL = np.array(YOL, float); us = lambda q: math.copysign(abs(q) ** .72, q)
    def nok(t, l, r, th, k, h=0.):
        w = (r - l) / 2; t = float(np.clip(t + egim * ((l + r) / 2 + w * us(math.cos(th))) * math.sin(math.pi * min(1, t * 1.05)), 0, 1)); p = cr(YOL, np.array([t]))[0]; q = cr(YOL, np.array([min(1, t + .02)]))[0] - cr(YOL, np.array([max(0, t - .02)]))[0]; n = nrm(np.cross([1., 0, 0], q)); w = (r - l) / 2
        return p + np.array([(l + r) / 2 + (w * k + h) * us(math.cos(th)), 0, 0]) + n * (der(t) * k + h) * us(math.sin(th))
    for c in range(C):
        a, b = 2 * math.pi * c / C, 2 * math.pi * (c + 1) / C; TH = ((a, .90), (a * .78 + b * .22, 1.04), (a * .5 + b * .5, 1.10), (a * .22 + b * .78, 1.04), (b, .90))
        s.ag([[nok(t, l, r, th, k) for th, k in TH] for t, l, r in L], [[uvyer('acik', abs(k - 2) / 2 * .9 + .05, t) for k in range(5)] for t, _, _ in L], False, None, mat, esnek=False, ters=True)
    A = np.array(SAT, float); return lambda t, th, h: nok(t, float(np.interp(t, A[:, 0], A[:, 1])), float(np.interp(t, A[:, 0], A[:, 2])), th, 1., h)

@sac
def yildirim(ham=False):  # Yıldırım perçem (2026-12-23, Blender): iki ucu sivri dolgun tutamlardan şimşek; tel tel yüksek modelden pişmiş normal, gölge ve renk. Üretim: tool/karakter/blender/yildirim.py
    s = Sac(57); taban(s); z = np.load(os.path.join(B, '..', '..', 'blender', 'yildirim.npz')); s.p.append([z['V'].astype(float), z['U'].astype(float), z['T'].astype(int), DOKU, False]); s.n = {id(s.p[-1][0]): z['N'].astype(float)}
    m = np.array([-.18, 0, .58])   # dibini saran, kökten kalkıp şimşeğe yaslanan saç rengi tutamlar
    for kat, n, y1, r1, w in ((0, 9, 1.04, .33, .150), (1, 10, .92, .40, .165)):
        for k in range(n):
            a = 2 * math.pi * (k + .5 * kat) / n; e = np.array([math.sin(a), 0, math.cos(a) * .80]); g = m + e * (.40 + .16 * kat); d = nrm(np.array([g[0], .80 - .25 * kat, g[2]]) - MER); k0 = yuz(d, -.04); yy = y1 + .13 * ((k * 3) % 4) / 3 - .10 * max(0, -math.cos(a)); eg = .22 * (yy - .7)
            q = [k0, yuz(d, .10 - .05 * kat) + e * .02, m + e * (r1 + .10) + [eg * .35, (k0[1] + yy) / 2 + .03, .04], m + e * r1 * .92 + [eg, yy, .07]]; s.tutam(q, yaprak(w, .7, bel=.35, us=1.9), yaprak(.070, .8, bel=.35), YUV[(k * 3 + kat) % 5], HN=6, K=6, dis=e + [0, .25, 0], esnek=False, sivri=.6)
    return s

def sakak(s, yan, yon_, L):   # şakakta çizgiden geriye taranmış iki sıra tutam (yanlar çıplak kabuk kalmasın)
    for y in yan:
        for kat, dy in enumerate((.05, .24, .44)):
            for k in range(5 - kat): a = y * (45 + 10 * k + 4 * kat); s.tutam(s.akit(nrm(PY(a, float(YAN_CIZ(a)) + dy) - MER), yon_, L * (.85 + .3 * s.r.random()), kokte(-.015, .10, .06), HN=8), yaprak(.13, .4, bel=.5, us=1.9), yaprak(.05, .5), YUV[(k * 2 + kat) % 5], ham=True, K=5, acik=True, sivri=.5)

@sac
def afro():      # Afro: yuvarlak, kabarık; yüzeyi birbirine kaynayan sıkı kıvırcık lüleler
    s = Sac(61); c = cz((0, .20), (40, .20), (62, .02), (78, -.24), (100, -.26), (130, -.50), (180, -.60)); m = np.array([0, .34, -.08]); R0 = 1.42
    def yk(d):   # yönden kabarıklık: büyük küre, saç çizgisine doğru yumuşakça başa iner
        o = MER - m; b = float(d @ o); t = -b + math.sqrt(max(0, b * b - float(o @ o) + R0 * R0)); y = (MER + d * S(d))[1]; A, _ = azpo(d); return .06 + max(0, t - float(S(d)) - .06) * float(sm(-.02, .55, y - float(c(A))))
    KN = 96; ts = np.r_[0, 0, .02, .055, np.linspace(.095, 1, 31)]; az = np.arange(KN) * 360. / KN; az = np.where(az > 180, az - 360, az); D0 = [nrm(PY(a, float(c(a))) - MER) for a in az]; X, U = [], []
    TP = np.array([yon(q + 9 * (s.r.random() - .5), 122 * o) for q, o in kocan(150)]); B = .85 + .3 * s.r.random(len(TP)); tes = lambda x: 1 - abs(x % 2 - 1)
    def lule(d): a = np.degrees(np.arccos(np.clip(TP @ d, -1, 1))) / 10.5; return .25 * float((B * np.sqrt(np.maximum(0, 1 - a * a))).max())
    for i, t in enumerate(ts):
        row = []
        for d0 in D0:
            T = min(t, .985); w = math.acos(np.clip(d0[1], -1, 1)); d = nrm(d0 * math.sin((1 - T) * w) + np.array([0, 1., 0]) * math.sin(T * w)); row.append(yuz(d, -.03 if i == 0 else yk(d) - .17 + lule(d) * (.35 if i == 1 else .75 if i == 2 else 1)))
        X.append(row); U.append([uvyer('kivir', tes(abs(a) / 30.), tes(t * 5)) for a in az])
    return s.ag(X, U, True, (np.mean(X[-1], 0), uvyer('kivir', .5, 1.)))

@sac
def uzay():      # Uzay topuzu: ortadan ayrık, tepede iki yanda dolanmış topuz
    s = Sac(63); s.kabuk(YAN_CIZ, lambda a, t: .05 + .035 * sm(.2, .6, t), KN=44, RN=8)
    for y in (-1, 1):
        m = P(y * 96, 34, .08); e = nrm(m - MER + np.array([0, .12, 0])); ku = nrm(m - MER)
        for k in range(12):   # ön, yan ve enseden topuza taranmış tutamlar
            a = y * (8 + 164 * (k + .5) / 12); d0 = nrm(PY(a, YAN_CIZ(a) + .03) - MER); D = [nrm(d0 * (1 - t) + ku * t) for t in (0, .33, .66, .94)]; s.tutam([yuz(v, h) for v, h in zip(D, (.012, .075, .10, .10))], lambda t: .15 * (1 - .60 * t) * float(sm(-.3, .2, t)), .05, YUV[(k * 2) % 5], HN=8, K=5, acik=True, sivri=.1)
        for k in range(5):   # ayrım çizgisinden
            g = math.radians(-46 + 104 * k / 4); d0 = nrm(np.array([y * .03, math.cos(g), -math.sin(g)])); D = [nrm(d0 * (1 - t) + ku * t) for t in (0, .4, .92)]; s.tutam([yuz(v, h) for v, h in zip(D, (-.01, .11, .10))], yaprak(.20, .45, bel=.35, us=3), .055, YUV[(k * 2 + 1) % 5], HN=6, K=5, acik=True, sivri=.05)
        halka(s, m + e * .05, e, .17, .045, duz('#35c4d7')); sarmal(s, m + e * .27, e, .31, 8)
        s.tutam([P(y * 36, 60, .02), P(y * 46, 66, .10), PY(y * 54, -.10, .10), PY(y * 58, -.44, .07)], yaprak(.05, .5, bel=.4), yaprak(.03, .6), 'acik', HN=8, K=5, sivri=.4)
    return s

@sac
def pompadur():  # Pompadur: önden geriye dönen kabarık rulo, yanlar arkaya yatırılmış
    s = Sac(65); s.kabuk(YAN_CIZ, lambda a, t: .04 + .06 * sm(.3, .6, t))
    def ak(e, t): g = float(sm(-.1, .75, -e[2])); return np.array([-e[0] * (.55 + .5 * g), -.12 - .95 * g - .3 * t, -1.05 + 1.0 * g])   # yanlar geriye, arka aşağı akar
    for sira, (po, n, L) in enumerate(((112, 8, .46), (94, 11, .74), (74, 12, 1.0), (54, 10, 1.15), (34, 7, 1.2))):
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n * 2 - 1; a = 180 + x * (92 if sira == 0 else 126) + 7 * (s.r.random() - .5); d = yon(a, po + 12 * (s.r.random() - .5)); A, _ = azpo(d)
            if (MER + d * S(d))[1] < float(YAN_CIZ(A)) + .10: continue
            s.tutam(s.akit(d, ak, L * (.85 + .3 * s.r.random()), kokte(-.05, .11, .03), HN=9), yaprak(.175, .4, bel=.40, us=1.8), yaprak(.055, .5), YUV[(k * 2 + sira) % 5], ham=True, K=5, acik=True, sivri=.6)
    sakak(s, (-1, 1), ak, .80)
    for k in range(7): x = (k - 3) / 3; s.tutam([P(x * 46, 50, -.02), P(x * 50, 36, .30 * (1 - .3 * x * x)), P(x * 80, 14, .34 * (1 - .3 * x * x)), P(180 - x * 60, 26, .05)], yaprak(.20, .8, bel=.4, us=3), .15, 'koyu1', HN=7, K=6, sivri=.05)   # rulonun içi dolu
    for kat in (0, 1):  # rulo: alından yükselip geriye kıvrılır
        n = 9 - kat
        for k in range(n):
            x = ((k + .5) / n * 2 - 1); h = (.62 - .17 * kat) * (1 - .30 * x * x); q = [P(x * 48, 58 - 3 * abs(x), -.03), P(x * 50, 57, .20 - .05 * kat) + [0, .06, .05], P(x * 52, 44, h * .86) + [0, .05, .06], P(x * 58, 24, h * 1.02), P(x * 90, 12, h * .72) if abs(x) > .2 else P(x * 90, 8, h * .74), P(180 - x * 60, 18, h * .36), P(180 - x * 40, 34, .07)]
            s.tutam(q, yaprak(.17, .75, bel=.35, us=2.8), yaprak(.11, .6, bel=.35), YUV[(k * 2 + kat) % 5], HN=12, K=6, sivri=.3)
    return s

@sac
def ananas():    # Ananas: iki yanı kısa, tepede tokadan fışkıran yaprak yaprak tutamlar
    s = Sac(67); m, e = geri_tara(s, (180, 4), oluk=.7); e = nrm(np.array([0, 1., -.04])); halka(s, m + e * .05, e, .20, .055, duz('#f2b93c')); o = m + e * .02
    a = nrm(np.cross(e, [0, 0, 1])); b = np.cross(e, a)
    for kat, (n, R, h, w, dn) in enumerate(((5, .10, .92, .17, .10), (8, .32, .78, .20, .28), (9, .54, .54, .21, .46), (10, .68, .24, .19, .52))):   # içte dik, dışta dışa devrilen yapraklar
        for k in range(n):
            g = 2 * math.pi * (k + .5 * (kat % 2) + .3 * s.r.random()) / n; v = a * math.cos(g) + b * math.sin(g); hh = h * (.9 + .2 * s.r.random()); q = [o + v * .08, o + v * (.12 + R * .25) + e * .26, o + v * (.10 + R * .72) + e * (.28 + hh * .55), o + v * (.10 + R + dn * .25) + e * (.20 + hh)]
            s.tutam(q, yaprak(w, .5, bel=.5, us=2.3), yaprak(.07, .6), YUV[(k + kat * 2) % 5], HN=8, K=6, dis=nrm(v * .8 + e * .35), esnek=False, sivri=.6)
    return s

@sac
def ruzgar():    # Rüzgâr tüneli: bütün saç yandan esen rüzgârla tek yöne savrulmuş
    s = Sac(69); s.kabuk(YAN_CIZ, lambda a, t: .05 + .06 * sm(.2, .6, t)); r = s.r.random; RZ = nrm([.72, .16, -.68])   # esme yönü: karşıdan sağa ve arkaya
    for i, (q0, o) in enumerate(kocan(84)):
        g = math.radians(112 * o); k0 = yon(-34, 26); a = nrm(np.cross(k0, [0, 0, 1])); b = np.cross(k0, a); d = nrm(k0 * math.cos(g) + (a * math.cos(math.radians(q0)) + b * math.sin(math.radians(q0))) * math.sin(g)); A, Q = azpo(d); y0 = (MER + d * S(d))[1] - float(YAN_CIZ(A))
        if y0 < .06: continue
        kar = float(d @ RZ); L = (.72 + .34 * r()) * (.7 + .3 * min(1, y0 / .4)); n = d; dl = np.array([0, .10 * math.sin(i * 1.7), 0])
        if kar > .05:   # rüzgâr altı: uçlar baştan kopup savrulur
            p = yuz(d, -.03); t0 = nrm(RZ - d * kar); s.tutam([p, p + n * .14 + t0 * L * .25, p + n * .20 + t0 * L * .45 + RZ * L * .22, p + n * .16 + t0 * L * .56 + RZ * L * .58 + dl], yaprak(.165, .55, bel=.4, us=1.8), yaprak(.08, .6), s.renk(), HN=8, K=6, sivri=.7)
        else: s.tutam(s.akit(d, lambda e, t: RZ + dl, L * 1.25, kokte(-.05, .15, .12), HN=8), yaprak(.165, .45, bel=.45, us=2.2), yaprak(.07, .5), s.renk(), ham=True, K=5, acik=True, sivri=.6)
    for k in range(15): a = 78 + 204 * k / 14; d = nrm(PY(a, float(YAN_CIZ(a if a < 180 else a - 360)) + .05) - MER); s.tutam(s.akit(d, lambda e, t: RZ + np.array([0, -.10 + .05 * (k % 3), 0]), .62, kokte(-.03, .09, .10), HN=7), yaprak(.13, .45, bel=.45, us=2.), yaprak(.05, .5), YUV[(k * 2) % 5], ham=True, K=5, acik=True, sivri=.6)
    sakak(s, (-1, 1), lambda e, t: RZ + np.array([0, .05, 0]), .78)
    for k, (a, po, L) in enumerate(((-52, 56, 1.0), (-30, 58, 1.05), (-8, 58, 1.0), (14, 56, .95), (-38, 38, 1.1), (-6, 38, 1.1), (30, 40, .9))):   # perçem: alından yana doğru savrulan uzun tutamlar
        d = yon(a, po); p = yuz(d, -.04); t0 = nrm(np.array([1., .25, -.15]) - d * float(d @ np.array([1., .25, -.15]))); W = nrm([1., .16, -.30]); kv = .06 * (-1) ** k
        s.tutam([p, p + d * .20 + t0 * L * .26, p + d * .25 + t0 * L * .60, yuz(nrm(p + t0 * L * .72 - MER), .26) + W * L * .20, yuz(nrm(p + t0 * L * .72 - MER), .26) + W * L * .46 + [0, kv, 0]], yaprak(.17, .5, bel=.4, us=1.9), yaprak(.085, .5), ('acik', 'orta', 'koyu1')[k % 3], HN=10, K=6, sivri=.7)
    return s

@sac
def alev():      # Alev: kökü kırmızı, ortası turuncu, ucu sarı, yukarı yalayan alev dilleri
    s = Sac(71); K1, K2, K3 = tel('#e23a1c'), tel('#ff7a1f'), tel('#ffc93a'); c = cz((0, .22), (40, .22), (62, .02), (78, -.22), (100, -.24), (130, -.46), (180, -.56)); s.kabuk(c, lambda a, t: .06 + .06 * sm(.1, .5, t), yer='kabuk', mat=K1, KN=40, RN=7); r = s.r.random
    for kat, (y0, n, L, w) in enumerate(((.03, 23, .60, .15), (.26, 19, .66, .17))):   # çizgiden yukarı yalayan, başa yatık diller
        for k in range(n):
            a = 360 * (k + .5 * kat) / n; a = a - 360 if a > 180 else a; d = nrm(PY(a, float(c(a)) + y0) - MER); g = (.35 if (k + kat) % 2 else -.35); s.tutam(s.akit(d, lambda e, t: np.array([0, 1., -.05]) + np.cross(e, [0, 1, 0]) * g * math.cos(5 * t), L * (.8 + .4 * r()), kokte(-.04, .10, .10 + .10 * kat), HN=8), yaprak(w, .5, bel=.35, us=1.7), yaprak(.065, .5), 'orta', ham=True, K=5, acik=True, mat=K1 if kat == 0 or k % 3 else K2, sivri=.7)
    for sira, (po, n, L, w, mt) in enumerate(((50, 12, .74, .20, K2), (26, 7, .96, .22, K2), (6, 4, 1.10, .20, K3))):
        for k in range(n):
            x = (k + .5 * (sira % 2) + .3 * r()) / n; a = 360 * x; d = yon(a, po)
            if (MER + d * S(d))[1] < c(a if a < 180 else a - 360) + .04: continue
            ll = L * (.8 + .4 * r()); p = yuz(d, -.04); ya = nrm(np.cross(d, [0, 1, .01])) * (1 if k % 2 else -1); Y = np.array([0, 1., -.10]); q = [p, p + d * .15 + Y * ll * .18 + ya * .05, p + d * .17 + Y * ll * .48 - ya * .07, p + d * .08 + Y * ll * .76 + ya * .05, p + d * .02 + Y * ll - ya * .03]
            s.tutam(q, yaprak(w, .6, bel=.3, us=1.5), yaprak(.11, .6, bel=.3), 'orta', HN=9, K=6, mat=mt, dis=d + [0, .01, 0], esnek=False, sivri=.6)
            if sira < 2 and k % 2 == 0: s.tutam([v + d * .07 for v in np.array(q)[:4]], yaprak(w * .55, .5, bel=.35, us=1.6), yaprak(.09, .5), 'acik', HN=7, K=5, mat=K3, dis=d + [0, .01, 0], esnek=False, sivri=.8)
    return s

@sac
def geriye():    # Geriye taralı: yanlar kısa, üstü alından enseye düz geriye taranmış; önde hafif kabarık, ıslak parlaklıkta
    s = Sac(73); s.kabuk(ERKEK, lambda a, t: .04 + .045 * sm(.3, .6, t), yer='kazima', us=1.)
    def ak(e, t): g = float(sm(-.2, .7, -e[2])); return np.array([-e[0] * (.30 + .45 * g), -.08 - .85 * g - .25 * t, -1.1 + .95 * g])   # üst düz geriye, arkada enseye iner
    for sira, (po, n, L, h) in enumerate(((60, 9, 1.55, .14), (44, 9, 1.50, .12), (28, 8, 1.40, .10), (12, 6, 1.25, .08), (100, 9, .50, .05), (82, 11, .78, .07), (62, 11, 1.0, .08), (40, 9, 1.1, .09), (20, 6, 1.1, .09))):
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n * 2 - 1; a = x * (46 if sira < 4 else (110, 110, 100, 90, 80)[sira - 4]) + 6 * (s.r.random() - .5); a = a if sira < 4 else 180 + a; d = yon(a, po + 8 * (s.r.random() - .5)); A, _ = azpo(d)
            if (MER + d * S(d))[1] < float(ERKEK(A)) + .06: continue
            s.tutam(s.akit(d, ak, L * (.88 + .25 * s.r.random()), kokte(-.05, h * (1 - .25 * abs(x)), .03), HN=10), yaprak(.18, .45, bel=.40, us=2.0), yaprak(.05, .5), ('acik', 'orta', 'koyu1', 'orta', 'koyu2')[(k * 2 + sira) % 5], ham=True, K=5, acik=True, sivri=.5)
    for k in range(10):   # alın çizgisi: kökten kalkıp hemen geriye yatan ön sıra (alın boş kabuk kalmasın)
        x = (k + .5) / 10 * 2 - 1; d = nrm(PY(x * 50, float(ERKEK(x * 50)) + .05) - MER); s.tutam(s.akit(d, ak, 1.6, kokte(-.04, .16 * (1 - .3 * x * x), .05), HN=12), yaprak(.20, .4, bel=.4, us=2.2), yaprak(.06, .5), ('acik', 'orta')[k % 2], ham=True, K=6, acik=True, sivri=.4)
    sakak(s, (-1, 1), ak, .80)
    return s

@sac
def alt():       # Şapka altı: başa yapışık kısa kesim; favori ve ensede kısa tutamlar
    s = Sac(59); s.kabuk(ERKEK, lambda a, t: .046 + .006 * sm(.1, .4, t), KN=48, RN=13, yer='kabuk')
    for j, (y, n, L, ac) in enumerate(((.10, 15, .44, 112), (-.12, 13, .40, 84), (-.32, 11, .30, 62))):
        for k in range(n): x = (k + .5 * (j % 2) + .25) / n * 2 - 1; a = 180 + x * ac; g = (s.r.random() - .5) * .5; s.tutam(s.akit(nrm(PY(a, y) - MER), lambda e, t: np.array([g, -1., 0]), L * (.85 + .3 * s.r.random()), kokte(-.03, .03, .02), HN=6), yaprak(.12, .5, us=2.2), .026, YUV[(k * 2 + j) % 5], ham=True, K=5, acik=True, sivri=.4)
    return s
@sac
def alt_kuyruk():  # At kuyruğunun şapkalı hâli (2026-12-23): aynı tarama, tokası ensede; kepin ve siperin altından iner
    s = Sac(9); KU = (180, 99); m = P(*KU, .07); e = nrm(yon(180, 104)); s.kabuk(YAN_CIZ, lambda a, t: .045 + .015 * math.sin(math.pi * t), kutup=KU, KN=60, RN=10, oluk=.55, olukn=30, us=1)
    for k in range(18):
        a = -150 + 300 * (k + .5) / 18; d0 = nrm(PY(a, YAN_CIZ(a) + .03) - MER) if abs(a) > 60 else yon(a, 62); d1 = yon(*KU); D = [nrm(d0 * (1 - t) + d1 * t) for t in (0, .33, .66, .93)]; q = [yuz(d, h) for d, h in zip(D, (.010, .045, .055, .065))]
        s.tutam(q, lambda t: .14 * (1 - .62 * t) * float(sm(-.25, .2, t)), lambda t: .040, YUV[k % 5], HN=8, K=6, sivri=.1)
    halka(s, m + e * .05, e, .125, .050, duz('#e8434f')); tb = m + e * .02
    for k in range(8):
        a = k * 2 * math.pi / 7; o = 0 if k == 7 else 1; b = np.array([math.cos(a), 0, 0]) * .08 * o + nrm(np.cross(e, [1, 0, 0])) * math.sin(a) * .08 * o; g = np.array([math.cos(a) * .15, 0, math.sin(a) * .10]) * o; u = -1.36 - .07 * (k % 3) - (0 if o else .10)
        q = [tb + b * .8, m + e * .20 + b * 1.3, np.array([0, -.66, -1.20]) + g, np.array([0, -1.02, -1.14]) + g * 1.1, np.array([.03, u, -1.00]) + g * .6]
        s.tutam(q, yaprak(.140, .4, bel=.45, us=2.4), yaprak(.11, .5, bel=.45, us=2.4), ('orta', 'koyu1', 'acik', 'koyu2')[k % 4], HN=10, K=7, esnek=False, dis=nrm([math.cos(a) * o, .15, -.6 - math.sin(a) * .4 * o]), sivri=.4)
    return s

if __name__ == '__main__':
    for a in sys.argv[1:] or T: s = T[a](); yaz(os.path.join(AKS, 's_%s.bytes' % a), s); print(a, *s.bilgi(), os.path.getsize(os.path.join(AKS, 's_%s.bytes' % a)))
