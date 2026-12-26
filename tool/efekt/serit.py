# Halka şeritleri (2026-12-26): y 960 mürekkep kenarlı çizgi, y 992 fırça; ikisi de 1024x32, boyuna halkanın çevresi, enine kalınlığı (Core/EfektKume.Serit).
# Atlasın geri kalanına dokunmaz, halkanın eski resimlerinin (y 640: 0, 1, 3. göz) yerini boşaltır. python3 serit.py atlas.png [cikti.png]
import sys, numpy as np
from PIL import Image
from scipy import ndimage as ndi
def adim(x, a, b): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def seritler():
    K = 8; H, W = 32 * K, 1024; v = np.abs((np.arange(H) + .5) / H * 2 - 1)[:, None] * np.ones((1, W)); cik = []
    # çizgi: dolu orta, iki yanında koyu ince kenar (renk her zeminde okunsun)
    ton = 1 - .84 * adim(v, .50, .60); al = (1 - adim(v, .80, .88)) * (1 - .42 * adim(v, .50, .62)); cik.append((ton, 1 - v * .6, al))
    # fırça: boyuna uzayan teller, kenarı hafif tırtıklı, dış kenarda aynı koyu çizgi
    r = np.random.default_rng(21); tel = ndi.gaussian_filter(r.random((H, W)), (K * .55, 70), mode=('nearest', 'wrap')); tel = (tel - tel.min()) / np.ptp(tel); kn = ndi.gaussian_filter1d(r.random(W), 9, mode='wrap'); kn = (kn - kn.min()) / np.ptp(kn)
    vv = v + .10 * (kn[None] - .5); ton = (1 - .80 * adim(vv, .56, .66)) * (.90 + .10 * tel); al = (1 - adim(vv, .80, .88)) * (1 - .45 * adim(vv, .56, .68)); cik.append((ton, .15 + .85 * (.75 * tel + .25 * (1 - v)), al))
    o = []
    for ton, es, al in cik: a = np.dstack([ton, es, np.zeros_like(ton), al]).reshape(32, K, W, 4).mean(1); a[:1, :, 3] = a[-1:, :, 3] = 0; o.append(a)
    return np.concatenate(o)
def isle(A):
    for k in (0, 1, 3): A[640:896, k * 256:k * 256 + 256] = 0
    A[960:1024] = seritler(); return A
if __name__ == '__main__':
    A = np.asarray(Image.open(sys.argv[1]).convert('RGBA')).astype(np.float32) / 255; Image.fromarray((isle(A.copy()) * 255 + .5).clip(0, 255).astype(np.uint8), 'RGBA').save(sys.argv[2] if len(sys.argv) > 2 else sys.argv[1], optimize=True)
