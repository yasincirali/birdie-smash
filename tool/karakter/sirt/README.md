# Sırt ürünleri (pelerin, kanat, kuyruk, taşınan eşya)

16 ürün Sprint gövdesinde numpy ile modellenir, dokusu kodla boyanır, oyunda takanın bedenine uydurulur. Blender gerekmez.

| Dosya | İş |
|---|---|
| `beden.py` | 11 bedenin sırt çerçevesi, poz ve gövde yüzeyi tablosu |
| `tuval.py` | 512² renk + yükseklik (normal) boyacısı |
| `kalip.py` | pelerin kalıbı, parça kurucular, deri ağırlığı |
| `pelerin.py`, `esya.py` | ürünler |
| `giydir.py`, `kumas.py` | bedene uydurma ve kumaş; `Core/SirtKalip.cs` ile aynı hesap |
| `onizle.py`, `ciz2.c` | Unity Standard'a yakın önizleme çizici |
| `olc.py`, `kesis.c` | 47 klibin her karesinde kol, el, raket, bacak, gövde ve baş kesişimi |
| `disa.py` | `Resources/karakter/aks/<id>.bytes` (BSA4), `sirt_<id>.png`, `_n.png`, `sirt_beden.bytes` |
| `parite.py` | numpy ↔ C# karşılaştırma girdisi (`tool/unity_test/KumasOlc.cs`) |

- Ürün değişince: `python3 disa.py esya.melek`. Beden (FBX) değişince: `python3 disa.py --beden`.
- Klip değişince: `N=4 python3 olc.py oyuncak pelerin.sovalye esya.melek` (N: kaç klipte bir).
- Kural: arkadan bakan maç kamerasında ayak işi, vuruş kolu ve raket açık kalır. Etek diz üstünde biter; kanat 40° geriye bakar. Işıma ve parlama yok.
