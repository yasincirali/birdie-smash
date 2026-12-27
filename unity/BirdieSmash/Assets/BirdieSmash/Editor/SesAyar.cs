// Menü dokunuş sesleri (Resources/ses/ui_*.wav) içe aktarma ayarı (2026-12-23; dosyalar derlemede açılır, tool/ses/ui_ses_ac.sh). Depoda .meta yok, ayar yalnız postprocessor'la sabitlenir
// (DokuAyar notu). PCM + açılışta çözülmüş: dokunuşta kod çözme yok, ses titreşimle aynı karede çıkar; üç dosya, tek kanal,
// toplam 26 KB; Sfx.UiRol örnekleri okuyup türleri bunlardan kurar.
// 2026-12-27 maç sesleri (tool/ses/vurus_uret.py): kısa klipler (.wav: vuruş, yer, file, ayak, nota) aynı ayarda, açılmış PCM (toplam ~1,9 MB
// bellek; temas karesinde kod çözme yok). Seyirci (.ogg, 1,1–3,6 sn, stereo) bellekte sıkışık durur, çalarken açılır.
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class SesAyar : AssetPostprocessor
    {
        public override uint GetVersion() { return 2; }
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("Resources/ses/") || assetPath.Contains("Resources/ses/menu_muzik")) return;   // müzik: MuzikAyar
            bool seyirci = assetPath.EndsWith(".ogg");
            var a = (AudioImporter)assetImporter; a.forceToMono = false; a.loadInBackground = false;
            var s = a.defaultSampleSettings; s.loadType = seyirci ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = seyirci ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM; s.quality = .7f;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = true; a.defaultSampleSettings = s;
        }
    }
}
