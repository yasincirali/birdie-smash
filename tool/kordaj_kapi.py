#!/usr/bin/env python3
"""Rakip raketi "içi beyaz" kapısı (2026-12-14, yasin: "rakibin raketinin içi beyaz gözüküyor, bunu çözmüştük ama
yeniden başımıza geldi; best-practice çözüm, kalıcı olsun").

30 Eki ve 14 Kas'ta (#104) düzeltilen hata geri geldi, çünkü düzeltmeyi koruyan hiçbir şey yoktu ve asıl nedenlerden ikisi
(salınım izinin en yeni ucu teller üstünde tam genişlikte eklemeli beyaz; imza küresinin rengi _TintColor yerine _Color'a
yazılıyor) hiç ele alınmamıştı. Bu kapı iki yerde koşar:

  1) PR CI (ci.yml, Unity'siz): kaynak kuralları. Biri bozulursa iş kırmızı ve hangi kuralın neden var olduğu yazılır.
       python3 tool/kordaj_kapi.py
  2) Ekran turu (unity-ekran.yml, `ekran/kisa-kordaj-*` dalı): Game/EkranTuruKordaj.cs'nin ölçtüğü kordaj.txt. Her fazda
     (iPhone çözünürlüğü MSAA 4, orta MSAA 2, düşük MSAA yok, izsiz) rakip raketi kafa içinin "beyaz" örnek oranı
     BEYAZ_TAVAN'ı geçerse ya da kordaj şerit yolunda değilse iş kırmızı.
       python3 tool/kordaj_kapi.py --olcum <kordaj.txt>

15 Ara (yasin, TestFlight'ta: "hâlâ raket kafası tamamen beyaz oluyor bazen", "sadece takipte oluyor"): vuruştan sonraki
takip anında raket yavaşlayıp geri dönerken iz kısalır, tam genişlikteki kısmı kafanın üstüne düşer ve geri gelen kafa
kendi izinin içinden geçer; iki kat eklemeli beyaz kafayı tamamen beyaz gösterir. Kalıcı çözüm: rakibin kafa elipsi stencil
bitini yazar (Birdie/KafaMaske), iz gölgelendiricisi (Birdie/Iz) o bitin olduğu piksele çizmez. Hareket ne olursa olsun iz
kafanın ekran alanına giremez. Ölçümde artık `takip` ve `takip_dusuk` fazları var: kariyer rakibiyle (Tur 3) yalnız takip
kareleri sayılır ve hiçbir örnekte kafanın yarısından fazlası dolu beyaz (dolu_oran) olamaz.

16 Ara: takipte kalan tam beyaz kafa (r400/r401, izsiz de aynı) aldatma hazırlığının renksiz ışık küresiydi. Yasin'in seçimi
("Renkli halka yap"): aldatmada küre çizilmez, çerçevenin dışında Aldatma.RENK bir halka ve o renkte nokta ışık yanar.
"""
import pathlib
import re
import sys

KOK = pathlib.Path(__file__).resolve().parent.parent
GAME = KOK / "unity/BirdieSmash/Assets/BirdieSmash/Game"
SHADER = KOK / "unity/BirdieSmash/Assets/Resources/shader/BirdieKordaj.shader"
IZ_SHADER = KOK / "unity/BirdieSmash/Assets/Resources/shader/BirdieIz.shader"
MASKE_SHADER = KOK / "unity/BirdieSmash/Assets/Resources/shader/BirdieKafaMaske.shader"
BEYAZ_TAVAN = 0.05   # örneklerin en çok %5'inde kafa içinin %25'inden fazlası beyaz (dY ≥ .15) olabilir


def oku(p: pathlib.Path) -> str:
    return p.read_text(encoding="utf-8")


def kaynak() -> list:
    h = []

    def kural(kosul: bool, neden: str):
        if not kosul:
            h.append(neden)

    pv, gr, kit = oku(GAME / "PlayerView.cs"), oku(GAME / "GameRoot.cs"), oku(GAME / "Kit.cs")
    kd = oku(GAME / "Kordaj.cs") if (GAME / "Kordaj.cs").exists() else ""
    rs = oku(GAME / "RaketSekil.cs")

    # Kordaj: gölgelendirici Resources'ta (build'e kendiliğinden girer), adı ve yolu Kordaj.cs ile aynı.
    kural(SHADER.exists(), "Resources/shader/BirdieKordaj.shader yok: uzak kordaj eski alfa tahminine düşer")
    if SHADER.exists():
        kural('Shader "Birdie/Kordaj"' in oku(SHADER), "BirdieKordaj.shader'ın adı \"Birdie/Kordaj\" değil (Kordaj.SHADER_AD)")
        kural("ZWrite Off" in oku(SHADER), "kordaj gölgelendiricisi derinlik yazıyor: arkadaki top/kort tellerin arasından görünmez")
    kural('SHADER_YOL = "shader/BirdieKordaj"' in kd, "Kordaj.SHADER_YOL Resources/shader/BirdieKordaj ile eşleşmiyor")
    kural('SHADER_AD = "Birdie/Kordaj"' in kd, "Kordaj.SHADER_AD gölgelendirici adıyla eşleşmiyor")
    kural("public static Mesh KordajAgi(" in rs, "RaketSekil.KordajAgi (tel şeritleri) yok")
    m = re.search(r"RENK = new Color\([^)]*?([.\d]+)f\);", kd)
    kural(m is not None and float(m.group(1)) <= 0.3, "Kordaj.RENK alfası .3'ü geçiyor: uzak kordaj pusu koyu arka planda beyaz disk gibi okunur (r392)")
    kural(re.search(r"public void KordajSeyrek\(\)\s*\{\s*KafaMaskeKur\(\);\s*if \(KordajSerit\(\)\) return;", pv) is not None,
          "KordajSeyrek önce kafa maskesini (KafaMaskeKur), sonra şerit yolunu (KordajSerit) kurmuyor")
    # Maçtaki rakip kurulduğu satırda kordajı alır (tek yer).
    kural(re.search(r"op = PlayerView\.Build\([^;]*\);\s*op\.KordajSeyrek\(\);", gr) is not None,
          "GameRoot: rakip PlayerView.Build'den hemen sonra KordajSeyrek almıyor (rakip teller yakın plan malzemesiyle çizilir)")
    kural(len(re.findall(r"op = PlayerView\.Build\(", gr)) == 1, "GameRoot: rakip birden fazla yerde kuruluyor; her yer KordajSeyrek almalı")
    m = re.search(r"SEYREK_MAX = ([.\d]+)f", pv)
    kural(m is not None and float(m.group(1)) <= 0.45, "SEYREK_MAX .45'i geçiyor (yedek yol): uzak teller dolu disk olur")

    # Salınım izi raketin arkasında kalır.
    kural(re.search(r"YayGenislik\(float w\)\s*\{\s*return new AnimationCurve\(new Keyframe\(0, 0\)", pv) is not None,
          "YayGenislik en yeni uçta 0 genişlikle başlamıyor: iz kordajın üstüne çizilir")
    for g in re.findall(r"yay\.widthCurve = ([^;]+);", pv):
        kural(g.strip().startswith("YayGenislik("), "yay.widthCurve YayGenislik dışında kuruluyor: " + g.strip())
    kural("yayS[0] = new GradientAlphaKey(0, 0)" in pv, "iz alfası en yeni uçta 0 değil: eklemeli beyaz teller üstünde")
    kural("yh >= YAY_YANAL_MIN" in pv, "iz yayımı ekrandaki yanal hıza bağlı değil: kameraya doğru vuruşta kafa üstüne yığılır")

    # Kafa maskesi (15 Ara, takipte tamamen beyaz kafa): iz, rakibin kafa elipsinin ekran alanına hiç çizilmez.
    kural(IZ_SHADER.exists(), "Resources/shader/BirdieIz.shader yok: salınım izi takipte kafanın üstüne biner")
    if IZ_SHADER.exists():
        s = oku(IZ_SHADER)
        kural('Shader "Birdie/Iz"' in s, "BirdieIz.shader'ın adı \"Birdie/Iz\" değil (Kordaj.IZ_AD)")
        kural(re.search(r"Stencil\s*\{[^}]*Ref 64[^}]*Comp NotEqual", s) is not None,
              "BirdieIz.shader kafa maskesini (stencil 64, NotEqual) okumuyor: iz kafanın içine çizilir")
    kural(MASKE_SHADER.exists(), "Resources/shader/BirdieKafaMaske.shader yok: kafa alanı işaretlenmez")
    if MASKE_SHADER.exists():
        s = oku(MASKE_SHADER)
        kural('Shader "Birdie/KafaMaske"' in s, "BirdieKafaMaske.shader'ın adı \"Birdie/KafaMaske\" değil (Kordaj.MASKE_AD)")
        kural(re.search(r"Stencil\s*\{[^}]*Ref 64[^}]*Pass Replace", s) is not None, "BirdieKafaMaske.shader stencil 64'ü yazmıyor")
        kural("ColorMask 0" in s, "kafa maskesi renk yazıyor: kafa üstünde görünür bir disk olur")
    kural('IZ_YOL = "shader/BirdieIz"' in kd and 'MASKE_YOL = "shader/BirdieKafaMaske"' in kd, "Kordaj.cs iz/maske gölgelendirici yolları dosyalarla eşleşmiyor")
    kural("public static Material IzMalzeme(" in kd and "public static Material MaskeMalzeme(" in kd, "Kordaj.IzMalzeme / MaskeMalzeme yok")
    kural("public static Mesh KafaMaskesi(" in rs, "RaketSekil.KafaMaskesi (kafa elipsi ağı) yok")
    kural("void KafaMaskeKur()" in pv, "PlayerView.KafaMaskeKur yok")
    for g in re.findall(r"yay\.material = ([^;]+);", pv):
        kural(g.strip().startswith("Kordaj.IzMalzeme("), "salınım izi maskeyi okumayan malzemeyle kuruluyor: " + g.strip())
    kural(len(re.findall(r"yay\.material = ", pv)) >= 1, "PlayerView'da salınım izi malzemesi bulunamadı")

    # Aldatma halkası (16 Ara, yasin: "Renkli halka yap"): r400/r401 takip ölçümünde kalan tam beyaz kafa izden değil, aldatma
    # hazırlığının renksiz (beyaz) küresinden geliyordu (izsiz de .48). Aldatma artık çerçevenin dışında renkli bir halka.
    al = oku(KOK / "unity/BirdieSmash/Assets/BirdieSmash/Core/Aldatma.cs")
    m = re.search(r'public const string RENK = "(#[0-9a-fA-F]{6})"', al)
    kural(m is not None and m.group(1).lower() not in ("#ffffff", "#fff"), "Aldatma.RENK yok ya da beyaz: aldatma hazırlığı kafayı beyaza boyar")
    kural("public static Mesh KafaHalkasi(" in rs, "RaketSekil.KafaHalkasi (aldatma halkası ağı) yok")
    m = re.search(r"HALKA_IC = ([.\d]+)f", rs)
    kural(m is not None and float(m.group(1)) > 1.06, "RaketSekil.HALKA_IC kafa maskesinin (1.06) içinde: halka kafanın üstüne biner")
    kural('o.imzaId == "aldatma"' in pv and "Aldatma.RENK" in pv and "bool HalkaKur()" in pv,
          "PlayerView aldatma hazırlığında halkayı (HalkaKur, Aldatma.RENK) kurmuyor: beyaz küre kafayı kaplar")
    kural("imzaR.enabled = !halkada" in pv, "aldatma halkası varken imza küresi de çiziliyor")

    # Eklemeli malzemenin rengi _TintColor'dan (Kit.AdditiveRenk); `.color =` yok sayılır ve tam beyaz çizer.
    kural("public static void AdditiveRenk(Material m, Color c)" in kit, "Kit.AdditiveRenk yok")
    for p in sorted(GAME.rglob("*.cs")):
        t = oku(p)
        for ad in set(re.findall(r"\b(\w+)\s*=\s*Kit\.Additive\(", t)):
            if re.search(r"\b" + re.escape(ad) + r"\.color\s*=", t):
                h.append(f"{p.relative_to(KOK)}: '{ad}' eklemeli malzeme ama rengi `.color =` ile yazılıyor (Kit.AdditiveRenk kullan)")

    # Yedek figürün raket kafası düz beyaz disk değil.
    for satir in pv.splitlines():
        if '"kafa"' in satir and "Kit.Prim(" in satir:
            kural("Kit.Lit(Color.white)" not in satir, "yedek figürün raket kafası düz beyaz disk")
    return h


def olcum(yol: str) -> list:
    h = []
    try:
        metin = open(yol, encoding="utf-8").read()
    except OSError as e:
        return [f"kordaj.txt okunamadı ({e}): ekran turu ölçüm yazmadı"]
    fazlar = 0
    for satir in metin.splitlines():
        p = satir.split()
        if len(p) >= 4 and p[0] == "faz":
            fazlar += 1
            n, oran = int(p[2]), float(p[3])
            if p[1].startswith("takip"):
                if len(p) < 11:
                    h.append(f"faz {p[1]}: dolu_oran sütunu yok (EkranTuruKordaj eski)")
                elif n >= 15 and float(p[10]) > 0:
                    sebep = f", bunların %{float(p[11]) * 100:.0f}'inde beyazı iz yapıyor" if len(p) >= 12 else ""
                    h.append(f"faz {p[1]}: takip anında örneklerin %{float(p[10]) * 100:.1f}'inde kafa tamamen beyaz{sebep}; "
                             f"en kötü kırpıntılar kordaj_{p[1]}.png")
            if n < 15:
                h.append(f"faz {p[1]}: yalnız {n} örnek (rakip raketi ölçülemedi)")
            elif oran > BEYAZ_TAVAN:
                h.append(f"faz {p[1]}: rakip raketi örneklerinin %{oran * 100:.1f}'i içi beyaz (tavan %{BEYAZ_TAVAN * 100:.0f}); "
                         f"en kötü kırpıntılar kordaj_{p[1]}.png")
        if len(p) >= 3 and p[0] == "yol" and p[2] != "serit":
            h.append(f"faz {p[1]}: kordaj şerit yolunda değil ({' '.join(p[2:])})")
        if len(p) >= 3 and p[0] == "yol":
            m = re.search(r"\bmaske (\S+)", satir)
            if m is None or m.group(1) != "stencil":
                h.append(f"faz {p[1]}: kafa maskesi kurulmamış ({m.group(1) if m else 'yazılmamış'}): iz kafanın üstüne çizilebilir")
            m = re.search(r"\bhalka_yok (\d+)", satir)
            if m is not None and int(m.group(1)) > 0:
                h.append(f"faz {p[1]}: {m.group(1)} örnekte aldatma halkası kurulamadı (kafada renkli küre çizildi)")
            m = re.search(r"\biz (\S+)", satir)
            if m is None or m.group(1) != "tamam":
                h.append(f"faz {p[1]}: iz gölgelendiricisi yüklenmedi ({m.group(1) if m else 'yazılmamış'})")
    if not any(s.split()[:2] == ["faz", "takip"] for s in metin.splitlines()):
        h.append("kordaj.txt'de takip fazı yok: takip anı ölçülmedi")
    if fazlar == 0:
        h.append("kordaj.txt'de faz satırı yok")
    return h


def main() -> int:
    if len(sys.argv) == 3 and sys.argv[1] == "--olcum":
        h, ad = olcum(sys.argv[2]), "ölçüm"
    elif len(sys.argv) == 1:
        h, ad = kaynak(), "kaynak"
    else:
        print(__doc__)
        return 2
    if h:
        print(f"Kordaj kapısı ({ad}): rakip raketi yine beyaz görünebilir.")
        for x in h:
            print("  - " + x)
        return 1
    print(f"Kordaj kapısı ({ad}): tamam.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
