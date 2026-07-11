using BZ.Commands;
using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Contract for the command path (plan 01-05, task 3): FIFO drain-once-per-tick
    /// semantics, command-driven entity mutation through SimWorld.Step, and the
    /// ignore-invalid groundwork for the future network validation surface.
    /// </summary>
    public sealed class CommandBusTests
    {
        [Test]
        public void EnqueueThenDrain_ReturnsFifoOrder_AndLeavesBusEmpty()
        {
            var bus = new CommandBus();
            var c1 = new SpawnCmd(0);
            var c2 = new SpawnCmd(1);
            var c3 = new MoveCmd(0, 1, 1f, 0f);
            bus.Enqueue(c1);
            bus.Enqueue(c2);
            bus.Enqueue(c3);

            CommandBuffer drained = bus.Drain();

            Assert.That(drained.Count, Is.EqualTo(3));
            Assert.That(drained[0], Is.SameAs(c1), "FIFO: first in must come out first");
            Assert.That(drained[1], Is.SameAs(c2));
            Assert.That(drained[2], Is.SameAs(c3));

            Assert.That(bus.Drain().Count, Is.EqualTo(0), "draining must leave the bus empty");
        }

        [Test]
        public void SpawnCmd_ThroughStep_CreatesEntityOwnedByTheActor()
        {
            var world = new SimWorld(1UL);
            var bus = new CommandBus();
            bus.Enqueue(new SpawnCmd(2));

            world.Step(bus.Drain());

            Assert.That(world.EntityCount, Is.EqualTo(1), "a SpawnCmd fed through Step must create exactly one entity");
            Assert.That(world.FindEntity(1).AuthorityId, Is.EqualTo(2),
                "the spawned entity's AuthorityId must equal the command's actor id");
        }

        [Test]
        public void MoveCmd_ThroughStep_UpdatesTargetEntityDeterministically()
        {
            var world = new SimWorld(1UL);
            var bus = new CommandBus();
            bus.Enqueue(new SpawnCmd(2));
            world.Step(bus.Drain());

            bus.Enqueue(new MoveCmd(2, 1, 1.5f, -0.25f));
            world.Step(bus.Drain());
            bus.Enqueue(new MoveCmd(2, 1, 1.5f, -0.25f));
            world.Step(bus.Drain());

            SimEntity entity = world.FindEntity(1);
            Assert.That(entity.PosX, Is.EqualTo(3.0f), "two +1.5 moves must accumulate to exactly 3.0 (dyadic — no float fuzz)");
            Assert.That(entity.PosZ, Is.EqualTo(-0.5f));
        }

        [Test]
        public void InvalidActorCommands_AreIgnoredWithoutThrowing()
        {
            var world = new SimWorld(1UL);
            var bus = new CommandBus();
            world.SpawnEntity(AuthorityIds.Local); // entity 1, sitting at the origin

            bus.Enqueue(new SpawnCmd(-1));
            bus.Enqueue(new MoveCmd(-7, 1, 9f, 9f));

            Assert.DoesNotThrow(() => world.Step(bus.Drain()), "invalid-actor commands must never crash the sim");
            Assert.That(world.EntityCount, Is.EqualTo(1), "a negative-actor SpawnCmd must not create an entity");
            Assert.That(world.FindEntity(1).PosX, Is.EqualTo(0f), "a negative-actor MoveCmd must not move anything");
        }

        [Test]
        public void MoveCmd_UnknownTargetEntity_IsIgnoredWithoutThrowing()
        {
            var world = new SimWorld(1UL);
            var bus = new CommandBus();
            bus.Enqueue(new MoveCmd(0, 999, 1f, 1f));

            Assert.DoesNotThrow(() => world.Step(bus.Drain()), "moving a nonexistent entity must be a no-op, not a crash");
            Assert.That(world.EntityCount, Is.EqualTo(0));
        }

        [Test]
        public void ScriptedCommandStream_RunsNTicksHeadless_WithDeterministicFinalHash()
        {
            // SC-1a, full form: an in-code scripted command stream fed at chosen ticks,
            // run headless for 120 fixed ticks, twice — identical final state hashes.
            SimWorld first = RunScriptedStream();
            SimWorld second = RunScriptedStream();

            Assert.That(first.Tick, Is.EqualTo(120L));
            Assert.That(first.EntityCount, Is.EqualTo(2));
            Assert.That(first.FindEntity(1).AuthorityId, Is.EqualTo(AuthorityIds.Local));
            Assert.That(first.FindEntity(2).AuthorityId, Is.EqualTo(2));
            Assert.That(first.FindEntity(1).PosX, Is.EqualTo(1.5f));
            Assert.That(first.FindEntity(2).PosZ, Is.EqualTo(4.0f));
            Assert.That(second.ComputeStateHash(), Is.EqualTo(first.ComputeStateHash()),
                "the same scripted stream must reproduce the same final hash");
        }

        private static SimWorld RunScriptedStream()
        {
            var world = new SimWorld(123456789UL);
            var bus = new CommandBus();

            for (int t = 0; t < 120; t++)
            {
                if (t == 0)
                {
                    bus.Enqueue(new SpawnCmd(AuthorityIds.Local));
                    bus.Enqueue(new SpawnCmd(2));
                }

                if (t == 10)
                {
                    bus.Enqueue(new MoveCmd(AuthorityIds.Local, 1, 1.5f, -0.25f));
                }

                if (t == 50)
                {
                    bus.Enqueue(new MoveCmd(2, 2, -3.0f, 4.0f));
                }

                world.Step(bus.Drain());
            }

            return world;
        }
    }
}
