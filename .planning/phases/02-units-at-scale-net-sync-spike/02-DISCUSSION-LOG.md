# Phase 2: Units-at-Scale & Net-Sync Spike - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-07-12
**Phase:** 02-units-at-scale-net-sync-spike
**Areas discussed:** Test hardware, Unit-count bar, What FAIL means, Net realism (all four — owner delegated all calls to the orchestrator)

---

## How this discussion ran

Four gray areas were presented to the owner (multiSelect). The owner responded: **"i have no idea, do what u recommend"** — a full delegation. The orchestrator selected the recommended option in every area, recorded rationale in CONTEXT.md (D-01..D-14), and presented the decisions back with explicit veto rights. No vetoes raised at time of writing.

## Test hardware

| Option | Description | Selected |
|--------|-------------|----------|
| Reinstall the RTX 3060 for measurement day | Real 3050-class-adjacent silicon; tightened pass bar (≤13ms avg on 3060) compensates the 3060>3050 gap | ✓ (recommended) |
| Capped-5090 proxy | Power/resolution caps — kept only as documented FALLBACK with a stricter ≤10ms bar and LOWER-CONFIDENCE verdict marking | fallback |
| Cloud 3050-class instance | Rejected — 3050-class cards are rare in clouds; adds cost + variance | |

**Notes:** Build on 5090, measure on 3060. 3060 reinstall = owner-action checkpoint at measurement day only (nothing blocks before that). Post-reinstall landmine: re-check gamevm PCI address.

## Unit-count bar

| Option | Description | Selected |
|--------|-------------|----------|
| 1,000 units (250 × 4 commanders) | Silica 3×-balloon lesson; buys future-mode margin cheap | ✓ (recommended) |
| 600 units | Conservative; risks re-running the spike later | |
| 400 units | Barely above M1's 2-economy case; defeats the phase purpose | |

**Notes:** Plus a ramp test (250/500/1000/1500) recording the actual ceiling; 1500 = stretch probe only. Prediction on exactly 2 player tanks; swarm is server-auth + interpolated.

## What FAIL means

| Option | Description | Selected |
|--------|-------------|----------|
| Technique ladder then envelope-cut | Burst jobs → raw BRG → Entities-for-swarm-only → cut the 3-4-commander cap; engine NEVER flips | ✓ (recommended) |
| Straight envelope-cut on first miss | Wastes the cheap technique rungs | |
| Re-open engine choice | Forbidden — Unity 6.3 FINAL (owner law) | |

**Notes:** Roadmap's literal "pivot to Unity 6 + Fishnet on FAIL" identified as dead text from the engine-switch rewrite; corrected in CONTEXT (D-07). Verdict vocabulary: PASS / PASS-WITH-TECHNIQUE / ENVELOPE-CUT. 2-economy failure = hard stop-and-rethink escalation.

## Net realism

| Option | Description | Selected |
|--------|-------------|----------|
| FishNet real + built-in lag simulator, NO Steam | Prediction+reconciliation real, ObserverManager/LOD real; 60ms±20ms jitter + 1% loss test condition | ✓ (recommended) |
| Full Steam SDR via FishySteamworks + AppID 480 | Rejected for the spike — transport adds latency not frame cost; Steam stays Phase 12 | |
| Loopback only, no lag | Too unreal — prediction cost under jitter is part of the question | |

**Notes:** Roadmap SC's "Steam-relay transport" wording corrected as documented roadmap-text fix (D-12), not a scope cut.

## Claude's Discretion

Perf methodology details (capture windows, warmup, camera path), URP quality settings at 1080p, scenario script shape, profiler tooling, pre-emptive Burst timing. Spike isolation mechanics (branch `spike/units-at-scale`, archive tag, never merged) also orchestrator-decided (D-14).

## Deferred Ideas

- Steam/SDR smoke test (FishySteamworks + AppID 480) → Phase 12
- Burst/ECS as default architecture → verdict-ladder rungs only
- Swarm gameplay behaviors (combat, real pathfinding) → Phases 3+
