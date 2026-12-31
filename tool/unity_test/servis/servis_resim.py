# Servisin yerel önizlemesi: kare şeridi ve on açı (yönerge §18). Kareleri ServisYonOlc "kare" modu çizer; Unity çıktısı DEĞİLDİR.
#   servis_resim.py <çıktı klasörü> serit|aci [tur=kisa] [k=v ...]      (önce servis_olc.sh bir kez koşmuş olmalı)
import json, os, subprocess, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.abspath(HERE + '/../../..'); T = os.environ.get('CIKTI', os.environ.get('TMPDIR', '/tmp') + '/birdie_servis')
AD = dict(kisa='Backhand kısa', flick='Backhand flick', yuksek='Forehand uzun', kisa_fh='Forehand kısa (kapalı)')
YESIL, SARI, KIRMIZI, CAM, TURUNCU, BEYAZ = (90, 240, 115), (255, 217, 64), (255, 90, 77), (64, 242, 255), (255, 153, 38), (255, 255, 255)
def yazi(n):
    for f in ('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', '/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf'):
        if os.path.exists(f): return ImageFont.truetype(f, n)
    return ImageFont.load_default(n)
def kareler(tur, kam, w, h, once, son, ek=(), bin_=None, repo=None):
    f = f'{T}/kare_{os.getpid()}_{tur}_{os.path.basename(repo or "yeni")}.rgb'; a = [bin_ or T + '/bin/servis_yon_olc', 'kare', 'repo=' + (repo or REPO), f'veri={T}/veri', 'tur=' + tur, 'kam=' + ','.join(kam), f'w={w}', f'h={h}', f'once={once}', f'son={son}', 'cik=' + f, *ek]
    r = subprocess.run(a, capture_output=True, text=True)
    if r.returncode: sys.exit(r.stderr[-1500:])
    B = np.fromfile(f, np.uint8).reshape(-1, len(kam), h, w, 3); os.remove(f); J = [json.loads(l) for l in r.stdout.splitlines() if l.startswith('{')]
    return B, [J[i:i + len(kam)] for i in range(0, len(J), len(kam))]
def ciz(im, j, iz=None, sayi=True):
    # iskelet beyaz, sap ve kafa turuncu, tel normali yeşil (temasta sapmaya göre renk), topun çıkış yönü camgöbeği, raket kafasının izi turuncu
    d = ImageDraw.Draw(im); W, H = im.size; P = lambda p: None if p is None else (p[0] * W, p[1] * H)
    def cz(a, b, c, k=2):
        if a and b: d.line([P(a), P(b)], fill=c, width=k)
    s = j['iskelet']
    for a, b in ((0, 1), (1, 2), (3, 4), (4, 5), (6, 7), (7, 8), (9, 10), (10, 11), (0, 3), (6, 9), (12, 13), (13, 14)): cz(s[a], s[b], BEYAZ, 2)
    if iz: [cz(iz[i], iz[i + 1], TURUNCU, 2) for i in range(len(iz) - 1)]
    cz(*j['grip'], YESIL, 3); cz(j['grip'][1], j['kafaUc'][0], TURUNCU, 3); cz(j['kafaUc'][2], j['kafaUc'][3], TURUNCU); cz(j['kafaUc'][0], j['kafaUc'][1], TURUNCU)
    r = YESIL if j['yuz'] <= 5 else SARI if j['yuz'] <= 10 else KIRMIZI
    cz(j['temas'], j['cikis'], CAM, 3); cz(j['orta'], j['normal'], r if j['d'] == 0 else TURUNCU, 3); cz(*j['sinir'], YESIL, 2)
    if sayi and j['d'] == 0: d.text((6, H - 20), f"yüz {j['yuz']}°  dirsek {j['dirsek']}°  tüyün tepesi {j['topUst']} m", fill=r, font=yazi(13))
def kaydet(satir, ad):
    w = max(sum(i.width for i in s) for s in satir); h = sum(s[0].height for s in satir); O = Image.new('RGB', (w, h + 22), (16, 22, 28)); y = 0
    for s in satir:
        x = 0
        for i in s: O.paste(i, (x, y)); x += i.width
        y += s[0].height
    ImageDraw.Draw(O).text((8, h + 3), 'Yerel önizleme (oyunun kendi animasyon kodu). Unity görüntüsü değildir.', fill=(200, 205, 210), font=yazi(13)); O.save(ad, quality=90); print(ad, O.size)
def main():
    cik, ne = sys.argv[1], sys.argv[2]; k = dict(a.split('=', 1) for a in sys.argv[3:]); tur = k.pop('tur', 'kisa'); ek = [f'{a}={b}' for a, b in k.items()]; os.makedirs(cik, exist_ok=True); w = 300
    if ne == 'serit':   # sekiz an, üç açı; alt satır ölçüm çizimiyle
        an = dict(kisa=(-18, -10, -6, -3, -1, 0, 3, 12), flick=(-18, -10, -6, -3, -1, 0, 3, 12), kisa_fh=(-24, -18, -12, -6, -2, 0, 4, 14)).get(tur, (-38, -30, -20, -10, -4, 0, 5, 16)); B, J = kareler(tur, ('Side2', 'Back', 'Front'), w, w, 40, 24, ek + ['file=0']); S = []
        for c in range(4):
            s = []
            for n in an:
                i = next(q for q, j in enumerate(J) if j[0]['d'] == n); im = Image.fromarray(B[i][c % 3].copy())
                if c == 3: ciz(im, J[i][0], [J[q][0]['orta'] for q in range(i + 1)])
                if c == 0: ImageDraw.Draw(im).text((6, 5), 'TEMAS' if n == 0 else f'{n * 1000 // 60:+d} ms', fill=SARI, font=yazi(15))
                s.append(im)
            S.append(s)
        kaydet(S, f'{cik}/{tur}_serit.jpg')
    elif ne == 'aci':   # temas anı, on kamera
        K = ('Front', 'Side', 'Back', 'Top', 'Isometric', 'Grip', 'Foot', 'Impact', 'Release', 'Court'); B, J = kareler(tur, K, 380, 380, 0, 0, ek + ['file=0']); I = []
        for c, a in enumerate(K): im = Image.fromarray(B[0][c].copy()); ImageDraw.Draw(im).text((6, 5), a, fill=SARI, font=yazi(16)); I.append(im)
        kaydet([I[:5], I[5:]], f'{cik}/{tur}_acilar.jpg')
if __name__ == '__main__': main()
