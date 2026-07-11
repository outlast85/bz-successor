# Phase 1 — implementation notes

> Executors append here as they work: deviations (what + why), surprises, landmines, tuning changes. An undocumented deviation is a verification failure (PROCESS.md). If a plan ships with zero deviations, say so explicitly.

## 2026-07-11 — planning stage (orchestrator)

- Fable review corrections to the Opus draft: (1) AuthorityIds relocated BZ.Net → BZ.Commands — the Net placement violated the asmdef graph (Sim references only Commands) and would not compile; (2) waves re-serialized 01-07→6, 01-08→7 — two Unity batchmode runs cannot share one project (single editor-instance lock).
- Plan-checker verdict: VERIFICATION PASSED, 0 blockers, 7 warnings — all 7 applied same-day (SC-4 reconciliation note in 01-08; 01-05 stale prose; 01-07 PlayMode automated gate; RESEARCH open-questions resolution map; VALIDATION.md map populated + frontmatter finalized; this file seeded; scope-sanity = monitor-only).
- ACCEPTED HOUSE STYLE (checker W4): plans open with a one-paragraph "Phase Goal (Walking Skeleton)" before "Decisions Most Likely to Change". Substance of the PROCESS.md rule (volatile decisions surface before objective/tasks) is preserved; recorded here so no future reviewer re-flags it.

## 2026-07-11 — Plan 01-02 execution (executor-enablement docs)

- **No deviations from plan.** Both docs written and CLAUDE.md linked exactly as the plan's tasks specified. Two-file split kept (the plan's default cheap-to-reverse shape).
- Wrote `docs/agent/CSHARP-STYLE.md` (67 lines) and `docs/agent/UNITY-PATTERNS.md` (74 lines); both well over the 40-line floor.
- CLAUDE.md reference added as boot-order item 7 in the hand-maintained "Read This First" section (line ~275, below `GSD:profile-end` at line 256) — NOT inside any `GSD:*-start/end` block, so `generate-claude-md` will not clobber it.
- Forbidden-in-Sim table and the Plan 06 `ArchitectureTests` source-scan are cross-referenced BOTH ways (mitigation for threat T-02-01, list-drift): the doc names the test as enforcement of record; the test's `banned[]` array must mirror the doc's table.
- Agent-name hygiene (threat T-02-02): both shipped docs scanned clean for AI agent/model proper names; docs refer only to "AI executor agents" generically.
- **REQUIREMENTS.md not touched:** plan frontmatter `requirements: [SC-4b]` is a *phase success criterion* (lives in ROADMAP.md / VALIDATION.md), not a REQUIREMENTS.md feature ID (those are TANK-/CBT-/ECON-/…). Nothing to mark; `requirements mark-complete` would be a no-op. STATE.md and ROADMAP.md left to the orchestrator (worktree mode).
- Commits (worktree branch): `7e15882` (Task 1 CSHARP-STYLE.md), `65ed1e8` (Task 2 UNITY-PATTERNS.md + CLAUDE.md). Committed via `gsd-sdk query commit` per project law.
