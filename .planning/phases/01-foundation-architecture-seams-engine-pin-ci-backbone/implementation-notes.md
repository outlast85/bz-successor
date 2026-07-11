# Phase 1 — implementation notes

> Executors append here as they work: deviations (what + why), surprises, landmines, tuning changes. An undocumented deviation is a verification failure (PROCESS.md). If a plan ships with zero deviations, say so explicitly.

## 2026-07-11 — planning stage (orchestrator)

- Fable review corrections to the Opus draft: (1) AuthorityIds relocated BZ.Net → BZ.Commands — the Net placement violated the asmdef graph (Sim references only Commands) and would not compile; (2) waves re-serialized 01-07→6, 01-08→7 — two Unity batchmode runs cannot share one project (single editor-instance lock).
- Plan-checker verdict: VERIFICATION PASSED, 0 blockers, 7 warnings — all 7 applied same-day (SC-4 reconciliation note in 01-08; 01-05 stale prose; 01-07 PlayMode automated gate; RESEARCH open-questions resolution map; VALIDATION.md map populated + frontmatter finalized; this file seeded; scope-sanity = monitor-only).
- ACCEPTED HOUSE STYLE (checker W4): plans open with a one-paragraph "Phase Goal (Walking Skeleton)" before "Decisions Most Likely to Change". Substance of the PROCESS.md rule (volatile decisions surface before objective/tasks) is preserved; recorded here so no future reviewer re-flags it.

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
