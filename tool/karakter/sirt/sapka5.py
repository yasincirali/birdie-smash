# Dolap şapkaları 5: yılbaşı ışıkları ve ren geyiği boynuzu (eskileri boşlukta duruyordu: rekabet sahnesi, 2026-12-23). Işıma yok, ampuller boyalı.
from baslik import *
from sapka3 import tarak, kulak, tuylu, _yer
from ayak import tutam_ag, hac
def isik_tac():
    """Yılbaşı ışıkları: burgulu kablo saçın üstüne çepeçevre oturur, renkli cam ampuller dışa ve aşağı sarkar"""
    t = Tuval(tohum=114); t.bolge('kab', 0, 0, 512, 64).bolge('duy', 0, 64, 128, 128).bolge('amp', 0, 128, 512, 384); u = Urun('isik_tac', t); R = [('#8d0f1c', '#e8323c', '#ff9a8c'), ('#a86a08', '#ffc02e', '#fff0a8'), ('#0f6a34', '#2fbf62', '#b0f5c0'), ('#12408f', '#3b86f0', '#b8dcff'), ('#8a2a7c', '#ea6fd2', '#ffd0f4')]
    U_, V_ = t.ag('kab'); t.boya('kab', '#2f6b42'); s_ = np.sin((V_ * 60 + U_) * 2 * PI); t.carp('kab', .82 + .22 * s_); t.yuk('kab', 3 * s_); U_, V_ = t.ag('duy'); t.boya('duy', '#1f4a2e'); r = np.sin(V_ * PI * 9); t.carp('duy', .9 + .25 * r); t.yuk('duy', 4 * r)
    U_, V_ = t.ag('amp'); i = np.clip((U_ * 5).astype(int), 0, 4); x = (U_ * 5) % 1; K, O, A = [np.array([hx(c[j]) for c in R])[i] for j in range(3)]; g = sm(0, .55, V_)[..., None]; w = sm(.55, 1, V_)[..., None]; t.boya('amp', (K * (1 - g) + O * g) * (1 - w) + (O * .55 + A * .45) * w)
    for x0, e, v0, v1, k in ((.28, .055, .30, .74, .95), (.70, .030, .40, .62, .55)): t.boya('amp', '#ffffff', k * sm(e, e * .4, abs(x - x0)) * sm(v0, v0 + .08, V_) * sm(v1, v1 - .08, V_))      # cam parıltısı boyalı
    t.carp('amp', 1 - .22 * sm(.12, .0, V_)); k = Bas(lambda az: .44 - .26 * (.5 - .5 * np.cos(np.radians(az))) + .045 * np.cos(np.radians(az * 6)), lambda az, po: 0 * po + .050); a = np.linspace(-PI, PI, 73); P = k.nokta(a, 0.); N = nr(P - MER); up = np.cross(nr(np.gradient(P, axis=0)), N); up = np.where(up[:, 1:2] < 0, -up, up)
    for f in (0, PI): u.boru(P + N * (.020 * np.cos(a * 14 + f))[:, None] + up * (.024 * np.sin(a * 14 + f))[:, None], .024, 'kab', 5, None, G, uc=False, vs=1.)
    isle(u, 0, 1); n = 12
    for i in range(n):
        A = -PI + 2 * PI * (i + .5) / n; c = k.nokta(A, 0.); o = nr(c - MER); yon = nr(nr(o * [1, 0, 1]) * .95 + np.array([0, -.62 if i % 2 else .42, 0])); i0 = len(u.p); p0 = c + o * .015; u.boru(np.stack([p0 + yon * f for f in (0, .055, .11, .125)]), lambda q: .060 + .012 * q - .02 * (q > .95), 'duy', 9, None, G)
        q = np.linspace(0, 1, 11); u.boru(p0 + yon * (.115 + .33 * q)[:, None], lambda f: .122 * (np.sin(PI * np.clip(f * .90 + .10, 0, 1) ** .78) ** .72) * (1 - .30 * f) + .006, 'amp', 12, None, G); s = u.p[-1]; m0, m1 = t.uv('amp', 0, 0)[0], t.uv('amp', 1, 0)[0]; s['U'][:, 0] = m0 + (m1 - m0) * ((i % 5) + .02 + .96 * np.clip((s['U'][:, 0] - m0) / (m1 - m0), 0, 1)) / 5
        isle(u, i0, 1, c)
    return bitirs(u, 0, .42)
def geyik():
    """Ren geyiği boynuzu: peluş taç, dallı kadife boynuzlar, kulaklar, kurdeleli çıngırak"""
    t = Tuval(tohum=115); t.bolge('boy', 0, 0, 256, 320).bolge('dis', 256, 0, 384, 192).bolge('ic', 384, 0, 512, 192).bolge('ban', 0, 320, 384, 384).bolge('cin', 256, 192, 384, 320).bolge('kur', 384, 192, 512, 256); u = Urun('geyik', t)
    tuylu(t, 'dis', '#6b4226', '#9a6a3c', '#c0925c', 1500, .10); tuylu(t, 'ic', '#d99a86', '#f0bfae', '#ffe0d4', 1200, .11, 8); U_, V_ = t.ag('ic'); t.boya('ic', '#a87848', sm(.62, .78, abs(U_ - .5) * 2 + .06 * np.sin(V_ * 70))); tuylu(t, 'ban', '#5e3a20', '#86592f', '#a97a48', 1500, .30, 5)
    U_, V_ = t.ag('boy'); t.boya('boy', gecis([(0, '#5a361c'), (.35, '#84552c'), (.8, '#b98a52'), (1, '#e8cf9c')], 1 - V_)); g = t.gur('boy', 14, 5, 4); o = np.sin((U_ * 9 + g * 1.4) * 2 * PI); t.carp('boy', .90 + .12 * o); t.yuk('boy', 4 * o); t.carp('boy', .90 + .2 * t.gur('boy', 50, 30, 2, 7))
    i0 = len(u.p); tarak(u, 'ban', .012, .085, .044); isle(u, i0, 1)
    for sg in (-1, 1):
        i0 = len(u.p); c = _yer(90 * sg, 27, .02); D = lambda *Q: np.array([c + np.array([sg * x, y, z]) for x, y, z in Q]); M = D((0, -.10, 0), (.10, .24, .0), (.24, .52, -.03), (.26, .80, -.02), (.18, 1.04, .02)); al = lambda f0, f1, r0, r1: (lambda q: r0 + (r1 - r0) * q ** .9 - .7 * r1 * (q > .97))
        def dal(Q, r0, r1, v0, v1, n=9):
            u.boru(Q, al(0, 1, r0, r1), 'boy', 9, n, G); s = u.p[-1]; a0, a1 = t.uv('boy', 0, 0)[1], t.uv('boy', 0, 1)[1]; f = np.clip((s['U'][:, 1] - a0) / (a1 - a0), 0, 1); s['U'][:, 1] = a0 + (a1 - a0) * (1 - (v0 + (v1 - v0) * f))
        dal(M, .130, .050, 0, 1, 13); C = cr(M, np.linspace(0, 1, 60)); K_ = lambda f: (C[int(f * 59)] - c) * [sg, 1, 1]
        for f, (dx, dy, dz), r in ((.34, (.42, .32, .08), .084), (.60, (-.24, .36, .12), .070), (.76, (.33, .28, -.03), .064)): b = K_(f); dal(D(b, b + np.array([dx * .55, dy * .30, dz * .5]), b + np.array([dx * .95, dy * .75, dz]), b + np.array([dx, dy * 1.15, dz])), r, .028, .35 + .4 * f, 1, 8)
        isle(u, i0, 1, c); i0 = len(u.p); c = _yer(90 * sg, 58, .02); g = np.linspace(0, 1, 9); C2 = cr(np.array([c - [sg * .10, 0, 0], c + [sg * .16, .06, .02], c + [sg * .36, .05, .05], c + [sg * .50, -.04, .07]]), g); kulak(u, C2, None, np.array([0, 1., .15]), .165 * np.sin(PI * np.clip(g * .84 + .12, 0, 1)) ** .8 + .006, 'dis', 'ic', .09, .05); isle(u, i0, 1, c)
    # çıngırak ve kurdele: tacın önünde, sol boynuzun dibinde
    c = _yer(-78, 14, .07) + np.array([0, .02, .10]); i0 = len(u.p); u.kure(c, (.130, .124, .130), 'cin', 14, 10, G); U_, V_ = t.ag('cin'); t.boya('cin', gecis([(0, '#fff2b4'), (.25, '#f7c846'), (.55, '#d8952a'), (.8, '#a8681a'), (1, '#e0a93c')], V_)); y = abs(V_ - .52); t.boya('cin', '#7a4a10', sm(.030, .018, y) * .8); t.yuk('cin', -5 * sm(.03, .01, y)); t.boya('cin', '#3a2208', sm(.040, .030, np.hypot((abs(((U_ + .5) % 1) - .5)) * 2.2, V_ - .70)))
    t.boya('kur', '#d8262e'); t.kumas('kur', 40, .08, .9); U_, V_ = t.ag('kur'); t.carp('kur', .82 + .25 * np.sin(PI * U_))
    for a_ in (-1, 1): g = np.linspace(0, 1, 9); Q = c + np.stack([a_ * .29 * np.sin(PI * g) ** .8, .125 + .085 * np.sin(2 * PI * g), .03 + .05 * np.sin(PI * g)], -1); kurdele(u, 'kur', Q, np.tile([0, .4, 1.], (9, 1)), .066, .015, .3)
    u.kure(c + [0, .125, .06], (.045, .045, .045), 'kur', 8, 6, G); isle(u, i0, 1, c); return bitirs(u, 0, .14)
