# Şapkanın içinden geçme ölçümü: 47 klibin bütün kareleri; raket, el ve kol kenarlarının şapkayı kestiği kare ve derinlik (cm).
#   python3 olcbas.py <beden> <saç> <şapka id | eski:id> ...   KAR_YOL: başka bir FBX klasörü (yeni vuruş klipleri birleşmeden ölçmek için)
import os; os.environ['OMP_NUM_THREADS'] = '1'
import sys, collections; B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B, os.path.join(B, '..', 'court_pop')]
import ortak
if os.environ.get('KAR_YOL'): ortak.KAR = os.environ['KAR_YOL'].rstrip('/') + '/'
from olc import *; import bas; from bas import *; from disa import sapka_urun, SAPKA
sys.path.insert(0, os.path.join(B, '..', 'sprint', 'dolap'))
def ag(ad, t, sac):
    if ad.startswith('eski:'):
        from importlib.machinery import SourceFileLoader as L
        ad = ad[5:]; dl = os.path.join(B, '..', 'sprint', 'dolap'); eb = sys.modules['beden']; sys.modules['beden'] = L('beden', os.path.join(dl, 'beden.py')).load_module(); s = L('sap_yer', os.path.join(dl, 'sapka.py')).load_module(); sys.modules['beden'] = eb; V, _, _, T, _ = oku2(os.path.join(os.environ.get('ESKI', ortak.AKS), ad + '.bytes')); dy, o = s.yer(ad, sac, t); return V * o + [0, dy, 0], T
    u = sapka_urun(ad); H = sac_yuk(sac, ad, t); V, T, o = [], [], 0
    for p in u.p: V.append(uydurb(p["V"], p["cap"], p["W"], t, H, ad)); T.append(p['T'] + o); o += len(p['V'])
    return np.concatenate(V), np.concatenate(T)
_A = {}
def bir(a):
    t, sac, ad, c = a; k = (t, sac, ad)
    if k not in _A: _A[k] = ag(ad, t, sac)
    V, T = _A[k]; m = model(t); K_ = Koru(t); G = {g: L for g, L in gruplar(t).items() if g in ('raket', 'el', 'kol')}; w = cerceve(t)[1]; A = bas_cerceve(t); o = []
    for f in range(c['first'], c['last'] + 1):
        D = K_(f); M = kemik(m, 'head', f) @ A; P = (V @ M[:3, :3].T + M[:3, 3])[T]; o.append((c['name'], f - c['first'], {g: max(float(kes(poz(m, a_, f, D)[E], P).max()) for a_, E in L) / w * .312 * 175 for g, L in G.items()}))
    return o
if __name__ == '__main__':
    t, sac = sys.argv[1:3]; kl = model(t).klip.meta['clips']
    with Pool(4) as P:
        for ad in sys.argv[3:]:
            R = sum(P.map(bir, [(t, sac, ad, c) for c in kl], 1), []); print('%-18s %4d kare' % (ad, len(R)), *['| %s %d / %.1f' % (k, sum(r[k] > ESIK for _, _, r in R), max(r[k] for _, _, r in R)) for k in ('raket', 'el', 'kol')], flush=True)
            if os.environ.get('AYRINTI'): [print('    ', k, collections.Counter(c for c, _, r in R if r[k] > ESIK).most_common(6)) for k in ('raket', 'el')]
