# Dolap ayakkabısının bilek ağzı ve koncu maskotun bacağına uysun diye bacak kesiti (2026-12-22, yasin: "Evet, geçir").
#   python3 -I bacak_olc.py <karakter klasörü> [model ...]   → Aksesuar.cs BACAK tablosunun satırları
# Dolap ayakkabıları Sprint çorabına göre örülü. Burada idle'ın ilk karesinde (Aksesuar.Ayak'ın ölçtüğü poz) bacağın iki yükseklikteki kesiti
# aynı çerçevede yazılır: y = .45 ve .80 (ayakkabı boyu), her biri için dışa kayma, ileri kayma, yarı en (ayakkabı eni birimi), yarı boy; önce sol, sonra sağ ayak.
import sys, os, math, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
R = sys.argv[1]; MOD = sys.argv[2:] or 'oyuncak hamambocegi hamambocegi_erkek kedi panda robot tavsan tuycuk'.split()
for ad in MOD:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = 30; bpy.ops.import_scene.fbx(filepath=ad if ad.endswith('.fbx') else os.path.join(R, ad + '.fbx'), anim_offset=0.0); import json
    kl = json.load(open(os.path.join(R, os.path.basename(ad).replace('.fbx', '').replace('m_', '') + '_clips.json')))['clips']; bpy.context.scene.frame_set([c for c in kl if c['name'] == 'idle'][0]['first']); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    def al(o): e = o.evaluated_get(dg); m = e.to_mesh(); v = np.array([(e.matrix_world @ q.co)[:] for q in m.vertices]); e.to_mesh_clear(); return v
    v = al(bpy.data.objects['ayk_klasik__ayakkabi']); cx = v.mean(0); en = None; sat = []
    aday = []
    for o in bpy.data.objects:
        if o.type != 'MESH' or not o.name.endswith(('__govde', '__forma', '__deri')): continue
        ix = {g.index for g in o.vertex_groups if g.name.startswith(('calf_', 'foot_'))}; w = np.array([sum(g.weight for g in q.groups if g.group in ix) for q in o.data.vertices]); aday.append((int((w > .5).sum()), o, w))
    _, o, w = max(aday, key=lambda t: t[0]); q = al(o); kn = [[] for _ in q]; ata = list(range(len(q)))
    def kok(i):
        while ata[i] != i: ata[i] = ata[ata[i]]; i = ata[i]
        return i
    for e in o.data.edges:
        a, b = e.vertices
        if w[a] > .3 and w[b] > .3: ata[kok(a)] = kok(b)
    K = np.array([kok(i) for i in range(len(q))]); say = np.bincount(K[w > .5], minlength=len(q)); tut = (w > .3) & np.isin(K, np.nonzero(say > .5 * say.max())[0]) | False; KE = np.array([e.vertices[:] for e in o.data.edges]); KE = KE[tut[KE].all(1)]; il, sag, up = np.array([0, 1., 0]), np.array([1., 0, 0]), np.array([0, 0, 1.]); S = []
    for sg in (-1, 1):
        d = v - cx; d = d[d @ sag * sg > 0]; a, b = d @ il, d @ sag; a0, b0 = a - a.mean(), b - b.mean(); th = .5 * math.atan2(2 * (a0 * b0).sum(), (a0 ** 2).sum() - (b0 ** 2).sum()); f = il * math.cos(th) + sag * math.sin(th); l = np.cross(f, up); fa, la = d @ f, d @ l; L, W = np.ptp(fa), np.ptp(la); O = cx + f * (fa.min() + fa.max()) / 2 + l * (la.min() + la.max()) / 2; O[2] = v[:, 2].min()
        E = KE[(q[KE].mean(1) - cx) @ sag * sg > 0]; A, B = q[E[:, 0]] - O, q[E[:, 1]] - O; r = []
        for h in (.45, .80):   # yatay düzlemin bacak ağını kestiği noktalar
            ya, yb = A[:, 2] / L - h, B[:, 2] / L - h; k = ya * yb < 0; t = (ya / (ya - yb))[k][:, None]; p = A[k] + (B[k] - A[k]) * t; x, z = p @ l / W, p @ f / L; r += [sg * (x.min() + x.max()) / 2, (z.min() + z.max()) / 2, np.ptp(x) / 2, np.ptp(z) / 2]
        S.append(r)
    print('BACAK { "%s", new[] { %s } },' % (os.path.basename(ad).replace('.fbx', '').replace('m_', ''), ',  '.join(', '.join('%.3ff' % x for x in r) for r in S)))
