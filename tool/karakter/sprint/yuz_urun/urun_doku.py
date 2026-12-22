# Yüz ürünlerinin ortak dokusu: Resources/karakter/yuz_urun.png (512², RGBA). python3 urun_doku.py  (2026-12-22; numpy, scipy, Pillow)
# Hücreler DYER'de (piksel, sol üstten). Renk çoğunlukla açık gridir, ürün kendi rengiyle çarpar; alfa yalnız saydam çizilen malzemede okunur.
import os, math, numpy as np
from scipy.ndimage import gaussian_filter as gf, gaussian_filter1d as g1
DYER = {'tuy': (0, 128, 0, 256), 'camkoyu': (128, 256, 0, 128), 'camacik': (256, 384, 0, 128), 'deri': (384, 512, 0, 128), 'kemik': (128, 256, 128, 256), 'sim': (256, 384, 128, 256),
        'kayis': (384, 512, 128, 192), 'vizor': (384, 512, 192, 256), 'firca1': (0, 256, 256, 320), 'firca2': (256, 512, 256, 320), 'yara': (0, 256, 320, 416), 'nefes': (256, 512, 320, 384), 'beyaz': (464, 512, 464, 512)}
def duv(ad, u, v, pay=2.5): x0, x1, y0, y1 = DYER[ad]; return ((x0 + pay + np.clip(u, 0, 1) * (x1 - x0 - 2 * pay)) / 512, 1 - (y0 + pay + np.clip(v, 0, 1) * (y1 - y0 - 2 * pay)) / 512)
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def yap():
    r = np.random.default_rng(11); I = np.ones((512, 512, 4)); I[..., :3] = .96
    def hucre(ad): x0, x1, y0, y1 = DYER[ad]; W, H = x1 - x0, y1 - y0; u, v = np.meshgrid((np.arange(W) + .5) / W, (np.arange(H) + .5) / H); return (slice(y0, y1), slice(x0, x1)), u, v, W, H
    # kaz tüyü: v 0 sap ucu, 1 tepe; barblar uca doğru yatık, birkaç yerde ayrık
    k, u, v, W, H = hucre('tuy'); x = (u - .5) * 2; s = np.abs(x); faz = (v * 62 - s * 5.5); b = .93 + .05 * np.sin(faz * 2 * np.pi) + .02 * r.normal(size=u.shape); b *= 1 - .16 * sm(.2, 1, s) * (.5 + .5 * np.sin((v * 9 - s * .8) * 2 * np.pi)) ** 4
    g = np.stack([b, b * .985, b * .95], -1); sap = np.exp(-(x / .05) ** 2); g = g * (1 - .55 * sap[..., None]) + np.array([.80, .72, .55]) * .55 * sap[..., None] * 1.15; g *= (1 - .18 * np.exp(-(((s - .1) / .06) ** 2)))[..., None]; I[k][..., :3] = np.clip(g, 0, 1); I[k][..., 3] = 1
    # camlar: üstten koyu, alta açılan geçiş; bir geniş bir ince yansıma şeridi
    def serit(u, v, c, w): d = (u * .8 + v * .6) - c; return np.exp(-(d / w) ** 4)
    k, u, v, W, H = hucre('camkoyu'); g = .42 + .58 * sm(.05, 1, v); pr = .30 * serit(u, v, .42, .085) + .20 * serit(u, v, .60, .03); I[k][..., :3] = np.clip(g + pr, 0, 1)[..., None]; I[k][..., 3] = np.clip(.95 - .22 * sm(.45, 1, v) + pr * .2, 0, 1)
    k, u, v, W, H = hucre('camacik'); pr = .8 * serit(u, v, .46, .075) + .55 * serit(u, v, .64, .028); I[k][..., :3] = 1; I[k][..., 3] = np.clip(.10 + .34 * pr + .10 * sm(.35, .5, np.hypot(u - .5, v - .5)), 0, 1)
    # deri: ince buruşuk, kenarda dikiş (u, v merkezli yuvarlak yamaya göre)
    k, u, v, W, H = hucre('deri'); n = gf(r.normal(size=u.shape), 1.6) * 1.1 + gf(r.normal(size=u.shape), 6) * 5; q = np.hypot(u - .5, v - .5) * 2; a = np.arctan2(v - .5, u - .5); g = .60 + .10 * n - .16 * np.exp(-((q - .90) / .05) ** 2); di = np.exp(-((q - .80) / .030) ** 4) * (np.cos(a * 26) > -.25); g = g * (1 - di) + di * 1.0; I[k][..., :3] = np.clip(np.stack([g, g * .97, g * .95], -1), 0, 1)
    # bağa (kemik çerçeve): amber zeminde koyu lekeler
    k, u, v, W, H = hucre('kemik'); n = gf(r.normal(size=u.shape), 7, mode='wrap'); n = (n - n.min()) / np.ptp(n); m = sm(.42, .60, n + .05 * gf(r.normal(size=u.shape), 2, mode='wrap') * 6)[..., None]; I[k][..., :3] = np.array([.72, .38, .13]) * (1 - m) + np.array([.17, .075, .04]) * m
    # sim: yumuşak pudra üstünde dağınık parıltı noktaları ve dört kollu yıldızlar
    k, u, v, W, H = hucre('sim'); C = np.zeros((H, W, 3)); A = np.zeros((H, W)); q = np.hypot((u - .5), (v - .5)) * 2; toz = .34 * np.exp(-(q / .62) ** 2); C[:] = (1., .74, .93); A += toz; yy, xx = np.mgrid[:H, :W]
    pal = [(1, .93, .55), (.62, .95, 1), (1, .66, .88), (1, 1, 1), (.80, .72, 1)]
    for i in range(150):
        an, ra = r.uniform(0, 6.28), r.beta(1.5, 2.2) * .47; cx, cy = W * (.5 + ra * math.cos(an)), H * (.5 + ra * math.sin(an)); R = r.choice([.8, 1.1, 1.6]); w = np.clip(R + .5 - np.hypot(xx - cx, yy - cy), 0, 1); c = np.array(pal[r.integers(5)]); C = C * (1 - w[..., None]) + c * w[..., None]; A = np.maximum(A, w)
    for i in range(9):
        an, ra = i * 2.4 + r.uniform(-.3, .3), .12 + .27 * (i / 8) ** .5; cx, cy = W * (.5 + ra * math.cos(an)), H * (.5 + ra * math.sin(an)); L = r.uniform(6, 10); dx, dy = np.abs(xx - cx) / L, np.abs(yy - cy) / L; w = np.clip((1 - (dx ** .5 + dy ** .5)) * 4, 0, 1); C = C * (1 - w[..., None]) + np.array(pal[[3, 0, 1][i % 3]]) * w[..., None]; A = np.maximum(A, w)
    I[k][..., :3] = C; I[k][..., 3] = A
    # kayış: dokuma şerit, kenar dikişi
    k, u, v, W, H = hucre('kayis'); g = .86 + .07 * np.sin(u * W * np.pi / 2) * np.sin(v * H * np.pi / 2) + .04 * np.sin((u * W + v * H) * np.pi / 4); e = np.minimum(v, 1 - v); g *= .72 + .28 * sm(.02, .10, e); g += .10 * (np.abs(e - .17) < .025) * (np.sin(u * W * np.pi / 4) > 0); I[k][..., :3] = np.clip(g, 0, 1)[..., None]
    # vizör: koyu cam, üstte yumuşak yansıma, ince tarama çizgileri
    k, u, v, W, H = hucre('vizor'); g = .20 + .10 * v + .02 * np.sin(v * H * np.pi / 2) + .55 * np.exp(-((v - .17) / .07) ** 2) * sm(0, .12, u) * sm(0, .12, 1 - u) + .10 * serit(u, v, .75, .10); I[k][..., :3] = np.stack([g * .80, g * .95, g * 1.15], -1).clip(0, 1); I[k][..., 3] = 1
    # fırça izi: u boyunca kıl çizgileri, uçlarda ve kenarda kuru boya
    for ad, t in (('firca1', 1), ('firca2', 2)):
        k, u, v, W, H = hucre(ad); rr = np.random.default_rng(t + 20); kil = g1(rr.normal(size=(H, 1)), 1.1, axis=0); kil = kil / np.abs(kil).max(); n = gf(rr.normal(size=u.shape), (.8, 9)); n /= np.abs(n).max(); a0 = .045 + .035 * kil + .02 * gf(rr.normal(size=u.shape), (1.2, 4)) * 6; bas = sm(a0 - .02, a0 + .03, u) * sm(a0 * 1.8 - .03, a0 * 1.8 + .05, 1 - u); kn = .055 + .025 * g1(rr.normal(size=(1, W)), 7, axis=1) * 6; ken = sm(kn - .03, kn + .05, np.minimum(v, 1 - v)); kuru = 1 - sm(.55, 1, u) * sm(.15, .75, kil * .5 + .5 + n * .45) * .55
        I[k][..., 3] = np.clip(bas * ken * kuru, 0, 1); I[k][..., :3] = np.clip(.93 + .05 * kil + .05 * n, 0, 1)[..., None]
    # yara bandı: ten rengi kumaş, delikler, ortada dokulu ped
    k, u, v, W, H = hucre('yara'); X, Y = u * W, v * H; g = .95 + .025 * np.sin(X * np.pi / 1.5) * np.sin(Y * np.pi / 1.5) + .02 * gf(r.normal(size=u.shape), 2) * 3; C = np.stack([g * 1.0, g * .885, g * .73], -1); de = np.zeros_like(u)
    for (ox, oy) in ((0, 0), (6, 6)): de = np.maximum(de, np.exp(-(((X + ox) % 12 - 6) ** 2 + ((Y + oy) % 12 - 6) ** 2) / 2.2))
    ped = sm(.335, .345, u) * sm(.335, .345, 1 - u) * sm(.13, .15, v) * sm(.13, .15, 1 - v); C *= (1 - .42 * de * (1 - ped) * sm(.03, .07, np.minimum(v, 1 - v)))[..., None]; pd = .98 - .05 * (np.sin(X * np.pi / 3) ** 2 * np.sin(Y * np.pi / 3) ** 2); kn = np.exp(-(np.minimum(np.abs(u - .34), np.abs(1 - u - .34)) / .012) ** 2) * (np.minimum(v, 1 - v) > .13) + np.exp(-(np.abs(np.minimum(v, 1 - v) - .14) / .02) ** 2) * (np.minimum(u, 1 - u) > .34)
    C = C * (1 - ped[..., None]) + np.stack([pd, pd * .985, pd * .96], -1) * ped[..., None]; C *= (1 - .30 * np.clip(kn, 0, 1))[..., None]; C *= (1 - .22 * (1 - sm(0, .06, np.minimum(v, 1 - v))))[..., None]; I[k][..., :3] = C.clip(0, 1); I[k][..., 3] = 1
    # nefes bandı: dokuma kumaş, içinde iki yaylı şerit
    k, u, v, W, H = hucre('nefes'); X, Y = u * W, v * H; g = .93 + .035 * np.sin(X * np.pi / 2) * np.sin(Y * np.pi / 2); yv = sum(np.exp(-((v - c) / .085) ** 6) for c in (.34, .66)) * sm(.07, .09, np.minimum(u, 1 - u)); ke = sum(np.exp(-((np.abs(v - c) - .095) / .02) ** 2) for c in (.34, .66)) * sm(.07, .09, np.minimum(u, 1 - u)); g = g + .05 * yv - .20 * ke; I[k][..., :3] = np.clip(g, 0, 1)[..., None]; I[k][..., 3] = 1
    k = hucre('beyaz')[0]; I[k] = 1; return (I.clip(0, 1) * 255 + .5).astype(np.uint8)
if __name__ == '__main__':
    from PIL import Image; from yuzkafa import KAR
    a = Image.fromarray(yap(), 'RGBA'); a.save(KAR + 'yuz_urun.png', optimize=True); print(os.path.getsize(KAR + 'yuz_urun.png'))
