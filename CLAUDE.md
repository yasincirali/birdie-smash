# Claude Development Guidelines — Birdie Smash

Bağımsız badminton mobil oyunu (çalışma adı "Tüy Top" idi; yasin 2026-10-19:
ad global olsun, sandık ile hiçbir ilişkisi yok: ayrı marka, bundle
`com.birdiesmash.app`, ayrı mağaza hattı). Çalışma biçimi: değişiklikleri
onay beklemeden yap, sonunda Türkçe özetle; push saatleri kuralı (hafta içi
08:00–18:30 TR push/PR/merge yok) burada da geçerli.

- **Oyun Unity'dedir** (`unity/BirdieSmash`, aşağıda "Unity geçişi"). `assets/game/index.html`
  (HTML + canvas + Web Audio) eski sürümdür: Unity secret'ları yoksa TestFlight hattının
  yedeği olarak durur; yeni oyun/menü işi Unity'ye yazılır. Oyun mantığı Dart'a taşınmaz.
  `tuytop_*` anahtarları eski adla kalır ki oyuncu ilerlemesi sıfırlanmasın.
- **Flutter kabuğu (HTML yedek yolu) üç iş yapar:** mağaza/TestFlight hattı, tam ekran dikey
  WebView, `Haptic` JS kanalı → `HapticFeedback`. Oyun `buzz(desen)` ile
  titreşim ister; kanal yoksa `navigator.vibrate`'e düşer (tarayıcı).
- **Ses ve his oyunun içindedir:** raket sesi tel gerilimine ve vuruş türüne
  göre sentezlenir, kabuk yorumlamaz; süre/desen oyundan gelir.
- TestFlight: `main`'e birleşme → `ios-testflight.yml` (Harçlıklarım'dan
  türetildi; match dalı ve `MATCH_PASSWORD` Harçlıklarım ile ortak (Apple sertifika sınırı, 2026-10-19)). Android hattı yok.
- **Unity geçişi (2026-10-24, yasin: "Unity ile değiştirelim menüleri ve tüm oyunu"):**
  oyun + menüler `unity/BirdieSmash` (Unity 6000.0.58f2). `ios-testflight.yml` kapısı
  UNITY_LICENSE/EMAIL/PASSWORD varsa Unity yolunu (unity-builder → fastlane `beta_unity`),
  yoksa Flutter yolunu koşar; ikisi aynı bundle id ve aynı build numarası sırasını paylaşır.
  `store_listing/whats_new.txt` `=== UNITY ===` / `=== HTML ===` bölümlü; her lane kendi bölümünü gönderir.
  Unity'siz doğrulama: mono derleme (Unity modül DLL'leri) + `tool/unity_test/BotMac.cs`.
  İlerleme devri (2026-10-25): HTML `{tip:'devir'}` → kabuk `birdiesmash/kabuk` kanalı → AppDelegate tuytop_* değerlerini
  aynı adla NSUserDefaults'a yazar (= iOS PlayerPrefs); Unity `Core/Devir.cs` bir kez kabul edip `tuytop_html_devir` koyar,
  bayrak varsa kabuk yazmaz. Mağaza puanı `{tip:'puan'}` (karar oyunda, kabuk yalnız sistem API'si).
- Doğrulama: `flutter analyze && flutter test && node tool/oyun_sozdizimi.js`.
- Araçlar (2026-10-20): skill `3d-animator` (rig/mocap/retarget) + `birdie-karakter`
  (bu hat), `.mcp.json` → `blender` MCP (yalnız PC), bulut `tool/bulut_kurulum.sh`
  (bpy + Mesh2Motion kütüphanesi). Hareket kaynağı önceliği: kendi pozlarımız →
  Mesh2Motion/CMU (CC0/serbest) → Mixamo (elle, yasin'ın hesabı).
- **ML-Agents (yasin 2026-12-13):** ayrı proje `unity/BirdieEgitim` (Core kopyası `tool/mlagents/hazirla.sh`); oyunun manifest'ine
  ML-Agents/Inference **eklenmez** (yayın build'i boyutu ve açılışı). Eğitim + denge raporu `ml-egitim.yml` (`ml/**` push), rapor
  `ml-rapor` dalında; Unity'siz deneme `tool/mlagents/rapor_deneme.sh`. Ayrıntı `unity/BirdieEgitim/README.md`.
- Karakter: `tool/karakter/` (bpy, IK rig, klipler → Unity'ye FBX: `unity/BirdieSmash/Assets/Resources/karakter/`). Klipler ve bütün poz hesabı sağ ellidir (backhand ayrı klip); solak oyuncuda biten poz en sonda kemik kemik aynalanır (`Game/PlayerViewAyna.cs`, `Athlete.el`), klip ya da model aynalanmaz. Ayak işi badminton: split step, chassé, öne adım, arkaya çapraz. Renderlar
  `/mnt/project-files/birdie-smash/` altında.

- **Arayüz tasarım dili (yasin 2026-11-14):** her menü/HUD değişikliği `docs/arayuz_tasarim_dili.md`'ye uyar:
  yazı hiçbir dilde/boyda üst üste binmez, yan boşluklar ve düğme içi ortalama simetrik. UI PR'ında `ekran/kisa-yazi-*`
  turu `yazi_tasma.txt` + `yazi_cakisma.txt` "toplam 0" ister.
  15 Kas (yasin: "menüleri kolaylaştır, anlaşılır ve estetik kıl; HIG + glassmorphism, renkte best practice"): §7 sadelik (ekran başına tek iş, tek birincil eylem,
  öğe bütçesi, kademeli açma), §8 renk rol tablosu + 60-30-10 + ölçülmüş kontrast, §9 denetim listesi, §10 gerçek tasarım (AI slop yok); her UI PR'ı §9'u yanıtlar.

- **Performans kuralı (yasin 2026-12-23: "Kasma, donma, crash. İstemiyoruz." ve "sonradan yaptığımız hiçbir geliştirme performansı etkilememeli"):**
  oyuna giren her PR `docs/performans.md`'ye uyar: birleşmeden önce `ekran/kisa-hiz-*` turu koşar, `tool/hiz_karsilastir.py` ana sürümle
  karşılaştırır, `GEÇMEDİ` diyen iş birleşmez. Son satırı PR'a yaz; telefonda ölçülmeyeni ölçülmüş gibi yazma. Sınırı yalnız yasin yükseltir.

## Skill ve MCP yönlendirmesi (yasin 2026-10-29: "Unity oyuna Unity, Flutter'a Flutter")

Kod yazmadan önce ilgili skill çağrılır; uymuyorsa özette "skill dışı" yazılır.

| İş | Skill | MCP |
|---|---|---|
| Unity oyun/menü/kamera/fizik/iOS hattı (`unity/`) | `birdie-unity` | `mcp-unity` (yalnız PC, açık Editor; kurulum skill'de); bulutta doğrulama `birdie-unity` merdiveni |
| Karakter, rig, klip (`tool/karakter/`) | `birdie-karakter`, `3d-animator` | `blender` (yalnız PC) |
| Flutter kabuğu (`lib/`, `ios/`, WebView, haptic, devir kanalı) | `flutter-architecture`, `flutter-expert` ⚠️, `flutter-testing` | `dart` |
| Menü/ekran tasarımı, UI cilası | `ui-ux-pro-max`, `emil-design-eng` | `ui-ux-pro-mcp` |
| AI slop denetimi (yasin 2026-11-15: "AI slop görsel yok, incelikli ve zarif gerçek tasarım") | görsel/arayüz `unslop`, oyuncuya görünen metin `no-ai-slop` (petergyang/no-ai-slop, MIT); kural `docs/arayuz_tasarim_dili.md` §10 | — |
| Menü/HUD hareketi, geçiş, animasyon denetimi | `animate`, `apple-design`, `design-motion-principles`; denetim `review-animations`, `improve-animations`, `find-animation-opportunities`; ad bulma `animation-vocabulary` | — |
| Tasarım sistemi, token, bileşen kuralı | `design-system` (yargısı alınır, CSS sözdizimi alınmaz; kural kaynağı `docs/arayuz_tasarim_dili.md`) | `ui-ux-pro-mcp` |
| Hata / çökme / stack trace | `debugging-wizard`, sonra `uw-unity-debugging` | — |
| Kod incelemesi, PR öncesi | `code-reviewer` (+ stüdyo ajanı `unity-specialist`) | — |
| Bir kararı zorlatma / pre-mortem | `the-fool` | — |
| Dokümansız kodu çözme / doküman | `spec-miner` / `code-documenter` | — |
| iOS yerel kod (AppDelegate, devir kanalı, Game Center köprüsü) | `swift-expert` | — |
| Mağaza/tanıtım videosu | `remotion-motion-graphics` | — |
| Yeni skill yazma | `skill-creator` | — |
| Kod keşfi (her iş) | — | `codebase-memory-mcp` önce (`search_graph`, `trace_path`), sonra grep |

`flutter-expert` Bloc/GoRouter önerir; kabuk tek ekran, yönlendirme yok. Sandık'tan alınan skill'ler (2026-11-14, yasin: "Sandık içinde işine yarayabilecek skilleri ve mcpleri al") `.claude/skills/` altında kopyadır; web/CSS örnekleri Unity UI Toolkit'e yargı olarak taşınır. Alınmayanlar: Supabase/SQL/güvenlik (sunucu yok), web sitesi tasarım skill'leri (`brag`/`canvas-design` 2026-12-04'ten beri video/görsel için kullanılır, aşağıda; repoya kopyalanmaz, sandikapp'ten global gelir). `.mcp.json`'a `codebase-memory-mcp`, `dart`, `ui-ux-pro-mcp` eklendi (yalnız PC yolları; bulutta `tool/bulut_kurulum.sh` kurar). Bulutta
skill'ler ve `codebase-memory`/`dart`/`ui-ux-pro` sunucuları sandikapp'in
`tool/bulut_kurulum.sh` betiğiyle her thread'e açılır.


## Video ve görsel üretimi (yasin 2026-12-04: "tüm mobil uygulamalar için görsel ve video")

Araçlar sandık ile aynı kurulumdur. Skill'lerin kendi paleti/teması **alınmaz**: videoda ve
görselde Birdie Smash'in kendi kimliği (Stadyum Pop renkleri, `docs/arayuz_tasarim_dili.md`) geçer; skill'lerden yalnız hareket (motion) kuralları alınır.

| İş | Skill / araç |
|---|---|
| Genel video, mağaza önizlemesi, özellik duyurusu, Reel/Short | `remotion-motion-graphics` (Remotion) |
| Anlatımlı launch videosu | `brag` → Hyperframes (`hyperframes`, `hyperframes-cli`, `media-use`, `slideshow` …) |
| Avatar / yapay ses | `heygen` MCP (`.mcp.json`, OAuth: yasin `/mcp` → heygen → giriş) |
| Poster / statik görsel kompozisyon | `canvas-design` (yalnız kompozisyon; yeni maskot/arka plan/süs görseli üretimi yukarıdaki görsel üretim kuralına, OpenAI Image API'ye tabidir) |
| Reklam metni ve varyasyonları | `ad-creative` |

- **ffmpeg:** PATH'te yok. Hyperframes tam sürüm ffmpeg ister; Remotion'un compositor ffmpeg'i
  kısıtlı build'dir, yetmez. Video klasöründeki `ffmpeg-static`'i render komutunda PATH'e ekle:
  `export PATH="$(npm run -s ffmpeg-path):$PATH"` (video klasöründe).
- Video projesi: `store_listing/preview_video/` (`npm ci`; README orada).
- Remotion ve ffmpeg-static uygulamanın bağımlılıklarına **eklenmez**; yalnız video klasöründe durur.
- **⚠️ HeyGen'e gönderilen her şey dışarı çıkar.** Gerçek kullanıcı verisi, hesap ekranı, ham kayıt
  gönderme; demo verisiyle çalış.
- Seslendirme: Kokoro'da Türkçe yok. Gerekirse sandikapp `store_listing/preview_video/scripts/seslendir_ema.py` (EMA Lightning, yerel GPU) bu repoya uyarlanır; henüz kurulmadı.
- Hyperframes skill'leri `heygen-com/hyperframes` deposundan (Apache 2.0) `.claude/skills/` altına
  kopyalandı (2026-12-04, commit ca03407); güncellemek için aynı klasörleri yeniden kopyala.
  `brag`, `canvas-design`, `ad-creative`, `remotion-motion-graphics` sandikapp'te; bulut kurulum
  betiği hepsini her thread'de `~/.claude/skills`'e koyar.

## Stüdyo ajanları (yasin 2026-11-05: claude-unity-game-studio "en verimli nasıl kullanırız")

`.claude/agents/` 11 rol (kaynak ve neyin neden alınmadığı `.claude/agents/KAYNAK.md`). Ajan kullanıcıya soru sormaz,
bulgu döner; uygulayan çağıran Claude'dur. Oturumun ajan listesinde yoksa (thread'ler `/home/user`'da başlar) aynı
rol `general-purpose` ajana "önce `/home/user/birdie-smash/.claude/agents/<ad>.md`'yi oku, o rol olarak çalış" diye verilir.
Maliyet kuralı: ajan pahalıdır; yalnız aşağıdaki anlarda, en fazla 3 paralel ve dar görevle.

| An | Ajanlar (paralel) | Görev |
|---|---|---|
| Ar-Ge fikir turu | `game-designer`, `art-director` | Rakip oyunla kıyaslı fikirler (sayı ve takvim `/mnt/project-files/birdie-smash/arge/TUR_*.md`); arcade hissi önce |
| Ar-Ge inceleme turu | `ux-designer` + `accessibility-specialist`, `performance-analyst` | Son ekran turu karelerinden kontrast/okunurluk/HIG; kare süresi ve GC |
| Ekonomi/ödül değişikliği | `economy-designer` | Öneri; karar dev thread'in |
| PR açmadan önce (Unity diff) | `unity-specialist` ya da UI ise `unity-ui-specialist`, `qa-tester` | Diff incelemesi + BotMac/ekran turu test adımları |
| Ses, efekt, sevinç, his | `sound-designer`, `technical-artist` | Somut parametreli öneri |

Unity bilgi skill'leri (`unity-ui`, `unity-animation`, `unity-performance`, `unity-platforms`, `uw-game-feel-integrator`,
`eng-unity-mobile-optimization` …) Unity 6 API başvurusudur; `birdie-unity` skill'inden sonra, ilgili konuda okunur.
Projede olmayan paket önerileri (VContainer, UniTask, PrimeTween, Addressables, DOTS) uygulanmaz.
