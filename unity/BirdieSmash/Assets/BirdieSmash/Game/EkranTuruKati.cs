// Katı cisim turu (2026-12-28, yasin: "maç sonu sevincinde raket skinler ve oyuncunun vücudu katı obje olarak görmeliyiz. Zemin file vb
// aralarında geçiş olmamalı"). `ekran/kisa-kati-*` dalı → `-bskip kati`: gerçek maç, maçı bitiren vuruş, yakın çekim ve kart; seçili sevinç,
// karakter ve eşyalarla. Aynı tur eski ve yeni kodda koşulur, videolar yan yana konur.
using System.Collections;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        class KtSahne { public string ad, sevinc, model = "oyuncak", sapka, sirt, kol; public bool solak, file; }
        static readonly KtSahne[] KT = {
            new KtSahne { ad = "kulak", sevinc = "kulak" }, new KtSahne { ad = "file_kivir", sevinc = "kivir", file = true }, new KtSahne { ad = "helikopter", sevinc = "helikopter", sapka = "buyucu" },
            new KtSahne { ad = "kedi_esne", sevinc = "esne", model = "kedi", kol = "kalkan" }, new KtSahne { ad = "tuycuk_aglak", sevinc = "aglak", model = "tuycuk" }, new KtSahne { ad = "solak_disko", sevinc = "disko", sirt = "melek_kanat", solak = true } };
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
