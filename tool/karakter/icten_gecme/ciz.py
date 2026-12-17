# bpy: harness pozunu (model uzayında Unity eksenleri, boşta pozuna göre dönüş) FBX'e uygular, iki açıdan çizer.
import bpy, sys, os, math
from mathutils import Matrix, Vector, Quaternion
fbx, poz, out = sys.argv[-3], sys.argv[-2], sys.argv[-1]
import json
clips = json.load(open(fbx[:-4] + "_clips.json")); idle = [c for c in clips["clips"] if c["name"] == "idle"][0]
bpy.ops.wm.read_homefile(use_empty=True); bpy.ops.import_scene.fbx(filepath=fbx)
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
act = [a for a in bpy.data.actions if a.name.startswith(arm.name + "|")]
fr = idle["first"] + .25 * (idle["last"] - idle["first"])
sc = bpy.context.scene; sc.frame_set(int(fr), subframe=fr - int(fr)); bpy.context.view_layer.update()
idleM = {pb.name: pb.matrix.copy() for pb in arm.pose.bones}
arm.animation_data.action = None
M = Matrix(((1,0,0),(0,0,1),(0,1,0)))   # Unity(harness) <-> Blender (y,z takası)
veri = {}
for l in open(poz):
    p = l.split(); veri[p[0]] = (Vector([float(x) for x in p[1:4]]), Quaternion((float(p[7]), float(p[4]), float(p[5]), float(p[6]))))
def sira(b, L):
    L.append(b); [sira(c, L) for c in b.children]
L = []; [sira(b, L) for b in arm.pose.bones if b.parent is None]
for pb in L:
    if pb.name not in veri: continue
    pu, qu = veri[pb.name]; R = M @ qu.to_matrix() @ M; p = M @ pu
    rot = R @ idleM[pb.name].to_3x3()
    m = rot.to_4x4(); m.translation = p
    pb.matrix = m; bpy.context.view_layer.update()
# sahne
for o in bpy.data.objects:
    if o.type == 'MESH' and (o.name.startswith("ayk_") and "klasik" not in o.name or o.name.startswith("sac_") or "isaret" in o.name or o.name.startswith("Cone") or o.name.startswith("Sphere")): o.hide_render = True
sc.render.engine = 'CYCLES'; sc.cycles.samples = 8; sc.cycles.device = 'CPU'; sc.cycles.use_denoising = False; sc.render.resolution_x = 420; sc.render.resolution_y = 560
def mat(ad, c):
    m = bpy.data.materials.new(ad); m.use_nodes = True; m.node_tree.nodes["Principled BSDF"].inputs[0].default_value = c; return m
mr, mg = mat("r", (1, .35, .1, 1)), mat("g", (.6, .75, 1, 1))
for o in bpy.data.objects:
    if o.type == 'MESH': o.data.materials.clear(); o.data.materials.append(mr if o.name.startswith("raket") else mg)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN')); sc.collection.objects.link(sun); sun.rotation_euler = (.6, .2, .4); sun.data.energy = 3
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = 'ORTHO'; cam.data.ortho_scale = float(os.environ.get('OS', '1.5'))
hedef = Vector((0, 0, float(os.environ.get('HZ', '.6'))))
for ad, az, el in (("on", 0, 8), ("yan", 90, 8), ("capraz", -50, 30)):
    a = math.radians(az); e = math.radians(el); d = 4
    pos = hedef + Vector((math.sin(a) * math.cos(e) * d, math.cos(a) * math.cos(e) * d, math.sin(e) * d))
    cam.location = pos; cam.rotation_euler = (hedef - pos).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = out + "_" + ad + ".png"; bpy.ops.render.render(write_still=True)
