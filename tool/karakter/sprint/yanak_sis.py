# Güçlü ve Uzun'da yanak şişirme anahtarını yuvarlar (2026-12-24): python3 -I yanak_sis.py <giriş.fbx> <guclu|uzun> <çıktı.fbx> <rapor.json>
# agiz_insan.py'deki 'sis' alanı sabit yönde (yana .8, öne .6) ve geniş bir Gauss'tu: yüzün yanını düz bir duvar gibi dışarı itiyor,
# çene köşesinde sert bir kırık bırakıyordu; göz çevresi sönümü (goz_insan) üst kenarını da kesiyordu. Oyunda şişen yanak köşeli
# görünüyordu (r890). Burada yanak elmasında ortalanan, kenarında sıfıra inen yuvarlak bir tümsek deri normali ve öne doğru şişer;
# dudaklar ve ağız içi eski anahtarın büzülmesini korur; sonra geçiş birkaç komşu ortalamasıyla yumuşatılır. Dosya Blender'dan geçmez:
# yalnız 'yanak_sis' şekil anahtarının köşe farkları yazılır (Unity anahtar normallerini içe almıyor: importBlendShapeNormals None).
import sys, os, json, numpy as np, scipy.sparse as sp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from bogaz import oku, yaz, dizi, dizi_yaz, ozler, bir
# ağız ölçüsü agiz_insan.py raporundan (olcu: W yarım ağız eni ·1,06, ZC dudak hattı, YF dudak önü); göz merkezi ve yarıçapı goz_insan'dan
TIP = {'guclu': dict(W=.019013, ZC=.730465, YF=.146759, GOZ=(.0367, .1009, .8108, .02229)),
       'uzun': dict(W=.024418, ZC=.850787, YF=.173972, GOZ=(.0434, .1224, .9497, .02766))}
GENLIK, YUMUSAT = .02, 6
def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def ucgenler(p):
    T, s = [], []
    for i in p.tolist():
        s.append(i if i >= 0 else ~i)
        if i < 0: T += [(s[0], s[k], s[k + 1]) for k in range(1, len(s) - 1)]; s = []
    return np.array(T)
if __name__ == '__main__':
    src, tip, out, rap = sys.argv[1:5]; t = TIP[tip]; W, ZC, YF = t['W'], t['ZC'], t['YF']; L, bas, son, H = oku(open(src, 'rb').read())
    O = next(d for d in L if d.ad == b'Objects').cocuk
    g = next(d for d in O if d.ad == b'Geometry' and ozler(d)[1].startswith(b'oy_govde__govde')); V = dizi(bir(g, b'Vertices')).reshape(-1, 3).astype(float)
    T = ucgenler(dizi(bir(g, b'PolygonVertexIndex'))); n = len(V)
    Fn = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros_like(V)
    for k in range(3): np.add.at(N, T[:, k], Fn)
    N /= np.linalg.norm(N, axis=1)[:, None] + 1e-20
    s_ = next(d for d in O if d.ad == b'Geometry' and ozler(d)[1].split(b'\0')[0] == b'yanak_sis')
    I = dizi(bir(s_, b'Indexes')); D = np.zeros((n, 3)); D[I] = dizi(bir(s_, b'Vertices')).reshape(-1, 3)
    x, y, z = V.T
    # dudak bölgesi (ağız merkezinden elips uzaklığı): eski anahtar kalır
    rm = np.sqrt(x ** 2 + (1.5 * (z - ZC)) ** 2); yanak = ss(1.05 * W, 1.9 * W, rm) * ss(YF - .11, YF - .06, y)
    F = np.zeros((n, 3))
    for sg in (-1, 1):
        cx, cz = 2.35 * W * sg, ZC + .6 * W
        r2 = ((x - cx) / (2.0 * W)) ** 2 + ((z - cz) / (1.75 * W)) ** 2
        w = np.clip(1 - r2, 0, None) ** 2 * (np.sign(x) == sg) * ss(-.15, .4, N[:, 1])
        yon = N + np.array([.45 * sg, .9, 0]); yon /= np.linalg.norm(yon, axis=1)[:, None]
        F += yon * (GENLIK * w)[:, None]
    gx, gy, gz, gr = t['GOZ']; sonum = np.ones(n)
    for sg in (-1, 1):
        dd = np.linalg.norm(V - np.array([gx * sg, gy, gz]), axis=1) / gr; q = np.clip((dd - 1.35) / .75, 0, 1); sonum = np.minimum(sonum, q * q * (3 - 2 * q))
    Dn = D * (1 - yanak)[:, None] + F * (yanak * sonum)[:, None]
    # yumuşatma: dudak ve ağız içi sabit, yalnız yanak bölgesinde komşu ortalaması
    E = np.r_[T[:, [0, 1]], T[:, [1, 2]], T[:, [2, 0]]]; A = sp.coo_matrix((np.ones(len(E)), (E[:, 0], E[:, 1])), (n, n)); A = ((A + A.T) > 0).astype(float).tocsr()
    deg = np.asarray(A.sum(1)).ravel(); serbest = (yanak > .05) & (np.linalg.norm(Dn, axis=1) + np.linalg.norm(F, axis=1) > 0)
    serbest = serbest | ((A @ serbest.astype(float)) > 0) & (yanak > .05)
    for _ in range(YUMUSAT):
        ort = (A @ Dn) / np.maximum(deg, 1)[:, None]; Dn[serbest] = .5 * Dn[serbest] + .5 * ort[serbest]
    Dn[np.abs(Dn).max(1) < 2e-7] = 0; yi = np.nonzero(np.abs(Dn).max(1) > 0)[0]
    dizi_yaz(bir(s_, b'Indexes'), yi); dizi_yaz(bir(s_, b'Vertices'), Dn[yi].ravel()); dizi_yaz(bir(s_, b'Normals'), np.zeros(len(yi) * 3))
    R = dict(once_kose=int(len(I)), sonra_kose=int(len(yi)), once_mm=round(float(np.linalg.norm(D, axis=1).max()) * 1000, 1), sonra_mm=round(float(np.linalg.norm(Dn, axis=1).max()) * 1000, 1))
    if out != '-': open(out, 'wb').write(yaz(L, bas, son, H))
    json.dump(R, open(rap, 'w'), ensure_ascii=False); print(R)
