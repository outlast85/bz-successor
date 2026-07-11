using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BZ.View;

/// <summary>
/// One-shot, code-first boot-scene generator. Run headless via
/// <c>-executeMethod SceneSetup.CreateBootScene</c>. Creates the single
/// <c>Assets/Scenes/Boot.unity</c> as an EMPTY scene holding exactly one GameObject
/// ("Boot") that carries <see cref="Bootstrap"/> — no default camera/light (those are
/// spawned from code at runtime), so the scene YAML stays minimal. Registers Boot as the
/// single ENABLED build scene so it ships in players and is covered by the every-scene
/// smoke test. Generating the scene through the editor produces correct .meta GUIDs;
/// hand-fabricating scene/.meta GUIDs is forbidden (it silently severs references).
/// Lives under the Editor-only BZ.Editor assembly; never ships in a player.
/// </summary>
public static class SceneSetup
{
    private const string ScenesDir = "Assets/Scenes";
    private const string BootScenePath = ScenesDir + "/Boot.unity";

    public static void CreateBootScene()
    {
        if (!AssetDatabase.IsValidFolder(ScenesDir))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        // Empty scene: no default Main Camera / Directional Light — the greybox camera
        // and light are spawned from code (GreyboxFloor), keeping the YAML tiny.
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var boot = new GameObject("Boot");
        boot.AddComponent<Bootstrap>();

        bool saved = EditorSceneManager.SaveScene(scene, BootScenePath);
        if (!saved)
        {
            Debug.LogError($"[SceneSetup] Failed to save {BootScenePath}");
            EditorApplication.Exit(1);
            return;
        }

        // Register Boot as the single enabled build scene (ships in players + smoke-tested).
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(BootScenePath, enabled: true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[SceneSetup] Created and registered {BootScenePath} (single enabled build scene).");
    }
}
