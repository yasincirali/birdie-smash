"""BSA4 → BSA5: aynı ağ, kayıpsız ve daha küçük (2026-12-23, son 49 ürün). Okuyan: Core/SirtKalip.cs.
Çapa ve ağırlık art arda aynı olan köşelerde bir kez yazılır; üçgen köşeleri bir öncekine farkla, 7 bitlik parçalarla (zikzak) yazılır."""
import struct, sys, numpy as np
def _fark(a):
    o = bytearray(); e = 0
    for x in a.tolist():
        d = x - e; e = x; z = (d << 1) ^ (d >> 31)
        while z > 127: o.append(z & 127 | 128); z >>= 7
        o.append(z)
    return bytes(o)
def paketle(b):
    assert b[:4] == b'BSA4'; tur, n, tn, cn, sat, kn = struct.unpack_from('<BHHBBB', b, 4); p = 12 + 24; o = b'BSA5' + b[4:p]; o += b[p:p + n * 13]; p += n * 13
    c = np.frombuffer(b, np.uint8, n, p); p += n; w = np.frombuffer(b, np.uint8, n * 8, p).reshape(n, 8); p += n * 8; H = np.c_[c, w]; k = np.r_[0, np.flatnonzero((H[1:] != H[:-1]).any(1)) + 1]; L = np.diff(np.r_[k, n]); S = b''.join(struct.pack('<H', l) + H[i].tobytes() for i, l in zip(k, L))
    o += (b'\1' + struct.pack('<H', len(k)) + S) if len(S) + 3 < n * 9 else b'\0' + H.tobytes(); o += _fark(np.frombuffer(b, '<u2', tn * 3, p).astype(int)); p += tn * 6
    m = cn * 12 + ((sat + 1) * 5 * 12 + 10 + 40 if sat else 0) + (12 if kn else 0); o += b[p:p + m]; p += m
    if p < len(b): q = struct.unpack_from('<H', b, p)[0]; o += b[p:p + 2] + _fark(np.frombuffer(b, '<u2', q * 3, p + 2).astype(int)); p += 2 + q * 6
    return o + b[p:]
def ac(q):
    """BSA5 → BSA4 (denetim araçları için)"""
    if q[:4] != b'BSA5': return q
    tur, n, tn, cn, sat, kn = struct.unpack_from('<BHHBBB', q, 4); p = 36 + n * 13; o = b'BSA4' + q[4:p]; ard = q[p]; p += 1; H = []
    if ard: m = struct.unpack_from('<H', q, p)[0]; p += 2; [H.append(q[p + 11 * i + 2:p + 11 * i + 11] * struct.unpack_from('<H', q, p + 11 * i)[0]) for i in range(m)]; p += 11 * m; H = b''.join(H)
    else: H = q[p:p + 9 * n]; p += 9 * n
    H = np.frombuffer(H, np.uint8).reshape(n, 9); o += H[:, 0].tobytes() + H[:, 1:].tobytes()
    def dizin(p, k):
        r = np.zeros(k, '<u2'); e = 0
        for i in range(k):
            z = s = 0
            while True:
                b = q[p]; p += 1; z |= (b & 127) << s; s += 7
                if b < 128: break
            e += (z >> 1) ^ -(z & 1); r[i] = e
        return r.tobytes(), p
    t, p = dizin(p, tn * 3); o += t; m = cn * 12 + ((sat + 1) * 60 + 50 if sat else 0) + (12 if kn else 0); o += q[p:p + m]; p += m
    if p < len(q): k = struct.unpack_from('<H', q, p)[0]; t, p2 = dizin(p + 2, k * 3); o += q[p:p + 2] + t; p = p2
    return o + q[p:]
if __name__ == '__main__':
    for y in sys.argv[1:]:
        b = open(y, 'rb').read()
        if b[:4] == b'BSA4': q = paketle(b); open(y, 'wb').write(q); print(y.split('/')[-1], len(b), len(q))
