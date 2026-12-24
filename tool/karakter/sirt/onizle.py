# Sırt ürünleri önizlemesi: oyuncu (herhangi bir klip karesi) + saç + sırt ürünü, ciz2.c ile. bpy gerekmez.
import os, sys, ctypes, subprocess, tempfile, functools, numpy as np
from PIL import Image
from beden import *
sys.path.insert(0, os.path.join(B, '..', 'sprint', 'dolap'))
_so = None
def lib():
    global _so
    if _so is None:
        y = os.path.join(tempfile.gettempdir(), 'ciz2_%d.so' % os.stat(os.path.join(B, 'ciz2.c')).st_mtime)
        if not os.path.exists(y): subprocess.check_call(['gcc', '-O3', '-ffast-math', '-march=native', '-shared', '-fPIC', '-o', y + '.t%d' % os.getpid(), os.path.join(B, 'ciz2.c'), '-lm']); os.rename(y + '.t%d' % os.getpid(), y)
        _so = ctypes.CDLL(y)
    return _so
class Tx(ctypes.Structure): _fields_ = [('w', ctypes.c_int), ('h', ctypes.c_int), ('p', ctypes.c_void_p)]
_f, _i, _u = ctypes.c_float, ctypes.c_int32, ctypes.c_uint8
def _p(a, t): return a.ctypes.data_as(ctypes.POINTER(t))
@functools.lru_cache(None)
def resim(y): return np.ascontiguousarray(np.array(Image.open(y).convert('RGB')))
BEYAZ = np.full((2, 2, 3), 255, np.uint8)
def hx(h): return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
def duzgun(V, T):   # köşe normali
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros_like(V)
    for j in range(3): np.add.at(N, T[:, j], n)
    return N / np.maximum(np.linalg.norm(N, axis=1)[:, None], 1e-12)
class Sahne:
    def __init__(s): s.L = []; s.tx = []; s.no = {}
    def doku(s, a):
        k = id(a)
        if k not in s.no: s.no[k] = len(s.tx); s.tx.append(a)
        return s.no[k]
    def ekle(s, V, T, UV, doku=None, n=None, renk=(1, 1, 1), parlak=.25, N=None, tek=False, ek=None):
        """V köşe, T üçgen, UV köşe ya da (üçgen, 3, 2). ek: kaynaşık köşe numarası (normal yumuşatmak için)."""
        if N is None: N = duzgun(V, T)
        P = V[T]; NN = N[T]; U = UV[T] if UV is not None and UV.ndim == 2 else UV if UV is not None else np.zeros((len(T), 3, 2)); tg = np.zeros((len(T), 4)); tg[:, 3] = 1
        if n is not None:
            e1, e2 = P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]; a, b = U[:, 1] - U[:, 0], U[:, 2] - U[:, 0]; d = a[:, 0] * b[:, 1] - a[:, 1] * b[:, 0]; d = np.where(abs(d) < 1e-12, 1e-12, d)
            t = (e1 * b[:, 1:2] - e2 * a[:, 1:2]) / d[:, None]; bt = (e2 * a[:, :1] - e1 * b[:, :1]) / d[:, None]; g = np.cross(e1, e2); tg[:, :3] = t / np.maximum(np.linalg.norm(t, axis=1)[:, None], 1e-12); tg[:, 3] = np.where((np.cross(g, t) * bt).sum(1) < 0, -1, 1)
        k = len(T); s.L.append((P, NN, tg, U, np.full(k, s.doku(BEYAZ if doku is None else doku)), np.full(k, -1 if n is None else s.doku(n)), np.full(k, tek), np.full(k, parlak), np.tile(np.asarray(renk, float), (k, 1))))
    def ciz(s, goz, hedef, aci=24, W=500, H=500, ss=2, zemin=(105, 122, 158), golge=True, L1=(-.45, .8, None), kimlik=False):
        P, N, Tg, U, tx, nx, tek, sm, rk = (np.concatenate([l[i] for l in s.L]) for i in range(9)); goz = np.asarray(goz, float); hedef = np.asarray(hedef, float)
        z = nrm(goz - hedef); x = nrm(np.cross([0, 1., 0], z)); y = np.cross(z, x); R = np.array([x, y, z]); W *= ss; H *= ss; q = (P - goz) @ R.T; k = H / 2 / np.tan(np.radians(aci) / 2); d = np.minimum(q[..., 2], -1e-4)
        c = lambda a, t: np.ascontiguousarray(a.astype(t)); S = c(np.stack([W / 2 - q[..., 0] / d * k, H / 2 + q[..., 1] / d * k, q[..., 2]], -1), np.float32)
        l1 = nrm(x * -.55 + np.array([0, .95, 0]) + z * .62); l2 = nrm(x * .9 + np.array([0, .25, 0]) - z * .2); SM = None; SS = 1024; SZ = np.zeros(13, np.float32)
        if golge:
            lx = nrm(np.cross([0, 1., .01], l1)); ly = np.cross(l1, lx); A = np.array([lx, ly, l1]); w = P.reshape(-1, 3) @ A.T; lo, hi = w.min(0), w.max(0); o = SS / max(hi[0] - lo[0], hi[1] - lo[1]) * .98; Sg = P @ A.T; Sg = c(np.stack([(Sg[..., 0] - lo[0]) * o + 4, (Sg[..., 1] - lo[1]) * o + 4, Sg[..., 2]], -1), np.float32); SM = np.full(SS * SS, -1e9, np.float32); lib().derin(len(P), _p(Sg, _f), SS, SS, _p(SM, _f))
            SZ[:3] = lx * o; SZ[3] = -lo[0] * o + 4; SZ[4:7] = ly * o; SZ[7] = -lo[1] * o + 4; SZ[8:11] = l1; SZ[12] = 7. / o
        Z = np.full(W * H, -1e9, np.float32); I = np.full(W * H, -1, np.int32); C = np.empty((W * H, 3), np.float32); C[:] = np.array(zemin) / 255.
        ar = [c(P, np.float32), c(N, np.float32), c(Tg, np.float32), c(U, np.float32), c(tx, np.int32), c(nx, np.int32), c(tek, np.uint8), c(sm, np.float32), c(rk, np.float32)]
        tt = (Tx * len(s.tx))(*[Tx(a.shape[1], a.shape[0], a.ctypes.data) for a in s.tx]); v3 = lambda a: _p(np.asarray(a, np.float32), _f); g_, a_, b_ = np.asarray(goz, np.float32), np.asarray(l1, np.float32), np.asarray(l2, np.float32)
        lib().ciz(len(P), _p(S, _f), *[_p(a, t) for a, t in zip(ar, (_f, _f, _f, _f, _i, _i, _u, _f, _f))], tt, W, H, _p(Z, _f), _p(I, _i), None if kimlik else _p(C, _f), _p(g_, _f), _p(a_, _f), _p(b_, _f), None if SM is None else _p(SM, _f), SS, _p(SZ, _f))
        if kimlik: return I.reshape(H, W)
        im = Image.fromarray((np.clip(C.reshape(H, W, 3), 0, 1) * 255).astype(np.uint8)); return im.resize((W // ss, H // ss), Image.LANCZOS) if ss > 1 else im
FORMA = (40, 120, 220)
@functools.lru_cache(None)
def _sac(t, sac):
    import kitap
    from importlib.machinery import SourceFileLoader
    bd = SourceFileLoader('sac_beden', os.path.join(B, '..', 'sprint', 'dolap', 'beden.py')).load_module()
    V, N, U, L, ne = kitap.oku(AKS + sac + '.bytes'); V = bd.uygula(V.copy(), ne, {'oyuncak': 'oyuncak'}.get(t, t)); return V, N, U, L
def figur(s, t, f, sac='sprint', sacrenk='#2b3a67', raket=True, ek=None, forma=FORMA, bant=False, gizle=()):
    m = model(t); K = lambda a: resim(KAR + a + '.png'); govde = K(('oyuncak' if t == 'oyuncak' else t) + '_govde'); fr = np.array(forma) / 255.
    for a in beden_parca(m, raket, True, ('sac_sprint__sac',) if sac == 'sprint' and t.startswith('oyuncak') else ()):
        et = a.split('__')[-1]
        if a in gizle or (et == 'bant' and not bant): continue
        g = m.geo[a]; V = poz(m, a, f, ek); T = g['vi'][g['T']]; N = duzgun(V, T); UV = g['UV'][g['T']] if g['UV'] is not None else None; d, r, n, p = govde, (1, 1, 1), None, .2
        if et == 'sac': d, n, p = K('oyuncak_sprint_sac_renk'), K('oyuncak_sprint_sac_n'), .4
        elif a.startswith('sp_tisort'): b = KAR + (t if t == 'oyuncak_kadin' else 'oyuncak') + '_boya.png'; d, r = (resim(b), fr) if t in ('oyuncak', 'oyuncak_kadin') else (None, fr)
        elif et == 'forma': d, r = None, fr
        elif et in ('bant', 'bilek'): d, r = None, (.92, .25, .25)
        elif a.startswith('raket'): d, r = None, {'cerceve': (.95, .45, .15), 'koyu': (.15, .15, .2), 'grip': (.95, .95, .95)}.get(et, (.95, .95, .95))
        s.ekle(V, T, UV, d, n, r, p, N)
    if sac.startswith('s_') and t.startswith('oyuncak'):
        V, N, U, L = _sac(t, sac); M = kemik(m, 'head', f) @ bas_cerceve(t); M = (ek.get('head', np.eye(4)) if ek else np.eye(4)) @ M; X = V @ M[:3, :3].T + M[:3, 3]; q = N @ np.linalg.inv(M[:3, :3]); q /= np.linalg.norm(q, axis=1)[:, None]
        for k, rgb, Tt in L: s.ekle(X, Tt, U, None if k == 2 else K('sac_' + sac[2:]) if k == 3 else K('oyuncak_dolap_sac'), None if k == 2 else K('sac_' + sac[2:] + '_n') if k == 3 else K('oyuncak_dolap_sac_n'), hx(sacrenk) if k == 0 else np.array(rgb) / 255., .4, q)
def kamera(t, aci, uz=9.2, y=-.55, el=8):   # aci: 0 ön, 180 arka; birim omuz genişliği (atlet)
    M, w = cerceve('oyuncak'); M0, _ = cerceve(t); a, e = np.radians(aci), np.radians(el); h = np.array([M0[0, 3], M0[1, 3], M0[2, 3]]) + np.array([0, y * w, 0]); return h + np.array([np.sin(a) * np.cos(e), np.sin(e), -np.cos(a) * np.cos(e)]) * uz * w, h
def yanyana(I, n=None):
    n = n or len(I); w, h = I[0].size; o = Image.new('RGB', (w * n, h * ((len(I) + n - 1) // n)), (105, 122, 158)); [o.paste(x, (w * (i % n), h * (i // n))) for i, x in enumerate(I)]; return o
def urun_ciz(s, t, f, u, dug=None, ek=None, guclu=1.4):
    """Urun'u bedene uydurup klip karesinde çizer (SirtAg ile aynı yol: uydur → deri). dug: yumuşak düğüm dünya dönüşümleri"""
    from kalip import normal
    import giydir
    V, N, UV, T, C = giydir.poz(u, t, f, dug, ek); s.ekle(V, T, UV, u.doku_c, u.doku_n, parlak=getattr(u, 'parlak', .22), N=N, tek=True)
