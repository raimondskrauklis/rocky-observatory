# docs/programs/01-docs-and-skills-align/P1_EXECUTION.md

# P1 — Repo stays public (execution)

Phase **P1** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P1 only.**

**Goal:** The GitHub visibility lines say `rocky-observatory` stays public.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P1

- Q10 is locked: the repo stays public.
- Change only the visibility claim on the six files below.
- `AGENTS.md` has no private-repo sentence. Do not edit it in this phase.
- Leave `VPC/private DB` and "running privately behind Nginx" as they are.
- Do not push. Do not run Bugbot.

## Out of scope for P1

- Handoff index and the `AGENTS.md` Programs row → **P2**
- Private-network, private-database, and public-port wording
- Root `README.md` (it already says public)

## P1.0 — Agent-facing lines

**What:** Change "Private GitHub" to public on the Hosting line and the manifest hosting note. Leave the rest of each file.

**Files:** `.cursorrules`, `.agent/manifest.json`

**Deliverable:** `grep -n 'raimondskrauklis/rocky-observatory' .cursorrules .agent/manifest.json` shows public on each hit, and `grep -n 'Private GitHub' .cursorrules .agent/manifest.json` exits 1.

## P1.1 — DevOps visibility lines

**What:** Change the product-git visibility claim in the devops index, findings Q9, and the general-plan push line. Do not edit other uses of "private" or "public" in those files.

**Files:** `docs/devops/README.md`, `docs/devops/DEVOPS_FINDINGS.md`, `docs/devops/DEVOPS_GENERAL_PLAN.md`

**Deliverable:** the phase-gate command exits 0.

## P1.2 — Bootstrap hosting note

**What:** The hosting sentence in the skills-bootstrap index says the GitHub repo is public.

**Files:** `docs/skills-bootstrap/README.md`

**Deliverable:** `grep -n 'raimondskrauklis/rocky-observatory' docs/skills-bootstrap/README.md` shows public, and does not show private on that line.

## P1.3 — Gate

**What:** Grep the GitHub-remote sentences only.

**Files:** the six files in P1.0–P1.2

**Deliverable:** the phase gate exits 0. `git diff --name-only` for this phase does not include `AGENTS.md`.

**Phase gate:**

```bash
files='.cursorrules .agent/manifest.json docs/devops/README.md docs/devops/DEVOPS_FINDINGS.md docs/devops/DEVOPS_GENERAL_PLAN.md docs/skills-bootstrap/README.md'
grep -n 'raimondskrauklis/rocky-observatory' $files
if grep -nE 'private .*raimondskrauklis/rocky-observatory|raimondskrauklis/rocky-observatory.*private' $files; then
  echo 'visibility line still says private' >&2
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
4. Set the P1 row in `docs/programs/01-docs-and-skills-align/README.md` to done, then commit only that README, `.cursorrules`, `.agent/manifest.json`, `docs/devops/README.md`, `docs/devops/DEVOPS_FINDINGS.md`, `docs/devops/DEVOPS_GENERAL_PLAN.md`, and `docs/skills-bootstrap/README.md`: `feat(01-docs-and-skills-align): P1 repo stays public`. Do not stage `.gitignore` or `assets/`.
5. Do not push.
6. Do not edit the README after this commit. The P1 row is already done.
7. Open Next immediately.

**Next:** [P2_EXECUTION.md](./P2_EXECUTION.md)
