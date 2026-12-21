# Sprint III: kadın hali + saç rafı (2026-12-21, yasin). Çalıştırma:
#   python3 tool/karakter/sprint3.py -- <Sprint_III.glb> <çıktı klasörü>
# Çıktı: Birdie_Smash_Sprint_III_Kadin.glb ve ..._Erkek.glb; ikisi de 47 klibi, aynı iskeleti ve kendi beş saçını taşır.
# Neden aynı iskelet: kemik dinlenme yerleri DEĞİŞMEZ, yalnız ağ incelir; bütün vuruş klipleri, raket tutuşu ve menzil aynen çalışır.
import math, os, sys
import bpy
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sprint3_sac as S

def ac(yol):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=yol)
    D = bpy.data.objects
    if 'Icosphere' in D: bpy.data.objects.remove(D['Icosphere'])   # içe aktarıcının kemik simgesi
    return D

def adalar(me):
    """glTF köşeleri dikişte böler: konuma göre kaynakla, sonra bağlı parçaları bul."""
    ana = {}; anahtar = {}
    def bul(i):
        while ana.setdefault(i, i) != i: ana[i] = ana[ana[i]]; i = ana[i]
        return i
    for v in me.vertices:
        k = tuple(round(x, 5) for x in v.co); ana[bul(v.index)] = bul(anahtar.setdefault(k, v.index))
    for p in me.polygons:
        for v in p.vertices[1:]: ana[bul(v)] = bul(p.vertices[0])
    out = {}
    for v in me.vertices: out.setdefault(bul(v.index), []).append(v.index)
    return list(out.values())

def yuz_kadin(yuz):
    me = yuz.data; V = me.vertices
    for a in adalar(me):
        c = sum((V[i].co for i in a), Vector()) / len(a); y = 1 if c.x > 0 else -1
        boy = max(V[i].co.z for i in a) - min(V[i].co.z for i in a)
        if abs(c.z - .858) < .008 and abs(c.x) > .02 and len(a) < 200:   # kaş: ince, kemerli, biraz yukarıda
            for i in a:
                p = V[i].co; u = (abs(p.x) - abs(c.x)) / .035; orta = .858 + (abs(p.x) - abs(c.x)) * .12
                p.z = orta + (p.z - c.z - (abs(p.x) - abs(c.x)) * .30) * .50 + .0045 * (1 - u * u) + .0035; p.x = c.x + (p.x - c.x) * .92
        elif .028 < abs(c.x) < .1 and .80 < c.z < .845 and c.y > .09 and len(a) < 200:   # göz takımı: birlikte %8 büyür
            for i in a:
                p = V[i].co; p.x = y * .0475 + (p.x - y * .0475) * 1.07; p.z = .820 + (p.z - .820) * 1.09
                if abs(c.z - .835) < .004 and abs(p.x) > .062: k = S._ss(.062, .090, abs(p.x)); p.z += .006 * k   # üst kirpik ucu yukarı
    for v in V:   # çene: göz hizasının altında incelir (konuma bağlı alan: ağız ve burun yüzeyde kalır)
        p = v.co; k = S._ss(.800, .735, p.z) * S._ss(.690, .715, p.z); p.x *= 1 - .10 * k; p.z += .004 * k * S._ss(.05, .13, p.y)
    me.update()

ORAN = {'upperarm': .84, 'lowerarm': .85, 'thigh': .93, 'calf': .90}   # kemik eksenine göre incelme
def govde_kadin(ob, isk):
    """Bel ve kol-bacak incelir. Alan yalnız konum + kemik ağırlığından: ten, forma ve şort aynı alanla birlikte daralır, iç içe girmez."""
    ad = [g.name for g in ob.vertex_groups]; B = isk.data.bones; me = ob.data
    for v in me.vertices:
        p = v.co.copy(); q = Vector(); top = sum(g.weight for g in v.groups) or 1
        for g in v.groups:
            n = ad[g.group]; w = g.weight / top
            if w < .002: continue
            kok = n[:-2]
            if n.startswith(('spine', 'pelvis')):
                s = 1 - .13 * math.exp(-((p.z - .505) / .055) ** 2) - .05 * S._ss(.57, .63, p.z) + .035 * math.exp(-((p.z - .40) / .035) ** 2)
                q.x += w * p.x * (s - 1); q.y += w * (p.y + .01) * (s - 1) * .6
                q.y += w * .007 * math.exp(-((p.z - .580) / .032) ** 2) * S._ss(.02, .06, p.y)
            elif kok in ORAN:
                a, b = B[n].head_local, B[n].tail_local; t = max(0, min(1, (p - a).dot(b - a) / (b - a).length_squared)); e = a.lerp(b, t)
                s = ORAN[kok]
                if kok == 'upperarm': s = 1 + (s - 1) * S._ss(-.05, .35, t)
                if kok == 'lowerarm': s = 1 + (s - 1) * (1 - S._ss(.65, 1., t))   # bileklik ve el bileği aynen kalır
                if kok == 'thigh': s = 1 + (s - 1) * S._ss(.15, .6, t)
                if kok == 'calf': s = 1 + (s - 1) * (1 - S._ss(.45, .8, t))       # çorap ve ayakkabı ağzı aynen kalır
                q += (p - e) * (w * (s - 1))
        v.co = p + q
    me.update()

SAC_KESTANE = {S.KOYU: (.200, .102, .068), S.ORTA: (.275, .142, .088), S.ACIK: (.400, .220, .130)}
def atlas_boya(mat, renk):
    """Üç saç hücresini boyar; hücrenin tel çizgisi (parlaklık oranı) korunur. Yalnız saç ve kaş bu hücreleri kullanır (analiz: UV taraması)."""
    im = next(n.image for n in mat.node_tree.nodes if n.type == 'TEX_IMAGE' and 'BaseColor' in n.image.name); W, H = im.size
    a = np.empty(W * H * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(H, W, 4)
    for (x, y), c in renk.items():
        x0, x1 = round((.5 + x / 12) * W), round((.5 + (x + 1) / 12) * W); y0, y1 = round((.5 - (y + 1) / 12) * H), round((.5 - y / 12) * H)
        b = a[y0:y1, x0:x1, :3]; l = b.mean(2, keepdims=True); a[y0:y1, x0:x1, :3] = np.clip(np.array(c, np.float32) * (l / l.mean()), 0, 1)
    im.pixels.foreach_set(a.ravel()); im.update(); im.pack()

def hazirla(kadin, saclar=None):
    D = bpy.data.objects; isk = D['oy_isk']; yuz = D['BS_Face_Sprint']; mat = yuz.data.materials[0]
    if kadin:
        yuz_kadin(yuz)
        for ad in ('oy_govde__govde', 'oy_forma__forma', 'BS_Flex_Arms', 'BS_Flex_Legs'): govde_kadin(D[ad], isk)
        atlas_boya(mat, SAC_KESTANE)
    k = S.Kafa(yuz)
    return [S.kur(i, k, isk, mat) for i, _, kd, _ in S.SACLAR if kd == kadin and (saclar is None or i in saclar)]

def disa(yol):
    bpy.ops.export_scene.gltf(filepath=yol, export_format='GLB', export_animation_mode='ACTIONS', export_yup=True, export_tangents=True, export_extras=False)

if __name__ == '__main__':
    src, out = sys.argv[sys.argv.index('--') + 1:][:2]; os.makedirs(out, exist_ok=True)
    for kadin, ad in ((True, 'Kadin'), (False, 'Erkek')):
        D = ac(src); hazirla(kadin)
        if kadin: bpy.data.objects.remove(D['BS_Swept_Hair'])
        disa(os.path.join(out, f'Birdie_Smash_Sprint_III_{ad}.glb'))
