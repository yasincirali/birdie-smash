# Tip atlası: python3 -I tip_atlas.py <oyuncak_govde.png> <eski oyuncak_TIP_govde.png (512)> <cikti.png>
# Sprint yerleşimi (1024): sağ üst ve sağ alt Sprint'ten, sol üst çeyrek tipin eski atlası, ten bölgeleri tipin teni (oran korunur), (2,4) hücresi dudak (201,151,126: agiz_insan.py'nin dudak halkası, tenin biraz koyusu; Unity ten rengiyle orantılı boyar).
# Göz ve kaş hücreleri (goz_insan.py, sağ alt çeyrek): (0,0) iris kenarı, (0,1) iris, (0,2) iris hilali, (0,4) iris içi, (1,2) kaş; goz_insan.py yazar.
import sys, numpy as np
from PIL import Image
sp, es, out = sys.argv[1:4]; a = np.array(Image.open(sp).convert('RGB')).astype(float); H, W = a.shape[:2]; e = Image.open(es).convert('RGB').resize((W // 2, H // 2), Image.NEAREST); k = np.array([221, 179, 151.]) / np.array([215, 138, 91.])
# eski dört ayakkabının hücreleri Sprint atlasının sol üstünde: tipin atlasında aynı yerde aynı renkler var mı diye bakılmaz, boş kalan yere tipinki gelir
sol = a[:H // 2, :W // 2].copy(); a[:H // 2, :W // 2] = np.array(e); C = W // 2 / 6
def hucre(r, s): return slice(int(H // 2 + r * C), int(H // 2 + (r + 1) * C)), slice(int(W // 2 + s * C), int(W // 2 + (s + 1) * C))
a[H // 2:, :W // 2] *= k
for r, s in ((5, 5), (0, 5), (2, 5), (2, 4)): y, x = hucre(r, s); a[y, x] = a[y, x] * k if (r, s) != (2, 4) else np.array([201, 151, 126.])
y, x = hucre(5, 5); a[y, x] = np.array([221, 179, 151.])
Image.fromarray(np.clip(a.round(), 0, 255).astype(np.uint8)).save(out, optimize=True); print('atlas', out)
# ekipman ayakkabıları sol üst çeyrekte Sprint'in eski atlas hücrelerini okur: aynı hücre tipin atlasında aynı renk olmalı
f = np.abs(np.array(e).astype(int) - sol.astype(int)).max(-1)[32::64, 32::64]; print('hucre farki (satir,sutun)', [(int(i), int(j), np.array(e)[32 + 64 * i, 32 + 64 * j].tolist(), sol[32 + 64 * i, 32 + 64 * j].astype(int).tolist()) for i, j in zip(*np.nonzero(f > 6))])
