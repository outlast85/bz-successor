# Walking Skeleton — BZ-Successor

**Phase:** 1
**Generated:** 2026-07-11

## Capability Proven End-to-End

> The smallest owner-visible capability that exercises the full stack.

The project owner runs a Linux player built by GitHub Actions CI, and sees a boot scene with a **live tick counter and state hash** on screen. That single build is the visible tip of a full vertical stack that is already green: Unity 6.3 LTS boots headless → a fixed-tick `SimWorld` runs a scripted command stream → an FNV-1a state hash matches a committed golden → Unity Test Framework tests pass locally **and** in CI → Windows + Linux players export as CI artifacts. No gameplay exists yet — this proves the *rails* every later phase rides on.

## Architectural Decisions

| Decision | Choice | Rationale |
|---|---|---|
| Engine | Unity **6.3 LTS**, pinned `6000.3.x` (latest patch at install time; `6000.3.19f1` verified current) in `ProjectSettings/ProjectVersion.txt` | Owner-locked (2026-07-11). LTS support → Dec 2027; bugfix-only churn a solo AI-driven production wants. |
| Project shape | **Empty** project at repo root + URP added via `Packages/manifest.json` + pipeline assets generated from code | Skips the `com.unity.template.urp` sample/tutorial bloat; keeps the code-first law intact from commit 1. |
| Architecture seams | Four production asmdefs — `BZ.Sim`, `BZ.Commands` (both `noEngineReferences: true`), `BZ.Net` (shell), `BZ.View` — plus `BZ.Editor` and two test asmdefs | `noEngineReferences` makes `using UnityEngine;` in Sim a **compile error** — the strongest possible seam. Implements ROADMAP `sim/`/`commands/`/`net/`/`view/`. |
| Authority model | `AuthorityId` field on **every** `SimEntity` from day 0 (default `Local = 0`); single-player is the 1-peer case | Netcode (Phase 2/12) becomes additive, never a rewrite. The `BZ.Net` shell locks the reference direction now. |
| Determinism substrate | Owned fixed-tick accumulator in `BZ.View.SimDriver` (the **only** wall-clock read); integer `Tick`; hand-rolled **PCG32** per-stream RNG; **FNV-1a 64** state hash over quantized floats | Unity physics is non-deterministic cross-machine (INTEL #7). Replays compare discrete logic state, never physics bits. Zero external deps inside Sim (avoids the CS0012 overload trap). |
| Golden format | `TestData/goldens/*.jsonl` (command stream) + `*.hashes.json` (checkpoint + final hashes), stored **outside** `Assets/` | Human/AI-diffable; no `.meta`/import cost. Regenerating a golden is a deliberate reviewed commit, never an auto-fix. |
| Config | Tiny committed `Assets/Config/sim-config.json` (seed + tick rate) read by Bootstrap | JSON keeps sim-relevant config engine-free and diffable (Open Q5). ScriptableObject revisited when real tuning data appears (Phase 3). |
| Testing / CI | Unity Test Framework (EditMode + PlayMode, bundled 1.7.x — assert not 2.0-exp) → **game-ci** GitHub Actions | Only supported headless path into Unity's player loop; free Linux CI. Personal license `.ulf` → `UNITY_LICENSE` secret is the phase gate. |
| CI action pins | `game-ci/unity-test-runner@v4.3.1`, `game-ci/unity-builder@v4.8.1`, `actions/{checkout,cache,upload-artifact}@v4` — exact tags | Mature v4 line (v5.0.0 exists — logged tripwire, not adopted). Exact pins = reproducibility + supply-chain hygiene. |
| Scripting backend | **Mono** for both Windows + Linux exports this phase | IL2CPP-for-Windows can't cross-compile from a Linux host; Mono keeps both exports on ubuntu runners. IL2CPP hardening is a later deliberate step. |
| Merge gate | Owner decision: default **process stop-the-line law** (CI red = stop, $0) over $4/mo GitHub Pro ruleset (private-repo branch protection is paid) | `branching_strategy: none` → work lands on master; honest for a solo dev. Pro ruleset stays a documented paid alternative. |
| Deployment target | GitHub Actions CI artifacts (Windows + Linux players), retention 7 days | No store/deploy this phase; the artifact the owner downloads and runs IS the "deployment". |
| Directory layout | Unity project at **repo root** (`Assets/`, `Packages/`, `ProjectSettings/`); `.planning/`, `CLAUDE.md`, `docs/`, `TestData/` sit outside `Assets/` | game-ci default `projectPath: .` just works; Unity only imports `Assets/`, so planning docs are inert to the editor. |

## Stack Touched in Phase 1

- [x] Project scaffold — Unity 6.3 LTS editor, empty project, URP-from-code, 6 asmdefs, build + lint (compile) + test runner (UTF)
- [x] Routing — N/A (no web routes); the analog is the single **Boot scene** → SimWorld tick loop
- [x] "Database" read AND write — the analog is the deterministic **SimWorld**: commands mutate entity state (write), `ComputeStateHash` reads it; golden replay proves both
- [x] UI — interactive element wired to the "API": the boot scene's **IMGUI tick-counter + live hash overlay** reading `SimWorld` state each frame
- [x] Deployment — Windows + Linux players export from CI as artifacts; documented local full-stack run: `Unity -batchmode -projectPath . -runTests` + local build via `BuildScript.BuildLinux`

## Out of Scope (Deferred to Later Slices)

> Explicit, so later phases do not re-litigate Phase 1's minimalism.

- **FishNet** package + client-side prediction hello-world → Phase 2 (the `BZ.Net` asmdef seam + `AuthorityId` field exist now; the package does not)
- **Steam / Steamworks.NET / FishySteamworks** anything, dev AppID → Phase 12
- **Sentry** crash reporting + GameAnalytics/PostHog analytics SDKs → later launch-shell phase (Phase 1 stays dependency-light)
- **IL2CPP** release hardening (Mono ships both players this phase)
- Any **gameplay**: no tank, no weapons, no economy, no art beyond a code-spawned greybox floor + camera + light
- Real **HUD tech** (TextMeshPro / uGUI) — the tick counter is throwaway IMGUI; the cockpit HUD is a Phase 3 decision
- **Branch-protection ruleset** enforcement (paid) unless the owner opts into GitHub Pro

## Subsequent Slice Plan

Each later phase adds one vertical slice on top of this skeleton **without altering its architectural decisions** (the seams, the fixed-tick loop, the authority field, the golden-replay harness, the CI backbone):

- **Phase 2:** Throwaway units-at-scale + FishNet/Steam-relay net-sync spike — the go/no-go engine verdict (drops the `BZ.Net` shell's first real content, disposable).
- **Phase 3:** One drivable hovertank + phosphor cockpit HUD; the fixed-tick loop from here proves TANK-06 (same trajectory at 30/60/144 fps).
- **Phase 4:** Combat, eject, hijack — first real exercise of the `AuthorityId` transfer seam (single-player).
- **Phase 5:** Terrain climb limits + LOS/occlusion primitive (the fog-of-war substrate).
- **Phase 6+:** Economy (exact-integer, golden-replayable), structures, army command, intel war, maps, AI commander — then Phase 12 flips authority to the server over Steam relay, safe because these seams held.
