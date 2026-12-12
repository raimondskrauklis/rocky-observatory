---
name: create-execution-plan
description: >-
  Write all per-phase execution plan files from a GENERAL_PLAN in one pass (or
  one phase when updating): README execution table, 3–6 subphases each, phase
  gates, self-contained LOOP ship gates. Use when creating execution docs from
  findings + general plan.
---

# Create Execution Plan

**Input:** findings + `general-plan.md` in a program folder.

**Output (one session, no code):** one `P<n>_EXECUTION.md` per general-plan phase + README execution table.

**Next step after full pass:** user attaches the folder + `execution-peer-review`, then `phase-execution`.

The executing agent reads **only that phase file**. If a step is not in the file, they will skip it. **Paste a full ship gate — never “follow phase-execution”.** Bugbot appears in one place only: the last file, immediately before its push.

Read consumer `.agent/manifest.json` → `hosting` and `test_commands`. If `hosting.kind` is not `github`, paste ship-gate tails **without** `gh` / Revy: `first-push` and `batch` are `git push` when a remote exists, otherwise commit-only. Lint lines must use this repo's `test_commands`; never assume a Python-specific runner. P0.0 SSOT path is `manifest.review_context.ssot` (often `.agent/review-context.json`; `.revy/` only when that integration exists).

---

## Cadence (put this in the README Push column)

| Phase | `Push:` | What the ship gate must say |
|-------|---------|-----------------------------|
| P0 | `local` | Commit. Do not push. Open next file immediately. |
| P1 | `first-push` | Commit. Push (opens PR, includes P0). Revy starts. Do **not** drain comments. Open next file. |
| P2 … last-impl−1 | `local` | Commit. Do not push. Revy is running on the PR — leave it. |
| Last impl, or last file if small program (~P3–P6) | `batch` | Commit this phase. Poll Revy idle. **Fetch all unresolved comments (including outdated). Fix what still applies to HEAD. Re-fetch once. Then one push** (fixes + unpushed work). Then WHILE on the new tip. |

Do not invent a fourth kind. Do not open the PR on P0. Do not push every phase.

**Default closeout:** fold gap + doc sync into the **last** file (`Push: batch`). Write separate Revy / doc / gap files only when the general plan already lists them (large full-stack).

---

## Every execution file must contain

1. Header: goal, **`Push:`** `local` | `first-push` | `batch`, locked decisions, out of scope, **Next** link (or **none**).
2. Subphases (3–6): **What** / **Files** / **Deliverable**. No `**Stop:**`. No open options.
   - The Deliverable is a command plus its expected result: `` `cmd` → exit 0 ``, `` `grep …` → no hits ``, or `` `cmd` → prints N < 10485760 ``. A manual Deliverable is a dated line the agent writes in the README notes (what was seen, on which build). A human Deliverable names the `human-gates.md` row.
   - "Works", "looks right", "is correct" are not Deliverables.
   - If the Deliverable discovers a command (Unity build or test), the same subphase replaces the matching `pending` row in the program's `acceptance.sh` with it.
3. P0.0 on P0 only: wire `.revy/review-context.json` + `.cursor/BUGBOT.md` (one `programs[]` entry). Set `rule_packs` from `scope` (any `apps/api/` path including tests → `platform`+`backend`; any `apps/web/` path → `platform`+`frontend`; both → all three; `apps/game-unity/` or `tools/blender/` → `[]`; `docs/**` → `[]`). List pack files on `paths[]` with `description: "rules"`. Keep `rule_packs_catalog`. Do not ask which packs. The entry lists three program docs (execution, findings, general plan) for the one Bugbot run on the last file.
4. Migration subphase: `hand-written only` + **`Pause LOOP` after this subphase** (only pause).
5. **Phase gate:** copy-paste the exact test command from the consumer manifest `test_commands` for the scope this phase changed. Always include the `"**"` entry (`scripts/check.sh`).
6. **`## LOOP ship gate`:** paste **one** block below that matches `Push:`. Fill in commit message, test paths, Next file. Keep the WHILE text verbatim. Paste the Bugbot REPEAT only on the last file, immediately before its push.

Also write: *Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.*

Global decisions are cited by ID (`D-NNN`, [`docs/decisions.md`](../../../docs/decisions.md)). Do not restate push, Bugbot, or review-context rules beyond the pasted ship gate.

---

## Ship gates — paste one per file

Shared prefix (every kind). No Bugbot here.

```text
## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own feat/<NN>-<slug> (one program = one PR, D-006)
2. Lint (use manifest test_commands for the paths this phase changed; always scripts/check.sh)
3. Phase gate above — green (run now, not remembered)
4. Commit: feat(<program-slug>): P<n> <short goal>
```

Then **exactly one** tail:

### Tail `local`

```text
5. Do not push.
6. Set the P<n> row in `docs/programs/<NN>-<slug>/README.md` to done, with the commit SHA and any measured number copied from command output.
7. Open Next immediately.
```

### Tail `first-push`

```text
5. No PR yet — skip Revy.
6. Push (opens PR; includes P0 commit). Title: feat(<program-slug>): <outcome, not "P1">. Use ship-changes **from Push onward** (already committed — do not commit again).
7. Confirm PR URL. Revy starts — do not fetch or fix comments yet.
8. Open Next immediately.
```

### Tail `batch`

```text
5. Fetch Revy first (comments from the P1 PR — include outdated / unresolved, not only Files-changed):
REPEAT until Revy status is NOT pending/in_progress/queued:
  gh pr checks <PR> 2>&1 | grep -iE 'revy|Revy' || true
  IF pending/in_progress/queued: poll again (do not push, do not ask)
END REPEAT
   gh pr view <PR> --comments
   gh api repos/<owner>/<repo>/pulls/<PR>/comments --paginate --jq '.[] | select(.user.login|test("revy";"i"))'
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
```

On the **last** file, add: clear `active_program` → `null` only after gap table has no fix-now rows. Keep `rule_packs_catalog`. The Bugbot REPEAT in the `batch` tail is the only Bugbot step in the program, and it runs immediately before that file's one push. If the general plan sets the last file to `Push: local`, paste the `local` tail and do not add a Bugbot block.

---

## Body template (not a ship gate)

```markdown
# docs/programs/<NN>-<slug>/P0_EXECUTION.md

# P0 — <title> (execution)

Phase **P0** of [`general-plan.md`](./general-plan.md). Baseline: [`findings.md`](./findings.md). **P0 only.**

**Goal:** one line.
**Push:** local

## Decisions locked for P0
- locked bullets — no options

## Out of scope for P0
- item → **P1**

## P0.0 — Program PR review context
**What:** `.revy/review-context.json` + `.cursor/BUGBOT.md`. One `programs[]` entry. `rule_packs` from scope (`apps/api/**` → `platform`+`backend`; `apps/web/**` → `platform`+`frontend`; both → all three; `apps/game-unity/**` / `tools/blender/**` / `docs/**` → `[]`). List pack files on `paths[]` (`description: "rules"`). Keep `rule_packs_catalog`. The entry lists three program docs. Do not ask which packs. Do not run Bugbot in P0.
**Files:** those two paths
**Deliverable:** `python -m json.tool .revy/review-context.json`

Example (backend-only):

```json
{
  "active_program": "<slug>",
  "programs": [
    {
      "id": "<slug>",
      "scope": ["apps/api/**"],
      "rule_packs": ["platform", "backend"],
      "paths": [
        { "path": ".revy/rules/platform.md", "description": "rules" },
        { "path": ".revy/rules/backend.md", "description": "rules" },
        { "path": "docs/programs/<NN>-<slug>/README.md", "description": "execution" },
        { "path": "docs/programs/<NN>-<slug>/findings.md", "description": "findings" },
        { "path": "docs/programs/<NN>-<slug>/general-plan.md", "description": "general plan" }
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

## P0.1 — …
**What:** … (repeat the locked decision that applies here)
**Files:** `apps/api/...`
**Deliverable:** exact command from `manifest.test_commands` for that scope

**Phase gate:** copy-paste that command

## LOOP ship gate
<paste prefix + `local` tail>
**Next:** [`P1_EXECUTION.md`](./P1_EXECUTION.md)
```

---

## README

| Phase | File | Push | Status |
|:---|:---|:---|:---|
| P0 — … | link | local | pending |
| P1 — … | link | first-push | pending |
| P2 — … | link | local | pending |
| Pn — closeout | link | batch | pending |

Linear order for `phase-execution`. If the general plan allows parallel work, still pick one order.

**Size:** 3–6 subphases per file (max 8). One phase = one commit. Split the general plan if a phase would exceed that — do not write a 12-subphase file.

**Tests:** use `manifest.test_commands` per changed scope. HTTP route/schema change → ≤3 smoke tests in that wave; else gap row `API smoke | N/A`.

---

## Last file (default closeout)

Subphases: **evidence run** → gap table → optional code fixes → platform doc grep (`| Doc | Change |`) → operator README + `active_program` null (keep `rule_packs_catalog`). **Push: batch** (paste that tail, including WHILE).

- **Evidence run** (first subphase). Deliverable: `scripts/accept.sh docs/programs/<NN>-<slug>` writes `evidence.md`. Every FAIL row becomes a gap-table row. No `pending` rows may remain. Human rows stay FAIL until the product owner's words are in `human-gates.md`; list them as blockers and do not write words for the product owner.
- **Final Deliverable:** re-run `scripts/accept.sh` after all fixes → `Result: PASS` (or only human rows failing, listed as blockers). Commit `evidence.md`. The README "close Program" box may be ticked only on PASS (`scripts/check.sh` enforces it).
- If a Revy fix after the push touches code, re-run `scripts/accept.sh` before that push and commit the new `evidence.md`.

Do not skip gap, evidence, or doc sync.

---

## Do not

- One file for all phases
- Ship gate only in README / “same as P2” / “see skill”
- `**Stop:**` or “do not start P1”
- Peer-review or implement in this session
- Extra Revy/doc/gap files unless the general plan already has them

- Deliverables without a command, expected result, or dated observation
- Restating global decisions instead of citing `D-NNN`

**Done when:** every general-plan phase has a file; every steering criterion maps to a Deliverable; every `pending` row in `acceptance.sh` is replaced by some subphase; README Push column matches headers; only the last file's ship gate has a Bugbot REPEAT, and it sits immediately before that file's push; P0 is local, P1 is first-push, last is batch.
