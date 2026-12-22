# Dolap saçları (2026-12-22)

Dolaptaki 29 saç Sprint'in saç kalitesinde yeniden modellendi. Kimlik, ad, seviye ve fiyat aynı; `karakter.json`'da yalnız `varlik`/`aks` değişti.
Afro, Uzay topuzu, Pompadur, Ananas, Rüzgâr tüneli ve Alev eski hâlinde (Court Pop karşılıkları var, karar yasin'in).

- `kitap.py` parçalar (kabuk, tutam, akış), BSA3 yazıcı/okuyucu. Birim baş çerçevesi: `Aksesuar.Kur`.
- `saclar.py [id ...]` → `Resources/karakter/aks/s_<id>.bytes`. `alt` = şapka altı kesimi.
- `doku.py <klasör>` → `oyuncak_dolap_sac.png` (gri, seçilen renkle çarpılır) ve `_n.png`. Çıktı `Resources/karakter/` altına.
- `kafa.py` baş yüzeyini ölçer (`kafa.npy`; sıra: atlet, Sprint kadın, güçlü, uzun, eski kadın). `beden.py yaz <npz>` → `s_beden.bytes`
  (beden farkı, bant halkası). `beden.uygula` ile `Game/SacAg.cs` aynı hesap: mono'da 5 saç × 5 beden × 4 durumda en büyük fark 5e-6.

Ölçüm: beş bedende, bantlı ve bantsız, saçın kapladığı yönlerin hiçbirinde deri dışarı çıkmıyor (en kötü −0,000). Saç başına ortalama 4.800,
en çok ~7.200 üçgen; dosyalar toplam 1,9 MB, yalnız takılan yüklenir. 47 klipte el, kol ve raket saça girdiği kare sayısı eski saçlarla aynı
düzeyde; en derini hep round-the-head vuruşunda (Sprint'in saçında da).
