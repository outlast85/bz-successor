---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 08
subsystem: infra
tags: [ci, github-actions, game-ci, unity-test-runner, unity-builder, license-activation, merge-gate]

# Dependency graph
requires:
  - phase: 01 (plans 01-07)
    provides: repo protection, Unity toolchain + license, project + asmdefs, sim substrate, golden replay, walking skeleton with BuildScript
provides:
  - "GitHub Actions CI (.github/workflows/ci.yml): test job (EditMode+PlayMode) → gated build job (StandaloneLinux64 + StandaloneWindows64), Unity Personal .ulf activation from secrets, per-target Library cache, 7-day artifacts"
  - "Proven merge gate: a failing test blocks the build/export jobs (demonstrated live via deliberate red-commit + revert)"
  - "Green CI on master producing downloadable Linux + Windows player artifacts"
affects: [all-future-phases, every-pr, phase-verification]

# Tech tracking
tech-stack:
  added: [github-actions, "game-ci/unity-test-runner@v4.3.1", "game-ci/unity-builder@v4.8.1"]
  patterns: ["inline runner disk-cleanup before Unity image pull (no third-party action)", "test job gates build job via needs:", "doc-only commits skipped via paths-ignore"]

key-files:
  created: [.github/workflows/ci.yml]
  modified: [Assets/Scripts/Editor/BuildScript.cs]

key-decisions:
  - "Pinned unity-builder@v4.8.1 not v5.0.0 (v5 is a Cloud-Runner/Orchestrator refactor + Node20→24 we don't use); tripwire: bump when CI warns on Node 20 deprecation"
  - "Runner disk-cleanup is inline shell in BOTH jobs (not a third-party action) — the linux-il2cpp/windows-mono images (~10GB+) overflow the stock ~14GB-free ubuntu-latest runner"
  - "Merge gate = Option B (process stop-the-line), enforced by CI test→build gating; no paid branch protection"

patterns-established:
  - "CI license: Personal .ulf via UNITY_LICENSE + UNITY_EMAIL + UNITY_PASSWORD secrets (all three needed — Unity 6 activation logs in for an access token even with the .ulf)"

requirements-completed: [SC-3a, SC-3b, SC-3c, SC-4a, WS-1, WS-2]

# Metrics
duration: multi-session (authored overnight; landed 2026-07-12 after owner credential fix)
completed: 2026-07-12
---

# Plan 01-08: CI Backbone Summary

**GitHub Actions CI is live and green on master — EditMode+PlayMode tests gate Linux+Windows player exports, all on the Unity Personal license from secrets — and the merge gate was proven live: a deliberate failing test turned CI red and blocked the build, and reverting restored green.**

## Performance

- **Duration:** authored overnight 2026-07-11; landed 2026-07-12 after the owner cleared the Unity credential gate
- **Completed:** 2026-07-12
- **Tasks:** 3/3 (CI authored → green → sabotage-proven)

## Accomplishments
- `.github/workflows/ci.yml`: test (EditMode+PlayMode) → build (StandaloneLinux64 + StandaloneWindows64), pinned actions, Personal `.ulf` activation from secrets, per-target `Library` cache, 7-day artifacts, `paths-ignore` for docs.
- CI fully green on master, producing downloadable Linux + Windows player artifacts.
- **Merge gate proven live**, not asserted (the three-run trail below).

## Task Commits
1. **BuildScript `-customBuildPath` honored** — `5990887` (without it the CI player artifact uploads empty)
2. **ci.yml authored** — `8a840e3`
3. **Runner disk-cleanup, build job then both jobs** — `a96e509`, `db44d51` (Unity editor images overflow the stock runner → docker exit 125)
4. **Sabotage proof** — `3201078` (DELIBERATE RED) → `71f9484` (revert)

## CI Proof Trail (run IDs on outlast85/bz-successor)
- `29177284226` — **success**: first all-green (EditMode, PlayMode, Linux, Windows)
- `29177754333` — **failure**: deliberate red test → EditMode failed, **build/export jobs SKIPPED** (gate blocked bad code)
- `29177912179` — **success**: after revert, all four jobs green again

## Decisions Made
- Pinned `unity-builder@v4.8.1` over v5.0.0 (v5 = Cloud-Runner refactor irrelevant here; tripwire on Node 20 deprecation warning).
- Disk cleanup is inline shell in both jobs (respects the project's no-third-party-code rule) rather than a marketplace free-disk-space action.

## Deviations from Plan
1. **Unity credential gate (owner-resolved):** first CI run failed with HTTP 401 at Unity login — the stored password was from a Google-SSO account. Owner set a real Unity password; secret updated; activation then succeeded. (Unity 6 CI needs a working email+password even with the `.ulf` — the optimistic "`.ulf` alone" assumption was wrong.)
2. **Runner disk exhaustion:** not anticipated in the plan — the Unity editor Docker images overflow the stock ubuntu-latest runner. Fixed with an inline cleanup step in both jobs. Intermittent at first (a job could pass by luck), now deterministic.
3. **Plan authored by the executor agent; landed by the orchestrator** after the executor hit the `workflow`-scope auth gate (owner granted the scope via device flow).

## Issues Encountered
- All resolved (credentials, disk). No open blockers for this plan.

## Owner Verification (optional — not blocking)
- Download the Linux player artifact from run `29177912179` (Actions → the green run → Artifacts → `player-StandaloneLinux64`) and run it: expect the greybox floor GREY (magenta-floor gap fixed in `5349c7a`) with the live tick+hash overlay. The owner already ran the equivalent local build; this is confirmation only.

## Next
Phase verification (gsd-verifier) → phase complete → PROCESS.md close ritual (HTML report + owner quiz ≥80% + teach-back). No feel gate this phase — nothing feel-touching shipped.
