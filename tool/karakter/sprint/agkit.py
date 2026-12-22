# Derili ağı numpy ile okuyup yazan ortak parça (anatomi.py, tip_beden.py): köşe, üçgen, UV, köşe normali, ağırlık.
import bpy, numpy as np, mathutils
from mathutils.bvhtree import BVHTree

def birim(v): return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-12)
def adim(a, b, x): t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)

class Ag:
    def __init__(s, V, T, UV, N, MI, W, mats, ad): s.V, s.T, s.UV, s.N, s.MI, s.W, s.mats, s.ad = V, T, UV, N, MI, W, mats, ad
    @staticmethod
    def oku(o, KEM):
        me = o.data; M = np.array(o.matrix_world); n = len(me.vertices); V = np.empty(n * 3); me.vertices.foreach_get('co', V); V = V.reshape(-1, 3) @ M[:3, :3].T + M[:3, 3]
        me.calc_loop_triangles(); k = len(me.loop_triangles); L = np.empty(k * 3, int); me.loop_triangles.foreach_get('loops', L); T = np.empty(k * 3, int); me.loop_triangles.foreach_get('vertices', T)
        MI = np.empty(k, int); me.loop_triangles.foreach_get('material_index', MI); cn = np.empty(len(me.loops) * 3, np.float32); me.corner_normals.foreach_get('vector', cn)
        N = birim(cn.reshape(-1, 3)[L] @ np.linalg.inv(M[:3, :3])).reshape(-1, 3, 3); UV = np.zeros((k, 3, 2))
        if me.uv_layers.active: u = np.empty(len(me.loops) * 2, np.float32); me.uv_layers.active.data.foreach_get('uv', u); UV = u.reshape(-1, 2)[L].reshape(-1, 3, 2).astype(float)
        W = np.zeros((n, len(KEM))); ix = {k: i for i, k in enumerate(KEM)}; g2 = {g.index: ix[g.name] for g in o.vertex_groups if g.name in ix}
        for v in me.vertices:
            for g in v.groups:
                if g.group in g2: W[v.index, g2[g.group]] = g.weight
        return Ag(V, T.reshape(-1, 3), UV, N, MI, W, list(me.materials), o.name)
    def yaz(s, o, KEM):
        """o nesnesinin ağını yeniler (dünya = yerel); en çok 4 ağırlık, normalize."""
        W = s.W.copy(); alt = np.sort(W, 1)[:, -4][:, None]; W[W < np.maximum(alt, .008)] = 0; W /= W.sum(1, keepdims=True) + 1e-12
        me = bpy.data.meshes.new(s.ad); me.vertices.add(len(s.V)); me.vertices.foreach_set('co', s.V.ravel()); k = len(s.T); me.loops.add(k * 3); me.loops.foreach_set('vertex_index', s.T.ravel().astype(np.int32)); me.polygons.add(k); me.polygons.foreach_set('loop_start', np.arange(k) * 3)
        me.uv_layers.new(name='UVMap').data.foreach_set('uv', s.UV.ravel().astype(np.float32))
        for m in s.mats: me.materials.append(m)
        me.polygons.foreach_set('material_index', s.MI.astype(np.int32)); me.polygons.foreach_set('use_smooth', np.ones(k, bool)); me.update()
        me.normals_split_custom_set(birim(s.N).reshape(-1, 3).tolist())
        eski = o.data; o.data = me; o.matrix_world = mathutils.Matrix.Identity(4)
        if eski.users == 0: bpy.data.meshes.remove(eski)
        me.name = s.ad; o.vertex_groups.clear()
        for j, b in enumerate(KEM):
            i = np.nonzero(W[:, j])[0]
            if len(i):
                g = o.vertex_groups.new(name=b)
                for q in i: g.add([int(q)], float(W[q, j]), 'REPLACE')
        return o
    def kopya(s): return Ag(s.V.copy(), s.T.copy(), s.UV.copy(), s.N.copy(), s.MI.copy(), s.W.copy(), list(s.mats), s.ad)
    # ---- topoloji
    def kenar(s):
        E = np.sort(np.concatenate([s.T[:, [0, 1]], s.T[:, [1, 2]], s.T[:, [2, 0]]]), 1); return np.unique(E, axis=0, return_counts=True)
    def parcalar(s):
        p = np.arange(len(s.V))
        def bul(i):
            while p[i] != i: p[i] = p[p[i]]; i = p[i]
            return i
        for a, b in s.kenar()[0]: a, b = bul(a), bul(b); p[a] = b
        k = np.array([bul(i) for i in range(len(p))]); return [np.nonzero(k == u)[0] for u in np.unique(k)]
    def sinirlar(s):
        E, c = s.kenar(); B = E[c == 1]; kom = {}
        for a, b in B: kom.setdefault(a, []).append(b); kom.setdefault(b, []).append(a)
        gor = set(); R = []
        for v in kom:
            if v in gor: continue
            st = [v]; gor.add(v); r = []
            while st:
                x = st.pop(); r.append(x)
                for y in kom[x]:
                    if y not in gor: gor.add(y); st.append(y)
            R.append(np.array(r))
        return R
    def komsu(s):
        import scipy.sparse as sp
        E, _ = s.kenar(); n = len(s.V); A = sp.coo_matrix((np.ones(len(E) * 2), (np.r_[E[:, 0], E[:, 1]], np.r_[E[:, 1], E[:, 0]])), (n, n)).tocsr(); d = np.asarray(A.sum(1)).ravel(); return sp.diags(1 / np.maximum(d, 1)) @ A
    def yumusat(s, X, k, tur=10, lam=.5, mu=-.53):
        """X alanını (konum ya da ağırlık) k (0–1, köşe başına) kadar yumuşatır; mu < 0: Taubin (hacim korur), None: yalnız Laplace."""
        L = s.komsu(); k = np.asarray(k)[:, None]
        for _ in range(tur):
            X = X + k * lam * (L @ X - X)
            if mu is not None: X = X + k * mu * (L @ X - X)
        return X
    # ---- normal
    def kose_normali(s, V=None):
        V = s.V if V is None else V; g = np.cross(V[s.T[:, 1]] - V[s.T[:, 0]], V[s.T[:, 2]] - V[s.T[:, 0]]); n = np.zeros_like(V)
        for i in range(3): np.add.at(n, s.T[:, i], g)
        return birim(n)
    def tasi(s, V1, esik=1e-5):
        """Köşeleri taşır; yalnız etkilenen köşelerin normalini, eski kırıklığı koruyarak günceller."""
        a, b = s.kose_normali(), s.kose_normali(V1); et = np.linalg.norm(b - a, axis=1) > 1e-3; d = (b - a)[s.T]; k = et[s.T]; s.N[k] = birim(s.N[k] + d[k]); s.V = V1
    def sil(s, yuz):
        """yuz maskesindeki üçgenleri ve boşta kalan köşeleri siler."""
        t = ~yuz; s.T, s.UV, s.N, s.MI = s.T[t], s.UV[t], s.N[t], s.MI[t]; kul = np.zeros(len(s.V), bool); kul[s.T.ravel()] = True; yer = np.cumsum(kul) - 1; s.V, s.W = s.V[kul], s.W[kul]; s.T = yer[s.T]
    def ayir(s, yuz): b = s.kopya(); b.sil(~yuz); s.sil(yuz); return b
    def ekle(s, b, mi=None):
        n = len(s.V); s.V = np.r_[s.V, b.V]; s.T = np.r_[s.T, b.T + n]; s.UV = np.r_[s.UV, b.UV]; s.N = np.r_[s.N, b.N]; s.MI = np.r_[s.MI, b.MI if mi is None else np.full(len(b.T), mi)]; s.W = np.r_[s.W, b.W]
    def bvh(s): return BVHTree.FromPolygons(s.V.tolist(), s.T.tolist())
    def agirlik_al(s, P, bvh=None):
        """P noktalarının en yakın yüzeydeki ağırlığı (üçgen içi karışım)."""
        bvh = bvh or s.bvh(); R = np.zeros((len(P), s.W.shape[1]))
        for i, p in enumerate(P):
            q, _, t, _ = bvh.find_nearest(p.tolist()); a, b, c = s.V[s.T[t]]; q = np.array(q); v0, v1, v2 = b - a, c - a, q - a; d00, d01, d11, d20, d21 = v0 @ v0, v0 @ v1, v1 @ v1, v2 @ v0, v2 @ v1; m = d00 * d11 - d01 * d01
            v, w = ((d11 * d20 - d01 * d21) / m, (d00 * d21 - d01 * d20) / m) if abs(m) > 1e-18 else (0, 0); k = np.clip([1 - v - w, v, w], 0, 1); R[i] = (k / k.sum()) @ s.W[s.T[t]]
        return R

def izgara(P, kapali=True, uv=(0, 0), W=None, mats=(), ad='x', kapak=False):
    """P[i][k] ızgarasından yumuşak gölgeli Ag (i çevre). Dışa bakan sarım: i artınca ve k artınca normal = di × dk yönünde ters çevrilmez; çağıran 'cevir' ile düzeltir."""
    P = np.asarray(P, float); n, m = P.shape[:2]; V = P.reshape(-1, 3); T = []
    for i in range(n if kapali else n - 1):
        j = (i + 1) % n
        for k in range(m - 1): a, b, c, d = i * m + k, j * m + k, j * m + k + 1, i * m + k + 1; T += [(a, b, c), (a, c, d)]
    T = np.array(T); g = Ag(V, T, np.tile(np.array(uv, float), (len(T), 3, 1)), np.zeros((len(T), 3, 3)), np.zeros(len(T), int), W if W is not None else np.zeros((len(V), 1)), list(mats), ad); g.N = g.kose_normali()[g.T]; return g
def cevir(g): g.T = g.T[:, [0, 2, 1]]; g.UV = g.UV[:, [0, 2, 1]]; g.N = -g.N[:, [0, 2, 1]]; return g
def disa(g, merkez):
    """normal merkezden dışarı bakmıyorsa çevirir (tüm parça birlikte)."""
    c = g.V[g.T].mean(1); return cevir(g) if ((c - merkez(c)) * g.N.mean(1)).sum(1).mean() < 0 else g
def fourier(aci, deger, h):
    """Kapalı eğriye düşük frekanslı uyum: f(açı) döner."""
    A = lambda t: np.column_stack([np.ones_like(t)] + [f(j * t) for j in range(1, h + 1) for f in (np.cos, np.sin)]); t = np.asarray(aci, float); C = np.linalg.lstsq(A(t).T @ A(t) + 1e-6 * np.eye(2 * h + 1), A(t).T @ np.asarray(deger), rcond=None)[0]; return lambda x: A(np.asarray(x, float)) @ C

DISA_AKTAR = dict(use_selection=False, object_types={'EMPTY', 'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_armature_deform_only=False, add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
    bake_anim_step=1.0, bake_anim_simplify_factor=0.01, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
