# Ruh omuzluğu, 1. adım: pelerinin kumaş benzetimi (Blender Cloth). Çıktı: yüksek çözünürlüklü ızgara X[R, K, 3] (npz), sırt çerçevesinde.
# python3 ruh_kumas.py çıktı.npz   (pip install bpy)
import sys, os, numpy as np, bpy
B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B, os.path.join(B, '..', 'sirt')]
from bl import *
from kalip import *
from scipy.interpolate import RectBivariateSpline as RB
from scipy.ndimage import gaussian_filter
Bl = lambda P: np.stack([P[..., 0], -P[..., 2], P[..., 1]], -1); Oy = lambda P: np.stack([P[..., 0], P[..., 2], -P[..., 1]], -1)   # sırt çerçevesi ↔ Blender
R, K = 50, 81
duman = lambda u: .050 - .150 * abs(np.cos(np.pi * 2.5 * u)) ** 1.6 * (1 - .25 * abs(u))
def ag(ad, X, T): m = bpy.data.meshes.new(ad); m.from_pydata(X.reshape(-1, 3).tolist(), [], T.tolist()); m.update(); return bagla(bpy.data.objects.new(ad, m))
def kare(R, K, kapali=False): i, j = np.meshgrid(np.arange(R - 1), np.arange(K - (not kapali)), indexing='ij'); a = i * K + j; b = i * K + (j + 1) % K; return np.stack([a, b, b + K, a + K], -1).reshape(-1, 4)
def yap():
    s = sifirla(); X, U, V, _ = pelerin(K=61, R=40, boy=-.80, en=.74, kat=3.2, derin=.036, etek=duman, faz=.9)
    u, v = np.linspace(-1, 1, K), np.r_[np.linspace(0, VS, 15)[:-1], np.linspace(VS, 1, R - 14)]; X = np.stack([RB(V[:, 0], U[0], X[..., k], s=0)(v, u) for k in range(3)], -1); U, V = np.meshgrid(u, v)
    rng = np.random.default_rng(4); X[..., 2] -= .012 * gaussian_filter(rng.standard_normal(U.shape), 3.2) * 11 * sm(.3, .6, V)
    c = ag('kumas', Bl(X), kare(R, K)); g = c.vertex_groups.new(name='sabit'); w = 1 - sm(.20, .40, V).ravel()
    for i in np.nonzero(w > .001)[0]: g.add([int(i)], float(w[i]), 'REPLACE')
    a, p = np.meshgrid(np.linspace(0, 2 * np.pi, 64, endpoint=False), np.linspace(.02, 3.0, 40)); d = np.stack([np.sin(p) * np.sin(a), np.cos(p), np.sin(p) * np.cos(a)], -1); G = C0 + d * (S(d) + np.where(p > 1.2, .075, .035))[..., None]
    F = kare(40, 64, True); Q = Bl(G).reshape(-1, 3); n = np.cross(Q[F[:, 1]] - Q[F[:, 0]], Q[F[:, 3]] - Q[F[:, 0]]); F = F if ((Q[F].mean(1) - Bl(C0)) * n).sum() > 0 else F[:, ::-1]; print('sarım', bool(((Q[F].mean(1) - Bl(C0)) * n).sum() > 0)); b = ag('govde', Bl(G), F); b.modifiers.new('c', 'COLLISION'); b.collision.thickness_outer = .012; b.collision.cloth_friction = 12
    m = c.modifiers.new('k', 'CLOTH'); q = m.settings; q.quality = 6; q.mass = .25; q.tension_stiffness = q.compression_stiffness = 18; q.shear_stiffness = 6; q.bending_stiffness = 6; q.tension_damping = q.compression_damping = 8; q.air_damping = 2.5; q.shrink_min = q.shrink_max = -.11; q.vertex_group_mass = 'sabit'; q.pin_stiffness = 4
    e = m.collision_settings; e.collision_quality = 2; e.distance_min = .012; e.use_self_collision = False; e.self_distance_min = .010; s.gravity = (0, 1.6, -7.5); s.frame_start = 1; s.frame_end = 70; m.point_cache.frame_end = 70
    import time; t = time.time()
    for f in range(1, 71):
        s.frame_set(f)
        if f % 10 == 0: print(f, round(time.time() - t, 1), flush=True)
    Y = np.empty(R * K * 3, np.float32); c.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.vertices.foreach_get('co', Y); return Oy(Y.reshape(R, K, 3).astype(float)), U, V
if __name__ == '__main__':
    import time; t = time.time(); X, U, V = yap(); print('benzetim', round(time.time() - t, 1), 's', X.min((0, 1)).round(2), X.max((0, 1)).round(2)); np.savez(sys.argv[1], X=X, U=U, V=V)
