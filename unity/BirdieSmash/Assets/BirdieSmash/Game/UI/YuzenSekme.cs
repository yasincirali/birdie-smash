// Yüzen sekme çubuğu (2026-12-20, öneri belgesi #10; 14 Aralık menü önerisi v3'ün iki parçasından biri, yasin "Hepsine başla").
// Kenarlardan ayrık mürekkep çubuk (Ikonlar.JoleKoyu); seçili sekme sarı hapa açılır ve adını yazar, diğerleri yalnız simge.
// Neden: tek seçili yer hem renk hem biçim hem yazıyla okunur (yalnız renk değil, §8), etiketsiz çubukta "bu sekme ne" sorusu kalkar.
//   · Genişlik: çubuğun iç eni ölçülür; seçili sekme simge + ad + iç pay kadar, kalan dört sekme eşit. Ad sığmazsa (büyük yazı ×1,35
//     üstü ya da uzun ad, ör. Japonca "Atölye") o sekme yalnız simgeli kalır, çubuk eşit bölünür (uzun basış balonu yine adı söyler).
//   · Hareket: sekme değişince genişlikler ,26 sn ease-out ile akar, hap ,16 sn'de belirir; eski kayan kapsül bu çubukta gizli
//     (iki ayrı hareket aynı şeyi söylemesin). Hareketi azaltta anında. Yalnız sekme değişiminde ve çubuk eni değişince hesaplanır.
// Yerleşim panel biriminde: telefonda panel eni hep 375 (UiKok.Panel), çubuk eni her iPhone'da aynı; iPad'de çubuk 460 birim ortada.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        readonly Label[] sekmeAd = new Label[SEKME_N];
        bool yuzenOlay; float yuzenSonW = -1;
        const float YZ_SIMGE = 26, YZ_ARA = 6, YZ_SOL = 12, YZ_SAG = 16, YZ_EN_AZ = 44;
        public string YuzenTani { get; private set; }

        void YuzenKur()
        {
            if (!yuzenOlay) { yuzenOlay = true; sekmeCubugu.RegisterCallback<GeometryChangedEvent>(e => { float w = sekmeCubugu.contentRect.width; if (!float.IsNaN(w) && Mathf.Abs(w - yuzenSonW) > .5f) SekmeGenislikYaz(false); }); }
            yuzenSonW = -1; SekmeGenislikYaz(false);
        }

        void SekmeGenislikYaz(bool anim)
        {
            if (sekmeCubugu == null || !sekmeCubugu.ClassListContains("sekme-cubugu--yuzen")) return;
            float W = sekmeCubugu.contentRect.width; if (float.IsNaN(W) || W < 120) return; yuzenSonW = W;
            int sec = -1; for (int i = 0; i < SEKME_N; i++) if (sekmeDugme[i] != null && sekmeDugme[i].ClassListContains("sekme--secili")) sec = i;
            float esit = W / SEKME_N, selW = esit; bool etiket = sec >= 0 && K < 1.35f && sekmeAd[sec] != null; float lw = 0;
            if (etiket)
            {
                lw = AdOlc(sekmeAd[sec]); float gerek = YZ_SOL + YZ_SIMGE + YZ_ARA + lw + YZ_SAG;
                if (gerek > W - YZ_EN_AZ * (SEKME_N - 1)) etiket = false; else selW = Mathf.Max(gerek, esit);
            }
            if (!etiket) selW = esit;
            float diger = sec >= 0 ? (W - selW) / (SEKME_N - 1) : esit;
            sekmeCubugu.EnableInClassList("sekme-cubugu--etiketsiz", !etiket);
            bool az = !anim || Ayar.reduce;
            for (int i = 0; i < SEKME_N; i++)
            {
                var d = sekmeDugme[i]; if (d == null) continue; float w = i == sec ? selW : diger;
                d.EnableInClassList("sekme--anisiz", az);
                d.style.width = Mathf.Floor(w * 2) / 2;
            }
            YuzenTani = "en " + W.ToString("F0") + " seçili " + (sec >= 0 ? ((Sekme)sec).ToString() : "-") + " " + selW.ToString("F0") + (etiket ? " ad " + lw.ToString("F0") : " adsız");
        }

        // Adın yazı eni (panel birimi). Stil henüz çözülmediyse (ilk kurulum) harf sayısından kaba tahmin; çubuk yerleşince
        // GeometryChangedEvent yeniden ölçer.
        float AdOlc(Label l)
        {
            Vector2 v = Vector2.zero;
            try { v = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); } catch (System.Exception) { }
            if (!(v.x > 1) || float.IsNaN(v.x)) v.x = l.text.Length * 8.6f * K;
            return Mathf.Ceil(v.x) + 1;
        }
    }
}
