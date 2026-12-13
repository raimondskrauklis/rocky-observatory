# docs/programs/02-unity-greybox-slice/P5_EXECUTION.md

# P5 — Closeout (execution)

Phase **P5** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P5 only.**

**Goal:** The evidence is re-run, gaps are written down, the docs match what was built, and the product owner has been asked for the human gates.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P5

- Done is measured (D-013): `scripts/accept.sh` writes `evidence.md`; every FAIL row becomes a gap row; no `pending` row may remain.
- Human rows (AC5, AC10, AC11, AC12) pass only from the product owner's own words in `human-gates.md`, one line each: `- AC12: "<words>" — product owner, YYYY-MM-DD`. The agent asks; it never writes the words. AC10 and AC11 cannot be true before the P6 push and tick, so the agent asks for them in P6.
- `active_program` stays `02-unity-greybox-slice` through P6, so Revy and Bugbot keep scope during the push.
- Do not edit `steering.md` or `docs/programs/README.md`. Disagreement goes in README Notes.
- `findings.md` belongs to the supervisor except the appended "what broke / what surprised us" section (steering T8).

## Out of scope for P5

- Pushing, Revy, Bugbot → **P6**
- Retiring index row 03 (Q17, D-030)

## P5.0 — Evidence run

**What:** Run the acceptance script on the P4 tip.

**Files:** `docs/programs/02-unity-greybox-slice/evidence.md`

**Deliverable:**

```bash
scripts/accept.sh docs/programs/02-unity-greybox-slice; true
grep -c 'pending: command not recorded' docs/programs/02-unity-greybox-slice/evidence.md   # → prints 0
grep -E '\| FAIL \|' docs/programs/02-unity-greybox-slice/evidence.md | grep -vE '^\| AC(5|10|11|12) \|'   # → no hits (only human rows may fail)
```

## P5.1 — Gap table and fixes

**What:** Write `gap-table.md` with columns Gap | Severity | Action (`fix now`, `follow-up`, `human`, `supervisor`). One row per FAIL in `evidence.md`, plus:

- `API smoke | N/A | no HTTP routes; beacon endpoint empty`
- T5 stretch finding from P3 (if a cylinder swap is needed: `follow-up`)
- any smoke step over 3.85 s or build over 5 MB (must already be fixed in P4; if not, `fix now`)
- Q11 (D-029), Q17 (D-030), Q20 (D-031) as `human`

Fix every `fix now` row now. Any fix under `apps/game-unity/` re-runs the EditMode and PlayMode commands, the WebGL build, and the size command before this phase's commit.

**Files:** `docs/programs/02-unity-greybox-slice/gap-table.md`, paths named by `fix now` rows

**Deliverable:** `grep -n '| Gap |' docs/programs/02-unity-greybox-slice/gap-table.md` hits; `grep -n 'API smoke' docs/programs/02-unity-greybox-slice/gap-table.md` hits; `grep -n 'fix now' docs/programs/02-unity-greybox-slice/gap-table.md` exits 1 (every fix-now row was fixed and its Action changed to `fixed <sha or "this commit">`).

## P5.2 — Slice doc and findings

**What:** Correct `docs/game-design/greybox-slice.md` (Q16) to match what was built: the file list (15 + `Core/SmokeSteps.cs` + `Editor/GreyboxSceneBuilder.cs`); `StairLightsOn` and `SmokeSuccess` events (and fix the "SmokSuccess" typo); the tone fires on `StairLightsOn`; the layout (link the general plan Layout table instead of the rough YAML, or replace the YAML with the real numbers); camera rig at local (0, 1.0, 0) with the feet pivot; Pluto idles until met; proximity interact; `Beacon` is not an `ISmokeStep`; `VersionDisplay` reads `Application.version`; the measured size, build time, and smoke timings; URP or Built-in. Then append `## What broke / what surprised us` at the end of `findings.md` (dated, 3–8 bullets).

**Files:** `docs/game-design/greybox-slice.md`, `docs/programs/02-unity-greybox-slice/findings.md`

**Deliverable:** every line exits 0 / prints nothing as stated.

```bash
grep -q 'SmokeSteps.cs' docs/game-design/greybox-slice.md
grep -q 'StairLightsOn' docs/game-design/greybox-slice.md
grep -q 'GreyboxSceneBuilder' docs/game-design/greybox-slice.md
grep -n 'SmokSuccess' docs/game-design/greybox-slice.md            # → no hits
grep -n 'version.txt' docs/game-design/greybox-slice.md            # → no hits
grep -q '^## What broke / what surprised us' docs/programs/02-unity-greybox-slice/findings.md
```

## P5.3 — README notes and the feel gate ask

**What:** Fill this folder's README Notes with the numbers from criteria 3–7, copied from `evidence.md`, the build/size output, and the smoke log: bytes, build time, Unity patch, URP or Built-in, six smoke timings, test counts. Re-list Q1 (answered: installed 6000.3.30f1), Q11, Q17, Q20 with status. Then ask the product owner once (AskQuestion) to play the build (`python3 apps/game-unity/tools/serve_webgl.py apps/game-unity/Build/WebGL 8765`, open `http://127.0.0.1:8765/`) for:

- **AC5** — the dated manual Chrome checklist from P4 confirmed by the product owner, and
- **AC12** — Q20 feel gate: does dark → light read as wonder with a hint of spooky?

Write a `human-gates.md` line only with the product owner's own words. If no answer, list AC5 and AC12 as blockers in README Notes and continue.

**Files:** `docs/programs/02-unity-greybox-slice/README.md`, `docs/programs/02-unity-greybox-slice/human-gates.md` (only with the product owner's words)

**Deliverable:** `grep -nE 'bytes|smoke step|Unity 6000\.3\.' docs/programs/02-unity-greybox-slice/README.md` prints the numbers; then either `grep -nE '^- AC(5|12):' docs/programs/02-unity-greybox-slice/human-gates.md` hits, or `grep -nE 'blocker.*AC(5|12)|AC(5|12).*blocker' docs/programs/02-unity-greybox-slice/README.md` hits.

## P5.4 — Re-run evidence and scope

**What:** Re-run the acceptance script after the doc edits and fixes. Confirm hygiene and scope (criteria 8 and 9); review-context and `BUGBOT.md` edits are program bookkeeping (steering Scope item 5).

**Files:** `docs/programs/02-unity-greybox-slice/evidence.md`

**Deliverable:**

```bash
scripts/accept.sh docs/programs/02-unity-greybox-slice; true
grep -E '^\| (AC8a|AC8b|AC8c|AC9) \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md | wc -l   # → prints 4
grep -E '\| FAIL \|' docs/programs/02-unity-greybox-slice/evidence.md | grep -vE '^\| AC(5|10|11|12) \|'   # → no hits
```

**Phase gate:**

```bash
scripts/check.sh
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform EditMode -testResults $PWD/$U/Logs/editmode-results.xml -logFile $U/Logs/editmode.log
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testResults $PWD/$U/Logs/playmode-results.xml -logFile $U/Logs/playmode.log
! find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep .
```

(`U` and `UNITY` as set in P0.) API smoke: N/A.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh`, plus the recorded EditMode and PlayMode commands if `apps/game-unity/**` changed in P5.1
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P5 evidence gaps and doc sync`. Stage explicitly: `docs/programs/02-unity-greybox-slice/evidence.md`, `docs/programs/02-unity-greybox-slice/gap-table.md`, `docs/programs/02-unity-greybox-slice/findings.md`, `docs/programs/02-unity-greybox-slice/README.md`, `docs/programs/02-unity-greybox-slice/human-gates.md` (if it exists), `docs/game-design/greybox-slice.md`, and paths of fix-now rows (a builder fix also stages the regenerated `Greybox.unity`). After staging, `git diff --name-only -- apps/game-unity/Assets apps/game-unity/ProjectSettings` and `git ls-files --others --exclude-standard -- apps/game-unity/Assets apps/game-unity/ProjectSettings` → no hits (no evidence run rewrote a tracked Unity file).
5. Do not push.
6. Set the P5 row in `docs/programs/02-unity-greybox-slice/README.md` to done, with the commit SHA and the evidence result line copied from `evidence.md`. This edit rides in the P6 commit.
7. Open Next immediately.

**Next:** [P6_EXECUTION.md](./P6_EXECUTION.md)
