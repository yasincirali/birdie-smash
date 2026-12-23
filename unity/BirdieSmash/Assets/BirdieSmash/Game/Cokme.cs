// Çökme kaydedici (2026-11-11, yasin: "uygulama TF'de maç içinde crash oldu ... crash free olmalıyız").
// Neden: bulutta cihaz/Xcode yok; testçi TestFlight'ın "çökmeyi paylaş" sorusuna evet demezse ASC'de rapor olmaz (11 Kas'ta
// tool/tani/tf_cokme.py boş döndü). Bu dosya iki şeyi oyunun içinde tutar:
//   1) Oturum izi: 2 sn'de bir persistentDataPath/son_oturum.txt'ye tek küçük dosya (ekran, skor, ralli, bellek, kalite, ısı,
//      düşük bellek uyarısı sayısı, son 3 hata). Arka plana geçince "arka", düzgün çıkışta "cikis" yazılır. Açılışta dosya hâlâ
//      "onde" diyorsa önceki oturum ön plandayken bitti: çökme ya da iOS'un bellek yüzünden kapatması (jetsam). PlayerPrefs değil:
//      PlayerPrefs.Save eşzamanlı plist yazar (31 Eki O1 kararı), dosya yazımı ~0,1 ms ve yalnız 2 sn'de bir.
//   2) Unity CrashReport (iOS yerel çökme, CiBuild enableCrashReportAPI): açılışta son rapor izle birleştirilir, son_cokme.txt'de durur.
// Okuma: gizli FPS katmanı açıkken (Ayarlar başlığına 5 dokunuş) Ayarlar'ın sonunda "Tanı" bölümü, "Çökme kaydını paylaş" sistem
// paylaş sayfasıyla metni gönderir. Sunucu yok, kendiliğinden hiçbir yere gitmez; metinde kişisel veri yok (kayıt, ad, hesap yazılmaz).
// Düşük bellek uyarısında (Application.lowMemory) kullanılmayan varlıklar boşaltılır: jetsam'dan önce son şans.
using System.IO;
using System.Text;
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class Cokme
    {
        static string izYol, cokmeYol; static float yazT; static int dusukBellek; static bool kurulu;
        // Takılma izi (2026-11-15): oturumdaki en uzun kare ve 100 ms'yi aşan kare sayısı; "kasma" raporu sayıyla gelsin.
        static float enUzun; static int uzunN, ortaN; static string enUzunEkran = "";
        static readonly string[] hata = new string[3]; static int hataN; static string reklamSon;
        static readonly StringBuilder sb = new StringBuilder(512);
        // Donma izi (2026-12-07, yasin: "oynarken birden dondu ve kaldı", ekran kaydı: smaçtan sonra görüntü 9 sn tek karede, arka
        // plana gidip dönünce de duraklat menüsü çizilmedi; paylaşılan iz sonraki oturumunkiydi ve donan oturumda hata satırı yoktu).
        // İki ayrı durumu ayırmak için: (1) Bekçi: arka planda bir iş parçacığı ana döngünün sayacına saniyede bir bakar; ön plandayken
        // 3 sn ilerlemezse son_donma.txt'ye o anki aşamayı (Update'in hangi bölümü ya da motorun çizimi) ve maç durumunu yazar, döngü
        // dönünce süreyi ekler. Unity API'si çağırmaz (yalnız tamsayı alanları, DateTime, dosya). (2) Çizim durdu: Update dönüyor ama
        // Hud.OnGUI'nin Repaint olayı 2 sn gelmiyorsa (görüntü donuk, kod çalışıyor) olay satırı + hemen iz yazımı. (3) Olay halkası:
        // odak/arka plan, duraklatma ve hedef kare hızı değişimleri saatleriyle; donma anına ne eşlik ettiği okunsun.
        public static volatile int asama; static volatile int anaSayac; static volatile bool arkada, odaksiz;
        static volatile int dEkran, dRalli, dSkor0, dSkor1; static volatile bool dDurak, dAra;
        static float sonCizimT = -1; static bool cizimDurdu; static int cizimDurduN; static string donmaYol;
        static readonly string[] olay = new string[8]; static int olayN; static readonly object olayKilit = new object();
        static readonly string[] ASAMA = { "?", "Update başı", "maç adımı", "maç olayları", "Update sonu / motor çizimi", "LateUpdate / motor çizimi", "OnGUI çizimi", "dokunuş okuma", "online/reklam tik", "kayıt (PlayerPrefs/başarım)" };
        public static string Son { get; private set; }   // önceki ön plan bitişi / CrashReport metni; yoksa null

        public static void Basla()
        {
            if (kurulu) return; kurulu = true;
            izYol = Path.Combine(Application.persistentDataPath, "son_oturum.txt"); cokmeYol = Path.Combine(Application.persistentDataPath, "son_cokme.txt");
            string yeni = null, onceki = null;
            // 2026-11-15 (yasin: "maçta donma ve kasma yaşadım, crash de olmadı, donup kaldı"; paylaşılan kayıt bir önceki günün
            // oturumuydu): donan oturum arka plana düzgün geçtiği için dosya "arka" diyordu ve hata satırlarıyla birlikte atılıyordu.
            // Oyun mantığı her karede istisna atıp donarsa ana iş parçacığı yaşar, iz "arka"/"cikis" ile biter; hata satırı olan
            // oturum da artık saklanır.
            try
            {
                if (File.Exists(izYol))
                {
                    var s = File.ReadAllText(izYol);
                    onceki = (s.StartsWith("arka") ? "Önceki oturum arka planda bitti (kapatıldı)\n" : s.StartsWith("cikis") ? "Önceki oturum düzgün kapandı\n" : "Önceki oturum\n") + s;
                    if (s.StartsWith("onde")) yeni = "Önceki oturum oyun açıkken bitti (çökme ya da bellek)\n" + s;
                    else if (s.Contains("\nhata: ")) yeni = "Önceki oturumda hata oldu (oyun kapanmadı)\n" + s;
                }
            }
            catch { }
            donmaYol = Path.Combine(Application.persistentDataPath, "son_donma.txt");
            try
            {
                if (File.Exists(donmaYol)) { yeni = File.ReadAllText(donmaYol) + (onceki != null ? "\n" + onceki : ""); File.Delete(donmaYol); }
            }
            catch { }
            try
            {
                var r = CrashReport.reports;
                if (r != null && r.Length > 0)
                {
                    var c = r[r.Length - 1]; string t = c.text ?? "";
                    yeni = (yeni ?? "") + "\n--- CrashReport " + c.time.ToString("u") + " (" + r.Length + " rapor)\n" + (t.Length > 12000 ? t.Substring(0, 12000) : t);
                    CrashReport.RemoveAll();
                }
            }
            catch { }
            // 2026-11-15 (yasin aynı 14 Kasım kaydını iki kez paylaştı; o gün menüde takılma ve çökme yaşamıştı): yeni çökme yoksa
            // Tanı son_cokme.txt'deki eski kaydı gösteriyordu, bugünkü oturum hiç görünmüyordu. Artık yeni çökme yoksa önceki
            // oturumun izi (nasıl bittiği, en uzun kare, takılma sayısı, hata satırları) gösterilir; eski çökme kaydı tarihiyle altta.
            try
            {
                if (yeni != null) File.WriteAllText(cokmeYol, yeni);
                string eski = yeni == null && File.Exists(cokmeYol) ? File.ReadAllText(cokmeYol) : null;
                Son = Gecmis(yeni ?? onceki);
                if (eski != null) Son = (Son != null ? Son + "\n" : "") + "--- Eski çökme kaydı\n" + eski;
            }
            catch { Son = yeni ?? onceki; }
            Application.logMessageReceived += Gunluk;
            Application.lowMemory += DusukBellek;
            Yaz("onde", null);
            try { var t = new System.Threading.Thread(Bekci); t.IsBackground = true; t.Name = "BirdieBekci"; t.Start(); } catch { }
        }

        static void Bekci()
        {
            int son = -1, ayni = 0; bool yazdi = false; System.DateTime bas = System.DateTime.Now;
            while (true)
            {
                System.Threading.Thread.Sleep(1000);
                int n = anaSayac;
                if (n < 120) { son = n; continue; }   // açılış yüklemesi (ilk kareler perde arkasında) donma sayılmaz
                if (arkada || odaksiz || n != son)
                {
                    if (yazdi && n != son) DonmaYaz(bas, (int)(System.DateTime.Now - bas).TotalSeconds, true);
                    son = n; ayni = 0; yazdi = false; continue;
                }
                ayni++;
                if (ayni == 1) bas = System.DateTime.Now.AddSeconds(-1);
                if (ayni >= 3 && !yazdi) { yazdi = true; DonmaYaz(bas, 3, false); }
            }
        }
        static void DonmaYaz(System.DateTime bas, int sn, bool dondu)
        {
            try
            {
                int a = asama; string ad = a >= 0 && a < ASAMA.Length ? ASAMA[a] : a.ToString();
                string ek = dEkran == (int)Ekran.Oyun ? " · skor " + dSkor0 + "-" + dSkor1 + " · ralli " + dRalli + (dDurak ? " · duraklatıldı" : "") + (dAra ? " · sayı arası" : "") : "";
                File.WriteAllText(donmaYol, "Önceki oturumda oyun dondu (ana döngü " + (dondu ? sn + " sn durdu, sonra devam etti" : "en az " + sn + " sn yanıt vermedi") + ")\n"
                    + bas.ToString("yyyy-MM-dd HH:mm:ss") + " · aşama: " + ad + " · ekran " + (Ekran)dEkran + ek + "\n" + OlayMetni() + "\n");
            }
            catch { }
        }
        public static void Olay(string m)
        {
            if (!kurulu) return;
            lock (olayKilit) { olay[olayN % olay.Length] = System.DateTime.Now.ToString("HH:mm:ss") + " " + m; olayN++; }
        }
        static string OlayMetni()
        {
            var b = new StringBuilder();
            lock (olayKilit) for (int i = 0; i < olay.Length; i++) { var o = olay[(olayN + i) % olay.Length]; if (o != null) b.Append("olay: ").Append(o).Append('\n'); }
            return b.ToString();
        }
        // Hud.OnGUI başında: Repaint geldiyse görüntü bu karede çizildi.
        public static void Cizildi() { asama = 6; if (Event.current.type == EventType.Repaint) sonCizimT = Time.unscaledTime; }
        public static void Odak(bool f) { odaksiz = !f; if (f) sonCizimT = -1; Olay(f ? "odak geldi" : "odak gitti"); }

        public static void Temizle() { Son = null; try { File.Delete(cokmeYol); File.Delete(gecmisYol); } catch { } }

        // Oturum geçmişi (2026-12-07, yasin: "önceki sessionları loglayacak şekilde olsun, log açıkken oynamıyorum sonuçta"): Tanı
        // yalnız bir önceki oturumu gösteriyordu; donmadan sonra oyun bir kez daha açılınca donan oturumun izi siliniyordu (7 Ara'da
        // paylaşılan kayıt donmadan sonraki oturumundu). Her açılışta önceki oturumun özeti oturum_gecmisi.txt'nin başına eklenir,
        // son GECMIS_N oturum tutulur ve "Çökme kaydını paylaş" hepsini, en yeni üstte gönderir. Açılışta bir kez, birkaç KB dosya.
        const int GECMIS_N = 8; const string AYRAC = "\n=====\n"; static string gecmisYol;
        static string Gecmis(string giris)
        {
            gecmisYol = Path.Combine(Application.persistentDataPath, "oturum_gecmisi.txt");
            string[] eskiler = File.Exists(gecmisYol) ? File.ReadAllText(gecmisYol).Split(new[] { AYRAC }, System.StringSplitOptions.RemoveEmptyEntries) : new string[0];
            var liste = new System.Collections.Generic.List<string>(GECMIS_N);
            if (!string.IsNullOrEmpty(giris)) liste.Add(giris.TrimEnd());
            for (int i = 0; i < eskiler.Length && liste.Count < GECMIS_N; i++) liste.Add(eskiler[i]);
            if (liste.Count == 0) return null;
            File.WriteAllText(gecmisYol, string.Join(AYRAC, liste.ToArray()));
            var b = new StringBuilder();
            for (int i = 0; i < liste.Count; i++)
            {
                if (i > 0) b.Append("\n--- ").Append(i + 1).Append(" oturum önce\n");
                b.Append(liste[i]).Append('\n');
            }
            return b.ToString();
        }

        static void Gunluk(string m, string st, LogType t)
        {
            // 2026-11-30 (yasin TF'de ne menü şeridini ne maç sonu reklamını görüyor): reklam SDK'sının yükleme/rıza hatası uyarı
            // düzeyinde gelir ve hiçbir yerde görünmüyordu. Neden ("No fill", hesap onayı, ağ) Tanı'da okunsun diye reklam
            // uyarısının sonuncusu iza "reklam:" satırı olarak yazılır. Hata halkasına girmez: "hata oldu" sayılıp çökme kaydı açmasın.
            bool reklamUyari = t == LogType.Warning && m != null && (m.StartsWith("Reklam") || m.StartsWith("Ödüllü reklam") || m.StartsWith("Otomatik ödüllü"));
            if (reklamUyari) { reklamSon = System.DateTime.Now.ToString("HH:mm:ss") + " " + m; return; }
            if (t != LogType.Exception && t != LogType.Assert) return;
            string s = m + " @ " + (st != null && st.Length > 300 ? st.Substring(0, 300) : st);
            hata[hataN % hata.Length] = System.DateTime.Now.ToString("HH:mm:ss") + " " + s; hataN++;
        }

        static void DusukBellek()
        {
            dusukBellek++;
            // Ralli ortasında da: iOS uyarıdan sonra saniyeler içinde kapatabilir, bir karelik takılma kapanmaktan iyidir.
            // Portre.Bosalt önce: bıraktığı RT'ler aynı UnloadUnusedAssets/GC turunda toplanır (2026-11-13 inceleme).
            Portre.Bosalt(); Kahraman.Bosalt(); SirtAg.Bosalt(); Resources.UnloadUnusedAssets(); System.GC.Collect();
            yazT = 0;
        }

        // GameRoot.Update her kare çağırır; dosya 2 sn'de bir (düşük bellek uyarısından hemen sonra beklemeden).
        public static void Tik(GameRoot root)
        {
            if (!kurulu) return;
            anaSayac++; asama = 1;
            var D = root.match; dEkran = (int)root.ekran; dDurak = root.paused;
            if (D != null) { dRalli = D.rally; dAra = D.between; dSkor0 = D.sc[0]; dSkor1 = D.sc[1]; }
            if (sonCizimT < 0) sonCizimT = Time.unscaledTime;
            if (!cizimDurdu && !odaksiz && Time.frameCount > 120 && Time.unscaledTime - sonCizimT > 2)
            {
                cizimDurdu = true; cizimDurduN++;
                Olay("çizim durdu (kod çalışıyor) · " + UzunYer(root) + " · hedef " + Application.targetFrameRate + " · aralık " + UnityEngine.Rendering.OnDemandRendering.renderFrameInterval);
                Yaz("onde", root);
            }
            else if (cizimDurdu && Time.unscaledTime - sonCizimT < .5f) { cizimDurdu = false; Olay("çizim döndü"); }
            float dt = Time.unscaledDeltaTime;
            if (Time.frameCount > 30 && dt > .1f && dt < 30) { uzunN++; if (dt > enUzun) { enUzun = dt; enUzunEkran = UzunYer(root) + ", bitiş " + System.DateTime.Now.ToString("HH:mm:ss"); } }   // ilk kareler açılış perdesinin arkasında; 30 sn üstü arka plandan dönüş
            else if (Time.frameCount > 30 && dt > .05f && dt <= .1f) ortaN++;
            // 2026-11-15 inceleme: ralli sürerken periyodik yazım yok. Her yazım tarih/enum metni + StringBuilder.ToString + dosya G/Ç
            // (birkaç KB çöp); dakikada ~30 kez tam ralli ortasında GC başağrısı riski. yazT sıfırda bekler, sayı arası, duraklatma,
            // menü ya da arka plana geçişte (Durum) hemen yazar. Hata satırı ve düşük bellek yolu etkilenmez. Bedeli: ralli ortası
            // çökmede son ralli skoru eksik kalabilir; hata satırı yine düşer.
            yazT -= dt; if (yazT > 0) return;
            var M = root.match; if (root.ekran == Ekran.Oyun && !root.paused && M != null && !M.between) return;
            yazT = 2;
            Yaz("onde", root);
        }
        // En uzun karenin yeri (2026-11-15 inceleme #8): yalnız "Oyun/Menu" kasma raporunda yer tahmini istiyordu. Maçta ralli mi sayı
        // arası mı, menüde hangi sayfa (Hud'un gizli FPS göstergesiyle aynı adlar). Metin yalnız 100 ms üstü yeni rekorda kurulur.
        static string UzunYer(GameRoot root)
        {
            var M = root.match;
            if (root.ekran == Ekran.Oyun) return root.paused ? "Oyun · duraklatma" : M != null && M.between ? "Oyun · sayı arası" : M != null ? "Oyun · ralli " + M.rally : "Oyun";
            if (root.ekran == Ekran.Menu && root.ui != null) return "Menu · " + root.ui.FpsAdi;
            return root.ekran.ToString();
        }
        public static void Durum(bool arka) { if (!kurulu) return; arkada = arka; if (!arka) sonCizimT = -1; Olay(arka ? "arka plana geçti" : "ön plana döndü"); Yaz(arka ? "arka" : "onde", null); }
        public static void Cikis() { if (kurulu) Yaz("cikis", null); }

        static GameRoot sonRoot;
        static void Yaz(string durum, GameRoot root)
        {
            if (root != null) sonRoot = root; root = sonRoot;
            try
            {
                sb.Length = 0;
                sb.Append(durum).Append('\n').Append(System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append(" · sürüm ").Append(Application.version)
                  .Append(" · ").Append(SystemInfo.deviceModel).Append(" · ").Append(SystemInfo.operatingSystem).Append('\n');
                sb.Append("açık ").Append(Mathf.RoundToInt(Time.realtimeSinceStartup)).Append(" sn · bellek ")
                  .Append(UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1048576).Append(" MB ayrılmış / ").Append(SystemInfo.systemMemorySize).Append(" MB · mono ")
                  .Append(UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / 1048576).Append(" MB · düşük bellek uyarısı ").Append(dusukBellek).Append('\n');
                sb.Append("en uzun kare ").Append(Mathf.RoundToInt(enUzun * 1000)).Append(" ms (").Append(enUzunEkran).Append(") · 100 ms üstü kare ").Append(uzunN).Append(" · 50–100 ms ").Append(ortaN).Append('\n');
                sb.Append("kalite ").Append(Kalite.Basamak).Append(" · ısı ").Append(Kalite.Isil).Append(" · hedef ").Append(Application.targetFrameRate).Append(" fps · model ").Append(Ayar.model).Append(" · kamera ").Append(Ayar.kamera).Append('\n');
                if (root != null)
                {
                    sb.Append("ekran ").Append(root.ekran).Append(root.paused ? " (duraklatıldı)" : "");
                    var M = root.match;
                    if (M != null && root.ekran == Ekran.Oyun) sb.Append(" · skor ").Append(M.sc[0]).Append('-').Append(M.sc[1]).Append(" · ralli ").Append(M.rally).Append(M.between ? " · sayı arası" : "").Append(" · saha ").Append(M.saha).Append(M.Dril != null ? " · " + M.Dril.ad : "");
                    sb.Append('\n');
                }
                for (int i = 0; i < hata.Length; i++) { var h = hata[(hataN + i) % hata.Length]; if (h != null) sb.Append("hata: ").Append(h).Append('\n'); }
                if (cizimDurduN > 0) sb.Append("çizim durması ").Append(cizimDurduN).Append(" kez\n");
                sb.Append(OlayMetni());
                if (reklamSon != null) sb.Append("reklam: ").Append(reklamSon).Append('\n');
                // Uyarı yoksa da neden görünmediği okunsun: reklamsız hakkı mı, ilk maç şartı mı, SDK mı, yükleme mi.
                sb.Append("reklam durumu: alan ").Append(Reklam.ALAN ? "açık" : "kapalı (reklamsız)").Append(" · ilk maç ").Append(ReklamSdk.IlkMacBitti ? "bitti" : "bekliyor").Append(" · sdk ").Append(ReklamSdk.Hazir ? "hazır" : "başlamadı").Append(" · şerit ").Append(ReklamSdk.SeritYuklu ? "yüklü" : "yok").Append(" · ödüllü ").Append(ReklamSdk.OdulluHazir ? "hazır" : "yok").Append('\n');
                File.WriteAllText(izYol, sb.ToString());
            }
            catch { }
        }
    }
}
