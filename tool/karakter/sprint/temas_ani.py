# Temas anı (2026-12-23): python3 -I temas_ani.py <giriş.fbx> <MODEL_clips.json> <Match.cs> <çıktı.fbx> <rapor.json>   (11 model; bitmiş FBX'te çalışır, ~1 dk)
# Smaç, sıçrayarak smaç ve baş arkasından vuruşta raket oyunun gösterdiği temas karesinde tepeyi geçmiş, öne yatmış oluyordu. Sağ kol ve raketin
# zamanı temas çevresinde kaydırılır: topa değerken raket neredeyse dik ve en yukarıda. Eklem açıları aynı yoldan geçer (bilek sınırı değişmez), gövde ve ayak aynı.
# Oyunun temas karesi CLIP_HIT × N DEĞİL: PlayerView.ClipTime fazı (faz·n − ½)/(n − 1) ile zamana çevirir (n = CLIP_N). bilek_yolu.py CLIP_HIT × N kullandı (~½ kare erken).
import sys, os, re, json, math, bpy, numpy as np
from mathutils import Matrix, Vector, Quaternion
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from agkit import DISA_AKTAR
ACI = {'smash': 72., 'jump': 72., 'rth': 78.}   # temasta raketin yatayla açısı (90 = dik, küçük = önde)
GIR, CIK = 11., 11.; KOL = ('upperarm_r', 'lowerarm_r', 'hand_r')
adim = lambda x: (lambda u: u * u * u * (u * (6 * u - 15) + 10))(min(1., max(0., x)))
def tablo(s, ad): i = s.index(ad + ' ='); return {k: float(v) for k, v in re.findall(r'\{"(\w+)",\s*([\d.]+)f?\}', s[i:s.index('};', i)])}
if __name__ == '__main__':
    src, cj, mcs, out, rap = sys.argv[1:6]; s = open(mcs, encoding='utf8').read(); HIT, NN = tablo(s, 'CLIP_HIT'), tablo(s, 'CLIP_N')
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; P = A.pose.bones; pv = bpy.data.objects['raket_pivot']; kafa = bpy.data.objects['raket_kafa__cerceve']; f0, f1 = map(int, A.animation_data.action.frame_range)
    kc = np.array([v.co for v in kafa.data.vertices]); kc = pv.matrix_world.inverted() @ kafa.matrix_world @ Vector((kc.max(0) + kc.min(0)) / 2); gizli = [o for o in sc.objects if o.type == 'MESH']
    for o in gizli: o.hide_viewport = True
    L = {}
    for f in range(f0, f1 + 1): sc.frame_set(f); L[f] = ([P[b].rotation_quaternion.copy() for b in KOL], pv.location.copy(), pv.rotation_euler.to_quaternion())
    def al(x):   # kesirli karede yerel duruş
        a = int(math.floor(x)); u = x - a; p, q = L[a], L[min(a + 1, f1)]; g = lambda m, n: m.slerp(n if m.dot(n) >= 0 else -n, u); return [g(i, j) for i, j in zip(p[0], q[0])], p[1].lerp(q[1], u), g(p[2], q[2])
    def koy(d):
        for b, q in zip(KOL, d[0]): P[b].rotation_quaternion = q
        pv.location = d[1]; pv.rotation_euler = d[2].to_euler(pv.rotation_mode); bpy.context.view_layer.update()
        k, h = pv.matrix_world @ kc, A.matrix_world @ P['hand_r'].head; v = k - h; return math.degrees(math.atan2(v.z, v.y)), k.z * 175   # ön = +Y
    YENI, R = {}, {}
    for c in json.load(open(cj))['clips']:
        ad = c['name']
        if ad not in ACI: continue
        F0, N = c['first'], c['last'] - c['first']; t = (HIT[ad] * NN[ad] - .5) / (NN[ad] - 1) * N; fr = F0 + t; sc.frame_set(int(fr), subframe=fr - int(fr)); once = koy(al(fr)); de = 0.
        dn = [(abs(a - ACI[ad]) + .5 * max(0., once[1] - z) + 4 * x, x) for x in np.arange(0, 2.5, .05) for a, z in [koy(al(fr - x))]]; de = float(min(dn)[1])   # açı hedefe yakın, raket alçalmadan, en az kaydırmayla
        sonra = koy(al(fr - de)); tau = [x - de * (adim((x - (t - GIR)) / GIR) if x < t else 1 - adim((x - t) / min(CIK, N - t))) for x in range(N + 1)]; assert min(np.diff(tau)) > .3, ad
        for i, x in enumerate(tau): YENI[F0 + i] = al(F0 + min(max(x, 0), N))
        R[ad] = dict(kare=round(t, 2), kayma_kare=round(de, 2), aci=[round(once[0]), round(sonra[0])], raket_yuksekligi_cm=[round(once[1]), round(sonra[1])]); print(ad, R[ad], [tuple(round(q) for q in koy(al(fr - x))) for x in (0, .5, 1, 1.5, 2, 2.5)] if os.environ.get('AYR') else '')
    onc = {}
    for f in range(f0, f1 + 1):
        d = YENI.get(f) or L[f]
        for b, q in zip(KOL, d[0]):
            if b in onc and q.dot(onc[b]) < 0: q = -q
            onc[b] = q; P[b].rotation_quaternion = q; P[b].keyframe_insert('rotation_quaternion', frame=f)
        e = d[2].to_euler(pv.rotation_mode, onc['pv']) if 'pv' in onc else d[2].to_euler(pv.rotation_mode); onc['pv'] = e; pv.location = d[1]; pv.rotation_euler = e; pv.keyframe_insert('location', frame=f); pv.keyframe_insert('rotation_euler', frame=f)
    for o in gizli: o.hide_viewport = False
    sc.frame_start, sc.frame_end = f0, f1; bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', os.path.basename(out))
