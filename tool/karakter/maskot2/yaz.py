# Maskot FBX'inde gövde, forma ve kulak ağını değiştirir (bpy yok): iskelet, bağlama pozu, klipler, raket, ayakkabılar, bant ve bileklik
# bayt bayt aynı kalır. Göz kapağı anahtarları (kirp_*) aynı adlarla yeni gözlere yazılır.
#   python3 yaz.py [panda robot kedi tavsan]   → Resources/karakter/<ad>.fbx + <ad>_govde.png
# Son adım kol_dikis.py: kolun kolluk içinde kalan ucu silinir (kol kalkınca tişörtü deliyordu).
import os, sys, struct, subprocess, zlib, numpy as np
import kur, boya
class D:   # FBX düğümü: p [(tür, değer)], c çocuklar
    __slots__ = ('n', 'p', 'c')
    def __init__(s, n, p, c): s.n, s.p, s.c = n, p, c
    def al(s, n): return next((x for x in s.c if x.n == n), None)
DT = dict(f='<f4', d='<f8', l='<i8', i='<i4', b='u1'); TEK = dict(Y='<h', I='<i', F='<f', D='<d', L='<q')
def oku(yol):
    d = open(yol, 'rb').read(); assert d[:20] == b'Kaydara FBX Binary  ' and struct.unpack_from('<I', d, 23)[0] < 7500
    def rd(o):
        son, n, _ = struct.unpack_from('<III', d, o); o += 12
        if son == 0: return None, o + 1
        nl = d[o]; ad = d[o + 1:o + 1 + nl].decode('latin1'); o += 1 + nl; p = []
        for _ in range(n):
            t = chr(d[o]); o += 1
            if t in TEK: p.append((t, struct.unpack_from(TEK[t], d, o)[0])); o += struct.calcsize(TEK[t])
            elif t == 'C': p.append((t, d[o])); o += 1
            elif t in DT: ln, enc, cl = struct.unpack_from('<III', d, o); o += 12; h = d[o:o + cl]; o += cl; p.append((t, np.frombuffer(zlib.decompress(h) if enc else h, DT[t])))
            elif t in 'SR': ln = struct.unpack_from('<I', d, o)[0]; p.append((t, d[o + 4:o + 4 + ln])); o += 4 + ln
            else: raise ValueError(t)
        c = []; blok = o < son
        while o < son:
            x, o = rd(o)
            if x is None: break
            c.append(x)
        return D(ad, p, c if blok else None), son
    o, K = 27, []
    while True:
        x, o = rd(o)
        if x is None: break
        K.append(x)
    return d[:27], K, d[o:]
def yaz(yol, bas, K, son):
    B = bytearray(bas)
    def wr(x):
        o = len(B); B.extend(b'\0' * 12); ad = x.n.encode('latin1'); B.append(len(ad)); B.extend(ad); q = len(B)
        for t, v in x.p:
            B.append(ord(t))
            if t in TEK: B.extend(struct.pack(TEK[t], v))
            elif t == 'C': B.append(v)
            elif t in DT:
                h = np.asarray(v, DT[t]).tobytes(); z = zlib.compress(h, 6) if len(h) > 128 else None; B.extend(struct.pack('<III', len(v), 1 if z else 0, len(z or h))); B.extend(z or h)
            else: B.extend(struct.pack('<I', len(v))); B.extend(v)
        pl = len(B) - q
        if x.c is not None:
            [wr(c) for c in x.c]; B.extend(b'\0' * 13)
        struct.pack_into('<III', B, o, len(B), len(x.p), pl)
    [wr(x) for x in K]; B.extend(b'\0' * 13); B.extend(son[:20]); B.extend(b'\0' * ((-len(B)) % 16 or 16)); B.extend(son[son.rfind(struct.pack('<I', 7400)):]); open(yol, 'wb').write(B); return len(B)
ONEK = dict(panda='pa', robot='ro', kedi='ke', tavsan='ta')
def normaller(V, T):   # yumuşak köşe normali, köşe-yüz başına
    m = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros_like(V); [np.add.at(N, T[:, j], m) for j in range(3)]; return kur.nr(N)
def degistir(K, ad, P, S):
    ob = next(x for x in K if x.n == 'Objects'); bg = next(x for x in K if x.n == 'Connections'); U = {}; kim = {}
    for x in ob.c: kim[x.p[0][1]] = x
    for c in bg.c: U.setdefault(c.p[2][1], []).append(c.p[1][1])   # ebeveyn → çocuklar
    isim = lambda x: x.p[1][1].split(b'\0')[0].decode(); kemik = {i: isim(x) for i, x in kim.items() if x.n == 'Model' and x.p[2][1] == b'LimbNode'}; R = {}
    for et, (V, T, Uv, W, _) in P.items():
        gid, g = next((i, x) for i, x in kim.items() if x.n == 'Geometry' and x.p[2][1] == b'Mesh' and isim(x) == ONEK[ad] + '_' + et); N = normaller(V, T)
        iyi = np.linalg.norm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]), axis=1) > 1e-10; T, Uv = T[iyi], Uv[iyi]; q = T.copy(); q[:, 2] = -q[:, 2] - 1
        g.al('Vertices').p = [('d', V.reshape(-1))]; g.al('PolygonVertexIndex').p = [('i', q.reshape(-1))]; g.c = [c for c in g.c if c.n != 'Edges']; y = g.al('LayerElementSmoothing'); y.al('MappingInformationType').p = [('S', b'ByPolygon')]; y.al('Smoothing').p = [('i', np.ones(len(T), int))]
        n = g.al('LayerElementNormal'); assert n.al('MappingInformationType').p[0][1] == b'ByPolygonVertex', n.al('MappingInformationType').p; n.al('Normals').p = [('d', N[T].reshape(-1))]
        if n.al('NormalsW'): n.al('NormalsW').p = [('d', np.zeros(T.size))]
        if n.al('NormalsIndex'): n.al('NormalsIndex').p = [('i', np.arange(T.size))]
        u = g.al('LayerElementUV'); f = Uv.reshape(-1, 2); f, ix = np.unique(np.round(f, 6), axis=0, return_inverse=True); u.al('UV').p = [('d', f.reshape(-1))]; u.al('UVIndex').p = [('i', ix.reshape(-1))]; m = g.al('LayerElementMaterial'); m.al('MappingInformationType').p = [('S', b'AllSame')]; m.al('Materials').p = [('i', np.zeros(1, int))]
        for did in U[gid]:
            d = kim[did]
            if d.p[2][1] == b'Skin':
                gor = set()
                for cid in U[did]:
                    c = kim[cid]; b = next(kemik[k] for k in U[cid] if k in kemik); w = W[:, kur.AD_K.index(b)] if b in kur.AD_K else np.zeros(len(V)); ix = np.where(w > 1e-4)[0]; gor.add(b); c.c = [x for x in c.c if x.n not in ('Indexes', 'Weights')]; i = next(j for j, x in enumerate(c.c) if x.n == 'Transform')
                    if len(ix): c.c[i:i] = [D('Indexes', [('i', ix)], None), D('Weights', [('d', w[ix])], None)]
                assert not [b for j, b in enumerate(kur.AD_K) if W[:, j].max() > 1e-4 and b not in gor]
            elif d.p[2][1] == b'BlendShape':
                for cid in U[did]:
                    k = kim[cid]; s = next(kim[j] for j in U[cid] if kim[j].n == 'Geometry'); a = isim(s); dv = S[a]; ix = np.where(np.abs(dv).max(1) > 1e-7)[0]; s.al('Indexes').p = [('i', ix)]; s.al('Vertices').p = [('d', dv[ix].reshape(-1))]; s.al('Normals').p = [('d', np.zeros(len(ix) * 3))]; k.al('FullWeights').p = [('d', np.full(len(k.al('FullWeights').p[0][1]) if len(k.al('FullWeights').p[0][1]) == 1 else len(ix), 100.))]
                R['anahtar'] = len(U[did])
        R[et] = len(T)
    return R
if __name__ == '__main__':
    for ad in sys.argv[1:] or ONEK:
        yol = kur.KAR + ad + '.fbx'; b, K, son = oku(yol); P, S = kur.kur(ad, True); R = degistir(K, ad, P, S); im = boya.atlas(ad); im.save(kur.KAR + ad + '_govde.png', optimize=True); print(ad, R, os.path.getsize(yol), '→', yaz(yol, b, K, son), os.path.getsize(kur.KAR + ad + '_govde.png'))
        kd = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../sprint/kol_dikis.py'); subprocess.run([sys.executable, '-I', kd, yol, yol, os.devnull], check=True)
