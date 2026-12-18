using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu "Jam/Build": build con un clic in Build/<nome>_<piattaforma>_<data-ora>/
public static class JamBuild
{
    [MenuItem("Jam/Build/Windows")]
    public static void BuildWindows() => Esegui(BuildTarget.StandaloneWindows64, "Windows", Application.productName + ".exe");

    [MenuItem("Jam/Build/WebGL")]
    public static void BuildWebGL() => Esegui(BuildTarget.WebGL, "WebGL", "");

    static void Esegui(BuildTarget target, string etichetta, string nomeFile)
    {
        var gruppo = BuildPipeline.GetBuildTargetGroup(target);
        if (!BuildPipeline.IsBuildTargetSupported(gruppo, target))
        {
            Debug.LogError($"[Build] Modulo {etichetta} non installato per questa versione di Unity: " +
                           "aggiungilo da Unity Hub (Installs > Add modules).");
            return;
        }

        // Scene attive nelle Build Settings, nello stesso ordine.
        string[] scene = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scene.Length == 0)
        {
            Debug.LogError("[Build] Nessuna scena nelle Build Settings.");
            return;
        }

        string cartella = Path.GetFullPath($"Build/{Application.productName}_{etichetta}_{DateTime.Now:yyyyMMdd_HHmm}");
        Directory.CreateDirectory(cartella);

        var opzioni = new BuildPlayerOptions
        {
            scenes = scene,
            target = target,
            targetGroup = gruppo,
            locationPathName = nomeFile == "" ? cartella : Path.Combine(cartella, nomeFile),
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(opzioni);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"[Build] {etichetta} completata: {opzioni.locationPathName} ({report.summary.totalSize / (1024 * 1024)} MB)");
        else
            Debug.LogError($"[Build] {etichetta} fallita ({report.summary.result}, {report.summary.totalErrors} errori). Vedi la console.");
    }
}
