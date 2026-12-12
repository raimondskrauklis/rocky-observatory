# Agent Coordination Sandbox

**Status:** parallel, unindexed learning sandbox — started 2026-12-12 (Europe/Riga).
**Repo:** `rocky-observatory` — **public** (confirmed by the product owner, 2026-12-12). Assume every file here is readable by anyone.

## Purpose & learning goals

The product owner wants to learn to use and coordinate agents effectively. This project is also the sandbox where we try coordination ideas in practice, one small experiment at a time, and keep only what proves useful.

Actors we coordinate:

- **Supervisor (Grok Bot)** — chat, its own cloud machine, cloud agents, scheduled routines. Researches, writes `findings.md` / `steering.md` / `prompts/`, reviews.
- **Local IDE agents (Cursor / Grok Build)** — do the heavy local building (Unity, Blender, local media) with the 5-skill workflow:
  `create-findings` → `create-general-plan` → `architecture-peer-review` → `create-execution-plan` → `phase-execution`.
- **GitHub repo + local disk** — the shared medium. The supervisor and the IDE agents never talk directly; they communicate through files and git.

Questions we want answered:

1. How to split work cleanly between supervisor, cloud agents, routines and local IDE agents.
2. What is the smallest record that lets each side know what the other did, without adding bookkeeping the IDE agents already do in their docs.
3. How much of the loop can run on a schedule without bothering the product owner with approval prompts.

## Current v1 baseline (what Program 01 is testing)

- **Folder naming:** numbered programs use `<NN>-<short-descriptive-slug>`; wider or non-sequential folders (like this one) have no numeric prefix.
- **Simple checklist:** each program's `README.md` has one `## Checklist` split into `### IDE Agent` and `### Supervisor (Sofi & Co)`. Tick the box, optionally add a one-line note (commit SHA, blocker). No `status.md`, no logs.
- **Self-contained `prompts/` files:** The product owner hands one over with `@docs/programs/<NN>-<slug>/prompts/<file>.md`.
- **5-skill IDE loop** as listed above; the IDE agents keep updating their own plan/review/execution docs as they already do.
- **No push without the product owner.** Local commits are fine.

Note: the "Programs" index in [`../README.md`](../README.md) still describes the earlier `status.md` protocol in places; the checklist approach above is the current one.

## Experiments backlog

Each experiment is small: run it alongside real program work, then add one line to the Learnings Log.

| # | Experiment | Question it answers | Done when |
|:---|:---|:---|:---|
| E1 | **GitHub-polled routine.** A scheduled supervisor routine reads the `## Checklist` sections of `docs/programs/*/README.md` from the pushed GitHub branch. | Can the supervisor notice finished IDE steps on a schedule with zero Mac approval prompts? How stale is it, given it only sees pushed commits? | One routine run reports checklist state correctly; no approval prompts triggered. |
| E2 | **Parallel workstreams.** Supervisor prepares Program N+1 (`findings.md`, `steering.md`) while the IDE agent executes Program N. First try: Program 02 while Program 01 runs. | Does parallel prep save time without conflicts or rework? Which files must each side avoid touching? | Program N+1 prep is ready by the time Program N needs review, with no conflicting edits. |
| E3 | **Cloud agent vs. local IDE boundary.** Sort task types: docs, CI, pure C# logic → candidate for cloud agents; Unity Editor, Blender, local media → local IDE. | Which jobs can go to cloud agents later, and what do they need (repo access, no Editor)? | A short table of task types → preferred actor, checked against at least one real task. |
| E4 | **Tighter review loop.** Map handoffs between supervisor review, `architecture-peer-review`, Revy and Bugbot. | Who reviews what, in which order, and where do verdicts land so nobody reviews twice? | A one-paragraph review order written down and followed once. |
| E5 | **Lightweight read-only dashboard.** A Grok Bot Page (or similar) that aggregates every program's `README.md` checklist. Start only once 3+ programs are active. | Is a view over the files worth it, or are the files enough? | A read-only view exists; the files stay the source of truth. |

Rule: add new experiments as `E6`, `E7`, …; drop ones that stop being useful rather than building process around them.

## Checklist

### Active Experiments
- [ ] E1 — GitHub-polled routine on program checklists
- [ ] E2 — Parallel workstreams (supervisor preps N+1 while IDE runs N)
- [ ] E3 — Cloud agent vs. local IDE boundary
- [ ] E4 — Tighter review loop (supervisor, peer review, Revy, Bugbot)
- [ ] E5 — Read-only dashboard / Page (after 3+ active programs)

### Learnings Log
_One line per learning: date — experiment — what we learned._

- 2026-12-12 — v1 — Dropped `status.md`; one `## Checklist` per program `README.md` is enough for now.
