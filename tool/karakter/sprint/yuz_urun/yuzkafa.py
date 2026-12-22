# Yüz ürünleri: bedenlerin baş ağı, dinlenme (bind) uzayında, metre: x figürün sağı, y yukarı, z ön. (2026-12-22, yasin: "Varolan bıyık
# sakal yüz itemlerini ... kalitelerini artırmalısın"). Klip pozu kullanılmaz: ürün başa katıdır, oyunda kafa bandı ağının bindpose'uyla
# aynı uzaya oturur (Game/YuzAg.cs), ölçü ile oyun arasında çerçeve farkı kalmaz.
import os, sys, struct, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(B, '..', '..', 'court_pop'))
from ortak import Model, KAR, AKS, KOK
BED = ['oyuncak', 'oyuncak_kadin', 'oyuncak_guclu', 'oyuncak_uzun', 'kedi', 'tavsan', 'panda', 'robot', 'hamambocegi', 'hamambocegi_erkek', 'tuycuk']
X = lambda V: np.stack([V[..., 0], V[..., 2], V[..., 1]], -1)   # Blender (x, y ön, z yukarı) → (x, y yukarı, z ön); sarım ters döner
_m = {}
def model(b):
    if b not in _m: _m[b] = Model(KAR + b + '.fbx', KAR + b + '_clips.json')
    return _m[b]
def ag(b, ad):   # ad: '__bant' gibi son ek ya da tam ad → V, T, UV, baş ağırlığı
    g = [(k, v) for k, v in model(b).geo.items() if k == ad or k.endswith(ad)][0][1]; w = np.zeros(len(g['V']))
    if 'head' in g['cl']: ix, wt, _ = g['cl']['head']; w[ix] = wt
    return X(g['V']), g['vi'][g['T']][:, ::-1], None if g['UV'] is None else g['UV'][g['T']][:, ::-1], w
def bant(b): V = ag(b, '__bant')[0]; return (V.min(0) + V.max(0)) / 2, np.ptp(V, 0)
def bas(b):      # yüz ve baş (saçsız): V, T, köşe-yüz UV'si
    if b == 'tuycuk':   # yüzü gövdesinde: gözler ve ağız ('govde') + tüylü gövde; kollar ve bacaklar ölçüye girmez
        Vs, Ts, Us, n = [], [], [], 0
        for ad in ('tc_tuy__forma', 'tc_govde__govde'):
            g = model(b).geo[ad]; V, T, U, _ = ag(b, ad); w = np.zeros(len(V))
            for c, (ix, wt, _m2) in g['cl'].items(): w[ix] += wt * (c.startswith('spine') or c in ('neck_01', 'head', 'pelvis'))
            k = (w[T] > .5).all(1); Vs.append(V); Ts.append(T[k] + n); Us.append(np.zeros((k.sum(), 3, 2)) if U is None else U[k]); n += len(V)
        return np.concatenate(Vs), np.concatenate(Ts), np.concatenate(Us)
    V, T, U, w = ag(b, 'sp_yuz__deri' if 'sp_yuz__deri' in model(b).geo else '__govde'); k = (w[T] > .5).all(1); return V, T[k], U[k]
def sac(b, ad): V, T, U, w = ag(b, ad); return V, T, U
