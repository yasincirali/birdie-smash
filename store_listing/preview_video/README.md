# Mağaza önizleme ve tanıtım videoları

Uygulama kodunun dışında ayrı video projesi (yasin 2026-12-04, sandık'taki
`store_listing/preview_video/` düzeni). Remotion ve ffmpeg-static yalnız burada;
uygulamanın bağımlılıklarına eklenmez. `store_listing/**` TestFlight derlemesi tetiklemez.

```bash
cd store_listing/preview_video
npm ci                                   # remotion, @remotion/cli, ffmpeg-static
export PATH="$(npm run -s ffmpeg-path):$PATH"   # Hyperframes tam ffmpeg ister; Remotion'unki yetmez
npx remotion studio                      # Remotion kompozisyonu (src/ eklenince)
npx hyperframes check && npx hyperframes render   # brag/Hyperframes kompozisyonu
```

- Hangi iş hangi skill'e gider: kök `CLAUDE.md` → "Video ve görsel üretimi".
- Görsel kimlik uygulamanın kendisinden gelir; skill paletleri alınmaz.
- HeyGen'e gerçek kullanıcı verisi, hesap ekranı ya da ham kayıt gönderilmez.
- Türkçe seslendirme: sandikapp `store_listing/preview_video/scripts/seslendir_ema.py`
  (EMA Lightning, yerel GPU) gerekirse buraya `scripts/` altına uyarlanır; henüz kurulmadı.
- Üretilenler (`out/`, `public/shots/`) repoya girmez.

## App Store önizlemesi (2026-12-04)

Kaynak oyunun kendi kaydı: ekran turunun video kipi (`Game/VideoTuru.cs`), `ekran/video-*` dalına push → CI bölümleri mp4'e
çevirip `ekran-sonuc/rN/video/`'ya yazar. Oyun 1/30 sn sabit adımla ilerler, her kare okunur: yavaş bulut GL'inde de 30 fps.
Not: `Time.captureDeltaTime` ölçeksiz zamanı etkilemiyor (r346: unscaledDt 0,054); menü geçişleri kayıtta biraz hızlı akar.

```bash
python3 scripts/muzik_sentez.py                      # public/audio/ (sentez müzik, lisanssız)
# klipler: ekran-sonuc/rN/video/*.mp4 → public/shots/
bash scripts/teslim.sh                               # out/teslim/birdie_onizleme_{TR,EN}_886x1920.mp4
```
Kurgu `src/kurgu.ts` (sahne, kaynak klip, süre, başlık, konum), görünüm `src/Onizleme.tsx`, renkler `src/theme.ts` (oyunun
kendi rolleri). Maç sahneleri tam ekran, başlık skor satırının altında koyu kartta; menü sahneleri küçültülmüş kartta, başlık
üstte. Skill'in grade/grain katmanı oyun görüntüsüne uygulanmaz (Apple 2.3.4: görüntü uygulamanın kendisi).
