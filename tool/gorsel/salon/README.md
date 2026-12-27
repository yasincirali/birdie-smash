# Çevrimiçi "Salon" sahnesi (2026-12-27)

`k3_salon*.{jpg,png}` ve `k3_lig_*.png` buradan çıkar. Gereken: `pip install bpy numpy pillow`, depo kökünden:

1. `mkdir -p /tmp/salon/out /tmp/salon/oy`; başlık yazısı için `BarlowCondensed-ExtraBoldItalic.ttf` dosyasını `/tmp/salon/bc.ttf` olarak kopyala.
2. Lig armaları: `arma.py` → `/tmp/salon/out/arma_-1..5.png`.
3. Sahne ("Mavi final" = `a`): `python3 oyun.py bg 1 a`, `python3 oyun.py bgk 1 a` (rakibin köşesi karanlık), `python3 oyun.py golge 1 a`. Deneme için ölçek `.3`.
4. `python3 doku.py <depo kökü>` keser, yazar ve `SalonEkran.cs`'teki `SL_RAKIP` / `SL_GOLGE` sayılarını yazdırır.

`oyun.py` sahnesinin ölçüsü `Game/Afis.cs` kamerasıyla aynıdır (ayak çizgisi .835, figür aralığı ±.253 kutu boyu); biri değişirse öbürü de değişir.
