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
def kisa():      # Kısa kesim: yanlar kısa, üstü tepeden öne ve arkaya akan dokulu tutamlar, ense makineyle inceltilmiş
    s = Sac(3); s.kabuk(ERKEK, lambda a, t: .022 + .07 * sm(.3, .62, t), yer='kazima', us=1.)
    for sira, (z0, n, gen, L, h) in enumerate(((.55, 7, .86, .50, .15), (.28, 8, .92, .62, .18), (-.02, 8, .92, .68, .20), (-.34, 8, .88, .70, .19), (-.66, 7, .74, .70, .15), (-.95, 6, .56, .62, .10))):   # hepsi öne taranır; arka sıralar makine izinin üstünden başlar
        for k in range(n):
            r = s.r.random; x = (k + .5 * (sira % 2) + .25 + .35 * (r() - .5)) / n * 2 - 1; d = nrm(np.array([x * gen, .92 - .28 * abs(x), z0 + .10 * (r() - .5)])); g = (r() - .5) * .5 - x * .12 + .2
            q = s.akit(d, lambda e, t: np.array([g + x * .35 * t, -.1 - .25 * t, 1.]), L * (.88 + .3 * r()), kokte(-.05, h * (1 - .25 * abs(x)) + .03 * r(), .07), HN=8); s.tutam(q, yaprak(.16, .5, bel=.5, us=2.4), yaprak(.075, .5), YUV[(k + sira * 2) % 5], ham=True, K=5, acik=True, sivri=.7)
    return s

@sac
def yan():       # Yandan ayrık: solda çizgi, tutamlar çizgiden kalkıp sağa yatar
    s = Sac(5); s.kabuk(YAN_CIZ, lambda a, t: .04 + .05 * sm(.3, .6, t)); girdap(s, (172, 18), 84, 10, 92, lambda o: .72 - .28 * o, lambda o: .11 - .05 * o, w=.15, uc=.045, sap=-.3, sec=lambda a, p: abs(a) > 84 and p < 84)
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
    s = Sac(7); s.kabuk(ERKEK, lambda a, t: .03 + .06 * sm(.35, .6, t), yer='kazima')
    for sira, (po, n, y1, ac) in enumerate(((20, 7, -.95, 56), (32, 7, -1.35, 58), (46, 8, -1.66, 52))):   # ense: tepeden kat kat uzayan, uçları dışa kıvrık
        for k in range(n):
            x = (k + .5 * (sira % 2) + .25) / n * 2 - 1; a = 180 + x * ac; y = y1 + .30 * abs(x) ** 2 + .22 * (s.r.random() - .5); ic = 2 - sira; dz = np.array([math.sin(math.radians(a)), 0, math.cos(math.radians(a))])
            gz = (s.r.random() - .5) * 11; yn = lambda g: np.array([math.sin(math.radians(a + g)), 0, math.cos(math.radians(a + g))])   # hafif dalga: levha gibi durmasın
            q = [P(180 + x * ac * 1.2, po, -.03), P(a + gz, po + 26, .15 + .02 * ic), PY(a - gz, -.30, .12 + .035 * ic), np.array([0, (y - .55) / 2, 0]) + yn(gz) * (.95 + .05 * ic), np.array([0, y + .20, 0]) + yn(-gz * .6) * (.97 + .06 * ic), np.array([0, y, 0]) + yn(-gz * 1.6 + 7 * x) * (1.15 + .06 * ic)]
            s.tutam(q, yaprak(.21, .3, bel=.35, us=1.9), yaprak(.10, .5, bel=.4), YUV[(k * 2 + sira) % 5], HN=12, K=6, sivri=.4)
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
        a = k * 2 * math.pi / 8; o = 0 if k == 8 else 1; b = np.array([math.cos(a), 0, 0]) * .10 * o + nrm(np.cross(e, [1, 0, 0])) * math.sin(a) * .10 * o; u = -1.30 - .22 * (k % 3) * .5 - (0 if o else .18); g = np.array([math.cos(a) * .22, 0, math.sin(a) * .15]) * o
        q = [tb + b * .8, m + e * .22 + b * 1.4 + [0, .06, 0], np.array([0, .05, -1.45]) + g * 1.25, np.array([0, -.62, -1.50]) + g * 1.35, np.array([.05, u, -1.26]) + g * .8 - [0, 0, .10 * o * abs(math.sin(a))]]
        s.tutam(q, yaprak(.165, .4, bel=.45, us=2.4), yaprak(.13, .5, bel=.45, us=2.4), ('orta', 'koyu1', 'acik', 'koyu2')[k % 4], HN=12, K=7, esnek=False, dis=nrm([math.cos(a) * o, .15, -.6 - math.sin(a) * .4 * o]), sivri=.4)
    return s

def plait(s, Q, R, n, HN, mat=SAC, esnek=False, K=5, son=.75, dis=None):   # üç kollu saç örgüsü: kollar birbirinin üstünden geçer
    t = np.linspace(0, 1, HN); M = cr(Q, t); Tn = nrm(np.gradient(M, axis=0)); N = np.zeros_like(M); a = nrm(M[0] - MER) if dis is None else np.asarray(dis, float); N[0] = nrm(a - Tn[0] * a.dot(Tn[0]))
    for i in range(1, HN): N[i] = nrm(N[i - 1] - Tn[i] * N[i - 1].dot(Tn[i]))
    Bn = np.cross(Tn, N); r = R * (1 - (1 - son) * t)
    for k in range(3): f = 2 * np.pi * (t * n + k / 3); q = M + Bn * (r * .62 * np.sin(f))[:, None] + N * (r * .42 * np.sin(2 * f))[:, None]; s.tutam(q, lambda x: R * .60 * (1 - (1 - son) * x), lambda x: R * .46 * (1 - (1 - son) * x), ('orta', 'acik', 'koyu1')[k], K=K, mat=mat, ham=True, esnek=esnek, alt=.9, sivri=.1, us=.8)

@sac
def orgu():      # Örgülü: önden enseye dokuz sıra kabartma örgü, uçları ensede sarkar
    s = Sac(11); s.kabuk(YAN_CIZ, lambda a, t: .025 + .03 * sm(.4, .8, t), KN=48, RN=10, yer='kazima', us=1.)
    for k in range(9):
        x = (k - 4) / 4; a0 = x * 60; on = nrm(PY(a0, YAN_CIZ(a0) + .03) - MER); L = []
        for t in np.linspace(0, 1, 7):   # önden arkaya yay; yanlarda kulağın üstünden döner
            y = np.array([x * (.86 + .10 * math.sin(math.pi * t)) * (1 - .32 * t), 0, math.cos(math.pi * t)]); h = math.sin(math.pi * min(1, t * 1.0)); d = nrm(on * (1 - t) ** 2 * 1.2 + nrm([x * .72, 1.0 - .35 * abs(x), -.05]) * 2 * t * (1 - t) * 1.15 + yon(180 - x * 46, 96 + 4 * abs(x)) * t ** 2 * 1.2); L.append(d)
        L = np.array(L); q = yuz(L, .045); son = L[-1]; dz = nrm([son[0], 0, son[2]]); e = q[-1]; q = np.r_[q, [e + [0, -.24, 0] + dz * .10, e + [0, -.50 - .12 * (1 - abs(x)), 0] + dz * .12]]
        plait(s, q, .11, 5, 28, K=4, esnek=True, son=.7)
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
if __name__ == '__main__':
    for a in sys.argv[1:] or T: s = T[a](); yaz(os.path.join(AKS, 's_%s.bytes' % a), s); print(a, *s.bilgi(), os.path.getsize(os.path.join(AKS, 's_%s.bytes' % a)))
