# Uçlar ve bitişler (2026-12-22, yasin: "Ayakkabılar el ayak bilekleri şort tişört ve bitişleri anatomiye uygun olmalı").
#   python3 -I anatomi.py <oyuncak.fbx> <oyuncak_govde.png> <cikti.fbx> <rapor.json> [el kaynağı.fbx]
#   el kaynağı (yalnız kadın hali): dosyadaki el kemiklere 3 cm kaçık ve enine gerilmiş; aynı iskeletin Sprint eli konur
# Sprint (kalite.py çıktısı) üstünde yalnız uçları düzeltir; iskelet, klipler, raket, saç ve yüz olduğu gibi kalır:
#   bilek     ön kolun kapalı ucu elin üstünden çıkıntı yapıyordu: ön kol el yüzeyine incelir, ağırlığı ve gölgesi elle birleşir
#   yaka      testere kenar → boyun çevresinde düzgün eğri + fitilli yaka; sırttaki iki biye yarığı kapanır, üstüne düz biye oturur
#   kol       omuz-kolluk sınırı bir halkada biter; kol ağzı çizgisi bileklik rolünden çıkar (bileklik yokken görünmüyordu)
#   etek      yırtık düzelir, 1,2 cm iner, şortun üstüne biner; etek bandı
#   şort      arka ve ön ortadaki derin yarık kumaş gibi dolar
#   taban     topuk ve burundaki yarık kapanır: iki katlı taban ayak izinden yeniden örülür
import sys, os, json, math, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
import kol_yonu, ekipman_ayk, boyun

def ray(bvh, o, d, uz=.2):
    """içeriden dışarı en dıştaki kesişme uzaklığı"""
    son = None; t0 = 0.; o = np.asarray(o, float)
    for _ in range(12):
        p, _, _, _ = bvh.ray_cast((o + d * t0).tolist(), d.tolist(), uz - t0)
        if p is None: break
        son = float((np.array(p) - o) @ d); t0 = son + 1e-5
    return son

def ray_yakin(bvh, o, d, r, pay):
    """r yarıçapına pay kadar yakın en dış kesişme"""
    son = None; t0 = max(0., r - pay)
    for _ in range(8):
        p, _, _, _ = bvh.ray_cast((o + d * t0).tolist(), d.tolist(), r + pay - t0)
        if p is None: break
        son = float((np.array(p) - o) @ d); t0 = son + 1e-5
    return son

def bilek(kol, el, blk, K, s, KEM):
    E0, E1 = K['lowerarm_' + s], K['hand_' + s]; d = E1 - E0; L = np.linalg.norm(d); d /= L; sg = np.sign(E1[0]); u = birim(np.cross(d, [0, 0, 1.])); w = np.cross(d, u)
    def kut(P): q = P - E0; t = q @ d; q = q - np.outer(t, d); return t / L, np.hypot(q @ u, q @ w), np.arctan2(q @ w, q @ u)
    ep = [p for p in el.parcalar() if np.sign(el.V[p, 0].mean()) == sg and el.V[p, 2].max() < .5][0]; hb = el.kopya(); m = np.zeros(len(el.V), bool); m[ep] = True; hb.sil(~m[hb.T].any(1)); bv = hb.bvh()
    A = np.linspace(-math.pi, math.pi, 25); S = np.linspace(.90, 1.16, 14); R = np.full((len(S), 25), np.nan)
    for i, q in enumerate(S):
        for j, a in enumerate(A): r = ray(bv, E0 + d * q * L, u * math.cos(a) + w * math.sin(a)); R[i, j] = np.nan if r is None else r
    def elr(t, a):   # el yüzeyinin yarıçapı (iki doğrusal)
        i = np.clip(np.interp(t, S, range(len(S))), 0, len(S) - 1.001); j = np.clip(np.interp(a, A, range(25)), 0, 23.999); i0, j0 = i.astype(int), j.astype(int); fi, fj = i - i0, j - j0
        return (R[i0, j0] * (1 - fi) + R[i0 + 1, j0] * fi) * (1 - fj) + (R[i0, j0 + 1] * (1 - fi) + R[i0 + 1, j0 + 1] * fi) * fj
    ilk = next(i for i in range(len(S)) if not np.isnan(R[i]).any()); R[:ilk] = R[ilk]; sg0 = S[ilk]
    for i in range(1, len(S)): R[i] = np.where(np.isnan(R[i]), R[i - 1], R[i])
    kes = sg0 + .05   # ön kol yüzeyi burada elin altına girer
    def carpan(t, r, a, pay=.0012):
        hed = np.minimum(elr(np.maximum(t, kes), a) - pay, r); k0 = np.minimum(elr(np.full_like(t, kes), a) - pay, .0195) / .0195; g = adim(.66, kes, t); return np.where(t >= kes, hed / np.maximum(r, 1e-6), 1 + (np.minimum(k0, 1) - 1) * g)
    kp = [p for p in kol.parcalar() if np.sign(kol.V[p, 0].mean()) == sg and len(p) > 300][0]; V = kol.V.copy(); t, r, a = kut(V[kp]); c = carpan(t, r, a); uc = t > sg0; c[uc] = np.minimum(c[uc], 1)
    ek = E0 + np.outer(t * L, d); V[kp] = ek + (V[kp] - ek) * c[:, None]
    # kapalı ucun son halkası elin içine çekilir
    son = t > 1.02; V[kp[son]] = V[kp[son]] - (V[kp[son]] - ek[son]) * .35 * adim(1.02, 1.12, t[son])[:, None]; kol.tasi(V)
    g = adim(.90, sg0 + .02, t)[:, None]; kol.W[kp] = kol.W[kp] * (1 - g) + el.agirlik_al(V[kp], None) * g if False else kol.W[kp] * (1 - g) + hb.agirlik_al(V[kp], bv) * g
    # elin ön kol içindeki başlangıcı biraz çekilir ki kesişme tek çizgi olsun
    te, re, ae = kut(el.V[ep]); g = 1 - .06 * (1 - adim(sg0 - .02, kes - .02, te)); Ve = el.V.copy(); ek2 = E0 + np.outer(te * L, d); z = te < kes; Ve[ep[z]] = ek2[z] + (el.V[ep[z]] - ek2[z]) * g[z][:, None]; el.tasi(Ve)
    # gölge: kesişme çevresinde iki ağın normali ortak alandan
    nk, ne = kol.kose_normali(), el.kose_normali(); P = np.r_[kol.V[kp], el.V[ep]]; Nn = np.r_[nk[kp], ne[ep]]; tt = np.r_[t, te]; rad = P - (E0 + np.outer(((P - E0) @ d), d)); dis = np.r_[t < kes, te > kes + .02] & (tt > .7) & (tt < kes + .34) & ((birim(rad) * Nn).sum(1) > .55); Pd, Nd = P[dis], Nn[dis]   # uç kapakların eksene bakan normali alana girmez
    for g, ix, tq in ((kol, kp, t), (el, ep, te)):
        yer = {v: i for i, v in enumerate(ix)}
        for f in range(len(g.T)):
            for k in range(3):
                i = yer.get(g.T[f, k])
                if i is None: continue
                q = 1 - abs(tq[i] - kes) / .24
                if q <= 0: continue
                dd = ((Pd - g.V[g.T[f, k]]) ** 2).sum(1); w_ = np.exp(-dd / (2 * .008 ** 2)); n = birim(w_ @ Nd); q = float(adim(0, .55, q)); g.N[f, k] = birim(g.N[f, k] * (1 - q) + n * q)
    # bileklik aynı incelmeyi izler, elin üstüne binmesin diye dirseğe doğru .05 kayar
    for b in blk:
        bp = [p for p in b.parcalar() if np.sign(b.V[p, 0].mean()) == sg and abs(b.V[p, 0].mean()) > .27]
        for p in bp:
            t2, r2, a2 = kut(b.V[p]); r1 = np.full_like(t2, .0205); c = carpan(np.minimum(t2, kes), r1, a2); ek3 = E0 + np.outer(t2 * L, d); V2 = b.V.copy(); V2[p] = ek3 + (b.V[p] - ek3) / np.maximum(r2, 1e-6)[:, None] * np.maximum(r2 - .0205 * (1 - c), .4 * r2)[:, None] - d * L * .05; b.tasi(V2); b.W[p] = kol.agirlik_al(V2[p])
    return dict(kesisme=round(float(kes), 3))

def yarik_kapat(g, ust=60):
    """Koltuk altındaki küçük delikler: sınır halkası ortadan yelpaze ile kapanır."""
    n = 0
    for s in g.sinirlar():
        if len(s) > ust or abs(g.V[s, 0].mean()) > .17: continue
        E, c = g.kenar(); ks = set(s.tolist()); B = [e for e in E[c == 1] if e[0] in ks]; m = g.V[s].mean(0); W = g.W[s].mean(0); f = {}
        for t, tr in enumerate(g.T):
            for i in range(3): f[(tr[i], tr[(i + 1) % 3])] = t
        T = []; UV = []; yeni = len(g.V)
        for a, b in B:
            if (a, b) not in f: a, b = b, a
            t = f[(a, b)]; tr = list(g.T[t]); ua, ub = g.UV[t][tr.index(a)], g.UV[t][tr.index(b)]; T.append((b, a, yeni)); UV.append((ub, ua, (ua + ub) / 2))
        g.V = np.r_[g.V, [m]]; g.W = np.r_[g.W, [W]]; n0 = g.kose_normali(); T = np.array(T); g.T = np.r_[g.T, T]; g.UV = np.r_[g.UV, np.array(UV)]; g.MI = np.r_[g.MI, np.zeros(len(T), int)]; nn = g.kose_normali(); g.N = np.r_[g.N, nn[T]]; n += 1
    return n

def kirik_ac(g, V, esik=.35, halka=4):
    """Kendi üstüne katlanmış yüzler (etek önündeki yırtık): çevresi düz yüzeye açılır."""
    L = g.komsu(); n = g.kose_normali(V); nn = n.copy()
    for _ in range(12): nn = birim(L @ nn + nn * .3)
    f = birim(np.cross(V[g.T[:, 1]] - V[g.T[:, 0]], V[g.T[:, 2]] - V[g.T[:, 0]])); kot = (f * birim(nn[g.T].sum(1))).sum(1) < esik; k = np.zeros(len(V)); z = V[g.T][:, :, 2].mean(1); kot &= (z < V[:, 2].min() + .11); k[g.T[kot].ravel()] = 1
    for s in g.sinirlar(): k[s] = 0
    for _ in range(halka): k = np.maximum(k, (L @ k) * 1.0)
    k = np.clip(k * 2.2, 0, 1)
    for s in g.sinirlar(): k[s] = 0
    return g.yumusat(V, k, 40, mu=None)

def fitil(C, Nn, en, kal, uv, kesit=8, kapali=True, W=None, uc=False):
    """C eğrisi boyunca yassı fitil: en yüzey boyunca, kal yüzey normalinde (yarı ölçüler)."""
    C = np.asarray(C, float); Nn = birim(np.asarray(Nn, float)); n = len(C); T = birim(np.roll(C, -1, 0) - np.roll(C, 1, 0)) if kapali else birim(np.gradient(C, axis=0)); Nn = birim(Nn - (Nn * T).sum(1)[:, None] * T); B = np.cross(T, Nn)
    k = np.ones(n)
    if uc: k = np.clip(np.sqrt(np.clip(1 - np.linspace(-1, 1, n) ** 8, 0, 1)), .05, 1)
    b = np.linspace(0, 2 * math.pi, kesit + 1); P = np.stack([C + B * (en * k * math.cos(x))[:, None] + Nn * (kal * k * math.sin(x))[:, None] for x in b], 1)
    g = izgara(P, kapali, uv); g.W = np.repeat(W, kesit + 1, 0) if W is not None else g.W; ort = np.repeat(C, kesit + 1, 0)
    if ((g.V - ort) * g.kose_normali()).sum() < 0: g = cevir(g)
    g.N = birim(np.stack([-(np.sin(b)[None, :, None] * 0) + B[:, None] * np.cos(b)[None, :, None] / en + Nn[:, None] * np.sin(b)[None, :, None] / kal], 0)[0]).reshape(-1, 3)[g.T]
    return g

def renk_uv(g, atlas, kos):
    """atlas renginde koşulu sağlayan ilk üçgenin ortalama UV'si (düz hücre)"""
    H, Wd = atlas.shape[:2]; c = g.UV.mean(1); px = atlas[np.clip(((1 - c[:, 1]) * H).astype(int), 0, H - 1), np.clip((c[:, 0] * Wd).astype(int), 0, Wd - 1)].astype(int); z = np.nonzero([kos(p) for p in px])[0]
    if not len(z): return None
    h = np.round(c[z] * 24); u, k = np.unique(h, axis=0, return_counts=True); q = z[(h == u[k.argmax()]).all(1)]; return c[q].mean(0)

def cekirdek(P, W, Q, sig):
    """W alanının Q noktalarında Gauss ortalaması: ağın sıklığından bağımsız yumuşatma"""
    from scipy.spatial import cKDTree
    d, i = cKDTree(P).query(Q, k=min(64, len(P))); w = np.exp(-d ** 2 / (2 * sig ** 2)); w /= w.sum(1, keepdims=True); return (W[i] * w[..., None]).sum(1)
KEM_ = None
def etek_agirlik(g, eski, srt, sb, Y, zs, z0):
    """Etek şortla birlikte hareket eder, üstüne doğru gövdeye yumuşak döner. Ağın kendi ağırlığı bel önünde sıçrıyordu: çömelince kumaş katlanıp yırtık gibi görünüyordu."""
    A = np.linspace(-math.pi, math.pi, 90, endpoint=False); Zi = np.linspace(eski[:, 2].min(), z0 + .20, 30); bv = BVHTree.FromPolygons(eski.tolist(), g.T.tolist()); oy = float(np.median(eski[eski[:, 2] < z0 + .03, 1])); P = []
    for z in Zi:   # düzenli örnek: sık üçgenli bölge ağır basmasın
        for x in A:
            d = np.array([math.sin(x), math.cos(x), 0.]); r = ray(bv, [0, oy, z], d, .2)
            if r is not None: P.append([r * d[0], oy + r * d[1], z])
    P = np.array(P); Wd = g.agirlik_al(P, bv); W1 = cekirdek(P, Wd, eski, .024); Ws = cekirdek(srt.V, srt.W, Y, .020); h = Y[:, 2] - zs; uy = [KEM_.index(n) for n in ('thigh_l', 'thigh_r')]; pl = KEM_.index('pelvis'); a = Ws[:, uy].sum(1) * .30; Ws[:, uy] *= .70; Ws[:, pl] += a   # uyluğun payı azalır: çömelince etek karna yığılmasın
    q = (1 - adim(.006, .125, h))[:, None]; k = (1 - adim(.13, .18, h))[:, None]; W = W1 * (1 - q) + Ws * q; W /= W.sum(1, keepdims=True); return g.W * (1 - k) + W * k

def gomlek(g, gv, srt, K, KOYU, KOYU_B):
    """yaka, biye, etek. gv: boyun ve yaka taşıyan gövde ağı"""
    R = {}; R['koltuk_alti_delik'] = yarik_kapat(g); S = g.sinirlar(); boyun = max((s for s in S if g.V[s, 2].mean() > .6 * K['neck_01'][2] / .683), key=len); etek = min(S, key=lambda s: g.V[s, 2].mean())
    # -- sırttaki iki biye yarığı: kıyılar orta çizgiye çekilir
    P = g.V[boyun]; V = g.V.copy(); biye = []
    for sg in (-1, 1):
        z = boyun[(P[:, 1] < -.040) & (P[:, 0] * sg > .035) & (P[:, 2] < .655)]; Q = g.V[z]; c = Q.mean(0); _, _, vt = np.linalg.svd(Q - c); ek = vt[0] * np.sign(vt[0][2]); t = (Q - c) @ ek; e2 = np.polyfit(t, Q, 2); tu = t.max()
        def f(x, e2=e2, tu=tu):   # yaka içine doğru teğetle uzar
            x = np.atleast_1d(np.asarray(x, float)); q = np.minimum(x, tu); y = np.stack([np.polyval(e2[:, i], q) for i in range(3)], -1); tg = np.stack([np.polyval(np.polyder(e2[:, i]), tu) for i in range(3)]); return y + np.maximum(x - tu, 0)[:, None] * tg
        ts_ = np.linspace(t.min(), tu + .05, 200); egr = f(ts_); dm = np.linalg.norm(P[:, None] - egr[None], axis=2); yk = dm.min(1); on = (P[:, 0] * sg > .02) & (P[:, 1] < -.030) & (yk < .016); z = boyun[on]; V[z] = egr[dm[on].argmin(1)] + (P[on] - egr[dm[on].argmin(1)]) * .10; biye.append((f, t.min(), tu, z))
    g.tasi(V)
    # -- yaka eğrisi
    P = g.V[boyun]; o = np.array([0, .02, 0]); zz = set(np.concatenate([b[3] for b in biye]).tolist()); don = ~np.array([i in zz for i in boyun]) & ~((P[:, 1] < -.036) & (np.abs(P[:, 0]) > .035)); Q = P[don]; a = np.arctan2(Q[:, 0], Q[:, 1] - o[1]); fr, fz = fourier(a, np.hypot(Q[:, 0], Q[:, 1] - o[1]), 4), fourier(a, Q[:, 2], 4)
    sim = lambda f: (lambda x: (f(x) + f(-np.asarray(x))) / 2); fr, fz = sim(fr), sim(fz); egri = lambda x: np.column_stack([fr(x) * np.sin(x), o[1] + fr(x) * np.cos(x), fz(x)])
    V = g.V.copy(); ac = np.arctan2(V[:, 0], V[:, 1] - o[1]); hd = egri(ac); dz = np.zeros(len(V)); dk = np.linalg.norm(V[boyun][don] - hd[boyun][don], axis=1); D = np.zeros_like(V); D[boyun[don]] = hd[boyun[don]] - V[boyun[don]]
    from scipy.spatial import cKDTree
    u, ix = cKDTree(V[boyun[don]]).query(V); D = D[boyun[don]][ix] * (1 - adim(0, .022, u))[:, None]; D[boyun[~don]] *= .5; g.tasi(V + D)
    # -- etek: yumuşat, indir, şortun dışında tut
    V = g.V; z0 = V[etek, 2].mean(); alt = 1 - adim(z0 + .02, z0 + .085, V[:, 2]); V = kirik_ac(g, V); g.tasi(V); eski = V.copy(); nn = birim(g.yumusat(g.kose_normali(), np.ones(len(V)), 6, mu=None)); Y = g.yumusat(V, alt * .9, 14); Y = V + nn * ((Y - V) * nn).sum(1)[:, None]; g.W = g.yumusat(g.W, alt, 25, mu=None)
    P = Y[etek]; oe = np.array([0, P[:, 1].mean(), 0]); a = np.arctan2(P[:, 0], P[:, 1] - oe[1]); r = np.hypot(P[:, 0], P[:, 1] - oe[1]); er, ez = sim(fourier(a, r, 5)), sim(fourier(a, P[:, 2], 2))
    sb = srt.bvh(); A = np.linspace(-math.pi, math.pi, 72, endpoint=False); INIS = .013; zs = lambda x: ez(x) - INIS
    ic = np.array([max([ray(sb, [0, oe[1], q], np.array([math.sin(x), math.cos(x), 0])) or 0 for q in (zs(x)[()] if np.ndim(zs(x)) == 0 else zs(np.array([x]))[0], zs(np.array([x]))[0] + .012)]) for x in A]); sr = sim(fourier(A, np.maximum(ic + .0045, er(A)), 8))
    ac = np.arctan2(Y[:, 0], Y[:, 1] - oe[1]); rr = np.hypot(Y[:, 0], Y[:, 1] - oe[1]); k = 1 - adim(0, .045, Y[:, 2] - ez(ac)); rn = rr + (sr(ac) - er(ac)) * k; sn = np.zeros(len(Y), bool); sn[etek] = True; rn[sn] = sr(ac[sn]); zn = Y[:, 2] - INIS * k; zn[sn] = zs(ac[sn])
    Y = np.column_stack([rn * np.sin(ac), oe[1] + rn * np.cos(ac), zn]); g.tasi(Y); q = (1 - adim(.010, .050, Y[:, 2] - zs(ac)))[:, None]; g.W = etek_agirlik(g, eski, srt, sb, Y, zs(ac), z0); kn = g.kose_normali(); q = adim(.2, .8, alt)[g.T][..., None]; g.N = birim(g.N * (1 - q) + kn[g.T] * q); R['etek_inis_cm'] = round(INIS * 175, 2)
    # -- fitiller
    gb = g.bvh(); yuz_n = lambda C: np.array([gb.find_nearest(c.tolist())[1][:] for c in C]); B = []
    A = np.linspace(-math.pi, math.pi, 72, endpoint=False); C = np.column_stack([sr(A) * np.sin(A), oe[1] + sr(A) * np.cos(A), zs(A)]); n = birim(np.column_stack([np.sin(A), np.cos(A), 0 * A])); g.ekle(fitil(C + n * .0008, n, .0052, .0030, KOYU_B, 6, W=g.agirlik_al(C, gb)))
    A = np.linspace(-math.pi, math.pi, 60, endpoint=False); C = egri(A); n = yuz_n(C); n = np.column_stack([fourier(A, n[:, i], 3)(A) for i in range(3)]); wy = g.agirlik_al(C, gb); T = birim(np.roll(C, -1, 0) - np.roll(C, 1, 0)); dis = np.cross(T, birim(n)); dis *= np.sign((dis * (C - o - [0, 0, C[:, 2].mean()])).sum()); yaka = fitil(C - dis * .0025 + birim(n) * .0010, n, .0092, .0042, KOYU, 8, W=wy); B.append(yaka)
    for f, t0, t1, _ in biye:
        t = np.linspace(t0 - .003, t1 + .05, 40); C = f(t); a = np.arctan2(C[:, 0], C[:, 1] - o[1]); C = C[np.hypot(C[:, 0], C[:, 1] - o[1]) > fr(a) + .001]; s_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(C, axis=0), axis=1))]; q = np.linspace(0, s_[-1], 16); C = np.column_stack([np.interp(q, s_, C[:, i]) for i in range(3)])
        C = np.array([gb.find_nearest(c.tolist())[0][:] for c in C]); n = yuz_n(C); n = birim(np.column_stack([np.polyval(np.polyfit(q, n[:, i], 3), q) for i in range(3)])); B.append(fitil(C + n * .0006, n, .0044, .0024, KOYU, 6, False, g.agirlik_al(C, gb), uc=True))
    # -- gövde ağındaki eski yaka: eğrinin dışında kalan yüzler (biye, testere kenar) silinir
    c = gv.V[gv.T].mean(1); bl = (gv.V[gv.T][:, :, 2].min(1) > .5) & (np.abs(c[:, 0]) < .2); a = np.arctan2(c[:, 0], c[:, 1] - o[1]); r = np.hypot(c[:, 0], c[:, 1] - o[1]); arka = (c[:, 1] < -.030) & (c[:, 2] < .670); sil = bl & (r > fr(a) + .002) & ~arka; ix = np.unique(gv.T[bl & arka]); V = gv.V.copy(); V[ix] -= gv.kose_normali()[ix] * .0022; gv.tasi(V)   # eski biye içeri çekilip yarığın arkasında koyu dolgu kalır
    R['eski_yaka_ucgen'] = int(sil.sum()); gv.sil(sil)
    for b in B: gv.ekle(b)
    R['yaka'] = [round(float(x), 3) for x in (fz(np.array([0.]))[0], fz(np.array([math.pi]))[0])]; return R

def fourier_yer(h, c0, d, U, p):
    """dikiş halkasının p açısındaki eksen konumu"""
    q = h - c0; t = q @ d; r = birim(q - np.outer(t, d)); v = p - c0; v = birim(v - d * (v @ d)); w = np.clip(r @ v, -1, 1); return float(t[w.argmax()])

def kolluk(k, g, K, uv=None):
    """Omuz-kolluk sınırı: üst halka gömleğin altına, ikinci halka tam üstüne; kesişme düzgün bir halka olur."""
    b = g.bvh(); V = k.V.copy(); L = k.komsu(); E = []
    for s in k.sinirlar():
        P = k.V[s]; sg = 'r' if P[0, 0] > 0 else 'l'; U = K['upperarm_' + sg]; d = birim(K['lowerarm_' + sg] - U); t = (P - U) @ d
        if t.mean() > np.linalg.norm(K['lowerarm_' + sg] - U) * .3: continue
        e1 = birim(np.cross(d, [0, 1., 0])); e2 = np.cross(d, e1); ic = set(s.tolist()); h1 = set(np.nonzero(np.asarray(L[s].sum(0)).ravel())[0].tolist()) - ic; orta = []
        for ix, pay in ((ic, -.0040), (h1, .0026)):
            ix = np.array(sorted(ix)); q = k.V[ix]; c = q.mean(0); a = np.arctan2((q - c) @ e2, (q - c) @ e1); r = np.linalg.norm((q - c) - np.outer((q - c) @ d, d), axis=1); tt = (q - c) @ d; yon = np.outer(np.cos(a), e1) + np.outer(np.sin(a), e2); h = np.empty(len(ix))
            for i in range(len(ix)):   # gömlek yüzeyi: eski yarıçapa en yakın kesişme
                o = c + d * tt[i]; en = r[i]; best = 9.; t0 = max(0., r[i] - .016)
                for _ in range(6):
                    p, _, _, uz = b.ray_cast((o + yon[i] * t0).tolist(), yon[i].tolist(), r[i] + .016 - t0)
                    if p is None: break
                    x = float((np.array(p) - o) @ yon[i]); t0 = x + 1e-5
                    if abs(x - r[i]) < best: best = abs(x - r[i]); en = x
                h[i] = en
            fh = fourier(a, h, 4); ft = fourier(a, tt, 2); V[ix] = c + np.outer(ft(a), d) + yon * (fh(a) + pay)[:, None]; orta.append((c, fh, ft))
        A = np.linspace(-math.pi, math.pi, 44, endpoint=False); yon = np.outer(np.cos(A), e1) + np.outer(np.sin(A), e2); C = sum(c + np.outer(ft(A), d) + yon * fh(A)[:, None] for c, fh, ft in orta) / 2; E.append((C, yon, d))
    k.tasi(V); kb = k.bvh(); G = g.V.copy()   # gömleğin kolluk altında kalan ucu kolluğun içine çekilir (dışarı taşan yeri tırtık yapıyordu)
    for sg in 'lr':
        U = K['upperarm_' + sg]; Lk = K['lowerarm_' + sg]; d = birim(Lk - U); h = [e[0] for e in E if np.sign(e[0][:, 0].mean()) == np.sign(U[0])][0]; c0 = h.mean(0); q = G - c0; t = q @ d; rv = q - np.outer(t, d); r = np.linalg.norm(rv, axis=1)
        for i in np.nonzero((t > -.012) & (t < .09) & (r < .085) & (np.sign(G[:, 0]) == np.sign(U[0])) & (np.abs(G[:, 0]) > .6 * abs(U[0])))[0]:
            u = rv[i] / max(r[i], 1e-6); x = ray(kb, c0 + d * t[i], u, .1); u0 = fourier_yer(h, c0, d, U, G[i])
            if x is None or t[i] < u0 + .002: continue
            m = x - .0045; G[i] += u * min(0., m - r[i]) * float(adim(0, .008, t[i] - u0))
    g.tasi(G); b = g.bvh()
    if uv is not None:   # omuz dikişi: kesişmenin üstüne oturan ince fitil
        kb = k.bvh()
        for C, yon, d in E:   # iki yüzeyden dışta olana oturur
            c = C.mean(0); r = np.linalg.norm(C - c, axis=1); y = np.array([max([x for x in (ray_yakin(q, c + d * ((C[i] - c) @ d), yon[i], r[i], .012) for q in (b, kb)) if x is not None] or [r[i]]) for i in range(len(C))]); A = np.linspace(-math.pi, math.pi, len(C), endpoint=False); C = c + np.outer((C - c) @ d, d) + yon * (np.maximum(fourier(A, y, 6)(A), y - .001) + .0006)[:, None]; n = birim(yon + d * .15)
            k.ekle(fitil(C + n * .0004, n, .0040, .0022, uv, 6, W=g.agirlik_al(C, b)))

def kol_ucu(ts, ko, K, KEM):
    """Gömlek kolunun kolluk içinde hiç görünmeyen ucu silinir, kalan kısmı kolluktan dışarı taşıyorsa azıcık içeri alınır."""
    kz = ko.kopya(); mk = np.zeros(len(ko.V), bool); mk[np.concatenate([p for p in ko.parcalar() if len(p) in (100, 120)])] = True; kz.sil(~mk[kz.T].all(1)); kb = kz.bvh(); hal = kz.sinirlar(); sn = kz.V[np.concatenate(hal)]; iu = [KEM.index('upperarm_l'), KEM.index('upperarm_r')]
    sg = np.where(ts.V[:, 0] > 0, 'r', 'l'); U = np.array([K['upperarm_' + q] for q in sg]); dk = np.array([K['lowerarm_' + q] for q in sg]) - U; tk = ((ts.V - U) * birim(dk)).sum(1) / np.linalg.norm(dk, axis=1); u0, u1 = K['upperarm_l'], K['lowerarm_l']; L = np.linalg.norm(u1 - u0)
    ic = min((kz.V[h].mean(0) - u0) @ (u1 - u0) / L ** 2 for h in hal if kz.V[h, 0].mean() < 0); n0 = len(ts.T); ts.sil((tk[ts.T].min(1) > ic + .22) & (ts.W[:, iu].sum(1)[ts.T].min(1) > .5)); n = 0
    for _ in range(3):
        it = np.zeros_like(ts.V)
        for f in np.nonzero(ts.W[:, iu].sum(1)[ts.T].max(1) > .25)[0]:
            for q0 in (ts.V[ts.T[f]].mean(0), *ts.V[ts.T[f]]):
                q, nn, _, u = kb.find_nearest(q0.tolist()); q, nn = np.array(q), np.array(nn); m = (q0 - q) @ nn
                if u < .008 and m > -.0015 and np.linalg.norm(sn - q, axis=1).min() > .007:
                    for v in ts.T[f]:
                        if min(m + .002, .004) > np.linalg.norm(it[v]): it[v] = -nn * min(m + .002, .004)
        n += int((np.linalg.norm(it, axis=1) > 0).sum()); ts.tasi(ts.V + it)
    return dict(silinen=n0 - len(ts.T), iceri=n)

def astar(g, sinir, d, uv, W=None, ic=.55, derin=.012):
    """Paça ve kol ağzının içi: Unity arka yüzü çizmez, açıklıktan arka plan görünüyordu. Kenardan içeri ve yukarı dönen astar."""
    P = g.V[sinir]; c = P.mean(0); d = birim(np.asarray(d, float)); e1 = birim(np.cross(d, [0, 1., .01])); e2 = np.cross(d, e1); s_ = sinir[np.argsort(np.arctan2((P - c) @ e2, (P - c) @ e1))]; Q = g.V[s_]
    M = np.stack([Q, Q - d * derin * .35 + (c - Q) * .10, Q - d * derin + (c - Q) * ic], 1); y = izgara(M, True, uv); y = y if (y.N.mean((0, 1)) @ d) > 0 else cevir(y); y.W = np.repeat(g.W[s_], 3, 0); g.ekle(y)

def sort_doldur(g):
    """Ön ve arka orta çizgideki yarık: orta bölge yumuşar, kumaş gibi gerilir."""
    V = g.V; x = np.abs(V[:, 0]); zt = V[:, 2].max(); alt = V[:, 2].min(); k = (1 - adim(.012, .060, x)) * adim(alt + .012, alt + .045, V[:, 2]) * (1 - adim(zt - .012, zt, V[:, 2])); sn = np.zeros(len(V), bool)
    for s in g.sinirlar(): sn[s] = True
    n = g.kose_normali(); k *= adim(-.65, -.25, n[:, 2]); k[sn] = 0; Y = g.yumusat(V, k, 45, mu=None); g.tasi(Y + n * (k * .004)[:, None]); kn = g.kose_normali(); q = adim(.05, .5, k)[g.T][..., None]; g.N = birim(g.N * (1 - q) + kn[g.T] * q)

def taban(a, atlas):
    """Ayakkabı tabanı: iki kapalı parça (yastık, kauçuk) ayak izinden yeniden örülür."""
    from scipy.spatial import ConvexHull
    pr = a.parcalar(); sil = np.zeros(len(a.V), bool); Y = []; R = {}
    BEY = lambda p: p.min() > 235; uvB = renk_uv(a, atlas, BEY); uvC = renk_uv(a, atlas, lambda p: p[2] > 200 and p[0] < 90 and p[1] > 160); uvL = renk_uv(a, atlas, lambda p: p[1] > 220 and p[2] < 120); uvK = renk_uv(a, atlas, lambda p: p.max() < 70)
    mi = [i for i, m in enumerate(a.mats) if m.name.startswith('oy_body')][0]
    for sg in (-1, 1):
        q = [p for p in pr if np.sign(a.V[p, 0].mean()) == sg and np.ptp(a.V[p, 1]) > .2]; q.sort(key=lambda p: a.V[p, 2].mean()); kau, yas = q[0], q[1]; sil[kau] = sil[yas] = True; bv = a.bvh()
        P = a.V[yas][:, :2]; H = P[ConvexHull(P).vertices]; c = (H.max(0) + H.min(0)) / 2; H2 = np.r_[H, H[:1]]; s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(H2, axis=0), axis=1))]; n = 40; t = np.linspace(0, s[-1], n, endpoint=False); C = np.column_stack([np.interp(t, s, H2[:, i]) for i in (0, 1)])
        for _ in range(3): C = C * .5 + (np.roll(C, 1, 0) + np.roll(C, -1, 0)) * .25
        C = c + (C - c) * 1.012; T = birim(np.roll(C, -1, 0) - np.roll(C, 1, 0)); N = np.column_stack([T[:, 1], -T[:, 0]]); N *= np.sign(((C - c) * N).sum())
        def z(ix, f):   # parçanın üst / alt yüksekliği, y boyunca yumuşak
            v = a.V[ix]; b = np.linspace(v[:, 1].min(), v[:, 1].max(), 9); m = [f(v[(v[:, 1] >= x - .02) & (v[:, 1] <= x + .02), 2]) for x in b]; e = np.polyfit(b, m, 3); return np.polyval(e, C[:, 1])
        zu = z(yas, np.max); zo = np.full(n, a.V[yas][:, 2].min()); za = z(kau, np.min); za = np.maximum(za, a.V[kau][:, 2].min()); zo = np.maximum(np.minimum(zo + .010, zu - .014), za + .006)
        def halka(tas, zz): return np.column_stack([C + N * tas, zz])
        h = zu - zo; prof = [(-.012, za), (-.002, za + .0015), (.0005, za + (zo - za) * .55), (.0008, zo)], [(.0008, zo), (.0022, zo + h * .10), (.0026, zo + h * .42)], [(.0026, zo + h * .42), (.0026, zo + h * .60)], [(.0026, zo + h * .60), (.0020, zo + h * .88), (-.0010, zu + .0004), (-.0090, zu - .0008)]
        w_ = lambda M: a.agirlik_al(M, bv)
        def ek(pf, uv, dn=None):
            M = np.stack([halka(t_, z_) for t_, z_ in pf], 1); g = izgara(M, True, uv, mats=a.mats); g = disa(g, lambda q: np.column_stack([np.full(len(q), c[0]), np.full(len(q), c[1]), q[:, 2] * 0 + q[:, 2]])); g.W = w_(g.V); g.MI[:] = mi; Y.append(g); return g
        gk = ek(prof[0], uvK); ek(prof[1], uvB); ek(prof[2], uvC); ek(prof[3], uvB)
        if uvL is not None:   # sarı-yeşil köşeler: burun iki yanı ve topuk iki yanı
            cc = gk.V[gk.T].mean(1); cc = np.repeat((cc[0::2] + cc[1::2]) / 2, 2, 0); yn = (cc[:, 1] - C[:, 1].min()) / np.ptp(C[:, 1]); xn = np.abs(cc[:, 0] - c[0]) / (np.ptp(C[:, 0]) / 2); yan = np.abs(gk.N.mean(1)[:, 2]) < .8; gk.UV[yan & (((yn > .74) & (yn < .90)) | ((yn > .06) & (yn < .20)))] = uvL
        M = np.stack([halka(-.012, za), np.column_stack([c + (C - c) * .02, np.full(n, za.min() if False else float(np.interp(c[1], np.sort(C[:, 1]), za[np.argsort(C[:, 1])])))])], 1); g = izgara(M, True, uvK, mats=a.mats)
        if g.N.mean((0, 1))[2] > 0: g = cevir(g)
        g.W = w_(g.V); g.MI[:] = mi; Y.append(g)
    a.sil(sil[a.T].any(1))
    for g in Y: a.ekle(g)
    return dict(ucgen=sum(len(g.T) for g in Y))

def kemikler(A): M = A.matrix_world; return {b.name: np.array(M @ b.head_local) for b in A.data.bones}
def el_parca(g): return [p for p in g.parcalar() if abs(g.V[p, 0].mean()) > .25 and g.V[p, 2].max() < .5 and len(p) > 400]
def uygula(O, A, atlas, eller=None):
    global KEM_
    KEM_ = KEM = [b.name for b in A.data.bones]; K = kemikler(A); o = lambda n: Ag.oku(O[n], KEM); G = {n: o(n) for n in ('sp_tisort__forma', 'oy_govde__govde', 'sp_sort__sort', 'sp_bacak__sort', 'sp_kol__deri', 'sp_kolluk__forma', 'oy_bilek__bilek', 'ayk_klasik__ayakkabi')}; R = {'once': {n: len(g.T) for n, g in G.items()}}; R['cevrilen'] = {n: kol_yonu.duzelt_ag(G[n]) for n in kol_yonu.TERS}
    if eller is not None:
        gv = G['oy_govde__govde']; m = np.zeros(len(gv.V), bool); m[np.concatenate(el_parca(gv))] = True; gv.sil(m[gv.T].any(1)); gv.ekle(eller, 0); R['el_degisti'] = len(eller.T)
    blk = G['oy_bilek__bilek']; ust = np.zeros(len(blk.V), bool)
    for p in blk.parcalar(): ust[p] = abs(blk.V[p, 0].mean()) < .27
    if ust.any(): b = blk.ayir(ust[blk.T].any(1)); G['sp_kol__deri'].ekle(b, 0); R['kol_cizgisi_ucgen'] = len(b.T)
    for s in 'lr': R['bilek_' + s] = bilek(G['sp_kol__deri'], G['oy_govde__govde'], [blk], K, s, KEM)
    koyu = lambda p: p.max() < 70; gv = G['oy_govde__govde']; ust = gv.V[gv.T][:, :, 2].min(1) > .5; q = gv.kopya(); q.sil(~ust); KOYU = renk_uv(q, atlas, koyu); ts = G['sp_tisort__forma']; q = ts.kopya(); KB = renk_uv(q, atlas, koyu)
    if KOYU is None: KOYU = KB
    if KB is None: KB = KOYU
    sort_doldur(G['sp_sort__sort']); R['gomlek'] = gomlek(ts, gv, G['sp_sort__sort'], K, KOYU, KB); kolluk(G['sp_kolluk__forma'], ts, K, KB); R['kol_ucu'] = kol_ucu(ts, G['sp_kolluk__forma'], K, KEM); R['taban'] = taban(G['ayk_klasik__ayakkabi'], atlas)
    ps = G['sp_bacak__sort']
    ss = G['sp_sort__sort']
    for x in ss.sinirlar():
        if ss.V[x, 2].mean() < ss.V[:, 2].mean() - .02: astar(ss, x, [0, 0, -1.], KB, ic=.30, derin=.006)
    for sg in (-1, 1): astar(ps, min((x for x in ps.sinirlar() if np.sign(ps.V[x, 0].mean()) == sg), key=lambda x: ps.V[x, 2].mean()), [0, 0, -1.], KB)
    ko = G['sp_kolluk__forma']
    for s in 'lr': d = birim(K['lowerarm_' + s] - K['upperarm_' + s]); sg = np.sign(K['hand_' + s][0]); astar(ko, max((x for x in ko.sinirlar() if np.sign(ko.V[x, 0].mean()) == sg), key=lambda x: (ko.V[x] @ d).mean()), d, KB, ic=.40)
    # boyun: kaynak deri atılır, yakadan başa yeni boyun (boyun.py)
    gv = G['oy_govde__govde']; u = gv.UV.mean(1); h_, w_ = atlas.shape[:2]; px = atlas[np.clip(((1 - u[:, 1]) * h_).astype(int), 0, h_ - 1), np.clip((u[:, 0] * w_).astype(int), 0, w_ - 1)]; gv.sil((px.max(1) > 90) & (gv.V[gv.T][:, :, 2].min(1) > .55) & (np.abs(gv.V[gv.T][:, :, 0]).max(1) < .16))
    es = np.zeros(len(gv.V), bool); es[np.concatenate([p for p in gv.parcalar() if len(p) not in (540, 112) and gv.V[p, 2].min() > .5])] = True; c = gv.V[gv.T].mean(1); gv.sil(es[gv.T].all(1) & ((c[:, 1] > -.040) | (c[:, 2] > .660)))   # eski yakanın kalıntısı fitilin dışına taşıyordu; yalnız sırttaki biye yarığının koyu dolgusu kalır
    om, fr, fz, wf = boyun.yaka_kur(ts, gv, KEM); R['yaka_lekesi'] = boyun.eski_yaka_boyasi(ts, om, fr, fz, atlas); bo = boyun.sprint_boyun(o('sp_yuz__deri'), om, fr, fz, wf, KEM); gv.ekle(bo, 0); R['boyun_ucgen'] = len(bo.T)
    for n, g in G.items(): g.yaz(O[n], KEM)
    R['ekipman'] = ekipman_ayk.kur(O, KEM, atlas)
    R['sonra'] = {n: len(g.T) for n, g in G.items()}; R['fark'] = sum(R['sonra'].values()) - sum(R['once'].values()); return R

if __name__ == "__main__":
    src, atl, out, rap = sys.argv[1:5]; eller = None
    if len(sys.argv) > 5:
        bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=sys.argv[5], anim_offset=0.0); A = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]; A.data.pose_position = 'REST'; bpy.context.view_layer.update()
        eller = Ag.oku(bpy.data.objects['oy_govde__govde'], [b.name for b in A.data.bones]); m = np.zeros(len(eller.V), bool); m[np.concatenate(el_parca(eller))] = True; eller.sil(~m[eller.T].all(1))
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; A.data.pose_position = 'REST'; bpy.context.view_layer.update()
    im = bpy.data.images.load(atl); w, h = im.size; atlas = (np.array(im.pixels[:]).reshape(h, w, 4)[::-1, :, :3] * 255).round().astype(int); bpy.data.images.remove(im)
    R = uygula({o.name: o for o in sc.objects}, A, atlas, eller); A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
    bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); R['boyut'] = os.path.getsize(out); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', json.dumps(R))
