# Dışa yazıcı: python3 disa.py [mod.fn …]  → Resources/karakter/aks/<id>.bytes (BSA4), sirt_<id>.png + _n.png; --beden: aks/sirt_beden.bytes
# BSA4 ve BSG1 biçimi Core/SirtKalip.cs başında; okuyan ve bedene uyduran da orası.
import os; os.environ['OMP_NUM_THREADS'] = '1'
import sys, struct, importlib, numpy as np
from multiprocessing import Pool
B = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, B)
from beden import *; from kalip import tablo, C0, R0, KEMIK, deri_agirlik; import giydir
from sade import sade
from paket import paketle
HEPSI = ['pelerin.' + x for x in ('gezgin', 'kurk_pelerin', 'sovalye', 'yildizli', 'golge', 'ruh')] + ['esya.' + x for x in ('yarasa', 'ejderha', 'melek', 'kelebek', 'tavus', 'jetpack', 'kaplumbaga', 'cuval', 'lolipop', 'saz')] + ['kol.' + x for x in ('dur', 'celenk', 'dev_yuzuk', 'donut', 'tuy_kalkan')] + ['bel.' + x for x in ('tutu', 'yaprak_etek', 'ejderha_kuyruk', 'havlu')] + ['ayak.' + x for x in ('kanvas', 'ordek_terlik', 'paten')] + ['ayak2.' + x for x in ('tombul_taban', 'cizme', 'yuksek_bilek', 'takunya', 'elf')] + ['ayak3.' + x for x in ('kabak_pabuc', 'tavsan_patik', 'dinozor', 'yayli', 'roket', 'bulut_taban', 'ayk_hafif', 'ayk_yastik', 'ayk_bilekli', 'ayk_karbon')]
SAPKA = {'sapka1': ('kep', 'kep_ters', 'buyucu', 'sovalye'), 'sapka2': ('bere', 'mantar', 'yildiz', 'kemik_buyucu', 'kapson', 'kirmizi_baslik', 'demir'), 'sapka3': ('kedi', 'tavsan', 'tac', 'kulaklik', 'cicek_tac', 'tek_boynuz', 'kurbaga', 'balkabagi', 'dondurma', 'dev_tuy', 'top_sapka'), 'sapka4': ('hasir', 'sombrero', 'viking', 'noel_sapka'), 'sapka5': ('isik_tac', 'geyik'), 'sapka6': ('ayi', 'seytan', 'boynuz', 'hale', 'pervane', 'tencere', 'kaktus', 'ordek', 'simit'),
         'sapka7': ('ufo', 'hediye_sapka', 'kardan_sapka', 'cam_agaci', 'orumcek', 'hayalet', 'fes', 'kavuk', 'cupcake')}
HEPSI += ['esya2.' + x for x in ('top_tupu', 'kurma', 'balon', 'seker_baston', 'havai_fisek', 'cam_sirt', 'supurge', 'fasulye', 'davul', 'yelpaze', 'raket_canta')]
HEPSI += ['kol2.' + x for x in ('kapak', 'kalkan', 'pizza', 'yildiz_kalkan', 'kurabiye', 'kar_tanesi', 'kabak_kalkan', 'ag_kalkan', 'ugur_bocegi', 'tef', 'kilim')] + ['bel2.' + x for x in ('noel_kemer', 'seytan_kuyruk', 'simit_bel', 'kedi_kuyruk', 'kazan', 'obi', 'pullu_kusak', 'kilt', 'makaron_kusak')]
HEPSI += [m + '.' + ('yildiz_sapka' if x == 'yildiz' else x) for m, L in SAPKA.items() for x in L]
def sapka_urun(ad): m = next(m for m, L in SAPKA.items() if ad in L); return getattr(importlib.import_module(m), 'yildiz_sapka' if ad == 'yildiz' else ad)()
def f32(a): return np.asarray(a, '<f4').tobytes()
def guvenli(N, V, T):
    """Sıfır normal ekranda NaN olur, son işlem onu siyah lekeye büyütür (Çiçek taç, Balkabağı, 2026-12-23). Üst üste iki yüzün sıfırladığı
    köşe kendi yüzünün normalini alır; bir üçgende birbirine tam karşı bakan iki normal ortak yana 14° eğilir, ara değer sıfırdan geçmez."""
    from kalip import normal
    N = N.copy(); L = lambda a: np.linalg.norm(a, axis=-1); M = normal(V, T, False); z = L(N) < .5; N[z] = M[z]; N[L(N) < .5] = (0, 1, 0); N /= L(N)[:, None]
    for _ in range(4):
        k = 0
        for a, b in ((0, 1), (1, 2), (2, 0)):
            for i, j in T[(N[T[:, a]] * N[T[:, b]]).sum(1) < -.985][:, (a, b)]:
                if N[i] @ N[j] > -.985: continue
                p = np.cross(N[i], V[j] - V[i]); p = p if L(p) > 1e-6 else np.cross(N[i], (0, 1, .1)); p /= L(p); k += 1
                for q in (i, j): N[q] += .25 * p; N[q] /= L(N[q])
        if not k: break
    return N
def yaz(ad):
    mod, fn = ad.split('.'); u = getattr(importlib.import_module(mod), fn)(); ay = mod.startswith('ayak'); sp = mod.startswith('sapka'); u.p.sort(key=lambda p: not p.get('boya', False)); by = sum(len(p['T']) for p in u.p if p.get('boya')); W, T, U, o = giydir._birlestir(u); V = np.concatenate([p['V'] for p in u.p]); n = len(V)
    from kalip import normal
    N = normal(V, T); caps = [np.array(u.kanat['kok'], float)] if u.kanat and u.kanat.get('kok') and any(p['cap'] is not None and np.ndim(p['cap']) > 1 for p in u.p) else []; ci = np.full(n, 255, np.uint8)
    for p, a in zip(u.p, o):
        s = slice(a, a + len(p['V']))
        if p['N'] is not None: N[s] = p['N']
        if p['cap'] is not None:
            Q, no = np.unique(np.round(np.atleast_2d(p['cap']), 6), axis=0, return_inverse=True); ko = []
            for q in Q:
                k = next((i for i, c in enumerate(caps) if np.allclose(c, q)), None)
                if k is None: caps.append(q); k = len(caps) - 1
                ko.append(k)
            assert len(caps) < 255, u.id; ci[s] = np.array(ko)[no.ravel()]
    ix = np.argsort(-W, 1, kind='stable')[:, :4]; w = np.take_along_axis(W, ix, 1); w = w / w.sum(1, keepdims=True); q = np.floor(w * 255).astype(int); q[:, 0] += 255 - q.sum(1); ix = np.where(q > 0, ix, 0)
    lo, hi = V.min(0), V.max(0); sat = 0 if u.dugum is None else u.dugum.shape[0] - 1; kn = {None: 0, 0: 1, 1: 2}[u.kanat.get('tur') if u.kanat else None]; kn = 3 if u.id == 'kelebek_kanat' else kn
    N = guvenli(N, V, T)
    b = b'BSA4' + struct.pack('<BHHBBB', 2 if mod.startswith('kol') else 5 if sp else 4 if ay else 3 if getattr(u, 'bacak', 0) else 1, n, len(T), len(caps), sat, kn) + f32(lo) + f32(hi) + np.round((V - lo) / (hi - lo) * 65535).astype('<u2').tobytes() + np.round(N * 127).astype(np.int8).tobytes() + np.round(np.clip(U, 0, 1) * 65535).astype('<u2').tobytes() + ci.tobytes() + np.concatenate([ix.astype(np.uint8), q.astype(np.uint8)], 1).tobytes() + T.astype('<u2').tobytes()
    for c in caps: b += f32(c)
    if sat:
        D = deri_agirlik(u.dugum[0], .55); oo = np.argsort(-D, 1)[:, :2]; qq = np.take_along_axis(D, oo, 1); qq /= qq.sum(1, keepdims=True); b += f32(u.dugum) + oo.astype(np.uint8).tobytes() + f32(qq)
    if kn: b += f32(u.kanat.get('kok') or {1: (.075, -.06, -.375), 2: (0, -.50, -.47), 3: (.040, -.13, -.40)}[kn])
    # Buradaki %35 yalnız geçicidir: dışa aktardıktan sonra "python3 sade_denetle.py --yaz <ad>" görünüşe göre ölçüp yeniden kurar (2026-12-23).
    S = [sade(V, q, W, int(len(q) * .35)) for q in (T[:by], T[by:]) if len(q)]; sb = len(S[0]) if by else 0; S = np.concatenate(S); b += struct.pack('<H', len(S)) + S.astype('<u2').tobytes()      # uzaktaki rakip için seyrek üçgen listesi
    if ay or sp: b += struct.pack('<HHB', by, sb, round(getattr(u, 'parlak', .22) * 255)); assert sp or abs(V[:, 0]).max() < 1, u.id
    assert abs(U - np.clip(U, 0, 1)).max() < 1e-3, (u.id, U.min(), U.max())
    b = paketle(b); open(os.path.join(AKS, u.id + '.bytes'), 'wb').write(b); y = os.path.join(KAR, 'sirt_' + u.id); u.t.kaydet(y + '.png', y + '_n.png', nboy=256); return u.id, n, len(T), len(S), len(b), len(caps), os.path.getsize(y + '.png'), os.path.getsize(y + '_n.png')
def beden():
    from kumas import uzuv_yaricap; b = b'BSG1' + struct.pack('<BBBf', len(BEDEN), PO, AZ, PM) + f32(C0) + np.round(R0 * 8192).astype('<i2').tobytes()
    for t in BEDEN: c, R, ky = tablo(t); assert R.max() < 3.99, (t, R.max()); b += t.encode().ljust(20, b'\0') + f32(c) + f32([ky]) + np.round(R * 8192).astype('<i2').tobytes() + f32(np.r_[uzuv_yaricap(t), .10])
    open(os.path.join(AKS, 'sirt_beden.bytes'), 'wb').write(b); return 'sirt_beden', len(b)
if __name__ == '__main__':
    a = sys.argv[1:]
    if not a or '--beden' in a: print(beden())
    with Pool(4) as P: [print(r) for r in P.imap(yaz, [x for x in a if x != '--beden'] or ([] if '--beden' in a else HEPSI))]
