# docs/programs/02-unity-greybox-slice/P6_EXECUTION.md

# P6 — Ship and Revy (execution)

Phase **P6** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P6 only.** Last file.

**Goal:** Program 02 ships on the PR opened in P1, Bugbot ran once clean, Revy has no open findings, and the review context is idle.

**Push:** batch

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, this program is finished. Do not open another execution file. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P6

- Shell setup (from P0): `U=apps/game-unity` and `UNITY=` from `ProjectVersion.txt`. `PR` = the PR number from the README Notes (P1). Owner/repo: `raimondskrauklis/rocky-observatory`.
- Never push while Revy is `pending`, `in_progress`, or `queued` (D-007). Never force-push.
- Bugbot runs once, immediately before this phase's push (D-008). It appears only in the ship gate.
- **Re-verify rule:** a fix to `GreyboxSceneBuilder.cs` first re-runs `Build()` and stages the regenerated `Greybox.unity` (otherwise `BuildWebGL()` ships the old scene). Any fix under `apps/game-unity/` then re-runs the EditMode and PlayMode commands, the WebGL build, the size command, and the `?smoke=1` Chrome check before its push, and updates the README numbers in the same commit. A fix that touches a P5 doc re-runs `scripts/accept.sh` and commits the new `evidence.md`.
- `active_program` → `null` only after `gap-table.md` has no `fix now` row. Keep the 02 `programs[]` entry and `rule_packs_catalog`.
- The "close Program" box is ticked only when `evidence.md` shows `Result: PASS` (`scripts/check.sh` enforces it). Human rows stay FAIL until the product owner's words are in `human-gates.md`; list them as blockers and do not write words for the product owner.
- Do not merge the PR.

## Out of scope for P6

- Merging, opening another PR
- Retiring index row 03 (Q17, D-030)

## P6.0 — Revy backlog since P1

**What:** This is ship gate step 5, done first as a subphase so its fixes are committed before Bugbot. Poll Revy idle, fetch every unresolved comment (including outdated), fix what still applies to HEAD, skip obsolete with a one-line PR reply. Apply the re-verify rule to each fix.

**Files:** paths named by valid findings

**Deliverable:** `gh pr checks $PR 2>&1 | grep -iE 'revy'` shows no `pending`/`in_progress`/`queued`; every Revy comment has a fix commit or a reply (list them in README Notes as `<comment id> → <sha | reply>`).

## P6.1 — Re-ask AC5 and AC12 (if still open)

**What:** If P5 left AC5 (manual Chrome checklist) or AC12 (Q20 feel gate) as blockers, ask the product owner once (AskQuestion) for their word on each. Write `human-gates.md` lines only from their words. Do **not** ask for AC10 or AC11 here: Bugbot, the push, and the checklist ticks have not happened yet. They are asked in P6.3.

**Files:** `docs/programs/02-unity-greybox-slice/human-gates.md` (only with the product owner's words), `docs/programs/02-unity-greybox-slice/README.md`

**Deliverable:** each of AC5 and AC12 either has a line (`grep -nE '^- AC(5|12):' docs/programs/02-unity-greybox-slice/human-gates.md`) or is named as a blocker in README Notes. README Notes lists AC10 and AC11 as "pending human (after push)" (`grep -nE 'AC1[01].*pending human' docs/programs/02-unity-greybox-slice/README.md` hits).

## P6.2 — Final evidence before the push

**What:** `active_program` stays `02-unity-greybox-slice` for the push and the Revy loop, so Revy keeps scope. Tick the IDE Agent boxes in this folder's README that `evidence.md` supports, linking `evidence.md`, **except** any box that depends on Bugbot or the push (for example "Run `phase-execution` and verify Bugbot clean"); those are ticked in P6.3. Re-run the acceptance script last and commit its output with this phase.

**Files:** `docs/programs/02-unity-greybox-slice/README.md`, `docs/programs/02-unity-greybox-slice/evidence.md`

**Deliverable:**

```bash
! grep -n 'fix now' docs/programs/02-unity-greybox-slice/gap-table.md
scripts/accept.sh docs/programs/02-unity-greybox-slice   # → only human rows (AC5/10/11/12) may fail; each listed as a blocker or pending human
git diff --name-only -- apps/game-unity/Assets apps/game-unity/ProjectSettings   # → no hits
git ls-files --others --exclude-standard -- apps/game-unity/Assets apps/game-unity/ProjectSettings   # → no hits
scripts/check.sh
```

## P6.3 — Idle review context (after the WHILE loop in the ship gate)

**What:** Run this only after ship gate step 8 ends with Revy idle and clean. In order:

1. Tick the Bugbot/push-dependent README boxes held back in P6.2 (Bugbot ran clean in step 6; the push happened in step 7).
2. Ask the product owner once (AskQuestion) for AC10 (commit per phase; Bugbot once before the last push; pushed) and AC11 (README checklist ticked; open D-rows re-listed). Show `git log --oneline 8792a463..HEAD` and the README checklist. Write `human-gates.md` lines only from their words; an unanswered row stays a blocker in README Notes.
3. Set `active_program` to `null` in `.revy/review-context.json` (keep the 02 entry and `rule_packs_catalog`), copy to `.agent/review-context.json`, point `.cursor/BUGBOT.md` at idle.
4. Set the P6 execution row to done with the SHA of the last WHILE-loop push (the tip Revy approved; a commit cannot hold its own SHA).
5. Re-run `scripts/accept.sh docs/programs/02-unity-greybox-slice` so `evidence.md` reflects the AC10/AC11 answers.
6. Commit `feat(02-unity-greybox-slice): P6 idle review context`, poll Revy idle, push.
7. Poll Revy once more until idle on the new tip. If it raises actionable findings, reply once on each PR comment ("Follow-up after Program 02 close; not fixed on this PR") and list them as follow-ups in the final report to the product owner (comment links). Do not reopen the WHILE loop, do not re-run Bugbot, and do not commit or push again for them.

**Files:** `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`, `docs/programs/02-unity-greybox-slice/README.md`, `docs/programs/02-unity-greybox-slice/human-gates.md` (only with the product owner's words), `docs/programs/02-unity-greybox-slice/evidence.md`

**Deliverable:**

```bash
python3 -c 'import json; p=json.load(open(".revy/review-context.json")); assert p["active_program"] is None; assert "rule_packs_catalog" in p; assert [x["id"] for x in p["programs"]]==["02-unity-greybox-slice"]'
diff -q .revy/review-context.json .agent/review-context.json
scripts/check.sh
git status -sb | head -1   # → no "ahead"
git status --short --untracked-files=all -- . ':!apps/game-unity/Library' ':!apps/game-unity/Logs' ':!apps/game-unity/Build'   # → no hits (only ignored files left)
gh pr checks $PR 2>&1 | grep -iE 'revy'   # → not pending/in_progress/queued
```

**Phase gate:**

```bash
scripts/check.sh
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform EditMode -testResults $PWD/$U/Logs/editmode-results.xml -logFile $U/Logs/editmode.log
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testResults $PWD/$U/Logs/playmode-results.xml -logFile $U/Logs/playmode.log
! find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep .
```

API smoke: N/A.

## LOOP ship gate

Do not ask Continue?. After this gate, stop. There is no Next file.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh`, plus the recorded EditMode and PlayMode commands
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P6 final evidence`. Stage explicitly the files from P6.0–P6.2.
5. Fetch Revy first (comments from the P1 PR — include outdated / unresolved, not only Files-changed):
REPEAT until Revy status is NOT pending/in_progress/queued:
  gh pr checks $PR 2>&1 | grep -iE 'revy|Revy' || true
  IF pending/in_progress/queued: poll again (do not push, do not ask)
END REPEAT
   gh pr view $PR --comments
   gh api repos/raimondskrauklis/rocky-observatory/pulls/$PR/comments --paginate --jq '.[] | select(.user.login|test("revy";"i"))'
   Fix what still applies to current HEAD. Skip obsolete with a one-line note. Lint. Commit Revy fixes.
   Re-fetch comments once. If new actionable arrived: fix → lint → commit (still the same upcoming push).
6. Bugbot, once, immediately before this push:
REPEAT until Bugbot CLOSE:
  1. Invoke review-bugbot (run_in_background: false)
  2. Diff: branch changes
  3. Custom Instructions: VERB FIND + this phase locked decisions + .cursor/BUGBOT.md
  4. Fix blockers; re-lint if code changed
END REPEAT
7. One push: Revy fixes + this phase + any unpushed local commits. Never force-push. Never push while Revy is pending.
8. After push, Revy reviews the combined tip (new cycle — required):
WHILE actionable Revy comments OR Revy running after push:
  fetch → fix → lint + gate → poll idle → commit → push → poll
END WHILE
9. Open Next immediately (or Next: none if this is the last file).

Next is none: after step 8, run **P6.3** (idle review context, one more commit and push), then stop. If a Revy fix in step 5 or 8 touches code, apply the re-verify rule, re-run `scripts/accept.sh docs/programs/02-unity-greybox-slice`, and commit the new `evidence.md` before that push. Clear `active_program` → `null` only in P6.3, after the gap table has no `fix now` row. Keep `rule_packs_catalog`.

**Next:** none
