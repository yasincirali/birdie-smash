# Sade eşin (uzaktaki rakip, rallide senin ürünlerin) görünür parça yitirip yitirmediğini ölçer; yitireni daha sık listeyle yeniden yazar.
# 2026-12-23: top_tupu'nun borusu %35'lik sade hâlde yok oluyordu, dönen kapak, kar tanesi ve yaprak etek de seyreliyordu.
#   python3 sade_denetle.py          ölçer, sınırı aşanı yazar (çıkış 1)
#   python3 sade_denetle.py --yaz    aşanların listesini %45, %55 ... %100 deneyerek ilk geçenle değiştirir
# Ölçü: tam ağın yüzeyinden rastgele noktaların, sade yüzeye ağın köşegeninin %3,5'inden uzak kalan payı.
import sys, os, glob, struct, numpy as np
from sade import sade
P = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../unity/BirdieSmash/Assets/Resources/karakter/aks/'); SINIR = .02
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
def ornek(v, t, N, rng):
    a, b, c = (v[t[:, i]] for i in range(3)); A = np.linalg.norm(np.cross(b - a, c - a), axis=1); k = rng.choice(len(t), N, p=A / A.sum()); r, s = rng.random(N) ** .5, rng.random(N)
    return a[k] * (1 - r)[:, None] + b[k] * (r * (1 - s))[:, None] + c[k] * (r * s)[:, None]
def kayip(v, t, u):
    rng = np.random.default_rng(1); X, Y = ornek(v, t, 3500, rng), ornek(v, u, 3500, rng); s = np.linalg.norm(np.ptp(v, axis=0))
    d = lambda X, Y: np.sqrt(np.maximum(0, ((X ** 2).sum(1)[:, None] + (Y ** 2).sum(1)[None] - 2 * X @ Y.T).min(1))); return float((d(X, Y) > .035 * s).mean())
if __name__ == '__main__':
    asan = 0; hep = 0
    for f in sorted(glob.glob(P + '*.bytes')):
        b = open(f, 'rb').read(); ad = os.path.basename(f)[:-6]
        if b[:4] not in (b'BSA4', b'BSA5') or b[4] == 0: continue
        v, t, u, p0, p1 = oku(b); hep += 1; k = kayip(v, t, u)
        if k <= SINIR: continue
        if '--yaz' in sys.argv and b[4] < 4:   # tür 4-5'te boyalı üçgen sayısı da değişir, elle
            for oran in (.45, .55, .65, .75, .85, 1):
                y = t if oran == 1 else sade(v, t, None, int(len(t) * oran)); k2 = kayip(v, t, y)
                if k2 <= SINIR: break
            dar = b[:4] == b'BSA5'; q = b[:p0] + struct.pack('<H', len(y)) + yazdizin(y, dar) + b[p1:]; w = oku(q); assert (w[2] == y).all() and len(q) - w[4] == len(b) - p1; open(f, 'wb').write(q)
            print(f'{ad}: kayıp {k:.3f} → {k2:.3f} · {len(t)} üçgen, sade {len(u)} → {len(y)}')
        else: asan += 1; print(f'{ad}: kayıp {k:.3f} · {len(t)} üçgen, sade {len(u)}')
    print(hep, 'ürün,', asan, 'sınırı aşıyor'); sys.exit(1 if asan else 0)
