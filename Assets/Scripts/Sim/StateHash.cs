namespace BZ.Sim
{
    /// <summary>
    /// FNV-1a 64 hash over a canonical field walk — the sim's self-hash primitive for
    /// golden replays. Order-sensitive by construction. Floats are NEVER hashed as raw
    /// bits: <see cref="AddQuantized"/> quantizes to 1/1024 world units first
    /// (CSHARP-STYLE deterministic-math rule 2 — raw-bit hashing desyncs across machines).
    /// </summary>
    public struct StateHash
    {
        private const ulong OffsetBasis = 14695981039346656037UL;
        private const ulong Prime = 1099511628211UL;

        /// <summary>
        /// Quantization grain for hashed floats: 1/1024 world units. One named constant —
        /// a seam, not cement (Phase 3 trajectory work may renegotiate the grain).
        /// </summary>
        private const float QuantizationScale = 1024f;

        private ulong _h;

        public static StateHash New() => new StateHash { _h = OffsetBasis };

        private void AddByte(byte b)
        {
            _h ^= b;
            _h *= Prime;
        }

        /// <summary>Fold 8 little-endian bytes of the value into the hash (order-sensitive).</summary>
        public void Add(ulong v)
        {
            for (int i = 0; i < 8; i++)
            {
                AddByte((byte)(v >> (i * 8)));
            }
        }

        public void Add(long v) => Add((ulong)v);

        public void Add(int v) => Add((ulong)(uint)v);

        /// <summary>
        /// Fold a float by quantizing to 1/1024 world units and hashing the resulting
        /// integer. Never hashes raw float bits.
        /// </summary>
        public void AddQuantized(float v) => Add((long)System.Math.Round(v * QuantizationScale));

        public readonly ulong Value => _h;
    }
}
