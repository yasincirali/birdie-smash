# Forma deseni yerleşimi: maske dokusunun (2:1) hangi bölgesi formanın neresi. Unity'de aynı eşleme Editor/KarakterImport.DesenUv.
#   ön panel  u 0–.5, arka panel u .5–1 (v .17–.98): Sprint atlasının üst yarısı, .06 yukarı kaydırılmış
#   kollar    sağ u .012–.472, sol u .512–.972; v .018–.118 omuz dikişinden kol ağzına, v .124–.150 kol ağzı bandı
#   koyu biye tek nokta (.492, .10): etek içi, kol ağzı astarı.  düz renk tek nokta (.492, .03): maskot eldiveni
import numpy as np, pickle
KOL = (.5039, .0039, .0752, .0342, .018, .100); AGIZ = (.7529, .0518, .0752, .0273, .124, .026); BIYE = (.492, .10); DUZ = (.492, .03)
def yum(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def govde_u(xn, yn, vn):
    """Gövde paneli: xn, yn Sprint metresi (yn yan dikişten öne/arkaya uzaklık), vn yerleşim v'si → panel ortasından yatay yol.
    Düz izdüşümde gövdenin yanı tek piksele yığılıyordu: çevre yolu = |x| + öne arkaya gidilen yol; omuzda ağırlığı azalır."""
    a = np.abs(xn); return np.sign(xn) * (a + (.70 - .48 * yum(.62, .80, vn)) * yum(.03, .10, a) * np.maximum(.118 - np.abs(yn), 0))
def olcu(P):
    """Bedenin gövde ağından: en katsayısı (metre → Sprint metresi), yan dikişin y'si, z → atlas v doğrusu."""
    p = P['sp_tisort__forma']; uv = p['uv'].reshape(-1, 2); V = p['v'][p['t']].reshape(-1, 3); g = uv[:, 1] > .5; on = g & (uv[:, 0] < .5); x = uv[g, 0] - np.where(on[g], .25, .75)
    a, b = np.polyfit(V[g, 2], uv[g, 1], 1); return (x * V[g, 0]).sum() / (V[g, 0] ** 2).sum() / 1.05, (V[on, 1].min() + V[g & ~on, 1].max()) / 2, a, b
def desen_uv(p, ol):
    """parça (uv (T,3,2) atlas UV'si, v, t), ol = olcu(P) → yerleşim UV'si (köşe köşe; adalar atlasta zaten ayrı köşeli)."""
    uv = p['uv']; V = p['v'][p['t']]; o = np.empty_like(uv); g = uv[..., 1] > .5; h = np.floor((uv[..., 0] - .5) * 12); s = np.where(V[..., 0] > 0, .012, .512); K, YC, ZA, ZB = ol
    def govde(z, on, x, va): vn = (va - .5) * 2 + .06; o[z] = np.stack([np.where(on, .25, .75) + 1.05 * govde_u(x, (V[z][:, 1] - YC) * K, vn), vn], -1)
    if g.any(): on = uv[g][:, 0] < .5; govde(g, on, (uv[g][:, 0] - np.where(on, .25, .75)) / 1.05, uv[g][:, 1])
    for k, z in ((KOL, ~g & (h == 0)), (AGIZ, ~g & (h == 3))): o[z] = np.stack([s[z] + (uv[z][..., 0] - k[0]) / k[2] * .46, k[4] + (uv[z][..., 1] - k[1]) / k[3] * k[5]], -1)
    b = ~g & (h != 0) & (h != 3); o[b] = BIYE; f = b & fitil(p); f = f & f.all(1, keepdims=True)
    if f.any(): govde(f, V[f][:, 1] > YC, V[f][:, 0] * K, V[f][:, 2] * ZA + ZB)   # omuz dikişinin fitili altındaki desenin rengini alır, koyu yarım çizgi olarak kalmaz
    return o
def fitil(p):
    """kolluk ağındaki omuz fitili: omuz dikişi yüksekliğinde kalan koyu köşeler (kol ağzı astarı aşağıda)."""
    if p.get('ad') != 'kolluk': return np.zeros(p['uv'].shape[:2], bool)
    uv = p['uv'].reshape(-1, 2); z = p['v'][p['t']].reshape(-1, 3); x = np.abs(z[:, 0]); k = np.floor((uv[:, 0] - .5) * 12) == 0; i = uv[k, 1].argmin(); a = z[k]; vv = uv[k, 1]; bas = a[vv < vv.min() + 1e-4]; son = a[vv > vv.max() - 1e-4]
    sag = lambda q: q[q[:, 0] > 0].mean(0); A, B = sag(bas), sag(son); y = (B - A) / ((B - A) ** 2).sum(); return (((np.c_[x, z[:, 1:]] - A) @ y) < .55).reshape(p['uv'].shape[:2])
def tara(uvp, deger, W, H, hedef, dolu):
    """üçgenleri piksel ızgarasına yazar (uvp piksel, y yukarı)."""
    for t, d in zip(uvp, deger):
        x0, y0 = np.floor(t.min(0)).astype(int); x1, y1 = np.ceil(t.max(0)).astype(int); x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, W - 1), min(y1, H - 1)
        a, b, c = t; m = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if abs(m) < 1e-9 or x1 < x0 or y1 < y0: continue
        X, Y = np.meshgrid(np.arange(x0, x1 + 1) + .5, np.arange(y0, y1 + 1) + .5)
        v = ((X - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (Y - a[1])) / m; w = ((b[0] - a[0]) * (Y - a[1]) - (X - a[0]) * (b[1] - a[1])) / m; z = (v >= -1e-6) & (w >= -1e-6) & (v + w <= 1 + 1e-6)
        if z.any(): iy, ix = Y[z].astype(int), X[z].astype(int); vv, ww = v[z][:, None], w[z][:, None]; hedef[iy, ix] = d[0] * (1 - vv - ww) + d[1] * vv + d[2] * ww; dolu[iy, ix] = True
def koordinat(pkl, W, H):
    """Her piksel için bağlanma pozundaki yer (x sağ+, y ön+, z) ve bölge: 0 ön, 1 arka, 2 sağ kol, 3 sol kol, 4 sağ kol ağzı, 5 sol kol ağzı, 6 biye, 7 düz."""
    from scipy.ndimage import distance_transform_edt as edt
    d = pickle.load(open(pkl, 'rb')); P = d['P']; P['sp_kolluk__forma']['ad'] = 'kolluk'; ol = olcu(P); yer = np.zeros((H, W, 3), np.float32); dolu = np.zeros((H, W), bool)
    Y, X = np.mgrid[0:H, 0:W]; u, v = (X + .5) / W, (Y + .5) / H; kol = np.where(u < .5, 2, 3) + np.where(v < .121, 0, 2)
    bol = np.where(v > .163, np.where(u < .5, 0, 1), np.where(np.abs(u - .492) < .016, np.where(v > .065, 6, 7), kol))
    for ad in ('sp_tisort__forma', 'sp_kolluk__forma'):
        p = P[ad]; V = p['v'][p['t']]; q = desen_uv(p, ol); z = (np.abs(q[..., 0] - BIYE[0]).max(1) > 1e-4) & (~fitil(p) | (p['uv'][..., 1] > .5) | (np.floor((p['uv'][..., 0] - .5) * 12) == 0)).all(1)
        tara(q[z] * [W, H], V[z], W, H, yer, dolu)
    for b in range(6):   # ada dışı: en yakın dolu pikselden (kenar taşması)
        z = bol == b; i = edt(~(dolu & z), return_distances=False, return_indices=True); yer[z] = yer[i[0], i[1]][z]
    return yer, bol, u, v, dolu, d['B']
