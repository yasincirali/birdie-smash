# Dolap saçlarının ortak parçaları (2026-12-22, yasin: "İkisine de başla", dolaptaki saçların yenilenmesi). bpy gerekmez: numpy.
# Saçlar birim baş çerçevesinde modellenir (Aksesuar.Kur: y yukarı, z ön, x figürün sağı, kafa bandı y=0): her saç tek dosya, bütün
# bedenler aynı dosyayı kullanır. Başın yüzeyi kafa.npy'den gelir (kafa.py ölçer; atlet = Sprint başı, öbür bedenlerin farkı oyunda eklenir).
#   kabuk : saç çizgisinden bir kutba (tepe ya da toka) akan taban; kenarı deriye gömülür, kesik ya da çokgen alın kalmaz.
#   tutam : eğri boyunca yassı mercek kesitli gerçek tutam; dokusu dolap tel atlası (doku.py, YER), aynalı UV (dikiş yok).
#   tara  : bir akış alanı boyunca kiremit gibi binen tutamlar.
import os, math, struct, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); PX = 1024.0; PAY = 10
YER = {'koyu1': (0, 160, 0, 512), 'koyu2': (160, 320, 0, 512), 'orta': (320, 480, 0, 512), 'acik': (480, 640, 0, 512), 'kazima': (640, 1024, 0, 512), 'kabuk': (0, 1024, 512, 768), 'kivir': (0, 1024, 768, 1024)}
def uvyer(ad, u, v): x0, x1, y0, y1 = YER[ad]; return ((x0 + PAY + u * (x1 - x0 - 2 * PAY)) / PX, 1 - (y1 - PAY - v * (y1 - y0 - 2 * PAY)) / PX)
MER = np.array([0, -.25, 0.])
_K = np.load(os.path.join(B, 'kafa.npy'))[0]; _PO, _AZ = _K.shape; _PM = .72 * np.pi
_K = (_K + _K[:, (-np.arange(_AZ)) % _AZ]) / 2                     # sağ sol eş
for _p in range(_PO):                                              # kulak: ölçü kulağın dışını verir, saç kulağın önünden ve arkasından geçer
    if math.degrees(_p * _PM / (_PO - 1)) > 88:
        for _s in (1, -1):
            a, b = 14, 25
            for k in range(a, b + 1): _K[_p, (_s * k) % _AZ] = min(_K[_p, (_s * k) % _AZ], _K[_p, (_s * a) % _AZ] * (b - k) / (b - a) + _K[_p, (_s * b) % _AZ] * (k - a) / (b - a))
def nrm(v): v = np.asarray(v, float); return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
def yon(az, po): a, p = np.radians(az), np.radians(po); return np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1)
def azpo(d): return np.degrees(np.arctan2(d[..., 0], d[..., 2])), np.degrees(np.arccos(np.clip(d[..., 1], -1, 1)))
def S(d):      # yön → baş yüzeyinin MER'e uzaklığı
    d = np.asarray(d, float); a, p = azpo(d); x = (np.radians(a) % (2 * np.pi)) * _AZ / (2 * np.pi); y = np.clip(np.radians(p) / _PM * (_PO - 1), 0, _PO - 1 - 1e-6)
    i = np.floor(x).astype(int); j = np.floor(y).astype(int); f = x - i; g = y - j; i0 = i % _AZ; i1 = (i + 1) % _AZ
    return (_K[j, i0] * (1 - f) + _K[j, i1] * f) * (1 - g) + (_K[j + 1, i0] * (1 - f) + _K[j + 1, i1] * f) * g
def yuz(d, h=0): d = nrm(d); return MER + d * (S(d) + h)[..., None]
def P(az, po, h=0): return yuz(yon(np.asarray(az, float), np.asarray(po, float)), np.asarray(h, float))
def PY(az, y, h=0):   # azimut ve yükseklik ile (yan ve arka için kolay)
    lo, hi = 0., 128.
    for _ in range(30):
        m = (lo + hi) / 2
        if P(az, m)[1] > y: lo = m
        else: hi = m
    return P(az, lo, h)
def cr(Q, t):   # Catmull-Rom, t 0..1
    Q = np.asarray(Q, float); n = len(Q)
    if n == 2: return Q[0] + (Q[1] - Q[0]) * np.asarray(t)[..., None]
    X = np.asarray(t) * (n - 1); i = np.clip(np.floor(X).astype(int), 0, n - 2); f = (X - i)[..., None]; g = lambda k: np.where((k < 0)[..., None], 2 * Q[0] - Q[1], np.where((k > n - 1)[..., None], 2 * Q[-1] - Q[-2], Q[np.clip(k, 0, n - 1)]))
    a, b, c, d = g(i - 1), g(i), g(i + 1), g(i + 2); return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)
def ara(kp, x):   # (x, y) noktalarından yumuşak ara değer
    k = np.array(kp, float); x = np.asarray(x, float); i = np.clip(np.searchsorted(k[:, 0], x, 'right') - 1, 0, len(k) - 2); f = np.clip((x - k[i, 0]) / (k[i + 1, 0] - k[i, 0]), 0, 1); f = f * f * (3 - 2 * f); return k[i, 1] * (1 - f) + k[i + 1, 1] * f
def sm(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
SAC = ('sac', (0x6b, 0x44, 0x28))   # oyuncunun saç rengi (dosyadaki renk yalnız önizleme)
def tel(h): return ('tel', tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)))
DOKU = ('doku', (255, 255, 255))   # saçın kendi pişmiş dokusu (tool/karakter/blender)
def duz(h): return ('duz', tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)))
YUV = ['koyu1', 'koyu2', 'orta', 'orta', 'acik']
class Sac:
    def __init__(s, tohum=1): s.p = []; s.r = np.random.default_rng(tohum)
    # izgara: rows [R][K][3]; U [R][K][2]; kapali: sütunlar halka; uc: kapanış noktası (nokta, uv). esnek: kafa bandı takılınca sıkışır
    def ag(s, X, U, kapali, uc=None, mat=SAC, esnek=True, ters=False, bas=None):
        X = np.asarray(X, float); U = np.asarray(U, float); R, K = X.shape[:2]; V = X.reshape(-1, 3); W = U.reshape(-1, 2); T = []; nk = K if kapali else K - 1
        for i in range(R - 1):
            for k in range(nk): a, b, c, d = i * K + k, i * K + (k + 1) % K, (i + 1) * K + (k + 1) % K, (i + 1) * K + k; T += [(a, b, c), (a, c, d)] if (i + k) % 2 else [(a, b, d), (b, c, d)]
        for q, i in ((uc, R - 1), (bas, 0)):
            if q is None: continue
            V = np.r_[V, [q[0]]]; W = np.r_[W, [q[1]]]; n = len(V) - 1
            for k in range(nk): e = (i * K + k, i * K + (k + 1) % K, n); T.append(e if i else (e[1], e[0], e[2]))
        T = np.array(T); T = T[:, ::-1] if ters else T; s.p.append([V, W, T, mat, esnek]); return s
    # saç çizgisi: cizgi(az) → y. kutup: tellerin toplandığı yön. kal(az, t) kalınlık; t 0 çizgi, 1 kutup
    def kabuk(s, cizgi, kal, KN=48, RN=9, kutup=(0, 0), yer='kabuk', mat=SAC, tmax=1., oluk=0, olukn=12, dudak=.03, us=1.):
        az = np.arange(KN) * 360. / KN; az = np.where(az > 180, az - 360, az); D0 = np.array([nrm(PY(a, float(cizgi(a))) - MER) for a in az]); k = yon(*kutup); ac = np.arccos(np.clip(D0 @ k, -1, 1))
        ts = np.concatenate([[0, 0, .035], np.linspace(.035, tmax, RN)[1:]]); X, U = [], []; ol = 1 + oluk * np.abs(np.sin(np.radians(az) * olukn / 2)) ** .7 if oluk else 1
        for i, t in enumerate(ts):
            tt = t if t < .999 else .985; d = (np.sin((1 - tt) * ac)[:, None] * D0 + np.sin(tt * ac)[:, None] * k) / np.sin(ac)[:, None]
            h = np.maximum(np.array([kal(a, t) for a in az], float), [.056 * float(sm(75, 35, abs(a))) * (t < .7) for a in az]) * (ol if i > 2 else 1);   # alın üstü en az ~7 mm: baş duruşundaki küçük farkta ten çıkmasın
            h = [np.full(KN, -dudak), h * .45, h][min(i, 2)] if i < 3 else h
            X.append(yuz(d, h)); U.append([uvyer(yer, abs(a) / 180. * us, t) for a in az])
        uc = (np.mean(X[-1], 0), uvyer(yer, .5, 1.)) if tmax > .99 else None
        return s.ag(X, U, True, uc, mat)
    # tutam: Q eğri noktaları (3B). w, d: t → yarı genişlik, yarı kalınlık. dis: her noktada dışa bakan yön (varsayılan baştan dışa)
    def tutam(s, Q, w, d, yer='orta', HN=9, K=8, mat=SAC, acik=False, dis=None, esnek=True, burgu=0, v0=0., v1=1., us=1., sivri=.25, tb=0., ham=False, alt=.55):
        t = np.linspace(0, 1, HN) if not acik else np.linspace(0, 1, HN); t = t ** .92; M = np.asarray(Q, float) if ham else cr(Q, t); HN = len(M); t = np.linspace(0, 1, HN) if ham else t; Tn = nrm(np.gradient(M, axis=0))
        f = (lambda a: np.array([a(x) for x in t], float)) if callable(w) else None; w = f(w) if f else np.full(HN, float(w)); d = np.array([d(x) for x in t], float) if callable(d) else np.full(HN, float(d))
        N = np.zeros((HN, 3)); o = HN // 3; n0 = (nrm(M[o] - MER) if dis is None else np.asarray(dis, float)); dik = lambda a, b: nrm(a - b * a.dot(b)); N[o] = dik(n0, Tn[o])
        for i in range(o + 1, HN): N[i] = dik(N[i - 1], Tn[i])
        for i in range(o - 1, -1, -1): N[i] = dik(N[i + 1], Tn[i])
        Bn = np.cross(Tn, N); X, U = [], []; ph = np.linspace(-1.9, 1.9, K) if acik else np.arange(K) * 2 * np.pi / K
        for i in range(HN):
            b = burgu * t[i]; c, q = np.cos(b), np.sin(b); n, bb = N[i] * c + Bn[i] * q, Bn[i] * c - N[i] * q; co = np.cos(ph); co = np.where(co > 0, co, co * alt)
            X.append(M[i] + n * (d[i] * co)[:, None] + bb * (w[i] * np.sin(ph))[:, None]); u = np.abs(np.where(ph > np.pi, ph - 2 * np.pi, ph)) / np.pi; U.append([uvyer(yer, x * us, v0 + (v1 - v0) * t[i]) for x in u])
        g = M[-1] - M[-2]; uc = (M[-1] + g * sivri, uvyer(yer, .35, v1)); return s.ag(X, U, not acik, uc, mat, esnek, ters=False)
    def renk(s): return YUV[s.r.integers(len(YUV))]
    # saç derisi üstünde yol: (az, po, h) noktaları; ara noktalar yüzeyin üstünde kalır
    def yol(s, L, HN=9):
        L = np.array(L, float); D = np.array([yon(a, p) for a, p, _ in L]); t = np.linspace(0, 1, HN) ** .92; d = nrm(cr(D, t)); return yuz(d, cr(L[:, 2:3], t)[:, 0])
    # akış: kökten başlayıp akis(d) yönünde boy kadar yürü; h: t → yükseklik
    def akit(s, d, akis, boy, h, HN=8, adim=24):
        d = nrm(d); L = [d]; ds = boy / adim
        for i in range(adim): a = np.asarray(akis(d, i / adim), float); a = a - d * a.dot(d); d = nrm(d + nrm(a) * ds / S(d)); L.append(d)
        L = np.array(L); t = np.linspace(0, 1, HN) ** .92; x = t * adim; i = np.minimum(np.floor(x).astype(int), adim - 1); f = (x - i)[:, None]; d = nrm(L[i] * (1 - f) + L[i + 1] * f); return yuz(d, np.array([h(q) for q in t]))
    def bilgi(s): return sum(len(p[0]) for p in s.p), sum(len(p[2]) for p in s.p)
def yaprak(W, kok=.7, uc=1.0, bel=.35, us=2.2):   # tutamın genişlik eğrisi: kökten bele açılır, uca sivrilir
    return lambda t: W * (kok + (1 - kok) * float(sm(0, bel, t))) * max(.06, (1 - max(0., (t - bel) / (1 - bel)) ** us) * uc)
def kut(W, u=.93): return lambda t: W * (1 if t < u else math.sqrt(max(.12, 1 - ((t - u) / (1 - u)) ** 2)))
def kocan(n, aci=137.508):   # tepeden dışa eşit dağılım (ayçiçeği): (az, oran)
    return [((i * aci) % 360, math.sqrt((i + .5) / n)) for i in range(n)]
def normal(V, T):
    f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros_like(V)
    for j in range(3): np.add.at(N, T[:, j], f)
    return nrm(N)
# BSA3: 'BSA3', tur u8, köşe u16, esnek köşe u16 (başta), alt ağ u8, kutu 6×f32, konum u16×3, normal i8×3, uv u16×2; alt ağ: tür u8 (0 oyuncunun
# saç rengi × tel dokusu, 1 sabit renk × tel dokusu, 2 düz renk, 3 saçın kendi dokusu: sac_<id>.png + _n), rgb, üçgen u16, dizin u16×3. Sarım Unity'ninki (dışa bakan).
def yaz(yol, s, tur=0):
    mats = []; [mats.append(p[3]) for p in s.p if p[3] not in mats]; mats.sort(key=lambda m: ('sac', 'tel', 'duz', 'doku').index(m[0])); V, N, U, I, k, ne = [], [], [], {m: [] for m in mats}, 0, 0
    for es in (True, False):
        for v, w, t, m, e in s.p:
            if e != es: continue
            V.append(v); U.append(w); N.append(s.n.get(id(v), None) if id(v) in getattr(s, 'n', {}) else normal(v, t)); I[m].append(t + k); k += len(v)
        if es: ne = k
    V, N, U = map(np.concatenate, (V, N, U)); a, b = V.min(0), V.max(0); assert k < 65535 and len(mats) < 12, (k, len(mats))
    with open(yol, 'wb') as f:
        f.write(b'BSA3' + struct.pack('<BHHB', tur, k, ne, len(mats)) + a.astype('<f4').tobytes() + b.astype('<f4').tobytes() + np.round((V - a) / np.maximum(b - a, 1e-9) * 65535).astype('<u2').tobytes() + np.round(N * 127).astype('i1').tobytes() + np.round(np.clip(U, 0, 1) * 65535).astype('<u2').tobytes())
        for m in mats: t = np.concatenate(I[m]); f.write(struct.pack('<BBBBH', ('sac', 'tel', 'duz', 'doku').index(m[0]), *m[1], len(t)) + t.astype('<u2').tobytes())
def oku(yol):
    b = open(yol, 'rb').read(); assert b[:4] == b'BSA3'; tur, n, ne, m = struct.unpack_from('<BHHB', b, 4); o = 10; a = np.frombuffer(b, '<f4', 3, o); c = np.frombuffer(b, '<f4', 3, o + 12); o += 24
    V = a + np.frombuffer(b, '<u2', n * 3, o).reshape(-1, 3) / 65535 * (c - a); o += 6 * n; N = np.frombuffer(b, 'i1', n * 3, o).reshape(-1, 3) / 127.; o += 3 * n; U = np.frombuffer(b, '<u2', n * 2, o).reshape(-1, 2) / 65535.; o += 4 * n; L = []
    for _ in range(m): t, r, g, q, k = struct.unpack_from('<BBBBH', b, o); o += 6; L.append((t, (r, g, q), np.frombuffer(b, '<u2', k * 3, o).reshape(-1, 3).astype(int))); o += 6 * k
    return V, N, U, L, ne
