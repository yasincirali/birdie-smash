# Karakter sprite üretimi

Oyuncu figürü Blender'da (bpy, `pip install bpy`) parçalı gövde + iki-kemik IK ile kurulur; eklem
konumları hedef olarak verilir, uzuv boyları hiç bozulmaz. 10 klip × 2 bakış render edilir,
`sheet.py` sprite sheet + maske (R forma, G raket çerçevesi, B kafa bandı; ayrı bileklik) +
`spr.js` (base64) üretir; `spr.js` oyun dosyasındaki `SPR_META`/`SPR_SRC` bloğunun yerine geçer.

```bash
python3 -I karakter.py -- /tmp/bs full      # ~3 dk CPU (keys: yalnız anahtar pozlar, önizleme)
python3 -I sheet.py /tmp/bs                # klip başına renk/maske/bileklik PNG → spr.js
```

Arcade görünüm (2026-10-23, yasin "Sportif arcade"): `BS_STIL=sportif BS_OLCEK=2 python3 -I karakter.py -- /tmp/gA full`
(büyük kafa/el/ayak, cel gölge, dış çizgi, 2× hücre). Yüz çizgileri (kaş, kirpik, ağız) gölgelendiricide `yuzuv`
koordinatından çizilir (`insan.py` `_yuz_dugum`). 360° ve hakemler aynı `BS_STIL` ile `tur` / `hakem` modlarında.

## Vuruş biyomekaniği turu (2026-10-24, `arastirma/animasyon_denetimi_2026-10-24.md` #6–#9, #12–#15)

- **Kare ızgarası:** `sample()` anahtar zamanlarını kare ızgarasına oturtur; her anahtar pozu bir karede birebir çizilir.
  Klip `hit`/`hold`/`drop` kare numaralarını taşır ve `meta.json` klip kaydına yazılır (oyunun `CLIP_HIT`,
  `PREP_KARE` değerleri buradan: `CLIP_HIT = (hit+0,05)/n`, `PREP_KARE = hold`).
- **Temasa hızlanarak:** temasa giren parça u², çıkan parça 1-(1-u)²; diğerleri kosinüs. `drop` klibi `yavas=True`.
- **Raket düşüşü:** `S_DROP` (kupa `S_PREP` → düşüş → temas). smash/clear/jump/drop 14 kare, aynı ızgara
  (0 hazır, 2 kupa = bekleme, 5 düşüş, 9 temas); ilk 6 kare dördünde aynı (aldatma).
- **Kalça önden:** pozda `pelvis` (twist işaretiyle); yoksa eski kural twist·0,35. `lead=1` leğeni bekleme karesinden
  sonra bir kare önden okur.
- **Ön kol burulması:** `burgu=1` olan pozda `rkFace` avuç yönüdür; `insan.on_kol_burgu` üst kol/ön kol/el arasında
  paylaştırır, nötr = dirsek bükme düzlemine dik avuç, ±100°. `burgu` yoksa eski görünüm birebir (360° verisi değişmez).
- **Dirsek:** `bukuk(poz, açı)` bilek hedefini kol boyunun içine çeker (kill 120°, net/alçak/hamle 150°).
- `rk` ve `rkFace` küre üstünde karışır (slerp); ters yönlü anahtarların ortası artık sıfırdan geçmez.
- Yeni klipler `drop` (clear gövdesi, yavaşlayan temas, kısa takip) ve `net` (low gövdesi, takipsiz) listenin sonunda.

## İki model (2026-10-24, yasin: "iki modeli de seçenek sun, defaultta gerçekçi olmayan olsun")

- **Oyuncak 3B** (varsayılan, 2026-10-26 yeniden tasarım; yasin: "fiziksel olarak gerçekçiye yakınsat, modellerimiz iyi
  görünmeli"): `oyuncak.py`. KayKit chibi'nin iri başı yüksek kameradan gövdeyi örtüyordu; 2026-10-26'da ~7,3 baş boyunda atletik
  gövde (2026-10-27'den beri oyuncak oranı, aşağıda) (MakeHuman CC0 taban ağ + makro hedefler: kas .78, kilo .36; baş ×1.07, göz bölgesi ×1.24, el ×1.06 — stilize
  ama oransal). Kıyafet ayrı ağ değil, deri ağın kendisi alanlarla kesilip (yaka V'si, raglan biye, kol/etek/şort/çorap
  çizgisi) bölge başına normal yönünde kalınlaştırılır ve sınır basamağı duvar yüzlerle köprülenir: kıyafet deriyle aynı
  ağırlıkları taşır, smaç/hamlede ayrılmaz, yırtılmaz. Ayrı parçalar: göz (sklera/iris/bebek + ışık), kaş/kirpik şeridi,
  saç kabuğu (saç çizgisi alanıyla kesik, perçem + tutam), bant ve bileklik halkası, dışbükey zarflı spor ayakkabı +
  iki katlı taban (beyaz ara taban, kırmızı dış taban). İskelet UE adlı (Calibrate'in aradığı head/pelvis/upperarm/
  foot/ball/thigh/calf), parmaklar 3 boğum, iki elde (2026-10-26 tutuş turu; aşağıda). Ball kemiği taban altından 0,02 birim
  yukarıda (PlayerView.Zemin 3,5 cm sözleşmesi). Ayarlar `BS_OY_*` ortam değişkenleri.
  `BS_MODEL=oyuncak python3 -I tool/karakter/unity_fbx.py -- /tmp/oy oyuncak` → `oyuncak.fbx` + `oyuncak_clips.json`.
  - **Oyuncak oranı** (2026-10-27, yasin: "Oyuncak 3B daha tıknaz sevimli karikatür tipler olmalıydı"): ~7 baş boylu
    gövde yerine ~3,4–3,5 baş boyu. Parçalar (kıyafet kesimi, yüz, saç, bant, ayakkabı) gerçek oranlı gövdede kurulur, sonra
    hepsi `_oran()` ile kemik kemik bükülür: kemik yönü korunur, eksen boyunca kısalır, kesitte kalınlaşır (`govde`, `kol`,
    `bacak`, `boyun`, `klav`), baş çene hizasından (`bas`), el bilekten (`el`), ayak+ayakkabı ayak bileğinden (`ayak`, ayakkabıya
    ek en/yükseklik) büyür; zincirde çocuğun yeni başı ebeveynin dönüşümünden gelir (eklemde deri yırtılmaz). Yüz MakeHuman
    'child' yaş hedefleriyle baş bölgesinde karışır (`BS_OY_COCUK` .85; yuvarlak yanak, küçük burun), göz ×1,42, kaş yukarıda,
    dudak ağız köşelerinden kurulan elips alanla kesilir. Saç kabuğu bandın üstünde ×1,6 kalın (`sac_ayk.HACIM_W` biçime göre),
    ek parçalar baş merkezinden ×1,18. Son ölçek bacaktan değil tipin boyundan (`boy`, ten tepesi; saç hariç).
    Dinlenme duruşu ölçümü (model birimi, ×1,75 = oyun metresi; `idle` pozu, raket hariç):

    | tip | boy eski → yeni | gövde eni (kollar dahil) eski → yeni | omuz eski → yeni | baş boyu |
    |---|---|---|---|---|
    | atlet | 0,925 → 0,945 | 0,493 → 0,587 | 0,230 → 0,312 | 3,42 |
    | kadın | 0,914 → 0,827 (−%12,5) | 0,434 → 0,429 (−%27) | 0,174 → 0,185 | 3,56 |
    | uzun  | 0,914 → 1,070 (+%13) | 0,468 → 0,582 | 0,194 → 0,264 | 3,46 |
    | güçlü | 0,932 → 0,919 | 0,527 → 0,731 (+%25) | 0,256 → 0,418 | 3,49 |

    (yüzdeler atlete göre; eskide tipler arası boy farkı ≤ %2, en farkı ≤ %12 idi). Gövde ~8k üçgen (eski 7,3k: bacak bir
    kademe az sadeleşir, kalınlaşan bacakta çokgen diz görünüyordu).
    Temas yayı: kısa kol ve alçak omuzla raket kafası temas karesinde eski modelden aşağıda. Önlemler: boy +%8, raket 1,0
    (eski 0,8), yüz önündeki bilek hedefi iri başın dışına itilir (`OyIskelet.hedef`), servis kliplerinde iki bilek 0,12
    birim yukarı (Core servisi 0,82–1,02 m'den atar). Kalan fark (eski kafa konumuna uzaklık, oyun metresi, 19 vuruş klibi):
    medyan 0,25–0,31, p90 0,31–0,36; en büyük bh_kill (0,5–1,4 m, raket yana yatıyor). Unity uzanma katmanı
    (`PlayerView.Uzan`) bu farkı kol IK'sıyla kapatır; gerçek raket–top p90'ı ekran turunun `*_temas.csv`'sinden okunur.
    Tanı: `unity_fbx.py` her temas karesinin kafa konumunu `<ad>_kafa.json`'a yazar (Resources'a kopyalanmaz).
  - **Performans bütçesi** (2026-12-23: geçerli sınırlar `docs/performans.md`; aşağıdaki sayılar eski modelin geçmişidir. yasin: "her telefonda akıcı"; ekranda 4 figür): gövde ~7,3–7,4k üçgen (govde+forma+bant+bilek; raket ayrıca ~1k),
    seçili saç (0,5–1,7k) + ayakkabı çifti (1,2–1,8k) ile ekrandaki en ağır figür ~10,7k; 53 kemik (iki elde 5×3 parmak:
    tutuş ve servis kıskacı kemikle okunsun diye), FBX ~2,9 MB (`BS_OY_ANIMSADE` 0,01 anahtar sadeleştirmesi; kayıpsız, 6,3 →
    2,9 MB). Sabit renkli her şey TEK derili ağ
    `oy_govde__govde` + TEK malzeme `oy_body` + 512 px renk atlası (`<model>_govde.png`; tip başına AYRI atlas, çünkü ten ve
    ayakkabı hücreleri tipe göre değişir; dışa aktarma klasörüne yazılır;
    Resources/karakter'e kopyalanır, PlayerView.DokuMalzeme "body" adlı malzemeye bağlar). Ayrı kalan yalnız Unity'nin boyadığı
    `oy_forma__forma`, `oy_bant__bant`, `oy_bilek__bilek` + seçili 1 saç (`oy_sac`) + 1 ayakkabı (`ayk_ust` + atlas):
    ekranda en çok 6 derili renderer. Şort atlasta lacivert (hakem rengiyle aynı).
  - **İç içe geçme çözücü** (`Carpisma`, `Oyuncak.coz`): her pozda derili ağ ölçülür; el/ön kol/üst kol gövde-baş-bacağa,
    baldır öbür bacağa, taban ve raket zemine, raket gövdeye girerse hedef itilir ve IK yeniden çözülür (bilek ≤7 cm, raket
    adımda ≤6°, toplam ≤25°). `ara_kare`: unity_fbx iki ara pozu da (mix) kurar, çözücü onlarda da çalışır (hızlı geçişte
    anahtarlar temizken arada ayak zemine 7 cm giriyordu). Ölçüt: her karede en küçük işaretli uzaklık (içeride < 0).
  - Raket ölçeği 0,8 (`BS_OY_RAKET`; 1,0 = oyunda 1,18 m). `insan.RAKET_LOD` raketin üçgenini düşürür (None = eski geometri).
- **Tutuş, tipler, saç, ayakkabı** (2026-10-26, yasin: "raket tutuşu net ve detaylı, 5 parmak badmintonun doğasındaki gibi
  ... tip seçebilme, garip saçlar ... ayakkabı seçebilecek"). Varlık sözleşmesi (C# tarafı buna göre):
  `/mnt/project-files/birdie-smash/komple-oyun/karakter_varlik_sozlesmesi.md`; tutuş kaynakları:
  `/mnt/project-files/birdie-smash/arastirma/tutus_notlari.md`.
  - **Parmaklar:** iki elde 5 parmak × 3 boğum (53 kemik). Uç boğumu orta boğuma katmak FBX'i ~1,9 MB küçültürdü ama
    yakın planda parmak ucu sapın üstünde düz dururdu (tutuşun okunduğu yer orası); bütçe ölçülüp karar verildi
    (sözleşme v1'deki boyutlar). El deri ağı sadeleştirmede korunur (`BS_OY_ELKORU`), parmaklar kıymıklaşmasın.
  - **Tutuş katmanı** `tutus.py`: klibe göre tutuş (el sıkışma / başparmak / panhandle / parmak), el yönü raket
    çerçevesinden, ön kol burulması + bilek sınırı; artakalan açı avuçta kaymaya bölünür: sapı eksen dışına eğme ≤20° (`BS_TT_KAYMA`),
    sap ekseni çevresinde parmaklarda çevirme ≤70° (`BS_TT_BURGUK`; oyuncular forehand↔backhand geçişinde sapı parmakta
    çevirir, eğmez). Bu da yetmezse el öbür tutuşa geçer (on↔bh, kil→bh; 0,35 rad ceza ki sebepsiz geçmesin) — yüksek
    backhand hazırlığında raket gövdeye 6–9 cm girmesin diye. Temas çevresinde (gerilim ≥ 0,9) klibin tutuşu kilitli:
    vuruşun okunduğu karede tutuş klibin adıyla tutarlı kalır. Parmaklar sapa ızgara eniyilemesiyle sarılır,
    deri ağıyla son denetim; gerilim temasa doğru sıkılaşır. Sol el serviste topu tüyünden çimdikler. Poz sözlükleri
    (karakter.py) değişmedi; `unity_fbx.py` klip/kare bilgisini `OY.klip_bilgi` ile verir.
  - **Atlas ve FBX aynı üretimden olmalı** (2026-12-22, yüz lekesi): atlas hücre sırası her koşuda değişebilir. `<tip>_govde.png` tek başına
    yenilenirse ağ yanlış hücreyi okur (güçlü ve uzunda dudak şort lacivertiydi). Birini değiştirince ikisini birlikte kopyala.
  - **Tipler** (`BS_OY_TIP`: atlet, guclu, kadin, uzun; `TIPLER` sözlüğü): aynı iskelet adları ve klipler, MakeHuman
    makro hedefleri (cinsiyet, kas, kilo, boy oranı, etnik karışım) + omuz/kalça genişliği. Her tip kendi FBX'i
    (`oyuncak.fbx` = atlet, geriye uyum; `oyuncak_<tip>.fbx`), kendi atlası, `_clips.json`'da `tip` alanı.
  - **Saç** (`sac_ayk.py`, 11 biçim + kel): kafa derisinden kabuk (saç çizgisi alanla kesilir) + yordamsal parçalar
    (at kuyruğu tüpü, topuz elipsoidi, mohikan testere yelesi, anime dikenleri, örgü sıraları, dread tüpleri, mullet ense
    kanadı). Ağırlık en yakın 6 deri köşesinden (baş/boyun/üst sırt): at kuyruğu ucu sırtı izler. AO 14 ışınla pişip
    UV v'ye yazılır, u tel deseni; ortak doku `oyuncak_sac.png` (gri çarpan, Unity saç rengiyle çarpar). Saç oyunda
    görünen (sadeleştirilmiş) deriden en az 3,6 mm dışarıda (`aralik`, `aralik_son`; ince saçta ten lekesi deliyordu).
  - **Bant** deriye oturur (eskisi varsayılan saçın üstüne ölçülüyordu): her saç bandın altında `BANT_KAL`'a ezilir; ezme
    `BANT_SIK`'i (1,1 cm) aşan saçta bant gizlenir (`_clips.json` `sac[].bant=false`; ölçüm: yalnız afro).
  - **Ayakkabı** (5 çeşit): sayanın dışbükey zarfı (çeşide göre burun, en, hacim, bilekli yaka) + katmanlı taban (orta
    taban yan duvarı/taşması, karbon plaka). Taban altı hepsinde aynı: Zemin sözleşmesi değişmedi. Saya `ayk_ust` yuvası
    (Unity boyar), taban/topuk/şerit/bağcık atlasta (`oy_body`); bölgeler alanla kesilir (yüz seçimi seyrek ağda kamuflaj
    lekesi bırakıyordu).
  - **Çözücü** yalnız tipin varsayılan saçı ve klasik ayakkabıyla ölçer (afro her tipte kol yolunu iterdi); en hacimli
    saçla kalan girme denetimde raporlanır. Çeşitler render'da gizli (`BS_OY_SACSEC`, `BS_OY_AYKSEC` seçer),
    `unity_fbx.py` hepsini FBX'e koyar.
- **Ayak işi turu** (2026-11-05, yasin: "geri geri koşarken badmintonun doğasına uygun değil", "file önünde adımlama ve
  vücudun şekli doğru gözükmeli"): hamle (lunge, bh_lunge) ve file vuruşu (net) temasta ön diz ~90° (baldır dik, kalça ön
  ayağın bir uyluk gerisinde ve alçak), arka bacak uzanık (diz 25–50°), raket önde, başı bilek hizasında, yüzü açık; net artık
  low'un gövdesini paylaşmaz (low'da raket başı yere bakıyordu). Geri çekilme: yeni `geri_r/geri_l` (yan dönük uzun chassé
  sıçraması, ayaklar çaprazlanmaz, raket overhead hazırlığında, sol kol topa; oyun gövdeyi 90° çevirir, klip yana gider),
  hızlı geri çekilmede kros yerine (Match.AyakIsi `geriYon`); yavaş geri adım `back_r/back_l` fileye bakarak geri geri koşu
  değil, ~48° yan dönük chassé. Ölçü: diz açıları oyuncak gövdesinde (`OY.T` hpR/knR/anR), yandan Cycles render ile bakıldı.
- **Oyuncak (KayKit, arşiv)**: `oyuncak_kaykit.py`, `BS_MODEL=oyuncak_kaykit`; KayKit Adventurers Rogue (CC0) gerekir.
- **Adım boyu** (2026-10-26, fizik denetimi): `unity_fbx.py` ayak işi döngülerinin (run, chasse_r/l, fwd, back_r/l) bir turda
  taşıdığı yolu basan ayaktan ölçüp `<model>_clips.json` `adim` alanına yazar (model birimi; Unity × SCALE ile ADIM_BOY'u ezer,
  ayak kaymaz). Koşu ve öne adımda ayak kaldırma evresi düzeltildi (geri vuruşun bir kısmı havadaydı); chassé alçak gövdeyle
  geniş. Hamle ön ayağı ~1,2 m, low/net bileği +10 cm, yorgunda raket dizde yatay. bh_over'da boş el sırtın arkasından gövdenin
  sol-önüne alındı (READY'ye dönüşte ön kol gövdeden geçiyordu), hazırlıkta raket eli çeneden 4 cm açıldı.
- **Gerçekçi**: Microsoft Rocketbox Sports_Male_02 (MIT, `aday.py`; FBX + dokular `tool/bulut_kurulum.sh` ile `~/AnimationLibrary/rocketbox`'a
  iner). Oyundaki blok adı `rocketbox`. 2026-10-26 revizyonu (yasin: "modellerimiz iyi görünmeli"):
  - kıyafet `rocketbox_kit.py`: futbol formasının dokusu UV adası + dinlenme z'si + baskın kemiğe göre badmintona boyanır
    (düz gri forma + koyu yaka/raglan/kol ağzı, lacivert şort, kısa beyaz çorap, beyaz kort ayakkabısı, kauçuk taban;
    krampon çivileri düz kalın tabana indirilir). Forma yüzleri `__forma` (oyun takım rengiyle çarpar);
  - normal + parlaklık haritaları (`rocketbox_govde_n.png`, `_mg.png` …; Unity tarafı için C# yaması gerekir, rapor);
  - mobil bütçe: 28 yüz kemiği başa katılır (52 kemik), köşe başına ≤4 ağırlık, FBX doku gömmez (4,5 MB), 8,1k üçgen gövde;
  - temas katmanı (`aday.Temas`): el/ön kol gövdeden, raket gövde/bacak/sol koldan dışarı, taban zemine; ortak pozlara dokunmaz.
  - 2026-10-27 aksesuarlar (yasin: "Gerçekçi de vücut özellikleri değil de sadece aksesuarlar değişmeli"; `rocketbox_aksesuar.py`,
    klipler pişirildikten sonra `aday.Aday.aksesuar`): şort `rb_sort__sort` (doku açık gri, oyun × şort rengi), beş ayakkabı
    `ayk_<varlik>__ayakkabi` (klasik, hafif dar + ince beyaz taban, yastik kalın beyaz taban, bilekli yakalık, karbon kömür
    taban; saya `ayk_ust` doku × renk), başa oturan bant ve ön kola oturan bileklik (deriye ışın). Forma kumaşları
    `rocketbox_forma_<hafif|nefes|esnek>.jpg` (`rocketbox_kit._kumas`). FBX 5,5 MB. Ön izleme: Cycles, bpy (Unity'siz).
  `BS_MODEL=aday python3 -I unity_fbx.py -- /tmp/rb rocketbox && python3 -I rocketbox_kit.py -- /tmp/rb` → Resources/karakter.
  `BS_ADAY=~/AnimationLibrary/rocketbox/Sports_Male_04/Export/Sports_Male_04.fbx` eski atletli modeli birebir kurar (HTML sprite bloğu).

```bash
BS_MODEL=oyuncak BS_OLCEK=2 python3 -I karakter.py -- /tmp/oy full && python3 -I sheet.py /tmp/oy
BS_MODEL=oyuncak python3 -I karakter.py -- /tmp/oy tur && python3 -I tur_js.py /tmp/oy
cd ../.. && python3 -I tool/karakter/gom.py oyuncak /tmp/oy/spr.js /tmp/oy/tur.js
```

- **Sade** (2026-10-26, yasin: oyuncağın iri başı yüksek kameradan gövdeyi örtüyordu, "normal oranlı, sade insan"):
  `sade.py`, Mesh2Motion mankeni + aynı paketin UE adlı iskeleti (CC0; `tool/bulut_kurulum.sh` → `~/AnimationLibrary/mesh2motion`,
  `BS_M2M`). İskelet mankene paketin kendi konumunda oturur; deri otomatik ağırlık (bone heat, ağırlıksız köşe 0). Ağ düzlemlerle
  kesilip düz renkli bölgelere ayrılır (forma, sort, ten, beyaz çorap, taban ayakkabı, sac kabuğu, bilek, bant). Basan taban her klipte
  0,4–0,5 cm (`BS_SADE_DZ`; koşunun z=0 bileği 0,05'e kırpılır, `BS_SADE_BILEK`). Uç (leaf) kemikleri silinir: FBX 5,2 MB.
  `BS_MODEL=sade python3 -I tool/karakter/unity_fbx.py -- /tmp/sd sade` → `sade.fbx` + `sade_clips.json` (Resources/karakter).
- **Tüycük** (2026-10-29, yasin: "oyuncu modellerimi değiştirme; yeni 3D model önerin varsa yeni seçenek olarak ekle"): `tuycuk.py`,
  `Oyuncak`'tan türer; iskelet, bütün klipler, çözücü, tutuş katmanı ve ayakkabılar Oyuncak 3B'nin aynısı, yalnız görünen ağ kendi
  tasarımımız (IP yok): tek parça yumurta gövde (yüz + karın çıkartması, perçem 3 yaprak), tüp kol/bacak, eldiven el. Gövde rengi
  formadır (Unity `forma` etiketi), karın `karin` etiketi (formanın açığı), atlas `tuycuk_govde.png`. Eller yumurtaya gömülüyordu:
  çözücü itme sınırı `BS_TC_MAXIT` 0,16 (Oyuncak 0,07; bh_over hazırlık karesinde 26 → 15 cm kalan, temas karesinde 0,07 cm).
  `BS_MODEL=tuycuk python3 -I tool/karakter/unity_fbx.py -- /tmp/tc tuycuk` → `tuycuk.fbx` + `tuycuk_clips.json` + `tuycuk_govde.png`.
  Önizleme (ölçüm satırlı): `python3 -I tool/karakter/tuycuk_onizleme.py -- <klasör>`.

Oyunda her model ayrı `<script type="application/json" id="bs_model_<ad>">` bloğunda; oyun yalnız seçili olanı
ayrıştırır (`tuytop_model`, Ayarlar › Oyuncu görünümü). Hızlı önizleme: `stil` modu, 360° için `BS_TUR_N=8 BS_ONIZLEME=1`.
`aday.py`: hazır modelleri (Rocketbox, VRM) aynı pozlarla deneme (karşılaştırma sayfası için).

## Zemin ve Unity raketi (2026-10-25)

- `fwd` klibinde basan bilek z=0'dı (diğer ayak işi 0,05): Gerçekçi modelde ayak her fazda 3,8–5,7 cm gömülüyordu, şimdi en çok 1,4 cm.
- Oyuncak 3B'de taban her klipte 8–13 cm zeminin altındaydı (bilek hedefi bacak oranıyla küçülüyor, KayKit'in iri ayağında
  bilek tabandan 6,7 cm yukarıda; ayak baldırın eğimini devralıp burnu yere sokuyordu). `OyuncakIskelet`: bütün figür `dz`
  kadar yukarı, ayak dinlenme eğiminde düz basar; ayak işi kliplerinde taban 0,1–2,9 cm.
- `unity_fbx.py`: raket bir kez yerel çerçevede kurulur, etikete göre beş parça (`raket_kafa__cerceve`, `raket_tel__tel`,
  `raket_tel2__tel2`, `raket_sap__grip`, `raket_koyu__koyu`) el kemiğine bağlı `raket_pivot` altında; anahtarlanan yalnız pivot.

## Sevinçte içten geçme (2026-12-17)

- Yasin: "hareketlerde fizik olarak içten geçmeler var, mesela uçak hareketinde". Ölçüm: `tool/karakter/icten_gecme/olc.sh
  [hareketler] [modeller]` 11 model × 39 hareketi oyunun kendi koduyla (PlayerView'dan çıkarılır) Unity'siz ölçer; kuşkulu
  pozu `ciz.sh model hareket t` üç açıdan çizer. Yeni bir sevinç hareketi eklenince bu ölçümle bakılır.
- Uçak/zıpla: eksenler gövde dönüşünden önce okunuyordu (12–44 cm → 0–1 cm). `GovdeKoru` kolu gövde kesitlerinin
  (`carpisma.json` "govde", `carpisma_olc.py`) dışına iter, `RaketKoru` raketi bilekten baş ve gövdeden uzaklaştırır.
  Hepsi yalnız sevinç/afiş pozunda, sevinç ağırlığıyla. 10 cm üstü giriş 123 → 67 çift (429 içinde).

## Uçlar, bilekler ve ayakkabılar (2026-12-22, yasin: "Ayakkabılar el ayak bilekleri şort tişört ve bitişleri anatomiye uygun olmalı")
Sıra (hepsi bpy 5.x, `python3 -I`, `tool/karakter/sprint/` içinde):
1. `anatomi.py <oyuncak.fbx> <govde.png> <ara.fbx> <rapor.json> [el kaynağı.fbx]`: kaynak dosyadan ters yüz gelen kol, kolluk, bileklik ve ayakkabı
   şeritlerini çevirir (`kol_yonu.py`; Unity arka yüzü çizmez); bilek, yaka, kol, etek, paça, taban; ekipman ayakkabıları (`ekipman_ayk.py`).
2. `tip_beden.py <guclu|uzun> …` ve `tip_atlas.py`: Güçlü ve Uzun'un gövdesi Sprint ağlarından; yüz, saç, iskelet ve klipler tipin kendisinin.
   PlayerView bu iki modelde Sprint'in boya dokusunu ve tipin kendi tenini kullanır (`SprintGovdeli`, `SprintAsilTen`).
3. `ayak_onar.py <giris.fbx> <cikis.fbx> <rapor.json> <MODEL_clips.json>`: ayak bileği sınırları. Yalnız ayak kemiği döner; idle birebir aynı
   kalmalı (dolap ayakkabısının çerçevesi o karede ölçülüyor).
Dolap ayakkabıları `ayakkabi.py` kalıbıyla `ozel_aksesuar.py`'de; ayakkabı ağı tek yüz ve sarımı dışa bakar. Koncu bileğin üstüne çıkanlar
(çizme, bot, paten) baldır kemiğine de bağlanır (`Aksesuar.Ayak`). Ölçüm: `delinme_olc.py`, `bilek_olc.py`, `klip_karsilastir.py`.
- `sprint/boyun.py` (2026-12-22): boyun ve yaka; `anatomi.py` (Sprint, kadın) ve `tip_beden.py` (Güçlü, Uzun) çağırır. Yaka fitili, gömlek ağzı ve boyun dibi aynı ağırlığı alır, pozda ayrılmaz. Ölçüm: `sprint/boyun_olc.py <fbx> <MODEL_clips.json> <out.json>` (yaka-boyun aralığı, kolun gövdeye girmesi; oyundaki GirmeKoru hesaba katılmaz).
- `sprint/omuz_dikis.py` (2026-12-22): omuz dikişi, bitmiş FBX üstünde en son çalışır (4 beden). Koyu fitil gömlekle kolluğun gerçekten birleştiği eğriye oturur; gömlek, kolluk, kol teni ve fitil orada aynı ağırlığı alır, pozda ayrılmaz (eskiden en çok 1,6-2,6 cm açılıyordu, şimdi 0,15-0,33 cm). FBX yeniden üretilirse yeniden çalıştır: `omuz_dikis.py <giriş.fbx> <MODEL_govde.png> <çıktı.fbx> <rapor.json>`; ölçüm `--olc <fbx> <MODEL_clips.json> [adım]`.
- `sprint/bilek_yolu.py` (2026-12-23): vuruş kliplerinde (31 klip, 11 model; oyunda görünmeyen `bh_over` ve `bh_drop` dışında) raket ve sağ kol yolu. Klipler pişerken çözücü kare kare başka çözüme geçiyordu: smaçta raket temas çevresinde bir öne bir arkaya savruluyor, bilek tek karede 124° dönüyordu (Euler atlaması değil). Betik birbirini tutan kareleri seçer, araları yumuşak doldurur, dirsek ve önkol yolunu bütün klip için birlikte çözer (bilek, dirsek ve omuz insan sınırında); smaçlarda raketin temasa ne kadar hızlanacağı `IVME` tablosunda. Temas anındaki raket yeri ve yönü, klip süreleri ve öbür kemikler aynı kalır. `BS_MODEL=<model> bilek_yolu.py <giriş.fbx> <çıktı.fbx> <rapor.json> <MODEL_clips.json> <Core/Match.cs> [klip,klip]`; klip yeniden pişirilirse `bilek_onar.py`den sonra çalıştır (Match.cs'ten CLIP_HIT okunur). Modelin FBX'i başka işte değiştiyse çözmeden taşımak için `HAZIR=<çözülmüş.fbx>` (~1 dk).
- `sprint/etek_arka.py` (2026-12-23): formanın arka eteği (4 beden; bitmiş FBX'te çalışır, yalnız `sp_tisort__forma` değişir). Etek kalçanın iki yanını ayrı ayrı izliyor, ortası çukurlaşıyordu. Kumaşın 47 klipte duracağı gergin yüzey hesaplanır (kalçanın en çıkık yerinden geçer, oradan düz iner), ağırlık ve biçim o yüzeye en yakın çözülür; eski kırışığın normali ve UV'si düzelir, kenar bandın içine girer. Kolluğun altında kalan gömlek ucu kesilir (kol dönünce arkada koyu iz yapıyordu). `etek_arka.py <giriş.fbx> <MODEL_clips.json> <çıktı.fbx> <rapor.json>`, ~15 sn.
- `sprint/bogaz.py` (2026-12-24): boğazın kafa ağırlığı (Güçlü). Baş arkaya yatınca boynun üstü başla dönüyor, çene–boyun köşesi açılmıyordu; ağırlık artık boyun tabanından çene ucuna düzgün artar; omurga payı yakadan çeneye düz çizgiyle biter, baş payı ona az değerek başlar (yoksa yakanın üstünde deri basamağı, düşük kalitede de iki kemik yüzünden sıra atlaması çıkıyor). FBX baytında yalnız gövde ağının deri ağırlıkları değişir (Blender'dan geçmez): `python3 -I bogaz.py giriş.fbx oy_govde__govde çıktı.fbx rapor.json`. Ağırlıklar 1/31 katına yuvarlanır: Unity ağ sıkıştırması (Low) böyle saklıyor, küçük payları şişirip yakanın üstünde tırtık yapıyordu. Bitmiş dosyada, en son çalıştırılır; iki kez çalıştırma.
- `sprint/temas_ani.py` (2026-12-23): smaç, sıçrayarak smaç ve baş arkasından vuruşta (11 model; Uzun'da ayrıca arka saha backhand smacı) sağ kol ve raketin zamanını temastan sonra 0,9-1,6 kare geciktirir. Oyunda temastan önceki son kare (üstten vuruşlar tam karede bekler) ile temas karesi art arda görünür: ilkinde raket 95-105°, ikincisinde 70-78°. Maskotların sıçrayarak smacında kol smaçınkini izler. Oyunun temas karesi `CLIP_HIT × N` değildir: `sprint/temas_kare.py` (`PlayerView.ClipTime` ile aynı). `bilek_yolu.py` bugünkü klipleri eski kareyle çözdü, artık doğrusunu kullanır; yeniden çözülürse ardından bu betik ve `vurus_yolu/kaydir.py` çalışır. CI'da `tool/temas_kapi.py` denetler.
- `sprint/ayak_onar.py` maskotlara ve Tüycük'e de uygulandı: yalnız ayak bileği dönüşü değişti, ağlar aynı.
- `sprint/maskot_ayk.py <giris.fbx> <MASKOT_govde.png> <cikis.fbx> <rapor.json>` (2026-12-22): maskotların beş ayakkabısı (klasik + dört ekipman) yeni kalıba; ağız maskotun bacağına göre açılır. `ayak_onar.py`'den sonra çalışır.
- `maskot2/` (2026-12-23): kedi, tavşan, panda ve robotun gövdesi, tişörtü, şortu ve kulakları bpy'siz üretilir (`kur.py` ağ ve kırpma anahtarları, `boya.py` 1024² atlas, `yaz.py <ad>` FBX içindeki `<xx>_govde/_forma/_kulak` ağlarını değiştirir). İskelet, klipler, baş elipsoidi, göz yeri, bilek ve ayakkabılar aynı kalır. `yaz.py` her zaman eski (38f1d74b öncesi) FBX üstünde çalışır. (Bugünkü FBX üstünde de aynı baytları verir.) `yaka.py`: boyun ile yaka arası ölçüm ve önce/sonra kareleri. Kolluk ve biyesi üst kolla tek parça döner (backhand'de çöküp delinmesin); `yaz.py` en sonda `sprint/kol_dikis.py`yi çağırır, kolun kolluk içindeki ucu silinir. Ardından `sirt/disa.py --beden`, `sirt/bas.py` ve `sprint/yuz_urun/alan.py`.
- `sprint/bacak_olc.py <karakter klasörü>`: maskot bacağının kesiti; çıktı `Aksesuar.cs` `BACAK_*` tablosuna yazılır, dolap ayakkabılarının ağzı ve koncu oyunda buna göre açılır.
Gövde değişince `carpisma_olc.py` yeniden koşulur.
