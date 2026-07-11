namespace BZ.Sim
{
    /// <summary>
    /// Deterministic state-hash builder for the sim core.
    /// RED-stage stub: compiles so the failing tests can run; behavior lands next commit.
    /// </summary>
    public struct StateHash
    {
        private ulong _h;

        public static StateHash New() => default; // RED stub — no offset basis yet

        public void Add(ulong v)
        {
            // RED stub — folds nothing
        }

        public void Add(long v)
        {
            // RED stub — folds nothing
        }

        public void Add(int v)
        {
            // RED stub — folds nothing
        }

        public void AddQuantized(float v)
        {
            // RED stub — folds nothing
        }

        public ulong Value => _h;
    }
}
