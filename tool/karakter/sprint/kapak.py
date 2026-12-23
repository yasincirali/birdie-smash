# Göz kapağı şekil anahtarları: Güçlü, Uzun ve maskotlar (2026-12-22, yasin: "Göz kapaklarının da mükemmel gözükmesi gerek her
# açıdan hareketleri de garip durmamalı"). Sprint yüzü için mimik.py; bu betik yalnız kırpma anahtarlarını (kirp_sol/kirp_sag ve
# ~25/~50/~75 ara kareleri) gövde ağına ekler. Eski ilkel kapak (Aksesuar) yandan ve 3/4'ten yüzden kopuk bir tümsekti.
# Kullanım (bpy 5.x): python3 -I kapak.py <giris.fbx> <govde_agi> <tur> <atlas.png> <cikis.fbx> <rapor.json>
#   tur insan   (Güçlü, Uzun): göz akı, iris, parıltı kapak çizgisinde kırpılır; kirpik ve kaş iner (Sprint gibi).
#       maskot  (kedi, tavşan): koyu göz, kapanınca ince bir yarık olarak kalır (kapalı göz çizgisi); parıltı kaybolur.
#       panda   : göz bebeği ve parıltı koyu lekenin içinde kapanır (leke kalır).
#       hamam   (hamamböceği): iri göz küresinin üstüne küreyi saran üst ve alt kapak kabuğu (ten renginde, kenarı koyu)
#               iner/çıkar; kabuk göz küresiyle eş merkezli olduğu için her açıdan küreye oturur.
# Katmanlar her karede baş yüzeyine (yalnız baş adası) önden ışınla yeniden oturur. Koordinatlar dünyada hesaplanır, anahtar yerel
# koordinata çevrilir.
import sys, os, json, math, bpy, bmesh, numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from PIL import Image
src, ad, tur, atlas, out, rap = sys.argv[1:7]
R = {'tur': tur}
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action
OB = bpy.data.objects[ad]; ME = OB.data
if ME.shape_keys: OB.shape_key_clear()
MW = np.array(OB.matrix_world); MI = np.linalg.inv(MW)
TX = np.array(Image.open(atlas).convert('RGB')).astype(float)
KARE = (.25, .5, .75, 1.0)

def diziler():
    lco = np.array([v.co[:] for v in ME.vertices]); co = (np.c_[lco, np.ones(len(lco))] @ MW.T)[:, :3]; n = len(co)
    uv = np.zeros((n, 2)); L = ME.uv_layers.active.data
    for l in ME.loops: uv[l.vertex_index] = L[l.index].uv
    p = list(range(n))
    def f(a):
        while p[a] != a: p[a] = p[p[a]]; a = p[a]
        return a
    for e in ME.edges: a, b = f(e.vertices[0]), f(e.vertices[1]); p[b] = a
    isl = np.unique(np.array([f(i) for i in range(n)]), return_inverse=True)[1]
    H, W = TX.shape[:2]; col = TX[np.clip(((1 - uv[:, 1]) * H).astype(int), 0, H - 1), np.clip((uv[:, 0] * W).astype(int), 0, W - 1)]
    gi = OB.vertex_groups['head'].index
    hw = np.array([max([g.weight for g in v.groups if g.group == gi] or [0]) for v in ME.vertices])
    return co, uv, isl, col, hw

def sinir(m, P, yuzler):
    from collections import Counter
    c = Counter()
    for f in yuzler:
        if not m[f[0]]: continue
        for i in range(len(f)): a, b = f[i], f[(i + 1) % len(f)]; c[(min(a, b), max(a, b))] += 1
    e = np.array([k for k, v in c.items() if v == 1])
    if len(e) == 0:   # kapalı ada (kubbe göz): önden görünen dış çizgi = (x, z) dışbükey zarfı
        from scipy.spatial import ConvexHull
        q = P[np.where(m)[0]][:, [0, 2]]; h = ConvexHull(q).vertices; return np.stack([q[h], q[np.roll(h, -1)]], 1)
    return np.stack([P[e[:, 0]][:, [0, 2]], P[e[:, 1]][:, [0, 2]]], 1)
def zarf(seg, x, ust):
    v = []; x0, z0, x1, z1 = seg[:, 0, 0], seg[:, 0, 1], seg[:, 1, 0], seg[:, 1, 1]
    for xx in np.atleast_1d(x):
        k = (np.minimum(x0, x1) <= xx) & (xx <= np.maximum(x0, x1)) & (np.abs(x1 - x0) > 1e-9)
        if k.any(): z = z0[k] + (xx - x0[k]) / (x1[k] - x0[k]) * (z1[k] - z0[k]); v.append(z.max() if ust else z.min())
        else: uc = seg.reshape(-1, 2); j = np.argmin(np.abs(uc[:, 0] - xx)); v.append(uc[j, 1])
    return np.array(v)

co, uv, isl, col, hw = diziler(); n0 = len(co)
FC = [list(p.vertices) for p in ME.polygons]
ids = [i for i in np.unique(isl) if hw[isl == i].mean() > .5]
bas = max(ids, key=lambda i: (isl == i).sum()); BAS = isl == bas
def bilgi(i):
    m = isl == i; P = co[m]; return dict(i=i, m=m, n=int(m.sum()), mn=P.min(0), mx=P.max(0), c=(P.min(0) + P.max(0)) / 2, renk=col[m].mean(0))
ADA = [bilgi(i) for i in ids if i != bas]
def bas_bvh(P):
    return BVHTree.FromPolygons([Vector(v) for v in P], [f for f in FC if BAS[f[0]]], all_triangles=False)
def yuzey_y(bvh, x, z, y0):
    h = bvh.ray_cast(Vector((x, .8, z)), Vector((0, -1, 0))); return h[0].y if h[0] is not None else y0
bvh0 = bas_bvh(co)

# ---- yanlara göre göz grupları ----
G = {}
for yan, sg in (('sol', -1), ('sag', 1)):
    yi = [b for b in ADA if np.sign(b['c'][0]) == sg and abs(b['c'][0]) > .012]
    if tur == 'insan':
        ust = max(yi, key=lambda b: b['c'][2]); kas = ust                                   # kaş en üstte
        aday = [b for b in yi if b is not kas and b['c'][2] > kas['c'][2] - .07]
        sk = max([b for b in aday if b['renk'].mean() > 150], key=lambda b: b['n'] * np.ptp(co[b['m'], 0]))
        kp = [b for b in aday if b is not sk and b['renk'].mean() < 90 and np.ptp(co[b['m'], 0]) > .5 * np.ptp(co[sk['m'], 0]) and b['c'][2] > sk['c'][2]]
        kp = min(kp, key=lambda b: b['c'][2]) if kp else None
        ic = [b for b in aday if b is not sk and b is not kp and b['mn'][0] >= sk['mn'][0] - .003 and b['mx'][0] <= sk['mx'][0] + .003]
        G[yan] = dict(goz=sk, icerik=[sk] + ic, kirpik=kp, kas=kas)
    elif tur in ('maskot', 'panda'):
        # koyu göz (kedi/tavşan) ya da leke içindeki göz bebeği (panda): içinde başka ada (parıltı) olan, en büyük koyu ada
        koyu = [b for b in yi if b['renk'].mean() < 110 and b['n'] >= 30]
        if tur == 'panda':   # koyu lekenin içindeki açık göz; kapanınca açık renkli ince yarık (siyah lekede kapalı göz çizgisi)
            leke = max(koyu, key=lambda b: np.ptp(co[b['m'], 0]) * np.ptp(co[b['m'], 2]))
            koyu = [b for b in yi if b is not leke and b['mn'][0] >= leke['mn'][0] - .002 and b['mx'][0] <= leke['mx'][0] + .002 and b['mn'][2] >= leke['mn'][2] - .002 and b['mx'][2] <= leke['mx'][2] + .002]
        gz = max(koyu, key=lambda b: np.ptp(co[b['m'], 0]) * np.ptp(co[b['m'], 2]))
        ic = [b for b in yi if b is not gz and b['mn'][0] >= gz['mn'][0] - .004 and b['mx'][0] <= gz['mx'][0] + .004 and b['mn'][2] >= gz['mn'][2] - .004 and b['mx'][2] <= gz['mx'][2] + .006]
        G[yan] = dict(goz=gz, icerik=[gz] + ic, parilti=ic)
    if tur in ('hamam', 'insan'):
        top = max([b for b in yi if b['renk'].mean() > 170 and b['n'] >= 40 and b['c'][2] > max(yi, key=lambda q: q['c'][2])['c'][2] - .12], key=lambda b: b['n'])   # anatomi sonrası sağ göz akı 200,195,188 (ortalama 194)   # beyaz göz küresi (insanda göz akı kubbesi)
        P = co[top['m']]; Am = np.c_[2 * P, np.ones(len(P))]; cc = np.linalg.lstsq(Am, (P ** 2).sum(1), rcond=None)[0]
        mer = cc[:3]; r = float(np.sqrt(cc[3] + (mer ** 2).sum()))
        ic = [b for b in yi if b is not top and np.linalg.norm(b['c'] - mer) < r * 1.2 and b['mx'][1] > mer[1] and np.linalg.norm(b['renk'] - col[BAS].mean(0)) > 40]
        G[yan] = dict(goz=top, merkez=mer, r=r, icerik=ic, kas=G[yan]['kas'] if yan in G else None)
R['gruplar'] = {y: {k: (v['n'] if isinstance(v, dict) else [b['n'] for b in v] if isinstance(v, list) else v) for k, v in g.items() if k in ('goz', 'icerik', 'kirpik', 'kas', 'parilti', 'r')} for y, g in G.items()}
print('gruplar', R['gruplar'])

# ---- yeni geometri: kirpik şeridi (maskot değil; insan modelinde kirpik adası var) ve hamamböceği kabukları ----
YENI = []   # (ad, köşe sayısı)
def ag_ekle(V, F, U):
    me = bpy.data.meshes.new('kapak'); me.from_pydata([tuple(v) for v in V], [], F); uvl = me.uv_layers.new(name=ME.uv_layers.active.name)
    for l in me.loops: uvl.data[l.index].uv = U[l.vertex_index]
    me.materials.append(ME.materials[0]); o = bpy.data.objects.new('kapak', me); sc.collection.objects.link(o)
    o.matrix_world = OB.matrix_world.copy(); vg = o.vertex_groups.new(name='head'); vg.add(list(range(len(V))), 1.0, 'REPLACE')
    for p in me.polygons: p.use_smooth = True
    me.transform(Matrix(MI.tolist())); return o
KABUK = {}
KR = 1.035   # kabuk yarıçapı (göz küresi r'si); 1,06'da kapalı kapak yüzden taşan şişkin küre gibi duruyordu
if tur in ('hamam', 'insan'):
    ten = max(ADA, key=lambda b: b['n'] if np.linalg.norm(b['renk'] - col[BAS].mean(0)) < 30 else 0)
    uv_ten = uv[BAS][np.argmin(np.linalg.norm(col[BAS] - np.median(col[BAS], 0), axis=1))]; uv_koyu = uv[min(ADA, key=lambda b: b['renk'].mean())['m']].mean(0)
    NF, NR_ = 28, 10
    for yan in ('sol', 'sag'):
        g = G[yan]; V, F, U = [], [], []
        # kapak teni: gözün çevresindeki (2,5 r) baş köşelerinden rengi başın ortanca tenine en yakın olanı (gölge, kaş ya da dudak boyası değil)
        hb = np.where(BAS)[0]; yak = hb[(np.linalg.norm(co[hb][:, [0, 2]] - g['merkez'][[0, 2]], axis=1) < g['r'] * 2.5) & (co[hb][:, 1] > g['merkez'][1] - g['r'])]
        if len(yak) == 0: yak = hb
        # Kapak teni: gözün hemen altındaki baş yüzünün UV ortası (çevresindeki tenle aynı doku; atlasın düz ten hücresi Unity'de ten
        # boyamasıyla başka renge dönüp kapağı krem gösteriyordu). Yüz, göz merkezinin 1,3 r altındaki noktaya en yakın ön yüz.
        hedef3 = g['merkez'] + np.array([0, 0, -1.3 * g['r']]); Lp = ME.uv_layers.active.data; best = (1e9, None)
        for poly in ME.polygons:
            v0 = poly.vertices[0]
            if v0 >= len(BAS) or not BAS[v0]: continue
            c3 = co[list(poly.vertices)].mean(0)
            if c3[1] < g['merkez'][1] - g['r']: continue
            d = np.linalg.norm(c3 - hedef3)
            if d < best[0]: best = (d, np.mean([Lp[li].uv[:] for li in poly.loop_indices], 0))
        uv_ten = best[1] if best[1] is not None else uv[yak[0]]
        if tur == 'hamam':   # hamamböceğinde gözün altı ağız çıkıntısı (açık ten): baş rengindeki atlas hücresinin ortası
            Hh, Ww = TX.shape[:2]; med = np.median(col[BAS], 0); yset = set(yak.tolist()); best = (1e9, None)
            for poly in ME.polygons:
                if not yset.intersection(poly.vertices): continue
                u = np.mean([Lp[li].uv[:] for li in poly.loop_indices], 0); px, py = int(u[0] * Ww), int((1 - u[1]) * Hh)
                win = TX[max(0, py - 4):py + 5, max(0, px - 4):px + 5, :3].reshape(-1, 3).astype(float)
                if len(win) < 81: continue
                sk = np.abs(win - med).max()
                if sk < best[0]: best = (sk, u)
            if best[1] is not None: uv_ten = best[1]
        R.setdefault('kapak_ten', {})[yan] = dict(uv=[round(float(a), 4) for a in uv_ten], uzak=float(best[0]))
        for kat, (rr, uvk) in enumerate(((KR, uv_ten), (KR + .014, uv_koyu), (KR, uv_ten), (KR + .014, uv_koyu))):   # üst kapak, üst kenar, alt kapak, alt kenar
            o_ = len(V)
            for i in range(NF + 1):
                for j in range(NR_ + 1): V.append(g['merkez'] + np.array([0, 0, g['r'] * rr])); U.append(uvk)
            for i in range(NF):
                for j in range(NR_):
                    q = o_ + i * (NR_ + 1) + j
                    # alt kapak ve kenarı açıyı ters yönde tarar: yüz yönü çevrilmezse Unity arka yüz diye çizmiyordu (Blender iki yüzlü çizer)
                    F.append((q, q + NR_ + 1, q + NR_ + 2, q + 1) if kat < 2 else (q, q + 1, q + NR_ + 2, q + NR_ + 1))
        o = ag_ekle(V, F, U); YENI.append((o, yan, len(V)))
if YENI:
    bpy.ops.object.select_all(action='DESELECT')
    for o, _, _ in YENI: o.select_set(True)
    OB.select_set(True); bpy.context.view_layer.objects.active = OB; bpy.ops.object.join()
    q = n0
    for o, yan, k in YENI: KABUK[yan] = np.arange(q, q + k); q += k
    # kabuk yüzleri başın malzeme yuvasını alsın: Unity yuvanın malzeme adından atlası seçer (body → _govde); 0. yuva başka bir atlası
    # (ör. _bas) gösteriyordu, kapak gri-yeşil ya da koyu kahve çıkıyordu
    mi_bas = np.bincount([p_.material_index for p_ in ME.polygons if p_.vertices[0] < n0 and BAS[p_.vertices[0]]]).argmax()
    for p_ in ME.polygons:
        if p_.vertices[0] >= n0: p_.material_index = int(mi_bas)
    R['kabuk_malzeme'] = ME.materials[int(mi_bas)].name
co2, uv2, isl2, col2, hw2 = diziler(); n = len(co2); REST = co2.copy()
assert np.allclose(REST[:n0], co[:n0], atol=1e-6)
BAS = np.zeros(n, bool); BAS[:n0] = isl[:n0] == bas; FC = [list(p.vertices) for p in ME.polygons]
bvh0 = bas_bvh(REST)

# ---- katman ofseti (önden ışınla) ----
KATMAN = np.zeros(n, bool)
for g in G.values():
    for b in g.get('icerik', []): KATMAN[:n0] |= b['m']
    for k in ('kirpik', 'kas'):
        if g.get(k): KATMAN[:n0] |= g[k]['m']
if tur in ('hamam', 'insan'): KATMAN[:] = False
OF = np.zeros(n)
for i in np.where(KATMAN)[0]: OF[i] = REST[i, 1] - yuzey_y(bvh0, REST[i, 0], REST[i, 2], REST[i, 1])

# ---- kapak çizgileri ----
KAPALI = {'insan': .2, 'maskot': .38, 'panda': .4}.get(tur, .3)
YARIK = {'maskot': .0014, 'panda': .0012}.get(tur, 0)
for yan, g in G.items():
    if tur in ('hamam', 'insan'): continue
    m = g['goz']['m']; s = sinir(m, REST[:n0], FC); xs = np.linspace(REST[m, 0].min(), REST[m, 0].max(), 60)
    T, B = zarf(s, xs, True), zarf(s, xs, False)
    if g.get('kirpik'):
        LB = zarf(sinir(g['kirpik']['m'], REST[:n0], FC), xs, False); LB = np.convolve(np.pad(LB, 2, mode='edge'), np.ones(5) / 5, mode='valid')
        T = np.minimum(T, np.maximum(LB, B + .25 * (T - B)))
    g.update(xs=xs, T=T, B=B, H=float(np.interp(xs.mean(), xs, T - B)))
def cizgi(g, x, c):
    xc = np.clip(x, g['xs'][0], g['xs'][-1]); T = np.interp(xc, g['xs'], g['T']); B = np.interp(xc, g['xs'], g['B']); Cl = B + KAPALI * (T - B)
    ys = YARIK * min(1, c / .75)
    return T, B, T + c * (Cl + ys - T), B + c * (Cl - ys - B)
def kapa(P, yan, c):
    g = G[yan]
    if tur in ('hamam', 'insan'):
        # Kabuk: göz küresiyle eş merkezli, yarıçap 1,06 r; üst kapak 95°'den (gizli, sıfır genişlik) kenara iner, alt kapak -95°'den
        # çıkar; ikisi -14°'de buluşur. Kenarda koyu kirpik şeridi. Küreden taşan iris ve parıltı kapak geçtikçe kürenin içine çekilir.
        mer, r = g['merkez'], g['r']; idx = KABUK[yan]; NF, NR_ = 28, 10; per = (NF + 1) * (NR_ + 1)
        bul = -14; ue = 95 + c * (bul - 95); le = -95 + c * (bul + 95); kal = 7 * min(1, c * 4)
        for kat, (rr, a0, a1) in enumerate(((KR, 95, ue), (KR + .014, ue + kal, ue), (KR, -95, le), (KR + .014, le - kal * .6, le))):
            for i in range(NF + 1):
                fi = math.radians(-88 + 176 * i / NF)
                for j in range(NR_ + 1):
                    th = math.radians(a0 + (a1 - a0) * j / NR_)
                    d = np.array([math.sin(fi), math.cos(fi) * math.cos(th), math.cos(fi) * math.sin(th)])
                    P[idx[kat * per + i * (NR_ + 1) + j]] = mer + d * (r * rr + 1e-5 * j)   # +1e-5·j: dinlenmede üst üste binen köşeleri Unity kaynaştırmasın
        for b in g['icerik']:
            q = np.where(b['m'])[0]; q = q[q < n0]; v = P[q] - mer; th = np.degrees(np.arctan2(v[:, 2], v[:, 1])); L = np.linalg.norm(v, axis=1)
            gizle = (th > ue - 3) | (th < le + 3)
            P[q[gizle]] = mer + v[gizle] / L[gizle][:, None] * np.minimum(L[gizle], r * .97)[:, None]
        if g.get('kas'): P[np.where(g['kas']['m'])[0], 2] -= .06 * c * r
        return
    m = np.zeros(n, bool)
    for b in g['icerik']: m[:n0] |= b['m']
    x = P[m, 0]; T, B, up, lo = cizgi(g, x, c)
    if tur in ('maskot', 'panda') and g.get('parilti'):
        pm = np.zeros(n, bool)
        for b in g['parilti']: pm[:n0] |= b['m']
        T2, B2, up2, lo2 = cizgi(g, P[pm, 0], c); mid = (up2 + lo2) / 2
        P[pm, 2] = np.clip(P[pm, 2], lo2 + (mid - lo2) * min(1, c * 2.2), np.maximum(lo2 + (mid - lo2) * min(1, c * 2.2), up2 - (up2 - mid) * min(1, c * 2.2)))
        m &= ~pm
    x = P[m, 0]; T, B, up, lo = cizgi(g, x, c); P[m, 2] = np.clip(P[m, 2], lo, np.maximum(lo, up))
    if g.get('kirpik'): k = np.where(g['kirpik']['m'])[0]; T, B, up, lo = cizgi(g, P[k, 0], c); P[k, 2] += up - T
    if g.get('kas'): P[np.where(g['kas']['m'])[0], 2] -= .07 * c * g['H']

if tur in ('hamam', 'insan'):   # dinlenme: kabuk gizli yerinde
    for y in G: kapa(REST, y, 0)
def uret(yan, c):
    P = REST.copy(); kapa(P, yan, c)
    if tur not in ('hamam', 'insan'):
        for i in np.where(KATMAN)[0]:
            if abs(P[i, 2] - REST[i, 2]) > 1e-7:
                y = yuzey_y(bvh0, P[i, 0], P[i, 2], None)
                if y is not None: P[i, 1] = y + OF[i]
    d = P - REST; d[np.abs(d).max(1) < 2e-7] = 0; return REST + d
def yerel(P): return (np.c_[P, np.ones(len(P))] @ MI.T)[:, :3]
if tur in ('hamam', 'insan'):
    L = yerel(REST)
    for i, v in enumerate(ME.vertices): v.co = L[i]
    # Kabuk normalleri: dinlenmede şerit sıfır genişlikte, Blender'ın hesapladığı normal anlamsız; Unity şekil anahtarlarında taban normalini
    # kullanır (importBlendShapeNormals None), kapak yalnız ortam ışığı alıp gri-yeşil/koyu kahve görünüyordu. Kabuk köşeleri her durumda göz
    # küresiyle eş merkezli kürede: normal = merkezden dışa (yerel eksende), öbür köşelerin normali olduğu gibi kalır.
    # Kapalı kapak çevresindeki tenle aynı ışığı alsın diye normal, göz çevresindeki halkanın (1,1–2 r) ten normali ağırlıklı; küresellik
    # için dışa yönün %35'i eklenir (yalnız dışa yön Güçlü/Uzun'da kapağı çevresinden çok parlak gösteriyordu).
    RN = MI[:3, :3]
    cn = [tuple(c.vector) for c in ME.corner_normals]
    vn = np.zeros((len(ME.vertices), 3))
    for li, l in enumerate(ME.loops): vn[l.vertex_index] += cn[li]
    nor = {}
    for yan, idx in KABUK.items():
        mer = G[yan]['merkez']; r = G[yan]['r']; hb = np.where(BAS[:n0])[0]
        dd = np.linalg.norm(REST[hb] - mer, axis=1); halka = hb[(dd > 1.1 * r) & (dd < 2.0 * r) & (REST[hb, 1] > mer[1])]
        nh = vn[halka].sum(0) if len(halka) else np.zeros(3); nh = nh / max(np.linalg.norm(nh), 1e-9)
        for i in idx:
            d = RN @ (REST[i] - mer); d = d / max(np.linalg.norm(d), 1e-9); v = .35 * d + .65 * nh; nor[int(i)] = v / max(np.linalg.norm(v), 1e-9)
    yeni = [tuple(nor[ME.loops[li].vertex_index]) if ME.loops[li].vertex_index in nor else cn[li] for li in range(len(ME.loops))]
    ME.normals_split_custom_set(yeni)
OB.shape_key_add(name='Basis', from_mix=False); R['anahtar'] = {}
for yan in ('sol', 'sag'):
    for c in KARE:
        nm = 'kirp_' + yan + ('' if c == 1 else '~%d' % round(c * 100)); P = uret(yan, c)
        sk = OB.shape_key_add(name=nm, from_mix=False); sk.data.foreach_set('co', yerel(P).ravel()); sk.value = 0
        dd = np.linalg.norm(P - REST, axis=1); R['anahtar'][nm] = dict(kose=int((dd > 0).sum()), en_cok_mm=round(float(dd.max()) * 1000, 2))
print(R['anahtar'])
sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1])
if out != '-':
    bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'},
        apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
        use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_step=1.0,
        bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False, use_mesh_edges=False)
json.dump(R, open(rap, 'w'), indent=1, default=lambda o: o.tolist() if hasattr(o, 'tolist') else str(o)); print('BITTI')
