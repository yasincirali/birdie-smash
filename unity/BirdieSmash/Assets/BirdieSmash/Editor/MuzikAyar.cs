// Menü müziği (Resources/ses/menu_muzik.wav) içe aktarma ayarı (2026-12-22). Depoda .meta yok, ayar postprocessor'la sabitlenir (DokuAyar notu).
// 2026-12-23 (yasin: "seçtiğimiz müziği de yüksek çözünürlükte koy"): depodaki dosya kayıpsız döngü; tek kayıplı adım buradaki Vorbis .9
// (ölçülen 336 kbit/sn, 6,0 MB; kaynak mp3 320). Örnekleme 44,1 kHz ve stereo korunur, düzey eşitleme yok. Streaming: 142 sn'lik parça diskten akar,
// bellekte yalnız birkaç yüz KB'lık tampon durur. Gerçek bit hızı ekran turunda paketten okunur (Game/EkranTuruMuzik.cs).
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class MuzikAyar : AssetPostprocessor
    {
        public override uint GetVersion() { return 2; }
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("Resources/ses/menu_muzik")) return;
            var a = (AudioImporter)assetImporter; a.forceToMono = false; a.loadInBackground = true; a.ambisonic = false;
            var s = a.defaultSampleSettings; s.loadType = AudioClipLoadType.Streaming; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .9f;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = false; a.defaultSampleSettings = s;
            foreach (var p in new[] { "iOS", "Standalone", "Android" }) a.ClearSampleSettingOverride(p);
        }
    }
}
