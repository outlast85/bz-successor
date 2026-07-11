using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Every-scene-loads corruption guard (SC-3c). Iterates the ENABLED build scenes
    /// from <see cref="EditorBuildSettings.scenes"/> (never a hardcoded path, so new
    /// scenes are covered automatically as the project grows), opens each, and asserts it
    /// opens cleanly with no unexpected console errors. Trivial today with one scene —
    /// the POINT is that the harness exists from day 0 to catch a corrupt
    /// .unity/.prefab/.asset before it reaches a build (the Unity analog of the ROADMAP's
    /// Godot-era .tscn/.tres scene-load gate).
    /// </summary>
    public sealed class SceneSmokeTests
    {
        [Test]
        public void EveryBuildScene_OpensWithoutErrors()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            Assert.That(scenes, Is.Not.Empty,
                "No scenes registered in EditorBuildSettings — Boot.unity must be enabled.");

            int opened = 0;
            foreach (EditorBuildSettingsScene entry in scenes)
            {
                if (!entry.enabled)
                {
                    continue;
                }

                Scene scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                Assert.IsTrue(scene.IsValid(), $"Scene failed to open: {entry.path}");
                LogAssert.NoUnexpectedReceived(); // fail if opening logged any error/exception
                opened++;
            }

            Assert.Greater(opened, 0, "No enabled build scenes were opened.");
        }
    }
}
