using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Determinism contract for the seeded per-stream RNG (plan 01-05, task 1).
    /// Same seed + stream must reproduce bit-identical sequences; distinct streams
    /// from the same seed must diverge — the guarantee golden replays stand on.
    /// </summary>
    public sealed class Pcg32Tests
    {
        [Test]
        public void SameSeedSameStream_TwoInstances_YieldIdenticalSequence()
        {
            var a = new Pcg32(12345UL, 1UL);
            var b = new Pcg32(12345UL, 1UL);

            for (int i = 0; i < 1000; i++)
            {
                Assert.That(b.NextUInt(), Is.EqualTo(a.NextUInt()), $"sequence diverged at draw {i}");
            }
        }

        [Test]
        public void SameSeedDifferentStreams_YieldDifferentSequences()
        {
            var s1 = new Pcg32(12345UL, 1UL);
            var s2 = new Pcg32(12345UL, 2UL);

            bool anyDifferent = false;
            for (int i = 0; i < 100; i++)
            {
                if (s1.NextUInt() != s2.NextUInt())
                {
                    anyDifferent = true;
                    break;
                }
            }

            Assert.That(anyDifferent, Is.True,
                "streams 1 and 2 produced identical first 100 draws — per-stream isolation is broken");
        }

        [Test]
        public void NextInt_AlwaysWithinZeroInclusiveToMaxExclusive()
        {
            var rng = new Pcg32(999UL, 1UL);

            for (int i = 0; i < 10_000; i++)
            {
                int v = rng.NextInt(7);
                Assert.That(v, Is.InRange(0, 6), $"NextInt(7) returned a value outside [0, 7) at draw {i}");
            }
        }

        [Test]
        public void State_AdvancesOnDraw_AndStaysIdenticalAcrossTwinInstances()
        {
            var a = new Pcg32(42UL, 3UL);
            var b = new Pcg32(42UL, 3UL);
            ulong initial = a.State;

            a.NextUInt();
            b.NextUInt();

            Assert.That(a.State, Is.Not.EqualTo(initial), "State did not advance after a draw");
            Assert.That(a.State, Is.EqualTo(b.State), "twin instances diverged in State after identical draws");
        }

        [Test]
        public void KnownVector_Seed42Stream54_MatchesReferencePcg32Output()
        {
            // Pins the algorithm identity: PCG-XSH-RR 32 (pcg-random.org demo values for
            // seed=42, initseq=54), cross-checked against an independent from-scratch
            // implementation at execution time. If this fails, the generator is not PCG32.
            var rng = new Pcg32(42UL, 54UL);
            uint[] expected = { 0xa15c02b7u, 0x7b47f409u, 0xba1d3330u, 0x83d2f293u, 0xbfa4784bu, 0xcbed606eu };

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(rng.NextUInt(), Is.EqualTo(expected[i]), $"known-vector mismatch at draw {i}");
            }
        }
    }
}
