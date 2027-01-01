# Birdie Smash arayüz tasarım dili

> Son güncelleme 15 Kasım 2026 (yasin: "UI menüleri kolaylaştırma, anlaşılır kılma ve estetik olarak güzel gözükme hedefimiz var; Apple HIG ve glassmorphism kullanabilirsin, renk seçimleri için best practice'lerden örnek al; sonraki update'ler buradan örnek alsın"): §7 sadelik ve anlaşılırlık, §8 renk, §9 ekran denetim listesi, §10 gerçek tasarım (AI slop yok) eklendi; §6.1'e katman sırası.

Kaynak: yasin 14 Kasım 2026 ("uygulama genelinde simetri, üst üste binen yazı vs kontrol edelim, tasarım dili kuralları için bir MD oluştur, ona göre yapsın"). Menü (UI Toolkit, `Game/UI/`, `Resources/ui/menu_stil.uss`) ve maç HUD'u (IMGUI, `Game/Hud.cs`) için **her** ekran değişikliği bu kurallara uyar. Kozmetik eşya dili ayrıdır: `docs/kozmetik_tasarim_dili.md`.

Kural ihlali bir tasarım tercihi değil, hatadır. Bir kuraldan bilerek sapılırsa nedeni kodda karar yorumu olarak yazılır ve PR'ın "HIG kontrolü" bölümünde söylenir.

## 1. Yazı asla üst üste binmez (en üst kural)

1. İki yazı, ya da bir yazı ile bir çubuk, simge, rozet veya düğme kenarı, hiçbir dilde (TR, EN) ve hiçbir yazı boyunda (×1, ×2) kesişmez.
2. **Etiket + değer satırı** (`Satir("arali")`): soldaki etiket daralmaz ve kırılmaz (`flexShrink 0`, `white-space: nowrap`). Sağdaki değer daralır ve gerekirse kendi içinde sağa yaslı kırılır (`minWidth 0`). Satırın yüksekliği içerikten gelir; sabit `height` verilmez.
3. **Yazı + çubuk**: çubuk yazının altında, kendi satırında başlar ve aralarında en az 8 pt boşluk olur. Çubuk yazı satırının içine `position: absolute` ile konmaz.
4. **Yüzen yazılar (HUD)**: aynı anda en fazla 2 yazı görünür (`YAZI_EN_COK`). Her karede yerleşim yapılır (`Hud.YerBul`): önce önemli olan yerleşir, çakışan yazı onun altına, yer yoksa üstüne kayar.
5. **Kart ve banner yazıları**: tek satır olması gerekiyorsa `Sigdir` ile küçülür. Boyun alt sınırı 11 pt (`YAZI_MIN`); daha da sığmıyorsa metin kısaltılır, iki satıra kırılıp başka öğenin üstüne taşmaz.
6. **Çeviri payı**: İngilizce metin Türkçeden %30 uzun olabilir; yerleşim buna göre kurulur. Yeni metinler iki dilde de en dar ekranda (375 pt) denenir.

## 2. Simetri ve hizalama

1. **Yan boşluklar eşit**: ekran içeriğinin sol ve sağ boşluğu aynıdır (telefonda 16 pt, iPad'de `Duyarli` sütunu ortalanır). Bir kart ya da satır, ekranın bir kenarına diğerinden yakın durmaz (en fazla 1 pt fark).
2. **Düğme ve çip içi ortalama**: simge ve yazı düğmenin içinde yatayda ve dikeyde ortadadır. Simge + yazı birlikteyse ikisi bir grup olarak ortalanır, simge yazının dikey ortasında durur.
3. **Yuvarlak çerçeveler**: avatar, yüz, kupa ve mühür halkanın tam ortasındadır. Yüz portresinde göz çizgisi halkanın üst yarısında, çene halkanın içinde kalır.
4. **Eşit öğe dizileri** (zorluk çipleri, maç noktaları, 2×2 rakip ızgarası): öğelerin genişlikleri ve aralıkları eşittir; dizinin tamamı kapsayıcısında ortalanır ya da iki kenara yaslanır, yarım kalmış bir son satır sola yığılmaz.
5. **Sol kenar çizgisi**: aynı kartta başlık, açıklama, çubuk ve düğme aynı sol kenardan başlar. Çubuklar (`stat-iz`) yazıdan içeride başlamaz.
6. **Sayılar**: tablo ve sayaçlarda sayılar sağa yaslıdır, değişen sayı yerleşimi kaydırmaz (sabit genişlik ya da `min-width`).
7. **Hiçbir öğe kesilmez ve boşta kalmaz** (yasin, 30 Kasım 2026, Çevrimiçi › Oda'da sağ kenarı kesilen "Join" düğmesi: "bu tarz sorunların hiç olmaması lazım; her boyuttaki telefonda çalışmalı, taşmamalı ya da ortada kalmamalı"): düğme, çip, kutucuk, sekme ve yazı alanının tamamı her telefon boyunda (320×568'den 430×932'ye) ve her yazı boyunda içerik sütununun içindedir; kaydırma alanının ya da kartın kenarında kırpılmaz. Alan + düğme satırında alan esner, düğme içeriği kadar yer alır ve satır sarmaz; sığmıyorsa düğme alt satıra tam genişlikte iner. Tek başına kalan düğme ya satırı doldurur ya da kapsayıcısında ortalanır; yarım genişlikte bir kenarda asılı durmaz. `.satir` çipler içindir (yanlara 4 pt taşar); çip olmayan öğe konulan satırda yan pay sıfırlanır. Denetim: `EkranTuru.OgeTara` ("kesik öğe", `yazi_tasma.txt`).

## 3. Boyut, boşluk, renk

- **Dokunma alanı** ≥ 44 × 44 pt (HUD `BH`, menü `.dugme` en az 44). Komşu dokunma alanları arasında 12 pt, en az 8 pt boşluk.
- **Boşluk ölçeği** (26 Aralık 2026, tasarım şartnamesi: "farklı aralık ölçeklerini bir arada kullanmayın"): 4, 8, 12, 16, 24, 32, 48 pt. İç ve dış boşluğun tamamı bu yedi değerden biridir. Ölçeğin dışında kalanlar: 1 ve 2 pt'lik çizgi payları (`-orta` işaretleri, `.gel-basamak`, `.ustalik-nokta`, anahtar ve kapsülün iç payı), alttaki tuş çubuğunun dokusuna bağlı payları, dar telefonda (`.dar`) tuş payı ve bir öğeye yer ayıran 40 pt üstü değerler.
- **Yazı rolleri**: 34 / 28 / 22 (başlıklar), 17 (gövde, düğme), 15 (açıklama cümlesi), 13 (dipnot, etiket, sayaç), 11 (yalnız sekme adı ve rozet). Boylar `Yazi(...)` içinde role oturur (`UiOge.Rol`); 36'nın üstündeki skor ve seviye sayıları ayrıdır. Bir sayfanın ya da kartın ne yaptığını anlatan cümle 15, bir listenin ya da denetimin altındaki kısa not 13'tür.
- **Palet**: "Gün Batımı" sabit (`menu_stil.uss` `:root`). Turuncu `--sun` = seçili/birincil eylem, limon `--lime` = sen, orkide `--coral` = rakip. Yeni ham renk yazılmaz.
- **Ekran okuyucu**: her düğme, çip, sekme ve kaydırıcı `Erisim.Etiket` ile adını, rolünü ve seçili durumunu taşır; `ErisimKopru.cs` bunu VoiceOver'a verir. Yalnız simgeden oluşan düğme etiketsiz bırakılmaz. Denetim: `ekran/kisa-erisim-*` (adsız düğme 0).
- **Anlam yalnız renkle verilmez**: seçili durumda ✓ ya da çerçeve; kilitte kilit simgesi ve "Sv 10 ile açılır" yazısı.
- **Kontrast**: gövde yazısı zemine karşı ≥ 4,5:1, büyük kalın yazı ≥ 3:1.

## 4. Hareket

- Menü geçişleri 150–300 ms. Hareketi azalt açıkken kayma ve ölçek yok, yalnız solma.
- Ekran değişiminde giden ekran, yenisi yerini alana kadar durur (`UI/Gecis.cs`): boş kare, tek karede kesme ve yerinden oynayan sahne yok. Sekme yerinde, tam sayfa sağdan gelir ve aynı yöne söner, alt sayfa aşağıdan gelir. Gezinme geçişi beklemez. Denetim: `ekran/kisa-gecis-*`, `ekran/kisa-gecissalon-*`.
- Döndürme ve takla gibi süs hareketi yok. Bir hareket bir anlam taşır (geldi, seçildi, kazandın).

## 5. Doğrulama (her UI PR'ında)

1. Mono derleme (`birdie-unity` merdiveni).
2. Ekran turu: `ekran/kisa-yazi-*` dalı menü turunu TR + EN, ×1 + ×2 yazı boyunda çeker. 30 Kasım 2026'dan beri aynı tur EN ×1 ile 320×568 ve 430×932 boyunda da koşar (`kucuk_`, `buyuk_` kareleri). Tur `yazi_tasma.txt` (kesik, taşma, bölünen kelime, çevrilmemiş, kesik öğe: kenarda kırpılan düğme/çip/alan) ve `yazi_cakisma.txt` (yazı–yazı ve yazı–çubuk kesişmesi, yan boşluk asimetrisi) dosyalarını yazar. İkisinin de `toplam 0` olması beklenir; sıfır değilse PR'da nedeni açıklanır.
3. Değişen ekranın bir karesine bakılır (küçük, tek kare).
4. PR'da "HIG kontrolü" bölümü yazılır.

## 6. Bileşen standardı ve cam yüzey

Kaynak: yasin 14 Kasım 2026 gece ("menü kısımlarında butonları, listelerin yerleşimlerini vs hepsini standartlara oturtup, glassmorphism falan kullanıp; MD dosyalarında netleştirelim, sonraki ekleme ve update'ler bu standartlara göre yapılmalı"). Yeni ekran ya da değişiklik aşağıdaki bileşenlerden kurulur. Tabloda olmayan bir bileşen gerekiyorsa önce buraya eklenir, sonra koda yazılır.

### 6.1 Yüzeyler (üç seviye)

| Seviye | Ne için | USS | Değer |
|---|---|---|---|
| Zemin | Sayfa arkası (gece moru + üstte soluk güneş) | `.sayfa`, `.kok.koyu` | opak, cam değil |
| Cam kart | Kart, liste grubu, karo, yol/dal satırı | `.kart`, `.karo`, `.sv-yol`, `.gel-dal` | `--cam` (.62), üst kenar `--cam-ust`, yan `--cam-kenar`, alt `--cam-alt` |
| Cam düğme / hap | İkincil düğme, simge düğme, üst haplar (seviye, Tüy) | `.dugme`, `.ikon-dugme`, `.ust-hap` | `--cam2` (.94), basılı `--cam3` |
| Sekme çubuğu | Alttaki 5 sekme | `.sekme-cubugu` | .86, üstte ışık çizgisi |
| Alt sayfa | Uzun okuma, seçim listesi | `.alt-sayfa` | .97 (neredeyse opak), üstte ışık çizgisi |

Cam kuralları (Apple HIG "Materials" + Liquid Glass ilkesiyle, 15 Kasım güncellemesi):
0. **Katman sırası**: içerik (zemin, kartlar, listeler) altta; gezinme ve kontroller (üst haplar, sekme çubuğu, alt sayfa tutamağı, yüzen düğmeler) üstte. En belirgin cam üst katmandadır: üst haplar ve sekme çubuğu içerikten bir tık daha açık ve parlak kenarlı görünür, kart camı daha sakin kalır. Göz önce nerede olduğunu (gezinme), sonra ne yapacağını (içerik) okur.
1. UI Toolkit'te arka plan bulanıklığı yok. Cam, yarı saydam mor dolgu + üstte açık + altta koyu kenar çizgisiyle kurulur. Gölge, parıltı ya da ışık süpürmesi eklenmez.
2. Opaklık okunurluk içindir. Düz Stadyum zemininde (#2659BE) kart `--cam` .62 (beyaz 10,3:1, soluk 7,9:1), düğme `--cam2` .94; bunların altına inilmez. Kart bir resmin (salon, mekân) üstüne konacaksa .80 kullanılır: .62'de salon resminin açık yerinde soluk yazı 3,3:1'e düşer. Her durumda gövde yazısı ≥ 4,5:1 kalır. (Değerler 22 Kasım Stadyum Pop'tan, 5 Aralık'ta ölçülüp metne işlendi.)
3. Cam yalnız menüde kullanılır. Maç HUD'u kortun üstünde okunurluk kuralına bağlıdır (`Hud.cs`) ve cam değildir.
4. Cam içinde cam olmaz. Kartın içindeki düğme `--cam2` olabilir, kartın içinde ikinci bir `.kart` olmaz; iç gruplama boşluk ve ayırıcıyla yapılır.
5. Yeni ham renk yazılmaz, yalnız `--cam*` değişkenleri kullanılır. Koddan üretilen dokular (`UiOge.Plaka`) da aynı iki değeri kullanır (`CAM_UST` / `CAM_ALT`).

### 6.2 Düğmeler

| Tür | Yükseklik | Köşe | Dolgu | Kural |
|---|---|---|---|---|
| Birincil (`.dugme--birincil`) | 56 | 16 | sarı `--sun`, mürekkep yazı ve kontur | Ekranda **bir** tane. Tam genişlik, içeriğin altında. |
| İkincil (`.dugme`) | ≥ 48 | 12 | `--cam2` | Birincilin yanında ya da kartta eylem. |
| Simge düğme (`.ikon-dugme`) | 44 × 44 | 22 (daire) | `--cam2` | Erişilebilirlik etiketi zorunlu. |
| Küçük (`.kucuk-dugme`) | ≥ 44 dokunma | 12 | `--cam2` | Satır içi (Değiştir, Gör). Görünen yazı küçük olsa da dokunma alanı 44. |
| Pasif (`.dugme--pasif`) | türünün boyu | aynı | koyu | Kilit simgesi + nedeni yazar ("Sv 10 ile açılır"). |

Düğme yazısı tek satır. Sığmazsa önce kısa metin aranır; kırılırsa iki satır ortalı ve düğme yüksekliği büyür, yazı kenara değmez. Basılınca %98 ölçek + bir seviye açık dolgu (80 ms). Hareketi azaltta ölçek yok.

### 6.3 Çipler ve seçim

- Çip (`.cip`) ≥ 44 yükseklik, köşe 12, aralık 8. Seçili: sarı dolgu + mürekkep 2 pt kontur ve yazı + ✓ simgesi (§3: anlam yalnız renkle verilmez).
- Dolap yuvası (`.dolap-yuva`) seçiliyken çip gibi dolu sarı, mürekkep yazı, beyaz ✓ rozeti. Sahnenin üstünde duran hiçbir seçili zemin saydam olmaz: oda açık renkli olunca yazı kayboluyordu (27 Aralık).
- Bir sırada 2–4 çip, eşit genişlik (§2.4). 5 ve üstü ise yatay kaydırma değil, iki satır ya da alt sayfa.

### 6.4 Listeler

Standart liste satırı (`.liste-satir`):

```
[ simge 28 ] 12 [ başlık (kalın)          ] 12 [ değer / ✓ / › ]
                [ alt satır (soluk, ≤2)   ]
```

- Satır en az 56 yükseklik, iç boşluk 8 × 12; satırın tamamı dokunulabilir.
- Simge kutusu 28 × 28, solda, dikey ortada. Simgesiz satırda başlık aynı sol kenardan başlar (16).
- Metin sütunu daralır (`minWidth 0`), sağ sütun daralmaz. Sağda yalnız bir şey: değer, ✓, kilit ya da ›.
- Satırlar bir cam kartın içinde gruplanır. Aralarında 1 pt ayırıcı (`.liste-ayirac`), simgenin sağından başlar (inset 54). Grubun son satırında ayırıcı yok.
- Grup başlığı (`.bolum-baslik`): kartın dışında, üstte, soluk kalın küçük yazı. Üstte 24, altta 8 boşluk.
- Uzun liste (> 8 satır) alt sayfa ya da ayrı sayfadır. Ana sekmenin içine sonsuz liste konmaz.

### 6.5 Sayfa iskeleti

1. Üst şerit: solda seviye hapı, sağda Tüy hapı + ayarlar simge düğmesi; yükseklik 44, yan boşluk 16.
2. Sayfa başlığı (`.sayfa-baslik`, Baloo): üst şeridin altında, solda.
3. İçerik: kartlar arası 16, kart içi 16. Ana eylem (birincil düğme) içeriğin sonunda ya da sekme çubuğunun hemen üstünde, tek.
4. Sekme çubuğu: sekmede nokta yalnız alınacak bir ödül varken çıkar (günlük hediye, set ödülü, görev sandığı; 26 Aralık 2026). Yeni eşya ve yükseltilebilir ekipman sayfanın kendi içinde işaretlenir. 5 sekme, beyaz çubuk; seçili sekme sarı hap + mürekkep simge ve yazı (22 Kas Stadyum Pop).
5. Alt sayfa: tutamak + başlık + içerik + (varsa) tek birincil eylem; aşağı kaydırarak ya da dışına dokunarak kapanır.

### 6.6 Köşe ve boşluk ölçeği

- Köşe: 8 (rozet, küçük hap), 12 (düğme, çip, liste satırı), 16 (kart, birincil düğme), 24 (alt sayfa, Dolap çekmecesi, vitrin), tam (yuvarlak hap, avatar, simge düğme). Birincil düğmenin 14'ü dokusundan gelir. Ara değer yazılmaz.
- Boşluk: §3 ölçeği (4, 8, 12, 16, 24, 32, 48). Kartlar arası 16, ekran yan boşluğu 16.

### 6.7 Değişiklik süreci

1. Yeni ekran önce bu bölümdeki bileşenlerle kurulur. Yeni bir sınıf gerekiyorsa adı ve kuralı buraya eklenir.
2. Eski ekranlar dokunuldukça bu standarda taşınır; aynı PR'da o ekranın listeleri `.liste-satir`'a, düğmeleri tablodaki türlere çevrilir.
3. Doğrulama §5'teki gibidir. Ek olarak değişen ekranın karesinde camın okunurluğuna bakılır (arkada salon resmi ya da güneş varken).

## 7. Sadelik ve anlaşılırlık

Kaynak: yasin 15 Kasım 2026. Amaç: oyuncu bir menüyü ilk açışta 3 saniyede "burada ne yaparım" sorusunu yanıtlar. Hedef kitle telefonda kısa seans oynayan arcade spor oyuncusu (Badminton League, Tennis Clash bilen); menüde değil sahada vakit geçirmek ister.

1. **Ekran başına tek iş.** Her sekme ve alt sayfa tek cümleyle anlatılabilir ("Oyna: maça gir", "Dolap: oyuncunu ve raketini giydir"). İkinci bir iş varsa alt sayfaya ya da başka sekmeye gider.
2. **Tek birincil eylem** (§6.2): sarı dolgu ekranda bir kez. Göz önce ona gider; diğer her şey lacivert ikincil ya da metin bağlantısı.
3. **Görünür öğe bütçesi**: ilk ekranda (kaydırmadan) en fazla 1 birincil eylem, 3–4 kart ya da liste grubu, 7 ± 2 dokunulabilir öğe. Fazlası kaydırmanın altına ya da alt sayfaya.
4. **Kademeli açma** (progressive disclosure): ayrıntı (stat tablosu, kural açıklaması, uzun liste) varsayılan olarak kapalı; tek satır özet + `›` ile açılır. Kural metni her açılışta tekrar edilmez (bir kez gösterilir ya da tek kısa satıra iner).
5. **Metin**: başlık 1–3 kelime, açıklama tek satır, cümle düzeni (Baloo başlık hariç büyük harf yok; kişi adı hiçbir yerde büyük harfe çevrilmez: "Mika", "RÖVANŞ · Mika"). Düğme yazısı fiil ("Oyna", "Giy", "Yükselt"), tek kelime tercih. "Tamam/Evet" yerine eylemin adı. Aynı şey her ekranda aynı adla anılır (Tüy, Sv, Dolap, Atölye).
6. **Durum hep görünür**: seçili, kilitli, yeni açılan ve yetersiz Tüy durumları ikon + yazıyla aynı yerde ve aynı biçimde. Kilitte "neden" ve "ne zaman" (Sv 10 ile açılır) birlikte.
7. **Geri dönüş ve güven**: geri alınamayan işte (satın alma, sıfırlama) onay; her şey geri alınabiliyorsa onay yok, anında uygulanır. Deneme (vitrinde giy) satın almadan ayrı ve açıkça "deneme" diye yazar.
8. **Dokunuşta anında karşılık**: her dokunuş 100 ms içinde görünür tepki (basılı durum, seçim, ses/hap). Ağır iş (kayıt, figür kurulumu) perde arkasına (`Ayar.KaydetSonra`, CLAUDE.md "takılma yok").
9. **Sistem kalıbı önce**: alt sayfa aşağı çekilince kapanır, sekmeler hep altta, geri sol üstte, basılı tutma tekrar eder (stepper), kaydırma yerini korur. Yeni bir etkileşim icat edilmeden önce iOS'taki karşılığı aranır.
10. **Sessiz süs yok**: yalnız anlam taşıyan hareket ve parıltı (§4). "AI slop" işaretleri (`.claude/skills/unslop/references/signs.md`): her karta gradyan, her başlığa emoji, rastgele rozet, aynı bilgiyi üç kez söyleyen satır, ortalanmış uzun paragraf.

## 8. Renk

> **2026-12-22 Konsept 03 güncellemesi** (yasin: "bu görsellere benzer bir atmosfer yaratacak şekilde menuleri revize et"; plan sayfası https://claude.ai/artifact/DjMUHtnSYXBwTYd6LD15cG). Bu bölümün rol tablosu yerinde durur, şu değerler değişti; ayrıntı §12'de:
> zemin `--ink` #2659BE → koyu lacivert **#123576**; kart `--navy` #1E4699; üst çubuk `--ust` #092761; alt sekme çubuğu beyaz → **#091F4A**; birincil düğme mürekkep konturlu 3B → **düz sarı, altı koyu sarı 4 pt** (kural 3'ün "basılabilir = konturlu" maddesi birincil için kalktı; ikincil ince açık kenarlı). Vurgu renkleri (sarı, limon, orkide, altın) aynı.

Palet **"Stadyum Pop"** (yasin 22 Kas 2026: "stadyum pop tan devam edelim, ama ai unslop olmalı gerçek bir tasarımcının elinden çıkmış bir ui ve ux tasarımı olmalı"; seçim sayfası `/mnt/project-files/birdie-smash/menu-tasarim-dilleri-2026-11-22/v4-gorsel-yonler.html`). Önceki "Gün Batımı Salonu" (27 Eki) ve Dünya Turu renkleri (22 Kas v3, reddedildi) bununla bitti. Değişken adları geriye uyum için aynı kaldı (`--sun` artık sarı, `--ink` mavi zemin).

**Yön (beş satır):**
- Ürün: çocuk ve genel kitleye, kısa maçlı, kariyerli bir badminton oyunu.
- Karakter: güneşli, sportif, zıplayan.
- Dünya: gündüz badminton salonu; kort mavisi, yeşil kort, beyaz çizgi.
- Anlar: oyuncu ile rakibin afişi (Oyna) ve büyük karakter vitrini (Dolap); renk ve ayrıntı yalnız orada.
- İmza: mürekkep konturlu, altı kalın 3B düğme; ekranda tek sarı.

### 8.1 Rol tablosu (tek anlam, tek renk)

| Rol | Değişken | Değer | Nerede | Nerede DEĞİL |
|---|---|---|---|---|
| Zemin | `--ink` | #2659BE (Oyna'da alta doğru #163C8E) | sayfa arkası | yazı |
| Yüzey (panel) | `--cam`, `--cam2`, `--cam3` | lacivert-mavi .62 / #1E4DB3 / #173F98 | kart, ikincil düğme, basılı | zemin |
| Çizgi / kontur | `--cam-kenar`, `--cta-ink` | #14244F / #1B2340 | basılabilir öğenin konturu ve alt kalınlığı | kart (kart konturusuz) |
| Birincil eylem / seçili / şimdi | `--sun` | #FFC93C, üstünde mürekkep yazı | tek birincil düğme, seçili çip ve sekme hapı | süs, ilerleme çubuğu |
| Sen ve senin ilerlemen | `--lime` | #C9EE4B | oyuncunun skoru, kendi satırı; seviye/XP çubuğu (yasin 20 Kas "A · Limon") | düğme dolgusu |
| Rakip | `--coral` | #E99BFF | rakip skoru ve adı (kart üstünde) | hata |
| Ödül / Tüy | `--gold` | #F9D272, hep tüy simgesiyle | Tüy, kupa, seviye ödülü | seçili durum |
| Bilgi | `--sky` | #A9D6FF | ipucu, stat çubuğu | eylem |
| Ana / ikincil yazı | `--tx` / `--mu` | #FFFFFF / #D6E2FF | gövde / açıklama | — |
| Sekme çubuğu | `--bar` | #FFFFFF, soluk yazı #5A6690 | alt gezinme | içerik kartı |
| Maç içi parmak izi (vuruş gücü) | `--sky` derin #7DBEFF / beyaz / `--lime` | yumuşak ince kesik gök, orta düz beyaz, sert kalın limon + mürekkep kontur (14 Ara 2026, B5: renk + kalınlık + desen, renk tek başına anlam taşımaz) | parmak izi, vuruş adı ve önizleme yazısı | menü |

Kontrast (22 Kas ölçüldü): beyaz yazı zeminde 6,5:1, kartta 9,3:1, ikincil düğmede 7,6:1; `--mu` zeminde 5,0:1, kartta 7,2:1; mürekkep sarıda 10:1; vurgu renkleri kartta 4,7 (orkide) ile 7,0 (limon) arası. Orkide zeminde 2,5:1 olduğu için rakip adı zemine doğrudan yazılmaz, kart üstünde durur.

### 8.2 Kurallar

1. **60-30-10**: ekranın ~%60'ı zemin, ~%30'u panel, en fazla ~%10'u vurgu renkleri (sarı, limon, orkide, altın). Bir ekranda aynı anda en fazla iki vurgu rengi baskın olur; sarı her zaman "bas" ya da "seçili" demektir.
2. **Saf siyah yok**: çizgi ve koyu yazı mürekkep #1B2340, zemin doygun ama orta koyulukta mavi (beyaz yazı 6,5:1). Beyaz yalnız yazı, sekme çubuğu ve kort çizgisi içindir; mavi zeminde koyu doygun renk (ör. saf kırmızı) kullanılmaz.
3. **Basılabilir = konturlu**: kart düz, konturusuz lacivert paneldir; düğme, çip ve sekme mürekkep konturlu ve altı kalındır (3B). Kontur kalınlığı seçili ve seçili değilken aynıdır, yalnız renk değişir (yerleşim kaymaz). Gölge (box-shadow) yok.
4. **Kontrast (ölçüldü, 22 Kas, sayılar 8.1'de)**. Alt sınır gövde 4,5:1, büyük kalın 3:1, simge ve çerçeve 3:1. `--mu`'dan daha soluk bir yazı rengi eklenmez; pasif öğe opaklıkla değil "kilit + yazı" ile ayrılır, opaklık gerekiyorsa en az .6 ve yazı yine 4,5:1.
5. **Renk körlüğü**: sen/rakip ayrımı limon–orkide (parlaklıkları da farklı) + konum (sen solda/altta) + ad; seçili sarı dolgu + mürekkep kontur + ✓; kazanç/kayıp ok ve işaretle (▲ ▼, +/−). Kırmızı–yeşil ikilisi tek başına anlam taşımaz.
6. **Sarı kıtlığı**: sarı yalnız birincil eylem, seçili durum ve aktif sekme içindir (Supercell'in "en önemli düğme sarı" kalıbı). İlerleme çubukları sarı olmaz: seviye ve gelişim limon, Tüy altın (hep tüy simgesiyle, sarıyla karışmasın). Başlıkta, süste, rozette sarı yoksa göz eylemi saniyede bulur.
7. **Kozmetik renkler ayrıdır**: oyuncunun seçtiği forma/raket renkleri arayüz rolü taşımaz; menüde yalnız kendi örnek yuvarlağında görünür (`docs/kozmetik_tasarim_dili.md`).
8. **Profil oyuncu kartı istisnası** (yasin 23 Kas, "Profil A"): kartın tamamı altın (`--gold`, ödül rengi; sarı `--sun` değil) dolgulu, mürekkep konturlu ve altı kalındır, çünkü basılabilir (Dolap'ı açar). İçindeki yazı ve seviye çubuğu mürekkep (altın üstünde limon 1,3:1 okunmaz, mürekkep 10:1). Başka ekrana altın dolgulu kart eklenmez.

## 9. Ekran denetim listesi (her menü değişikliğinde PR'a)

Kısa "HIG kontrolü" bölümüne şu sorular yanıtlanır:
1. Bu ekranın tek işi ne? Tek birincil eylem var mı?
2. İlk ekranda kaç dokunulabilir öğe ve kaç kart var (§7.3 bütçesi)?
3. Tekrar eden ya da her açılışta okunan uzun metin kaldı mı (§7.4)?
4. Cam katman sırası doğru mu: gezinme üstte, içerik sakin; cam içinde cam yok (§6.1)?
5. Renkler rol tablosuna uyuyor mu; sarı yalnız eylem/seçili mi; anlam yalnız renkle mi verilmiş (§8)?
6. Dokunma ≥44, yazı ×2'de taşma/çakışma yok, hareketi azalt, erişim etiketi (§1, §3, §5)?
7. Dokunuşta takılma yok: kayıt `KaydetSonra`, sayfa yerinde güncelleniyor mu (§7.8)?
8. `unslop` işaret listesi ve §10.2 temiz mi; yeni metin `no-ai-slop` süzgecinden geçti mi?

## 10. Gerçek tasarım: AI slop yok

Kaynak: yasin 15 Kasım 2026 22:20 ("AI slop görseller istemiyoruz; gerçek bir tasarım, arkasında düşünülmüş incelik ve zarafette bir oyun UI ve menü tasarımı istiyoruz"). Denetim iki skill'le yapılır: görsel/arayüz için `unslop` (`references/signs.md`), oyuncuya görünen metin (EN menü, mağaza, TestFlight notu) için `no-ai-slop` (petergyang/no-ai-slop, MIT; Türkçe metinde aynı yargı).

Zarafet ölçütü: her öğenin bir nedeni vardır ve neden kod yorumunda yazar. "Güzel dursun" tek başına neden değildir.

1. **Oyunun kendi dili**: arayüz badminton ve "Gün Batımı Salonu"ndan beslenir: tüy topun yayı, file çizgisi, salon ışığı, skor tabelası. Jenerik "mobil oyun" kalıbı (parlak gradyanlı düğme, her yerde yıldız patlaması, metalik çerçeve, sandık açma ışıması) kullanılmaz.
2. **AI slop görsel işaretleri** (görürsen kaldır): amaçsız mor-mavi gradyan lekeleri; her karta aynı parıltı/gölge; emoji ya da karışık stilde simge (simge seti tek: aynı çizgi kalınlığı, aynı köşe yuvarlaklığı, `Ikonlar`); ortalanmış uzun paragraf; her başlığın yanında rozet; anlamsız 3B "glossy" yüzey; stok illüstrasyon havası; aynı bilgiyi üç kez söyleyen kart; rastgele eğik yerleşim.
3. **İncelik ayrıntıları** (bunlar kaliteyi taşır): optik hizalama (simge yazının x-yüksekliğine ortalı, ▶ gibi üçgen simgeler sağa 1 pt kaydırılır); sayılar sabit genişlikte (değişince titremez); başlık ile gövde arasında net ağırlık farkı (Baloo başlık, Nunito gövde, üç boy yeterli); ışık hep yukarıdan (cam üst kenarı açık, alt kenar koyu, tutarlı); basılı durum her düğmede aynı (%98 + bir ton açık, 80 ms); boş durumlar bile tasarlanmış (tek cümle + tek eylem, "veri yok" değil).
4. **Az ama doğru**: bir ekranda en fazla bir "an" (ödül, yükseltme, yeni eşya) hareketli olur; geri kalan sakin durur. Sakinlik zarafetin yarısıdır.
5. **Metin insan sesi**: kısa, somut, oyuncuya hitap eden ("Raketini seç", "3 maç kaldı"). Pazarlama dili, abartı ("muhteşem", "inanılmaz"), "sadece X değil, Y" kalıbı, üçlü sıfat dizisi yok (`no-ai-slop`).
6. **Kanıt gerçek kareyle**: tasarım kararı mock-up'la değil ekran turu karesiyle (`ekran-sonuc`) doğrulanır; önce/sonra artifact'i gerçek oyun karesi gösterir.


## 11. Ekran kalıpları (yasin seçimi, 19 Kasım 2026)

Kaynak: yasin 19 Kasım 2026 10:17 ("Üçünde önerilerini uygula kurallara uygun şekilde"), seçenek sayfası
`https://claude.ai/artifact/AhLNpXh8XkiHWsZk1kkz3H` (üç ekranda A). Araştırma: Tennis Clash kupa yolu, Clash Royale sabit alt
gezinme ve açılır panel, Brawl Stars iri simge ve bölmeli yerleşim, Apple HIG sheet.

1. **Dolap = sahne + çekmece.** Figür alanın ~%60'ı; liste altta, üç duraklı çekmecede (İncele: çekmece kapalı · yarım ·
   tam). Kategoriye dokunmak kamerayı o bölgeye götürür, eşyaya dokunmak figürde dener, tek sarı düğme Giy/Al. Raket
   şeridin son kategorisi. iPad'de çekmece sağ panel, figür solda tam boy. Durak geçişi animasyonsuz: vitrin RT'si kutuyla
   boyutlanır, her karede boy değiştirmek takılma demektir (§7.8).
   **Yuvalar** (23 Kasım 2026, yasin seçimi "Dolap A", `https://claude.ai/artifact/Q3WbQ4HGx1Pv6VhfwXpBpV`): kategoriler
   yazılı şeritte değil, figürün iki yanında yuva (64 × 48 pt; liste ikiye bölünür, ilk yarı solda). Dokunulan yuva
   çekmecenin içeriğini seçer; seçili yuva sarı çerçeve + köşede ✓ rozeti. Hareketler giyilmez, ayrı yuva sağ üstte
   (İncele sol üstte). Yuva sığmadığında yazılı şerit döner: tam durak, büyük yazı, kısa ekranda 8 yuva; ikisi aynı anda yok.
2. **Kariyer = Dünya Turu + dikey rota** (22 Kasım 2026, yasin "önerin gibi ilerle"; seçenekler
   `https://claude.ai/artifact/19MR43zwtCSMgJxmpkLeNM`, A + B'nin durak ödülleri + C'nin turnuva aşamaları; kalıp Tennis
   Clash / Golf Clash şehir turu). Üstte sekiz tur kartı yatay şeritte (kart 232 pt: Painter2D mekân sahnesi 112 pt, "Tur n"
   etiketi, Bitti/Buradasın rozeti, ad, maç sayısı + yıldız + ilerleme çubuğu + mühür satırı; kilitlide örtü + kilit +
   neden). Kart dokunuşu turu seçer, seçili kart sarı çerçeve. Altında hikâye satırı; grup turlarında (ilk durak "grup")
   Grup · Çeyrek · Yarı · Final kutuları. Rota: altı durak zikzak (durak adı şehir, altında rakip; geçilen ✓ + yıldız,
   şimdiki büyük disk + "Şimdi"), her durağın ucunda o duraktan alınacak Tüy (Gear.Odul: ilk galibiyet +60, eksik yıldız
   başı +20; uydurma sayı yok), sonunda mühür. Tek birincil eylem altta sabit "Sıradaki maç". Yol yukarıdan aşağı:
   okuma ve ekran okuyucu sırası basamak sırasıyla aynı.
3. **Atölye = seçici + çubuk.** Seçeneği çip şeridinde seç, önizlenen seçeneğin etkisini çubukla göster (orta çizgi = nötr,
   artı sağa limon, eksi sola soluk, ▲/▼ ve yüzde yazısı yanında). Kilitli seçenek de önizlenir; düğme kaç seviye kaldığını
   söyler. Uzun kart listesi yerine bir kart.
4. **Basma dili tek.** Her düğme, çip, ikon düğmesi ve CTA basınca .06 sn'de %95, bırakınca .26 sn ease-out-back; dokunuşta
   tick titreşimi (UiOge). Hareketi azaltta küçülme yok, renk değişimi kalır.
5. **Menü sesleri türe göre** (22 Kasım 2026, yasin "tüm butonlarda tatmin edici ses"; `Sfx.UiSes`). Her dokunuş bir ses
   çalar, tür öğenin sınıfından gelir: `pop` (varsayılan düğme, kart), `bas` (birincil düğme; "hit" titreşimi), `sec` (çip),
   `sekme` (alt gezinme), `geri` (geri, alt sayfa kapanışı), `kilit` (pasif/kilitli; hata vızıltısı değil), `kaydir`
   (giyilen parça), `odul` (satın alma, seviye, tur mührü). Sesler sentezlenir, önbellekte durur, açılışta ısıtılır; düzey
   oyun içi vuruşların altında. Yeni dokunulur öğe kendi sesini bu listeden alır, yeni bip yazılmaz.
   23 Aralık 2026 (yasin "bu ikiliyi kullanalım durumlara göre"): varsayılan paket iki hazır sesten çalar. Button 1 = düğme, sekme, geri,
   anahtar, kilit; Button 14 = birincil düğme, satın alma, ödül. Dosyalar depoda durmaz (lisans), derlemede `UI_SES_PAKETI` sırrından açılır.
   23 Aralık 2026 (yasin "bazen çift ses çıkarıyor"): **bir dokunuş, bir ses.** Parmak değince ilk çalan ses kalır, aynı dokunuştan gelen
   sayfa/giyme/kapatma sesi susar (`Sfx.DokunusBasla`). Satın alma ve kaydetme düğmesi `ses-al`, ödül düğmesi `ses-odul`, kendi örneğini
   çalan (raket seçimi, düğme sesi önizlemesi) `ses-kendi` sınıfını alır. Denetim: `ekran/kisa-tektik-*` ve `ekran/kisa-tektikb-*` turu, çift ses 0.
6. **Basılabilir her şey tıknaz** (22 Kasım 2026 Stadyum Pop, §8). Düğme, çip, ikon düğmesi ve sekme: 2 pt mürekkep kontur,
   alt kenar 4 pt (birincil 5, büyük Oyna 6); basınca 1–2 pt aşağı oturur. Birincil sarı dolgu + mürekkep yazı, ikincil
   lacivert-mavi + beyaz yazı. Kart konturusuz kalır: basılabilir olanla olmayan biçimden ayrılır.
7. **Maç içi göstergeler menüyle aynı dili konuşur** (22 Kasım 2026, yasin: güç göstergesi yeni tasarımla tek bütün). Renk
   rolleri §8.1'deki gibi: oyuncuya ait gösterge (vuruş gücü yayı, top izi) limon, rakibe ait orkide, ödül altın; sarı
   yalnız seçim/birincil eylem, kortta kullanılmaz. Parlama, nabız, beyaz flaş, gradyan yok; düz renk + yarı saydamlık. Çizgi
   1,5 pt, vurgu 2 pt, uçlar yuvarlak. Hızlı dolum (ease-out), yavaş sönüm; hareketi azaltta dolum anlık. Anlam yalnız renkle
   verilmez (ör. güç = yanan dilim sayısı).

## 12. Konsept 03 (yasin, 22 Aralık 2026)

Kaynak: yasin'in beş "Konsept 03" menü görseli (`/mnt/project-files/birdie/konsept03/`) ve plan sayfası (6 faz). Görsellerden ölçülen dil:

- **Zemin ve yüzey**: koyu lacivert zemin #123576, kart #1E4699, üst çubuk ve sayfa başı #092761, seçili satır #081F51. Parlama, yansıma çizgisi ve beyaz kenar yok; yüzeyler düz ve hafif üstten alta (UiOge `Ikonlar.Duz`).
- **Başlık**: Barlow Condensed ExtraBold Italic (OFL, `Resources/fonts`), BÜYÜK harf (`Buyuk()`, Türkçe i/ı doğru), konturusuz. Sekme başlığı 30, tam sayfa başlığı 24 ve ortada, alt sayfa 22. Gövde ve düğme yazısı Nunito kalır. Çince, Japonca, Korece ve Tayca panel yedek yazı tipine düşer (Lang.cs).
- **Birincil düğme**: düz sarı #FFD34C → #FFC535, 14 pt köşe, altı 4 pt koyu sarı dudak (dokuda: `Ikonlar.SariDudak`), mürekkep kontur yok. Yazı solda; sağda iki çapraz çizgi (`//`, süs) ve mürekkep ok. Kendi oku olan düğmede ("  ›") eklenmez; büyük yazıda çizgiler gizlenir. Ekranda tek sarı kuralı aynı.
- **İkincil düğme**: düz lacivert #2B58AE → #1F4A9C, 1 pt açık kenar (dokuda, köşeyle yuvarlanır).
- **Seçim çipi**: kapsül segmentte koyu kap, seçili dil açık hap + mürekkep yazı + ✓ (yalnız renkle değil). Izgara çipleri (Dolap modeli, Hızlı maç rakibi) ikincil düğme yüzeyi, seçilide sarı yüzey + ✓. Sayfa içi sekme şeridinde seçili: beyaz kalın yazı + limon alt çizgi.
- **Üst çubuk**: #092761, durum çubuğu payı da aynı renk (`durum-bant`); profil ve Tüy hapı yüzeysiz, Tüy simgesi altın, dişli yüzeysiz beyaz.
- **Sayfa başı**: 44 pt ok simgesi (ekran okuyucu adı "Geri"), ortada başlık, sağda aynı genişlikte boşluk (simetri §2).
- **Alt sekme çubuğu**: tam genişlik #091F4A; beş sekmenin simgesi ve adı hep görünür (büyük yazıda yalnız simge). Seçili sekme: beyaz simge + kalın beyaz ad + üstte limon çizgi; diğerleri açık mavi #A9BEE8 (~8:1). Yüzen hap (§ 20 Ara) bu çubukta yok.
- **Karakter**: menüde oyuncunun kendi seçtiği karakter görünür (maskot ya da temel oyuncu) ve havalı durmalı (yasin 22 Ara). Faz 1'den itibaren Oyna ve vitrinlerde 3B kahraman görüntüsü (`Game/Kahraman.cs`).
- **Gerçeğe uymayan mock-up iddiaları uygulanmaz**: uydurma rakip adı ("Nora"), gruplu Asya Turu, Günün maçı serisi, "Sıralama henüz hazır değil" kartı, Ayarlar'da "Tamam" düğmesi. Oyunun gerçek verisi gösterilir.
- **Kontrast (hesap)**: beyaz zeminde ~11:1, kartta ~9:1; `--mu` #D6E2FF zeminde ~8,4:1; orkide zeminde ~5,4:1 (artık zemine de yazılabilir); mürekkep sarıda ~10:1.
- **Görsel bant ve görsel kart (faz 1, `Game/UI/K3.cs`)**: illüstrasyon + alta doğru zemine koyulaşan gölge (`Ikonlar.BantGolge`) + küçük limon BÜYÜK etiket + dar italik başlık + tek satır. Bant dokunulmaz; kart basılabilir, sağ altta ok. Görseller `Resources/ui/k3_*.jpg` (1152×768, yasin'in GPT çizimleri). Oyna'da dört mod çipi yerine iki büyük kart (Hızlı maç, Çevrimiçi) ve tek "Diğer modlar" satırı; Günün maçı, Sonsuz ralli ve Antrenman "Diğer modlar" sayfasında.
- **Kariyer (faz 2, `Game/UI/K3Kariyer.cs`)**: seçili turun görsel bandı (TUR 02 / 08, tur adı, kazanılan maç, sağda turun kupası), altında "Maç programı" (altı satır: numara, yer, altında rakip ve tarzı; geçilen ✓, şimdiki koyu zemin + limon sol çizgi + "Şimdi", final kupa. Sıranın nasıl açıldığı listenin altında bir kez yazar, her satırda tekrar etmez; 26 Aralık 2026). Sıradaki maç kartı (sen–VS–rakip + Oyna) programın altında, tur kutuları en altta. **Kupa vitrini**: sekiz tur kupası (`Resources/ui/k3_kupa_N.png`), kazanılmayan koyu siluet; Kariyer bandındaki kupadan ve Profil'in Kupalar başlığından açılır.
- **Maç sonu ve Tüy dükkânı (faz 3)**: maç sonu kartı IMGUI'de kaldı (UI Toolkit'e taşımak maç akışına dokunur, ayrı iş); renkleri menüyle aynı (zemin #123576, kart #1E4699, ikincil düğme #2B58AE), başlık ve skor dar italik, büyük düğme düz sarı + `//` + mürekkep ok. Tüy dükkânının cüzdan kartı bant gibi: "TÜY BAKİYEN" etiketi, dar italik büyük sayı, sağda büyük altın tüy.
- **Maç sonu yayın bandı (27 Aralık 2026, `Game/HudBant.cs`; yasin: "Yayın bandı olsun")**: sevinç sürerken skor alt bantta soldan gelir (eğik kenar 23 pt, #123576, üst çizgi ve ad etiketi: galibiyet limon, tur şampiyonluğu altın, kayıp orkide; etiket yazısı mürekkep). Sonuç kartı aynı banttan açılır, skor kesilmeden kendi satırına oturur; satırlar 0,28–0,46 sn arasında sırayla açılır. Başlık oyuncunun arkasında durur (sahnede, derinlik sınamalı). Büyük düğme koyu sarı gelir, ödüllerle parlar; 0,6 sn sonra basılır (seviye ya da lig atlandıysa önce o an gösterilir). Kayıp kartı aynı düzende ve sakin: yaylanma yok, kort kısılır, oyuncunun kendisi soluklanır. Hareketi azaltta kayma yok, 0,2 sn solma. Kart ekran okuyucuyla okunur.
- **Çevrimiçi ve Rakip Defteri (faz 4, `Game/UI/K3Defter.cs`)**: Çevrimiçi'nin üç sekmesi alt çizgili şerit, altında sekmenin görsel bandı (Dereceli: lig adı ve sezon; Oda; Arkadaşlar). Rakip Defteri "Diğer modlar"dan açılır: her oyun tarzı bir kart (rakibin yüzü, tarz etiketi, dar italik ad, oyunun kendi ipucu limon çizgili kutuda, karne, "Bu rakiple oyna" Hızlı maç'ı o rakiple açar). Karşılaşılmayan tarz kilitli satır ve ne zaman açılacağı.
- **Profil ve Ayarlar (faz 5, `Game/UI/K3Profil.cs`)**: Profil'de "Kariyerim" yol listesi (Kupa vitrini, Rakip Defteri, Çevrimiçi, Tüy dükkânı, Ayarlar; küçük görsel + ad + tek satır + ›). Ayarlar grup başlıkları küçük BÜYÜK harf soluk; açık anahtar limon ray + beyaz top + mürekkep ✓. Dolap vitrininin arka planı kart laciverti #1E4699.
- **Düğme kutusu kuralı (kalite turu, 22 Ara; yasin TF 289: "butonlarda sorun var")**: düğme ve çip yüzeyleri 9 dilimli dokudur, köşeyi doku yuvarlar; öğenin kendi kutusu kare kalır (`border-radius: 0`). Bu kutuya `background-color`, kenar (`border-*`) ya da yarıçap verilmez: kare kutu yuvarlak yüzeyin köşelerinde görünür. Kenar, dudak ve gölge gerekiyorsa dokuya çizilir (`UiOge.Duz` kenar, `UiOge.Dudakli`). Faz 0'da çip zeminine ve ikincil kenara verilen renk bu yüzden Dolap ızgarasında, Hızlı maç rakiplerinde ve Tüy dükkânı fiyatlarında kare çerçeve çiziyordu.
- **Tüy simgesi**: iki boy (`Ikonlar.Tuy` 96 px ≤26 pt; `Ikonlar.TuyBuyuk` 256 px, dükkân başlığı ve paket demetleri). Büyük çizilen simge kendi boyunda dokudan çizilir, küçük dokuyu büyütmek basamaklı kenar verir.
- **Düğme sistemi (Konsept 03 bitiş, 22 Ara; yasin: "buton komponent iyileştirmeleri de bitirilmeli")**: bütün düğmeler `UiOge.Dugme`'den üç yüzeyle gelir: birincil (sarı, dudaklı doku, 56 pt), ikincil (lacivert düz doku, 48 pt; küçük ve simge düğmesi 44 pt) ve pasif (soluk doku, basılmaz, yazı %55). Hayalet, "Denemeyi bırak", model "Seç" ve simge düğmeleri (ok, büyüt, tel ±) artık ikincil yüzeyde; ayrı CSS kutusu kalmadı. Elle kurulan simge düğmesi `IkincilYuzey()` ile aynı dokuyu alır. Basılı hâl birincil ve ikincilde aynı (2 pt aşağı, hafif ezilme; hareketi azaltta yok). Son söz `menu_stil.uss` sonundaki "DÜĞME SİSTEMİ" bloğunda.
- **Bitiş sayfaları (22 Ara)**: Sonsuz ralli kendi alt sayfası (Diğer modlar'dan; bant + rakip zorluğu + yarım saha + Oyna). Kariyer'de Turlar | Şampiyon yolu şeridi; Şampiyon yolu bandında basamağın şehri. Antrenman bandı Antrenman'ın kendisi, altında Smaç · Drop · Slice · Clear seçimi. Atölye'de takılı raket görsel bantta. Dolap vitrininin arkasında soyunma odası görseli (vitrin kamerası saydam temizler). Rakip Defteri kartında rakibin 3B figürü ve ipucundaki karşılığın drili. Bantlarda oyuncunun kendi karakteri (Kahraman): Sonsuz ralli, Günün maçı, Antrenman, Arkadaşlar, Şampiyon yolu; uzun başlıklı lig bandında yok.
- **Yarım maç kartı** (`.yarim-kart`, `UI/YarimMacKart.cs`, 1 Ocak 2027; yasin: düğme sayfanın simetrisini bozuyordu): büyük düğmenin yerinde, koyu yüzeyde skor tabelası (sen solda limon, rakip sağda orkide, tire kartın tam ortasında) ve eşit genişlikte iki düğme; eylem sağda ve sarı. Geri alınamayan eylemin onayı aynı kutuda, aynı boyda sorulur: güvenli düğme ilk dokunuşun yerine gelir, silen düğme 0,4 sn basılmaz ve sarı değildir.

## 13. Öğretici dili (yasin, 26 Aralık 2026: "her vuruşun nasıl yapılacağı eksiksiz öğrenilebilmeli")
- Bir vuruşun adı, hareketi ve ne zaman işe yaradığı yalnız `Core/Rehber.cs`'te yazılır; Nasıl oynanır, dersler, ilk oynanış ve maç içi koç satırı oradan okur. Yeni vuruş türü rehbere girmezse `BotMac` düşer.
- Gösterim dürüst: parmak, oyunun o vuruşu gerçekten okuduğu hız ve yolla kayar (`Rehber.Yol`). Figür oyuncunun kendi karakteri, solakta ayna.
- Üç basamak: İzle (gök) · Şimdi sen (limon) · Maçtaki gibi (beyaz). Yanlış vuruşta iki satır: ne çıktı, tek düzeltme (altın + ✗). Doğruda limon + ✓.
- Tek yüzey (27 Aralık, yasin: "kılavuz çizgileri, info alanı ... modern tasarıma kavuşturalım"): ray, kart, duraklat ve Göster/Geç dolu lacivert (#1B2340 %95), %12 beyaz ince kenar; kart köşesi 16, öbürleri tam yuvarlak. Arkadan kort çizgisi ve tribün okunmaz.
- Üç basamak en üstte, duraklatla aynı boyda ray: şimdiki dolu hap ve mürekkep yazı, öbürleri %68 beyaz. Oyuncunun ne yapacağı ilk okunan şey; kartta tekrar yazılmaz.
- Ders kartı tribün bandında durur; oyuncuların ayakları, raket ve topun düştüğü yer örtülmez. Yazı rolleri menüyle aynı (§3): ad 17 kalın (sağda bölüm · sıra, 13), nasıl 15 (yalnız bir punto küçülünce tek satıra sığıyorsa 14), hız rayı (hedefin adı rayın sağında). Sayının sözü kartın ikinci satırında; kortun üstünde büyük yazı yok.
- Parmağın yolu (`Game/KilavuzIz.cs`) tek parça yumuşak şerit, sahnenin içinde ve oyuncunun gerisinde: gövde, raket ve ayak hep önde. Durağan yol ince beyaz, ucu aynı şeritten; üstünden limon ışık akar, boyu parmağın hızı. Oyuncunun yanlış yolu altın. El yalnız basmadan önce görünür.
- Hız rayı: 8 kalınlıkta ince ray, hedef bölge dolu limon (öbürü %18 beyaz: parlaklıkla da ayrılır), beyaz topuz ölçülen hız; adlar rayın altında, hedefin adı limon.
- Antrenman görevleri aynı dilde (27 Aralık): üstte sayaç ve Bitir'i taşıyan ray, altında kısa kart (ad, `?`, `i`, tek satır, hız rayı). Tek satır ilk topta talimat, sonra kısa ipucu, parmak değince canlı okuma; kart boyu parmakla değişmez. Bitir altta durmaz: kaydıran başparmağın yolunda yanlışlıkla basılır. Sonsuz ve Serbest'te kart baştan kapalı, yalnız kenarda `i`.
- Antrenmanda duraklat maç gibi konuşmaz: skor ve rakip yerine ders ya da görev, "Devam et" ve "Baştan başlat".
- Derste "Tam orta" yazısı ve AKIŞ'ın altın kort çizgileri yok: sonucu yalnız kart söyler. Vuruş halkası yalnız "Maçtaki gibi" basamağında (görevde gösterim bitince) ve maçtakinin aynısı.

## 14. Çevrimiçi "Salon" (yasin, 27 Aralık 2026: "atmosferi daha profesyonel ve rekabetçi hale getirmeliyiz göz alıcı da olmalı"; ışık seçimi "Mavi final")
- Çevrimiçi tam sayfadır (`Game/UI/SalonEkran.cs`): üstte sahne, altta üç iş (Dereceli · Oda · Arkadaşlar) ve tek sarı eylem. Faz 4'ün görsel bandı ve arama kartı kalktı.
- Sahne tek pişmiş resimdir (`tool/gorsel/salon`: `oyun.py` çizer, `doku.py` keser). Rakibin köşesinin ışığı ayrı parçadır ve yalnız opaklıkla açılır; oyunda ek ışık, bloom ya da her karede çalışan kod yok. Dokular maç başlarken bırakılır.
- Solda oyuncunun kendi karakteri (Afis, Oyna sahnesiyle aynı kamera). Sağda kim olduğu bilinmezken karanlık beden: yüz, ad, lig uydurulmaz. Rakip bulununca gerçek kartındaki görünüş, ad, lig ve kupa gelir.
- Sen limon, rakip orkide: plaka çizgisi, kürsü, karşılaştırma satırı. Sarı yalnız eylem.
- Rakip bulundu 2,6 sn sürer ve kendiliğinden maça geçer; kazanınca ve kaybedince yazan kupa `Core/Lig` hesabıdır, reklam sözü değildir.
- Lig armaları (`LigAmblem.Buyuk`, `k3_lig_*`): süs ligle artar, renk tek başına anlam taşımaz.
- Kısa ekranda büyük ekranın yazısı başlığın arkasına düşecekse gizlenir; figürler, plakalar ve eylem her boyda görünür.
