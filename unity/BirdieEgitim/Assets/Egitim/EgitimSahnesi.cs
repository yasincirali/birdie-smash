// Eğitim/rapor sürücüsü (2026-12-13). Sahneye elle konmaz: RuntimeInitializeOnLoadMethod boş sahnede kendini kurar, böylece
// build betiği yalnız boş bir sahne üretir ve repoda sahne YAML'ı durmaz.
// Komut satırı (mlagents-learn --env-args ile geçer):
//   -ajan N           paralel maç sayısı (varsayılan 16)
//   -rapor yol.md     rapor kipi: bütün basamakları sırayla oynatır, raporu yazar, uygulamayı kapatır
//   -rapor-mac N      rapor: (zorluk, basamak) başına maç (varsayılan 12)
//   -rapor-zorluk 0,1,2,3   -rapor-kolay 1|0   -model ad   -adim N   (yalnız rapor başlığı için)
//   -insan 1|0        insan sınırları (BirdieOrtam.insan; varsayılan ortam parametresi "insan", o da 1)
// Eğitimde rakip her bölümde rastgele seçilir; üst sınırlar ortam parametresi (config/birdie_ppo.yaml müfredatı):
//   kademe (en yüksek basamak, 0–47), zorluk_ust (0–3), kolay (otomatik koşu olasılığı), hedef (sayı), vurus_odulu.
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using BirdieSmash.Core;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEngine;

namespace BirdieSmash.Egitim
{
    public sealed class EgitimSahnesi : MonoBehaviour
    {
        public static EgitimSahnesi Ornek;
        public float vurusOdulu = .01f; bool insan = true;
        BirdieAjan[] ajanlar; RaporPlani plan; RaporToplayici rapor; string raporYolu;
        readonly System.Random rng = new System.Random(5); int seed = 1;
        const long BUTCE_MS = 25;   // kare başına simülasyon bütçesi: pencere (varsa) donmasın, gRPC zaman aşımına düşmesin

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Kur() { if (Ornek == null) new GameObject("Egitim").AddComponent<EgitimSahnesi>(); }

        static string Arg(string ad, string vars)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == ad) return a[i + 1];
            return vars;
        }

        void Awake()
        {
            Ornek = this; DontDestroyOnLoad(gameObject);
            Application.runInBackground = true; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0;
            KariyerVeri.Kaynak = ad => { var t = Resources.Load<TextAsset>("veri/" + ad); return t != null ? t.text : null; };
            raporYolu = Arg("-rapor", null);
            if (raporYolu != null)
            {
                var z = Arg("-rapor-zorluk", "0,1,2,3").Split(',').Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
                plan = new RaporPlani(z, Arg("-rapor-kolay", "1") != "0", int.Parse(Arg("-hedef", "11")), int.Parse(Arg("-rapor-mac", "12")));
                rapor = new RaporToplayici { politika = Academy.Instance.IsCommunicatorOn ? "ML-Agents PPO ajanı" : "sezgisel bot (eğitimci bağlı değil)", model = Arg("-model", "-"), adim = int.Parse(Arg("-adim", "0")) };
            }
            insan = Arg("-insan", Academy.Instance.EnvironmentParameters.GetWithDefault("insan", 1f) > .5f ? "1" : "0") != "0";
            if (rapor != null) rapor.insan = insan;
            Academy.Instance.AutomaticSteppingEnabled = false;
            int n = int.Parse(Arg("-ajan", "16"));
            ajanlar = new BirdieAjan[n];
            for (int i = 0; i < n; i++)
            {
                var go = new GameObject("Ajan" + i); go.transform.SetParent(transform);
                var bp = go.AddComponent<BehaviorParameters>();
                bp.BehaviorName = "Birdie";
                bp.BrainParameters.VectorObservationSize = BirdieOrtam.GOZLEM;
                bp.BrainParameters.NumStackedVectorObservations = 1;
                bp.BrainParameters.ActionSpec = new ActionSpec(BirdieOrtam.SUREKLI, BirdieOrtam.AYRIK);
                var ag = go.AddComponent<BirdieAjan>();
                ag.ortam.rapor = rapor; ag.ortam.insan = insan;
                ajanlar[i] = ag;
            }
            UnityEngine.Debug.Log("[Egitim] " + n + " ajan, " + (plan != null ? "rapor " + plan.Toplam + " maç → " + raporYolu : "eğitim") + ", eğitimci " + (Academy.Instance.IsCommunicatorOn ? "bağlı" : "yok (sezgisel)"));
        }

        // Ajan bölüm başında sorar. Rapor: planın sıradaki maçı (bitince null). Eğitim: müfredat sınırları içinde rastgele rakip.
        public OrtamAyar YeniMac(BirdieAjan ag)
        {
            Iz("YeniMac");
            if (plan != null) return plan.Siradaki();
            var p = Academy.Instance.EnvironmentParameters;
            vurusOdulu = p.GetWithDefault("vurus_odulu", .01f);
            int ust = Mathf.Clamp((int)p.GetWithDefault("kademe", 47f), 0, KariyerVeri.TUR * KariyerVeri.BASAMAK - 1);
            int g; do g = rng.Next(0, ust + 1); while (!KariyerVeri.Var(g));
            return new OrtamAyar
            {
                g = g, zorluk = rng.Next(0, Mathf.Clamp((int)p.GetWithDefault("zorluk_ust", 3f), 0, 3) + 1),
                kolay = rng.NextDouble() < p.GetWithDefault("kolay", .5f), hedef = (int)p.GetWithDefault("hedef", 11f), seed = seed++
            };
        }

        int iz = 0;   // ilk adımların izi: 13 Ara CI'da sıfırlamada SIGSEGV yerini bulmak için (yönetilen yığın basılmıyordu)
        void Iz(string m) { if (iz < 12) { iz++; UnityEngine.Debug.Log("[Egitim] iz " + m); } }

        void Update()
        {
            Iz("Update");
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < BUTCE_MS)
            {
                bool hepsiBos = true;
                foreach (var ag in ajanlar) if (!ag.bos) { hepsiBos = false; ag.RequestDecision(); }
                if (hepsiBos) { Bitir(); return; }
                Iz("EnvironmentStep önce");
                Academy.Instance.EnvironmentStep();
                Iz("EnvironmentStep sonra");
                foreach (var ag in ajanlar) ag.Ilerle();
                Iz("Ilerle sonra");
            }
        }

        void Bitir()
        {
            if (rapor == null) return;
            System.IO.File.WriteAllText(raporYolu, rapor.Markdown());
            UnityEngine.Debug.Log("[Egitim] rapor yazıldı: " + raporYolu);
            rapor = null;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit(0);
#endif
        }
    }
}
