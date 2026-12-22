# Uçlarda delinme ve ayak bileği açısı, bütün kliplerde (2026-12-22, yasin: "bitişleri anatomiye uygun olmalı").
#   python3 -I delinme_olc.py <MODEL.fbx> <MODEL_clips.json> <cikti.json> [kare adımı=3]
# Çift = (alttaki, üstteki): bağlama pozunda üsttekinin altında kalan köşeler her karede üst yüzeyin dışına (kendi normali yönünde üstü açık kalarak) kaç cm çıkıyor (oyun ölçeği ×1,75).
# Ayak bileği: ayağın baldıra göre bağlama pozundan sapması, öne-arkaya (+ burun aşağı) ve yana.
import sys, os, json, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
OLCEK = 175.; CIFT = dict(sort_tisort=('sp_sort__sort', 'sp_tisort__forma'), kol_kolluk=('sp_kol__deri', 'sp_kolluk__forma'), tisort_kolluk=('sp_tisort__forma', 'sp_kolluk__forma'), bacak_paca=('sp_bacak__deri', 'sp_bacak__sort'), corap_ayakkabi=('sp_bacak__deri', 'ayk_klasik__ayakkabi'), kol_el=('sp_kol__deri', 'oy_govde__govde'))
src, cj, out = sys.argv[1:4]; AD = int(sys.argv[4]) if len(sys.argv) > 4 else 3
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0); A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; A.data.pose_position = 'REST'; bpy.context.view_layer.update()
KEM = [b.name for b in A.data.bones]; O = {o.name: o for o in sc.objects}; G = {n: Ag.oku(O[n], KEM) for n in {x for c in CIFT.values() for x in c}}; Mw = np.array(A.matrix_world); B0 = np.linalg.inv(np.stack([Mw @ np.array(A.data.bones[b].matrix_local) for b in KEM])); K0 = np.linalg.inv(B0)
for o in list(sc.objects):
    if o.type == 'MESH': bpy.data.objects.remove(o, do_unlink=True)
for g in G.values(): g.W = g.W / (g.W.sum(1, keepdims=True) + 1e-12)
def ortulu(b, P, N, uz=.045):
    """köşeden kendi normali boyunca çıkan ışın üst yüzeye çarpıyor mu (çarpıyorsa üstü örtülü)"""
    return np.array([b.ray_cast((p + n * 2e-4).tolist(), n.tolist(), uz)[0] is not None for p, n in zip(P, N)], bool)
def disari(b, P, D):
    """üstü açık köşe gerçekten yüzeyin dışında mı: en yakın yüzün önünde ve uzaklığı"""
    d = np.zeros(len(P))
    for i, p in enumerate(P):
        q, n, _, u = b.find_nearest(p.tolist(), .02)
        if q is not None and (p - np.array(q)) @ np.array(n) > .8 * u: d[i] = u
    return d
KUME = {}; UST = {}; KEN = {}
for ad, (a, b) in CIFT.items():
    ga, gb = G[a], G[b]; T = gb.T; c_ = gb.V[T].mean(1); n_ = birim(np.cross(gb.V[T[:, 1]] - gb.V[T[:, 0]], gb.V[T[:, 2]] - gb.V[T[:, 0]])); ba = ga.bvh(); tut = np.zeros(len(T), bool)   # yalnız alttakini gerçekten örten yüzler: astar ve kıvrım içi hariç
    for i in range(len(T)): q, n, _, u = ba.find_nearest(c_[i].tolist(), .06); tut[i] = q is not None and np.dot(n, n_[i]) > .2 and (c_[i] - np.array(q)) @ np.array(n) > 0
    UST[ad] = T[tut]; gb = gb.kopya(); gb.sil(~tut); bv = gb.bvh(); k = ortulu(bv, ga.V, ga.kose_normali()); sn = gb.sinirlar(); tm = UST[ad]; E = np.sort(np.concatenate([tm[:, [0, 1]], tm[:, [1, 2]], tm[:, [2, 0]]]), 1); E, c = np.unique(E, axis=0, return_counts=True); KEN[ad] = np.unique(E[c == 1])
    if len(KEN[ad]): S = G[b].V[KEN[ad]]; k &= np.array([((S - p) ** 2).sum(1).min() > .010 ** 2 for p in ga.V])   # açıklığın kenarı hariç: orada tenin görünmesi doğal
    KUME[ad] = np.nonzero(k)[0]
A.data.pose_position = 'POSE'; clips = json.load(open(cj))['clips']; R = {}; AY = {}
ib = {n: KEM.index(n) for n in KEM}
for c in clips:
    kr = {ad: (0., 0., 0) for ad in CIFT}; ay = {}
    for f in range(c['first'], c['last'] + 1, AD):
        sc.frame_set(f); P = np.stack([Mw @ np.array(A.pose.bones[b].matrix) for b in KEM]); M = P @ B0; H = {n: np.einsum('vb,bij,vj->vi', g.W, M[:, :3, :3], g.V) + g.W @ M[:, :3, 3] for n, g in G.items()}
        bv = {ad: BVHTree.FromPolygons(H[b].tolist(), UST[ad].tolist()) for ad, (a, b) in CIFT.items()}
        for ad, (a, b) in CIFT.items():
            k = KUME[ad]
            if not len(k): continue
            NN = G[a].kose_normali(H[a])[k]; Pk = H[a][k]; ac = ~ortulu(bv[ad], Pk, NN); d = np.zeros(len(k))
            if ac.any(): d[ac] = disari(bv[ad], Pk[ac], None)
            m = d.max() * OLCEK; pay = float((d > .0015).mean()) * 100
            if m > kr[ad][0]: kr[ad] = (m, max(pay, kr[ad][1]), f - c['first'])
            elif pay > kr[ad][1]: kr[ad] = (kr[ad][0], pay, kr[ad][2])
        for s in 'lr':
            i, j = ib['calf_' + s], ib['foot_' + s]; u = P[j][:3, 3] - P[i][:3, 3]; u /= np.linalg.norm(u); RF = P[j][:3, :3] @ np.linalg.inv(K0[j][:3, :3]); RF /= np.linalg.norm(RF, axis=0); u0 = K0[j][:3, 3] - K0[i][:3, 3]; u0 /= np.linalg.norm(u0)
            v = np.linalg.inv(RF) @ u   # baldır yönü, ayağın bağlama çerçevesinde (ayak +Y'ye bakar, z yukarı)
            on = np.degrees(np.arctan2(v[1], -v[2]) - np.arctan2(u0[1], -u0[2])); yan = np.degrees(np.arctan2(v[0], -v[2]) - np.arctan2(u0[0], -u0[2])); a = ay.setdefault(s, [0, 0, 0]); a[0], a[1], a[2] = max(a[0], on), min(a[1], on), max(a[2], abs(yan))
    R[c['name']] = {ad: [round(x, 2) for x in v] for ad, v in kr.items()}; AY[c['name']] = {s: [round(float(x), 1) for x in v] for s, v in ay.items()}
oz = {ad: dict(kose=len(KUME[ad]), en_cok_cm=max((R[c][ad][0], c, R[c][ad][2]) for c in R), en_cok_pay=max((R[c][ad][1], c) for c in R), ustunde_klip=sum(R[c][ad][0] > .5 for c in R)) for ad in CIFT}
b = {'on': max((AY[c][s][0], c, s) for c in AY for s in AY[c]), 'arka': min((AY[c][s][1], c, s) for c in AY for s in AY[c]), 'yan': max((AY[c][s][2], c, s) for c in AY for s in AY[c])}
json.dump(dict(ozet=oz, bilek=b, klip=R, ayak=AY), open(out, 'w'), indent=1, default=float); print('OLCUM', os.path.basename(src), len(R)); [print('  ', k, v) for k, v in oz.items()]; print('   ayak', b)
