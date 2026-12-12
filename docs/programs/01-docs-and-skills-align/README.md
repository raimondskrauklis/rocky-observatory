# Program 01 — Docs & Skills Alignment

Aligns stale optical-telescope/dome references in design docs with the locked VIRAC RT-32 radio-observatory baseline (`docs/game-design/vision.md` v2), adapts the repo's `.cursor/skills/` workflow templates from KP/Python leftovers to Unity C# + Blender `bpy`, and establishes the `docs/programs/` convention.

## Files
- [findings.md](./findings.md) — verified line-level citations of stale doc lines and skill leftovers
- [steering.md](./steering.md) — goal, scope, locked decisions, tasks, and acceptance criteria
- [general-plan.md](./general-plan.md) — phases P0–P6
- [prompts/01-create-general-plan.md](./prompts/01-create-general-plan.md) — initial IDE agent prompt

## Execution

Linear order for `phase-execution`. Every phase is `Push: local` because this program does not push. The last file has no Bugbot block.

| Phase | File | Push | Status |
|:---|:---|:---|:---|
| P0 — Review context | [P0_EXECUTION.md](./P0_EXECUTION.md) | local | done |
| P1 — Repo stays public | [P1_EXECUTION.md](./P1_EXECUTION.md) | local | done |
| P2 — Handoff convention | [P2_EXECUTION.md](./P2_EXECUTION.md) | local | done |
| P3 — Planning skills | [P3_EXECUTION.md](./P3_EXECUTION.md) | local | done |
| P4 — Design docs match the RT-32 | [P4_EXECUTION.md](./P4_EXECUTION.md) | local | done |
- Hero-prop example is the Scene 1 generator, pending confirm.
| P5 — Reference library | [P5_EXECUTION.md](./P5_EXECUTION.md) | local | pending |
| P6 — Closeout | [P6_EXECUTION.md](./P6_EXECUTION.md) | local | pending |

## Checklist

### IDE Agent
- [x] Draft `general-plan.md` (`create-general-plan`)
- [x] Run `architecture-peer-review` (pass with `BLOCK: no`)
- [x] Draft execution plan(s) (`create-execution-plan`)
- [ ] Run `phase-execution` (no Bugbot; this program does not push)
- **Notes / what's done:** 2026-12-12 — `general-plan.md` drafted (P0 review context through P5 closeout). Open: Q9, Q10. Hero-prop example proposed: Scene 1 generator, pending confirm.
- **Notes / what's done:** 2026-12-12 — architecture peer review pass 1 BLOCK yes (Q10 still open in the plan; no public-alignment task; reference-text check unowned; Bugbot scope omits `docs/**` and `.cursorrules`). Pass: `reviews/architecture-peer-review/pass-01-2026-12-12.md`.
- **Notes / what's done:** 2026-12-12 — plan updated from pass 1. Q10 locked public (P1). P0 scope includes `docs/**` and `.cursorrules`. P5 checks reference text before any `assets/` commit. Peer-review checkbox stays open until a pass with BLOCK no.
- **Notes / what's done:** 2026-12-12 — pass 2 BLOCK no. Pass: `reviews/architecture-peer-review/pass-02-2026-12-12.md`.
- **Notes / what's done:** 2026-12-12 — pass 2 medium applied: P3 and P6 gates also grep `market_calculator`, `monolith`, `CALC-02`, and `precedent wave`. P1 greps the GitHub-remote sentences, not every "private".
- **Notes / what's done:** 2026-12-12 — execution files `P0_EXECUTION.md` through `P6_EXECUTION.md`. All `Push: local`. No Bugbot block. P5 commits `.gitignore` alone and leaves `assets/` untracked.
- **Notes / what's done:** 2026-12-12 — execution review pass 1 highs applied. P5 commits `assets/reference/viraclatvia/README.md` and still leaves the manifests untracked. P6 keeps the one `programs[]` entry and only clears `active_program`.
- **Notes / what's done:** 2026-12-12 — pass 2 does not block phase-execution. P0's idle grep now matches `**Active program:** none`. Each phase marks its execution row done before the commit.
- **Notes / what's done:** 2026-12-12 — Bugbot removed from every skill except one step in `create-execution-plan`: immediately before the last file's push. `AGENTS.md` default gate matches. This program stays `Push: local`, so it does not run Bugbot.

### Supervisor (Sofi & Co)
- [x] Draft `findings.md` and `steering.md`
- [x] Write initial IDE prompt (`prompts/01-create-general-plan.md`)
- [x] Review `general-plan.md` (2026-12-12) — covered; gaps: Q10 now locked public but plan still lists it open and has no public-alignment task; see `prompts/02-architecture-peer-review.md`
- [x] Write `prompts/02-architecture-peer-review.md`
- [ ] Review peer-review verdict
- [ ] Review final changes and close Program 01
