# Koltuk altı ve sırt dikişi (2026-12-24): python3 -I kol_dikis.py <giriş.fbx> <çıktı.fbx> <rapor.json>   (Sprint, kadın, Uzun, Güçlü; maskotlarda yalnız kol ucu)
# 1) Kol kalkınca kolluğun altındaki kol derisi (turuncu leke) ve gömleğin kolluğa giren ucu kumaşı delip çıkıyordu: kolluğun içinde hiç görünmeyen deri ve
#    gömlek ucu silinir, kalan uç omuz fitilinin altında biter.
# 2) Sırttaki koyu biye (gövde ağında 16×7 köşe) kumaştaki yarığın üstünde duruyor. Kumaş biyeden ayrı ağırlık taşıdığı için biyenin üstüne taşıp kenarını
#    tırtıklıyor, yarık açılınca arkası görünüyordu: kumaş biyenin altında biyenin ağırlığına geçer, biyenin yüzünün altına iner, yarık koyu üçgenlerle kapanır.
# 3) Gövde ağında eski sırt dikişinden kalmış 43 köşelik iki kırıntı yeni biyenin yanından çıkıyordu: üçgenleri silinir (köşeler durur, şekil anahtarlarının sırası bozulmaz).
# 4) Kol geriye ve yukarı gidince kolluğun ağzı ile gömlek ucu arasında açılan küçük delik iki yüzlü kumaş üçgenlerle kapanır (kama).
# 5) Kolluğun uç sırası turuncu şeridin altına girer, aradaki boşluktan arkası görünmez (serit).
# Dosya Blender'dan geçmez: sp_tisort, sp_kolluk ve sp_kol yazılır, oy_govde'de yalnız o kırıntıların yüzleri çıkar; yüz, şekil anahtarları, kemik ve klip baytı değişmez.
import sys, os, json, struct, numpy as np, scipy.sparse as sp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from bogaz import oku, yaz, dizi, dizi_yaz, ozler, bir
from scipy.spatial import cKDTree
KOLTUK = .055                   # koltuk altında yumuşatılan yarıçap (m, model)
MASKOT_IC = .04                 # maskotun kol borusunda bu yerden içerisi silinir (kolluğun ağzı .059–.076)
SERIT = .048                    # atlasta kolluğun turuncu şeridinin satırı (v)
KOYU = (.7067, .0295)          # atlasta biyenin koyu hücresi (kolluktaki fitille aynı)
YUMUSAK = 6
SINIR = .016                    # gömlek ucu kolluğun ağzından en çok bu kadar içeride kalır (m, model): ötesi silinir
YARIK = .0065                  # yarık köşesi: biye ortasından yana en çok bu kadar (m, model)
birim = lambda v: v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
def adim(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
isim = lambda d: ozler(d)[1].split(b'\0')[0].decode()

class Dosya:
    def __init__(s, yol):
        s.L, s.bas, s.son, s.H = oku(open(yol, 'rb').read()); s.O = next(d for d in s.L if d.ad == b'Objects').cocuk; s.ust = {}; s.alt = {}
        for c in (ozler(c) for c in next(d for d in s.L if d.ad == b'Connections').cocuk): s.ust.setdefault(c[1], []).append(c[2]); s.alt.setdefault(c[2], []).append(c[1])
        s.ID = {ozler(d)[0]: d for d in s.O if d.say >= 2}
    def ag(s, ad): return Parca(s, next(d for d in s.O if d.ad == b'Geometry' and isim(d).startswith(ad)))
    def kaydet(s, yol): open(yol, 'wb').write(yaz(s.L, s.bas, s.son, s.H))
class Parca:
    """üçgen ağ: V köşe, T üçgen, N ve UV üçgen köşesi başına, W köşe×kemik"""
    def __init__(s, f, g):
        s.g = g; gid = ozler(g)[0]; s.V = dizi(bir(g, b'Vertices')).reshape(-1, 3).copy(); p = dizi(bir(g, b'PolygonVertexIndex')); s.duz = len(p) % 3 == 0 and (p.reshape(-1, 3) < 0).all(0).tolist() == [False, False, True] and (p >= 0).sum() * 3 == len(p) * 2
        if s.duz: s.T = np.where(p < 0, ~p, p).reshape(-1, 3)
        else:   # dörtgenli ağ (Uzun ve Güçlü gövdesi): yalnız okunur
            son = np.nonzero(p < 0)[0]; bas = np.r_[0, son[:-1] + 1]; q = np.where(p < 0, ~p, p); s.T = np.array([(q[a], q[k], q[k + 1]) for a, b in zip(bas, son) for k in range(a + 1, b)])
        n, u = bir(g, b'LayerElementNormal'), bir(g, b'LayerElementUV')
        if s.duz: s.N = dizi(bir(n, b'Normals')).reshape(-1, 3)[dizi(bir(n, b'NormalsIndex'))].reshape(-1, 3, 3); s.UV = dizi(bir(u, b'UV')).reshape(-1, 2)[dizi(bir(u, b'UVIndex'))].reshape(-1, 3, 2)
        sk = next(i for i, d in f.ID.items() if d.ad == b'Deformer' and gid in f.ust.get(i, []) and ozler(d)[2] == b'Skin'); s.CL = [f.ID[i] for i in f.ID if sk in f.ust.get(i, []) and f.ID[i].ad == b'Deformer']
        s.KEM = [next(isim(f.ID[k]) for k in f.alt[ozler(c)[0]] if f.ID[k].ad == b'Model') for c in s.CL]; s.W = np.zeros((len(s.V), len(s.CL)))
        for j, c in enumerate(s.CL):
            if bir(c, b'Indexes') is not None: s.W[dizi(bir(c, b'Indexes')), j] = dizi(bir(c, b'Weights'))
    def kemik(s, ad): m = dizi(bir(s.CL[s.KEM.index(ad)], b'TransformLink'))[12:15]; return np.array([m[0], -m[2], m[1]])
    def agirlik(s, KEM): return s.W[:, [s.KEM.index(k) for k in KEM]]
    def parcalar(s): n = len(s.V); T = s.T; l = sp.csgraph.connected_components(sp.coo_matrix((np.ones(2 * len(T)), (np.r_[T[:, 0], T[:, 0]], np.r_[T[:, 1], T[:, 2]])), (n, n)), directed=False)[1]; return [np.nonzero(l == i)[0] for i in range(l.max() + 1)]
    def sinir(s):
        E = np.sort(np.concatenate([s.T[:, [0, 1]], s.T[:, [1, 2]], s.T[:, [2, 0]]]), 1); E, c = np.unique(E, axis=0, return_counts=True); return E[c == 1]
    def komsu_ort(s, X):   # aynı yerdeki köşeler tek sayılır
        _, w = np.unique(np.round(s.V, 5), axis=0, return_inverse=True); w = w.ravel(); T = w[s.T]; n = w.max() + 1; E = np.concatenate([T[:, [0, 1]], T[:, [1, 2]], T[:, [2, 0]]]); A = sp.coo_matrix((np.ones(2 * len(E)), (np.r_[E[:, 0], E[:, 1]], np.r_[E[:, 1], E[:, 0]])), (n, n)).tocsr(); A.data[:] = 1; Y = np.zeros((n, X.shape[1])); Y[w] = X; return ((A @ Y) / np.maximum(np.asarray(A.sum(1)), 1))[w]
    def sil(s, u):
        t = ~u; s.T, s.N, s.UV = s.T[t], s.N[t], s.UV[t]; k = np.zeros(len(s.V), bool); k[s.T.ravel()] = True; yer = np.cumsum(k) - 1; s.V, s.W, s.T = s.V[k], s.W[k], yer[s.T]
    def geo_normal(s):
        g = np.cross(s.V[s.T[:, 1]] - s.V[s.T[:, 0]], s.V[s.T[:, 2]] - s.V[s.T[:, 0]]); _, w = np.unique(np.round(s.V, 5), axis=0, return_inverse=True); w = w.ravel(); n = np.zeros((w.max() + 1, 3)); [np.add.at(n, w[s.T[:, k]], g) for k in range(3)]; return birim(n)[w]
    def yaz(s):
        assert s.duz; W = s.W.copy(); alt = np.sort(W, 1)[:, -4][:, None]; W[W < np.maximum(alt, .008)] = 0; W /= W.sum(1, keepdims=True); g = s.g; p = s.T.astype('i4').copy(); p[:, 2] = ~p[:, 2]; dizi_yaz(bir(g, b'Vertices'), s.V.ravel()); dizi_yaz(bir(g, b'PolygonVertexIndex'), p.ravel())
        E = np.sort(np.stack([s.T, np.roll(s.T, -1, 1)], 2).reshape(-1, 2), 1); dizi_yaz(bir(g, b'Edges'), np.sort(np.unique(E, axis=0, return_index=True)[1])); dizi_yaz(bir(bir(g, b'LayerElementSmoothing'), b'Smoothing'), np.ones(len(p), int))
        for ad, a, b, X in ((b'LayerElementNormal', b'Normals', b'NormalsIndex', s.N), (b'LayerElementUV', b'UV', b'UVIndex', s.UV)):
            u, i = np.unique(np.round(X.reshape(-1, X.shape[2]), 6), axis=0, return_inverse=True); dizi_yaz(bir(bir(g, ad), a), u.ravel()); dizi_yaz(bir(bir(g, ad), b), i.ravel())
        for j, c in enumerate(s.CL):
            i = np.nonzero(W[:, j] > 0)[0]
            if bir(c, b'Indexes') is not None: dizi_yaz(bir(c, b'Indexes'), i); dizi_yaz(bir(c, b'Weights'), W[i, j])
            else: assert not len(i), s.KEM[j]

def kol_ici(ts, ko, kd, R):
    """kolluğun içinde kalan deri ve gömlek ucu"""
    boy = lambda g: [np.sort(p) for p in g.parcalar()]; ko_p, kd_p = boy(ko), boy(kd); sil_d = np.zeros(len(kd.V), bool); sil_g = np.zeros(len(ts.V), bool); WK = ko.agirlik(ts.KEM); once = [len(kd.T), len(ts.T)]
    for y, i in (('r', 1), ('l', -1)):
        U = kd.kemik('upperarm_' + y); d = birim(kd.kemik('lowerarm_' + y) - U); t = lambda g: (g.V - U) @ d; ks = [p for p in ko_p if len(p) == 120 and ko.V[p, 0].mean() * i > 0][0]; as_ = [p for p in ko_p if len(p) == 60 and ko.V[p, 0].mean() * i > 0][0]
        a0, a1 = t(ko)[ks].min(), t(ko)[as_].min(); tu = [p for p in kd_p if len(p) > 200 and kd.V[p, 0].mean() * i > 0][0]; sil_d[tu[t(kd)[tu] < a1 - .010]] = True
        dik = Dikis(ko, U, d, i); q, ar, IF, IW = dik(ts.V); r = np.linalg.norm(ts.V - U - np.outer(t(ts), d), axis=1); ic = (ts.V[:, 0] * i > U[0] * i - .03) & (r < .10) & (ts.V[:, 2] > U[2] - .11) & (t(ts) < a1 + .03)
        u, j = cKDTree(ko.V[ks]).query(ts.V, 3); rk = np.linalg.norm(ko.V[ks] - U - np.outer(t(ko)[ks], d), axis=1)[j]; ic &= r < rk.mean(1) + .006
        # fitilin yayında gömlek tam fitilin altında biter; koltuk altında (yay dışı) kolluğun içinde 16 mm kalır, 2,5 mm içeri çekilir
        k = ar * ic * adim(-.004, .0, q); hedef = IF - dik.rf * .0014 + d * .0014; q0 = t(ts) - a0; w = 1 / (u + 1e-4); w /= w.sum(1, keepdims=True); m = (1 - ar) * ic * adim(.002, .010, q0); dis = birim(ts.V - U - np.outer(t(ts), d))
        V = ts.V - dis * (.0025 * m)[:, None]; m2 = .4 * m; W = ts.W * (1 - m2)[:, None] + (WK[ks][j] * w[..., None]).sum(1) * m2[:, None]; ts.V = V + (hedef - V) * k[:, None]; ts.W = W * (1 - k)[:, None] + dik.agir(IW, ts.KEM, ko.KEM) * k[:, None]
        sil_g |= ic & np.where(ar > .5, q > .002, q0 > SINIR)
        kolluk_agzi(ko, ks, dik, d, R)
    kd.sil(sil_d[kd.T].any(1) & True); ts.sil(sil_g[ts.T].all(1)); kop = np.zeros(len(ts.V), bool)
    for p in ts.parcalar():
        if len(p) < 100: kop[p] = True   # Güçlü'de gömlek ucundan kopmuş üç parça
    ts.sil(kop[ts.T].any(1)); koltuk(ts, ko, R); R['silinen_ucgen'] = dict(deri=once[0] - len(kd.T), gomlek=once[1] - len(ts.T), kopuk_kose=int(kop.sum()))

def koltuk(ts, ko, R):
    """koltuk altında gömleğin ağırlığı köşeden köşeye sıçrıyordu; kol kalkınca kumaş sivri uçlar yapıyor. Orada ağırlık ve normal komşularıyla yumuşatılır"""
    for y, i in (('r', 1), ('l', -1)):
        U = ko.kemik('upperarm_' + y); d = birim(ko.kemik('lowerarm_' + y) - U); q, ar, *_ = Dikis(ko, U, d, i)(ts.V); ks = [p for p in ko.parcalar() if len(p) == 120 and ko.V[p, 0].mean() * i > 0][0]; z = np.intersect1d(np.unique(ko.sinir()), ks); t = (ko.V[z] - U) @ d; z = z[t < np.median((ko.V[ks] - U) @ d)]
        alt = ko.V[z[np.argsort(ko.V[z, 2])[:4]]].mean(0); k = ((1 - adim(KOLTUK * .6, KOLTUK, np.linalg.norm(ts.V - alt, axis=1))) * (1 - ar) * (ts.V[:, 0] * i > 0))[:, None]; once = ts.W.copy()
        for _ in range(12): ts.W = ts.W + (ts.komsu_ort(ts.W) - ts.W) * k * .5
        G = ts.geo_normal(); f = k[ts.T]; ts.N = birim(ts.N * (1 - f) + G[ts.T] * f); R.setdefault('koltuk', []).append([int((k > .5).sum()), round(float(np.abs(ts.W - once).max()), 2)])

class Dikis:
    """omuz fitili: bir noktanın fitile göre kol boyunca yeri (q), fitilin yayında olup olmadığı (0–1), en yakın fitil ortası ve ağırlığı"""
    def __init__(s, ko, U, d, i):
        f = [np.sort(p) for p in ko.parcalar() if len(p) not in (120, 100, 60) and len(p) % 7 == 0 and ko.V[p, 0].mean() * i > 0][0]; F = ko.V[f].reshape(-1, 7, 3)[:, :6].mean(1); WF = ko.W[f].reshape(-1, 7, ko.W.shape[1]).mean(1); x = np.linspace(0, len(F) - 1, 400)
        I = lambda A: np.stack([np.interp(x, np.arange(len(F)), A[:, j]) for j in range(A.shape[1])], 1); s.U, s.d, s.F, s.W = U, d, I(F), I(WF); s.fr = birim(s.r(s.F))
    def r(s, P): return P - s.U - np.outer((P - s.U) @ s.d, s.d)
    def __call__(s, P): rz = birim(s.r(P)); j = (rz @ s.fr.T).argmax(1); s.rf = s.fr[j]; return (P - s.F[j]) @ s.d, adim(.975, .998, (rz * s.rf).sum(1)), s.F[j], s.W[j]
    @staticmethod
    def agir(W, KEM, KO): return W[:, [KO.index(k) for k in KEM]]

def kolluk_agzi(ko, ks, dik, d, R):
    """kolluğun ağız sırası omuz fitilinin altına uzanır: kol kalkınca fitilin yanında açılan küçük delik kapanır (Güçlü)"""
    z = np.intersect1d(np.unique(ko.sinir()), ks); t = (ko.V[z] - dik.U) @ d; z = z[t < np.median((ko.V[ks] - dik.U) @ d)]; q, k, F, W = dik(ko.V[z]); ko.V[z] += (F - dik.rf * .0028 - d * .0005 - ko.V[z]) * k[:, None]; ko.W[z] = ko.W[z] * (1 - k)[:, None] + W * k[:, None]; R.setdefault('agiz', []).append([len(z), int((k > .5).sum())])

def biyeler(gv):
    for p in gv.parcalar():
        if len(p) == 112:
            q = np.sort(p); P = gv.V[q].reshape(-1, 7, 3)[:, :6]; C = P.mean(1); T = birim(np.gradient(C, axis=0)); n = birim(P[:, 1] + P[:, 2] - P[:, 4] - P[:, 5]); n = birim(n - (n * T).sum(1)[:, None] * T); n *= np.sign((n[:, 1] * -1).sum()); yield q, C, T, n, np.linalg.norm(P[:, 0] - C, axis=1), np.abs(((P - C[:, None]) * n[:, None]).sum(2)).max(1)

def adimla(W, KEM):
    """ağırlığı oyunun 1/31 adımına yuvarlar, önce üst kol: kol en yukarıdayken üst kolun bir adımı 9 mm oynatır, biye ile kumaş aynı adımda olmalı"""
    W = W / W.sum(1, keepdims=True); o = np.argsort(-W, 1); a = W.copy(); np.put_along_axis(a, o[:, 4:], 0, 1); a /= a.sum(1, keepdims=True); u = [j for j, k in enumerate(KEM) if k.startswith('upperarm')]; n = np.zeros_like(a); n[:, u] = np.round(a[:, u] * 31); b = [j for j in range(len(KEM)) if j not in u]
    x = a[:, b] / np.maximum(a[:, b].sum(1, keepdims=True), 1e-9) * (31 - n[:, u].sum(1))[:, None]; m = np.floor(x + 1e-6); k = np.round(31 - n[:, u].sum(1) - m.sum(1)).astype(int); r = np.argsort(np.argsort(-(x - m), 1, kind='stable'), 1); n[:, b] = m + (r < k[:, None]); return n / 31

def duzelen(U): return np.minimum.accumulate(U, 0)   # üst kolun payı koltuk altından yakaya hep azalır

def biye_agirlik(gv, q, W, KEM):
    """biyenin 112 köşesine yeni ağırlık; gövde ağının öbür köşeleri değişmez"""
    for j, (c, ad) in enumerate(zip(gv.CL, gv.KEM)):
        w = W[:, KEM.index(ad)] if ad in KEM else np.zeros(len(q)); I = bir(c, b'Indexes')
        if I is None: assert not w.any(), ad; continue
        i, y = dizi(I), dizi(bir(c, b'Weights')); k = ~np.isin(i, q); z = w > 0
        if k.all() and not z.any(): continue
        dizi_yaz(I, np.r_[i[k], q[z]]); dizi_yaz(bir(c, b'Weights'), np.r_[y[k], w[z]])

def biye_yeri(C, n, P):
    """P'nin biyeye göre yeri: boyunca s (sıra), yana e, yüze doğru h, uçtan taşma"""
    k = 12; x = np.linspace(0, len(C) - 1, (len(C) - 1) * k + 1); I = lambda A: np.stack([np.interp(x, np.arange(len(C)), A[:, j]) for j in range(A.shape[1])], 1); c, m = I(C), birim(I(n)); T = birim(np.gradient(c, axis=0)); i = cKDTree(c).query(P)[1]; v = P - c[i]; al = (v * T[i]).sum(1); u = ((i == 0) | (i == len(c) - 1)) * np.abs(al)
    h = (v * m[i]).sum(1); yan = np.cross(T[i], m[i]); return x[i], (v * yan).sum(1), h, u, yan, m[i]

def sirt(ts, gv, R):
    WG = gv.agirlik(ts.KEM); R['biye'] = []
    for q, C, T, n, en, kal in biyeler(gv):
        x, e, h, u, yan, m = biye_yeri(C, n, ts.V); WR = WG[q].reshape(-1, 7, WG.shape[1]).mean(1); WR[:, [j for j, a in enumerate(ts.KEM) if a.startswith('upperarm')]] = duzelen(WR[:, [j for j, a in enumerate(ts.KEM) if a.startswith('upperarm')]]); WR = adimla(WR, ts.KEM); biye_agirlik(gv, q, np.repeat(WR, 7, 0), ts.KEM); A = np.stack([np.interp(x, np.arange(len(C)), WR[:, j]) for j in range(WR.shape[1])], 1); E = np.interp(x, np.arange(len(C)), en); K = np.interp(x, np.arange(len(C)), kal)
        govde = np.zeros(len(ts.V), bool); govde[max(ts.parcalar(), key=len)] = True; ya = govde & (np.abs(h) < .02); uz = np.hypot(np.abs(e), u); k = (1 - adim(.006, .034, uz)) * ya; ts.W = ts.W * (1 - k)[:, None] + A * k[:, None]
        for _ in range(YUMUSAK):   # biyenin yanında ağırlık sıçraması kumaşta basamak yapıyordu; biyenin altı sabit kalır
            L = ts.komsu_ort(ts.W); z = (adim(.005, .014, uz) * (1 - adim(.022, .034, uz)) * (np.abs(h) < .02) * govde * .5)[:, None]; ts.W = ts.W * (1 - z) + L * z
        # yarığın iki kenarı
        B = ts.sinir(); y = np.zeros(len(ts.V), bool); y[B.ravel()] = True; y &= ya & (np.abs(e) < YARIK) & (u < .002); on = [int(y.sum()), round(float((h[y] - K[y] * .3).max(initial=0)) * 1750, 1)]
        hs = np.full(len(e), np.inf); b = np.abs(e) < E; hs[b] = -.0022; b2 = (np.abs(e) >= E) & (np.abs(e) < E + .006); hs[b2] = -.0022 + (np.abs(e[b2]) - E[b2]) * .5; hedef = np.where(ya & (u < .001), np.minimum(h, hs), h); hedef = np.where(y, -.0022, hedef); e2 = np.where(y, np.clip(e, -.0016, .0016), e); ts.V = ts.V + m * (hedef - h)[:, None] + yan * (e2 - e)[:, None]
        # köprü: iki kenar arasındaki yarık koyu üçgenle kapanır
        ka = {}; [ka.setdefault(a, []).append(b_) or ka.setdefault(b_, []).append(a) for a, b_ in B if y[a] and y[b_]]; gor = set(); Z = []
        for v in sorted(ka, key=lambda v: (len(ka[v]), x[v])):
            if v in gor: continue
            z = [v]; gor.add(v)
            while True:
                g = [w for w in ka[z[-1]] if w not in gor]
                if not g: break
                z.append(g[0]); gor.add(g[0])
            if len(z) > 1: Z.append(z)
        Y = []
        for z in Z:   # tek zincirse (alt uçta birleşen iki kenar) uçtan böl
            i = int(np.argmin(x[z])) if x[z].argmin() not in (0, len(z) - 1) else None; Y += [z] if i is None else [z[:i + 1], z[i:]]
        Y = [z if x[z[0]] <= x[z[-1]] else z[::-1] for z in Y]
        for z in Y:   # kenar köşeleri çizgi boyunca sıralı: geri dönen köşe kumaşı ters katlıyor, normali içeri bakıyordu
            a = np.maximum.accumulate(x[z]); b_ = np.minimum.accumulate(x[z][::-1])[::-1]; xs = (a + b_) / 2 + np.linspace(-.02, .02, len(z)) * len(z) / 2; xs = np.clip(xs, 0, len(C) - 1); i0 = np.arange(len(C)); I = lambda M: np.stack([np.interp(xs, i0, M[:, j]) for j in range(M.shape[1])], 1); mm = birim(I(n)); tt = birim(I(T))
            ts.V[z] = I(C) - mm * .0022 + np.cross(tt, mm) * np.clip(e[z], -.001, .001)[:, None]; ts.W[z] = I(WR); x[z] = xs
        sol = [z for z in Y if np.mean(e[z]) < 0]; sag = [z for z in Y if np.mean(e[z]) >= 0]; TT = []
        if sol and sag:
            a = [v for z in sorted(sol, key=lambda z: x[z[0]]) for v in z]; b_ = [v for z in sorted(sag, key=lambda z: x[z[0]]) for v in z]; i = j = 0
            while i < len(a) - 1 or j < len(b_) - 1:
                if j == len(b_) - 1 or (i < len(a) - 1 and x[a[i + 1]] <= x[b_[j + 1]]): t = (a[i], a[i + 1], b_[j]); i += 1
                else: t = (a[i], b_[j + 1], b_[j]); j += 1
                if len(set(t)) == 3: TT.append(t)
        if TT:
            TT = np.array(TT); g = np.cross(ts.V[TT[:, 1]] - ts.V[TT[:, 0]], ts.V[TT[:, 2]] - ts.V[TT[:, 0]]); c = (g * m[TT[:, 0]]).sum(1) < 0; TT[c] = TT[c][:, [0, 2, 1]]; ts.T = np.r_[ts.T, TT]; ts.N = np.r_[ts.N, m[TT]]; ts.UV = np.r_[ts.UV, np.tile(np.array(KOYU), (len(TT), 3, 1))]
        k = ya & (uz < .010); ts.W[k] = adimla(ts.W[k], ts.KEM); G = ts.geo_normal(); f = (1 - adim(.008, .016, uz)) * ya; f = f[ts.T][..., None]; ts.N = birim(ts.N * (1 - f) + G[ts.T] * f); R['biye'].append(dict(yarik_kose=on[0], kopru=len(TT), zincir=[len(z) for z in Y]))

def yuz_sil(gv, k):
    """k köşelerinden birine değen yüzleri siler; köşeler durur (dörtgenli ve şekil anahtarlı ağda da çalışır)"""
    g = gv.g; p = dizi(bir(g, b'PolygonVertexIndex')); son = np.nonzero(p < 0)[0]; no = np.zeros(len(p), int); no[son[:-1] + 1] = 1; no = np.cumsum(no); v = np.where(p < 0, ~p, p); at = np.zeros(len(son), bool); np.logical_or.at(at, no, k[v]); kal = ~at[no]
    n, u, d = bir(g, b'LayerElementNormal'), bir(g, b'LayerElementUV'), bir(bir(g, b'LayerElementSmoothing'), b'Smoothing'); a, b, c = (dizi(x) for x in (bir(n, b'NormalsIndex'), bir(u, b'UVIndex'), d)); assert len(a) == len(b) == len(p) and len(c) == len(son)
    p = p[kal]; dizi_yaz(bir(g, b'PolygonVertexIndex'), p); dizi_yaz(bir(n, b'NormalsIndex'), a[kal]); dizi_yaz(bir(u, b'UVIndex'), b[kal]); dizi_yaz(d, c[~at])
    son = np.nonzero(p < 0)[0]; ilk = np.r_[0, son[:-1] + 1]; v = np.where(p < 0, ~p, p); w = np.roll(v, -1); w[son] = v[ilk]
    if bir(g, b'Edges') is not None: dizi_yaz(bir(g, b'Edges'), np.sort(np.unique(np.sort(np.stack([v, w], 1), 1), axis=0, return_index=True)[1]))
    return int(at.sum())

def kirinti(gv, R):
    """eski dikişin kalan yüzleri"""
    B = [C for _, C, *_ in biyeler(gv)]; k = np.zeros(len(gv.V), bool)
    for q in gv.parcalar():
        if 8 < len(q) < 60 and min(cKDTree(np.stack([np.interp(np.linspace(0, len(C) - 1, 151), np.arange(len(C)), C[:, j]) for j in range(3)], 1)).query(gv.V[q])[0].max() for C in B) < .012: k[q] = True
    R['kirinti'] = dict(kose=int(k.sum()), yuz=yuz_sil(gv, k))

def maskot(f, R):
    """Kedi, panda, tavşan, robot: kolun kolluk içindeki ucu (kapak ve ilk sıra) kol kalkınca tişörtü delip çıkıyordu; yüzleri silinir. Tişört ağı değişmez."""
    gv = f.ag(next(isim(d) for d in f.O if d.ad == b'Geometry' and '_govde' in isim(d))); k = np.zeros(len(gv.V), bool)
    for y in 'rl':
        U = gv.kemik('upperarm_' + y); d = birim(gv.kemik('lowerarm_' + y) - U)
        for q in gv.parcalar():
            t = (gv.V[q] - U) @ d; e = np.linalg.norm(gv.V[q] - U - np.outer(t, d), axis=1)
            if len(q) == 82 and -.02 < t.min() < 0 and e[t.argmin()] < .01: k[q[t < MASKOT_IC]] = True
    R['kol_ucu'] = dict(kose=int(k.sum()), yuz=yuz_sil(gv, k))

def kama(ts, ko, R):
    """Kolun altındaki kama: kol geriye ve yukarı gidince kolluğun ağzı gömlek ucundan ayrılıp koltuk altında delik açıyordu. Kolluk ağzının kopyası (aynı yer, aynı
    ağırlık) gömlek ucuna kumaş üçgenlerle bağlanır; kol aşağıdayken kolluğun içinde kalır. En sonda çalışır: ağız köşesinin ağırlığı kollukla aynı kalmalı."""
    def halka(g, sec):   # aynı yerdeki köşeler tek; sınır halkası sırayla
        _, ilk, w = np.unique(np.round(g.V, 5), axis=0, return_index=True, return_inverse=True); w = w.ravel(); T = w[g.T]; T = T[(T[:, 0] != T[:, 1]) & (T[:, 1] != T[:, 2]) & (T[:, 0] != T[:, 2])]; E, c = np.unique(np.sort(np.concatenate([T[:, [0, 1]], T[:, [1, 2]], T[:, [2, 0]]]), 1), axis=0, return_counts=True); E = E[c == 1]; E = E[sec(g.V[ilk])[E].all(1)]; ka = {}
        for a, b in E: ka.setdefault(a, []).append(b); ka.setdefault(b, []).append(a)
        L, gor = [], set()
        for v in sorted(ka, key=lambda v: len(ka[v])):
            if v in gor: continue
            z = [v]; gor.add(v)
            while True:
                n = [u for u in ka[z[-1]] if u not in gor]
                if not n: break
                z.append(n[0]); gor.add(n[0])
            L.append(ilk[z])
        return L
    ek = [[], [], [], [], []]; n0 = len(ts.V); R['kama'] = []
    for y, i in (('r', 1), ('l', -1)):
        U = ko.kemik('upperarm_' + y); d = birim(ko.kemik('lowerarm_' + y) - U); dik = Dikis(ko, U, d, i); sec = lambda P: (P[:, 0] * i > U[0] * i - .03) & (np.linalg.norm(P - U, axis=1) < .12)
        a = max((z for z in halka(ko, sec) if len(z) > 9 and ((ko.V[z] - U) @ d).max() < .02), key=len); b = max(halka(ts, sec), key=len); alt = birim(dik.r(ko.V[a[dik(ko.V[a])[1] < .5]]).mean(0)); yan = np.cross(d, alt)
        aci = lambda P: np.arctan2(dik.r(P) @ yan, dik.r(P) @ alt)
        def parca(z, V, lim):   # koltuk altından iki yana lim açısına kadar
            f = aci(V[z]); k = int(np.abs(f).argmin()); z, f = np.roll(z, len(z) // 2 - k), np.roll(f, len(z) // 2 - k); k = len(z) // 2; z, f = (z[::-1], f[::-1]) if f[min(k + 3, len(z) - 1)] < f[k - 3] else (z, f); l = r = k
            while l > 0 and f[l] > lim[0] and f[l - 1] < f[k] + 1: l -= 1
            while r < len(z) - 1 and f[r] < lim[1] and f[r + 1] > f[k] - 1: r += 1
            return z[l:r + 1], np.maximum.accumulate(f[l:r + 1])
        fa = aci(ko.V[a]); ic = dik(ko.V[a])[1] < .9; za, fa = parca(a, ko.V, (fa[ic].min() - .05, fa[ic].max() + .05)); zb, fb = parca(b, ts.V, (fa[0], fa[-1])); na = n0 + len(ek[0]); ek[0] += list(ko.V[za] - birim(dik.r(ko.V[za])) * .0004); ek[1] += list(ko.agirlik(ts.KEM)[za]); p = q = 0; T = []
        ia = np.arange(na, na + len(za))
        while p < len(za) - 1 or q < len(zb) - 1:
            if q == len(zb) - 1 or (p < len(za) - 1 and fa[p + 1] <= fb[q + 1]): T.append((ia[p], ia[p + 1], zb[q])); p += 1
            else: T.append((ia[p], zb[q + 1], zb[q])); q += 1
        X = np.r_[ts.V, np.array(ek[0])]; T = np.array(T); uv = np.array([ts.UV[ts.T == v][0] if (ts.T == v).any() else (np.nan,) * 2 for v in range(n0)] + [(np.nan,) * 2] * len(ek[0])); uva = uv[zb[np.abs(fb[None] - fa[:, None]).argmin(1)]]; uv[ia] = uva; g = np.cross(X[T[:, 1]] - X[T[:, 0]], X[T[:, 2]] - X[T[:, 0]]); m = birim(dik.r(X[T].mean(1))); c = (g * m).sum() < 0; T = T[:, [0, 2, 1]] if c else T
        ek[2] += list(T); ek[3] += list(birim(dik.r(X[T].reshape(-1, 3))).reshape(-1, 3, 3)); ek[4] += list(uv[T]); R['kama'].append([len(za), len(zb), 2 * len(T)])
        # iki yüzlü: deliğin iki yanından da kumaş görünür. Arka yüz kendi köşeleriyle yazılır, aynı köşeli ters üçgeni içe aktarıcılar siliyor
        k, w = np.unique(T, return_inverse=True); w = w.reshape(T.shape) + n0 + len(ek[0]); WA = np.r_[ts.W, np.array(ek[1])]; N = np.array(ek[3][-len(T):]); r = [0, 2, 1]; ek[0] += list(X[k]); ek[1] += list(WA[k]); ek[2] += list(w[:, r]); ek[3] += list(-N[:, r]); ek[4] += list(uv[T][:, r])
    ts.V = np.r_[ts.V, ek[0]]; ts.W = np.r_[ts.W, ek[1]]; ts.T = np.r_[ts.T, ek[2]]; ts.N = np.r_[ts.N, ek[3]]; ts.UV = np.r_[ts.UV, ek[4]]

def serit(ko, kd, R):
    """Kolluğun uç sırası turuncu şeridin altına 1 mm girer: arada 2–6 mm boşluk vardı, oradan kol derisi görünüyordu; deri silinince boşluktan saha görünürdü (Uzun, Güçlü)."""
    uv = np.zeros((len(kd.V), 2)); uv[kd.T.ravel()] = kd.UV.reshape(-1, 2); R['serit'] = []
    for y, i in (('r', 1), ('l', -1)):
        U = ko.kemik('upperarm_' + y); d = birim(ko.kemik('lowerarm_' + y) - U); t = lambda V: (V - U) @ d; r = lambda V: V - U - np.outer(t(V), d); ks = [np.sort(p) for p in ko.parcalar() if len(p) == 120 and ko.V[p, 0].mean() * i > 0][0]; z = np.intersect1d(np.unique(ko.sinir()), ks); z = z[t(ko.V[z]) > np.median(t(ko.V[ks]))]
        s = np.nonzero((np.abs(uv[:, 1] - SERIT) < .012) & (kd.V[:, 0] * i > 0) & (np.abs(t(kd.V) - t(ko.V[z]).max()) < .012))[0]; s = s[t(kd.V[s]) < t(kd.V[s]).min() + .0005]; j = (birim(r(ko.V[z])) @ birim(r(kd.V[s])).T).argmax(1); H = kd.V[s][j] - birim(r(kd.V[s][j])) * .0008 + d * .001
        R['serit'].append([len(z), len(s), round(float(np.linalg.norm(H - ko.V[z], axis=1).max()) * 1750, 1)]); ko.V[z] = H; assert R['serit'][-1][2] < 25

def temizle(ts, R):
    """kırık normal: yüzün gerçek yönüne ters bakan köşe koyu leke yapıyordu (Güçlü, sırt)"""
    G = ts.geo_normal(); k = (ts.N * G[ts.T]).sum(2) < .35; ts.N[k] = G[ts.T][k]; R['normal'] = int(k.sum())

if __name__ == '__main__':
    f = Dosya(sys.argv[1]); R = {}
    if any(d.ad == b'Geometry' and isim(d).startswith('sp_tisort') for d in f.O):
        ts, ko, kd, gv = f.ag('sp_tisort'), f.ag('sp_kolluk'), f.ag('sp_kol__'), f.ag('oy_govde'); kol_ici(ts, ko, kd, R); sirt(ts, gv, R); temizle(ts, R); kirinti(gv, R); serit(ko, kd, R); kama(ts, ko, R); ts.yaz(); kd.yaz(); ko.yaz()
    else: maskot(f, R)
    f.kaydet(sys.argv[2]); json.dump(R, open(sys.argv[3], 'w'), ensure_ascii=False); print(R)
