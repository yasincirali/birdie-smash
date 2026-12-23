# Yüz ürünlerinin rallide çizilen sade listesi (2026-12-23, yasin: "Kasma, donma, crash. İstemiyoruz."; YuzAg.Uzak okur). Dosyanın sonuna, parça sırasıyla,
# ürünün kendi köşelerini kullanan bir üçgen listesi daha eklenir; kit.py dosyayı yeniden yazınca silinir, bu betik yeniden koşulur. Ölçü sirt/sade_denetle.py'deki
# gibidir: ürün maçtaki boyunda (metrede 420 telefon pikseli) sekiz yönden çizilir, değişen piksel ortalama %4'ü, en kötü yönde %10'u geçmeyen en seyrek liste kalır.
#   python3 sade_yuz.py [ad...]
import glob, os, struct, sys
import numpy as np
from multiprocessing import Pool
from PIL import Image
BU = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, BU + '/../../sirt'); import sade_denetle as D
A = BU + '/../../../../unity/BirdieSmash/Assets/Resources/karakter/'; PX = 420.; D.PX[0] = PX
TAM = 'boya', 'korsan', 'pirilti', 'yara_bandi', 'nefes_bandi'   # tene yapışık ince parça: köşesi eksilince tenin altında kalır
def yukle(ad):
    b = open(A + 'aks/' + ad + '.bytes', 'rb').read(); n, k = struct.unpack('<HB', b[5:8]); a = np.array(struct.unpack('<6f', b[8:32])); p = 32 + n * 19; T = []; tur = []
    v = a[:3] + (a[3:] - a[:3]) * np.frombuffer(b, '<u2', n * 3, 32).reshape(-1, 3) / 65535.; nr = np.frombuffer(b, 'i1', n * 3, 32 + n * 6).reshape(-1, 3) / 127.; uv = np.frombuffer(b, '<u2', n * 2, 32 + n * 9).reshape(-1, 2) / 65535.
    for j in range(k): c = struct.unpack('<H', b[p + 8:p + 10])[0]; tur.append(b[p]); T.append(np.frombuffer(b, '<u2', c * 3, p + 10).reshape(-1, 3).astype(int)); p += 10 + c * 6
    sac = any(x < 2 for x in tur); tx = np.ascontiguousarray(np.array(Image.open(A + 'oyuncak_dolap_sac.png').convert('RGB').resize((512, 512), Image.BOX))) if sac else np.full((512, 512, 3), 200, 'u1')
    return dict(ad=ad, b=b, son=p, tur=0, v=v, n=nr, uv=uv, T=T, t=np.concatenate(T), boy=(0, 0), tx=tx)
def sade(k, e, n): return [D.sadele(dict(k, t=q), e / PX, n * e / PX)[0] for q in k['T']]
def is_(ad):
    k = yukle(ad); C = []
    for e in (.35, .5, .7, 1, 1.4, 2, 2.8):
        for n in (.5, .75, 1.5, 3): t = sade(k, e, n); C.append((sum(map(len, t)), t))
    C.sort(key=lambda c: c[0]); ek = b''; m = len(k['t']); x = o = 0
    for c, t in C:
        if c > .8 * m or ad in TAM: break   # kazanç az: liste yazılmaz, hep tam ağ çizilir
        x, o = D.olc(k, np.concatenate(t))
        if o <= .04 and x <= .10: ek = b''.join(struct.pack('<H', len(q)) + q.astype('<u2').tobytes() for q in t); m = c; break
    open(A + 'aks/' + ad + '.bytes', 'wb').write(k['b'][:k['son']] + ek); return ad, len(k['t']), m, x, o
if __name__ == '__main__':
    ads = sys.argv[1:] or [os.path.basename(f)[:-6] for f in sorted(glob.glob(A + 'aks/*.bytes')) if open(f, 'rb').read(5) == b'BSA4\0' and not os.path.basename(f).startswith(('s_', 'cp_'))]
    with Pool() as p: R = p.map(is_, ads, 1)
    for ad, n, m, x, o in R: print(f'{ad}: {n} → {m}' + (f' · fark ort %{100 * o:.1f} en %{100 * x:.1f}' if m < n else ' · tam kalır'))
    print(len(R), 'ürün,', sum(r[1] for r in R), '→', sum(r[2] for r in R), 'üçgen')
