using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// The ONE-SHOT golden generation path (plan 01-06, task 1). Never part of a normal
    /// test run — three independent gates keep it deliberate (threat T-06-03: a golden
    /// must never be auto-"fixed" to hide a real regression):
    ///   1. [Explicit] — skipped unless directly filtered;
    ///   2. env gate — ignored unless BZ_GENERATE_GOLDEN=1;
    ///   3. refuses to overwrite — an existing hashes file FAILS the test; deleting it
    ///      first (visible in git) is part of the deliberate, reviewed regeneration
    ///      commit, with the reason recorded in implementation-notes.md.
    /// Invocation (documented for regeneration):
    ///   BZ_GENERATE_GOLDEN=1 Unity -batchmode -nographics -runTests -testPlatform EditMode
    ///     -testFilter "BZ.Sim.Tests.GoldenGeneration.WriteGoldenHashes_OneShot"
    /// </summary>
    public sealed class GoldenGeneration
    {
        // The golden's identity: seed + horizon + checkpoint ticks. The seed matches the
        // 01-RESEARCH Pattern-4 exemplar — arbitrary on purpose; determinism must hold
        // for ANY seed (GoldenReplayTests.DifferentSeedDiffers proves discrimination).
        private const ulong Seed = 123456789UL;
        private const long FinalTick = 600L;
        private static readonly long[] CheckpointTicks = { 100L, 300L, 450L };

        [Test]
        [Explicit("One-shot golden generation — a deliberate, human-reviewed act (T-06-03); never CI, never auto-fix")]
        public void WriteGoldenHashes_OneShot()
        {
            if (Environment.GetEnvironmentVariable("BZ_GENERATE_GOLDEN") != "1")
            {
                Assert.Ignore("Golden generation is gated: set BZ_GENERATE_GOLDEN=1 and filter this test directly. " +
                              "Regeneration is a deliberate reviewed commit — record the reason in implementation-notes.md.");
            }

            string path = Path.Combine(ReplayLoader.GoldensDirectory, ReplayLoader.HashesFileName);
            if (File.Exists(path))
            {
                Assert.Fail($"Refusing to overwrite the committed golden at {path}. " +
                            "Regeneration is a deliberate reviewed commit: delete the file first (visible in git diff) " +
                            "and state why in implementation-notes.md (T-06-03).");
            }

            List<ReplayLoader.ScheduledCommand> schedule = ReplayLoader.LoadCommands();
            ReplayLoader.ReplayResult result =
                ReplayLoader.RunReplay(Seed, schedule, FinalTick, CheckpointTicks);

            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("  \"schema\": 1,\n");
            sb.Append($"  \"seed\": {Seed},\n");
            sb.Append($"  \"finalTick\": {FinalTick},\n");
            sb.Append($"  \"finalHash\": \"0x{result.FinalHash:x16}\",\n");
            sb.Append("  \"checkpoints\": {\n");
            for (int i = 0; i < CheckpointTicks.Length; i++)
            {
                string comma = i < CheckpointTicks.Length - 1 ? "," : string.Empty;
                sb.Append($"    \"{CheckpointTicks[i]}\": \"0x{result.CheckpointHashes[CheckpointTicks[i]]:x16}\"{comma}\n");
            }

            sb.Append("  }\n");
            sb.Append("}\n");

            Directory.CreateDirectory(ReplayLoader.GoldensDirectory);
            File.WriteAllText(path, sb.ToString());
            Debug.Log($"[GoldenGeneration] wrote {path}: seed={Seed} finalTick={FinalTick} " +
                      $"finalHash=0x{result.FinalHash:x16} checkpoints={CheckpointTicks.Length}");

            Assert.That(File.Exists(path), Is.True, "the golden hashes file must exist after generation");
        }
    }
}
