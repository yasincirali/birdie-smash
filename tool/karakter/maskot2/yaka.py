# Maskotların boynu ile tişört yakası arasındaki boşluk (2026-12-24). Boyun ince kalınca yakanın arka içi boynun iki yanından görünür.
#   python3 yaka.py olc <ad,ad> [klip,klip|hepsi]     : yakanın iç kenarı ile boyun yüzeyi arası (mm), klip klip en kötüsü. DOLU=0 eski boyunlu FBX için
#   python3 yaka.py ciz <ad> <çıktı.jpg>              : ön, iki 3/4, yan, arka; baş dönük ve smaç
# KAR=<klasör> eski FBX'i ölçmek için.
import os; os.environ['OMP_NUM_THREADS'] = '1'
import sys, collections; from multiprocessing import Pool
B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(B, '..', 'sirt')]
import beden
if os.environ.get('KAR'): beden.KAR = os.environ['KAR'].rstrip('/') + '/'
from onizle import *; import onizle; onizle.KAR = beden.KAR
from scipy.spatial import cKDTree
OLCEK = 1.
def don(m, f, yaw, pit=0):   # baş dönük: bakış çevrimi boyunda yarı, başta tam (oyundaki bakış gibi)
    a, b = np.radians(yaw), np.radians(pit); Q = {}
    for ad, k in (('neck_01', .4), ('head', 1.)):
        y = np.array([[np.cos(a * k), 0, np.sin(a * k)], [0, 1, 0], [-np.sin(a * k), 0, np.cos(a * k)]]); x = np.array([[1, 0, 0], [0, np.cos(b * k), -np.sin(b * k)], [0, np.sin(b * k), np.cos(b * k)]]); p = kemik(m, 'neck_01', f)[:3, 3]; M = np.eye(4); M[:3, :3] = y @ x; M[:3, 3] = p - M[:3, :3] @ p; Q[ad] = M
    return Q
def goz(m, f, aci, el, uz):
    h = kemik(m, 'neck_01', f)[:3, 3] + [0, .02, 0]; a, e = np.radians(aci), np.radians(el); return h + np.array([np.sin(a) * np.cos(e), np.sin(e), -np.cos(a) * np.cos(e)]) * uz, h
def bir(a):   # yakanın iç kenarından boyunun yüzeyine uzaklık (mm); kumaşın dışına taşan boyun köşesi
    import kur
    t, c, adim, dolu = a; m = beden.model(t); g = next(v for k, v in m.geo.items() if k.endswith('__govde')); ad = next(k for k in m.geo if k.endswith('__govde')); f_ = next(k for k in m.geo if k.endswith('__forma')); kur.kur(t, dolu=dolu); (y0, y1), (b0, b1, _) = kur.kur.aralik
    T = g['vi'][g['T']]; T = T[((T >= b0) & (T < b1)).all(1)]; w = np.array([(i, j, 6 - i - j) for i in range(7) for j in range(7 - i)]) / 6.; K = (y1 - y0) // 4; out = []; F = m.geo[f_]; Tf = F['vi'][F['T']]
    for f in range(c['first'], c['last'] + 1, adim):
        V = poz(m, ad, f); P = np.einsum('kj,ijc->ikc', w, V[T]).reshape(-1, 3); d = cKDTree(P).query(V[y0:y1])[0].reshape(-1, K).min(0) * 1000 / OLCEK
        X = poz(m, f_, f); C = X[Tf].mean(1); N = np.cross(X[Tf[:, 1]] - X[Tf[:, 0]], X[Tf[:, 2]] - X[Tf[:, 0]]); N = nrm(N); o = X.mean(0); N *= np.sign(((C - o) * N).sum(1).mean()); q = V[b0:b1]; e, i = cKDTree(C).query(q); tas = ((q - C[i]) * N[i]).sum(1) * 1000 / OLCEK; ust = X[:, 1].max()
        out.append((d.max(), d.mean(), c['name'], t, tas[(q[:, 1] < V[y0:y1, 1].min() - .002)].max(initial=-99)))
    return out
def ciz(ad, yol):
    m = beden.model(ad); f0 = klip(ad, 'idle')['first']; sm = klip(ad, 'smash'); R = []
    for et, f, ek, L in (('duruş', f0, None, ((0, 5), (40, 5), (-40, 5), (90, 5), (180, 5), (180, 32))), ('baş dönük', f0, (55, 0), ((0, 5), (40, 5), (-40, 5), (90, 5), (180, 5), (180, 32))), ('baş yukarı', f0, (-30, -25), ((0, 5), (40, 5), (-40, 5), (90, 5), (180, 5), (180, 32))), ('smaç', sm['first'] + int((sm['last'] - sm['first']) * .42), None, ((0, 5), (40, 5), (-40, 5), (90, 5), (180, 5), (180, 32)))):
        for a, el in L:
            S = Sahne(); figur(S, ad, f, sac='', raket=False, ek=don(m, f, *ek) if ek else None, forma=(70, 160, 240)); gz, h = goz(m, f, a, el, 1.75); R.append(S.ciz(gz, h + [0, .05, 0], 15, 300, 300, 2))
    yanyana(R, 6).save(yol, quality=90)
if __name__ == '__main__':
    if sys.argv[1] == 'ciz': ciz(sys.argv[2], sys.argv[3]); sys.exit()
    sec = sys.argv[3].split(',') if len(sys.argv) > 3 and sys.argv[3] != 'hepsi' else None; adim = int(os.environ.get('N', '3')); dolu = {'1': True, '0': False}.get(os.environ.get('DOLU'), True); I = [(t, c, adim, dolu) for t in sys.argv[2].split(',') for c in beden.model(t).klip.meta['clips'] if sec is None or c['name'] in sec]
    with Pool(4) as P: R = sum(P.map(bir, I, 1), [])
    for t in sys.argv[2].split(','):
        q = [r for r in R if r[3] == t]; v = np.array([r[0] for r in q]); k = collections.defaultdict(float)
        for r in q: k[r[2]] = max(k[r[2]], r[0])
        print('%-8s %4d kare · yaka-boyun arası ortalama %4.1f mm · en geniş yer: ortalama %4.1f, en kötü %4.1f mm · tişörtten taşan %4.1f mm | ' % (t, len(v), np.mean([r[1] for r in q]), v.mean(), v.max(), max(r[4] for r in q)) + ' '.join('%s %.0f' % z for z in sorted(k.items(), key=lambda z: -z[1])[:6]), flush=True)
