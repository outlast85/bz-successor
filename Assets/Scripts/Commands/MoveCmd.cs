namespace BZ.Commands
{
    /// <summary>
    /// Command: displace a target entity by a fixed delta. Minimal exemplar proving
    /// deterministic command-driven mutation; real movement arrives with the tank phases.
    /// </summary>
    public sealed class MoveCmd : ICommand
    {
        public int Actor { get; }

        public int TargetEntityId { get; }

        public float DeltaX { get; }

        public float DeltaZ { get; }

        public MoveCmd(int actor, int targetEntityId, float deltaX, float deltaZ)
        {
            Actor = actor;
            TargetEntityId = targetEntityId;
            DeltaX = deltaX;
            DeltaZ = deltaZ;
        }
    }
}
