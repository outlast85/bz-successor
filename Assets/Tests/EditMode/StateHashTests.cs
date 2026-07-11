using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Contract for the FNV-1a 64 state hash (plan 01-05, task 1): deterministic,
    /// order-sensitive, and floats are always quantized (1/1024 world units) —
    /// never hashed as raw bits.
    /// </summary>
    public sealed class StateHashTests
    {
        [Test]
        public void New_StartsAtFnv1a64OffsetBasis()
        {
            Assert.That(StateHash.New().Value, Is.EqualTo(14695981039346656037UL),
                "StateHash.New() must start at the FNV-1a 64 offset basis");
        }

        [Test]
        public void KnownVector_AddOneUlong_MatchesReferenceFnv1a64()
        {
            // Pins the byte-walk + prime: FNV-1a 64 over little-endian bytes
            // 01 00 00 00 00 00 00 00, computed with an independent from-scratch
            // implementation at execution time. Fails if the prime or walk changes.
            var h = StateHash.New();
            h.Add(1UL);

            Assert.That(h.Value, Is.EqualTo(9929646806074584996UL));
        }

        [Test]
        public void SameSequence_TwoBuilders_ProduceIdenticalValue()
        {
            var a = StateHash.New();
            a.Add(7UL);
            a.Add(-3L);
            a.Add(42);

            var b = StateHash.New();
            b.Add(7UL);
            b.Add(-3L);
            b.Add(42);

            Assert.That(a.Value, Is.EqualTo(b.Value), "identical Add sequences must reproduce the same hash");
        }

        [Test]
        public void OrderMatters_AbDiffersFromBa()
        {
            var ab = StateHash.New();
            ab.Add(1UL);
            ab.Add(2UL);

            var ba = StateHash.New();
            ba.Add(2UL);
            ba.Add(1UL);

            Assert.That(ab.Value, Is.Not.EqualTo(ba.Value), "hash must be order-sensitive");
        }

        [Test]
        public void AddQuantized_OneOver1024_HashesAsTheQuantizedIntegerOne()
        {
            var quantized = StateHash.New();
            quantized.AddQuantized(1.0f / 1024f);

            var integer = StateHash.New();
            integer.Add(1L);

            Assert.That(quantized.Value, Is.EqualTo(integer.Value),
                "AddQuantized must hash the quantized integer, never raw float bits");
        }

        [Test]
        public void AddQuantized_TwoFloatsInSameBucket_HashIdentically()
        {
            // 100.25/1024 and 100.375/1024 are exact dyadic floats inside the same
            // 1/1024 bucket (both round to 100) — no float fuzz in this test.
            var a = StateHash.New();
            a.AddQuantized(100.25f / 1024f);

            var b = StateHash.New();
            b.AddQuantized(100.375f / 1024f);

            Assert.That(a.Value, Is.EqualTo(b.Value), "floats inside one 1/1024 bucket must hash identically");
        }

        [Test]
        public void AddQuantized_AdjacentBuckets_HashDifferently()
        {
            var bucket100 = StateHash.New();
            bucket100.AddQuantized(100.25f / 1024f);

            var bucket101 = StateHash.New();
            bucket101.AddQuantized(101.25f / 1024f);

            Assert.That(bucket100.Value, Is.Not.EqualTo(bucket101.Value),
                "adjacent 1/1024 buckets must hash differently");
        }
    }
}
