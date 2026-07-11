# Unity Patterns — BZ-Successor (code-first)

**Audience:** AI executor agents writing Unity code in any later phase. Read this and `docs/agent/CSHARP-STYLE.md` before writing C# or touching the project layout. These are hard constraints derived from the Phase-1 research (asmdef seams, deterministic tick, VCS hygiene) and the locked engine decision (Unity 6.3 LTS, code-first).

**Tripwire:** This file documents the *contract* that Plan 04 (project creation) implements. **If the real project layout ever deviates from the graph below, update this file in the same commit as the deviation.** A stale rails doc is worse than none.

---

## 1. The asmdef seam graph (compile-enforced architecture)

The architecture seams are enforced by Unity assembly definitions (`.asmdef`), not by convention or a runtime grep. Reference lists are allow-lists: an assembly can only see what it names. Use **name references, not GUIDs** (Inspector: "Use GUIDs" off) — names diff cleanly and are AI-legible.

```
BZ.Sim        → BZ.Commands                         (noEngineReferences: true, autoReferenced: false)
BZ.Commands   → (nothing)                            (noEngineReferences: true, autoReferenced: false)
BZ.Net        → BZ.Sim, BZ.Commands                  (shell in Phase 1; authority is a first-class field from day 0)
BZ.View       → BZ.Sim, BZ.Commands                  (Net is NOT referenced by View)
BZ.Editor     → BZ.View, BZ.Sim, BZ.Commands         (Editor platform only)
BZ.Sim.Tests  → BZ.Sim, BZ.Commands                  (EditMode)
BZ.PlayTests  → BZ.View, BZ.Sim, BZ.Commands         (PlayMode)
```

- **`noEngineReferences: true` on `BZ.Sim` and `BZ.Commands`** removes `UnityEngine` / `UnityEditor` from their compilation: `using UnityEngine;` inside Sim becomes a **CS0246 compile error**. The deterministic core literally cannot see the engine.
- **`autoReferenced: false` on `BZ.Sim` and `BZ.Commands`** stops any stray non-asmdef script (`Assembly-CSharp`) from reaching into the core.
- **The core references NOTHING external — ever.** No Unity packages, no NuGet. A `noEngineReferences` assembly can still hit **CS0012** ("type `UnityEngine.X` is defined in an assembly that is not referenced") merely by calling a third-party method whose overload set mentions an engine type (Pitfall 4). So `BZ.Sim` / `BZ.Commands` reference only each other, for the life of the project.
- **Direction is one-way.** `View` and `Net` read/serve the sim; the sim never references them. `View` reads sim state and never mutates it. `Net` (an empty shell in Phase 1) carries the authority / owner seam so netcode at Phase 12 is *additive*, not a rewrite.
- **Every `.cs` lives under an asmdef.** `Assembly-CSharp` (code outside any asmdef) auto-references everything and bypasses the seams — a guard test asserts it stays empty. **Never "fix" a seam violation by weakening an asmdef.**

---

## 2. Minimal-scene rule

- **Exactly ONE boot scene** (`Boot.unity`) in Phase 1. It holds a single GameObject with a `Bootstrap` entry `MonoBehaviour`. The scene YAML stays ~40 lines forever.
- **The world is built in C#.** `Bootstrap` constructs the `CommandBus` + `SimWorld`, adds the `SimDriver`, and spawns any greybox content (floor, camera, light) from code — nothing important lives in the scene graph. Result: tiny, reviewable `.unity` diffs.
- **Prefabs are wired from code**, referenced through a flat **ScriptableObject registry** (or Addressables). Prefer **ScriptableObject / JSON config over deep prefab hierarchies** for anything an agent will edit — flat text diffs cleanly; deep prefab trees do not.

---

## 3. Fixed-tick rule (the sim never touches the wall clock)

- **The sim advances only via `SimWorld.Step()`** — one tick, the single mutation path. Time inside the sim is an integer tick counter; `dt` is a compile-time constant (`TickRate = 60`, one named seam, not cement).
- **The ONLY wall-clock read in the entire codebase is `BZ.View.SimDriver`** — an owned accumulator (`_accumulator += Time.unscaledDeltaTime; while (_accumulator >= FixedDt && steps < MaxCatchUpTicks) world.Step(...)`) with a spiral-of-death guard that drops *time*, never *determinism*.
- **NEVER `FixedUpdate`, NEVER `Time.*` inside the sim.** `FixedUpdate` couples the loop to Unity's physics stepping and the global `Time.fixedDeltaTime` project setting (which any package can perturb, and which is unavailable headless-by-construction). The owned accumulator makes EditMode tests trivially fast — `for (int i = 0; i < 10_000; i++) world.Step(empty);` runs in milliseconds with no player loop at all. PlayMode tests exercise the *same* world through `SimDriver` to prove the wiring.

---

## 4. `.meta` and YAML hygiene

- **Asset Serialization = Force Text** and **Version Control = Visible Meta Files** (both 6.x defaults — verify, don't assume). Keep `ProjectSettings/` and `Packages/manifest.json` in text and committed.
- **An asset and its `.meta` are an atomic pair in every add / move / delete / commit.** All cross-references (prefabs, scenes, ScriptableObjects) are stored as GUIDs living in `.meta` files — an agent that creates, moves, or deletes an asset **without** the matching `.meta` operation **silently breaks every reference to it**. Never casually delete or regenerate a `.meta` (its GUID *is* the reference key; a changed or lost GUID severs links with no error). This atomic-pair rule has no exceptions.
- **Never commit `Library/`** — it is a rebuildable cache (expect a slow first checkout / first CI run). Commit the official Unity `.gitignore` *before* project creation so `Library/`, `Temp/`, `Logs/`, `UserSettings/` never enter history.
- Enable **UnityYAMLMerge (Smart Merge)** for the rare scene / prefab merge; scenes stay near-empty anyway under the minimal-scene rule.

---

## 5. Engine-version pin discipline

- **Pin exactly ONE Unity 6.3 LTS patch.** `ProjectSettings/ProjectVersion.txt` (`m_EditorVersion: 6000.3.x`) is the pin — committing it IS the pin. game-ci reads it (`unityVersion: auto`) to select the Docker image, and any agent opening the project with a different editor triggers Unity's upgrade prompt (the tripwire).
- **Upgrade only deliberately, on a branch, behind green CI.** Run the full test suite before merging any patch bump and read per-patch URP / API deprecation notes — Unity 6 patch upgrades are not always safe (community reports of URP renderer-asset breakage on minor bumps). Never commit `Library/` across a bump.

---

## 6. Definition of Done for executor agents (spec-first, sabotage-checked)

A task is NOT done because code compiles and tests are green. It is done when:

1. **Behavior is specified before it is implemented** (spec-first) — the test encodes the *intended* behavior, not the code's current behavior.
2. **Every test has been sabotage-checked: you have proven it can FAIL.** The cycle is **break → red → revert → green**: deliberately break the behavior under test, watch the test go red, revert the break, watch it go green again — and **record that cycle in `implementation-notes.md`**. A test that has never been shown to fail does not count; it may be test-theater (green because it asserts nothing). This is the primary defense against AI-generated tests that cannot fail.
3. **Deviations are logged.** Any departure from the plan (what + why), surprise, landmine, or changed tuning value is appended to the phase's `implementation-notes.md`, committed with the work. An undocumented deviation is a verification failure. If a plan ships with zero deviations, say so explicitly — silence is not evidence.
4. **Green tests never substitute for the human feel gate.** Where a phase touches feel, the owner's pre-written feel checklist — judged on RTX-3050-class settings, never top-end hardware — is the final gate. Automated green is necessary, not sufficient.

---

**Companion:** `docs/agent/CSHARP-STYLE.md` — naming conventions, the forbidden-in-`BZ.Sim` API table, and the deterministic-math rules.
