# Sprint III → Unity (2026-12-22, yasin kartta "Yeni tip olarak ekle" seçti). Çalıştırma:
#   python3 tool/karakter/sprint3_unity.py -- <Sprint_III.glb> [çıktı klasörü = Resources/karakter]
# Üretir: oyuncak_sprint.fbx, oyuncak_sprint_kadin.fbx, _clips.json, _govde.png, oyuncak_sprint_kit.bytes ve aks/s3_*.bytes.
# Kararlar:
#  · Klip yok. Sprint III'ün iskeleti oyuncak.fbx ile birebir (53 kemik, dinlenme pozu farkı 0): _clips.json klipKaynak "oyuncak"
#    der, PlayerView.KlipleriBagla klipleri oradan bağlar (maskotlarla aynı yol). Tip başına ~3 MB eğri tekrarlanmaz.
#  · Kök, raket, servis topu ve işaretler oyuncak.fbx'ten gelir; yalnız gövde ağları değişir. Böylece klip yolları kendiliğinden tutar.
#  · Ağlar seyreltilir (43 bin üçgen → ~19 bin): mobilde iki figür + portre aynı anda deri hesabı yapıyor. Atlasın düz renk hücreleri
#    yüzey başına kimlikle taşınır ve seyreltmeden sonra UV hücre ortasına yazılır, yoksa komşu hücrenin rengi sızar.
#  · Tek atlas oyunun etiket boyamasına göre bölünür: forma, şort, bileklik, kaş (saç rengi), ayakkabı sayası ayrı parça; kalanı 512×256
#    gövde atlası (sol yarı ten, sağ yarı 6×6 hücre). Atlas küçük: ten rengi seçilince çalışırken piksel piksel boyanıyor.
#  · Eski 16 saç biçimi de bu başa oturtulur (baştan uzaklık korunur): Dolap'taki her saç her tipte görünür, ayrı kural yok.
#  · Yeni saçlar FBX'e değil, bir kez aks/*.bytes'a yazılır (BSA2: tek malzeme, tek yüzlü, yumuşak normal); kafa bandı saçla gelir.
import json, math, os, struct, sys
import bpy, bmesh
import numpy as np
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sprint3 as M, sprint3_sac as S
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter')

# hedef parça → seyreltme oranı
ORAN = {'govde': .46, 'yuz': .72, 'el': .50, 'uzuv': .55, 'ince': 1., 'sort': .34, 'forma': .36, 'bilek': 1., 'bant': 1., 'kas': 1., 'ayk': .40}
def hedef(ob, c):
    """(kaynak ağ, atlas hücresi) → parça. Hücre (sütun, satır); 'D' ten bölgesi, 'F' forma baskısı."""
    if ob == 'BS_Sprint_Band': return 'bant'
    if ob.startswith('ayk_'): return 'ayk'
    if ob == 'oy_forma__forma': return 'forma' if c[0] == 'F' else 'govde'
    if ob == 'BS_Face_Sprint': return 'kas' if c == (3, 2) else 'yuz'
    if ob == 'BS_Flex_Arms': return 'forma' if c == (0, 5) else 'bilek' if c in ((0, 2), (4, 3), (5, 3)) else 'uzuv' if c[0] == 'D' else 'ince'
    if c == (0, 4): return 'sort'
    if ob == 'BS_Flex_Legs': return 'uzuv' if c[0] == 'D' else 'ince'   # çorap ve halkaları deriden 1-2 mm yüksekte: seyrelirse altından ten çıkıyor
    return 'el' if c == (5, 5) else 'govde'

def hucre(uv):
    u, v = uv
    if v >= .5: return ('F', int(u >= .5))
    return ('D', 0) if u < .5 else (min(5, int((u - .5) * 12)), min(5, int((.5 - v) * 12)))
def hucre_orta(c): return (.5 + (c[0] + .5) / 12, 1 - (c[1] + .5) / 6)   # yeni atlasta (alt yarı tam yüksekliğe gerildi)

def parcala(kaynaklar):
    """Kaynak ağları tek bmesh'te hedef parçalara böler, kaynaklar, seyreltir. Dönüş: ad → (nesne, yüzey hücreleri)."""
    grup = {}; hm = lambda c: bpy.data.materials.get('hc_%s_%s' % c) or bpy.data.materials.new('hc_%s_%s' % c)   # hücre kimliği malzeme yuvasında taşınır (birleştirme ve seyreltme korur)
    for ob in kaynaklar:
        me = ob.data; uv = me.uv_layers[0].data
        for p in me.polygons:
            n = len(p.loop_indices); c = hucre((sum(uv[l].uv[0] for l in p.loop_indices) / n, sum(uv[l].uv[1] for l in p.loop_indices) / n))
            grup.setdefault(hedef(ob.name, c), {}).setdefault(ob, {})[p.index] = c
    out = {}
    for ad, d in grup.items():
        obs = []; hucreler = sorted({c for f in d.values() for c in f.values()}, key=str)
        for ob, f in d.items():
            me = ob.data.copy(); o = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(o); o.matrix_world = ob.matrix_world.copy()
            for g in ob.vertex_groups: o.vertex_groups.new(name=g.name)
            me.materials.clear()
            for c in hucreler: me.materials.append(hm(c))
            for p in me.polygons: p.material_index = hucreler.index(f[p.index]) if p.index in f else 999
            bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[x for x in bm.faces if x.material_index >= 999], context='FACES'); bm.to_mesh(me); bm.free()
            obs.append(o)
        bpy.ops.object.select_all(action='DESELECT')
        for o in obs: o.select_set(True)
        bpy.context.view_layer.objects.active = obs[0]
        if len(obs) > 1: bpy.ops.object.join()
        o = bpy.context.view_layer.objects.active; me = o.data; me.transform(o.matrix_world); o.matrix_world = Matrix()
        if me.has_custom_normals: bpy.ops.mesh.customdata_custom_splitnormals_clear()
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-5); bm.to_mesh(me); bm.free()
        if ORAN[ad] < 1:
            m = o.modifiers.new('seyrelt', 'DECIMATE'); m.ratio = ORAN[ad]; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier=m.name)
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces)
        kucuk = [f for f in bm.faces if f.calc_area() < 1e-9]; bmesh.ops.delete(bm, geom=kucuk, context='FACES'); bm.to_mesh(me); bm.free()
        me.shade_smooth(); ad_c = {'hc_%s_%s' % c: c for c in hucreler}; yuva = [ad_c[m.name] for m in me.materials]; out[ad] = (o, [yuva[p.material_index] for p in me.polygons])
    return out

def uv_yaz(o, huc):
    """Eski atlas → yeni atlas: ten bölgesi yerinde (v iki katı), düz hücreler hücre ortasına."""
    uv = o.data.uv_layers[0].data
    for p, c in zip(o.data.polygons, huc):
        for l in p.loop_indices:
            u, v = uv[l].uv
            if c[0] == 'D': uv[l].uv = (min(max(u, .004), .494), min(max(v * 2, .008), .992))
            elif c[0] == 'F': uv[l].uv = (min(max(u, .5 * c[1] + .003), .5 * c[1] + .497), min(max((v - .5) * 2, .004), .996))
            else: uv[l].uv = hucre_orta(c)

def malz(ad, renk=(.8, .8, .8)):
    m = bpy.data.materials.get(ad) or bpy.data.materials.new(ad); m.use_nodes = True
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (*renk, 1); return m
def tek_malz(o, m): o.data.materials.clear(); o.data.materials.append(m); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons))
def birlestir(ad, obs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    if len(obs) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = o.data.name = ad; return o

def atlas_px():
    im = next(i for i in bpy.data.images if 'BaseColor' in i.name); W, H = im.size; a = np.empty(W * H * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(H, W, 4)[:, :, :3]
def kucult(a, w, h): H, W, k = a.shape; return a.reshape(h, H // h, w, W // w, k).mean((1, 3))
def png(a, yol):
    h, w, _ = a.shape; im = bpy.data.images.new('cikti', w, h); im.pixels.foreach_set(np.dstack([a, np.ones((h, w), np.float32)]).astype(np.float32).ravel()); im.filepath_raw = yol; im.file_format = 'PNG'; im.save(); bpy.data.images.remove(im)

def govde_atlas(a, ek, yol):
    """Alt yarı → 512×256. Hücreler ortalama renkle düz boyanır; ek: hücre → renk (eski ayakkabıların taban renkleri boş satıra)."""
    H, W, _ = a.shape; y = kucult(a[:H // 2], 512, 256); v = y.copy()
    for c in range(6):
        for r in range(6):
            x0, x1 = 256 + round(c * 256 / 6), 256 + round((c + 1) * 256 / 6); y0, y1 = 256 - round((r + 1) * 256 / 6), 256 - round(r * 256 / 6)
            v[y0:y1, x0:x1] = ek.get((c, r), y[y0 + 6:y1 - 6, x0 + 6:x1 - 6].mean((0, 1)))
    png(v, yol)

def kit_bytes(a, yol):
    """Forma baskısı takım rengine göre çalışırken boyanır (PlayerView/SprintKit): piksel başına gölge, altın şerit, krem işaret payı."""
    H, W, _ = a.shape; f = kucult(a[H // 2:], 512, 256); r, g, b = f[..., 0], f[..., 1], f[..., 2]
    krem = np.clip((np.minimum(g, b) - .45) / .35, 0, 1); altin = np.clip((g - .22) / .32, 0, 1) * (1 - krem)
    golge = np.clip(f.max(2) / .80, 0, 1.25) / 1.25
    ort = golge[(krem < .05) & (altin < .05)]; print('kit', 'gölge ortanca', round(float(np.median(ort)) * 1.25, 2), 'altın', round(float(altin.mean()), 3), 'krem', round(float(krem.mean()), 3))
    with open(yol, 'wb') as d: d.write(struct.pack('<HH', 512, 256)); d.write((np.dstack([golge, altin, krem]) * 255).round().astype(np.uint8).tobytes())

class Bas:
    """Bir başın yön → deri uzaklığı (Kafa.deri ile aynı fikir, iki baş için ortak merkez)."""
    def __init__(s, v, f): s.b = BVHTree.FromPolygons(v, f); s.o = {}
    def r(s, d):
        k = tuple(round(x, 2) for x in d)
        if k not in s.o:
            q = []
            for e in ((0, 0, 0), (0, 0, .09), (0, 0, -.09), (.09, 0, 0), (-.09, 0, 0), (0, .09, 0), (0, -.09, 0)):
                u = (d + Vector(e)).normalized(); h = s.b.ray_cast(S.C + u * .5, -u, .5)
                if h[0]: q.append((h[0] - S.C).length)
            s.o[k] = float(np.median(q)) if q else .11
        return s.o[k]
def eski_sac_oturt(o, eski, yeni):
    """Saç köşesinin deriden uzaklığı aynı kalır, deri yeni başınki olur. Boynun altına sarkan parça ense hizasının farkıyla kayar."""
    for v in o.data.vertices:
        d = v.co - S.C; L = d.length
        if L < 1e-5: continue
        u = d / L; e = Vector((u.x, u.y, max(u.z, -.25))).normalized(); v.co = S.C + u * (L + yeni.r(e) - eski.r(e) + .002)

ROL = {'koyu': 1, 'orta': 2, 'acik': 3, 'bant': 4, 'bant_acik': 5}   # 0 = sabit renk (Aksesuar.PaletBoya)
HUCRE_ROL = {S.KOYU: 'koyu', S.ORTA: 'orta', S.ACIK: 'acik', (0, 2): 'bant', (2, 5): 'bant', (4, 3): 'bant_acik', (5, 3): 'bant_acik'}
PALET = {'koyu': (0x3f, 0x29, 0x19), 'orta': (0x5a, 0x3a, 0x24), 'acik': (0x7a, 0x52, 0x36), 'bant': (0x0b, 0x6a, 0xc0), 'bant_acik': (0x2f, 0xbe, 0xe8)}
def birim_bas(yol):
    """Bir tipin başı, kendi birim çerçevesinde (Aksesuar.Kur ile aynı): yön → yarıçap için ağ."""
    once = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=yol + '.fbx', automatic_bone_orientation=False); y = [o for o in bpy.data.objects if o not in once]
    n = {o.name.split('.')[0]: o for o in y}; ao = next(o for o in y if o.type == 'ARMATURE'); g = n['oy_govde__govde']; gi = {q.index: q.name for q in g.vertex_groups}
    T = cerceve(ao, [n[k].matrix_world @ n[k].data.vertices[0].co for k in ('bas__isaret', 'goz__isaret')], json.load(open(yol + '_clips.json'))['bant'])
    bk = {v.index for v in g.data.vertices if any(gi[q.group] == 'head' and q.weight > .5 for q in v.groups)}
    b = BVHTree.FromPolygons([T @ (g.matrix_world @ v.co) for v in g.data.vertices], [list(q.vertices) for q in g.data.polygons if all(i in bk for i in q.vertices)])
    for o in y: bpy.data.objects.remove(o)
    return b

class Genlet:
    """Saçlar Sprint başında kuruldu; atlet ve kadın başı aynı birim çerçevede arkada ve alında birkaç % daha geniş, deri saçın arasından
    çıkıyordu (2026-12-22 önizleme). Saç, yönüne göre üç başın en genişini örtecek kadar dışa ölçeklenir; ensede (y < −.75) dokunulmaz."""
    def __init__(s, ana, diger): s.a, s.d, s.o = ana, diger, {}
    def olcu(s, d):
        k = tuple(round(x * 12) / 12 for x in d)
        if k not in s.o:
            q = []
            for e in ((0, 0, 0), (0, 0, .14), (0, 0, -.14), (.14, 0, 0), (-.14, 0, 0), (0, .14, 0), (0, -.14, 0)):
                u = (Vector(k) + Vector(e)).normalized(); R = [h[0].length if (h := b.ray_cast(u * 3, -u, 3))[0] else 0 for b in (s.a, *s.d)]
                if R[0] > 0: q.append(max(1., 1.02 * max(R[1:]) / R[0]))
            s.o[k] = (max(q) + sum(q) / len(q)) / 2 if q else 1.
        return s.o[k]
    def __call__(s, p):
        u = p.normalized(); return p * (1 + (min(s.olcu(u), 1.12) - 1) * min(1, max(0, (p.y + .75) / .4)))

def aks_yaz(obs, T, yol, gen=lambda p: p):
    """BSA2: konum int16 (1/4096), normal int8, palet sırası; renkler rol baytıyla; tek yüzlü. T: dinlenme pozu → birim baş çerçevesi."""
    rol = list(PALET); P, N, K, F, ix = [], [], [], [], {}; Tn = T.to_3x3().inverted().transposed()
    for o in obs:
        me = o.data; uv = me.uv_layers[0].data; me.calc_loop_triangles(); W = o.matrix_world; cn = me.corner_normals
        for t in me.loop_triangles:
            c = hucre([sum(uv[l].uv[i] for l in t.loops) / 3 for i in (0, 1)]); k = rol.index(HUCRE_ROL[c]); q = []
            for l in t.loops:
                p = gen(T @ (W @ me.vertices[me.loops[l].vertex_index].co)); n = (Tn @ cn[l].vector).normalized()
                a = (*(int(round(x * 4096)) for x in p), *(int(round(x * 127)) for x in n), k)
                if a not in ix: ix[a] = len(P); P.append(a[:3]); N.append(a[3:6]); K.append(k)
                q.append(ix[a])
            # Çerçeve sağ/yukarı/ön = sol elli (Unity): köşe sırası ters yazılır, yoksa dış yüz elenir ve saçın içi görünür (r473, 2026-12-22)
            if len(set(q)) == 3: F.append(q[::-1])
    assert len(P) < 65535
    v = np.array(P) / 4096; f = np.array(F); assert np.einsum('ij,ij->', v[f[:, 0]], np.cross(v[f[:, 1]], v[f[:, 2]])) > 0, 'yüz yönü ters: Unity saçın içini çizer'
    with open(yol, 'wb') as f:
        f.write(b'BSA2' + struct.pack('<BH', 0, len(P)))
        for p, n, k in zip(P, N, K): f.write(struct.pack('<3h3bB', *p, *n, k))
        f.write(struct.pack('<B', len(rol)))
        for r in rol: f.write(bytes((*PALET[r], ROL[r])))
        f.write(struct.pack('<H', len(F)))
        for q in F: f.write(struct.pack('<3H', *q))
    y = [p[1] / 4096 for p in P]; print('aks', os.path.basename(yol), 'üçgen', len(F), 'köşe', len(P), 'kb', os.path.getsize(yol) // 1024, 'y', round(min(y), 2), round(max(y), 2))

def cerceve(ao, isaret, bant):
    """Unity'nin baş çerçevesi (PlayerView.Calibrate + Aksesuar.Kur): boşta ilk karede yukarı = ayak ortası → baş kemiği (model ona
    göre dikleştirilir), ileri = bas → goz işareti. Dönüş: dinlenme pozundaki nokta → birim baş (x sağ, y yukarı, z ön)."""
    sc = bpy.context.scene; ao.data.pose_position = 'POSE'; sc.frame_set(1); bpy.context.view_layer.update(); W = ao.matrix_world; pb = ao.pose.bones
    J = lambda n: W @ pb[n].head
    up = J('head') - (J('foot_l') + J('foot_r')) / 2; ri = J('upperarm_r') - J('upperarm_l'); fw = up.cross(ri).normalized(); up.normalize()
    bas, goz = isaret; il = goz - bas; il -= up * il.dot(up); il.normalize(); sag = il.cross(up); r = bant['r']; s = (goz - bas).length / .2
    c = bas + up * bant['dz'] * s + il * bant['df'] * s + il * r * (bant['on'] - bant['arka']) * .5
    L = Matrix((sag, up, il)); Q = Matrix.Diagonal(Vector((1 / (r * bant['yan']), 1 / (r * bant['ust']), 1 / (r * (bant['on'] + bant['arka']) * .5)))) @ L
    poz = W @ pb['head'].matrix @ ao.data.bones['head'].matrix_local.inverted() @ W.inverted()
    print('çerçeve eğimi', round(math.degrees(up.angle(Vector((0, 0, 1)))), 1), '° · ileri-gövde farkı', round(math.degrees(fw.angle(il)), 1), '°')
    ao.data.pose_position = 'REST'; bpy.context.view_layer.update()
    return Matrix.Translation(-(Q @ c)) @ Q.to_4x4() @ poz

# Şapka ve eski hazır saçların bu başa oturması: Oyuncak'ın bant ölçüsü × (Sprint başı / Oyuncak başı), bant hizasında ölçüldü.
# ust/arka: "kisa" saç birim başta Oyuncak'taki yerine gelsin (tepe .99, arka −1,05); ilk ölçüde şapkayı deliyordu (r473, 2026-12-22).
BANT = {'dz': .0225, 'df': -.0059, 'r': .1270, 'yan': 1.02, 'ust': 1.175, 'on': 1.215, 'arka': 1.279}
TIPLER = {'sprint': dict(kadin=False, sac='s3_savruk', sacRenk='#1b2540', boy=1.), 'sprint_kadin': dict(kadin=True, sac='s3_atkuyrugu', sacRenk='#4a2a1b', boy=1.)}

def uret(src, out, tip):
    P = TIPLER[tip]; ad = 'oyuncak_' + tip; D = M.ac(src); saclar = M.hazirla(P['kadin']); isk = D['oy_isk']; isk.data.pose_position = 'REST'; bpy.context.view_layer.update()
    a = atlas_px(); yuz = D['BS_Face_Sprint']
    yeni_bas = Bas([yuz.matrix_world @ v.co for v in yuz.data.vertices], [list(p.vertices) for p in yuz.data.polygons])
    bant = D['BS_Sprint_Band']; kaynak = [D[n] for n in ('oy_govde__govde', 'oy_forma__forma', 'BS_Flex_Arms', 'BS_Flex_Legs', 'BS_Face_Sprint', 'BS_Sprint_Band', 'ayk_klasik__ayakkabi')]
    savruk = D['BS_Swept_Hair']; parca = parcala(kaynak)
    once = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(R, 'oyuncak.fbx'), automatic_bone_orientation=False)
    yeni = {o.name.split('.')[0]: o for o in bpy.data.objects if o not in once}; ao = next(o for o in yeni.values() if o.type == 'ARMATURE'); kok = ao.parent
    isaret = [yeni[n].matrix_world @ yeni[n].data.vertices[0].co for n in ('bas__isaret', 'goz__isaret')]; T = cerceve(ao, isaret, BANT)
    # yeni saçlar: kendi başında kuruldu, çerçeveye taşınır (iki tip aynı kafatasını paylaşır; kadın yüzü yalnız çenede farklı)
    os.makedirs(os.path.join(out, 'aks'), exist_ok=True)
    gen = Genlet(BVHTree.FromPolygons([T @ (yuz.matrix_world @ v.co) for v in yuz.data.vertices], [list(q.vertices) for q in yuz.data.polygons]), [birim_bas(os.path.join(R, n)) for n in ('oyuncak', 'oyuncak_kadin')])
    for o in saclar: aks_yaz([o, bant], T, os.path.join(out, 'aks', o.name[4:].split('__')[0] + '.bytes'), gen)
    if not P['kadin']: aks_yaz([savruk, bant], T, os.path.join(out, 'aks', 's3_savruk.bytes'), gen)
    print('genişletme en çok', round(max(gen.o.values()), 3), 'ortalama', round(sum(gen.o.values()) / len(gen.o), 3))
    # göz ve ağız yeri (Aksesuar.GOZ/AGIZ tablosu için, birim baş)
    for bad, cs in (('göz', ((2, 1), (1, 5))), ('ağız', ((0, 1), (1, 1)))):
        uv = yuz.data.uv_layers[0].data; q = [T @ (yuz.matrix_world @ yuz.data.vertices[i].co) for p in yuz.data.polygons if hucre([sum(uv[l].uv[k] for l in p.loop_indices) / len(p.loop_indices) for k in (0, 1)]) in cs for i in p.vertices]
        q = np.array([v for v in q if bad == 'ağız' or v.x > 0]); print(tip, bad, 'en az', q.min(0).round(3), 'en çok', q.max(0).round(3))
    # eski gövde çıkar, eski saçları yeni başa oturt
    gv = yeni['oy_govde__govde']; gi = {g.index: g.name for g in gv.vertex_groups}; bk = {v.index for v in gv.data.vertices if any(gi[g.group] == 'head' and g.weight > .5 for g in v.groups)}
    W = gv.matrix_world; eski_bas = Bas([W @ v.co for v in gv.data.vertices], [list(p.vertices) for p in gv.data.polygons if all(i in bk for i in p.vertices)])
    for n, o in list(yeni.items()):
        if n.startswith('sac_'): o.data.transform(o.matrix_world); o.matrix_world = Matrix(); eski_sac_oturt(o, eski_bas, yeni_bas)
    # "kisa" bu tiplerde yalnız şapkanın altında görünür (tip kendi saçını takar): bant hizasının üstünde kafatasına yatırılır, külah ve
    # kep delinmesin (r476, 2026-12-22)
    for v in yeni['sac_kisa__sac'].data.vertices:
        w = v.co - S.C; L = w.length
        if L < 1e-5: continue
        y = (T @ v.co).y; k = min(1, max(0, (y + .1) / .3)); deri = yeni_bas.r(w / L) + .004
        if L > deri: v.co = S.C + w / L * (deri + (L - deri) * (1 - .8 * k))
    # eski ayakkabıların taban renkleri: atlasın boş ilk satırına (en çok 6 ton)
    ga = bpy.data.images.load(os.path.join(R, 'oyuncak_govde.png')); GW, GH = ga.size; gp = np.empty(GW * GH * 4, np.float32); ga.pixels.foreach_get(gp); gp = gp.reshape(GH, GW, 4)[..., :3]
    govde_m, ust_m = malz('oy_body'), malz('ayk_ust', (.93, .93, .95)); ek = {}
    for n in ('hafif', 'yastik', 'bilekli', 'karbon'):
        o = yeni['ayk_' + n + '__ayakkabi']; me = o.data; uv = me.uv_layers[0].data
        for p in me.polygons:
            if not me.materials[p.material_index].name.startswith('oy_body'): continue
            u = np.mean([uv[l].uv[:] for l in p.loop_indices], axis=0); c = gp[min(GH - 1, int(u[1] * GH)), min(GW - 1, int(u[0] * GW))]
            k = next((k for k, r in ek.items() if np.abs(r - c).max() < .04), None)
            if k is None: k = (len(ek), 0) if len(ek) < 6 else min(ek, key=lambda z: np.abs(ek[z] - c).sum()); ek.setdefault(k, c)
            for l in p.loop_indices: uv[l].uv = hucre_orta(k)
        for i, m in enumerate(me.materials): me.materials[i] = govde_m if m.name.startswith('oy_body') else ust_m
    print(tip, 'taban tonu', len(ek))
    for n in ('oy_govde__govde', 'oy_forma__forma', 'oy_bant__bant', 'oy_bilek__bilek', 'ayk_klasik__ayakkabi'): bpy.data.objects.remove(yeni.pop(n))
    # yeni parçalar
    desen = parca['forma'][0].copy(); desen.data = desen.data.copy(); bpy.context.scene.collection.objects.link(desen)   # desen seçilirse bu ağ (KarakterImport desen UV'si yazar)
    for k, (o, h) in parca.items(): uv_yaz(o, h)
    o, h = parca['forma']; uv = o.data.uv_layers[0].data   # kol ağzı forma renginde: baskısız düz bölgeye bakar
    for p, c in zip(o.data.polygons, h):
        if c[0] not in ('F', 'D'):
            for l in p.loop_indices: uv[l].uv = (.03, .80)
    o, h = parca['ayk']; o.data.materials.clear(); o.data.materials.append(ust_m); o.data.materials.append(govde_m)
    for p, c in zip(o.data.polygons, h): p.material_index = 0 if c == (5, 4) else 1
    for k in ('govde', 'yuz', 'el', 'uzuv', 'ince', 'sort', 'bilek', 'bant', 'kas'): tek_malz(parca[k][0], govde_m)
    tek_malz(parca['forma'][0], malz('forma')); tek_malz(desen, malz('forma'))
    son = {'oy_govde__govde': [parca[k][0] for k in ('govde', 'yuz', 'el', 'uzuv', 'ince')], 'oy_forma__forma': [desen], 'spr_kit__forma': [parca['forma'][0]], 'oy_sort__sort': [parca['sort'][0]],
           'oy_bilek__bilek': [parca['bilek'][0]], 'oy_bant__bant': [parca['bant'][0]], 'spr_kas__sac': [parca['kas'][0]], 'ayk_klasik__ayakkabi': [parca['ayk'][0]]}
    sil = [o for o in bpy.data.objects if o in once and o.name not in {q.name for v in son.values() for q in v}]
    for o in sil: bpy.data.objects.remove(o)
    top = 0
    for n, obs in son.items():
        o = birlestir(n, obs); o.name = n; o.modifiers.clear(); o.parent = ao; o.matrix_parent_inverse = ao.matrix_world.inverted(); o.matrix_basis = Matrix(); o.modifiers.new('Armature', 'ARMATURE').object = ao
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4); bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False)
        yeni[n] = o; t = len(o.data.polygons); top += t * (n != 'oy_forma__forma'); print('  ', n, t)
    print(tip, 'takılı üçgen (saçsız, raketsiz)', top)
    for o in yeni.values():
        if o.name.split('.')[0] != o.name and o.name.rsplit('.', 1)[-1].isdigit(): o.name = o.name.rsplit('.', 1)[0]
    ao.name = 'oy_isk'; kok.name = ad; ao.data.pose_position = 'POSE'; bpy.context.scene.frame_set(1)
    for o in yeni.values():
        if o.animation_data: o.animation_data_clear()
    fbx = os.path.join(out, ad + '.fbx')
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',   # unity_fbx.py ile aynı eksen
        bake_space_transform=False, use_mesh_modifiers=False, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False, bake_anim=False, path_mode='STRIP', embed_textures=False)
    j = json.load(open(os.path.join(R, 'oyuncak_clips.json'), encoding='utf-8')); j.update(model=ad, klipKaynak='oyuncak', bant=BANT, bilekHep=True)
    j['tip'] = {'id': tip, 'boy': P['boy'], 'sac': 'kisa', 'ayakkabi': 'klasik', 'sacRenk': P['sacRenk'], 'sacAks': P['sac']}; j['parts'] = sorted(o.name for o in yeni.values() if o.type == 'MESH')
    json.dump(j, open(os.path.join(out, ad + '_clips.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    govde_atlas(a, ek, os.path.join(out, ad + '_govde.png'))
    if not P['kadin']: kit_bytes(a, os.path.join(out, 'oyuncak_sprint_kit.bytes'))
    print('FBX', fbx, os.path.getsize(fbx) // 1024, 'KB', len(yeni), 'nesne')

if __name__ == '__main__':
    a = sys.argv[sys.argv.index('--') + 1:]; out = a[1] if len(a) > 1 else R
    for tip in (a[2:] or TIPLER): uret(a[0], out, tip)
