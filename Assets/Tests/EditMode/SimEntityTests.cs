using BZ.Commands;
using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// SC-2c contract (plan 01-05, task 2): every entity carries an AuthorityId from
    /// day 0, defaulting to AuthorityIds.Local (0).
    /// </summary>
    public sealed class SimEntityTests
    {
        [Test]
        public void NewEntity_DefaultsAuthorityToLocal()
        {
            var entity = new SimEntity(7);

            Assert.That(AuthorityIds.Local, Is.EqualTo(0), "day-0 vocabulary: Local must be 0");
            Assert.That(entity.AuthorityId, Is.EqualTo(AuthorityIds.Local),
                "an entity constructed without an explicit owner must default to the Local authority");
        }

        [Test]
        public void ExplicitAuthority_IsRespected()
        {
            var entity = new SimEntity(7, 3);

            Assert.That(entity.AuthorityId, Is.EqualTo(3));
        }

        [Test]
        public void Id_IsStored()
        {
            var entity = new SimEntity(7);

            Assert.That(entity.Id, Is.EqualTo(7));
        }
    }
}
