# BZ-Successor (working title — real name chosen before Steam page phase)

## What This Is

A spiritual successor to Battlezone 98 — the 1998 hybrid FPS/RTS where you fight a secret Cold-War space war from inside a hovertank while commanding a full RTS base and army around you. Free-to-play on Steam with cosmetic-skin monetization (League of Legends model). Built solo by an AI-orchestrating founder: Claude plans, Opus executes in stages, every stage ships with automated tests plus a human "feel gate."

## Core Value

**The Battlezone feel** — floaty momentum hovertank driving fused with commanding a live RTS from inside the battle — faithfully recreated, then extended with the things 1998 couldn't do: a fog-of-war intel war with a satellite commander view, a human commander role, and smart units.

## The Design Thesis

BZ98's known core weakness (straight from community commentary): *"it's hard to control what's going on in two places at the same time."* This project's two headline additions solve exactly that flaw:

1. **Satellite commander view + fog of war (1v1 + solo):** building a satellite uplink unlocks an optional top-down commander view — but it only shows what your units, buildings, and recon drones actually see (fog of war). Intel is infrastructure: the uplink is a destroyable high-value target, drones are the vision workhorses, and the jammer blacks out regions. Replaces BZ98's near-useless satellite view with an intel war. In 1v1/skirmish the player commands ALL units and buildings, classic BZ style.
2. **5v5 commander mode (flagship):** one human per team IS the RTS layer — top-down commander running base, economy, and strategy — while 4 teammates fight in cockpits as tank captains, each commanding an assigned squad via BZ-style quick menus. No other game has this structure at this scale.

## Strategic Identity (owner spec 2026-07-11)

The game revolves heavily around **strategic paths and strategic locations**. A map is a board of places worth owning (metal pools, uplink sites, base anchors) connected by paths worth controlling (passes, canyon lanes, ridgelines — enforced by per-class climb limits). Around them, four strategic verbs form the loop every match is made of:

| Verb | Systems |
|------|---------|
| **SCOUT it** — find what the enemy is doing | Scouts, recon drones, satellite scan, fog of war |
| **JAM it** — hide what you're doing | Jammer/EW blackouts, terrain masking, killing enemy eyes |
| **HOLD it** — keep the place | Gun towers, deployed turrets, repair loop, defensible terrain |
| **BREAK it** — take the place | Siege artillery arcing over ridges, Titan assaults, guided munitions, flanking routes |

Balance rule: no verb may dominate — siege breaks static defense, scouting reveals siege setups, jamming blinds the scout, defense punishes the blind rush. Map design, unit balance, and the AI commander's brain are all authored around this loop.

## Requirements

### Validated

(None yet — ship to validate)

### Active

**The Tank (feel pillar #1 — non-negotiable)**
- [ ] Hovertank with BZ98-style physics: floaty momentum, drift, terrain-hugging, nose pitch/roll over crests, thrust-vector strafing
- [ ] **Cinematic movement moments**: speed + hill = launch — tanks catch real air off ridges and crests, hang ballistic, and land with weight; the hover float matches the original's feel. Jumping terrain at speed is a core skill expression and a feel-gate test scenario (owner spec 2026-07-11)
- [ ] Cockpit-first presentation: dashboard frame, green phosphor HUD, circular radar, rear-view mirror, scrap/pilot counters, labeled targets with range, lead-indicator reticle
- [ ] Weapon variety with distinct personalities (cannon/AT, minigun, mortar, rockets, terrain-wave "thumper"-style fun weapon)
- [ ] Pilotable unit-class ladder with distinct roles and feel: **Scout** (fast, fragile, recon), main battle tank (the baseline), **Titan** (heavy assault — slow, dominant presence), **Siege units** (long-range artillery — devastating vs bases, helpless up close). Every class drivable by the player AND buildable as AI units; class identity mirrors BZ98's scout/tank/bomber balance (speed vs armor vs punch)

**Commander in Cockpit (feel pillar #2 — non-negotiable)**
- [ ] Recycler deploys at geysers → base grows through a Builder unit that constructs all structures (extractors, factory, gun towers, silo, uplink); recycler produces the utility units (scavenger, builder, turret, tug)
- [ ] Two-resource economy: metal and pilots (finite crew — every unit costs one). Metal flows from **pools via extractors** (primary income — pool control is the core strategic loop of every match) plus wreck/field salvage by scavengers (combat dividend + comeback mechanic)
- [ ] Defensive structures (gun towers, deployable turrets) and purposeful support buildings (silo, comm tower) — the tools that hold territory
- [ ] Numbered quick-command menus usable while driving: Follow Me, Attack, Go To Nav, Defend, Hunt, Get Repair/Reload, Recycle
- [ ] Constant unit voice barks ("Recycler here", "Protecting the flock", "You're the boss")

**Snipe & Hijack (feel pillar #3 — non-negotiable)**
- [ ] Eject/hop out; pilot on foot is fast to die, carries sniper rifle; snipe an enemy pilot out of his tank and steal it

**Retro sci-fi vibe (feel pillar #4 — non-negotiable)**
- [ ] Retro-modern hybrid visuals: low-poly BZ-style silhouettes + modern lighting/atmosphere
- [ ] Iconic vistas: Earth hanging over the lunar horizon, red canyon geysers venting, night bases with lit windows
- [ ] Alternate-history Cold-War-in-space lore (original factions/names — legally clean)

**The battlefield (terrain = strategy — owner spec 2026-07-11)**
- [ ] Terrain is a first-class strategic system: per-class climb limits make ridges/canyons/passes into real chokepoints and routing decisions; ridges mask fire and sight (hull-down works, artillery arcs over); maps are authored around pool placement + lane structure. "This is a strategy game and the terrain is extremely important."

**Modern layer (differentiators)**
- [ ] Satellite commander view (uplink-gated, fog-of-war-fed) for base management in 1v1 + solo; recon drones as the vision/scouting workhorses
- [ ] 5v5 commander mode: 1 top-down commander + 4 tank captains per side
- [ ] Modern warfare tech in the sandbox: combat/recon drones, jamming/EW, guided munitions, satellite scans
- [ ] Smart AI units: flank, retreat, call out contacts; skirmish AI commander for solo play
- [ ] Modern QoL: lobbies/matchmaking, controller support, rebinds, proper settings

**Game modes (full product)**
- [ ] Multiplayer: PvP strategy 1v1 (both players cockpit commanders, full authority over all their units/buildings, satellite view via uplink) — **Milestone 1**
- [ ] Solo: Instant Action skirmish vs AI commander — **Milestone 1**
- [ ] Multiplayer: PvP strategy 5v5 (commander + 4 captains per side) — flagship of the product, built in a later milestone on the proven 1v1 base; last thing we ever cut from the product
- [ ] Multiplayer: classic strategy beyond 1v1 — 3-4 cockpit commanders (FFA / 2v2), like BZ98/BZ2 always had (owner note 2026-07-11) — post-Milestone-1 unlock on the same N-player netcode; real costs are balance, bigger maps, and the 4-economy unit-count worst case (per-commander unit caps; perf spike must test this envelope, not just 5v5's two economies)
- [ ] Solo: mini-campaign (3-5 missions) that teaches drive → fight → snipe → build → command, with radio chatter + debrief screens — later milestone

**Business (full product)**
- [ ] Free-to-play on Steam
- [ ] Cosmetic skins only (tank skins, drone skins, HUD themes) via Steam inventory/microtransactions — never pay-to-win
- [ ] Server-authoritative multiplayer + anti-cheat posture appropriate for F2P

**Process (applies to every phase)**
- [ ] Every stage ends with a playable build, green automated tests, and a human feel-gate checklist signed by Gal

### Out of Scope

- Deathmatch mode — v1 ships PvP strategy only (1v1 + 5v5); DM is a cheap post-launch add once netcode exists
- Co-op vs AI multiplayer — explicitly cut from v1 by owner decision; post-launch candidate
- Full 15-25 mission story campaign — mini-campaign only in v1; full campaign is post-launch content
- Mod tools / map editor / Steam Workshop — post-launch
- VR, mobile, console — desktop only (Windows + Linux)
- Any non-cosmetic monetization (boosts, units, pay-to-win) — poisons an F2P strategy game permanently
- Voice chat — Steam/Discord already solve this
- Battlezone trademark, names, assets, audio, or lore terms — see Constraints

## Context

**Primary feel reference (watched in full, 21 min):** Battlezone 98 Redux gameplay — https://www.youtube.com/watch?v=hwqzo-Db2go — 42 extracted frames + full transcript analyzed 2026-07-11. Frames archived for use as visual spec during HUD/cockpit phases. Key observations captured:
- Cockpit dashboard with physical button panels; green phosphor mono-color HUD over everything
- Tank attitude follows terrain (nose-down over crests) — the "floaty, delayed" hover is the signature feel; modernize input responsiveness, keep the float
- On-foot deliberately fragile; plasma + sniper rifle loadout
- Recycler → geyser deploy → Scavenger/Turret/Factory build chain; scrap 05/30-style counters; pilots deplete as units build
- Wingman menus rich: Follow/Attack/Defend/Hunt/Pick Me Up/Get Repair/Get Reload/Recycle
- Missions: multi-objective (setup base + defend waves + investigate + tug-retrieval), scripted attack waves, radio chatter drives story, painted debrief screens
- Remaster kept it faithful (new skyboxes, post-processing); community wishes for better terrain/rocks → supports retro-modern hybrid direction

**Owner/workflow context:**
- Solo founder (Gal), non-coder AI orchestrator; Claude (Fable) plans, Opus executes phase by phase
- Cost-conscious: token spend paced stage by stage; each stage independently verifiable
- Dev machine: Linux (RTX 5090, 64GB) — native Linux builds trivial to keep alongside Windows target
- Gal is the feel instrument: per-stage feel-gate checklists written BEFORE the stage is built

**Open design questions (for phase-level discussion, not blockers):**
- 5v5 captain death/respawn rules (BZ98 pilot-eject as respawn mechanic?)
- Drone vulnerability tuning (shot down? jammed? cooldown?)
- Faction asymmetry depth in v1 (mirror factions with skins vs light asymmetry)
- Match length target for 5v5 (affects economy pacing)

## Constraints

- **Legal**: No "Battlezone" name/assets/audio/lore terms ("bio-metal", "NSDF", "CCA", unit names all renamed). Mechanics are not copyrightable; expression is. Store page avoids the trademark; "inspired by classic 90s hybrid FPS/RTS" framing. Rebellion owns the BZ IP.
- **Team**: Solo + AI execution — architecture must be AI-legible (text-based scenes/config, deterministic tests, no giant binary blobs)
- **Executor enablement**: C# is the language LLMs know best — Phase 1 equips executor agents with a project C# style guide + code-first Unity patterns reference (asmdef layout, prefab-from-code, minimal-scene rules) so generated code stays idiomatic and diffs stay small
- **Budget**: No monthly server fleet at launch — listen-server/Steam relay first, dedicated servers only if the game earns them; free-tier infra bias throughout
- **Engine**: Unity 6 LTS (owner decision 2026-07-11) with a CODE-FIRST discipline: minimal scene-file surface, gameplay/sim/netcode in plain C#, prefabs wired in code where practical — keeps the project AI-agent-legible. Unity Personal is free below $200k revenue/funding
- **Platforms**: Windows + Linux desktop via Steam
- **Performance bar**: RTX 3050-class GPU at 60fps (owner call 2026-07-11, raised from GTX 1060) — the 5090 is NOT the reference machine
- **F2P reality**: revenue needs concurrent players; 5v5 needs population. Mitigations: 1v1 + solo are fully playable without matchmaking pressure; bots can fill 5v5 seats; skins ship only after the game is fun
- **Process**: Every phase ships with automated tests (unit / headless sim / golden replay / net-sim / perf budget) + feel gate. No phase advances on red.

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| F2P + cosmetic skins (LoL model) | Owner call 2026-07-11; maximizes population for MP-first game; skins fit AI-gen asset pipeline | — Pending |
| v1 MP = PvP strategy only: 1v1 + 5v5 commander mode | Owner call; 5v5 is the flagship differentiator — protected from all scope cuts | — Pending |
| No co-op vs AI, no deathmatch in v1 | Owner call; focus over breadth | — Pending |
| Commander top-view = satellite-uplink building + fog of war fed by units/drones (refined from earlier "drone view" idea) | Owner refinement 2026-07-11: intel becomes buildable/destroyable infrastructure — fixes BZ98's two-places-at-once flaw AND creates the intel war (uplink = HVT, drones = eyes, jammer = blackout) | — Pending |
| 5v5 captains use BZ-style quick menus (not mini-RTS) | Keeps captains driving, not menu-diving | — Pending |
| Retro-modern hybrid visuals | Distinctive, achievable solo, ages well; community explicitly wants better terrain than 1998 | — Pending |
| Solo = skirmish + 3-5 mission mini-campaign | Teaches the loop without months of content work | — Pending |
| Working title "BZ-Successor"; real name before Steam page | Naming is a marketing decision, not a blocker | — Pending |
| Accepted cost: Unity Pro (~$2,200/yr/seat) becomes mandatory above $200k revenue/funding | Success-problem cost of the Unity decision; logged so it never surprises us | — Pending |
| Model policy: strongest-available-model on highest-judgment work (plans + critical-path code); volume on Opus, mechanical on Sonnet. Fable binding is TEMPORARY (only while owner's access lasts) | Owner directive 2026-07-11: "smart models usage with quality where needed" — Fable arrangement is for the current work, not permanent | — Pending |
| Build order: Milestone 1 = basic game (skirmish vs AI + 1v1 PvP); 5v5, mini-campaign, F2P/skins in later milestones | Owner call 2026-07-11: prove core loop + netcode first — then 5v5 is a new command UI on existing plumbing, campaign is content on existing systems | — Pending |
| **ENGINE: Unity 6 LTS (owner decision 2026-07-11, supersedes Godot rec)** | Owner checked and chose Unity: genre precedent (Silica/EA2 shipped on it), turnkey server-auth netcode (FishNet), biggest ecosystem, owner can use editor + Unity AI himself. Condition: CODE-FIRST architecture (minimal scenes, logic in C#) so AI agents work at full speed | — Pending |
| Every unit costs a pilot + metal (two-resource economy) | Core BZ98 tension worth preserving exactly | — Pending |
| Hybrid economy with POOL CONTROL as the core match loop | Owner call 2026-07-11 after design talk: pools/extractors = strategic skeleton (maps, AI objectives, strangle win path); wreck salvage = combat dividend (BZ2 + BZ98 fused) | — Pending |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd:complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-07-11 after initialization*
