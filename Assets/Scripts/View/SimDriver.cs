using UnityEngine;
using BZ.Commands;
using BZ.Sim;

namespace BZ.View
{
    /// <summary>
    /// The owned fixed-tick accumulator — THE ONLY wall-clock read in the entire
    /// codebase. Reads <c>Time.unscaledDeltaTime</c> once per frame, advances the
    /// engine-free <see cref="SimWorld"/> by whole fixed steps (dt = 1/TickRate), and
    /// drains the <see cref="CommandBus"/> exactly once per step. A spiral-of-death
    /// guard drops accumulated backlog past a cap so a frame stall can never run the sim
    /// away — it drops TIME, never DETERMINISM (the sim only ever advances by whole
    /// ticks). The sim cannot read the clock (no engine reference); this driver is the
    /// seam every later phase's frame loop inherits (Phase 12 rebinds it to the netcode
    /// tick — which is why <see cref="SimWorld.TickRate"/> is a single named constant).
    /// View reads sim state, never mutates it.
    /// </summary>
    public sealed class SimDriver : MonoBehaviour
    {
        /// <summary>Fixed simulation step in seconds — derived from the sim's tick rate.</summary>
        public const double FixedDt = 1.0 / SimWorld.TickRate;

        /// <summary>Spiral-of-death cap: never run more than this many ticks in one frame.</summary>
        public const int MaxCatchUpTicks = 8;

        private double _accumulator;
        private SimWorld _world;
        private CommandBus _bus;

        /// <summary>The driven world. Read-only to callers (View reads sim state, never writes it).</summary>
        public SimWorld World => _world;

        /// <summary>
        /// Wired by <see cref="Bootstrap"/> immediately after AddComponent, before the
        /// first <see cref="Update"/>. Kept out of a constructor because MonoBehaviours
        /// are created by the engine, not by <c>new</c>.
        /// </summary>
        public void Initialize(SimWorld world, CommandBus bus)
        {
            _world = world;
            _bus = bus;
        }

        private void Update()
        {
            if (_world == null || _bus == null)
            {
                return; // not wired yet
            }

            // The single wall-clock read in the whole codebase.
            _accumulator += Time.unscaledDeltaTime;

            int steps = 0;
            while (_accumulator >= FixedDt && steps < MaxCatchUpTicks)
            {
                _world.Step(_bus.Drain());
                _accumulator -= FixedDt;
                steps++;
            }

            // Hit the cap with ticks still owed → drop the backlog. Dropped TIME, never
            // dropped DETERMINISM (the sim advanced by whole steps only).
            if (_accumulator >= FixedDt)
            {
                _accumulator = 0.0;
            }
        }
    }
}
