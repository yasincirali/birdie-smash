// Görsel sonuç kartı, anlık tekrar ve patron girişi kareleri (2026-12-20, `ekran/kisa-tekrar-*` dalı, `-bskip tekrar`; öneri belgesi
// #4, #9, #11, yasin "Hepsine başla"). Doğrulama kanıtı: PR'a giden kareler ve tekrar.txt.
//  1. Sonuç kartı: Tur 1 finali 21–17 kazanılmış sayılır (EkranBitir), maç sonu kartı Paylaş simgesiyle çekilir, sonra kartın
//     kendisi Türkçe ve Japonca PNG olarak (sonuc_karti_<dil>.png, 1080 × 1350) yazılır. Paylaş sayfası açılmaz (iOS değil).
//  2. Anlık tekrar: GameRoot.TekrarZorla ile kazandığın her sayıda tetiklenir (bot oynar); her vuruş türünden (smaç, sıçrayarak,
//     file önü, ralli) bir kez altı kare, ilk tekrar bitince canlı oyuna dönüş karesi. Tampon düğüm sayısı ve süre rapora.
//  3. Patron girişi: Tur 2 finali ilk kez (yürüyüş + VS kartı, dört kare) ve ikinci kez (kısa sürüm, bir kare).
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        // Maç sonu sevincinin çekimleri (2026-12-22): kazandığın maç dört sahada, tur şampiyonluğu, online'da rakibin galibiyeti, çevrimdışı kayıp.
        // Kareler süreye değil çekime göre alınır (CI'da kare yavaş): her çekimin başı ve biraz sonrası.
        IEnumerator SevincCekimleri(StringBuilder sb)
        {
            var eski = Ayar.ilerleme; bool km = Ayar.kariyerModu; string saha0 = Ayar.saha;
            foreach (var ad in new[] { "salon", "sokak" })
            {
                bool samp = ad == "sampiyon", rakip = ad == "online_rakip", kayip = ad == "kayip" || rakip; Ayar.saha = samp || kayip ? "salon" : ad;
                if (samp) { var q = new Ilerleme(); for (int b = 0; b < 5; b++) q.tur[0][b] = 1; Ayar.ilerleme = q; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 5); } else { Ayar.kariyerModu = false; Ayar.kariyerSecim = -1; }
                root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4) yield return null; }
                var M = root.match; if (rakip) root.EkranOnlineDans(true); M.sc[0] = kayip ? 7 : 11; M.sc[1] = kayip ? 11 : 7; M.matchDone = true; M.between = true; M.betweenT = 1.4f;
                float ts = Time.realtimeSinceStartup; int son = -1, n = 0; bool kart = false;
                while (Time.realtimeSinceStartup - ts < 40)
                {
                    int c = root.ZaferCekimNo; if (c != son) { son = c; yield return Bekle(2); yield return Cek("sevinc_" + ad + "_c" + c); sb.AppendLine("sevinç " + ad + " · çekim " + c + " · yakın uç " + CourtView.YakinUcAcik + " · ekran " + root.ekran); n = 0; continue; }
                    if (++n == 14) yield return Cek("sevinc_" + ad + "_c" + c + "_b");
                    if (rakip && c == 2 && n > 40) root.EkranOnlineDans(false);
                    if (root.ekran == Ekran.Bitti && !kart && n > 60) { kart = true; yield return Cek("sevinc_" + ad + "_kart"); sb.AppendLine("sevinç " + ad + " · kart · " + (Time.realtimeSinceStartup - ts).ToString("F1") + " sn"); break; }
                    yield return null;
                }
                root.EkranOnlineDans(false); root.AnaMenu(); yield return Bekle(10); if (CourtView.YakinUcAcik) sb.AppendLine("  HATA: menüde yakın uç açık");
            }
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1; Ayar.saha = saha0; root.SahaDegisti();
        }
        // Tur botu rastgele vurduğu için smaç, sıçrama ve file önü sayıları seyrekti. Yalnız turda: enerji dolu tutulur, tepeden top sert
        // vurulur; henüz görülmeyen türden vuruşumda rakip uzak köşede donar, sayı benim olur. Skor maçı bitirmesin diye 5'te tutulur.
        float botVurus = .2f; readonly StringBuilder smacGunluk = new StringBuilder();
        void TekrarAvi(System.Collections.Generic.HashSet<string> gorulen)
        {
            var M = root.match; if (M == null) return; M.energy = gorulen.Contains("Sicrama") ? 0 : 1; if (M.sc[0] > 5) M.sc[0] = 5; if (M.sc[1] > 5) M.sc[1] = 5;
            Reach R; bool ulas = M.ReachInfo(out R); SabitDt = ulas || (M.s != null && M.s.from == "me") || M.between ? 1f / 60 : 0;   // vuruşumun çevresi telefondaki gibi 60 Hz kaydedilir
            botVurus = !gorulen.Contains("Sicrama") || !gorulen.Contains("Smac") ? 0 : .2f;   // smaç aranırken yalnız sert vurulur: tepeden smaç, alttan derin karşılama
            if (ulas && rng.NextDouble() < .12) M.SwipeShot(new SwipeInput { dx = (float)(rng.NextDouble() * 120 - 60), dy = -260, speed = 2.4f, R = 40, dist = 8, side = 1 });
            var s = M.s; bool smacYok = !gorulen.Contains("Sicrama") || !gorulen.Contains("Smac");
            if (smacYok && M.icpt != null && M.icpt.who == "op") { M.icpt.kill = false; M.icpt.imza = null; M.icpt.opType = M.icpt.overhead ? "clear" : "lift"; }   // rakip derine havaya atsın ki tepeden vuruş gelsin (r534: dört sayı da file önündeydi)
            {
                PlayerView pv = root.TaniBen; if (pv != null && s != null && (s.from == "op" && s.t > .3f || s.from == "me" && s.t < .5f))
                { Vector3 k = pv.TaniKafa, tp = Kit.W(s.x, s.y, s.z); smacGunluk.AppendLine("canli " + Time.frameCount + " " + s.from + " " + (s.vurus ?? s.type) + " t " + s.t.ToString("F3") + " klip " + pv.TaniKlip + " faz " + pv.TaniFaz.ToString("F3") + " sw " + M.me.sw.ToString("F2") + " don " + M.freeze.ToString("F2") + " jump " + M.me.jump.ToString("F2") + " prepT " + M.me.prepT.ToString("F2") + " kafa " + k.ToString("F2") + " top " + tp.ToString("F2") + " ara " + (k - tp).magnitude.ToString("F2") + " uzanW " + pv.TaniUzanW.ToString("F2") + " once " + pv.TaniUzanOnce.ToString("F2") + " sonra " + pv.TaniUzanSonra.ToString("F2")); }
            }
            if (s == null || s.from != "me") return; string t = s.vurus ?? s.type;
            string tur = t == "jump" ? "Sicrama" : t == "smash" ? "Smac" : t == "kill" || ((t == "drop" || t == "block") && M.me.y < Court.NET + 2.6f && M.me.y > Court.NET - 2.6f) ? "FileOnu" : null;
            if (tur == null || gorulen.Contains(tur)) return;
            float dx = s.landPred != null ? s.landPred.x : Court.MID; M.op.x = dx < Court.MID ? Court.CW - .6f : .6f; M.op.stun = 1;
        }
        IEnumerator TekrarTuru()
        {
            var sb = new StringBuilder("=== sonuç kartı, anlık tekrar, patron girişi (ekran/kisa-tekrar)\n");
            yield return Cek("00_ilk_kare");
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti();
            var eski = Ayar.ilerleme; bool km = Ayar.kariyerModu;
            // ---- 1. sonuç kartı ----
            foreach (var dl in new string[0])
            {
                Ayar.dil = dl; var q = new Ilerleme(); for (int b = 0; b < 5; b++) q.tur[0][b] = 1; Ayar.ilerleme = q;
                Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 5);
                root.StartMatch(false, false, false); botAcik = false; yield return Bekle(20);
                var M = root.match; M.sc[0] = 21; M.sc[1] = 17; M.maxRally = 14; M.enHizliSmac = 287; M.matchDone = true; root.EkranBitir(true);   // r460: matchDone olmadan Paylaş simgesi çizilmiyordu (gerçek maçta hep true)
                yield return Bekle(10); { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4) yield return null; }
                yield return Cek("kart_mac_sonu_" + dl);
                sb.AppendLine(dl + ": paylaşım anı " + (root.PaylasAn ?? "yok") + " · rakip " + M.RakipAd(false));
                string yol = Path.Combine(dir, "sonuc_karti_" + dl + ".png"), sonuc = null; bool bitti = false;
                var v = root.PaylasVeri(); yield return SonucKarti.Ciz(v, yol, y => { sonuc = y; bitti = true; });
                sb.AppendLine(dl + ": kart " + (bitti && sonuc != null ? Path.GetFileName(sonuc) + " " + new FileInfo(sonuc).Length + " bayt" : "YAZILMADI"));
                root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.dil = "tr"; Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
            File.WriteAllText(Path.Combine(dir, "tekrar.txt"), sb.ToString());
            // ---- 2. anlık tekrar ----
            GameRoot.TekrarZorla = true; root.StartMatch(false, false, false); botAcik = true;
            {   // 2026-12-22 yayın kurgusu: her vuruş türünden bir tekrar (en çok 14 tekrar, 900 sn; r510: 300 sn'de yalnız ralli geldi, artık TekrarAvi eksik türe sayı kazandırır); silme, iki çekimin başı ve sonu
                float t0 = Time.realtimeSinceStartup; var gorulen = new System.Collections.Generic.HashSet<string>(); int say = 0;
                while (say < 14 && gorulen.Count < 3 && Time.realtimeSinceStartup - t0 < 900)
                {
                    while (!root.TekrarAktif && root.ekran == Ekran.Oyun && Time.realtimeSinceStartup - t0 < 900) { TekrarAvi(gorulen); yield return null; }
                    SabitDt = 0; if (!root.TekrarAktif) break; say++;
                    string tani = root.TekrarTani, tur = tani.Split(' ')[0]; bool yeni = gorulen.Add(tur);
                    sb.AppendLine("tekrar " + say + ": " + tur + " · neden " + root.TekrarNeden + " · ralli " + root.TekrarRalli + " · skor " + root.match.sc[0] + "–" + root.match.sc[1] + (yeni ? "" : " · görüldü, kare yok"));
                    if (!yeni) root.TekrarAtla();
                    else
                    {
                        // 2026-12-23 ağır çekim videosu (yalnız ekran dalı): tekrarın her karesi, 30 kare/sn sabit adım, v_<tür>_0000.jpg
                        SabitDt = 1e-6f; yield return Boyut(585, 1267); SabitDt = 1f / 30; float t1 = Time.realtimeSinceStartup; int n = 0, boyNo = 0; float[] boyAn = { .31f, .5f, .8f };
                        while (root.TekrarAktif && n < 200 && Time.realtimeSinceStartup - t1 < 400)
                        {
                            yield return new WaitForEndOfFrame(); if (!root.TekrarAktif) break;
                            var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
                            File.WriteAllBytes(Path.Combine(dir, "v_" + tur + "_" + n.ToString("D4") + ".jpg"), t.EncodeToJPG(90)); Destroy(t); sb.AppendLine("  kare " + n + ": " + root.HudKatman.TekrarTani); n++; yield return null;
                            if (boyNo < boyAn.Length && root.TekrarAktif && root.TekrarIlerleme >= boyAn[boyNo])
                            {   // aynı an üç ekran boyunda: en küçük iPhone, Pro Max, büyük iPad (zaman durur)
                                SabitDt = 1e-6f; foreach (var (w, h) in new[] { (320, 568), (440, 956), (1024, 1366) }) { yield return Boyut(w, h); yield return Cek("boy_" + tur + "_" + boyNo + "_" + w + "x" + h); }
                                yield return Boyut(585, 1267); SabitDt = 1f / 30; boyNo++;
                            }
                        }
                        SabitDt = 1e-6f; yield return Boyut(390, 845); SabitDt = 0; sb.AppendLine("  video " + tur + " · " + n + " kare · " + (Time.realtimeSinceStartup - t1).ToString("F0") + " sn");
                    }
                    float t2 = Time.realtimeSinceStartup; while (root.TekrarAktif && Time.realtimeSinceStartup - t2 < 60) yield return null;
                    if (say == 1) { yield return Bekle(3); yield return Cek("tekrar_sonra_canli"); }
                    sb.AppendLine("  tekrar bitti · maç sürüyor " + (root.ekran == Ekran.Oyun));
                }
                if (say == 0) sb.AppendLine("tekrar: 900 sn'de tetiklenmedi (skor " + root.match.sc[0] + "–" + root.match.sc[1] + ")");
            }
            SabitDt = 0; botVurus = .2f; botAcik = false; GameRoot.TekrarZorla = false; root.AnaMenu(); yield return Bekle(10);
            File.WriteAllText(Path.Combine(dir, "tekrar.txt"), sb.ToString());
            File.WriteAllText(Path.Combine(dir, "smac_gunluk.txt"), smacGunluk.ToString());
            yield return SevincCekimleri(sb); File.WriteAllText(Path.Combine(dir, "tekrar.txt"), sb.ToString());
            // ---- 3. patron girişi ----
            if (File.Exists("/yok"))
            {
                var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
                Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(1, 5);
                string gor = PlayerPrefs.GetString("tuytop_rakip_giris", ""); PlayerPrefs.DeleteKey("tuytop_rakip_giris");
                for (int tur = 0; tur < 2; tur++)
                {
                    GameRoot.geriKapali = false; root.StartMatch(false, false, false); GameRoot.geriKapali = true; botAcik = false;
                    sb.AppendLine((tur == 0 ? "patron ilk kez" : "patron ikinci kez") + ": giriş " + root.GirisSure.ToString("F2") + " sn · yürüyüş " + root.PatronYuruyor + " · final " + root.PatronFinal);
                    float[] ts = tur == 0 ? new[] { .3f, .9f, 1.6f, root.GirisSure - .5f } : new[] { .7f };
                    int n = 0;
                    foreach (var t in ts)
                    {
                        int k = 0; while (k++ < 400 && root.girisT > 0 && root.GirisSure - root.girisT < t) yield return null;
                        if (root.girisT <= 0) { sb.AppendLine("  giriş erken bitti"); break; }
                        yield return Cek((tur == 0 ? "patron_" : "patron_kisa_") + (++n)); sb.AppendLine("  kare " + n + " t " + (root.GirisSure - root.girisT).ToString("F2") + " · " + root.HudKatman.VsTani);
                    }
                    root.GirisAtla(); yield return Bekle(5); root.AnaMenu(); yield return Bekle(10);
                }
                PlayerPrefs.SetString("tuytop_rakip_giris", gor); Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
            }
            File.WriteAllText(Path.Combine(dir, "tekrar.txt"), sb.ToString());
            rap.Append(sb);
        }
    }
}
