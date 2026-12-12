---
name: create-general-plan
description: >-
  Turn a baseline-ready findings doc into a concise, phased GENERAL plan (not
  execution). Indicates phases, goals, deliverables, dependencies — per-phase
  execution files come later. Use when the user asks for a general plan or to
  plan full implementation from findings.
---

# Create General Plan

A general plan = **phases and their goals/deliverables**. **NOT execution** (no file lists, no steps — those live in per-phase execution files, see `create-execution-plan`).

## Process

1. Read `.cursorrules` and the findings doc. It must be baseline-ready (decisions locked, contradictions resolved).
2. **Phase 0 = foundations/prerequisites** — shared-infra repairs, enums, schema, anything every later phase depends on. Schedule first; never discover mid-build.
3. Order phases **on evidence**. If cost/feasibility is unknown, put an **experiment/spike phase early**. Many phases is fine; group into **waves** if needed — never a v1/v2 split.
4. Carry findings decisions as **locked**. The only open items are calibration (numbers from experiment). Don't re-open direction.
5. Cite global decisions by ID (`D-NNN` from [`docs/decisions.md`](../../../docs/decisions.md)); do not restate workflow rules (push, Bugbot cadence, review context). Link `AGENTS.md` instead.
6. Map every steering acceptance criterion to the phase that proves it. Every `pending` row in `acceptance.sh` names the phase that replaces it with a real command.
7. One program = one branch = one PR (`D-006`). The last phase runs `scripts/accept.sh` and commits `evidence.md` (`D-013`).

## File

Default: `docs/programs/<NN>-<slug>/general-plan.md`.

The legacy `docs/<area>/<TOPIC>_GENERAL_PLAN.md` path is still valid **only** for `docs/devops/`.

## Phase format (one tight block each)

- **Goal** — one line.
- **Scope** — in / out.
- **Deliverables** — the outcomes (not the steps). Each is checkable: a command with its expected result, a dated manual observation, or the product owner's word. Name the steering criterion (`AC<n>`) it proves.
- **Depends on** — prior phase(s).

## Cross-cutting (state once as first-class, woven through every phase)

The Observatory cross-cutting concerns are: **RT-32 radio-observatory baseline** (no optical-telescope / dome drift), **Unity 6.3 LTS C#**, **Blender `bpy`** where assets are produced, **WebGL2 budgets** (quicksilver, draw calls, audio), **manifest gates** (`manifest.csv`/`manifest.json` + provenance), **offline play as a product contract**, **no client trust for competitive/financial/entitlement state**, and **no secrets in the Unity client**. Each phase ships the items that apply to it; call this out explicitly.

**Refactor / doc-sync programs:** schedule explicit **review** phase (Revy loop) and **closeout** phase (gap pass + platform doc sync + optional API smoke) after implementation — see `create-execution-plan` batch-push table. Execution files must **inline** LOOP ship gates and `REPEAT`/`WHILE` loops per phase (not a separate gates doc).

## Rules

- **Concise. Long plans are not followed by agents.** No micro-explaining, no estimates, no timelines, no scope tables.
- One paragraph per phase max. If a phase needs detail, that's the execution plan's job.
- **Sizing for `phase-execution`:** each general-plan phase should map to **one** execution file with **3–6 subphases** — if a phase would exceed that, split the general plan before writing execution docs (see `create-execution-plan`).
- End with: the single remaining open item (if any) and the next step (**`create-execution-plan`**).
