# Saç kenarını kafaya oturtur (2026-12-24): python3 -I sac_sakak.py <giriş.fbx> <gövde ağı> <çıktı.fbx> <rapor.json>   (Güçlü, Uzun)
# Saçlar (sac_ayk.py) eski kafa derisinden kurulmuştu; sonra Güçlü ve Uzun'un yüzü ve şakağı insan yüzüne göre yeniden biçimlendi
# (kapak, ağız, göz işleri) ve saçın alt kenarı şakakta ve favoride kafadan 1-1,6 cm havada kaldı: 3/4 açıdan saç kafadan ayrık,
# dolapta denenen saç yukarıda oturuyor görünüyordu. Burada her saçın açık kenarı derinin KENAR_PAY dışına çekilir; kenardan
# HALKA halka içeriye kadar kayma harmonik olarak söner (saçın biçimi bozulmaz). Kafadan YAKIN'dan uzak kenar (at kuyruğu ucu,
# örgü) ve deriye oturmayan ek parçalar (diken, dread, topuz) dokunulmaz. Ayrıca saçın kapladığı yerde saç yüzeyinden çıkan deri
# (başın arkasının ortası, tepe yanları; eski kusur) için çevredeki saç biraz dışarı alınır (cikinti). Dosya Blender'dan geçmez: yalnız saç ağlarının köşe konumları yazılır; üçgen, UV, ağırlık, klip aynı.
import sys, os, json, numpy as np, scipy.sparse as sp, scipy.sparse.linalg as sl, scipy.sparse.csgraph
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from bogaz import oku, yaz, dizi, dizi_yaz, ozler, bir
from scipy.spatial import cKDTree
KENAR_PAY, ESIK, YAKIN, HALKA, HALKA_PAY = float(os.environ.get('KENAR_PAY', '.0008')), .0016, .025, int(os.environ.get("HALKA", 5)), float(os.environ.get("HALKA_PAY", ".0007"))

def ucgenler(p):
    T, s = [], []
    for i in p.tolist():
        s.append(i if i >= 0 else ~i)
        if i < 0: T += [(s[0], s[k], s[k + 1]) for k in range(1, len(s) - 1)]; s = []
    return np.array(T)

def en_yakin(P, V, T):
    """her P için üçgen ağına en yakın nokta ve yüz normali (kaba: yakın köşelerin üçgenlerinden kesin hesap)"""
    A, B, C = V[T[:, 0]], V[T[:, 1]], V[T[:, 2]]; Nf = np.cross(B - A, C - A); Nf /= np.linalg.norm(Nf, axis=1)[:, None] + 1e-20
    kd = cKDTree((A + B + C) / 3); _, aday = kd.query(P, 24)
    Q = np.zeros_like(P); N = np.zeros_like(P); Dm = np.full(len(P), 1e9)
    for j in range(aday.shape[1]):
        t = aday[:, j]; a, b, c = A[t], B[t], C[t]; q = nokta_ucgen(P, a, b, c); d = np.linalg.norm(P - q, axis=1); m = d < Dm
        Q[m], N[m], Dm[m] = q[m], Nf[t][m], d[m]
    return Q, N, Dm

def nokta_ucgen(p, a, b, c):   # Ericson, vektörel
    ab, ac, ap = b - a, c - a, p - a; d1, d2 = (ab * ap).sum(1), (ac * ap).sum(1)
    bp = p - b; d3, d4 = (ab * bp).sum(1), (ac * bp).sum(1); cp = p - c; d5, d6 = (ab * cp).sum(1), (ac * cp).sum(1)
    va = d3 * d6 - d5 * d4; vb = d5 * d2 - d1 * d6; vc = d1 * d4 - d3 * d2
    den = va + vb + vc; den = np.where(np.abs(den) < 1e-30, 1e-30, den); v = vb / den; w = vc / den; r = a + ab * v[:, None] + ac * w[:, None]
    def sec(m, x): r[m] = x[m]
    m = (vc <= 0) & (d1 >= 0) & (d3 <= 0); v1 = d1 / np.where(d1 - d3 == 0, 1, d1 - d3); sec(m, a + ab * v1[:, None])
    m = (vb <= 0) & (d2 >= 0) & (d6 <= 0); w1 = d2 / np.where(d2 - d6 == 0, 1, d2 - d6); sec(m, a + ac * w1[:, None])
    m = (va <= 0) & ((d4 - d3) >= 0) & ((d5 - d6) >= 0); w2 = (d4 - d3) / np.where((d4 - d3) + (d5 - d6) == 0, 1, (d4 - d3) + (d5 - d6)); sec(m, b + (c - b) * w2[:, None])
    sec((d1 <= 0) & (d2 <= 0), a); sec((d3 >= 0) & (d4 <= d3), b); sec((d6 >= 0) & (d5 <= d6), c)
    return r

def oturt(S, TS, G, TG):
    E = np.sort(np.r_[TS[:, [0, 1]], TS[:, [1, 2]], TS[:, [2, 0]]], 1); e, n = np.unique(E, axis=0, return_counts=True)
    sinir = np.unique(e[n == 1]); Q, Nn, D = en_yakin(S, G, TG); sg = np.sign(((S - Q) * Nn).sum(1)); s = D * sg
    n0 = len(S); A0 = sp.coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n0, n0)); _, par = sp.csgraph.connected_components(A0 + A0.T, directed=False)
    deri = np.unique(par[s < .004])   # deriye oturan parçalar (kabuk); diken, dread, topuz gibi saçın üstündeki ekler değil
    oy = sinir[(s[sinir] > ESIK) & (s[sinir] < YAKIN) & np.isin(par[sinir], deri)]
    if not len(oy): return S, dict(sinir=int(len(sinir)), oynayan=0)
    n_ = len(S); Ad = sp.coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n_, n_)); Ad = ((Ad + Ad.T) > 0).astype(float).tocsr()
    hal = np.full(n_, 99); hal[oy] = 0; on = np.zeros(n_, bool); on[oy] = True
    for k in range(1, HALKA + 1):
        yeni = (Ad @ on.astype(float) > 0) & (hal == 99); hal[yeni] = k; on |= yeni
    # kayma deri normali boyunca: kenarda fazlalık (s − KENAR_PAY) tamamen alınır, içeride harmonik söner; hiçbir köşe deriye KENAR_PAY'dan yaklaşmaz
    r = np.zeros(n_); r[oy] = s[oy] - KENAR_PAY
    serbest = np.nonzero((hal > 0) & (hal <= HALKA) & ~np.isin(np.arange(n_), sinir))[0]
    if len(serbest):
        L = sp.diags(np.asarray(Ad.sum(1)).ravel()) - Ad; Lff = L[serbest][:, serbest].tocsc(); Lfb = L[serbest]
        r[serbest] = sl.spsolve(Lff, -(Lfb @ r - Lff @ r[serbest]))
    # içerideki halkalar deriye kenardan daha az yaklaşır (halka başına HALKA_PAY): ince üçgenler deriye girip delik açmasın
    pay = KENAR_PAY + HALKA_PAY * np.where(hal <= HALKA, hal, 0)
    r = np.clip(np.minimum(r, s - pay), 0, None)
    # üçgen içi deriye girmesin (yüzde delik): ağırlık merkezi ve kenar ortaları deriden KENAR_PAY/2 yakınsa o üçgenin köşeleri geri alınır
    oyn = r > 0; Tm = TS[oyn[TS].any(1)]
    def ornek(Yt):
        A_, B_, C_ = Yt[Tm[:, 0]], Yt[Tm[:, 1]], Yt[Tm[:, 2]]
        W_ = [(1/3, 1/3), (.5, .5), (0, .5), (.5, 0), (.6, .2), (.2, .6), (.2, .2), (.75, .25), (.25, .75), (0, .25), (0, .75), (.25, 0), (.75, 0)]
        Q_ = np.concatenate([A_ * (1 - u - v) + B_ * u + C_ * v for u, v in W_]); q_, n_, d_ = en_yakin(Q_, G, TG)
        return (d_ * np.sign(((Q_ - q_) * n_).sum(1))).reshape(len(W_), -1).min(0)
    sq0 = ornek(S)   # zaten deriye yakın olan üçgen (eski hali) sayılmaz: yalnız kaymayla kötüleşen
    for tur in range(12):
        sq = ornek(S - Nn * r[:, None]); kotu = Tm[(sq < KENAR_PAY * .5) & (sq < sq0 - 2e-5)]
        if not len(kotu): break
        r[np.unique(kotu)] *= .75
    d = -Nn * r[:, None]
    Y = S + d; Q2, N2, D2 = en_yakin(Y, G, TG); s2 = D2 * np.sign(((Y - Q2) * N2).sum(1))
    ic = (s2 < KENAR_PAY * .5) & (r > 0); Y[ic] = Q2[ic] + N2[ic] * KENAR_PAY * .5
    return Y, dict(sinir=int(len(sinir)), oynayan=int(len(oy)), ic_kalan=int(ic.sum()), once_mm=round(float(s[oy].max()) * 1000, 1), sonra_mm=round(float(s2[oy].max()) * 1000, 1),
                   en_cok_kayma_mm=round(float(np.linalg.norm(d, axis=1).max()) * 1000, 1), delik_turu=tur)

def cikinti(S, TS, G, TG, ust_pay=float(os.environ.get('UST_PAY', '.002')), en_cok=.007, kenar_uzak=.025, tavan=.009, tur=6):
    """saçın kapladığı yerde saç yüzeyinden çıkan deri köşeleri (başın arkasının ortası, tepe yanları; eski kusur): deriye en yakın
    saç üçgeninin köşeleri saç normali yönünde, deri ust_pay altında kalacak kadar dışarı alınır, bir halka komşu yarı yarıya izler.
    Yalnız saçın açık kenarından kenar_uzak ötede (kulak ve ense kenarındaki ten saçın altında değil, dışındadır); köşe başına en çok
    tavan kadar (silüet değişmesin); yalnız kabuk (deriye yaslı parça); temiz olana kadar en çok `tur` kez."""
    E = np.sort(np.r_[TS[:, [0, 1]], TS[:, [1, 2]], TS[:, [2, 0]]], 1); e, n = np.unique(E, axis=0, return_counts=True); n_ = len(S)
    Ad = sp.coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n_, n_)); Ad = ((Ad + Ad.T) > 0).astype(float).tocsr()
    _, par = sp.csgraph.connected_components(Ad, directed=False)
    # kabuk: saç çizgisi boyunca açık kenarı olan (en az 30 köşe) ve deriye yaslı köşesi en çok olan parça; örgü, dread, diken değil
    yakin = cKDTree(G).query(S)[0] < .006; sinir = np.unique(e[n == 1]); ks = np.bincount(par[sinir], minlength=par.max() + 1)
    puan = np.bincount(par[yakin], minlength=par.max() + 1) * (ks >= 30)
    if not puan.any(): return S, 0
    kabuk = par == puan.argmax(); sinir = sinir[kabuk[sinir]]; TK = TS[kabuk[TS[:, 0]]]
    if not len(sinir): return S, 0
    uzak = (cKDTree(S[sinir]).query(S)[0] > kenar_uzak) & kabuk
    kut = (G[:, 2] > S[:, 2].min()) & np.all((G >= S.min(0) - .01) & (G <= S.max(0) + .01), 1); gi = np.nonzero(kut)[0]
    Y = S.copy(); ilk = 0; top = np.zeros(n_)
    for t in range(tur):
        Fn = np.cross(Y[TS[:, 1]] - Y[TS[:, 0]], Y[TS[:, 2]] - Y[TS[:, 0]]); Nv = np.zeros_like(Y)
        for k in range(3): np.add.at(Nv, TS[:, k], Fn)
        Nv /= np.linalg.norm(Nv, axis=1)[:, None] + 1e-20
        q, nn, d = en_yakin(G[gi], Y, TK); sg = d * np.sign(((G[gi] - q) * nn).sum(1))
        tri = cKDTree((Y[TK[:, 0]] + Y[TK[:, 1]] + Y[TK[:, 2]]) / 3).query(q)[1]
        kotu = (sg > -ust_pay) & (sg < en_cok) & (d < .015) & uzak[TK[tri]].all(1)
        if t == 0: ilk = int(kotu.sum())
        if not kotu.any(): break
        amt = np.zeros(n_)
        for tr_, a in zip(tri[kotu], sg[kotu] + ust_pay + .0005): amt[TK[tr_]] = np.maximum(amt[TK[tr_]], a)
        amt = np.maximum(amt, .5 * (Ad @ amt) / np.maximum(np.asarray(Ad.sum(1)).ravel(), 1)); amt[~uzak] = 0
        amt = np.minimum(amt, tavan - top); top += amt
        Y = Y + Nv * amt[:, None]
    return Y, ilk

if __name__ == '__main__':
    src, ag, out, rap = sys.argv[1:5]; L, bas, son, H = oku(open(src, 'rb').read())
    O = next(d for d in L if d.ad == b'Objects').cocuk; isim = lambda d: ozler(d)[1].split(b'\0')[0].decode()
    GEO = {isim(d): d for d in O if d.ad == b'Geometry'}
    g = next(v for k, v in GEO.items() if k.startswith(ag)); G = dizi(bir(g, b'Vertices')).reshape(-1, 3).astype(float); TG = ucgenler(dizi(bir(g, b'PolygonVertexIndex')))
    R = {}
    for ad, d in sorted(GEO.items()):
        if not ad.startswith('sac_') or ad.startswith('sac_sprint'): continue
        S = dizi(bir(d, b'Vertices')).reshape(-1, 3).astype(float); TS = ucgenler(dizi(bir(d, b'PolygonVertexIndex'))); Y, R[ad] = oturt(S, TS, G, TG)
        Y, R[ad]['cikan_deri'] = cikinti(Y, TS, G, TG)
        if R[ad]['oynayan'] or R[ad]['cikan_deri']: dizi_yaz(bir(d, b'Vertices'), Y.ravel())
    if out != '-': open(out, 'wb').write(yaz(L, bas, son, H))
    json.dump(R, open(rap, 'w'), ensure_ascii=False, indent=1); [print(k, v) for k, v in R.items()]
