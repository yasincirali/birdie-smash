# Yıldırım perçem: her tutam eğri; yüksek modelde tutam başına ~40 tel (Blender eğrileri), düşük modelde 7 köşeli yumuşak kesit. Normal, gölge ve renk
# Cycles ile düşük ağa pişer. python3 yildirim.py → yildirim.npz, Resources/karakter/sac_yildirim.png + _n.png; sonra sprint/dolap/saclar.py yildirim
import sys, os, numpy as np
B0 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B0, os.path.join(B0, '..', 'sprint', 'dolap')]
from bl import *; from kitap import cr, nrm, sm, normal
from PIL import Image
hx = lambda h: np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255.
Bl = lambda P: np.stack([P[..., 0], -P[..., 2], P[..., 1]], -1)
zy = lambda y: np.interp(y, [.7, 1.05, 1.4, 1.75, 2.2], [.56, .69, .72, .62, .40])   # yandan görünüş: öne kabaran, ucu geriye yatan yay
# tutam: (x, y) noktaları, öne kayma (uca doğru toplanır), yarı en, yarı kalınlık, renk (kök, uç). Kökler gövdenin içinde gizli, sivri uçlar köşeleri kurar.
L = []; ALT, UST = ('#f07a10', '#ffc922'), ('#ffb81c', '#ffec66')
def tut(Q, dz, w, d, c): Q = np.array(Q, float); t = np.linspace(0, 1, len(Q)); L.append((np.stack([Q[:, 0], Q[:, 1], zy(Q[:, 1]) + dz * (1 - .72 * t ** 1.5)], 1), w, d, c, 1. if c is ALT else 0.))
# Uçlar üç köşede toplanır (sağ, sol, tepe): uzaktan alev değil şimşek okunsun.
for x0, dz, ex, ey, w in ((-.46, .00, .50, 1.47, .150), (-.38, .14, .62, 1.44, .150), (-.25, .18, .72, 1.40, .155), (-.12, .15, .82, 1.36, .150), (.00, .02, .76, 1.30, .140), (-.08, -.14, .80, 1.37, .150), (-.24, -.18, .70, 1.41, .155), (-.38, -.13, .60, 1.44, .150)):   # alt kol: kökten sağ köşeye yatan tutamlar
    tut([(x0, .66), (x0 + .05, .90), (x0 + .20, 1.12), (x0 * .42 + ex * .58 + .01, (1.12 + ey) / 2 + .06), (ex, ey)], dz, w, .115, ALT)
for ex, ey, dz, w in ((-.62, 1.18, .02, .165), (-.55, 1.24, .11, .145), (-.55, 1.24, -.10, .145), (-.50, 1.33, .03, .135), (-.46, 1.17, .06, .130), (-.46, 1.18, -.05, .130)):   # sol köşe: içeriden aşağı sola çıkan sivri tutamlar
    q = ey - 1.2; tut([(.14, 1.74 + .3 * q), (-.06, 1.60 + .3 * q), (-.32, 1.41 + .6 * q), (ex, ey)], dz, w, .10, ('#ffbd1e', '#ffe552'))
for x0, y0, dz, ex, ey, w, yk in ((-.30, 1.30, .02, .62, 2.24, .165, .035), (-.26, 1.27, .13, .58, 2.12, .150, .03), (-.26, 1.28, -.12, .59, 2.14, .150, .03), (-.12, 1.25, .13, .55, 1.95, .140, .015), (-.10, 1.26, -.13, .56, 1.97, .140, .015), (-.02, 1.26, .02, .52, 1.83, .125, .0), (-.32, 1.37, .05, .52, 2.18, .130, .06)):   # üst kol: tepeye sivrilen tutamlar
    a, b = np.array([x0, y0]), np.array([ex, ey]); n = np.array([-(b - a)[1], (b - a)[0]]); n = n / np.linalg.norm(n); tut([a, a + (b - a) * .30 + n * yk, a + (b - a) * .60 + n * yk, a + (b - a) * .84 + n * yk * .25, b], dz, w, .110, UST)
def genis(t, kok=1.): return np.where(t < .16, np.sqrt(np.maximum(0, 1 - (1 - np.clip(t / .16, 0, 1)) ** 2)) * (1 - kok) + kok, 1) * (.82 + .18 * np.sin(np.pi * np.clip(t / .6, 0, 1))) * np.maximum(0, 1 - np.clip((t - .22) / .78, 0, 1) ** 1.75)
def cerceve(M):
    Tn = nrm(np.gradient(M, axis=0)); N = np.zeros_like(M); o = len(M) // 2; f = lambda a, b: nrm(a - b * a.dot(b)); N[o] = f(np.array([0, 0, 1.]), Tn[o])
    for i in range(o + 1, len(M)): N[i] = f(N[i - 1], Tn[i])
    for i in range(o - 1, -1, -1): N[i] = f(N[i + 1], Tn[i])
    return Tn, N, np.cross(Tn, N)
def renk(t, s, c): t = sm(.05, .95, t)[:, None]; return np.clip((hx(c[0]) * (1 - t) + hx(c[1]) * t) * s[:, None], 0, 1)
def yap(K=6, HN=9):
    sf = sifirla(); r = np.random.default_rng(5); lo_V, lo_U, lo_T, k0, hepsi, dusuk = [], [], [], 0, [], []; sut = 7; sat = 3
    for j, (Q, w, d, ck, kk) in enumerate(L):
        t = np.linspace(0, 1, HN); M = cr(Q, t); Tn, N, Bn = cerceve(M); g = np.maximum(genis(t, kk), .0); ph = np.arange(K + 1) * 2 * np.pi / K; u0, v0 = (j % sut) / sut, (j // sut) / sat; p = .010
        X = M[:, None] + (N[:, None] * np.cos(ph)[None, :, None] * d + Bn[:, None] * np.sin(ph)[None, :, None] * w) * g[:, None, None]; U = np.stack(np.broadcast_arrays(u0 + p + ph[None] / (2 * np.pi) * (1 / sut - 2 * p), 1 - (v0 + p + t[:, None] * (1 / sat - 2 * p))), -1)
        T = [];
        for a in range(HN - 1):
            for k in range(K):
                q = (a * (K + 1) + k, a * (K + 1) + k + 1, (a + 1) * (K + 1) + k + 1, (a + 1) * (K + 1) + k)
                if a < HN - 2 or g[-1] > 1e-3: T.append((q[0], q[1], q[2]) if (a + k) % 2 else (q[0], q[1], q[3])); T.append((q[0], q[2], q[3]) if (a + k) % 2 else (q[1], q[2], q[3]))
                else: T.append((q[0], q[1], q[2]))
        T = np.array(T); V = X.reshape(-1, 3); ar = np.linalg.norm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]), axis=1); T = T[ar > 1e-7]; vol = (V[T[:, 0]] - M.mean(0)) * np.cross(V[T[:, 1]] - M.mean(0), V[T[:, 2]] - M.mean(0)); T = T if vol.sum() > 0 else T[:, ::-1]
        lo_V.append(V); lo_U.append(U.reshape(-1, 2)); lo_T.append(T + k0); k0 += len(V)
        # yüksek: dıştan içe iki sıra tel + çekirdek
        n1 = 15; tt = np.linspace(0, 1, 14); M2 = cr(Q, tt); _, N2, B2 = cerceve(M2); S_ = []; R_ = []
        for i in range(n1 + 5):
            dis_ = i < n1; f = 2 * np.pi * (i + .3 * r.random()) / n1 if dis_ else r.random() * 6.283; rr = .84 if dis_ else .97; son = 1 - (.0 if dis_ else .16) * r.random() - .05 * r.random(); te = tt * son; Me = cr(Q, te); _, Ne, Be = cerceve(Me); ge = genis(te, kk); dal = 1 + .05 * np.sin(te * 9 + r.random() * 6); f2 = f + .22 * np.sin(te * 3 + r.random() * 6) * te
            C = Me + (Ne * (np.cos(f2) * d * rr * dal)[:, None] + Be * (np.sin(f2) * w * rr * dal)[:, None]) * ge[:, None]; yar = (np.hypot(np.cos(f) * w, np.sin(f) * d) * .30 + .004) * (1. if dis_ else .55); S_.append([(*Bl(c), max(.0015, yar * (.25 + .75 * a_) * (1 if a_ > .02 else .2)), 0) for c, a_ in zip(C, ge)]); R_.append((.94 + .10 * r.random()) if dis_ else 1.08)
        S_.append([(*Bl(c), max(.001, a_ * min(w, d) * .96), 0) for c, a_ in zip(M2, genis(tt, kk))]); R_.append(.95)
        e = egri('tel%d' % j, S_, 1., 5); e.data.bevel_resolution = 2; h = aga(e); bpy.data.objects.remove(e); h.data.shade_smooth(); Vh = np.empty(len(h.data.vertices) * 3, np.float32); h.data.vertices.foreach_get('co', Vh); Vh = Vh.reshape(-1, 3); n = len(Vh) // len(S_); s_ = np.repeat(R_, n); s_ = np.r_[s_, np.ones(len(Vh) - len(s_))]
        c = h.data.color_attributes.new('renk', 'FLOAT_COLOR', 'POINT'); boy = cr(Q, np.linspace(0, 1, 60)); from scipy.spatial import cKDTree; tb = cKDTree(boy).query(np.stack([Vh[:, 0], Vh[:, 2], -Vh[:, 1]], 1))[1] / 59.; c.data.foreach_set('color', np.c_[renk(tb, s_, ck), np.ones(len(Vh))].astype(np.float32).ravel()); hepsi.append(h)
    V, U, T = np.concatenate(lo_V), np.concatenate(lo_U), np.concatenate(lo_T); ky = np.unique(np.round(V, 5), axis=0, return_inverse=True)[1].ravel(); f = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); N = np.zeros((ky.max() + 1, 3)); [np.add.at(N, ky[T[:, i]], f) for i in range(3)]; N = nrm(N)[ky]
    print('düşük', len(V), len(T), 'yüksek', sum(len(h.data.vertices) for h in hepsi), flush=True); np.savez_compressed(os.path.join(B0, 'yildirim.npz'), V=V.astype(np.float32), U=U.astype(np.float32), T=T.astype(np.uint16), N=N.astype(np.float32))
    S = 1024; n_, a_, r_ = resim('n', S, (.5, .5, 1, 1), True), resim('ao', S, (1, 1, 1, 1), True), resim('r', S, (.95, .62, .1, 1), True); w = bpy.data.worlds.new('w'); sf.world = w; w.light_settings.distance = .20; sf.render.bake.use_clear = False; k = 0
    # saç rengi dip tutamları gölge atsın diye kaba bir halka
    for j, h in enumerate(hepsi):
        m = bpy.data.meshes.new('lo%d' % j); Vj, Tj, Uj = lo_V[j], lo_T[j] - k, lo_U[j]; m.from_pydata(Bl(Vj).tolist(), [], Tj.tolist()); m.shade_smooth(); l = m.uv_layers.new(name='uv'); I = np.empty(len(m.loops), np.int32); m.loops.foreach_get('vertex_index', I); l.uv.foreach_set('vector', Uj[I].astype(np.float32).ravel()); m.normals_split_custom_set_from_vertices(Bl(N[k:k + len(Vj)]).tolist()); k += len(Vj); o = bagla(bpy.data.objects.new('lo%d' % j, m)); malzeme(o, n_)
        pisir('NORMAL', o, [h], n_, .048, .14, 4); pisir('AO', o, [h], a_, .048, .14, 40); renkli(h, 'renk'); pisir('EMIT', o, [h], r_, .048, .14, 4); o.hide_render = True
    al = lambda i: np.array(i.pixels[:], np.float32).reshape(S, S, 4)[::-1, :, :3]; from scipy.ndimage import median_filter; ao = median_filter(al(a_)[..., :1], (11, 5, 1)); from scipy.ndimage import gaussian_filter; b = gaussian_filter(ao, (16, 9, 0)); g = np.maximum(.4, 1 - .80 * (1 - np.clip(b, 0, 1))) * (1 + .22 * np.clip(ao - b, -.5, .3)); C = median_filter(al(r_), (9, 3, 1)) * np.concatenate([g ** .22, g ** .85, g ** 1.3], -1)   # gölge sıcak kalır: sarı griye değil turuncuya döner
    KAR = os.path.join(B0, '..', '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'karakter'); f = lambda A, n: Image.fromarray(np.round(np.clip(A, 0, 1) * 255).astype(np.uint8)).resize((n, n), Image.LANCZOS); f(C, 512).save(os.path.join(KAR, 'sac_yildirim.png'), optimize=True); f(al(n_), 512).save(os.path.join(KAR, 'sac_yildirim_n.png'), optimize=True)
if __name__ == '__main__': yap()
