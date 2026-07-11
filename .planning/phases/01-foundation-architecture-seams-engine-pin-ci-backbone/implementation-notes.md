# Phase 1 — implementation notes

> Executors append here as they work: deviations (what + why), surprises, landmines, tuning changes. An undocumented deviation is a verification failure (PROCESS.md). If a plan ships with zero deviations, say so explicitly.

## 2026-07-11 — planning stage (orchestrator)

- Fable review corrections to the Opus draft: (1) AuthorityIds relocated BZ.Net → BZ.Commands — the Net placement violated the asmdef graph (Sim references only Commands) and would not compile; (2) waves re-serialized 01-07→6, 01-08→7 — two Unity batchmode runs cannot share one project (single editor-instance lock).
- Plan-checker verdict: VERIFICATION PASSED, 0 blockers, 7 warnings — all 7 applied same-day (SC-4 reconciliation note in 01-08; 01-05 stale prose; 01-07 PlayMode automated gate; RESEARCH open-questions resolution map; VALIDATION.md map populated + frontmatter finalized; this file seeded; scope-sanity = monitor-only).
- ACCEPTED HOUSE STYLE (checker W4): plans open with a one-paragraph "Phase Goal (Walking Skeleton)" before "Decisions Most Likely to Change". Substance of the PROCESS.md rule (volatile decisions surface before objective/tasks) is preserved; recorded here so no future reviewer re-flags it.
