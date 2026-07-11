using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Headless player-export entry points, used IDENTICALLY by a local run
/// (<c>-executeMethod BuildScript.BuildLinux</c>) and by CI (game-ci passes
/// <c>buildMethod: BuildScript.BuildLinux</c> / <c>BuildWindows</c>). Builds the enabled
/// <see cref="EditorBuildSettings.scenes"/>. Both targets use the Mono scripting backend
/// for Phase 1: IL2CPP-for-Windows cannot cross-compile from a Linux host, and Mono keeps
/// both exports on Linux runners (RESEARCH Alternatives; IL2CPP hardening is a later,
/// deliberate step). On any build failure the process exits NON-ZERO so CI actually goes
/// red. Lives under the Editor-only BZ.Editor assembly; never ships in a player.
/// </summary>
public static class BuildScript
{
    private static string[] Scenes =>
        EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

    public static void BuildLinux()
    {
        Build(BuildTarget.StandaloneLinux64, "Builds/Linux/bz-successor");
    }

    public static void BuildWindows()
    {
        Build(BuildTarget.StandaloneWindows64, "Builds/Windows/bz-successor.exe");
    }

    private static void Build(BuildTarget target, string outputPath)
    {
        // Phase-1 decision: Mono backend for both standalone targets (see class summary).
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);

        var options = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = outputPath,
            target = target,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log($"[BuildScript] {target} build result={summary.result} " +
                  $"size={summary.totalSize}B errors={summary.totalErrors} output='{outputPath}'");

        if (summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
