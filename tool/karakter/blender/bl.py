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
