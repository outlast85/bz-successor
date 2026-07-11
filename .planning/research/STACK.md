# Stack Research

**Domain:** Free-to-play 3D multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 spiritual successor), Steam / Windows + Linux, built end-to-end by AI agents for a solo non-coder founder
**Researched:** 2026-07-11 (Unity rewrite)
**Confidence:** HIGH (engine, license, Steam, testing, rendering, netcode pick), MEDIUM (exact FishNet patch tag, our-workload-at-scale — which the Phase-2 spike proves)

> **Engine decision: Unity 6 LTS — owner call 2026-07-11; supersedes the Godot 4.7 recommendation that this file previously carried (preserved in git history).** The engine question is **settled and not reopened here.** Genre precedent (Silica, Executive Assault 2 — the two closest commander+soldier hybrids — both ship on Unity), turnkey server-authoritative prediction netcode, the largest ecosystem/addon safety net, and the owner's ability to drive the editor + Unity AI himself decided it. This rewrite pins the Unity toolchain around the project's **locked CODE-FIRST condition**: minimal scene-file surface, all gameplay/sim/netcode in plain C#, prefabs wired from code where practical — so AI agents stay fast and diffs stay reviewable.

---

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

The **honest risk is unchanged in shape but smaller in stakes than under Godot**: Unity's *capability* at this genre/scale is proven, so the early spike (Phase 2) is no longer an engine go/no-go — it is a **pipeline + scale proof** on the RTX-3050 bar (our agent/CI pipeline, FishNet prediction feel on a custom controller, and units-at-scale rendering). See **Roadmap Implications**.

---

## Engine — Settled: Unity 6.3 LTS

**Pin: Unity 6.3 LTS — version stream `6000.3.x` (latest patch `6000.3.17f1` as of research; pin the exact patch).**

| Property | Detail | Confidence |
|---|---|---|
| **LTS stream** | 6.3 is the **first LTS since 6.0** (6.1 and 6.2 shipped as "Supported Updates"). Pin **6.3 LTS**, not the newer **6.4/6.5 Supported Updates** — LTS = the ~2-year support window + bugfix-only churn a solo AI-driven production wants. | HIGH |
| **Support window** | **6.3 LTS supported to December 2027** (6.0 LTS ends Oct 2026 — too soon to start on). | HIGH |
| **Personal license** | **Free below $200k/yr revenue + funding** (raised from $100k). **No Runtime Fee** (cancelled Sept 2024). Above the threshold: Unity Pro (~$2,200/yr/seat). For an F2P game under $200k → **$0**. | HIGH |
| **Splash screen** | The "Made with Unity" splash is **optional / removable for Personal on Unity 6** — a polished F2P launch keeps no forced branding. | HIGH |
| **Linux editor** | **Officially supported** (Ubuntu is the officially-supported distro; Hub installs on Ubuntu, community-works on Fedora/Debian/Mint). Wayland support is experimental → run the editor under X11. Owner's Linux dev box is first-class here. | HIGH |
| **Unity Hub on Linux** | Supported (AppImage / `.deb`); manages editor versions + the `.ulf` license file the CI flow depends on. | HIGH |

**Licensing revisit trigger (log it):** the moment trailing-12-month revenue **or** funding approaches **$200k**, Unity Pro seats become mandatory. That is a *success-problem* budget line, not a launch blocker — but the roadmap should carry it as a known future cost the Godot/MIT path would not have had.

**What the code-first condition buys back the AI-legibility that Unity's YAML/GUID scenes cost:** Unity's `.unity`/`.prefab` files are GUID-heavy and merge-hostile — the exact weakness that made Godot look better on paper. The **entire mitigation is the locked code-first discipline**: keep scenes near-empty, build the world in C#, drive config from small flat ScriptableObjects, and let **assembly-definition (`asmdef`) references enforce the architecture seams at compile time** (stronger than a runtime grep test). Under this discipline the AI reviews `.cs` + tiny YAML, not sprawling scene graphs. This is not optional polish — it is the condition that makes Unity workable for this workflow, and Phase 1 must establish it.

---

## Netcode — The Headline Decision: FishNet (Free)

**Model: server-authoritative + client-side prediction & reconciliation for the player tank; snapshot interpolation + interest-managed sync for the hundreds of RTS units. NOT deterministic lockstep.** (Same architecture the shipped hybrids use; unchanged from the Godot analysis — only the library changes.)

### The call: FishNet vs Netcode for GameObjects vs Photon Fusion 2

**WINNER: FishNet (Free). Confidence: HIGH.**

| Criterion (weighted for F2P + cost-conscious + prediction-critical) | **FishNet (Free)** | Unity NGO | Photon Fusion 2 |
|---|---|---|---|
| **Client-side prediction + reconciliation built-in** | ✅ Mature `PredictionManager`, replicate/reconcile | ❌ **Not built in** — "under consideration" on the roadmap; you build CSP yourself | ✅ Built-in prediction (strong) |
| **Cost model for F2P (population = ?)** | ✅ **Free, no CCU cap, no fees, ever** | ✅ Free | ❌ **CCU-metered**: ~$125/mo@500 CCU, ~$500/mo@2000 CCU; true server-authority also needs your **own paid dedicated host** on top |
| **Interest management / AOI for hundreds of units** | ✅ ObserverManager + **Level-of-Detail** (LOD supports prediction reconciles) | ⚠️ Basic visibility; scale work is DIY | ✅ Interest management |
| **Steam-relay transport (no server fleet)** | ✅ FishySteamworks / FishyFacepunch (SDR) | ⚠️ via Unity Transport + community Steam adapter | ⚠️ Photon cloud relay (not Steam; per-CCU) |
| **License / source access for an AI to read** | ✅ Free, permissive, full source on GitHub | ✅ Source available | ⚠️ Closed SDK |
| **Active 2026 development** | ✅ Actively developed through 2026; **free LTS** ("R" releases) | ✅ Unity-maintained | ✅ Photon-maintained |

**Why FishNet, in one paragraph:** the single feature this project's non-negotiable crisp-tank feel needs most is **client-side prediction + reconciliation**, and it is exactly the feature **NGO does not ship** ("barely usable for any game with character movement" is the community verdict on NGO-without-CSP). Photon Fusion 2 *has* excellent prediction, but it is **CCU-metered and, for real server authority, wants your own paid dedicated server on top of per-CCU fees** — precisely the recurring, population-scaling cost an F2P game with uncertain revenue and a "no server fleet at launch" budget must avoid (more concurrent players would literally raise the bill). **FishNet is free with no CCU paywall, ships mature prediction/reconciliation, has interest-management + LOD for the unit swarm, rides Steam Datagram Relay via a maintained transport, and is fully readable by the AI.** It wins on the two axes that matter most here — prediction maturity and F2P economics — and ties or leads elsewhere. Fusion 2 remains the fallback *only* if FishNet's prediction ever proves insufficient AND the game earns enough to absorb CCU + hosting; NGO is not a serious contender for a prediction-critical shooter.

### How FishNet maps to THIS game's two netcode layers

- **The tank (FPS-crisp layer) — custom kinematic controller, NOT `CharacterController`/`Rigidbody`:** FishNet's prediction is **state-based, not physics-locked**. You implement a `Replicate` method (your input struct: thrust, steer, strafe, fire) and a `Reconcile` method (your state struct: position, velocity, hover height, attitude), set the object's **Prediction Type = "Other"** (the non-physics path — distinct from the Rigidbody path), and FishNet handles rollback + resimulation. This is a **perfect fit for a custom kinematic hovertank integrator over raycasts** — no Rigidbody, no `CharacterController`, no dependence on Unity physics determinism. (FishNet even ships a Rigidbody-prediction correction type specifically because Unity physics is *non*-deterministic — a custom kinematic integrator sidesteps that class of bug entirely.)
- **RTS units (dozens–hundreds) — server-authoritative + snapshot interpolation:** simulate on the server, replicate to clients at a **lower send rate** with **client-side interpolation**, and gate by **ObserverManager + Level-of-Detail** so distant/hidden units cost little bandwidth. The observer/AOI layer **doubles as fog-of-war and the primary anti-cheat surface** (a client is never sent what it shouldn't see) — the roadmap already leans on this in Phase 12.
- **Transport / NAT / relay — Steam Datagram Relay, $0 infra:** **FishySteamworks** (uses Steamworks.NET; Heathen-maintained fork is the live one) routes peer-to-peer over **SDR via `ISteamNetworkingSockets` `CreateListenSocketP2P`/`ConnectP2P`** — connect-by-SteamID, **hides player IPs, Valve-relayed / DDoS-shielded, no port-forwarding, no monthly servers**. This satisfies the "listen-server / Steam relay first" budget constraint exactly. (Do **not** use the deprecated `ISteamNetworking` legacy P2P API — Valve may remove it.) ENet/Unity Transport stays available for LAN/dev and the future dedicated-server escape hatch.
- **Anti-cheat posture (F2P):** the real defense is **server authority + input validation + interest-managed sync**, plus connect-by-SteamID and **VAC** at launch. **No kernel-level anti-cheat** (see What NOT to Use — it breaks Linux/Steam Deck and is overkill pre-population).
- **Net-conditioning for tests:** FishNet ships a **latency/jitter/packet-loss simulator** — the net-sim test layer asserts prediction/reconciliation behaves under lag in CI.

**Confidence:** HIGH on the pattern and the FishNet call. MEDIUM only on the exact patch to pin and on *our specific* 10-player × hundreds-of-units workload holding at 60fps on the 3050 — which is what the Phase-2 spike measures.

---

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

> **Version-pinning note:** pin the exact Unity patch (`6000.3.17f1`) and the exact FishNet/Steamworks.NET/transport tags via UPM manifest + a committed lockfile; upgrade Unity **deliberately** and re-run the addon-compat + CI-license check on every bump. Unity `.3` LTS patches are bugfix-only, which is the point.

### Rendering Units-at-Scale — WITHOUT a full DOTS commitment

The 4-economy worst case needs hundreds of units on screen at 60fps on a 3050. The sane 2026 answer is instanced rendering driven from data — **no `Entities`/full-DOTS commitment required**:

| Approach | Use it for | Notes |
|---|---|---|
| **GPU Resident Drawer** (URP, Unity 6) | Many `MeshRenderer` GameObjects (buildings, static-ish props, moderate unit counts) | Uses **BatchRendererGroup (BRG)** under the hood; **does NOT require any DOTS/ECS package**. Turn-on: Graphics → *BatchRendererGroup Variants = Keep All*; URP Asset → SRP Batcher on; *GPU Resident Drawer = Instanced Drawing*; renderer path **Forward+**. Cuts CPU up to ~50%. Needs a DOTS-instancing-compatible shader (URP Lit/Simple Lit qualify). |
| **`Graphics.RenderMeshInstanced` / `RenderMeshIndirect`** | The **sim-driven unit swarm** — transforms come from packed arrays, no GameObject per unit | Immediate-mode, code-first, one call renders large batches. This is the Unity equivalent of the Godot plan's `MultiMesh` path and the **preferred pattern for the RTS army**: the sim owns positions in arrays, rendering reads them. |
| **BatchRendererGroup (raw API)** | If you need custom culling/LOD on the swarm beyond the above | Lower-level; only if profiling demands it. Still no ECS required. |

**Avoid:** one GameObject + MeshRenderer + per-unit `MonoBehaviour` for the swarm (the classic "collapses at ~50–100 moving units" trap) and **avoid committing to Entities Graphics / full DOTS** (churny, steep, AI-legibility burden — see What NOT to Use). The unit sim is authored **data-oriented in plain C#** from Phase 1 so the rendering path is instanced from day one.

### Terrain for large lunar/canyon maps

| Piece | Pick | Why |
|---|---|---|
| Ground / heightfield | **Unity Terrain** (built-in, URP terrain shader) | Built-in LOD + GPU-instanced detail/rocks; renders millions of instanced details >60fps; heightmap authoring fits AI + Blender. |
| Canyon walls / overhangs / hero rocks | **Mesh props from Blender** | Terrain heightmaps **can't do vertical walls/overhangs** — the canyon vistas need mesh cliffs. Combine terrain (ground) + instanced mesh rock props (walls). |
| Climb limits / LOS masking (Phase 5) | Sample terrain height + slope in the **sim**, not the renderer | Per-class climb + hull-down/arc-over-ridge are gameplay queries on the heightfield — keep them in the fixed-tick sim so they're testable and net-authoritative. |

Ship **High / Low URP quality assets** and tune detail density against the **RTX-3050 @ 60fps** budget (the 5090 is not the reference machine).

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

---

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

Unity Personal activation in CI is a **known-brittle, must-solve-in-Phase-1** step (it silently blocks every build and test job until it works):

1. **Secrets required (Personal):** `UNITY_LICENSE` (the full contents of your `.ulf` file), `UNITY_EMAIL`, `UNITY_PASSWORD`. **No serial** — serials are Pro-only.
2. **The gotcha:** Unity **removed the old in-CI "manual activation" path for Personal** (the `requestManualActivationFile` → upload `.alf` to Unity's portal → download `.ulf` flow is dead for Personal licenses). Do not build the CI around it.
3. **The working flow:** activate **once on a local Unity Hub** (the owner already runs Hub on the Linux dev box) → grab the generated `.ulf` (Linux path: `~/.local/share/unity3d/Unity/Unity_lic.ulf`) → paste its **contents** into the `UNITY_LICENSE` GitHub secret. game-ci's `unity-builder@v4` / `unity-test-runner` then activate per-job from those three secrets. (game-ci's puppeteer-based `unity-license-activate` can automate the initial `.ulf` fetch if the manual grab is awkward.)
4. **Pin it:** treat "green CI build + test with an activated Personal license on Linux runners" as an explicit Phase-1 success criterion — it gates every downstream phase.

---

## Agent-Driven Unity — Code-First Conventions (Phase-1 executor guide)

The CODE-FIRST condition is what makes Unity safe for AI-only development. Phase 1 must commit these as the executor definition-of-done:

- **Assembly layout (`asmdef`) = the architecture seams, compile-enforced.** Split into `BZ.Sim` (pure C#, no rendering/`UnityEngine` UI deps where practical), `BZ.Commands`, `BZ.Net` (FishNet glue), `BZ.View` (rendering/HUD), `BZ.Tests`. **`asmdef` references make it a *compile error* for `Sim` to reference `View`/`Net`** — a stronger guard than a runtime grep, and it directly implements the ROADMAP's `sim/` / `commands/` / `net/` / `view/` seams with an `authority` field on every entity.
- **Minimal scenes.** One bootstrap scene with a single entry `MonoBehaviour` that **builds the world in C#**. Systems are instantiated in code; nothing important lives in the scene graph. Result: `.unity` files stay near-empty → tiny, reviewable YAML diffs.
- **Prefab-from-code + ScriptableObject config.** Reference prefabs through a **ScriptableObject registry** (flat, small YAML that diffs cleanly) or Addressables, and **instantiate/wire from C#**. Prefer ScriptableObject data assets over deep prefab hierarchies for anything an agent will edit.
- **YAML / `.meta` hygiene.** Set **Asset Serialization = Force Text** and **Visible Meta Files** (both default in 6.x — verify). **Commit every `.meta`; never casually delete/regenerate one** (its GUID is the reference key — a changed GUID silently breaks links). Enable **UnityYAMLMerge (Smart Merge)** for the rare scene/prefab merge. Keep `ProjectSettings/` in text.
- **C# style guide for agents.** Microsoft C# conventions + Unity specifics: `[SerializeField] private` over public fields; **cache references** (never `GameObject.Find` in hot paths); **no per-frame allocations / LINQ in the sim loop**; sim logic runs in FishNet **`TimeManager.OnTick`** (fixed tick), **not** `Update()`; prediction inputs/states are **structs**; deterministic-friendly math (quantize what you golden-compare). This guide replaces the Godot-era "GDScript style guide" line in the roadmap — and note it is a **tailwind**, not a cost: the earlier constraint "LLMs know Unity C# better than GDScript" now works *for* the project.
- **MCP is optional.** CLI/batchmode is the primary agent workflow (build/test via `Unity -batchmode -runTests`). The CoplayDev MCP bridge is a convenience for scene/console inspection, not a dependency.

---

## Installation (get owner sign-off before third-party installs/downloads)

```bash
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
```

---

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

---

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

---

## Stack Patterns by Variant (Phase-2 spike outcomes)

The Phase-2 spike is now a **pipeline + scale proof**, not an engine verdict. Its outcomes tune the stack; **none flips the engine**:

**If the spike PASSES (4-economy worst case + FishNet prediction hold 60fps on RTX-3050):**
- Lock **Unity 6.3 LTS + FishNet + Steam SDR**, data-oriented sim + instanced rendering. Proceed to gameplay.

**If it fails on CPU (unit sim), not rendering/net:**
- Move the hot unit-sim loop to **Burst-compiled Jobs** (C# Job System — *not* full ECS), keep everything else plain C#. Surgical, no engine or architecture change.

**If it fails on rendering scale:**
- Escalate the swarm to **raw BatchRendererGroup with custom culling/LOD**; only if that fails, evaluate targeted **Entities Graphics** for the swarm alone — the last resort, kept off the critical path.

**If it fails on netcode scale (bandwidth/tick for the unit count):**
- Tighten **ObserverManager LOD + AOI** and drop the authoritative unit send-rate first; Fusion 2 is considered only if that fails *and* the economics later allow it.

**If dedicated servers ever become justified (post-launch):**
- Add **Unity headless server builds** (ENet/UTP) alongside Steam relay; keep relay for matchmaking/NAT. Additive — the server-authoritative model already assumes it.

---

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

> **Compatibility gotcha:** on every Unity patch bump, re-verify FishNet, Steamworks.NET/FishySteamworks, Sentry, and the UTF version all support the target before upgrading — and re-run the **CI license activation** (it is the fragile link). The UPM `packages-lock.json` + a committed editor-version pin are what keep CI green.

---

## Roadmap Implications (for the roadmap author)

The engine flip changes two phases materially and adds one standing cost. **The ROADMAP.md still contains Godot-era language (Phase 1 "Godot 4.7.x pinned", "GDScript style guide"; Phase 2 "can Godot hold ... or pivot to Unity 6 + Fishnet"; Overview "Godot 4.7"); those must be rewritten to the below.**

1. **Phase 1 (Foundation) — re-pin to Unity + add the license gate.** Establish: **Unity 6.3 LTS (`6000.3.x`)** pin; the **`asmdef`-enforced** `Sim`/`Commands`/`Net`/`View` seams with an `authority` field per entity (asmdef refs replace the Godot runtime seam-grep and are stronger); **UTF (EditMode/PlayMode) + headless batchmode sim + game-ci** in GitHub Actions with a "every scene/prefab loads" gate; and — **the new hard gate — Unity Personal CI license activation** (local `.ulf` → `UNITY_LICENSE` secret; the ALF-in-CI path is dead). The executor guide becomes a **C# style guide + code-first Unity conventions** (minimal scenes, prefab-from-code, ScriptableObject config, Force Text, `.meta` hygiene) — and this **removes** the old GDScript-idiom risk (C# is the AI's strongest game language), turning a former headwind into a tailwind.

2. **Phase 2 (Spike) — reframed from engine go/no-go to PIPELINE + SCALE proof. Delete the verdict-flip/pivot clause.** Unity is **proven at this genre and workload** (Silica, Executive Assault 2, thousands of RTS/hybrid titles) — there is no engine to fall back from. The spike now proves **our** three unknowns on the **RTX-3050 bar**: (a) the **agent + CI pipeline** can produce a headless Unity build from Linux green-to-red; (b) **FishNet client-side prediction + reconciliation feels crisp on the custom kinematic hovertank controller** under the net-condition simulator; (c) the **4-economy worst-case unit count renders (GPU Resident Drawer / `RenderMeshInstanced`) and simulates at 60fps** on a 3050. Outcome is **PASS-or-tune** (see Stack Patterns by Variant: Burst Jobs / raw BRG / AOI tightening), **never PASS-or-switch-engines**. It remains a throwaway prototype, archived not carried forward.

3. **Design the tank as a custom kinematic, fixed-tick controller from day one** (Phase 3). It is load-bearing three ways: feel (crisp prediction), testability (logic-level golden replay), and netcode (FishNet Prediction Type "Other" fits it exactly, and it sidesteps Unity's non-deterministic physics).

4. **Author the unit sim data-oriented from Phase 1**, so the instanced rendering path (no GameObject-per-unit) is the default the whole game is built on — not a late retrofit.

5. **Defer Steam Inventory/skins to a late phase** (skins ship only after the game is fun, per PROJECT.md) — but **validate Steamworks.NET init + FishySteamworks SDR relay early** (Phase 2/12 touch it) since the relay is the multiplayer transport, and connect-by-SteamID is the anti-cheat + fog-of-war-adjacent surface.

6. **Carry the Unity Personal → Pro cost as a standing line item.** Above **$200k** revenue/funding, Pro seats (~$2,200/yr) become mandatory — a success-problem the MIT/Godot path would not have had. Not a blocker; log it in Key Decisions.

---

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

---
*Stack research (Unity rewrite) for: F2P 3D multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 successor), AI-agent-driven solo dev, code-first discipline*
*Engine decision: Unity 6.3 LTS — owner call 2026-07-11 (supersedes the Godot 4.7 recommendation preserved in git history)*
*Researched: 2026-07-11*
