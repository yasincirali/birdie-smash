# Takılı ürünlerin rallide çizilen sade eşi (dosyanın sonundaki üçgen listesi) tam hâliyle aynı görünüyor mu, ölçer ve yeniden kurar.
# 2026-12-23: %35'e indirilen listelerde top tüpünün borusu delikti, kepin dikişi kırıktı, kilimin bilekliği dolmuştu; oyuncu telefonda
# 340 piksel ve rakip 300 piksel boyunda, fark görünüyor. Liste artık orana göre değil, kaymaya göre seyrelir (sade_ag.c).
#   python3 sade_denetle.py                ölçer, sınırı aşan varsa çıkış 1
#   python3 sade_denetle.py --yaz [ad...]  listeleri yeniden kurar (sınırı geçen en seyrek liste)
#   python3 sade_denetle.py --arit [ad...]  tam listeyi görünüşü bozmadan seyreltir (yakın bakışta en çok bir piksel kayma; katı üründe hiç görünmeyen üçgen de gider); ardından --yaz
# Ölçü: ürün, oyuncunun telefondaki boyunun 3 katında 8 yönden tam ve sade çizilir, telefon pikseline indirilir; rengi 24/255'ten çok
# değişen pikselin ürünün alanına payı. Doku ve düz ışıkla; dikiş kayması ve delik burada görünür. C derleyicisi (cc) ister.
import sys, os, glob, struct, ctypes, subprocess, tempfile, numpy as np
from multiprocessing import Pool
from PIL import Image
BU = os.path.dirname(os.path.abspath(__file__)); P = os.path.join(BU, '../../../unity/BirdieSmash/Assets/Resources/karakter/aks/')
ORT, ENB = .025, .08; AGIR, ORT2, ENB2 = 3500, .04, .10   # ağır kalan (3500 üçgenden çok) üründe biraz geniş sınır
YON = [(0, 50), (35, 50), (-35, 50), (0, 20), (90, 45), (-90, 45), (180, 45), (150, 20)]; W = lambda k, S, b: int(np.linalg.norm(np.ptp(k['v'], axis=0)) * S * 1.02 + 4) * b
PX = {5: 55., 4: 80.}   # birim başına telefon pikseli (r782): şapka baş, ayakkabı ayak, öbürleri omuz ölçüsünde
px = lambda tur: PX.get(tur, 95.); PT = lambda a: a.ctypes.data_as(ctypes.c_void_p); L = None
def kitap():
    global L
    if L is None:
        so = os.path.join(tempfile.gettempdir(), f'sade_ag_{os.getuid()}_{int(os.path.getmtime(BU + "/sade_ag.c"))}.so')
        if not os.path.exists(so): subprocess.check_call(['cc', '-O2', '-shared', '-fPIC', '-o', so + str(os.getpid()), BU + '/sade_ag.c', '-lm']); os.replace(so + str(os.getpid()), so)
        L = ctypes.CDLL(so)
    return L
def dizin(b, p, n, dar):
    if not dar: return np.frombuffer(b, '<u2', n, p).astype(int), p + 2 * n
    o = np.empty(n, int); e = 0
    for i in range(n):
        z = k = 0
        while True:
            c = b[p]; p += 1; z |= (c & 127) << k; k += 7
            if c < 128: break
        e += (z >> 1) ^ -(z & 1); o[i] = e
    return o, p
def yonler(n, k=0): r = np.arange(n); return zip(np.arccos(1 - 2 * (r + .5) / n), np.pi * (1 + 5 ** .5) * r + k)   # küreye eşit yayılmış bakışlar
def yazdizin(t, dar):
    t = [int(x) for x in np.ravel(t)]
    if not dar: return struct.pack(f'<{len(t)}H', *t)
    o = bytearray(); e = 0
    for x in t:
        d = x - e; e = x; z = d * 2 if d >= 0 else -d * 2 - 1
        while z > 127: o.append(z & 127 | 128); z >>= 7
        o.append(z)
    return bytes(o)
def oku(b):   # köşe, üçgen, sade üçgen, sade bölümün başı ve sonu (Core/SirtKalip.Oku ile aynı sıra)
    dar = b[:4] == b'BSA5'; n, tn = struct.unpack('<HH', b[5:9]); cn, satir, kanat = b[9:12]; a = np.array(struct.unpack('<6f', b[12:36])); p = 36
    v = a[:3] + (a[3:] - a[:3]) * np.frombuffer(b, '<u2', n * 3, p).reshape(-1, 3) / 65535.; p += n * 13
    if dar:
        ard = b[p] == 1; p += 1
        if ard: p += 2 + struct.unpack('<H', b[p:p + 2])[0] * 11
        else: p += n * 9
    else: p += n * 9
    t, p = dizin(b, p, tn * 3, dar); p += cn * 12 + ((satir + 1) * 60 + 50 if satir else 0) + (12 if kanat else 0); p0 = p
    u, p = dizin(b, p + 2, struct.unpack('<H', b[p:p + 2])[0] * 3, dar); return v, t.reshape(-1, 3), u.reshape(-1, 3), p0, p
def yukle(ad, b=None):
    b = b or open(P + ad + '.bytes', 'rb').read(); n = struct.unpack('<H', b[5:7])[0]; v, t, u, p0, p1 = oku(b); q = 36 + n * 6
    return dict(ad=ad, b=b, tur=b[4], v=v, n=np.frombuffer(b, 'i1', n * 3, q).reshape(-1, 3) / 127., uv=np.frombuffer(b, '<u2', n * 2, q + n * 3).reshape(-1, 2) / 65535., t=t, u=u, p0=p0, p1=p1,
                boy=struct.unpack('<HH', b[p1:p1 + 4]) if b[4] >= 4 else (0, 0))   # boy: oyuncunun rengiyle boyanan üçgen sayısı (tam, sade), listenin başındadır
def sadele(k, sinir, na):   # sinir: izinli kayma (birim), na: normal farkının uzunluk karşılığı
    v = np.ascontiguousarray(k['v'], 'f8'); nr = np.ascontiguousarray(k['n'], 'f8'); uv = np.ascontiguousarray(k['uv'], 'f8'); d = np.unique(np.round(v, 5), axis=0, return_inverse=True)[1].ravel().astype('i4'); by = k['boy'][0]; kil = np.zeros(d.max() + 1, 'i1')
    if by: a = np.zeros(len(kil), bool); a[d[k['t'][:by].ravel()]] = 1; e = np.zeros(len(kil), bool); e[d[k['t'][by:].ravel()]] = 1; kil = (a & e).astype('i1')
    s = []
    for q in (k['t'][:by], k['t'][by:]):
        if not len(q): s.append(np.zeros((0, 3), int)); continue
        t = np.ascontiguousarray(q, 'i4'); o = np.zeros_like(t); kl = kil.copy(); m = kitap().sade(len(v), PT(v), PT(nr), PT(uv), PT(d), len(t), PT(t), PT(kl), ctypes.c_double(sinir), ctypes.c_double(na), PT(o)); s.append(o[:m].astype(int))
    return np.concatenate(s), len(s[0])
def yon(k):
    if 'yon' not in k: q = k['v'][k['t']]; k['yon'] = np.sign((np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]) * k['n'][k['t']].mean(1)).sum())
    return k['yon']
def resim(k, t, az, el, S, w):
    if 'tx' not in k: k['tx'] = np.ascontiguousarray(np.array(Image.open(f"{P}../sirt_{k['ad']}.png").convert('RGB').resize((512, 512), Image.BOX)))
    a, e = np.radians(az), np.radians(el); f = np.array([np.sin(a) * np.cos(e), np.sin(e), -np.cos(a) * np.cos(e)]); r = np.array([np.cos(a), 0, np.sin(a)]); up = np.cross(r, f); up = up if up[1] > 0 else -up
    v = k['v'] - (k['v'].min(0) + k['v'].max(0)) / 2; V = np.ascontiguousarray(np.c_[v @ r * S + w / 2, -(v @ up) * S + w / 2, v @ f]); q = k['v'][t]; T = np.ascontiguousarray(t[np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]) @ f * yon(k) > 0], 'i4')
    z = np.full((w, w), -1e9, 'f4'); o = np.ascontiguousarray(np.tile(np.array([60, 140, 130], 'f4'), (w, w, 1))); kitap().ciz(len(T), PT(T), PT(V), PT(np.ascontiguousarray(k['n'], 'f8')), PT(np.ascontiguousarray(k['uv'], 'f8')), 512, 512, PT(k['tx']), w, w, PT(z), PT(o), 1); return o, z > -1e8
def olc(k, t, b=3):
    S = px(k['tur']); w = W(k, S, b); e = []; kc = lambda x: x.reshape(w // b, b, w // b, b, -1).mean((1, 3))
    for i, (a, el) in enumerate(YON):
        if ('tam', i) not in k: A, m = resim(k, k['t'], a, el, S * b, w); k['tam', i] = kc(A), kc(m[..., None].astype('f4')).sum()
        A, m = k['tam', i]; e.append((np.abs(A - kc(resim(k, t, a, el, S * b, w)[0])).max(-1) > 24).sum() / max(1, m))
    return max(e), float(np.mean(e))
def gorunur(k, t, S=160, bak=None):   # bakışlardan (64 yön) en az birinde görünen üçgenler
    w = W(k, S, 1); v = k['v'] - (k['v'].min(0) + k['v'].max(0)) / 2; q = v[t]; N = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]); g = np.zeros(len(t), bool)
    for a, b in bak or yonler(64):
        f = np.array([np.sin(a) * np.cos(b), np.cos(a), np.sin(a) * np.sin(b)]); x = np.cross([0, 1, 0], f); x = x / np.linalg.norm(x); u = np.cross(f, x); on = np.where(N @ f * yon(k) > 0)[0].astype('i4'); V = np.ascontiguousarray(np.c_[q.reshape(-1, 3) @ x * S + w / 2, -(q.reshape(-1, 3) @ u) * S + w / 2, q.reshape(-1, 3) @ f])
        o = np.full((w, w), -1, 'i4'); z = np.full((w, w), -1e9, 'f4'); kitap().kimlik(len(on), PT(on), PT(V), w, PT(z), PT(o)); o = np.unique(o); g[o[o >= 0]] = 1
    return g
def kur(k):   # sınırı geçen en seyrek liste ve boyalı üçgen sayısı
    S = px(k['tur']); D = sorted((sadele(k, e / S, n * e / S) for e in (.35, .5, .7, 1, 1.4, 2, 2.8) for n in (.5, .75, 1.5, 3)), key=lambda x: len(x[0]))
    for ort, enb, tavan in ((ORT, ENB, AGIR), (ORT2, ENB2, 1 << 30)):
        t, by, o = k['t'], k['boy'][0], 0.
        for t1, b1 in D:
            x, o1 = olc(k, t1)
            if o1 <= ort and x <= enb: t, by, o = t1, b1, o1; break
        if k['tur'] in (2, 4, 5):   # katı ürün: içte kalıp hiç görünmeyen üçgen de çizilmez (kumaş, kanat ve etekte bükülünce görünebilir)
            g = gorunur(k, t); x, o1 = olc(k, t[g])
            if o1 <= o + .002: t, by = t[g], int(g[:by].sum())
        if len(t) <= tavan: break
    return t, by
def yaz(k, t, by):
    b = k['b']; dar = b[:4] == b'BSA5'; q = b[:k['p0']] + struct.pack('<H', len(t)) + yazdizin(t, dar) + (struct.pack('<HH', k['boy'][0], by) + b[k['p1'] + 4:] if k['tur'] >= 4 else b[k['p1']:]); w = oku(q); assert (w[2] == t).all() and (w[1] == k['t']).all(); return q
def arit(ad):   # tam liste: maçtaki boyun 5 katında (tekrar ve menü yakınlığı) bir pikselden az kayan köşe ve, katı üründe, 480 bakışın hiçbirinde görünmeyen üçgen atılır
    k = yukle(ad); t = k['t']; b = k['b']; dar = b[:4] == b'BSA5'; S = px(k['tur']) * 5; w = W(k, S, 1); h = 0.
    for o in (1, .5):
        y, by = sadele(k, o / S, (8 if o == 1 else 5) / S)
        if k['tur'] in (2, 4, 5): g = gorunur(k, y, S, list(yonler(300)) + list(yonler(180, 1.))); y, by = y[g], int(g[:by].sum())
        h = 0.
        for az, el in ((20, 35), (-60, 15), (160, 10), (200, 55), (100, -10)): A, m = resim(k, t, az, el, S, w); h = max(h, (np.abs(A - resim(k, y, az, el, S, w)[0]).max(-1) > 40).sum() / m.sum())
        if h <= .006: break
    if h > .006 or len(y) > .97 * len(t): return ad, len(t), len(t), h
    e = yazdizin(t, dar); m = b.index(e, 36); f = yazdizin(y, dar); q = b[:7] + struct.pack('<H', len(y)) + b[9:m] + f + b[m + len(e):]
    if k['tur'] >= 4: p1 = k['p1'] - len(e) + len(f); q = q[:p1] + struct.pack('<H', by) + q[p1 + 2:]
    w = yukle(ad, q); assert (w['t'] == y).all() and (w['u'] == k['u']).all() and (w['v'] == k['v']).all() and w['boy'][1] == k['boy'][1]; open(P + ad + '.bytes', 'wb').write(q); return ad, len(t), len(y), h
def is_(a):
    ad, y = a; k = yukle(ad); n0 = len(k['u']); x0 = olc(k, k['u'])
    if not y: return ad, len(k['t']), n0, x0, n0, x0
    t, by = kur(k); open(P + ad + '.bytes', 'wb').write(yaz(k, t, by)); return ad, len(k['t']), n0, x0, len(t), olc(k, t)
if __name__ == '__main__':
    y = '--yaz' in sys.argv; ads = [a for a in sys.argv[1:] if a[0] != '-']; kitap()
    if not ads:
        for f in sorted(glob.glob(P + '*.bytes')):
            b = open(f, 'rb').read(5)
            if b[:4] in (b'BSA4', b'BSA5') and b[4] and os.path.exists(f'{P}../sirt_{os.path.basename(f)[:-6]}.png'): ads.append(os.path.basename(f)[:-6])
    if '--arit' in sys.argv:
        with Pool() as p: R = p.map(arit, ads, 1)
        for ad, n, m, h in R: print(f'{ad}: {n} → {m} · fark %{100 * h:.2f}')
        print(sum(r[1] for r in R), '→', sum(r[2] for r in R)); sys.exit()
    with Pool() as p: R = p.map(is_, [(a, y) for a in ads], 1)
    kotu = 0
    for ad, n, n0, x0, n1, x1 in R:
        o = yukle(ad); k = x1[1] > ORT2 + .003 or x1[0] > ENB2 + .003 or not np.isin(o['u'], o['t']).all(); kotu += k   # sade liste yalnız tam listenin köşelerini kullanır: SirtAg.Uzak öbürlerini çizmez, delik kalır
        if y or k: print(f'{ad}: {n} üçgen, sade {n0} → {n1} · fark ort %{100 * x1[1]:.1f} en %{100 * x1[0]:.1f}')
    print(len(R), 'ürün,', sum(r[1] for r in R), 'üçgen, sade', sum(r[2] for r in R), '→', sum(r[4] for r in R), '·', kotu, 'sınırı aşıyor'); sys.exit(1 if kotu else 0)
