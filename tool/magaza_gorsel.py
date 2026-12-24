#!/usr/bin/env python3
# Mağaza görselleri adım 1 (2026-10-29, Ar-Ge 27 Eki madde 1): ekran turunun mağaza kipi karelerinden (Game/MagazaTuru.cs,
# CI: ekran-sonuc/rN/magaza/) App Store görselleri üretir. Başlık yazısı burada eklenir, Unity'de değil: metin değişince
# oyun yeniden derlenmez, iki dil aynı karenin üstüne yazılır.
#   python3 tool/magaza_gorsel.py <kare klasörü> [çıktı = store_listing/gorsel] [--reklamsiz]
# Çıktı: <çıktı>/<dil>/<boy>/<NN>_<ad>.jpg, boy 6.9 (1320×2868) ve 6.5 (1284×2778). JPEG %92: PNG kare başı ~4 MB, depo
# büyümesin; App Store ikisini de kabul eder, saydamlık yok.
# Yerleşim: üstte Gün Batımı zemini (#1A1221, menüyle aynı) üstünde başlık (Baloo 2 ExtraBold, 2026-10-29 Tüycükler, oyunun
# başlık yazısı) ve güneş turuncusu çizgi; altta oyun karesi %80 ölçekte, yuvarlak köşeli. Kare kırpılmaz: HUD (skor,
# ralli) okunur kalır.
# 6,5": aynı tuval 1284 genişliğe ölçeklenir (yükseklik 2790), ortadan 2778'e kırpılır (en-boy farkı %0,4; yalnız zemin
# kırpılır, kare ve başlık değil).
# Smaç sahnesinin iki adayı (_a, _b) vardır; SECIM'de hangisi kullanılacağı yazılır (gözle seçilir).
import os, sys
from PIL import Image, ImageDraw, ImageFont

KOK = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FONT = os.path.join(KOK, 'unity', 'BirdieSmash', 'Assets', 'Resources', 'fonts')
ZEMIN, GUNES, YAZI = (0x1A, 0x12, 0x21), (0xFF, 0xA0, 0x4D), (0xF3, 0xEA, 0xEE)
W, H = 1320, 2868
SECIM = {'01_smac': '01_smac_a'}
# 2026-12-14 (mağaza sayfası işi, profil değerlendirmesi A2–A5): dokuz dil, yedi kare. Sıra App Store'daki sıradır; ilk üçü
# aramada görünür, bu yüzden en güçlü iki söz (maçta reklam yok, online eşit güç) ilk üçte. Çıktı adı sıra numarasıyla başlar.
# [REKLAM] işaretli başlık reklam düzenine bağlı: maç içine reklam girerse REKLAMSIZ_02 kullanılır (--reklamsiz).
SIRA = ['01_smac', '02_ralli', '06_oyna', '03_kariyer', '05_imza', '04_karakter', '07_atolye']
DILLER = ['tr', 'en', 'id', 'ms', 'da', 'ja', 'ko', 'zh', 'th']
KLASOR = {'zh': 'zh-Hant'}  # oyun içi kod zh, mağaza klasörü zh-Hant
BASLIK = {
    '01_smac': {'tr': 'Tek parmakla kaydır,\nsıçra ve smaçla', 'en': 'Swipe with one finger.\nJump and smash.',
                'id': 'Usap satu jari,\nlompat dan smash', 'ms': 'Leret satu jari,\nlompat dan smash',
                'da': 'Swipe med én finger,\nhop og smash', 'ja': '指一本でスワイプ\nジャンプしてスマッシュ',
                'ko': '한 손가락으로 스와이프\n점프하고 스매시', 'zh': '一指滑動\n跳起殺球', 'th': 'ปัดด้วยนิ้วเดียว\nกระโดดแล้วสแมช'},
    '02_ralli': {'tr': 'Maçın ortasında\nreklam yok', 'en': 'No ads in\nthe middle of a match',
                 'id': 'Tanpa iklan\nsaat bertanding', 'ms': 'Tiada iklan\nsemasa perlawanan',
                 'da': 'Ingen reklamer\nmidt i kampen', 'ja': '試合中に\n広告なし',
                 'ko': '경기 중에는\n광고 없음', 'zh': '比賽中\n沒有廣告', 'th': 'ไม่มีโฆษณา\nระหว่างแมตช์'},
    '06_oyna': {'tr': "Online'da herkes\neşit güçte", 'en': 'Online, everyone\nhas equal power',
                'id': 'Online, semua\npunya kekuatan sama', 'ms': 'Dalam talian, semua\nsama kuat',
                'da': 'Online har alle\nlige meget kraft', 'ja': 'オンラインは\n全員同じパワー',
                'ko': '온라인에선 모두\n같은 파워', 'zh': '線上對戰\n人人實力相同', 'th': 'ออนไลน์\nทุกคนพลังเท่ากัน'},
    '03_kariyer': {'tr': 'İnternetsiz kariyer:\n8 tur, 48 maç', 'en': 'Offline career:\n8 tours, 48 matches',
                   'id': 'Karier tanpa internet:\n8 tur, 48 laga', 'ms': 'Kerjaya tanpa internet:\n8 jelajah, 48 perlawanan',
                   'da': 'Karriere uden net:\n8 ture, 48 kampe', 'ja': 'オフラインで遊べる\n8ツアー・48試合',
                   'ko': '오프라인 커리어\n투어 8개, 경기 48개', 'zh': '離線生涯模式\n8站巡迴、48場比賽', 'th': 'อาชีพแบบออฟไลน์\n8 ทัวร์ 48 แมตช์'},
    # İmza vuruşu yalnız tur patronlarında var (Core/Imza.cs), bu yüzden yazı patronlardan söz eder.
    '05_imza': {'tr': 'Tur patronlarının\nimza vuruşunu oku', 'en': "Read the tour bosses'\nsignature shots",
                'id': 'Baca pukulan khas\npara bos tur', 'ms': 'Baca pukulan istimewa\nbos jelajah',
                'da': 'Læs turnébossernes\nsignaturslag', 'ja': 'ツアーボスの\n得意ショットを読め',
                'ko': '투어 보스의\n시그니처 샷을 읽어라', 'zh': '看穿巡迴頭目的\n招牌球', 'th': 'อ่านช็อตเด็ด\nของบอสประจำทัวร์'},
    '04_karakter': {'tr': 'Oyuncunu\nbaştan giydir', 'en': 'Dress your player\nyour way',
                    'id': 'Dandani pemainmu\nsesukamu', 'ms': 'Gayakan pemain\nikut citarasa',
                    'da': 'Klæd din spiller\npå som du vil', 'ja': '選手を\n自由に着せ替え',
                    'ko': '내 선수를\n마음대로 꾸미기', 'zh': '隨心打扮\n你的球員', 'th': 'แต่งตัวนักกีฬา\nในแบบของคุณ'},
    '07_atolye': {'tr': 'Raketini ve\ntelini ayarla', 'en': 'Tune your racket\nand strings',
                  'id': 'Atur raket\ndan senarnya', 'ms': 'Laraskan raket\ndan talinya',
                  'da': 'Indstil ketsjer\nog strenge', 'ja': 'ラケットと\nガットを調整',
                  'ko': '라켓과 스트링\n세팅하기', 'zh': '調整球拍\n與線材', 'th': 'ปรับแร็กเก็ต\nและเอ็น'},
}
REKLAMSIZ_02 = {'tr': 'Gerçek kort,\nuzun ralliler', 'en': 'Real court,\nlong rallies', 'id': 'Lapangan nyata,\nreli panjang',
                'ms': 'Gelanggang sebenar,\nrali panjang', 'da': 'Rigtig bane,\nlange dueller', 'ja': '本格コートで\n長いラリー',
                'ko': '실감 나는 코트,\n긴 랠리', 'zh': '真實球場\n長距離來回', 'th': 'คอร์ตสมจริง\nแรลลียาว'}
YAZITIPI = {'ja': 'dil/noto_ja.ttf', 'ko': 'dil/noto_ko.ttf', 'zh': 'dil/noto_zh.ttf', 'th': 'dil/noto_th.ttf'}

def yuvarla(im, r):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).rounded_rectangle((0, 0, im.size[0] - 1, im.size[1] - 1), r, fill=255)
    out = Image.new('RGB', im.size, ZEMIN); out.paste(im, (0, 0), m); return out, m

def yazitipi(dil, metin):
    # Baloo 2 Latin'i taşır (Türkçe, Danca dahil); Asya dilleri oyunun kırpılmış Noto dosyalarıyla yazılır (UI ile aynı).
    yol = os.path.join(FONT, YAZITIPI.get(dil, 'Baloo2-ExtraBold.ttf'))
    boy = 132 if dil not in YAZITIPI else 116
    while boy > 70:
        f = ImageFont.truetype(yol, boy); d = ImageDraw.Draw(Image.new('L', (1, 1)))
        if d.multiline_textbbox((0, 0), metin, font=f, spacing=10)[2] <= W - 120: return f
        boy -= 6
    return f

def tuval(kare, metin, dil='tr'):
    c = Image.new('RGB', (W, H), ZEMIN); d = ImageDraw.Draw(c)
    f = yazitipi(dil, metin)
    ust = 150; d.multiline_text((W // 2, ust), metin, font=f, fill=YAZI, anchor='ma', align='center', spacing=10)
    # Alt kenar çizilen piksellerden ölçülür: kırpılmış Noto dosyalarının satır ölçüleri kutuyu kısa gösteriyor, çizgi yazıya değiyordu.
    iz = Image.new('L', (W, H)); ImageDraw.Draw(iz).multiline_text((W // 2, ust), metin, font=f, fill=255, anchor='ma', align='center', spacing=10)
    alt = iz.getbbox()[3]
    d.rounded_rectangle((W // 2 - 70, alt + 40, W // 2 + 70, alt + 52), 6, fill=GUNES)
    y0 = alt + 110; kh = H - y0 - 70; k = kh / kare.size[1]; kw = int(kare.size[0] * k)
    kare = kare.convert('RGB').resize((kw, kh), Image.LANCZOS); kare, m = yuvarla(kare, 56)
    c.paste(kare, ((W - kw) // 2, y0), m); return c

def main():
    if len(sys.argv) < 2: print(__doc__ or 'kullanım: magaza_gorsel.py <kare klasörü> [çıktı]'); sys.exit(2)
    dst = os.path.join(KOK, 'store_listing', 'gorsel'); n = 0
    args = [a for a in sys.argv[1:] if not a.startswith('--')]
    src = args[0]; dst = args[1] if len(args) > 1 else dst; reklamsiz = '--reklamsiz' in sys.argv
    for dil in DILLER:
        for i, sahne in enumerate(SIRA, 1):
            b = REKLAMSIZ_02 if (reklamsiz and sahne == '02_ralli') else BASLIK[sahne]
            ad = SECIM.get(sahne, sahne); p = os.path.join(src, f'{dil}_{ad}.png')
            if not os.path.exists(p): p = os.path.join(src, f'{dil}_{ad}_yok.png')
            if not os.path.exists(p): print('YOK:', dil, sahne); continue
            kare = Image.open(p)
            if kare.size != (W, H): print(f'UYARI {dil}_{ad}: kare {kare.size}, beklenen {(W, H)}')
            c = tuval(kare, b[dil], dil)
            for boy, (bw, bh) in (('6.9', (W, H)), ('6.5', (1284, 2778))):
                o = c if boy == '6.9' else c.resize((bw, round(H * bw / W)), Image.LANCZOS)
                if o.size[1] != bh: t = (o.size[1] - bh) // 2; o = o.crop((0, t, bw, t + bh))
                od = os.path.join(dst, KLASOR.get(dil, dil), boy); os.makedirs(od, exist_ok=True)
                o.save(os.path.join(od, f'{i:02d}_{sahne[3:]}.jpg'), quality=92, optimize=True); n += 1
    print(n, 'görsel →', dst)

if __name__ == '__main__':
    main()
