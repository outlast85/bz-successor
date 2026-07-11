---
phase: 1
slug: 01-foundation-architecture-seams-engine-pin-ci-backbone
status: final
nyquist_compliant: true
wave_0_complete: false
created: 2026-07-11
---

# Phase 1 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.
> Derived from 01-RESEARCH.md ## Validation Architecture. Wave 0 for this phase IS the Unity project itself — the test infrastructure below comes into existence during this phase, so early tasks validate via CLI observables until UTF is runnable.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | Unity Test Framework (EditMode + PlayMode), C#; headless batchmode |
| **Config file** | none — Wave 0 installs (Unity project + test asmdefs created this phase) |
| **Quick run command** | `unity-editor -batchmode -projectPath . -runTests -testPlatform EditMode` (exact binary path per install; wrapped in `scripts/test-quick.sh` once created) |
| **Full suite command** | EditMode + PlayMode batchmode runs + golden-replay check (wrapped in `scripts/test-all.sh` once created) |
| **Estimated runtime** | ~60-180 seconds locally once warm (first import much longer) |

---

## Sampling Rate

- **After every task commit:** Run the quick EditMode suite (once it exists; before that, the task's own CLI observable from the Per-Task map)
- **After every plan wave:** Full suite (EditMode + PlayMode + golden replay)
- **Before `/gsd:verify-work`:** Full suite green LOCALLY and in GitHub Actions (CI green is a hard Phase-1 criterion, not a nicety)
- **Max feedback latency:** ~180 seconds local; CI round-trip minutes-scale (do not block local iteration on CI)

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 01-01 T1-T3 | 01-01 | 1 | SC-4a groundwork, WS-2 | T-01-01/SC | .ulf gitignored pre-creation | static + CLI | grep .gitignore; unityhub --headless editors --installed | Pending | Planned |
| 01-02 T1-T2 | 01-02 | 1 | SC-4b | T-02-01/02 | no agent names; list synced to ArchitectureTests | static | test -f docs/agent/*; greps | Pending | Planned |
| 01-03 T1-T3 | 01-03 | 2 | SC-3b groundwork | T-03-01/02/03 | secrets via stdin; .ulf never committed | observable + owner | test -s ~/.local/share/unity3d/Unity/Unity_lic.ulf; gh secret list | Pending | Planned |
| 01-04 T1-T2 | 01-04 | 3 | SC-4a, SC-2a | T-04-01/02/SC | seam sabotage compile-fail | compile + static | greps on ProjectVersion/EditorSettings/asmdefs; headless open exit 0 | Pending | Planned |
| 01-05 T1-T3 | 01-05 | 4 | SC-1a, SC-2c | T-05-01/02/03 | TDD + sabotage every test | unit (EditMode) | batchmode -runTests EditMode -testFilter per task | Pending | Planned |
| 01-06 T1-T3 | 01-06 | 5 | SC-1b/1c/1d, SC-2b | T-06-01/02/03 | golden never auto-rewritten | unit (EditMode) | batchmode -runTests GoldenReplayTests / ArchitectureTests | Pending | Planned |
| 01-07 T1-T3 | 01-07 | 6 | WS-1, SC-3c | T-07-01/02/03 | View reads-never-writes; scene guard | PlayMode + EditMode + build | batchmode PlayMode BootSceneTests; SceneSmokeTests; BuildLinux artifact | Pending | Planned |
| 01-08 T1-T3 | 01-08 | 7 | SC-3a/3b/3c, SC-4a, WS-1/2 | T-08-01..04/SC | pinned actions; masked secrets; red-commit proof | CI observable + owner | gh run watch; red→green URLs; gh run download artifact | Pending | Planned |

Key validation anchors the planner must map tasks to (from RESEARCH Validation Architecture):

1. **Engine pinned & boots headless**: `ProjectSettings/ProjectVersion.txt` contains the pinned 6000.3.x; `unity-editor -batchmode -quit -projectPath .` exits 0
2. **Seams enforced at compile time**: `Sim.asmdef` has `noEngineReferences: true`; a deliberate `using UnityEngine;` in Sim fails compilation (sabotage check); source-scan architecture test rejects BCL nondeterminism (`System.DateTime.Now`, un-seeded `System.Random`) inside Sim
3. **Fixed-tick SimWorld deterministic**: seeded golden-replay test — scripted command stream × N ticks → FNV-1a state hash equals committed golden; run twice with same seed → identical hash; different seed → different hash (sabotage check)
4. **Tests green locally headless**: EditMode + PlayMode batchmode invocations exit 0 with passing results XML
5. **CI green on GitHub Actions**: unity-test-runner (pinned v4.x) + unity-builder jobs pass on push; `UNITY_LICENSE`/`UNITY_EMAIL`/`UNITY_PASSWORD` secrets configured (owner-action checkpoint precedes this — `autonomous: false`)
6. **Walking skeleton observable**: CI artifacts contain Windows + Linux player builds; owner runs the Linux build and sees the boot scene with a live tick counter
7. **Every-scene-loads smoke test** passes (single boot scene in this phase)
8. **Executor enablement docs exist**: C# style guide + Unity code-first patterns files present and referenced from CLAUDE.md

Security validation (threat surface = CI secrets): `.ulf` license contents live ONLY in GitHub Actions secrets, never committed; `.gitignore` covers `*.ulf`; no secret echoed in workflow logs.

---
*Derived: 2026-07-11 from 01-RESEARCH.md*
