# İçinden geçme ölçümü: 47 klibin bütün kareleri, ürünün dış yüzünü kesen gövde/bacak/kol/el/raket/saç kenarları.
# python3 olc.py <beden> <ürün adı mod.fn|eski:dosya.bytes> ... ; klipler ya da biçim değişince yeniden koşulur (hiçbir ara dosya gerekmez).
import os; os.environ['OMP_NUM_THREADS'] = '1'
import sys, ctypes, tempfile, subprocess, importlib, json, collections
from kumas import *; import giydir; from multiprocessing import Pool
from ortak import oku2
def lib():
    y = os.path.join(tempfile.gettempdir(), 'kesis_%d.so' % os.stat(os.path.join(B, 'kesis.c')).st_mtime)
    if not os.path.exists(y): subprocess.check_call(['gcc', '-O3', '-ffast-math', '-march=native', '-shared', '-fPIC', '-o', y, os.path.join(B, 'kesis.c'), '-lm'])
    return ctypes.CDLL(y)
def kes(E, T, L=[None]):
    L[0] = L[0] or lib(); f = lambda a: np.ascontiguousarray(a, np.float32); E, T = f(E), f(T); D = np.zeros(len(E), np.float32); p = lambda a: a.ctypes.data_as(ctypes.c_void_p); L[0].kesis(len(E), p(E), len(T), p(T), p(D)); return D
# ---- oyunun kol koruması (PlayerView.GirmeKoru): kol başın dışına itilir ----
def _t4(R, p): M = np.eye(4); M[:3, :3] = R; M[:3, 3] = p - R @ p; return M
def _don(a, b):
    a, b = nr(a), nr(b); c = np.cross(a, b); s = np.linalg.norm(c); t = min(np.arctan2(s, a @ b), np.radians(35))
    if s < 1e-9: return np.eye(3)
    k = c / s; K = np.array([[0, -k[2], k[1]], [k[2], 0, -k[0]], [-k[1], k[0], 0]]); return np.eye(3) + np.sin(t) * K + (1 - np.cos(t)) * K @ K
class Koru:
    def __init__(s, t):
        s.m = m = model(t); f = m.idle; CA = json.load(open(KAR + 'carpisma.json')).get(t, {}); s.c = CA.get('bas'); q = lambda b: kemik(m, b, f)[:3, 3]; u = q('head') - q('neck_01'); L = np.linalg.norm(u); u = u / L; sv = q('clavicle_r') - q('clavicle_l'); sv = nr(sv - u * (sv @ u)); fw = np.cross(u, sv); s.alt = {}; S_ = m.klip.s
        if s.c: s.y = np.linalg.inv(kemik(m, 'head', f)) @ np.r_[q('head') + (sv * s.c[0] + u * s.c[1] + fw * s.c[2]) * L, 1]; s.R = s.c[3] * L + .12 * np.linalg.norm(q('hand_l') - q('lowerarm_l'))
        for b in list(S_.byname) + [x for x in m.geo if x.startswith('raket')]:
            for a in ('hand_r', 'lowerarm_r', 'upperarm_r', 'hand_l', 'lowerarm_l', 'upperarm_l'):
                i = S_.byname.get(b)
                while i is not None and i != S_.byname[a]: i = S_.parent.get(i)
                if i is not None: s.alt[b] = a; break
            if b.startswith('raket'): s.alt[b] = 'hand_r'
    def __call__(s, f):
        if not s.c: return {}
        m = s.m; mc = (kemik(m, 'head', f) @ s.y)[:3]; D = {}
        for k in 'rl':
            U, F = np.eye(4), np.eye(4); ua, fa, h = [kemik(m, b + '_' + k, f)[:3, 3] for b in ('upperarm', 'lowerarm', 'hand')]
            for _ in range(4):
                w = h; uc = w + (w - fa) * .5; p0 = (fa + w) / 2; d = [s.R - np.linalg.norm(p - mc) for p in (p0, w, uc)]; i = int(np.argmax(d))
                if d[i] <= .002: break
                p = (p0, w, uc)[i]; n = nr(p - mc); piv = ua if i == 0 else fa; Q = _t4(_don(p - piv, p + n * (d[i] + .002) - piv), piv); F = Q @ F; h = (Q @ np.r_[h, 1])[:3]
                if i == 0: U = Q @ U; fa = (Q @ np.r_[fa, 1])[:3]
            D['upperarm_' + k] = U; D['lowerarm_' + k] = F; D['hand_' + k] = F
        return {b: D[a] for b, a in s.alt.items()}
EL = ('hand', 'thumb', 'index', 'middle', 'ring', 'pinky')
def gruplar(t):
    m = model(t); G = {}
    for a in beden_parca(m, True, False):
        if a.endswith(('__bant', '__bilek')) or 'tel' in a: continue
        g = m.geo[a]; T = g['vi'][g['T']]; E = np.unique(np.sort(np.concatenate([T[:, [0, 1]], T[:, [1, 2]], T[:, [2, 0]]]), 1), axis=0)
        if a.startswith('raket'): G.setdefault('raket', []).append((a, E)); continue
        w = lambda *k: _agirlik(m, a, lambda b: any(x in b for x in k)); el, kol, bac, bas = w(*EL), w('lowerarm', 'upperarm'), w('thigh', 'calf', 'foot', 'ball'), w('head'); s = np.stack([el, kol, bac, bas, 1 - el - kol - bac - bas]).argmax(0)
        for i, ad in enumerate(('el', 'kol', 'bacak', 'baş', 'gövde')):
            k = (s[E] == i).all(1)
            if ad == 'kol': k &= _agirlik(m, a, lambda b: 'lowerarm' in b)[E].min(1) > .15 if a.startswith('sp_kolluk') else True
            if k.any(): G.setdefault(ad, []).append((a, E[k]))
    return G
from beden import _agirlik
class Eski:   # BSA1: göğse katı bağlı, eski Sirt çerçevesi (boy kısaltması dahil)
    def __init__(s, y, t):
        V, _, _, T, _ = oku2(y); P = np.concatenate([yerel(t, poz(model(t), a, model(t).idle)) for a in beden_parca(model(t)) if not a.endswith(('__bant', '__bilek'))]); k = (abs(P[:, 1]) <= .12) & (abs(P[:, 0]) <= .3); ar = P[k, 2].min(); al = V[:, 1].min(); boy = min(1, .55 * (-ayak(t)) / -al) if al < -.8 else 1.; s.V = V * [1, boy, 1] + [0, 0, ar - .01]; s.T = T
def kolcer(t):   # Aksesuar.Kol
    m=model(t); f=m.idle; on,el=kemik(m,'lowerarm_l',f)[:3,3],kemik(m,'hand_l',f)[:3,3]; e=el-on; L=np.linalg.norm(e); e/=L; M,_=cerceve(t); sag=nr(M[:3,0]); d=-sag; d=nr(d-e*(d@e)); yan=np.cross(e,d); o=on+e*L*.5; P=np.concatenate([poz(m,a,f) for a in beden_parca(m) if not a.endswith('__bilek')])-o; z=P@d; k=(abs(P@e)<=.3*L)&(abs(P@yan)<=.45*L)&(z<=.8*L); y=z[k].max(); y=y if .08*L<=y<=.5*L else .22*L
    R=np.stack([np.cross(e,d),e,d],1); 
    A=np.eye(4); s=L*1.7; x=np.cross(e,d); A[:3,0]=-x*s; A[:3,1]=e*s; A[:3,2]=d*s; A[:3,3]=o+d*(y+.05*L)+e*.12*L; return A,L
def olc(a):
    t, ad, kl, dizi = a; m = model(t); K_ = Koru(t); G = gruplar(t); w = cerceve(t)[1]; ku = None
    kol = ad.startswith(('kol.', 'kol2.', 'eskikol:'))
    if kol:   # kol eşyası ön kola katı bağlı; kendi kolu ve eli (sol) sayılmaz
        if ad[0] == 'k': u = urun(ad); o = np.cumsum([0] + [len(p['V']) for p in u.p]); V_ = np.concatenate([p['V'] for p in u.p]); Tt = np.concatenate([p['T'] + k for p, k in zip(u.p, o)])
        else: V_, _, _, Tt, _ = oku2(ad[8:])
        A = np.linalg.inv(kemik(m, 'lowerarm_l', m.idle)) @ kolcer(t)[0]; G = {g: [(a_, E[_agirlik(m, a_, lambda b: b.endswith('_l') and any(x in b for x in EL + ('arm', 'clavicle')))[E].max(1) < .02]) for a_, E in L] for g, L in G.items()}; G = {g: [x for x in L if len(x[1])] for g, L in G.items()}; G = {g: L for g, L in G.items() if L}
    elif ad.startswith('eski:'): e = Eski(ad[5:], t); Tt = e.T
    else:
        u = urun(ad); ku = Kumas(u, t) if u.dugum is not None else None; o = np.cumsum([0] + [len(p['T']) for p in u.p]); sec = [0] if ku else [i for i, p in enumerate(u.p) if p['cap'] is not None] or list(range(len(u.p)))
        if u.id == 'ruh_pelerin': sec = [0, 6]
    out = []
    for c in kl:
        if ku: K = ku.kemikler(c['first'], K_(c['first'])); ku.basla(K); [ku.adim(K, 1 / 30) for _ in range(12)]
        for f in range(c['first'], c['last'] + 1):
            D = K_(f)
            if kol: M = D.get('lowerarm_l', np.eye(4)) @ kemik(m, 'lowerarm_l', f) @ A; P = (V_ @ M[:3, :3].T + M[:3, 3])[Tt]
            elif ad.startswith('eski:'): M = kemik(m, 'spine_03', f) @ np.linalg.inv(kemik(m, 'spine_03', m.idle)) @ cerceve(t)[0]; X = e.V @ M[:3, :3].T + M[:3, 3]; P = X[Tt]
            else:
                dug = None
                if ku: K = ku.kemikler(f, D); ku.adim(K, 1 / 30); dug = ku.donusum(K)
                X, _, _, T, _ = giydir.poz(u, t, f, dug, D); P = np.concatenate([X[T[o[i]:o[i + 1]]] for i in sec])
            r = {}
            for g, L in G.items(): d = max(float(kes(poz(m, a_, f, D)[E], P).max()) for a_, E in L) / w * .312 * 175; r[g] = d      # cm (oyuncu 1,75 ölçekte)
            out.append((c['name'], f - c['first'], r))
    return out
_U = {}
def urun(ad):
    if ad not in _U: mod, fn = ad.split('.'); sys.path.insert(0, B); _U[ad] = getattr(importlib.import_module(mod), fn)()
    return _U[ad]
ESIK = .5
if __name__ == '__main__':
    t = sys.argv[1]; kl = model(t).klip.meta['clips']; adim = int(os.environ.get('N', '1')); kl = kl[::adim]; [urun(a) for a in sys.argv[2:] if not a.startswith('eski')]
    with Pool(int(os.environ.get("IS", "4"))) as P:
        for ad in sys.argv[2:]:
            R = sum(P.map(olc, [(t, ad, [c], 0) for c in kl], 1), []); n = len(R); g = {k: [(r[k], c, f) for c, f, r in R if r.get(k, 0) > ESIK] for k in ('gövde', 'bacak', 'kol', 'el', 'raket', 'baş')}
            print('%-28s %-16s %4d kare | ' % (ad.split('/')[-1], t, n) + ' | '.join('%s %d / %.1f' % (k, len(v), max([x[0] for x in v], default=0)) for k, v in g.items()), flush=True)
            if os.environ.get('AYRINTI'): [print('   ', k, collections.Counter(c for _, c, _ in v).most_common(6), sorted(v, reverse=True)[:2]) for k, v in g.items() if v]
