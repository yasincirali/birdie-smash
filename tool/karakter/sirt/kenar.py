# Hasır ve Sombrero'nun (eski BSA1 ağları) geniş kenarı (2026-12-23): baş üstü ve başın çevresinden vuruşta raket kenarın içinden geçiyordu.
# Kenar daralır; raket tarafı (figürün sağı, +x) biraz daha kısa ve kalkıktır. Bir kez uygulanır (yarıçap eşiği ikinci koşuyu durdurur).
#   python3 kenar.py
import sys, os, struct, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); AKS = os.path.join(B, '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter', 'aks'); sm = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
def kenar(ad, r0, sol, sag, kalk, esik):
    y = os.path.join(AKS, ad + '.bytes'); b = bytearray(open(y, 'rb').read()); assert b[:4] == b'BSA1'; n = struct.unpack_from('<H', b, 5)[0]; d = np.frombuffer(bytes(b[7:7 + n * 24]), '<f4').reshape(-1, 6).copy(); r = np.hypot(d[:, 0], d[:, 2])
    if r.max() < esik: return ad, 'zaten dar', round(float(r.max()), 2)
    k = sm(.05, .9, d[:, 0] / np.maximum(r, 1e-6)); R1 = sol + (sag - sol) * k; f = np.clip((r - r0) / (r.max() - r0), 0, 1); r2 = np.where(r > r0, r0 + (R1 - r0) * f, r); d[:, [0, 2]] *= (r2 / np.maximum(r, 1e-6))[:, None]; d[:, 1] += kalk * k * f ** 1.5
    b[7:7 + n * 24] = d.astype('<f4').tobytes(); open(y, 'wb').write(b); return ad, round(float(r.max()), 2), round(float(np.hypot(d[:, 0], d[:, 2]).max()), 2)
if __name__ == '__main__': print(kenar('hasir', .95, 1.66, 1.42, .16, 1.9)); print(kenar('sombrero', 1.05, 1.80, 1.52, .20, 2.1))
