# Program 02 — Unity Grey-Box Slice

Builds the first playable loop described in [docs/game-design/greybox-slice.md](../../game-design/greybox-slice.md) (roadmap Phase 2): Sofi and Pluto as primitives in a few grey boxes, one switch, one cable gap, three stair lights, one synthesised 440 Hz tone, `?smoke=1` auto-run and a mock telemetry beacon, as a Unity 6.3 LTS **WebGL2** build under 10 MB compressed. It proves every technical seam before any art exists. **No Blender, no Astra, no textures, no final shaders.**

Tone guard (repo is public): the place is *broken, not ruined*; child-lens wonder, slightly spooky, never grim; no Cyrillic or Soviet propaganda anywhere on screen or in files (`corpus/viraclatvia/fiction-boundaries.md` lines 11 and 14).

## Files
- [findings.md](./findings.md) — verified state of `apps/game-unity/` and the slice doc, discrepancies found, Decisions Registry Q1–Q20
- [steering.md](./steering.md) — goal, scope, locked decisions, tasks T1–T8, pass/fail acceptance criteria, handoff rules
- [prompts/01-create-general-plan.md](./prompts/01-create-general-plan.md) — first IDE prompt: `@docs/programs/02-unity-greybox-slice/prompts/01-create-general-plan.md`
- [general-plan.md](./general-plan.md) — phases P0–P6 (revision 2)
- [acceptance.sh](./acceptance.sh) — steering criteria 1–12 as commands; `scripts/accept.sh docs/programs/02-unity-greybox-slice` writes `evidence.md` (`pending` rows are filled by P1, P2, P4)
- [reviews/architecture-peer-review/](./reviews/architecture-peer-review/README.md) — peer-review passes
- Later, written by the IDE agent: `P*_EXECUTION.md`; by the supervisor: `prompts/02..04`

## Before kickoff (product owner, not the IDE agent)
- Install Unity Hub + a **6000.3.x LTS** editor **with WebGL Build Support** (nothing Unity-related is installed on the Mac today — findings F4, Q1).
- Skim the *open* rows in findings.md (Q1, Q11, Q17, Q20). The rest are proposals the IDE agent may accept in the general plan.

## Checklist

### IDE Agent
- [x] Draft `general-plan.md` (`create-general-plan`)
- [ ] Run `architecture-peer-review` (pass with `BLOCK: no`)
- [ ] Draft execution plan(s) (`create-execution-plan`)
- [ ] Run `phase-execution` and verify Bugbot clean
- [ ] WebGL build loads in Chrome; `?smoke=1` beacons success; compressed size recorded (numbers in Notes)
- **Notes / what's done:** 2026-12-12 — `general-plan.md` drafted (P0–P6). It runs on branch `feat/01-docs-and-skills-align` in the same PR, per the product owner. It accepts Q5, Q6, Q8–Q10, Q12–Q14, and Q16, and fixes the Q7 layout. The approved extras are `SmokeSteps.cs` and `Editor/GreyboxSceneBuilder.cs`. Unity is still not installed, so Q1 blocks P0. Q11, Q17, and Q20 are open. Supervisor ruling needed: steering says Bugbot before each commit, `AGENTS.md` says once before the last push, and the plan follows `AGENTS.md`.
- **Notes / what's done:** 2026-12-12 — architecture review pass 1 BLOCK yes (7 high). `general-plan.md` revision 2 resolves it: tunables and smoke waypoint budget (every step ≤ 3.85 s), file-count table (16 under `Scripts/`; `PlayerIntent` in `SimpleController.cs`; `BuildWebGL()` in the scene builder; `tools/serve_webgl.py`), Brotli server + size command, structural scene-builder gate with GUID-stable assets, both `programs[]` entries kept until PR #2 merges, P6 re-verify rule, Pluto idle-until-met. Steering Bugbot/push lines and findings Q18 updated on the product owner's word. Program 01 post-ship fixes must be pushed and Revy idle before P0. Next: fresh `architecture-peer-review` pass 2.

### Supervisor (Sofi & Co)
- [x] Draft `findings.md` and `steering.md` (2026-12-12)
- [x] Write initial IDE prompt (`prompts/01-create-general-plan.md`)
- [ ] Review `general-plan.md` and peer-review verdict; write `prompts/02..`
- [ ] Answer or park open Q rows with the product owner (Q1, Q11, Q17, Q20)
- [ ] Review final changes, fold "what broke" back into `greybox-slice.md`, close Program 02

