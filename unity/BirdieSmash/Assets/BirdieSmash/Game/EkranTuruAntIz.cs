// Ekran turu: antrenmanda topun izi açık ve kapalı (2026-12-24, yasin: "Antrenman modunda, topun yeşil izi silinebilir olmalı. Açığ
// kapatılabilmeli"). `ekran/kisa-antiz-*` dalı → `-bskip antiz`. On üç boy (EkranTuruRekabet.RB_AD), gerçek çentik paylarıyla;
// `ekran/kisa-antiz-iki-*` yalnız en küçük ve en büyük iPhone (320×568, 440×956), makineler doluyken.
//   · Her boyda üç antrenman türü (Temel ders, görev, Sonsuz ralli): iz açık kare, hemen ardından kapalı kare (aynı ralli, bir kare sonra);
//     320×568 ve 402×874'te Serbest antrenman da.
//   · Duraklatma: açık, kapalı, büyük yazı, Temel derste büyük yazı (en uzun blok); 320'de bütün diller. Son düğme güvenli alanda mı.
//   · Antrenman ve Sonsuz ralli sayfası (çipler), taşma denetimiyle; 320 ve 402'de ×2 yazı.
//   · Maçta seçim kapalıyken iz çizilir, duraklatmada satır yoktur.
// Sonda "antiz özet · N kare · M sorun".
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int aiKare, aiSorun;
        IEnumerator AntIzTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("antiz: menü yok"); yield break; }
            string d0 = Ayar.dil, yz0 = Ayar.yazi; bool ant0 = Ayar.antrenman; int yw = Screen.width, yh = Screen.height; Ayar.dil = "tr"; Ayar.antrenman = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                if (kip == "antiziki" && i != 0 && RB_AD[i] != "440x956") continue;
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "ai_" + RB_AD[i] + "_"; bool ana = i == 0 || i == 5;
                Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " pencere istenen boyda açılmadı, atlandı"); aiSorun++; continue; }
                foreach (var tur in ana ? new[] { "sonsuz", "gorev", "ders", "serbest" } : new[] { "sonsuz", "gorev", "ders" })
                {
                    AntIz.acik = true; yield return AiBasla(tur); botAcik = true; yield return AiBekle(tur); yield return AiKare(on + tur + "_acik", true, tur);
                    AntIz.acik = false; yield return null; yield return null; yield return AiKare(on + tur + "_kapali", false, tur);
                    // kapalıyken yeni bir top daha: iz geri gelmiyor
                    yield return AiVurus(6); yield return AiKare(on + tur + "_kapali2", false, tur, ana);
                    botAcik = false;
                    if (tur == "sonsuz")
                    {
                        AntIz.acik = true; root.Duraklat(); yield return Bekle(20); yield return AiPause(on + "duraklat_acik");
                        AntIz.acik = false; yield return Bekle(20); yield return AiPause(on + "duraklat_kapali");
                        Ayar.yazi = "buyuk"; yield return Bekle(6); yield return AiPause(on + "duraklat_buyuk");
                        if (i == 0) { foreach (var d in L.DILLER) { Ayar.dil = d; yield return Bekle(6); yield return AiPause(on + "duraklat_buyuk_" + d); } Ayar.dil = "tr"; }
                        Ayar.yazi = yz0; root.Devam();
                    }
                    else if (tur == "ders") { root.Duraklat(); Ayar.yazi = "buyuk"; yield return Bekle(20); yield return AiPause(on + "duraklat_ders_buyuk"); Ayar.yazi = yz0; root.Devam(); }
                    root.AnaMenu(); yield return Bekle(5);
                }
                AntIz.acik = false; int tn;
                ui.Kirlet(); ui.AntrenmanAc(); yield return Bekle(20); yield return Cek(on + "sayfa_antrenman"); rap.AppendLine(ui.TasmaDenetimi(on + "sayfa_antrenman", out tn)); ui.Geri(); yield return Bekle(5);
                ui.SonsuzAc(); yield return Bekle(20); yield return Cek(on + "sayfa_sonsuz"); rap.AppendLine(ui.TasmaDenetimi(on + "sayfa_sonsuz", out tn)); ui.Geri(); yield return Bekle(5);
                if (ana) { Ayar.yaziTest = 2; ui.Kirlet(); ui.SonsuzAc(); yield return Bekle(20); yield return Cek(on + "sayfa_sonsuz_x2"); rap.AppendLine(ui.TasmaDenetimi(on + "sayfa_sonsuz_x2", out tn)); ui.Geri(); Ayar.yaziTest = 0; ui.Kirlet(); yield return Bekle(5); }
                if (ana)
                {   // maç: seçim kapalı, iz yine var; duraklatmada satır yok
                    root.StartMatch(false, false, false); root.geriT = 0; botAcik = true; yield return AiVurus(20); yield return AiKare(on + "mac", true, "mac"); botAcik = false;
                    root.Duraklat(); yield return Bekle(20); yield return AiPause(on + "mac_duraklat"); root.Devam(); root.AnaMenu(); yield return Bekle(5);
                }
            }
            rap.AppendLine("antiz özet · " + aiKare + " kare · " + aiSorun + " sorun");
            AntIz.acik = true; Guvenli.test = false; Ayar.dil = d0; Ayar.yazi = yz0; Ayar.antrenman = ant0; yield return Boyut(yw, yh);
        }
        IEnumerator AiBasla(string tur)
        {
            if (tur == "ders") root.StartMatch(true, false, false); else root.DrilBaslat(tur == "sonsuz" ? Sonsuz.ID : tur == "serbest" ? Sonsuz.SERBEST_ID : "drop");
            root.geriT = 0; yield return Bekle(5);
        }
        // Benim vuruşum havadayken (ders: ilk .3 sn, kuyruk o sırada çizilir; diğerleri: yol görünecek kadar uzayınca; r1012: bulutta kare
        // hızı düşük, 8 nokta hiç dolmuyordu, görevde ilk vuruş 25 sn'yi geçiyordu). En çok 60 sn.
        IEnumerator AiBekle(string tur)
        {
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 60)
            {
                var s = root.match != null ? root.match.s : null;
                if (s != null && s.from == "me" && !s.dead && (tur == "ders" ? s.t > .08f && s.t < .35f : s.t > .3f && root.HudKatman.TopIziNokta >= 4)) yield break;
                yield return null;
            }
            rap.AppendLine("antiz " + tur + ": 60 sn'de uygun top gelmedi");
        }
        // Yeni bir top (benden) uçuşta .25 sn'yi geçene dek; en çok sn.
        IEnumerator AiVurus(float sn)
        {
            float t0 = Time.realtimeSinceStartup; Shuttle eski = root.match != null ? root.match.s : null;
            while (Time.realtimeSinceStartup - t0 < sn) { var s = root.match != null ? root.match.s : null; if (s != null && s != eski && s.from == "me" && !s.dead && s.t > .25f) yield break; yield return null; }
        }
        IEnumerator AiKare(string ad, bool acik, string tur, bool cek = true)
        {
            if (cek) yield return Cek(ad); else yield return new WaitForEndOfFrame(); aiKare++;
            bool kuyruk = false; foreach (var lr in root.GetComponentsInChildren<LineRenderer>(true)) if (lr.name == "iz") kuyruk |= lr.enabled && lr.gameObject.activeInHierarchy;
            if (!kuyruk) foreach (var sv in FindObjectsByType<ShuttleView>(FindObjectsSortMode.None)) foreach (var lr in sv.GetComponentsInChildren<LineRenderer>()) if (lr.name == "iz") kuyruk |= lr.enabled;
            int yol = root.HudKatman.TopIziNokta; bool yolBekle = tur != "ders" && tur != "mac";
            bool kotu = acik ? !kuyruk || (yolBekle && yol == 0) : kuyruk || yol > 0; if (kotu) aiSorun++;
            var s = root.match != null ? root.match.s : null;
            rap.AppendLine(ad + " · topun arkası " + (kuyruk ? "çizili" : "yok") + " · yol noktası " + yol + (s != null ? " · top " + s.from + " " + s.type + " t " + s.t.ToString("F2") : " · top yok") + (kotu ? " SORUN" : ""));
        }
        IEnumerator AiPause(string ad)
        {
            yield return Cek(ad); aiKare++; float dip = root.HudKatman.PauseDip, sinir = Screen.height - Guvenli.alt; bool kotu = dip > sinir + .5f; if (kotu) aiSorun++;
            rap.AppendLine(ad + " · son düğme altı " + dip.ToString("F0") + " / " + sinir.ToString("F0") + (kotu ? " TAŞIYOR SORUN" : ""));
        }
    }
}
