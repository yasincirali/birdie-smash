# Birdie Smash performans kuralı

Kaynak: yasin, 23 Aralık 2026: "Oyun içi olarak da bir performans kaygımız var. Kasma, donma, crash. İstemiyoruz." ve "Sonradan yaptığımız hiçbir geliştirme performansı etkilememeli."

**Kural:** bir değişiklik oyunu ana sürümden daha ağır, daha takılan ya da daha çok bellek tutan hâle getiremez. Getiriyorsa birleşmez; önce hafifletilir ya da aynı PR'da başka yerden o kadar yük alınır. Güzel görünmesi, geç kalmış olması ya da küçük olması istisna değildir. Sınırı bilerek yükseltmek yalnız yasin'in açık onayıyla olur; onay ve yeni sayı bu dosyaya ve `tool/hiz_karsilastir.py` içindeki `SINIR` tablosuna aynı PR'da yazılır.

## 1. Oyuncunun gördüğü hedef (telefon)

| Ne | Hedef | Durum |
|---|---|---|
| Maç ve menü akıcılığı | 60 kare/sn; ProMotion telefonda maç 120 | Telefonda ölçülmedi |
| Takılma (50 ms'yi aşan kare) | Rallide 0 | Telefonda ölçülmedi |
| Dokunuşa karşılık | 100 ms içinde görünür tepki (arayüz dili §7.8) | Telefonda ölçülmedi |
| Donma (3 sn hareketsiz ekran) ve çökme | 0 | Telefondaki kayıt oyunun içinde tutulur (`Game/Cokme.cs`) |

Telefon yetişemezse oyun kendisi kaliteyi düşürür (`Game/Kalite.cs`: 3 sn ortalaması 20 ms'yi aşınca bir basamak). Bu bir emniyettir, bütçe değildir: "zaten düşürüyor" diye ağır iş girmez.

Bakma yolu: Ayarlar başlığına 5 kez dokun. Hız göstergesi (kare/sn, en uzun kare, takılma sayısı, çöp, bellek, ısı) ve Ayarlar'ın sonunda Tanı bölümü açılır. "Son maç" satırları maç boyunca birikir ve maçtan sonra da ekranda kalır: bir maç oynayıp maç sonu kartının ekran görüntüsünü göndermek yeter.

## 2. Ölçülen değerler ve sınırlar

Kaynak: ana sürüm 730955e, bulutta `ekran/kisa-hiz-*` turu (r746, 23 Aralık 2026; 390 × 845, kalite basamağı 2, sabit tohum ve sabit rakip). Üçgen, çizim, çöp, bellek ve boy cihazdan bağımsız sayılır. Kare süresi yazılım çiziminden gelir: telefonun süresi değildir, yalnız iki sürümü birbirine oranlamaya yarar. **Aşağıdakilerin hiçbiri telefonda ölçülmedi.**

| Ne | Ana sürümde ölçülen | Sınır |
|---|---|---|
| Ralli, sıradan takım: üçgen (kare başı, gölge ve ışık geçişleriyle) | 532 bin | ana sürümden en çok %3 fazla |
| Ralli: çizim çağrısı | 559 | en çok %3 fazla |
| En ağır takım sende: üçgen | 629 bin | en çok %3 fazla |
| En ağır takım iki oyuncuda (online'da olabilir): üçgen | 820 bin | en çok %3 fazla |
| En ağır takımlı figür, ayrıntılı ağlarıyla (yalnız yakın planda çizilir) | 69 bin üçgen | 95 bin |
| Bir ürün takılı figür | en çok 52 bin (ayi_pelerin); uzakta 26 bin | 60 bin; uzakta 30 bin |
| Oyna sayfasındaki rekabet sahnesi: üçgen | 513 bin | en çok %3 fazla |
| Rallide kare başı çöp | 30 KB (turun kendi yükü içinde) | en çok %35 fazla |
| Kare süresi, ralli (yalnız oran) | 7,7 × ölçü sahnesi | %15 fazlasına bakılır, nedeni yazılır |
| Sayfanın ilk açılışında en uzun kare (yalnız oran) | bulutta 847 ile 3.449 ms | %30 fazlasına bakılır |
| Duran sayfada yerleşim döngüsü (sekiz ekran boyu, sekiz sayfa) | 0 | 0 |
| Dolap ürününün ilk kurulumu (yalnız oran) | ortalama 72 ms bulutta (51 ms'si dosya ve doku), ikincisi 7 ms | %30 fazlasına bakılır |
| Bellek, rallide ayrılan | 420 MB | en çok %8 fazla |
| Bellek, turun tepesi (yazılım çizimi içinde) | 1.262 MB | en çok %10 fazla |
| Maç aç kapat, 2. turdan 6. tura kalan | 0,0 MB; doku, ağ ve malzeme 0, 0, 0 adet | 4 MB; 8, 12, 20 adet |
| Tur boyunca hata kaydı | 7 (hepsi bilinen; düzeltilince 0 olur) | artmaz |
| Çökme, donma (tur sonuna varır) | 0 | 0 |

Aynı kod üç kez koşuldu (r727, r728, r746): üçgen %1,1, ölçü sahnesine bölünen kare süresi %6, çöp %27, ayrılan bellek %5 oynadı. Paylar bunun üstünde seçildi.

Sayı tekrarı en ağır takımla baştan sona ölçülür: üçgen ana sürümden en çok %3 fazla. Oyna sahnesi ve tekrar sabit tohum ve adımla oynar; iki raporun `hiz_bilgi tekrar` satırındaki kameralar aynı değilse iki ayrı sayı ölçülmüştür, karşılaştırma sayılmaz.

Ölçülmeyenler: telefonda kare süresi, ısınma, pil.

**Uygulama boyu** (App Store Connect'e giden paket, sıkıştırılmış): TestFlight koşuları 354 → 375 arasında 102,7 → 114,3 MB. Boy akıcılığı bozmaz ama indirmeyi ağırlaştırır: 5 MB'tan fazla ekleyen iş yasin'e sayısıyla söylenir.

## 3. Tasarlarken

1. **Her karede çalışan kod çöp üretmez.** Rallide ve menü dururken `new`, `string` birleştirme, LINQ, `foreach` ile arayüz üzerinden gezinme yok; diziler bir kez ayrılır.
2. **Yerleşimde boy yazan kod girdisi değişmeden yeniden yazmaz.** `GeometryChangedEvent` içinde bir öğenin boyu, yalnız ölçü yuvarlama payından (2 piksel) fazla değişince değişir; yoksa duran sayfa her karede yeniden yerleşir.
3. **Ağır iş oyuncunun parmağının altında yapılmaz.** Kayıt `Ayar.KaydetSonra`; model, doku ve ses yüklemesi perde altında ya da menü durgunken parça parça.
4. **Uzaktaki figür sade ağla çizilir** (`Game/UzakAg.cs`). Yeni gövde, dolap saçı ve ürün sade eşiyle gelir (`KarakterImport`, `tool/unity_test/AgSadeOlc.cs sac`, `tool/karakter/sirt/sade.py`). Eşin parça yitirmediği `sade_denetle.py` ile, görüntüsü `ekran/kisa-uzakurun-*` turuyla doğrulanır. Senin oyuncun da rallide sade gövde ve ürünlerle çizilir, saçı ve yüzü tam kalır (`PlayerView.UzakBen`). Sade eş telefon boyunda tamıyla yan yana aynı görünür: ürünlerde `tool/karakter/sirt/sade_denetle.py` ölçer (yeni ürün: `--yaz <ad>`), gövdede üç kat büyütülmüş kareye bakılır.
5. **Yeni piksel ışığı ya da gölge** kortun ve figürlerin yeniden çizilmesi demektir: üçgen değil çizim sayısına bakılır.
6. **Doku ve müzik:** `Editor/DokuAyar.cs` sınıfları geçerlidir (karakter rengi en çok 1024, normal haritası 512); daha büyüğü ya da sınıf dışı doku PR'da gerekçe ister. Müzik belleğe bütün açılmaz.
7. **Kurulan her şey toplanır:** kodla üretilen Mesh, Texture, Material ve RenderTexture'ın `Destroy` edildiği yer aynı PR'da görünür.
8. Yeni hareket ve efekt ayak işini ve vuruşu örtmez; `reduce` açıkken durur.
9. **Kimsenin görmediği sahne çizilmez.** Açılış perdesi kapalıyken maç sahnesi yalnız ilk dört karede çizilir (gölgelendiriciler ve dokular yüklensin diye), sonra perde açılana dek ana kamera yalnız temizler (`Hud.SahneOrtuk`, `UiKok.SahneCiz`). Eskiden 32 karenin hepsinde çiziliyordu; #436'nın servis duruşu figürü orta lambanın altına alınca (bir ek çizim) açılış da uzadı. Aynı makinede (r1522): #436 öncesi 38, sonrası 47, düzeltmeyle 20 sn.

## 4. Birleşmeden önce (her PR)

1. Dal main'in son hâline alınır.
2. Deneme dalı itilir: `git push origin HEAD:refs/heads/ekran/kisa-hiz-<ad>`. Tur başlamazsa: `gh api -X POST repos/yasincirali/birdie-smash/actions/workflows/unity-ekran.yml/dispatches -f ref=ekran/kisa-hiz-<ad>`.
3. Main'in aynı turu varsa o kullanılır (aynı commit için bir kez yeter), yoksa `ekran/kisa-hiz-main<n>` ile koşulur.
4. Karşılaştırılır: `python3 tool/hiz_karsilastir.py --ana r<main> --yeni r<dal>`.
   - `GEÇMEDİ`: birleşmez.
   - `BAK` (kare süresi, sayfa açılışı): bulut makineleri farklı hızdadır. Tur bir kez daha koşulur; yine çıkarsa nedeni bulunur ya da PR'a yazılır.
   - Çıkış 2: tur sonuna gelmedi. Çökme sayılır, `player.log` okunur.
5. Son satır ve aşan satırlar PR metnine konur. Ölçülmeyen yazılır: "telefonda ölçülmedi".
6. TestFlight'tan sonra uygulama boyu §2'deki son değerle karşılaştırılır.

Yalnız metin, belge ya da araç değiştiren PR'da tur gerekmez; PR'a "oyuna girmiyor" yazılır. Aynı akşam birden çok iş girecekse birleşik hâl bir kez ölçülür; geçerse işler tek tek ölçülmez, geçmezse aşan iş ayrı ölçülüp sıradan çıkarılır.

## 5. Kasma, donma ya da çökme bildirimi gelirse

1. Önce telefondaki kayıt istenir: Ayarlar başlığına 5 dokunuş, Tanı, "Çökme kaydını paylaş". TestFlight raporları `cokme/**` dalıyla iner (`tf-cokme.yml`).
2. Hangi derlemede başladığı bulunur; o derlemedeki işler §4'teki turla ayrılır.
3. Neden bulunana kadar yeni görsel iş birleşmez.
4. Düzeltme, sorunu bir daha yakalayacak ölçümle birlikte girer (`Game/EkranTuruHiz.cs` ya da `tool/unity_test`).
