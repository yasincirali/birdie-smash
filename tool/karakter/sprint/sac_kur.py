# Sprint saçını analitik olarak yeniden kurar (2026-12-22, yasin TF 289: "karakterin saç kaplamasında sorun var, kalite çok düşük").
# GLB'deki saç: 17 tutam (10 kenar, boyda yalnız 6 halka), kısa kesim kabuğu (36×9 ızgara), üst kütle (24×11). UV'leri düz renk hücresinde
# birkaç yüzdelik alan: 1024 atlasta tutam başına ~20×30 px, ASTC 6×6'da 3×5 blok. Tam ağı geri koymak bunu değiştirmiyordu.
# Burada halkalar okunur, kesitte ve boyda eğriyle (Catmull-Rom) sıklaştırılır, kendi dokusuna (sac_doku.py) göre UV alır:
#   tutam: u = sırttan (dışa bakan sırt 0) alta (1) AYNALI, v = kökten uca; kabuk ve kütle: u = alından enseye aynalı, v = yükseklik.
#   Aynalı olduğu için dikiş yok, köşe bölünmesi yok. Kökü saçın/başın içinde kalan halkalar atılır (görünmeyen üçgen yok).
# Modül: sprint_sac(glb_obj, bas_obj, hedef_ad) → yeni nesne (dünya uzayında, 'head' ağırlıklı, malzeme sp_sac).
import math, numpy as np, bpy, bmesh, mathutils
from mathutils.bvhtree import BVHTree
PX = 1024.0
# doku yerleşimi (piksel; sac_doku.py ile aynı): ad → x0, x1, y0 (üst), y1 (alt)
YER = {'koyu1': (0, 192, 0, 512), 'koyu2': (192, 384, 0, 512), 'orta': (384, 576, 0, 512), 'acik': (576, 768, 0, 512), 'vurgu': (768, 960, 0, 512),
       'kabuk': (0, 1024, 512, 832), 'kutle': (0, 1024, 832, 1024)}
PAY = 10
KENAR, HALKA, GL = 10, 12, 6
def uvyer(ad, u, v):
    x0, x1, y0, y1 = YER[ad]
    return ((x0 + PAY + u * (x1 - x0 - 2 * PAY)) / PX, 1 - (y1 - PAY - v * (y1 - y0 - 2 * PAY)) / PX)
def cr(P, t, kapali):   # Catmull-Rom, P: (n, d), t: 0..n-1 (açık) / 0..n (kapalı)
    n = len(P); i = int(math.floor(t)); f = t - i
    g = (lambda k: P[k % n]) if kapali else (lambda k: P[k] if 0 <= k < n else (2 * P[0] - P[1] if k < 0 else 2 * P[-1] - P[-2]))
    if not kapali and i >= n - 1: i, f = n - 2, 1.0
    a, b, c, d = g(i - 1), g(i), g(i + 1), g(i + 2)
    return .5 * ((2 * b) + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - 3 * c + d - a) * f ** 3)
def bilesenler(bm):
    gor, C = set(), []
    for v in bm.verts:
        if v in gor: continue
        st, c = [v], []; gor.add(v)
        while st:
            a = st.pop(); c.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b not in gor: gor.add(b); st.append(b)
        C.append(c)
    return C
def katman(bas, n):   # bas kümesinden dışa doğru komşuluk halkaları, her biri n köşe
    K, gor = [list(bas)], set(bas)
    while True:
        s = []
        for v in K[-1]:
            for e in v.link_edges:
                b = e.other_vert(v)
                if b not in gor: gor.add(b); s.append(b)
        if not s: return K
        assert len(s) == n, (len(s), n); K.append(s)
def duz_kapak(c, n):   # eşik gevşekten sıkıya: komşu yan yüz kapakla neredeyse aynı düzlemdeyse sıkı eşik ayırır
    out = []
    for es in (.9999, .99999, .999999, .9995, .999, .998):
        for k in duz_kapak_es(c, n, es):
            if not any(k & x for x in out) and halkali(k, n): out.append(k)
        if len(out) >= 2: break
    return out
def halkali(k, n):   # kapaktan başlayan komşuluk katmanlarının hepsi n köşe mi (gerçek kapak)
    try: katman(k, n); return True
    except AssertionError: return False
def duz_kapak_es(c, n, es):
    fs, out, var = sorted(set(f for v in c for f in v.link_faces), key=lambda f: f.index), [], set()
    for f in fs:
        g, st, gor = [f], [f], {f}
        while st:
            a = st.pop()
            for e in a.edges:
                for b in e.link_faces:
                    if b not in gor and b.normal.dot(f.normal) > es: gor.add(b); g.append(b); st.append(b)
        k = set(v for x in g for v in x.verts)
        if len(g) == n - 2 and len(k) == n and frozenset(k) not in var: var.add(frozenset(k)); out.append(k)
    return out
def icinde(bvh, p):   # kapalı ağın içinde mi (ışın sayımı, iki yön oylaması)
    oy = 0
    for d in (mathutils.Vector((.137, .211, .968)), mathutils.Vector((-.31, .87, .38)), mathutils.Vector((.77, -.52, .36))):
        n, q = 0, p.copy()
        while n < 40:
            h = bvh.ray_cast(q, d)
            if h[0] is None: break
            n += 1; q = h[0] + d * 1e-5
        oy += n % 2
    return oy >= 2
def sprint_sac(H, Y, ad='sac_sprint__sac'):
    bm = bmesh.new(); bm.from_mesh(H.data); bm.transform(H.matrix_world); uvk = bm.loops.layers.uv.active
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bm.normal_update(); bm.verts.index_update(); bm.faces.index_update()
    C = bilesenler(bm); tutam = [c for c in C if len(c) == 60]; kabuk = [c for c in C if len(c) == 324][0]; kutle = [c for c in C if len(c) == 264][0]
    assert len(tutam) == 17; kuyruk = [c for c in C if len(c) == 400]   # kadın hali: 16 kenar × 25 halka at kuyruğu
    yb = bmesh.new(); yb.from_mesh(Y.data); yb.transform(Y.matrix_world); basB = BVHTree.FromBMesh(yb)
    z1 = max(v.co.z for v in yb.verts); z0 = min(v.co.z for v in yb.verts); cx = np.array([0., np.mean([v.co.y for v in kabuk]), z0 + .55 * (z1 - z0)])
    def alt(c):
        m = bmesh.new(); E = {v: m.verts.new(v.co) for v in c}
        for f in set(f for v in c for f in v.link_faces): m.faces.new([E[v] for v in f.verts])
        return BVHTree.FromBMesh(m)
    kutleB = alt(kutle)
    V, F, U = [], [], []   # köşe, yüz (köşe sıra), yüz başına uv listesi
    def ag(rows, uvf, kapak=None):   # rows: [R][K] konum; sarma dışa
        R, K = len(rows), len(rows[0]); t0 = len(V); V.extend(p for r in rows for p in r)
        for i in range(R - 1):
            for k in range(K):
                k2 = (k + 1) % K; F.append((t0 + i * K + k, t0 + i * K + k2, t0 + (i + 1) * K + k2, t0 + (i + 1) * K + k))
                U.append([uvf(i, k), uvf(i, k + 1), uvf(i + 1, k + 1), uvf(i + 1, k)])
        if kapak is not None:
            p, uvp = kapak; V.append(p); q = len(V) - 1; i = R - 1
            for k in range(K): F.append((t0 + i * K + k, t0 + i * K + (k + 1) % K, q)); U.append([uvf(i, k), uvf(i, k + 1), uvp(k)])
    sira = 0; atilan = 0
    for c in tutam:
        P = {v: np.array(v.co) for v in c}
        # kök kapağı: aynı düzlemdeki 8 üçgen = 10 köşe; iki kapaktan büyüğü kök, sivri olan uç
        kap = [sorted(k, key=lambda v: v.index) for k in duz_kapak(c, 10)]; assert len(kap) == 2
        kok = max(kap, key=lambda k: np.ptp(np.array([P[v] for v in k]), axis=0).sum()); L = katman(kok, 10); assert len(L) == GL   # kökten uca
        M = np.array([np.mean([P[v] for v in r], 0) for r in L]); G = []
        Tn = []
        for i in range(GL): T = M[min(i + 1, GL - 1)] - M[max(i - 1, 0)]; Tn.append(T / np.linalg.norm(T))
        # sırt yönü ortadaki halkadan alınır, omurga boyunca taşınır (her halkada başa göre yeniden seçmek telleri burguluyordu)
        def dik(d, T): d = d - T * d.dot(T); return d / np.linalg.norm(d)
        yon = [None] * GL; o = 3; yon[o] = dik(M[o] - cx, Tn[o])
        for i in range(o + 1, GL): yon[i] = dik(yon[i - 1], Tn[i])
        for i in range(o - 1, -1, -1): yon[i] = dik(yon[i + 1], Tn[i])
        for i, r in enumerate(L):
            d = yon[i]; b = np.cross(Tn[i], d)
            G.append(sorted(((math.atan2((P[v] - M[i]).dot(b), (P[v] - M[i]).dot(d)), tuple(P[v])) for v in r)))
        # her halkada açı → konum (kapalı Catmull-Rom), sonra KENAR eşit açıya örnekle; halka 0'ı dışa bakan yönden başlat
        def halka(i, a):
            A = [g[0] for g in G[i]]; Q = np.array([g[1] for g in G[i]]); n = 10
            for k in range(n):
                a0, a1 = A[k], A[(k + 1) % n] + (2 * math.pi if k == n - 1 else 0); x = a
                if x < A[0]: x += 2 * math.pi
                if a0 <= x <= a1: return cr(Q, k + (x - a0) / max(1e-9, a1 - a0), True)
            return cr(Q, 0, True)
        kon = np.array([[halka(i, math.pi * 2 * k / KENAR if k <= KENAR // 2 else math.pi * 2 * k / KENAR - 2 * math.pi) for k in range(KENAR)] for i in range(GL)])   # GL×K×3
        boy = np.concatenate([[0], np.cumsum(np.linalg.norm(M[1:] - M[:-1], axis=1))]); boy /= boy[-1]
        ts = np.linspace(0, GL - 1, HALKA); rows, vs = [], []
        for t in ts:
            rows.append([mathutils.Vector(cr(kon[:, k], t, False)) for k in range(KENAR)]); vs.append(float(np.interp(t, range(GL), boy)))
        # kökte tümüyle gizli halkalar: bir sonraki halka da gizliyse at
        gizli = [all(icinde(kutleB, p) or (p - basB.find_nearest(p)[0]).dot(basB.find_nearest(p)[1]) < 0 for p in r) for r in rows]; k0 = 0
        while k0 + 1 < len(rows) - 3 and gizli[k0] and gizli[k0 + 1]: k0 += 1
        atilan += k0; rows, vs = rows[k0:], vs[k0:]
        uv = [l[uvk].uv for f in set(f for v in c for f in v.link_faces) for l in f.loops]
        hc = sorted((min(5, int((.5 - u.y) * 12)), min(5, int((u.x - .5) * 12))) for u in uv); say = {h: hc.count(h) for h in set(hc)}
        yer = 'vurgu' if (3, 4) in say else 'acik' if (2, 1) in say else 'orta' if (2, 2) in say else ('koyu1', 'koyu2')[sira % 2]; sira += 1
        uvf = lambda i, k, y=yer, vv=vs: uvyer(y, 1 - abs(1 - 2 * k / KENAR), vv[i])
        son = rows[-1]; uc_p = sum(son, mathutils.Vector()) / KENAR; geri = sum(rows[-2], mathutils.Vector()) / KENAR; uc_p = uc_p + (uc_p - geri) * .25
        ag(rows, uvf, (uc_p, lambda k, y=yer: uvyer(y, 1 - abs(1 - (2 * k + 1) / KENAR), 1.0)))
    def izgara(c, n, KN, RN, yer, alt_dudak):
        kb = [v for v in c if any(e.is_boundary for e in v.link_edges)]
        if kb:   # açık kabuk: alt kenar = ortalama z'si düşük sınır halkası
            a = bilesen_sinir(kb); a.sort(key=lambda r: np.mean([v.co.z for v in r])); K = katman(a[0], n)
        else:    # kapalı kütle: en alttaki kapak halkası (24'gen) → komşuluk
            K = katman(min(duz_kapak(c, n), key=lambda k: np.mean([v.co.z for v in k])), n)
        X = []
        for r in K:
            m = np.mean([np.array(v.co) for v in r], 0); s = sorted(r, key=lambda v: math.atan2(v.co.x - 0, (v.co.y - m[1]))); X.append((m, s))
        m0 = X[0][0]
        kon = []
        for m, s in X:   # +y = alın; açı eşit aralıklı yeniden örnekleme (alın 0, ense π)
            A = [math.atan2(v.co.x, v.co.y - m0[1]) for v in s]; o = np.argsort(A); A = [A[i] for i in o]; Q = np.array([tuple(s[i].co) for i in o]); satir = []
            for k in range(KN):
                a = 2 * math.pi * k / KN; a = a - 2 * math.pi if a > math.pi else a; x = a + (2 * math.pi if a < A[0] else 0); p = None
                for j in range(n):
                    a0, a1 = A[j], A[(j + 1) % n] + (2 * math.pi if j == n - 1 else 0)
                    if a0 <= x <= a1: p = cr(Q, j + (x - a0) / max(1e-9, a1 - a0), True); break
                satir.append(p if p is not None else Q[0])
            kon.append(satir)
        kon = np.array(kon); R0 = len(kon); rows = [[mathutils.Vector(cr(kon[:, k], t, False)) for k in range(KN)] for t in np.linspace(0, R0 - 1, RN)]; vs = list(np.linspace(0, 1, RN))
        if alt_dudak:   # kenar kalınlığı: alt sıra başa doğru kıvrılır (arkasından ten görünmesin)
            alt_s = []
            for p in rows[0]:
                loc, nor, _, dist = basB.find_nearest(p); alt_s.append(loc - nor * .002)
            rows.insert(0, alt_s); vs.insert(0, 0.0)
        uvf = lambda i, k, vv=vs: uvyer(yer, 1 - abs(1 - 2 * k / KN), vv[i])
        return rows, vs, uvf
    def bilesen_sinir(kb):
        ks, gor, out = set(kb), set(), []
        for v in kb:
            if v in gor: continue
            st, r = [v], []; gor.add(v)
            while st:
                a = st.pop(); r.append(a)
                for e in a.link_edges:
                    b = e.other_vert(a)
                    if e.is_boundary and b in ks and b not in gor: gor.add(b); st.append(b)
            out.append(r)
        return out
    def disari(rows, pay, i0=0):   # kadın dosyasında tepe başın içine basılmıştı (saçın arasından ten görünüyordu): baş yüzeyinin dışına
        for r in rows[i0:]:
            for k, p in enumerate(r):
                loc, nor, _, dist = basB.find_nearest(p)
                q = pay(loc.z) if callable(pay) else pay
                if (p - loc).dot(nor) < q: r[k] = loc + nor * q
    rows, vs, uvf = izgara(kabuk, 36, 48, 7, 'kabuk', True)
    if kuyruk: disari(rows[:-1], .0045, 1); disari(rows[-1:], .002)   # kütle kabuğun altına girer, birleşme çizgisi tutamların altında
    while len(rows) > 3 and all(icinde(kutleB, p) for p in rows[-1]) and all(icinde(kutleB, p) for p in rows[-2]): rows.pop()
    kabuk_ust = list(rows[-1]); ag(rows, uvf)
    rows, vs, uvf = izgara(kutle, 24, 32, 9, 'kutle', False)
    tepe = sum(rows[-1], mathutils.Vector()) / 32
    if kuyruk:
        zb = max(p.z for p in kabuk_ust); yuk = lambda z: .0032 + .0065 * min(1, max(0, (z - zb + .02) / .02))   # bandın yanında ince (bant gömülmesin), tepede kalın (ten görünmesin)
        disari(rows, yuk); loc, nor, _, _ = basB.find_nearest(tepe); tepe = loc + nor * .0097 if (tepe - loc).dot(nor) < .0097 else tepe
    ag(rows, uvf, (tepe, lambda k: uvyer('kutle', 1 - abs(1 - (2 * k + 1) / 32), 1.0)))
    for c in kuyruk:
        P = {v: np.array(v.co) for v in c}; kb = [v for v in c if any(e.is_boundary for e in v.link_edges)]; sn = bilesen_sinir(kb); assert len(sn) == 2
        L = katman(max(sn, key=lambda r: np.mean([v.co.z for v in r])), 16); GK = len(L); M = np.array([np.mean([P[v] for v in r], 0) for r in L]); K = 14; KR = 15
        boy = np.concatenate([[0], np.cumsum(np.linalg.norm(M[1:] - M[:-1], axis=1))]); boy /= boy[-1]; kon = []
        for i, r in enumerate(L):   # kuyruk orta düzlemde (x ≈ 0) kıvrılır: sırt yönü = düzlem içinde, arkaya bakan
            T = M[min(i + 1, GK - 1)] - M[max(i - 1, 0)]; T /= np.linalg.norm(T); d = np.array([0., -1., .35]); d -= T * d.dot(T); d /= np.linalg.norm(d); b = np.cross(T, d)
            g = sorted((math.atan2((P[v] - M[i]).dot(b), (P[v] - M[i]).dot(d)), tuple(P[v])) for v in r); A = [x[0] for x in g]; Q = np.array([x[1] for x in g]); sat = []
            for k in range(K):
                a = 2 * math.pi * k / K; a = a - 2 * math.pi if a > math.pi else a; x = a + (2 * math.pi if a < A[0] else 0)
                for j in range(16):
                    a0, a1 = A[j], A[(j + 1) % 16] + (2 * math.pi if j == 15 else 0)
                    if a0 <= x <= a1: sat.append(cr(Q, j + (x - a0) / max(1e-9, a1 - a0), True)); break
                else: sat.append(Q[0])
            kon.append(sat)
        kon = np.array(kon); ts = [float(np.interp(q, boy, range(GK))) for q in np.linspace(0, 1, KR)]; rows = [[mathutils.Vector(cr(kon[:, k], t, False)) for k in range(K)] for t in ts]; vs = list(np.linspace(.12, 1, KR))
        uvf = lambda i, k, vv=vs: uvyer('orta', 1 - abs(1 - 2 * k / K), vv[i]); uc_p = sum(rows[-1], mathutils.Vector()) / K; geri = sum(rows[-2], mathutils.Vector()) / K
        ag(rows, uvf, (uc_p + (uc_p - geri) * .15, lambda k: uvyer('orta', 1 - abs(1 - (2 * k + 1) / K), 1.0)))
    me = bpy.data.meshes.new(ad); me.from_pydata([tuple(p) for p in V], [], F); uvl = me.uv_layers.new(name='UVMap'); li = 0
    for f, u in zip(F, U):
        for x in u: uvl.data[li].uv = x; li += 1
    # sarma: her parça dışa baksın
    b2 = bmesh.new(); b2.from_mesh(me); bmesh.ops.recalc_face_normals(b2, faces=b2.faces)
    for c in bilesenler(b2):   # açık parçalarda recalc yönü belirsiz: parçanın kendi eksenine göre denetle
        fs = set(f for v in c for f in v.link_faces); m = sum((v.co for v in c), mathutils.Vector()) / len(c); s = 0
        for f in fs:
            q = f.calc_center_median(); s += f.normal.dot(q - m) * f.calc_area()
        if s < 0: bmesh.ops.reverse_faces(b2, faces=list(fs))
    bmesh.ops.triangulate(b2, faces=b2.faces); b2.to_mesh(me)
    for p in me.polygons: p.use_smooth = True
    mt = bpy.data.materials.get('sp_sac') or bpy.data.materials.new('sp_sac'); mt.diffuse_color = (.1, .15, .3, 1); me.materials.append(mt)
    o = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(o)
    print('SAC', len(me.vertices), 'kose', len(me.polygons), 'ucgen; atilan halka', atilan); return o
