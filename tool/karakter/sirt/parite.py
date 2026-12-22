# numpy kumaşı ve uydurması ↔ Core/SirtKalip.cs: aynı girdiler dosyaya yazılır, tool/unity_test/KumasOlc.cs okuyup farkı ölçer.
# python3 parite.py <çıktı klasörü> [beden …]
import sys, os, struct, importlib; from kumas import *; import giydir
def f32(a): return np.asarray(a, '<f4').tobytes()
def M34(M): return np.concatenate([M[:3, 0], M[:3, 1], M[:3, 2], M[:3, 3]])
o = sys.argv[1]; os.makedirs(o, exist_ok=True)
for t in sys.argv[2:] or ['oyuncak', 'oyuncak_guclu', 'tuycuk']:
    for ad in ('pelerin.sovalye', 'pelerin.ruh', 'esya.yarasa'):
        mod, fn = ad.split('.'); u = getattr(importlib.import_module(mod), fn)(); V, _, D = dinlenme(u, t); b = struct.pack('<20s20sIf', t.encode(), u.id.encode(), len(V), cerceve(t)[1]) + f32(V)
        if D is None: b += struct.pack('<II', 0, 0)
        else:
            k = Kumas(u, t); L = [(f, c['name'], dt) for n, dt in (('run', 1 / 60), ('smash', 1 / 30), ('bh_arka_clear', 1 / 45)) for c in model(t).klip.meta['clips'] if c['name'] == n for f in range(c['first'], c['last'] + 1)]; b += struct.pack('<II', len(L), D.size) ; x = 0.
            for i, (f, _, dt) in enumerate(L):
                x += .06; c, s_ = np.cos(.05 * i), np.sin(.05 * i); kok = np.array([[c, 0, s_, x], [0, 1, 0, 0], [-s_, 0, c, .3 * np.sin(i / 9)], [0, 0, 0, 1.]]); K = k.kemikler(f, None, kok); [k.basla(K)] if i == 0 else k.adim(K, dt); b += f32(np.r_[M34(K['spine_03'] @ k.Bi['spine_03']), M34(K['pelvis'] @ k.Bi['pelvis']), k.capa(K).ravel(), k.uz(K).ravel(), dt, k.p.ravel(), k.v.ravel()])
        open(os.path.join(o, '%s-%s.bin' % (t, u.id)), 'wb').write(b)
