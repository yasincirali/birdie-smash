// ML-Agents kabuğu (2026-12-13): bütün iş BirdieOrtam'da; burası gözlemi, maskeyi ve eylemi ML-Agents API'sine çevirir.
// Karar isteği ve maç adımı EgitimSahnesi'nde elle sürülür (Academy otomatik adımı kapalı): fizik yok, render yok, bir
// Update içinde bütçe dolana dek yüzlerce karar koşar.
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

namespace BirdieSmash.Egitim
{
    public sealed class BirdieAjan : Agent
    {
        public BirdieOrtam ortam;
        public bool bos;   // rapor kipinde plan bitti: karar istenmez
        readonly float[] gz = new float[BirdieOrtam.GOZLEM], c = new float[BirdieOrtam.SUREKLI];
        readonly int[] d = new int[BirdieOrtam.AYRIK.Length];

        // AddComponent sırasında çağrılır (BehaviorParameters önce kurulur); ortam burada doğar ki sürücü sırası önemsiz olsun.
        public override void Initialize() { if (ortam == null) ortam = new BirdieOrtam(); }

        public override void OnEpisodeBegin()
        {
            var s = EgitimSahnesi.Ornek; if (s == null) return;
            // Eğitimcinin tam sıfırlaması (env.reset, yalnız başta) yarım maçı keser: raporda aynı maç baştan oynanır ki plan eksilmesin.
            if (ortam.rapor != null && ortam.M != null && !ortam.Bitti) { ortam.Kur(ortam.ayar); return; }
            var a = s.YeniMac(this);
            if (a == null) { bos = true; return; }
            ortam.vurusOdulu = s.vurusOdulu; ortam.Kur(a);
        }

        public override void CollectObservations(VectorSensor sensor)
        {
            if (ortam.M == null) { for (int i = 0; i < gz.Length; i++) sensor.AddObservation(0f); return; }
            ortam.Gozlem(gz); for (int i = 0; i < gz.Length; i++) sensor.AddObservation(gz[i]);
        }

        // Pencere yokken "vur", servis sırası yokken "servis" seçilemez: ajan anlamsız eylemi öğrenmekle adım harcamaz.
        public override void WriteDiscreteActionMask(IDiscreteActionMask m)
        {
            if (ortam.M == null) return;
            m.SetActionEnabled(0, 1, ortam.Vurabilir);
            m.SetActionEnabled(0, 2, ortam.ServisAtabilir);
        }

        public override void OnActionReceived(ActionBuffers a)
        {
            if (ortam.M == null || bos) return;
            var ca = a.ContinuousActions; var da = a.DiscreteActions;
            for (int i = 0; i < c.Length; i++) c[i] = ca[i];
            for (int i = 0; i < d.Length; i++) d[i] = da[i];
            ortam.Eylem(c, d);
        }

        public override void Heuristic(in ActionBuffers a)
        {
            if (ortam.M == null) return;
            ortam.Sezgisel(c, d);
            var ca = a.ContinuousActions; var da = a.DiscreteActions;
            for (int i = 0; i < c.Length; i++) ca[i] = c[i];
            for (int i = 0; i < d.Length; i++) da[i] = d[i];
        }

        // Sürücü her kararın ardından çağırır: maçı KARE_KARAR kare ilerletir, ödülü verir, maç bittiyse bölümü kapatır.
        public void Ilerle()
        {
            if (bos || ortam.M == null) return;
            ortam.Ilerle(); AddReward(ortam.OdulAl());
            if (ortam.Bitti)
            {
                var M = ortam.M; bool kazandi = M.sc[0] > M.sc[1];
                Academy.Instance.StatsRecorder.Add("Birdie/galibiyet", kazandi ? 1 : 0);
                Academy.Instance.StatsRecorder.Add("Birdie/galibiyet_" + BirdieOrtam.ZORLUK_AD[ortam.ayar.zorluk], kazandi ? 1 : 0);
                Academy.Instance.StatsRecorder.Add("Birdie/sayi_farki", M.sc[0] - M.sc[1]);
                if (ortam.Kesildi) EpisodeInterrupted(); else EndEpisode();
            }
        }
    }
}
