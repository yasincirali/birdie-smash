#!/usr/bin/env python3
# Vuruş sesleri "Temiz" seti (2026-12-27, yasin: vuruşlarda kayıt kalitesi farkı; üç set dinledi, "3 Temiz"i seçti). Kaynak, 2026-11-21'deki sekiz
# klip (git geçmişinden okunur): taban gürültüsü alınır, temas ilk 2 ms'ye çekilir, tür başına üç çeşit ve ortak algılanan güç yazılır.
# Sıçrayarak smaçın eski klibinde temas yoktu (180 ms düz uğultu): oyunun kendi smaç teması + o klibin kısık, sönen gövdesi.
#   python3 tool/ses/vurus_temiz.py        (git, numpy, scipy, soundfile)
import glob, io, math, os, subprocess
import numpy as np, soundfile as sf
from scipy.signal import butter, sosfilt, sosfiltfilt, resample_poly, lfilter, stft, istft

SR = 48000; KAYNAK = '47eb21b33'; SES = 'unity/BirdieSmash/Assets/Resources/ses/'
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); db = lambda v: 10 ** (v / 20)
def suz(x, tip, f, n=2): return sosfilt(butter(n, f, tip, fs=SR, output='sos'), x)
def raf(x, f, kaz, yuksek): return x + sosfiltfilt(butter(1, f, 'highpass' if yuksek else 'lowpass', fs=SR, output='sos'), x) * (db(kaz) - 1)
def perde(x, y): k = 2 ** (y / 12); return np.interp(np.arange(int(len(x) / k)) * k, np.arange(len(x)), x) if abs(y) > 1e-6 else x
def boy(x, ms): n = int(SR * ms / 1000); return x[:n] if len(x) >= n else np.r_[x, np.zeros(n - len(x))]
def rampa(x, bas, son): x = x.copy(); a, b = int(SR * bas / 1000), int(SR * son / 1000); x[:a] *= np.linspace(0, 1, a); x[-b:] *= np.linspace(1, 0, b) ** 1.5; return x
def tepe(x): return np.abs(x).max() + 1e-12
def guc(x, ms=50):   # K ağırlıklı (BS.1770) en yüksek 50 ms
    y = lfilter([1, -2, 1], [1, -1.99004745483398, .99007225036621], lfilter([1.53512485958697, -2.69169618940638, 1.19839281085285], [1, -1.69065929318241, .73248077421585], x))
    n = int(SR * ms / 1000); c = np.cumsum(np.pad(y ** 2, (n, n))); return 10 * math.log10(((c[n:] - c[:-n]) / n).max() + 1e-12)
def bir(x): return x / db(guc(x))
def topla(a, b): y = np.zeros(max(len(a), len(b))); y[:len(a)] += a; y[:len(b)] += b; return y
def gurultu_at(x, k):   # izge kapısı: taban, klibin son 80 ms'sinden okunur
    _, _, Z = stft(x, SR, nperseg=1024, noverlap=768); n = max(4, int(.08 * SR / 256)); N = np.median(np.abs(Z[:, -n - 3:-3]), 1, keepdims=True)
    return boy(istft(Z * np.clip(1 - k * 2 * N / (np.abs(Z) + 1e-9), .12, 1), SR, nperseg=1024, noverlap=768)[1], len(x) / SR * 1000)
def klip(ad, ms, y=0, g=1.0, alt=0, ust=0, esik=.2):
    x, r = sf.read(io.BytesIO(subprocess.run(['git', 'show', KAYNAK + ':' + SES + ad + '.ogg'], cwd=KOK, capture_output=True, check=True).stdout)); x = x if x.ndim == 1 else x.mean(1)
    q = math.gcd(r, SR); x = resample_poly(x, SR // q, r // q); h = np.abs(suz(x, 'highpass', 600)); x = x[max(0, int(np.argmax(h > esik * h.max())) - 48):]
    return rampa(boy(raf(raf(perde(gurultu_at(x, g), y), 500, alt, False), 3500, ust, True), ms), .5, ms * .5)
def sicra(ad, y, yg):
    u = klip('vurus_jump', 300, yg, 1.6, 1, 0, .1); u *= np.exp(-np.arange(len(u)) / SR / .07)
    return topla(bir(raf(klip(ad, 400, y), 500, 3, False)), bir(suz(u, 'lowpass', 2500)) * db(-6))
def duzey(x, hedef, tavan=-4.6):   # hedef güce getirir; tepe tavanı aşarsa yumuşak büker
    y = x * db(hedef - guc(x)); t = db(tavan)
    for _ in range(6):
        if tepe(y) <= t: break
        a = np.abs(y); y = np.where(a > .5 * t, np.sign(y) * t * (.5 + .5 * np.tanh((a / t - .5) / .5)), y); y *= db(hedef - guc(y))
    return y * min(1, t / tepe(y))
SET = {
    'vurus_smash': (-20.3, lambda: [klip('vurus_smash_1', 320), klip('vurus_smash_2', 320), klip('vurus_smash_1', 320, -.8)]),
    'vurus_jump': (-18.8, lambda: [sicra('vurus_smash_1', -2, 0), sicra('vurus_smash_2', -2, -.6), sicra('vurus_smash_1', -3, .5)]),
    'vurus_clear': (-23.3, lambda: [klip('vurus_clear', 320, y, 1.2, 0, 2) for y in (0, .7, -.7)]),
    'vurus_drive': (-22.8, lambda: [klip('vurus_drive', 240, y, 1, 2) for y in (0, .7, -.7)]),
    'vurus_drop': (-27.8, lambda: [klip('vurus_drop_1', 280, 0, 1.2, 4), klip('vurus_drop_2', 280, 0, 1.2, 4), klip('vurus_drop_1', 280, .8, 1.2, 4)]),
    'vurus_servis': (-27.3, lambda: [klip('vurus_servis', 220, y, 1.2, 6, -1) for y in (0, .7, -.7)]),
}
for ad, (hedef, kur) in SET.items():
    kl = kur()
    for f in glob.glob(os.path.join(KOK, SES, ad + '.ogg')) + glob.glob(os.path.join(KOK, SES, ad + '_[0-9].*')): os.remove(f)
    for i, x in enumerate(kl):
        x = duzey(x, hedef); sf.write(os.path.join(KOK, SES, '%s_%d.wav' % (ad, i + 1)), x, SR, subtype='PCM_16')
        print('%-16s güç %6.1f (hedef %.1f) tepe %5.1f temas %2.0f ms %3.0f ms' % ('%s_%d' % (ad, i + 1), guc(x), hedef, 20 * math.log10(tepe(x)), np.abs(x).argmax() / 48, len(x) / 48))
