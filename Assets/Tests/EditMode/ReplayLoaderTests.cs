using System;
using System.Collections.Generic;
using BZ.Commands;
using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Contract for the golden-replay harness (plan 01-06, task 1): JSONL command-stream
    /// parsing, golden-hashes JSON parsing, and the replay runner's command-at-tick +
    /// checkpoint semantics — cross-checked against a hand-rolled SimWorld loop so the
    /// runner is proven against the sim, not against itself.
    /// </summary>
    public sealed class ReplayLoaderTests
    {
        [Test]
        public void ParseCommandsJsonl_ParsesSpawnAndMoveLines()
        {
            const string jsonl =
                "{\"tick\":0,\"type\":\"SpawnCmd\",\"actor\":3,\"args\":{}}\n" +
                "{\"tick\":12,\"type\":\"MoveCmd\",\"actor\":1,\"args\":{\"target\":7,\"dx\":1.5,\"dz\":-0.25}}\n";

            List<ReplayLoader.ScheduledCommand> parsed = ReplayLoader.ParseCommandsJsonl(jsonl);

            Assert.That(parsed.Count, Is.EqualTo(2), "one JSON object per line must yield one scheduled command per line");
            Assert.That(parsed[0].Tick, Is.EqualTo(0L));
            Assert.That(parsed[0].Command, Is.InstanceOf<SpawnCmd>());
            Assert.That(parsed[0].Command.Actor, Is.EqualTo(3), "the actor field must reach the command");
            Assert.That(parsed[1].Tick, Is.EqualTo(12L));
            Assert.That(parsed[1].Command, Is.InstanceOf<MoveCmd>());
            var move = (MoveCmd)parsed[1].Command;
            Assert.That(move.Actor, Is.EqualTo(1));
            Assert.That(move.TargetEntityId, Is.EqualTo(7), "args.target must reach MoveCmd");
            Assert.That(move.DeltaX, Is.EqualTo(1.5f), "args.dx must parse exactly (dyadic float)");
            Assert.That(move.DeltaZ, Is.EqualTo(-0.25f), "args.dz must parse exactly (dyadic float)");
        }

        [Test]
        public void ParseCommandsJsonl_SkipsBlankLines_AndPreservesSameTickFileOrder()
        {
            const string jsonl =
                "\n" +
                "{\"tick\":5,\"type\":\"SpawnCmd\",\"actor\":5,\"args\":{}}\n" +
                "\n" +
                "{\"tick\":5,\"type\":\"SpawnCmd\",\"actor\":6,\"args\":{}}\n" +
                "\n";

            List<ReplayLoader.ScheduledCommand> parsed = ReplayLoader.ParseCommandsJsonl(jsonl);

            Assert.That(parsed.Count, Is.EqualTo(2), "blank lines must be skipped, not treated as commands");
            Assert.That(parsed[0].Command.Actor, Is.EqualTo(5), "same-tick commands must keep file order (deterministic apply order)");
            Assert.That(parsed[1].Command.Actor, Is.EqualTo(6));
        }

        [Test]
        public void ParseCommandsJsonl_UnknownCommandType_ThrowsLoudly()
        {
            const string jsonl = "{\"tick\":1,\"type\":\"TeleportCmd\",\"actor\":0,\"args\":{}}\n";

            var ex = Assert.Throws<InvalidOperationException>(
                () => ReplayLoader.ParseCommandsJsonl(jsonl),
                "an unknown command type is a corrupt/typo'd golden — it must throw, never silently no-op (trust boundary)");
            Assert.That(ex.Message, Does.Contain("TeleportCmd"), "the error must name the offending type");
        }

        [Test]
        public void ParseGoldenJson_ParsesSchemaSeedTicksAndHashes()
        {
            const string json =
                "{\"schema\":1,\"seed\":123456789,\"finalTick\":600," +
                "\"finalHash\":\"0x0123456789abcdef\"," +
                "\"checkpoints\":{\"100\":\"0xdeadbeefdeadbeef\",\"300\":\"0x00000000000000ff\"}}";

            ReplayLoader.GoldenHashes golden = ReplayLoader.ParseGoldenJson(json);

            Assert.That(golden.Schema, Is.EqualTo(1));
            Assert.That(golden.Seed, Is.EqualTo(123456789UL), "the replay must run on the seed the golden records");
            Assert.That(golden.FinalTick, Is.EqualTo(600L));
            Assert.That(golden.FinalHash, Is.EqualTo(0x0123456789abcdefUL), "finalHash must parse as the full 64-bit value");
            Assert.That(golden.Checkpoints.Count, Is.EqualTo(2));
            Assert.That(golden.Checkpoints[100L], Is.EqualTo(0xdeadbeefdeadbeefUL));
            Assert.That(golden.Checkpoints[300L], Is.EqualTo(0x00000000000000ffUL));
        }

        [Test]
        public void LoadCommands_ReadsTheCommittedGoldenStream()
        {
            List<ReplayLoader.ScheduledCommand> commands = ReplayLoader.LoadCommands();

            Assert.That(commands.Count, Is.EqualTo(9), "the committed walking-skeleton stream carries exactly 9 commands");
            Assert.That(commands[0].Tick, Is.EqualTo(0L));
            Assert.That(commands[0].Command, Is.InstanceOf<SpawnCmd>());
            Assert.That(commands[0].Command.Actor, Is.EqualTo(0));
            var move = commands[2].Command as MoveCmd;
            Assert.That(move, Is.Not.Null, "third committed command is the tick-10 MoveCmd");
            Assert.That(commands[2].Tick, Is.EqualTo(10L));
            Assert.That(move.TargetEntityId, Is.EqualTo(1));
            Assert.That(move.DeltaX, Is.EqualTo(1.5f));
            Assert.That(move.DeltaZ, Is.EqualTo(-0.25f));
            Assert.That(commands[8].Tick, Is.EqualTo(580L), "last committed command is the tick-580 SpawnCmd");
            Assert.That(commands[8].Command, Is.InstanceOf<SpawnCmd>());
            Assert.That(commands[8].Command.Actor, Is.EqualTo(2));
        }

        [Test]
        public void RunReplay_MatchesAHandRolledSimLoop_AndCapturesCheckpointHashes()
        {
            // Hand-rolled reference loop: the runner must agree with a manually driven
            // SimWorld + CommandBus, tick for tick — proving its command-at-tick and
            // checkpoint semantics against the sim itself, not against its own output.
            var world = new SimWorld(77UL);
            var bus = new CommandBus();
            ulong expectedCheckpoint = 0UL;
            for (int t = 0; t < 5; t++)
            {
                if (t == 0)
                {
                    bus.Enqueue(new SpawnCmd(0));
                }

                if (t == 2)
                {
                    bus.Enqueue(new MoveCmd(0, 1, 0.5f, 0f));
                }

                world.Step(bus.Drain());
                if (world.Tick == 3L)
                {
                    expectedCheckpoint = world.ComputeStateHash();
                }
            }

            ulong expectedFinal = world.ComputeStateHash();
            Assert.That(expectedFinal, Is.Not.EqualTo(0UL), "sanity: a real world hash is never the stub zero");

            var schedule = new List<ReplayLoader.ScheduledCommand>
            {
                new ReplayLoader.ScheduledCommand(0L, new SpawnCmd(0)),
                new ReplayLoader.ScheduledCommand(2L, new MoveCmd(0, 1, 0.5f, 0f)),
            };

            ReplayLoader.ReplayResult result = ReplayLoader.RunReplay(77UL, schedule, 5L, new long[] { 3L });

            Assert.That(result.CheckpointHashes.ContainsKey(3L), Is.True,
                "a checkpoint hash must be captured when world.Tick reaches the checkpoint tick");
            Assert.That(result.CheckpointHashes[3L], Is.EqualTo(expectedCheckpoint),
                "checkpoint semantics: hash at world.Tick == N (commands at tick N-1 inside, commands at tick N outside)");
            Assert.That(result.FinalHash, Is.EqualTo(expectedFinal),
                "the runner's final hash must equal the hand-rolled loop's final hash");
        }
    }
}
