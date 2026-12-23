# Şapkaların başı: her bedenin baş yüzeyi, saçın kapladığı yer, uydurma ve önizleme (2026-12-22). Oyundaki eşi Game/SapkaAg.cs.
# Çerçeve saçlarla aynı: birim baş (Aksesuar.Kur; y yukarı, z ön, x figürün sağı, bant y=0), merkez MER. Şapka Sprint başında bir kez
# modellenir; köşe, merkezden baktığı yöndeki baş yüzeyinin farkı kadar taşınır. İki sınıf köşe var:
#   baş (pay 0)  : saç şapkanın altında yatar (SacAg kip 1), yalnız bedenin farkı eklenir
#   saç (pay 1)  : bant ve kulak: takılı saçın o yöndeki yüksekliği de eklenir, bant saçın içinden geçmez
#   halka (pay 2): taç: saç yüksekliğinin çevre ortalaması eklenir, halka yuvarlak kalır
#   çarşaf (pay 3): baş gibi; Tüycük'te bedenin farkı çevre boyunca ortalanır, hamamböceğinde sert gibi büyür (2026-12-23)
#   sert (pay 4)  : tencere, fes, kavuk, kek, pervaneli bere: başın 68° enine göre kalıp olarak büyür, biçimi hiç değişmez
# Katı parça (kulak, boynuz, taş) çapasıyla birlikte kayar, biçimi bozulmaz.
#   python3 bas.py → Resources/karakter/aks/sapka_beden.bytes
import os, sys, struct, functools, numpy as np
from beden import *
from beden import yonler as _y
sys.path.insert(0, os.path.join(B, '..', 'sprint', 'dolap'))
import kitap
from kitap import MER
P_, A_ = 31, 48; PMB = .72 * np.pi; INSAN = ['oyuncak', 'oyuncak_kadin', 'oyuncak_guclu', 'oyuncak_uzun']
def yonb(): p, a = np.meshgrid(np.arange(P_) * PMB / (P_ - 1), np.arange(A_) * 2 * np.pi / A_, indexing='ij'); return np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1)
def ornekb(R, d):
    d = np.asarray(d, float); x = (np.arctan2(d[..., 0], d[..., 2]) / (2 * np.pi)) % 1. * A_; y = np.clip(np.arccos(np.clip(d[..., 1], -1, 1)) / PMB * (P_ - 1), 0, P_ - 1.001); i = np.floor(x).astype(int) % A_; k = (i + 1) % A_; j = np.floor(y).astype(int); f = x - np.floor(x); g = y - j
    return (R[j, i] * (1 - f) + R[j, k] * f) * (1 - g) + (R[j + 1, i] * (1 - f) + R[j + 1, k] * f) * g
def _isin(P, D, c):
    A, e1, e2 = P[:, 0] - c, P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]; R = np.full(len(D), np.nan)
    for i, d in enumerate(D):
        h = np.cross(d, e2); det = (e1 * h).sum(1); ok = abs(det) > 1e-12; iv = np.where(ok, 1 / np.where(ok, det, 1), 0); s = -A; u = (s * h).sum(1) * iv; q = np.cross(s, e1); v = (q @ d) * iv; r = (e2 * q).sum(1) * iv; r = r[ok & (u >= -1e-4) & (v >= -1e-4) & (u + v <= 1.0002) & (r > 0)]
        if len(r): R[i] = r.max()
    return R
def _es(R): return (R + R[:, (-np.arange(R.shape[1])) % R.shape[1]]) / 2
def _yum(R, a=.7, b=1.2):
    from scipy.ndimage import gaussian_filter as g; return g(R, (a, b), mode=('nearest', 'wrap'))
TUY_TEPE = .70; _DY = {}
def bas_dy(t): bas_yuzey(t); return _DY.get(t, 0.)
@functools.lru_cache(None)
def bas_yuzey(t):   # maskotta kulak ve anten sayılmaz (şapka takılınca gizlenir)
    if t in INSAN:
        import beden as _b; from importlib.machinery import SourceFileLoader as L
        bd = L('sac_beden', os.path.join(B, '..', 'sprint', 'dolap', 'beden.py')).load_module(); D = yonb().reshape(-1, 3); v = bd.veri(); return _es((bd.ornek(v['S'], D) + (bd.ornek(v[t][0], D) if t != 'oyuncak' else 0)).reshape(P_, A_))
    m = model(t); M = np.linalg.inv(kemik(m, 'head', m.idle) @ bas_cerceve(t)); T = []
    for a in beden_parca(m):
        if a.split('__')[-1] in ('kulak', 'bant', 'raket') or a.startswith('raket') or 'kol' in a: continue
        V = poz(m, a, m.idle) @ M[:3, :3].T + M[:3, 3]; q = V[m.geo[a]['vi'][m.geo[a]['T']]]; c = q.mean(1); T.append(q[(abs(c[:, 0]) < 1.5) & (c[:, 1] > -1.9)])
    P = np.concatenate(T); D = yonb(); ust = P[..., 1].max() if t != 'tuycuk' else TUY_TEPE; dy = ust - .72 + (.18 if t != 'tuycuk' else 0)      # maskotun başı yuvarlak ve merkezi alçak: tablo o kadar aşağıdan ölçülür
    R = _isin(P, D.reshape(-1, 3), MER + [0, dy, 0]).reshape(P_, A_); R = np.where(np.isnan(R), np.nanmean(R), R); R[0] = R[0].mean()
    if t == 'tuycuk': k = int(np.ceil(np.radians(52) / PMB * (P_ - 1))); g = np.linspace(0, 1, k)[:, None]; R[:k] = (.97 * (1 - g ** 2) + R[k].mean() * g ** 2)     # tepedeki tüy tutamı şapkayı itmez
    if t.startswith('hamambocegi'): from scipy.ndimage import maximum_filter as mx; R = mx(R, (3, 5), mode=('nearest', 'wrap'))      # göz kapakları tepeden taşar: şapka onların da üstünden geçsin (2026-12-23)
    _DY[t] = dy; return _yum(np.maximum(_es(R), _yum(_es(R))))
S0 = bas_yuzey('oyuncak')
def Sb(d): return ornekb(S0, d)
def yuzb(az, po, h=0.):   # derece
    a, p = np.radians(az), np.radians(po); d = np.stack(np.broadcast_arrays(np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)), -1); return MER + d * (Sb(d) + h)[..., None]
def _sprint_sac(t):
    m = model(t); M = np.linalg.inv(kemik(m, 'head', m.idle) @ bas_cerceve(t)); a = [x for x in m.geo if x.endswith('__sac') and x.startswith('sac_sprint')]
    return np.concatenate([(poz(m, x, m.idle) @ M[:3, :3].T + M[:3, 3]) for x in a]) if a else None
def _sac_tablo(X, R):   # köşelerden yön tablosu: gözün en yükseği, boşluk komşudan; sonra yumuşak
    from scipy.ndimage import maximum_filter as mx
    w = X - MER; r = np.linalg.norm(w, axis=1); d = w / r[:, None]; e = r - ornekb(R, d); p = np.arccos(np.clip(d[:, 1], -1, 1)) / PMB * (P_ - 1); a = (np.arctan2(d[:, 0], d[:, 2]) / (2 * np.pi)) % 1 * A_; i = np.round(p).astype(int); k = np.round(a).astype(int) % A_; H = np.zeros((P_, A_)); ok = i < P_; np.maximum.at(H, (i[ok], k[ok]), e[ok]); H[:2] = H[:2].max()
    return _kutu(mx(H, (3, 3), mode=('nearest', 'wrap')))
def _kutu(H, n=2):   # C# ile aynı 1-2-1 süzgeç
    for _ in range(n): H = (np.roll(H, 1, 1) + 2 * H + np.roll(H, -1, 1)) / 4; Q = np.vstack([H[:1], H, H[-1:]]); H = (Q[:-2] + 2 * Q[1:-1] + Q[2:]) / 4
    return H
ACIK = set("kedi kulaklik tavsan seytan tac hale simit ufo geyik isik_tac cicek_tac tek_boynuz".split()); TEPE = set("kaktus ordek hediye_sapka kardan_sapka cam_agaci orumcek kurbaga".split()); TAM = set("sovalye demir ayi kapson hayalet balkabagi kirmizi_baslik".split())
YATAR = set("kisa yan kazima mullet orgu kut_bob dalgali perde kase iki_orgu kivircik geriye".split())
def sac_sec(sac, sp):   # SacAg.Sec: (ağ, kip, Sprint parçası görünür)
    if sac == 'kel': return None, 0, False
    if sp in ACIK and (sac in YATAR or sac == 'sprint'): return (None, 0, True) if sac == 'sprint' else (sac, 0, False)
    if sac in YATAR and sp not in TAM: return sac, (2 if sp in TEPE else 3), False
    if sac == 'atkuyrugu' and sp not in TAM | ACIK | TEPE: return 'alt_kuyruk', 3, False      # kuyruk ensede toplanır, şapkanın altından iner
    return ('alt', 0, False) if sp in TAM else ('kisa', 0 if sp in ACIK else 2 if sp in TEPE else 3, False)      # örtülmeyen ensede kısa kesimin dokulu tutamları
def _yat(V, t, bd):   # kip 3 (yeni şapkalar): saç yalnız şapkanın içinde yatar, kenarın altında kendi dolgunluğunda kalır
    w = V - MER; r = np.linalg.norm(w, axis=1); d = w / np.maximum(r, 1e-6)[:, None]; D = bd.veri(); r = r - np.maximum(0, r - bd.ornek(D['S'], d) - .045) * sm(-.26, -.06, V[:, 1])
    return MER + d * (r + (bd.ornek(D[t][0], d) if t != 'oyuncak' else 0))[:, None]
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
@functools.lru_cache(None)
def sac_ag(ad, t, kip):
    from importlib.machinery import SourceFileLoader as L
    bd = L('sac_beden', os.path.join(B, '..', 'sprint', 'dolap', 'beden.py')).load_module(); V, N, U, L_, ne = kitap.oku(AKS + 's_%s.bytes' % ad); return _yat(V, t, bd) if kip == 3 else bd.uygula(V.copy(), ne, t, False, kip), N, U, L_
@functools.lru_cache(None)
def sac_yuk(sac, sp, t):
    if t not in INSAN: return np.zeros((P_, A_))
    ad, kip, spr = sac_sec(sac, sp); R = bas_yuzey(t)
    if spr: X = _sprint_sac(t); return _sac_tablo(X, R) if X is not None else np.zeros((P_, A_))
    return _sac_tablo(sac_ag(ad, t, kip)[0], R) if ad else np.zeros((P_, A_))
def halka(H): return np.repeat((.5 * H.mean(1) + .5 * H.max(1))[:, None], A_, 1)
KUMAS = ('kapson', 'kirmizi_baslik')      # hamamböceğinde kumaş başlık baş yüzeyini izler; öbür örten şapkalar ve taç kalıp olarak büyür, gözün biçimiyle bükülmez (SapkaAg.Yap ile aynı, 2026-12-23)
def uydurb(V, cap, W, t, H, sp=None):
    """V: Sprint ölçüsünde köşeler; W (n, 3+): 1. sütun saç payı, 2. sütun halka payı; cap: None ya da çapa"""
    R = bas_yuzey(t); q = (V if cap is None else cap[None]) - MER; r = np.maximum(np.linalg.norm(q, axis=1), 1e-9); d = q / r[:, None]; w = W if cap is None else W[:1]; k = ornekb(R, d) - ornekb(S0, d) + ornekb(H, d) * w[:, 1] + ornekb(halka(H), d) * w[:, 2]; 
    ham = t.startswith('hamambocegi'); kal = ham and sp not in KUMAS and not (W[:, 1] > 0).any(); ince = kal and not (W.shape[1] > 4 and (W[:, 3:5] > 0).any())
    if kal or W.shape[1] > 4 and (W[:, 3:5] > 0).any():
        W = W if W.shape[1] > 4 else np.pad(W, ((0, 0), (0, 5 - W.shape[1]))); w = W if cap is None else W[:1]; F = halka(R - S0); k = np.where((w[:, 3] > 0) & (t == 'tuycuk'), ornekb(F, d), k)      # çarşaf Tüycük'te çepeçevre aynı genişler, yoksa sırtı açılır
        if (W[:, 4] > 0).all() or ham:      # sert şapka, hamamböceğinde çarşaf da: kalıp olarak büyür. Göz kapakları ve gözler açıkta kalsın diye maskotta biraz yukarıda
            o = 1 + ornekb(F, SERT) * SERT[0] / .98 + (.05 if t == 'oyuncak_uzun' else .04 if ham else 0) + (.10 if ham and (W[:, 3] > 0).any() else .05 if ince else 0); oy = 1 + (o - 1) * .5 if ince else 1; return V * [o, oy, o] + [0, ornekb(F, np.array([0, 1., 0])) + bas_dy(t) + (.06 if ince else 0) + (.38 if t == 'hamambocegi_erkek' else .28 if ham else 0 if t in INSAN or t == 'tuycuk' else .06), 0]
    return V + d * k[:, None] + [0, bas_dy(t), 0]
SERT = np.array([np.sin(np.radians(68)), np.cos(np.radians(68)), 0])
TUYCUK_KISA = {'balkabagi': .62, 'kirmizi_baslik': .65, 'kapson': .65}      # Tüycük'ün başı gövdesidir: başı tümden örten üç başlık gözlerin üstünde biter, omuz yakası (y < -.66) takılmaz (SapkaAg.Yap ile aynı)
TUY_KALIR = set("kedi kulaklik tavsan seytan tac hale simit geyik isik_tac cicek_tac tek_boynuz cp_bas cp_tuytaci".split())      # Tüycük'ün tepe tüyü yalnız bu açık şapkalarda görünür, öbürlerinde gizlenir (SapkaAg.Tuysuz)
def tuysuz(m):   # tepedeki üç tüy: forma ağının en küçük adaları
    a = [x for x in m.geo if x.endswith('__forma')][0]; g = m.geo[a]; F = g['vi'][g['T']]; p = np.arange(F.max() + 1)
    def kok(x):
        while p[x] != x: p[x] = p[p[x]]; x = p[x]
        return x
    for t_ in F: p[kok(t_[0])] = kok(t_[1]); p[kok(t_[1])] = kok(t_[2])
    k = np.array([kok(t_[0]) for t_ in F]); _, i, n = np.unique(k, return_inverse=True, return_counts=True); return a, g['T'][n[i] >= len(F) / 12]
def kisalt(sp, t, V):
    k = TUYCUK_KISA.get(sp) if t == 'tuycuk' else None; return V if k is None or V is None else np.where(np.arange(3) == 1, .72 + (V - .72) * k, V)
def yakasiz(sp, t, V, T): return T if t != 'tuycuk' or sp not in ('kirmizi_baslik', 'kapson') else T[(V[T][:, :, 1] > -.66).any(1)]
def yaz():
    b = b'BSH1' + struct.pack('<BBB', len(BEDEN), P_, A_); i16 = lambda a: np.round(np.asarray(a) * 8192).astype('<i2').tobytes(); b += i16(S0)
    for t in BEDEN: b += t.encode().ljust(20, b'\0') + struct.pack('<f', bas_dy(t)) + i16(bas_yuzey(t)); assert bas_yuzey(t).max() < 3.99, t
    L = [t for t in INSAN if _sprint_sac(t) is not None]; b += struct.pack('<B', len(L))
    for t in L: b += t.encode().ljust(20, b'\0') + i16(_sac_tablo(_sprint_sac(t), bas_yuzey(t)))
    open(os.path.join(AKS, 'sapka_beden.bytes'), 'wb').write(b); return len(b), L
if __name__ == '__main__': print(yaz())
