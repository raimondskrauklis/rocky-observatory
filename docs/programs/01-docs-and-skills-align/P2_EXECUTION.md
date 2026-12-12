# docs/programs/01-docs-and-skills-align/P2_EXECUTION.md

# P2 — Handoff convention (execution)

Phase **P2** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P2 only.**

**Goal:** The programs index matches the checklist file set, and `AGENTS.md` points at it.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P2

- Q3: the pollable record is the README checklist. Do not add a `status.md`.
- Programs 02–15 stay unwritten. `docs/devops/` and `docs/skills-bootstrap/` stay where they are.
- The skills catalogue and manifest skill list stay as they are.
- Steering still names `ready_for_review` and `turn: supervisor`. Do not edit steering. P6 records that if it remains.
- Do not push. Do not run Bugbot.

## Out of scope for P2

- Skill text → **P3**
- Steering edits (supervisor)

## P2.0 — Index

**What:** Rewrite `docs/programs/README.md` so the checklist in each program README is the record a routine reads. Remove `status.md` as the poll target, including the `grep` of `docs/programs/*/status.md` and the `ready_for_review` poll. The poll block becomes:

```bash
grep -n '^- \[[ x]\]' docs/programs/*/README.md
```

Keep the program index and the rule that existing `docs/devops/` and `docs/skills-bootstrap/` stay put.

**Files:** `docs/programs/README.md`

**Deliverable:** `grep -n 'docs/programs/\*/status.md' docs/programs/README.md` exits 1.

## P2.1 — This folder

**What:** This folder's README stays the checklist. Do not create `status.md`.

**Files:** `docs/programs/01-docs-and-skills-align/README.md`

**Deliverable:** `test ! -e docs/programs/01-docs-and-skills-align/status.md` exits 0.

## P2.2 — AGENTS.md pointer

**What:** Add a short Programs row in the workflow table. Link `docs/programs/README.md`. Include the poll command from P2.0. Do not add a public/private claim.

**Files:** `AGENTS.md`

**Deliverable:** `grep -n 'docs/programs/README.md' AGENTS.md` hits, and `grep -n 'docs/programs/\*/README.md' AGENTS.md` hits.

**Phase gate:**

```bash
test ! -e docs/programs/01-docs-and-skills-align/status.md
grep -n 'docs/programs/README.md' AGENTS.md
grep -n 'docs/programs/\*/README.md' AGENTS.md
if grep -n 'docs/programs/\*/status.md' docs/programs/README.md; then
  echo 'status.md is still the poll target' >&2
  exit 1
fi
if grep -n 'ready_for_review' docs/programs/README.md; then
  echo 'ready_for_review poll is still in the index' >&2
  exit 1
fi
if grep -nE 'YAML header|whose turn it is|the only file a routine|append-only log' docs/programs/README.md; then
  echo 'status.md contract section remains' >&2
  exit 1
fi
```

API smoke: N/A. No HTTP routes in this phase.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green
4. Set the P2 row in `docs/programs/01-docs-and-skills-align/README.md` to done, then commit only that README, `docs/programs/README.md`, and `AGENTS.md`: `feat(01-docs-and-skills-align): P2 handoff convention`. Do not stage `.gitignore` or `assets/`.
5. Do not push.
6. Do not edit the README after this commit. The P2 row is already done.
7. Open Next immediately.

**Next:** [P3_EXECUTION.md](./P3_EXECUTION.md)
