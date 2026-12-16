using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class TulayBuildWindows
{
    [MenuItem("TULAY/Build Windows Chapter 1")]
    public static void Build()
    {
        const string folder = "Builds/Windows";
        Directory.CreateDirectory(folder);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Chapter1.unity" },
            locationPathName = folder + "/Tulay.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Windows build failed: " + report.summary.result);
        UnityEngine.Debug.Log("TULAY Windows build ready in " + folder);
    }
}
