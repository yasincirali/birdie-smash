# Sırt ürünleri (pelerin, kanat, kuyruk, taşınan eşya)

27 ürün Sprint gövdesinde numpy ile modellenir, dokusu kodla boyanır, oyunda takanın bedenine uydurulur. Blender gerekmez.

| Dosya | İş |
|---|---|
| `beden.py` | 11 bedenin sırt çerçevesi, poz ve gövde yüzeyi tablosu |
| `tuval.py` | 512² renk + yükseklik (normal) boyacısı |
| `kalip.py` | pelerin kalıbı, parça kurucular, deri ağırlığı |
| `pelerin.py`, `esya.py`, `esya2.py` | ürünler (`esya2.py` 2026-12-23: top tüpü, kurma kolu, balonlar, bastonlar, fişekler, çam ağacı, süpürge, fasulye, davul, yelpaze, raket çantası) |
| `kol.py`, `kol2.py`, `bel.py`, `bel2.py` | kol ve bel ürünleri (`kol2.py`, `bel2.py` 2026-12-23: kalan 11 kalkan, 9 bel eşyası). Çapa köşe başına da verilir: kuyruk halkaları gövdeyi izler, kazan ve simidin çeperi yumurta gövdede yassılmaz. Etekler `onde` ile şortun önünde kalır |
| `giydir.py`, `kumas.py` | bedene uydurma ve kumaş; `Core/SirtKalip.cs` ile aynı hesap |
| `onizle.py`, `ciz2.c` | Unity Standard'a yakın önizleme çizici |
| `olc.py`, `kesis.c` | 47 klibin her karesinde kol, el, raket, bacak, gövde ve baş kesişimi |
| `disa.py`, `paket.py` | `Resources/karakter/aks/<id>.bytes` (BSA5; BSA4'ün kayıpsız sıkışık hâli, oyun ikisini de okur), `sirt_<id>.png`, `_n.png`, `sirt_beden.bytes` |
| `parite.py` | numpy ↔ C# karşılaştırma girdisi (`tool/unity_test/KumasOlc.cs`) |

- Ürün değişince: `python3 disa.py esya.melek`. Beden (FBX) değişince: `python3 disa.py --beden`.
- Oyunda 11 bedende tablo: `ekran/kisa-utablo-*`.
- Klip değişince: `N=4 python3 olc.py oyuncak pelerin.sovalye esya.melek` (N: kaç klipte bir).
- Boyut: ürün rengi ASTC 8×8, normali 6×6; ince desenliler `Editor/DokuAyar.cs` listelerinde eski blokta. Yeni ürün listeye girmeli mi: `astcenc -cs … 8x8` ile renk < 36 dB, normal (6×6) < 32 dB ise evet.
- Tavşan ve pandada bel eşyası kedinin gövde tablosunu kullanır (`SirtKalip.Tablo`): kuyruk topu çeperi aşağı çekmez.
- Hamamböceğinde pelerin takılıyken sert kanat kılıfı karnın içine alınır (`kabuk_ic` şekil anahtarı: `Editor/KarakterImport.KabukIc`, `Game/SirtAg.KabukIc`). Ölçüm: `python3 kabuk.py hamambocegi önce|sonra smash,jump`.
- Kural: arkadan bakan maç kamerasında ayak işi, vuruş kolu ve raket açık kalır. Etek diz üstünde biter; kanat 40° geriye bakar. Işıma ve parlama yok.

## Şapkalar (2026-12-23)

Dolaptaki 46 şapka (Court Pop'un üç şapkası dışında hepsi; kep, ters kep, bere, kedi, kulaklık, tavşan, büyücü, yıldız, demir, şövalye, taç, kapşon, gece büyücüsü, mantar, iki dev tüy top, balkabağı, çiçek taç,
kurbağa, tek boynuz, kırmızı başlık, dondurma, hasır, sombrero, Viking miğferi, Noel Baba şapkası, Yılbaşı ışıkları, Ren geyiği boynuzu) dokulu tek ağ (BSA4 tür 5). Kimlik, ad, fiyat ve seviye aynı.

- `bas.py` baş yüzeyi (dört beden, yedi maskot), takılı saçın yüksekliği, uydurma. `python3 bas.py` → `aks/sapka_beden.bytes`. Oyundaki eşi `Game/SapkaAg.cs`.
- `baslik.py` ortak parçalar (kabuk, siper, biye, bant, metal), `sapka1.py` … `sapka7.py` ürünler, `disa.py` yazar.
- Köşenin saç payı: 0 baş (saç altta yatar), 1 saçın yüksekliği eklenir (bant, kulak), 2 çevre ortalaması eklenir (taç, çiçek taç). 3 çarşaf (Tüycük'te baş farkı çevre boyunca ortalanır), 4 sert (tencere, fes, kavuk, kek: başın enine göre kalıp olarak büyür). Çapalı parça bütün kayar.
- Saç: örten yeni şapkada saç yalnız şapkanın içinde yatar (kip 3); kısalan saçlar `s_kisa`, at kuyruğu `s_alt_kuyruk`, başı tümden örten başlıklarda `s_alt`.
- Maskotta eski ağlı şapkalar da (boynuz, tencere, fes, Court Pop…) maskotun baş yüzeyine oturur: Game/SapkaOturus.cs `Maskot`, önizleme `maskot.py`, ekran turu `ekran/kisa-msapka-*`. Önceden insan başına göre duruyor, .5-.85 birim baş havada kalıyordu.
- `olcbas.py` raket, el ve kolun şapkaya girişi. 47 klip, 1379 kare, kalite/vurus-bilek klipleri (4300586), Sprint, kısa saç; raketin girdiği kare, önce → sonra:
  Sombrero 267 → 109, Yıldız 252 → 78, Hasır 243 → 82, Balkabağı 233 → 152, Gece büyücüsü 184 → 68, Mantar 55 → 48; Büyücü 72, Kep 34, Viking 32 → 27, Noel 51 → 24 (külah raketin öbür yanına devrilir). Kalanların çoğu başın çevresinden vuruşta (rth).
