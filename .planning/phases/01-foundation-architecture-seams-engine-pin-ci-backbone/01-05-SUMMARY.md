---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 05
subsystem: sim-core
tags: [determinism, tdd, pcg32, fnv1a, state-hash, fixed-tick, command-bus, authority, engine-free]

# Dependency graph
requires:
  - phase: 01-04
    provides: BZ.Sim/BZ.Commands engine-free asmdefs (noEngineReferences proven) + BZ.Sim.Tests EditMode asmdef + pinned editor 6000.3.19f1
  - phase: 01-02
    provides: CSHARP-STYLE forbidden-token table + deterministic-math rules this code obeys
provides:
  - Pcg32 — seeded per-stream PCG-XSH-RR 32 RNG, known-vector-pinned to the official reference output
  - StateHash — FNV-1a 64 order-sensitive field-walk hash; AddQuantized folds floats at 1/1024 grain, never raw bits
  - SimWorld — fixed-tick (TickRate=60 const), owned integer Tick, Step(CommandBuffer) as the single time-mutation path, ComputeStateHash over tick+entities+RNG states
  - SimEntity — Id + AuthorityId (defaults AuthorityIds.Local) + PosX/PosZ; SC-2c authority-on-every-entity from day 0
  - CommandBus (FIFO, double-buffered zero-alloc Drain) + ICommand/CommandBuffer/SpawnCmd/MoveCmd — the wire format drained once per tick
  - AuthorityIds.Local = 0 in BZ.Commands — the day-0 authority vocabulary
  - 32-test EditMode suite, every test sabotage-proven able to fail
affects: [01-06 golden replay + architecture tests, 01-07 walking skeleton (SimDriver/Bootstrap consume SimWorld+CommandBus), 01-08 CI, every later gameplay phase]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "TDD with committed RED gates: test(...) commit with assertion-level failures precedes every feat(...) commit"
    - "Known-answer vectors cross-checked against independent from-scratch reimplementation before baking into tests"
    - "Hand-rolled PCG32/FNV-1a inside BZ.Sim — zero external deps in the deterministic core (CS0012 avoidance)"
    - "Double-buffered CommandBus.Drain — steady-state draining allocates nothing; buffer valid one tick"
    - "Sabotage batches with per-assertion targeting; revert proven by git-diff bit-identity to the GREEN commit"

key-files:
  created:
    - "Assets/Scripts/Sim/Pcg32.cs (NextUInt/NextInt/State; per-stream ctor)"
    - "Assets/Scripts/Sim/StateHash.cs (Add ulong/long/int, AddQuantized, Value)"
    - "Assets/Scripts/Sim/SimEntity.cs (Id, AuthorityId default Local, PosX/PosZ)"
    - "Assets/Scripts/Sim/SimWorld.cs (TickRate=60, Tick, Step, SpawnEntity, FindEntity, ComputeStateHash, ApplyCommands/ApplyMove)"
    - "Assets/Scripts/Commands/AuthorityIds.cs (Local = 0)"
    - "Assets/Scripts/Commands/ICommand.cs (marker + int Actor)"
    - "Assets/Scripts/Commands/CommandBuffer.cs (per-tick batch; Empty; Count; indexer)"
    - "Assets/Scripts/Commands/CommandBus.cs (Enqueue + Drain, double-buffered)"
    - "Assets/Scripts/Commands/SpawnCmd.cs + MoveCmd.cs (minimal exemplar commands)"
    - "Assets/Tests/EditMode/{Pcg32,StateHash,SimEntity,SimWorld,CommandBus}Tests.cs (32 tests)"
  modified:
    - ".gitignore (artifacts/ — local test-run XML/log outputs)"
    - ".planning/phases/01-.../implementation-notes.md (TDD + sabotage matrix, deviations)"

key-decisions:
  - "ICommand + CommandBuffer pulled forward into Task 2 (Rule 3): SimWorld.Step(CommandBuffer) cannot compile without them"
  - "SimWorld RNG fields deliberately NOT readonly — readonly struct fields make mutating calls act on silent defensive copies"
  - "Phase-1 command validity = non-negative actor id; real actor registry arrives with BZ.Net at Phase 12 (T-05-01 groundwork)"
  - "SimEntity is a sealed class (in-place mutation, event-driven allocation only); commands are sealed classes (heap-honest, low-frequency)"

patterns-established:
  - "Never name a banned BCL token even in a comment — the Plan-06 source scan is a raw substring match (bd2fc8b)"
  - "Time = integer Tick only; randomness = Pcg32(seed, stream) only; ids = deterministic counter only"
  - "Hash folds tick + entity(id, authority, quantized pos) + every RNG stream state — silent RNG misuse surfaces as replay divergence"

requirements-completed: [SC-1a, SC-2c]

# Metrics
duration: 22min
completed: 2026-07-12
---

# Phase 1 Plan 05: Deterministic Sim Substrate Summary

**Engine-free fixed-tick SimWorld that drains a FIFO command bus once per tick, mutates authority-owning entities, and FNV-1a-hashes its own state — with a reference-vector-pinned PCG32 per-stream RNG, all built test-first with 32 sabotage-proven EditMode tests.**

## Performance

- **Duration:** ~22 min
- **Started:** 2026-07-11T21:43:13Z
- **Completed:** 2026-07-11T22:05Z (UTC; local date 2026-07-12)
- **Tasks:** 3 (each a RED commit + GREEN commit) + 1 spec-compliance fix commit
- **Files:** 31 (15 .cs + 15 .meta + .gitignore)
- **Unity batchmode runs:** 11 (3 RED, 3 GREEN, 4 sabotage, 1 terminal full suite)

## Terminal Test Evidence (parsed from results XML, not exit codes)

`artifacts/editmode-full.xml` (full EditMode suite on the final tree `bd2fc8b`):

> test-run **result="Passed"** — total **32**, passed **32**, failed **0**, inconclusive 0, skipped 0; test execution 0.061 s; run 2026-07-11 22:01Z

| Fixture | Passed |
|---|---|
| BZ.Sim.Tests.Pcg32Tests | 5/5 |
| BZ.Sim.Tests.StateHashTests | 7/7 |
| BZ.Sim.Tests.SimEntityTests | 3/3 |
| BZ.Sim.Tests.SimWorldTests | 11/11 |
| BZ.Sim.Tests.CommandBusTests | 6/6 |

Batchmode exit codes agreed (0) but the XML is the evidence of record. The 0.061 s figure is the point of the owned-tick design: thousands of `Step()` calls with no player loop.

## Accomplishments

- **SC-1a proven:** `SimWorldTests.ScriptedHeadlessRun_600Ticks…` (600 fixed ticks headless, roster intact) + `CommandBusTests.ScriptedCommandStream_RunsNTicksHeadless…` (in-code stream — spawns at t=0, moves at t=10/50 — 120 ticks, replayed twice to **identical final hashes**).
- **SC-2c proven:** every `SimEntity` carries `AuthorityId`, defaulting to `AuthorityIds.Local` (0); a `SpawnCmd` through `Step` stamps the command's actor id onto the entity.
- **Determinism hygiene complete:** seeded per-stream RNG (streams 1/2 for movement/combat), quantized state hash, owned integer tick, drain-once-per-tick command bus — the substrate every later phase inherits.
- **Algorithm identity pinned, not assumed:** Pcg32 reproduces the official pcg-random.org demo vector (seed 42/stream 54 → `0xa15c02b7…`), and StateHash reproduces an independently computed FNV-1a64 value — both cross-checked against from-scratch Python reimplementations before being baked into tests.
- **Validation-surface groundwork (T-05-01):** negative-actor commands and unknown-target moves are ignored without throwing — the seam Phase-12 server validation grows from.
- **Engine-free discipline verified by sweep:** no `using UnityEngine`, no `BitConverter`, no banned BCL token anywhere in `Assets/Scripts/Sim` or `Assets/Scripts/Commands` (comment included, after the `bd2fc8b` fix).

## Task Commits (TDD gate sequence in git history)

| # | Commit | Gate | Content |
|---|---|---|---|
| 1 | `2690dd7` | test (RED) | Pcg32Tests + StateHashTests, 8/12 failing at assertion level; artifacts/ gitignore |
| 2 | `abd192f` | feat (GREEN) | Pcg32 (PCG-XSH-RR 32) + StateHash (FNV-1a 64, AddQuantized 1/1024) — 12/12 |
| 3 | `57bb791` | test (RED) | SimEntityTests + SimWorldTests, 12/14 failing; AuthorityIds/ICommand/CommandBuffer plumbing |
| 4 | `ae7a289` | feat (GREEN) | SimWorld (TickRate=60, Step, ComputeStateHash) + SimEntity — 14/14 |
| 5 | `c2deb6a` | test (RED) | CommandBusTests, 4/6 failing; bus stub + SpawnCmd/MoveCmd carriers |
| 6 | `baf33f9` | feat (GREEN) | CommandBus double-buffered Drain + ApplyCommands/ApplyMove wiring — 6/6 |
| 7 | `bd2fc8b` | fix | Reworded Pcg32 doc comment that contained a banned-token literal (Plan-06 scan contract) |

## Sabotage Proof (break → red → revert → green; all cycles in implementation-notes.md)

All 32 tests demonstrated failure at least once. Highlights:

- **The plan's named examples, literally:** broken FNV prime → known-vector RED; Drain-doesn't-clear → "leaves bus empty" RED, with the scripted stream ballooning to **240 entities instead of 2** (why drain-once-per-tick is law); Spawn-ignores-actor → "Expected 2 But was 0".
- **Static/shared-state leaks injected three separate ways** (RNG shared counter, hash byte-walk counter, world step counter) — each caught by exactly the twin/replay tests designed for them.
- **The scripted-stream hash assertion certified in isolation:** a hidden drift on a field NO roster assert covers produced exactly one failure — the hash equality — demonstrating the state hash catching what field asserts cannot see.
- **Reverts proven, not hoped:** every sabotage was working-tree-only; `git diff --exit-code` confirmed bit-identity with the GREEN commit, and the terminal 32/32 full-suite run re-demonstrated green after all reverts.

## Deviations from Plan

**1. [Rule 3 - Blocking] ICommand + CommandBuffer created in Task 2 (planned for Task 3)**
- **Found during:** Task 2 — `SimWorld.Step(CommandBuffer)` cannot compile without the parameter type; the buffer stores `ICommand`s.
- **Fix:** both files landed (real, minimal) in RED commit `57bb791`; Task 3 built CommandBus + concrete commands on top. Task 3's `test -f` verifies still pass.
- **Files:** `Assets/Scripts/Commands/ICommand.cs`, `Assets/Scripts/Commands/CommandBuffer.cs` (the latter is a 15th file beyond the plan's list — one-public-type-per-file rule).

**2. [Rule 1 - Bug-class prevention] SimWorld RNG fields not `readonly` (RESEARCH listing shows readonly)**
- **Issue:** mutating calls (`NextUInt`) on a `readonly` struct field silently operate on a defensive copy — RNG state would never advance once a system draws randomness.
- **Fix:** non-readonly fields + explanatory comment; `State` remains a `readonly` member so hashing stays copy-free.
- **Files:** `Assets/Scripts/Sim/SimWorld.cs`.

**3. [Rule 2 - Spec compliance] Banned-token literal in a doc comment**
- **Issue:** Pcg32's comment named the forbidden BCL RNG class while explaining its rejection; Task-1 acceptance requires "no banned BCL token present" and the Plan-06 source scan is a raw substring match — comments count.
- **Fix:** reworded (commit `bd2fc8b`); sweep now clean. Landmine recorded for future authors.

**4. [Hygiene] `artifacts/` gitignored** — the plan's own verify commands write test XML/logs there; runtime outputs must not enter history or sit untracked.

**Impact:** no architectural changes; interfaces exactly as the plan's `<interfaces>` block. SC-1a intentionally proven in two layers (empty-buffer 600-tick run in Task 2; full command-driven stream in Task 3) since concrete commands do not exist until Task 3.

## Issues Encountered

- **NUnit execution order vs targeted sabotage:** the first hash-assert sabotage redded at a roster assert because an earlier test consumed the injected static counter first. Refined so the drift touched only a field no roster assert covers — then exactly the hash assertion failed. Lesson recorded: a sabotage certifying a SPECIFIC assertion must stay invisible to every earlier assert.
- **Batchmode license-handshake noise** (`Licensing::Client … Access token is unavailable`) in every run — non-fatal, as 01-04 documented; XMLs are the evidence of record.

## Known Stubs / Intentional Placeholders

- `SimWorld.AdvanceSystems()` is an intentionally empty seam — the first real systems (hover integrator, economy) arrive with gameplay phases; `Step`'s Apply→Advance→Tick++ shape is what Plan 06/07 build against.
- `_SimAssemblyMarker.cs` retained from 01-04 (Plan 06 reflection anchor may target it or `SimWorld`; retiring it is Plan 06's call).
- No data stubs: nothing here renders or feeds a UI yet by design (View arrives in 01-07).

## Security / Threat Notes

- **T-05-01 (forged/unknown actor):** mitigated as groundwork — negative-actor commands ignored (tested, sabotage-proven); real authority validation lands in BZ.Net at Phase 12 on the AuthorityId field laid here.
- **T-05-02 (test theater):** mitigated — TDD RED preceded GREEN for all 3 tasks; all 32 tests individually demonstrated red; cycles recorded.
- **T-05-03 (hidden nondeterminism):** mitigated — no wall clock/BCL RNG anywhere in Sim/Commands (sweep clean incl. comments); RNG stream states folded into the hash so misuse surfaces as divergence.
- **T-05-SC (third-party packages):** zero packages added; BZ.Sim/BZ.Commands reference nothing external.
- No new threat surface beyond the plan's model (no endpoints, no auth, no I/O).

## Next Phase Readiness

- **01-06 (golden replay + architecture tests):** `ComputeStateHash` + scripted-stream pattern are ready to record goldens against; `typeof(BZ.Sim.SimWorld)` available as the reflection anchor; banned-token scan will find a clean tree.
- **01-07 (walking skeleton):** `SimDriver` needs only `world.Step(bus.Drain())` at `1.0 / SimWorld.TickRate`; `DebugOverlay` reads `Tick` + `ComputeStateHash()`.
- **No blockers.** Nothing pushed; STATE.md/ROADMAP.md left to the orchestrator.

## Self-Check: PASSED

- All 15 created .cs files + 15 .meta pairs verified tracked; working tree clean at `bd2fc8b`.
- All 7 commits verified in `git log`: `2690dd7`, `abd192f`, `57bb791`, `ae7a289`, `c2deb6a`, `baf33f9`, `bd2fc8b`.
- TDD gate sequence verified in history: test→feat for each of the 3 tasks.
- Plan verify gates re-run at end: T1/T2/T3 all PASS (file existence, greps, `result="Passed"` in per-task XMLs).
- Full-suite XML parsed: 32/32 Passed, 0 failed/inconclusive/skipped.

---
*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Completed: 2026-07-12*
