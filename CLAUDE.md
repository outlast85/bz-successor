# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Sections between `GSD:*-start/end` markers are regenerated from `.planning/` sources by `gsd-sdk query generate-claude-md` — edit the SOURCE docs, not those blocks. Hand-maintained guidance lives below the marked blocks.

<!-- GSD:project-start source:PROJECT.md -->
## Project

**BZ-Successor (working title — real name chosen before Steam page phase)**

A spiritual successor to Battlezone 98 — the 1998 hybrid FPS/RTS where you fight a secret Cold-War space war from inside a hovertank while commanding a full RTS base and army around you. Free-to-play on Steam with cosmetic-skin monetization (League of Legends model). Built solo by an AI-orchestrating founder: Claude plans, Opus executes in stages, every stage ships with automated tests plus a human "feel gate."

**Core Value:** **The Battlezone feel** — floaty momentum hovertank driving fused with commanding a live RTS from inside the battle — faithfully recreated, then extended with the things 1998 couldn't do: a fog-of-war intel war with a satellite commander view, a human commander role, and smart units.

### Constraints

- **Legal**: No "Battlezone" name/assets/audio/lore terms ("bio-metal", "NSDF", "CCA", unit names all renamed). Mechanics are not copyrightable; expression is. Store page avoids the trademark; "inspired by classic 90s hybrid FPS/RTS" framing. Rebellion owns the BZ IP.
- **Team**: Solo + AI execution — architecture must be AI-legible (text-based scenes/config, deterministic tests, no giant binary blobs)
- **Executor enablement**: C# is the language LLMs know best — Phase 1 equips executor agents with a project C# style guide + code-first Unity patterns reference (asmdef layout, prefab-from-code, minimal-scene rules) so generated code stays idiomatic and diffs stay small
- **Budget**: No monthly server fleet at launch — listen-server/Steam relay first, dedicated servers only if the game earns them; free-tier infra bias throughout
- **Engine**: Unity 6 LTS (owner decision 2026-07-11) with a CODE-FIRST discipline: minimal scene-file surface, gameplay/sim/netcode in plain C#, prefabs wired in code where practical — keeps the project AI-agent-legible. Unity Personal is free below $200k revenue/funding
- **Platforms**: Windows + Linux desktop via Steam
- **Performance bar**: RTX 3050-class GPU at 60fps (owner call 2026-07-11, raised from GTX 1060) — the 5090 is NOT the reference machine
- **F2P reality**: revenue needs concurrent players; 5v5 needs population. Mitigations: 1v1 + solo are fully playable without matchmaking pressure; bots can fill 5v5 seats; skins ship only after the game is fun
- **Process**: Every phase ships with automated tests (unit / headless sim / golden replay / net-sim / perf budget) + feel gate. No phase advances on red.
<!-- GSD:project-end -->

<!-- GSD:stack-start source:research/STACK.md -->
## Technology Stack

## TL;DR — The Stack
| Layer | Pick | One-line why |
|---|---|---|
| **Engine** | **Unity 6.3 LTS (6000.3.x)** | Newest LTS, supported to **Dec 2027**; genre-proven; Personal is free < $200k; official Linux editor. |
| **Language** | **C#** (only language) | The most AI-writable game language; asmdefs enforce the sim/net/view seams at compile time. |
| **Netcode** | **FishNet (Free)** + **FishySteamworks** transport | Free, **no CCU paywall** (F2P-critical), mature client-side prediction/reconciliation, AOI/LOD, Steam-relay transport. |
| **Steam** | **Steamworks.NET** (2025.162.1, SDK 1.64) | 100% API coverage incl. Inventory (skins), Microtransactions, Networking Sockets (SDR relay); native FishNet integration. |
| **Rendering** | **URP** + **GPU Resident Drawer / `Graphics.RenderMeshInstanced`** | Retro-modern low-poly at RTX-3050/60fps; hundreds of units **without a full DOTS commitment**. |
| **Terrain** | **Unity Terrain** (heightmap) + mesh cliff/rock props | Large lunar/canyon maps at 60fps; mesh props give the vertical canyon walls heightmaps can't. |
| **Testing/CI** | **Unity Test Framework** + **game-ci** (GitHub Actions) | EditMode/PlayMode + headless batchmode sim; free Linux CI. **CI license activation is the Phase-1 gate.** |
| **Crash/analytics** | **Sentry Unity 4.x** + **GameAnalytics** (PostHog alt) | Free-tier crash + game analytics; PostHog for flag-gated skin/mode rollouts. |
| **Assets/audio** | **Blender 4.5 LTS → FBX** ; **TTS barks** | FBX is Unity-native; retro-comms band-pass sells the voice-bark vibe cheaply. |
## Engine — Settled: Unity 6.3 LTS
| Property | Detail | Confidence |
|---|---|---|
| **LTS stream** | 6.3 is the **first LTS since 6.0** (6.1 and 6.2 shipped as "Supported Updates"). Pin **6.3 LTS**, not the newer **6.4/6.5 Supported Updates** — LTS = the ~2-year support window + bugfix-only churn a solo AI-driven production wants. | HIGH |
| **Support window** | **6.3 LTS supported to December 2027** (6.0 LTS ends Oct 2026 — too soon to start on). | HIGH |
| **Personal license** | **Free below $200k/yr revenue + funding** (raised from $100k). **No Runtime Fee** (cancelled Sept 2024). Above the threshold: Unity Pro (~$2,200/yr/seat). For an F2P game under $200k → **$0**. | HIGH |
| **Splash screen** | The "Made with Unity" splash is **optional / removable for Personal on Unity 6** — a polished F2P launch keeps no forced branding. | HIGH |
| **Linux editor** | **Officially supported** (Ubuntu is the officially-supported distro; Hub installs on Ubuntu, community-works on Fedora/Debian/Mint). Wayland support is experimental → run the editor under X11. Owner's Linux dev box is first-class here. | HIGH |
| **Unity Hub on Linux** | Supported (AppImage / `.deb`); manages editor versions + the `.ulf` license file the CI flow depends on. | HIGH |
## Netcode — The Headline Decision: FishNet (Free)
### The call: FishNet vs Netcode for GameObjects vs Photon Fusion 2
| Criterion (weighted for F2P + cost-conscious + prediction-critical) | **FishNet (Free)** | Unity NGO | Photon Fusion 2 |
|---|---|---|---|
| **Client-side prediction + reconciliation built-in** | ✅ Mature `PredictionManager`, replicate/reconcile | ❌ **Not built in** — "under consideration" on the roadmap; you build CSP yourself | ✅ Built-in prediction (strong) |
| **Cost model for F2P (population = ?)** | ✅ **Free, no CCU cap, no fees, ever** | ✅ Free | ❌ **CCU-metered**: ~$125/mo@500 CCU, ~$500/mo@2000 CCU; true server-authority also needs your **own paid dedicated host** on top |
| **Interest management / AOI for hundreds of units** | ✅ ObserverManager + **Level-of-Detail** (LOD supports prediction reconciles) | ⚠️ Basic visibility; scale work is DIY | ✅ Interest management |
| **Steam-relay transport (no server fleet)** | ✅ FishySteamworks / FishyFacepunch (SDR) | ⚠️ via Unity Transport + community Steam adapter | ⚠️ Photon cloud relay (not Steam; per-CCU) |
| **License / source access for an AI to read** | ✅ Free, permissive, full source on GitHub | ✅ Source available | ⚠️ Closed SDK |
| **Active 2026 development** | ✅ Actively developed through 2026; **free LTS** ("R" releases) | ✅ Unity-maintained | ✅ Photon-maintained |
### How FishNet maps to THIS game's two netcode layers
- **The tank (FPS-crisp layer) — custom kinematic controller, NOT `CharacterController`/`Rigidbody`:** FishNet's prediction is **state-based, not physics-locked**. You implement a `Replicate` method (your input struct: thrust, steer, strafe, fire) and a `Reconcile` method (your state struct: position, velocity, hover height, attitude), set the object's **Prediction Type = "Other"** (the non-physics path — distinct from the Rigidbody path), and FishNet handles rollback + resimulation. This is a **perfect fit for a custom kinematic hovertank integrator over raycasts** — no Rigidbody, no `CharacterController`, no dependence on Unity physics determinism. (FishNet even ships a Rigidbody-prediction correction type specifically because Unity physics is *non*-deterministic — a custom kinematic integrator sidesteps that class of bug entirely.)
- **RTS units (dozens–hundreds) — server-authoritative + snapshot interpolation:** simulate on the server, replicate to clients at a **lower send rate** with **client-side interpolation**, and gate by **ObserverManager + Level-of-Detail** so distant/hidden units cost little bandwidth. The observer/AOI layer **doubles as fog-of-war and the primary anti-cheat surface** (a client is never sent what it shouldn't see) — the roadmap already leans on this in Phase 12.
- **Transport / NAT / relay — Steam Datagram Relay, $0 infra:** **FishySteamworks** (uses Steamworks.NET; Heathen-maintained fork is the live one) routes peer-to-peer over **SDR via `ISteamNetworkingSockets` `CreateListenSocketP2P`/`ConnectP2P`** — connect-by-SteamID, **hides player IPs, Valve-relayed / DDoS-shielded, no port-forwarding, no monthly servers**. This satisfies the "listen-server / Steam relay first" budget constraint exactly. (Do **not** use the deprecated `ISteamNetworking` legacy P2P API — Valve may remove it.) ENet/Unity Transport stays available for LAN/dev and the future dedicated-server escape hatch.
- **Anti-cheat posture (F2P):** the real defense is **server authority + input validation + interest-managed sync**, plus connect-by-SteamID and **VAC** at launch. **No kernel-level anti-cheat** (see What NOT to Use — it breaks Linux/Steam Deck and is overkill pre-population).
- **Net-conditioning for tests:** FishNet ships a **latency/jitter/packet-loss simulator** — the net-sim test layer asserts prediction/reconciliation behaves under lag in CI.
## Recommended Stack
### Core Technologies
| Technology | Version (pin) | Purpose | Why |
|------------|---------------|---------|-----|
| **Unity** | **6.3 LTS — `6000.3.x`** (latest patch `6000.3.17f1`) | Engine, editor, renderer | Newest LTS (support → Dec 2027), genre-proven, Personal free < $200k, official Linux editor. |
| **C#** | Unity 6.3 (.NET / Mono + IL2CPP for release) | The only gameplay/sim/netcode/UI language | Most AI-writable game language; `asmdef` boundaries enforce the sim/commands/net/view seams at compile time. |
| **FishNet (Free)** | **v4.7.x** (pin the latest **"R"** release; actively developed through 2026) | Server-authoritative netcode: fixed-tick, client prediction + reconciliation, interpolation, ObserverManager + LOD/AOI, net-condition simulator | Free, no CCU cap, mature CSP, readable source. See netcode decision above. |
| **FishySteamworks** | Heathen-maintained fork (matches Steamworks.NET) | FishNet transport over **Steam Datagram Relay** (SDR) | Connect-by-SteamID, hides IP, $0 infra; the shipping online transport. |
| **Steamworks.NET** | **2025.162.1** (builds vs **Steamworks SDK 1.64**) | Steam platform: Inventory (skins), Microtransactions, Networking Sockets (SDR), Stats/Achievements, Cloud, Rich Presence | **100% native API coverage**; most-maintained C# binding; native FishySteamworks + Heathen ecosystem. |
| **Universal Render Pipeline (URP)** | Bundled with 6.3 (SRP ~17.x) | Rendering pipeline for retro-modern low-poly at the 3050 bar | Right weight for the art target + the 3050/60fps bar; **not** HDRP. |
### Rendering Units-at-Scale — WITHOUT a full DOTS commitment
| Approach | Use it for | Notes |
|---|---|---|
| **GPU Resident Drawer** (URP, Unity 6) | Many `MeshRenderer` GameObjects (buildings, static-ish props, moderate unit counts) | Uses **BatchRendererGroup (BRG)** under the hood; **does NOT require any DOTS/ECS package**. Turn-on: Graphics → *BatchRendererGroup Variants = Keep All*; URP Asset → SRP Batcher on; *GPU Resident Drawer = Instanced Drawing*; renderer path **Forward+**. Cuts CPU up to ~50%. Needs a DOTS-instancing-compatible shader (URP Lit/Simple Lit qualify). |
| **`Graphics.RenderMeshInstanced` / `RenderMeshIndirect`** | The **sim-driven unit swarm** — transforms come from packed arrays, no GameObject per unit | Immediate-mode, code-first, one call renders large batches. This is the Unity equivalent of the Godot plan's `MultiMesh` path and the **preferred pattern for the RTS army**: the sim owns positions in arrays, rendering reads them. |
| **BatchRendererGroup (raw API)** | If you need custom culling/LOD on the swarm beyond the above | Lower-level; only if profiling demands it. Still no ECS required. |
### Terrain for large lunar/canyon maps
| Piece | Pick | Why |
|---|---|---|
| Ground / heightfield | **Unity Terrain** (built-in, URP terrain shader) | Built-in LOD + GPU-instanced detail/rocks; renders millions of instanced details >60fps; heightmap authoring fits AI + Blender. |
| Canyon walls / overhangs / hero rocks | **Mesh props from Blender** | Terrain heightmaps **can't do vertical walls/overhangs** — the canyon vistas need mesh cliffs. Combine terrain (ground) + instanced mesh rock props (walls). |
| Climb limits / LOS masking (Phase 5) | Sample terrain height + slope in the **sim**, not the renderer | Per-class climb + hull-down/arc-over-ridge are gameplay queries on the heightfield — keep them in the fixed-tick sim so they're testable and net-authoritative. |
### Supporting Libraries & Tools
| Tool | Version (pin) | Purpose | Notes |
|------|---------------|---------|-------|
| **Unity Test Framework (UTF)** | **1.7.x** (stable, bundled); 2.0 is experimental | EditMode + PlayMode tests; headless batchmode sim | 2.0 adds async `Task` tests + drops the separate-assembly rule, but is experimental — stay on stable 1.7.x. |
| **game-ci `unity-test-runner`** | **v4.2.0+** (Unity 6 support, new-versioning regex) | Run UTF tests in GitHub Actions (Docker, Linux) | Free. |
| **game-ci `unity-builder`** | **v4** | Headless Windows + Linux exports in CI | Free; Docker Linux runners. |
| **`Graphics.RenderMeshIndirect`** | Unity 6.3 built-in | GPU-driven swarm rendering | See units-at-scale table. |
| **Sentry Unity SDK** | **4.5.x** (4.0.0 shipped Jan 2026; min Unity 2021) | Crash reporting (native Win/Linux + C# + structured logs) | Free tier; adds structured logs + user-feedback in 4.x. |
| **GameAnalytics Unity SDK** | latest | Free game analytics: retention/progression/monetization | Cross-platform incl. Linux; indie free tier. Primary. |
| **PostHog Unity SDK** | latest (official; free 1M events/mo) | Product analytics + **feature flags** | Use for flag-gated skin/mode rollouts. |
| **Blender** | **4.5 LTS** (supported to ~Jul 2027) | Low-poly retro-modern modeling → FBX → Unity | **FBX is Unity-native** (no plugin, full anim). glTF via **glTFast** is the alt. Apply transforms before export; mind Blender Z-up → Unity Y-up scale/rotation. |
| **CoplayDev MCP for Unity** *(optional)* | **v9.7.0** (MIT, free) | AI ↔ Unity Editor bridge (scene/console inspection, editor actions) | **Optional** — workflow is CLI/batchmode-first. Handy for the owner's own editor spelunking or occasional agent scene reads. Unity AI Beta ($10/mo) is the official alt. |
## Testing & CI Stack
| Layer | Tool / Approach | Notes & caveats |
|---|---|---|
| **Unit tests** | **UTF EditMode** (fast, no player loop) | Pure C# logic — sim math, economy, command resolution. Runs headless in CI. |
| **Integration / scene tests** | **UTF PlayMode** | Exercises a booted `SimWorld` with the player loop; assert on state after N ticks. |
| **Headless simulation tests** | `Unity -batchmode -nographics -runTests -testPlatform PlayMode` (or a custom batchmode entrypoint) | Run a match tick-loop server-side with no renderer; assert economy/unit/command state. Fast, deterministic **at the logic level**. |
| **Net-sim tests** | FishNet's built-in latency/jitter/loss simulator | Assert prediction/reconciliation behaves under lag. |
| **Golden-replay / determinism** | Record **command/input streams + logic state**, replay at the **logic level — NOT physics-bit-level** | ⚠️ **Unity physics is non-deterministic across machines** (FP differences by compiler/CPU; deterministic only same-machine + fixed timestep + scene reload). So: **fixed-tick loop** (FishNet `TimeManager.OnTick`), **custom kinematic tank integration you control**, and golden-compare **discrete game state** (positions quantized, economy exact-integer, unit rosters, command outcomes). Do **not** golden-compare raw physics. |
| **Perf-budget gate** | Headless logic perf in CI + on-target frame-time on the owner's **RTX-3050-class box @ 60fps (16.67 ms)** | Automate an "N units × M players" smoke test; fail on blown budget. Enforces the PROJECT.md perf bar per phase. The **swarm rendering** perf number must be read on the 3050, never the dev 5090. |
| **"Every scene/prefab loads" gate** | Batchmode asset-import + a scene-open smoke test | Catches a corrupt `.unity`/`.prefab`/`.asset` before merge (the Unity-YAML analog of the Godot scene-load gate). |
| **CI orchestration** | GitHub Actions: import → UTF (unity-test-runner) → headless sim/net-sim → export (unity-builder) | Free tier; green-or-blocked per phase. |
### ⚠️ CI license activation — the Phase-1 gate (do this first)
## Agent-Driven Unity — Code-First Conventions (Phase-1 executor guide)
- **Assembly layout (`asmdef`) = the architecture seams, compile-enforced.** Split into `BZ.Sim` (pure C#, no rendering/`UnityEngine` UI deps where practical), `BZ.Commands`, `BZ.Net` (FishNet glue), `BZ.View` (rendering/HUD), `BZ.Tests`. **`asmdef` references make it a *compile error* for `Sim` to reference `View`/`Net`** — a stronger guard than a runtime grep, and it directly implements the ROADMAP's `sim/` / `commands/` / `net/` / `view/` seams with an `authority` field on every entity.
- **Minimal scenes.** One bootstrap scene with a single entry `MonoBehaviour` that **builds the world in C#**. Systems are instantiated in code; nothing important lives in the scene graph. Result: `.unity` files stay near-empty → tiny, reviewable YAML diffs.
- **Prefab-from-code + ScriptableObject config.** Reference prefabs through a **ScriptableObject registry** (flat, small YAML that diffs cleanly) or Addressables, and **instantiate/wire from C#**. Prefer ScriptableObject data assets over deep prefab hierarchies for anything an agent will edit.
- **YAML / `.meta` hygiene.** Set **Asset Serialization = Force Text** and **Visible Meta Files** (both default in 6.x — verify). **Commit every `.meta`; never casually delete/regenerate one** (its GUID is the reference key — a changed GUID silently breaks links). Enable **UnityYAMLMerge (Smart Merge)** for the rare scene/prefab merge. Keep `ProjectSettings/` in text.
- **C# style guide for agents.** Microsoft C# conventions + Unity specifics: `[SerializeField] private` over public fields; **cache references** (never `GameObject.Find` in hot paths); **no per-frame allocations / LINQ in the sim loop**; sim logic runs in FishNet **`TimeManager.OnTick`** (fixed tick), **not** `Update()`; prediction inputs/states are **structs**; deterministic-friendly math (quantize what you golden-compare). This guide replaces the Godot-era "GDScript style guide" line in the roadmap — and note it is a **tailwind**, not a cost: the earlier constraint "LLMs know Unity C# better than GDScript" now works *for* the project.
- **MCP is optional.** CLI/batchmode is the primary agent workflow (build/test via `Unity -batchmode -runTests`). The CoplayDev MCP bridge is a convenience for scene/console inspection, not a dependency.
## Installation (get owner sign-off before third-party installs/downloads)
# 1. Unity 6.3 LTS via Unity Hub (Linux). Pin the exact patch.
#    Hub → Installs → Add → Unity 6.3 LTS (6000.3.17f1) + Linux/Windows Build Support (IL2CPP).
#    Commit a ProjectVersion.txt pin: m_EditorVersion: 6000.3.17f1
# 2. Packages (UPM — Unity Package Manager, manifest.json + packages-lock.json committed):
#    com.unity.test-framework           (1.7.x)
#    com.unity.render-pipelines.universal (URP, bundled)
#    FishNet (Free)  — Asset Store import OR UPM git; pin the latest "R" release
#    Steamworks.NET  — UPM git: https://github.com/rlabrecque/Steamworks.NET.git?path=/com.rlabrecque.steamworks.net#2025.162.1
#    FishySteamworks — Heathen-maintained fork (matches Steamworks.NET)
#    Sentry Unity    — https://github.com/getsentry/unity.git (4.5.x)
#    GameAnalytics / PostHog Unity SDK — from their UPM/asset sources
# 3. Steamworks SDK 1.64 — download from partner.steamgames.com (account required),
#    place steam_api / redistributables per Steamworks.NET docs. Create steam_appid.txt for dev.
# 4. CI: .github/workflows using game-ci/unity-test-runner@v4 (tests) + game-ci/unity-builder@v4 (exports).
#    Secrets: UNITY_LICENSE (.ulf contents), UNITY_EMAIL, UNITY_PASSWORD.  (See the CI license gate above.)
## Alternatives Considered
| Recommended | Alternative | When to use the alternative |
|-------------|-------------|-----------------------------|
| **FishNet (Free)** | **Photon Fusion 2** | Only if FishNet's prediction proves insufficient **and** revenue can absorb CCU + your own dedicated-host bill. Best-in-class prediction, but CCU-metered — wrong default for cost-conscious F2P. |
| **FishNet (Free)** | **Netcode for GameObjects (NGO)** | Only if you accept building client-side prediction yourself. NGO has no built-in CSP — a non-starter for a prediction-critical shooter. |
| **FishNet (Free)** | **Netick 2 / Mirror** | Netick 2 = strong prediction (paid/free tiers); Mirror = mature but weaker prediction story. Evaluate only if FishNet is dropped. |
| **Steamworks.NET** | **Facepunch.Steamworks** (+ FishyFacepunch) | If you prefer a leaner, C#-idiomatic API (Rust-proven). Pairs with FishyFacepunch. Steamworks.NET wins on 100% coverage + ecosystem + FishySteamworks. |
| **URP + GPU Resident Drawer / RenderMeshInstanced** | **Full DOTS / Entities Graphics** | Only if the spike proves the instanced-GameObject path can't hit the unit count at 60fps — a surgical, late escalation, not a default. Adds real AI-legibility + complexity cost. |
| **URP** | **HDRP** | Never for this project — HDRP is heavier, aimed at high-end fidelity, and worse on the RTX-3050 bar. |
| **Steam SDR relay (listen-server)** | **Self-hosted dedicated servers (Unity headless + ENet/UTP)** | Post-launch only, if the game earns a server fleet. Additive to the server-authoritative model, not a rewrite. |
| **Unity Terrain + mesh props** | **Full mesh terrain** | If a map needs pervasive overhangs/caves beyond canyon walls. Costs the built-in LOD/detail-instancing; usually not worth it. |
| **GameAnalytics** | **PostHog** | When feature-flag-gated rollouts matter more than game-specific retention dashboards. |
## What NOT to Use
| Avoid | Why | Use instead |
|-------|-----|-------------|
| **Full DOTS / ECS + Entities Graphics as a requirement** | Churny, steep learning curve, heavy AI-legibility burden; not needed to hit the unit count. | Data-oriented C# sim + **GPU Resident Drawer / `Graphics.RenderMeshInstanced`** (BRG under the hood, no ECS). |
| **HDRP** | Overkill for retro-modern low-poly; heavier, worse on RTX-3050. | **URP** tuned with High/Low quality assets. |
| **Netcode for GameObjects (NGO)** as the netcode | **No built-in client-side prediction** — the one feature the crisp-tank feel needs most. | **FishNet** (mature CSP + reconciliation). |
| **Photon Fusion 2 / any CCU-metered relay** at launch | Recurring cost that **scales with player population** on an F2P game; true authority also needs paid dedicated hosting. | **FishNet Free + Steam SDR relay** ($0 infra). |
| **`Rigidbody` / `CharacterController` as the authoritative hovertank** | Physics is non-deterministic; couples feel to a solver you can't cleanly predict/replay. | **Custom kinematic integrator over raycasts**, fixed-tick, FishNet Prediction Type **"Other"**. |
| **One GameObject per unit for the army** | Collapses at ~50–100 moving units; explodes draw calls + CPU. | **Data-oriented arrays + instanced rendering**; GameObjects only for the player + a few hero units. |
| **Deterministic lockstep / rollback as the primary netcode** | Unity physics non-deterministic; lockstep scales badly with many units + variable ping. | Server-authoritative prediction + snapshot interpolation (FishNet). |
| **Kernel-level anti-cheat (EAC/BattlEye kernel mode) at launch** | Breaks Linux / Steam Deck, invasive, overkill before population exists, ongoing cost. | **Server authority + input validation + interest-managed sync + VAC**; revisit only if a cheating problem is proven. |
| **Deprecated `ISteamNetworking` (legacy Steam P2P)** | Deprecated; Valve may remove it. | **`ISteamNetworkingSockets`** (SDR relay) via FishySteamworks. |
| **Old in-CI ALF/ULF "manual activation" for Personal** | Unity removed the Personal path for it — silently blocks CI. | Local `.ulf` → `UNITY_LICENSE` secret (see CI license gate). |
| **Unity Muse (as a named tool/feature)** | Muse branding was folded into "Unity AI" / Assistant — referencing "Muse" is stale. | **Unity AI / Assistant** or the CoplayDev MCP bridge, both optional. |
| **Unity 6.4 / 6.5 Supported Updates for production** | Feature-first, shorter support, more churn — meant for prototyping. | **Unity 6.3 LTS** (bugfix-only, support → Dec 2027). |
| **Committing `.blend` as the game asset / Binary asset serialization** | Binary blobs defeat AI diff review. | Export **FBX/glTF** + commit `.meta`; **Force Text** serialization. |
| **Any non-cosmetic monetization SDK** | PROJECT.md forbids pay-to-win permanently. | **Steam Inventory** for cosmetic skins only. |
## Stack Patterns by Variant (Phase-2 spike outcomes)
- Lock **Unity 6.3 LTS + FishNet + Steam SDR**, data-oriented sim + instanced rendering. Proceed to gameplay.
- Move the hot unit-sim loop to **Burst-compiled Jobs** (C# Job System — *not* full ECS), keep everything else plain C#. Surgical, no engine or architecture change.
- Escalate the swarm to **raw BatchRendererGroup with custom culling/LOD**; only if that fails, evaluate targeted **Entities Graphics** for the swarm alone — the last resort, kept off the critical path.
- Tighten **ObserverManager LOD + AOI** and drop the authoritative unit send-rate first; Fusion 2 is considered only if that fails *and* the economics later allow it.
- Add **Unity headless server builds** (ENet/UTP) alongside Steam relay; keep relay for matchmaking/NAT. Additive — the server-authoritative model already assumes it.
## Version Compatibility
| Package | Version | Compatible with | Notes |
|---|---|---|---|
| Unity | 6.3 LTS (`6000.3.17f1`) | — | LTS, support → Dec 2027. Pin the exact patch. |
| URP (SRP) | bundled ~17.x | Unity 6.3 | GPU Resident Drawer + BRG built in. |
| FishNet (Free) | v4.7.x ("R") | Unity 2021.3+ (incl. 6.3) | No CCU cap; free LTS via "R" releases. Verify against 6.3 at pin time. |
| FishySteamworks | Heathen fork | FishNet + Steamworks.NET | SDR via `ISteamNetworkingSockets`. |
| Steamworks.NET | 2025.162.1 | Steamworks SDK 1.64 | 100% native API coverage (Inventory/Microtransactions/Sockets). |
| Steamworks SDK | 1.64 | Steamworks.NET 2025.162.1 | Match the binding's target SDK. |
| Unity Test Framework | 1.7.x (stable) | Unity 6.3 | 2.0 experimental (async Task) — avoid for now. |
| game-ci unity-test-runner | v4.2.0+ | Unity 6 | Adds Unity 6 versioning regex. |
| game-ci unity-builder | v4 | Unity 6 | Win + Linux headless exports. |
| Sentry Unity SDK | 4.5.x | Unity 2021+ | Native Win/Linux + C# + structured logs. |
| Blender | 4.5 LTS | FBX/glTF → Unity 6.3 | FBX native; glTFast for glTF. |
| CoplayDev MCP for Unity | v9.7.0 | Unity 2021.3+ | Optional; MIT. |
## Roadmap Implications (for the roadmap author)
## Sources
- Unity 6.3 LTS "now available" + LTS status — https://unity.com/blog/unity-6-3-lts-is-now-available , https://unity.com/releases/editor/whats-new/6000.3.17f1 , https://unity.com/releases/unity-6/support — HIGH
- Unity 6.3 latest patch (`6000.3.17f1`; support → Dec 2027) — https://unity.com/releases/editor/whats-new/6000.3.10f1 , https://omitram.com/unity-6-3-lts-6000-3-0f1-full-release-notes-breakdown/ , https://endoflife.date/unity — HIGH
- Unity 6.3 vs 6.4 (LTS for production vs Supported Update for prototyping) — https://makaka.org/unity-tutorials/best-version , https://discussions.unity.com/t/new-project-unity-6-2-or-unity-6-3/1697362 — HIGH
- Unity Personal terms 2026 ($200k threshold, splash optional, Runtime Fee cancelled) — https://unity.com/blog/unity-is-canceling-the-runtime-fee , https://unity.com/products/pricing-updates , https://gamedevbeginner.com/is-unity-free/ — HIGH
- Unity Linux editor + Hub on Linux (Ubuntu official, Wayland experimental) — https://docs.unity3d.com/6000.4/Documentation/Manual/system-requirements.html , https://docs.unity.com/en-us/hub/install-hub-linux , https://discussions.unity.com/t/unity-on-linux-in-2026/1699999 — HIGH
- FishNet (Free, no CCU cap, permissive license, active 2026, prediction, LOD) — https://github.com/FirstGearGames/FishNet/releases , https://fish-networking.gitbook.io/docs , https://fish-networking.gitbook.io/docs/overview/readme/pro-projects-and-support , https://fish-networking.gitbook.io/docs/overview/readme/legal-restrictions — HIGH
- FishNet client-side prediction (replicate/reconcile; **"Other" type for non-Rigidbody/custom controllers**) — https://fish-networking.gitbook.io/docs/guides/features/prediction , https://fish-networking.gitbook.io/docs/guides/features/prediction/creating-code/controlling-an-object , https://fish-networking.gitbook.io/docs/guides/features/prediction/configuring-networkobject — HIGH
- FishNet ObserverManager Level-of-Detail / interest management — https://github.com/FirstGearGames/FishNet/releases (v4.7.0 notes) — HIGH
- NGO lacks built-in client-side prediction ("under consideration") — https://discussions.unity.com/t/is-csp-server-reconciliation-coming-to-ngo/893862 , https://discussions.unity.com/t/client-side-prediction-and-reconciliation/908626 — MEDIUM/HIGH
- Photon Fusion 2 CCU pricing + dedicated-host requirement for true authority — https://www.photonengine.com/fusion/pricing , https://doc.photonengine.com/photon/current/pricing , https://blog.photonengine.com/multiplayer-pricing-made-simple/ — HIGH
- FishySteamworks (Steamworks.NET, Heathen-maintained) + SDR relay — https://github.com/FirstGearGames/FishySteamworks , https://github.com/heathen-engineering/FishySteamworks , https://fish-networking.gitbook.io/docs/fishnet-building-blocks/transports/fishysteamworks , https://fish-networking.gitbook.io/docs/fishnet-building-blocks/transports/fishyfacepunch-steam — HIGH
- Steam Datagram Relay via `ISteamNetworkingSockets` (P2P), legacy `ISteamNetworking` deprecated — https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay , https://partner.steamgames.com/doc/api/ISteamnetworkingSockets , https://partner.steamgames.com/doc/api/isteamnetworking — HIGH
- Steamworks.NET (2025.162.1, SDK 1.64, 100% API coverage) — https://github.com/rlabrecque/Steamworks.NET/releases , https://steamworks.github.io/ — HIGH
- Facepunch.Steamworks vs Steamworks.NET (idiomatic vs faithful; ecosystem) — https://wiki.facepunch.com/steamworks/ , https://github.com/Facepunch/Facepunch.Steamworks , https://kb.heathen.group/steam — MEDIUM
- Steam Inventory / Microtransactions (F2P skins) — https://partner.steamgames.com/doc/features/microtransactions , https://partner.steamgames.com/doc/features/inventory — HIGH
- Unity Test Framework (EditMode/PlayMode, batchmode, 1.7 stable / 2.0 experimental) — https://docs.unity3d.com/6000.3/Documentation/Manual/test-framework/test-framework-introduction.html , https://docs.unity3d.com/Packages/com.unity.test-framework@1.7/changelog/CHANGELOG.html , https://docs.unity3d.com/Packages/com.unity.test-framework@2.0/manual/whats-new.html — HIGH
- game-ci unity-builder / unity-test-runner (Unity 6 support v4.2.0+) — https://github.com/game-ci/unity-builder , https://github.com/game-ci/unity-test-runner , https://game.ci/docs/github/test-runner/ — HIGH
- Unity Personal CI license activation (UNITY_LICENSE/.ulf + email + password; no serial; manual-Personal path removed) — https://game.ci/docs/github/activation/ , https://github.com/game-ci/unity-license-activate , https://discussions.unity.com/t/unity-no-longer-supports-manual-activation-of-personal-licenses/926760 — HIGH
- Unity physics non-determinism (cross-machine FP; deterministic only same-machine + fixed step) — https://support.unity.com/hc/en-us/articles/360015178512-Determinism-with-2D-Physics , https://discussions.unity.com/t/why-unity-physics-is-not-deterministic/1667389 , https://docs.unity3d.com/6000.3/Documentation/Manual/physics-optimization-cpu-frequency.html — HIGH
- GPU Resident Drawer + BatchRendererGroup (no DOTS/ECS required; URP setup) — https://docs.unity3d.com/6000.3/Documentation/Manual/urp/reduce-rendering-work-on-cpu.html , https://docs.unity3d.com/6000.0/Documentation/Manual/urp/gpu-resident-drawer.html , https://docs.unity3d.com/6000.3/Documentation/Manual/batch-renderer-group-getting-started.html — HIGH
- Unity Terrain performance (millions of instanced details >60fps; URP terrain) — https://unity.com/blog/games/experience-the-new-unity-terrain-demo-scenes-for-hdrp-and-urp , https://docs.unity3d.com/Manual/terrain-OtherSettings.html — MEDIUM/HIGH
- Sentry Unity SDK 4.x (4.0.0 Jan 2026; 4.5.x current) — https://github.com/getsentry/sentry-unity/releases , https://blog.sentry.io/introducing-gaming-console-support-logs-user-feedback-unity/ , https://docs.sentry.io/platforms/unity/ — HIGH
- GameAnalytics Unity SDK + PostHog Unity SDK (free tiers) — https://github.com/GameAnalytics/GA-SDK-UNITY , https://github.com/PostHog/posthog-unity , https://posthog.com/docs/libraries/unity — MEDIUM/HIGH
- Unity MCP bridges (CoplayDev v9.7.0 MIT; Unity AI Beta $10/mo) — https://github.com/CoplayDev/unity-mcp , https://unity.com/blog/unity-ai-mcp-how-to-get-started , https://sorceress.games/blog/compare-the-best-ai-for-unity-coding-honest-2026-pick — HIGH
- Blender 4.5 → Unity (FBX native; glTFast; scale/coordinate caveats) — https://gamedevacademy.org/how-to-import-blender-models-into-unity-your-one-stop-guide/ , https://www.blender.org/download/lts/ — MEDIUM/HIGH
- Genre precedent on Unity (Silica, Executive Assault 2) — https://store.steampowered.com/app/1494420/Silica/ , https://store.steampowered.com/app/510500/Executive_Assault_2/ — HIGH
<!-- GSD:stack-end -->

<!-- GSD:conventions-start source:CONVENTIONS.md -->
## Conventions

Conventions not yet established. Will populate as patterns emerge during development.
<!-- GSD:conventions-end -->

<!-- GSD:architecture-start source:ARCHITECTURE.md -->
## Architecture

Architecture not yet mapped. Follow existing patterns found in the codebase.
<!-- GSD:architecture-end -->

<!-- GSD:skills-start source:skills/ -->
## Project Skills

No project skills found. Add skills to any of: `.claude/skills/`, `.agents/skills/`, `.cursor/skills/`, `.github/skills/`, or `.codex/skills/` with a `SKILL.md` index file.
<!-- GSD:skills-end -->

<!-- GSD:workflow-start source:GSD defaults -->
## GSD Workflow Enforcement

Before using Edit, Write, or other file-changing tools, start work through a GSD command so planning artifacts and execution context stay in sync.

Use these entry points:
- `/gsd-quick` for small fixes, doc updates, and ad-hoc tasks
- `/gsd-debug` for investigation and bug fixing
- `/gsd-execute-phase` for planned phase work

Do not make direct repo edits outside a GSD workflow unless the user explicitly asks to bypass it.
<!-- GSD:workflow-end -->



<!-- GSD:profile-start -->
## Developer Profile

> Profile not yet configured. Run `/gsd-profile-user` to generate your developer profile.
> This section is managed by `generate-claude-profile` -- do not edit manually.
<!-- GSD:profile-end -->

## Repo State & Commands

**There is no game code yet.** This repo is in the planning/foundation stage — the Unity project gets created during Phase 1 execution. Do not hunt for build/test commands until it exists. (When it does, this section gains: Unity batchmode test invocation, game-ci workflow triggers, and the golden-replay runner — Phase 1's plans define them.)

**Current execution status (updated 2026-07-11, after wave 1):**
- Phase 01 executing. **Wave 1 COMPLETE** on `master`: 01-01 ✓ (git hygiene + full Unity toolchain) and 01-02 ✓ (executor docs, boot-order item 7 below).
- **Unity toolchain installed on this machine:** Hub 3.19.5 (`/usr/bin/unityhub`), editor **6000.3.19f1** + linux-il2cpp + windows-mono at `~/Unity/Hub/Editor/6000.3.19f1/`. Plan 01-04 pins `ProjectVersion.txt → m_EditorVersion: 6000.3.19f1`.
- ⚠ For 01-08 (CI): game-ci `unity-builder` drifted to v5.0.0 (plan pinned v4.8.1) — re-verify before pinning; docker tags `ubuntu-6000.3.19f1-*-3.2.2` confirmed live.
- **01-03 ✓ COMPLETE:** license activated (`~/.local/share/unity3d/Unity/Unity_lic.ulf`, 2,425 B), private repo `outlast85/bz-successor` live (HTTPS remote + gh credential helper), all 3 CI secrets set, merge-gate = B. ⚠ `UNITY_PASSWORD` secret is UNVERIFIED (possible Google-SSO account) — 01-08 must re-verify before first CI run (recipe in implementation-notes.md).
- **01-04 ✓ COMPLETE:** Unity project at repo root (empty, no template), URP 17.3.0 via manifest + `UrpSetup.cs` pipeline assets (default + all 6 quality levels), `ProjectVersion.txt` pinned `6000.3.19f1 (7689f4515d75)`, 7 asmdefs with `BZ.Sim`/`BZ.Commands` engine-free — **sabotage-proven** (CS0246 on `using UnityEngine;` in Sim). Note: custom asmdefs do NOT inherit package auto-references (BZ.Editor needed explicit URP runtime ref).
- **01-05 ✓ COMPLETE:** deterministic sim substrate in `BZ.Sim`/`BZ.Commands` — `Pcg32` (official vector-pinned), `StateHash` FNV-1a64 with float quantization, `SimWorld` owned fixed-tick + self-hash, `CommandBus` drain-per-tick, `AuthorityIds`. 32/32 EditMode green, every test RED-proven; engine-free swept incl. comments (banned-token scan contract with 01-06's ArchitectureTests).
- **01-06 ✓ COMPLETE:** golden replay committed (`TestData/goldens/walking-skeleton.*`, final `0xbc41118b73bd79a4`, checkpoints 100/300/450 — stable across 4 processes, discrimination-proven) + `ArchitectureTests` trio (asmdef flags / assembly refs / 8-token banned-BCL scan over Sim+Commands, mirrored with CSHARP-STYLE both ways). Suite 44 green + 1 by-design skip. NEVER regenerate goldens casually — a golden change is a reviewed, deliberate commit.
- **01-07 ✓ COMPLETE:** walking skeleton — code-built `Boot.unity` + Bootstrap/SimDriver (only wall-clock read)/DebugOverlay/GreyboxFloor, PlayMode boot test + scene-smoke guard, `BuildScript` with verified local Linux (~92MB) + Windows (~95.5MB) exports. Landmines: standalone players don't bundle loose `Assets/Config/*.json` (Bootstrap mirrors defaults); truncated scenes open empty-VALID (smoke guard catches malformed YAML only).
- **01-08 ◐ BLOCKED on Unity credentials (the one true owner-gate):** ci.yml committed (`8a840e3`; test-runner@v4.3.1, builder@v4.8.1 — v5.0.0 declined = Cloud-Runner refactor; bump when CI warns on Node 20) + BuildScript `-customBuildPath` fix (`5990887`), both pushed. First CI run **29172278495 FAILED**: Unity license activation → `core.cloud.unity3d.com/api/login` HTTP **401** ("Access token unavailable; failed to activate ULF"). ci.yml wiring verified correct — this is NOT a workflow bug, it's the credential gate. **Owner must:** sign in email+password (not Google) at id.unity.com incognito; if it fails → Account→Security→set a Unity password; then `gh secret set UNITY_PASSWORD -R outlast85/bz-successor` and `gh run rerun 29172278495 -R outlast85/bz-successor`. Do NOT burn CI retries before the password works.
- ✅ **Magenta floor FIXED** (`5349c7a`, LOCAL-ONLY — held from push so it rides the password-gated CI re-run in one clean pass, not a guaranteed-fail run). `Assets/Resources/GreyboxFloor.mat` (committed URP Lit grey) + `GreyboxMaterialSetup.cs`; GreyboxFloor now `Resources.Load` instead of stripped `Shader.Find`. Screenshot-verified grey (`~/Desktop/bz-floor-fixed.png`); suite 46+1skip / PlayMode 1; goldens untouched.
- ⚠ **origin is behind local** by `5349c7a` (floor) + doc commits — deliberate hold. First action after password fix: push (fires the clean CI run), watch green, then the deliberate red-commit sabotage proof, then owner runs the CI Linux artifact.
- After 01-08 green: phase verification (gsd-verifier, sonnet) + PROCESS.md close ritual (HTML report + owner quiz ≥80% + teach-back; no feel gate this phase — nothing feel-touching shipped).

Commands that exist today:
- **Commit ONLY via** `gsd-sdk query commit "<message>" --files <paths...>` — never plain `git commit`. This keeps GSD state and planning artifacts consistent. Small message convention: `docs(01): ...` for phase-scoped docs.
- Live project status: `.planning/STATE.md`. Phase pipeline: `/gsd-plan-phase N` → `/gsd-execute-phase N` (see GSD Workflow Enforcement above).
- Showing documents to the owner: open them on his screen with `xdg-open <file>` — he reads files/browser tabs, not long chat dumps (they often don't render for him).

## Read This First (fresh-instance boot order)

1. `.planning/STATE.md` — where the project actually is right now
2. `.planning/PROJECT.md` — vision, four feel pillars, Strategic Identity (SCOUT/JAM/HOLD/BREAK), constraints, **Key Decisions table**
3. `.planning/ROADMAP.md` — the 12 phases of Milestone 1 and their success criteria
4. `.planning/PROCESS.md` — the phase ritual (law, see below)
5. `.planning/research/STACK.md` — authoritative versions (Unity 6.3 LTS, FishNet ≥4.6.20R, Steamworks.NET, game-ci); `UNITY-COMMUNITY-INTEL.md` — 14 verified findings, cite by number; `ARCHITECTURE.md` — seam principles are canon but it predates the engine switch (engine specifics superseded by STACK.md)
6. `.planning/design/map-01.md` + sketch — the signature map (Crown Basin: main valley road, elevated HIGH RIDGE side path, the Crown hill)
7. `docs/agent/CSHARP-STYLE.md` + `docs/agent/UNITY-PATTERNS.md` — **required reading before writing any C#**: the asmdef seam graph, the forbidden-in-`BZ.Sim` API list, the `.meta` atomic-pair discipline, and the sabotage-checked test Definition-of-Done for executor agents

## Locked Decisions — do not reopen

- **Merge gate: Option B — stop-the-line process law (owner decision 2026-07-12, $0).** Red tests/CI = NO new work starts until green. Every session enforces this; no GitHub branch protection exists to catch you. (Upgrade path to enforced rulesets = GitHub Pro + one ruleset, only if the owner reopens it.)
- **Engine: Unity 6.3 LTS. FINAL.** Owner decided 2026-07-11 after a full Godot/Unity/Unreal discussion. Never relitigate, never suggest switching. The code-first discipline (minimal scenes, logic in plain C#, prefabs wired in code, asmdef-enforced Sim/Commands/Net/View seams) is a binding condition of that decision.
- Milestone 1 = basic game only: skirmish vs AI + 1v1 PvP. 5v5 commander mode, campaign, classic 3-4 player strategy, F2P skins = later milestones.
- Economy: pool control is THE core loop (extractors on metal pools primary; wreck salvage secondary). Units cost metal + a pilot.
- Single-player runs as the 1-peer case of the server-authoritative sim from day 0; netcode is additive at Phase 12, never a retrofit rewrite.
- Never predict mass RTS units over the network — prediction is for player tanks only (Silica postmortem, INTEL finding 4).
- Full list with rationale: PROJECT.md → Key Decisions.

## Working With the Owner (Gal)

- Non-coder AI orchestrator: plain language, short answers, no jargon without a one-line translation. Code is never the deliverable to him — running builds, documents, and sketches are.
- He is the **feel instrument**: feel gates are his signature, judged on RTX-3050-capped settings, never on his 5090.
- One question at a time; when he repeats a topic, stop advancing and discuss it properly.
- Installs/downloads need his prior approval (the Phase-1 Unity toolchain is already approved; anything beyond it: ask). Never delete files without permission. Never push to main-equivalents without the workflow.
- If he shares a video link, actually watch it (yt-dlp + frames + transcript — downloads pre-authorized).

## Model Policy (owner directive — "quality where needed")

Durable rule: the strongest model available in the session handles the highest-judgment work — plan authorship and critical-path code (foundational sim/seams/replay, silently-dangerous netcode/determinism/secrets, product-soul feel/AI-commander). Volume execution/research → Opus; mechanical/checking → Sonnet. **Do not assume Fable access** — a temporary Fable arrangement existed 2026-07 for the foundation work; if the session model is Opus, Opus is the top tier. Full criteria: `.planning/PROCESS.md` → Model Policy.

## Phase Ritual (project law)

Read `.planning/PROCESS.md` before planning or closing any phase. Non-negotiables: blindspot pass before each PLAN.md; PLAN.md leads with "Decisions most likely to change"; executors keep `implementation-notes.md` per phase (deviations logged or verification fails); every test must be sabotage-checked (proven able to fail); every phase closes with an HTML report + quiz the owner must pass (≥80% + teach-back) AND the feel gate where the phase touches feel, judged on RTX-3050-class settings.
