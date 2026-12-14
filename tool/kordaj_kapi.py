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
"""
import pathlib
import re
import sys

KOK = pathlib.Path(__file__).resolve().parent.parent
GAME = KOK / "unity/BirdieSmash/Assets/BirdieSmash/Game"
SHADER = KOK / "unity/BirdieSmash/Assets/Resources/shader/BirdieKordaj.shader"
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
    kural(re.search(r"public void KordajSeyrek\(\)\s*\{\s*if \(KordajSerit\(\)\) return;", pv) is not None,
          "KordajSeyrek önce şerit yolunu (KordajSerit) denemiyor")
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
            if n < 15:
                h.append(f"faz {p[1]}: yalnız {n} örnek (rakip raketi ölçülemedi)")
            elif oran > BEYAZ_TAVAN:
                h.append(f"faz {p[1]}: rakip raketi örneklerinin %{oran * 100:.1f}'i içi beyaz (tavan %{BEYAZ_TAVAN * 100:.0f}); "
                         f"en kötü kırpıntılar kordaj_{p[1]}.png")
        if len(p) >= 3 and p[0] == "yol" and p[2] != "serit":
            h.append(f"faz {p[1]}: kordaj şerit yolunda değil ({' '.join(p[2:])})")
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
