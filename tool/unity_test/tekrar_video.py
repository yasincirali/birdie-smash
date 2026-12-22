#!/usr/bin/env python3
# Tekrar ve sevinç önizleme videosu: tekrar_onizleme.py karelerine tekrar şeritleri (HudTekrar.TekrarCiz), silme (SilmeCiz) ve
# oyunun kendi vuruş sesleri bindirilir. Kullanım: tekrar_video.py <json klasörü> <kare klasörü> <çıktı.mp4> ad:başlık:neden ...
import sys, os, json, math, subprocess, tempfile
import numpy as np
from PIL import Image, ImageDraw, ImageFont
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources')
W, H, FPS, SR, SIL = 390, 844, 30, 44100, .17
INK, LIMON, SARI, YAZI, SOLUK = (27, 35, 64), (196, 237, 63), (255, 201, 60), (244, 241, 234), (170, 178, 198)
F = lambda ad, b: ImageFont.truetype(os.path.join(KOK, 'fonts', ad), b)
B, S, X = F('Nunito-ExtraBold.ttf', 14), F('Nunito-Bold.ttf', 13), F('Baloo2-ExtraBold.ttf', 34)
def orta(d, x, y, t, f, c): b = d.textbbox((0, 0), t, font=f); d.text((x - (b[0] + b[2]) / 2, y - (b[1] + b[3]) / 2), t, font=f, fill=c)
def serit(im, neden, il):
    d = ImageDraw.Draw(im); b = round(H * .08); d.rectangle((0, 0, W, b), fill=INK); d.rectangle((0, H - b, W, H), fill=INK)
    d.rectangle((16, 32, 96, 60), fill=SARI); orta(d, 56, 46, 'TEKRAR', B, INK); d.text((108, 37), neden, font=S, fill=SOLUK)
    orta(d, W / 2, H - b + 24, 'Geçmek için dokun', S, SOLUK); d.rectangle((0, H - b, W * il, H - b + 2), fill=LIMON); return im
def silme(im, s):
    a = math.radians(14); boy = H * 1.3 + W * .5; yari = (W * math.cos(a) + H * math.sin(a)) / 2 + 6; ince, ara = 14, 7; x0 = (s - 1) * (2 * yari + 2 * (ince + ara))
    K = 2; k = Image.new('RGBA', (W * K, H * K), (0, 0, 0, 0)); d = ImageDraw.Draw(k)
    def dort(l, r, c): d.polygon([((W / 2 + x * math.cos(a) - y * math.sin(a)) * K, (H / 2 + x * math.sin(a) + y * math.cos(a)) * K) for x, y in ((l, -boy / 2), (r, -boy / 2), (r, boy / 2), (l, boy / 2))], fill=c + (255,))
    dort(x0 - yari, x0 + yari, INK); dort(x0 + yari + ara, x0 + yari + ara + ince, LIMON); dort(x0 - yari - ara - ince, x0 - yari - ara, SARI)
    k = k.resize((W, H), Image.LANCZOS); im = im.convert('RGBA'); im.alpha_composite(k); return im.convert('RGB')
def baslik(t):
    im = Image.new('RGB', (W, H), INK); d = ImageDraw.Draw(im); L = t.split('|')
    for i, l in enumerate(L): orta(d, W / 2, H / 2 - 20 * (len(L) - 1) + 42 * i, l, X, YAZI)
    d.rectangle((W / 2 - 28, H / 2 + 42 * len(L) - 12, W / 2 + 28, H / 2 + 42 * len(L) - 7), fill=LIMON); return im
def kart(im, u):   # sonuç kartının yeri (yer tutucu): Hud ölçümüne yakın, ekranın %41'inden aşağısı
    d = ImageDraw.Draw(im); y = H * (.42 + .3 * (1 - u) ** 3); d.rounded_rectangle((16, y, W - 16, H - 40), 18, fill=INK); orta(d, W / 2, y + 40, 'Sonuç kartı', X.font_variant(size=24), YAZI); orta(d, W / 2, y + 74, 'yeri aynı', S, SOLUK); return im
def ses(ad): r = subprocess.run(['ffmpeg', '-v', 'error', '-i', os.path.join(KOK, 'ses', ad + '.ogg'), '-ac', '1', '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True).stdout; return np.frombuffer(r, np.float32)
def yavas(a, p): return np.interp(np.arange(0, len(a), p), np.arange(len(a)), a)
def hisirti():
    n = int(.36 * SR); r = np.random.default_rng(3).normal(size=n); y = np.zeros(n); lo = bp = 0.
    for i in range(n): f = 2 * math.sin(math.pi * (500 * (2600 / 500) ** (i / n)) / SR); lo += f * bp; hi = r[i] - lo - .9 * bp; bp += f * hi; y[i] = bp
    return y * np.sin(np.pi * np.arange(n) / n) * .06
def main():
    jd, kd, out, *bol = sys.argv[1:]; T = tempfile.mkdtemp(); n = 0; iz = np.zeros(SR * 90); hs = hisirti()
    def koy(a, t, g=1.): i = int(t * SR); iz[i:i + len(a)] += a * g
    def yaz(im):
        nonlocal n; im.save(f'{T}/{n:05d}.png'); n += 1
    for s in bol:
        ad, bas, neden = s.split(':'); D = json.load(open(f'{jd}/{ad}.json')); K = [q for i, q in enumerate(D['kareler']) if os.path.exists(f'{kd}/{ad}/k{i:04d}.png')]; tk = 'tur' in D; b = baslik(bas); ns = round(SIL * FPS); k0 = [q['c'] for q in K]
        for i in range(24): yaz(silme(b, 1 + i / ns) if i <= ns and n > 0 else b)
        for i in range(ns): yaz(silme(b, i / ns))
        koy(hs, n / FPS - SIL); dus = False; tem = False
        for i, q in enumerate(K):
            im = Image.open(f'{kd}/{ad}/k{i:04d}.png').convert('RGB').resize((W, H)); t = q['t']
            if tk:
                serit(im, neden, i / len(K))
                if not tem and t >= 0: tem = True; koy(yavas(ses('vurus_jump' if D['vurus'] == 'jump' else 'vurus_smash_1' if D['vurus'] in ('smash', 'kill') else 'vurus_clear'), .62), n / FPS, .8)
                if not dus and q['c'] == 1 and t >= D['tDus']: dus = True; koy(yavas(ses('vurus_drop_1'), .8), n / FPS, .3)
            elif q['c'] == 2: kart(im, min(1, (i - k0.index(2)) / 8))
            if i <= ns: im = silme(im, 1 + i / ns)
            if len(K) - i <= ns: im = silme(im, 1 - (len(K) - i) / ns)
            if len(K) - i == ns: koy(hs, n / FPS)
            yaz(im)
    iz[:int(n / FPS * SR)].astype(np.float32).clip(-1, 1).tofile(f'{T}/s.raw')
    subprocess.run(['ffmpeg', '-y', '-v', 'error', '-framerate', str(FPS), '-i', f'{T}/%05d.png', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', f'{T}/s.raw', '-c:v', 'libx264', '-crf', '19', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '128k', '-movflags', '+faststart', '-shortest', out], check=True); print(out, n / FPS, 'sn')
main()
