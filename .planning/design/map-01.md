# Map 01 — "Crown Basin" (working name) — owner design 2026-07-11

The signature map. One layout, two scale variants: **1v1 scale ships in Milestone 1** (Phase 10); the **5v5 variant** (same identity, bigger, more pools) ships with the 5v5 milestone. Designed so the layout IS the game's identity, like a MOBA's one iconic map.

## Owner spec (verbatim intent)

- 2 or 3 paths between the bases
- A central area in the middle with pools
- A hill that commands ("grounds") that central area — an important chokepoint

## Layout (180° rotational symmetry — fair for both sides)

```
      BLUE BASE (geyser + 2 home pools)
     /            |                \
  WEST LANE   CENTER PATH      EAST LANE
  (wide,      (through the     (canyon,
  Titan-        basin)          cover-rich)
  friendly)       |
   [pool]    CROWN BASIN       [pool]
     |     3 pools around       |
     |     THE HILL (crest      |
     |     commands all 3)      |
     \            |            /
      RED BASE (geyser + 2 home pools)
```

- **Two paths, fully separate (owner rev 2026-07-11 v2):**
- **MAIN PATH**: the wide central road — base → basin → base, straight through the Crown fight. Titan/siege-friendly, fully exposed. The ONLY way through the middle.
- **THE HIGH RIDGE (side path)**: ONE narrow **elevated** road along the east edge, base to base, **no connection to the main path** and on a **higher plane** than it (owner spec: height advantage — "the one controlling it can bomb from far using the height"). Siege units on the ridge bombard the main road and basin approaches below. Holds 2 contested pools at equal distance from each base. The only ways UP are the two mouths at the bases; any tank can hover-JUMP DOWN off it (one-way commitment, pure BZ). Jammer heaven, spotter country (drones spot for the ridge guns).

**Height hierarchy (the map in one line): valley floor (main path, basin) < HIGH RIDGE < the Crown's crest.** The ridge outranges the road; the Crown outranges the ridge near the basin; the road is fastest but lowest. Three tiers, three tradeoffs.

## The Crown (center hill)

- Dead center, overlooking a basin holding **2 pools** at the hill's base.
- **Crest commands both basin pools**: direct line-of-sight and fire down into the basin (WRLD-05 hull-down works on the rim).
- **Access is class-political (WRLD-04):**
  - Two ramps facing the main-road mouths (N/S, symmetric) — the only routes up for MBT/Titan/builders; assaults up the hill flow naturally out of the main road.
  - Steep faces everywhere else, with marked **Scout-only scramble routes on the east/west faces** (and the hill-launch jump: a Scout at speed can leap OFF the crest into the basin — cinematic escape/gank).
  - Siege units cannot climb under fire — but their artillery **arcs onto the crest from the main-path approaches** (the counter to a turtled hill).
- **Crest is buildable** (small footprint): a gun tower or uplink up there is dominant — and exposed. The hill is the four verbs in one place: scout from it, jam around it, hold it with towers, break it with arcing siege.

## Economy distribution (counts tunable in playtest)

| Location | Pools | Politics |
|----------|-------|----------|
| Each base (×2) | 2 | Safe home income — the floor |
| High ridge (×1, east) | 2 | Economy + fire superiority in one corridor — contested, isolated, elevated |
| Crown Basin | 2 | Both WEST of the hill at equal distance from Crown AND ridge (owner spec) — the hill itself shields them from ridge bombardment; the ridge can't farm the basin, it must come down |

Total 8 pools (1v1 scale): 4 home, 2 side path, 2 basin. Fairness: the side path's 2 pools sit at mirrored distances from each base; the corridor serves both sides identically (same length both directions). Design intent: home pools sustain you; the ridge is the mid-game fight (economy AND artillery superiority over the road); the basin + Crown decide the endgame.

## Mode variants

- **1v1 (M1, Phase 10):** scale tuned so base-to-basin is a meaningful drive but rotations matter (~90-120s crossing at MBT speed — tune in feel gate).
- **5v5 (M2):** same layout scaled up; basin grows to 4-5 pools; lanes widen for squad fights; each lane roughly maps to a captain assignment.
- Biome: red canyon biome (WRLD-01) fits naturally; geysers vent along the side-path canyon for vibe.

## Phase mapping

- Built in **Phase 10 (Maps & Biomes)** as map #1 of WRLD-02's three; greybox version can appear as the test arena earlier (Phases 5-9 need terrain with lanes/hill to exercise climb limits, LOS, fog, and AI pathing — build Crown Basin greybox FIRST and let every system phase test on it).
- Sketch: `.planning/design/map-01-sketch.html`
