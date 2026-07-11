using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using BZ.View;

namespace BZ.PlayTests
{
    /// <summary>
    /// Proves the walking-skeleton wiring end to end (WS-1): loading the one Boot scene
    /// constructs the sim, the owned accumulator advances its tick over real time, and
    /// URP is the active render pipeline (no built-in-RP fallback — Pitfall 6). This
    /// exercises the SAME SimWorld through the SAME SimDriver the shipped player uses.
    /// </summary>
    public sealed class BootSceneTests
    {
        [UnityTest]
        public IEnumerator BootScene_TicksAdvance_AndUrpActive()
        {
            SceneManager.LoadScene("Boot");
            yield return null; // one frame → Bootstrap.Awake runs, SimDriver attached

            var driver = Object.FindFirstObjectByType<SimDriver>();
            Assert.IsNotNull(driver, "SimDriver was not created by Bootstrap.");
            Assert.IsNotNull(driver.World, "SimDriver.World is null — Bootstrap did not wire the sim.");

            long t0 = driver.World.Tick;

            yield return new WaitForSecondsRealtime(0.5f);

            Assert.Greater(driver.World.Tick, t0,
                "SimWorld is not ticking — the owned accumulator did not advance the sim.");

            Assert.IsInstanceOf<UniversalRenderPipelineAsset>(
                GraphicsSettings.currentRenderPipeline,
                "URP is not the active render pipeline (built-in-RP fallback — Pitfall 6).");
        }
    }
}
