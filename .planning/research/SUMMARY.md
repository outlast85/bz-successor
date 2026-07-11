# Project Research Summary

**Project:** BZ-Successor (working title — real name chosen before Steam page phase)
**Domain:** Free-to-play 3D multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 spiritual successor), built solo via AI-orchestrated development for Steam (Windows + Linux)
**Researched:** 2026-07-11
**Confidence:** MEDIUM-HIGH

## Executive Summary

This is a niche-but-real genre — the FPS/RTS hybrid — with a documented graveyard (Natural Selection 2, Nuclear Dawn, Silica, Executive Assault 2, and the abandoned fan project Bionite: Origins) and one recurring cause of death: forcing a single scarce human into a dedicated, blame-absorbing commander role with no onboarding and no fallback. The community has diagnosed its own genre's failure in one line — *"FPS players don't want to think. And RTS players don't want to die."* This project's own design already answers that structurally: captains use BZ-style quick-menus instead of micromanaging, a drone view lets solo/1v1 players toggle between fighting and commanding at their own pace, and (for the eventual 5v5 flagship) an AI commander can always fill an empty seat. Research confirms this is the right bet and the single biggest reason this successor could succeed where predecessors didn't — but only if these mitigations are built as load-bearing infrastructure, not late polish. On the technical side, this is a server-authoritative multiplayer game built by a solo, AI-orchestrated team, which points decisively to **Godot 4.7** (MIT-licensed, fully text-based scenes an AI agent can read and diff, headless CI, a mature-enough addon ecosystem) over Unity (genre precedent but licensing risk and merge-hostile scene files) or Unreal (binary assets make AI-only development a non-starter).

The recommended approach is architectural discipline before feature work: build the entire game from day one as a server-authoritative simulation where single-player is simply the one-peer case — never "single-player now, multiplayer later" — enforced through three seams (sim/view separation, input-to-command indirection, authority as a first-class field) that turn netcode into a late, additive bolt-on instead of a rewrite. Every actor — human tank captain, human drone/top-down commander, AI commander, mission script — becomes a uniform command source feeding one command bus, which is the project's single biggest reuse lever: the same tested substrate serves solo skirmish, 1v1, and (later) 5v5. This aligns tightly with PROJECT.md's own Milestone 1 decision (prove the core loop with skirmish-vs-AI and 1v1 PvP before building 5v5, the mini-campaign, or F2P monetization), and this summary's phase suggestions are scoped to that milestone — while flagging exactly which Milestone-1 components (quick-command menus, the overhead RTS control layer, the AI commander) must be built with an eye toward Milestone 2 reuse so they don't need to be rebuilt later.

Two risks dominate, and a third threads through the whole workflow. First, a technical unknown unique to the engine choice: no FPS/RTS hybrid or large-scale 3D multiplayer shooter has shipped on Godot yet, so holding 10 players and hundreds of authoritative units at the 60fps/GTX-1060-class bar is unproven — mitigated by an early, disposable net-sync spike before deep gameplay investment, with a documented Unity 6 + Fishnet fallback if it fails. Second, a market/design risk: this is a small, passionate, genuinely unfilled niche, not a mass market, and F2P multiplayer's cold-start dynamic kills even funded, published games (Silica, published by Bohemia Interactive, went from a 1,421-concurrent launch peak to roughly 15-28 concurrent by mid-2026) — mitigated by making solo play genuinely fun at population zero, bot-backfilling every mode, and refusing to fragment the launch population across playlists. Third, an AI-workflow-specific risk: LLM-generated tests can be false-positive theater (asserting whatever the code currently outputs rather than what the spec requires) and Godot's AI-editable text scenes can silently corrupt under hand-editing — both must be closed out in the Foundation phase's definition of done, not treated as an afterthought.

## Key Findings

### Recommended Stack

**Godot 4.7** (GDScript-first, C# reserved for proven hot loops) is the clear engine choice. The decisive criterion is AI-agent legibility: Godot stores scenes, resources, and scripts as clean, diffable text, while Unreal's binary `.uasset` format is something "an AI agent with filesystem access literally cannot read," and Unity's YAML scenes are text but GUID-heavy and merge-hostile. Godot also uniquely satisfies every other hard constraint at once — MIT license (zero fees/royalties, ideal for F2P), first-class Linux development, headless CI test mode, and a complete, currently-maintained toolchain for this exact project. The one honest risk, repeated throughout the research, is that no FPS/RTS hybrid or large-scale 3D multiplayer shooter has *shipped* on Godot yet; the netcode and Steam ecosystem is proven piece-by-piece but not proven at this project's exact scale (10 players + hundreds of units), which is why an early spike is the top roadmap priority (see below).

**Core technologies:**
- **Godot Engine 4.7** (pin exact `4.7.x`, released 2026-06-18): game engine/editor/renderer — text-native = AI-legible diffs, MIT = zero F2P licensing risk, first-class Linux dev, headless CI.
- **GDScript (primary) + C# (hot-path escape hatch)**: most AI-legible language for Godot patterns; escalate only proven bottlenecks (unit AI batch, pathfinding) to C#, don't rewrite wholesale.
- **Netfox v1.35.3**: the proven Godot addon for server-authoritative client-prediction, reconciliation, and interpolation — assemble-it, not turnkey, but battle-tested on shipping Steam titles.
- **GodotSteam 4.20** (Codeberg — the GitHub repo was archived 2026-06-30; dedicated Godot 4.7 build, Steamworks SDK 1.64): full Steamworks coverage — Inventory (skins), Microtransactions, Networking Sockets (Steam Datagram Relay) — at $0 infra, satisfying the "no server fleet at launch" budget constraint.
- **gdUnit4 / GUT + barichello/godot-ci**: headless CI test/export pipeline on GitHub Actions (import → test → net-sim → export).
- **Supporting:** Blender 4.5 LTS → glTF asset pipeline; Sentry Godot SDK 1.6.0 for crash reporting; GameAnalytics/PostHog (free tiers) for analytics.

**Explicitly avoid:** Unreal Engine (binary assets defeat AI-driven dev); deterministic lockstep as the primary netcode model (Godot physics is not cross-platform deterministic, and this ships Windows + Linux); `CharacterBody3D` per unit for armies (collapses at ~50 moving bodies — use `MultiMesh`); Netfox's public `noray` relay in production (explicitly "not recommended for shipping" — use Steam SDR instead); any non-cosmetic monetization (PROJECT.md forbids pay-to-win permanently).

### Expected Features

The genre's single defining insight governs prioritization: *"FPS players don't want to think. And RTS players don't want to die."* Every failed hybrid forced one player to be both; this project's role-split (captains drive-and-shoot via quick-menus, one commander runs the RTS layer; solo/1v1 use a diegetic drone view instead) is the structural answer, and protecting it is the top design priority.

**Must have (table stakes) — two tiers:**
- *F2P Steam platform layer:* server-authoritative netcode, lobbies + party invites, matchmaking with bot backfill, cosmetic-only account progression, controller support + full rebinds + accessibility baseline (colorblind palettes for the green-phosphor HUD, subtitles for barks), anti-cheat posture (server authority + VAC minimum), an interactive tutorial, cross-play Windows + Linux, reconnect/host-migration grace.
- *Battlezone-genre-faithfulness layer:* floaty hover feel with terrain-hugging, cockpit-first HUD (dashboard, green phosphor, radar, rear mirror, lead reticle), weapon variety with distinct personalities, recycler→base-build chain, the scrap+pilots two-resource economy ("worth preserving exactly"), numbered quick-command menus usable while driving, constant voice barks, eject/on-foot/snipe/hijack, retro-modern art with legally-original lore, solo Instant Action vs AI, and a mini-campaign that doubles as the tutorial.

**Should have (differentiators):** the 5v5 human-commander mode (flagship — no shipping game has this exact structure at this scale, and it is simultaneously the project's biggest moat and biggest risk); the diegetic drone view (fixes BZ98's "two places at once" flaw); a modern-warfare tech sandbox (combat/recon drones, jamming/EW, guided munitions, satellite scans); smart AI units and a skirmish AI commander; retro-modern hybrid art direction.

**Defer (v2+, deliberate anti-features):** pay-to-win, energy timers, gacha/loot boxes, and pay-for-convenience are *never* built (they "poison an F2P strategy game permanently"); deathmatch, co-op-vs-AI multiplayer, the full 15-25 mission campaign, mod tools/Workshop, ranked/SBMM, and cosmetic battle pass are all sequenced after core validation. Per PROJECT.md's explicit Milestone 1 decision, **5v5, the mini-campaign, and F2P/skins monetization are deferred past Milestone 1**, which ships only skirmish-vs-AI and 1v1 PvP (including drone view).

### Architecture Approach

The governing decision is to build the whole game as a server-authoritative simulation from day zero, with single-player as the `n=1` peer case rather than a separate code path retrofitted for multiplayer later. This is enforced through three seams established before any netcode exists: sim/view separation (all authoritative state lives in a headless, render-free simulation; the scene tree only reads and interpolates it), input-to-command indirection (every action becomes a serializable command queued and applied on a fixed tick — never a direct state mutation), and authority as a first-class field on every entity (always "local" in single-player, flipped to "server" for the retrofit). The reuse multiplier this produces is that every actor — human tank, human drone/commander, AI commander, campaign script — is just a command source feeding one bus, so solo skirmish and multiplayer share the entire tested substrate.

**Major components:**
1. **Sim Core (SimWorld)** — authoritative, headless, fixed-60Hz game state (hover movement, weapons/damage, pilot/hijack, economy, build/deploy, unit AI, squad orders); never references view or net; must run under `godot --headless` end to end.
2. **Command Bus** — the sole mutation path; a serializable, queued command vocabulary that is simultaneously the wire protocol, the replay format, the AI's output, and the anti-cheat validation surface.
3. **Net Layer** — a decorator over the sim, inert in single-player: authority resolution, client prediction/reconciliation (own tank only, via Netfox), interest-managed snapshot sync (which is simultaneously fog-of-war and the strongest available anti-cheat), and transport (ENet for dev/LAN, Steam Datagram Relay for shipping).
4. **View Layer** — client-only, read-only, interpolated: cockpit/HUD, drone/commander UI, audio/barks/camera; never writes gameplay state.
5. **Modes & Meta Services** — match rules (skirmish, 1v1, campaign, later 5v5) and out-of-match services (lobbies, Steam inventory, anti-cheat) kept on a separate lifecycle so a match can start in a headless test with zero Steam/lobby dependency.

The tank itself must be a **custom kinematic hover controller** (hand-integrated velocity/attitude over raycasts), not a `RigidBody3D` — BZ's signature float is a tuned transfer function, not emergent solver behavior, and prediction/reconciliation needs cheap, reproducible re-simulation that a third-party physics solver can't guarantee. Netcode is server-authoritative replication with client-side prediction for the tank and interpolation for everything else — explicitly **not** deterministic lockstep, because Godot's physics is not cross-platform deterministic and this game ships both Windows and Linux.

### Critical Pitfalls

1. **The Commander-Scarcity Trap** — every prior FPS/RTS hybrid with a dedicated, non-combat commander role (NS2, Nuclear Dawn, Silica) died from the same structural problem: the role is scarce, carries the whole team's outcome, plays a different game from everyone else, and absorbs all the blame, so players avoid it and matches stall. Avoid it by shipping AI-commander backfill *with* 5v5 (not after), keeping captains on quick-menus rather than a mini-RTS so the human commander is a force-multiplier not a single point of failure, and building/teaching the AI commander now (Milestone 1's skirmish AI) explicitly scoped to double as the Milestone 2 bot-commander fallback.
2. **Building solo-first and retrofitting multiplayer later** — the documented #1 killer of MP-later projects; bolting authoritative multiplayer onto a single-player architecture is "as hard as rewriting it all from scratch" because state ends up welded into scene nodes and input handlers. Avoid it by deciding the network model in the Foundation phase, before any gameplay feature, and building host-as-server from day one.
3. **F2P cold-start death spiral** — an indie (or even funded/published) multiplayer PvP game launches, can't fill matchmaking, and the shrinking population makes matchmaking worse in a self-reinforcing collapse; Silica (Bohemia Interactive, 88k wishlists) went from 1,421 concurrent at launch to ~15-28 by mid-2026. Avoid it by making solo play genuinely fun at population=1 (the retention floor), bot-backfilling every mode, and not fragmenting the tiny launch population across playlists (v1 ships only 1v1 + 5v5, no deathmatch).
4. **Hover feel that feels bad** — framerate-coupled physics (the tank handles differently at different framerates, and provably differently on the dev 5090 vs. the GTX-1060-class reference target), terrain-normal jitter, and spring/PID oscillation are all easy, subtle, hard-to-unfix ways to lose the signature feel. Avoid it with fixed-timestep simulation always, properly damped spring-dampers, smoothed terrain normals, and — critically — feel-gating exclusively on reference-class hardware, never the dev machine.
5. **AI-orchestration integrity risks: test theater and scene corruption** — LLM-generated tests have a documented failure mode of asserting whatever the code currently outputs rather than what the spec requires, producing false-positive green checkmarks that manufacture confidence at the exact gate meant to catch regressions; separately, Godot's AI-editable `.tscn`/`.tres` text scenes are not meant to be hand-edited and silently corrupt (UID drift, unopenable files) under exactly the kind of direct text editing an AI agent performs. Avoid both by making spec-first/mutation-checked test authoring and a headless "every scene loads" CI gate part of the Foundation phase's definition of done, and by never letting green tests substitute for the human feel gate.

## Implications for Roadmap

PROJECT.md's Milestone 1 decision is explicit: **the basic game is skirmish vs AI + 1v1 PvP first; 5v5, the mini-campaign, and F2P/skins are later milestones.** The phase suggestions below are scoped to Milestone 1 and sequenced to match architecture research's dependency-ordered build plan, adjusted at one point (see Phase Ordering Rationale) to match this milestone decision. Each phase should ship a playable build, green automated tests, and a signed human feel-gate per PROJECT.md's process requirement.

### Phase 1: Foundation — Sim/Command Architecture, Engine Pin & CI Backbone
**Rationale:** The architecture's governing decision (server-authoritative simulation from day zero, single-player = one peer) must be established before any gameplay feature exists, or multiplayer becomes a rewrite later — the documented #1 killer of MP-later projects. This is also the only cheap moment to bake in the AI-workflow safety net (spec-first test philosophy, scene-corruption CI gate); retrofitting discipline after code exists is far harder than starting with it.
**Delivers:** Godot 4.7 pinned (`.godot-version` + submodules for Netfox, GodotSteam, gdUnit4, Sentry); a headless, fixed-tick SimWorld + command bus + seeded RNG skeleton running a scripted command stream under `godot --headless` with a golden-replay harness green; GitHub Actions CI (import → test → export); a headless "every scene loads" gate; the spec-first/mutation-checked test philosophy documented as part of the definition-of-done.
**Uses:** Godot 4.7, gdUnit4/GUT, barichello/godot-ci, gdenv/`.godot-version` pinning.
**Implements:** the `sim/` / `net/` / `view/` / `commands/` folder boundaries, the command bus, the authority field.
**Avoids:** MP-retrofit-as-rewrite; AI-codegen test theater; Godot scene corruption under AI editing.

### Phase 2: Net-Sync & Units-at-Scale Spike (throwaway, de-risking)
**Rationale:** This is the single highest-value early task identified across the research: the one verdict-flipping risk is whether Godot can hold 10 players and hundreds of authoritative units at 60fps on GTX-1060-class hardware, and no FPS/RTS hybrid or large-scale 3D multiplayer shooter has shipped on Godot to prove it. Resolve this before investing months of gameplay work on an engine that might not hold the ceiling the project ultimately needs (5v5, Milestone 2).
**Delivers:** a disposable prototype — a `MultiMesh`-rendered unit swarm + Netfox prediction + Steam relay transport + an automated perf-budget test — producing a clear pass/fail verdict on reference hardware.
**Uses:** `MultiMesh`, Netfox, GodotSteam / `SteamMultiplayerPeer`.
**Avoids:** the single verdict-flipping technical risk; pre-empts the "tuned on the dev machine" trap by forcing GTX-1060-class perf measurement immediately.
**If it fails:** the documented fallback is Unity 6 + Fishnet — a real pivot decision to make early, not late.

### Phase 3: Hovertank Feel & Cockpit HUD (feel pillar #1)
**Rationale:** "Everything roots in the hovertank" — this is the entry ticket; get it wrong and nothing else matters, per both the community's own stated priorities and PROJECT.md's non-negotiable pillar ordering. It must be built as a custom kinematic controller from the start, since later prediction/reconciliation depends on cheap, reproducible movement code that a `RigidBody3D` solver can't guarantee.
**Delivers:** one drivable hovertank with floaty momentum/drift/terrain-hug/nose-pitch via a custom kinematic integrator over raycasts, fixed-timestep physics, a cockpit dashboard + green-phosphor HUD (with colorblind palettes) + radar + rear mirror + lead reticle, and rendering split cleanly from simulation.
**Addresses:** hovertank feel, cockpit-first HUD (Battlezone-genre table stakes).
**Implements:** fixed-tick sim / interpolated render split; custom kinematic hover controller.
**Avoids:** framerate-coupled physics, terrain jitter, spring oscillation, and the "tuned on the 5090" trap — the feel gate must be signed on GTX-1060-class hardware and confirmed identical at 30/60/144/240fps.

### Phase 4: Combat, Eject & Hijack (feel pillar #3)
**Rationale:** Depends on the tank existing (Phase 3). This is BZ's uniquely-BZ signature moment (snipe a pilot, steal his tank), and it doubles as an early, low-stakes proof of the authority-transfer model — hijack literally reassigns entity ownership, exercising the authority field built in Phase 1 while still single-player.
**Delivers:** weapons with distinct personalities (cannon/AT, minigun, mortar, rockets, one novelty weapon), projectile/damage simulation, eject-to-fragile-on-foot pilot with sniper rifle, and snipe-and-hijack.
**Addresses:** weapon variety, eject/on-foot/snipe/hijack.
**Avoids:** reinforces the Phase-1 authority seam by exercising it early, before netcode exists to hide problems in it.

### Phase 5: Economy & Base-Building (feel pillar #2)
**Rationale:** "The RTS half — without base-building it's just a shooter." Depends on the tank (Phase 3) for the recycler-deploy interaction. The two-resource economy is deliberately an exact-integer system, chosen because it is ideal golden-replay fodder — reinforcing the testability architecture from Phase 1.
**Delivers:** recycler → geyser deploy → factory/turrets/scavengers/tugs build chain; the scrap (harvested salvage) + pilots (finite crew, every unit costs one) economy.
**Addresses:** recycler/base-build chain, scrap+pilots economy — flagged as "worth preserving exactly."
**Avoids:** reinforces golden-replay testability, since integer economy state is exactly reproducible across replays.

### Phase 6: Units, Squad AI & Quick-Command Menus
**Rationale:** This is the single highest-leverage shared component identified across both the feature and architecture research. The quick-command menu (Follow/Attack/Defend/Hunt/Repair/Recycle) is authored once here and reused verbatim as the future 5v5 captain interface; the overhead-control tech built here becomes the drone view (Phase 8) and, later, the 5v5 top-down commander seat (Milestone 2). Build both with their future second use in mind even though only drone view ships in Milestone 1.
**Delivers:** buildable units, squad grouping, individual unit tactical AI (flank/retreat/contact call-outs), a quick-command menu UI usable while driving, and voice barks.
**Addresses:** quick-command menus, voice barks, smart AI units.
**Implements:** the hierarchical command chain (strategy → squad order → unit tactics).
**Avoids:** sets up the Commander-Scarcity Trap's key mitigation (captains-use-quick-menus, not a mini-RTS) architecturally, ahead of Milestone 2.

### Phase 7: Skirmish AI Commander & Instant Action — Milestone 1 solo deliverable
**Rationale:** PROJECT.md's explicit first Milestone-1 target. The AI commander is just another command source (no special code path), which is exactly why it must be built now to double as the future 5v5 bot-commander fallback — pitfalls research is explicit that this enabling tech "must be built earlier in the Solo/Skirmish AI phase and explicitly scoped to double as MP backfill." This phase produces the game's retention floor: fully fun at population=1.
**Delivers:** a competent skirmish AI commander (build order, expansion, army composition, attack timing) driving the full sim through the same command vocabulary as a human; solo Instant Action playable start-to-finish against it.
**Addresses:** skirmish AI commander, solo Instant Action (PROJECT.md Milestone 1).
**Implements:** the uniform-command-source principle; the strategic (top) layer of the command hierarchy.
**Avoids:** F2P cold-start risk (solo is the retention floor); lays groundwork against the Commander-Scarcity Trap for Milestone 2.

### Phase 8: Netcode Retrofit, Drone View & 1v1 PvP — Milestone 1 multiplayer deliverable
**Rationale:** PROJECT.md's second explicit Milestone-1 target, and architecture research's single named top risk ("the historical project-killer") — but fully de-risked *if* Phases 1-7 held the three seams with discipline, and the scale question already answered by the Phase 2 spike. This phase is the real integration: flip authority to the server, activate prediction, ship the transport. Drone view reuses the overhead-control tech from Phase 6, and the interest-management system doubles as its "killable/jammable" mechanic.
**Delivers:** server-authoritative simulation (host-as-server), Netfox client prediction/reconciliation on the player's own tank, interest-managed unit sync (simultaneously fog-of-war and anti-cheat), ENet transport for dev/LAN plus Steam Datagram Relay for shipping, a diegetic drone view (1v1 + solo) implemented as a dynamic visibility grant/revoke, and a fully playable 1v1 PvP mode.
**Uses:** Netfox `RollbackSynchronizer`/`StateSynchronizer`, `SteamMultiplayerPeer`/Steam SDR.
**Implements:** interest management as fog-of-war and anti-cheat in one system; server-authoritative replication (explicitly not lockstep).
**Addresses:** drone view, server-authoritative netcode, anti-cheat posture, 1v1 PvP (PROJECT.md Milestone 1).
**Avoids:** the MP-retrofit risk (mitigated by discipline in Phases 1-7); deterministic lockstep (rejected outright — Godot physics isn't cross-platform deterministic and this ships Windows + Linux).

**Beyond Milestone 1** (already covered by this research; reusable without re-running research when the roadmap reaches these milestones): the mini-campaign (integration/onboarding capstone, built once drive/fight/snipe/build/command all exist); the 5v5 commander mode (built on the quick-command-menu and overhead-control-layer foundations from Phases 6 and 8); Steam Inventory/skins/microtransactions and the wider F2P shell (ship only after the game is fun, per PROJECT.md); ranked/SBMM, cosmetic battle pass, deathmatch, co-op-vs-AI multiplayer, and mod tools (v1.x/v2+).

### Phase Ordering Rationale

- **Feel-first, network-last.** The two non-negotiable feel pillars (tank, then commander-in-cockpit/economy) are sequenced before any networking feature, because the human feel-gate must validate them on a single, simple target before multiplayer complexity layers on top.
- **Netcode is safe late only because the seams are enforced early.** Multiplayer code (transport, prediction, interest management) is deliberately the last Milestone-1 phase — but this is only safe because Phases 1-7 enforce the sim/command/authority seams from day one. This ordering is safe *because of* that discipline, not despite skipping it.
- **Shared components are built once, for two audiences.** Quick-command menus (Phase 6) and the overhead RTS control layer (Phases 6 and 8) are each authored once and deliberately built to serve Milestone 2's 5v5 mode later, even though 5v5 itself is out of scope now — this avoids a rebuild when Milestone 2 starts.
- **The milestone boundary reorders the architecture research's own suggested sequence.** The architecture research's opinionated build order placed the mini-campaign before netcode activation (its content exercises every system as an integration test); PROJECT.md's Milestone 1 decision instead sequences netcode/1v1 immediately after the solo AI-commander loop and defers the mini-campaign to Milestone 2. This reordering is safe because the mini-campaign is not a technical prerequisite for netcode — it's additional single-player content exercising already-built systems, not a dependency of the retrofit.
- **De-risk the biggest unknown early, not late.** The net-sync scale spike (Phase 2) runs before deep gameplay investment specifically so a possible engine pivot (to Unity + Fishnet) would be cheap, not catastrophic.

### Research Flags

Needs deeper research during planning (`/gsd:plan-phase --research-phase <N>`):
- **Phase 2 (Net-Sync & Scale Spike):** explicitly unproven territory — no FPS/RTS hybrid or large-scale 3D multiplayer shooter has shipped on Godot at this scale.
- **Phase 7 (Skirmish AI Commander):** flagged as "the hardest thing to do well" and genuinely open-ended strategic AI design; a modest scripted/utility layer is likely sufficient for v1, but the scoping decision benefits from a focused research pass.
- **Phase 8 (Netcode Retrofit, Drone View & 1v1):** architecture research's single top-named risk; this is where the Phase 2 spike's findings get applied for real, and where Netfox's assemble-it-yourself prediction/reconciliation needs validation against the actual game's entities.

Standard patterns (well-documented, skip research-phase):
- **Phase 1 (Foundation):** Godot's headless/CI/scene-architecture primitives are HIGH-confidence, well-documented.
- **Phase 4 (Combat, Eject & Hijack):** standard FPS combat/on-foot patterns; the hijack-as-authority-transfer wrinkle is a design decision, not a research gap.
- **Phase 5 (Economy & Base-Building):** standard resource/base-building simulation patterns.

Discretionary (patterns exist, but success depends on iteration, not research):
- **Phase 3 (Hovertank Feel):** spring-damper and fixed-timestep patterns are well-documented, but feel-tuning itself is iterative craft that research cannot resolve — budget playtest cycles, not research time.
- **Phase 6 (Units, Squad AI & Quick-Command Menus):** hierarchical squad-AI patterns are standard RTS practice, but tuning "smart, not clunky" (Silica's cautionary tale) is real design work.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | Engine, addon, and testing recommendations verified against live 2026 sources (Godot 4.7, GodotSteam 4.20, Netfox v1.35.3, gdUnit4, Sentry). The one MEDIUM caveat, explicitly flagged by the source research itself, is netcode "turnkey-ness" and genre-precedent risk — no FPS/RTS hybrid or large-scale 3D multiplayer shooter has shipped on Godot yet. |
| Features | MEDIUM-HIGH | Genre feature set and failure patterns are HIGH confidence (extensive post-mortem and community-thread sourcing); F2P Steam table stakes are HIGH (official Steamworks docs). Differentiator viability and the size of live community demand are MEDIUM — the audience is real and vocal but low-volume (a headline "where is the new Battlezone" thread drew ~7 replies over 6 months). |
| Architecture | MEDIUM-HIGH | Godot/Netfox/Steam primitives and the physics-determinism caveats are HIGH confidence (official docs, direct engine-source discussions). Per-game unit/bandwidth budgets are extrapolated from adjacent genres (RTS bandwidth devlogs, Source-engine lag compensation) at MEDIUM confidence. The specific stage-by-stage build order is the researcher's opinionated synthesis of established patterns, not a verified sequence from a shipped analog at this exact scope. |
| Pitfalls | HIGH | Backed by post-mortems, live Steam player-count data, genre history across multiple shipped/failed titles, and current gamedev consensus; monetization, anti-cheat, and trademark claims verified against 2025-2026 sources (Steamworks docs, review-bombing case studies, Rebellion's active IP history). |

**Overall confidence:** MEDIUM-HIGH — the research is unusually well-sourced and internally consistent across all four documents (the same pitfalls, patterns, and shipped-game precedents recur independently across STACK.md, FEATURES.md, ARCHITECTURE.md, and PITFALLS.md). The honestly-acknowledged core uncertainties are empirical (can Godot actually hold the target scale) and market-sized (is the niche big enough to sustain a live population) — both are named explicitly rather than glossed over, and both have concrete, budgeted de-risking plans (the Phase 2 spike; bot-backfill + solo-viable design + no-playlist-fragmentation).

### Gaps to Address

- **Godot at 10-players-×-hundreds-of-units scale is unproven.** No shipped precedent exists. Addressed by Phase 2's spike; if it fails, the documented fallback is Unity 6 + Fishnet — treat this as a real go/no-go decision point in the roadmap, not a formality.
- **The 5v5 flagship's exact structure (one commander + four quick-menu captains) has no successful prior art at this scale.** It's deferred to Milestone 2, but its foundational tech (uniform command source, overhead RTS control layer, quick-command menus) is built in Milestone 1 specifically so it doesn't need to be rebuilt later — the roadmap should treat Phases 6 and 8 as dual-purpose and resist any temptation to build them narrowly for Milestone 1 alone.
- **Community demand signal is real but thin.** Low-volume Steam discussion threads confirm genuine, unfilled demand, not a guarantee of scale. The F2P + 1v1-and-solo-fully-playable + bot-backfill strategy is the explicit hedge, not a substitute for eventual marketing/Next-Fest validation (a Milestone-1-adjacent, not Milestone-1-blocking, concern).
- **A sequencing tension between the architecture research's own build order and PROJECT.md's milestone decision.** Architecture research placed the mini-campaign (its stage 6) before netcode activation (its stage 7); this summary resolves it in favor of PROJECT.md's explicit Milestone 1 decision (netcode/1v1 immediately after the solo AI-commander loop, mini-campaign deferred to Milestone 2) — see Phase Ordering Rationale. Flag this resolution to the roadmapper explicitly so it isn't silently re-introduced.
- **The modern-tech sandbox's Milestone 1 scope is unresolved.** Drone view (Milestone 1) functionally depends on EW/jamming to be "killable/jammable" per the feature dependency graph, but the wider modern-tech sandbox (guided munitions, satellite scans) isn't milestone-tagged in PROJECT.md. The roadmap/requirements phase should explicitly decide how much of this ships alongside drone view in Phase 8 versus later.

## Sources

### Primary (HIGH confidence)
- Godot 4.7 stable release — https://godotengine.org/releases/4.7/
- Godot MultiplayerSynchronizer / interest management — https://docs.godotengine.org/en/stable/classes/class_multiplayersynchronizer.html
- GodotSteam 4.20 (Codeberg, Godot 4.7 build) — https://codeberg.org/godotsteam/godotsteam/releases
- Netfox v1.35.3 — https://github.com/foxssake/netfox/releases
- gdUnit4 + official GitHub Action — https://github.com/godot-gdunit-labs/gdUnit4
- Steam Datagram Relay — https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay
- Steam Microtransactions / Inventory Service — https://partner.steamgames.com/doc/features/microtransactions
- Unreal binary `.uasset` AI-legibility problem — https://www.sackbirdstudios.com/news/uasset-binary-problem
- Unity runtime-fee cancellation / 2025 pricing — https://unity.com/blog/unity-is-canceling-the-runtime-fee
- Godot-Jolt cross-platform determinism discussion — https://github.com/godot-jolt/godot-jolt/discussions/548
- Silica live player-count data (SteamCharts) — https://steamcharts.com/app/1494420
- Rebellion Developments owns the Battlezone IP — https://en.wikipedia.org/wiki/Rebellion_Developments
- Fix Your Timestep (fixed-timestep physics discipline) — https://gafferongames.com/post/fix_your_timestep/

### Secondary (MEDIUM confidence)
- Natural Selection 2 commander-scarcity community threads — https://steamcommunity.com/app/4920/discussions/0/828925849512173303/
- Executive Assault 2 review analysis ("clunky" FPS half, "jarring" transition) — https://vaporlens.app/app/510500/executive_assault_2
- MultiMesh vs. `CharacterBody3D` scaling limits — https://www.slashskill.com/godot-4-characterbody3d-vs-multimesh-scaling-hundreds-of-units-without-killing-performance/
- Battlezone: Combat Commander "where is the new Battlezone" community thread — https://steamcommunity.com/app/624970/discussions/0/6741370072194615077/
- LLM false-positive executable test generation — https://arxiv.org/pdf/2501.16155
- Godot scene UID conflict after merge — https://bugnet.io/blog/fix-godot-resource-uid-conflict-after-merge
- Road to Vostok Unity-to-Godot engine migration (3D shooter precedent) — https://www.pcgamer.com/hardcore-survival-shooter-road-to-vostok-is-looking-really-good-after-switching-engines-from-unity-to-godot/

### Tertiary (LOW confidence)
- None — all findings in the four research documents are backed by HIGH or MEDIUM confidence sources; no LOW-confidence claims were carried forward into this synthesis.

---
*Research completed: 2026-07-11*
*Ready for roadmap: yes*
