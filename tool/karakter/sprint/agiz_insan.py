# Güçlü ve Uzun: ağız ve çene, Sprint'in ağız yapısıyla (2026-12-23). Girdi kapak.py çıktısı (gövde ağında kapak/kaş/göz anahtarları).
# Kullanım (bpy 5.x): python3 -I agiz_insan.py <giris.fbx> <govde_agi> <atlas.png> <cikis.fbx|-> <rapor.json>
# Gerekli: scipy, Pillow, triangle (pip install triangle; kısıtlı Delaunay).
#  - Alt yüz (burun altından çeneye, yanakların dönüşüne kadar) silinip tek parça yeniden örülür: ağız çevresinde düzenli halkalar,
#    dışta dikişe kısıtlı Delaunay. Dikiş yüzün yana ve çene altına döndüğü yerde. Biçim eski yüzeye yaslanır (çift harmonik düzgünlük
#    + eski derinliğe yakınlık): profil ve kimlik kalır, eski kıvrımlar, ağız yarığı ve yama izleri gider.
#  - Yeni ağız katmanları (Sprint gibi tenin 1-3 mm önünde ızgaralar): üst ve alt dudak, koyu ağız içi, üst ve alt diş, dil.
#    Dudak hattı eğrileri (üst U(t), alt L(t), köşeler) ifadeye göre değişir; açılan ağızda çene teni iner, katmanlar yeni yüzeye oturur.
#  - Ağız anahtarları Sprint'teki adlarla: gulumse, sirit_sol/sag, dudak_buk, agiz_ac, bagir, sasir, dis_sik, yanak_sis.
#    Eski anahtarlar (kapak, kısık göz, kaş, bakış) yeni deriye altındaki eski yüzeyden taşınır.
#  - Üçgen bütçesi: gövde ağı kapak.py çıktısının üçgen sayısını aşmaz (Güçlü 12424, Uzun 12310).
#  - Normaller: yeni deri ve dikişin iki halkası geometri normaline geçer; katman köşelerinin normali altlarındaki ten normali (Unity
#    şekil anahtarında taban normalini kullanır; sıfır yükseklikli katmanın kendi normali anlamsız).
import sys, os, json, math, bpy, bmesh, numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from PIL import Image
src, ad, atlas, out, rap = sys.argv[1:6]
R = {'anahtar': {}}
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
OB = bpy.data.objects[ad]; ME = OB.data
MW = np.array(OB.matrix_world); MI = np.linalg.inv(MW)
def dunya(L): return (np.c_[L, np.ones(len(L))] @ MW.T)[:, :3]
def yerel(P): return (np.c_[P, np.ones(len(P))] @ MI.T)[:, :3]
ESKI = []
if ME.shape_keys:
    for kb in ME.shape_keys.key_blocks[1:]: ESKI.append((kb.name, dunya(np.array([d.co[:] for d in kb.data]))))
    OB.shape_key_clear()
TX = np.array(Image.open(atlas).convert('RGB')).astype(float); TH, TW = TX.shape[:2]
CN0 = np.array([c.vector[:] for c in ME.corner_normals])   # içe aktarılan (özel) normaller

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
    col = TX[np.clip(((1 - uv[:, 1]) * TH).astype(int), 0, TH - 1), np.clip((uv[:, 0] * TW).astype(int), 0, TW - 1)]
    gi = OB.vertex_groups['head'].index
    hw = np.array([max([g.weight for g in v.groups if g.group == gi] or [0]) for v in ME.vertices])
    return co, uv, isl, col, hw
co, uv, isl, col, hw = diziler(); n0 = len(co)
ids = [i for i in np.unique(isl) if hw[isl == i].mean() > .5]; bas = max(ids, key=lambda i: (isl == i).sum()); BAS = isl == bas
FC = [list(p.vertices) for p in ME.polygons]
def ss(e0, e1, x): t = np.clip((x - e0) / (e1 - e0), 0, 1); return t * t * (3 - 2 * t)
def pencere(t, t0, t1, yum=.06): return ss(t0, t0 + yum, t) * (1 - ss(t1 - yum, t1, t))
def hucre(renk):   # atlasın 24'lük ızgarasında renge en yakın düz hücrenin UV ortası
    best = (1e9, None); s = TH // 24
    for i in range(24):
        for j in range(24):
            c = TX[i * s + s // 4:(i + 1) * s - s // 4, j * s + s // 4:(j + 1) * s - s // 4].reshape(-1, 3)
            if c.std(0).mean() > 3: continue
            d = np.linalg.norm(c.mean(0) - renk)
            if d < best[0]: best = (d, np.array([(j + .5) / 24, 1 - (i + .5) / 24]))
    return best[1]

# ---- eski dudakları ölç ----
PEMBE = np.array([209, 160, 142])
# eski dudak: atlasın dudak hücresinde (24'lük ızgarada satır 16-17, sütun 20-21; tip atlasının (2,4) hücresi) UV'si olan baş köşeleri
hs_, hc_ = ((1 - uv[:, 1]) * 24).astype(int), (uv[:, 0] * 24).astype(int)
DUDAK_HUCRE = (hs_ >= 16) & (hs_ <= 17) & (hc_ >= 20) & (hc_ <= 21)
dud = np.where(BAS & DUDAK_HUCRE)[0]
P_ = co[dud]; W = float(np.abs(P_[:, 0]).max()) * 1.06
orta = P_[np.abs(P_[:, 0]) < .2 * W]; ZU = float(orta[:, 2].min())        # üst dudağın alt kenarı (ortada)
kose = P_[np.abs(P_[:, 0]) > .8 * np.abs(P_[:, 0]).max()]; ZK = float(kose[:, 2].min())   # köşe: dış uçtaki pembe köşelerin en altı (taç kanatları değil)
YF = float(P_[:, 1].max())
ZC = ZU - .1 * W                                                         # dudak hattı (ortada), köşeler ZK
R['olcu'] = dict(W=W, ZU=ZU, ZK=ZK, ZC=ZC, YF=YF)
print('olcu', R['olcu'])
# Ağız genişliği: eski heykel ağız yüze göre dardı (Güçlü'nün çenesi geniş). Yarı genişlik WA = W × GEN (Güçlü 1,35, Uzun 1,15).
GEN = float(os.environ.get('AGIZ_GEN', 1.35 if 'guclu' in os.path.basename(src) else 1.15 if 'uzun' in os.path.basename(src) else 1.0)); WA = W * GEN; R['olcu']['WA'] = WA

# ---- eski ağız boyası tene döner: pembe taç ve dudak köşelerindeki açık "diş" üçgenleri (tırtıklı görünüyordu). Ten UV'si, rengi
# atlasın ten hücresine (221,179,151; Unity oyuncunun ten rengine boyar) yakın, ağzın yanındaki bir baş yüzünden.
TEN = np.array([221, 179, 151])
def ten_mi(c): return np.abs(c - TEN).max() <= 8
Lp = ME.uv_layers.active.data; hedef = np.array([2.2 * W, YF, ZC + .6 * W]); best = (1e9, None)
for p in ME.polygons:
    v = list(p.vertices)
    if not BAS[v[0]]: continue
    u = np.mean([Lp[li].uv[:] for li in p.loop_indices], 0); c = TX[int(np.clip((1 - u[1]) * TH, 0, TH - 1)), int(np.clip(u[0] * TW, 0, TW - 1))]
    if not ten_mi(c): continue
    d = np.linalg.norm(co[v].mean(0) - hedef)
    if d < best[0]: best = (d, u)
UV_TEN = best[1]; boyanan = 0
for p in ME.polygons:
    v = list(p.vertices)
    if not BAS[v[0]]: continue
    c3 = co[v].mean(0)
    rz = 1.25 * W if c3[2] > ZC else 1.7 * W   # yukarıda burun deliklerine değmesin
    if (c3[0] / (2.3 * W)) ** 2 + ((c3[2] - ZC) / rz) ** 2 > 1 or c3[1] < YF - .035: continue
    if all(ten_mi(col[i]) for i in v): continue
    for li in p.loop_indices: Lp[li].uv = tuple(UV_TEN)
    boyanan += 1
R['ten_uv'] = UV_TEN.tolist(); R['boyanan_yuz'] = boyanan

# ---- alt yüz yeniden kurulur (2026-12-23, koordinatör: yama kenarını silerek değil, alt yüzü tek parça temiz topolojiyle) ----
# Burun altından çeneye ve yanakların dönüşüne kadar başın öne bakan yüzleri silinir; eski köşeler gövdede bağsız kalır (sıra bozulmasın:
# kapak, kaş, bakış anahtarları aynı köşelere yazılır). Silinen bölgenin içinde kalıp ana deriye bağlı olmayan parçalar (ağız torbası,
# kıvrım adacıkları) da gider. Dikiş, yüzün yana ve çene altına döndüğü yerde kalır (önden bakınca kenarda, ışıkta görünmez).
# Yeni deri: ağız elipsinden C eğrisine kadar düzenli halkalar (ağız çevresinde halka akışı), C ile dikiş arasında kısıtlı Delaunay
# (Shewchuk Triangle, 'pip install triangle'; dikiş kenarlarına yeni nokta konmaz, eski üçgenlerle birebir dikilir). Yükseklik çift
# harmonik (Δ²y = 0, önden izdüşümde kotanjant), dikişin dışındaki halkalar sabit: komşu deriyle eğim de süreklidir.
import triangle as tr
N_ESKI = n0
MW3 = MW[:3, :3]
YAN = 3.6 * W
def ust_z(x):     # üst sınır: burun altında, burun kanatlarının dışında yanağa doğru yükselir
    return ZC + W * (1.05 + .9 * ss(1.4, 2.8, abs(x) / W))
def D_ic(c3, nw):
    x, z = c3[0], c3[2]
    if c3[1] < YF - .09 or abs(x) > YAN or z > ust_z(x): return False
    if nw[1] < .3 and (z < ZC - 1.2 * W or abs(x) > 2.4 * W): return False   # yana ve çene altına dönen yüzler kalır (dikiş orada); içerideki kıvrım altları gider
    return ((x / YAN) ** 2 + ((z - ZC) / (3.2 * W)) ** 2 < 1) if z < ZC else True
def dunya_n(f):
    nw = MW3 @ np.array(f.normal[:]); return nw / max(np.linalg.norm(nw), 1e-12)
bm = bmesh.new(); bm.from_mesh(ME); bm.verts.ensure_lookup_table(); bm.faces.ensure_lookup_table()
bas_yuz = [f for f in bm.faces if BAS[f.verts[0].index]]
sil = set(f for f in bas_yuz if D_ic(co[[v.index for v in f.verts]].mean(0), dunya_n(f)))

def kesisir(p1, p2, p3, p4):
    def o(a, b, c): return np.sign((b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]))
    return o(p1, p2, p3) * o(p1, p2, p4) < 0 and o(p3, p4, p1) * o(p3, p4, p2) < 0
def sinir(sil):
    # ana deriden kopan parçaları da sil, dış sınır halkasını bul
    gor = set(); parcalar = []
    for f0 in bas_yuz:
        if f0 in gor or f0 in sil: continue
        yig = [f0]; gor.add(f0); parca = []
        while yig:
            f = yig.pop(); parca.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g not in gor and g not in sil and BAS[g.verts[0].index]: gor.add(g); yig.append(g)
        parcalar.append(parca)
    ana = max(parcalar, key=len); sil = sil | set(f for pc in parcalar if pc is not ana for f in pc)
    kom = {}
    for f in sil:
        for e in f.edges:
            if any(ff not in sil and BAS[ff.verts[0].index] for ff in e.link_faces):
                a_, b_ = e.verts[0].index, e.verts[1].index
                if b_ not in kom.get(a_, []): kom.setdefault(a_, []).append(b_); kom.setdefault(b_, []).append(a_)
    halkalar = []; gez = set()
    for s0 in kom:
        if s0 in gez: continue
        h = [s0]; gez.add(s0); onc = None; c_ = s0
        while True:
            sonra = [q for q in kom[c_] if q != onc and q not in gez]
            if not sonra: break
            onc, c_ = c_, sonra[0]; h.append(c_); gez.add(c_)
        halkalar.append(h)
    B = max(halkalar, key=lambda h: np.ptp(co[h][:, 0]) * np.ptp(co[h][:, 2]))
    # sorunlu köşeler: ikiden çok sınır kenarı (kelebek), ya da önden izdüşümde kesişen sınır kenarları
    kotu = set(v for v in B if len(kom[v]) > 2)
    P2 = co[B][:, [0, 2]]; nb = len(B)
    for i in range(nb):
        for j in range(i + 2, nb):
            if i == 0 and j == nb - 1: continue
            if kesisir(P2[i], P2[(i + 1) % nb], P2[j], P2[(j + 1) % nb]): kotu |= {B[i], B[(i + 1) % nb], B[j], B[(j + 1) % nb]}
    return sil, B, halkalar, kotu
for tur in range(12):
    sil, B, halkalar, kotu = sinir(sil)
    if not kotu and len(halkalar) == 1: break
    ek = set(f for v in kotu for f in bm.verts[v].link_faces if BAS[f.verts[0].index]) - sil
    for h in halkalar:
        if h is not B: ek |= set(f for v in h for f in bm.verts[v].link_faces if BAS[f.verts[0].index])
    sil = sil | ek
R['yama'] = dict(silinen_yuz=len(sil), tur=tur, halka=[len(h) for h in halkalar], sorunlu=len(kotu))
print('yama', R['yama'])
assert not kotu and len(halkalar) == 1, 'dikiş halkası temiz değil'
# referans yön: dikişe komşu eski yüzlerin yerel normali (yeni yüzler aynı yöne sarılır)
# eski yüzey (silmeden önce, dünya ekseninde): yeni derinin biçimi buna yaslanır (kimlik ve profil korunur), kıvrımlar düzleşir
POLY_ESKI = [[v.index for v in f.verts] for f in bas_yuz]; CO_ESKI = co.copy()
BVH_ESKI = BVHTree.FromPolygons([Vector(p_) for p_ in co], POLY_ESKI)
kom_eski = [f for v in B for f in bm.verts[v].link_faces if f not in sil and BAS[f.verts[0].index]]
N_REF = np.mean([f.normal[:] for f in kom_eski], 0)
bmesh.ops.delete(bm, geom=list(sil), context='FACES_ONLY')   # köşe ve kenarlar kalır (sıra bozulmasın); yüzsüz köşe dışa aktarımda düşer
bm.verts.ensure_lookup_table(); BVS = {v: bm.verts[v] for v in range(N_ESKI)}
PB = co[B]; NB = len(B)
P2B = PB[:, [0, 2]]
alanB = .5 * np.sum(P2B[:, 0] * np.roll(P2B[:, 1], -1) - np.roll(P2B[:, 0], -1) * P2B[:, 1])
if alanB < 0: B = B[::-1]; PB = PB[::-1]; P2B = P2B[::-1]
def icinde_mi(p, P):
    x, y = p; c = False; n_ = len(P)
    for i in range(n_):
        x1, y1 = P[i]; x2, y2 = P[(i + 1) % n_]
        if (y1 > y) != (y2 > y) and x < x1 + (y - y1) * (x2 - x1) / (y2 - y1): c = not c
    return c
def seg_uzak(p, P):
    a_ = P; b_ = np.roll(P, -1, 0); ab = b_ - a_; t = np.clip(((p - a_) * ab).sum(1) / np.maximum((ab * ab).sum(1), 1e-14), 0, 1)
    return np.sqrt((((a_ + ab * t[:, None]) - p) ** 2).sum(1)).min()
# C eğrisi: ağzın çevresinde elips; her yönde dikişe en az PAY kadar uzak kalacak şekilde içe çekilir
NC = 26; KH = 2; th = 2 * np.pi * np.arange(NC) / NC
EA, EB = WA * 1.06, .30 * W                  # ağız elipsi (dudak katmanlarının altında)
RX, RU, RD = WA + 1.0 * W, .80 * W, 1.45 * W
PAY = .32 * W
f_ = np.ones(NC)
def C_nok(f_):
    return np.c_[RX * f_ * np.cos(th), ZC + np.where(np.sin(th) > 0, RU, RD) * f_ * np.sin(th)]
for _ in range(60):
    C2 = C_nok(f_); kot = np.array([(not icinde_mi(c, P2B)) or seg_uzak(c, P2B) < PAY for c in C2])
    if not kot.any(): break
    f_[kot] *= .96; f_ = np.minimum(f_, (np.roll(f_, 1) + np.roll(f_, -1)) / 2 + .04)
C2 = C_nok(f_)
R['C'] = dict(f_en_az=round(float(f_.min()), 3), kotu=int(kot.sum()))
E2 = np.c_[EA * np.cos(th), ZC + EB * np.sin(th)]
yb = float(np.mean(PB[:, 1]))
# kısıtlı Delaunay: C ile dikiş arasındaki halka
seg = [(i, (i + 1) % NC) for i in range(NC)] + [(NC + i, NC + (i + 1) % NB) for i in range(NB)]
T = tr.triangulate(dict(vertices=np.r_[C2, P2B], segments=np.array(seg), holes=np.array([[0, ZC]])), 'pYq20')
TV, TT = T['vertices'], T['triangles']
assert np.allclose(TV[:NC + NB], np.r_[C2, P2B]), 'Triangle giriş köşelerinin sırasını bozdu'
uvl = bm.loops.layers.uv.active; dl = bm.verts.layers.deform.verify()
mi_bas = int(np.bincount([p.material_index for p in ME.polygons if BAS[p.vertices[0]]]).argmax())
# ağırlıklar: dikişin en yakın dört köşesinden ters uzaklıkla
AG_B = [dict(BVS[v][dl]) for v in B]
def yv(x, z):
    p3 = np.array([x, yb, z]); v = bm.verts.new(tuple(yerel(p3[None])[0]))
    d = np.sqrt(((P2B - (x, z)) ** 2).sum(1)) + 1e-6; en = np.argsort(d)[:4]; w = 1 / d[en] ** 2; w /= w.sum()
    ag = {}
    for k_, wk in zip(en, w):
        for g, x_ in AG_B[k_].items(): ag[g] = ag.get(g, 0) + wk * x_
    for g, x_ in ag.items():
        if x_ > 1e-4: v[dl][g] = x_
    return v
YUZLER = []     # hepsi önden izdüşümde saat yönünün tersine (xz); sarma yönü tek seferde, çoğunluğa göre seçilir
def yuz(vs): YUZLER.append(vs); return 1
halka = []
for k_ in range(KH + 1):
    t = k_ / KH; P = E2 + (C2 - E2) * t
    halka.append([yv(x, z) for x, z in P])
merkez = yv(0, ZC)
for i in range(NC): yuz([merkez, halka[0][i], halka[0][(i + 1) % NC]])
for k_ in range(KH):
    for i in range(NC): yuz([halka[k_][i], halka[k_ + 1][i], halka[k_ + 1][(i + 1) % NC], halka[k_][(i + 1) % NC]])
TVV = halka[KH] + [BVS[v] for v in B] + [yv(x, z) for x, z in TV[NC + NB:]]
for t_ in TT: yuz([TVV[i] for i in t_])
def newell(vs):
    P = np.array([v.co[:] for v in vs]); nr = np.zeros(3)
    for i in range(len(P)): nr += np.cross(P[i], P[(i + 1) % len(P)])
    return nr
oy = sum(np.sign(newell(vs) @ N_REF) for vs in YUZLER); TERS = oy < 0
say = 0
for vs in YUZLER:
    try: f = bm.faces.new(vs[::-1] if TERS else vs)
    except ValueError: continue
    f.material_index = mi_bas; f.smooth = True
    for l in f.loops: l[uvl].uv = tuple(UV_TEN)
    say += 1
R['yeni_yuz'] = dict(halka=NC * (KH + 1), delaunay=int(len(TT)), steiner=int(len(TV) - NC - NB), kurulan=say, beklenen=NC * (KH + 1) + len(TT))
print('yeni', R['yeni_yuz'], R['C'])
bm.to_mesh(ME); bm.free(); ME.update()
co, uv, isl, col, hw = diziler(); n0 = len(co)
ids = [i for i in np.unique(isl) if hw[isl == i].mean() > .5]; bas = max(ids, key=lambda i: (isl == i).sum()); BAS = isl == bas
KUL = np.zeros(n0, bool)
for p in ME.polygons: KUL[list(p.vertices)] = True
BAS &= KUL
YUZ_KENAR = set(k for p in ME.polygons for k in p.edge_keys)
YAMA = np.zeros(n0, bool); YAMA[N_ESKI:] = True
CN0 = np.array([c.vector[:] for c in ME.corner_normals])

# ---- yükseklik: çift harmonik ----
from scipy.sparse import lil_matrix, csr_matrix
from scipy.sparse.linalg import spsolve
bi = np.where(BAS)[0]; X, Y, Z = co[bi, 0], co[bi, 1], co[bi, 2]
yi = np.where(YAMA)[0]
Wd = {}
for p_ in ME.polygons:
    vs = list(p_.vertices)
    if not BAS[vs[0]]: continue
    for t in range(1, len(vs) - 1):
        tri = (vs[0], vs[t], vs[t + 1])
        for q in range(3):
            i_, j_, k2 = tri[q], tri[(q + 1) % 3], tri[(q + 2) % 3]
            u_ = co[i_, [0, 2]] - co[k2, [0, 2]]; v_ = co[j_, [0, 2]] - co[k2, [0, 2]]
            cr = abs(u_[0] * v_[1] - u_[1] * v_[0]); ct = float(np.clip((u_ @ v_) / max(cr, 1e-12), 0, 20))
            Wd[(i_, j_)] = Wd.get((i_, j_), 0) + .5 * ct; Wd[(j_, i_)] = Wd.get((j_, i_), 0) + .5 * ct
ilgi = set(yi.tolist())
for _ in range(3): ilgi |= set(j_ for (i_, j_) in Wd if i_ in ilgi)
ilgi = sorted(ilgi); ix = {v: k_ for k_, v in enumerate(ilgi)}; NI = len(ilgi)
Lm = lil_matrix((NI, NI))
for (i_, j_), w_ in Wd.items():
    if i_ in ix and j_ in ix and w_ > 0: Lm[ix[i_], ix[j_]] -= w_; Lm[ix[i_], ix[i_]] += w_
Lm = csr_matrix(Lm); L2 = (Lm @ Lm).tocsr()
ys = set(yi.tolist()); bil = np.array([ix[v] for v in yi]); sab = np.array([k_ for k_ in range(NI) if ilgi[k_] not in ys])
yv_ = co[ilgi, 1]
# hedef: eski yüzeyin önden ışınla okunan derinliği; çözüm = çift harmonik düzgünlük + hedefe yakınlık (MU). Uzun dalgalar (çene, yanak,
# dudak hacmi) kalır, kısa dalgalar (eski kıvrımlar, ağız yarığı, yama izleri) düzleşir.
# Aynı isabet, eski anahtarların (kapak, kısık göz, kaş) yeni deriye taşınması için de kullanılır (BAR: eski köşeler ve ağırlıkları).
Y0 = np.zeros(len(yi)); isabet = 0; BAR = []
for k_, v in enumerate(yi):
    h = BVH_ESKI.ray_cast(Vector((co[v, 0], YF + .25, co[v, 2])), Vector((0, -1, 0)))
    if h[0] is not None and h[0][1] > YF - .12:
        Y0[k_] = h[0][1]; isabet += 1
        ix = np.array(POLY_ESKI[h[2]]); dd = np.linalg.norm(CO_ESKI[ix] - np.array(h[0][:]), axis=1); w = 1 / (dd + 1e-5) ** 2
        BAR.append((ix, w / w.sum()))
    else: Y0[k_] = np.nan; BAR.append(None)
YB0 = spsolve(L2[bil][:, bil].tocsc(), -(L2[bil][:, sab] @ yv_[sab]))
var = ~np.isnan(Y0); Y0[~var] = YB0[~var]
MU = float(os.environ.get('AGIZ_MU', 1.5))
from scipy.sparse import diags
# eski ağız yarığının içi hedef alınmaz (dişlerin arkasında çukur kalmasın): orada yalnız düzgünlük
mu_i = MU * (1 - np.exp(-((co[yi, 0] / (1.15 * WA)) ** 2 + ((co[yi, 2] - ZC) / (.45 * W)) ** 2) ** 2))
Yh = spsolve((L2[bil][:, bil] + diags(mu_i)).tocsc(), -(L2[bil][:, sab] @ yv_[sab]) + mu_i * Y0)
R['hedef'] = dict(isabet=isabet, toplam=int(len(yi)), mu=MU, sapma_mm=round(float(np.abs(Yh - Y0).max()) * 1000, 2))
print('hedef', R['hedef'])
R['levha'] = dict(yama_kose=int(len(yi)), en_cok_mm=round(float(np.abs(Yh - co[yi, 1]).max()) * 1000, 2))
D0 = np.zeros((n0, 3)); D0[yi, 1] = Yh - co[yi, 1]
wb = np.where(YAMA[bi], 1.0, 0.0); wt = np.zeros(len(bi))
R['yumusatma_mm'] = round(float(np.abs(D0[:N_ESKI]).max()) * 1000, 2)
co = co + D0
for i, v in enumerate(ME.vertices): v.co = yerel(co[i:i + 1])[0]
ME.update()

# ---- yeni ağız ızgarası ----
# Ağız genişliği: eski heykel ağız yüze göre dardı (Güçlü'nün çenesi geniş). Yarı genişlik WA = W × GEN (Güçlü 1,35, Uzun 1,15).
NT = 26; T = np.linspace(0, 1, NT + 1); XN = -WA + 2 * WA * T
s_ = np.sin(np.pi * T)
U_N = ZK + (ZC - ZK) * s_ ** .7 + .0003 * s_ ** .5; L_N = ZK + (ZC - ZK) * s_ ** .7 - .0003 * s_ ** .5   # dinlenmede ince, yumuşak dudak hattı
KAT = [('ust_dudak', 1, 1), ('alt_dudak', 1, 1), ('koyu', 2, 1), ('ust_dis', 1, 1), ('alt_dis', 1, 1), ('dil', 1, 2)]   # (ad, satır, sütun adımı); üçgen bütçesi: gövde ağı kapak sonrası sayıyı aşmasın, ağız içi dudakların yarı sıklığında
DUDAK = np.array([201, 151, 126])   # tenden koyu ve sıcak; Unity bu hücreyi de ten rengiyle orantılı boyar (PlayerView.TEN_HUCRE)
UVK = {'ust_dudak': hucre(DUDAK), 'alt_dudak': hucre(DUDAK), 'koyu': hucre(np.array([74, 26, 33])),
       'ust_dis': hucre(np.array([248, 248, 246])), 'alt_dis': hucre(np.array([248, 248, 246])), 'dil': hucre(np.array([188, 18, 41]))}
R['katman_uv'] = {k: v.tolist() for k, v in UVK.items()}
def agiz_kur():
    V, F, U, K = [], [], [], []
    for ad_, sat, st in KAT:
        o = len(V); nc = NT // st
        for i in range(nc + 1):
            for j in range(sat + 1): V.append((0, 0, 0)); K.append(ad_)
        for i in range(nc):
            for j in range(sat):
                q = o + i * (sat + 1) + j; F.append((q, q + sat + 1, q + sat + 2, q + 1))
        U += [UVK[ad_]] * ((nc + 1) * (sat + 1))
    me = bpy.data.meshes.new('agiz'); me.from_pydata(V, [], F); uvl = me.uv_layers.new(name=ME.uv_layers.active.name)
    for l in me.loops: uvl.data[l.index].uv = U[l.vertex_index]
    o = bpy.data.objects.new('agiz', me); sc.collection.objects.link(o)
    o.matrix_world = OB.matrix_world.copy(); vg = o.vertex_groups.new(name='head'); vg.add(list(range(len(V))), 1.0, 'REPLACE')
    for p in me.polygons: p.use_smooth = True
    return o, K
mi_bas = int(np.bincount([p.material_index for p in ME.polygons if BAS[p.vertices[0]]]).argmax())
AO, AK = agiz_kur()
bpy.ops.object.select_all(action='DESELECT'); AO.select_set(True); OB.select_set(True); bpy.context.view_layer.objects.active = OB; bpy.ops.object.join()
for p in ME.polygons:
    if p.vertices[0] >= n0: p.material_index = mi_bas
n = len(ME.vertices); YENI = np.arange(n0, n); AK = np.array(AK)
BASn = np.zeros(n, bool); BASn[:n0] = BAS
REST = np.zeros((n, 3)); REST[:n0] = co
FCn = [list(p.vertices) for p in ME.polygons]
def bas_bvh(P): return BVHTree.FromPolygons([Vector(v) for v in P], [f for f in FCn if f[0] < n0 and BAS[f[0]]], all_triangles=False)
def isin(bvh, x, z):
    # Uzun'un dudakları arasında yarık var (ağız hattında baş ağında delik): ışın oradan geçip başın arkasına çarpar. Öndeki yüzey
    # bulunmazsa yakın satırlardan (±1…8 mm) alınır.
    for dz in (0, .001, -.001, .002, -.002, .003, -.003, .004, -.004, .006, -.006, .008, -.008):
        h = bvh.ray_cast(Vector((x, YF + .3, z + dz)), Vector((0, -1, 0)))
        if h[0] is not None and h[0].y > YF - .045: return h[0].y, h[2]
    return None, None

# ---- ağız durumu (Sprint mimik.py ile aynı kurgu, ölçü bu yüze göre) ----
HU, HL = .15 * W, .19 * W; DIS_H = .30 * W   # Sprint'in çizgi dili: ince dudak, dolgunluk az
def agiz_durum(p):
    p = dict(dict(dxL=0, dxR=0, czL=0, czR=0, uc=0, lc=0, kapa=0, ust_h=None, alt_h=0, dil=0, ust_ic=None, yanw=None), **p)
    yw = np.ones_like(T) if p['yanw'] is None else p['yanw']
    x = XN + p['dxL'] * (1 - T) + p['dxR'] * T
    kz = p['czL'] * (1 - T) ** 1.6 + p['czR'] * T ** 1.6; s = np.sin(np.pi * T) ** .7 * yw; sl = np.sin(np.pi * T) ** .55 * yw   # dolgun alt kavis: köşe sivri değil
    U = U_N + kz + p['uc'] * s; L = L_N + kz + p['lc'] * sl
    if p['kapa']: L = L + p['kapa'] * ((U - .0007 * np.sin(np.pi * T) ** .5) - L)
    L = np.minimum(L, U); op = U - L
    if p['ust_h'] is None: u0 = u1 = U
    else:
        w = pencere(T, *p.get('dis_t', (.12, .88)), .2) ** .5; ic = .0005 if p['ust_ic'] is None else p['ust_ic']
        u0 = U - np.minimum(ic, op * .5) * w; u1 = u0 - np.minimum(p['ust_h'] * w, np.maximum(u0 - L, 0) * p.get('ust_cap', .55))
    wl = pencere(T, *p.get('alt_t', (.22, .78)), .1); l0 = L + np.minimum(.0004, op * .2) * wl; l1 = l0 + np.minimum(p['alt_h'] * wl, np.maximum(u1 - l0, 0) * p.get('alt_cap', .45))
    wd = pencere(T, .26, .74, .12); dl = L + np.minimum(p['dil'] * op * np.sqrt(np.maximum(wd, 0)), op * .6)
    # dudak halkası: köşede sıfır, ortada kalın; üstte yay (cupid) tepeleri; açıldıkça incelir
    acik = np.clip((op - .0007) / (.5 * W), 0, 1)
    KP = .0005 * np.sin(np.pi * T) ** .6   # koyu ağız içi dudakların altına biraz taşar: seyrek sütunlarda dudakla arasında ten görünmesin
    bu = np.sin(np.pi * np.clip((x - x[0]) / max(x[-1] - x[0], 1e-6), 0, 1)) ** .65
    tep = np.exp(-((T - .41) / .07) ** 2) + np.exp(-((T - .59) / .07) ** 2) - .8 * np.exp(-((T - .5) / .035) ** 2)
    Vu = U + (HU * bu + .02 * W * tep * bu) * (1 - .3 * acik) * p.get('ince', 1)   # kalp kıvrımı çok hafif
    Vl = L - HL * np.sin(np.pi * T) ** .8 * (1 - .25 * acik) * p.get('ince', 1)
    return dict(x=x, U=U, L=L, katman={'ust_dudak': (Vu, U), 'alt_dudak': (L, Vl), 'koyu': (U + KP, L - KP), 'ust_dis': (u0, u1), 'alt_dis': (l1, l0), 'dil': (dl, L)})
OFS = {'ust_dudak': .0020, 'alt_dudak': .0020, 'koyu': .0016, 'dil': .0022, 'ust_dis': .0034, 'alt_dis': .0030}   # katmanlar arası ≥ 0,7 mm (uzakta derinlik titremesi diş kenarını testere gibi gösteriyordu)
def agiz_konum(d, bvh, P, NRM=None):
    q = n0
    for ad_, sat, st in KAT:
        ust, alt = d['katman'][ad_]
        for i in range(0, NT + 1, st):
            for j in range(sat + 1):
                z = ust[i] + (alt[i] - ust[i]) * j / sat - 1e-5 * j; x = d['x'][i]
                y, nr = isin(bvh, x, z)
                if y is None: y, nr = isin(bvh, x * .9, z)
                if y is None: y, nr = YF - .01, -1
                P[q] = (x, y + OFS[ad_], z)
                if NRM is not None: NRM[q] = nr
                q += 1
NOTR = agiz_durum({}); bvh_r = bas_bvh(REST); NRM_K = np.zeros((n, 3))
agiz_konum(NOTR, bvh_r, REST, NRM_K)
for i in range(n0, n): ME.vertices[i].co = yerel(REST[i:i + 1])[0]
ME.update()

# ---- normaller: yumuşatılan bölge yeniden hesaplanır, katmanlar alttaki tenin normalini alır ----
VN = np.array([v.normal[:] for v in ME.vertices])   # geometri normali (özel normal değil), yerel eksen
ILERI = RN_ = MI[:3, :3] @ np.array([0, 1, 0.]); ILERI = ILERI / np.linalg.norm(ILERI)
FC_BAS = [f for f in FCn if f[0] < n0 and BAS[f[0]]]
WB = np.zeros(n); WB[bi] = wb
# yamanın sınır halkası ve dışındaki ilk halka da geometri normaline (tam / yarı) geçer: yama ile eski deri arasında kırık çizgi görünmesin
halka1 = set(B); dis1 = set()
for e in ME.edges:
    a_, b_ = e.vertices
    if tuple(sorted((a_, b_))) not in YUZ_KENAR: continue
    for u_, w_ in ((a_, b_), (b_, a_)):
        if u_ in halka1 and w_ < N_ESKI and w_ not in halka1 and BAS[w_]: dis1.add(w_)
dis2 = set()
for e in ME.edges:
    a_, b_ = e.vertices
    if tuple(sorted((a_, b_))) not in YUZ_KENAR: continue
    for u_, w_ in ((a_, b_), (b_, a_)):
        if u_ in dis1 and w_ < N_ESKI and w_ not in halka1 and w_ not in dis1 and BAS[w_]: dis2.add(w_)
for v in halka1: WB[v] = 1
for v in dis1: WB[v] = max(WB[v], .66)
for v in dis2: WB[v] = max(WB[v], .33)
# geniş çevrede de geometri normaline geçiş (kıvrım izleri ve yama kenarı ışıkta çizgi gibi okunmasın)
bb = np.where(BAS[:n0])[0]; gx, gz = np.abs(co[bb, 0]) / W, (co[bb, 2] - ZC) / W
gw = np.zeros(len(bb))   # yeni alt yüzde gerek yok: dikiş halkası ve dışındaki halka yeter
WB[bb] = np.maximum(WB[bb], gw)
WB[bi] = np.maximum(WB[bi], wt)
RN = MI[:3, :3]
yeni_n = []
for li, l in enumerate(ME.loops):
    v = l.vertex_index
    if v >= n0:
        f_ = int(NRM_K[v][0])
        q = VN[FC_BAS[f_]].mean(0) if f_ >= 0 else ILERI
        qd = MW[:3, :3] @ q; qd = qd / max(np.linalg.norm(qd), 1e-9)
        if qd[1] < .5: q = q / max(np.linalg.norm(q), 1e-9) + ILERI * (.5 - qd[1]) * 2
    elif WB[v] > 1e-3: q = (1 - WB[v]) * CN0[li] + WB[v] * VN[v]
    else: q = CN0[li]
    yeni_n.append(tuple(q / max(np.linalg.norm(q), 1e-9)))
ME.normals_split_custom_set(yeni_n)

# ---- ten alanları ----
def on_w(P): return ss(YF - .17, YF - .07, P[:, 1])
def alan_cene(P, J, yukari=False):
    w = ss(ZC, ZC - 1.4 * W, P[:, 2]) * np.exp(-(P[:, 0] / (3.6 * W)) ** 2) * on_w(P); w[~BASn] = 0
    d = np.zeros_like(P); d[:, 2] = (J if yukari else -J) * w; d[:, 1] = (0 if yukari else -.25 * J) * w; return d
def alan_yanak(P, yan, a):
    cx = 2.7 * W * (-1 if yan == 'sol' else 1); w = np.exp(-((P[:, 0] - cx) ** 2 + (P[:, 2] - (ZC + 1.3 * W)) ** 2) / (1.1 * W) ** 2) * on_w(P); w[~BASn] = 0
    d = np.zeros_like(P); d[:, 2] = a * w; d[:, 1] = .35 * a * w; return d
def alan_sis(P, yan, a):
    sg = -1 if yan == 'sol' else 1; cx = 2.6 * W * sg; r2 = (P[:, 0] - cx) ** 2 / (1.7 * W) ** 2 + (P[:, 2] - (ZC + .2 * W)) ** 2 / (1.4 * W) ** 2
    w = np.exp(-r2) * on_w(P); w[~BASn] = 0; yon = np.zeros_like(P); yon[:, 0] = .8 * sg; yon[:, 1] = .6
    return yon * (a * w)[:, None]

# ---- anahtarlar ----
k = WA / .0395; kz = 1.3 * W / .0395   # Sprint ölçülerinden bu ağza (yatay k, açılma 1,3 k)
def A_(**p):
    o = {}
    for a_, v in p.items():
        if a_ in ('dxL', 'dxR', 'czL', 'czR', 'uc'): o[a_] = v * k
        elif a_ == 'lc': o[a_] = v * kz
        else: o[a_] = v
    return o
sol_w = np.clip(1.6 * (1 - T), 0, 1); sag_w = np.clip(1.6 * T, 0, 1)
TAN = {
 'gulumse': (A_(dxL=-.008, dxR=.008, czL=.013, czR=.013, uc=.0012, lc=-.004, ust_h=DIS_H * 1.05), [('yanak', y, .0042) for y in ('sol', 'sag')] + [('goz_alti', .3)]),
 'sirit_sol': (A_(dxL=-.008, czL=.015, uc=.001, lc=-.002, yanw=sol_w, ust_h=DIS_H), [('yanak', 'sol', .0045)]),
 'sirit_sag': (A_(dxR=.008, czR=.015, uc=.001, lc=-.002, yanw=sag_w, ust_h=DIS_H), [('yanak', 'sag', .0045)]),
 'dudak_buk': (A_(dxL=-.002, dxR=.002, czL=-.013, czR=-.013, uc=0, kapa=1, ust_h=0), [('cene_yukari', .0018)]),   # düz ve geniş, köşeler aşağı (öpücük gibi büzülmesin)
 'agiz_ac': (A_(dxL=.003, dxR=-.003, czL=-.002, czR=-.002, uc=.002, lc=-.024, ust_h=DIS_H, alt_h=DIS_H * .2, alt_t=(.3, .7), dil=.32), [('cene', .024 * kz * .85)]),
 'bagir': (A_(dxL=-.006, dxR=.006, czL=-.004, czR=-.004, uc=.006, lc=-.042, ust_h=DIS_H * 1.1, alt_h=DIS_H * .22, dil=.3, ust_cap=.35, alt_cap=.15), [('cene', .042 * kz * .9), ('yanak', 'sol', .0013), ('yanak', 'sag', .0013)]),
 'sasir': (A_(dxL=.013, dxR=-.013, czL=-.004, czR=-.004, uc=.006, lc=-.022, ust_h=DIS_H * .6, dil=.25, dis_t=(.18, .82)), [('cene', .022 * kz * .75)]),
 'dis_sik': (A_(dxL=-.007, dxR=.007, czL=.001, czR=.001, uc=.003, lc=-.01, ust_h=.02, ust_ic=.0005, ust_cap=.49, alt_h=.02, alt_cap=.96, alt_t=(.1, .9), dis_t=(.1, .9)), [('yanak', 'sol', .001), ('yanak', 'sag', .001)]),
 'yanak_sis': (A_(dxL=.006, dxR=-.006, kapa=1, ust_h=0), [('sis', 'sol', .016), ('sis', 'sag', .016)]),
}
def eski_fark(Pk):
    d = np.zeros((len(REST), 3)); d[:N_ESKI] = Pk - CO_ESKI
    for k_, v in enumerate(yi):
        if BAR[k_] is not None: d[v] = BAR[k_][1] @ d[BAR[k_][0]]
    return d
KISIK = dict(ESKI).get('kisik')   # gülümsemede göz altı eşlik eder: kapak anahtarı 'kisik'in bir kısmı
def uret(pa, alanlar, TAB=None):
    P = (REST if TAB is None else TAB).copy(); D = np.zeros_like(P)
    for al in alanlar:
        if al[0] == 'cene': D += alan_cene(REST, al[1])
        elif al[0] == 'cene_yukari': D += alan_cene(REST, al[1], True)
        elif al[0] == 'yanak': D += alan_yanak(REST, al[1], al[2])
        elif al[0] == 'sis': D += alan_sis(REST, al[1], al[2])
        elif al[0] == 'goz_alti' and KISIK is not None: D += al[1] * eski_fark(KISIK)
    D[YENI] = 0; P += D; bvh = bas_bvh(P)
    agiz_konum(agiz_durum(pa), bvh, P)
    dd = P - REST; dd[np.abs(dd).max(1) < 2e-7] = 0; return REST + dd
OB.shape_key_add(name='Basis', from_mix=False)
def yaz(nm, P):
    sk = OB.shape_key_add(name=nm, from_mix=False); sk.data.foreach_set('co', yerel(P).ravel()); sk.value = 0
    dd = np.linalg.norm(P - REST, axis=1); R['anahtar'][nm] = dict(kose=int((dd > 0).sum()), en_cok_mm=round(float(dd.max()) * 1000, 2))
for nm, Pk in ESKI:   # kapak, kaş ve göz anahtarları; ağız katmanları dinlenmedeki yerinde
    yaz(nm, REST + eski_fark(Pk))   # yeni deri, altındaki eski yüzeyin hareketini izler (göz kısılınca yanak dikişte kopmaz)
for nm, (pa, al) in TAN.items(): yaz(nm, uret(pa, al))
print(R['anahtar'])
sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
if out != '-':
    bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
        apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
        use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
        bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False, use_mesh_edges=False)
json.dump(R, open(rap, 'w'), indent=1, default=lambda o: o.tolist() if hasattr(o, 'tolist') else str(o)); print('BITTI')
