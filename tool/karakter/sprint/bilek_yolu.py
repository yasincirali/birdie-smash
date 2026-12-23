# Vuruş kliplerinde raket ve sağ kol yolu (2026-12-22, yasin: "el bileği insan anatomisi dışına çıkmamalı", gerçek badminton, sağ elli).
#   BS_MODEL=oyuncak python3 -I bilek_yolu.py <giris.fbx> <cikis.fbx> <rapor.json> <MODEL_clips.json> <Match.cs> [klip,klip]
# Ölçüm: vuruşlarda raket temasın çevresinde bir kare öne, bir kare arkaya savruluyordu (smaç: 8 karede toplam 556°, bilek tek karede 124°).
# Neden Euler atlaması değil: klip pişerken çözücü kareleri tek tek çözüyor, komşu karelerde başka çözüme geçiyordu (ilk FBX'te de var).
# Onarım: 1) klipten birbirini tutan kareler seçilir (en kısa yol; savrulan kare atlanır), aralar yumuşak eğriyle dolar; raket temasa tek yönde
# hızlanır, sonra yavaşlar. 2) dirseğin omuz-bilek ekseni çevresindeki yeri bütün klip için birlikte seçilir (Viterbi): bilek koni içinde, kol
# gövde ve başın dışında, sıçrama yok. 3) önkol dönüşü dirsekle bilek arasında paylaşılır. Temas anındaki el, raket yeri ve yönü, klibin iki ucu,
# süreler ve öbür bütün kemikler değişmez. Yalnız upperarm_r, lowerarm_r, hand_r ve raket_pivot döner.
#   HAZIR=<çözülmüş.fbx> ile çözmeden, klipleri o dosyadan yeni FBX'e taşır (~1 dk).
import sys, os, json, math, re, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
from mathutils import Matrix, Quaternion, Vector
from scipy.spatial.transform import Rotation as Rot
FLEX, EXT, RAD, ULN = 78., 68., 19., 29.
BN = 25.   # önkolun nötr burgusu (blok ve file vuruşlarının ortası); iki yana 75 rahat, 90 üst sınır
ATLA = {'smash': (*range(26, 30), 31, 32), 'jump': (24, *range(26, 30), 31, 32), 'rth': (*range(26, 30), 31, 32), 'clear': range(29, 33), 'bh_kill': (13, 14, 15, 18, 19, 20, 22, 23, 25, 26, 27), 'serve': (8, 9, *range(11, 19))}
KAL = {'smash': (30, 33), 'jump': (22, 23, 30, 33), 'rth': (30, 33), 'bh_kill': (21, 24), 'bh_arka_smash': (24, 26, 28)}   # atlanmayan kareler: vuruş sonrası raketin sol kalçaya indiği kare; sıçramada raketin tepeden geçişi
KAYDIR = {'smash': {30: 33}, 'jump': {22: 23, 23: 24, 30: 33}, 'rth': {30: 33}}   # bu anda şu karenin duruşu: raket tepeden bir kare erken geçer, temasa yandan savrulmaz; vuruş sonrası inişi 3 kare erken biter, raket topa yavaşlayarak değil hızla girer   # temastan sonra takılıp kalan ya da savrulan kareler
birim = lambda v: v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)
aci = lambda A, B: math.degrees(math.acos(max(-1., min(1., (np.trace(A.T @ B) - 1) / 2))))
def cerceve(a, n): a = birim(a); n = birim(n - a * (n @ a)); return np.stack([a, n, np.cross(a, n)], 1)
def don(ax, t): return Rot.from_rotvec(birim(ax) * t).as_matrix()
def burgu(RL, RH):
    bl, bh = RL[:, 1], RH[:, 1]; ax = np.cross(bl, bh); s = np.linalg.norm(ax); q = Rot.from_rotvec(ax / s * math.atan2(s, bl @ bh)) if s > 1e-9 else Rot.identity(); x1 = q.apply(RL[:, 0]); x2 = RH[:, 0]
    x1 = birim(x1 - bh * (x1 @ bh)); x2 = birim(x2 - bh * (x2 @ bh)); return math.degrees(math.atan2(np.cross(x1, x2) @ bh, x1 @ x2))
def egri(t, X, w, lam):
    """zaman düğümleri t, veri X (NaN yok), ağırlık w: sum w|x-X|² + lam sum |x''|²"""
    n = len(t); A = np.diag(w.astype(float)); D = np.zeros((n - 2, n))
    for i in range(n - 2): h0, h1 = t[i + 1] - t[i], t[i + 2] - t[i + 1]; D[i, i:i + 3] = np.array([1 / h0, -1 / h0 - 1 / h1, 1 / h1]) * 2 / (h0 + h1) * math.sqrt((h0 + h1) / 2)
    return np.linalg.solve(A + lam * D.T @ D, w[:, None] * X)
def surekli(q):
    q = q.copy()
    for i in range(1, len(q)):
        if q[i] @ q[i - 1] < 0: q[i] = -q[i]
    return q
def ara(t, tk, X):   # doğrusal ara değer (dördeyde sonra normlanır)
    return np.stack([np.interp(t, tk, X[:, j]) for j in range(X.shape[1])], 1)
HARIC = {'bh_over', 'bh_drop'}   # yalnız arka saha backhand klibi olmayan modele düşen eski klipler (Core/Match.cs BH_ESKI): oyunda görünmüyor, dokunma
GERI, KARSI = 35., 50.   # omuz sınırı: üst kol gövdeye göre arkaya ve göğsün önünden karşıya en çok bu kadar (derece)
def omuz(a, k):
    return np.maximum(0, np.degrees(np.arcsin(np.clip(-(a @ k.on), -1, 1))) - GERI) + np.maximum(0, np.degrees(np.arcsin(np.clip(-(a @ k.sag), -1, 1))) - KARSI)
IVME = {'jump': 1.9, 'smash': 2.3, 'bh_arka_smash': 1.5}   # temasa doğru en az bu kadar hızlanır (ortalama hızın katı); smaçta güç burada okunur
GUC = {'smash', 'jump', 'clear', 'rth', 'kill', 'drive', 'low', 'bh_over', 'bh_drive', 'bh_kill', 'bh_low', 'bh_arka_clear', 'bh_arka_smash', 'bh_arka_drive', 'serve', 'serve_gec', 'serve_flick'}   # yumuşak vuruşlar (drop, file, blok) dışında
def zamanla(t, qR, h, N, klip):
    """raketin yolu aynı kalır, zamanı değişir: hız geri salınımdan temasa dek artar, tepe temasta, sonra söner (vuruşun gücü burada okunur)"""
    dt = .05; x = np.unique(np.concatenate([np.arange(0, N + dt / 2, dt), [h]])); v = birim(np.stack([Rot.from_quat(q).as_matrix() @ KAFA for q in ara(x, t, qR)])); ad = np.degrees(np.arccos(np.clip((v[1:] * v[:-1]).sum(1), -1, 1))); S = np.concatenate([[0], np.cumsum(ad)]); hiz = lambda z: (np.interp(z + .5, x, S) - np.interp(z - .5, x, S))
    a = h - 2.
    while a > max(1, h - 8) and hiz(a) > 7: a -= .25
    b = h + 3.
    while b < min(N - 1, h + 8) and hiz(b) > 8: b += .25
    Sa, Sh, Sb = (np.interp(z, x, S) for z in (a, h, b)); S1, S2 = Sh - Sa, Sb - Sh
    if S1 < 8: return np.arange(N + 1.)
    V = min(2.3 * S1 / (h - a), max(3. * S2 / (b - h), IVME.get(klip, 1.) * S1 / (h - a)), 62.); k1 = max(1., V * (h - a) / S1); k2 = max(1., V * (b - h) / max(S2, 1e-6)); k2 = min(k2, 1. if klip == 'jump' else 4.)
    tau = np.arange(N + 1.); Sm = S + np.arange(len(S)) * 1e-7
    for i in range(N + 1):
        if a < i < h: tau[i] = np.interp(Sa + S1 * ((i - a) / (h - a)) ** k1, Sm, x)
        elif h <= i < b: tau[i] = np.interp(Sh + S2 * (1 - (1 - (i - h) / (b - h)) ** k2), Sm, x)
    return tau
class Kare: pass
if __name__ == '__main__':
    src, out, rap, cj, mcs = sys.argv[1:6]; sec = sys.argv[6].split(',') if len(sys.argv) > 6 else None; model = os.environ.get('BS_MODEL', 'oyuncak')
    from temas_kare import Temas; TK = Temas(mcs)   # 2026-12-23'e dek h = CLIP_HIT × N idi, oyunun karesi değil
    s = open(mcs, encoding='utf8').read(); HIT = {k: float(v) for k, v in re.findall(r'\{"(\w+)",\s*(\.\d+)f\}', s[s.index('CLIP_HIT = new'):s.index('CLIP_N = new')])}
    clips = json.load(open(cj))['clips']; BX, BY, BZ, BR = json.load(open(os.path.join(os.path.dirname(cj), 'carpisma.json')))[model].get('bas') or (0, 0, 0, 0)   # Tüycük'ün ayrı başı yok
    HAZIR = os.environ.get('HAZIR'); LOK = {}   # HAZIR=<fbx>: çözme, klipleri daha önce çözülmüş dosyadan taşı (model FBX'i başka işte değiştiyse)
    if HAZIR:
        bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=HAZIR, anim_offset=0.0); P = [o for o in sc.objects if o.type == 'ARMATURE'][0].pose.bones; pv = bpy.data.objects['raket_pivot']
        for o in sc.objects:
            if o.type == 'MESH': o.hide_viewport = True
        for c in clips:
            if c['name'] in HIT and c['name'] not in HARIC and (not sec or c['name'] in sec):
                for f in range(c['first'], c['last'] + 1): sc.frame_set(f); LOK[f] = ([P[b].rotation_quaternion.copy() for b in ('upperarm_r', 'lowerarm_r', 'hand_r')], pv.location.copy(), pv.rotation_euler.copy())
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0)
    A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; f0, f1 = map(int, A.animation_data.action.frame_range); P = A.pose.bones; pv = bpy.data.objects['raket_pivot']; kafa = bpy.data.objects['raket_kafa__cerceve']
    gizli = [o for o in sc.objects if o.type == 'MESH']
    kc = np.array([v.co for v in kafa.data.vertices]); kc = np.array(kafa.matrix_world.to_3x3()) @ ((kc.max(0) + kc.min(0)) / 2) + np.array(kafa.matrix_world.translation); KAFA = np.linalg.inv(np.array(pv.matrix_world)) @ np.append(kc, 1); KAFA = KAFA[:3]
    globals()['KAFA'] = KAFA
    for o in gizli: o.hide_viewport = True
    KOL = ('upperarm_r', 'lowerarm_r', 'hand_r'); K = {}
    n3 = lambda m: np.array(m.to_3x3().normalized())
    for f in range(f0, f1 + 1):
        sc.frame_set(f); k = K[f] = Kare(); k.T = n3(P['spine_03'].matrix); k.t = np.array(P['spine_03'].head); k.S, k.E, k.W = (np.array(P[b].head) for b in KOL); k.U, k.L, k.H = (n3(P[b].matrix) for b in KOL); k.pel = np.array(P['pelvis'].head)
        k.q = [P[b].rotation_quaternion.copy() for b in KOL]; k.pl, k.pr = pv.location.copy(), pv.rotation_euler.copy(); M = np.array(pv.matrix_world); k.R = M[:3, :3] / np.linalg.norm(M[:3, :3], axis=0); k.rp = k.H.T @ (M[:3, 3] - k.W); k.olc = np.linalg.norm(M[:3, 0])
        dh = birim(np.array(P['middle_01_r'].head) - k.W); kk = np.array(P['index_01_r'].head) - np.array(P['pinky_01_r'].head); kk = birim(kk - dh * (kk @ dh)); n = np.cross(dh, kk); c = np.array(P['middle_03_r'].head) - np.array(P['middle_01_r'].head); n = -n if (c - dh * (c @ dh)) @ n < 0 else n
        k.el = k.H.T @ np.stack([kk, n, dh], 1)
        hd, nk = np.array(P['head'].head), np.array(P['neck_01'].head); u = hd - nk; Lb = np.linalg.norm(u); u /= Lb; sv = np.array(P['clavicle_r'].head) - np.array(P['clavicle_l'].head); sv0 = sv; sv = birim(sv - u * (sv @ u)); k.bas = hd + (sv * BX + u * BY + np.cross(u, sv) * BZ) * Lb; k.br = BR * Lb; ug = birim(nk - k.t); k.sag = birim(sv0 - ug * (sv0 @ ug)); k.on = np.cross(ug, k.sag)
    Lu = np.median([np.linalg.norm(k.E - k.S) for k in K.values()]); Lf = np.median([np.linalg.norm(k.W - k.E) for k in K.values()])
    # dirsek menteşesi üst kolun ve önkolun yerel çerçevesinde: bükülü karelerin ortalaması
    hu, hl = np.zeros(3), np.zeros(3); m = 0
    for k in K.values():
        c = np.cross(birim(k.E - k.S), birim(k.W - k.E)); 
        if np.linalg.norm(c) > .5: hu += k.U.T @ birim(c); hl += k.L.T @ birim(c); m += 1
    print('MENTESE tutarlılık', round(np.linalg.norm(hu) / m, 2), round(np.linalg.norm(hl) / m, 2), 'kol', round(Lu, 3), round(Lf, 3)); hu, hl = birim(hu), birim(hl)
    BU = cerceve(np.array([0, 1., 0]), hu); BL = cerceve(np.array([0, 1., 0]), hl)
    def bilek(df, H, el):
        k, n, dh = (H @ el).T; x, y, z = df @ k, df @ n, df @ dh; return math.degrees(math.atan2(-y, z)), math.degrees(math.atan2(-x, z))
    asim = lambda a: max(0, a[0] - FLEX) + max(0, -a[0] - EXT) + max(0, a[1] - RAD) + max(0, -a[1] - ULN)
    R = {}; YENI = {}
    for c in clips:
        ad = c['name']
        if HAZIR or ad not in HIT or ad in HARIC or (sec and ad not in sec): continue
        F = list(range(c['first'], c['last'] + 1)); N = len(F) - 1; h = TK.kare(ad, N); D = [K[f] for f in F]; i0 = int(h); a0 = h - i0; atla = set(ATLA.get(ad, ())) - {i0, i0 + 1}
        # temas karesi: iki komşu karenin kemik kemik ara değeri (oyunun gösterdiği)
        def aradeger(A_, B_, a): qa, qb = surekli(np.stack([Rot.from_matrix(A_).as_quat(), Rot.from_matrix(B_).as_quat()])); return Rot.from_quat(qa * (1 - a) + qb * a).as_matrix()
        def temas(X):   # X[i] = (T, t, S, U, L, H, R, rp): yerel dönüşler ara değerlenir
            x, y = X[i0], X[i0 + 1]; T = aradeger(x[0], y[0], a0); t = x[1] * (1 - a0) + y[1] * a0; u = aradeger(x[0].T @ x[3], y[0].T @ y[3], a0); l = aradeger(x[3].T @ x[4], y[3].T @ y[4], a0); e = aradeger(x[4].T @ x[5], y[4].T @ y[5], a0); g = aradeger(x[5].T @ x[6], y[5].T @ y[6], a0)
            S = T @ ((x[0].T @ (x[2] - x[1])) * (1 - a0) + (y[0].T @ (y[2] - y[1])) * a0) + t; U = T @ u; L_ = U @ l; H = L_ @ e; E = S + U[:, 1] * Lu; W = E + L_[:, 1] * Lf; rp = x[7] * (1 - a0) + y[7] * a0; return T, t, S, E, W, H, H @ g, W + H @ rp + (H @ g) @ (KAFA * D[i0].olc), rp
        esk = [(k.T, k.t, k.S, k.U, k.L, k.H, k.R, k.rp) for k in D]; TE = temas(esk)
        # düğümler: tam kareler + temas anı; gövde çerçevesinde raket dönüşü ve el yeri
        t = np.array([float(i) for i in range(N + 1) if i not in (i0, i0 + 1)] + [h]); s_ = np.argsort(t); t = t[s_]; ih = int(np.argmin(abs(t - h)))
        kay = dict(KAYDIR.get(ad, {}))
        if ad == 'bh_kill': e_ = max(range(19, 25), key=lambda i: float((D[i].R @ KAFA) @ np.array([0, .8, -.6]))); kay.update({21: e_, 24: e_})   # vuruş sonrası: raketin en öne-aşağı indiği kare (öbürleri savrulma)
        def veri(x):
            if abs(x - h) < 1e-9: T, ti, S, E, W, H, Rr, _, rp = TE; el = D[i0].el; return T.T @ Rr, T.T @ (W - S), H.T @ Rr, rp, T.T @ birim(E - (S + W) / 2)
            k = D[kay.get(int(x), int(x))]; return k.T.T @ k.R, k.T.T @ (k.W - k.S), k.H.T @ k.R, k.rp, k.T.T @ birim(k.E - (k.S + k.W) / 2)
        V = [veri(x) for x in t]; n = len(t); zor = {0, ih, n - 1} | {int(np.argmin(abs(t - (c[z] + .05) / c['poses'] * N))) for z in ('hold', 'drop') if c.get(z) is not None and (c[z] + 1.) / c['poses'] * N < h} | {int(np.argmin(abs(t - z))) for z in KAL.get(ad, ())}; sert = {0, ih, n - 1}   # sert: birebir; hold/drop: geri salınım atlanmaz
        # 1) en kısa yolla kare seçimi
        mal = [(0., -1)] + [None] * (n - 1)
        for j in range(1, n):
            en = None
            for i in range(max(0, j - 9), j):
                if any(z in zor for z in range(i + 1, j)): continue
                m_ = mal[i][0] + aci(V[i][0], V[j][0]) / 30 + np.linalg.norm(V[i][1] - V[j][1]) / .08 + .75 * (j - i - 1)
                if j not in zor and t[j] in atla: m_ += 50
                if en is None or m_ < en[0]: en = (m_, i)
            mal[j] = en
        sec_ = []; j = n - 1
        while j >= 0: sec_.append(j); j = mal[j][1]
        sec_ = sec_[::-1]; w = np.array([1e5 if i in sert else 1. if i in sec_ else 0. for i in range(n)]); tk = t[sec_]
        EN = None; df = birim(TE[4] - TE[3]); bT = min(125., max(88., abs(burgu(cerceve(df, np.cross(birim(TE[3] - TE[2]), df)) @ BL.T, TE[5]) - BN) + 5))   # temasta eski burgu aşıyorsa sınır orası
        yk = ((i0,) if a0 < .45 else (i0 + 1,) if a0 > .55 else (i0, i0 + 1)); ik = (i0, i0 + 1); bG = max(95., bT)
        for LAM, BSIN, GHIZ, BHIZ, FHIZ, MUAF, DIRSEK, YARIM in ((1.5, 75., 12., 40., 14., yk, 1, 0), (1.5, 75., 18., 22., 14., ik, 1, 0), (3., 75., 12., 28., 28., yk, 1, 0), (1.5, bG, 18., 22., 28., yk, 1, 0), (3., bG, 25., 18., 40., ik, 1, 0), (1.5, 60., 12., 40., 14., yk, 1, 0), (1.5, 75., 18., 28., 28., (), 1, 0), (1.5, 75., 18., 28., 28., yk, 0, 0), (3., 75., 18., 28., 28., ik, 0, 0), (3., 110., 18., 22., 28., yk, 0, 0), (1.5, 75., 18., 28., 28., yk, 0, 1), (3., 75., 12., 28., 28., yk, 0, 1), (3., 95., 18., 22., 28., ik, 0, 1), (.6, 75., 18., 28., 28., yk, 1, 0)):   # çözüm çeşitleri: iyi çıkınca durur, yoksa en iyisi
            def yumusat(ix, lam, quat):
                X = np.stack([Rot.from_matrix(V[i][ix]).as_quat() if quat else V[i][ix] for i in sec_]); X = surekli(X) if quat else X; Y = egri(t, ara(t, tk, X), w, lam); return birim(Y) if quat else Y
            qR, p, qG, rp = yumusat(0, LAM, True), yumusat(1, LAM, False), yumusat(2, 12., True), yumusat(3, 12., False)
            def kare_ara(Y): return ara(np.arange(N + 1.), t, Y)
            # tam karelere geç (temas anı aradan çıkar)
            ti = np.arange(N + 1.); tau = zamanla(t, qR, h, N, ad) if ad in GUC else ti
            qR, p = ara(tau, t, qR), ara(tau, t, p); qG, rp = kare_ara(qG), kare_ara(rp); qR, p = (Y for Y in (qR, p)); Rr = [D[i].T @ Rot.from_quat(qR[i]).as_matrix() for i in range(N + 1)]; G = [Rot.from_quat(q).as_matrix() for q in qG]
            # raket baş ve gövdeden uzak dursun (temas ve uçlar sabit): giren nokta dışarı, itiş zamanda yayılır
            sb = np.where((ti == 0) | (ti == N) | (np.abs(ti - h) < 1), 1e4, 1.)
            for _ in range(6):
                it = np.zeros((N + 1, 3)); var = False
                for i in range(N + 1):
                    k = D[i]; g0 = k.S + k.T @ p[i] + Rr[i] @ G[i].T @ rp[i]; v = Rr[i] @ KAFA * k.olc; en = (0, None)
                    for z in np.linspace(.2, 1, 9):
                        q = g0 + v * z; ax = birim(k.t - k.pel); y = float(np.clip((q - k.pel) @ ax, 0, np.linalg.norm(k.t - k.pel)))
                        for m_, r_ in ((k.bas, k.br * .92), (k.pel + ax * y, .15)):
                            d = q - m_; g_ = r_ + (.04 if z > .6 else .01) - np.linalg.norm(d)
                            if g_ > en[0]: en = (g_, np.cross(v * z, birim(d - birim(v) * (d @ birim(v)))) / np.linalg.norm(v * z) ** 2 * g_)
                    if en[1] is not None: it[i] = k.T.T @ en[1]; var = True
                if not var: break
                it = egri(ti, it, np.where(np.linalg.norm(it, axis=1) > 1e-6, 4., .3) * sb, 1.); Rr = [Rot.from_rotvec(D[i].T @ it[i]).as_matrix() @ Rr[i] for i in range(N + 1)]
            dT = TE[0].T @ birim(TE[3] - (TE[2] + TE[4]) / 2); FI = np.radians(np.arange(-180, 180, 10)); GA = np.radians(np.arange(-360, 361, 20)); nF, nG = len(FI), len(GA); SEC = {}   # tutuşta tam tur da aynı raket demek: önkol ±180'den geçmek zorunda kalmaz
            def coz(Rr, p, ilk):
                W0 = [D[i].S + D[i].T @ p[i] for i in range(N + 1)]; H0 = [Rr[i] @ G[i].T for i in range(N + 1)]; sap = [birim(Rr[i] @ KAFA) for i in range(N + 1)]
                def el(i, ga):   # el ve raket sapın çevresinde birlikte yuvarlanır: raketin yolu aynı, yalnız yüzü döner (temasta ve uçlarda 0)
                    Q = don(sap[i], ga); g0 = W0[i] + H0[i] @ rp[i]; W = g0 + Q @ (W0[i] - g0); d = W - D[i].S; L_ = np.linalg.norm(d); d = d / L_; L_ = min(max(L_, abs(Lu - Lf) + .01), (Lu + Lf) * .9985); a = (Lu * Lu - Lf * Lf + L_ * L_) / (2 * L_)
                    return D[i].S + d * L_, Q @ H0[i], d, D[i].S + d * a, math.sqrt(max(0, Lu * Lu - a * a))
                w0 = [el(i, 0.) for i in range(N + 1)]; e = [None] * (N + 1); eo = D[i0].T @ dT; e[i0] = birim(eo - w0[i0][2] * (eo @ w0[i0][2]))   # taşınan başvuru yönü (gövdeyle döner)
                for ad_, son in ((1, N), (-1, 0)):
                    i = i0
                    while i != son: j = i + ad_; v = D[j].T @ D[i].T.T @ e[i]; e[j] = birim(v - w0[j][2] * (v @ w0[j][2])); i = j
                yon_ = lambda i, d, f: (lambda a, b_: a * np.cos(f)[:, None] + b_ * np.sin(f)[:, None])(birim(e[i] - d * (e[i] @ d)), np.cross(d, birim(e[i] - d * (e[i] @ d))))
                def kol(i, w, f):   # açı dizisi f için dirsek, önkol yönü, çerçeveler, burgu, bilek
                    W, H, d, C_, rho = w; E = C_ + yon_(i, d, f) * rho; df = birim(W - E); a = birim(E - D[i].S); c_ = birim(np.cross(a, df)); X = np.stack([df, c_, np.cross(df, c_)], 2) @ BL.T; bh = H[:, 1]; x2 = birim(H[:, 0])
                    bl = X[:, :, 1]; ax = np.cross(bl, bh); s1 = np.linalg.norm(ax, axis=1); q = Rot.from_rotvec(ax / np.maximum(s1, 1e-9)[:, None] * np.arctan2(s1, bl @ bh)[:, None]); x1 = q.apply(X[:, :, 0]); b_ = np.degrees(np.arctan2(np.cross(x1, x2) @ bh, x1 @ x2))
                    kk, nn, dh = (H @ D[i].el).T; x, y, z = df @ kk, df @ nn, df @ dh; fl, rd = np.degrees(np.arctan2(-y, z)), np.degrees(np.arctan2(-x, z)); as_ = np.maximum(0, fl - FLEX) + np.maximum(0, -fl - EXT) + np.maximum(0, rd - RAD) + np.maximum(0, -rd - ULN); return E, df, a, c_, X, b_, as_, fl, rd
                if ilk:
                    M_ = np.zeros((N + 1, nG, nF)); BUR = np.zeros((N + 1, nG, nF))
                    for i in range(N + 1):
                        k = D[i]; ax = birim(k.t - k.pel); hb = np.linalg.norm(k.t - k.pel)
                        for j, ga in enumerate(GA):
                            w_ = el(i, ga); E, df, a, c_, X, b_, as_, fl, rd = kol(i, w_, FI); d = w_[2]; eo = D[i].T @ dT if i in (i0, i0 + 1) else k.E - w_[3]; eo = birim(eo - d * (eo @ d)); sap_ = np.arccos(np.clip(yon_(i, d, FI) @ eo, -1, 1)); BUR[i, j] = b_; sabit = i in (0, N, i0, i0 + 1)
                            m_ = (as_ / (2.5 if sabit else 6)) ** 2 + (np.maximum(0, np.abs(b_ - BN) - BSIN) / 9) ** 2 + np.minimum((sap_ / math.radians(35)) ** 2, 5. if DIRSEK or i in (0, N) else 0. if sabit else 5.) * (3 if sabit else 1) + ((lambda P_: (ga + P_ / 2) % P_ - P_ / 2)(math.pi if YARIM and i not in (0, N) else 2 * math.pi) / math.radians(45)) ** 2 * (60 if sabit else .12)
                            for z, rz in ((E, .17), (E * .65 + w_[0] * .35, .165), (E * .35 + w_[0] * .65, .155)): q = z - k.pel; hq = q @ ax; r = np.linalg.norm(q - ax * hq[:, None], axis=1); m_ += np.where((hq > -.05) & (hq < hb + .05), 30 * np.maximum(0, (rz - r) / .05) ** 2, 0)
                            m_ += 4 * (omuz(a, k) / 6) ** 2
                            for z in (E, (E + w_[0]) / 2): m_ += 30 * np.maximum(0, (k.br - np.linalg.norm(z - k.bas, axis=1)) / max(.2 * k.br, .01)) ** 2
                            M_[i, j] = m_
                    dF = np.abs((FI[None] - FI[:, None] + math.pi) % (2 * math.pi) - math.pi); gec = (((dF / math.radians(FHIZ)) ** 2)[None, :, None, :] + ((np.subtract.outer(GA, GA) / math.radians(GHIZ)) ** 2)[:, None, :, None]).reshape(nG * nF, nG * nF); top = M_[0].ravel(); ger = []
                    for i in range(1, N + 1): X = top[:, None] + gec + (lambda z: (z / BHIZ) ** 2 + (z > 200) * 1e3)(np.abs(BUR[i].ravel()[None] - BUR[i - 1].ravel()[:, None])); b_ = X.argmin(0); ger.append(b_); top = X.min(0) + M_[i].ravel()
                    j = int(top.argmin()); yol = [j]
                    for b_ in ger[::-1]: j = int(b_[j]); yol.append(j)
                    yol = np.array(yol[::-1]); sb2 = np.where(sb > 1, 40., 1.); 
                    for kz in (1., .4, .15, .05, .01):   # yumuşatma önkolu ±180'den atlatırsa azaltılır
                        SEC['fi'] = egri(ti, np.unwrap(FI[yol % nF])[:, None], sb2, 3. * kz)[:, 0]; SEC['ga'] = egri(ti, GA[yol // nF][:, None], sb2, 6. * kz)[:, 0]; bz = np.array([kol(i, el(i, SEC['ga'][i]), SEC['fi'][i:i + 1])[5][0] for i in range(N + 1)])
                        if np.abs(np.diff(bz)).max() < 150: break
                fi, ga = SEC['fi'], SEC['ga']; E, W, H, UU, LL, bb = [], [], [], [], [], []
                w_ = [el(i, ga[i]) for i in range(N + 1)]; dzt = np.zeros(N + 1)
                for tekrar in range(3):   # kalan bilek aşımı: el koninin kenarına döner, düzeltme zamanda yayılır
                    dz = np.zeros((N + 1, 3))
                    for i in range(1, N):
                        _, df, _, _, _, _, as_, fl, rd = (x[0] for x in kol(i, w_[i], fi[i:i + 1]))
                        if as_ > .01 and i not in MUAF: tf, tr = math.radians(max(-EXT, min(FLEX, fl))), math.radians(max(-ULN, min(RAD, rd))); kk, nn, dh = (w_[i][1] @ D[i].el).T; dc = birim(kk * -math.tan(tr) - nn * math.tan(tf) + dh); ax = np.cross(dc, df); s1 = np.linalg.norm(ax); dz[i] = D[i].T.T @ (ax / max(s1, 1e-9) * math.atan2(s1, dc @ df))
                    dz = egri(ti, dz, np.where(np.linalg.norm(dz, axis=1) > 1e-6, 5., 1.) * np.where((ti == 0) | (ti == N) | np.isin(ti, MUAF), 1e3, 1), .7); dzt += np.degrees(np.linalg.norm(dz, axis=1)); w_ = [(w_[i][0], Rot.from_rotvec(D[i].T @ dz[i]).as_matrix() @ w_[i][1], *w_[i][2:]) for i in range(N + 1)]
                for i in range(N + 1):
                    E_, df, a, c_, X, b_, *_ = (x[0] for x in kol(i, w_[i], fi[i:i + 1])); E.append(E_); W.append(w_[i][0]); H.append(w_[i][1]); UU.append(cerceve(a, c_) @ BU.T); LL.append(don(df, math.radians(b_ * .5)) @ X); bb.append(b_)
                return E, W, H, UU, LL, np.array(bb), float(dzt.max())
            # temas anı tam tutsun: raketin temas anındaki yeri ve yönü eski klibinkine eşitlenir (6 bilinmeyen, sayısal türevli Newton); düzeltme
            # iki komşu kareye ve çevresine yayılır
            gw = [math.exp(-max(0, abs(i - h) - 1) ** 2 / 2.) * (i not in (0, N)) for i in range(N + 1)]; R0, p0 = Rr, [q.copy() for q in p]
            def dene(x, ilk=False):
                Rx = [D[i].T @ Rot.from_rotvec(x[:3] * gw[i]).as_matrix() @ D[i].T.T @ R0[i] for i in range(N + 1)]; px = [p0[i] + x[3:] * gw[i] for i in range(N + 1)]; c_ = coz(Rx, px, ilk); E, W, H, UU, LL, bb, dzm = c_
                TY = temas([(D[i].T, D[i].t, D[i].S, UU[i], LL[i], H[i], H[i] @ G[i], rp[i]) for i in range(N + 1)]); return c_, np.concatenate([TE[0].T @ Rot.from_matrix(TE[6] @ don(birim(KAFA), math.pi * round(float(SEC['ga'][i0]) / math.pi)) @ TY[6].T).as_rotvec(), TE[0].T @ (TE[7] - TY[7])]), Rx, px
            x = np.zeros(6); en = None
            for tur in range(9):
                c_, r_, Rx, px = dene(x, tur == 0); hata = np.linalg.norm(r_[:3]) + 5 * np.linalg.norm(r_[3:])
                if en is None or hata < en[0]: en = (hata, c_, r_, x.copy())
                if tur > 3 and hata < .003: break
                x = en[3]; r_ = en[2]; J = np.stack([(dene(x + np.eye(6)[j] * (.01 if j < 3 else .002))[1] - r_) / (.01 if j < 3 else .002) for j in range(6)], 1); d = np.linalg.solve(J.T @ J + 1e-6 * np.eye(6), -J.T @ r_); d *= min(1., .35 / max(np.linalg.norm(d[:3]), 1e-9), .08 / max(np.linalg.norm(d[3:]), 1e-9)) * (.5 if tur == 7 else 1); x = x + d
            (E, W, H, UU, LL, bb, dzm), r_ = en[1], en[2]; fa, fw = math.degrees(np.linalg.norm(r_[:3])), np.linalg.norm(r_[3:])
            # ölçüm
            def olcu(E, W, H, LL, RR, RP):
                v = [birim(RR[i] @ KAFA) for i in range(N + 1)]; ra = [math.degrees(math.acos(max(-1, min(1, v[i] @ v[i + 1])))) for i in range(N)]; bi = [aci(LL[i].T @ H[i], LL[i + 1].T @ H[i + 1]) for i in range(N)]
                hk = [W[i] + H[i] @ RP[i] for i in range(N + 1)]; kf = [hk[i] + RR[i] @ KAFA * D[i].olc for i in range(N + 1)]; bg = max(max(D[i].br - np.linalg.norm(hk[i] + (kf[i] - hk[i]) * z - D[i].bas) for z in np.linspace(.15, 1, 9)) for i in range(N + 1))
                return dict(raket_mak=round(max(ra)), omuz=round(max(float(omuz(birim(E[i] - D[i].S), D[i])) for i in range(N + 1))), raket_top=round(sum(ra[max(0, i0 - 3):i0 + 5])), bilek_mak=round(max(bi)), dirsek_cm=round(max(np.linalg.norm(E[i + 1] - E[i]) for i in range(N)) * 175, 1), asim=round(max(asim(bilek(birim(W[i] - E[i]), H[i], D[i].el)) for i in range(N + 1)), 1), basa_cm=round(bg * 175, 1), raket=[round(x) for x in ra])
            SO = olcu(E, W, H, LL, [H[i] @ G[i] for i in range(N + 1)], rp); PU = 3 * max(0, SO['asim'] - 2) + max(0, SO['bilek_mak'] - 30) + .5 * max(0, SO['raket_mak'] - 45) + 25 * max(0, fw * 175 - .3) + max(0, float(np.abs(bb - BN).max()) - bT) + max(0, SO['dirsek_cm'] - 24) + 2 * max(0, SO['basa_cm'] - 1) + max(0, SO['omuz'] - 5)
            if EN is None or PU < EN[0]: EN = (PU, E, W, H, UU, LL, bb, G, rp, fa, fw, dzm, SO, (LAM, round(BSIN), GHIZ, BHIZ, FHIZ, len(MUAF), DIRSEK, YARIM), dict(SEC))
            if PU < 6: break
        PU, E, W, H, UU, LL, bb, G, rp, fa, fw, dzm, SO, CES, SEC = EN
        R[ad] = dict(once=olcu([k.E for k in D], [k.W for k in D], [k.H for k in D], [k.L for k in D], [k.R for k in D], [k.rp for k in D]), sonra=SO, puan=round(PU, 1), cesit=CES, temas_aci=round(fa, 2), temas_asim=round(asim(bilek(birim(TE[4] - TE[3]), TE[5], D[i0].el)), 1), temas_cm=round(fw * 175, 2), atlanan=[int(x) for x in t if x not in tk and x != h], burgu=[round(float(bb.min())), round(float(bb.max()))], el_duzeltme=round(dzm, 1))
        if os.environ.get('AYR'):
            print('  burgu', [round(float(x)) for x in bb]); print('  aşım ', [round(asim(bilek(birim(W[i] - E[i]), H[i], D[i].el))) for i in range(N + 1)]); print('  eski ', [round(asim(bilek(birim(k.W - k.E), k.H, k.el))) for k in D]); print('  tutuş', [round(math.degrees(x)) for x in SEC['ga']]); print('  fi', [round(math.degrees(x)) for x in SEC['fi']]); print('  raket', R[ad]['sonra']['raket'])
            print('  eburgu', [round(burgu(cerceve(birim(k.W - k.E), np.cross(birim(k.E - k.S), birim(k.W - k.E))) @ BL.T, k.H)) for k in D])
        for i, f in enumerate(F): YENI[f] = (UU[i], LL[i], H[i], G[i], rp[i])
        r = R[ad]; print('%-15s raket top %4d>%4d mak %3d>%3d bilek %3d>%3d dirsek %4.1f>%4.1f aşım %4.1f>%4.1f baş %5.1f>%5.1f temas %.2f° %.2fcm (aşım %.1f) burgu %s omuz %d>%d puan %.0f %s atla %s' % (ad, r['once']['raket_top'], r['sonra']['raket_top'], r['once']['raket_mak'], r['sonra']['raket_mak'], r['once']['bilek_mak'], r['sonra']['bilek_mak'], r['once']['dirsek_cm'], r['sonra']['dirsek_cm'], r['once']['asim'], r['sonra']['asim'], r['once']['basa_cm'], r['sonra']['basa_cm'], r['temas_aci'], r['temas_cm'], r['temas_asim'], r['burgu'], r['once']['omuz'], r['sonra']['omuz'], PU, CES, r['atlanan']))
    json.dump(R, open(rap, 'w'), indent=1, default=float)
    if out == '-': sys.exit()
    onc = {}
    for f in range(f0, f1 + 1):
        sc.frame_set(f); k = K[f]; bs = [P[b] for b in KOL]
        if f in YENI:
            for b, Rn in zip(bs, YENI[f][:3]): m = Matrix(Rn).to_4x4(); m.translation = b.head; b.matrix = m; bpy.context.view_layer.update()
            qs = [b.rotation_quaternion.copy() for b in bs]; Rp = YENI[f][2] @ YENI[f][3]; m = (Matrix(Rp) * k.olc).to_4x4(); m.translation = Vector(np.array(bs[2].head) + YENI[f][2] @ YENI[f][4]); pv.matrix_world = m; bpy.context.view_layer.update(); pl, pr = pv.location.copy(), pv.rotation_euler.copy()
        else: qs, pl, pr = LOK.get(f) or (k.q, k.pl, k.pr)
        for b, q in zip(bs, qs):
            if b.name in onc and q.dot(onc[b.name]) < 0: q = -q
            onc[b.name] = q; b.rotation_quaternion = q; b.keyframe_insert('rotation_quaternion', frame=f)
        if 'pv' in onc: pr.make_compatible(onc['pv'])
        onc['pv'] = pr; pv.location = pl; pv.rotation_euler = pr; pv.keyframe_insert('location', frame=f); pv.keyframe_insert('rotation_euler', frame=f)
    for o in gizli: o.hide_viewport = False
    sc.frame_start, sc.frame_end = f0, f1; bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); print('BITTI', os.path.basename(out))
