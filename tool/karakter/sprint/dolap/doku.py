# Dolap saçlarının tel dokusu: python3 -I tool/karakter/sprint/dolap/doku.py <cikti> → oyuncak_dolap_sac.png (gri) ve _n.png (normal)
# Yerleşim kitap.py YER ile aynı (1024): dört tutam şeridi, kazıma (kısa kıl), kabuk (taranmış taban), kivir (kıvırcık). Sprint atlasından
# farkı: teller daha ince ve yumuşak (geniş yüzeyde ahşap damarı gibi durmasın), kazıma ve kıvırcık bölümleri.
import sys, os, numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, gaussian_filter1d
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitap import YER, PAY
out = sys.argv[1]; N = 1024; SS = 2
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def tel(u, v, r, olcek, kayma, dalga, faz=5):
    n = 8192; g = gaussian_filter1d(r.standard_normal(n), n / olcek / 2.6, mode='wrap'); g /= np.abs(g).max(); m = gaussian_filter1d(r.standard_normal(256), 26, mode='wrap'); m /= np.abs(m).max()
    x = (u + kayma * np.interp(v, np.linspace(0, 1, 256), m) + dalga * np.sin(v * 6.3 + u * faz)) * n; i = np.floor(x).astype(int); f = x - i; return g[i % n] * (1 - f) + g[(i + 1) % n] * f
G = np.full((N, N), .7); Y = np.zeros((N * SS, N * SS))
kucult = lambda a: a.reshape(a.shape[0] // SS, SS, a.shape[1] // SS, SS, *a.shape[2:]).mean((1, 3))
AY = {'koyu1': (11, .90), 'koyu2': (23, .84), 'orta': (37, .98), 'acik': (43, 1.0), 'kabuk': (61, .93), 'kazima': (67, .9), 'kivir': (71, .95)}
for ad, (x0, x1, y0, y1) in YER.items():
    w, h = x1 - x0, y1 - y0; W, H = w * SS, h * SS; r = np.random.default_rng(AY[ad][0])
    u = (((np.arange(W) + .5) / SS - PAY) / (w - 2 * PAY))[None, :].repeat(H, 0); v = 1 - (((np.arange(H) + .5) / SS - PAY) / (h - 2 * PAY))[:, None].repeat(W, 1); u = np.clip(u, -.05, 1.05); v = np.clip(v, -.03, 1.03)
    if ad == 'kazima':   # kısa kıl: aşağı bakan ince, kısa çizgiler
        g0 = gaussian_filter(r.standard_normal((H, W)), (3.6, 1.0)); g1 = gaussian_filter(r.standard_normal((H, W)), (2, .8)); g0 /= g0.std(); g1 /= g1.std(); y = .22 * np.clip(g0, -2, 2) + .1 * np.clip(g1, -2, 2); g = .8 * (1 + .075 * np.clip(g0, -2, 2) + .03 * g1) * (.9 + .1 * sm(0, .5, v))
    elif ad == 'kivir':  # küçük bukleler: Worley hücrelerinin çevresinde halka
        n = 520; px, py = r.random(n) * W, r.random(n) * H; from scipy.spatial import cKDTree
        Q = np.concatenate([np.c_[px + a * W, py + b * H] for a in (-1, 0, 1) for b in (-1, 0, 1)]); d, i = cKDTree(Q).query(np.stack(np.meshgrid(np.arange(W), np.arange(H)), -1).reshape(-1, 2), k=2, workers=4); d1 = d[:, 0].reshape(H, W); d2 = d[:, 1].reshape(H, W)
        ken = sm(0, .55, (d2 - d1) / (d2 + d1 + 1e-6) * 2); hal = np.sin(d1 / SS * .85 + (i[:, 0] % n).reshape(H, W) * 2.1); y = .55 * ken + .16 * hal * ken; g = .60 + .27 * ken + .055 * hal * ken; g = gaussian_filter(g, 1.2)
    else:
        q = 1 if ad != 'kabuk' else .2; k = {'kabuk': (30, 95, 300)}.get(ad, (4.5, 15, 60)); a, b, c = tel(u, v, r, k[0], .05 * q, .014 * q), tel(u, v, r, k[1], .035 * q, .01 * q), tel(u, v, r, k[2], .02 * q, .005 * q)
        oluk = -sm(.45, .9, -a) * .75 - sm(.55, .95, -b) * .3
        if ad == 'kabuk': y = .26 * a + .24 * b + .15 * c + .5 * oluk; g = (.74 + .1 * sm(0, .5, v)) * (1 + .035 * a + .05 * b + .06 * c + .05 * oluk) * (1 - .1 * sm(.7, 1, v))
        else:
            y = .4 * a + .26 * b + .13 * c + oluk; g = (.72 + .22 * sm(.02, .9, v)) * (1 - .30 * sm(.42, .95, u)) * (.80 + .20 * sm(0, .28, v)); par = np.exp(-((v - (.55 + .05 * a)) / .11) ** 2) * (1 - sm(.12, .55, u)) * (.6 + .4 * np.clip(b + .3, 0, 1)); g = g * (1 + .07 * a + .07 * b + .055 * c + .17 * oluk) + .13 * par
    G[y0:y1, x0:x1] = kucult(g) * AY[ad][1]; Y[y0 * SS:y1 * SS, x0 * SS:x1 * SS] = y * (.5 if ad == 'kabuk' else .32 if ad == 'kazima' else 1.5 if ad == 'kivir' else .85)
G = G * 1.17; G = np.where(G > .86, .86 + .14 * np.tanh((G - .86) / .14), G)   # ortalama parlaklık eski saç dokusuyla aynı görünsün (seçilen renk koyulaşmasın)
g8 = (np.clip(G, .3, 1) * 255 + .5).astype(np.uint8); Image.fromarray(np.dstack([g8] * 3)).save(out + '/oyuncak_dolap_sac.png', optimize=True)
Y = gaussian_filter(Y, .8 * SS) * 3.0; dx = np.roll(Y, -1, 1) - np.roll(Y, 1, 1); dy = np.roll(Y, 1, 0) - np.roll(Y, -1, 0); n = np.dstack([-dx, -dy, np.ones_like(Y)]); n = kucult(n / np.linalg.norm(n, axis=2, keepdims=True)); n /= np.linalg.norm(n, axis=2, keepdims=True)
Image.fromarray(np.clip((n * .5 + .5) * 255 + .5, 0, 255).astype(np.uint8)).save(out + '/oyuncak_dolap_sac_n.png', optimize=True); print('ort', G.mean())
