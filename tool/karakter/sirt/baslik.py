# Şapkaların ortak parçaları: baş yüzeyini izleyen kabuk, siper, kenar, bant, metal ve kumaş boyaları. Çerçeve ve uydurma bas.py'de.
from kalip import *
from tuval import *
from esya import donel, deri_boya
from ayak import Son, koy, kurdele, tuy_top, bag_boya, G, PI
from bas import MER, Sb, yuzb, ornekb
from pelerin import gauss, mucevher
def dr(a): return np.degrees(a)
def tepe_yon(az, po): a, p = np.radians(az), np.radians(po); return np.stack(np.broadcast_arrays(np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)), -1)
class Bas(Son):
    """kabuk: h(az, po) baş yüzeyinden yükseklik (derece), kenar(az) → y. nokta(a radyan, t): t 0 kenar, 1 tepe. a 0 ön, + figürün sağı"""
    def __init__(s, kenar, h, n=721):
        s.h = h; s.az = np.linspace(-180, 180, n); y = np.array([kenar(x) for x in s.az]); lo, hi = np.zeros(n), np.full(n, 128.)
        for _ in range(26):
            m = (lo + hi) / 2; q = s.F(s.az, m)[:, 1] > y; lo, hi = np.where(q, m, lo), np.where(q, hi, m)
        s.pk = lo
    def F(s, az, po): az, po = np.broadcast_arrays(np.asarray(az, float), np.asarray(po, float)); d = tepe_yon(az, po); return MER + d * (Sb(d) + s.h((az + 180) % 360 - 180, po))[..., None]
    def pr(s, a): return np.interp((dr(np.asarray(a, float)) + 180) % 360 - 180, s.az, s.pk)
    def nokta(s, a, t): a, t = np.broadcast_arrays(np.asarray(a, float), np.asarray(t, float)); return s.F(dr(a), s.pr(a) * (1 - t))
    def nor(s, a, t):
        e, f = 4e-3, .7; a, t = np.broadcast_arrays(np.asarray(a, float), np.asarray(t, float)); p = np.maximum(s.pr(a) * (1 - t), .8); z = dr(a); g = .25 / np.maximum(np.sin(np.radians(p)), .05)
        n = np.cross(s.F(z, p - f) - s.F(z, p + f), s.F(z + g, p) - s.F(z - g, p)); n = nr(n); return np.where((n * tepe_yon(z, p)).sum(-1, keepdims=True) < 0, -n, n)
    def t_(s, a, po): return 1 - np.asarray(po, float) / s.pr(a)      # açıdan yola
    def kabuk_ag(s, u, yer, K=48, m=12, d=0., ts=None, q=None):
        q = np.linspace(-1, 1, K + 1) if q is None else q; b = np.linspace(0, 1, m + 1) if ts is None else np.asarray(ts); A, T_ = np.meshgrid(PI * q, b); X = s.ust(A, T_, d) if np.any(d) else s.nokta(A, T_); return koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, 1 - T_), MER)
    def boru_kenar(s, u, yer, r=.03, K=48, m=6, ic=.10, q=None, dy=0., yassi=1., t0=0.):
        """kenarı saran biye ve içe dönen astar: v 0 dış … .7 alt … 1 iç"""
        q = np.linspace(-1, 1, K + 1) if q is None else q; a = PI * q; c = s.nokta(a, t0) + [0, dy, 0]; d = nr((c - MER) * [1, 0, 1]); b = np.linspace(1.9, -2.2, m + 1); X = [c + d * (r * np.cos(x) * yassi) + [0, r * np.sin(x), 0] for x in b]
        X.append(c - d * (r + .012) + [0, ic, 0]); X = np.array(X); A, V = np.meshgrid(a, np.r_[np.linspace(0, .7, m + 1), 1]); y = np.concatenate([np.array([d * np.cos(x) + [0, np.sin(x), 0] for x in b]), -d[None]]); return koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, V), None, yon=y)
    def ic_ag(s, u, yer, d=-.035, K=32, ts=(0, .12, .3), q=None):     # açıklıktan görünen iç yüz
        q = np.linspace(-1, 1, K + 1) if q is None else q; A, T_ = np.meshgrid(PI * q, np.array(ts)); X = s.ust(A, T_, d); return koy(u, X, u.t.uv(yer, A / (2 * PI) + .5, 1 - T_), None, yon=MER - X)
    def bant(s, u, yer, t, en, K=48, kal=.02, d=.0, us=1., vs=1., a0=-PI, a1=PI):
        a = np.linspace(a0, a1, K + 1); return s.serit(u, yer, np.stack([a, np.broadcast_to(t(a) if callable(t) else t, a.shape), 0 * a], -1), en, kal, d, vs)
def isle(u, i0, pay=None, cap=None):   # i0'dan sonra eklenen parçalar: saç payı ve katı parça çapası
    for p in u.p[i0:]:
        if pay is not None: W = np.zeros_like(p['W']); W[:, 0] = pay == 0; W[:, 1] = pay == 1; W[:, 2] = pay == 2; W[:, 3] = pay == 3; W[:, 4] = pay == 4; p['W'] = W
        if cap is not None: p['cap'] = np.asarray(cap, float)
def bitirs(u, boyali=0, parlak=.25):   # ilk 'boyali' parça oyuncunun forma rengiyle çarpılır
    for p in u.p[:boyali]: p['boya'] = True
    u.parlak = parlak; u.sapka = True; return u
def iki_yuz(u, X, yer, ic, uv=None, kal=.03, ters=None):   # açık yüzey + arka yüz + kenar (siper, kanat)
    R, K = X.shape[:2]; U = u.t.uv(yer, *(uv if uv else np.meshgrid(np.linspace(0, 1, K), np.linspace(1, 0, R)))); Ui = u.t.uv(ic, *(uv if uv else np.meshgrid(np.linspace(0, 1, K), np.linspace(1, 0, R)))); n = np.cross(X[1:, :-1] - X[:-1, :-1], X[:-1, 1:] - X[:-1, :-1])[..., 1].sum(); return u.yuzey(X, U, G, kal, Ui, ters=n > 0 if ters is None else ters)
def siper(k, u, yer, ic, az0=60., boy=.60, dus=.10, yay=.30, kalk=0., K=22, m=6, kal=.030, dy=.015, yon=0.):
    """yon 0 ön, 180 arka"""
    q = np.linspace(-1, 1, K + 1); a = np.radians(q * az0 + yon); P0 = k.nokta(a, 0.) + [0, dy, 0]; g = 1 if yon == 0 else -1; L = boy * (1 - abs(q) ** 2.5) ** .8; X = []
    for t in np.linspace(0, 1, m + 1): X.append(P0 + np.stack([P0[:, 0] * .10 * t, -dus * t - yay * t ** .8 * (P0[:, 0] ** 2) * .55 * np.minimum(1, L / boy * 1.6) + kalk * t * t - .02 * np.sin(PI * t), g * (L * t - .02 * (1 - t))], -1))
    X = np.array(X); iki_yuz(u, X, yer, ic, kal=kal); return X
# ---- boyalar ----
def metal(t, yer, k, renk=('#4d5563', '#8f9aab', '#dfe6ee', '#7b8697', '#c3ccd8'), tohum=3, cizik=.10):
    """çelik: gökyüzü ve ufuk yansıması yüksekliğe göre elle boyanır"""
    a, b, x, y, z = k.pik(t, yer); r = np.hypot(np.hypot(x, z), y - MER[1]); ny = (y - MER[1]) / r; q = ny + .10 * np.sin(2 * a + .6) + .10 * (t.gur(yer, 6, 4, 3, tohum) - .5); t.boya(yer, gecis([(-.7, renk[0]), (-.12, renk[3]), (.02, renk[0]), (.14, renk[1]), (.50, renk[4]), (.72, renk[2]), (.9, renk[4]), (1, renk[1])], q)); t.carp(yer, 1 - cizik + 2 * cizik * t.gur(yer, 120, 14, 3, tohum + 1)); return a, b, x, y, z
def altin_b(t, yer): u, v = t.ag(yer); t.boya(yer, gecis([(0, '#fff0b0'), (.25, '#f0be4a'), (.55, '#b87a1c'), (.75, '#8a5410'), (1, '#d99f36')], v)); t.carp(yer, .93 + .14 * t.gur(yer, 30, 4, 3, 5))
def ic_boya(t, yer, c='#2b2f3c', n=60): t.boya(yer, c); t.kumas(yer, n, .10, .8); u, v = t.ag(yer); t.carp(yer, .75 + .35 * v)
def percin(t, yer, dx, dy, r, c='#dfe6ee', k='#3d4452'):
    q = np.hypot(dx, dy); t.boya(yer, k, sm(r * 1.6, r * 1.1, q) * .8); t.boya(yer, c, sm(r * 1.05, r * .85, q)); t.boya(yer, '#ffffff', .8 * sm(r * .45, r * .2, np.hypot(dx + r * .3, dy + r * .3))); t.yuk(yer, 5 * sm(r * 1.1, r * .3, q) - 2 * sm(r * 1.7, r * 1.2, q) * sm(r * .9, r * 1.2, q))
def gurp(t, yer, fx, fy, okt=4, tohum=0):   # ek yerinde kesilmeyen gürültü: iki uç aynı değerde buluşur
    n = t.gur(yer, fx, fy, okt, tohum); U, _ = t.ag(yer); w = .5 * sm(.12, 0, np.minimum(U, 1 - U)); return n * (1 - w) + w * n[:, ::-1]
def arma(u, k, t, yer, az, po, r, kal=.022, d=0.):   # kabuğun üstüne dikilmiş yuvarlak arma: yüzeyi izler
    q = np.linspace(0, 1, 6); a = np.linspace(0, 2 * PI, 25); si = np.sin(np.radians(po)); X = []; U_ = []
    for i, g in enumerate([1., .97, .90, .60, .30, 0.]): A = np.radians(az + dr(np.sin(a) * r * g / si)); P_ = po - dr(np.cos(a) * r * g) * .92; T_ = k.t_(A, P_); X.append(k.ust(A, T_, d + kal * (0 if i == 0 else .85 if i == 1 else 1) - (.006 if i == 0 else 0))); U_.append(t.uv(yer, .5 + np.sin(a) * g * .5, .5 - np.cos(a) * g * .5))
    koy(u, np.array(X), np.array(U_), MER)
