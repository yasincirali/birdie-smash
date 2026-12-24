# Önce/sonra levhası ve yan yana ağır çekim. python3 levha.py eski.mp4 yeni(mp4 veya kare klasörü) efekt_meta.txt grup_ad cikti_oneki "Başlık" [vurus_kaydirma,...] [yarim_en]
# Kırpma temas noktasını ortalar; iki yanda aynı kare ve aynı kırpma kullanılır.
import sys, os, glob, subprocess, numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from onizle import video
FT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../unity/BirdieSmash/Assets/Resources/fonts/')
def oku(y): return video(y) if y.endswith('.mp4') else [np.asarray(Image.open(f)) for f in sorted(glob.glob(y + '/*.jpg'))]
def meta(y, ad):
    o = []
    for l in open(y):
        p = l.split()
        if p[0] == ad: f = list(map(float, p[2:])); o.append((np.array(f[:16]).reshape(4, 4), np.array(f[16:34]).reshape(6, 3), int(f[34]), int(f[35]), int(f[36])))
    return o
def temas(M):
    """vuruşun karesi ve dünyadaki yeri: temas sayacı artan ya da top düşen ilk kare"""
    for i in range(1, len(M)):
        if M[i][2] > M[0][2]: return i, M[i][1][2]
        if M[i][3] > M[0][3]: return i, M[i][1][3]
        if M[i][4] and not M[0][4]: return i, M[i][1][0]
    return 0, M[0][1][0]
def ekran(m, p, W, H): q = m @ np.append(p, 1); return (q[0] / q[3] * .5 + .5) * W, (.5 - q[1] / q[3] * .5) * H
if __name__ == '__main__':
    ey, yy, my, ad, ck, bas = sys.argv[1:7]; kay = [int(x) for x in sys.argv[7].split(',')] if len(sys.argv) > 7 else [1, 4, 8, 14]; ye = int(sys.argv[8]) if len(sys.argv) > 8 else 230
    E, Y, M = oku(ey), oku(yy), meta(my, ad); H, W = E[0].shape[:2]; n0, p = temas(M); x, y = ekran(M[n0][0], p, W, H); yb = int(ye * 1.2)
    x = int(np.clip(x, ye, W - ye)); y = int(np.clip(y, yb, H - yb)); kr = (x - ye, y - yb, x + ye, y + yb); fb = ImageFont.truetype(FT + 'BarlowCondensed-ExtraBoldItalic.ttf', 46); fk = ImageFont.truetype(FT + 'Nunito-Bold.ttf', 25)
    kw, kh = 340, 408; L = 120; o = Image.new('RGB', (L + len(kay) * (kw + 8), 74 + 2 * (kh + 8)), (16, 22, 40)); d = ImageDraw.Draw(o); d.text((16, 10), bas, font=fb, fill=(249, 210, 114)); son = min(len(E), len(Y)) - 1
    for r, (V, et) in enumerate(((E, 'Şimdi'), (Y, 'Yeni'))):
        d.text((16, 74 + r * (kh + 8) + kh // 2 - 18), et, font=fk, fill=(255, 255, 255) if r == 0 else (201, 238, 75))
        for i, k in enumerate(kay): o.paste(Image.fromarray(V[min(n0 + k, son)]).crop(kr).resize((kw, kh), Image.LANCZOS), (L + i * (kw + 8), 74 + r * (kh + 8)))
    o.save(ck + '_levha.jpg', quality=92)
    vw, vh = 540, 648; f = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{vw * 2 + 8}x{vh + 60}', '-r', '15', '-i', '-', '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', ck + '.mp4'], stdin=subprocess.PIPE)
    for k in range(max(0, n0 - 6), son + 1):
        a = Image.new('RGB', (vw * 2 + 8, vh + 60), (16, 22, 40)); g = ImageDraw.Draw(a); g.text((14, 12), 'Şimdi', font=fk, fill=(255, 255, 255)); g.text((vw + 22, 12), 'Yeni', font=fk, fill=(201, 238, 75))
        for r, V in enumerate((E, Y)): a.paste(Image.fromarray(V[k]).crop(kr).resize((vw, vh), Image.LANCZOS), (r * (vw + 8), 60))
        f.stdin.write(a.tobytes())
    f.stdin.close(); f.wait(); print(ad, 'temas karesi', n0, 'yer', x, y, 'kare', son + 1)
