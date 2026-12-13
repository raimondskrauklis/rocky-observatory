# Program 02 — Unity Grey-Box Slice

Builds the first playable loop described in [docs/game-design/greybox-slice.md](../../game-design/greybox-slice.md) (roadmap Phase 2): Sofi and Pluto as primitives in a few grey boxes, one switch, one cable gap, three stair lights, one synthesised 440 Hz tone, `?smoke=1` auto-run and a mock telemetry beacon, as a Unity 6.3 LTS **WebGL2** build under 10 MB compressed. It proves every technical seam before any art exists. **No Blender, no Astra, no textures, no final shaders.**

Tone guard (repo is public): the place is *broken, not ruined*; child-lens wonder, slightly spooky, never grim; (`corpus/viraclatvia/fiction-boundaries.md` lines 11 and 14).

## Files
- [findings.md](./findings.md) — verified state of `apps/game-unity/` and the slice doc, discrepancies found, Decisions Registry Q1–Q20
- [steering.md](./steering.md) — goal, scope, locked decisions, tasks T1–T8, pass/fail acceptance criteria, handoff rules
- [prompts/01-create-general-plan.md](./prompts/01-create-general-plan.md) — first IDE prompt: `@docs/programs/02-unity-greybox-slice/prompts/01-create-general-plan.md`
- [general-plan.md](./general-plan.md) — phases P0–P6 (revision 2)
- [acceptance.sh](./acceptance.sh) — steering criteria 1–12 as commands; `scripts/accept.sh docs/programs/02-unity-greybox-slice` writes `evidence.md` (`pending` rows are filled by P1, P2, P4)
- [reviews/architecture-peer-review/](./reviews/architecture-peer-review/README.md) — peer-review passes
- Execution files `P0_EXECUTION.md` … `P6_EXECUTION.md` (table below); later, by the supervisor: `prompts/02..04`

## Execution

Linear order for `phase-execution`. Branch `feat/02-unity-greybox-slice`; one PR, opened by the P1 push (D-006). Bugbot runs once, in P6 before its push (D-008).

| Phase | File | Push | Status |
|:---|:---|:---|:---|
| P0 — Unity project and program entry | [P0_EXECUTION.md](./P0_EXECUTION.md) | local | done `02a9b5ff` (Unity 6000.3.30f1) |
| P1 — Web build spike | [P1_EXECUTION.md](./P1_EXECUTION.md) | first-push | done (`d79aed7f`, 8,253,648 bytes) |
| P2 — Core, events, scene builder | [P2_EXECUTION.md](./P2_EXECUTION.md) | local | done (`b1b7de95`; EditMode 9/9, PlayMode 1/1; 8,259,977 bytes) |
| P3 — Sofi, interaction, Pluto | [P3_EXECUTION.md](./P3_EXECUTION.md) | local | done (`a4827652`; EditMode 17/17, PlayMode 3/3) |
| P4 — Tone, smoke, beacon, Web verification | [P4_EXECUTION.md](./P4_EXECUTION.md) | local | done (`fc7390cb`; 8,383,583 bytes; slowest smoke step WalkToGap 3.19 s editor / 3.33 s browser) |
| P5 — Closeout: evidence, gaps, doc sync | [P5_EXECUTION.md](./P5_EXECUTION.md) | local | done (playtest fixes + evidence 14/16, only AC10/AC11 pending human; commit in this push) |
| P6 — Ship and Revy | [P6_EXECUTION.md](./P6_EXECUTION.md) | batch | pending |

## Before kickoff (product owner, not the IDE agent)
- Install Unity Hub + a **6000.3.x LTS** editor **with WebGL Build Support** (nothing Unity-related is installed on the Mac today — findings F4, Q1).
- Skim the *open* rows in findings.md (Q1, Q11, Q17, Q20). The rest are proposals the IDE agent may accept in the general plan.

## Checklist

### IDE Agent
- [x] Draft `general-plan.md` (`create-general-plan`)
- [ ] Run `architecture-peer-review` (pass with `BLOCK: no`)
- [x] Draft execution plan(s) (`create-execution-plan`)
- [ ] Run `phase-execution` and verify Bugbot clean
- [x] WebGL build loads in Chrome; `?smoke=1` beacons success; compressed size recorded (numbers in Notes; [evidence.md](./evidence.md))
- **Notes / what's done:** 2026-12-12 — `general-plan.md` drafted (P0–P6). It runs on branch `feat/01-docs-and-skills-align` in the same PR, per the product owner. It accepts Q5, Q6, Q8–Q10, Q12–Q14, and Q16, and fixes the Q7 layout. The approved extras are `SmokeSteps.cs` and `Editor/GreyboxSceneBuilder.cs`. Unity is still not installed, so Q1 blocks P0. Q11, Q17, and Q20 are open. Supervisor ruling needed: steering says Bugbot before each commit, `AGENTS.md` says once before the last push, and the plan follows `AGENTS.md`.
- **Notes / what's done:** 2026-12-12 — architecture review pass 1 BLOCK yes (7 high). `general-plan.md` revision 2 resolves it: tunables and smoke waypoint budget (every step ≤ 3.85 s), file-count table (16 under `Scripts/`; `PlayerIntent` in `SimpleController.cs`; `BuildWebGL()` in the scene builder; `tools/serve_webgl.py`), Brotli server + size command, structural scene-builder gate with GUID-stable assets, both `programs[]` entries kept until PR #2 merges, P6 re-verify rule, Pluto idle-until-met. Steering Bugbot/push lines and findings Q18 updated on the product owner's word. Program 01 post-ship fixes must be pushed and Revy idle before P0. Next: fresh `architecture-peer-review` pass 2.
- **Notes / what's done:** 2026-12-12 — PR #2 merged Program 01 to `main` (`8792a463`). Program 02 moves to its own branch `feat/02-unity-greybox-slice` and its own PR (D-006). `general-plan.md` revision 3 records this. The product owner chose the skill-default cadence: P1 first-push opens the PR, P6 batch. Architecture pass 2 was skipped on the product owner's word. `P0_EXECUTION.md`–`P6_EXECUTION.md` written. Unity 6000.3.30f1 (arm64, Web Build Support) is installing; the license sign-in is the product owner's (blocks P0.2 if missing). Next: `execution-peer-review`, then `phase-execution`.
- **Notes / what's done:** 2026-12-13 — P0: the product owner activated a Unity Personal license (`unity license` lists it). One batch open created the project in place with Unity 6000.3.30f1 in 28 s. Force Text and Visible Meta Files are the defaults. Outside `Assets/_Game/`, Unity created only `ProjectSettings/*`, `Packages/manifest.json`, `Packages/packages-lock.json`, and the `_Game.meta` and `ThirdParty.meta` folder metas. The template package `com.unity.multiplayer.center` is removed in P1.0.
- **Notes / what's done:** 2026-12-13 — P1: URP kept (no fallback needed). Unity 6000.3.30f1. Empty-scene WebGL2 release build: **8,253,648 bytes** Brotli (wasm 6,464,619; data 1,671,258; framework 71,301; loader 26,983), `real` 5:42 with Disk Size + LTO. Without LTO it was 8,769,589 bytes in 106 s. The size is over 5 MB, so we investigated it (D-024). The wasm is the engine plus IL2CPP output of the stripped managed code: UIElements (~1.8 MB IL), mscorlib (~1.3 MB), Input System (~0.85 MB), Core RP + URP (~1.1 MB). The data file is mostly URP shaders and the default resources. It stays under the 10 MB budget. Engine-module stripping and dropping UI Toolkit are the levers if P2–P5 push it toward 10 MB.
- **Notes / what's done:** 2026-12-13 — P1.4: the empty-scene WebGL build loaded in the Cursor browser tab (Chromium) from `tools/serve_webgl.py`. Canvas 960×600 with an active WebGL2 context, the loading bar hidden, and no warning banner or console errors. 8,253,648 bytes, Brotli served directly (no fallback build). Headers checked with curl: `Content-Encoding: br` and `application/wasm`.
- **Notes / what's done:** 2026-12-13 — P1 pushed. PR: [#3](https://github.com/raimondskrauklis/rocky-observatory/pull/3). Revy reviews it; comments are handled after the P6 batch push.
- **Notes / what's done:** 2026-12-13 — Q13: the product owner asked the agent to recommend and apply. **Yes**: `.agent/manifest.json` `test_commands` gains `apps/game-unity/**` with the EditMode then PlayMode batch commands, and AC9 allows `.agent/manifest.json`. Why: the commands are real and ran green. `babysit-revy-pr` and the ship gates read `test_commands`, so a C# change gets the tests without anyone remembering the README. D-014 keeps `scripts/check.sh` as `**`.
- **Notes / what's done:** 2026-12-13 — P2: four assemblies; six core scripts; `Build()` writes the full Q7 layout (40 objects, every light off, root camera). `Greybox.unity` is generated: review `GreyboxSceneBuilder.cs`, not the scene diff (`apps/game-unity/.gitattributes` marks it generated). Unity resolves a relative `-testResults` against the project folder, so every recorded test command now uses `$PWD/$U/Logs/…` (P2–P6 execution files fixed).
- **Notes / what's done:** 2026-12-13 — P3: `SimpleController` (with `PlayerIntent`), `Interactor`, `Switch`, `PlutoFollower`, `PlutoAssist`, `PlutoStretch` (12 runtime scripts). Builder: Sofi with the camera under `CameraRig`; Pluto as a 0.5 m trigger sphere at the idle point. The cable gap is a `Segment_Gap` line that stays off until Pluto bridges it. The switch's `onFlipped` has a persistent listener to `GameEvents.RaiseSwitchFlipped`. Found in this phase: `EditorSceneManager.NewScene` unloads unreferenced assets, so `Build()` loads the material and `GameEvents` after it. Persistent listeners are Runtime Only, so `SwitchGatingTests` uses a runtime listener and `GreyboxLayoutTests` checks the persistent wiring. The PlayMode `PlutoTests` run the real scene: idle until `Call()`, follow, then after `SwitchFlipped` Pluto bridges the gap → `CircuitClosed` → stair lights → `StairLightsOn`.
- **Notes / what's done:** 2026-12-13 — P3.3 Editor playthrough: NOT RUN by agent (the agent cannot play the Editor GUI by hand). The PlayMode tests above cover the same loop automatically. T5 (does the stretched sphere read as a bridge?) is left to the product owner's P5.3 playtest.
- **Notes / what's done:** 2026-12-13 — P4: `TonePlayer` (440 Hz, 0.5 s, `AudioClip.Create`), `Beacon` (console only, no endpoint), `SmokeRunner` + `SmokeSteps` (16 runtime scripts). PlayMode smoke (`-testFilter …SmokeTests`) 2/2: step 1 WalkToSwitch 2.53 s, step 2 PlutoToSwitch 2.21 s, step 3 Interact 0.50 s, step 4 WalkToGap 3.19 s, step 5 Circuit 1.41 s, step 6 WalkToStairwell 1.87 s (all ≤ 3.85 s); forced failure at step 3 → `smoke_failure` beacon. Found in this phase: the smoke `WalkTo` used the target's y against the feet's y instead of z; fixed. The two tests share static latches, so each test now waits for the new run to start before it reads them.
- **Notes / what's done:** 2026-12-13 — P4.3: WebGL release build **8,383,583 bytes** Brotli, `real` 5:14 (Disk Size + LTO). Over 5 MB for the same reasons as P1 (engine + URP); the slice code added about 130 KB.
- **Notes / what's done:** 2026-12-13, Cursor browser tab (Chromium 150 / Electron 43), `?smoke=1`: console `[beacon] {"event":"smoke_success","version":"1.0","step":7,"elapsed_ms":12044}`. Steps 2.55 / 2.23 / 0.52 / 3.33 / 1.21 / 2.21 s; no console warnings or errors after the hook at 2.4 s. Wall clock to the beacon was about 38 s, because the background tab was throttled between step 3 and step 4; the game-time total was 12.0 s.
- **Notes / what's done:** 2026-12-13, manual playthrough: NOT RUN by agent (it needs held keys, mouse look and pointer lock; CDP `Input.*` is denied). AC5 rests on the product owner in P5.3.
- **Notes / what's done:** 2026-12-13 — P5 numbers (from `evidence.md` at `fc7390cb`, 12/16 pass, only human rows fail): Unity 6000.3.30f1, URP; WebGL build 8,383,583 bytes, `real` 5:14; smoke step timings 2.53 / 2.21 / 0.50 / 3.19 / 1.41 / 1.87 s (editor), 2.55 / 2.23 / 0.52 / 3.33 / 1.21 / 2.21 s (Chromium); EditMode 21/21, PlayMode 5/5. Gaps: [gap-table.md](./gap-table.md). Open questions: Q1 answered (6000.3.30f1 installed and pinned); Q11 (D-029, click hint) open, with no hint shipped (the first click locks the pointer silently); Q17 (D-030, index row 03) open; Q20 (D-031, feel gate) open, the same as AC12.
- **Notes / what's done:** 2026-12-13 — P5 playtest round with the product owner (fixes in this commit; see [gap-table.md](./gap-table.md)): left/right arrows now turn (A/D sidestep); R/F look up/down; Pluto follows 0.9 m **ahead** and to the right, so it stays in view (the general plan said 0.6 m behind, which kept Pluto off camera); `PlutoStretch` waits until Sofi is within 3 m of the gap and facing it, so the bridge happens in view. AC5 and AC12 are in [human-gates.md](./human-gates.md) in the product owner's words. Re-verified: EditMode 21/21, PlayMode 7/7; PlayMode smoke 2.52 / 2.17 / 0.50 / 3.19 / 0.52 / 1.86 s; WebGL **8,376,572 bytes**; Chromium `?smoke=1` → `smoke_success`, `elapsed_ms` 11236 (steps 2.55 / 2.21 / 0.52 / 3.20 / 0.53 / 2.24 s). `evidence.md` 14/16: AC10 and AC11 are pending human (after push).
- **Notes / what's done:** 2026-12-13 — second playtest round: 0.9 m ahead kept Pluto in view but "covers some viewpoint". Product owner chose companion blocking from *The Last of Us* (Ellie) and *BioShock Infinite* (Elizabeth): Pluto trails behind Sofi's right shoulder while she walks, peeks small (60 %) in the low right after 1.5 s standing still, and holds through moves under 0.5 m. This supersedes the 0.9 m ahead offset. Revy findings on PR #3 fixed (TonePlayer clip leak, SmokeRunner non-frame yields, PlayMode asmdef, serve_webgl reuse, `$UNITY` override, LogAssert reset). EditMode 24/24, PlayMode 9/9; WebGL 9.1 MB.
- **Notes / what's done:** 2026-12-13 — Revy on PR #3, comment 4901017466 (exception support → None) → reply: not applied. `None` aborts on any caught exception, and `TonePlayer` relies on try/catch for the browser audio unlock. The build is under budget.
- **Notes / what's done:** 2026-12-13 — the product owner asked to commit and push everything on the branch so the next playtest/review can run from the PR. Open items: T5 (does the sphere read as a bridge, and was the corner "ring" Pluto?) is re-checked next playtest; Q11, Q17 open.

### Supervisor (Sofi & Co)
- [x] Draft `findings.md` and `steering.md` (2026-12-12)
- [x] Write initial IDE prompt (`prompts/01-create-general-plan.md`)
- [ ] Review `general-plan.md` and peer-review verdict; write `prompts/02..`
- [ ] Answer or park open Q rows with the product owner (Q1, Q11, Q17, Q20)
- [ ] Review final changes, fold "what broke" back into `greybox-slice.md`, close Program 02

