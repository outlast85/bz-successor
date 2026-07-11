namespace BZ.Commands
{
    /// <summary>
    /// Day-0 authority vocabulary. Lives in BZ.Commands (the wire format) because
    /// BZ.Sim references ONLY BZ.Commands — placing it in BZ.Net would not compile
    /// across the seam. Every entity and command carries an owner authority id from
    /// day 0, so Phase-12 netcode authority is additive, never a retrofit.
    /// </summary>
    public static class AuthorityIds
    {
        /// <summary>The local (offline / single-player) authority — Phase-1 default owner of everything.</summary>
        public const int Local = 0;
    }
}
