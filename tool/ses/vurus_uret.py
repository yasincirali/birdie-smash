#!/usr/bin/env python3
# Maç sesleri (2026-12-27, yasin: "freesounddan vuruş efektleri ve sfx efektleri arayabilir misin, vuruşlarda kayıt kalite farklarımız var gibi"):
# Assets/Resources/ses/ altındaki kısa klipleri açık lisanslı gerçek kayıtlardan keser. Kodla üretilen ses katmanı yok; yapılan iş kesme,
# süzme, tonu ortak eğriye yaklaştırma, perde, sönüm ve düzey. Kaynaklar ve lisanslar: tool/ses/README.md. Kaynak kayıt depoda durmaz.
#   python3 tool/ses/vurus_indir.py <klasör>  ·  python3 tool/ses/vurus_uret.py <klasör> [küme ...]      (numpy, scipy, soundfile)
# Kural: bir kümenin bütün klipleri aynı algılanan güçte (K süzgeci, en yüksek 50 ms), temas ilk 2 ms içinde, sonu sessizliğe iner.
import glob, math, os, sys
import numpy as np, soundfile as sf
from scipy.signal import butter, sosfilt, sosfiltfilt, resample_poly, lfilter, minimum_phase, firwin2, fftconvolve

SR = 48000; KAYNAK = sys.argv[1] if len(sys.argv) > 1 else '.'; SECIM = set(sys.argv[2:])
CIKIS = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'ses')
db = lambda v: 10 ** (v / 20)
_k = {}
def oku(no, stereo=False):
    if (no, stereo) not in _k:
        x, r = sf.read(os.path.join(KAYNAK, '%s.ogg' % no), always_2d=True)
        if not stereo: x = x.mean(1, keepdims=True)
        if r != SR: g = math.gcd(r, SR); x = resample_poly(x, SR // g, r // g, axis=0)
        _k[no, stereo] = x if stereo else x[:, 0]
    return _k[no, stereo]
def suz(x, tip, f, n=2): return sosfilt(butter(n, f, tip, fs=SR, output='sos'), x, axis=0)
def raf(x, f, kaz, yuksek): return x + sosfiltfilt(butter(1, f, 'highpass' if yuksek else 'lowpass', fs=SR, output='sos'), x, axis=0) * (db(kaz) - 1)
def perde(x, y):   # yarım ses; süre de kısalır (küçük raket tiz ve kısa)
    if abs(y) < 1e-6: return x
    k = 2 ** (y / 12); return np.interp(np.arange(int(len(x) / k)) * k, np.arange(len(x)), x)
def rampa(x, bas, son, us=1.5):
    x = x.copy(); a = min(len(x), int(SR * bas / 1000)); b = min(len(x), int(SR * son / 1000)); s = (slice(None),) + (None,) * (x.ndim - 1)
    if a: x[:a] *= np.linspace(0, 1, a)[s]
    if b: x[-b:] *= (np.linspace(1, 0, b) ** us)[s]
    return x
def boy(x, ms): n = int(SR * ms / 1000); return x[:n] if len(x) >= n else np.concatenate([x, np.zeros((n - len(x),) + x.shape[1:])])
def tepe(x): return np.abs(x).max() + 1e-12
def k_suz(x):   # ITU-R BS.1770 K ağırlığı, 48 kHz
    x = lfilter([1.53512485958697, -2.69169618940638, 1.19839281085285], [1, -1.69065929318241, .73248077421585], x, axis=0)
    return lfilter([1, -2, 1], [1, -1.99004745483398, .99007225036621], x, axis=0)
def guc(x, ms=50):
    e = k_suz(x) ** 2; e = e if e.ndim == 1 else e.mean(1); n = int(SR * ms / 1000); c = np.cumsum(np.pad(e, (n, n))); return 10 * math.log10(((c[n:] - c[:-n]) / n).max() + 1e-12)
def duzey(x, hedef, ms, tavan):
    # Hedef güce getirir; tepe tavanı aşarsa tepeyi yumuşak büker (en çok 5 dB), kırpmaz. Ulaşamazsa kısık kalır ve rapora düşer.
    y = x * db(hedef - guc(x, ms)); t = db(tavan)
    for _ in range(6):
        if tepe(y) <= t: break
        a = np.abs(y); e = .5 * t; b = np.where(a > e, np.sign(y) * (e + (t - e) * np.tanh((a - e) / (t - e))), y)
        if 20 * math.log10(tepe(y) / t) > 5: b = y * (t * db(5) / tepe(y)); a = np.abs(b); b = np.where(a > e, np.sign(b) * (e + (t - e) * np.tanh((a - e) / (t - e))), b); y = b; break
        y = b * db(hedef - guc(b, ms))
    return y * min(1, t / tepe(y))

# ---------- vuruş: temasa hizala, tonu eşitle, kuyruğu eşitle ----------
def kes(no, t, ms=330, alt=170, ara=.035):
    # t yakınındaki en sert çıkışı bulur ve klibi ondan 1 ms önce başlatır: ses topla aynı karede duyulsun.
    x = oku(no); a = max(0, int((t - .02) * SR)); h = suz(x[max(0, a - 4800):a + int((ms + 80) / 1000 * SR)], 'highpass', 700); o = min(a, 4800)
    p = o + int(np.abs(h[o:o + int((.02 + ara) * SR)]).argmax()); e = np.abs(h[max(0, p - 480):p + 1]); b = max(0, p - 480) + int(np.argmax(e > .2 * e.max())); g = max(0, a - 4800) + b - 48
    y = suz(x[max(0, g - 9600):g + int(ms / 1000 * SR)], 'highpass', alt, 3)[min(g, 9600):]
    return rampa(y / tepe(y), .6, ms * .45, 1.4)
F = np.array([150, 250, 400, 630, 1000, 1600, 2500, 4000, 6300, 10000, 15000.])
def bant(x):   # temasın ilk 45 ms'sinin üçte iki oktavlık bant güçleri (dB)
    w = boy(x, 45) * np.r_[np.ones(int(SR * .03)), np.linspace(1, 0, int(SR * .045) - int(SR * .03))]; S = np.abs(np.fft.rfft(w, 8192)) ** 2; f = np.fft.rfftfreq(8192, 1 / SR)
    return np.array([10 * math.log10(S[(f > c / 1.41) & (f < c * 1.41)].mean() + 1e-12) for c in F])
# Ortak eğri: iki uzun badminton kaydının (379325, 499399) en temiz yakın vuruşlarının ortalaması. Tür eğimi buna eklenir: smaç parlak, drop yumuşak.
_egri = None
def egri():
    global _egri
    if _egri is None: b = [bant(kes(n, t)) for n, t in (('379325', 4.97), ('379325', 6.30), ('499399', 9.40), ('324244', .12), ('499399', 4.44))]; _egri = np.mean([q - q[2:8].mean() for q in b], 0)
    return _egri
def tonla(x, egim, en=7.0):   # x'in tonunu ortak eğri + eğime en çok ±en dB yaklaştırır (en küçük fazlı süzgeç: temastan önce çınlama olmaz)
    b = bant(x); d = np.clip(egri() + np.interp(np.log2(F), np.log2([150, 700, 2500, 8000, 15000]), egim) - (b - b[2:8].mean()), -en, en) * .8
    f = np.r_[0, F, SR / 2] / (SR / 2); h = firwin2(1023, f, db(np.r_[d[0], d, d[-1]])); return fftconvolve(x, minimum_phase(h, method='homomorphic', half=False))[:len(x)]
def zarf(x, ms=6): n = int(SR * ms / 1000); return np.sqrt(np.convolve(x ** 2, np.ones(n) / n, 'same') + 1e-14)
def kuyruk(x, t20, t45):   # sönümü ortak eğriye indirir: temastan t20 ms sonra −20 dB, t45 ms sonra −45 dB (yalnız kısar, eklemez)
    e = zarf(x); p = int(e[:int(.02 * SR)].argmax()); t = (np.arange(len(x)) - p) / SR * 1000; hd = np.interp(t, [0, 4, t20, t45, t45 * 1.6], [0, 0, -20, -45, -75])
    k = np.minimum(1, e[p] * db(hd) / e); n = int(.004 * SR); return x * np.convolve(np.pad(k, n, 'edge'), np.ones(2 * n + 1) / (2 * n + 1), 'valid')
def salon(x, no, t, kaz):   # gecitli (kuru) kayıtlara aynı salonun gerçek vuruş kuyruğu: başka vuruşun 14 ms sonrası, kaz dB'de. Üretilmiş yankı değil.
    y = kes(no, t); y = tonla(y, (0, 0, 0, -2, -4)); e = zarf(y); n = int(.014 * SR); k = rampa(y[n:], 8, 60) / e[n:].max() * zarf(x).max() * db(kaz); r = boy(x, max(len(x), len(k) + n) / SR * 1000); r[n:n + len(k)] += k; return r

yazilan = []
def yaz(ad, klipler, hedef, ms=50, tavan=-4, ogg=False):
    if SECIM and ad not in SECIM: return
    os.makedirs(CIKIS, exist_ok=True)
    for f in glob.glob(os.path.join(CIKIS, ad + '.*')) + glob.glob(os.path.join(CIKIS, ad + '_[0-9].*')):
        if not f.endswith('.meta'): os.remove(f)
    for i, x in enumerate(klipler):
        x = duzey(x, hedef, ms, tavan); f = os.path.join(CIKIS, '%s_%d.%s' % (ad, i + 1, 'ogg' if ogg else 'wav'))
        if ogg:
            with sf.SoundFile(f, 'w', SR, 1 if x.ndim == 1 else x.shape[1], format='OGG', subtype='VORBIS', compression_level=.4) as s:
                for a in range(0, len(x), 65536): s.write(x[a:a + 65536])
        else: sf.write(f, x, SR, subtype='PCM_16')
        yazilan.append((os.path.basename(f), guc(x, ms), hedef, 20 * math.log10(tepe(x)), len(x) / SR, os.path.getsize(f)))

A, B, C, D, E = '379325', '499399', '497962', '324244', '418533'   # beşi de gerçek badminton kaydı, CC0
def vurus(no, t, egim, t20, t45, ms, y=0, kuru=None):
    x = perde(kes(no, t, ms + 60), y); x = tonla(x, egim)
    if kuru: x = salon(x, kuru[0], kuru[1], kuru[2])
    return rampa(kuyruk(boy(x, ms), t20, t45), 0, ms * .3)
def vuruslar():
    V = lambda ls, egim, t20, t45, ms: [vurus(l[0], l[1], egim, t20, t45, ms, *l[2:]) for l in ls]
    kuru = (A, 4.97, -21)
    #                                    kayıt, an, perde, (kuru kayda kuyruk)                                     eğim 150/700/2,5k/8k/15k Hz
    yaz('vurus_smash', V([(A, 6.30), (B, 9.40), (D, .12), (A, 4.97, -.6), (C, 5.48, -1, kuru)], (1, 0, 2, 3, 1), 60, 210, 300), -20, tavan=-3)
    yaz('vurus_jump', V([(B, 10.13, -.5), (A, 3.34, -1), (A, 6.30, -3), (B, 9.40, -2)], (3, 1, 1, 2, 0), 105, 300, 380), -18.5, tavan=-3)
    yaz('vurus_clear', V([(A, 2.26), (B, 4.44), (B, 2.02), (A, 4.97, -2), (E, .72, 3)], (0, 1, 0, -1, -2), 75, 260, 330), -22)
    yaz('vurus_drive', V([(B, 6.88), (B, 4.44, 1.5), (C, 12.23, 0, kuru), (D, .12, 1.5), (A, 6.30, 2)], (-1, 0, 1, 1, 0), 45, 170, 250), -22)
    yaz('vurus_drop', V([(A, 1.07, 1), (A, .29, 1), (B, .87, 1), (B, 4.44, 2.5)], (-3, 1, -3, -6, -9), 60, 200, 260), -26, tavan=-8)
    yaz('vurus_servis', V([(A, .29, 3), (C, 7.71, 1, kuru), (B, 2.02, 3), (A, 2.26, 3.5)], (-5, 0, -1, -4, -7), 35, 120, 190), -26, tavan=-8)
    yaz('vurus_siyrik', V([(C, 10.02, 1, kuru), (C, 3.30, 0, kuru), (C, 1.08, 0, kuru), (E, .72, -2)], (1, 4, -4, -8, -10), 38, 130, 200), -24.5, tavan=-6)   # çerçeveye yakın, tok temas

# ---------- savurma, yer, file, ayak, gövde ----------
def parca(no, a, b, alt=150, gir=5, cik=60, stereo=False): return rampa(suz(oku(no, stereo)[int(max(0, a - .1) * SR):int(b * SR)], 'highpass', alt)[int(min(a, .1) * SR):], gir, cik)
def savurma():
    w = lambda t, y=0: perde(raf(parca('648518', t - .07, t + .15, 280, 35, 110), 2500, 2, True), y)   # studiobonk: badminton raketiyle boş savurma
    yaz('iska', [w(4.16), w(8.71), w(11.79), w(14.87)], -21, tavan=-5)
    yaz('savurma', [w(1.08, 1), w(5.69, 1), w(7.19, 1), w(10.26, 1), w(13.35, 1)], -32, tavan=-10)
    yaz('silme', [perde(parca('648518', 8.71 - .16, 8.71 + .20, 220, 90, 150), -4), perde(parca('648518', 14.87 - .16, 14.87 + .20, 220, 90, 150), -4)], -32, tavan=-10)
def yer():
    m = lambda t, ms, y=0, k=0: rampa(raf(raf(suz(perde(kes('555240', t, ms, 200, .015), y), 'lowpass', 9000), 350, k, False), 3500, -2, True), 0, ms * .4)   # DirectD3D: masaya düşen mantar, küçük sekmeleriyle
    yaz('yer', [m(.475, 330), m(3.76, 230), m(1.675, 100, -1), m(3.655, 95, -2), m(.85, 115)], -28, tavan=-8)
    yaz('yer_sert', [m(.475, 330, -2, 3), m(1.52, 150, -2, 3), m(2.57, 170, -2, 3), m(.975, 150, -3, 3)], -24, tavan=-5)
def file():
    n = lambda t, ms, y, gv, pr: rampa(raf(raf(perde(kes('788265', t, ms, 140, .02), y), 300, gv, False), 2500, pr, True), 0, ms * .5)   # amsaenz03: fileye vuran top
    yaz('file', [n(.66, 260, 2, -2, 1), n(1.58, 220, 2, -2, 1), n(2.02, 260, 2, -2, 1), n(3.11, 240, 2, -2, 1)], -29, tavan=-7)
    yaz('file_bant', [n(.20, 150, 5, -5, 4), n(1.58, 150, 5, -5, 4), n(3.555, 150, 5, -5, 4)], -29, tavan=-7)
    yaz('bant', [n(.20, 90, 8, -8, 5), n(3.555, 90, 8, -8, 5), n(2.02, 90, 8, -8, 5)], -33, tavan=-10)
def ayak():
    s = lambda t, ms=170: rampa(suz(kes('68247', t, ms, 600, .05), 'lowpass', 9500), 4, ms * .6)   # shakaharu: salonda lastik taban gıcırtısı
    yaz('gicirti', [s(14.26), s(16.29), s(23.33), s(28.85), s(33.02), s(38.63), s(43.04)], -32, tavan=-12)
def govde():
    g = lambda t, ms, alt: rampa(kes('128103', t, ms, alt, .05), 1, ms * .5)   # Project_Trident: ahşap zemine düşen gövde
    yaz('dusus', [g(10.0, 330, 60), g(21.15, 330, 60), g(32.8, 260, 60), g(38.2, 300, 60)], -22, tavan=-5)
    yaz('govde', [rampa(suz(g(t, 130, 45), 'lowpass', 190, 3), 1, 60) for t in (32.8, 34.8, 42.1)], -26, tavan=-9)   # smaçın kulaklıkta duyulan alt gövdesi: aynı kaydın yalnız altı
def seyirci():
    c = lambda no, a, b, gir, cik, alt=170: suz(parca(no, a, b, alt, gir, cik, True), 'lowpass', 14000)
    yaz('alkis', [c('367958', 3.0, 5.4, 60, 1300), c('367958', 9.55, 11.9, 60, 1300), c('367958', 17.1, 19.4, 60, 1300)], -31, 400, -10, True)   # joedeshon: 40 kişilik salon
    yaz('alkis_uzun', [c('367958', 17.1, 20.7, 60, 1500), c('367958', 23.75, 26.7, 60, 1300)], -29, 400, -8, True)
    yaz('cosku', [c('481780', 3.9, 6.5, 150, 1500), c('481780', 5.4, 7.9, 120, 1500), c('481780', 7.4, 9.9, 120, 1500)], -28, 400, -8, True)   # GregorQuendel
    yaz('ic_cekis', [c('764320', .95, 2.7, 60, 700), c('488472', 10.2, 11.3, 40, 400), c('488472', .05, 1.7, 60, 800), c('488472', 3.3, 4.9, 60, 800)], -34, 400, -12, True)   # ShangusBurger, IENBA

def nota():
    # Maç içi işaretler (mükemmel, akış, görev, sayı): gerçek vibrafon, üç perdede tek vuruş (VCSL, CC0). Oyun aradaki perdeleri bunlardan
    # okur (Sfx.Nota). Klibin 0. örneği tokmağın değdiği an; dosya adındaki sayı temel frekans, güç 1 genlikli üçgen dalgayla aynı.
    if SECIM and 'nota' not in SECIM: return
    ref = 2 / math.pi * np.arcsin(np.sin(2 * math.pi * 700 * np.arange(int(.3 * SR)) / SR)); ref *= 1e-4 ** (np.arange(len(ref)) / len(ref))
    for f in glob.glob(os.path.join(CIKIS, 'nota_*.wav')): os.remove(f)
    for n in ('E3', 'F4', 'E5'):
        x, r = sf.read(os.path.join(KAYNAK, 'VCSL', 'Idiophones/Struck Idiophones/Vibraphone/Hard Mallets/Vibes_hard_%s_v2_rr1_Main.wav' % n), always_2d=True); x = x.mean(1); g = math.gcd(r, SR); x = resample_poly(x, SR // g, r // g)
        a = np.abs(x); b = max(0, int(np.argmax(a > .1 * a.max())) - 24); x = suz(x, 'highpass', 90)[b:b + int(.9 * SR)]
        w = x[int(.03 * SR):int(.4 * SR)] * np.hanning(int(.4 * SR) - int(.03 * SR)); S = np.abs(np.fft.rfft(w, 1 << 19)); f0 = np.fft.rfftfreq(1 << 19, 1 / SR)[80 + int(S[80:].argmax())]
        y = rampa(x, .4, 250) * db(guc(ref) - guc(x)); k = .5   # dosyada yarı genlik (taşma payı); oyun iki katıyla okur
        f = os.path.join(CIKIS, 'nota_%d.wav' % round(f0)); sf.write(f, np.clip(y * k, -1, 1), SR, subtype='PCM_16'); yazilan.append((os.path.basename(f), guc(y * k), guc(ref) - 6.02, 20 * math.log10(tepe(y * k)), len(y) / SR, os.path.getsize(f)))

if __name__ == '__main__':
    for f in (vuruslar, savurma, yer, file, ayak, govde, seyirci, nota): f()
    for a, g, h, p, s, b in yazilan: print('%-20s güç %6.1f (hedef %5.1f)%s tepe %5.1f dBFS  %4d ms  %6d B' % (a, g, h, '' if abs(g - h) < .6 else ' !!', p, s * 1000, b))
    print('%d klip, %.2f MB' % (len(yazilan), sum(y[5] for y in yazilan) / 1e6))
