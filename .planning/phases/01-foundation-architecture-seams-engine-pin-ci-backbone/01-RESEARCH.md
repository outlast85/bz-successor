# Phase 1: Foundation — Architecture Seams, Engine Pin & CI Backbone - Research

**Researched:** 2026-07-11
**Domain:** Code-first Unity 6.3 LTS on Linux — toolchain install, asmdef seam enforcement, fixed-tick deterministic sim, UTF headless testing, game-ci GitHub Actions with Personal license activation, Win/Linux exports
**Confidence:** HIGH (license flow, action versions, docker images, asmdef mechanics, Unity version/EOL — all tool-verified this session) / MEDIUM (CLI edge behaviors flagged in Assumptions Log)

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**Engine & toolchain (LOCKED — owner call 2026-07-11)**
- Unity **6.3 LTS**, pin the latest 6000.3.x patch available at install time (record in ProjectVersion.txt; STACK.md cites 6000.3.17f1 as of 2026-07-11)
- Toolchain install APPROVED by owner: Unity Hub + Unity 6.3 LTS Linux editor + Windows & Linux build-support modules + .NET SDK (~7-8GB total)
- **OWNER-ACTION checkpoint**: Unity ID (free) signup + Personal license activation in Unity Hub — plan as an explicit interactive checkpoint task (`autonomous: false`); walk the owner through it
- Owner's desktop session is X11 (Unity Linux requirement satisfied — verified)
- URP project template (retro-modern low-poly target; RTX-3050-class @60fps bar)

**Code-first law (LOCKED — condition of the Unity decision)**
- Minimal scene-file surface: ONE boot scene maximum in Phase 1; everything else constructed from code
- Prefab-wiring-in-code patterns; no editor-only magic that agents can't reproduce
- **asmdef-enforced seams**: `Sim` (pure C# simulation, no UnityEngine dependency where feasible), `Commands` (the order/command bus — every actor human or AI issues commands through it), `Net` (empty shell now; authority is a first-class field from day 0), `View` (rendering/interpolation reads sim state, never mutates it). Compile-time boundary violations = build failure
- Single-player runs as the 1-peer case of the authoritative sim from day 0 (netcode later becomes additive, not a rewrite)

**Version control & repo (APPROVED by owner)**
- Private GitHub repo **github.com/outlast85/bz-successor** — create, push existing commits, configure Actions secrets (tasks in this phase)
- Unity VCS hygiene per UNITY-COMMUNITY-INTEL finding 8: Asset Serialization = Force Text, Visible Meta Files, proper Unity .gitignore (Library/, Temp/, Logs/, UserSettings/ etc.)

**Test law (LOCKED — PROCESS.md + research)**
- Unity Test Framework (EditMode + PlayMode), runnable headless via batchmode locally and in CI
- **game-ci** GitHub Actions: unity-test-runner + unity-builder; the Unity **Personal license CI activation** (activate once in local Hub → paste .ulf contents into `UNITY_LICENSE` secret + `UNITY_EMAIL`/`UNITY_PASSWORD`) is a **HARD success criterion** of this phase — old in-CI ALF activation is dead (INTEL finding 13 / STACK.md)
- Fixed-tick SimWorld: deterministic tick loop owned by us (never frame-coupled); seeded RNG service; no wall-clock/Time.* reads inside Sim
- **Seeded golden-replay harness at the logic level** (command stream + state hash per tick) — Unity physics is non-deterministic cross-machine (INTEL finding 7), so replays compare discrete sim state, never physics bits
- **Sabotage-check discipline**: a test only counts once it has been shown to FAIL when its behavior is broken (break → red → revert → green, noted in implementation-notes.md). Guards against AI test-theater
- Every-scene-loads CI smoke test (scene corruption guard) — trivial in Phase 1 (one scene) but the harness exists from day 0

**Executor enablement (deliverable)**
- `docs/agent/CSHARP-STYLE.md` + `docs/agent/UNITY-PATTERNS.md` (or equivalent single reference): project C# conventions, code-first Unity patterns, asmdef graph map, forbidden APIs in Sim (UnityEngine.Time, Random without the seeded service, etc.) — written for AI executor agents
- PROCESS.md ritual applies: PLAN.md must LEAD with a "Decisions most likely to change" section; executors keep `implementation-notes.md`; phase closes with report + owner quiz (≥80%) — no feel gate for this phase (architecture sign-off gate instead)

**Explicitly OUT of this phase**
- NO Steam/Steamworks integration (enters at Phase 12 netcode; dev AppID then)
- NO FishNet package yet (enters at Phase 2 spike) — but the `Net` asmdef seam + authority field exist now
- NO gameplay, no tank, no art beyond a greybox floor for the walking skeleton

### Claude's Discretion
- Exact folder layout, asmdef names/graph shape, CI workflow file structure, test naming conventions, tuning-file format (JSON vs ScriptableObject-from-code), boot-scene composition, choice of greybox content in the walking skeleton

### Deferred Ideas (OUT OF SCOPE)
- FishNet package install + prediction hello-world → Phase 2 (Pipeline & Scale Spike)
- Steam/Steamworks anything → Phase 12
- Sentry crash reporting + analytics SDKs → later phase (launch shell); keep Phase 1 dependency-light
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| *(none mapped)* | Foundation phase — enables all 40 downstream v1 requirements | Whole document |
| TANK-06 (mechanism only) | Fixed-tick determinism substrate laid here; observable behavior verified in Phase 3 | Fixed-tick pattern, seeded RNG, golden-replay harness sections |

Per REQUIREMENTS.md: "Phases 1 (Foundation) and 2 carry no v1 feature requirement — they are architecture-establishing and de-risking phases that enable all 40 downstream. TANK-06's fixed-tick determinism mechanism is laid in Phase 1."
</phase_requirements>

## Summary

Everything the planner needs is verified and current. The three highest-stakes external facts checked out with corrections: (1) **The Unity Personal CI license flow is confirmed current** — three secrets (`UNITY_LICENSE` = full `.ulf` contents, `UNITY_EMAIL`, `UNITY_PASSWORD`), and the `.ulf` is now generated entirely inside Unity Hub ("Add license → Get a free personal license"); the old `.alf` → license.unity3d.com exchange described in INTEL finding 13 is stale and must not be planned around. (2) **The latest 6.3 LTS patch is 6000.3.19f1 (changeset `7689f4515d75`), not the 6000.3.17f1 STACK.md recorded** — EOL 2027-12-04 confirmed via endoflife.date API; game-ci docker images (`base`, `linux-il2cpp`, `windows-mono`) verified to exist on Docker Hub for .17f1, .18f1 and .19f1, so any of these pins is CI-safe, and image existence must be re-verified for whatever patch is current at install time. (3) **game-ci actions moved**: unity-test-runner latest is v4.3.1; **unity-builder shipped v5.0.0 on 2026-05-07** (Node 24 runtime, orchestrator refactor, legacy-CLI removal) — STACK.md's "v4" note is stale; recommendation below is to pin exact versions and prefer the battle-tested v4.8.1 for the builder with a logged tripwire to bump to v5.

The compile-time seam mechanism is confirmed: setting `"noEngineReferences": true` in an asmdef removes the UnityEngine/UnityEditor references from that assembly's compilation, making any engine-API use a hard compile error — this is the strongest possible enforcement for `BZ.Sim` and `BZ.Commands`, and it *automatically* enforces most of the forbidden-API list (UnityEngine.Time, UnityEngine.Random are simply unresolvable). What it does NOT block is the BCL (System.DateTime.Now, System.Random, Stopwatch) — those need a style-guide ban plus a source-scan architecture test. The environment audit found: git repo exists locally (10 doc commits on `master`, clean, no remote), gh CLI authenticated as outlast85 (repo `outlast85/bz-successor` does not exist yet), X11 session confirmed, docker available, and Unity Hub / editor / .NET SDK not yet installed (all owner-approved to install this phase).

**Primary recommendation:** Create the Unity project at the repo root as an *empty* project (no URP template — add URP via manifest and generate pipeline assets from code, which avoids all template bloat), enforce seams with four asmdefs (`BZ.Sim` and `BZ.Commands` with `noEngineReferences: true`), drive the fixed-tick SimWorld from a plain C# accumulator with a hand-rolled PCG32 RNG and FNV-1a state hash, and land CI as two workflow jobs (test matrix EditMode/PlayMode → build matrix StandaloneLinux64/StandaloneWindows64) pinned to `game-ci/unity-test-runner@v4.3.1` and `game-ci/unity-builder@v4.8.1` with `Library/` cached per-target. The Personal license activation is an interactive owner checkpoint before any CI work can go green.

## Project Constraints (from CLAUDE.md)

Repo-root `CLAUDE.md` was regenerated from STACK.md (commit `bbe8d2c`) — its directives mirror the canonical refs read for this research. Owner-level standing rules that bind this phase:

- **Confirm before installing/downloading** — toolchain install (~7-8GB) is already owner-APPROVED in CONTEXT.md; anything beyond that list needs fresh approval
- **No third-party code without approval** — Phase 1 installs only Unity first-party packages; FishNet/Steamworks are deferred by decision
- **Never delete files without permission**
- **Short plain answers to the owner; reports written for a smart non-coder** (PROCESS.md quiz/report law)
- **Engine names public OK, agent names NOT** — style guide docs must not embed AI agent names in shipped strings
- PROCESS.md ritual is law: blindspot pass before planning, PLAN.md leads with "Decisions most likely to change", implementation-notes.md during, report + quiz (≥80%) to close

## Architectural Responsibility Map

| Capability | Primary Tier | Secondary Tier | Rationale |
|------------|-------------|----------------|-----------|
| Fixed-tick SimWorld, entities, systems, seeded RNG, state hash | `BZ.Sim` (pure C#, engine-free) | — | Determinism + headless testability demand zero engine coupling; compiler enforces it |
| Command types + command bus (the wire format) | `BZ.Commands` (pure C#, engine-free) | — | Commands are the future network protocol; must serialize without engine types |
| Authority field (`AuthorityId` on every entity) | `BZ.Sim` (data) | `BZ.Net` (future validator) | Data lives with entities from day 0; Net validates inbound commands in Phase 12 |
| Net shell (constants, transport interface stubs) | `BZ.Net` (empty shell) | — | Exists only to lock the reference direction; FishNet glue lands here in Phase 2+ |
| Boot scene, SimDriver (accumulator), tick-counter overlay, greybox floor | `BZ.View` (UnityEngine) | — | The only tier allowed to read wall-clock; reads sim state, never mutates |
| Tests (unit, golden replay, architecture guards, scene smoke) | `BZ.Sim.Tests` (EditMode) + `BZ.PlayTests` (PlayMode) | — | EditMode ticks SimWorld directly (fast, no player loop); PlayMode exercises boot |
| Build scripts, URP asset generation, editor tooling | `BZ.Editor` (Editor-only asmdef) | — | `-executeMethod` entry points; never ships in players |
| Engine pin, serialization mode, quality settings | `ProjectSettings/` (committed YAML) | CI (asserts pin) | ProjectVersion.txt is the pin; game-ci auto-reads it |
| CI (license activation, test, export, artifacts) | GitHub Actions (game-ci) | Local batchmode (same commands) | Local and CI run the identical Unity CLI invocations |
| Repo, secrets, merge gate | GitHub (gh CLI) | GSD process law | Branch protection may be plan-gated (see Pitfall 10) |

## Standard Stack

### Core

| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity Editor (Linux) | **6000.3.19f1** (changeset `7689f4515d75`) — pin latest 6000.3.x at install time | Engine + editor | Latest 6.3 LTS patch as of 2026-07-11 `[VERIFIED: endoflife.date API — 6000.3 lts=true, latest=6000.3.19f1, eol=2027-12-04]`; changeset from unity.com release page `[CITED: unity.com/releases/editor/whats-new/6000.3.19f1]` |
| Unity Hub | latest .deb via official apt repo | Editor install + **the Personal license activation surface** | The `.ulf` the whole CI flow depends on is generated by Hub activation `[CITED: game.ci/docs/github/activation]` |
| com.unity.render-pipelines.universal (URP) | bundled with 6000.3 (resolve via Package Manager at creation) | Render pipeline | Locked decision; bundled version is authoritative for the editor patch |
| com.unity.test-framework (UTF) | 1.7.x stable (bundled; do NOT use 2.0-exp) | EditMode + PlayMode tests, batchmode CLI | STACK.md pin; 2.0 is experimental `[CITED: STACK.md]` |
| game-ci/unity-test-runner | **v4.3.1** (pin exact) | Run UTF tests in Actions | Latest release, published 2024-07-05 `[VERIFIED: GitHub API releases/latest]` |
| game-ci/unity-builder | **v4.8.1** (pin exact; v5.0.0 exists — see State of the Art) | Headless Win/Linux player exports in Actions | v4.8.1 = last mature v4; v5.0.0 (2026-05-07) is a major internal refactor (Node 24, orchestrator extraction) `[VERIFIED: GitHub API — v5.0.0 published 2026-05-07; tags v4.8.1, v4.8.0 …]` |
| unityci/editor docker images | `ubuntu-<version>-{base,linux-il2cpp,windows-mono}-3.2.2` | The CI runtime game-ci pulls | Images for 6000.3.17f1/.18f1/.19f1 all verified present `[VERIFIED: Docker Hub API HTTP 200 per tag]` |

### Supporting

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| gh CLI | 2.45.0 (installed, authenticated as outlast85) | Repo creation, secrets, run watching | All GitHub operations `[VERIFIED: local audit]` |
| git | 2.43.0 (installed) | VCS + UnityYAMLMerge hookup | Already in use (10 commits on `master`) `[VERIFIED: local audit]` |
| .NET SDK | 8.x LTS (to install — owner approved) | Agent-side tooling (Roslyn checks, `dotnet format`); Unity bundles its own compiler | Optional convenience; NOT required for Unity builds |
| docker | 29.1.3 (installed) | Optionally reproduce the exact CI image locally | Debugging CI-only failures `[VERIFIED: local audit]` |
| xvfb | apt package | Virtual display fallback for PlayMode batchmode if ever run without X11 | Dev box has X11; CI images handle this themselves |

### Alternatives Considered

| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| Empty project + URP-via-manifest | `com.unity.template.urp` template | Template ships sample scene/readme/tutorial assets = exactly the bloat the code-first law bans; stripping it is more work than never adding it |
| unity-builder v4.8.1 | v5.0.0 | v5 is 2 months old, big internal refactor; same license flow. Bump deliberately if CI logs show Node 20 action deprecation warnings |
| Hand-rolled PCG32 in Sim | Unity.Mathematics.Random | com.unity.mathematics carries UnityEngine conversion surface; referencing it from a `noEngineReferences` assembly risks CS0012-class overload failures (see Pitfall 4). PCG32 is ~25 lines, zero deps, provably stable |
| Hand-rolled FNV-1a 64 hash | xxHash lib / MD5 | Any external lib = a dependency + approval; crypto hashes are overkill and slower. FNV-1a is 10 lines and deterministic by construction |
| IMGUI (`OnGUI`) tick counter | TextMeshPro / uGUI canvas | TMP = package + font assets + scene objects for a dev overlay. IMGUI is zero-asset, code-only. Real HUD tech is a Phase 3 decision |
| Mono scripting backend for both Phase-1 exports | IL2CPP | IL2CPP-for-Windows cannot cross-compile from Linux (needs a Windows host) `[ASSUMED — long-standing documented Unity constraint]`; Mono keeps both exports on ubuntu runners. IL2CPP hardening is a later, deliberate step (Linux IL2CPP works on Linux runners when wanted) |

**Installation (locked sequence for the planner):**

```bash
# 1. Unity Hub via official apt repo [ASSUMED exact commands — verify at docs.unity.com/en-us/hub/install-hub-linux]
wget -qO- https://hub.unity3d.com/linux/keys/public | gpg --dearmor | sudo tee /usr/share/keyrings/Unity_Technologies_ApS.gpg >/dev/null
sudo sh -c 'echo "deb [signed-by=/usr/share/keyrings/Unity_Technologies_ApS.gpg] https://hub.unity3d.com/linux/repos/deb stable main" > /etc/apt/sources.list.d/unityhub.list'
sudo apt update && sudo apt install unityhub

# 2. OWNER CHECKPOINT (interactive, autonomous:false): open Hub GUI → sign in with Unity ID
#    → Preferences → Licenses → Add → "Get a free personal license"
#    Produces: ~/.local/share/unity3d/Unity/Unity_lic.ulf   [CITED: game.ci/docs/github/activation]
#    NOTE (from the doc): "Even if a license appears in Unity Hub, a .ulf file may not have been created" — verify the file exists.

# 3. Editor + modules headlessly (Hub CLI — deprecated from Hub 3.18 but functional; successor = "Unity CLI", see State of the Art)
unityhub --headless install --version 6000.3.19f1 --changeset 7689f4515d75 \
  --module linux-il2cpp --module windows-mono --childModules
unityhub --headless editors --installed   # verify

# 4. Repo + secrets (gh 2.45.0, already authenticated)
gh repo create outlast85/bz-successor --private --source . --remote origin --push
gh secret set UNITY_LICENSE < ~/.local/share/unity3d/Unity/Unity_lic.ulf
gh secret set UNITY_EMAIL --body "<unity-id-email>"
gh secret set UNITY_PASSWORD    # interactive stdin — keeps it out of shell history
```

**Version verification performed this session:**
- Unity 6000.3: `latest=6000.3.19f1, lts=true, eol=2027-12-04` `[VERIFIED: endoflife.date/api/unity.json]`
- game-ci actions: test-runner v4.3.1 / builder v5.0.0 latest, v4.8.1 prior `[VERIFIED: GitHub API]`
- Docker tags `ubuntu-6000.3.{17,18,19}f1-{base,linux-il2cpp,windows-mono}-3.2.2` all HTTP 200 `[VERIFIED: Docker Hub API]`
- FishNet 4.7.2R (2026-04-17) — matches STACK.md, NOT installed this phase `[VERIFIED: GitHub API]`
- Steamworks.NET 2025.163.0 (2025-12-24) — newer than STACK.md's 2025.162.1; irrelevant to Phase 1, note for STACK.md maintenance `[VERIFIED: GitHub API]`

## Package Legitimacy Audit

slopcheck was not available in this environment. However, **Phase 1 installs zero third-party registry packages**: every package is Unity first-party from the Unity-operated UPM registry (bundled with the pinned editor), and the two GitHub Actions are pinned to exact release tags of the official game-ci org.

| Package | Registry | Age | Downloads | Source Repo | slopcheck | Disposition |
|---------|----------|-----|-----------|-------------|-----------|-------------|
| com.unity.render-pipelines.universal | Unity UPM (first-party) | years | — | Unity-Technologies/Graphics | n/a | Approved (bundled with editor) |
| com.unity.test-framework | Unity UPM (first-party) | years | — | Unity-Technologies | n/a | Approved (bundled) |
| game-ci/unity-test-runner@v4.3.1 | GitHub Actions | 6+ yrs org | de-facto standard for Unity CI | github.com/game-ci/unity-test-runner | n/a | Approved — pin exact tag |
| game-ci/unity-builder@v4.8.1 | GitHub Actions | 6+ yrs org | de-facto standard | github.com/game-ci/unity-builder | n/a | Approved — pin exact tag |
| actions/checkout@v4, actions/cache@v4, actions/upload-artifact@v4 | GitHub Actions (GitHub official) | years | ubiquitous | github.com/actions | n/a | Approved |

**Packages removed due to slopcheck [SLOP] verdict:** none
**Packages flagged as suspicious [SUS]:** none
**Third-party (FishNet, Steamworks.NET, Sentry):** explicitly DEFERRED out of this phase by locked decision — no audit needed until Phase 2/12.

## Architecture Patterns

### System Architecture Diagram

```
                          PHASE-1 WALKING SKELETON — data flow

  [scripted command stream (test)]      [keyboard later; NONE in Phase 1]
                 │                                   │
                 ▼                                   ▼
        ┌─────────────────────────────────────────────────┐
        │  BZ.Commands  (pure C#, noEngineReferences)      │   the wire format
        │  ICommand types · CommandBus (queue, drain)      │
        └───────────────────────┬─────────────────────────┘
                                │ drained once per tick
                                ▼
        ┌─────────────────────────────────────────────────┐
        │  BZ.Sim  (pure C#, noEngineReferences)           │   the crown jewel
        │  SimWorld.Tick(dt=const) · entities{AuthorityId} │
        │  Pcg32 streams · StateHash (FNV-1a, quantized)   │
        │  NO UnityEngine (compiler-enforced) · NO wall    │
        │  clock · NO System.Random/DateTime (scan-guarded)│
        └───────┬──────────────────────────┬──────────────┘
                │ state read (never write) │ state read
                ▼                          ▼
   ┌────────────────────────┐   ┌──────────────────────────────┐
   │ BZ.Net (EMPTY SHELL)    │   │ BZ.View (UnityEngine)         │
   │ AuthorityIds constants  │   │ Boot scene (1 scene, 1 GO)    │
   │ reference direction      │   │ SimDriver: accumulator calls  │
   │ locked for Phase 2/12    │   │ Tick() at 60 Hz · OnGUI tick  │
   └────────────────────────┘   │ counter · greybox floor (code)│
                                 └──────────────────────────────┘
   TESTS: BZ.Sim.Tests (EditMode) ticks SimWorld directly — no player loop.
          BZ.PlayTests (PlayMode) boots the scene and asserts ticks advance.
   CI:    push → [license activate from secrets] → UTF tests → scene gate
          → export StandaloneLinux64 + StandaloneWindows64 → artifacts
```

### Recommended Project Structure

Unity project lives at the **repo root** (game-ci `projectPath` default; `.planning/` and `CLAUDE.md` sit outside `Assets/` so Unity never imports them).

```
bz-successor/
├── Assets/
│   ├── Scenes/Boot.unity          # THE one scene: 1 GameObject + Bootstrap
│   ├── Scripts/
│   │   ├── Sim/                   # BZ.Sim.asmdef  (noEngineReferences)
│   │   │   ├── SimWorld.cs  SimEntity.cs  Pcg32.cs  StateHash.cs
│   │   │   └── Systems/
│   │   ├── Commands/              # BZ.Commands.asmdef  (noEngineReferences)
│   │   │   ├── ICommand.cs  CommandBus.cs  SpawnCmd.cs  MoveCmd.cs
│   │   ├── Net/                   # BZ.Net.asmdef  (shell)
│   │   │   └── AuthorityIds.cs    # Local = 0; the day-0 authority vocabulary
│   │   ├── View/                  # BZ.View.asmdef
│   │   │   ├── Bootstrap.cs  SimDriver.cs  DebugOverlay.cs  GreyboxFloor.cs
│   │   └── Editor/                # BZ.Editor.asmdef (Editor-only)
│   │       ├── BuildScript.cs     # -executeMethod entry points
│   │       └── UrpSetup.cs        # one-shot pipeline-asset generation
│   ├── Settings/                  # URP asset + renderer (tiny committed YAML)
│   └── Tests/
│       ├── EditMode/              # BZ.Sim.Tests.asmdef
│       │   ├── SimWorldTests.cs  GoldenReplayTests.cs  ArchitectureTests.cs
│       │   └── SceneSmokeTests.cs
│       └── PlayMode/              # BZ.PlayTests.asmdef
│           └── BootSceneTests.cs
├── Packages/manifest.json + packages-lock.json   # committed
├── ProjectSettings/               # committed; ProjectVersion.txt = THE pin
├── TestData/goldens/              # outside Assets/ — no .meta, no import cost
│   ├── walking-skeleton.commands.jsonl
│   └── walking-skeleton.hashes.json
├── docs/agent/CSHARP-STYLE.md  UNITY-PATTERNS.md
├── .github/workflows/ci.yml
├── .gitignore                     # BEFORE first Unity commit (Pitfall 1)
└── .planning/  CLAUDE.md          # existing, untouched by Unity
```

### Pattern 1: asmdef seam enforcement (the compile-time law)

**What:** Four production asmdefs + two test asmdefs. `noEngineReferences: true` on Sim and Commands removes UnityEngine/UnityEditor from their compilation — `using UnityEngine;` becomes CS0246 at compile time `[VERIFIED: UnityCsReference AssemblyDefinitionImporterInspector + real-world CS0012 case in Cysharp/UniTask#716]`. Reference lists are allow-lists: an assembly can only see what it names.

**Reference graph (arrows = "references"):**
```
BZ.Sim        → BZ.Commands
BZ.Net        → BZ.Sim, BZ.Commands
BZ.View       → BZ.Sim, BZ.Commands           (Net NOT referenced by View)
BZ.Editor     → BZ.View, BZ.Sim, BZ.Commands   (Editor platform only)
BZ.Sim.Tests  → BZ.Sim, BZ.Commands            (EditMode)
BZ.PlayTests  → BZ.View, BZ.Sim, BZ.Commands   (PlayMode)
```

`Assets/Scripts/Sim/BZ.Sim.asmdef`:
```json
{
    "name": "BZ.Sim",
    "rootNamespace": "BZ.Sim",
    "references": ["BZ.Commands"],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": false,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": true
}
```
Use **name references, not GUIDs** (Inspector: "Use GUIDs" off) — names diff cleanly and are AI-legible. `autoReferenced: false` on Sim/Commands prevents any stray non-asmdef script (Assembly-CSharp) from reaching into them.

EditMode test asmdef (`Assets/Tests/EditMode/BZ.Sim.Tests.asmdef`) — the standard UTF shape:
```json
{
    "name": "BZ.Sim.Tests",
    "rootNamespace": "BZ.Sim.Tests",
    "references": ["UnityEngine.TestRunner", "UnityEditor.TestRunner", "BZ.Sim", "BZ.Commands"],
    "includePlatforms": ["Editor"],
    "overrideReferences": true,
    "precompiledReferences": ["nunit.framework.dll"],
    "autoReferenced": false,
    "defineConstraints": ["UNITY_INCLUDE_TESTS"],
    "noEngineReferences": false
}
```
PlayMode test asmdef: same minus `includePlatforms` restriction, plus `BZ.View`. `[ASSUMED — standard UTF-generated shape; verify against what 6000.3's "Create > Testing > Tests Assembly Folder" generates]`

**Gotcha (verified):** a `noEngineReferences` assembly can hit CS0012 ("type UnityEngine.X is defined in an assembly that is not referenced") merely by calling a *third-party* method whose overload set mentions engine types `[VERIFIED: Cysharp/UniTask#716]`. Consequence: BZ.Sim and BZ.Commands reference **nothing** external — no Unity packages, no NuGet — for the life of the project.

### Pattern 2: Fixed-tick SimWorld with an owned accumulator (never FixedUpdate)

**What:** Sim advances only via `SimWorld.Tick()`. The wall clock is read exactly once, in `BZ.View.SimDriver` — Sim cannot read it (no UnityEngine reference; BCL clocks banned by scan test). Time inside Sim is an integer tick counter; dt is a compile-time constant.

```csharp
// BZ.Sim — SimWorld.cs (pure C#; runs identically in EditMode tests, PlayMode, headless CI)
public sealed class SimWorld
{
    public const int TickRate = 60;                    // one place; a seam, not cement
    public long Tick { get; private set; }
    readonly Pcg32 _rngMovement, _rngCombat;           // per-stream RNG (see Pattern 3)

    public SimWorld(ulong seed)
    {
        _rngMovement = new Pcg32(seed, stream: 1);
        _rngCombat   = new Pcg32(seed, stream: 2);
    }

    public void Step(CommandBuffer commands)           // ONE tick; the only mutation path
    {
        ApplyCommands(commands);                        // drain bus → mutate state
        AdvanceSystems();                               // fixed-dt integration, integer math first
        Tick++;
    }

    public ulong ComputeStateHash() { /* Pattern 4 */ }
}
```

```csharp
// BZ.View — SimDriver.cs (the ONLY wall-clock read in the codebase)
public sealed class SimDriver : UnityEngine.MonoBehaviour
{
    const double FixedDt = 1.0 / SimWorld.TickRate;
    const int MaxCatchUpTicks = 8;                      // spiral-of-death guard
    double _accumulator;
    SimWorld _world; CommandBus _bus;

    void Update()
    {
        _accumulator += UnityEngine.Time.unscaledDeltaTime;
        int steps = 0;
        while (_accumulator >= FixedDt && steps++ < MaxCatchUpTicks)
        {
            _world.Step(_bus.Drain());
            _accumulator -= FixedDt;
        }
        if (steps > MaxCatchUpTicks) _accumulator = 0;  // dropped time, never dropped determinism
    }
}
```

**Why not FixedUpdate:** FixedUpdate couples the loop to Unity's physics stepping and `Time.fixedDeltaTime` project setting — a global any package can perturb, and unavailable headless-by-construction. An owned accumulator makes EditMode tests trivially fast: `for (int i = 0; i < 10_000; i++) world.Step(empty);` runs in milliseconds with no player loop at all. PlayMode tests exercise the same world through SimDriver to prove the wiring.

**Headless drive paths:**
- EditMode test: construct SimWorld directly, call `Step()` N times — no scene, no frames (the workhorse)
- PlayMode test: load Boot scene, `yield return null` frames, assert `Tick` advanced
- CI: identical, via `-runTests` batchmode (see CI section)

### Pattern 3: Seeded RNG service — hand-rolled PCG32, per-stream instances

**Decision:** implement PCG32 inside BZ.Sim (~25 lines). Rejected: `System.Random` — Microsoft documents that its algorithm may change across .NET versions and it is explicitly not guaranteed stable `[CITED: learn.microsoft.com System.Random remarks]`; also banned from Sim by the source-scan anyway. Rejected: `Unity.Mathematics.Random` — good algorithm (xorshift), but the package carries UnityEngine conversion surface (`math_unity_conversion.cs`) `[VERIFIED: Unity.Mathematics repo/NuGet NoDeps variant exists precisely because of this]` and referencing it from a noEngineReferences assembly risks the Pattern-1 CS0012 gotcha.

```csharp
// BZ.Sim — Pcg32.cs (PCG-XSH-RR 32; reference: pcg-random.org, O'Neill; permissive license)
public struct Pcg32
{
    ulong _state; readonly ulong _inc;

    public Pcg32(ulong seed, ulong stream)
    {
        _inc = (stream << 1) | 1UL;
        _state = 0; NextUInt();
        _state += seed; NextUInt();
    }

    public uint NextUInt()
    {
        ulong old = _state;
        _state = old * 6364136223846793005UL + _inc;
        uint xorshifted = (uint)(((old >> 18) ^ old) >> 27);
        int rot = (int)(old >> 59);
        return (xorshifted >> rot) | (xorshifted << (-rot & 31));
    }

    public int NextInt(int maxExclusive) => (int)(NextUInt() % (uint)maxExclusive);
    public ulong State => _state;                       // hashed into the state hash
}
```

**Per-stream discipline:** one `Pcg32` per system (movement, combat, spawning…), all derived from the match seed with distinct stream ids. Adding an RNG consumer to one system then never shifts another system's sequence — golden replays survive feature growth. RNG stream states are part of the state hash, so silent RNG misuse is caught by replay divergence.

### Pattern 4: Logic-level golden replay — state hash + command stream

**Hash:** FNV-1a 64-bit over a canonical field walk. Phase-1 state is integers (tick, entity ids, authority ids, RNG states) plus any positions from the greybox skeleton.

```csharp
// BZ.Sim — StateHash.cs
public struct StateHash
{
    ulong _h;
    public static StateHash New() => new StateHash { _h = 14695981039346656037UL };
    void AddByte(byte b) { _h ^= b; _h *= 1099511628211UL; }
    public void Add(ulong v) { for (int i = 0; i < 8; i++) AddByte((byte)(v >> (i * 8))); }
    public void Add(long v)  => Add((ulong)v);
    public void Add(int v)   => Add((ulong)(uint)v);
    // floats NEVER hashed raw — quantize to 1/1024 world units:
    public void AddQuantized(float v) => Add((long)System.Math.Round(v * 1024f));
    public ulong Value => _h;
}
```

**Deterministic float policy (the load-bearing rules):**
1. Prefer integer/fixed-point state where natural (economy will be exact-integer per ROADMAP; tick counters, ids, authority all ints)
2. Floats that exist (positions) are **quantized at hash time** (1/1024 units) — never hash raw bits
3. **No transcendentals in hashed state paths** (`Math.Sin/Cos/Pow` are not cross-runtime-guaranteed); `+ - * /` and `sqrt` are IEEE-754-deterministic on x64 SSE2 `[ASSUMED — standard IEEE/RyuJIT behavior]`
4. Same-platform guarantee is what we ship on: **dev box and CI runners are both linux-x64**, so hashes recorded locally hold in CI. Cross-OS trajectory identity is TANK-06's Phase-3 problem, tackled at quantized-trajectory level, not raw-bit level

**Command stream + golden format (repo-stored, human-diffable):**
- `TestData/goldens/walking-skeleton.commands.jsonl` — one JSON object per line: `{"tick":12,"type":"SpawnCmd","actor":0,"args":{...}}`. JSONL because AI agents and humans review diffs; binary comes later only if size demands
- `TestData/goldens/walking-skeleton.hashes.json` — `{"schema":1,"seed":123456789,"finalTick":600,"finalHash":"0x…","checkpoints":{"100":"0x…","300":"0x…"}}`
- `TestData/` sits **outside Assets/** — no .meta files, no import cost; tests read it via `Path.Combine(Application.dataPath, "..", "TestData", …)` (test asmdefs may use UnityEngine — only Sim/Commands are engine-free)
- Regenerating a golden is a **deliberate, reviewed commit** with a stated reason in implementation-notes.md, never an auto-fix

**The golden test (EditMode):** load command stream → construct `SimWorld(seed)` → step to finalTick feeding commands at their ticks → assert checkpoint + final hashes. A second test runs the same replay **twice in-process** and asserts identical hashes (catches static/shared mutable state).

### Pattern 5: Architecture guard tests (the anti-drift net)

Compile-time seams can be silently weakened by an agent editing the asmdef itself. Guard with EditMode tests:

```csharp
[Test] public void SimAsmdef_HasNoEngineReferences_True()
{
    var json = File.ReadAllText("Assets/Scripts/Sim/BZ.Sim.asmdef");
    StringAssert.Contains("\"noEngineReferences\": true", json.Replace("  ", " "));
}

[Test] public void SimAssembly_ReferencesOnlyCommands()
{
    var refs = typeof(BZ.Sim.SimWorld).Assembly.GetReferencedAssemblies().Select(a => a.Name);
    Assert.That(refs.Where(r => r.StartsWith("UnityEngine") || r == "BZ.View" || r == "BZ.Net"), Is.Empty);
}

[Test] public void SimSource_HasNoBannedBclTokens()   // BCL is NOT blocked by noEngineReferences
{
    string[] banned = { "System.Random", "DateTime.Now", "DateTime.UtcNow",
                        "Environment.TickCount", "Stopwatch", "Task.Delay", "Thread.Sleep" };
    var offenders = Directory.GetFiles("Assets/Scripts/Sim", "*.cs", SearchOption.AllDirectories)
        .SelectMany(f => banned.Where(t => File.ReadAllText(f).Contains(t)).Select(t => $"{f}: {t}"));
    Assert.That(offenders, Is.Empty);
}
```

This trio implements ROADMAP SC2's "guarded by a test that no sim/ code references view/ or net/" — stronger: compiler blocks engine refs, reflection blocks assembly refs, source scan blocks the BCL loopholes the compiler cannot see.

### Pattern 6: Project creation + URP from code (no template)

```bash
EDITOR=~/Unity/Hub/Editor/6000.3.19f1/Editor/Unity

# Create the project AT the repo root (Unity only imports Assets/ — .planning/, CLAUDE.md untouched)
"$EDITOR" -batchmode -quit -createProject /home/outlast/Desktop/bz-successor -logFile /tmp/create.log
# [ASSUMED: -createProject into a non-empty dir works since only Assets/ is imported —
#  verify on first run; fallback: create in a temp dir, move Assets/ Packages/ ProjectSettings/ in]
```

Then, one editor invocation with an editor script that:
1. Adds URP: `UnityEditor.PackageManager.Client.Add("com.unity.render-pipelines.universal")` — resolves the editor-correct bundled version into manifest.json (commit manifest + packages-lock)
2. Creates pipeline assets from code and assigns them:

```csharp
// BZ.Editor — UrpSetup.cs (one-shot; assets committed after, tiny YAML)
public static void CreateUrpAssets()
{
    var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
    AssetDatabase.CreateAsset(rendererData, "Assets/Settings/URP-Renderer.asset");
    var pipeline = UniversalRenderPipelineAsset.Create(rendererData);   // [ASSUMED exact API — verify signature in 6000.3]
    AssetDatabase.CreateAsset(pipeline, "Assets/Settings/URP-Asset.asset");
    GraphicsSettings.defaultRenderPipeline = pipeline;
    QualitySettings.renderPipeline = pipeline;   // set for EVERY quality level or built-in RP sneaks back (Pitfall 6)
    AssetDatabase.SaveAssets();
}
```

3. Project settings from code or direct YAML edit: Asset Serialization = Force Text and Visible Meta Files (both 6.x defaults — **verify, don't assume**, per STACK.md); Company/Product name; linear color space (URP default)

**ProjectVersion.txt pin mechanics:** `ProjectSettings/ProjectVersion.txt` is written by the editor (`m_EditorVersion: 6000.3.19f1` + `m_EditorVersionWithRevision: 6000.3.19f1 (7689f4515d75)`). Committing it IS the pin: game-ci's default `unityVersion: auto` reads it to select the docker image `[CITED: game.ci docs]`, and any agent opening the project with a different editor triggers Unity's upgrade prompt — the tripwire. CI additionally asserts the pin (Validation Architecture). Bumps happen only on a branch, deliberately, re-verifying docker-image existence + re-running the license check (INTEL finding 14).

### Pattern 7: Boot scene + walking-skeleton view

- **Boot.unity**: exactly one GameObject ("Boot") with `Bootstrap` — the scene YAML stays ~40 lines forever
- `Bootstrap.Awake()`: constructs CommandBus + SimWorld(seed from a committed config), adds SimDriver, spawns greybox floor from code (`GameObject.CreatePrimitive(PrimitiveType.Plane)` + a camera + a directional light — all code), adds DebugOverlay
- `DebugOverlay`: IMGUI only — `void OnGUI() => GUI.Label(new Rect(10,10,400,20), $"tick {_world.Tick}  hash 0x{_world.ComputeStateHash():X16}");` — zero packages, zero scene objects, satisfies "owner runs the Linux build and sees the greybox boot scene with a tick counter"
- Scripted command stream for the skeleton: a small committed JSONL fed by Bootstrap in "demo mode" so the booted game exercises the same replay path the tests use

### Pattern 8: Build scripts (one method, used locally AND by CI)

```csharp
// BZ.Editor — BuildScript.cs
public static class BuildScript
{
    static string[] Scenes => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

    public static void BuildLinux()   => Build(BuildTarget.StandaloneLinux64,  "Builds/Linux/bz-successor");
    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/bz-successor.exe");

    static void Build(BuildTarget target, string path)
    {
        var report = BuildPipeline.BuildPlayer(Scenes, path, target, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);                   // CI needs the non-zero exit
    }
}
```
Local: `"$EDITOR" -batchmode -quit -projectPath . -executeMethod BuildScript.BuildLinux -logFile -`. CI: pass `buildMethod: BuildScript.BuildLinux` to unity-builder (or accept game-ci's built-in default build method — ours keeps local/CI identical, which fits the ethos). Phase 1 scripting backend: **Mono for both targets** (see Alternatives; IL2CPP-for-Windows requires a Windows host).

### Pattern 9: The CI workflow (`.github/workflows/ci.yml` shape)

```yaml
name: ci
on:
  push: { branches: [master] }
  pull_request: {}

jobs:
  test:
    name: UTF ${{ matrix.testMode }}
    runs-on: ubuntu-latest
    strategy:
      fail-fast: false
      matrix: { testMode: [EditMode, PlayMode] }
    steps:
      - uses: actions/checkout@v4
      - uses: actions/cache@v4
        with:
          path: Library
          key: Library-test-${{ hashFiles('ProjectSettings/ProjectVersion.txt', 'Packages/packages-lock.json') }}-${{ hashFiles('Assets/**') }}
          restore-keys: |
            Library-test-${{ hashFiles('ProjectSettings/ProjectVersion.txt', 'Packages/packages-lock.json') }}-
            Library-test-
      - uses: game-ci/unity-test-runner@v4.3.1
        env:
          UNITY_LICENSE: ${{ secrets.UNITY_LICENSE }}
          UNITY_EMAIL: ${{ secrets.UNITY_EMAIL }}
          UNITY_PASSWORD: ${{ secrets.UNITY_PASSWORD }}
        with:
          testMode: ${{ matrix.testMode }}
          githubToken: ${{ secrets.GITHUB_TOKEN }}     # per-test check annotations
      - uses: actions/upload-artifact@v4
        if: always()
        with: { name: test-results-${{ matrix.testMode }}, path: artifacts, retention-days: 7 }

  build:
    name: Export ${{ matrix.targetPlatform }}
    needs: test
    runs-on: ubuntu-latest
    strategy:
      fail-fast: false
      matrix: { targetPlatform: [StandaloneLinux64, StandaloneWindows64] }
    steps:
      - uses: actions/checkout@v4
      - uses: actions/cache@v4
        with:
          path: Library
          key: Library-${{ matrix.targetPlatform }}-${{ hashFiles('ProjectSettings/ProjectVersion.txt', 'Packages/packages-lock.json') }}-${{ hashFiles('Assets/**') }}
          restore-keys: |
            Library-${{ matrix.targetPlatform }}-${{ hashFiles('ProjectSettings/ProjectVersion.txt', 'Packages/packages-lock.json') }}-
            Library-${{ matrix.targetPlatform }}-
      - uses: game-ci/unity-builder@v4.8.1
        env:
          UNITY_LICENSE: ${{ secrets.UNITY_LICENSE }}
          UNITY_EMAIL: ${{ secrets.UNITY_EMAIL }}
          UNITY_PASSWORD: ${{ secrets.UNITY_PASSWORD }}
        with:
          targetPlatform: ${{ matrix.targetPlatform }}
          buildMethod: BuildScript.Build${{ matrix.targetPlatform == 'StandaloneLinux64' && 'Linux' || 'Windows' }}
      - uses: actions/upload-artifact@v4
        with: { name: player-${{ matrix.targetPlatform }}, path: build, retention-days: 7 }
```

Key mechanics: `unityVersion` defaults to auto (reads ProjectVersion.txt = the pin does the work); **Library cache key includes targetPlatform** — a Library built for one target poisons another (Pitfall 3); `retention-days: 7` keeps artifact storage under the free 500MB; the three license secrets appear in every Unity job. *(Exact buildMethod ternary syntax is illustrative — planner may prefer two explicit jobs over matrix cleverness for AI-legibility.)*

**Local batchmode invocations (same law as CI):**
```bash
# EditMode (fast; -nographics fine)
"$EDITOR" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode \
  -testResults "$PWD/artifacts/editmode.xml" -logFile "$PWD/artifacts/editmode.log"
# PlayMode (dev box has X11; if ever display-less, use xvfb-run — see Pitfall 5)
"$EDITOR" -batchmode -projectPath . -runTests -testPlatform PlayMode \
  -testResults "$PWD/artifacts/playmode.xml" -logFile "$PWD/artifacts/playmode.log"
# RULE: never pass -quit together with -runTests (it can abort the run; Unity exits
# itself after tests, non-zero on failure). [ASSUMED — community-established; UTF 1.3
# manual documents -runTests/-testPlatform/-testResults but not the -quit interaction]
```
`-testPlatform` accepts `EditMode`, `PlayMode`, or any BuildTarget enum value (runs tests on a built player) `[CITED: docs.unity3d.com com.unity.test-framework@1.3 reference-command-line]`. **Batchmode still requires an activated license** — the local Hub activation covers local runs; CI activates per-job from the secrets.

### Anti-Patterns to Avoid

- **URP template as the starting point:** imports sample scene/tutorial bloat that must then be stripped with .meta churn. Start empty; add URP by manifest
- **Sim logic in FixedUpdate / reading Time.*:** frame-couples the sim; blocked by asmdef anyway — do not "fix" this by weakening the asmdef
- **Hashing raw float bits or physics state:** INTEL finding 7 — Unity physics is non-deterministic cross-machine; hash quantized logic state only
- **`Assembly-CSharp` scripts (code outside any asmdef):** auto-references everything, bypassing seams. Rule: every .cs lives under an asmdef; a guard test can assert Assembly-CSharp is empty
- **Editing .meta files or moving assets without their .meta:** GUID breakage silently severs references (INTEL 8) — asset + .meta are an atomic pair in every operation
- **Building CI on `unity-request-activation-file`/`unity-activate` helper actions:** relics of the dead ALF flow (last releases 2022-2023 `[VERIFIED: GitHub API]`); test-runner/builder handle activation internally from the three secrets
- **`@v4` floating tags in workflows:** pin exact (`@v4.3.1`) — reproducibility + supply-chain hygiene

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| CI license activation | Custom activation scripts / puppeteer | game-ci test-runner/builder built-in activation from 3 secrets | Activation is brittle and version-sensitive; game-ci maintains it |
| Test running/reporting | Custom NUnit harness | UTF `-runTests` + NUnit XML + game-ci annotations | UTF is the only supported headless path into Unity's player loop |
| Player exports | Manual editor GUI builds | `BuildPipeline.BuildPlayer` via `-executeMethod` + unity-builder | Reproducible, headless, identical local/CI |
| Scene/prefab merges | Manual YAML merging | UnityYAMLMerge (Smart Merge) in .gitattributes/.gitconfig | Purpose-built; scenes stay near-empty anyway |
| Docker CI environment | Custom Unity docker images | unityci/editor official images (auto-selected by game-ci) | Licensed, module-complete, patch-matched images exist for 6000.3.x `[VERIFIED]` |

**Deliberate hand-roll EXCEPTIONS (justified inversions):**

| We hand-roll | Instead of | Justification |
|--------------|-----------|---------------|
| PCG32 RNG (~25 lines) | System.Random / Unity.Mathematics | Cross-version stability documented-unstable (System.Random) / engine-surface risk in noEngineReferences assembly (Unity.Mathematics). Determinism is a phase requirement; owning the PRNG is standard practice in deterministic game sims |
| FNV-1a 64 hash (~10 lines) | Hash libs | Zero-dependency law for Sim; non-crypto use; trivially verifiable |
| Fixed-tick accumulator (~15 lines) | FixedUpdate / FishNet TimeManager | FixedUpdate = engine coupling (banned); FishNet deferred to Phase 2 by locked decision — Phase 12 binds this loop to FishNet's tick, which is why TickRate is a single named constant |

**Key insight:** in this codebase the don't-hand-roll boundary runs along the asmdef seam — inside BZ.Sim, dependencies are the risk, so tiny owned primitives win; outside it, mature infrastructure (game-ci, UTF, BuildPipeline) wins.

## Common Pitfalls

### Pitfall 1: .gitignore after project creation (.meta/Library churn bomb)
**What goes wrong:** `-createProject` generates `Library/` (thousands of files), `Temp/`, `Logs/`, `UserSettings/`; committing any of it bloats the repo and poisons future diffs.
**How to avoid:** Commit the official Unity .gitignore (github/gitignore Unity.gitignore — INTEL 8) **before** running `-createProject`. Add PlayMode-test noise: `Assets/InitTestScene*.unity*`. Never commit `Library/` (INTEL 14).
**Warning signs:** first Unity commit touches >200 files.

### Pitfall 2: License activation fails silently or intermittently in CI
**What goes wrong:** The HARD criterion of the phase. Failure modes: (a) `.ulf` never generated locally despite Hub showing a license — the game.ci doc warns "Even if a license appears in Unity Hub, a .ulf file may not have been created" `[CITED]`; (b) pasted partial `.ulf` contents into the secret; (c) game-ci's known intermittent "Unclassified error" Personal activation failure (INTEL 13 caveat); (d) building the flow on the dead ALF path.
**How to avoid:** Verify `~/.local/share/unity3d/Unity/Unity_lic.ulf` exists and is non-trivial (`wc -c` — a few KB of XML) before setting secrets; set the secret from the file via stdin redirect (never copy-paste through a terminal); on "Unclassified error", re-run the job first, re-generate the `.ulf` second. Expect periodic re-activation over the project's life.
**Warning signs:** CI log lines around "Unity license" / "activation" before any test output.

### Pitfall 3: Library cache poisoning across targets and version bumps
**What goes wrong:** A cached `Library/` from a StandaloneLinux64 build restored into a StandaloneWindows64 job forces a full re-import every run (or worse, stale import artifacts); a cache from an older editor patch survives a version bump.
**How to avoid:** Cache key = `Library-<targetPlatform>-<hash(ProjectVersion.txt, packages-lock.json)>-<hash(Assets/**)>` — target in the key, pin file in the key. On corruption symptoms: bump a cache-version prefix to invalidate wholesale.
**Warning signs:** "cache hit" logged but import still takes many minutes; shader/import errors only in CI.

### Pitfall 4: noEngineReferences BCL loophole + third-party overload trap
**What goes wrong:** Agents assume the compiler enforces ALL determinism law. It only blocks UnityEngine/UnityEditor — `System.DateTime.Now`, `System.Random`, `Stopwatch` still compile inside Sim and silently break replays. Separately, referencing any package from Sim can trigger CS0012 via engine-typed overloads `[VERIFIED: UniTask#716]`.
**How to avoid:** The Pattern-5 source-scan test + the CSHARP-STYLE.md forbidden list; BZ.Sim/BZ.Commands reference nothing external, ever.
**Warning signs:** golden replay diverges between runs separated by time-of-day or machine restarts.

### Pitfall 5: PlayMode tests under -nographics
**What goes wrong:** EditMode + `-nographics` is fine; PlayMode tests historically have graphics-dependent paths and `-nographics` PlayMode runs have known failure modes. `[ASSUMED — long-standing community-reported limitation; unverified for 6000.3]`
**How to avoid:** Locally: run PlayMode without `-nographics` (dev box has X11), or under `xvfb-run` if ever display-less. CI: the unityci images/game-ci handle display virtualization — don't hand-add `-nographics` via customParameters for PlayMode.
**Warning signs:** PlayMode job hangs at startup or fails creating a graphics device.

### Pitfall 6: URP assigned to Graphics but not Quality levels
**What goes wrong:** `GraphicsSettings.defaultRenderPipeline` set, but Quality levels retain a null/other pipeline → builds fall back to built-in RP on some quality tiers; magenta materials or wrong pipeline in the player only.
**How to avoid:** UrpSetup assigns the pipeline asset to default AND every quality level; a PlayMode assertion in BootSceneTests checks `GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset`.
**Warning signs:** editor looks right, exported player renders magenta/unlit.

### Pitfall 7: Version drift between STACK.md and reality (already happened)
**What goes wrong:** STACK.md pinned 6000.3.17f1 and "unity-builder v4" on 2026-07-11 — same-day research found 6000.3.19f1 and builder v5.0.0. Docs staleness is measured in days here.
**How to avoid:** The install task re-runs the three verification probes (endoflife.date API for latest 6000.3.x; Docker Hub tag existence for the chosen patch across base/linux-il2cpp/windows-mono; gh API for action latest) and records actual pins in implementation-notes.md + updates STACK.md.
**Warning signs:** none — this is a do-it-at-install-time discipline.

### Pitfall 8: -createProject into the existing non-empty repo root
**What goes wrong:** Repo root already holds `.git/`, `.planning/`, `CLAUDE.md`. `-createProject` behavior against a non-empty directory is not documented crisply. `[ASSUMED risk]`
**How to avoid:** Try it (Unity imports only `Assets/`, so stray root files are inert); if it refuses, create in a scratch dir and move `Assets/ Packages/ ProjectSettings/` into the repo root — equivalent result, and game-ci's default `projectPath: .` then just works.
**Warning signs:** create log errors, or project opens with unexpected imported junk.

### Pitfall 9: Hub CLI deprecation mid-project
**What goes wrong:** `unityhub --headless install` is deprecated from Hub 3.18.0 in favor of the new "Unity CLI" `[CITED: docs.unity.com/en-us/hub — "The Hub CLI is deprecated from version 3.18.0… use the Unity CLI instead"]`. It still works today; a future Hub auto-update could break install scripts.
**How to avoid:** Install scripts are one-shot in Phase 1 (editor gets installed once); record the exact commands + Hub version in implementation-notes.md; if the flag dies later, the successor is Unity CLI (`docs.unity.com/en-us/hub/unity-cli-reference`).
**Warning signs:** `--headless` unrecognized after a Hub update.

### Pitfall 10: "CI blocks merge on red" vs GitHub free tier + branching_strategy none
**What goes wrong:** ROADMAP SC3 says CI "blocks merge on red". Two frictions: (a) branch protection / ruleset **enforcement on private repos requires a paid plan (GitHub Pro, ~$4/mo)** `[ASSUMED — well-known GitHub pricing; verify with 'gh api user --jq .plan.name']`; (b) `.planning/config.json` sets `branching_strategy: "none"` — work lands on `master` directly, so there may be no PR to block.
**How to avoid:** Planner surfaces a small owner decision: (option A) $4/mo GitHub Pro + a required-status ruleset on master; (option B) reframe SC3 as push-triggered CI + a process law "red CI = stop-the-line; no next task starts while master is red" (enforced by the GSD orchestrator, consistent with solo-dev reality). Either satisfies the intent; B costs nothing.
**Warning signs:** none — decision point, not a bug.

### Pitfall 11: CI minutes and artifact budget on the free tier
**What goes wrong:** Free tier = 2,000 Actions minutes/mo + 500MB artifact storage for private repos `[ASSUMED — standard GitHub pricing]`. Unity jobs are docker-heavy: image pull ~2-4 min each, cold imports slow.
**Estimates (Phase-1-sized project):** test job ~5-8 min warm / ~10-15 cold; each build job ~6-10 warm / ~12-20 cold. Full pipeline ≈ **20-35 min billable warm, 45-70 cold** → roughly 55-90 warm runs/month within free tier. `[ASSUMED estimates]`
**How to avoid:** `retention-days: 7` on artifacts; `paths-ignore: ['.planning/**', 'docs/**', '*.md']` on the workflow triggers so doc commits don't burn Unity minutes; watch the usage page during the first week.
**Warning signs:** email from GitHub at 75%/100% of included minutes.

### Pitfall 12: Force Text / Visible Meta Files assumed, not verified
**What goes wrong:** Both are 6.x defaults "— verify" (STACK.md's own caveat). If a settings migration or template flips them, binary scenes silently enter the repo.
**How to avoid:** After creation, assert `ProjectSettings/EditorSettings.asset` contains `m_SerializationMode: 2` (ForceText) and external version control "Visible Meta Files"; cheap CI grep keeps it true forever.
**Warning signs:** git shows a `.unity` file as binary.

## Code Examples

All core examples are embedded in Architecture Patterns above (asmdef JSONs, SimDriver accumulator, Pcg32, StateHash, architecture guard tests, UrpSetup, BuildScript, ci.yml, batchmode commands). Two additions:

### Every-scene-loads smoke test (EditMode — fast, headless-safe)
```csharp
// BZ.Sim.Tests — SceneSmokeTests.cs (references UnityEditor — test asmdef, Editor platform)
[Test]
public void EveryBuildScene_OpensWithoutErrors()
{
    foreach (var scene in EditorBuildSettings.scenes.Where(s => s.enabled))
    {
        LogAssert.NoUnexpectedReceived();                       // arm the error trap
        var opened = EditorSceneManager.OpenScene(scene.path, OpenSceneMode.Single);
        Assert.IsTrue(opened.IsValid(), $"Scene failed to open: {scene.path}");
    }
}
```
Trivial with one scene; the harness existing from day 0 is the point (ROADMAP SC3's corruption guard — note the ROADMAP's `.tscn/.tres` wording is a Godot-era leftover; the Unity analog is `.unity/.prefab/.asset`, which this test covers).

### PlayMode boot test (proves the walking-skeleton wiring)
```csharp
// BZ.PlayTests — BootSceneTests.cs
[UnityTest]
public IEnumerator BootScene_TicksAdvance_AndUrpActive()
{
    SceneManager.LoadScene("Boot");
    yield return null;                                          // one frame to Awake
    var driver = Object.FindFirstObjectByType<SimDriver>();
    long t0 = driver.World.Tick;
    yield return new WaitForSecondsRealtime(0.5f);
    Assert.Greater(driver.World.Tick, t0, "SimWorld is not ticking");
    Assert.IsInstanceOf<UniversalRenderPipelineAsset>(GraphicsSettings.currentRenderPipeline);
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| ALF manual activation for Personal in CI (`.alf` → license.unity3d.com → `.ulf`) | `.ulf` generated entirely in local Hub ("Get a free personal license") → contents into `UNITY_LICENSE` secret | Unity removed the manual-Personal path (pre-2026) | INTEL finding 13's `.alf` description is STALE — do not plan around it; game.ci doc is authoritative `[CITED]` |
| game-ci unity-builder v4 (Node 20) | v5.0.0 (Node 24, orchestrator refactor, legacy-CLI removal) | 2026-05-07 `[VERIFIED]` | Pin v4.8.1 now (mature); tripwire: bump to v5 when CI logs warn about Node 20 action deprecation |
| Unity Hub CLI (`--headless`) | "Unity CLI" (new tool) | Hub 3.18.0 deprecation notice | Old flags still work; one-shot install scripts fine; record fallback |
| 6000.3.17f1 (STACK.md pin) | 6000.3.19f1 latest (changeset 7689f4515d75) | rolling patches | Pin latest at install time per locked decision; re-verify docker images for the chosen patch |
| Steamworks.NET 2025.162.1 (STACK.md) | 2025.163.0 | 2025-12-24 `[VERIFIED]` | No Phase-1 impact (Steam deferred); STACK.md maintenance note |

**Deprecated/outdated:**
- `game-ci/unity-request-activation-file` + `unity-activate` helper actions: last releases 2023/2022 — relics of the ALF era, do not use
- UTF 2.0: still experimental — stay on bundled 1.7.x stable
- INTEL finding 13's game-ci Node.js claims: explicitly REFUTED by the intel loop itself — treat CI runtime versions as check-at-setup-time

## Assumptions Log

| # | Claim | Section | Risk if Wrong |
|---|-------|---------|---------------|
| A1 | Unity Hub apt-repo install commands (exact key/repo lines) | Installation | Low — verify at docs.unity.com/en-us/hub/install-hub-linux during execution |
| A2 | Never combine `-quit` with `-runTests`; Unity self-exits non-zero on test failure | Pattern 9 | Low — game-ci abstracts it in CI; local wrapper checks exit code + parses XML either way |
| A3 | CI minutes estimates (20-35 warm / 45-70 cold per full run) | Pitfall 11 | Medium — if 2-3x worse, free tier tightens; measure in week 1 |
| A4 | Branch protection/ruleset enforcement on private repos requires GitHub Pro | Pitfall 10 | Low — one command verifies (`gh api user --jq .plan.name`); fallback (process gate) costs nothing |
| A5 | IL2CPP-for-Windows cannot cross-compile from a Linux host | Alternatives | Low for Phase 1 (Mono chosen); matters for release hardening later |
| A6 | `UniversalRenderPipelineAsset.Create(rendererData)` exact editor API shape in 6000.3 | Pattern 6 | Low — worst case: create the two assets once in-editor and commit them (equally code-first in effect) |
| A7 | GitHub free tier: 2,000 min/mo + 500MB artifacts (private) | Pitfall 11 | Low — public pricing, stable for years |
| A8 | `-createProject` works into a non-empty directory | Pitfall 8 | Low — documented fallback (create-and-move) is equivalent |
| A9 | PlayMode + `-nographics` unreliable | Pitfall 5 | Low — avoidance costs nothing (X11 present; CI images handle it) |
| A10 | UTF bundled with 6000.3 is 1.7.x line | Standard Stack | Low — whatever stable version is bundled is correct; assert it is not 2.0-exp |
| A11 | Standard UTF test-asmdef JSON shape (overrideReferences + nunit precompiled) | Pattern 1 | Low — generate via editor "Tests Assembly Folder" once and diff |
| A12 | IEEE-754 determinism of basic float ops on linux-x64 .NET/Mono (no transcendentals) | Pattern 4 | Medium — mitigated by quantized hashing + same-arch dev/CI; replay-twice test catches violations early |

## Open Questions (ALL RESOLVED in plans)

> Resolution map: Q1 → 01-03 Task 3 (merge-gate decision checkpoint) · Q2 → 01-01 Task 3 (install-time re-probe) · Q3 → 01-04 Task 1 (createProject fallback) · Q4 → 01-08 Task 1 (activation-flake retry) · Q5 → 01-07 Task 1 (sim-config.json)

1. **GitHub plan → merge-gate mechanism (Pitfall 10)**
   - What we know: repo will be private; free tier likely; `branching_strategy: none` in config
   - What's unclear: owner's GitHub plan (`gh api user --jq .plan.name` answers it)
   - Recommendation: planner adds a 2-minute decision checkpoint — Pro + ruleset (A) vs process stop-the-line law (B); default B (zero cost, honest for solo)
2. **Exact patch at install time**
   - What we know: 6000.3.19f1 latest today, images verified
   - What's unclear: a .20f1 may exist at execution
   - Recommendation: install task re-probes (endoflife.date + Docker Hub tags) and pins whatever passes both; records in implementation-notes.md
3. **`-createProject` vs non-empty root (A8)** — resolve empirically at execution; both paths documented
4. **game-ci "Unclassified error" activation flake (INTEL 13 caveat)** — plan a retry step + the regenerate-.ulf fallback in the CI task's verification notes; treat one flake as retry-able, repeated failure as re-activation
5. **Tuning-file format (Claude's-discretion item)** — Phase 1 needs only a seed + tick-rate config: recommend a tiny committed JSON read by Bootstrap (JSON over ScriptableObject keeps Sim-relevant config engine-free and diffable); revisit when real tuning data appears in Phase 3

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| X11 session | Unity Linux editor | YES | XDG_SESSION_TYPE=x11, DISPLAY=:0 | — (already satisfied; Wayland would be the problem) |
| git | repo + hygiene | YES | 2.43.0 | — |
| gh CLI (authenticated) | repo creation, secrets | YES | 2.45.0, outlast85, keyring, SSH | — |
| Local git repo | push to new remote | YES | `master`, 10 commits, clean, **no remote yet** | — |
| github.com/outlast85/bz-successor | CI target | NO (verified absent) | — | created this phase via gh |
| Unity Hub | editor install + license | NO | — | install this phase (owner-approved) |
| Unity Editor 6000.3.x | everything | NO | — | install this phase (owner-approved) |
| Unity `.ulf` license file | local batchmode + CI secret | NO (`~/.local/share/unity3d` absent) | — | OWNER checkpoint: Unity ID + Hub activation |
| .NET SDK | agent-side tooling (optional) | NO | — | install this phase (owner-approved); not build-blocking |
| node/npm | (game-ci runs actions server-side; not needed locally) | YES | v22.22.0 | — |
| docker | optional local CI reproduction | YES | 29.1.3 | optional |
| ctx7 / Context7 MCP | docs lookup | NO | — | web verification used instead (done) |
| slopcheck | package audit | NO | — | N/A — zero third-party registry packages this phase |

**Missing dependencies with no fallback:** none — every missing item is scheduled for install inside this phase with owner approval already granted; the `.ulf` is the one item only the owner can produce (interactive checkpoint).

**Missing dependencies with fallback:** .NET SDK (optional tooling), docker-based local CI reproduction (optional).

## Validation Architecture

*(workflow.nyquist_validation = true in .planning/config.json — section required)*

### Test Framework

| Property | Value |
|----------|-------|
| Framework | Unity Test Framework (bundled stable, 1.7.x line — assert not 2.0-exp) + NUnit |
| Config file | none (test asmdefs ARE the config) — see Wave 0 |
| Quick run command | `"$EDITOR" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults "$PWD/artifacts/editmode.xml" -logFile -` (~60-90s incl. editor boot) |
| Full suite command | quick run + same with `-testPlatform PlayMode` (no `-nographics`) (~3-6 min local) |

### Phase Requirements → Test Map

Phase has no mapped v1 requirement IDs; the map below covers the phase SUCCESS CRITERIA (ROADMAP Phase 1 + CONTEXT walking skeleton) so VALIDATION.md derives directly.

| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| SC-1a | SimWorld runs scripted command stream N ticks headless, fixed tick | unit (EditMode) | quick run, filter `-testFilter "BZ.Sim.Tests.SimWorldTests"` | NO — Wave 0 |
| SC-1b | Golden replay reproduces identical state hash (checkpoints + final) | unit (EditMode) | `-testFilter "GoldenReplayTests"` | NO — Wave 0 |
| SC-1c | Replay run twice in-process → identical hashes (no static-state leaks) | unit (EditMode) | `-testFilter "GoldenReplayTests.ReplayTwice"` | NO — Wave 0 |
| SC-1d | Same hash on dev box AND CI (same-arch determinism holds) | integration | CI test job green with the same committed golden | NO — Wave 0 |
| SC-2a | Sim/Commands cannot reference engine or View/Net | compile-time | any build/test compile fails on violation | asmdefs — Wave 0 |
| SC-2b | asmdef flags + assembly refs + BCL bans hold | unit (EditMode) | `-testFilter "ArchitectureTests"` | NO — Wave 0 |
| SC-2c | Every sim entity carries AuthorityId (default local) | unit (EditMode) | `-testFilter "SimEntityTests.Authority"` | NO — Wave 0 |
| SC-3a | CI runs import → test → export on push; red on failure | observable + sabotage | `gh run watch`; deliberate red-commit exercise (below) | workflow — Wave 0 |
| SC-3b | Personal license activates in CI (HARD criterion) | observable | test job log shows successful activation; job green | secrets + workflow — Wave 0 |
| SC-3c | Every-scene-loads gate fails on corrupt scene | unit (EditMode) + sabotage | `-testFilter "SceneSmokeTests"` | NO — Wave 0 |
| SC-4a | Engine pinned: ProjectVersion.txt = chosen 6000.3.x | static check | CI step: `grep -q "m_EditorVersion: 6000.3." ProjectSettings/ProjectVersion.txt` | NO — Wave 0 |
| SC-4b | Style guide + patterns docs committed | static check | `test -f docs/agent/CSHARP-STYLE.md -a -f docs/agent/UNITY-PATTERNS.md` | NO — Wave 0 |
| SC-5 | Owner architecture/CI sign-off | manual-only (justified: PROCESS.md gate — report + quiz ≥80%) | report.html + quiz per PROCESS.md | end of phase |
| WS-1 | Boot scene ticks on screen (tick counter visible) | integration (PlayMode) | `-testFilter "BootSceneTests"` + owner runs Linux build (manual observable) | NO — Wave 0 |
| WS-2 | Windows + Linux players export from CI | observable | `gh run download` artifacts `player-StandaloneLinux64` / `player-StandaloneWindows64` exist and are non-empty | workflow — Wave 0 |

**Sabotage-check discipline (CONTEXT law, applies to every row above):** each test lands only after a recorded break → red → revert → green cycle in implementation-notes.md. The CI-level sabotage is explicit: one deliberate failing-test commit pushed (on a branch or as a reverted master commit per the Pitfall-10 decision) to demonstrate the pipeline actually goes red — this simultaneously proves SC-3a and is itself the sabotage check for the CI gate.

### Sampling Rate

- **Per task commit:** EditMode suite (quick run command)
- **Per wave merge:** EditMode + PlayMode locally (full suite command)
- **Phase gate:** full CI green on GitHub (activation + both test modes + both exports + pin assert) → owner report + quiz ≥80% → architecture sign-off

### Wave 0 Gaps

Everything — the Unity project does not exist yet; this phase IS Wave 0 for the codebase:

- [ ] Unity project created at repo root (editor install + `-createProject` + URP by manifest) — the "framework install"
- [ ] 6 asmdefs (BZ.Sim, BZ.Commands, BZ.Net, BZ.View, BZ.Editor, BZ.Sim.Tests, BZ.PlayTests)
- [ ] `Assets/Tests/EditMode/SimWorldTests.cs` — covers SC-1a
- [ ] `Assets/Tests/EditMode/GoldenReplayTests.cs` + `TestData/goldens/*` — covers SC-1b/1c/1d
- [ ] `Assets/Tests/EditMode/ArchitectureTests.cs` — covers SC-2a/2b/2c
- [ ] `Assets/Tests/EditMode/SceneSmokeTests.cs` — covers SC-3c
- [ ] `Assets/Tests/PlayMode/BootSceneTests.cs` — covers WS-1
- [ ] `.github/workflows/ci.yml` + 3 secrets — covers SC-3a/3b, SC-4a, WS-2
- [ ] `docs/agent/CSHARP-STYLE.md`, `docs/agent/UNITY-PATTERNS.md` — covers SC-4b

## Security Domain

*(security_enforcement absent from config = enabled; scoped honestly — this is a local game foundation, not a web service)*

### Applicable ASVS Categories

| ASVS Category | Applies | Standard Control |
|---------------|---------|-----------------|
| V2 Authentication | no (no users/services in-game this phase) | — |
| V3 Session Management | no | — |
| V4 Access Control | no | — |
| V5 Input Validation | marginal | Command deserialization (goldens JSONL) is test-only input this phase; the command bus becomes the real validation surface in Phase 12 — authority field laid now is its foundation |
| V6 Cryptography | no (FNV-1a is non-crypto by design and documented as such) | — |
| Secrets management | **yes** | `.ulf` + Unity password live ONLY in GitHub Actions secrets; `.ulf` never committed (it is a credential — add `*.ulf` to .gitignore); set secrets via stdin redirect, not shell args; Actions masks secrets in logs |
| Supply chain | **yes** | Actions pinned to exact release tags (v4.3.1/v4.8.1/@v4); Unity packages first-party only; no third-party code without owner approval (standing rule); private repo |

### Known Threat Patterns for this stack

| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Credential leak via committed `.ulf` / password in workflow YAML | Information disclosure | Secrets-only storage; `*.ulf` gitignored; grep gate in review |
| Malicious/compromised action version | Tampering | Exact-version pins; only game-ci + actions/* first-party |
| Secrets exfiltration via PR-triggered workflows from forks | Information disclosure | Private repo, no forks; secrets not exposed to `pull_request` from forks by GitHub default |
| Test theater (AI writes tests that can't fail) | Repudiation (of quality) | Sabotage-check law: break → red → revert → green, recorded |

## Sources

### Primary (HIGH confidence — tool-verified this session)
- game.ci/docs/github/activation — Personal license flow: 3 secrets, in-Hub `.ulf` generation, Linux path `~/.local/share/unity3d/Unity/Unity_lic.ulf`, ".ulf may not have been created" warning (WebFetch)
- GitHub API — game-ci/unity-test-runner v4.3.1; unity-builder v5.0.0 (2026-05-07) + v4.8.x tags; unity-activate/request-activation-file staleness; FishNet 4.7.2R; Steamworks.NET 2025.163.0
- Docker Hub API — unityci/editor tags `ubuntu-6000.3.{17,18,19}f1-{base,linux-il2cpp,windows-mono}-3.2.2` all present (HTTP 200)
- endoflife.date/api/unity.json — 6000.3 LTS, latest 6000.3.19f1, EOL 2027-12-04
- unity.com/releases/editor/whats-new/6000.3.19f1 — changeset `7689f4515d75`
- Unity-Technologies/UnityCsReference (AssemblyDefinitionImporterInspector) + Cysharp/UniTask#716 — noEngineReferences semantics + CS0012 overload trap
- docs.unity3d.com com.unity.test-framework@1.3 reference-command-line — `-runTests`/`-testPlatform`/`-testResults`/`-testFilter` semantics (verbatim quotes fetched)
- docs.unity.com/en-us/hub (hub-cli / unity-cli-reference / use-unity-cli) — `--headless install --version --changeset --module` syntax + deprecation from Hub 3.18.0
- Local environment audit — git/gh/docker/node present+versions; gh authenticated outlast85; repo absent on GitHub; X11 confirmed; Hub/editor/.NET absent

### Secondary (MEDIUM)
- github/gitignore Unity.gitignore (INTEL finding 8 canonical)
- learn.microsoft.com System.Random remarks — cross-version instability
- Unity.Mathematics repo + UnityMathematics.NoDeps NuGet — engine-dependency surface of the package
- Community: `xvfb-run unityhub --headless install …` recipe; batchmode `-quit` interaction; PlayMode `-nographics` limitations

### Tertiary (LOW — flagged in Assumptions Log)
- CI minutes estimates; GitHub plan gating of branch protection; `-createProject` non-empty-dir behavior; exact `UniversalRenderPipelineAsset.Create` signature

### Canonical project refs consumed
- 01-CONTEXT.md (locked decisions) · STACK.md (stack law; two version-drift corrections noted) · UNITY-COMMUNITY-INTEL.md (findings 7, 8, 13 [partially stale — corrected], 14) · ARCHITECTURE.md (principles canon; Godot specifics superseded) · ROADMAP.md Phase 1 · PROCESS.md · config.json

## Metadata

**Confidence breakdown:**
- License flow + CI stack: HIGH — every version and flow step verified against live APIs/docs this session
- asmdef seam mechanics: HIGH — verified against Unity source + a real-world failure case
- Fixed-tick / RNG / hash / replay design: HIGH on pattern (industry-standard deterministic-sim practice + project canon), MEDIUM on two float-determinism edges (mitigated by quantization + same-arch CI)
- CLI edge behaviors (createProject non-empty dir, -quit rule, PlayMode nographics): MEDIUM — each has a zero-cost fallback documented
- Cost/plan facts (CI minutes, branch protection gating): MEDIUM — standard public facts, verify-with-one-command noted

**Research date:** 2026-07-11
**Valid until:** ~2026-08-10 for versions (Unity patches + game-ci move fast — re-probe at install time per Pitfall 7); patterns stable for the phase's life
