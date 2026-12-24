# Blender'da (bpy, ekransız) skin modelleme ortakları: sahne, eğriden tutam, yüksek → düşük pişirme, düşük ağı numpy'ye alma.
import bpy, math, numpy as np
def sifirla():
    bpy.ops.wm.read_factory_settings(use_empty=True); s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'CPU'; s.cycles.samples = 48; s.cycles.use_denoising = False; return s
def bagla(o): bpy.context.scene.collection.objects.link(o); return o
def sec(aktif, *obur):
    bpy.context.view_layer.update()
    for o in bpy.context.view_layer.objects: o.select_set(False)
    for o in (aktif,) + obur: o.select_set(True)
    bpy.context.view_layer.objects.active = aktif
def egri(ad, tutamlar, bev, cozunur, profil=None):   # tutamlar: [[(x, y, z, yarıçap, eğim), ...]]; Blender eksenleri (z yukarı)
    c = bpy.data.curves.new(ad, 'CURVE'); c.dimensions = '3D'; c.resolution_u = cozunur; c.bevel_depth = bev; c.use_fill_caps = True; c.twist_mode = 'MINIMUM'; c.twist_smooth = 4
    if profil is not None:
        b = bpy.data.curves.new(ad + '_kesit', 'CURVE'); b.dimensions = '2D'; sp = b.splines.new('POLY'); sp.points.add(len(profil) - 1); [setattr(sp.points[i], 'co', (x, y, 0, 1)) for i, (x, y) in enumerate(profil)]; sp.use_cyclic_u = True; bo = bagla(bpy.data.objects.new(ad + '_kesit', b)); c.bevel_mode = 'OBJECT'; c.bevel_object = bo
    for T in tutamlar:
        s = c.splines.new('BEZIER'); s.bezier_points.add(len(T) - 1); s.radius_interpolation = 'BSPLINE'; s.tilt_interpolation = 'BSPLINE'
        for p, q in zip(s.bezier_points, T): p.co = q[:3]; p.radius = q[3]; p.tilt = q[4] if len(q) > 4 else 0; p.handle_left_type = p.handle_right_type = 'AUTO'
    return bagla(bpy.data.objects.new(ad, c))
def aga(o, ad=None):   # eğriyi/değiştiricileri uygulanmış ağa çevir
    d = bpy.context.evaluated_depsgraph_get(); m = bpy.data.meshes.new_from_object(o.evaluated_get(d)); y = bagla(bpy.data.objects.new(ad or o.name + '_ag', m)); y.matrix_world = o.matrix_world; return y
def uygula(o):
    for m in list(o.modifiers): sec(o); bpy.ops.object.modifier_apply(modifier=m.name)
def yumusat(o): o.data.shade_smooth()
def resim(ad, n, renk=(0, 0, 0, 1), veri=False): i = bpy.data.images.new(ad, n, n, float_buffer=True, is_data=veri); i.generated_color = renk; return i
def malzeme(o, img, govde=None):   # hedef ağ: etkin resim düğümü
    m = bpy.data.materials.new(o.name + '_m'); m.use_nodes = True; n = m.node_tree.nodes.new('ShaderNodeTexImage'); n.image = img; m.node_tree.nodes.active = n; o.data.materials.clear(); o.data.materials.append(m); return n
def renkli(o, oznitelik):   # yüksek ağ: köşe rengi yayan malzeme
    m = bpy.data.materials.new(o.name + '_r'); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); a = t.nodes.new('ShaderNodeVertexColor'); a.layer_name = oznitelik; e = t.nodes.new('ShaderNodeEmission'); c = t.nodes.new('ShaderNodeOutputMaterial'); t.links.new(a.outputs[0], e.inputs[0]); t.links.new(e.outputs[0], c.inputs[0]); o.data.materials.clear(); o.data.materials.append(m)
def pisir(tur, dusuk, yuksek, img, disa, uzak, orn=48):
    d = dusuk.data.materials[0].node_tree.nodes.active; d.image = img; bpy.context.scene.cycles.samples = orn; sec(dusuk, *yuksek); bpy.context.view_layer.objects.active = dusuk
    bpy.ops.object.bake(type=tur, use_selected_to_active=True, cage_extrusion=disa, max_ray_distance=uzak, margin=6, normal_space='TANGENT'); return np.array(img.pixels[:], np.float32).reshape(img.size[1], img.size[0], 4)[::-1]
def numpye(o):
    m = o.data; m.calc_loop_triangles(); V = np.empty(len(m.vertices) * 3, np.float32); m.vertices.foreach_get('co', V); T = np.empty(len(m.loop_triangles) * 3, np.int32); m.loop_triangles.foreach_get('loops', T); L = np.empty(len(m.loops), np.int32); m.loops.foreach_get('vertex_index', L)
    N = np.empty(len(m.loops) * 3, np.float32); m.corner_normals.foreach_get('vector', N); U = np.empty(len(m.loops) * 2, np.float32); m.uv_layers.active.uv.foreach_get('vector', U); V = V.reshape(-1, 3)[L]; N = N.reshape(-1, 3); U = U.reshape(-1, 2)
    k = np.round(np.concatenate([V * 1e4, N * 60, U * 4096], 1)).astype(np.int64); _, i, ters = np.unique(k, axis=0, return_index=True, return_inverse=True); return V[i], N[i], U[i], ters.ravel()[T].reshape(-1, 3)
def yaz(yol, a): from_ = None; import PIL.Image as I; I.fromarray(np.round(np.clip(a, 0, 1) * 255).astype(np.uint8)).save(yol, optimize=True)
def boyali(o, C):   # köşe rengi (n, 3) ata; 'renk' özniteliği EMIT ile pişer
    c = o.data.color_attributes.new('renk', 'FLOAT_COLOR', 'POINT'); c.data.foreach_set('color', np.c_[np.clip(C, 0, 1), np.ones(len(o.data.vertices))].astype(np.float32).ravel()); return o
def koseler(o): V = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', V); return V.reshape(-1, 3).astype(float)
def agyap(ad, V, T, N=None, UV=None, renk=None):
    m = bpy.data.meshes.new(ad); m.from_pydata(np.asarray(V, float).tolist(), [], [list(dict.fromkeys(t)) for t in np.asarray(T).tolist()]); m.update(); m.shade_smooth()
    if UV is not None: l = m.uv_layers.new(name='uv'); L = np.empty(len(m.loops), np.int32); m.loops.foreach_get('vertex_index', L); l.uv.foreach_set('vector', np.asarray(UV, np.float32)[L].ravel())
    if N is not None: m.normals_split_custom_set_from_vertices(np.asarray(N, float).tolist())
    o = bagla(bpy.data.objects.new(ad, m)); return boyali(o, renk) if renk is not None else o
class Firin:   # tek dokuya parça parça pişirme: normal, gölge (AO), renk
    def __init__(s, S, ao_uzak=.2, zemin=(.8, .8, .8)):
        s.S = S; s.n, s.a, s.r = resim('n', S, (.5, .5, 1, 1), True), resim('ao', S, (1, 1, 1, 1), True), resim('r', S, (*zemin, 1), True); w = bpy.data.worlds.new('w'); bpy.context.scene.world = w; w.light_settings.distance = ao_uzak; bpy.context.scene.render.bake.use_clear = False
    def pisir(s, dusuk, yuksek, disa, uzak=None, ao=40):
        gizli = [o for o in bpy.context.scene.collection.objects if o.type == 'MESH' and o not in yuksek and o is not dusuk]; [setattr(o, 'hide_render', True) for o in gizli]; uzak = uzak or disa * 2.5; malzeme(dusuk, s.n)
        pisir('NORMAL', dusuk, yuksek, s.n, disa, uzak, 4); pisir('AO', dusuk, yuksek, s.a, disa, uzak, ao); [renkli(o, 'renk') for o in yuksek]; pisir('EMIT', dusuk, yuksek, s.r, disa, uzak, 4)
    def al(s): f = lambda i: np.array(i.pixels[:], np.float32).reshape(s.S, s.S, 4)[::-1, :, :3]; return f(s.n), f(s.a)[..., 0], f(s.r)
