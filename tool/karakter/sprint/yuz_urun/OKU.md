# Yüz ürünleri (bıyık, sakal, gözlük, maske, bant, boya)

22 Aralık 2026'da yenilendi. Oyun tarafı: `Game/YuzAg.cs`. Çalıştırmak için: `pip install bpy numpy scipy`.

| Dosya | İşi |
|---|---|
| `yuzkafa.py` | on bir bedenin yüzünü FBX'ten dinlenme uzayında (metre) okur |
| `kit.py` | Yüzeye oturan parça araçları, malzemeler, BSA4 yazıcısı |
| `urunler.py` | 26 ürün. `python3 urunler.py [ad…]` → `Resources/karakter/aks/<ad>.bytes` |
| `urun_doku.py` | `Resources/karakter/yuz_urun.png` (512²: tüy, cam, deri, sim, bant, boya hücreleri) |
| `alan.py` | `aks/yuz_alan.bytes`: bedenlerin yüz farkı ve mimiklerin yüz alanı |
| `urun_girme.py` | Ürünün yüze gömülme ölçümü, bütün bedenlerde |

**Beden FBX'i ya da yüzün şekil anahtarları değişirse `python3 alan.py` yeniden çalıştırılmalı.** FBX şekil anahtarı taşımıyorsa durur (mimik.py). Ürünleri yeniden yazmak gerekmez,
Sprint erkeğin yüz biçimi değişmedikçe.

`tool/karakter/ozel_aksesuar.py` aynı adlı eski ürünleri de üretir (BSA1): bu 26 adı oradan yeniden yazma, yenisini ezer.

Ürün Sprint erkeğin yüzünde bir kez modellenir. Her köşe iki bilgi taşır: örnek noktası (azimut, yükseklik) ve katman (sabit, ten,
üst dudak, alt dudak, kaş). Oyun ürünü bedene bu noktalardan uyarlar; yüzde şekil anahtarı varsa ürün de aynı adlı anahtarları alır.

`arit_yuz.py` dışarıdan hiç görünmeyen iç üçgenleri atar: on bir bedenin yüzünde ve dört bedenin on iki mimiğinde, her yönden bakar.
`kit.py` bir ürünü yeniden yazarsa `python3 arit_yuz.py <ad>` yeniden koşulur.
