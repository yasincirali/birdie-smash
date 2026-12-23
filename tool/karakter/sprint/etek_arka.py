# Formanın eteği (2026-12-23): python3 -I etek_arka.py <giriş.fbx> <MODEL_clips.json> <çıktı.fbx> <rapor.json>   (Sprint, kadın, Güçlü, Uzun; bitmiş dosyada çalışır)
# Etek iki bacağın ağırlığını ayrı ayrı taşıyordu: pozda ortası çukurlaşıp kalçaya yapışıyordu. Burada kumaşın bütün kliplerde duracağı yer hesaplanır
# (kalçanın en çıkık yerinden gergin geçer, oradan düz iner), eteğin ağırlığı ve biçimi o yüzeye en yakın olacak şekilde düzgün bir ızgarada çözülür.
# Kolluğun altında kalan gömlek ucu da kesilir: kol dönünce kolluktan sızıp arkada koyu iz yapıyordu.
import sys, os, json, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *; from omuz_dikis import yukle, carpmalar, fitiller, TS, KO, KD; from anatomi import kemikler
from scipy.optimize import nnls; from scipy.spatial import ConvexHull; from scipy.ndimage import gaussian_filter1d as gf
SO = ('sp_sort__sort', 'sp_bacak__sort'); KEMIK = ('pelvis', 'spine_01', 'spine_02', 'thigh_l', 'thigh_r'); BOL = 175.
TH = np.radians(np.arange(-130, 131, 6.5)); NZ = 13; PAY = .0014   # kumaş payı ~4 mm

def poz(g, M): return np.einsum('vb,bij,vj->vi', g.W, M[:, :3, :3], g.V) + g.W @ M[:, :3, 3]
def kareler(sc, A, KEM, cj, adim_):
    Mw = np.array(A.matrix_world); B0 = np.linalg.inv(np.stack([Mw @ np.array(A.data.bones[b].matrix_local) for b in KEM])); A.data.pose_position = 'POSE'; R = []
    for c in json.load(open(cj))['clips']:
        for fr in range(c['first'], c['last'] + 1, adim_): sc.frame_set(fr); R.append((c['name'], fr - c['first'], np.stack([Mw @ np.array(A.pose.bones[b].matrix) for b in KEM]) @ B0))
    A.data.pose_position = 'REST'; bpy.context.view_layer.update(); return R
def yon(t): return np.stack([np.sin(t), -np.cos(t)], -1)          # 0 = arka (-y), + = sağ (+x)
def kapan(P, z, c, bant=.011):
    """z dilimlerinde arka yarının gergin (dışbükey) yarıçapı"""
    d = yon(TH); R = np.full((len(z), len(TH)), np.nan)
    for i, q in enumerate(z):
        a = P[np.abs(P[:, 2] - q) < bant][:, :2] - c
        if len(a) < 12: continue
        e = ConvexHull(a).equations; s = d @ e[:, :2].T; R[i] = np.where(s > 1e-6, -e[:, 2] / np.where(s > 1e-6, s, 1), 9).min(1)
    for k in range(len(TH)): m = np.isfinite(R[:, k]); R[:, k] = np.interp(z, z[m], R[m, k])
    return R
def dik(R, z, egim=.12):
    """z artan sırada: aşağıda kalan kumaş üstteki çıkıntıdan içeri dönmez (çok az girer)"""
    R = R.copy()
    for i in range(len(z) - 2, -1, -1): R[i] = np.maximum(R[i], R[i + 1] - egim * (z[i + 1] - z[i]))
    return R

def etek(G, KEM, K, F):
    ts, so = G[TS], [G[n] for n in SO]; V = ts.V; kx = [KEM.index(b) for b in KEMIK]; p = KEM.index('pelvis'); arka = (V[:, 1] < 0) & (np.abs(V[:, 0]) < .1); z0 = V[arka & (np.abs(V[:, 0]) < .05), 2].min(); z = z0 + np.linspace(0, .15, NZ)
    dz = V[(V[:, 2] < z0 + .15) & (np.abs(V[:, 0]) < .16)]; c = np.array([0., (dz[:, 1].min() + dz[:, 1].max()) / 2]); b = ts.bvh(); r0 = np.zeros((NZ, len(TH))); W0 = np.zeros((NZ, len(TH), len(KEM)))
    for i, q in enumerate(z + 1e-4 * (np.arange(NZ) == 0) + .002 * (np.arange(NZ) == 0)):
        for j, d in enumerate(yon(TH)): x = carpmalar(b, np.r_[c, q], np.r_[d, 0.], .3); r0[i, j] = max(x) if x else np.nan
    r0 = np.where(np.isfinite(r0), r0, np.nanmedian(r0)); D = yon(TH); C0 = np.concatenate([c + r0[..., None] * D[None], np.broadcast_to(z[:, None, None], r0.shape + (1,))], -1); W0 = ts.agirlik_al(C0.reshape(-1, 3), b).reshape(NZ, len(TH), -1); W0[..., [i for i in range(len(KEM)) if i not in kx and 'spine' not in KEM[i]]] = 0; W0 /= W0.sum(-1, keepdims=True)
    # duruş biçimi: gergin ve düz inen kumaş
    sP = np.vstack([g.V for g in so]); sP = sP[(sP[:, 1] < c[1] + .03) & (sP[:, 2] < z0 + .2)]; R = dik(np.maximum(kapan(np.r_[V[(np.abs(V[:, 0]) < .17) & (V[:, 1] < c[1] + .03)], sP], z, c), 0), z); r1 = np.maximum(R, r0); r1 = gf(gf(r1, 1.2, 1), .8, 0); kz = (1 - adim(.09, .145, z - z0))[:, None]; kt = (1 - adim(np.radians(50), np.radians(105), np.abs(TH)))[None]; k = kz * kt; r1 = r0 + k * (r1 - r0)
    C1 = C0.copy(); C1[..., :2] = c + r1[..., None] * D[None]; H = []; A_ = []
    for _, _, M in F:
        Q = np.linalg.inv(M[p]); N = np.einsum('ij,bjk->bik', Q, M); t = poz(ts, N); s = np.vstack([poz(g, N) for g in so]); u = (V[:, 2] < z0 + .2) & (np.abs(V[:, 0]) < .17) & (t[:, 1] < c[1] + .03); s = s[s[:, 1] < c[1] + .03]
        zz = np.linspace(min(t[u, 2].min(), z0 - .02), z0 + .17, 20); R = dik(kapan(np.r_[t[u], s], zz, c), zz); R = gf(gf(R, 1., 1), .8, 0)
        X = np.einsum('ijb,bmn,ijn->ijm', W0, N[:, :3, :3], C1) + W0 @ N[:, :3, 3]; Y = X.copy()
        for _ in range(3): Y[:, 1:-1] = .5 * Y[:, 1:-1] + .25 * (Y[:, 2:] + Y[:, :-2])
        w = Y[..., :2] - c; r = np.linalg.norm(w, axis=-1); a = np.clip(np.arctan2(w[..., 0], -w[..., 1]), TH[0], TH[-1]); fi = np.clip((Y[..., 2] - zz[0]) / (zz[1] - zz[0]), 0, len(zz) - 1.001); i = fi.astype(int); f = fi - i; fj = np.clip((a - TH[0]) / (TH[1] - TH[0]), 0, len(TH) - 1.001); j = fj.astype(int); g = fj - j
        rr = (1 - f) * ((1 - g) * R[i, j] + g * R[i, j + 1]) + f * ((1 - g) * R[i + 1, j] + g * R[i + 1, j + 1]) + PAY; Y[..., :2] = c + w / r[..., None] * np.maximum(r, rr)[..., None]; H.append(X + k[..., None] * (Y - X)); A_.append(N[kx][:, :3])
    H, A_ = np.array(H), np.array(A_); W1 = np.zeros((NZ, len(TH), 5)); w0 = W0[..., kx]; w0 = w0 / w0.sum(-1, keepdims=True); C = C1.copy()
    for tur in range(3):
        for i in range(NZ):
            for j in range(len(TH)):
                B = np.einsum('fbmn,n->fmb', A_[:, :, :3, :3], C[i, j]) + A_[:, :, :3, 3].transpose(0, 2, 1); W1[i, j] = nnls(np.r_[B.reshape(-1, 5), 30 * np.ones((1, 5)), .35 * np.eye(5)], np.r_[H[:, i, j].reshape(-1), 30, .35 * (W1[i, j] if tur else w0[i, j])])[0]
        W1 = gf(gf(W1, 1.3, 1), .8, 0); W1 /= W1.sum(-1, keepdims=True)
        T = np.einsum('ijb,fbmn->fijmn', W1, A_); e = H - (np.einsum('fijmn,ijn->fijm', T[..., :3], C) + T[..., 3]); dC = np.einsum('fijnm,fijn->ijm', T[..., :3], e) / len(H); dC = gf(gf(dC, 1.2, 1), .8, 0); dC[..., 2] = 0; C = C + k[..., None] * dC * .8
    # ızgaradan köşelere: iç ve dış kat aynı ağırlığı ve kaymayı alır, ayrılmaz
    w = V[:, :2] - c; r = np.linalg.norm(w, axis=1); a = np.arctan2(w[:, 0], -w[:, 1]); q = np.nonzero((V[:, 2] < z[-1]) & (np.abs(a) < np.radians(125)))[0]; fj = np.clip((a[q] - TH[0]) / (TH[1] - TH[0]), 0, len(TH) - 1.001); j = fj.astype(int); g = fj - j; fi = np.clip((V[q, 2] - z[0]) / (z[1] - z[0]), 0, NZ - 1.001); i = fi.astype(int); f = fi - i
    bi = lambda X: ((1 - f) * (1 - g))[:, None] * X[i, j] + ((1 - f) * g)[:, None] * X[i, j + 1] + (f * (1 - g))[:, None] * X[i + 1, j] + (f * g)[:, None] * X[i + 1, j + 1]; ro = bi(r0[..., None])[:, 0]; ka = bi(k[..., None])[:, 0] * (r[q] > ro - .02)
    dq = w[q] / r[q][:, None]; rx = np.array([max([y for y in carpmalar(b, np.r_[c, V[v, 2]], np.r_[e, 0.], .3) if y < r[v] + .012] or [r[v]]) for v, e in zip(q, dq)]); ek = np.where(r[q] > rx - .02, np.minimum(r[q] - rx, 0), 0)   # iç katın dış yüzeye uzaklığı
    Vn = V.copy(); Pn = bi(C); Pn[:, :2] += dq * ek[:, None]; Pn[:, 2] = V[q, 2]; Vn[q] += ka[:, None] * (Pn - V[q]); Wf = np.zeros((len(q), len(KEM))); Wf[:, kx] = bi(W1); km = adim(0, .35, ka)[:, None]; ts.W = ts.W / (ts.W.sum(1, keepdims=True) + 1e-12); ts.W[q] = (1 - km) * ts.W[q] + km * Wf
    # etek ucu: kumaşın kenarı bant borusunun içine girer (aynı yarıçapta duruyor, aralarından koyu yarık görünüyordu)
    bant = np.concatenate([p for p in ts.parcalar() if V[p, 2].max() < z0 + .06 and len(p) % 7 == 0 and len(p) >= 70]); bm = np.zeros(len(V), bool); bm[bant] = True; w = Vn[:, :2] - c; r = np.linalg.norm(w, axis=1); a = np.arctan2(w[:, 0], -w[:, 1]); n = 0
    hal = bant.reshape(-1, 7) if len(bant) % 7 == 0 else None; bo = np.argsort(a[hal].mean(1)); ac = a[hal].mean(1)[bo]; ust = np.sort(Vn[hal][:, :, 2], 1)[:, -3][bo]; dis = r[hal].max(1)[bo]
    i = np.nonzero(~bm & (Vn[:, 2] < z0 + .06) & (r > .06))[0]; ab = np.radians(np.arange(-180, 180, 4)); zm = np.array([Vn[i[np.abs((a[i] - x + np.pi) % (2 * np.pi) - np.pi) < np.radians(4)], 2].min(initial=9) for x in ab]); in_ = np.clip(zm - (np.interp(ab, ac, ust, period=2 * np.pi) - .0045), 0, .02); in_[zm > 8] = 0; in_ = np.maximum(in_, gf(in_, 1.5, mode='wrap'))
    dk = np.interp(a[i], ab, in_, period=2 * np.pi) * (1 - adim(.004, .040, Vn[i, 2] - np.interp(a[i], ab, np.minimum(zm, z0 + .05), period=2 * np.pi))); Vn[i, 2] -= dk   # ortada bandın üstünde kalan kenar aşağı iner
    i = np.nonzero(~bm & (Vn[:, 2] < z0 + .06))[0]; zu, rd = np.interp(a[i], ac, ust, period=2 * np.pi), np.interp(a[i], ac, dis, period=2 * np.pi); yk = Vn[i, 2] - zu; hed = rd + np.interp(yk, [-.001, .003, .015, .0151], [-.0040, -.0010, .0015, 1.]); y = r[i] > hed; rn = np.where(y, hed, r[i]); Vn[i, :2] = c + w[i] * (rn / r[i])[:, None]; n = int(y.sum())
    ts.tasi(Vn)
    # eski kırışığın normali: bölgede konumdan kaynaklı düzgün normal
    kk = np.zeros(len(V)); kk[q] = ka; kk[bm] = 0; _, es = np.unique((Vn / 2e-5).round().astype(int), axis=0, return_inverse=True); es = es.ravel(); f_ = np.cross(Vn[ts.T[:, 1]] - Vn[ts.T[:, 0]], Vn[ts.T[:, 2]] - Vn[ts.T[:, 0]]); nn = np.zeros((es.max() + 1, 3)); tb = ~bm[ts.T].any(1); [np.add.at(nn, es[ts.T[tb, j]], f_[tb]) for j in range(3)]
    kn = kk[ts.T]; kn = adim(.05, .5, kn)[..., None] * tb[:, None, None]; ts.N = birim(ts.N * (1 - kn) + birim(nn)[es[ts.T]] * kn)
    # eski kırışığın deseni: dikiş ve şeritler ortada zikzak yapıyordu, UV çevresindeki düzgün eğriyle sürer
    P = Vn[ts.T]; ar = (P[:, :, 1] < c[1] - .02).all(1) & tb & (P[:, :, 2] < z0 + .11).all(1) & (np.abs(P[:, :, 0]) < .085).all(1) & (ts.N[:, :, 1].mean(1) < -.3); x, zz = P[ar][..., 0].ravel(), (P[ar][..., 2] - z0).ravel(); U = ts.UV[ar].reshape(-1, 2); X = np.column_stack([(x * 10) ** i * (zz * 10) ** j for i in range(4) for j in range(4 - i)]); y = np.abs(x) > .038; y &= np.linalg.norm(U - np.median(U, 0), axis=1) < .25
    cf = np.linalg.lstsq(X[y], U[y], rcond=None)[0]; e0 = np.abs(X[y] @ cf - U[y]); kv = ((1 - adim(.024, .042, np.abs(x))) * (1 - adim(.075, .10, zz)))[:, None]; yk = (np.abs(X @ cf - U).max(1) < .06).reshape(-1, 3).all(1).repeat(3); kv = kv * yk[:, None]; fk = np.abs(X @ cf - U) * kv; ts.UV[ar] = (U + kv * (X @ cf - U)).reshape(-1, 3, 2)
    # bandın hemen üstünde bant rengi taşıyan yüzler tırtıklı bir koyu çizgi yapıyordu: komşu kumaş yüzünün deseni aşağı sürer
    bt = ~tb & bm[ts.T].all(1); bu = np.median(ts.UV[bt].reshape(-1, 2), 0); ko_ = tb & (np.linalg.norm(ts.UV - bu, axis=2).max(1) < .03); ort_ = Vn[ts.T].mean(1); ko_ &= ort_[:, 2] < z0 + .06; iyi = tb & ~ko_ & (ort_[:, 2] < z0 + .09) & (np.linalg.norm(ts.UV - ts.UV.mean(1, keepdims=True), axis=2).max(1) < .05); gi = np.nonzero(iyi)[0]; nd = birim(f_)
    from scipy.spatial import cKDTree; kd_ = cKDTree(ort_[gi]); say = 0
    for t in np.nonzero(ko_)[0]:
        if np.hypot(*(ort_[t, :2] - c)) < .05: continue
        ds, js = kd_.query(ort_[t], 24); js = js[(nd[gi[js]] @ nd[t]) > .3]
        for g_ in gi[js]:
            A3 = Vn[ts.T[g_]]; e1, e2 = A3[1] - A3[0], A3[2] - A3[0]; alan = np.linalg.norm(np.cross(e1, e2)); 
            if alan < 2e-6 or alan < .15 * max(e1 @ e1, e2 @ e2): continue
            ab_, *_ = np.linalg.lstsq(np.column_stack([e1, e2]), (Vn[ts.T[t]] - A3[0]).T, rcond=None); yeni = ts.UV[g_, 0] + ab_.T @ np.stack([ts.UV[g_, 1] - ts.UV[g_, 0], ts.UV[g_, 2] - ts.UV[g_, 0]])
            if np.abs(yeni - ts.UV[g_].mean(0)).max() < .05: ts.UV[t] = yeni; say += 1; break
    return dict(renk=[int(ko_.sum()), say], kayma_cm=round(float(np.abs(Vn - V).max() * BOL), 2), kose=len(q), kare=len(H), kenar=n, inen_cm=round(float(dk.max() * BOL), 2), bant=int(len(bant)), uv_uyum=[round(float(np.percentile(e0, 95)), 4), round(float(fk.max()), 4)])

def flap(G, KEM, K, F):
    """kolluğun altındaki gömlek ucu: hiçbir karede kolluğun dışında belirgin görünmeyen, dikişten 1,5 cm içerideki yüzler kesilir"""
    ts, ko = G[TS], G[KO]; at = np.zeros(len(ko.V), bool); at[np.concatenate(fitiller(ko) or [[0]])] = True; kT = ko.T[~at[ko.T].any(1)]; sil = np.zeros(len(ts.V), bool); ust = sil.copy(); ice = np.zeros_like(ts.V)
    for s in 'lr':
        U = K['upperarm_' + s]; d = birim(K['lowerarm_' + s] - U); yan = np.sign(ts.V[:, 0]) == np.sign(U[0]); t = (ts.V - U) @ d; v = ts.V - U - np.outer(t, d); r = np.linalg.norm(v, axis=1); kb = BVHTree.FromPolygons(ko.V.tolist(), kT.tolist()); ky = np.sign(ko.V[:, 0]) == np.sign(U[0]); t0 = ((ko.V[ky & ~at] - U) @ d).min(); Q = np.nonzero(yan & (t > t0 + .008) & (r < .085))[0]
        ic = np.zeros(len(ts.V), bool)
        for i in Q: x = carpmalar(kb, U + d * t[i], v[i] / r[i], .12); ic[i] = bool(x) and r[i] < max(x) + .0004
        tasma = np.zeros(len(ts.V))
        for _, _, M in F[::3]:
            P, S = poz(ko, M), poz(ts, M); b = BVHTree.FromPolygons(P.tolist(), kT.tolist()); a = M[KEM.index('upperarm_' + s)]; o = a[:3, :3] @ U + a[:3, 3]; e = a[:3, :3] @ d
            for i in np.nonzero(ic)[0]:
                c = o + e * ((S[i] - o) @ e); w = S[i] - c; L = np.linalg.norm(w); x = carpmalar(b, c, w / L, .15); tasma[i] = max(tasma[i], L - max(x) if x else .03)
        p = birim(np.array([0, 0, -1.]) + d * d[2]); alt = (v @ p) / np.maximum(r, 1e-9) > .6   # koltuk altı: kol kalkınca kumaş oradan görünür, yalnız hiç çıkmayan kesilir
        sil |= ic & (tasma < np.where(alt, .003, .020)); ust |= ic & ~alt; ice -= (v / np.maximum(r, 1e-9)[:, None]) * (.0045 * ic * adim(.012, .022, t - t0) * adim(.02, .035, r))[:, None]
    ts.tasi(ts.V + ice)   # kalan uç kolluğun biraz daha altına girer
    y = sil[ts.T].all(1) | (ust[ts.T].all(1) & sil[ts.T].any(1)); n = int(y.sum()); ts.sil(y); return dict(kesilen_yuz=n, kose=int(sil.sum()))

if __name__ == '__main__':
    src, cj, out, rap = sys.argv[1:5]; sc, A, KEM = yukle(src); act = A.animation_data.action; G = {n: Ag.oku(bpy.data.objects[n], KEM) for n in (TS, KO) + SO}; K = kemikler(A)
    for g in G.values(): g.W = g.W / (g.W.sum(1, keepdims=True) + 1e-12)
    F = kareler(sc, A, KEM, cj, 11); R = dict(etek=etek(G, KEM, K, F), kol=flap(G, KEM, K, F)); G[TS].yaz(bpy.data.objects[TS], KEM)
    A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1]); bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', os.path.basename(out), json.dumps(R))
