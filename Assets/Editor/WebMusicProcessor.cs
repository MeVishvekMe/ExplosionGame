using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// The Explosion Web template streams the track separately. Remove the reference
// only from the build copy so the editor and desktop players keep the source clip.
public sealed class WebMusicProcessor : IProcessSceneWithReport {
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report) {
        if (report == null || report.summary.platform != BuildTarget.WebGL ||
            PlayerSettings.WebGL.template != "PROJECT:Explosion") return;

        foreach (var root in scene.GetRootGameObjects()) {
            foreach (var source in root.GetComponentsInChildren<AudioSource>(true)) {
                if (AssetDatabase.GetAssetPath(source.clip) != "Assets/Sound/backgroundMusic.mp3") continue;
                source.clip = null;
                source.playOnAwake = false;
            }
        }
    }
}
