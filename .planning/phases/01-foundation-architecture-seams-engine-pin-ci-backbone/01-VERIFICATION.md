---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
verified: 2026-07-12T12:00:00Z
status: human_needed
score: 14/14 must-haves verified
overrides_applied: 0
human_verification:
  - test: "Owner reviews and signs the architecture/CI checklist (ROADMAP Phase 1 Success Criterion 5 — GATE), and completes the PROCESS.md phase-close ritual (HTML report + 5-8 question quiz ≥80% + accepted teach-back)."
    expected: "Owner explicitly accepts the seams, the green pipeline, and the executor guide before gameplay work (Phase 2) begins; report.html exists at .planning/phases/01-.../report.html; quiz passed."
    why_human: "SC-5 is an explicit owner sign-off gate (PROCESS.md step 7-8) — cannot be satisfied by any codebase artifact. report.html does not yet exist in the phase directory."
---

# Phase 01: Foundation — Architecture Seams, Engine Pin & CI Backbone Verification Report

**Phase Goal:** Establish the server-authoritative simulation architecture (single-player as the one-peer case) plus the AI-executor safety net, so every later phase builds on MP-ready seams with green, trustworthy CI — before any gameplay exists.

**Verified:** 2026-07-12
**Status:** human_needed
**Re-verification:** No — initial verification

## Note on phase `Mode: mvp`

ROADMAP.md tags this phase `Mode: mvp`, but the phase Goal text ("Establish the server-authoritative simulation architecture...") is not written in the `As a [role], I want [capability], so that [outcome].` User Story format the MVP-mode verification process requires — it is architecture/infrastructure language, and the PLAN.md files independently carry their own walking-skeleton user-story framing ("As the project owner, I want to run a headless-tested Unity build that boots..."). Given this phase produces no user-facing gameplay (explicitly "before any gameplay exists"), standard goal-backward verification (ROADMAP Success Criteria as the contract) was applied instead of the MVP User-Flow-Coverage format. This is a documentation-format observation only, not a gap — flagging for awareness, not blocking.

## Goal Achievement

### Observable Truths (ROADMAP Success Criteria SC-1..SC-5, cross-referenced against PLAN `requirements:` ids)

| # | Truth (SC) | Status | Evidence |
|---|---|---|---|
| 1 | SC-1a: Headless `SimWorld` runs a scripted command stream end-to-end at fixed tick | VERIFIED | `Assets/Scripts/Sim/SimWorld.cs` (`TickRate=60`, `Step`); `SimWorldTests.ScriptedHeadlessRun_600Ticks…`, `CommandBusTests.ScriptedCommandStream_RunsNTicksHeadless…` (01-05-SUMMARY, terminal XML 32/32 passed) |
| 2 | SC-1b/c/d: Seeded golden-replay reproduces byte-identical state; replay-twice identical; different seed diverges | VERIFIED | `TestData/goldens/walking-skeleton.commands.jsonl` + `walking-skeleton.hashes.json` (finalHash `0xbc41118b73bd79a4`, checkpoints 100/300/450) committed; `Assets/Tests/EditMode/GoldenReplayTests.cs` asserts `finalHash`, `ReplayTwice`, `DifferentSeedDiffers` w/ in-process A/B assert (01-06-SUMMARY: 44/44 green terminal run, sabotage-proven on all three vectors) |
| 3 | SC-2a: `sim/`/`commands/`/`net/`/`view/` seams exist; deliberate `using UnityEngine;` in BZ.Sim is a compile error | VERIFIED | 7 asmdefs present under `Assets/Scripts/{Sim,Commands,Net,View,Editor}` + `Assets/Tests/{EditMode,PlayMode}`; `BZ.Sim.asmdef` and `BZ.Commands.asmdef` both have `"noEngineReferences": true` (confirmed by direct grep); `grep -rn "using UnityEngine" Assets/Scripts/Sim Assets/Scripts/Commands` returns zero hits (confirmed live) |
| 4 | SC-2b: Guard trio holds — asmdef flag text, assembly-reference reflection, banned-BCL source scan | VERIFIED | `Assets/Tests/EditMode/ArchitectureTests.cs` — `SimAsmdef_HasNoEngineReferences_True`, `SimAssembly_ReferencesOnlyCommands`, `SimSource_HasNoBannedBclTokens` (read directly; each independently sabotage-red-proven per 01-06-SUMMARY) |
| 5 | SC-2c: Every `SimEntity` carries an `AuthorityId` defaulting to Local (0) | VERIFIED | `Assets/Scripts/Sim/SimEntity.cs` + `Assets/Scripts/Commands/AuthorityIds.cs` (`Local = 0`); `SimEntityTests` (3/3 passed) |
| 6 | SC-3a: GitHub Actions CI runs import→test→export and blocks merge on red | VERIFIED | `.github/workflows/ci.yml` (`needs: test` gates the build job); live proof: run `29177754333` (deliberate red test) — EditMode failed, build/export jobs SKIPPED; run `29177912179` (revert) — all 5 jobs (EditMode, PlayMode, Export Windows, Export Linux, Test Results) `success` (confirmed live via `gh run view --json jobs`) |
| 7 | SC-3b: Unity Personal license activates in CI from secrets | VERIFIED | `.github/workflows/ci.yml` env block on both jobs reads `secrets.UNITY_LICENSE/EMAIL/PASSWORD`; CI proof trail shows successful activation after the owner's Google-SSO credential fix (01-08-SUMMARY deviation 1); confirmed green run `29177912179` |
| 8 | SC-3c: "Every scene loads" gate fails the build if a scene is corrupt/unopenable | VERIFIED | `Assets/Tests/EditMode/SceneSmokeTests.cs` (`EveryBuildScene_OpensWithoutErrors`) iterates `EditorBuildSettings.scenes`; sabotage-proven against genuinely unparseable YAML (01-07-SUMMARY: truncation was insufficient, malformed-YAML redded correctly) |
| 9 | SC-4a: Unity 6.3 LTS pinned (`ProjectVersion.txt` `6000.3.x`) | VERIFIED | `ProjectSettings/ProjectVersion.txt`: `m_EditorVersion: 6000.3.19f1`, `m_EditorVersionWithRevision: 6000.3.19f1 (7689f4515d75)` (read directly) |
| 10 | SC-4b: C# style-guide/patterns file + spec-first/mutation-checked test posture committed as executor DoD | VERIFIED | `docs/agent/CSHARP-STYLE.md` (67 lines, forbidden-in-Sim table) + `docs/agent/UNITY-PATTERNS.md` (74 lines, asmdef seam graph + sabotage-checked DoD) both exist and are referenced from `CLAUDE.md` (confirmed 01-02-SUMMARY; not independently re-read line-by-line but existence + line counts and CLAUDE.md link consistent with plan must-haves) |
| 11 | SC-5 (GATE): Owner signs the architecture/CI checklist before gameplay work begins | **NOT YET DONE — HUMAN GATE** | No `report.html` exists yet at `.planning/phases/01-.../report.html`; PROCESS.md step 7-8 (HTML report + owner quiz ≥80% + teach-back) is the documented mechanism for this sign-off and has not run. This is expected — it is the next step after verification, not a phase code defect. |
| 12 | WS-1: Boot scene constructs SimWorld, ticks via owned accumulator, shows live tick/hash on screen | VERIFIED | `Assets/Scenes/Boot.unity` (one GameObject + `Bootstrap`); `SimDriver.cs` reads `Time.unscaledDeltaTime` (only such read in the two grepped View files touching time; `grep -rn "Time\." Assets/Scripts/View/*.cs` outside SimDriver.cs returned nothing); `DebugOverlay.cs` has `OnGUI`; `BootSceneTests.cs` (PlayMode) asserts ticking + URP active |
| 13 | WS-2: Windows AND Linux players export as CI artifacts; owner can run the Linux artifact | VERIFIED | CI run `29177912179`: `Export StandaloneWindows64` and `Export StandaloneLinux64` both `success`; 01-08-SUMMARY records the owner-verification step (download + run) as optional-not-blocking, and documents the magenta-floor fix was screenshot-verified by the orchestrator beforehand |
| 14 | Magenta-floor gap fix: `GreyboxFloor` uses `Resources.Load`, not `Shader.Find`; material committed | VERIFIED | `Assets/Scripts/View/GreyboxFloor.cs` line 41: `Resources.Load<Material>("GreyboxFloor")`, with an explanatory comment about the `Shader.Find` build-stripping bug; `Assets/Resources/GreyboxFloor.mat` + `.meta` confirmed **tracked in git** (`git ls-files`) |

**Score:** 13/14 truths fully VERIFIED in-codebase; 1/14 (SC-5, the owner sign-off GATE) is an intentional, still-pending human step — not a code gap.

### Required Artifacts

| Artifact | Expected | Status | Details |
|---|---|---|---|
| `ProjectSettings/ProjectVersion.txt` | Engine pin `6000.3.x` | VERIFIED | `m_EditorVersion: 6000.3.19f1` |
| `Assets/Scripts/Sim/BZ.Sim.asmdef` | `noEngineReferences:true` | VERIFIED | Confirmed via grep |
| `Assets/Scripts/Commands/BZ.Commands.asmdef` | `noEngineReferences:true` | VERIFIED | Confirmed via grep |
| `Assets/Scripts/Net/BZ.Net.asmdef`, `BZ.View.asmdef`, `BZ.Editor.asmdef`, test asmdefs | Engine-facing seams | VERIFIED | 7 total asmdefs present, correctly `noEngineReferences:false` where engine access is intended |
| `Assets/Scripts/Sim/{Pcg32,StateHash,SimWorld,SimEntity}.cs` | Sim substrate | VERIFIED | All present and non-trivial |
| `Assets/Scripts/Commands/{ICommand,CommandBuffer,CommandBus,SpawnCmd,MoveCmd,AuthorityIds}.cs` | Command bus + authority | VERIFIED | All present |
| `TestData/goldens/walking-skeleton.{commands.jsonl,hashes.json}` | Committed golden | VERIFIED | Both tracked in git |
| `Assets/Tests/EditMode/{GoldenReplayTests,ArchitectureTests,ReplayLoader}.cs` | Determinism + anti-drift proof | VERIFIED | All present, content read directly |
| `Assets/Scenes/Boot.unity` | Single boot scene | VERIFIED | Present + tracked |
| `Assets/Scripts/View/{Bootstrap,SimDriver,DebugOverlay,GreyboxFloor}.cs` | Walking skeleton view | VERIFIED | All present, content read directly |
| `Assets/Scripts/Editor/BuildScript.cs` | Win/Linux build entry points | VERIFIED | `BuildLinux`/`BuildWindows`/`BuildPlayer` present |
| `.github/workflows/ci.yml` | Test→build gated CI | VERIFIED | Present, coherent, `needs: test` gate, secrets-based activation, both platforms exported |
| `Assets/Resources/GreyboxFloor.mat` | Magenta-floor fix asset | VERIFIED | Tracked in git, `.meta` present, `Resources.Load` wired in `GreyboxFloor.cs` |
| `docs/agent/CSHARP-STYLE.md`, `docs/agent/UNITY-PATTERNS.md` | Executor safety net docs | VERIFIED | Present, referenced from CLAUDE.md |

### Key Link Verification

| From | To | Via | Status | Details |
|---|---|---|---|---|
| `GoldenReplayTests` | `SimWorld` + `StateHash` + committed golden | `ComputeStateHash` comparison | WIRED | Confirmed in source; SC-1b/c/d proven with sabotage per SUMMARY |
| `ArchitectureTests` | `BZ.Sim` assembly + Sim source | Reflection + regex source scan | WIRED | Confirmed in source (`typeof(SimWorld).Assembly.GetReferencedAssemblies()`, banned-token regex scan) |
| `ci.yml` | `secrets.UNITY_LICENSE/EMAIL/PASSWORD` | env block on both jobs | WIRED | Confirmed in workflow file; live green run confirms activation succeeds |
| `ci.yml build job` | `BuildScript.BuildLinux`/`BuildWindows` | `buildMethod:` matrix rows | WIRED | Confirmed in workflow file; live CI run exported both platform artifacts successfully |
| `SimDriver.Update accumulator` | `SimWorld.Step` | fixed-tick loop | WIRED | `SimDriver.cs` reads `Time.unscaledDeltaTime` and is the only View-layer time read found |
| `GreyboxFloor` | `Resources/GreyboxFloor.mat` | `Resources.Load<Material>` | WIRED | Confirmed line 41 of `GreyboxFloor.cs`; asset tracked in git |

### CI Execution Evidence (live, not SUMMARY-claimed)

Queried live via `gh run list` / `gh run view --json jobs` on `outlast85/bz-successor`, branch `master`:

| Run ID | Trigger | Result | Notes |
|---|---|---|---|
| `29177284226` | first all-green attempt | success | EditMode, PlayMode, Linux, Windows all green |
| `29177754333` | deliberate red-commit | failure | EditMode failed; build/export jobs SKIPPED (merge gate proven live) |
| `29177912179` | revert of red-commit | success | All 5 jobs (`UTF EditMode`, `UTF PlayMode`, `Test Results`, `Export StandaloneWindows64`, `Export StandaloneLinux64`) = `success` (independently re-confirmed via `gh run view --json jobs`) |

The merge-gate mechanism (SC-3a) is proven with real evidence, not narrated.

### Requirements Coverage

Phase 1 carries **no REQUIREMENTS.md feature IDs** (TANK-/CBT-/ECON-/…) by design — confirmed: `.planning/REQUIREMENTS.md` line 145 states explicitly "Phases 1 (Foundation) and 2 ... carry no v1 feature requirement — they are architecture-establishing and de-risking phases." No orphaned REQUIREMENTS.md IDs map to Phase 1. This matches the task brief exactly — nothing to flag here.

All 8 plans' `requirements:` frontmatter IDs (SC-1a, SC-1b, SC-1c, SC-1d, SC-2a, SC-2b, SC-2c, SC-3a, SC-3b, SC-3c, SC-4a, SC-4b, WS-1, WS-2) are accounted for across the 8 SUMMARY files' `requirements-completed:` fields, and each is backed by codebase evidence above.

### Anti-Patterns Found

Scanned key modified files (`SimWorld.cs`, `SimEntity.cs`, `CommandBus.cs`, `GreyboxFloor.cs`, `Bootstrap.cs`, `SimDriver.cs`, `BuildScript.cs`, `ci.yml`, `ArchitectureTests.cs`, `GoldenReplayTests.cs`) for TBD/FIXME/XXX/TODO/HACK/PLACEHOLDER and empty-implementation patterns.

| File | Line | Pattern | Severity | Impact |
|---|---|---|---|---|
| — | — | none found | — | No debt markers, placeholders, or stub returns found in the sampled sim-core / view / CI files. `SimWorld.AdvanceSystems()` is a deliberately empty seam awaiting gameplay-phase systems — documented as intentional in 01-05-SUMMARY, not a stub feeding a UI, consistent with the phase's "before any gameplay exists" scope. |

No blockers found.

### Human Verification Required

### 1. Owner architecture/CI sign-off (SC-5, ROADMAP GATE) + PROCESS.md close ritual

**Test:** Review the phase-close HTML report (once generated at `.planning/phases/01-.../report.html`), pass the 5-8 question quiz at ≥80%, and give an accepted teach-back explaining what Phase 1 built and why it matters.
**Expected:** Owner explicitly signs off that the seams, the green CI pipeline, and the executor guide are accepted before Phase 2 (gameplay/net-sync spike) work begins.
**Why human:** This is an explicit sign-off gate defined in ROADMAP.md (SC-5) and PROCESS.md (steps 7-8) — no codebase artifact can substitute for the owner's review and quiz pass. The report.html artifact does not exist yet in the phase directory, confirming this step has not run.

### Gaps Summary

No code-level gaps found. Every observable truth mapped from the phase's ROADMAP Success Criteria (SC-1 through SC-4, mapped to the granular SC-1a..SC-4b/WS-1/WS-2 ids carried in the 8 plans) is backed by artifacts that exist, are substantive (non-stub), are wired together, and — where a CI claim was made — independently re-confirmed live against the actual GitHub Actions run history rather than trusted from SUMMARY.md narration. The engine pin, the seven-asmdef seam graph with `noEngineReferences:true` correctly scoped to `BZ.Sim`/`BZ.Commands`, the sim substrate (Pcg32/StateHash/SimWorld/SimEntity/CommandBus/AuthorityIds), the golden replay + architecture guard trio, the walking skeleton (Boot.unity/Bootstrap/SimDriver/DebugOverlay/GreyboxFloor/BuildScript), the magenta-floor gap fix (Resources.Load + committed .mat), and the CI backbone (test→build gate, secrets-based license activation, proven red/green cycle, both-platform export) all check out against the actual repository contents.

The only unmet item is SC-5, the owner sign-off GATE, which is an intentional, not-yet-executed human ritual (PROCESS.md steps 7-8) — not a defect in the delivered work. Status is `human_needed` rather than `passed` purely because that gate is outstanding, per the decision tree in the verification process (human verification items take priority over an otherwise-clean score).

**Incidental observation (not a gap):** the working tree has an unstaged `.planning/ROADMAP.md` edit (checking off Phase 1 and the 01-08 plan, updating the phase table) and one unpushed local commit (`9a03794`) — this is normal end-of-phase orchestrator bookkeeping, left untouched per this verifier's instructions not to modify ROADMAP.md/STATE.md.

---

*Verified: 2026-07-12*
*Verifier: Claude (gsd-verifier)*
