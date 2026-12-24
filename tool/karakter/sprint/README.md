# Sprint III taban model (2026-12-21, yasin: "modeli oyuna base model olarak adapte edebilir miyiz, tüm animasyonları da düzgün şekilde koruyarak"; renkler: "Seçimle değişsin")

Kaynak: `Birdie_Smash_Sprint_III.glb` (yasin'in gönderdiği, Blender glTF I/O 4.3). İskelet (53 kemik) ve 47 klip oyuncak atletiyle birebir aynı:
`klip_karsilastir.py` 47 klipte her kemik + raket kafası dünya konumunu karşılaştırır (fark < 0,001 cm). Bu yüzden klipler eski
`oyuncak.fbx`'ten kayıpsız taşınır (FBX içe aktarmada `anim_offset=0`: varsayılan 1 kare kaydırıyordu), yalnız ağlar değişir.

```bash
python3 -I tool/karakter/sprint/doku.py BS_BaseColor.png <eski oyuncak_govde.png> /tmp/sp      # oyuncak_govde.png + oyuncak_boya.png
python3 -I tool/karakter/sprint/fbx.py <eski oyuncak.fbx> Birdie_Smash_Sprint_III.glb /tmp/sp/oyuncak.fbx /tmp/sp/rapor.json
python3 -I tool/karakter/sprint/tip_sac.py <oyuncak_kadin.fbx> /tmp/sp/oyuncak.fbx /tmp/sp/oyuncak_kadin.fbx 0 0 0   # Sprint saçı diğer tiplere
python3 -I tool/karakter/sprint/klip_karsilastir.py <eski.fbx> <yeni.fbx>                       # klipler aynı mı
BS_CARP_MODELLER=oyuncak python3 -I tool/karakter/carpisma_olc.py                               # baş küresi + gövde kesitleri
# Bilek anatomisi (her model için; çıktı Resources/karakter/MODEL.fbx'in yerine):
BS_MODEL=oyuncak python3 -I tool/karakter/sprint/bilek_onar.py <MODEL.fbx> /tmp/sp/MODEL.fbx /tmp/sp/bilek.json <MODEL_clips.json>
python3 -I tool/karakter/sprint/bilek_olc.py <MODEL.fbx> <MODEL_clips.json> /tmp/sp/bilek_olc.json   # bilek açıları
python3 -I tool/karakter/sprint/kol_sicrama.py <once.fbx> <sonra.fbx> <MODEL_clips.json>           # burgu ve titreme
python3 -I tool/karakter/sprint/raket_fark.py <once.fbx> <sonra.fbx> <MODEL_clips.json>            # raket temas farkı
python3 -I tool/karakter/sprint/bas_gir.py <once.fbx> <sonra.fbx> <MODEL_clips.json> carpisma.json MODEL
```
(GLB dokuları `BS_BaseColor/BS_Normal/BS_Roughness`, GLB'nin ikili bölümünden çıkarılır.)

- **Atlas** (2048 → 1024): üst yarı forma önü/arkası, sol alt ten boyaması (yüz, kol, bacak), sağ alt 6×6 düz renk hücresi (göz, kaş,
  ağız, saç, bant, ayakkabı, şort, raket). `oyuncak_govde.png` = bu atlas, sol üst çeyreğe eski 512 atlas konur (eski dört ayakkabı
  çeşidinin `body` yüzlerinin UV'si oraya taşınır). Ten yeri piksel konumundan bilinir (`PlayerView.SprintTen`).
- **Boya dokusu** `oyuncak_boya.png` (gri): forma, kolluk, şort, saç, bant, bileklik, ayakkabı üstü = gri × seçilen renk (Unity
  `PlayerView.BoyaMalzeme`). Grup başına referans hücre tabana (forma .8, saç .6, diğerleri .8) oranlanır, koyu biye (.22) her renkte koyu
  kalır. Seçim yoksa ("Modelin rengi") parça atlasın kendi rengini alır; forma hep takım rengi (oyuncu/rakip ayırt edilir).
- **Parçalar** (UV hücresinden rol): `sp_yuz/kol/bacak__deri`, `sp_tisort__forma`, `sp_kolluk__forma` (adlarında `_forma__` yok:
  KarakterImport UV0'ı ezmez, desen UV'si UV2'ye), `sp_sort__sort`, `sp_bacak__sort`, `oy_bant__bant`, `oy_bilek__bilek` (iki bilek),
  `sac_sprint__sac`, `ayk_klasik__ayakkabi` (`ayk_ust_sp` + `oy_body`), `oy_govde__govde` (el, boyun). Raket, işaretler, servis topu,
  15 eski saç ve 4 eski ayakkabı eski FBX'ten.
- **Sadeleştirme** (Decimate collapse, X simetrisi): 43,4k → ~19k üçgen (varsayılan görünüş: Sprint saçı, klasik ayakkabı, bant ve
  bileklik dahil). Bileklik ayrı parça olduğu için sadeleştirilmez (kenarı yırtılıyordu).
- **Eski saçlar** yeni başa: yatay ×1,11/×1,09, sonra baş yüzeyinin 6 mm dışına itilir (BVH). Sprint saçı diğer üç tipe baş kutusuna göre
  ölçeklenip aynı itmeyle eklendi (BotMac: her saç her tip FBX'inde).
- **Bant ölçüsü** `_clips.json` `bant`: dz .0123, df -.0004, r .1342 (yeni bant); elips oranları yeni baş + kısa saçtan, eski ölçümün
  aynı yöntemle saklanan değere oranıyla düzeltildi (yan .944, üst 1.052, ön 1.058, arka 1.148).

## Saç ve kaplama kalitesi (2026-12-22, yasin TF 289: "saç kaplamasında sorun var, kalite çok düşük")

```bash
python3 -I tool/karakter/sprint/sac_doku.py /tmp/sp <eski oyuncak_sac.png>       # oyuncak_sprint_sac(.png, _renk, _n) + oyuncak_sac 512
python3 -I tool/karakter/sprint/baski.py BS_BaseColor.png /tmp/sp                # oyuncak_baski.png (amblem, göğüs çizgisi, sırt çizgisi)
python3 -I tool/karakter/sprint/kalite.py <oyuncak.fbx> <sprint.glb> /tmp/sp/oyuncak.fbx /tmp/sp/rapor.json
python3 -I tool/karakter/sprint/tip_sac.py <TIP.fbx> /tmp/sp/oyuncak.fbx /tmp/sp/TIP.fbx 0 0 0     # guclu, uzun; eski Sprint saçını kendisi siler (kadın tipi ayrı geliyor)
```
- **Neden kötüydü:** saç UV'si atlasın düz renk hücresindeydi (tutam başına ~20×30 px, ASTC 6×6'da 3×5 blok). `fbx.py` GLB'nin UV/normal
  dikişinde ayrılmış köşelerini kaynaştırmadan sadeleştirmişti: yaka, etek, şort, bacak, ayakkabı ve saç yırtıktı.
- **`kalite.py`:** önce kaynaştırır, sonra sadeleştirir (kıyı, UV dikişi ve rol sınırı korunur), normali tam ağdan aktarır. Ayakkabıda yalnız
  düz yüzler birleşir (ince katmanlar çökertmede iç içe giriyordu). ~19k → ~34k üçgen, GPU köşesi 15,5k → 22,5k.
- **`sac_kur.py`:** tutam, kabuk ve kütleyi eğriyle sıklaştırır; UV tutam boyunca, aynalı (dikişsiz). Malzeme adı `sp_sac`.
- **Unity:** `PlayerView.SprintSacMalzeme` (gri × seçilen renk; seçim yoksa `_renk`), `BaskiMalzeme` (formanın üstüne ikinci malzeme, Standard cutout).
- `fbx.py` çıktısı artık ara adımdır: sıfırdan üretimde `fbx.py` → `bilek_onar.py` → `kalite.py` → `tip_sac.py`.
## Kadın hali (2026-12-22, yasin: "Kadın versiyonu da buraya ekle", kaynak dosyası Birdie_Smash_Female.glb)
- "Atletik kadın" tipi (`oyuncak_kadin`) Sprint'in kadın haline geçti. Yasin'in dosyasında 53 kemik ve 47 klip Sprint III ile birebir
  (klip farkı 0), atlas aynı; yüz, gövde, forma, kol, bacak ve bant kadın biçiminde (en çok 3,9 cm fark, gövdede).
- Saç: dosyadaki gibi Sprint saçı + at kuyruğu (3840 üçgen, sadeleştirme yok). At kuyruğu dosyada ayrı düz renk malzemeydi; oyunda tek
  `sp_boya` malzemesi için `kadin_hazir.py` onu atlasın saç hücresine UV'ler. Kadın atlasında saç hücreleri kestane (at kuyruğunun
  rengi), "Modelin rengi" seçiliyken saçın tamamı kestane.
- Yol: `kadin_hazir.py` → `fbx.py` (taban eski erkek FBX, ORAN'da saç yok) → `doku.py` (`oyuncak_kadin_govde/_boya`) → `bilek_onar.py`
  (erkekle aynı sonuç, kemik farkı 0).
- `carpisma.json` `oyuncak_kadin` yeniden ölçüldü; bant ölçüsü erkekle aynı (kafatası değişmedi); boy .87 (eski kadın tipi gibi).
  Yüz ön yüzeyi 6–7 mm geride: Aksesuar göz kapağı ve ağız z'si buna göre.

## Yüz mimikleri (2026-12-22, yasin: "Animasyon fizik atmosfer ve mimikler gerçekçi ve eğlenceli olmalı", "Göz kapaklarının da mükemmel gözükmesi gerek her açıdan hareketleri de garip durmamalı")

```bash
python3 -I tool/karakter/sprint/mimik.py <işlenmemiş oyuncak.fbx> oyuncak_govde.png <Resources/karakter/oyuncak.fbx> /tmp/rapor.json   # kadın için oyuncak_kadin
```
- Girdi her zaman şekil anahtarı eklenmemiş FBX olmalı (eski koyu ağız ve diş adaları ölçülüp silinir). Model dosyası değişince (anatomi,
  kalite) betik yeniden çalışır; `<model>_mimik.json` (yüz noktaları) da yeniden yazılır.
- 21 kanal (Aksesuar.KANAL), kırpan anahtarların ara kareleri (~25/~50/~75). Göz katmanı kapak çizgisinde kırpılır, kirpik ve kaş iner; ağız
  U/L eğrilerinden ızgara (koyu iç, üst/alt diş, dil). Ofsetler tene 1,2–2,2 mm.
- **Yüz noktaları (yüz eşyaları için):** `karakter/<model>_mimik.json` yedi noktanın (ust_dudak, alt_dudak, cene, yanak_sol, yanak_sag,
  kas_sol, kas_sag) mimik çerçevesindeki yerini ve her şekil anahtarındaki kaymasını tutar. Unity'de bu noktalar yüz çerçevesinin
  (`Aksesuar.YuzSet.kok`) çocuğu `nokta_<ad>` Transform'larıdır; `Aksesuar.Uygula` ağırlıklar değişince yerlerini yazar. Bir eşya
  `PlayerView.YuzaBagla(parca, "ust_dudak")` (ya da `Aksesuar.YuzaBagla(yuzSet, parca, nokta)`) ile bağlanır: dünya pozu korunur, sonra
  nokta ile kayar (bıyık üst dudağa, sakal çeneye, yanak boyası yanağa, kaş üstü eşya kaşa). Gözlük bağlanmaz (burun kökü oynamaz). Noktanın yeri bir kaç mm tenin altında olabilir; eşya kendi
  yerinde kalır, nokta yalnız kaymayı taşır.
  Mimik çerçevesinin merkezi Unity'de bas__isaret kökeninde değil; Aksesuar'ın Unity karelerinden ayarlı GOZ/AGIZ değerlerinden çözüldü
  (Blender (0, -.021, .873)), ekran turu `mimik_*_nokta_*` karelerinde noktalarda kırmızı küre var.

## Koltuk altı ve sırt dikişi (2026-12-24, yasin: "Altısını da hazırla")

```bash
python3 -I tool/karakter/sprint/kol_dikis.py <MODEL.fbx> /tmp/sp/MODEL.fbx /tmp/sp/kol_dikis.json   # Sprint, kadın, Uzun, Güçlü; en son adım
```
- **Turuncu parça:** kolluğun içindeki kol derisi, kol kalkınca kumaşı delip çıkıyordu. Görünmeyen deri ve gömlek ucu silinir; gömlek ve kolluğun ağzı omuz
  fitilinin altında birleşir.
- **Tırtık:** gövde ağında eski sırt dikişinden kalmış iki kırıntı yeni biyenin yanından çıkıyor, kumaş da biyeden ayrı ağırlık taşıyordu. Kırıntının yüzleri
  silinir, kumaş biyenin altında biyenin ağırlığını alır, yarık koyu üçgenlerle kapanır.
- **Koltuk altındaki kama:** kol geriye ve yukarı gidince (baş arkası vuruş) kolluğun ağzı gömlek ucundan ayrılıp küçük bir delik açıyordu (r993). Kolluk ağzının
  kopyası gömlek ucuna iki yüzlü kumaş üçgenlerle bağlanır; kol aşağıdayken kolluğun içinde kalır, beden başına en çok 192 üçgen.
- **Kolluğun ucu:** kolluk ile turuncu şerit arasında 2–6 mm boşluk vardı (Uzun, Güçlü); silinen derinin yerinde saha görünüyordu (r1015). Uç sırası şeridin altına 1 mm girer.
- Dosya Blender'dan geçmez: klipler, kemikler, şekil anahtarları ve diğer ağlar bayt bayt aynı kalır. Gövde FBX'ini yazan başka bir iş (yüz, ağız, göz) bundan sonra
  girerse betik onun çıktısında yeniden çalışabilir; aynı dosyada iki kez çalıştırılmaz.

## Güçlü ve Uzun yüz zinciri (2026-12-24)
Sırayla, her adım öncekinin çıktısında: `kapak.py` → `agiz_insan.py` → `goz_insan.py` → `bogaz.py` (yalnız Güçlü) → `kol_dikis.py` → `sac_sakak.py` → `yanak_sis.py`.
```bash
python3 -I tool/karakter/sprint/sac_sakak.py <giriş.fbx> oy_govde__govde <çıktı.fbx> /tmp/sac.json     # saçların alt kenarı kafaya oturur
python3 -I tool/karakter/sprint/yanak_sis.py <giriş.fbx> guclu|uzun <çıktı.fbx> /tmp/yanak.json          # yanak şişirme yuvarlak tümsek
```
- `goz_insan.py` kırpma ve kısık göz karelerini yeniden zamanlar: kapak kenarı bademin görünen üst/alt kenarından iner (%25'te açıklığın dörtte biri).
- `goz_insan.py` Blender'dan geçtiği için sonraki adımlardan geçmiş dosyaya farkı `aktar.py <taban.fbx> <goz çıktısı> <öteki.fbx> <çıktı.fbx>` taşır (yalnız köşe ve şekil anahtarı).
- `sac_sakak.py` ve `yanak_sis.py` Blender'dan geçmez: yalnız saç köşeleri ve `yanak_sis` anahtarının farkları yazılır.
