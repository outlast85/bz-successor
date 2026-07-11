using System.Collections.Generic;
using System.IO;
using BZ.Commands;
using UnityEngine;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// Test-side golden-replay harness (plan 01-06, task 1): parses the committed JSONL
    /// command stream + hashes JSON and replays them through <see cref="SimWorld"/>.
    /// Lives in the test assembly on purpose — only BZ.Sim/BZ.Commands are engine-free;
    /// test asmdefs may use UnityEngine (here: Application.dataPath, JsonUtility).
    ///
    /// THIS CLASS ONLY EVER READS THE GOLDENS (threat T-06-03): on mismatch the tests go
    /// red — nothing here rewrites a golden. Regeneration lives solely in the explicit,
    /// env-gated GoldenGeneration fixture and is a deliberate, reviewed commit.
    /// </summary>
    public static class ReplayLoader
    {
        public const string CommandsFileName = "walking-skeleton.commands.jsonl";
        public const string HashesFileName = "walking-skeleton.hashes.json";

        /// <summary>TestData/goldens sits OUTSIDE Assets/ — no .meta files, no import cost.</summary>
        public static string GoldensDirectory =>
            Path.Combine(Application.dataPath, "..", "TestData", "goldens");

        /// <summary>One command bound to the sim tick it must be enqueued at.</summary>
        public sealed class ScheduledCommand
        {
            public long Tick { get; }

            public ICommand Command { get; }

            public ScheduledCommand(long tick, ICommand command)
            {
                Tick = tick;
                Command = command;
            }
        }

        /// <summary>The committed golden: seed + finalTick + finalHash + checkpoint hashes.</summary>
        public sealed class GoldenHashes
        {
            public int Schema { get; }

            public ulong Seed { get; }

            public long FinalTick { get; }

            public ulong FinalHash { get; }

            /// <summary>Checkpoint tick → expected state hash, iterated in ascending tick order.</summary>
            public SortedDictionary<long, ulong> Checkpoints { get; }

            public GoldenHashes(int schema, ulong seed, long finalTick, ulong finalHash,
                SortedDictionary<long, ulong> checkpoints)
            {
                Schema = schema;
                Seed = seed;
                FinalTick = finalTick;
                FinalHash = finalHash;
                Checkpoints = checkpoints;
            }
        }

        /// <summary>Hashes captured by one replay run.</summary>
        public sealed class ReplayResult
        {
            public Dictionary<long, ulong> CheckpointHashes { get; }

            public ulong FinalHash { get; }

            public ReplayResult(Dictionary<long, ulong> checkpointHashes, ulong finalHash)
            {
                CheckpointHashes = checkpointHashes;
                FinalHash = finalHash;
            }
        }

        /// <summary>Read + parse the committed command stream.</summary>
        public static List<ScheduledCommand> LoadCommands()
        {
            return ParseCommandsJsonl(string.Empty); // stub — not implemented yet (TDD RED)
        }

        /// <summary>Read + parse the committed golden hashes.</summary>
        public static GoldenHashes LoadGolden()
        {
            return ParseGoldenJson(string.Empty); // stub — not implemented yet (TDD RED)
        }

        /// <summary>
        /// Parse a JSONL command stream: one JSON object per line —
        /// {"tick":12,"type":"SpawnCmd","actor":0,"args":{...}}. Blank lines are skipped;
        /// same-tick ordering is file order; an unknown "type" must throw loudly (the
        /// deserialization path is a trust boundary — a typo'd command must never
        /// silently no-op).
        /// </summary>
        public static List<ScheduledCommand> ParseCommandsJsonl(string jsonlText)
        {
            return new List<ScheduledCommand>(); // stub — not implemented yet (TDD RED)
        }

        /// <summary>
        /// Parse the golden hashes JSON:
        /// {"schema":1,"seed":…,"finalTick":…,"finalHash":"0x…","checkpoints":{"100":"0x…",…}}.
        /// </summary>
        public static GoldenHashes ParseGoldenJson(string json)
        {
            return new GoldenHashes(0, 0UL, 0L, 0UL, new SortedDictionary<long, ulong>()); // stub (TDD RED)
        }

        /// <summary>
        /// Replay a schedule through a fresh SimWorld(seed) to finalTick.
        /// Semantics: commands scheduled at tick t are enqueued while world.Tick == t and
        /// applied by the Step that advances the world to t+1. A checkpoint hash for tick
        /// N is ComputeStateHash() taken when world.Tick == N — so commands at tick N-1
        /// are inside checkpoint N; commands at tick N are not.
        /// </summary>
        public static ReplayResult RunReplay(ulong seed, IReadOnlyList<ScheduledCommand> schedule,
            long finalTick, IEnumerable<long> checkpointTicks)
        {
            return new ReplayResult(new Dictionary<long, ulong>(), 0UL); // stub (TDD RED)
        }
    }
}
