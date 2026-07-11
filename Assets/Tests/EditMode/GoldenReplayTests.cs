using System.Collections.Generic;
using NUnit.Framework;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// THE determinism proof (plan 01-06, task 2 — ROADMAP SC1). Replays the committed
    /// TestData/goldens command stream through SimWorld and asserts byte-identical logic
    /// state against the committed hashes:
    ///   SC-1b — checkpoint + final hashes reproduce the golden exactly;
    ///   SC-1c — the identical replay run twice in-process yields identical hashes
    ///           (catches static/shared mutable state);
    ///   SC-1d — same-arch (linux-x64) stability: this same golden holds in CI (Plan 08).
    /// These tests only READ the golden. A mismatch is a determinism regression or an
    /// intentional sim change — never "fix" it by rewriting the golden (T-06-03);
    /// regeneration is a deliberate reviewed commit via GoldenGeneration.
    /// </summary>
    public sealed class GoldenReplayTests
    {
        [Test]
        public void CommittedGolden_ReplayReproducesCheckpointAndFinalHashes()
        {
            ReplayLoader.GoldenHashes golden = ReplayLoader.LoadGolden();
            Assert.That(golden.Checkpoints.Count, Is.GreaterThanOrEqualTo(2),
                "the golden must carry at least two checkpoints (plan acceptance)");

            ReplayLoader.ReplayResult result = ReplayLoader.RunReplay(
                golden.Seed, ReplayLoader.LoadCommands(), golden.FinalTick, golden.Checkpoints.Keys);

            // Accumulate every mismatch (checkpoints AND final) before asserting, so a
            // red run reports exactly WHERE the replay first diverged — the debugging
            // signal a golden exists to give. NUnit 3.5 has no Assert.Multiple.
            var mismatches = new List<string>();
            foreach (KeyValuePair<long, ulong> checkpoint in golden.Checkpoints)
            {
                ulong actual = result.CheckpointHashes[checkpoint.Key];
                if (actual != checkpoint.Value)
                {
                    mismatches.Add($"checkpoint {checkpoint.Key}: golden 0x{checkpoint.Value:x16} vs replay 0x{actual:x16}");
                }
            }

            if (result.FinalHash != golden.FinalHash)
            {
                mismatches.Add($"finalHash: golden 0x{golden.FinalHash:x16} vs replay 0x{result.FinalHash:x16}");
            }

            Assert.That(mismatches, Is.Empty,
                "SC-1b: the committed golden must be reproduced hash-for-hash. Any entry here is a determinism " +
                "regression or an intentional sim change — regenerate deliberately per T-06-03, never auto-fix.");
        }

        [Test]
        public void ReplayTwice()
        {
            // SC-1c: the identical seed + stream, replayed twice IN-PROCESS, must produce
            // identical hashes at every capture point. Any static/shared mutable state in
            // the sim leaks across runs and reds this test.
            ReplayLoader.GoldenHashes golden = ReplayLoader.LoadGolden();
            List<ReplayLoader.ScheduledCommand> schedule = ReplayLoader.LoadCommands();

            ReplayLoader.ReplayResult first = ReplayLoader.RunReplay(
                golden.Seed, schedule, golden.FinalTick, golden.Checkpoints.Keys);
            ReplayLoader.ReplayResult second = ReplayLoader.RunReplay(
                golden.Seed, schedule, golden.FinalTick, golden.Checkpoints.Keys);

            foreach (long checkpointTick in golden.Checkpoints.Keys)
            {
                Assert.That(second.CheckpointHashes[checkpointTick], Is.EqualTo(first.CheckpointHashes[checkpointTick]),
                    $"SC-1c: checkpoint {checkpointTick} must be identical across two in-process replays " +
                    "(a difference means static/shared mutable state)");
            }

            Assert.That(second.FinalHash, Is.EqualTo(first.FinalHash),
                "SC-1c: the final hash must be identical across two in-process replays");
        }

        [Test]
        public void DifferentSeedDiffers()
        {
            // The sabotage-shaped assertion for SC-1b: a golden that cannot tell two
            // different histories apart proves nothing (threat T-06-01). A different
            // seed changes the RNG stream states SimWorld folds into its hash, so the
            // replay's finalHash must diverge from the committed golden.
            ReplayLoader.GoldenHashes golden = ReplayLoader.LoadGolden();
            List<ReplayLoader.ScheduledCommand> schedule = ReplayLoader.LoadCommands();

            ReplayLoader.ReplayResult otherSeed = ReplayLoader.RunReplay(
                golden.Seed + 1UL, schedule, golden.FinalTick, golden.Checkpoints.Keys);

            Assert.That(otherSeed.FinalHash, Is.Not.EqualTo(golden.FinalHash),
                "SC-1d/T-06-01: a different seed MUST produce a different finalHash — otherwise the golden " +
                "does not discriminate and the determinism proof is theater");

            // Sabotage S-E exposed an under-assertion: comparing only against the
            // committed constant stays green even when the hash stops depending on the
            // seed at all (e.g. RNG stream states no longer folded). Also demand
            // in-process discrimination: same stream, two seeds, two different hashes.
            ReplayLoader.ReplayResult goldenSeed = ReplayLoader.RunReplay(
                golden.Seed, schedule, golden.FinalTick, golden.Checkpoints.Keys);
            Assert.That(otherSeed.FinalHash, Is.Not.EqualTo(goldenSeed.FinalHash),
                "T-06-01: the seed must genuinely influence hashed state (RNG stream states are folded) — " +
                "identical hashes across seeds mean the golden cannot discriminate seeds");
        }
    }
}
