# docs/programs/README.md

# Programs — global index and supervisor ↔ IDE handoff

**Status:** active from 2026-12-12 18:25 (Europe/Riga). Convention v0.1 — adjust as we learn; do not over-build it.

Every piece of planned work on *The Lost Observatory* is a **program**: one folder, a few markdown files, one state file. The supervisor (Grok Bot) and the IDE agents (Cursor / Grok Build) never talk to each other directly. They talk through these files and through git.

## The idea in four lines

- `findings.md` — what is true today (verified vs assumption) and which decisions are locked.
- `steering.md` — what we want, what is out of scope, how we know it is done.
- `prompts/NN-*.md` — one self-contained instruction per handoff. The product owner passes the file to the IDE agent: `@docs/programs/<NN>-<slug>/prompts/<file>.md`.
- `README.md` — the pollable record for the program. The `## Checklist` is the source of truth for state; routines and dashboards grep it directly.

## Program index

Two digits, then a slug. Folders are created when a program starts, not before. Existing program folders stay where they are (not moved, to keep links intact).

| # | Folder | Program | Depends on |
|:---|:---|:---|:---|
| 01 | `01-docs-and-skills-align/` | Convention, skills adapted to this repo, design docs aligned with the RT-32, media library wired in | — |
| 02 | `02-unity-greybox-slice/` | Unity 6.3 greybox slice from `docs/game-design/greybox-slice.md`: pin Unity 6000.3.x + Web build profile, then build the slice (15 slice scripts + 2 approved extras, `?smoke=1`, tone, mock beacon) | 01 |
| 03 | `03-greybox-slice/` | *Overlaps 02, which absorbed the grey-box build.* Retire or re-scope on the product owner's word (Program 02 findings Q17) | 02 |
| 04 | `04-blender-pipeline/` | `tools/blender/` scaffold, one brief run through `bpy` + `validate.py` with Opus 5.5 / Sol 6.2; baseline to compare Astra against | 01 |
| 05 | `05-asset-import/` | glTFast vs FBX decision, import presets, first asset in the grey-box at 1.0 m camera | 03, 04 |
| 06 | `06-lock-the-look/` | Finish `art-direction.md` with the VIRAC references: stylisation, dead/alive palette, quicksilver on WebGL2, budgets | 04, 05 |
| 07 | `07-lock-the-world/` | Accept Sofi's and Pluto's lines; decide camera (first-person vs low third-person); Voice name stays held unless wanted | 01 |
| 08 | `08-episode1-scenes-gdd/` | Craft scenes 3–5; turn the GDD into the buildable spec (chain, signal event, asset list, audio budget) | 03, 07 |
| 09 | `09-room-blockouts/` | Blockouts of the real spaces from the reference library (dish, small dish, capsule, tunnel, control building, console room, basement, blue room, town) — vibe, not 1:1 | 03, 06, 08 |
| 10 | `10-asset-production/` | Briefs → `bpy` → validate → provenance → import for all Episode 1 assets (Astra when on an endpoint) | 05, 06, 09 |
| 11 | `11-pluto-forms-puzzles/` | Pluto forms used in Episode 1, restoration chain logic, the crossword lock | 09 |
| 12 | `12-audio/` | Tone synthesiser from the `world.md` rules, stems inside the audio budget, voice placeholders | 08, 11 |
| 13 | `13-vertical-slice/` | Full Episode 1 playthrough, lighting states, save, Web build inside budgets, smoke mode | 10, 11, 12 |
| 14 | `14-platform-m0/` | `apps/web` shell, `apps/api` (telemetry, health, version), `web` image | 13 |
| 15 | `15-devops-m0-deploy/` | Execution files from the existing devops plan, deploy / rollback / smoke at `observatory.createit.digital/play/` behind basic auth | 14 |

Order is a proposal; the product owner reorders freely. Programs with no dependency between them (for example 02 and 04) may run in parallel.

### Programs that already existed

| Folder | What it is | State |
|:---|:---|:---|
| [`../devops/`](../devops/README.md) | DigitalOcean hosting: findings, general plan P0–P8, `operations/` specs. Naming predates this convention (`DEVOPS_FINDINGS.md`, `DEVOPS_GENERAL_PLAN.md`). Program 15 reuses it; it does not copy it. | General plan + operations done; next is `create-execution-plan` for P0–P6 |
| [`../skills-bootstrap/`](../skills-bootstrap/README.md) | Installing the agent workflow pack into this repo | Done |

## Parallel / Unindexed Folders

Wider or non-sequential folders sit alongside the numbered programs without a numeric prefix.

| Folder | What it is |
|:---|:---|
| [`agent-coordination-sandbox/`](agent-coordination-sandbox/README.md) | Learning sandbox for coordinating agents (supervisor, cloud agents, routines, local IDE agents) through repo files and git; experiments backlog E1–E5 |

## Supervisor ↔ IDE handoff protocol

### Who does what

| Actor | Role | Writes |
|:---|:---|:---|
| Supervisor (Grok Bot — chat, cloud machine, cloud agents, routines) | Research, findings, steering, prompts, review, sequencing | `findings.md`, `steering.md`, `prompts/`, `reviews/`, status updates when it is its turn |
| IDE agent (Cursor / Grok Build, local) | Builds: plans, code, assets, docs, commits | The deliverables, `general-plan.md`, `P*_EXECUTION.md`, status updates when it is its turn |
| Product owner | Decides, passes the prompt link to the IDE, approves any push | Anything; their word wins |

### Program folder

```text
docs/programs/<NN>-<slug>/
  README.md        index: what the program is, links to everything below; checklist is the pollable record
  findings.md      evidence and decisions registry          (supervisor; skill: create-findings)
  steering.md      goal, scope, locked decisions, acceptance (supervisor)
  prompts/         NN-<verb>-<object>.md, one per handoff    (supervisor)
  general-plan.md  phases                                     (IDE; skill: create-general-plan)
  P0_EXECUTION.md  one per phase                              (IDE; skill: create-execution-plan)
  acceptance.sh    steering acceptance criteria as commands  (supervisor drafts; IDE fills `pending` rows)
  human-gates.md   the product owner's quoted words for human criteria, dated
  evidence.md      generated by scripts/accept.sh; never edited by hand
  reviews/         peer-review / devil's-advocate passes
  fixes/           follow-up rounds after review or deploy; small → one file, large → its own findings/steering
  post-deploy/     only for programs that deploy
```

Create only what a program needs. A small program may have just `README.md`, `steering.md` and one prompt. A follow-up that is about the same work lives inside the parent program; a new capability gets the next number.

### `README.md` checklist — the contract

Each program's `README.md` contains a `## Checklist` split into `### IDE Agent` and `### Supervisor (Sofi & Co)`. When either side finishes a step, tick its checkbox and optionally add a 1-line note (commit SHA or blocker). The checklist is the only poll target.

### Rules

1. **Files are the contract, not chat.** A prompt carries everything the IDE agent needs (links to files, not pasted history).
2. **Prompts are immutable once handed over.** New instruction → new numbered prompt file; link it from the README notes.
3. **Every IDE run updates the README checklist.** Tick the relevant step and note the commit SHA.
4. **Verify git, not just files.** Files do not prove freshness. Compare branch and base commit with `git log -1`; if they differ, say so in the notes before continuing.
5. **No push without the product owner.** Local commits are fine. Pushing, and opening PRs, stay with the product owner (`.cursorrules`). The review context `active_program` in `.revy/review-context.json` is for Bugbot scope only; keep it in step while a LOOP runs, do not copy states into it.

6. **One program = one branch = one PR** (`feat/<NN>-<slug>`). See [D-006](../decisions.md).
7. **Decisions that outlive a program go to [`docs/decisions.md`](../decisions.md)** as `D-NNN`. Program `Q#` rows cite the D-ID instead of restating it.

### Done is measured

A ticked box only means an agent said it was done ([D-013](../decisions.md)). A program is done when `evidence.md` says so.

| Piece | What it is |
|:---|:---|
| `steering.md` acceptance criteria | Each criterion is one of three kinds: **command** (exit 0), **absent** (a grep that must print nothing), or **human** (the product owner's word). "Looks right" or "works" is not a criterion. |
| `acceptance.sh` | The same criteria as code, one line each: `check`, `absent`, `human`, or `pending` (a command that P1/P2 must discover; it always fails until filled). See [Program 01's](01-docs-and-skills-align/acceptance.sh) for an example. |
| `human-gates.md` | One line per human criterion: `- AC12: "<the product owner's words>" — product owner, YYYY-MM-DD`. Written only from the product owner's own words. No line means FAIL. |
| `scripts/accept.sh <folder>` | Runs `acceptance.sh` and rewrites `evidence.md` with Result, commit SHA, and one row per criterion. Exit 1 on any FAIL. |
| `scripts/check.sh` | Repo-wide checks (links, review-context mirror, Cyrillic, names and home paths, sensitive files, decision IDs). It is the `"**"` entry in `.agent/manifest.json` `test_commands`, so every phase gate runs it. Pre-commit hook: `git config core.hooksPath .githooks` once per clone. |

Rules:

- **Execution Deliverables are commands** with the expected result written next to them. An agent marks a Deliverable green only after running it in that session.
- **Measured numbers** (build size, timings) are printed by a command and copied into the README notes from that output, not retyped.
- **The closeout phase runs `scripts/accept.sh`** and commits `evidence.md`. Each FAIL row becomes a row in the gap table. The last checklist box links `evidence.md`.
- **A "close Program" box may be ticked only when `evidence.md` shows `Result: PASS`.** `scripts/check.sh` fails if a closed program has no `evidence.md`.
- **Reviewers re-run, not re-read.** The supervisor's close step is `scripts/accept.sh` on a fresh checkout of the branch, then a diff against the committed `evidence.md`.

### How the product owner hands over

Paste into the IDE agent: `@docs/programs/<NN>-<slug>/prompts/<file>.md`. Nothing else is required; the prompt names the files to read and the status update to make.

### How a routine or dashboard polls

Everything pollable is the checklist in one file per program:

```bash
grep -n '^- \[[ x]\]' docs/programs/*/README.md
```

Suggested routine checks (supervisor side):

- `[x] Review final changes and close Program <NN>` → review the diff against `steering.md` acceptance criteria; write the next prompt or mark done.
- Any `- [ ]` with a blocker note → surface it to the product owner.
- `- [x] Run phase-execution` with no close checkbox → ask whether the IDE session finished.
- `waiting_for_ide` note older than a day → remind the product owner that a prompt is waiting.

### What this deliberately is not

No locks, no queue service, no database, no custom CLI. If two IDE agents ever work on the same program at once, split the program, not the protocol. A wiki or dashboard can be added later as a reader of these files; the files stay the source of truth.

## Research behind this convention (2026-12-12)

Short list in [`01-docs-and-skills-align/findings.md`](01-docs-and-skills-align/findings.md) (section "Handoff research"). Sources: ai-agent-handoff protocol (TASK/SESSION/AGENTS files), the HANDOVER/SYNC single-writer pattern (DEV Community), swarm-orchestrator `status.md` for monitors, orchy's YAML-header-is-truth vault.

## Naming

- **Folder naming:** Numbered program folders use `<NN>-<short-descriptive-slug>` — short, scannable, and describing what the folder actually contains (avoid generic names like `preparation`). Wider or non-sequential folders may sit alongside them without a numeric prefix.

## Handoff (kept minimal)

No extra log files or status databases. Each program folder uses:
- `README.md` — short overview + a **simple `## Checklist`** split into `### IDE Agent` and `### Supervisor (Sofi & Co)`. When either side finishes a step, tick its checkbox and optionally add a 1-line note (e.g. commit SHA or blocker).
- `findings.md` & `steering.md` — supervisor's verified baseline and intent.
- `prompts/` — self-contained markdown prompts to pass to the IDE agent (e.g. `@docs/programs/01-docs-and-skills-align/prompts/01-create-general-plan.md`).
- IDE workflow outputs (`general-plan.md`, `reviews/`, `*_EXECUTION.md`) — written by the existing IDE skills (`create-general-plan` → `architecture-peer-review` → `create-execution-plan` → `phase-execution`).

Small programs only need `README.md` (with checklist), `steering.md`, and a prompt. Future routines or a dashboard can read every program's `README.md` checklist directly.
