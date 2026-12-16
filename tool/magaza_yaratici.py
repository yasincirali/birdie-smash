#!/usr/bin/env python3
# Ürün sayfası başlığı (PRODUCT_PAGE_HEADER_ASSET) ve arama sonucu (APP_STORE_SEARCH_RESULTS_ASSET) görselleri, dil dil.
# 2026-12-17 (yasin: "Header ve search result görsellerini de dile göre üret ve ona göre gir").
# Apple ölçüleri (ASC referans verisi, 17 Ara): başlık 3840×1646 yalnız PNG, güvenli alan 1646×661 @ (1097,493);
# arama 3:2, 3840×2560 (JPEG/PNG), güvenli alan 2168×1030 @ (836,765). Saydamlık yok (RGB).
# İçerik: zemin = oyunun yeşil halkalı arena mekânı (mekan_17), güvenli alanda simge + "Birdie Smash" + o dilin mağaza alt başlığı
# (store_listing/<dil>/subtitle.txt, metne dokunulmaz); yanlarda o dilin kendi mağaza karelerinden kesilmiş oyun kareleri
# (HUD yazıları da o dilde). Yazı tipi magaza_gorsel.py ile aynı (Baloo 2 / oyunun Noto'ları). Renkler menu_stil.uss.
#   python3 tool/magaza_yaratici.py [dil ...]   -> store_listing/gorsel/<dil>/yaratici/{baslik.png, arama.jpg}
# Görseller depoya konmaz (büyük); iş akışı (asc-yaratici.yml) yüklemeden önce bu betikle üretir.
import os, sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter

KOK = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RES = os.path.join(KOK, 'unity', 'BirdieSmash', 'Assets', 'Resources')
FONT = os.path.join(RES, 'fonts')
GORSEL = os.path.join(KOK, 'store_listing', 'gorsel')
SS_ZEMIN = (0x1A, 0x12, 0x21)          # mağaza karelerinin zemini (magaza_gorsel.py)
NAVY, NAVY3, SUN, TX = (0x1B, 0x41, 0x97), (0x17, 0x3F, 0x98), (0xFF, 0xC9, 0x3C), (0xFF, 0xFF, 0xFF)
DILLER = ['tr', 'en', 'da', 'id', 'ja', 'ko', 'ms', 'th', 'zh-Hant']
NOTO = {'ja': 'dil/noto_ja.ttf', 'ko': 'dil/noto_ko.ttf', 'zh-Hant': 'dil/noto_zh.ttf', 'th': 'dil/noto_th.ttf'}
KARELER = ('01_smac.jpg', '05_imza.jpg')   # sol: sıçrayan smaç, sağ: imza vuruşu (gün batımı mekânı)


def yazitipi(yol, boy):
    return ImageFont.truetype(os.path.join(FONT, yol), boy)


def sigdir(metin, yol, boy, genislik, en_kucuk=40):
    d = ImageDraw.Draw(Image.new('L', (1, 1)))
    while boy > en_kucuk:
        f = yazitipi(yol, boy)
        if d.textbbox((0, 0), metin, font=f)[2] <= genislik:
            return f
        boy -= 4
    return yazitipi(yol, en_kucuk)


def oyun_karesi(dil, ad):
    """Mağaza ekran görüntüsünden (6.9) yuvarlak köşeli oyun karesini keser."""
    im = Image.open(os.path.join(GORSEL, dil, '6.9', ad)).convert('RGB')
    w, h = im.size
    px = im.load()
    def zemin_mi(x, y):
        r, g, b = px[x, y]
        return abs(r - SS_ZEMIN[0]) + abs(g - SS_ZEMIN[1]) + abs(b - SS_ZEMIN[2]) < 30
    orta = w // 2
    y0 = next(y for y in range(400, h) if not zemin_mi(orta, y) and not zemin_mi(orta, y + 8) and
              not zemin_mi(orta - 300, y + 60))
    y1 = next(y for y in range(h - 1, y0, -1) if not zemin_mi(orta, y))
    x0 = next(x for x in range(0, w) if not zemin_mi(x, (y0 + y1) // 2))
    x1 = next(x for x in range(w - 1, 0, -1) if not zemin_mi(x, (y0 + y1) // 2))
    return im.crop((x0, y0, x1 + 1, y1 + 1))


def telefon(kare, yukseklik, r):
    k = yukseklik / kare.size[1]
    kare = kare.resize((round(kare.size[0] * k), yukseklik), Image.LANCZOS)
    kenar = 10
    W, H = kare.size[0] + 2 * kenar, kare.size[1] + 2 * kenar
    m = Image.new('L', (W, H), 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, W - 1, H - 1), r + kenar, fill=255)
    tel = Image.new('RGB', (W, H), (0x10, 0x18, 0x38))
    im_m = Image.new('L', kare.size, 0)
    ImageDraw.Draw(im_m).rounded_rectangle((0, 0, kare.size[0] - 1, kare.size[1] - 1), r, fill=255)
    tel.paste(kare, (kenar, kenar), im_m)
    return tel, m


def golge_yapistir(tuval, tel, m, xy, yaricap=40):
    g = Image.new('L', tuval.size, 0)
    g.paste(m, (xy[0] + 20, xy[1] + 30))
    g = g.filter(ImageFilter.GaussianBlur(yaricap)).point(lambda v: int(v * 0.55))
    tuval.paste(Image.new('RGB', tuval.size, (0x05, 0x0A, 0x20)), (0, 0), g)
    tuval.paste(tel, xy, m)


def zemin(W, H, bulanik):
    arena = Image.open(os.path.join(RES, 'ui', 'mekan_17.jpg')).convert('RGB')
    k = max(W / arena.size[0], H / arena.size[1])
    arena = arena.resize((round(arena.size[0] * k), round(arena.size[1] * k)), Image.LANCZOS)
    x = (arena.size[0] - W) // 2
    y = (arena.size[1] - H) // 3
    arena = arena.crop((x, y, x + W, y + H)).filter(ImageFilter.GaussianBlur(bulanik))
    # alttan koyu lacivert, ortada yazı için yumuşak koyulaştırma
    kat = Image.new('L', (W, H))
    kd = ImageDraw.Draw(kat)
    for yy in range(H):
        kd.line((0, yy, W, yy), fill=int(70 + 110 * (yy / H) ** 1.3))
    return Image.composite(Image.new('RGB', (W, H), NAVY3), arena, kat)


def simge(boy):
    ik = Image.open(os.path.join(KOK, 'ios', 'Runner', 'Assets.xcassets', 'AppIcon.appiconset',
                                 'Icon-App-1024x1024@1x.png')).convert('RGB').resize((boy, boy), Image.LANCZOS)
    m = Image.new('L', (boy, boy), 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, boy - 1, boy - 1), int(boy * 0.225), fill=255)
    return ik, m


def blok(tuval, dil, kutu, simge_boy, baslik_boy, alt_boy, hiza='orta'):
    """Simge + oyun adı + alt başlık; kutu = güvenli alan (x, y, w, h). Hepsi kutunun içinde kalır."""
    x, y, w, h = kutu
    alt = open(os.path.join(KOK, 'store_listing', dil, 'subtitle.txt'), encoding='utf-8').read().strip()
    fb = sigdir('Birdie Smash', 'Baloo2-ExtraBold.ttf', baslik_boy, w)
    fa = sigdir(alt, NOTO.get(dil, 'Baloo2-ExtraBold.ttf'), alt_boy, w)
    d = ImageDraw.Draw(tuval)
    hb = d.textbbox((0, 0), 'Birdie Smash', font=fb)
    ha = d.textbbox((0, 0), alt, font=fa)
    bosluk1, bosluk2 = int(simge_boy * 0.12), int(baslik_boy * 0.18)
    top = simge_boy + bosluk1 + (hb[3] - hb[1]) + bosluk2 + (ha[3] - ha[1])
    yy = y + (h - top) // 2
    ik, m = simge(simge_boy)
    cx = x + w // 2 if hiza == 'orta' else x
    ix = cx - simge_boy // 2 if hiza == 'orta' else x
    golge_yapistir(tuval, ik, m, (ix, yy), 24)
    yy += simge_boy + bosluk1
    anc = 'mt' if hiza == 'orta' else 'lt'
    d.text((cx, yy - hb[1]), 'Birdie Smash', font=fb, fill=TX, anchor=anc)
    yy += hb[3] - hb[1] + bosluk2
    d.text((cx, yy - ha[1]), alt, font=fa, fill=SUN, anchor=anc)
    return top


def baslik(dil):
    W, H = 3840, 1646
    t = zemin(W, H, 4)
    sol, sag = (oyun_karesi(dil, a) for a in KARELER)
    for kare, cx in ((sol, 560), (sag, W - 560)):
        tel, m = telefon(kare, 1440, 48)
        golge_yapistir(t, tel, m, (cx - tel.size[0] // 2, (H - tel.size[1]) // 2))
    blok(t, dil, (1097, 493, 1646, 661), 250, 170, 92)
    return t


def arama(dil):
    W, H = 3840, 2560
    t = zemin(W, H, 8)
    sx, sy, sw, sh = 836, 765, 2168, 1030
    # Smaç karesi güvenli alanın sağında (dikeyde taşar, kortun ortası içeride); imza karesi güvenli alanın dışında,
    # yalnız geniş ekranda görünen süs. Yazı bloğu güvenli alanın solunda.
    telh = 1560
    tel, m = telefon(oyun_karesi(dil, KARELER[1]), telh, 48)
    golge_yapistir(t, tel, m, (sx + sw + 60, sy + sh // 2 - tel.size[1] // 2), 30)
    tel, m = telefon(oyun_karesi(dil, KARELER[0]), telh, 48)
    x = sx + sw - tel.size[0]
    golge_yapistir(t, tel, m, (x, sy + sh // 2 - tel.size[1] // 2), 30)
    blok(t, dil, (sx, sy, x - sx - 80, sh), 320, 190, 100, hiza='sol')
    return t


def main():
    diller = sys.argv[1:] or DILLER
    for dil in diller:
        od = os.path.join(GORSEL, dil, 'yaratici')
        os.makedirs(od, exist_ok=True)
        b = baslik(dil); assert b.size == (3840, 1646) and b.mode == 'RGB'
        b.save(os.path.join(od, 'baslik.png'), optimize=True)
        a = arama(dil); assert a.size == (3840, 2560) and a.mode == 'RGB'
        a.save(os.path.join(od, 'arama.jpg'), quality=92, optimize=True)
        print(dil, 'ok')


if __name__ == '__main__':
    main()
