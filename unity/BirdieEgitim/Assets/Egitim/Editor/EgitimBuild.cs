// Eğitim projesinin build'i (2026-12-13). CI (ml-egitim.yml) ve PC'de: Unity -batchmode -executeMethod
// BirdieSmash.Egitim.EditorTools.EgitimBuild.Linux [-ciCikti yol]. Windows'ta yerel eğitim için EgitimBuild.Windows.
// Sahne koddan üretilir (boş sahne; sürücü RuntimeInitializeOnLoadMethod ile kendini kurar). Ayarlar koddan: oyun projesi gibi
// ProjectSettings.asset repoda tutulmaz. Neden Mono, IL2CPP değil: eğitim binary'si mağazaya gitmez, derleme 5 kat kısa.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace BirdieSmash.Egitim.EditorTools
{
    public static class EgitimBuild
    {
        const string SAHNE = "Assets/Egitim.unity";

        static string Arg(string ad, string vars)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == ad) return a[i + 1];
            return vars;
        }

        static void Hazirla(BuildTargetGroup grup)
        {
            if (!File.Exists(SAHNE)) { var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(s, SAHNE); }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SAHNE, true) };
            PlayerSettings.productName = "BirdieEgitim"; PlayerSettings.companyName = "Murphysoft";
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetScriptingBackend(grup, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = UnityEngine.FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 320; PlayerSettings.defaultScreenHeight = 200;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.usePlayerLog = true;
            if (!Directory.Exists("Assets/Resources/veri") || !Directory.Exists("Assets/Core"))
                throw new Exception("Core ve veri kopyası yok: önce tool/mlagents/hazirla.sh (Windows: hazirla.ps1)");
        }

        static void Kur(BuildTarget hedef, BuildTargetGroup grup, string varsayilan)
        {
            Hazirla(grup);
            var yol = Arg("-ciCikti", varsayilan);
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { SAHNE }, target = hedef, targetGroup = grup, locationPathName = yol, options = BuildOptions.None });
            UnityEngine.Debug.Log("[EgitimBuild] " + r.summary.result + " → " + yol + " (" + r.summary.totalSize / 1048576 + " MB)");
            if (r.summary.result != BuildResult.Succeeded) { if (UnityEngine.Application.isBatchMode) EditorApplication.Exit(1); else throw new Exception("build başarısız"); }
        }

        [MenuItem("Birdie/Eğitim build'i (Linux)")] public static void Linux() { Kur(BuildTarget.StandaloneLinux64, BuildTargetGroup.Standalone, "Build/Linux/BirdieEgitim.x86_64"); }
        [MenuItem("Birdie/Eğitim build'i (Windows)")] public static void Windows() { Kur(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Build/Windows/BirdieEgitim.exe"); }
    }
}
