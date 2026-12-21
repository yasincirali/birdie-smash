# Sprint III: kadın hali ve saç rafı (2026-12-21)

yasin'in gönderdiği `Birdie_Smash_Sprint_III.glb` (oy_isk iskeleti, 47 klip, tek atlas) üstüne kurulur. Kaynak GLB 25 MB
olduğu için repoya girmez; üretilen iki dosya `/mnt/project-files/birdie-smash/sprint3/` altında.

    pip install bpy==5.2.2
    python3 tool/karakter/sprint3.py -- <Birdie_Smash_Sprint_III.glb> <çıktı klasörü>

- `tool/karakter/sprint3_sac.py`: 5 kadın + 5 erkek saç (`sac_s3_*__sac`), yalnız `head` kemiğine bağlı, atlastaki saç hücrelerini kullanır.
- `tool/karakter/sprint3.py`: kadın yüzü, vücut inceltmesi, kestane saç hücreleri. Kemiklerin yeri değişmez, klipler aynen çalışır.
- Oyuna henüz bağlı değil. Bağlanırken: atlas tek malzeme (forma/ten/saç rengi değiştirme oyundaki `__etiket` boyamasına uymaz),
  dokular 2048 PNG (15 MB) olduğundan küçültülmeli, saç bütçesi (2.800-5.300 üçgen) `kozmetik_tasarim_dili.md`'deki 600'ün üstünde.
