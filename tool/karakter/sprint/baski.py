# Forma baskısı: python3 -I baski.py <BS_BaseColor.png> <cikti_klasor>  → oyuncak_baski.png (1024×512, beyaz + alfa)
# Boya yolu gri × takım rengi olduğu için GLB formasındaki krem amblem ve sırt çizgileri takım renginin biraz açığına dönüyor, okunmuyordu.
# Bu doku yalnız o üç parçayı (göğüs amblemi, göğüs çizgisi, sırt çift çizgi) taşır; Unity formanın üstüne ikinci malzeme olarak
# (Standard cutout, aynı ağ) çizer, takım rengi değişse de baskı beyaz kalır. Alfa uzaklık alanıdır: küçük mip'te kenar temiz.
import sys, numpy as np
from PIL import Image
from scipy.ndimage import distance_transform_edt as edt, gaussian_filter, label
A = np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(float)[:1024]; A = gaussian_filter(A, (1.2, 1.2, 0))
m = (A[..., 1] > 165) & (A[..., 0] > 200); L, n = label(m); b = np.bincount(L.ravel()); b[0] = 0
Y, X = np.indices(m.shape); tut = np.zeros_like(m); ad = []
for i in np.where(b > 500)[0]:
    k = L == i; w, h = X[k].max() - X[k].min(), Y[k].max() - Y[k].min()
    if b[i] / max(1, w * h) < .2: continue   # ince dikiş çizgisi değil
    tut |= k; ad.append((int(b[i]), int(X[k].min()), int(Y[k].min()), int(w), int(h)))
a = np.clip(.5 + (edt(tut) - edt(~tut)) / 12, 0, 1); a8 = Image.fromarray((a * 255 + .5).astype(np.uint8)).resize((1024, 512), Image.BOX)
s = Image.new('RGBA', (1024, 512), (255, 255, 255, 0)); s.putalpha(a8); s.save(sys.argv[2] + '/oyuncak_baski.png', optimize=True); print('BASKI', ad)
