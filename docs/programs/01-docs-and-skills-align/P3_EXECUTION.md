# docs/programs/01-docs-and-skills-align/P3_EXECUTION.md

# P3 — Planning skills (execution)

Phase **P3** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P3 only.**

**Goal:** Planning skills describe this repo and write program-folder files by default.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P3

- Default write path is `docs/programs/<NN>-<slug>/`. The legacy `docs/<area>/<TOPIC>_*.md` path stays valid only for `docs/devops/`.
- Skills take `steering.md` as an input beside findings.
- Drop the KP leftovers named in findings F2 and the calculator checklist in `architecture-peer-review`.
- Keep Revy and LOOP. Bugbot stays only in `create-execution-plan`, one REPEAT immediately before the last file's push. Do not put a per-commit Bugbot gate back. This program's files stay `Push: local`, so they contain no Bugbot block.
- `create-execution-plan` reads manifest `test_commands` (empty today) and maps `apps/api`, `apps/web`, `apps/game-unity`, and `tools/blender`. `rule_packs: []` for docs, Unity, and Blender.
- The skills' cross-cutting list is the one in the general plan, not lineage or EN+LV.
- Do not push.

## Out of scope for P3

- Design-doc RT-32 edits → **P4**
- `execution-peer-review`, `devils-advocate`, `post-finish-gap-pass`, `craft-scene` body (craft-scene stale lines are **P4**)
- Renaming skills or editing `.agent/skills.catalog.json`

## P3.0 — create-findings

**What:** Reword the skill for this repo: code, assets, docs, and corpus. Cite `path:line`, the Unity pin, and manifests. Replace the KP build principles with the build principles in findings. List handoff-style external research as optional. Default output is `docs/programs/<NN>-<slug>/findings.md`.

**Files:** `.cursor/skills/create-findings/SKILL.md`

**Deliverable:** criterion 1 below exits 0 on this file (no hits, or hits only inside a sentence that says "do not").

## P3.1 — create-general-plan

**What:** Default output is `general-plan.md` in the program folder. Cross-cutting list is the Observatory list in the general plan. One neutral sentence may say a program can have a review pass and a closeout. No line-count program type.

**Files:** `.cursor/skills/create-general-plan/SKILL.md`

**Deliverable:** criterion 1 below exits 0 on this file.

## P3.2 — architecture-peer-review

**What:** Replace the calculator checklist and the monolith codebase checks with Observatory checks: locked RT-32, child-scale tone, Unity C# / Blender `bpy` / WebGL2 budgets, manifest gates, and current text free of dome or optical-telescope claims. Drop `market_calculator`, `monolith`, `CALC-02`, and `precedent wave`. The default plan paths in this skill are `findings.md` and `general-plan.md` inside `docs/programs/<NN>-<slug>/`. A mention of `*_FINDINGS.md` or `*_GENERAL_PLAN.md` is allowed only in a sentence that limits that legacy path to `docs/devops/`.

**Files:** `.cursor/skills/architecture-peer-review/SKILL.md`

**Deliverable:** the wider grep in the phase gate exits 0.

## P3.3 — create-execution-plan

**What:** Default names are `general-plan.md` and `P<n>_EXECUTION.md`. Sample scope is `docs/**`, not `backend/**`. Lint and phase gates use manifest `test_commands`. Map `apps/api`, `apps/web`, `apps/game-unity`, and `tools/blender`. `rule_packs: []` when the scope is docs, Unity, or Blender. Confirm the existing rule: Bugbot is one REPEAT on the last file, immediately before its push, and is omitted when that file is `Push: local`. Do not add Bugbot to any other step.

**Files:** `.cursor/skills/create-execution-plan/SKILL.md`

**Deliverable:** criterion 1 below exits 0 on this file, and `grep -n 'review-bugbot' .cursor/skills/create-execution-plan/SKILL.md` shows that command only inside the last-file push block.

## P3.4 — phase-execution reminder

**What:** Under `## After the last file`, add one line: tick the completed checkbox in the program folder's `README.md` checklist. Do not add a Bugbot gate.

**Files:** `.cursor/skills/phase-execution/SKILL.md`

**Deliverable:** `grep -n 'README.md' .cursor/skills/phase-execution/SKILL.md` hits inside the After the last file section, and `grep -n 'review-bugbot' .cursor/skills/phase-execution/SKILL.md` exits 1.

**Phase gate:**

```bash
crit1='pipenv|pytest|ruff|DATABASE_CONNECTION|file\.py|MV names|lineage|i18n|EN\+LV'
grep -nEi "$crit1" .cursor/skills/create-findings/SKILL.md .cursor/skills/create-general-plan/SKILL.md .cursor/skills/create-execution-plan/SKILL.md \
  | grep -vi 'do not' && exit 1 || true
wide='market_calculator|monolith|CALC-02|precedent wave'
grep -nEi "$crit1|$wide" .cursor/skills/architecture-peer-review/SKILL.md \
  | grep -vi 'do not' && exit 1 || true
skills='.cursor/skills/create-findings/SKILL.md .cursor/skills/create-general-plan/SKILL.md .cursor/skills/create-execution-plan/SKILL.md .cursor/skills/architecture-peer-review/SKILL.md'
grep -nE '_FINDINGS\.md|_GENERAL_PLAN\.md|docs/<area>/' $skills | grep -vi 'docs/devops' && exit 1 || true
grep -n 'findings.md' .cursor/skills/architecture-peer-review/SKILL.md
grep -n 'general-plan.md' .cursor/skills/architecture-peer-review/SKILL.md
echo 'P3 gate clean'
```

Criterion 1 alone does not pass `architecture-peer-review/SKILL.md`. API smoke: N/A. No HTTP routes in this phase.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green
4. Set the P3 row in `docs/programs/01-docs-and-skills-align/README.md` to done, then commit only that README, `.cursor/skills/create-findings/SKILL.md`, `.cursor/skills/create-general-plan/SKILL.md`, `.cursor/skills/architecture-peer-review/SKILL.md`, `.cursor/skills/create-execution-plan/SKILL.md`, and `.cursor/skills/phase-execution/SKILL.md`: `feat(01-docs-and-skills-align): P3 planning skills`. Do not stage `.gitignore` or `assets/`.
5. Do not push.
6. Do not edit the README after this commit. The P3 row is already done.
7. Open Next immediately.

**Next:** [P4_EXECUTION.md](./P4_EXECUTION.md)
