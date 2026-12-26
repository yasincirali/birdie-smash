// Önce karesi: ana sürümün Nasıl oynanır sayfası, Antrenman'ı ve ilk oynanışı (karşılaştırma videosu; birleştirilmez).
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok { public void NasilTurAc() { SayfaAc(Gezinti.NASIL); } public void SayfaKaydirTur(float oran) { var sv = sayfa != null ? UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(sayfa) : null; if (sv != null) sv.verticalScroller.value = sv.verticalScroller.highValue * oran; } }
    public partial class EkranTuru
    {
        int ogNo; float ogBek;
        IEnumerator OgKare(string ad)
        {
            yield return new WaitForEndOfFrame(); int W = Screen.width, H = Screen.height; var t = new Texture2D(W, H, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, "og_" + ad + "_" + ogNo++.ToString("000") + ".jpg"), t.EncodeToJPG(92)); Destroy(t);
        }
        void OgEski(Match M)
        {
            var a = M.OgrA(); if (a == null) return; if (a.bilgi != null) { ogBek += SabitDt; if (ogBek > 2) { ogBek = 0; M.OgrBilgiGec(); } return; } string k = M.OgrIstenen(a);
            if (a.servis != null) { if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { ogBek += SabitDt; if (ogBek > 2.2f) { ogBek = 0; M.SwipeServe(0, -100, k == "kisa" ? .4f : 2f); } } return; }
            if (M.ogr.dur) { ogBek += SabitDt; if (ogBek < 2.2f) return; ogBek = 0; } else { ogBek = 0; if (!(M.s != null && M.s.from == "op" && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f)) return; }
            M.SwipeShot(new SwipeInput { dx = 0, dy = -180, speed = k == "smash" ? 2.4f : k == "drop" ? .4f : 1.1f, R = 40, side = 1 });
        }
        IEnumerator OgreticiTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) yield break; for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.saha = "salon"; Ayar.kariyerModu = false; root.ModelDegisti(); root.SahaDegisti(); Guvenli.sol = Guvenli.sag = 0; Guvenli.test = true; Guvenli.ust = 94; Guvenli.alt = 68; SabitDt = HudDt = Time.captureDeltaTime = 1f / 30;
            yield return Boyut(780, 1690);
            ui.NasilTurAc(); yield return Bekle(10); yield return Cek("eski_nasil"); for (int i = 0; i < 90; i++) { ui.SayfaKaydirTur(i / 90f); yield return OgKare("eskinasil"); yield return null; } ui.Geri(); yield return Bekle(3);
            ui.AntrenmanAc(); yield return Bekle(10); yield return Cek("eski_antrenman"); ui.Geri(); yield return Bekle(3);
            Ayar.antrenman = false; ogNo = 0; root.StartMatch(true, true, false); root.geriT = 0; var M = root.match; for (int i = 0; i < 1200 && root.match == M && !M.ogr.macaGec; i++) { OgEski(M); yield return OgKare("eskiilk"); yield return null; }
            root.AnaMenu(); SabitDt = HudDt = 0; Time.captureDeltaTime = 0; Guvenli.test = false;
        }
    }
}
