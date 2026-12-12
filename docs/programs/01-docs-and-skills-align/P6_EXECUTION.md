# docs/programs/01-docs-and-skills-align/P6_EXECUTION.md

# P6 — Closeout (execution)

Phase **P6** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P6 only.** Last file.

**Goal:** The evidence is re-checked, gaps are written down, and the review context is idle.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, this program is finished. Do not open another execution file.

## Decisions locked for P6

- Q9 stays open. Q10 stays locked public. Do not edit steering to make criterion 8 agree; record it as a supervisor gap.
- `active_program` returns to `null` only after the gap table has no row whose Action is "fix now".
- Keep `rule_packs_catalog` and the one `programs[]` entry from P0. Set `active_program` to `null`. Do not empty `programs`.
- The mirror matches `.revy/review-context.json`.
- Do not push. Do not run Bugbot. This file is `Push: local`, so it has no Bugbot block.

## Out of scope for P6

- Deciding Q9
- Rewriting `art-direction.md`, `episodes.md`, or `places.md` (record the hits, do not edit them)
- Editing steering

## P6.0 — Re-run the greps

**What:** Re-run the findings evidence greps, steering criteria 1–4, the P1 visibility command, and the wider calculator grep.

**Files:** none new. Read the commands in P1 and P3.

**Deliverable:** paste the command output into `gap-table.md` under a `## Grep output` heading. A failing command becomes a gap row, not a skipped note.

```bash
crit1='pipenv|pytest|ruff|DATABASE_CONNECTION|file\.py|MV names|lineage|i18n|EN\+LV'
wide='market_calculator|monolith|CALC-02|precedent wave'
grep -nEi "$crit1" .cursor/skills/create-findings/SKILL.md .cursor/skills/create-general-plan/SKILL.md .cursor/skills/create-execution-plan/SKILL.md \
  | grep -vi 'do not' && exit 1 || true
grep -nEi "$crit1|$wide" .cursor/skills/architecture-peer-review/SKILL.md \
  | grep -vi 'do not' && exit 1 || true
grep -nEi 'dome|optical|telescope tube|hero_telescope|fork mount' \
  docs/game-design/episode-01/GDD.md docs/game-design/roadmap.md docs/game-design/asset-pipeline.md \
  .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md \
  docs/game-design/vision.md docs/game-design/README.md
if grep -nE 'facts.md.*empty|populate as needed|currently empty' .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md; then
  exit 1
fi
files='.cursorrules .agent/manifest.json docs/devops/README.md docs/devops/DEVOPS_FINDINGS.md docs/devops/DEVOPS_GENERAL_PLAN.md docs/skills-bootstrap/README.md'
if grep -nE 'private .*raimondskrauklis/rocky-observatory|raimondskrauklis/rocky-observatory.*private' $files; then
  echo 'visibility line still says private' >&2
  exit 1
fi
```

Every line the dome grep prints is pasted into `gap-table.md`. A line that is not an explicit superseded or history note is a gap row with Action `fix now`. A clean exit from that grep is not green by itself.

## P6.1 — Gap table

**What:** Write `gap-table.md` with columns Gap, Severity, Action. Include a row `API smoke | N/A | no HTTP routes in this program`. Include a `| Doc | Change |` table for paths this program changed. Record these if they are still true:

- Steering criterion 8 still asks for Q10 to be listed open. Action: supervisor. Severity: low.
- Steering still names `ready_for_review` or `turn: supervisor`. Action: supervisor.
- Dome or optical hits in `docs/game-design/art-direction.md`, `docs/game-design/episodes.md`, and `docs/game-design/places.md`.
- Q9 still open.
- Q10 locked public, with P1 done or a gap row if the visibility grep fails.
- Reference text in `assets/` still uncommitted, pointing at `reference-text-check.md`.

**Files:** `docs/programs/01-docs-and-skills-align/gap-table.md`

**Deliverable:** `grep -n '| Gap |' docs/programs/01-docs-and-skills-align/gap-table.md` hits, and `grep -n 'API smoke' docs/programs/01-docs-and-skills-align/gap-table.md` hits.

## P6.2 — Fix-now rows

**What:** For each gap row whose Action is "fix now", apply the fix. Do not edit steering. Do not stage `manifest.csv`, `manifest.json`, camera binaries, or `_rejected/`.

**Files:** only paths named by those rows

**Deliverable:** `grep -n 'fix now' docs/programs/01-docs-and-skills-align/gap-table.md` exits 1.

## P6.3 — Idle review context

**What:** Set `active_program` to `null`. Keep the one `programs[]` entry from P0, including its scope and `rule_packs: []`. Do not empty `programs`. Copy `.revy/review-context.json` onto `.agent/review-context.json`. Point `.cursor/BUGBOT.md` back at idle. Update this folder's README checklist with the commit list, Q9 open, and Q10 locked public. Set the P6 execution-table row to done in that same edit.

**Files:** `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`, `docs/programs/01-docs-and-skills-align/README.md`

**Deliverable:**

```bash
python3 -c 'import json; p=json.load(open(".revy/review-context.json")); assert p["active_program"] is None; assert "rule_packs_catalog" in p; assert len(p["programs"])==1; assert p["programs"][0]["id"]=="01-docs-and-skills-align"; assert "docs/**" in p["programs"][0]["scope"]'
diff -q .revy/review-context.json .agent/review-context.json
python3 -m json.tool .revy/review-context.json >/dev/null
```

**Phase gate:** the P6.3 command, plus the wider grep from P6.0 exits 0. API smoke: N/A.

## LOOP ship gate

Do not ask Continue?. After this gate, stop. There is no Next file.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green
4. Commit only `docs/programs/01-docs-and-skills-align/gap-table.md`, `.revy/review-context.json`, `.agent/review-context.json`, `.cursor/BUGBOT.md`, and `docs/programs/01-docs-and-skills-align/README.md`, plus any path a fix-now row names outside `assets/`: `feat(01-docs-and-skills-align): P6 closeout`. Do not stage `manifest.csv`, `manifest.json`, camera binaries, or `_rejected/`.
5. Do not push.
6. Do not edit the README after this commit. The P6 row was set to done in P6.3.
7. Stop. Do not open another execution file.

Clear `active_program` in P6.3 before this commit, and only after P6.2 shows no "fix now" row. Keep `rule_packs_catalog`.

**Next:** none
