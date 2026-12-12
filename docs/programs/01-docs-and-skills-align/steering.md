# docs/programs/01-docs-and-skills-align/steering.md

# Program 01 — Preparation: steering

**Owner:** The product owner. **Written by:** supervisor (Grok Bot), 2026-12-12T18:25:00+02:00. **Evidence:** [findings.md](findings.md).
Change this file only on the product owner's word. The IDE agent never edits it; it records disagreement in the `README.md checklist` log instead.

## Goal

Before any Unity or Blender work starts, the repo has: one supervisor ↔ IDE handoff convention; planning skills that describe *this* project; design docs that agree the telescope is the RT-32 dish; and the VIRAC reference library wired into the docs, committed locally, and cleanly separated from camera binaries.

## Scope

**In**

1. Handoff convention scaffolded at `docs/programs/` (done by supervisor) — IDE reviews it, fixes errors, adds the `AGENTS.md` pointer.
2. Adapt `create-findings`, `create-general-plan`, `create-execution-plan` (F2).
3. Align `GDD.md`, `roadmap.md`, `asset-pipeline.md`, `craft-scene` (+ `task-opening-scene.md`), `vision.md` candidate-map row 1, `docs/game-design/README.md` status rows with the RT-32 (F1).
4. Wire `assets/reference/viraclatvia/` into `README.md`, `AGENTS.md`, `corpus/viraclatvia/gallery.md` (F4); commit `.gitignore` + `assets/` locally.
5. Review context for this program (F3).

**Out**

- Any new design: scenes 3–5, restoration chain beyond Scene 2, Voice name, camera choice (Programs 07/08).
- Unity, Blender, Astra, web, api, devops work.
- Editing the ten general decisions in `vision.md`.
- Moving `docs/devops/` or `docs/skills-bootstrap/`.
- Pushing, opening PRs, enabling Git LFS, touching camera binaries or `_rejected/`.
- Writing the other 14 programs' folders.

## Locked decisions

Carried from the findings registry — do not reopen: **Q1–Q8, Q11, Q12**. Open and not yours to decide: **Q9** (cloud visibility of status), **Q10** (public/private repo). Raise them in the log if they block you.

## Cross-cutting (every phase ships these; replaces the skills' lineage/i18n list)

- Offline play and Web build budgets are not weakened by any edit.
- Facts are sourced or marked invented; scene-derived text uses the product owner's words verbatim where they exist.
- Reference photos are vibe, not 1:1.
- Docs sync: every moved or renamed thing updates `README.md` / `docs/game-design/README.md` / indexes in the same commit.
- Bugbot runs once, immediately before the last push, only when that execution file says so (`AGENTS.md`, D-008); no push.
- Review context and `README.md checklist` stay in step (`README.md checklist` rule 4/6 in [../README.md](../README.md)).

## Inputs to read, in order

1. `AGENTS.md`, `.cursorrules`
2. [../README.md](../README.md) — convention + index
3. This file, then [findings.md](findings.md)
4. The three planning skills (F2) and `craft-scene/SKILL.md`
5. `docs/game-design/{README,roadmap,asset-pipeline}.md`, `episode-01/GDD.md`, `episode-01/scenes/README.md`, `vision.md` (candidate map only)
6. `corpus/viraclatvia/gallery.md`, `assets/README.md`

## Tasks (outcomes, not steps)

| # | Outcome |
|:---|:---|
| T1 | `docs/programs/README.md` and the 01 folder reviewed and corrected; `AGENTS.md` gains a short "Programs" row linking `docs/programs/README.md` and the polling one-liner; skills catalogue (`.agent/skills.catalog.json` / `manifest`) unchanged unless a skill is renamed |
| T2 | The three planning skills point to program-folder paths, take `steering.md` as input, drop every KP line in F2 (DB guide, `file.py:line`/MV, lineage/i18n list, Pipenv/pytest/ruff, backend/frontend pack mapping), keep Revy/Bugbot/LOOP, and carry the cross-cutting list above. `create-findings` also lists *Handoff research*-style external research as optional. Legacy path stays valid for `docs/devops/` |
| T3 | GDD, roadmap, asset-pipeline, craft-scene, task-opening-scene, vision map row, game-design README no longer describe a dome / optical telescope as current; hero-prop example is one RT-32-era asset (propose in log; the product owner confirms). Anything undecidable → "TBD — Program 08" |
| T4 | Media library reachable: row in root `README.md` "What's here", mention in `AGENTS.md` layout, pointer in `corpus/viraclatvia/gallery.md` and `craft-scene` (art-reference step). One local commit for `.gitignore` + `assets/`, separate from docs commits; `git status --short` clean afterwards except intentionally ignored media |
| T5 | `.revy/review-context.json` (+ `.agent/` mirror) has one `programs[]` entry for 01 with widened scope, `rule_packs: []`, three program docs listed (`findings.md`, `steering.md`, `general-plan.md`); `.cursor/BUGBOT.md` points at it; back to `active_program: null` at closeout |
| T6 | Gap pass: re-run the evidence greps, fill a gap table (columns: Gap, Severity, Action), list anything deferred for the product owner |
| T7 | `README.md checklist` updated; log row with commits and open questions |

## Acceptance criteria (pass/fail)

1. `grep -nEi 'pipenv|pytest|ruff|DATABASE_CONNECTION|file\.py|MV names|lineage|i18n|EN\+LV' .cursor/skills/create-{findings,general-plan,execution-plan}/SKILL.md` → no hits except inside a sentence that says "do not".
2. In the three skills, no remaining `docs/<area>/` or `*_FINDINGS.md` / `*_GENERAL_PLAN.md` path as the *default*; default is `docs/programs/<NN>-<slug>/`.
3. `grep -nEi 'dome|optical|telescope tube|hero_telescope|fork mount' ` over the files in T3 → hits only in explicit "superseded / history" notes (e.g. `GDD.md:49`) or in `docs/story/` (v1 history, untouched).
4. `grep -n 'facts.md.*empty\|populate as needed' .cursor/skills/craft-scene/*` → none.
5. `grep -n 'assets/reference/viraclatvia' README.md AGENTS.md corpus/viraclatvia/gallery.md` → one or more hit in each.
6. `git log --oneline -6` shows separate commits for docs/programs, skills, design docs, and the media library; `git status --short` shows nothing unintended; nothing pushed.
7. `python3 -m json.tool .revy/review-context.json` passes; `active_program` is `null` at the end; mirror `.agent/review-context.json` identical.
8. Every Decisions Registry row marked *locked* is respected; Q9 and Q10 are re-listed as open in the final log row.

## Handoff instructions

- Prompt 01 asks for `general-plan.md` only. After supervisor review comes prompt 02 (`create-execution-plan`), then the LOOP (`phase-execution`).
- At every start and end: update `README.md checklist` as in [../README.md](../README.md#readmemd-checklist--the-contract). Final state for a prompt is `ready_for_review` with `turn: supervisor`, one log row (≤ 5 lines: commit sha, what changed, open questions).
- Blocked? `state: blocked` + log row saying what you need and from whom. Do not guess on Q9/Q10.
- Do not push. The product owner decides.

## Workflow Skills Scope Update (2026-12-12)
- Include `.cursor/skills/architecture-peer-review/SKILL.md` in the skills adaptation task (replace KP calculator-monolith checklist and codebase-verification items with Observatory Unity/Blender/design-doc checks).
- Keep `.cursor/skills/phase-execution/SKILL.md` mostly as-is (already manifest-driven), adding only a one-line reminder under `After the last file` to tick the program `README.md` checklist.
- **Handoff update:** Use the simple `## Checklist` in `docs/programs/01-docs-and-skills-align/README.md` (no `status.md` file). Tick your completed checkbox and optionally add a 1-line note/SHA when done.
