#!/usr/bin/env python3
# App Preview müzik yatağı (2026-12-04). Hazır müzik yok, lisans riski de istemiyoruz: 28 sn'lik yatak burada sentezlenir
# (deterministik, indirme yok). 124 BPM, la majör; tekme + kapalı zil + yumuşak akor + bas. Sahne geçişlerinde kısa hışırtı
# (whoosh) ayrı dosya. Ses seviyesi kurguda ayarlanır.
#   python3 scripts/muzik_sentez.py   → public/audio/yatak.wav, public/audio/gecis.wav
import os, wave, numpy as np
SR = 44100; BPM = 124; BEAT = 60 / BPM; DUR = 30
OUT = os.path.join(os.path.dirname(__file__), '..', 'public', 'audio'); os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(7)
def yaz(ad, x):
    x = x / max(1e-9, np.abs(x).max()) * 0.89
    s = (np.clip(x, -1, 1) * 32767).astype(np.int16)
    with wave.open(os.path.join(OUT, ad), 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes(s.tobytes())
n = int(SR * DUR); t = np.arange(n) / SR; L = np.zeros(n); R = np.zeros(n)
def ekle(sig, t0, pan=0.0, g=1.0):
    i = int(t0 * SR)
    if i >= n: return
    j = min(n, i + len(sig)); L[i:j] += sig[:j - i] * g * (1 - pan) ; R[i:j] += sig[:j - i] * g * (1 + pan)
def tekme():
    tt = np.arange(int(.35 * SR)) / SR; f = 50 + 90 * np.exp(-tt * 30); return np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-tt * 9)
def zil():
    tt = np.arange(int(.06 * SR)) / SR; z = rng.standard_normal(len(tt)); z = np.diff(z, prepend=0); return z * np.exp(-tt * 70) * .25
def ton(fs, sure, atak=.02, sonum=1.5, det=0.0):
    tt = np.arange(int(sure * SR)) / SR; env = np.minimum(1, tt / atak) * np.exp(-tt * sonum); s = 0
    for f in fs: s = s + np.sin(2 * np.pi * f * tt) + .5 * np.sin(2 * np.pi * f * (1 + det) * tt) + .2 * np.sin(4 * np.pi * f * tt)
    return s * env / len(fs)
akor = [[220, 277.18, 329.63], [185, 233.08, 277.18], [146.83, 185, 220], [164.81, 207.65, 246.94]]   # A F#m D E
bas = [55, 46.25, 73.42, 82.41]
bar = 4 * BEAT; nb = int(DUR / bar) + 1
for b in range(nb):
    t0 = b * bar; k = b % 4
    if t0 > DUR: break
    ekle(ton(akor[k], bar, .25, .6, .004), t0, 0, .35)
    for q in range(4):
        tq = t0 + q * BEAT
        if b > 0 or q >= 2: ekle(tekme(), tq, 0, .9)
        ekle(zil(), tq + BEAT / 2, .3, 1); ekle(zil(), tq + BEAT * .75, -.3, .5)
        ekle(ton([bas[k]], BEAT * .9, .01, 4), tq + BEAT / 2, 0, .5)
    for s in range(8):   # arpej
        ekle(ton([akor[k][s % 3] * 2], BEAT / 2, .005, 9), t0 + s * BEAT / 2, (-.4 if s % 2 else .4), .12)
fade = np.minimum(1, np.minimum(t / 1.0, (DUR - t) / 1.5)); yaz('yatak.wav', np.stack([L * fade, R * fade], 1))
tt = np.arange(int(.45 * SR)) / SR; z = rng.standard_normal(len(tt)); env = np.sin(np.pi * tt / .45) ** 2
z = np.convolve(z, np.ones(30) / 30, 'same') * env; yaz('gecis.wav', np.stack([z, z], 1))
# Seyirci coşkusu: oyundaki sentezin aynısı (Game/Sfx.cs CheerKlip: 1200 Hz bant geçiren gürültü, sinüs zarf, 1,2 sn).
# Oyunda sayı bende kalınca çalar; kurgu da Point olayına koyar. Unity'siz üretilsin diye buraya taşındı.
import math
nn = int(SR * 1.2); w0 = 2 * math.pi * 1200 / SR; al = math.sin(w0) / (2 * .6); a0 = 1 + al
b0, b2, a1, a2 = al / a0, -al / a0, -2 * math.cos(w0) / a0, (1 - al) / a0
x = rng.uniform(-1, 1, nn) * np.sin(np.pi * np.arange(nn) / nn) * (.6 + .4 * np.sin(np.arange(nn) / 900)); y = np.zeros(nn)
for i in range(nn): y[i] = b0 * x[i] + (b2 * x[i - 2] if i > 1 else 0) - (a1 * y[i - 1] if i > 0 else 0) - (a2 * y[i - 2] if i > 1 else 0)
yaz('cosku.wav', np.stack([y, y], 1))
print('yatak.wav, gecis.wav, cosku.wav →', os.path.abspath(OUT))
