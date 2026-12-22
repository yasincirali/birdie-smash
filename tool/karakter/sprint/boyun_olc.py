# Boyun, yaka ve kol-gövde ölçümü (2026-12-22): python3 -I boyun_olc.py <fbx> <MODEL_clips.json> <out.json> [adım]
#   yaka   : fitil halkası boyna girdi mi, boyundan ne kadar açıldı (cm)
#   govde  : ön kol ve el gömleğin ya da şortun içine ne kadar girdi (cm), kaç karede; içeride = 6 yöne çıkan ışınların en az 5'i kumaşın arka yüzüne çarpar
import sys, os, json, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *; from mathutils.bvhtree import BVHTree
import boyun
src, cj, out = sys.argv[1:4]; AD = int(sys.argv[4]) if len(sys.argv) > 4 else 3; OL = 175.
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0); A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; A.data.pose_position = 'REST'; bpy.context.view_layer.update(); KEM = [b.name for b in A.data.bones]; ix = KEM.index
Mw = np.array(A.matrix_world); B0 = np.linalg.inv(np.stack([Mw @ np.array(A.data.bones[b].matrix_local) for b in KEM])); G = {n: Ag.oku(bpy.data.objects[n], KEM) for n in ('oy_govde__govde', 'sp_tisort__forma', 'sp_sort__sort', 'sp_kol__deri')}
for o in list(sc.objects):
    if o.type == 'MESH': bpy.data.objects.remove(o, do_unlink=True)
for g in G.values(): g.W = g.W / (g.W.sum(1, keepdims=True) + 1e-12)
gv = G['oy_govde__govde']; yk = boyun.yaka_bul(gv); om, fr, fz = boyun.alan(gv); el = gv.W[:, [i for i, b in enumerate(KEM) if b.startswith(('hand', 'index', 'middle', 'ring', 'pinky', 'thumb', 'lowerarm'))]].sum(1) > .5; bb = np.zeros(len(gv.V), bool)
for p in gv.parcalar():
    if len(p) not in (540, 112) and not el[p].any() and gv.V[p, 2].max() > fz(np.zeros(1))[0] and len(p) > 150: bb[p] = True
bT = gv.T[bb[gv.T].all(1)]; Y = np.array(yk).reshape(60, 9)[:, :8]
kl = G['sp_kol__deri']; ka = np.nonzero(kl.W[:, [ix('lowerarm_l'), ix('lowerarm_r')]].sum(1) > .6)[0]; ha = np.nonzero(el)[0]
def poz(g, M): return np.einsum('vb,bij,vj->vi', g.W, M[:, :3, :3], g.V) + g.W @ M[:, :3, 3]
def isaretli(b, P, uz):
    r = np.full(len(P), np.nan)
    for i, p in enumerate(P):
        q, n, _, u = b.find_nearest(p.tolist(), uz)
        if q is not None: r[i] = u if (p - np.array(q)) @ np.array(n) > 0 else -u
    return r
YON = [np.array(v, float) / np.linalg.norm(v) for v in ((1, .1, .2), (-1, .1, .2), (.1, 1, .2), (.1, -1, .2), (.7, .7, -.1), (-.7, -.7, -.1))]
def icinde(b, P):
    """gövde (gömlek + şort) içinde kalan noktaların en yakın kumaşa uzaklığı"""
    r = np.zeros(len(P))
    for i, p in enumerate(P):
        q = b.find_nearest(p.tolist(), .15)
        if q[0] is None: continue
        n = 0
        for d in YON: h = b.ray_cast(p.tolist(), d.tolist(), .6); n += h[0] is not None and np.dot(h[1], d) > 0
        if n >= 5: r[i] = q[3]
    return r
A.data.pose_position = 'POSE'; R = {}
for c in json.load(open(cj))['clips']:
    k = dict(yaka_gir=0, yaka_ac=0, govde=0, govde_kare=0, kare=0)
    for f in range(c['first'], c['last'] + 1, AD):
        sc.frame_set(f); M = np.stack([Mw @ np.array(A.pose.bones[b].matrix) for b in KEM]) @ B0; H = {n: poz(g, M) for n, g in G.items()}; hg = H['oy_govde__govde']; nb = BVHTree.FromPolygons(hg.tolist(), bT.tolist()); tt, ss = H['sp_tisort__forma'], H['sp_sort__sort']; gb = BVHTree.FromPolygons(np.vstack([tt, ss]).tolist(), np.vstack([G['sp_tisort__forma'].T, G['sp_sort__sort'].T + len(tt)]).tolist())
        m = isaretli(nb, hg[Y].mean(1), .06); k['yaka_gir'] = max(k['yaka_gir'], float(-np.nanmin(m)) * OL); k['yaka_ac'] = max(k['yaka_ac'], float(np.nanmax(m)) * OL)
        P = np.vstack([H['sp_kol__deri'][ka], hg[ha]]); g = icinde(gb, P).max() * OL; k['govde'] = max(k['govde'], float(g)); k['govde_an'] = f - c['first'] if g >= k['govde'] and g > 0 else k.get('govde_an', 0); k['govde_kare'] += int(g > 1); k['kare'] += 1
    R[c['name']] = {a: round(b, 2) for a, b in k.items()}
json.dump(R, open(out, 'w'), indent=1); print('BOYUN', os.path.basename(src), {a: max((R[c][a], c) for c in R) for a in ('yaka_gir', 'yaka_ac', 'govde')}, 'govdeye 1 cm+ giren kare', sum(r['govde_kare'] for r in R.values()), '/', sum(r['kare'] for r in R.values()), 'klip', sum(r['govde_kare'] > 0 for r in R.values()))
