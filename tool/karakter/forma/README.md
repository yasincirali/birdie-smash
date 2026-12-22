# Forma desenleri (2026-12-22)

Yasin: "Varolan bıyık sakal yüz itemlerini forma pelerin gibi kaltesix olan itemlerin de kalitelerini artırmalısın"

```bash
K=unity/BirdieSmash/Assets/Resources/karakter
python3 -I tool/karakter/forma/oku.py -- $K oyuncak /tmp/oyuncak.pkl            # bağlanma pozundaki ağ (bpy)
python3 -I tool/karakter/forma/dok.py /tmp/oyuncak.pkl $K [desen ...]            # forma_<desen>.png maskeleri
python3 -I tool/karakter/forma/onizleme.py /tmp/oyuncak.pkl $K $K/forma_onizleme.bytes   # Dolap karoları
```
- `yerlesim.py`: maske dokusunun hangi bölgesi formanın neresi (ön, arka, iki kol). Unity yanı `Editor/KarakterImport` (`GovdeUv`, `SprintUv`,
  `BiyeUv`, `MaskotUv`): **ikisi birlikte değişir**, sonra `KarakterImport.GetVersion` artar ve maskeler yeniden üretilir.
- `desenler.py`: her desen bağlanma pozundaki yerden (metre) hesaplanır, dokuya sonra düşer; çizgi dikişte, omuzda ve kırışıkta kopmaz.
  Kanallar: r baskı (beyaz, açık formada lacivert), g vurgu, b ton (.8 = forma rengi). Ortak dikişler `Alan.bitir`.
- Renk oyunda katılır (`Resources/shader/BirdieForma.shader`, `Game/Desen.cs`): bütün renkler aynı dokuyu paylaşır.
- Gövde, yaka ya da kol ağı değişirse (`anatomi.py`, `omuz_dikis.py`) maskeleri yeniden üret; UV0 adaları değişmedikçe yerleşim aynı kalır.
