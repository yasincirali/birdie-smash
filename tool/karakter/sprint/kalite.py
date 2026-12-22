# Sprint ağlarını kaliteli yeniden kurar (2026-12-22, yasin TF 289): python3 -I kalite.py <oyuncak.fbx> <sprint.glb> <cikti.fbx> <rapor.json>
# Neden: fbx.py GLB ağını olduğu gibi Decimate'e veriyordu. GLB, UV ve normal dikişlerinde köşeleri ayırır (glTF kuralı); sadeleştirici
# iki kıyıyı ayrı ayrı çöktürünce yaka, omuz dikişi, etek, ayakkabı ve saçta yırtıklar ve testere kenarlar oluştu.
# Şimdi: (1) köşeler kaynaştırılır, normali kırık kenarlar keskin işaretlenir; (2) sadeleştirme kıyı, UV dikişi, keskin kenar ve rol
# sınırındaki köşelere dokunmaz; yüz, kol, bacak, bilek hiç sadeleşmez; (3) normaller tam ağdan aktarılır (eğri gölgesi tam ağınki);
# (4) saç sac_kur.py ile yeniden kurulur. İskelet, klipler, raket, eski saç ve ayakkabılar FBX'ten olduğu gibi kalır.
import sys, json, os, bpy, bmesh, mathutils, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sac_kur
src, glb, out, rap = sys.argv[1:5]
ORAN = json.loads(os.environ.get('ORAN', '{"BS_Face_Sprint":1,"oy_forma":0.65,"BS_Flex_Arms":1,"BS_Flex_Legs":0.8,"oy_govde":0.5,"ayk_klasik":"4","BS_Sprint_Band":1}'))
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; oncesi = set(sc.objects); R = {'once': {}, 'sonra': {}}
ESKI = ('oy_govde__govde', 'sp_yuz__deri', 'sp_kol__deri', 'sp_bacak__deri', 'sp_tisort__forma', 'sp_kolluk__forma', 'sp_sort__sort', 'sp_bacak__sort', 'oy_bant__bant', 'oy_bilek__bilek', 'ayk_klasik__ayakkabi', 'sac_sprint__sac')
def ucgen(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
for ad in ESKI:
    o = bpy.data.objects[ad]; R['once'][ad] = ucgen(o); m = o.data; bpy.data.objects.remove(o, do_unlink=True); bpy.data.meshes.remove(m)
bpy.ops.import_scene.gltf(filepath=glb); yeni = [o for o in sc.objects if o not in oncesi]; B = [o for o in yeni if o.type == 'ARMATURE'][0]
A.data.pose_position = 'REST'; B.data.pose_position = 'REST'; bpy.context.view_layer.update()
def M(ad):
    m = bpy.data.materials.get(ad) or bpy.data.materials.new(ad); return m
def hucre(u, v):
    vg = 1 - v
    if u >= .5 and vg >= .5: return (min(5, int((vg - .5) * 12)), min(5, int((u - .5) * 12)))
    return 'forma' if vg < .5 else 'ten'
WRIST = {(2, 0), (3, 4), (3, 5), (5, 1)}
def rol(ag, h, c):   # fbx.py ile aynı
    x, z = abs(c.x), c.z
    if ag == 'BS_Sprint_Band': return 'bant'
    if ag == 'oy_forma': return 'forma'
    if ag == 'BS_Flex_Arms':
        if h == 'ten': return 'body'
        if h in WRIST or (h == (5, 3) and x > .27): return 'bilek'
        return 'forma' if h in ((5, 0), (5, 3)) else 'body'
    if ag == 'BS_Flex_Legs': return 'sort' if h == (4, 0) or (h == (5, 3) and z > .25) else 'body'
    if ag == 'oy_govde': return 'sort' if h == (4, 0) or (h == (5, 2) and z < .5) else 'body'
    if ag == 'ayk_klasik': return 'ayk' if h in ((3, 0), (3, 1), (4, 1), (4, 2)) else 'body'
    return 'body'
AD = {('BS_Face_Sprint', 'body'): 'sp_yuz__deri', ('BS_Sprint_Band', 'bant'): 'oy_bant__bant', ('oy_forma', 'forma'): 'sp_tisort__forma', ('BS_Flex_Arms', 'body'): 'sp_kol__deri',
      ('BS_Flex_Arms', 'forma'): 'sp_kolluk__forma', ('BS_Flex_Arms', 'bilek'): 'oy_bilek__bilek', ('BS_Flex_Legs', 'body'): 'sp_bacak__deri', ('BS_Flex_Legs', 'sort'): 'sp_bacak__sort',
      ('oy_govde', 'body'): 'oy_govde__govde', ('oy_govde', 'sort'): 'sp_sort__sort'}
def sec(o): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
kaynak = {}
for o in yeni:
    if o.type != 'MESH': continue
    kaynak[o.name.split('.')[0].split('__')[0]] = o
for ag in ('BS_Face_Sprint', 'BS_Sprint_Band', 'oy_forma', 'BS_Flex_Arms', 'BS_Flex_Legs', 'oy_govde', 'ayk_klasik'):
    o = kaynak[ag]; mw = o.matrix_world.copy(); ref = o.copy(); ref.data = o.data.copy(); ref.name = 'ref_' + ag; sc.collection.objects.link(ref); ref.modifiers.clear(); ref.parent = None; ref.matrix_world = mw
    o.parent = A; o.matrix_world = mw
    for m in o.modifiers:
        if m.type == 'ARMATURE': m.object = A
    me = o.data; ln = np.empty(len(me.loops) * 3, np.float32); me.corner_normals.foreach_get('vector', ln); ln = ln.reshape(-1, 3)
    me.materials.clear(); bm = bmesh.new(); bm.from_mesh(me); uvl = bm.loops.layers.uv.active
    nl = bm.loops.layers.float_vector.new('nrm0'); i = 0
    for f in bm.faces:
        for l in f.loops: l[nl] = ln[l.index if l.index >= 0 else i]; i += 1
    # kaynaştır: aynı yerdeki köşeler. Üst üste binen ayrı parçalar (göz, kaş katmanları) ağırlık/konum aynıysa da güvenli: tolerans 1e-6
    n0 = len(bm.verts); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-6)
    dj = [f for f in bm.faces if f.calc_area() < 1e-12]; bmesh.ops.delete(bm, geom=dj, context='FACES_ONLY')
    for f in bm.faces: f.smooth = True
    roller = {}
    for f in bm.faces:
        u = sum(l[uvl].uv.x for l in f.loops) / len(f.loops); v = sum(l[uvl].uv.y for l in f.loops) / len(f.loops)
        roller[f] = rol(ag, hucre(u, v), mw @ f.calc_center_median())
    korun = set(); keskin = 0
    for e in bm.edges:
        fs = e.link_faces; k = len(fs) != 2; s = False
        if len(fs) == 2:
            la = {l.vert: l for l in fs[0].loops}; lb = {l.vert: l for l in fs[1].loops}
            for v in e.verts:
                na, nb = la[v][nl], lb[v][nl]
                if na.dot(nb) < .966: s = True                                        # > 15°: GLB'de kırık normal
                if (la[v][uvl].uv - lb[v][uvl].uv).length > 1e-4: k = True            # UV dikişi
            if roller[fs[0]] != roller[fs[1]]: k = True
        if s: e.smooth = False; keskin += 1
        if k or s: korun.update(e.verts)
    bm.verts.ensure_lookup_table(); bm.verts.index_update(); kor = [v.index for v in korun]
    sira = sorted(set(roller.values()), key=lambda r: (r != 'body', r))
    for f in bm.faces: f.material_index = sira.index(roller[f])
    n1 = len(bm.verts); bm.to_mesh(me); bm.free()
    ayk = ag == 'ayk_klasik'
    for r in sira: me.materials.append(M({'ayk': 'ayk_ust_sp', 'body': 'oy_body'}[r] if ayk else 'R_' + r))
    t0 = ucgen(o); rt = ORAN[ag]
    if isinstance(rt, str):   # ayakkabı: üst üste ince katmanlar (şerit, bağcık, taban). Çökertme katmanları birbirine sokuyordu; yalnız düz yüzler birleşir
        sec(o); d = o.modifiers.new('dec', 'DECIMATE'); d.decimate_type = 'DISSOLVE'; d.angle_limit = np.radians(float(rt)); d.delimit = {'UV', 'SHARP', 'MATERIAL', 'NORMAL'}; t = o.modifiers.new('tri', 'TRIANGULATE')
        for k, x in enumerate(('dec', 'tri')):
            while o.modifiers[k].name != x: bpy.ops.object.modifier_move_up(modifier=x)
        bpy.ops.object.modifier_apply(modifier='dec'); bpy.ops.object.modifier_apply(modifier='tri')
    elif rt < 1:
        g = o.vertex_groups.new(name='_sade'); g.add([v.index for v in me.vertices], 1.0, 'REPLACE'); g.add(kor, 0.0, 'REPLACE')
        sec(o); d = o.modifiers.new('dec', 'DECIMATE'); d.decimate_type = 'COLLAPSE'; d.ratio = rt; d.vertex_group = '_sade'; d.vertex_group_factor = float(os.environ.get('VF', '10'))
        while o.modifiers[0].name != 'dec': bpy.ops.object.modifier_move_up(modifier='dec')
        bpy.ops.object.modifier_apply(modifier='dec'); o.vertex_groups.remove(o.vertex_groups['_sade'])
    # normaller tam ağdan
    sec(o); d = o.modifiers.new('nr', 'DATA_TRANSFER'); d.object = ref; d.use_loop_data = True; d.data_types_loops = {'CUSTOM_NORMAL'}; d.loop_mapping = os.environ.get('ESLE', 'POLYINTERP_LNORPROJ')
    while o.modifiers[0].name != 'nr': bpy.ops.object.modifier_move_up(modifier='nr')
    bpy.ops.object.modifier_apply(modifier='nr')
    if 'nrm0' in o.data.attributes: o.data.attributes.remove(o.data.attributes['nrm0'])
    print(ag, 'kose', n0, '->', n1, 'keskin', keskin, 'korunan', len(kor), 'ucgen', t0, '->', ucgen(o))
    if ayk or len(sira) == 1: parca = [(o, sira[0])]
    else:
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.separate(type='MATERIAL'); bpy.ops.object.mode_set(mode='OBJECT')
        parca = [(p, p.data.materials[p.data.polygons[0].material_index].name[2:]) for p in bpy.context.selected_objects]
    for p, r in parca:
        ad = 'ayk_klasik__ayakkabi' if ayk else AD[(ag, r)]; p.name = ad; p.data.name = ad
        if not ayk:
            p.data.materials.clear(); p.data.materials.append(M('oy_body' if r == 'body' else 'sp_boya'))
            for pl in p.data.polygons: pl.material_index = 0
        R['sonra'][ad] = ucgen(p)
    bpy.data.objects.remove(ref, do_unlink=True)
S = sac_kur.sprint_sac(kaynak['BS_Swept_Hair'], bpy.data.objects['sp_yuz__deri'])
S.vertex_groups.new(name='head').add([v.index for v in S.data.vertices], 1.0, 'REPLACE'); S.parent = A; S.matrix_parent_inverse = A.matrix_world.inverted(); m = S.modifiers.new('Armature', 'ARMATURE'); m.object = A
R['sonra']['sac_sprint__sac'] = ucgen(S)
tut = set(bpy.data.objects[a] for a in ESKI)
for o in list(sc.objects):
    if o not in oncesi and o not in tut: bpy.data.objects.remove(o, do_unlink=True)
A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
R['toplam'] = [sum(R['once'].values()), sum(R['sonra'].values())]; R['nesneler'] = sorted(o.name for o in sc.objects)
bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
    apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
    bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
    bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
R['boyut'] = os.path.getsize(out); json.dump(R, open(rap, 'w'), indent=1, ensure_ascii=False); print('BITTI', json.dumps({k: R[k] for k in ('once', 'sonra', 'toplam', 'boyut')}))
