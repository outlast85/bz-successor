# Roadmap: BZ-Successor — Milestone 1 ("the basic game")

## Overview

Milestone 1 delivers the basic game — a fully playable solo skirmish against an AI commander and a crisp 1v1 PvP match — built **feel-first and network-last** on a server-authoritative simulation that treats single-player as the one-peer case from day zero. The journey: lock the architecture seams and CI backbone (P1), then spend one disposable spike answering the engine's only verdict-flipping unknown — can Unity hold hundreds of authoritative units plus netcode at 60fps on an RTX-3050 (P2; Unity 6 + Fishnet is the documented fallback). With the engine proven, nail the non-negotiable hovertank feel and cockpit HUD (P3), combat/eject/hijack (P4), the terrain-as-strategy climb-and-masking system with the four-class ladder (P5), the pool-control economy (P6), the structures that hold ground (P7), and the army-command layer of quick-menus, squad AI and barks (P8, authored for 5v5 reuse). The headline differentiator — the fog-of-war intel war with recon drones, jammers, and the uplink-gated satellite commander view — lands as a **system** (P9) that maps (P10) and the AI commander are authored around. Solo Instant Action vs the AI commander ships first as the population-zero retention floor (P11; the AI doubling as the future 5v5 backfill bot), and only then does authority flip to the server for 1v1 PvP over Steam relay (P12) — safe as a late bolt-on precisely because the seams held from P1. Every phase ships a playable build, green automated tests, and a feel-gate checklist signed by the owner on reference-class hardware.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

Decimal phases appear between their surrounding integers in numeric order.

- [x] **Phase 1: Foundation — Architecture Seams, Engine Pin & CI Backbone** - Server-authoritative sim/command/authority seams, fixed-tick core, Unity Test Framework + headless CI, and the AI-executor safety net (completed 2026-07-12)
- [ ] **Phase 2: Units-at-Scale & Net-Sync Spike** - Throwaway verdict gate: can Unity 6 LTS hold the 4-economy worst case at 60fps on an RTX-3050 — or do we pivot to Unity 6 + Fishnet
- [ ] **Phase 3: Hovertank Feel & Cockpit HUD** - One drivable hovertank with faithful, framerate-independent BZ98 float and a phosphor cockpit HUD
- [ ] **Phase 4: Combat, Eject & Hijack** - Weapon personalities, hull damage + scrap wrecks, guided munitions, and the signature snipe-a-pilot-and-steal-his-tank moment
- [ ] **Phase 5: Terrain-as-Strategy & the Class Ladder** - Per-class climb limits and terrain sight/fire masking turn the four-class ladder into a routing-and-role decision
- [ ] **Phase 6: Economy & Base-Building** - Recycler-to-base transform and the pool-control economy under the metal + pilots two-resource tension
- [ ] **Phase 7: Structures — Defend, Repair & Support** - The HOLD verb: defensive structures, a repair/rearm sustain loop, and support buildings including the satellite uplink
- [ ] **Phase 8: Units, Squad AI & Quick-Command Menus** - Command a full army from the cockpit — unit AI, numbered quick-menus with full authority, nav beacons, combat drones, and voice barks
- [ ] **Phase 9: Fog of War & the Intel War** - The headline differentiator: fog of war, recon drones, jammer blackouts, and the uplink-gated satellite commander view (SCOUT + JAM)
- [ ] **Phase 10: Maps & Biomes** - Three strategic maps in two money-vista biomes, authored around pools and lanes, at the 60fps retro-modern art bar
- [ ] **Phase 11: Skirmish AI Commander & Instant Action** - Milestone 1 solo deliverable: a competent AI commander and a fully playable Instant Action skirmish (the population-zero retention floor)
- [ ] **Phase 12: Netcode Retrofit & 1v1 PvP** - Milestone 1 multiplayer deliverable: flip authority to the server for crisp 1v1 PvP over Steam relay

## Phase Details

### Phase 1: Foundation — Architecture Seams, Engine Pin & CI Backbone
**Goal**: Establish the server-authoritative simulation architecture (single-player as the one-peer case) plus the AI-executor safety net, so every later phase builds on MP-ready seams with green, trustworthy CI — before any gameplay exists.
**Mode:** mvp
**Depends on**: Nothing (first phase)
**Requirements**: None (foundation infrastructure — enables all 40 downstream)
**Success Criteria** (what must be TRUE):
  1. A headless `SimWorld` runs a scripted command stream end-to-end in Unity headless batchmode at a fixed tick, and a seeded golden-replay test reproduces byte-identical state — proving determinism of the sim substrate.
  2. The `sim/` / `commands/` / `net/` / `view/` folder seams exist with an `authority` field on every entity (defaults to "local"; single-player runs as a 1-peer server and the `net/` layer is inert), guarded by a test that no `sim/` code references `view/` or `net/`.
  3. GitHub Actions CI runs import → test (Unity Test Framework) → export and blocks merge on red; a headless "every scene loads" gate fails the build if any `.tscn`/`.tres` is corrupt or unopenable.
  4. Unity 6.3 LTS is pinned (ProjectVersion.txt `6000.3.x` + version-pinned FishNet / Steamworks.NET / Unity Test Framework / Sentry packages), and a C# style-guide/patterns file plus the spec-first / mutation-checked test posture are committed as the definition-of-done for executor agents.
  5. GATE: owner signs the architecture/CI checklist — the seams, the green pipeline, and the executor guide are reviewed and accepted before gameplay work begins.
**Plans**: 8 plans
- [x] 01-01-PLAN.md — VCS hygiene (.gitignore/.gitattributes) + Unity Hub/editor install (re-probed 6000.3.x pin)
- [x] 01-02-PLAN.md — Executor enablement docs (C# style guide + code-first Unity patterns)
- [x] 01-03-PLAN.md — Owner license activation + private repo + CI secrets + merge-gate decision
- [x] 01-04-PLAN.md — Unity project + URP-from-code + six asmdef compile-time seams
- [x] 01-05-PLAN.md — Deterministic sim substrate (PCG32 RNG, FNV-1a hash, fixed-tick SimWorld, command bus, authority field)
- [x] 01-06-PLAN.md — Golden-replay determinism harness + architecture guard trio
- [x] 01-07-PLAN.md — Walking-skeleton view (boot scene + live tick counter) + build scripts + scene-smoke gate
- [x] 01-08-PLAN.md — CI backbone (pinned game-ci) + red-commit gate proof + owner runs the Linux build

### Phase 2: Units-at-Scale & Net-Sync Spike
**Goal**: Answer the one verdict-flipping unknown before deep gameplay investment — can Unity 6 LTS hold hundreds of authoritative units plus netcode at 60fps on RTX-3050-class hardware, including the future 3-4-commander (4-economy) worst-case unit-count envelope?
**Mode:** mvp
**Depends on**: Phase 1 (fixed-tick sim + CI)
**Requirements**: None (throwaway de-risking spike — produces a go/no-go verdict, not a shippable feature)
**Success Criteria** (what must be TRUE):
  1. A disposable prototype renders a `MultiMesh` unit swarm sized to the **4-economy worst case** (future classic 3-4 commander mode with per-commander caps — not just 5v5's two economies) under FishNet prediction + Steam-relay transport, with an automated perf-budget test reporting frame time.
  2. The spike produces a clear, recorded PASS/FAIL verdict measured on a **RTX-3050-class target, never the dev 5090**.
  3. VERDICT-FLIP CLAUSE is exercised: on PASS, Unity 6 LTS is locked for Milestone 1; on FAIL of the perf bar on RTX-3050-class targets, the roadmap pivots to **Unity 6 + Fishnet** — a real go/no-go decision made now, while it is cheap.
  4. GATE: owner signs the verdict; the prototype is archived as throwaway and is not carried into the gameplay codebase.
**Plans**: TBD

### Phase 3: Hovertank Feel & Cockpit HUD
**Goal**: Deliver one drivable hovertank whose floaty BZ98 momentum feel is faithful and framerate-independent, presented through a cockpit-first phosphor HUD — the entry ticket the whole game roots in.
**Mode:** mvp
**Depends on**: Phase 1 (foundation); Phase 2 verdict = PASS (engine locked)
**Requirements**: TANK-01, TANK-02, TANK-05, TANK-06
**Success Criteria** (what must be TRUE):
  1. Tester can drive a hovertank with floaty momentum, drift, terrain-hugging, and nose pitch/roll over crests via a custom kinematic integrator over raycasts — not a RigidBody solver (TANK-01).
  2. At speed, cresting a ridge launches the tank into real ballistic airtime with a weighted landing and immediate control recovery — jumping terrain is repeatable skill expression (TANK-02).
  3. The cockpit shows a dashboard frame, phosphor-green HUD (with a colorblind-safe palette), circular radar, rear-view mirror, scrap + pilot counters, labeled targets with range, and a lead-indicator reticle (TANK-05).
  4. A replay test proves the same inputs produce the same trajectory at 30 / 60 / 144 fps (fixed-tick sim; TANK-06).
  5. FEEL GATE: owner drives the tank on RTX-3050-class hardware and signs the hover-feel checklist ("floaty, delayed, weighted — matches the original") — signed on reference hardware, never the dev machine.
**Plans**: TBD
**UI hint**: yes

### Phase 4: Combat, Eject & Hijack
**Goal**: Turn the tank into a weapon and deliver BZ's signature moment — snipe an enemy pilot out of his tank and steal it — while exercising the Phase-1 authority-transfer seam early, still single-player.
**Mode:** mvp
**Depends on**: Phase 3 (drivable tank)
**Requirements**: TANK-04, CBT-01, CBT-03, CBT-04, ARSN-04
**Success Criteria** (what must be TRUE):
  1. Tester can fire weapons with distinct personalities — AT cannon, minigun, mortar, rockets, and the surfable terrain-wave "thumper" — each feeling mechanically different (TANK-04).
  2. Hits apply a hull-damage model; destroyed units leave harvestable scrap wrecks on the field (CBT-01).
  3. Guided munitions lock on to a target and countermeasure flares can break the lock (ARSN-04).
  4. Player can eject and fight on foot as a fast-to-die pilot with sniper rifle + sidearm (CBT-03), then snipe an enemy pilot and hijack his vehicle — reassigning entity authority live, exercising the Phase-1 seam before netcode exists to hide problems in it (CBT-04).
  5. FEEL GATE: owner signs the combat/hijack checklist — weapons read as distinct personalities, and the snipe-and-steal moment lands as the BZ signature it is meant to be.
**Plans**: TBD

### Phase 5: Terrain-as-Strategy & the Class Ladder
**Goal**: Make terrain a first-class strategic system and the four pilotable classes a routing/role decision — climb limits turn ridges and passes into real chokepoints, and terrain masks sight and fire so reading the ground becomes a core skill. Built as a system so maps, the intel war, and the AI commander can all build on it.
**Mode:** mvp
**Depends on**: Phase 4 (weapons exist to be masked; Siege artillery arcs over ridges)
**Requirements**: TANK-03, WRLD-04, WRLD-05
**Success Criteria** (what must be TRUE):
  1. Tester can pilot all four classes — Scout (fast/fragile/recon), Main Battle Tank (baseline), Titan (heavy assault), Siege (long-range artillery, helpless up close) — each with distinct movement feel and role, and each also spawns as a buildable AI unit (TANK-03).
  2. Slopes beyond a unit's climb limit block it, and climb limits are **per-class** (a Scout scrambles routes a Titan cannot; Siege is the most route-bound) — so class choice is a routing choice (WRLD-04).
  3. Ridges mask direct fire and line-of-sight (hull-down positioning works), while mortars and Siege artillery arc OVER ridgelines to hit what they cannot see; this LOS/occlusion primitive is the substrate the Phase-9 fog-of-war intel layer is built on (WRLD-05).
  4. FEEL GATE: owner signs the terrain/class checklist — the four classes feel genuinely different, and terrain reads as strategy (routing, hull-down, and arcing all feel deliberate, not fiddly).
**Plans**: TBD

### Phase 6: Economy & Base-Building
**Goal**: Deliver the RTS half's beating heart — the recycler-to-base transform and the pool-control economy — so a match is driven by securing, contesting, and starving metal pools under the two-resource metal + pilots tension.
**Mode:** mvp
**Depends on**: Phase 3 (drivable units to deploy/build); Phase 4 (scrap wrecks for scavengers to salvage)
**Requirements**: ECON-01, ECON-02, ECON-03, ECON-04, ECON-05, ECON-09
**Success Criteria** (what must be TRUE):
  1. Tester can drive a recycler to a geyser and watch it deploy into the base seed — the classic transform moment (ECON-01).
  2. Building an extractor on a fixed metal pool yields steady income, making pool control the core strategic loop (secure → contest → starve); scavengers add wreck/field salvage as a secondary combat dividend and comeback mechanic (ECON-02, ECON-03).
  3. Every unit costs metal plus one pilot from a finite pilot pool, and the three-tier build chain runs from the cockpit — Recycler produces units (scavenger, builder, turret, tug), the Builder constructs every structure on-site (extractor, factory, gun tower, silo, uplink), Factory produces combat units; losing the builder visibly stalls expansion (ECON-04, ECON-05, ECON-09).
  4. Economy state is exact-integer and reproduces identically under a golden-replay test, reinforcing the Phase-1 testable substrate.
  5. FEEL GATE: owner signs the economy checklist — the recycler-deploy moment and the pool-control loop feel like the strategic skeleton of a match.
**Plans**: TBD

### Phase 7: Structures — Defend, Repair & Support
**Goal**: Give players the tools to HOLD contested ground — defensive structures, a repair/rearm sustain loop, and purposeful support buildings including the satellite uplink that the intel war will build on.
**Mode:** mvp
**Depends on**: Phase 6 (build chain / factory)
**Requirements**: ECON-06, ECON-07, ECON-08
**Success Criteria** (what must be TRUE):
  1. Tester can build defensive structures — gun towers and turret units that deploy in place — and use them to hold a pool or extractor against attack (ECON-07).
  2. A repair + rearm service loop (ammo/repair pads or service units) restores damaged and empty units so an army can sustain a fight (ECON-06).
  3. Support buildings serve real purposes: a scrap silo raises the metal storage cap, and a satellite uplink deploys as a high-value target that will unlock the Phase-9 commander view (CMD-02) and satellite scan (ARSN-05) (ECON-08).
  4. FEEL GATE: owner signs the HOLD checklist — a defended, repaired position genuinely punishes a careless attacker, and destroying an uplink feels like a meaningful high-value strike.
**Plans**: TBD

### Phase 8: Units, Squad AI & Quick-Command Menus
**Goal**: Let the player command a full army from the cockpit while driving — competent unit AI, numbered quick-command menus with full authority, nav beacons, combat drones, and the constant voice barks that give the battlefield life. Authored once here to be reused verbatim as the Milestone-2 5v5 captain interface.
**Mode:** mvp
**Depends on**: Phase 6 (buildable units / factory); Phase 4 (combat basis for unit AI)
**Requirements**: CBT-02, CBT-05, CMD-01, CMD-03, ARSN-02
**Success Criteria** (what must be TRUE):
  1. Buildable units, including autonomous combat drones, fight with competent individual AI — engage, orbit-strafe, and break off when critical (CBT-02, ARSN-02).
  2. Tester can issue numbered quick-commands while driving — Follow Me, Attack, Go To Nav, Defend, Hunt, Get Repair, Get Reload, Recycle — with full authority over every unit and building owned (nothing walled off), classic BZ style (CMD-01).
  3. Nav beacons/waypoints are placeable and visible both on radar and in-world, and units route to them (CMD-03).
  4. Units respond with constant voice barks ("Recycler here", "Protecting the flock", "You're the boss") that reflect their state and orders (CBT-05).
  5. FEEL GATE: owner signs the command checklist — commanding the army while driving feels fluid (not menu-diving), and the barks make the force feel alive. (This quick-command layer is built to serve Milestone-2's 5v5 captain seat, not narrowly for Milestone 1.)
**Plans**: TBD
**UI hint**: yes

### Phase 9: Fog of War & the Intel War
**Goal**: Deliver the headline differentiator that fixes BZ98's "hard to control two places at once" flaw — an intel war where vision is buildable, destroyable infrastructure: fog of war fed by what your forces see, recon drones as the eyes, a jammer that blacks out regions, and an uplink-gated satellite commander view that is powerful but killable. Built as a system the maps and AI commander are authored around.
**Mode:** mvp
**Depends on**: Phase 5 (terrain LOS/occlusion primitive); Phase 7 (satellite uplink building); Phase 8 (units + drones as vision sources)
**Requirements**: CMD-04, ARSN-01, ARSN-03, CMD-02, ARSN-05
**Success Criteria** (what must be TRUE):
  1. Fog of war shows only what the player's units, buildings, and drones currently see; areas with no assets show no intel — vision is infrastructure (CMD-04).
  2. Recon drones can be sent on routes/patrols to push vision into the fog and can be shot down — the scouting workhorse of the SCOUT verb (ARSN-01).
  3. A jammer/EW field creates a local intel blackout — inside its radius, friendly forces vanish from enemy radar, fog intel, and satellite view — the JAM counterplay (ARSN-03).
  4. Building the satellite uplink unlocks an optional fog-masked top-down commander view for base management and orders; destroying the enemy uplink takes their commander view dark; a periodic satellite scan briefly reveals a chosen area even with no assets there (CMD-02, ARSN-05).
  5. FEEL GATE: owner signs the intel checklist — scouting, jamming, and the satellite view make managing "two places at once" feel solved, and the intel duel (eyes vs blackout) reads as real strategy with no verb dominating.
**Plans**: TBD
**UI hint**: yes

### Phase 10: Maps & Biomes
**Goal**: Deliver the strategic boards the game is played on — at least three maps in the two money-vista biomes, each authored around pool placement and lane/chokepoint structure, in the retro-modern art identity at the 60fps performance bar.
**Mode:** mvp
**Depends on**: Phase 5 (terrain climb/masking); Phase 6 (economy pools); Phase 9 (intel systems — uplink sites and jammer chokepoints to author around)
**Requirements**: WRLD-01, WRLD-02, WRLD-03
**Success Criteria** (what must be TRUE):
  1. Two biomes ship their money vistas: lunar night with Earth hanging over the horizon, and red canyons with venting geysers (WRLD-01).
  2. At least three maps are playable in both skirmish and 1v1, each authored around pool placement plus lane/chokepoint structure — attack routes, flanks, and defensible pool sites (WRLD-02).
  3. The retro-modern art identity (low-poly silhouettes + modern lighting) holds 60fps on RTX-3050-class hardware under full battle load, guarded by the Phase-2 perf-budget CI test (WRLD-03).
  4. FEEL GATE: owner signs the map/vista checklist — the maps read as boards of places worth owning and paths worth controlling, and the vistas land the retro-modern Cold-War-in-space vibe.
**Plans**: TBD

### Phase 11: Skirmish AI Commander & Instant Action
**Goal**: Ship the first Milestone 1 target — a fully playable solo Instant Action skirmish against a competent AI commander that plays the whole SCOUT/JAM/HOLD/BREAK loop, giving the game a retention floor that is genuinely fun at population zero.
**Mode:** mvp
**Depends on**: Phase 8 (command layer); Phase 9 (intel — the AI reasons about fog); Phase 10 (maps to play on)
**Requirements**: SOLO-01, SOLO-02
**Success Criteria** (what must be TRUE):
  1. Tester can start Instant Action — pick a map and difficulty — and win by destroying the enemy recycler (SOLO-01).
  2. The AI commander plays the full loop — expand to pools, extract, build, attack in waves, and contest territory — across three difficulty levels (SOLO-02).
  3. The AI commander drives the sim through the **same command vocabulary as a human** (a uniform command source, no special code path) and is explicitly architected to double as the Milestone-2 5v5 backfill bot (SOLO-02).
  4. A full solo skirmish is winnable and loseable start-to-finish on all three shipped maps.
  5. FEEL GATE: owner signs the opponent checklist — the AI is a satisfying adversary that scouts, jams, holds, and breaks (no verb dominates), and solo play is genuinely fun with zero other players.
**Plans**: TBD

### Phase 12: Netcode Retrofit & 1v1 PvP
**Goal**: Ship the second Milestone 1 target — flip authority to the server and deliver crisp, server-authoritative 1v1 PvP over Steam relay, the payoff of holding the architecture seams from day zero.
**Mode:** mvp
**Depends on**: Phase 11 (full solo loop proven); Phases 1-10 (all seams + systems in place)
**Requirements**: MP-01, MP-02, MP-03, MP-04, MP-05
**Success Criteria** (what must be TRUE):
  1. Two players can host and join a 1v1 over the internet via Steam relay — no port forwarding, no monthly servers (MP-01).
  2. The player's own tank stays crisp at real-world latency via server-authoritative simulation with FishNet client prediction + reconciliation; other entities interpolate, and interest-managed sync doubles as fog-of-war and the primary anti-cheat surface (MP-02).
  3. The full strategy loop works in PvP — both players build, command, scout/jam, and fight to recycler destruction (MP-03).
  4. Match flow runs lobby → countdown → win/lose → rematch, with clean disconnect handling (forfeit + notification, no zombie matches) (MP-04, MP-05).
  5. FEEL GATE: owner signs the netcode checklist — own-tank feel survives real latency unchanged from single-player, and a full 1v1 completes cleanly end-to-end.
**Plans**: TBD
**UI hint**: yes

## Progress

**Execution Order:**
Phases execute in numeric order: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation — Architecture Seams, Engine Pin & CI | 8/8 | Complete   | 2026-07-12 |
| 2. Units-at-Scale & Net-Sync Spike | 0/TBD | Not started | - |
| 3. Hovertank Feel & Cockpit HUD | 0/TBD | Not started | - |
| 4. Combat, Eject & Hijack | 0/TBD | Not started | - |
| 5. Terrain-as-Strategy & the Class Ladder | 0/TBD | Not started | - |
| 6. Economy & Base-Building | 0/TBD | Not started | - |
| 7. Structures — Defend, Repair & Support | 0/TBD | Not started | - |
| 8. Units, Squad AI & Quick-Command Menus | 0/TBD | Not started | - |
| 9. Fog of War & the Intel War | 0/TBD | Not started | - |
| 10. Maps & Biomes | 0/TBD | Not started | - |
| 11. Skirmish AI Commander & Instant Action | 0/TBD | Not started | - |
| 12. Netcode Retrofit & 1v1 PvP | 0/TBD | Not started | - |
