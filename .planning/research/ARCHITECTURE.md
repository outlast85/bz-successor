# Architecture Research

**Domain:** Multiplayer-ready hybrid FPS/RTS hovertank game (Battlezone 98 spiritual successor), Godot 4.x, single-player-first with netcode retrofitted mid-project
**Researched:** 2026-07-11
**Confidence:** MEDIUM-HIGH (Godot/netfox/Steam primitives verified HIGH; determinism caveats verified HIGH; per-game unit/bandwidth budgets extrapolated MEDIUM; build-order is opinionated synthesis of established patterns)

---

## The One Decision That Governs Everything

**Build the whole game as a server-authoritative simulation from day 0, where single-player is the `n=1` peer count.** Not "single-player now, multiplayer later." The classic killer of MP-later projects is that gameplay state gets welded into scene nodes and input handlers, so "adding multiplayer" becomes "rewriting the game." You avoid that by enforcing three seams from the very first stage — before there is any netcode at all:

1. **Sim / view separation** — all authoritative gameplay state lives in a headless, render-free simulation. The Godot scene tree is a *view* that reads sim state and interpolates it. Nothing in `_process()` or a UI script ever mutates gameplay state.
2. **Input → Command indirection** — inputs never mutate state directly. Every input produces a serializable *command* that is queued and applied on a fixed tick. Commands are the exact objects you will later ship over the wire.
3. **Authority as a first-class field** — every entity has an authority owner. In single-player, authority is always "local." The retrofit flips that field to "server," and the code paths already respect it.

Get these three right and netcode "bolts on" (transport + prediction + interest management are additive). Get them wrong and netcode is a rewrite. This is the single highest-leverage architectural discipline in the project, and it is verified as the mainstream recommendation for exactly this problem (design for arbitrary command sources; single/local player is `n=1`; send inputs not state).

---

## Standard Architecture

### System Overview

```
┌──────────────────────────────────────────────────────────────────────────┐
│  COMMAND SOURCES  (uniform — every actor emits commands into one bus)      │
│  ┌───────────┐ ┌───────────┐ ┌───────────┐ ┌───────────┐ ┌─────────────┐  │
│  │ Local tank│ │ Drone /   │ │ 5v5 top-  │ │ AI        │ │ Campaign    │  │
│  │ captain   │ │ cockpit   │ │ down      │ │ commander │ │ mission     │  │
│  │ (FPS in)  │ │ commander │ │ commander │ │ (skirmish)│ │ script      │  │
│  └─────┬─────┘ └─────┬─────┘ └─────┬─────┘ └─────┬─────┘ └──────┬──────┘  │
│        └─────────────┴──────┬──────┴─────────────┴──────────────┘         │
├───────────────────────────── │ ──────────────────────────────────────────┤
│                        COMMAND BUS (serializable, queued)                  │
│         drive · fire · eject · quick-menu order · build · move · order      │
├───────────────────────────── │ ──────────────────────────────────────────┤
│                    SIM CORE — AUTHORITATIVE, HEADLESS, FIXED 60 Hz         │
│  ┌────────────────────────────────────────────────────────────────────┐  │
│  │ SimWorld: owns all state · seeded RNG · no wall-clock · no rendering│  │
│  │  ┌──────────┐┌─────────┐┌────────┐┌───────┐┌──────────┐┌─────────┐ │  │
│  │  │ Hover    ││ Weapons ││ Pilot  ││Economy││ Build /  ││ Unit AI ││  │  │
│  │  │ movement ││ /damage ││ on-foot││scrap+ ││ deploy   ││ + squad ││  │  │
│  │  │(kinematic)││        ││/hijack ││pilots ││ chain    ││ orders  ││  │  │
│  │  └──────────┘└─────────┘└────────┘└───────┘└──────────┘└─────────┘ │  │
│  └────────────────────────────────────────────────────────────────────┘  │
├───────────────────────────── │ (authoritative state) ────────────────────┤
│  NET LAYER (inert in single-player; the retrofit lives entirely here)     │
│  ┌──────────┐ ┌───────────────┐ ┌────────────────┐ ┌──────────────────┐  │
│  │ Authority│ │ Prediction +  │ │ Interest-mgmt  │ │ Transport:       │  │
│  │ resolver │ │ reconciliation│ │ snapshot sync  │ │ ENet / Steam SDR │  │
│  │          │ │ (own tank)    │ │ (units,fog=net)│ │ relay            │  │
│  └──────────┘ └───────────────┘ └────────────────┘ └──────────────────┘  │
├───────────────────────────── │ (read-only) ──────────────────────────────┤
│  VIEW LAYER — CLIENT-ONLY, NON-AUTHORITATIVE, interpolated at display Hz   │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌────────────────┐  │
│  │ Cockpit +│ │ Phosphor │ │ Drone /  │ │ 5v5 cmd  │ │ Audio / voice  │  │
│  │ tank mesh│ │ HUD+radar│ │ topdown  │ │ seat UI  │ │ barks · camera │  │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘ └────────────────┘  │
└──────────────────────────────────────────────────────────────────────────┘

  OUT-OF-MATCH META SERVICES (separate lifecycle): lobbies · matchmaking ·
  Steam inventory/skins/microtxn · anti-cheat/auth · campaign progression
```

**Read the diagram top-to-bottom as the data flow:** command sources → command bus → sim core mutates authoritative state → (net layer replicates it) → view reads and interpolates. Data flows *down*. The only thing that flows *up* is commands (from a source into the bus). The view never writes down into the sim; the sim never reaches up into the view.

### The uniform-command-source principle (the reuse multiplier)

The single most valuable structural idea for *this specific game*: **every actor is just a command source, and they all feed one bus.** A human tank captain, the human 1v1 drone commander, the human 5v5 top-down commander, the AI skirmish commander, and the campaign mission script all emit the same command vocabulary into the same queue. Consequences:

- The **AI commander is not special code** — it is a command source that emits `build`, `move`, and `squad-order` commands exactly like a human commander does. "Solo skirmish vs AI" and "5v5 human commander" therefore share the *entire* command + sim substrate. You test the sim once and both modes benefit.
- The **commander's command API is authored once and presented two ways** — the same `build/move/order` commands drive both the in-cockpit drone view (1v1/solo) and the dedicated 5v5 top-down seat. UI differs; command vocabulary is identical.
- **Replays, tests, and the AI all become trivial** because "a match" is just a seed + an ordered command stream. Record it, replay it, assert on it.

### Component Responsibilities

| Component | Responsibility (what it owns) | Layer | Typical Implementation |
|-----------|-------------------------------|-------|------------------------|
| **SimWorld / tick loop** | The authoritative game state and its fixed-step advance; seeded RNG; drains command bus each tick | Sim | Godot `_physics_process` at 60 Hz (or a netfox `NetworkTime` tick); plain data + step functions, no `Node` visuals |
| **Command bus** | Queue of serializable commands; the ONLY way state mutates | Sim | Array of typed command records; drained deterministically each tick |
| **Hover movement** | Tank floaty-momentum physics, terrain-hugging, nose pitch/roll, thrust-vector strafe | Sim | **Custom kinematic integrator** over raycasts (NOT RigidBody) — see Pattern 4 |
| **Weapons / damage** | Firing, projectile flight, hit resolution, ammo, reloads | Sim | Deterministic step functions; server owns projectile lifetime + damage |
| **Pilot on-foot** | Eject/hop-out, fragile infantry, sniper, hijack (snipe pilot → steal tank) | Sim | Kinematic character controller; hijack = authority transfer of a tank entity |
| **Economy** | Scrap (salvage) + pilots (finite crew); every unit costs one pilot | Sim | Integer accounting — **exactly reproducible**, ideal for golden replays |
| **Build / deploy** | Recycler→geyser deploy, factory, turrets, scavengers, tugs, construction chain | Sim | State machine per structure; spawns sim entities |
| **Unit AI (tactical)** | Individual unit steering, target selection, flank/retreat, contact call-outs | Sim | Behavior trees or state machines per unit; consumes squad intent |
| **Squad orders (operational)** | Group units, translate a captain's/commander's order into per-unit intents | Sim | Squad = list of unit ids + current objective |
| **AI commander (strategic)** | Skirmish opponent brain: build order, expansion, army composition, attack timing | Sim | Hierarchical: strategy → squad orders → (unit AI executes). Emits commands like a human |
| **Authority resolver** | Who owns each entity; validates inbound commands | Net | A field per entity; single-player = all local; MP = server authoritative |
| **Prediction / reconciliation** | Client predicts own tank locally, server corrects | Net | netfox `RollbackSynchronizer` on the player tank only |
| **Interest-managed sync** | Server sends each client only what it can perceive (= fog of war) | Net | `MultiplayerSynchronizer` `public_visibility=false` + `set_visibility_for()` / netfox `StateSynchronizer` |
| **Transport** | Move bytes; NAT traversal; relay | Net | `ENetMultiplayerPeer` (LAN/dev) → `SteamMultiplayerPeer` (SDR relay, ship) |
| **Cockpit + HUD** | Dashboard frame, green phosphor HUD, radar, rear mirror, counters, lead reticle | View | Godot Control/SubViewport; **data-bound to sim reads only** |
| **Drone view / commander seat** | Top-down camera + command UI; drone is diegetic/killable/jammable | View | Camera + UI that emits commander commands; killing the drone shrinks interest set |
| **Mode / rules** | Match setup, win/loss, respawn rules, economy pacing per mode | Modes | Per-mode script that configures SimWorld and command permissions |
| **Mission scripting** | Campaign triggers, attack waves, objectives, radio chatter, debrief | Modes | Command-source + event triggers reading sim state |
| **Meta services** | Lobbies, matchmaking, Steam inventory/skins, auth, anti-cheat | Meta | Out-of-match; Steamworks via GodotSteam; separate lifecycle from the sim |

---

## Recommended Project Structure

```
res://
├── sim/                       # AUTHORITATIVE — render-free, headless-runnable, the whole game logic
│   ├── core/
│   │   ├── sim_world.gd        # Owns all state; drains command bus; fixed-step advance
│   │   ├── sim_clock.gd        # Fixed tick; seeded RNG; NO Time.get_ticks / wall-clock in sim
│   │   ├── command.gd          # Base serializable command
│   │   └── command_bus.gd      # Queue: commands in → applied on tick (only mutation path)
│   ├── entities/               # DATA-first entities (not scene nodes)
│   │   ├── tank.gd  pilot.gd  unit.gd  structure.gd  projectile.gd
│   ├── systems/                # Pure-ish step functions over entities (one concern each)
│   │   ├── movement.gd         # Custom kinematic hover integration
│   │   ├── weapons.gd  economy.gd  build.gd
│   │   ├── unit_ai.gd  squad.gd
│   │   └── commander_ai.gd     # Skirmish brain — emits commands, not a special path
│   └── commands/               # Concrete command types (the wire format)
│       ├── drive_cmd.gd  fire_cmd.gd  eject_cmd.gd
│       ├── quickmenu_cmd.gd    # Follow/Attack/Defend/Hunt/GetRepair/Recycle...
│       └── commander_cmd.gd    # build/move/order — shared by drone + 5v5 seat + AI
├── net/                        # MULTIPLAYER — bolts onto command_bus + sim_world; inert in SP
│   ├── authority.gd            # Ownership + inbound command validation
│   ├── prediction.gd           # netfox RollbackSynchronizer wiring (player tank)
│   ├── replication.gd          # StateSynchronizer / MultiplayerSynchronizer (units)
│   ├── interest.gd             # Visibility grants = radar/sensor range = fog of war
│   ├── transport_enet.gd       # dev/LAN
│   └── transport_steam.gd      # SteamMultiplayerPeer over SDR relay (ship)
├── view/                       # CLIENT-ONLY presentation — reads sim, NEVER writes it
│   ├── tank_view.tscn/.gd  unit_view.gd   # interpolated meshes
│   ├── cockpit/   hud/                     # dashboard, phosphor HUD, radar, mirror
│   ├── drone_view/  commander/             # top-down command UIs
│   └── audio/  camera/                     # voice barks, SFX, camera rigs
├── modes/                      # Match rules + setup
│   ├── skirmish.gd  mp_1v1.gd  mp_5v5.gd  campaign.gd
│   └── mission/                # triggers, waves, debrief screens
├── meta/                       # OUT-OF-MATCH services (separate lifecycle)
│   ├── lobby.gd  matchmaking.gd  steam_inventory.gd  anticheat.gd
├── tests/                      # GdUnit4 / GUT — one folder per test tier
│   ├── unit/       # system step-function tests
│   ├── scenario/   # headless full-sim scenarios
│   ├── replay/     # golden command-stream replays (version-pinned)
│   ├── netsim/     # synthetic latency/loss
│   └── perf/       # tick/frame/bandwidth budget assertions
└── assets/                     # meshes, skins, audio — referenced, contain NO logic
```

### Structure Rationale

- **`sim/` is the crown jewel and must never `import`/reference `view/`, `net/`, or the Godot rendering server.** If `sim/` can run under `godot --headless` with no window and produce a full match from a command stream, you have won. This is what makes the game AI-legible (deterministic tests), headless-testable (CI), and netcode-ready (the sim is already the authority).
- **`net/` is a *decorator* over `sim/`, not woven through it.** In single-player it does nothing but "authority = local." This physical separation is what makes the netcode retrofit additive instead of invasive.
- **`view/` is downstream-only.** Any gameplay-relevant number a HUD shows is a *read* of sim state. If a designer wants the radar to show enemy blips, the radar reads the client's *interest set* — which is exactly the set the net layer decided this client may see. Fog of war and netcode interest are the same data (see Pattern 3).
- **`commands/` is the wire format.** Keep commands small, flat, and serialization-friendly from day one (ints/enums/fixed vectors, no object refs). You are authoring the network protocol before you have a network.
- **`meta/` has a different lifecycle** (menus, Steam, matchmaking) and must not be entangled with the match sim — a match should be startable in a test with zero Steam/lobby dependencies.

---

## Architectural Patterns

### Pattern 1: Fixed-tick sim / interpolated render (sim-render separation)

**What:** The sim advances in fixed 60 Hz steps and owns all state. Rendering runs at the display refresh rate and *interpolates* between the two latest sim states. Godot gives you the split natively: `_physics_process()` is the fixed timestep (default 60 Hz via `Engine.physics_ticks_per_second`), `_process()` is the render frame. Godot 4.x also has built-in **physics interpolation** (2D long-standing; **3D added in 4.3**) that smooths `Node3D` transforms between physics ticks — enable via *Project Settings → Physics → Common → Physics Interpolation*. For network-driven entities, netfox's `TickInterpolator` does the equivalent between network ticks.
**When to use:** Always, from stage 1. This is non-negotiable for a game that will be networked.
**Trade-offs:** Costs discipline — you must never read/write gameplay state in `_process()`, and any "snap" (teleport, respawn) needs a `reset_physics_interpolation()` call to avoid a one-frame smear. In return you get framerate-independent physics feel (critical: the reference machine is a GTX 1060 at 60 fps, but the dev machine is a 5090 — without this split the tank feel would differ between them) *and* the exact substrate netcode needs.

```gdscript
# sim owns state and steps at fixed rate; view only reads + interpolates
func _physics_process(_d):        # 60 Hz fixed — authoritative
    sim.advance(command_bus.drain())
func _process(_d):                 # display Hz — visual only
    var a := Engine.get_physics_interpolation_fraction()
    tank_mesh.transform = prev_state.lerp(sim.tank.state, a)   # never writes sim
```

### Pattern 2: Input → Command → apply-on-tick (the network-ready mutation path)

**What:** Input handlers translate raw input into serializable command objects and push them onto the bus. The sim drains and applies them on the tick. State is *never* mutated directly from an input callback. This is the Command pattern, and serializable commands are precisely "the player's input, pushed to another machine, and replayed" — the crucial primitive of networked play.
**When to use:** Every state-changing action, from stage 1, including single-player. Driving, firing, ejecting, quick-menu orders, and every commander action.
**Trade-offs:** One layer of indirection (a command type per action). Enormous payoff: commands are the wire protocol, the replay format, the AI's output, and the anti-cheat validation surface — all at once.

```gdscript
# BAD (welds state to input, un-networkable): tank.throttle = Input.get_axis(...)
# GOOD: emit a command; sim applies it authoritatively on the tick
func _gather_input():
    command_bus.submit(DriveCmd.new(actor_id, Input.get_axis("brake","thrust"), steer))
```

### Pattern 3: Interest management = fog of war = anti-cheat (one system, three wins)

**What:** The server sends each client only the entities it can currently perceive (radar/sensor range, LOS, active drone/scan). Godot's `MultiplayerSynchronizer` supports this natively: set `public_visibility = false`, then grant per-peer visibility with `set_visibility_for(peer_id, true)` (or dynamic `add_visibility_filter()` / `update_visibility()`); `MultiplayerSpawner` respects it so unseen units aren't even spawned on that client.
**When to use:** The moment there are units + more than 2 players (i.e., the 5v5 flagship). For 1v1 it's a bandwidth nicety; for 5v5 it's mandatory.
**Trade-offs:** You must recompute visibility sets as sensors move (cheap at ~100-200 units). The payoff is threefold and unique to this genre:
- **Bandwidth:** each client only pays for what it sees.
- **Fog of war for free:** the client literally does not have data for units it shouldn't see — the game-design fog and the network interest set are the *same* data structure.
- **Strongest possible anti-cheat:** maphack/wallhack become impossible because the cheating client never receives the hidden data. This directly serves the F2P anti-cheat posture.
- **Diegetic drone/jamming falls out naturally:** launching the command drone = a temporary wide visibility grant; shooting the drone down or jamming it = revoking that grant. The headline "drone view" feature and the netcode interest system are the same lever.

### Pattern 4: Custom kinematic hover controller (not RigidBody) for the tank

**What:** Author the tank's movement as an explicit, hand-integrated velocity/attitude model over terrain raycasts (`CharacterBody3D` or manual integration), **not** as a `RigidBody3D` handed to the physics solver.
**When to use:** The player tank and all hover units, from stage 1.
**Trade-offs:** More authored code than "add a RigidBody and push it." Three decisive reasons this is correct here:
1. **Feel is a transfer function, not an emergent property.** BZ's signature floaty-momentum / terrain-hugging / nose-pitch-over-crests feel is a specific input→velocity curve you *tune*, not something you coax out of a rigid-body solver.
2. **Prediction re-runs this code.** netfox rollback re-simulates the predicted entity each correction; the movement must be cheap and reproducible. A hand-rolled integrator is; the Jolt/Godot solver is a comparatively opaque, non-deterministic black box.
3. **Reconciliation is trivial** when movement is your own arithmetic — you can re-apply inputs from a corrected state. This is much harder when a third-party solver owns the transform.

### Pattern 5: Server-authoritative state replication — NOT deterministic lockstep

**What:** The server (listen-server host at launch) runs the one true sim. Clients send inputs/commands; the server simulates and streams interest-managed snapshots back. Clients predict *only their own tank* and interpolate everything else. This is the FPS/hybrid model (Source-style), **not** the classic RTS lockstep model (where every client re-simulates identically from shared inputs).
**When to use:** This game. Decisively.
**Trade-offs vs. lockstep:** Lockstep is bandwidth-cheap and scales to thousands of units, but **requires bit-exact cross-machine determinism** — and Godot cannot provide it. Verified: Godot's default physics is **Jolt** (4.4+), which is deterministic only *within one identical binary*; **Godot-Jolt makes no cross-platform/cross-version determinism guarantee**, and this game ships on **both Windows and Linux**, so cross-platform lockstep is off the table without a fixed-point custom physics rewrite (a huge cost, and a rabbit hole for a solo/AI team). Server-authoritative replication sidesteps determinism entirely (divergence is corrected by reconciliation), gives the responsive FPS feel the tank pillar demands (lockstep adds input latency that would wreck the driving feel), and *is* the anti-cheat posture the F2P requirement asks for. The cost is higher bandwidth than lockstep — but at ~100-200 units this is well within budget (see Scaling), so you pay a cost you can easily afford to avoid a cost (determinism) you cannot.

### Pattern 6: Hierarchical command chain (human and AI share it)

**What:** Strategy → Squad order → Unit tactics, as three layers. A human 5v5 commander sits at the top (strategy); captains issue squad orders to their assigned squads; individual unit AI executes tactics (steering, targeting, flank/retreat). The **AI commander occupies the exact same top slot** and emits the same squad-order/build/move commands. This hierarchical Manager→Subordinate structure is the standard, validated approach for squad-based RTS AI.
**When to use:** As soon as units exist (stage 4-5).
**Trade-offs:** You must define a clean squad-order vocabulary early. Payoff: the AI commander, the 1v1 drone commander, and the 5v5 commander are one system with different drivers; unit tactical AI is written once and serves all of them.

---

## Data Flow

### Command → Sim → State → View flow (one tick)

```
[Input / AI / mission trigger]
        │  (produce serializable command)
        ▼
   COMMAND BUS  ──────────────►  [MP only: ship own commands to server]
        │  (drained on fixed tick)
        ▼
   AUTHORITY check ── reject invalid ──►  (anti-cheat surface)
        │
        ▼
   SIM CORE advance(tick)  →  mutate authoritative state  (seeded RNG)
        │
        ├──────────────► [MP only: interest-managed snapshot → each client]
        │                          │
        ▼                          ▼
  [Host client]            [Remote client]
  read state directly    reconcile own tank / interpolate others
        │                          │
        └──────────┬───────────────┘
                   ▼
          VIEW: interpolate → render · HUD reads · barks · radar (= interest set)
```

### Prediction / reconciliation flow (player tank, MP)

```
Client tick N:  apply local input → predict own tank forward → render immediately (no wait)
                also send input(N) to server
Server tick N:  apply all clients' inputs → authoritative state(N) → snapshot back
Client later:   receive authoritative state(N). Compare to predicted(N).
                if diverged → snap to authoritative, re-apply inputs N..now → resmooth
```
netfox's `RollbackSynchronizer` implements this loop; you supply a `_rollback_tick(input, state)` for the tank. Remote tanks and all units use `StateSynchronizer`/`MultiplayerSynchronizer` + `TickInterpolator` (interpolated, never predicted).

### State ownership (who is the source of truth)

```
Authoritative (sim):   positions, velocities, health, ammo, scrap, pilots,
                       build progress, unit orders, RNG, win/loss
Derived / view-only:   interpolated mesh transforms, HUD readouts, camera,
                       audio, particle FX, radar blips (from interest set)
Per-client (net):      interest/visibility set, prediction buffers, input history
Out-of-match (meta):   Steam inventory/skins, MMR, lobby state, campaign save
```
Rule: if losing it mid-match would desync players, it is authoritative and lives in `sim/`. If it only affects how one screen looks, it is view-only and must not exist in `sim/`.

---

## Scaling Considerations

The relevant axis is **entities-per-match** and **peers-per-match**, not MMO population.

| Scale | Architecture posture |
|-------|----------------------|
| **Solo / 1v1 (1-2 peers, tens of units)** | Trivial. Listen-server host = one peer. Interest management optional. Full sim on the host; the other client predicts its tank + interpolates. This is the daily-driver test config. |
| **5v5 flagship (10 peers, ~100-200 units)** | The real target. Sim at 60 Hz; **network send at 20-30 Hz** with delta compression + interest management. Reference RTS budgets (8 players × 200 units × 30 Hz × ~30 B/command) confirm this class is tractable; server-authoritative shooters routinely sync hundreds of entities. 10 peers is *far* inside Godot high-level MP's comfort zone. |
| **Many concurrent matches** | Scale by spawning **more match instances**, never by cramming matches into one server process. A third-party (Rivet) test reports Godot high-level MP gets flaky above ~40 concurrent connections *per server instance* — irrelevant to a 2-10 peer match, but a hard rule: **one authority per match; do not multiplex matches in one Godot server process.** |

### Scaling priorities (what breaks first, how to fix)

1. **First bottleneck — CPU of the authoritative sim at ~200 units on a GTX-1060-class host (listen-server).** The host runs sim + its own client. Fix in order: (a) keep unit AI cheap (behavior trees ticked at reduced rate / time-sliced, not every unit every frame); (b) spatial partitioning for target/collision queries; (c) if profiling still fails the perf-budget test, port only the proven hot loops (unit AI batch, pathfinding) to C# — do **not** rewrite the whole game; (d) last resort, a headless dedicated instance as the authority so the host isn't paying client render + full sim simultaneously.
2. **Second bottleneck — upstream bandwidth from the host to 9 clients.** Fix with interest management (Pattern 3) first (biggest win — most units are out of most players' sensor range at any moment), then delta-compress snapshots, then quantize (positions/rotations to low-bit fixed), then lower network send rate to 20 Hz and lean harder on interpolation.
3. **Third bottleneck — host authority / competitive integrity.** The listen-server host is authoritative and could, in principle, cheat. Acceptable for casual/launch; for ranked, move authority to a neutral headless instance. Defer, but keep the seam (authority already lives in `net/`, so this is a deployment change, not a code rewrite).

---

## Build Order (dependency-ordered; each stage playable + testable)

Ordered so every stage produces a playable build and green tests, dependencies flow forward, and the two feel pillars (tank, commander-in-cockpit) come early where the human feel-gate matters most. **Netcode is stage 7** — deliberately late — because stages 0-6 make it a bolt-on, not a rewrite.

| Stage | Delivers (playable) | Depends on | MP-readiness enforced here |
|-------|---------------------|-----------|----------------------------|
| **0. Sim skeleton** | Headless fixed-tick SimWorld + command bus + seeded RNG; runs a scripted command stream under `godot --headless`; golden-replay harness green | — | **ALL THREE SEAMS** (sim/view split, input→command, authority field). This stage exists *only* to establish them. |
| **1. Tank feel** | Drive one hovertank in a test map; cockpit + phosphor HUD + camera; interpolated render (feel pillar #1) | 0 | Movement is a sim system driven by `DriveCmd`; view only reads. Custom kinematic controller (Pattern 4). |
| **2. Combat + pilot** | Weapons/damage, projectiles, eject → on-foot sniper → snipe-and-hijack (feel pillar #3) | 1 | Hijack = authority transfer of a tank entity — proves the authority model early. |
| **3. Economy + build** | Recycler→geyser deploy, factory, turrets; scrap + pilots counters (feel pillar #2) | 1 | Integer economy = perfect golden-replay fodder. |
| **4. Units + squad orders** | Buildable units; quick-command menu (Follow/Attack/Defend/Hunt/Repair/Recycle) usable while driving; unit tactical AI + barks | 3 | Squad-order command vocabulary locked (shared later by AI + 5v5). |
| **5. AI commander + Instant Action** | Skirmish vs AI commander — **first complete solo loop** | 4 | AI commander = a command source; validates the uniform-command-source principle. |
| **6. Mini-campaign** | 3-5 missions (drive→fight→snipe→build→command), radio chatter, debrief | 5 | Mission script = another command source + triggers. |
| **7. NETCODE ACTIVATION → 1v1** | Flip authority to server; netfox prediction on own tank; interest-managed unit sync; command relay for the drone commander; ENet transport; playable 1v1 | 0-6 | **The retrofit. De-risked by stages 0-6.** Highest-risk integration — see below. |
| **8. Drone view + 1v1 polish** | Diegetic command drone (killable/jammable = interest grant/revoke); 1v1 shippable | 7 | Drone = dynamic visibility grant — reuses Pattern 3. |
| **9. 5v5 commander mode (FLAGSHIP)** | Dedicated top-down commander seat + 4 captains; bots fill empty seats; scales interest mgmt to 10 peers/200 units | 7,8 | Second-highest-risk integration — see below. |
| **10. Steam + F2P shell** | SteamMultiplayerPeer over SDR relay; lobbies/matchmaking; Steam inventory/skins/microtxn; anti-cheat + auth | 9 | Transport swap (ENet→Steam) is isolated in `net/`; skins are cosmetic view data only. |

### Where the riskiest integrations live (call these out to the roadmap)

- **RISK #1 — Netcode retrofit (stage 7).** The historical project-killer. Fully mitigated *only if* stages 0-6 hold the three seams with discipline. Buy down the risk continuously: from stage 0, run a "single-player = 1-peer listen server" CI job so the netcode code path is never dark. Add a `netsim/` test (synthetic latency/loss) the moment prediction exists. If any stage 1-6 leaks gameplay state into `view/` or mutates state outside a command, fix it *then*, not at stage 7.
- **RISK #2 — 5v5 commander UI + scale (stage 9).** Two risks stacked: (a) a genuinely novel UI (one human as the entire RTS layer feeding 4 driving captains) with no prior art at this scale; (b) the first time interest management + bandwidth face 10 peers × ~200 units. Mitigate by building the commander *command API* at stage 4 (shared with quick-menus) and prototyping the top-down seat against a *bot-filled* match well before real 5v5 population exists.
- **RISK #3 — AI commander (stage 5).** Strategic AI is open-ended. Mitigate with the hierarchy (Pattern 6): a modest scripted/utility strategy layer emitting the same squad orders humans use is enough for v1 skirmish and mini-campaign; it does not need to be world-class, and it is fully headless-testable.

### Enforced from day 1 vs. deferred

**Enforced from day 1 (the seams — cheap now, a rewrite later):**
- Sim/view separation (gameplay state only in `sim/`).
- Input→Command indirection (every mutation via a serializable command on a fixed tick).
- Authority as a first-class field (single-player = local).
- Fixed-tick sim, seeded/centralized RNG, no wall-clock in sim, custom kinematic tank (reproducibility-friendly).
- Flat, serialization-ready command types (you're authoring the protocol before the network).

**Deferred (additive later; seams already present):**
- Real transport (ENet then Steam SDR).
- Client prediction/reconciliation on the tank (netfox `RollbackSynchronizer`).
- Interest management / snapshot delta on units (`MultiplayerSynchronizer` visibility).
- Steam inventory/skins, lobbies/matchmaking, anti-cheat hardening, dedicated-server authority option.

---

## Testability Architecture

Every phase must ship green automated tests; the architecture above makes each tier cheap because the sim is headless and command-driven.

| Test tier | What it does | How (verified tooling) |
|-----------|--------------|------------------------|
| **Unit** | System step-functions in isolation (damage math, economy accounting, build state machine) | GdUnit4 or GUT; pure sim functions, no scene needed |
| **Scenario (headless sim)** | Spin up a SimWorld, feed a command stream, assert end-state (e.g., "recycler at geyser → factory in N ticks", "sniper kills pilot → tank ownership transfers") | `godot --headless --display-driver headless --audio-driver Dummy`; GdUnit4/GUT CLI produce JUnit XML for CI |
| **Golden replay** | Record `{seed + ordered command stream}`; replay; assert a hash of key state. **Caveat:** Godot/Jolt physics is not bit-deterministic cross-platform. Two mitigations: (a) keep replay assertions on the *deterministic-by-construction* state — integer economy/pilots/health, discrete build/order events — exactly, and on positions within a *tolerance*; (b) pin the exact Godot version and run replays same-platform in CI. The custom kinematic tank (Pattern 4) is far more reproducible than RigidBody would be, widening what you can assert exactly | Command-stream capture + replay harness; version-pinned CI runner |
| **Net-sim** | Prediction/reconciliation and interest correctness under synthetic latency + packet loss; assert clients converge, no desync, interest sets exclude unseen units | netfox debugging tools + injected artificial latency/loss on the transport; run two headless peers in one CI job |
| **Perf budget** | Assert sim tick time, frame time, and per-client bandwidth stay under budget for the worst case (10 peers, ~200 units) on the reference tier (GTX-1060-class), not the dev 5090 | Instrument tick/frame/byte counters; fail the build if over budget — this is how small teams keep 60 fps promises honest |

**Testability golden rule:** because a match is `{seed + command stream}`, *any* bug found in a live match can be captured as a replay and dropped straight into `tests/replay/` as a regression. That single property — a direct consequence of the command-bus architecture — is what lets a solo/AI team ship confidently.

---

## Anti-Patterns

### Anti-Pattern 1: "Single-player now, networking later" as separate code paths
**What people do:** Build the game mutating scene-node state directly from input, planning to "add multiplayer" once it's fun.
**Why it's wrong:** Gameplay state ends up welded into nodes and `_process()`; there is no authority concept and no command layer. "Adding multiplayer" becomes rewriting the game — the documented #1 killer of MP-later projects.
**Do this instead:** Single-player is the `n=1` peer case of the server-authoritative sim. Build the three seams (Pattern 1, 2, and authority) on day 0; the network is additive.

### Anti-Pattern 2: Reaching for deterministic lockstep to sync 200 units cheaply
**What people do:** Copy the classic RTS lockstep model (send only inputs, every client re-simulates) to save bandwidth.
**Why it's wrong:** It requires bit-exact cross-machine determinism. Godot's Jolt/Godot-Jolt physics is **not** cross-platform/cross-version deterministic, and this game ships Windows + Linux. Lockstep also adds command latency that would ruin the responsive tank-driving feel pillar.
**Do this instead:** Server-authoritative state replication with client prediction for the tank + interest-managed snapshots for units. At ~200 units the bandwidth cost is affordable; you buy your way out of the determinism trap.

### Anti-Pattern 3: RigidBody3D for the hovertank
**What people do:** Attach a `RigidBody3D`, apply forces, and hope the float feels right.
**Why it's wrong:** The signature BZ feel is a hand-tuned transfer function, not emergent solver behavior; and the opaque, non-deterministic solver is painful to predict/reconcile during netcode.
**Do this instead:** A custom kinematic hover integrator over raycasts (Pattern 4) — tunable feel, cheap and reproducible re-simulation.

### Anti-Pattern 4: HUD/UI or AI reading or writing gameplay state directly
**What people do:** Let the cockpit HUD compute damage, or let the AI mutate unit positions directly.
**Why it's wrong:** Breaks the authority boundary; the HUD desyncs from the server truth, and the AI becomes un-networkable and un-testable.
**Do this instead:** HUD *reads* sim state (specifically the client's interest set). AI *emits commands* into the bus like any other actor. Everything mutates through the one command path.

### Anti-Pattern 5: Bolting Steam/lobby/matchmaking into the match sim
**What people do:** Sprinkle Steamworks and lobby calls through gameplay code.
**Why it's wrong:** You can't start a match in a headless test without Steam; meta churn destabilizes the sim.
**Do this instead:** `meta/` is a separate lifecycle. A match starts from a plain config; transport (ENet vs Steam) is a swappable `net/` implementation.

### Anti-Pattern 6: Multiplexing many matches into one Godot server process
**What people do:** Try to host dozens of matches in a single server instance to save on process count.
**Why it's wrong:** Godot high-level MP shows connection instability above ~40 concurrent connections per instance; one authority juggling many matches is a fragility and blast-radius problem.
**Do this instead:** One authority per match. Scale by spawning more instances. At launch, listen-server + Steam SDR relay means most matches need no server fleet at all.

---

## Integration Points

### External Services

| Service | Integration Pattern | Notes |
|---------|---------------------|-------|
| **Steam Datagram Relay (SDR)** | `SteamMultiplayerPeer` (GodotSteam) as the shipping transport | NAT traversal + relay fallback, hides player IPs (DoS protection), works P2P and for dedicated. Enables the "no server fleet at launch" budget: listen-server host over the relay. Verified: SDR carries P2P *and* dedicated traffic; relay auto-falls-back when direct/NAT-traversal fails. |
| **Steam Inventory / Microtransactions** | `meta/steam_inventory.gd` via Steamworks | Cosmetic skins only (tank/drone/HUD themes). Skins are *view-layer data* keyed by entity — must never touch sim/authority (no pay-to-win, and keeps skins out of golden replays). |
| **Steam Auth / VAC / anti-cheat** | Session tickets for identity; VAC where applicable | Primary anti-cheat is already the architecture: inputs-only from clients + server authority + interest management (no hidden data reaches cheaters). Steam auth adds identity; VAC/telemetry adds post-hoc detection. |
| **ENet (dev/LAN)** | `ENetMultiplayerPeer` | Default transport for development, CI net-sim, and LAN. The Steam transport is a drop-in swap behind the same `net/` interface. |

### Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| Command source ↔ command bus | One-way submit (serializable command) | Every actor (human, AI, mission) uses this identical door |
| Command bus ↔ sim core | Drain-on-tick | Only mutation path into authoritative state |
| Sim core ↔ net layer | Net *reads* sim state to snapshot; *validates+applies* inbound commands via authority | Net decorates the sim; sim has zero knowledge of net |
| Sim core ↔ view layer | View reads state only (interpolated) | Strictly one-way, downward; enforce with folder/dependency direction |
| Net layer ↔ view layer | View reads the client's interest set (= radar/fog) | The only place view and net meet; keeps fog and netcode unified |
| Match sim ↔ meta services | Match starts from a plain config; results reported out | Decoupled lifecycles — match must be startable with no Steam/lobby present (headless testability) |

---

## Engine Note (Godot 4.x validation for this architecture)

Godot 4.x supports this architecture with off-the-shelf primitives, with two caveats the roadmap must respect:

- **Supports natively (HIGH confidence):** fixed-tick `_physics_process` + 3D physics interpolation (4.3+) for sim/render split; `SceneMultiplayer` with `@rpc`, `MultiplayerSpawner`, and `MultiplayerSynchronizer` (including `public_visibility=false` + `set_visibility_for()` interest management); `--headless` for CI; ENet transport built-in; GodotSteam for SDR.
- **Caveat 1 — no built-in prediction/rollback (HIGH):** Godot has *no* client-side prediction or rollback. Use **netfox** (`RollbackSynchronizer`, `StateSynchronizer`, `TickInterpolator`, `NetworkTime`) — MIT, Godot 4.x, shipping on commercial Steam titles, actively maintained (v1.35.x, late 2025). This is a load-bearing dependency for the tank prediction; validate it early (a prototype in stage 7, ideally a spike during stage 1).
- **Caveat 2 — physics is not cross-platform deterministic (HIGH):** Jolt (default 4.4+) is deterministic only within one identical binary; Godot-Jolt guarantees nothing cross-platform/cross-version. This is *why* the netcode is server-authoritative (not lockstep) and why golden replays must be version-pinned + tolerance-based on physics state. Do not architect anything on an assumption of cross-machine determinism.
- **Language (defer to STACK.md):** GDScript-first is recommended for AI-legibility, netfox alignment, and solo velocity; keep C# as a targeted escape hatch for proven hot loops (unit AI, pathfinding) only if perf-budget tests fail. The sim/command boundary is language-agnostic either way.

---

## Sources

**Godot networking primitives (HIGH):**
- MultiplayerSynchronizer — https://docs.godotengine.org/en/stable/classes/class_multiplayersynchronizer.html
- Interest management with MultiplayerSynchronizer — https://www.somethinglikegames.de/en/blog/2023/interest-management-with-multiplayersynchronizer/
- Godot networking classes (SceneMultiplayer, MultiplayerSpawner) via Context7 `/godotengine/godot-docs`
- Physics interpolation — https://docs.godotengine.org/en/stable/tutorials/physics/interpolation/using_physics_interpolation.html

**Prediction / netcode toolkit (HIGH–MEDIUM):**
- netfox — https://github.com/foxssake/netfox and https://foxssake.github.io/netfox/latest/
- Godot Rollback Netcode (Snopek) — https://store.godotengine.org/asset/snopek-games/godot-rollback-netcode/
- Godot 4 Multiplayer best practices/benchmarks (Ziva; ~40-CCU/instance third-party datapoint) — https://ziva.sh/blogs/godot-multiplayer

**Determinism (HIGH):**
- Godot-Jolt determinism discussion — https://github.com/godot-jolt/godot-jolt/discussions/548
- Klotho (deterministic FP64 alternative, shows the cost of the lockstep path) — https://github.com/xpTURN/Klotho
- Godot Jolt 4.6 migration/benchmarks — https://www.strayspark.studio/blog/godot-46-jolt-physics-migration-guide

**Netcode models / bandwidth budgets (MEDIUM):**
- Source Multiplayer Networking — https://developer.valvesoftware.com/wiki/Source_Multiplayer_Networking
- Snapshot interpolation (SnapNet) — https://snapnet.dev/blog/netcode-architectures-part-3-snapshot-interpolation/
- RTS 1000-unit bandwidth devlog — https://www.gamedev.net/blogs/entry/2274436-rts-devlog-6-1000-units-bandwidth/
- Lockstep as RTS standard — https://www.socratopia.app/library/math-for-game-devs-en/chapter-30
- Command pattern (serializable inputs as netcode primitive) — https://gameprogrammingpatterns.com/command.html
- Choosing a network model — https://mas-bandwidth.com/choosing-the-right-network-model-for-your-multiplayer-game/

**Single-player-first → MP retrofit (MEDIUM):**
- Design for arbitrary command sources / send inputs not state — https://www.gamedev.net/forums/topic/699563-code-design-for-multi-single-player/
- Building a multiplayer RTS (authority model) — https://www.gamebreaking.com/posts/building-multiplayer-rts-in-unreal

**Steam transport / relay (HIGH):**
- Steam Datagram Relay — https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay
- GodotSteam Networking Sockets — https://godotsteam.com/classes/networking_sockets/

**Headless testing / CI (HIGH):**
- GdUnit4 — https://github.com/godot-gdunit-labs/gdUnit4
- CI-tested GUT for Godot 4 — https://medium.com/@kpicaza/ci-tested-gut-for-godot-4-fast-green-and-reliable-c56f16cde73d
- Run automated tests on CI — https://saltares.com/run-automated-tests-for-your-godot-game-on-ci/

**Hybrid FPS/RTS reference (MEDIUM):**
- Hybrid FPS/RTS design + hierarchical squad AI (Manager→Subordinate) — search corpus incl. Silica/Battlezone comparisons and RTS-micro AI literature

---
*Architecture research for: multiplayer-ready hybrid FPS/RTS hovertank game (Godot 4.x, single-player-first, server-authoritative)*
*Researched: 2026-07-11*
