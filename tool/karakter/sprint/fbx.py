# Sprint III → oyuncak.fbx: python3 -I sprint_fbx.py <eski oyuncak.fbx> <sprint.glb> <cikti.fbx> <rapor.json>
import sys, json, os, bpy, bmesh, mathutils
src, glb, out, rap = sys.argv[1:5]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
eski = set(o.name for o in sc.objects)
R = {}
for ad in ('oy_govde__govde', 'oy_forma__forma', 'oy_bant__bant', 'oy_bilek__bilek', 'ayk_klasik__ayakkabi'):
    bpy.data.objects.remove(bpy.data.objects[ad], do_unlink=True)
# --- eski parçalar: atlas malzemeli yüzlerin UV'si yeni atlasın sol üst çeyreğine
def mat_ad(o, i): return o.material_slots[i].material.name if i < len(o.material_slots) and o.material_slots[i].material else ''
yeniden = {}
for o in sc.objects:
    if o.type != 'MESH': continue
    adlar = [s.material.name if s.material else '' for s in o.material_slots]
    if any('body' in a for a in adlar):
        uv = o.data.uv_layers.active; n = 0
        for p in o.data.polygons:
            if 'body' in mat_ad(o, p.material_index):
                for li in p.loop_indices:
                    x, y = uv.data[li].uv; uv.data[li].uv = (x * .5, .5 + y * .5); n += 1
        yeniden[o.name] = n
R['eski_uv_tasinan'] = yeniden
# --- eski saç çeşitleri yeni başa: yatay ölçek baş merkezi çevresinde (dinlenme pozunda)
A.data.pose_position = 'REST'; bpy.context.view_layer.update()
hb = A.matrix_world @ A.data.bones['head'].head_local
SX, SY = float(os.environ.get('SAC_SX', '1.11')), float(os.environ.get('SAC_SY', '1.09'))
merkez = mathutils.Vector((hb.x, hb.y + float(os.environ.get('SAC_DY', '0.012')), 0))
for o in sc.objects:
    if o.type == 'MESH' and o.name.startswith('sac_'):
        M = o.matrix_world; Mi = M.inverted()
        for v in o.data.vertices:
            w = M @ v.co; d = w - merkez; w2 = mathutils.Vector((merkez.x + d.x * SX, merkez.y + d.y * SY, w.z)); v.co = Mi @ w2
R['sac_olcek'] = [SX, SY]
# --- Sprint ağları
oncesi = set(sc.objects)
bpy.ops.import_scene.gltf(filepath=glb)
yeni = [o for o in sc.objects if o not in oncesi]
B = [o for o in yeni if o.type == 'ARMATURE'][0]
mats = {}
def M(ad):
    if ad not in mats:
        m = bpy.data.materials.get(ad) or bpy.data.materials.new(ad); m.diffuse_color = (.8, .8, .8, 1); mats[ad] = m
    return mats[ad]
def hucre(u, v):
    vg = 1 - v
    if u >= .5 and vg >= .5: return (min(5, int((vg - .5) * 12)), min(5, int((u - .5) * 12)))
    if vg < .5: return 'forma'
    return 'ten'
WRIST = {(2, 0), (3, 4), (3, 5), (5, 1)}
def rol(ag, h, c):
    x, z = abs(c.x), c.z
    if ag == 'BS_Face_Sprint': return 'body'
    if ag == 'BS_Swept_Hair': return 'sac'
    if ag == 'BS_Sprint_Band': return 'bant'
    if ag == 'oy_forma__forma': return 'forma'
    if ag == 'BS_Flex_Arms':
        if h == 'ten': return 'body'
        if h in WRIST or (h == (5, 3) and x > .27): return 'bilek'
        if h in ((5, 0), (5, 3)): return 'forma'
        return 'body'
    if ag == 'BS_Flex_Legs':
        if h == (4, 0) or (h == (5, 3) and z > .25): return 'sort'
        return 'body'
    if ag == 'oy_govde__govde':
        if h == (4, 0) or (h == (5, 2) and z < .5): return 'sort'
        return 'body'
    if ag == 'ayk_klasik__ayakkabi':
        return 'ayk' if h in ((3, 0), (3, 1), (4, 1), (4, 2)) else 'body'
    return 'body'
AD = {('BS_Face_Sprint', 'body'): 'sp_yuz__deri', ('BS_Swept_Hair', 'sac'): 'sac_sprint__sac', ('BS_Sprint_Band', 'bant'): 'oy_bant__bant',
      ('oy_forma__forma', 'forma'): 'sp_tisort__forma', ('BS_Flex_Arms', 'body'): 'sp_kol__deri', ('BS_Flex_Arms', 'forma'): 'sp_kolluk__forma',
      ('BS_Flex_Arms', 'bilek'): 'oy_bilek__bilek', ('BS_Flex_Legs', 'body'): 'sp_bacak__deri', ('BS_Flex_Legs', 'sort'): 'sp_bacak__sort',
      ('oy_govde__govde', 'body'): 'oy_govde__govde', ('oy_govde__govde', 'sort'): 'sp_sort__sort', ('ayk_klasik__ayakkabi', None): 'ayk_klasik__ayakkabi'}
ORAN = json.loads(os.environ.get('ORAN', '{"sp_yuz__deri":0.55,"sac_sprint__sac":0.5,"sp_tisort__forma":0.25,"sp_kol__deri":0.6,"sp_bacak__deri":0.5,"sp_bacak__sort":0.6,"oy_govde__govde":0.42,"sp_sort__sort":0.35,"ayk_klasik__ayakkabi":0.4}'))
ucgen = {}
for o in list(yeni):
    if o.type != 'MESH' or o.find_armature() != B: continue
    ag = o.name.split('.')[0]
    if ag.startswith('raket'): continue
    mw = o.matrix_world.copy(); o.parent = A; o.matrix_world = mw
    for m in o.modifiers:
        if m.type == 'ARMATURE': m.object = A
    o.data.materials.clear()
    bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv.active
    roller = []
    for f in bm.faces:
        u = sum(l[uvl].uv.x for l in f.loops) / len(f.loops); v = sum(l[uvl].uv.y for l in f.loops) / len(f.loops)
        r = rol(ag, hucre(u, v), mw @ f.calc_center_median()); roller.append(r)
    sira = sorted(set(roller), key=lambda r: (r != 'body', r))
    if ag == 'ayk_klasik__ayakkabi':
        slot = {'ayk': 'ayk_ust_sp', 'body': 'oy_body'}
        for r in sira: o.data.materials.append(M(slot[r]))
    else:
        for r in sira: o.data.materials.append(M('R_' + r))
    for f, r in zip(bm.faces, roller): f.material_index = sira.index(r)
    bm.to_mesh(o.data); bm.free()
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    if ag == 'ayk_klasik__ayakkabi' or len(sira) == 1:
        parcalar = [(o, None if ag == 'ayk_klasik__ayakkabi' else sira[0])]
    else:
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.separate(type='MATERIAL'); bpy.ops.object.mode_set(mode='OBJECT')
        parcalar = []
        for p in bpy.context.selected_objects:
            mn = p.data.materials[p.data.polygons[0].material_index].name if p.data.polygons else 'R_body'
            parcalar.append((p, mn[2:]))
    for p, r in parcalar:
        key = (ag, r if ag != 'ayk_klasik__ayakkabi' else None)
        ad = AD.get(key, ag + '_' + str(r)); p.name = ad; p.data.name = ad
        # tek malzeme bırak (ayakkabı hariç)
        if ag != 'ayk_klasik__ayakkabi':
            mm = M('oy_body' if r == 'body' else 'sp_boya')
            p.data.materials.clear(); p.data.materials.append(mm)
            for pl in p.data.polygons: pl.material_index = 0
        o2 = p; rt = ORAN.get(ad)
        if rt:
            bpy.ops.object.select_all(action='DESELECT'); o2.select_set(True); bpy.context.view_layer.objects.active = o2
            d = o2.modifiers.new('dec', 'DECIMATE'); d.decimate_type = 'COLLAPSE'; d.ratio = rt; d.use_symmetry = True; d.symmetry_axis = 'X'
            while o2.modifiers[0].name != 'dec': bpy.ops.object.modifier_move_up(modifier='dec')
            bpy.ops.object.modifier_apply(modifier='dec')
        ucgen[ad] = sum(len(pl.vertices) - 2 for pl in o2.data.polygons)
R['ucgen'] = ucgen; R['ucgen_toplam_varsayilan'] = sum(ucgen.values())
# eski saçlar yeni başın dışında kalsın (dinlenme pozu): baş yüzeyine en az PAY uzaklık, içerideyse normal boyunca dışarı
from mathutils.bvhtree import BVHTree
PAY = float(os.environ.get('SAC_PAY', '0.006'))
yuz = bpy.data.objects['sp_yuz__deri']; bpy.context.view_layer.update()
dg = bpy.context.evaluated_depsgraph_get(); ye = yuz.evaluated_get(dg); ym = ye.to_mesh()
vs = [ye.matrix_world @ v.co for v in ym.vertices]; ps = [tuple(p.vertices) for p in ym.polygons]; ye.to_mesh_clear()
bvh = BVHTree.FromPolygons(vs, ps)
itilen = {}
for o in sc.objects:
    if o.type == 'MESH' and o.name.startswith('sac_') and o.name != 'sac_sprint__sac':
        Mw = o.matrix_world; Mi = Mw.inverted(); n = 0
        for v in o.data.vertices:
            w = Mw @ v.co; hit = bvh.find_nearest(w)
            if hit[0] is None: continue
            loc, nor, idx, dist = hit
            ic = (w - loc).dot(nor) < 0
            if ic or dist < PAY:
                v.co = Mi @ (loc + nor * PAY); n += 1
        itilen[o.name] = n
R['sac_itilen_kose'] = itilen
for o in list(sc.objects):
    if o not in oncesi and not (o.type == 'MESH' and o.find_armature() == A): bpy.data.objects.remove(o, do_unlink=True)
A.data.pose_position = 'POSE'
A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
R['nesneler'] = sorted(o.name for o in sc.objects)
bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
    apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
R['boyut'] = os.path.getsize(out)
json.dump(R, open(rap, 'w'), indent=1, ensure_ascii=False); print('BITTI', json.dumps(R, ensure_ascii=False))
