using BZ.Commands;

namespace BZ.Sim
{
    /// <summary>
    /// One simulated entity. Every entity carries an owner <see cref="AuthorityId"/>
    /// from day 0 (ROADMAP SC-2c) — the seam Phase-12 server-side authority validation
    /// builds on. Position floats are quantized at hash time by the world's state hash,
    /// never hashed as raw bits.
    /// </summary>
    public sealed class SimEntity
    {
        /// <summary>Deterministic id assigned by the world's counter (never Guid/random).</summary>
        public int Id { get; }

        /// <summary>
        /// Owning authority. Defaults to <see cref="AuthorityIds.Local"/>. Settable
        /// because ownership can transfer (a hijacked hull changes hands).
        /// </summary>
        public int AuthorityId { get; set; }

        public float PosX { get; set; }

        public float PosZ { get; set; }

        public SimEntity(int id)
            : this(id, AuthorityIds.Local)
        {
        }

        public SimEntity(int id, int authorityId)
        {
            Id = id;
            AuthorityId = authorityId;
        }
    }
}
