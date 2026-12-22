# Sprint III taban model (2026-12-21, yasin: "modeli oyuna base model olarak adapte edebilir miyiz, tüm animasyonları da düzgün şekilde koruyarak"; renkler: "Seçimle değişsin")

Kaynak: `Birdie_Smash_Sprint_III.glb` (yasin'in gönderdiği, Blender glTF I/O 4.3). İskelet (53 kemik) ve 47 klip oyuncak atletiyle birebir aynı:
`klip_karsilastir.py` 47 klipte her kemik + raket kafası dünya konumunu karşılaştırır (fark < 0,001 cm). Bu yüzden klipler eski
`oyuncak.fbx`'ten kayıpsız taşınır (FBX içe aktarmada `anim_offset=0`: varsayılan 1 kare kaydırıyordu), yalnız ağlar değişir.

```bash
python3 -I tool/karakter/sprint/doku.py BS_BaseColor.png <eski oyuncak_govde.png> /tmp/sp      # oyuncak_govde.png + oyuncak_boya.png
python3 -I tool/karakter/sprint/fbx.py <eski oyuncak.fbx> Birdie_Smash_Sprint_III.glb /tmp/sp/oyuncak.fbx /tmp/sp/rapor.json
python3 -I tool/karakter/sprint/tip_sac.py <oyuncak_kadin.fbx> /tmp/sp/oyuncak.fbx /tmp/sp/oyuncak_kadin.fbx 0 0 0   # Sprint saçı diğer tiplere
python3 -I tool/karakter/sprint/klip_karsilastir.py <eski.fbx> <yeni.fbx>                       # klipler aynı mı
BS_CARP_MODELLER=oyuncak python3 -I tool/karakter/carpisma_olc.py                               # baş küresi + gövde kesitleri
# Bilek anatomisi (her model için; çıktı Resources/karakter/MODEL.fbx'in yerine):
BS_MODEL=oyuncak python3 -I tool/karakter/sprint/bilek_onar.py <MODEL.fbx> /tmp/sp/MODEL.fbx /tmp/sp/bilek.json <MODEL_clips.json>
python3 -I tool/karakter/sprint/bilek_olc.py <MODEL.fbx> <MODEL_clips.json> /tmp/sp/bilek_olc.json   # bilek açıları
python3 -I tool/karakter/sprint/kol_sicrama.py <once.fbx> <sonra.fbx> <MODEL_clips.json>           # burgu ve titreme
python3 -I tool/karakter/sprint/raket_fark.py <once.fbx> <sonra.fbx> <MODEL_clips.json>            # raket temas farkı
python3 -I tool/karakter/sprint/bas_gir.py <once.fbx> <sonra.fbx> <MODEL_clips.json> carpisma.json MODEL
```
(GLB dokuları `BS_BaseColor/BS_Normal/BS_Roughness`, GLB'nin ikili bölümünden çıkarılır.)

- **Atlas** (2048 → 1024): üst yarı forma önü/arkası, sol alt ten boyaması (yüz, kol, bacak), sağ alt 6×6 düz renk hücresi (göz, kaş,
  ağız, saç, bant, ayakkabı, şort, raket). `oyuncak_govde.png` = bu atlas, sol üst çeyreğe eski 512 atlas konur (eski dört ayakkabı
  çeşidinin `body` yüzlerinin UV'si oraya taşınır). Ten yeri piksel konumundan bilinir (`PlayerView.SprintTen`).
- **Boya dokusu** `oyuncak_boya.png` (gri): forma, kolluk, şort, saç, bant, bileklik, ayakkabı üstü = gri × seçilen renk (Unity
  `PlayerView.BoyaMalzeme`). Grup başına referans hücre tabana (forma .8, saç .6, diğerleri .8) oranlanır, koyu biye (.22) her renkte koyu
  kalır. Seçim yoksa ("Modelin rengi") parça atlasın kendi rengini alır; forma hep takım rengi (oyuncu/rakip ayırt edilir).
- **Parçalar** (UV hücresinden rol): `sp_yuz/kol/bacak__deri`, `sp_tisort__forma`, `sp_kolluk__forma` (adlarında `_forma__` yok:
  KarakterImport UV0'ı ezmez, desen UV'si UV2'ye), `sp_sort__sort`, `sp_bacak__sort`, `oy_bant__bant`, `oy_bilek__bilek` (iki bilek),
  `sac_sprint__sac`, `ayk_klasik__ayakkabi` (`ayk_ust_sp` + `oy_body`), `oy_govde__govde` (el, boyun). Raket, işaretler, servis topu,
  15 eski saç ve 4 eski ayakkabı eski FBX'ten.
- **Sadeleştirme** (Decimate collapse, X simetrisi): 43,4k → ~19k üçgen (varsayılan görünüş: Sprint saçı, klasik ayakkabı, bant ve
  bileklik dahil). Bileklik ayrı parça olduğu için sadeleştirilmez (kenarı yırtılıyordu).
- **Eski saçlar** yeni başa: yatay ×1,11/×1,09, sonra baş yüzeyinin 6 mm dışına itilir (BVH). Sprint saçı diğer üç tipe baş kutusuna göre
  ölçeklenip aynı itmeyle eklendi (BotMac: her saç her tip FBX'inde).
- **Bant ölçüsü** `_clips.json` `bant`: dz .0123, df -.0004, r .1342 (yeni bant); elips oranları yeni baş + kısa saçtan, eski ölçümün
  aynı yöntemle saklanan değere oranıyla düzeltildi (yan .944, üst 1.052, ön 1.058, arka 1.148).
