# Phase 2: Units-at-Scale & Net-Sync Spike - Context

**Gathered:** 2026-07-12
**Status:** Ready for planning
**Source:** Owner delegated all gray-area calls to the orchestrator ("do what you recommend"); decisions below were presented to the owner with veto rights. Two roadmap-text staleness issues corrected (see decisions D-08, D-09).

<domain>
## Phase Boundary

A THROWAWAY spike that answers one verdict-flipping question before deep gameplay investment: can Unity 6.3 + FishNet hold the worst-case authoritative unit count at 60fps on RTX-3050-class hardware? Deliverables: a disposable prototype (unit swarm under server-authoritative replication + prediction on player tanks only), an automated perf-budget test reporting frame time, a recorded PASS/FAIL/ENVELOPE-CUT verdict signed by the owner, and the archived spike. Nothing from the spike is carried into the gameplay codebase. MVP mode; no REQUIREMENTS.md feature IDs.

</domain>

<decisions>
## Implementation Decisions

### Test hardware (the verdict's credibility)
- **D-01:** The spike is BUILT and iterated on the dev 5090 (agents need speed), but the **verdict is measured on the owner's RTX 3060** — physically reinstalled before the measurement step. The 3060 is the closest real 3050-class-adjacent card on hand; real silicon beats any 5090-capping proxy for a go/no-go.
- **D-02:** Because a 3060 is ~20-30% faster than a 3050, the pass bar is tightened to compensate: **PASS requires ≤13.0 ms average frame time (and ≤16.0 ms p95) on the 3060 at 1080p** — this projects to ~16.7ms (60fps) on true 3050-class hardware with margin.
- **D-03:** The 3060 reinstall is an OWNER-ACTION checkpoint task (`autonomous: false`) scheduled at the measurement plan — the spike gets fully built first, nothing blocks on hardware until measurement day. Executor must remind: after reinstall, re-check the gamevm VM's GPU PCI address (known landmine — the 5090's PCI slot can shift; see owner's prior 3060-removal notes). FALLBACK if the owner declines the reinstall: capped-5090 proxy (power-limited + fixed 1080p) with the bar tightened further to ≤10ms avg, and the verdict recorded as LOWER-CONFIDENCE.

### Unit-count bar (the 4-economy worst case, made concrete)
- **D-04:** The spike bar is **1,000 authoritative sim units total** (4 commanders × 250) simulated server-side at 60 ticks/sec, replicated with interest management/LOD, rendered instanced. Rationale: Silica postmortem (INTEL finding) — real counts balloon ~3× past design counts; Milestone 1 ships 2 economies but the classic 3-4 commander mode is roadmap-committed, so buy the margin now while it's cheap.
- **D-05:** Beyond pass/fail, the spike RECORDS THE ACTUAL CEILING: a ramp test (250 → 500 → 1000 → 1500) reporting frame time at each rung. The 1500 rung is a stretch probe, not part of the verdict.
- **D-06:** Prediction runs on exactly **2 player-tank proxies** (the 1v1 case); the swarm is server-authoritative + snapshot-interpolated. NEVER predict mass units (locked from Phase 1 / Silica lesson).

### What FAIL means (verdict-flip clause, corrected)
- **D-07:** The engine NEVER flips — Unity 6.3 is FINAL (owner law). The roadmap's literal "on FAIL pivot to Unity 6 + Fishnet" clause is dead text from the engine-switch rewrite (we are already Unity + FishNet).
- **D-08:** On missing the bar, escalate through the pre-agreed technique ladder IN ORDER, re-measuring at each rung: (1) baseline plain-C# sim + `RenderMeshInstanced`; (2) Burst-compiled jobs for the sim hot loop (C# Job System, NOT full ECS); (3) raw BatchRendererGroup with custom culling/LOD; (4) targeted Entities Graphics for the swarm ONLY (last resort). Each rung that gets used is recorded in the verdict.
- **D-09:** If rung 4 still misses 1,000 units: the verdict is **ENVELOPE-CUT** — record the achievable cap (e.g., 600) and the roadmap consequence is descoping the future 3-4 commander mode's per-commander caps, NOT touching the engine and NOT touching Milestone 1 (1v1 = 2 economies must fit inside whatever passes; if even the 2-economy envelope fails, that is a hard STOP-AND-RETHINK escalation to the owner).
- **D-10:** Verdict vocabulary the owner signs: **PASS** (rung 1-2, full 1,000) / **PASS-WITH-TECHNIQUE** (rung 3-4 named, full 1,000) / **ENVELOPE-CUT** (cap recorded) — written to a VERDICT.md in the phase dir, closed via vision-sync per PROCESS.md §7.

### Net realism (what the spike's netcode includes)
- **D-11:** FishNet is REAL in the spike: server-authoritative swarm replication with ObserverManager + Level-of-Detail, client-side prediction+reconciliation on the 2 player tanks, running as host+client (the 1v1 topology). Lag realism via **FishNet's built-in latency/jitter/packet-loss simulator** (e.g., 60ms ±20ms jitter, 1% loss as the test condition).
- **D-12:** **NO Steam / SDR / FishySteamworks in the spike** — Steam stays deferred to Phase 12 (Phase 1 decision upheld). The roadmap SC's "Steam-relay transport" wording is corrected: transport choice adds latency, not client frame-time cost, so it cannot change this verdict; the spike measures sim + replication + render cost. Recorded as a documented roadmap-text correction, not a scope cut.
- **D-13:** FishNet version: pin the latest "R" (LTS) release ≥4.7.x at plan time (researcher verifies current, STACK.md cites v4.7.x) — the spike doubles as the project's first real FishNet compatibility check against Unity 6000.3.19f1.

### Spike isolation (throwaway discipline)
- **D-14:** The spike lives on branch `spike/units-at-scale` off master, never merged. At phase close: tag `spike-units-at-scale-archive`, copy VERDICT.md + a LEARNINGS section into `.planning/phases/02-.../`, delete the branch. Master's golden replay + suite stay untouched throughout. CI does not run on spike branches (workflow triggers on master only) — perf tests run locally by design; CI minutes stay free.

### Claude's Discretion
- Perf measurement methodology details (avg/p95/1%-low capture windows, scripted camera path, warmup ticks), URP quality settings for the run (project defaults at 1080p), scenario script shape (spawn waves + movement orders through the CommandBus), profiler tooling, and whether rung-2 Burst is worth pre-empting during initial build if rung-1 obviously struggles.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Stack & versions (authoritative)
- `.planning/research/STACK.md` — FishNet (Free, "R" release, prediction/LOD), Steamworks deferral, GPU Resident Drawer / `RenderMeshInstanced` / BRG rendering ladder, URP, what NOT to use (no full DOTS by default, no Rigidbody-authoritative tanks)
- `.planning/research/UNITY-COMMUNITY-INTEL.md` — findings #4 (NEVER predict mass units — player tanks only; Silica unit-count balloon), FishNet PredictionRigidbody rules, BRG-needs-own-culling, SRP-Batcher-mandatory

### Architecture (canon principles)
- `.planning/research/ARCHITECTURE.md` — sim/command/authority seams, single-player-as-1-peer (principles canon; engine specifics superseded by STACK.md)
- `.planning/ROADMAP.md` (Phase 2 section) — goal + success criteria, WITH the two text corrections recorded in D-07/D-12
- `.planning/PROJECT.md` — RTX-3050 bar, budget constraints, code-first law

### Phase 1 inheritance (the spike builds ON these, must not break them)
- `docs/agent/CSHARP-STYLE.md` + `docs/agent/UNITY-PATTERNS.md` — executor law: asmdef seams, forbidden-in-Sim list, fixed-tick rules, .meta discipline
- `.planning/phases/01-foundation-architecture-seams-engine-pin-ci-backbone/01-VERIFICATION.md` — what exists and is proven (SimWorld/CommandBus/goldens/CI)
- `TestData/goldens/` — SACRED, byte-identical throughout the spike (spike branch must not regenerate)

### Process law
- `.planning/PROCESS.md` — blindspot pass before PLAN.md, implementation-notes.md, sabotage-checked tests, §7 vision-sync close (reworded 2026-07-12: NOT a quiz/teach-back)

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `BZ.Sim` (Pcg32, StateHash, SimWorld fixed-tick, SimEntity+AuthorityId) + `BZ.Commands` (CommandBus, Spawn/Move) — the spike's unit swarm SHOULD run through these primitives where practical (that's part of what's being load-tested), extended on the spike branch only
- `SimDriver` accumulator pattern (sole wall-clock read) — reuse the pattern for the spike's driver
- `BuildScript` — extend on-branch for the spike scene if a player-build measurement is needed
- `Assets/Tests/EditMode` harness + batchmode invocation recipes (implementation-notes has exact commands)

### Established Patterns
- asmdef graph with noEngineReferences on Sim/Commands — spike code must respect it (ArchitectureTests will scream otherwise)
- Landmine: custom asmdefs do NOT inherit package auto-references — FishNet references must be added explicitly to consuming asmdefs
- Landmine: standalone players don't bundle loose Assets/Config JSON; truncated scenes open empty-valid
- Editor batchmode: ONE Unity instance at a time; parse test-result XML, never trust exit codes

### Integration Points
- FishNet package lands in `Packages/manifest.json` ON THE SPIKE BRANCH ONLY (master stays FishNet-free until a gameplay phase deliberately adopts it)
- The `BZ.Net` asmdef exists as an empty seam — the spike may populate it on-branch as a dry run of the real integration shape

</code_context>

<specifics>
## Specific Ideas

- The ramp test (250/500/1000/1500) should output a small table the owner can read at a glance — frame-time avg/p95 per rung, PASS bar line marked
- Measurement day is an owner event: 3060 reinstalled, the spike runs on his screen, he sees the numbers live, signs the verdict via vision-sync
- The spike is also the pipeline rehearsal: agents building Unity+FishNet code at speed against CI-guarded master is itself part of what Phase 2 de-risks (per STATE.md blocker note)

</specifics>

<deferred>
## Deferred Ideas

- Steam/SDR transport smoke test (FishySteamworks + AppID 480) → Phase 12 with the rest of Steamworks
- Burst/ECS as DEFAULT architecture → only enters as verdict-ladder rungs; never pre-emptively adopted on master
- Any gameplay behaviors for the swarm (combat, pathfinding beyond simple move orders) → Phases 3+

</deferred>

---

*Phase: 02-units-at-scale-net-sync-spike*
*Context gathered: 2026-07-12 (owner delegated; veto rights on D-01..D-14)*
