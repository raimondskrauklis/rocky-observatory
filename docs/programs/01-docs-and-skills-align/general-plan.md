# docs/programs/01-docs-and-skills-align/general-plan.md

# Program 01 — General plan

**Baseline:** [findings.md](findings.md) and [steering.md](steering.md), branch `docs/readme-align` @ `425d4ac9`. Locked: Q1–Q8, Q10, Q11, Q12. Q9 stays open. Findings Q10 (2026-12-12) wins where steering still calls Q10 open. Steering is not edited here. Each phase below is one execution file (3–6 subphases).

**Hero-prop example (Q7):** the Scene 1 generator, flagged for the product owner. `set_obs_generator` is a naming-pattern example, not a confirmed asset id. The pipeline example may use a generator silhouette only as a template slot: the class line stays a template, and the example must not re-budget the generator (the scene keeps it a set piece at ≤ 3,000 tris). The GDD set-piece row stays as Scene 1 wrote it.

**Ship:** every execution file copies `Push: local` onto its phase. No PR in this program.

## Cross-cutting

Every phase ships these. They are not a later phase.

- Offline play and Web build budgets stay as written.
- Facts are sourced or marked invented. Scene-derived text keeps the product owner's words where they exist.
- Reference photos stay vibe, for the eye and for briefs.
- A rename or move updates the root `README.md`, `docs/game-design/README.md`, and the indexes in the same commit.
- The review-context entry and this folder's README checklist stay in step.
- Bugbot runs once, immediately before the last push, and only from that step in `create-execution-plan`. No other skill runs it. This program's phases are `Push: local`, so this program does not run Bugbot.

`active_program` is set in P0 and returned to `null` in P6. P6 is the gap pass.

## P0 — Review context

**Goal:** The program entry lists every path this program edits, ready for the one Bugbot run before a later program's last push. **Scope:** one `programs[]` entry in `.revy/review-context.json` and the `.agent/` mirror; `rule_packs: []`; `findings.md`, `steering.md`, and `general-plan.md` listed; `.cursor/BUGBOT.md` points at the entry; `active_program` set to this program. Scope includes `docs/**` and `.cursorrules` as well as `.cursor/skills/**`, `corpus/**`, `assets/**` text (READMEs and manifests), `AGENTS.md`, the root `README.md`, `.agent/**`, and `.revy/**`. Manifest `default_scope` stays `docs/**` and is not a substitute for those paths on the entry. Q9 stays open. Q10 is locked public and is carried out in P1, not left untouched. **Deliverables:** `python3 -m json.tool` passes; the two review-context files match; the entry names program 01 and the scope lists `docs/**` and `.cursorrules`. P0 does not run Bugbot. **Depends on:** — **Ship:** `Push: local`.

## P1 — Repo stays public

**Goal:** GitHub visibility text matches locked Q10: `rocky-observatory` stays public. **Scope:** change the visibility claim only, in `.cursorrules` Hosting, `.agent/manifest.json` hosting note, `docs/devops/README.md`, `docs/devops/DEVOPS_FINDINGS.md` Q9, `docs/devops/DEVOPS_GENERAL_PLAN.md` push line, and `docs/skills-bootstrap/README.md` hosting note. `AGENTS.md` does not say private; leave that sentence. Do not edit private-network, private-database, or public-port wording. Root `README.md` already says public. **Deliverables:** those six files say the GitHub repo is public. The gate greps the `raimondskrauklis/rocky-observatory` visibility sentences, not the word "private" across a whole file. `VPC/private DB` and "running privately behind Nginx" stay. **Depends on:** P0. **Ship:** `Push: local`.

## P2 — Handoff convention

**Goal:** The programs index matches the locked file set, and `AGENTS.md` points at it. **Scope:** correct `docs/programs/README.md` and this folder so the pollable record is the README checklist (Q3). The index still describes `status.md` as that record; bring it in line with the checklist, and do not add a `status.md`. Add a short Programs row in `AGENTS.md` linking `docs/programs/README.md` and the polling one-liner. Programs 02–15 stay unwritten. `docs/devops/` and `docs/skills-bootstrap/` stay where they are. The skills catalogue stays as it is. Steering's handoff still names `ready_for_review` and `turn: supervisor`; the supervisor owns that edit, and P6 records it if it is still there. **Deliverables:** index and 01 folder agree with Q3; `AGENTS.md` carries the pointer. **Depends on:** P0. **Ship:** `Push: local`.

## P3 — Planning skills

**Goal:** Planning skills describe this repo and write program-folder files by default. **Scope:** adapt `create-findings`, `create-general-plan`, `architecture-peer-review`, and `create-execution-plan`. Add one checklist-tick reminder in `phase-execution` under "After the last file". Drop the KP leftovers in findings F2 and in the architecture-peer-review calculator checklist (DB guide, `file.py` / MV cites, lineage and EN+LV, Pipenv / pytest / ruff, `backend/` and `frontend/` rule packs, line-count refactor wording). Keep Revy and LOOP. Bugbot stays only in `create-execution-plan`, as one REPEAT immediately before the last file's push. Every other skill has no Bugbot step. Confirm that edit; do not put the per-commit gate back. Legacy `docs/<area>/<TOPIC>_*.md` stays valid for `docs/devops/` only. `create-findings` lists handoff-style external research as optional and cites `path:line`, the Unity pin, and manifests. `architecture-peer-review` checks the locked RT-32, child-scale tone, Unity C# / Blender `bpy` / WebGL2 budgets, manifest gates, and current-text freedom from dome or optical-telescope claims. `create-execution-plan` reads manifest `test_commands` (empty today) and maps `apps/api`, `apps/web`, `apps/game-unity`, and `tools/blender`, with `rule_packs: []` for docs, Unity, and Blender. The skills' cross-cutting list becomes the one in this plan. **Deliverables:** steering acceptance criteria 1 and 2 pass. On `architecture-peer-review/SKILL.md` the gate is wider than criterion 1: that pattern, plus `market_calculator`, `monolith`, `CALC-02`, and `precedent wave`, all clean. Criterion 1 alone does not pass this file. **Depends on:** P2. **Ship:** `Push: local`.

## P4 — Design docs match the RT-32

**Goal:** Current design text describes the RT-32 dish. Dome and optical-telescope wording remains only where it is marked superseded history. **Scope:** `episode-01/GDD.md` only as far as Scenes 0–2 already settle; anything past that is `TBD — Program 08`. Hero-prop lines in `roadmap.md` and the worked example in `asset-pipeline.md` use the Scene 1 generator under the template rule in the header. `craft-scene` replaces the dome-room example, the four-space list, and the sentence that the opening scene is not on the current list, and states that `corpus/viraclatvia/facts.md` is populated, with `fiction-boundaries.md` beside it. `task-opening-scene.md` matches that, including the "currently empty" lines, and treats `opening.md` as accepted. `vision.md` candidate-map row 1, and the Episode 1 contract sentence "power, dome, telescope, receiver" (`vision.md` Episode 1), rewritten to power → dish drive → receiver → antenna. The ten general decisions stay. `docs/game-design/README.md` scene-status row matches the scenes README. `docs/story/` stays untouched. `art-direction.md`, `episodes.md`, and `places.md` are outside this program's file list; P6 records them. No new scenes, Voice name, or camera choice. **Deliverables:** steering acceptance criteria 3 and 4 pass, and the Episode 1 chain sentence matches Scene 0. The generator example is consistent and flagged for the product owner. **Depends on:** P0. **Ship:** `Push: local`.

## P5 — Reference library

**Goal:** The VIRAC reference library is findable from the docs, and tracked reference text is checked before it is committed. **Scope:** a row in the root `README.md` "What's here" table; a layout mention in `AGENTS.md`; a pointer in `corpus/viraclatvia/gallery.md`; the art-reference step in `craft-scene`. Update `assets/reference/viraclatvia/README.md` so it no longer says nothing is committed and no longer requires a Git LFS decision before commit: binaries stay ignored, LFS stays off, text is what would be tracked. Before any `assets/` commit, read the tracked manifests and READMEs for `original_name`, `capture_time_riga`, `review_flags`, and `usage_note` (people in frame, tone). Those columns are present today. `.gitignore` may commit on its own. The `assets/` tree commits only after the product owner accepts that text in a public repo, or after those columns are removed. Camera binaries and `_rejected/` stay untracked. The `assets/` commit is its own subphase, not folded into the docs commit. **Deliverables:** `assets/reference/viraclatvia` appears in the root README, `AGENTS.md`, and `gallery.md`. The content check is written down with the rows that need a decision. `git status --short` shows nothing unintended once that decision is applied. **Depends on:** P2, P4. **Ship:** `Push: local`.

## P6 — Closeout

**Goal:** The evidence is re-checked, gaps are written down, and the review context is idle. **Scope:** re-run the evidence greps in findings, plus the P3 wider grep on `architecture-peer-review/SKILL.md` (`market_calculator`, `monolith`, `CALC-02`, `precedent wave`, and criterion 1's pattern); a gap table with columns Gap, Severity, Action; a deferred list for the product owner; `active_program` set back to `null` with the mirror identical; this folder's README checklist brought current. Q9 is recorded again as open. Q10 is restated as locked public, with P1 either done or a gap row. Steering criterion 8 still asks for Q10 to be listed open; record that as a supervisor gap. Also record, if still true: steering's `status.md` handoff, and dome or optical wording in `art-direction.md`, `episodes.md`, and `places.md`. **Deliverables:** gap table in this folder. Steering acceptance criteria 1–7 each pass or have a gap row. Criterion 8 is the supervisor gap above, not a reason to call Q10 open. The checklist note lists the commits, Q9 open, and Q10 locked public. **Depends on:** P1, P2, P3, P4, P5. **Ship:** `Push: local`.

## Open

Q9 (how cloud routines see the checklist) stays with the product owner. The generator name is proposed, pending the product owner's confirmation. The reference-text columns in P5 need the product owner's accept-or-remove decision before the `assets/` commit.

**Next:** `execution-peer-review`, then `phase-execution`. Execution files are `P0_EXECUTION.md` through `P6_EXECUTION.md`, each `Push: local`.
