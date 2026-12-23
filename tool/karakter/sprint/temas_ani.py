# Temas anı (2026-12-23): python3 -I temas_ani.py <giriş.fbx> <MODEL_clips.json> <Match.cs> <çıktı.fbx> <rapor.json>   (11 model; bitmiş FBX'te çalışır, ~1 dk)
# Smaç, sıçrayarak smaç ve baş arkasından vuruşta raket oyunun gösterdiği temas karesinde tepeyi geçmiş, öne yatmış oluyordu. Sağ kol ve raketin
# zamanı temastan sonra geciktirilir: topa değerken raket neredeyse dik ve yukarıda, temastan önceki kareler (tekrarda topun tele geldiği an) yerinde. Eklem açıları aynı yoldan geçer (bilek sınırı değişmez), gövde ve ayak aynı.
# Oyunun temas karesi CLIP_HIT × N DEĞİL: PlayerView.ClipTime fazı (faz·n − ½)/(n − 1) ile zamana çevirir (n = CLIP_N; temas_kare.py). Denetim: tool/temas_kapi.py (CI).
import sys, os, json, math, bpy, numpy as np
from scipy.interpolate import PchipInterpolator
from mathutils import Matrix, Vector, Quaternion
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from agkit import DISA_AKTAR; from temas_kare import Temas
ACI = {'smash': 72., 'jump': 72., 'rth': 78., 'bh_arka_smash': 88.}   # temasta raketin yatayla açısı (90 = dik, küçük = önde)
KOL = ('upperarm_r', 'lowerarm_r', 'hand_r')
if __name__ == '__main__':
    src, cj, mcs, out, rap = sys.argv[1:6]; TK = Temas(mcs)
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
    if not os.path.basename(cj).startswith('oyuncak'):   # maskotların sıçrayarak smacında raket temas çevresinde geri dönüyordu: kol smaçınkini izler (gövde ve ayak sıçramanın)
        C = {c['name']: c for c in json.load(open(cj))['clips']}; J, Z = C['jump']['first'], C['smash']['first']; n = C['jump']['last'] - J; g = lambda m, q, u: m.slerp(q if m.dot(q) >= 0 else -q, u); yum = lambda x: (lambda u: u * u * (3 - 2 * u))(min(1., max(0., x)))
        for i in range(n + 1): u = yum((i - 12) / 5) * yum((n - i) / 4); p, q = L[J + i], L[Z + i]; L[J + i] = ([g(x, y, u) for x, y in zip(p[0], q[0])], p[1].lerp(q[1], u), g(p[2], q[2], u))
    else: ACI.update(smash=78., jump=82.)   # gövdelerde raket yana da yatık (sıçrayarak smaçta 55°): 3B dikliği smaç, clear ve drop'unkine yaklaştırır
    YENI, R = {}, {}
    for c in json.load(open(cj))['clips']:
        ad = c['name']
        if ad not in ACI: continue
        F0, N = c['first'], c['last'] - c['first']; t = TK.kare(ad, N); fr = F0 + t; sc.frame_set(int(fr), subframe=fr - int(fr)); once = koy(al(fr)); de = 0.
        if ad == 'bh_arka_smash' and 65 <= once[0] <= 110: continue   # yalnız Uzun'da raket geride kalıyordu
        # oyunda temastan önceki son kare (tö) ile temas karesi (t) art arda görünür: tö'de raket dik ve hafif geride, t'de hafif önde. tö'den önceki kareler değişmez.
        to = TK.once(ad, N); sec = lambda h, a, b: float(min((abs(koy(al(F0 + x))[0] % 360 - h) + 3 * abs(x - (to if h > 90 else t)), x) for x in np.arange(a, b, .05))[1]); geri = ad[:2] == 'bh'
        kr = lambda x: sc.frame_set(int(F0 + x), subframe=F0 + x - int(F0 + x)); kr(to); so = sec(ACI[ad] + 26, to - .6, to + (2.5 if geri else .6)); on0, on = koy(al(F0 + to)), koy(al(F0 + so)); kr(t); st = sec(ACI[ad], so + .3, max(so + .35, t + (2.5 if geri else .01))); sonra = koy(al(F0 + st))
        g = 12. if geri else 3.; tau = [float(x) for x in np.clip(PchipInterpolator([0, to - g, to, t, t + .85, min(t + 11, N - 1), N], [0, to - g, so, st, st + (.85 if geri else .65), min(t + 11, N - 1), N])(np.arange(N + 1)), 0, N)]; assert min(np.diff(tau)) > .1, ad
        for i, x in enumerate(tau): YENI[F0 + i] = al(F0 + x)
        R[ad] = dict(kare=round(t, 2), onceki_kare=to, zaman=[round(to - so, 2), round(t - st, 2)], onceki_aci=[round(on0[0]), round(on[0])], aci=[round(once[0]), round(sonra[0])], raket_yuksekligi_cm=[round(once[1]), round(sonra[1])], tau=[round(x, 3) for x in tau]); print(ad, {k: v for k, v in R[ad].items() if k != 'tau'})
    onc = {}
    for f in range(f0, f1 + 1):
        d = YENI.get(f) or L[f]
        for b, q in zip(KOL, d[0]):
            if b in onc and q.dot(onc[b]) < 0: q = -q
            onc[b] = q; P[b].rotation_quaternion = q; P[b].keyframe_insert('rotation_quaternion', frame=f)
        e = d[2].to_euler(pv.rotation_mode, onc['pv']) if 'pv' in onc else d[2].to_euler(pv.rotation_mode); onc['pv'] = e; pv.location = d[1]; pv.rotation_euler = e; pv.keyframe_insert('location', frame=f); pv.keyframe_insert('rotation_euler', frame=f)
    for o in gizli: o.hide_viewport = False
    sc.frame_start, sc.frame_end = f0, f1; bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); json.dump(R, open(rap, 'w'), indent=1); print('BITTI', os.path.basename(out))
