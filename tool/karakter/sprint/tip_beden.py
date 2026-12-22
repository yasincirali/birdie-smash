# Uzun ve Güçlü tipinin gövdesi (2026-12-22, yasin: "Ayakkabılar el ayak bilekleri şort tişört ve bitişleri anatomiye uygun olmalı").
#   python3 -I tip_beden.py <tip: guclu|uzun> <oyuncak_TIP.fbx> <oyuncak.fbx (anatomi.py çıktısı)> <cikti.fbx> <rapor.json> <eski TIP_govde.png> <oyuncak_govde.png>
# Tipin iskeleti, klipleri, YÜZÜ, saçları, bandı ve raketi aynen kalır. Boyundan aşağısı (tişört, şort, kol, el, bacak, çorap, ayakkabılar,
# bileklik) Sprint ağlarından gelir: her kemik için Sprint → tip dönüşümü (yön + boy + kesit kalınlığı), köşe ağırlığıyla karışır; yani
# eklemler tipin kendi eklem yerine oturur, kliplerin hiçbiri değişmez. Renk: <TIP>_govde.png Sprint atlasının düzenine geçer (sol üst
# çeyrek tipin eski atlası), ten tipin kendi teni; boya dokusu Sprint'inkiyle ortak (PlayerView).
import sys, os, json, math, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from agkit import *
from anatomi import kemikler, fourier, kol_ucu
import boyun
SP_TEN = np.array([215, 138, 91.]); TEN = np.array([221, 179, 151.]); DUDAK = np.array([209, 160, 142.])
# kesit çarpanları: kol/bacak kemik eksenine dik; gövde (x, y)
OLCU = dict(
    guclu=dict(upperarm=1.48, lowerarm=1.34, el=1.10, thigh=1.18, calf=1.20, ayak=(1.10, 1.12), govde=dict(pelvis=(1.32, 1.20), spine_01=(1.29, 1.20), spine_02=(1.27, 1.20), spine_03=(1.30, 1.22)), clavicle=(1.30, 1.22, 1.10), boyun=1.16, kesik=(.720, .70), yaka=(.013, .017, -.006), cene=(1.3, -.15, .45)),
    uzun=dict(upperarm=.90, lowerarm=.90, el=.98, thigh=.84, calf=.88, ayak=(1.0, 1.06), govde=dict(pelvis=(.82, .86), spine_01=(.80, .86), spine_02=(.80, .86), spine_03=(.83, .87)), clavicle=(.84, .87, .97), boyun=.86, kesik=(.810, .68), yaka=(.012, .012, -.003), cene=(.7, -.62, -.1)))
COCUK = dict(pelvis='spine_01', spine_01='spine_02', spine_02='spine_03', spine_03='neck_01', neck_01='head', clavicle='upperarm', upperarm='lowerarm', lowerarm='hand', thigh='calf', calf='foot')

def donus(a, b):
    a, b = birim(a), birim(b); v = np.cross(a, b); c = a @ b; X = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]]); return np.eye(3) + X + X @ X / (1 + c)
def donusumler(KS, KT, KEM, o, taban_s, taban_t):
    """kemik → (A, t): p' = A p + t"""
    R = {}
    for b in KEM:
        kok, yan = (b[:-2], b[-2:]) if b[-2:] in ('_l', '_r') else (b, ''); s, t = KS[b], KT[b]
        if kok in COCUK:
            c = COCUK[kok] + yan; ds, dt = KS[c] - s, KT[c] - t; ls, lt = np.linalg.norm(ds), np.linalg.norm(dt); u = ds / ls; Rm = donus(ds, dt)
            if kok in o['govde'] or kok == 'clavicle':
                kx, ky, *kz = o['govde'].get(kok) or o['clavicle']
                if kok == 'clavicle': A = np.diag([(KT[c][0] / KS[c][0]), ky, kz[0]])   # omuz: x omuz enine göre, eksen boyunca değil dünya ekseninde
                else: A = np.diag([kx, ky, lt / ls])
            elif kok == 'neck_01': A = np.diag([o['boyun'], o['boyun'], lt / ls])
            else: k = o[kok]; A = Rm @ (np.outer(u, u) * (lt / ls) + (np.eye(3) - np.outer(u, u)) * k)
        elif kok in ('foot', 'ball'): kx, ky = o['ayak']; s, t = KS['foot' + yan], KT['foot' + yan]; A = np.diag([kx, ky, (t[2] - taban_t) / (s[2] - taban_s)])
        elif kok == 'head': A = np.eye(3) * o['boyun']
        elif kok == 'root': A = np.eye(3)
        else:   # el ve parmaklar: elin ölçeği, parmak kökü tipin kemiğinde
            A = np.eye(3) * o['el']
        R[b] = (A, t - A @ s)
    return R
def buk(g, D, KEM, Wb=None):
    """Wb: bükme için ayrı ağırlık (üst üste duran iki kat aynı dönüşümü görsün diye); deri ağırlığı değişmez"""
    A = np.stack([D[b][0] for b in KEM]); t = np.stack([D[b][1] for b in KEM]); W = g.W if Wb is None else Wb; W = W / (W.sum(1, keepdims=True) + 1e-12); Am = np.einsum('vb,bij->vij', W, A); tm = W @ t
    g.V = np.einsum('vij,vj->vi', Am, g.V) + tm; Ai = np.linalg.inv(Am); g.N = birim(np.einsum('tkij,tkj->tki', np.transpose(Ai, (0, 2, 1))[g.T], g.N)); return g
def kirp(g, f):
    """f (köşe başına) > 0 tarafı kalır; kesilen üçgenler sınırda tam bölünür. Dönen: yeni ağ, f=0 köşeleri"""
    f = np.where(np.abs(f) < 1e-7, 1e-7, f); poz = f[g.T] > 0; n = poz.sum(1); tam = n == 3; yeni = {}; V, W = list(g.V), list(g.W); T, UV, N, MI = list(g.T[tam]), list(g.UV[tam]), list(g.N[tam]), list(g.MI[tam])
    for i in np.nonzero((n == 1) | (n == 2))[0]:
        cok = []
        for j in range(3):
            a, b = g.T[i][j], g.T[i][(j + 1) % 3]; jb = (j + 1) % 3
            if f[a] > 0: cok.append((a, g.UV[i][j], g.N[i][j]))
            if (f[a] > 0) != (f[b] > 0):
                k = f[a] / (f[a] - f[b]); e = (min(a, b), max(a, b))
                if e not in yeni: yeni[e] = len(V); V.append(g.V[a] + (g.V[b] - g.V[a]) * k); W.append(g.W[a] + (g.W[b] - g.W[a]) * k)
                cok.append((yeni[e], g.UV[i][j] * (1 - k) + g.UV[i][jb] * k, birim(g.N[i][j] * (1 - k) + g.N[i][jb] * k)))
        for q in range(1, len(cok) - 1): x = (cok[0], cok[q], cok[q + 1]); T.append([y[0] for y in x]); UV.append([y[1] for y in x]); N.append([y[2] for y in x]); MI.append(g.MI[i])
    r = Ag(np.array(V), np.array(T), np.array(UV), np.array(N), np.array(MI), np.array(W), g.mats, g.ad); isr = np.zeros(len(V), bool); isr[list(yeni.values())] = True
    kul = np.zeros(len(V), bool); kul[r.T.ravel()] = True; yer = np.cumsum(kul) - 1; r.V, r.W, r.T = r.V[kul], r.W[kul], yer[r.T]; return r, np.nonzero(isr[kul])[0]
if __name__ == '__main__':
    tip, src, spf, out, rap = sys.argv[1:6]; o_ = OLCU[tip]; bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30
    bpy.ops.import_scene.fbx(filepath=src, anim_offset=0.0); A = [o for o in sc.objects if o.type == 'ARMATURE'][0]; act = A.animation_data.action; once = set(sc.objects); O = {o.name: o for o in sc.objects}
    bpy.ops.import_scene.fbx(filepath=spf, anim_offset=0.0); yeni = [o for o in sc.objects if o not in once]; B = [o for o in yeni if o.type == 'ARMATURE'][0]; S = {o.name.split('.')[0]: o for o in yeni}
    A.data.pose_position = B.data.pose_position = 'REST'; bpy.context.view_layer.update(); KEM = [b.name for b in A.data.bones]; KS, KT = kemikler(B), kemikler(A); R = {'tip': tip}
    eg = Ag.oku(O['oy_govde__govde'], KEM); ef = Ag.oku(O['oy_forma__forma'], KEM); ek = Ag.oku(O['ayk_klasik__ayakkabi'], KEM); taban_t = ek.V[:, 2].min(); sk = Ag.oku(S['ayk_klasik__ayakkabi'], KEM); D = donusumler(KS, KT, KEM, o_, sk.V[:, 2].min(), taban_t)
    R['once'] = {n: sum(len(p.vertices) - 2 for p in O[n].data.polygons) for n in O if O[n].type == 'MESH' and n.startswith(('oy_govde', 'oy_forma', 'oy_bilek', 'ayk_'))}
    # -- eski baş: boynun etek kısmı dahil, tişört ve el/bacak hariç
    ih, inn = KEM.index('head'), KEM.index('neck_01'); w = eg.W[:, ih] + eg.W[:, inn]; c = eg.V[eg.T].mean(1); zb = KT['neck_01'][2]; bas = (w[eg.T].min(1) > .25) | ((c[:, 2] > zb - .045) & (np.abs(c[:, 0]) < .11)); eg.sil(~bas); 
    # -- baş UV'leri: ten ve dudak Sprint ten hücrelerine (ten seçimi boyar), gerisi sol üst çeyrekteki eski atlasa
    im = bpy.data.images.load(sys.argv[6]); wd, hg = im.size; at = (np.array(im.pixels[:]).reshape(hg, wd, 4)[::-1, :, :3] * 255).round(); u = eg.UV.mean(1); px = at[np.clip(((1 - u[:, 1]) * hg).astype(int), 0, hg - 1), np.clip((u[:, 0] * wd).astype(int), 0, wd - 1)]
    ten = np.abs(px - TEN).max(1) < 9; dud = np.abs(px - DUDAK).max(1) < 9; HC = lambda r, s: (.5 + (s + .5) / 12, .5 - (r + .5) / 12); eg.UV = np.stack([eg.UV[..., 0] * .5, .5 + eg.UV[..., 1] * .5], -1); eg.UV[ten] = HC(5, 5); eg.UV[dud] = HC(2, 4); R['ten_ucgen'], R['dudak_ucgen'] = int(ten.sum()), int(dud.sum())
    # -- Sprint parçaları bükülür
    P = {}
    for n in ('sp_tisort__forma', 'sp_kolluk__forma', 'sp_sort__sort', 'sp_bacak__sort', 'sp_bacak__deri', 'sp_kol__deri', 'oy_bilek__bilek', 'oy_govde__govde', 'ayk_klasik__ayakkabi', 'ayk_hafif__ayakkabi', 'ayk_yastik__ayakkabi', 'ayk_bilekli__ayakkabi', 'ayk_karbon__ayakkabi'):
        g = Ag.oku(S[n], KEM); Wb = None
        if n == 'sp_tisort__forma': ts0, tb0 = g.kopya(), g.bvh()
        if n == 'sp_kolluk__forma':   # gömleğe yakın köşeler gömleğin dönüşümünü alır: iki kat Sprint'teki gibi üst üste kalır
            uz = np.array([tb0.find_nearest(p.tolist())[3] for p in g.V]); Wb = ts0.agirlik_al(g.V, tb0); k = 1 - adim(.010, .030, uz); sg = np.where(g.V[:, 0] > 0, 'r', 'l'); U = np.array([KS['upperarm_' + q] for q in sg]); dk = birim(np.array([KS['lowerarm_' + q] for q in sg]) - U); k *= 1 - adim(.035, .060, ((g.V - U) * dk).sum(1)); L = g.komsu()
            for _ in range(6): k = .5 * k + .5 * (L @ k)
            Wb = Wb * k[:, None] + g.W * (1 - k)[:, None]
        P[n] = buk(g, D, KEM, Wb); R.setdefault('sonra', {})[n] = len(P[n].T)
    ts = P['sp_tisort__forma']; R['kol_ucu'] = kol_ucu(ts, P['sp_kolluk__forma'], KT, KEM)
    # -- boyun: eski baş çenenin altından eğik bir düzlemle kesilir; yaka bu boyna uydurulur; boyun kesik kenarına kaynaklı iner (boyun.py)
    g = P['oy_govde__govde']; hz, eg_ = o_['kesik']; at = np.zeros(len(eg.V), bool)
    for p in eg.parcalar():
        if eg.V[p][:, 2].max() < KT['neck_01'][2] + .034: at[p] = True   # eski yaka
    eg.sil(at[eg.T].any(1)); boyun.kaynak(eg); f = eg.V[eg.T].mean(1); f = f[:, 2] - (hz - eg_ * f[:, 1]); ic = boyun.ic_yuz(eg, (f > -.07) & (f < .06)); R['ic_yuz'] = int(ic.sum()); eg.sil(ic); dis = eg.kopya(); eg, ks = kirp(eg, eg.V[:, 2] - (hz - eg_ * eg.V[:, 1])); hal = [h for h in eg.sinirlar() if np.isin(h, ks).mean() > .8]; R['kesik'] = [(len(h), eg.V[h].min(0).round(3).tolist(), eg.V[h].max(0).round(3).tolist()) for h in hal]; h = max(hal, key=len)
    if len(hal) > 1:   # kesiğin altında kalan iç adacıklar
        ata = np.zeros(len(eg.V), bool)
        for p in eg.parcalar():
            if not np.isin(h, p).any() and any(np.isin(x, p).any() for x in hal): ata[p] = True
        eg.sil(ata[eg.T].any(1)); h = max([x for x in eg.sinirlar() if abs(eg.V[x][:, 2] - (hz - eg_ * eg.V[x][:, 1])).max() < 1e-4], key=len)
    om = boyun.alan(g)[0]; ka, kr = np.arctan2(eg.V[h, 0], eg.V[h, 1] - om[1]), np.hypot(eg.V[h, 0], eg.V[h, 1] - om[1]); f0 = fourier(ka, kr, 4); by, bk, ba = o_['yaka']   # yaka yarıçapı = boyun + pay (yan, ön, arka)
    pay = lambda a: by * np.sin(a) ** 2 + np.where(np.cos(a) > 0, bk, ba) * np.cos(a) ** 2
    # Sprint'in boyun derisi atılır; yaka, biye ve biyenin koyu dolgusu kalır
    im2 = bpy.data.images.load(sys.argv[7]); wd, hg = im2.size; at = (np.array(im2.pixels[:]).reshape(hg, wd, 4)[::-1, :, :3] * 255).round(); u = g.UV.mean(1); px = at[np.clip(((1 - u[:, 1]) * hg).astype(int), 0, hg - 1), np.clip((u[:, 0] * wd).astype(int), 0, wd - 1)]; g.sil((px.max(1) > 90) & (g.V[g.T][:, :, 2].min(1) > KT['spine_03'][2]) & (np.abs(g.V[g.T][:, :, 0]).max(1) < .16)); om, fr, fz, wf = boyun.yaka_kur(ts, g, KEM, lambda a: (f0(a) + f0(-a)) / 2 + pay(a)); R['boyun_ucgen'] = boyun.tip_boyun(eg, dis, eg_, h, om, fr, fz, wf, KEM, on_kat=o_['cene'][0], gec=o_['cene'][1:])
    # -- nesneler: oy_govde = eski baş + eller + yaka; diğerleri Sprint adıyla
    def tasi_nesne(n):
        o = S[n]; o.parent = A; o.matrix_parent_inverse = A.matrix_world.inverted()
        for m in o.modifiers:
            if m.type == 'ARMATURE': m.object = A
        return o
    mats = O['oy_govde__govde'].data.materials; eg.mats = [mats[0]]; eg.MI[:] = 0; gg = P['oy_govde__govde']; eg.ekle(gg, 0); eg.ad = 'oy_govde__govde'; eg.yaz(O['oy_govde__govde'], KEM); R['sonra']['oy_govde__govde'] = len(eg.T)
    for n in ('oy_forma__forma', 'oy_bilek__bilek') + tuple(x for x in P if x.startswith('ayk_')): o = O[n]; bpy.data.objects.remove(o, do_unlink=True)
    for n, g in P.items():
        if n == 'oy_govde__govde': continue
        o = tasi_nesne(n); g.mats = [bpy.data.materials.get(m.name.split('.')[0], m) for m in g.mats]; g.ad = n; g.yaz(o, KEM); o.name = n; o.data.name = n
    # bant: tipin kendi bandı, UV boya dokusunun bant hücresine
    b = Ag.oku(O['oy_bant__bant'], KEM); sb = Ag.oku(S['oy_bant__bant'], KEM); b.UV[:] = np.median(sb.UV.reshape(-1, 2), 0); b.mats = [bpy.data.materials.get('sp_boya')]; b.yaz(O['oy_bant__bant'], KEM)
    tut = set(P) - {'oy_govde__govde'}
    for o in yeni:
        if not any(o == S.get(n) for n in tut): bpy.data.objects.remove(o, do_unlink=True)
    A.data.pose_position = 'POSE'; A.animation_data.action = act; sc.frame_start, sc.frame_end = int(act.frame_range[0]), int(act.frame_range[1]); R['nesneler'] = sorted(o.name for o in sc.objects); R['malzemeler'] = sorted({m.name for o in sc.objects if o.type == 'MESH' for m in o.data.materials if m})
    bpy.ops.export_scene.fbx(filepath=out, **DISA_AKTAR); R['boyut'] = [os.path.getsize(src), os.path.getsize(out)]; json.dump(R, open(rap, 'w'), indent=1); print('BITTI', json.dumps(R))
