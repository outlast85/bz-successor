---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 06
subsystem: sim-core
tags: [determinism, golden-replay, jsonl, architecture-guards, anti-drift, tdd, sabotage, editmode]

# Dependency graph
requires:
  - phase: 01-05
    provides: SimWorld (fixed-tick + ComputeStateHash), Pcg32, StateHash, CommandBus/SpawnCmd/MoveCmd — the sim the golden replays
  - phase: 01-04
    provides: BZ.Sim/BZ.Commands engine-free asmdefs + BZ.Sim.Tests EditMode asmdef the guards reflect on
  - phase: 01-02
    provides: CSHARP-STYLE forbidden-token table the banned[] array mirrors (two-way contract T-02-01)
provides:
  - Committed golden — TestData/goldens/walking-skeleton.commands.jsonl (9 cmds/600 ticks) + walking-skeleton.hashes.json (seed 123456789, finalHash 0xbc41118b73bd79a4, checkpoints 100/300/450)
  - ReplayLoader — JSONL/JSON parse + RunReplay with pinned command-at-tick + checkpoint-hash semantics (reads goldens, never writes)
  - GoldenReplayTests — SC-1b checkpoint+final reproduction, SC-1c ReplayTwice, SC-1d/T-06-01 DifferentSeedDiffers (with in-process A/B assert)
  - ArchitectureTests — the SC-2b anti-drift trio: asmdef-flag text pin, assembly-reference reflection, 8-token banned-BCL source scan over Sim+Commands
  - GoldenGeneration — triple-gated one-shot regeneration path ([Explicit] + env var + refuse-to-overwrite)
affects: [01-07 walking skeleton, 01-08 CI (runs this suite; closes SC-1d's CI leg), Phase 3 trajectory goldens, Phase 12 netcode retrofit — every future replay/determinism regression leans on this harness]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Golden discipline: tests only READ goldens; regeneration = delete-first + reasoned commit through a triple-gated explicit fixture (T-06-03)"
    - "Replay semantics pinned: command at tick t applies during the Step to t+1; checkpoint N hashes at world.Tick == N"
    - "Golden-shaped tests carry an in-process A/B assert — a committed-constant comparison alone cannot prove input sensitivity (S-E lesson)"
    - "Mismatch accumulation over checkpoints+final in one assert — a red golden reports its first divergence point for debugging"
    - "Guard tests carry anti-vacuous sanity asserts (scan saw files; reflection saw BZ.Commands)"

key-files:
  created:
    - "TestData/goldens/walking-skeleton.commands.jsonl (9 commands, 4 entities, 3 actors, dyadic deltas — outside Assets/, no .meta by design)"
    - "TestData/goldens/walking-skeleton.hashes.json (schema 1, seed 123456789, finalTick 600, finalHash + 3 checkpoints)"
    - "Assets/Tests/EditMode/ReplayLoader.cs (ParseCommandsJsonl via JsonUtility; ParseGoldenJson hand-rolled regex — ulong + string-keyed dict; RunReplay)"
    - "Assets/Tests/EditMode/ReplayLoaderTests.cs (6 tests incl. hand-rolled-loop cross-check of the runner)"
    - "Assets/Tests/EditMode/GoldenReplayTests.cs (CommittedGolden…, ReplayTwice, DifferentSeedDiffers)"
    - "Assets/Tests/EditMode/ArchitectureTests.cs (SimAsmdef_HasNoEngineReferences_True, SimAssembly_ReferencesOnlyCommands, SimSource_HasNoBannedBclTokens)"
    - "Assets/Tests/EditMode/GoldenGeneration.cs (WriteGoldenHashes_OneShot — [Explicit] + BZ_GENERATE_GOLDEN=1 + refuses overwrite)"
  modified:
    - "docs/agent/CSHARP-STYLE.md (§5: scan scope now names Sim AND Commands + comments-count warning — kept in lockstep with the test, same commit)"
    - ".planning/phases/01-.../implementation-notes.md (golden seed rationale + full sabotage matrix + landmines)"

key-decisions:
  - "banned[] = 8 tokens (plan enumerated 7): Guid.NewGuid added because the acceptance clause 'matches CSHARP-STYLE.md' outranks the plan's own list"
  - "Guard 3 scans Assets/Scripts/Commands too — CSHARP-STYLE §2 forbids the tokens in the WHOLE engine-free core; doc §5 updated in the same commit"
  - "DifferentSeedDiffers strengthened with replay(seed+1) != replay(seed) after sabotage S-E proved the committed-constant compare alone was theater-prone"
  - "commands.jsonl committed at RED (authored fixture the tests read); hashes.json in its own deliberate generation commit — the reviewed-act intent preserved, artifact isolated"
  - "Generation triple-gated instead of the plan's single [Explicit] — accidental regeneration made structurally impossible"

patterns-established:
  - "Sabotage a golden per-vector and solo — batched perturbations blur which assert bit; S-A proved checkpoint asserts individually load-bearing (final stayed green)"
  - "Unused asmdef references never reach assembly metadata; Guard 2 catches first USE — and today Unity's cycle detector rejects Sim→View before anything else runs"
  - "Full-suite XML legitimately reports skipped=1 (the explicit generator); a second skip is a regression signal"

requirements-completed: [SC-1b, SC-1c, SC-2b]
requirements-partial: [SC-1d — same-arch stability proven across 4 local batchmode processes; the CI-runner leg lands with Plan 08]

# Metrics
duration: ~40min
completed: 2026-07-12
---

# Phase 1 Plan 06: Golden Replay + Architecture Guards Summary

**A committed JSONL command stream + hash golden that SimWorld reproduces hash-for-hash across independent processes (checkpoints 100/300/450 + final 0xbc41118b73bd79a4), plus the sabotage-proven three-guard anti-drift net over the engine-free seam — SC-1b/1c and SC-2b closed, SC-1d local leg proven.**

## Performance

- **Duration:** ~40 min
- **Started:** 2026-07-11T22:16:49Z
- **Completed:** 2026-07-11T~22:55Z (UTC; local date 2026-07-12)
- **Tasks:** 3 (T1 full TDD RED→GREEN; T2/T3 green-on-arrival by design, RED-proven via sabotage per plan)
- **Files:** 12 created (5 .cs + 5 .meta + 2 goldens), 2 modified (CSHARP-STYLE.md, implementation-notes.md)
- **Unity batchmode runs:** 15 (1 RED, 2 GREEN, 1 generation, 8 sabotage incl. 1 cyclic-compile abort, 2 green confirms, 1 terminal full suite)

## Terminal Test Evidence (parsed from results XML, not exit codes)

`artifacts/editmode-full.xml` (full EditMode suite on the final tree `6d52c40`):

> test-run **result="Passed"** — total **45**, passed **44**, failed **0**, inconclusive 0, **skipped 1** (the `[Explicit]` generator `WriteGoldenHashes_OneShot` — by design, permanent)

| Fixture | Result |
|---|---|
| BZ.Sim.Tests.Pcg32Tests | 5/5 |
| BZ.Sim.Tests.StateHashTests | 7/7 |
| BZ.Sim.Tests.SimEntityTests | 3/3 |
| BZ.Sim.Tests.SimWorldTests | 11/11 |
| BZ.Sim.Tests.CommandBusTests | 6/6 |
| **BZ.Sim.Tests.ReplayLoaderTests** (new) | 6/6 |
| **BZ.Sim.Tests.GoldenReplayTests** (new) | 3/3 |
| **BZ.Sim.Tests.ArchitectureTests** (new) | 3/3 |
| BZ.Sim.Tests.GoldenGeneration | 1 skipped (explicit) |

Plan verify gates also individually green: `editmode-golden.xml` result="Passed" (task 2 filter) and `editmode-arch.xml` result="Passed" (task 3 filter); `GOLDEN_OK` file checks passed.

## Accomplishments

- **SC-1b proven:** the committed stream replayed through `SimWorld(123456789)` reproduces all three checkpoint hashes AND `finalHash 0xbc41118b73bd79a4` — and the golden **discriminates**: a one-tick command nudge, a 0.25-unit delta change, and a seed change each went red (implementation-notes sabotage matrix).
- **SC-1c proven:** `ReplayTwice` runs the identical replay twice in-process and compares every capture point; a scratch static-state injection redded it exactly as designed.
- **SC-1d (local leg) proven:** the same committed hashes reproduced in **four independent batchmode processes** (generation, two filtered runs, terminal full suite) on linux-x64 — the CI-runner leg is Plan 08's single remaining step.
- **SC-2b proven:** all three guards hold and each was independently driven red: flag flip → Guard 1; a genuinely USED `BZ.View` type reaching Sim metadata → Guard 2; real `DateTime.Now` code in Sim → Guard 3 naming file+token.
- **The banned[] ↔ CSHARP-STYLE contract is exact both ways:** 8 scan tokens ↔ 8 compiler-silent doc rows (mapping spelled out in the test comment), doc §5 names the test, scan scope + comments-count rule now written into the doc in the same commit.
- **Test-strength catch (the sabotage law paying rent):** S-E exposed that the original DifferentSeedDiffers could not fail when the hash stopped depending on the seed — fixed with an in-process A/B assert before the plan closed. A weak determinism test would have been the most expensive kind of debt this project can carry.

## Task Commits

| # | Commit | Gate | Content |
|---|---|---|---|
| 1 | `84fea89` | test (RED) | ReplayLoaderTests (6 failing at assertion level) + inert loader stub + authored commands.jsonl fixture |
| 2 | `9bc22e8` | feat (GREEN) | ReplayLoader implementation — 6/6 (incl. hand-rolled-loop cross-check) |
| 3 | `30a9eac` | feat (deliberate) | Generated walking-skeleton.hashes.json + the triple-gated GoldenGeneration fixture |
| 4 | `e4ececd` | test | GoldenReplayTests — 3/3 green vs committed golden |
| 5 | `99ec517` | test (strengthen) | DifferentSeedDiffers in-process A/B assert (sabotage S-E finding) |
| 6 | `6d52c40` | test | ArchitectureTests trio + CSHARP-STYLE §5 scope sync |
| 7 | (this commit) | docs | SUMMARY + implementation-notes |

## Deviations from Plan

All documented in full in implementation-notes.md; none architectural:

1. **+2 files beyond files_modified** — ReplayLoaderTests.cs (task 1 is tdd=true; the loader needed RED-first tests) and GoldenGeneration.cs (isolated so fixture-level filters can never select the writer).
2. **Golden committed across two commits** — jsonl at RED (it is the tests' fixture), hashes.json in its own deliberate reasoned commit; the plan's reviewed-act intent preserved.
3. **Guard 3 scope = Sim + Commands** (doc §2 covers both); CSHARP-STYLE §5 updated same commit.
4. **8 banned tokens, not 7** — Guid.NewGuid mirrors the doc table per the acceptance's "matches CSHARP-STYLE.md" clause.
5. **[Rule 1-shaped test fix] DifferentSeedDiffers strengthened** after S-E; extra commit `99ec517`.
6. **Generation gates hardened** beyond the plan's ask (three independent gates).
7. **Plan's literal Guard-2 sabotage is impossible as written** — an asmdef-ref-only edit is (a) a cyclic-dependency compile abort in today's graph and (b) invisible in metadata if unused; the executed sabotage broke the cycle in scratch and USED a View type (landmines recorded for future phases).

## Threat Model Outcomes

- **T-06-01 (golden can't discriminate):** mitigated and proven — S-A/S-B/S-C data perturbations red; S-F constant-hash reds the discrimination assert; strengthened in-process A/B assert closes the S-E gap.
- **T-06-02 (silent seam erosion):** mitigated — each guard vector independently red-proven.
- **T-06-03 (golden auto-"fixed"):** mitigated structurally — loader never writes; generator refuses to overwrite, env-gated, explicit; regeneration protocol documented in the notes and in the generator's failure message itself.
- No new threat surface introduced (test-side code + committed text data only). No stubs, no placeholders — every shipped test asserts real behavior.

## Self-Check: PASSED

- All 7 created files exist on disk (5 .cs with .meta pairs under Assets/, 2 goldens outside Assets/ with zero .metas, verified).
- All 6 commits present in git log: 84fea89, 9bc22e8, 30a9eac, e4ececd, 99ec517, 6d52c40.
- Working tree clean before the docs commit; STATE.md/ROADMAP.md untouched; nothing pushed.
- Terminal suite XML quoted above verbatim from artifacts/editmode-full.xml.
