namespace BZ.Sim
{
    /// <summary>
    /// Presence marker so <c>BZ.Sim</c> compiles to a real assembly even before any
    /// sim types exist. The Plan 06 architecture tests reflect on a type in this
    /// assembly (<c>typeof(BZ.Sim...).Assembly</c>) to assert the seam holds; an
    /// empty assembly would give them nothing to anchor on.
    /// </summary>
    internal static class _SimAssemblyMarker
    {
    }
}
