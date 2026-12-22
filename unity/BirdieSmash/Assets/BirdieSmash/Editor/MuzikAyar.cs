// Menü müziği (Resources/ses/menu_muzik.ogg) içe aktarma ayarı (2026-12-22). Depoda .meta yok, ayar postprocessor'la sabitlenir (DokuAyar notu).
// CompressedInMemory + Vorbis: ~1 dk stereo parça bellekte ~1 MB (çözülmüş hâli ~20 MB), çalarken disk okuması yok, döngü dikişi örnek düzeyinde kalır.
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class MuzikAyar : AssetPostprocessor
    {
        public override uint GetVersion() { return 1; }
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("Resources/ses/menu_muzik")) return;
            var a = (AudioImporter)assetImporter; a.forceToMono = false; a.loadInBackground = true;
            var s = a.defaultSampleSettings; s.loadType = AudioClipLoadType.CompressedInMemory; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .6f;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = false; a.defaultSampleSettings = s;
        }
    }
}
