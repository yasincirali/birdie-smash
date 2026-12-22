# Sprint saç dokuları: python3 -I tool/karakter/sprint/sac_doku.py <cikti_klasor>
# Yerleşim sac_kur.py YER ile aynı (1024): beş tutam şeridi (koyu1, koyu2, orta, açık, vurgu), kabuk, üst kütle. u sağa, v yukarı (kökten uca).
#   oyuncak_sprint_sac.png       gri: seçilen saç rengiyle çarpılır (PlayerView.SacBoya)
#   oyuncak_sprint_sac_renk.png  "Modelin rengi": Sprint'in laciverti ve camgöbeği vurgu tutamı
#   oyuncak_sprint_sac_n.png     teğet uzayı normali (OpenGL, +Y yukarı), tel oluklarından
#   oyuncak_sac.png              eski 15 saçın karolu tel dokusu (128 → 512, aynı ortalama parlaklık, iki yönde dikişsiz)
# Teller tutam boyunca akar: u'da birkaç ölçekte bir boyutlu gürültü, v boyunca hafif kayma. Kök ve alt yüz koyu (gömme gölgesi),
# uç açık, sırtın ortasında yumuşak parlama şeridi (dokuda; ışık patlaması ya da bloom yok).
import sys, numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, gaussian_filter1d
out = sys.argv[1]; N = 1024; SS = 2   # iki kat örnekle, küçült
YER = {'koyu1': (0, 192, 0, 512), 'koyu2': (192, 384, 0, 512), 'orta': (384, 576, 0, 512), 'acik': (576, 768, 0, 512), 'vurgu': (768, 960, 0, 512),
       'kabuk': (0, 1024, 512, 832), 'kutle': (0, 1024, 832, 1024)}
PAY = 10
def smooth(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def tel(u, v, r, olcek, kayma, dalga):   # u'da 1B gürültü, v ile yavaş kayan: [-1, 1]
    n = 4096; g = gaussian_filter1d(r.standard_normal(n), n / olcek / 2.6, mode='wrap'); g /= np.abs(g).max()
    m = gaussian_filter1d(r.standard_normal(256), 26, mode='wrap'); m /= np.abs(m).max()
    x = (u + kayma * np.interp(v, np.linspace(0, 1, 256), m) + dalga * np.sin(v * 6.3 + u * 5)) * n
    i = np.floor(x).astype(int); f = x - i; return g[i % n] * (1 - f) + g[(i + 1) % n] * f
def serit(w, h, tohum, kalin, orta, ince, tur):
    r = np.random.default_rng(tohum); W, H = w * SS, h * SS
    u = (((np.arange(W) + .5) / SS - PAY) / (w - 2 * PAY))[None, :].repeat(H, 0); v = 1 - (((np.arange(H) + .5) / SS - PAY) / (h - 2 * PAY))[:, None].repeat(W, 1)
    u = np.clip(u, -.05, 1.05); v = np.clip(v, -.03, 1.03)
    q = 1 if tur == 'tutam' else .22                                    # kabuk ve kütle şeridi geniş: aynı kayma dalga gibi dururdu
    a, b, c = tel(u, v, r, kalin, .05 * q, .012 * q), tel(u, v, r, orta, .035 * q, .008 * q), tel(u, v, r, ince, .02 * q, .004 * q)
    oluk = -smooth(.35, .8, -a) * .9 - smooth(.45, .85, -b) * .45     # tutam içi ayrımlar: seyrek, belirgin
    y = .42 * a + .3 * b + .16 * c + oluk                              # yükseklik
    if tur == 'tutam':
        g = .76 + .22 * smooth(.05, .95, v)                             # kök koyu → uç açık
        g *= 1 - .24 * smooth(.45, 1.0, u)                              # alt yüz gölgesi
        g *= .84 + .16 * smooth(.0, .22, v)
        par = np.exp(-((v - (.56 + .05 * a)) / .085) ** 2) * (1 - smooth(.18, .62, u)) * (.55 + .45 * np.clip(b + .3, 0, 1))
        g = g * (1 + .12 * a + .13 * b + .09 * c + .26 * oluk) + .22 * par
    elif tur == 'kabuk':
        g = (.70 + .12 * smooth(0, .6, v)) * (1 + .07 * a + .09 * b + .13 * c + .09 * oluk) * (1 - .22 * smooth(.62, 1, v)) * (1 + .06 * np.cos(u * np.pi * 2))
    else:
        g = (.70 + .1 * smooth(.2, .9, v)) * (1 + .10 * a + .12 * b + .09 * c + .20 * oluk)
    return g, y
def kucult(a): H, W = a.shape[:2]; return a.reshape(H // SS, SS, W // SS, SS, *a.shape[2:]).mean((1, 3))
G = np.full((N, N), .6); Y = np.zeros((N * SS, N * SS)); R = np.zeros((N, N, 3)); kuv = np.ones((N * SS, N * SS))
AYAR = {'koyu1': (11, 5, 14, 46, 'tutam'), 'koyu2': (23, 6, 15, 50, 'tutam'), 'orta': (37, 5, 14, 46, 'tutam'), 'acik': (41, 5, 13, 44, 'tutam'), 'vurgu': (53, 4, 11, 38, 'tutam'),
        'kabuk': (61, 34, 90, 230, 'kabuk'), 'kutle': (71, 26, 70, 190, 'kutle')}
PARLAK = {'koyu1': .93, 'koyu2': .89, 'orta': 1.05, 'acik': 1.12, 'vurgu': 1.12, 'kabuk': 1.0, 'kutle': .94}
# Modelin rengi: koyu → açık iki uç (GLB atlas hücreleri (2,3) (2,2) (2,1), vurgu (3,4))
KOK = {'koyu1': (13, 21, 44), 'koyu2': (12, 19, 40), 'orta': (20, 32, 62), 'acik': (30, 47, 86), 'vurgu': (8, 104, 158), 'kabuk': (15, 23, 46), 'kutle': (13, 21, 44)}
UC = {'koyu1': (46, 68, 118), 'koyu2': (41, 61, 108), 'orta': (60, 90, 148), 'acik': (82, 118, 184), 'vurgu': (74, 222, 250), 'kabuk': (38, 53, 92), 'kutle': (38, 54, 98)}
for ad, (x0, x1, y0, y1) in YER.items():
    t, k, o, i, tur = AYAR[ad]; g, y = serit(x1 - x0, y1 - y0, t, k, o, i, tur); Y[y0 * SS:y1 * SS, x0 * SS:x1 * SS] = y
    if tur != 'tutam': kuv[y0 * SS:y1 * SS, x0 * SS:x1 * SS] = .55
    g = kucult(g); G[y0:y1, x0:x1] = g * PARLAK[ad]
    s = np.clip((g - .46) / .56, 0, 1.08)[..., None]; R[y0:y1, x0:x1] = np.array(KOK[ad]) * (1 - s) + np.array(UC[ad]) * s
G = np.where(G > .34, G, .34); g8 = (np.clip(G, 0, 1) * 255 + .5).astype(np.uint8); Image.fromarray(np.dstack([g8] * 3)).save(out + '/oyuncak_sprint_sac.png', optimize=True)
Image.fromarray(np.clip(R + .5, 0, 255).astype(np.uint8)).save(out + '/oyuncak_sprint_sac_renk.png', optimize=True)
def normal(Y, guc):
    Y = gaussian_filter(Y, .8 * SS); dx = (np.roll(Y, -1, 1) - np.roll(Y, 1, 1)) * guc; dy = (np.roll(Y, 1, 0) - np.roll(Y, -1, 0)) * guc
    n = np.dstack([-dx, -dy, np.ones_like(Y)]); n /= np.linalg.norm(n, axis=2, keepdims=True); return n
n = kucult(normal(Y * 4.2 * kuv, 1.0)); n /= np.linalg.norm(n, axis=2, keepdims=True)
Image.fromarray(np.clip((n * .5 + .5) * 255 + .5, 0, 255).astype(np.uint8)).save(out + '/oyuncak_sprint_sac_n.png', optimize=True)
# --- eski saçların karolu teli: 128 → 512; eski tellerin ve dikey gölge geçişinin aynısı + ince tel (u'da dikişsiz)
if len(sys.argv) > 2:
    e = Image.open(sys.argv[2]).convert('L'); K = 512; w = e.width; r = np.random.default_rng(7)
    b = np.asarray(Image.fromarray(np.tile(np.asarray(e), (1, 3))).resize((3 * K, K), Image.BICUBIC)).astype(float)[:, K:2 * K] / 255
    x = np.arange(K) / K; u, v = np.meshgrid(x, x); y = np.zeros_like(u); n1 = 4096
    for olc, ag in ((22, .5), (60, .32), (130, .18)):
        g = gaussian_filter1d(r.standard_normal(n1), n1 / olc / 2.6, mode='wrap'); g /= np.abs(g).max()
        X = (u + .008 * np.sin(2 * np.pi * v + olc)) * n1; i = np.floor(X).astype(int); f = X - i; y += ag * (g[i % n1] * (1 - f) + g[(i + 1) % n1] * f)
    t = np.clip(b * (1 + .16 * y / y.std() * .5), 0, 1); t *= b.mean() / t.mean(); q8 = (np.clip(t, 0, 1) * 255 + .5).astype(np.uint8)
    Image.fromarray(np.dstack([q8] * 3)).save(out + '/oyuncak_sac.png', optimize=True); print('eski sac ort', b.mean(), t.mean())
