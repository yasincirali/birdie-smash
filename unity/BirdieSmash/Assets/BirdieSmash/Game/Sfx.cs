// Ses: HTML'deki Web Audio sentezinin C# karşılığı. Dosya yok; her ses kodla üretilir. Web Audio düğümleri
// (osilatör, gürültü tamponu, BiquadFilter, üstel zarf) burada çevrimdışı örnek örnek hesaplanır (Synth), sonuç
// AudioClip olarak önbelleğe girer (HTML VSES: vuruş sesi her bileşimde bir kez, iki farklı rastgele çekimle kaydedilir).
// Raket sesi (HTML vurusCal), üç katman:
//   (1) tel modları: f0 = 1480·ton (±%2,5), kısmiler ×[1, 1,63, 2,41, 3,3] kazanç [.24 .13 .08 .045], sönüm (.1 − i·.018)·ring/ton,
//       1,045 kat yukarıdan 12 ms'de iner; tel ani patlaması highpass 3200·ton; çatırtı bandpass 4300·√ton;
//   (2) kafa/çerçeve: üçgen 235·kafa + lowpass gürültü 360·kafa; sıyırmada kare dalga 640·kafa "klonk";
//   (3) mantar tıkırtısı bandpass 1300, tüy hışırtısı bandpass 6200; slice'ta 2200→5200·ton "zzip" + 4 kanat çırpışı;
//   salon yansıması (55 ms) ve lowpass 1700 oda kuyruğu. Tür karışımı HITMIX, isabet ve slice çarpanları HTML ile aynı.
//   Rakip: ×0,5, lowpass 3 kHz, 30 ms geç. Tel gerginliği (ton = √(T/26)) ve raket kafası (kafa) ekipmandan gelir.
// Diğerleri HTML ile aynı: ralli melodisi (beşli dizi, ben 392 Hz / rakip 196 Hz, akışta armoni), ralli ≥ 6'da davul, smaçta
// düdük, seyirci uğultusu (bandpass 520 → lowpass 1400; 2026-11-19 rallide sessiz, yalnız sayı tepkileri), vuruş penceresinde "su altı"
// (tüm ses lowpass 750 Hz: AudioLowPassFilter dinleyicide), file "puf", bant tınısı, yer pıtırtısı, çizgi kamerası
// davulu, sevinç/iç çekiş, yön değişiminde ayakkabı gıcırtısı, parmak hızıyla raket uğultusu (canlı bandpass).
// Web Audio'daki son kompresör yok (Unity mikserinde yok; düzeyler HTML'deki kazançlarla).
// Titreşim: desen burada hesaplanır (Desen, HTML hapHit), Yerel.Vurus iOS eklentisiyle çalar (Plugins/iOS/BirdieYerel.mm).
// 2026-10-27 his turu (yasin: "sesle ilgili sen kendin tatmin edici şekilde ilerle, ben gerçekçi sesler eklerim ilerde"):
//  - Kayıtlı ses kancası: Assets/Resources/ses/<ad>.wav|ogg|mp3 varsa o ad için sentez yerine kayıt çalar, kod değişmez.
//    Aynı adın çeşitlemeleri <ad>_1, <ad>_2 … (sırayla, ilk eksikte durur) rastgele seçilir. Adlar KAYIT_ADLARI'nda; vuruşta
//    önce isabetli ad (vurus_smash_perfect), yoksa türün adı (vurus_smash). Rakibin vuruşu aynı kaydı kısık ve 3 kHz
//    süzgeçli kaynaktan çalar (sentezdeki uzaklık kuralı). Kayıt yoksa ses birebir eski sentezdir. Lisans: yalnız CC0 ya
//    da kendi kaydımız, bildirimi legal/ucuncu_taraf.md (repo kuralı).
//  - Vuruşun gücü sese biner: topun çıkış hızı (m/s) kazancı ve perdeyi hafifçe değiştirir (yavaş drop kısık ve bir tık
//    tiz, 60 m/s smaç dolu ve tok); smaç/file vuruşu/sıçrayarak smaçta altta kısa bir gövde darbesi (80 → 45 Hz, 70 ms):
//    telefon hoparlöründe duyulmaz ama kulaklıkta "punch" verir, iOS hoparlöründe tiz katman zaten taşıyor.
//  - Seyirci ralliye tepki verir: 8, 12, 16 … vuruşta yükselen "ooo" (gerilim), 10+ vuruşluk ralliden sonra alkış
//    (ralli uzadıkça uzun ve gür); kısa ralli eski sevinç sesiyle kalır (her sayıda alkış ucuzlar).
// 2026-10-30 menü müziği (Ar-Ge 30 Eki #1, yasin "1-2 yap"): yalnız menüde; maçta müzik yok (perde kapanırken söner, seyirci
// yükselir). Ayrı "Müzik" çipi (tuytop_muzik, varsayılan açık); başka uygulama ses çalıyorsa başlamaz (iOS
// secondaryAudioShouldBeSilencedHint). Hareketi azalt müziği etkilemez (hareket değil ses). 2026-12-22: kodla üretilen "Tüy Pop"
// (yasin: "berbat") kalktı, yerine kayıt parça geldi: Resources/ses/menu_muzik.wav, 142 sn dikişsiz döngü (tool/ses/muzik_dongu.py).
// 2026-12-27 gerçek kayıt (yasin: "freesounddan vuruş efektleri ve sfx efektleri arayabilir misin vuruşlarda kayıt kalite farklarımız var gibi"):
//  - Maçın bütün vuruşları, raket savurması, yer, file, bant, ayak, düşen gövde ve seyirci Freesound'daki açık lisanslı kayıtlardan; hepsi
//    tek araçtan geçer (tool/ses/vurus_uret.py): aynı ton eğrisi, aynı sönüm, temas ilk 2 ms'de. Eski dokuz dosya kalktı (üç ayrı ortam,
//    temas 4–24 ms geç, sıçrayarak smaç 10 dB daha uğultulu). Lisanslar: tool/ses/README.md ve Ayarlar > Lisanslar.
//  - Tel gerginliği kayıtta da duyulur (TelPerde), sıyırma kendi kaydını çalar (vurus_siyrik), aynı klip art arda gelmez (Sec).
//  - Kayıtlar perde altında yüklenir (Isit); kaydı olan sesin sentezi artık hiç üretilmez, yalnız kayıt yoksa yedektir.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    // Çevrimdışı mini Web Audio: her katman kendi süzgecinden geçip ortak tampona eklenir.
    public class Synth
    {
        public const int SR = 44100; public readonly float[] buf; readonly System.Random rnd;
        public Synth(float sec, int seed) { buf = new float[Mathf.CeilToInt(SR * sec)]; rnd = new System.Random(seed); }
        public float R() { return (float)(rnd.NextDouble() * 2 - 1); }

        public class Biquad
        {
            float b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public Biquad(string type, float f, float q) { Set(type, f, q); }
            // RBJ ses kitabı (Web Audio BiquadFilterNode aynı formüller; lowpass/highpass Q dB değil doğrusal kabul edildi)
            public void Set(string type, float f, float q)
            {
                f = Mathf.Clamp(f, 10, SR * .49f); float w = 2 * Mathf.PI * f / SR, cs = Mathf.Cos(w), sn = Mathf.Sin(w), al = sn / (2 * Mathf.Max(.0001f, q)), a0;
                if (type == "lowpass") { b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = b0; }
                else if (type == "highpass") { b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = b0; }
                else { b0 = al; b1 = 0; b2 = -al; }   // bandpass, sabit 0 dB tepe
                a0 = 1 + al; a1 = -2 * cs; a2 = 1 - al; b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
            }
            public float Run(float x) { float y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        }
        static float Wave(string type, float ph)
        {
            ph -= Mathf.Floor(ph);
            switch (type) { case "triangle": return 1 - 4 * Mathf.Abs(ph - .5f); case "square": return ph < .5f ? 1 : -1; case "sawtooth": return 2 * ph - 1; default: return Mathf.Sin(2 * Mathf.PI * ph); }
        }
        // HTML decay(): frekans f·glide'dan 12 ms'de f'e üstel iner; kazanç 1,5 ms'de v'ye çıkar, d'de .0001'e üstel iner.
        public void Decay(float t, float f, string type, float v, float d, float glide = 1, Biquad flt = null)
        {
            int s0 = (int)(t * SR), n = (int)((d + .0015f + .03f) * SR); float ph = 0;
            for (int i = 0; i < n && s0 + i < buf.Length; i++)
            {
                float tt = i / (float)SR; float ff = glide != 1 && tt < .012f ? f * Mathf.Pow(glide, 1 - tt / .012f) : f; ph += ff / SR;
                float g = tt < .0015f ? v * tt / .0015f : tt < .0015f + d ? v * Mathf.Pow(.0001f / v, (tt - .0015f) / d) : 0;
                float x = Wave(type, ph) * g; if (flt != null) x = flt.Run(x); if (s0 + i >= 0) buf[s0 + i] += x;
            }
        }
        // HTML tone(): kazanç v'den d sonunda .0001'e üstel.
        public void Tone(float t, float f, float d, string type, float v, Biquad flt = null)
        {
            int s0 = (int)(t * SR), n = (int)((d + .02f) * SR); float ph = 0;
            for (int i = 0; i < n && s0 + i < buf.Length; i++) { float tt = i / (float)SR; ph += f / SR; float g = tt < d ? v * Mathf.Pow(.0001f / v, tt / d) : 0; float x = Wave(type, ph) * g; if (flt != null) x = flt.Run(x); buf[s0 + i] += x; }
        }
        // Frekansı değişen ton (düdük, gıcırtı, davul): fn(tt) Hz, gn(tt) kazanç.
        public void Sweep(float t, float d, string type, System.Func<float, float> fn, System.Func<float, float> gn)
        {
            int s0 = (int)(t * SR), n = (int)(d * SR); float ph = 0;
            for (int i = 0; i < n && s0 + i < buf.Length; i++) { float tt = i / (float)SR; ph += fn(tt) / SR; buf[s0 + i] += Wave(type, ph) * gn(tt); }
        }
        // HTML burstN(): zarf (1 − i/n)^env gürültü, süzgeç, kazanç.
        public void Burst(float t, float d, string type, float f, float v, float q = 1, float env = 3)
        {
            int s0 = (int)(t * SR), n = Mathf.Max(8, (int)(d * SR)); var b = new Biquad(type, f, q);
            for (int i = 0; i < n + SR / 50 && s0 + i < buf.Length; i++) { float x = i < n ? R() * Mathf.Pow(1 - i / (float)n, env) : 0; buf[s0 + i] += b.Run(x) * v; }
        }
        // Sinüs zarflı, süzgeç frekansı süpürülen gürültü (slice "zzip", iç çekiş).
        public void NoiseSweep(float t, float d, float f0, float f1, float q, float v, bool expo, System.Func<float, float> zarf)
        {
            int s0 = (int)(t * SR), n = (int)(d * SR); var b = new Biquad("bandpass", f0, q);
            for (int i = 0; i < n && s0 + i < buf.Length; i++) { float u = i / (float)n; if (i % 32 == 0) b.Set("bandpass", expo ? f0 * Mathf.Pow(f1 / f0, u) : Mathf.Lerp(f0, f1, u), q); buf[s0 + i] += b.Run(R()) * v * zarf(u); }
        }
        // Salon yansıması (2026-11-05 ses turu): Schroeder; 4 sönümlü tarak + 2 tümgeçiren, giriş 500 Hz highpass (kuyruk
        // boğuk olmasın), 14 ms ön gecikme, çıkış 4,5 kHz lowpass. Kayıtlı badminton vuruşları 0,2–0,5 sn salon kuyruğu
        // taşıyor; eski sentez 80 ms'de kesiliyordu ("kuru ve hep aynı"). Maliyet O(n), vuruş başına ~1 ms.
        public void Salon( float wet, float rt, float damp)
        {
          float[] b = buf; int pre = (int)(.014f * SR), n = b.Length; var hp = new Biquad("highpass", 500, .707f);
          var gir = new float[n]; for (int i = pre; i < n; i++) gir[i] = hp.Run(b[i - pre]);
          float[] cd = { .0297f, .0371f, .0411f, .0437f }; var outv = new float[n];
          for (int c = 0; c < 4; c++)
          {
            int d = (int)(cd[c] * SR), p = 0; float g = Mathf.Pow(10, -3 * cd[c] / rt) * .25f, lp = 0; var line = new float[d];
            // .25 karışım kazancı geri beslemeye gömülü: hat içeriği ¼ ölçekte tutulur, çıkış doğrudan toplanır
            for (int i = 0; i < n; i++) { float y = line[p]; lp = y * (1 - damp) + lp * damp; line[p] = gir[i] * .25f + lp * g * 4; outv[i] += y; if (++p == d) p = 0; }
          }
          foreach (var ad in new[] { .005f, .0017f })
          {
            int d = (int)(ad * SR), p = 0; var line = new float[d]; const float g = .7f;
            for (int i = 0; i < n; i++) { float bu = line[p], x = outv[i]; outv[i] = -g * x + bu; line[p] = x + g * bu; if (++p == d) p = 0; }
          }
          var lp2 = new Biquad("lowpass", 4500, .707f); for (int i = 0; i < n; i++) b[i] += lp2.Run(outv[i]) * wet;
        }
        public AudioClip Clip(string ad, float kazanc = 1, float gecikme = 0, float lowpass = 0)
        {
            int off = (int)(gecikme * SR); var d = new float[buf.Length + off]; Biquad lp = lowpass > 0 ? new Biquad("lowpass", lowpass, .707f) : null;
            for (int i = 0; i < buf.Length; i++) { float x = buf[i] * kazanc; if (lp != null) x = lp.Run(x); d[i + off] = Mathf.Clamp(x, -1, 1); }
            var c = AudioClip.Create(ad, d.Length, 1, SR, false); c.SetData(d, 0); return c;
        }
    }

    public class Sfx : MonoBehaviour
    {
        AudioSource src, trb, opSrc, yerSrc; readonly AudioSource[] vurusSrc = new AudioSource[4]; int vurusSira; AudioLowPassFilter suAlti; float suHedef = 22000; System.Random rnd = new System.Random(5); int seed = 11;
        AudioSource crowd; float crowdHedef; Swoosh swo;
        // Menü müziği: Resources/ses/menu_muzik.wav (2026-12-22, yasin "daha profesyonel bişey koyalım", seçimi "Touch of Funk", JMHBM, CC BY 4.0;
        // atıf Lisanslar ekranında). menude GameRoot'tan: menüdeyken ve perde menüyü örtmüyorken. Düzey .3: dosya -18 LUFS; telefon
        // hoparlöründe eski müzikle aynı yükseklikte, düğme sesleri üstünde kalır (ölçüm: ses/muzik/OKU.md).
        public System.Func<bool> menude; AudioSource muzik; ResourceRequest muzikIstek; float muzikDuzey, digerT; int muzikYer; bool muzikCalar, digerCaliyor;
        const float MUZIK_DUZEY = .3f;
        readonly Dictionary<string, AudioClip[]> vses = new Dictionary<string, AudioClip[]>(); readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        static readonly int[] PENTA = { 0, 2, 4, 7, 9 };
        // Tür karışımı (2026-11-05 ses turu): pat = smaçın kuru şaklaması (2,9 kHz bandpass), rt/wet = salon kuyruğu süresi
        // ve düzeyi. Drop kısık, parlak ve kısa; smaç kuru ve sert; clear en çok tel çınlaması.
        class Mix { public float a, str, frm, crk, ring, hiss, pat, rt, wet; }
        static readonly Dictionary<string, Mix> HITMIX = new Dictionary<string, Mix> {
            {"smash",new Mix{a=1,str=.8f,frm=.7f,crk=1,ring=.5f,hiss=1,pat=1,rt=.5f,wet=.5f}},
            {"clear",new Mix{a=.78f,str=1,frm=.5f,crk=.45f,ring=1,hiss=.5f,pat=.5f,rt=.55f,wet=.5f}},
            {"drive",new Mix{a=.8f,str=.9f,frm=.6f,crk=.7f,ring=.55f,hiss=.6f,pat=.75f,rt=.45f,wet=.45f}},
            {"drop",new Mix{a=.42f,str=.75f,frm=.1f,crk=.4f,ring=.6f,hiss=0,pat=.35f,rt=.35f,wet=.4f}}};

        public static Sfx Build(Transform root, Transform listener)
        {
            var g = new GameObject("ses"); g.transform.SetParent(root, false); var s = g.AddComponent<Sfx>(); s.Init(listener); return s;
        }
        void Init(Transform listener)
        {
            src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = false; src.spatialBlend = 0;
            uiSrc = gameObject.AddComponent<AudioSource>(); uiSrc.playOnAwake = false; uiSrc.spatialBlend = 0;   // 2026-11-22 menü sesleri: perde oynatması src.pitch'i (Tik, Okudun) bozmasın diye ayrı kaynak
            trb = gameObject.AddComponent<AudioSource>(); trb.playOnAwake = false; trb.spatialBlend = 0;   // tribün tek-atımlıkları: düzeyi Ayar.SeyirciK (Update)
            // Vuruşlar perdeli çaldığı için ayrı kaynaklardan (PlayOneShot perde almaz); 4 kaynak üst üste binen vuruşa yeter.
            for (int i = 0; i < vurusSrc.Length; i++) { vurusSrc[i] = gameObject.AddComponent<AudioSource>(); vurusSrc[i].playOnAwake = false; vurusSrc[i].spatialBlend = 0; }
            // Top düşüşü ve file kendi kaynağında: konum panı (pan notu) menü/ralli seslerinin çaldığı src'yi kaydırmasın.
            yerSrc = gameObject.AddComponent<AudioSource>(); yerSrc.playOnAwake = false; yerSrc.spatialBlend = 0;
            // Rakibin kayıtlı vuruşu: ayrı nesnede 3 kHz alçak geçiren (AudioLowPassFilter nesnedeki tüm kaynaklara uygulanır).
            var og = new GameObject("rakip_ses"); og.transform.SetParent(transform, false); opSrc = og.AddComponent<AudioSource>(); opSrc.playOnAwake = false; opSrc.spatialBlend = 0;
            var olp = og.AddComponent<AudioLowPassFilter>(); olp.cutoffFrequency = 3000;
            suAlti = listener.gameObject.AddComponent<AudioLowPassFilter>(); suAlti.cutoffFrequency = 22000; suAlti.lowpassResonanceQ = 1;
            // seyirci: 2 sn döngü gürültü, bandpass 520 (Q .8) → lowpass 1400
            var sy = new Synth(2, 3); var bp = new Synth.Biquad("bandpass", 520, .8f); var lp = new Synth.Biquad("lowpass", 1400, .707f);
            for (int i = 0; i < sy.buf.Length; i++) sy.buf[i] = lp.Run(bp.Run(sy.R()));
            Yumusat(sy.buf, 2000);
            var ks = Kayit("seyirci");
            crowd = gameObject.AddComponent<AudioSource>(); crowd.clip = ks != null ? ks[0] : sy.Clip("seyirci", 3); crowd.loop = true; crowd.volume = 0; crowd.playOnAwake = false; crowd.Play();
            var sg = new GameObject("ugultu"); sg.transform.SetParent(transform, false); swo = sg.AddComponent<Swoosh>();
            // Kayıtların hepsi burada, müzik ve menü dokularının LoadAsync'i başlamadan: karelere yayılınca bir yükleme süren istekleri
            // bekleyip açılış perdesini 1,2 sn donduruyordu (r1245). Hepsi birlikte ~7 ms (bulut, r1253).
            { var olY = System.Diagnostics.Stopwatch.StartNew(); foreach (var ad in KAYIT_ADLARI) Kayit(ad); NotaVar(); OlcEkle("kayit", (float)olY.Elapsed.TotalMilliseconds); }
            Isit();   // açılış perdesi bu sıra bitene kadar kapalı kalır (Hazir)
            muzikIstek = Resources.LoadAsync<AudioClip>("ses/menu_muzik");
        }
        // döngü dikişinde tık olmasın: baş ve son karışır
        static void Yumusat(float[] b, int n) { for (int i = 0; i < n; i++) { float k = i / (float)n; b[i] = b[i] * k + b[b.Length - n + i] * (1 - k); } }

        // Sık vuruşlar maç öncesi hazırlanır (HTML vsesIsit): servis, her tür × üç isabet, süper smaç; Unity'de rakibin
        // sesi ayrı tampon olduğu için rakibin vuruşları da. HTML gibi tek seferde değil, sıraya girer ve yalnız sakin
        // anlarda (menü, perde, sayı arası, duraklatma, servis beklerken) karede ikişer işlenir (HTML vsesSakin): eskiden
        // açılışta tek karede ~30 tampon üretiliyor, tel gerginliği değişince ilk vuruşlar o karede sentezleniyordu.
        // Sıra boşalana kadar perde kapalı kalır (Hud: dönen tüy top + "Hazırlanıyor…").
        readonly Queue<System.Action> isitSira = new Queue<System.Action>(); public System.Func<bool> sakin;
        public bool Hazir { get { return isitSira.Count == 0; } }
        public static readonly Dictionary<string, float> Olc = new Dictionary<string, float>();
        static void OlcEkle(string k, float ms) { float v; Olc.TryGetValue(k + ".toplam", out v); Olc[k + ".toplam"] = v + ms; Olc.TryGetValue(k + ".en", out v); Olc[k + ".en"] = Mathf.Max(v, ms); Olc.TryGetValue(k + ".adet", out v); Olc[k + ".adet"] = v + 1; }
        public void Isit()
        {
            isitSira.Clear();   // tel/raket değişip yeniden istenirse sıra ikilenmesin
            foreach (var u in UI_TURLER) { string uu = u; isitSira.Enqueue(() => UiIsit(uu)); }   // 2026-11-22: ilk menü dokunuşunda sentez takılması olmasın
            isitSira.Enqueue(SentezSira);   // kayıtlar yüklendikten sonra: yalnız kaydı olmayan vuruşların sentezi sıraya girer
            ArtKur();
        }
        void SentezSira()
        {
            Sira("clear", "good", false, false, true, false); Sira("drop", "good", false, false, true, false);
            foreach (var t in HITMIX.Keys) foreach (var q in new[] { "good", "perfect", "poor" }) { string tt = t, qq = q; Sira(tt, qq, false, false, false, false); }
            Sira("smash", "perfect", false, true, false, false); Sira("smash", "good", false, true, false, false);
            Sira("jump", "perfect", false, false, false, false); Sira("jump", "good", false, false, false, false);
            foreach (var t in HITMIX.Keys) foreach (var q in new[] { "good", "perfect", "poor" }) { string tt = t, qq = q; Sira(tt, qq, false, false, false, true); }
            Sira("clear", "good", false, false, true, true); Sira("drop", "good", false, false, true, true);
            Sira("jump", "good", false, false, false, true);
            // İnceleme 2026-11-15 12:05 #1: kesme (slice) vuruşu anahtara girdiği hâlde ısıtılmıyordu; oturumun ilk aldatmasında
            // (oyunun ustalık anı) iki tampon + yankı o vuruş karesinde sentezleniyordu. Slice poor'da açılmaz (Aldatma:241), bu
            // yüzden yalnız good/perfect, iki taraf. Rakibin tam smacı ve sıçrama perfect'i de aynı delikti.
            foreach (var t in HITMIX.Keys) foreach (var q in new[] { "good", "perfect" }) foreach (var op in new[] { false, true })
            { string tt = t, qq = q; bool oo = op; Sira(tt, qq, true, false, false, oo); }
            Sira("smash", "perfect", false, true, false, true); Sira("smash", "good", false, true, false, true);
            Sira("jump", "perfect", false, false, false, true);
        }
        // Ralli sesleri (İnceleme turu 2026-11-10 17:08 #4): ralli notası (15 basamak × 3 renk) ve perfect serisi tonları (13)
        // ralli ortasında ilk kez sentezleniyordu: en heyecanlı anda ana iş parçacığında tampon. Ayrı, düşük öncelikli sıra:
        // Hazir'a sayılmaz (perde bunlar için beklemez), vuruş sırası bitince sakin anlarda karede bir tane. Önbellek kalıcı
        // olduğundan bir kez kurulur.
        readonly Queue<System.Action> artSira = new Queue<System.Action>(); bool artKuruldu;
        void ArtKur()
        {
            if (artKuruldu) return; artKuruldu = true;
            System.Action<string, System.Action> yedek = (ad, f) => artSira.Enqueue(() => { if (Kayit(ad) == null) f(); });   // kaydı varsa sentezi kurulmaz
            for (int i = 0; i < 15; i++) { int n = i; yedek("vurus_clear", () => { RallyKlip(n, true, true); RallyKlip(n, true, false); RallyKlip(n, false, false); }); }
            for (int i = 0; i <= 12; i++) { int n = i; artSira.Enqueue(() => PerfectKlip(n)); }
            yedek("govde", () => KickKlip());
            // Sayı ve maç sonu sesleri (2026-11-12, yasin: "sayı sonrası animasyonda kasma, maç sonu sevinçte donma"): coşku (1,2 sn
            // süzgeçli gürültü), iç çekiş, alkış ve sayı arpeji ilk kez tam sayı ya da maç sonu anında sentezleniyordu; her biri
            // ana iş parçacığında birkaç ms tampon + AudioClip.SetData, sevinç ve sayı yazısıyla aynı karede. Kayıtlı ses varsa
            // (Kayit) sentez hiç çağrılmaz; kayıtsız yolun klipleri burada, aynı anahtarlarla önceden kurulur. Dans motifleri de.
            foreach (var v in new[] { .14f, .18f, .24f }) { float vv = v; yedek("cosku", () => CheerKlip(vv)); }
            foreach (var v in new[] { .06f, .07f, .08f, .09f }) { float vv = v; yedek("ic_cekis", () => GaspKlip(vv, 0)); }
            yedek("ic_cekis", () => GaspKlip(.07f, .38f));
            for (int c = 0; c < 2; c++) { int cc = c; yedek("alkis", () => AlkisKlip(false, cc)); yedek("alkis_uzun", () => AlkisKlip(true, cc)); }
            artSira.Enqueue(() => NotalarKlip(523, SAYI_ARPEJ, .18f, .08f, .07f)); artSira.Enqueue(() => KayipKlip()); ImzaIsit();
            // 2026-12-25 (r1051 ölçümü): topun yere düşüşü (yankılı, 390 KB), çizgi kamerası, tekrar geçişi, görev, Akış ve okuma arpejleri hâlâ
            // ilk kez maçın içinde üretiliyordu; düşüş ve çizgi kamerası tam sayı karesinde. Anahtar çalanla aynı: o an önbellekten döner.
            foreach (var b in new[] { false, true }) { bool bb = b; yedek("yer", () => YerKlip(bb)); artSira.Enqueue(() => HawkKlip(bb)); }
            artSira.Enqueue(() => DavulKlip()); yedek("silme", () => SilmeKlip()); yedek("govde", () => GovdeKlip()); yedek("gicirti", () => GicirtiKlip()); artSira.Enqueue(() => AkisKlip()); artSira.Enqueue(() => AkisSonduKlip()); artSira.Enqueue(() => GorevKlip()); artSira.Enqueue(() => OkudunKlip()); artSira.Enqueue(() => GurultuKlip(.25f, "lowpass", 300, .08f));
            foreach (var d in PlayerView.DANSLAR) { string dd = d; artSira.Enqueue(() => DansIsit(dd)); }
        }
        static readonly int[] SAYI_ARPEJ = { 0, 4, 7, 12 };
        // Dans() ile aynı parametreler; çalmadan yalnız klipleri kurar (anahtarlar aynı olduğu için Dans() önbellekten çalar).
        void DansIsit(string id)
        {
            switch (id)
            {
                case "robot": TonKlip(880, .06f, "square", .03f); TonKlip(660, .08f, "square", .03f, .12f); break;
                case "tavuk": TonKlip(620, .05f, "square", .028f); TonKlip(820, .04f, "square", .026f, .07f); TonKlip(560, .07f, "square", .028f, .14f); break;
                case "twist": TonKlip(523, .12f, "triangle", .05f); TonKlip(659, .16f, "triangle", .05f, .18f); break;
                case "dalga": ArpejKlip(523, new[] { 0, 4, 7, 12 }, .12f, .04f, .06f); GurultuKlip(.3f, "bandpass", 2500, .03f, 1, .05f); break;
                case "helikopter": GurultuKlip(.06f, "lowpass", 320, .07f); GurultuKlip(.06f, "lowpass", 320, .07f, 1, .11f); GurultuKlip(.06f, "lowpass", 320, .07f, 1, .22f); break;
                case "gitar": ArpejKlip(196, new[] { 0, 7, 12, 16, 19 }, .4f, .035f, .025f); break;
                case "fiskiye": GurultuKlip(.03f, "highpass", 4000, .04f); GurultuKlip(.03f, "highpass", 4000, .04f, 1, .17f); GurultuKlip(.03f, "highpass", 4000, .04f, 1, .34f); break;
                case "ucak": TonKlip(392, .3f, "triangle", .04f); TonKlip(523, .3f, "triangle", .04f, .15f); break;
                case "yildiz": ArpejKlip(784, new[] { 0, 7, 12 }, .07f, .04f, .05f); break;
                case "aglak": TonKlip(440, .14f, "triangle", .045f); TonKlip(349, .2f, "triangle", .045f, .16f); break;
                case "kulak": TonKlip(523, .07f, "triangle", .04f); TonKlip(784, .1f, "triangle", .04f, .09f); break;
                case "toz": GurultuKlip(.05f, "highpass", 3000, .035f); GurultuKlip(.05f, "highpass", 3000, .035f, 1, .14f); break;
                case "esne": TonKlip(392, .25f, "triangle", .04f); TonKlip(294, .35f, "triangle", .04f, .2f); break;
                case "kivir": TonKlip(523, .06f, "triangle", .04f); TonKlip(659, .06f, "triangle", .04f, .1f); TonKlip(784, .08f, "triangle", .04f, .2f); break;
                case "disko": TonKlip(440, .07f, "square", .028f); TonKlip(880, .09f, "square", .028f, .14f); break;
                case "nanik": TonKlip(784, .08f, "triangle", .045f); TonKlip(659, .08f, "triangle", .045f, .1f); TonKlip(784, .08f, "triangle", .045f, .2f); TonKlip(587, .14f, "triangle", .045f, .3f); break;
                case "gelgel": TonKlip(392, .07f, "triangle", .04f); TonKlip(523, .1f, "triangle", .04f, .1f); break;
                case "opucuk": GurultuKlip(.04f, "highpass", 4000, .04f); TonKlip(1175, .08f, "sine", .04f, .06f); break;
                case "cikcik": GurultuKlip(.025f, "highpass", 2500, .04f); GurultuKlip(.025f, "highpass", 2500, .04f, 1, .16f); break;
                case "can_salla": TonKlip(1568, .09f, "sine", .035f); TonKlip(2093, .09f, "sine", .03f, .09f); TonKlip(1568, .12f, "sine", .035f, .18f); GurultuKlip(.04f, "highpass", 6000, .015f, 1, .09f); break;
                case "kar_topu": GurultuKlip(.12f, "bandpass", 900, .04f); GurultuKlip(.06f, "lowpass", 500, .05f, 1, .3f); break;
                case "fisek": ArpejKlip(784, new[] { 0, 4, 7, 12, 16 }, .05f, .025f, .04f); GurultuKlip(.2f, "lowpass", 600, .07f, 1, .3f); GurultuKlip(.25f, "highpass", 5000, .022f, 1, .36f); break;
            }
        }
        // derinSakin (2026-11-12): perde kapalı ya da menü durağan. Ek sıra (ralli notaları, sayı/maç sonu sesleri) yalnız orada işlenir,
        // karede dört: önceden "sakin" anlarda karede bir taneydi ve sakin anlar sayı arasını (sevinç + sayı yazısı) da kapsıyordu;
        // sentez tam o karelere biniyordu. Maç perdesi en az .6 sn kapalı kaldığı için sıra ilk perdede biter.
        public System.Func<bool> derinSakin;
        void IsitIsle()
        {
            if (sakin != null && !sakin()) return;
            if (isitSira.Count == 0)
            {
                if (artSira.Count > 0 && derinSakin != null && derinSakin())
                    for (int i = 0; i < 4 && artSira.Count > 0; i++) { var g = artSira.Dequeue(); var olK = System.Diagnostics.Stopwatch.StartNew(); try { g(); } catch (System.Exception) { } OlcEkle("art", (float)olK.Elapsed.TotalMilliseconds); }
                return;
            }
            for (int i = 0; i < 2 && isitSira.Count > 0; i++) { var f = isitSira.Dequeue(); var olK = System.Diagnostics.Stopwatch.StartNew(); try { f(); } catch (System.Exception) { } OlcEkle("isit", (float)olK.Elapsed.TotalMilliseconds); if (olK.Elapsed.TotalMilliseconds > 60) Olc["olAd." + f.Method.Name + ".kare" + Time.frameCount] = (float)olK.Elapsed.TotalMilliseconds; }
        }
        // İnceleme 2026-11-16 12:05 #2: rövanşta tel/raket aynıysa 52 işin hepsi önbellekten dönüyordu ama sıra karede ikişer
        // işlendiği için perde ~26 kare (60 Hz'de ~0,43 sn) boşuna kapalı kalıyordu. Önbellekte olan sıraya girmez; ilk maç ve
        // tel değişimi bugünkü gibi. Anahtar tek fonksiyondan (Vurus da aynısını kullanır), ikisi ayrışamaz.
        void Sira(string type, string q, bool slice, bool super_, bool serve, bool op)
        {
            if (VurusKayit(type, q, serve) != null || vses.ContainsKey(VurusAnahtar(type, q, slice, super_, serve, op))) return;
            isitSira.Enqueue(() => Vurus(type, q, slice, super_, serve, op));
        }
        static string VurusAnahtar(string type, string q, bool slice, bool super_, bool serve, bool op)
        {
            var GS = Ayar.GS; bool jump = type == "jump"; type = Tur(type);
            return type + q + slice + super_ + serve + op + jump + GS.ton.ToString("0.000") + GS.kafa.ToString("0.000");
        }
        static string Tur(string type) { return type == "jump" || type == "kill" ? "smash" : type == "lift" ? "clear" : type == "block" ? "drop" : type == "push" ? "drive" : HITMIX.ContainsKey(type ?? "") ? type : "clear"; }
        AudioClip Vurus(string type, string q, bool slice, bool super_, bool serve, bool op)
        {
            // sıçrayarak smaç smaç karışımını kullanır ama kuyruğu dolu (Dolu): önbellek anahtarına girer
            string k = VurusAnahtar(type, q, slice, super_, serve, op);
            var GS = Ayar.GS; bool jump = type == "jump"; type = Tur(type); bool dolu = super_ || jump;
            AudioClip[] v; if (!vses.TryGetValue(k, out v))
            {
                v = new AudioClip[2];
                for (int j = 0; j < 2; j++) { var s = new Synth(dolu ? .65f : .45f, seed++); VurusCal(s, type, q, slice, super_, serve, GS.ton, GS.kafa, jump); v[j] = op ? s.Clip("vurus_op", .5f, .03f, 3000) : s.Clip("vurus"); }
                vses[k] = v;
            }
            return v[rnd.Next(2)];
        }
        // 2026-11-21 (yasin: "benim daha önce eklediğim gerçekçi sesleri ekle"): 5 Kasım kaydından kesilen vuruşlar Resources/ses/vurus_*
        // olarak girdi (smaç ×3, clear, drive, drop ×2, servis, slice); Hit önce kaydı çalar (Kayit: ad, sonra ad_1…_8), yoksa bu sentez.
        // Düzey: smaç tepe −6 dBFS, clear/drive −8, slice −11, servis −12, drop −14 (sentezin tür sıralaması). Net ve blok Tur ile
        // drop/clear kaydına düşer.
        // 2026-11-05 ses turu (yasin: "tatminkar ve gerçeğe yakın"): yasin'in örnek kayıtları yalnız ölçü olarak kullanıldı
        // (lisansı belirsiz, oyuna girmez). Kayıtlarda enerjinin çoğu 0,5–2 kHz'te ve 0,2–0,5 sn kuyruk var; eski sentez
        // 80 ms, tiz gürültü ağırlıklıydı. Eklenenler: tel yatağının alt modu (≈780 Hz) ve çerçeve gövdesi (1,1 kHz),
        // beşinci tel kısmisi, smaçta kuru "pat", salon kuyruğu; sıçrayarak/süper smaçta dolu gövde (175 Hz) ve takip
        // savruluşu. Tür/isabet/slice çarpanları ve rakip süzgeci aynı kural.
        void VurusCal(Synth A, string type, string q, bool slice, bool super_, bool serve, float ton, float kafa, bool jump)
        {
          var T = HITMIX[type]; bool dolu = super_ || jump;
          float a = T.a * (super_ ? 1.3f : 1) * (serve ? .55f : 1), str = T.str, frm = T.frm, crk = T.crk, ring = T.ring, hiss = T.hiss, pat = T.pat;
          if (q == "poor") { str *= .22f; frm *= 2.2f; crk *= .3f; ring *= .4f; pat *= .4f; } else if (q == "perfect") { str *= 1.15f; frm *= .6f; crk *= 1.15f; pat *= 1.15f; }
          if (slice) { str *= .55f; crk *= .25f; frm *= .7f; pat *= .4f; }
          float bus = a * 1.2f, f0 = 1480 * ton * (1 + A.R() * .025f); float[] m = { 1, 1.63f, 2.41f, 3.3f, 4.37f }, g = { .2f, .13f, .1f, .07f, .045f };
          // tel yatağı: beş kısmi, tiz kısmiler eskisinden güçlü (parlak "ping")
          for (int i = 0; i < 5; i++) A.Decay(0, f0 * m[i], "sine", g[i] * str * bus, (.11f - i * .017f) * ring / ton, 1.045f);
          // ani çatlama: çok kısa highpass gürültü (tel yatağının topa çarpışı) + bandpass "pat" (smaçın kuru şaklaması)
          A.Burst(0, .003f, "bandpass", 4600 * ton, .5f * str * bus, .8f, 2);
          // tel yatağının alt modu (≈780 Hz) ve çerçeve gövdesi: gerçek raket sesinin enerjisi 0,5–2 kHz'te
          A.Decay(0, 780 * Mathf.Sqrt(ton) * kafa, "sine", .3f * str * bus * (type == "drop" ? .35f : 1), .05f * ring / ton + .02f, 1.06f);
          A.Burst(0, .012f, "bandpass", 1100 * kafa, .5f * bus * (.4f + .6f * frm), 1.2f, 3);
          if (crk > 0) A.Burst(0, .012f, "bandpass", 4300 * Mathf.Sqrt(ton), .55f * crk * bus, 1.1f, 4);
          if (pat > 0) A.Burst(0, .009f, "bandpass", 2900 * Mathf.Sqrt(ton), .7f * pat * bus, 1.6f, 3);
          // kafa/çerçeve
          A.Decay(0, 235 * kafa, "triangle", .16f * frm * bus, .04f, 1.15f); A.Burst(0, .025f, "lowpass", 380 * kafa, .25f * frm * bus, .8f, 3);
          if (q == "poor") A.Decay(0, 640 * kafa, "square", .1f * bus, .06f, 1.1f);
          // mantar tık + tüy hışırtısı
          A.Burst(.001f, .006f, "bandpass", 1500, .18f * bus, 2, 2);
          if (hiss > 0) A.Burst(.003f, .03f, "bandpass", 6800, .05f * hiss * bus, .7f, 2);
          if (dolu)
          {
            // sıçrayarak / süper smaç: dolu gövde (180 Hz) + takip savruluşu (raket havayı yarar, 3 kHz → 1,1 kHz iner)
            A.Decay(0, 175 * kafa, "sine", .1f * bus, .09f, 1.3f);
            A.NoiseSweep(.012f, .26f, 3200, 1000, 1.4f, .1f * bus, true, u => Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Min(1, u * 1.3f)), 1.5f));
          }
          if (slice)
          {
            A.NoiseSweep(0, .07f, 2200 * ton, 5200 * ton, 3, .2f * bus, true, u => Mathf.Sin(Mathf.PI * u));
            for (int k = 0; k < 4; k++) A.Burst(.08f + k * .028f, .014f, "bandpass", 4800, (.05f - k * .01f) * bus, 1, 2);
          }
          // salon: smaçta kısa ve kuru, sıçramada uzun ve dolu
          A.Salon(T.wet * (dolu ? 1.5f : 1), T.rt * (dolu ? 1.7f : 1), .35f);
        }

        AudioClip Bir(string k, System.Action<Synth> f, float sec)
        {
            AudioClip c; if (cache.TryGetValue(k, out c)) return c; var s = new Synth(sec, seed++); f(s); c = s.Clip(k); cache[k] = c; return c;
        }
        void Ton(float f, float d, string type, float v, float delay = 0) { src.PlayOneShot(TonKlip(f, d, type, v, delay)); }
        AudioClip TonKlip(float f, float d, string type, float v, float delay = 0) { return Bir("t" + f + d + type + v + delay, s => s.Tone(delay, f, d, type, v), d + delay + .05f); }
        void Gurultu(float d, string type, float f, float v, float q = 1, float delay = 0) { src.PlayOneShot(GurultuKlip(d, type, f, v, q, delay)); }
        AudioClip GurultuKlip(float d, string type, float f, float v, float q = 1, float delay = 0) { return Bir("n" + d + type + f + v + q + delay, s => s.Burst(delay, d, type, f, v, q, 4), d + delay + .05f); }
        void Arpej(float f0, int[] semi, float d, float v, float ara) { src.PlayOneShot(ArpejKlip(f0, semi, d, v, ara)); }
        AudioClip ArpejKlip(float f0, int[] semi, float d, float v, float ara) { return Bir("a" + f0 + string.Join(",", semi) + d + v + ara, s => { for (int i = 0; i < semi.Length; i++) s.Tone(i * ara, f0 * Mathf.Pow(2, semi[i] / 12f), d, "triangle", v); }, semi.Length * ara + d + .05f); }

        // ---- olaylar (HTML çağrı yerleri) ----
        // hiz: topun çıkış hızı (m/s; 0 = bilinmiyor, eski düzey). Güç katsayısı p: 12 m/s drop ≈ 0, 60 m/s smaç = 1.
        // Konum panı (inceleme 2026-11-11, fikir 20:05 #6): vuruş, file ve top düşüşü ekrandaki yatay konumdan hafifçe sağa/sola
        // kayar; kulaklıkta topun hangi köşeye gittiği sesle de duyulur. Sınır ±PAN_AZAMI: hoparlörde fark edilmez, rahatsız etmez.
        // 3B ses (spatialBlend) yerine pan: kamera her ekranda yeniden çözülüyor, mesafe zayıflaması rakip vuruşunu boğardı.
        // Oyun her olaydan önce yazar (GameRoot.OnEvent); menü sesleri src'de, panlanmaz. Mono ses (iOS Erişilebilirlik) sistemce birleşir.
        public const float PAN_AZAMI = .35f;
        public float pan;
        public void Hit(string type, string q, bool slice, bool super_, bool serve, bool mine, int rally, bool flow, float hiz = 0)
        {
            float p = hiz > 0 ? Mathf.Clamp01((hiz - 12) / 48f) : .5f, kaz = .8f + .35f * p, perde = 1.03f - .06f * p + (float)(rnd.NextDouble() - .5) * .02f;
            // Ses eşlemesi (yasin 2026-11-21: "sesler karışmış, hangi ses hangi durumda netleştirelim"): kayıt vuruş TÜRÜNE göre seçilir;
            // kesik vuruş kendi türünün kaydını çalar. Sıyırma (poor) bütün türlerde kendi tok kaydını çalar, tam isabet bir tık parlak ve dolu.
            var kv = VurusKayit(type, q, serve);
            if (kv != null)
            {
                if (q == "perfect") { kaz *= 1.08f; perde *= 1.012f; } else if (q == "poor" && Tur(type) == "drop") kaz *= .7f;   // yumuşak vuruşun sıyırması da yumuşak
                kaz = Mathf.Min(kaz, 1.2f); var c = Sec(kv);   // 1,2: en gür klip (−3 dBFS) ve altındaki gövde birlikte taşmasın
                if (mine) VurusCal(c, kaz, perde * TelPerde()); else { opSrc.pitch = perde; opSrc.panStereo = pan; opSrc.PlayOneShot(c, .5f * kaz); }
            }
            else if (mine) VurusCal(Vurus(type, q, slice, super_, serve, false), kaz, perde);
            else { var k = Kaynak(); k.pitch = perde; k.panStereo = pan; k.PlayOneShot(Vurus(type, q, slice, super_, serve, true), kaz); }
            if (mine && !serve && (type == "smash" || type == "jump" || type == "kill")) Govde(.5f + .5f * p * (super_ ? 1.3f : 1));
            // Gerçek kayıt çalınca vuruş anında yalnız raket sesi (+ smaçta gövde) duyulur. Ralli notası, 6. vuruştan sonraki
            // davul, smaç düdüğü ve 5'te bir ton gerçek raket sesinin üstüne binip "karışık" duyuluyordu (yasin 2026-11-21).
            // Kaydı olmayan (sentez) yolda bu katmanlar eskisi gibi çalar.
            if (kv != null) return;
            RallyNote(rally - 1, mine, mine && flow);
            if (rally >= 6) Kick(.12f + Mathf.Min(.12f, rally * .008f));
            if (Tur(type) == "smash" && (type == "smash" || type == "jump")) Whistle();
            if (rally > 2 && rally % 5 == 0) Ton(523 * Mathf.Pow(2, Mathf.Min(rally, 30) / 24f), .2f, "triangle", .07f);
        }
        // Vuruşun kaydı: servis ve sıyırma kendi kümesinden, sıçrayarak smaç kendi kümesinden (yoksa smaç), gerisi türün kümesinden.
        AudioClip[] VurusKayit(string type, string q, bool serve)
        {
            string t = Tur(type), ad = serve ? "vurus_servis" : t == "clear" ? "vurus_clear" : t == "drive" ? "vurus_drive" : t == "drop" ? "vurus_drop" : "vurus_smash";
            return (!serve && q == "poor" ? Kayit("vurus_siyrik") : null) ?? (!serve && type == "jump" ? Kayit("vurus_jump") : null) ?? Kayit(ad);
        }
        // Tel gerginliği kayıtta da perdedir: 18 lbs −1,8, 26 lbs 0, 32 lbs +1 yarım ses (ton = √(T/26)). Üs .55: gerçek kaydın gövdesi
        // bozulmadan duyulan en geniş aralık.
        static float TelPerde() { return Mathf.Clamp(Mathf.Pow(Ayar.GS.ton, .55f), .88f, 1.08f); }
        AudioSource Kaynak() { var k = vurusSrc[vurusSira]; vurusSira = (vurusSira + 1) % vurusSrc.Length; return k; }
        void VurusCal(AudioClip c, float kaz, float perde) { var k = Kaynak(); k.pitch = perde; k.panStereo = pan; k.PlayOneShot(c, kaz); }
        // Gövde darbesi: alçak sinüs süpürmesi, iki düzeyde önbellekte (kazanç oynatmada).
        void Govde(float v) { if (Kayitli("govde", v)) return; src.PlayOneShot(GovdeKlip(), Mathf.Min(1.3f, v)); }
        AudioClip GovdeKlip() { return Bir("govde", s => s.Sweep(0, .09f, "sine", t => 80 * Mathf.Pow(45f / 80, Mathf.Min(1, t / .07f)), t => .32f * (t < .002f ? t / .002f : Mathf.Pow(.0005f, Mathf.Min(1, (t - .002f) / .08f)))), .1f); }
        // Seyirci "ooo": geniş formant (380 → 620 Hz), 0,9 sn kabarıp söner. 2026-11-19'dan beri rallide çağrılmıyor (aşağıda CrowdStart notu).
        void Ooo(float k) { if (Kayitli("ooo", .5f + .5f * k, trb)) return; trb.PlayOneShot(Bir("ooo", s => { s.NoiseSweep(0, .9f, 380, 620, 1.6f, .09f, false, u => Mathf.Sin(Mathf.PI * Mathf.Min(1, u * 1.3f)) * (1 - u * .4f)); s.NoiseSweep(0, .9f, 900, 1150, 2.2f, .035f, false, u => Mathf.Sin(Mathf.PI * Mathf.Min(1, u * 1.3f))); }, .95f), .5f + .5f * k); }
        // Alkış: rastgele zamanlı el çırpışları (her biri 4–7 ms gürültü, bandpass 900–2600 Hz), yoğunluk başta yüksek, sonda
        // seyrek. Ralli uzunluğuna göre iki boy (kısa 1,4 sn, uzun 2,4 sn); her boy iki çekimle önbellekte.
        // Art arda sayı (GameRoot.SeriSay): uzun ralli alkışıyla aynı örnek, 5+ seride uzun boy.
        public void SeriAlkis(bool uzun) { Alkis(uzun); }
        // Ayarlar › Seyirci örneği (2026-11-22 inceleme, fikir 17:06 #3): seçilen düzeyde tek kısa alkış. Düzey Update'i beklemeden
        // yazılır (Kapalı → Az ilk karede sessiz kalmasın). Kayıt yoksa yalnız menüde ısıtılmış sentez çalar; ısınmadıysa susar
        // ki dokunuşta 1,4 sn'lik klip sentezlenmesin (takılma kuralı).
        public void SeyirciOrnek()
        {
            if (!Ayar.ses || Ayar.seyirci <= 0) return;
            trb.volume = Ayar.SeyirciK;
            if (Kayitli("alkis", 1, trb)) return;
            AudioClip c; if (cache.TryGetValue("alkis" + false + rnd.Next(2), out c)) trb.PlayOneShot(c, .9f);
        }
        void Alkis(bool uzun)
        {
            if (Kayitli(uzun ? "alkis_uzun" : "alkis", 1, trb)) return;
            trb.PlayOneShot(AlkisKlip(uzun, rnd.Next(2)), .9f);
        }
        AudioClip AlkisKlip(bool uzun, int cek)
        {
            float sure = uzun ? 2.4f : 1.4f;
            return Bir("alkis" + uzun + cek, s =>
            {
                var r = new System.Random(uzun ? 41 + cek : 17 + cek); int n = uzun ? 260 : 130;
                for (int i = 0; i < n; i++)
                {
                    float u = (float)Mathf.Pow((float)r.NextDouble(), 1.7f), t = u * sure;
                    s.Burst(t, .004f + (float)r.NextDouble() * .003f, "bandpass", 900 + (float)r.NextDouble() * 1700, (.05f + (float)r.NextDouble() * .05f) * (1 - u * .6f), 1.2f, 2);
                }
            }, sure + .1f);
        }
        // Ekipman ekranında rakete/tele dokununca o takımın smaç sesi (HTML racketHit({type:'smash',q:'perfect'})).
        public void Deneme()
        {
            var kv = VurusKayit("smash", "perfect", false); if (kv != null) { pan = 0; if (Izle != null) Izle("deneme"); VurusCal(Sec(kv), 1.1f, TelPerde()); return; }   // gerginliğin farkı burada da maçtaki kayıttan duyulur
            DenemeSentez();
        }
        void DenemeSentez() { if (Izle != null) Izle("deneme"); src.PlayOneShot(Vurus("smash", "perfect", false, false, false, false)); }
        void RallyNote(int n, bool mine, bool harm) { src.PlayOneShot(RallyKlip(n, mine, harm)); }
        AudioClip RallyKlip(int n, bool mine, bool harm)
        {
            int i = Mathf.Min(Mathf.Max(0, n), 14), semi = i / 5 * 12 + PENTA[i % 5]; float f = (mine ? 392 : 196) * Mathf.Pow(2, semi / 12f);
            return Bir("r" + f + mine + harm, s => { s.Tone(0, f, .32f, "triangle", mine ? .05f : .03f); s.Tone(.01f, f * 2, .18f, "sine", mine ? .02f : .01f); if (harm) { s.Tone(.04f, f * 1.5f, .4f, "sine", .03f); s.Tone(.08f, f * 2.52f, .3f, "sine", .015f); } }, .5f);
        }
        // Tek klip (İnceleme turu 2026-11-10 17:08 #4): eskiden her güç değeri ayrı klipti ("k" + v), ralli 6–15 arası her vuruş
        // yeni bir tampon sentezliyordu. Klip en güçlü değerde (.24) bir kez kurulur, güç PlayOneShot kazancıyla verilir; zarf
        // .0001 tabanına üstel indiği için .12–.24 arasında eğri farkı duyulmaz.
        const float KICK_V = .24f;
        AudioClip KickKlip() { return Bir("k", s => s.Sweep(0, .25f, "sine", t => 130 * Mathf.Pow(42f / 130, Mathf.Min(1, t / .14f)), t => KICK_V * Mathf.Pow(.0001f / KICK_V, Mathf.Min(1, t / .22f))), .26f); }
        void Kick(float v) { src.PlayOneShot(KickKlip(), Mathf.Clamp01(v / KICK_V)); }
        void Whistle() { if (Kayitli("duduk", .6f)) return; src.PlayOneShot(Bir("duduk", s => s.Sweep(0, .52f, "sine", t => 2600 * Mathf.Pow(700f / 2600, Mathf.Min(1, t / .45f)), t => .025f * Mathf.Pow(.004f, Mathf.Min(1, t / .5f))), .53f)); }
        public void Squeak() { if (Kayitli("gicirti")) return; src.PlayOneShot(GicirtiKlip()); }
        AudioClip GicirtiKlip() { return Bir("gicirti", s => s.Sweep(0, .13f, "sine", t => t < .06f ? Mathf.Lerp(2300, 3400, t / .06f) : Mathf.Lerp(3400, 2800, Mathf.Min(1, (t - .06f) / .04f)), t => .025f * Mathf.Pow(.004f, Mathf.Min(1, t / .12f))), .14f); }
        // Yer (2026-11-05): eski 50 ms boğuk gürültü yerine mantarın tıkırtısı + gövde, tüy topun sekip ikinci/üçüncü
        // küçük vuruşu (125 ve 220 ms) ve tüylerin yere yatma hışırtısı; kayıttaki gibi enerji 0,5–1 kHz'te.
        public void Floor(bool big) { yerSrc.panStereo = pan; if (Kayitli(big ? "yer_sert" : "yer", 1, yerSrc)) { if (big) Govde(.7f); return; } yerSrc.PlayOneShot(YerKlip(big), big ? .8f : .6f); if (big) Kick(.18f); }
        AudioClip YerKlip(bool big) { return Bir(big ? "yer_s" : "yer_y", sy => YerCal(sy, big), .5f); }
        static void YerCal(Synth A, bool big)
        {
          float k = big ? 1.5f : 1;
          // ilk temas: mantarın tıkırtısı (3 kHz) + hafif gövde; tüy top seker, ikinci küçük vuruş, sonra tüyler üstüne yatar
          float[] t = { 0, .125f, .22f }, v = { 1, .33f, .12f };
          for (int i = 0; i < 3; i++)
          {
            A.Burst(t[i], .003f, "bandpass", 2800 * (1 + i * .06f), .25f * v[i] * k, 1.4f, 2);
            A.Burst(t[i], .014f, "bandpass", 720 * (1 + i * .05f), .9f * v[i] * k, 1.5f, 3);
            A.Decay(t[i], 610 * (1 + i * .08f), "sine", .14f * v[i] * k, .03f);
            A.Burst(t[i], .025f, "lowpass", 600, .1f * v[i] * k, .8f, 3);
          }
          A.NoiseSweep(.12f, .1f, 4800, 7000, 1.6f, .025f * k, true, u => Mathf.Sin(Mathf.PI * u));
          A.Salon(.4f, .45f, .4f);
        }
        // file: k 0 drop … 1 smaç; smaçta ağ "puf" diye yutar, dropta yalnız hışırtı; bant kordon tınlar
        public void Net(float k, bool tape)
        {
            yerSrc.panStereo = pan; if (Kayitli(tape ? "file_bant" : "file", .5f + .5f * k, yerSrc)) return;
            yerSrc.PlayOneShot(Bir("file" + k.ToString("0.0") + tape, s =>
            {
                s.Burst(0, .05f + .1f * k, "lowpass", 260 + 240 * k, .05f + .22f * k, 1, 4); s.Burst(0, .08f, "bandpass", 1400, .03f + .05f * k, 2, 4);
                int n = 2 + Mathf.RoundToInt(3 * k); for (int i = 0; i < n; i++) s.Burst(i * .045f, .04f, "bandpass", 900 + i * 300, .04f + .06f * k, 3, 4);
                if (tape) s.Tone(0, 1500, .09f, "triangle", .06f);
            }, .5f));
        }
        public void Bant() { if (Kayitli("bant")) return; Ton(1900, .05f, "triangle", .05f); }
        public void Hawk(bool icerde)
        {
            if (Kayitli(icerde ? "hawk_ici" : "hawk_disari")) { Gasp(.07f, .38f); return; }
            src.PlayOneShot(DavulKlip()); src.PlayOneShot(HawkKlip(icerde)); Gasp(.07f, .38f);
        }
        AudioClip DavulKlip() { return Bir("davul", s => { for (int k = 0; k < 9; k++) s.Burst(k * .038f, .03f, "bandpass", 300, .06f + k * .008f, 1.5f, 4); }, .4f); }
        AudioClip HawkKlip(bool icerde) { return NotaKlip(icerde ? 880 : 330, .3f, "triangle", .07f, .38f); }
        public void Gasp(float v, float delay = 0)
        {
            if (Kayit("ic_cekis") != null) { if (delay > 0) StartCoroutine(NefesSonra(v, delay)); else Kayitli("ic_cekis", v / .09f, trb); return; }
            trb.PlayOneShot(GaspKlip(v, delay));
        }
        System.Collections.IEnumerator NefesSonra(float v, float sn) { float t = Time.unscaledTime + sn; while (Time.unscaledTime < t) yield return null; Kayitli("ic_cekis", v / .09f, trb); }
        AudioClip GaspKlip(float v, float delay) { return Bir("ic" + v + delay, s => s.NoiseSweep(delay, .8f, 380, 900, 2, v, false, u => u < .1875f ? u / .1875f : Mathf.Pow(.0001f, (u - .1875f) / .8125f)), delay + .85f); }
        public void Cheer(float v)
        {
            if (Kayitli("cosku", v / .18f, trb)) return;
            trb.PlayOneShot(CheerKlip(v));
        }
        AudioClip CheerKlip(float v) { return Bir("cosku" + v, s => { var b = new Synth.Biquad("bandpass", 1200, .6f); int n = (int)(Synth.SR * 1.2f); for (int i = 0; i < n; i++) s.buf[i] += b.Run(s.R() * Mathf.Sin(Mathf.PI * i / n) * (.6f + .4f * Mathf.Sin(i / 900f))) * v; }, 1.25f); }
        // ralli: sayının vuruş sayısı (0 = bilinmiyor). Uzun ralliyi seyirci alkışlar (kimin aldığından bağımsız; rakibin
        // sayısında kısa alkış, benim sayımda sevinçle birlikte).
        public void Point(bool mine, bool smacSayisi, int ralli = 0)
        {
            // Maç sayısı rallisi bitti (bayrak SalonCanli'nin bir sonraki karesinde değişir): susan salon kazanana göre patlar ya da
            // nefesini tutar. Gerilim sessizlikten, ödül patlamadan (2026-11-11 inceleme #1).
            if (macSayisi) { if (mine) Cheer(.24f); else Gasp(.08f); }
            // 2026-12-17 uzun ralli (> 10 vuruş, Core/Mola): seyirci yalnız sayıda uzun alkışlar; ralli içinde ses yükselmez.
            if (ralli >= 10) Alkis(ralli > BirdieSmash.Core.Match.UZUN_RALLI);
            if (mine && Kayitli("sayi_ben")) { if (smacSayisi) Gasp(.09f); return; }
            if (!mine && Kayitli("sayi_rakip")) return;
            if (mine) { if (ralli < 10) Cheer(.14f); src.PlayOneShot(NotalarKlip(523, SAYI_ARPEJ, .18f, .08f, .07f)); if (smacSayisi) Gasp(.09f); }
            else src.PlayOneShot(KayipKlip());
        }
        // İmza vuruşu hazırlığı (2026-10-26, Core/Imza): kare + üçgen iki ton, perde imzaya göre (ses de imzayı tanıtır,
        // yalnız ışığa güvenilmez); okunan imza: kısa yükselen arpej (görev arpejinden bir oktav yukarıda başlar).
        static float ImzaHz(string id) { return id == "yildirim" ? 440 : id == "duvarblok" ? 330 : id == "tuldrop" ? 587 : id == "mermi" ? 392 : 494; }
        public void Imza(string id) { float f = ImzaHz(id); NotaCal(f, .14f, "square", .035f); NotaCal(f * 1.5f, .2f, "triangle", .05f, .1f); }
        public void Okudun() { src.PlayOneShot(OkudunKlip()); } AudioClip OkudunKlip() { return NotalarKlip(784, new[] { 0, 4, 7, 12 }, .12f, .05f, .05f); }
        public void Aldat() { NotaCal(740, .1f, "triangle", .06f); NotaCal(988, .12f, "triangle", .06f, .08f); }
        public void Split() { NotaCal(1200, .04f, "square", .03f); }
        public void Perfect(int pstreak) { src.PlayOneShot(PerfectKlip(pstreak)); }
        AudioClip PerfectKlip(int pstreak) { return NotaKlip(660 * Mathf.Pow(2, Mathf.Min(Mathf.Max(0, pstreak), 12) / 12f), .12f, "sine", .06f, .02f); }
        public void Akis() { src.PlayOneShot(AkisKlip()); } AudioClip AkisKlip() { return NotalarKlip(523, new[] { 0, 2, 4, 7, 9, 12 }, .25f, .05f, .06f); }
        // Sonsuz ralli (2026-11-06 Ar-Ge 22:03 #2): rekoru geçtiğin an yükselen iki nota; kademe atlayınca kısa yükselen tık.
        public void Rekor() { NotaCal(880, .1f, "triangle", .05f); NotaCal(1320, .18f, "triangle", .055f, .08f); }
        public void Hizlandi() { NotaCal(990, .04f, "square", .025f); NotaCal(1320, .05f, "square", .025f, .05f); }
        public void AkisSondu() { src.PlayOneShot(AkisSonduKlip()); } AudioClip AkisSonduKlip() { return NotalarKlip(784, new[] { 0, -5 }, .16f, .028f, .09f); }   // Akış arpejinin tersi, kısık: ceza değil, "söndü" (2026-11-06)
        public void Gorev() { src.PlayOneShot(GorevKlip()); } AudioClip GorevKlip() { return NotalarKlip(660, new[] { 0, 4, 7, 12, 16 }, .18f, .05f, .07f); }
        public void OgrTamam() { src.PlayOneShot(NotalarKlip(660, new[] { 0, 4, 7 }, .14f, .05f, .06f)); }
        public void Yukselt() { if (UiYeni("al") != null) { UiSes("al"); return; } if (Izle != null) Izle("al"); Arpej(523, new[] { 0, 4, 7, 12 }, .14f, .05f, .06f); }
        // Tekrar kurgusu (2026-12-22): silme geçişinin hışırtısı ve temasın yavaşlatılmış (kalın) vuruş sesi. Vuruş aynı kayıttan çalar.
        public void TekrarGecis() { if (Kayitli("silme")) return; src.PlayOneShot(SilmeKlip()); } AudioClip SilmeKlip() { return Bir("silme", s => s.NoiseSweep(0, .34f, 500, 2600, 1.1f, .11f, true, u => Mathf.Sin(Mathf.PI * u)), .36f); }
        public void TekrarVurus(string type)
        {
            var kv = VurusKayit(type ?? "clear", "good", false);
            VurusCal(kv != null ? Sec(kv) : Vurus(type ?? "clear", "good", false, false, false, false), .75f, .62f);
        }
        public void Tik(float f = 880) { if (Izle != null) Izle("ton"); Ton(f, .05f, "triangle", .04f); }
        public void MenuTik(float f) { if (!DokunusCaldi) Tik(f); }   // sayfa açılışındaki kutlama tıkı: dokunuşun kendi sesi varsa susar
        // 2026-11-22 (yasin: "tüm butonlarda tatmin edici ses olmalı"; ses tasarımcısı ajanının tarifi): menü dokunuşları türüne göre
        // sentezlenir, bir kez üretilip önbellekte durur (Bir). Tek 50 ms'lik bip her düğmede aynıydı ve telefon hoparlöründe incecikti.
        // pop = varsayılan düğme/kart, bas = ekranın tek birincil düğmesi (gövdeli "tok" + parlak kuyruk), sec = çip/segment, sekme = alt
        // sekme, geri = geri/kapat (alçalan iki nota), kilit = kilitli öğe (tok, perdesiz; hata vızıltısı değil), kaydir = kart oturması,
        // odul = satın alma/ödül (üç nota). pop ve sec ±%3 perde: art arda dokunuş robot gibi tekrarlamasın. Düzey oyun içi vuruşların
        // altında (en yüksek tepe bas .14; Tik .04 idi). Sessiz ayarı AudioListener'dan (GameRoot), ayrı kontrol gerekmez.
        AudioSource uiSrc;
        public static readonly string[] UI_TURLER = { "pop", "bas", "sec", "sekme", "geri", "kilit", "kaydir", "odul", "ac", "kapa", "al" };   // 22 Aralık: ac/kapa = anahtar, al = satın alma (Yukselt)
        // Düğme sesi paketi (2026-11-22, yasin: "tuşlar sesli olmalı, ses modunda o sesi de özel seçmek istiyorum"). Ayarlar >
        // "Düğme sesi" satırı Ayar.dugmeSes'i döndürür, her dokunuşta seçilen paketin bas sesi önizlenir. 0 Tüy = ilk tarif (aşağıda),
        // diğerleri aynı sekiz türü tek bir tını ailesiyle çalar (tür perdeyi ve nota sayısını belirler, paket tınıyı). Kayıt yok,
        // hepsi sentez (CC0 kuralı); seçili paket açılışta ısıtılır, diğerleri ilk önizlemede bir kez üretilir. "Kapalı" yalnız menü
        // düğmelerini susturur; oyun sesleri ve ödül anları Ses anahtarına bağlı kalır. iOS sessiz anahtarı açıkken Apple HIG gereği
        // efektler zaten çalmaz (ambient oturum); düğmeyi zorla çaldırmak için oturum değiştirilmedi.
        public static readonly string[] PAKETLER = { "Tüy", "Ahşap", "Balon", "Retro", "Kristal", "Kapalı" };
        // Dokunuş kapısı (2026-12-23, yasin: "menüde tıklamalar bazen çift ses çıkarıyor"): bir dokunuş tek tıklama sesi. Parmak değince
        // açılır (DokunusBasla), kalktıktan DOK_SURE sonra kapanır; arada ilk çalan ses kalır, aynı dokunuştan gelen ikincisi (sayfa
        // geçişi, giyme, kapatma) susar. Eskisi "basışta çaldı" işaretini ilk soran tüketiyor ve 0,8 sn'de siliyordu: Tik ardından
        // SekmeAc çağıran düğmeler ve uzun basışlar iki ses veriyordu. Ödül (odul) kaybolmaz: düz tıklamanın ardından pencere bitince çalar.
        const float DOK_SURE = .35f, DOK_BASILI = 8;   // basılıyken üst sınır: kalkış olayı hiç gelmezse sesler kilitli kalmasın
        float dokBitis = -1; int dokKare = -1; string dokTur;
        public void DokunusBasla() { dokTur = null; dokBitis = Time.unscaledTime + DOK_BASILI; dokKare = Time.frameCount; }
        public void DokunusBitti() { dokBitis = Time.unscaledTime + DOK_SURE; dokKare = Time.frameCount; }
        public bool DokunusAcik { get { return Time.unscaledTime < dokBitis || Time.frameCount <= dokKare + 2; } }   // +2 kare: sayfa kurulumu 0,35 sn'yi aşan eski telefonda da aynı dokunuş
        public bool DokunusCaldi { get { return dokTur != null && DokunusAcik; } }
        public static System.Action<string> Izle;   // yalnız ekran turu (EkranTuruTekTik): çalan her menü sesi
        System.Collections.IEnumerator OdulSonra() { float t = Time.unscaledTime + DOK_BASILI; while (DokunusCaldi && Time.unscaledTime < t) yield return null; string d = dokTur; dokTur = null; UiSes("odul"); dokTur = d; }   // araya yeni dokunuş girdiyse onun sesini yutmaz
        public void UiSes(string tur)
        {
            if (DokunusCaldi) { if (tur == "odul" && dokTur != "odul" && dokTur != "al" && isActiveAndEnabled) StartCoroutine(OdulSonra()); return; }
            if (Ayar.dugmeSes == PAKETLER.Length - 1 && tur != "odul" && tur != "al") return;
            dokTur = tur; if (!DokunusAcik) { dokBitis = Time.unscaledTime; dokKare = Time.frameCount - 2; }   // dokunuşsuz çağrı (ekran okuyucu, donanım geri tuşu): yalnız bu kare
            if (Izle != null) Izle(tur);
            if (uiSrc == null) { Ton(880, .05f, "triangle", .04f); return; }
            var v = UiYeni(tur);
            if (v != null)
            {
                if (tur == uiSonTur && Time.unscaledTime - uiSonT < .03f) return;   // iki parmak aynı anda: tek vuruş, üst üste binip patlamaz
                uiSonTur = tur; uiSonT = Time.unscaledTime;
                uiSrc.pitch = 1; uiSrc.PlayOneShot(v); return;   // sesin perdesi var (do), menü müziğiyle aynı tonda kalsın diye rastgele kaydırılmaz
            }
            uiSrc.pitch = tur == "pop" || tur == "sec" ? 1 + (float)(rnd.NextDouble() - .5) * .06f : 1;
            uiSrc.PlayOneShot(UiKlip(tur));
        }
        // 2026-12-23 (yasin: "bu ikiliyi kullanalım durumlara göre"): varsayılan paketin (0) dokunuşları hazır iki sesten, Pixabay
        // Button 1 (gündelik dokunuş) ve Button 14 (büyük düğme, satın alma, ödül). Lisans sesin tek başına dağıtılmasını yasaklıyor,
        // depo herkese açık: dosyalar burada durmaz, derlemede UI_SES_PAKETI sırrından Resources/ses/ui_*.wav olarak açılır
        // (tool/ses/ui_ses_ac.sh). Paket yoksa UiYeni null döner ve menü eski sentezle, eski türlerle çalar.
        // Her tür = kaynak dosya + yarım ton + kazanç; klip bir kez kurulur (AudioSource.pitch çalan kuyruğu da kaydırırdı).
        // Kazançlar telefon hoparlörü süzgecinden geçen düzeye göre: düğme -28,5, sekme -31, büyük düğme -29 dB, müzik -39/-31.
        static readonly Dictionary<string, (string ad, int yt, float kaz)> UI_ROL = new Dictionary<string, (string ad, int yt, float kaz)> {
            { "pop", ("ui_dugme", 0, .341f) }, { "sekme", ("ui_kisa", 2, .215f) }, { "sec", ("ui_kisa", 2, .215f) }, { "geri", ("ui_kisa", -3, .358f) },
            { "ac", ("ui_kisa", 5, .182f) }, { "kapa", ("ui_kisa", -2, .3f) }, { "kaydir", ("ui_dugme", 7, .194f) }, { "kilit", ("ui_kisa", -5, .267f) },
            { "bas", ("ui_buyuk", 0, 1) }, { "al", ("ui_buyuk", 2, .911f) }, { "odul", ("ui_buyuk", 7, .519f) } };
        string uiSonTur; float uiSonT = -1; readonly Dictionary<string, AudioClip> uiRol = new Dictionary<string, AudioClip>();
        // Anahtar kendi aç/kapa sesini yalnız yeni ses varken alır (UiKok.UiSesTuru).
        public bool UiAlVar { get { return UiYeni("al") != null; } }   // basışta "al" çalabilir mi (yoksa alımın kendi arpeji çalar)
        public bool UiYeniVar { get { return Ayar.dugmeSes == 0 && UiRol("pop") != null; } }
        AudioClip UiYeni(string tur) { return Ayar.dugmeSes == 0 || Ayar.dugmeSes == PAKETLER.Length - 1 && (tur == "odul" || tur == "al") ? UiRol(tur) : null; }
        AudioClip UiRol(string tur)
        {
            AudioClip c; if (uiRol.TryGetValue(tur, out c)) return c;
            (string ad, int yt, float kaz) r; var k = UI_ROL.TryGetValue(tur, out r) ? Kayit(r.ad) : null;
            if (k != null && k[0].channels == 1)
            {
                var x = new float[k[0].samples];
                if (k[0].GetData(x, 0))
                {
                    float h = Mathf.Pow(2, r.yt / 12f); var y = new float[(int)(x.Length / h)];
                    for (int i = 0; i < y.Length; i++) { float t = i * h; int j = Mathf.Min((int)t, x.Length - 1), j2 = Mathf.Min(j + 1, x.Length - 1); y[i] = Mathf.Lerp(x[j], x[j2], t - j) * r.kaz; }
                    c = AudioClip.Create("ui_rol_" + tur, y.Length, 1, k[0].frequency, false); c.SetData(y, 0);
                }
            }
            uiRol[tur] = c; return c;
        }
        // Tanı satırı (Kalite.Tani, ekran turu raporu): paket açıldı mı, içe aktarma ayarı tuttu mu.
        public static string UiTani = "-";
        void UiIsit(string tur)
        {
            var v = UiYeni(tur); if (v == null && tur != "al" && tur != "ac" && tur != "kapa") UiKlip(tur);
            if (tur != "bas") return;
            int n = 0; foreach (var ad in new[] { "ui_dugme", "ui_kisa", "ui_buyuk" }) { var k = Kayit(ad); if (k != null) n += k.Length; }
            UiTani = v == null ? "sentez" : n + " dosya " + Mathf.RoundToInt(v.length * 1000) + " ms " + v.frequency + " Hz " + v.loadState;
        }
        AudioClip UiKlip(string tur)
        {
            int pk = Ayar.dugmeSes; if (pk <= 0 || pk >= PAKETLER.Length - 1) return TuyKlip(tur);
            return Bir("ui" + pk + "_" + tur, s =>
            {
                float m = tur == "bas" ? .8f : tur == "sec" ? 1.26f : tur == "sekme" ? .9f : tur == "kilit" ? .55f : tur == "kaydir" ? 1.5f : 1;
                if (tur == "odul") { PaketNota(s, pk, 0, 1, 1); PaketNota(s, pk, .07f, 1.26f, 1); PaketNota(s, pk, .14f, 1.5f, 1.2f); return; }
                PaketNota(s, pk, 0, m, tur == "kaydir" ? .5f : 1);
                if (tur == "sec") PaketNota(s, pk, .03f, m * 1.33f, .8f);
                if (tur == "geri") PaketNota(s, pk, .04f, .75f, .9f);
                if (tur == "bas") s.Decay(0, 140, "sine", .1f, .08f, 1.6f);   // birincil düğmenin gövdesi her pakette
            }, tur == "odul" ? .4f : .14f);
        }
        static void PaketNota(Synth s, int pk, float t, float m, float v)
        {
            System.Func<float, Synth.Biquad> lp = f => new Synth.Biquad("lowpass", f, .707f);
            switch (pk)
            {
                case 1: s.Decay(t, 820 * m, "triangle", .09f * v, .045f, 1, lp(2400)); s.Burst(t, .006f, "bandpass", 2000 * m, .05f * v, 3); break;   // ahşap: kuru tok
                case 2: s.Decay(t, 360 * m, "sine", .09f * v, .07f, .45f); break;   // balon: perde yukarı kayan "blop"
                case 3: s.Tone(t, 660 * m, .055f, "square", .028f * v, lp(5000)); break;   // retro: kare dalga, 8-bit
                default: s.Tone(t, 1760 * m, .14f, "sine", .035f * v); s.Tone(t, 2637 * m, .09f, "sine", .015f * v); break;   // kristal: çan
            }
        }
        AudioClip TuyKlip(string tur)
        {
            return Bir("ui_" + tur, s =>
            {
                System.Func<float, Synth.Biquad> lp = f => new Synth.Biquad("lowpass", f, .707f);
                switch (tur)
                {
                    case "bas":
                        s.Decay(0, 150, "sine", .14f, .09f, 1.8f); s.Decay(0, 300, "triangle", .07f, .06f, 1.3f, lp(1800));
                        s.Burst(0, .012f, "bandpass", 1800, .05f, 1); s.Tone(.025f, 1568, .07f, "sine", .04f); s.Tone(.025f, 2349, .05f, "sine", .02f); break;
                    case "sec": s.Tone(0, 1175, .05f, "triangle", .045f, lp(4000)); s.Tone(.022f, 1568, .045f, "sine", .035f); break;
                    case "sekme": s.Decay(0, 440, "triangle", .07f, .07f, 1.2f, lp(2200)); s.Burst(0, .01f, "bandpass", 1500, .025f, 1); break;
                    case "geri": s.Tone(0, 523, .05f, "sine", .04f); s.Tone(.035f, 392, .06f, "sine", .04f, lp(1800)); break;
                    case "kilit": s.Decay(0, 180, "triangle", .07f, .05f, 1, lp(700)); s.Burst(0, .02f, "lowpass", 600, .05f, .707f); break;
                    case "kaydir": s.Burst(0, .012f, "bandpass", 3000, .02f, 2); s.Tone(0, 1400, .03f, "sine", .012f); break;
                    case "odul":
                        s.Tone(0, 988, .09f, "triangle", .06f); s.Tone(.07f, 1319, .09f, "triangle", .06f);
                        s.Tone(.14f, 1976, .2f, "triangle", .07f); s.Tone(.14f, 3951, .12f, "sine", .015f); break;
                    default:
                        s.Decay(0, 520, "sine", .07f, .07f, 1.35f); s.Tone(0, 1040, .035f, "triangle", .025f, lp(3200)); s.Burst(0, .008f, "bandpass", 2400, .03f, 1.2f); break;
                }
            }, tur == "odul" ? .4f : .12f);
        }
        // 2026-11-13 inceleme #2: tel kaydırıcısında her tam lbs bir çınlama; perde gerginlikle bir oktav yükselir (18 lbs tok,
        // 32 lbs tiz). Gerçek oyuncu gerginliği sesinden tanır. 15 ayrı perde: klipler Bir() önbelleğinde kalır.
        public void TelTik(float lbs) { float k = Mathf.Clamp01((lbs - 18) / 14f); Ton(Mathf.Round(520 * Mathf.Pow(2, k)), .04f, "triangle", .028f); }
        // Smaç hazır (2026-11-11): iki kısa yükselen ton (E6 → A6), perfect tonundan tiz ve kısa; vuruş sesinin altında kalmasın diye hafif.
        public void SmacHazir() { NotaCal(1319, .06f, "sine", .05f); NotaCal(1760, .09f, "sine", .05f, .06f); }
        // Dans imzaları (2026-11-12 inceleme, fikir 12:05 #1): #88'in altı dansı yalnız görüntüydü; "her olay üç kanal" kuralının dışında kalan tek
        // kozmetik ailesi, Dolap'taki alım kararı da sessiz önizlemeye bakıyordu. Her dansa kendi sentezimizle (kayıt yok, CC0 kuralı) 1–2 vuruşluk motif;
        // seçildiğinde bir kez (döngü her turda tekrar etmez, sinir etmesin) ve maç sonu zirvesinde bir kez. Sayı arası sevinçlerinde çalmaz (sayı arası kısa).
        // Seviyeler Tik/SmacHazir düzeyinde (.03–.05): vuruş ve alkışın altında kalır. Hareketi azaltta ses sürer.
        public void Dans(string id)
        {
            switch (id)
            {
                case "robot": Ton(880, .06f, "square", .03f); Ton(660, .08f, "square", .03f, .12f); break;                                   // iki bip
                case "tavuk": Ton(620, .05f, "square", .028f); Ton(820, .04f, "square", .026f, .07f); Ton(560, .07f, "square", .028f, .14f); break;   // gıdak
                case "twist": Ton(523, .12f, "triangle", .05f); Ton(659, .16f, "triangle", .05f, .18f); break;                              // iki notalık swing
                case "dalga": Arpej(523, new[] { 0, 4, 7, 12 }, .12f, .04f, .06f); Gurultu(.3f, "bandpass", 2500, .03f, 1, .05f); break;   // yükselen + alkış hışırtısı
                case "helikopter": Gurultu(.06f, "lowpass", 320, .07f); Gurultu(.06f, "lowpass", 320, .07f, 1, .11f); Gurultu(.06f, "lowpass", 320, .07f, 1, .22f); break;   // vuvuvu
                case "gitar": Arpej(196, new[] { 0, 7, 12, 16, 19 }, .4f, .035f, .025f); break;                                            // açık akor tıngırtısı
                case "fiskiye": Gurultu(.03f, "highpass", 4000, .04f); Gurultu(.03f, "highpass", 4000, .04f, 1, .17f); Gurultu(.03f, "highpass", 4000, .04f, 1, .34f); break;   // tsk tsk tsk (DansIsit ile aynı anahtarlar)
                case "ucak": Ton(392, .3f, "triangle", .04f); Ton(523, .3f, "triangle", .04f, .15f); break;                                  // vınn (iki ton yükselir)
                case "yildiz": Arpej(784, new[] { 0, 7, 12 }, .07f, .04f, .05f); break;                                                 // boing arpeji
                case "aglak": Ton(440, .14f, "triangle", .045f); Ton(349, .2f, "triangle", .045f, .16f); break;   // vah vah (iki inen ton)
                case "kulak": Ton(523, .07f, "triangle", .04f); Ton(784, .1f, "triangle", .04f, .09f); break;    // "ha?" (yükselen soru)
                case "toz": Gurultu(.05f, "highpass", 3000, .035f); Gurultu(.05f, "highpass", 3000, .035f, 1, .14f); break;   // iki fırça
                case "esne": Ton(392, .25f, "triangle", .04f); Ton(294, .35f, "triangle", .04f, .2f); break;     // uzun esneme (inen ton)
                // 2026-11-20 yeni danslar ve kışkırtmalar (DansIsit ile aynı parametreler)
                case "kivir": Ton(523, .06f, "triangle", .04f); Ton(659, .06f, "triangle", .04f, .1f); Ton(784, .08f, "triangle", .04f, .2f); break;   // üç adım yukarı
                case "disko": Ton(440, .07f, "square", .028f); Ton(880, .09f, "square", .028f, .14f); break;                                       // oktav sıçrayışı
                case "nanik": Ton(784, .08f, "triangle", .045f); Ton(659, .08f, "triangle", .045f, .1f); Ton(784, .08f, "triangle", .045f, .2f); Ton(587, .14f, "triangle", .045f, .3f); break;   // "na-na-na-naa"
                case "gelgel": Ton(392, .07f, "triangle", .04f); Ton(523, .1f, "triangle", .04f, .1f); break;                                     // iki çağrı
                case "opucuk": Gurultu(.04f, "highpass", 4000, .04f); Ton(1175, .08f, "sine", .04f, .06f); break;                                  // öpücük sesi
                case "cikcik": Gurultu(.025f, "highpass", 2500, .04f); Gurultu(.025f, "highpass", 2500, .04f, 1, .16f); break;                     // cık cık
                // 2026-12-17 Yılbaşı (DansIsit ile aynı parametreler)
                case "can_salla": Ton(1568, .09f, "sine", .035f); Ton(2093, .09f, "sine", .03f, .09f); Ton(1568, .12f, "sine", .035f, .18f); Gurultu(.04f, "highpass", 6000, .015f, 1, .09f); break;   // çıngırak: üç çın ve metal hışırtısı
                case "kar_topu": Gurultu(.12f, "bandpass", 900, .04f); Gurultu(.06f, "lowpass", 500, .05f, 1, .3f); break;                       // fırlatış vınlaması ve "puf"
                case "fisek": Arpej(784, new[] { 0, 4, 7, 12, 16 }, .05f, .025f, .04f); Gurultu(.2f, "lowpass", 600, .07f, 1, .3f); Gurultu(.25f, "highpass", 5000, .022f, 1, .36f); break;   // yükselen ıslık, gümbürtü, çıtırtı
            }
        }
        public void Iyi() { NotaCal(784, .12f, "triangle", .05f); }
        public void Hedefte() { NotaCal(1320, .1f, "triangle", .05f); }
        public void Iska() { if (Kayitli("iska", .7f)) return; Gurultu(.05f, "highpass", 1200, .05f); }
        public void MacSonu(bool won) { crowdHedef = 0; SuAlti(false); if (won) Cheer(.18f); }
        // Vuruş penceresi: ses su altındaymış gibi boğulur (lowpass 750 Hz), vuruşla açılır; girişte alçak bir "vuuu".
        public void SuAlti(bool on) { if (on && suHedef > 1000) Gurultu(.25f, "lowpass", 300, .08f); suHedef = on ? 750 : 22000; }
        // 2026-12-27: canlı üretilen gürültü yerine badminton raketinin gerçek savurması, parmak hızlanınca bir kez (en sık .45 sn'de bir).
        float savT;
        public void Ugultu(bool on, float sp)
        {
            var k = Kayit("savurma"); if (k == null) { swo.Ayarla(on, sp); return; }
            if (!on || sp < SAVURMA_HIZ || !Ayar.ses || Time.unscaledTime < savT) return;
            savT = Time.unscaledTime + .45f; src.PlayOneShot(Sec(k), Mathf.Min(1.3f, .7f + .2f * (sp - SAVURMA_HIZ)));
        }
        const float SAVURMA_HIZ = 1.1f;

        // ---- kayıtlı ses kancası (yukarıdaki başlık notu) ----
        public static readonly string[] KAYIT_ADLARI = { "vurus_smash", "vurus_jump", "vurus_clear", "vurus_drive", "vurus_drop", "vurus_servis", "vurus_siyrik", "govde", "dusus", "savurma", "iska", "file", "file_bant", "bant",
            "yer", "yer_sert", "gicirti", "silme", "seyirci", "ooo", "alkis", "alkis_uzun", "cosku", "ic_cekis", "duduk", "hawk_ici", "hawk_disari", "sayi_ben", "sayi_rakip" };
        readonly Dictionary<string, AudioClip[]> kayit = new Dictionary<string, AudioClip[]>();
        // Yoksa null (sonuç önbellekte: Resources.Load ad başına bir kez sorulur).
        AudioClip[] Kayit(string ad)
        {
            AudioClip[] v; if (kayit.TryGetValue(ad, out v)) return v;
            var l = new List<AudioClip>(); var c = Resources.Load<AudioClip>("ses/" + ad); if (c != null) l.Add(c);
            for (int i = 1; i <= 8; i++) { var ci = Resources.Load<AudioClip>("ses/" + ad + "_" + i); if (ci == null) break; l.Add(ci); }
            v = l.Count > 0 ? l.ToArray() : null; kayit[ad] = v; return v;
        }
        bool Kayitli(string ad, float kaz = 1, AudioSource k = null) { var v = Kayit(ad); if (v == null) return false; (k ?? src).PlayOneShot(Sec(v), Mathf.Min(1.5f, kaz)); return true; }
        // Aynı klip iki kez üst üste gelmez: son çalan dışındakilerden biri. Kümenin son sırası sözlükte (yalnız ilk çalışta ayırır).
        readonly Dictionary<AudioClip[], int> sonKlip = new Dictionary<AudioClip[], int>();
        AudioClip Sec(AudioClip[] v)
        {
            if (v.Length == 1) return v[0];
            int s, i; if (!sonKlip.TryGetValue(v, out s)) i = rnd.Next(v.Length); else { i = rnd.Next(v.Length - 1); if (i >= s) i++; }
            sonKlip[v] = i; return v[i];
        }

        // ---- maç içi işaretler: gerçek vibrafon (Resources/ses/nota_<Hz>.wav, VCSL, CC0) ----
        // Mükemmel, akış, görev, sayı gibi işaretler kod üretimi üçgen dalgaydı; gerçek kayıtların yanında oyuncak gibi kalıyordu. Notaları,
        // zamanı ve düzeyi aynı; yalnız tını değişti. Klip bir kez kurulur (Bir), dosya yoksa eski dalga çalar.
        static readonly int[] NOTA_HZ = { 330, 698, 1319 }; float[][] notaX; int notaSR;
        bool NotaVar()
        {
            if (notaX != null) return notaX.Length > 0;
            var l = new List<float[]>();
            foreach (int hz in NOTA_HZ) { var c = Resources.Load<AudioClip>("ses/nota_" + hz); if (c == null || c.channels != 1) break; var x = new float[c.samples]; if (!c.GetData(x, 0)) break; notaSR = c.frequency; l.Add(x); Resources.UnloadAsset(c); }
            notaX = l.Count == NOTA_HZ.Length ? l.ToArray() : new float[0][]; return notaX.Length > 0;
        }
        void Nota(Synth s, float t, float f, float d, float v)
        {
            int k = 0; for (int i = 1; i < NOTA_HZ.Length; i++) if (Mathf.Abs(Mathf.Log(f / NOTA_HZ[i])) < Mathf.Abs(Mathf.Log(f / NOTA_HZ[k]))) k = i;
            float adim = f / NOTA_HZ[k] * notaSR / Synth.SR, tut = d * 1.6f; var x = notaX[k]; int s0 = (int)(t * Synth.SR), n = (int)((tut + .25f) * Synth.SR);
            for (int i = 0; i < n && s0 + i < s.buf.Length; i++)
            {
                float p = i * adim; int j = (int)p; if (j + 1 >= x.Length) break; float tt = i / (float)Synth.SR;
                float g = tt < tut ? 1 : Mathf.Exp(-(tt - tut) / .05f); s.buf[s0 + i] += Mathf.Lerp(x[j], x[j + 1], p - j) * 2 * v * g;   // dosya yarı genlikte
            }
        }
        AudioClip NotaKlip(float f, float d, string yedekDalga, float v, float gecikme = 0)
        {
            return NotaVar() ? Bir("v" + f + d + v + gecikme, s => Nota(s, gecikme, f, d, v), gecikme + d * 1.6f + .26f) : TonKlip(f, d, yedekDalga, v, gecikme);
        }
        AudioClip NotalarKlip(float f0, int[] semi, float d, float v, float ara)
        {
            return NotaVar() ? Bir("va" + f0 + string.Join(",", semi) + d + v + ara, s => { for (int i = 0; i < semi.Length; i++) Nota(s, i * ara, f0 * Mathf.Pow(2, semi[i] / 12f), d, v); }, semi.Length * ara + d * 1.6f + .26f) : ArpejKlip(f0, semi, d, v, ara);
        }
        void NotaCal(float f, float d, string yedekDalga, float v, float gecikme = 0) { src.PlayOneShot(NotaKlip(f, d, yedekDalga, v, gecikme)); }
        AudioClip KayipKlip() { return NotaVar() ? NotalarKlip(294, new[] { 0, -4 }, .16f, .07f, .1f) : TonKlip(220, .25f, "sawtooth", .05f); }   // sayı rakibin: inen iki kısık nota
        // İlk çalışları vuruş ya da sayı karesine denk gelen tek notalar perde altında kurulur.
        void ImzaIsit()
        {
            foreach (var id in new[] { "yildirim", "duvarblok", "tuldrop", "mermi", "" }) { float f = ImzaHz(id); artSira.Enqueue(() => { NotaKlip(f, .14f, "square", .035f); NotaKlip(f * 1.5f, .2f, "triangle", .05f, .1f); }); }   // tek işte hepsi 34 ms tutuyordu
            artSira.Enqueue(() => { NotaKlip(1319, .06f, "sine", .05f); NotaKlip(1760, .09f, "sine", .05f, .06f); NotaKlip(740, .1f, "triangle", .06f); }); artSira.Enqueue(() => { NotaKlip(988, .12f, "triangle", .06f, .08f); NotaKlip(1200, .04f, "square", .03f); NotaKlip(784, .12f, "triangle", .05f); NotaKlip(1320, .1f, "triangle", .05f); });
        }

        void Update()
        {
            IsitIsle();
            float dt = Time.unscaledDeltaTime; bool sessiz = !Ayar.ses;
            trb.volume = Ayar.SeyirciK;
            crowd.volume += ((sessiz ? 0 : crowdHedef * 3.5f * Ayar.SeyirciK) - crowd.volume) * (1 - Mathf.Exp(-dt / .4f));   // Web Audio setTargetAtTime(.4)
            float tc = suHedef < 1000 ? .05f : .02f; suAlti.cutoffFrequency += (suHedef - suAlti.cutoffFrequency) * (1 - Mathf.Exp(-dt / tc));
            MuzikIsle(dt);
        }
        // Menü müziği: açılır .8 sn'de (yumuşak giriş), söner .35 sn'de (perdenin kapanışı ≈.4 sn; maç sesi müziğin üstüne
        // binmesin). Sönünce duraklatılır, menüye dönünce kaldığı yerden sürer. Başka uygulamanın sesi 2 sn'de bir sorulur:
        // oyuncu menüdeyken Spotify'ı açarsa müzik çekilir, kapatırsa geri gelir.
        void MuzikIsle(float dt)
        {
            if (muzik == null)
            {
                // Diskten akar (Editor/MuzikAyar.cs: Streaming), arka planda açılır; menünün ilk karesi beklemez.
                if (muzikIstek == null || !muzikIstek.isDone) return;
                var c = muzikIstek.asset as AudioClip;
                if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
                if (c != null && c.loadState == AudioDataLoadState.Loading) return;
                muzikIstek = null; if (c == null || c.loadState != AudioDataLoadState.Loaded) { Debug.LogWarning("menü müziği yüklenemedi"); return; }
                muzik = gameObject.AddComponent<AudioSource>(); muzik.clip = c; muzik.loop = true; muzik.volume = 0; muzik.playOnAwake = false; muzik.spatialBlend = 0;
                Debug.Log("menü müziği hazır: " + c.length.ToString("0.0") + " sn, " + c.frequency + " Hz, " + c.channels + " kanal, " + c.loadType);
            }
            bool menu = menude != null && menude();
            if (menu && (digerT -= dt) <= 0) { digerT = 2; digerCaliyor = Yerel.DigerSesCaliyor(); }
            bool ac = menu && Ayar.muzik && Ayar.ses && !digerCaliyor;
            muzikDuzey += ((ac ? MUZIK_DUZEY * (Ayar.muzikAz ? .45f : 1f) : 0) - muzikDuzey) * (1 - Mathf.Exp(-dt / (ac ? .8f : .35f)));
            if (ac && !muzikCalar) { if (muzik.time > 0) muzik.UnPause(); else muzik.Play(); muzikCalar = true; }
            else if (!ac && muzikCalar && muzikDuzey < .002f) { muzik.Pause(); muzikCalar = false; muzikDuzey = 0; }
            // Arama ya da kulaklık değişimi ses motorunu yeniden başlatırsa çalan kaynak durur: kaldığı yerden sürer.
            else if (ac && !muzik.isPlaying) { muzik.Play(); muzik.timeSamples = muzikYer; }
            if (muzik.isPlaying) muzikYer = muzik.timeSamples;
            muzik.volume = muzikDuzey;
        }
        // Ekran turu (EkranTuruMuzik.cs): kulakla duyulamayan ortamda müziğin hâli.
        public AudioSource MuzikKaynagi { get { return muzik; } }
        void OnApplicationFocus(bool odak) { if (odak) digerT = 0; }
        // Maç sayısında salon susar (GameRoot.SalonCanli). 2026-11-11 inceleme #1: Hit her vuruşta crowdHedef'i yeniden yazdığı
        // için sessizlik yalnız servis beklerken sürüyor, ralli uzadıkça uğultu ve "Ooo" geri geliyordu; bayrak açıkken Hit
        // uğultuya ve Ooo'ya dokunmaz. Ralli tonları ve raket sesi kalır: sessiz salonda daha net duyulur.
        bool macSayisi;
        // 2026-11-19 (yasin: "Maç içinde beyaz gürültü sesi geliyor. Badminton maçları sesli olmaz. Sadece sayı olursa vs olur."):
        // tribün uğultusu döngüsü (.01'den ralliyle .07'ye) ve uzun rallide her 4 vuruşta "Ooo" kalktı. Gerçek salonda ralli sırasında
        // seyirci susar, ses yalnız sayıda gelir (alkış, coşku, iç çekiş Point'te kalır). Uğultu kaynağı sessiz kalır (0).
        public void CrowdStart() { crowdHedef = 0; macSayisi = false; }
        public void CrowdSus() { crowdHedef = 0; macSayisi = true; }
        // Rakibin balıklamayla kurtarışı (Ev.Kurtaris): parkeye düşen gövdenin kısık "küt"ü + tribün nefesi. Anın tek sessiz
        // büyük hareketiydi (2026-11-11 inceleme #4). Titreşim yok: rakibin hareketi elde hissedilmez.
        public void Kurtaris() { Dusus(.45f, .35f); Gasp(.06f); }
        // Oyuncunun kendi balıklaması (2026-11-13 inceleme, fikir #1): rakibinki üç kanallıydı, en zor savunma hareketin
        // sessizdi. Gövdenin hafif "küt"ü + ayakkabı sürtmesi; tribün nefesi yok (o rakibin anı, ayrışsın).
        public void Uzan() { Dusus(.6f, .22f); Squeak(); }
        void Dusus(float v, float sentez) { if (!Kayitli("dusus", v)) Govde(sentez); }   // parkeye düşen gövde kendi kaydından; smaçın alt gövdesi (govde) ayrı

        // Titreşim deseni (HTML hapHit): süre vuruşun gücü, gerginlik dokusu. Yerel.Vurus çalar.
        public static readonly Dictionary<string, int> HIT_MS = new Dictionary<string, int> { { "smash", 44 }, { "jump", 62 }, { "kill", 26 }, { "drive", 28 }, { "clear", 32 }, { "drop", 9 }, { "lift", 24 }, { "block", 12 }, { "push", 16 } };
        public static int[] Desen(string type, string q, bool slice, float T)
        {
            float k = Mathf.Pow(26 / T, .45f); int ms; HIT_MS.TryGetValue(type ?? "", out ms); if (ms == 0) ms = 28; int d = Mathf.RoundToInt(ms * k); int[] p;
            if (q == "poor") p = new[] { Mathf.RoundToInt(d * .3f), 14, Mathf.RoundToInt(d * .25f), 12, Mathf.RoundToInt(d * .2f) };
            else if (slice) p = new[] { 4, 9, 4, 9, 5, 9, Mathf.RoundToInt(d * .55f) };
            else if (T <= 22) p = new[] { d, 18, Mathf.RoundToInt(d * .4f) }; else if (T >= 30) p = new[] { Mathf.Max(5, Mathf.RoundToInt(d * .7f)) }; else p = new[] { d };
            if (q == "perfect") p[0] = Mathf.RoundToInt(p[0] * 1.15f); return p;
        }
    }

    // Raket uğultusu (HTML swoosh*): döngü gürültü, bandpass Q 1,4; frekans 500 + min(3, hız)·900, kazanç min(.22, hız·.09).
    // Süzgeç ses iş parçacığında (OnAudioFilterRead) canlı uygulanır; değerler ana iş parçacığından yumuşatılarak gelir.
    public class Swoosh : MonoBehaviour
    {
        AudioSource a; volatile float hedefF = 700, hedefG; float f = 700, g; readonly System.Random r = new System.Random(9);
        Synth.Biquad bq = new Synth.Biquad("bandpass", 700, 1.4f); int sayac; bool acik;
        void Awake() { a = gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.loop = true; a.clip = AudioClip.Create("sessiz", Synth.SR, 1, Synth.SR, false); a.Play(); }
        // 2026-11-19 (aynı istek): parmak hızlı kaydıkça sürekli duyulan hışırtı da "beyaz gürültü" gibi geliyordu. Tavan .22 → .10;
        // GameRoot yalnız vuruş penceresinde hız verir (kısa savuruş sesi, sürekli değil).
        public void Ayarla(bool on, float sp) { acik = on && Ayar.ses; hedefG = acik ? Mathf.Min(.10f, sp * .06f) : 0; hedefF = 500 + Mathf.Min(3, sp) * 900; }
        // Kaynak uygulama boyunca döngüdeydi; menüde de ses iş parçacığı her örnekte gürültü + bandpass hesaplıyordu (kazanç 0
        // olsa da). Uğultu kapalı ve sönmüşken duraklar, açılınca kaldığı yerden sürer (2026-11-11 inceleme #4c, pil/ısı).
        void Update()
        {
            if (acik) { if (!a.isPlaying) a.UnPause(); }
            else if (g < .0005f && a.isPlaying) a.Pause();
        }
        void OnAudioFilterRead(float[] data, int ch)
        {
            float kg = 1 - Mathf.Exp(-1f / (Synth.SR * (hedefG > g ? .02f : .04f))), kf = 1 - Mathf.Exp(-1f / (Synth.SR * .03f));
            for (int i = 0; i < data.Length; i += ch)
            {
                g += (hedefG - g) * kg; f += (hedefF - f) * kf; if ((sayac++ & 63) == 0) bq.Set("bandpass", f, 1.4f);
                float x = bq.Run((float)(r.NextDouble() * 2 - 1)) * g * 2;
                for (int c = 0; c < ch; c++) data[i + c] = x;
            }
        }
    }
}
