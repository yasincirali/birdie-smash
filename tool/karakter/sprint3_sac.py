# Sprint III saç rafı (2026-12-21, yasin: "yeni kaliteli saç modelleri, erkek ve kadın" + "modelin kadın halini üretelim").
# Girdi yasin'in Sprint III GLB'si (oy_isk iskeleti, tek atlas "Sprint_Weave"). Saçlar o modelin diliyle kurulur: iri, yontulmuş,
# yumuşak gölgeli tutamlar. Doku eklenmez: tutamların UV'si atlastaki üç çizgili saç hücresine düşer (dosya büyümez, tel izi
# modelin kendi normal haritasından gelir). Hepsi yalnız 'head' kemiğine bağlı, tıpkı BS_Swept_Hair gibi.
# Çerçeve (Blender, dinlenme pozu): yüz +Y, yukarı +Z. az 0 = alın, + = +X yanı, 180 = ense; el = yükseklik açısı.
import math, random
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

C = Vector((0, .005, .855))                          # baş merkezi (BS_Face_Sprint ölçümü: üst .99, yan .115, arka -.13)
KOYU, ORTA, ACIK, BANT = (3, 2), (2, 2), (1, 2), (4, 3)   # atlas sağ alt çeyrek, 6x6 hücre: (sütun, satır)

def _ss(a, b, x):
    t = max(0., min(1., (x - a) / (b - a))); return t * t * (3 - 2 * t)

def hucre_uv(h, u, v):
    """hücre içi (0..1) → atlas UV. Kenardan %14 içeride: mip'te komşu renk sızmasın."""
    k = 1 / 12; return (.5 + (h[0] + .14 + .72 * u) * k, .5 - (h[1] + .14 + .72 * (1 - v)) * k)

class Kafa:
    def __init__(s, yuz):
        """yuz: BS_Face_Sprint. Göz, kaş, kulak ışını bozmasın diye yalnız iki büyük kabuk (baş önü/arkası) kullanılır."""
        me = yuz.data; vs = [yuz.matrix_world @ v.co for v in me.vertices]
        ana = {}
        def bul(i):
            while ana.setdefault(i, i) != i: ana[i] = ana[ana[i]]; i = ana[i]
            return i
        for p in me.polygons:
            r = bul(p.vertices[0])
            for v in p.vertices[1:]: ana[bul(v)] = r
        say = {}
        for p in me.polygons: say.setdefault(bul(p.vertices[0]), []).append(list(p.vertices))
        s.bvh = BVHTree.FromPolygons(vs, sum(sorted(say.values(), key=len)[-2:], []))
        s.onbel = {}
    def _isin(s, d):
        h = s.bvh.ray_cast(C + d * .5, -d, .5); return (h[0] - C).length if h[0] else .115
    def deri(s, d):
        """Derinin o yöndeki uzaklığı. Komşuların en büyüğü alınır: arkada iki baş kabuğunun birleştiği basamak tek ışında kaçıyor,
        saçın arasından ten çizgisi olarak görünüyordu (2026-12-21 önizleme)."""
        d = d.normalized(); k = (round(d.x, 3), round(d.y, 3), round(d.z, 3))
        if k not in s.onbel:
            r0 = s._isin(d); s.onbel[k] = max([r0] + [min(r0 + .006, s._isin((d + Vector((x, y, z))).normalized())) for x, y, z in ((0, 0, .07), (0, 0, -.07), (.07, 0, 0), (-.07, 0, 0), (0, 0, .035), (0, 0, -.035))])
        return s.onbel[k]
    def yon(s, az, el):
        a, e = math.radians(az), math.radians(el); return Vector((math.sin(a) * math.cos(e), math.cos(a) * math.cos(e), math.sin(e)))
    def P(s, az, el, off=.004):
        d = s.yon(az, el); return C + d * (s.deri(d) + off)
    def bant_ez(s, p):
        """Kafa bandı kuşağında saç bandın altında kalır (gerçekte de ezer); banttan uzak sarkan parça (kuyruk) etkilenmez."""
        w = 1 - _ss(.031, .046, abs(p.z - (.886 + .12 * p.y)))
        if w <= 0: return p
        d = p - C; L = d.length; u = d / L; R = s.deri(u); ex = L - R
        if ex > .034: return p
        return C + u * (R + ex + (min(ex, .0025) - ex) * w)

class Sac:
    def __init__(s, kafa, tohum=1): s.k, s.v, s.f, s.uv, s.r, s.acik = kafa, [], [], [], random.Random(tohum), 0
    def _yuz(s, ix, uv): s.f.append(ix); s.uv.append(uv)
    def j(s, a): return s.r.uniform(-a, a)

    def kabuk(s, alt, off=.0055, h=KOYU, N=36, K=9):
        """Saç dibi: alt(az) = saç çizgisinin yüksekliği (derece). Tutamların arasından deri görünmez."""
        b = len(s.v)
        for i in range(N):
            az = 360 * i / N - 180; e0 = alt(az)
            for j in range(K + 1): s.v.append(s.k.P(az, e0 + (90 - e0) * j / K, off * min(1, .25 + j * .75)))
        for i in range(N):
            for j in range(K):
                a, c = b + i * (K + 1) + j, b + (i + 1) % N * (K + 1) + j
                u0, u1 = (i % 4) / 4, (i % 4 + 1) / 4
                s._yuz((a, c, c + 1, a + 1), [hucre_uv(h, u, v / K) for u, v in ((u0, j), (u1, j), (u1, j + 1), (u0, j + 1))])

    def tutam(s, nok, en, kal, h=ORTA, adim=9, uc=0., dip=.55, n=None, burk=0., sirt=.35, yuvarlak=False):
        """Yontulmuş tutam: kontrol noktalarından geçen eğri boyunca basık, sırtlı kesit; ortada en geniş, uçta sivri.
        n = kesitin dışa bakan yönü (None: baştan dışarı)."""
        if h == ACIK:   # açık ton vurgudur: üç isteğin biri açık kalır, yoksa saç şerit şerit okunur
            s.acik += 1; h = ACIK if s.acik % 3 == 1 else ORTA
        nok = [Vector(p) for p in nok]; q = [2 * nok[0] - nok[1]] + nok + [2 * nok[-1] - nok[-2]]; M = len(nok) - 1; yol = []
        for i in range(adim + 1):
            t = i / adim * M; k = min(M - 1, int(t)); t -= k; a, b_, c, d = q[k:k + 4]
            yol.append(.5 * (2 * b_ + (c - a) * t + (2 * a - 5 * b_ + 4 * c - d) * t * t + (3 * b_ - a - 3 * c + d) * t ** 3))
        kes = [(-1, 0), (-.5, .74), (0, 1 + sirt), (.5, .74), (1, 0)] if adim < 20 and sirt > .06 else [(-1, 0), (0, 1), (1, 0), (0, -.6)]; 
        if yuvarlak: kes = [(math.cos(math.pi * q / 3), math.sin(math.pi * q / 3)) for q in range(6)]
        m = len(kes); b0 = len(s.v)
        for i, p in enumerate(yol):
            t = i / adim; T = (yol[min(adim, i + 1)] - yol[max(0, i - 1)]).normalized(); nn = Vector(n) if n else (p - C).normalized()
            S = T.cross(nn); S = S.normalized() if S.length > 1e-4 else Vector((1, 0, 0)); U = S.cross(T)
            if burk: a = math.radians(burk * t); S, U = S * math.cos(a) + U * math.sin(a), U * math.cos(a) - S * math.sin(a)
            g = (dip + (1 - dip) * _ss(0, .38, t)) * (uc + (1 - uc) * max(0., 1 - max(0., (t - .38) / .62) ** 1.9))
            g = max(g, .015)
            for x, y in kes: s.v.append(p + S * (x * en * g) + U * (y * kal * g))
        for i in range(adim):
            for j in range(m):
                a, c = b0 + i * m + j, b0 + i * m + (j + 1) % m
                s._yuz((a, c, c + m, a + m), [hucre_uv(h, *w) for w in ((j / m, i / adim), ((j + 1) / m, i / adim), ((j + 1) / m, (i + 1) / adim), (j / m, (i + 1) / adim))])
        s._yuz(tuple(b0 + m - 1 - j for j in range(m)), [hucre_uv(h, .5, 0)] * m)
        s._yuz(tuple(b0 + adim * m + j for j in range(m)), [hucre_uv(h, .5, 1)] * m)

    def toka(s, c, yon, R=.017, r=.0065, h=BANT, n=14, m=6):
        Y = Vector(yon).normalized(); A = Y.orthogonal().normalized(); B = Y.cross(A); b = len(s.v); c = Vector(c)
        for i in range(n):
            a = 2 * math.pi * i / n; d = A * math.cos(a) + B * math.sin(a)
            for j in range(m): q = 2 * math.pi * j / m; s.v.append(c + d * (R + r * math.cos(q)) + Y * (r * 1.3 * math.sin(q)))
        for i in range(n):
            for j in range(m):
                k = (i + 1) % n; l = (j + 1) % m
                s._yuz((b + i * m + j, b + k * m + j, b + k * m + l, b + i * m + l), [hucre_uv(h, *w) for w in ((.2, .2), (.8, .2), (.8, .8), (.2, .8))])

    def topuz(s, c, yon, R, tur=2.6, kal=.012, h=(ORTA, ACIK)):
        """Topuz: tabandan tepeye daralan sarmal; sarımlar arası oluk 'bükülmüş saç' okutur."""
        Y = Vector(yon).normalized(); A = Y.orthogonal().normalized(); B = Y.cross(A); c = Vector(c)
        for kol in range(2):
            nok = []
            for i in range(15):
                t = i / 14; a = 2 * math.pi * tur * t / 1.6 + math.pi * kol; e = math.radians(-35 + 118 * t)
                nok.append(c + (A * math.cos(a) + B * math.sin(a)) * R * math.cos(e) * .80 + Y * R * math.sin(e) * .80)
            m = len(s.v); s.tutam(nok, kal * 1.25, kal, h[kol], adim=22, uc=.55, dip=.8, yuvarlak=True)
        # iç dolgu: sarımların arasından boşluk görünmesin
        b = len(s.v); n, k = 10, 6
        for i in range(n):
            for j in range(k + 1):
                a = 2 * math.pi * i / n; e = math.radians(-80 + 160 * j / k); s.v.append(c + (A * math.cos(a) + B * math.sin(a)) * R * .82 * math.cos(e) + Y * R * .82 * math.sin(e))
        for i in range(n):
            for j in range(k): s._yuz((b + i * (k + 1) + j, b + (i + 1) % n * (k + 1) + j, b + (i + 1) % n * (k + 1) + j + 1, b + i * (k + 1) + j + 1), [hucre_uv(KOYU, *w) for w in ((.2, .2), (.8, .2), (.8, .8), (.2, .8))])

    def bitir(s, ad, iskelet, mat):
        v = [s.k.bant_ez(p) for p in s.v]
        me = bpy.data.meshes.new(ad); me.from_pydata(v, [], s.f); L = me.uv_layers.new(name='UVMap').data
        i = 0
        for u in s.uv:
            for w in u: L[i].uv = w; i += 1
        me.materials.append(mat); me.validate(); import bmesh
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        me.shade_smooth(); ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
        ob.vertex_groups.new(name='head').add(range(len(v)), 1., 'REPLACE')
        ob.parent = iskelet; ob.modifiers.new('Armature', 'ARMATURE').object = iskelet
        ob['ucgen'] = sum(len(p.vertices) - 2 for p in me.polygons); return ob

# ---- saç çizgileri ----
def cizgi(on=14, yan=-6, arka=-34):
    """alın → şakak/favori → kulak arkası → ense"""
    def f(az):
        a = abs(az)
        if a < 80: return on + (yan - on) * _ss(48, 74, a)
        if a < 118: return yan + 14 * math.sin(math.pi * (a - 80) / 38)   # kulağın üstünden dolaşır
        return yan + (arka - yan) * _ss(118, 150, a)
    return f

# ---- Kadın ----
def geri_topla(s, az_g, el_g, n=20, off=.010, alt=None):
    """Bütün saç çizgisinden toplama noktasına taranan tutamlar."""
    alt = alt or cizgi(); d = s.k.yon(az_g, el_g)
    for i in range(n):
        az = -180 + 360 * (i + .5) / n; e = alt(az) + 2; a = s.k.yon(az, e); nok = []
        for t in (0, .3, .6, .85, 1):
            q = (a * (1 - t) + d * t); q = q.normalized() if q.length > .05 else d
            nok.append(C + q * (s.k.deri(q) + .003 + off * math.sin(math.pi * min(1, t * .9)) * .55 + .004 * t))
        s.tutam(nok, .0185, .0065, (ORTA, KOYU, ORTA, ACIK)[i % 4], adim=7, uc=.45, dip=.6)
    return s.k.P(az_g, el_g, .010), d

def percem(s, yanlar=(-1, 1), boy=.075, en=.0085):
    """Şakaktan yanağa inen iki ince tel: toplu saçta yüzü yumuşatır (bandın altından çıkar)."""
    for y in yanlar:
        a = s.k.P(y * 60, 4, .004); b = s.k.P(y * 62, -10, .009)
        s.tutam([a, b, b + Vector((y * .006, .004, -boy * .5)), b + Vector((-y * .003, .008, -boy))], en, .0045, ORTA, uc=0)

def k_atkuyrugu(s):
    s.kabuk(cizgi()); g, d = geri_topla(s, 180, 48)
    s.toka(g + d * .004, d); b = g + d * .006
    for i in range(10):
        a = 2 * math.pi * i / 9; x, z = (0, 0) if i == 9 else (math.cos(a), math.sin(a)); k = 1 + .10 * s.j(1)
        s.tutam([b + Vector((x * .006, 0, z * .006)), b + Vector((x * .020, -.032, .024 + z * .016)), b + Vector((x * .032, -.066 - z * .012, -.012 + z * .012)),
                 b + Vector((x * .034, -.070 - z * .020, -.080 * k)), b + Vector((x * .020, -.058 - z * .014, -.150 * k)), b + Vector((x * .010, -.078 - z * .006, -.196 * k))],
                .025, .016, (ORTA, ACIK, KOYU)[i % 3], adim=10, dip=.5, n=(x * .8, -1, z * .6))
    percem(s)

def k_orgu(s):
    s.kabuk(cizgi()); g, d = geri_topla(s, 180, 44); s.toka(g + d * .004, d); b = g + d * .010
    def yol(t): return b + Vector((0, -.010 - .080 * math.sin(math.pi * min(1, t * 1.3) * .5), .018 * math.sin(math.pi * min(1., t * 2.2)) - .150 * t ** 1.3))
    n = 7   # boyu ense hizasında biter: geri adımda (geri_r) baş geriye yatınca örgü sırta giriyordu (47 klip ölçümü)
    for i in range(n):
        t = i / n; r = .029 * (1 - .40 * t); p, q = yol(t), yol(t + 1.75 / n)
        for y in (-1, 1):   # iki yandan ortaya binen dilimler: V örgü
            s.tutam([p + Vector((y * r * .95, .004, .004)), p.lerp(q, .45) + Vector((y * r * .85, -r * .55, 0)), q + Vector((-y * r * .12, -r * .30, 0))], r * .62, r * .50, ORTA if (i + (y > 0)) % 2 else ACIK, adim=5, uc=.35, dip=.6, n=(y * .5, -1, .1))
    e = yol(1.06); s.toka(e, (0, .1, -1), .0095, .0045)
    for i in range(5): a = 2 * math.pi * i / 5; s.tutam([e, e + Vector((math.cos(a) * .012, math.sin(a) * .010, -.020)), e + Vector((math.cos(a) * .006, math.sin(a) * .006 - .004, -.048))], .008, .006, ORTA, adim=5, n=(math.cos(a), math.sin(a), 0))
    percem(s)

def k_ikiz_topuz(s):
    s.kabuk(cizgi()); alt = cizgi()
    for y in (-1, 1):
        d = s.k.yon(y * 122, 54)
        bas_ = [(y * (6 + 168 * i / 9), alt(6 + 168 * i / 9) + 2) for i in range(10)] + [(y * 3, 34), (y * 3, 52), (y * 5, 68), (y * 60, 86), (y * 176, 74), (y * 177, 52), (y * 177, 30), (y * 177, 8)]   # saç çizgisi + orta ayrık
        for i, (az, el) in enumerate(bas_):
            a = s.k.yon(az, el); nok = []
            for t in (0, .33, .66, 1): q = (a * (1 - t) + d * t).normalized(); nok.append(C + q * (s.k.deri(q) + .005 + .008 * math.sin(math.pi * t)))
            s.tutam(nok, .0185, .0065, (ORTA, KOYU, ACIK)[i % 3], adim=7, uc=.5, dip=.75)
        g = C + d * (s.k.deri(d) + .030); s.toka(g - d * .024, d, .026, .0055); s.topuz(g, d, .043)
    percem(s, boy=.085)

def dusen(s, az, zuc, acil, en, kal, h, kut=False, dalga=0., faz=0., tepe=84):
    """Tepeden inip bandın altında açılan tutam. zuc = ucun yüksekliği, acil = baştan uzaklık; kut = içe kıvrılan küt uç (bob)."""
    nok = [s.k.P(az, tepe, .006), s.k.P(az, 52, .013), s.k.P(az, 24, .010), s.k.P(az, 6, .006)]
    zuc += .016 * _ss(110, 165, abs(az)) * (0 if kut and h == KOYU else 1)   # ense kısa: vuruşta baş geriye yatınca saç formaya girmesin
    z0 = nok[-1].z; d = s.k.yon(az, 0); R = max(s.k.deri(d), s.k.deri(s.k.yon(az, -14))) + (.010 if 78 < abs(az) < 108 else 0)   # kulak saçın altında kalır
    for t in (.4, .75, 1):
        k = acil * (math.sin(math.pi * (.15 + .75 * t)) if kut else t ** .6) + dalga * math.sin(faz + t * 5.6)
        p = C + d * (R + k); p.z = z0 + (zuc - z0) * t; nok.append(p)
    s.tutam(nok, en, kal, h, adim=11, uc=.72 if kut else .38, dip=.35)

def _sira(n, on): return [((on + (360 - 2 * on) * i / (n - 1)) + 180) % 360 - 180 for i in range(n)]

def on_ayrik(s, ayr=-24):
    """Yandan ayrık ön: bandın üstünde iki yana dökülen geniş tutamlar (deri/kabuk açıkta kalmaz)."""
    for i, (u, v) in enumerate(((ayr - 30, 22), (ayr - 14, 21), (ayr + 6, 21), (ayr + 24, 21), (ayr + 42, 21), (ayr + 60, 22), (ayr + 74, 24))):
        s.tutam([s.k.P(ayr, 80, .010), s.k.P(ayr + (u - ayr) * .55, 54, .016), s.k.P(u, 34, .012), s.k.P(u, v - 4, .003)], .021, .0075, (ORTA, ACIK, KOYU)[i % 3], adim=7, dip=.5, uc=.5)

def k_bob(s):
    s.kabuk(cizgi())
    for i, az in enumerate(_sira(13, 62)): dusen(s, az, .772, .004, .0270, .0050, KOYU, True)
    for i, az in enumerate(_sira(14, 58)): dusen(s, az, .748, .024, .0250, .0085, (ORTA, ACIK, ORTA)[i % 3], True)
    on_ayrik(s)

def k_dalgali(s):
    s.kabuk(cizgi())
    for i, az in enumerate(_sira(13, 60)): dusen(s, az, .734, .016, .0310, .0090, KOYU, dalga=.004, faz=i * 1.9)
    for i, az in enumerate(_sira(14, 56)): dusen(s, az, .724 + s.j(.008), .028, .0290, .0120, (ORTA, ACIK, ORTA)[i % 3], dalga=.0105, faz=i * 2.3)
    on_ayrik(s, 4)

# ---- Erkek ----
def e_dokulu(s):   # dokulu kısa: öne taranmış küt tutamlar, yanlar kısa
    s.kabuk(cizgi())
    for r, (el, n) in enumerate(((86, 3), (72, 8), (57, 12), (43, 14), (32, 13))):
        for i in range(n):
            az = -180 + 360 * (i + .5 * (r % 2)) / n + s.j(6); p = s.k.P(az, el, .004); on = p + Vector((s.j(.006), .020, .012)); d = (on - C).normalized()
            du = (d + Vector((s.j(.10), .30, -.10))).normalized()
            if du.z < .38: du.z = .38; du.normalize()
            s.tutam([p, C + d * (s.k.deri(d) + .018), C + du * (s.k.deri(du) + .015 + s.j(.004))], .0195, .0095, (ORTA, KOYU, ORTA, ACIK)[(i + r) % 4], adim=5, dip=.7)

def e_yandan(s):   # yandan süpürme: solda ayrık, sağa ve geriye dökülen hacimli tepe
    s.kabuk(cizgi())
    for i in range(13):
        t = i / 12; kabar = .030 * (1 - t) + .008; az0 = -34 - 130 * t   # ayrık çizgisi alından enseye
        s.tutam([s.k.P(az0, 40 + 4 * t, .004), s.k.P(az0 * .8, 62, .008 + kabar), s.k.P(20 + 150 * t, 74 - 6 * t, .010 + kabar), s.k.P(48 + 118 * t, 46, .012 + kabar * .4), s.k.P(58 + 112 * t, 23, .004)], .0215, .0120, (ORTA, ACIK, KOYU)[i % 3], adim=9, dip=.6)
    for i in range(7):   # alın dalgası: kökü bandın hemen üstünde, geriye-sağa yatar
        x = -32 + i * 13; s.tutam([s.k.P(x, 23, .003), s.k.P(x + 2, 38, .030), s.k.P(x + 14, 60, .038), s.k.P(x + 42, 74, .020)], .0195, .0115, (ACIK, ORTA, KOYU)[i % 3], adim=7, dip=.8)
    _tepe_ense(s)
    for i in range(5):   # ayrığın kısa yanı: geriye taranır
        az = -40 - i * 20; s.tutam([s.k.P(az, 36, .005), s.k.P(az - 14, 30, .010), s.k.P(az - 30, 21, .004)], .0175, .0075, (KOYU, ORTA)[i % 2], adim=5, dip=.6)

def _tepe_ense(s, n=9):
    """tepeden enseye inen yelpaze: süpürülen tutamların arkasında kabuk açıkta kalmasın"""
    for i in range(n):
        az = 100 + 160 * i / (n - 1); s.tutam([s.k.P(az, 78, .010), s.k.P(az, 54, .015), s.k.P(az, 34, .010), s.k.P(az, 22, .003)], .0230, .0085, (ORTA, KOYU)[i % 2], adim=7, dip=.45, uc=.4)

def e_kivircik(s):   # kıvırcık tepe: iri, sık bukleler, yanlar kısa
    s.kabuk(cizgi())
    for r, (el, n) in enumerate(((90, 1), (72, 6), (56, 11), (41, 15), (27, 17))):
        for i in range(n):
            az = -180 + 360 * (i + .5 * (r % 2)) / n + s.j(5); c = s.k.P(az, el + s.j(3), .015 - .002 * r + .005 * s.r.random()); d = (c - C).normalized()
            A = d.orthogonal().normalized(); B = d.cross(A); f = s.r.uniform(0, 6.28); R = .0195 - .0018 * r + s.j(.0015); yn = s.r.choice((-1, 1)); nok = []
            for k in range(7): t = k / 6; a = f + yn * t * 2 * math.pi * 1.3; rr = R * (1 - .72 * t); nok.append(c + (A * math.cos(a) + B * math.sin(a)) * rr + d * (.020 * t - .010))
            s.tutam(nok, .0130, .0115, (ORTA, ACIK, ORTA, KOYU)[(i + r) % 4], adim=8, uc=.35, dip=.8, n=d, sirt=.05)

def e_topuz(s):   # erkek topuzu: tepe geriye toplanır, yanlar ve ense kısa
    s.kabuk(cizgi()); g, d = geri_topla(s, 180, 58, 18, .016, lambda az: 20)
    s.toka(g + d * .002, d, .018, .005); s.topuz(g + d * .028, d, .036, kal=.0115)

def e_geriye(s):   # geriye taralı orta boy: alından enseye akar, bandın altında dışa kalkan uçlar
    s.kabuk(cizgi())
    def yol(x, k, uc_el, uc_off):
        """x: -1..1 alın boyunca. Önden arkaya, başın üstünden paralel akan çizgi."""
        nok = []
        for i, a in enumerate((20, 48, 86, 126, 160)):   # ön-arka düzlemde açı
            r = math.radians(a); d = Vector((x * (.62 + .30 * math.sin(r)), math.cos(r), math.sin(r) * (1 - .45 * abs(x)))).normalized(); nok.append(C + d * (s.k.deri(d) + (.003, .012 + k, .010 + k, .010, .004)[i]))
        az = math.degrees(math.atan2(d.x, d.y)); return nok + [s.k.P(az, -5, .009), s.k.P(az, uc_el, uc_off)]
    for kat, n in ((0, 9), (1, 8)):
        for i in range(n):
            x = -1 + 2 * (i + .5 * kat) / 8; s.tutam(yol(x, .020 * (1 - .6 * abs(x)) - .008 * kat, -17 + 5 * kat + s.j(3), .024 + s.j(.005)), .0240, .0110, (ORTA, ACIK, KOYU)[(i + kat) % 3], adim=12, dip=.75)
    for y in (-1, 1):   # şakak: bandın üstünden kulağın arkasına
        for i in range(3): s.tutam([s.k.P(y * (48 + i * 14), 21, .003), s.k.P(y * (80 + i * 14), 33 - i * 3, .011), s.k.P(y * (122 + i * 12), 24, .008), s.k.P(y * (138 + i * 12), 2, .005), s.k.P(y * (144 + i * 11), -14 - i * 2, .024)], .0195, .0085, (KOYU, ORTA, ACIK)[i], adim=10, dip=.6)

SACLAR = (   # (kimlik, ad, kadın mı, üretici)
    ('s3_atkuyrugu', 'Yüksek at kuyruğu', True, k_atkuyrugu), ('s3_orgu', 'Yüksek örgü', True, k_orgu), ('s3_ikiz_topuz', 'İkiz topuz', True, k_ikiz_topuz),
    ('s3_bob', 'Çene boyu bob', True, k_bob), ('s3_dalgali', 'Omuz üstü dalgalı', True, k_dalgali),
    ('s3_dokulu', 'Dokulu kısa', False, e_dokulu), ('s3_yandan', 'Yandan süpürme', False, e_yandan), ('s3_kivircik', 'Kıvırcık tepe', False, e_kivircik),
    ('s3_erkek_topuz', 'Erkek topuzu', False, e_topuz), ('s3_geriye', 'Geriye taralı', False, e_geriye))

def kur(kimlik, kafa, iskelet, mat):
    for id_, _, _, f in SACLAR:
        if id_ == kimlik: s = Sac(kafa, 7); f(s); return s.bitir('sac_' + id_ + '__sac', iskelet, mat)
    raise KeyError(kimlik)
