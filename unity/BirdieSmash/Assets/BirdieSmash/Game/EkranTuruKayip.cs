// Ekran turu: kayıp kartı (2026-12-28, yasin: "Kaybetme kısmı da tekrar oynatmaya isteklenfşrmeli."). `ekran/kisa-kayip-*` → `-bskip kayip`.
// On üç boyda dört hâl: kariyer kaybı (neden, çare, geçen sefere göre ilerleme, sandık 9/12), seviye atlanan kayıp, dereceli online kayıp,
// karttan açılan antrenmanın sonucu ("Rövanşa dön"). Ayrıca dokuz dil, Büyük yazı, kupaya 1 galibiyet, yarısı bitmemiş hedef (satır yok) ve
// oyuncunun seçtiği hedef eşya. Rapor satırında kartın tanısı (TAŞIYOR varsa) ve sözleri. Eski sürümün kareleri için aynı dosya ana dala da
// konabilir: yeni üyelere yalnız adla dokunur. Örnek kayıtlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static string KpAlan(object o, string ad) { var f = o.GetType().GetField(ad); return f == null ? "-" : (f.GetValue(o) as string) ?? "yok"; }
        IEnumerator KayipTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("kayip: menü yok"); yield break; }
            var g = Ayar.gear; string[] anah = { Ayar.KARNE, Ayar.KARNE_SON, OdulluReklam.ANAHTAR, Hedef.ANAHTAR }; var eski = new Dictionary<string, string>();
            foreach (var k in anah) if (PlayerPrefs.HasKey(k)) eski[k] = PlayerPrefs.GetString(k);
            string d0 = Ayar.dil, y0 = Ayar.yazi; bool km0 = Ayar.kariyerModu; var ilr0 = Ayar.ilerleme; int tuy0 = g.eko.tuy, xp0 = g.eko.xp, gorev0 = Ayar.gorev, w0 = Ayar.wins, z0 = Ayar.zorluk, yw = Screen.width, yh = Screen.height;
            var acik0 = new HashSet<string>(g.eko.acik); Ayar.antrenman = true; Ayar.wins = 6; Ayar.zorluk = 1; ReklamHazirTest = false; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            g.eko.acik.RemoveWhere(x => x.StartsWith(GorevSandik.BAS_ONEK) || x.StartsWith(GorevSandik.ACILAN_ONEK)); g.eko.acik.Add(GorevSandik.BAS_ONEK + "0");
            string hk = null, hi = null; foreach (var kt in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.SIRT }) { foreach (var o in Kozmetik.Liste(kt)) if (o.fiyat >= 200 && !Kozmetik.Sahip(g, kt, o.id)) { hk = kt; hi = o.id; break; } if (hi != null) break; }
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var isler = new List<KeyValuePair<Vector4, string[]>>();   // boy → hâl, dil, yazı
            System.Action<Vector4, string, string, string> ekle = (b, h, d, y) => isler.Add(new KeyValuePair<Vector4, string[]>(b, new[] { h, d, y }));
            foreach (var b in boylar) { foreach (var h in new[] { "kariyer", "seviye", "online", "dril" }) ekle(b, h, "tr", "") ; if (b.x == 320 || b.x == 402 || b.x == 744) foreach (var d in new[] { "en", "da", "id", "ms", "ja", "ko", "zh", "th" }) ekle(b, "kariyer", d, ""); if (b.x == 320 || b.x == 402) { ekle(b, "kariyer", "en", "buyuk"); ekle(b, "kariyer", "da", "buyuk"); ekle(b, "seviye", "en", "buyuk"); ekle(b, "dril", "da", ""); ekle(b, "smac", "en", ""); } if (b.x == 402) foreach (var h in new[] { "kupa", "uzak", "esya", "hizli" }) ekle(b, h, "tr", ""); }
            if (Kahraman.BenimHazir(Kahraman.Poz.Kayip) == null) Kahraman.Benim(Kahraman.Poz.Kayip);   // menüde ısınan resim: tur menüde beklemiyor, ilk kareler oyuncusuz çıkıyordu
            int kare = 0, tasan = 0; var tasanlar = new System.Text.StringBuilder();
            foreach (var j in isler)
            {
                var b = j.Key; string h = j.Value[0], dl = j.Value[1], yz = j.Value[2]; int bw = (int)b.x, bh = (int)b.y; Guvenli.ust = b.z; Guvenli.alt = b.w;
                if (Screen.width != bw || Screen.height != bh) { yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("kayip " + bw + "x" + bh + " pencere istenen boyda açılmadı"); continue; } }
                Ayar.dil = dl; Ayar.yazi = yz != "" ? yz : y0; PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR); Ayar.HedefYaz(null, null); g.eko.tuy = 60;
                g.eko.xp = 0; for (int L_ = 1; L_ < 9; L_++) g.eko.xp += Gear.SvEsik(L_); g.eko.xp += h == "seviye" ? Gear.SvEsik(9) - 5 : 90;   // Sv 9; "seviye": maçın XP'si seviye atlatır
                Ayar.gorev = h == "uzak" ? 3 : 9; if (h == "esya" && hi != null) Ayar.HedefYaz(hk, hi);
                int bas = h == "kupa" ? 5 : 1; var q = new Ilerleme(); for (int i = 0; i < bas; i++) q.tur[0][i] = 7; Ayar.ilerleme = q; Ayar.kariyerModu = h != "hizli"; Ayar.kariyerSecim = Ayar.kariyerModu ? KariyerVeri.Global(0, bas) : -1;
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, false); botAcik = false; { float t1 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeKapali && Time.realtimeSinceStartup - t1 < 15) yield return null; }
                string ka = Ayar.KarneAnahtar(root.match.stil); PlayerPrefs.SetString(Ayar.KARNE, ka + ":0:1"); int hedefS = root.match.target;
                PlayerPrefs.SetString(Ayar.KARNE_SON, ka + ":" + (hedefS >= 11 ? "4-11" : "1-5"));
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 3.5f) yield return null; }   // rakip kartı kalksın
                var m = root.match; m.sc[0] = hedefS - 2; m.sc[1] = hedefS; if (h == "smac") m.rakipSmacSayi = 4; else m.kacan["drop"] = 3;
                if (h == "online") { root.EkranDereceli(false, LigAni.Kur(true, 875, new LigDurum { kupa = 861, taban = 700, mac = 20 }, -14), "Nova"); } else root.EkranBitir(false);
                if (h == "dril")
                {
                    yield return Bekle(30); root.SendMessage("KayipDril", "drop", SendMessageOptions.DontRequireReceiver); { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 30 && (root.ekran != Ekran.Oyun || root.HudKatman.PerdeKapali)) yield return null; }
                    yield return Bekle(20); if (root.mod == Mod.Dril) { root.match.ogr.isabet = 7; root.match.ogr.dene = 12; root.DrilBitir(); float t2 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t2 < 30 && root.ekran != Ekran.Bitti) yield return null; }
                }
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 16f) yield return null; }
                string ad = "kayip_" + h + "_" + bw + "x" + bh + "_" + dl + (yz != "" ? "_" + yz : ""), tani = root.HudKatman != null ? root.HudKatman.SonucTani ?? "" : "hud yok"; yield return Cek(ad); kare++;
                if (tani.Contains("TAŞIYOR")) { tasan++; tasanlar.Append(" " + ad); }
                rap.AppendLine(ad + " · " + tani + " · neden: " + KpAlan(root, "bittiNeden") + " · çare: " + KpAlan(root, "bittiCare") + " · hedef: " + KpAlan(root, "bittiHedef") + " · alt not: " + (root.bittiAltNot ?? "yok") + " · ders: " + (root.bittiDril ?? "yok") + " · düğme: " + root.bittiDugme);
            }
            rap.AppendLine("kayıp kartı özet · " + kare + " kare · " + tasan + " taşan" + tasanlar);
            foreach (var k in anah) { if (eski.ContainsKey(k)) PlayerPrefs.SetString(k, eski[k]); else PlayerPrefs.DeleteKey(k); }
            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.gorev = gorev0; Ayar.wins = w0; Ayar.zorluk = z0; Ayar.dil = d0; Ayar.yazi = y0; Ayar.kariyerModu = km0; Ayar.ilerleme = ilr0; Ayar.kariyerSecim = -1; Guvenli.test = false;
            yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
