// Basılmayan yazı denetimi (2026-12-28, yasin'in Gelişim hatasından): Yazi() her yazıyı dokunuşa kapatır (pickingMode Ignore); üstüne Clickable
// konan yazı bağlantı gibi görünür ama basılmaz. Beş yerde böyleydi (seviye anı "Dağıt", Gelişim köşe adları, Nasıl oynanır "Görevde dene",
// Rakip Defteri "Antrenman", Profil sıradaki seviye satırı).
//   · Genel kural (Basilmaz): "dokunulur"/"basilir" sınıflı ya da okuyucuya "dugme" diye tanıtılan görünür öğe dokunuşa kapalı olamaz.
//     Her turun her menü karesinde de koşar, yazi_tasma.txt'e yazar (taşma kapısı).
//   · `ekran/kisa-yazibas-*` → `-bskip yazibas`: on üç boyda bütün sayfalar taranır ve üç bağlantıya parmakla basılır, doğru yer açılmalı.
// Son satır "yazibas_sonuc GEÇTİ/GEÇMEDİ". Yalnız -bsekran ile çalışır.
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
        public string TaniYer { get { return gez.sekme + (gez.AcikAltSayfa != null ? ">" + gez.AcikAltSayfa : ""); } }
    }

    public partial class EkranTuru
    {
        static List<string> Basilmaz(VisualElement k)
        {
            var l = new List<string>();
            k.Query<VisualElement>().ForEach(v =>
            {
                if (v.pickingMode != PickingMode.Ignore) return; var b = v.userData as ErisimBilgi;
                if (!(v.ClassListContains("dokunulur") || v.ClassListContains("basilir") || (b != null && b.rol == "dugme" && !b.pasif))) return;
                if (UiKok.TekTikBul(v.parent) != null || !Gorunur(v)) return;   // basılan bir öğenin içindeki parça: dokunuşu üst öğe alır
                l.Add(TtAd(v));
            });
            return l;
        }

        int ybHata, ybBasilan;
        VisualElement YbBul(string cls) { VisualElement e = null; root.ui.KokEleman.Query<VisualElement>(null, cls).ForEach(v => { if (e == null && Gorunur(v) && (cls != "nasil-dene" || v.parent.ClassListContains("ant-liste"))) e = v; }); return e; }   // rehber sahnesinin kendi "Görevde dene"si ayrı
        IEnumerator YbGoster(string cls) { var e = YbBul(cls); if (e == null) yield break; e.GetFirstAncestorOfType<ScrollView>().ScrollTo(e); yield return Bekle(3); }
        IEnumerator YbBas(string ad, string cls, Func<string, bool> dogru)
        {
            var u = root.ui; string once = u.TaniYer; bool ok = false; ybBasilan++; var e = YbBul(cls); if (e != null) yield return GtDokunOge(e, cls, x => ok = x); yield return new WaitForSecondsRealtime(.5f);
            string yer = u.TaniYer; bool gecti = ok && dogru(yer); if (!gecti) ybHata++;
            rap.AppendLine("yazibas " + ad + " · " + (gecti ? "geçti" : ok ? "AÇILMADI" : "BASILAMADI") + " · " + once + " → " + yer);
        }
        IEnumerator YaziBasTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; Application.logMessageReceived += HzGunluk;
            var u = root.ui; Ayar.antrenman = true; Ayar.wins = 5; Ayar.dil = "tr"; Ayar.reduceSecim = false; Ayar.SistemOku(); botAcik = false; root.AnaMenu(); u.Kirlet(); yield return Bekle(60);
            UiKok.OdulAnlariKapali = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; int taranan = 0;
            Func<int, int> xpOf = sv => { int x = 5; for (int l = 1; l < sv; l++) x += Gear.SvEsik(l); return x; };
            var sayfalar = new (string ad, Action ac)[] {
                ("Oyna", () => u.SekmeAc(Sekme.Oyna)), ("Kariyer", () => u.SekmeAc(Sekme.Kariyer)), ("Dolap", () => u.SekmeAc(Sekme.Soyunma)), ("Atolye", () => u.SekmeAc(Sekme.Atolye)), ("Profil", () => u.SekmeAc(Sekme.Profil)),
                ("Ayarlar", u.AyarlarAc), ("Dukkan", u.DukkanAc), ("Hizli", u.HizliMacAc), ("MacKart", () => { u.SekmeAc(Sekme.Kariyer); u.MacKartAc(0); }), ("Gunluk", u.GunlukAc), ("Antrenman", u.AntrenmanAc), ("Nasil", () => u.RehberAc("smac", null)), ("Gelisim", u.GelisimAc),
                ("Seviye", u.SeviyeYoluAc), ("Arkadas", u.ArkadasAc), ("Hareket", u.HareketSecAc), ("Kupa", u.KupaVitrinAc), ("DigerModlar", u.DigerModlarAc), ("Defter", u.DefterAc), ("Raket", () => { u.SekmeAc(Sekme.Atolye); u.YuvaAc("raket"); }), ("SeviyeAni", () => u.SeviyeAniTur(27, 28)) };
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; u.TekTikTemizle(); yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1])); string boy = RB_AD[i];
                // Sıradaki seviye satırı: önce Sv 3 (her boyda), 390x844'te bütün seviyeler.
                for (int sv = boy == "390x844" ? 1 : 3; sv <= (boy == "390x844" ? 29 : 3); sv++)
                {
                    u.TekTikTemizle(); Ayar.gear.eko.xp = xpOf(sv); u.Kirlet(); u.SekmeAc(Sekme.Profil); yield return Bekle(12); if (u.KokEleman.Q<VisualElement>(null, "profil-acilis") == null) { rap.AppendLine("yazibas " + boy + " profil sv" + sv + " · satır düz yazı"); continue; }
                    if (sv == 3) { yield return YbGoster("profil-acilis"); yield return Cek("yb_" + boy + "_profil"); }
                    yield return YbBas(boy + " profil sv" + sv, "profil-acilis", y => y.StartsWith(Sekme.Soyunma.ToString()) || y.StartsWith(Sekme.Atolye.ToString()));
                }
                u.TekTikTemizle(); u.SekmeAc(Sekme.Oyna); u.RehberAc("smac", null); yield return Bekle(20); ybBasilan++; bool acildi = false; yield return GtDokun("nasil-satir", x => acildi = x); yield return new WaitForSecondsRealtime(.4f);
                yield return YbGoster("nasil-dene"); yield return Cek("yb_" + boy + "_nasil");
                if (!acildi) { ybHata++; rap.AppendLine("yazibas " + boy + " nasıl · başlık açılmadı"); }
                yield return YbBas(boy + " nasıl", "nasil-dene", y => y.EndsWith(">" + Gezinti.DRIL));
                u.TekTikTemizle(); u.DefterAc(); yield return Bekle(20); yield return YbGoster("k3-defter-dril"); yield return Cek("yb_" + boy + "_defter");
                yield return YbBas(boy + " defter", "k3-defter-dril", y => y.EndsWith(">" + Gezinti.DRIL));
                foreach (var sf in sayfalar)
                {
                    u.TekTikTemizle(); u.SekmeAc(Sekme.Oyna); sf.ac(); yield return Bekle(8); yield return new WaitForSecondsRealtime(.3f); taranan++;
                    foreach (var b in Basilmaz(u.KokEleman)) { ybHata++; rap.AppendLine("yazibas " + boy + " " + sf.ad + " · DOKUNUŞA KAPALI · " + b); }
                }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            // Denetimin kendisi: kapatılan bir bağlantıyı bulmalı.
            u.TekTikTemizle(); u.DefterAc(); yield return Bekle(20); { var e = u.KokEleman.Q<VisualElement>(null, "k3-defter-dril"); int n = 0; if (e != null) { e.pickingMode = PickingMode.Ignore; n = Basilmaz(u.KokEleman).Count; e.pickingMode = PickingMode.Position; } if (n != 1) ybHata++; rap.AppendLine("yazibas denetim sınaması · kapatılan bağlantı " + (n == 1 ? "bulundu" : "BULUNAMADI " + n)); }
            Guvenli.test = false; u.TekTikTemizle();
            rap.AppendLine("yazibas_sonuc " + (ybHata == 0 ? "GEÇTİ" : "GEÇMEDİ") + " · basılan " + ybBasilan + " · taranan sayfa " + taranan + " · hata " + ybHata);
        }
    }
}
