---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 03
subsystem: infra
tags: [unity-license, ulf, github, gh-cli, ci-secrets, merge-gate, unity-personal]

# Dependency graph
requires:
  - phase: 01-foundation-architecture-seams-engine-pin-ci-backbone (plan 01)
    provides: Unity Hub 3.19.5 + editor 6000.3.19f1 installed; *.ulf gitignore guard
provides:
  - "Valid Unity Personal license on this machine: ~/.local/share/unity3d/Unity/Unity_lic.ulf (2,425 bytes, activated 2026-07-11 with the owner's Unity ID)"
  - "Live private GitHub repo outlast85/bz-successor with full history pushed (origin = HTTPS + gh credential helper)"
  - "All three CI secrets set and verified: UNITY_LICENSE (stdin-piped .ulf), UNITY_EMAIL, UNITY_PASSWORD"
  - "Merge-gate decision RECORDED: Option B — stop-the-line process law ($0): red tests/CI = no new work until green"
affects: [01-08 ci-backbone, 01-04 project-creation, all-ci-consumers]

# Tech tracking
tech-stack:
  added: [github-actions-secrets (gh CLI)]
  patterns: ["secrets via stdin pipe, never argv/copy-paste", "stop-the-line merge gate as process law (no branch protection)"]

key-files:
  created: [.planning/phases/01-foundation-architecture-seams-engine-pin-ci-backbone/01-03-SUMMARY.md]
  modified: [.planning/phases/01-foundation-architecture-seams-engine-pin-ci-backbone/implementation-notes.md]

key-decisions:
  - "Merge-gate = Option B (process stop-the-line law, $0) — owner's explicit choice 2026-07-12; reversible to A (Pro + ruleset) anytime"
  - "Remote is HTTPS + gh credential helper, not SSH — the only SSH key on the machine is a Dobidy-scoped deploy key; reversible"
  - "UNITY_PASSWORD provided by owner in-session (his call, offered the UI path); post-Phase-1 password rotation recommended"

patterns-established:
  - "License re-activation recipe: Hub re-sign-in → re-pipe .ulf into UNITY_LICENSE (recorded in implementation-notes.md)"

requirements-completed: [SC-3b, SC-3a]

# Metrics
duration: ~35min (incl. owner license activation + checkpoint round-trips)
completed: 2026-07-12
---

# Plan 01-03: Owner-Gated Setup Summary

**Unity Personal license activated and verified on disk, private repo outlast85/bz-successor live with all history pushed, all three CI secrets set, and the merge gate decided: Option B stop-the-line law.**

## Performance

- **Duration:** ~35 min wall (executor run + owner license clicks + secrets)
- **Started:** 2026-07-11T23:47Z (executor dispatch)
- **Completed:** 2026-07-12T00:10 local
- **Tasks:** 3/3 complete
- **Files modified:** 2 (planning docs only — no code)

## Accomplishments
- The single unavoidable owner checkpoint of Phase 1 is CLEARED: a real `.ulf` exists (2,425 bytes — verified `test -s` + size floor, not just "Hub shows a license")
- `outlast85/bz-successor` created PRIVATE, `master` == `origin/master`, no `.ulf`/secret anywhere in the tree (`git ls-files` audit clean)
- CI is fully armed for Plan 01-08: `gh secret list` shows UNITY_LICENSE, UNITY_EMAIL, UNITY_PASSWORD
- Merge-gate decision recorded where future sessions will obey it (implementation-notes.md + CLAUDE.md Locked Decisions)

## Task Commits

1. **Task 2 (repo + push + hygiene audit)** — `7c75124` (docs: run notes + HTTPS deviation; repo/push are remote-side actions)
2. **Tasks 1 & 3 closure (license verify, secrets, merge-gate record)** — committed with this SUMMARY (docs)

_Task 1's product is machine-global (`~/.local/share/unity3d/Unity/Unity_lic.ulf`) and deliberately uncommittable (`.gitignore` `*.ulf` guard, threat T-01-01)._

## Files Created/Modified
- `implementation-notes.md` — executor run notes, HTTPS deviation, closure entry with re-activation recipe and merge-gate record
- `01-03-SUMMARY.md` — this file

## Decisions Made
- **Merge-gate: Option B** — red tests/CI = stop the line; no new work until green. $0, honest for a solo flow where work lands on `master` (`branching_strategy: none`). Reversible to GitHub-enforced rulesets (Option A) via Pro + one `gh api` call.
- HTTPS remote kept (Dobidy-scoped deploy key can't push new repos; account-level SSH key can replace it later in one command).

## Deviations from Plan

**1. Remote protocol: HTTPS instead of SSH** — forced by the machine's only SSH key being Dobidy-scoped; documented in implementation-notes.md; reversible. No other deviations.

**2. UNITY_PASSWORD delivery + verification status** — plan preferred the owner pasting into the GitHub UI; owner explicitly chose to hand it to the orchestrator in-session instead (set via stdin pipe). ⚠ Owner then flagged he may have signed into Unity via **Google SSO** — the secret's value is therefore **UNVERIFIED** and 01-08 must confirm email+password login works at id.unity.com (and reset the secret if not) before its first CI run. Rotation recommended post-Phase-1 regardless.

**Total deviations:** 2 (both documented, neither affects code or scope)
**Impact on plan:** None on plans 01-04..01-07 (they use the local `.ulf`, not the password). 01-08 carries the UNITY_PASSWORD re-verification step above.

## Issues Encountered
- GitHub plan name not readable via API (token lacks `user` scope) — irrelevant under Option B, noted for any future Option A upgrade.
- Possible Google-SSO Unity account (see deviation 2) — resolution recipe recorded in implementation-notes.md.

## Next Phase Readiness
- Plan 01-04 (Unity project creation) is UNBLOCKED: editor 6000.3.19f1 + valid license both on this machine.
- Plan 01-08 (CI) is UNBLOCKED on the secrets side; remember the game-ci `unity-builder` v5.0.0 drift flag from 01-01's notes.
