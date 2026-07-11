---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 07
subsystem: view
tags: [unity, urp, playmode-test, editmode-test, buildpipeline, imgui, fixed-tick, scene-smoke, walking-skeleton]

# Dependency graph
requires:
  - phase: 01 (plan 05)
    provides: SimWorld (owned fixed-tick Step + self-hash), CommandBus (drain-per-tick), SimEntity, AuthorityIds, SpawnCmd/MoveCmd, Pcg32, StateHash
  - phase: 01 (plan 04)
    provides: empty URP project, 7 asmdefs (BZ.Sim/Commands engine-free), URP assigned to default + all 6 quality levels, engine pin 6000.3.19f1
  - phase: 01 (plan 06)
    provides: golden replay (walking-skeleton.*), ArchitectureTests trio, suite baseline 44 green + 1 [Explicit] skip
provides:
  - "Boot.unity — the single boot scene (one GameObject 'Boot' + Bootstrap), registered enabled in EditorBuildSettings"
  - "SimDriver — the owned fixed-tick accumulator, the ONLY wall-clock (Time.unscaledDeltaTime) read in the codebase; spiral-of-death cap"
  - "DebugOverlay — IMGUI OnGUI live tick + state-hash readout (read-only view of the sim)"
  - "GreyboxFloor — code-spawned Plane + camera + directional light (URP Lit material)"
  - "Bootstrap — Awake reads sim-config.json, builds CommandBus + SimWorld(seed), attaches driver + overlay, spawns greybox"
  - "sim-config.json — committed seed + tickRate config read by Bootstrap"
  - "BuildScript — BuildLinux + BuildWindows headless exports (Mono backend), used locally AND by CI; non-zero exit on failure"
  - "BootSceneTests (PlayMode) — proves the boot scene ticks with URP active"
  - "SceneSmokeTests (EditMode) — every-scene-loads corruption guard over EditorBuildSettings.scenes"
  - "SceneSetup — code-first editor helper that generates Boot.unity + registers it (reusable for future scenes)"
affects: [01-08 (CI wiring — reuses BuildScript + runs both test modes + exports both players), all later gameplay phases (inherit the SimDriver accumulator + minimal-scene + build pattern)]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "SimDriver owned accumulator: the single Time.* read; every later frame loop inherits it (Phase 12 rebinds to the netcode tick via SimWorld.TickRate)"
    - "Minimal scene built from code: Boot.unity = one GameObject + Bootstrap; camera/light/floor spawned in C#"
    - "BuildScript as the single local+CI export entry point; Mono backend for both standalone targets in Phase 1"
    - "Every-scene-loads smoke guard iterating EditorBuildSettings.scenes (auto-covers new scenes)"
    - "Config as tiny committed JSON read by Bootstrap in one place (cheap-to-reverse loader)"

key-files:
  created:
    - Assets/Scenes/Boot.unity
    - Assets/Config/sim-config.json
    - Assets/Scripts/View/SimDriver.cs
    - Assets/Scripts/View/DebugOverlay.cs
    - Assets/Scripts/View/GreyboxFloor.cs
    - Assets/Scripts/View/Bootstrap.cs
    - Assets/Scripts/Editor/SceneSetup.cs
    - Assets/Scripts/Editor/BuildScript.cs
    - Assets/Tests/PlayMode/BootSceneTests.cs
    - Assets/Tests/EditMode/SceneSmokeTests.cs
  modified:
    - ProjectSettings/EditorBuildSettings.asset
    - Assets/Tests/PlayMode/BZ.PlayTests.asmdef

key-decisions:
  - "IMGUI OnGUI overlay (zero-asset, throwaway) for the tick+hash readout — real HUD tech is a Phase-3 decision"
  - "Greybox floor+camera+light spawned entirely from code (GreyboxFloor) — keeps Boot.unity one GameObject forever"
  - "Mono scripting backend for both Win+Linux exports (IL2CPP-for-Windows can't cross-compile from Linux); enforced in BuildScript AND left as the committed default"
  - "sim-config.json (seed+tickRate) read by Bootstrap; degrades to mirrored defaults in a standalone player (loose Assets/ files aren't bundled)"
  - "SceneSetup editor helper (not hand-written YAML) generates Boot.unity so .meta GUIDs are correct"

patterns-established:
  - "The wall-clock seam: exactly one Time.* read (SimDriver), grep-proven; Sim/Commands stay engine-free"
  - "Sabotage-proven tests: BootSceneTests (stop ticking → RED) and SceneSmokeTests (malformed scene → RED)"
  - "Build-materialization churn is build output — reverted, never committed"

requirements-completed: [WS-1, SC-3c]

# Metrics
duration: ~40min
completed: 2026-07-12
---

# Phase 01 Plan 07: Walking Skeleton (Boot Scene, Build Scripts, PlayMode + Scene-Smoke Tests) Summary

**A single code-built Boot scene drives the deterministic SimWorld through the owned fixed-tick accumulator and paints a live tick+hash IMGUI overlay; BuildScript exports Windows AND Linux players locally, and a sabotage-proven PlayMode boot test + EditMode every-scene-loads guard land the suite at 46+1 EditMode / 1 PlayMode, all green.**

## Performance

- **Duration:** ~40 min (dominated by slow batchmode editor launches — two player builds + several test runs)
- **Started:** 2026-07-11T22:28:00Z (approx)
- **Completed:** 2026-07-11T23:07:00Z
- **Tasks:** 3
- **Files modified:** 12 primary (10 created + 2 modified) plus editor-generated `.meta` pairs and `ProjectSettings/SceneTemplateSettings.json`

## Accomplishments
- **WS-1:** booting `Boot.unity` constructs the `SimWorld`, advances its tick via the owned `SimDriver` accumulator (the only `Time.unscaledDeltaTime` read in the whole repo — grep-proven), and renders the live tick + `0x…` state hash via IMGUI — verified by a passing PlayMode test that also asserts URP is the active pipeline.
- **WS-2 groundwork:** `BuildScript.BuildLinux` and `BuildScript.BuildWindows` both produced players locally (Linux ~92 MB, Windows ~95.5 MB with `MonoBleedingEdge` confirming the Mono backend) — the export path CI wires up in Plan 08. `Builds/` gitignored, not committed.
- **SC-3c:** the every-scene-loads corruption guard exists, passes on the clean Boot scene, and is proven to fail on a genuinely-corrupt scene.
- Suite grew from 45 (44 green + 1 skip) to 47 (46 green + 1 by-design `[Explicit]` skip) with zero red; **goldens untouched** (no sim behavior changed).

## Task Commits

Each task was committed atomically:

1. **Task 1: Boot scene + Bootstrap/SimDriver/DebugOverlay/GreyboxFloor + sim-config.json** — `5704049` (feat)
2. **Task 2: BuildScript (Linux+Windows) + PlayMode BootSceneTests** — `7c200d8` (feat)
3. **Task 3: SceneSmokeTests — every-scene-loads corruption guard (SC-3c)** — `4549907` (test)

**Plan metadata:** committed separately (this SUMMARY + implementation-notes).

## Files Created/Modified
- `Assets/Scenes/Boot.unity` - The one boot scene: a single "Boot" GameObject carrying `Bootstrap` (rest is empty-scene settings boilerplate)
- `Assets/Config/sim-config.json` - Committed seed (123456789) + tickRate (60), read by Bootstrap
- `Assets/Scripts/View/SimDriver.cs` - Owned fixed-tick accumulator; the ONLY wall-clock read; `MaxCatchUpTicks=8` spiral-of-death guard drops time not determinism
- `Assets/Scripts/View/DebugOverlay.cs` - IMGUI `OnGUI` live `tick … hash 0x…` readout (read-only)
- `Assets/Scripts/View/GreyboxFloor.cs` - Code-spawned Plane (URP Lit) + camera + directional light
- `Assets/Scripts/View/Bootstrap.cs` - Awake wires CommandBus + SimWorld(seed) + SimDriver + DebugOverlay + greybox; resilient config loader
- `Assets/Scripts/Editor/SceneSetup.cs` - One-shot editor generator for Boot.unity (correct .meta GUIDs); registers it enabled in build settings
- `Assets/Scripts/Editor/BuildScript.cs` - `BuildLinux`/`BuildWindows` via `BuildPipeline.BuildPlayer`; Mono backend; `EditorApplication.Exit(1)` on failure
- `Assets/Tests/PlayMode/BootSceneTests.cs` - `BootScene_TicksAdvance_AndUrpActive` (WS-1)
- `Assets/Tests/EditMode/SceneSmokeTests.cs` - `EveryBuildScene_OpensWithoutErrors` (SC-3c)
- `ProjectSettings/EditorBuildSettings.asset` - Boot.unity registered enabled
- `Assets/Tests/PlayMode/BZ.PlayTests.asmdef` - +URP runtime reference for the URP assertion

## Decisions Made
- **IMGUI overlay** for tick+hash (zero-asset, throwaway) — swapping in real HUD tech later replaces one View file, touches nothing in Sim.
- **Greybox floor+camera+light from code** — keeps Boot.unity a single GameObject; replacing greybox with art is a code edit, not scene surgery.
- **Mono backend both targets** — enforced in `BuildScript.Build()` and left as the committed default (`scriptingBackend: {}` = Standalone Mono2x); IL2CPP is a later deliberate step.
- **Config degrades to mirrored defaults in a player** — a loose `Assets/Config/*.json` isn't bundled into standalone players, so the player uses built-in defaults (identical seed/tickRate) and always boots + ticks; the committed JSON is read in the editor + tests.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] Added `SceneSetup.cs` editor helper (file beyond `files_modified`)**
- **Found during:** Task 1
- **Issue:** Creating `Boot.unity` + its `.meta` with correct GUIDs headlessly requires a code entry point; hand-fabricating scene/`.meta` GUIDs is forbidden (severs references silently).
- **Fix:** `SceneSetup.CreateBootScene` (global namespace, mirrors Plan-04 `UrpSetup`) builds an empty scene + one "Boot" GameObject with `Bootstrap`, saves it, and registers it enabled in `EditorBuildSettings`.
- **Files modified:** Assets/Scripts/Editor/SceneSetup.cs (+.meta)
- **Verification:** headless `-executeMethod SceneSetup.CreateBootScene` exit 0; scene has exactly one GameObject referencing the Bootstrap GUID.
- **Committed in:** `5704049`

**2. [Rule 3 - Blocking] Added `Unity.RenderPipelines.Universal.Runtime` ref to `BZ.PlayTests.asmdef`**
- **Found during:** Task 2
- **Issue:** The URP-active assertion (`is UniversalRenderPipelineAsset`) needs the URP runtime type; custom asmdefs don't inherit package auto-references (the exact Plan-04 landmine).
- **Fix:** Added the one reference. Not a seam change (test asmdef); does not affect BZ.Sim ArchitectureTests.
- **Files modified:** Assets/Tests/PlayMode/BZ.PlayTests.asmdef
- **Verification:** BootSceneTests compiled and passed the URP assertion.
- **Committed in:** `7c200d8`

**3. [Rule 2 - Missing Critical] Made Bootstrap's config loader resilient in a standalone player**
- **Found during:** Task 1
- **Issue:** A loose `Assets/Config/sim-config.json` is not bundled into standalone players, so a naive direct read would throw in the player and the walking skeleton (WS-1) wouldn't boot.
- **Fix:** `LoadConfig()` reads the real committed file via `Application.dataPath` (editor + PlayMode tests), and falls back to built-in defaults mirroring the JSON when the file isn't present — guaranteeing the player always boots + ticks.
- **Files modified:** Assets/Scripts/View/Bootstrap.cs
- **Verification:** PlayMode BootSceneTests reads the real file and ticks; player build boots on defaults (landmine logged for a future config phase).
- **Committed in:** `5704049`

**4. [Hygiene] Reverted first-build materialization churn (not committed)**
- **Found during:** Task 2 (and after each PlayMode run)
- **Issue:** The first `BuildPipeline.BuildPlayer` materialized URP + PlayerSettings defaults into committed assets (`DefaultVolumeProfile.asset` +784 lines, `URP-Asset.asset` prefiltering, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings.asset`).
- **Fix:** Reverted each per-file (`git checkout -- <file>`, targeted) so committed config stays in Plan-04's clean state; builds re-materialize on demand.
- **Verification:** clean `git status`; suite still green (logic tests are engine-free).
- **Committed in:** n/a (deliberately excluded)

---

**Total deviations:** 4 (2 blocking, 1 missing-critical, 1 hygiene). **Impact:** all necessary for a working, correctly-committed walking skeleton. No scope creep; no architectural change; seam graph and engine pin unchanged.

## Issues Encountered
- **SceneSmokeTests sabotage needed a stronger corruption.** The first attempt (truncating Boot.unity to 200 bytes) STAYED GREEN — Unity opens a truncated scene as an empty-but-valid scene (no error). Switching to genuinely-unparseable YAML (tab indentation + unterminated flow collections) produced the required RED ("Unable to parse file … Parser Failure at line 10: Expected closing '}'"). Landmine recorded: the guard catches malformed/unparseable YAML, not benign truncation.

## User Setup Required
None - no external service configuration required. (Owner-facing WS-1 "run the Linux player and see the tick counter" is the Plan-08 CI-artifact run + optional local run of `Builds/Linux/bz-successor`.)

## Next Phase Readiness
- **Plan 08 (CI):** `BuildScript.BuildLinux`/`BuildWindows` are the export entry points CI calls; both test modes (EditMode 46+1 / PlayMode 1) are green locally and ready for the game-ci matrix. Carries forward: re-verify `UNITY_PASSWORD` secret (possible Google-SSO account) and re-check `unity-builder` v5 inputs before pinning (per prior notes).
- **Later gameplay phases:** inherit the SimDriver accumulator, the minimal-scene rule, and the BuildScript pattern.
- No blockers. Goldens untouched; merge-gate bar (all green, 1 by-design skip) preserved.

## Self-Check: PASSED

- All 10 created source/scene/config/test files present on disk; SUMMARY present.
- All 3 task commits (`5704049`, `7c200d8`, `4549907`) exist in git history.
- Both player binaries present on disk (`Builds/Linux/bz-successor`, `Builds/Windows/bz-successor.exe`), gitignored and NOT committed.
- Full suite green: EditMode 46 total / 45 passed / 1 by-design skip / 0 failed; PlayMode 1/1. Goldens untouched.

---
*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Completed: 2026-07-12*
