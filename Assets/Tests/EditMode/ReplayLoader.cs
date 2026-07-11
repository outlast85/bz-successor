using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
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
            return ParseCommandsJsonl(File.ReadAllText(Path.Combine(GoldensDirectory, CommandsFileName)));
        }

        /// <summary>Read + parse the committed golden hashes.</summary>
        public static GoldenHashes LoadGolden()
        {
            return ParseGoldenJson(File.ReadAllText(Path.Combine(GoldensDirectory, HashesFileName)));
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
            var schedule = new List<ScheduledCommand>();
            string[] lines = jsonlText.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                CommandLineDto dto = JsonUtility.FromJson<CommandLineDto>(line);
                ICommand command;
                switch (dto.type)
                {
                    case "SpawnCmd":
                        command = new SpawnCmd(dto.actor);
                        break;
                    case "MoveCmd":
                        command = new MoveCmd(dto.actor, dto.args.target, dto.args.dx, dto.args.dz);
                        break;
                    default:
                        throw new InvalidOperationException(
                            $"unknown command type '{dto.type}' on line {i + 1} — the golden stream is corrupt or the loader is out of date");
                }

                schedule.Add(new ScheduledCommand(dto.tick, command));
            }

            return schedule;
        }

        /// <summary>
        /// Parse the golden hashes JSON:
        /// {"schema":1,"seed":…,"finalTick":…,"finalHash":"0x…","checkpoints":{"100":"0x…",…}}.
        /// Hand-rolled field extraction because JsonUtility cannot deserialize the
        /// checkpoints dictionary (string-keyed object) and must not be trusted with
        /// ulong precision. Every required field missing = FormatException, loudly.
        /// </summary>
        public static GoldenHashes ParseGoldenJson(string json)
        {
            int schema = (int)MatchInteger(json, "schema");
            ulong seed = ulong.Parse(MatchRaw(json, "\"seed\"\\s*:\\s*(\\d+)", "seed"), CultureInfo.InvariantCulture);
            long finalTick = MatchInteger(json, "finalTick");
            ulong finalHash = ParseHex(MatchRaw(json, "\"finalHash\"\\s*:\\s*\"0x([0-9a-fA-F]{1,16})\"", "finalHash"));

            Match block = Regex.Match(json, "\"checkpoints\"\\s*:\\s*\\{(.*?)\\}", RegexOptions.Singleline);
            if (!block.Success)
            {
                throw new FormatException("golden hashes JSON is missing the 'checkpoints' object");
            }

            var checkpoints = new SortedDictionary<long, ulong>();
            foreach (Match entry in Regex.Matches(block.Groups[1].Value, "\"(\\d+)\"\\s*:\\s*\"0x([0-9a-fA-F]{1,16})\""))
            {
                checkpoints.Add(
                    long.Parse(entry.Groups[1].Value, CultureInfo.InvariantCulture),
                    ParseHex(entry.Groups[2].Value));
            }

            return new GoldenHashes(schema, seed, finalTick, finalHash, checkpoints);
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
            var byTick = new Dictionary<long, List<ICommand>>();
            for (int i = 0; i < schedule.Count; i++)
            {
                ScheduledCommand scheduled = schedule[i];
                if (scheduled.Tick < 0 || scheduled.Tick >= finalTick)
                {
                    throw new InvalidOperationException(
                        $"scheduled command at tick {scheduled.Tick} lies outside [0, {finalTick}) — it would never apply; the golden is inconsistent");
                }

                if (!byTick.TryGetValue(scheduled.Tick, out List<ICommand> bucket))
                {
                    bucket = new List<ICommand>();
                    byTick.Add(scheduled.Tick, bucket);
                }

                bucket.Add(scheduled.Command);
            }

            var checkpointSet = new HashSet<long>();
            foreach (long checkpointTick in checkpointTicks)
            {
                if (checkpointTick <= 0 || checkpointTick > finalTick)
                {
                    throw new InvalidOperationException(
                        $"checkpoint tick {checkpointTick} lies outside (0, {finalTick}] — it would never be captured");
                }

                checkpointSet.Add(checkpointTick);
            }

            var world = new SimWorld(seed);
            var bus = new CommandBus();
            var checkpointHashes = new Dictionary<long, ulong>();
            for (long t = 0; t < finalTick; t++)
            {
                if (byTick.TryGetValue(t, out List<ICommand> commands))
                {
                    for (int i = 0; i < commands.Count; i++)
                    {
                        bus.Enqueue(commands[i]);
                    }
                }

                world.Step(bus.Drain());
                if (checkpointSet.Contains(world.Tick))
                {
                    checkpointHashes[world.Tick] = world.ComputeStateHash();
                }
            }

            return new ReplayResult(checkpointHashes, world.ComputeStateHash());
        }

        private static long MatchInteger(string json, string field)
        {
            return long.Parse(MatchRaw(json, $"\"{field}\"\\s*:\\s*(-?\\d+)", field), CultureInfo.InvariantCulture);
        }

        private static string MatchRaw(string json, string pattern, string field)
        {
            Match match = Regex.Match(json, pattern);
            if (!match.Success)
            {
                throw new FormatException($"golden hashes JSON is missing or malforms the '{field}' field");
            }

            return match.Groups[1].Value;
        }

        private static ulong ParseHex(string hexDigits)
        {
            return ulong.Parse(hexDigits, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        // Serialization DTOs for JsonUtility — public lowercase fields mirror the JSON
        // keys exactly (a deliberate, contained exception to the _camelCase field rule).
#pragma warning disable 0649 // fields assigned by JsonUtility reflection
        [Serializable]
        private sealed class CommandLineDto
        {
            public long tick;
            public string type;
            public int actor;
            public MoveArgsDto args;
        }

        [Serializable]
        private sealed class MoveArgsDto
        {
            public int target;
            public float dx;
            public float dz;
        }
#pragma warning restore 0649
    }
}
