# Ruh omuzluğu, 2. adım: benzetimden düşük ağ, yüksek ayrıntılı modeller ve normal/gölge/renk pişirme (Blender Cycles).
# python3 ruh_kumas.py /tmp/ruh_k.npz && python3 ruh.py /tmp/ruh_k.npz   → ruh.npz, ruh_n.png, ruh_ao.png, ruh_renk.png; sonra sirt/disa.py pelerin.ruh
import sys, os, numpy as np, bpy, bmesh
B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B, os.path.join(B, '..', 'sirt')]
from bl import *; from kalip import *; import pelerin as PL
from scipy.interpolate import RectBivariateSpline as RB
from scipy.ndimage import gaussian_filter
B = os.path.dirname(os.path.abspath(__file__)); Bl = lambda P: np.stack([P[..., 0], -P[..., 2], P[..., 1]], -1); Oy = lambda P: np.stack([P[..., 0], P[..., 2], -P[..., 1]], -1)
def ag(ad, V, T, N=None, UV=None, renk=None):
    m = bpy.data.meshes.new(ad); m.from_pydata(np.asarray(V, float).tolist(), [], np.asarray(T).tolist()); m.update(); m.shade_smooth()
    if UV is not None: l = m.uv_layers.new(name='uv'); L = np.empty(len(m.loops), np.int32); m.loops.foreach_get('vertex_index', L); l.uv.foreach_set('vector', np.asarray(UV, np.float32)[L].ravel())
    if renk is not None: c = m.color_attributes.new('renk', 'FLOAT_COLOR', 'POINT'); c.data.foreach_set('color', np.c_[renk, np.ones(len(V))].astype(np.float32).ravel())
    if N is not None: m.normals_split_custom_set_from_vertices(np.asarray(N, float).tolist())
    return bagla(bpy.data.objects.new(ad, m))
def kare(R, K): i, j = np.meshgrid(np.arange(R - 1), np.arange(K - 1), indexing='ij'); a = i * K + j; return np.stack([a, a + 1, a + K + 1, a + K], -1).reshape(-1, 4)
def yon_n(X): N = nr(np.cross(np.gradient(X, axis=1), np.gradient(X, axis=0))); return N if (N * (X - C0)).sum() > 0 else -N
def levha(ad, X, h, kal):   # kalın, kenarı yuvarlak yüksek ayrıntılı kumaş: X ızgara, h dışa kabartma
    N = yon_n(X); R, K = X.shape[:2]; F = kare(R, K); A = X + N * h[..., None]; P = A[1, 0] - A[0, 0]; q = A.reshape(-1, 3)[F]; n = np.cross(q[:, 1] - q[:, 0], q[:, 3] - q[:, 0]).sum(0) @ N.reshape(-1, 3)[F[:, 0]].sum(0); F = F if n > 0 else F[:, ::-1]
    C = X - N * kal; V = [A.reshape(-1, 3), C.reshape(-1, 3)]; T = [F, F[:, ::-1] + R * K]; k = np.r_[np.arange(K), np.arange(1, R) * K + K - 1, (R - 1) * K + np.arange(K - 2, -1, -1), np.arange(R - 2, 0, -1) * K]; D = nr(np.gradient(X, axis=0)); E = nr(np.gradient(X, axis=1)); r, c = k // K, k % K; dy = nr(D[r, c] * ((r == R - 1) * 1. - (r == 0))[:, None] + E[r, c] * ((c == K - 1) * 1. - (c == 0))[:, None]); o = 2 * R * K; hal = [k]
    for f in (.25, .5, .75): a = np.pi * f; V.append((A[r, c] + C[r, c]) / 2 + N[r, c] * ((h[r, c] + kal) / 2 * np.cos(a))[:, None] + dy * (kal * .55 * np.sin(a))); hal.append(o + np.arange(len(k))); o += len(k)
    hal.append(k + R * K)
    for a, b in zip(hal, hal[1:]): f = np.stack([a, b, np.roll(b, -1), np.roll(a, -1)], -1); T.append(f if n > 0 else f[:, ::-1])
    V = np.concatenate(V); T = np.concatenate(T); return ag(ad, Bl(V), T)
def incelt(X, U, V, R, K, s=0): u, v = np.linspace(-1, 1, K), np.linspace(0, 1, R); return np.stack([RB(V[:, 0], U[0], X[..., k], s=s)(v, u) for k in range(3)], -1), *np.meshgrid(u, v)
# ---- omuz hayaleti (birim: gövde yarıçapı 1; Blender eksenleri, yüz −y) ----
def hayalet():
    mb = bpy.data.metaballs.new('ruh'); mb.resolution = .045; mb.threshold = .3; o = bagla(bpy.data.objects.new('ruh', mb))
    def top(p, r, st=2., b=None):
        e = mb.elements.new(type='BALL' if b is None else 'ELLIPSOID'); e.co = p; e.radius = r * 1.32; e.stiffness = st
        if b: e.size_x, e.size_y, e.size_z = b
    top((0, 0, .06), 1.0); top((0, .02, -.45), .82)
    for a in np.linspace(0, 2 * np.pi, 7, endpoint=False): top((.62 * np.sin(a), .56 * np.cos(a), -.92 - .06 * np.cos(3 * a)), .34)   # dalgalı etek
    for x in (-1, 1): top((x * 1.02, -.34, -.12), .27); top((x * 1.24, -.44, .02), .20)   # kollar öne
    Q = cr(np.array([(0, .05, .85), (.02, .16, 1.28), (.12, .34, 1.62), (.34, .44, 1.80), (.56, .36, 1.74), (.60, .22, 1.56)]), np.linspace(0, 1, 26))   # tepeden kıvrılan duman
    for i, q in enumerate(Q): top(q, .50 * (1 - i / 25) ** .8 + .075, 3.)
    d = bpy.context.evaluated_depsgraph_get(); m = bpy.data.meshes.new_from_object(o.evaluated_get(d)); h = bagla(bpy.data.objects.new('ruh_hi', m)); bpy.data.objects.remove(o)
    r = h.modifiers.new('r', 'REMESH'); r.mode = 'VOXEL'; r.voxel_size = .022; k = h.modifiers.new('s', 'SMOOTH'); k.factor = .5; k.iterations = 12; uygula(h); return h
def kose(o): V = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', V); return V.reshape(-1, 3).astype(float)
def norm(o): V = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertex_normals.foreach_get('vector', V); return V.reshape(-1, 3).astype(float)
def yuz_boya(V, N):   # köşe rengi ve kabartma: göz, ışığı, ağız, dil, yanak
    x, z = V[:, 0], V[:, 2]; on = sm(-.05, -.35, N[:, 1]); a = abs(x); f = lambda d: sm(.018, -.018, d) * on; C = gecis([(0, '#5fd8c8'), (.22, '#b4f5ea'), (.42, '#f6fffd'), (.62, '#ffffff'), (.80, '#c4f8ee'), (1, '#63dccd')], np.clip((z + 1.15) / 2.95, 0, 1))
    goz = np.hypot((a - .34) * 1.28, z - .16) - .215; isik = np.hypot(x - np.sign(x) * .34 + .07, z - .25) - .068; isik2 = np.hypot(x - np.sign(x) * .34 - .06, z - .06) - .032; ag_ = np.maximum(np.hypot(x * .92, z + .16) - .20, z + .17); dil = np.maximum(np.hypot(x * 1.15, z + .36) - .12, ag_ + .02)
    b = .75 * sm(.17, .05, np.hypot(a - .60, (z + .12) * 1.35)) * on; C = kar(C, hx('#ff9ec4'), b)
    for d, r in ((goz, '#1d1440'), (isik, '#ffffff'), (isik2, '#b9a8ff'), (ag_, '#1d1440'), (dil, '#ff7f9f')): C = kar(C, hx(r), f(d))
    return C, .035 * sm(.02, -.12, goz) * on - .050 * sm(.02, -.06, ag_) * on + .02 * sm(0, -.05, dil) * on
def hazirla(yol):
    z = np.load(yol); X = gaussian_filter(z['X'], (.6, .6, 0)); U, V = z['U'], z['V']; sifirla(); h = hayalet(); V0 = kose(h); print('hayalet', len(V0), V0.min(0).round(2), V0.max(0).round(2))
    v = np.r_[np.linspace(0, VS, 8)[:-1], np.linspace(VS, 1, 11)]; u = np.linspace(-1, 1, 41); L = np.stack([RB(V[:, 0], U[0], X[..., k], s=0)(v, u) for k in range(3)], -1); L = dis(L, .045 + .02 * sm(VS - .1, VS + .15, v)[:, None])
    d = aga(h, 'ruh_lo'); a = d.modifiers.new('d', 'DECIMATE'); a.ratio = 460 / (2 * len(V0)); a.use_symmetry = True; a.symmetry_axis = 'X'; uygula(d); t = d.modifiers.new('t', 'TRIANGULATE'); uygula(d); sec(d); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=1.25, island_margin=.03); bpy.ops.object.mode_set(mode='OBJECT')
    d.data.shade_smooth(); P, _, UV, T = numpye(d); T = T.reshape(-1, 3); print('düşük hayalet', len(P), len(T)); O_ = .124
    def don_yap(sg, bak):   # omuzdaki yer: bak yüzün baktığı yön (sağdaki öne, soldaki arkaya dönük: maçta kameraya bakar)
        p, n = PL.toka_yer(sg * 86, 34, .108); f = nr(np.array(bak, float)); xx = nr(np.cross([0, 1., 0], f)); yy = np.cross(f, xx); M = np.stack([xx, yy, f], 1); c = p + np.array([sg * .012, .052, 0]); return lambda Q: c + (Oy(Q) @ M.T) * O_
    don = don_yap(1, (.55, .08, 1)); GV = don(P); GV2 = don_yap(-1, (-.50, .06, -1))(P); np.savez_compressed(os.path.join(B, 'ruh.npz'), X=L.astype(np.float32), U=np.tile(u, (len(v), 1)).astype(np.float32), V=np.tile(v[:, None], (1, 41)).astype(np.float32), GV=GV.astype(np.float32), GV2=GV2.astype(np.float32), GU=np.stack([UV[:, 0], 1 - UV[:, 1]], 1).astype(np.float32), GT=T.astype(np.int32))
    return X, U, V, h, don
def pisirme(X, U, V, h, don):
    s = PL.ruh(ham=True); S = s.t.S; n_, a_, r_ = resim('n', S, (.5, .5, 1, 1), True), resim('ao', S, (1, 1, 1, 1), True), resim('r', S, (0, 0, 0, 1), True); w = bpy.data.worlds.new('w'); bpy.context.scene.world = w; w.light_settings.distance = .22; bpy.context.scene.render.bake.use_clear = False
    # yüksek pelerin
    XH, UH, VH = incelt(X, U, V, 380, 560); XH = dis(XH, .040); u, v = (UH + 1) / 2, VH; gh, goz, isik, ag_, dil, _ = PL.hayalet_iz(u, v); e = PL.etek_iz(u, v); y = np.minimum(u, 1 - u) * 1.6
    H = .020 * sm(.004, -.050, gh) + .006 * sm(.006, -.004, gh) - .006 * sm(.012, .0, abs(gh - .013)) + .007 * sm(.010, -.028, goz) - .010 * sm(.004, -.012, ag_) + .006 * sm(.002, -.012, dil) + .009 * sm(.026, .012, e) - .005 * sm(.010, 0, abs(e - .034)) + .006 * sm(.022, .010, y) - .004 * sm(.010, 0, abs(y - .030)) + .0045 * (PL.dikis_iz(gh - .013, u, v) + PL.dikis_iz(e - .034, u, v, 70) + PL.dikis_iz(y - .030, u, v, 70)); H = gaussian_filter(H, .8)
    hi = {'ana': [levha('H_ana', XH, H, .012)]}; X2, U2, V2, vg = s.ust; XU, UU, VU = incelt(X2, U2, V2, 110, 560); hu = .010 * sm(.90, .96, VU) - .005 * sm(.05, 0, abs(VU - .84)) + .0045 * sm(.030, .016, abs(VU - .84)) * (np.sin((UU + 1) * np.pi * 62) > -.35); hi['ust'] = [levha('H_ust', XU, gaussian_filter(hu, .8), .012)]
    for k in ('ana_ic', 'kenar'): hi[k] = hi['ana'] + hi['ust']
    hi['ust_ic'] = hi['ust']
    # toka: altın halka, faset taş
    p, n = s.toka; q = Bl(p), Bl(n); from mathutils import Vector; don_ = Vector(q[1]).to_track_quat('Z', 'Y'); L = []
    for ad, f, r, zz in (('halka', lambda: bpy.ops.mesh.primitive_torus_add(major_radius=.062, minor_radius=.014, major_segments=96, minor_segments=24), '#f0b93a', .012), ('taban', lambda: bpy.ops.mesh.primitive_cylinder_add(radius=.062, depth=.02, vertices=64), '#8a5a14', .0), ('tas', lambda: bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=.046), '#38d6c4', .014)):
        f(); o = bpy.context.object; o.rotation_mode = 'QUATERNION'; o.rotation_quaternion = don_; o.location = Vector(q[0]) + Vector(q[1]) * zz; o.name = 'H_' + ad
        if ad == 'tas': o.scale = (1, 1, .75); [setattr(f_, 'use_smooth', False) for f_ in o.data.polygons]
        else: o.data.shade_smooth()
        K = kose(o); c = o.data.color_attributes.new('renk', 'FLOAT_COLOR', 'POINT'); g = np.clip(.80 + .35 * K[:, 1] / .06, .5, 1.25)[:, None]; c.data.foreach_set('color', np.c_[np.clip(hx(r) * g, 0, 1), np.ones(len(K))].astype(np.float32).ravel()); L.append(o)
    hi['toka'] = L
    Vh, Nh = kose(h), norm(h); C, d = yuz_boya(Vh, Nh); F = np.array([list(p_.vertices) + ([p_.vertices[-1]] if len(p_.vertices) == 3 else []) for p_ in h.data.polygons]); hi['ruh'] = [ag('H_ruh', Bl(don(Vh + Nh * d[:, None])), [list(dict.fromkeys(f)) for f in F.tolist()], renk=C)]; bpy.data.objects.remove(h)
    lo = {}
    from kalip import normal
    for ad, P in zip(s.ad, s.p):
        if ad == 'ruh_l': continue
        lo.setdefault(ad, []).append(P)
    hepsi = {o for l in hi.values() for o in l}; sonuc = {}
    for ad, L in lo.items():
        o = np.cumsum([0] + [len(P['V']) for P in L]); Vl = np.concatenate([P['V'] for P in L]); T = np.concatenate([P['T'] + k for P, k in zip(L, o)]); Ul = np.concatenate([P['U'] for P in L]); N = normal(Vl, T); a = np.linalg.norm(np.cross(Vl[T[:, 1]] - Vl[T[:, 0]], Vl[T[:, 2]] - Vl[T[:, 0]]), axis=1); T = T[a > 1e-9]; d = ag('L_' + ad, Bl(Vl), T, Bl(N), Ul); malzeme(d, n_)
        if ad in ('yaka', 'bant'): y = ag('H_' + ad, Bl(Vl), T); bm = bmesh.new(); bm.from_mesh(y.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4); bm.to_mesh(y.data); bm.free(); q = y.modifiers.new('s', 'SUBSURF'); q.levels = q.render_levels = 2; hi[ad] = [y]; hepsi.add(y)
        for x in hepsi: x.hide_render = False
        b = {'ana': .035, 'ust': .025, 'ruh': .020, 'toka': .030}.get(ad, .012)
        pisir('NORMAL', d, hi[ad], n_, b, b * 2.2, 4); pisir('AO', d, hi[ad], a_, b, b * 2.2, 40)
        if ad in ('ruh', 'toka'): [renkli(x, 'renk') for x in hi[ad]]; pisir('EMIT', d, hi[ad], r_, b, b * 2.2, 4)
        d.hide_render = True; print(ad, len(T), flush=True)
    for ad, i in (('n', n_), ('ao', a_), ('renk', r_)): A = np.array(i.pixels[:], np.float32).reshape(S, S, 4)[::-1, :, :3]; yaz(os.path.join(B, 'ruh_%s.png' % ad), A if ad != 'ao' else A[..., 0])
if __name__ == '__main__': pisirme(*hazirla(sys.argv[1]))
