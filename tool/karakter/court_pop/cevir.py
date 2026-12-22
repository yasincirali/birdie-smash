# Court Pop paketi → Resources/karakter/aks/cp_*.bytes (BSA2) + cp_renk.png + tepe tablosu (2026-12-22, yasin: "Bunlarla yeni skinleri de ekleyebiliyor musun").
# Kullanım: python3 -I tool/karakter/court_pop/cevir.py <CourtPop_Skinned.fbx> <CourtPop.png> <catalog.json>
# 1) Hiçbir yönden görünmeyen üçgen atılır (260 yön, 900 px, arka yüzler elenmiş; saç ve bıyıkta kafa derisi de örter): biçim değişmez,
#    saçlarda üçgenin yarısından fazlası iç içe geçmiş tutamların içindeydi.
# 2) Kafa kemiğinin dinlenme pozu oyunla birebir aynı (denetlenir): ağ oyuncak.fbx'in "idle" ilk karesindeki birim baş çerçevesine çevrilir, böylece
#    Aksesuar.Kur onu Sprint'te paketteki yerine, öteki tiplerde o tipin başına oranla oturtur.
# 3) Vak Vak ve Tüy Tacı saçın tepesine oturur: her saç için tepe noktası (karakter.json sac_model[].tepe) yazdırılır.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import ortak
from ortak import *
import shutil
from multiprocessing import Pool
def _g(a): return gorunen(*a)
def gorunen(p, kafa):
    n = len(p['T']); say = np.zeros(n, int); sc = Sahne(); t = sc.duz((255,) * 3); V = p['V'][p['vi']][p['T']]; sc.ekle('p', V, p['N'][p['T']], None, t, True)
    if kafa is not None: sc.ekle('k', kafa, None, None, t)
    W = V.reshape(-1, 3); c = (W.min(0) + W.max(0)) / 2; b = np.linalg.norm(np.ptp(W, 0)) * 1.02; Y = 260
    for i in range(Y):
        z = 1 - 2 * (i + .5) / Y; r = np.sqrt(1 - z * z); a = np.pi * i * (np.sqrt(5) - 1) * 2 / 2
        I = sc.ciz(c + np.array([r * np.cos(a), r * np.sin(a), z]), c, b, 900, 900, 1, kimlik=True, up=(0, 0, 1) if abs(z) < .95 else (0, 1, 0)); I = I[(I >= 0) & (I < n)]; say += np.bincount(I, minlength=n)
    return say > 0
def yukseklik(V, T, cx, cy, r, n=25):
    g = np.linspace(-r, r, n); X, Y = np.meshgrid(cx + g, cy + g); H = np.full(X.shape, -9.); t = V[T]; lo, hi = t[..., :2].min(1), t[..., :2].max(1)
    for p, q, s in t[(lo[:, 0] < cx + r) & (hi[:, 0] > cx - r) & (lo[:, 1] < cy + r) & (hi[:, 1] > cy - r)]:
        D = (q[1] - s[1]) * (p[0] - s[0]) + (s[0] - q[0]) * (p[1] - s[1])
        if abs(D) < 1e-14: continue
        u = ((q[1] - s[1]) * (X - s[0]) + (s[0] - q[0]) * (Y - s[1])) / D; v = ((s[1] - p[1]) * (X - s[0]) + (p[0] - s[0]) * (Y - s[1])) / D; w = 1 - u - v
        H = np.where((u >= 0) & (v >= 0) & (w >= 0), np.maximum(H, u * p[2] + v * q[2] + w * s[2]), H)
    return H[(X - cx) ** 2 + (Y - cy) ** 2 <= r * r]
YAPRAK = .6   # Ananas Kafa'nın yaprakları (1 = paketteki boy)
TOPUZ = .8    # İkiz Yörünge'nin topuzları (1 = paketteki boy)
def yaprak(V):
    W = np.array(V, float); u = W[:, 2] > 1.09; W[u, 2] = 1.09 + (W[u, 2] - 1.09) * YAPRAK; W[u, :2] *= YAPRAK ** .5; return W
def topuz(V, T):   # yan topuz = kutu ortası |x| > 11,5 cm ve z > 95,5 cm olan bağlı parçalar; başa değdiği yere doğru küçülür
    k = np.unique(np.round(V * 1e5).astype(int), axis=0, return_inverse=True)[1].ravel(); p = list(range(k.max() + 1)); W = V.copy(); sec = np.zeros(len(V), bool)
    def b(x):
        while p[x] != x: p[x] = p[p[x]]; x = p[x]
        return x
    for a, c, d in k[T]: p[b(a)] = b(c); p[b(c)] = b(d)
    c = np.array([b(i) for i in range(len(p))])[k]
    for i in np.unique(c):
        o = (V[c == i].min(0) + V[c == i].max(0)) / 2
        if abs(o[0]) > .115 and o[2] > .955: sec |= c == i
    for y in (-1, 1):
        w = sec & (np.sign(V[:, 0]) == y); q = V[w]; o = np.array([y * np.abs(q[:, 0]).min(), (q[:, 1].min() + q[:, 1].max()) / 2, q[:, 2].min() + .02]); W[w] = o + (q - o) * TOPUZ
    return W
if __name__ == '__main__':
    P, bag = paket(sys.argv[1]); kat = json.load(open(sys.argv[3]))['pieces']; m = Model(KAR + 'oyuncak.fbx', KAR + 'oyuncak_clips.json'); F = m.meta['clips'][0]['first']
    B2W = m.kemik('head', F) @ bag; C = m.cerceve(F); M = np.linalg.inv(C) @ B2W   # Blender m → birim baş
    kb = m.geo['sp_yuz__deri']['cl']['head'][2]; print('kafa bağlama farkı (oyun/paket):', np.abs(kb - bag).max().round(6)); assert np.abs(kb - bag).max() < 1e-3
    def bl(a): W = m.poz(a, F); return (np.linalg.inv(B2W) @ np.c_[W, np.ones(len(W))].T).T[:, :3]
    P['H06']['V'] = yaprak(P['H06']['V']); P['H03']['V'] = topuz(P['H03']['V'], P['H03']['vi'][P['H03']['T']])   # smaç, clear ve backhand drop'ta raket içlerinden geçiyordu (4,5–5 → 2,5 cm)
    g = m.geo['sp_yuz__deri']; YV, YT = bl('sp_yuz__deri'), g['vi'][g['T']]; top = [0, 0]; ortak._lib(); mas = Pool(4).map(_g, [(p, None if k[0] == 'A' else YV[YT]) for k, p in P.items()], 1)
    for (k, p), maske in zip(P.items(), mas):
        if k[0] == 'H':   # tepenin arkasında kabuk kafaya 0,2 mm yakın: ten ince çizgi olarak çıkıyordu (kafa orada paketin ölçtüğünden köşeli); 7 cm'lik yumuşak bölge 3 mm dışa
            o = np.array([0, 0, .9]); d = p['V'] - o; w = np.clip(1 - np.linalg.norm(p['V'] - [0, -.108, .957], axis=1) / .07, 0, 1)
            p['V'] = p['V'] + d / np.linalg.norm(d, axis=1)[:, None] * (.003 * w * w * (3 - 2 * w) * 1.)[:, None]
        T = p['T'][maske]; l, ters = np.unique(T, return_inverse=True); V = p['V'][p['vi'][l]]; N = p['N'][l]; U = p['UV'][l]
        an = np.c_[np.round(V * 1e6), np.round(N * 100), np.round(U * 1e4)]; _, ilk, yer = np.unique(an, axis=0, return_index=True, return_inverse=True); T2 = yer.ravel()[ters.reshape(-1, 3)]
        Vu = (M @ np.c_[V[ilk], np.ones(len(ilk))].T).T[:, :3]; Nu = N[ilk] @ B2W[:3, :3].T @ C[:3, :3]   # normal: çerçevenin eşit olmayan ölçeği oyunda geri uygulanır (M^T)
        if k == 'A07':   # fincanlar kafadan 6 cm taşıyordu, geri koşuda raket ve üstten vuruşta kol içinden geçiyordu: oyunun eski kulaklığı kadar (±1,25) inceltilir
            w = np.abs(Vu[:, 0]) > 1; Vu[w, 0] = np.sign(Vu[w, 0]) * (1 + (np.abs(Vu[w, 0]) - 1) * .5); Nu[w, 0] /= .5
        T2 = T2[:, [0, 2, 1]]   # x sağ, y yukarı, z ön sol elli: sarım ters çevrilir (Unity saat yönü ön yüz)
        fn = np.cross(Vu[T2[:, 1]] - Vu[T2[:, 0]], Vu[T2[:, 2]] - Vu[T2[:, 0]]); uyum = (np.einsum('ij,ij->i', fn, Nu[T2].sum(1)) > 0).mean()
        yaz2(AKS + ID[k] + '.bytes', 0, Vu, Nu, U[ilk], T2); top[0] += len(p['T']); top[1] += len(T2)
        print(k, ID[k], 'üçgen', len(p['T']), '→', len(T2), 'köşe', len(ilk), 'KB', os.path.getsize(AKS + ID[k] + '.bytes') // 1024, 'dışa bakan', round(uyum, 3), 'kutu', Vu.min(0).round(2), Vu.max(0).round(2))
    print('toplam üçgen', top); shutil.copy(sys.argv[2], KAR + 'cp_renk.png')
    # tepe: paketin kendi saçlarında katalogdaki çapa; ötekilerde y = +1 cm'de 4,5 cm'lik tabanın orta yüksekliği − 3 mm. Birim baş farkı: (0,0,1.000 m) çapasından.
    taban = (M @ [0, 0, 1, 1])[:3]; birim = lambda a: [round(float(x), 3) + 0. for x in ((M @ [*a, 1])[:3] - taban)]; veri = json.load(open(os.path.join(KOK, 'tool', 'veri', 'karakter.json')))
    for o in veri['sac_model']:   # tel dokulu s_* saçlar: tepe.py
        if (o.get('aks') or '').startswith('s_'): continue
        kod = [k for k, v in ID.items() if v == o.get('aks')]
        if kod: a = np.array(kat[kod[0]]['anchor']) * .001; a = yaprak(a[None])[0] if kod[0] == 'H06' else a
        else:
            H = yukseklik(YV, YT, 0, .01, .045)
            if o.get('varlik'): s = m.geo['sac_' + o['varlik'] + '__sac']; H = np.maximum(H, yukseklik(bl('sac_' + o['varlik'] + '__sac'), s['vi'][s['T']], 0, .01, .045))
            if o.get('aks'): V, _, _, T, _ = oku2(AKS + o['aks'] + '.bytes'); V = (np.linalg.inv(M) @ np.c_[V, np.ones(len(V))].T).T[:, :3]; H = np.maximum(H, yukseklik(V, T, 0, .01, .045))
            a = np.array([0, .01, np.median(H) - .003])
        print('tepe', o['id'], birim(a))
