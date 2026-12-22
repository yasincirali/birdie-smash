# Sprint dokuları: python3 -I sprint_doku.py <BS_BaseColor.png> <eski oyuncak_govde.png> <cikti_klasor>
# govde (1024, RGBA): Sprint atlası; sol üst çeyrek (forma önü, gövdede kullanılmaz) = eski 512 atlas (eski ayakkabı çeşitleri);
#   alfa 0 = ten (sol alt çeyrek + ten hücreleri), 255 = diğer. Unity PlayerView TenliAtlas tonu alfa maskesiyle boyar.
# boya (1024, RGB gri): boyanabilir parçalar (forma, kolluk, saç, bant, bileklik, ayakkabı üstü) bu dokuyu × seçilen renk alır.
import sys, numpy as np
from PIL import Image
src, eski, out = sys.argv[1], sys.argv[2], sys.argv[3]
A = np.asarray(Image.open(src).convert('RGB')).astype(np.float32)   # 2048
N = A.shape[0]; H = N // 2; C = H / 6
def L(x): return 0.2126 * x[..., 0] + 0.7152 * x[..., 1] + 0.0722 * x[..., 2]
def hucre(r, c):
    return (slice(int(H + r * C), int(H + (r + 1) * C)), slice(int(H + c * C), int(H + (c + 1) * C)))
def med(r, c):
    y, x = hucre(r, c); b = A[y, x][20:-20, 20:-20]; return np.median(b.reshape(-1, 3), 0)
# --- govde
G = A.copy(); alfa = np.full((N, N), 255, np.uint8)
alfa[H:, :H] = 0
for rc in ((5, 5), (0, 5), (2, 5), (2, 4)):
    y, x = hucre(*rc); alfa[y, x] = 0
e = Image.open(eski).convert('RGB').resize((H, H), Image.NEAREST)
G[:H, :H] = np.asarray(e).astype(np.float32)
alfa[:H, :H] = 255
gov = Image.fromarray(np.clip(G, 0, 255).astype(np.uint8), 'RGB').resize((1024, 1024), Image.LANCZOS).convert('RGBA')
# maske keskin kalsın: alfa ayrı en yakın komşuyla
gov.convert('RGB').save(out + '/oyuncak_govde.png')   # ten maskesi kodda (PlayerView.SprintTen): sol alt çeyrek + ten hücreleri
# --- boya (gri)
Lm = L(A); B = np.clip(Lm / 255.0, 0, 1)            # varsayılan: mutlak parlaklık
def norm(bolge, ref_L, taban):
    return np.clip(taban * Lm[bolge] / ref_L, 0, 1)
# forma (üst yarı): taban kırmızı = ön yüzün göğüs bölgesi medyanı
gogus = A[int(.18 * N):int(.30 * N), int(.08 * N):int(.20 * N)]
refF = float(np.median(L(gogus)))
B[:H, :] = norm((slice(0, H), slice(0, N)), refF, .8)
y, x = hucre(5, 0); B[y, x] = norm((y, x), refF, .8)   # kolluk kırmızısı formayla aynı tabandan
grup = {  # (referans hücre, taban, üyeler)
    'sac': ((2, 3), .6, [(2, 1), (2, 2), (2, 3)]),
    'bant': ((3, 4), .8, [(3, 4), (3, 5), (2, 0)]),
    'ayk': ((4, 2), .8, [(3, 0), (3, 1), (4, 1), (4, 2)]),
    'sort': ((4, 0), .8, [(4, 0)]),
}
for ad, (ref, taban, uye) in grup.items():
    rl = float(L(med(*ref)))
    for rc in uye:
        y, x = hucre(*rc); B[y, x] = norm((y, x), rl, taban)
for rc in ((5, 2), (5, 3)):   # koyu biye: her renkte koyu kalır
    y, x = hucre(*rc); B[y, x] = np.clip(.22 * Lm[y, x] / float(L(med(*rc))), 0, 1)
g = (B * 255).astype(np.uint8)
Image.fromarray(np.dstack([g, g, g]), 'RGB').resize((1024, 1024), Image.LANCZOS).save(out + '/oyuncak_boya.png')
ten = med(5, 5).astype(int); print('TEN', tuple(ten), 'refForma', refF)
print('VARSAYILAN', {ad: tuple(int(v) for v in med(*ref)) for ad, (ref, t, u) in grup.items()}, 'forma', tuple(int(v) for v in np.median(gogus.reshape(-1, 3), 0)))
