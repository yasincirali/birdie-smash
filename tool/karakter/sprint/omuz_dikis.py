# Omuz dikişi (2026-12-22): python3 -I omuz_dikis.py <giriş.fbx> <govde.png> <çıktı.fbx> <rapor.json>   (Sprint, kadın, Güçlü, Uzun; bitmiş dosyada çalışır)
# Kol ile gövde kumaşı arasındaki koyu fitil, kol inince kumaştan kalkıp havada halka gibi duruyordu: gömlek, kolluk ve fitil ayrı ağırlık taşıyordu.
# Dikiş çevresinde (~3 cm) gömlek, kolluk ve altındaki kol aynı ağırlığa geçer; fitil gömlekle kolluğun tam kesişme çizgisine o ağırlıkla ve daha ince olarak oturur, pozda ayrılmaz.
# Ölçüm: omuz_dikis.py --olc <fbx> <MODEL_clips.json> [adım]  → fitilin kumaştan açıklığı (cm, oyun ölçeği)
import sys, os, json, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *; from mathutils.bvhtree import BVHTree
from anatomi import fitil, kemikler
TS, KO, KD = 'sp_tisort__forma', 'sp_kolluk__forma', 'sp_kol__deri'; NC = 44

def yukle(f):
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=f, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; A.data.pose_position = 'REST'; bpy.context.view_layer.update(); return sc, A, [b.name for b in A.data.bones]
def fitiller(k): return [p for p in k.parcalar() if len(p) not in (120, 100, 60) and len(p) % 7 == 0]   # kolluk 120, manşet 100, astar 60 köşe; fitil 7 köşeli kesit
def orta(k, p): return k.V[np.sort(p)].reshape(-1, 7, 3)[:, :-1].mean(1)

def carpmalar(q, o, d, enc):
    """o noktasından d yönüne q ağının dış yüzleri (uzaklıklar)"""
    H = []; t0 = 0.
    for _ in range(14):
        p, n, _, _ = q.ray_cast((o + d * t0).tolist(), d.tolist(), enc - t0)
        if p is None: break
        x = float((np.array(p) - o) @ d); t0 = x + 1e-5
        if np.dot(n, d) > 0: H.append(x)
    return H
def izle(aglar, m, d, yon, AC, t, r0, atla=.009):
    """açı boyunca kesintisiz dış yüzey yarıçapı: üstten başlar, iki yana komşusuna en yakın çarpmayı seçerek iner (gövde duvarına atlamaz); bulunamayan açı nan"""
    n = len(AC); y = np.full(n, np.nan); L = [[x for q in aglar for x in carpmalar(q, m + d * t[i], yon(a), .12)] for i, a in enumerate(AC)]; i0 = int(np.argmax([yon(a)[2] for a in AC])); A = [x for x in L[i0] if abs(x - r0[i0]) < .018]
    if A: y[i0] = max(A)
    for yn in (1, -1):
        s = y[i0] if A else r0[i0]
        for j in range(1, n // 2 + 1):
            i = (i0 + yn * j) % n; B = [x for x in L[i] if abs(x - s) < atla]
            if B: s = max(B); y[i] = s
            else: s = .6 * s + .4 * r0[i]
    return y
def dolu(y): q = np.isfinite(y); w = np.arange(len(y)); return np.interp(w, w[q], y[q], period=len(y))

def oturt(G, K, uv, yari=(.0030, .0012), bant=(.006, .032)):
    ts, ko, kd = G[TS], G[KO], G[KD]; F = fitiller(ko); C = [orta(ko, p) for p in F]; at = np.zeros(len(ko.V), bool); at[np.concatenate(F)] = True; ko.sil(at[ko.T].any(1)); b, kb = ts.bvh(), ko.bvh(); E = []; V = ts.V.copy(); AC = np.linspace(-np.pi, np.pi, NC, endpoint=False); once = []
    for c in C:   # dikiş eğrisi: gömlek ucunun kolluğun altına girdiği yer (üst yarıda ölçülen ortanca kayma); gömlek ucu tam o eğride alta girer
        s = 'r' if c[:, 0].mean() > 0 else 'l'; U = K['upperarm_' + s]; d = birim(K['lowerarm_' + s] - U); m = c.mean(0); e1 = birim(np.cross(d, [0, 1., 0])); e2 = np.cross(d, e1); rc = np.linalg.norm((c - m) - np.outer((c - m) @ d, d), axis=1)
        sil = lambda P, m=m, d=d, e1=e1, e2=e2: ((P - m) @ d, np.arctan2((P - m) @ e2, (P - m) @ e1)); yon = lambda a, e1=e1, e2=e2: np.cos(a) * e1 + np.sin(a) * e2; tc, ac = sil(c); ftc = fourier(ac, tc, 3); r0 = fourier(ac, rc, 4)(AC); T = []
        for i, a in enumerate(AC):
            if yon(a)[2] < .35: continue
            for dt in np.arange(.014, -.022, -.001):
                x, y = (max([z for z in carpmalar(q, m + d * (ftc(np.array([a]))[0] + dt), yon(a), .12) if abs(z - r0[i]) < .030] or [-1]) for q in (b, kb))
                if x > y and x > 0: T.append(dt); break
        k0 = float(np.median(T)); ft = lambda a, k0=k0, ftc=ftc: ftc(a) + k0; tt = ft(AC); ys, yk = izle((b,), m, d, yon, AC, tt - .004, r0), izle((kb,), m, d, yon, AC, tt + .006, r0); g = (np.abs(ys - yk) < .010).astype(float)
        for _ in range(3): g = np.minimum(g, .5 * g + .25 * (np.roll(g, 1) + np.roll(g, -1)))   # koltuk altına doğru etki söner
        rd = dolu(yk); fr = lambda a, rd=rd: np.interp(a, AC, rd, period=2 * np.pi); fg = lambda a, g=g: np.interp(a, AC, g, period=2 * np.pi); once.append([len(T), round(k0 * 1000, 1), int((g > .5).sum())]); E.append((m, d, yon, sil, ft, fr, r0))
        t, a = sil(ts.V); f = t - ft(a); rv = np.linalg.norm((ts.V - m) - np.outer(t, d), axis=1)
        for i in np.nonzero((f > -.012) & (f < .045) & (np.abs(rv - fr(a)) < .016) & (fg(a) > .02) & (np.sign(ts.V[:, 0]) == np.sign(U[0])))[0]:
            y = max([x for x in carpmalar(kb, m + d * t[i], yon(a[i]), .12) if abs(x - fr(a[i])) < .012] or [-1])
            if y < 0: continue
            h = y + float(np.clip(-f[i] * .4, -.0055, .0022)); h = max(h, rv[i]) if f[i] < 0 else min(h, rv[i]) if f[i] > .012 else h; V[i] += yon(a[i]) * (h - rv[i]) * float(fg(a[i]))
    ts.tasi(V); b = ts.bvh(); Y = []
    for m, d, yon, _, ft, fr, r0 in E:
        t = ft(AC); n = np.array([yon(a) for a in AC]); e = m + np.outer(t, d); y = izle((b, kb), m, d, yon, AC, t, fr(AC)); i0 = int(np.argmax(n[:, 2])); u = [0, 0]
        for z, yn in enumerate((1, -1)):   # fitil yalnız kumaşa değdiği yayda: koltuk altında gövde kıvrımına girince biter
            while u[z] < NC // 2 - 1 and np.isfinite(y[(i0 + yn * (u[z] + 1)) % NC]): u[z] += 1
        u = [max(4, min(x - 3, 10)) for x in u]; yay = np.arange(i0 - u[1], i0 + u[0] + 1) % NC; y = dolu(y)
        ort = np.median(np.stack([np.roll(y, j) for j in range(-2, 3)]), 0); y = np.where(np.abs(y - ort) > .003, ort, y); y = np.maximum(.5 * y + .25 * (np.roll(y, 1) + np.roll(y, -1)), y - .0006); P = e + n * (y + .0002)[:, None]
        P[yay[[0, -1]]] -= n[yay[[0, -1]]] * .0016; P[yay[[1, -2]]] -= n[yay[[1, -2]]] * .0006   # uçlar kumaşa gömülerek biter
        W = .5 * (ts.agirlik_al(P, b) + ko.agirlik_al(P, kb))
        for _ in range(4): W = .5 * W + .25 * (np.roll(W, 1, 0) + np.roll(W, -1, 0))
        Y.append((P[yay], birim(n + d * .15)[yay], (W / W.sum(1, keepdims=True))[yay]))
    for g in (ts, ko, kd):
        for P, _, W in Y:
            u = np.linalg.norm(g.V[:, None] - P[None], axis=2); i = np.argsort(u, 1)[:, :3]; z = np.take_along_axis(u, i, 1); q = 1 / (z + 1e-4); q /= q.sum(1, keepdims=True); k = 1 - adim(bant[0], bant[1], z[:, 0]); g.W = g.W * (1 - k)[:, None] + (W[i] * q[..., None]).sum(1) * k[:, None]
    for P, n, W in Y: ko.ekle(fitil(P, n, yari[0], yari[1], uv, 6, kapali=False, W=W, uc=True))
    return dict(fitil=[len(P) for P, *_ in Y], kayma=once, yaricap_cm=[round(float(np.linalg.norm(P - P.mean(0), axis=1).mean() * 175), 1) for P, *_ in Y])

def olc(f, cj, adim_=3):
    sc, A, KEM = yukle(f); Mw = np.array(A.matrix_world); B0 = np.linalg.inv(np.stack([Mw @ np.array(A.data.bones[b].matrix_local) for b in KEM])); G = {n: Ag.oku(bpy.data.objects[n], KEM) for n in (TS, KO, KD)}
    for o in list(sc.objects):
        if o.type == 'MESH': bpy.data.objects.remove(o, do_unlink=True)
    for g in G.values(): g.W = g.W / (g.W.sum(1, keepdims=True) + 1e-12)
    ko, ts, kd = G[KO], G[TS], G[KD]; F = [np.sort(p) for p in fitiller(ko)]; at = np.zeros(len(ko.V), bool); at[np.concatenate(F)] = True; kT = ko.T[~at[ko.T].any(1)]
    poz = lambda g, M: np.einsum('vb,bij,vj->vi', g.W, M[:, :3, :3], g.V) + g.W @ M[:, :3, 3]; A.data.pose_position = 'POSE'; R = {}
    for c in json.load(open(cj))['clips']:
        en = 0; to = 0; n = 0
        for fr in range(c['first'], c['last'] + 1, adim_):
            sc.frame_set(fr); M = np.stack([Mw @ np.array(A.pose.bones[b].matrix) for b in KEM]) @ B0; H = {q: poz(g, M) for q, g in G.items()}; b = BVHTree.FromPolygons(np.vstack([H[TS], H[KO]]).tolist(), np.vstack([ts.T, kT + len(ts.V)]).tolist())
            u = np.array([b.find_nearest(p.tolist())[3] for q in F for p in H[KO][q].reshape(-1, 7, 3)[:, :-1].mean(1)]) * 175; en = max(en, float(u.max())); to += float(u.mean()); n += 1
        R[c['name']] = (round(en, 2), round(to / n, 2))
    return R

if __name__ == '__main__':
    if sys.argv[1] == '--olc':
        R = olc(sys.argv[2], sys.argv[3], int(sys.argv[4]) if len(sys.argv) > 4 else 3); print('DIKIS', os.path.basename(sys.argv[2]), 'en çok', max((v[0], k) for k, v in R.items()), 'ortalama', round(sum(v[1] for v in R.values()) / len(R), 2), 'idle', R.get('idle'))
    else:
        src, atl, out, rap = sys.argv[1:5]; sc, A, KEM = yukle(src); act = A.animation_data.action; im = bpy.data.images.load(atl); w, h = im.size; atlas = (np.array(im.pixels[:]).reshape(h, w, 4)[::-1, :, :3] * 255).round().astype(int); bpy.data.images.remove(im)
        G = {n: Ag.oku(bpy.data.objects[n], KEM) for n in (TS, KO, KD)}; k = G[KO]; p = np.sort(fitiller(k)[0]); uv = np.median(k.UV[np.isin(k.T, p).all(1)].reshape(-1, 2), 0); R = oturt(G, kemikler(A), uv)
        for n, g in G.items(): g.yaz(bpy.data.objects[n], KEM)
        A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1]); bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', os.path.basename(out), json.dumps(R))
