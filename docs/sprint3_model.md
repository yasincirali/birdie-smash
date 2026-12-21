# Sprint III: kadın hali ve saç rafı (2026-12-21)

yasin'in gönderdiği `Birdie_Smash_Sprint_III.glb` (oy_isk iskeleti, 47 klip, tek atlas) üstüne kurulur. Kaynak GLB 25 MB
olduğu için repoya girmez; üretilen iki dosya `/mnt/project-files/birdie-smash/sprint3/` altında.

    pip install bpy==5.2.2
    python3 tool/karakter/sprint3.py -- <Birdie_Smash_Sprint_III.glb> <çıktı klasörü>

- `tool/karakter/sprint3_sac.py`: 5 kadın + 5 erkek saç (`sac_s3_*__sac`), yalnız `head` kemiğine bağlı, atlastaki saç hücrelerini kullanır.
- `tool/karakter/sprint3.py`: kadın yüzü, vücut inceltmesi, kestane saç hücreleri. Kemiklerin yeri değişmez, klipler aynen çalışır.

## Oyuna bağlanışı (2026-12-22, yasin'in karar kartı: "Yeni tip olarak ekle")

    python3 tool/karakter/sprint3_unity.py -- <Birdie_Smash_Sprint_III.glb> [çıktı klasörü] [sprint|sprint_kadin]
    python3 -I tool/karakter/carpisma_olc.py oyuncak_sprint oyuncak_sprint_kadin

- İki beden tipi (`tipler`: `sprint`, `sprint_kadin`), baştan ücretsiz. İskelet Oyuncak'ınkiyle birebir (53 kemik, fark 0), bu yüzden
  klip taşımazlar: `_clips.json` `klipKaynak: oyuncak`. Üçgen 43 bin → ~20 bin (raket ve ayakkabı seçenekleri hariç).
- Tek atlas parçalara ayrılır: ten + yüz `_govde.png` (512×256; ten yerle boyanır), forma baskısı `oyuncak_sprint_kit.bytes`
  (gölge, altın şerit, krem işaret; `Desen.SprintKit` takım rengiyle boyar). Dolap'tan desen seçilince öteki forma ağı açılır.
- 11 saç `aks/s3_*.bytes`, biçim **BSA2**: yumuşak normal, tek yüzlü üçgen, tek malzeme (8'lik palet; saç rengi ve bant rengi palette
  değişir). Baş çerçevesinde oldukları için bütün Oyuncak tiplerine oturur. Kafa bandı saçın içindedir.
- Başlangıç saçı "Kısa kesim" bu tiplerde modelin kendi saçıdır (`tip.sacAks`); şapkayla FBX'teki kısa kesim açılır.
- Doğrulama: `ekran/kisa-sprint3*` dalı (Game/EkranTuruSprint.cs).

## Oturma düzeltmesi (2026-12-22, r473 karelerinden)

- **Yüz yönü:** birim baş çerçevesi (x sağ, y yukarı, z ön) sol ellidir; köşe sırası ters yazılmazsa Unity saçın dış yüzünü eler, içi
  görünür (kel ense, ince bant). Blender önizlemesi iki yüzü de çizdiği için yakalayamaz; `aks_yaz` işaretli hacmi denetler.
- **Şapka:** `BANT` ust 1,175 / arka 1,279; "kisa" saç birim başta Oyuncak'taki yerine gelir, şapkayı delmez. Göz ve ağız yeri
  (`Aksesuar.GOZ/AGIZ`) bu çerçevededir; `BANT` değişirse ikisi yeniden yazılır (betik ölçüyü basar).
- **Eski tipler:** atlet ve kadın başı birim çerçevede birkaç % geniştir; `Genlet` saçı üç başın en genişini örtecek kadar açar.
