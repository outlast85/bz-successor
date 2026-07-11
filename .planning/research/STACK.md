# Stack Research

**Domain:** Free-to-play 3D multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 spiritual successor), Steam / Windows + Linux, built end-to-end by AI agents for a solo non-coder founder
**Researched:** 2026-07-11
**Confidence:** HIGH (engine + Steam + testing), MEDIUM (netcode turnkey-ness, genre-precedent risk)

---

## TL;DR — The Engine Decision

**WINNER: Godot 4.7 (GDScript-first, C# for hot paths).**

The unusual, decisive criterion for this project is **AI-agent legibility**: Claude writes and diffs 100% of the code. Godot stores scenes (`.tscn`), resources (`.tres`), and scripts (`.gd`) as clean, line-diffable **text**. Unreal stores nearly everything (Blueprints, materials, levels, UI) as **binary `.uasset`** — an AI agent with filesystem access literally cannot read or diff it, which disqualifies Unreal for this workflow. Unity is text (Force Text YAML) but its scene/prefab files are GUID-heavy and merge-hostile, meaningfully less AI-clean than Godot.

Godot also uniquely satisfies every hard constraint at once: MIT license (zero fees, zero royalties — ideal for F2P), first-class Linux dev + Windows/Linux export, headless CI test mode, a mature Steam integration (GodotSteam 4.20 with a dedicated Godot 4.7 build) covering inventory/skins + relay networking, and a proven client-prediction netcode addon (Netfox).

**Runner-up: Unity 6.x** — it has the genre precedent (Silica and Executive Assault 2, the two closest commander+soldier hybrids, both ship on Unity) and turnkey netcode. It loses on F2P licensing economics/trust and AI-legibility, not on capability.

**The one honest risk:** no FPS/RTS hybrid or large-scale 3D multiplayer shooter has *shipped* on Godot yet. Road to Vostok (3D survival FPS, Unity→Godot port, Steam Early Access 2026) proves 3D-shooter scale, but the specific "10 players + hundreds of networked units, server-authoritative" workload is unproven on Godot and must be de-risked with an early net-sync spike (see Roadmap Implications).

---

## Engine Decision (the #1 deliverable)

### Criteria scoring for THIS project

Weighted for an AI-agent-driven, F2P, solo-non-coder, Linux-dev, server-authoritative hybrid shooter. Scale: ✅ strong / ⚠️ workable-with-caveats / ❌ blocker.

| Criterion (weight) | **Godot 4.7** | Unity 6.x | Unreal 5.7 | Bevy 0.18 |
|---|---|---|---|---|
| **(a) AI-agent legibility** — text scenes/scripts agents can write & diff (HIGHEST) | ✅ `.tscn`/`.tres`/`.gd` clean text | ⚠️ YAML text but GUID/merge-hostile | ❌ binary `.uasset` — agent can't read it | ✅ pure Rust code, zero binary |
| **(b) Server-authoritative client-prediction netcode** | ⚠️ built-in HLN + Netfox (assemble-it) | ✅ NGO/Fishnet/Mirror/Photon (turnkey) | ✅ best-in-class replication | ⚠️ Lightyear/replicon (more plumbing) |
| **(c) Headless/CLI test + CI** | ✅ `--headless` + gdUnit4 + GH Action | ✅ Unity Test Framework + CI | ⚠️ possible but heavy | ✅ `cargo test`, native |
| **(d) Free/open licensing for F2P commercial** | ✅ MIT, $0, no royalty | ⚠️ Personal free to $200k rev, then Pro $2,200/yr | ⚠️ 5% royalty after $1M | ✅ MIT/Apache, $0 |
| **(e) Linux dev + Win/Linux export** | ✅ first-class both | ✅ works, Linux editor less loved | ⚠️ Linux dev second-class | ✅ native |
| **(f) Steam integration (skins/inventory + relay)** | ✅ GodotSteam 4.20 (4.7 build) | ✅ Steamworks.NET/Facepunch | ✅ Online Subsystem Steam | ⚠️ steamworks-rs (DIY) |
| **(g) Proven shipped 3D MP games of this scale** | ⚠️ 3D FPS yes (RtVostok); hybrid/large-MP no | ✅ Silica, EA2, thousands | ✅ AAA proven | ❌ none at scale |
| Solo/non-coder + AI iteration speed | ✅ GDScript hot-reload, small surface | ⚠️ larger surface | ❌ C++/BP + long builds | ⚠️ Rust borrow-checker + 0.x churn |

**Godot wins the two criteria that matter most for THIS project (a and d) outright, ties or is workable on the rest, and only trails on (b) turnkey-ness and (g) genre precedent — both mitigable.** Unreal is eliminated by (a). Bevy is the "AI-purist" pick but eliminated by (g) + 0.x breaking-change churn + Rust being the least-reliable language for an AI to write at this complexity for a non-coder to trust.

### Why Godot wins — rationale

1. **AI-legibility is the project's spine, and Godot is built from text.** Every scene, resource, and script is a diffable text file. Claude can author a whole level, wire signals, and change a node tree via file edits the human never has to open an editor to review. This is the single highest-leverage property for an AI-orchestrated codebase, and it is the exact property Unreal lacks. (Verified: Unreal's own community documents that an "AI agent with filesystem access can't read any of" the binary `.uasset` content; Unity's Force-Text and Godot's text formats are cited as "the biggest gap in AI-assisted game development.")

2. **F2P economics and freedom.** MIT license means $0 up front, $0 per-seat, $0 royalty, forever — the correct posture for a free-to-play game whose revenue is uncertain and whose owner is cost-conscious. No licensing-trust risk (the reason Road to Vostok and many others left Unity). No revenue ceiling to track.

3. **The whole shipping toolchain exists and is current (2026).** GodotSteam 4.20 ships a dedicated **Godot 4.7** build with Steam Inventory (skins), Microtransactions, and Steam Networking Sockets (relay). Netfox v1.35.3 provides client prediction + reconciliation + interpolation. gdUnit4 provides headless CI with an official GitHub Action. Sentry's official Godot SDK (1.6.0) provides free crash reporting. None of this is speculative — all verified live this month.

4. **Linux-native.** The dev machine is Linux (RTX 5090). Godot's editor, export templates, and CI are first-class on Linux; Windows + Linux desktop exports are a checkbox each. This is friction-free where Unity/Unreal add papercuts.

### Runner-up: Unity 6.x — and precisely why not

Unity is the genre's incumbent: **Silica** (commander can possess any friendly unit for instant FPS control — nearly identical to this project's commander+captains) and **Executive Assault 2** (CEO tactician + soldier co-op) both ship on Unity, and Unity's netcode (Netcode for GameObjects, Fishnet, Mirror, Photon Fusion) is genuinely turnkey for server-authoritative prediction. C# is highly AI-writable.

**Why not, for this project specifically:**
- **AI-legibility gap:** Unity scenes/prefabs are YAML text but riddled with GUID references and are notoriously merge- and diff-hostile — an AI editing them blind is far more error-prone than editing Godot's clean `.tscn`.
- **F2P licensing/trust:** Personal is free only to $200k revenue/funding, then Unity Pro is $2,200/yr per seat; the 2023 runtime-fee episode is the direct reason multiple devs (incl. Road to Vostok) migrated off. For a free/open, cost-conscious, revenue-uncertain F2P game, a closed engine with a revenue ceiling and a trust history is the wrong foundation.
- **Philosophical fit:** a solo AI-orchestration workflow wants a fully inspectable, forkable, text-native engine.

Unity remains the correct fallback if the genre-precedent risk (below) ever materializes as a blocker.

### What would change the verdict

- **If AI-agent-driven dev were removed from the constraints** → Unity moves ahead on genre precedent + turnkey netcode.
- **If the early net-sync spike shows Godot cannot sustain 10 players + hundreds of authoritative units at the GTX 1060 / 60fps bar** even with MultiMesh + C# hot paths → switch the runner-up (Unity 6 + Fishnet) in before deep investment. This is the single verdict-flipping technical risk; test it in an early phase.
- **If the project needed AAA-scale environmental fidelity** → Unreal's rendering pulls ahead, but the binary-asset wall still makes it a poor fit for AI-driven dev; you'd accept a human-in-the-loop editor workflow.

### Dark horses — surveyed and dismissed (with current 2026 status)

| Engine | Status 2026 | Why not for this project |
|---|---|---|
| **Bevy 0.18** (Rust, ECS) | 0.18 shipped Mar 2026; Lightyear/bevy_replicon give server-auth + prediction + rollback | Maximally AI-legible (pure code) but **0.x breaking changes every release**, no mature editor, **zero shipped 3D MP games at this scale**, and Rust is the hardest target for reliable AI codegen a non-coder must trust. High-risk. |
| **Flax 1.x** (C#/C++) | Modern, performance-oriented, gaining interest | Immature plugin ecosystem, no Steam/MP indie proof, tiny community → no addon safety net for an AI to lean on. |
| **Stride** (C#, OSS) | Renders well, active-ish | Tiny community, no notable shipped 3D multiplayer titles, weak Steam story. |
| **O3DE** (C++, OSS) | Cloud-multiplayer/live-service focus | AAA-oriented, heavy, C++, not solo-friendly; overkill and slow to iterate. |

---

## Recommended Stack

### Core Technologies

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| **Godot Engine** | **4.7** (stable, released 2026-06-18; pin latest **4.7.x**) | Game engine, editor, renderer | Text-native (AI-legible), MIT (F2P-perfect), Linux-first, headless CI, built-in high-level multiplayer. See engine decision above. |
| **GDScript** | Godot 4.7 built-in | Primary gameplay/UI/netcode-glue language | Most AI-legible for Godot patterns, hot-reload, best addon compatibility, smallest surface for a non-coder to trust. |
| **C# (.NET / Godot Mono)** | Godot 4.7 .NET build | Hot simulation paths only | ~Several× faster than GDScript for tight loops; reserve for hundreds-of-units server AI/pathfinding and netcode tick **if the perf gate demands it**. Most game code stays GDScript. |
| **Netfox** | **v1.35.3** (2025-11-23) | Server-authoritative netcode: fixed-tick loop, client-side prediction, server reconciliation, interpolation, lag comp, visibility filtering | The proven Godot addon for exactly this project's netcode model. Assemble-it, not turnkey, but battle-tested. |
| **GodotSteam (GDExtension)** | **4.20** (Codeberg; **Godot 4.7 build**; Steamworks SDK 1.64) | Steam platform: Inventory (skins), Microtransactions, Networking Sockets (relay), Stats/Achievements, Cloud, Rich Presence | Complete Steamworks coverage incl. F2P skin store + relay transport. Actively maintained. |
| **Steam Datagram Relay (SDR)** via GodotSteam Networking Sockets | Steamworks SDK 1.64 | Shipping-grade NAT traversal + relay transport; connect by SteamID (hides player IP, DDoS-shielded) | Satisfies the "no server fleet at launch — Steam relay first" constraint at $0 infra. |

> **Version-pinning note:** Godot 4.7 shipped June 2026 (~1 month old at project start). It is the right baseline (GodotSteam already ships a 4.7 build; longest runway before a forced upgrade), **but pin the exact `4.7.x` patch**, upgrade deliberately, and re-run the addon-compat check (GodotSteam / Netfox / gdUnit4) on every bump.

### Supporting Libraries

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| **SteamMultiplayerPeer** (Expl0dingBarrel) | latest for Godot 4.x | Bridges Steam Networking Sockets to Godot's high-level `MultiplayerPeer` API | If you want Godot's `MultiplayerSynchronizer`/RPC to ride directly on Steam relay. (GodotSteam also ships its own MultiplayerPeer — pick one, don't stack both.) |
| **ENetMultiplayerPeer** | Godot 4.7 built-in | UDP transport for LAN/direct-connect + future dedicated servers | LAN/dev testing and the dedicated-server escape hatch if the game earns servers. Use Steam relay as the default online transport. |
| **noray (self-hosted)** | matches Netfox | Alternative NAT-punch relay if ever going non-Steam | Netfox's public noray is **prototype-only** ("not recommended for shipping"). Ship on Steam SDR; self-host noray only if you add a non-Steam client. |
| **Godot Terrain3D** (or built-in `HeightMapShape3D` + custom) | latest for 4.7 | Large heightmap terrain for battlefields | For the big open lunar/canyon maps. Validate perf on GTX 1060 early. |
| **NavigationServer3D** | Godot 4.7 built-in | Unit pathfinding | C++-backed; batch queries for hundreds of units; profile against the perf gate. |

### Development Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| **gdUnit4** (`godot-gdunit-labs/gdUnit4`) | Unit/integration/scene testing; GDScript + C#; mocking; CLI runner; JUnit XML | Primary test framework. Has an **official GitHub Action** (`gdUnit4-action`). Pin to the latest release supporting Godot 4.7. |
| **GUT** (Godot Unit Test) | Pure-GDScript test framework | Simpler alternative to gdUnit4 if you want zero C# in the test toolchain. Proven Godot 4.5.x GH Actions recipe exists (headless warm-up import → headless run, `GODOT_DISABLE_LEAK_CHECKS=1`). |
| **barichello/godot-ci** (Docker) | Headless export builds for Windows Desktop + Linux/X11 in CI | Standard, free. Use `godot --headless --export-release`. `mono-` image tag for C# builds. |
| **GitHub Actions** | CI: run gdUnit4 tests + headless sim + export builds + perf-budget checks | Free tier sufficient. One workflow: import → test (gdUnit4) → net-sim → export. |
| **gdenv** / `.godot-version` file | Pin the exact Godot editor + export-template version | Reproducibility for AI-driven, CI-gated development. Commit the pin. |
| **gd-plug** or git submodules | Pin addon versions (GodotSteam, Netfox, gdUnit4) | Deterministic addon set; upgrade deliberately. |
| **Sentry Godot SDK** | **1.6.0** | Crash reporting (native Win/Mac/Linux crashes + script errors + structured logs); free tier. C++ GDExtension on sentry-native. |
| **Blender** | **4.5 LTS** (4.5.11; supported to Jul 2027) | Low-poly retro-modern modeling → glTF → Godot native import | Blender 5.2 LTS lands Jul 2026 — adopt when addons catch up. glTF import lands as text-friendly Godot scenes. |
| **GameAnalytics Godot SDK** | latest | Free game-focused analytics: retention, progression, monetization funnels | Purpose-built for games, generous free tier. Primary analytics pick. |
| **PostHog** (alt) | free tier (1M events/mo) | General product analytics + feature flags + funnels | Use instead of/alongside GameAnalytics if you want feature-flag-gated rollouts of skins/modes. |

---

## Netcode Approach (dimension 2)

**Model: server-authoritative + client-side prediction & reconciliation for the tank, snapshot interpolation for everything else. NOT deterministic lockstep.**

### Why not lockstep/rollback as the primary model
Deterministic lockstep (and rollback like Snopek's Godot Rollback Netcode) requires a bit-for-bit deterministic simulation. **Godot's built-in physics is not deterministic, and Godot-Jolt explicitly disclaims determinism** (verified). Building a fully deterministic fixed-point sim for a 3D hovertank + hundreds of units is enormous effort for little payoff here, and lockstep scales poorly with many independent units + variable player ping. Reserve rollback for the fighting-game genre, not this.

### Recommended architecture (matches shipped hybrids)
- **The tank (FPS-crisp layer):** client predicts its own hovertank movement locally every input tick and reconciles against authoritative server state (Netfox's `RollbackSynchronizer`/prediction). To keep prediction stable despite non-deterministic physics, implement **hover/drive as kinematic, fixed-tick integration** (manual velocity/thrust math on `CharacterBody3D`-style movement), *not* as rigid-body physics you rely on to replay identically. This gives crisp feel + correctable prediction without needing engine determinism.
- **RTS units (dozens–hundreds):** server-authoritative, simulated on the server, streamed to clients at a **lower update rate** with **client-side interpolation** and **area-of-interest / visibility filtering** (Netfox supports this). This mirrors **Natural Selection 2** (Source-style lag compensation + ~100ms interpolation buffer, deliberately lower tick because of many buildable structures) and the Unity-based **Silica / Executive Assault 2** server-authoritative commander models. None of these use lockstep for the FPS layer.
- **Rendering hundreds of units:** `MultiMesh` (one draw call for thousands) driven from packed arrays — **not** one `CharacterBody3D` per unit (that pipeline collapses at ~50 moving bodies). This is a rendering+sim architecture decision, not just netcode.
- **Transport / NAT / relay:** **Steam Networking Sockets (SDR)** via GodotSteam — NAT hole-punch with Valve relay fallback, connect-by-SteamID (hides IPs, DDoS-shielded), $0 infra. Listen-server/relay-first satisfies the "no server fleet at launch" budget constraint. ENet kept for LAN/dev and as the dedicated-server path later.
- **Anti-cheat posture (F2P):** the real defense is **server authority** (already the plan) + input validation; connect-by-SteamID + VAC is the launch posture. No kernel anti-cheat needed at launch.

**Confidence:** HIGH on the pattern (this is the standard for server-authoritative shooters and matches every shipped analog). MEDIUM on Godot turnkey-ness — Netfox is proven but you assemble prediction + interpolation + Steam transport yourself; the **10-players + hundreds-of-authoritative-units** scale is unproven on Godot and is the thing to spike early.

---

## Testing Stack (dimension 3)

| Layer | Tool / Approach | Notes & caveats |
|---|---|---|
| **Unit tests** | **gdUnit4** (GDScript + C#, mocking, scene tests) or GUT (pure GDScript) | Both run headless via CLI, emit JUnit XML, have GH Actions recipes. gdUnit4 richer; GUT simpler. |
| **Headless simulation tests** | `godot --headless` running game logic with no renderer | Run a match tick loop server-side, assert on economy/unit/command state. Fast, deterministic at the **logic** level. |
| **Net-sim tests** | Netfox network-condition simulation (latency/jitter/loss) | Netfox ships this — assert prediction/reconciliation behaves under lag. |
| **Golden replay / determinism** | Record **command/input streams + game-logic state**, replay at the **logic/command level** — NOT physics-bit-level | ⚠️ **Critical caveat:** Godot physics is not deterministic, so bit-level physics replay will drift. Make it work by: fixed-tick loop (Netfox), **kinematic tank movement** (deterministic integer/float integration you control), and golden-comparing **discrete game state** (positions rounded, economy, unit rosters, command outcomes) rather than raw physics. If hard determinism is ever required, **Godot Rapier** (deterministic) is the documented escape hatch. |
| **Perf-budget gate** | Headless + on-target profiling against **GTX 1060 @ 60fps** | Automate a "N units + M players" perf smoke test; fail CI if frame budget blown. This enforces the PROJECT.md performance bar per phase. |
| **CI** | GitHub Actions: import → gdUnit4 → headless sim/net-sim → export (barichello/godot-ci) | Free tier. Every phase gate runs green-or-blocked, matching the project's per-stage test discipline. |

---

## Supporting Tools (dimension 4)

- **Version pinning:** Pin exact Godot `4.7.x` (`.godot-version` + gdenv/asdf-godot); pin addons via git submodules or gd-plug. Deterministic, reproducible, AI/CI-friendly. Upgrade Godot deliberately with an addon-compat re-check.
- **Asset pipeline (low-poly retro-modern):** **Blender 4.5 LTS** → glTF → Godot native import (imports as text-friendly scenes). AI-generated textures are fine for the retro-modern look (albedo/normal/roughness). Keep source `.blend` out of the AI-diff loop; commit exported glTF + `.import` (text). This preserves AI-legibility of the *game* project even though `.blend` is binary.
- **Audio / voice barks:** The constant unit barks ("Recycler here", "You're the boss") can be **TTS-generated placeholders** (owner already uses ElevenLabs; or a free/local TTS) during development, swapped for final VO later. Retro-comms radio filtering (band-pass + light distortion) sells the vibe cheaply. Godot audio buses handle mix/ducking.
- **Crash reporting:** **Sentry Godot SDK 1.6.0** — free tier, native + script crash capture on Win/Linux, structured logs.
- **Analytics:** **GameAnalytics** (free, game-specific: retention/progression/monetization) primary; **PostHog** free tier (1M events/mo, feature flags) if you want flag-gated skin/mode rollouts. Free-tier bias satisfied.
- **Steam F2P specifics:** GodotSteam covers the Inventory Service (define skins as item defs), Microtransactions (`startPurchase` → Steam overlay checkout → `consumeItem`), and requires Steam's in-game-purchases approval + item store setup before launch. Skins ship only after the game is fun (per PROJECT.md).

---

## Installation

```bash
# 1. Godot 4.7 (.NET build so C# hot paths stay available) — pin the patch
#    Download from https://godotengine.org/download or manage via gdenv:
gdenv install 4.7-stable         # then: echo "4.7-stable" > .godot-version

# 2. Addons (as git submodules — pinned, AI/CI-legible). Example layout:
git submodule add https://github.com/foxssake/netfox            addons/netfox        # v1.35.3
git submodule add https://codeberg.org/godotsteam/godotsteam    addons/godotsteam    # 4.20 (Godot 4.7 build, SDK 1.64)
git submodule add https://github.com/godot-gdunit-labs/gdUnit4  addons/gdUnit4       # latest for 4.7
git submodule add https://github.com/getsentry/sentry-godot     addons/sentrysdk     # 1.6.0
# GameAnalytics: install from Godot Asset Store / GameAnalytics/GA-SDK-GODOT

# 3. Steamworks SDK 1.64 — download from partner.steamgames.com (account required),
#    place per GodotSteam docs; GodotSteam auto-checks/updates steam_api64.dll on Windows.

# 4. CI: add .github/workflows with gdUnit4-action (tests) + barichello/godot-ci (exports).
```

> Installs marked here (submodules, Steamworks SDK, Blender) touch third-party code/downloads — get owner sign-off before adding, per project working-preferences.

---

## Alternatives Considered

| Recommended | Alternative | When to Use Alternative |
|-------------|-------------|-------------------------|
| **Godot 4.7** | **Unity 6.x + Fishnet/NGO + Steamworks.NET** | If the AI-legibility constraint is dropped, or if the early net-sync spike proves Godot can't hit 10 players × hundreds of units at the perf bar. Genre precedent (Silica, EA2) + turnkey netcode. |
| Godot 4.7 | Unreal Engine 5.7 | Only if AAA environmental fidelity outweighs everything — and you accept a human-in-the-loop editor workflow (binary assets defeat AI-only dev). |
| Godot 4.7 | Bevy 0.18 + Lightyear | If you want a pure-code, maximally-AI-legible engine AND can absorb 0.x breaking changes + Rust codegen risk + no editor + no shipped-at-scale proof. High risk for a non-coder. |
| **Netfox** (assemble prediction) | Snopek Godot Rollback Netcode | Only for a fully deterministic fixed-point sim (fighting-game style). Wrong fit for hundreds of independent units + variable ping. |
| **Steam SDR relay** | Self-hosted dedicated servers (ENet) + noray | Post-launch, only if the game earns a server fleet. Adds monthly infra cost the budget explicitly avoids at launch. |
| **GDScript-first** | C#-first | If profiling shows script is the frame bottleneck across the board (unlikely — rendering/physics usually dominate). Escalate specific hot loops to C#, don't rewrite everything. |
| **GameAnalytics** | PostHog | If you need feature-flag-gated rollouts more than game-specific retention dashboards. |

---

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| **Unreal Engine 5** (for this workflow) | Binary `.uasset` for Blueprints/materials/levels/UI — an AI agent "can't read any of it"; no text diff, no PR review of changes. Kills AI-driven dev. Plus 5% royalty and second-class Linux dev. | Godot 4.7 (text-native). |
| **Deterministic lockstep / rollback as the primary netcode** | Godot physics + Godot-Jolt are non-deterministic; lockstep scales badly with many units + variable ping. | Server-authoritative prediction + snapshot interpolation (Netfox + Steam Sockets). |
| **Godot-Jolt / built-in physics for cross-machine determinism or bit-level golden replay** | Both explicitly non-deterministic; replays drift. | Kinematic fixed-tick tank movement + logic-level golden replay; Godot Rapier only if hard determinism ever required. |
| **`CharacterBody3D` per unit for armies** | `move_and_slide` collision pipeline collapses at ~50 moving bodies. | `MultiMesh` + data-oriented transforms; CharacterBody3D only for the player + a few key units. |
| **Netfox public noray instance in production** | Explicitly "not recommended for shipping" — no uptime/limits guarantees. | Steam Datagram Relay (SDR) via GodotSteam; self-host noray only for non-Steam clients. |
| **GodotSteam via the old GitHub repo** | `github.com/GodotSteam/GodotSteam` was **archived read-only 2026-06-30**. | Codeberg: `codeberg.org/godotsteam/godotsteam` (v4.20, Godot 4.7 build). |
| **Any non-cosmetic monetization SDK** | PROJECT.md forbids pay-to-win permanently. | Steam Inventory for cosmetic skins only. |
| **Unity DOTS/ECS as a hard requirement** | Churny/overkill; not needed and adds AI-legibility burden. | N/A — irrelevant since engine is Godot. |

---

## Stack Patterns by Variant

**If the early net-sync spike passes (10 players + hundreds of units hold 60fps on GTX 1060):**
- Proceed all-in on Godot 4.7 + Netfox + Steam SDR, GDScript-first.
- Because it confirms the one unproven risk and locks the cheapest, most AI-legible path.

**If the spike fails on CPU (unit sim) but not netcode:**
- Move the unit simulation hot loop to **C#** (and/or a GDExtension), keep everything else GDScript.
- Because C# is several× faster on tight loops and this is a surgical fix, not an engine change.

**If the spike fails on netcode scale itself (bandwidth/tick can't sustain the unit count):**
- Reduce authoritative-unit update rate + tighten area-of-interest first; only if that fails, evaluate **Unity 6 + Fishnet** before deep investment.
- Because this is the one scenario that can flip the engine verdict — catch it early.

**If dedicated servers ever become justified (post-launch, game earns them):**
- Add ENet dedicated-server builds (godotsteam-server) alongside Steam relay; keep relay for matchmaking/NAT.
- Because it's an additive path, not a rewrite — the server-authoritative model already assumes it.

---

## Version Compatibility

| Package | Version | Compatible With | Notes |
|---|---|---|---|
| Godot | 4.7 (pin 4.7.x) | — | Stable released 2026-06-18. Baseline for the project. |
| GodotSteam GDExtension | 4.20 | Godot 4.4+ (dedicated **4.7** build), Steamworks SDK 1.64 | On Codeberg (GitHub archived). Auto-handles old app-ID settings + `steam_api64.dll` on Windows. |
| Netfox | v1.35.3 | Godot 4.x (examples on 4.1) | Verify against 4.7 at pin time; core is version-tolerant. |
| gdUnit4 | latest release | Godot 4.x, GDScript + C# | Confirm the release notes list 4.7 before pinning; official GH Action. |
| Sentry Godot SDK | 1.6.0 | Godot 4.5+ | C++ GDExtension; native crash capture Win/Linux. |
| Blender | 4.5 LTS (4.5.11) | glTF → Godot 4.7 | 5.2 LTS lands Jul 2026; adopt when addons follow. |
| Steamworks SDK | 1.64 | GodotSteam 4.20 | Required for Inventory/Microtransactions/Networking Sockets. |

> **Compatibility gotcha to watch:** on every Godot patch bump, re-verify GodotSteam, Netfox, and gdUnit4 all publish a matching build before upgrading. Addons occasionally lag a new Godot release by weeks — the pin + submodule discipline is what keeps CI green.

---

## Roadmap Implications (for the roadmap author)

1. **Front-load a "net-sync + units-at-scale" spike phase.** The one verdict-flipping risk is 10 players × hundreds of authoritative units at GTX 1060 / 60fps on Godot. Prove it with a throwaway spike (MultiMesh units + Netfox prediction + Steam relay + perf gate) *before* deep gameplay investment. This is the highest-value early research/build task.
2. **Establish the text-native + CI backbone in Phase 1** (Godot 4.7 pin, submodule addons, gdUnit4 + headless sim + barichello export in GitHub Actions). Everything downstream depends on the green-or-blocked gate.
3. **Design tank movement as kinematic fixed-tick from day one** — it's load-bearing for both feel (crisp prediction) and testability (logic-level golden replay). Retrofitting determinism-friendliness later is painful.
4. **Defer Steam Inventory/skins to a late phase** (skins ship only after the game is fun, per PROJECT.md) — but validate GodotSteam init + relay networking early since it's the multiplayer transport.

---

## Sources

- Godot 4.7 stable — https://github.com/godotengine/godot-builds/releases (4.7-stable, 2026-06-18) and https://godotengine.org/releases/4.7/ — HIGH
- Godot 4.5 line / release cadence — https://godotengine.org/releases/4.5/ , itch devlog 4.5.1 — HIGH
- Godot high-level MP / MultiplayerSynchronizer — https://docs.godotengine.org/en/stable/classes/class_multiplayersynchronizer.html — HIGH
- Netfox v1.35.3 + docs — https://github.com/foxssake/netfox/releases , https://foxssake.github.io/netfox/latest/ — HIGH
- GodotSteam 4.20 (Codeberg) + Godot 4.7 build — https://codeberg.org/godotsteam/godotsteam/releases , https://godotsteam.com/blog/2026/06/24/new-godot-new-godotsteam-and-more/ , GitHub archived: https://github.com/GodotSteam/GodotSteam/releases — HIGH
- GodotSteam Inventory / Microtransactions — https://godotsteam.com/classes/inventory/ , https://partner.steamgames.com/doc/features/microtransactions — HIGH
- Steam Networking Sockets / SDR relay via Godot — https://godotsteam.com/classes/networking_sockets/ , https://godotengine.org/asset-library/asset/2258 (SteamMultiplayerPeer) — HIGH
- Unreal binary `.uasset` AI problem — https://www.sackbirdstudios.com/news/uasset-binary-problem , https://www.unrealengine.com/blog/diffing-unreal-assets — MEDIUM/HIGH
- Unity runtime-fee cancellation + 2025 pricing — https://unity.com/blog/unity-is-canceling-the-runtime-fee , https://unity.com/products/pricing-updates — HIGH
- Silica (Unity, commander possess-unit hybrid) — https://silicagame.com/ , https://store.steampowered.com/app/1494420/Silica/ — HIGH
- Executive Assault 2 (Unity, CEO+soldier hybrid) — https://store.steampowered.com/app/510500/Executive_Assault_2/ — HIGH
- Natural Selection 2 netcode (Source-style lag comp, ~100ms interp, low tick) — https://forums.unknownworlds.com/discussion/131591/does-ns2-have-unlagged-hit-detection — MEDIUM
- Road to Vostok (Unity→Godot 3D FPS, Steam EA 2026) — https://www.pcgamer.com/hardcore-survival-shooter-road-to-vostok-is-looking-really-good-after-switching-engines-from-unity-to-godot/ — HIGH
- Godot physics determinism (built-in + Jolt non-deterministic; Rapier deterministic) — https://github.com/godot-jolt/godot-jolt/discussions/548 , https://godot.rapier.rs/docs/documentation/determinism/ — HIGH
- MultiMesh vs CharacterBody3D at scale (~50-unit wall) — https://www.slashskill.com/godot-4-characterbody3d-vs-multimesh-scaling-hundreds-of-units-without-killing-performance/ — MEDIUM
- gdUnit4 + official GitHub Action — https://github.com/godot-gdunit-labs/gdUnit4 , https://github.com/MikeSchulze/gdUnit4-action — HIGH
- barichello/godot-ci export — https://github.com/abarichello/godot-ci — HIGH
- GDScript vs C# performance (2026) — https://www.strayspark.studio/blog/gdscript-vs-csharp-godot-2026-choosing-scripting-language — MEDIUM
- Bevy 0.18 + Lightyear — https://bevy.org/news/ , https://github.com/cBournhonesque/lightyear — MEDIUM
- Flax/Stride/O3DE 2026 status — https://www.slant.co/versus/5145/37697/~stride_vs_flax-engine — MEDIUM
- Sentry Godot SDK 1.6.0 — https://github.com/getsentry/sentry-godot , https://docs.sentry.io/platforms/godot/ — HIGH
- Blender 4.5 LTS — https://www.blender.org/download/lts/ , https://www.blender.org/download/lts/4-5/ — HIGH
- GameAnalytics Godot SDK / PostHog free tier — https://github.com/GameAnalytics/GA-SDK-GODOT — MEDIUM

---
*Stack research for: F2P 3D multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 successor), AI-agent-driven solo dev*
*Researched: 2026-07-11*
