// Ekran üstü (IMGUI, paket gerektirmez; son ürün UI Toolkit'e taşınır, VoiceOver/TalkBack etiketi IMGUI'de yok: bilinen eksik).
// HTML ile aynı yüzeyler:
//   Menü: Hızlı maç / Kariyer kartı (basamak çubuğu), Oyna, kısayollar Ayarlar · Ekipman · Nasıl oynanır, rekor/galibiyet/görev.
//   Ekipman: 360° figür (sürükle, ‹ › 15°, "Raketi incele"), raket görünümü (grip, kordaj, desen, çapraz tel), seviye ve Tüy,
//   altı yuva yükseltmesi (önizleme çubukları: gri şimdi, yeşil yükseltince), "Eşit şartlar", modeller ve tel gerginliği,
//   istatistik satırı. Ayarlar (+ Unity: dil). Nasıl oynanır. Lisanslar.
//   Maç: skor kutusu (sayı alınca büyür), servis noktası, sol üst kutu (Ralli 3'ten sonra · 3 görev noktası), smaç gücü çubuğu
//   ("Smaç hazır" turuncu nabız), servis şeridi (altta), vuruş halesi + etiket, hedef önizleme adı, parmak izi,
//   çizgi kamerası dairesi, tribün flaşları, ekran parlaması, antrenman kartı (hız bandı ve iğne, bilgi adımı çerçevesi,
//   antrenör çağrısı, iz), maç sonu (Tüy/XP ödülü, yükseltme hazır), duraklat, smaç perdesi.
// Dokunma alanı: her düğme en az 44/640 ekran yüksekliği (iPhone SE 667 pt dahil ≥ 44 pt); güvenli alan Screen.safeArea.
// Metinler L.T / L.Cumle ile çevrilir (Türkçe varsayılan).
// 2026-10-25 eşitlik turu (yasin: "html de yapılan her feature unity dönüşümünde de içermeli"): açılış perdesi (sesler
// hazırlanana kadar kapalı, dönen tüy top + "Hazırlanıyor…"), menü logosu, "Maça devam et", panel ve rakip kartı girişi
// (.22 sn; hareketi azaltta yok), sayı kıvılcımı, duraklatmada Ses, gizli kare hızı göstergesi (Ayarlar başlığına 3 sn içinde
// 5 dokunuş), 360°'de rakete dokununca raket görünümü, seçimlerde titreşim. Yazı boyutu: HTML'de yoktu (tarayıcı Dynamic
// Type'ı oyun kanvasına taşımıyordu); burada metin ölçeği fu = u · Ayar.YaziK (sistem: iOS tercih edilen boyut, ×0,9–1,3).
// Yerleşim u ile kalır: ×2'ye kadar ölçek sabit yükseklikli IMGUI satırlarını taşırır; tam Dynamic Type UI Toolkit'le (faz 6).
// 2026-10-26 (komple-oyun adım 1): menü, Ekipman (Soyunma odası), Ayarlar, Nasıl oynanır ve Lisanslar UI Toolkit'e taşındı
// (Game/UI). Burada kalanlar: maç içi HUD, duraklat, maç sonu, smaç perdesi, gizli kare hızı göstergesi (tasarım §7.2: HUD az
// öğeli, Adım 3'ten sonra taşınır). Yukarıdaki "Menü / Ekipman / Ayarlar" satırları o yüzeylerin tarihçesidir.
// Aynı turda düzeltilen hata: menüdeki Tik() kendini çağırıyordu (sonsuz özyineleme; ‹ › ve renk seçimi çöküyordu),
// UI'de sfx.Tik + titreşim olarak yazıldı.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class Hud : MonoBehaviour   // 2026-12-19 partial: dereceli maç sonu kutusu Game/HudDerece.cs
    {
        public GameRoot root; public bool ayrinti;
        // Maç sonu ödül anı (2026-11-12 inceleme, fikir 1; Tennis Clash / Badminton League ilerlemeyi dolarak gösterir): az önce kazanılan
        // basamak kart açılışından .25 sn sonra .3 sn'de soldan dolar, bir kez parlar, bitişte tek tık + "tick" hap; sıradaki basamağın çizgili
        // dokusu dolum bitince belirir (göz bir sonrakine kayar), "3/6" sayacı da o an artar. Ayrıntılar açılınca iki özet kartının sayısı
        // .4 sn'de sayar (ikincisi .1 sn gecikmeli). Hareketi azaltta hepsi anında; tık yine çalar. Yeni durum makinesi yok: zaman overT0/ayrintiT'den.
        float ayrintiT = -1; bool yolTik;
        GUIStyle big, mid, small, tiny, btn, btnP, chip, chipOn, card, left, leftB, btnD; float u, fu;
        class Float { public string t; public Vector3 w; public float a; public Color c; public float size; public bool sabit; public int onem; }
        readonly List<Float> floats = new List<Float>(); readonly List<Rect> blocks = new List<Rect>();
        string ogrMsg; float ogrMsgT;
        // Biçim önbelleği (2026-10-26, 120 Hz önerisinin ön şartı "60'ta uzun kare sıfır"): OnGUI her karede onlarca
        // new GUIStyle üretiyordu; çöp toplayıcı ara ara uzun kare yapıyordu. Aynı (taban, boy, kalınlık) biçimi bir kez
        // kurulur. Dönen biçim paylaşılır: üstünde alan DEĞİŞTİRME (gerekirse yeni anahtar ekle).
        readonly Dictionary<long, GUIStyle> stilOn = new Dictionary<long, GUIStyle>(); readonly Dictionary<GUIStyle, int> stilNo = new Dictionary<GUIStyle, int>();
        // Kare başı ayırmasız ölçü ve yazı (2026-10-27 performans turu 2): OnGUI karede en az iki kez (Repaint + girdi) koşar;
        // her CalcSize/CalcHeight için yeni GUIContent, her skor/ralli için ToString ve L.T kalıbı (Regex) maçta karede ~40
        // küçük nesne ayırıyordu (GC artışı → ara ara takılma). Tek GUIContent yeniden kullanılır (her çağrı ölçüyü hemen
        // döndürür, saklamaz); 0–99 sayıları önceden yazılı; ralli yazısı ralli ya da dil değişince bir kez kurulur.
        static readonly GUIContent ic = new GUIContent();
        static GUIContent Ic(string t) { ic.text = t; ic.image = null; ic.tooltip = null; return ic; }
        static readonly string[] SAYI = new string[100];
        static string Sayi(int n) { if (n < 0 || n >= SAYI.Length) return n.ToString(); return SAYI[n] ?? (SAYI[n] = n.ToString()); }
        string ralliYazi; int ralliYaziN = -1; string ralliYaziEn; bool ralliYaziUzun;
        // Uzun ralli günü (2026-11-08 inceleme, fikir 22:08 #1): sayaç hedefi söyler ("Ralli 5/8"), 8'de "Ralli 8 ×2" olur;
        // oyuncu ×2'yi sayı geldikten sonra "Çift sayı!" ile değil, karar anında (riskli smaçı bırakıp ralliyi uzatırken) görür.
        string RalliYazi(int n, bool uzun) { if (n != ralliYaziN || L.Dil != ralliYaziEn || uzun != ralliYaziUzun || ralliYazi == null) { ralliYaziN = n; ralliYaziEn = L.Dil; ralliYaziUzun = uzun; ralliYazi = !uzun ? L.T("Ralli {0}", n) : n >= 8 ? L.T("Ralli {0} ×2", n) : L.T("Ralli {0}/8", n); } return ralliYazi; }
        // Kural rozeti (aynı fikir): Günün maçı ve kariyer kural maçında kuralın adı skor kutusunun altında maç boyu durur
        // (Tennis Clash etkinlik rozeti gibi); çift sayılı kurallarda "×2" eki. Yazı önbellekte: OnGUI'de her kare dize kurulmaz.
        string rozetYazi, rozetDeg; string rozetEn; int ciftRalli = -1;
        string RozetYazi(string id)
        {
            if (id == rozetDeg && L.Dil == rozetEn && rozetYazi != null) return rozetYazi;
            rozetDeg = id; rozetEn = L.Dil; var d = Gunluk.Deg(id);
            rozetYazi = d == null ? "" : L.T(d.ad) + (id == "altin" || id == "uzun" || id == "file" || id == "aldat" ? " ×2" : "");
            return rozetYazi;
        }
        GUIStyle Stil(GUIStyle b, int boy, FontStyle fs = (FontStyle)(-1))
        {
            int no; if (!stilNo.TryGetValue(b, out no)) { no = stilNo.Count + 1; stilNo[b] = no; }
            long key = ((long)no << 32) | ((long)(boy + 1) << 4) | ((long)fs + 1 & 15); GUIStyle st;
            if (!stilOn.TryGetValue(key, out st)) { st = new GUIStyle(b); if (boy > 0) st.fontSize = boy; if ((int)fs >= 0) { st.fontStyle = fs; Agirlik(st); } stilOn[key] = st; }
            return st;
        }
        // Tek satıra sığdır (2026-10-26, r16: "THE OPPONENT GOT IT THIS TIME" iki satıra kırılıp skorun üstüne biniyordu;
        // "SIRADAKİ: İL ŞAMPİYONASI" düğmenin dairesine taşıyordu): boyu 2 px adımlarla küçült, en çok tabanın %55'ine; yine
        // sığmazsa kelime arasından kırılır (kelime ortası değil: GUIStyle wordWrap).
        GUIStyle Sigdir(GUIStyle b, string t, float w)
        {
            int boy = b.fontSize, alt = Mathf.Max(10, Mathf.RoundToInt(b.fontSize * .55f)); var st = b; var c = Ic(t);
            while (boy > alt && st.CalcSize(c).x > w) { boy -= 2; st = Stil(b, boy); }
            return st;
        }
        // 2026-12-19 kalite turu (yasin: "dizayn dili açısından inceleyip ok ise"): maç sonu büyük düğmesinde uzun dillerde
        // (EN "ANOTHER RANKED MATCH") yazı en küçük boya inince bile sığmıyor, sağdaki ok dairesinin altına giriyordu (§2 yazı
        // üst üste binmez). Küçülme tabana vurur da sığmazsa aynı boy iki satıra sarar; yükseklik CalcHeight ile ölçülür.
        readonly Dictionary<GUIStyle, GUIStyle> sarSt = new Dictionary<GUIStyle, GUIStyle>();
        readonly Dictionary<long, GUIStyle> sarHiza = new Dictionary<long, GUIStyle>();
        GUIStyle SarStil(GUIStyle b, TextAnchor h)
        {
            long k = ((long)b.GetHashCode() << 8) | (long)h; GUIStyle st; if (sarHiza.TryGetValue(k, out st) && st.fontSize == b.fontSize) return st;
            st = new GUIStyle(b) { wordWrap = true, alignment = h }; sarHiza[k] = st; return st;
        }
        GUIStyle SigdirSar(GUIStyle b, string t, float w)
        {
            var st = Sigdir(b, t, w); if (st.wordWrap || st.CalcSize(Ic(t)).x <= w) return st;
            GUIStyle sr; if (!sarSt.TryGetValue(st, out sr)) { sr = new GUIStyle(st) { wordWrap = true }; sarSt[st] = sr; } return sr;
        }
        GUIStyle leftWrap, leftWrapTaban; // her karede yeni taban S() önbelleğini şişirirdi
        public void StilSifirla() { stilOn.Clear(); stilNo.Clear(); glifSt.Clear(); }
        Match servisM; string servisSon; float servisBas, servisHedef, servisT0 = -9;
        float ralliPop; int sonRalli; float[] pop = new float[2]; float flash; Color flashC; readonly List<Vector3> cams = new List<Vector3>();
        class HawkV { public float x, y, t; public bool icerde, serve, baslik; public int cm; public string yazi; } HawkV hawk, hawkHavuz;
        // Sayaç yalnız SetInt (Save yok): sayı anında eşzamanlı disk yazımı takılma yapıyordu (12 Kas kasma kuralı); kalıcılık sonraki Save'le.
        const string HAWK_N = "tuytop_hawk_n"; int hawkN = -1;
        // Daireye kırpılmış dikdörtgen: kaba kırpma (yalnız daire içi). Eskiden HawkCiz içinde closure'du; her OnGUI olayında
        // delegate + kapanış nesnesi ayırıyordu (fikir 17:05 #7).
        void HawkBlok(float cx, float cy, float R, float fade, float ax, float ay, float bw, float bh)
        {
            var r = new Rect(cx + ax, cy + ay, bw, bh); float dx = Mathf.Max(Mathf.Abs(r.center.x - cx) - r.width / 2, 0), dy = Mathf.Max(Mathf.Abs(r.center.y - cy) - r.height / 2, 0);
            if (dx * dx + dy * dy > R * R) return; var rr = Rect.MinMaxRect(Mathf.Max(r.xMin, cx - R * .92f), Mathf.Max(r.yMin, cy - R * .92f), Mathf.Min(r.xMax, cx + R * .92f), Mathf.Min(r.yMax, cy + R * .92f)); if (rr.width > 0 && rr.height > 0) Fill(rr, new Color(1, 1, 1, fade));
        }
        Texture2D ring, ringK, glow, disk, bar; Texture2D[] perdeTex;
        // Maç göstergesi Tüycükler diline (2026-10-31 Ar-Ge UI/UX #1, yasin "yap"; defter Pnfx5sknsw9PuWQ2MB9fGY): skor kutusu,
        // sol üst ralli/görev kutusu ve smaç rayı keskin köşeli düz dikdörtgendi, menüler ve duraklat yuvarlak kartlarla
        // konuşurken maç başka oyun gibi duruyordu. Renkler ve anlam aynı kaldı: senin sayın forma rengin (Dolap seçimi, bilerek
        // limon değil), rakip orkide, görev 3 nokta; yalnız biçim yuvarlandı ve smaç rayı 8 → 12 birim kalınlaştı (maç hızında
        // ince şerit zor okunuyordu). Geri sayıma halka eklenmedi: rakam zaten büyüyüp oturuyor, ikinci hareket gürültü olurdu.
        // Dokular u değişince yeniden üretilir (IMGUI'de 1 doku pikseli = 1 ekran pikseli); eskisi yok edilir (sızıntı olmasın).
        GUIStyle hudKutu, hudRay; Texture2D hudKutuT, hudRayT;
        void HudKutular()
        {
            if (hudKutuT != null) Destroy(hudKutuT); if (hudRayT != null) Destroy(hudRayT);
            int r = Mathf.Max(3, Mathf.RoundToInt(8 * u));   // dilim r+2 ≤ en alçak kutunun (22·u) yarısı
            hudKutuT = Ikonlar.Kutu(r, new Color(27 / 255f, 35 / 255f, 64 / 255f, .7f), new Color(1, 1, 1, .1f), Mathf.Max(1, u * .75f));
            hudKutu = AKutu(hudKutuT, r + 2);
            int rr = Mathf.Max(2, Mathf.RoundToInt(6 * u) - 2);   // ray 12·u: dilim rr+2 = yarı yükseklik, iki uç tam yuvarlak
            hudRayT = Ikonlar.Kutu(rr, Color.white, new Color(1, 1, 1, 0), 0);
            hudRay = AKutu(hudRayT, rr + 2);
        }
        void Boya(Rect r, GUIStyle st, Color c) { if (Event.current.type != EventType.Repaint) return; var g = GUI.color; GUI.color = c; st.Draw(r, false, false, false, false); GUI.color = g; }
        // Yuvarlak duraklat düğmesi (kare "II" yazılı düğme yerine): koyu disk + ince halka + iki çubuk; ≥ 44 pt (BH).
        bool DuraklatDugme(Rect r, bool dolu = false)   // dolu: derste ray ve kartla aynı yüzey
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            // 2026-11-07 (AD5): saf siyah disk yerine menü haplarının mor-kahvesi (#1A1221 %78) + ince halka (üst hap diliyle aynı)
            Tex(r, disk, new Color(27 / 255f, 35 / 255f, 64 / 255f, dolu ? .95f : bas ? .92f : .78f)); if (dolu) Tex(r, ringK, DERS_KENAR);   // 2026-11-22 Stadyum Pop: mürekkep #1B2340 Tex(r, ringK, new Color(1, 1, 1, .22f));
            float cw = r.width * .11f, chh = r.height * .36f, cx = r.center.x, cy = r.center.y - chh / 2;
            Fill(new Rect(cx - cw * 1.6f, cy, cw, chh), Color.white); Fill(new Rect(cx + cw * .6f, cy, cw, chh), Color.white);
            bool b = GUI.Button(r, GUIContent.none, GUIStyle.none); if (b) Olcum.Dugme("duraklat", null); return b;
        }
        // Online maçtan çık düğmesi: duraklat diskinin aynısı, içinde çarpı (iki çapraz çubuk); ≥ 44 pt (BH).
        public bool cikSor;
        bool CikDugme(Rect r)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            Tex(r, disk, new Color(27 / 255f, 35 / 255f, 64 / 255f, bas ? .92f : .78f));
            float cw = r.width * .1f, ch = r.height * .42f; var m = GUI.matrix;
            var c = new Rect(r.center.x - cw / 2, r.center.y - ch / 2, cw, ch);
            GUIUtility.RotateAroundPivot(45, r.center); Fill(c, Color.white); GUI.matrix = m;
            GUIUtility.RotateAroundPivot(-45, r.center); Fill(c, Color.white); GUI.matrix = m;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
        // Onay kartı (OtoRekCiz kalıbı): başlık, sonucu söyleyen cümle, birincil "Devam et" (yanlış dokunuş maçı bitirmesin), ikincil "Maçtan çık".
        void CikCiz()
        {
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, .45f));
            float w = Mathf.Min(rx - lx, 360 * u), x = (W - w) / 2, iw = w - 32 * u;
            if (leftWrap == null || leftWrapTaban != left) { leftWrap = new GUIStyle(left) { wordWrap = true }; leftWrapTaban = left; }
            string bas = L.T("Maçtan çıkılsın mı?"), met = L.T(Online.dereceli ? "Çıkarsan maç yenilgi sayılır ve kupa kaybedersin." : "Çıkarsan maç yenilgi sayılır.");
            var ms = Stil(leftWrap, Mathf.RoundToInt(13 * fu)); float hm = ms.CalcHeight(Ic(met), iw);
            float h = 18 * u + 28 * u + 6 * u + hm + 16 * u + BH + 8 * u + BH + 18 * u, y = Mathf.Max(top, (H - h) / 2);
            var r = new Rect(x, y, w, h); blocks.Add(r); GUI.Box(r, GUIContent.none, card);
            float yy = y + 18 * u;
            Etk(new Rect(x + 16 * u, yy, iw, 28 * u), bas, Sigdir(leftB, bas, iw)); yy += 28 * u + 6 * u;
            GUI.Label(new Rect(x + 16 * u, yy, iw, hm), met, ms); yy += hm + 16 * u;
            if (Button(new Rect(x + 16 * u, yy, iw, BH), "Devam et", true)) cikSor = false; yy += BH + 8 * u;
            if (Button(new Rect(x + 16 * u, yy, iw, BH), "Maçtan çık")) { cikSor = false; root.OnlineCik(); }
        }
        // perde: evre 0 yok, 1 kapanıyor, 2 kapalı, 3 açılıyor
        int perdeEvre; float perdeT; System.Action perdeIs; float perdeAci; float perdeMin = .15f; bool perdeAtla, perdeBek;
        public static readonly float[][] PERDE_F = { new[] { 2.6f }, new[] { .86f }, new[] { .66f }, new[] { .47f }, new[] { .30f } };
        // 2026-11-23 açılış A (yasin: "giriş splash gifiyle menü renkleri uyumsuz", seçim sayfası menu-ux-ui-2026-11-23): gün batımı
        // halkaları Stadyum Pop mavisine geçti; dış halka = menü zemini #2659BE (perde açılınca renk değişmez), içe doğru açılır,
        // merkez gökyüzü mavisi (beyaz top ve sarı "Smash" mürekkep konturla okunur). StreamingAssets/perde_N.png aynı renklerle
        // bu fonksiyonun Python eşiyle üretildi (birebir; eski renklerle karşılaştırıldı, fark ≤ 1). Renk değişirse ikisi birlikte.
        public static readonly string[,] PERDE_C = { { "#123576", "#163d82" },   // 2026-12-22 Konsept 03: ilk şerit menü zemini #123576 (perde menüyle dikişsiz)
            { "#2f69cf", "#3874d8" }, { "#4282e0", "#4d8de6" }, { "#64a3ef", "#72aef3" }, { "#a6d3ff", "#bfe0ff" } };

        // 2026-10-27 yön C (koordinatör: maç HUD'u da C'ye uysun): rakip vurgusu (skor, servis noktası, rakibin sayı yazısı ve
        // dalgası) mercan #ff7a6b yerine orkide; limon "sen" olarak kalır. Skor kutusunda (kort üstünde %70 koyu) orkide Lc −53,6
        // (büyük kalın rakam için ≥ 45 geçer; eski mercan −42 geçmiyordu), duvar üstünde −62,6. Kutlama kıvılcımlarının mercanı
        // turuncu oldu: rakip rengi kutlamada görünmesin.
        public const string RAKIP_HUD = "#E99BFF";
        // 2026-11-07 stüdyo incelemesi (AD5): maç içi "sen" de menü ve sonuç kartı gibi limon (#C9EE4B); önce forma rengiydi (varsayılan
        // mavi forma sayesinde tesadüfen tutarlıydı, forma değişince skor rengi de değişiyordu). Smaç gücü dolgusu limon, dolu turuncu.
        public const string SEN_HUD = "#C9EE4B", DOLU_HUD = "#F9D272", SOLUK_HUD = "#D6E2FF";
        // Kortta aynı anda en çok 2 yüzen yazı, öncelikli (2026-11-06 Ar-Ge 22:03 #3; eski kural: 6'ya kadar, öncelik yok). Bir
        // rallide vuruş etiketi, Aldattın!, ıska nedeni ve sayı nedeni üst üste binip topun önünü kapatıyor, en önemli bilgiyi
        // ("neden sayı kaybettim") gömüyordu. Öncelik: 3 sayı sonucu/görev > 2 Aldattın, Kurtardın, ıska nedeni, rekor > 1 vuruş
        // etiketi ve ipucu. Doluyken yeni yazı en düşüğünden (eşitse en eskisinden) düşük değilse onun yerine geçer, düşükse düşer.
        // Core zaten aynı önemdeki yazıları seyreltiyor (Match.Say); bu kural yalnız farklı kaynakların birikmesini keser.
        const int YAZI_EN_COK = 2;
        public void Say(string t, Vector3 world, Color c, float size = 1, bool sabit = false, int onem = -1)
        {
            if (string.IsNullOrEmpty(t)) return; if (onem < 0) onem = sabit ? 3 : 1;
            if (floats.Count >= YAZI_EN_COK)
            {
                int en = 0; for (int i = 1; i < floats.Count; i++) if (floats[i].onem < floats[en].onem) en = i;   // eşitte ilk (en eski) kalır
                if (onem < floats[en].onem) return;
                floats.RemoveAt(en);
            }
            floats.Add(new Float { t = t, w = world, c = c, size = size, sabit = sabit, onem = onem });
        }
        public void Ogr(string t) { ogrMsg = t; ogrMsgT = 1.8f; }
        public bool Blocks(Vector2 guiPos) { if (perdeEvre > 0) return true; foreach (var r in blocks) if (r.Contains(guiPos)) return true; return false; }
        // 2026-11-13 (inceleme 12:05 #1): maç sonu skor halkalarında iki genel kişi simgesi yerine iki portre (Dolap'ta kurduğun
        // karakter zafer anında görünür). Portreler maç başında, perde arkasında alınır: Portre ilk kez çizerse kamera render'ı
        // sonuç kartının açıldığı kareye değil perdenin arkasına düşer, OnGUI her karede anahtar dizgisi kurmaz.
        Texture portreBen, portreRk;
        Texture kayipPoz;   // 2026-12-22 Konsept 03 bitiş: mağlubiyet kartında oyuncunun kendi karakteri, sakin soluklanma pozu (Kahraman.Poz.Kayip, yalnız önbellekten)
        public void MacBasi()
        {
            pop[0] = pop[1] = 0; cikSor = false; cams.Clear(); hawk = null; flash = 0; floats.Clear();
            portreBen = Portre.Benim(); portreRk = root.match != null ? Portre.RakipMac(root.match.stil) : null;
        }
        public void Pop(int i) { if (!Ayar.reduce) pop[i] = 1; }   // 2026-11-11 inceleme: hareketi azaltta skor büyümez (ralli pop'u ve nabız zaten bakıyordu); renk ve sayı kalır
        [System.NonSerialized] public int macSayisiYan = -1;
        int gucEtiketBoy = -1; string gucEtiketDil; float gucEtiketW, nefesA;
        public void Flash(float a, Color c) { a *= .6f; if (Ayar.reduce) a *= .4f; if (a > flash) { flash = a; flashC = c; } }   // ×.6 (2026-11-05): tam ekran parlama büyük smaçta %50'ydi, kortu bir an siliyordu; %30 hâlâ "vurdum" der
        public void Hawk(float x, float y, bool icerde, int cm, bool serve)
        {
            if (hawkN < 0) hawkN = PlayerPrefs.GetInt(HAWK_N, 0);
            bool bas = hawkN < 3; if (bas) PlayerPrefs.SetInt(HAWK_N, ++hawkN);
            // 2026-11-16 inceleme (fikir 17:05 #7): kıl payı top sayı anına (sevinç, skor nabzı) denk gelir; HawkV tek örnek yeniden
            // kullanılır, karar yazısı burada bir kez kurulur (HawkCiz 1,1 sn boyunca her OnGUI olayında birleştiriyordu).
            var h = hawkHavuz ?? (hawkHavuz = new HawkV()); h.x = x; h.y = y; h.t = 0; h.icerde = icerde; h.cm = cm; h.serve = serve; h.baslik = bas;
            h.yazi = L.T(icerde ? "İÇERİ" : "DIŞARI") + " · " + cm + " cm"; hawk = h;
        }
        // Tribün flaşları (HTML M.cams): sayı kazanınca 26 küçük flaş ekranın üst bandında, .5 sn.
        public void Kamera() { for (int k = 0; k < 26; k++) cams.Add(new Vector3(Random.value, 8 + Random.value * 48, -Random.value * .6f)); }
        float konfetiT = -1; public void Konfeti() { konfetiT = 0; }
        bool bosalt; float hazirT = -1; const int AKICI_KARE = 8; const float AKICI_AZAMI = 2f;
        public void Perde(System.Action ortunce) { perdeIs = ortunce; perdeEvre = 1; perdeT = 0; perdeMin = .15f; perdeAtla = false; perdeAcilis = false; acilisBek = 0; }
        // Açılış perdesi (HTML perde({kapali:true, min:.6})): oyun kapalı perdeyle açılır, vuruş sesleri hazırlanınca kalkar;
        // hazırken dokunuş beklemeyi kısaltır.
        public void Acilis() { perdeEvre = 2; perdeT = 0; hazirT = -1; acilisIyi = 0; perdeIs = null; perdeMin = .6f; perdeAtla = false; perdeAcilis = true; acilisBek = 0; perdeAci = 0; acilisSpin = 0; acilisT0 = Time.realtimeSinceStartup; acilisAcT = acilisSonT = -1; if (root != null && root.fx != null) root.fx.Isit(); }
        public bool PerdeKapali { get { return perdeEvre == 1 || perdeEvre == 2; } }
        // Açılış perdesi kapalıyken (disk bütün ekranı örter, iOS'ta üstünde yerel perde de var) arkadaki maç sahnesi ilk ACILIS_CIZIM karede çizilir:
        // gölgelendiriciler ve dokular yüklensin, perde açılırken takılma olmasın. Sonraki karelerde sesler ve harfler hazırlanır, sahneyi kimse görmez.
        // Eskiden her karede çiziliyordu (2026-12-31 bulut ölçümü: açılışın yarısından çoğu). Perde açılmaya başlayınca sahne yine çizilir.
        const int ACILIS_CIZIM = 4; int acilisCizim;
        public int DeneEvre { get { return perdeEvre; } } static readonly bool eskiPerde = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bseski") >= 0;
        public bool SahneOrtuk() { return !eskiPerde && perdeAcilis && perdeEvre == 2 && perdeSabit < 0 && ++acilisCizim > ACILIS_CIZIM; }   // karede bir kez (UiKok.Update)
        // UI Toolkit menüsü için (UiKok): perde var mı, ne kadar örtüyor (0..1; menü 1 − örtü opaklıkla solar), dokunuşla
        // beklemeyi kısalt. Perdenin çizimiyle aynı eğriler.
        public bool PerdeVar { get { return perdeEvre > 0; } }
        public float PerdeOrtu
        {
            get
            {
                if (perdeEvre == 2) return 1; if (perdeEvre == 0) return 0;
                float sc, al; DiskOlcek(out sc, out al); return Ayar.reduce ? al : sc;   // menü diskin örttüğü kadar solar (HTML: disk menünün üstünde)
            }
        }
        public void PerdeAtla() { if (perdeEvre == 2) perdeAtla = true; }
        // Menü içeriğinin kapanışta aşağı kayması (perde v2'den kaldı; HTML perdesinde kayma yok, 2026-10-29'dan beri hep 0).
        public float PerdeKayma { get { return 0; } }
        // Uçan topun çıkış noktası (ekran pikseli, IMGUI düzeni: sol üst köşe): OYNA'ya basılınca UiKok yazar; yoksa alt orta.
        public void PerdeKaynak(Vector2 guiNokta) { perdeKaynak = guiNokta; kaynakVar = true; }
        // Sayı kazanınca üç kıvılcım patlaması 120 ms arayla ekranın üst üçte birinde (HTML burst ×3, 22 parça, 260 px/sn)
        float kivT = -1; public void SayiKivilcim() { kivT = 0; }

        // GUILayout kullanılmıyor (her şey Rect ile): Layout geçişi atlanır, OnGUI karede bir kez az çalışır (2026-10-26, §7.2).
        void Awake() { useGUILayout = false; Font.textureRebuilt += AtlasYenilendi; }
        void OnDestroy() { Font.textureRebuilt -= AtlasYenilendi; }
        // Gizli FPS katmanında "font atlası n": dinamik TTF glif atlası yeniden kurulduysa TF ekran görüntüsünde görünsün (2026-11-11).
        static int atlasN; static void AtlasYenilendi(Font f) { atlasN++; }
        public static int AtlasN { get { return atlasN; } }   // ekran turu perf: sayı anı/maç sonu bölümlerinde yeniden kurulum sayısı

        void Update()
        {
            float d = EkranTuru.HudDt > 0 ? EkranTuru.HudDt : Time.unscaledDeltaTime; for (int i = floats.Count - 1; i >= 0; i--) { floats[i].a += d; if (floats[i].a > 1.2f) floats.RemoveAt(i); }
            if (ogrMsgT > 0) ogrMsgT -= d;
            ralliPop = Mathf.Max(0, ralliPop - d * 4); pop[0] = Mathf.Max(0, pop[0] - d * 3); pop[1] = Mathf.Max(0, pop[1] - d * 3); flash = Mathf.Max(0, flash - d * 3f);
            for (int i = cams.Count - 1; i >= 0; i--) { var c = cams[i]; c.z += d; cams[i] = c; if (c.z > .5f) cams.RemoveAt(i); }
            if (hawk != null) { hawk.t += d; if (hawk.t > 1.5f) hawk = null; }
            if (konfetiT >= 0) { int once = Mathf.FloorToInt(konfetiT / .13f); konfetiT += d; int sonra = Mathf.FloorToInt(konfetiT / .13f); if (sonra > once && once < 6) root.fx.KonfetiEkran(root.cam.ScreenToWorldPoint(new Vector3(Screen.width * (.12f + Random.value * .76f), Screen.height * (.72f + Random.value * .2f), 6)), 14); if (konfetiT > 1) konfetiT = -1; }
            if (kivT >= 0)
            {
                int once = kivT <= 0 ? -1 : Mathf.FloorToInt(kivT / .12f); kivT += d; int sonra = Mathf.FloorToInt(kivT / .12f);
                for (int k = once + 1; k <= sonra && k < 3; k++) { var p = root.cam.ScreenToWorldPoint(new Vector3(Screen.width * (.3f + Random.value * .4f), Screen.height * .7f, 6)); root.fx.KonfetiEkran(p, 6); }   // 22 parça ve .2–.8 genişlik idi (2026-11-05): her sayıda rakibin üstü yıldızla doluyordu; 14 parça, orta bant
                if (kivT > .3f) kivT = -1;
            }
            if (Ayar.fps) FpsOlc();
            SonucZaman();
            PerdeTick(d);
        }
        // ---- gizli kare hızı göstergesi (HTML FPS): üst satır son 1 sn, alt satır o ekranın toplamı; ekran değişince sıfırlanır.
        // Metin geliştirici içindir, çevrilmez (HTML ile aynı).
        // 2026-11-16 inceleme (fikir 17:05 #3): ölçer kendi çöpünü üretmesin (gözlemci etkisi). Pencere sabit halka tampon
        // (240 kare = 1 sn @ 120 Hz + pay; RemoveAt(0) kaydırması yoktu), stil tiny değişince bir kez kurulur (her OnGUI olayında
        // new GUIStyle idi), yazı 500 ms'de bir. Takılmanın nedeni ayrışsın diye GC sayısı (10 sn pencere) ve yönetilen yığın eklendi.
        const int FPS_HALKA = 240; readonly Vector2[] fpsK = new Vector2[FPS_HALKA]; int fpsBas, fpsSay; GUIStyle fpsSt, fpsStKaynak;
        int gcSon = -1; float gcT0; int gcPencere; string fpsEk = "", fpsYazi = ""; int fpsN, fpsTak; float fpsT, fpsEn, fpsYaz; bool macBitti = true; int macN, macTak, macYavas; float macT, macEn;
        string FpsEkran()
        {
            if (perdeEvre > 0) return "Perde"; if (root.ekran == Ekran.Bitti) return "Maç sonu"; if (root.ekran == Ekran.Oyun) return root.paused ? "Duraklatma" : "Maç";
            return root.ui != null ? root.ui.FpsAdi : "Menü";
        }
        void FpsOlc()
        {
            float now = Time.realtimeSinceStartup * 1000, d = Time.unscaledDeltaTime * 1000; string ek = FpsEkran();
            // 2026-12-28 telefonda kısa ölçüm: bölüm sayaçları duraklatınca ve maç bitince sıfırlanıyordu, maçın sayıları maç sürerken fotoğraflanmadıkça kayboluyordu.
            // "Son maç" maç boyunca birikir (duraklatma ve perde sayılmaz) ve yeni maça kadar ekranda kalır: maçtan sonra tek ekran görüntüsü yeter.
            bool macta = perdeEvre == 0 && root.ekran == Ekran.Oyun && !root.paused; if (macta && macBitti) { macBitti = false; macN = macTak = macYavas = 0; macT = macEn = 0; } if (root.ekran != Ekran.Oyun) macBitti = true;
            if (macta && d > 0 && d < 1000) { macN++; macT += d; if (d > 50) macTak++; if (d > 25) macYavas++; if (d > macEn) macEn = d; }
            if (ek != fpsEk) { fpsEk = ek; fpsN = fpsTak = 0; fpsT = fpsEn = 0; }
            if (d > 0 && d < 1000) { if (fpsSay == FPS_HALKA) { fpsBas = (fpsBas + 1) % FPS_HALKA; fpsSay--; } fpsK[(fpsBas + fpsSay++) % FPS_HALKA] = new Vector2(now, d); fpsN++; fpsT += d; if (d > 50) fpsTak++; if (d > fpsEn) fpsEn = d; }
            while (fpsSay > 0 && fpsK[fpsBas].x < now - 1000) { fpsBas = (fpsBas + 1) % FPS_HALKA; fpsSay--; }
            int gc = System.GC.CollectionCount(0); if (gcSon < 0 || now - gcT0 > 10000) { gcPencere = gcSon < 0 ? 0 : gc - gcSon; gcSon = gc; gcT0 = now; }
            if (now - fpsYaz > 500)
            {
                fpsYaz = now; float en = 0; int tak = 0; for (int i = 0; i < fpsSay; i++) { var q = fpsK[(fpsBas + i) % FPS_HALKA]; if (q.y > en) en = q.y; if (q.y > 50) tak++; }
                fpsYazi = fpsSay + " fps · en uzun " + Mathf.RoundToInt(en) + " ms · takılma " + tak + "\n" + ek + ": ort " + (fpsT > 0 ? Mathf.RoundToInt(fpsN / (fpsT / 1000)) : 0) + " fps · en uzun " + Mathf.RoundToInt(fpsEn) + " ms · takılma " + fpsTak + " · " + Mathf.RoundToInt(fpsT / 1000) + " sn"
                    + "\nGC " + gcPencere + "/10 sn · yığın " + (System.GC.GetTotalMemory(false) >> 20) + " MB";
                if (root.ekran == Ekran.Oyun || root.ekran == Ekran.Bitti) fpsYazi += "\n" + GameRoot.KaydirmaOlc.Ozet() + " · font atlası " + atlasN + " · ısı " + Kalite.Isil;
                if (macT > 5000) fpsYazi += "\nSon maç: ort " + Mathf.RoundToInt(macN / (macT / 1000)) + " fps · en uzun " + Mathf.RoundToInt(macEn) + " ms · " + Mathf.RoundToInt(macT / 1000) + " sn\n25 ms üstü " + macYavas + " · takılma " + macTak + " · ısı " + Kalite.Isil;
                // 2026-11-08 (inceleme turu): açılış süresi yalnız CI ekran turunda (Linux yazılım render'ı) ölçülüyordu; iPhone'daki
                // gerçek değer FPS ekran görüntüsüyle gelsin. İlk sayı motor başlangıcından menünün tam açılmasına (realtimeSinceStartup),
                // parantez içi Unity perdesinin kapalı kaldığı süre. 3 sn üstündeyse hakem/vitrin modellerini ertelemek ayrı iş.
                if (acilisSonT > 0) fpsYazi += "\nAçılış " + acilisSonT.ToString("F1") + " sn (perde " + (acilisAcT > 0 && acilisT0 >= 0 ? (acilisAcT - acilisT0).ToString("F1") : "?") + " sn)";
            }
        }
        public void FpsAc(bool on) { Ayar.fps = on; Ayar.Kaydet(); fpsBas = fpsSay = 0; gcSon = -1; fpsEk = ""; fpsYazi = ""; Yerel.Hap("tick"); }
        void FpsCiz()
        {
            if (!Ayar.fps || fpsYazi == "") return;
            if (fpsSt == null || fpsStKaynak != tiny) { fpsStKaynak = tiny; fpsSt = new GUIStyle(tiny) { alignment = TextAnchor.UpperLeft, font = fKalin, wordWrap = false }; }
            var st = fpsSt;
            var sz = st.CalcSize(Ic(fpsYazi)); var r = new Rect(Mathf.Max(safe.xMin, 0) + 6 * u, top + 80 * u, sz.x + 12 * u, sz.y + 6 * u);
            Fill(r, new Color(27 / 255f, 35 / 255f, 64 / 255f, .8f)); var o = GUI.color; GUI.color = Kit.Hex("#C9EE4B"); GUI.Label(new Rect(r.x + 6 * u, r.y + 3 * u, sz.x + 4, sz.y), fpsYazi, st); GUI.color = o;
        }
        void PerdeTick(float d)
        {
            if (perdeEvre == 0) return; if (perdeAcilis && perdeEvre == 3) d = 1 / 30f;
            Kalite.Hareket();   // perde ve açılış süresince menü tarafında da yüksek kare hızı (Kalite)
            if (perdeSabit >= 0) { perdeT = perdeSabit; TopPozYaz(); return; }   // ekran turu: kare dondurulmuş (PerdeKare)
            perdeT += d; perdeAci += d * 1.2f;
            // Yerel açılış perdesi (2026-10-30, yasin "splash gifi ilk açıldığı andan itibaren başlamalı"; BirdieAcilis.mm): iOS
            // perdesi motor açılmadan döner; açıkken açı onun süresinden yazılır (aynı 1,2 rad/sn), Unity perdesi kesintisiz
            // (< 50 ms) 6 kare çizince ya da perde açılmaya başlarken kaldırılır. Altında birebir aynı görüntü olduğu için devir
            // görünmez; ilk karelerin takılması (doku üretimi, motorun ısınması) yerel perdenin arkasında kalır.
            // 2026-10-31 akşam: yerel perde artık kapalı evrenin tamamında üstte kalır (önceden 6 akıcı karede kalkıyordu; sonraki
            // takılmalar Unity perdesinde görünüyordu) ve Unity perdeyi açmaya başladığı karede kalkar. Maça geçişte de kullanılır.
            float ys = Yerel.AcilisSure();
            // Açılış saati: yerel perde açıkken onun süresi (spin onunla aynı anda görünür), sonra kare süresiyle sürer.
            if (perdeAcilis) acilisSpin = ys >= 0 ? ys : acilisSpin + Mathf.Min(d, .05f);
            // Ad "Smash"ı otururken kısa titreşim (AdCiz). Yalnız vuruş anını 50 ms içinde yakalayan karede: motor geç açıldıysa
            // ya da kare uzun sürdüyse geç gelen titreşim görüntüden kopar, hiç gelmemesi daha iyi. Hareketi azaltta darbe yok.
            if (perdeAcilis && !adVurdu && acilisSpin >= AD_VURUS) { adVurdu = true; if (acilisSpin - AD_VURUS < .05f && !Ayar.reduce && !adYok) Yerel.Hap("hit"); }
            if (ys >= 0)
            {
                if (!Ayar.reduce) perdeAci = ys * 1.2f;
                if (perdeEvre != 2) Yerel.AcilisBitir();
            }
            if (perdeEvre == 1 && perdeT >= (Ayar.reduce ? .2f : .45f))
            {
                perdeEvre = 2; perdeT = 0; acilisIyi = 0; hazirT = -1;
                Yerel.PerdeGoster(perdeAci, .6f, L.T("Hazırlanıyor…"), Ayar.YaziK);
                if (perdeIs != null) { perdeIs(); perdeIs = null; bosalt = true; isitBekle = true; if (root.fx != null) root.fx.Isit(); root.SahneIsitBasla(); }
            }
            else if (perdeEvre == 2)
            {
                // 2026-10-31 (Unity incelemesi Y1): oyun tek sahnede yaşıyor ve koddan üretilen malzeme/doku/mesh hiç
                // boşaltılmıyordu (figür yeniden kurulumu, Dolap, eski efektler). Perde kapalıyken, maç kurulduktan bir kare
                // sonra (Destroy kare sonunda işlenir) kullanılmayanlar boşaltılır; olası takılma perdenin arkasında kalır.
                if (bosalt) { bosalt = false; Resources.UnloadUnusedAssets(); }
                // HTML perde 'kapali': sesler hazır değilse bekler (8 sn sonra yine açılır); .6 sn'den uzun beklemede dönen top
                bool hazir = (root.Hazir() && !isitBekle && harfSira.Count == 0 || perdeT > 8) && !root.SahneIsiniyor;   // 2026-12-25: tekrar ve sevinç sahnesinin dört karelik ısıtması da perdenin altında biter
                perdeBek = !hazir && perdeT > .6f;
                float min = Ayar.reduce && perdeMin < .5f ? .05f : perdeMin;
                // Akıcılık kapısı: perde ancak son AKICI_KARE kare 25 ms'nin altındaysa açılır (maç kurulumu, ilk gölgelendirici
                // derlemesi, boşaltma perdenin arkasında biter; açılış animasyonu takılmaz). Yavaş cihaz kapıyı hiç geçemezse
                // hazır olduktan AKICI_AZAMI sn sonra yine açılır.
                if (hazir && hazirT < 0) hazirT = perdeT;
                bool akici = acilisIyi >= AKICI_KARE || perdeSabit >= 0 || (hazirT >= 0 && perdeT - hazirT > AKICI_AZAMI);
                bool sure = perdeAcilis && !Ayar.reduce ? acilisSpin >= ACILIS_EN_AZ : perdeT >= min;
                if (hazir && akici && (sure || perdeAtla)) { perdeEvre = 3; perdeT = 0; perdeBek = false; Yerel.AcilisBitir(); if (perdeAcilis) acilisAcT = Time.realtimeSinceStartup; }
            }
            else if (perdeEvre == 3 && perdeT >= (Ayar.reduce ? .25f : .35f)) { perdeEvre = 0; kaynakVar = false; if (perdeAcilis && acilisSonT < 0) acilisSonT = Time.realtimeSinceStartup; if (perdeAcilis) AdBirak(); }
            if (perdeEvre != 2) perdeBek = false;
            TopPozYaz();
        }

        // Perde arkası ısıtma (2026-11-12, yasin: "kasma efektini hiçbir yerde istemiyoruz"): maç perdesi kapalıyken bir kez.
        // (1) Maç sonu kartının stilleri ve kutu dokuları, kartın ilk açılışındaki ölçekle (sigK = 1) kurulur; kart zafer sevinci
        //     sırasında açıldığında yeniden çizim yok (Over'daki hesapla aynı formül).
        // (2) Yazı tipi harfleri. Unity 6'da OnGUI yazısı TextCore ile çizilir: bir yazı tipinde ilk kez geçen harf atlasa çizilir, harf aralığı
        //     (kerning) tablosu da o karede getirilir. 2026-12-25 ölçümü (r1051, aynı maç iki kez; yasin: "Kasma, donma, crash. İstemiyoruz."):
        //     ilk "SMASH!", "243 km/h", "OUT · 13 cm" yazılarının karesinde 1–3,3 MB ayrılıyor, çöp toplama sıklaşıyordu. Eski ısıtma
        //     (Font.RequestCharactersInTexture) yalnız eski yazı motorunun atlasını dolduruyordu, işe yaramıyordu. Harfler artık önceden
        //     aynı yoldan bir kez üretilir (HarfIsit); boy fark etmez, TextCore harfi tek boyda tutar.
        // GUI.skin yalnız OnGUI'de geçerli olduğu için perdeIs'ten değil, perde kapalıyken ilk Repaint'te çağrılır.
        bool isitBekle;
        const string ISIT_HARF = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZQWXabcçdefgğhıijklmnoöprsştuüvyzqwx0123456789!?.,:·–-+×%/'’“”() ÆØÅæøåÉé";
        // Maçta yüzen yazılar (Core Match.Say, GameRoot hud.Say), tekrar şeridi ve maç sonu kartı: Asya dillerinde binlerce harf ısıtılmaz,
        // yalnız bu sözlerde ve bu maçın adlarında (GameRoot.IsitSoz) geçenler. Latin dillerinde harfler ISIT_HARF'te zaten var.
        static readonly string[] ISIT_SOZ = { "SMAÇ!", "SIÇRAYARAK SMAÇ", "BACKHAND SMAÇ", "FİLE VURUŞU", "AKIŞ", "Akış bitti", "Tam orta", "Backhand, tam orta", "Aldattın!", "Okudun!", "Bekliyordum!", "Hızlanıyor",
            "Kaçtı", "Dışarı", "Dışarı! Bıraktın, sayı senin", "Fileye takıldı", "File bandı!", "Bandı sıyırdı!", "Rakip fileye taktı", "Rakip servis hatası", "Servis hatası", "Flick servis!", "Drive düellosu!", "Uzandın!",
            "Duvar uzanışı!", "Zor kurtardı", "Sıyırdın", "Rakip yoruldu!", "Kurtardın!", "Geri döndün!", "Yerindesin", "Koşu yardımı", "Smaç hazır!", "Yeni rekor!", "Çift sayı!", "Smaç", "Sen", "Rakip",
            "TEKRAR", "{0} vuruşluk ralli", "Geçmek için dokun", "@Galibiyet", "Geri dönüş", "Kıl payı", "Bu sefer rakip aldı", "Çok yakındı", "Fark yalnız 1 sayı.", "Fark yalnız 2 sayı.", "Kazan", "Rakip ≤ {0}",
            "Seviye atladın", "Sv {0}", "Ayrıntılar", "Ana menü", "Sıradaki", "Tekrar dene", "Rövanş", "Bir maç daha", "Hızlı maç", "Günün maçı", "Tüy", "Toplam {0}", "Reklam ödülü", "Seviye ödülü +{0} Tüy", "Açıldı: {0}", "Başarım: {0}",
            "En uzun ralli", "Mükemmel", "Rakip yetişemedi", "Aldatma", "File vuruşu", "Uzanma", "Tepeden", "Split step",
            // 2026-12-28 (yasin: "Akıcılık … performans konusunda dorun olmaması gerekşyor"): sonradan eklenen sayı, uyarı ve derece yazıları listede yoktu;
            // Japonca, Korece, Çince ve Taycada ilk görünüşlerinde harf tablosu maçın ortasında dolup tek karede ~0,9 MB ayırıyordu (r1401).
            // Maçta ya da maç sonunda çıkan YENİ yazı buraya da eklenir. Sona eklenir: sıra kısa kalırsa sık görülenler önce hazır olur.
            "SMAÇ SAYISI", "SIÇRAYARAK SMAÇ SAYISI", "DROP SAYISI", "FİLE ÖNÜ SAYISI", "Son sayı kazanır", "Uzatma: 2 fark gerekiyor", "Kıl payı!", "Karşıladın", "Hedefte! ★",
            "Geç kaldın: topun altına gir", "Tüy hâlâ dönüyordu: durulunca vur", "Nefes al: clear at", "3 smaçı karşıla", "Patron provası", "{0}/3 yıldız", "Hedefin hazır", "Nefes", "Yorgun",
            "Sonucu paylaş", "İmza vuruşu", "Yerleşme maçı {0}/{1}", "Ligin belli oldu: {0}", "Ligin {0} maç sonra belli olur", "{0} ligine {1} kupa", "{0} kademesine çıktın", "Terfi", "En üst lig", "kupa",
            "Yukarı kaydır: yavaş kısa · hızlı uzun", "Dokun: oraya koş · Top parlayınca kaydır", "baş üstü: hızlı kaydır = smaç", "file üstü: hızlı kaydır", "Süre dolunca servis kendiliğinden atılır",
            "Antrenör: ", "En hızlı smaç", "Fileyi {0} cm geçti", "Dip çizgiye {0} m", "Ayrıntıları gizle", "Antrenman: {0}",
            // kayıp kartı (#426): neden ve çare cümleleri (Ozet.Ipucu), ilerleme ve hedef satırları
            "Rövanşa dön", "Rövanşa dön · {0}", "Geçen sefer {0}, bu sefer {1}.", "Kupaya 1 galibiyet kaldı", "Kupaya {0} galibiyet kaldı", "Açılacak görev sandığı var", "Görev sandığı", "Hedef: {0}", "Maç sayısı", "Rakibin maç sayısı", "{0} ligine indin", "{0} kademesine indin · lig tabanın korunur",
            "Smaç {0} kez fileye ya da dışarı gitti: topu önünde ve yüksekte karşıla, çizginin biraz içine vur.", "Clear {0} kez fileye ya da dışarı gitti: yüksek vur, dip çizginin biraz önüne düşür.",
            "Drop {0} kez fileye ya da dışarı gitti: yavaş vur, file bandını rahat aşsın.", "File öldürme {0} kez fileye ya da dışarı gitti: topu bandın üstündeyken kısa ve aşağı vur.",
            "Drive {0} kez fileye ya da dışarı gitti: omuz hizasında düz vur, kenar çizginin içine yönel.", "Lift {0} kez fileye ya da dışarı gitti: alttan yüksek kaldır, dip çizginin önüne düşür.",
            "Push {0} kez fileye ya da dışarı gitti: yumuşak it, orta sahaya düşür.", "Blok {0} kez fileye ya da dışarı gitti: raketi sabit tut, topu file önüne bırak.",
            "İmza vuruşu {0}: {1}.", "{0} vuruşun dışarı gitti: çizgiden biraz içeriye nişan al.",
            "{0} smaçla sayı topladı: biraz geride bekle, smaçı karşılamaya hazır ol.", "{0} file önüne bıraktı: vurduktan sonra ortaya dön, öne erken çık.",
            "Dışarı gidecek topu bırak: sayı senin olur.", "Top parlayınca topun tam üstünden geç: mükemmel vuruş gelir.",
            "Uzun rallide nefesini clear ile topla.", "Rakibin {0} topu kortuna düştü: vurduktan sonra ortaya dön, topu erken karşıla." };
        // Isınan harfler yazı tipi başına tutulur: ikinci maçta yalnız yeni harf (rakibin adı gibi) kalır. Sıra menü durağanken karede bir parça
        // işlenir; kalan varsa perdenin altında, karede ISIT_MS kadar. Perde sıra bitince açılır. CalcSize çizmez ama metni üretir: harf
        // atlasa ve harf aralığı tablosuna o anda girer, ekranda hiçbir şey görünmez.
        static readonly Dictionary<Font, HashSet<char>> isinan = new Dictionary<Font, HashSet<char>>(); readonly Queue<KeyValuePair<Font, string>> harfSira = new Queue<KeyValuePair<Font, string>>();
        const int HARF_PARCA = 8; const float ISIT_MS = 10; string harfDil; GUIStyle harfSt; readonly System.Diagnostics.Stopwatch harfSure = new System.Diagnostics.Stopwatch(); public string HarfTani = "";
        int harfN, harfKare; float harfTop, harfEn;
        void HarfSirala()
        {
            harfDil = Ayar.dil; var sb = new System.Text.StringBuilder(ISIT_HARF); foreach (var s in ISIT_SOZ) sb.Append(L.T(s)); foreach (var s in Ustalik.AD) sb.Append(L.T(s)); foreach (var s in Ustalik.KADEME_AD) sb.Append(L.T(s)); sb.Append(root.IsitSoz()); var t = new System.Text.StringBuilder();
            foreach (var f in new[] { fSiyah, fKalin, fYari, fBaslik })
            {
                if (f == null) continue; HashSet<char> var_; if (!isinan.TryGetValue(f, out var_)) isinan[f] = var_ = new HashSet<char>(); t.Length = 0;
                for (int i = 0; i < sb.Length; i++) if (var_.Add(sb[i])) t.Append(sb[i]);
                for (int i = 0; i < t.Length; i += HARF_PARCA) harfSira.Enqueue(new KeyValuePair<Font, string>(f, t.ToString(i, Mathf.Min(HARF_PARCA, t.Length - i))));
            }
        }
        void HarfIsit(float ms)
        {
            harfSure.Restart(); float t0 = 0; harfKare++;
            do
            {
                var h = harfSira.Dequeue(); if (h.Key == null) continue;
                if (harfSt == null) harfSt = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = false, richText = false }; harfSt.font = h.Key; harfSt.CalcSize(Ic(h.Value));
                float t1 = (float)harfSure.Elapsed.TotalMilliseconds; harfN++; harfTop += t1 - t0; harfEn = Mathf.Max(harfEn, t1 - t0); t0 = t1;
            } while (harfSira.Count > 0 && t0 < ms);
            if (harfSira.Count == 0) HarfTani = harfN + " parça · " + harfKare + " kare · toplam " + harfTop.ToString("F0") + " ms · en uzun parça " + harfEn.ToString("F1") + " ms";
        }
        public int HarfKalan { get { return harfSira.Count; } }
        void PerdeIsit()
        {
            try
            {
                float s = Mathf.Min(W / 390f, H / 844f), kt = W / H < .62f ? Mathf.Max(s, 11f / 12f * W / 375f) : s, k = kt * Ayar.YaziK; YayinStil(s, k);
                HarfSirala();
            }
            catch (System.Exception e) { Debug.LogWarning("PerdeIsit: " + e.Message); }
        }

        // D4 (2026-10-31): Styles() boyut/yazı ölçeği her değiştiğinde 7 yeni 1×1 doku açıyor, eskileri yok etmiyordu. Renk başına bir doku.
        static readonly Dictionary<Color, Texture2D> solidler = new Dictionary<Color, Texture2D>();
        static Texture2D Solid(Color c) { Texture2D t; if (solidler.TryGetValue(c, out t) && t != null) return t; t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); solidler[c] = t; return t; }
        // Stadyum Pop basılabilir yüzeyler (2026-12-19): [0] ikincil (--cam2 + kontur), [1] ikincil basılı (--cam3), [2] birincil/seçili
        // sarı, [3] sarı basılı, [4] pasif, [5] kart (lacivert --navy .92, konturusuz). Alanlarda tutulur (UnloadUnusedAssets, YayinStil notu);
        // u değişince yeniden çizilir, eskiler yok edilir.
        static readonly Color POP_IKINCIL = new Color(43 / 255f, 88 / 255f, 174 / 255f, .96f), POP_BASILI = new Color(31 / 255f, 74 / 255f, 156 / 255f, .97f),   // 2026-12-22 Konsept 03: menünün düz ikincil düğmesi (#2B58AE / #1F4A9C)
           
            POP_KONTUR = new Color(20 / 255f, 36 / 255f, 79 / 255f, .92f), POP_PASIF = new Color(22 / 255f, 52 / 255f, 128 / 255f, .9f), POP_SARI_BAS = new Color(1, 214 / 255f, 102 / 255f);
        Texture2D[] popT; int popR, popKartR; float popK, popA, popA5, popU = -1;
        void PopDokular()
        {
            if (popT != null && Mathf.Abs(popU - u) < .001f && System.Array.TrueForAll(popT, t => t != null)) return;
            if (popT != null) foreach (var t in popT) if (t != null) Destroy(t);
            popU = u; popR = Mathf.Max(4, Mathf.RoundToInt(12 * u)); popKartR = Mathf.Max(4, Mathf.RoundToInt(16 * u)); popK = Mathf.Max(1.5f, 2 * u); popA = Mathf.Max(3, 4 * u); popA5 = Mathf.Max(3.5f, 5 * u);
            popT = new[] {
                Ikonlar.Tiknaz(popR, POP_IKINCIL, POP_KONTUR, popK, popA), Ikonlar.Tiknaz(popR, POP_BASILI, POP_KONTUR, popK, popA),
                Ikonlar.Tiknaz(popR, A_TURUNCU, A_CTA_MUREKKEP, popK, popA5), Ikonlar.Tiknaz(popR, POP_SARI_BAS, A_CTA_MUREKKEP, popK, popA5),
                Ikonlar.Tiknaz(popR, POP_PASIF, new Color(POP_KONTUR.r, POP_KONTUR.g, POP_KONTUR.b, .6f), popK, popA),
                Ikonlar.Kutu(popKartR, new Color(A_NAVY.r, A_NAVY.g, A_NAVY.b, .92f), new Color(1, 1, 1, 0), 0) };
        }
        static void PopDurum(GUIStyle st, Texture2D normal, Texture2D basili, Color yazi)
        {
            st.normal.background = st.hover.background = st.focused.background = st.onNormal.background = st.onHover.background = normal;
            st.active.background = st.onActive.background = basili;
            st.normal.textColor = st.hover.textColor = st.active.textColor = st.focused.textColor = st.onNormal.textColor = st.onHover.textColor = st.onActive.textColor = yazi;
        }
        void Styles()
        {
            float nu = Mathf.Min(Screen.height / 640f, Screen.width / 340f), nf = nu * Ayar.YaziK; if (big != null && Mathf.Abs(nu - u) < .001f && Mathf.Abs(nf - fu) < .001f && stilDil == Ayar.dil) return; u = nu; fu = nf; stilDil = Ayar.dil; StilSifirla(); // eski boyutun önbelleği yeni tabanla karışmasın
            FontYukle(); Ikonlar.Hazirla();
            big = new GUIStyle(GUI.skin.label) { font = fSiyah, fontSize = Mathf.RoundToInt(32 * fu), alignment = TextAnchor.MiddleCenter, wordWrap = true };
            mid = Stil(big, Mathf.RoundToInt(19 * fu));
            small = new GUIStyle(big) { font = fYari, fontSize = Mathf.RoundToInt(13 * fu) };
            tiny = Stil(small, Mathf.RoundToInt(11 * fu));
            left = new GUIStyle(small) { alignment = TextAnchor.UpperLeft }; leftB = new GUIStyle(left) { font = fKalin, fontSize = Mathf.RoundToInt(15 * fu) };
            // 2026-12-19 (gelişim belgesi #1, yasin "Hepsini paralel bitir"): maç içi düğmeler (öğretici kartı i/?/Bitir/Antrenmanı geç,
            // online "Maçtan çık" onayı) eski koyu yeşil-gri düz kareydi (#22343a), birincil eski limon (#d8ff5a), seçili çip eski camgöbeği.
            // Artık menünün basılabilir yüzeyi (USS .dugme Stadyum Pop): yuvarlak 12, mürekkep kontur 2, altı kalın 4 (birincil sarı
            // #FFC93C + mürekkep yazı, alt 5); basılınca bir ton koyu (menü :active). Kart (öğretici, mola, usta) konturusuz lacivert panel.
            PopDokular();
            int pAlt = Ikonlar.TiknazAlt(popR, popK, popA), pAlt5 = Ikonlar.TiknazAlt(popR, popK, popA5), pY = Mathf.RoundToInt(6 * u);
            btn = new GUIStyle(GUI.skin.button) { font = fKalin, fontSize = Mathf.RoundToInt(15 * fu), wordWrap = true, alignment = TextAnchor.MiddleCenter };
            btn.border = new RectOffset(popR + 2, popR + 2, popR + 2, pAlt); btn.padding = new RectOffset(pY, pY, Mathf.RoundToInt(popK) + 2, Mathf.RoundToInt(popA) + 2);
            PopDurum(btn, popT[0], popT[1], Color.white);
            btnD = new GUIStyle(btn); PopDurum(btnD, popT[4], popT[4], new Color(1, 1, 1, .55f));
            btnP = new GUIStyle(btn); btnP.border = new RectOffset(popR + 2, popR + 2, popR + 2, pAlt5); btnP.padding = new RectOffset(pY, pY, Mathf.RoundToInt(popK) + 2, Mathf.RoundToInt(popA5) + 2);
            PopDurum(btnP, popT[2], popT[3], A_CTA_MUREKKEP);
            chip = Stil(btn, Mathf.RoundToInt(13 * fu), FontStyle.Normal); chipOn = Stil(chip, -1, FontStyle.Bold);
            PopDurum(chipOn, popT[2], popT[3], A_CTA_MUREKKEP);
            card = new GUIStyle(GUI.skin.box) { border = new RectOffset(popKartR + 2, popKartR + 2, popKartR + 2, popKartR + 2) }; card.normal.background = popT[5];
            HudKutular();
            if (ring == null) { ring = Kit.RingTex(128, 5); ringK = Kit.RingTex(128, 3); glow = Kit.RadialTex(64); disk = Kit.RingTex(128, 128); bar = Solid(Color.white); }
        }

        // 2026-10-30 (yasin: "maç içi sayılardan sonra çıkan yazı alttan üstten kesik gözüküyor ... başka boyuttaki ekranlarda da
        // düzgün gözükmeli"): IMGUI etiketi kutusunun dışını kırpar. Kutular sabit (ör. 46·u) ama yazı boyu fu = u · YaziK ile ve
        // vuruş yazısının büyüme çarpanıyla (×1,6 · 1,05) büyüyor; büyük yazıda satır yüksekliği kutuyu aşıp harfin tepesi ve
        // altı kesiliyordu, iki satıra kırılan uzun yazı ise ortadan kırpılıyordu. Artık yazının gerçek yüksekliği kutudan
        // büyükse kutu hizasına göre büyür (ortalı: iki yana, üst hizalı: aşağı, alt hizalı: yukarı). Kırpılma sayısı ekran
        // turunun raporuna gider (Kirpilan).
        public static int Kirpilan;
        static Rect Sigdir(Rect r, string t, GUIStyle s)
        {
            float need = s.CalcHeight(Ic(t), r.width); if (need <= r.height + .5f) return r;
            Kirpilan++; float ek = need - r.height; var a = s.alignment;
            bool ust = a == TextAnchor.UpperLeft || a == TextAnchor.UpperCenter || a == TextAnchor.UpperRight, alt = a == TextAnchor.LowerLeft || a == TextAnchor.LowerCenter || a == TextAnchor.LowerRight;
            return new Rect(r.x, ust ? r.y : alt ? r.y - ek : r.y - ek / 2, r.width, need);
        }
        // Nunito/Baloo'da olmayan simgeler (✓ ✗ ● ○ ◆ ▸): bu yazılar o stilin varsayılan yazı tipli kopyasıyla çizilir
        // (2026-10-30: HUD Nunito'ya geçince işaretler kutu görünmesin; ✓/✗ anlamı yalnız renkte kalmasın diye işaret gerekli).
        static readonly Dictionary<GUIStyle, GUIStyle> glifSt = new Dictionary<GUIStyle, GUIStyle>();
        static GUIStyle Glif(GUIStyle s, string t)
        {
            if (s.font == null || t == null || t.IndexOfAny(GLIF) < 0) return s; GUIStyle g;
            if (!glifSt.TryGetValue(s, out g)) { g = new GUIStyle(s) { font = null, fontStyle = FontStyle.Bold }; glifSt[s] = g; } return g;
        }
        static readonly char[] GLIF = { '✓', '✗', '●', '○', '◆', '▸', '★', '▶' };
        static void Etk(Rect r, string t, GUIStyle s) { s = Glif(s, t); GUI.Label(Sigdir(r, t, s), t, s); }   // sabit boylu etiket, aynı kural
        // Simgeli yazı (2026-12-19, gelişim belgesi #1: "✓ ★ yazı glifleri"): ✓ ✗ ○ önekli satırlar Nunito'da olmayan glifi varsayılan
        // yazı tipinden çiziyordu (kalınlığı ve boyu yazıyla uyuşmuyordu). Önek, menüdeki gibi çizilmiş simgeye döner (Ikonlar.Tik,
        // Carpi, Halka: tek çizgi kalınlığı); simge yazının x-yüksekliğine ortalı, simge + yazı bir grup olarak hizalanır (§2.2).
        // Hizalama stilin kendisinden: ortalı stilde grup ortalanır, sola yaslıda simge sol kenarda. Önek yoksa düz yazı.
        static readonly Dictionary<string, string> onekSiz = new Dictionary<string, string>();
        static readonly Dictionary<GUIStyle, GUIStyle> solStil = new Dictionary<GUIStyle, GUIStyle>();
        static Texture2D OnekSimge(string t)
        {
            if (t == null || t.Length < 2 || t[1] != ' ') return null;
            switch (t[0]) { case '✓': return Ikonlar.Tik; case '✗': return Ikonlar.Carpi; case '○': return Ikonlar.Halka; default: return null; }
        }
        static string OnekSiz(string t)
        {
            string m; if (onekSiz.TryGetValue(t, out m)) return m; if (onekSiz.Count > 256) onekSiz.Clear();
            m = t.Substring(2); onekSiz[t] = m; return m;
        }
        void SimgeliYaz(Rect r, string t, GUIStyle st, Color c, Texture2D ik = null)
        {
            if (string.IsNullOrEmpty(t)) return; string m = t;
            if (ik == null) { ik = OnekSimge(t); if (ik != null) m = OnekSiz(t); }
            var g = GUI.color;
            if (ik == null) { GUI.color = c; Etk(r, t, st); GUI.color = g; return; }
            GUIStyle sl; if (!solStil.TryGetValue(st, out sl)) { sl = new GUIStyle(st) { padding = new RectOffset(0, 0, st.padding.top, st.padding.bottom) }; sl.alignment = st.alignment == TextAnchor.UpperCenter || st.alignment == TextAnchor.UpperLeft || st.alignment == TextAnchor.UpperRight ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft; sl.normal.background = sl.hover.background = sl.active.background = sl.focused.background = sl.onNormal.background = sl.onHover.background = sl.onActive.background = null; solStil[st] = sl; }
            float ikb = Mathf.Round(st.fontSize * .82f), ara = Mathf.Round(st.fontSize * .32f), satir = sl.lineHeight;
            bool orta = st.alignment == TextAnchor.MiddleCenter || st.alignment == TextAnchor.UpperCenter || st.alignment == TextAnchor.LowerCenter;
            float tw = Mathf.Min(sl.CalcSize(Ic(m)).x, r.width - ikb - ara), x0 = orta ? r.center.x - (ikb + ara + tw) / 2 : r.x + st.padding.left;
            bool ust = sl.alignment == TextAnchor.UpperLeft; float iy = ust ? r.y + sl.padding.top + (satir - ikb) / 2 : r.y + (r.height + sl.padding.top - sl.padding.bottom) / 2 - ikb / 2;
            Tex(new Rect(x0, iy, ikb, ikb), ik, c);
            var lr = new Rect(x0 + ikb + ara, r.y, Mathf.Max(1, r.xMax - (x0 + ikb + ara)), r.height); GUI.color = c; GUI.Label(Sigdir(lr, m, sl), m, sl); GUI.color = g;
        }
        // Konturlu oyun yazısı (stüdyo incelemesi 2026-11-05, sanat 7): "Aldattın!", "Tam orta" gibi anlık sözler kortun açık
        // yeşilinde düz gölgeyle zor okunuyordu. Sekiz yönde koyu (#0b1220) kontur + dolgu: çizgi roman dili, renk anlamı aynı.
        static readonly Vector2[] KONTUR = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1), new Vector2(.7f, .7f), new Vector2(-.7f, .7f), new Vector2(.7f, -.7f), new Vector2(-.7f, -.7f) };
        static void Konturlu(Rect r, string t, GUIStyle s, Color c, float k)
        {
            s = Glif(s, t); r = Sigdir(r, t, s);
            var o = GUI.color; GUI.color = new Color(.043f, .071f, .125f, c.a * .9f);
            foreach (var v in KONTUR) GUI.Label(new Rect(r.x + v.x * k, r.y + v.y * k + 1, r.width, r.height), t, s);
            GUI.color = c; GUI.Label(r, t, s); GUI.color = o;
        }
        // Skor sayısı: sabit boy stil, k ölçeği sayının merkezinde (k=1 iken matris dokunulmaz).
        static void SkorCiz(Rect r, string t, GUIStyle s, Color c, float k)
        {
            if (Mathf.Abs(k - 1) < .001f) { Shadowed(r, t, s, c); return; }
            var m = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(k, k), r.center); Shadowed(r, t, s, c); GUI.matrix = m;
        }
        // 2026-12-19 kalite turu: öğreticide sahaya yazılan "Hedef" ve "Böyle kaydır, sonra sen dene" gölgeli limon yazıydı; yeşil ve
        // camgöbeği kortta kontrastı düşüktü ve hedef halkasının çizgisi harflerin içinden geçiyordu. Menünün yazı plakası gibi:
        // yarı saydam lacivert yuvarlak kutu (ralli kutusuyla aynı doku) + üstünde düz yazı; renk ve konum aynı.
        void Plakali(Rect r, string t, GUIStyle s, Color c)
        {
            if (hudKutu == null) { Shadowed(r, t, s, c); return; }
            s = Glif(s, t); if (!s.wordWrap) r = Sigdir(r, t, s); var sz = s.CalcSize(Ic(t)); float tw = Mathf.Min(Mathf.Ceil(sz.x) + 2, r.width), th = s.wordWrap ? s.CalcHeight(Ic(t), tw) : sz.y;   // +2: tam genişlikte sarmalı stil son harfi alt satıra atıyordu ("Hede/f")
            bool orta = s.alignment == TextAnchor.MiddleCenter || s.alignment == TextAnchor.UpperCenter || s.alignment == TextAnchor.LowerCenter;
            bool sag = s.alignment == TextAnchor.MiddleRight || s.alignment == TextAnchor.UpperRight || s.alignment == TextAnchor.LowerRight;
            float tx = orta ? r.center.x - tw / 2 : sag ? r.xMax - tw : r.x + s.padding.left, px = 7 * u, py = 3 * u;
            var yr = new Rect(tx, r.center.y - th / 2, tw, th);
            Boya(new Rect(yr.x - px, yr.y - py, yr.width + 2 * px, yr.height + 2 * py), hudKutu, new Color(1, 1, 1, c.a));
            var o = GUI.color; GUI.color = c; GUI.Label(s.wordWrap ? yr : r, t, s); GUI.color = o;
        }
        static void Shadowed(Rect r, string t, GUIStyle s, Color c)
        {
            s = Glif(s, t); r = Sigdir(r, t, s);
            var o = GUI.color; GUI.color = new Color(0, 0, 0, c.a * .6f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, s);
            GUI.color = c; GUI.Label(r, t, s); GUI.color = o;
        }
        // 2026-12-19: maç içi düğmeler de menü gibi ses + titreşim verir (§11.5: birincil "bas", ikincil "pop", çip "sec"); önceden sessizdi.
        bool Button(Rect r, string t, bool primary = false) { blocks.Add(r); bool b = GUI.Button(r, L.T(t), primary ? btnP : btn); if (b) { DugmeSes(primary ? "bas" : "pop"); Olcum.Dugme(L.Kaynak(t), null); } return b; }
        void DugmeSes(string tur) { if (root != null && root.sfx != null) { root.sfx.DokunusBasla(); root.sfx.UiSes(tur); root.sfx.DokunusBitti(); } Yerel.Hap("tick"); }   // ölçüm: t zaten Türkçe anahtar (Kaynak yalnız sayıyı n yapar)
        bool ButtonRaw(Rect r, string t, bool primary = false, bool kapali = false) { blocks.Add(r); if (kapali) { GUI.Label(r, t, btnD); return false; } bool b = GUI.Button(r, t, primary ? btnP : btn); if (b) DugmeSes(primary ? "bas" : "pop"); return b; }
        // seçili olan yalnız renkle değil işaretle de okunur: sarı dolgu + mürekkep yazı + çizilmiş ✓ simgesi (yazı glifi değil, 2026-12-19)
        bool Chip(Rect r, string t, bool on)
        {
            blocks.Add(r); string m = L.T(t); bool b = GUI.Button(r, on ? "" : m, on ? chipOn : chip);
            if (on) SimgeliYaz(r, m, chipOn, A_CTA_MUREKKEP, Ikonlar.Tik);
            if (b) DugmeSes("sec"); return b;
        }
        void Fill(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = o; }
        void Tex(Rect r, Texture t, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, t); GUI.color = o; }

        float H, W, top, bot, lx, rx, BH; Rect safe;
        void Layout()
        {
            Reklam.MacGuncelle(root.ekran != Ekran.Menu);   // 2026-11-06: maçta üst şerit payı (Game/Reklam.cs)
            W = Screen.width; H = Screen.height; safe = Guvenli.Alan;   // 2026-10-27: ekran turu çentik taklidi (Game/UI/Duyarli.cs)
            top = H - safe.yMax + 8 * u; bot = safe.yMin + 10 * u; lx = Mathf.Max(safe.xMin, 0) + 16 * u; rx = W - Mathf.Max(W - safe.xMax, 0) - 16 * u;
            BH = Mathf.Max(46 * u, 44 * H / 640f);
        }
        // Maç reklam şeridi yer tutucusu (Game/Reklam.cs): çentiğin altında, HUD'un üstünde; koyu düz zemin + alt çizgi + küçük
        // "Reklam" yazısı. Dokunuş blocks'a eklenir (şeride dokunmak vuruş/kaydırma sayılmasın).
        GUIStyle reklamYazi;
        void ReklamSerit()
        {
            var ham = Guvenli.HamAlan; float y = H - ham.yMax, h = Guvenli.reklamUst;
            var r = new Rect(0, y, W, h); blocks.Add(r);
            Fill(new Rect(0, 0, W, y + h), new Color(27 / 255f, 35 / 255f, 64 / 255f, .96f)); Fill(new Rect(0, y + h - Mathf.Max(1, u), W, Mathf.Max(1, u)), new Color(1, 1, 1, .10f));
            if (reklamYazi == null) { reklamYazi = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter }; reklamYazi.normal.textColor = new Color(.839f, .886f, 1, .7f); }
            reklamYazi.fontSize = Mathf.RoundToInt(11 * u); GUI.Label(r, L.T("Reklam"), reklamYazi);
        }
        // 640 px referans → ekran pikseli (GameRoot girdi ve HTML eşikleri bu ölçekte)
        float RefK { get { return H / 640f; } }

        void OnGUI()
        {
            Cokme.Cizildi();
            var M = root.match; Styles(); Layout(); blocks.Clear();
            if (isitBekle && perdeEvre == 2 && Event.current.type == EventType.Repaint) { isitBekle = false; PerdeIsit(); }
            else if (Event.current.type == EventType.Repaint && harfSira.Count > 0 && perdeEvre == 2) HarfIsit(ISIT_MS);
            else if (Event.current.type == EventType.Repaint && perdeEvre == 0 && root.ekran == Ekran.Menu && Kalite.MenuDurgun)
            {   // oyuncu menüde dururken: ilk maçın perdesine iş kalmasın (ek ses sırasıyla aynı kural, Sfx.derinSakin)
                if (harfDil != Ayar.dil) HarfSirala(); if (harfSira.Count > 0) HarfIsit(0);
            }
            if (Guvenli.reklamUst > 0) ReklamSerit();
            if (perdeEvre > 0 && Event.current.isMouse)
            {   // perde altındaki düğmeler dokunuşu almaz (açılış perdesi saniyelerce kapalı kalabilir); kapalıyken dokunuş beklemeyi kısaltır
                if (perdeEvre == 2 && Event.current.type == EventType.MouseDown) perdeAtla = true; Event.current.Use();
            }
            if (M == null) { PerdeCiz(); return; }
            if (root.ekran == Ekran.Menu) { }   // menü UI Toolkit'te (UiKok); panel girişi orada USS geçişiyle
            else
            {
                // Zafer anında maç göstergesi (skor kutusu, duraklat) çizilmez: r110'da afiş başlığının arkasından okunuyordu; skor kartta.
                // Kayıp kartında da (r110: "Your serve · left court" kartın altından okunuyordu): sonuç ekranında hiç çizilmez.
                // 2026-12-25: kendi zaferimin yakın çekiminde de çizilmez ("SMAÇ" yazısı ve çubuklar yüzün ve ayakların üstüne geliyordu, r1061).
                if (root.ekran != Ekran.Bitti && !root.TekrarAktif && !(root.ZaferVar && root.ZaferCekimNo > 0 && !root.paused)) Play(M);
                if (root.ekran == Ekran.Oyun && !root.TekrarAktif) BantMac(M);   // 2026-12-27 maç sonu yayın bandı (HudBant.cs)
                if (root.TekrarAktif) TekrarCiz();   // 2026-12-20 anlık tekrar: maç göstergesi yerine iki şerit + TEKRAR (HudTekrar.cs)
                if (root.Silme >= 0) SilmeCiz(root.Silme);   // 2026-12-22 canlı ↔ tekrar geçişi (HudTekrar.cs)
                if (root.geriT > 0 && !root.paused && root.ekran == Ekran.Oyun) GeriCiz();
                // Duraklat açılış anı (2026-11-23 inceleme, fikir 17:06 #2 ve #5): önbellek her duraklatta bir kez kurulur, solma buradan sayar.
                if (root.paused != pzAcik) { pzAcik = root.paused; pzBilgi = null; if (pzAcik) { pzT = Time.unscaledTime; Kalite.Hareket(); } }
                if (root.paused) Pause(M);
                if (root.ekran == Ekran.Bitti) Over(M);
                if (cikSor) { if (root.ekran == Ekran.Oyun && root.mod == Mod.Online && M.uzak != null && !M.over) CikCiz(); else cikSor = false; }
            }
            if (flash > 0) Fill(new Rect(0, 0, W, H), new Color(flashC.r, flashC.g, flashC.b, flash));
            PerdeCiz(); FpsCiz();
        }

        // Geri sayım rakamı (GameRoot.geriT): Tüycükler dili, Baloo; her rakam büyüyüp oturur, hareketi azaltta yalnız görünür.
        // Boy kısa kenara göre (her ekranda ortada, kesilmez: clipping yok, kutu yazının iki katı).
        GUIStyle geriSt; float geriPx;
        void GeriCiz()
        {
            float px = Mathf.Min(W, H) * .26f;
            if (geriSt == null || Mathf.Abs(px - geriPx) > .5f)
            {
                geriPx = px; var f = fSiyah != null ? fSiyah : Resources.Load<Font>("fonts/Baloo2-ExtraBold");
                geriSt = new GUIStyle(GUI.skin.label) { font = f, fontSize = Mathf.RoundToInt(px), alignment = TextAnchor.MiddleCenter, wordWrap = false, clipping = TextClipping.Overflow };
                geriSt.padding = new RectOffset(0, 0, 0, 0);
            }
            float adim = GameRoot.GERI / 3; int n = Mathf.Clamp(Mathf.CeilToInt(root.geriT / adim), 1, 3);
            float e = 1 - (root.geriT - (n - 1) * adim) / adim;   // bu rakamın 0..1 evresi
            float k = Ayar.reduce ? 1 : 1.35f - .35f * (1 - (1 - Mathf.Clamp01(e / .35f)) * (1 - Mathf.Clamp01(e / .35f)));
            float a = Ayar.reduce ? 1 : Mathf.Clamp01(e / .12f) * (e > .85f ? Mathf.Clamp01((1 - e) / .15f) : 1);
            var r0 = new Rect(W / 2 - px, H * .42f - px, px * 2, px * 2);
            var m = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(k, k), r0.center);
            GUI.color = new Color(0, 0, 0, .45f * a); GUI.Label(new Rect(r0.x + 3, r0.y + 4, r0.width, r0.height), Sayi(n), geriSt);
            GUI.color = new Color(.79f, .93f, .29f, a); GUI.Label(r0, Sayi(n), geriSt); GUI.color = Color.white; GUI.matrix = m;
        }
        void Dim(float a) { GUI.color = new Color(0, 0, 0, a); GUI.DrawTexture(new Rect(-W, 0, W * 3, H), Texture2D.whiteTexture); GUI.color = Color.white; }   // panel kayarken kenar açık kalmasın
        float ColW { get { return Mathf.Min(rx - lx, 360 * u); } }
        float ColX { get { return (W - ColW) / 2; } }

        // ---- menü: 2026-10-26 UI Toolkit'e taşındı (Game/UI/UiKok ve ekranları). Burada yalnız perde ve gizli kare hızı kaldı.

        // ---- maç içi ----
        void Play(Match M)
        {
            var gs = Ayar.GS; bool ogr = M.ogr != null;
            if (VurusHalkasi(M)) Halo(M);   // derste izlerken ve gösterim donukken büyük vuruş halkası yok: el, top ve raket açık görünsün
            GucYayi(M); Kuyruk(M); Iz(M); TopIzi(M); if (ogr) OgrIz(M); HedefYazi(M);
            if (M.uzak != null) OnlineBekleme(M);
            // skor kutusu: sayı alınca büyür (HTML pop: 24·(1+.5·sin(pop·π)))
            float cx = W / 2, sy = top; var kr = new Rect(cx - 62 * u, sy, 124 * u, 34 * u); bool ders = M.DersV != null; if (!ogr) Boya(kr, hudKutu, Color.white);
            if (!ogr)
            {
                // Maç sayısı nabzı (2026-11-06 ek tur fikir 4): maç sayısındaki tarafın sayısı 1,1 Hz yavaş nabız (±7 %); hareketi azaltta yok.
                float nb = macSayisiYan >= 0 && !Ayar.reduce ? .07f * (.5f + .5f * Mathf.Sin(Time.unscaledTime * 7f)) : 0;
                // 2026-11-11 inceleme (fikir 18:05 #2): pop ve nabız artık yazı boyunu değiştirmiyor. Önce her karede 24→36 px arası
                // her tam sayı boyda yeniden yazılıyordu: dinamik TTF her yeni boyu atlasa rasterleştiriyor, atlas dolunca tam sayı
                // alınan karede yeniden kuruluyordu; büyüme de 1 px'lik basamaklarla titriyordu. Şimdi tek boy (36·fu, tepe boyu, keskin)
                // + GUI matrisi ölçeği (geri sayım ve maç sonu başlığındaki desen); ölçek 24/36'dan 36/36'ya akar.
                var sb = Stil(big, Mathf.RoundToInt(36 * fu));
                SkorCiz(new Rect(cx - 60 * u, sy - 6 * u, 60 * u, 46 * u), Sayi(M.sc[0]), sb, Kit.Hex(SEN_HUD), (1 + .5f * Mathf.Sin(pop[0] * Mathf.PI) + (macSayisiYan == 0 ? nb : 0)) / 1.5f);
                Shadowed(new Rect(cx - 10 * u, sy, 20 * u, 34 * u), "–", Stil(big, Mathf.RoundToInt(24 * fu)), Kit.Hex("#D6E2FF"));
                SkorCiz(new Rect(cx, sy - 6 * u, 60 * u, 46 * u), Sayi(M.sc[1]), sb, Kit.Hex(RAKIP_HUD), (1 + .5f * Mathf.Sin(pop[1] * Mathf.PI) + (macSayisiYan == 1 ? nb : 0)) / 1.5f);
                // Servis noktası (2026-11-14 inceleme, fikir 07:05 #4): ralli sisteminde servis sayıyı kazanana geçer; nokta önce tek
                // karede öbür yana ışınlanıyordu. Şimdi 0,2 sn ease-out kayar, varışta 0,15 sn 1,4× pop; servis sana geçince tık
                // titreşimi (ses yok). Hareketi azaltta anında, tık kalır. Zaman damgasıyla: OnGUI karede birden çok çağrılır.
                float svHx = M.server == "me" ? -54 : 50, svNow = Time.unscaledTime;
                if (servisM != M) { servisM = M; servisSon = M.server; servisBas = svHx; servisT0 = -9; }
                else if (servisSon != M.server)
                {
                    servisSon = M.server; float svE = Mathf.Clamp01((svNow - servisT0) / .2f);
                    servisBas = Mathf.Lerp(servisBas, servisHedef, 1 - (1 - svE) * (1 - svE)); servisT0 = svNow;
                    if (M.server == "me") Yerel.Hap("tick");
                }
                servisHedef = svHx;
                float svP = Ayar.reduce ? 1 : Mathf.Clamp01((svNow - servisT0) / .2f), svQ = Ayar.reduce ? 1 : Mathf.Clamp01((svNow - servisT0 - .2f) / .15f);
                float svX = Mathf.Lerp(servisBas, svHx, 1 - (1 - svP) * (1 - svP)), svK = 5 * (1 + .4f * Mathf.Sin(svQ * Mathf.PI)) * u;
                Fill(new Rect(cx + (svX + 2.5f) * u - svK / 2, sy + 17.5f * u - svK / 2, svK, svK), M.server == "me" ? Kit.Hex(SEN_HUD) : Kit.Hex(RAKIP_HUD));
                // sol üst kutu (2026-10-26, yasin Ar-Ge önerisi "ekle"): "{hedef} sayı · rakip" satırı kalktı (duraklat
                // ekranında zaten yazıyor); ralli sayacı ralli 3'ü geçince belirir ve her vuruşta skorun pop diliyle hafifçe
                // büyür (hareketi azaltta büyümez); "Görev n/3" yerine 3 nokta: biten dolu disk, kalan halka (biçimle de okunur).
                var bs = Stil(left, Mathf.RoundToInt(11 * fu), FontStyle.Bold);
                bool uzunGun = M.degistirici == "uzun", ciftAn = uzunGun && M.rally >= 8;
                if (M.rally != sonRalli) { if (M.rally > 3 && !Ayar.reduce) ralliPop = 1; sonRalli = M.rally; }
                // ralli 8'e varınca ×2 anı üç kanalda: kısa tık sesi, tık titreşimi, sayacın altın rengi (+ pop; hareketi azaltta
                // pop yok, renk ve "×2" yazısı kalır). Ralli başına bir kez.
                if (!ciftAn) ciftRalli = -1; else if (ciftRalli < 0) { ciftRalli = M.rally; root.sfx.Tik(1320); Yerel.Hap("tick"); }
                bool ralliVar = M.rally > 3; float bw = 64 * u, bh = ralliVar ? 40 * u : 22 * u;
                Boya(new Rect(lx - 10 * u, top + 2 * u, bw, bh), hudKutu, Color.white);
                float gy = top + 8 * u;
                if (ralliVar)
                {
                    GUI.color = ciftAn ? new Color(.976f, .824f, .447f) : Kit.Hex("#D6E2FF"); var rr = new Rect(lx - 4 * u, top + 4 * u, bw + 20 * u, 18 * u); float rk = 1 + .25f * Mathf.Sin(ralliPop * Mathf.PI);
                    // sabit boy + ölçek (skorla aynı gerekçe); sola hizalı yazı, pivot sol kenar ortası ki yazı yerinden kaymasın
                    var rm = GUI.matrix; if (rk > 1.001f) GUIUtility.ScaleAroundPivot(new Vector2(rk, rk), new Vector2(rr.x, rr.center.y));
                    Etk(rr, RalliYazi(M.rally, uzunGun), Stil(bs, Mathf.RoundToInt(12 * fu))); GUI.matrix = rm;
                    gy = top + 26 * u;
                }
                for (int i = 0; i < 3; i++)
                {
                    bool bitti = i < M.gorevBitti; var r = new Rect(lx - 3 * u + i * 16 * u, gy, 10 * u, 10 * u);
                    Tex(r, bitti ? disk : ringK, new Color(.976f, .824f, .447f, bitti ? .95f : .7f));
                }
                GUI.color = Color.white;
                if (M.degistirici != null && M.Dril == null)
                {
                    string rz = RozetYazi(M.degistirici);
                    if (rz.Length > 0) { GUI.color = new Color(.976f, .824f, .447f, .9f); Etk(new Rect(cx - 90 * u, sy + 36 * u, 180 * u, 18 * u), rz, Stil(mid, Mathf.RoundToInt(11 * fu), FontStyle.Bold)); GUI.color = Color.white; }
                }
            }
            else if (ders) DersRay(M); else GorevRay(M);   // antrenmanda skor kutusunun yerinde (HudDers.cs)
            // tribün flaşları
            foreach (var c in cams) { if (c.z < 0) continue; float a = 1 - c.z / .5f; Tex(new Rect(c.x * W - 10 * RefK, H - (H - (top + c.y * RefK)) - 10 * RefK, 20 * RefK, 20 * RefK), glow, new Color(1, 1, 1, a)); }
            if (hawk != null) HawkCiz(M);
            if (root.ekran == Ekran.Oyun && !root.paused && root.mod != Mod.Online && DuraklatDugme(new Rect(rx - BH, top, BH, BH), ogr)) root.Duraklat();   // Duraklat
            // Online'da duraklat yerine "Maçtan çık" (2026-12-14, profil değerlendirmesi C5): eskiden çıkışın tek yolu uygulamayı
            // kapatmaktı. Onay kartı sonucu söyler (yenilgi); maç durmaz, kart açıkken de sürer (iki telefonun saati birlikte akar).
            if (root.ekran == Ekran.Oyun && root.mod == Mod.Online && M.uzak != null && !M.over && !cikSor && CikDugme(new Rect(rx - BH, top, BH, BH))) cikSor = true;
            float y = top + 62 * u;
            if (root.rakipKartT > 0 && !ogr && root.ekran == Ekran.Oyun) y = !root.PatronFinal ? RakipKart(M, y) : root.girisT > 0 ? PatronVsKart(M, y) : y;   // 2026-12-20 tur finali: VS kartı (HudTekrar.cs), girişten sonra kart tekrar açılmaz   // r17: sonuç ekranının altından okunuyordu
            if (ogr && root.ekran == Ekran.Oyun) y = OgrKart(M, y);
            if (!ogr && root.ekran == Ekran.Oyun) y = UstaKart(M, y);   // görev sonuç ekranında kart kalkar (Over üstüne binmesin)
            if (!ogr && root.ekran == Ekran.Oyun && M.mola) y = MolaKart(M, y);   // 2026-12-17 maç ortası mola (Core/Mola)
            if (!ogr && root.ekran == Ekran.Oyun) { KritikSerit(M); if (!root.paused && root.SonT < 0) KocCiz(M); }   // koç: yeni oyuncunun ilk maçları (HudDers.cs); maç bitince yerini yayın bandı alır
            shzRect = Rect.zero; if (root.ekran == Ekran.Oyun && !ders && !(M.Dril != null && M.Dril != Sonsuz.Tanim && M.Dril != Sonsuz.SerbestTanim)) SmacHizi(M, y);   // ölçüm kartlı antrenmanda hız kartta yazıyor; derste kart ve hız rayı söyler (2026-12-27)
            // smaç gücü çubuğu (2026-12-27: maç bitince yayın bandının altında yarım kalıyordu, bant gelirken çizilmez)
            if (root.SonT < ZaferKurgu.KES)
            {
                bool dol = M.energy >= 1; string lab = L.T(dol ? "Smaç hazır" : "Smaç gücü"); var ls = Stil(leftB, Mathf.RoundToInt(14 * fu));   // 2026-11-07 (AD5): 12 → 14; oyunun ana arcade göstergesi en sönük öğeydi
                // 2026-11-11 inceleme (fikir 18:05 #3): çubuğun başı iki etiketin GENİŞ olanından hesaplanır. Önce o anki etiketten
                // hesaplanıyordu: dolduğu karede etiket "Sıçrayarak smaç hazır" olunca çubuk ~%30 kısalıp sağa atlıyordu; oyuncunun beklediği
                // an "çubuk zıpladı" diye okunuyordu. Genişlik dil/yazı boyu değişince bir kez ölçülür (her kare CalcSize yok).
                // 2026-11-12 inceleme (fikir 12:05 #2): dolu etiket "Sıçrayarak smaç hazır" → "Smaç hazır". Uzun etiket ~2 kat genişti ve yer
                // ayrıldığı için çubuk maç boyunca ~%25–30 kısa duruyordu; dolu anı zaten üç kanalda söyleniyor (ses + tick + kıvılcım + yazı),
                // "sıçrayarak" bilgisi öğreticide. Kısa etiket Büyük yazıda dar ekranda taşmayı da azaltır.
                if (gucEtiketBoy != ls.fontSize || gucEtiketDil != Ayar.dil) { gucEtiketBoy = ls.fontSize; gucEtiketDil = Ayar.dil; gucEtiketW = Mathf.Max(ls.CalcSize(Ic(L.T("Smaç gücü"))).x, ls.CalcSize(Ic(L.T("Smaç hazır"))).x); }
                float lw = gucEtiketW, bx = lx + lw + 10 * u, bw = Mathf.Max(40 * u, rx - bx), by = H - bot - 12 * u;
                bool isaret = ogr && M.OgrA() != null && M.OgrA().bilgi == "guc";
                GUI.color = dol ? Kit.Hex(DOLU_HUD) : Kit.Hex(SOLUK_HUD); Etk(new Rect(lx, by - 9 * u, lw + 4 * u, 24 * u), lab, ls); GUI.color = Color.white;
                // ray 16·u (2026-11-07 AD5; önce 12, ondan önce 8), merkezi aynı yerde; boş ray %22 beyaz (%14 görünmüyordu); dolgu tam boy
                // yuvarlak çizilip doluluk genişliğinde kırpılır (uç dolunca yuvarlanır)
                var ry = new Rect(bx, by - 4 * u, bw, 16 * u); Boya(ry, hudRay, new Color(1, 1, 1, .22f));
                if (M.energy > 0)
                {
                    GUI.BeginGroup(new Rect(ry.x, ry.y, ry.width * Mathf.Min(1, M.energy), ry.height));
                    var dr = Kit.Hex(DOLU_HUD); dr.a = Ayar.reduce ? 1 : .75f + .25f * Mathf.Sin(Time.unscaledTime * 1000 / 160);
                    Boya(new Rect(0, 0, ry.width, ry.height), hudRay, dol ? dr : Kit.Hex(SEN_HUD));
                    GUI.EndGroup();
                }
                if (isaret) { float nab = Ayar.reduce ? 1 : .6f + .4f * Mathf.Sin(Time.unscaledTime * 6); Cerceve(new Rect(lx - 10 * u, by - 13 * u, rx - lx + 20 * u, 26 * u), new Color(.788f, .933f, .294f, nab), 3); }
                // Nefes çubuğu (2026-12-17, yasin: "yorgunluk halkasıyla topa vuruş daralan halkası çakışıyor"; seçim "Alta taşı").
                // Oyuncunun kendi nefesi artık ayak altında halka değil, smaç gücü çubuğunun üstünde ince bir çubuk: iniş halkası
                // (ShuttleView, 0,96 → 0,32 m daralır) ve vuruş sonrası güç yayı (YAY_R .55) ayak altında tek başına kalır. Rakibin
                // nefes halkası yerinde (PlayerView.ShowRing). Halkanın kuralları aynen: doluyken görünmez, azalınca 3,6/sn ile belirir,
                // %40 altında turuncu, %20 altında nabız (azaltta yok); miktarı boy söyler, renk tek kanal değil. Öğreticinin "Nefes"
                // adımında dolu olsa da görünür. Durum Repaint'te ilerler (OnGUI karede birkaç kez çalışır).
                bool nIsaret = ogr && M.OgrA() != null && M.OgrA().bilgi == "nefes";
                float nf = M.me != null ? Mathf.Clamp01(M.me.nefes) : 1;
                if (Event.current.type == EventType.Repaint) nefesA = Mathf.Clamp01(nefesA + (nf < .985f || nIsaret ? 1 : -1) * Time.unscaledDeltaTime * 3.6f);
                if (nefesA > 0)
                {
                    var ns = Stil(leftB, Mathf.RoundToInt(11 * fu)); var nr = new Rect(bx, by - 15 * u, bw, 6 * u);
                    float nnab = nf < .2f && !Ayar.reduce ? .55f + .45f * Mathf.Sin(Time.unscaledTime * 1000 / 110f) : 1;
                    var nc = nf < .4f ? Kit.Hex("#F9D272") : Kit.Hex("#A9D6FF");   // 2026-12-19 Stadyum Pop: dolu gök (bilgi), %40 altı altın + nabız (turuncu paletten çıktı) nc.a = nefesA * (nf < .4f ? nnab : 1);
                    var nlc = nf < .4f ? Kit.Hex("#F9D272") : Kit.Hex(SOLUK_HUD); nlc.a = nefesA; GUI.color = nlc;
                    Etk(new Rect(lx, by - 20 * u, lw + 4 * u, 16 * u), L.T("Nefes"), ns); GUI.color = Color.white;
                    Boya(nr, hudRay, new Color(27 / 255f, 35 / 255f, 64 / 255f, .55f * nefesA));
                    if (nf > .01f)
                    {
                        GUI.BeginGroup(new Rect(nr.x, nr.y, nr.width * nf, nr.height));
                        Boya(new Rect(0, 0, nr.width, nr.height), hudRay, nc);
                        GUI.EndGroup();
                    }
                    if (nIsaret) { float nab = Ayar.reduce ? 1 : .6f + .4f * Mathf.Sin(Time.unscaledTime * 6); Cerceve(new Rect(lx - 10 * u, by - 24 * u, rx - lx + 20 * u, 20 * u), new Color(.788f, .933f, .294f, nab), 3); }
                }
            }
            float nefesK = 14 * u * nefesA;   // nefes çubuğu görünürken üstündeki ipucu ve ölçüm kartı onunla birlikte yukarı kayar
            if (M.Dril != null && M.Dril != Sonsuz.Tanim && M.Dril != Sonsuz.SerbestTanim && root.ekran == Ekran.Oyun) VurusKart(M, H - bot - 30 * u - nefesK);   // sonsuz rallide ve serbest antrenmanda ölçüm kartı yok: tempo
            float hy = H - bot - 34 * u - nefesK;
            if (M.sc[0] + M.sc[1] < 2 && M.s != null && !ogr && root.Koc == null && (Ogretici || KosIpucu(M)))
            {
                // 2026-10-26 r11: İngilizce ve büyük yazıda ipucu iki satıra iner; sabit 20 px kutu üst satırı kesiyordu.
                // Yükseklik metinden ölçülür, alt kenar smaç çubuğu etiketinin hemen üstünde sabit kalır.
                string ip = L.T(!Ogretici ? "Dokun: oraya koş" : M.easy ? "Top parlayınca kaydır: yön ve güç senin" : "Dokun: oraya koş · Top parlayınca kaydır");
                // 2026-10-29: tek satır (Sigdir); iki satıra inince smaç çubuğu etiketine biniyor ve alttan kesik görünüyordu.
                var ist = Sigdir(Stil(small, Mathf.RoundToInt(12 * fu), FontStyle.Bold), ip, rx - lx); var isz = ist.CalcSize(Ic(ip)); float ih = isz.y;
                // 2026-11-05 unslop: açık yeşil kortun üstünde soluk yeşil-beyaz yazı zor okunuyordu; altına skor kutusuyla aynı koyu
                // yuvarlak zemin (metin genişliğinde), yazı beyaz.
                float iw = Mathf.Min(rx - lx, isz.x + 20 * u); if (hudKutu == null) HudKutular();
                Boya(new Rect((lx + rx - iw) / 2, hy + 14 * u - ih - 3 * u, iw, ih + 8 * u), hudKutu, Color.white);
                Shadowed(new Rect(lx, hy + 14 * u - ih, rx - lx, ih + 2 * u), ip, ist, Color.white);
            }
            if (M.s == null && !M.between && M.svPending == null && !ogr) ServisSeridi(M, hy);
            // Kalıcı "Nefes"/"Yorgun" etiketi kalktı (2026-11-14 inceleme, fikir 17:05 #3): yazı yerleşiminin dışındaydı, smaç/sayı
            // yazısıyla aynı banda düşebiliyordu. Bilgi üç yoldan kalıyor: alttaki nefes çubuğu (rakipte ayak altı halka), tek seferlik "Nefes al"/"Rakip
            // yoruldu!" ve sayı arası yorgun pozu.
            // Yazılar hiç üst üste binmez (yasin 13 Kas: "smaç ve sayı olduğunda üst üste yazılar biniyor"). Önceki kural yalnız
            // SAYIYI sınırlıyordu (en çok 2); "SMAÇ! · 187 km/s" vurana bağlı yüzer, sayı nedeni ekranın %40'ında sabit durur ve
            // ikisi aynı banda düşüyordu. Şimdi her karede yerleşim: önce önemlisi (eşitse eskisi) yerine oturur, sonraki yazı
            // çakışıyorsa onun altına, alt sınırı aşarsa üstüne kayar. Yazılar yatayda ortalı ve tam genişlik olduğu için yalnız
            // dikey aralık sınanır. Öğretici mesajı (ogrMsg) da dolu alan sayılır. Liste alanları yeniden kullanılır (kare başı GC yok).
            yerSira.Clear(); for (int i = 0; i < floats.Count; i++) yerSira.Add(i);
            if (yerKarsilas == null) yerKarsilas = (i1, i2) => floats[i1].onem != floats[i2].onem ? floats[i2].onem.CompareTo(floats[i1].onem) : i1.CompareTo(i2);
            yerSira.Sort(yerKarsilas);
            yerDolu.Clear(); if (ogrMsgT > 0 && ogrMsg != null) yerDolu.Add(new Rect(lx, H * .5f, rx - lx, 60 * u));
            if (shzRect.height > 0) yerDolu.Add(new Rect(0, shzRect.y, 1, shzRect.height));   // smaç hızı kartı: yüzen yazı onun bandına inmez
            foreach (int fi in yerSira)
            {
                var f = floats[fi];
                // HTML txt: yaylı büyüme (k = 1 + 2,7(q−1)³ + 1,7(q−1)²), .8 sn sonra solar
                float q = Mathf.Min(1, f.a * 5), k = Ayar.reduce ? 1 : 1 + 2.7f * Mathf.Pow(q - 1, 3) + 1.7f * Mathf.Pow(q - 1, 2), a = f.a > .8f ? 1 - (f.a - .8f) / .4f : 1;
                // 2026-11-12 (yasin: "sayı olduktan sonraki animasyonda kasmalar oluyor"): yaylı büyüme yazı BOYUNU her kare değiştiriyordu
                // (19·fu·size·(.5+.5k), ilk .2 sn'de ~40 ayrı piksel boyu). Dinamik TTF her yeni boy × glif için atlasa çizer, atlas dolunca
                // bütünüyle yeniden kurulur (Font.textureRebuilt): sayı yazısının çıktığı karelerde takılma. Yazı tek boyda (tam boy)
                // biçimlenir, büyüme GUI.matrix ölçeğiyle verilir (skor pop'u ve ralli sayacı da böyle); Sigdir de sabit boyda bir kez ölçer.
                var c = f.c; c.a = Mathf.Clamp01(a); var st = Stil(mid, Mathf.Max(1, Mathf.RoundToInt(19 * fu * f.size))); float olc = .5f + .5f * k;
                float yy;
                if (f.sabit) yy = H * (f.c == Kit.Hex(RAKIP_HUD) ? .56f : .4f);
                else { var sp = root.cam.WorldToScreenPoint(f.w + Vector3.up * (.6f + f.a * .5f)); if (sp.z < 0) continue; yy = Mathf.Clamp(H - sp.y - 20 * u, top + 60 * u, H - bot - 80 * u); }
                // 2026-10-26 r11: görev kartı ekranın üstünü kaplar; "Alana düşmedi" gibi yazı kartın düğmesinin üstüne biniyordu.
                // Kartla çakışan yazı kartın hemen altına iner (blocks = bu karede çizilen kart ve düğmeler).
                if (ogr) foreach (var bl in blocks) if (bl.width > (rx - lx) * .6f && yy < bl.yMax && yy + 46 * u > bl.yMin) yy = bl.yMax + 4 * u;
                st = Sigdir(st, f.t, rx - lx);   // tek satır kalsın (iki satıra kırılınca skorun/kartın üstüne biniyordu)
                yy = YerBul(yy, 46 * u * Mathf.Max(1, olc), top + 60 * u, H - bot - 80 * u);
                var fr = new Rect(lx, yy, rx - lx, 46 * u); var fm = GUI.matrix; if (Mathf.Abs(olc - 1) > .002f) GUIUtility.ScaleAroundPivot(new Vector2(olc, olc), fr.center);
                Konturlu(fr, f.t, st, c, Mathf.Max(1.5f, 2.2f * u)); GUI.matrix = fm;
            }
            if (ogrMsgT > 0 && ogrMsg != null) { var c = Kit.Hex("#C9EE4B"); c.a = Mathf.Clamp01(ogrMsgT * 2); Shadowed(new Rect(lx, H * .5f, rx - lx, 60 * u), ogrMsg, mid, c); }
        }
        // ---- Smaç hızı göstergesi (2026-12-19, gelişim belgesi #9; yasin 19 Ara: "oyuncunun adımlama ve vuruş animasyonları net
        // görünmeli, ışık patlama gibi şeylerle görünmez kılmayalım") ----
        // Yayın alt yazısı kalıbı: her smaçta (sen ve rakip, sıçrayarak dahil; file önü kill ve servis değil) sol üstte, ralli kutusunun
        // altında küçük mürekkep kart: üst satır "Smaç · Sen/Rakip", altında Baloo "312 km/s". Hız topun çıkış hızı (Shuttle.v0 × 3,6;
        // maç sonu "En hızlı smaç" ve Dril kartıyla aynı birim). Kim vurdu: sol kenar şeridi limon (sen) / orkide (rakip) + yazı, yalnız
        // renk değil. Oyuncunun üstüne binmez: kartın yeri iki oyuncunun ekrandaki gövde kutusuyla (ayak → baş, Kit.W) sınanır,
        // çakışırsa sağ üste (duraklat düğmesinin altı) geçer; yüzen yazılar kartın bandına inmez (yerDolu). Parlama, ışın, flaş yok.
        // Süre 1,8 sn: .15 sn solarak gelir (sayı .25 sn'de %70'ten akar), son .3 sn'de söner. Hareketi azaltta sayı akmaz, yalnız solma.
        // Eski "SMAÇ! · 187 km/s" yüzen yazısının hız eki kalktı (Match.cs): aynı sayı iki yerde yazmasın (§10.2).
        public const float SHZ_SURE = 1.8f;
        public static bool ShzTurTut;   // ekran turu: yazılım GL'de kare yavaş, kart çekimden önce sönüyordu; turda tam görünür anda tutulur
        Shuttle shzSon; float shzT = -9, shzKmh; bool shzBen; int shzGoster = -1; string shzYazi, shzEtiket, shzDil; public Rect shzRect; public int ShzSayac; GUIStyle shzSt, shzStK; public string ShzTani = "";
        public void SmacHiziGoster(float kmh, bool ben) { shzKmh = kmh; shzBen = ben; shzT = Time.unscaledTime; shzGoster = -1; ShzSayac++; }   // ekran turu da çağırır
        void SmacHizi(Match M, float kartAlt)
        {
            var sh = M.s;
            if (sh != null && sh != shzSon) { shzSon = sh; if (!sh.serve && sh.type == "smash" && sh.vurus != "kill" && sh.v0 > 0) SmacHiziGoster(sh.v0 * 3.6f, sh.from == "me"); }
            float t = Time.unscaledTime - shzT; if (ShzTurTut && t >= 0) t = Mathf.Min(t, .6f); if (t < 0 || t > SHZ_SURE) return;
            float a = Mathf.Clamp01(Mathf.Min(t / .15f, (SHZ_SURE - t) / .3f));
            int n = Ayar.reduce ? Mathf.RoundToInt(shzKmh) : Mathf.RoundToInt(shzKmh * Mathf.Lerp(.7f, 1, 1 - Mathf.Pow(1 - Mathf.Clamp01(t / .25f), 3)));
            if (n != shzGoster || shzDil != L.Dil) { shzGoster = n; shzDil = L.Dil; shzYazi = L.T("{0} km/s", n); shzEtiket = L.T("Smaç") + " · " + L.T(shzBen ? "Sen" : "Rakip"); }
            var es = Stil(leftB, Mathf.RoundToInt(11 * fu)); var ss = Stil(big, Mathf.RoundToInt(22 * fu));
            if (shzSt == null || shzStK != ss) { shzStK = ss; shzSt = new GUIStyle(ss) { alignment = TextAnchor.MiddleLeft, wordWrap = false }; } var ssl = shzSt;
            float w = Mathf.Max(es.CalcSize(Ic(shzEtiket)).x, ssl.CalcSize(Ic(L.T("{0} km/s", 888))).x) + 26 * u, h = 52 * u;
            bool ralliVar = M.Dril == null && M.ogr == null && M.rally > 3; float sol = lx - 10 * u, y0 = Mathf.Max(top + 2 * u + (ralliVar ? 40 : 22) * u + 8 * u, kartAlt > top + 62.5f * u ? kartAlt : 0);
            var r = new Rect(sol, y0, w, h);
            if (OyuncuyaBiner(M, r)) { var r2 = new Rect(rx + 10 * u - w, top + BH + 8 * u, w, h); if (!OyuncuyaBiner(M, r2)) r = r2; }
            if (Event.current.type == EventType.Repaint) ShzTani = "smaç hızı " + n + " km/s · " + (shzBen ? "sen" : "rakip") + " · kart " + r + " · oyuncuya biniyor " + OyuncuyaBiner(M, r);
            shzRect = r; if (hudKutu == null) HudKutular();
            var o = GUI.color; GUI.color = new Color(1, 1, 1, a); Boya(r, hudKutu, Color.white); GUI.color = o;
            var ac = Kit.Hex(shzBen ? SEN_HUD : RAKIP_HUD); ac.a = a; Fill(new Rect(r.x + 6 * u, r.y + 9 * u, 4 * u, h - 18 * u), ac);
            var ec = Kit.Hex(SOLUK_HUD); ec.a = a; GUI.color = ec; Etk(new Rect(r.x + 16 * u, r.y + 6 * u, w - 20 * u, 16 * u), shzEtiket, es);
            GUI.color = new Color(1, 1, 1, a); Etk(new Rect(r.x + 16 * u, r.y + 20 * u, w - 20 * u, 28 * u), shzYazi, ssl); GUI.color = o;
        }
        // Oyuncu gövdesinin ekran kutusu (ayaktan 2,1 m yukarıya, genişlik boyun ~%55'i) bu kartla kesişiyor mu (iki oyuncu).
        bool OyuncuyaBiner(Match M, Rect r)
        {
            if (root.cam == null) return false;
            foreach (var a in new[] { M.me, M.op })
            {
                if (a == null) continue; var p0 = root.cam.WorldToScreenPoint(Kit.W(a.x, a.y, 0)); var p1 = root.cam.WorldToScreenPoint(Kit.W(a.x, a.y, 2.1f)); if (p0.z < 0 || p1.z < 0) continue;
                float yA = H - p0.y, yU = H - p1.y, hh = Mathf.Abs(yA - yU), ww = hh * .55f; var g = Rect.MinMaxRect(p0.x - ww / 2, Mathf.Min(yA, yU), p0.x + ww / 2, Mathf.Max(yA, yU));
                if (g.Overlaps(r)) return true;
            }
            return false;
        }
        readonly List<int> yerSira = new List<int>(4); readonly List<Rect> yerDolu = new List<Rect>(4); System.Comparison<int> yerKarsilas;
        // İstenen y'ye en yakın boş bandı bulur ve onu dolu sayar. Ölçekli yazı (yaylı büyüme) ortadan büyüdüğü için yükseklik
        // en büyük ölçekle ayrılır: büyüme anında da komşuya değmez. Yer yoksa (çok nadir: 3+ yazı) en alttakinin altına iner.
        float YerBul(float yy, float h, float ust, float alt)
        {
            float bosluk = 4 * u;
            for (int deneme = 0; deneme < 6; deneme++)
            {
                bool cakisti = false;
                foreach (var r in yerDolu)
                {
                    if (yy < r.yMax + bosluk && yy + h > r.yMin - bosluk)
                    {
                        cakisti = true;
                        float asagi = r.yMax + bosluk, yukari = r.yMin - bosluk - h;
                        yy = asagi + h <= alt || yukari < ust ? asagi : yukari;
                        break;
                    }
                }
                if (!cakisti) break;
            }
            yerDolu.Add(new Rect(0, yy, 1, h)); return yy;
        }
        void Cerceve(Rect r, Color c, float k)
        {
            k *= u; Fill(new Rect(r.x, r.y, r.width, k), c); Fill(new Rect(r.x, r.yMax - k, r.width, k), c); Fill(new Rect(r.x, r.y, k, r.height), c); Fill(new Rect(r.xMax - k, r.y, k, r.height), c);
        }
        // Öğretici yazılar (2026-10-29, Ar-Ge 1, yasin "yap"): maç başı ipucu, servis talimatı ve topun yanındaki vuruş etiketi
        // 3 galibiyete kadar görünür, sonra söner. On maçtan sonra oyuncu onları okumuyor ama göz tam vuruş anında yazıya
        // kayıyordu; servis şeridi kortun altını kapatıyordu. wins < 3: kaybeden yeni oyuncu henüz öğrenmemiştir, yazılar
        // kalır. Halka, rengi ve biçimi kalır (anlamı onlar taşır); ilk servisteki görev listesi kalır (her maçta yeni bilgi).
        // Antrenman kendi kartıyla öğretir, bu kuraldan etkilenmez; ayarda seçenek yok (bilinçli: tek davranış).
        public static bool Ogretici { get { return Ayar.wins < 3; } }
        // Koşu sende (Kolay kapalı ya da Usta yolu) ilk kez oynanıyorsa, 3 galibiyeti geçmiş oyuncuya da "Dokun: oraya koş"
        // o maçta bir kez görünür: yeni bir denetimdir. Maç bitince tuytop_kos_ipucu yazılır (GameRoot.EndMatch).
        static bool KosIpucu(Match M) { return !M.easy && !Ayar.kosIpucu; }
        // Servis şeridi (2026-10-29, yasin: "maç içinde çıkan yazı alttan kesiliyor ama yine de büyük alan kaplıyor, makul geri
        // bildirimlerle vermeliyiz"): eskiden 4–6 satırlık sarılan kutu (servis + kaydırma talimatı + "Rakip: …" + görev listesi)
        // kortun alt çeyreğini örtüyor, büyük yazıda ve İngilizcede alttan kesiliyordu. Şimdi ortada tek bir hap: her satır tek
        // satıra sığdırılır (Sigdir), en çok üç satır. "Rakip: …" satırı kalktı (rakip kartı ve skor tabelası zaten söylüyor);
        // görevler yalnız ilk serviste tek satır kısaltılmış; talimat yalnız Öğretici dönemde ve ilk serviste.
        // 2026-11-07 (inceleme 7 Kas 12:06 #3): "Servis sende · sağ kare" satırı yalnız Öğretici dönemde. Sonrasında servisi
        // kimin attığı figürün elindeki toptan, kare skordan ve oyuncunun durduğu kareden okunuyor; 300. maçta da her serviste
        // kortun altını örten yazı okunmuyordu (banner körlüğü). Şerit yalnız söyleyecek yeni şey varken çıkar: hata/kural
        // mesajı (serveMsg) ya da ilk servisteki görev satırı. Kortta hedef kare vurgusu ayrı iş (CourtView, kareyle denenecek).
        // #4 aynı gün: satırlar, sığdırılmış ve ortalanmış stiller ve ölçüler yalnız durum değişince kurulur; eskiden her OnGUI
        // (kare başına en az Repaint + her dokunma) liste, dizi, biçimli metin ve satır başına yeni GUIStyle üretiyordu, servis
        // beklerken (1–6 sn) her kare çöp → ralli içinde GC takılması. Anahtar: maç, servis atan, taraf, mesaj, ilk servis,
        // talimat dönemi, görev sayısı, dil, yazı ölçeği, en geniş satır.
        readonly List<string> sMetin = new List<string>(); readonly List<Color> sRenk = new List<Color>();
        readonly List<GUIStyle> sStil = new List<GUIStyle>(); readonly List<float> sBoy = new List<float>();
        Match sM; string sServer, sSide, sMsg; bool sIlk, sOgr, sTal, sHazir; string sEn; int sGorev; float sFu, sEnW, sWW, sHH;
        void ServisSeridi(Match M, float hy)
        {
            bool ilk = M.IlkSayi, ogr = Ogretici, tal = M.server == "me" && M.sc[0] + M.sc[1] < 2 && ogr;
            string side = M.ServeSideOf(M.server); float enW = Mathf.Min(rx - lx, 380 * u) - 24 * u;
            if (!sHazir || sM != M || sServer != M.server || sSide != side || sMsg != M.serveMsg || sIlk != ilk || sOgr != ogr
                || sTal != tal || sGorev != M.gorevler.Count || sEn != L.Dil || sFu != fu || sEnW != enW)
            {
                sHazir = true; sM = M; sServer = M.server; sSide = side; sMsg = M.serveMsg; sIlk = ilk; sOgr = ogr; sTal = tal; sGorev = M.gorevler.Count; sEn = L.Dil; sFu = fu; sEnW = enW;
                sMetin.Clear(); sRenk.Clear(); sStil.Clear(); sBoy.Clear();
                if (ogr) { string sd = L.T(side == "R" ? "sağ" : "sol"); sMetin.Add(M.server == "me" ? L.T("Servis sende · {0} kare", sd) : L.T("Rakip servis atıyor · {0} kare", sd)); sRenk.Add(Color.white); }
                if (!string.IsNullOrEmpty(M.serveMsg) && !M.serveMsg.StartsWith("Rakip: ") && !KritikMsg(M.serveMsg)) { sMetin.Add(L.Cumle(M.serveMsg)); sRenk.Add(Kit.Hex("#F9D272")); }
                else if (tal) { sMetin.Add(L.T("Yukarı kaydır: yavaş kısa · hızlı uzun")); sRenk.Add(Kit.Hex("#D6E2FF")); }
                if (ilk && M.gorevler.Count > 0) { var ad = new List<string>(); foreach (var g in M.gorevler) ad.Add(L.Cumle(g.ad)); sMetin.Add(L.T("Görev: ") + string.Join(" · ", ad.ToArray())); sRenk.Add(Kit.Hex("#F9D272")); }
                var st0 = Stil(small, Mathf.RoundToInt(14 * fu), FontStyle.Bold); var st = Stil(small, Mathf.RoundToInt(12 * fu));
                sWW = 0; sHH = 10 * u;
                for (int i = 0; i < sMetin.Count; i++)
                {
                    // ilk satır kalın: Öğretici dönemde servis satırı, sonrasında şeridin tek konusu (mesaj ya da görev)
                    // 2026-12-23 (rekabet turu, 320×568 İngilizce: "Missions: …" en küçük boyda da sığmayıp kutudan ve ekrandan taşıyordu):
                    // küçülme tabana vurur da sığmazsa satır aynı boyda sözcük arasından sarar, yükseklik CalcHeight ile (SigdirSar).
                    var f = SigdirSar(i == 0 ? st0 : st, sMetin[i], enW); var ic = Ic(sMetin[i]); var sz = f.CalcSize(ic);
                    if (f.wordWrap) sz = new Vector2(enW, f.CalcHeight(ic, enW));
                    sWW = Mathf.Max(sWW, Mathf.Min(sz.x, enW)); sHH += sz.y; sBoy.Add(sz.y);
                    sStil.Add(new GUIStyle(f) { alignment = TextAnchor.MiddleCenter, wordWrap = f.wordWrap, clipping = f.wordWrap ? TextClipping.Clip : TextClipping.Overflow });
                }
                sWW += 24 * u;
            }
            if (sMetin.Count == 0) return;
            float y0 = H - bot - 30 * u - sHH; var kutu = new Rect(W / 2 - sWW / 2, y0, sWW, sHH);
            Fill(kutu, new Color(27 / 255f, 35 / 255f, 64 / 255f, .74f));
            float yy = y0 + 5 * u;
            for (int i = 0; i < sMetin.Count; i++) { GUI.color = sRenk[i]; GUI.Label(new Rect(kutu.x + 12 * u, yy, sWW - 24 * u, sBoy[i]), sMetin[i], sStil[i]); yy += sBoy[i]; }
            GUI.color = Color.white;
        }
        // Vuruş penceresinin yazısı. Halkanın kendisi 2026-12-26'dan beri Fx'te (Core/EfektKume.Pencere): oyuncunun gerisinde, her ekranda keskin.
        // Etiket (antrenmanda susar: kart başka vuruş istiyorken "smaç" yazıp çelişmesin).
        void Halo(Match M)
        {
            Reach I; if (M.s == null || !M.ReachInfo(out I)) return;
            var sp = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, M.s.z)); if (sp.z < 0) return; float px = sp.x, py = H - sp.y, R = root.HitR() * RefK;
            // Biçim de anlam taşır (2026-10-29, renk körü; etiket 3 galibiyetten sonra söndüğü için tek ipucu halka):
            // düz halka = normal vuruş, kesik halka = uzan (uzak top), çift halka = file üstü (öldürücü vuruş).
            // Hareketi azalt açıkken nabız durur, biçim kalır. Yazının rengi halkayla aynı.
            Color hc = I.kill ? Kit.Hex("#F9D272") : I.lunge || I.uzan ? Kit.Hex("#A9D6FF") : Kit.Hex("#C9EE4B");
            if (M.ogr != null) return;
            if (Ogretici)
            {
            string hnd = Match.HandOfPublic(M.me, "me", M.s.x, M.s.z) == "back" ? "backhand" : "forehand";
            string tag = I.kill ? L.T("file üstü: hızlı kaydır") : I.lunge || I.uzan ? L.T("uzak: uzan") : I.over ? (hnd == "backhand" ? L.T("baş üstü backhand: smaç yavaş") : L.T("baş üstü: hızlı kaydır = smaç")) : hnd + L.T(": kaydır");
            // r11: topun yanındaki etiket sağ kenarda kesiliyordu; kutu ekran kenarları içinde tutulur.
            float tx = Mathf.Clamp(px - 120 * u, lx, Mathf.Max(lx, rx - 240 * u));
            Shadowed(new Rect(tx, py - R - 26 * u, 240 * u, 18 * u), tag, Stil(small, Mathf.RoundToInt(12 * fu), FontStyle.Bold), hc);
            }
            // Aldatıcı vuruş penceresi (2026-10-26, Core/Aldatma): şu an seviye, ekipman ve konum tutuyorsa vuruşun adı ve jesti,
            // etiketin üstünde. ◆ işareti + metin (yalnız renkle değil), mor = slice/aldatma rengi (Kesici raket). Pencereyi öğretir;
            // jest yapılmazsa normal vuruş çıkar, ceza yok. Büyük yazıda sarılır, kutu ekran kenarı içinde.
            var hf = M.HileFirsat();
            if (hf != null)
            {
                // Metin ve stil vuruş/yazı boyu değişince kurulur; pencere açıkken her kare yeni dize ve GUIStyle ayırmaz (2026-10-28).
                int hb = Mathf.RoundToInt(11 * fu);
                if (hf != hfSon || hb != hfBoy || hfStil == null) { hfSon = hf; hfBoy = hb; hfYazi = "• " + L.T(hf.ad) + " · " + L.T(hf.jest); hfStil = new GUIStyle(Stil(small, hb, FontStyle.Bold)) { wordWrap = true }; }
                float hw = Mathf.Min(rx - lx, 300 * u), hx = Mathf.Clamp(px - hw / 2, lx, Mathf.Max(lx, rx - hw)), hh = hfStil.CalcHeight(Ic(hfYazi), hw);
                Shadowed(new Rect(hx, py - R - (Ogretici ? 28 : 8) * u - hh, hw, hh), hfYazi, hfStil, HF_RENK);
            }
        }
        HileTanim hfSon; int hfBoy; string hfYazi; GUIStyle hfStil; static readonly Color HF_RENK = new Color(0xE9 / 255f, 0x9B / 255f, 1f);   // 2026-12-19: orkide #E99BFF (rakibin hilesi = rakip rengi; eski lila #c9a0ff)
        static readonly Dictionary<string, string> PREV_TR = new Dictionary<string, string> { { "lift", "Lift" }, { "kill", "File vuruşu" }, { "jump", "Sıçrayarak smaç" }, { "smash", "Smaç" }, { "block", "Blok" }, { "drive", "Drive" }, { "push", "Push" }, { "drop", "Drop" }, { "clear", "Clear" } };
        // Online bekleme ve AFK (2026-12-12, yasin: "bir tarafın beklediğinde otomatik atış yapacak, afk kalana adil şekilde davranacak
        // bir yapı kuralım; benzer online mobil oyunları incele"). Kural Core'da zaten vardı (Uzak: 6 sn'de kısa servis kendiliğinden,
        // üst üste 3. dolumda hükmen; Oturum: 10 sn, 2026-12-14'ten beri 15 sn hiç bayt gelmezse kopma = hükmen) ama ekranda görünmüyordu: oyuncu neden
        // servisinin atıldığını ya da maçı neden kaybettiğini bilmiyor, bekleyen taraf da neyi beklediğini görmüyordu. Benzer oyunlarda
        // (sıra saatli bilardo/golf, Free Fire AFK uyarısı) ortak kalıp: saat görünür, son saniyeler duyulur, ceza öncesi bir uyarı.
        // Servis sırası bende: son 4 sn "Servis · n" + her saniye tık ve titreşim; ilk otomatik servisten sonra kuralın kendisi,
        // ikinciden sonra "bir kez daha" uyarısı. Rakipten 3 sn bayt gelmezse "Rakip bekleniyor · n" (kopmaya kalan). Yazı yalnız
        // saniye değişince kurulur (karede ayırma yok); hareketi azaltta da aynı (hareket yok, yalnız yazı).
        int obSn = -1, obRk = int.MinValue; string obYazi, obRkYazi;
        void OnlineBekleme(Match M)
        {
            float y = top + 52 * u, w = Mathf.Min(W - 32 * u, 320 * u);
            var st = Stil(small, Mathf.RoundToInt(13 * fu), FontStyle.Bold);
            float k = M.ServisKalan;
            if (k >= 0 && k <= 4f)
            {
                int sn = Mathf.CeilToInt(k);
                if (sn != obSn) { obSn = sn; obYazi = L.T("Servis · {0}", sn); if (sn <= 3 && sn > 0 && Event.current.type == EventType.Repaint) { root.sfx.Tik(sn == 1 ? 1320 : 990); Yerel.Hap("tick"); } }
                Shadowed(new Rect((W - w) / 2, y, w, 20 * u), obYazi, st, LIMON); y += 22 * u;
                if (M.otoServis > 0) Shadowed(new Rect((W - w) / 2, y, w, 18 * u), L.T(M.otoServis >= Match.OTO_SERVIS_HUKMEN - 1 ? "Bir kez daha süre dolarsa maç rakibe geçer" : "Süre dolunca servis kendiliğinden atılır"), Stil(small, Mathf.RoundToInt(11 * fu)), Color.white);
                y += 22 * u;
            }
            else obSn = -1;
            var ot = Online.oturum; float ss = ot != null && ot.durum == Oturum.Durum.Hazir ? ot.Sessiz : 0;
            if (ss > 3f && !M.over)
            {
                // 2026-12-14: kendi ağım yoksa sayaç bunu söyler (kopuş bende sayılır, Core/Oturum): oyuncu Wi-Fi'ye dönmesi gerektiğini görür.
                int kl = Mathf.Max(0, Mathf.CeilToInt(Oturum.SESSIZ_KOPMA - ss)), an = ot.AgYok ? -1 - kl : kl;   // an: yazı önbelleği anahtarı (iki metin)
                if (an != obRk) { obRk = an; obRkYazi = ot.AgYok ? L.T("Bağlantın koptu · {0}", kl) : L.T("Rakip bekleniyor · {0}", kl); }
                Shadowed(new Rect((W - w) / 2, y, w, 20 * u), obRkYazi, st, Color.white);
            }
            else obRk = int.MinValue;
        }
        void HedefYazi(Match M)
        {
            if (root.previewOn && root.Parmak && !root.ParmakVurdu)
            {
                var sp = root.cam.WorldToScreenPoint(Kit.W(root.previewAt.x, root.previewAt.y, .3f)); if (sp.z < 0) return; string t; PREV_TR.TryGetValue(root.previewTip ?? "", out t);
                Shadowed(new Rect(sp.x - 80 * u, H - sp.y - 20 * u, 160 * u, 18 * u), L.T(t ?? root.previewTip), Stil(small, Mathf.RoundToInt(11 * fu), FontStyle.Bold), IzRenkA(root.previewTip, .9f));
            }
            if (M.ogr != null && M.DersV == null) { var c = root.fx.HedefMerkez(M); if (c.HasValue) { var sp = root.cam.WorldToScreenPoint(c.Value); if (sp.z > 0) Plakali(new Rect(sp.x - 60 * u, H - sp.y - 9 * u, 120 * u, 18 * u), L.T("Hedef"), Stil(small, Mathf.RoundToInt(12 * fu), FontStyle.Bold), new Color(.788f, .933f, .294f, 1)); } }
        }
        // Güç yayı (2026-11-22, yasin: "oyuncu karakterinin altında... full halka değil yay, gözü yormayan"; tasarım sayfasında E2 seçildi):
        // vuruşun şiddeti oyuncunun ayağının önünde, zemine yatık üç dilimli yayla. Yanan dilim = oyunun kendi hız bandı
        // (Match.ShotPlan: < 0,75 drop, ≤ 1,7 clear/lift/push, üstü smaç/drive), yani anlam renkte değil dilim sayısında.
        // Menü dili (docs/arayuz_tasarim_dili.md §8): limon = sen, turuncu yok; parlama/nabız/flaş yok, iz 1,5 pt, dolu 2 pt,
        // %75 opak. 0,12 sn'de ease-out dolar, 0,5 sn durur, 0,25 sn'de söner; hareketi azalt açıkken dolum anlık, sönüm kalır.
        // Noktalar dünya düzleminde çizilir (Kit.W), perspektif kendiliğinden doğru; kare başına ayırma yok.
        static readonly Color LIMON = new Color(0xC9 / 255f, 0xEE / 255f, 0x4B / 255f), YAY_IZ = new Color(0xF3 / 255f, 0xEA / 255f, 0xEE / 255f, .18f), YAY_KONTUR = new Color(0x1A / 255f, 0x12 / 255f, 0x21 / 255f);   // kontur = --ink
        static readonly float[] YAY_DILIM = { 150, 113, 105, 75, 67, 30 };   // derece; 0° sağ, 90° kameraya doğru (+y)
        const float YAY_R = .55f;   // m, gölgenin hemen dışı
        int gyNo = -1; float gyT = -9, gySp; bool gyTam;
        void GucYayi(Match M)
        {
            if (M.vurusNo != gyNo) { gyNo = M.vurusNo; if (M.vurusNo > 0) { gyT = Time.unscaledTime; gySp = M.sonHiz; gyTam = M.sonQ == "perfect"; } else gyT = -9; }
            float a = Time.unscaledTime - gyT; if (a > .87f || M.me == null) return;
            float op = .75f * (a < .62f ? 1 : 1 - (a - .62f) / .25f), dol = Ayar.reduce ? 1 : 1 - Mathf.Pow(1 - Mathf.Clamp01(a / .12f), 2);
            int lv = gySp < .75f ? 1 : gySp <= 1.7f ? 2 : 3;
            for (int i = 0; i < 3; i++)
            {
                bool yan = i < lv && dol > (float)i / lv; Color c = yan ? LIMON : YAY_IZ; c.a *= op;
                // r244: yeşil salon zemininde limon kontrastı düşüktü; yanan dilimin altında koyu ince kontur (gölge/parlama değil).
                if (yan) YayCiz(M.me.x, M.me.y, YAY_DILIM[2 * i], YAY_DILIM[2 * i + 1], 3.5f * u, new Color(YAY_KONTUR.r, YAY_KONTUR.g, YAY_KONTUR.b, .45f * op));
                YayCiz(M.me.x, M.me.y, YAY_DILIM[2 * i], YAY_DILIM[2 * i + 1], (yan ? 2 : 1.5f) * u, c);
            }
            if (lv == 3 && gyTam && dol >= 1)   // tam orta: üçüncü dilimin ucunda küçük nokta (parlamaz)
            {
                float r = 24 * Mathf.Deg2Rad; var sp = root.cam.WorldToScreenPoint(Kit.W(M.me.x + YAY_R * Mathf.Cos(r), M.me.y + YAY_R * Mathf.Sin(r), 0));
                if (sp.z > 0) { var c = LIMON; c.a = op; Tex(new Rect(sp.x - 2 * u, H - sp.y - 2 * u, 4 * u, 4 * u), disk, c); }
            }
        }
        void YayCiz(float cx, float cy, float d0, float d1, float w, Color c)
        {
            const int N = 8; Vector2 on = Vector2.zero;
            for (int k = 0; k <= N; k++)
            {
                float r = (d0 + (d1 - d0) * k / N) * Mathf.Deg2Rad; var sp = root.cam.WorldToScreenPoint(Kit.W(cx + YAY_R * Mathf.Cos(r), cy + YAY_R * Mathf.Sin(r), 0));
                if (sp.z <= 0) return; var q = new Vector2(sp.x, H - sp.y); if (k > 0) Cizgi(on, q, w, c); on = q;
                Tex(new Rect(q.x - w / 2, q.y - w / 2, w, w), disk, c);   // yuvarlak uç ve ek yeri (§11.7; r244 karesinde düz kesilen parçalar arasında boşluk vardı)
            }
        }
        // Top kuyruğu (2026-11-22, aynı istek: "topun arkasını da gözü yormayacak şekilde"): yalnız senin vuruşunda, ilk 0,45 sn,
        // topun son 0,09 sn'lik yolu. Uzunluk hızdan kendiliğinden gelir (sabit zaman penceresi); opaklık ve kalınlık çıkış
        // hızına (Shuttle.v0: raket gücü, sıçrama, tepeden vuruş dahil) bağlı: drop'ta neredeyse yok, smaçta 2 pt limon çizgi.
        // Vuruş laboratuvarında TopIzi zaten yolu çizer, orada kapalı. Tampon sabit (kare başına ayırma yok).
        readonly Vector3[] kuyP = new Vector3[12]; readonly float[] kuyT = new float[12]; int kuyN; Shuttle kuyTop;
        void Kuyruk(Match M)
        {
            var s = M.s; if (s == null || s.from != "me" || M.Dril != null || s.dead || !AntIz.Cizilir(M)) { kuyTop = null; return; }
            if (s != kuyTop) { kuyTop = s; kuyN = 0; }
            float now = Time.unscaledTime, a = now - gyT; if (a > .45f) return;
            if (Event.current.type == EventType.Repaint)
            {
                if (kuyN == kuyP.Length) { for (int i = 1; i < kuyN; i++) { kuyP[i - 1] = kuyP[i]; kuyT[i - 1] = kuyT[i]; } kuyN--; }
                kuyP[kuyN] = Kit.W(s.x, s.y, s.z); kuyT[kuyN] = now; kuyN++;
            }
            float k = Mathf.Clamp01((s.v0 - 8) / 45f), op = .6f * k * (1 - a / .45f); if (op < .02f) return;
            Vector2 on = Vector2.zero; bool acik = false;
            for (int i = kuyN - 1; i >= 0; i--)
            {
                float yas = now - kuyT[i]; if (yas > .09f) break;
                var sp = root.cam.WorldToScreenPoint(kuyP[i]); if (sp.z <= 0) break; var q = new Vector2(sp.x, H - sp.y);
                if (acik) { var c = LIMON; c.a = op * (1 - yas / .09f); Cizgi(on, q, (1 + k) * u * (1 - yas / .18f), c); }
                on = q; acik = true;
            }
        }
        // Parmak izi (HTML swipeTrail): son 220 ms, vuruşta kalın, eklemeli.
        // 2026-12-13 (renkli iz): iz yalnız "vurdu/vurmadı" diyordu; oyuncu hangi vuruşu attığını topun uçuşundan çıkarıyordu. Renk
        // artık vuruşun güç sınıfını söyler (ShotPlan bandıyla aynı üç sınıf, Güç yayı'nın dilimleriyle aynı anlam):
        // yumuşak (drop, blok, slice) = --sky (bilgi rengi), orta (clear, lift, push) = beyaz, sert (smaç, sıçrayarak smaç, drive,
        // file vuruşu) = limon (--lime, sen). docs/arayuz_tasarim_dili.md §8.1: güneş, mercan ve altın kullanılmaz. Vuruştan önce iz canlı
        // önizlemenin türüyle soluk boyanır (parmak hızlandıkça renk değişir); vuruştan sonra gerçek tür. Vuruş anında son iz
        // noktasının üstünde kısa ad (Drop, Smaç…) 0,6 sn kalır; antrenmanda canlı okuma yazısı zaten söylediği için çıkmaz, ekranda
        // iki yüzen yazı varken ya da yazı bantlarından biriyle çakışırken çıkmaz (§1 üst üste yazı yok), yeni kaydırma başlayınca söner.
        // 2026-12-14 (yasin: "Bu ekidklerim hepsini düzeltelim"; profil değerlendirmesi B5): üç renk birbirine çok yakındı. Göreli
        // parlaklık --sky #A9D6FF .64, beyaz 1, limon .74: gök ile limon arası 1,15:1, beyaz ile gök 1,5:1; renk körlüğünde ve kortun
        // parlak zemininde sınıf okunmuyordu. Artık her sınıfın rengi ve şekli ayrı (§8.2 kural 5: renk tek başına anlam taşımaz):
        //   yumuşak = derin gök #7DBEFF (parlaklık .48; beyazla 2,0:1, limonla 1,5:1), ince (×0,7) ve kesik çizgi
        //   orta    = beyaz, düz, normal kalınlık
        //   sert    = limon, kalın (×1,35) ve mürekkep (#1B2340) konturlu
        // Rol tablosu aynı: gök bilgi, limon sen; güneş/mercan/altın yine yok. Önizleme yazısı da aynı gök (konturlu, mürekkeple 8:1).
        static readonly Color GOK = new Color(0x7D / 255f, 0xBE / 255f, 0xFF / 255f), IZ_KONTUR = new Color(0x1B / 255f, 0x23 / 255f, 0x40 / 255f);
        public static readonly float[] IZ_KALINLIK = { .7f, 1f, 1.35f };   // sınıf -1, 0, 1 (indeks sınıf + 1)
        const float IZ_KESIK = 13f, IZ_BOSLUK = 9f;   // yumuşak izin çizgi ve boşluk boyu (referans px)
        static int IzSinif(string tip, bool slice)
        {
            if (slice || tip == "drop" || tip == "block") return -1;
            return tip == "smash" || tip == "jump" || tip == "drive" || tip == "kill" ? 1 : 0;
        }
        static Color IzRenkA(string tip, float a) { var c = IzRenk(IzSinif(tip, false)); c.a = a; return c; }   // önizleme yazısı (HedefYazi) izle aynı renkte
        static Color IzRenk(int sinif) { return sinif > 0 ? LIMON : sinif < 0 ? GOK : Color.white; }
        int izNo = -1; float izT = -9; string izAd; int izSinif; Vector2 izYer;
        void Iz(Match M)
        {
            var tr = root.ParmakIzi; bool hit = root.ParmakVurdu; float nowS = root.DokunMs / 1000;
            if (hit && M.vurusNo != izNo && tr.Count > 0)
            {
                izNo = M.vurusNo; izT = nowS; izSinif = IzSinif(M.sonTip, M.sonSlice); var q = tr[tr.Count - 1]; izYer = new Vector2(q.x * RefK, q.y * RefK);
                string t; izAd = M.sonSlice ? "Slice" : PREV_TR.TryGetValue(M.sonTip ?? "", out t) ? L.T(t) : null;
            }
            if (tr.Count >= 2)
            {
                float now = nowS * 1000; int on = hit ? izSinif : root.previewOn && root.previewTip != null ? IzSinif(root.previewTip, false) : 0;
                var rk = IzRenk(on); float kal = IZ_KALINLIK[Mathf.Clamp(on + 1, 0, 2)]; float yol = 0;
                if (on > 0)   // sert: önce bütün konturlar, sonra limon (eklem yerinde kontur limonun üstüne binmesin)
                    for (int i = 1; i < tr.Count; i++)
                    {
                        var a = tr[i - 1]; var b = tr[i]; float age = (now - b.z) / 220; if (age > 1) continue;
                        var kc = IZ_KONTUR; kc.a = (1 - age) * (hit ? .9f : .55f) * .75f; float wpx = ((hit ? 14 : 9) * (1 - age) + 1) * RefK * kal;
                        Cizgi(new Vector2(a.x * RefK, a.y * RefK), new Vector2(b.x * RefK, b.y * RefK), wpx + 4 * RefK, kc);
                    }
                for (int i = tr.Count - 1; i >= 1; i--)   // uçtan geriye: kesik desen parmağın ucunda başlar, iz uzadıkça kaymaz
                {
                    var a = tr[i - 1]; var b = tr[i]; float age = (now - b.z) / 220; float boy = Vector2.Distance(a, b); float y0 = yol; yol += boy; if (age > 1) continue;
                    var c = rk; c.a = (1 - age) * (hit ? .9f : .55f); float wpx = ((hit ? 14 : 9) * (1 - age) + 1) * RefK * kal;
                    Vector2 pa = new Vector2(a.x * RefK, a.y * RefK), pb = new Vector2(b.x * RefK, b.y * RefK);
                    if (on < 0)
                    {
                        // kesik: parçanın [y0, y0+boy] aralığında yalnız desenin "çizgi" kısımları çizilir
                        float per = IZ_KESIK + IZ_BOSLUK, t = y0;
                        while (t < y0 + boy)
                        {
                            float faz = t % per, son = faz < IZ_KESIK ? Mathf.Min(y0 + boy, t + IZ_KESIK - faz) : Mathf.Min(y0 + boy, t + per - faz);
                            if (faz < IZ_KESIK && boy > 1e-3f) Cizgi(Vector2.Lerp(pb, pa, (t - y0) / boy), Vector2.Lerp(pb, pa, (son - y0) / boy), wpx, c);
                            t = son + 1e-3f;
                        }
                        continue;
                    }
                    Cizgi(pa, pb, wpx, c);
                }
            }
            IzAdi(M, nowS);
        }
        void IzAdi(Match M, float nowS)
        {
            float yas = nowS - izT; if (yas > .6f || izAd == null || M.ogr != null) return;
            if (root.Parmak && !root.ParmakVurdu) { izT = -9; return; }   // yeni kaydırma: önizleme yazısıyla çakışmasın
            if (floats.Count >= 2) return;
            float h = 18 * u, w = 150 * u, y = Mathf.Clamp(izYer.y - 34 * u, 60 * u, H - 80 * u), x = Mathf.Clamp(izYer.x - w / 2, 8 * u, W - w - 8 * u);
            foreach (var r in yerDolu) if (y < r.yMax && y + h > r.yMin) return;
            var c = IzRenk(izSinif); c.a = yas > .4f ? 1 - (yas - .4f) / .2f : 1;
            Konturlu(new Rect(x, y, w, h), izAd, Stil(small, Mathf.RoundToInt(13 * fu), FontStyle.Bold), c, Mathf.Max(1.2f, 1.8f * u));
        }
        // Vuruş laboratuvarı (2026-10-30): oyuncunun son iki topunun yolu kortta kalır (yenisi limon, öncekisi soluk beyaz),
        // düştüğü yer noktayla. Dünya noktaları tutulur, her karede yeniden yansıtılır (kamera kayınca iz yerinde kalsın).
        readonly List<List<Vector3>> izler = new List<List<Vector3>>(); Shuttle izTop;
        void TopIzi(Match M)
        {
            if (M.Dril == null || !AntIz.acik) { izler.Clear(); izTop = null; return; }   // 2026-12-24 (yasin: "topun yeşil izi silinebilir olmalı"): kapalıyken yol tutulmaz da
            var s = M.s;
            if (Event.current.type == EventType.Repaint && s != null && s.from == "me" && s.z > 0)
            {
                if (s != izTop) { izTop = s; izler.Add(new List<Vector3>()); if (izler.Count > 2) izler.RemoveAt(0); }
                var l = izler[izler.Count - 1]; var p = Kit.W(s.x, s.y, s.z); if (l.Count == 0 || (l[l.Count - 1] - p).sqrMagnitude > .04f) l.Add(p);
            }
            for (int k = 0; k < izler.Count; k++)
            {
                var l = izler[k]; bool yeni = k == izler.Count - 1; var c = yeni ? new Color(.788f, .933f, .294f, .8f) : new Color(1, 1, 1, .35f);
                Vector2 on = Vector2.zero; bool acik = false;
                foreach (var w in l)
                {
                    var sp = root.cam.WorldToScreenPoint(w); if (sp.z <= 0) { acik = false; continue; }
                    var q = new Vector2(sp.x, H - sp.y); if (acik) Cizgi(on, q, (yeni ? 3 : 2) * u, c); on = q; acik = true;
                }
                if (acik && (!yeni || izTop == null || izTop.dead || izTop.z <= 0)) Tex(new Rect(on.x - 5 * u, on.y - 5 * u, 10 * u, 10 * u), disk, c);
            }
        }
        // Vuruş sonuç kartı: her topun ardından 3,5 sn; ilk satır ✓/✗ ve vuruşun adı, ikinci satır ölçüler (file payı, çizgiye
        // uzaklık, hız). Durum yalnız renkle değil işaretle de okunur; satırlar Sigdir ile sığar (Dynamic Type).
        int vkNo = -1; Match vkM; float vkT; string vk1, vk2;
        GUIStyle vkTek, vkTaban; string vk3;
        void VurusKart(Match M, float alt)
        {
            var o = M.drOlcum; if (o == null) return;
            if (M.drOlcumNo != vkNo || vkM != M)
            {
                vkM = M; vkNo = M.drOlcumNo; vkT = DersSaat;
                vk1 = (o.hedef ? "✓ " : "✗ ") + L.T(o.ad) + " · " + (o.hedef ? L.T("hedefte") : L.T(o.neden ?? "Alana düşmedi"));
                var p = new List<string>();
                if (!o.file && !float.IsNaN(o.gec)) p.Add(L.T("Fileyi {0} cm geçti", Mathf.Max(0, Mathf.RoundToInt(o.gec * 100))));
                if (!o.file && !o.disari) p.Add(L.T(o.dip ? "Dip çizgiye {0} m" : "Fileye {0} m", o.mesafe.ToString("0.0", L.Kultur)));
                p.Add(L.T("{0} km/s", Mathf.RoundToInt(o.hiz)));
                vk2 = string.Join(" · ", p.ToArray()); vk3 = p.Count < 2 ? vk2 : p[0] + "\n" + string.Join(" · ", p.GetRange(1, p.Count - 1).ToArray());
            }
            float t = DersSaat - vkT; if (t > 3.5f) return;
            float a = Ayar.reduce ? 1 : Mathf.Clamp01(Mathf.Min(t / .15f, (3.5f - t) / .4f));
            float w = rx - lx, iw = w - 32 * u; var s1 = Glif(Sigdir(leftB, vk1, iw), vk1); var t13 = Stil(left, Mathf.RoundToInt(13 * fu)); if (vkTaban != t13) { vkTaban = t13; vkTek = new GUIStyle(t13) { wordWrap = false }; }
            // Ölçüm satırı 13, sığmazsa 11'e kadar küçülür; uzun dilde (en, ms, ja, 320) ölçülerin arasından ikiye bölünür: "km/h" tek başına kalmasın (r1311)
            string m2 = vk2; var s2 = vkTek; if (s2.CalcSize(Ic(m2)).x > iw - 4 * u) { s2 = Stil(vkTek, Mathf.RoundToInt(11 * fu)); if (s2.CalcSize(Ic(m2)).x > iw - 4 * u) { m2 = vk3; s2 = Sigdir(vkTek, m2, iw - 4 * u); } }
            float h1 = s1.CalcSize(Ic(vk1)).y, h2 = s2.CalcSize(Ic(m2)).y, h = h1 + h2 + 16 * u; var r = new Rect(lx, alt - h, w, h);
            DersYuzey(); Boya(r, dersKutu, new Color(1, 1, 1, a));   // 2026-12-27: üstteki kartla aynı yüzey; durum ✓/✗ ve renkte
            SimgeliYaz(new Rect(r.x + 16 * u, r.y + 8 * u, iw, h1), vk1, Sigdir(leftB, vk1, iw), o.hedef ? new Color(.788f, .933f, .294f, a) : new Color(.976f, .824f, .447f, a));   // ✓/✗ çizilmiş simge (2026-12-19)
            GUI.color = new Color(.839f, .886f, 1, a); GUI.Label(new Rect(r.x + 16 * u, r.y + 8 * u + h1, iw, h2), m2, s2); GUI.color = Color.white;
        }
        void Cizgi(Vector2 a, Vector2 b, float w, Color c)
        {
            var d = b - a; float l = d.magnitude; if (l < .5f) return; float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            var m = GUI.matrix; GUIUtility.RotateAroundPivot(ang, a); Fill(new Rect(a.x, a.y - w / 2, l, w), c); GUI.matrix = m;
        }
        void KesikCizgi(Vector2 a, Vector2 b, float w, Color c, float on, float off)
        {
            var d = b - a; float l = d.magnitude; if (l < 1) return; var n = d / l;
            for (float t = 0; t < l; t += on + off) Cizgi(a + n * t, a + n * Mathf.Min(l, t + on), w, c);
        }
        // Antrenman: canlı parmak izi (kesikli yol + onu izleyen nokta), bilgi adımı çerçevesi, antrenör çağrısı.
        void OgrIz(Match M)
        {
            var o = M.ogr; var a = M.OgrA(); if (a == null || root.paused) return; if (a.v != null) { DersElCiz(); return; }   // 2026-12-26 dersler: HudDers.cs
            float now = Time.unscaledTime, nab = Ayar.reduce ? 1 : .6f + .4f * Mathf.Sin(now * 6), K = RefK;
            if (a.bilgi != null)
            {
                // nefes adımı alttaki nefes çubuğunu gösterir (çerçeve smaç gücü bloğunda), ok çubuğun üstüne iner
                if (a.bilgi == "nefes") Ok(new Vector2(W / 2, H - bot - 90 * K), new Vector2(W / 2, H - bot - 44 * K), new Color(.788f, .933f, .294f, nab), false);
                else Ok(new Vector2(W / 2, H - bot - 80 * K), new Vector2(W / 2, H - bot - 30 * K), new Color(.788f, .933f, .294f, nab), false);
                return;
            }
            if (a.drill)
            {
                if (o.cagri == null || M.s == null || M.s.dead || M.s.from != "op") return;
                var p = root.cam.WorldToScreenPoint(Kit.W(M.me.x, M.me.y, 0)); float yy = Mathf.Min(H - p.y - 120 * K, H * .62f), b = Ayar.reduce ? 1 : 1 + .06f * Mathf.Max(0, 1 - (M.realClock - o.cagriT) * 3);
                Shadowed(new Rect(lx, yy - 44 * K, rx - lx, 20 * K), L.T("Antrenör diyor"), Stil(small, Mathf.RoundToInt(12 * fu), FontStyle.Bold), Kit.Hex("#D6E2FF"));
                SkorCiz(new Rect(lx, yy - 24 * K, rx - lx, 40 * K), UiKok.Buyuk(L.T(Match.OGR_AD[o.cagri])) + "!", Stil(big, Mathf.RoundToInt(30 * fu)), Kit.Hex("#C9EE4B"), b);   // büyüme ölçekle, boyla değil (2026-11-12, atlas)
                return;
            }
            // görev: yolun kendisi sahnenin içinde, derslerle aynı iz (HudDers.DrilIz); "Böyle kaydır, sonra sen dene" rayda (GorevRay), burada yalnız el
            if (!drilVar) return;
            DersElCiz();
        }
        void Ok(Vector2 a, Vector2 b, Color c, bool kisa)
        {
            float k = 12 * RefK, ang = Mathf.Atan2(b.y - a.y, b.x - a.x); if (!kisa) Cizgi(a, b, 3 * RefK, c);
            Cizgi(b, b - new Vector2(Mathf.Cos(ang - .5f), Mathf.Sin(ang - .5f)) * k, 3 * RefK, c); Cizgi(b, b - new Vector2(Mathf.Cos(ang + .5f), Mathf.Sin(ang + .5f)) * k, 3 * RefK, c);
        }
        // Çizgi kamerası (HTML hawkEye): ekranın üstünde yaylı büyüyen daire, içinde düşüş noktası 1 m = 300 px büyütmeyle,
        // çizgiler (4 cm, alanın içinde), .36 sn sonra mantar izi (Ø 26 mm) ve karar santimle.
        void HawkCiz(Match M)
        {
            var h = hawk; float e = Mathf.Min(1, h.t / .18f), k = 1 + 2.7f * Mathf.Pow(e - 1, 3) + 1.7f * Mathf.Pow(e - 1, 2), fade = h.t > 1.25f ? 1 - (h.t - 1.25f) / .25f : 1;
            float R = 74 * RefK * k, cx = W / 2, cy = H * .22f; var sa = CourtView.SAHA[M.saha];
            Tex(new Rect(cx - R - 4, cy - R - 4, 2 * R + 8, 2 * R + 8), disk, new Color(27 / 255f, 35 / 255f, 64 / 255f, .9f * fade));
            var kc = Kit.Hex(sa.kort); kc.a = fade; Tex(new Rect(cx - R, cy - R, 2 * R, 2 * R), disk, kc);
            float S = 300 * RefK * k, lw = .04f * S; float x0, x1, y0, y1; M.SinirPublic(h.serve, out x0, out x1, out y0, out y1);
            HawkBlok(cx, cy, R, fade, (x0 - h.x) * S, -R, lw, 2 * R); HawkBlok(cx, cy, R, fade, (x1 - h.x) * S - lw, -R, lw, 2 * R);
            HawkBlok(cx, cy, R, fade, -R, -(y0 - h.y) * S - lw, 2 * R, lw); HawkBlok(cx, cy, R, fade, -R, -(y1 - h.y) * S, 2 * R, lw);
            if (h.t > .36f) { float q = Mathf.Min(1, (h.t - .36f) / .12f), rc = .013f * S * q; Tex(new Rect(cx - rc, cy - rc, 2 * rc, 2 * rc), disk, h.icerde ? new Color(.788f, .933f, .294f, .95f * fade) : new Color(1, .48f, .42f, .95f * fade)); }
            Tex(new Rect(cx - R - 2, cy - R - 2, 2 * R + 4, 2 * R + 4), ringK, new Color(1, 1, 1, fade));
            // Başlık yalnız ilk 3 çizgi kamerasında (2026-11-14 inceleme, fikir 17:05 #4): kıl payı maçta sık, başlık + karar + sayı
            // nedeni üç yazı ediyordu; daire kendini anlatıyor. Karar satırı rengin yanında yazıyla kalır (renk körlüğü).
            if (h.baslik) Shadowed(new Rect(cx - 100 * u, cy - R - 22 * u, 200 * u, 16 * u), L.T("ÇİZGİ KAMERASI"), tiny, new Color(.839f, .886f, 1, fade));
            if (h.t > .36f) Shadowed(new Rect(cx - 150 * u, cy + R + 6 * u, 300 * u, 28 * u), h.yazi, Stil(mid, Mathf.RoundToInt(20 * fu)), h.icerde ? new Color(.788f, .933f, .294f, fade) : new Color(1, .48f, .42f, fade));
        }
        // İlk Usta maçı kartı (2026-10-31 Ar-Ge U4, yasin "ilerle ve devam et"): Usta'ya ilk giren oyuncu ana ekrandaki tek satır
        // dışında koşunun kendisinde olduğunu, nasıl koşulduğunu ve iki halkanın anlamını bilmiyordu. Yalnız ilk Usta maçında,
        // ilk sayı bitene dek görünür (oyunu durdurmaz, ralli başlayınca da okunur); sonra tuytop_usta_kart ile bir daha çıkmaz.
        const string USTA_KART = "tuytop_usta_kart"; int ustaKart = -1; GUIStyle ustaKartSt;
        public void UstaKartSifirla() { PlayerPrefs.DeleteKey(USTA_KART); ustaKart = -1; }   // ekran turu
        // 2026-12-17 (yasin: "tüm önerilerini uygula"): maç ortası mola kartı. Başlık ve skor, koç ipucu (maç sonu ipucunun
        // cümleleri, çevrili), rakibin yeni planı ve "Geçmek için dokun". Metin skor, dil ya da yazı boyu değişince bir kez kurulur
        // (OnGUI kare başına birkaç kez geçer). Kart dokunuşu engellemez (blocks'a girmez): her yere dokunmak molayı geçer.
        Match mkM; int mkA = -1, mkB = -1, mkT = -1; string mkDil, mkBas, mkSkor, mkMetin, mkGec; float mkFu; GUIStyle mkSt, mkGecSt, mkSkorSt;
        static readonly Color MOLA_RENK = new Color(.976f, .824f, .447f), KRITIK_BEN = new Color(.976f, .824f, .447f), KRITIK_RAKIP = new Color(.914f, .608f, 1);   // 2026-12-19 Stadyum Pop: altın ödül/an, orkide rakip
        float MolaKart(Match M, float y)
        {
            if (mkM != M || mkA != M.sc[0] || mkB != M.sc[1] || mkT != M.taktik || mkDil != L.Dil || mkFu != fu)
            {
                mkM = M; mkA = M.sc[0]; mkB = M.sc[1]; mkT = M.taktik; mkDil = L.Dil; mkFu = fu;
                mkBas = L.T("Mola"); mkSkor = M.sc[0] + "–" + M.sc[1]; mkGec = L.T("Geçmek için dokun");
                object ia = M.molaArg; string ip = M.molaIpucu == null ? null : ia == null ? L.T(M.molaIpucu) : L.T(M.molaIpucu, ia is string ? L.Cumle((string)ia) : ia);
                string plan = Match.TaktikYazi(M.taktik); plan = plan == null ? null : L.T(plan, M.RakipAd(false));
                mkMetin = ip == null ? plan : plan == null ? ip : ip + "\n" + plan;
                mkSt = new GUIStyle(left) { wordWrap = true, fontSize = Mathf.RoundToInt(14 * fu) };
                mkGecSt = new GUIStyle(left) { wordWrap = true, fontSize = Mathf.RoundToInt(12 * fu) };
                mkSkorSt = new GUIStyle(leftB) { alignment = TextAnchor.UpperRight, fontSize = Mathf.RoundToInt(20 * fu) };
            }
            float w = ColW, x = ColX, iw = w - 32 * u;
            var bs = Stil(leftB, Mathf.RoundToInt(20 * fu)); float sw = mkSkorSt.CalcSize(Ic(mkSkor)).x, bh = 26 * u;
            float mh = string.IsNullOrEmpty(mkMetin) ? 0 : mkSt.CalcHeight(Ic(mkMetin), iw), gh = mkGecSt.CalcHeight(Ic(mkGec), iw), h = bh + mh + gh + 28 * u;
            var r = new Rect(x, y, w, h); GUI.Box(r, GUIContent.none, card);
            var o = GUI.color; GUI.color = MOLA_RENK; GUI.DrawTexture(new Rect(x, y, 6 * u, h), Texture2D.whiteTexture); GUI.color = o;
            Etk(new Rect(x + w - 16 * u - sw, y + 8 * u, sw, bh), mkSkor, mkSkorSt);
            Etk(new Rect(x + 16 * u, y + 8 * u, iw - sw - 8 * u, bh), mkBas, bs);
            if (mh > 0) GUI.Label(new Rect(x + 16 * u, y + 12 * u + bh, iw, mh), mkMetin, mkSt);
            GUI.color = new Color(1, 1, 1, .7f); GUI.Label(new Rect(x + 16 * u, y + 16 * u + bh + mh, iw, gh), mkGec, mkGecSt); GUI.color = o;
            return y + h + 8 * u;
        }
        // Kritik sayı şeridi (Core/Mola, Match.KritikYazi): maç sayısında ortada büyük yazı, ilk vuruşa dek. Servis şeridi aynı
        // yazıyı artık göstermez (iki kez okunmasın). Online'da da görünür (yalnız görünüm).
        static bool KritikMsg(string m) { return m == "Maç sayısı" || m == "Rakibin maç sayısı" || m == "Son sayı kazanır"; }
        void KritikSerit(Match M)
        {
            string k = M.KritikYazi; if (k == null) return;
            Shadowed(new Rect(lx, H * .34f, rx - lx, 52 * u), L.Cumle(k), mid, k == "Rakibin maç sayısı" ? KRITIK_RAKIP : KRITIK_BEN);
        }
        float UstaKart(Match M, float y)
        {
            if (M.easy || M.Dril != null) return y;
            if (ustaKart < 0) ustaKart = PlayerPrefs.GetInt(USTA_KART, 0);
            if (ustaKart > 0) return y;
            if (M.sc[0] + M.sc[1] > 0) { ustaKart = 1; PlayerPrefs.SetInt(USTA_KART, 1); Ayar.KaydetSonra(); return y; }   // Save sayı/rekor karesinde değil, ertelenen kayıtta (İnceleme 2026-11-16 12:05 #5)
            if (ustaKartSt == null || ustaKartSt.fontSize != Mathf.RoundToInt(13 * fu)) ustaKartSt = new GUIStyle(left) { wordWrap = true, fontSize = Mathf.RoundToInt(13 * fu) };
            float w = ColW, x = ColX, iw = w - 32 * u;
            string bas = L.T(M.kosuYardim ? "Yarı yardımlı: koşu senin" : "Pro: koşu senin"), metin = L.T("Ayak izlerinin yanına dokun, oyuncun yerini alır; başka yere dokunursan oraya koşar. Top parlayınca kaydır.") + "\n" + L.T("Düz halkanın içindeysen tam vuruş, kesik halkadaysan uzanırsın.") + (M.kosuYardim ? "\n" + L.T("Geç kalırsan oyuncun topa kendisi koşar; dokunursan yine sen yönlendirirsin.") : "");
            var bs = Stil(leftB, Mathf.RoundToInt(18 * fu)); float bh = bs.CalcHeight(Ic(bas), iw), mh = ustaKartSt.CalcHeight(Ic(metin), iw), h = bh + mh + 24 * u;
            var r = new Rect(x, y, w, h); GUI.Box(r, GUIContent.none, card);
            var o = GUI.color; GUI.color = Kit.Hex("#C9EE4B"); GUI.DrawTexture(new Rect(x, y, 6 * u, h), Texture2D.whiteTexture); GUI.color = o;
            Etk(new Rect(x + 16 * u, y + 8 * u, iw, bh), bas, bs);
            GUI.Label(new Rect(x + 16 * u, y + 12 * u + bh, iw, mh), metin, ustaKartSt);
            return y + h + 8 * u;
        }
        int gucK = -2; string gucEn; string gucYazi; GUIStyle gucSt;
        // Kartın yer ve imza/laf satırları (2026-11-16 inceleme, fikir 07:05 #4): kart ilk servis ve ralli karelerinin üstünde açık;
        // eskiden her OnGUI geçişinde iki metin birleştirme + yeni GUIStyle ayrılıyordu. Metin rakip/laf/dil değişince bir kez,
        // sarmalı stil tabanı leftWrap deseniyle bir kez, boy Stil() önbelleğinden.
        Style kartSt; bool kartLaf; string kartEn; string kartLafMetin, kartYer, kartSatir; GUIStyle leftBWrap, leftBWrapTaban;
        float RakipKart(Match M, float y)
        {
            // HTML rkGir: yukarıdan 10 px, solarak, .22 sn (hareketi azaltta anında)
            float gk = Ayar.reduce ? 1 : Mathf.Clamp01((1.5f - root.rakipKartT) / .22f); gk = 1 - (1 - gk) * (1 - gk); float y0 = y; y -= (1 - gk) * 10 * u;
            GUI.contentColor = GUI.backgroundColor = new Color(1, 1, 1, gk);
            var st = M.stil; float w = ColW, x = ColX, h = 92 * u;
            // 2026-12-20 rakip karnesi satırı (GameRoot.kartKarne, öneri belgesi #2/#12): yer satırının altında, sarmalı; kart o kadar uzar.
            if (leftWrap == null || leftWrapTaban != left) { leftWrap = new GUIStyle(left) { wordWrap = true }; leftWrapTaban = left; }
            string kk = root.kartKarne; var kkSt = kk != null ? Stil(leftWrap, Mathf.RoundToInt(12 * fu)) : null;
            float kkH = kk != null ? Mathf.Max(18 * u, kkSt.CalcHeight(Ic(kk), w - 24 * u)) + 2 * u : 0; h += kkH;
            // İpucu/imza satırı büyük yazıda iki satırı aşınca kartın altından taşıyordu (36 birimlik kutu); kart onun boyuna da uzar.
            bool insan = root.mod == Mod.Online && M.uzak != null;   // 2026-12-27: online rakip insan, tarz ve taktik satırı yok (GameRoot.OnlineKartAlt)
            if (insan && (kartSt != st || kartEn != L.Dil)) { kartSt = st; kartLaf = false; kartEn = L.Dil; kartLafMetin = null; kartSatir = null; kartYer = root.OnlineKartAlt(); }
            if (insan) h = (kartYer != null ? 60 : 42) * u + kkH;
            float satH = 36 * u; if (kartSatir != null && kartSt == st) { var ss = Stil(root.girisT > 0 && root.girisLaf != null ? (leftBWrap ?? leftWrap) : leftWrap, Mathf.RoundToInt((root.girisT > 0 && root.girisLaf != null ? 14 : 12) * fu)); satH = Mathf.Max(satH, ss.CalcHeight(Ic(kartSatir), w - 24 * u)); h += satH - 36 * u; }
            var r = new Rect(x, y, w, h); blocks.Add(r); GUI.Box(r, GUIContent.none, card);
            var oc = Kit.Hex(Match.OpRenk(st, Ayar.FORMA)); oc.a = gk; GUI.color = oc; GUI.DrawTexture(new Rect(x, y, 6 * u, h), Texture2D.whiteTexture); GUI.color = Color.white;
            // Güç (2026-11-14 hikâye, Core/Hikaye): kariyer basamağında adın sağında, kartın tek sayısı; yazı önbellekli (OnGUI kare
            // başına iki kez geçer). Ad kısa (en uzun "Blaze"), sağdaki sayı ona değmez; adın kutusu sayının solunda biter.
            float gw = 0;
            if (st.kariyer >= 0)
            {
                if (gucK != st.kariyer || gucEn != L.Dil) { gucK = st.kariyer; gucEn = L.Dil; gucYazi = L.T("Güç {0}", Hikaye.Guc(st.kariyer)); }
                if (gucSt == null || gucSt.fontSize != Mathf.RoundToInt(15 * fu)) gucSt = new GUIStyle(leftB) { alignment = TextAnchor.UpperRight, fontSize = Mathf.RoundToInt(15 * fu) };
                gw = gucSt.CalcSize(Ic(gucYazi)).x; Etk(new Rect(x + w - 16 * u - gw, y + 12 * u, gw, 22 * u), gucYazi, gucSt); gw += 8 * u;
            }
            var adSt = Stil(leftB, Mathf.RoundToInt(20 * fu)); if (insan) adSt = Sigdir(adSt, st.isim, w - 24 * u);   // oyuncunun kendi adı uzun olabilir
            Etk(new Rect(x + 16 * u, y + 8 * u, w - 24 * u - gw, 26 * u), st.isim, adSt);
            var kb = KariyerVeri.Al(st.kariyer); var im = st.patron ? KariyerVeri.Imza(st.imza) : null;   // serbest maçta taban tarz imzayı taşır ama atmaz
            bool laf = root.girisT > 0 && root.girisLaf != null;
            if (!insan && (kartSt != st || kartLaf != laf || kartEn != L.Dil || (laf && kartLafMetin != root.girisLaf)))
            {
                kartSt = st; kartLaf = laf; kartEn = L.Dil; kartLafMetin = root.girisLaf;
                kartYer = kb != null ? L.T(st.ad) + " · " + L.T(kb.yer) : L.T(st.ad);
                kartSatir = laf ? "“" + L.T(root.girisLaf) + "”" : im != null ? L.T(im.ad) + ": " + L.T(im.cevap) : L.T(st.ipucu);
            }
            if (kartYer != null) Etk(new Rect(x + 16 * u, y + 34 * u, w - 24 * u, 18 * u), kartYer, insan ? Sigdir(left, kartYer, w - 24 * u) : left);
            if (kk != null) Etk(new Rect(x + 16 * u, y + (kartYer != null ? 52 : 34) * u, w - 24 * u, kkH - 2 * u), kk, kkSt);
            // Patron (final): ipucu yerine imza vuruşu ve cevabı (tasarım §3.3: kart rakibin tek fikrini söyler; finalde o fikir imzadır)
            // Rakip girişi (ilk kez, GameRoot.GirisKur): giriş süresince tarzın lafı tırnakla, sonra imza/ipucu satırı.
            if (leftWrap == null || leftWrapTaban != left) { leftWrap = new GUIStyle(left) { wordWrap = true }; leftWrapTaban = left; }
            if (leftBWrap == null || leftBWrapTaban != leftB) { leftBWrap = new GUIStyle(leftB) { wordWrap = true }; leftBWrapTaban = leftB; }
            if (kartSatir != null) Etk(new Rect(x + 16 * u, y + 54 * u + kkH, w - 24 * u, satH), kartSatir, Stil(laf ? leftBWrap : leftWrap, Mathf.RoundToInt((laf ? 14 : 12) * fu)));
            GUI.contentColor = GUI.backgroundColor = Color.white;
            if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition) ) { if (root.girisT > 0) root.GirisAtla(); else root.rakipKartT = 0; }   // dokununca hemen kapanır
            return y0 + h + 8 * u;
        }
        // Sonsuz ralli sayacı: vuruş, kademe (1'den), rekor. Kademe sayıyla yazılır, hızlanma yalnız hissedilmesin.
        static string SonsuzSayac(Training o) { return L.T("{0} vuruş · Hız {1} · Rekor {2}", o.isabet, Sonsuz.Kademe(o.isabet) + 1, Mathf.Max(GameRoot.SonsuzRekor, o.isabet)); }
        // Ralli sırasındaki sayaç (2026-11-06 Ar-Ge 22:03 #4, küçültülmüş): oyuncunun tek sorusu "kaçtayım"; "Hız" sayısı kalktı
        // (kademe atlayınca "Hızlanıyor" yazısı + ses + titreşim söylüyor), rekor geçilince sayı sessizce eşitlenmek yerine
        // "Yeni rekor" yazar. Duraklat üç bilgiyi tutar (SonsuzSayac).
        static string SonsuzSayacKisa(Training o)
        {
            int r = GameRoot.SonsuzRekor;
            return r <= 0 ? L.T("{0} vuruş", o.isabet) : o.isabet > r ? L.T("{0} vuruş · Yeni rekor", o.isabet) : L.T("{0} vuruş · Rekor {1}", o.isabet, r);
        }
        // Antrenman kartı yazı önbelleği (2026-11-11 inceleme, fikir 22:05 #4): kart her OnGUI geçişinde (karede en az iki) iki
        // new string, string.Join + ConvertAll + lambda, params object[] kutulamalı L.T ve met birleştirmesi kuruyordu; en hızlı
        // top akışının olduğu Sonsuz rallide GC kaynaklı uzun kare tam topun geldiği ana denk gelebiliyordu. Ralli yazısıyla aynı
        // kalıp: yazılar yalnız adım/sayaç/rekor/dil değişince bir kez kurulur, OnGUI okur. Sonsuz için iki biçim (Duraklat'ta
        // Hız'lı, kartta kısa) bilerek ayrı kalır (6 Kas kararı: rallide tek soru "kaçtayım").
        string ogrSay, ogrSayac, ogrMet, ogrTek; Training ogrYO; OgrAdim ogrYA; int ogrYI = -1, ogrYN, ogrYDene, ogrYIsabet, ogrYRekor; string ogrYEn; bool ogrYIz, ogrYDur;
        bool OgrYaziGuncel(Training o, OgrAdim a)
        {
            int rk = GameRoot.SonsuzRekor; string en = L.Dil; bool iz = o.izsiz;
            if (o == ogrYO && a == ogrYA && o.i == ogrYI && o.n == ogrYN && o.dene == ogrYDene && o.isabet == ogrYIsabet && rk == ogrYRekor && en == ogrYEn && iz == ogrYIz && o.dur == ogrYDur) return true;
            ogrYO = o; ogrYA = a; ogrYI = o.i; ogrYN = o.n; ogrYDene = o.dene; ogrYIsabet = o.isabet; ogrYRekor = rk; ogrYEn = en; ogrYIz = iz; ogrYDur = o.dur; return false;
        }
        void OgrYazi(Training o, OgrAdim a)
        {
            if (OgrYaziGuncel(o, a)) return;
            string ilr = a.drill ? L.T(" · Top {0}/{1} · Doğru {2}", o.dene, Match.OGR_CAGRI, o.isabet) : a.bilgi != null ? "" : " · " + new string('●', o.n) + new string('○', Match.OGR_TEKRAR - o.n) + " " + o.n + "/" + Match.OGR_TEKRAR;
            ogrSay = L.T("Antrenman {0}/{1}{2}", o.i + 1, o.liste.Count, ilr);
            // 2026-10-26 antrenman görevi: sayaç top/isabet ve yıldız eşikleri (sayıyla; yıldız simgesi tek başına okunmaz)
            if (a.dril == Sonsuz.Tanim) ogrSay = SonsuzSayacKisa(o);
            else if (a.dril == Sonsuz.SerbestTanim) ogrSay = L.T("Sayı yok, top hiç bitmez");   // serbest antrenman: sayaç yok
            else if (a.dril != null) ogrSay = L.T("Görev · Top {0}/{1} · Hedefte {2} · Yıldız eşikleri {3}", Mathf.Min(o.dene, a.dril.top), a.dril.top, o.isabet, string.Join("/", System.Array.ConvertAll(a.dril.esik, e => e.ToString())));
            ogrSayac = a.dril == Sonsuz.Tanim ? SonsuzSayacKisa(o) : a.dril == Sonsuz.SerbestTanim ? ogrSay : a.dril != null ? L.T("Top {0}/{1} · Hedefte {2}", Mathf.Min(o.dene, a.dril.top), a.dril.top, o.isabet) : a.drill ? L.T("Top {0}/{1} · Doğru {2}", o.dene, Match.OGR_CAGRI, o.isabet) : o.n + "/" + Match.OGR_TEKRAR;
            string tek = a.dril != null ? Rehber.GorevNasil(a.dril.id) : null; ogrTek = tek != null ? L.T(tek) : null;
            ogrMet = (o.izsiz ? L.T("Bir daha, bu sefer iz yok. ") : "") + (a.servis == null && a.bilgi == null && !a.drill && a.dril == null && !o.dur ? L.T("Top sana gelince oyun duracak. ") : "") + L.T(a.met);
        }
        // Antrenman görevi kartı (2026-12-27, yasin: "burada öğretici kılavuz çizgileri info alanı kısımlarını da modern tasarıma
        // kavuşturalım"): derslerle aynı yüzey, yazı ve hız rayı (HudDers.cs). Sayaç ve Bitir üstteki rayda (GorevRay).
        // Oynarken [ad · ? · i], altında tek satır (canlı okuma ya da kısa ipucu; ilk topta talimatın kendisi) ve hız rayı.
        // "?" açıklamalı kartı açar; "i" kartı sağ kenarda tek düğmeye indirir (yasin 13 Kas: "i butonuyla hide edilebilir, kenarda yer
        // kaplamayan şekilde durabilir"; tercih kalıcı, tuytop_ogr_gizli). Bilgi adımları (oyun duruyor) gizlenemez. Sonsuz rallide ve
        // serbest antrenmanda kart baştan kapalıdır (yasin 27 Kas: "info butonu kenarda dursun görüşümüzü kapatmasın").
        float OgrKart(Match M, float y)
        {
            var o = M.ogr; var a = M.OgrA(); if (a == null) return y; if (a.v != null) return DersKart(M, y);   // 2026-12-26 dersler: HudDers.cs
            DersYuzey(); y = top + BH + 8 * u; float w = ColW, x = ColX, pay = 16 * u, iw = w - 2 * pay; string adimDril = a.dril != null ? a.dril.id : "";
            if (o.i != ogrAdimI || !ReferenceEquals(adimDril, ogrAdimDril)) { ogrAdimI = o.i; ogrAdimDril = adimDril; ogrDetay = false; }
            bool kenarda = a.bilgi == null && (a.dril == Sonsuz.Tanim || a.dril == Sonsuz.SerbestTanim ? !ogrDetay : OgrGizli);
            if (kenarda) { if (KenarBilgi(rx - BH, y)) { if (a.dril == Sonsuz.Tanim || a.dril == Sonsuz.SerbestTanim) ogrDetay = true; else OgrGizli = false; } return y + BH + 8 * u; }
            OgrYazi(o, a); int? hb = M.OgrHedefBolge(a);
            // canlı okuma: parmak ekrandayken "şu an bıraksan ne çıkar", sonra 2,2 sn "Çıkan"
            string tip; float sp; root.CanliOkuma(out tip, out sp); bool canliVar = root.Parmak && (tip != null || sp > 0); string canli = null; bool ok = false; float igne = -1;
            if (a.bilgi == null && !(a.dril != null && a.dril.olcu == "split"))   // split görevinde vuruş türü ölçülmez: canlı okuma yanıltır
            {
                // 2026-12-05 (aynı tur): canlı okuma yazısı parmak ekrandayken her OnGUI çağrısında yeniden birleştiriliyordu; girdi
                // (tür, uygunluk, kip) değişmedikçe önbellekteki dize kullanılır.
                if (canliVar) { ok = M.OgrUygunCanli(a, tip, false); igne = sp; canli = CanliYazi(1, ok, tip, false); }
                else if (o.sonSp >= 0 && M.realClock - o.sonT < 2.2f) { ok = M.OgrUygunCanli(a, o.sonTip, o.sonSlice); igne = o.sonSp; canli = CanliYazi(2, ok, o.sonTip, o.sonSlice); }
                else if (a.drill && o.cagri != null && M.s != null && M.s.from == "op") canli = CanliYazi(3, false, o.cagri, false);
            }
            bool ilkTop = a.dril != null || a.drill ? o.dene == 0 : o.n == 0 && o.miss == 0, tam = a.bilgi != null || ogrDetay;
            // Dar kartta satırın boyu canlı okumaya göre değişmez: parmak değince kart kıpırdamasın.
            float b = Mathf.Max(1, fu / u), h1 = Mathf.Max(26 * u * b, 32 * u), hr = hb.HasValue ? 22 * u * b : 0, dug = a.bilgi != null ? 0 : tam ? 40 * u : 40 * u + BH;
            var bs = Stil(leftB, Mathf.RoundToInt(17 * fu)); var cs = SarStil(Stil(left, Mathf.RoundToInt(13 * fu)), TextAnchor.UpperLeft);   // yazı rolleri: §3 (17 · 15 · 13)
            string ad = L.T(a.bas), kisa = L.T(a.neden), met = tam ? ogrMet : ogrTek ?? (ilkTop ? ogrMet : kisa); var ys = KartYazi(met, iw); float h2 = ys.CalcHeight(Ic(met), iw), sh = ys.lineHeight;
            float hs = tam && a.bilgi == null ? cs.CalcHeight(Ic(ogrSay), iw) + 4 * u : 0, hk = tam ? cs.CalcHeight(Ic(kisa), iw) + 4 * u : 0, hc = tam && canli != null ? sh + 4 * u : 0, hd = a.bilgi != null ? BH + 10 * u : 0;
            float h = 8 * u + h1 + 2 * u + h2 + hs + hk + hc + hr + hd + 8 * u; var r = new Rect(x, y, w, h); Boya(r, dersKutu, Color.white); blocks.Add(r); float yy = y + 8 * u;
            Etk(new Rect(x + pay, yy, iw - dug, h1), ad, OrtaSol(Sigdir(bs, ad, iw - dug)));
            if (tam) { if (a.bilgi == null && KartDugme(new Vector2(x + w - pay - 11 * u, yy + h1 / 2), "–", "−")) ogrDetay = false; }
            else { if (KartDugme(new Vector2(x + w - pay - 11 * u - BH, yy + h1 / 2), "?", "?")) ogrDetay = true; if (KartDugme(new Vector2(x + w - pay - 11 * u, yy + h1 / 2), "i", "i")) OgrGizli = true; }
            yy += h1 + 2 * u;
            if (canli != null && !tam) SimgeliYaz(new Rect(x + pay, yy, iw, sh), canli, Sigdir(Stil(leftB, Mathf.RoundToInt(15 * fu)), canli, iw - 22 * u), CanliRenk(canli)); else GUI.Label(new Rect(x + pay, yy, iw, h2), met, ys);
            yy += h2; GUI.color = DERS_SOLUK;
            if (hk > 0) { GUI.Label(new Rect(x + pay, yy + 4 * u, iw, hk), kisa, cs); yy += hk; }
            if (hs > 0) { GUI.Label(new Rect(x + pay, yy + 4 * u, iw, hs), ogrSay, cs); yy += hs; }
            GUI.color = Color.white; if (hc > 0) { SimgeliYaz(new Rect(x + pay, yy + 4 * u, iw, sh), canli, Sigdir(Stil(leftB, Mathf.RoundToInt(15 * fu)), canli, iw - 22 * u), CanliRenk(canli)); yy += hc; }
            if (hb.HasValue) { var sn = Match.OgrBolgeSinir(a); int z = hb.Value; HizRay(z == 0 ? 0 : sn[z - 1], z < sn.Length ? sn[z] : Match.OGR_MAX, sn, igne, x + pay, yy + 4 * u, iw, hr - 4 * u); yy += hr; }
            if (a.bilgi != null && Button(new Rect(x + pay, yy + 10 * u, iw, BH), "Anladım, devam", true)) M.OgrBilgiGec();
            return y + h + 8 * u;
        }
        // Kart başlığı düğmelerin hizasında: sola yaslı, dikeyde ortalı kopya (stil başına bir kez).
        static readonly Dictionary<GUIStyle, GUIStyle> ortaSol = new Dictionary<GUIStyle, GUIStyle>();
        static GUIStyle OrtaSol(GUIStyle s) { GUIStyle k; if (!ortaSol.TryGetValue(s, out k)) { if (ortaSol.Count > 64) ortaSol.Clear(); ortaSol[s] = k = new GUIStyle(s) { alignment = TextAnchor.MiddleLeft }; } return k; }

        // canlı okuma rengi: ✓ limon (senin isabetin), ✗ altın (eski turuncu yerine, Stadyum Pop'ta uyarı rengi yok), bilgi soluk
        static Color CanliRenk(string t) { return t.StartsWith("✓") ? Kit.Hex("#C9EE4B") : t.StartsWith("✗") ? Kit.Hex("#F9D272") : Kit.Hex("#D6E2FF"); }
        int ogrAdimI = -1; string ogrAdimDril; bool ogrDetay; public void OgrKartTur(bool detay, bool gizli) { ogrDetay = detay; ogrGizliK = gizli ? 1 : 0; }   // ekran turu: "?" ve "i" (kayıt yazmaz)
        string canliYazi, canliTip; int canliKip; bool canliOk, canliSlice; string canliEn;
        string CanliYazi(int kip, bool ok, string tip, bool slice)
        {
            if (canliYazi != null && kip == canliKip && ok == canliOk && slice == canliSlice && L.Dil == canliEn && ReferenceEquals(tip, canliTip)) return canliYazi;
            canliKip = kip; canliOk = ok; canliTip = tip; canliSlice = slice; canliEn = L.Dil;
            if (kip == 3) return canliYazi = L.T("Antrenör: ") + L.T(Match.OGR_AD[tip]);
            string ad = tip == null ? (kip == 1 ? L.T("Yukarı kaydır") : "") : kip == 2 && slice ? "Slice" : L.T(Match.OGR_AD.ContainsKey(tip) ? Match.OGR_AD[tip] : tip);
            return canliYazi = (ok ? "✓ " : "✗ ") + L.T(kip == 1 ? "Şu an" : "Çıkan") + ": " + ad;
        }
        static int ogrGizliK = -1;
        static bool OgrGizli
        {
            get { if (ogrGizliK < 0) { try { ogrGizliK = PlayerPrefs.GetInt("tuytop_ogr_gizli", 0); } catch { ogrGizliK = 0; } } return ogrGizliK == 1; }
            set { ogrGizliK = value ? 1 : 0; PlayerPrefs.SetInt("tuytop_ogr_gizli", ogrGizliK); Ayar.KaydetSonra(); }
        }

        // Duraklat (2026-10-30 Ar-Ge #1, yasin "yap"): maç sonu ekranının Tüycükler dili. Eskisi Unity'nin varsayılan yazısı ve
        // ekran boyu dört düz renk bloktu (r71 duraklat). Koyu mürekkep örtü, Baloo başlık, Nunito bilgi satırı; "Maça devam et"
        // maç sonundaki büyük turuncu düğme (alt satırında skor), diğerleri lacivert yuvarlak ADugme, hepsi kart genişliğinde.
        // Ses düğmesi durumu yazıyla söyler (yalnız renkle değil). Dikey: blok ortada, sığmazsa üstten başlar, alt güvenli alanı aşmaz.
        float bastanOnayT = -1, kameraOnizT = -1;
        void Pause(Match M)
        {
            float s = Mathf.Min(W / 390f, H / 844f), kt = W / H < .62f ? Mathf.Max(s, 11f / 12f * W / 375f) : s, k = kt * Ayar.YaziK; YayinStil(s, k);
            // Kamera önizlemesi (2026-11-11 inceleme, fikir 21:05 #2): açı çipine dokununca örtü 0,6 sn %30'a iner ki yeni açı arkada
            // görülsün, sonra 0,25 sn'de geri koyulaşır. Hareketi azaltta da aynı (yalnız saydamlık, hareket yok).
            float kd = kameraOnizT < 0 ? 9 : Time.unscaledTime - kameraOnizT, oa = kd < .6f ? .30f : kd < .85f ? Mathf.Lerp(.30f, .86f, (kd - .6f) / .25f) : .86f;
            // 2026-11-23 inceleme (fikir 17:06 #5): duraklat bir karede beliriyordu (maç → örtü sert kesme). 0,15 sn'de örtü ve içerik
            // birlikte solarak gelir (oyuncunun sık tetiklediği eylem, kısa); düğmeler solma bitmeden de çalışır. Hareketi azaltta anında.
            float fa = Ayar.reduce ? 1 : Mathf.Clamp01((Time.unscaledTime - pzT) / .15f); oa *= fa;
            var o0 = GUI.color; GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, oa); GUI.DrawTexture(new Rect(-W, 0, W * 3, H), Texture2D.whiteTexture); GUI.color = o0;
            float x = ColX, w = ColW, bh = Mathf.Max(BH, 50 * s), gap = 10 * s;
            string bas = L.T("Duraklatıldı"); var bst = Sigdir(aSkor, bas, w);
            if (pzBilgi == null || pzM != M || pzW != W || pzH != H || pzK != Ayar.YaziK || pzEn != L.Dil) PauseKur(M, bst, bas, w, s, bh, gap);
            string bilgi = pzBilgi, ct = pzCt; string[] gs = pzGs; float bhY = pzBhY, sh = pzSh, ih = pzIh, ctaH = pzCtaH, blok = pzBlok;
            float y = Mathf.Max(top + BH + 8 * s, Mathf.Min((H - blok) / 2, H - bot - blok));
            Yaz(new Rect(x, y, w, bhY), bas, bst, A_YAZI, fa); y += bhY + 6 * s;
            if (pzSkorA != null)
            {   // skor tabelası Baloo: senin sayın limon (yön C: limon = sen), rakip yazı rengi
                string a0 = pzSkorA, b0 = pzSkorB; float aw = aSkor.CalcSize(Ic(a0)).x, bw = aSkor.CalcSize(Ic(b0)).x, sx = W / 2 - (aw + bw) / 2;
                Yaz(new Rect(sx, y, aw + 2, sh), a0, aSkor, A_LIMON, fa); Yaz(new Rect(sx + aw, y, bw + 2, sh), b0, aSkor, A_YAZI, fa); y += sh;
            }
            Yaz(new Rect(x, y, w, ih), bilgi, aIpucu, A_SOLUK, fa); y += ih;
            if (pzImza != null) { Yaz(new Rect(x, y, w, pzImH), pzImza, aIpucu, A_SOLUK, .8f * fa); y += pzImH; }
            y += 22 * s;
            if (gs != null)
            {
                y -= 12 * s;
                foreach (var t in gs) { var gst = Glif(aIpucu, t); float th = gst.CalcHeight(Ic(t), w); bool gb = t[0] == '✓'; var gc = gb ? A_SOLUK : A_YAZI; gc.a = (gb ? .7f : 1) * fa; SimgeliYaz(new Rect(x, y, w, th), t, aIpucu, gc); y += th; }   // ✓/○ çizilmiş simge (2026-12-19)
                y += 22 * s;
            }
            if (BuyukDugme(new Rect(x, y, w, ctaH), ct, null, s, fa)) { bastanOnayT = -1; root.Devam(); } y += ctaH + 12 * s;
            // HTML duraklat satırı: Ses · Maçı baştan başlat · Ana menü (oyun sırasında ses düğmesi yalnız burada). 2026-11-06 13:40 inceleme:
            // "Ses açık" eylem mi durum mu okunmuyordu; "Ses: açık" durum okunur, dokunmak değiştirir (simge anahtar önerisi yazılı satır kararına takıldı).
            // 2026-11-23 inceleme (fikir 17:06 #4): müzik yalnız Ayarlar'daydı, kendi müziğiyle oynayan maçtan çıkmak zorundaydı. Aynı
            // satırda iki yarım düğme (yeni satır yok, blok yüksekliği aynı); ses kapalıyken müzik de sustuğu için Müzik yarısı soluk.
            // Kayıt KaydetSonra: dokunuşta eşzamanlı PlayerPrefs.Save yok (TAKILMA YOK).
            {
                float hg = 6 * s, hw = (w - hg) / 2;
                // 2026-12-19 (gelişim belgesi #1): "Ses: açık" yazı düğmesi yerine menüdeki anahtar (Ayarlar > Ses ve his ile aynı biçim:
                // açıkken sarı ray, top sağda ve üstünde ✓; kapalıyken soluk ray, top solda). Durum biçim + konum + ✓ ile okunur, yalnız renkle değil.
                if (AnahtarDugme(new Rect(x, y, hw, bh), L.T("Ses"), Ayar.ses, s, fa)) { Ayar.ses = !Ayar.ses; AudioListener.volume = Ayar.ses ? 1 : 0; Ayar.KaydetSonra(); }
                if (AnahtarDugme(new Rect(x + hw + hg, y, hw, bh), L.T("Müzik"), Ayar.muzik, s, (Ayar.ses ? 1 : .5f) * fa)) { Ayar.muzik = !Ayar.muzik; Ayar.KaydetSonra(); }
                y += bh + gap;
            }
            // 2026-12-24 (yasin: "Antrenman modunda, topun yeşil izi silinebilir olmalı"): yalnız antrenmanda, aynı anahtar, tam satır
            // (skor olmadığı için blokta yeri var). Seçim Antrenman sayfasındaki "Top izi" ile ortak (Core/AntIz).
            if (M.ogr != null) { if (AnahtarDugme(new Rect(x, y, w, bh), L.T("Top izi"), AntIz.acik, s, fa)) GameRoot.AntIzSec(!AntIz.acik); y += bh + gap; }
            // Kamera çipleri (2026-11-11 inceleme, fikir 21:05 #2): açı maçın hissini en çok değiştiren ayar, farkı görmek için
            // Ayarlar'a gidip maça dönmek gerekiyordu. Aynı üç seçenek ve anahtar (tuytop_kamera); seçili çip ✓ + turuncu çerçeve
            // (yalnız renk değil). Kadraj FitCamera'da duraklatmada da hemen yeniden çözülür; takip eğimi Devam'da kaldığı yerden.
            {
                int kn = GameRoot.KAMERA_SIRA.Length; float cg = 6 * s, cw = (w - cg * (kn - 1)) / kn;
                for (int i = 0; i < kn; i++)
                {
                    string id = GameRoot.KAMERA_SIRA[i]; bool sec = Ayar.kamera == id; var cr = new Rect(x + i * (cw + cg), y, cw, bh);
                    // 2026-12-19: seçili açı menüdeki seçili çip (sarı dolgu + mürekkep kontur ve yazı + çizilmiş ✓); önce "✓" yazı glifi + çerçeve
                    if (ADugme(cr, L.T(GameRoot.KAMERA_AD[i]), fa, sec) && !sec)
                    { Ayar.kamera = id; Ayar.KaydetSonra(); root.KameraDegisti(); kameraOnizT = Time.unscaledTime; Kalite.Hareket(); }
                }
                y += bh + gap;
            }
            // "Maçı baştan başlat" onayı (2026-10-31 Ar-Ge UI/UX #2, yasin "yap"): Devam'ın hemen altında tek dokunuşta skoru
            // siliyordu. Maç ilerlemişse (skor 0–0 değil / antrenmanda atılmış top var) ilk dokunuş düğmeyi turuncu çerçeveye ve
            // "Emin misin? Bir kez daha dokun" yazısına çevirir (renk + yazı, yalnız renk değil); 2,5 sn içinde ikinci dokunuş
            // başlatır, süre geçerse düğme eski hâline döner. 0–0'da onay yok (kaybedilecek bir şey yok). Simge sırası önerisi
            // reddedildi: yazılı üç satır her dilde daha okunur.
            bool ilerledi = M.Dril != null ? M.ogr != null && M.ogr.dene > 0 : M.ogr != null ? M.ogr.i > 0 : M.sc[0] + M.sc[1] > 0, onay = bastanOnayT >= 0 && Time.unscaledTime - bastanOnayT < 2.5f;
            var rb = new Rect(x, y, w, bh);
            bool bastan = ADugme(rb, L.T(onay ? "Emin misin? Bir kez daha dokun" : M.ogr != null ? "Baştan başlat" : "Maçı baştan başlat"), fa);
            if (onay) KutuCiz(rb, aKutuLimon, fa);   // lacivert kutunun üstüne turuncu çerçeve
            if (bastan)
            {
                if (!ilerledi || onay) { bastanOnayT = -1; root.TekrarOyna(); }
                else { bastanOnayT = Time.unscaledTime; Yerel.Hap("tick"); }
            }
            y += bh + gap;
            PauseDip = y + bh; if (ADugme(new Rect(x, y, w, bh), L.T("Ana menü"), fa)) root.AnaMenu();
        }
        public float PauseDip { get; private set; }   // ekran turu (EkranTuruAntIz): son düğmenin alt kenarı, piksel
        public int TopIziNokta { get { return izler.Count > 0 ? izler[izler.Count - 1].Count : 0; } }

        // Duraklat önbelleği (2026-11-23 inceleme, fikir 17:06 #2, TAKILMA YOK): Pause her OnGUI olayında (Layout + Repaint +
        // dokunuş) bilgi satırını, büyük harfli düğme yazısını ve görev listesini (new List + ToArray) yeniden kuruyordu; duraklatta
        // biriken çöp devamdan sonraki ilk rallide toplanıyordu. Duraklat boyunca maç değişmez: yazılar ve ölçüler duraklat başına
        // bir kez (ya da ekran/yazı boyutu/dil değişince) kurulur. Kamera çipi etiketi her olayda kalır (seçili çipte tek kısa dize).
        bool pzAcik; string pzEn; float pzT, pzW, pzH, pzK, pzBhY, pzSh, pzIh, pzImH, pzCtaH, pzBlok; Match pzM;
        string pzBilgi, pzImza, pzSkorA, pzSkorB, pzCt; string[] pzGs;
        void PauseKur(Match M, GUIStyle bst, string bas, float w, float s, float bh, float gap)
        {
            pzM = M; pzW = W; pzH = H; pzK = Ayar.YaziK; pzEn = L.Dil;
            string bilgi;
            if (M.Dril == Sonsuz.Tanim) bilgi = L.T(M.Dril.ad) + " · " + SonsuzSayac(M.ogr);
            else if (M.Dril == Sonsuz.SerbestTanim) bilgi = L.T(M.Dril.ad) + " · " + L.T(Ayar.ZORLUK_AD[Sonsuz.zorluk]) + (M.YarimSaha ? " · " + L.T("Yarım saha") : "");   // serbest: sayı yok
            else if (M.ogr != null && M.Dril == null) bilgi = DersYeri(M);   // ders: vuruş, bölüm ve basamak (maç skoru ve rakip değil)
            else if (M.Dril != null) bilgi = L.T(M.Dril.ad) + " · " + L.T("Top {0}/{1} · Hedefte {2}", Mathf.Min(M.ogr.dene, M.Dril.top), M.Dril.top, M.ogr.isabet);
            // 2026-11-14 inceleme (fikir 07:05 #6): kariyer yeri (şehir) kalktı; maç içinde hiçbir kararı etkilemiyor, maç kartında
            // ve kariyer sayfasında yazıyor. Büyük yazıda satır ikiye iniyordu.
            else bilgi = L.T("{0} sayı", M.target) + " · " + L.T("Rakip") + " " + M.RakipAd(false)
                + (M.degistirici != null && Gunluk.Deg(M.degistirici) != null ? " · " + L.T(Gunluk.Deg(M.degistirici).ad) : "");   // kural maçında kuralın adı (2026-11-08)
            pzBilgi = bilgi;
            pzSkorA = M.ogr != null ? null : Sayi(M.sc[0]); pzSkorB = M.ogr != null ? null : " – " + Sayi(M.sc[1]);
            // 2026-11-23 inceleme (fikir 17:06 #3): patron maçında zorlanıp duraklatan oyuncu imza vuruşunun cevabını maç kartında
            // görmüştü, maç içinde göremiyordu; ders maç sonuna (Ozet.Ipucu) kalıyordu. Kartla aynı satır, soluk. Zorluk değişmez.
            var im = M.ogr == null && M.stil != null && M.stil.patron ? KariyerVeri.Imza(M.stil.imza) : null;
            pzImza = im != null && !string.IsNullOrEmpty(im.cevap) ? L.T(im.ad) + ": " + L.T(im.cevap) : null;
            pzBhY = bst.CalcHeight(Ic(bas), w); pzSh = pzSkorA == null ? 0 : aSkor.CalcHeight(Ic(pzSkorA + pzSkorB), w); pzIh = aIpucu.CalcHeight(Ic(bilgi), w);
            pzImH = pzImza == null ? 0 : aIpucu.CalcHeight(Ic(pzImza), w);
            pzCt = UiKok.Buyuk(L.T(M.ogr != null ? "Devam et" : "Maça devam et")); float cth = SigdirSar(aCta, pzCt, w - CtaPay(s)).CalcHeight(Ic(pzCt), w - CtaPay(s)); pzCtaH = Mathf.Max(80 * s, cth + 22 * s);
            float blok = pzBhY + 6 * s + pzSh + pzIh + 22 * s + pzCtaH + 12 * s + 4 * bh + 3 * gap + (M.ogr != null ? bh + gap : 0), sig = H - top - bot - BH - 8 * s;
            // İmza satırı sığmazsa (büyük yazı, kısa ekran) düşer; görevler aşağıda kendi sığma döngüsüyle ondan önce düşer.
            if (pzImza != null) { if (blok + pzImH > sig) { pzImza = null; pzImH = 0; } else blok += pzImH; }
            // Bu maçın görevleri (2026-11-07 inceleme, fikir 20:09 #4): maç içinde yalnız 3 nokta görünüyor; duraklatan oyuncu
            // "hangi yıldızı kovalıyordum" sorusunun cevabını burada okur. Simge + yazı (yalnız renk değil): ○ kalan + sayaç, ✓ biten
            // soluk. Antrenman/Sonsuz rallide yok (M.Dril). Büyük yazıda blok sığmazsa yalnız kalanlar, o da sığmazsa hiç.
            string[] gs = null; float gh = 0;
            if (M.ogr == null && M.gorevler != null && M.gorevler.Count > 0)
            {
                for (int tur = 0; tur < 2 && (gs == null || blok + gh > sig); tur++)
                {
                    var l = new List<string>(); gh = 10 * s;
                    foreach (var g in M.gorevler)
                    {
                        if (g.bitti && tur == 1) continue;
                        string t = g.bitti ? "✓ " + L.Cumle(g.ad) : "○ " + L.Cumle(g.ad) + " · " + Mathf.Min(g.say(M), g.hedef) + "/" + g.hedef;
                        l.Add(t); gh += Glif(aIpucu, t).CalcHeight(Ic(t), w);
                    }
                    gs = l.ToArray();
                }
                if (gs.Length == 0 || blok + gh > sig) { gs = null; gh = 0; }
            }
            pzGs = gs; pzBlok = blok + gh;
        }

        // ---- maç sonu (2026-10-26, arayüz yönü A "Yayın Gecesi", tasarım ph4; yasin yönü henüz onaylamadı) ----
        // Sıra yukarıdan: üst satır (tur · basamak · yer), büyük başlık (GALİBİYET limon; kayıpta "Bu sefer rakip aldı" beyaz,
        // suçlamayan ton aynı), skor (senin sayın limon, solda halka + "SEN", sağda rakip halkası + adı: yalnız renkle değil),
        // üç büyük yıldız ve koşulları (✓/✗ simgesi + yazı; dolu/çerçeve biçim), Tüy sayarak artar, XP çubuğu dolar, seviye
        // atladıysan "SEVİYE ATLADIN · Sv n", ilk galibiyetin açtığı şey limon çerçeveli kartta, öneri satırı, turun basamak
        // çizgisi. Altta (başparmak bölgesi) büyük eğik düğme (eski birincil düğmenin metni ve işi: Sıradaki maç / Tekrar dene /
        // Bir maç daha) ve alt satırında sıradaki basamak · rakip; ikincil düğmeler (Ekipmanı yükselt, Tam antrenman, önerilen
        // görev, Antrenman görevleri) aynı koşullarla; en altta Ayrıntılar · Ana menü yan yana. Ayrıntılar açıkken yıldız ve
        // ödül alanının yerine iki özet kartı ve tam liste gelir (eski ekranda özet kartları hep açıktı; yer kalmadı).
        // Hareket: başlık yaylanır, yıldızlar sırayla iner (her yenisi hafif titreşim), sonra Tüy sayar, sonra XP dolar, sonra seviye
        // şeridi (2026-12-13 sıra, SahneSonT; dokunuş atlatır). Işınlar 2026-12-13'ten beri dönmez (§4). Hareketi azalt: ışın ve iniş yok, sayılar son değerinde, bütün içerik .25 sn'de solarak gelir.
        // Yazı: 2026-10-29 Baloo 2 + Nunito (OFL, Resources/fonts; eskisi Barlow); boyut fu ile (Dynamic Type ×1,3'e kadar, HUD sınırı). ★ ✓ ✗ glif değil doku.
        Font fSiyah, fEkstra, fYari, fKalin, fBaslik; float aS = -1, aK = -1; string fontDil, stilDil, aDil;   // dil değişince (Asya yazı tipi) stiller yeniden kurulur   // fBaslik: 2026-12-22 Konsept 03 dar italik (Barlow Condensed), başlık ve skor
        Texture2D aKutuT, aKutuIkonT, aKutuLimonT, aKutuSenT, aCtaT, aHayaletT, aDugT, aDugBasT, aSecT, aRayT; readonly Dictionary<int, Texture2D[]> kutuOnbellek = new Dictionary<int, Texture2D[]>();
        GUIStyle aBas, aUst, aSkor, aAd, aKosul, aSatir, aSayi, aLv, aUnl, aCta, aCtaAlt, aDug, aIpucu, aHedefOrta, aHedefSol, aHedefSag, aKutuS, aKutuIkon, aKutuLimon, aKutuSen, aCtaS, aIz, aHayalet, aDugS, aKutuBasS, aSecS, aRayS, aSol; float aAltPay;
        float overT0 = -1; bool overAcik; int yildizHap;
        // 2026-10-27 yön C "Gün Batımı Salonu" (yasin karar kartı): menü USS kökündeki değerler. Adlar A'dan; anlam: A_LIMON yalnız
        // "sen" (senin skorun, halkan, "SEN", GALİBİYET başlığı, senin özet sayıların), A_TURUNCU ilerleme ve kazanım idi; 2026-12-13'ten beri
        // A_TURUNCU (= menünün --sun sarısı) yalnız basamak çizgisi ve seçili; ✓, XP, seviye, açılan kart limon, ışınlar altın (§8.1), A_MERCAN rakip (değeri orkide: birincil eylemin turuncusundan ayrı).
        static readonly Color A_INK = Kit.Hex("#123576"),   // 2026-12-22 Konsept 03: zemin #123576, kart #1E4699, iç kutu #2452A8
            A_LIMON = Kit.Hex("#C9EE4B"), A_LIMON_KOYU = Kit.Hex("#141A08"), A_ALTIN = Kit.Hex("#F9D272"), A_MERCAN = Kit.Hex("#E99BFF"),
            A_YAZI = Kit.Hex("#FFFFFF"), A_SOLUK = Kit.Hex("#D6E2FF"), A_NAVY = Kit.Hex("#1E4699"), A_NAVY3 = Kit.Hex("#2452A8");   // 2026-11-22 Stadyum Pop (menü kökü)
        static readonly Color A_TURUNCU = Kit.Hex("#FFC93C"), A_CTA_MUREKKEP = Kit.Hex("#1B2340"), A_CTA_OK = Kit.Hex("#FFC93C");
        GUIStyle AStil(Font f, float px, TextAnchor hiza, bool sar)
        {
            var st = new GUIStyle(GUI.skin.label) { font = f, fontSize = Mathf.Max(8, Mathf.RoundToInt(px)), alignment = hiza, wordWrap = sar, richText = false, fontStyle = FontStyle.Normal, clipping = TextClipping.Overflow };
            st.normal.textColor = Color.white; st.padding = new RectOffset(0, 0, 0, 0); st.margin = new RectOffset(0, 0, 0, 0); return st;
        }
        void FontYukle()
        {
            if (fSiyah != null && fontDil == Ayar.dil) return; fontDil = Ayar.dil;
            fSiyah = Resources.Load<Font>("fonts/Baloo2-ExtraBold"); fEkstra = Resources.Load<Font>("fonts/Baloo2-ExtraBold");
            fYari = Resources.Load<Font>("fonts/Nunito-Bold"); fKalin = Resources.Load<Font>("fonts/Nunito-ExtraBold");
            fBaslik = Resources.Load<Font>("fonts/BarlowCondensed-ExtraBoldItalic"); if (fBaslik == null) fBaslik = fSiyah;
            // 2026-12-13 çok dil: Asya dillerinde dört ağırlık da Noto kopyası (IMGUI'de yedek yazı tipi yok; Latin harfleri de içinde).
            var dz = L.DilFont(); if (dz != null) fSiyah = fEkstra = fYari = fKalin = fBaslik = dz;
        }
        // Maç içi stillerin ağırlığı (2026-10-30 Ar-Ge #1): GUIStyle'lar yazı tipi atamadığı için Unity'nin varsayılan yazısıyla
        // ve yapay kalın/eğik görünümle çiziliyordu. Nunito tek ağırlıklı dosyalar: Bold istenen Nunito-ExtraBold, Normal Nunito-Bold;
        // Baloo tek ağırlık. fontStyle hep Normal (yapay kalınlık yok).
        void Agirlik(GUIStyle st)
        {
            if (st.font == null) return;
            if (st.font == fYari || st.font == fKalin) st.font = st.fontStyle == FontStyle.Bold || st.fontStyle == FontStyle.BoldAndItalic ? fKalin : fYari;
            st.fontStyle = FontStyle.Normal;
        }
        GUIStyle AKutu(Texture2D t, int b) { var st = new GUIStyle(); st.normal.background = t; st.border = new RectOffset(b, b, b, b); return st; }
        void YayinStil(float s, float k)
        {
            // 2026-11-04 (yasin 2 Kas ekran görüntüsü: maç sonu kartı kutusuz, "BİR MAÇ DAHA" limon zeminsiz, koyu yazı koyu
            // zeminde okunmuyordu): bu dört doku yalnız GUIStyle'ın yerel tarafında tutuluyordu; C# tarafında başvurusu yoktu.
            // Perde arkasındaki Resources.UnloadUnusedAssets (31 Eki, Y1) onları "kullanılmıyor" sayıp siliyordu; ilk maçtan
            // sonra kutular ve düğme zemini kayboluyordu. CI ekran turu boşaltma yolundan geçmediği için görmedi. Dokular artık
            // alanlarda (HudKutular gibi); biri yine de yok olmuşsa stiller yeniden üretilir.
            bool dokuVar = aKutuT != null && aKutuIkonT != null && aKutuLimonT != null && aKutuSenT != null && aCtaT != null && aHayaletT != null && aDugT != null && aDugBasT != null && aSecT != null && aRayT != null;
            if (Mathf.Abs(s - aS) < .001f && Mathf.Abs(k - aK) < .001f && aBas != null && dokuVar && aDil == Ayar.dil) return; aS = s; aK = k; aDil = Ayar.dil;
            FontYukle();
            Ikonlar.Hazirla();
            aBas = AStil(fBaslik, 80 * k, TextAnchor.MiddleCenter, true);   // 2026-12-22 Konsept 03: GALİBİYET dar italik (74 Baloo ile aynı genişlik ~80)
             aUst = AStil(fKalin, 12 * k, TextAnchor.MiddleCenter, true);
            aSkor = AStil(fBaslik, 50 * k, TextAnchor.MiddleCenter, false); aAd = AStil(fEkstra, 12 * k, TextAnchor.UpperCenter, false);
            aKosul = AStil(fKalin, 12 * k, TextAnchor.UpperLeft, true); aSatir = AStil(fYari, 16 * k, TextAnchor.MiddleLeft, false);
            aSayi = AStil(fSiyah, 26 * k, TextAnchor.MiddleRight, false); aLv = AStil(fEkstra, 16 * k, TextAnchor.MiddleCenter, false);
            aUnl = AStil(fKalin, 15 * k, TextAnchor.MiddleLeft, true); aCta = AStil(fKalin, 26 * k, TextAnchor.UpperLeft, false);   // 2026-12-22 Konsept 03: "Singapur'a geç" cümle düzeni, Nunito ExtraBold (menüyle aynı)
            
            aCtaAlt = AStil(fKalin, 15 * k, TextAnchor.UpperLeft, false);   // 2026-10-27 yön C: alt satır kalın 15 (SemiBold 14 %78 APCA sınırındaydı)
            // 2026-10-27 tur 2: aDug ataması yukarıdaki yorumun sonuna yapışmıştı (yorum içinde kaldı): aDug null, sonuç ekranının
            // ikincil düğmeleri (Tekrar/Ana menü) OnGUI'de NullReference atıyordu, ekrandan çıkılamıyordu.
            aDug = AStil(fKalin, 16 * k, TextAnchor.MiddleCenter, true);
            aIpucu = AStil(fYari, 13 * k, TextAnchor.UpperCenter, true);
            // 2026-11-02 hedef satırı (r119): ortalanmış aIpucu adı ortaya, "Hazır"ı kırpıyordu; ad sola, kalan sağa, sağ tek satır.
            aHedefOrta = AStil(fKalin, 16 * k, TextAnchor.UpperCenter, false); aHedefSol = AStil(fKalin, 13 * k, TextAnchor.UpperLeft, true); aHedefSag = AStil(fKalin, 13 * k, TextAnchor.UpperRight, false); aIz = AStil(fKalin, 12 * k, TextAnchor.MiddleLeft, false);
            int r = Mathf.Max(4, Mathf.RoundToInt(16 * s)), ri = Mathf.Max(3, Mathf.RoundToInt(9 * s));
            // 2026-11-12 (yasin: "maç sonu sevinçte bazen donma oluyor"): kart her açılışta sigK = 1 ile başlıyor, sonraki karede sığdırma
            // ölçeği küçültüyordu; her ölçek değişiminde beş kutu dokusu piksel piksel yeniden çiziliyor (Ikonlar.Kutu + Apply) ve
            // eskiler yok ediliyordu. Yani her maç sonu, zafer sevinci oynarken en az iki tam yeniden çizim. Dokular ölçek basamağına
            // (s × 100) göre saklanır: sigK .05 adımlı, telefon başına birkaç basamak, her biri bir kez çizilir. Alanlar yine dolu
            // tutulur (UnloadUnusedAssets notu, yukarıda); sözlük de C# başvurusudur.
            int sk = Mathf.RoundToInt(s * 100); Texture2D[] kt; int rd = Mathf.Max(4, Mathf.RoundToInt(12 * s)); float dk = Mathf.Max(1.5f, 2 * s), da = Mathf.Max(3, 4 * s);
            if (!kutuOnbellek.TryGetValue(sk, out kt) || kt.Length < 10 || System.Array.Exists(kt, t => t == null))   // Unity null'u: yok edilmiş doku da null
            {
                int eg0 = Mathf.Max(4, Mathf.RoundToInt(14 * s)), ch0 = Mathf.Max(20, Mathf.RoundToInt(80 * s));
                kt = new[] {
                    Ikonlar.Kutu(r, new Color(A_NAVY.r, A_NAVY.g, A_NAVY.b, .92f), new Color(1, 1, 1, .12f), Mathf.Max(1, s)),
                    Ikonlar.Kutu(ri, A_NAVY3, new Color(1, 1, 1, 0), 0),
                    Ikonlar.Kutu(r, new Color(A_TURUNCU.r, A_TURUNCU.g, A_TURUNCU.b, .08f), new Color(A_TURUNCU.r, A_TURUNCU.g, A_TURUNCU.b, .6f), Mathf.Max(1.5f, 1.5f * s)),
                    // hayalet düğme (2026-11-07 AD6): saydam zemin, %25 beyaz 1 pt çerçeve; ağırlık sırası CTA > hayalet > yok
                    Ikonlar.Kutu(r, new Color(1, 1, 1, 0), new Color(1, 1, 1, .25f), Mathf.Max(1, s)),
                    Ikonlar.EgikDugme(eg0 * 2 + 8, ch0, eg0),
                    // 2026-12-13 ilerleme çerçevesi (seviye şeridi, açılan kart): limon, aKutuLimon'un (adı eski, rengi sarı: duraklatta seçili) eşi
                    Ikonlar.Kutu(r, new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, .08f), new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, .6f), Mathf.Max(1.5f, 1.5f * s)),
                    // 2026-12-19 Stadyum Pop düğmeleri (menü .dugme / .cip--secili / .anahtar): [6] ikincil, [7] basılı, [8] seçili sarı, [9] anahtar rayı (hap)
                    Ikonlar.Tiknaz(rd, POP_IKINCIL, POP_KONTUR, dk, da), Ikonlar.Tiknaz(rd, POP_BASILI, POP_KONTUR, dk, da),
                    Ikonlar.Tiknaz(rd, A_TURUNCU, A_CTA_MUREKKEP, dk, da), Ikonlar.Kutu(Mathf.Max(3, Mathf.RoundToInt(15.5f * s)), Color.white, new Color(1, 1, 1, 0), 0) };
                kutuOnbellek[sk] = kt;
            }
            aKutuT = kt[0]; aKutuS = AKutu(aKutuT, r + 2);
            aDugT = kt[6]; aDugBasT = kt[7]; aSecT = kt[8]; aRayT = kt[9]; int dAlt = Ikonlar.TiknazAlt(rd, dk, da);
            aDugS = AKutu(aDugT, rd + 2); aDugS.border.bottom = dAlt; aKutuBasS = AKutu(aDugBasT, rd + 2); aKutuBasS.border.bottom = dAlt; aSecS = AKutu(aSecT, rd + 2); aSecS.border.bottom = dAlt;
            int rr9 = Mathf.Max(3, Mathf.RoundToInt(15.5f * s)); aRayS = AKutu(aRayT, rr9 + 2); aAltPay = da - dk;
            aSol = AStil(fKalin, 15 * k, TextAnchor.MiddleLeft, false);
            aKutuIkonT = kt[1]; aKutuIkon = AKutu(aKutuIkonT, ri + 2);
            aKutuLimonT = kt[2]; aKutuLimon = AKutu(aKutuLimonT, r + 2);
            aKutuSenT = kt[5]; aKutuSen = AKutu(aKutuSenT, r + 2);
            aHayaletT = kt[3]; aHayalet = AKutu(aHayaletT, r + 2);
            int eg = Mathf.Max(4, Mathf.RoundToInt(14 * s));
            aCtaT = kt[4]; aCtaS = AKutu(aCtaT, 0); aCtaS.border = new RectOffset(eg + 4, eg + 4, 0, 0);
        }
        static float GeriYay(float x) { const float c1 = 1.70158f, c3 = c1 + 1; x = Mathf.Clamp01(x) - 1; return 1 + c3 * x * x * x + c1 * x * x; }
        // Yıldızın iniş anı (sn, ekran açılışından): 0,42 + 0,22·i (2026-12-27; önce 0,45 + 0,3·i). Titreşim Hud.Update'te (OnGUI karede birkaç kez çalışır).
        static float YildizAn(int i) { return .42f + .22f * i; }
        // ---- ödül anının sırası (2026-12-13, yasin "Maç sonu sahnesi"): önce yıldızlar, sonra Tüy akar, sonra XP çubuğu dolar,
        // seviye atlandıysa en son seviye şeridi. Önceden XP çubuğu Tüy sayacıyla aynı .9 sn'de doluyordu; iki sayı aynı anda
        // koşunca göz ikisini de kaçırıyordu (§10.4: bir anda tek hareket). Tüy başı yıldızların sonuncusunun inişine bağlı:
        // yeni yıldız yalnız 3. ise eskiden Tüy 2. yıldızın anında başlıyordu (sayı, sıra değil). Tüy süresi (.9) uçan tüylerle aynı.
        // Dokunuş sahneyi atlatır (OverKilitli): hepsi son değerine gelir, o dokunuş düğmeye düşmez. Hareketi azaltta sahne yok.
        // 2026-12-27 (yayın bandı): kart açıldıktan sonra düğme 2,25 sn boş bekliyordu; sıra aynı, süreler kısaldı (Tüy .9 → .65, XP .7 → .5).
        const float TUY_SURE = .65f, XP_ARA = .05f, XP_SURE = .5f, SV_GELIS = .3f;
        int YeniYildizSon() { int k = 0; for (int i = 0; i < 3; i++) if ((root.bittiYeniMaske & (1 << i)) != 0) k = i + 1; return k; }   // son yeni yıldızın sırası + 1
        float TuyBasT() { return Mathf.Max(.6f, YildizAn(YeniYildizSon()) + .1f) + DereceSure(); }   // 2026-12-19: dereceli kutuda kupa önce akar (HudDerece)   // ilk tüyün konuşu bunun .1 sn sonrası (TuyKonus)
        float XpBasT(OdulSonuc od) { return TuyBasT() + (od != null && od.tuy > 0 ? TUY_SURE + XP_ARA : 0); }
        float SvT(OdulSonuc od) { return XpBasT(od) + XP_SURE; }
        float SahneSonT(OdulSonuc od)
        {
            if (od != null) return SvT(od) + (od.sonra > od.once ? SV_GELIS : 0);
            int k = YeniYildizSon(); float sn = k > 0 ? YildizAn(k - 1) + .28f : .55f;   // ödülsüz kart (antrenman, online): yıldızlar ya da solma
            return root.dereceAni != null ? Mathf.Max(sn, DereceBasT() + DereceSure()) : sn;   // 2026-12-19 ödülsüz dereceli: kupa sahnesi (HudDerece)
        }
        bool SahneSuruyor { get { return overAcik && !Ayar.reduce && Time.unscaledTime - overT0 < SahneSonT(root.odul); } }
        // Ekran turu ve dokunuş: sahneyi son karesine getirir. Yıldız titreşimleri yanmış sayılır (üç tik art arda gelmesin);
        // seviye sesi çalmadıysa bir kez çalar (SonucZaman), çünkü ses bilgi taşır.
        public void SonucAtla() { if (!overAcik) return; overT0 = Time.unscaledTime - SahneSonT(root.odul) - .01f; yildizHap = 7; }
        bool svCaldi;
        void SonucZaman()
        {
            bool b = root.ekran == Ekran.Bitti;
            if (b && !overAcik)
            {
                overT0 = Time.unscaledTime; bantV0 = bantV; kayipTam = kayipIp = kayipRek = false; kayipCare = 2; ndOnb = null; ipAcilis = root.bittiIpucu; SonucOku.Clear(); yildizHap = 0; sigK = 1; overHazir = false; overKare = 0; yolTik = false; ayrintiT = -1; svCaldi = false;
                // 2026-12-04 (fikir 02:05 #2, r98 sonuc_13 iki halkada kişi simgesi): maç başında alınan portre o anda çizilemediyse ya da
                // sonradan yok edildiyse, önbellekte hazır olan alınır. Hazir sürümleri çizmez: kart açılış karesine FBX render düşmez.
                if (portreBen == null) portreBen = Portre.BenimHazir();
                if (portreRk == null && root.match != null) portreRk = Portre.RakipMacHazir(root.match.stil);
                kayipPoz = Kahraman.BenimHazir(Kahraman.Poz.Kayip);   // çizmez: kart açılış karesine FBX render düşmez
            }
            overAcik = b;
            // Zafer kamerasının bandı (GameRoot.ZaferCekim): kart gelmeden bu oturumun son ölçümü (yoksa tahmin), kart ölçülünce gerçek yeri; aradaki
            // fark kartın kayışıyla birlikte erir (2026-12-25: portre artık kartla aynı karede başlar, eskiden kart iki kare ölçülüp sonra kesiliyordu).
            bool ol = b && overHazir && root.ZaferVar && heroUst > 0 && heroAlt > 0; if (ol) { sonUst = heroUst; sonAlt = heroAlt; }
            float hu = sonUst > 0 ? sonUst : ZAFER_UST0, ha = sonAlt > 0 ? sonAlt : ZAFER_ALT0, dz = 1 - Mathf.Exp(-Time.unscaledDeltaTime * 12);
            if (!b && !root.ZaferVar) heroUst = heroAlt = heroH = -1; if (!root.ZaferVar) { zaferUst = hu; zaferAlt = ha; }
            else if (Ayar.reduce || root.ZaferCekimNo < 2) { zaferUst = hu; zaferAlt = ha; }   // 2026-12-22: bant çekimi başlamadan bant yerine oturur, kart gelirken kadraj kaymaz
            else { zaferUst = Mathf.Lerp(zaferUst, hu, dz); zaferAlt = Mathf.Lerp(zaferAlt, ha, dz); }
            if (!b) return;
            float t = Time.unscaledTime - overT0;
            // Seviye şeridi gelince menünün "odul" sesi (tasarım dili §11.5: seviye = odul) + "ralli" titreşimi; hareketi azaltta da
            // çalar (ses hareket değil), şerit .25 sn'lik solmayla geldiği an.
            if (!svCaldi)
            {
                var od = root.odul;
                if (od == null || od.sonra <= od.once) svCaldi = true;
                else if (t >= (Ayar.reduce ? .25f : SvT(od))) { svCaldi = true; root.sfx.UiSes("odul"); Yerel.Hap("ralli"); }
            }
            // 2026-12-17 reklam ödülü: son tüy kutuya konunca tek tık + "tick" (hareketi azaltta satır geldiğinde; ses hareket değil).
            if (root.rekKazanc > 0 && rekCaldiT != root.rekKazancT && Time.unscaledTime - root.rekKazancT >= (Ayar.reduce ? .25f : REK_SON))
            { rekCaldiT = root.rekKazancT; root.sfx.Tik(1320); Yerel.Hap("tick"); }
            DereceZaman(t);   // 2026-12-19 terfi/kademe sesi (HudDerece.cs); hareketi azaltta da (ses hareket değil)
            if (Ayar.reduce) return;
            for (int i = 0; i < 3; i++) if ((root.bittiYeniMaske & (1 << i)) != 0 && (yildizHap & (1 << i)) == 0 && t >= YildizAn(i) + .2f) { yildizHap |= 1 << i; Yerel.Hap("tick"); }
        }

        // Sığdırma çarpanı (2026-10-26, r16 "Büyük" yazı): sonuç ekranı IMGUI'de kaydırılamaz; ×1,3 yazıda içerik SIRADAKİ
        // düğmesini ekran dışına itiyordu. Bir karede ölçülen yükseklik ekranı aşarsa sonraki kare her şey 0,05 adımla
        // küçülür (en çok ×0,7; düğmeler yine ≥ 44 pt, BH). Yalnız küçülür, ekran her açılışta 1'den başlar (sallanma yok).
        float sigK = 1;
        public string SonucTani { get; private set; }   // ekran turu (EkranTuru.DuyarliTuru): ölçü, yazı ve taşma
        // Kahraman yerleşimi (2026-11-01, zafer anı; GameRoot.ZaferKamera): kazanınca kart ekranın altına oturur, üstte başlık,
        // aradaki boşlukta kamera karakteri gösterir. Kartın yüksekliği bir önceki karede ölçülür (IMGUI önce çizer), kart altta
        // biter, karakter kalan bandın tamamını alır. zaferUst/zaferAlt: bandın ekranın üstünden oranı (kamera okur).
        public float zaferUst = ZAFER_UST0, zaferAlt = ZAFER_ALT0; float heroUst = -1, heroAlt = -1, heroH = -1;
        const float ZAFER_UST0 = .12f, ZAFER_ALT0 = .40f; static float sonUst = -1, sonAlt = -1;
        // Kartın gelişi (2026-12-25, yasin: sevinçte "ana plana geçerken" takılma). Önce kart açılış karesinde bütün boyuyla beliriyor, sonraki
        // karelerde sığdırma çarpanı küçüldükçe boy değiştiriyordu. Artık ilk iki-üç karede ekran dışında ölçülür (KART_OLC), yerleşince alttan
        // sevinç kamerasının banda geçişiyle aynı eğride kayarak girer (ZaferKurgu.Gecis); kayıp kartı (kahramansız) KART_SOL sn'de belirir. Sıralı anların (yıldız, Tüy, XP) saati kart görününce başlar.
        bool overHazir; int overKare; const int KART_OLC = 11; const float KART_SOL = .15f;
        void Over(Match M)
        {
            var gm = GUI.matrix; bool olc = !overHazir && !Ayar.reduce; float k0 = sigK, h0 = heroH; int c0 = kayipCare; if (olc) GUI.matrix = Matrix4x4.Translate(new Vector3(0, H * 3, 0)) * gm;
            if (OkuAcik && Event.current.type == EventType.Repaint) SonucOku.Clear();
            OverCiz(M); GUI.matrix = gm; if (olc && !overHazir && bantAcik) { bantV += Event.current.type == EventType.Repaint ? Time.unscaledDeltaTime : 0; bantV0 = bantV; BantCiz(M, M.sc[0] > M.sc[1], bantV, 1); }   // kart ölçülürken bant yerinde sürer
            if (overHazir || Event.current.type != EventType.Repaint) return;
            if (++overKare >= 2 && sigK == k0 && kayipCare == c0 && Mathf.Abs(heroH - h0) < 1 || overKare >= KART_OLC) { overHazir = true; if (olc) overT0 = Time.unscaledTime; }
        }
        static readonly Color NOT_GOLGE = new Color(.03f, .06f, .16f, .5f);
        Texture2D zeminGecis;
        Texture2D ZeminGecis()
        {   // üstte saydam, altta tam: kartın üst kenarındaki geçiş (karakterin ayakları yumuşakça kartın altına girer)
            if (zeminGecis != null) return zeminGecis; zeminGecis = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[32]; for (int i = 0; i < 32; i++) { float u = 1 - i / 31f; px[i] = new Color(1, 1, 1, Mathf.SmoothStep(0, 1, u)); }
            zeminGecis.SetPixels(px); zeminGecis.Apply(); return zeminGecis;
        }
        void OverCiz(Match M)
        {
            // 2026-10-27 (duyarlı yerleşim): yerleşim ölçüsü s en-boyun küçüğüyle (390 × 844 tasarım karesi) kalır, ama YAZI telefonda
            // (en/boy < 0,62) 11 pt'nin altına inmez: SE'de (375 × 667) s = 0,79 idi, 12'lik satırlar (üst satır, SEN/rakip adı,
            // yıldız koşulları) 9,5 pt çıkıyordu. W/375 ≈ ekranın pt başına pikseli (en dar iPhone 375 pt; daha geniş telefonda
            // biraz fazla), 11/12 · W/375 tabanı 12'lik satırı en az 11 pt yapar. Sığmazsa sigK yalnız boşluğu ve süsü küçültür.
            var R = root; float s = Mathf.Min(W / 390f, H / 844f) * sigK, kt = W / H < .62f ? Mathf.Max(s, 11f / 12f * W / 375f) : s, k = kt * Ayar.YaziK; YayinStil(s, k);
            float t = overT0 < 0 ? 99 : Time.unscaledTime - overT0; bool rm = Ayar.reduce;
            // Dokununca atla (2026-12-13): sahne sürerken kartın herhangi bir yerine dokunuş sahneyi bitirir ve yenir (düğmeye düşmez;
            // düğmeler OverKilitli ile o süre kilitli). İlk .35 sn'deki dokunuş eskisi gibi yalnız yenir: son rallinin dokunuşu atlatmasın.
            // 2026-12-27: düğmeye basılan dokunuş atlatmaz, düğmenin işini yapar (KIL_T'den sonra); seviye ya da lig atlandıysa ilk dokunuş hep atlatır.
            bool atla = false; if (Event.current.type == EventType.MouseDown && SahneSuruyor) { if (t < .35f) Event.current.Use(); else if (OnemliAn) { SonucAtla(); t = Time.unscaledTime - overT0; Event.current.Use(); } else atla = true; }
            // 2026-12-27: kayıp kartı da aynı düzende (üstte kısılmış kort ve soluklanan oyuncun, altta kart); yer kalmazsa eski tam kart (kayipTam).
            bool kayipD = !R.bittiKazandi && !R.ZaferVar && !kayipTam && M.ogr == null && M.Dril == null && R.bittiSkor == null && M.sc[0] < M.sc[1];
            bool ayr = ayrinti && !string.IsNullOrEmpty(R.bittiBilgi), hero = (kayipD || R.ZaferVar && !(sigK <= .7f && heroUst > 0 && heroAlt - heroUst < .18f)) && !ayr;   // Ayrıntılar açıkken tam kart (yer gerekir);
            // r110 sonuc_se_buyuk: büyük yazıda SE'de bant %2'ye iniyordu, karakter görünmüyordu. Bant %18'den darsa tam kart (kamera yine kazananda).
            // r114: ilk karede (sigK = 1, kart henüz küçülmemişken) bant dar ölçülüp her ekranda tam karta düşüyordu; önce küçülme denenir.
            float w = Mathf.Min(rx - lx, 420 * s), x = (W - w) / 2, y = top + 14 * s, al = rm ? Mathf.Clamp01(t / .25f) : hero || bantAcik ? 1 : Mathf.Clamp01(t / KART_SOL), ualp = rm || !overHazir ? al : al * Mathf.Clamp01((t - .3f) / .25f);
            bool ilkTahmin = kayipD && hero && heroH <= 0;   // 2026-12-28 (r1450): kartın boyu daha ölçülmedi; tahmine bakıp daralmak iPad'de kartı bazen oyuncusuz tam karta düşürüyordu
            float yKart = hero ? H - bot - (heroH > 0 ? heroH : (1 - ZAFER_ALT0) * H - bot) : 0;
            float ac = rm ? 1 : ZaferKurgu.Gecis(t); bool sahneBas = hero && R.ZaferVar && BaslikVar() && BaslikSigar(BuyukO(R.bittiBas ?? R.bittiBaslik ?? ""), Mathf.RoundToInt(56 * k), w);   // ac: kartın banttan açılışı (kamerayla aynı eğri)
            if (hero || bantAcik && !rm)
            {   // kartın üstünde 70 px'lik geçiş (bant darsa bandın %40'ı: yüzü örtmesin), kart bölgesi tam mürekkep (HudBant.ZeminAc)
                float yz = hero ? yKart - 18 * s : -4 * s;
                if (kayipD && hero) KayipSahne(yz, s, Mathf.Clamp01(t / .35f), rm, al);
                else if (hero && !sahneBas) { var o1 = GUI.color; GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, .55f * (rm ? 1 : Mathf.Clamp01(t / .2f))); GUI.DrawTextureWithTexCoords(new Rect(-W, -H * .02f, W * 3, H * .24f), ZeminGecis(), new Rect(0, 1, 1, -1)); GUI.color = o1; }
                ZeminAc(M, yz, !hero ? 0 : heroUst > 0 ? Mathf.Min(70 * s, Mathf.Max(8 * s, (heroAlt - heroUst) * H * .4f)) : 70 * s, t, ac, rm, al);
            }
            else
            {
                var o0 = GUI.color; GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, .82f * al); GUI.DrawTexture(new Rect(-W, 0, W * 3, H), Texture2D.whiteTexture); GUI.color = o0;
                // r16: .82'de maç başı rakip kartı ve skor tabelası arkadan okunuyordu; yayın grafiği gibi tam kapalı zemin.
                o0 = GUI.color; GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, .5f * al); GUI.DrawTexture(new Rect(-W, 0, W * 3, H), Texture2D.whiteTexture); GUI.color = o0;
            }
            // ışınlar (a-rays): yalnız galibiyette, hareketi azaltta yok; kahraman yerleşiminde yok (karakterin üstüne binerdi)
            // 2026-12-13 (maç sonu sahnesi, tasarım dili §4 "döndürme süs hareketi yok", §8.2.6 "sarı yalnız eylem/seçili"): ışınlar
            // artık dönmez ve sarı değil, ödül altını; yalnız belirir. Dönen matris de kalktı (tur 2'deki "bütün ekran döndü" riski yok).
            if (R.bittiKazandi && !rm && !hero)
            {
                var c = new Vector2(W / 2, y + 120 * s); float sz = 900 * s;
                Tex(new Rect(c.x - sz / 2, c.y - sz / 2, sz, sz), Ikonlar.Isinlar, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, .10f * Mathf.Clamp01(t / .4f)));
            }
            if (!string.IsNullOrEmpty(R.bittiUst)) { string us = R.bittiUst; float uh = aUst.CalcHeight(Ic(us), w); Yaz(new Rect(x, y, w, uh), us, aUst, A_SOLUK, ualp); y += uh + 4 * s; }
            // başlık: bandın etiketi sönünce yukarıda belirir (hafif yükselerek); hareketi azaltta yalnız solma. Kahraman düzeninde oyuncunun arkasında (HudBant).
            float yBas = y;
            {
                string bs = BuyukO(R.bittiBas ?? R.bittiBaslik ?? ""); var st = Sigdir(hero ? Stil(aBas, Mathf.RoundToInt(56 * k)) : R.bittiKazandi && bs.Length <= 12 ? aBas : Stil(aBas, Mathf.RoundToInt(46 * k)), bs, w);   // r109: kahramanda 56 (74'lük başlık yüzü örtüyordu)
                float th = st.CalcHeight(Ic(bs), w), ba = rm || !overHazir ? al : al * Mathf.Clamp01((t - .08f) / .1f), dy = rm ? 0 : (1 - Bes((t - .08f) / .3f)) * 16 * s; var r = new Rect(x, y, w, th); var br = !R.bittiKazandi ? A_YAZI : R.bittiSampiyon ? A_ALTIN : A_LIMON;
                if (!(sahneBas && BaslikSahne(bs, st, r, br, ba, dy, s)))
                {
                    var g = GUI.color; GUI.color = new Color(0, 0, 0, .45f * ba); GUI.Label(new Rect(r.x, r.y + dy + 5 * s, r.width, r.height), bs, st);
                    GUI.color = new Color(br.r, br.g, br.b, ba); GUI.Label(new Rect(r.x, r.y + dy, r.width, r.height), bs, st); GUI.color = g;
                }
                y += th + 2 * s;
            }
            if (!sahneBas && Event.current.type == EventType.Repaint) bslAcik = false;
            if (!string.IsNullOrEmpty(R.bittiAltNot)) { float nh = aIpucu.CalcHeight(Ic(R.bittiAltNot), w); bool sahne = hero && R.ZaferVar;   // 2026-12-28 (r1431): galibiyette not salonun lambaları üstüne geliyordu; koyu gölge ve tam parlak yazı
                if (sahne) for (int i = 0; i < 4; i++) Yaz(new Rect(x + (i < 2 ? 1.5f : -1.5f) * s, y + (i % 2 == 0 ? 1.5f : -1f) * s, w, nh), R.bittiAltNot, aIpucu, NOT_GOLGE, ualp);
                Yaz(new Rect(x, y, w, nh), R.bittiAltNot, aIpucu, sahne ? A_YAZI : A_SOLUK, ualp); y += nh + 6 * s; }
            // 2026-12-22 Konsept 03 bitiş (plan "Maç sonucu: mağlubiyette senin oyuncun"): kayıpta kamera yayın açısında kalır (kaybı
            // yakından izletme kuralı, GameRoot.ZaferVar); karakter kartın içinde, başlığın altında durağan bir resim: oyunun kendi
            // "nefes" klibi (eller dizde soluklanma), eklemler klibin kendi sınırında. Yalnız uzun ekranda ve normal yazıda (SE ya da
            // büyük yazıda kart zaten sığdırılıyor); doku hazır değilse çizilmez.
            // 2026-12-24 (yasin: "Uygula, girsin"): reklam teklifi kendi satırını istiyorsa (başka ikincil düğme var, teklif ancak kendi
            // satırında çıkar) resim çizilmez; iPhone 16 Pro boyunda resim teklifin yerini alıyordu (tur r1027). Teklif yoksa resim kalır.
            if (!hero && !ayr && kayipPoz != null && M != null && M.sc[0] < M.sc[1] && H / W >= 2f && Ayar.YaziK <= 1.15f && !RekSatirIster(R, R.odul))
            {
                float fh = (R.bittiNeden != null ? 120 : 150) * s, fw = fh * Kahraman.EN / (float)Kahraman.BOY; var fr = new Rect(W / 2 - fw / 2, y, fw, fh);
                var gk = GUI.color; GUI.color = new Color(1, 1, 1, al); GUI.DrawTexture(fr, kayipPoz, ScaleMode.ScaleToFit, true); GUI.color = gk; y += fh + 6 * s;
            }
            if (hero)
            {   // r108: başlığın altında ayrı bant + uzun kart → bant ekranın %7'si. r109: bant ekranın tepesinden başlayınca başlık
                // karakterin yüzünü örttü. Şimdi kart kısa (açılan kart, ipucu, tur çizgisi yok), başlık 56; bant başlığın alt
                // kenarından (başlık en çok kafanın tepesine değer) kartın üstüne.
                if (yKart < y + 10 * s) yKart = y + 10 * s;
                if (Event.current.type == EventType.Repaint) { heroUst = (y - 6 * s) / H; heroAlt = (yKart - 20 * s) / H; }
                y = yKart;
            }
            float yIcerik = y, alKart = al; var m0 = GUI.matrix; if (overHazir && (bantAcik || hero)) SkorOtur(M, y, t, ac, rm); else al = SatirAc(m0, t, .12f, y, s, rm, al);   // bantsız tam kartta (antrenman) skor yerinde açılır
            // skor: halka + sayı – sayı + halka; adlar halkaların altında
            if (R.bittiSkor != null) { float sh = aSkor.CalcHeight(Ic(R.bittiSkor), w); Yaz(new Rect(x, y, w, sh), R.bittiSkor, aSkor, A_YAZI, al); y += sh + 10 * s; }
            else
            {
                y += SkorSatir(M, M.sc[0], y, s, (hero ? 36 : 48) * s, aSkor, aAd, al, 0) + (hero ? 6 : 12) * s;
            }
            var od = R.odul; float blokH0 = AltBlokH(R, od, ayr, w, s);
            GUI.matrix = m0; float al0 = alKart, yOdul = y; al = alKart;   // satırlar bandın altından sırayla açılır (SatirAc); al her satırda kendi saydamlığı
            if (ayr) y = AyrintiCiz(x, y, w, s, al);
            else
            {
                // 2026-12-28 (yasin: "Kaybetme kısmı da tekrar oynatmaya isteklenfşrmeli."; öneri belgesi 2): skorun hemen altında neden (parlak)
                // ve tek çare (soluk). Eskiden ipucu en altta, yalnız uzun ekranda yer kalırsa çıkıyordu; şimdi her boyda ilk okunan satır.
                bool ndKart = R.bittiNeden != null; if (ndKart) { al = SatirAc(m0, t, SATIR_YILDIZ, y, s, rm, al0); y = NedenCiz(R, x, y, w, s, al); }
                // Yenilgide yıldızlar küçük (2026-11-05, Ar-Ge 11:40 #1): üç büyük boş yıldız ekranın ~%15'ini "olmadı" demeye
                // harcıyordu; koşul yazısı (görev sayısıyla) aynı boyda kalır, kart ve düğme yukarı gelir. Galibiyet bugünkü gibi.
                al = SatirAc(m0, t, SATIR_KUTU + (kayipD ? .07f : 0), y, s, rm, al0); y = DereceCiz(x, y, w, s, t, rm, al);   // 2026-12-19 dereceli maç sonu: kupa, lig çubuğu, terfi (HudDerece.cs; kutu yoksa y aynı)
                al = SatirAc(m0, t, SATIR_YILDIZ, y, s, rm, al0); if (R.bittiMaske >= 0 && !(ndKart && !hero && sigK < .7f && R.bittiYeniMaske == 0) && !((hero || ndKart) && YildizSatir(x, ref y, w, s, t, rm, al)))   // kayıpta tek satır; çok darsa ve yeni yıldız yoksa yer nedene kalır
                    y = YildizCiz(x, y, w, s, t, rm, al, hero ? .5f : R.bittiKazandi ? 1 : .6f);
                al = SatirAc(m0, t, SATIR_KUTU + (kayipD ? .07f : 0), y, s, rm, al0); if (od != null) y = OdulCiz(od, x, y, w, s, t, rm, al, hero || sigK < .8f);   // 2026-12-28 (r1423): ilk galibiyet + seviye atlama 375×667'de taşıyordu; çok daralan tam kartta da tek satır not
                else if (R.rekKazanc > 0) y = RekKartCiz(x, y, w, s, rm, al);   // 2026-12-17: ödül kartı olmayan online maçta reklam ödülü
                // Kahraman düzeninde açılan basamak kartı yok: büyük düğmenin alt satırı aynı şeyi söyler ("Sıradaki · İl şampiyonası")
                // 2026-11-07 (r127 sonuc_se_buyuk: SE + büyük yazıda düğmeler ekranın 100 pt altına itiliyordu, kartın altı yazıların
                // üstüne biniyordu): açılan basamak kartı da isteğe bağlı; sığmazsa çizilmez, büyük düğmenin alt satırı aynı şeyi söyler.
                float acUh = 0; if (!hero && !string.IsNullOrEmpty(R.bittiAcilan)) acUh = Mathf.Max(aUnl.CalcHeight(Ic(R.bittiAcilan), w - 26 * s - 14 * s * 3), 26 * s) + 16 * s;
                if (acUh > 0 && y + acUh + blokH0 <= H - bot)
                {
                    float ik = 26 * s, ph = 14 * s, tw = w - ik - ph * 3, uh = acUh; var r = new Rect(x, y, w, uh);
                    // 2026-12-13: sabit 1,9 sn yerine ödül sahnesinin sonunda (yeni sırada XP o anda daha dolmuş olmayabilirdi); çerçeve ve
                    // kilit limon: açılan şey "senin ilerlemen" (§8.1), sarı yalnız eylem/seçili.
                    float ua = rm ? al : Mathf.Clamp01((t - SahneSonT(od)) / .3f); KutuCiz(r, aKutuSen, ua);
                    Tex(new Rect(r.x + ph, r.y + (uh - ik) / 2, ik, ik), Ikonlar.AcikKilit, new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, ua));
                    Yaz(new Rect(r.x + ph * 2 + ik, r.y + 8 * s, tw, uh - 16 * s), R.bittiAcilan, aUnl, A_YAZI, ua); y += uh + 10 * s;
                }
                // İpucu ve tur çizgisi isteğe bağlı: düğmelerle çakışacaksa çizilmez (Tüy/XP/seviye kartı hiç düşmez; yasin 1 Kas
                // "tüy kazanımı ve level atlanırsa o bilgi net şekilde gözlenebilmeli"). İpucu Ayrıntılar'da da okunur.
                float ipH = string.IsNullOrEmpty(R.bittiIpucu) ? 0 : aIpucu.CalcHeight(Ic(R.bittiIpucu), w) + 8 * s, yolH = R.bittiG >= 0 ? 26 * s : 0;
                if (ipH > 0 && (hero ? kayipD && kayipIp : y + ipH + blokH0 <= H - bot)) { Yaz(new Rect(x, y, w, ipH - 8 * s), R.bittiIpucu, aIpucu, A_SOLUK, al); y += ipH; }
                if (!hero && yolH > 0 && y + yolH + blokH0 <= H - bot) y = YolCiz(x, y, w, s, al);
            }
            float yIcerikSon = y;
            // ---- alt blok: büyük düğme, en çok bir ikincil düğme, Ayrıntılar · Ana menü yazı bağlantısı ----
            // 2026-11-01 (Ar-Ge 11:40 #2, yasin "yap"): beş eylem "ne yapmalıyım?" yükü getiriyordu. Kartta tek ikincil kalır; öncelik
            // önerilen antrenman (kaybın nedenine bağlı) > ekipman yükselt > tam antrenman > antrenman görevleri. Hepsi Ayrıntılar
            // açıkken görünür (eski dizilim, sığmazsa ikişer yan yana).
            var od2 = R.bittiDril != null ? Dril.Bul(R.bittiDril) : null; bool ayrintiVar = !string.IsNullOrEmpty(R.bittiBilgi);
            bool yuk = od != null && R.yukseltHazir, hdz = od != null && R.hedefHazir && R.hedef.gecerli;
            // 2026-12-20 görsel sonuç kartı: Paylaş artık ikincil yuvada değil, alt bağlantı satırının sağında kare simge (PaylasSimge);
            // an GameRoot.PaylasAn'dan (tur finali, terfi, rekor, Günün maçı). Tek ikincil yuva kuralı değişmez.
            bool payl = R.PaylasAn != null && Yerel.PaylasVar && R.match != null && R.match.matchDone;
            int nTum = (R.ustaDavet ? 1 : 0) + (R.hareketOneri ? 1 : 0) + (yuk ? 1 : 0) + (hdz ? 1 : 0) + (R.bittiIlk ? 1 : 0) + (od2 != null ? 1 : 0) + (R.mod == Mod.Dril ? 1 : 0);
            // 2026-11-07 ödüllü reklam (Core/OdulluReklam): yalnız tek ikincil yuva boşken; ana düğme yerinde kalır.
            // 2026-11-19: Maçın anı kaldırıldı (yasin); teklif yalnız diğer ikinciller yokken (antrenman, yükselt, paylaş… önceliklidir).
            // 2026-12-14: online kartında da teklif var (od yok, sabit Tüy); finalde teklif yuvayı diğer ikincillerden önce alır.
            float bh = Mathf.Max(BH, 50 * s), gap = 8 * s;
            string ct = SonucCta(R); float cth = SigdirSar(aCta, ct, w - CtaPay(s)).CalcHeight(Ic(ct), w - CtaPay(s)), cah = string.IsNullOrEmpty(R.bittiDugmeAlt) ? 0 : aCtaAlt.CalcHeight(Ic(R.bittiDugmeAlt), w);
            float ctaH = Mathf.Max(80 * s, cth + cah + 22 * s);
            bool rek = RekVar(R, od, nTum);   // normalde rek yalnız diğerleri yokken: 0 → 1 (eskisi gibi)
            // 2026-12-24 (yasin: "Maks reklam gösterimi ama oyuncuyu da rahatsız etmeyecek şekilde"; reklam yerleri raporu): başka bir
            // ikincil düğme (Ekipmanı yükselt, antrenman önerisi…) yuvayı alınca teklif hiç çıkmıyordu. Kart iki satıra sığıyorsa teklif
            // kendi satırında, ötekinin üstünde; sığmıyorsa (en küçük iPhone, büyük yazı) eski tek yuva kuralı. Kural Core'da aynı.
            bool rekSatir = false;
            if (!rek && !ayr && nTum > 0 && (kayipD && hero ? kayipRek : y + 6 * s + ctaH + 12 * s + 2 * (bh + gap) + bh <= H - bot) && RekVar(R, od, 0)) { rek = true; rekSatir = true; }
            if (rek) nTum++;
            int nIk = ayr ? nTum : Mathf.Min(rekSatir ? 2 : 1, nTum);
            float blokH = ctaH + 12 * s + nIk * (bh + gap) + bh;
            // r16: kayıpta iki ikincil düğme (Ekipmanı yükselt + Antrenman: X) alt satırı ekran dışına itiyordu. Sığmazsa ikincil
            // düğmeler ikişer yan yana dizilir (sıra ve işlev aynı; yazı küçülerek sığar, hücre yine ≥ 44 pt).
            bool cift = nIk > 1 && y + 6 * s + blokH > H - bot; if (cift) blokH -= (nIk / 2) * (bh + gap);
            float yb = Mathf.Max(y + 6 * s, H - bot - blokH);
            al = SatirAc(m0, t, SATIR_CTA, yb, s, rm, al0); float yCta = yb;
            if (BuyukDugme(new Rect(x, yb, w, ctaH), ct, R.bittiDugmeAlt, s, al, overHazir ? CtaDolum(t, rm) : -1)) root.TekrarOyna(); yb += ctaH + 12 * s; al = SatirAc(m0, t, SATIR_IKINCIL, yb, s, rm, al0);
            int ki = 0; float kw = cift ? (w - gap) / 2 : w;
            // 2026-11-27 (yasin: "izlersen Tüy kazanırsın kalsın, ama X ile geçebilsin"): teklifin sağında kare bir × düğmesi (yükseklik
            // kadar, ≥ 44 pt). Basınca teklif bu maç kapanır ve ret sayılır (OdulluReklam: 3 ret → 3 maç sus); ödül ve sayaç yanmaz.
            // Teklif zaten isteğe bağlıydı (ana düğme yerinde), × "istemiyorum"u açıkça söyletir.
            if (rek && ki < nIk)
            {
                R.ReklamTeklifGordu(); var rr = IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk);
                if (ADugme(new Rect(rr.x, rr.y, rr.width - bh - gap, rr.height), R.ReklamEtiket(), al)) R.OdulluIzle();
                var xr = new Rect(rr.xMax - bh, rr.y, bh, rr.height); bool gec = ADugme(xr, "", al);
                float xh = bh * .17f; var xm = xr.center; var xc = new Color(A_YAZI.r, A_YAZI.g, A_YAZI.b, al);   // × iki çizgi: yazı glifi 16 pt'de seçilmiyordu (r287)
                Cizgi(xm + new Vector2(-xh, -xh), xm + new Vector2(xh, xh), 2.5f * s, xc); Cizgi(xm + new Vector2(-xh, xh), xm + new Vector2(xh, -xh), 2.5f * s, xc);
                if (gec) R.ReklamGec();
            }
            if (od2 != null && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Antrenman: {0}", L.T(od2.ad)), al)) root.KayipDril(od2.id); }
            if (yuk && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Ekipmanı yükselt"), al)) { root.AnaMenu(); if (root.ui != null) root.ui.SekmeAc(Sekme.Atolye); } }
            // 2026-11-02 hedef eşya: yalnız bu maçın Tüy'ü hedefi yetişir yaptıysa (sonraki maçlarda satır "Hazır" der, düğme çıkmaz).
            if (hdz && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Hedefin hazır"), al)) { var hk = R.hedef; root.AnaMenu(); if (root.ui != null) root.ui.HedefeGit(hk.kat, hk.id); } }
            if (R.ustaDavet && ki < nIk) { R.UstaDavetGordu(); if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Zor'u dene · bir maç"), al)) root.UstaDene(); }
            if (R.hareketOneri && ki < nIk) { R.HareketOneriGordu(); if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Koşuyu sen yönet · Yarı yardımlı"), al)) { root.AnaMenu(); if (root.ui != null) root.ui.HareketSecAc(); } }
            if (R.bittiIlk && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Tam antrenman"), al)) root.Antrenman(); }
            if (R.DonusVar && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Tekrar dene"), al)) root.DrilOyna(root.drilId); }   // ana düğme rövanş, görev tekrarı ikincil
            else if (R.mod == Mod.Dril && ki < nIk) { if (ADugme(IkincilYer(ref ki, ref yb, x, kw, bh, gap, cift, nIk), L.T("Antrenman görevleri"), al)) { root.AnaMenu(); if (root.ui != null) { var dg = Dril.Bul(root.drilId); if (dg != null && dg != Sonsuz.Tanim) root.ui.AntrenmanGrup(dg.grup); root.ui.AntrenmanAc(); } } }
            al = SatirAc(m0, t, SATIR_ALT, yb, s, rm, al0); float lw = payl ? w - bh - gap : w;   // Paylaş simgesi satırın sağında, ≥ 44 pt kare
            if (payl && PaylasSimge(new Rect(x + w - bh, yb, bh, bh), s, al)) root.SonucPaylas();
            if (ayrintiVar)
            {
                float hw = (lw - gap) / 2;
                if (Baglanti(new Rect(x, yb, hw, bh), L.T(ayrinti ? "Ayrıntıları gizle" : "Ayrıntılar"), al)) { ayrinti = !ayrinti; ayrintiT = Time.unscaledTime; }
                if (Baglanti(new Rect(x + hw + gap, yb, hw, bh), L.T("Ana menü"), al)) root.AnaMenuSonuc();
            }
            else if (Baglanti(new Rect(x, yb, lw, bh), L.T("Ana menü"), al)) root.AnaMenuSonuc();
            GUI.matrix = m0; al = al0; float son = yb + bh, sinir = H - bot; if (atla && Event.current.type == EventType.MouseDown) { SonucAtla(); Event.current.Use(); }
            OkuMetin(M, od, x, w, yBas + 40 * s, yIcerik, yOdul, yCta - 6 * s);
            // ölçü içerik + alt blok (r108: son − yIcerik aradaki boşluğu da sayıyordu, boşluk kendini koruyordu)
            if (hero && Event.current.type == EventType.Repaint) { heroH = Mathf.Max(0, yIcerikSon - yIcerik) + 6 * s + blokH; if (kayipD) KayipYer(R, od, w, s, sinir, bh + gap); }
            if (EkranTuru.Acik && !EkranTuru.Olcum && Event.current.type == EventType.Repaint) SonucTani = "sonuç " + W + "x" + H + " · s " + s.ToString("F2") + " sigK " + sigK.ToString("F2") + " yazı ×" + k.ToString("F2") + " (12'lik satır " + Mathf.RoundToInt(12 * k) + " px)"
                + " · matris " + (GUI.matrix.isIdentity ? "düz" : "DÖNÜK") + " · ikincil düğme stili " + (aDug != null ? "var" : "YOK")   // tur 2: yoruma yapışan satırların kilidi
                + (hero ? " · kahraman bandı %" + (zaferUst * 100).ToString("F0") + "–" + (zaferAlt * 100).ToString("F0") : "") + " · ikincil " + nIk + "/" + nTum + (R.hedef.gecerli ? " · hedef " + R.hedef.kat + ":" + R.hedef.id + (R.hedefHazir ? " hazır" : "") : "")
                + (kayipD ? " · sahne %" + (kayipYerSon * 100).ToString("F1") : "") + " · alt düğme dibi " + son.ToString("F0") + " / sınır " + sinir.ToString("F0") + (son > sinir + 1 ? " · TAŞIYOR" : "") + " · üst " + top.ToString("F0") + " alt pay " + bot.ToString("F0")
                + " · portre ben " + PortreDurum(portreBen) + " rk " + PortreDurum(portreRk);   // 2026-12-04: simge görünürse nedeni (yok / içerik kayıp) raporda
            if (Event.current.type == EventType.Repaint && son > sinir + 1 && !hero && !overHazir && R.bittiNeden != null && kayipCare > 0 && sigK <= (kayipCare == 2 ? .85f : .75f)) kayipCare = kayipCare == 2 && ndCH[1] < ndCH[2] ? 1 : 0;   // tam kart: önce boşluklar daralır, sonra çare kısalır, en son düşer
            else if (Event.current.type == EventType.Repaint && son > sinir + 1 && sigK > .6f && !ilkTahmin)   // 2026-11-07: taban .7 → .6 (SE + büyük yazı)
                sigK = Mathf.Max(!hero && !overHazir && R.bittiNeden != null && kayipCare > 0 ? (kayipCare == 2 ? .85f : .75f) : .6f, Mathf.Floor(sigK * (sinir - top) / Mathf.Max(1, son - top) * 20) / 20);
        }
        // Kayıp düzeni açılışta bir kez karar verir: sahneye ekranın %20'si kalmıyorsa eski tam kart. İpucu satırı ve ikinci düğmenin üstündeki reklam teklifi
        // sahne daralmadan sığıyorsa çıkar (kahraman düzeninde kart içeriğe göre büyür, "altta yer var mı" sorusu burada sorulur). Sonradan gelen ileti
        // (reklam açılmadı) ve teklif yer varsa kartı büyütür.
        bool kayipRek; float kayipYerSon; string ipAcilis; const float KAYIP_BANT = .165f;
        // 2026-12-28 (r1444): iPad mini ve Air'de bant %16,5'in hemen altında kalıp oyuncu karttan düşüyordu; iPad'de %14 (118 · s) resme yeter, çare de sığar.
        bool Genis { get { return W / H > .62f; } }
        float KayipBant { get { return Genis ? .14f : KAYIP_BANT; } }
        // Neden ve çare satırı. kayipCare: 2 = çarenin tamamı, 1 = ilk yarısı (KayipKart.Kisa), 0 = yalnız neden; yer azaldıkça KayipYer indirir.
        // Stil ve ölçü metin ya da yazı boyu değişince bir kez kurulur (kart kare başına en az iki kez çizilir).
        int kayipCare = 2; string ndOnb, ndCare; GUIStyle ndStK, ndSt; float ndW, ndH; readonly float[] ndCH = new float[3]; readonly string[] ndC = new string[3];
        void NedenOlc(GameRoot R, float w, float s)
        {
            if (ndOnb == R.bittiNeden && ndCare == R.bittiCare && ndStK == aIpucu && ndW == w) return; ndOnb = R.bittiNeden; ndCare = R.bittiCare; ndStK = aIpucu; ndW = w;
            ndSt = aHedefOrta;
            for (int b = aHedefOrta.fontSize - 1, alt = aIpucu.fontSize; b >= alt && ndSt.CalcSize(Ic(ndOnb)).x > w; b--) ndSt = Stil(aHedefOrta, b);   // ipucu boyunun (13) altına inmez; yine sığmazsa iki satır
            if (ndSt.CalcSize(Ic(ndOnb)).x > w) ndSt = new GUIStyle(ndSt) { wordWrap = true };
            ndH = ndSt.CalcHeight(Ic(ndOnb), w); ndC[2] = ndCare; ndC[1] = KayipKart.Kisa(ndCare); ndC[0] = null;
            for (int i = 1; i < 3; i++) ndCH[i] = string.IsNullOrEmpty(ndC[i]) ? 0 : aIpucu.CalcHeight(Ic(ndC[i]), w) + 2 * s;
        }
        float NedenCiz(GameRoot R, float x, float y, float w, float s, float al)
        {
            NedenOlc(R, w, s); Yaz(new Rect(x, y, w, ndH), ndOnb, ndSt, A_YAZI, al); y += ndH;
            if (ndCH[kayipCare] > 0) { Yaz(new Rect(x, y + 2 * s, w, ndCH[kayipCare] - 2 * s), ndC[kayipCare], aIpucu, A_SOLUK, al); y += ndCH[kayipCare]; }
            return y + 10 * s;
        }
        void KayipYer(GameRoot R, OdulSonuc od, float w, float s, float sinir, float sira)
        {
            float yer = (sinir - heroH - 20 * s) / H - heroUst;
            // Çare kısalır, sonra düşer; neden hiç düşmez. Oyuncunun resmi KAYIP_BANT'ta da tam boy çizilir (KayipSahne ≥ 110 · s).
            if (!overHazir && R.bittiNeden != null) while (kayipCare > 0 && yer < (kayipCare == 2 && !Genis ? .2f : KayipBant)) { NedenOlc(R, w, s); yer += (ndCH[kayipCare] - ndCH[kayipCare - 1]) / H; kayipCare--; }
            kayipYerSon = yer;
            if (!overHazir && (yer < (R.bittiNeden != null ? KayipBant : .2f) || sigK < .95f)) { kayipTam = true; kayipCare = 2; sigK = 1; heroH = -1; return; }
            if (!kayipRek && yer - sira / H >= .2f) { int dig = DigerIkincil(R, od); if (dig > 0 && !RekVar(R, od, dig) && RekVar(R, od, 0)) { kayipRek = true; yer -= sira / H; } }
            if (!kayipIp && !string.IsNullOrEmpty(R.bittiIpucu) && (R.bittiIpucu != ipAcilis || !overHazir && yer - (aIpucu.CalcHeight(Ic(R.bittiIpucu), w) + 8 * s) / H >= .27f)) kayipIp = true;
        }
        // i. ikincil düğmenin yeri: tek sütunda alt alta; çift sütunda ikişer (tek kalan son düğme tam genişlik).
        static Rect IkincilYer(ref int i, ref float yb, float x, float kw, float bh, float gap, bool cift, int n)
        {
            Rect r;
            if (!cift) { r = new Rect(x, yb, kw, bh); yb += bh + gap; }
            else if (i % 2 == 0 && i == n - 1) { r = new Rect(x, yb, kw * 2 + gap, bh); yb += bh + gap; }
            else { r = new Rect(x + (i % 2) * (kw + gap), yb, kw, bh); if (i % 2 == 1) yb += bh + gap; }
            i++; return r;
        }
        void Yaz(Rect r, string t, GUIStyle st, Color c, float a) { var g = GUI.color; GUI.color = new Color(c.r, c.g, c.b, c.a * a); GUI.Label(r, t, st); GUI.color = g; }
        void KutuCiz(Rect r, GUIStyle st, float a) { if (Event.current.type != EventType.Repaint) return; var g = GUI.color; GUI.color = new Color(1, 1, 1, a); st.Draw(r, false, false, false, false); GUI.color = g; }
        static string PortreDurum(Texture t) { var r = t as RenderTexture; return t == null ? "yok" : r != null && !r.IsCreated() ? "boş" : "var"; }
        // Oyuncu halkası: renkli halka (sen limon, rakip mercan; yer de anlatır: sol sen, sağ rakip, adlar altta) + portre.
        // Portre IMGUI'de maskelenemediği için halkanın iç karesine (.15 pay = çembere içten teğet kare) oturur, köşesi taşmaz.
        // Portre yoksa (model yüklenmedi) eski kişi simgesi.
        void Yuz(Rect r, Color halka, float a, bool rakip)
        {
            Tex(r, disk, new Color(A_NAVY3.r, A_NAVY3.g, A_NAVY3.b, a)); Tex(r, ring, new Color(halka.r, halka.g, halka.b, a));
            var pt = rakip ? portreRk : portreBen;
            if (pt != null) { float q = r.width * .15f; var o = GUI.color; GUI.color = new Color(1, 1, 1, a); GUI.DrawTexture(new Rect(r.x + q, r.y + q, r.width - 2 * q, r.height - 2 * q), pt, ScaleMode.ScaleAndCrop); GUI.color = o; return; }
            float p = r.width * .2f; Tex(new Rect(r.x + p, r.y + p, r.width - 2 * p, r.height - 2 * p), Ikonlar.Kisi, new Color(A_YAZI.r, A_YAZI.g, A_YAZI.b, .85f * a));
        }
        // Üç büyük yıldız (a-bigstars): ortadaki büyük; alınan dolu altın + parıltı, alınmayan çerçeve; altında koşul (✓/✗ + yazı).
        readonly string[] yKosul = new string[3]; readonly float[] yTw = new float[3], yH = new float[3], yW = new float[3]; readonly int[] yFs = new int[3]; readonly GUIStyle[] ySt = new GUIStyle[3], yBaz = new GUIStyle[3];
        float YildizCiz(float x, float y, float w, float s, float t, bool rm, float al, float ol = 1)
        {   // ol: kahraman yerleşiminde .6 (yıldızlar küçük, koşul yazısı aynı boy: anlam yazıda da)
            var R = root; int n = Mathf.Clamp(R.bittiYildizN, 1, 3); float col = Mathf.Min(112 * s, w / n), rowH = 92 * s * ol, x0 = W / 2 - col * n / 2, kh = 0;
            for (int i = 0; i < n; i++)
            {
                bool var_ = (R.bittiMaske & (1 << i)) != 0, yeni = (R.bittiYeniMaske & (1 << i)) != 0; float sz = (n == 3 && i == 1 ? 92 : 72) * s * ol;
                float a = rm ? al : yeni ? Mathf.Clamp01((t - YildizAn(i)) / .28f) : Mathf.Clamp01((t - .25f) / .3f);
                float sc = rm || !yeni ? 1 : Mathf.LerpUnclamped(1.8f, 1, GeriYay(a)); var c = new Vector2(x0 + col * (i + .5f), y + rowH - sz / 2);
                var m = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(sc, sc), c);
                if (var_) Tex(new Rect(c.x - sz * .8f, c.y - sz * .8f, sz * 1.6f, sz * 1.6f), Ikonlar.Isik, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, .45f * a));
                Tex(new Rect(c.x - sz / 2, c.y - sz / 2, sz, sz), var_ ? Ikonlar.YildizDolu : Ikonlar.YildizBos, var_ ? new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, a) : new Color(1, 1, 1, .35f * a));
                GUI.matrix = m;
                string ks = R.bittiKosul != null && i < R.bittiKosul.Length ? R.bittiKosul[i] : ""; float ik = 13 * s, tw = col - ik - 8 * s;
                // 2026-11-07 (r127 sonuc_se_buyuk "Oppon/ent", "smash/es"): dar sütunda uzun sözcük harf ortasından bölünüyordu;
                // en uzun sözcük sığana kadar yazı küçülür (en çok %75'e).
                // Ölçüm önbelleği (2026-11-12 22:05 fikir 7, inceleme YAP): Split + küçültme döngüsü + CalcHeight/CalcSize her OnGUI
                // çağrısında (Layout + Repaint) koşuyordu, kart açık kaldıkça çöp üretiyordu. Yazı, sütun genişliği ya da taban boy
                // değişince yeniden ölçülür (ekran dönmesi, Büyük yazı); aksi hâlde saklanan stil ve boylar kullanılır.
                GUIStyle kst; float h, kw0;
                if (yKosul[i] != ks || yTw[i] != tw || yFs[i] != aKosul.fontSize || yBaz[i] != aKosul || ySt[i] == null)
                {
                    kst = aKosul; string uz = ""; foreach (var kw in ks.Split(' ')) if (kw.Length > uz.Length) uz = kw;
                    for (int fs = aKosul.fontSize; fs > Mathf.RoundToInt(aKosul.fontSize * .75f) && kst.CalcSize(Ic(uz)).x > tw; fs--) kst = Stil(aKosul, fs - 1);
                    yKosul[i] = ks; yTw[i] = tw; yFs[i] = aKosul.fontSize; yBaz[i] = aKosul; ySt[i] = kst; yH[i] = kst.CalcHeight(Ic(ks), tw); yW[i] = kst.CalcSize(Ic(ks)).x;
                }
                kst = ySt[i]; h = yH[i]; kw0 = yW[i];
                float tx = c.x - Mathf.Min(tw, kw0) / 2 + ik / 2 + 2 * s, ty = y + rowH + 8 * s, ka = rm ? al : Mathf.Clamp01((t - .3f) / .3f);
                Tex(new Rect(tx - ik - 3 * s, ty + 1 * s, ik, ik), var_ ? Ikonlar.Tik : Ikonlar.Carpi, var_ ? new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, ka) : new Color(A_SOLUK.r, A_SOLUK.g, A_SOLUK.b, ka));   // 2026-12-13: ✓ limon (senin başarın, §8.1)
                Yaz(new Rect(tx, ty, tw, h), ks, kst, var_ ? A_YAZI : A_SOLUK, ka); kh = Mathf.Max(kh, h);
            }
            return y + rowH + 8 * s + kh + (ol < 1 ? 8 : 14) * s;
        }
        // Ödül kartı (a-rew): Tüy sayarak (yıldızlardan sonra .9 sn), XP çubuğu ondan sonra .7 sn'de dolar (2026-12-13; önce aynı
        // anda doluyordu), seviye atladıysan şerit XP dolunca.
        bool basarimCaldi = true;
        object odulOnb; int odulOnbRek; string odulOnbEn; int onbL0, onbKalan0, onbGerek0; bool onbHedefli; string onbAlt, onbHSol, onbHSag, odulOnbHedef, onbSag; int onbSagK = -1;   // OdulCiz metin önbelleği
        readonly List<string> onbKisa = new List<string>(); string onbKisaYazi; GUIStyle onbKisaSt;
        string KisaNot(float w)
        {
            if (onbKisaSt == aIpucu) return onbKisaYazi; onbKisaSt = aIpucu; onbKisaYazi = onbKisa[0]; var st = new GUIStyle(aIpucu) { wordWrap = false };
            for (int i = 1; i < onbKisa.Count; i++) { string y = onbKisaYazi + " · " + onbKisa[i]; if (st.CalcSize(Ic(y)).x <= w) onbKisaYazi = y; }
            return onbKisaYazi;
        }
        float OdulCiz(OdulSonuc od, float x, float y, float w, float s, float t, bool rm, float al, bool dar = false)
        {
            float p = 14 * s, ik = 30 * s, rh = 34 * s, t1 = TuyBasT(), e = rm ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - t1) / TUY_SURE));
            // 2026-12-13 sıra: XP çubuğu Tüy bitince kendi .7 sn'sinde dolar (ex), seviye şeridi XP dolunca (SvT). e yalnız Tüy'ün (hareketi azaltta sayaç).
            float tx_ = XpBasT(od), tsv = SvT(od), ex = rm ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - tx_) / XP_SURE));
            bool lv = od.sonra > od.once;
            // 2026-11-10 inceleme (fikir 22:09 #4): kartın metinleri (L.T/Regex, ConvertAll, Join, OyuncuSv, AcilanAralik) her
            // OnGUI çağrısında (karede ≥ 2, 120 Hz'de 240/sn) yeniden kuruluyordu; tam Tüy sayacı ve uçan tüylerin aktığı an.
            // Artık sonuç (od) ve dil değişince bir kez kurulur; sayılar ve çubuk canlanmaya devam eder (L0/kalan0/gerek0 da önbellekte).
            string hAnah = root.hedef.gecerli ? root.hedef.ad : null;   // hedef sonradan hesaplanırsa satır yenilensin
            // 2026-12-17 reklam ödülü: kendi satırında (aşağıda), alt yazının ek ödül dökümüne bir daha girmez; kaç Tüy olduğu
            // önbellek anahtarında (aynı od nesnesi reklamdan sonra büyür).
            int rk = root.rekKazanc; float rt = rk > 0 ? Time.unscaledTime - root.rekKazancT : -1;
            if (!ReferenceEquals(odulOnb, od) || odulOnbEn != L.Dil || hAnah != odulOnbHedef || odulOnbRek != rk)
            {
            odulOnb = od; odulOnbEn = L.Dil; odulOnbHedef = hAnah; odulOnbRek = rk; onbSag = null;
            var ekL = od.ek.FindAll(q => !q.StartsWith(REK_EK));
            string ek = ekL.Count > 0 ? string.Join(" · ", ekL.ConvertAll(q => L.Cumle(q)).ToArray()) : null;
            // Seviye çubuğu sayıyla da okunur (2026-10-29): "Sv 4 · 120/300 XP"; seviye atlanınca açılanlar adıyla
            // (en çok 3 ad + "+n"), Profil'e gitmeden.
            Ayar.gear.OyuncuSv(out onbL0, out onbKalan0, out onbGerek0);
            string svYazi = L.T("Sv {0}", onbL0) + (onbGerek0 > 0 ? " · " + onbKalan0 + "/" + onbGerek0 + " XP" : "");
            string acil = null;
            if (lv) { var ac = Karakter.AcilanAralik(od.once, od.sonra); if (ac.Count > 0) { var ad3 = ac.GetRange(0, Mathf.Min(3, ac.Count)).ConvertAll(q => L.T(q)); acil = L.T("Açıldı: {0}", string.Join(" · ", ad3.ToArray()) + (ac.Count > 3 ? " +" + (ac.Count - 3) : "")); } }
            // 2026-11-01 (yasin: "tüy kazanımı ve level atlanırsa o bilgi net şekilde gözlenebilmeli"): toplam Tüy artık alt yazıda
            // değil, Tüy satırında kazanılanla birlikte sayar; seviye atlamak kartın içinde turuncu çerçeveli kendi şeridi (ok + yazı +
            // yeni seviye büyük), yaylanarak gelir. Alt yazıda yalnız seviye çubuğunun sayısı, ek ödül ve açılanlar kalır.
            // 2026-11-02 (Ar-Ge 11:40 #2, yasin "Yap"): ek ödüllerin hepsi alt yazıdaydı ("günün ilk galibiyeti +50 · yeni basamak +60 ·
            // yeni yıldız +20"), büyük yazıda üç satır olup kahraman bandından yer çalıyordu. Kartta en büyüğü ve "+n ödül daha";
            // tam döküm Ayrıntılar'ın başında (GameRoot.bittiBilgi). Seviye sayısı (Sv · XP) hep kalır.
            int ekDiger; string ekBuyuk = Hedef.EnBuyukEk(ekL, out ekDiger);
            if (ekBuyuk != null) ek = L.Cumle(ekBuyuk) + (ekDiger > 0 ? " · " + L.T("+{0} ödül daha", ekDiger) : "");
            // 2026-11-10 seviye ödülü (Gear.SvOdul): seviye atlanan maçta kartta "Seviye ödülü +n Tüy"; açılanların önünde.
            if (od.svTuy > 0) acil = L.T("Seviye ödülü +{0} Tüy", od.svTuy) + (acil != null ? " · " + acil : "");
            if (od.efsane > 0) acil = L.T("Efsane {0} · +{1} Tüy", od.efsane, od.efsaneTuy) + (acil != null ? " · " + acil : "");   // 2026-11-10 Gear.EFSANE_XP
            // 2026-11-11 inceleme (fikir 19:05 #3): bu maçta kazanılan başarım adıyla alt yazının ilk satırında; Tüy sayımı bitince
            // tek görev çanı + "ralli" titreşimi (aşağıda). Game Center afişi açılmaz (maç sonu kartının üstüne binerdi).
            string bsY = null; var mb = Basarim.MacYeni; basarimCaldi = mb.Count == 0;
            if (mb.Count > 0) bsY = L.T("Başarım: {0}", UiKok.BasarimAdi(mb[0])) + (mb.Count > 1 ? " · " + L.T("+{0} başarım daha", mb.Count - 1) : "");
            // 2026-12-27: kahraman düzeninde (oyuncu kartın üstünde) seviye atlanan kart dört satır not taşıyordu, oyuncu küçülüyordu. Orada tek satır:
            // en önemlileri sırayla, sığdığı kadar (OdulCiz); tamamı Ayrıntılar'ın başında. Yeni seviye şeritte zaten büyük yazıyor.
            onbKisa.Clear(); if (lv) { if (od.svTuy > 0) onbKisa.Add(L.T("Seviye ödülü +{0} Tüy", od.svTuy)); if (od.efsane > 0) onbKisa.Add(L.T("Efsane {0} · +{1} Tüy", od.efsane, od.efsaneTuy)); if (mb.Count > 0) onbKisa.Add(L.T("Başarım: {0}", UiKok.BasarimAdi(mb[0]))); if (ek != null) onbKisa.Add(ek); onbKisa.Add(svYazi); } onbKisaSt = null;
            onbAlt = (bsY != null ? bsY + "\n" : "") + (acil != null ? acil + "\n" : "") + svYazi + (ek != null ? " · " + ek : "");
            // 2026-12-28 kayıpta en yakın gerçek hedef (GameRoot.KayipSozleri): seviye sayısının yerini alır, yeni satır açmaz (çubuk seviyeyi
            // göstermeyi sürdürür). Seviye atlandıysa asıl haber odur, hedef yazılmaz.
            onbHedefli = !lv && root.bittiHedef != null; if (onbHedefli) onbAlt = root.bittiHedef + (bsY != null ? "\n" + bsY : "") + (ek != null ? "\n" + ek : "");
            onbHSol = null;
            if (root.hedef.gecerli) { var hd0 = root.hedef; onbHSol = L.T("Hedef: {0}", L.T(hd0.ad)); int hm = Hedef.MacTahmini(Hedef.Kalan(hd0.fiyat, Ayar.gear.eko.tuy), PlayerPrefs.GetString(Hedef.SON_ANAHTAR, "")); if (hm > 0) onbHSol += " · " + L.T("≈ {0} maç", hm); onbHSag = L.T("{0} Tüy kaldı", 99999); }   // 2026-11-07 GD6
            }
            if (!basarimCaldi && Event.current.type == EventType.Repaint && t > SahneSonT(od) + .1f) {   // 2026-12-13: sahnenin sonunda (eskiden t1 + 1, XP dolarken)
                basarimCaldi = true; root.sfx.Gorev(); Yerel.Hap("ralli"); }
            int kalan0 = onbKalan0, gerek0 = onbGerek0; string alt = dar && onbKisa.Count > 0 ? KisaNot(w - 2 * p) : onbAlt; float ah = aIpucu.CalcHeight(Ic(alt), w - 2 * p);
            float lvH = lv ? 48 * s : 0;
            // Hedef eşya satırı (2026-11-02, Core/Hedef): "Hedef: Yıldız pelerini · 640 Tüy kaldı" + ince çubuk; çubuk ve kalan sayı
            // uçan tüylerle birlikte ilerler (Tüy sayacıyla aynı kaz). Yalnız renkle değil: kalan sayı ya da "Hazır" yazar.
            var hd = root.hedef; string hSol = null, hSag = null; float hTh = 0, hSw = 0, hH = 0;
            if (hd.gecerli)
            {
                hSol = onbHSol ?? ""; hSag = onbHSag; hSw = aHedefSag.CalcSize(Ic(hSag)).x + 4 * s;
                hTh = Mathf.Max(aHedefSol.CalcHeight(Ic(hSol), w - 2 * p - hSw - 8 * s), aHedefSag.CalcSize(Ic(hSag)).y); hH = 8 * s + hTh + 6 * s + 6 * s;
            }
            // baz: maçın kendi Tüy'ü (reklamdan önceki kart); rekH: reklam ödülü satırı (izlendiyse), Tüy satırının hemen altında.
            int baz = od.tuy - (root.rekOdulIcinde ? rk : 0); float rekH = rk > 0 ? rh + 6 * s : 0;
            float h = p + rh + 6 * s + rekH + rh + (lv ? lvH + 8 * s : 0) + hH + 6 * s + ah + p; var r = new Rect(x, y, w, h); KutuCiz(r, aKutuS, al);
            float yy = y + p, rx_ = x + w - p;
            // 2026-10-29 (yasin: "Tüy kazanımları güzel bir animasyonla gösterilmeli, uçuşup bakiyeye giren tüycükler gibi"):
            // sayaç artık tüyler kutuya kondukça artar (TuyUcus); kutu her konuşta hafifçe şişer. Hareketi azaltta sayaç eskisi gibi.
            int tn = TuyAdet(baz); float var_ = rm || baz <= 0 ? 1 : TuyVaran(t, t1, tn) / (float)tn;
            int rn = TuyAdet(rk), rVar = rk <= 0 ? 0 : rm ? rk : Mathf.RoundToInt(rk * TuyVaran(rt, REK_GEC, rn) / (float)rn);   // reklam tüylerinden konanlar
            var kutuR = new Rect(x + p, yy + (rh - ik) / 2, ik, ik); float sis = rm ? 1 : 1 + .22f * Mathf.Max(TuyNabiz(t, t1, tn), rk > 0 ? TuyNabiz(rt, REK_GEC, rn) : 0);
            var mk = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(sis, sis), kutuR.center);
            KutuCiz(kutuR, aKutuIkon, al); Tex(new Rect(x + p + ik * .2f, yy + (rh - ik) / 2 + ik * .2f, ik * .6f, ik * .6f), Ikonlar.Tuy, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, al));
            GUI.matrix = mk; tuyHedef = kutuR.center;
            int onceTuy = Ayar.gear.eko.tuy - rk - baz, kaz = Mathf.RoundToInt(baz * (rm ? e : var_)), topN = onceTuy + kaz + rVar;
            float lx_ = x + p + ik + 10 * s, tyw = aSatir.CalcSize(Ic(L.T("Tüy"))).x;
            Yaz(new Rect(lx_, yy, tyw, rh), L.T("Tüy"), aSatir, A_YAZI, al);
            // "Toplam" kazanç sayısıyla çakışmasın (2026-11-07, yasin "yazılar üst üste biniyor"; r127 sonuc_se_buyuk'ta "Total 965"
            // ile "+120" üst üsteydi): kalan boşluk ölçülür, sığmazsa yazı 11 pt'ye kadar küçülür, yine sığmazsa hiç çizilmez
            // (toplam üst çubukta zaten görünüyor).
            float kzw = aSayi.CalcSize(Ic("+" + baz)).x, tx0 = lx_ + tyw + 8 * s, tbos = rx_ - kzw - 8 * s - tx0; string tStr = L.T("Toplam {0}", topN);
            for (int tfs = Mathf.RoundToInt(13 * aK); tfs >= Mathf.RoundToInt(11 * aK) && tbos > 0; tfs--)
            { var tst = Stil(aIz, tfs); if (tst.CalcSize(Ic(tStr)).x <= tbos) { Yaz(new Rect(tx0, yy + 1 * s, tbos, rh), tStr, tst, A_SOLUK, al); break; } }
            Yaz(new Rect(rx_ - 120 * s, yy, 120 * s, rh), "+" + kaz, aSayi, A_ALTIN, al); yy += rh + 6 * s;
            if (rk > 0) { rekKaynak = RekSatir(x + p, yy, rx_, ik, rh, s, rt, rk, rm, al); yy += rh + 6 * s; }
            KutuCiz(new Rect(x + p, yy + (rh - ik) / 2, ik, ik), aKutuIkon, al); Yaz(new Rect(x + p, yy + (rh - ik) / 2, ik, ik), "XP", Stil(aLv, Mathf.RoundToInt(13 * aK)), A_YAZI, al);
            string xs = "+" + Mathf.RoundToInt(od.xp * ex); float xw = aSayi.CalcSize(Ic("+" + od.xp)).x + 4 * s;
            int kalan = kalan0, gerek = gerek0;
            float son = gerek > 0 ? kalan / (float)gerek : 1, bas = lv ? 0 : Mathf.Clamp01((kalan - od.xp) / (float)Mathf.Max(1, gerek)), dol = lv ? (ex < .5f ? Mathf.Lerp(.3f, 1, ex * 2) : Mathf.Lerp(0, son, (ex - .5f) * 2)) : Mathf.Lerp(bas, son, ex);
            var bar = new Rect(x + p + ik + 10 * s, yy + rh / 2 - 5 * s, rx_ - xw - 10 * s - (x + p + ik + 10 * s), 10 * s);
            Fill(bar, new Color(1, 1, 1, .12f * al)); Fill(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(dol), bar.height), new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, al));   // 2026-12-13: menüdeki gibi limon (yasin 20 Kas "A · Limon"; sarı yalnız eylem)
            Yaz(new Rect(rx_ - xw, yy, xw, rh), xs, aSayi, A_YAZI, al); yy += rh;
            if (lv)
            {   // seviye şeridi: XP çubuğu dolup taşınca (SvT) yaylanarak (1,25 → 1) gelir; hareketi azaltta yalnız solma. 2026-12-13: limon (senin ilerlemen)
                float la = rm ? al : Mathf.Clamp01((t - tsv) / .25f), lsc = rm ? 1 : Mathf.LerpUnclamped(1.25f, 1, GeriYay(Mathf.Clamp01((t - tsv) / SV_GELIS)));
                var lr = new Rect(x + p, yy + 8 * s, w - 2 * p, lvH); var lm = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(lsc, lsc), lr.center);
                KutuCiz(lr, aKutuSen, la);
                string ls = UiKok.Buyuk(L.T("Seviye atladın")), lsv = L.T("Sv {0}", od.sonra); var lst = Stil(aLv, Mathf.RoundToInt(17 * aK)); var nst = Stil(aSayi, Mathf.RoundToInt(24 * aK));
                float ik2 = 22 * s, lw = lst.CalcSize(Ic(ls)).x, nw = nst.CalcSize(Ic(lsv)).x, tw2 = ik2 + 8 * s + lw + 12 * s + nw, lx0 = lr.center.x - tw2 / 2;
                Tex(new Rect(lx0, lr.center.y - ik2 / 2, ik2, ik2), Ikonlar.Yukari, new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, la));
                Yaz(new Rect(lx0 + ik2 + 8 * s, lr.y, lw, lvH), ls, lst, A_LIMON, la);
                Yaz(new Rect(lx0 + ik2 + 20 * s + lw, lr.y, nw, lvH), lsv, nst, A_YAZI, la);
                GUI.matrix = lm; yy += lvH + 8 * s;
            }
            if (hd.gecerli)
            {
                int hKalan = Hedef.Kalan(hd.fiyat, topN); float hOnce = Hedef.Oran(hd.fiyat, onceTuy), hSimdi = Hedef.Oran(hd.fiyat, topN);
                if (hKalan != onbSagK || onbSag == null) { onbSagK = hKalan; onbSag = hKalan > 0 ? L.T("{0} Tüy kaldı", hKalan) : L.T("Hazır"); }   // yalnız sayı değişince
                string sag = onbSag; float ty = yy + 8 * s;
                Yaz(new Rect(x + p, ty, w - 2 * p - hSw - 8 * s, hTh), hSol, aHedefSol, A_YAZI, al);
                Yaz(new Rect(rx_ - hSw, ty, hSw, hTh), sag, aHedefSag, hKalan > 0 ? A_ALTIN : A_LIMON, al);   // "Hazır" limon (2026-12-13; yazı da söylüyor, yalnız renk değil)
                var hb = new Rect(x + p, yy + hH - 6 * s, w - 2 * p, 6 * s);
                Fill(hb, new Color(1, 1, 1, .12f * al));
                Fill(new Rect(hb.x, hb.y, hb.width * hOnce, hb.height), new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, .55f * al));   // maçtan önce
                Fill(new Rect(hb.x + hb.width * hOnce, hb.y, hb.width * Mathf.Max(0, hSimdi - hOnce), hb.height), new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, al));   // bu maç
                yy += hH;
            }
            Yaz(new Rect(x + p, yy + 6 * s, w - 2 * p, ah), alt, aIpucu, onbHedefli ? A_YAZI : A_SOLUK, al);
            if (!rm && baz > 0) TuyUcus(t, t1, tn, new Vector2(W / 2f, y - 70 * s), tuyHedef, s, al);   // kartın üstünde (sonra çizilir)
            if (!rm && rk > 0) TuyUcus(rt, REK_GEC, rn, rekKaynak, tuyHedef, s, al, REK_YAY);   // reklam satırının sayısından kutuya
            return y + h + 10 * s;
        }
        // ---- reklam ödülü satırı ve uçuşu (2026-12-17, yasin: "Reklamdan kazandığı tutarı ayrıca görebilmeli, reklam bitince o da tüy
        // paralarına uçuşmalı") ----
        // Reklam kapanınca (GameRoot.rekKazancT) kartın Tüy satırının altına "Reklam ödülü +N" satırı .25 sn'de solarak ve hafif
        // yaylanarak gelir; REK_GEC'te tüyler o satırın sayısından kalkıp maç tüyleriyle aynı yayla Tüy kutusuna konar, Toplam
        // kondukça sayar, kutu konuşlarda şişer. "+N" yerinde kalır: oyuncu reklamın ne kazandırdığını kart açık kaldıkça görür.
        // Maçın kendi "+kaz"ı reklamla büyümez (iki kazanç ayrı okunur). Hareketi azaltta uçuş yok: satır solarak gelir, Toplam
        // doğrudan son değerdir. Son tüy konunca tek tık sesi + "tick" titreşimi (SonucZaman). Uçuş süresi maç tüyleriyle aynı (.9 sn).
        // Online kartta ödül kartı yoksa (arkadaş/oda maçı) aynı iki satır küçük bir kartta (RekKartCiz).
        public const string REK_EK = "reklam ödülü +";   // Gear.ReklamOdulu'nun od.ek'e yazdığı satırın başı
        const float REK_GEC = .6f, REK_SON = REK_GEC + TUY_SURE, REK_YAY = 50f;   // REK_SON: son tüyün konuşu (TuyKonus, i = n − 1)
        Vector2 rekKaynak; float rekCaldiT = -99;
        // Satırı çizer, "+N" sayısının merkezini döner (uçuşun çıkışı).
        Vector2 RekSatir(float lx, float yy, float rx_, float ik, float rh, float s, float rt, int rk, bool rm, float al)
        {
            float a = Mathf.Clamp01(rt / .25f) * al, sc = rm ? 1 : Mathf.LerpUnclamped(1.15f, 1, GeriYay(Mathf.Clamp01(rt / .35f)));
            var sat = new Rect(lx, yy, rx_ - lx, rh); var m = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(sc, sc), sat.center);
            var kr = new Rect(lx, yy + (rh - ik) / 2, ik, ik); KutuCiz(kr, aKutuIkon, a);
            Tex(new Rect(kr.x + ik * .25f, kr.y + ik * .25f, ik * .5f, ik * .5f), Ikonlar.Oyna, new Color(A_YAZI.r, A_YAZI.g, A_YAZI.b, a));
            string ad = L.T("Reklam ödülü"), sy = "+" + rk; float sw = aSayi.CalcSize(Ic(sy)).x, lx2 = lx + ik + 10 * s;
            Yaz(new Rect(lx2, yy, Mathf.Max(0, rx_ - sw - 8 * s - lx2), rh), ad, Sigdir(aSatir, ad, Mathf.Max(1, rx_ - sw - 8 * s - lx2)), A_YAZI, a);
            Yaz(new Rect(rx_ - sw, yy, sw, rh), sy, aSayi, A_ALTIN, a);
            GUI.matrix = m;
            return new Vector2(rx_ - sw / 2, yy + rh / 2);
        }
        // Ödül kartı olmayan maç (online arkadaş/oda): reklam ödülü için kısa kart: Tüy kutusu + Toplam, altında reklam satırı.
        float RekKartCiz(float x, float y, float w, float s, bool rm, float al)
        {
            int rk = root.rekKazanc; if (rk <= 0) return y;
            float p = 14 * s, ik = 30 * s, rh = 34 * s, rt = Time.unscaledTime - root.rekKazancT, h = p + rh + 6 * s + rh + p;
            KutuCiz(new Rect(x, y, w, h), aKutuS, al);
            float yy = y + p, rx_ = x + w - p; int rn = TuyAdet(rk), rVar = rm ? rk : Mathf.RoundToInt(rk * TuyVaran(rt, REK_GEC, rn) / (float)rn);
            var kutuR = new Rect(x + p, yy + (rh - ik) / 2, ik, ik); float sis = rm ? 1 : 1 + .22f * TuyNabiz(rt, REK_GEC, rn);
            var mk = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(sis, sis), kutuR.center);
            KutuCiz(kutuR, aKutuIkon, al); Tex(new Rect(kutuR.x + ik * .2f, kutuR.y + ik * .2f, ik * .6f, ik * .6f), Ikonlar.Tuy, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, al));
            GUI.matrix = mk; var hedef = kutuR.center;
            float lx_ = x + p + ik + 10 * s, tyw = aSatir.CalcSize(Ic(L.T("Tüy"))).x;
            Yaz(new Rect(lx_, yy, tyw, rh), L.T("Tüy"), aSatir, A_YAZI, al);
            string tStr = L.T("Toplam {0}", Ayar.gear.eko.tuy - rk + rVar); float tx0 = lx_ + tyw + 8 * s, tbos = rx_ - tx0;
            for (int tfs = Mathf.RoundToInt(13 * aK); tfs >= Mathf.RoundToInt(11 * aK) && tbos > 0; tfs--)
            { var tst = Stil(aIz, tfs); if (tst.CalcSize(Ic(tStr)).x <= tbos) { Yaz(new Rect(tx0, yy + 1 * s, tbos, rh), tStr, tst, A_SOLUK, al); break; } }
            yy += rh + 6 * s;
            var kay = RekSatir(x + p, yy, rx_, ik, rh, s, rt, rk, rm, al);
            if (!rm) TuyUcus(rt, REK_GEC, rn, kay, hedef, s, al, REK_YAY);
            return y + h + 10 * s;
        }
        // Uçan tüyler (2026-10-29): yıldızların altından (kartın üstü) çıkar, yayla dönerek Tüy kutusuna konar. Adet tutarla
        // büyür ama 4–14 arasında kalır (çok tüy ekranı boğar, az tüy "ödül" demez). Her tüyün çıkışı .06 sn arayla, uçuşu
        // .55 sn; ilki eski sayaçla aynı anda (t1 + .1) konar, sonuncusu t1 + TUY_SURE'de. Yön ve yay tüy
        // başına sabit sözde rastgele (i'den), kare hızından bağımsız: ekran turu aynı anı hep aynı çizer.
        Vector2 tuyHedef;
        const float TUY_UCUS = .55f;
        static int TuyAdet(int tuy) { return Mathf.Clamp(4 + tuy / 10, 4, 14); }
        static float TuyKonus(int i, float t1, int n) { return t1 + .1f + (TUY_SURE - .1f) * (n <= 1 ? 0 : i / (float)(n - 1)); }
        static int TuyVaran(float t, float t1, int n) { int k = 0; for (int i = 0; i < n; i++) if (t >= TuyKonus(i, t1, n)) k++; return k; }
        static float TuyNabiz(float t, float t1, int n)
        {
            float en = 0; for (int i = 0; i < n; i++) { float d = t - TuyKonus(i, t1, n); if (d >= 0 && d < .25f) en = Mathf.Max(en, 1 - d / .25f); }
            return en;
        }
        void TuyUcus(float t, float t1, int n, Vector2 bas, Vector2 hedef, float s, float al, float yay = 160)
        {
            if (Event.current.type != EventType.Repaint) return;
            for (int i = 0; i < n; i++)
            {
                float k = TuyKonus(i, t1, n), u = (t - (k - TUY_UCUS)) / TUY_UCUS; if (u <= 0 || u >= 1) continue;
                float h1 = Mathf.Repeat(Mathf.Sin(i * 12.9898f) * 43758.5453f, 1), h2 = Mathf.Repeat(Mathf.Sin(i * 78.233f) * 12345.678f, 1);
                var p0 = bas + new Vector2((h1 - .5f) * yay * s, (h2 - .5f) * 30 * s);   // yay: çıkışın yatay saçılımı (reklam satırı dar: REK_YAY)
                var p1 = new Vector2(Mathf.Lerp(p0.x, hedef.x, .35f) + (h2 - .5f) * 120 * s, Mathf.Min(p0.y, hedef.y) - (40 + 50 * h1) * s);   // yay tepesi
                float e = u * u * (3 - 2 * u), a = 1 - e;
                var q = a * a * p0 + 2 * a * e * p1 + e * e * hedef;
                float sz = Mathf.Lerp(26, 16, e) * s, gor = Mathf.Clamp01(u / .15f) * al, don = (h1 - .5f) * 80 + 540 * u * (h2 < .5f ? 1 : -1);
                var m = GUI.matrix; GUIUtility.RotateAroundPivot(don, q);
                Tex(new Rect(q.x - sz / 2, q.y - sz / 2, sz, sz), Ikonlar.Tuy, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, gor));
                GUI.matrix = m;
            }
        }
        // Turun basamak çizgisi (a-road): geçilen limon, şimdiki çizgili, gelecek soluk; yanında "3/6" (yalnız renkle değil).
        float YolCiz(float x, float y, float w, float s, float al)
        {
            var p = Ayar.ilerleme; int g = root.bittiG, tr = KariyerVeri.TurOf(g), sira = p.HepsiBitti ? -1 : p.Siradaki(), gec = 0, yeni = root.bittiYeniG;
            for (int j = 0; j < KariyerVeri.BASAMAK; j++) if (p.Kazanildi(KariyerVeri.Global(tr, j))) gec++;
            float kt = Ayar.reduce || overT0 < 0 ? 9 : Time.unscaledTime - overT0, du = yeni >= 0 ? Mathf.Clamp01((kt - .25f) / .3f) : 1, de = 1 - (1 - du) * (1 - du);
            if (yeni >= 0 && du >= 1 && !yolTik) { yolTik = true; root.sfx.Tik(1320); Yerel.Hap("tick"); }
            if (du < 1 && gec > 0) gec--;
            string sol = UiKok.Buyuk(L.T(UiKok.TurAd(tr))), sag = gec + "/" + KariyerVeri.BASAMAK; float sw = aIz.CalcSize(Ic(sol)).x, gw = aIz.CalcSize(Ic(sag)).x, h = 16 * s;
            Yaz(new Rect(x, y, sw, h), sol, aIz, A_SOLUK, al); Yaz(new Rect(x + w - gw, y, gw, h), sag, aIz, A_SOLUK, al);
            float bx = x + sw + 10 * s, bw = w - sw - gw - 20 * s, pw = (bw - 5 * s * (KariyerVeri.BASAMAK - 1)) / KariyerVeri.BASAMAK;
            for (int j = 0; j < KariyerVeri.BASAMAK; j++)
            {
                int gj = KariyerVeri.Global(tr, j); var r = new Rect(bx + j * (pw + 5 * s), y + h / 2 - 2.5f * s, pw, 5 * s);
                if (gj == yeni && du < 1)
                {
                    Fill(r, new Color(1, 1, 1, .14f * al));
                    if (de > 0) Fill(new Rect(r.x, r.y, r.width * de, r.height), new Color(A_TURUNCU.r, A_TURUNCU.g, A_TURUNCU.b, al));
                }
                else if (gj == sira) Tex(r, Ikonlar.Serit, new Color(1, 1, 1, al * (yeni >= 0 ? Mathf.Clamp01((kt - .55f) / .2f) : 1)));
                else Fill(r, p.Kazanildi(gj) ? new Color(A_TURUNCU.r, A_TURUNCU.g, A_TURUNCU.b, al) : new Color(1, 1, 1, .14f * al));
                if (gj == yeni && kt > .55f && kt < .8f) Fill(r, new Color(1, 1, 1, .7f * (1 - (kt - .55f) / .25f) * al));   // tek parlama
            }
            return y + h + 10 * s;
        }
        // Ayrıntılar: iki özet kartı (sayı + adı) ve tam liste (eski ekranın içeriği).
        string ayrOnb, ayrAlt, ayrBilgi; string AyrintiYazi(string b) { if (ayrBilgi != b || ayrAlt != onbAlt) { ayrBilgi = b; ayrAlt = onbAlt; ayrOnb = onbAlt + (string.IsNullOrEmpty(b) ? "" : "\n" + b); } return ayrOnb; }   // kartta kısalan not burada tam
        float AyrintiCiz(float x, float y, float w, float s, float al)
        {
            var R = root; int n = R.bittiKart.Count; float g = 10 * s, kw = n > 1 ? (w - g) / 2 : w, kh = 0; var vs = Stil(aSkor, Mathf.RoundToInt(30 * aK));
            foreach (var kk in R.bittiKart) kh = Mathf.Max(kh, aIpucu.CalcHeight(Ic(L.T(kk.ad)), kw - 16 * s));
            kh += 40 * s + 14 * s;
            for (int i = 0; i < n; i++)
            {
                var r = new Rect(x + i * (kw + g), y, kw, kh); KutuCiz(r, aKutuS, al); var kk = R.bittiKart[i];
                float ct = Ayar.reduce || ayrintiT < 0 ? 9 : Time.unscaledTime - ayrintiT - .1f * i, cu = Mathf.Clamp01(ct / .4f); cu = 1 - (1 - cu) * (1 - cu);
                Yaz(new Rect(r.x, r.y + 6 * s, r.width, 38 * s), cu >= 1 ? kk.deger.ToString() : Mathf.RoundToInt(kk.deger * cu).ToString(), vs, A_LIMON, al); Yaz(new Rect(r.x + 8 * s, r.y + 46 * s, r.width - 16 * s, kh - 50 * s), L.T(kk.ad), aIpucu, A_YAZI, al);
            }
            if (n > 0) y += kh + 10 * s;
            string bilgi = R.odul != null && ReferenceEquals(odulOnb, R.odul) && onbKisa.Count > 0 ? AyrintiYazi(R.bittiBilgi) : R.bittiBilgi; float ih = aIpucu.CalcHeight(Ic(bilgi), w - 28 * s); var bk = new Rect(x, y, w, ih + 24 * s); KutuCiz(bk, aKutuS, al);
            Yaz(new Rect(x + 14 * s, y + 12 * s, w - 28 * s, ih), bilgi, aIpucu, A_YAZI, al);
            return y + bk.height + 10 * s;
        }
        // Büyük eğik düğme (a-cta, IMGUI): limon eğik doku, solda başlık + alt satır, sağda koyu daire içinde ok. Basılıyken .96.
        // "Sıradaki: İl şampiyonası" düğmede iki kez yazılıyordu (alt satır zaten "İl şampiyonası · Rocco"): alt satır varsa
        // başlık iki noktadan öncesi (a-cta: "SIRADAKİ"); yoksa tamamı.
        static string CtaBaslik(string t, string alt)
        {
            if (string.IsNullOrEmpty(t)) return ""; int i = t.IndexOf(": "); return i > 0 && !string.IsNullOrEmpty(alt) ? t.Substring(0, i) : t;
        }
        // 2026-11-23 inceleme (fikir 22:06 #1): maç sonu kartı her OnGUI olayında (karede ≥ 2) büyük harfli başlıkları yeniden
        // kuruyordu (Buyuk = 3 ayırma, CtaBaslik Substring); zafer kamerası ve sevinç sürerken GC kesiği. Girdi aynı dize
        // olduğu sürece sonuç önbellekten; L.T aynı dil için aynı dizeyi döndürür, dil değişince anahtar kendiliğinden değişir.
        readonly Dictionary<string, string> buyukOnb = new Dictionary<string, string>();
        string BuyukO(string s)
        {
            if (string.IsNullOrEmpty(s)) return s; string b; if (buyukOnb.TryGetValue(s, out b)) return b;
            if (buyukOnb.Count > 64) buyukOnb.Clear();   // shortcut: kaba sınır, rakip adı/başlık çeşidi küçük; büyürse LRU
            b = UiKok.Buyuk(s); buyukOnb[s] = b; return b;
        }
        // Ana düğme büyük harfle, içindeki kişi adı olduğu gibi: "RÖVANŞ · Mika".
        string BuyukAd(string t, string ad)
        {
            int i = string.IsNullOrEmpty(t) || string.IsNullOrEmpty(ad) ? -1 : t.LastIndexOf("· " + ad, System.StringComparison.Ordinal); if (i >= 0) i += 2;
            return i < 0 ? BuyukO(t) : BuyukO(t.Substring(0, i)) + ad + BuyukO(t.Substring(i + ad.Length));
        }
        string ctaGir, ctaAltGir, ctaCik;
        string SonucCta(GameRoot R)
        {
            if (!ReferenceEquals(R.bittiDugme, ctaGir) || !ReferenceEquals(R.bittiDugmeAlt, ctaAltGir) || ctaCik == null)
            { ctaGir = R.bittiDugme; ctaAltGir = R.bittiDugmeAlt; ctaCik = BuyukAd(CtaBaslik(ctaGir, ctaAltGir), R.match != null && R.match.stil != null ? R.match.RakipAd(false) : null); }
            return ctaCik;
        }
        // 2026-11-23 inceleme (fikir 22:06 #2): son sayıdaki servis/ralli dokunuşu açılan kartın "Sıradaki maç"ına ya da ödüllü
        // reklamına düşüp ödül anını atlatıyordu. Kart açıldıktan sonra .35 sn (başlık yaylanması kadar) düğmeler çizilir ama
        // tıklanmaz; o sürede başlayan basış yutulur (MouseDown Use: düğme sıcak denetimi almaz, sonraki bırakış tık sayılmaz).
        bool OverKilitli(Rect r)
        {
            if (SahneSuruyor && (OnemliAn || Time.unscaledTime - overT0 < KIL_T)) return true;   // düğmeler yerine oturana dek, seviye/lig atlandıysa sahne bitene dek basılmaz (dokunuş sahneyi atlatır)
            if (!overAcik || Time.unscaledTime - overT0 >= .35f) return false;
            var e = Event.current; if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) e.Use(); return true;
        }
        // 2026-11-23 inceleme (fikir 22:06 #3, §6.2 tek davranış): IMGUI düğmeleri de menü gibi ses + titreşim verir; çağıranlardaki
        // tekil Hap'ler kalktı (çift titreşim olmasın). Birincil düğme menüdeki gibi "bas" sesi.
        public static System.Func<Rect, bool> DenBas;   // yalnız ekran turu (EkranTuruTekTik): çizilen düğmeye basılmış say
        bool IgTik(Rect r, string ses, string ad = null)
        {
            if (okuBas != null && OkuBasildi(ad)) { DugmeSes(ses); return true; }
            if (OverKilitli(r)) return false;
            bool b = GUI.Button(r, GUIContent.none, GUIStyle.none) || DenBas != null && Event.current.type == EventType.Repaint && DenBas(r); if (b) DugmeSes(ses); return b;
        }
        // Büyük düğmede yazı dışı yatay pay: sol 24 + ok dairesi 52 + sağ 24, çapraz çizgi varsa +22.
        static float CtaPay(float s) { return (100 + (Ikonlar.CtaCizgi != null ? 22 : 0)) * s; }
        bool BuyukDugme(Rect r, string t, string alt, float s, float al, float dol = -1)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            var m = GUI.matrix; if (bas && !Ayar.reduce) GUIUtility.ScaleAroundPivot(new Vector2(.96f, .96f), r.center);
            CtaZemin(r, s, al, dol); Oku(r, t, true, alt);
            // 2026-12-24: yazı alanı ok dairesinde bitiyordu ama çapraz çizgiler dairenin 20 birim solundan başlıyor; 320'de büyük yazıda
            // "MAÇA DEVAM ET"in son harfi çizginin altına giriyordu (§2 yazı üst üste binmez). Alan çizgilerin solunda biter (CtaPay).
            float ci = 52 * s, yw = r.width - CtaPay(s); var cst = SigdirSar(aCta, t, yw); float th = cst.CalcHeight(Ic(t), yw), ah = string.IsNullOrEmpty(alt) ? 0 : aCtaAlt.CalcHeight(Ic(alt), r.width), ty = r.y + (r.height - th - ah) / 2;
            Yaz(new Rect(r.x + 24 * s, ty, yw, th), t, cst, A_CTA_MUREKKEP, al);
            if (ah > 0) Yaz(new Rect(r.x + 24 * s, ty + th, yw, ah), alt, Sigdir(aCtaAlt, alt, r.width - 48 * s), A_CTA_MUREKKEP, al);   // yön C: tam opak (Lc ≥ 60)
            // 2026-12-22 Konsept 03 (menünün birincil düğmesiyle aynı): mürekkep disk + sarı ok yerine iki çapraz çizgi ve mürekkep ok.
            var cr = new Rect(r.xMax - 24 * s - ci, r.y + (r.height - ci) / 2, ci, ci);
            if (Ikonlar.CtaCizgi != null) Tex(new Rect(cr.x - 20 * s, r.y + (r.height - 44 * s) / 2, 22 * s, 44 * s), Ikonlar.CtaCizgi, new Color(.78f, .5f, .02f, .28f * al));
            Tex(new Rect(cr.x + ci * .2f, cr.y + ci * .2f, ci * .6f, ci * .6f), Ikonlar.Ok ?? Ikonlar.Ileri, new Color(A_CTA_MUREKKEP.r, A_CTA_MUREKKEP.g, A_CTA_MUREKKEP.b, al));
            GUI.matrix = m;
            bool b = IgTik(r, "bas", t); if (b) Olcum.Dugme(L.Kaynak(t), null); return b;
        }
        // Ödüllü reklam düğmesi bu kartta var mı (tek yuva kuralı: başka ikincil varsa yok). baska: kartın diğer ikincilleri.
        bool RekVar(GameRoot R, OdulSonuc od, int baska) { return (od != null || R.mod == Mod.Online) && R.mod != Mod.Dril && R.ReklamUygun(baska > 0 && !R.ReklamOncelikli); }
        // Teklif yalnız kendi satırında çıkabiliyor mu: başka ikincil düğme var, tek yuva kuralında teklif çıkmıyor, tek başına çıkardı.
        bool RekSatirIster(GameRoot R, OdulSonuc od) { int dig = DigerIkincil(R, od); return dig > 0 && !RekVar(R, od, dig) && RekVar(R, od, 0); }
        int DigerIkincil(GameRoot R, OdulSonuc od)
        {
            return (R.ustaDavet ? 1 : 0) + (R.hareketOneri ? 1 : 0) + (od != null && R.yukseltHazir ? 1 : 0) + (od != null && R.hedefHazir && R.hedef.gecerli ? 1 : 0)
                + (R.bittiIlk ? 1 : 0) + (R.bittiDril != null && Dril.Bul(R.bittiDril) != null ? 1 : 0) + (R.mod == Mod.Dril ? 1 : 0);
        }
        // Alt bloğun yüksekliği (büyük düğme + ikincil + bağlantı satırı): isteğe bağlı satırlar çizilmeden önce yer var mı diye.
        float AltBlokH(GameRoot R, OdulSonuc od, bool ayr, float w, float s)
        {
            float bh = Mathf.Max(BH, 50 * s), gap = 8 * s; bool yuk = od != null && R.yukseltHazir, hdz = od != null && R.hedefHazir && R.hedef.gecerli;
            int nTum = (yuk ? 1 : 0) + (hdz ? 1 : 0) + (R.bittiIlk ? 1 : 0) + (R.bittiDril != null && Dril.Bul(R.bittiDril) != null ? 1 : 0) + (R.mod == Mod.Dril ? 1 : 0);
            int dig = DigerIkincil(R, od); bool rk = RekVar(R, od, dig), rk2 = false;   // normal teklif yalnız diğerleri yokken çıkar (nTum 0 → 1); finalde yuvaya eklenir
            if (!rk && !ayr && nTum > 0 && RekVar(R, od, 0)) { rk = true; rk2 = true; }   // 2026-12-24: kendi satırı (Over'daki sığma koşulu orada; burada üst sınır)
            if (rk) nTum++;
            int nIk = ayr ? nTum : Mathf.Min(rk2 ? 2 : 1, nTum);
            string ct = SonucCta(R); float cth = SigdirSar(aCta, ct, w - CtaPay(s)).CalcHeight(Ic(ct), w - CtaPay(s)), cah = string.IsNullOrEmpty(R.bittiDugmeAlt) ? 0 : aCtaAlt.CalcHeight(Ic(R.bittiDugmeAlt), w);
            return Mathf.Max(80 * s, cth + cah + 22 * s) + 12 * s + nIk * (bh + gap) + bh + 6 * s;
        }
        // Ayrıntılar · Ana menü (2026-11-07 stüdyo AD6): hayalet düğme, saydam zemin + ince çerçeve + krem kalın yazı. Önceki
        // (2026-11-01) altı çizili soluk yazı web bağlantısı kalıbıydı ve 44 pt'lik dokunma alanı görsel olarak belli değildi.
        bool Baglanti(Rect r, string t, float al)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            var m = GUI.matrix; if (bas && !Ayar.reduce) GUIUtility.ScaleAroundPivot(new Vector2(.98f, .98f), r.center);
            KutuCiz(r, aHayalet, al); if (bas) Fill(r, new Color(1, 1, 1, .06f));
            Yaz(new Rect(r.x + 8, r.y, r.width - 16, r.height), t, Sigdir(aDug, t, r.width - 16), A_YAZI, al);
            Oku(r, t, true); GUI.matrix = m; bool b = IgTik(r, "pop", t); if (b) Olcum.Dugme(L.Kaynak(t), null); return b;
        }
        // 2026-12-14: final/online maç sonu kendiliğinden açılan reklamın giriş ekranı (OtoRekCiz, 2026-11-27) kaldırıldı; aynı yerlerde
        // artık kartın isteğe bağlı teklifi var (RekVar, Core/OdulluReklam.Yer).
        // İkincil düğme (a-res2): lacivert yuvarlak kutu, kalın yazı; ≥ 44 pt (BH) ve ≥ 50 tasarım pikseli.
        // 2026-12-19 Stadyum Pop (menü .dugme): mürekkep konturlu, altı kalın; basılı bir ton koyu (--cam3) + %98 (azaltta ölçek yok).
        // Yazı kalın kenarın üstündeki yüzeyde ortalı (alt kalınlık kadar yukarı). secili: menünün seçili çipi (sarı + mürekkep + ✓, "sec" sesi).
        bool ADugme(Rect r, string t, float al, bool secili = false)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            var m = GUI.matrix; if (bas && !Ayar.reduce) GUIUtility.ScaleAroundPivot(new Vector2(.98f, .98f), r.center);
            KutuCiz(r, secili ? aSecS : bas ? aKutuBasS : aDugS, al);
            float yuk = aAltPay; var yr = new Rect(r.x + 8, r.y, r.width - 16, r.height - yuk);
            if (secili) { var c = A_CTA_MUREKKEP; c.a = al; SimgeliYaz(yr, t, Sigdir(aDug, t, r.width - 16 - aDug.fontSize * 1.2f), c, Ikonlar.Tik); }
            else Yaz(yr, t, Sigdir(aDug, t, r.width - 16), A_YAZI, al);
            Oku(r, t.Length > 0 ? t : L.T("Kapat"), true); GUI.matrix = m; bool b = IgTik(r, secili ? "sec" : "pop", t.Length > 0 ? t : L.T("Kapat")); if (b) Olcum.Dugme(L.Kaynak(t), null); return b;
        }
        // Anahtarlı satır (2026-12-19, duraklat Ses/Müzik): solda ad, sağda menünün anahtarı (51 × 31 pt ray, 27 pt top; açık: sarı ray,
        // top sağda, üstünde mürekkep ✓; kapalı: %18 beyaz ray, top solda). Satırın tamamı dokunulabilir (≥ 44 pt). Top .18 sn ease-out
        // kayar (menü USS geçişiyle aynı); hareketi azaltta anında. Sesi "sec" (çip/aç-kapa), titreşim tick (IgTik).
        readonly Dictionary<string, float> anahtarFaz = new Dictionary<string, float>();
        bool AnahtarDugme(Rect r, string ad, bool acik, float s, float al)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            KutuCiz(r, bas ? aKutuBasS : aDugS, al);
            float rw = 51 * s, rh = 31 * s, tp = 27 * s, yuk = aAltPay, rxx = r.xMax - 12 * s - rw, ryy = r.y + (r.height - yuk - rh) / 2;
            float f; if (!anahtarFaz.TryGetValue(ad, out f)) f = acik ? 1 : 0;
            if (Event.current.type == EventType.Repaint) { f = Ayar.reduce ? (acik ? 1 : 0) : Mathf.MoveTowards(f, acik ? 1 : 0, Time.unscaledDeltaTime / .18f); anahtarFaz[ad] = f; }
            float e = 1 - (1 - f) * (1 - f);
            var rayR = new Rect(rxx, ryy, rw, rh); var rc = Color.Lerp(new Color(1, 1, 1, .18f), A_TURUNCU, e); rc.a *= al; Boya(rayR, aRayS, rc);
            var topR = new Rect(rxx + 2 * s + (rw - tp - 4 * s) * e, ryy + 2 * s, tp, tp); Tex(topR, disk, new Color(1, 1, 1, al));
            if (acik) { float ik = 14 * s; Tex(new Rect(topR.center.x - ik / 2, topR.center.y - ik / 2, ik, ik), Ikonlar.Tik, new Color(A_CTA_MUREKKEP.r, A_CTA_MUREKKEP.g, A_CTA_MUREKKEP.b, al * e)); }
            var ar = new Rect(r.x + 14 * s, r.y, rxx - r.x - 22 * s, r.height - yuk); var st = Sigdir(aSol, ad, ar.width); Yaz(ar, ad, st, A_YAZI, al);
            bool b = IgTik(r, "sec"); if (b) Olcum.Dugme(L.Kaynak(ad), null); return b;
        }

        // ---- smaç perdesi (HTML perde): 5 halka × 24 dilim, komşu halkalar ters yönde 1,2 rad/sn döner. Kapanış: disk
        // 120 ms gecikmeyle 330 ms'de büyür (kübik ease-out), bu sırada top hız çizgileriyle sol alttan sağ üste 280 ms'de
        // uçar; maç örtünün altında kurulur; açılış 350 ms'de küçülür (ease-in-out). Hareketi azalt: yalnız solma.
        // 2026-10-29 (yasin: "Splash ve oyuna geçiş animasyonunu bozmuşsun, html zamanlarındaki o gif gibi olmalı"): 27 Eki'deki
        // perde v2 (yön C: koyu zemin, diyagonal bant, küçük güneş diski, BIRDIE SMASH yazısı, inen top) geri alındı; perde ve
        // açılış yeniden HTML perde() ile kare kare aynı. Yön C kararı menü renkleri içindi, perdeyi değiştirmek istenmemişti.
        // Geçiş: disk R = köşegen × .55, 120 ms gecikmeyle 330 ms'de 0 → 1 büyür (kübik ease-out); aynı anda tüy top hız
        // çizgileriyle (−.1W, .85H) → (1.1W, .12H) 280 ms'de uçar (mantar önde, ease-out). Kapalıyken halkalar döner; ses/sahne
        // hazır değilse .6 sn sonra ortada dönen top + "Hazırlanıyor…". Açılma 350 ms küçülme (ease-in-out).
        // Açılış (soğuk açılış): kapalı diskle başlar (iOS açılış rengi = dış halka, CiBuild; 2026-11-23 #a3234b → #2659BE), en az .6 sn, sonra aynı küçülme.
        // Hareketi azalt: ölçek/dönme/uçuş yok, 200 ms belirme ve 250 ms solma. Top HTML'deki çizilmiş tüy top (Yukleyici.serit, 2026-10-30).
        bool perdeAcilis, kaynakVar; int acilisIyi; float acilisBek, perdeSabit = -1; Vector2 perdeKaynak;
        float acilisSpin, acilisT0 = -1, acilisAcT = -1, acilisSonT = -1;   // ekran turu: gerçek açılışın süreleri (sn)
        public string AcilisTani { get { return acilisT0 < 0 ? "yok" : "kapalı " + (acilisAcT < 0 ? "?" : (acilisAcT - acilisT0).ToString("F2")) + " sn · toplam " + (acilisSonT < 0 ? "?" : (acilisSonT - acilisT0).ToString("F2")) + " sn (hedef: yerel perdeden ≥ 1,52 spin + yerleşme, sonra .35; ses geç hazırsa hazır + .35)"; } }
        static float EaseOut3(float x) { return 1 - Mathf.Pow(1 - Mathf.Clamp01(x), 3); }
        static float EaseInOut3(float x) { x = Mathf.Clamp01(x); return x < .5f ? 4 * x * x * x : 1 - Mathf.Pow(-2 * x + 2, 3) / 2; }
        // diskin ölçeği (0..1) ve opaklığı bu karede
        void DiskOlcek(out float sc, out float al)
        {
            sc = 1; al = 1; bool rm = Ayar.reduce;
            if (perdeEvre == 1) { if (rm) al = Mathf.Clamp01(perdeT / .2f); else sc = EaseOut3((perdeT - .12f) / .33f); }
            else if (perdeEvre == 3) { if (rm) al = 1 - Mathf.Clamp01(perdeT / .25f); else sc = 1 - EaseInOut3(perdeT / .35f); }
        }
        const float UCUS_SN = .28f;
        // Açılış spini (BirdieAcilis.mm'deki BS_* sabitleriyle birebir aynı tutulmalı): ilk kare tutma, spin süresi, ilk boy,
        // eksen fazı eki (C0) ve ilk karenin toplam fazı (18 + 1/32 şerit periyodu = kare 0'ın ortası; C0 = FAZ0 − 2,4 × TUT).
        const float ACILIS_TUT = .12f, ACILIS_SPIN = 1.15f, ACILIS_K0 = .55f, ACILIS_FAZ0 = 18.03125f * Mathf.PI * 2 / 16, ACILIS_C0 = ACILIS_FAZ0 - 2.4f * ACILIS_TUT;
        // Açılış en az spin + .25 sn yerleşme sürer (yerel perdenin açıldığı andan); yükleme bu sırada biter. Önceden en az .6 sn
        // Unity perdesinin başladığı andan sayılıyordu: motor açılışı zaten yerel perdede geçtiği için açılışı boşuna uzatıyordu.
        const float ACILIS_EN_AZ = ACILIS_TUT + ACILIS_SPIN + .25f;
        static Vector2 UcusA { get { return new Vector2(-Screen.width * .1f, Screen.height * .85f); } }
        static Vector2 UcusB { get { return new Vector2(Screen.width * 1.1f, Screen.height * .12f); } }

        // Uçan / bekleyen topun bu karedeki yeri (IMGUI pikseli), boyu, ekrandaki yönü (derece, y yukarı; mantar bu yöne bakar),
        // eksen dönüşü (rad/sn) ve opaklığı. serbest: Yukleyici kendi bekleme dönüşünü yapar (poz yazılmaz).
        bool TopDurum(out Vector2 p, out float boy, out float aci, out float donus, out float al, out bool serbest)
        {
            p = Vector2.zero; boy = 0; aci = 0; donus = 0; al = 1; serbest = false; float W_ = Screen.width, H_ = Screen.height;
            if (perdeEvre == 0) return false;
            // 2026-10-30 (yasin: "Açılış perdesi içerisindeki top kendi ekseni etrafında dönerek ve tam durması lazım"): açılışta
            // top kapalı disk boyunca ortada durur ve kendi ekseninde döner (yer değiştirmez, sallanmaz); açılırken diskle birlikte
            // küçülür. Geçişte (maça giriş) eskisi gibi yalnız bekleme uzarsa görünür. Boy tam piksel: RT kesirli dikdörtgene
            // çizilince kenarları bulanıklaşıyordu.
            bool acilisTop = perdeAcilis && (perdeEvre == 2 || perdeEvre == 3);
            if (perdeBek || acilisTop)
            {
                float s = 1;
                if (perdeEvre == 3) { float sc, a; DiskOlcek(out sc, out a); if (Ayar.reduce) al = a; else s = sc; }
                p = new Vector2(Mathf.Round(W_ / 2), Mathf.Round(H_ / 2 - Mathf.Min(W_, H_) * .026f)); float k = 1; aci = 44f;
                // 2026-11-11 (yasin, açılış prototipi: "spin atışı ile devam etmeli"): top yerinden oynamaz; ilk 1,15 sn'de iki tam
                // tur atıp bekleme yönünde (44°) durur, küçükten hafif taşarak büyür, eksen dönüşü hızlı başlayıp yavaşlar.
                // Hareketi azalt açıkken yok. aci/donus serbest dalda ekrandaki yön ve faz ekidir (TopCiz).
                // 2026-11-14 (yasin: "top sadece kendi etrafında değil spin de atacaktı, ana sayfaya geçerken spin atıyor sadece"):
                // spin, yerel açılış perdesinin (BirdieAcilis.mm) arkasında oynuyordu; yerel perde kapalı evre boyunca üstte
                // kaldığı için görünmüyor, yalnız yükleme kısaysa açılırken görünüyordu. Artık spin uygulamanın açıldığı anda yerel
                // perdede başlar (aynı eğriler Core Animation anahtar kareleriyle) ve zaman tek: acilisSpin = yerel perdenin
                // süresi (PerdeTick). Sistem açılış ekranı (CiBuild, Editor/acilis_top.png) spinin ilk karesidir: top .55 boyda,
                // 44°, şerit karesi 0; ilk ACILIS_TUT sn bu kare durur (pencerenin görünmesi bir iki kare sürebilir, spin
                // görünmeden başlamasın). Faz eki ACILIS_FAZ0'a göre yazılır: ilk karede toplam faz şerit karesi 0'ın ortası.
                // Hareketi azalt: spin yok, top açılış boyunda (.55) ve aynı karede durur (sistem ekranıyla aynı, sıçrama yok).
                if (acilisTop)
                {
                    float ta = (perdeSabit >= 0 ? (perdeEvre == 2 ? perdeT : 9) : acilisSpin) - ACILIS_TUT;
                    float faz = root.yukleyici != null ? root.yukleyici.Faz : 0;
                    if (Ayar.reduce) { k = ACILIS_K0; donus = ACILIS_FAZ0 - faz; }
                    else if (ta < 0) { aci = 44f - 720f; k = ACILIS_K0; donus = ACILIS_FAZ0 - faz; }
                    else if (ta < ACILIS_SPIN)
                    {
                        float uu = EaseOut3(ta / ACILIS_SPIN), x = Mathf.Clamp01(ta / .7f) - 1; const float C = 1.9f;
                        aci = 44f - 720f * (1 - uu); donus = ACILIS_C0 * (1 - uu); k = ACILIS_K0 + (1 - ACILIS_K0) * (1 + (C + 1) * x * x * x + C * x * x);
                    }
                }
                boy = Mathf.Round(Mathf.Min(W_, H_) * .3f * s * k); serbest = true; return boy > 2 && al > 0;
            }
            if (perdeAcilis || perdeEvre != 1 || Ayar.reduce) return false;
            float t = perdeT / UCUS_SN; if (t >= 1) return false;
            p = Vector2.Lerp(UcusA, UcusB, EaseOut3(t)); var d = UcusB - UcusA;
            aci = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg; boy = W_ * .3f; return true;
        }
        // Update'te: Yukleyici kamerası yalnız top görünürken çizer; poz her kare yazılır (yazılmazsa kendi dönüşüne döner).
        void TopPozYaz()
        {
            var y = root.yukleyici; if (y == null) return;
            Vector2 p; float boy, aci, donus, al; bool serbest; bool gor = TopDurum(out p, out boy, out aci, out donus, out al, out serbest);
            y.Goster(gor); if (gor && !serbest) y.Poz(aci, donus);
        }

        void PerdeCiz()
        {
            if (perdeEvre == 0) return; if (perdeTex == null) PerdeDoku();
            if (Event.current.type == EventType.Repaint) { acilisIyi = Time.unscaledDeltaTime < .025f ? acilisIyi + 1 : 0; }
            blocks.Add(new Rect(0, 0, W, H));
            float sc, al; DiskOlcek(out sc, out al);
            if (sc > .001f && al > .001f)
            {
                float R = Mathf.Sqrt(W * W + H * H) * .55f * sc, rr = R * .62f; var c = new Vector2(W / 2, H / 2); var m = GUI.matrix;
                for (int i = 0; i < 5; i++)
                {
                    float r = i == 0 ? R : PERDE_F[i][0] * rr; float ang = Ayar.reduce ? 0 : perdeAci * Mathf.Rad2Deg * (i % 2 == 1 ? -1 : 1);
                    GUIUtility.RotateAroundPivot(ang, c); Tex(new Rect(c.x - r, c.y - r, 2 * r, 2 * r), perdeTex[i], new Color(1, 1, 1, al)); GUI.matrix = m;
                }
            }
            TopCiz(); AdCiz();
            if (perdeBek && root.yukleyici != null)
            {   // HTML perdeBekle: ortada dönen tüy top, altında "Hazırlanıyor…" (VoiceOver'a duyurma IMGUI'de yok, bilinen eksik)
                Vector2 p; float boy, aci, donus, a_; bool serbest; TopDurum(out p, out boy, out aci, out donus, out a_, out serbest);
                string t = L.T("Hazırlanıyor…"); var ps = Stil(small, -1, FontStyle.Bold); var sz = ps.CalcSize(Ic(t));
                var pr = new Rect(W / 2 - sz.x / 2 - 14 * u, H / 2 + boy * .85f, sz.x + 28 * u, sz.y + 10 * u); Fill(pr, new Color(27 / 255f, 35 / 255f, 64 / 255f, .88f)); GUI.Label(pr, t, ps);
            }
        }
        // Açılışta oyun adı (2026-11-19, yasin: "splash gifinde Birdie Smash ismi gözüküp kaybolmalı mı? oyun adını vurgulamak
        // adına"): menüdeki marka adıyla aynı yazı, topun altında (tool/acilis_ad_uret.py; tasarım kararları orada).
        // Yalnız soğuk açılışta: maça geçiş perdesi kısa ve her maçta tekrar eder, orada ad gürültü olur.
        // Giriş "smaç vuruşu" (aynı gün, yasin dört seçenekli önizlemeden seçti, artifact 2yZ3UnsEj6JGdGjwFaFxFR): önce "Birdie"
        // AD_B_GIR'de AD_B_SURE sn'de soldan kayarak belirir; top spinini bitirip durduğu anda (AD_VURUS = ACILIS_TUT +
        // ACILIS_SPIN) "Smash" AD_S_K kadar büyükten AD_S_SURE sn'de kendi merkezine (AD_SMASH_M) çarpar gibi oturur, uçuş yayı
        // onunla belirir ve kısa bir "hit" titreşimi gelir. Top ile adın aynı anda "durması" vuruş hissini verir.
        // Üç katman BirdieAcilis.mm ile aynı dosya, yer ve eğri (devir görünmez). Perde açılırken ilk .2 sn'de söner, menüye ad
        // taşımaz. Jenerik parıltı/ışık süpürmesi bilerek yok (arayuz_tasarim_dili §10). Hareketi azalt: baştan görünür,
        // kayma/darbe yok. Dokular açılış bitince silinir (bir daha gerekmez).
        const float AD_GEN = .56f, AD_Y = .24f, AD_B_GIR = .45f, AD_B_SURE = .4f, AD_B_KAY = .08f, AD_S_SURE = .2f, AD_S_K = .35f;
        const float AD_VURUS = ACILIS_TUT + ACILIS_SPIN;
        static readonly Vector2 AD_SMASH_M = new Vector2(.733f, .319f);   // betiğin yazdığı "Smash" merkezi (katmana oranla)
        static readonly string[] AD_KATMAN = { "birdie", "smash", "yay" };
        Texture2D[] adTex; bool adYok, adVurdu;
        void AdCiz()
        {
            if (!perdeAcilis || (perdeEvre != 2 && perdeEvre != 3)) return;
            if (adTex == null && !adYok) { adTex = AdDoku(); adYok = adTex == null; }
            if (adTex == null) return;
            float ts = perdeSabit >= 0 ? (perdeEvre == 2 ? perdeT : 9) : acilisSpin, son = perdeEvre == 3 ? 1 - Mathf.Clamp01(perdeT / .2f) : 1;
            if (son <= 0) return;
            float m = Mathf.Min(W, H), w = Mathf.Round(m * AD_GEN), h = Mathf.Round(w * adTex[0].height / adTex[0].width);
            var r = new Rect(Mathf.Round(W / 2 - w / 2), Mathf.Round(H / 2 + m * AD_Y - h / 2), w, h);
            bool rm = Ayar.reduce;
            float pb = rm ? 1 : EaseOut3((ts - AD_B_GIR) / AD_B_SURE), ps = rm ? 1 : (ts - AD_VURUS) / AD_S_SURE;
            Tex(new Rect(r.x - w * AD_B_KAY * (1 - pb), r.y, w, h), adTex[0], new Color(1, 1, 1, pb * son));
            if (ps <= 0) return;
            float k = 1 + AD_S_K * (1 - EaseOut3(ps)), mx = r.x + w * AD_SMASH_M.x, my = r.y + h * AD_SMASH_M.y;
            Tex(new Rect(r.x, r.y, w, h), adTex[2], new Color(1, 1, 1, Mathf.Clamp01(ps * 2) * son));
            Tex(new Rect(mx - (mx - r.x) * k, my - (my - r.y) * k, w * k, h * k), adTex[1], new Color(1, 1, 1, Mathf.Clamp01(ps * 3) * son));
        }
        static Texture2D[] AdDoku()
        {
            var d = new Texture2D[AD_KATMAN.Length];
            try
            {
                for (int i = 0; i < d.Length; i++)
                {
                    var b = System.IO.File.ReadAllBytes(System.IO.Path.Combine(Application.streamingAssetsPath, "acilis_ad_" + AD_KATMAN[i] + ".png"));
                    var t = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                    if (!t.LoadImage(b, true)) { Destroy(t); throw new System.Exception("png"); }
                    t.filterMode = FilterMode.Trilinear; t.wrapMode = TextureWrapMode.Clamp; d[i] = t;
                }
                return d;
            }
            catch (System.Exception) { foreach (var t in d) if (t != null) Destroy(t); return null; }   // katman eksikse ad yok, açılış eskisi gibi
        }
        // adYok burada kurulmaz: ekran turu açılış karelerini (PerdeKare) gerçek açılıştan sonra dondurur, dokular yeniden
        // yüklenmeli. Oyunda açılış perdesi bir daha gelmediği için yeniden yükleme olmaz.
        void AdBirak() { if (adTex != null) foreach (var t in adTex) Destroy(t); adTex = null; }
        void TopCiz()
        {
            var y = root.yukleyici; if (y == null || (y.rt == null && y.serit == null)) return;
            Vector2 p; float boy, aci, donus, al; bool serbest; if (!TopDurum(out p, out boy, out aci, out donus, out al, out serbest) || al <= 0) return;
            if (!serbest)
            {   // HTML ucan: topun arkasında 6 beyaz hız çizgisi (L = W/2), uçuş yönünde
                float Lw = W * .5f, an = -aci * Mathf.Deg2Rad; var dir = new Vector2(Mathf.Cos(an), Mathf.Sin(an)); var nrm = new Vector2(-dir.y, dir.x);
                for (int i = 0; i < 6; i++)
                {
                    float off = (i - 2.5f) * Lw * .09f, l = Lw * (.5f + .5f * ((i * 37) % 11) / 11f); var a = p - dir * Lw * .25f + nrm * off;
                    Cizgi(a, a - dir * l, Mathf.Max(1.5f, Lw * .018f), new Color(1, 1, 1, .8f));
                }
            }
            var o = GUI.color; GUI.color = new Color(1, 1, 1, al);
            if (y.serit != null) SeritCiz(y, p, boy * SERIT_BOY, serbest ? aci : -aci, y.Faz + (serbest ? donus : 0));
            else GUI.DrawTexture(new Rect(p.x - boy / 2, p.y - boy / 2, boy, boy), y.rt);
            GUI.color = o;
        }
        // HTML tuyCiz ile aynı kare: 300×299 kare, mantar (39,36)'da, karede mantarın yönü −135° (sol üst). yon: ekrandaki yön
        // (derece, y aşağı, saat yönü +; bekleme 44° = mantar sağ altta, HTML TS_LOGO). Kare indeksi eksen fazından: 16 tüy
        // olduğu için 22,5°'de tekrar eder, 16 kare o aralığı böler. Top ortalanır: mantar, merkezden yön boyunca topun yarı
        // boyu (.56 kare; mantar (39,36) → etek ucu ~(280,270)) ileride. HTML'deki +.2 boy kayması yok (yasin: "top ortada").
        const float SERIT_BOY = 1f;   // çizilmiş top karenin ~%90'ı: RT dönemindeki topla aynı görünen boy (r61 karesi ~115 px / 390)
        void SeritCiz(Yukleyici y, Vector2 p, float k, float yon, float faz)
        {
            const float AXP = Mathf.PI * 2 / 16; int fi = Mathf.FloorToInt(Mathf.Repeat(faz, AXP) / AXP * 16) % 16;
            float s = k / 300f, r = yon * Mathf.Deg2Rad; var cork = p + new Vector2(Mathf.Cos(r), Mathf.Sin(r)) * .56f * k;
            var m = GUI.matrix; GUIUtility.RotateAroundPivot(yon + 135f, cork);
            var uv = new Rect((fi % 4) * .25f, 1 - (fi / 4 + 1) * .25f, .25f, .25f);
            GUI.DrawTextureWithTexCoords(new Rect(cork.x - 39 * s, cork.y - 36 * s, 300 * s, 299 * s), y.serit, uv, true);
            GUI.matrix = m;
        }
        // Halka dokuları. 2026-10-29: 512² ve kenar yumuşatmalı (HTML tuvali keskin çiziyordu; 256² ikili maske tam ekran
        // diskte basamaklı kenar ve dilim sınırı veriyordu, r58 karesi). Kenar ve dilim sınırı piksel uzaklığıyla harmanlanır.
        void PerdeDoku()
        {
            perdeTex = new Texture2D[5]; const int N = 24, n = 512; float sec = Mathf.PI * 2 / N, yar = n / 2f;
            for (int i = 0; i < 5; i++)
            {
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; Color c1 = Kit.Hex(PERDE_C[i, 0]), c2 = Kit.Hex(PERDE_C[i, 1]); var px = new Color32[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                    {
                        float dx = (x + .5f) / n * 2 - 1, dy = (y + .5f) / n * 2 - 1, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx); if (a < 0) a += Mathf.PI * 2;
                        float kenar;   // kenara içeriden uzaklık (piksel)
                        if (i == 0) kenar = (1 - r) * yar;
                        else { float lok = Mathf.Repeat(a - Mathf.PI / N, sec) - sec / 2; kenar = (Mathf.Cos(sec / 2) - r * Mathf.Cos(lok)) * yar; }   // iç halkalar 24-gen
                        float al = Mathf.Clamp01(kenar + .5f); if (al <= 0) { px[y * n + x] = new Color32(0, 0, 0, 0); continue; }
                        float f = a / sec; int dil = Mathf.FloorToInt(f); float sinir = Mathf.Min(f - dil, dil + 1 - f) * sec * r * yar;   // dilim sınırına uzaklık (piksel)
                        Color bu = dil % 2 == 0 ? c2 : c1, kom = dil % 2 == 0 ? c1 : c2; var c = Color.Lerp(kom, bu, Mathf.Clamp01(sinir + .5f)); c.a = al;
                        px[y * n + x] = c;
                    }
                t.SetPixels32(px); t.Apply(false, true); perdeTex[i] = t;   // CPU kopyası bırakılır: 5 × 1 MB, yalnız GPU'da
            }
        }
        // ---- ekran turu (EkranTuru): perdenin bir anını dondur (zaman, evre, açılış mı, hareketi azalt dışarıdan), sonra bırak.
        public void PerdeKare(bool acilis, int evre, float t, bool bek = false)
        {
            perdeAcilis = acilis; perdeEvre = evre; perdeT = t; perdeSabit = t; perdeIs = null; perdeAtla = false; perdeBek = bek;
            acilisBek = 0; perdeAci = t * 1.2f; TopPozYaz();
        }
        public void PerdeBirak() { perdeSabit = -1; perdeEvre = 0; perdeBek = false; kaynakVar = false; TopPozYaz(); }
        public string PerdeTani
        {
            get
            {
                Vector2 p; float boy, aci, donus, al; bool serbest; bool g = TopDurum(out p, out boy, out aci, out donus, out al, out serbest);
                return "evre " + perdeEvre + (perdeAcilis ? " açılış" : " geçiş") + " t " + perdeT.ToString("F2") + " ortü " + PerdeOrtu.ToString("F2") + " kayma " + PerdeKayma.ToString("F2")
                    + " · top " + (g ? "(" + Mathf.RoundToInt(p.x) + "," + Mathf.RoundToInt(p.y) + ") boy " + Mathf.RoundToInt(boy) + " açı " + Mathf.RoundToInt(aci) + " dönüş " + donus.ToString("F1") + " op " + al.ToString("F2") + (serbest ? " serbest" : "") : "yok")
                    + " · kaynak " + (kaynakVar ? "(" + Mathf.RoundToInt(perdeKaynak.x) + "," + Mathf.RoundToInt(perdeKaynak.y) + ")" : "yok") + " · bekle " + perdeBek + " · azalt " + Ayar.reduce;
            }
        }
    }
}
