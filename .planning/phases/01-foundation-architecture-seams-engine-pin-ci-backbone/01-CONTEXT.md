# Phase 1: Foundation — Architecture Seams, Engine Pin & CI Backbone - Context

**Gathered:** 2026-07-11
**Status:** Ready for planning
**Source:** Live owner session (engine decision + blindspot pass + standing approvals) — substitutes discuss-phase; all decisions below were made interactively with the owner on 2026-07-11.

<domain>
## Phase Boundary

Stand up the project's skeleton so every later phase builds on rails: Unity 6.3 LTS pinned and installed, the three multiplayer-ready seams (sim/command/authority) enforced at compile time, a fixed-tick headless-testable SimWorld, the test law running in CI on a private GitHub repo, and the executor-agent enablement pack (C# style guide + code-first patterns). No gameplay. Ends with a walking skeleton: boot → tick → tests green in CI → Windows/Linux builds export.
</domain>

<decisions>
## Implementation Decisions

### Engine & toolchain (LOCKED — owner call 2026-07-11)
- Unity **6.3 LTS**, pin the latest 6000.3.x patch available at install time (record in ProjectVersion.txt; STACK.md cites 6000.3.17f1 as of 2026-07-11)
- Toolchain install APPROVED by owner: Unity Hub + Unity 6.3 LTS Linux editor + Windows & Linux build-support modules + .NET SDK (~7-8GB total)
- **OWNER-ACTION checkpoint**: Unity ID (free) signup + Personal license activation in Unity Hub — plan as an explicit interactive checkpoint task (`autonomous: false`); walk the owner through it
- Owner's desktop session is X11 (Unity Linux requirement satisfied — verified)
- URP project template (retro-modern low-poly target; RTX-3050-class @60fps bar)

### Code-first law (LOCKED — condition of the Unity decision)
- Minimal scene-file surface: ONE boot scene maximum in Phase 1; everything else constructed from code
- Prefab-wiring-in-code patterns; no editor-only magic that agents can't reproduce
- **asmdef-enforced seams**: `Sim` (pure C# simulation, no UnityEngine dependency where feasible), `Commands` (the order/command bus — every actor human or AI issues commands through it), `Net` (empty shell now; authority is a first-class field from day 0), `View` (rendering/interpolation reads sim state, never mutates it). Compile-time boundary violations = build failure
- Single-player runs as the 1-peer case of the authoritative sim from day 0 (netcode later becomes additive, not a rewrite)

### Version control & repo (APPROVED by owner)
- Private GitHub repo **github.com/outlast85/bz-successor** — create, push existing commits, configure Actions secrets (tasks in this phase)
- Unity VCS hygiene per UNITY-COMMUNITY-INTEL finding 8: Asset Serialization = Force Text, Visible Meta Files, proper Unity .gitignore (Library/, Temp/, Logs/, UserSettings/ etc.)

### Test law (LOCKED — PROCESS.md + research)
- Unity Test Framework (EditMode + PlayMode), runnable headless via batchmode locally and in CI
- **game-ci** GitHub Actions: unity-test-runner + unity-builder; the Unity **Personal license CI activation** (activate once in local Hub → paste .ulf contents into `UNITY_LICENSE` secret + `UNITY_EMAIL`/`UNITY_PASSWORD`) is a **HARD success criterion** of this phase — old in-CI ALF activation is dead (INTEL finding 13 / STACK.md)
- Fixed-tick SimWorld: deterministic tick loop owned by us (never frame-coupled); seeded RNG service; no wall-clock/Time.* reads inside Sim
- **Seeded golden-replay harness at the logic level** (command stream + state hash per tick) — Unity physics is non-deterministic cross-machine (INTEL finding 7), so replays compare discrete sim state, never physics bits
- **Sabotage-check discipline**: a test only counts once it has been shown to FAIL when its behavior is broken (break → red → revert → green, noted in implementation-notes.md). Guards against AI test-theater
- Every-scene-loads CI smoke test (scene corruption guard) — trivial in Phase 1 (one scene) but the harness exists from day 0

### Executor enablement (deliverable)
- `docs/agent/CSHARP-STYLE.md` + `docs/agent/UNITY-PATTERNS.md` (or equivalent single reference): project C# conventions, code-first Unity patterns, asmdef graph map, forbidden APIs in Sim (UnityEngine.Time, Random without the seeded service, etc.) — written for AI executor agents
- PROCESS.md ritual applies: PLAN.md must LEAD with a "Decisions most likely to change" section; executors keep `implementation-notes.md`; phase closes with report + owner quiz (≥80%) — no feel gate for this phase (architecture sign-off gate instead)

### Explicitly OUT of this phase
- NO Steam/Steamworks integration (enters at Phase 12 netcode; dev AppID then)
- NO FishNet package yet (enters at Phase 2 spike) — but the `Net` asmdef seam + authority field exist now
- NO gameplay, no tank, no art beyond a greybox floor for the walking skeleton

### Claude's Discretion
- Exact folder layout, asmdef names/graph shape, CI workflow file structure, test naming conventions, tuning-file format (JSON vs ScriptableObject-from-code), boot-scene composition, choice of greybox content in the walking skeleton
</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Stack & versions (authoritative)
- `.planning/research/STACK.md` — Unity 6.3 LTS stack: versions, game-ci license flow, URP, testing stack, what NOT to use
- `.planning/research/UNITY-COMMUNITY-INTEL.md` — 14 verified findings; Phase-1-relevant: #7 (physics non-determinism → logic-level replays), #8 (VCS hygiene), #13 (game-ci/license mechanics), #14 (Library folder / upgrade discipline)

### Architecture principles
- `.planning/research/ARCHITECTURE.md` — sim/command/authority seams, single-player-as-1-peer, testability tiers. NOTE: written in the Godot era — its PRINCIPLES are canon, its engine specifics are superseded by STACK.md
- `.planning/ROADMAP.md` (Phase 1 section) — goal + success criteria
- `.planning/PROJECT.md` — constraints (code-first law, RTX-3050 bar, budget, legal)

### Process law
- `.planning/PROCESS.md` — phase ritual: decisions-most-likely-to-change section, implementation-notes.md, sabotage checks, report+quiz close gate
</canonical_refs>

<specifics>
## Specific Ideas

- Walking skeleton definition for this project: Unity boots headless → SimWorld runs N fixed ticks from a scripted command stream → state hash matches golden → UTF tests green locally AND in GitHub Actions → Windows + Linux players export from CI → owner can run the Linux build and see the greybox boot scene with a tick counter on screen
- Authority as a first-class field: every sim entity carries an authority/owner id from day 0 even though only one peer exists
- The seeded RNG service and the command bus are the two "determinism hygiene" primitives every later phase inherits
</specifics>

<deferred>
## Deferred Ideas

- FishNet package install + prediction hello-world → Phase 2 (Pipeline & Scale Spike)
- Steam/Steamworks anything → Phase 12
- Sentry crash reporting + analytics SDKs → later phase (launch shell); keep Phase 1 dependency-light
</deferred>

---

*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Context gathered: 2026-07-11 via live owner session*
