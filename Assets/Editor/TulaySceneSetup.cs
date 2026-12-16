using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class TulaySceneSetup
{
    const string ScenePath = "Assets/Chapter1.unity";
    static TulaySceneSetup() { EditorApplication.delayCall += EnsureScene; }
    static void EnsureScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(ScenePath)) return;
        CreateScene();
    }
    [MenuItem("TULAY/Open Chapter 1")]
    public static void OpenScene()
    {
        if (!File.Exists(ScenePath)) CreateScene();
        else EditorSceneManager.OpenScene(ScenePath);
    }
    static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("TULAY - Chapter 1").AddComponent<TulayGame>();
        // Preserve the fog variant used by the runtime night and river scenes.
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.ExponentialSquared;
        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == ScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
