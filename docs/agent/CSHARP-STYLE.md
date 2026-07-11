# C# Style Guide — BZ-Successor

**Audience:** AI executor agents writing C# for this project in any later phase. Read this before writing a single line of gameplay, sim, or netcode C#. It is a hard constraint, not a suggestion. Its companion is `docs/agent/UNITY-PATTERNS.md` (asmdef seams, scene/`.meta` discipline, test posture).

**Why this exists:** This is a deterministic, server-authoritative, code-first Unity 6.3 LTS project. A rule broken here — a frame-coupled sim, a nondeterministic RNG, a per-frame allocation on the hot path — propagates silently into every later phase and only surfaces as a desync or a stutter weeks later. The compiler catches some of it; this guide plus the Plan 06 source-scan `ArchitectureTests` catch the rest.

---

## 1. Base conventions

- **Microsoft C# naming.** PascalCase for types / methods / properties, camelCase for locals / parameters, `_camelCase` for private fields, PascalCase for consts. One public type per file; file name equals type name.
- **`[SerializeField] private` over public fields.** Never make a field public just to see it in the Inspector. Encapsulate; expose behavior, not state.
- **Cache component references.** Resolve `GetComponent` once (in `Awake` / construction) and store it. NEVER call `GameObject.Find`, `FindObjectOfType`, `FindObjectsByType`, or `Resources.Load` in a hot path (`Update`, the fixed-tick loop, per-unit loops).
- **No per-frame allocations or LINQ in the fixed-tick sim loop.** No `new` of reference types, no closures, no LINQ (`Select` / `Where` / `ToList`), no `foreach` over allocating enumerators inside `SimWorld.Step()` or anything it calls. Allocations there feed the GC, and a GC spike blows the RTX-3050 / 60fps (16.67 ms) frame budget — the project's performance bar (see PROJECT.md). Pre-allocate buffers and reuse them.
- **Prediction inputs and states are `struct`s.** The tank's input (thrust, steer, strafe, fire) and its replicated state (position, velocity, hover height, attitude) are value types — no heap, no GC, cheap to copy for rollback / resimulation. This is also what the netcode prediction path expects (Phase 2+).
- **`sealed` by default** for classes not designed for inheritance; prefer composition.

---

## 2. FORBIDDEN inside `BZ.Sim` (and `BZ.Commands`)

`BZ.Sim` and `BZ.Commands` are the deterministic core. The asmdef flag `noEngineReferences: true` makes `using UnityEngine;` a **CS0246 compile error** there — so the `UnityEngine.*` rows below fail to build. **But the compiler does NOT block the plain-BCL rows** — they compile silently and corrupt determinism at runtime. Those are caught only by the **Plan 06 `ArchitectureTests` source-scan** (`SimSource_HasNoBannedBclTokens`). **This table and that test MUST stay in sync** — add a row here, add the token there, in the same commit.

| Forbidden token | Blocked by `noEngineReferences`? | Why it is banned |
|---|---|---|
| `UnityEngine.Time.*` (`Time.deltaTime`, `Time.time`, `Time.fixedDeltaTime`) | Yes — CS0246 | Frame-coupled wall clock. The sim's only time is its integer tick counter; the one wall-clock read in the whole codebase is `BZ.View.SimDriver`. |
| `UnityEngine.Random` | Yes — CS0246 | Engine RNG surface; not seed-portable. Use the seeded `Pcg32` service inside `BZ.Sim`. |
| `Unity.Mathematics.Random` | Effectively — CS0012 trap | Good algorithm, but the package carries `UnityEngine` conversion surface; referencing it from a `noEngineReferences` assembly triggers the CS0012 overload trap (see UNITY-PATTERNS.md §1 / Pitfall 4). Use `Pcg32`. |
| `System.Random` | **No — compiles silently** | Microsoft documents that its algorithm may change across .NET / runtime versions and is explicitly NOT guaranteed stable — cross-version instability breaks golden replays. |
| `System.DateTime.Now` | **No — compiles silently** | Wall-clock read; nondeterministic; replay diverges by time-of-day. |
| `System.DateTime.UtcNow` | **No — compiles silently** | Wall-clock read; same failure mode as `DateTime.Now`. |
| `System.Environment.TickCount` | **No — compiles silently** | Machine-uptime clock; nondeterministic. |
| `System.Diagnostics.Stopwatch` | **No — compiles silently** | Wall-clock timing; never gate sim logic on elapsed real time. |
| `System.Threading.Tasks.Task.Delay` | **No — compiles silently** | Real-time async delay; the sim advances by ticks, never by wall-clock waits. |
| `System.Threading.Thread.Sleep` | **No — compiles silently** | Real-time block; same reason as `Task.Delay`. |
| `System.Guid.NewGuid` | **No — compiles silently** | Nondeterministic unique-value source; assign ids from a seeded / counter source inside the sim instead. |

**Rule of thumb:** if a call answers *"what time is it in the real world?"* or *"give me a random/unique value from outside my seed,"* it is banned in `BZ.Sim` / `BZ.Commands`. Time comes from the tick counter; randomness comes from `Pcg32(seed, stream)`.

**The dependency trap (Pitfall 4):** `BZ.Sim` and `BZ.Commands` reference **nothing external — no Unity packages, no NuGet — ever.** Even a benign third-party method compiles to **CS0012** if any overload in its set mentions an engine type. Keep the deterministic core dependency-free for the life of the project.

---

## 3. Deterministic-math rules

The golden-replay harness hashes discrete sim state each tick and compares it against a recorded golden. Float handling is load-bearing:

1. **Prefer integer / fixed-point state** wherever natural — tick counters, entity ids, authority / owner ids, and the economy (metal, pilots) are exact integers.
2. **Never hash raw float bits.** Floats that must exist (positions) are **quantized at hash time to 1/1024 world units** (`Add((long)Math.Round(v * 1024f))`). Raw-bit hashing desyncs across machines.
3. **No transcendentals in hashed state paths.** `Math.Sin`, `Math.Cos`, `Math.Pow`, `Math.Tan` and friends are not cross-runtime-guaranteed. `+ - * /` and `sqrt` are IEEE-754-deterministic on the x64 SSE2 path we ship. If a system needs sin/cos, keep the result OUT of the hashed state or precompute a fixed table.
4. **Same-platform guarantee is what we rely on:** the dev box and the CI runners are both linux-x64, so hashes recorded locally hold in CI. Cross-OS trajectory identity is a later-phase, quantized-trajectory problem — never a raw-bit expectation.

---

## 4. Naming discipline — no AI agent names in shipped code

No AI executor / model / agent proper name may appear in any shipped or quoted string, comment, identifier, log line, HUD text, or asset in this project (owner rule: engine and technology names are fine in public; AI agent names are not). Refer to tooling generically — "the executor," "CI," "the sim." This applies to everything a build or a commit can expose.

---

## 5. Where these rules are enforced

- **Compiler:** `noEngineReferences: true` on `BZ.Sim` / `BZ.Commands` blocks the `UnityEngine.*` rows at build time (CS0246); the CS0012 trap blocks external-package references.
- **Source-scan test (Plan 06 `ArchitectureTests`):** `SimSource_HasNoBannedBclTokens` scans `Assets/Scripts/Sim` **and `Assets/Scripts/Commands`** (the whole engine-free core, matching this doc's §2 heading) for the plain-BCL tokens the compiler cannot see. The scan is a raw substring match — **comments count**; never name a banned token even in a doc comment. Keep this doc's table and that test's `banned[]` array identical — they are two copies of one contract.
- **Reflection test:** `SimAssembly_ReferencesOnlyCommands` asserts the compiled `BZ.Sim` assembly references only `BZ.Commands` (no `UnityEngine`, `BZ.View`, or `BZ.Net`).

See `docs/agent/UNITY-PATTERNS.md` for the full asmdef graph, scene / `.meta` discipline, and the sabotage-checked test Definition-of-Done.
