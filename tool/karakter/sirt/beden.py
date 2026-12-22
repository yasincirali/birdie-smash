# Sırt ürünleri: beden ölçüsü ve ortak çerçeve (2026-12-22, yasin: "pelerin gibi kalitesiz olan itemlerin de kalitelerini artırmalısın").
# bpy gerekmez (numpy + court_pop/ortak: FBX ağı, deri, klip pozu). Çerçeve (Game/SirtAg.cs ile aynı): köken iki üst kol ekleminin
# ortası, x figürün sağı, y yukarı, z ön; birim omuz genişliği. Boşta klibinin ilk karesi.
import os
os.environ.setdefault('OMP_NUM_THREADS', '1'); os.environ.setdefault('OPENBLAS_NUM_THREADS', '1')
import sys, functools, numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(B, '..', 'court_pop'))
from ortak import Model, KAR, AKS, nrm
BEDEN = ['oyuncak', 'oyuncak_kadin', 'oyuncak_guclu', 'oyuncak_uzun', 'tuycuk', 'kedi', 'tavsan', 'panda', 'robot', 'hamambocegi', 'hamambocegi_erkek']
@functools.lru_cache(None)
def model(t):
    m = Model(KAR + t + '.fbx', KAR + t + '_clips.json'); m.ad = t
    k = m.meta.get('klipKaynak')
    if k and k != t:                                   # maskotlar Tüycük'ün klipleriyle oynar
        m.klip = model(k)
    else: m.klip = m
    m.idle = [c for c in m.klip.meta['clips'] if c['name'] == 'idle'][0]['first']; return m
def _dunya(sc, i, f, on):
    k = (id(sc), i)
    if k not in on: p = sc.parent.get(i); L = sc.local(i, f); on[k] = L if p is None else _dunya(sc, p, f, on) @ L
    return on[k]
_ON = {}
def kemik(m, a, f):
    k = m.klip if a in m.klip.s.byname else m; on = _ON.get(f)
    if on is None:
        if len(_ON) > 60: _ON.clear()
        on = _ON[f] = {}
    return _dunya(k.s, k.s.byname[a], f, on)
def poz(m, a, f, ek=None):
    g = m.geo[a]; V = np.c_[g['V'], np.ones(len(g['V']))]; ek = {} if ek is None else ek
    if not g['cl']: M = kemik(m, a, f); return (V @ (ek.get(a, np.eye(4)) @ M).T)[:, :3]
    out = np.zeros((len(V), 3)); w = np.zeros(len(V))
    for b, (ix, wt, T) in g['cl'].items():
        M = kemik(m, b, f) @ T
        if b in ek: M = ek[b] @ M
        out[ix] += wt[:, None] * (V[ix] @ M.T)[:, :3]; w[ix] += wt
    return out / np.maximum(w, 1e-9)[:, None]
GIZLI = ('sac_', 'ayk_', 'Cone', 'Sphere', 'bas__', 'goz__', 'raket')
def beden_parca(m, raket=False, ayk=False, sac=()):
    return [a for a in m.geo if not a.startswith(GIZLI) or (raket and a.startswith('raket')) or (ayk and a.startswith('ayk_klasik')) or a in sac]
@functools.lru_cache(None)
def cerceve(t):
    """Sırt çerçevesi → fk dünyası (4×4) ve w (omuz genişliği)."""
    m = model(t); f = m.idle; ol, or_ = kemik(m, 'upperarm_l', f)[:3, 3], kemik(m, 'upperarm_r', f)[:3, 3]
    b = poz(m, 'bas__isaret', f).mean(0); g = poz(m, 'goz__isaret', f).mean(0); up = np.array([0, 1., 0]); il = g - b; il = nrm(il - up * il.dot(up)); sag = np.cross(il, up)
    om = (ol + or_) / 2; d = ol - or_; w = np.linalg.norm(d - up * d.dot(up))
    M = np.eye(4); M[:3, 0] = sag * w; M[:3, 1] = up * w; M[:3, 2] = il * w; M[:3, 3] = om; return M, w
def yerel(t, V): M = np.linalg.inv(cerceve(t)[0]); return V @ M[:3, :3].T + M[:3, 3]
def dunya(t, V): M = cerceve(t)[0]; return V @ M[:3, :3].T + M[:3, 3]
@functools.lru_cache(None)
def bas_cerceve(t):
    """Aksesuar.Kur'un birim baş çerçevesi, boştaki ilk karede; kafa kemiğine yerel."""
    m = model(t); f = m.idle; b = dict(m.meta['bant']); [b.setdefault(k, 1.) for k in ('yan', 'ust', 'on', 'arka')]
    bas = poz(m, 'bas__isaret', f).mean(0); goz = poz(m, 'goz__isaret', f).mean(0); up = np.array([0, 1., 0]); il = goz - bas; s = np.linalg.norm(il) / .2
    il = nrm(il - up * il.dot(up)); c = bas + up * b['dz'] * s + il * b['df'] * s; r = b['r'] * s; c = c + il * r * (b['on'] - b['arka']) * .5
    M = np.eye(4); M[:3, 0] = np.cross(il, up) * b['yan'] * r; M[:3, 1] = up * b['ust'] * r; M[:3, 2] = il * (b['on'] + b['arka']) * .5 * r; M[:3, 3] = c
    return np.linalg.inv(kemik(m, 'head', f)) @ M
def klip(t, ad): return [c for c in model(t).klip.meta['clips'] if c['name'] == ad][0]
# ---- yüzey tablosu: gövdenin (omuzla birlikte; kol, bacak ve baş hariç) merkezden her yöndeki uzaklığı ----
# Ürünler Sprint gövdesinde modellenir; oyunda köşe, yönündeki fark kadar içeri ya da dışarı alınır (saçtaki s_beden ile aynı yol).
# Bacak boyu omuz genişliğine göre bedenden bedene değişir (güçlüde kısa, uzunda uzun): y önce ayak yüksekliğine oranlanır (ky).
PO, AZ, PM = 25, 48, np.radians(156)
def _agirlik(m, a, kosul):
    g = m.geo[a]; w = np.zeros(len(g['V']))
    for b, (ix, wt, _) in g['cl'].items():
        if kosul(b): w[ix] += wt
    return w
UZUV = ('lowerarm', 'hand', 'thumb', 'index', 'middle', 'ring', 'pinky', 'calf', 'foot', 'ball')
@functools.lru_cache(None)
def govde_uc(t, kol=True):
    """gövde üçgenleri (n,3,3), sırt çerçevesinde, omuzdan aşağısı ky'ye bölünmüş"""
    m = model(t); f = m.idle; L = []; ky = ayak(t) / ayak('oyuncak')
    for a in beden_parca(m):
        if a.endswith(('__bant', '__bilek', '__kulak')): continue
        g = m.geo[a]; V = yerel(t, poz(m, a, f)); T = g['vi'][g['T']]; w = _agirlik(m, a, lambda b: any(u in b for u in UZUV)); k = w[T].max(1) < .3
        if t != 'tuycuk': k &= _agirlik(m, a, lambda b: b == 'head')[T].max(1) < (.5 if t.startswith('oyuncak') else .3)
        ua = _agirlik(m, a, lambda b: 'upperarm' in b)[T].max(1); k &= (ua < .35) | ((abs(V[T][..., 0]).max(1) < .66) & kol & (V[T][..., 1].min(1) > -.35))
        k &= _agirlik(m, a, lambda b: 'thigh' in b)[T].max(1) < .9
        if t == 'kedi' and a.endswith('govde'): k &= V[T][..., 2].min(1) > -.62   # kuyruk
        L.append(V[T[k]])
    P = np.concatenate(L); P[..., 1] /= np.where(P[..., 1] < 0, ky, 1); return P
def ayak(t):
    m = model(t); a = [x for x in m.geo if x.startswith('ayk_klasik')][0]; return yerel(t, poz(m, a, m.idle))[:, 1].min()
def yonler():
    p, a = np.meshgrid(np.arange(PO) * PM / (PO - 1), np.arange(AZ) * 2 * np.pi / AZ, indexing='ij'); return np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1)
@functools.lru_cache(None)
def yuzey(t):
    """(merkez, R[PO, AZ], ky)"""
    P = govde_uc(t); q = P.reshape(-1, 3); k = (abs(q[:, 1] + .35) < .12) & (abs(q[:, 0]) < .2); c = np.array([0, -.38, (q[k, 2].min() + q[k, 2].max()) / 2]); D = yonler().reshape(-1, 3); R = np.zeros(len(D)); A, e1, e2 = P[:, 0] - c, P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]
    for i, d in enumerate(D):   # Möller–Trumbore, en uzak kesişim
        h = np.cross(d, e2); det = (e1 * h).sum(1); ok = abs(det) > 1e-12; iv = np.where(ok, 1 / np.where(ok, det, 1), 0); s = -A; u = (s * h).sum(1) * iv; qq = np.cross(s, e1); v = (qq @ d) * iv; r = (e2 * qq).sum(1) * iv
        r = r[ok & (u >= -1e-4) & (v >= -1e-4) & (u + v <= 1.0002) & (r > 0)]; R[i] = r.max() if len(r) else np.nan
    R = R.reshape(PO, AZ); R[0] = np.nanmean(R[0]) if np.isfinite(R[0]).any() else np.nan
    for _ in range(60):   # boşluk (boyun ağzı, bacak arası): komşudan doldur
        n = np.isnan(R)
        if not n.any(): break
        X = np.stack([np.roll(R, 1, 1), np.roll(R, -1, 1), np.vstack([R[:1], R[:-1]]), np.vstack([R[1:], R[-1:]])]); s = np.nansum(X, 0); k = np.isfinite(X).sum(0); R = np.where(n & (k > 0), s / np.maximum(k, 1), R)
    return c, R, ayak(t) / ayak('oyuncak')
def ornek(R, d):   # yön → uzaklık (SirtAg.Ornek ile aynı)
    d = np.asarray(d, float); x = (np.arctan2(d[..., 0], d[..., 2]) / (2 * np.pi)) % 1. * AZ; y = np.clip(np.arccos(np.clip(d[..., 1], -1, 1)) / PM * (PO - 1), 0, PO - 1.001); i = np.floor(x).astype(int) % AZ; k = (i + 1) % AZ; j = np.floor(y).astype(int); f = x - np.floor(x); g = y - j
    return (R[j, i] * (1 - f) + R[j, k] * f) * (1 - g) + (R[j + 1, i] * (1 - f) + R[j + 1, k] * f) * g
