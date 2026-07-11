namespace BZ.Commands
{
    /// <summary>
    /// Marker interface for a sim command — the wire format between input sources
    /// (tests today, players and the network later) and the deterministic sim.
    /// Every command names the authority that issued it: that field is the seed of
    /// the Phase-12 server-side validation surface.
    /// </summary>
    public interface ICommand
    {
        /// <summary>Authority id of the issuer (<see cref="AuthorityIds.Local"/> for offline play).</summary>
        int Actor { get; }
    }
}
