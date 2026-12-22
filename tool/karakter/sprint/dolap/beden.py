# Beden farkı, kafa bandı ve şapka altı (SacAg.cs'in aynısı; önizleme ve ölçüm bununla yapılır).
#   python3 beden.py yaz <npz klasörü>  → Resources/karakter/aks/s_beden.bytes
# BSB2: beden sayısı u8, PO u8, AZ u8; baş yüzeyi (atlet) i16/8192 [PO×AZ]; beden başına: ad 16 bayt, fark i16/8192 [PO×AZ], bant içi
# yarıçapı i16/8192 [AZ], bant yarı yüksekliği f32, bant kutusunun ortası 3×f32. PO 0..129,6°, AZ 0..360° (0 ön, + figürün sağı); merkez MER.
import sys, os, struct, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kitap; from kitap import MER, nrm, _K, _PM, B
BED = ['oyuncak', 'oyuncak_kadin', 'oyuncak_guclu', 'oyuncak_uzun', 'eski_kadin']; NPZ = ['atlet', 'kadin', 'guclu', 'uzun', 'eskikadin']; PO, AZ = 24, 36; Q = 8192.
YOL = os.path.join(B, '..', '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter', 'aks', 's_beden.bytes')
def yaz(npz):
    from scipy.ndimage import gaussian_filter, maximum_filter
    R = np.load(os.path.join(B, 'kafa.npy')); P0, A0 = R.shape[1:]; T = []
    for r in R:
        r = np.where(np.isnan(r), np.nanmean(r), r); r = (r + r[:, (-np.arange(A0)) % A0]) / 2
        for p in range(P0):
            if np.degrees(p * _PM / (P0 - 1)) > 84:
                for s in (1, -1):
                    for k in range(13, 27): r[p, (s * k) % A0] = min(r[p, (s * k) % A0], r[p, (s * 13) % A0] * (26 - k) / 13 + r[p, (s * 26) % A0] * (k - 13) / 13)
        T.append(r)
    kucult = lambda a: np.array([[a[min(P0 - 1, int(round(i * (P0 - 1) / (PO - 1))))][(j * A0 // AZ) % A0] for j in range(AZ)] for i in range(PO)]); i16 = lambda a: np.round(np.asarray(a) * Q).astype('<i2').tobytes()
    with open(YOL, 'wb') as f:
        f.write(b'BSB2' + struct.pack('<BBB', len(BED), PO, AZ) + i16(kucult(_K)))
        for ad, n, r in zip(BED, NPZ, T):
            d = gaussian_filter(maximum_filter(r - T[0], (3, 7), mode=('nearest', 'wrap')), (.9, 2.0), mode=('nearest', 'wrap')) + (.012 if r is not T[0] else 0)   # komşuluğun en yükseği: köşeli başlarda deri saçın içinden çıkmasın
            d *= (1 - .5 * np.clip((np.degrees(np.arange(P0) * _PM / (P0 - 1)) - 108) / 22, 0, 1))[:, None]
            v = np.load(os.path.join(npz, n + '.npz'))['oy_bant__bant|V']; a = np.degrees(np.arctan2(v[:, 0], v[:, 2])); q = np.hypot(v[:, 0], v[:, 2]); H = v[:, 1].max(); ic = []
            for j in range(AZ): m = np.abs((a - j * 360 / AZ + 180) % 360 - 180) < 9; ic.append(q[m].min() * .35 + q[m].max() * .65)
            f.write(ad.encode().ljust(16, b'\0') + i16(kucult(d)) + i16(ic) + struct.pack('<4f', H, *((v.min(0) + v.max(0)) / 2)))
_v = None
def veri():
    global _v
    if _v is None:
        b = open(YOL, 'rb').read(); n, p, a = struct.unpack_from('<BBB', b, 4); o = 7; g = lambda k: np.frombuffer(b, '<i2', k, o) / Q; S0 = g(p * a).reshape(p, a); o += 2 * p * a; _v = {'S': S0}
        for _ in range(n): ad = b[o:o + 16].rstrip(b'\0').decode(); o += 16; d = g(p * a).reshape(p, a); o += 2 * p * a; ic = g(a); o += 2 * a; H = struct.unpack_from('<f', b, o)[0]; o += 16; _v[ad] = (d, ic, H)
    return _v
def ornek(G, d):
    x = (np.arctan2(d[:, 0], d[:, 2]) / (2 * np.pi) % 1) * AZ; y = np.clip(np.arccos(np.clip(d[:, 1], -1, 1)) / _PM * (PO - 1), 0, PO - 1.001); i = np.floor(x).astype(int) % AZ; j = np.floor(y).astype(int); f = x - np.floor(x); g = y - j; k = (i + 1) % AZ
    return (G[j, i] * (1 - f) + G[j, k] * f) * (1 - g) + (G[j + 1, i] * (1 - f) + G[j + 1, k] * f) * g
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def uygula(V, ne, beden='oyuncak', bant=False, sapka=0):   # sapka 0 yok, 1 örten, 2 tepeye oturan
    V = V.copy(); D = veri(); d0, ic, H = D[beden]; w = V - MER; r = np.linalg.norm(w, axis=1); d = w / np.maximum(r, 1e-6)[:, None]
    if sapka:
        h = r - ornek(D['S'], d); k = sm(-.40, -.02, V[:, 1]) if sapka == 1 else sm(.45, .75, V[:, 1]); r = r - np.maximum(0, h - .045) * k
    if beden != 'oyuncak': r = r + ornek(d0, d)
    V = MER + d * r[:, None]
    if bant and not sapka:
        E = V[:ne]; q = np.hypot(E[:, 0], E[:, 2]); x = (np.arctan2(E[:, 0], E[:, 2]) / (2 * np.pi) % 1) * AZ; i = np.floor(x).astype(int) % AZ; f = x - np.floor(x); R = ic[i] * (1 - f) + ic[(i + 1) % AZ] * f; k = (1 - sm(H * 1.0, H + .22, np.abs(E[:, 1]))) * (1 - sm(.30, .50, q - R)); s = 1 - np.maximum(0, q - R) * k / np.maximum(q, 1e-6); V[:ne, 0] *= s; V[:ne, 2] *= s
    return V
if __name__ == '__main__': yaz(sys.argv[2]); print(os.path.getsize(YOL))
