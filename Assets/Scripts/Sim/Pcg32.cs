namespace BZ.Sim
{
    /// <summary>
    /// Seeded, per-stream deterministic RNG — PCG-XSH-RR 32 (pcg-random.org, O'Neill,
    /// permissive license). Hand-rolled on purpose (01-RESEARCH "Deliberate hand-roll
    /// EXCEPTIONS"): the BCL's default RNG class is not guaranteed algorithm-stable
    /// across .NET versions (and is a banned token here), and Unity.Mathematics would
    /// drag engine surface into the engine-free core (CS0012 trap). Per-stream
    /// discipline: one instance per system (movement,
    /// combat, ...), all derived from the match seed with distinct stream ids, so adding
    /// an RNG consumer to one system never shifts another system's sequence.
    /// </summary>
    public struct Pcg32
    {
        private const ulong Multiplier = 6364136223846793005UL;

        private ulong _state;
        private readonly ulong _inc;

        public Pcg32(ulong seed, ulong stream)
        {
            _inc = (stream << 1) | 1UL;
            _state = 0UL;
            NextUInt();
            _state += seed;
            NextUInt();
        }

        /// <summary>Next 32-bit draw; advances the stream state (PCG output permutation XSH-RR).</summary>
        public uint NextUInt()
        {
            ulong old = _state;
            _state = old * Multiplier + _inc;
            uint xorshifted = (uint)(((old >> 18) ^ old) >> 27);
            int rot = (int)(old >> 59);
            return (xorshifted >> rot) | (xorshifted << (-rot & 31));
        }

        /// <summary>
        /// Uniform draw in [0, maxExclusive). Simple modulo mapping — the tiny modulo
        /// bias is acceptable for gameplay use and keeps the hot path branch-free.
        /// </summary>
        public int NextInt(int maxExclusive)
        {
            return (int)(NextUInt() % (uint)maxExclusive);
        }

        /// <summary>
        /// Raw stream state — folded into the world state hash so silent RNG misuse
        /// surfaces as replay divergence instead of hiding.
        /// </summary>
        public readonly ulong State => _state;
    }
}
