# Forma desenleri: her desen bağlanma pozundaki yerden (x sağ, y ön, z yukarı; metre) hesaplanır, dokuya sonra düşer. Çizgi bu yüzden
# yan dikişte, omuzda ve kırışıkta kopmaz. Çıktı kanalları: R kar (beyaz ya da lacivert), G vurgu, B ton (.8 = forma renginin kendisi).
import numpy as np
PI = np.pi
def yum(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
class Alan:
    """Forma koordinatları. g gövde, on ön, ar arka, kol, agiz; aci 0 göğüs ortası … π sırt ortası; yay işaretli çevre yolu (m);
    t omuz dikişinden kola (0–1), phi kolun üstü 0, önü +90°, ka = |phi|."""
    def __init__(s, yer, bol, dolu, B):
        from scipy.ndimage import gaussian_filter as gf
        H, W = bol.shape; s.bol, s.B, s.W, s.H = bol, B, W, H; x, y, z = [yer[..., i].astype(np.float32) for i in range(3)]; sg = W / 1024 * 3
        for b in (0, 1):   # kumaş kırışığı açıyı titretmesin
            m = (bol == b).astype(np.float32); k = gf(y * m, sg) / np.maximum(gf(m, sg), 1e-4); y = np.where(bol == b, k, y)
        s.yh = yer[..., 1].astype(np.float32); s.x, s.y, s.z = x, y, z; s.ax = np.abs(x); s.sg = np.where(x < 0, -1, 1); s.on, s.ar = bol == 0, bol == 1; s.g = s.on | s.ar; s.kol = (bol == 2) | (bol == 3); s.agiz = (bol == 4) | (bol == 5); s.biye = bol == 6
        s.aci = np.arctan2(s.ax, (y - .008) * 1.22); s.yay = s.sg * s.aci * .125
        v = (np.arange(H)[:, None] + .5) / H * np.ones((1, W)); u = (np.arange(W)[None] + .5) / W * np.ones((H, 1)); s.u, s.v = u, v
        s.t = np.clip((v - .018) / .1, 0, 1); f = np.where(u < .5, -4 + (u - .012) / .46 * 360, 176 - (u - .512) / .46 * 360); s.phi = (f + 180) % 360 - 180; s.ka = np.abs(s.phi)
        s.yol = np.abs(u - np.where(u < .5, .25, .75)) / 1.05   # panel ortasından çevre yolu (yerlesim.govde_u)
        k = s.g & dolu & (s.ax > .06) & (z > .55); i = np.clip((s.ax[k] / .005).astype(int), 0, 50); t = np.full(51, -1.); np.maximum.at(t, i, z[k]); j = np.nonzero(t > 0)[0]
        s.sirt = np.polyval(np.polyfit((j + .5) * .005, t[j], 4), np.clip(s.ax, .0625, (j[-1] + .5) * .005)) - z   # omuz sırtından aşağı uzaklık
        s.R = np.zeros((H, W), np.float32); s.G = s.R.copy(); s.T = np.full((H, W), .8, np.float32)
    def kar(s, m, k=1.0, ton=.86): s.R[m] = k; s.G[m] = 0; s.T[m] = ton
    def vur(s, m, ton=.86): s.G[m] = 1; s.R[m] = 0; s.T[m] = ton
    def ton(s, m, k): s.R[m] = 0; s.G[m] = 0; s.T[m] = (k[m] if isinstance(k, np.ndarray) else k)
    def carp(s, m, k): s.T = np.where(m, s.T * k, s.T)
    # ortak zemin: göğüs hafif açık, etek ve koltuk altı hafif koyu
    def zemin(s, alt=.74, ust=.86):
        s.T = np.where(s.g, alt + (ust - alt) * yum(.38, .62, s.z), s.T); s.T = np.where(s.kol, ust - .05 * s.t, s.T)
    def arma(s):
        """göğüste küçük tüy arması: varsayılan formanın baskısından (oyuncak_baski.png), aynı yerde."""
        from PIL import Image; import os
        b = np.asarray(Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../unity/BirdieSmash/Assets/Resources/karakter/oyuncak_baski.png')).getchannel('A').resize((s.W, s.H), Image.BICUBIC))[::-1]
        v = s.v - .06; m = s.on & (s.u < .22) & (v > .5); iy = np.clip((v * s.H).astype(int), 0, s.H - 1); s.kar(m & (np.take_along_axis(b, iy, 0) > 127), ton=.88)
    def bitir(s, dikis=True):
        """dikişler: yan, etek çift dikiş, kol ağzı çift dikiş, omuz dikişi; en son çizilir."""
        yan = np.abs(s.yh - .008); m = s.g & (s.z < .56) & (s.ax > .06) & dikis; s.carp(m & (yan < .0011), .62)
        kes = (np.floor(s.z / .0042) % 2 == 0); s.carp(m & (np.abs(yan - .0036) < .0007) & kes, 1.22)
        kes = (np.floor(s.yay / .0046) % 2 == 0)
        for z0 in (.4, .4065): s.carp(s.g & dikis & (np.abs(s.z - z0) < .00085) & kes, 1.28)
        s.carp(s.g & dikis & (np.abs(s.z - .4032) < .0006), .8)
        ks = (np.floor(s.phi / 5.4) % 2 == 0)
        for t0 in (.86, .93): s.carp(s.kol & dikis & (np.abs(s.t - t0) < .013) & ks, 1.25)
        s.carp(s.kol & (np.abs(s.t - .07) < .012) & ks, 1.22); s.carp(s.kol & (s.t < .03), .8)
        k = s.agiz | s.biye; s.R[k] = 0; s.G[k] = 0; s.T[k] = .24; s.R[s.bol == 7] = 0; s.G[s.bol == 7] = 0; s.T[s.bol == 7] = .8
        return np.clip(np.stack([s.R, s.G, s.T], -1), 0, 1)
def altigen(p, q, a):
    """altıgen dizilimde en yakın nokta merkezine uzaklık (a: komşu aralığı)"""
    h = a * np.sqrt(3); d = lambda P, Q: np.hypot(P - np.round(P / a) * a, Q - np.round(Q / h) * h); return np.minimum(d(p, q), d(p + a / 2, q + h / 2))
def kolxy(s): return s.phi * PI / 180 * .047, s.t * .057   # kolda metre: çevre, boy

def gogus(s):
    s.zemin(.6, .86); zc = .5265 + .0125 * np.cos(2 * s.aci); w = .0235 + .0035 * np.cos(2 * s.aci); d = s.z - zc
    s.ton(s.g & (d < -w), .66 - .12 * yum(0, .11, zc - w - s.z))
    s.kar(s.g & (np.abs(d) < w)); s.vur(s.g & (d < -w - .0045) & (d > -w - .0105)); s.ton(s.g & (d > w + .004) & (d < w + .0066), .56)
    # bandın içinde yanlara doğru sıklaşan hız çizgileri
    n = np.abs(s.yay); e = ((s.z * .55 + n) / .0085) % 1; s.carp(s.g & (np.abs(d) < w) & (n > .075) & (e < .16 + .30 * yum(.075, .19, n) * (n < .2)), .86)
    s.kar(s.kol & (s.t > .30) & (s.t < .62)); s.vur(s.kol & (s.t > .68) & (s.t < .76))
def v_kusak(s):
    s.zemin(); e = np.where(s.on, .455, .497); k = np.where(s.on, 1.12, .84); d = (s.z - (e + k * np.sqrt(s.ax ** 2 + .00006))) / np.sqrt(1 + k * k); g = s.g
    # arka ve ön V omuz sırtında aynı yükseklikte buluşur (|x| .15)
    s.ton(g & (d > .0), .9); s.ton(g & (d < -.036), .8 - .2 * yum(-.036, -.13, d))
    s.kar(g & (d > -.017) & (d < .013)); s.vur(g & (d > .0185) & (d < .0245)); s.ton(g & (d < -.0215) & (d > -.0255), .55); s.ton(g & (d < -.031) & (d > -.033), .6)
    # kolun omuz dikişine değen üst şeridi gövdedeki V'yi sürdürür (dikişin dişli kenarı görünmesin), ok altta
    kx, kt = kolxy(s); f = (s.z - (.623 + .98 * (s.ax - .15))) / 1.4; u = s.kol & (kt < .0125); s.kar(u & (f > -.017) & (f < .013)); s.vur(u & (f > .0185) & (f < .0245))
    c = kt - (.0215 + .16 * np.abs(kx)); s.kar(s.kol & (kt > .0125) & (c > 0) & (c < .0135)); s.vur(s.kol & (c > .0175) & (c < .0212))
def nefes(s):
    s.zemin(.78, .88); g = s.g; z, x = s.z, s.ax
    # önde iki havalandırma kanalı: omuzdan bele akan prenses dikişi; sırtta tek geniş kanal
    m = .074 - .018 * np.sin((z - .40) / .27 * PI) + .03 * yum(.58, .68, z); w = .0165 + .006 * yum(.6, .4, z); d = np.where(s.on, np.abs(x - m) - w, x - (.026 + .020 * yum(.44, .66, z)))
    kn = g & (d < 0); s.ton(kn, .60); h = altigen(np.where(s.on, x - m, s.x), z, .0082); r = .0028; s.ton(kn & (h < r) & (d < -.003), .30)
    s.kar(g & (np.abs(d) < .0014), .75); s.ton(g & (d > .0035) & (d < .0050), .66)
    # göğüste ve bel yanında küçülerek kaybolan delikler
    d2 = altigen(s.x, z, .0105); b = np.where(s.on, yum(.50, .43, z) * (x < m - w - .006), yum(.52, .41, z) * (d > .008)); s.ton(g & (d > .006) & (d2 < .0031 * b) & (b > .15), .56)
    kx, kt = kolxy(s); a = np.abs(s.ka - 180) * PI / 180 * .047; kk = s.kol & (a < .034); s.ton(kk, .60); s.ton(kk & (altigen(kx, kt, .0082) < r) & (a < .031), .30); s.kar(s.kol & (np.abs(a - .034) < .0014), .75)
    s.ton(s.kol & (a > .037) & (altigen(kx, kt, .0105) < .0031 * yum(.3, .8, s.t)), .58)
def hafif(s):
    s.zemin(.8, .9); g = s.g; z = s.z; b = yum(.40, .56, z); e = yum(.42, .37, z)
    # yan panel; koltuk altına doğru daralır, eteğe doğru öne açılır
    ic = s.yol - np.where(s.on, .156 + .012 * b + .004 * e, .150 + .020 * b + .006 * e); ic = np.where(z > .60, -1, ic)
    a, c = (s.x + z) / .0135 % 1, (s.x - z) / .0135 % 1; s.carp(g & (ic < 0) & ((a < .09) | (c < .09)), 1.10)   # gövde: ripstop kareleri
    def file(m, p, q): s.R[m] = .42; s.T[m] = .86; h = altigen(p, q, .0088); k = m & (h < .0031); s.R[k] = 0; s.T[k] = .52
    file(g & (ic > 0), s.yol, z); s.kar(g & (np.abs(ic) < .0022)); s.ton(g & (ic < -.0045) & (ic > -.0062), .62)
    kx, kt = kolxy(s); c = s.t - (.42 + .30 * np.cos(s.phi * PI / 180)); file(s.kol & (c > 0), kx, kt); s.kar(s.kol & (np.abs(c) < .034)); s.arma()
def esnek(s):
    s.zemin(.8, .9); P = .125 * 2 * PI * .62 / 3   # üç kollu sarmal: sırt ortasında kendiliğinden birleşir
    q = s.z - .62 * s.yay - .055 * np.sin(s.z * 9); d = (q / P + .18) % 1; w = .44
    b = s.g & (d < w); s.ton(b, .56 + .10 * (d / w)); r = (d * P / .0064) % 1; s.carp(b & (r < .34), .78); s.carp(b & (r > .55) & (r < .75), 1.10)
    e = d * P; s.kar(s.g & (np.abs(e - w * P) < .0016), .85); s.kar(s.g & (e < .0016), .85); s.vur(s.g & (e > w * P + .0055) & (e < w * P + .0085))
    kx, kt = kolxy(s); c = ((kt + s.phi / 360 * .057 * 1.0) / .057 + .2) % 1; k = s.kol & (c < .5); s.ton(k, .60); s.carp(k & ((c * .057 / .0064) % 1 < .34), .78); s.kar(s.kol & (np.abs(c - .5) < .03), .85); s.kar(s.kol & (c < .03), .85)
def yan_serit(s):
    s.zemin(.76, .88); z = s.z; m = s.g & (z < .59); e = yum(.54, .37, z)
    d = np.where(s.on, .166 - .034 * e ** 1.6, .168 - .020 * e) - s.yol   # kenara uzaklık: içi eksi; şerit eteğe doğru öne açılır
    s.kar(m & (d < 0)); s.vur(m & (d > .0036) & (d < .0092)); s.ton(m & (d > .0122) & (d < .0138), .58)
    s.carp(m & (d < -.005) & (((z + (s.yol - .15) * .8) / .0095) % 1 < .30), .86)   # şeridin içinde balıksırtı
    o = s.g & (z > .59) & (s.ax > .055); s.kar(o & (s.sirt < .0125)); s.vur(o & (s.sirt > .0165) & (s.sirt < .021))
    kx, _ = kolxy(s); e = np.abs(kx); s.kar(s.kol & (e < .0125)); s.vur(s.kol & (e > .016) & (e < .020)); s.arma()
def cift_serit(s):
    s.zemin(.66, .87); c = .0075 * np.cos(2 * s.aci); z = s.z - c; g = s.g
    s.ton(g & (z < .4385), .60); s.kar(g & (z > .4425) & (z < .4600)); s.kar(g & (z > .4720) & (z < .4895)); s.ton(g & (z > .4600) & (z < .4720), .60); s.vur(g & (z > .4643) & (z < .4677)); s.ton(g & (z > .4935) & (z < .4955), .60)
    # göğüste dikey ince fitil: retro kulüp forması
    s.carp(g & (z > .4955) & ((s.yay / .0118) % 1 < .12), .90)
    s.kar(s.kol & (s.t > .24) & (s.t < .43)); s.kar(s.kol & (s.t > .57) & (s.t < .76)); s.ton(s.kol & (s.t >= .43) & (s.t <= .57), .60); s.vur(s.kol & (s.t > .48) & (s.t < .52)); s.arma()
def omuz(s):
    s.zemin(.74, .86); g = s.g; k = np.where(s.on, 1.0, .82); d = (s.z - (.6325 - k * (s.ax - .045) - 2.6 * (s.ax - .045) * (.14 - s.ax))) / 1.35
    s.kar(g & (d > 0), ton=.88); s.vur(g & (d < -.0040) & (d > -.0098)); s.ton(g & (d < -.0128) & (d > -.0146), .56)
    s.carp(g & (d > .006) & (d < .0072) & (np.floor(s.ax / .0042) % 2 == 0), .82)
    s.kar(s.kol, ton=.88); s.ton(s.kol & (s.t > .66) & (s.t < .84), .80); s.vur(s.kol & (s.t > .56) & (s.t < .63))
def degrade(s):
    g = s.g; f = yum(.36, .63, s.z + .030 * np.sin(s.yay * 9)); s.T = np.where(g, .25 + .69 * f, s.T)
    # geçiş iki katlı: yumuşak ton + aşağıdan yukarı küçülen, yukarıdan aşağı büyüyen altıgen noktalar
    h = altigen(s.x, s.z, .0100); r = .0050 * yum(.40, .56, s.z) * yum(.70, .58, s.z); k = g & (h < r); s.R[k] = .30; s.T[k] = .60 + .36 * f[k]
    kx, kt = kolxy(s); f = 1 - s.t; s.T = np.where(s.kol, .30 + .64 * yum(0, .9, f), s.T); k = s.kol & (altigen(kx, kt, .0100) < .0046 * yum(.0, .55, s.t) * yum(1.05, .6, s.t)); s.R[k] = .30; s.T[k] = .62 + .3 * f[k]; s.arma()
def tuytop(X, Y):
    """Badminton topu, birim boyda (mantar altta Y=0, etek ağzı Y=1): (mantar, kuşak, tüyler, tüy damarı, ip halkası)"""
    man = ((np.hypot(X, Y - .17) < .17) & (Y < .17)) | ((np.abs(X) < .17) & (Y >= .17) & (Y < .225)); kus = (np.abs(X) < .176) & (Y > .235) & (Y < .285)
    f = np.clip((Y - .30) / .70, 0, 1); yar = .155 + .300 * f; n = 5; a = X / np.maximum(yar, 1e-6); i = np.clip(np.floor((a + 1) / 2 * n), 0, n - 1); o = (a + 1) / 2 * n - i - .5   # tüy içi −.5…+.5
    uc = .985 - .055 * np.abs(i - 2) - .42 * np.abs(o) ** 2.2 * .55; en = .30 + .16 * yum(.12, .5, f); tuy = (np.abs(a) < 1) & (Y > .30) & (Y < uc) & (np.abs(o) < en); damar = tuy & (np.abs(o) < .035) & (Y < uc - .08)
    ip = (np.abs(a) < .98) & (((Y > .43) & (Y < .455)) | ((Y > .53) & (Y < .555))); return man, kus, tuy, damar, ip
def amblem(s):
    s.zemin(.70, .88); g = s.g
    # büyük tonlu iz: topun arkasında kalan uçuş yayları, etekten omuza
    for i in range(5): r = np.hypot(s.x + .20, s.z - .30); q = .165 + i * .034; s.ton(g & s.on & (np.abs(r - q) < .0085 - i * .0011), .80 - .02 * i) if i % 2 == 0 else s.carp(g & s.on & (np.abs(r - q) < .0075), 1.10)
    def bas(m, cx, cz, boy, aci, ton=None):
        c, k = np.cos(aci), np.sin(aci); dx, dz = s.x - cx, s.z - cz; X, Y = (dx * c + dz * k) / boy, (-dx * k + dz * c) / boy + .5; man, kus, tuy, dam, ip = tuytop(X, Y)
        if ton: s.ton(m & (man | kus | tuy | ip), ton[0]); s.ton(m & dam, ton[1]); return
        dis = np.zeros_like(man)
        s.kar(m & (man | tuy), ton=.90); s.vur(m & kus); s.kar(m & ip, ton=.90); s.R[m & dam] = .55
    bas(g & s.on, 0, .522, .128, -.42); bas(g & s.ar, 0, .505, .215, .42, (.98, .66)); bas(g & s.ar, 0, .505, .001, 0)
    kx, kt = kolxy(s); a = np.abs(((s.phi + 15) / 30) % 1 - .5) * 30 * PI / 180 * .047; uc = .047 - 24 * a ** 1.6; k = s.kol & (kt > .010) & (kt < uc) & (a < .0098); s.kar(k); s.R[k & (a < .0009)] = .4   # kolda tüy dizisi
KARLI = ['......#......', '....#.#.#....', '..#..###..#..', '...#..#..#...', '.#..#.#.#..#.', '..#..###..#..', '#############', '..#..###..#..', '.#..#.#.#..#.', '...#..#..#...', '..#..###..#..', '....#.#.#....', '......#......']
CAM = ['.....#.....', '....###....', '...#####...', '....###....', '...#####...', '..#######..', '...#####...', '..#######..', '.#########.', '.....#.....', '.....#.....']
def kazak(s):
    # örgü ilmeği: gövde 144 ilmek (12 ve 24'e bölünür), kol 48 ilmek; motif ilmek ilmek
    en, boy = .7854 / 144, .0050; c = s.yay / en + 72; sat = np.floor((s.z - .370) / boy); fz = ((s.z - .370) / boy) % 1; kx, kt = kolxy(s)
    c = np.where(s.kol, s.phi / 7.5 + 24, c); r2 = .057 / .0050; sat = np.where(s.kol, np.floor((.057 - kt) / .0050), sat); fz = np.where(s.kol, ((.057 - kt) / .0050) % 1, fz); st = np.floor(c).astype(int); fx = c - np.floor(c); sat = sat.astype(int); m = s.g | s.kol
    v = np.abs(fx - .5); ilmek = .80 + .16 * np.cos((fz - v * 1.1) * 2 * PI) ; kenar = (v > .44) | (v < .05); s.T = np.where(m, ilmek * np.where(kenar, .80, 1.0) * .98, s.T)
    kar = np.zeros(m.shape, bool); vur = kar.copy(); koyu = kar.copy()
    def motif(P, r0, tek, kay=0, maske=s.g, hedef=kar):
        P = np.array([[q == '#' for q in l] for l in P]); h, w = P.shape; i = (st + kay) % tek; j = sat - r0; k = maske & (j >= 0) & (j < h) & (i < w); hedef[k] |= P[np.clip(h - 1 - j, 0, h - 1), np.clip(i, 0, w - 1)][k]
    G = s.g; bant = lambda a, b: G & (sat >= a) & (sat < b)
    koyu |= bant(24, 41)
    for r in (22, 42): kar |= bant(r, r + 1)
    for r, k in ((20, 0), (44, 2)): vur |= bant(r, r + 1) & ((st + k) % 4 < 2)
    motif(KARLI, 26, 24, 6); motif(['..#..', '.###.', '##.##', '.###.', '..#..'], 30, 24, 18, hedef=vur)   # kar tanesi göğüs ortasında, arada baklava
    motif(CAM, 7, 24, 5 + 12); motif(['#'], 10, 24, 0 + 3); motif(['#'], 14, 24, 7 + 0); motif(['#'], 16, 24, 1); motif(['#'], 8, 24, 9)
    kar |= G & (sat >= 47) & ((sat - 47) % 5 == 0) & ((st + (sat - 47) // 5 * 3) % 6 == 0)
    K = s.kol; koyu |= K & (sat >= 3) & (sat < 8); kar |= K & ((sat == 2) | (sat == 8)); motif(['..#..', '.###.', '##.##', '.###.', '..#..'], 3, 8, 1, K); vur |= K & (sat == 10) & (st % 4 < 2)
    rib = bant(0, 5); s.T = np.where(rib, .62 + .26 * (np.abs((c / 2) % 1 - .5) < .27), s.T)
    s.T = np.where(koyu, s.T * .70, s.T); s.R = np.where(kar & m, 1, s.R); s.G = np.where(vur & m, 1, s.G); s.T = np.where((kar | vur) & m, s.T * 1.08 / np.where(koyu, .70, 1), s.T)
DESEN = {'k_hafif': hafif, 'k_nefes': nefes, 'k_esnek': esnek, 'gogus': gogus, 'yan_serit': yan_serit, 'cift_serit': cift_serit, 'omuz': omuz, 'degrade': degrade, 'v_kusak': v_kusak, 'amblem': amblem, 'kazak': kazak}
DIKISSIZ = {'kazak'}   # örgü: etek ve kol dikişi yerine lastik
