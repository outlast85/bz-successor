using BZ.Commands;
using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// SC-1a contract (plan 01-05, task 2): a fixed-tick, engine-free world that owns an
    /// integer tick counter, runs N ticks headless with no player loop, and hashes its
    /// own state deterministically (tick + entity ids + authority ids + positions + RNG
    /// stream states).
    /// </summary>
    public sealed class SimWorldTests
    {
        [Test]
        public void NewWorld_StartsAtTickZero()
        {
            Assert.That(new SimWorld(1UL).Tick, Is.EqualTo(0L));
        }

        // DELIBERATE_RED (01-08 CI-gate proof): asserts a falsehood so CI must go
        // red and block the push. Reverted immediately in the next commit. This
        // method must NOT exist in any lasting state of the repo.
        [Test]
        public void DeliberateRed_ProvesCiGateBlocks()
        {
            Assert.That(1, Is.EqualTo(2), "intentional failure — CI gate proof, revert follows");
        }

        [Test]
        public void TickRate_IsTheSingleConstantSixty()
        {
            Assert.That(SimWorld.TickRate, Is.EqualTo(60));
        }

        [Test]
        public void StepN_AdvancesTickToExactlyN()
        {
            var world = new SimWorld(1UL);

            for (int i = 0; i < 600; i++)
            {
                world.Step(CommandBuffer.Empty);
            }

            Assert.That(world.Tick, Is.EqualTo(600L), "Tick must be an owned integer counter — one increment per Step");
        }

        [Test]
        public void ScriptedHeadlessRun_600Ticks_TickAdvancesAndRosterHolds()
        {
            // SC-1a: a scripted in-code run, N ticks, headless, fixed-tick — no player loop.
            var world = new SimWorld(42UL);
            world.SpawnEntity(AuthorityIds.Local);
            world.SpawnEntity(5);

            for (int t = 0; t < 600; t++)
            {
                world.Step(CommandBuffer.Empty);
            }

            Assert.That(world.Tick, Is.EqualTo(600L));
            Assert.That(world.EntityCount, Is.EqualTo(2));
            Assert.That(world.FindEntity(1).AuthorityId, Is.EqualTo(AuthorityIds.Local));
            Assert.That(world.FindEntity(2).AuthorityId, Is.EqualTo(5));
        }

        [Test]
        public void SpawnEntity_AssignsSequentialIds_AndRosterIsQueryable()
        {
            var world = new SimWorld(9UL);
            SimEntity first = world.SpawnEntity(AuthorityIds.Local);
            SimEntity second = world.SpawnEntity(2);

            Assert.That(first.Id, Is.EqualTo(1), "entity ids come from a deterministic counter starting at 1");
            Assert.That(second.Id, Is.EqualTo(2));
            Assert.That(world.FindEntity(2), Is.SameAs(second));
            Assert.That(world.FindEntity(999), Is.Null, "unknown ids resolve to null, never throw");
        }

        [Test]
        public void ComputeStateHash_FoldsTick()
        {
            var world = new SimWorld(7UL);
            ulong before = world.ComputeStateHash();

            world.Step(CommandBuffer.Empty);

            Assert.That(world.ComputeStateHash(), Is.Not.EqualTo(before), "the hash must fold the tick counter");
        }

        [Test]
        public void ComputeStateHash_FoldsEntityPresence()
        {
            var withEntity = new SimWorld(7UL);
            withEntity.SpawnEntity(AuthorityIds.Local);
            var without = new SimWorld(7UL);

            Assert.That(withEntity.ComputeStateHash(), Is.Not.EqualTo(without.ComputeStateHash()),
                "the hash must fold entity ids (same seed, same tick — only the roster differs)");
        }

        [Test]
        public void ComputeStateHash_FoldsAuthorityId()
        {
            var world = new SimWorld(7UL);
            SimEntity entity = world.SpawnEntity(AuthorityIds.Local);
            ulong before = world.ComputeStateHash();

            entity.AuthorityId = 3;

            Assert.That(world.ComputeStateHash(), Is.Not.EqualTo(before), "the hash must fold every entity's AuthorityId");
        }

        [Test]
        public void ComputeStateHash_FoldsQuantizedPosition()
        {
            var world = new SimWorld(7UL);
            SimEntity entity = world.SpawnEntity(AuthorityIds.Local);
            ulong before = world.ComputeStateHash();

            entity.PosX = 1.5f;

            Assert.That(world.ComputeStateHash(), Is.Not.EqualTo(before), "the hash must fold entity positions (quantized)");
        }

        [Test]
        public void ComputeStateHash_FoldsRngStreamStates_DifferentSeedsDiffer()
        {
            Assert.That(new SimWorld(1UL).ComputeStateHash(), Is.Not.EqualTo(new SimWorld(2UL).ComputeStateHash()),
                "two fresh worlds differ only in RNG stream state — the hash must fold it");
        }

        [Test]
        public void ReplayTwice_SameSeedSameHistory_YieldsIdenticalFinalHash()
        {
            Assert.That(RunScenario(), Is.EqualTo(RunScenario()),
                "same seed + same history must reproduce the same final hash (no static/shared mutable state)");
        }

        private static ulong RunScenario()
        {
            var world = new SimWorld(123456789UL);
            world.SpawnEntity(AuthorityIds.Local);
            world.SpawnEntity(2);

            for (int i = 0; i < 300; i++)
            {
                world.Step(CommandBuffer.Empty);
            }

            return world.ComputeStateHash();
        }
    }
}
