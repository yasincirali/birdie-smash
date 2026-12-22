# Dört ekipman ayakkabısı (hafif, yastik, bilekli, karbon) Sprint ayağına (2026-12-22, yasin: "Ayakkabılar ... anatomiye uygun olmalı").
# Eskileri dışbükey zarftı: bilekten burna tek eğim, bilek ağzı ayaktan geniş bir delik. Burada ../ayakkabi.py kalıbıyla örülür; çerçeve klasik
# ayakkabının kendisinden ölçülür (Aksesuar.Ayak ile aynı). Ad, malzeme yuvaları (ayk_ust boyanır, oy_body atlas) ve taban yüksekliği aynı.
import os, sys, math, numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
import ayakkabi as AY
from agkit import *

class Top:
    def __init__(s): s.t = []
    def ucgen_n(s, renk, p, n): s.t.append((renk, p, n))

def cerceve(V):
    """klasik ayakkabı köşelerinden (sg, köken, sağ, yukarı, ileri, en, boy)"""
    cx = V.mean(0); il = np.array([0, 1., 0]); sag = np.array([1., 0, 0]); up = np.array([0, 0, 1.]); R = []
    for sg in (-1, 1):
        d = (V - cx)[(V - cx) @ sag * sg > 0]; a, b = d @ il, d @ sag; a0, b0 = a - a.mean(), b - b.mean(); th = .5 * math.atan2(2 * (a0 * b0).sum(), (a0 ** 2).sum() - (b0 ** 2).sum()); f = il * math.cos(th) + sag * math.sin(th); l = np.cross(f, up); fa, la = d @ f, d @ l
        O = cx + f * (fa.min() + fa.max()) / 2 + l * (la.min() + la.max()) / 2; O[2] = V[:, 2].min(); R.append((sg, O, l, up, f, np.ptp(la), np.ptp(fa)))
    return R

U = 'ust'   # boyanan saya
BIL = (1., 1.)   # bilek ağzı çarpanı (x, z): maskotun bacağı Sprint çorabından kalın ya da ince (maskot_ayk.py)
OL = (1., 1.)    # en ve boy çarpanı: klasik ayakkabının izi eskisiyle aynı kalsın diye (dolap ayakkabılarının çerçevesi)
KAY = {-1: (0., 0.), 1: (0., 0.)}   # bilek ağzının ayağa göre kayması (x, z), ağza doğru artar: maskotun bacağı ayağın ortasında değil
def Kalip(rx=.180, rz=.200, **k): return AY.Kalip(rx=rx * BIL[0], rz=rz * BIL[1], **k)
def hafif(ag):   # ince, alçak, sivri: hız çizgileri
    V, B = 'lacivert', 'beyaz'; k = Kalip(y0=.085, burun=.105, dik=.14, topuk=.43, yan=.375, on=.45, yay=.035); AY.spor_taban(ag, B, V, .092, .010, yay=.035); k.saya(ag, lambda a, t: V if math.cos(a) < -.80 and t > .15 else U, m=8); k.agiz(ag, V, r=.019); k.dil(ag, V, a1=.28, d=.009); k.bagcik(ag, B, 5, .46, .92, .34, r=.0095)
    for sx in (-1, 1):
        for j in range(3): AY.boru_n(ag, V, [(k.ust(sx * (1.02 + .20 * j + .16 * q), .30 + .42 * q, .003), .010 if q not in (0, 1) else .005) for q in (0, .33, .66, 1)], 5)
def yastik(ag):   # kalın yastıklı taban, dolgun yaka
    G, B = 'gri', 'beyaz'; k = Kalip(y0=.17, burun=.115, dik=.13, topuk=.475, yan=.43, on=.50, sis=.008); AY.taban(ag, lambda i: G if i < 2 or i == 4 else B, [(-.012, 0), (.012, .012), (.024, .040), (.030, .080), (.022, .098), (.022, .108), (.032, .130), (.026, .170), (.0, .188), (-.04, .186)], yay=.03, altyay=.018)
    k.saya(ag, lambda a, t: G if math.cos(a) < -.82 and .1 < t < .85 else U); k.agiz(ag, G, r=.031); k.dil(ag, U, a1=.36, d=.013); k.bagcik(ag, B, 4, .50, .92, .40, r=.013, d=.018)
    for sx in (-1, 1): k.yama(ag, G, sx * 1.35, .46, .30, .17, .008, 14)
def bilekli(ag):   # bileği saran orta boy: konç, bilek bandı, kauçuk taban
    T, B = 'taba', 'beyaz'; k = Kalip(y0=.12, burun=.125, dik=.16, topuk=.45, yan=.43, on=.475, rx=.186, rz=.205); AY.spor_taban(ag, B, T, .125, .016); k.saya(ag, lambda a, t: T if math.cos(a) < -.80 and t < .75 else U); k.baslik(ag, T, t1=.26, d=.007)
    P = k.konc(ag, U, .565, .194 * BIL[0], .206 * BIL[1], -.25, m=3, bel=.015); AY.Yama([[(p[-1][0] * (1 + .11 * math.cos(b)), p[-1][1] + .026 * math.sin(b), AY.BILEK_Z + (p[-1][2] - AY.BILEK_Z) * (1 + .11 * math.cos(b))) for b in [-1.3 + 4.2 * j / 6 for j in range(7)]] + [(p[-1][0] * .76, .50, AY.BILEK_Z + (p[-1][2] - AY.BILEK_Z) * .76)] for p in P]).yaz(ag, T)
    k.dil(ag, U, a1=.32, t0=.46, d=.011); k.bagcik(ag, B, 4, .50, .92, .38, r=.011)
    AY.Yama([[(p[1][0] * q, y + .012 * math.sin(3 * i / len(P)), AY.BILEK_Z + (p[1][2] - AY.BILEK_Z) * q) for y, q in ((.470, 1.0), (.474, 1.06), (.500, 1.075), (.526, 1.06), (.530, 1.0))] for i, p in enumerate(P)]).yaz(ag, T)
def karbon(ag):   # karbon plaka, fosforlu çizgi, koyu dil
    K, L, B = 'karbon', 'limon', 'beyaz'; k = Kalip(y0=.125, burun=.105, dik=.14, topuk=.45, yan=.40, on=.47, yay=.045); AY.taban(ag, lambda i: L if i == 3 else K, [(-.014, 0), (.006, .012), (.014, .048), (.016, .052), (.016, .070), (.018, .074), (.014, .118), (-.01, .134), (-.05, .13)], yay=.045, altyay=.028)
    k.saya(ag, lambda a, t: K if t < .125 and math.cos(a) > -.2 else L if math.cos(a) < -.84 and t > .12 else U, m=8); k.agiz(ag, L, r=.021); k.dil(ag, K, a1=.32, d=.010); k.bagcik(ag, L, 4, .48, .92, .37, r=.0105)
    for sx in (-1, 1): AY.boru_n(ag, K, [(k.ust(sx * a, t, .003), r) for a, t, r in ((.95, .22, .006), (1.20, .34, .015), (1.55, .52, .017), (1.95, .78, .007))], 6); AY.boru_n(ag, L, [(k.ust(sx * a, t, .003), r) for a, t, r in ((1.12, .20, .005), (1.38, .30, .010), (1.72, .46, .011), (2.10, .68, .005))], 5)
def klasik(ag):   # maskotların varsayılanı: beyaz spor ayakkabı, kırmızı topuk, yaka ve taban çizgisi (eskisinin renkleri)
    K, B, A = 'kirmizi', 'beyaz', 'acik'; k = Kalip(y0=.12, burun=.118, dik=.15, topuk=.46, yan=.40, on=.475); AY.spor_taban(ag, B, K, .125, .014)
    k.saya(ag, lambda a, t: K if math.cos(a) < -.80 and t > .12 else U); k.agiz(ag, K, r=.024); k.baslik(ag, B, t1=.26, d=.007); k.dil(ag, U, a1=.32, d=.010); k.bagcik(ag, A, 4, .52, .92, .38, r=.0115)
    for sx in (-1, 1): AY.boru_n(ag, K, [(k.ust(sx * a, t, .003), r) for a, t, r in ((1.02, .26, .006), (1.28, .36, .014), (1.60, .52, .016), (1.95, .74, .007))], 6)
TUR = dict(hafif=hafif, yastik=yastik, bilekli=bilekli, karbon=karbon)
RENK = dict(lacivert=(57, 70, 111), beyaz=(248, 249, 247), gri=(90, 88, 92), taba=(172, 138, 96), karbon=(50, 48, 52), limon=(196, 239, 62), kirmizi=(231, 89, 89), acik=(234, 236, 239))

def kur(O, KEM, atlas, tur=None, bacak=None):
    """O: nesneler; ayakkabıları yerinde yeniler. bacak: konçun ağırlığı alınan ağ (maskotta gövde; atlası tek parça 8×8). Döner: ad → (eski, yeni) üçgen."""
    H, Wd = atlas.shape[:2]; kl = Ag.oku(O['ayk_klasik__ayakkabi'], KEM); mas = bacak is not None; bk = bacak if mas else Ag.oku(O['sp_bacak__deri'], KEM); C = cerceve(kl.V); kb, bb = kl.bvh(), bk.bvh(); R = {}
    cy = (atlas if mas else atlas[:H // 2, :Wd // 2]).astype(int); hy, hx = np.mgrid[32:cy.shape[0]:64, 32:cy.shape[1]:64]   # sol üst çeyrek: eski 8×8 atlas, hücre 64 px
    def uv(renk):
        d = np.abs(cy[hy, hx] - np.array(RENK[renk])).sum(-1); i = np.unravel_index(d.argmin(), d.shape); assert d[i] < 40, (renk, d[i]); return (hx[i] + .5) / Wd, 1 - (hy[i] + .5) / H
    for ad, f in (tur or TUR).items():
        o = O['ayk_%s__ayakkabi' % ad]; es = Ag.oku(o, KEM); ust = [i for i, m in enumerate(es.mats) if m.name.startswith('ayk_ust')][0]; gov = [i for i, m in enumerate(es.mats) if m.name.startswith('oy_body')][0]; AY.DETAY = 1.; T = Top(); f(T); V = []; ix = {}; t = []; UV = []; N = []; MI = []
        for sg, O_, l, up, fw, W, L in C:
            M = np.column_stack([l * W / AY.EN * OL[0], up * L, fw * L * OL[1]]); Mi = np.linalg.inv(M)
            for renk, p, n in T.t:
                p = np.array(p, float); q_ = adim(.12, .46, p[:, 1]); p[:, 0] += q_ * KAY[sg][0]; p[:, 2] += q_ * KAY[sg][1]; p2 = p @ M.T + O_; n2 = birim(np.array(n) @ Mi); g = np.cross(p2[1] - p2[0], p2[2] - p2[0]); s = [0, 1, 2] if g @ n2.sum(0) > 0 else [0, 2, 1]; r = []
                for q in s:
                    k = (sg, renk, *np.round(p2[q], 6), *np.round(n2[q], 2))
                    if k not in ix: ix[k] = len(V); V.append(p2[q])
                    r.append(ix[k])
                t.append(r); N.append(n2[s]); UV.append([uv(renk) if renk != U else (0, 0)] * 3); MI.append(ust if renk == U else gov)
        V = np.array(V); We = kl.agirlik_al(V, kb); y = (V[:, 2] - V[:, 2].min()) / C[0][6]; k = adim(.42, .56, y)[:, None]
        if k.max() > .9: We = We * (1 - k) + bk.agirlik_al(V, bb) * k   # konç çorapla birlikte baldırı izler
        g = Ag(V, np.array(t), np.array(UV, float), np.array(N), np.array(MI), We, es.mats, es.ad); g.yaz(o, KEM); R[ad] = (len(es.T), len(g.T))
    return R
