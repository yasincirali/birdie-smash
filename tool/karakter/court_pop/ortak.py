# Court Pop aracı ortak bölümü (2026-12-22). bpy gerekmez: numpy + sprint/fbx_oku + sprint/fk (FBX ağı, deri, klip pozu) ve ciz.c (gcc ile derlenen
# küçük z-tampon çizici). Eksenler: paket ağı Blender metresi (x figürün sağı, +y ön, +z yukarı); fk dünyası Y yukarı, -Z ön.
import ctypes, json, os, struct, subprocess, sys, tempfile
import numpy as np
B = os.path.dirname(os.path.abspath(__file__)); KOK = os.path.abspath(os.path.join(B, '..', '..', '..')); sys.path.insert(0, os.path.join(B, '..', 'sprint'))
import fbx_oku as fbx, fk
KAR = os.path.join(KOK, 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter') + os.sep
AKS = KAR + 'aks' + os.sep
ID = {'H01': 'cp_kizil', 'H02': 'cp_disko', 'H03': 'cp_ikiz', 'H04': 'cp_alev', 'H05': 'cp_kutup', 'H06': 'cp_ananas',
      'M01': 'cp_kont', 'M02': 'cp_serif', 'M03': 'cp_lokum', 'M04': 'cp_yildirim', 'M05': 'cp_usta', 'M06': 'cp_feslegen',
      'A01': 'cp_kaptan', 'A02': 'cp_supernova', 'A03': 'cp_8bit', 'A04': 'cp_bashakem', 'A05': 'cp_vakvak', 'A06': 'cp_tuytaci', 'A07': 'cp_bas'}
def nrm(v): return v / np.linalg.norm(v)
def ad(n): return n.props[1].split('\x00')[0]
def hepsi(d, a): return [c for c in d.ch if c.name == a]
def ucgenle(I):   # loop (köşe-yüz) numaralarıyla üçgenler
    T, p = [], []
    for k, x in enumerate(I):
        p.append(k)
        if x < 0:
            for j in range(1, len(p) - 1): T.append((p[0], p[j], p[j + 1]))
            p = []
    return np.array(T)
def kose(I): return np.where(I < 0, -I - 1, I)
def katman(g, tur, deger, indis, n, I):
    l = g.one(tur)
    if l is None: return None
    d = l.one(deger).props[0].reshape(-1, n)
    if l.one('ReferenceInformationType').props[0] == 'IndexToDirect': d = d[l.one(indis).props[0]]
    return d if l.one('MappingInformationType').props[0] == 'ByPolygonVertex' else d[kose(I)]
class Model:
    """Oyun FBX'i: ağlar, deri ağırlıkları ve klip pozu (fk)."""
    def __init__(m, yol, clips):
        m.s = fk.FBXScene(yol); m.meta = json.load(open(clips)); ob = m.s.obj; m.geo = {}; ust, alt = {}, {}
        _, r = fbx.load(yol)
        for c in r.one('Connections').ch:
            if c.props[0] == 'OO': ust.setdefault(c.props[1], []).append(c.props[2]); alt.setdefault(c.props[2], []).append(c.props[1])
        for i, o in ob.items():
            if o.name != 'Geometry' or o.props[2] != 'Mesh': continue
            mi = [p for p in ust[i] if p in ob and ob[p].name == 'Model'][0]; I = o.one('PolygonVertexIndex').props[0].astype(int); cl = {}
            for sk in alt.get(i, []):
                for ck in alt.get(sk, []) if ob[sk].name == 'Deformer' else []:
                    if ob[ck].name != 'Deformer' or ob[ck].one('Indexes') is None: continue
                    b = [ad(ob[k]) for k in alt.get(ck, []) if ob[k].name == 'Model'][0]
                    cl[b] = (ob[ck].one('Indexes').props[0].astype(int), ob[ck].one('Weights').props[0], ob[ck].one('Transform').props[0].reshape(4, 4).T)
            m.geo[ad(ob[mi])] = dict(V=o.one('Vertices').props[0].reshape(-1, 3).astype(float), vi=kose(I), T=ucgenle(I), UV=katman(o, 'LayerElementUV', 'UV', 'UVIndex', 2, I), cl=cl)
    def kemik(m, a, f): return m.s.world(m.s.byname[a], f)
    def poz(m, a, f):
        g = m.geo[a]; V = np.c_[g['V'], np.ones(len(g['V']))]
        if not g['cl']: return (m.kemik(a, f) @ V.T).T[:, :3]
        out = np.zeros((len(V), 3)); w = np.zeros(len(V))
        for b, (ix, wt, T) in g['cl'].items(): M = m.kemik(b, f) @ T; out[ix] += wt[:, None] * (M @ V[ix].T).T[:, :3]; w[ix] += wt
        return out / np.maximum(w, 1e-9)[:, None]
    def cerceve(m, f):
        """Aksesuar.Kur'un birim baş çerçevesi → fk dünyası (x figürün sağı, y tepe, z ön)."""
        b = m.meta['bant']; bas = m.poz('bas__isaret', f).mean(0); goz = m.poz('goz__isaret', f).mean(0); up = np.array([0, 1., 0]); il = goz - bas; s = np.linalg.norm(il) / .2
        il = nrm(il - up * il.dot(up)); c = bas + up * b['dz'] * s + il * b['df'] * s; r = b['r'] * s; c = c + il * r * (b['on'] - b['arka']) * .5
        M = np.eye(4); M[:3, 0] = np.cross(il, up) * b['yan'] * r; M[:3, 1] = up * b['ust'] * r; M[:3, 2] = il * (b['on'] + b['arka']) * .5 * r; M[:3, 3] = c; return M
def paket(yol):
    """CourtPop_Skinned.fbx → {H01: V (dinlenme, Blender m), vi, T, N, UV}, kafa kemiği bağlama matrisi. BS_Hair_* ağırlıkları kullanılmaz: oyunun
    iskeletinde o kemikler ve onları süren klip yok, bütün parça kafa kemiğine katı bağlanır."""
    _, r = fbx.load(yol); P = {}; ob = {c.props[0]: c for c in r.one('Objects').ch}; bag = None
    for c in r.one('Connections').ch:
        a, b = ob.get(c.props[1]), ob.get(c.props[2])
        if a is not None and b is not None and a.name == 'Model' and b.name == 'Deformer' and ad(a) == 'head': bag = b.one('Transform').props[0].reshape(4, 4).T
    for o in ob.values():
        if o.name != 'Geometry': continue
        I = o.one('PolygonVertexIndex').props[0].astype(int)
        P[ad(o)] = dict(V=o.one('Vertices').props[0].reshape(-1, 3).astype(float), vi=kose(I), T=ucgenle(I), N=katman(o, 'LayerElementNormal', 'Normals', 'NormalsIndex', 3, I), UV=katman(o, 'LayerElementUV', 'UV', 'UVIndex', 2, I))
    return P, bag

# ---- çizici ----
_so = None
def _lib():
    global _so
    if _so is None:
        y = os.path.join(tempfile.mkdtemp(), 'ciz.so'); subprocess.check_call(['gcc', '-O3', '-ffast-math', '-march=native', '-shared', '-fPIC', '-o', y, os.path.join(B, 'ciz.c'), '-lm']); _so = ctypes.CDLL(y)
    return _so
class _Tx(ctypes.Structure): _fields_ = [('w', ctypes.c_int), ('h', ctypes.c_int), ('p', ctypes.c_void_p)]
def _p(a, t): return a.ctypes.data_as(ctypes.POINTER(t))
class Sahne:
    def __init__(s): s.L = []; s.texs = []; s.par = []
    def doku(s, a): s.texs.append(np.ascontiguousarray(np.array(a)[:, :, :3].astype(np.uint8))); return len(s.texs) - 1
    def duz(s, rgb): return s.doku(np.full((2, 2, 3), rgb, np.uint8))
    def ekle(s, a, P, N, UV, tx, tek=False):   # P, N (n,3,3) dünya; tek: arka yüz atılır (Unity Standard gibi)
        n = len(P); N = np.repeat(np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0])[:, None], 3, 1) if N is None else N
        s.par.append((a, sum(len(x[0]) for x in s.L), n)); s.L.append((P, N, np.zeros((n, 3, 2)) if UV is None else UV, np.full(n, tx), np.full(n, tek)))
    def ciz(s, goz, hedef, boy, W=700, H=700, ss=2, zemin=(196, 208, 222), kimlik=False, up=(0, 1, 0)):
        z = nrm(np.array(goz, float) - hedef); x = nrm(np.cross(up, z)); R = np.array([x, np.cross(z, x), z]); P, N, U, T, E = (np.concatenate([l[i] for l in s.L]) for i in range(5))
        W *= ss; H *= ss; q = (P - hedef) @ R.T; k = H / boy; c = np.ascontiguousarray
        S = c(np.stack([W / 2 + q[..., 0] * k, H / 2 - q[..., 1] * k, q[..., 2]], -1).astype(np.float32)); Nn = c((N @ R.T).astype(np.float32)); U = c(U.astype(np.float32)); T = c(T.astype(np.int32)); E = c(E.astype(np.uint8))
        Z = np.full(W * H, -1e9, np.float32); I = np.full(W * H, -1, np.int32); C = np.empty((W * H, 3), np.float32); C[:] = np.array(zemin) / 255.
        tt = (_Tx * len(s.texs))(*[_Tx(a.shape[1], a.shape[0], a.ctypes.data) for a in s.texs]); f, i, u = ctypes.c_float, ctypes.c_int32, ctypes.c_uint8
        _lib().ciz(len(S), _p(S, f), _p(Nn, f), _p(U, f), _p(T, i), _p(E, u), len(s.texs), tt, W, H, _p(Z, f), _p(I, i), None if kimlik else _p(C, f), 0)
        if kimlik: return I.reshape(H, W)
        from PIL import Image
        return Image.fromarray((C.reshape(H, W, 3) * 255).astype(np.uint8)).resize((W // ss, H // ss), Image.LANCZOS)

# ---- .bytes ----
def yaz2(yol, tur, V, N, UV, T):
    """BSA2: tek alt ağ, renk Resources/karakter/cp_renk dokusundan. 13 bayt/köşe (konum u16×3 kutuya göre, normal i8×3, uv u16×2)."""
    a, b = V.min(0), V.max(0); q = np.round((V - a) / np.maximum(b - a, 1e-9) * 65535).astype('<u2'); n = np.round(N / np.linalg.norm(N, axis=1)[:, None] * 127).astype('i1'); u = np.round(np.clip(UV, 0, 1) * 65535).astype('<u2')
    assert len(V) < 65535 and len(T) < 65535
    with open(yol, 'wb') as f:
        f.write(b'BSA2' + struct.pack('<BHH', tur, len(V), len(T)) + a.astype('<f4').tobytes() + b.astype('<f4').tobytes())
        f.write(q.tobytes() + n.tobytes() + u.tobytes() + T.astype('<u2').tobytes())
def oku2(yol):
    """BSA1 ve BSA2 → V, N, UV (ya da None), T, köşe rengi (BSA1)"""
    b = open(yol, 'rb').read()
    if b[:4] == b'BSA2':
        tur, n, t = struct.unpack_from('<BHH', b, 4); o = 9; a = np.frombuffer(b, '<f4', 3, o); c = np.frombuffer(b, '<f4', 3, o + 12); o += 24
        V = a + np.frombuffer(b, '<u2', n * 3, o).reshape(-1, 3) / 65535 * (c - a); o += n * 6; N = np.frombuffer(b, 'i1', n * 3, o).reshape(-1, 3) / 127.; o += n * 3
        U = np.frombuffer(b, '<u2', n * 2, o).reshape(-1, 2) / 65535.; o += n * 4; return V, N, U, np.frombuffer(b, '<u2', t * 3, o).reshape(-1, 3).astype(int), None
    tur, n = struct.unpack_from('<BH', b, 4); o = 7; d = np.frombuffer(b, '<f4', n * 6, o).reshape(-1, 6); o += n * 24; g = b[o]; o += 1; T, R = [], []
    for _ in range(g):
        rgb = b[o:o + 3]; o += 4; t = struct.unpack_from('<H', b, o)[0]; o += 2; T.append(np.frombuffer(b, '<u2', t * 3, o).reshape(-1, 3).astype(int)); R += [tuple(rgb)] * t; o += t * 6
    return d[:, :3].astype(float), d[:, 3:].astype(float), None, np.concatenate(T), R
