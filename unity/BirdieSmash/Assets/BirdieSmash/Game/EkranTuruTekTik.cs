// Tek tıklama sesi denetimi (2026-12-23, yasin: "menüde tıklamalar bazen çift ses çıkarıyor"). `ekran/kisa-tektik-*` dalı → `-bskip tektik` (kısa, hızlı),
// `ekran/kisa-tektikb-*` (yeniden kurulum, maç dönüşü), `ekran/kisa-tektikc-*` (uzun, başka paket), `ekran/kisa-tektikm-*` (maç sonu, duraklatma); yan yana koşar, tek turda iş sınırını aşıyor.
// Kural: bir dokunuş, bir menü sesi. Her sayfada basılabilir her öğe açılır, gerçek işaretçi olayıyla (UI Toolkit seçimi, Clickable) basılır ve
// dokunuş başından kalkıştan 0,3 sn sonrasına kadar çalan sesler sayılır (Sfx.Izle); ilk ses düğmenin türü olmalı. Altı geçiş: kısa basış,
// hızlı basış (aynı karede bas-bırak: eylem basış sesinden önce gelir), uzun basış (1 sn), menü üç kez
// yeniden kurulduktan sonra, maçtan dönünce, "Düğme sesi" başka pakette. Ödül sesi pencereden sonra çalarsa ayrı yazılır, çift sayılmaz.
// Çıktı rapor.txt: "tektik <geçiş> <sayfa> | <düğme> | <ses sayısı> | <sesler> | sonra <sesler>" ve geçiş başına bir özet satırı.
// GEÇTİ/GEÇMEDİ son satırdadır: çift, sessiz ya da yanlış türde tek bir düğme bile geçirmez. Yalnız -bsekran ile çalışır.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Şu an görünen (kaydırınca görünecekler dahil) basılabilir öğeler, üstteki katmandan.
        public List<VisualElement> TekTikOge()
        {
            var l = new List<VisualElement>();
            kok.Query<VisualElement>().ForEach(e =>
            {
                if (Basilir(e) != e || e.panel == null || e.layout.width < 2) return;
                for (var p = e; p != null && p != kok; p = p.parent) if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.visibility != Visibility.Visible) return;
                l.Add(e);
            });
            return l;
        }
        public static VisualElement TekTikBul(VisualElement e) { return Basilir(e); }
        public string TekTikTur(VisualElement e) { return UiSesTuru(e); }
        // Önceki basışın açtığı kutlama ve sayfalar bir sonrakini örtmesin.
        public void TekTikTemizle()
        {
            SeviyeAniKapat(); kok.Query<VisualElement>(null, "seviye-ani").ForEach(v => v.RemoveFromHierarchy()); gez.Kok(); rekAcik = false;
        }
    }

    public partial class EkranTuru
    {
        readonly List<string> ttSes = new List<string>(); int ttBasilan, ttCift, ttSessiz, ttUlasmadi, ttYanlis, ttKalkis;
        static string TtAd(VisualElement e)
        {
            string s = ""; e.Query<TextElement>().ForEach(t => { if (s.Length < 40 && !string.IsNullOrEmpty(t.text)) s += (s == "" ? "" : " / ") + t.text; });
            if (s.Length > 48) s = s.Substring(0, 48); return s.Replace('\n', ' ').Replace('|', '/') + " [" + string.Join(".", e.GetClasses()) + "]";
        }
        static void TtGonder(IPanel p, EventType t, Vector2 yer)
        {
            var o = new Event { type = t, mousePosition = yer, button = 0, clickCount = 1 };
            if (t == EventType.MouseDown) using (var e = PointerDownEvent.GetPooled(o)) p.visualTree.SendEvent(e);
            else using (var e = PointerUpEvent.GetPooled(o)) p.visualTree.SendEvent(e);
        }
        static bool TtNokta(VisualElement e, out Vector2 yer)
        {
            var b = e.worldBound; var ek = e.panel.visualTree.worldBound; yer = b.center;
            foreach (var k in new[] { new Vector2(.5f, .5f), new Vector2(.5f, .2f), new Vector2(.2f, .5f), new Vector2(.8f, .5f), new Vector2(.5f, .8f), new Vector2(.1f, .1f) })
            {
                var y = new Vector2(b.x + b.width * k.x, b.y + b.height * k.y); if (!ek.Contains(y)) continue;
                if (UiKok.TekTikBul(e.panel.Pick(y)) == e) { yer = y; return true; }
            }
            return false;
        }
        void TtSifirla()
        {
            if (root.ekran != Ekran.Menu) root.AnaMenu();
            Ayar.gear.eko.tuy = 90000; Ayar.ses = true; Ayar.reduceSecim = false; Ayar.SistemOku(); root.ui.TekTikTemizle();
        }
        IEnumerator TekTikGecis(string gecis, float basili, int paket, Action<string> once)
        {
            var u = root.ui; int b0 = ttBasilan, c0 = ttCift, s0 = ttSessiz, y0 = ttUlasmadi, x0 = ttYanlis;
            var sayfalar = new (string ad, Action ac)[] {
                ("Oyna", () => u.SekmeAc(Sekme.Oyna)), ("Kariyer", () => u.SekmeAc(Sekme.Kariyer)), ("Dolap", () => u.SekmeAc(Sekme.Soyunma)), ("Atolye", () => u.SekmeAc(Sekme.Atolye)), ("Profil", () => u.SekmeAc(Sekme.Profil)),
                ("Ayarlar", u.AyarlarAc), ("Lisans", u.LisansAc), ("Dukkan", u.DukkanAc), ("Hizli", u.HizliMacAc), ("MacKart", () => { u.SekmeAc(Sekme.Kariyer); u.MacKartAc(0); }), ("Gunluk", u.GunlukAc), ("Antrenman", u.AntrenmanAc),
                ("Dril", () => u.DrilKartAc("aldat")), ("Gelisim", u.GelisimAc), ("Seviye", u.SeviyeYoluAc), ("Arkadas", u.ArkadasAc), ("Hareket", u.HareketSecAc), ("Kupa", u.KupaVitrinAc), ("DigerModlar", u.DigerModlarAc),
                ("Defter", u.DefterAc), ("Sonsuz", u.SonsuzAc), ("Raket", () => { u.SekmeAc(Sekme.Atolye); u.YuvaAc("raket"); }), ("OyuncuSec", u.OyuncuSecAc) };
            foreach (var sf in sayfalar)
            {
                var gorulen = new HashSet<string>(); int n = 1;
                for (int i = 0; i < n; i++)
                {
                    if (Time.realtimeSinceStartup > ttSon) { rap.AppendLine("tektik_eksik " + gecis + " " + sf.ad + " · süre bitti, " + i + "/" + n); yield break; }
                    TtSifirla(); Ayar.dugmeSes = paket; if (once != null) once(sf.ad);
                    string hata = null; try { u.SekmeAc(Sekme.Oyna); sf.ac(); } catch (Exception x) { hata = x.Message; }
                    if (hata != null) { rap.AppendLine("tektik_eksik " + gecis + " " + sf.ad + " · açılmadı: " + hata); break; }
                    yield return Bekle(4); yield return new WaitForSecondsRealtime(.3f);   // sayfa kayması bitsin, açılış sesi pencereye girmesin
                    var l = u.TekTikOge(); n = l.Count; if (i >= n) break; var e = l[i];
                    // Alt sekmeler her sayfada aynı beş öğe: yalnız sekme sayfalarında basılır. Aynı ad+sınıf bir sayfada iki kez basılmaz.
                    string ad = TtAd(e); if (e.ClassListContains("sekme") && sf.ad != "Oyna" && sf.ad != "Dolap" && sf.ad != "Ayarlar" || !gorulen.Add(ad)) continue;
                    var sv = e.GetFirstAncestorOfType<ScrollView>(); if (sv != null) { sv.ScrollTo(e); yield return Bekle(3); }
                    Vector2 yer; bool var_ = e.panel != null && TtNokta(e, out yer); if (!var_) { ttUlasmadi++; rap.AppendLine("tektik_ulasilmadi " + gecis + " " + sf.ad + " | " + ad); continue; }
                    TtNokta(e, out yer); var p = e.panel; string bek = u.TekTikTur(e); ttSes.Clear(); ttBasilan++;
                    TtGonder(p, EventType.MouseDown, yer); float t0 = Time.realtimeSinceStartup;
                    if (basili > 0) do yield return null; while (Time.realtimeSinceStartup - t0 < basili);
                    TtGonder(p, EventType.MouseUp, yer); t0 = Time.realtimeSinceStartup;
                    do yield return null; while (Time.realtimeSinceStartup - t0 < .3f);
                    int say = ttSes.Count; string ilk = string.Join("+", ttSes); t0 = Time.realtimeSinceStartup;
                    do yield return null; while (Time.realtimeSinceStartup - t0 < .8f);
                    string sonra = ttSes.Count > say ? string.Join("+", ttSes.GetRange(say, ttSes.Count - say)) : "-";
                    if (say > 1) ttCift++; if (say == 0) ttSessiz++; bool yan = say > 0 && bek != null && ttSes[0] != bek; if (yan) ttYanlis++;
                    rap.AppendLine("tektik " + gecis + " " + sf.ad + " | " + ad + " | " + say + " | " + (ilk == "" ? "-" : ilk) + " | sonra " + sonra + (yan ? " | YANLIŞ, beklenen " + bek : ""));
                }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            rap.AppendLine("tektik_ozet " + gecis + " · basılan " + (ttBasilan - b0) + " · çift ses " + (ttCift - c0) + " · sessiz " + (ttSessiz - s0) + " · yanlış ses " + (ttYanlis - x0) + " · ulaşılamayan " + (ttUlasmadi - y0) + " · t=" + Time.realtimeSinceStartup.ToString("F0"));
        }
        float ttSon;
        IEnumerator TekTikTuru(string kipi)
        {
            ttSon = Time.realtimeSinceStartup + 3300; Sfx.Izle = s => ttSes.Add(s);
            root.ui.KokEleman.RegisterCallback<PointerUpEvent>(e => ttKalkis++, TrickleDown.TrickleDown);
            Ayar.antrenman = true; Ayar.wins = 5; root.AnaMenu(); root.ui.Kirlet(); yield return Bekle(60);
            rap.AppendLine("tektik_bilgi " + Sfx.UiTani + " · " + Screen.width + "x" + Screen.height);
            if (kipi == "tektikm")
            {
                yield return TekTikMacSonu("galibiyet", true, 7, 3); yield return TekTikMacSonu("maglubiyet", true, 3, 7); yield return TekTikMacSonu("hizli", false, 7, 3); yield return TekTikMacSonu("duraklat", false, 0, 0);
            }
            else if (kipi == "tektik") { yield return TekTikGecis("kisa", .08f, 0, null); yield return TekTikGecis("hizli", 0, 0, null); }
            else if (kipi == "tektikc") { yield return TekTikGecis("uzun", 1f, 0, null); yield return TekTikGecis("ahsap", .08f, 1, null); }
            else yield return TekTikIkinci();
            Sfx.Izle = null;
            rap.AppendLine("tektik_sonuc " + (ttCift + ttSessiz + ttYanlis == 0 && ttBasilan > 0 ? "GEÇTİ" : "GEÇMEDİ") + " · basılan " + ttBasilan + " · çift ses " + ttCift + " · sessiz " + ttSessiz + " · yanlış ses " + ttYanlis + " · ulaşılamayan " + ttUlasmadi + " · köke ulaşan kalkış " + ttKalkis);
        }
        // Maç sonu ve duraklatma düğmeleri IMGUI'dir (Hud.IgTik): olay gönderilemez, çizim sırasındaki düğme basılmış sayılır (Hud.DenBas).
        // Ses bastıktan 0,3 sn içinde sayılır; "Ana menü", "Ekipmanı yükselt" gibi menüye dönenlerin menüde çaldığı ikinci ses de yakalanır.
        IEnumerator TekTikMacSonu(string durum, bool kariyer, int ben, int rakip)
        {
            int n = 1, b0 = ttBasilan, c0 = ttCift, s0 = ttSessiz;
            for (int i = 0; i < n; i++)
            {
                TtSifirla(); Ayar.dugmeSes = 0; yield return Bekle(5); Ayar.kariyerModu = kariyer; Ayar.kariyerSecim = -1; root.StartMatch(false, false, false); botAcik = false;
                float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 2.5f) yield return null;
                if (durum == "duraklat") root.Duraklat();
                else
                {
                    var mt = root.match; mt.sc[0] = ben; mt.sc[1] = rakip; mt.matchDone = true; mt.between = true; mt.betweenT = 1.4f; t0 = Time.realtimeSinceStartup;
                    while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - t0 < 10) yield return null;
                }
                // Ödül sahnesi sürerken düğmeler kilitli: çizilen düğme sayısı 1 sn sabit kalınca basılır.
                int say = 0, son = 0, kare = -1, hedef = -1; bool basildi = false;
                Hud.DenBas = r => { if (Time.frameCount != kare) { son = say; say = 0; kare = Time.frameCount; } return !basildi && say++ == hedef && (basildi = true); };
                float sabit = Time.realtimeSinceStartup; int once = -1; t0 = sabit;
                while (Time.realtimeSinceStartup - t0 < 25) { yield return null; if (son != once || son == 0) { once = son; sabit = Time.realtimeSinceStartup; } else if (Time.realtimeSinceStartup - sabit > 1) break; }
                n = son; if (i >= n) { if (n == 0) rap.AppendLine("tektik_eksik macsonu " + durum + " · düğme çizilmedi"); break; }
                ttSes.Clear(); hedef = i; t0 = Time.realtimeSinceStartup; while (!basildi && Time.realtimeSinceStartup - t0 < 5) yield return null;
                t0 = Time.realtimeSinceStartup; do yield return null; while (Time.realtimeSinceStartup - t0 < .3f);
                int c = ttSes.Count; ttBasilan++; if (c > 1) ttCift++; if (c == 0) ttSessiz++;
                rap.AppendLine("tektik macsonu " + durum + " | düğme " + (i + 1) + "/" + n + (basildi ? "" : " (basılamadı)") + " → " + root.ekran + " | " + c + " | " + string.Join("+", ttSes) + " | sonra -");
                Hud.DenBas = null; if (root.paused) root.Devam();
            }
            Hud.DenBas = null; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            rap.AppendLine("tektik_ozet macsonu " + durum + " · basılan " + (ttBasilan - b0) + " · çift ses " + (ttCift - c0) + " · sessiz " + (ttSessiz - s0));
        }
        IEnumerator TekTikIkinci()
        {
            for (int i = 0; i < 3; i++) { root.ui.Kirlet(); foreach (Sekme s in Enum.GetValues(typeof(Sekme))) { root.ui.SekmeAc(s); yield return Bekle(5); } }
            yield return TekTikGecis("yeniden", .08f, 0, null);
            TtSifirla(); root.StartMatch(false, false, false); yield return Bekle(60); root.AnaMenu(); yield return Bekle(10);
            // Maç kazanıp dönmüş gibi: Kariyer açılışındaki yeni basamak kutlaması her basışta beklesin.
            yield return TekTikGecis("mac_donusu", .08f, 0, sf => { PlayerPrefs.SetInt("tuytop_kariyer_gorulen", 0); root.ui.Kirlet(); });
        }
    }
}
