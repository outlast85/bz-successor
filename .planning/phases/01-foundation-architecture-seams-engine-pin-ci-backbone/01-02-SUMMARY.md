---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 02
subsystem: docs
tags: [csharp, unity, asmdef, determinism, code-first, executor-enablement, conventions]

# Dependency graph
requires:
  - phase: none
    provides: wave-1 plan with no dependencies (runs in parallel with Plan 01 toolchain install)
provides:
  - docs/agent/CSHARP-STYLE.md — project C# conventions + the forbidden-in-BZ.Sim API table
  - docs/agent/UNITY-PATTERNS.md — 7-asmdef seam graph, minimal-scene rule, fixed-tick rule, .meta atomic-pair discipline, ProjectVersion pin, sabotage-checked test Definition-of-Done
  - CLAUDE.md hand-maintained reference pointing executors at both docs before writing C#
affects: [all later phases writing C#, Plan 04 project-creation (implements the asmdef graph), Plan 06 ArchitectureTests (mirrors the forbidden-API list)]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Forbidden-in-Sim API contract documented and keyed to the Plan 06 source-scan test (two copies of one contract, cross-referenced both ways)"
    - "asmdef seam graph transcribed as the contract Plan 04 implements"
    - "Spec-first / sabotage-checked (break→red→revert→green) test Definition-of-Done written as executor law"

key-files:
  created:
    - docs/agent/CSHARP-STYLE.md
    - docs/agent/UNITY-PATTERNS.md
  modified:
    - CLAUDE.md

key-decisions:
  - "Kept the two-file split (CSHARP-STYLE.md + UNITY-PATTERNS.md) — the plan's default cheap-to-reverse shape; merging is a trivial concat if a single reference reads better later"
  - "Placed the CLAUDE.md link as boot-order item 7 in the hand-maintained 'Read This First' section (below GSD:profile-end), so generate-claude-md never clobbers it"
  - "Documented the RESEARCH-canonical asmdef names (BZ.Sim etc.) now as the contract Plan 04 implements, with an explicit tripwire to update this doc in the same commit if the real layout deviates"

patterns-established:
  - "Forbidden-in-Sim table + Plan 06 ArchitectureTests kept in sync as a single contract in two places (threat T-02-01 mitigation)"
  - "No AI agent/model proper names in any shipped doc string (threat T-02-02 mitigation; owner rule)"
  - "Deterministic-math discipline: integer/fixed-point state, quantize floats at hash time (1/1024), no transcendentals in hashed paths"

requirements-completed: [SC-4b]

# Metrics
duration: 7min
completed: 2026-07-11
---

# Phase 1 Plan 02: Executor-Enablement Docs Summary

**Two AI-executor rails docs — a C# style guide with the forbidden-in-`BZ.Sim` API table keyed to the Plan 06 source-scan, and a code-first Unity patterns reference (7-asmdef seam graph, `.meta` atomic-pair discipline, sabotage-checked test DoD) — both linked from CLAUDE.md.**

## Performance

- **Duration:** 7 min
- **Started:** 2026-07-11T17:07:42Z
- **Completed:** 2026-07-11T17:14:05Z
- **Tasks:** 2
- **Files modified:** 3 (2 created, 1 modified)

## Accomplishments
- `docs/agent/CSHARP-STYLE.md` (67 lines): base C# conventions, an 11-row FORBIDDEN-in-`BZ.Sim` table with per-token reasons and a "blocked by `noEngineReferences`?" column that distinguishes CS0246-blocked `UnityEngine.*` tokens from the plain-BCL tokens the compiler compiles silently, deterministic-math rules, and the no-agent-names rule. States plainly that the Plan 06 `ArchitectureTests` source-scan is the enforcement of record for the BCL tokens.
- `docs/agent/UNITY-PATTERNS.md` (74 lines): the full 7-asmdef reference graph with `noEngineReferences: true` + `autoReferenced: false` on `BZ.Sim`/`BZ.Commands` and the CS0012 dependency trap; minimal-scene rule; fixed-tick rule ("the only wall-clock read in the codebase is `BZ.View.SimDriver`"); `.meta` atomic-pair discipline; ProjectVersion pin discipline; and a "Definition of Done" codifying the break→red→revert→green sabotage cycle and the human feel gate.
- CLAUDE.md updated with a hand-maintained boot-order line (item 7) making both docs required reading before any C#.

## Task Commits

Each task was committed atomically (via `gsd-sdk query commit`, project law):

1. **Task 1: Write docs/agent/CSHARP-STYLE.md** - `7e15882` (docs)
2. **Task 2: Write docs/agent/UNITY-PATTERNS.md + reference both from CLAUDE.md** - `65ed1e8` (docs)

**Plan metadata:** this commit (docs: complete plan) — SUMMARY.md + implementation-notes.md.

## Files Created/Modified
- `docs/agent/CSHARP-STYLE.md` - C# conventions + forbidden-in-`BZ.Sim` API table + deterministic-math rules, for AI executor agents
- `docs/agent/UNITY-PATTERNS.md` - asmdef seam graph, minimal-scene/fixed-tick/`.meta` rules, engine-pin discipline, sabotage-checked test DoD
- `CLAUDE.md` - added boot-order item 7 pointing executors at both docs (hand-maintained region, below all GSD markers)

## Decisions Made
- Kept the two-file split (the plan's default); content is the asset, file boundary is cheap to reverse.
- CLAUDE.md link placed below `GSD:profile-end` in "Read This First" so the generated blocks never overwrite it.
- Documented the RESEARCH-canonical asmdef names now as the contract Plan 04 implements, plus a tripwire to keep this doc in step with the real layout.

## Deviations from Plan

None - plan executed exactly as written.

Note on scope: the plan frontmatter `requirements: [SC-4b]` is a **phase success criterion** (tracked in ROADMAP.md / VALIDATION.md), not a REQUIREMENTS.md feature ID (those are TANK-/CBT-/ECON-/…). There is nothing to mark in REQUIREMENTS.md, so it was left unmodified; `requirements-completed: [SC-4b]` is recorded in this summary's frontmatter per template instruction. STATE.md and ROADMAP.md were intentionally left to the orchestrator (worktree mode).

## Issues Encountered
None.

## User Setup Required
None - no external service configuration required.

## Next Phase Readiness
- SC-4b satisfied: both `docs/agent/*` files exist, are non-trivial (67 / 74 lines), and are referenced from CLAUDE.md. A fresh executor agent can reproduce the seam graph, the forbidden-in-Sim list, and the determinism rules from the docs alone.
- Live tripwires for later plans: (1) Plan 04 must implement the asmdef graph exactly, or update UNITY-PATTERNS.md in the same commit; (2) Plan 06's `ArchitectureTests` `banned[]` array must mirror the CSHARP-STYLE.md forbidden table.

## Self-Check: PASSED

- Created files verified present: `docs/agent/CSHARP-STYLE.md`, `docs/agent/UNITY-PATTERNS.md`, and the `docs/agent/` reference in `CLAUDE.md`.
- Commits verified in git history: `7e15882` (Task 1), `65ed1e8` (Task 2).

---
*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Completed: 2026-07-11*
