# Gövde içine girme koruması için model başına baş küresi (2026-11-21, yasin: "animasyonlarda karakterin skinlerinin içinden
# geçmesi konusunun çözülmesi"). Ölçüm: maskotlar Tüycük'ün kliplerini taşır (maskot.py), başları ise çok daha büyük: backhand
# drop/over'da raket eli başın arkasına 20–25 cm, backhand geri adımda 14 cm, round-the-head'de 5 cm giriyordu (bpy kareleri,
# kedi 529/843/1193). Oyuncak tiplerinde servis, clear ve round-the-head'de 8–10 cm. Unity PlayerView.GirmeKoru bu küreyle
# ön kolu ve eli başın dışına iter (üst kol omuzdan döner, raket elle gider).
# Küre: idle'ın ilk karesinde baş kemiğine ağırlıklı gövde köşelerine en küçük kareler küresi, yarıçap köşe uzaklıklarının
# ortancası (yüzeye oturur; %90'lık yarıçap yüzü ve çeneyi şişirip servis ve smaçta kolu boşuna itiyordu).
# Çıktı Resources/karakter/carpisma.json: model → bas [x, y, z, r], hepsi L = |baş − boyun| (eklem arası) biriminde; merkez
# eklem çerçevesinde: s = sol köprücük → sağ köprücük (u'ya dik), u = boyun → baş, f = u × s (Blender sağ el kuralı;
# Unity'de sol el koordinatı yüzünden Vector3.Cross(s, u)). Oranlar ölçekten bağımsız; Unity aynı eklemlerden kurar.
#   python3 -I tool/karakter/carpisma_olc.py   (depo kökünden, bpy 5.x + numpy)
import bpy, json, os
import numpy as np
from mathutils import Vector
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter')
# BS_CARP_MODELLER="oyuncak,kedi": yalnız bu modeller ölçülür, diğerleri var olan carpisma.json'dan aynen kalır (2026-12-21).
SEC = [m for m in os.environ.get('BS_CARP_MODELLER', '').split(',') if m]
out = json.load(open(os.path.join(R, 'carpisma.json'))) if SEC else {}
for f in sorted(os.listdir(R)):
    if not f.endswith('.fbx'): continue
    ad = f[:-4]
    if SEC and ad not in SEC: continue
    bpy.ops.wm.read_homefile(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.join(R, f))
    arms = [o for o in bpy.data.objects if o.type == 'ARMATURE']
    if not arms: continue
    arm = arms[0]; P = arm.pose.bones; W = arm.matrix_world
    if not all(n in P for n in ('head', 'neck_01', 'clavicle_l', 'clavicle_r')): continue
    govde = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('__govde')]
    if not govde: continue
    # Sprint (2026-12-21): baş ayrı derili ağda (sp_yuz__deri); baş köşesi en çok olan gövde/deri ağı alınır.
    adaylar = govde + [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('__deri')]
    def _bas(o):
        gn = {g.index: g.name for g in o.vertex_groups}
        return [v.index for v in o.data.vertices if v.groups and gn.get(max((g.weight, g.group) for g in v.groups)[1]) == 'head']
    body = max(adaylar, key=lambda o: len(_bas(o))); hidx = _bas(body)
    sc = bpy.context.scene; sc.frame_set(1); dg = bpy.context.evaluated_depsgraph_get()
    J = lambda n: W @ P[n].head
    hd, nk = J('head'), J('neck_01'); u = hd - nk; L = u.length; u.normalize()
    s = J('clavicle_r') - J('clavicle_l'); s = (s - u * s.dot(u)).normalized(); fw = u.cross(s)
    out[ad] = {}
    if len(hidx) < 20: print(ad, 'baş köşesi yok (baş gövdeyle tek parça), baş küresi atlandı')
    else:
        eo = body.evaluated_get(dg); me = eo.to_mesh()
        A = np.array([list(eo.matrix_world @ me.vertices[i].co) for i in hidx]); eo.to_mesh_clear()
        M = np.c_[2 * A, np.ones(len(A))]; x = np.linalg.lstsq(M, (A ** 2).sum(1), rcond=None)[0]; c = Vector(x[:3]); o = c - hd
        r = float(np.percentile(np.linalg.norm(A - np.array(c), axis=1), 50))
        out[ad]['bas'] = [round(o.dot(s) / L, 3), round(o.dot(u) / L, 3), round(o.dot(fw) / L, 3), round(r / L, 3)]
    # Gövde kesitleri (2026-12-17, yasin: "hareketlerde fizik olarak içten geçmeler var"): sevinçte eller göğüs önünde
    # buluşurken maskotların ve Tüycük'ün geniş gövdesine giriyordu (Tüycük'te alkış/kavuş'ta kollar yumurtanın içinde kayboluyordu).
    # Leğen, spine_01–03 ve boyun eklemlerinin yüksekliğinde birer yatay kesit: bu beş kemiğe ağırlıklı gövde köşeleri
    # (gövde, forma, karın ağları), eklemin iki komşusuna olan yarı uzaklık bandında; kesit elipsi s (yan) ve
    # f (ön) eksenlerinde %2–%98 uçlarının ortası ve yarı genişliği. Çıktı "govde": 5 × [cs, cu, cf, rs, rf], merkez eklemden
    # (s, u, f) çerçevesinde, hepsi L biriminde. Unity PlayerView.GovdeKoru kesitler arasında doğrusal ara değerle kolları dışarı iter.
    KES = ['pelvis', 'spine_01', 'spine_02', 'spine_03', 'neck_01']
    if all(n in P for n in KES):
        V = []; VG = []; SP = []
        for o2 in bpy.data.objects:
            if o2.type != 'MESH' or not any(o2.name.endswith(k) for k in ('__govde', '__forma', '__karin', '__sort')): continue
            g2 = {g.index: g.name for g in o2.vertex_groups}; e2 = o2.evaluated_get(dg); m2 = e2.to_mesh()
            for v in m2.vertices:
                if not v.groups: continue
                gad = g2.get(max((g.weight, g.group) for g in v.groups)[1], '')
                if gad not in KES and gad not in ('thigh_l', 'thigh_r'): continue   # gövde kemikleri (kuyruk, kol, baş dışarıda)
                V.append(list(e2.matrix_world @ v.co)); VG.append(KES.index(gad) if gad in KES else -1); SP.append(o2.name.startswith('sp_tisort'))
            e2.to_mesh_clear()
        V = np.array(V); VG = np.array(VG, dtype=int); SP = np.array(SP, dtype=bool); Sv, Uv, Fv = np.array(s), np.array(u), np.array(fw)
        H = [float(np.dot(np.array(J(n)), Uv)) for n in KES]; vh = V @ Uv; satir = []
        for i, n in enumerate(KES):
            # Bant komşu eklemlere olan uzaklığın %75'i (maskot ağları seyrek: spine_02 bandında sırtta köşe kalmıyordu).
            a = H[i] - .75 * (H[i] - H[i - 1]) if i > 0 else H[0] - .75 * (H[1] - H[0])
            b = H[i] + .75 * (H[i + 1] - H[i]) if i < len(KES) - 1 else H[i] + .75 * (H[i] - H[i - 1])
            # Yalnız bu kemiğe ya da komşusuna ağırlıklı köşeler: kedinin kuyruğu leğene ağırlıklı ama sırtın arkasından spine_02/03
            # yüksekliğine kıvrılıyor, kesiti 3 L geriye şişiriyordu. Oyuncak tiplerinde kalça köşeleri uyluğa ağırlıklı (VG = -1):
            # leğen kesiti onları da alır.
            # Sprint tişörtü (2026-12-22): etek leğene ağırlıklı, karın köşeleri iki kemik uzakta kalıp spine_02 kesitinden düşüyordu
            # (ön yarıçap yarıya iniyordu). Tişörtte kuyruk yok: bandın bütün gövde köşeleri alınır.
            B = V[(vh >= a) & (vh <= b) & ((np.abs(VG - i) <= 1) & (VG >= 0) | ((VG < 0) & (i == 0)) | (SP & (VG >= 0)))] - np.array(J(n))
            if len(B) < 6: print(ad, n, 'kesitinde köşe yok', len(B)); satir = None; break
            xs, zs = B @ Sv, B @ Fv; x0, x1 = np.percentile(xs, [2, 98]); z0, z1 = np.percentile(zs, [2, 98])
            satir += [round(float((x0 + x1) / 2 / L), 3), 0.0, round(float((z0 + z1) / 2 / L), 3), round(float((x1 - x0) / 2 / L), 3), round(float((z1 - z0) / 2 / L), 3)]
        if satir: out[ad]['govde'] = satir
    if not out[ad]: del out[ad]
    print(ad, out.get(ad))
json.dump(out, open(os.path.join(R, 'carpisma.json'), 'w'), indent=1, sort_keys=True)
