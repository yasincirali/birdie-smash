// Deneme: ekran geçişinin yükü nereden geliyor (main'e girmez).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        public VisualElement YukSekme(int i) { return sekmeKok[i]; }
        public VisualElement YukKok { get { return kok; } }
        public int YukAcik { get { return (int)gez.sekme; } }
    }
    public partial class EkranTuru
    {
        object ykG; MethodInfo ykM; System.Array ykF;
        void YkKur(IPanel p)
        {
            const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;
            for (var t = p.GetType(); t != null && ykG == null; t = t.BaseType) foreach (var x in t.GetFields(F)) if (x.FieldType.Name == "VisualTreeUpdater") { ykG = x.GetValue(p); break; }
            if (ykG == null) { rap.AppendLine("yuk: güncelleyici bulunamadı"); return; }
            foreach (var m in ykG.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)) if (m.Name == "UpdateVisualTreePhase" && m.GetParameters().Length == 1) ykM = m;
            if (ykM != null) ykF = System.Enum.GetValues(ykM.GetParameters()[0].ParameterType); else rap.AppendLine("yuk: aşama yöntemi yok");
        }
        string Faz()
        {
            if (ykM == null) return ""; var b = new System.Text.StringBuilder(); float top = 0;
            foreach (var f in ykF)
            {
                string ad = f.ToString(); if (ad == "Count") continue; float t = Time.realtimeSinceStartup; try { ykM.Invoke(ykG, new[] { f }); } catch (System.Exception x) { b.Append(" " + ad + "!" + (x.InnerException ?? x).GetType().Name); continue; }
                float ms = (Time.realtimeSinceStartup - t) * 1000; top += ms; if (ms >= 1) b.Append(" " + ad + " " + ms.ToString("0"));
            }
            return "[" + top.ToString("0") + "" + b + "]";
        }
        static int YkSay(VisualElement v, ref int yazi) { int n = 1; if (v is TextElement) yazi++; for (int i = 0; i < v.hierarchy.childCount; i++) n += YkSay(v.hierarchy[i], ref yazi); return n; }
        IEnumerator YkDur(float sn) { float t = Time.realtimeSinceStartup; int n = 0; while (Time.realtimeSinceStartup - t < sn || n < 6) { n++; yield return null; } }
        IEnumerator YkOp(string ad, System.Action a)
        {
            yield return YkDur(.25f); float t = Time.realtimeSinceStartup; a(); float c = (Time.realtimeSinceStartup - t) * 1000; string f = Faz(), k = ""; float s = Time.realtimeSinceStartup;
            for (int i = 0; i < 5; i++) { yield return null; k += " " + ((Time.realtimeSinceStartup - s) * 1000).ToString("0"); s = Time.realtimeSinceStartup; }
            rap.AppendLine("  " + ad + " · çağrı " + c.ToString("0") + " · aşama " + f + " · kareler" + k); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        IEnumerator YukTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var ui = root.ui; Ayar.antrenman = true; Ayar.reduce = false; rap.AppendLine("ölçek " + HzOlcek().ToString("0.0")); YkKur(ui.TaniPanel); root.AnaMenu(); ui.Kirlet(); yield return YkDur(3);
            var s = new[] { Sekme.Oyna, Sekme.Kariyer, Sekme.Soyunma, Sekme.Atolye, Sekme.Profil };
            for (int r = 0; r < 2; r++) foreach (var q in s) { ui.SekmeAc(q); yield return YkDur(1.5f); }
            foreach (var q in s)
            {
                ui.SekmeAc(q); yield return YkDur(2); var v = ui.YukSekme((int)q); int y = 0, n = YkSay(v, ref y); rap.AppendLine("sayfa " + q + " · " + n + " öğe · " + y + " yazı · kök " + YkSay(ui.YukKok, ref y)); float h = v.layout.height;
                yield return YkOp("boş", () => { });
                yield return YkOp("sınıf ekle", () => v.AddToClassList("yk-dene")); yield return YkOp("sınıf çıkar", () => v.RemoveFromClassList("yk-dene"));
                yield return YkOp("süre 0", () => v.style.transitionDuration = new List<TimeValue> { new TimeValue(0) });
                yield return YkOp("opaklık .5", () => v.style.opacity = .5f); yield return YkOp("opaklık .6", () => v.style.opacity = .6f); yield return YkOp("opaklık 0", () => v.style.opacity = 0f); yield return YkOp("opaklık .5 (0'dan)", () => v.style.opacity = .5f); yield return YkOp("opaklık boş", () => v.style.opacity = StyleKeyword.Null);
                yield return YkOp("boy tut", () => { v.style.bottom = StyleKeyword.Auto; v.style.height = h; }); yield return YkOp("boy bırak", () => { v.style.bottom = StyleKeyword.Null; v.style.height = StyleKeyword.Null; });
                yield return YkOp("görünmez", () => v.style.display = DisplayStyle.None); yield return YkOp("görünür", () => v.style.display = DisplayStyle.Flex);
                yield return YkOp("kök sınıfı", () => ui.YukKok.ToggleInClassList("yk-dene")); v.style.transitionDuration = StyleKeyword.Null;
            }
            foreach (var kipi in new[] { "azalt", "normal", "aşama" })
            {
                Ayar.reduce = kipi == "azalt"; ui.Kirlet(); yield return YkDur(1); foreach (var q in s) { ui.SekmeAc(q); yield return YkDur(1); }
                foreach (var a in s) foreach (var b in s) if (a != b) { ui.SekmeAc(a); yield return YkDur(2); yield return YkGecis(kipi, a + ">" + b, () => ui.SekmeAc(b)); }
                foreach (var q in new[] { "ayarlar", "kupa", "arkadaş", "dükkân" })
                {
                    ui.SekmeAc(q == "kupa" ? Sekme.Profil : Sekme.Oyna); yield return YkDur(1.5f); System.Action ac = () => { if (q == "ayarlar") ui.AyarlarAc(); else if (q == "kupa") ui.KupaVitrinAc(); else if (q == "arkadaş") ui.ArkadasAc(); else ui.DukkanAc(); };
                    ac(); yield return YkDur(1.5f); ui.Geri(); yield return YkDur(1.5f); yield return YkGecis(kipi, "aç " + q, ac); yield return YkDur(1.5f); yield return YkGecis(kipi, "geri " + q, () => ui.Geri()); yield return YkDur(1);
                }
            }
            Ayar.reduce = false; rap.AppendLine("ölçek " + HzOlcek().ToString("0.0")); rap.AppendLine("yük bitti");
        }
        IEnumerator YkGecis(string kipi, string ad, System.Action a)
        {
            float s = Time.realtimeSinceStartup, en = 0, top = 0; string k = ""; a(); float c = (Time.realtimeSinceStartup - s) * 1000;
            for (int i = 0; i < 12; i++) { string f = kipi == "aşama" && i < 6 ? Faz() : ""; yield return null; float ms = (Time.realtimeSinceStartup - s) * 1000; s = Time.realtimeSinceStartup; if (i > 0) en = Mathf.Max(en, ms); top += ms; k += " " + ms.ToString("0") + f; }
            rap.AppendLine("yük;" + kipi + ";" + ad + ";en " + en.ToString("0") + ";top " + top.ToString("0") + ";çağrı " + c.ToString("0") + ";" + k); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
    }
}
