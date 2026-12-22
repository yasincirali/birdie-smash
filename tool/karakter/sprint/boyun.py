# Boyun ve yaka (2026-12-22, yasin: "Boyunlarda bir sorun var gibi"). anatomi.py (Sprint, kadın) ve tip_beden.py (Güçlü, Uzun) çağırır.
#   Önce: kaynak boyun derisi oluklu, çeneyle birleşme basamaklı; yaka ağırlığı gömlekten köşe köşe alındığı için pozda dalgalanıyordu;
#   Güçlü ve Uzun'da eski boyunla yeni boyun arasında kademe vardı.
#   Şimdi: yakadan başa tek boyun (üstte çeneye kavisle açılır, altta omuza doğru genişler, hafif boyun kası); yaka, gömlek ağzı ve boynun
#   dibi aynı düzgün ağırlığı alır (açının düşük frekanslı işlevi), birbirinden ayrılamaz. Ten: düz ten hücresi.
import math, numpy as np
TUR = 30
from agkit import *
TEN_UV = (.5 + 5.5 / 12, .5 - 5.5 / 12); N = 64
def yaka_bul(gv): return [p for p in gv.parcalar() if len(p) == 540][0]
def alan(gv):
    """yaka fitilinin orta çizgisi: om (eksen), fr, fz (açı → yarıçap, yükseklik)"""
    from anatomi import fourier
    Y = gv.V[yaka_bul(gv)].reshape(60, 9, 3); m = Y[:, :8].mean(1); om = np.array([0, (m[:, 1].max() + m[:, 1].min()) / 2, 0]); a = np.arctan2(m[:, 0], m[:, 1] - om[1]); return om, fourier(a, np.hypot(m[:, 0], m[:, 1] - om[1]), 4), fourier(a, m[:, 2], 4)
def yakala(P, om, fr, fz):
    """her noktanın yaka halkasına uzaklığı ve halkadaki açısı"""
    A = np.linspace(-math.pi, math.pi, 720, endpoint=False); C = np.column_stack([om[0] + fr(A) * np.sin(A), om[1] + fr(A) * np.cos(A), fz(A)]); d = np.full(len(P), 9.); a = np.zeros(len(P))
    for i in range(0, len(P), 2000): D = np.linalg.norm(P[i:i + 2000, None] - C[None], axis=2); j = D.argmin(1); d[i:i + 2000] = D[np.arange(len(j)), j]; a[i:i + 2000] = A[j]
    return d, a
def yaka_agirlik(ts, om, fr, fz, KEM):
    """açı → ağırlık: gömleğin halka çevresindeki ağırlığının iki frekanslı, simetrik hali; kol ve baş payı köprücük ve boyuna geçer"""
    from anatomi import fourier
    A = np.linspace(-math.pi, math.pi, 120, endpoint=False); C = np.column_stack([(fr(A) + .004) * np.sin(A), om[1] + (fr(A) + .004) * np.cos(A), fz(A) - .003]); W = ts.agirlik_al(C); i = KEM.index
    for s in 'lr': W[:, i('clavicle_' + s)] += W[:, i('upperarm_' + s)]; W[:, i('upperarm_' + s)] = 0
    W[:, i('neck_01')] += W[:, i('head')]; W[:, i('head')] = 0; W = W / W.sum(1, keepdims=True); F = {}
    for b in np.nonzero(W.max(0) > .02)[0]: F[b] = fourier(A, W[:, b], 2)
    def f(a):
        R = np.zeros((len(a), W.shape[1]))
        for b, q in F.items():
            ad = KEM[b]; es = i(ad[:-2] + ('_r' if ad.endswith('_l') else '_l')) if ad[-2:] in ('_l', '_r') else b; R[:, b] = (q(a) + (F[es](-np.asarray(a)) if es in F else q(-np.asarray(a)))) / 2
        R = np.maximum(R, 0); return R / R.sum(1, keepdims=True)
    return f
def yaka_kur(ts, gv, KEM, daralt=None):
    """daralt(a) → yeni yarıçap (Güçlü, Uzun): yaka boyna uyar, gömlek ağzı ve biyeler birlikte gelir. Sonra ağırlıklar düzelir. Döner: om, fr, fz, wf"""
    om, fr, fz = alan(gv)
    if daralt is not None:
        for g in (ts, gv):
            m = (g.V[:, 2] > fz(np.zeros(1))[0] - .12) & (np.abs(g.V[:, 0]) < .2) & (g.W[:, KEM.index('hand_l')] + g.W[:, KEM.index('hand_r')] < .01); ix = np.nonzero(m)[0]; d, _ = yakala(g.V[ix], om, fr, fz); a = np.arctan2(g.V[ix, 0], g.V[ix, 1] - om[1]); q = 1 - adim(.006, .085, d); dr = (daralt(a) - fr(a)) * q; V = g.V.copy()
            V[ix, 0] += np.sin(a) * dr; V[ix, 1] += np.cos(a) * dr; V[ix, 2] -= dr * (.30 + .25 * np.cos(a)); g.tasi(V)
        om, fr, fz = alan(gv)
    wf = yaka_agirlik(ts, om, fr, fz, KEM)
    for g in (ts, gv):
        ix = np.nonzero((g.V[:, 2] > fz(np.zeros(1))[0] - .08) & (np.abs(g.V[:, 0]) < .2))[0]; d, a = yakala(g.V[ix], om, fr, fz); q = (1 - adim(.012, .050, d))[:, None]; g.W[ix] = g.W[ix] * (1 - q) + wf(a) * q
    y = yaka_bul(gv); d, a = yakala(gv.V[y], om, fr, fz); gv.W[y] = wf(np.repeat(a.reshape(60, 9)[:, :1], 9, 1).ravel()); return om, fr, fz, wf
def eski_yaka_boyasi(ts, om, fr, fz, atlas):
    """gömleğin yaka rengindeki üçgenlerinden fitil dışında kalanlar (eski yakanın lekesi): en yakın temiz kumaşın rengini alır"""
    c = ts.V[ts.T].mean(1); d, a = yakala(c, om, fr, fz); u = ts.UV.mean(1); hucre = (u[:, 0] > .5) & (u[:, 1] < .5); t = np.nonzero(hucre & (d < .040) & (c[:, 1] > -.045))[0]
    if not len(t): return 0
    te = np.nonzero(~hucre & (d < .05))[0]; from scipy.spatial import cKDTree
    k = te[cKDTree(c[te]).query(c[t])[1]]; m = u[k]; k[:] = k[np.abs(m[:, None] - m[None]).sum(2).sum(1).argmin()]   # hepsi aynı kumaş parçasından: benek olmaz
    ts.UV[t] = u[k][:, None] + (ts.UV[k] - u[k][:, None]) * .02; return len(t)
def kas(a, s):
    """baş-boyun kası (sternokleidomastoid): kulak arkasından göğüs çentiğine inen hafif kabartı, 0–1"""
    y = 0
    for sg in (-1, 1): m = sg * (.42 + 1.75 * s); u = (a - m + math.pi) % (2 * math.pi) - math.pi; y = y + np.exp(-u * u / (2 * .20 ** 2))
    return y * np.sin(np.pi * np.clip(s, 0, 1)) ** .7
def agirlik(s, a, wf, KEM):
    W = wf(a); wc = 1 - adim(.05, .60, s); wh = adim(.35, .92, s); wn = np.clip(1 - wc - wh, 0, 1); W = W * wc[:, None]; W[:, KEM.index('neck_01')] += wn; W[:, KEM.index('head')] += wh; return W / W.sum(1, keepdims=True)
def dip(om, fr, fz, A):
    """boynun yaka içindeki iki halkası: fitilin iç yüzünün altına girer"""
    yon = np.column_stack([np.sin(A), np.cos(A), 0 * A]); return om + yon * (fr(A) + .002)[:, None] + np.outer(fz(A) - .013, [0, 0, 1]), om + yon * (fr(A) - .0015)[:, None] + np.outer(fz(A) - .0035, [0, 0, 1])
def sprint_boyun(bas, om, fr, fz, wf, KEM, ry=(.053, .045), oy=.016, acil=.017, kasb=.0020):
    """bas: kapalı baş ağı. Boyun sütunu başın altına kavisle açılarak değer."""
    A = np.linspace(-math.pi, math.pi, N, endpoint=False); yon = np.column_stack([np.sin(A), np.cos(A), 0 * A]); b = bas.bvh(); o = np.array([0, oy, 0]); col = 1 / np.hypot(np.sin(A) / ry[0], np.cos(A) / ry[1])
    def altz(P):   # başın alt yüzü: aşağıdan yukarı ilk çarpma
        z, v = [], []
        for p in P:
            q, _, i, _ = b.ray_cast([p[0], p[1], .55], [0, 0, 1], .4); z.append(q[2]); k = np.linalg.lstsq(np.vstack([bas.V[bas.T[i]].T, np.ones(3)]), np.r_[np.array(q), 1], rcond=None)[0]; v.append((k @ bas.UV[i])[1])
        return np.array(z), np.array(v)
    from anatomi import fourier
    T = o + yon * (col + acil)[:, None]; zt, vt = altz(T); zh = zt; zt, vt = fourier(A, zt, 5)(A), fourier(A, vt, 4)(A); d1, d0 = dip(om, fr, fz, A); S = np.linspace(0, 1, 13); L = [d1]; s_ = [np.zeros(N)]
    for s in S:
        u = 1 - s; q = min(1, u / .97); ust = max(0, (s - .45) / .55) ** 2.6; alt = max(0, (.62 - s) / .62) ** 2.4; C = o + yon * (col + kasb * kas(A, s))[:, None]; P = C * 1.; P[:, :2] += (T - (o + yon * col[:, None]))[:, :2] * ust; P[:, :2] += (d0 - (o + yon * col[:, None]))[:, :2] * alt; z = d0[:, 2] + (np.maximum(zt, d0[:, 2] + .004) - d0[:, 2]) * (1 - (1 - s) ** 1.25); P[:, 2] = z + (zh - zt) * adim(.7, 1., s); L.append(P); s_.append(np.full(N, s))
    ic = o + yon * (col - .004)[:, None] + np.outer(np.maximum(zt, d0[:, 2] + .004) + .010, [0, 0, 1]); L.append(ic); s_.append(np.ones(N)); g = tup(L, s_, A, wf, KEM)
    # ton: başın altındaki boyalı gölge (atlasın sol alt çeyreği, u .25: v .051 koyu → .072 düz ten) boyunda yukarıdan aşağı söner
    s = np.stack(s_, 1).ravel(); v = .072 + (np.repeat(np.minimum(vt, .072), len(L)) - .072) * adim(.35, 1., s); g.UV = np.stack([np.full(len(v), .25), v], 1)[g.T]
    hn = np.array([b.find_nearest(p.tolist())[1][:] for p in T + (zh - o[2])[:, None] * [0, 0, 1]]); hn = np.column_stack([fourier(A, hn[:, i], 4)(A) for i in range(3)]); kn = g.kose_normali(); q = adim(.72, .98, s)[:, None]; g.N = birim(kn * (1 - q) + np.repeat(birim(hn), len(L), 0) * q)[g.T]; return g   # üst kenarın gölgesi başın altıyla aynı: birleşme çizgisi görünmez
def halka_sirala(eg, h):
    """kesik kenarının köşeleri, kenar boyunca sıralı (açı artan yönde)"""
    ic = set(int(i) for i in h); E = {}; say = {}
    for t in eg.T:
        for j in range(3): a, b = int(t[j]), int(t[(j + 1) % 3]); say[(min(a, b), max(a, b))] = say.get((min(a, b), max(a, b)), 0) + 1
    for (a, b), n in say.items():
        if n == 1 and a in ic and b in ic: E.setdefault(a, []).append(b); E.setdefault(b, []).append(a)
    yol = [next(iter(E))]; gor = set(yol)
    while True:
        y = [q for q in E[yol[-1]] if q not in gor]
        if not y: break
        yol.append(y[0]); gor.add(y[0])
    c = eg.V[yol].mean(0); a = np.unwrap(np.arctan2(eg.V[yol, 0] - c[0], eg.V[yol, 1] - c[1])); return np.array(yol if a[-1] > a[0] else yol[::-1])
def kaynak(g, esik=2e-5):
    """üst üste duran köşeler tek köşe olur (UV ve normal köşe başına durur, etkilenmez); çöken üçgenler atılır"""
    from scipy.spatial import cKDTree
    import scipy.sparse as sp; from scipy.sparse.csgraph import connected_components
    c = cKDTree(g.V).query_pairs(esik, output_type='ndarray'); n = len(g.V); _, e = connected_components(sp.coo_matrix((np.ones(len(c)), (c[:, 0], c[:, 1])), (n, n)), False); ilk = np.full(e.max() + 1, n); np.minimum.at(ilk, e, np.arange(n)); g.T = ilk[e][g.T]
    g.sil((g.T[:, 0] == g.T[:, 1]) | (g.T[:, 1] == g.T[:, 2]) | (g.T[:, 0] == g.T[:, 2]))
def ic_yuz(g, m):
    """m üçgenlerinden dışarıdan hiç görünmeyenler (ön yüzünden çıkan hiçbir ışın dışarı kaçamıyor)"""
    b = g.bvh(); k = np.arange(120) + .5; z = 1 - 2 * k / 120; f = math.pi * (1 + 5 ** .5) * k; Y = np.column_stack([np.cos(f) * np.sqrt(1 - z * z), np.sin(f) * np.sqrt(1 - z * z), z]); r = np.zeros(len(g.T), bool); V = g.V[g.T]; n = birim(np.cross(V[:, 1] - V[:, 0], V[:, 2] - V[:, 0])); c = V.mean(1)
    for i in np.nonzero(m)[0]: r[i] = all(b.ray_cast((q + n[i] * 1e-4).tolist(), y.tolist(), 2.)[0] is not None for q in [c[i]] + [c[i] * .3 + v * .7 for v in V[i]] for y in Y[Y @ n[i] > .05])
    return r
def zarf(eg, dis, c0, egim, ust=.034, gec=(-.15, .45), sig=(.10, .005)):
    """kesiğin üstünde eski ağ kulak altında ve ensede kendi üstüne katlanıyor: bant köşeleri ağın dıştan görünen yüzünün
    yumuşatılmış haline oturur (eksene dik ışınlarla ölçülür), katlar tek yüzeye iner. Çene ve yüz (ust'ten yukarı) değişmez."""
    from scipy.ndimage import gaussian_filter, map_coordinates
    e3 = birim(np.array([0, egim, 1.])); e1 = np.array([1., 0, 0]); e2 = np.cross(e3, e1); M = np.stack([e1, e2, e3]); H = np.arange(-.012, .070, .002); TH = np.linspace(-math.pi, math.pi, 180, endpoint=False); b = dis.bvh(); R = np.full((len(TH), len(H)), np.nan)
    for i, t in enumerate(TH):
        d = math.sin(t) * e1 + math.cos(t) * e2
        for j, h in enumerate(H):
            q = b.ray_cast((c0 + e3 * h + d * .25).tolist(), (-d).tolist(), .25)
            if q[0] is not None: R[i, j] = .25 - q[3]
    for j in range(len(H)): x = np.isnan(R[:, j]); R[x, j] = np.nanmedian(R[:, j])
    st, sh = sig[0] / (TH[1] - TH[0]), sig[1] / .002; Rs = gaussian_filter(R, (st, sh), mode=('wrap', 'nearest'))
    def al(F, t, h): return map_coordinates(F, [((t + math.pi) / (TH[1] - TH[0])) % len(TH), (h - H[0]) / .002], order=1, mode='grid-wrap')
    Q = (eg.V - c0) @ M.T; t, r, h = np.arctan2(Q[:, 0], Q[:, 1]), np.hypot(Q[:, 0], Q[:, 1]), Q[:, 2]; us = ust; hh = np.clip(h, H[0], H[-1]); q = (1 - np.clip((h - us * .55) / (us * .45), 0, 1)) * (h < us) * (r > .3 * al(Rs, t, hh)); q = q * q * (3 - 2 * q) * (1 - adim(gec[0], gec[1], np.cos(t)))   # önde çene altı eksene dik değil: orada yalnız yumuşatma
    rn = r + (al(Rs, t, hh) - r) * q; Q2 = np.column_stack([rn * np.sin(t), rn * np.cos(t), h]); eg.V = c0 + Q2 @ M
    dt = (np.roll(Rs, -1, 0) - np.roll(Rs, 1, 0)) / (2 * (TH[1] - TH[0])); dh = np.gradient(Rs, .002, axis=1); a, b_, R_ = al(dt, t, hh), al(dh, t, hh), al(Rs, t, hh)
    n = np.column_stack([np.sin(t) - a / R_ * np.cos(t), np.cos(t) + a / R_ * np.sin(t), -b_]); return birim(n) @ M, q
def tip_boyun(eg, dis, egim, h, om, fr, fz, wf, KEM, kat=12, bant=.014, on_kat=1.3, gec=(-.15, .45), kasb=.0012):
    """Güçlü ve Uzun: başın kesik kenarından yakaya inen boyun. Kenara KAYNAKLI (ortak köşe); birleşme çevresi yumuşatılır, çizgi kalmaz."""
    from anatomi import fourier
    from scipy.spatial import cKDTree
    h = np.asarray(h); c0 = (eg.V[h].max(0) + eg.V[h].min(0)) / 2; e3 = birim(np.array([0, egim, 1.])); ZN, zq = zarf(eg, dis, c0, egim, gec=gec); h = halka_sirala(eg, h); n = len(h); P0 = eg.V[h]; a = np.arctan2(P0[:, 0], P0[:, 1] - om[1]); r0 = np.hypot(P0[:, 0], P0[:, 1] - om[1]); rd, zd = fourier(a, r0, 5)(a), fourier(a, P0[:, 2], 5)(a); ab = np.unwrap(a); ab = fourier_ac(ab)
    d1, d0 = dip(om, fr, fz, ab); yon = np.column_stack([np.sin(ab), np.cos(ab), 0 * ab]); V = [eg.V]; ix = [h]; s_ = [np.ones(n)]; ns = len(eg.V)
    rb = np.hypot(d0[:, 0], d0[:, 1] - om[1])
    for s in np.linspace(1, 0, kat + 1)[1:]:
        k = adim(.55, 1., s); on = np.clip(np.cos(ab), 0, 1) ** 2; alt = np.clip((.70 - s) / .70, 0, 1) ** 1.9 * (1 - on) + (1 - s) ** 1.15 * on; r = rd + (rb - rd) * alt + kasb * kas(ab, s) + (r0 - rd) * k; an = ab + (np.unwrap(a) - ab) * k; z = zd + (d0[:, 2] - zd) * (1 - s) + (P0[:, 2] - zd) * k
        V.append(np.column_stack([r * np.sin(an), om[1] + r * np.cos(an), z])); ix.append(np.arange(ns, ns + n)); ns += n; s_.append(np.full(n, s))
    V.append(d1); ix.append(np.arange(ns, ns + n)); s_.append(np.zeros(n)); I = np.stack(ix, 1); T = []
    for i in range(n):
        for j in range(I.shape[1] - 1): p, q, r, t = I[i, j], I[i, j + 1], I[(i + 1) % n, j + 1], I[(i + 1) % n, j]; T += [(p, q, r), (p, r, t)]
    T = np.array(T); Vt = np.concatenate(V); fn = np.cross(Vt[T[:, 1]] - Vt[T[:, 0]], Vt[T[:, 2]] - Vt[T[:, 0]]); m = Vt[T].mean(1); m[:, :2] -= om[:2]; m[:, 2] = 0
    if (fn * m).sum() < 0: T = T[:, ::-1]
    es = len(eg.T); s = np.concatenate(s_[1:]); Wy = agirlik(s, np.tile(ab, kat + 1), wf, KEM); w0 = eg.W[h]; ust = adim(.45, 1., s)[:, None]; Wy = Wy * (1 - ust) + np.tile(w0, (kat + 1, 1)) * ust
    eg.V = Vt; eg.W = np.concatenate([eg.W, Wy]); eg.T = np.concatenate([eg.T, T]); eg.UV = np.concatenate([eg.UV, np.tile(np.array(TEN_UV), (len(T), 3, 1))]); eg.MI = np.concatenate([eg.MI, np.zeros(len(T), eg.MI.dtype)]); eg.N = np.concatenate([eg.N, np.zeros((len(T), 3, 3))])
    # birleşme bandı: başın kenara yakın köşeleri ve yeni halkalar yumuşar (Taubin: hacim kaybolmaz); yüze dokunulmaz
    dd = cKDTree(P0).query(eg.V)[0]; nb = len(eg.V) - (kat + 1) * n; yeni = np.arange(len(eg.V)) >= nb; bk = bant * (1 + on_kat * adim(-.1, .6, np.cos(np.arctan2(eg.V[:, 0], eg.V[:, 1] - om[1])))); q = 1 - np.clip((dd - bk * .3) / (bk * .7), 0, 1); q[-2 * n:] = 0; L = eg.komsu(); q = q[:, None]
    for _ in range(TUR):
        for l in (.6, -.61): eg.V = eg.V + (L @ eg.V - eg.V) * l * q
    qw = (1 - np.clip((dd - .02) / .03, 0, 1))[:, None]; qw[-2 * n:] = 0
    for _ in range(40): eg.W = eg.W + (L @ eg.W - eg.W) * .5 * qw
    eg.W /= eg.W.sum(1, keepdims=True); kn = eg.kose_normali(); y = np.clip((dd[:nb] - .002) / .010, 0, 1)[:, None] * zq[:, None]; kn[:nb] = birim(kn[:nb] * (1 - y) + ZN * y); u = np.ones(len(eg.V)); u[:nb] = np.maximum(zq, 1 - np.clip((dd[:nb] - bk[:nb] * .7) / (bk[:nb] * .4), 0, 1)); u = u[eg.T][:, :, None]; eg.N = birim(eg.N * (1 - u) + kn[eg.T] * u); return len(T)
def fourier_ac(ab):
    """köşe açılarının eşit aralığa yarı yarıya çekilmiş hali: sütunlar aşağı inerken düzgün dağılır"""
    n = len(ab); k = np.arange(n); e = 2 * math.pi * k / n * np.sign(ab[-1] - ab[0]); return ab + (e + (ab - e).mean() - ab) * .85
def tup(L, s_, A, wf, KEM):
    P = np.stack(L, 1); g = izgara(P, True, TEN_UV); c0 = P.mean((0, 1)); g = disa(g, lambda q: np.column_stack([0 * q[:, 0] + c0[0], 0 * q[:, 0] + c0[1], q[:, 2]])); s = np.stack(s_, 1).ravel(); g.W = agirlik(s, np.repeat(A, len(L)), wf, KEM); return g
