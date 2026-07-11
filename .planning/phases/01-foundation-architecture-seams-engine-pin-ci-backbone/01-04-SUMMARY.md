---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 04
subsystem: infra
tags: [unity, unity-6.3-lts, urp, asmdef, engine-pin, code-first, determinism, compile-time-seam]

# Dependency graph
requires:
  - phase: 01-01
    provides: Unity .gitignore/.gitattributes hygiene (Library/ excluded, *.ulf guarded) + installed editor 6000.3.19f1 (7689f4515d75) with linux-il2cpp + windows-mono
  - phase: 01-02
    provides: docs/agent/CSHARP-STYLE.md + UNITY-PATTERNS.md (the asmdef seam graph contract this plan implements)
  - phase: 01-03
    provides: private repo outlast85/bz-successor + Personal .ulf license (batchmode runs are licensed)
provides:
  - Empty URP Unity project at the repo root (no template bloat)
  - Engine pin ProjectVersion.txt = 6000.3.19f1 (7689f4515d75), boots headless exit 0
  - URP 17.3.0 in manifest + code-generated URP-Asset/URP-Renderer assigned to default AND all 6 quality levels
  - Force Text serialization + Visible Meta Files verified on
  - 7 asmdefs encoding the Sim/Commands/Net/View/Editor + EditMode/PlayMode seams
  - Compile-time seam PROVEN — using UnityEngine; in BZ.Sim is a CS0246 error (SC-2a sabotage-checked)
affects: [01-05 sim substrate, 01-06 replay/architecture tests, 01-07 walking skeleton, 01-08 CI, all later gameplay phases]

# Tech tracking
tech-stack:
  added:
    - "com.unity.render-pipelines.universal 17.3.0 (URP)"
    - "auto-resolved: com.unity.sdk.linux-x86_64, com.unity.toolchain.linux-x86_64-linux (IL2CPP toolchain)"
    - "com.unity.test-framework 1.4.6 (transitive; stable, not 2.0-exp)"
  patterns:
    - "Empty project + URP-via-manifest + pipeline-assets-from-code (no com.unity.template.urp)"
    - "noEngineReferences:true on BZ.Sim/BZ.Commands = compile-time engine-free core"
    - "Name references (not GUIDs) in every asmdef"
    - "Atomic asset+.meta commits; break->red->revert->green sabotage discipline"

key-files:
  created:
    - "Assets/Scripts/Editor/UrpSetup.cs (code-first URP pipeline generation)"
    - "Assets/Settings/URP-Asset.asset + URP-Renderer.asset (+ .meta)"
    - "Assets/Scripts/{Sim,Commands,Net,View,Editor}/*.asmdef (5 production seams)"
    - "Assets/Tests/{EditMode/BZ.Sim.Tests,PlayMode/BZ.PlayTests}.asmdef (2 test seams)"
    - "Assets/Scripts/Sim/_SimAssemblyMarker.cs (assembly presence marker)"
    - "Packages/manifest.json + packages-lock.json; ProjectSettings/* (engine pin, graphics, quality)"
  modified:
    - ".planning/phases/01-foundation.../implementation-notes.md (deviation + sabotage record)"

key-decisions:
  - "URP added by direct manifest.json edit (objective's literal wording) rather than Client.Add — same end state, one-launch flow"
  - "BZ.Editor.asmdef references Unity.RenderPipelines.Universal.Runtime — custom asmdefs do NOT inherit package auto-references (Rule 3 fix)"
  - "Empty placeholder asmdefs (Commands/Net/View/tests) are intentional; scripts arrive in Plans 05-07"

patterns-established:
  - "Compile-time architecture seam: the deterministic core literally cannot see UnityEngine (CS0246), proven not asserted"
  - "Code-first URP: pipeline + renderer generated from an -executeMethod script, tiny committed YAML"
  - "Unity 6 moved Visible Meta Files from EditorSettings.asset to VersionControlSettings.asset (m_Mode)"

requirements-completed: [SC-4a, SC-2a]

# Metrics
duration: 15min
completed: 2026-07-12
---

# Phase 1 Plan 04: Project Creation & Compile-Time Architecture Seams Summary

**Empty URP Unity project pinned to 6000.3.19f1 with seven asmdefs whose `noEngineReferences:true` core is proven engine-free — a deliberate `using UnityEngine;` in BZ.Sim fails with CS0246.**

## Performance

- **Duration:** 15 min
- **Started:** 2026-07-11T21:13:21Z
- **Completed:** 2026-07-11T21:29:14Z
- **Tasks:** 2 (+1 atomic-pair fix commit)
- **Files modified:** 59

## Accomplishments
- **`-createProject` into the non-empty repo root worked directly** (Pitfall 8 / Open Q3 resolved — no create-and-move fallback needed); project boots headless exit 0.
- **Engine pinned:** `ProjectVersion.txt` = `m_EditorVersion: 6000.3.19f1 (7689f4515d75)`, matching the Plan 01 install exactly (SC-4a).
- **URP active code-first:** URP 17.3.0 in `manifest.json` (+ locked in `packages-lock.json`); `URP-Asset`/`URP-Renderer` generated from `UrpSetup.cs` and assigned to `GraphicsSettings.defaultRenderPipeline` AND all 6 quality levels (Pitfall 6).
- **VCS hygiene verified (not assumed):** Force Text (`m_SerializationMode: 2`) + Visible Meta Files (`VersionControlSettings.asset` `m_Mode: Visible Meta Files`).
- **7 asmdefs encode the architecture seams**; `BZ.Sim`/`BZ.Commands` are `noEngineReferences:true` + `autoReferenced:false`; `BZ.View` does NOT reference `BZ.Net`.
- **SC-2a proven by sabotage:** `using UnityEngine;` in `BZ.Sim` → exit 1 with CS0246; reverted → exit 0 clean.

## Task Commits

Each task was committed atomically via `gsd-sdk query commit`:

1. **Task 1: Empty project + URP-from-code + engine pin + Force Text** — `074d5c9` (chore)
2. **Task 2: Six asmdef seams + SC-2a sabotage check** — `3c4e4aa` (feat)
3. **Atomic-pair fix: commit `Assets/Tests.meta`** — `f2a61ba` (fix)

**Plan metadata:** (this SUMMARY + implementation-notes) — final `docs(01-04)` commit.

## Files Created/Modified
- `Assets/Scripts/Editor/UrpSetup.cs` — one-shot code-first URP pipeline/renderer generation; assigns to default + every quality level.
- `Assets/Settings/URP-Asset.asset`, `URP-Renderer.asset` (+ `.meta`) — the committed URP pipeline YAML.
- `Assets/UniversalRenderPipelineGlobalSettings.asset`, `Assets/DefaultVolumeProfile.asset` (+ `.meta`) — URP infra auto-created on resolve.
- `Assets/Scripts/Sim/BZ.Sim.asmdef` — `references:["BZ.Commands"]`, `noEngineReferences:true`, `autoReferenced:false`.
- `Assets/Scripts/Commands/BZ.Commands.asmdef` — `references:[]`, `noEngineReferences:true`, `autoReferenced:false`.
- `Assets/Scripts/Net/BZ.Net.asmdef` — `references:["BZ.Sim","BZ.Commands"]` (empty shell; authority seam for Phase 12).
- `Assets/Scripts/View/BZ.View.asmdef` — `references:["BZ.Sim","BZ.Commands"]` (NOT BZ.Net).
- `Assets/Scripts/Editor/BZ.Editor.asmdef` — `references:["BZ.View","BZ.Sim","BZ.Commands","Unity.RenderPipelines.Universal.Runtime"]`, Editor-only.
- `Assets/Tests/EditMode/BZ.Sim.Tests.asmdef`, `Assets/Tests/PlayMode/BZ.PlayTests.asmdef` — UTF shape (nunit precompiled, UNITY_INCLUDE_TESTS).
- `Assets/Scripts/Sim/_SimAssemblyMarker.cs` — makes BZ.Sim a real assembly for Plan 06 reflection.
- `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/*` — engine pin, URP, graphics/quality wiring.

## Decisions Made
- **URP via direct `manifest.json` edit** (the objective's literal "add URP through Packages/manifest.json") instead of `Client.Add`. Same committed end state; one editor launch instead of two. Version `17.3.0` read from the editor's own recommended-package manifest.
- **`BZ.Editor` explicitly references the URP Runtime assembly.** A custom asmdef does not inherit `autoReferenced:true` package references (only the predefined Assembly-CSharp* do) — see deviation below.
- **Kept Unity's auto-added packages** (`com.unity.sdk.linux-x86_64`, `com.unity.toolchain.linux-x86_64-linux`, `com.unity.multiplayer.center`) — first-party, expected in a 6.3 project.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] BZ.Editor.asmdef must reference the URP Runtime assembly**
- **Found during:** Task 2 (asmdef creation) — first compile after adding `BZ.Editor.asmdef`.
- **Issue:** `UrpSetup.cs` (from Task 1) compiled fine under the predefined `Assembly-CSharp-Editor` (which auto-references every `autoReferenced:true` package, URP included). Moving it under the custom `BZ.Editor.asmdef` broke it: `UrpSetup.cs(4,29): error CS0234: … 'Universal' does not exist in 'UnityEngine.Rendering'`. Custom asmdefs must name package asmdef references explicitly. The plan's `BZ.Editor` reference list omitted URP even though it hosts `UrpSetup.cs`.
- **Fix:** Added `"Unity.RenderPipelines.Universal.Runtime"` (where `UniversalRenderPipelineAsset.Create` is defined) to `BZ.Editor.asmdef` references. Re-compiled → clean.
- **Files modified:** `Assets/Scripts/Editor/BZ.Editor.asmdef`
- **Verification:** Headless compile exit 0, `BZ.Editor.dll` built, zero `error CS`.
- **Committed in:** `3c4e4aa` (Task 2 commit). Seam graph unchanged — this is a package dependency of editor tooling, not a seam edge; UNITY-PATTERNS.md needs no edit.

**2. [Rule 1 - Atomic-pair correctness] Orphaned `Assets/Tests.meta`**
- **Found during:** Post-commit check after Task 2.
- **Issue:** Task 2 staging was directory-scoped (`Assets/Scripts Assets/Tests`); the Tests FOLDER's own `.meta` lives at `Assets/Tests.meta` (in `Assets/`, not inside `Assets/Tests/`), so it was left untracked — a `.meta` GUID without its committed folder violates the atomic-pair rule (INTEL 8).
- **Fix:** Committed `Assets/Tests.meta`.
- **Files modified:** `Assets/Tests.meta`
- **Verification:** Full atomic-pair audit: 0 missing `.meta`, 0 orphan `.meta`, working tree clean.
- **Committed in:** `f2a61ba`.

---

**Total deviations:** 2 auto-fixed (1 Rule-3 blocking, 1 Rule-1 correctness). Plus one process choice (URP by manifest edit vs Client.Add — same result). 
**Impact on plan:** Both fixes necessary for a green build and `.meta` integrity. No architectural change; engine pin and seam graph are exactly as planned. No scope creep.

## Issues Encountered
- **Batchmode license handshake noise:** every headless run logs `[Licensing::Client] Error: HandshakeResponse … Access token is unavailable`. Non-fatal — every run exited 0 and completed its work (the Personal `.ulf` activates; the error is about the licensing-daemon channel, not the license). Documented so it is not mistaken for a failure in later CI diagnosis.
- **STACK.md drift (informational):** the editor resolved `com.unity.test-framework 1.4.6`, not the 1.7.x STACK.md cites. It is stable (not 2.0-experimental), so A10 intent holds; STACK.md is a later-maintenance item (RESEARCH is the live authority).

## Known Stubs / Intentional Placeholders
- **Empty asmdefs by design:** `BZ.Commands`, `BZ.Net`, `BZ.View`, `BZ.Sim.Tests`, `BZ.PlayTests` contain no `.cs` yet → Unity logs benign "will not be compiled, because it has no scripts" notices (no errors). This is the plan's intent — the seam graph exists from day 0; code fills in later: Commands/Sim substrate in **01-05**, tests in **01-06**, View/Boot in **01-07**. Not data-stubs; nothing flows to a UI.

## Security / Threat Notes
- T-04-01 (seam weakening): mitigated now by compile-time `noEngineReferences` + the sabotage proof; the Plan 06 ArchitectureTests guard trio lands later.
- T-04-02 (.meta GUID loss): mitigated — atomic-pair audit passes (0 missing / 0 orphan).
- T-04-SC (URP package): URP is first-party, bundled with the pinned editor, version `17.3.0` locked in committed `packages-lock.json`.
- No new threat surface introduced (no endpoints, auth, or trust-boundary schema).

## User Setup Required
None - no external service configuration required this plan. (CI secrets from 01-03 remain; `UNITY_PASSWORD` is still flagged UNVERIFIED for 01-08's first CI run per prior notes.)

## Next Phase Readiness
- **Ready for 01-05 (sim substrate):** `BZ.Sim`/`BZ.Commands` engine-free assemblies exist and compile; drop `SimWorld`, `Pcg32`, `StateHash`, `CommandBus`, command types into their folders.
- **Ready for 01-06/01-07:** test asmdefs and `BZ.View`/`BZ.Editor` are wired; URP is active for the walking-skeleton scene; `BuildScript` lands in `BZ.Editor`.
- **No blockers.** Nothing pushed (orchestrator owns pushes); STATE.md/ROADMAP.md left to the orchestrator.

## Self-Check: PASSED
- All 17 claimed project files verified TRACKED in git (ProjectVersion.txt, manifest/lock, URP assets + .meta, 7 asmdefs, UrpSetup.cs, marker, Assets/Tests.meta).
- All 3 task commits verified present: `074d5c9`, `3c4e4aa`, `f2a61ba`.
- Atomic-pair audit: 0 missing `.meta`, 0 orphan `.meta`. No stray Assembly-CSharp scripts.
- Headless open exits 0; sabotage RED (CS0246) → revert GREEN cycle recorded.

---
*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Completed: 2026-07-12*
