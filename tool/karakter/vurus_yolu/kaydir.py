# Klipte kol zamanı kaydıysa (sprint/temas_ani.py) yol tablosunun o satırları da aynı kadar kayar: python3 kaydir.py <vurus_yolu.bytes> <çıktı> <sprint.json> <guclu.json> <uzun.json>
# Tablo kare başına (klip karesi) yazılıdır; temas karesi ve komşuları yine sıfır kalır.
import sys, struct, json, numpy as np
GIR, CIK = 11., 11.; adim = lambda x: (lambda u: u * u * u * (u * (6 * u - 15) + 10))(np.clip(x, 0, 1))
a, cik = sys.argv[1:3]; R = dict(zip(('', 'g', 'u'), (json.load(open(f)) for f in sys.argv[3:6]))); b = open(a, 'rb').read(); assert b[:4] == b'BVY1'; p = 5; o = [b[:5]]
for _ in range(b[4]):
    ad = b[p:p + 16].rstrip(b'\0').decode(); n = b[p + 16]; d = np.frombuffer(b[p + 17:p + 17 + n * 14], '<i2').reshape(n, 7).astype(float); k, _, g = ad.partition('@')
    if k in R[g] and R[g][k]['kayma_kare'] > 0:
        r = R[g][k]; t, de, N = r['kare'], r['kayma_kare'], n - 1; x = np.arange(n); tau = x - de * np.where(x < t, adim((x - t + GIR) / GIR), 1 - adim((x - t) / min(CIK, N - t))); y = np.stack([np.interp(tau, x, d[:, j]) for j in range(7)], 1) * adim((np.abs(x - t) - 1) / 2.5)[:, None]
        print(ad, n, 'kayma', de, 'temas çevresinde eski', np.abs(d[int(t) - 1:int(t) + 3]).max(1).astype(int), 'yeni', np.abs(y[int(t) - 1:int(t) + 3]).max(1).astype(int), 'en çok', int(np.abs(d).max()), int(np.abs(y).max())); d = y
    o.append(b[p:p + 17] + d.round().astype('<i2').tobytes()); p += 17 + n * 14
assert p == len(b); open(cik, 'wb').write(b''.join(o))
