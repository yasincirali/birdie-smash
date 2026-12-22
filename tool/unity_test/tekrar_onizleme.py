# Sayı tekrarı önizlemesi (2026-12-22): TekrarOlc.cs'nin yazdığı JSON (Core maçı + Core/TekrarKurgu kamerası) aynı FBX ve kliplerle
# Blender'da çizilir. Unity görüntüsü DEĞİLDİR: kamera yeri, kesme, hız, kadraj ve kort ölçüleri oyunla aynıdır; ışık, kumaş,
# seyirci ve duvar yaklaşıktır; PlayerView'ın gövde katmanları (alt beden, bakış, yüz) yoktur.
#   python3 -I tool/unity_test/tekrar_onizleme.py -- <json> <çıktı klasörü> <saha> [kareler: a,b,c | hepsi | n/N] [eski]
import bpy, sys, json, math, os, random, bmesh
from mathutils import Vector, Matrix, Quaternion
a = sys.argv[sys.argv.index('--') + 1:]; KAYIT, OUT, SAHA = a[:3]; SEC = a[3] if len(a) > 3 else 'hepsi'; ESKI = 'eski' in a[4:]
os.makedirs(OUT, exist_ok=True); D = json.load(open(KAYIT)); KR = D['kareler']
KOK = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')); K = KOK + '/unity/BirdieSmash/Assets/Resources/karakter/'
RX, RY, SPP = int(os.environ.get('RX', 390)), int(os.environ.get('RY', 844)), int(os.environ.get('SPP', 12))
L, CW = 13.4, 6.1; NET = L / 2; MID = CW / 2; SL, SR, SSL = .46, CW - .46, 1.98; NETH, NETP = 1.524, 1.55
U = lambda v: Vector((v[0], v[2], v[1]))                      # Unity (x, yukarı, z) → Blender
B = lambda x, y, z: Vector((x - MID, NET - y, z))              # kort → Blender
hx = lambda h, k=1.: tuple(((int(h.lstrip('#')[i:i + 2], 16) / 255 * k) ** 2.2) for i in (0, 2, 4)) + (1,)
SAHALAR = {'salon': ('#2e7a4f', '#2b3a42', '#11181d', '#22313d', '#11181d', '#7fd3c7', .6), 'turnuva': ('#237a4b', '#1d3b6e', '#0b1424', '#24457a', '#0b1424', '#c4ed3f', .92),
           'neon': ('#22705a', '#1d1b4c', '#0c0a2a', '#2c2470', '#0d0b2e', '#5ff3ff', .7)}
KORT, CEVRE, UST, DUV0, DUV1, VURGU, DOL = SAHALAR[SAHA]
bpy.ops.wm.read_homefile(use_empty=True); sc = bpy.context.scene
_m = {}
def mat(ad, c, puruz=.6, em=0., alfa=1., tex=None, texem=False, yakin=False):
    if ad in _m: return _m[ad]
    m = bpy.data.materials.new(ad); m.use_nodes = True; nt = m.node_tree; p = nt.nodes['Principled BSDF']; p.inputs['Base Color'].default_value = c; p.inputs['Roughness'].default_value = puruz; p.inputs['Specular IOR Level'].default_value = .3
    if em: p.inputs['Emission Color'].default_value = c; p.inputs['Emission Strength'].default_value = em
    if alfa < 1: p.inputs['Alpha'].default_value = alfa
    if tex is not None:
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = tex if not isinstance(tex, str) else bpy.data.images.load(tex, check_existing=True)
        if yakin: t.interpolation = 'Closest'
        nt.links.new(t.outputs['Color'], p.inputs['Emission Color' if texem else 'Base Color'])
        if texem: p.inputs['Emission Strength'].default_value = em or 1; p.inputs['Base Color'].default_value = (0, 0, 0, 1)
    _m[ad] = m; return m
def ekle(ad, v, f, m, uv=None, yum=False):
    me = bpy.data.meshes.new(ad); me.from_pydata([tuple(q) for q in v], [], f); me.update()
    for q in (m if isinstance(m, list) else [m]): me.materials.append(q)
    if uv: l = me.uv_layers.new(); [setattr(l.data[i], 'uv', uv[i]) for i in range(len(l.data))]
    if yum: me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
    o = bpy.data.objects.new(ad, me); sc.collection.objects.link(o); return o
def kutu(ad, c, s, m):
    x, y, z = [q / 2 for q in s]; v = [Vector(c) + Vector((i * x, j * y, k * z)) for i in (-1, 1) for j in (-1, 1) for k in (-1, 1)]
    return ekle(ad, v, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m)
def silindir(ad, c, r, h, m, n=12): 
    v = [Vector(c) + Vector((math.cos(i * 2 * math.pi / n) * r, math.sin(i * 2 * math.pi / n) * r, z)) for z in (-h / 2, h / 2) for i in range(n)]
    return ekle(ad, v, [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)] + [tuple(range(n, 2 * n))], m)
def levha(ad, c, en, boy, m, yaw=0.):   # dik dörtgen, yüzü −Y'ye (yaw ile döner)
    x, z = en / 2, boy / 2; R = Matrix.Rotation(yaw, 3, 'Z'); return ekle(ad, [Vector(c) + R @ Vector(q) for q in ((-x, 0, -z), (x, 0, -z), (x, 0, z), (-x, 0, z))], [(0, 1, 2, 3)], m, [(0, 0), (1, 0), (1, 1), (0, 1)])
def resim(ad, W, H, f):
    im = bpy.data.images.new(ad, W, H); px = []
    for y in range(H):
        for x in range(W): px += [*f(x, y), 1]
    im.pixels = px; im.pack(); return im
# ---- zemin, çizgiler ----
kutu('salon', (0, 0, -.07), (120, 120, .1), mat('salon', hx(UST), .9)); kutu('cevre', (0, 0, -.013), (CW + 3.2, L + 4.2, .01), mat('cevre', hx(CEVRE), .75)); kutu('kort', (0, 0, -.009), (CW + 1, L + 2, .01), mat('kort', hx(KORT), .85))
bey = mat('cizgi', hx('#f2f7f2'), .6, .9 if SAHA == 'neon' else 0); w = .04; M = MID
for x0, y0, x1, y1 in [(0, 0, CW, w), (0, L - w, CW, L), (0, 0, w, L), (CW - w, 0, CW, L), (SL, 0, SL + w, L), (SR - w, 0, SR, L), (0, NET - SSL - w, CW, NET - SSL), (0, NET + SSL, CW, NET + SSL + w), (0, .76, CW, .8), (0, L - .8, CW, L - .76), (M - w / 2, 0, M + w / 2, NET - SSL), (M - w / 2, NET + SSL, M + w / 2, L)]:
    p, q = B(x0, y0, 0), B(x1, y1, 0); cz = .003 + .0004 * len([o for o in sc.objects if o.name.startswith('cizgi_')]); ekle('cizgi_', [(p.x, p.y, cz), (q.x, p.y, cz), (q.x, q.y, cz), (p.x, q.y, cz)], [(0, 1, 2, 3)], bey)
# ---- file ----
direk = mat('direk', hx('#e9eef0'), .35)
for x in (0, CW): silindir('direk', B(x, NET, NETP / 2), .02, NETP, direk)
def ust(x): u = (x - MID) / MID; return NETH + (NETP - NETH) * u * u
N = 160; V = []; F = []
for i in range(N + 1):   # düşey ip
    x = CW * i / N; z = ust(x)
    b0 = len(V); V += [B(x - .0011, NET, z - .76), B(x + .0011, NET, z - .76), B(x + .0011, NET, z), B(x - .0011, NET, z)]; F.append((b0, b0 + 1, b0 + 2, b0 + 3))
for j in range(21):
    for i in range(12):
        xa, xb = CW * i / 12, CW * (i + 1) / 12; za, zb = ust(xa) - .76 * j / 20, ust(xb) - .76 * j / 20; b0 = len(V); V += [B(xa, NET, za - .0011), B(xb, NET, zb - .0011), B(xb, NET, zb + .0011), B(xa, NET, za + .0011)]; F.append((b0, b0 + 1, b0 + 2, b0 + 3))
ekle('ag', V, F, mat('ag', hx('#2a2320'), .8)); V = []; F = []
for i in range(25): x = CW * i / 24; V += [B(x, NET - .006, ust(x) - .075), B(x, NET - .006, ust(x)), B(x, NET + .006, ust(x)), B(x, NET + .006, ust(x) - .075)]
for i in range(24): F += [(4 * i, 4 * i + 4, 4 * i + 5, 4 * i + 1), (4 * i + 1, 4 * i + 5, 4 * i + 6, 4 * i + 2), (4 * i + 2, 4 * i + 6, 4 * i + 7, 4 * i + 3)]
ekle('bant', V, F, mat('bant', hx('#f6f7f5'), .6))
# ---- A-panolar (CourtView: 0,75 m, 15° eğik, köşede 45°) ----
from PIL import Image, ImageDraw, ImageFont
def led(yazi, renk, n=90):
    f = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 13); im = Image.new('L', (n, 17), 0); d = ImageDraw.Draw(im); wt = d.textlength(yazi, font=f); d.text(((n - wt) / 2, 0), yazi, font=f, fill=255)
    S = 6; c = tuple(int(renk[i:i + 2], 16) / 255 for i in (1, 3, 5)); b = (.012, .02, .035)
    def g(x, y):
        on = im.getpixel((x // S, 16 - y // S)) > 110; r = ((x % S - 2.5) ** 2 + (y % S - 2.5) ** 2) < 5.2; return c if on and r else (.03, .04, .06) if r else b
    return resim('led' + yazi, n * S, 17 * S, g)
LED = [mat('led0', (0, 0, 0, 1), .5, 1.7, tex=led('BIRDIE SMASH', '#c4ed3f'), texem=True), mat('led1', (0, 0, 0, 1), .5, 1.7, tex=led('SMASH 300', '#ff9a3c'), texem=True)]; kasa = mat('kasa', hx('#1f2a36'), .5)
def pano(p0, p1, i):   # ön yüz korta (merkeze) bakar
    p0, p1 = B(*p0, 0), B(*p1, 0); d = (p1 - p0); l = d.length - .03; d.normalize(); n = Vector((-d.y, d.x, 0)); o = (p0 + p1) / 2
    if n.dot(-o) < 0: n = -n; d = -d
    h, t = .75, .75 * math.tan(math.radians(15)); x = d * (l / 2); up = Vector((0, 0, 1))
    v = [o - x, o + x, o + x - n * t + up * h, o - x - n * t + up * h, o - x - n * .25, o + x - n * .25, o + x - n * .25 + up * h, o - x - n * .25 + up * h]
    ekle('pano', v, [(0, 1, 2, 3), (5, 4, 7, 6), (3, 2, 6, 7), (0, 3, 7, 4), (1, 5, 6, 2)], kasa)
    e = n * .006; q = lambda s, z: o + d * (s * (l / 2 - .04)) - n * (t * z / h) + up * z + e
    ekle('bant', [q(1, .225), q(-1, .225), q(-1, .525), q(1, .525)], [(0, 1, 2, 3)], LED[i % 2], [(0, 0), (1, 0), (1, 1), (0, 1)])
E_, YB, C_ = 1.25, -1.25, .8; en = (CW + 2 * E_ - 2 * C_) / 4
for uc in ((0,) if ESKI else (0, 1)):
    fy = (lambda y: y) if uc == 0 else (lambda y: L - y)
    for i in range(4): pano((-E_ + C_ + en * i, fy(YB)), (-E_ + C_ + en * (i + 1), fy(YB)), (0, 1, 1, 0)[i])
    for x, s in ((-E_, 1), (CW + E_, -1)): pano((x + s * C_, fy(YB)), (x, fy(YB + C_)), 0)
    for x in (-E_, CW + E_):
        for i in range(3): pano((x, fy(YB + C_ + en * i)), (x, fy(YB + C_ + en * (i + 1))), i)
if ESKI:
    for x in (-E_, CW + E_):
        for i in range(2): pano((x, NET + 1.9 + en * i), (x, NET + 1.9 + en * (i + 1)), i)
# ---- seyirci (SeyirciKit'e yakın: oturan, sivri gövde, kollar, baş, saç) ----
rnd = random.Random(7); giysi = ['#e85d4f', '#3f7fd8', '#f2c14e', '#f4f1ea', '#2c3e50', '#8e5bd1', '#3fb37f', '#ff8a3c', '#d94f8a', '#5fc4d9']; ten = ['#f1c9a5', '#d9a57a', '#a8714a', '#6e4a2f', '#f5d6bb']; alt = ['#2c3e50', '#1d2b3a', '#3b3f46', '#4a3f35']; sac = ['#1e1610', '#2b1d14', '#4a3220', '#6b4a2b', '#b89060']
def govde(poz):
    V, F, I = [], [], []
    def k8(a, b, i): 
        o = len(V); V.extend(a + b); F.extend([(o, o + 3, o + 2, o + 1), (o + 4, o + 5, o + 6, o + 7)] + [(o + q, o + (q + 1) % 4, o + 4 + (q + 1) % 4, o + 4 + q) for q in range(4)]); I.extend([i] * 6)
    def kol(p, q, e, i):
        p, q = Vector(p), Vector(q); d = (q - p).normalized(); r = Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((0, 0, 1)); s = d.cross(r).normalized() * e / 2; u = s.cross(d).normalized() * e / 2
        k8([p - s - u, p + s - u, p + s + u, p - s + u], [q - s - u, q + s - u, q + s + u, q - s + u], i)
    def g(z0, z1, a0, a1, b0, b1, i): k8([Vector((x * a0 / 2, y * b0 / 2, z0)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [Vector((x * a1 / 2, y * b1 / 2, z1)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))], i)
    g(0, .16, .32, .3, .24, .22, 2); g(.16, .56, .29, .38, .2, .2, 0)
    for s in (-1, 1):
        kol((s * .09, .05, .1), (s * .1, .42, .13), .13, 2); kol((s * .1, .42, .13), (s * .1, .42, -.3), .1, 2)
        if poz: kol((s * .2, 0, .5), (s * .26, .1, .74), .09, 0); kol((s * .26, .1, .74), (s * .2, .14, 1.0), .075, 1)
        else: kol((s * .2, 0, .5), (s * .24, .1, .28), .09, 0); kol((s * .24, .1, .28), (s * .12, .32, .2), .075, 1)
    for r, i, c, z0 in ((.115, 1, .7, -1), (.123, 3, .715, .15)):
        for j in range(8):
            for q in range(12):
                P = lambda j, q: Vector((math.sin(math.pi * j / 8) * math.cos(2 * math.pi * q / 12) * r, math.sin(math.pi * j / 8) * math.sin(2 * math.pi * q / 12) * r - (.012 if i == 3 else 0), c + math.cos(math.pi * j / 8) * r))
                if i == 3 and j > 3: continue
                o = len(V); V.extend([P(j, q), P(j + 1, q), P(j + 1, q + 1), P(j, q + 1)]); F.append((o, o + 1, o + 2, o + 3)); I.append(i)
    return V, F, I
G = [govde(0), govde(1)]
def seyirci(p, yaw):
    V, F, I = G[1 if rnd.random() < .3 else 0]; s = .93 + rnd.random() * .13; R = Matrix.Rotation(yaw + (rnd.random() - .5) * .28, 3, 'Z')
    gi, t, al, sa = rnd.choice(giysi), rnd.choice(ten), rnd.choice(alt), rnd.choice(sac)
    o = ekle('seyirci', [R @ v * s + p for v in V], F, [mat('g' + gi, hx(gi, .8), .8), mat('t' + t, hx(t, .85), .7), mat('a' + al, hx(al), .8), mat('s' + sa, hx(sa), .8)]); o.data.polygons.foreach_set('material_index', I)
BAS = [mat('bas0', hx('#1f2e37'), .8), mat('bas1', hx('#16222a'), .8)]; DER, YUK = .55, .42
def arka_tribun(y0, yon):   # y0: ilk basamağın korta bakan kenarı (kort y), yon −1 uzak uç, +1 yakın uç
    for r in range(2):
        ya = y0 + yon * r * DER; z = .55 + r * YUK; kutu('basamak', B(MID, ya + yon * DER / 2, z / 2), (CW + 3.2, DER, z), BAS[r]); x = -1.3
        while x < CW + 1.4:
            if rnd.random() <= DOL: seyirci(B(x + (rnd.random() - .5) * .1, ya + yon * DER / 2, z), math.pi if yon < 0 else 0)
            x += .55
def yan_tribun(ya, yb):
    for s in (-1, 1):
        for r in range(2):
            z = .55 + r * YUK; xs = (-1.3 - (r + .5) * DER) if s < 0 else CW + 1.3 + (r + .5) * DER; kutu('basamak', B(xs, (ya + yb) / 2, z / 2), (DER, abs(yb - ya), z), BAS[r]); y = ya + .3
            while y < yb - .2:
                if rnd.random() <= DOL: seyirci(B(xs + s * .15, y + (rnd.random() - .5) * .1, z), -math.pi / 2 if s < 0 else math.pi / 2)
                y += .55
KOR = 1.4
arka_tribun(-1.45, -1); yan_tribun(-1., NET + 2.6)
if not ESKI: arka_tribun(L + 1.25 + .3 + KOR, 1); yan_tribun(NET + 2.6, L + 1.)
# ---- duvarlar (CourtView.ArkaPlan + UstSalon) ----
def duvar(c, en, yaw):
    H = 9.; d = lambda x, y: tuple((int(DUV0[i:i + 2], 16) * (1 - k) + int(DUV1[i:i + 2], 16) * k) / 255 for k in ((lambda u: u * u * (3 - 2 * u))(y / 63),) for i in (1, 3, 5))
    c = Vector(c); n = Matrix.Rotation(yaw, 3, 'Z') @ Vector((0, -1, 0)); xv = Matrix.Rotation(yaw, 3, 'Z') @ Vector((1, 0, 0)); em = lambda ad, col, g: mat(ad, col, .9, g)
    levha('duvar', c + Vector((0, 0, H / 2 - .2)), en, H, mat('duvar', (0, 0, 0, 1), 1, 1., tex=resim('duvar', 4, 64, d), texem=True) if 'duvar' not in _m else _m['duvar'], yaw)
    if 'kat' not in _m:
        from PIL import ImageFilter   # netlik dışı tribün: yuvarlak omuz + baş, sonra bulanıklık (CourtView.KalabalikYumusakTex ile aynı kural)
        r2 = random.Random(5); W_, H_ = 512, 96; im = Image.new('RGB', (W_ * 2, H_ * 2), (20, 28, 38)); d2 = ImageDraw.Draw(im); mx_ = lambda h, q: tuple(int((1 - q) * z + q * int(h[i:i + 2], 16)) for z, i in zip((20, 28, 38), (1, 3, 5)))
        for s_ in range(3, -1, -1):
            yb = H_ * 2 - 6 - s_ * 46; so = .62 - s_ * .12
            for x in range(8 + (s_ % 2) * 9, W_ * 2 - 10, 19):
                if r2.random() > .82: continue
                xx = x + r2.randint(-2, 2); d2.rounded_rectangle((xx - 8, yb - 24, xx + 8, yb + 10), 7, fill=mx_(r2.choice(giysi), so)); d2.ellipse((xx - 5, yb - 36, xx + 5, yb - 24), fill=mx_(r2.choice(ten), so * .85)); d2.pieslice((xx - 6, yb - 38, xx + 6, yb - 25), 180, 360, fill=mx_('#2b1d14', so))
        im = im.resize((W_, H_), Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.6)); P_ = im.load(); px = [[tuple(q / 255 for q in P_[x, H_ - 1 - y]) for x in range(W_)] for y in range(H_)]
        mat('kat', (0, 0, 0, 1), 1, 1., tex=resim('kat', W_, H_, lambda x, y: px[y][x]), texem=True)
    levha('kat', c + n * .02 + Vector((0, 0, 3.4)), en * .92, 1.8, _m['kat'], yaw); levha('serit', c + n * .03 + Vector((0, 0, 2.38)), en * .92, .14, em('serit', hx(VURGU, .75), .8), yaw)
    ar = em('armatur', (1, .93, .78, 1), 1.6)
    for sira in range(3):
        for i in range(4):
            for s in (-1, 1):
                x = s * (2.8 + i * 1.6)
                if abs(x) < en / 2 - .6: levha('arm', c + n * .04 + xv * x + Vector((0, 0, 6.2 + sira * .8)), (.55 - sira * .1) * 1.1, (.55 - sira * .1) * .26, ar, yaw)
    if SAHA == 'turnuva':
        cf = [('#d8323c', '#f4f1ea'), ('#1f5fbf', '#f2c14e'), ('#2e9a5a', '#f4f1ea'), ('#f4f1ea', '#c8102e'), ('#111111', '#f2c14e'), ('#0b3d91', '#d8323c')]; x = -en * .44; i = 0
        while x < en * .44:
            if abs(x) >= 2.5:
                for s, h in zip((-.17, .17), cf[i % 6]): levha('flama', c + n * .03 + xv * (x + s) + Vector((0, 0, 4.85)), .34, .7, em('f' + h, hx(h, .8), .8), yaw)
                i += 1
            x += 1.15
    elif SAHA == 'neon':
        r3 = random.Random(26)
        for s in (-1, 1):
            for i in range(4): h = r3.choice(['#ff4fc8', '#8b5cff', '#38e8ff', '#3f7bff', '#ff3d7f']); levha('neon', c + n * .03 + xv * s * (3.3 + i * 1.75) + Vector((0, 0, .9 + r3.random() * 1.2)), .5, .9 + r3.random() * .9, em('n' + h, hx(h), 1.6), yaw)
duvar((0, 10.3, 0), 22, 0)
YAKIN_DUVAR = -(L / 2 + 1.25 + .3 + KOR + 2 * DER + 2.1)
if not ESKI:
    duvar((0, YAKIN_DUVAR, 0), 22, math.pi); boy = 10.3 - YAKIN_DUVAR
    for s in (-1, 1): duvar((s * 11, (10.3 + YAKIN_DUVAR) / 2, 0), boy, -s * math.pi / 2)
# ---- hakem sandalyeleri ----
met, koyu = mat('metal', hx('#cfd6d4'), .4), mat('koyu', hx('#3a4a52'), .7)
for dx in (-.22, .22):
    for dy in (-.22, .22): silindir('ayak', B(-.75 + dx, NET + dy, .75), .018, 1.5, met)
kutu('oturak', B(-.75, NET, 1.5), (.5, .5, .05), koyu); kutu('sirtlik', B(-.99, NET, 1.8), (.04, .5, .55), koyu); kutu('ayaklik', B(-.33, NET, 1.0), (.3, .5, .04), met)
for dx in (-.17, .17):
    for dy in (-.17, .17): silindir('ayak', B(CW + .6 + dx, NET - .1 + dy, .22), .015, .45, met)
kutu('oturak', B(CW + .6, NET - .1, .45), (.4, .4, .05), koyu); kutu('sirtlik', B(CW + .79, NET - .1, .7), (.04, .4, .45), koyu); silindir('olcer', B(CW + .1, NET + .2, .575), .01, 1.15, direk)
for p, yaw in ((B(-.75, NET, 1.53), -math.pi / 2), (B(CW + .6, NET - .1, .48), math.pi / 2)):
    V, F, I = G[0]; R = Matrix.Rotation(yaw, 3, 'Z'); o = ekle('hakem', [R @ v * 1.05 + p for v in V], F, [mat('hk', hx('#15203a'), .8), _m.get('t#d9a57a') or mat('t#d9a57a', hx('#d9a57a', .85)), mat('ha', hx('#20242c'), .8), mat('s#1e1610', hx('#1e1610'))]); o.data.polygons.foreach_set('material_index', I)
# ---- oyuncular ----
SCALE = 1.75
def egriler(o):
    ad = o.animation_data; act = ad.action if ad else None
    if not act: return []
    try: return list(act.fcurves)
    except AttributeError: pass
    from bpy_extras import anim_utils
    cb = anim_utils.action_get_channelbag_for_slot(act, ad.action_slot); return list(cb.fcurves) if cb else []
class Oyuncu:
    def __init__(s, model, forma, gizle=()):
        s.clips = {c['name']: c for c in json.load(open(K + model + '_clips.json'))['clips']}
        once = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=K + model + '.fbx', anim_offset=0.0); yeni = [o for o in bpy.data.objects if o not in once]
        s.root = [o for o in yeni if o.parent is None and o.type == 'EMPTY'][0]; s.ch = []
        for o in yeni:
            for fc in egriler(o):
                dp = fc.data_path
                if dp.endswith('rotation_quaternion'): (o.path_resolve(dp.rsplit('.', 1)[0]) if '.' in dp else o).rotation_mode = 'QUATERNION'
                s.ch.append((o, dp, fc.array_index, fc))
        for o in yeni:
            if o.animation_data: o.animation_data_clear()
        atlas = mat('atlas_' + model, (1, 1, 1, 1), .72, tex=K + model + '_govde.png')
        for o in yeni:
            if o.type != 'MESH': continue
            n = o.name.split('.')[0]; t = n.split('__')[-1]
            if t == 'isaret' or n.startswith(('Cone', 'Sphere')) or n.startswith('ayk_') and not n.startswith('ayk_klasik') or n.startswith('sac_') and n != ('sac_sprint__sac' if model == 'oyuncak' else 'sac_kisa__sac'): o.hide_render = True; continue
            for i, m in enumerate(o.data.materials):
                b = m.name.lower()
                if 'body' in b or b.startswith(('sp_boya', 'ayk_ust_sp')): y = atlas
                elif t == 'sac': y = mat('sac_sprint', (1, 1, 1, 1), .6, tex=K + 'oyuncak_sprint_sac_renk.png') if model == 'oyuncak' else mat('sac_kisa', hx('#1c1410'), .7)
                elif t == 'cerceve': y = mat('cerceve' + forma, hx('#2f6bf2' if model == 'oyuncak' else '#e8483a'), .35)
                elif t in ('tel', 'tel2'): y = mat('tel', hx('#eef2f5'), .5)
                elif t == 'grip': y = mat('grip', hx('#f2f2f2'), .8)
                elif t in ('forma', 'bant', 'bilek'): y = mat('forma' + forma, hx(forma), .7)
                elif t == 'koyu' or 'sort' in b: y = mat('koyu_r', hx('#1c2230'), .5)
                else: y = mat('ayk', hx('#e6e8ea'), .6)
                o.data.materials[i] = y
        s.R0 = s.root.matrix_world.copy(); s.cal = 0.
        s.poz('idle', 0); bpy.context.view_layer.update()
        hd = [o for o in yeni if o.name.startswith('bas__')][0]; ey = [o for o in yeni if o.name.startswith('goz__')][0]
        f = ey.matrix_world.translation - hd.matrix_world.translation; s.cal = math.atan2(f.x, f.y) if Vector((f.x, f.y)).length > 1e-5 else 0.
    def poz(s, c, ph):
        c = s.clips.get(c, s.clips['idle']); n = c.get('poses', 2); t = ph % 1 if c.get('loop') else min(1, max(0, (ph * n - .5) / max(1, n - 1))); f = c['first'] + t * (c['last'] - c['first'])
        for o, dp, i, fc in s.ch:
            try: o.path_resolve(dp)[i] = fc.evaluate(f)
            except Exception: pass
    def koy(s, p, c, ph, yaw, tilt, don):
        s.poz(c, ph); s.root.matrix_world = Matrix.Translation(U(p)) @ Matrix.Rotation(yaw - math.radians(don), 4, 'Z') @ Matrix.Rotation(tilt, 4, 'Y') @ Matrix.Rotation(s.cal, 4, 'Z') @ Matrix.Scale(SCALE, 4) @ s.R0
    # ---- kol katmanları (PlayerView.UstKol + Uzan/UzanKol'un sadesi): üstten vuruşta el omuzun üstünde, temasta raket kafası topta ----
    def kemik(s, ad):
        if not hasattr(s, 'arm'): s.arm = [o for o in bpy.data.objects if o.type == 'ARMATURE' and o.parent == s.root][0]; s.kafa = [o for o in s.arm.children_recursive if o.name.startswith('raket_kafa')][0]
        return s.arm.pose.bones[ad]
    def yer(s, ad): return s.arm.matrix_world @ s.kemik(ad).head
    def kafaYer(s): bpy.context.view_layer.update(); s.kemik('hand_r'); return sum([s.kafa.matrix_world @ Vector(c) for c in s.kafa.bound_box], Vector()) / 8
    def dondur(s, ad, q):
        b = s.kemik(ad); W = s.arm.matrix_world; h = W @ b.head; b.matrix = W.inverted() @ Matrix.Translation(h) @ q.to_matrix().to_4x4() @ Matrix.Translation(-h) @ W @ b.matrix; bpy.context.view_layer.update()
    def elGotur(s, hedef, kutup):
        S, E, H = 'upperarm_r', 'lowerarm_r', 'hand_r'; Q = (s.arm.matrix_world @ s.kemik(H).matrix).to_quaternion(); a, b, c = s.yer(S), s.yer(E), s.yer(H); la, lb = (b - a).length, (c - b).length
        d = hedef - a; L_ = min(d.length, (la + lb) * .995); d.normalize(); x = (la * la - lb * lb + L_ * L_) / (2 * L_); y = math.sqrt(max(0, la * la - x * x)); k = (kutup - d * kutup.dot(d)).normalized()
        s.dondur(S, (b - a).rotation_difference(a + d * x + k * y - a)); s.dondur(E, (s.yer(H) - s.yer(E)).rotation_difference(a + d * L_ - s.yer(E))); s.dondur(H, Q @ (s.arm.matrix_world @ s.kemik(H).matrix).to_quaternion().inverted())
    def ustKol(s, c, ph, yaw):
        if c not in ('clear', 'smash', 'drop', 'jump', 'rth'): return
        hit = .6464; yum = lambda u: (lambda u: u * u * (3 - 2 * u))(max(0, min(1, u))); w = yum((ph - hit + .4) / .25) * (1 - yum((ph - hit - .06) / .22))
        if w < .01: return
        s.kemik('hand_r'); R = Matrix.Rotation(yaw, 3, 'Z'); fw, ri, up = R @ Vector((0, 1, 0)), R @ Vector((1, 0, 0)), Vector((0, 0, 1)); a, b, c_ = s.yer('upperarm_r'), s.yer('lowerarm_r'), s.yer('hand_r'); L_ = (b - a).length + (c_ - b).length
        g = a + up * L_ * .5 + ri * L_ * .12 - fw * L_ * .12; t = a + up * L_ * .86 + ri * L_ * .1 + fw * L_ * .22; d = g.lerp(t, yum((ph - hit + .2) / .2)) - c_; k = max(0, min(1, d.z / (.15 * L_))) * w
        if k > .01: s.elGotur(c_ + d * k, ri - fw * .2)
    def uzan(s, D_, w):   # kalça payı + omurga eğimi yerine kök kayması, kalan kolda ve bilekte
        if w < .01: return
        y = Vector((D_.x, D_.y, 0)) * w * .55; y = y if y.length < .32 else y.normalized() * .32; y.y = min(y.y, max(0, -.75 - s.root.matrix_world.translation.y)) if y.y > 0 else y.y;   # file önünde gövde fileye girmesin
        s.root.matrix_world = Matrix.Translation(y) @ s.root.matrix_world; bpy.context.view_layer.update()
        k0 = s.kafaYer(); h = k0 + D_ * w - y; E = s.yer('lowerarm_r') - (s.yer('upperarm_r') + s.yer('hand_r')) / 2; s.elGotur(s.yer('hand_r') + h - k0, E if E.length > .02 else Vector((1, 0, 0)))
        for _ in range(2):
            e = s.yer('hand_r'); q = (s.kafaYer() - e).rotation_difference(h - e); q = Quaternion().slerp(q, min(1, math.radians(26) / max(1e-4, q.angle))); s.dondur('hand_r', q)
BEN = Oyuncu('oyuncak', '#4fb8ff'); RAK = Oyuncu('oyuncak_guclu', '#e8483a')
if os.environ.get('DOKUM'):   # rakibin ayak tablosu (klip × 21 faz; topuk ve parmak ucu, kökün yerelinde: x sağ, y ön, z yukarı) → TekrarOlc top/ayakkabı ölçümü
    RAK.kemik('hand_r'); ad_ = [b.name for b in RAK.arm.pose.bones]; print('ayak kemikleri', [n for n in ad_ if any(q in n for q in ('foot', 'ball', 'toe', 'calf'))]); L_ = []
    ayk = [o for o in RAK.arm.children_recursive if o.type == 'MESH' and o.name.startswith('ayk_klasik')]; print('ayakkabı ağları', [(o.name, tuple(round(v, 2) for v in o.dimensions)) for o in ayk])
    for c in RAK.clips:
        for i in range(21):
            RAK.koy((0, 0, 0), c, i / 20 * .999, 0, 0, 0); bpy.context.view_layer.update(); o_ = []
            for y in ('l', 'r'):
                b = RAK.arm.pose.bones['foot_' + y]; W_ = RAK.arm.matrix_world; h = W_ @ b.head; t = RAK.arm.pose.bones.get('ball_' + y); u = W_ @ (t.tail if t else b.tail); o_ += [h.x, h.y, h.z, u.x, u.y, u.z]
            L_.append(c + ' ' + str(i) + ' ' + ' '.join('%.3f' % v for v in o_))
    open(os.environ['DOKUM'], 'w').write('\n'.join(L_)); sys.exit(0)
# ---- top (ShuttleView: BWF ölçüsü × 3,2) ----
GB = 3.2; TL, RT, RB, RC = .066 * GB, .032 * GB, .012 * GB, .0135 * GB; V, F, I = [], [], []
for i in range(16):
    a0 = 2 * math.pi * i / 16; P = lambda al, r, z: Vector((math.cos(a0 + al) * r, math.sin(a0 + al) * r, -z)); o = len(V)
    V += [P(-.16, RB, .012), P(.16, RB, .012), P(.25, RT, TL * .9), P(.12, RT * 1.02, TL * 1.02), P(-.12, RT * 1.02, TL * 1.02), P(-.25, RT, TL * .9)]; F.append(tuple(range(o, o + 6))); I.append(0)
for j in range(7):
    for i in range(20):
        P = lambda j, i: Vector((math.cos(2 * math.pi * i / 20) * RC, math.sin(2 * math.pi * i / 20) * RC, -RC * .8)) if j == 7 else Vector((math.cos(2 * math.pi * i / 20) * math.cos(math.pi / 2 * (1 - j / 6)) * RC, math.sin(2 * math.pi * i / 20) * math.cos(math.pi / 2 * (1 - j / 6)) * RC, math.sin(math.pi / 2 * (1 - j / 6)) * RC)) if j <= 6 else 0
        o = len(V); V += [P(j, i), P(j, i + 1), P(j + 1, i + 1), P(j + 1, i)]; F.append((o, o + 1, o + 2, o + 3)); I.append(1)
top = ekle('top', V, F, [mat('tuy', hx('#fafaf6'), .6, .12), mat('mantar', hx('#f1dcb4'), .6)]); top.data.polygons.foreach_set('material_index', I); top.rotation_mode = 'QUATERNION'
# ---- ışık: GameRoot güneşi + kort boyunca üç spot + ortam ----
g = bpy.data.objects.new('g', bpy.data.lights.new('g', 'SUN')); g.data.energy = 1.7; g.data.angle = math.radians(5); g.rotation_euler = (math.radians(32), math.radians(-14), math.radians(-20)); sc.collection.objects.link(g)
for y in (NET * .45, NET, NET * 1.55):
    l = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SPOT')); l.data.energy = 1500; l.data.spot_size = math.radians(62); l.data.spot_blend = .8; l.data.shadow_soft_size = .4; l.data.color = (1, .965, .88); l.location = B(MID, y, 9); sc.collection.objects.link(l)
if SAHA == 'neon':
    for x, c in ((-1, (1, .35, .85)), (CW + 1, (.3, .9, 1))): l = bpy.data.objects.new('n', bpy.data.lights.new('n', 'POINT')); l.data.energy = 90; l.data.color = c; l.location = B(x, NET, 1.3); sc.collection.objects.link(l)
sc.world = bpy.data.worlds.new('w'); sc.world.use_nodes = True; sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.16, .22, .26, 1); sc.world.node_tree.nodes['Background'].inputs[1].default_value = 1.1
nt = sc.world.node_tree; lp = nt.nodes.new('ShaderNodeLightPath'); mx = nt.nodes.new('ShaderNodeMixShader'); b2 = nt.nodes.new('ShaderNodeBackground'); b2.inputs[0].default_value = hx(UST); nt.links.new(lp.outputs['Is Camera Ray'], mx.inputs[0]); nt.links.new(nt.nodes['Background'].outputs[0], mx.inputs[1]); nt.links.new(b2.outputs[0], mx.inputs[2]); nt.links.new(mx.outputs[0], [n for n in nt.nodes if n.type == 'OUTPUT_WORLD'][0].inputs[0])
cam = bpy.data.objects.new('k', bpy.data.cameras.new('k')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = 'VERTICAL'; cam.rotation_mode = 'QUATERNION'; cam.data.clip_start = .1
r = sc.render; r.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = SPP; sc.cycles.use_denoising = True; sc.cycles.max_bounces = 3; r.resolution_x, r.resolution_y = RX, RY; r.use_persistent_data = True; sc.view_settings.view_transform = 'Standard'
r.threads_mode = 'FIXED'; r.threads = int(os.environ.get('CEK', 4))
if SEC == 'hepsi': S = range(len(KR))
elif '/' in SEC: i, n = map(int, SEC.split('/')); S = range(i, len(KR), n)
else: S = [int(x) for x in SEC.split(',')]
def kaydir(k): cam.data.shift_y = -k / 2   # eksen dışı kayma (NDC, + yukarı) → Blender mercek kayması
def ana_kamera(): return Vector((0, -13.7, 9.6)), Vector((0, -.6, .2)), .56   # Kadraj'ın "Yayın" açısına yakın oyun kamerası (yalnız önizleme)
def sevin(s, t, yaw):   # PlayerView.SevincPoz "zafer"in sadesi: iki kol yukarı, raket dik, karşılıklı yumruk
    a = lambda u: (lambda u: u * u * (3 - 2 * u))(max(0, min(1, u))); R = Matrix.Rotation(yaw, 3, 'Z'); fw, ri, up = R @ Vector((0, 1, 0)), R @ Vector((1, 0, 0)), Vector((0, 0, 1)); s.kemik('hand_r'); g = a((t - .3) / .25); pm = math.sin(max(0, t - .7) * math.pi * 2)
    for y, sg in (('r', 1), ('l', -1)):
        S, E, H = 'upperarm_' + y, 'lowerarm_' + y, 'hand_' + y; A, B_, C = s.yer(S), s.yer(E), s.yer(H); L_ = (B_ - A).length + (C - B_).length; yk = .93 - .16 * max(0, -pm * sg) if t > .7 else .93; hd = C.lerp(A + up * L_ * yk + ri * sg * L_ * .32 + fw * L_ * .06, g)
        la, lb = (B_ - A).length, (C - B_).length; d = hd - A; Lm = min(d.length, (la + lb) * .995); d.normalize(); x = (la * la - lb * lb + Lm * Lm) / (2 * Lm); h = math.sqrt(max(0, la * la - x * x)); kt = ri * sg - fw * .3; k = (kt - d * kt.dot(d)).normalized()
        s.dondur(S, (B_ - A).rotation_difference(d * x + k * h)); s.dondur(E, (s.yer(H) - s.yer(E)).rotation_difference(A + d * Lm - s.yer(E)))
    v = s.kafaYer() - s.yer('hand_r'); s.dondur('hand_r', Quaternion().slerp(v.rotation_difference(up + ri * .12), g))
if 'on' in D:
    on = D['on']; W_ = BEN if on > 0 else RAK; Y_ = RAK if on > 0 else BEN; a0 = D['yer']; yakin = [o for o in sc.objects if o.type == 'MESH' and o.name.split('.')[0] in ('pano', 'bant', 'basamak', 'seyirci', 'duvar', 'kat', 'serit', 'arm', 'flama', 'neon') and min((o.matrix_world @ Vector(c)).y for c in o.bound_box) < -7.6]
    top.location = U((1.4 if on > 0 else -1.2, .04, 3.9 * on)); top.rotation_quaternion = Vector((.8, .4, -.3)).to_track_quat('Z', 'Y')
    for i in S:
        q = KR[i]; t = q['t']; hb = D['bak'][1 if q['c'] == 2 else 0]; taban = 0 if on > 0 else math.pi; ad_ = math.atan2(-(hb[0] - a0[0]), hb[2] - a0[2]) - taban; ad_ = (ad_ + math.pi) % (2 * math.pi) - math.pi
        if ESKI: ad_ = -(1 if a0[0] >= 0 else -1) * math.radians(70)
        yaw = taban + ad_ * .85 * (lambda u: u * u * (3 - 2 * u))(max(0, min(1, t / .45))); hop = max(0, math.sin(max(0, min(1, (t - .3) / .42)) * math.pi)) * .28
        W_.koy((a0[0], hop, a0[2]), 'idle', .25 + t * .5, yaw, 0, 0); bpy.context.view_layer.update(); sevin(W_, t, yaw)
        Y_.koy((.9, 0, 4.2 * on), 'yorgun', t * .4, math.pi - taban, 0, 0)
        if ESKI:   # bugünkü ZaferCekim: 70° yan, 8° yukarı, 40° görüş, bant .12–.40
            u = max(0, min(1, t / .9)); e = u * u * (3 - 2 * u); tvz = math.tan(math.radians(20)); nt_, nb_ = 1 - 2 * .12, 1 - 2 * .40; d = max(3.5, min(9.5, 1.95 / (tvz * (nt_ - nb_) * .85))); zy = 1 if a0[0] >= 0 else -1; el = math.radians(8); m = Vector((a0[0], a0[2], .975))
            zp = m + Vector((zy * math.sin(math.radians(70)) * math.cos(el), math.cos(math.radians(70)) * math.cos(el), math.sin(el))) * d; zb = m - Vector((0, 0, 1)) * ((nt_ + nb_) / 2 * d * tvz); p0, b0, t0_ = ana_kamera(); p, b, tv, k = p0.lerp(zp, e), b0.lerp(zb, e), t0_ + (tvz - t0_) * e, 0
        elif q['c'] == 0: p, b, tv = ana_kamera(); k = 0
        else: p, b, tv, k = U(q['p']), U(q['b']), q['tv'], q['k']
        for o in yakin: o.hide_render = q['c'] == 0   # yakın uçtaki tribün yalnız tekrar ve maç sonu çekimlerinde açık (oyunda da öyle)
        cam.location = p; cam.rotation_quaternion = (b - p).to_track_quat('-Z', 'Y'); cam.data.angle_y = 2 * math.atan(tv); kaydir(k); bpy.context.view_layer.update()
        r.filepath = os.path.join(OUT, 'k%04d.png' % i); bpy.ops.render.render(write_still=True); print('kare', i, flush=True)
    sys.exit(0)
yolu = [U(q['top']) for q in KR]
# temas: vuruş karesinde raket kafasından topa kayma (bir kez ölçülür); ağırlık PlayerView gibi son .15 sn'de girer, .1 sn'de çıkar
q0 = min((q for q in KR if q['t'] >= -.004), key=lambda q: q['t']); BEN.koy(q0['me'], q0['mc'], q0['mp'], 0., q0['mt'], q0['md']); bpy.context.view_layer.update(); BEN.ustKol(q0['mc'], q0['mp'], -math.radians(q0['md'])); KAY = U(q0['top']) - BEN.kafaYer(); print('temas kayması', round(KAY.length, 2))
yum = lambda u: (lambda u: u * u * (3 - 2 * u))(max(0, min(1, u)))
for i in S:
    q = KR[i]; BEN.koy(q['me'], q['mc'], q['mp'], 0., q['mt'], q['md']); bpy.context.view_layer.update(); BEN.ustKol(q['mc'], q['mp'], -math.radians(q['md'])); BEN.uzan(KAY, yum(1 + q['t'] / .15) if q['t'] < 0 else 1 - yum(q['t'] / .12)); RAK.koy(q['op'], q['oc'], q['opf'], math.pi, -q['ot'], q['od'])
    v = U(q['v']); top.location = yolu[i]; top.rotation_quaternion = (v if v.length > .5 else Vector((.3, 0, -1))).to_track_quat('Z', 'Y')
    if ESKI:   # bugünkü oyun kamerası (GameRootTekrar.TekrarKamera, 20 Ara)
        m = q['me']; o = Vector((m[0], m[2], .95 + max(0, m[1]) * .5)); yon = -1 if m[0] >= 0 else 1; p = o + Vector((yon * math.sin(math.radians(80)), math.cos(math.radians(80)), math.tan(math.radians(18)))) * 6.8; p.y = min(p.y, -.7); b = o; tv = math.tan(math.radians(22))
    else: p, b, tv = U(q['p']), U(q['b']), q['tv']
    cam.location = p; cam.rotation_quaternion = (b - p).to_track_quat('-Z', 'Y'); cam.data.angle_y = 2 * math.atan(tv); bpy.context.view_layer.update()
    r.filepath = os.path.join(OUT, 'k%04d.png' % i); bpy.ops.render.render(write_still=True); print('kare', i, flush=True)
