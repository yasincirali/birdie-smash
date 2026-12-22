# Sprint saçını bir tip FBX'ine ekler: python3 -I tip_sac.py <tip.fbx> <sprint oyuncak.fbx> <cikti.fbx> <r_tip> <dz_tip> <df_tip>
import sys, os, bpy, mathutils
from mathutils.bvhtree import BVHTree
tip, spf, out = sys.argv[1:4]; rT, dzT, dfT = map(float, sys.argv[4:7])
rS, dzS, dfS = .1342, .0123, -.0004
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=tip, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
_e = bpy.data.objects.get('sac_sprint__sac')   # 2026-12-22: tipte eski Sprint saçı varsa yenisi yerine geçer
if _e is not None: bpy.data.objects.remove(_e, do_unlink=True)
O = {o.name: o for o in sc.objects}
basT = O['bas__isaret'].matrix_world.to_translation()
oncesi = set(sc.objects)
bpy.ops.import_scene.fbx(filepath=spf, anim_offset=0.0)
yeni = [o for o in sc.objects if o not in oncesi]
S = [o for o in yeni if o.name.startswith('sac_sprint__sac')][0]
basS = [o for o in yeni if o.name.startswith('bas__isaret')][0].matrix_world.to_translation()
AS = [o for o in yeni if o.type == 'ARMATURE'][0]
A.data.pose_position = 'REST'; AS.data.pose_position = 'REST'; bpy.context.view_layer.update()
# bant merkezleri (dinlenme pozunda işaretler sabit varsayımı: işaretler kökün çocuğu)
def bant(o):
    d = bpy.context.evaluated_depsgraph_get(); e = o.evaluated_get(d); m = e.to_mesh(); P = [e.matrix_world @ v.co for v in m.vertices]; e.to_mesh_clear()
    c = sum(P, mathutils.Vector()) / len(P); return c, sum((q - c).to_2d().length for q in P) / len(P)
def kutu(P):
    import numpy as np
    A = np.array([tuple(p) for p in P]); return A.min(0), A.max(0)
def basP(o, grp=None):
    d = bpy.context.evaluated_depsgraph_get(); e = o.evaluated_get(d); m = e.to_mesh(); gi = o.vertex_groups[grp].index if grp else None
    P = [e.matrix_world @ mv.co for v, mv in zip(o.data.vertices, m.vertices) if gi is None or any(g.group == gi and g.weight > .5 for g in v.groups)]
    e.to_mesh_clear(); return P
import numpy as np
sy = [o for o in yeni if o.name.startswith('sp_yuz__deri')][0]
tg = [o for o in sc.objects if o not in yeni and o.type == 'MESH' and o.name.endswith('__govde')][0]
PS = basP(sy); PT = basP(tg, 'head')
# kulakları dışarıda bırak: en için yalnız göz hizasının üstü
def olc(P):
    A = np.array([tuple(p) for p in P]); z0, z1 = A[:, 2].min(), A[:, 2].max(); ust = A[A[:, 2] > z0 + .55 * (z1 - z0)]
    mn = np.array([ust[:, 0].min(), A[:, 1].min(), z0]); mx = np.array([ust[:, 0].max(), A[:, 1].max(), z1]); return mn, mx
mnS, mxS = olc(PS); mnT, mxT = olc(PT)
kS = (mxT - mnT) / (mxS - mnS); k = float(kS.mean())
cS = mathutils.Vector(((mnS + mxS) / 2).tolist()); cT = mathutils.Vector(((mnT + mxT) / 2).tolist())
print('bas kutusu S', mnS.round(3), mxS.round(3), 'T', mnT.round(3), mxT.round(3), 'k', kS.round(3))
KV = mathutils.Vector(kS.tolist())
mw = S.matrix_world.copy(); S.parent = A; S.matrix_world = mw
for m in S.modifiers:
    if m.type == 'ARMATURE': m.object = A
Mw = S.matrix_world; Mi = Mw.inverted()
for v in S.data.vertices:
    w = Mw @ v.co; d = w - cS; v.co = Mi @ (cT + mathutils.Vector((d.x * KV.x, d.y * KV.y, d.z * KV.z)))
# baş yüzeyinin dışına it (tipin gövde ağındaki baş köşeleri)
gv = [o for o in sc.objects if o not in yeni and o.type == 'MESH' and o.name.endswith('__govde')][0]
bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); e = gv.evaluated_get(dg); me = e.to_mesh()
vs = [e.matrix_world @ v.co for v in me.vertices]; ps = [tuple(p.vertices) for p in me.polygons]; e.to_mesh_clear()
hi = gv.vertex_groups['head'].index
hv = set(v.index for v in gv.data.vertices if any(g.group == hi and g.weight > .3 for g in v.groups))
ps = [p for p in ps if all(i in hv for i in p)]
bvh = BVHTree.FromPolygons(vs, ps); n = 0; PAY = .006
# 2026-12-22: yalnız kabuk (dokunun 512–832 satırı) itilir. Tutam kökleri de itilince hepsi aynı yüzeye yapışıp kabukla titreşiyordu.
kabuk = set(S.data.loops[li].vertex_index for li, u in enumerate(S.data.uv_layers.active.data) if 1 - 832 / 1024 < u.uv.y < .5)
for v in S.data.vertices:
    if v.index not in kabuk: continue
    w = Mw @ v.co; loc, nor, idx, dist = bvh.find_nearest(w)
    if loc is None: continue
    if (w - loc).dot(nor) < 0 or dist < PAY: v.co = Mi @ (loc + nor * PAY); n += 1
S.name = 'sac_sprint__sac'; S.data.name = 'sac_sprint__sac'
for o in yeni:
    if o != S and o.name in bpy.data.objects: bpy.data.objects.remove(o, do_unlink=True)
A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
print('olcek', round(k, 3), 'itilen', n, 'nesne', len([o for o in sc.objects]))
bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
    apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
print('YAZILDI', os.path.getsize(out))
