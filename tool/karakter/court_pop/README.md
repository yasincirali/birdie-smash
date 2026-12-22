# Court Pop paketi (2026-12-22)

6 saç, 6 bıyık, 7 aksesuar. Kaynak dosyalar repoda değil (yasin'in gönderdiği `CourtPop_Skinned.fbx`, `CourtPop.png`, `catalog.json`).

```
python3 -I tool/karakter/court_pop/cevir.py <CourtPop_Skinned.fbx> <CourtPop.png> <catalog.json>
```

Blender gerekmez: numpy, Pillow ve gcc yeter (`ciz.c` küçük z-tampon çizicisi derlenir). Yazdıkları: `Resources/karakter/aks/cp_*.bytes`
(BSA2, bkz. `ortak.yaz2`), `Resources/karakter/cp_renk.png` ve ekrana `karakter.json` için `tepe` değerleri.

## Çevirirken yapılanlar
- Hiçbir açıdan görünmeyen üçgenler atılır: toplam 92.584 → 51.212 (en ağır saç 16.536 → 5.784).
- Saç kabuğu tepenin arkasında 3 mm dışa alınır (erkek Sprint'in kafası oradan ince çizgi olarak çıkıyordu).
- İkiz Yörünge topuzları %80, Ananas Kafa yaprakları %60 boya iner (`TOPUZ`, `YAPRAK`; 1 = paketteki boy): raket içlerinden geçiyordu.
- Bas Vuruşu kulaklığının fincanları yarı kalınlığa iner (eski kulaklıkla aynı genişlik, ±1,25).
- Paketin `BS_Hair_*` kemikleri kullanılmaz: oyunun iskeletinde yoklar. Saç kafaya katı bağlıdır, sallanmaz.

## İç içe geçme ölçümü
47 klibin 1379 karesi, iki Sprint gövdesi, `GirmeKoru` düzeltmesiyle. En derin giriş (cm), erkek / kadın:

| Parça | Gövde | Kol | El | Raket |
|---|---|---|---|---|
| Yeni saçlar (en kötüsü) | 4,5 / 4,0 | 4,5 / 4,5 | 5,5 / 5,5 | 5,0 / 5,5 |
| Eski Topuz | 4,0 / 3,5 | 2,5 / 3,0 | 6,0 / 6,0 | 5,0 / 4,5 |
| Eski Afro | 8,0 / 7,5 | 7,5 / 7,0 | 7,5 / 7,5 | 7,0 / 6,0 |
| Bas Vuruşu | 1,0 / 1,0 | 2,0 / 2,0 | 2,0 / 2,0 | 2,0 / 2,0 |
| Eski Kulaklık | - | 2,0 / 2,0 | 2,0 / 2,0 | 2,0 / 2,0 |
| Gözlük ve bıyıklar | - | 1,0 / 1,0 | 1,0 / 1,0 | 1,0 / 1,0 |

Tablo topuz ve yapraklar küçülmeden önceki ölçüdür. Küçülünce round-the-head dışında raket İkiz Yörünge'ye 4,5 → 2,5, Ananas Kafa'ya
5,0 → 2,5 cm girer. Ölçüm paketin kapalı ağıyla yapılır (görünmeyen üçgenleri atılmış `.bytes` açık olduğu için az gösterir).

Kalanlar round-the-head ve arka backhand anlarında birkaç karedir. Kodla kurulan sevinçler klip değildir, bu ölçümde yoktur
(`EkranTuruCourtPop` kareleri).

`tepe` saça oturan şapkanın yeridir. Aynı saçın boyu beden tipinde değişiyorsa `tepe_<tip>` yalnız y'yi ezer (Sprint saçı kadında alçak).
Dolap saçları (`s_*`) değişince `python3 tool/karakter/court_pop/tepe.py yaz` ve `node tool/veri_kopyala.js`.
