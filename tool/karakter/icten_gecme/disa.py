# bpy: boşta pozunun (idle, ph .25) iskelet, gövde köşeleri ve raket noktalarını Unity eksenlerinde dışa aktarır.
import bpy, sys, json, os
from mathutils import Vector
f = sys.argv[-2]; out = sys.argv[-1]; ad = os.path.basename(f)[:-4]
clips = json.load(open(f[:-4] + "_clips.json"))
idle = [c for c in clips["clips"] if c["name"] == "idle"][0]
bpy.ops.wm.read_homefile(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
act = [a for a in bpy.data.actions if a.name.startswith(arm.name + "|")]
if act: arm.animation_data_create(); arm.animation_data.action = act[0]
fr = idle["first"] + .25 * (idle["last"] - idle["first"])
sc = bpy.context.scene; sc.frame_set(int(fr), subframe=fr - int(fr)); bpy.context.view_layer.update()
def U(v): return [-v.x, v.z, -v.y]
mw = arm.matrix_world
bones = []
for pb in arm.pose.bones:
    bones.append({"ad": pb.name, "ata": pb.parent.name if pb.parent else None, "bas": U(mw @ pb.head), "uc": U(mw @ pb.tail)})
dg = bpy.context.evaluated_depsgraph_get()
govde = []
for o in bpy.data.objects:
    if o.type != 'MESH' or o.parent != arm: continue
    if not any(o.name.endswith(s) for s in ("__govde", "__forma", "__karin")): continue
    gn = {g.index: g.name for g in o.vertex_groups}
    dom = []
    for v in o.data.vertices:
        best = max(v.groups, key=lambda g: g.weight, default=None)
        dom.append(gn.get(best.group) if best else None)
    oe = o.evaluated_get(dg); me = oe.to_mesh()
    for i, v in enumerate(me.vertices):
        if dom[i] is None: continue
        govde.append([dom[i]] + U(oe.matrix_world @ v.co))
    oe.to_mesh_clear()
raket = []; kafa = None
for o in bpy.data.objects:
    if o.type == 'MESH' and o.name.startswith("raket_") and o.name.split("__")[0] in ("raket_kafa", "raket_sap"):
        if o.name.startswith("raket_kafa"): kafa = U(o.matrix_world.translation)
        oe = o.evaluated_get(dg); me = oe.to_mesh()
        for v in me.vertices: raket.append(U(oe.matrix_world @ v.co))
        oe.to_mesh_clear()
json.dump({"ad": ad, "kemik": bones, "govde": govde, "raket": raket, "kafa": kafa}, open(os.path.join(out, ad + ".json"), "w"))
print(ad, len(bones), len(govde), len(raket), kafa)
