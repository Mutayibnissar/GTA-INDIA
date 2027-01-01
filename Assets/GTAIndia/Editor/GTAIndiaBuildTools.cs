using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class GTAIndiaBuildTools
{
    [MenuItem("Tools/GTA India/Build Windows Player")]
    public static void BuildWindowsPlayer()
    {
        EditorBuildSettingsScene[] enabled = EditorBuildSettings.scenes
            .Where(scene => scene != null && scene.enabled)
            .ToArray();

        if (enabled.Length == 0)
        {
            Debug.LogError("[GTA-INDIA] No enabled scenes in Build Settings. Generate the Srinagar greybox first.");
            return;
        }

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        foreach (EditorBuildSettingsScene scene in enabled)
        {
            string absolutePath = Path.Combine(projectRoot, scene.path);
            if (!File.Exists(absolutePath))
            {
                Debug.LogError("[GTA-INDIA] Missing build scene: " + scene.path);
                return;
            }
        }

        string buildDirectory = Path.Combine(projectRoot, "Builds");
        Directory.CreateDirectory(buildDirectory);
        string outputPath = Path.Combine(buildDirectory, "GTA-INDIA.exe");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = enabled.Select(scene => scene.path).ToArray(),
            locationPathName = outputPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("[GTA-INDIA] Windows build completed: " + outputPath +
                " | Size: " + report.summary.totalSize + " bytes");
        else
            Debug.LogError("[GTA-INDIA] Windows build failed: " + report.summary.result +
                " | Errors: " + report.summary.totalErrors);
    }
}