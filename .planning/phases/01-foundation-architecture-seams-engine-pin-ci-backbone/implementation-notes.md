# Phase 1 — implementation notes

> Executors append here as they work: deviations (what + why), surprises, landmines, tuning changes. An undocumented deviation is a verification failure (PROCESS.md). If a plan ships with zero deviations, say so explicitly.

## 2026-07-11 — planning stage (orchestrator)

- Fable review corrections to the Opus draft: (1) AuthorityIds relocated BZ.Net → BZ.Commands — the Net placement violated the asmdef graph (Sim references only Commands) and would not compile; (2) waves re-serialized 01-07→6, 01-08→7 — two Unity batchmode runs cannot share one project (single editor-instance lock).
- Plan-checker verdict: VERIFICATION PASSED, 0 blockers, 7 warnings — all 7 applied same-day (SC-4 reconciliation note in 01-08; 01-05 stale prose; 01-07 PlayMode automated gate; RESEARCH open-questions resolution map; VALIDATION.md map populated + frontmatter finalized; this file seeded; scope-sanity = monitor-only).
- ACCEPTED HOUSE STYLE (checker W4): plans open with a one-paragraph "Phase Goal (Walking Skeleton)" before "Decisions Most Likely to Change". Substance of the PROCESS.md rule (volatile decisions surface before objective/tasks) is preserved; recorded here so no future reviewer re-flags it.

## 2026-07-11 — Plan 01-02 execution (executor-enablement docs)

- **No deviations from plan.** Both docs written and CLAUDE.md linked exactly as the plan's tasks specified. Two-file split kept (the plan's default cheap-to-reverse shape).
- Wrote `docs/agent/CSHARP-STYLE.md` (67 lines) and `docs/agent/UNITY-PATTERNS.md` (74 lines); both well over the 40-line floor.
- CLAUDE.md reference added as boot-order item 7 in the hand-maintained "Read This First" section (line ~275, below `GSD:profile-end` at line 256) — NOT inside any `GSD:*-start/end` block, so `generate-claude-md` will not clobber it.
- Forbidden-in-Sim table and the Plan 06 `ArchitectureTests` source-scan are cross-referenced BOTH ways (mitigation for threat T-02-01, list-drift): the doc names the test as enforcement of record; the test's `banned[]` array must mirror the doc's table.
- Agent-name hygiene (threat T-02-02): both shipped docs scanned clean for AI agent/model proper names; docs refer only to "AI executor agents" generically.
- **REQUIREMENTS.md not touched:** plan frontmatter `requirements: [SC-4b]` is a *phase success criterion* (lives in ROADMAP.md / VALIDATION.md), not a REQUIREMENTS.md feature ID (those are TANK-/CBT-/ECON-/…). Nothing to mark; `requirements mark-complete` would be a no-op. STATE.md and ROADMAP.md left to the orchestrator (worktree mode).
- Commits (worktree branch): `7e15882` (Task 1 CSHARP-STYLE.md), `65ed1e8` (Task 2 UNITY-PATTERNS.md + CLAUDE.md). Committed via `gsd-sdk query commit` per project law.
## 2026-07-11 — Plan 01-01 execution (executor)

**Task 1 — .gitignore + .gitattributes (commit `3fae6e3`)**
- Base = canonical `github/gitignore` `Unity.gitignore` fetched live from `raw.githubusercontent.com/github/gitignore/main/Unity.gitignore` (106 lines, 2026-07-11) and included verbatim in a clearly-labelled section.
- DEVIATION (belt-and-suspenders, not a behavior change): the plan's automated verify greps `^Library/`, but the canonical list expresses churn dirs as root-anchored, case-insensitive bracket patterns (`/[Ll]ibrary/`). Added an explicit plain-form block (`Library/ Temp/ Obj/ Build/ Builds/ Logs/ UserSettings/ MemoryCaptures/`) ABOVE the canonical section so both the literal grep and real git behavior are satisfied. The bracket forms remain as the authoritative canonical copy.
- Added `*.ulf` credential guard (threat T-01-01 — the Unity license is a secret, lives only in the `UNITY_LICENSE` Actions secret) and an explicit `Assets/InitTestScene*.unity*` (RESEARCH Pitfall 1). Canonical already carried `/[Aa]ssets/[Ii]nit[Tt]est[Ss]cene*.unity*`; the plain form is additive per the task.
- Did NOT wholesale-ignore `Assets/ Packages/ ProjectSettings/ *.meta TestData/` — verified by `git check-ignore` that `.cs`, `.asmdef.meta`, `manifest.json`, `ProjectVersion.txt`, `Boot.unity`, `Boot.unity.meta`, and `TestData/goldens/*` are all TRACKED while `Library/ Temp/ Logs/ UserSettings/ Builds/ *.ulf *.csproj *.sln` and `InitTestScene*.unity` are IGNORED.
- `.gitattributes`: `* text=auto` + `merge=unityyamlmerge eol=lf` on `*.unity` / `*.prefab` / `*.asset` (RESEARCH "Don't Hand-Roll — scene/prefab merges"), plus LF-text hygiene for other Unity YAML + `.cs`. LANDMINE noted in-file: the `unityyamlmerge` driver must still be registered in git config (pointing at the editor's UnityYAMLMerge binary) once the pinned editor is installed — `.gitattributes` only declares which paths use the driver; a later plan (project-creation/editor-config) must add the `[merge "unityyamlmerge"]` git-config stanza for merges to actually route through Smart Merge.

**Task 2 — Unity Hub apt install: BLOCKED at human-action gate (sudo password)**
- A1 VERIFIED against `https://docs.unity.com/en-us/hub/install-hub-linux`: key URL `hub.unity3d.com/linux/keys/public`, repo URL `hub.unity3d.com/linux/repos/deb`, components `stable main`, package name `unityhub` — all match the RESEARCH "Installation" locked sequence. No correction needed to the planned commands.
- The Unity signing key fetches + dearmors cleanly (2265 bytes) with NO sudo — key URL is live and valid.
- BLOCKER: every remaining step (`tee` keyring to `/usr/share/keyrings/`, write `/etc/apt/sources.list.d/unityhub.list`, `apt-get update`, `apt-get install unityhub`) requires root. Confirmed three independent ways that there is **no passwordless path** on this machine (user `outlast`, uid 1000):
  1. `sudo -n true` → `sudo: a password is required` (also with the tool sandbox disabled).
  2. `sudo -n -l` → policy is `(ALL : ALL) ALL` **with password**; the only `NOPASSWD` entries are 4 Linux-Mint driver/cache helpers (`mintdrivers-remove-live-media`, `mintdrivers-load-broadcom-modules`, `mint-refresh-cache`, `dpkg_lock_check.sh`) — none can install packages.
  3. Bounded real install script (`sudo -n`, stdin `/dev/null`, `timeout 120`) failed at the first privileged step with `sudo: a password is required`.
- `/etc/apt/sources.list.d/` and `/usr/share/keyrings/` are not writable without root; AppImage would sidestep sudo but would FAIL this task's acceptance criterion ("apt source file `/etc/apt/sources.list.d/unityhub.list` exists"), so it is not a valid substitute.
- This is an anticipated interactive step: the plan frontmatter `user_setup` already flags "sudo apt install unityhub — requires sudo password if not cached", and CONTEXT.md schedules owner toolchain actions. `autonomous: true` = no design decisions needed; it does not grant the ability to bypass OS authentication. Correct handling per executor law = human-action checkpoint, not a Rule 1-3 auto-fix.

**Task 3 — editor + build modules: BLOCKED (transitive)**
- Cannot run `unityhub --headless install --version <patch> --changeset <changeset> --module linux-il2cpp --module windows-mono --childModules` because Unity Hub is not installed (Task 2 blocked). The install-time re-probe (Pitfall 7: endoflife.date `latest`, Docker Hub tag existence, game-ci action `tag_name`s) and the resulting patch/changeset pins are therefore also deferred until Task 2 completes.

**Resume path for the owner (one-time, ~2 min + download time):** run the documented apt sequence with the sudo password, then re-run this plan (Tasks 2-3). Exact commands are in 01-01-SUMMARY.md → "Owner Action Required".

## 2026-07-11 — Plan 01-01 CONTINUATION (executor — Tasks 2 & 3 unblocked)

**Context:** the sudo human-action gate from the first run was cleared. The owner supplied the sudo password and the orchestrator ran the privileged apt install of Unity Hub on 2026-07-11 ~23:30 local. This continuation run had NO sudo available to the agent; it closed Task 2's acceptance and executed Task 3 (the editor install is per-user and needed no root).

**Task 2 — Unity Hub apt install: COMPLETE (verified)**
- `command -v unityhub` → `/usr/bin/unityhub`; `unityhub --headless help` exits 0 (HUB_OK). Both acceptance checks pass.
- Installed Hub version (dpkg): **3.19.5**. NOTE for the Pitfall-9 tripwire: 3.19.5 is *past* the 3.18.0 point where Unity deprecated the Hub CLI `--headless install` in favour of the new "Unity CLI" — but the command is still present (listed in `--headless help`) and worked for Task 3 on this version. When it eventually disappears, the successor is `unity-cli` (no project change; see plan "Decisions Most Likely to Change").
- Keyring present: `/usr/share/keyrings/Unity_Technologies_ApS.gpg` (2265 bytes, root).
- **DEVIATION (documented, KEPT — not "fixed"):** the plan's Task-2 acceptance says the apt source must be `/etc/apt/sources.list.d/unityhub.list`. Reality: the `unityhub` .deb's postinst installs its OWN package-managed source in **deb822 format** at `/etc/apt/sources.list.d/unityhub.sources` (147 bytes, root) and does NOT create the classic one-line `.list`. Verified contents:
  ```
  Types: deb
  URIs: https://hub.unity3d.com/linux/repos/deb
  Suites: stable
  Components: main
  Signed-By: /usr/share/keyrings/Unity_Technologies_ApS.gpg
  ```
  This is functionally identical to the planned `deb [signed-by=...] https://hub.unity3d.com/linux/repos/deb stable main` line (same URI, suite, component, same signing key) — just the modern deb822 form the package ships. It is package-managed (owned by the `unityhub` package), so hand-recreating the `.list` would create a duplicate-source apt warning and drift from the package. **Kept the `.sources` file; did not recreate `.list`.** The acceptance's *intent* ("apt source exists and references hub.unity3d.com, signed by the Unity key") is fully satisfied.

**Task 3 — re-probe 6.3 LTS patch + install editor & build modules: COMPLETE (verified)**
- Pitfall-7 re-probe (run at continuation time, 2026-07-11):
  1. endoflife.date `api/unity.json` → cycle **6000.3**: `latest = 6000.3.19f1`, `lts = true`, `eol = 2027-12-04`, cycle releaseDate 2025-12-04. Confirms LTS + support window; no change vs planning-time.
  2. Authoritative changeset via Unity Release API (`services.api.unity.com/unity/editor/release/v1/releases?version=6000.3.19f1`): **changeset `7689f4515d75`**, stream LTS, patch releaseDate 2026-07-01. Matches the plan's Standard-Stack changeset exactly. (The Hub's own `editors --releases` list surfaces `6000.3.19f1` but does not expose the changeset, hence the Unity API cross-check.)
  3. game-ci Docker Hub images (`unityci/editor`) for the chosen patch — all three required tags return **HTTP 200**:
     - `ubuntu-6000.3.19f1-base-3.2.2` → 200
     - `ubuntu-6000.3.19f1-linux-il2cpp-3.2.2` → 200
     - `ubuntu-6000.3.19f1-windows-mono-3.2.2` → 200
     (image version 3.2.2 is the newest published; `-3` and `-3.2` rolling tags also exist — no image-version drift from the plan's `3.2.2`.)
  4. game-ci action `tag_name`s (informational — pins land in the CI plan, NOT here): `unity-test-runner` = **v4.3.1**, `unity-builder` = **v5.0.0**. ⚠ DRIFT for the CI-plan author: RESEARCH/STACK reference `unity-test-runner@v4.2.0+` and `unity-builder@v4`; builder is now a **major v5**. The CI plan MUST re-verify action inputs against v5 (a major bump can change inputs) before pinning.
- **PIN DECISION: `6000.3.19f1` / changeset `7689f4515d75`.** This is the newest 6000.3.x that endoflife lists AND has all three game-ci docker images — it satisfies both probes. Zero drift from the planning-time pin (RESEARCH already superseded STACK.md's `6000.3.17f1` with `.19`; this run confirms `.19` is still current). **STACK.md still says `6000.3.17f1` in several rows — left UNEDITED per the task (STACK-drift is a later-maintenance item; RESEARCH is the live authority).** The `ProjectVersion.txt` pin (`m_EditorVersion: 6000.3.19f1`) belongs to plan 01-04, not this plan.
- Install command (per-user, no root): `unityhub --headless install --version 6000.3.19f1 --changeset 7689f4515d75 --module linux-il2cpp --module windows-mono --childModules`. Hub install-path was already `/home/outlast/Unity/Hub/Editor` (user-writable) — no `install-path -s` needed. Ran ~7 min (20:36:38Z→20:43:45Z), exit 0, "All Tasks Completed Successfully."
- Verification on disk:
  - `unityhub --headless editors --installed` → `6000.3.19f1 installed at /home/outlast/Unity/Hub/Editor/6000.3.19f1/Editor/Unity` (EDITOR_OK).
  - Editor binary `…/6000.3.19f1/Editor/Unity` = executable ELF x86-64, ~100 MB, mode `-rwxr-xr-x`.
  - `modules.json`: `linux-il2cpp` selected=true, `windows-mono` selected=true (`linux-server` / `windows-il2cpp` NOT selected, as intended).
  - Playback engines on disk: `LinuxStandaloneSupport/` (with `Variations/…il2cpp` + `Bee/Unity.IL2CPP.Bee.BuildLogic.Linux.dll` — IL2CPP toolchain present) and `WindowsStandaloneSupport/` (Windows Mono).
  - Total editor install footprint: **9.3 GB** (176 GB free on `/home` beforehand — ample).

**Requirements marking:** plan frontmatter `requirements: [SC-4a, WS-2]` are *phase success criteria* (ROADMAP / VALIDATION), not REQUIREMENTS.md feature IDs (TANK-/CBT-/ECON-/…) — same reasoning the 01-02 entry recorded. This run *enables* both (SC-4a's engine-pin value is now determined + logged; WS-2's CI image is confirmed to exist) but neither is *completed* here: SC-4a's actual `ProjectVersion.txt` pin lands in plan 01-04, and WS-2's CI wiring lands in the CI plan. Nothing to `requirements mark-complete`. STATE.md / ROADMAP.md left to the orchestrator per the continuation directive.

**Deviations summary for this continuation:** ONE documented deviation (Task 2: package-managed `unityhub.sources` deb822 file instead of the planned `.list` — kept, functionally equivalent). Task 3 executed exactly as planned; the re-probe confirmed the planning-time pin with zero drift. The game-ci action version drift (builder v5) is flagged above for the downstream CI plan — it is not a deviation of *this* plan.

## 2026-07-11 — Plan 01-03 execution (owner-gated setup — PARTIAL, stopped at owner checkpoint)

**Run type:** sequential executor on `master` (no worktree). Objective: do every non-interactive step, then stop at the genuine owner gates. This plan is `autonomous: false`.

**Non-interactive work COMPLETED this run:**

- **Private repo created + existing history pushed (Task 2, part 1 of 2).**
  - `gh repo create outlast85/bz-successor --private` → repo live; verified `visibility=PRIVATE`, `isPrivate=true`, url https://github.com/outlast85/bz-successor.
  - All 12 local commits pushed; `master` tracks `origin/master`; local HEAD `93f633e` == `origin/master`. `git status` clean/up-to-date.
  - **DEVIATION (documented, KEPT — reversible): remote is HTTPS, not SSH.** The context note preferred "SSH per owner convention," but the ONLY SSH key on this box (`~/.ssh/id_ed25519`, the sole key in the agent, no `~/.ssh/config`) is a **Dobidy-scoped deploy key** — `ssh -T git@github.com` greets *"Hi outlast85/Dobidy!"*, i.e. it authenticates only for the Dobidy repo and **cannot** push to a brand-new `bz-successor`. No account-level SSH key is present. The working non-interactive path is HTTPS via gh's git credential helper (`credential.https://github.com.helper = !/usr/bin/gh auth git-credential`) with the `repo`-scoped token; gh's own global `git_protocol` is already `https`. Remote set to `https://github.com/outlast85/bz-successor.git`. **Fully reversible:** if the owner wants the SSH convention, add an account-level SSH key to GitHub, then `git remote set-url origin git@github.com:outlast85/bz-successor.git`. Flagged to the owner in the checkpoint.
  - Secrets hygiene at this point: `git ls-files | grep -i '\.ulf$'` → empty (no license file tracked); `*.ulf` guard confirmed at `.gitignore:14` (`git check-ignore -v Unity_lic.ulf` → matched). No secret string in the tree.

- **GitHub plan probe for Task 3 (Assumptions A4).** `gh api user --jq .plan.name` returned EMPTY — the authenticated token's scopes are `gist, read:org, repo` (no `user`/`read:user`), so the `plan` field is not exposed. **Plan name is UNKNOWN via API.** This matters only for Task-3 Option A (private-repo rulesets need GitHub Pro ~$4/mo). Option B (recommended, $0) is plan-agnostic. If the owner picks A he must confirm/enable Pro himself (github.com → Settings → Billing).

**REMAINING — genuinely owner-gated (this run STOPPED here; checkpoint returned):**

- **Task 1 (blocking-human): Unity Personal license activation → the `.ulf`.** NOT done. Verified absent: `~/.local/share/unity3d/` does not exist; `Unity_lic.ulf` does not exist. Only an interactive Unity Hub sign-in can produce it (RESEARCH State-of-the-Art: the old `.alf` flow is dead; Pitfall 2: a license can appear in the Hub without the `.ulf` being written — so post-activation the continuation re-verifies `test -s …Unity_lic.ulf` && `wc -c ≥ ~1000`). Also need the owner's Unity ID email for `UNITY_EMAIL`.
- **Task 2, part 2 of 2 (the three secrets):** blocked on Task 1. Plan of record once unblocked: `gh secret set UNITY_LICENSE < ~/.local/share/unity3d/Unity/Unity_lic.ulf` (stdin, never argv/copy-paste — T-03-01); `UNITY_EMAIL` from the owner's email (via stdin, avoid argv); `UNITY_PASSWORD` — set by the OWNER directly in the GitHub UI (Settings → Secrets and variables → Actions) to keep the password out of the chat transcript and off this machine (or via stdin if the owner is at a terminal). Then `gh secret list` must show all three.
- **Task 3 (blocking, decision): merge gate A vs B.** NOT decided — awaiting the owner. Recommended B (process stop-the-line law, $0, honest for solo, matches `branching_strategy: none` in config.json → work lands straight on `master`, so there is usually no PR for GitHub to block). The formal recorded decision note (exact choice + date + plan-name result) will be written by the continuation run once the owner chooses; deliberately deferred here so the Task-3 verify stays honestly un-satisfied until the choice is real.

**Deviations summary for this run:** ONE documented, kept, reversible (HTTPS remote instead of SSH — forced by the Dobidy-only deploy key). No code changes. Repo + push are exactly the plan's endorsed "push now" step; the secrets, license, and merge-gate choice are correctly left to the owner.

## 2026-07-12 — Plan 01-03 CLOSURE (orchestrator, owner present)

- **Task 1 COMPLETE.** Owner activated the free Personal license in Unity Hub using his existing Unity ID (no new signup needed). Verified per the Pitfall-2 protocol: `~/.local/share/unity3d/Unity/Unity_lic.ulf` exists, **2,425 bytes** (`test -s` ✓, size floor ✓). Hub shows Personal license, activation date 2026-07-11.
- **Task 2 part 2 COMPLETE — all three CI secrets set on `outlast85/bz-successor` and verified via `gh secret list`:**
  - `gh secret set UNITY_LICENSE -R outlast85/bz-successor < ~/.local/share/unity3d/Unity/Unity_lic.ulf` (stdin redirect per T-03-01 — never argv/copy-paste)
  - `printf '<unity-id-email>' | gh secret set UNITY_EMAIL -R outlast85/bz-successor` (owner Unity ID email = g2a4l1@gmail.com)
  - `UNITY_PASSWORD` set via stdin pipe — owner chose to provide it in-session (offered the GitHub-UI path first). Value NOT recorded anywhere in the repo.
  - ⚠ **UNITY_PASSWORD is UNVERIFIED:** immediately after setting it, the owner flagged he may have signed into Unity via **Google SSO**, in which case the account may have no Unity password (or a different one) — and game-ci license activation requires real email+password credentials (Google-SSO accounts must set a Unity password at id.unity.com → Security first). **01-08 MUST re-verify this secret before its first CI run**; recipe: owner confirms email+password login works at id.unity.com (not the Google button), sets/resets a password if needed, then `gh secret set UNITY_PASSWORD -R outlast85/bz-successor` (interactive hidden prompt). Rotation post-Phase-1 recommended regardless (it transited the session).
  - **Re-activation recipe (Pitfall 2 — stale `.ulf`):** re-sign-in in Hub → license re-appears → re-run the `UNITY_LICENSE` command above. One copy-paste.
- **Task 3 DECIDED: merge-gate = Option B** (process stop-the-line law, $0). Owner chose **B** explicitly on 2026-07-12 after being offered A (~$4/mo GitHub Pro rulesets; B recommended). **The recorded law: red tests/CI = no new work starts until green.** Plan-agnostic (GitHub plan unknown via API — token lacks `user` scope; irrelevant under B). Reversible to A later: enable Pro + one ruleset, no code change. Also recorded in CLAUDE.md → Locked Decisions so every future session enforces it.

## 2026-07-12 — Plan 01-04 execution (project creation + asmdef seams)

**Run type:** sequential executor on `master` (no worktree). Both tasks executed and committed atomically via `gsd-sdk query commit` (no `--no-verify`). STATE.md/ROADMAP.md left to the orchestrator; nothing pushed.

**Task 1 — empty URP project + engine pin + Force Text (commit `074d5c9`)**
- **Pitfall 8 / Open Q3 RESOLVED — DIRECT path works.** `Unity -batchmode -nographics -quit -createProject <repo-root>` into the NON-empty root (holding `.git/ .planning/ CLAUDE.md docs/`) exited **0** and created `Assets/ Packages/ ProjectSettings/` cleanly. **No create-and-move fallback needed.** Unity only imports `Assets/`, so the stray root files were inert exactly as assumed.
- **Engine pin auto-written by the editor:** `ProjectVersion.txt` = `m_EditorVersion: 6000.3.19f1` + `m_EditorVersionWithRevision: 6000.3.19f1 (7689f4515d75)`. Matches the Plan 01 pin exactly — zero drift. SC-4a satisfied.
- **URP recommended version = `17.3.0`** (read from the editor's own `Editor/Data/Resources/PackageManager/Editor/manifest.json`). Added to `Packages/manifest.json` via a **direct manifest edit** (the objective's literal "add URP through Packages/manifest.json") — no template, no bloat. On the next editor launch Unity resolved URP + transitive deps and wrote `packages-lock.json` (URP `17.3.0`, depth 0). Unity also auto-added `com.unity.sdk.linux-x86_64` + `com.unity.toolchain.linux-x86_64-linux` to the manifest during resolve (IL2CPP/Linux toolchain, because the linux-il2cpp module is installed) — expected, KEPT.
- **URP-API assumption A6 — VERIFIED, no fallback.** `UniversalRenderPipelineAsset.Create(ScriptableRendererData)` exists in URP 17.3.0 (`Runtime/Data/UniversalRenderPipelineAsset.cs:715`) and worked from `UrpSetup.CreateUrpAssets` (exit 0, log: "URP configured … qualityLevels=6"). `UniversalRendererData` is a Runtime type created via `ScriptableObject.CreateInstance`.
- **Pitfall 6 satisfied:** pipeline assigned to `GraphicsSettings.defaultRenderPipeline` (`GraphicsSettings.asset` `m_CustomRenderPipeline` → URP-Asset GUID) AND to **all 6 quality levels** (Very Low/Low/Medium/High/Very High/Ultra — verified 6 URP-Asset GUID refs in `QualitySettings.asset`).
- **Pitfall 12 — Force Text + Visible Meta Files were ALREADY correct (verified, not assumed):** `EditorSettings.asset` `m_SerializationMode: 2`; **in Unity 6 the meta-files mode moved OUT of EditorSettings into `VersionControlSettings.asset` `m_Mode: Visible Meta Files`** (worth knowing for the future CI grep — don't grep EditorSettings for it). No in-file fix needed.
- **Batchmode license noise (non-fatal, documented so it is not mistaken for failure):** every headless run logs `[Licensing::Client] Error: HandshakeResponse reported an error … Access token is unavailable`. Despite it, every run exited 0 and did its work — the Personal `.ulf` activates fine; the handshake error is about the licensing-daemon channel, not the license.
- URP auto-created `Assets/DefaultVolumeProfile.asset` + `Assets/UniversalRenderPipelineGlobalSettings.asset` (via `RenderPipelineGlobalSettingsUtils.TryEnsure`) — legitimate URP infrastructure, committed with their `.meta`.

**Task 2 — asmdef seams + SC-2a sabotage (commit `3c4e4aa`; meta fix `f2a61ba`)**
- Created **7 asmdef files** (5 production + 2 test). The plan's "six asmdefs" counts the EditMode/PlayMode test pair as one item.
- **DEVIATION (Rule 3 — blocking compile; plan gap):** `BZ.Editor.asmdef` needed **`Unity.RenderPipelines.Universal.Runtime`** added to its `references`. Root cause: in Task 1 `UrpSetup.cs` compiled under the PREDEFINED `Assembly-CSharp-Editor`, which auto-references every `autoReferenced:true` package assembly (URP included) — so it built. Moving it under the CUSTOM `BZ.Editor.asmdef` broke that: **a custom asmdef does NOT inherit package auto-references; it must name package asmdefs explicitly.** First compile was RED with `UrpSetup.cs(4,29): error CS0234: … 'Universal' does not exist in 'UnityEngine.Rendering'`. Verified `UniversalRenderPipelineAsset.Create` lives in the Runtime assembly, added that one name ref → GREEN. The seam graph is UNCHANGED (BZ.Editor→View,Sim,Commands per UNITY-PATTERNS.md); the URP ref is an editor-tooling package dependency, not a seam edge. UNITY-PATTERNS.md needs no edit.
- **Empty placeholder asmdefs are benign:** `BZ.Commands / BZ.Net / BZ.View / BZ.Sim.Tests / BZ.PlayTests` have no scripts yet (they arrive in Plans 05-07) → only informational "Assembly … will not be compiled, because it has no scripts" notices, **no reference errors**. `BZ.Sim` references empty `BZ.Commands` with no error. Only `BZ.Sim` (marker) and `BZ.Editor` (UrpSetup) produce DLLs this plan.
- **test-framework resolved = `1.4.6`** (STACK.md said 1.7.x). It is what THIS editor bundles/resolves; stable, **not** 2.0-experimental (A10 intent satisfied). `UnityEngine.TestRunner` / `UnityEditor.TestRunner` / `nunit.framework.dll` all resolve.
- **A11:** used the RESEARCH Pattern-1 UTF asmdef shape (`overrideReferences:true` + `precompiledReferences:["nunit.framework.dll"]` + `defineConstraints:["UNITY_INCLUDE_TESTS"]`) directly rather than generating via the editor menu (not batchmode-friendly); confirmed correct by a clean compile with the test asmdefs present.
- **SABOTAGE CHECK (SC-2a) — break → red → revert → green, all headless, all recorded:**
  1. GREEN baseline: exit **0**, `BZ.Sim.dll` + `BZ.Editor.dll` built, no `error CS`.
  2. RED: added `using UnityEngine;` to `_SimAssemblyMarker.cs` → exit **1** "Aborting batchmode … Scripts have compiler errors"; `Assets/Scripts/Sim/_SimAssemblyMarker.cs(1,7): error CS0246: The type or namespace name 'UnityEngine' could not be found`.
  3. GREEN (revert): removed the using → exit **0**, no `error CS`.
  **SC-2a is PROVEN, not asserted** — `noEngineReferences:true` makes the deterministic core literally unable to see the engine.
- **Atomic-pair fix (`f2a61ba`):** `Assets/Tests.meta` (the Tests FOLDER's own GUID) was orphaned because Task 2 staging was directory-scoped (`Assets/Scripts Assets/Tests`) and the folder-meta for `Tests` sits in `Assets/`, not inside `Assets/Tests/`. Committed it to close the pair. Post-fix audit: **0 missing `.meta`, 0 orphan `.meta`, no stray Assembly-CSharp scripts.** (Lesson for future Unity commits: a new top-level `Assets/<Folder>/` needs BOTH `Assets/<Folder>/…` AND the sibling `Assets/<Folder>.meta` staged.)

**Deviations summary for this plan:** (1) URP added by direct manifest edit rather than `Client.Add` — same end state, the objective's literal wording, cleaner one-launch flow. (2) Rule-3 fix: `BZ.Editor` references the URP Runtime assembly (custom asmdefs don't inherit package auto-references) — the one genuine plan gap. (3) Atomic-pair follow-up commit for `Assets/Tests.meta`. No architectural changes; the seam graph and engine pin are exactly as planned.

**Requirements marking:** frontmatter `requirements: [SC-4a, SC-2a]` are *phase success criteria* (ROADMAP/VALIDATION), not REQUIREMENTS.md feature IDs (TANK-/CBT-/ECON-/…) — same reasoning as the 01-01/01-02/01-03 entries. Nothing to `requirements mark-complete`.
