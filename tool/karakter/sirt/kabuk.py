# Hamamböceğinin kanat kılıfı (2026-12-24): iki sert levha leğene bağlı; gövde geriye yaslanınca (smaç, sıçrama, arkadan vuruş) pelerinin içinden
# çıkıyordu. Oyunda pelerin takılıyken "kabuk_ic" şekil anahtarı kılıfı karnın eksenine toplar (Editor/KarakterImport.KabukIc kurar, Game/SirtAg.Kur açar).
# Burada aynı hesap, önizleme ve ölçüm için. Kumaşın gövde yüzeyi (sirt_beden.bytes) kılıflı ölçüde kalır: pelerin eski yerinde durur.
#   python3 kabuk.py <beden> [önce|sonra] [klip,klip | hepsi] : arkadan üç bakışta, pelerinin dış yüzünün önünde görünen kılıf ve karın (pelerinin %'si)
import os; os.environ['OMP_NUM_THREADS'] = '1'
import sys, collections; from multiprocessing import Pool
from onizle import *; import olc, giydir; from kalip import tablo; from kumas import Kumas, uzuv_yaricap
PELERIN = 'gezgin kurk_pelerin sovalye yildizli golge ruh'.split(); KARIN, KILIF = .1875, .4375      # renk paletindeki gözler
def ice(m):
    cerceve(m.ad); tablo(m.ad); uzuv_yaricap(m.ad); g = m.geo['hb_govde__govde']; V = g['V']; UV = np.zeros((len(V), 2)); UV[g['vi'][g['T']].ravel()] = g['UV'][g['T']].reshape(-1, 2)
    yer = {b: np.linalg.inv(M)[:3, 3] for b, (ix, wt, M) in g['cl'].items()}; up = nrm(yer['head'] - yer['pelvis']); ana = np.full(len(V), '', object); en = np.zeros(len(V))
    for b, (ix, wt, M) in g['cl'].items(): k = wt > en[ix]; ana[ix[k]] = b; en[ix[k]] = wt[k]
    gv = np.array([a == 'pelvis' or a.startswith('spine') for a in ana]); kar, kan = gv & (abs(UV[:, 0] - KARIN) < .04), gv & (abs(UV[:, 0] - KILIF) < .04)
    h = V @ up; lo, hi = h[kar].min(), h[kar].max(); H = hi - lo; o = V.copy()
    for i, q in zip(np.where(kan)[0], np.clip(h[kan], lo + .25 * H, hi - .20 * H)): c = V[kar][abs(h[kar] - q) < .12 * H].mean(0); o[i] = c + up * (q - c @ up)
    g['V'] = o
def olc_(a):
    t, ad, c, adim, ic = a; m = model(t)
    if ic and not getattr(m, 'ic', 0): ice(m); m.ic = 1
    u = olc.urun('pelerin.' + ad); ku = Kumas(u, t); Ko = olc.Koru(t); k = ku.kemikler(c['first'], Ko(c['first'])); ku.basla(k); [ku.adim(k, 1 / 30) for _ in range(12)]; out = []; dis = len(u.p[0]['T'])
    for f in range(c['first'], c['last'] + 1):
        D = Ko(f); k = ku.kemikler(f, D); ku.adim(k, 1 / 30)
        if (f - c['first']) % adim: continue
        S, C = Sahne(), Sahne(); say = []
        for p in beden_parca(m):
            if p.endswith(('__bant', '__bilek')): continue
            g = m.geo[p]; T = g['vi'][g['T']]; S.ekle(poz(m, p, f, D), T, None); x = g['UV'][g['T']].mean(1)[:, 0] if p == 'hb_govde__govde' else np.zeros(len(T)); say.append((abs(x - KILIF) < .03) | (ic and abs(x - KARIN) < .03))
        say = np.concatenate(say); V, _, _, T, _ = giydir.poz(u, t, f, ku.donusum(k), D); S.ekle(V, T, None, tek=True); C.ekle(V, T, None, tek=True); r = []
        for aci in (180, 150, 210):
            gz, h = kamera(t, aci, 7., -.9, 18); I, J = (s.ciz(gz, h, 26, 150, 150, 1, golge=False, kimlik=True) for s in (S, C)); p = (J >= 0) & (J < dis); r.append((p & (I >= 0) & (I < len(say)) & say[np.clip(I, 0, len(say) - 1)]).sum() / max(p.sum(), 1) * 100)
        out.append((max(r), c['name'], ad))
    return out
if __name__ == '__main__':
    t, ic = sys.argv[1], sys.argv[2:3] != ['önce']; sec = sys.argv[3].split(',') if len(sys.argv) > 3 and sys.argv[3] != 'hepsi' else None; adim = int(os.environ.get('N', '4'))
    kl = [c for c in model(t).klip.meta['clips'] if sec is None or c['name'] in sec]; [olc.urun('pelerin.' + a) for a in PELERIN]
    with Pool(int(os.environ.get('IS', '4'))) as P: R = sum(P.map(olc_, [(t, a, c, adim, ic) for a in PELERIN for c in kl], 1), [])
    for a in PELERIN:
        q = [x for x in R if x[2] == a]; v = np.array([x[0] for x in q]); k = collections.defaultdict(float)
        for x in q: k[x[1]] = max(k[x[1]], x[0])
        print('%-13s %4d kare · %%1 üstü %4d · ortalama %%%.2f · en %%%.0f | ' % (a, len(v), (v > 1).sum(), v.mean(), v.max()) + ' '.join('%s %.0f' % z for z in sorted(k.items(), key=lambda z: -z[1])[:6]), flush=True)
