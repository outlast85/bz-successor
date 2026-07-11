# Feature Research

**Domain:** Free-to-play multiplayer hybrid FPS/RTS hovertank game on Steam (spiritual successor to Battlezone 98)
**Researched:** 2026-07-11
**Confidence:** MEDIUM-HIGH (genre feature set and failure patterns are HIGH; F2P table stakes HIGH; differentiator viability and live community demand size are MEDIUM — a small, passionate niche)

---

## The One Insight That Shapes Everything

The Battlezone: Combat Commander community stated the entire genre's problem in one line:

> **"FPS players don't want to think. And RTS players don't want to die."**
> — Steam discussion, "Where is the new Battlezone"

Every FPS/RTS hybrid that failed did so because it forced *one player* to be both an RTS player and an FPS player at the same time, badly. This project's core design already answers that conflict structurally, and that is its single biggest asset:

- **5v5:** ONE human is the RTS player (top-down commander, never drives). FOUR humans are FPS players (cockpit captains who *drive and shoot*, and issue orders through BZ-style quick menus — they never micro a base). The two psychologies are separated by role, not crammed into one skull.
- **1v1 / solo:** the diegetic **drone view** lets a single player flip between fighting and commanding *at their own pace* — it's the pacing valve BZ98's near-useless satellite view never was.

Every finding below reinforces this: the failures come from split attention, un-teachable command roles, and empty lobbies. The winners come from faithful feel, cheap-to-populate modes, and honest monetization. **Protect the role separation and the onboarding, and this game can occupy a niche that fans openly say is empty.**

---

## Feature Landscape

### Table Stakes — Tier 1: F2P Steam Multiplayer 2026 (platform layer)

These are the "you don't get credit, you get punished for missing them" features. A 2026 Steam F2P PvP release without these reads as unfinished or abandonware.

| Feature | Why Expected | Complexity | Notes / Dependencies |
|---------|--------------|------------|----------------------|
| Server-authoritative netcode | Anti-cheat, fairness, and F2P credibility all depend on it; listen-server-only is a red flag for competitive play | HIGH | Foundation for anti-cheat, ranked, and 5v5. PROJECT budget = listen-server/Steam relay first, dedicated later. Authority must live on the host/server even in relay mode. |
| Lobbies + party/friend invites | Players expect to queue with friends and see a lobby before a match | MEDIUM | Steam matchmaking + Steam friends API. Prerequisite for 5v5 team assembly. |
| Matchmaking (skill-aware) | Modern PvP expects to be matched near your skill; random stomps kill F2P retention | MEDIUM-HIGH | Needs population. Mitigation (per PROJECT): bots backfill empty seats so queues resolve at low pop. Full SBMM/ranked can come in v1.x. |
| Account progression (levels/unlocks) | The dopamine spine of F2P; players expect to "earn" between matches | MEDIUM | Cosmetic-only unlocks. Do NOT gate power behind levels (see anti-features). |
| Cosmetic store via Steam Inventory Service | Steam-native cosmetic economy is the expected, trusted F2P purchase path | MEDIUM | Steam Inventory Service + Microtransaction API + Item Store (Steam-hosted web store). Steam does the heavy lifting; itemdefs + prices + purchase callback. Ship AFTER the game is fun. |
| Controller support + full rebinding | Steam Input is baseline; a hovertank sim begs for a gamepad | MEDIUM | Steam Input handles remapping. Keyboard rebinds also mandatory. |
| Settings: graphics/audio/keybinds | Non-negotiable PC hygiene; GTX 1060-class perf floor per PROJECT | MEDIUM | Perf-scaling options matter given the mid-range GPU bar. |
| Accessibility baseline | 2026 expectation and Steam is actively pushing it | MEDIUM | Colorblind modes (esp. for the green-phosphor HUD + red/blue faction telemetry), subtitles/captions for barks + radio chatter, UI scaling, remappable controls, reduced-motion option. Steam Deck Verified is a growing expectation, not yet a hard requirement. |
| Anti-cheat posture | Competitive F2P without visible anti-cheat invites cheaters day one | MEDIUM (integration) / HIGH (server-auth design) | VAC is free/native. EAC or BattlEye are the industry-standard "we're serious" signal for competitive F2P. Server-authoritative sim is the real defense; client anti-cheat is the deterrent. |
| Interactive tutorial / onboarding | The #1 thing every failed hybrid skipped (see failure analysis) | MEDIUM-HIGH | The mini-campaign IS the onboarding. Must teach drive → fight → snipe → build → command gradually. This is table stakes, not a nice-to-have. |
| Cross-play (Win + Linux) | Two desktop targets in one player pool; splitting it at low pop is fatal | LOW-MEDIUM | Same binary logic; PROJECT already targets both. Trivial vs. cross-platform-across-vendors. |
| Reconnect / host-migration grace | Matches that die when one person drops feel broken | MEDIUM | Especially load-bearing for 5v5 where the commander dropping = match over (see commander risk). |

### Table Stakes — Tier 2: The Battlezone Formula (genre-faithfulness layer)

These are table stakes *for the target audience specifically*. BZ fans will not accept a "successor" that is missing any of these — they are the reason the niche exists and stays unfilled. Sourced from PROJECT's frame-by-frame video analysis and cross-checked against the community's own "what makes BZ, BZ" statements.

| Feature | Why Expected | Complexity | Notes / Dependencies |
|---------|--------------|------------|----------------------|
| Hovertank feel: floaty momentum, drift, terrain-hugging, nose pitch over crests | THE signature. Community calls the "floaty, delayed" hover the whole point. Get this wrong and nothing else matters. | MEDIUM-HIGH | Feel pillar #1, non-negotiable. Modernize *input responsiveness*, keep the float. First feel-gate. Everything else depends on the tank existing. |
| Cockpit-first HUD: dashboard frame, green phosphor mono HUD, circular radar, rear-view mirror, scrap/pilot counters, labeled targets w/ range, lead reticle | The cockpit is the emotional home of BZ; it's how you *are* the tank | MEDIUM | Feel pillar #1. Colorblind alt-palettes required (green phosphor is an accessibility hazard). |
| Weapon variety w/ distinct personalities (cannon/AT, minigun, mortar, rockets, terrain-wave "fun" weapon) | BZ arsenals have character; sameness is a betrayal | MEDIUM | Distinct feel/sound/role per weapon. The novelty "thumper-style" weapon is part of the charm. |
| Recycler → geyser deploy → base build chain (factory, turrets, scavengers, tugs) | The RTS half. Without base-building it's just a shooter, not BZ | MEDIUM-HIGH | Feel pillar #2. Depends on resource system + unit spawning + AI. |
| Two-resource economy: scrap (harvested salvage) + pilots (finite crew, every unit costs one) | The core BZ tension. PROJECT flags this as "worth preserving exactly" | MEDIUM | Pilots-as-hard-cap is the strategic knob that makes snipe/hijack matter (steal a tank = steal a pilot). |
| Numbered quick-command menus usable while driving (Follow, Attack, Go To Nav, Defend, Hunt, Get Repair/Reload, Recycle) | Commanding *without stopping the fight* is the BZ magic trick | MEDIUM | Feel pillar #2. This is ALSO the 5v5 captain interface — build it once, reuse everywhere. Depends on units + AI existing to obey. |
| Constant unit voice barks ("Recycler here", "Protecting the flock", "You're the boss") | Barks are the soul/personality; they make the army feel alive and legible | LOW-MEDIUM | Cheap, huge feel payoff. Doubles as accessibility (audio status). AI-gen VO pipeline fits solo dev. |
| Eject / on-foot pilot + sniper rifle + hijack an enemy tank | Feel pillar #3. The "get out and steal his tank" moment is uniquely BZ | MEDIUM | Depends on on-foot mode + pilot entity + eject/enter. Fragile-on-foot is deliberate. |
| Retro-modern sci-fi vibe: low-poly silhouettes + modern lighting; iconic vistas (Earth over lunar horizon, canyon geysers, lit night bases) | Feel pillar #4. Community *explicitly wants better terrain/rocks than 1998* — validates the hybrid look | MEDIUM | Achievable solo; ages well. Legally-clean original lore/factions (no BZ trademark terms). |
| Solo Instant Action skirmish vs AI | BZ players expect to play alone against a competent AI, forever | MEDIUM-HIGH | De-risks F2P cold-start: fun without any population. Depends on skirmish AI commander. |
| Mini-campaign (3–5 missions) w/ radio chatter + debrief screens | BZ's identity includes scripted missions + story radio + painted debriefs | MEDIUM-HIGH | Doubles as the tutorial. Multi-objective missions (build + defend waves + investigate + tug-retrieval) per frame analysis. |

### Differentiators (Competitive Advantage)

These are where the game competes. They align with PROJECT's Core Value ("the things 1998 couldn't do") and directly answer the genre's split-attention failure. Do NOT try to differentiate on the platform layer — differentiate here.

| Feature | Value Proposition | Complexity | Notes / Dependencies |
|---------|-------------------|------------|----------------------|
| **5v5 human commander mode** (1 top-down commander + 4 cockpit captains/side) | The flagship. **No shipping game has this exact structure at this scale.** It's the structural answer to "FPS players don't want to think, RTS players don't want to die" — it separates the two psychologies by role | HIGH | The single biggest risk AND biggest moat. Depends on: netcode, RTS overhead layer, captain quick-menus (already built for Tier 2), squad AI, lobby/party, and — critically — a commander onboarding + bot-commander fallback (see Commander Risk section). PROJECT: "last thing we ever cut." |
| **Drone view for base management** (1v1 + solo) | Diegetic, killable, jammable top-down control that replaces BZ98's useless satellite view. Fixes the "control two places at once" flaw the community named as BZ's core weakness | MEDIUM-HIGH | Shares the overhead RTS-control tech with 5v5 commander mode — build the control layer once, expose it two ways. "Killable/jammable" depends on the EW/drone systems below. |
| **Modern warfare tech sandbox:** combat/recon drones, jamming/EW, guided munitions, satellite scans | Gives the retro shell modern tactical depth; a reason for lapsed BZ fans to come back | MEDIUM-HIGH | EW/jamming is the balancing lever that makes drone view and recon *counterable* (anti-"perfect information"). Layered feature — ship a subset in v1, expand. |
| **Smart AI units** (flank, retreat, call out contacts) + **skirmish AI commander** | Makes solo/co-op-vs-bots genuinely fun and makes barks meaningful; competent AI is what BZ fans praise and Silica lacked | HIGH | Hardest thing to do well; also the thing that makes solo mode a real product and backfills MP seats. Bot *commander* quality caps how well 5v5 survives a no-commander lobby. |
| Retro-modern hybrid art direction | Distinctive shelf presence; community asked for exactly this ("keep the silhouettes, fix the rocks") | MEDIUM | Also a *differentiator* vs. the remasters, which look dated. Achievable by a solo AI-asset pipeline. |

> **Reality check on differentiators:** these are *novel and unproven at scale.* The 5v5 commander mode has never shipped successfully in this form — that's the opportunity and the danger. Treat it as the highest-research phase.

### Anti-Features (Deliberately Do NOT Build)

Two buckets: (1) F2P monetization patterns that poison a competitive strategy game, and (2) design traps that killed the specific hybrids we're succeeding.

#### Monetization anti-features (poison — never build)

| Anti-Feature | Why It Gets Requested | Why It Poisons THIS Game | Do Instead |
|--------------|----------------------|--------------------------|------------|
| Pay-to-win (any purchasable gameplay advantage: units, stats, faster economy, better weapons) | "It's the fastest revenue" | A competitive strategy game dies *permanently* the moment paying = winning. Kills the exact hardcore audience BZ fans are. PROJECT: "poisons an F2P strategy game permanently" | Cosmetic-only: tank skins, drone skins, HUD themes, bark voice packs, decals. Zero stat impact. |
| Energy / stamina timers, "wait or pay" cooldowns | Mobile-F2P habit; "drives engagement loops" | Friction-to-sell mechanics are momentum-killers that PC PvP players revolt against. Antithetical to "jump in and fight" | No timers. Unlimited play. Monetize identity, not access. |
| Gacha / loot boxes with random odds | "Whales spend more on randomness" | Regulatory risk, reputational risk, and it reads as predatory to a hardcore niche | Direct-purchase cosmetics with visible prices (Steam Item Store shows the price). What you see is what you buy. |
| Pay-for-convenience (XP boosters, unlock skips) | "Middle ground, not technically P2W" | In a *competitive* game, faster unlocks = faster access to the meta = soft P2W. Erodes trust | Everything gameplay-affecting is earnable and account-flat. Sell time only if it's purely cosmetic grind. |
| Stacked / FOMO battle passes, exclusive-power passes | "Seasonal revenue" | A pass is fine *if cosmetic-only*; it's poison if it gates anything competitive or manufactures anxiety | Optional cosmetic battle pass (v1.x), fully earnable free track, no power in it. |

#### Design anti-features (what killed the other hybrids)

| Anti-Feature | Why It Seems Fine | Why It Kills the Game | Do Instead |
|--------------|------------------|----------------------|------------|
| Command role with no tutorial / no practice mode | "Players will figure it out" | THE recurring killer. NS2, Nuclear Dawn, Silica, Executive Assault 2 ALL shipped un-teachable command roles. NS2: "9/10 either there's no commander or the commander leaves and the game goes south." | Mandatory commander tutorial + offline practice-vs-bots. Make the role *learnable in 15 min.* |
| Match that collapses if the commander is bad or quits | "The team will adapt" | 5v5 with a single human commander is a single point of failure. When they rage-quit, the match is unrecoverable | Bot-commander that auto-assumes control on drop/AFK (keeps the match alive — imperfect but non-collapsing, per NS2's bot lessons). Reconnect grace. |
| Making captains micro a mini-RTS | "More depth for everyone" | Re-creates the split-attention problem for 4 more people. RTS players don't want to die; FPS players don't want to think | PROJECT decision (correct): captains use BZ quick-menus only. They drive and shoot; they don't manage. |
| Huge empty maps with long travel | "Scale feels epic" (Silica's pitch) | Silica's #1 complaint: traversal "feels like a punishment," combat became attrition not tactics | Tight, readable arenas sized to hover speed. Nav points + fast repositioning. |
| Attrition-only combat (bigger blob wins) | "Emergent from the sim" | Silica devolved into numbers-vs-numbers, not strategy. Boring at every skill level | Hard pilot cap + hijack + EW create rock-paper-scissors and comeback tools, not blob math. |
| Vague objectives / "wander aimlessly" | "Sandbox freedom" | Silica human factions "lacked clear objectives." Players left | Clear win conditions, objective markers, commander-set nav orders, escalating mission beats. |
| Deathmatch in v1 | "Shooters need DM" | Splits a tiny launch population across modes and dilutes the strategic identity | PROJECT: DM is a cheap post-launch add once netcode exists. Ship 1v1 + 5v5 focused. |
| Voice chat built in-house | "MP needs comms" | Wasted effort; Steam/Discord already solve it; moderation liability | PROJECT decision (correct): rely on Steam/Discord. Ping/nav-marker comms in-game instead. |
| Shipping cosmetics before the game is fun | "Need revenue early" | Monetizing an unfun game burns the launch and the community's goodwill | PROJECT: skins ship only after the game is fun and populated. |

---

## Competitor Feature Analysis

The direct-lineage hybrids and what each teaches. (Player counts where found are cautionary: this is a *small niche* — plan for hundreds, not thousands, of concurrent at launch.)

| Game | Modes / Command Structure | What Worked | What Failed (the lesson) |
|------|---------------------------|-------------|--------------------------|
| **Battlezone 98 Redux** (Rebellion, 2016) | SP campaign + online MP; the source formula | Faithful remaster, Steam Workshop mods, the core feel | Thin MP at launch; community had to *remake multiplayer* themselves. Fans want a *new* game, not another remaster. |
| **Battlezone: Combat Commander** (BZ2 remaster, 2018) | Cross-play MP: Deathmatch, MPI (co-op vs AI), Strategy; Steam Workshop | Cross-play, community-driven updates, "Reimagined" co-op mod project keeps it alive | Still a remaster of a 1999 game; small population; community openly asks "where is the new Battlezone?" |
| **Silica** (Bohemia, 2023, paid EA) | Prospector / Strategic / Arena; commander + infantry role asymmetry; AI fills uncontrolled units; switch to any unit | Praised alien-faction asymmetry; division-of-labor co-op; "control any unit" | **No proper tutorials; aimless human objectives; attrition not strategy; huge tedious maps; clunky AI.** Peaked ~234–333 concurrent, now ~6–42. A hybrid that couldn't retain population. |
| **Executive Assault 2** (2022) | 1 CEO in RTS + friends as FPS units/ships; base building | 82% positive (~1,586 reviews); hybrid concept + customization landed for its fans | **No tutorial; clunky/unresponsive FPS half; multiplayer desync/lag; jarring mode transitions.** The weak half drags the whole. |
| **Natural Selection 2** (2012) | Asymmetric: 1 commander (RTS overhead) + team FPS marines/aliens | Gold-standard asymmetric tension when it works; beloved by its core | **The canonical commander-scarcity failure.** No onboarding for command, can't practice in live games, most players only want to shoot. Bot-commanders "stare at buildings instead of building." |
| **Nuclear Dawn** (2011) | Random commander/team (overhead, infra + spawns) + FPS soldiers | Early pioneer of the FPS/RTS blend | **No tutorial, no solo, no way to practice commander; needed friends to populate.** Now a tiny dedicated community. |
| **Carrier Command 2** (2021) | Solo/co-op (up to 4–16), tablet-UI island-conquest, vehicle command | Co-op command sandbox; readable strategic UI | Niche, co-op-leaning; not PvP — less relevant except as a UI/command-legibility reference. |
| **Foxhole** (persistent MMO war) | Squad/officer command; player-run logistics | Deep player-driven command emergence | **No bots by design** → hard population dependency; relies entirely on Discord to organize. Shows the danger of zero AI backfill. |
| **Bionite: Origins** (fan successor, Kickstarter) | Attempted direct BZ successor | Community's self-named "closest spiritual successor" | **Abandoned, never released.** The cautionary tale for scope: a solo/small-team BZ successor that over-reached and died in development. |

**Cross-competitor pattern (this is the whole ballgame):**
1. **Un-teachable command role** — every failure skipped commander onboarding. Fix with tutorial + practice-vs-bots.
2. **Single-point-of-failure commander** — no commander = dead match. Fix with bot-commander fallback + reconnect grace.
3. **Population dependency** — asymmetric team modes die in empty lobbies. Fix with bot backfill + fully-playable 1v1/solo (PROJECT already does this).
4. **The weak half drags** — a clunky FPS or a shallow RTS sinks the hybrid. Both halves must feel good (feel gates).
5. **Attrition + aimlessness** — big empty maps and vague goals bore players. Fix with tight arenas + clear objectives + comeback mechanics (hijack/EW/pilot cap).

---

## The Commander-Mode Risk (read before roadmapping the flagship)

The 5v5 human commander is the flagship differentiator AND the feature most likely to sink the game, because *every prior attempt at a human command role failed on the same three things.* Treat these as first-class requirements, not polish:

1. **Learnability.** Ship a dedicated **commander tutorial** and an **offline commander-practice-vs-bots** mode. NS2, Nuclear Dawn, Silica, and EA2 all died partly because you could only learn command by ruining a live game for 9 other people. The mini-campaign should include at least one mission that *is* commanding.
2. **Non-collapse.** A match must survive a bad or rage-quitting commander. Implement an **AI commander that auto-assumes control** on drop/AFK. NS2's bot-commanders were imperfect ("stare at buildings") but the principle — *the seat is never empty* — is what keeps a match alive. Pair with reconnect grace.
3. **Desirability.** The role must be *fun to volunteer for*, not a chore. Make the commander view fast, legible (Carrier Command 2 / good RTS UI as reference), and impactful (their scans/EW/reinforcements visibly swing fights). If nobody wants the seat, the mode is dead regardless of how good it is.

**Bonus structural advantage:** because captains use BZ quick-menus (not a mini-RTS), a 5v5 match only needs *one* person willing to think strategically, versus NS2 where the commander must also herd un-directable pubbies. That's a lower bar than any predecessor — lean into it.

---

## Community Sentiment (Current, 2026)

Signal is consistent but the audience is a **small, passionate niche**, not a mass market. Plan population accordingly (the F2P mitigations in PROJECT are correct).

**What the BZ community is saying (Steam discussions, forums, active as of 2023–2026):**
- **The niche is openly empty.** "I can't seem to find games that specifically allow both [drive + command] at the same time." "Nothing captures that precise blend." The genre remains "largely unfilled." The IP is "crying out for another game."
- **They want a NEW game, not another remaster.** Fans are grateful for Redux/Combat Commander but explicitly want a ground-up successor.
- **They already name the exact wall:** "FPS players don't want to think. And RTS players don't want to die." They *know* why successors fail — a game that visibly solves this earns instant credibility.
- **Better terrain/visuals than 1998** is a stated wish → validates the retro-modern hybrid art direction.
- **Cross-play and mod support** are valued (Combat Commander's Workshop + Reimagined co-op mod keep it alive).
- **They're doing the work themselves** — community remade BZ98 multiplayer, "Combat Commander Reimagined" adds 4-player co-op + smarter Instant Action AI, Heracles Brigade backports content. A hungry, self-organizing base ready to adopt a real successor.
- **They watch (and mourn) successor attempts** — Bionite: Origins is remembered as the one that got closest and died. There is *earned skepticism* about anyone finishing this. **Shipping a playable, faithful vertical slice is itself a marketing event.**

**What would make them adopt this successor (the requirements-relevant list):**
1. The **feel** is right (hover float + cockpit) — this is the entry ticket; fail it and nothing else is heard.
2. It does the thing **no one else does** — command + drive simultaneously — and *solves the two-places-at-once flaw* (drone view + commander mode).
3. It's **new**, not a remaster, with modern visuals and modern tech (drones/EW).
4. It **respects them**: cosmetic-only F2P, no P2W, competent AI, a real solo mode.
5. It **actually ships** a playable build — the community's default expectation is that BZ successors die in development.

**Confidence on sentiment:** MEDIUM. Threads are real and consistent but low-volume (e.g., a headline "where is the new Battlezone" thread = ~7 replies over 6 months). Demand is *genuine and unfilled*, but *narrow*. The F2P + 1v1 + solo + bot-backfill strategy is the right hedge against a thin launch population.

---

## Feature Dependencies

```
[Hovertank + hover physics]  ← feel pillar #1, the root of the tree
    ├──enables──> [Cockpit HUD / radar / rear-view]
    ├──enables──> [Weapon systems]
    ├──enables──> [Eject / on-foot pilot]
    │                 └──enables──> [Snipe + Hijack]   (also needs [Pilot resource])
    └──enables──> [Units to command]
                      └──requires──> [Squad AI]
                              └──enables──> [Quick-command menus]  (Follow/Attack/Defend/Hunt…)
                                      └──REUSED-BY──> [5v5 captain interface]

[Resource system: scrap + pilots]
    └──enables──> [Recycler → base build chain]
            └──requires──> [Unit spawning]
            └──enables──> [Skirmish AI commander]  ← makes solo real + backfills MP
                              └──enables──> [Bot-commander fallback for 5v5]

[Overhead RTS control layer]   ← build ONCE
    ├──exposed-as──> [Drone view]   (1v1 + solo)   ──requires──> [EW/jamming] to be killable/jammable
    └──exposed-as──> [5v5 top-down commander]

[Server-authoritative netcode]   ← gate for all MP
    ├──requires──> [Lobbies + party]
    │                   └──enables──> [Matchmaking] ──needs──> [Bot backfill] at low pop
    ├──enables──> [1v1 PvP]
    ├──enables──> [5v5 commander mode]  (also needs: commander UI + captain menus + squad AI + bot-commander)
    ├──enables──> [Ranked / SBMM]   (v1.x)
    └──enables──> [Anti-cheat (EAC/BattlEye)]

[Account progression]
    └──enables──> [Cosmetic store]  ──requires──> [Steam Inventory + Microtransaction API]
                        └──enables──> [Battle pass]   (v1.x, cosmetic-only)

[Mini-campaign] ──IS──> [Onboarding/tutorial] ──teaches──> drive→fight→snipe→build→command
        └──requires──> everything in Tier 2 to exist first (it's the integration test of the whole game)

CONFLICTS:
[Pay-to-win / convenience sales] ──X-conflicts-X──> [Competitive integrity]  (never combine)
[Captain mini-RTS micro]         ──X-conflicts-X──> ["keep captains driving"]  (design resolved: menus only)
[Deathmatch v1]                  ──X-conflicts-X──> [Thin launch population]   (defer post-launch)
[Huge maps]                      ──X-conflicts-X──> [Tight readable combat]    (Silica's mistake)
```

### Dependency Notes

- **Everything roots in the hovertank.** The feel gate on hover physics + cockpit is the first and most important milestone; if it's wrong, the project has no reason to exist. Build and validate it before any MP or economy work.
- **The quick-command menu is built once, used everywhere.** It's the wingman interface in solo *and* the captain interface in 5v5. This is the single highest-leverage shared component — spec it for both uses up front.
- **The overhead RTS control layer is built once, exposed twice.** Drone view (1v1/solo) and the 5v5 commander screen are the same underlying control tech with different framing and vulnerability rules. Do not build them as two separate systems.
- **Skirmish AI commander is load-bearing three times over:** it makes solo a real product, it backfills empty MP seats, and it's the basis for the 5v5 bot-commander fallback. Its quality caps how gracefully 5v5 degrades at low population. Budget for it as a HIGH-effort, high-importance system.
- **Netcode gates the entire competitive layer** (1v1, 5v5, ranked, anti-cheat). Server authority is also the *real* anti-cheat; ship it before cosmetics or ranked.
- **The mini-campaign is the last integration piece,** not an early one — it exercises every Tier-2 system end to end and is simultaneously the onboarding. It can't be built until drive/fight/snipe/build/command all exist.
- **Cosmetics are intentionally last** (PROJECT): they depend on progression + Steam Inventory, and monetizing before the game is fun wastes the launch.

---

## MVP Definition

### Launch With (v1) — the "is this Battlezone, and is it fun?" product

**Feel core (must nail the gates):**
- [ ] Hovertank physics (floaty momentum, drift, terrain-hug) — feel pillar #1
- [ ] Cockpit-first HUD (green phosphor + colorblind palettes, radar, rear-view, counters, lead reticle)
- [ ] Weapon variety w/ distinct personalities incl. one novelty weapon
- [ ] Recycler → base build chain + scrap/pilots two-resource economy — feel pillar #2
- [ ] Numbered quick-command menus (drive-while-commanding) — reused as 5v5 captain UI
- [ ] Voice barks
- [ ] Eject / on-foot pilot / snipe / hijack — feel pillar #3
- [ ] Retro-modern art + iconic vistas + legally-clean original lore — feel pillar #4

**Modern differentiators:**
- [ ] Drone view (1v1 + solo)
- [ ] 5v5 commander mode (1 commander + 4 captains) — flagship, never cut
- [ ] A v1 subset of modern tech: at least recon/combat drones + EW/jamming + one guided munition + satellite scan
- [ ] Smart AI units + skirmish AI commander

**Modes:**
- [ ] 1v1 PvP (both cockpit + drone view)
- [ ] 5v5 commander PvP (flagship)
- [ ] Solo Instant Action skirmish vs AI commander
- [ ] Mini-campaign (3–5 missions) that IS the tutorial

**Platform / F2P table stakes (or it reads as unfinished):**
- [ ] Server-authoritative netcode + Steam relay/listen-server
- [ ] Lobbies + party + friend invites + matchmaking with **bot backfill**
- [ ] Account progression (cosmetic unlocks only)
- [ ] Controller support + full rebinds + settings + **accessibility baseline** (colorblind, subtitles, UI scale, remap)
- [ ] Anti-cheat posture (VAC minimum; EAC/BattlEye recommended for competitive credibility)
- [ ] **Commander tutorial + offline commander-practice-vs-bots** (the thing every predecessor skipped)
- [ ] **Bot-commander fallback + reconnect grace** (so a 5v5 never collapses)
- [ ] Cross-play Win + Linux

> **Note:** Cosmetic store/skins are *built* in v1's later stages but only *turned on once the game is fun and populated* (PROJECT). They are table stakes for the F2P *business*, not for the first playtest.

### Add After Validation (v1.x) — trigger: core is fun AND has a live population

- [ ] Ranked mode + SBMM — trigger: enough concurrent players to fill skill brackets
- [ ] Cosmetic battle pass (fully-earnable free track, no power) — trigger: retention proven, store live
- [ ] Expanded cosmetic catalog (tank/drone/HUD themes, bark packs, decals)
- [ ] Additional maps + faction asymmetry depth (mirror→light asymmetry per open question)
- [ ] Expanded modern-tech sandbox (more drone/EW/munition types)
- [ ] Dedicated servers — trigger: "the game earns them" (PROJECT budget rule)

### Future Consideration (v2+) — defer until product-market fit

- [ ] Deathmatch — cheap add once netcode is battle-tested; defer to avoid splitting launch pop
- [ ] Co-op vs AI multiplayer — explicitly cut from v1; strong post-launch candidate given community loves MPI/co-op
- [ ] Full 15–25 mission campaign
- [ ] Mod tools / map editor / Steam Workshop — community *strongly* wants this (Workshop keeps the remasters alive), but it's a large surface; defer
- [ ] Seasonal live-ops cadence (Fortnite-style ~6-week seasons) — only once there's a team/budget to sustain it

---

## Feature Prioritization Matrix

| Feature | User Value | Impl. Cost | Priority |
|---------|-----------|-----------|----------|
| Hovertank feel (physics + cockpit) | HIGH | MEDIUM-HIGH | **P1** — the entry ticket |
| Quick-command menus (drive-while-command) | HIGH | MEDIUM | **P1** — reused in 5v5 |
| Scrap+pilots economy + recycler build chain | HIGH | MEDIUM-HIGH | **P1** |
| Snipe / hijack / on-foot | HIGH | MEDIUM | **P1** — signature moment |
| Voice barks | MEDIUM-HIGH | LOW-MEDIUM | **P1** — cheap, huge feel ROI |
| Server-authoritative netcode | HIGH | HIGH | **P1** — gates all MP + anti-cheat |
| Drone view (1v1/solo) | HIGH | MEDIUM-HIGH | **P1** — core differentiator + pacing fix |
| 5v5 commander mode | HIGH | HIGH | **P1** — flagship, protected from cuts |
| Skirmish AI commander + smart units | HIGH | HIGH | **P1** — solo product + MP backfill + bot-commander |
| Commander tutorial + practice-vs-bots | HIGH | MEDIUM-HIGH | **P1** — the #1 reason predecessors died |
| Bot-commander fallback + reconnect grace | HIGH | MEDIUM | **P1** — prevents match collapse |
| Mini-campaign / onboarding | HIGH | MEDIUM-HIGH | **P1** — retention + teaches the loop |
| Lobbies + matchmaking + bot backfill | HIGH | MEDIUM-HIGH | **P1** |
| Controller + rebinds + accessibility baseline | MEDIUM-HIGH | MEDIUM | **P1** — table stakes, penalized if missing |
| Anti-cheat (VAC + EAC/BattlEye) | MEDIUM-HIGH | MEDIUM | **P1** for launch credibility |
| Modern tech sandbox (drones/EW/munitions subset) | MEDIUM-HIGH | MEDIUM-HIGH | **P1** subset / **P2** expansion |
| Cosmetic store (Steam Inventory) | MEDIUM (biz: HIGH) | MEDIUM | **P2** — build in v1, enable after fun |
| Ranked + SBMM | MEDIUM | MEDIUM-HIGH | **P2** — needs population first |
| Cosmetic battle pass | MEDIUM | MEDIUM | **P2** |
| Faction asymmetry depth | MEDIUM | HIGH | **P2** — mirror first, asymmetry later |
| Deathmatch | MEDIUM | LOW (post-netcode) | **P3** — defer, don't split launch pop |
| Co-op vs AI MP | MEDIUM-HIGH | MEDIUM | **P3** — strong post-launch candidate |
| Full campaign | MEDIUM | HIGH | **P3** |
| Mod tools / Workshop | MEDIUM-HIGH (to niche) | HIGH | **P3** — wanted, but large surface |

**Priority key:** P1 = must-have for a launch that is both "Battlezone" and "a real F2P game." P2 = add when core is proven / population exists. P3 = future / post-PMF.

---

## Competitor Feature Comparison (quick grid)

| Feature | Battlezone 98/CC | Silica | NS2 / Nuclear Dawn | Our Approach |
|---------|------------------|--------|--------------------|--------------|
| Command + drive simultaneously | Yes (the magic) | Partial (switch units) | No (roles fixed) | **Yes — drone view (1v1) + role split (5v5)** |
| Human RTS commander vs FPS teammates | No (each player does both) | Loose (any unit) | **Yes (the failure case)** | **Yes, but captains use quick-menus not RTS → lower barrier** |
| Command role onboarding | Weak | **Absent** | **Absent (killed it)** | **Mandatory tutorial + practice-vs-bots** |
| Bot backfill / no-collapse | No | AI fills units | Imperfect bot-cmdr | **Bot backfill + auto bot-commander on drop** |
| Fully-playable solo | Yes | Weak | No | **Yes — skirmish + mini-campaign** |
| Monetization | Paid | Paid EA | Paid | **F2P, cosmetic-only** |
| Modern tech (drones/EW) | No | Some | No | **Yes — differentiator** |
| Feel (hover/cockpit) | The benchmark | N/A | N/A | **Faithful + modernized input** |

---

## Sources

**Direct-lineage hybrids (features + reception):**
- Silica — [Wikipedia](https://en.wikipedia.org/wiki/Silica_(video_game)), [Steam](https://store.steampowered.com/app/1494420/), [Steam Charts (player decline)](https://steamcharts.com/app/1494420), [RPS/GameTyrant criticisms via Wikipedia]
- Executive Assault 2 — [Steam](https://store.steampowered.com/app/510500/Executive_Assault_2/), [VaporLens review analysis](https://vaporlens.app/app/510500/executive_assault_2), [Entertainment Focus EA review](https://entertainment-focus.com/2018/10/26/executive-assault-2-early-access-review/)
- Natural Selection 2 — [Steam commander discussions](https://steamcommunity.com/app/4920/discussions/0/828925849512173303/), [Commander practice/bots thread](https://steamcommunity.com/app/4920/discussions/0/359543542247273198/), [Destructoid review](https://www.destructoid.com/reviews/review-natural-selection-2/)
- Nuclear Dawn — [Wikipedia](https://en.wikipedia.org/wiki/Nuclear_Dawn), [Steam](https://store.steampowered.com/app/17710/Nuclear_Dawn/)
- Carrier Command 2 — genre/UI reference
- Foxhole — [command structure](https://steamcommunity.com/app/505460/discussions/0/1473095965303045439/), [no-bots FAQ](https://www.foxholegame.com/faq)

**Battlezone lineage + community sentiment (current):**
- Battlezone 98 Redux — [Steam "similar games" thread](https://steamcommunity.com/app/301650/discussions/0/4291439052525815331/), [Fandom wiki](https://battlezone.fandom.com/wiki/Battlezone_98_Redux), [Fists of Heaven comparison](http://www.fistsofheaven.com/battlezone-vs-battlezone-98-redux/)
- Battlezone: Combat Commander — [Steam](https://store.steampowered.com/app/624970/Battlezone_Combat_Commander/), ["Where is the new Battlezone" thread](https://steamcommunity.com/app/624970/discussions/0/6741370072194615077/), [Reimagined project](https://battlezone-reimagined.com/)
- Bionite: Origins (abandoned successor) — [Steam](https://steamcommunity.com/app/414770), [Kickstarter](https://www.kickstarter.com/projects/807779870/bionite-origins/faqs)

**F2P / Steam platform table stakes:**
- [Steam Microtransactions (Steamworks docs)](https://partner.steamgames.com/doc/features/microtransactions), [Steam Inventory Item Store](https://partner.steamgames.com/doc/features/inventory/itemstore), [Steam Anti-Cheat & Game Bans](https://partner.steamgames.com/doc/features/anticheat), [Steam Accessibility Features](https://partner.steamgames.com/doc/accessibility_features)
- [Can I Play That — Steam 2025 accessibility additions](https://caniplaythat.com/2025/06/19/steam-adds-new-accessibility-features-in-beta/), [PC Gamer — Steam accessibility](https://www.pcgamer.com/gaming-industry/steam-adds-more-accessibility-features-and-valve-says-its-just-the-start-wants-players-with-disabilities-to-provide-more-feedback-and-suggestions/)
- F2P monetization patterns / anti-features — [Game Monetization Guide 2026](https://generalistprogrammer.com/tutorials/game-monetization-complete-revenue-guide-2025), [Free-to-play (Wikipedia)](https://en.wikipedia.org/wiki/Free-to-play), [changing-face-of-monetization study (NCBI)](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC7205278/)
- Onboarding / retention for complex games — [Game Wisdom onboarding](https://game-wisdom.com/critical/onboarding), Clash Royale gradual-tutorial model, "onboarding cliff" prevention

---
*Feature research for: F2P hybrid FPS/RTS hovertank multiplayer (Battlezone-98-successor)*
*Researched: 2026-07-11*
