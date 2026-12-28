// Gelişim puanı dağıtma denetimi (2026-12-28, yasin: "level atlamalarda skilllere gelişim dağıtma ekranı ana sayfadayken girip de ekleme
// çıkarma yaptırtmadı, profilden girince yapabildim"). `ekran/kisa-gelisim-*` → `-bskip gelisim`. Sayfa oyuncunun yolundan açılır (maçtan
// dönüş, seviye anı, Oyna satırı, Profil kartı) ve altı dalın + ve − düğmesine gerçek dokunuş olayıyla (parmak ve fare) basılır.
//   · Kural: her dokunuş tam bir puan; basılı tutma birden çok puan; kayıt aynı değeri taşır, uygulama yeniden okuyunca durur.
//   · Basılamayan düğmenin üstünde ne olduğu, işaretçiyi kimin tuttuğu ve sayfanın kaç kez yeniden kurulduğu yazılır.
// Son satır "gelisim_sonuc GEÇTİ/GEÇMEDİ". Yalnız -bsekran ile çalışır.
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
        public VisualElement GelTaniDugme(int dal, bool arti) { return arti ? gelArti[dal] : gelEksi[dal]; }
        public VisualElement GelTaniSayfa { get { return gez.AcikAltSayfa == Gezinti.GELISIM ? altSayfa : null; } }
        public Label GelTaniKose(int dal) { return gelREt[System.Array.IndexOf(Gelisim.GORUNEN, dal)]; }
        public VisualElement GelTaniKart(int dal) { return gelKart[dal]; }
        public int GelTaniGit { get { return gelSonGit; } set { gelSonGit = value; } }
        public bool GelTaniAn { get { return seviyeAni != null; } }
        public string GelTaniKat() { var s = ""; foreach (var v in kok.Children()) if (v.resolvedStyle.display != DisplayStyle.None) s += (s == "" ? "" : ",") + (string.IsNullOrEmpty(v.name) ? string.Join(".", v.GetClasses()) : v.name); return s; }
        public static void GelTaniGorulen(int sv) { gosterilenSv = sv; }
    }

    public partial class EkranTuru
    {
        int gtHata, gtBasilan;
        static void GtGonder(IPanel p, TouchPhase f, Vector2 yer, bool fare)
        {
            if (fare) { if (f != TouchPhase.Moved) TtGonder(p, f == TouchPhase.Began ? EventType.MouseDown : EventType.MouseUp, yer); return; }
            var t = new Touch { fingerId = 0, position = yer, rawPosition = yer, phase = f, type = TouchType.Direct, tapCount = 1, pressure = 1, maximumPossiblePressure = 1, radius = 8 };
            if (f == TouchPhase.Began) using (var e = PointerDownEvent.GetPooled(t)) p.visualTree.SendEvent(e);
            else if (f == TouchPhase.Moved) using (var e = PointerMoveEvent.GetPooled(t)) p.visualTree.SendEvent(e);
            else using (var e = PointerUpEvent.GetPooled(t)) p.visualTree.SendEvent(e);
        }
        // Parmak: iner, bir iki nokta oynar, kalkar.
        IEnumerator GtBas(IPanel p, Vector2 yer, float sure, bool fare)
        {
            GtGonder(p, TouchPhase.Began, yer, fare); float t0 = Time.realtimeSinceStartup; int k = 0;
            do { yield return null; GtGonder(p, TouchPhase.Moved, yer + new Vector2(k % 2, ++k % 3 == 0 ? 1 : 0), fare); } while (Time.realtimeSinceStartup - t0 < sure);
            GtGonder(p, TouchPhase.Ended, yer, fare); yield return null; yield return null;
        }
        string GtUst(VisualElement e) { var p = e.panel; if (p == null) return "panelde değil"; var u = p.Pick(e.worldBound.center); string s = ""; for (var v = u; v != null && s.Length < 160; v = v.hierarchy.parent) s += (s == "" ? "" : " < ") + (string.IsNullOrEmpty(v.name) ? string.Join(".", v.GetClasses()) : v.name); return s; }
        // Düğmeye gelen olaylar: basılamayan düğmede dokunuşu neyin kestiği görünsün.
        readonly List<string> gtOlay = new List<string>(); readonly HashSet<VisualElement> gtDinlenen = new HashSet<VisualElement>();
        void GtDinle(VisualElement b)
        {
            gtOlay.Clear(); if (!gtDinlenen.Add(b)) return;
            b.RegisterCallback<PointerDownEvent>(e => gtOlay.Add("indi")); b.RegisterCallback<PointerUpEvent>(e => gtOlay.Add("kalktı")); b.RegisterCallback<PointerLeaveEvent>(e => gtOlay.Add("ayrıldı")); b.RegisterCallback<PointerEnterEvent>(e => gtOlay.Add("girdi"));
            b.RegisterCallback<PointerCancelEvent>(e => gtOlay.Add("iptal")); b.RegisterCallback<PointerCaptureOutEvent>(e => gtOlay.Add("tutuş_bitti")); b.RegisterCallback<DetachFromPanelEvent>(e => gtOlay.Add("söküldü"));
        }
        // Sınıfla bulunan görünür öğeye dokunur.
        IEnumerator GtDokun(string cls, System.Action<bool> sonuc)
        {
            VisualElement e = null; root.ui.KokEleman.Query<VisualElement>(null, cls).ForEach(v => { if (e == null && v.panel != null && v.worldBound.width > 2 && root.ui.TekTikOge().Contains(v)) e = v; });
            if (e == null) { sonuc(false); yield break; }
            yield return GtDokunOge(e, cls, sonuc);
        }
        IEnumerator GtDokunOge(VisualElement e, string cls, System.Action<bool> sonuc)
        {
            var sv = e.GetFirstAncestorOfType<ScrollView>(); if (sv != null) { sv.ScrollTo(e); yield return Bekle(3); }
            Vector2 yer; if (!TtNokta(e, out yer)) { rap.AppendLine("gelisim · " + cls + " basılamıyor · üstte " + GtUst(e)); sonuc(false); yield break; }
            yield return GtBas(e.panel, yer, .08f, false); sonuc(true);
        }
        IEnumerator GtDene(string ad, bool fare)
        {
            var u = root.ui; var s0 = u.GelTaniSayfa; int hata0 = gtHata, yenilenen = 0; if (s0 == null) { gtHata++; rap.AppendLine("gelisim " + ad + " · SAYFA AÇILMADI · " + u.GelTaniKat()); yield break; }
            foreach (int d in Gelisim.GORUNEN) foreach (bool arti in new[] { true, false })
            {
                var b = u.GelTaniDugme(d, arti); int once = Ayar.gelisim[d]; string et = ad + (fare ? " fare " : " parmak ") + Gelisim.AD[d] + (arti ? " +" : " −");
                if (b == null) { gtHata++; rap.AppendLine("gelisim " + et + " · DÜĞME YOK"); continue; }
                var sv = b.GetFirstAncestorOfType<ScrollView>(); if (sv != null) { sv.ScrollTo(b); yield return Bekle(3); }
                string ust = GtUst(b); bool pasif = b.ClassListContains("gel-dugme--pasif"); var tutan = b.panel != null ? b.panel.GetCapturingElement(PointerId.touchPointerIdBase) as VisualElement : null; gtBasilan++; GtDinle(b);
                yield return GtBas(b.panel, b.worldBound.center, .09f, fare);
                int n = Ayar.gelisim[d]; if (u.GelTaniSayfa != s0) { yenilenen++; s0 = u.GelTaniSayfa; }
                if (n != once + (arti ? 1 : -1)) { gtHata++; rap.AppendLine("gelisim " + et + " · OLMADI " + once + " → " + n + (pasif ? " · pasif" : "") + " · boş " + Ayar.GelisimBos + " · üstte " + ust + " · tutan " + (tutan != null ? string.Join(".", tutan.GetClasses()) : "-") + " · olaylar " + string.Join(" ", gtOlay) + " · katman " + u.GelTaniKat()); }
            }
            // Basılı tutma: birden çok puan verir ve geri alır.
            { int d = Gelisim.GUC, once = Ayar.gelisim[d], bek = Mathf.Min(3, Mathf.Min(Ayar.GelisimBos, Gelisim.TAVAN - once)); var b = u.GelTaniDugme(d, true); b.GetFirstAncestorOfType<ScrollView>().ScrollTo(b); yield return Bekle(3); yield return GtBas(b.panel, b.worldBound.center, 1.3f, fare); int n = Ayar.gelisim[d]; if (n < once + bek) { gtHata++; rap.AppendLine("gelisim " + ad + " basılı tutma + · OLMADI " + once + " → " + n); }
              b = u.GelTaniDugme(d, false); yield return GtBas(b.panel, b.worldBound.center, 1.3f, fare); int m = Ayar.gelisim[d]; if (m > n - Mathf.Min(3, n)) { gtHata++; rap.AppendLine("gelisim " + ad + " basılı tutma − · OLMADI " + n + " → " + m); } }
            // Kaydırma sayfanındır: ± üstünde başlayan sürükleme de, düğmeden bir anda çıkıp dışarıda biten dokunuş da puan vermez.
            foreach (bool sicra in new[] { false, true })
            {
                var b = u.GelTaniDugme(Gelisim.KONTROL, true); b.GetFirstAncestorOfType<ScrollView>().ScrollTo(b); yield return Bekle(3); string y0 = Gelisim.Yaz(Ayar.gelisim); var p = b.panel; Vector2 c = b.worldBound.center;
                GtGonder(p, TouchPhase.Began, c, fare); yield return null; if (sicra) GtGonder(p, TouchPhase.Moved, c + new Vector2(-90, 0), fare); else for (int i = 1; i <= 8; i++) { GtGonder(p, TouchPhase.Moved, c + new Vector2(0, -6 * i), fare); yield return null; }
                if (!fare) { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .7f) yield return null; } GtGonder(p, TouchPhase.Ended, c + (sicra ? new Vector2(-90, 0) : new Vector2(0, -48)), fare); yield return Bekle(3);
                if (Gelisim.Yaz(Ayar.gelisim) != y0) { gtHata++; rap.AppendLine("gelisim " + ad + (sicra ? " dışarı çıkan dokunuş" : " kaydırma") + " · PUAN DEĞİŞTİ " + y0 + " → " + Gelisim.Yaz(Ayar.gelisim)); }
                yield return new WaitForSecondsRealtime(.4f);
            }
            // Altıgenin köşe adları: dokununca o dalın kartı görünür olur, puan değişmez. Adın üstünde başlayan sürükleme sayfayı kaydırır.
            foreach (int d in Gelisim.GORUNEN)
            {
                var l = u.GelTaniKose(d); var sv = l.GetFirstAncestorOfType<ScrollView>(); sv.scrollOffset = Vector2.zero; yield return Bekle(3); string y0 = Gelisim.Yaz(Ayar.gelisim); u.GelTaniGit = -1; gtBasilan++;
                Vector2 yer; if (!TtNokta(l, out yer)) { gtHata++; rap.AppendLine("gelisim " + ad + " köşe " + Gelisim.AD[d] + " · BASILAMIYOR · üstte " + GtUst(l)); continue; }
                yield return GtBas(l.panel, yer, .09f, fare); yield return new WaitForSecondsRealtime(.5f); Rect g = sv.contentViewport.worldBound, k = u.GelTaniKart(d).worldBound;
                if (u.GelTaniGit != d || k.yMin < g.yMin - 2 || k.yMin > g.yMax - 40 || Gelisim.Yaz(Ayar.gelisim) != y0) { gtHata++; rap.AppendLine("gelisim " + ad + " köşe " + Gelisim.AD[d] + " · OLMADI · giden " + u.GelTaniGit + " · kart " + k.yMin.ToString("0") + "–" + k.yMax.ToString("0") + " · görünen " + g.yMin.ToString("0") + "–" + g.yMax.ToString("0")); }
            }
            if (!fare)
            {
                var l = u.GelTaniKose(Gelisim.KONTROL); var sv = l.GetFirstAncestorOfType<ScrollView>(); var kay = new float[2];
                for (int j = 0; j < 2; j++)
                {   // 0: adın üstünden, 1: radarın ortasından (yazısız yer, karşılaştırma)
                    sv.scrollOffset = Vector2.zero; yield return Bekle(3); u.GelTaniGit = -1; Vector2 c = l.worldBound.center; if (j == 1) c.x = l.parent.worldBound.center.x; var p = l.panel;
                    GtGonder(p, TouchPhase.Began, c, false); yield return null; for (int i = 1; i <= 10; i++) { GtGonder(p, TouchPhase.Moved, c + new Vector2(0, -8 * i), false); yield return null; }
                    kay[j] = sv.scrollOffset.y; GtGonder(p, TouchPhase.Ended, c + new Vector2(0, -80), false); yield return new WaitForSecondsRealtime(.5f);
                    if (u.GelTaniGit >= 0) { gtHata++; rap.AppendLine("gelisim " + ad + " köşede kaydırma · DOKUNUŞ SAYILDI"); }
                }
                if (kay[1] > 20 && kay[0] < kay[1] * .5f) { gtHata++; rap.AppendLine("gelisim " + ad + " köşede kaydırma · SAYFA KAYMADI · adda " + kay[0].ToString("0") + " · yanında " + kay[1].ToString("0")); } else rap.AppendLine("gelisim " + ad + " köşede kaydırma · adda " + kay[0].ToString("0") + " · yanında " + kay[1].ToString("0"));
                sv.scrollOffset = Vector2.zero; yield return Bekle(3);
            }
            // Kayıt: verilen puan yeniden okuyunca durur, toplam aşılmaz.
            { var b = u.GelTaniDugme(Gelisim.KONTROL, true); yield return GtBas(b.panel, b.worldBound.center, .09f, fare); string y = Gelisim.Yaz(Ayar.gelisim); Ayar.Kaydet(); int sv = Ayar.gear.Seviye(); var ok = Gelisim.Oku(PlayerPrefs.GetString(Gelisim.ANAHTAR, ""), sv); if (Gelisim.Yaz(ok) != y || Gelisim.Harcanan(ok) + Gelisim.Bos(ok, sv) != Gelisim.Toplam(sv)) { gtHata++; rap.AppendLine("gelisim " + ad + " kayıt · OLMADI " + y + " / " + Gelisim.Yaz(ok)); } }
            rap.AppendLine("gelisim " + ad + (fare ? " fare" : " parmak") + " · hata " + (gtHata - hata0) + " · sayfa yeniden kuruldu " + yenilenen + " · dağılım " + Gelisim.Yaz(Ayar.gelisim) + " · boş " + Ayar.GelisimBos);
        }
        IEnumerator GelisimTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; Application.logMessageReceived += HzGunluk;
            var u = root.ui; Ayar.antrenman = true; Ayar.wins = 5; Ayar.dil = "tr"; Ayar.reduceSecim = false; Ayar.SistemOku(); botAcik = false; root.AnaMenu(); u.Kirlet(); yield return Bekle(60);
            foreach (int sv in new[] { 3, 28 }) foreach (var yol in new[] { "profil", "oyna", "seviye_ani", "erken_oyna", "durgun_oyna" }) foreach (int kipi in new[] { 0, 1, 2 })
            {
                if (kipi == 1 && yol != "profil" && yol != "oyna") continue;
                bool fare = kipi == 1, kar = kipi == 2; u.KarDene(kar);   // 2: yılbaşı karı (20 Aralık – 7 Ocak, yalnız Oyna'da her karede kayar)
                string ad = "sv" + sv + " " + yol + (kar ? " kar" : ""); int xp = 5; for (int l = 1; l < sv; l++) xp += Gear.SvEsik(l);
                // Bir önceki seviyede maça girer, maçta seviye atlar, menüye oyuncunun yolundan döner.
                u.TekTikTemizle(); Ayar.gear.eko.xp = xp - 10; Ayar.gelisim = new int[Gelisim.DAL]; if (sv > 20) { Ayar.gelisim[Gelisim.GUC] = 6; Ayar.gelisim[Gelisim.CABUK] = 5; }
                UiKok.OdulAnlariKapali = false; UiKok.GelTaniGorulen(Ayar.gear.Seviye()); root.StartMatch(false, false, false); yield return Bekle(20); for (int i = 0; i < 600 && root.HudKatman.PerdeVar; i++) yield return null;
                Ayar.gear.eko.xp = xp; root.AnaMenu(); bool ok = false; float t0 = Time.realtimeSinceStartup;
                if (yol == "erken_oyna") { yield return Bekle(3); u.GelisimAc(); ok = true; while (!u.GelTaniAn && Time.realtimeSinceStartup - t0 < 6) yield return null; }
                else while (!u.GelTaniAn && Time.realtimeSinceStartup - t0 < 6) yield return null;
                if (!u.GelTaniAn) rap.AppendLine("gelisim " + ad + " · seviye anı açılmadı");
                yield return new WaitForSecondsRealtime(.8f); if (!fare) yield return Cek("gl_" + ad.Replace(' ', '_') + "_an");
                if (yol == "seviye_ani")
                {   // karttaki yol: "· Dağıt ›" satırı ya da "Puanı dağıt" düğmesi
                    yield return GtDokun("seviye-gelisim--dokun", x => ok = x);
                    if (!ok) foreach (var e in u.TekTikOge()) { var l = e.Q<Label>(null, "dugme-yazi") ?? e.Q<Label>(); if (l != null && l.text == L.T("Puanı dağıt")) { Vector2 yer; if (TtNokta(e, out yer)) { yield return GtBas(e.panel, yer, .08f, false); ok = true; } break; } }
                }
                else
                {
                    if (u.GelTaniAn) foreach (var e in u.TekTikOge()) { var l = e.Q<Label>(null, "dugme-yazi") ?? e.Q<Label>(); if (l != null && l.text == L.T("Tamam")) { Vector2 yer; if (TtNokta(e, out yer)) yield return GtBas(e.panel, yer, .08f, false); break; } }
                    yield return new WaitForSecondsRealtime(yol == "durgun_oyna" ? 6 : .5f);
                    if (yol == "profil") { u.SekmeAc(Sekme.Profil); yield return new WaitForSecondsRealtime(.5f); yield return GtDokun("gel-kart", x => ok = x); }
                    else if (yol != "erken_oyna") yield return GtDokun("sv-hedef--gelisim", x => ok = x);
                }
                if (!ok) rap.AppendLine("gelisim " + ad + " · giriş bulunamadı · " + u.GelTaniKat());
                yield return new WaitForSecondsRealtime(yol == "durgun_oyna" ? 4 : .5f); if (!fare) yield return Cek("gl_" + ad.Replace(' ', '_') + "_sayfa");
                yield return GtDene(ad, fare); u.Geri(); yield return Bekle(5); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            // Uygulama kapanıp açılmış gibi: kayıt baştan okunur, dağılım durur.
            { string y = Gelisim.Yaz(Ayar.gelisim); Ayar.Kaydet(); Ayar.Yukle(); if (Gelisim.Yaz(Ayar.gelisim) != y) gtHata++; rap.AppendLine("gelisim yeniden açılış · " + y + " → " + Gelisim.Yaz(Ayar.gelisim)); }
            // On üç boy: seviye anındaki "Dağıt ›" satırından girilir, karla ve parmakla.
            UiKok.OdulAnlariKapali = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; u.KarDene(true); int bxp = 5; for (int l = 1; l < 28; l++) bxp += Gear.SvEsik(l);
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; u.TekTikTemizle(); yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1]));
                Ayar.gear.eko.xp = bxp; Ayar.gelisim = new int[Gelisim.DAL]; Ayar.gelisim[Gelisim.GUC] = 6; u.Kirlet(); u.SekmeAc(Sekme.Oyna); yield return Bekle(20); u.SeviyeAniTur(27, 28); yield return new WaitForSecondsRealtime(.8f); yield return Cek("gl_" + RB_AD[i] + "_an");
                bool ok = false; yield return GtDokun("seviye-gelisim--dokun", x => ok = x); if (!ok) { gtHata++; rap.AppendLine("gelisim " + RB_AD[i] + " · Dağıt satırına basılamadı"); u.TekTikTemizle(); u.GelisimAc(); }
                yield return new WaitForSecondsRealtime(.6f); yield return Cek("gl_" + RB_AD[i] + "_sayfa"); int sorun; rap.AppendLine(u.TasmaDenetimi("gelisim_" + RB_AD[i], out sorun)); yield return GtDene(RB_AD[i], false); u.Geri(); yield return Bekle(5);
            }
            Guvenli.test = false; u.KarDene(false); Application.logMessageReceived -= HzGunluk;
            rap.AppendLine("gelisim_sonuc " + (gtHata == 0 && gtBasilan > 0 ? "GEÇTİ" : "GEÇMEDİ") + " · basılan " + gtBasilan + " · hata " + gtHata + " · yerleşim döngüsü " + hzDongu + " · günlük hatası " + hzHata);
        }
    }
}
