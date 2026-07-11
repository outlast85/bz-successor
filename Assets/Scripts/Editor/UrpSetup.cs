using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// One-shot, code-first URP wiring. Run headless via
/// <c>-executeMethod UrpSetup.CreateUrpAssets</c>. Generates the URP pipeline and
/// renderer assets from code (no project template, tiny committed YAML) and assigns
/// the pipeline to <see cref="GraphicsSettings.defaultRenderPipeline"/> AND to every
/// quality level. Assigning only the default pipeline leaves other quality levels on
/// the built-in RP, which renders magenta/unlit in the player (RESEARCH Pitfall 6).
/// Lives under the Editor-only BZ.Editor assembly; never ships in a player.
/// </summary>
public static class UrpSetup
{
    private const string SettingsDir = "Assets/Settings";
    private const string RendererPath = SettingsDir + "/URP-Renderer.asset";
    private const string PipelinePath = SettingsDir + "/URP-Asset.asset";

    public static void CreateUrpAssets()
    {
        if (!AssetDatabase.IsValidFolder(SettingsDir))
        {
            AssetDatabase.CreateFolder("Assets", "Settings");
        }

        // Forward renderer data for the pipeline.
        var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(rendererData, RendererPath);

        // Pipeline asset wired to the renderer data.
        var pipeline = UniversalRenderPipelineAsset.Create(rendererData);
        AssetDatabase.CreateAsset(pipeline, PipelinePath);

        // Assign to the default pipeline AND every quality level (Pitfall 6).
        GraphicsSettings.defaultRenderPipeline = pipeline;
        int levels = QualitySettings.count;
        for (int i = 0; i < levels; i++)
        {
            QualitySettings.SetQualityLevel(i, applyExpensiveChanges: false);
            QualitySettings.renderPipeline = pipeline;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[UrpSetup] URP configured: pipeline='{PipelinePath}', " +
                  $"renderer='{RendererPath}', qualityLevels={levels}");
    }
}
