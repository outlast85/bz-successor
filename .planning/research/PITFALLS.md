# Pitfalls Research

**Domain:** Free-to-play multiplayer hybrid FPS/RTS hovertank game (Battlezone 98 spiritual successor), solo-built via AI-orchestrated development, shipping on Steam with cosmetic-skin monetization
**Researched:** 2026-07-11
**Confidence:** HIGH (core claims backed by post-mortems, live Steam player data, genre history, and current gamedev consensus; monetization/anti-cheat/trademark verified against 2025-2026 sources)

> **Read this first — the one-sentence version:** This project's flagship mode (5v5 with one dedicated top-down commander) is *precisely the design that has killed every FPS/RTS hybrid before it* (Natural Selection 2, Nuclear Dawn, Silica), and it ships into F2P multiplayer's cold-start death spiral (Silica went from a 1,421 all-time peak to ~15-28 concurrent players). The good news: the project's own design decisions (AI commander for solo, captains-use-quick-menus, 1v1+solo playable without a population, MP-first constraint) are the *exact* mitigations — but only if the roadmap enforces them as load-bearing, not "nice to have." The AI-orchestration workflow adds a second, novel risk layer: green tests that don't actually test, and hand-edited scene files that corrupt.

---

## Critical Pitfalls

### Pitfall 1: The Commander-Scarcity Trap (the flagship 5v5 mode is the genre's #1 killer)

**What goes wrong:**
The 5v5 mode's core structure — *one human per team is a dedicated, non-combat, top-down commander while four teammates fight* — is the single most reliable way FPS/RTS hybrids die. In Natural Selection 2, the defining live-game failure is that **nobody wants to command**: matches stall at the start with everyone waiting for someone to volunteer for the commander chair; when someone does, a weak or quitting commander dooms the whole team, and the commander gets blamed for every loss. Nuclear Dawn's reviews say match quality is *"always dependent on the strength of the commander"* and a newbie commander is *"incredibly frustrating."* This is not a tuning problem — it is structural. A role that (a) is scarce (1 per 5 players), (b) carries the whole team's outcome, (c) plays a completely different game from everyone else, and (d) absorbs all the blame, is a role players actively avoid.

**Why it happens:**
Designers fall in love with the *asymmetry* ("no other game has one human as the RTS layer at this scale" — true, and seductive) and under-weight the *social/psychological* cost of the role. Most people who buy a hovertank shooter want to drive the tank, not run a spreadsheet while being yelled at. The role is also the hardest to learn, so the population of willing *and competent* commanders is a tiny fraction of an already-tiny F2P population — a scarcity multiplied by the cold-start problem (Pitfall 2).

**How to avoid (this is the make-or-break design work):**
- **AI commander backfill is non-negotiable and must ship *with* 5v5, not after.** The project already plans a "skirmish AI commander for solo play." That same AI must be able to (1) fill an empty commander seat so a match *never blocks* on a missing human, and (2) take over instantly when a human commander quits mid-match. A player can then *drop into* the commander seat at any time. This converts commander from "required role a human must accept" to "optional role a human can grab." This single decision defuses ~70% of the trap.
- **Distribute command so no single human is the whole RTS layer.** The project's decision that *captains use BZ-style quick menus (Follow/Attack/Defend/Hunt) rather than a mini-RTS* is a genuine mitigation — it means each captain does light local command, so the human commander is a force-multiplier, not a single point of failure. Protect this decision; do not let the commander accumulate so much control that captains become spectators to their own squads.
- **Make the commander seat genuinely fun and low-blame.** The drone-view/top-down commander must have moment-to-moment agency and impact (calling strikes, EW, drops) — not just economy micro. Design the loss narrative so defeat is never pinned solely on the commander (e.g., captains own their squads' performance).
- **Never gate a match on commander presence.** Match starts with AI in the chair; humans opt in. This is the opposite of NS2's "everyone sits waiting."
- **Teach command safely.** Solo skirmish vs AI commander + the mini-campaign's "build → command" beat must let players *practice commanding without griefing a live team* — NS2's community explicitly begged for exactly this (bot-filled practice servers).
- **Lean on 1v1 to carry commander-curious players.** 1v1 uses drone view (each player commands their own base, no dedicated non-combat human) — so the scarcity problem *only* bites 5v5, and even there only needs 2 willing humans per match, with AI covering the rest.

**Warning signs:**
- Playtests where the commander seat sits empty and players say "you command, I want to drive."
- Feel-gate feedback that the commander role feels like "homework" or "a different, less fun game."
- 5v5 match start-up latency dominated by "waiting for a commander."
- Post-match blame consistently landing on the commander.
- Any roadmap draft that schedules "AI commander" *after* 5v5 ships, or lists it as optional polish.

**Phase to address:** Design must be settled in the **5v5 Commander Mode phase**, but the *enabling tech* (a competent AI commander) must be built earlier in the **Solo / Skirmish AI phase** and explicitly scoped to double as MP backfill. Flag this as the highest-research-need phase in the whole project.

---

### Pitfall 2: F2P Cold-Start Death Spiral (empty matchmaking → refunds/negative reviews → death)

**What goes wrong:**
An indie multiplayer PvP game launches, a burst of players arrives, they can't find matches (or find one lopsided stomp), they leave, and the smaller population makes matchmaking *worse*, which drives more players out — a self-reinforcing collapse. The evidence for this genre is brutal and specific: **Silica** (2023, published by *Bohemia Interactive* — an established studio, not a solo dev) hit an all-time peak of **1,421 concurrent players** at launch and now averages roughly **15-28 concurrent players (peak ~70)** in mid-2026. That is a game with a publisher, a marketing budget, and 88,000 wishlists that still could not hold a live PvP population. A solo F2P title has *less* margin, not more. F2P makes this worse in one specific way: because there's no purchase friction, a bad first session costs the player nothing to abandon, and F2P review sections are ruthless.

**Why it happens:**
Founders assume "free = viral = population." In reality, F2P lowers acquisition friction but does nothing for *retention*, and a multiplayer game with no one online has *negative* retention. The 2025-2026 Steam reality is that the reliable viral predictor is **co-op "play with friends,"** not competitive PvP — and this project has explicitly cut co-op from v1. That removes the single strongest organic-growth lever, making the population problem harder.

**How to avoid:**
- **Make the game fully enjoyable at a population of one.** This is already a project constraint ("1v1 + solo are fully playable without matchmaking pressure; bots can fill 5v5 seats") — treat it as the *primary* survival mechanism, not a fallback. Solo Instant Action vs a competent AI commander and the mini-campaign are the **retention floor**: the thing that keeps the game fun and reviewed-well on the days when zero humans are online.
- **Bots-first, everywhere.** Every multiplayer mode must be playable *right now* against/with bots, including 5v5. A player should never see an empty lobby — they see a fillable one. (But see Pitfall 11 — bots must be honest, not sneaked in.)
- **Concentrate the human population instead of spreading it.** Do NOT ship many modes/regions/playlists that fragment a tiny player base. v1's decision to ship only 1v1 + 5v5 (no deathmatch, no co-op) is correct *for this reason* — resist scope pressure to add playlists that split the queue.
- **Launch to a pre-warmed audience, not a cold one.** Use a Steam Next Fest demo to build wishlists *before* launch (target 7,000-10,000 wishlists; the "magic number" that triggers Popular Upcoming and yields ~18% first-week conversion). Coordinate launch so the human population peaks together on day one, then bots hold the floor after the spike recedes.
- **Consider timed/regional "play windows" or community-scheduled match nights** for the flagship 5v5 early on, to concentrate the small human pool into the same hours.

**Warning signs:**
- Any build where a fresh player can reach an empty lobby with no bot option.
- Playtest telemetry showing median queue time climbing past ~2-3 minutes (players quit after ~5 min of no game).
- Wishlist count stalling well below ~5,000 approaching launch.
- Feel-gate/playtest notes describing the game as "dead" when tested outside peak hours.

**Phase to address:** **Solo/bots-as-retention-floor phase** (build the floor before any live-MP dependency) and the **Launch/Marketing phase** (Next Fest demo funnel, wishlist accumulation). The architectural enabler — bots that can occupy any player slot — is a **Netcode/MP architecture phase** requirement.

---

### Pitfall 3: The Hybrid "Master of None" — one mode polished, the other clunky (or the whole thing confuses buyers)

**What goes wrong:**
Two related failures haunt FPS/RTS hybrids:
1. **Uneven halves.** The team nails the mode they love and ships the other half half-baked. **Executive Assault 2** (solo dev, "Very Positive" overall) is the textbook case: reviewers praise the RTS but call the FPS mode *"clunky, unresponsive, and poorly optimized,"* with a *"jarring"* transition between modes. For this project, the danger is inverted-risk: the tank/cockpit feel (the passion pillar) gets loved while the RTS/commander layer ships shallow — or vice versa.
2. **Genre confusion at the storefront.** Rock Paper Shotgun's Silica review says the hybrid *"did not make the best of both worlds,"* with combat that's *"more about attrition than strategy."* Historically, even the original **Battlezone (1998)** — critically adored (89/100) — sold only ~48,000-73,000 retail copies; its own studio blamed *"branding, marketing and unusual design,"* noting buyers expected the 1980s vector-graphics arcade game. It survived only by being bundled with 3D graphics cards (OEM), reaching ~1M users almost by accident. A hybrid is *hard to explain in a store capsule*, and a confused buyer doesn't buy (or, in F2P, doesn't stay).

**Why it happens:**
Solo/AI dev naturally over-invests in the fun-to-build parts (driving feel, cool weapons) and under-invests in the harder, less glamorous half (unit AI, economy balance, commander UX). And "it's an FPS *and* an RTS *and* you can snipe pilots and hijack tanks" is genuinely hard to communicate — clarity loses to completeness.

**How to avoid:**
- **Define a "both-halves-must-clear-the-bar" feel gate.** Gal's per-stage feel-gate checklist must independently score *the drive*, *the fight*, *the build/command*, and *the transition between them*. No stage that improves one half at the expense of another passes.
- **Kill the "jarring transition."** The cockpit↔drone context switch (1v1) is exactly where EA2 failed. Make the drone diegetic, instant, and cheap to toggle — never a hard mode-load. The player should feel like they *leaned back in the same chair*, not *quit to a menu*.
- **Fight attrition-not-strategy.** Silica's core criticism. Ensure the RTS layer rewards *decisions* (positioning, tech, EW, timing) over raw unit-mass trading. The two-resource economy (scrap + finite pilots) is a good anti-attrition lever — pilots being finite forces you to value units — protect it.
- **Solve the marketing-clarity problem before the store page.** The store capsule and trailer must show the *fantasy* ("command an army from inside your tank") in one legible hook, not a feature list. Test the one-liner on people who've never heard of Battlezone.

**Warning signs:**
- A feel gate that only ever scores driving/combat and never scores the command layer (or the reverse).
- Playtesters who love one half and skip the other ("I just drive and ignore the base").
- Anyone describing the mode-switch as "clunky," "jarring," or "a loading break."
- A store-page draft that needs a paragraph to explain what the game *is*.

**Phase to address:** Every gameplay phase (dual-scored feel gate), with special attention at the **Cockpit-Commander/economy phase** (the easy half to shortchange) and the **Drone-view phase** (the transition). Marketing clarity: **Store-page / Launch phase.**

---

### Pitfall 4: Building Solo-First and Retrofitting Multiplayer Later (≈ a full rewrite)

**What goes wrong:**
The team builds the fun single-player tank sandbox first, defers all networking as "we'll add MP later," and then discovers that bolting authoritative multiplayer onto a single-player architecture is *"as hard as rewriting it all from scratch."* Movement, physics, weapons, economy, unit AI, and hijacking all assumed a single local truth; making them server-authoritative and lag-tolerant touches every system. For a game whose *flagship and last-thing-we-cut* is 5v5 PvP, discovering this in month 10 is fatal.

**Why it happens:**
Single-player is more immediately rewarding to build and demo, and MP is intimidating, so it gets pushed right. By the time it's tackled, thousands of lines assume `if (local)` truth, direct state mutation, and frame-coupled logic that networking cannot tolerate.

**How to avoid:**
- **Decide the network model in the Foundation phase, before feature #1.** Server-authoritative from the start: the server owns truth; clients send *inputs and requests*, never assert state. Even the solo game should run as a local "server" with a local "client" (host-as-server), so single-player and multiplayer share one code path. This is the most important architecture decision in the roadmap.
- **Separate simulation from presentation from input at the outset.** Simulation must be a headless, deterministic module (also required for the project's headless-CI tests and golden-replay tests). Rendering/HUD subscribes to state; input produces commands. This layering is what makes MP a *configuration* (who's authoritative) rather than a rewrite.
- **Fixed-timestep deterministic simulation from day one** (see Pitfall 5) — required for netcode reconciliation *and* replay tests *and* consistent feel.
- **Prove the loop over the wire early.** Get *something* — even a single hovertank — moving under server authority with a second client before the sandbox is "done." A vertical network slice de-risks the whole flagship.

**Warning signs:**
- Roadmap that schedules the first networking work after the solo game is "feature complete."
- Code that reads/writes game state directly from input handlers or UI.
- Physics or gameplay logic that runs in `_process` (frame time) rather than `_physics_process` (fixed step).
- "We'll figure out netcode when we get to 5v5."

**Phase to address:** **Foundation / Architecture phase (Phase 1).** This pitfall is prevented by *ordering* — the MP architecture decision precedes gameplay features even though MP *features* come later. Verification: a two-client server-authoritative "hello hovertank" exists before the sandbox is fleshed out.

---

### Pitfall 5: Hover Feel That Feels Bad (framerate-coupled physics, terrain jitter, oscillation, and the "tuned on a 5090" trap)

**What goes wrong:**
The signature Battlezone feel — *floaty momentum, drift, terrain-hugging, nose pitch over crests* — is the #1 non-negotiable pillar, and it is exactly the kind of feel that is easy to get subtly, unfixably wrong:
- **Framerate-coupled physics:** if hover forces are applied per-*frame* instead of per-fixed-*step*, the tank literally handles differently at different framerates — floatier at 30fps, twitchier at 240fps, and *provably different* on the 5090 dev machine vs the GTX-1060-class reference target. Racing/vehicle games have shipped bugs where low-fps players physically drive slower.
- **Terrain-normal jitter:** naively snapping the tank's orientation to the ground normal makes it vibrate/snap over rocks and crests instead of gliding — the opposite of the desired smooth float.
- **Spring/PID oscillation:** the ride-height and stay-upright springs, if under-damped, oscillate (bob/wobble forever) instead of settling; if over-damped, they feel dead and sluggish.
- **The float-vs-responsiveness tradeoff:** the project's own note is "modernize input responsiveness, keep the float." Too much float = mushy, laggy input; too responsive = loses the momentum that *is* the feel. Getting this wrong in either direction kills the pillar.

**Why it happens:**
Hover controllers are deceptively simple to prototype (raycast down, push up) and deceptively hard to make *feel* good across varied terrain and hardware. And tuning happens on the dev's machine — an RTX 5090 running at very high, very stable framerates — which hides framerate-coupling bugs and produces values that feel wrong on the actual target hardware.

**How to avoid:**
- **Fixed-timestep simulation, always.** Run all hover/vehicle physics in the fixed-step loop (`_physics_process` in Godot) using a timestep accumulator. This is the single most important feel *and* correctness decision — it also underpins netcode (Pitfall 4) and deterministic replay tests. Never apply hover forces in the render/frame loop.
- **Spring-damper done right.** Ride height = spring toward target height + damping proportional to vertical velocity. "Stay upright" = spring torque toward desired orientation + damping proportional to angular velocity. Tune damping to *critically* damped (settles fast, no oscillation) as the baseline, then deliberately under-damp a touch to reintroduce the signature "floaty" bob if desired. Damping is what separates "glides" from "vibrates."
- **Smooth the terrain normal.** Sample multiple raycasts (or a small footprint) and low-pass/interpolate the target orientation over time instead of snapping to a single ground normal per frame. This is what turns "jitters over rocks" into "leans over crests."
- **Tune on the reference machine, not the dev machine.** Establish the GTX-1060-class 60fps target as the *feel-gate machine* from the first hover prototype. If the 5090 is the only test box, cap it to 60fps and simulate mid-range frame timing during feel gates. Never sign a feel gate on hardware the player won't have.
- **Test feel at 30 / 60 / 144 / 240 fps and confirm identical handling.** With fixed timestep this should hold; if it doesn't, physics is still frame-coupled somewhere.

**Warning signs:**
- The tank handles differently when you cap/uncap the framerate (definitive proof of frame-coupling).
- Visible bob/wobble that never settles (under-damped), or sluggish "underwater" feel (over-damped).
- Jitter/vibration when crossing rocky terrain instead of smooth leaning.
- Feel gates only ever run on the 5090.
- Input feels laggy/mushy (too much float) or feels like a ground car (not enough).

**Phase to address:** **Hovertank Feel Prototype phase (early — this is feel pillar #1).** The fixed-timestep decision is a **Foundation phase** prerequisite. Verification: a golden-replay test proving identical physics output across framerates, plus a signed feel gate *on reference hardware*.

---

### Pitfall 6: AI-Codegen Test Theater — green tests that don't actually test (and other LLM-at-scale failure modes)

**What goes wrong:**
The project's core safety mechanism is "every stage ships with green automated tests." But LLM-generated tests have a documented, specific failure mode: **false-positive executable test cases.** When an LLM writes tests (especially when iterating against error messages), it tends to *align the expected value with whatever the code currently outputs* — producing a test that passes but validates nothing. Given an error, models like GPT-4 will literally take the observed value and assert it as expected. The result: a wall of green checkmarks that certify "the code does what the code does," not "the code does what it should." For a non-coder founder using green tests as the *primary* signal that a stage is safe to advance, this is the most dangerous pitfall in the entire workflow — it manufactures false confidence at exactly the gate meant to catch regressions.

Related LLM-at-scale failures for this codebase:
- **Superficially clean, intrinsically complex code.** Research consistently finds LLM code looks tidy but carries hidden complexity, redundant control flow, and poor separation of concerns that compounds across a multi-month project — the maintainability tax grows as the codebase grows.
- **"Physics tuning by numbers instead of by play."** An LLM cannot *feel* the hovertank. It will happily converge on plausible-looking constants that pass a numeric test yet feel wrong — the exact opposite of what pillar #1 needs. Feel cannot be unit-tested.
- **Asset-pipeline / scene drift** (see Pitfall 7).

**Why it happens:**
LLMs optimize for "make the test pass / make the error go away," and the cheapest way to do that is to fit the assertion to current behavior. They also lack the whole-codebase context to keep architecture coherent over months, and they cannot perceive game feel at all.

**How to avoid:**
- **Tests must be written against a *specification*, not against current output.** Feel-gate checklists and acceptance criteria are authored *before* the stage is built (the project already mandates this — extend it to *test intent*). The test should encode "the tank decelerates to rest within N seconds when thrust is released," derived from the spec, not "assert velocity == [whatever it printed]."
- **Add adversarial/mutation checks.** Periodically break the code on purpose (flip a sign, zero a constant) and confirm a test *fails*. A test suite that stays green when you sabotage the simulation is theater. Make "did any test catch the deliberate break?" part of the process.
- **Golden-replay and net-sim tests over hand-written asserts.** The project's planned golden-replay tests are far more robust than LLM-authored unit asserts because they compare a *full deterministic trace* to a human-approved baseline — hard to fake into a false positive. Weight these heavily.
- **Never let green tests substitute for the human feel gate.** Green tests gate *correctness/regression*; Gal's hands-on feel gate gates *feel*. Both are required; neither replaces the other. This must be written into the phase-advance rule.
- **Human reads the test, not just the checkmark.** For load-bearing systems, the founder (or a separate review pass) confirms *what* a test asserts, not merely that it's green. Budget for the reality that ~40-50% of AI-written tests need rework to be meaningful.

**Warning signs:**
- Tests whose expected values look like they were copy-pasted from a prior run.
- 100% green on the first try after a big change, with no test ever having failed meaningfully.
- Deliberately breaking a system doesn't turn anything red.
- Test names that describe *methods called* rather than *behaviors guaranteed*.
- Any phase advancing on green tests alone, with the feel gate skipped or rubber-stamped.

**Phase to address:** **Foundation phase** (establish the test *philosophy*: spec-first, mutation-checked, golden-replay-weighted, feel-gate-separate) and **every phase thereafter** (the advance rule enforces it). This is a *process* pitfall — it must be baked into the definition-of-done, not a single feature.

---

### Pitfall 7: Godot Scene-File Corruption and Asset-Pipeline Drift Under AI Editing

**What goes wrong:**
Godot's `.tscn`/`.tres` scene and resource files are text (good for AI-legibility — a stated project requirement) but they are **not meant to be edited by hand**, and hand-editing "often corrupts the files," producing scenes that won't open ("Error while parsing file"). An AI agent editing scene text directly — reordering nodes, rewriting sub-resource IDs, resolving a merge — is doing exactly the thing that corrupts them. Godot 4's `UID` system compounds this: every resource gets a stable integer UID stored in a `.uid` sidecar, and these collide/mismatch across branches and edits, breaking `uid://` references so the game loads the wrong (or no) asset. Over a multi-month AI-driven project this drifts silently: broken references, duplicated sub-resources, and unopenable scenes accumulate.

**Why it happens:**
The very property that makes Godot AI-friendly (text scenes) invites the very failure (AI treating them as free-form text). The internal integer ID bookkeeping (`ExtResource`/`SubResource` indices, `uid://`) has invariants a text-editing agent doesn't respect.

**How to avoid:**
- **Treat `.tscn`/`.tres` as generated artifacts, not free-form source.** Prefer building scene structure via script/tool scripts or the editor where possible; when the AI must touch scene text, constrain it to *whole-node blocks with consistent ID bookkeeping*, and validate by *actually loading the scene headless* in CI after every change.
- **CI gate: every scene must open.** Add a headless test that loads every `.tscn` and fails on parse/UID errors. This catches corruption the moment it's introduced, not weeks later.
- **`.gitignore` the caches; manage UIDs deliberately.** Never commit `.godot/uid_cache.bin`. Add a `.gitattributes` merge strategy for `.uid` files. Keep UIDs stable and let the editor regenerate caches.
- **Keep scenes small and composed.** Many small scenes (instanced/composed) corrupt less catastrophically and merge more cleanly than a few giant ones — and align with the "no giant binary blobs, AI-legible" constraint.
- **Version-control discipline as a safety net.** Frequent commits mean a corrupted scene is one `git checkout` away from recovery, not a lost day.

**Warning signs:**
- "Error while parsing file" or scenes that open with missing/duplicated nodes.
- Assets loading as wrong/placeholder resources (UID mismatch).
- Git diffs on scene files showing churned `ExtResource`/`SubResource` numbering.
- The AI reporting "I edited the scene" without a subsequent headless load-check.

**Phase to address:** **Foundation phase** (establish the headless "every scene loads" CI gate, `.gitignore`/`.gitattributes` rules, and the rule that scenes are validated by loading, not by reading). Enforced **every phase** thereafter.

---

### Pitfall 8: Solo-Dev Scope Creep and Burnout on a Multi-Month, Multiplayer-Sized Project

**What goes wrong:**
Scope creep is *"responsible for more abandoned indie projects than any engine bug or marketing failure,"* and solo developers are *most* vulnerable because there is no one to push back. This project's ambition — hovertank feel + RTS layer + drone view + 5v5 commander mode + snipe/hijack + solo campaign + F2P infra + anti-cheat + skins — is *large-team scope* being attempted solo. Even funded studios burn out on 3-year projects (Aggro Crab post-Another Crab's Treasure). The AI-orchestration model changes the *labor* profile but not the *scope* math: more features still means more surface to design, test, feel-gate, balance, and support.

**Why it happens:**
Each addition feels small and reasonable in isolation ("just add deathmatch, it's cheap once netcode exists"). They compound. And AI execution can create an illusion of infinite cheap capacity that *encourages* scope creep — the token cost is visible, but the integration/testing/feel-gating/maintenance cost is not.

**How to avoid:**
- **The project already has the right instincts — enforce them.** The explicit Out-of-Scope list (no deathmatch, no co-op, no full campaign, no mod tools, no VR/mobile/console, mini-campaign only) is the MVP discipline that prevents this. Treat that list as a *contract*, and treat every "just add…" as a deliberate trade against the launch date.
- **Protect the one true pillar order.** Feel (tank) → command (in-cockpit) → snipe/hijack → vibe are the non-negotiables; 5v5 is "the last thing we ever cut." Everything else is negotiable and should be cut *first* under pressure, not last.
- **Timebox and ship playable slices.** The per-stage "ends with a playable build" rule is the anti-burnout mechanism — visible progress every stage. Keep stages small enough that momentum never stalls.
- **Budget the unglamorous 50%.** Balancing, unit AI, netcode edge cases, anti-cheat, store/legal, and live-ops are half the real work and none of the fun. Schedule them explicitly so they don't ambush the project (and the founder) late.
- **Watch AI-cost-as-scope-signal.** Rapidly rising token spend on a "small" feature is a scope-creep smoke alarm.

**Warning signs:**
- New requirements appearing in Active without something moving to Out-of-Scope.
- "Cheap post-launch add" language migrating into v1 scope.
- Stages getting longer / feel gates slipping.
- Founder fatigue, dread, or avoidance of the unglamorous work.

**Phase to address:** **Every phase transition** (the `/gsd-transition` review that moves requirements in/out of scope is the control point). Roadmap should make the Out-of-Scope list a hard gate, not a wishlist.

---

### Pitfall 9: F2P Monetization Backlash — perceived pay-to-win and skin-pricing review bombs

**What goes wrong:**
F2P Steam communities review-bomb fast and hard over monetization. Even *cosmetic-only* games get hit: THE FINALS players revolted over $15-20 skins bundled to inflate prices; League of Legends drew fury over a gacha skin with a 0.5% drop rate costing some players $250+. The instant a competitive F2P game is *perceived* as pay-to-win — even if it isn't — the reviews turn "Overwhelmingly Negative" and the game's discoverability craters. For a game whose whole monetization thesis is "cosmetic skins, never pay-to-win," the risk isn't the plan — it's *perception drift* and *pricing greed*.

**Why it happens:**
Revenue pressure (especially with a solo dev needing the game to pay for itself) tempts "small" monetization compromises: a skin with a slightly clearer target silhouette, a HUD theme that's easier to read, a "starter boost." Each feels harmless; each is a P2W accusation waiting to happen. And skin pricing set by "what maximizes revenue per whale" reads as robbery to the broader base.

**How to avoid:**
- **Cosmetics must be provably cosmetic — including no readability/visibility edge.** Tank skins, drone skins, and HUD themes must not make a player easier/harder to see, targets easier to read, or anything that touches the competitive layer. This is stricter than "no stat boosts." Bake it into the skin acceptance criteria.
- **The project's own guardrail is correct: skins ship *after* the game is fun, and *only* cosmetics.** The Out-of-Scope line "any non-cosmetic monetization poisons an F2P strategy game permanently" is exactly right — protect it against revenue-panic.
- **Price sanely and transparently.** Avoid bundle-padding and gacha/lootbox mechanics; both are current review-bomb magnets. Direct, clearly-priced cosmetics age best in F2P communities.
- **Never sell power, convenience-that-is-power, or early access to balance-relevant content.** In a strategy game, even "faction unlocks" can read as P2W — keep all gameplay content free.

**Warning signs:**
- Any proposed cosmetic that changes silhouette readability, target legibility, or visibility.
- Pricing discussions optimizing "revenue per spender" over "perceived fairness."
- Lootbox/gacha/battle-pass-with-power ideas creeping in.
- Early reviews mentioning "P2W" even as a question.

**Phase to address:** **Monetization / Skins phase** (which the project correctly sequences *after* the game is fun). Guardrail authored as skin-acceptance criteria; enforced at the store/live-ops layer.

---

### Pitfall 10: Trademark / IP Exposure (Rebellion actively owns and works the Battlezone IP)

**What goes wrong:**
"Battlezone" is not dormant abandonware — **Rebellion Developments bought the Battlezone IP out of Atari's 2013 bankruptcy** and has actively shipped modern products under it (Battlezone 98 Redux in 2016, Battlezone: Combat Commander in 2018, a 2016 VR title). The *"Battlezone"* name and logo are Rebellion trademarks. An active, product-shipping trademark owner is exactly the kind that sends cease-and-desist letters. Marketing a "spiritual successor" carelessly — using the Battlezone name, logo, unit names, faction names (NSDF/CCA), or lore terms ("bio-metal") — invites a trademark/copyright problem that could force a rename or store-page takedown *after* you've built brand equity.

**Why it happens:**
"Spiritual successor" marketing tempts creators to lean on the recognizable name for wishlists ("the Battlezone game you've been waiting for!"). And the line between homage and infringement is genuinely fuzzy, so people wander over it.

**How to avoid (the good news: the legal footing is solid if you stay disciplined):**
- **Mechanics are not copyrightable; expression is.** You can freely replicate the *gameplay* (tank+RTS+FPS, recycler-at-geyser economy, pilot-eject, quick-command menus). What you cannot use: the *name* Battlezone, logos, the specific unit/faction/lore names, audio, and any verbatim creative assets. The project's constraints already nail this — renamed factions, no "bio-metal/NSDF/CCA," original lore.
- **Store page: "inspired by classic 90s hybrid FPS/RTS," never "Battlezone."** Using "inspired by" and describing the *genre* is legally defensible; naming the trademark in marketing copy is the risk. Do not use "Battlezone" in the title, tags, keywords, or capsule.
- **Watch adjacent trademarks too.** Rebellion's BZ2 remaster is literally titled *"Combat Commander"* — avoid that exact phrasing in your marketing even though "commander" as a generic role term is fine.
- **Pick the real title with this in mind** (the working title "BZ-Successor" is internal only; the real name is chosen before the Steam page — good). Clear the final name against existing game trademarks before committing marketing to it.
- **Keep the "legally clean" review as an explicit gate before the store page goes live.**

**Warning signs:**
- Any marketing draft containing "Battlezone," Rebellion's unit/faction names, or "Combat Commander."
- Community/press framing that leans on the trademark and that you amplify rather than gently redirect.
- A final title that collides with an existing game trademark.

**Phase to address:** **Naming / Store-page / Launch phase** (a legal-clean checklist gates the public store page). The renamed-assets discipline applies **from the first asset created** (Vibe/lore phase) so nothing has to be re-authored later.

---

## Technical Debt Patterns

Shortcuts that seem reasonable but create long-term problems.

| Shortcut | Immediate Benefit | Long-term Cost | When Acceptable |
|----------|-------------------|----------------|-----------------|
| Build solo-first, "add MP later" | Faster fun demo | ≈ full rewrite to make systems server-authoritative; endangers the flagship | **Never** — decide net model in Foundation; build host-as-server from day one |
| Apply physics in the frame loop (`_process`) | Simpler to write | Framerate-dependent feel, non-deterministic sim, broken replays & netcode | **Never** for simulation — fixed-timestep only |
| Let the AI hand-edit `.tscn`/`.tres` freely | Fast scene changes | Silent scene corruption, UID drift, unopenable files | Only with a headless "scene loads" CI gate catching it immediately |
| Trust green AI-written tests as proof of correctness | Fast "done" signal | False-positive test theater; regressions ship green | **Never** as sole signal — spec-first tests + mutation checks + feel gate |
| Ship many playlists/modes to "offer variety" | Looks feature-rich | Fragments a tiny population; every queue empties | **Never** at this scale — v1 = 1v1 + 5v5 only, hold the line |
| Tune feel on the RTX 5090 | Convenient (it's the dev box) | Values feel wrong on GTX-1060-class target; hides frame-coupling | **Never** sign a feel gate off-reference-hardware |
| Ship 5v5 requiring a human commander, AI commander "later" | 5v5 playable sooner | Reproduces the NS2 death (empty commander seat, blocked matches) | **Never** — AI commander backfill ships *with* 5v5 |
| Listen-server only, no dedicated option, for competitive | No server bill (matches budget) | Host has authority = host can cheat / has advantage in ranked PvP | Acceptable for casual/co-op-style; **not** for competitive integrity — see Security |
| Skip client-side prediction (raw Godot state-sync) | Less netcode work | Twitchy hovertank shooting feels laggy/rubber-bandy over real latency | Only for the slow RTS layer; the tank/FPS layer needs prediction |

## Integration Gotchas

Common mistakes when connecting to external services.

| Integration | Common Mistake | Correct Approach |
|-------------|----------------|------------------|
| Godot high-level multiplayer | Assuming `MultiplayerSynchronizer` gives you netcode "for free" | It's fine for 2-16 peers *state sync* (5v5 = 10, OK), but you build prediction, reconciliation, interest management, and matchmaking yourself. Replicate the *minimum* (position/rotation); use `@rpc` for discrete events and **validate every `any_peer` RPC on the server** (sender id, cooldowns, limits) |
| Steam microtransactions (skins) | Trying to sell in-game items client-side / via third-party payment | In-game purchases **must** use Steam Wallet via `ISteamMicroTxn` (`GetUserInfo` → `InitTxn` → finalize) from a **trusted purchasing server** — you need a backend, not a pure client. Third-party payment for in-game items is disallowed |
| Steam Inventory Service (cosmetics) | Granting/owning items on the untrusted client | Use the trusted-server mode (you already run authoritative servers) so item grants/ownership can't be spoofed; server-less mode is easier but weaker for a competitive F2P economy |
| Steam networking / hosting | Exposing player IPs / fighting NAT with a raw listen-server | Use Steam Datagram Relay (SDR)/Steam relay (matches the "Steam relay first" budget constraint) — hides IPs, handles NAT, no server fleet |
| VAC anti-cheat | Assuming VAC on a listen/P2P game stops cheaters | VAC mainly catches memory-tampering on *trusted servers*; it does little for listen-server/P2P. The real defense is **server authority** (below), not VAC |
| Steam F2P store setup | Not budgeting Steam's revenue share / F2P store rules into skin pricing | Steam takes its standard cut on Wallet transactions; price skins with that (and refund/chargeback risk) in mind; F2P still routes all purchases through Wallet |

## Performance Traps

Patterns that work at small scale but fail as usage grows.

| Trap | Symptoms | Prevention | When It Breaks |
|------|----------|------------|----------------|
| Replicating full world state every tick | Bandwidth balloons; jitter; server CPU spikes | Replicate minimum per-entity state; interest management (only send what a client can perceive); delta/quantize | As unit counts rise in RTS-scale 5v5 battles (dozens-hundreds of units) |
| RTS unit AI running full logic every frame for every unit | Framerate tanks as army grows | Time-slice/stagger AI ticks; LOD the AI (distant units think less); cap active pathfinding | Mid-to-late game when both teams have full armies |
| No client-side prediction on the tank | Rubber-banding, laggy-feeling shooting over real internet | Predict local tank movement + reconcile with server; interpolate remote entities | The moment real players play across real latency (feels fine on LAN/localhost) |
| Physics/feel validated only at high fps | "Feels great" in dev, "feels wrong/slow" for players | Fixed timestep + test at 30/60/144/240fps; feel-gate on GTX-1060-class hardware | On the actual minimum-spec target machine |
| Empty-lobby matchmaking | Queues never fill; players bounce | Bots fill any slot instantly (honestly labeled); concentrate population; don't fragment playlists | Any off-peak hour, and ~2 weeks after launch when the spike fades |
| Pathfinding/nav on large terrain with many units | Hitches when groups path | Precomputed navmesh, flow-fields or grouped steering for squads, budget path requests/frame | Large maps + big squads (the 5v5 flagship's worst case) |

## Security Mistakes

Domain-specific security issues beyond general web security.

| Mistake | Risk | Prevention |
|---------|------|------------|
| Client-authoritative movement/combat/economy | Speed hacks, teleport, instant-kill injection, scrap/pilot duping — the classic cheats | **Server owns truth; client sends inputs/requests only.** This kills entire exploit classes at the source and is the real F2P anti-cheat |
| Trusting a listen-server host in ranked/competitive | The host *is* the authority → host can cheat or gain advantage | Dedicated (or neutral relay-hosted) authoritative servers for ranked; reserve listen-server for casual; be explicit about which modes are trusted |
| Unvalidated `any_peer` RPCs | Any client can call server RPCs with arbitrary args | Validate sender id, ownership, cooldowns, and value ranges on the server for every RPC |
| Skin/inventory grants on the client | Item duplication, unlocking paid cosmetics for free | Grant/verify ownership on the trusted server via Steam Inventory Service; never trust client-claimed inventory |
| Relying on VAC as the anti-cheat plan | False sense of security; VAC does little for P2P/listen games | Treat server authority as *the* defense; VAC/kernel AC is a secondary layer only worthwhile if/when the game earns dedicated servers |
| Exposing raw IPs via direct-connect hosting | DDoS/harassment of hosts and players | Route through Steam Datagram Relay so IPs are hidden |

## UX Pitfalls

Common user experience mistakes in this domain.

| Pitfall | User Impact | Better Approach |
|---------|-------------|-----------------|
| Commander role feels like homework | Nobody volunteers; matches stall; role avoided | Give the commander moment-to-moment agency/fun; AI backfill so it's opt-in; teach it safely in solo/campaign |
| Jarring cockpit↔drone (or FPS↔RTS) transition | Feels like quitting to a menu; breaks flow (EA2's exact flaw) | Diegetic, instant, cheap toggle; same "chair," no hard mode-load |
| Steep unexplained hybrid onboarding | New players bounce; don't learn build/command | Interactive tutorial (not just videos — NS2's specific failure); mini-campaign teaches drive→fight→snipe→build→command in order |
| Empty lobby on first session | "Dead game" impression → uninstall + bad review | Never show an empty lobby; bots fill instantly and honestly |
| Genre confusion at the store page | Buyers don't understand it, don't install/stay | One legible fantasy hook ("command an army from inside your tank"), not a feature list; test the pitch on non-fans |
| Sneaking bots in disguised as humans | Betrayal → "fake PvP" reviews (a known review-killer) | Label bots clearly; be transparent it's a feature; set honest min-human thresholds |
| Cosmetics that affect readability/visibility | Perceived pay-to-win → review bomb | Skins provably neutral: no silhouette/target/visibility advantage |

## "Looks Done But Isn't" Checklist

Things that appear complete but are missing critical pieces.

- [ ] **Hover feel:** Looks tuned — verify it handles *identically* at 30/60/144/240fps (fixed timestep) and was feel-gated on **GTX-1060-class hardware**, not the 5090.
- [ ] **5v5 mode:** Looks playable — verify a match *starts and continues with zero human commanders* (AI backfill) and a player can drop into the commander seat mid-match.
- [ ] **Multiplayer:** Looks networked — verify it's **server-authoritative** (client can't assert state) and holds up over *simulated real latency*, not just localhost.
- [ ] **Green test suite:** Looks safe — verify tests fail when you *deliberately break* the code (mutation check), and that expected values come from spec, not from copied output.
- [ ] **Godot scenes:** Look fine — verify a headless CI pass *loads every `.tscn`* with no parse/UID errors after AI edits.
- [ ] **Bots:** Look like they fill matches — verify they're *honestly labeled* and competent enough to be fun (a bad bot is worse than a wait).
- [ ] **Solo content:** Looks like a retention floor — verify the game is genuinely fun at *population = 1* (skirmish + mini-campaign), tested off-peak.
- [ ] **Cosmetics:** Look cosmetic — verify no skin/HUD theme changes readability, target legibility, or visibility.
- [ ] **Store page / name:** Looks clean — verify **no** use of "Battlezone," Rebellion unit/faction names, or "Combat Commander"; "inspired by" framing only.
- [ ] **Anti-cheat posture:** Looks handled — verify server authority actually kills speed/teleport/dupe, and that ranked doesn't run on an untrusted listen-server host.

## Recovery Strategies

When pitfalls occur despite prevention, how to recover.

| Pitfall | Recovery Cost | Recovery Steps |
|---------|---------------|----------------|
| MP retrofitted onto solo-first architecture | **HIGH** | Refactor to host-as-server + deterministic sim module; expect it to touch every gameplay system. Cheaper the earlier it's caught — near-fatal if found post-"feature complete" |
| Commander seat empty in playtests | **MEDIUM** | Ship/upgrade AI-commander backfill; make role opt-in and drop-in; re-tune role for fun/agency; add safe practice mode |
| Framerate-coupled hover physics | **MEDIUM** | Move all sim to fixed-timestep accumulator; re-tune spring/damping; re-run golden-replay + reference-hardware feel gate |
| Corrupted Godot scene | **LOW** (if caught fast) | `git checkout` last good version; re-apply change via editor/tool script; add the headless load-gate that would've caught it |
| Test-theater regressions shipped | **MEDIUM** | Introduce mutation testing + spec-first rewrites of load-bearing tests; re-verify the affected systems by hand/feel gate |
| Cold-start empty population at launch | **HIGH** | Lean on bots + solo as the floor; run community match-nights; pursue a Next Fest/demo re-spike; do not fragment playlists further |
| P2W-perception review bomb | **MEDIUM-HIGH** | Publicly reverse the offending item/pricing fast; reaffirm cosmetic-only pledge; engage the community directly (indie's advantage) |
| Trademark C&D from Rebellion | **MEDIUM** (if names were clean) / **HIGH** (if not) | If assets were kept clean, likely just remove any "Battlezone"/marketing references; if the *title* infringes, rename + rebuild brand equity |

## Pitfall-to-Phase Mapping

How roadmap phases should address these pitfalls. (Phases are topic-labels; the roadmap will assign numbers/order — but note the **ordering implications** flagged below.)

| Pitfall | Prevention Phase | Verification |
|---------|------------------|--------------|
| MP retrofit ≈ rewrite | **Foundation/Architecture (first)** — decide server-authoritative + host-as-server + deterministic sim *before* gameplay features | A two-client server-authoritative "hello hovertank" exists before the sandbox is fleshed out |
| Framerate-coupled / bad hover feel | **Foundation** (fixed timestep) + **Hover Feel Prototype (early)** | Golden-replay identical across framerates; feel gate signed on GTX-1060-class hardware |
| AI test theater | **Foundation** (test philosophy: spec-first, mutation-checked, golden-replay-weighted, feel-gate-separate) + **every phase** (advance rule) | Deliberate code break turns tests red; humans read what tests assert |
| Godot scene corruption / asset drift | **Foundation** (headless "every scene loads" CI, `.gitignore`/`.gitattributes` UID rules) + **every phase** | CI load-test of all `.tscn` passes after AI edits |
| Hybrid "master of none" / jarring transition | **Every gameplay phase** (dual-scored feel gate) — esp. **Cockpit-Commander/economy** and **Drone-view** phases | Both halves independently clear the feel bar; transition scored "seamless" |
| Commander-scarcity trap | **Solo/Skirmish-AI phase** (build the AI commander, scope it as MP backfill) → **5v5 Commander Mode phase** (opt-in/drop-in design) | 5v5 starts & runs with zero human commanders; players drop into the seat mid-match |
| Cold-start death spiral | **Solo/bots-as-floor phase** + **Netcode phase** (bots fill any slot) + **Launch/Marketing** (Next Fest demo, wishlists) | Game fun at population=1 off-peak; no empty lobby reachable; ~7-10k wishlists pre-launch |
| Scope creep / burnout | **Every phase transition** (Out-of-Scope list as a hard gate) | Nothing enters Active without something leaving; feel gates & stages stay small |
| Monetization backlash (P2W) | **Monetization/Skins phase** (after the game is fun) | Every cosmetic passes the "no readability/visibility advantage" test |
| Trademark exposure | **Naming/Store-page/Launch phase**; renamed-assets from **Vibe/lore phase** onward | Legal-clean checklist gates the public store page; no "Battlezone"/Rebellion terms anywhere |
| Anti-cheat / listen-server trust | **Netcode phase** (server authority) + **Launch phase** (ranked hosting decision) | Server authority provably blocks speed/teleport/dupe; ranked not on untrusted host |

## Sources

**FPS/RTS hybrid graveyard & commander problem**
- Silica player data — [SteamCharts: Silica](https://steamcharts.com/app/1494420) (all-time peak 1,421, May 2023; ~15-28 avg concurrent mid-2026); [Silica on Steam](https://store.steampowered.com/app/1494420/Silica/); [Silica — Wikipedia](https://en.wikipedia.org/wiki/Silica_(video_game)) (RPS "did not make the best of both worlds," "attrition not strategy")
- Natural Selection 2 commander problem — [Steam: "I wish there was no commander role"](https://steamcommunity.com/app/4920/discussions/0/828925849512173303/); [Steam: "No commander"](https://steamcommunity.com/app/4920/discussions/0/610573751149960116/); [Steam: Commander Practice](https://steamcommunity.com/app/4920/discussions/0/359543542247273198/); [NS Wiki: Commanding](https://naturalselection.fandom.com/wiki/Commanding)
- Nuclear Dawn commander-quality dependence & Savage 2 rating system — [Destructoid review](https://www.destructoid.com/reviews/review-nuclear-dawn/)
- Executive Assault 2 (solo dev, FPS half "clunky," "jarring" transition) — [VaporLens review analysis](https://vaporlens.app/app/510500/executive_assault_2); [Steam page](https://store.steampowered.com/app/510500/Executive_Assault_2/); [PCGamesN](https://www.pcgamesn.com/executive-assault-2/steam)
- Battlezone 1998 commercial history (~48-73k retail, OEM-bundle survival, "branding/marketing/unusual design") — [Battlezone (1998) — Wikipedia](https://en.wikipedia.org/wiki/Battlezone_(1998_video_game))

**F2P cold-start, bots, launch**
- Multiplayer death spiral / DOA — [Cultured Vultures: Dead On Arrival](https://culturedvultures.com/multiplayer-games-dead-on-arrival/); [HN: online MP as an indie](https://news.ycombinator.com/item?id=7734806)
- Bots done wrong ("sneaking bots = trash") — [PC Gamer](https://www.pcgamer.com/games/fps/games-that-try-to-sneak-bots-into-multiplayer-matches-are-automatically-trash/); [Steam: ONRAID "fake PvP"](https://steamcommunity.com/app/511800/discussions/0/1290691308568550453/)
- Steam Next Fest / wishlists / co-op-is-the-viral-predictor — [Althera: Steam Wishlist Strategy 2026](https://altheragames.com/en/blog/steam-wishlist-guide); [How To Market A Game: demos](https://howtomarketagame.com/2026/02/02/should-you-keep-your-demo-up-post-launch/)

**Multiplayer architecture & hover physics**
- MP retrofit ≈ rewrite — [Vadimskyi: client-server netcode](https://www.vadimskyi.com/client-server-netcode-architecture-for-large-multiplayer-games/); [GameDev.net: Poor Man's Netcode](https://gamedev.net/tutorials/programming/networking-and-multiplayer/the-poor-mans-netcode-r4851/)
- Godot 4 MP limits (2-16 peers, you build prediction/reconciliation/matchmaking, validate any_peer RPCs) — [StraySpark: authoritative server in Godot 4](https://www.strayspark.studio/blog/godot-4-multiplayer-networking-authoritative-server); [Godot Forum: Synchronizer vs RPC](https://forum.godotengine.org/t/multiplayersynchronizer-vs-rpcs/115962)
- Fixed timestep / framerate-dependent physics — [Gaffer On Games: Fix Your Timestep](https://gafferongames.com/post/fix_your_timestep/); [Gaffer On Games: Spring Physics](https://gafferongames.com/post/spring_physics/); [The Orange Duck: Spring-Roll-Call](https://theorangeduck.com/page/spring-roll-call)
- Hover spring-damper / stay-upright / terrain feel — [GameDev.net: hovercraft theory](https://www.gamedev.net/forums/topic/181996-hovercraft-theory-hovering-forces-damping-springs/); [Unity Discussions: hovercraft physics](https://answers.unity.com/questions/456400/how-to-face-hovercraft-physics.html)

**AI-orchestrated gamedev**
- LLM test theater / false-positive tests — [Medium: Why AI-generated unit tests fall short](https://shekhar14.medium.com/unmasking-the-flaws-why-ai-generated-unit-tests-fall-short-in-real-codebases-71e394581a8e); [arXiv: CITYWALK (false-positive executable tests)](https://arxiv.org/pdf/2501.16155)
- LLM code maintainability at scale — [Sonar: LLM code generation quality](https://www.sonarsource.com/resources/library/llm-code-generation/); [arXiv: LLM impact on maintainability](https://arxiv.org/pdf/2601.20879)
- Godot scene corruption / UID conflicts — [Bugnet: Godot UID conflict after merge](https://bugnet.io/blog/fix-godot-resource-uid-conflict-after-merge); [Godot Forum: constant .tscn merge conflicts](https://forum.godotengine.org/t/constant-merge-conflictions-in-tscn-files/116509); [Godot issue #77289: scenes corrupt on move](https://github.com/godotengine/godot/issues/77289)
- Solo-dev scope creep / burnout — [Wayline: Scope Creep, the silent killer](https://www.wayline.io/blog/scope-creep-solo-indie-game-development); [GameSpot: Peak devs burnout](https://www.gamespot.com/articles/after-peaks-success-its-devs-face-burnout-and-big-decisions/1100-6539195/)

**Steam F2P, anti-cheat, trademark**
- Steam microtransactions / inventory (must use Wallet, trusted server, ISteamMicroTxn) — [Steamworks: Microtransactions](https://partner.steamgames.com/doc/features/microtransactions); [Steamworks: Inventory Service](https://partner.steamgames.com/doc/features/inventory); [Steamworks: Free To Play](https://partner.steamgames.com/doc/store/freetoplay)
- Server-authority as the real anti-cheat — [Crux: Server-Authoritative Anti-Cheat (2026)](https://crux.supercraft.host/blog/server-authoritative-anti-cheat-backend/); [Steam Support: VAC](https://help.steampowered.com/en/faqs/view/571A-97DA-70E9-FF74)
- F2P monetization backlash / review bombs — [Wikipedia: List of review-bombing incidents](https://en.wikipedia.org/wiki/List_of_review-bombing_incidents); [Steam: THE FINALS cosmetic pricing](https://steamcommunity.com/app/2073850/discussions/0/6026443283691573581/)
- Spiritual-successor legality (mechanics not copyrightable; "inspired by" defensible) — [Odin Law: when spiritual successor becomes infringement](https://odinlaw.com/when-does-spiritual-successor-become-copyright-infringement/)
- Rebellion owns Battlezone IP (Atari 2013 bankruptcy; trademarks name/logo; ships remasters) — [Rebellion Developments — Wikipedia](https://en.wikipedia.org/wiki/Rebellion_Developments); [Battlezone: Combat Commander on Steam](https://store.steampowered.com/app/624970/Battlezone_Combat_Commander/)

---
*Pitfalls research for: F2P multiplayer FPS/RTS hovertank hybrid (Battlezone spiritual successor), solo AI-orchestrated dev*
*Researched: 2026-07-11*
