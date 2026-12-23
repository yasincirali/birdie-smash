# Yüz ürünlerinin (bıyık, sakal, gözlük; YuzAg) tam listesinden dışarıdan hiç görünmeyen üçgenleri atar (2026-12-23, yasin: "Kasma, donma, crash. İstemiyoruz.").
# Noel sakalının 8120 üçgeninin 1179'u tutamların içinde kalıyordu; sayı tekrarında iki oyuncuda birden çiziliyordu. Görünüş değişmez: 480 bakışta, maçtaki boyun
# dört katında görünmeyen gider. Mimik parçaları ayrı ayrı oynatır (kat baytı: üst dudak, alt dudak, kaş…): bir parça yalnız kendi katının arkasında kalıyorsa
# gizli sayılır, ağız açılınca delik görünmez. Beden de değiştirir: maskotun geniş yüzünde tutamlar aralanır, bu yüzden her bedenin yüzünde ve her mimikte
# ayrı bakılır (ilk hâli yalnız Sprint'e bakıyordu: robot vizörü Tüycük, robot ve hamamböceğinde önden deliniyordu). Cam ve soluk boya kimseyi gizlemez, kendisi de kalır. kit.py dosyayı yeniden yazarsa yeniden koşulur.
#   python3 arit_yuz.py [ad...]   (on bir beden, dört bedende on iki mimik: 26 ürün dört çekirdekte ~15 dk)
import glob, os, struct, sys
import numpy as np
from multiprocessing import Pool
BU = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, BU + '/../../sirt'); import sade_denetle as D; sys.path.insert(0, BU); import alan
A = BU + '/../../../../unity/BirdieSmash/Assets/Resources/karakter/aks/'; PX = 420.   # yüzün maçtaki boyu: metrede telefon pikseli
MIM = ['gulumse', 'agiz_ac', 'bagir', 'sasir', 'dudak_buk', 'dis_sik', 'yanak_sis', 'kas_cat', 'kas_kalk_sol+kas_kalk_sag', 'kas_uzgun', 'bagir+kas_cat', 'kirp_sol+kirp_sag']
def pozlar(b, n, v, k):   # dosyadaki köşelerin her bedende ve mimikte yeri, bakış sayısıyla
    q = 32 + n * 14; g = np.frombuffer(b, 'u1', n, q) / 255.; o = np.frombuffer(b, '<u2', n * 2, q + n).reshape(-1, 2) / 65535.; alan.azy = lambda O: O; O = (-180 + 360 * o[:, 0], .60 + .36 * o[:, 1])
    for y in alan.NOKTA:
        for m in [None] + (MIM if y in alan.MIMIK_BOY else []): yield alan.uygula((v, None, None, k, g, O), y, m), m is None
def arit(ad):
    b = open(A + ad + '.bytes', 'rb').read(); n, a = struct.unpack('<HB', b[5:8]); s = np.frombuffer(b, '<f4', 6, 8).astype(float); kat = np.frombuffer(b, 'u1', n, 32 + n * 13); p = 32 + n * 19; M = []; T = []
    v = s[:3] + (s[3:] - s[:3]) * np.frombuffer(b, '<u2', n * 3, 32).reshape(-1, 3) / 65535.; nr = np.frombuffer(b, 'i1', n * 3, 32 + n * 6).reshape(-1, 3) / 127.
    for j in range(a): c = struct.unpack('<H', b[p + 8:p + 10])[0]; M.append(b[p:p + 8]); T.append(np.frombuffer(b, '<u2', c * 3, p + 10).reshape(-1, 3).astype(int)); p += 10 + c * 6
    k = dict(ad=ad, tur=0, v=v, n=nr, uv=np.zeros((n, 2)), tx=np.zeros((512, 512, 3), 'u1'), boy=(0, 0), t=np.concatenate(T)); t = k['t']; dolu = np.concatenate([np.full(len(q), m[4] == 255) for m, q in zip(M, T)])
    kk = kat[t]; tek = dolu & (kk == kk[:, :1]).all(1); g = ~tek; bak = list(D.yonler(300)) + list(D.yonler(180, 1.)); D.yon(k)
    for w, sakin in pozlar(b, n, v, kat):
        k['v'] = w
        for c in np.unique(kk[tek][:, 0]): i = np.where(tek & (kk[:, 0] == c))[0]; g[i] |= D.gorunur(k, t[i], PX * 4, bak if sakin else bak[::4])
    o = b[:32 + n * 19]; i = 0
    for m, q in zip(M, T): y = q[g[i:i + len(q)]]; i += len(q); o += m + struct.pack('<H', len(y)) + y.astype('<u2').tobytes()
    open(A + ad + '.bytes', 'wb').write(o + b[p:]); return ad, len(t), int(g.sum())
if __name__ == '__main__':
    ads = sys.argv[1:] or [os.path.basename(f)[:-6] for f in sorted(glob.glob(A + '*.bytes')) if open(f, 'rb').read(5) == b'BSA4\0' and not os.path.basename(f).startswith(('s_', 'cp_'))]
    with Pool() as p: R = p.map(arit, ads, 1)
    for ad, n, m in R: print(f'{ad}: {n} → {m}')
    print(len(R), 'ürün,', sum(r[1] for r in R), '→', sum(r[2] for r in R), 'üçgen')
