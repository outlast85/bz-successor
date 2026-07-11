# Phase Ritual — process add-ons (owner-approved 2026-07-11)

These rules ADD to the GSD pipeline (research → plan → plan-check → execute → verify); they never replace it.
Roles: **Gal** = owner, feel instrument, final gate (non-coder). **Claude (Fable, orchestrator)** = planner + critical-path executor. **Opus/Sonnet agents** = volume work.

## Model Policy (owner directive 2026-07-11)

- **Planning is Fable's job.** PLAN.md files are authored (or fully rewritten and signed) by the orchestrator on Fable — never delegated wholesale to a cheaper model. Researcher agents (Opus) feed facts in; the Sonnet plan-checker still verifies independently (different eyes matter regardless of who wrote the plan).
- **Execution escalates to Fable where stakes justify it.** Escalation criteria — any of: (a) the code is inherited by everything after it (sim core, seams, replay harness), (b) correctness failures are silent or expensive (netcode/prediction, determinism, CI secrets), (c) it IS the product's soul (hover-feel controller, AI commander brain, 5v5 commander design). Phase-1 example: SimWorld + golden-replay harness = Fable; Unity install/CI YAML/repo plumbing/docs = Opus.
- **Everything else on the cheapest model that does it well.** Opus for substantial code/research volume, Sonnet for mechanical checking and light tasks. Smart usage, quality where needed — not luxury everywhere, not economy everywhere.

## Pre-implementation (before a phase's PLAN.md is approved)

1. **Blindspot pass** — before planning each phase, the orchestrator runs an explicit unknown-unknowns hunt: "What has nobody asked about this phase? What will surprise us mid-build?" Output: 3-7 blindspots, each either resolved into the plan or logged as a risk with a tripwire. (The GSD plan-checker verifies what's IN the plan; the blindspot pass hunts what's MISSING from the conversation.)
2. **Interview, one question at a time** — phase discussion happens as sequential single questions, never question dumps. Follow the thread of each answer before the next question.
3. **Throwaway sketches** — any phase with a visual/UI surface (cockpit HUD, satellite view, menus, map layouts) gets 1-3 disposable HTML mockups (/gsd:sketch) BEFORE planning; the chosen sketch is referenced in PLAN.md. Design pick ≠ ship approval.
4. **Reference source code** — every phase plan lists the reference implementations consulted (FishNet sample projects, Unity demos, shipped-game patterns, BZ98 Redux footage timestamps) and what was taken from each. Read code over docs when they disagree.
5. **PLAN.md leads with "Decisions most likely to change"** — the top section of every plan: each volatile decision, why it might change, and the cheap-to-reverse shape chosen for it. Volatile decisions get seams, not cement.

## During implementation

6. **implementation-notes.md** — every phase directory keeps one. Executors append as they work: deviations from plan (what + why), surprises, landmines discovered, tuning values changed from spec. Committed with the work. The verifier cross-checks these notes against PLAN.md — an undocumented deviation is a verification failure.

## Post-implementation (phase close gate)

7. **Phase report + quiz (merge-blocking)** — before a phase is accepted, the orchestrator produces an HTML report artifact containing:
   - (a) a plain-language explainer of what was built and why it matters to the game,
   - (b) what changed versus the plan (sourced from implementation-notes.md),
   - (c) a quiz Gal must pass: 5-8 multiple-choice questions with real distractors + 1 teach-back ("explain X in your own words").
   Pass bar: ≥80% on MCQ and an accepted teach-back. Fail → re-explain differently → retake with fresh questions. **No phase closes without a passed quiz.**
   The report HTML is saved to `.planning/phases/<N>/report.html` (repo copy) in addition to any published artifact.
8. **Feel gate** (already law, restated): phases that touch feel end with Gal's pre-written checklist, signed pass/fail on capped-performance settings — never judged on top-end hardware behavior alone.

## Standing rules

- Quiz questions are written cold: never bake the answer into the question; recognition-with-distractors format; literal mechanics over metaphors.
- Reports and quizzes are written for a smart non-coder — no jargon without a one-line translation.
- If a phase ships with zero deviations, implementation-notes.md says so explicitly ("no deviations") — silence is not evidence.
