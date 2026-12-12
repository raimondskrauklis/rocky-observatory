---
name: phase-execution
description: >-
  Run a full execution-plan LOOP from a pointed start file or plan folder:
  implement every subphase, follow that file's ship gate, continue through all
  phases without pausing. Use when the user attaches a plan folder or execution
  file and invokes phase-execution.
---

# Phase execution (LOOP)

**Entry:** user attaches a **plan folder** or **start execution file**.

**Config:** `.agent/manifest.json` — `flows`, `hosting`, `integrations`, `test_commands`, `review_context`, `default_scope`.

Discover order from that folder’s **README execution table** (then `*_GENERAL_PLAN.md`, then glob `*EXECUTION*.md`). Run start phase through last unless the user narrows (`only P0`, `through P2`).

Announce once: files, order, Push kinds from the README, hosting kind.

---

## Rule

Read **only** the current `*_Pn_EXECUTION.md`. Do what it says. Do not substitute this skill, README, or chat history for the ship gate.

- Subphases in order. Deliverable green → next heading immediately. **Green means you ran the Deliverable command in this session and saw the expected result.** Copy measured numbers from the command output; never retype or estimate them.
- When a subphase discovers a real command (build, test), replace the matching `pending` row in the program's `acceptance.sh` in the same commit.
- Never write the product owner's words into `human-gates.md` yourself. Ask, or leave the row failing and list it as a blocker.
- **Green means you ran it.** Run the Deliverable's command in this session and compare it with the expected result. Never mark green from memory, from a previous session, or because the code "should" work. Copy measured numbers from command output into the README notes.
- When a Deliverable discovers a real command (Unity build, tests), replace the matching `pending` row in the program's `acceptance.sh` in the same commit.
- Never write the product owner's words into `human-gates.md` yourself. Ask, or list the row as a blocker.
- Then the file’s **LOOP ship gate** (commit, push kind). Run Bugbot only when that gate includes it: the last file, immediately before its push.
- Then open **Next**. Do **not** ask “Continue?”.
- **Pause** only if a subphase says **Pause LOOP** (migration) or the user scoped the run.

Not on `main` / `master`. `ship-changes` only when this file’s gate says push.

---

## Hosting

Read `hosting.kind`.

| Kind | `first-push` | `batch` |
|------|----------------|---------|
| `github` | push + `gh pr create` unless **no pr** | idle review bot → fetch comments → fix → one push |
| `none` / no remote | commit only (same as `local`) | same — do not invent GitHub |
| remote but not GitHub | `git push -u` if remote exists | `git push`; skip `gh` and Revy |

Revy fetch/WHILE only when `hosting.kind = github` and Revy (or `integrations.revy`) applies.

---

## P0.0 (always, first LOOP)

Wire review SSOT + `.cursor/BUGBOT.md` even if the file has no JSON blob.

- SSOT path from `manifest.review_context.ssot`
- One `programs[]` entry
- `rule_packs` only if the repo has a packs directory (`manifest.review_context.rule_packs`). Otherwise omit.
- Review context lists three **program** docs (execution, findings, general plan)

---

## If a file is thin (legacy)

Use this cadence only when the file has no Push kind / no ship gate:

```text
P0 local commit (no push) → P1 first-push (if hosting allows)
→ mid phases local → last: batch (fetch review bot first when GitHub+Revy)
```

Prefer fixing the execution file over improvising.

---

## Lint

Use `test_commands` from the consumer manifest for each changed scope glob. Never assume pipenv. The `"**"` entry (`scripts/check.sh`) runs on every phase.

---

## After the last file

Run `scripts/accept.sh docs/programs/<NN>-<slug>` and commit `evidence.md` (the last file normally already does this).

Chat summary: SHAs, PR URL or remote (if any), `active_program` null if the last file required it, and the `evidence.md` Result line with any FAIL rows. Tick the completed checkbox in the program folder's `README.md` checklist and link `evidence.md` next to it. Do not tick a "close Program" box unless `evidence.md` says `Result: PASS`.

**Invoke:** attach folder or file + `/phase-execution`. **no pr** skips GitHub PR even on `github`.
