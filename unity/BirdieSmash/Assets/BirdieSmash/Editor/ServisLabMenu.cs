// Servis laboratuvarının Editor menüsü (Game/ServisLab.cs): boş demo sahnesinde oyun kipine laboratuvarla girer. Çıkınca istek silinir,
// sonraki Play yine oyunu açar.
using UnityEditor;

namespace BirdieSmash.EditorTools
{
    [InitializeOnLoad]
    public static class ServisLabMenu
    {
        static ServisLabMenu() { EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredEditMode) SessionState.SetBool(Game.ServisLab.ISTEK, false); }; }
        [MenuItem("Birdie Smash/Animation/Service Laboratory")]
        public static void Ac()
        {
            if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Service Laboratory", "Stop Play mode first.", "OK"); return; }
            if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; DemoKurulum.Kur(); SessionState.SetBool(Game.ServisLab.ISTEK, true); EditorApplication.isPlaying = true;
        }
    }
}
