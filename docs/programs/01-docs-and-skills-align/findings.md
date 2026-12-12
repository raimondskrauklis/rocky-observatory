# docs/programs/01-docs-and-skills-align/findings.md

# Program 01 — Preparation: findings

**Status:** baseline for the general plan. Written by the supervisor (Grok Bot), 2026-12-12T18:25:00+02:00.
**Verified against:** the Mac checkout `~/projects/observatory`, branch `docs/readme-align` @ `425d4ac9`, with uncommitted `.gitignore` (modified) and `assets/` (untracked). Evidence was read-only (`grep -n`, `find`, `cat`) on 2026-12-12 18:0x–18:2x Europe/Riga.
**Tags:** **[V]** verified by reading the file at the cited line; **[A]** assumption or not yet read to the line.
**Line numbers drift** as soon as anyone edits. Re-grep with the patterns in *Evidence commands* before editing.

---

## Build principles (for this repo; replaces the leftover KP set)

1. **Vision v2 is the source of truth.** The ten general decisions in `docs/game-design/vision.md` change only in `vision.md` first, then downstream (`docs/game-design/README.md` "Source of truth").
2. **Offline play and Web build budgets are never traded for convenience** (`.cursorrules`, platform plan).
3. **Fact versus fiction stays visible.** A fact is sourced in `corpus/` or marked invented (`craft-scene` Step 2).
4. **Assets are code.** `bpy` script is source; `.blend`/`.glb` are outputs with a provenance record (`asset-pipeline.md`).
5. **Reference photos are vibe, not 1:1.** The product owner, voice call: "we don't need this one-to-one precise visualization… it's just a vibe." The library is for the art director's eye and for briefs; nothing is traced.
6. **Small, reviewable, reversible changes; no secrets in the client** (`.cursorrules` Collaboration).
7. **Do not copy kp-platform rules, Pipenv commands or GitHub/Revy assumptions blindly** (`.cursorrules` line 7 — **[V]** quoted from the file; Revy itself *is* valid here, see F3).

---

## Terminology

| Term | Meaning |
|:---|:---|
| Program | One folder under `docs/programs/<NN>-<slug>/` with `README.md checklist`, `steering.md`, `findings.md`, `prompts/` |
| Supervisor | Grok Bot (chat, cloud machine, cloud agents, routines) |
| IDE agent | Cursor / Grok Build running locally on the Mac |
| Handoff | A prompt file passed to the IDE agent + the `README.md checklist` log row it writes back |
| RT-32 | The 32 m radio dish at VIRAC, Irbene — the Episode 1 instrument (Scene 0, accepted) |

---

## What exists vs genuinely new

| Item | State | Tag |
|:---|:---|:---|
| `docs/programs/` | Did not exist before this scaffold (`ls docs/programs` → "No such file") | [V] |
| Existing program-like folders | `docs/devops/` (`DEVOPS_FINDINGS.md`, `DEVOPS_GENERAL_PLAN.md`, `operations/`), `docs/skills-bootstrap/` (`SKILLS_BOOTSTRAP_*`) — naming differs from the new convention; leave in place | [V] |
| Planning skills | `create-findings`, `create-general-plan`, `create-execution-plan`, `architecture-peer-review`, `execution-peer-review`, `devils-advocate`, `post-finish-gap-pass` installed from a sibling pack (`.agent/manifest.json` `pack_source` → `../agent-workflow`) | [V] |
| Repo-native skill | `craft-scene` (+ `task-opening-scene.md`) — creative-producer workflow | [V] |
| Agent config | `.agent/manifest.json` (`default_scope: ["docs/**"]`, `test_commands: {}`), `.agent/review-context.json` and `.revy/review-context.json` (`active_program: null`), `.cursor/BUGBOT.md` ("Active program: none (idle)") | [V] |
| Episode 1 design | Scenes 0–2 accepted; 3–5 not started; crafting paused after Scene 2 (`docs/game-design/episode-01/scenes/README.md`) | [V] |
| VIRAC corpus | Populated (`corpus/viraclatvia/{README,facts,fiction-boundaries,gallery,diagrams}.md` exist) | [V] files exist; [A] "facts.md is populated" — README says "VIRAC (Latvia) is populated" |
| Media library | `assets/reference/viraclatvia/`: 13 scene folders, per-folder `README.md`, `manifest.csv` + `manifest.json` (83 rows), `_rejected/` | [V] |
| Pending git state | `.gitignore` modified (ignores HEIC/MOV/MP4/JPG/PNG/WAV/M4A and `_rejected/` under `assets/reference/`); `assets/` untracked; nothing committed | [V] |
| Unity / Blender | `apps/game-unity/` is folder scaffold only; no `tools/blender/` | [V] |

---

## Catalog — workstreams of this program

| # | Workstream | Why | Evidence |
|:---|:---|:---|:---|
| A | Handoff convention | No place for supervisor ↔ IDE communication; chat is lossy | *Handoff research*; scaffold in `docs/programs/` |
| B | Planning skills fit this repo | Three skills still describe KP (DB, Pipenv, i18n, `docs/<area>/` paths) | F2 table |
| C | Design docs agree with the RT-32 | Scene 0 replaced dome + optical telescope; body text still describes them | F1 table |
| D | Media library wired in | Library exists but no doc points to it | F4 |
| E | Repo hygiene | Uncommitted work; public/private mismatch; review scope too narrow for this program | F3, F5 |

---

## Findings

### F1 — Stale optical-telescope / dome / "empty facts" text **[V]**

Scene 0 (accepted) fixed the instrument as the RT-32 dish. `GDD.md:49` already says so, but most of the body was not rewritten.

| File:line | Snippet (trimmed) | Disposition |
|:---|:---|:---|
| `docs/game-design/episode-01/GDD.md:40–41` | "→ stair to the dome" / "Dome  Telescope on its mount, dome shutter closed, control desk" | Replace the "Dome" space with the RT-32 spaces defined in scenes 0–2 |
| `GDD.md:49` | "**Superseded in part by Scene 0 (accepted).** VIRAC is a radio dish; there is no dome or optical telescope. The chain becomes **power → dish drive → receiver → antenna**…" | Keep; it is the anchor |
| `GDD.md:60` | "the dome crank is visible from the start but unreachable in the dark; the telescope is visible but meaningless with the shutter closed…" | Rewrite to the dish-drive version of the gentle ordering |
| `GDD.md:68` | "Shadows move when the dome opens" | Rewrite (dish / gallery light) |
| `GDD.md:86` | "The dome lights respond faintly." | Rewrite or mark TBD (scene 4, Program 08) |
| `GDD.md:124` | "Strings / Dome" row (audio plan) | Re-map to a real space |
| `GDD.md:138` | "…stair, dome ring segment, dome shutter segment, path, gate, ground" | Replace with RT-32 environment modules |
| `GDD.md:140` | "Hero props: Telescope tube" row | Replace (dish part / generator / console — see Q7 note) |
| `GDD.md:172` | "Whether the dome opens before or after the telescope gets its Lens…" | Drop or restate for the dish |
| `docs/game-design/roadmap.md:106` | "One Astra brief: the telescope tube (hero prop) from `episode-01/GDD.md`." | Replace with an RT-32-era hero prop |
| `roadmap.md:126` | "The telescope tube sits in the grey-box room from Phase 2…" | Same |
| `docs/game-design/asset-pipeline.md:40,42,46,61,108,111,112` | `hero_telescope` used as the worked example (brief/script/manifest names, JSON record) | Rename the example asset consistently |
| `asset-pipeline.md:65` | "Silhouette: Long tube, counterweight, fork mount." | Rewrite for the new example |
| `.cursor/skills/craft-scene/SKILL.md:23` | "Let's design the dome room" (example trigger) | Replace example |
| `craft-scene/SKILL.md:144–145` | "2. **Ground floor** — … stair to dome" / "3. **Dome** — telescope on mount, dome shutter, control desk" | Replace the four-space list with the scenes README map |
| `craft-scene/SKILL.md:176` | "`corpus/viraclatvia/facts.md` — real facts for Episode 1 (populate as needed)" | Say populated; point to `fiction-boundaries.md` |
| `corpus/viraclatvia/gallery.md` (lines 11, 14, 15, 23–26) | Source table and photo wish-list mention RT-32; line 11 "2015 mirror reconstruction" is **real VIRAC history, not stale** | Keep; add pointer to `assets/reference/viraclatvia/` (F4) |

Seen in the earlier full read but **line not captured [A — IDE must grep]**:

- `docs/game-design/vision.md` candidate episode map row 1: "A small abandoned optical observatory | Power, dome, telescope, an old receiver | Dark and light; counting; patterns repeat". The map is labelled "Not fixed", so this is a table row, not one of the ten general decisions (Q7).
- `.cursor/skills/craft-scene/task-opening-scene.md`: says `facts.md` and `fiction-boundaries.md` are "currently empty", and the skill body says the opening scene "is not on the current scene list" although `opening.md` is accepted.
- `docs/game-design/README.md` status of the scenes row ("Opening scene not started") versus scenes README ("Accepted").

### F2 — Leftover KP / Python / DB / lineage / i18n lines in planning skills **[V]**

| File:line | Snippet (trimmed) | Why it does not fit | Disposition |
|:---|:---|:---|:---|
| `create-findings/SKILL.md:4` | "…against the real codebase, DB, and docs…" | No DB in this project yet | Reword: code, assets, docs, corpus |
| `create-findings/SKILL.md:21` | "**codebase + DB (`docs/DATABASE_CONNECTION_GUIDE.md`) + relevant docs**… Cite `file.py:line`, migrations, MV names." | File does not exist here; no migrations/MVs | Cite `path:line`, Unity version pin, `manifest.*` |
| `create-findings/SKILL.md:24` | "real data only / **no fallbacks/imputation**; … **lineage/transparency**…" | KP analytics principles | Replace with *Build principles* above |
| `create-findings/SKILL.md:29` | "`docs/<area>/<TOPIC>_FINDINGS.md`" | Old path convention | `docs/programs/<NN>-<slug>/findings.md` (+ legacy path still accepted for `docs/devops/`) |
| `create-findings/SKILL.md:31` | "Use `docs/<area>/<topic>/` + `README.md` when…" | Same | Program folder is now the default |
| `create-general-plan/SKILL.md:23` | "`docs/<area>/<TOPIC>_GENERAL_PLAN.md`" | Same | `general-plan.md` in program folder |
| `create-general-plan/SKILL.md:34` | "**Lineage/explainability, coverage + exclusion surfacing, visualization, i18n (EN+LV), unit tests**…" | KP product cross-cutting list | Observatory list (steering) |
| `create-general-plan/SKILL.md:36` | "**Refactor / line-count programs:** schedule explicit **review** phase (Revy loop)…" | KP refactor programs | Keep one neutral sentence about review/closeout phases, drop "line-count" |
| `create-execution-plan/SKILL.md:12,14` | "findings + `*_GENERAL_PLAN.md`… one `*_Pn_EXECUTION.md`" | Filenames | `general-plan.md` / `P<n>_EXECUTION.md` |
| `create-execution-plan/SKILL.md:43` | "`rule_packs` … any `backend/` path → platform+backend; any `frontend/` → …" | No `backend/` or `frontend/` dirs; code is `apps/api`, `apps/web`, `apps/game-unity`, `tools/blender` | Map new scopes; `[]` for docs/Unity/Blender |
| `create-execution-plan/SKILL.md:45,171,173` | "copy-paste pytest / npm", "`cd backend && pipenv run pytest …`" | `.cursorrules`: "Do not copy kp-platform rules, Pipenv commands" | Use manifest `test_commands` (empty today) |
| `create-execution-plan/SKILL.md:63` | "Lint (from backend/: `pipenv run ruff check --fix .` …)" | Same | Same |
| `create-execution-plan/SKILL.md:139,149–153,170` | `python -m json.tool`, sample `"scope": ["backend/**"]`, `backend/...` | Sample content | Use `docs/**` sample; `python3 -m json.tool` is fine only if Python exists (**[A]**) |

**Not leftovers — keep:** Revy / Bugbot / LOOP / ship gates (`create-execution-plan:29–31, 97–108`; `phase-execution`; `ship-changes`). This repo has `hosting.kind = github`, `integrations.revy: true` (`.agent/manifest.json`), and `AGENTS.md` keeps local Bugbot (since 2026-12-12: once per program, immediately before the last push — D-008). Only the *backend/frontend rule-pack mapping* and *pipenv/pytest* lines are foreign.

### F3 — Review scope **[V]**

`AGENTS.md`: "**Scope:** manifest default is `docs/**` until application trees exist. Widen in `.revy/review-context.json` `programs[].scope`…". Program 01 edits `.cursor/skills/**`, `corpus/**`, `assets/**` (READMEs, manifests), `AGENTS.md`, `README.md`, `.agent/**`, `.revy/**` — outside `docs/**`. P0.0 (wire the review context, one `programs[]` entry, `rule_packs: []`) must widen scope for this program and set `active_program` back to `null` at the end.

### F4 — Media library is not referenced from anywhere **[A → V by grep]**

`assets/README.md`, `assets/reference/README.md`, `assets/reference/viraclatvia/README.md` and `manifest.*` exist **[V]**. The root `README.md` "What's here" table has no `assets/` row **[V — read in full]**; `AGENTS.md` "Planned layout" has no `assets/` **[V]**; `corpus/viraclatvia/gallery.md` has no pointer **[A — not grepped for "assets/reference"; IDE to confirm]**. `.gitattributes` sends `*.jpg` and `*.mov` to Git LFS, not `*.heic`, and Git LFS is not installed on the Mac **[V earlier session]**; moot while media is ignored by `.gitignore`.

### F5 — Repo visibility mismatch **[V]**

Root `README.md` ("Why this repo exists") says "The repo is public so that…". `.cursorrules` ("Hosting"), `AGENTS.md` and `docs/devops/DEVOPS_FINDINGS.md` Q9 say **private** GitHub `raimondskrauklis/rocky-observatory`. The product owner said all plans "will be public under /docs/". Matters before any push: `assets/reference/**/manifest.*` and READMEs are *tracked* and carry original file names, capture times and tone-review notes; camera binaries are ignored. EXIF/GPS of tracked files was not inspected **[A]** (tracked files are text).

---

## Handoff research (web, 2026-12-12)

Lightweight, file-native patterns found; what we adopted:

| Source | Pattern | Adopted as |
|:---|:---|:---|
| ai-agent-handoff `docs/protocol.md` (github.com/krivonosoff161/ai-agent-handoff) | "Files are the contract": `TASK.md` (A → B brief) + `SESSION.md` (live state + return block) + `AGENTS.md` (rules). Cost is O(brief), not O(history). Explicitly **no locking or freshness guarantee — verify git state** | Prompts as briefs, `README.md checklist` log as return block, `branch` + `base_commit` in the header, rule 5 |
| "HANDOVER + SYNC: multi-agent coordination without a central scheduler" (dev.to/amanbhandari) | Single-writer, append-only handover file; per-agent sections for intent; writers never edit history, corrections are new entries | Turn-based single writer; append-only log (rules 2–3) |
| swarm-orchestrator skill (kodelyth-ecc) | Per-task `task.md` + `handoff.md` + `README.md checklist` — "running / completed / failed marker for monitoring scripts and the future dashboard" | A tiny `README.md checklist` per program that scripts can grep |
| orchy vault (github.com/aboglioli/orchy), agent-tasks, TICK.md | YAML header is what counts (`status: in_progress`, timestamps); tasks as markdown with front matter | YAML header with a six-value state machine |

Not adopted (overengineering for now): task databases, MCP coordination servers, lock files, per-agent roster files, event logs per machine, claim/lease timestamps. Revisit only if two IDE agents ever need to work on one program simultaneously.

---

## Edge cases

- **The skill is both the tool and the thing being fixed.** Prompt 01 tells the IDE agent which lines of `create-general-plan` to override until the adapted skill lands.
- **Edits shift line numbers.** Findings cite lines at `425d4ac9`; every edit task re-greps first.
- **GDD edit must not invent scenes 3–5.** The chain beyond Scene 2 is uncrafted (scenes README: "Not started"); text derived from the dome must become *TBD — Program 08*, not a new design.
- **Locked decisions in `vision.md`.** Only the non-decision candidate-map row may change here.
- **Uncommitted media work** shares the working tree with docs edits; commits must be separate (docs vs reference library).
- **Cloud visibility.** Routines on Grok Bot's cloud machine see nothing until pushed (Q9).

---

## Decisions registry

| Q# | Question | Status | Resolution |
|:---|:---|:---|:---|
| Q1 | Where do programs live? | **locked** | `docs/programs/<NN>-<slug>/` — the product owner: "some universal home for global things; later each program has its own folder". |
| Q2 | Name of Program 01 | **locked** | `01-docs-and-skills-align` (product owner: "preparation or something — you decide"). |
| Q3 | File set per program | **locked (v0.1)** | `findings.md`, `steering.md`, `prompts/`, `README.md checklist` (+ `general-plan.md`, `P*_EXECUTION.md` by the IDE). The product owner wanted prompts "in md files in repo", IDE "adds what is done". |
| Q4 | Move `docs/devops/` and `docs/skills-bootstrap/`? | **locked: no** | Listed in the index; naming legacy accepted. |
| Q5 | Skill paths | **locked** | Skills read/write `docs/programs/<NN>-<slug>/{findings,steering,general-plan}.md` and `P<n>_EXECUTION.md`; the legacy `docs/<area>/<TOPIC>_*.md` path stays valid for `docs/devops/` only. |
| Q6 | Cross-cutting list for Observatory programs | **locked for 01** | See steering. Replaces lineage/i18n/visualization. |
| Q7 | Edit the candidate-episode-map row 1 in `vision.md`? | **locked: yes, that row only** | Ten general decisions untouched. Hero-prop replacement for `telescope tube` / `hero_telescope`: IDE proposes one RT-32-era example (suggest the generator from Scene 1 / grey-box) and flags it for the product owner. |
| Q8 | How far may the GDD be rewritten? | **locked** | Only what Scenes 0–2 and Scene 0's note already settle; beyond that write *TBD — Program 08*. |
| Q9 | How do cloud routines see `README.md checklist`? | **open (product owner)** | Options: (a) the product owner pushes status commits; (b) routine asks for a Mac read (needs approval each time). Until decided, supervisor reads on request. |
| Q10 | Is the repo public or private? | **LOCKED: stays public (confirmed 2026-12-12)** | `rocky-observatory` stays public. Align `.cursorrules` (Hosting, line 31), `AGENTS.md`, and `docs/devops/` (`README.md:65`, `DEVOPS_FINDINGS.md` Q9 line 106) from "private" to public. Root `README.md` already says public. Because the repo is public, check tracked `assets/reference/**` manifests and READMEs for anything not meant to be public (capture times, original names, tone-review notes) before the first push. |
| Q11 | Commit the pending `.gitignore` + `assets/`? | **proposed → locked by steering** | Local commit, separate from docs commits, no push. The product owner already asked for the ignore rules ("put also gitignore for media files"). |
| Q12 | Review context for this program | **locked** | One `programs[]` entry, scope widened beyond `docs/**` as in F3, `rule_packs: []`; Revy/Bugbot kept; `active_program` → `null` at closeout. |

---

## Parking lot

- Phase-0 prerequisites: Q10 is now locked (public, 2026-12-12) — alignment still to be planned; Q9 before routines.
- Later programs, not this one: Unity pin (02), Blender scaffold (04), Astra vs Opus/Sol comparison (04/10).
- Possible follow-up: a `docs/programs/_template/` folder once two programs exist (do not pre-build).
- Whether `phase-execution` should write `README.md checklist` itself (nice, not needed yet).

## Devil's advocate

- *Four files per program is bureaucracy for a solo project.* Mitigation: small programs may have only `steering.md` + `README.md checklist` + one prompt; findings are skipped when nothing needs verifying.
- *The IDE agent forgets to update `README.md checklist`.* Mitigation: the prompt's last step; the routine flags `in_progress` older than ~6 h and `waiting_for_ide` older than a day.
- *Two sources of "active program"* (`review-context.json` vs `README.md checklist`). Mitigation: rule 6 — review context is Bugbot scope only.
- *Rewriting the GDD could erase intent.* Mitigation: Q8; the product owner reviews the diff.
- *Local-only state is invisible to the cloud.* Mitigation: Q9, explicit.

## Verification (pass/fail)

See acceptance criteria in [steering.md](steering.md). Evidence commands to re-run:

```bash
grep -nEi 'dome|optical|telescope tube|hero_telescope|fork mount|currently empty|populate as needed' \
  docs/game-design/episode-01/GDD.md docs/game-design/roadmap.md docs/game-design/asset-pipeline.md \
  .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md docs/game-design/vision.md
grep -nEi 'pipenv|pytest|ruff|DATABASE|\.py|MV names|lineage|i18n|docs/<area>|_FINDINGS|_GENERAL_PLAN|_EXECUTION|backend/|frontend/' \
  .cursor/skills/create-findings/SKILL.md .cursor/skills/create-general-plan/SKILL.md .cursor/skills/create-execution-plan/SKILL.md
grep -n 'assets/reference' README.md AGENTS.md corpus/viraclatvia/gallery.md
```

## References

`AGENTS.md`, `.cursorrules`, `.agent/manifest.json`, `.revy/review-context.json`, `.cursor/BUGBOT.md`, `docs/game-design/{README,roadmap,vision,asset-pipeline,greybox-slice}.md`, `docs/game-design/episode-01/{GDD.md,scenes/README.md}`, `corpus/viraclatvia/gallery.md`, `assets/README.md`, `assets/reference/viraclatvia/manifest.json`, [../README.md](../README.md).

## Additional IDE Workflow Skills Audit (verified 2026-12-12)

Full IDE workflow sequence confirmed by user:
`create-findings` → `create-general-plan` → `architecture-peer-review` → `create-execution-plan` → `phase-execution`.

- **`.cursor/skills/architecture-peer-review/SKILL.md` (verified — needs adaptation):**
  - Line 62: KP example path `docs/utils/line-count-review/calculators/market_calculator/`.
  - Lines 147, 150–151: KP calculator-refactor references (`monolith`, `precedent wave`, `W3 price/`, `dispatch maps`, `stub metadata`).
  - Lines 184–203 (`## General-plan contract checklist`): entire table is KP calculator-monolith checks (`CALC-02/03`, `_legacy` delegation, `*_peer_resolver`, SQL + verdict co-located, delete monolith phase, calculator test floor, pytest paths). Replace with Observatory checks (locked VIRAC RT-32 / child-lens tone parity, Unity C# / Blender `bpy` / WebGL2 budget checks, `.agent/manifest.json` gates, no stale dome/optical references).
  - Lines 206–213 (`## Codebase verification`): monolith LOC/dispatch map, `price/`/`network/`, `import the calculator class`.
- **`.cursor/skills/phase-execution/SKILL.md` (verified — already clean & manifest-driven):**
  - Already reads `.agent/manifest.json`, never assumes pipenv, and discovers order from the program folder's `README.md`.
  - Optional tiny update: under `## After the last file` (line 90–94), remind the agent to tick its completed checkbox in the program folder's `README.md` checklist.
