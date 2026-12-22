# Maskotların ve Tüycük'ün beş ayakkabısı yeni kalıba (2026-12-22, yasin: "Evet, geçir").
#   python3 -I maskot_ayk.py <giris.fbx> <MASKOT_govde.png> <cikis.fbx> <rapor.json>
# Kalıp Sprint'inkiyle aynı (../ayakkabi.py, ekipman_ayk.py); bilek ağzı maskotun kendi bacağına göre açılır. Ad, malzeme yuvaları (ayk_ust
# boyanır, oy_body atlas), taban izi ve yüksekliği, ayak bileği dönüşü ve gövde değişmez. Klasik ayakkabının izi dolap ayakkabılarının
# çerçevesidir (Aksesuar.Ayak): rapordaki `cerceve` farkı bu yüzden yazılır.
import sys, os, json, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
import ekipman_ayk as EK
AY = EK.AY
if __name__ == '__main__':
    src, png, out, rap = sys.argv[1:5]; bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; A.data.pose_position = 'REST'; bpy.context.view_layer.update(); KEM = [b.name for b in A.data.bones]; O = {o.name: o for o in sc.objects}
    im = bpy.data.images.load(png); w, h = im.size; at = (np.array(im.pixels[:]).reshape(h, w, 4)[::-1, :, :3] * 255).round(); ic = [KEM.index(b + s) for b in ('calf_', 'foot_') for s in 'lr']
    aday = [(n, Ag.oku(o, KEM)) for n, o in O.items() if o.type == 'MESH' and n.endswith(('__govde', '__forma'))]; n0, bk = max(aday, key=lambda x: ((x[1].W[:, ic].sum(1) > .5) & (x[1].V[:, 2] < .15)).sum()); k = bk.W[:, ic].sum(1) > .5; bk.sil(~k[bk.T].all(1)); en = max(bk.parcalar(), key=lambda p: np.ptp(bk.V[p, 2])); boylar = [p for p in bk.parcalar() if len(p) > .5 * len(en)]; m = np.zeros(len(bk.V), bool); m[np.concatenate(boylar)] = True; bk.sil(~m[bk.T].all(1))   # diken gibi ekler ölçüye girmez
    kl = Ag.oku(O['ayk_klasik__ayakkabi'], KEM); C0 = EK.cerceve(kl.V); r = []; kay = {}; z0 = kl.V[:, 2].min()
    for sg, O_, l, up, f, W, L in C0:   # bacağın ağız yüksekliğindeki yarıçapı, ayakkabı boyu biriminde
        q = bk.V[(bk.V[:, 0] * (np.sign(O_[0])) > 0) & (np.abs(bk.V[:, 2] - (z0 + .46 * L)) < .022)]; d = (q - O_); x, y = d @ l / (W / AY.EN), d @ f / L; r.append((np.ptp(x) / 2, np.ptp(y) / 2)); kay[sg] = ((x.max() + x.min()) / 2, (y.max() + y.min()) / 2 - AY.BILEK_Z)
    rx, rz = np.max(r, 0); sx = sz = 1.
    for _ in range(4):
        EK.BIL = (max(.70, (rx + .016) / sx / .180), max(.70, (rz + .020) / sz / .200)); AY.CORAP_R = min(rx / sx, rz / sz); T = EK.Top(); EK.klasik(T); P = np.array([p for _, q, _ in T.t for p in q]); sx, sz = max(1., AY.EN / np.ptp(P[:, 0])), 1 / np.ptp(P[:, 2])
    EK.OL = (sx, sz); EK.KAY = {k: (a / sx, b / sz) for k, (a, b) in kay.items()}
    R = dict(bacak=n0, olcek=[round(float(sx), 3), round(float(sz), 3)], kay={k: [round(float(q), 3) for q in v] for k, v in kay.items()}, yaricap=[round(float(v), 3) for v in (rx, rz)], bil=[round(float(v), 2) for v in EK.BIL], ucgen=EK.kur(O, KEM, at, dict(klasik=EK.klasik, **EK.TUR), bk)); C1 = EK.cerceve(Ag.oku(O['ayk_klasik__ayakkabi'], KEM).V)
    R['cerceve'] = [[round(float(np.abs(a[1] - b[1]).max()), 4), round(float(np.degrees(np.arccos(min(1, a[4] @ b[4])))), 2), round(b[5] / a[5], 3), round(b[6] / a[6], 3)] for a, b in zip(C0, C1)]
    A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1]); bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', json.dumps(R))
