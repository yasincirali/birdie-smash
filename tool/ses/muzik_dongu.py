#!/usr/bin/env python3
"""Müzikten dikişsiz döngü: muzik_dongu.py girdi cikti.wav --bpm 110 [--enaz 45] [--encok 100] [--lufs -18]
Ölçü sınırına oturan (a, b) çiftini, sınır çevresindeki tayf benzerliğiyle seçer (ya da --a/--b ile verilir); örnek düzeyinde hizalar, vuruşun hemen önünde 10 ms'de geçirir."""
import argparse, json, re, subprocess, wave
import numpy as np
SR = 44100
ap = argparse.ArgumentParser(); ap.add_argument('girdi'); ap.add_argument('cikti'); ap.add_argument('--bpm', type=float, required=True)
ap.add_argument('--enaz', type=float, default=45); ap.add_argument('--encok', type=float, default=100); ap.add_argument('--lufs', type=float, default=-18)
ap.add_argument('--a', type=float, help='döngü başı (sn), --b ile: arama yapılmaz, yalnız hizalanır'); ap.add_argument('--b', type=float); ap.add_argument('--q', type=float, default=9); ap.add_argument('--eq', default='', help='ffmpeg süzgeci')
A = ap.parse_args()
def coz(p):
    r = subprocess.run(['ffmpeg', '-v', 'error', '-i', p, '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-'], capture_output=True, check=True).stdout
    return np.frombuffer(r, np.float32).reshape(-1, 2).astype(np.float64)
x = coz(A.girdi); m = x.mean(1); H = 512; W = 2048
def ara():
    n = (len(m) - W) // H; win = np.hanning(W)
    S = np.empty((n, W // 2 + 1), np.float32)
    for i in range(n): S[i] = np.abs(np.fft.rfft(m[i * H:i * H + W] * win))
    # 40 logaritmik bant
    f = np.fft.rfftfreq(W, 1 / SR); kenar = np.geomspace(50, 12000, 41)
    B = np.stack([S[:, (f >= a) & (f < b)].sum(1) if ((f >= a) & (f < b)).any() else S[:, np.argmin(abs(f - a))] for a, b in zip(kenar, kenar[1:])], 1)
    L = np.log1p(B); on = np.maximum(0, np.diff(L, axis=0, prepend=L[:1])).sum(1); on -= on.mean()
    # tempo ince ayarı ve vuruş fazı
    fr = SR / H; en = None; t = np.arange(n)
    for bpm in np.arange(A.bpm * .985, A.bpm * 1.015, .02):
        P = 60 / bpm * fr; z = np.sum(on * np.exp(-2j * np.pi * t / P)); 
        if en is None or abs(z) > en[0]: en = (abs(z), bpm, P, (-np.angle(z) / (2 * np.pi) * P) % P)
    _, bpm, P, faz = en; olcu = 4 * P
    db = 20 * np.log10(np.sqrt(np.convolve(m ** 2, np.ones(SR) / SR, 'same'))[::H][:n] + 1e-9); tipik = np.median(db)
    Ln = L - L.mean(0); Ln /= np.linalg.norm(Ln, axis=1, keepdims=True) + 1e-9
    K = int(olcu); adaylar = []
    for v in range(int(n / P)):
        a = faz + v * P
        if a < K or db[int(min(a, n - 1))] < tipik - 6: continue
        for q in range(4, 200, 4):
            b = a + q * olcu; sn = (b - a) / fr
            if sn < A.enaz: continue
            if sn > A.encok or b + K >= n: break
            ia, ib = int(round(a)), int(round(b))
            benz = np.mean(np.sum(Ln[ia - K:ia + K] * Ln[ib - K:ib + K], 1))
            adaylar.append((benz + (.02 if q % 8 == 0 else 0), ia, ib, q, benz))
    adaylar.sort(reverse=True); _, ia, ib, q, benz = adaylar[0]
    return ia * H, ib * H, bpm, q, benz
def bant(z, lo, hi, d=4):
    f = subprocess.run(['ffmpeg', '-v', 'error', '-f', 'f64le', '-ar', str(SR), '-ac', '1', '-i', '-', '-af', f'highpass=f={lo},lowpass=f={hi}', '-f', 'f32le', '-ar', str(SR // d), '-'], input=z.astype('<f8').tobytes(), capture_output=True, check=True).stdout
    return np.frombuffer(f, np.float32).astype(np.float64)
def esles(p, r): return float(np.dot(p, r) / (np.linalg.norm(p) * np.linalg.norm(r) + 1e-9))
if A.a is not None: a, b, bpm, benz = int(A.a * SR), int(A.b * SR), A.bpm, float('nan'); q = round((b - a) / SR * bpm / 240, 2)
else: a, b, bpm, q, benz = ara()
# Sınır vuruşun (kick) hemen önüne çekilir: vuruş tek kaynaktan bütün gelir, geçiş onun önündeki kısa boşlukta kalır.
tarama = np.array([np.sqrt(np.mean(m[a + d:a + d + 220] ** 2)) for d in range(-4000, 4000, 110)]); on = np.diff(tarama, prepend=tarama[0]); a += -4000 + 110 * int(np.argmax(on))
ol = int(240 / bpm * SR)
lb, mb = bant(m, 30, 5000), bant(m, 300, 5000); a4 = a // 4; n4 = 2 * ol // 4
kor = [(esles(lb[a4:a4 + n4], lb[b // 4 + d:b // 4 + d + n4]), d) for d in range(-500, 501)]
k, d = max(kor); b = b + d * 4; ince = [(esles(m[a:a + ol], m[b + e:b + e + ol]), e) for e in range(-8, 9)]; k, e = max(ince); b += e
print(f'sınırdan sonraki 2 ölçü: tam bant eşleşme {max(kor)[0]:.3f}, orta bant {esles(mb[a4:a4 + n4], mb[b // 4:b // 4 + n4]):.3f}')
ON = int(.012 * SR); a -= ON; b -= ON; F = int(.010 * SR); w = .5 - .5 * np.cos(np.linspace(0, np.pi, F))[:, None]
# Döngünün ilk F örneği: bitişin doğal devamı (x[b:]) söner, baş (x[a:]) açılır.
y = x[a:b].copy(); y[:F] = x[a:a + F] * w + x[b:b + F] * (1 - w)
if A.eq:
    # süzgeç döngü üstünde koşar: üç tur çalınır, ortadaki alınır, dikişte süzgeç geçişi kalmaz
    r = subprocess.run(['ffmpeg', '-v', 'error', '-f', 'f64le', '-ar', str(SR), '-ac', '2', '-i', '-', '-af', A.eq, '-f', 'f32le', '-ar', str(SR), '-'], input=np.concatenate([y[-SR * 4:], y, y[:SR * 4]]).astype('<f8').tobytes(), capture_output=True, check=True).stdout
    y = np.frombuffer(r, np.float32).reshape(-1, 2).astype(np.float64)[SR * 4:SR * 4 + len(y)]
TITRE = np.random.default_rng(7)
def yaz(p, z):
    with wave.open(p, 'wb') as h: h.setnchannels(2); h.setsampwidth(2); h.setframerate(SR); h.writeframes(np.clip(np.round(z * 32767 + TITRE.triangular(-1, 0, 1, z.shape)), -32768, 32767).astype('<i2').tobytes())   # üçgen titreme: 16 bite iniş bozulma bırakmaz
def olc(p):
    e = subprocess.run(['ffmpeg', '-hide_banner', '-i', p, '-af', 'loudnorm=print_format=json', '-f', 'null', '-'], capture_output=True, text=True).stderr
    j = json.loads(re.search(r'\{[^{}]*\}\s*$', e.strip()).group()); return float(j['input_i']), float(j['input_tp']), float(j['input_lra'])
import tempfile, os
g = tempfile.mkdtemp(); yaz(g + '/a.wav', y); I, tp, lra = olc(g + '/a.wav'); kz = min(A.lufs - I, -1.5 - tp); y *= 10 ** (kz / 20); yaz(g + '/b.wav', y)
# .wav: kayıpsız döngü (depoya bu girer; tek kayıplı adım Unity'nin içe aktarmasıdır, Editor/MuzikAyar.cs). .ogg: dinletme kopyası.
if A.cikti.endswith('.wav'):
    import shutil; shutil.copyfile(g + '/b.wav', A.cikti)
else: subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', g + '/b.wav', '-map_metadata', '-1', '-c:a', 'libvorbis', '-q:a', str(A.q), A.cikti], check=True)
I2, tp2, _ = olc(A.cikti); c = coz(A.cikti)
SP = np.abs(np.fft.rfft(y.mean(1))) ** 2; ff = np.fft.rfftfreq(len(y), 1 / SR)
dik = np.abs(y[0] - y[-1]).max(); tipk = np.percentile(np.abs(np.diff(y, axis=0)), 99.9)
print(f'tempo {bpm:.2f} | döngü {a/SR:.3f}–{b/SR:.3f} sn = {(b-a)/SR:.2f} sn, {q} ölçü | benzerlik {benz:.3f}, dalga eşleşmesi {k:.3f}')
print(f'ses {I:.1f} → {I2:.1f} LUFS, tepe {tp2:.1f} dBTP, LRA {lra:.1f} | 150 Hz altı enerji %{100*SP[ff<150].sum()/SP.sum():.0f}')
print(f'dikiş sıçraması {dik:.4f} (parçanın %99,9 örnek adımı {tipk:.4f}) | dosya {os.path.getsize(A.cikti)/1e6:.2f} MB, örnek {len(c)} / {len(y)}')
