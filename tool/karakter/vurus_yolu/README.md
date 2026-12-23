# Vuruş yolu ve saç ezilmesi

Vuruşlarda raket ve el başın içinden geçmesin (`Game/VurusYolu.cs`), hacimli saç raket değince ezilsin (`Game/SacEz.cs`).
bpy ve Unity gerekmez: numpy, gcc, mono (`court_pop/ortak.py`, `sprint/fk.py`, `sprint/dolap`). Çıktılar `$VY_IS` (varsayılan `/tmp/vurus_yolu`).

```
python3 disa.py atlet kadin guclu uzun          # klip karelerinin kemik pozları
bash kos.sh u ust                               # UstKol sonrası poz (gerçek PlayerView.cs kodu, mono)
python3 eniyi.py <klipler> 450                  # iki Sprint birlikte → yol_<klip>.npy
python3 eniyi.py <klipler> 450 guclu,uzun       # → yol_<klip>@g.npy, @u.npy
python3 paketle.py                              # → Resources/karakter/vurus_yolu.bytes
bash kos.sh ugb once; bash kos.sh uygb sonra    # bugünkü zincir ve yeni zincir
python3 nokta2.py once atlet; ET=_once python3 kafa.py atlet    # raket, el, ön kolun kafatasına en yakın uzaklığı
KIYAS=once,sonra python3 aci.py atlet           # bilek ve omuz açıları, kare başına dönüş (insan sınırıyla)
python3 temas.py atlet                         # temasta raketin yeri ve yüzü (tablo oynatmamalı)
python3 ezolc.py afro,cp_disko                  # saçın içinde kalan derinlik, ezilmeden sonra
```

Tablo yalnız raketin, elin ya da ön kolun başa girdiği kliplere yazılır; önce tablosuz ölç (`kos.sh ugb once`, `kafa.py`), gereken klipleri çalıştır.

Eniyileme kare başına yedi sayı arar: el kayması (kol boyu), dirsek dönüşü, el dönüşü. Raket kafatasından 3 cm, el 1,2 cm, ön kol 3,5 cm
uzak durur; bilek AAOS sınırında, omuz geriye en çok 35-50° açılır, gövdeye girilmez, ikinci fark cezası hareketi yumuşak tutar. Temas karesi ve bir komşusu sıfırdır.
Yeni ya da değişen klipte `eniyi.py` yeniden çalıştırılmalı, tablo klip karesine bağlıdır.
Klipte yalnız kolun zamanı kaydıysa (`sprint/temas_ani.py`) `kaydir.py` o satırları aynı kadar kaydırır; yeniden arama gerekmez (23 Aralık: smaç, sıçrayarak smaç, baş arkası).

## Temas ve sonraki takip

`takip.py` (mono, scipy) üstten vuruşları bekleyişten takibin sonuna 60 fps, uzanma katmanı (`UstTemas`, `UstYukselt`), `TakipYolu` ve `BasCekil` dahil oyunun kendi koduyla oynatır. Top gerçek yerlerinde (Core bot maçı: hep ~0,45 m sağda, 0,28 m önde, 2,0-3,05 m yüksekte; ayrıca ortada, baş tarafında, dışta ve geç kaydırmada düşerken).
Verdiği: temasta raket ortası–top uzaklığı, kol açıklığı, bilek açısı ve sınır aşımı, kökün yüksekliği; temastan sonra el, sap ve ön kolun yüze en kısa uzaklığı; raket kafasının topa girerkenki hızı (m/sn). Son dört sayı ardışık karelerde dönme (°/kare): bekleyişte bilek, bekleyişte raket yüzü, savruluşta yüz, titreme (üst üste iki ters dönüşün küçüğü); sınırı aşan olursa betik 1 ile biter. Çözüm önceki kareye yakın kalır (`ustVar`), dönme hızı `UST_DON`/`UST_DONV` ile sınırlıdır. Savruluş: raket temasa kadar başın arkasında bekler (`UST_KUR`), rakipte son `UST_SAVUR` sn'de, oyuncuda kaydırdığı anda topa savrulur; hız 5-14'ten 51-81 m/sn'ye çıktı (klip 54-120).
`python3 takip.py sonra oyuncak kedi`, eski kodla `PV=<eski PlayerView.cs> python3 takip.py once oyuncak kedi`; çizim `python3 takip_ciz.py cikti.png oyuncak smash 0 once:Önce sonra:Sonra`.
23 Aralık: klipte raket temasta sola yatık (kafa topun 0,7-0,9 m solunda) olduğu için el başa giriyor, geç sıçramada raket toptan 0,46 m uzakta kalıyordu. Şimdi 11 modelde smaç, sıçrayarak smaç, clear ve drop'ta uzaklık 0-0,08 m (Uzun'da orta topta 0,24'e kadar), kol yüzde 80-99 açık. Kalan: baş arkasında 3 m'deki topa 0,3-0,75 m yetişmiyor, maskotlarda el başa 3-4 cm değiyor.
