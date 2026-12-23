# Ürün her bedende yüze gömülüyor mu: python3 girme.py [ad ...]  Sprint'teki yüzey payı ile bedendeki payın farkı (mm, en kötü %2) ve
# gömülü köşe oranı (payı Sprint'te > .3 mm iken bedende < -.3 mm).
import sys, numpy as np; from kit import *; import alan, urunler, bpy; from mathutils import Vector
def pay(bv, W):
    r = np.hypot(W[:, 0], W[:, 2]); o = np.full(len(W), np.nan)
    for i, (w, q) in enumerate(zip(W, r)): k = alan._r(bv, math.degrees(math.atan2(w[0], w[2])), w[1]); o[i] = np.nan if k is None else q - k
    return o
if __name__ == '__main__':
    A0 = {a: topla(urunler.HEP[a]())[0] for a in sys.argv[1:] or urunler.HEP}; s0 = alan._bvh('oyuncak', ['bas', 'burun']); P0 = {a: pay(s0, A[0]) for a, A in A0.items()}; print(' ' * 14 + ' '.join(b.replace('oyuncak', 'o').replace('hamambocegi', 'hb')[:9].rjust(12) for b in alan.NOKTA))
    BV = {b: alan._bvh(b, ['bas', 'burun'] if b == 'oyuncak_kadin' else None) for b in alan.NOKTA}
    for a, A in A0.items():
        L = []
        for b in alan.NOKTA: p = pay(BV[b], alan.uygula(A, b)); k = ~np.isnan(p) & ~np.isnan(P0[a]) & (A[2][:, 0] > -1); d = (p - P0[a])[k]; L.append('%5.1f %%%-4.1f' % (np.percentile(d, 2) * 1000, 100 * ((P0[a][k] > .0003) & (p[k] < -.0003)).mean()))
        print(a.ljust(14), ' '.join(x.rjust(12) for x in L))
