// Uçlar ve bitişler (2026-12-22, `ekran/kisa-anatomi-*` dalı, `-bskip anatomi`). yasin: "Ayakkabılar el ayak bilekleri şort tişört
// ve bitişleri anatomiye uygun olmalı."
//  - Dört Oyuncak tipi ve yedi maskot: tam boy, boyun (duruş ve smaç), ayaklar (duruş ve vuruş), sağ el.
//  - Dolap ayakkabıları insan tiplerinde ve üç maskotta (konç/kemik uyumu Unity'nin içe aktardığı ağda da tutuyor mu).
//  - Koyu tenli Güçlü/Uzun (boyun ve ten rengi seçimi), kol gövdeye giriyor mu diye iki klip şeridi.
//  - Oyuncak ve Tüycük ile kısa bot rallisi: kare süresi (GÖRELİ, yazılım GL) ve bir maç karesi.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly string[] ANATOMI_TIP = { null, "kadin", "uzun", "guclu" };
        static readonly string[] ANATOMI_MASKOT = { "tuycuk", "kedi", "hamambocegi", "hamambocegi_erkek", "panda", "robot", "tavsan" };
        static readonly string[] ANATOMI_AYAK = { "kanvas", "cizme", "yuksek_bilek", "paten", "elf", "tavsan_patik" };

        static Vector3 KemikOrta(PlayerView pv, Vector3 yedek, bool ikisi, params string[] ad)
        {
            Vector3 t = Vector3.zero; int n = 0;
            foreach (var k in pv.GetComponentsInChildren<Transform>())
            {
                string s = k.name.ToLowerInvariant(); bool uy = false; foreach (var a in ad) if (s == a || s.EndsWith(":" + a)) uy = true;
                if (!uy) continue; t += k.position; n++; if (!ikisi) break;
            }
            return n > 0 ? t / n : yedek;
        }

        // Yalnız ekran dalı: çenenin altı dört bedende, beş duruşta, üç açıdan (önden alçak, sağ ve sol yandan alçak); açık ve koyu ten.
        IEnumerator CeneTuru()
        {
            foreach (var x in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!x.hakem && x.transform.parent == root.transform) x.gameObject.SetActive(false);
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0);
            yield return OmuzTuru(pos); if (OMUZ_TEK) { File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            foreach (var tip in new[] { "guclu", "atlet" }) for (int koyu = 0; koyu < (tip == "guclu" ? 4 : 1); koyu++)
            {
                var g = new GameObject("cene_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip }; if (koyu == 1) gor.ten = Kit.Hex("#8a5a3c"); if (koyu == 2) gor.yuz = "noel_sakal"; QualitySettings.skinWeights = koyu == 3 ? SkinWeights.FourBones : SkinWeights.TwoBones;
                var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, gor); yield return null; int no = 0;
                foreach (var (kl, f) in new[] { ("idle", .3f), ("smash", .35f), ("smash", .55f), ("jump", .5f), ("bh_arka_clear", .5f) })
                {
                    if ((koyu == 1 || koyu == 2) && no != 0 && no != 2 && no != 4) { no++; continue; }
                    pv.ShowPoz(pos, 0, kl, f); yield return null; yield return null; Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) { yp = pos + Vector3.up * 1.4f; yr = .12f; }
                    float o = Mathf.Clamp(yr / .12f, .8f, 2.2f); var yk = pv.YuzKok; Vector3 on = yk != null ? yk.forward : Vector3.forward; on.y = 0; if (on.sqrMagnitude < .01f) on = Vector3.forward; on.Normalize(); Vector3 yan = Vector3.Cross(Vector3.up, on), hd = yp + Vector3.down * .13f * o;
                    int ac = 0; foreach (var of in new[] { on * .75f, on * .5f + yan * .6f, on * .5f - yan * .6f }) { yield return YakinNokta("cene_" + tip + (koyu == 1 ? "_koyu" : koyu == 2 ? "_noelsakal" : koyu == 3 ? "_dort" : "") + "_" + no + kl + "_" + ac, hd, (of + Vector3.down * .22f) * o, 480, 480); ac++; }
                    no++;
                }
                Destroy(g); yield return null;
            }
        }

        static readonly bool OMUZ_TEK = false;
        IEnumerator OmuzTuru(Vector3 pos)
        {
            QualitySettings.skinWeights = SkinWeights.FourBones;
            foreach (var ad in new[] { "atlet", "kadin", "uzun", "guclu", "kedi", "panda", "tavsan", "robot", "tuycuk" })
            {
                bool insan = System.Array.IndexOf(new[] { "atlet", "kadin", "uzun", "guclu" }, ad) >= 0; var g = new GameObject("omuz_vitrin");
                var pv = PlayerView.Build(g.transform, insan ? "oyuncak" : ad, true, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = insan && ad != "atlet" ? ad : null }); yield return null;
                foreach (var (kl, f) in new[] { ("idle", .3f), ("smash", .55f), ("bh_arka_clear", .5f) })
                {
                    pv.ShowPoz(pos, 0, kl, f); yield return null; yield return null; Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) { yp = pos + Vector3.up * 1.4f; yr = .12f; }
                    Vector3 hd = new Vector3(yp.x * .5f + pos.x * .5f, pos.y + (yp.y - pos.y) * .78f, yp.z * .5f + pos.z * .5f); int ac = 0;
                    foreach (var of in new[] { new Vector3(.15f, .1f, 1.15f), new Vector3(-.9f, .15f, .7f), new Vector3(.1f, .25f, -1.15f) }) { yield return YakinNokta("omuz_" + ad + "_" + kl + "_" + ac, hd, of, 420, 420); ac++; }
                }
                Destroy(g); yield return null;
            }
        }

        IEnumerator AnatomiFigur(string ad, string mdl, string tip, Color? ten, string ayak, bool tam)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0);   // kort ortası: yan çizgi dışında reklam panoları ayakları örtüyordu (r511); maç figürleri AnatomiTuru'nda gizlenir
            var g = new GameObject("anatomi_vitrin");
            var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, ten = ten, ayak = ayak };
            var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"), false, gor); yield return null;
            pv.ShowStatic(pos, 0, 0); yield return null; yield return null;
            Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) { yp = pos + Vector3.up * 1.4f; yr = .12f; }
            float o = Mathf.Clamp(yr / .12f, .8f, 2.2f);
            Vector3 ay = KemikOrta(pv, pos + Vector3.up * .08f, true, "foot_l", "foot_r", "leftfoot", "rightfoot"); ay.y = pos.y + .13f;
            if (ayak != null) { yield return YakinNokta(ad + "_ayakkabi_" + ayak, ay, new Vector3(.75f, .35f, .95f), 480, 400); }
            if (tam)
            {
                yield return YakinNokta(ad + "_1_tam", pos + Vector3.up * .85f, new Vector3(.9f, .25f, 2.6f), 480, 640);
                yield return YakinNokta(ad + "_2_arka", pos + Vector3.up * .85f, new Vector3(-.9f, .25f, -2.6f), 480, 640);
                yield return YakinNokta(ad + "_3_boyun", yp + Vector3.down * .17f * o, new Vector3(.25f, .06f, .75f) * o, 480, 480);
                yield return YakinNokta(ad + "_4_ayak", ay, new Vector3(.75f, .35f, .95f), 480, 400);
                yield return YakinNokta(ad + "_9_alin", yp + Vector3.up * .08f * o, new Vector3(-.55f, .2f, .9f) * o, 480, 480);   // raket önünü kapatmasın diye soldan; saç, yenilenen boyun ve başta alına oturuyor mu
                Vector3 el = KemikOrta(pv, pos + Vector3.up * .9f, false, "hand_r", "righthand");
                yield return YakinNokta(ad + "_5_el", el, new Vector3(.45f, .15f, .6f), 480, 480);
                pv.ShowPoz(pos, 0, "smash", .55f); yield return null; if (!pv.YuzNokta(out yp, out yr)) yp = pos + Vector3.up * 1.4f;
                yield return YakinNokta(ad + "_6_boyun_smac", yp + Vector3.down * .17f * o, new Vector3(.25f, .06f, .85f) * o, 480, 480);
                foreach (var kl in new[] { "bh_arka_clear", "lunge" })
                {
                    pv.ShowPoz(pos, 0, kl, .5f); yield return null;
                    yield return YakinNokta(ad + "_7_" + kl, pos + Vector3.up * .8f, new Vector3(1.6f, .3f, 2.3f), 480, 640);
                    yield return YakinNokta(ad + "_8_" + kl + "_arka", pos + Vector3.up * .8f, new Vector3(-1.6f, .3f, -2.3f), 480, 640);
                }
                rap.AppendLine("anatomi " + ad + " · yüz " + yr.ToString("F3") + " · baş itme " + (pv.GirmeTani * 100).ToString("F1") + " cm");
            }
            Destroy(g); yield return null;
        }

        // Yeni saçlar yenilenen boyun ve yakayla: önden alın, arkadan ense (saç oyunda PlayerView.SacOturt ile oturur).
        IEnumerator AnatomiSac(string ad, string tip, string sac, string sapka = null, string yuz = null, string biyik = null)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("anatomi_sac");
            var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sacModel = sac, sapka = sapka, yuz = yuz, biyik = biyik };
            var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, gor); yield return null;
            pv.ShowStatic(pos, 0, 0); yield return null; yield return null;
            Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) { yp = pos + Vector3.up * 1.4f; yr = .24f; }
            if (sapka != null) sac += "_" + sapka;
            yield return YakinNokta(ad + "_sac_" + sac + "_on", yp, new Vector3(-.75f, .2f, 1.3f), 420, 420);
            yield return YakinNokta(ad + "_sac_" + sac + "_ense", yp + Vector3.down * .1f, new Vector3(-.6f, .15f, -1.5f), 420, 420);
            Destroy(g); yield return null;
        }

        IEnumerator AnatomiTuru()
        {
            yield return Cek("00_ilk_kare");
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { gizli.Add(pv.gameObject); pv.gameObject.SetActive(false); }
            foreach (var t in ANATOMI_TIP) yield return AnatomiFigur("oyuncak" + (t != null ? "_" + t : ""), "oyuncak", t, null, null, true);
            foreach (var m in ANATOMI_MASKOT) if (Ayar.ModelVar(m)) yield return AnatomiFigur(m, m, null, null, null, true); else rap.AppendLine("anatomi " + m + " · model yok");
            foreach (var t in new[] { "guclu", "uzun" }) yield return AnatomiFigur("koyu_" + t, "oyuncak", t, Kit.Hex("#7a4c33"), null, true);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            foreach (var sc in new[] { "kisa", "geriye", "kut_bob", "atkuyrugu" }) foreach (var t in ANATOMI_TIP) yield return AnatomiSac("oyuncak" + (t != null ? "_" + t : ""), t, sc);
            // Court Pop: kulaklık, bıyık, gözlük ve omza inen saçlar yeni boyun ve yakayla.
            foreach (var t in ANATOMI_TIP)
            {
                string ad = "oyuncak" + (t != null ? "_" + t : "");
                yield return AnatomiSac(ad, t, "cp_kizil", "cp_bas", "cp_supernova", "cp_kont"); yield return AnatomiSac(ad, t, "cp_kutup", null, null, "cp_usta"); yield return AnatomiSac(ad, t, "cp_ikiz", null, "cp_kaptan", null);
            }
            foreach (var a in ANATOMI_AYAK)
            {
                foreach (var t in ANATOMI_TIP) yield return AnatomiFigur("oyuncak" + (t != null ? "_" + t : ""), "oyuncak", t, null, a, false);
                foreach (var m in new[] { "tuycuk", "kedi", "hamambocegi" }) if (Ayar.ModelVar(m)) yield return AnatomiFigur(m, m, null, null, a, false);
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            foreach (var o in gizli) if (o != null) o.SetActive(true);
            // Maç: kare süresi ve bir kare; kayıtlı model geri yazılır.
            string m0 = Ayar.model; int t0 = Ayar.target; Ayar.target = 21;
            var ol = gameObject.GetComponent<KareOlcum>(); if (ol == null) ol = gameObject.AddComponent<KareOlcum>();
            foreach (var m in new[] { "oyuncak", "tuycuk" })
            {
                if (!Ayar.ModelVar(m)) continue;
                Ayar.model = m; root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
                ol.Basla(); yield return Bekle(240); rap.AppendLine(ol.Bitir("ralli_" + m)); yield return Cek("mac_" + m); botAcik = false;
            }
            Ayar.model = m0; Ayar.target = t0; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
