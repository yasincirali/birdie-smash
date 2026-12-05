#!/usr/bin/env python3
# Mağaza görselleri adım 1 (2026-10-29, Ar-Ge 27 Eki madde 1): ekran turunun mağaza kipi karelerinden (Game/MagazaTuru.cs,
# CI: ekran-sonuc/rN/magaza/) App Store görselleri üretir. Başlık yazısı burada eklenir, Unity'de değil: metin değişince
# oyun yeniden derlenmez, iki dil aynı karenin üstüne yazılır.
#   python3 tool/magaza_gorsel.py <kare klasörü> [çıktı = store_listing/gorsel]
# Çıktı: <çıktı>/<dil>/<boy>/<NN>_<ad>.jpg, boy 6.9 (1320×2868) ve 6.5 (1284×2778). JPEG %92: PNG kare başı ~4 MB, depo
# büyümesin; App Store ikisini de kabul eder, saydamlık yok.
# Yerleşim (2026-12-04, yasin: "maç içi dikkat çekici görseller"; menüler 22 Kas'ta Stadyum Pop mavisine geçti): zemin oyunun
# --ink mavisi (#2659BE → #163C8E, docs/arayuz_tasarim_dili.md §8), başlık Baloo 2 ExtraBold beyaz, altında --sun çizgisi (tek vurgu).
# Maç sahneleri "tam": kare tuval genişliğinde, alttan taşar (yalnız güç çubuğunun altı kırpılır); oyuncular ve kort %25 büyük
# görünür. Menü sahneleri "kart": kare %80, yuvarlak köşeli, kırpılmaz (sekme çubuğu yarım kalmasın). Eski Gün Batımı düzeni kalktı.
# Kare uydurulmaz, yalnız ölçeklenir/kırpılır (Apple 2.3.3: gerçek uygulama görüntüsü).
# 6,5": aynı tuval 1284 genişliğe ölçeklenir (yükseklik 2790), ortadan 2778'e kırpılır (en-boy farkı %0,4).
# Smaç sahnesinin adayları (_a/_b, alçak kamerada _06_smac_alcak_a/_b) vardır; SECIM dil başına hangisi (gözle seçilir).
import os, sys
from PIL import Image, ImageDraw, ImageFont

KOK = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FONT = os.path.join(KOK, 'unity', 'BirdieSmash', 'Assets', 'Resources', 'fonts')
UST, ALT, GUNES, YAZI, KENAR = (0x26, 0x59, 0xBE), (0x16, 0x3C, 0x8E), (0xFF, 0xC9, 0x3C), (0xFF, 0xFF, 0xFF), (0x14, 0x24, 0x4F)
ZEMIN = ALT
W, H = 1320, 2868
# 2026-12-05 (yasin: "en eğlenceli, en ilgi çekici hâller; Tüy kazanma anı, en garip skinler"; iPhone + iPad birlikte çıkıyor):
# sıra = mağazada görünme sırası. (çıktı adı, kare adı, tam mı). Kare adayları gözle seçildi (r353/r361-363); SECIM dil/cihaz
# başına farklı adayı verir. iPad 13" (2064×2752) aynı düzen, kareler mağaza turunun "ipad_" geçişinden.
SAHNE = [('01_smac', '01_smac_a', True), ('02_zafer', '07_zafer_kart', False), ('03_garip', '09_garip_tam', False), ('04_mekan', '08_mekan', True),
         ('05_imza', '05_imza', True), ('06_kariyer', '03_kariyer', False), ('07_ralli', '02_ralli', True)]
SECIM = {}
BASLIK = {
    '01_smac':    {'tr': 'Sıçra, smaçla,\nsayıyı bitir',         'en': 'Jump. Smash.\nWin the point.'},
    '02_zafer':   {'tr': 'Kazan, Tüy topla,\nseviye atla',        'en': 'Win, earn Feathers,\nlevel up'},
    '03_garip':   {'tr': 'En garip görünümleri\ndene',            'en': 'Try on the\nweirdest looks'},
    '04_mekan':   {'tr': 'Dünya turunda\nşehir şehir oyna',       'en': 'Play city to city\non the world tour'},
    '05_imza':    {'tr': 'Her rakibin bir\nimza vuruşu var',      'en': 'Every rival has a\nsignature shot'},
    '06_kariyer': {'tr': 'Yerel salondan\nDünya Finallerine',     'en': 'From the local hall\nto the World Finals'},
    '07_ralli':   {'tr': 'Uzun ralliler,\ncoşan tribünler',       'en': 'Long rallies,\nroaring crowds'},
}
BOY = {'iphone': ((1320, 2868), (('6.9', (1320, 2868)), ('6.5', (1284, 2778)))), 'ipad': ((2064, 2752), (('ipad13', (2064, 2752)),))}

def zemin():
    c = Image.new('RGB', (W, H)); d = ImageDraw.Draw(c)
    for y in range(H): t = y / (H - 1); d.line([(0, y), (W, y)], fill=tuple(round(UST[i] + (ALT[i] - UST[i]) * t) for i in range(3)))
    return c

def baslik(c, metin):
    d = ImageDraw.Draw(c); f = ImageFont.truetype(os.path.join(FONT, 'Baloo2-ExtraBold.ttf'), 132 if W < 2000 else 168)
    ust = 150; d.multiline_text((W // 2, ust), metin, font=f, fill=YAZI, anchor='ma', align='center', spacing=6)
    alt = d.multiline_textbbox((W // 2, ust), metin, font=f, anchor='ma', align='center', spacing=6)[3]
    d.rounded_rectangle((W // 2 - 70, alt + 36, W // 2 + 70, alt + 50), 7, fill=GUNES); return alt + 50

def maske(w, h, r, alt_acik=False):
    m = Image.new('L', (w, h), 0); ImageDraw.Draw(m).rounded_rectangle((0, 0, w - 1, h - 1 + (r * 2 if alt_acik else 0)), r, fill=255); return m

def tuval(kare, metin, tam):
    c = zemin(); y0 = baslik(c, metin); kare = kare.convert('RGB')
    if tam:   # tuval genişliği, alttan taşar
        y0 += 80; k = kare.resize((W, round(kare.size[1] * W / kare.size[0])), Image.LANCZOS).crop((0, 0, W, H - y0))
        c.paste(k, (0, y0), maske(W, H - y0, 64, True)); return c
    y0 += 70; kh = H - y0 - 70; kw = round(kare.size[0] * kh / kare.size[1])
    k = kare.resize((kw, kh), Image.LANCZOS); x0 = (W - kw) // 2
    ImageDraw.Draw(c).rounded_rectangle((x0 - 5, y0 - 5, x0 + kw + 4, y0 + kh + 4), 61, fill=KENAR)
    c.paste(k, (x0, y0), maske(kw, kh, 56)); return c

def main():
    global W, H
    if len(sys.argv) < 2: print('kullanım: magaza_gorsel.py <kare klasörü> [çıktı]'); sys.exit(2)
    src = sys.argv[1]; dst = sys.argv[2] if len(sys.argv) > 2 else os.path.join(KOK, 'store_listing', 'gorsel'); n = 0
    for cihaz, ((W, H), boylar) in BOY.items():
        on = 'ipad_' if cihaz == 'ipad' else ''
        for dil in ('tr', 'en'):
            for sahne, kare_ad, tam in SAHNE:
                ad = SECIM.get((cihaz, dil, sahne), kare_ad); p = os.path.join(src, f'{on}{dil}_{ad}.png')
                if not os.path.exists(p): print('YOK:', cihaz, dil, sahne); continue
                kare = Image.open(p)
                if kare.size != (W, H): print(f'UYARI {on}{dil}_{ad}: kare {kare.size}, beklenen {(W, H)}')
                c = tuval(kare, BASLIK[sahne][dil], tam)
                for boy, (bw, bh) in boylar:
                    o = c if (bw, bh) == (W, H) else c.resize((bw, round(H * bw / W)), Image.LANCZOS)
                    if o.size[1] != bh: t = (o.size[1] - bh) // 2; o = o.crop((0, t, bw, t + bh))
                    od = os.path.join(dst, dil, boy); os.makedirs(od, exist_ok=True)
                    o.save(os.path.join(od, f'{sahne}.jpg'), quality=92, optimize=True); n += 1
    print(n, 'görsel →', dst)

if __name__ == '__main__':
    main()
