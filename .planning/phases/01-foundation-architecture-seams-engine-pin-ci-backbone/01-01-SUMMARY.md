---
phase: 01-foundation-architecture-seams-engine-pin-ci-backbone
plan: 01
subsystem: infra
tags: [unity, gitignore, gitattributes, unityyamlmerge, unity-hub, unity-editor, apt, il2cpp, toolchain, vcs-hygiene]

# Dependency graph
requires: []
provides:
  - "Unity-aware .gitignore committed BEFORE any Unity artifact exists (Library/, Temp/, Logs/, UserSettings/, Builds/ ignored; *.ulf credential guard; InitTestScene noise ignored)"
  - "Root .gitattributes wiring UnityYAMLMerge (Smart Merge) for *.unity/*.prefab/*.asset + line-ending normalization"
  - "Unity Hub 3.19.5 installed via the official apt repo (deb822 source, Unity GPG-signed) and answering on the CLI"
  - "Unity 6.3 LTS editor 6000.3.19f1 (changeset 7689f4515d75) installed with linux-il2cpp + windows-mono modules, enumerable via the Hub"
  - "Re-probed + logged engine pin (6000.3.19f1 / 7689f4515d75) feeding the downstream ProjectVersion.txt pin (SC-4a) and game-ci CI image selection (WS-2)"
affects: [project-creation, ci-backbone, editor-config, engine-pin, all-downstream-unity-work]

# Tech tracking
tech-stack:
  added:
    - "Unity Hub 3.19.5 (apt, machine-global) — Linux editor manager"
    - "Unity 6.3 LTS editor 6000.3.19f1 (changeset 7689f4515d75, per-user under ~/Unity/Hub/Editor)"
    - "Unity module: linux-il2cpp (Linux Build Support / IL2CPP)"
    - "Unity module: windows-mono (Windows Build Support / Mono)"
  patterns:
    - "Repo-protection-first: VCS ignore + merge rules committed before Unity ever touches the tree (RESEARCH Pitfall 1)"
    - "Credential-as-gitignore: *.ulf license file never enters the repo; lives only in the UNITY_LICENSE Actions secret (threat T-01-01)"
    - "Install-time engine re-probe: the exact 6.3 LTS patch is chosen by endoflife + Docker-Hub + Unity-API probes at install time, not hard-coded (Pitfall 7)"

key-files:
  created:
    - .gitignore
    - .gitattributes
  modified:
    - .planning/phases/01-foundation-architecture-seams-engine-pin-ci-backbone/implementation-notes.md

key-decisions:
  - "Included the full canonical github/gitignore Unity.gitignore verbatim AND an explicit plain-form churn/credential block on top (satisfies the plan's literal ^Library/ grep + real git behavior)"
  - "Pinned Unity 6000.3.19f1 / changeset 7689f4515d75 — the re-probe confirmed the planning-time pin with ZERO drift (endoflife latest + all three game-ci docker images present)"
  - "Kept the package-managed deb822 /etc/apt/sources.list.d/unityhub.sources the .deb postinst shipped instead of hand-recreating the planned .list — functionally identical, avoids a duplicate-source apt warning"

patterns-established:
  - "VCS hygiene before engine: .gitignore + .gitattributes are the first Unity-facing commit"
  - "Engine pin is re-probed at install time and logged in implementation-notes.md before it is committed anywhere"

requirements-completed: []   # SC-4a and WS-2 are ENABLED (pin value determined + CI image confirmed) but not COMPLETED here — SC-4a lands in plan 01-04 (ProjectVersion.txt), WS-2 in the CI plan

# Metrics
duration: ~9 min (run 1: Task 1 + sudo-block) + ~14 min (run 2: continuation Tasks 2-3, incl. ~7 min editor download)
completed: 2026-07-11
---

# Phase 01 Plan 01: Machine Prep & Repo Protection Summary

**Unity-aware `.gitignore` (with a `*.ulf` credential guard) and a UnityYAMLMerge `.gitattributes` committed before any Unity artifact exists; Unity Hub 3.19.5 and the pinned Unity 6.3 LTS editor 6000.3.19f1 + linux-il2cpp + windows-mono modules installed and verified — the full Phase-1 toolchain is ready.**

> STATUS: COMPLETE — 3 of 3 tasks done. (The Task 2 sudo human-action gate that blocked the first run was **resolved 2026-07-11**: the owner supplied the sudo password, the orchestrator ran the privileged apt install, and this continuation run closed Task 2's acceptance + executed Task 3.)

## Performance

- **Run 1 (2026-07-11T17:05:07Z → 17:14:14Z):** Task 1 complete; Tasks 2-3 blocked at the sudo human-action gate (~9 min).
- **Run 2 continuation (2026-07-11 ~20:34Z → ~20:48Z):** Task 2 acceptance closed + Task 3 executed; ~7 min of that was the multi-GB editor download (exit 0).
- **Tasks:** 3 of 3 complete.
- **Files modified in repo:** 3 (`.gitignore`, `.gitattributes`, `implementation-notes.md`). Machine-global artifacts (Unity Hub + editor) live outside the repo by design.

## Accomplishments
- Committed the canonical Unity `.gitignore` **before** any Unity file exists — the Pitfall-1 "Library/ churn bomb" is prevented; the first Unity commit later cannot drag in thousands of generated files.
- Added the `*.ulf` credential guard so the Unity license file (a secret) can never be committed — threat T-01-01 mitigated at the earliest possible point (the file is not even created until a later plan).
- Wired UnityYAMLMerge (Smart Merge) in `.gitattributes` for `*.unity` / `*.prefab` / `*.asset`, plus line-ending normalization.
- Installed **Unity Hub 3.19.5** via the official Unity apt repo (A1-verified recipe); the Hub CLI answers (`unityhub --headless help` exits 0). Version logged for the Pitfall-9 deprecation tripwire.
- Ran the **Pitfall-7 re-probe** and pinned **Unity 6.3 LTS 6000.3.19f1** (changeset `7689f4515d75`) — confirmed the newest 6000.3.x that endoflife.date lists AND that has all three game-ci docker images (base / linux-il2cpp / windows-mono @ 3.2.2, all HTTP 200). Zero drift from the planning-time pin.
- Installed the pinned editor headlessly with **linux-il2cpp + windows-mono** (`--childModules`); verified the executable binary and both playback engines on disk (9.3 GB footprint).
- Recorded the actual version pins + all probe results in `implementation-notes.md` for the downstream ProjectVersion.txt pin (SC-4a) and CI image selection (WS-2).

## Task Commits

1. **Task 1: Unity .gitignore + .gitattributes before project creation** — `3fae6e3` (chore)
2. **Task 2: Install Unity Hub via apt** — privileged install run by the orchestrator with owner sudo (machine-global, no repo artifact); acceptance **verified** in this continuation; evidence in `5fe193d` (docs).
3. **Task 3: Re-probe 6.3 LTS patch + install editor & build modules** — editor install is machine-global (per-user, no repo artifact); re-probe + install + on-disk verification evidence in `5fe193d` (docs).

**Plan metadata:** this finalized SUMMARY committed separately (see final commit).

## Files Created/Modified
- `.gitignore` — Full canonical github/gitignore Unity list + explicit plain-form churn block + `*.ulf` credential guard + `Assets/InitTestScene*.unity*`. Verified via `git check-ignore`: `Library/ Temp/ Logs/ UserSettings/ Builds/ *.ulf *.csproj *.sln InitTestScene*.unity` IGNORED; `Assets/**.cs`, `**/*.meta`, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`, `TestData/goldens/*`, `Boot.unity` TRACKED.
- `.gitattributes` — `* text=auto` + `merge=unityyamlmerge eol=lf` on the three Unity YAML asset types + LF-text hygiene for `.meta/.mat/.anim/.controller/.cs`.
- `.planning/phases/01-.../implementation-notes.md` — Appended Task 1 details, A1 verification, the original Task 2/3 blocker analysis, AND the continuation entry (Task 2 completion + `.sources` deviation, Task 3 re-probe results + pin decision + on-disk verification).

**Machine-global (outside the repo, by design):**
- Unity Hub 3.19.5 at `/usr/bin/unityhub`; deb822 apt source `/etc/apt/sources.list.d/unityhub.sources`; keyring `/usr/share/keyrings/Unity_Technologies_ApS.gpg`.
- Unity editor `6000.3.19f1` at `/home/outlast/Unity/Hub/Editor/6000.3.19f1/` (binary `Editor/Unity`, IL2CPP + Windows-Mono playback engines).

## Decisions Made
- **Belt-and-suspenders `.gitignore`:** the plan's automated verify greps `^Library/`, but the canonical list only uses the root-anchored bracket form `/[Ll]ibrary/`. Kept the canonical body verbatim (authoritative) AND prepended explicit plain-form lines so both the literal grep and real git behavior pass. Non-breaking; both forms ignore the same paths.
- **Engine pin `6000.3.19f1` / `7689f4515d75`:** the Pitfall-7 re-probe (endoflife `latest`, Unity Release API changeset, three game-ci docker tags all HTTP 200) selected the same patch the plan carried — no drift. STACK.md still shows the older `6000.3.17f1` in places; left UNEDITED per the task (RESEARCH is the live authority; STACK-drift is a later-maintenance item).
- **Kept the deb822 `unityhub.sources`:** the `.deb` postinst shipped its own package-managed `/etc/apt/sources.list.d/unityhub.sources` (same URI/suite/component/signing key) instead of the classic `.list`. Recreating `.list` by hand would duplicate the source and trigger an apt warning, so the package-managed `.sources` was kept (see Deviations).

## Deviations from Plan

### Auto-fixed / documented Issues

**1. [Rule 3 - Blocking, minor] Added explicit plain-form ignore lines to satisfy the literal verify**
- **Found during:** Task 1
- **Issue:** Canonical `Unity.gitignore` uses `/[Ll]ibrary/` (bracket form); the plan's `grep -q '^Library/'` verify needs a line starting literally with `Library/`.
- **Fix:** Prepended an explicit plain-form churn/credential block above the verbatim canonical section.
- **Files modified:** `.gitignore`
- **Verification:** `grep -q '^Library/' && grep -q '\*\.ulf'` → OK; `git check-ignore` confirms correct behavior both directions.
- **Committed in:** `3fae6e3`

**2. [Documented, KEPT — not "fixed"] apt source is deb822 `unityhub.sources`, not the planned `.list`**
- **Found during:** Task 2 (continuation)
- **Issue:** The Task-2 acceptance criterion says `/etc/apt/sources.list.d/unityhub.list` must exist. The `unityhub` .deb's postinst instead installs a package-managed **deb822**-format `/etc/apt/sources.list.d/unityhub.sources` (URIs: `https://hub.unity3d.com/linux/repos/deb`, Suites: stable, Components: main, Signed-By: the Unity keyring) and does not create the `.list`.
- **Resolution:** Kept the `.sources` file. It is functionally identical to the planned one-line `.list` (same URI, suite, component, signing key) and is owned by the package; hand-recreating `.list` would produce a duplicate-source apt warning and drift from the package. The acceptance's *intent* (a Unity-signed apt source referencing `hub.unity3d.com`) is fully satisfied.
- **Files modified:** none in-repo (machine-global apt config).
- **Verification:** `grep -q 'hub.unity3d.com' /etc/apt/sources.list.d/unityhub.sources` → YES; `command -v unityhub` + `unityhub --headless help` exit 0.
- **Documented in:** `implementation-notes.md` continuation entry (commit `5fe193d`).

---

**Total deviations:** 2 (1 minor verify-alignment on Task 1; 1 documented-and-kept environment reality on Task 2). No scope creep. Task 3 executed exactly as planned and the re-probe confirmed the pin with zero drift.
**Impact on plan:** None to correctness. Both deviations preserve the plan's intent.

**Downstream flag (not a deviation of this plan):** game-ci action versions drifted UP since planning — `unity-test-runner` = v4.3.1, `unity-builder` = **v5.0.0** (plan referenced v4.2.0+/v4). The CI plan must re-verify action inputs against builder v5 before pinning. Logged in implementation-notes.

## Authentication / Human-Action Gates

- **Task 2 sudo gate (RESOLVED):** the first run correctly stopped at a human-action gate — machine-global `apt install unityhub` needs root and this box has no passwordless path. The owner supplied the sudo password and the orchestrator ran the privileged install on 2026-07-11 ~23:30. This continuation run (no sudo available to the agent) verified the result and completed the per-user editor install, which needs no root. This was an anticipated interactive step (plan `user_setup` frontmatter + CONTEXT.md), handled as normal flow — not a defect.

## Issues Encountered

- **None outstanding.** The only blocker (the Task 2 sudo gate) is resolved and documented above. The editor install ran per-user with no root and completed cleanly (exit 0).

## User Setup Required

- **None outstanding for this plan.** The interactive Unity ID signup + Personal license `.ulf` activation is a separate owner checkpoint scheduled in a later plan (the CI license gate) — not required by this plan.

## Next Phase Readiness
- **Ready:** the repo is protected (any later plan may safely run `-createProject` / add `Assets/` without a churn bomb, and the `.ulf` can never leak) AND the Unity toolchain is installed — downstream plans that need the editor (project creation, batchmode tests, Win/Linux exports) can now run.
- **Hand-offs recorded for downstream plans:**
  - Plan 01-04 (engine pin): commit `ProjectVersion.txt` → `m_EditorVersion: 6000.3.19f1` (changeset `7689f4515d75`).
  - CI plan (WS-2): game-ci docker image `unityci/editor:ubuntu-6000.3.19f1-<module>-3.2.2` exists for base/linux-il2cpp/windows-mono; re-verify inputs against `unity-builder@v5.0.0` (major bump) before pinning.
  - A later editor-config/project-creation plan must register the `[merge "unityyamlmerge"]` git-config stanza (pointing at the now-installed editor's UnityYAMLMerge binary) so `.gitattributes` actually routes scene/prefab merges through Smart Merge.

## Self-Check: PASSED

- Files verified present: `.gitignore`, `.gitattributes`, `01-01-SUMMARY.md`, `implementation-notes.md`.
- Commits verified in `git log`: `3fae6e3` (Task 1), `0e0410d` (original SUMMARY + notes), `5fe193d` (continuation Tasks 2-3 evidence + notes).
- Machine-global verified: `unityhub --headless editors --installed` → `6000.3.19f1` (EDITOR_OK); editor binary executable on disk; `linux-il2cpp` + `windows-mono` modules `selected=true` with playback engines present.
- Working tree clean after commits; no Unity churn leaked into the repo (Pitfall 1 held — the 9.3 GB editor lives under `~/Unity`, outside the repo).
- All 3 tasks complete; the sudo human-action gate is resolved, not bypassed.

---
*Phase: 01-foundation-architecture-seams-engine-pin-ci-backbone*
*Completed: 2026-07-11*
