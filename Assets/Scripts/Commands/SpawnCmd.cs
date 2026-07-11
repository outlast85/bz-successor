namespace BZ.Commands
{
    /// <summary>
    /// Command: create a new sim entity owned by the issuing actor. Minimal exemplar
    /// of the drain-and-apply path (adding richer spawn parameters later is additive,
    /// never a refactor of the bus).
    /// </summary>
    public sealed class SpawnCmd : ICommand
    {
        public int Actor { get; }

        public SpawnCmd(int actor)
        {
            Actor = actor;
        }
    }
}
