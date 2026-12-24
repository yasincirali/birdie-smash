# Güçlü ve Uzun: göz ve kaş, Sprint kalitesinde (2026-12-23, yasin: "Evet, girsin"; onaylanan önizleme model/32_goz_kas_once_yeni_2).
# Girdi agiz_insan.py çıktısı (gövde ağında kapak, kaş, bakış ve ağız anahtarları). Kimlik korunur: göz merkezi, küre ve kaşın uçları yerinde.
# Kullanım (bpy 5.x): python3 -I goz_insan.py <giris.fbx> <govde_agi> <atlas.png> <atlas_cikis.png> <cikis.fbx|-> <rapor.json>
# Gerekli: scipy, Pillow, triangle (pip install triangle).
#  - Göz yuvası: gözün çevresinde baş derisi silinip yeniden örülür; açıklık düzgün badem (iç köşe biraz aşağıda, dış köşe biraz yukarıda),
#    kenarı göz küresinin (kapak kabuğunun da) önünde, 1,085 r. Dikişe kısıtlı Delaunay; derinlik eski yüzeye yaslı çift harmonik,
#    küre önünde tutulur. Yeni derinin normali altındaki eski yüzeyin özel normalinden (dikişte ışık aynı); badem kenarı şeridi geometri normali.
#  - Burun kökü: iki göz arasındaki bantta köşe normalleri birleştirilir (eski keskin kenar ışıkta ince çizgi gibi okunuyordu).
#  - İris: küreye oturan tek disk; halkalar atlas hücreleriyle (koyu kenar, iris, alt hilal, iç halka, bebek) ve iki parıltı. Kubbedeki eski
#    iris yüzleri, eski parıltı, kirpik ve kaş adaları silinir (köşeler kalır, sıra bozulmasın).
#  - Üst kirpik çizgisi ince, dış köşede biter (kanat yok); alt çizgi ince ve açık. Kaş: eski kaşın uçları ve kemeri, kalın gövde, incelen kuyruk.
#  - Anahtarlar: eski köşeler kendi anahtarlarını taşır; yeni deri altındaki eski yüzeyin hareketini; iris diskleri kubbenin dönüşünü
#    (her anahtarda kubbeden benzerlik dönüşümü); kirpik ve alt çizgi kapak kabuğunun kenarıyla iner/çıkar; yeni kaş eski kaşın hareketini.
#  - Yeni renk hücreleri atlasın sağ alt çeyreğinde (gövde ağlarının kullanmadığı hücreler), iki tip atlasında aynı yerde. Alt çizgi dudak
#    hücresini kullanır (ten rengiyle boyanır).
import sys, os, json, math, bpy, bmesh, numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from PIL import Image
import triangle as tr
from scipy.sparse import lil_matrix, csr_matrix, diags
from scipy.sparse.linalg import spsolve
src, ad, atlas, atlas_out, out, rap = sys.argv[1:7]
R = {'anahtar': {}}
tip = 'guclu' if 'guclu' in os.path.basename(src) else 'uzun'
AYAR = dict(guclu=dict(EW=.98, UH=.50, DH=.36, TI=-.10, TO=.04), uzun=dict(EW=1.0, UH=.56, DH=.40, TI=-.02, TO=.03))[tip]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
OB = bpy.data.objects[ad]; ME = OB.data
MW = np.array(OB.matrix_world); MI = np.linalg.inv(MW); MW3 = MW[:3, :3]
def dunya(L): return (np.c_[L, np.ones(len(L))] @ MW.T)[:, :3]
def yerel(P): return (np.c_[P, np.ones(len(P))] @ MI.T)[:, :3]
ESKI = []
if ME.shape_keys:
    for kb in ME.shape_keys.key_blocks[1:]: ESKI.append((kb.name, dunya(np.array([d.co[:] for d in kb.data]))))
    OB.shape_key_clear()

# ---- atlas: yeni renk hücreleri (sağ alt çeyrek, 6x6; gövde ağlarının kullanmadığı hücreler) ----
TX = np.array(Image.open(atlas).convert('RGB')); TH, TW = TX.shape[:2]; C6 = TW // 2 / 6
YENI_RENK = {'iris_kenar': ((0, 0), (52, 32, 22)), 'iris': ((0, 1), (122, 78, 44)), 'iris_hilal': ((0, 2), (188, 124, 58)),
             'iris_ic': ((0, 4), (96, 58, 32)), 'kas': ((1, 2), (66, 50, 42))}
UVR = {}
for k, ((r_, s_), rgb) in YENI_RENK.items():
    y0, y1 = int(TH // 2 + r_ * C6), int(TH // 2 + (r_ + 1) * C6); x0, x1 = int(TW // 2 + s_ * C6), int(TW // 2 + (s_ + 1) * C6)
    TX[y0:y1, x0:x1] = rgb; UVR[k] = ((x0 + x1) / 2 / TW, 1 - (y0 + y1) / 2 / TH)
Image.fromarray(TX).save(atlas_out, optimize=True)
TXf = TX.astype(float)
def renk_uv(u): u = np.asarray(u); return TXf[np.clip(((1 - u[..., 1]) * TH).astype(int), 0, TH - 1), np.clip((u[..., 0] * TW).astype(int), 0, TW - 1)]
def hucre(renk):   # 24'lük ızgarada renge en yakın düz hücrenin UV ortası
    best = (1e9, None); s = TH // 24
    for i in range(24):
        for j in range(24):
            c = TXf[i * s + s // 4:(i + 1) * s - s // 4, j * s + s // 4:(j + 1) * s - s // 4].reshape(-1, 3)
            if c.std(0).mean() > 3: continue
            d = np.linalg.norm(c.mean(0) - renk)
            if d < best[0]: best = (d, ((j + .5) / 24, 1 - (i + .5) / 24))
    return best[1]
UVR['bebek'] = hucre(np.array([33, 29, 25])); UVR['parilti'] = hucre(np.array([255, 255, 255])); UVR['surme'] = UVR['bebek']
UVR['alt_cizgi'] = hucre(np.array([201, 151, 126]))   # dudak hücresi: tenden biraz koyu, Unity ten rengiyle orantılı boyar (koyu tende de uyar)

def diziler():
    co = dunya(np.array([v.co[:] for v in ME.vertices])); n = len(co)
    uv = np.zeros((n, 2)); L = ME.uv_layers.active.data
    for l in ME.loops: uv[l.vertex_index] = L[l.index].uv
    p = list(range(n))
    def f(a):
        while p[a] != a: p[a] = p[p[a]]; a = p[a]
        return a
    for e in ME.edges: a, b = f(e.vertices[0]), f(e.vertices[1]); p[b] = a
    isl = np.unique(np.array([f(i) for i in range(n)]), return_inverse=True)[1]
    return co, uv, isl
co, uv, isl = diziler(); n0 = len(co)
col = renk_uv(uv)
gi = OB.vertex_groups['head'].index
hw = np.array([max([g.weight for g in v.groups if g.group == gi] or [0]) for v in ME.vertices])
ids = [i for i in np.unique(isl) if hw[isl == i].mean() > .5]; bas = max(ids, key=lambda i: (isl == i).sum()); BAS = isl == bas
FC = [list(p.vertices) for p in ME.polygons]
def yuz_renk(k): return renk_uv(np.mean([ME.uv_layers.active.data[l].uv[:] for l in ME.polygons[k].loop_indices], 0))
ADA = {}
for i in np.unique(isl):
    m = isl == i; P = co[m]
    if i == bas or m.sum() < 5 or P[:, 1].mean() < .05 or P[:, 2].mean() < co[BAS, 2].max() - .2: continue
    ADA[i] = dict(m=m, n=int(m.sum()), c=P.mean(0), ext=np.ptp(P, 0), renk=col[m].mean(0))
def sec(sg, kosul): return [i for i, b in ADA.items() if np.sign(b['c'][0]) == sg and kosul(b)]

# ---- göz grupları ----
GZ = {}
for yan, sg in (('sol', -1), ('sag', 1)):
    kubbe = max(sec(sg, lambda b: b['renk'][2] > 175 and b['n'] > 60 and b['n'] < 200), key=lambda i: ADA[i]['n'])
    m = ADA[kubbe]['m']; P = co[m]; Am = np.c_[2 * P, np.ones(len(P))]; cc = np.linalg.lstsq(Am, (P ** 2).sum(1), rcond=None)[0]
    mer = cc[:3]; r = float(np.sqrt(cc[3] + (mer ** 2).sum()))
    # kapak kabukları (kapak.py): ızgara köşe sayısı (enlem+1)·(satır+1); dinlenmede kürenin tepesinde ya da dibinde toplu
    KABUK_N = {(nf + 1) * (nr + 1) for nf, nrs in ((20, (6, 2)), (28, (10,))) for nr in nrs}; KENAR_N = {21 * 3}
    kabuk = [i for i in sec(sg, lambda b: b['n'] in KABUK_N) if np.linalg.norm(ADA[i]['c'] - mer) < 1.2 * r]
    kas = max([i for i in sec(sg, lambda b: b['n'] >= 12 and b['renk'].mean() < 120 and b['ext'][2] < .03 and b['n'] < 60) if i not in kabuk], key=lambda i: ADA[i]['c'][2])
    kirpik = [i for i in sec(sg, lambda b: b['renk'].mean() < 90 and b['n'] < 60 and b['ext'][0] > .03) if i != kas and i not in kabuk]
    kirpik = min(kirpik, key=lambda i: ADA[i]['c'][2]) if kirpik else None
    parilti = sec(sg, lambda b: b['renk'].mean() > 240 and b['n'] <= 12)
    ust_k = [i for i in kabuk if ADA[i]['c'][2] > mer[2]]; alt_k = [i for i in kabuk if ADA[i]['c'][2] <= mer[2]]
    iris_f = [k for k, f_ in enumerate(FC) if m[f_[0]] and yuz_renk(k).mean() < 150]
    koyu = np.zeros(n0, bool)
    for k in iris_f: koyu[FC[k]] = True
    eks = co[koyu].mean(0) - mer; eks /= np.linalg.norm(eks)
    ac = float(np.arccos(np.clip(((co[koyu] - mer) / r) @ eks, -1, 1)).max())
    # göz akının UV'si: kubbenin en açık (iris dışı) yüzü
    kabuk_yuz = {i: [(f_, tuple(np.mean([ME.uv_layers.active.data[l].uv[:] for l in ME.polygons[k].loop_indices], 0))) for k, f_ in enumerate(FC) if ADA[i]['m'][f_[0]]] for i in kabuk}
    ifs = set(iris_f); ak_k = max([k for k, f_ in enumerate(FC) if m[f_[0]] and k not in ifs], key=lambda k: yuz_renk(k).mean())
    ak_uv = tuple(np.mean([ME.uv_layers.active.data[l].uv[:] for l in ME.polygons[ak_k].loop_indices], 0))
    GZ[yan] = dict(sg=sg, kubbe=kubbe, kas=kas, kirpik=kirpik, parilti=parilti, ust_k=ust_k, alt_k=alt_k, iris_f=iris_f, mer=mer, r=r, eks=eks, ac=ac, ak_uv=ak_uv, kabuk_yuz=kabuk_yuz)
    R.setdefault('goz', {})[yan] = dict(r=round(r, 5), iris_aci=round(math.degrees(ac), 1), kabuk=[ADA[i]['n'] for i in kabuk], parilti=len(parilti), kirpik=kirpik is not None)
    assert len(ust_k) == 2 and len(alt_k) == 2, 'kapak kabukları bulunamadı (girdi kapak.py çıktısı olmalı)'

# ---- kırpma ve kısık göz kareleri yeniden zamanlanır (2026-12-24) ----
# kapak.py kabuğun kenar açısını doğrusal tarıyordu (üst 95° → -14°, alt -95° → -14°): bademin üst kenarı ~27-31°'de olduğu için kapak
# %25'te hiç, %50'de çok az görünüyor, kısık gözde hiç inmiyordu. Burada kenar, bademin görünen üst (alt) kenarından buluşma açısına
# doğrusal iner: %25'te açıklığın dörtte biri kapalı. Dinlenmede kabuk (sıfır genişlik) görünen kenarın 6° ötesinde, tenin arkasında
# toplanır: Unity kareler arasında köşeleri düz çizgiyle taşıdığından 95°'den inen kenar göz küresinin içinden geçip %25'te birden
# beliriyordu. Kabuk köşelerinin yeri kapak.py'deki formülle yeniden kurulur; eski karelerle eski eşlemeyi karşılaştırıp doğrular.
KAB_NF, KAB_KR, KAB_BUL = 20, 1.035, -14.
def kabuk_bilgi(g):
    B = []
    for kat, i in enumerate(sorted(g['ust_k'], key=lambda i: -ADA[i]['n']) + sorted(g['alt_k'], key=lambda i: -ADA[i]['n'])):   # üst ten, üst kenar, alt ten, alt kenar
        q = np.where(ADA[i]['m'])[0]; NR = {147: 6, 63: 2}[ADA[i]['n']]; b0 = int(q.min())
        B.append((kat, q, NR, (q - b0) // (NR + 1), (q - b0) % (NR + 1)))
    return B
def kabuk_yer(g, c, cl, ue, le, ua0, la0):
    mer, r = g['mer'], g['r']; kal = 7 * min(1, max(c, cl) * 4); out = {}
    for kat, q, NR, ii, jj in g['kab']:
        rr, a0, a1 = ((KAB_KR, ua0, ue), (KAB_KR + .014, ue + kal, ue), (KAB_KR, la0, le), (KAB_KR + .014, le - kal * .6, le))[kat]
        fi = np.radians(-88 + 176 * ii / KAB_NF); th = np.radians(a0 + (a1 - a0) * jj / NR)
        d = np.c_[np.sin(fi), np.cos(fi) * np.cos(th), np.cos(fi) * np.sin(th)]
        out[kat] = (q, mer + d * (r * rr + 1e-5 * jj)[:, None])
    return out
for yan, g in GZ.items():
    g['kab'] = kabuk_bilgi(g); r = g['r']; o = AYAR['TI'] + (AYAR['TO'] - AYAR['TI']) * .5
    g['ust_gor'] = math.degrees(math.asin(min(1., (AYAR['UH'] + o) / KAB_KR))) + 2; g['alt_gor'] = math.degrees(math.asin(max(-1., (o - AYAR['DH']) / KAB_KR))) - 2
def kare_c(nm, yan):   # anahtar adı → (üst c, alt c) bu göz için; kabuğu oynatmayan anahtar None
    if nm == 'kirp_' + yan: return 1., 1.
    if nm.startswith('kirp_' + yan + '~'): c = int(nm.split('~')[1]) / 100; return c, c
    if nm == 'kisik~50': return .21, .25
    if nm == 'kisik': return .42, .5
    return None
R['kirpma'] = {}
for yan, g in GZ.items():
    ust0, alt0 = g['ust_gor'] + 6, g['alt_gor'] - 6
    hata = 0.
    for nm, Pk in ESKI:   # doğrulama: eski kareler kapak.py'nin eski eşlemesiyle birebir kurulmalı
        cc = kare_c(nm, yan)
        if cc is None: continue
        c, cl = cc
        for kat, (q, P_) in kabuk_yer(g, c, cl, 95 + c * (KAB_BUL - 95), -95 + cl * (KAB_BUL + 95), 95, -95).items(): hata = max(hata, float(np.abs(Pk[q] - P_).max()))
    assert hata < 2e-5, f'kabuk eşlemesi eski karelerle tutmuyor ({hata})'
    yeni_rest = kabuk_yer(g, 0, 0, ust0, alt0, ust0, alt0)
    eski_rest = {k: co[q].copy() for k, (q, _) in yeni_rest.items()}
    for kat, (q, P_) in yeni_rest.items(): co[q] = P_
    for k_, (nm, Pk) in enumerate(ESKI):
        cc = kare_c(nm, yan)
        if cc is None:   # öbür anahtarlar: kabuğun (varsa) yer değişimi yeni dinlenme yerine taşınır (ağız anahtarlarınınki aşağıda sönümlenir)
            for kat, (q, P_) in yeni_rest.items(): Pk[q] = P_ + (Pk[q] - eski_rest[kat])
            continue
        c, cl = cc; T, B = g['ust_gor'], g['alt_gor']
        ue = T + c * (KAB_BUL - T); le = B + cl * (KAB_BUL - B)
        for kat, (q, P_) in kabuk_yer(g, c, cl, ue, le, ust0, alt0).items(): Pk[q] = P_
    R['kirpma'][yan] = dict(dogrulama_hata=hata, ust_gorunen=round(g['ust_gor'], 1), alt_gorunen=round(g['alt_gor'], 1))
assert len(co) == len(ME.vertices); ME.vertices.foreach_set('co', yerel(co).ravel()); ME.update()

def badem(g):
    mer, r, sg = g['mer'], g['r'], g['sg']; EW, UH, DH, TI, TO = AYAR['EW'] * r, AYAR['UH'] * r, AYAR['DH'] * r, AYAR['TI'], AYAR['TO']
    NU, ND = 14, 10; pts = []
    for k in range(NU + 1):
        t = k / NU; x = mer[0] + sg * EW * (2 * t - 1); zc = mer[2] + r * (TI + (TO - TI) * t)
        pts.append((x, zc + UH * np.sin(np.pi * t ** 1.12) ** .80))
    for k in range(ND - 1, 0, -1):
        t = k / ND; x = mer[0] + sg * EW * (2 * t - 1); zc = mer[2] + r * (TI + (TO - TI) * t)
        pts.append((x, zc - DH * np.sin(np.pi * t ** .88) ** 1.05))
    g['ust'] = np.array(pts[:NU + 1]); g['alt'] = np.array([pts[0]] + pts[NU + 1:][::-1] + [pts[NU]])
    return np.array(pts), NU
def kure_y(g, x, z, rr):
    d2 = rr ** 2 - (x - g['mer'][0]) ** 2 - (z - g['mer'][2]) ** 2
    return g['mer'][1] + np.sqrt(np.maximum(d2, 0)), d2 > 0
RK = 1.085   # badem kenarı ve yeni derinin küreden uzaklığı (kapak kabuğu 1,035 r ve kenarı 1,049 r altında kalır)

# ---- göz yuvası yeniden örülür ----
CNV0 = np.zeros((n0, 3))
for c_, l in zip(ME.corner_normals, ME.loops): CNV0[l.vertex_index] += np.array(c_.vector[:])
CNV0 /= np.maximum(np.linalg.norm(CNV0, axis=1, keepdims=True), 1e-9)
UVT = None
for k_, f_ in enumerate(FC):
    if BAS[f_[0]] and np.abs(yuz_renk(k_) - [221, 179, 151]).max() < 6: UVT = tuple(np.mean([ME.uv_layers.active.data[l].uv[:] for l in ME.polygons[k_].loop_indices], 0)); break
bm = bmesh.new(); bm.from_mesh(ME); bm.verts.ensure_lookup_table(); bm.faces.ensure_lookup_table()
BV0 = list(bm.verts); BF0 = list(bm.faces)
eski_poly = [[v.index for v in f_.verts] for f_ in BF0 if BAS[f_.verts[0].index]]
BVH_E = BVHTree.FromPolygons([Vector(v) for v in co], eski_poly)
uvl = bm.loops.layers.uv.active; dl = bm.verts.layers.deform.verify()
mi_bas = int(np.bincount([p_.material_index for p_ in ME.polygons if BAS[p_.vertices[0]]]).argmax())
def kes(p1, p2, p3, p4):
    o_ = lambda a, b, c: np.sign((b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]))
    return o_(p1, p2, p3) * o_(p1, p2, p4) < 0 and o_(p3, p4, p1) * o_(p3, p4, p2) < 0
YENI_DERI = {}   # yeni köşe -> göz
for yan, g in GZ.items():
    mer, r = g['mer'], g['r']; RX, RU, RD = 1.85 * r, 1.30 * r, 1.30 * r
    def D(c3, f_):
        ic_yan = np.sign(c3[0] - mer[0]) != np.sign(mer[0])   # burun tarafı: burun yanına taşmasın
        dx, dz = (c3[0] - mer[0]) / (RX * (.72 if ic_yan else 1)), (c3[2] - mer[2]) / (RU if c3[2] > mer[2] else RD)
        nw = MW3 @ np.array(f_.normal[:]); nw /= max(np.linalg.norm(nw), 1e-12)
        return dx * dx + dz * dz < 1 and c3[1] > mer[1] - .6 * r and nw[1] > -.2
    sil = set(f_ for f_ in bm.faces if f_.is_valid and 0 <= f_.verts[0].index < n0 and BAS[f_.verts[0].index] and D(co[[v.index for v in f_.verts]].mean(0), f_))
    for tur in range(12):
        kom = {}
        for f_ in sil:
            for e in f_.edges:
                if any(ff not in sil and 0 <= ff.verts[0].index < n0 and BAS[ff.verts[0].index] for ff in e.link_faces):
                    a_, b_ = e.verts[0].index, e.verts[1].index
                    if b_ not in kom.get(a_, []): kom.setdefault(a_, []).append(b_); kom.setdefault(b_, []).append(a_)
        hl = []; gez = set()
        for s0 in kom:
            if s0 in gez: continue
            h = [s0]; gez.add(s0); onc = None; c_ = s0
            while True:
                nx = [q for q in kom[c_] if q != onc and q not in gez]
                if not nx: break
                onc, c_ = c_, nx[0]; h.append(c_); gez.add(c_)
            hl.append(h)
        B = max(hl, key=len); kotu = set(v for v in kom if len(kom[v]) > 2)
        P2 = co[B][:, [0, 2]]; nb = len(B)
        for i in range(nb):
            for j in range(i + 2, nb):
                if i == 0 and j == nb - 1: continue
                if kes(P2[i], P2[(i + 1) % nb], P2[j], P2[(j + 1) % nb]): kotu |= {B[i], B[(i + 1) % nb], B[j], B[(j + 1) % nb]}
        if not kotu and len(hl) == 1: break
        sil |= set(f_ for v in kotu for f_ in BV0[v].link_faces if 0 <= f_.verts[0].index < n0 and BAS[f_.verts[0].index])
        for h in hl:
            if h is not B: sil |= set(f_ for v in h for f_ in BV0[v].link_faces if 0 <= f_.verts[0].index < n0 and BAS[f_.verts[0].index])
    assert not kotu and len(hl) == 1, 'göz yuvası dikişi temiz değil'
    N_REF = np.mean([f_.normal[:] for v in B for f_ in BV0[v].link_faces if f_ not in sil and 0 <= f_.verts[0].index < n0 and BAS[f_.verts[0].index]], 0)
    R['goz'][yan]['yuva'] = dict(silinen=len(sil), dikis=len(B), tur=tur)
    bmesh.ops.delete(bm, geom=list(sil), context='FACES_ONLY')
    P2B = co[B][:, [0, 2]]
    if .5 * np.sum(P2B[:, 0] * np.roll(P2B[:, 1], -1) - np.roll(P2B[:, 0], -1) * P2B[:, 1]) < 0: B = B[::-1]; P2B = P2B[::-1]
    A2, NU = badem(g)
    if .5 * np.sum(A2[:, 0] * np.roll(A2[:, 1], -1) - np.roll(A2[:, 0], -1) * A2[:, 1]) < 0: A2 = A2[::-1]
    NA = len(A2); g['badem'] = A2; g['NU'] = NU
    seg = [(i, (i + 1) % NA) for i in range(NA)] + [(NA + i, NA + (i + 1) % len(B)) for i in range(len(B))]
    T = tr.triangulate(dict(vertices=np.r_[A2, P2B], segments=np.array(seg), holes=np.array([mer[[0, 2]]])), 'pYq24')
    TV, TT = T['vertices'], T['triangles']
    ya, _ = kure_y(g, A2[:, 0], A2[:, 1], RK * r)
    VS = []
    AG_B = [dict(BV0[v][dl]) for v in B]
    def agirlik(v, x, z):
        d = np.sqrt(((P2B - (x, z)) ** 2).sum(1)) + 1e-6; en = np.argsort(d)[:4]; w = 1 / d[en] ** 2; w /= w.sum(); ag = {}
        for k_, wk in zip(en, w):
            for g_, x_ in AG_B[k_].items(): ag[g_] = ag.get(g_, 0) + wk * x_
        for g_, x_ in ag.items():
            if x_ > 1e-4: v[dl][g_] = x_
    for i, (x, z) in enumerate(A2):
        v = bm.verts.new(tuple(yerel(np.array([[x, ya[i], z]]))[0])); agirlik(v, x, z); VS.append(v); YENI_DERI[v] = (yan, 'kenar')
    g['kenar_bm'] = list(VS[:NA])
    VS += [BV0[i] for i in B]
    for x, z in TV[NA + len(B):]:
        v = bm.verts.new(tuple(yerel(np.array([[x, mer[1], z]]))[0])); agirlik(v, x, z); VS.append(v); YENI_DERI[v] = (yan, 'ic')
    oy = 0
    for t_ in TT:
        Pq = np.array([VS[i].co[:] for i in t_]); oy += np.sign(np.cross(Pq[1] - Pq[0], Pq[2] - Pq[0]) @ N_REF)
    for t_ in TT:
        vs = [VS[i] for i in t_]
        try: f_ = bm.faces.new(vs[::-1] if oy < 0 else vs)
        except ValueError: continue
        f_.material_index = mi_bas; f_.smooth = True
        for l in f_.loops: l[uvl].uv = UVT
    R['goz'][yan]['yuva'].update(yeni_ucgen=int(len(TT)), badem=NA)
# eski iris yüzleri (kubbede), eski parıltı, kirpik ve kaş silinir
sil2 = set()
for yan, g in GZ.items():
    sil2 |= set(BF0[k] for k in g['iris_f'])
    for i in g['parilti'] + [g['kas']] + ([g['kirpik']] if g['kirpik'] is not None else []):
        sil2 |= set(f_ for f_ in BF0 if f_.is_valid and ADA[i]['m'][f_.verts[0].index])
sil2 = [f_ for f_ in sil2 if f_.is_valid]
R['silinen_eski'] = len(sil2)
bmesh.ops.delete(bm, geom=sil2, context='FACES_ONLY')
bm.verts.index_update(); bm.verts.ensure_lookup_table()
yeni_index = {v: v.index for v in YENI_DERI}
bm.to_mesh(ME); bm.free(); ME.update()
YD = {}   # yeni deri köşe dizini -> (yan, tür)
for v, iv in yeni_index.items(): YD[iv] = YENI_DERI[v]
for g in GZ.values(): g['kenar_i'] = [yeni_index[v] for v in g.pop('kenar_bm')]

# ---- yeni derinin derinliği: eski yüzeye yaslı çift harmonik, küre önünde ----
co2 = dunya(np.array([v.co[:] for v in ME.vertices])); n2 = len(co2)
kul = np.zeros(n2, bool)
for p_ in ME.polygons: kul[list(p_.vertices)] = True
bil = [i for i, (yan, t_) in YD.items() if t_ == 'ic']
Wd = {}
for p_ in ME.polygons:
    vs = list(p_.vertices)
    if not (vs[0] in YD or (vs[0] < n0 and BAS[vs[0]])): continue
    for t in range(1, len(vs) - 1):
        tri = (vs[0], vs[t], vs[t + 1])
        for q in range(3):
            i_, j_, k2 = tri[q], tri[(q + 1) % 3], tri[(q + 2) % 3]
            u_ = co2[i_, [0, 2]] - co2[k2, [0, 2]]; v_ = co2[j_, [0, 2]] - co2[k2, [0, 2]]
            cr = abs(u_[0] * v_[1] - u_[1] * v_[0]); ct = float(np.clip((u_ @ v_) / max(cr, 1e-14), 0, 20))
            Wd[(i_, j_)] = Wd.get((i_, j_), 0) + .5 * ct; Wd[(j_, i_)] = Wd.get((j_, i_), 0) + .5 * ct
ilgi = set(bil)
for _ in range(3): ilgi |= set(j_ for (i_, j_) in Wd if i_ in ilgi)
ilgi = sorted(ilgi); ix = {v: k for k, v in enumerate(ilgi)}; NI = len(ilgi)
Lm = lil_matrix((NI, NI))
for (i_, j_), w_ in Wd.items():
    if i_ in ix and j_ in ix and w_ > 0: Lm[ix[i_], ix[j_]] -= w_; Lm[ix[i_], ix[i_]] += w_
Lm = csr_matrix(Lm); L2 = (Lm @ Lm).tocsr()
Y0 = np.zeros(len(bil)); TAB = np.full(len(bil), -1.0); NIP = {}; BAR = {}
for k, i in enumerate(bil):
    g = GZ[YD[i][0]]; h = BVH_E.ray_cast(Vector((co2[i, 0], g['mer'][1] + .2, co2[i, 2])), Vector((0, -1, 0)))
    Y0[k] = h[0][1] if h[0] is not None else g['mer'][1]
    if h[0] is not None:
        ixp = np.array(eski_poly[h[2]]); dd = np.linalg.norm(co[ixp] - np.array(h[0][:]), axis=1); ww = 1 / (dd + 1e-5) ** 2; ww /= ww.sum()
        NIP[i] = ww @ CNV0[ixp]; BAR[i] = (ixp, ww)
    yk, ici = kure_y(g, co2[i, 0], co2[i, 2], RK * g['r'])
    if ici: TAB[k] = yk + .0005; Y0[k] = max(Y0[k], TAB[k])
for i, (yan, t_) in YD.items():   # badem kenarı da eski yüzeyin hareketini izlesin
    if t_ == 'kenar':
        g = GZ[yan]; h = BVH_E.ray_cast(Vector((co2[i, 0], g['mer'][1] + .2, co2[i, 2])), Vector((0, -1, 0)))
        if h[0] is not None:
            ixp = np.array(eski_poly[h[2]]); dd = np.linalg.norm(co[ixp] - np.array(h[0][:]), axis=1); ww = 1 / (dd + 1e-5) ** 2; BAR[i] = (ixp, ww / ww.sum())
yv = co2[ilgi, 1].copy(); bpos = np.array([ix[i] for i in bil]); bset = set(bil); serbest = np.ones(len(bil), bool); bil_k = {i: k for k, i in enumerate(bil)}
MU = 1.5
for it in range(5):
    fi = bpos[serbest]; si = np.array([k for k in range(NI) if not (ilgi[k] in bset and serbest[bil_k[ilgi[k]]])])
    for k in np.where(~serbest)[0]: yv[bpos[k]] = TAB[k]
    yv[fi] = spsolve((L2[fi][:, fi] + diags(np.full(len(fi), MU))).tocsc(), -(L2[fi][:, si] @ yv[si]) + MU * Y0[serbest])
    alt = (TAB > 0) & (yv[bpos] < TAB) & serbest
    if not alt.any(): break
    serbest &= ~alt
for k, i in enumerate(bil): co2[i, 1] = yv[bpos[k]]
for i in bil: ME.vertices[i].co = tuple(yerel(co2[i:i + 1])[0])
ME.update()
N_DERI = n2

# ---- yeni süs ağları: iris, parıltılar, kirpik çizgisi, alt çizgi, kaş (gövde ağına eklenir) ----
bvh_d = BVHTree.FromPolygons([Vector(v) for v in co2], [list(p_.vertices) for p_ in ME.polygons if (p_.vertices[0] in YD) or (p_.vertices[0] < n0 and BAS[p_.vertices[0]])])
def yuzey(x, z, y0):
    h = bvh_d.ray_cast(Vector((x, y0 + .25, z)), Vector((0, -1, 0)))
    return (np.array(h[0][:]), np.array(h[1][:])) if h[0] is not None else (None, None)
V, F, FU, ROL, IKIZ = [], [], [], [], []   # köşe, yüz, yüz başına UV, köşe rolü (yan, tür), ikiz yüzün eşi (F sırası) ya da -1
def ekle(Vs, Fs, uvs, rol, cift=False):
    o_ = len(V); V.extend(Vs); ROL.extend([rol] * len(Vs)); f0 = len(F)
    for f_, u in zip(Fs, uvs): F.append(tuple(o_ + q for q in f_)); FU.append(u); IKIZ.append(-1)
    if cift:   # ince şeritler iki yüzlü: Unity arka yüzü çizmez, köşede yandan bakınca şerit kesik görünmesin (ayrı köşeler, ters sarım)
        o2 = len(V); V.extend([np.array(p) for p in Vs]); ROL.extend([rol] * len(Vs))
        for k, (f_, u) in enumerate(zip(Fs, uvs)): F.append(tuple(o2 + q for q in f_[::-1])); FU.append(u); IKIZ.append(f0 + k)
for yan, g in GZ.items():
    sg, mer, r, eks, ac = g['sg'], g['mer'], g['r'], g['eks'], g['ac']
    t1 = np.cross(eks, [0, 0, 1.]); t1 /= np.linalg.norm(t1); t2 = np.cross(eks, t1)
    if t2[2] < 0: t2 = -t2
    e1 = np.cross(eks, t2); e1 /= np.linalg.norm(e1); e2 = np.cross(e1, eks)
    a_ir = ac * 1.02; NS_ = 20
    # iris: halkalar (iç → dış): bebek, iç halka, iris, koyu kenar; alt yarıda iris halkasında sıcak hilal
    HALKA = [(.44, 'bebek'), (.62, 'iris_ic'), (.86, 'iris'), (1.0, 'iris_kenar')]
    Vs = [mer + eks * (r + .0003)]; Fs = []; Us = []
    for h, (f_, _) in enumerate(HALKA):
        a = a_ir * f_
        for s_ in range(NS_):
            th = 2 * np.pi * s_ / NS_; d = np.cos(a) * eks + np.sin(a) * (np.cos(th) * e1 + np.sin(th) * e2)
            Vs.append(mer + d * (r + .0003))
    for s_ in range(NS_): Fs.append((0, 1 + s_, 1 + (s_ + 1) % NS_)); Us.append(UVR['bebek'])
    for h in range(len(HALKA) - 1):
        for s_ in range(NS_):
            a0 = 1 + h * NS_; a1 = a0 + NS_; Fs.append((a0 + s_, a1 + s_, a1 + (s_ + 1) % NS_, a0 + (s_ + 1) % NS_))
            th = 2 * np.pi * (s_ + .5) / NS_; ad_ = HALKA[h + 1][1]
            if ad_ == 'iris' and np.sin(th) * (e2 @ t2) + np.cos(th) * (e1 @ t2) < -.45: ad_ = 'iris_hilal'   # alt kısım sıcak
            Us.append(UVR[ad_])
    ekle(Vs, Fs, Us, (yan, 'iris'))
    def yon(da, db):
        d = np.cos(np.hypot(da, db)) * eks + np.sin(np.hypot(da, db)) * (t1 * da + t2 * db) / max(np.hypot(da, db), 1e-9); return d / np.linalg.norm(d)
    for (da, db, aci) in ((-sg * a_ir * .36, a_ir * .40, a_ir * .26), (sg * a_ir * .40, -a_ir * .34, a_ir * .11)):
        dm = yon(da, db); f1 = np.cross(dm, t2); f1 /= np.linalg.norm(f1); f2 = np.cross(f1, dm); NP_ = 8
        Vs = [mer + dm * (r + .0006)] + [mer + (np.cos(aci) * dm + np.sin(aci) * (np.cos(2 * np.pi * s_ / NP_) * f1 + np.sin(2 * np.pi * s_ / NP_) * f2)) * (r + .0006) for s_ in range(NP_)]
        ekle(Vs, [(0, 1 + s_, 1 + (s_ + 1) % NP_) for s_ in range(NP_)], [UVR['parilti']] * NP_, (yan, 'iris'), cift=True)
    # üst kirpik çizgisi: badem üst kenarı boyunca, deriye yaslı, ince; dış köşede biter
    A2, NU = g['badem'], g['NU']
    ust = g['ust']
    Vs = []; Fs = []
    for k, (x, z) in enumerate(ust):
        t = k / NU; kal = r * (.045 + .075 * np.sin(np.pi * min(t / .8, 1) * .5)) * (1 - .55 * max(t - .85, 0) / .15)
        alt_p = np.array([x, kure_y(g, x, z, RK * r)[0] + .0004, z - .03 * r])
        p_, nr = yuzey(x, z + kal, mer[1]); ust_p = p_ + nr * .0004 if p_ is not None else np.array([x, alt_p[1], z + kal])
        Vs += [alt_p, ust_p]
    ekle(Vs, [(2 * k, 2 * k + 2, 2 * k + 3, 2 * k + 1) for k in range(NU)], [UVR['surme']] * NU, (yan, 'surme'), cift=True)
    # alt çizgi: ince, açık
    alt_ = g['alt']
    Vs = []; m_ = len(alt_)
    for k, (x, z) in enumerate(alt_):
        t = k / max(m_ - 1, 1); kal = r * .022 * np.sin(np.pi * t) ** .6; y0 = kure_y(g, x, z, RK * r)[0] + .0004
        Vs += [np.array([x, y0, z + .01 * r]), np.array([x, y0, z - kal])]
    ekle(Vs, [(2 * k, 2 * k + 2, 2 * k + 3, 2 * k + 1) for k in range(m_ - 1)], [UVR['alt_cizgi']] * (m_ - 1), (yan, 'alt_cizgi'), cift=True)
    # Kubbede eski irisin bıraktığı delik: kapanırken kapağın arkasında kalan iris köşeleri kürenin içine çekilince (seyrek kabukta
    # parıltı taşmasın diye) delik açılıyor, yandan bakınca kubbenin içi ve kafanın içi görünüyordu. Kürenin içinde, iris diskinin
    # biraz ötesine kadar beyaz tıkaç (göz dönüşünü izler, kapakla içeri çekilmez).
    # Kenarı deliğin kenarında kubbeye kavuşur (aralıktan yandan ışık sızmasın); içe çekilen iris tıkacın arkasında kalır.
    NT = 16; Vs = [mer + eks * .975 * r]; HT = ((ac * .6, .985 * r), (ac, r - .0001), (ac + np.radians(4), r + .00003))
    for a_, rr in HT:
        for s_ in range(NT):
            th = 2 * np.pi * s_ / NT; d = np.cos(a_) * eks + np.sin(a_) * (np.cos(th) * e1 + np.sin(th) * e2); Vs.append(mer + d * rr)
    Fs = [(0, 1 + s_, 1 + (s_ + 1) % NT) for s_ in range(NT)] + [(1 + h * NT + s_, 1 + (h + 1) * NT + s_, 1 + (h + 1) * NT + (s_ + 1) % NT, 1 + h * NT + (s_ + 1) % NT) for h in range(len(HT) - 1) for s_ in range(NT)]
    ekle(Vs, Fs, [g['ak_uv']] * len(Fs), (yan, 'ak'))
    # Kapak kabuğunun koyu kenar şeritleri iki yüzlü: kapalı kapağın köşesinde yandan bakınca şeridin arkası görünüyordu (Unity çizmez).
    for i in g['ust_k'] + g['alt_k']:
        if ADA[i]['n'] in KENAR_N: Fk = [(f_, u) for f_, u in g['kabuk_yuz'][i] if np.abs(co[f_, 0].mean() - mer[0]) > .45 * r]   # ortası hiç yandan görünmüyor
        elif ADA[i]['n'] == 21 * 7:   # ten kabuğunun kenar satırı da iki yüzlü: kapanırken alttan (üst kapak) bakınca kabuğun içi görünüyordu
            b0 = int(np.where(ADA[i]['m'])[0].min()); Fk = [(f_, u) for f_, u in g['kabuk_yuz'][i] if min((v - b0) % 7 for v in f_) >= 5 and np.abs(co[f_, 0].mean() - mer[0]) > .30 * r]
        else: continue
        kv = np.array(sorted(set(v for f_, _ in Fk for v in f_))); yer_ = {v: k for k, v in enumerate(kv)}
        g.setdefault('kabuk_kaynak', []).extend(kv.tolist())
        ekle([co[v] for v in kv], [tuple(yer_[v] for v in f_[::-1]) for f_, _ in Fk], [u for _, u in Fk], (yan, 'kabuk_ikiz'))
    # Badem kenarından göz küresinin içine inen ince ten duvarı: kenar (1,085 r) ile kapak kabuğu (1,035 r) arasındaki aralıktan yandan
    # bakınca göz akı ya da boşluk görünmesin. Dış kenarı yeni derinin badem kenarıyla aynı köşelerde, aynı hareketle.
    KN = co2[g['kenar_i']]; Vs = []
    for p in KN:
        u_ = (p - mer) / np.linalg.norm(p - mer); Vs += [p.copy(), mer + u_ * .95 * r]
    nk = len(KN)
    ekle(Vs, [(2 * k, 2 * ((k + 1) % nk), 2 * ((k + 1) % nk) + 1, 2 * k + 1) for k in range(nk)], [UVT] * nk, (yan, 'duvar'))   # ten rengi: koyu hücre kapalı kapağın üstünde ince koyu çizgi gibi okunuyordu (r880)
    # kaş: eski kaşın uçları ve kemeri; kalın gövde, incelen kuyruk; alın yüzeyine oturur
    Q = co[ADA[g['kas']]['m']]; ic_x = Q[np.argmin(np.abs(Q[:, 0])), 0]; dis_x = Q[np.argmax(np.abs(Q[:, 0])), 0]
    orta = []
    for xx in np.linspace(ic_x, dis_x, 7):
        k = np.abs(Q[:, 0] - xx) < abs(dis_x - ic_x) / 6
        orta.append((xx, Q[k][:, 2].mean() if k.any() else Q[np.argmin(np.abs(Q[:, 0] - xx)), 2], (Q[k][:, 2].max() - Q[k][:, 2].min()) if k.sum() > 1 else .004))
    orta = np.array(orta); cz = np.polyfit(orta[:, 0], orta[:, 1], 2); kal0 = float(np.median(orta[:, 2])) * 1.1
    NK = 12; Vs = []; g['kas_s'] = []
    for k in range(NK + 1):
        t = k / NK; xx = ic_x + (dis_x - ic_x) * t; zc = np.polyval(cz, xx); ss_ = max(t - .55, 0) / .45 * .88
        kal = kal0 * (.80 + .45 * np.sin(np.pi * min(t / .55, 1) * .5)) * (1 - ss_)
        for zz, dy in ((zc - kal * .45, .0006), (zc, .0013), (zc + kal * .55, .0006)):
            p_, nr = yuzey(xx, zz, mer[1])
            if p_ is None: p_, nr = np.array([xx, Q[:, 1].mean(), zz]), np.array([0, 1., 0])
            Vs.append(p_ + nr * dy); g['kas_s'].append((t, zz - zc))
    Fs = [(3 * k + j, 3 * k + 3 + j, 3 * k + 4 + j, 3 * k + 1 + j) for k in range(NK) for j in range(2)]
    ekle(Vs, Fs, [UVR['kas']] * len(Fs), (yan, 'kas'))
bm = bmesh.new(); bm.from_mesh(ME); uvl = bm.loops.layers.uv.active; dl = bm.verts.layers.deform.verify()
yeni_v = [bm.verts.new(tuple(p)) for p in yerel(np.array(V))]
for v in yeni_v: v[dl][gi] = 1.0
bm.faces.ensure_lookup_table(); YF0 = len(bm.faces); YF = {}   # F sırası -> oluşan yüz sırası
for k_f, (f_, u) in enumerate(zip(F, FU)):
    try: ff = bm.faces.new([yeni_v[q] for q in f_])
    except ValueError: continue
    YF[k_f] = len(YF)
    ff.material_index = mi_bas; ff.smooth = True
    for l in ff.loops: l[uvl].uv = tuple(u)
bm.to_mesh(ME); bm.free(); ME.update()
# süslerin yüzü öne baksın (sarma yönü): yüz normali dünyada +y'ye ya da göz merkezinden dışa
bm = bmesh.new(); bm.from_mesh(ME); bm.faces.ensure_lookup_table(); ters = []
ESIN = {YF0 + YF[k]: YF0 + YF[e] for k, e in enumerate(IKIZ) if e >= 0 and k in YF and e in YF}   # ikiz yüz -> asıl yüz
for f_ in bm.faces:
    if f_.verts[0].index < N_DERI or f_.index in ESIN: continue
    c3 = dunya(np.array([f_.calc_center_median()[:]]))[0]; nw = MW3 @ np.array(f_.normal[:])
    yan, tur_ = ROL[f_.verts[0].index - N_DERI]; g = GZ[yan]
    if tur_ == 'kabuk_ikiz': continue   # aslının tersi kalır
    if tur_ in ('iris', 'ak'): dis = c3 - g['mer']
    elif tur_ == 'duvar': v_ = c3 - g['mer']; dis = -(v_ - (v_ @ g['eks']) * g['eks'])   # duvar badem açıklığının içine baksın
    else: dis = np.array([0, 1., 0])
    if nw @ dis < 0: ters.append(f_)
tset = set(f_.index for f_ in ters); ters += [bm.faces[i] for i, e in ESIN.items() if e in tset]   # ikiz, eşi dönerse o da döner (hep ters kalır)
bmesh.ops.reverse_faces(bm, faces=ters); bm.to_mesh(ME); bm.free(); ME.update()
R['ters_cevrilen'] = len(ters)
n3 = len(ME.vertices); REST = dunya(np.array([v.co[:] for v in ME.vertices]))
ROLA = [None] * N_DERI + ROL

# ---- normaller ----
VN = np.array([v.normal[:] for v in ME.vertices]); CN = np.array([c.vector[:] for c in ME.corner_normals])
g0 = list(GZ.values())[0]; mx, mz, rr_ = abs(g0['mer'][0]), g0['mer'][2], g0['r']
bant = set(np.where((np.abs(REST[:n0, 0]) < mx - .35 * rr_) & (REST[:n0, 2] > mz - 1.8 * rr_) & (REST[:n0, 2] < mz + .9 * rr_) & (REST[:n0, 1] > g0['mer'][1] - .3 * rr_) & BAS[:n0])[0].tolist())
ORT = {}
for li, l in enumerate(ME.loops):
    v = l.vertex_index
    if v in bant: ORT[v] = ORT.get(v, 0) + CN[li]
DUVAR_KENAR = {}
for yan, g in GZ.items():
    dv = [v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'duvar')]
    for k, v in enumerate(dv): DUVAR_KENAR[v] = g['kenar_i'][k // 2]
yn = []
for li, l in enumerate(ME.loops):
    v = l.vertex_index
    if v < n0: q = ORT[v] if v in bant else CN[li]   # burun kökü: köşe normalleri birleşir (keskin kenar çizgisi kalkar)
    elif v < N_DERI:
        yan, t_ = YD.get(v, (None, None))
        if yan is None or v not in NIP: q = VN[v]
        else:
            A2 = GZ[yan]['badem']; dA = np.min(np.hypot(A2[:, 0] - REST[v, 0], A2[:, 1] - REST[v, 2]))
            w = float(np.clip(1 - dA / (.45 * GZ[yan]['r']), 0, 1)); q = w * VN[v] + (1 - w) * NIP[v]
    else:
        yan, t_ = ROLA[v]; g = GZ[yan]
        if t_ == 'duvar': q = VN[DUVAR_KENAR[v]]   # duvar ten gibi gölgelensin (kendi normali yana bakıyor, koyu çizgi gibi okunuyordu)
        elif t_ in ('iris', 'ak'): q = MI[:3, :3] @ ((REST[v] - g['mer']) / np.linalg.norm(REST[v] - g['mer']))   # küre normali (yerel)
        else: q = VN[v]
    yn.append(tuple(q / max(np.linalg.norm(q), 1e-9)))
ME.normals_split_custom_set(yn)

# ---- anahtarlar ----
REST0 = REST[:n0]
def benzerlik(Pa, Pb):   # Pb ≈ s R Pa + t
    ca, cb = Pa.mean(0), Pb.mean(0); A_, B_ = Pa - ca, Pb - cb; U, S, Vt = np.linalg.svd(A_.T @ B_)
    d = np.sign(np.linalg.det(Vt.T @ U.T)); Dm = np.diag([1, 1, d]); Rm = Vt.T @ Dm @ U.T
    s = (S * np.diag(Dm)).sum() / max((A_ ** 2).sum(), 1e-12); return lambda P: (s * (Rm @ (P - ca).T)).T + cb
def aci(g, P):  # dikey düzlemde göz merkezine göre açı (derece; 90 tepe)
    d = P - g['mer']; return np.degrees(np.arctan2(d[:, 2], d[:, 1]))
KAS_E = {}
for yan, g in GZ.items():
    m = ADA[g['kas']]['m']; q = np.where(m)[0]; x = REST0[q, 0]; ax = np.abs(x); s_ = (ax - ax.min()) / max(np.ptp(ax), 1e-6)
    KAS_E[yan] = (q, s_)
def anahtar(Pk, nm_=''):
    P = REST.copy(); P[:n0] = Pk
    d_old = Pk - REST0
    for i, (yan, t_) in YD.items():
        if i in BAR: ixp, ww = BAR[i]; P[i] = REST[i] + ww @ d_old[ixp]
    for yan, g in GZ.items():
        dv = np.array([v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'duvar')]); ki = np.array(g['kenar_i'])
        P[dv] = REST[dv] + np.repeat(P[ki] - REST[ki], 2, axis=0)   # duvar badem kenarıyla birlikte
    for yan, g in GZ.items():
        km = ADA[g['kubbe']]['m']
        if nm_ == 'gozler_iri': P[np.where(km)[0]] = REST0[km]   # büyüyen küre yeni göz yuvasının alt kenarından taşıyordu: iri gözü kaş ve kapak verir
        f_ = benzerlik(REST0[km], P[np.where(km)[0]])
        idx = [v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'iris')]
        P[idx] = f_(REST[idx])
        ak_ = [v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'ak')]; P[ak_] = f_(REST[ak_])   # iris deliği tıkacı: dönüşü izler, kapakla içeri çekilmez
        # kapak kenarı: üst kabuğun en alt açısı, alt kabuğun en üst açısı
        uq = np.concatenate([np.where(ADA[i]['m'])[0] for i in g['ust_k']]); lq = np.concatenate([np.where(ADA[i]['m'])[0] for i in g['alt_k']])
        ue = aci(g, Pk[uq]).min(); le = aci(g, Pk[lq]).max()
        ue0 = aci(g, REST0[uq]).min(); le0 = aci(g, REST0[lq]).max()
        # kapağın arkasında kalan iris ve parıltı köşeleri kürenin içine çekilir: seyrek kabuk ızgarasında (20 × 6) parıltı kapalı
        # kapağın yüzünden ince açık çizgi olarak görünüyordu (kapak.py'nin eski göz içeriği için yaptığı gibi)
        if ue < ue0 - .5 or le > le0 + .5:
            ia = np.array(idx); v_ = P[ia] - g['mer']; th = aci(g, P[ia]); L_ = np.linalg.norm(v_, axis=1)
            # yumuşak geçiş (kapak kenarının 6 derece önünden başlar): basamak gibi çekilince kapak kenarında iris yüzleri katlanıp ters dönüyordu
            tt = np.zeros(len(ia))
            if ue < ue0 - .5: tt = np.maximum(tt, np.clip((th - (ue - 6)) / 4, 0, 1))
            if le > le0 + .5: tt = np.maximum(tt, np.clip(((le + 6) - th) / 4, 0, 1))
            # parıltılar 0,97 r'ye, iris diski yalnız kubbe hizasının hemen altına (derin çekilince disk katlanıp ters dönüyordu)
            hedef_ = np.where(np.linalg.norm(REST[ia] - g['mer'], axis=1) > g['r'] + .00045, .97 * g['r'], g['r'] - .00005)
            L2_ = L_ * (1 - tt) + np.minimum(L_, hedef_) * tt
            P[ia] = g['mer'] + v_ / L_[:, None] * L2_[:, None]
        for tur_, sinir_ in (('surme', ue), ('alt_cizgi', le)):
            idx = np.array([v for v in range(N_DERI, n3) if ROLA[v] == (yan, tur_)])
            d = REST[idx] - g['mer']; L = np.linalg.norm(d[:, 1:], axis=1); th = aci(g, REST[idx])
            if tur_ == 'surme':
                if ue >= ue0 - .5: continue
                yeni = np.minimum(th, ue + 3)
            else:
                if le <= le0 + .5: continue
                yeni = np.maximum(th, le - 3)
            # Kapandıkça çizginin uçları göz küresinin enine çekilir ve küreye sarılır: uçlar kürenin yanından taşınca kapalı kapağın
            # köşesinden dışarı ince çizgi uzuyordu (r720, 2026-12-23).
            t = np.clip((ue0 - ue) / (ue0 + 14), 0, 1) if tur_ == 'surme' else np.clip((le - le0) / (-14 - le0), 0, 1)
            dx = REST[idx, 0] - g['mer'][0]; uc = np.where(dx > 0, max(dx.max(), 1e-9), max(-dx.min(), 1e-9))   # iki uç ayrı: iç köşe daha kısa
            dxn = dx * (1 - t + t * np.minimum(1., .93 * g['r'] / uc)); P[idx, 0] = g['mer'][0] + dxn
            kure = np.sqrt(np.maximum((1.062 * g['r']) ** 2 - dxn ** 2, 0)); rL = np.maximum(L, 1.06 * g['r']) * (1 - t) + kure * t   # kapalıyken küreye yatar, köşede ten altına iner
            if tur_ == 'surme':   # uçlar (son %18) kapandıkça kürenin içine iner: 3/4 bakışta kapalı gözün dış ucunda koyu dikey çizgi kalıyordu (r834)
                uc_ = np.clip((np.abs(dx) / uc - .82) / .18, 0, 1) * t; ic_ = np.sqrt(np.maximum((.97 * g['r']) ** 2 - dxn ** 2, 0)); rL = rL * (1 - uc_) + np.minimum(rL, ic_) * uc_
            P[idx, 1] = g['mer'][1] + rL * np.cos(np.radians(yeni)); P[idx, 2] = g['mer'][2] + rL * np.sin(np.radians(yeni))
        # kaş: eski kaşın aynı boy konumundaki (s) ortalama hareketi
        q, s_ = KAS_E[yan]; dq = Pk[q] - REST0[q]
        if np.abs(dq).max() > 1e-7:
            idx = [v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'kas')]; ss = np.array(g['kas_s'])[:, 0]
            for k, v in enumerate(idx):   # x, z eski kaştan; y alın yüzeyine yeniden oturur (kaş tene gömülmesin, havada kalmasın)
                w = np.exp(-((s_ - ss[k]) / .12) ** 2); w /= w.sum(); dd_ = w @ dq
                x1, z1 = REST[v, 0] + dd_[0], REST[v, 2] + dd_[2]
                h0 = bvh_d.ray_cast(Vector((REST[v, 0], REST[v, 1] + .25, REST[v, 2])), Vector((0, -1, 0)))
                h1 = bvh_d.ray_cast(Vector((x1, REST[v, 1] + .25, z1)), Vector((0, -1, 0)))
                y1 = REST[v, 1] + (h1[0][1] - h0[0][1] if h0[0] is not None and h1[0] is not None else dd_[1])
                P[v] = (x1, y1, z1)
    d = P - REST
    # Ağız ve yanak anahtarları (gülümse, sırıt, yanak şişir…) göz çevresindeki teni de oynatıyordu: kapalı kapakla birlikte (göz kırpıp
    # gülümseme) ten kabuğun kenarını açıp kapak ucunda koyu çizgi ve alt kenarda tırtık bırakıyordu (r720, 2026-12-23). Göz anahtarı
    # olmayanlarda göz merkezinin 1,35 r'sine kadar ten oynamaz, 2,1 r'de tam oynar.
    if not nm_.startswith(('kirp', 'kisik', 'bak_', 'gozler', 'kas_')):
        w = np.ones(len(P))
        for g in GZ.values():
            dd = np.linalg.norm(REST - g['mer'], axis=1) / g['r']; t = np.clip((dd - 1.35) / .75, 0, 1); w = np.minimum(w, t * t * (3 - 2 * t))
        d = d * w[:, None]
    for yan, g in GZ.items():   # duvar kenarın yer değişimini birebir alır (ağız anahtarı sönümü de kenarınki); kabuk ikizi aslını
        dv = np.array([v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'duvar')]); ki = np.array(g['kenar_i'])
        d[dv] = np.repeat(d[ki], 2, axis=0)
        kv_ = np.array([v for v in range(N_DERI, n3) if ROLA[v] == (yan, 'kabuk_ikiz')])
        if len(kv_): d[kv_] = d[np.array(g['kabuk_kaynak'])]
    d[np.abs(d).max(1) < 2e-7] = 0; return REST + d
OB.shape_key_add(name='Basis', from_mix=False)
for nm, Pk in ESKI:
    P = anahtar(Pk, nm); sk = OB.shape_key_add(name=nm, from_mix=False); sk.data.foreach_set('co', yerel(P).ravel()); sk.value = 0
    dd = np.linalg.norm(P - REST, axis=1); R['anahtar'][nm] = dict(kose=int((dd > 0).sum()), en_cok_mm=round(float(dd.max()) * 1000, 2), yeni_kose=int((dd[n0:] > 0).sum()))
R['ucgen'] = int(sum(len(p_.vertices) - 2 for p_ in ME.polygons))
print('goz', R['goz'], 'ucgen', R['ucgen'])
sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
if out != '-':
    bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
        apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
        use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
        bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False, use_mesh_edges=False)
json.dump(R, open(rap, 'w'), indent=1, default=lambda o: o.tolist() if hasattr(o, 'tolist') else str(o)); print('BITTI')
