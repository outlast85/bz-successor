namespace BZ.Sim
{
    /// <summary>
    /// One simulated entity. RED-stage stub: compiles so the failing tests can run;
    /// behavior lands next commit.
    /// </summary>
    public sealed class SimEntity
    {
        public int Id { get; }

        public int AuthorityId { get; set; }

        public float PosX { get; set; }

        public float PosZ { get; set; }

        public SimEntity(int id)
        {
            Id = 0;           // RED stub — ignores the id
            AuthorityId = -1; // RED stub — wrong default authority
        }

        public SimEntity(int id, int authorityId)
        {
            Id = 0;           // RED stub — ignores the id
            AuthorityId = -1; // RED stub — ignores the explicit authority
        }
    }
}
