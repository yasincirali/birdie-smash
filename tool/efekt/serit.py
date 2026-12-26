# Halkaların ön çizgisi (2026-12-26): y 960'ta 1024x32 beyaz şerit, ortası dolu, iki kenarı yumuşak (Core/EfektKume.Serit; ortası düz dolgu için de okunur).
# Atlasın geri kalanına dokunmaz, halkanın eski resimlerinin (y 640: 0, 1, 3. göz) yerini boşaltır. python3 serit.py atlas.png [cikti.png]
import sys, numpy as np
from PIL import Image
def seritler():
    v = np.abs((np.arange(32) + .5) / 32 * 2 - 1); t = np.clip((v - .50) / .42, 0, 1); al = 1 - t * t * (3 - 2 * t); a = np.zeros((64, 1024, 4)); a[:, :, 0] = 1; a[:, :, 1] = 1; a[:32, :, 3] = al[:, None]; a[0, :, 3] = a[31, :, 3] = 0; return a
def isle(A):
    for k in (0, 1, 3): A[640:896, k * 256:k * 256 + 256] = 0
    A[960:1024] = seritler(); return A
if __name__ == '__main__':
    A = np.asarray(Image.open(sys.argv[1]).convert('RGBA')).astype(np.float32) / 255; Image.fromarray((isle(A.copy()) * 255 + .5).clip(0, 255).astype(np.uint8), 'RGBA').save(sys.argv[2] if len(sys.argv) > 2 else sys.argv[1], optimize=True)
