# Tüy top kalkanı: oyulmuş mine gövde, perçinli altın çember dilimi, deri mantar; tüyler gölge düşürür. python3 tuy.py && python3 kalkan.py
# → kalkan_n.png, kalkan_ao.png, kalkan_renk.png (512); sonra sirt/disa.py kol.tuy_kalkan
import sys, os, numpy as np
B0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B0, os.path.join(B0, '..', 'sirt')]
from bl import *; from kalip import *; import kol
from PIL import Image; from scipy.ndimage import gaussian_filter
B0 = os.path.dirname(os.path.abspath(__file__)); h = lambda r: .115 - .30 * r ** 2
def kare(R, K): i, j = np.meshgrid(np.arange(R - 1), np.arange(K - 1), indexing='ij'); a = i * K + j; return np.stack([a, a + 1, a + K + 1, a + K], -1).reshape(-1, 4)
def yuzey_ag(ad, X, C, dis):   # ızgara → yüksek ağ; dis: dışarı bakan yön örneği (nokta başına)
    V = X.reshape(-1, 3); F = kare(*X.shape[:2]); n = np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 3]] - V[F[:, 0]]); F = F if (n * np.broadcast_to(dis, X.shape).reshape(-1, 3)[F[:, 0]]).sum() > 0 else F[:, ::-1]; return agyap(ad, V, F, renk=np.clip(C.reshape(-1, 3), 0, 1))
def govde():
    a, r = np.meshgrid(np.linspace(0, 2 * np.pi, 900), np.r_[np.linspace(1e-4, .47, 210), np.linspace(.472, .50, 14)]); x, y = np.sin(a) * r, np.cos(a) * r; f = np.arctan2(x, y + .36); s = np.sin(f * 15); isin = sm(-.12, .12, s); oy = sm(.16, .0, abs(s)); m = sm(.10, .20, np.hypot(x, y + .36)) * sm(.418, .408, r)
    H = .010 * isin * m - .007 * oy * m; hal = sm(.010, .004, abs(r - .428)); H = H + .012 * np.sqrt(np.clip(1 - ((r - .428) / .0105) ** 2, 0, 1)); n = np.stack([.6 * r * np.sin(a), .6 * r * np.cos(a), np.ones_like(r)], -1); n = nr(n)
    c = kar(kar(hx('#1f52d0'), hx('#4c8cff'), isin * m), hx('#0e2a78'), .75 * oy * m); c = c * (1.12 - .38 * (r / .5) ** 2)[..., None]; c = kar(c, hx('#f2bf45'), hal); return yuzey_ag('govde', np.stack([x, y, h(r)], -1) + n * H[..., None], c, [0, 0, 1])
def dilim():   # 45° çember dilimi: iki yivli, ortasında kabara perçin, dövme izleri
    a, q = np.meshgrid(np.linspace(-.02, 1.02, 260) * np.pi / 4, np.linspace(0, 2 * np.pi, 220)); u = a * 4 / np.pi; k = np.minimum(q, 2 * np.pi - q); r = np.random.default_rng(3); dov = gaussian_filter(r.standard_normal(a.shape), 9, mode='wrap') * 9; dov[:, :20] *= np.linspace(0, 1, 20); dov[:, -20:] *= np.linspace(1, 0, 20)
    yv = sum(sm(.10, .0, abs(q - c)) for c in (1.02, 2 * np.pi - 1.02)); d = np.hypot((u - .5) * .39, np.where(q < np.pi, q, q - 2 * np.pi) * .040); per = np.sqrt(np.clip(1 - (d / .026) ** 2, 0, 1)); cev = sm(.036, .029, d) * (d >= .026); K = .0010 * dov - .0050 * yv + .021 * per - .003 * cev
    c = kar(hx('#e3a92c'), hx('#8a5412'), np.clip(yv + .8 * cev, 0, 1) * .8); c = c * (1 + .05 * dov)[..., None]; c = kar(c, hx('#ffd976'), .75 * per); c = c * (.86 + .22 * np.cos(q))[..., None]; X = kol.cember(a, q, 1., K); o = np.stack([np.sin(a) * .497, np.cos(a) * .497, np.full_like(a, h(.5) - .012)], -1); return yuzey_ag('dilim', X, c, X - o)
def mantar(p):   # deri kaplı mantar: ince gözenek, dikiş izi
    c = p['V'].mean(0); c = np.array([0, -.215, h(.2) + .042]); a, q = np.meshgrid(np.linspace(0, 2 * np.pi, 320), np.linspace(1e-3, np.pi - 1e-3, 200)); d = np.stack([np.sin(q) * np.sin(a), np.cos(q), np.sin(q) * np.cos(a)], -1); r = np.random.default_rng(8); g = gaussian_filter(r.standard_normal(a.shape), 2.2, mode='wrap') * 5; gz = np.clip(-g, 0, 2); yiv = sm(.030, .0, abs(d[..., 1] + .30)); K = -.0016 * gz - .004 * yiv
    C = kar(hx('#fff6e6'), hx('#d9c6a4'), np.clip(.30 * gz + .7 * yiv + .35 * sm(.2, -1, d[..., 1]), 0, 1)); return yuzey_ag('mantar', c + d * (np.array([.132, .122, .080]) + K[..., None]), C, d)
def yap():
    s = kol.tuy_kalkan(ham=True); sifirla(); f = Firin(1024, .10); hi = {'on': [govde()], 'altin': [dilim()]}; G_ = [agyap('g%d' % i, p['V'], p['T'], renk=np.ones((len(p['V']), 3))) for i, (ad, p) in enumerate(zip(s.ad, s.p)) if ad in ('tuy', 'ip', 'mantar', 'bant')]; hi['mantar'] = [mantar(s.p[s.ad.index('mantar')])]
    import bl; eski = bl.Firin.pisir
    for ad in ('on', 'altin', 'mantar', 'ark', 'bant'):
        p = s.p[s.ad.index(ad)]; T = p['T']; V = p['V']; ar = np.linalg.norm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]), axis=1); lo = agyap('L_' + ad, V, T[ar > 1e-9], normal(V, T), p['U']); H = hi.get(ad) or [agyap('H_' + ad, V, T, normal(V, T), renk=np.ones((len(V), 3)))]
        for o in bpy.context.scene.collection.objects: o.hide_render = False
        malzeme(lo, f.n); kapat = [o for o in bpy.context.scene.collection.objects if o.name.startswith('L_') and o is not lo or (ad == 'mantar' and o.name.startswith('g')) or (ad == 'altin' and o not in H and o is not lo)]; [setattr(o, 'hide_render', True) for o in kapat]; d = {'altin': .030, 'on': .022, 'mantar': .010}.get(ad, .006)
        pisir('NORMAL', lo, H, f.n, d, d * 2, 4); pisir('AO', lo, H, f.a, d, d * 2, 64); [renkli(o, 'renk') for o in H]; pisir('EMIT', lo, H, f.r, d, d * 2, 4); print(ad, len(T), flush=True)
    n, a, r = f.al(); y = lambda A, ad: Image.fromarray(np.round(np.clip(A, 0, 1) * 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS).save(os.path.join(B0, ad), optimize=True); y(n, 'kalkan_n.png'); y(a, 'kalkan_ao.png'); y(r, 'kalkan_renk.png')
if __name__ == '__main__': yap()
