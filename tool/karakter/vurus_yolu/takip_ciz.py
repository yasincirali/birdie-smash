# Takip kareleri: python3 takip_ciz.py <çıktı.png> <model> <klip> <D no> <etiket>[:başlık] …   (takip.py'nin T_*.pkl çıktısı; üst satır yandan, alt satır tekrar kamerası)
import sys; from takip import *; import ortak; from PIL import Image, ImageDraw, ImageFont
RENK = {'deri': (214, 160, 120), 'yuz': (214, 160, 120), 'forma': (58, 160, 230), 'sort': (30, 40, 90), 'sac': (40, 60, 140), 'ayakkabi': (50, 80, 200), 'grip': (25, 25, 25), 'cerceve': (235, 235, 240), 'koyu': (40, 40, 45), 'tel': (225, 225, 225), 'bant': (240, 240, 240), 'bilek': (240, 240, 240), 'govde': (214, 160, 120), 'kulak': (214, 160, 120), 'karin': (240, 235, 225)}
def kare(M, W, cam, top=None, H=420, En=300, boy=1.75, ad=None):
    s = Sahne(); T = {}
    for a in M.geo:
        p, m = a.split('__')[0], a.split('__')[-1]
        if (p.startswith('sac_') and p != 'sac_sprint') or (p.startswith('ayk_') and 'klasik' not in p) or m in ('isaret', 'tuy', 'mantar') and p in ('Cone', 'Sphere') or m == 'isaret' or m == 'tel2': continue
        P = ag(M, a, W)
        if P is None: continue
        t = M.geo[a]['T']; v = M.geo[a]['vi'][t]; c = RENK.get(m, (200, 180, 160)); c = (232, 176, 134) if p == 'sp_yuz' else c; T.setdefault(c, s.duz(c))
        nv = np.zeros_like(P); f = np.cross(P[v[:,1]] - P[v[:,0]], P[v[:,2]] - P[v[:,0]]); [np.add.at(nv, v[:,i], f) for i in range(3)]; nv /= np.maximum(np.linalg.norm(nv, axis=1), 1e-12)[:, None]
        s.ekle(a, P[v], nv[v], None, T[c])
    if top is not None:   # top: küçük sarı küp
        q = .035; k = np.array([[x, y, z] for x in (-q, q) for y in (-q, q) for z in (-q, q)]) + top; f = np.array([[0,1,3],[0,3,2],[4,6,7],[4,7,5],[0,4,5],[0,5,1],[2,3,7],[2,7,6],[0,2,6],[0,6,4],[1,5,7],[1,7,3]]); n = np.cross(k[f[:,1]] - k[f[:,0]], k[f[:,2]] - k[f[:,0]]); n = np.repeat((n / np.linalg.norm(n, axis=1)[:, None])[:, None], 3, 1); s.ekle('top', k[f], n, None, s.duz((255, 220, 0)))
    h = np.array([0, .95, 0]); return s.ciz(h + np.array(cam), h, boy, En, H, 2)
def is_(x): m, et, c, d, t, cam = x; global MM; R = PK[et]; h, W = min((r for r in R[1:] if r[0][0] == c and r[0][1] == d), key=lambda r: abs(r[0][2] - t))[:2]; return kare(MD, W, cam, np.array([h[5], h[6], -h[7]]) / 1.75 if t <= 0 else None)
if __name__ == '__main__':
    out, m, c, d = sys.argv[1:5]; d = int(d); ets = [e.split(':') if ':' in e else (e, e) for e in sys.argv[5:]]; MD = Model(FB + m + '.fbx', KAR + m + '_clips.json'); PK = {e: pickle.load(open(IS + 'T_%s_%s.pkl' % (m, e), 'rb')) for e, _ in ets}
    TT = [-.1, -.05, -.017, 0, .017, .033, .05, .083, .133]; KAM = [(2.5, .1, -.2), (2.0, -.35, -1.6)]; F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 20); ortak._lib()
    with Pool(4) as p: I = p.map(is_, [(m, e, c, d, t, k) for k in KAM for e, _ in ets for t in TT])
    w, h = I[0].size; S = Image.new('RGB', (w * len(TT), (h + 28) * len(KAM) * len(ets)), 'white'); g = ImageDraw.Draw(S); n = 0
    for k in ('yandan', 'tekrar kamerası'):
        for _, b in ets:
            y = n // len(TT) * (h + 28)
            for i, t in enumerate(TT): S.paste(I[n], (i * w, y + 28)); g.text((i * w + 6, y + 3), (b + ', ' + k + ' ' if i == 0 else '') + ('%d ms' % (t * 1000)), fill='#111', font=F); n += 1
    S.save(out); print(S.size)
