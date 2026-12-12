# docs/programs/02-unity-greybox-slice/P0_EXECUTION.md

# P0 — Prerequisite and program entry (execution)

Phase **P0** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P0 only.**

**Goal:** `apps/game-unity/` is a real Unity 6000.3.x project, and Program 02 is registered for review.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P0

- Branch `feat/02-unity-greybox-slice`, cut from `main` at `8792a463` (Program 01 merged). One program = one PR (D-006).
- Unity 6000.3.x LTS; the patch is whatever `ProjectVersion.txt` records (D-022). The installed editor is `6000.3.30f1` (arm64, Web Build Support) at `/Applications/Unity/Hub/Editor/`.
- In every shell of this program, set the editor path from the pinned version:

  ```bash
  U=apps/game-unity
  UNITY="/Applications/Unity/Hub/Editor/$(sed -n 's/^m_EditorVersion: //p' $U/ProjectSettings/ProjectVersion.txt)/Unity.app/Contents/MacOS/Unity"
  ```

  Before `ProjectVersion.txt` exists (P0.1 and P0.2 only), use `UNITY=/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity`.
- Batch runs fail while the Editor GUI holds the project open. Close the Editor before every batch command.
- Batch logs go to `apps/game-unity/Logs/` (git-ignored), never to a tracked path.
- The project is created **in place** over the existing `Assets/_Game/` scaffold. Do not use a template. Do not copy samples. Do not hand-write any Unity file (`ProjectSettings/*.asset`, `.meta`, scenes).
- Stage with explicit paths only. Never `git add -A` or `git add .`.
- Paths in tracked files are repo-relative or `/Applications/...`; never a home-directory path (D-015). No Cyrillic (D-017).
- `rule_packs: []` for `apps/game-unity/**` and `docs/**`. Do not run Bugbot in P0.

**Blocked rule (steering Handoff):** if any P0.1 line fails (no editor, no WebGL module, or no active license), or P0.2 still fails on licensing (`No valid Unity Editor license found` or similar in the log), stop before any further batch run. Delete anything a failed batch open generated under `apps/game-unity/` (`git status --short --untracked-files=all apps/game-unity`, then remove only untracked paths). Leave the P0.0 changes in place. Write one README Notes line naming what is needed from the product owner: "sign in and activate a Personal license (Unity Hub, or `~/.unity/bin/unity auth login` then `unity license activate`)". Commit exactly `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`, and `docs/programs/02-unity-greybox-slice/README.md` with message `feat(02-unity-greybox-slice): P0.0 review context (blocked on Unity)`, and end the LOOP. Do not stub Unity files to get past it.

**On resume after a block:** re-run the P0.0 Deliverable (expect green with no edit), then start at P0.1. The ship-gate commit then carries only P0.1–P0.3 files and keeps the message `… P0 Unity project and program entry`.

## Out of scope for P0

- URP, Input System, Test Framework, package cleanup, player settings → **P1**
- Any `.cs` file, scene, or asset → **P1** onward
- `.agent/manifest.json` (Q13 is asked in **P2**)

## P0.0 — Program PR review context

**What:** Replace `programs[]` in `.revy/review-context.json` with one Program 02 entry, then copy the file onto `.agent/review-context.json`. Keep `rule_packs_catalog`. Point `.cursor/BUGBOT.md` at Program 02: active program, scope, and links to the README execution table, findings, steering, and general plan. Do not ask which packs.

**Files:** `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`

```json
{
  "active_program": "02-unity-greybox-slice",
  "programs": [
    {
      "id": "02-unity-greybox-slice",
      "scope": [
        "apps/game-unity/**",
        "docs/programs/02-unity-greybox-slice/**",
        "docs/game-design/greybox-slice.md",
        ".agent/**",
        ".revy/**",
        ".cursor/BUGBOT.md"
      ],
      "rule_packs": [],
      "paths": [
        { "path": "docs/programs/02-unity-greybox-slice/README.md", "description": "execution" },
        { "path": "docs/programs/02-unity-greybox-slice/findings.md", "description": "findings" },
        { "path": "docs/programs/02-unity-greybox-slice/general-plan.md", "description": "general plan" },
        { "path": "docs/programs/02-unity-greybox-slice/steering.md", "description": "steering" }
      ]
    }
  ],
  "rule_packs_catalog": {
    "platform": ".revy/rules/platform.md",
    "backend": ".revy/rules/backend.md",
    "frontend": ".revy/rules/frontend.md"
  }
}
```

**Deliverable:** every line exits 0.

```bash
python3 -m json.tool .revy/review-context.json >/dev/null
diff -q .revy/review-context.json .agent/review-context.json
python3 -c 'import json; p=json.load(open(".revy/review-context.json")); assert p["active_program"]=="02-unity-greybox-slice"; assert [x["id"] for x in p["programs"]]==["02-unity-greybox-slice"]; assert p["programs"][0]["rule_packs"]==[]; assert "rule_packs_catalog" in p; assert {"findings","general plan","execution"} <= {d["description"] for d in p["programs"][0]["paths"]}'
grep -q '02-unity-greybox-slice' .cursor/BUGBOT.md && ! grep -qE 'Active program:\*+ none' .cursor/BUGBOT.md
```

## P0.1 — Unity is installed (Q1, D-028)

**What:** Confirm the editor, the WebGL module, and an active license exist **before any batch run**. Do not install anything else.

**Files:** none

**Deliverable:** all three exit 0.

```bash
test -x /Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity
test -d /Applications/Unity/Hub/Editor/6000.3.30f1/PlaybackEngines/WebGLSupport
~/.unity/bin/unity license --json | python3 -c 'import json,sys; assert json.load(sys.stdin)["data"]["total"] > 0, "no active Unity license"'
```

If either install line fails, apply the Blocked rule. If only the license line fails, ask the product owner once whether Unity Hub shows an active Personal license (a Hub activation may not appear in the CLI list). On yes, record that in README Notes and continue to P0.2; the P0.2 log is then the deciding test (a licensing error there applies the Blocked rule). On no or no answer, apply the Blocked rule.

## P0.2 — Create the project in place

**What:** Close any Editor. Run one batch open on the existing folder. Unity writes `ProjectSettings/`, `Packages/manifest.json`, `Packages/packages-lock.json`, and folder `.meta` files under `Assets/`. Then confirm Force Text serialization and Visible Meta Files (Unity 6 defaults). If either is not set, open the Editor GUI, set it in *Project Settings → Editor* (and *Version Control*), and close the Editor. Do not edit the `.asset` file by hand.

Add `apps/game-unity/.gitignore` for files the IDE integration generates at the project root: `*.csproj`, `*.sln`, `*.slnx`, `.vs/`, `.vscode/`, `.idea/`, `.vsconfig`, `*.userprefs`, `.utmp/`, `mono_crash.*`, `sysinfo.txt`. The repo `.gitignore` already covers `Library/`, `Temp/`, `Obj/`, `Logs/`, `Build/`, `Builds/`, `UserSettings/`; do not edit it.

**Files:** `apps/game-unity/ProjectSettings/**`, `apps/game-unity/Packages/manifest.json`, `apps/game-unity/Packages/packages-lock.json`, `apps/game-unity/Assets/**/*.meta`, `apps/game-unity/.gitignore`

```bash
mkdir -p apps/game-unity/Logs
"$UNITY" -batchmode -quit -projectPath apps/game-unity -logFile apps/game-unity/Logs/p0-open.log
```

**Deliverable:** the first three lines exit 0; the last two print nothing.

```bash
grep -q '^m_EditorVersion: 6000\.3\.' apps/game-unity/ProjectSettings/ProjectVersion.txt
grep -q 'm_SerializationMode: 2' apps/game-unity/ProjectSettings/EditorSettings.asset
grep -rqE 'Visible Meta Files' apps/game-unity/ProjectSettings/   # VersionControlSettings.asset m_Mode in Unity 6
grep -nE 'error CS|Compilation failed|Exception:' apps/game-unity/Logs/p0-open.log
git status --short --untracked-files=all apps/game-unity | grep -E '/(Library|Temp|Logs|UserSettings|Build)/|\.(csproj|sln)$'
```

Then list `git status --short --untracked-files=all apps/game-unity | grep -v '_Game/'`. Every path outside `Assets/_Game/` that is not under `ProjectSettings/`, `Packages/`, or a folder `.meta` gets one README Notes line with the reason, or is deleted if it came from a template.

## P0.3 — Docs and acceptance base

**What:**

- Write `apps/game-unity/README.md`, at most 30 lines: what the project is (link `docs/game-design/greybox-slice.md`), the pinned version, the `UNITY=` line from the Decisions above, "close the Editor before batch runs", and an empty **Commands** section that P1 and P2 fill with commands that ran green.
- In `docs/programs/02-unity-greybox-slice/acceptance.sh`, change `BASE=${P02_BASE:-origin/main}` to `BASE=${P02_BASE:-8792a463}` and update its comment (Program 01 merged at that SHA). In the AC9 allow-list regex, drop `docs/programs/01-docs-and-skills-align/|` (Program 01 is merged, so that entry is dead).
- In this folder's README, add one Notes line: date, Unity patch, anything Unity created outside `_Game/`. (The P0 row goes to done in ship gate step 6.)

**Files:** `apps/game-unity/README.md`, `docs/programs/02-unity-greybox-slice/acceptance.sh`, `docs/programs/02-unity-greybox-slice/README.md`

**Deliverable:** both exit 0. `accept.sh` itself exits 1 at this point because later rows still fail; that is expected. Do not stage `evidence.md` until P5.

```bash
scripts/accept.sh docs/programs/02-unity-greybox-slice; true
grep -qE '^\| AC1 \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md
grep -qE '^\| AC8a \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md
```

**Phase gate:**

```bash
scripts/check.sh
! find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep .
grep -q '^m_EditorVersion: 6000\.3\.' apps/game-unity/ProjectSettings/ProjectVersion.txt
diff -q .revy/review-context.json .agent/review-context.json
```

API smoke: N/A. No HTTP routes in this program.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh` (`.agent/manifest.json` `test_commands["**"]`, D-014)
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P0 Unity project and program entry`. Stage explicitly: `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`, `apps/game-unity/.gitignore`, `apps/game-unity/README.md`, `apps/game-unity/ProjectSettings`, `apps/game-unity/Packages`, the `.meta` files under `apps/game-unity/Assets`, `docs/programs/02-unity-greybox-slice/acceptance.sh`, `docs/programs/02-unity-greybox-slice/README.md`. Not `evidence.md`.
5. Do not push.
6. Set the P0 row in `docs/programs/02-unity-greybox-slice/README.md` to done, with the commit SHA and the Unity patch copied from `ProjectVersion.txt`. This edit rides in the P1 commit.
7. Open Next immediately.

**Next:** [P1_EXECUTION.md](./P1_EXECUTION.md)
