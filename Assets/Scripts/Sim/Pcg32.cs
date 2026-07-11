namespace BZ.Sim
{
    /// <summary>
    /// Seeded, per-stream deterministic RNG service for the sim core.
    /// RED-stage stub: compiles so the failing tests can run; behavior lands next commit.
    /// </summary>
    public struct Pcg32
    {
        private ulong _state;
        private readonly ulong _inc;

        public Pcg32(ulong seed, ulong stream)
        {
            _state = 0UL;
            _inc = 0UL;
        }

        public uint NextUInt()
        {
            return 0u; // RED stub — no generator yet
        }

        public int NextInt(int maxExclusive)
        {
            return maxExclusive; // RED stub — deliberately outside [0, maxExclusive)
        }

        public ulong State => _state;
    }
}
