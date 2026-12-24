# Maskot atlası (1024²): kürk telleri, yüz, desen, şort, biye. Alttaki eski renk hücreleri (<ad>_govde.png) olduğu gibi kalır (ayakkabılar okur).
import os, numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as gf, map_coordinates as mc
import kur
from kur import YER, sm, nr, BAS_C
hx = lambda h: np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
def kar(a, b, t): return a + (b - a) * np.asarray(t)[..., None]
R = np.random.default_rng(7)
def gur(h, w, s, tohum=0): n = gf(np.random.default_rng(tohum).normal(size=(h, w)), s, mode='wrap'); return n / n.std()
def lic(h, w, dx, dy, L=16, tohum=1, ince=.7):   # yön alanı boyunca bulanık gürültü: tel tel kürk (≈ −2..2)
    n = gur(h, w, ince, tohum); y, x = np.mgrid[0:h, 0:w].astype(float); s = np.zeros((h, w)); g = np.hypot(dx, dy) + 1e-9; dx, dy = dx / g, dy / g; X, Y = x.copy(), y.copy()
    for i in range(L):
        s += mc(n, [Y, X], order=1, mode='wrap') * (1 - i / L); u = mc(dx, [Y, X], order=1, mode='nearest'); v = mc(dy, [Y, X], order=1, mode='nearest'); X += u; Y += v
    s -= s.mean(); return s / s.std()
def izg(ad): x0, y0, x1, y1 = YER[ad]; w, h = x1 - x0, y1 - y0; u, v = np.meshgrid((np.arange(w) + .5 - 3) / (w - 6), (np.arange(h) + .5 - 3) / (h - 6)); return u, v, h, w
def kurkle(C, S, g=.10, uc=.05): return np.clip(C * (1 + g * np.tanh(S * .8))[..., None] + uc * np.clip(S - .9, 0, 2)[..., None] * .5, 0, 1)
P = dict(
    kedi=dict(ana='#f29a3c', koyu='#cf6a22', acik='#fff2de', cizgi='#a94e18', iris=('#b9e04a', '#4f9a2c'), burun='#ec7f93', ic='#f7a9b4', pati='#fff4e4', sort='#23305e', biye='#f2f5fb', biye2='#ff9d3a'),
    tavsan=dict(ana='#efe7e3', koyu='#c9b9b4', acik='#fffaf5', cizgi='#d8cbc6', iris=('#c98a5a', '#6a3a26'), burun='#ee8fa4', ic='#f6b3c0', pati='#fffdf9', sort='#4a3a78', biye='#fbf7ff', biye2='#f59ab5'),
    panda=dict(ana='#faf6ee', koyu='#d9d0c2', acik='#fffdf8', cizgi='#26252e', iris=('#8a5a34', '#3a2416'), burun='#25232b', ic='#4a4654', pati='#2e2c36', sort='#1f4d3f', biye='#f4f7ef', biye2='#8bd06a'),
    robot=dict(ana='#e3eaf2', koyu='#aebdcd', acik='#f7fafd', cizgi='#5d7086', iris=('#7df0ff', '#1fb6e0'), burun='#ff8a3c', ic='#14202e', pati='#26384c', sort='#1d2b3f', biye='#e8f1fa', biye2='#ff8a3c'))
def cizgi(p, Q, r):   # noktalardan geçen kırık çizgiye uzaklık (x, z), kenarı yumuşak
    d = np.full(p.shape[:-1], 9.)
    for a, b in zip(Q, Q[1:]): a, b = np.array(a), np.array(b); t = np.clip(((p - a) @ (b - a)) / ((b - a) @ (b - a)), 0, 1); d = np.minimum(d, np.linalg.norm(p - a - t[..., None] * (b - a), axis=-1))
    return sm(r * 1.35, r * .65, d)
def bas(ad, c):
    u, v, h, w = izg('bas'); az, el = kur.bas_uv(np.clip(u, 0, 1), np.clip(v, 0, 1)); p = kur.bas_nokta(ad, az, el); x, y, z = p[..., 0], p[..., 1], p[..., 2]; ax = abs(x); on = sm(-.02, .06, y); C = np.tile(hx(c['ana']), (h, w, 1))
    # tüy yönü: burundan dışa ve arkaya
    q = np.stack([x, z - .872], -1); g = lambda a: (np.gradient(x, axis=a), np.gradient(z, axis=a)); (xv, zv), (xu, zu) = g(0), g(1); dx, dy = q[..., 0] * xu + q[..., 1] * zu, q[..., 0] * xv + q[..., 1] * zv; bk = sm(.05, -.05, y); dx, dy = dx * (1 - bk), dy * (1 - bk) + bk * .02 * abs(zv).mean()
    S = lic(h, w, dx, dy, 15, 3); j = S * .0035; X, Z = ax + j * .6, z + j
    if ad == 'robot':
        C = kar(C, hx(c['koyu']), .55 * sm(.86, .74, z)); yv, yr = np.hypot(x, y - .015) + 9 * (z > .82), .068; C = kar(C, hx(c['acik']), .7 * sm(.97, 1.06, z)); L = np.zeros((h, w))
        for a in (abs(z - .800) * (y < .11) + 9 * (y >= .11), abs(ax - .118) + 9 * (z < .985), abs(z - 1.012) + 9 * (ax < .118), abs(y + .020) + 9 * ((z > .985) | (z < .80))): L = np.maximum(L, sm(.0032, .0012, a))
        C = kar(C, hx(c['cizgi']), L * .85); V = sm(.0070, .0055, np.hypot(ax - .105, z - .806)) * (y > 0); C = kar(C, hx(c['koyu']) * .6, V); C *= (1 + .02 * gur(h, w, 6, 4))[..., None]
        for zz in (.955, .935, .915, .895): C = kar(C, hx('#26384c'), sm(.0052, .0036, abs(z - zz)) * (y < -.05) * sm(.062, .058, ax))   # ense ızgarası
        C = kar(C, hx(c['burun']), sm(.0085, .0065, abs(z - .845)) * (y < -.02) * (z < .87))
        M = (y > .08) & (z < .842); m = cizgi(np.stack([x, z], -1), [(-.040, .797), (.040, .797)], .0135) * M; C = kar(C, hx('#16222f'), m)
        for i in range(-3, 4): C = kar(C, hx('#7df0ff'), sm(.0040, .0026, np.maximum(abs(x - i * .0115), abs(z - .797) * .55)) * M)
        C = kar(C, hx(c['koyu']) * .8, sm(yr + .009, yr + .006, yv)); C = kar(C, hx('#141d28'), sm(yr + .002, yr - .002, yv))   # boyun yuvası: baş geriye yatınca koyu boyun beyaz başta uç gibi durmaz, yuvasında kalır
        return np.clip(C, 0, 1)
    C = kar(C, hx(c['koyu']), .55 * sm(.93, 1.07, z + .02 * gur(h, w, 14, 5)) * (ad != 'panda')); C = kar(C, hx(c['koyu']), .30 * sm(.80, .73, z))
    if ad == 'tavsan': C = kar(C, hx('#b59a8c'), .92 * np.maximum(sm(.030, .018, y + j * 1.6 + .25 * (.895 - z)), sm(1.002, 1.010, Z + j - .10 * (ax - .09)) * sm(.026, .032, X + j * .8 + .25 * (1.05 - z) * 0)))
    if ad == 'kedi':
        ag = np.maximum(sm(1.12, .88, np.hypot((X - .028) / .062, (Z - .845) / .050)), sm(1.1, .9, np.hypot(X / .085, (Z - .800) / .045))) * on; C = kar(C, hx(c['acik']), ag); C = kar(C, hx(c['acik']), .75 * sm(1.2, .8, np.hypot((X - .076) / .040, (Z - .985) / .010)) * on)   # ağız çevresi + kaş üstü
        k = np.zeros((h, w)); pk = np.stack([X, Z], -1)
        for Q, r in ((((0, .985), (0, 1.060)), .0085), (((.030, .992), (.034, 1.055)), .0070), (((.060, 1.002), (.070, 1.045)), .0055)): k = np.maximum(k, cizgi(pk, Q, r) * on)
        yz = np.stack([y + j, Z], -1)
        for Q, r in ((((.105, .868), (.030, .880)), .0065), (((.095, .838), (.030, .840)), .0060), (((.080, .905), (.030, .925)), .0050)): k = np.maximum(k, cizgi(yz, Q, r) * (ax > .10))
        for zz in (1.035, .985, .935): k = np.maximum(k, sm(.010, .005, abs(Z - zz - .02 * np.cos(x * 30))) * sm(.02, -.03, y) * sm(.150, .110, ax))
        C = kar(C, hx(c['cizgi']), k * .88)
    elif ad == 'tavsan':
        C = kar(C, hx(c['acik']), sm(1.15, .85, np.hypot((X - .022) / .056, (Z - .842) / .046)) * on); C = kar(C, hx(c['acik']), .8 * sm(.030, .008, X) * sm(.89, .93, z) * sm(1.06, 1.0, z) * on); C = kar(C, hx('#f79fb4'), .62 * np.exp(-(((ax - .118) / .024) ** 2 + ((z - .862) / .016) ** 2)) * on)
    else:
        a, b = X - .080, Z - .922; t = np.radians(28); m = np.hypot((a * np.cos(t) - b * np.sin(t)) / .041, (a * np.sin(t) + b * np.cos(t)) / .054); C = kar(C, hx(c['cizgi']), sm(1.06, .94, m) * on)
    C = kurkle(C, S, dict(kedi=.085, tavsan=.05, panda=.05)[ad])
    if ad == 'panda': C = kar(C, C * np.array([.93, .90, .86]), sm(-.2, 1.4, S) * .5)
    # ağız: burundan inen çizgi ve iki kıvrım; bıyık noktaları
    zb = {'kedi': .868, 'tavsan': .864, 'panda': .862}[ad]; ps = np.stack([ax, z], -1); yy = zb - .024; m = cizgi(ps, [(0, zb), (0, yy)], .0022); T = np.linspace(0, np.pi, 9); g_ = .021 if ad != 'panda' else .024; m = np.maximum(m, cizgi(ps, [(g_ - g_ * np.cos(a), yy - .0135 * np.sin(a)) for a in T * .82], .0024)) * on; C = kar(C, hx('#3b2228'), m * .92)
    if ad != 'panda':
        for a, b in ((.040, .856), (.052, .848), (.046, .838)): C = kar(C, hx('#8a5a44'), .55 * sm(.0030, .0018, np.hypot(ax - a, z - b)) * on)
    C *= (1 - .30 * sm(.775, .725, z))[..., None]; return np.clip(C, 0, 1)
def uzuv(ad, c, yer):
    u, v, h, w = izg(yer); S = lic(h, w, 0 * u, np.ones_like(u), 18, 11); j = S * .018; V = v + j; koyu = ad == 'panda'; C = np.tile(hx(c['cizgi'] if koyu else c['ana']), (h, w, 1))
    if ad == 'robot':
        C = np.tile(hx(c['pati']), (h, w, 1)); C *= (1 - .30 * (np.sin(v * 2 * np.pi * 26) > .55))[..., None]; return np.clip(C * (1 - .3 * sm(.30, .0, v))[..., None], 0, 1)
    if ad == 'kedi':
        for q in ((.40, .55, .70) if yer == 'kol' else (.38, .52, .66)): C = kar(C, hx(c['cizgi']), .85 * sm(.030, .014, abs(V - q - .02 * np.cos(u * 6.28 * 2))) * sm(.10, .20, abs(u - .5) + .12 * np.sin(q * 40)))
        C = kar(C, hx(c['pati']), sm(.835, .865, V))
    if ad == 'tavsan': C = kar(C, hx(c['pati']), sm(.76, .92, V)); C = kar(C, hx(c['koyu']), .15 * sm(.6, .2, V))
    if koyu: C = kar(C, hx('#45424f'), .5 * sm(-.3, 1.8, S))
    return np.clip(kurkle(C, S, .055 if ad == 'tavsan' else .10) * (1 - .42 * sm(.34, .10, v))[..., None], 0, 1)
def el(ad, c):
    u, v, h, w = izg('el'); S = lic(h, w, 0 * u, np.ones_like(u), 9, 13); C = np.tile(hx(c['pati']), (h, w, 1)); a = np.where(v > .5, (v - .54) / .44, 1 - v / .48)
    if ad == 'robot': C = kar(C, hx('#3d566f'), sm(.05, .0, abs((a * 4.2) % 1 - .5) - .40) * .0 + .8 * (((a * 3.0) % 1) < .74) * (v > .5)); C = kar(C, hx(c['burun']), sm(.86, .90, a) * (v > .5)); return np.clip(C * (.94 + .06 * np.cos(u * 12.57))[..., None], 0, 1)
    if ad == 'panda': C = kar(C, hx('#4a4754'), .5 * sm(-.3, 1.8, S))
    else: C = kar(C, hx(c['koyu'] if ad == 'tavsan' else '#e8c9a4'), .50 * sm(.30, .0, a) * (v > .5))
    return np.clip(kurkle(C, S, .06), 0, 1)
def kuyruk(ad, c):
    u, v, h, w = izg('kuyruk'); S = lic(h, w, 0 * u, np.ones_like(u), 14, 17); V = v + S * .014
    if ad == 'kedi':
        C = np.tile(hx(c['ana']), (h, w, 1))
        for q in (.22, .38, .54, .70): C = kar(C, hx(c['cizgi']), .88 * sm(.040, .022, abs(V - q)))
        C = kar(C, hx(c['acik']), sm(.82, .86, V))
    else: C = np.tile(hx(c['acik']), (h, w, 1)); C = kar(C, hx(c['koyu']), .55 * sm(.55, 1., v) + .15 * sm(0, 1.5, S))
    if ad == 'robot': C = np.tile(hx('#26384c'), (h, w, 1)) * (1 - .25 * (np.sin(v * 180) > .3))[..., None]
    return np.clip(kurkle(C, S, .09 if ad != 'robot' else 0), 0, 1)
def kulak(ad, c):   # u: 0 iç yüzün ortası (öne bakan), .5 arka; v: 0 uç, 1 kök
    u, v, h, w = izg('kulak'); S = lic(h, w, 0 * u, -np.ones_like(u), 16, 19); d = np.minimum(u, 1 - u) + S * .006; C = np.tile(hx(c['ana']), (h, w, 1))
    if ad == 'robot': return vizor(u, v, h, w)
    if ad == 'panda': C = np.tile(hx(c['cizgi']), (h, w, 1)); p = np.pi * v; m = np.exp(-((v - .52) / .26) ** 2); C = kar(C, hx('#5a5566'), .8 * sm(.17, .08, d) * m); return np.clip(kurkle(C, S, .10), 0, 1)
    C = kar(C, hx(c['koyu'] if ad == 'kedi' else '#b59a8c'), .55 * sm(.30, .02, v) if ad == 'kedi' else .85 * sm(.17, .22, d) + 0 * v); ic = sm(.185, .150, d) * sm(.10, .22, v) if ad == 'kedi' else sm(.175, .145, d) * sm(.05, .12, v); g = kar(np.tile(hx(c['ic']), (h, w, 1)), hx('#d96f86'), .55 * sm(.10, .0, d) * sm(.2, .7, v)); C = C * (1 - ic[..., None]) + g * ic[..., None]
    C = kar(C, hx(c['acik']), sm(.10, .0, abs(d - .170) * 3 + .9 * (1 - sm(.55, 1.0, v + .1 * S * .3))) * .8); return np.clip(kurkle(C, S, .07), 0, 1)
def vizor(u, v, h, w):   # robotun ekran yüzü: koyu cam, ışıklı gözler, ince tarama
    C = kar(np.tile(hx('#0f1b2b'), (h, w, 1)), hx('#23405c'), sm(1., 0., v) * .6); kn = np.minimum(np.minimum(u, 1 - u) * 2.0, np.minimum(v, 1 - v)); C = kar(C, hx('#4a6580'), sm(.055, .03, kn)); C *= (1 - .10 * (np.sin(v * h * 1.05) > .2))[..., None]
    for s in (-1, 1):
        x, y = (u - .5 - s * .20) / .092, (v - .50) / .245; q = (abs(x) ** 3.2 + abs(y) ** 3.2) ** (1 / 3.2); C = kar(C, hx('#1f9fc9'), .75 * sm(1.55, 1.0, q)); C = kar(C, hx('#7df0ff'), sm(1.03, .95, q)); C = kar(C, hx('#eaffff'), sm(1., .7, np.hypot((x + .28) / .34, (y + .42) / .28)))
        C = kar(C, hx('#ff8fa5'), .55 * sm(1., .6, np.hypot((u - .5 - s * .335) / .045, (v - .72) / .05)))
    C = np.clip(C + .10 * sm(.05, .0, abs(u * .6 + v * .5 - .36))[..., None] + .05 * sm(.018, .0, abs(u * .6 + v * .5 - .45))[..., None], 0, 1); return C
def sort(ad, c):
    u, v, h, w = izg('sort'); C = np.tile(hx(c['sort']), (h, w, 1)); C *= (1 + .035 * np.sin(np.arange(w) * 1.6)[None] * np.sin(np.arange(h) * 1.6)[:, None] + .05 * gur(h, w, 9, 23))[..., None]; pc = u < .5; q = (u * 2) % 1
    d = np.minimum(abs(q - .25), 1); C = np.where((pc & (d < .055))[..., None], hx(c['biye2']), C); C = np.where((pc & (abs(d - .078) < .010))[..., None], hx(c['biye']), C)
    dk = pc & (abs(v - .60) < .006) & ((u * 90) % 1 < .6); C = np.where(dk[..., None], hx(c['biye']) * .8, C); C *= (1 - .38 * sm(.36, .05, v) * pc - .30 * sm(.45, 1., v) * ~pc)[..., None]; return np.clip(C, 0, 1)
def goz(ad, c):
    u, v, h, w = izg('goz'); x, y = (u - .5) * 2, (v - .5) * 2; q = np.hypot(x, y); a, b = map(hx, c['iris']); C = kar(np.tile(a, (h, w, 1)), b, sm(.75, -.55, y)); S = np.sin(np.arctan2(y, x) * 34) * .5 + .5; C *= (1 - .10 * S * sm(.3, .8, q))[..., None]
    pk = np.hypot(x / (.50 if ad == 'kedi' else .60), (y + .02) / (.72 if ad == 'kedi' else .66)); C = kar(C, hx('#17121a'), sm(1.04, .92, pk)); C = kar(C, a * 1.15, .5 * sm(.32, .0, np.hypot(x / 1.4, y - .74)) ); C = kar(C, hx('#17121a'), sm(.80, .90, q)); C = kar(C, hx('#17121a'), .6 * sm(-.35, -.95, y))
    C = kar(C, np.ones(3), sm(1.08, .90, np.hypot((x + .26) / .23, (y + .36) / .22))); C = kar(C, np.ones(3), .9 * sm(1.1, .8, np.hypot((x - .30) / .10, (y - .30) / .10))); return np.clip(C, 0, 1)
def burun(ad, c):
    u, v, h, w = izg('burun'); x, y = (u - .5) * 2, (v - .5) * 2; C = np.tile(hx(c['burun']), (h, w, 1)); C *= (1.08 - .30 * sm(-.2, 1., y))[..., None]
    if ad != 'robot': C = kar(C, C * .45, sm(1.1, .8, np.hypot((abs(x) - .42) / .16, (y - .38) / .20))); C = kar(C, np.ones(3), .55 * sm(1.1, .5, np.hypot((x + .15) / .42, (y + .52) / .16)))
    return np.clip(C, 0, 1)
GOLGE = .42
def atlas(ad):
    c = P[ad]; es = Image.open(kur.KAR + ad + '_govde.png').convert('RGB'); es = es if es.size[0] == 1024 else es.resize((1024, 1024), Image.NEAREST); I = np.array(es).astype(float) / 255.; I[:640] = hx(c['ana'])
    def koy(yer, C): x0, y0, x1, y1 = YER[yer]; I[y0:y1, x0:x1] = C
    koy('bas', bas(ad, c)); koy('kol', uzuv(ad, c, 'kol')); koy('bacak', uzuv(ad, c, 'bacak')); koy('el', el(ad, c)); koy('kuyruk', kuyruk(ad, c)); koy('kulak', kulak(ad, c)); koy('sort', sort(ad, c)); koy('goz', goz(ad, c)); koy('burun', burun(ad, c))
    for y_, (a, b) in (('serit', (c['biye'], c['sort'])), ('serit2', (c['biye2'], c['biye']))): u, v, h, w = izg(y_); koy(y_, np.clip(np.where((abs(v - .5) < .10)[..., None], hx(b), np.tile(hx(a), (h, w, 1))) * (1 - .10 * (np.sin(u * 200) > 0))[..., None], 0, 1))
    u, v, h, w = izg('tel'); S = lic(h, w, 0 * u, np.ones_like(u), 14, 29); C = kar(np.tile(hx(c['ana']), (h, w, 1)), hx(c['acik']), sm(.12, .34, v + .02 * S) * (v < .48)); C = kurkle(C, S, .10) if ad != 'robot' else np.tile(hx('#26384c'), (h, w, 1)) * (1 - .3 * (np.sin(v * 150) > .2))[..., None]; C = C * np.where(v > .49, .84 * (1 - GOLGE * sm(.61, .745, v)), 1.)[..., None]; koy('tel', np.clip(C, 0, 1))   # boyun: üst ucu çenenin gölgesinde, baş geriye yatınca parlak bir uç gibi durmaz
    u, v, h, w = izg('ek'); C = np.tile(hx(c['ana']), (h, w, 1)) if ad == 'robot' else np.tile(hx(c['koyu']), (h, w, 1)); C = kar(C, hx(c['koyu']), sm(.5, 1., v)); C = np.where((abs(v - .30) < .035)[..., None], hx(c['burun']), C); C = np.where(((abs(v - .68) < .010) | ((abs(u * 3 % 1 - .5) < .02) & (v > .38)))[..., None], hx(c['cizgi']), C); koy('ek', np.clip(C, 0, 1))
    return Image.fromarray((np.clip(I, 0, 1) * 255).round().astype(np.uint8))
