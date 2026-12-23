using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Baut die Web-Version fuer Playtests auf Handys. Aufruf per Menue oder in GitHub Actions.</summary>
public static class WebPlaytestBuild
{
    private const string OutputFolder = "Builds/web";

    [MenuItem("Tools/Web-Playtest bauen")]
    public static void Build()
    {
        string version = Environment.GetEnvironmentVariable("PLAYTEST_VERSION");
        PlayerSettings.bundleVersion = string.IsNullOrEmpty(version)
            ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : version;
        PlayerSettings.productName = "Weissenhorn 1796";

        PlayerSettings.WebGL.template = "PROJECT:Playtest";
        // Mit Fallback laeuft der Build auf jedem Hoster, auch ohne passende Content-Encoding-Header.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);

        // ASTC liest jedes iPhone direkt. Das spart viel Speicher gegenueber dem Desktop-Format.
        EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;
        EditorUserBuildSettings.overrideMaxTextureSize = 2048;

        if (Directory.Exists(OutputFolder)) Directory.Delete(OutputFolder, true);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = OutputFolder,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None
        });

        Debug.Log($"Web-Playtest: {report.summary.result}, {report.summary.totalErrors} Fehler");
        if (report.summary.result != BuildResult.Succeeded)
        {
            if (Application.isBatchMode) EditorApplication.Exit(1);
            else throw new BuildFailedException("Web-Build fehlgeschlagen, Details in der Konsole.");
        }
    }
}
