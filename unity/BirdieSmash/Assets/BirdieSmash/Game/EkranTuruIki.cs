// Ekran turu: iki oyuncu, gerçek ağ (2026-12-27). `ekran/kisa-iki-*` → aynı makinede iki ayrı oyuncu süreci, `-bskip iki`; rol ortam değişkeninden
// (BS_ROL=kur | katil), ortak klasör BS_ORTAK. Kurucu kodlu oda açar, öteki kodu ortak klasörden okuyup katılır: Relay, selamlaşma, kartlar, "Rakip
// bulundu" anı, maçın başlaması ve paketlerin akışı gerçek. Dereceli arama denenmez: canlı havuzda gerçek bir oyuncuyla eşleşirdi. Kupa değişmez.
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok { public bool TaniBulundu { get { return slBulundu; } } }

    public partial class EkranTuru
    {
        IEnumerator IkiTuru()
        {
            string rol = System.Environment.GetEnvironmentVariable("BS_ROL") ?? "kur", ortak = System.Environment.GetEnvironmentVariable("BS_ORTAK") ?? dir, on = "iki_" + rol + "_"; bool kur = rol == "kur"; var ui = root.ui; float t0 = Time.realtimeSinceStartup;
            System.Action<string> yaz = s => { rap.AppendLine("iki " + rol + " · " + (Time.realtimeSinceStartup - t0).ToString("F1") + " sn · " + s); File.WriteAllText(Path.Combine(dir, "iki_" + rol + ".txt"), rap.ToString()); };
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.hareket = 0; Ayar.model = kur ? "oyuncak" : "hamambocegi"; root.ModelDegisti(); Guvenli.test = true; Guvenli.ust = 47; Guvenli.alt = 34; Guvenli.sol = Guvenli.sag = 0; ui.Kirlet();
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); ui.OnlineSekmeAc(1); ui.ArkadasAc(); yield return Bekle(30); int kupa0 = Derece.Kupa;
            string dosya = Path.Combine(ortak, "oda.txt");
            if (kur)
            {
                var g = UgsAg.OdaKur(); while (!g.IsCompleted) yield return null; if (UgsAg.kod == null) { yaz("ODA KURULAMADI · " + Ugs.hataNotu + " · " + UgsAg.hataNotu); yield break; }
                yield return Bekle(20); yield return Cek(on + "1_oda"); File.WriteAllText(dosya + ".y", UgsAg.kod); File.Move(dosya + ".y", dosya); yaz("oda hazır");
            }
            else
            {
                float b0 = Time.realtimeSinceStartup; while (!File.Exists(dosya) && Time.realtimeSinceStartup - b0 < 240) yield return null; if (!File.Exists(dosya)) { yaz("KOD GELMEDİ"); yield break; }
                var g = UgsAg.Katil(File.ReadAllText(dosya).Trim()); while (!g.IsCompleted) yield return null; yaz(UgsAg.hal == UgsAg.Hal.Hata ? "KATILAMADI · " + Ugs.hataNotu + " · " + UgsAg.hataNotu : "katıldı"); if (UgsAg.hal == UgsAg.Hal.Hata) yield break;
            }
            float s0 = Time.realtimeSinceStartup; while (!ui.TaniBulundu && Time.realtimeSinceStartup - s0 < 90) yield return null; if (!ui.TaniBulundu) { yaz("RAKİP BULUNDU ANI GELMEDİ · oturum " + (Online.oturum == null ? "yok" : Online.oturum.durum.ToString()) + " · ağ " + UgsAg.hal + " · " + UgsAg.hataNotu); yield break; }
            float bul = Time.realtimeSinceStartup; var k = Online.oturum.rakip; yaz("rakip bulundu · rakibin modeli " + (k != null ? k.model : "kart yok") + " · seviye " + (k != null ? k.seviye.ToString() : "-")); yield return new WaitForSecondsRealtime(1.2f); yield return Cek(on + "2_bulundu");
            while (!(root.ekran == Ekran.Oyun && root.match != null && root.match.uzak != null) && Time.realtimeSinceStartup - bul < 30) yield return null; if (root.match == null || root.match.uzak == null) { yaz("MAÇ BAŞLAMADI · ekran " + root.ekran); yield break; }
            yaz("maç başladı · bulundu anından " + (Time.realtimeSinceStartup - bul).ToString("F1") + " sn sonra"); botAcik = true;
            for (int i = 1; i <= 6; i++) { yield return new WaitForSecondsRealtime(10); var M = root.match; yaz("maç sürüyor · skor (ben-rakip) " + M.sc[0] + "-" + M.sc[1] + " · oturum " + (Online.oturum == null ? "yok" : Online.oturum.durum.ToString()) + " · ağ " + UgsAg.hal); yield return Cek(on + "3_mac" + i); if (Online.oturum == null || root.ekran != Ekran.Oyun) break; }
            yaz("SON · kupa değişimi " + (Derece.Kupa - kupa0) + " · ağ hatası " + (UgsAg.hataNotu ?? "yok"));
        }
    }
}
