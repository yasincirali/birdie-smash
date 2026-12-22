# Dolap karolarının önden küçük forma resimleri: python3 -I onizleme.py <oyuncak.pkl> <maske klasörü> <forma_onizleme.bytes>
# PNG şerit, 12 × (96 × 68); r baskı, g vurgu, b ton (gölgesiyle), a siluet. Sıra Game/Desen.SIRA ile aynı.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import io, pickle, numpy as np
from PIL import Image
from yerlesim import desen_uv, olcu
SIRA = ['duz', 'k_hafif', 'k_nefes', 'k_esnek', 'gogus', 'yan_serit', 'cift_serit', 'omuz', 'degrade', 'v_kusak', 'amblem', 'kazak']; N, NH = 96, 68; S = 5; KAR = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../unity/BirdieSmash/Assets/Resources/karakter/')
def ciz(P, W=N * S):
    """önden z-tamponu: piksel başına (parça, uv0, yerleşim uv, ışık)"""
    ol = olcu(P); L = []
    for ad in ('sp_tisort__forma', 'sp_kolluk__forma', 'oy_govde__govde'):
        p = dict(P[ad], ad='kolluk' if 'kolluk' in ad else ''); V = p['v'][p['t']]; uv = p['uv']; q = desen_uv(p, ol) if '__forma' in ad else np.full_like(uv, -1); z = np.ones(len(V), bool)
        if ad.startswith('oy_'): c = uv.mean(1); z = (np.floor((c[:, 0] - .5) * 12) == 2) & (c[:, 1] < 1 / 12) & (V.mean(1)[:, 2] > .55) & (np.abs(V[..., 0]).max(1) < .1)
        L.append((V[z], p['n'][z], uv[z], q[z], np.full(z.sum(), len(L))))
    V, n, uv, q, k = [np.concatenate(a) for a in zip(*L)]; xy = V[..., [0, 2]] * [-1, 1]; mn, mx = xy.reshape(-1, 2).min(0), xy.reshape(-1, 2).max(0); o = W * .94 / (mx - mn).max(); xy = (xy - (mn + mx) / 2) * o + W / 2
    der = np.full((W, W), -9.); A = np.zeros((W, W, 8), np.float32)
    for t in range(len(V)):
        a, b, c = xy[t]; m = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if abs(m) < 1e-9: continue
        x0, y0 = np.floor(xy[t].min(0)).astype(int); x1, y1 = np.ceil(xy[t].max(0)).astype(int); X, Y = np.meshgrid(np.arange(max(x0, 0), min(x1, W - 1) + 1) + .5, np.arange(max(y0, 0), min(y1, W - 1) + 1) + .5)
        v = ((X - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (Y - a[1])) / m; w = ((b[0] - a[0]) * (Y - a[1]) - (X - a[0]) * (b[1] - a[1])) / m; z = (v >= -1e-6) & (w >= -1e-6) & (v + w <= 1 + 1e-6)
        if not z.any(): continue
        iy, ix, v, w = Y[z].astype(int), X[z].astype(int), v[z][:, None], w[z][:, None]; kar = lambda q: q[0] * (1 - v - w) + q[1] * v + q[2] * w; d = kar(V[t][:, 1:2])[:, 0]; g = d > der[iy, ix]
        nn = kar(n[t]); nn /= np.linalg.norm(nn, axis=1, keepdims=True) + 1e-9; isik = np.where(nn[:, 1] > 0, .70 + .42 * np.clip(nn @ np.array([-.30, .72, .62]), 0, 1), .42)
        der[iy[g], ix[g]] = d[g]; A[iy[g], ix[g]] = np.c_[kar(uv[t]), kar(q[t]), isik, np.full(len(d), k[t]), np.ones(len(d)), d][g]
    return A
def orn(im, u, v): h, w = im.shape[:2]; return im[np.clip((v * h).astype(int), 0, h - 1), np.clip((u * w).astype(int), 0, w - 1)]
if __name__ == '__main__':
    P = pickle.load(open(sys.argv[1], 'rb'))['P']; A = ciz(P); ac = lambda y, m=None: np.asarray(Image.open(y) if m is None else Image.open(y).convert(m)).astype(np.float32)[::-1] / 255; out = np.zeros((NH, N * len(SIRA), 4))
    for i, d in enumerate(SIRA):
        if d == 'duz':
            b = orn(ac(KAR + 'oyuncak_boya.png', 'L'), A[..., 0], A[..., 1]); bs = ac(KAR + 'oyuncak_baski.png', 'RGBA')[..., 3]; m = np.zeros(A.shape[:2] + (3,), np.float32); m[..., 2] = b / 1.12; m[..., 0] = orn(bs, A[..., 0], np.clip((A[..., 1] - .5) * 2, 0, 1)) * (A[..., 1] > .5) * (A[..., 5] == 0)
            m[..., 2] = np.where(m[..., 0] > .5, .86, m[..., 2])
        else: m = orn(ac(os.path.join(sys.argv[2], 'forma_%s.png' % d), 'RGB'), A[..., 2], A[..., 3]).copy()
        y = A[..., 5] == 2; m[y] = [0, 0, .13]; m[..., 2] *= A[..., 4]; m = np.clip(m, 0, 1); a = A[..., 6:7]; t = np.concatenate([m * a, a], -1).reshape(N, S, N, S, 4).mean((1, 3)); t[..., :3] /= np.maximum(t[..., 3:], 1e-3); out[:, i * N:(i + 1) * N] = t[(N - NH) // 2:(N + NH) // 2]
    b = io.BytesIO(); Image.fromarray((np.clip(out, 0, 1) * 255 + .5).astype('uint8')[::-1]).save(b, 'PNG', optimize=True); open(sys.argv[3], 'wb').write(b.getvalue()); print(len(b.getvalue()), 'bayt')
