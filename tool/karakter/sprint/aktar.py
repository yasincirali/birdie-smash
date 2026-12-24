# Bir işin gövde FBX değişikliğini başka bir işin çıktısına taşır (2026-12-24): python3 -I aktar.py <taban.fbx> <benim.fbx> <öteki.fbx> <çıktı.fbx>
# Gövde FBX'lerini birden çok iş yazıyor; sonra gelen öncekinin üzerine kurmalı. goz_insan.py Blender'dan geçtiği için öteki işin
# (ör. kol dikişi) çıktısında yeniden çalıştırılamaz. Burada taban → benim farkı (ağ köşeleri ve şekil anahtarları) öteki dosyaya
# eklenir: aynı köşe sayısı şart; üçgenler, ağırlıklar ve öteki her şey ötekinden gelir. Benim dosyamda ağ köşesi ve şekil anahtarı
# dışında bir fark varsa durur.
import sys, os, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from bogaz import oku, yaz, dizi, dizi_yaz, ozler, bir
def geo(L):
    O = next(d for d in L if d.ad == b'Objects').cocuk; R = {}
    for d in O:
        if d.ad == b'Geometry': z = ozler(d); R[(z[1].split(b'\0')[0], z[2])] = d
    return R
def sekil(d, n):
    D = np.zeros((n, 3)); D[dizi(bir(d, b'Indexes'))] = dizi(bir(d, b'Vertices')).reshape(-1, 3); return D
if __name__ == '__main__':
    fa, fb, fc, out = sys.argv[1:5]; La, Lb = oku(open(fa, 'rb').read())[0], oku(open(fb, 'rb').read())[0]; Lc, bas, son, H = oku(open(fc, 'rb').read())
    A, B, C = geo(La), geo(Lb), geo(Lc); n_kose = {}; rap = []
    for k in A:
        if k[1] != b'Mesh': continue
        va, vb, vc = (dizi(bir(X[k], b'Vertices')) for X in (A, B, C))
        n_kose[k[0]] = len(va) // 3
        for c in A[k].cocuk:
            if c.ad in (b'Vertices', b'Properties70', b'GeometryVersion'): continue
            ca, cb = bir(A[k], c.ad), bir(B[k], c.ad)
            if ca is not None and cb is not None and ca.oz != cb.oz: sys.exit(f'{k[0]} {c.ad}: benim dosyamda köşe dışı fark')
        fv = (vb - va).reshape(-1, 3); fv[np.abs(fv).max(1) < 1e-6] = 0   # Blender dışa aktarımının yuvarlama gürültüsü taşınmaz
        if not fv.any(): continue
        assert len(vc) == len(va), f'{k[0]}: öteki dosyada köşe sayısı farklı'
        dizi_yaz(bir(C[k], b'Vertices'), vc + fv.ravel()); rap.append((k[0].decode(), int(fv.any(1).sum())))
    ana = next(v for v in n_kose if v.startswith(b'oy_govde__govde'))
    for k in A:
        if k[1] != b'Shape': continue
        n = n_kose[ana]; Da, Db, Dc = sekil(A[k], n), sekil(B[k], n), sekil(C[k], n)
        F = Db - Da; F[np.abs(F).max(1) < 1e-6] = 0
        if not F.any(): continue
        Dn = Dc + F; i = np.nonzero(np.abs(Dn).max(1) > 0)[0]
        dizi_yaz(bir(C[k], b'Indexes'), i); dizi_yaz(bir(C[k], b'Vertices'), Dn[i].ravel()); dizi_yaz(bir(C[k], b'Normals'), np.zeros(len(i) * 3))
        rap.append((k[0].decode(), int(len(i))))
    open(out, 'wb').write(yaz(Lc, bas, son, H)); [print(*r) for r in rap]
