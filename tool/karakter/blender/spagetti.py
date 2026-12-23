# Spagetti: makarna demeti, tek tel, sarılmış yuva ipi, köfte, fesleğen ve sos yüksek modelden tek dokuya pişer; saclar.py spagetti() aynı parçaları başa dizer.
# python3 spagetti.py → spagetti.npz, Resources/karakter/sac_spagetti.png + _n.png; sonra sprint/dolap/saclar.py spagetti
import sys, os, math, numpy as np
B0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B0, os.path.join(B0, '..', 'sprint', 'dolap')]
from kitap import cr, nrm, sm
S = 1024; YER = {'d0': (0, 160, 0, 640), 'd1': (160, 320, 0, 640), 'd2': (320, 480, 0, 640), 'd3': (480, 640, 0, 640), 'ip': (640, 832, 0, 640), 'tel': (832, 896, 0, 640), 'yap': (896, 1024, 0, 256), 'kof': (640, 1024, 640, 1024), 'sos': (0, 640, 640, 1024)}; PAY = 6
def uv(ad, u, v): x0, x1, y0, y1 = YER[ad]; return np.stack(np.broadcast_arrays((x0 + PAY + np.asarray(u, float) * (x1 - x0 - 2 * PAY)) / S, 1 - (y0 + PAY + np.asarray(v, float) * (y1 - y0 - 2 * PAY)) / S), -1)
hx = lambda h: np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
KD, ALT = 6, np.radians(12)   # demet kesiti: üst yay KD dilim, altı düz
def kesit(): p = np.linspace(-ALT, np.pi + ALT, KD + 1); return p
def demet(M, N, w, d, ad, v0=0., v1=1., uc=True, ayna=None, halka=False, teget=None):   # M eğri, N dışa; (V, U, T): üstü kabarık, altı düz demet
    M = np.asarray(M, float); Tn = nrm(np.gradient(M, axis=0)); Tn = nrm(np.gradient(np.r_[M[-2:-1], M, M[1:2]], axis=0)[1:-1]) if halka else Tn if teget is None else teget; N = nrm(N - Tn * (N * Tn).sum(-1, keepdims=True)); Bn = np.cross(Tn, N); p = kesit(); w = np.broadcast_to(np.asarray(w, float), len(M)); d = np.broadcast_to(np.asarray(d, float), len(M))
    X = M[:, None] + Bn[:, None] * (np.cos(p) * w[:, None])[..., None] + N[:, None] * (np.sin(p) * d[:, None])[..., None]; t = np.linspace(v0, v1, len(M)); t = ayna(t) if ayna else t; U = uv(ad, np.linspace(0, 1, KD + 1)[None], t[:, None]); R, K = X.shape[:2]; V, W = X.reshape(-1, 3), U.reshape(-1, 2); T = []
    for i in range(R - 1):
        for k in range(K - 1): a, b, c, e = i * K + k, i * K + k + 1, (i + 1) * K + k + 1, (i + 1) * K + k; T += [(a, b, c), (a, c, e)] if (i + k) % 2 else [(a, b, e), (b, c, e)]
    if uc:
        for i, yon in ((R - 1, 1), (0, -1)): n = len(V); V = np.r_[V, [X[i].mean(0) + Tn[i] * yon * w[i] * .35]]; W = np.r_[W, uv(ad, .5, [t[i]])]; T += [(i * K + k, i * K + k + 1, n)[::yon] for k in range(K - 1)]
    T = np.array(T); f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); m = V[T].mean(1); i = np.clip(((m[:, None] - M[None]) ** 2).sum(-1).argmin(1), 0, len(M) - 1); T = T if (f * (m - M[i])).sum() > 0 else T[:, ::-1]; return V, W, T
p_r = lambda r: .0325 + .003 * r.random()
GN = lambda t: 1 - .42 * sm(.76, 1., t)   # uçta hafif toplanır
AY = lambda t: 1 - np.abs((np.asarray(t) % 2) - 1)   # aynalı tekrar
BOY, W, D = 1.30, .135, .085; IW, ID = .115, .095
def duz_yol(n, boy=BOY): t = np.linspace(0, 1, n); return np.stack([0 * t, t * boy, 0 * t], 1), np.tile([0, 0, 1.], (n, 1)), t
# sos: tepede yuvarlak, kenarı damla damla
DM = ((-22, .92, 22), (40, .58, 20), (92, .84, 21), (150, .52, 20), (206, .95, 22), (268, .66, 21)); dam = lambda a: .20 + np.max([b * .80 * np.exp(-np.abs(((a - m + 180) % 360 - 180) / g) ** 2.6) for m, b, g in DM], 0)
DIS = np.array([(.34, 1.270), (.505, 1.185), (.655, 1.055), (.795, .925), (.850, .78)])
_a = np.linspace(-60, 300, 1441); _y = np.r_[0, np.cumsum(.35 + 3.2 * np.abs(np.diff(dam(_a))) * 4 * 2 + 1.6 * np.exp(-(np.min([np.abs((_a[1:] - m + 180) % 360 - 180) for m, _, _ in DM], 0) / 9) ** 2))]; SUT = (_a, _y / _y[-1])   # sütunlar damlalarda sıklaşır
def sos(KS=40, RS=8):   # (RS, KS+1) ızgara: ortadan kenara; q 0..1
    a = np.interp(np.arange(KS + 1) * 1. / KS, SUT[1], SUT[0]); q = np.array([0, .16, .32, .5, .68, .85, .96, 1.])[:RS] if RS == 8 else np.linspace(0, 1, RS); A, Q = np.meshgrid(a, q); da = dam(A); t = np.clip((Q - .32) / .60, 0, 1); E = cr(DIS, da * np.minimum(t, 1) * .92); ic = np.clip(Q / .32, 0, 1)[..., None]
    P = np.where((Q < .32)[..., None], np.stack([.46 * ic[..., 0], 1.335 - .055 * ic[..., 0] ** 2], -1), E + np.array([.050, .034]) * (sm(.0, .06, Q - .32) * np.sqrt(np.clip(1 - (np.clip((Q - .62) / .38, 0, 1)) ** 2.6, 0, 1)))[..., None])
    P = P - np.array([.03, .02]) * sm(.94, 1, Q)[..., None]; r = np.radians(A); return np.stack([P[..., 0] * np.sin(r), P[..., 1], P[..., 0] * np.cos(r) * 1.04 - .10], -1), A, Q
def sos_uv(A, Q): r = np.radians(A); return uv('sos', .5 + .5 * Q * np.sin(r), .5 - .5 * Q * np.cos(r))
def kofte(KN=12, RN=8): a, p = np.meshgrid(np.linspace(0, 2 * np.pi, KN + 1), np.linspace(0, np.pi, RN + 1)); return np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1), uv('kof', a / (2 * np.pi), p / np.pi)
def yaprak(HN=7, KN=5):   # fesleğen: orta damar çukur, kenarı kabarık; boy 1 (y), yarı en .36
    t, u = np.meshgrid(np.linspace(0, 1, HN), np.linspace(-1, 1, KN), indexing='ij'); w = .37 * np.sin(np.pi * np.clip(t, .015, .985) ** .80) ** .75; return np.stack([u * w, t, .10 * np.abs(u) ** 1.3 * w / .37 + .16 * np.sin(np.pi * t)], -1), uv('yap', (u * w / .37 + 1) / 2, t)
def izgara(R, K):
    T = []
    for i in range(R - 1):
        for k in range(K - 1): a, b, c, e = i * K + k, i * K + k + 1, (i + 1) * K + k + 1, (i + 1) * K + k; T += [(a, b, c), (a, c, e)] if (i + k) % 2 else [(a, b, e), (b, c, e)]
    return np.array(T)
def temiz(V, T, dis): ar = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); T = T[np.linalg.norm(ar, axis=1) > 1e-8]; f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); return T if (f * dis(V[T].mean(1))).sum() > 0 else T[:, ::-1]
def yap():
    from bl import sifirla, Firin, agyap, egri, aga, boyali, koseler, bpy; from PIL import Image; from scipy.ndimage import gaussian_filter
    sifirla(); r = np.random.default_rng(12); f = Firin(S, .11, tuple(hx('#d9a03c')))
    RK = [hx(h) for h in ('#ffd35e', '#f9c548', '#ffdc78', '#f5bb3c', '#ffcf58')]
    def teller(ad, L, taban=None):   # L: [(noktalar, yarıçap)]
        o = [];
        for i, (Q, y) in enumerate(L):
            e = egri('%s%d' % (ad, i), [[(*q, y, 0) for q in Q]], 1., 5); e.data.bevel_resolution = 3; h = aga(e); bpy.data.objects.remove(e); h.data.shade_smooth(); V = koseler(h); t = np.clip(V[:, 1] / BOY, 0, 1); ip = ad == 'ip'; c = RK[i % 3 if ip else i % 5] * (1. if ip else .96 + .07 * r.random()); C = c * (np.ones_like(t) if ip else 1.02 - .16 * sm(.75, 1.05, t) - .12 * sm(.22, 0, t))[:, None]; parlak = np.clip(np.sin(V[:, 1] * 2 * np.pi / BOY * 2 + i % 3 * 2) * .5 + .5, 0, 1)[:, None] * .05; boyali(h, C * (1 - parlak) + parlak); o.append(h)
        return o
    for j in range(4):   # demetler: altta altı tel yan yana, üstte ikisi çapraz geçer
        M, N, t = duz_yol(9); V, U, T = demet(M, N, W * GN(t), D * GN(t), 'd%d' % j); T = temiz(V, T, lambda m: np.c_[m[:, 0], 0 * m[:, 0], m[:, 2] - .02]); lo = agyap('L%d' % j, V, T, None, U); L = []; tt = np.linspace(-.03, 1.03, 12)
        for i in range(6):
            p0 = np.pi * (i + .5) / 6 + .06 * r.random(); f0 = r.random() * 6.3; p = p0 + .11 * np.sin(tt * (4 + 2 * r.random()) + f0); q = .86 + .07 * np.sin(tt * 5 + f0 * 2); g = GN(np.clip(tt, 0, 1)); L.append((np.stack([np.cos(p) * W * q * g, tt * BOY, np.sin(p) * D * q * g], 1), p_r(r)))
        for i in range(2):
            a, b = sorted(r.uniform(.45, 2.7, 2)); a, b = (a, b) if (i + j) % 2 else (b, a); b = b + (.9 if b > a else -.9); p = np.clip(a + (b - a) * tt + .12 * np.sin(tt * 6 + i), .25, 2.9); g = GN(np.clip(tt, 0, 1)); L.append((np.stack([np.cos(p) * W * 1.02 * g, tt * BOY, np.sin(p) * D * 1.10 * g + .010], 1), .029))
        H = teller('t%d' % j, L); X = np.stack([np.cos(np.linspace(-.2, np.pi + .2, 24))[None] * W * .62, np.linspace(-.05, BOY + .02, 6)[:, None] * np.ones(24), np.sin(np.linspace(-.2, np.pi + .2, 24))[None] * D * .55 * np.ones((6, 1))], -1) if 0 else np.stack(np.broadcast_arrays(np.cos(np.linspace(-.2, np.pi + .2, 24))[None] * W * .70, np.linspace(-.05, BOY + .02, 6)[:, None], np.sin(np.linspace(-.2, np.pi + .2, 24))[None] * D * .66), -1); P = X.reshape(-1, 3); H.append(agyap('p%d' % j, P, temiz(P, izgara(6, 24), lambda m: np.c_[m[:, 0], 0 * m[:, 0], m[:, 2]]), renk=np.tile(hx('#e2ab45'), (len(P), 1))))
        f.pisir(lo, H, .045, .13)
    M, N, t = duz_yol(9); V, U, T = demet(M, N, IW, ID, 'ip', uc=False); T = temiz(V, T, lambda m: np.c_[m[:, 0], 0 * m[:, 0], m[:, 2] - .02]); lo = agyap('Lip', V, T, None, U); tt = np.linspace(-.04, 1.04, 14)   # yuva ipi: burgulu altı tel
    H = teller('ip', [(np.stack([np.cos(p) * IW * .80, tt * BOY, np.sin(p) * ID * .84], 1), (.034, .038, .036)[i % 3]) for i in range(9) for p in [2 * np.pi * i / 9 + tt * 2 * np.pi / 3 + .07 * np.sin(tt * 2 * np.pi + i % 3 * 2)]]); f.pisir(lo, H, .05, .14)
    # tek tel: UV'si çevresini tam döner
    a, y = np.meshgrid(np.linspace(0, 2 * np.pi, 7), np.linspace(0, BOY, 5)); X = np.stack([np.cos(a) * .036, y, np.sin(a) * .036], -1); P = X.reshape(-1, 3); lo = agyap('Ltel', P, temiz(P, izgara(5, 7), lambda m: np.c_[m[:, 0], 0 * m[:, 0], m[:, 2]]), None, uv('tel', a / (2 * np.pi), y / BOY).reshape(-1, 2)); f.pisir(lo, teller('tek', [([(0, y, 0) for y in np.linspace(-.05, BOY + .05, 4)], .036)]), .02, .05)
    # köfte: iri kıyma dokusu, kızarmış yüz, üstünden süzülen sos
    X, U = kofte(); P = X.reshape(-1, 3); lo = agyap('Lk', P, temiz(P, izgara(*X.shape[:2]), lambda m: m), None, U.reshape(-1, 2)); a, p = np.meshgrid(np.linspace(0, 2 * np.pi, 420), np.linspace(1e-3, np.pi - 1e-3, 260)); d = np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1)
    hc = nrm(r.standard_normal((230, 3))); C = d @ hc.T; k2 = np.sort(C, -1)[..., -2:]; hu = np.sqrt(np.clip(2 - 2 * k2[..., 1], 0, 4)); ar = np.sqrt(np.clip(2 - 2 * k2[..., 0], 0, 4)) - hu; kab = .060 * np.sqrt(np.clip(1 - (hu / .19) ** 2, 0, 1)) - .012 * sm(.03, 0, ar); g = gaussian_filter(r.standard_normal(a.shape), 3, mode='wrap') * 6 + gaussian_filter(r.standard_normal(a.shape), 9, mode='wrap') * 10; kab = gaussian_filter(kab, 1.5) + .012 * g; hid = C.argmax(-1); ton = r.random(230)[hid]
    kr = hx('#8a4a24') * (1 - ton[..., None]) + hx('#6b3216') * ton[..., None]; kr = kr * (1 - .22 * sm(.05, 0, ar))[..., None] * (1 + .05 * g)[..., None]; kr = kr + hx('#b8743c') * (.25 * (ton > .82))[..., None]; se = sm(-.03, .03, d[..., 1] - .52 + .16 * np.sin(a * 5) + .10 * np.sin(a * 3 + 1)); kab = kab * (1 - .93 * se) + .062 * se; kr = kr * (1 - se[..., None]) + hx('#d42a18') * se[..., None]; P = (d * (1 + kab)[..., None]).reshape(-1, 3); q = izgara(*a.shape); f.pisir(lo, [agyap('Hk', P, temiz(P, q, lambda m: m), renk=kr.reshape(-1, 3))], .10, .25)
    # fesleğen
    X, U = yaprak(); P = X.reshape(-1, 3); up = lambda m: np.tile([0, 0, 1.], (len(m), 1)); lo = agyap('Ly', P, temiz(P, izgara(*X.shape[:2]), up), None, U.reshape(-1, 2)); X, _ = yaprak(160, 121); t, u = np.meshgrid(np.linspace(0, 1, 160), np.linspace(-1, 1, 121), indexing='ij'); dm = np.exp(-(X[..., 0] / .014) ** 2); yan = np.exp(-((((t - .42 * abs(u) ** 1.2 * .5) * 8.0) % 1 - .5) / .09) ** 2) * sm(.02, .10, abs(u)); X[..., 2] += .034 * np.cos((((t - .21 * abs(u) ** 1.2) * 8.0) % 1 - .5) * 6.283 + 3.14) * -.5 * sm(0, .25, abs(u)) * sm(1, .8, abs(u)) - .030 * dm - .012 * yan
    k = hx('#2f9a3c') * (1 - .35 * u[..., None] ** 2) + hx('#5cc455') * .30; k = k * (1 - .20 * t[..., None]); k = k + (hx('#b9e88a') - k) * np.clip(.75 * dm + .40 * yan, 0, 1)[..., None]; P = X.reshape(-1, 3); f.pisir(lo, [agyap('Hy', P, temiz(P, izgara(160, 121), up), renk=k.reshape(-1, 3))], .05, .15)
    # sos: domates parçaları, ot kırpıntısı, rendelenmiş peynir
    X, A, Q = sos(); P = X.reshape(-1, 3); T = temiz(P, izgara(*X.shape[:2]), lambda m: m - [0, .9, -.1]); lo = agyap('Ls', P, T, None, sos_uv(A, Q).reshape(-1, 2)); X, A, Q = sos(520, 200); dx, dy = np.gradient(X, axis=0), np.gradient(X, axis=1); n = nrm(np.cross(dy, dx)); n = n * np.sign((n * (X - [0, .9, -.1])).sum(-1))[..., None]; n[0] = [0, 1, 0]; K = np.zeros(A.shape); R_ = hx('#d62c16') * (1.06 - .20 * Q)[..., None]; R_ = R_ + (hx('#f0522a') - R_) * (.35 * sm(-.2, 1, np.sin(A * .105) * np.sin(Q * 11)))[..., None]
    gz = gaussian_filter(r.standard_normal(A.shape), (3, 5), mode=('nearest', 'wrap')) * 9; K += .004 * gz
    for i in range(46):   # domates küpleri
        i0, i1 = int(200 * r.uniform(.12, .86)), r.integers(520); c = X[i0, i1]; b = nrm(r.standard_normal(3)); e = np.cross(n[i0, i1], b); e = nrm(e); g_ = np.cross(n[i0, i1], e); s_ = r.uniform(.026, .046); q = X - c; dd = np.maximum(abs(q @ e), abs(q @ g_) * r.uniform(1, 1.5)) / s_; m = sm(1.25, .75, dd) * (np.linalg.norm(q, axis=-1) < .15); K = np.maximum(K, m * (.020 + .008 * r.random())); R_ = R_ + (hx(('#ee4a26', '#c21f10', '#f2663a')[i % 3]) - R_) * (.75 * m)[..., None]
    for i in range(120):   # kırpıntı: yeşil ot ve peynir
        i0, i1 = int(200 * r.uniform(.03, .80)), r.integers(520); c = X[i0, i1]; e = nrm(np.cross(n[i0, i1], r.standard_normal(3))); g_ = np.cross(n[i0, i1], e); q = X - c; pe = i % 3; u_, v_ = abs(q @ e) / (.030 if pe else .020), abs(q @ g_) / (.0085 if pe else .012); m = sm(1.2, .8, np.maximum(u_, v_)) * (np.linalg.norm(q, axis=-1) < .08); K = K + m * .010; R_ = R_ + (hx('#fff0b8' if pe else '#3a8f35') - R_) * m[..., None]
    X = X + n * (K * sm(1., .93, Q))[..., None]; P = X.reshape(-1, 3); f.pisir(lo, [agyap('Hs', P, temiz(P, izgara(*A.shape), lambda m: m - [0, .9, -.1]), renk=np.clip(R_, 0, 1).reshape(-1, 3))], .05, .14)
    n, ao, c = f.al(); from scipy.ndimage import distance_transform_edt as uz; bos = np.abs(c - hx('#d9a03c')).max(-1) < .004; bos[:640] = False   # sos ve köftede ışının ıskaladığı yer: en yakın komşunun rengi
    c = c[tuple(uz(np.where(np.arange(S)[:, None] < 640, False, bos), return_indices=True)[1])]; dm = np.zeros(ao.shape); dm[:646, :838] = 1   # makarna: uzakta karıncalanmasın diye oluk gölgesi ve kabartma yumuşak
    ao = 1 - (1 - ao) * (1 - .45 * dm); n = np.where(dm[..., None] > 0, .5 + (n - .5) * [.68, .68, 1.], n); g = np.clip(1 - .85 * (1 - ao), .25, 1)[..., None]; c = c * np.concatenate([g ** .38, g ** .70, g ** 1.10], -1); KAR = os.path.join(B0, '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter'); y = lambda A, ad: Image.fromarray(np.round(np.clip(A, 0, 1) * 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS).save(os.path.join(KAR, ad), optimize=True); y(c, 'sac_spagetti.png'); y(n, 'sac_spagetti_n.png'); print('pişti')
if __name__ == '__main__': yap()
