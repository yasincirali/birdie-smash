# Yarı kenar çöküşü (QEM): köşeler aynı kalır, yalnız üçgen listesi seyrelir. Dikiş ve açık kenarlar korunur.
import numpy as np, heapq
def sade(V, T, W, hedef):
    k = np.unique(np.round(V, 5), axis=0, return_inverse=True)[1].ravel(); nk = k.max() + 1; Q = np.zeros((nk, 4, 4)); P = np.zeros((nk, 3)); P[k] = V; n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); al = np.linalg.norm(n, axis=1); n = n / np.maximum(al, 1e-12)[:, None]; pl = np.c_[n, -(n * V[T[:, 0]]).sum(1)]; K = pl[:, :, None] * pl[:, None, :] * al[:, None, None]
    for j in range(3): np.add.at(Q, k[T[:, j]], K)
    F = [list(t) for t in T]; canli = [True] * len(F); kom = [set() for _ in range(len(V))]; dog = {}
    for i, t in enumerate(F):
        for v in t: kom[v].add(i)
        for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0])): dog[(k[a], k[b])] = dog.get((k[a], k[b]), 0) + 1
    ayni = [[] for _ in range(nk)]; [ayni[k[v]].append(v) for v in range(len(V)) if kom[v]]
    acik = np.zeros(nk, bool)
    for (a, b), c in dog.items():
        if c + dog.get((b, a), 0) != 2: acik[a] = acik[b] = True
    kalan = len(F); tasi = {}
    def mal(a, b):   # a → b (konum düğümleri)
        v = np.r_[P[b], 1]; return float(v @ (Q[a] + Q[b]) @ v) + 1e-7 * float(((P[a] - P[b]) ** 2).sum())
    H = []; sur = [0] * nk
    def it(a):
        for v in ayni[a]:
            for i in kom[v]:
                if canli[i]:
                    for u in F[i]:
                        b = k[u]
                        if b != a and not (acik[a] and not acik[b]): heapq.heappush(H, (mal(a, b), a, b, sur[a], sur[b]))
    [it(a) for a in range(nk)]; olu = [False] * nk
    while kalan > hedef and H:
        c, a, b, sa, sb = heapq.heappop(H)
        if olu[a] or olu[b] or sa != sur[a] or sb != sur[b]: continue
        # her uv köşesi için aynı üçgeni paylaşan b köşesi
        es = {}; ok = True
        for v in ayni[a]:
            e = [u for i in kom[v] if canli[i] for u in F[i] if k[u] == b]
            if not e: ok = False; break
            es[v] = e[0]
        if not ok: continue
        fl = False
        for v in ayni[a]:
            for i in kom[v]:
                if not canli[i] or any(k[u] == b for u in F[i]): continue
                p = [P[k[u]] for u in F[i]]; q = [P[b] if k[u] == a else P[k[u]] for u in F[i]]; n0, n1 = np.cross(p[1] - p[0], p[2] - p[0]), np.cross(q[1] - q[0], q[2] - q[0])
                if n0 @ n1 < .25 * np.linalg.norm(n0) * np.linalg.norm(n1) + 1e-16: fl = True; break
            if fl: break
        if fl: continue
        for v in ayni[a]:
            for i in list(kom[v]):
                if not canli[i]: continue
                if any(k[u] == b for u in F[i]): canli[i] = False; kalan -= 1
                else: F[i] = [es[v] if u == v else u for u in F[i]]; kom[es[v]].add(i)
        Q[b] += Q[a]; olu[a] = True; sur[b] += 1; it(b)
        for v in ayni[b]:
            for i in kom[v]:
                if canli[i]:
                    for u in F[i]:
                        if k[u] != b: x = k[u]; heapq.heappush(H, (mal(x, b), x, b, sur[x], sur[b])) if not (acik[x] and not acik[b]) else None
    return np.array([F[i] for i in range(len(F)) if canli[i]])
