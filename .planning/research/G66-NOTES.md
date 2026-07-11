# Community Mod Intel: BZ2 "G66 2.0" (watched 2026-07-11)

Source: "Battlezone 2 G66 2.0 Revisited – Smarter AI, New Units & Chaos" — 314Reactor, 26.5 min, full transcript + frames analyzed. G66 2.0 = beta Workshop port (by Puspus et al.) of the classic Route 66 / GAIPS66 mod lineage (orig. Natty Bumppo) for BZ2 Combat Commander remaster. ~171 Workshop subscribers — honest niche-size signal.

The community's favorite mod is an **AI mod**. Its headline features are exactly our Smart-AI pillar. What players celebrate in it tells us what to build.

## Steal for Milestone 1

1. **Difficulty = swappable AI plan sets, not stat cheats.** G66 ships "Level 1 Easy AIP → Level 5 Insane AIP" — whole AI *plans* swap per difficulty. Maps to SOLO-02's 3 difficulties: each difficulty is a different commander brain profile (ramp speed, aggression, verb weights), not +50% HP.
2. **The attack ramp curve is the fun.** Commentator explicitly praises: AI pressures you from minute one with cheap patrol attacks (no full base needed), while its real base-building starts on a delay — grace period to build, never a dead screen. Our AI commander phase should tune exactly this curve: early scripted patrol pressure → real economy-driven war machine later.
3. **Base-independent patrols.** Enemy patrol squads that exist without a functioning economy = constant map pressure + something to scout. Cheap to implement, huge liveliness win.
4. **AI priority debug overlay.** G66 surfaces live AI state on screen ("Attacker priority 220", "BaseBuildMinimums priority 530", "requirements not met"). We should build this from day one of the AI commander phase — an inspectable priority readout makes AI tunable by a non-coder owner and testable by agents (assert priorities respond to stimuli).
5. **The announcer ("Betty").** BZ's female base-status voice ("offensive unit lost") is deep nostalgia — players mod HD sound but keep Betty. Add a base-announcer voice line set to CBT-05 scope (distinct from unit barks).
6. **Spectacular deaths.** "I love the way those ships explode and fly in the air" — physics-launched wreck deaths with particles. Cheap, load-bearing for feel. Belongs in the combat phase feel gate.
7. **Vehicles kneel/animate for pilot entry** (walker kneels to let you in) — the hop-in moment as a tiny cinematic. Fits our hijack/enter flow.

## Steal for Milestone 2+

1. **Environmental hazard toggles** (G66: earthquakes damaging buildings, eruptions, random fauna). Earthquakes create repair logistics + can destroy pool infrastructure. Our versions: meteor showers (moon), dust storms (Mars — also blinds intel/fog: storms + jammer + fog synergy). Skirmish "chaos knobs."
2. **Random pool/field placement option** — randomized economy layout per match = fresh strategic puzzle on the same terrain. With pools-as-core this is a replayability multiplier (and an AI robustness test).
3. **Hardpoint loadout customization** — pick weapons per hardpoint at the factory before building (G66/BZ2 armory model). Pre-battle loadout strategy; big scope, big depth.
4. **Buildable infantry with kit options** (rockets/sniper/satchel/booster) — expands the on-foot layer beyond snipe.
5. **Building upgrades** (gun tower → tower 2; power gen L1→L3 instead of spamming structures) — base QoL depth.
6. **Ability-based snipe counters** — G66 AI blink-teleports *when sniped*. Late-game special units with escape abilities keep the snipe mechanic from trivializing (and AI actually using abilities reads as "smart").
7. **Unit veterancy / skill progression** — units gain skill over a match; G66 exposes it as options.

## Market signals

- A 27-year-old game's most-loved mod is still actively updated (AI-fix changelog Jan 2026); community lives on Workshop + Discord + bzscrap.org.
- Add-on culture (HUD colorizers, sound packs, music packs, skydome fixes) = direct evidence players in this niche pay attention to cosmetic/HUD themes → supports F2P HUD-theme skins.
- ~171 subscribers on the flagship mod = the niche is loyal but small; consistent with FEATURES.md "plan for hundreds of concurrents." Solo+1v1-first strategy remains correct.
