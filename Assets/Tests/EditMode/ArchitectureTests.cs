using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace BZ.Sim.Tests
{
    /// <summary>
    /// The anti-drift guard trio (plan 01-06, task 3 — ROADMAP SC2, threat T-06-02).
    /// Compile-time seams can be silently weakened by editing the asmdef itself; these
    /// guards make that erosion a red test:
    ///   Guard 1 — the BZ.Sim.asmdef text still pins noEngineReferences:true;
    ///   Guard 2 — the compiled BZ.Sim assembly references only BZ.Commands
    ///             (no UnityEngine*, no BZ.View, no BZ.Net);
    ///   Guard 3 — no Sim/Commands source contains a banned BCL nondeterminism token
    ///             (the loophole the compiler cannot see — CSHARP-STYLE.md section 2).
    /// Never "fix" a red guard by weakening an asmdef or this test — fix the offending
    /// code (UNITY-PATTERNS.md section 1).
    /// </summary>
    public sealed class ArchitectureTests
    {
        [Test]
        public void SimAsmdef_HasNoEngineReferences_True()
        {
            string asmdefPath = Path.Combine(Application.dataPath, "Scripts", "Sim", "BZ.Sim.asmdef");
            string json = File.ReadAllText(asmdefPath);
            string compact = Regex.Replace(json, @"\s", string.Empty);

            StringAssert.Contains("\"noEngineReferences\":true", compact,
                "SC-2b Guard 1: BZ.Sim.asmdef must keep noEngineReferences:true — flipping it re-admits " +
                "UnityEngine into the deterministic core (UNITY-PATTERNS.md section 1); never weaken the asmdef");
        }

        [Test]
        public void SimAssembly_ReferencesOnlyCommands()
        {
            AssemblyName[] referenced = typeof(SimWorld).Assembly.GetReferencedAssemblies();
            List<string> names = referenced.Select(a => a.Name).ToList();

            Assert.That(names, Does.Contain("BZ.Commands"),
                "sanity (anti-vacuous): BZ.Sim must actually reference BZ.Commands — if this disappears, " +
                "the reflection is probably looking at the wrong assembly");

            List<string> offenders = names
                .Where(n => n.StartsWith("UnityEngine") || n == "BZ.View" || n == "BZ.Net")
                .ToList();
            Assert.That(offenders, Is.Empty,
                "SC-2b Guard 2: the compiled BZ.Sim assembly must reference no UnityEngine assembly and " +
                "neither BZ.View nor BZ.Net — the sim never sees the engine, the view, or the wire " +
                "(only USED references land in assembly metadata; first use of a leaked type reds this)");
        }

        [Test]
        public void SimSource_HasNoBannedBclTokens()
        {
            // THE CONTRACT (T-02-01): this array mirrors the compiler-silent BCL rows of
            // docs/agent/CSHARP-STYLE.md section 2 ("FORBIDDEN inside BZ.Sim (and
            // BZ.Commands)") — two copies of one list, updated together in the same
            // commit. Scan-token → doc-row mapping (tokens are substrings so both the
            // qualified and unqualified spellings hit):
            //   System.Random        → System.Random
            //   DateTime.Now         → System.DateTime.Now
            //   DateTime.UtcNow      → System.DateTime.UtcNow
            //   Environment.TickCount→ System.Environment.TickCount
            //   Stopwatch            → System.Diagnostics.Stopwatch
            //   Task.Delay           → System.Threading.Tasks.Task.Delay
            //   Thread.Sleep         → System.Threading.Thread.Sleep
            //   Guid.NewGuid         → System.Guid.NewGuid
            // The UnityEngine.* / Unity.Mathematics rows of that table are enforced by
            // the compiler (noEngineReferences → CS0246/CS0012) + Guards 1-2, not here.
            string[] banned =
            {
                "System.Random",
                "DateTime.Now",
                "DateTime.UtcNow",
                "Environment.TickCount",
                "Stopwatch",
                "Task.Delay",
                "Thread.Sleep",
                "Guid.NewGuid",
            };

            // Both engine-free core assemblies are scanned — the doc forbids these
            // tokens in BZ.Sim AND BZ.Commands.
            string[] scanRoots =
            {
                Path.Combine(Application.dataPath, "Scripts", "Sim"),
                Path.Combine(Application.dataPath, "Scripts", "Commands"),
            };

            List<string> files = scanRoots
                .SelectMany(root => Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                .ToList();
            Assert.That(files, Is.Not.Empty,
                "sanity (anti-vacuous): the scan must actually see the Sim/Commands sources — " +
                "an empty file list means the paths are wrong, not that the code is clean");

            // Raw substring scan on purpose: COMMENTS COUNT. A banned token may not be
            // named even in a doc comment (01-05 landmine — a Pcg32 comment had to be
            // reworded to keep this scan clean).
            List<string> offenders = files
                .SelectMany(file => banned
                    .Where(token => File.ReadAllText(file).Contains(token))
                    .Select(token => $"{file}: {token}"))
                .ToList();

            Assert.That(offenders, Is.Empty,
                "SC-2b Guard 3: banned BCL nondeterminism tokens compile silently inside the engine-free " +
                "core and corrupt determinism at runtime — remove the call (time comes from the tick " +
                "counter, randomness from Pcg32); see docs/agent/CSHARP-STYLE.md section 2");
        }
    }
}
