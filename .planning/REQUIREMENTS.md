# Requirements: BZ-Successor

**Defined:** 2026-07-11
**Core Value:** The Battlezone feel — floaty momentum hovertank driving fused with commanding a live RTS from inside the battle — faithfully recreated, then extended with what 1998 couldn't do.
**Scope:** v1 = Milestone 1, "the basic game" (skirmish vs AI + 1v1 PvP). v2 = later milestones of the same product (5v5 flagship, campaign, F2P shell).

## v1 Requirements (Milestone 1)

### Tank & Feel

- [ ] **TANK-01**: Player pilots a hovertank with BZ98-style feel: float, momentum drift, terrain-hugging, nose pitch/roll over crests, thrust-vector strafing
- [ ] **TANK-02**: Speed + hill = cinematic launch — real ballistic airtime off ridges, weighted landing, immediate control recovery (owner spec: jumping terrain is core skill expression)
- [ ] **TANK-03**: Four pilotable classes with distinct feel and role: Scout (fast/fragile/recon), Main Battle Tank (baseline), Titan (heavy assault), Siege (long-range artillery, helpless up close) — every class also buildable as AI units
- [ ] **TANK-04**: Weapon personalities: AT cannon, minigun, mortar, rockets, terrain-wave fun weapon (thumper-style, surfable)
- [ ] **TANK-05**: Cockpit-first HUD: dashboard frame, phosphor-green overlay, circular radar, rear-view mirror, scrap + pilot counters, labeled targets with range, lead-indicator reticle
- [ ] **TANK-06**: The feel is identical on every machine — same inputs produce the same trajectory at 30/60/144 fps (fixed-tick sim, guarded by replay tests)

### Combat & Pilot

- [ ] **CBT-01**: Hull damage model; destroyed units leave harvestable scrap wrecks
- [ ] **CBT-02**: Units fight with competent individual AI: engage, orbit-strafe, break off when critical
- [ ] **CBT-03**: Player can hop out; on-foot pilot is fast to die, carries sniper rifle + sidearm
- [ ] **CBT-04**: Snipe an enemy pilot out of his vehicle and steal it (hijack)
- [ ] **CBT-05**: Constant unit voice barks ("Recycler here", "Protecting the flock", "You're the boss")

### Economy & Base

- [ ] **ECON-01**: Recycler drives to a geyser and deploys into the base seed (the classic transform moment)
- [ ] **ECON-02**: **Metal pools** are fixed strategic points on every map; building an **extractor** on a pool yields steady income — pool control is the core strategic loop of a match (secure → contest → starve)
- [ ] **ECON-03**: Scavengers harvest wreck salvage and loose scrap fields — the combat dividend and comeback mechanic, secondary to pools
- [ ] **ECON-04**: Every unit costs metal + one pilot from a finite pilot pool (two-resource tension)
- [ ] **ECON-05**: Build chain commanded from the cockpit: Recycler → scavenger/extractor/turret/tug/factory; Factory → combat units
- [ ] **ECON-06**: Repair + rearm service loop (ammo/repair pads or service units)
- [ ] **ECON-07**: Defensive structures: buildable gun towers + turret units that deploy in place — the tools that hold pools and extractors
- [ ] **ECON-08**: Support buildings with real purpose: scrap silo (raises metal storage cap), satellite uplink (unlocks the satellite commander view CMD-02 + satellite scan ARSN-05 — high-value target)

### Command & Intel

- [ ] **CMD-01**: Numbered quick-command menus usable while driving, with full authority over every unit and building you own (classic BZ — in 1v1/skirmish nothing is walled off): Follow Me, Attack, Go To Nav, Defend, Hunt, Get Repair, Get Reload, Recycle
- [ ] **CMD-02**: **Satellite commander view** — building the satellite uplink unlocks an optional top-down commander view for base management and unit orders (skirmish + 1v1); destroy the enemy's uplink and their commander view goes dark
- [ ] **CMD-03**: Nav beacons/waypoints visible on radar and in-world
- [ ] **CMD-04**: **Fog of war** — the map shows only what your forces currently see; vision comes from units, buildings, and drones. The satellite view is fog-masked like everything else: no assets in an area = no intel there

### Modern Arsenal

- [ ] **ARSN-01**: Recon drones — send them out on routes/patrols to push vision into the fog of war; they are the scouting workhorse and can be shot down
- [ ] **ARSN-02**: Combat drones — buildable autonomous attack units
- [ ] **ARSN-03**: Jammer/EW — creates a local intel blackout: inside its radius, your forces vanish from enemy radar, fog-of-war intel, and satellite view (the counterplay to CMD-02/CMD-04)
- [ ] **ARSN-04**: Guided munitions with lock-on, plus countermeasures (flares)
- [ ] **ARSN-05**: Satellite scan — periodic ability to briefly reveal a chosen area through the fog, even with no assets there (requires the satellite uplink, ECON-08)

### World & Terrain

- [ ] **WRLD-01**: Two biomes shipping the money vistas: lunar night with Earth over the horizon; red canyons with venting geysers
- [ ] **WRLD-02**: At least 3 maps playable in both skirmish and 1v1, each designed around pool placement + lane/chokepoint structure (attack routes, flanks, defensible pool sites)
- [ ] **WRLD-03**: Retro-modern art identity (low-poly silhouettes + modern lighting) at 60fps on GTX-1060-class hardware
- [ ] **WRLD-04**: Terrain is a movement-strategy system: slopes beyond a unit's climb limit BLOCK it — ridgelines, canyon walls, and passes create real chokepoints. Climb limits are per-class (Scout scrambles up what a Titan can't; Siege units are the most route-bound), so class choice = routing choice
- [ ] **WRLD-05**: Terrain masks fire and sight: ridges block direct weapons and line-of-sight (hull-down positioning works); mortars and Siege artillery arc OVER ridgelines — terrain reading is a core combat skill

### Solo

- [ ] **SOLO-01**: Instant Action — pick map + difficulty, fight an AI commander, win by destroying the enemy recycler
- [ ] **SOLO-02**: AI commander plays the full loop (expand to pools, extract, build, attack in waves, contest territory) at 3 difficulty levels — architected to double as the future 5v5 backfill bot

### Multiplayer (1v1)

- [ ] **MP-01**: Host + join a 1v1 over the internet via Steam relay — no port forwarding, no monthly servers
- [ ] **MP-02**: Your own tank stays crisp at real-world latency (server-authoritative with client prediction + reconciliation)
- [ ] **MP-03**: The full strategy loop works in PvP: both players build, command, and fight to recycler destruction
- [ ] **MP-04**: Match flow: lobby → countdown → win/lose → rematch
- [ ] **MP-05**: Clean disconnect handling (forfeit + notification, no zombie matches)

## v2 Requirements (later milestones — tracked, not in current roadmap)

### Flagship & Modes
- **MODE-01**: 5v5 commander mode — 1 top-down human commander + 4 tank captains per side (captains use CMD-01 menus on assigned squads)
- **MODE-02**: Bot-commander fallback + commander practice mode (ships WITH 5v5, launch-blocking for it)
- **MODE-03**: Classic strategy 3-4 cockpit commanders (FFA / 2v2) — same netcode, needs per-commander unit caps + bigger maps
- **MODE-04**: Deathmatch; co-op vs AI

### Content & Shell
- **CONT-01**: Mini-campaign (3-5 missions) with radio chatter + painted debrief screens (doubles as onboarding)
- **SHELL-01**: F2P cosmetic skins via Steam Inventory (tank/drone/HUD themes) — only after the game is fun
- **SHELL-02**: Matchmaking/ranked; Steam achievements; launch shell

## Out of Scope

| Feature | Reason |
|---------|--------|
| Any non-cosmetic monetization | Poisons an F2P strategy game permanently — never |
| VR, mobile, console | Desktop Windows+Linux only |
| Voice chat | Steam/Discord already solve it |
| Mod tools / Workshop | Post-launch candidate, not before |
| Battlezone names/assets/lore terms | Rebellion owns the IP; mechanics are legal, expression is not |

## Traceability

Populated during roadmap creation.

| Requirement | Phase | Status |
|-------------|-------|--------|
| (filled by roadmapper) | | |

**Coverage:**
- v1 requirements: 40 total
- Mapped to phases: 0 (pending roadmap)
- Unmapped: 40 ⚠️ (expected — roadmap next)

---
*Requirements defined: 2026-07-11*
*Last updated: 2026-07-11 after owner adjustments (pools-as-core hybrid economy, defensive structures, support buildings)*
