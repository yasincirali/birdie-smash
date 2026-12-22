# Sprint'in kol, kolluk ve bileklik ağları kaynak GLB'de ters sarılı geliyor (2026-12-22): Unity arka yüzü çizmediği için oyunda kolun ve
# tişört kolunun içi görünüyordu. Sarım ve normal çevrilir; başka hiçbir şeye dokunulmaz.
#   python3 -I kol_yonu.py <model.fbx> <cikti.fbx>
import sys, os, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
# Ayakkabının yan şeritleri de (dört ince kutu) aynı durumda: her ağda parça parça bakılır.
TERS = ('sp_kol__deri', 'sp_kolluk__forma', 'oy_bilek__bilek', 'ayk_klasik__ayakkabi')
def duzelt_ag(g):
    """Yüzden normal yönünde çıkan ışın kendi parçasına çarpıyorsa parça içeri bakıyordur; çevrilen üçgen sayısını döner."""
    n0 = 0; no = birim(np.cross(g.V[g.T[:, 1]] - g.V[g.T[:, 0]], g.V[g.T[:, 2]] - g.V[g.T[:, 0]])); c = g.V[g.T].mean(1)
    for p in g.parcalar():
        q = np.nonzero(np.isin(g.T[:, 0], p))[0]; b = BVHTree.FromPolygons(g.V.tolist(), g.T[q].tolist()); i = q[::max(1, len(q) // 120)]; f = lambda s: np.mean([b.ray_cast((c[k] + s * no[k] * 1e-5).tolist(), (s * no[k]).tolist())[0] is not None for k in i])
        if len(q) > 3 and f(1) > f(-1) + .15: g.T[q] = g.T[q][:, [0, 2, 1]]; g.UV[q] = g.UV[q][:, [0, 2, 1]]; g.N[q] = -g.N[q][:, [0, 2, 1]]; n0 += len(q)
    return n0
def duzelt(O, KEM):
    R = []
    for ad in TERS:
        g = Ag.oku(O[ad], KEM)
        n = duzelt_ag(g)
        if n: g.yaz(O[ad], KEM); R.append((ad, n, len(g.T)))
    return R
if __name__ == '__main__':
    src, out = sys.argv[1:3]; bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; A.data.pose_position = 'REST'; bpy.context.view_layer.update(); print('cevrilen', duzelt(bpy.data.objects, [b.name for b in A.data.bones]))
    A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1]); bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); print('YAZILDI', os.path.getsize(out))
