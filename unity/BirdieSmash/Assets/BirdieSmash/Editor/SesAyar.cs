// Menü dokunuş sesleri (Resources/ses/ui_*.wav) içe aktarma ayarı (2026-12-23; dosyalar derlemede açılır, tool/ses/ui_ses_ac.sh). Depoda .meta yok, ayar yalnız postprocessor'la sabitlenir
// (DokuAyar notu). PCM + açılışta çözülmüş: dokunuşta kod çözme yok, ses titreşimle aynı karede çıkar; üç dosya, tek kanal,
// toplam 26 KB; Sfx.UiRol örnekleri okuyup türleri bunlardan kurar. Diğer kayıtlar (vurus_*.ogg) varsayılan ayarda kalır.
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class SesAyar : AssetPostprocessor
    {
        public override uint GetVersion() { return 1; }
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("Resources/ses/ui_")) return;
            var a = (AudioImporter)assetImporter; a.forceToMono = false; a.loadInBackground = false;
            var s = a.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.PCM;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = true; a.defaultSampleSettings = s;
        }
    }
}
