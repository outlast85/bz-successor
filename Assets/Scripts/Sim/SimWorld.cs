using BZ.Commands;

namespace BZ.Sim
{
    /// <summary>
    /// Fixed-tick deterministic world. RED-stage stub: compiles so the failing tests
    /// can run; behavior lands next commit.
    /// </summary>
    public sealed class SimWorld
    {
        public const int TickRate = 1; // RED stub — wrong rate

        public long Tick { get; private set; }

        public SimWorld(ulong seed)
        {
            // RED stub — seeds nothing
        }

        public int EntityCount => 0; // RED stub

        public SimEntity SpawnEntity(int authorityId)
        {
            return new SimEntity(0); // RED stub — entity not stored
        }

        public SimEntity FindEntity(int id)
        {
            return null; // RED stub
        }

        public void Step(CommandBuffer commands)
        {
            // RED stub — does not advance the tick
        }

        public ulong ComputeStateHash()
        {
            return 0UL; // RED stub — hashes nothing
        }
    }
}
