# Boya tahtası: ürün başına tek doku (renk + yükseklikten normal). Elle çizilmiş gibi: desen, dikiş, gölge ve kenar boyası kodla.
import numpy as np
from PIL import Image
def hx(h): return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
def sm(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def kar(a, b, t): t = np.asarray(t, float); return np.asarray(a) * (1 - t[..., None]) + np.asarray(b) * t[..., None]
def gecis(renkler, t):   # [(yer, '#renk')]
    t = np.asarray(t, float); o = np.zeros(t.shape + (3,)); p = [a for a, _ in renkler]
    for k in range(3): o[..., k] = np.interp(t, p, [hx(c)[k] for _, c in renkler])
    return o
class Tuval:
    PAY = 6
    def __init__(s, boy=512, ss=2, tohum=1, zemin='#808080'):
        s.S = boy * ss; s.ss = ss; s.C = np.tile(hx(zemin), (s.S, s.S, 1)); s.H = np.zeros((s.S, s.S)); s.r = np.random.default_rng(tohum); s.yer = {}
    def bolge(s, ad, x0, y0, x1, y1): s.yer[ad] = tuple(int(q * s.ss) for q in (x0, y0, x1, y1)); return s
    def uv(s, ad, u, v):
        x0, y0, x1, y1 = s.yer[ad]; p = s.PAY * s.ss; return np.stack([(x0 + p + np.asarray(u, float) * (x1 - x0 - 2 * p)) / s.S, 1 - (y0 + p + np.asarray(v, float) * (y1 - y0 - 2 * p)) / s.S], -1)
    def ag(s, ad):
        """bölgenin piksel başına u, v değerleri (pay dışarı taşar) ve en/boy oranı"""
        x0, y0, x1, y1 = s.yer[ad]; p = s.PAY * s.ss; u = (np.arange(x0, x1) + .5 - x0 - p) / (x1 - x0 - 2 * p); v = (np.arange(y0, y1) + .5 - y0 - p) / (y1 - y0 - 2 * p); U, V = np.meshgrid(u, v); return U, V
    def dil(s, ad): x0, y0, x1, y1 = s.yer[ad]; return slice(y0, y1), slice(x0, x1)
    def boya(s, ad, renk, a=None, h=None):   # renk: '#..' ya da dizi; a: örtme 0..1; h: yüksekliğe eklenen
        d = s.dil(ad); C = s.C[d]; r = hx(renk) if isinstance(renk, str) else np.asarray(renk); a = np.ones(C.shape[:2]) if a is None else a; s.C[d] = C * (1 - a[..., None]) + r * a[..., None]
        if h is not None: s.H[d] += h
    def carp(s, ad, k): s.C[s.dil(ad)] *= np.asarray(k)[..., None] if np.ndim(k) == 2 else k
    def yuk(s, ad, h): s.H[s.dil(ad)] += h
    def gur(s, ad, fx, fy, okt=4, tohum=0, kal=.5):   # fbm 0..1 (fx, fy: bölge boyunca hücre)
        x0, y0, x1, y1 = s.yer[ad]; r = np.random.default_rng(tohum + 77); W, H = x1 - x0, y1 - y0; o = np.zeros((H, W)); g = 1; t = 0
        for k in range(okt):
            a, b = max(2, int(fx * 2 ** k) + 1), max(2, int(fy * 2 ** k) + 1); n = r.random((b, a)).astype('f4'); o += g * np.array(Image.fromarray(n).resize((W, H), Image.BICUBIC)); t += g; g *= kal
        return np.clip(o / t, 0, 1)
    def kumas(s, ad, n=90, g=.05, h=.35):   # bez dokuması: n iplik (bölge eni boyunca)
        U, V = s.ag(ad); x0, y0, x1, y1 = s.yer[ad]; m = n * (y1 - y0) / (x1 - x0); a, b = U * n, V * m; f = (np.floor(a) + np.floor(b)) % 2; k = np.where(f > 0, np.sin(np.pi * (a % 1)) * .6 + .4 * np.sin(np.pi * (b % 1)) ** .5, np.sin(np.pi * (b % 1)) * .6 + .4 * np.sin(np.pi * (a % 1)) ** .5)
        s.carp(ad, 1 - g + 2 * g * k); s.yuk(ad, k * h)
    def dikis(s, ad, d, t, renk, en=.006, ara=60, bos=.4):   # d: çizgiden uzaklık (işaretli), t: çizgi boyunca 0..1
        a = sm(en, en * .4, abs(d)) * sm(0, .12, .5 * (1 - bos) - abs((t * ara) % 1 - .5)); s.boya(ad, renk, a, a * 1.6); s.yuk(ad, -sm(en * 3, en, abs(d)) * .7)
    def kaydet(s, yol, n=None, guc=1.6, nboy=None):
        C = Image.fromarray((np.clip(s.C, 0, 1) * 255 + .5).astype(np.uint8)).resize((s.S // s.ss,) * 2, Image.LANCZOS); C.save(yol, optimize=True)
        if n:
            gx = (np.roll(s.H, -1, 1) - np.roll(s.H, 1, 1)) * guc / 2; gy = (np.roll(s.H, -1, 0) - np.roll(s.H, 1, 0)) * guc / 2; N = np.stack([-gx, gy, np.ones_like(gx)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)
            if getattr(s, 'N', None) is not None: N = np.concatenate([s.N[..., :2] + N[..., :2], np.maximum(s.N[..., 2:], .05)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)   # Blender'dan pişmiş normal
            q = nboy or s.S // s.ss; Image.fromarray(((N * .5 + .5) * 255 + .5).astype(np.uint8)).resize((q, q), Image.LANCZOS).save(n, optimize=True)
# ---- şekiller (işaretli uzaklık; içi eksi) ----
def yildiz(x, y, r, ic=.45, n=5, don=0.):
    a = np.arctan2(x, y) + don; q = np.pi / n; a = abs((a + q) % (2 * q) - q); d = np.hypot(x, y); px, py = d * np.sin(a), d * np.cos(a); A = np.array([0, r]); Bq = np.array([r * ic * np.sin(q), r * ic * np.cos(q)]); e = Bq - A; w = np.stack([px - A[0], py - A[1]]); t = np.clip((w[0] * e[0] + w[1] * e[1]) / (e @ e), 0, 1); return np.hypot(w[0] - e[0] * t, w[1] - e[1] * t) * np.sign(w[0] * e[1] - w[1] * e[0]) * -1
def dogru(x, y, a, b): a = np.array(a, float); e = np.array(b, float) - a; t = np.clip(((x - a[0]) * e[0] + (y - a[1]) * e[1]) / max(e @ e, 1e-12), 0, 1); return np.hypot(x - a[0] - e[0] * t, y - a[1] - e[1] * t)

def kurk(t, ad, koyu, orta, acik, n=2600, boy=.10, tohum=5, en=2.2, egri=.25):
    """kürk: tepeden eteğe binen kısa fırça çizgileri (renk ve yükseklik)"""
    from PIL import ImageDraw
    x0, y0, x1, y1 = t.yer[ad]; W, H = x1 - x0, y1 - y0; r = np.random.default_rng(tohum); C = Image.fromarray((np.tile(hx(koyu), (H, W, 1)) * 255).astype(np.uint8)); Y = Image.new('L', (W, H), 40); dc, dy = ImageDraw.Draw(C), ImageDraw.Draw(Y); ys = np.sort(r.random(n) * 1.15 - .12)[::-1]
    for q in ys:
        x = r.random() * 1.1 - .05; L = boy * (.6 + .8 * r.random()) * H; a = (r.random() - .5) * 2 * egri; k = r.random(); c = kar(hx(orta), hx(acik), np.array(k ** 1.6)) * (.86 + .24 * r.random()); P = [(x * W + np.sin(a) * L * f + a * L * .3 * f * f, q * H + np.cos(a) * L * f) for f in (0, .35, .7, 1)]; e = en * t.ss * (.7 + .7 * r.random())
        for i in range(3): dc.line([P[i], P[i + 1]], fill=tuple(int(v * 255) for v in np.clip(c * (.80 + .11 * i), 0, 1)), width=max(1, int(e * (1.1 - .3 * i)))); dy.line([P[i], P[i + 1]], fill=int(90 + 70 * k + 30 * i), width=max(1, int(e * (1.1 - .3 * i))))
    d = t.dil(ad); t.C[d] = np.array(C) / 255.; t.H[d] += np.array(Y) / 255. * 3.2
def altin(t, ad, koyu='#8a5a14', orta='#e0a92e', acik='#ffe08a', doku=.1):
    u, v = t.ag(ad); t.boya(ad, gecis([(0, acik), (.35, orta), (.7, koyu), (1, orta)], v)); t.carp(ad, 1 - doku + 2 * doku * t.gur(ad, 12, 12, 4, 3))
