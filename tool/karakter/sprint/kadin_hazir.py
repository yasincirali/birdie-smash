# Sprint kadın hali için GLB hazırlığı (2026-12-22). Kaynak: yasin'in Birdie_Smash_Female.glb'si ("Bunu da ekleyelim modellerimize").
# Dosyada saç iki parça: üst kısım Sprint saçı (atlas, Sprint_Weave), at kuyruğu ayrı malzeme (Ponytail_Chestnut, düz renk, UV yok).
# Oyunda saç tek parça ve tek malzeme olmalı (sp_boya: gri boya dokusu × seçilen renk), o yüzden at kuyruğu atlasın saç hücresine
# UV'lenir: uzunluk ekseni v'ye, eksen çevresindeki açı u'ya (hücrenin dikey tel çizgileri tutam boyunca akar). Malzeme tekleşir.
#   python3 -I kadin_hazir.py <Birdie_Smash_Female.glb> <cikti.glb>
# Sonra: fbx.py (taban eski erkek FBX, ORAN'da saç yok = sadeleştirme yok) → doku.py (saç hücreleri kestane atlas) → bilek_onar.py.
import bpy, sys, math, numpy as np
from mathutils import Vector
src, out = sys.argv[1:3]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = 30
bpy.ops.import_scene.gltf(filepath=src)
o = bpy.data.objects['BS_Swept_Hair']; me = o.data; uv = me.uv_layers.active.data
at = [p for p in me.polygons if p.material_index == 1]
V = np.array([tuple(o.matrix_world @ me.vertices[i].co) for p in at for i in p.vertices])
c = V.mean(0); q = V - c; w, E = np.linalg.eigh(q.T @ q); ax = E[:, 2]   # uzun eksen
y1 = np.cross(ax, [1, 0, 0]); y1 /= np.linalg.norm(y1); y2 = np.cross(ax, y1)
t = q @ ax; tmin, tmax = t.min(), t.max()
# hücre (2,2): u .667–.750, v (Blender) .250–.333; 0.012 kenar payı
U0, U1, V0, V1 = .679, .738, .262, .321
for p in at:
    for li in p.loop_indices:
        P = np.array(tuple(o.matrix_world @ me.vertices[me.loops[li].vertex_index].co)) - c
        a = (math.atan2(P @ y2, P @ y1) + math.pi) / (2 * math.pi)
        s = (P @ ax - tmin) / (tmax - tmin)
        uv[li].uv = (U0 + (U1 - U0) * a, V0 + (V1 - V0) * s)
    p.material_index = 0
me.materials.pop(index=1)
print('AT_KUYRUGU', len(at), 'poligon; saç toplam', sum(len(p.vertices) - 2 for p in me.polygons), 'üçgen; malzeme', [m.name for m in me.materials])
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', export_animation_mode='ACTIONS', export_yup=True)
print('OK')
