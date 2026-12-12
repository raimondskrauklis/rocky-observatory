# Decisions

One registry for decisions that outlive a single program. Programs cite these IDs (`D-012`) instead of restating the rule.

**Rules**

- IDs are permanent. Never renumber or reuse one.
- To change a decision, add a new row and set the old row's status to `superseded by D-NNN`. Do not edit the old resolution.
- A row is `locked` only on the product owner's word or a merged doc that already says so. Cite the source.
- Program-only questions keep their local `Q#` in that program's `findings.md`. Promote a `Q#` here when a later program depends on it.
- Game-design rules stay in [`game-design/vision.md`](game-design/vision.md) § General decisions. This file links to them; it does not copy them.
- `scripts/check.sh` fails if an ID appears twice.

Status values: `locked`, `open` (with owner), `superseded by D-NNN`.

## Platform and repo

| ID | Decision | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-001 | The repo stays **public** (`raimondskrauklis/rocky-observatory`). Treat everything committed as published. | locked | 2026-12-12 | 01 Q10 |
| D-002 | Priority when goals conflict: capacity > foundation > game. | locked | — | `.cursorrules` |
| D-003 | Launch stack follows the v2.1 base plan: one production-named Droplet behind basic auth; Compose runs `web`, `api`, `redis`; profiles `identity` and `jobs` stay off until a named consumer exists. No Terraform or Kubernetes. | locked | — | `.cursorrules`, `AGENTS.md` |
| D-004 | Offline play is a product contract. No secrets in the Unity client. Never trust client-submitted competitive, financial, or entitlement state. | locked | — | `.cursorrules` |

## Workflow

| ID | Decision | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-005 | Programs live in `docs/programs/<NN>-<slug>/`. `docs/devops/` and `docs/skills-bootstrap/` keep their legacy names and are not moved. | locked | 2026-12-12 | 01 Q1, Q4, Q5 |
| D-006 | **One program = one branch = one PR.** Exception already in flight: Programs 01 and 02 share [PR #2](https://github.com/raimondskrauklis/rocky-observatory/pull/2). | locked | 2026-12-12 | product owner |
| D-007 | Push only on the product owner's word. Never push while Revy is `pending`, `in_progress`, or `queued`. Do not open a PR unless asked. | locked | — | `.cursorrules` |
| D-008 | Bugbot runs **once per program**, immediately before that program's last push. Not before each commit. | locked | 2026-12-12 | `AGENTS.md` |
| D-009 | Numbered programs get the full path: findings → steering → general plan → peer review → execution files → closeout. Ad-hoc work gets a README checklist only. | locked | 2026-12-12 | product owner |
| D-010 | Roles stay as they are: supervisor (findings, steering, prompts), IDE agent (plans, code), product owner (decides). Peer reviews run in a fresh agent. | locked | 2026-12-12 | product owner |
| D-011 | Two kinds of rule files, kept apart. **Workflow** rules: `AGENTS.md`, `.cursorrules`. **Code** rules (patterns, do and don't per stack): `.revy/rules/*.md` packs. Explicit code packs are written when FastAPI and PostgreSQL land. Program docs link to rules; they do not restate them. | locked | 2026-12-12 | product owner |
| D-012 | This file is the global decision registry. | locked | 2026-12-12 | product owner |
| D-013 | **"Done" is measured, not ticked.** Every acceptance criterion is a command with an expected result, a dated manual observation, or the product owner's quoted word. Closeout writes `evidence.md` (command, expected, actual, commit SHA), and a checklist tick must link to it. Details: [`programs/README.md`](programs/README.md#done-is-measured). | locked | 2026-12-12 | product owner |
| D-014 | `scripts/check.sh` is the repo-wide check. It runs as the pre-commit hook and is the `"**"` entry in `.agent/manifest.json` `test_commands`, so every phase gate includes it. | locked | 2026-12-12 | product owner |

## Public-repo hygiene

| ID | Decision | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-015 | No personal names or home-directory paths in tracked files. Refer to "the product owner". Paths are repo-relative or `~/projects/...`. | locked | 2026-12-12 | product owner |
| D-016 | Reference media: only text `README.md` files are tracked under `assets/reference/`. Camera files and `manifest.csv` / `manifest.json` stay local (they carry file names, capture times, and people-in-frame flags). | locked | 2026-12-12 | 01 Q10, `.gitignore` |
| D-017 | No Cyrillic and no Soviet propaganda on screen. No Cyrillic in repo files either, except `corpus/`, which may quote original names as research facts. Places are broken, not ruined; the tone is child-lens wonder, slightly spooky, never grim. | locked | — | `corpus/viraclatvia/fiction-boundaries.md`, `game-design/world.md` |

## Game

| ID | Decision | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-018 | The ten general decisions in [`vision.md`](game-design/vision.md) are the game-level source of truth. | locked | — | `vision.md` |
| D-019 | Episode 1 is an **RT-32 radio observatory**. No optical telescope, dome, or fork mount. | locked | 2026-12-12 | 01 Q6, Q7 |
| D-020 | The generator is a set piece, not a hero prop. Episode 1 hero props are TBD (Program 08). | locked | 2026-12-12 | 01 Q7; GDD fix in 01 pass 3 |
| D-021 | **Keep Pluto simple and readable.** Pluto's charm is the product: spend effort on how Pluto follows and reacts, not on the systems around it. | locked | 2026-12-12 | product owner |

## Unity

| ID | Decision | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-022 | Unity 6000.3.x LTS. The exact patch is whatever `ProjectSettings/ProjectVersion.txt` records. | locked | 2026-12-12 | 02 Q2 |
| D-023 | URP first. Fall back to Built-in only if URP breaks the WebGL build or the budget, and log why. | locked | 2026-12-12 | 02 Q3 |
| D-024 | Web build: WebGL2 (no WebGPU), wasm32, threading off, Brotli, Managed Stripping High, heap 2048, no LTO for dev builds. Budget: < 10 MB compressed; investigate anything > 5 MB. Record the size after every build phase, not only at the end. | locked | 2026-12-12 | 02 Q4 |
| D-025 | Scenes are generated by editor code (`GreyboxSceneBuilder`). Hand-written scene YAML is not allowed. | locked | 2026-12-12 | 02 Q12 |
| D-026 | Program 02 builds the full crafted slice from its general plan. There is no separate throwaway prototype first. | locked | 2026-12-12 | product owner |
| D-027 | The grey-box camera is first-person at 1.0 m, on a swappable rig. The real camera choice belongs to Program 07. | locked | 2026-12-12 | 02 Q15 |

## Open

| ID | Question | Status | Since | Source |
|:---|:---|:---|:---|:---|
| D-028 | Who installs Unity Hub and a 6000.3.x editor with WebGL Build Support? Blocks Program 02 P0. | open — product owner | 2026-12-12 | 02 Q1 |
| D-029 | One "click to look around" hint on first load, or a silent pointer lock? | open — product owner | 2026-12-12 | 02 Q11 |
| D-030 | Retire index row 03 (`03-greybox-slice`), now covered by Program 02? | open — product owner | 2026-12-12 | 02 Q17 |
| D-031 | Feel gate: the product owner plays the grey-box and says whether dark → light reads as wonder with a hint of spooky. Blocks closing Program 02. | open — product owner | 2026-12-12 | 02 Q20 |
| D-032 | How do cloud routines read README checklists: status commits pushed by the product owner, or a Mac read on request? | open — product owner | 2026-12-12 | 01 Q9 |
