// Katı cisim turu (2026-12-28, yasin: "maç sonu sevincinde raket skinler ve oyuncunun vücudu katı obje olarak görmeliyiz. Zemin file vb
// aralarında geçiş olmamalı"). `ekran/kisa-kati-*` dalı → `-bskip kati`: gerçek maç, maçı bitiren vuruş, yakın çekim ve kart; seçili sevinç,
// karakter ve eşyalarla. Aynı tur eski ve yeni kodda koşulur, videolar yan yana konur.
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        class KtSahne { public string ad, sevinc, model = "oyuncak", sapka, sirt, kol; public bool solak, file; }
        static readonly KtSahne[] KT = {
            new KtSahne { ad = "kulak", sevinc = "kulak" }, new KtSahne { ad = "file_kivir", sevinc = "kivir", file = true }, new KtSahne { ad = "helikopter", sevinc = "helikopter", sapka = "buyucu" },
            new KtSahne { ad = "kedi_esne", sevinc = "esne", model = "kedi", kol = "kalkan" }, new KtSahne { ad = "tuycuk_aglak", sevinc = "aglak", model = "tuycuk" }, new KtSahne { ad = "solak_disko", sevinc = "disko", sirt = "melek_kanat", solak = true } };
        // Bütün maç sonu sevinçleri tek maçta (2026-12-28, yasin: "Sadece tavuk değil tümü incelenmeli"): `ekran/kisa-kati26-*`. Maç bir kez biter, yakın çekim açık
        // tutulur; her sevinç oyundaki süresiyle (bir tam tur, 2,4 sn) ve oyundaki kamera yürüyüşüyle baştan oynar. s26_<sıra>_<id>.mp4, saniyede 30 kare.
        IEnumerator Kati26()
        {
            const BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic; var G = typeof(GameRoot); var P = typeof(PlayerView); FieldInfo zT = G.GetField("zaferT", B), zT2 = G.GetField("zaferT2", B), sId = P.GetField("sevId", B), sT = P.GetField("sevT", B), sD = P.GetField("sevDongu", B);
            var o = AK_SEVINC; Ayar.kariyerModu = false; Ayar.kariyerSecim = -1; botAcik = false; root.Oyna(); yield return null; { float t = Time.realtimeSinceStartup; while (root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t < 60) yield return null; }
            root.GirisAtla(); yield return Bekle(20); var M = root.match; float N = Court.NET, O = Court.MID; Random.InitState(7); SabitDt = HudDt = Time.captureDeltaTime = 1f / 30;
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; M.sc[0] = M.target - 1; M.sc[1] = M.target - 4; M.wait = 999; M.freeze = 0; yield return Bekle(20);
            M.me.x = O; M.me.y = N + 3.4f; M.op.x = O; M.op.y = N - 3.4f; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; M.events.Clear(); yield return Bekle(12); EfUcur(M, "op", "clear", O + .3f, N - 5.2f, 2.3f, O + .35f, N + 5.2f, true, .95f);
            var I = M.icpt; if (I == null) { rap.AppendLine("kati26: plan yok"); yield break; } M.me.x = I.x + .45f * M.me.el; M.me.y = I.y + .15f; var top = M.s; bool vurdu = false; int n = 0;
            while (n++ < 900 && root.ZaferCekimNo != 1)
            {
                if (!vurdu && M.s == top && M.icpt != null && top.t >= M.icpt.t - .017f) vurdu = M.SwipeShot(o.sw); if (vurdu && !M.between && !M.matchDone) { M.op.x = O - 2.2f; M.op.y = N - 5.4f; M.op.stun = 1; if (M.icpt != null && M.icpt.who == "op") M.icpt.leave = true; }
                yield return null; HzKor();
            }
            var me = AK_ME.GetValue(root) as PlayerView; rap.AppendLine("kati26: çekim " + root.ZaferCekimNo + " skor " + M.sc[0] + "–" + M.sc[1]); if (root.ZaferCekimNo != 1 || me == null) yield break;
            for (int i = 0; i < 45; i++) { M.betweenT = .5f; zT.SetValue(root, 1f); zT2.SetValue(root, 0f); yield return null; HzKor(); }   // vuruşun sonu ve ağır çekim biter
            int no = 0;
            foreach (var u in Kozmetik.Liste(Kozmetik.MAC_SONU))
            {
                string id = u.id, ad = "s26_" + (no++).ToString("00") + "_" + id; sId.SetValue(me, id); sT.SetValue(me, 0f); sD.SetValue(me, true); zT2.SetValue(root, 0f); adim = "kati26 " + id; akNo = 0;
                for (int i = 0; i < 74; i++) { M.betweenT = .5f; zT.SetValue(root, 1f); yield return null; yield return AkisKare(ad); akNo++; }
                rap.AppendLine(ad + " · " + u.ad + " · " + akNo + " kare · çekim " + root.ZaferCekimNo); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            SabitDt = HudDt = 0; Time.captureDeltaTime = 0; root.AnaMenu(); yield return Bekle(12);
        }
        IEnumerator KatiTuru()
        {
            bool s0 = Ayar.solak; string m0 = Ayar.model; var koz = new System.Collections.Generic.Dictionary<string, string>(Ayar.KOZ);
            foreach (var k in KT)
            {
                if (!Ayar.ModelVar(k.model)) { rap.AppendLine(k.ad + ": model yok"); continue; }
                Ayar.solak = k.solak; Ayar.KOZ[Kozmetik.MAC_SONU] = k.sevinc; Ayar.KOZ[Kozmetik.SAPKA] = k.sapka ?? Kozmetik.Varsayilan(Kozmetik.SAPKA); Ayar.KOZ[Kozmetik.SIRT] = k.sirt ?? Kozmetik.Varsayilan(Kozmetik.SIRT); Ayar.KOZ[Kozmetik.KOL] = k.kol ?? Kozmetik.Varsayilan(Kozmetik.KOL);
                if (Ayar.model != k.model) { Ayar.model = k.model; root.ModelDegisti(); }
                root.GorunumDegisti(); adim = "kati " + k.ad;
                yield return AkisOlay(new AkOlay { ad = "kati_" + k.ad, besle = k.file ? "yuksek_file" : "ust", sw = k.file ? EfSw(-150, 2.2f, 24) : EfSw(-200, 2.3f, 24), son = true }, "kati_" + k.ad + " 9 video", true);
            }
            Ayar.KOZ.Clear(); foreach (var q in koz) Ayar.KOZ[q.Key] = q.Value; Ayar.solak = s0; Ayar.model = m0; root.ModelDegisti(); root.GorunumDegisti();
        }
    }
}
