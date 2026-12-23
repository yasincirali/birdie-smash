# Vuruştan sonraki takip: elin, sapın ve ön kolun yüze (baş yüzeyi) en kısa uzaklığı; kol pozu oyunun gerçek C# kodundan, uzanma katmanı dahil.
#   python3 takip.py <etiket> [gövde...]      PV=<PlayerView.cs> ile başka sürüm ölçülür; FBX=<klasör> başka modeller. CIZ=<png> çizer.
import sys, os, re, json, subprocess, pickle; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop')]
from ortak import *; B = os.path.dirname(os.path.abspath(__file__)); from scipy.spatial import cKDTree; from multiprocessing import Pool
A = os.path.join(KOKD, 'unity/BirdieSmash/Assets/'); PVS = os.environ.get('PV', A + 'BirdieSmash/Game/PlayerView.cs'); FB = os.environ.get('FBX', KAR); YOL = os.environ.get('YOL', KAR + 'vurus_yolu.bytes')
HEPSI = 'oyuncak oyuncak_kadin oyuncak_guclu oyuncak_uzun kedi panda robot tavsan tuycuk hamambocegi hamambocegi_erkek'.split()
MA = open(A + 'BirdieSmash/Core/Match.cs').read(); _i = MA.index('CLIP_N ='); CN = {k: int(v) for k, v in re.findall(r'\{"(\w+)",\s*(\d+)\}', MA[_i:MA.index('};', _i)])}
SURE = dict(smash=.3, jump=.3, clear=.3, rth=.3, drop=.2)   # Match.swHiz (üstten vuruşlar)
# Topun, klibin temas karesindeki raket kafasına göre yeri (m: sağ, yukarı, öne). İlk ikisi oyunun günlüğünden (r692): menzilde ve uzakta.
DS = [(.76, .43, -.59), (1.21, .95, -.05), (.4, .2, -.3), (.1, .3, -.1), (.8, .1, .1), (0, 0, 0)]
def derle(et):
    s = open(PVS, encoding='utf8').read(); os.environ['EK'] = 'void UstKol(|void ParmakKur()|void BilekAnatomi()|static bool UstVurus(|Transform Cocuk('
    pv = subprocess.check_output([sys.executable, B + '/cikar.py', PVS]).decode(); open(IS + 'PVC_%s.cs' % et, 'w').write(pv)
    def fn(im):
        i = s.rindex('\n', 0, s.index(im)); k = s.index('{', i); d = 0
        for j in range(k, len(s)):
            d += (s[j] == '{') - (s[j] == '}')
            if d == 0: return s[i:j + 1]
    i = s.index('const float UZAN_GIR'); sab = s[i:s.index(';', i) + 1]
    alan = 'public float TaniBilek; int uzanN = -1; float uzanS0; Vector3 uzanD; public float TaniUzanW, TaniUzanOnce, TaniUzanSonra, TaniDirsek, TaniUzanPay; bool uzanVar; float uzanW; Vector3 uzanHedef, uzanKafaHedef, kalcaKay;'
    tk = s[s.index('const float TAKIP_BOSLUK'):s.index('void TakipYolu(')] + fn('void TakipYolu(Athlete') if 'void TakipYolu(' in s else 'void TakipYolu(AthS o) { }'
    tk += s[s.index('const float KULAK_DON'):s.index('void BasCekil(')] + fn('void BasCekil(Athlete') if 'void BasCekil(' in s else 'void BasCekil(AthS o, float ph, Quaternion q) { }'
    u = tk + sab + alan + fn('void Uzan(Athlete') + fn('void UzanKol()'); u = u.replace('Athlete o', 'AthS o').replace('Match M', 'MacS M')
    open(IS + 'U_%s.cs' % et, 'w').write('using UnityEngine; using System.Collections.Generic;\npublic partial class PV {' + u + '}\n')
    v = open(B + '/Vurus.cs').read(); v = v[:v.index('static class P {')]; open(IS + 'V_%s.cs' % et, 'w').write(v)
    subprocess.check_call([sys.executable, B + '/yolcs.py', IS + 'Yol_.cs']); import glob
    subprocess.check_call(['mcs', '-nowarn:0414,0169,0649,0219,0436', '-define:YOL', '-out:' + IS + 't_%s.exe' % et, B + '/Shim.cs', IS + 'PVC_%s.cs' % et, IS + 'U_%s.cs' % et, IS + 'V_%s.cs' % et, B + '/Takip.cs', IS + 'Yol_.cs'] + glob.glob(A + 'BirdieSmash/Core/*.cs'))
def q4(R):
    R = R / np.linalg.norm(R, axis=0); K = np.array([[R[0,0]-R[1,1]-R[2,2],0,0,0],[R[0,1]+R[1,0],R[1,1]-R[0,0]-R[2,2],0,0],[R[0,2]+R[2,0],R[1,2]+R[2,1],R[2,2]-R[0,0]-R[1,1],0],[R[2,1]-R[1,2],R[0,2]-R[2,0],R[1,0]-R[0,1],np.trace(R)]]) / 3
    w, V = np.linalg.eigh(K); return V[:, -1]
def q2R(q): x, y, z, w = q; return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
def kareler(clip, hiz=60, kuyruk=.55):   # (faz, sw): temas (donma), sonra 60 fps
    n = CN[clip]; m = re.search(r'CLIP_HIT.*?\{"%s",\s*([^}]+)\}' % clip, MA, re.S); hit = eval(m.group(1).replace('f', '')); T = SURE[clip]; o = [(hit, 1., 0.)]
    for i in range(1, 200):
        t = i / hiz
        if t > T: break
        o.append((hit + t / T * (1 - hit), 1 - t / T, t))
    return n, o
def senaryo(a):
    m, et, mod = a; M = Model(FB + m + '.fbx', KAR + m + '_clips.json'); ad = {i: n for n, i in M.s.byname.items()}; C = {c['name']: c for c in M.meta['clips']}
    kem = [n for n in M.s.byname if '__' not in n and n not in ('root', 'oy_isk', m)]
    def ust(n): return ad.get(M.s.parent.get(M.s.byname[n]))
    def der(n):
        d = 0
        while n in kem: n = ust(n); d += 1
        return d
    kem = sorted(kem, key=der); F0 = C['idle']['first']; kv = M.geo['raket_kafa__cerceve']['V']; kc = np.r_[(kv.max(0) + kv.min(0)) / 2, 1]
    def kare(f):   # kesirli kare: komşu karelerin yerel ortalaması
        i = int(f); u = f - i; W = {}
        for n in kem + ['raket_kafa__cerceve']:
            X = M.kemik(n, i)
            if u > 1e-4: Y = M.kemik(n, i + 1); qa, qb = q4(X[:3,:3]), q4(Y[:3,:3]); qb = -qb if qa @ qb < 0 else qb; p = X[:3,3] * (1-u) + Y[:3,3] * u; q = nrm(qa * (1-u) + qb * u); s = np.linalg.norm(X[:3,:3], axis=0); X = np.eye(4); X[:3,:3] = q2R(q) * s; X[:3,3] = p
            W[n] = X
        return W
    o = open(IS + 'tk_%s_%s.txt' % (m, et), 'w'); H = []
    for n in kem: u = ust(n); o.write('K %s %s\n' % (n, u if u in kem else '-'))
    o.write('K kafa hand_r\n'); G = {}
    def poz(W):
        for n in kem + ['kafa']:
            X = W[n] if n != 'kafa' else None
            if X is None: p = (W['raket_kafa__cerceve'] @ kc)[:3]; q = q4(W['hand_r'][:3,:3])
            else: p = X[:3,3]; q = q4(X[:3,:3])
            o.write('%.6f %.6f %.6f %.6f %.6f %.6f %.6f\n' % (p[0], p[1], -p[2], -q[0], -q[1], q[2], q[3]))
    o.write('F - 0 0 0\n'); W0 = kare(F0); poz(W0); H.append(None)
    for c in SURE:
        n, L = kareler(c); N = C[c]['last'] - C[c]['first']; Ws = [kare(C[c]['first'] + np.clip((ph * n - .5) / (n - 1), 0, 1) * N) for ph, _, _ in L]
        for di, D in enumerate(DS):
            for i, (ph, sw, t) in enumerate(L):
                o.write('F %s %.5f %.5f %.5f%s\n' % (c, ph, sw, 1 / SURE[c], ' %g %g %g' % D if i == 0 else '')); poz(Ws[i]); H.append((c, di, t, ph))
    o.close(); subprocess.check_call(['mono', IS + 't_%s.exe' % et, KAR + 'carpisma.json', o.name, m, mod, IS + 'tb_%s_%s.bin' % (m, et), YOL])
    X = np.fromfile(IS + 'tb_%s_%s.bin' % (m, et), np.float32).reshape(len(H), (len(kem) + 1) * 7 + 2); os.remove(o.name)
    S = {n: np.linalg.norm(W0[n][:3,:3], axis=0) for n in kem}; R = []
    rr = {n: np.linalg.inv(W0['raket_pivot']) @ M.kemik(n, F0) for n in M.geo if n.startswith('raket_') and '__' in n} if 'raket_pivot' in kem else {}
    for h, x in zip(H, X):
        W = {}
        for i, n in enumerate(kem): q = x[i*7:i*7+7].astype(float); Y = np.eye(4); Y[:3,:3] = q2R(nrm(q[3:])) * S[n]; Y[:3,3] = q[:3]; W[n] = Y
        for n in rr: W[n] = W['raket_pivot'] @ rr[n]
        R.append((h, W, float(x[-2]), float(x[-1])))
    pickle.dump(R, open(IS + 'T_%s_%s.pkl' % (m, et), 'wb')); return m
def ag(M, a, W):
    g = M.geo[a]; V = np.c_[g['V'], np.ones(len(g['V']))]
    if not g['cl']: return (W[a] @ V.T).T[:, :3] if a in W else None
    out = np.zeros((len(V), 3)); w = np.zeros(len(V))
    for b, (ix, wt, T) in g['cl'].items(): out[ix] += wt[:, None] * (W[b] @ T @ V[ix].T).T[:, :3]; w[ix] += wt
    return out / np.maximum(w, 1e-9)[:, None]
def olc(a):
    m, et = a; M = Model(FB + m + '.fbx', KAR + m + '_clips.json'); R = pickle.load(open(IS + 'T_%s_%s.pkl' % (m, et), 'rb')); D = [n for n in M.geo if M.geo[n]['cl'] and not n.startswith(('sac_', 'ayk_', 'sp_sort', 'sp_bacak', 'sp_tisort'))]
    def agir(a, kos):
        g = M.geo[a]; w = np.zeros(len(g['V']))
        for b, (ix, wt, _) in g['cl'].items():
            if kos(b): w[ix] += wt
        return w
    def sec(kos): return next(o for o in ({a: agir(a, kos) > e for a in D} for e in (.6, .4, .2, .05)) if any(v.sum() > 20 for v in o.values()))   # tek ağlı maskotlarda (Tüycük) ağırlık dağınık
    bas = sec(lambda b: b == 'head'); el = sec(lambda b: b.endswith('_r') and b.startswith(('hand', 'thumb', 'index', 'middle', 'ring', 'pinky'))); kol = sec(lambda b: b == 'lowerarm_r'); O = []
    for h, W, uw, _ in R[1:]:
        P = {a: ag(M, a, W) for a in D}; T = []
        for a in D:
            t = M.geo[a]['T']; t = M.geo[a]['vi'][t]; t = t[bas[a][t].all(1)]
            if len(t): T.append(P[a][t])
        T = np.concatenate(T); c = np.concatenate([T.mean(1), T.reshape(-1, 3)]); K = cKDTree(c); mr = (c.min(0) + c.max(0)) / 2; u = c - mr; rr_ = np.linalg.norm(u, axis=1); Y = cKDTree(u / rr_[:, None]); r = []
        for g in (el, kol, None):   # işaret: baş merkezinden bakınca yüzeyin içinde mi (baş yıldız biçimli; boyun yönünde yüzey yok = dışarıda)
            Q = np.concatenate([P[a][g[a]] for a in D if g[a].any()]) if g is not None else ag(M, 'raket_sap__grip', W)
            d, _ = K.query(Q); v = Q - mr; q = np.linalg.norm(v, axis=1); an, k = Y.query(v / q[:, None], k=5); ic = (an[:, 0] < .12) & (q < rr_[k].max(1)); r.append(float(np.where(ic, -d, d).min() * 175))
        hd = W['head'][:3,3]; ha = W['hand_r'][:3,3]; s = W['upperarm_r'][:3,3]; O.append((*h, *r, *((ha - hd) * 175), uw))
    return m, O
if __name__ == '__main__':
    et = sys.argv[1]; ms = sys.argv[2:] or HEPSI; derle(et); mod = os.environ.get('MOD', 'yz')
    with Pool(4) as p:
        list(p.imap_unordered(senaryo, [(m, et, mod) for m in ms])); O = dict(p.map(olc, [(m, et) for m in ms], 1))
    json.dump(O, open(IS + 'O_%s.json' % et, 'w'))
    for m in ms:
        print(m)
        for c in SURE:
            x = [r for r in O[m] if r[0] == c]; print('  %-6s' % c, ' | '.join('D%d el %.1f@%.2f sap %.1f@%.2f kol %.1f' % (d, *min((r[4], r[2]) for r in x if r[1] == d), *min((r[6], r[2]) for r in x if r[1] == d), min(r[5] for r in x if r[1] == d)) for d in range(len(DS))))
