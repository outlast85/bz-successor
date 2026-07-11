using UnityEngine;
using BZ.Sim;

namespace BZ.View
{
    /// <summary>
    /// Zero-asset IMGUI overlay: paints the live tick counter and state hash each frame
    /// straight from the driven <see cref="SimWorld"/>. Read-only by construction —
    /// <see cref="SimWorld.ComputeStateHash"/> allocates nothing and has no side effects,
    /// so this never perturbs determinism. Throwaway by design: real HUD tech
    /// (TextMeshPro/uGUI) is a Phase-3 decision and would replace only this one View file.
    /// </summary>
    public sealed class DebugOverlay : MonoBehaviour
    {
        private SimDriver _driver;

        /// <summary>Wired by <see cref="Bootstrap"/> so the overlay reads the same driven world.</summary>
        public void Initialize(SimDriver driver)
        {
            _driver = driver;
        }

        private void OnGUI()
        {
            if (_driver == null)
            {
                return;
            }

            SimWorld world = _driver.World;
            if (world == null)
            {
                return;
            }

            GUI.Label(
                new Rect(10f, 10f, 600f, 24f),
                $"tick {world.Tick}  hash 0x{world.ComputeStateHash():X16}");
        }
    }
}
