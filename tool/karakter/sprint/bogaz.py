# Boğazın kafa ağırlığı (2026-12-24): python3 -I bogaz.py <giriş.fbx> <gövde ağı> <çıktı.fbx> <rapor.json>   (Güçlü; Uzun'da da çalışır)
# Baş arkaya yatınca boynun üst sırası başla birlikte dönüp yukarı bakıyor, hemen üstündeki çene altı ise öne bakıyordu: ağırlık çene–boyun
# köşesinin altında bitiyor, köşenin kendisi (90°) açılmıyordu. Smaçta çenenin altında sert bir ışık çizgisi bundan çıkıyordu.
# Burada ağırlık boynun tabanından çene ucuna deri boyunca düzgün artar (harmonik çözüm); boğaz gerilince köşe açılır.
# Dosya Blender'dan geçmez: yalnız gövde ağının deri ağırlıkları yazılır. Köşe, üçgen, normal, UV, şekil anahtarı ve klip baytı değişmez.
import sys, json, struct, zlib, numpy as np, scipy.sparse as sp, scipy.sparse.linalg as sl
GUC = .6         # çözüme doğru ne kadar gidilir (1: tam; tamı boğazı içeri çökertiyor)
TUR = 4          # çözümden sonraki komşu ortalaması
ALT, UST, OMURGA, BAS = 1.092, .66, 1.144, 1.12   # ön orta sırada (m): omurga payı ALT'ta UST'tan OMURGA'da 0'a iner, baş payı BAS'ta başlar, çene–boyun köşesinde tam
BOY = 1.75       # model birimi → oyunda metre

# --- FBX ikili ağacı: değişmeyen düğümün baytı olduğu gibi geri yazılır
class D:
    __slots__ = ('ad', 'say', 'oz', 'cocuk', 'son')
def oku(b):
    v = struct.unpack_from('<I', b, 23)[0]; uz = v >= 7500; H = '<QQQB' if uz else '<IIIB'; hn = struct.calcsize(H)
    def dugum(p):
        e, n, l, k = struct.unpack_from(H, b, p); q = p + hn
        if e == 0: return None, q
        d = D(); d.ad = b[q:q + k]; q += k; d.say, d.oz = n, b[q:q + l]; q += l; d.cocuk = []; d.son = False
        while q < e:
            c, q = dugum(q)
            if c is None: d.son = True; break
            d.cocuk.append(c)
        assert q == e; return d, q
    p, L = 27, []
    while True:
        d, p = dugum(p)
        if d is None: return L, b[:27], b[p:], H
        L.append(d)
def yaz(L, bas, son, H):
    hn = struct.calcsize(H); o = bytearray(bas)
    def f(d):
        p = len(o); o.extend(b'\0' * hn); o.extend(d.ad); o.extend(d.oz)
        for c in d.cocuk: f(c)
        if d.son: o.extend(b'\0' * hn)
        struct.pack_into(H, o, p, len(o), d.say, len(d.oz), len(d.ad))
    for d in L: f(d)
    o.extend(b'\0' * hn); o.extend(son[:20]); d = -len(o) % 16 or 16; o.extend(b'\0' * d); o.extend(son[-140:]); return bytes(o)   # dosya sonu: kimlik, 16'ya hizalama, sürüm ve imza
TIP = {b'd': 'f8', b'f': 'f4', b'i': 'i4', b'l': 'i8'}
def dizi(d):
    t = d.oz[:1]; n, enc, l = struct.unpack_from('<III', d.oz, 1); h = d.oz[13:13 + l]; return np.frombuffer(zlib.decompress(h) if enc else h, '<' + TIP[t], n)
def dizi_yaz(d, a):
    t = d.oz[:1]; h = zlib.compress(np.asarray(a, '<' + TIP[t]).tobytes(), 1); d.oz = t + struct.pack('<III', len(a), 1, len(h)) + h
def ozler(d):
    p, R = 0, []
    for _ in range(d.say):
        t = d.oz[p:p + 1]; p += 1
        if t in b'SR': n = struct.unpack_from('<I', d.oz, p)[0]; R.append(d.oz[p + 4:p + 4 + n]); p += 4 + n
        elif t == b'L': R.append(struct.unpack_from('<q', d.oz, p)[0]); p += 8
        else: R.append(None); break
    return R
def bir(d, ad): return next((c for c in d.cocuk if c.ad == ad), None)

def agirlik(V, T, A, B):
    """V köşe (m), T üçgen, A baş ağırlığı, B boyun ağırlığı -> yeni baş ağırlığı (aynı yerdeki köşeler tek)"""
    _, ilk, wl = np.unique(np.round(V / BOY, 5), axis=0, return_index=True, return_inverse=True); wl = wl.ravel(); P = V[ilk]; a, b = A[ilk], B[ilk]; n = len(P)
    C = wl[T]; C = C[(C[:, 0] != C[:, 1]) & (C[:, 1] != C[:, 2]) & (C[:, 0] != C[:, 2])]; E = np.unique(np.sort(np.concatenate([C[:, [0, 1]], C[:, [1, 2]], C[:, [0, 2]]]), 1), axis=0)
    K = sp.coo_matrix((np.ones(2 * len(E)), (np.r_[E[:, 0], E[:, 1]], np.r_[E[:, 1], E[:, 0]])), shape=(n, n)).tocsr(); K.data[:] = 1
    lab = sp.csgraph.connected_components(K, directed=False)[1]; ten = lab == np.bincount(lab[(a > .1) & (b > .1)]).argmax()   # yaka ve biye ayrı parça
    f = np.cross(P[C[:, 1]] - P[C[:, 0]], P[C[:, 2]] - P[C[:, 0]]); N = np.zeros((n, 3)); [np.add.at(N, C[:, k], f) for k in range(3)]; N /= np.maximum(np.linalg.norm(N, axis=1), 1e-12)[:, None]
    I, J, Q = [], [], []
    for k in range(3):   # kotanjant Laplace
        i, j, o = C[:, k], C[:, (k + 1) % 3], C[:, (k + 2) % 3]; u, v = P[i] - P[o], P[j] - P[o]; c = .5 * np.clip((u * v).sum(1) / np.maximum(np.linalg.norm(np.cross(u, v), axis=1), 1e-9), .05, 5); I += [i, j]; J += [j, i]; Q += [c, c]
    G = sp.coo_matrix((np.concatenate(Q), (np.concatenate(I), np.concatenate(J))), shape=(n, n)).tocsr(); L = (sp.diags(np.asarray(G.sum(1)).ravel()) - G).tocsr()
    # bölge: boynun önü ve çene altı. Kenarı köşe çizgisine göre (çene–boyun köşesi: ağırlığı karışık, öne bakan deride en içerideki yer)
    on = ten & (b > .1) & (a > .5) & (np.abs(P[:, 0]) < .012) & (P[:, 1] > 0); z0 = P[np.nonzero(on)[0][P[on][:, 1].argmin()], 2]
    bol = ten & (P[:, 1] > 0) & (P[:, 2] < z0 + .114) & (a > .03) & (a < .995) & ((N[:, 2] < -.2) | (P[:, 2] < z0 + .034))
    ek = ten & (P[:, 1] > 0) & (P[:, 2] < z0 + .114) & (a > .03) & (a < .995); kn = np.maximum(np.asarray(K.sum(1)).ravel(), 1)
    for _ in range(3): bol |= ek & ((K @ bol.astype(float)) / kn >= .5)   # bölgenin içinde eski ağırlığıyla kalan tek köşe çentik yapar
    f, h = np.nonzero(bol)[0], np.nonzero(~bol)[0]; y = a.copy(); y[f] = sl.spsolve(L[f][:, f].tocsc(), -(L[f][:, h] @ a[h]))
    t = np.clip(P[:, 1] / .05, 0, 1); t = t * t * (3 - 2 * t); y = a + (y - a) * t * GUC; r = np.abs(y - a) > .01; dg = np.maximum(np.asarray(K.sum(1)).ravel(), 1)   # kulak altına doğru eski ağırlığa döner
    for _ in range(TUR): o = (K @ y) / dg; y[r] = .5 * y[r] + .5 * o[r]
    y = np.clip(y, 0, 1); e = ten[E].all(1); return y[wl], ten[wl], dict(kose=int(r.sum()), kose_cizgisi_z=round(float(z0), 3), en_az=round(float((y - a).min()), 2), en_cok=round(float((y - a).max()), 2), komsu_farki=[round(float(np.abs(w[E[e, 0]] - w[E[e, 1]]).max()), 2) for w in (a, y)])

def yumusak(V, T, b, pay=.03):
    """değişen bölgede 1, dışına doğru pay (m) içinde 0'a söner"""
    from scipy.spatial import cKDTree
    u = np.clip(1 - cKDTree(V[b]).query(V)[0] / pay, 0, 1); return u * u * (3 - 2 * u)

def rampa(V, T, W, y, d, ten, z0, hb, bb):
    """Yakadan çeneye: omurga payı boyun boyunca düz çizgiyle biter, baş payı ona az değerek başlar.
    Eskisinde omurga payı yakanın üstünde iki sırada bitiyordu: deri orada basamak yapıyor, dört kemikte yakanın üstünde tırtık görünüyordu (r936, r951, r964).
    Üç kemik birden ağır olsa düşük kalitede (Kalite.cs, TwoBones) sıradan sıraya farklı ikili seçilir, yine basamak çıkar."""
    ob = [j for j in range(W.shape[1]) if j not in (hb, bb)]; o = W[:, ob].sum(1); top = W.sum(1)
    k = np.nonzero(ten & (np.abs(V[:, 0]) < .006) & (V[:, 1] > .1) & (V[:, 2] > z0 - .08) & (V[:, 2] < z0 + .001))[0]   # ön orta sıra: eski omurga payı → yükseklik
    zz, i = np.unique(np.round(V[k, 2], 3), return_inverse=True); oo = np.minimum.accumulate(np.bincount(i, o[k]) / np.bincount(i)); zh = np.interp(-o, -oo, zz)
    s = UST * np.clip((OMURGA - zh) / (OMURGA - ALT), 0, 1); s = np.where(zh <= ALT, o, s); h = y * np.clip((zh - BAS) / (z0 - BAS), 0, 1)
    f = np.clip(V[:, 1] / .05, 0, 1); f = f * f * (3 - 2 * f) * yumusak(V, T, d); f = np.where(ten, f, 0); f[W[:, bb] < 1e-6] = 0
    U = W.copy(); U[:, ob] *= (s / np.maximum(o, 1e-9))[:, None]; U[:, hb] = h; U[:, bb] = np.maximum(top - s - h, 0); U *= (top / np.maximum(U.sum(1), 1e-9))[:, None]
    return W + (U - W) * f[:, None], [[float(a), round(float(b), 2)] for a, b in zip(zz, oo)]

def uc(V, T, W, ek=540):
    from scipy.spatial import cKDTree
    _, wl = np.unique(np.round(V / BOY, 5), axis=0, return_inverse=True); wl = wl.ravel(); C = wl[T]
    lab = sp.csgraph.connected_components(sp.coo_matrix((np.ones(2 * len(C)), (np.r_[C[:, 0], C[:, 0]], np.r_[C[:, 1], C[:, 2]])), shape=(wl.max() + 1,) * 2), directed=False)[1][wl]
    bo = np.bincount(lab); y = np.nonzero(bo[lab] == ek)[0]; t = T[bo[lab[T[:, 0]]] == bo.max()]
    if not len(y): return W, 0
    A = V[t]; n = np.cross(A[:, 1] - A[:, 0], A[:, 2] - A[:, 0]); n /= np.maximum(np.linalg.norm(n, axis=1), 1e-12)[:, None]; m = A.mean(1); ds, j = cKDTree(m).query(V[y], 4)
    d = np.median(((V[y][:, None] - m[j]) * n[j]).sum(2), 1); u = np.clip((-d - .001) / .002, 0, 1) * (ds[:, 0] < .02); u = u * u * (3 - 2 * u); d_, q = cKDTree(V[np.unique(t)]).query(V[y], 4); q = np.unique(t)[q]; w = 1 / np.maximum(d_, 1e-4) ** 2
    Y = (W[q] * (w / w.sum(1, keepdims=True))[..., None]).sum(1); Z = W[y] * (1 - u)[:, None] + Y * u[:, None]; o = np.argsort(-Z, 1)[:, 4:]; np.put_along_axis(Z, o, 0, 1); W = W.copy(); W[y] = Z / Z.sum(1, keepdims=True); return W, int((u > .01).sum())

ADIM = 31        # Unity'nin ağ sıkıştırması (KarakterImport: meshCompression Low) kemik ağırlığını 31'e böler; büyükten küçüğe aşağı yuvarlar, kalanı en küçüğe verir
def kuant(V, T, W, ek=540):
    """Baş–boyun derisinin ve yakanın ağırlıklarını 1/31'in katına yuvarlar (en büyük kalan). Yoksa oyunda binde birlik baş ağırlığı yüzde ona çıkabiliyor,
    köşe 2 cm'ye kadar kayıyordu: dört kemikte yakanın üstündeki tırtık buydu (r974'te oyunun pişmiş köşeleriyle ölçüldü)."""
    _, wl = np.unique(np.round(V / BOY, 5), axis=0, return_inverse=True); wl = wl.ravel(); C = wl[T]
    lab = sp.csgraph.connected_components(sp.coo_matrix((np.ones(2 * len(C)), (np.r_[C[:, 0], C[:, 0]], np.r_[C[:, 1], C[:, 2]])), shape=(wl.max() + 1,) * 2), directed=False)[1][wl]
    bo = np.bincount(lab); y = np.nonzero((bo[lab] == ek) | (lab == bo.argmax()))[0]; w = W[y] / W[y].sum(1, keepdims=True) * ADIM; n = np.floor(w + 1e-6); a = w - n
    for i in range(len(y)):
        k = int(round(ADIM - n[i].sum())); n[i, np.argsort(-a[i], kind='stable')[:k]] += 1
    Z = n + .02 * (n > 0); son = np.where(n > 0, n, 99).argmin(1); i = np.arange(len(y)); Z[i, son] -= Z.sum(1) - ADIM; o = W.copy(); o[y] = Z / ADIM; return o, int((np.abs(o[y] - W[y]).max(1) > 1e-3).sum())

if __name__ == '__main__':
    src, ag, out, rap = sys.argv[1:5]; GUC = float(sys.argv[5]) if len(sys.argv) > 5 else GUC; ham = open(src, 'rb').read(); L, bas, son, H = oku(ham)
    O = next(d for d in L if d.ad == b'Objects').cocuk; BG = [ozler(c) for c in next(d for d in L if d.ad == b'Connections').cocuk]; ust = {}; [ust.setdefault(c[1], []).append(c[2]) for c in BG]
    ID = {ozler(d)[0]: d for d in O if d.say >= 2}; isim = lambda d: ozler(d)[1].split(b'\0')[0].decode()
    geo = next(d for d in O if d.ad == b'Geometry' and isim(d).startswith(ag)); gid = ozler(geo)[0]; V = dizi(bir(geo, b'Vertices')).reshape(-1, 3)
    skin = next(i for i, d in ID.items() if d.ad == b'Deformer' and gid in ust.get(i, []) and ozler(d)[2] == b'Skin'); CL = [ID[i] for i in ID if skin in ust.get(i, []) and ID[i].ad == b'Deformer' and bir(ID[i], b'Indexes') is not None]
    kemik = {}; [kemik.setdefault(c[2], []).append(c[1]) for c in BG]; kad = lambda c: next(isim(ID[k]) for k in kemik[ozler(c)[0]] if ID[k].ad == b'Model')
    p = dizi(bir(geo, b'PolygonVertexIndex')); T = []; s = []
    for i in p.tolist():
        s.append(i if i >= 0 else ~i)
        if i < 0: T += [(s[0], s[k], s[k + 1]) for k in range(1, len(s) - 1)]; s = []
    W = np.zeros((len(V), len(CL)))
    for j, c in enumerate(CL): W[dizi(bir(c, b'Indexes')), j] = dizi(bir(c, b'Weights'))
    AD = [kad(c) for c in CL]; hb, bb = AD.index('head'), AD.index('neck_01')
    X = V * BOY   # x yan, y ön, z yukarı
    y, ten, R = agirlik(X, np.array(T), W[:, hb], W[:, bb]); d = np.abs(y - W[:, hb]) > 1e-4; W2, sira = rampa(X, np.array(T), W, y, d, ten, R['kose_cizgisi_z'], hb, bb); R['sira'] = sira
    # Yakanın içe kıvrılan ucu derinin 4-8 mm altında; deriden ayrı döndüğü için dört kemikle pozda deriden dışarı çıkıyordu (r951). Uç, üstündeki derinin ağırlığını alır.
    W2, R['yaka_ucu'] = uc(X, np.array(T), W2); W2, R['yuvarlanan'] = kuant(X, np.array(T), W2)
    for j, c in enumerate(CL):
        if np.array_equal(W2[:, j], W[:, j]): continue
        i = np.nonzero(W2[:, j] > 1e-6)[0]; dizi_yaz(bir(c, b'Indexes'), i); dizi_yaz(bir(c, b'Weights'), W2[i, j]); R.setdefault('kemik', []).append(AD[j])
    yeni = yaz(L, bas, son, H); open(out, 'wb').write(yeni); R.update(toplam_fark=float(np.abs(W2.sum(1) - W.sum(1)).max()), etki=[int((w > 1e-6).sum(1).max()) for w in (W, W2)]); json.dump(R, open(rap, 'w'), ensure_ascii=False); print(R)
