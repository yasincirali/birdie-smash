# Ayakkabı kalıbı (2026-12-22, yasin: "Ayakkabılar el ayak bilekleri şort tişört ve bitişleri anatomiye uygun olmalı").
# Eski dolap ayakkabıları (ozel_aksesuar.py tur 4) tepeye daralan koniydi: bilek ağzı ayağın ortasındaydı (z -.16, gerçek bilek -.25),
# yarıçapı çoraptan dardı, çorap topuğun arkasından çıkıyordu. Burada saya gerçek ayakkabı gibi örülür: taban izinden (topuk dar, tarak
# geniş, burun yuvarlak) bilek ağzına giden eğriler; burun alçak başlar, ayak üstünden bileğe yükselir, topuk neredeyse diktir.
#
# Çerçeve Aksesuar.Ayak ile aynı: köken ekipman ayakkabısının tabanı ortası, +y yukarı, +z burun, birim = ayakkabı boyu. Burada x de boy
# biriminde yazılır (oranlar insan ayağından okunsun), yazarken EN'e bölünür (oyunda x ayakkabı enine gerilir).
# Ölçü (Sprint, dinlenme): boy .234, en .124, bilek merkezi z = -.25, çorap yarıçapı .155, çorap y .38–.68.
# Python 3, bağımlılık yok. Kullanan: ozel_aksesuar.py (dolap görünümleri), sprint/ekipman_ayk.py (dört ekipman ayakkabısı).
import math

DETAY = 1.   # çevre bölüntüsü çarpanı (ozel_aksesuar bütçeyi aşan kalemi daha seyrek kurar)
def _d(n, en=6): return max(en, int(round(n * DETAY / 2)) * 2)
EN = .53; BILEK_Z = -.25; CORAP_R = .155
def _s(a, b, x): x = max(0., min(1., (x - a) / (b - a))) if a != b else float(x > a); return x * x * (3 - 2 * x)
def _lin(P, x):
    if x <= P[0][0]: return P[0][1]
    for (a, u), (b, v) in zip(P, P[1:]):
        if x <= b: return u + (v - u) * _s(a, b, x) if False else u + (v - u) * (x - a) / (b - a)
    return P[-1][1]
def ek(a, b, k=1.): return tuple(x + y * k for x, y in zip(a, b))
def fark(a, b): return tuple(x - y for x, y in zip(a, b))
def carp(u, v): return (u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0])
def boy(v): return math.sqrt(sum(x * x for x in v))
def bir(v): L = boy(v) or 1.; return tuple(x / L for x in v)

EN_YARI = [(-.50, .135), (-.38, .165), (-.22, .175), (-.05, .172), (.12, .200), (.26, .215), (.38, .205), (.50, .165)]   # yarı en, z'ye göre
def iz(a, s=1., tas=0.):
    """Taban izi: a = 0 burun, saat yönü; tas = kenardan dışa taşma. (x, z)"""
    ca, sa = math.cos(a), math.sin(a); z = .5 * math.copysign(abs(ca) ** .82, ca); x = _lin(EN_YARI, z) * math.copysign(abs(sa) ** .80, sa)
    x, z = x * s, z * s; L = math.hypot(x / .2, z / .5) or 1; nx, nz = x / .04, z / .25; k = math.hypot(nx, nz) or 1
    return x + nx / k * tas, z + nz / k * tas

class Yama:
    """Yumuşak gölgeli ızgara. P[i][k] (i: çevre, k: yol); renk(i, k) → renk ya da None (delik)."""
    def __init__(s, P, kapali=True): s.P = P; s.kapali = kapali; s.N = s._nor()
    def _nor(s):
        P = s.P; n = len(P); m = len(P[0]); N = []
        for i in range(n):
            r = []
            for k in range(m):
                i0, i1 = ((i - 1) % n, (i + 1) % n) if s.kapali else (max(0, i - 1), min(n - 1, i + 1)); k0, k1 = max(0, k - 1), min(m - 1, k + 1)
                r.append(bir(carp(fark(P[i1][k], P[i0][k]), fark(P[i][k1], P[i][k0]))))
            N.append(r)
        return N
    def cevir(s): s.N = [[tuple(-x for x in n) for n in r] for r in s.N]; return s
    def yaz(s, ag, renk):
        P, N = s.P, s.N; n = len(P); m = len(P[0])
        for i in range(n if s.kapali else n - 1):
            j = (i + 1) % n
            for k in range(m - 1):
                c = renk(i, k) if callable(renk) else renk
                if c is None: continue
                q = [(i, k), (j, k), (j, k + 1), (i, k + 1)]
                for t in ((q[0], q[1], q[2]), (q[0], q[2], q[3])):
                    p = [P[x][y] for x, y in t]
                    if boy(carp(fark(p[1], p[0]), fark(p[2], p[0]))) < 1e-9: continue
                    ag.ucgen_n(c, p, [N[x][y] for x, y in t])

class Kalip:
    """Saya yüzeyi. y0: tabanın üstü; bilek ağzı ry, rz yarıçaplı; topuk/yan/on: ağız yükseklikleri; burun: burun kutusunun yüksekliği."""
    def __init__(s, y0=.12, topuk=.44, yan=.40, on=.47, burun=.14, rx=.180, rz=.200, bz=BILEK_Z, sis=0., olcek=1., yay=.03, dik=.17):
        s.__dict__.update(dict(y0=y0, topuk=topuk, yan=yan, on=on, burun=burun, rx=rx, rz=rz, bz=bz, sis=sis, s_=olcek, yay=yay, dik=dik))
    def egri(s, a):
        ca, sa = math.cos(a), math.sin(a); f = _s(.0, 1., ca); h = _s(.0, 1., -ca); v = 1 - f - h
        x, z = iz(a, s.s_); y0 = s.y0 + s.yay * _s(.25, .5, z); P0 = (x, y0, z); d = bir((x / .2, 0, z / .5))
        P3 = (s.rx * sa, f * s.on + h * s.topuk + v * s.yan, s.bz + s.rz * ca)
        P1 = ek((x, y0 + f * s.burun + h * s.dik + v * s.dik, z), d, .02 + s.sis)
        P2 = (P3[0] + f * 0 + v * d[0] * (.02 + s.sis) , P3[1] - f * .075 - h * .10 - v * .11, P3[2] + f * .20 - h * (.03 + s.sis * .5))
        return P0, P1, P2, P3
    def nokta(s, a, t):
        P = s.egri(a); q = 1 - t; w = (q * q * q, 3 * q * q * t, 3 * q * t * t, t * t * t)
        return tuple(sum(w[i] * P[i][j] for i in range(4)) for j in range(3))
    def normal(s, a, t):
        e = 1e-3; u = fark(s.nokta(a, min(1, t + e)), s.nokta(a, max(0, t - e))); v = fark(s.nokta(a + e, t), s.nokta(a - e, t)); return bir(carp(v, u))
    def ust(s, a, t, d=0.): return ek(s.nokta(a, t), s.normal(a, t), d)   # yüzeyden d dışarıda
    def saya(s, ag, renk, n=24, m=7):
        n = _d(n, 16)
        A = [2 * math.pi * i / n for i in range(n)]; T = [k / m for k in range(m + 1)]
        Yama([[s.nokta(a, t) for t in T] for a in A]).yaz(ag, (lambda i, k: renk(A[i] + math.pi / n, (T[k] + T[k + 1]) / 2)) if callable(renk) else renk)
    def agiz(s, ag, renk, r=.026, n=24, m=5, ic=True, dy=0.):
        """Bilek ağzı: dolgulu kenar + çoraba inen iç duvar (içi boş görünmesin)."""
        n = _d(n, 16)
        P = []
        for i in range(n):
            a = 2 * math.pi * i / n; c = ek(s.nokta(a, 1.), (0, dy, 0)); d = bir((math.sin(a) / s.rx, 0, math.cos(a) / s.rz)); yol = []
            for k in range(m + 1): b = -math.pi * .35 + math.pi * 1.45 * k / m; yol.append(ek(ek(c, d, r * math.cos(b)), (0, 1, 0), r * math.sin(b)))
            if ic: q = yol[-1]; k = (CORAP_R - .012); yol.append((math.sin(a) * k, q[1] - .07, BILEK_Z + math.cos(a) * k))
            P.append(yol)
        Yama(P).yaz(ag, renk)
    def konc(s, ag, renk, y1, rx1, rz1, z1, n=24, m=4, bel=.0):
        """Konç: ağızdan yukarı baldır (bot, çizme)."""
        n = _d(n, 16)
        P = []
        for i in range(n):
            a = 2 * math.pi * i / n; p = s.nokta(a, 1.); yol = []
            for k in range(m + 1):
                t = k / m; g = _s(0, 1, t); e = 1 - bel * math.sin(math.pi * t); y = p[1] + (y1 - p[1]) * t
                yol.append((math.sin(a) * (s.rx + (rx1 - s.rx) * g) * e, y, s.bz + (z1 - s.bz) * g + math.cos(a) * (s.rz + (rz1 - s.rz) * g) * e))
            P.append(yol)
        y = Yama(P); y.yaz(ag, renk); return P
    def baslik(s, ag, renk, t1=.42, a1=1.05, d=.008, n=14, m=4):
        """Burun lastiği: sayanın burun kısmına oturan ince kabuk (a ±a1, t 0–t1)."""
        P = []
        for i in range(n + 1):
            u = -1 + 2 * i / n; tt = t1 * math.sqrt(max(0., 1 - (u * .92) ** 2 * .75)); P.append([s.ust(u * a1, tt * k / m, d * (1 if k < m and 0 < i < n else .12)) for k in range(m + 1)])
        Yama(P, False).yaz(ag, renk)
    def dil(s, ag, renk, a1=.34, t0=.46, d=.006, n=4, m=4):
        Yama([[s.ust(-a1 + 2 * a1 * i / n, t0 + (1 - t0) * k / m, d * (1 if 0 < i < n else .15)) for k in range(m + 1)] for i in range(n + 1)], False).yaz(ag, renk)
    def bagcik(s, ag, renk, say=4, t0=.52, t1=.90, a1=.42, r=.011, d=.014):
        """Çapraz bağcık: yüzeyi izleyen dört kenarlı boru."""
        for j in range(say):
            t = t0 + (t1 - t0) * j / max(1, say - 1); dt = (t1 - t0) / max(1, say) * .8
            for yon in (-1, 1): boru_n(ag, renk, [(s.ust(yon * a1 * u, min(1, t + dt * (u + 1) / 2), d + .004 * (1 - u * u) + (.004 if yon > 0 else 0)), r) for u in (-1, -.35, .35, 1)], 4)
    def yama(s, ag, renk, a0, t0, ra, rt, d=.012, n=12, halka=2):
        """Yüzeye oturan yuvarlak yama (arma, lomboz)."""
        P = []
        for i in range(n):
            b = 2 * math.pi * i / n; P.append([s.ust(a0 + ra * k / halka * math.cos(b), t0 + rt * k / halka * math.sin(b), d if k < halka else .001) for k in range(halka, -1, -1)])
        Yama(P).yaz(ag, renk)

def boru_n(ag, renk, yol, n=8, uc=True):
    """Yumuşak gölgeli boru: yol [((x, y, z), r)]; uçlar yarım küreyle kapanır."""
    n = _d(n, 4)
    if uc: yol = [(yol[0][0], yol[0][1] * .02)] + yol + [(yol[-1][0], yol[-1][1] * .02)]
    P = [[None] * len(yol) for _ in range(n)]; e1 = None
    for k, (c, r) in enumerate(yol):
        ax = fark(yol[min(len(yol) - 1, k + 1)][0], yol[max(0, k - 1)][0]); ax = bir(ax) if boy(ax) > 1e-9 else (0, 0, 1)
        if e1 is None: t = (0, 1, 0) if abs(ax[1]) < .9 else (1, 0, 0); e1 = bir(carp(ax, t))
        else: e1 = bir(ek(e1, ax, -sum(x * y for x, y in zip(e1, ax))))
        e2 = carp(ax, e1); bas = -1 if uc and k == 0 else 1 if uc and k == len(yol) - 1 else 0; c = ek(c, ax, bas * yol[k + (1 if bas < 0 else -1 if bas > 0 else 0)][1] * .6)
        for i in range(n): b = 2 * math.pi * i / n; P[i][k] = tuple(c[j] + r * (math.cos(b) * e1[j] + math.sin(b) * e2[j]) for j in range(3))
    Yama(P).yaz(ag, renk)

def kure_n(ag, renk, c, r, n=12, m=6, alt=-90, yon=None):
    """Yumuşak elipsoit; r (rx, ry, rz); yon verilirse y ekseni o yöne yatar."""
    n = _d(n); P = []; R = None
    if yon: y = bir(yon); x = bir(carp((0, 0, 1) if abs(y[2]) < .9 else (0, 1, 0), y)); z = carp(x, y); R = (x, y, z)
    for i in range(n):
        a = 2 * math.pi * i / n; yol = []
        for k in range(m + 1):
            e = math.radians(alt + (90 - alt) * k / m); q = (r[0] * math.cos(e) * math.sin(a), r[1] * math.sin(e), r[2] * math.cos(e) * math.cos(a))
            yol.append(ek(c, q) if R is None else tuple(c[j] + q[0] * R[0][j] + q[1] * R[1][j] + q[2] * R[2][j] for j in range(3)))
        P.append(yol)
    y = Yama(P); 
    for i in range(n):   # kutup normalleri
        for k in (0, m):
            if boy(fark(P[i][k], P[(i + 1) % n][k])) < 1e-6: y.N[i][k] = bir(tuple(((P[i][k][j] - c[j])) for j in range(3)))
    y.yaz(ag, renk)

def taban(ag, renk, kat, s=1., n=24, yay=.03, altyay=.018):
    """Taban: kat = [(taşma, y, renk indisi)] alttan üste halkalar; burun hafif kalkık (yay). renk: tek renk ya da halka aralığı → renk."""
    n = _d(n, 16); P = []
    for i in range(n):
        a = 2 * math.pi * i / n; yol = [(0, kat[0][1], 0)]
        for t, y in kat: x, z = iz(a, s, t); yol.append((x, y + (altyay if y <= kat[0][1] + 1e-6 else yay) * _s(.25, .5, z), z))
        P.append(yol)
    ym = Yama(P)
    for r in ym.N: r[0] = (0, -1, 0)
    # keskin alt kenar: alt yüzün normali düz, yan yüzünki yatay kalsın
    alt = Yama([r[:2] for r in P]); alt.N = [[(0, -1, 0)] * 2 for _ in P]; alt.yaz(ag, renk(0) if callable(renk) else renk)
    yan = Yama([r[1:] for r in P]); yan.yaz(ag, (lambda i, k: renk(k)) if callable(renk) else renk)

def spor_taban(ag, ust, alt, h=.12, tas=.02, s=1., cizgi=None, yay=.03):
    """İki katlı spor taban: kauçuk (alt) + yastık (ust), isteğe bağlı ince çizgi; üst kenar içe döner, saya onun içinden çıkar."""
    k = [(tas - .022, 0), (tas - .004, .012), (tas, h * .30), (tas + .004, h * .32), (tas + .006, h * .62), (tas + .005, h * .74), (tas - .004, h * .97), (tas - .03, h * 1.04), (-.05, h * 1.02)]
    taban(ag, lambda i: alt if i < 2 else (cizgi or ust) if i == 4 else ust, k, s, yay=yay)
