using System;
using System.IO;
using UnityEngine;
using BZ.Commands;
using BZ.Sim;

namespace BZ.View
{
    /// <summary>
    /// The single entry MonoBehaviour on the one Boot scene's one GameObject. Awake
    /// reads <c>Assets/Config/sim-config.json</c> (seed + tickRate), constructs the
    /// <see cref="CommandBus"/> + <see cref="SimWorld"/>, attaches the
    /// <see cref="SimDriver"/> (the owned fixed-tick accumulator) and the
    /// <see cref="DebugOverlay"/> (live tick + hash readout), and spawns the greybox
    /// floor/camera/light from code. Nothing important lives in the scene graph — the
    /// world is built here in C# (the code-first minimal-scene law).
    /// </summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        private void Awake()
        {
            SimConfig config = LoadConfig();

            if (config.tickRate != SimWorld.TickRate)
            {
                Debug.LogWarning(
                    $"[Bootstrap] sim-config tickRate ({config.tickRate}) does not match the " +
                    $"compiled SimWorld.TickRate ({SimWorld.TickRate}); the compiled constant wins " +
                    "(the tick rate is a compile-time seam this phase). Reconcile the config.");
            }

            var bus = new CommandBus();
            var world = new SimWorld((ulong)config.seed);

            var driver = gameObject.AddComponent<SimDriver>();
            driver.Initialize(world, bus);

            var overlay = gameObject.AddComponent<DebugOverlay>();
            overlay.Initialize(driver);

            GreyboxFloor.Spawn();
        }

        /// <summary>
        /// Read the committed sim config from disk. In the editor and PlayMode tests
        /// <c>Application.dataPath</c> is the project's Assets folder, so the real
        /// committed file is read. In a standalone player the loose file is not bundled;
        /// the loader degrades to built-in defaults that mirror the committed JSON so the
        /// walking skeleton always boots and ticks. Swapping the config format later is a
        /// change to this one method (the cheap-to-reverse shape the plan chose).
        /// </summary>
        private static SimConfig LoadConfig()
        {
            string path = Path.Combine(Application.dataPath, "Config", "sim-config.json");
            try
            {
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    SimConfig parsed = JsonUtility.FromJson<SimConfig>(json);
                    if (parsed != null)
                    {
                        return parsed;
                    }
                }
                else
                {
                    Debug.LogWarning(
                        $"[Bootstrap] sim-config.json not found at '{path}' — using built-in " +
                        "defaults (the file is not bundled into standalone players this phase).");
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    $"[Bootstrap] Failed to read sim-config.json ({ex.Message}) — using built-in defaults.");
            }

            return new SimConfig();
        }

        /// <summary>
        /// DTO for <c>sim-config.json</c>. Defaults mirror the committed file so a
        /// missing/unbundled config still boots identically. Seed is a <c>long</c> for
        /// clean JsonUtility parsing and cast to the sim's <c>ulong</c> seed at use.
        /// </summary>
        [Serializable]
        private sealed class SimConfig
        {
            public long seed = 123456789;
            public int tickRate = SimWorld.TickRate;
        }
    }
}
