using System.Collections.Generic;
using BZ.Commands;

namespace BZ.Sim
{
    /// <summary>
    /// The fixed-tick deterministic world — engine-free by construction (asmdef
    /// noEngineReferences). Time inside the sim is the integer <see cref="Tick"/>;
    /// the only wall-clock read in the whole codebase lives in BZ.View.SimDriver.
    /// The driver calls <c>world.Step(bus.Drain())</c> — the CommandBus is drained
    /// exactly once per tick and <see cref="Step"/> is the single mutation path
    /// for simulation time.
    /// </summary>
    public sealed class SimWorld
    {
        /// <summary>
        /// Simulation rate in ticks per second — ONE named constant; a seam, not
        /// cement (Phase 12 may re-bind the loop owner to the netcode tick).
        /// </summary>
        public const int TickRate = 60;

        /// <summary>Owned integer tick counter — the sim's only notion of time.</summary>
        public long Tick { get; private set; }

        private readonly List<SimEntity> _entities = new List<SimEntity>();

        // NOT readonly on purpose: calling a mutating method (NextUInt) on a readonly
        // struct field operates on a silent defensive copy — the RNG state would never
        // advance. Deviation from the RESEARCH Pattern-2 listing, recorded in
        // implementation-notes.md.
        private Pcg32 _rngMovement;
        private Pcg32 _rngCombat;

        private int _nextEntityId = 1;

        public SimWorld(ulong seed)
        {
            _rngMovement = new Pcg32(seed, stream: 1);
            _rngCombat = new Pcg32(seed, stream: 2);
        }

        public int EntityCount => _entities.Count;

        /// <summary>
        /// Create an entity owned by <paramref name="authorityId"/>. This is the
        /// world-setup / scenario path; in-match spawning flows through SpawnCmd via
        /// <see cref="Step"/>. Ids come from a deterministic counter.
        /// </summary>
        public SimEntity SpawnEntity(int authorityId)
        {
            var entity = new SimEntity(_nextEntityId++, authorityId);
            _entities.Add(entity);
            return entity;
        }

        /// <summary>Linear roster lookup; null when the id is unknown. Fine at Phase-1 scale.</summary>
        public SimEntity FindEntity(int id)
        {
            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].Id == id)
                {
                    return _entities[i];
                }
            }

            return null;
        }

        /// <summary>
        /// ONE tick — apply the commands drained from the bus this tick, advance
        /// systems, then increment the owned tick counter. No wall clock anywhere.
        /// </summary>
        public void Step(CommandBuffer commands)
        {
            ApplyCommands(commands);
            AdvanceSystems();
            Tick++;
        }

        /// <summary>
        /// FNV-1a 64 over the canonical field walk: tick, then every entity's
        /// (id, authorityId, quantized position), then each RNG stream's state.
        /// Two worlds with identical seed + history hash equal; any field mutation
        /// changes the value.
        /// </summary>
        public ulong ComputeStateHash()
        {
            StateHash hash = StateHash.New();
            hash.Add(Tick);

            for (int i = 0; i < _entities.Count; i++)
            {
                SimEntity entity = _entities[i];
                hash.Add(entity.Id);
                hash.Add(entity.AuthorityId);
                hash.AddQuantized(entity.PosX);
                hash.AddQuantized(entity.PosZ);
            }

            hash.Add(_rngMovement.State);
            hash.Add(_rngCombat.State);
            return hash.Value;
        }

        private void ApplyCommands(CommandBuffer commands)
        {
            for (int i = 0; i < commands.Count; i++)
            {
                ICommand command = commands[i];

                // Validation surface (the future BZ.Net entry point): Phase-1 validity
                // is "actor id is non-negative" — a real actor registry arrives with
                // netcode. Invalid commands are ignored, never fatal (T-05-01).
                if (command == null || command.Actor < 0)
                {
                    continue;
                }

                switch (command)
                {
                    case SpawnCmd spawn:
                        SpawnEntity(spawn.Actor);
                        break;
                    case MoveCmd move:
                        ApplyMove(move);
                        break;
                }
            }
        }

        private void ApplyMove(MoveCmd move)
        {
            SimEntity target = FindEntity(move.TargetEntityId);
            if (target == null)
            {
                return; // unknown target — ignored; the bus is a validation surface, not a trust surface
            }

            target.PosX += move.DeltaX;
            target.PosZ += move.DeltaZ;
        }

        private void AdvanceSystems()
        {
            // No systems yet — the first real systems arrive with gameplay phases.
        }
    }
}
