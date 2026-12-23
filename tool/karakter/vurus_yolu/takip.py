# Vuruştan sonraki takip: elin, sapın ve ön kolun yüze (baş yüzeyi) en kısa uzaklığı; kol pozu oyunun gerçek C# kodundan, uzanma katmanı dahil.
#   python3 takip.py <etiket> [gövde...]      PV=<PlayerView.cs> ile başka sürüm ölçülür; FBX=<klasör> başka modeller. CIZ=<png> çizer.
import sys, os, re, json, subprocess, pickle; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop')]
from ortak import *; B = os.path.dirname(os.path.abspath(__file__)); from scipy.spatial import cKDTree; from multiprocessing import Pool
A = os.path.join(KOKD, 'unity/BirdieSmash/Assets/'); PVS = os.environ.get('PV', A + 'BirdieSmash/Game/PlayerView.cs'); FB = os.environ.get('FBX', KAR); YOL = os.environ.get('YOL', KAR + 'vurus_yolu.bytes')
HEPSI = 'oyuncak oyuncak_kadin oyuncak_guclu oyuncak_uzun kedi panda robot tavsan tuycuk hamambocegi hamambocegi_erkek'.split()
MA = open(A + 'BirdieSmash/Core/Match.cs').read(); _i = MA.index('CLIP_N ='); CN = {k: int(v) for k, v in re.findall(r'\{"(\w+)",\s*(\d+)\}', MA[_i:MA.index('};', _i)])}
SURE = dict(smash=.3, jump=.3, clear=.3, rth=.3, drop=.2)   # Match.swHiz (üstten vuruşlar)
# Top köke göre (m: sağ, zeminden yükseklik, öne) ve geç kalma (sn). Dağılım bot maçından (Core): top hep ~0,45 sağda, 0,28 önde, yükseklik 2,0-3,05 (orta 2,7).
DS = [('sağ 2.7', .45, 2.7, .28, 0), ('sağ 3.0', .45, 3.0, .28, 0), ('sağ 2.4', .45, 2.4, .28, .05), ('geç 2.1', .45, 2.1, .28, .11), ('bekle 2.0', .45, 2.0, .28, .2), ('orta 2.6', .05, 2.6, .28, 0), ('baş 2.6', -.3, 2.6, .28, 0), ('dış 2.5', .8, 2.5, .28, 0)]
DR = [('baş 2.7', -.8, 2.7, .28, 0), ('baş 3.0', -.8, 3.0, .28, 0), ('baş 2.4', -.75, 2.4, .28, .05)]
RAKIP = ('sağ 2.7', 'baş 2.7')   # bu yerler rakip gibi (temas anı belli), öbürleri oyuncu gibi (kaydırana dek bekler) oynatılır
SAL = dict(jump=.28, smash=.16, rth=.16, clear=.16, drop=.16)
def derle(et):
    s = open(PVS, encoding='utf8').read(); os.environ['EK'] = 'void UstKol(|void ParmakKur()|void BilekAnatomi()|static bool UstVurus(|Transform Cocuk('
    pv = subprocess.check_output([sys.executable, B + '/cikar.py', PVS]).decode(); open(IS + 'PVC_%s.cs' % et, 'w').write(pv)
    def fn(im):
        i = s.rindex('\n', 0, s.index(im)); k = s.index('{', i); d = 0
        for j in range(k, len(s)):
            d += (s[j] == '{') - (s[j] == '}')
            if d == 0: return s[i:j + 1]
    i = s.index('const float UZAN_GIR'); sab = s[i:s.index(';', i) + 1]
    if 'void UstTemas()' in s: i = s.index('const float UST_GIR'); sab += s[i:s.index('bool UstGec(', i)] + ''.join(fn(x) for x in ('Vector3 UstBekle(Athlete', 'float UstOnAgirlik(Athlete', 'void UstHedef(', 'float UstYukselt(Athlete', 'void UstTemas()', 'static Vector3 DirsekYeri(', 'float BilekAsim('))
    else: sab += 'const float UST_GIR = .15f, UST_GEC = .1f; float UstYukselt(AthS o, MacS M, string c, float j, float dt) { return 0; } readonly Dictionary<string, Vector4> vurusOmuz = new Dictionary<string, Vector4>();'
    alan = 'public float TaniBilek; int uzanN = -1; float uzanS0; Vector3 uzanD; public float TaniUzanW, TaniUzanOnce, TaniUzanSonra, TaniDirsek, TaniUzanPay; bool uzanVar; float uzanW; Vector3 uzanHedef, uzanKafaHedef, kalcaKay;'
    tk = s[s.index('const float TAKIP_BOSLUK'):s.index('void TakipYolu(')] + fn('void TakipYolu(Athlete') if 'void TakipYolu(' in s else 'void TakipYolu(AthS o) { }'
    tk += s[s.index('const float KULAK_DON'):s.index('void BasCekil(')] + fn('void BasCekil(Athlete') if 'void BasCekil(' in s else 'void BasCekil(AthS o, float ph, Quaternion q) { }'
    u = tk + sab + alan + fn('void Uzan(Athlete') + fn('void UzanKol()'); u = u.replace('Athlete o', 'AthS o').replace('Match M', 'MacS M').replace('Match.GORSEL_YUKSELIS', '6f')
    open(IS + 'U_%s.cs' % et, 'w').write('using UnityEngine; using System.Collections.Generic;\npublic partial class PV {' + u + '}\n')
    v = open(B + '/Vurus.cs').read(); v = v[:v.index('static class P {')]; open(IS + 'V_%s.cs' % et, 'w').write(v)
    subprocess.check_call([sys.executable, B + '/yolcs.py', IS + 'Yol_.cs']); import glob
    subprocess.check_call(['mcs', '-nowarn:0414,0169,0649,0219,0436', '-define:YOL', '-out:' + IS + 't_%s.exe' % et, B + '/Shim.cs', IS + 'PVC_%s.cs' % et, IS + 'U_%s.cs' % et, IS + 'V_%s.cs' % et, B + '/Takip.cs', IS + 'Yol_.cs'] + glob.glob(A + 'BirdieSmash/Core/*.cs'))
def q4(R):
    R = R / np.linalg.norm(R, axis=0); K = np.array([[R[0,0]-R[1,1]-R[2,2],0,0,0],[R[0,1]+R[1,0],R[1,1]-R[0,0]-R[2,2],0,0],[R[0,2]+R[2,0],R[1,2]+R[2,1],R[2,2]-R[0,0]-R[1,1],0],[R[2,1]-R[1,2],R[0,2]-R[2,0],R[1,0]-R[0,1],np.trace(R)]]) / 3
    w, V = np.linalg.eigh(K); return V[:, -1]
def q2R(q): x, y, z, w = q; return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
def kareler(clip, gec, hiz=60):   # (faz, sw, jump, prepT, temas, t, dt): bekleyiş, temas + donma (3 kare), sonra takip; 60 fps
    n = CN[clip]; m = re.search(r'CLIP_HIT.*?\{"%s",\s*([^}]+)\}' % clip, MA, re.S); hit = eval(m.group(1).replace('f', '')); T = SURE[clip]; o = []; sal = SAL[clip]; d = 1 / hiz; J = clip == 'jump'
    k = int(round((.25 + gec) * hiz))
    for i in range(k, 0, -1):
        tau = i * d - gec; ph = min(hit - 1 / n, max(0, hit - 1 / n - (hit - 1 / n) * max(0, tau) / sal)); jm = max(0, 1 - (sal - tau) / .53) if J and tau < sal else 0; o.append((ph, 0, jm, tau, 0, -i * d, d))
    for i in range(6): o.append((hit, 1, .53 if J else 0, 0, int(i == 0), 0., d))   # vuruş donması ~.1 sn
    for i in range(1, 200):
        t = i * d
        if t > T: break
        o.append((hit + t / T * (1 - hit), 1 - t / T, max(0, .53 - t / .53) if J else 0, 9, 0, t, d))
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
        n, _ = kareler(c, 0); N = C[c]['last'] - C[c]['first']; on = {}
        def al(ph):
            k = round(ph, 5)
            if k not in on: on[k] = kare(C[c]['first'] + np.clip((ph * n - .5) / (n - 1), 0, 1) * N)
            return on[k]
        hit = next(x[0] for x in kareler(c, 0)[1] if x[1] == 1); o.write('F %s %.5f 1 1 0 0 0 0 0 0 0 0 0\n' % (c, hit)); poz(al(hit)); H.append(None)
        for di, (ad_, x, y, z, gec) in enumerate(DR if c == 'rth' else DS):
            for i, (ph, sw, jm, tau, tm, t, d) in enumerate(kareler(c, gec)[1]):
                top = y + (4.5 * -t if sw == 0 else 0) if gec else y   # geç kaydırmada düşen top
                o.write('F %s %.5f %.5f %.5f %.5f %.5f %g %g %g %d %.5f %.5f %d\n' % (c, ph, sw, 1 / SURE[c], jm, tau, x, y, z, tm, d, top, ad_ not in RAKIP)); poz(al(ph)); H.append((c, di, t, ph, sw, x, top, z))
    o.close(); subprocess.check_call(['mono', IS + 't_%s.exe' % et, KAR + 'carpisma.json', o.name, m, mod, IS + 'tb_%s_%s.bin' % (m, et), YOL])
    X = np.fromfile(IS + 'tb_%s_%s.bin' % (m, et), np.float32).reshape(len(H), (len(kem) + 1) * 7 + 3); os.remove(o.name)
    S = {n: np.linalg.norm(W0[n][:3,:3], axis=0) for n in kem}; R = []
    rr = {n: np.linalg.inv(W0['raket_pivot']) @ M.kemik(n, F0) for n in M.geo if n.startswith('raket_') and '__' in n} if 'raket_pivot' in kem else {}
    for h, x in zip(H, X):
        W = {}
        for i, n in enumerate(kem): q = x[i*7:i*7+7].astype(float); Y = np.eye(4); Y[:3,:3] = q2R(nrm(q[3:])) * S[n]; Y[:3,3] = q[:3]; W[n] = Y
        for n in rr: W[n] = W['raket_pivot'] @ rr[n]
        if h is None and len(R): continue
        R.append((h, W, float(x[-3]), (float(x[-2]), float(x[-1]), x[len(kem)*7:len(kem)*7+3].astype(float))))
    pickle.dump(R, open(IS + 'T_%s_%s.pkl' % (m, et), 'wb')); return m
def ag(M, a, W):
    g = M.geo[a]; V = np.c_[g['V'], np.ones(len(g['V']))]
    if not g['cl']: return (W[a] @ V.T).T[:, :3] if a in W else None
    out = np.zeros((len(V), 3)); w = np.zeros(len(V))
    for b, (ix, wt, T) in g['cl'].items(): out[ix] += wt[:, None] * (W[b] @ T @ V[ix].T).T[:, :3]; w[ix] += wt
    return out / np.maximum(w, 1e-9)[:, None]
def don(X): return X[:3,:3] / np.linalg.norm(X[:3,:3], axis=0)
def vek(R): c = np.clip((np.trace(R) - 1) / 2, -1, 1); a = np.arccos(c); v = np.array([R[2,1]-R[1,2], R[0,2]-R[2,0], R[1,0]-R[0,1]]); n = np.linalg.norm(v); return v / n * np.degrees(a) if n > 1e-9 else np.zeros(3)
def titreme(q):   # ardışık karelerde (dönme °/kare): bekleyişte bilek ve raket yüzü (sap ekseninde), savruluşta yüz, ileri geri titreme (üst üste iki ters dönüşün küçüğü)
    w = [(b['t'], vek(np.array(b['elR']) @ np.array(a['elR']).T), vek(np.array(b['koR']).T @ np.array(b['elR']) @ np.array(a['elR']).T @ np.array(a['koR'])), np.array(a['sy'])) for a, b in zip(q, q[1:])]
    yuz = [abs(x[1] @ x[3]) for x in w]; bk = [i for i, x in enumerate(w) if x[0] < -.055 + 1e-6]; tr = [min(np.linalg.norm(a[1]), np.linalg.norm(b[1])) for a, b in zip(w, w[1:]) if a[1] @ b[1] < 0 and b[0] <= .1]
    return max([np.linalg.norm(w[i][2]) for i in bk] + [0]), max([yuz[i] for i in bk] + [0]), max([y for y, x in zip(yuz, w) if x[0] <= .1] + [0]), max(tr + [0])
def olc(a):
    m, et = a; M = Model(FB + m + '.fbx', KAR + m + '_clips.json'); R = pickle.load(open(IS + 'T_%s_%s.pkl' % (m, et), 'rb')); D = [n for n in M.geo if M.geo[n]['cl'] and not n.startswith(('sac_', 'ayk_', 'sp_sort', 'sp_bacak', 'sp_tisort'))]
    def agir(a, kos):
        g = M.geo[a]; w = np.zeros(len(g['V']))
        for b, (ix, wt, _) in g['cl'].items():
            if kos(b): w[ix] += wt
        return w
    def sec(kos): return next(o for o in ({a: agir(a, kos) > e for a in D} for e in (.6, .4, .2, .05)) if any(v.sum() > 20 for v in o.values()))   # tek ağlı maskotlarda (Tüycük) ağırlık dağınık
    bas = sec(lambda b: b == 'head'); el = sec(lambda b: b.endswith('_r') and b.startswith(('hand', 'thumb', 'index', 'middle', 'ring', 'pinky'))); kol = sec(lambda b: b == 'lowerarm_r'); O = []
    for h, W, uw, (asim, jj, kf) in R[1:]:
        n_ = np.linalg.norm; S_, E_, H_ = (W[k][:3,3] for k in ('upperarm_r', 'lowerarm_r', 'hand_r')); top = np.array([h[5], h[6], -h[7]]) / 1.75
        ek = dict(c=h[0], d=h[1], t=h[2], sw=h[4], top=float(n_(kf - top) * 1.75), uz=float(n_(H_ - S_) / (n_(E_ - S_) + n_(H_ - E_))), bil=float(np.degrees(np.arccos(np.clip(nrm(H_ - E_) @ nrm(kf - H_), -1, 1)))), asim=asim, j=jj, kf=(kf * 1.75).tolist(), eli=((H_ - W['spine_03'][:3,3]) * 175).tolist(), uw=uw, elR=don(W['hand_r']).tolist(), koR=don(W['lowerarm_r']).tolist(), sy=nrm(kf - H_).tolist())
        if h[2] < -.21: O.append(ek); continue
        P = {a: ag(M, a, W) for a in D}; T = []
        for a in D:
            t = M.geo[a]['T']; t = M.geo[a]['vi'][t]; t = t[bas[a][t].all(1)]
            if len(t): T.append(P[a][t])
        T = np.concatenate(T); c = np.concatenate([T.mean(1), T.reshape(-1, 3)]); K = cKDTree(c); mr = (c.min(0) + c.max(0)) / 2; u = c - mr; rr_ = np.linalg.norm(u, axis=1); Y = cKDTree(u / rr_[:, None]); r = []
        for g in (el, kol, None):   # işaret: baş merkezinden bakınca yüzeyin içinde mi (baş yıldız biçimli; boyun yönünde yüzey yok = dışarıda)
            Q = np.concatenate([P[a][g[a]] for a in D if g[a].any()]) if g is not None else ag(M, 'raket_sap__grip', W)
            d, _ = K.query(Q); v = Q - mr; q = np.linalg.norm(v, axis=1); an, k = Y.query(v / q[:, None], k=5); ic = (an[:, 0] < .12) & (q < rr_[k].max(1)); r.append(float(np.where(ic, -d, d).min() * 175))
        ek.update(el=r[0], kol=r[1], sap=r[2]); O.append(ek)
    return m, O
if __name__ == '__main__':
    et = sys.argv[1]; ms = sys.argv[2:] or HEPSI; derle(et); mod = os.environ.get('MOD', 'yz')
    with Pool(4) as p:
        list(p.imap_unordered(senaryo, [(m, et, mod) for m in ms])); O = dict(p.map(olc, [(m, et) for m in ms], 1))
    json.dump(O, open(IS + 'O_%s.json' % et, 'w'))
    print('temasta raket ortası–top m (donmanın sonu) | kol açıklığı | bilek° | bilek aşımı° | kök yük m || temastan sonra en az cm el/sap/önkol | el en hızlı cm/kare | temas anında raket kafası m/sn | dönme °/kare: bekleyişte bilek, bekleyişte yüz, savruluşta yüz, titreme | vuruştan önce el–yüz en az cm')
    asan = []   # ardışık karelerde dönme sınırı (°/kare): bekleyişte bilek 65, bekleyişte raket yüzü 45, titreme 60 (ana sürüm 23 Aralık: 77, 60, 57)
    for m in ms:
        print(m)
        for c in SURE:
            for d, ad in enumerate(x[0] for x in (DR if c == 'rth' else DS)):
                q = [r for r in O[m] if r['c'] == c and r['d'] == d]; k = [r for r in q if r['sw'] == 1]; s = [r for r in q if r['t'] > 0 and 'el' in r]; v = np.array([r['eli'] for r in q if r['t'] >= 0]); f = np.array([r['kf'] for r in q if r['t'] <= 0])
                print('  %-6s %-9s %.2f %.2f | %.2f | %3.0f | %2.0f | %.2f || %5.1f %5.1f %5.1f | %3.0f | %3.0f | %3.0f %3.0f %3.0f %3.0f | %4.1f' % (c, ad, k[0]['top'], k[-1]['top'], k[-1]['uz'], k[-1]['bil'], k[-1]['asim'], k[-1]['j'], *(min(r[x] for r in s) for x in ('el', 'sap', 'kol')), np.linalg.norm(np.diff(v, axis=0), axis=1).max(), np.linalg.norm(np.diff(f, axis=0), axis=1)[-6:].max() * 60, *titreme(q), min(r['el'] for r in q if r['t'] < 0 and 'el' in r)))
                b, y, _, t = titreme(q); asan += [(m, c, ad, round(b), round(y), round(t))] if b > 65 or y > 45 or t > 60 else []
    print('dönme sınırı: ' + ('aşan ' + str(asan) if asan else 'tamam')); sys.exit(1 if asan else 0)
