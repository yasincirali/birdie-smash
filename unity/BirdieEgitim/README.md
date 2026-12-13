# BirdieEgitim: ML-Agents eğitim projesi

Birdie Smash'in kurallarını (Core) Unity ML-Agents ajanına oynatıp denge raporu çıkaran ayrı Unity projesi
(yasin 2026-12-13). Oyun projesi `unity/BirdieSmash` bu projeyi hiç görmez: ML-Agents paketi, gRPC ve AI Inference
yayın build'ine girmez, boyut ve açılış süresi değişmez.

## Ne yapar
- `Assets/Egitim/BirdieOrtam.cs`: gözlem (26 sayı), eylem (koşu hedefi + kaydırma 6 sürekli, vur/servis/split + kavis ayrık),
  ödül (sayı ±1, kendi vuruşu +0,01, servisi bekletmek −0,002). Saf C#, Core ile mono'da da derlenir.
- `BirdieAjan.cs`: ML-Agents `Agent` kabuğu, eylem maskesi (pencere yokken vur yok).
- `EgitimSahnesi.cs`: boş sahnede kendini kurar, 16 maçı paralel ve render'sız sürer; `-rapor` ile rapor kipi.
- `RaporToplayici.cs`: (zorluk × basamak) tablosu, kazandıran vuruş, hata, ralli, bayraklar (zorluk eğrisi kırığı, final
  çok kolay/zor, baskın vuruş, kısa ralli).

## Bulutta (önerilen): GitHub Actions
`ml/<ad>` dalına push ya da Actions › "ML-Agents — eğitim ve rapor" › Run workflow. Linux binary derlenir, 20M adım eğitilir
(xvfb altında, ~4,5 saat sınırı; Linux player -nographics ile çöküyor), sonra ajan bütün basamakları 4 zorlukta, otomatik ve elle koşuyla oynar. Rapor iş özetinde ve
`ml-rapor` dalında `rN/` altında (model `Birdie.onnx` dahil).

## PC'de (Windows)
1. `powershell tool/mlagents/hazirla.ps1` (Core ve veriyi kopyalar; her eğitimden önce).
2. Unity Hub › Add › `unity/BirdieEgitim` (Unity 6000.0.58f2). İlk açılış paketleri indirir.
3. Python 3.10.12: `pip install torch==2.2.2 --index-url https://download.pytorch.org/whl/cpu` ve `pip install mlagents==1.1.0`.
4. `mlagents-learn unity/BirdieEgitim/config/birdie_ppo.yaml --run-id=birdie`, sonra Editor'de Play (ya da menü
   Birdie › Eğitim build'i (Windows) ve `--env=Build/Windows/BirdieEgitim.exe --num-envs=4`).
5. Rapor: `mlagents-learn ... --run-id=birdie --resume --inference --env=<build> --env-args -rapor rapor.md -rapor-mac 10`.

Eğitimci bağlı değilken Play sezgisel botla oynar (Heuristic). Unity'siz deneme: `bash tool/mlagents/rapor_deneme.sh 12 0,1,2,3 1 /tmp/r.md`.

## Sürümler
Unity paketi `com.unity.ml-agents` 4.0.0 (release 23, Unity 6000.0) + Python `mlagents` 1.1.0: eşleşen çift. 4.1.0'ın Python
tarafı PyPI'da yok (2026-12-13); yükseltme ikisi birlikte.

## Sözleşme
Gözlem/eylem sayıları `BirdieOrtam.GOZLEM/SUREKLI/AYRIK`. Değişirse eski `.onnx` geçersizdir, yeniden eğitilir.
`ZORLUK_RAKIP/ZORLUK_LASTIK` Game/Ayar.cs kopyası; oyunda değişirse burada da değişir.
