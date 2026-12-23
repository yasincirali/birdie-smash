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

## Vuruştan sonraki takip

`takip.py` (mono, scipy) üstten vuruşların temastan sonrasını 60 fps, uzanma katmanı ve `TakipYolu` dahil oyunun kendi koduyla oynatır; top altı farklı yerdeyken elin, sapın ve ön kolun yüze en kısa uzaklığını verir.
`python3 takip.py sonra oyuncak kedi`, eski kodla `PV=<eski PlayerView.cs> python3 takip.py once oyuncak kedi`; çizim `python3 takip_ciz.py cikti.png oyuncak smash 0 once:Önce sonra:Sonra`.
23 Aralık: smaçta el 4 cm, sap 10 cm yüzün içindeydi; şimdi 11 modelde el en az 6 cm, sap 12 cm uzakta (Güçlü ve Tüycük'te 16 cm'den çok).
Robot'un köşeli başı temasta vuran kola 22° döner (`BasCekil`); ön kol kutunun köşesine 3–6 cm giriyordu, şimdi 2,5 cm'den uzakta (top tam raketteyken baş arkasında 3 cm kalıyor).
