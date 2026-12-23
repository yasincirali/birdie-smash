# Güçlü ve Uzun: ağız ve çene, Sprint'in ağız yapısıyla (2026-12-23). Girdi kapak.py çıktısı (gövde ağında kapak/kaş/göz anahtarları).
# Kullanım (bpy 5.x): python3 -I agiz_insan.py <giris.fbx> <govde_agi> <atlas.png> <cikis.fbx|-> <rapor.json>
#  - Eski heykel dudakların pembe "taç" boyası (alçak çokgenli, tırtıklı) tene döner; ağız bölgesi (burun altından çeneye) yumuşatılır:
#    baş yüzeyi ikinci dereceden bir yüzeye %65 yaklaştırılır (dudak hacmi hafifçe kalır, kimlik ve orantı korunur).
#  - Yeni ağız katmanları (Sprint gibi tenin 1-2 mm önünde ızgaralar): üst ve alt dudak halkası, koyu ağız içi, üst ve alt diş, dil.
#    Dudak hattı eğrileri (üst U(t), alt L(t), köşeler) ifadeye göre değişir; açılan ağızda çene teni iner, katmanlar yeni yüzeye oturur.
#  - Ağız anahtarları Sprint'teki adlarla: gulumse, sirit_sol/sag, dudak_buk, agiz_ac, bagir, sasir, dis_sik, yanak_sis.
#  - Normaller: yumuşatılan bölge yeniden hesaplanır; katman köşelerinin normali altlarındaki ten normali (Unity şekil anahtarında taban
#    normalini kullanır; sıfır yükseklikli katmanın kendi normali anlamsız).
import sys, os, json, math, bpy, numpy as np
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
dud = np.where(BAS & (np.abs(col - PEMBE).max(1) < 3))[0]
P_ = co[dud]; W = float(np.abs(P_[:, 0]).max()) * 1.06
orta = P_[np.abs(P_[:, 0]) < .2 * W]; ZU = float(orta[:, 2].min())        # üst dudağın alt kenarı (ortada)
kose = P_[np.abs(P_[:, 0]) > .8 * np.abs(P_[:, 0]).max()]; ZK = float(kose[:, 2].min())   # köşe: dış uçtaki pembe köşelerin en altı (taç kanatları değil)
YF = float(P_[:, 1].max())
ZC = ZU - .1 * W                                                         # dudak hattı (ortada), köşeler ZK
R['olcu'] = dict(W=W, ZU=ZU, ZK=ZK, ZC=ZC, YF=YF)
print('olcu', R['olcu'])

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

# ---- ağız bölgesini yumuşat ----
bi = np.where(BAS)[0]; X, Y, Z = co[bi, 0], co[bi, 1], co[bi, 2]
wb = (1 - ss(1.25 * W, 1.8 * W, np.abs(X))) * ss(ZC - 1.8 * W, ZC - 1.3 * W, Z) * (1 - ss(ZC + 1.2 * W, ZC + 1.7 * W, Z) * ss(.5 * W, .2 * W, np.abs(X)) - (1 - ss(.5 * W, .2 * W, np.abs(X))) * ss(ZC + 1.05 * W, ZC + 1.4 * W, Z)) * ss(YF - .05, YF - .025, Y)
wb = np.clip(wb, 0, 1)
# İnce levha dolgusu: bölgedeki köşelerin y'si, ||Δy||² en küçük olacak şekilde çevreden çözülür (Δ: komşu ortalaması farkı, aynı
# yerdeki köşeler tek nokta sayılır). Çevredeki yanak ve çene eğrisi içeri sürer: yüzün kabarıklığı kalır, heykel dudak, taç ve
# dudak altındaki oluk düzleşir.
from scipy.sparse import lil_matrix
from scipy.sparse.linalg import lsqr
anahtar_ = {}
grp = np.zeros(n0, int) - 1
for i in bi:
    kk = tuple(np.round(co[i] / 2e-6).astype(int)); grp[i] = anahtar_.setdefault(kk, len(anahtar_))
NG = len(anahtar_); GY = np.zeros(NG); GW = np.zeros(NG); GX = np.zeros((NG, 3))
for j_, i in enumerate(bi): GY[grp[i]] = co[i, 1]; GW[grp[i]] = max(GW[grp[i]], wb[j_]); GX[grp[i]] = co[i]
kom = [set() for _ in range(NG)]
for e in ME.edges:
    a_, b_ = e.vertices
    if grp[a_] >= 0 and grp[b_] >= 0 and grp[a_] != grp[b_]: kom[grp[a_]].add(grp[b_]); kom[grp[b_]].add(grp[a_])
SER = np.where(GW > 1e-3)[0]; sidx = {g: k_ for k_, g in enumerate(SER)}
satir = set(SER.tolist())
for g in SER: satir |= kom[g]
satir = sorted(satir); M = lil_matrix((len(satir), len(SER))); rhs = np.zeros(len(satir))
for r_, g in enumerate(satir):
    if not kom[g]: continue
    terms = [(g, 1.0)] + [(h, -1.0 / len(kom[g])) for h in kom[g]]
    for h, c_ in terms:
        if h in sidx: M[r_, sidx[h]] += c_
        else: rhs[r_] -= c_ * GY[h]
sol = lsqr(M.tocsr(), rhs, atol=1e-12, btol=1e-12, iter_lim=20000)[0]
GF = GY.copy(); GF[SER] = sol
FIT = GF[grp[bi]]
R['levha'] = dict(serbest=int(len(SER)), en_cok_mm=round(float(np.abs(FIT - Y).max()) * 1000, 2))
KD = .12
yeni = Y + wb * (FIT + KD * (Y - FIT) - Y)
D0 = np.zeros((n0, 3)); D0[bi, 1] = yeni - Y
R['yumusatma_mm'] = round(float(np.abs(D0).max()) * 1000, 2)
co = co + D0
for i, v in enumerate(ME.vertices): v.co = yerel(co[i:i + 1])[0]
ME.update()

# ---- yeni ağız ızgarası ----
NT = 36; T = np.linspace(0, 1, NT + 1); XN = -W + 2 * W * T
s_ = np.sin(np.pi * T)
U_N = ZK + (ZC - ZK) * s_ ** .7 + .00035 * s_ ** .5; L_N = ZK + (ZC - ZK) * s_ ** .7 - .00035 * s_ ** .5
KAT = [('ust_dudak', 3), ('alt_dudak', 3), ('koyu', 6), ('ust_dis', 3), ('alt_dis', 3), ('dil', 4)]
UVK = {'ust_dudak': hucre(PEMBE), 'alt_dudak': hucre(PEMBE), 'koyu': hucre(np.array([74, 26, 33])),
       'ust_dis': hucre(np.array([248, 248, 246])), 'alt_dis': hucre(np.array([248, 248, 246])), 'dil': hucre(np.array([188, 18, 41]))}
R['katman_uv'] = {k: v.tolist() for k, v in UVK.items()}
def agiz_kur():
    V, F, U, K = [], [], [], []
    for ad_, sat in KAT:
        o = len(V)
        for i in range(NT + 1):
            for j in range(sat + 1): V.append((0, 0, 0)); K.append(ad_)
        for i in range(NT):
            for j in range(sat):
                q = o + i * (sat + 1) + j; F.append((q, q + sat + 1, q + sat + 2, q + 1))
        U += [UVK[ad_]] * ((NT + 1) * (sat + 1))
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
HU, HL = .24 * W, .30 * W; DIS_H = .30 * W
def agiz_durum(p):
    p = dict(dict(dxL=0, dxR=0, czL=0, czR=0, uc=0, lc=0, kapa=0, ust_h=None, alt_h=0, dil=0, ust_ic=None, yanw=None), **p)
    yw = np.ones_like(T) if p['yanw'] is None else p['yanw']
    x = XN + p['dxL'] * (1 - T) + p['dxR'] * T
    kz = p['czL'] * (1 - T) ** 1.6 + p['czR'] * T ** 1.6; s = np.sin(np.pi * T) ** .8 * yw
    U = U_N + kz + p['uc'] * s; L = L_N + kz + p['lc'] * s
    if p['kapa']: L = L + p['kapa'] * ((U - .0007 * np.sin(np.pi * T) ** .5) - L)
    L = np.minimum(L, U); op = U - L
    if p['ust_h'] is None: u0 = u1 = U
    else:
        w = pencere(T, *p.get('dis_t', (.14, .86)), .12); ic = .0005 if p['ust_ic'] is None else p['ust_ic']
        u0 = U - np.minimum(ic, op * .5) * w; u1 = u0 - np.minimum(p['ust_h'] * w, np.maximum(u0 - L, 0) * p.get('ust_cap', .55))
    wl = pencere(T, *p.get('alt_t', (.22, .78)), .1); l0 = L + np.minimum(.0004, op * .2) * wl; l1 = l0 + np.minimum(p['alt_h'] * wl, np.maximum(u1 - l0, 0) * p.get('alt_cap', .45))
    wd = pencere(T, .26, .74, .12); dl = L + np.minimum(p['dil'] * op * np.sqrt(np.maximum(wd, 0)), op * .6)
    # dudak halkası: köşede sıfır, ortada kalın; üstte yay (cupid) tepeleri; açıldıkça incelir
    acik = np.clip((op - .0007) / (.5 * W), 0, 1)
    bu = np.sin(np.pi * np.clip((x - x[0]) / max(x[-1] - x[0], 1e-6), 0, 1)) ** .65
    tep = np.exp(-((T - .41) / .07) ** 2) + np.exp(-((T - .59) / .07) ** 2) - .8 * np.exp(-((T - .5) / .035) ** 2)
    Vu = U + (HU * bu + .09 * W * tep * bu) * (1 - .3 * acik) * p.get('ince', 1)
    Vl = L - HL * np.sin(np.pi * T) ** .8 * (1 - .25 * acik) * p.get('ince', 1)
    return dict(x=x, U=U, L=L, katman={'ust_dudak': (Vu, U), 'alt_dudak': (L, Vl), 'koyu': (U, L), 'ust_dis': (u0, u1), 'alt_dis': (l1, l0), 'dil': (dl, L)})
OFS = {'ust_dudak': .0010, 'alt_dudak': .0010, 'koyu': .0012, 'dil': .0016, 'ust_dis': .0020, 'alt_dis': .0022}
def agiz_konum(d, bvh, P, NRM=None):
    q = n0
    for ad_, sat in KAT:
        ust, alt = d['katman'][ad_]
        for i in range(NT + 1):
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
k = W / .0395; kz = 1.3 * k   # Sprint ölçülerinden bu ağza (yatay k, açılma 1,3 k)
def A_(**p):
    o = {}
    for a_, v in p.items():
        if a_ in ('dxL', 'dxR', 'czL', 'czR', 'uc'): o[a_] = v * k
        elif a_ == 'lc': o[a_] = v * kz
        else: o[a_] = v
    return o
sol_w = np.clip(1.6 * (1 - T), 0, 1); sag_w = np.clip(1.6 * T, 0, 1)
TAN = {
 'gulumse': (A_(dxL=-.005, dxR=.005, czL=.008, czR=.008, uc=.0015, lc=-.004, ust_h=DIS_H * 1.05), [('yanak', y, .0024) for y in ('sol', 'sag')]),
 'sirit_sol': (A_(dxL=-.006, czL=.011, uc=.001, lc=-.002, yanw=sol_w, ust_h=DIS_H), [('yanak', 'sol', .003)]),
 'sirit_sag': (A_(dxR=.006, czR=.011, uc=.001, lc=-.002, yanw=sag_w, ust_h=DIS_H), [('yanak', 'sag', .003)]),
 'dudak_buk': (A_(dxL=.006, dxR=-.006, czL=-.007, czR=-.007, uc=.0025, kapa=1, ust_h=0), [('cene_yukari', .0022)]),
 'agiz_ac': (A_(dxL=.003, dxR=-.003, czL=-.002, czR=-.002, uc=.002, lc=-.022, ust_h=DIS_H, alt_h=DIS_H * .55, alt_t=(.3, .7), dil=.32), [('cene', .022 * kz * .68)]),
 'bagir': (A_(dxL=-.007, dxR=.007, czL=-.004, czR=-.004, uc=.006, lc=-.036, ust_h=DIS_H * 1.1, alt_h=DIS_H * .9, dil=.3, ust_cap=.35, alt_cap=.3), [('cene', .036 * kz * .72), ('yanak', 'sol', .0013), ('yanak', 'sag', .0013)]),
 'sasir': (A_(dxL=.013, dxR=-.013, czL=-.004, czR=-.004, uc=.006, lc=-.02, ust_h=DIS_H * .6, dil=.25, dis_t=(.18, .82)), [('cene', .02 * kz * .6)]),
 'dis_sik': (A_(dxL=-.007, dxR=.007, czL=.001, czR=.001, uc=.003, lc=-.01, ust_h=.02, ust_ic=.0005, ust_cap=.49, alt_h=.02, alt_cap=.96, alt_t=(.1, .9), dis_t=(.1, .9)), [('yanak', 'sol', .001), ('yanak', 'sag', .001)]),
 'yanak_sis': (A_(dxL=.006, dxR=-.006, kapa=1, ust_h=0), [('sis', 'sol', .016), ('sis', 'sag', .016)]),
}
def uret(pa, alanlar, TAB=None):
    P = (REST if TAB is None else TAB).copy(); D = np.zeros_like(P)
    for al in alanlar:
        if al[0] == 'cene': D += alan_cene(REST, al[1])
        elif al[0] == 'cene_yukari': D += alan_cene(REST, al[1], True)
        elif al[0] == 'yanak': D += alan_yanak(REST, al[1], al[2])
        elif al[0] == 'sis': D += alan_sis(REST, al[1], al[2])
    D[YENI] = 0; P += D; bvh = bas_bvh(P)
    agiz_konum(agiz_durum(pa), bvh, P)
    dd = P - REST; dd[np.abs(dd).max(1) < 2e-7] = 0; return REST + dd
OB.shape_key_add(name='Basis', from_mix=False)
def yaz(nm, P):
    sk = OB.shape_key_add(name=nm, from_mix=False); sk.data.foreach_set('co', yerel(P).ravel()); sk.value = 0
    dd = np.linalg.norm(P - REST, axis=1); R['anahtar'][nm] = dict(kose=int((dd > 0).sum()), en_cok_mm=round(float(dd.max()) * 1000, 2))
for nm, Pk in ESKI:   # kapak, kaş ve göz anahtarları: yumuşatma farkı eklenir, ağız katmanları dinlenmedeki yerinde
    P = REST.copy(); P[:n0] = Pk + D0; yaz(nm, P)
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
