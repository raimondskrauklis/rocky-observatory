# Program 02 — General plan

**Baseline:** [findings.md](findings.md) and [steering.md](steering.md), read 2026-12-12 on branch `feat/01-docs-and-skills-align` @ `97d3192d`. The spec is `docs/game-design/greybox-slice.md`. Each phase below becomes one execution file with 3–6 subphases.

**Branch (Raimonds, 2026-12-12):** Program 02 finishes on `feat/01-docs-and-skills-align` and ships in the same PR as Program 01. The prompt asked for `feat/02-unity-greybox-slice`; Raimonds overrode that. Steering's "no push" is replaced by his push-when-asked rule. Revy is checked after 02 is pushed.

**Bugbot:** steering asks for local Bugbot before each commit. `AGENTS.md` and Program 01's locked skills say Bugbot runs **once**, immediately before the last push. This plan follows `AGENTS.md`. The conflict is recorded in the README notes for the supervisor.

**Locked, not reopened:** Q2, Q3 (URP first, Built-in escape), Q4, Q15, Q19. **Open and not decided here:** Q1, Q11, Q17, Q20.

## Proposed rows — rulings

| Q | Ruling |
|:---|:---|
| Q5 | **Accept.** Input System package. `SimpleController` reads a small intent struct (move, look, interact). Keyboard and mouse fill it in play; smoke mode and tests fill it in code. Legacy Input is the fallback only if P1 shows WebGL trouble, and that gets logged. |
| Q6 | **Accept.** The pivot is at the feet. The capsule is 1.2 m tall. The camera is a child at local `(0, 1.0, 0)`, so world camera Y − feet Y = 1.0 ± 0.01. A test asserts this. |
| Q7 | **Decided:** the layout below. |
| Q8 | **Accept.** `GameEvents` gains a sixth event, `StairLightsOn`, which `LightSequence` raises after its last light. `TonePlayer` plays on `StairLightsOn` and raises `TonePlayed`. `CircuitClosed` only starts the sequence. |
| Q9 | **Accept.** Smoke drives the real controller through the intent struct and steers along waypoints with collisions on. It teleports only if physics makes a step flaky, and that gets logged. |
| Q10 | **Accept.** `Beacon` has a serialized endpoint. Empty means a console-log mock. The `UnityWebRequest` POST path compiles for WebGL and sends `{event, version, step, elapsed_ms}`. No personal data. |
| D10 | **Accept.** `Beacon` reports for `SmokeRunner` and does not implement `ISmokeStep`. The seven steps live in one extra file, `Scripts/Core/SmokeSteps.cs`. |
| Q12 | **Accept.** `Assets/_Game/Editor/GreyboxSceneBuilder.cs` is a menu item that batch mode can also call. It writes `Scenes/Greybox.unity` and the `GameEvents` asset. Nobody hand-writes scene YAML. |
| Q13 | **Accept.** Unity Test Framework, with EditMode and PlayMode assemblies under `Assets/_Game/Tests/`. Batch commands are found on the Mac and run green once before they are recorded. `.agent/manifest.json` `test_commands` changes only on Raimonds's OK. Otherwise they go in the `apps/game-unity` README. |
| Q14 | **Accept.** `VersionDisplay` reads `Application.version`. There is no `version.txt`. |
| Q16 | **Accept.** At closeout, P5 makes these corrections in `greybox-slice.md` and the "14 scripts" text in `docs/programs/README.md`. It does not rename index rows; that is Q17. |
| Q18 | **Done by Program 01.** The manifest already says public. |

**Approved extras beyond the 15 doc files:** `Scripts/Core/SmokeSteps.cs` (runtime) and `Editor/GreyboxSceneBuilder.cs` (editor-only, outside `Scripts/`). So the steering criterion 2 count is **16** under `Scripts/`. Assembly definitions and tests are not counted.

## Layout (Q7)

The units are metres. The floor top is y = 0, the walls are 0.1 m thick, and Sofi faces −z at spawn. The three boxes are connected in a chain.

| Element | Position / size |
|:---|:---|
| Tower base | x −5…5, z −5…5, ceiling 4.0 (tall, so Sofi looks up at it) |
| Sofi spawn (feet) | (0, 0, 3) |
| Main light (point, off) | (0, 3.5, 0) |
| Switch | on the south wall at (2.5, 1.6, −4.9): adult chest height, above the top of Sofi's 1.2 m capsule. The sketch's 2.0 m is head height, so it is lowered to chest height. |
| Doorway, tower base → generator room | south wall, x −0.6…0.6, height 2.2 |
| Generator room | x −3…3, z −11…−5, ceiling 3.0, dark |
| Generator box | centre (1.5, 0.5, −9), size 2 × 1 × 1 |
| Cable (LineRenderer, floor y 0.02) | generator (0.5, −9) → (−0.5, −9); **gap** −0.5…−1.5; (−1.5, −9) → (−3, −8.5), then up the stairwell wall |
| CableGap marker | (−1.0, 0.02, −9) |
| Doorway, generator room → stairwell | west wall x = −3, z −9.1…−7.9, height 2.2 |
| Stairwell | x −6…−3, z −10…−7, ceiling 6.0 (tall and narrow) |
| Stair lights (point, off) | (−4.5, 1.0, −8.5), (−4.5, 2.5, −8.5), (−4.5, 4.0, −8.5) |

`PlutoStretch` arms only after `SwitchFlipped`. That matches Scene 1, where the lever gives power and the Conductor then closes the cut, and it fixes the order of the smoke run. Smoke waypoints go through the doorway centres, so no straight-line walk hits a wall.

## Cross-cutting

Every phase ships the items that apply to it. They are not a later phase.

- **RT-32 baseline:** the grey-box names nothing as a dome or optical telescope. There is no signage.
- **Unity 6.3 LTS C#:** the pin is `6000.3.x` in `ProjectVersion.txt`. Scripts are small and boring. There are no frameworks or third-party packages beyond Unity's own (Input System, Test Framework, URP).
- **Blender `bpy`:** not in this program. Nothing is added under `Art/` or `Audio/` besides `.gitkeep`/`.meta`. No images, models, or audio files.
- **WebGL2 budgets:** WebGL2, wasm32, threading off, Brotli, Managed Stripping High, heap 2048. Dev builds have no LTO. The build must be under 10 MB compressed, and anything over 5 MB gets investigated.
- **Manifest gates:** this program adds no assets, so there are no asset-manifest rows. `.agent/manifest.json` changes only under Q13.
- **Offline play:** no network call is needed to play. The beacon is optional, and when the endpoint is empty it only logs.
- **No client trust / no secrets:** the beacon carries no personal data. There are no keys or endpoints with credentials in the client.
- **Hygiene:** Force Text serialization is on and visible metas are on. `.meta` files are committed with their assets. Generated folders are never committed.
- **Tone guard:** the place is broken, not ruined. Nothing is grim and there is no Cyrillic. Steering criterion 8 runs the `perl \p{Cyrillic}` check in every phase gate.
- **Docs sync:** every phase that adds or renames a file updates the `apps/game-unity` README and this folder's README checklist in the same commit.
- **Ship:** every phase is `Push: local` except P6.

## P0 — Prerequisite and program entry

**Goal:** `apps/game-unity/` is a real Unity 6000.3.x project, and the program is registered for review. **Scope:** In scope: verify Q1. Unity Hub and a 6000.3.x editor with WebGL Build Support must be installed, and the project must be opened or created in place with the `Assets/_Game/` scaffold intact. `ProjectVersion.txt` must be pinned. Add Force Text and visible meta. Write a short `apps/game-unity/README.md`. Add a `programs[]` entry in `.revy/review-context.json` and its `.agent/` mirror. The entry's scope is `apps/game-unity/**`, `docs/programs/02-unity-greybox-slice/**` and `docs/game-design/greybox-slice.md`, plus `docs/programs/README.md` for P5 and `.agent/**`/`.revy/**`/`.cursor/BUGBOT.md` for the entry itself, with `rule_packs: []`. Set `active_program` to 02 and point `.cursor/BUGBOT.md` at it. Out of scope: any hand-written or stubbed Unity file. **Deliverables:** `m_EditorVersion` starts with `6000.3.`. The project opens with zero console errors. `git status` shows no generated folders. The JSON is valid and the mirror matches. **If Unity is still missing,** P0 stops after the review-context subphase and the README notes ask Raimonds for Q1. **Depends on:** Q1 (Raimonds).

## P1 — Web build spike

**Goal:** Prove that an empty scene builds to WebGL2 within budget, and find the real commands. This is an early spike because the costs are unknown. **Scope:** In scope: settle URP vs Built-in (Q3) on evidence. Install Input System (Q5) and Test Framework. Apply the Q4 player settings. Find a batch-mode build entry point, as an editor build method plus the exact `Unity -batchmode … -executeMethod` line, and the batch test command line. Serve `Build/` from a local static server and load it in desktop Chrome. Out of scope: gameplay. **Deliverables:** an empty-scene WebGL build that loads in Chrome. Its compressed size, build time, and Unity patch are recorded. The settings check (steering criterion 4) is read from `ProjectSettings.asset`. The build and test commands are run green once and written in the `apps/game-unity` README. **Depends on:** P0.

## P2 — Core, events, scene builder

**Goal:** `Greybox.unity` is reproducible from code, and the event and light backbone works. **Scope:** In scope: assembly definitions for runtime, editor, EditMode tests, and PlayMode tests. `GameEvents`, which is a ScriptableObject with `SwitchFlipped`, `CircuitClosed`, `StairLightsOn`, `TonePlayed`, `SmokeSuccess`, and `SmokeFailure`, and its asset. `IInteractable`, `ISmokeStep`, `VersionDisplay`, `LightGroup`, `LightSequence`. `GreyboxSceneBuilder` writes the Q7 layout with crude cubes, one dark-grey material, lights off, and empty Sofi, Pluto, and Managers objects wired to their components as each one lands. Out of scope: player and Pluto behaviour. **Deliverables:** running the builder from the menu or batch mode regenerates an identical scene. The EditMode test for `LightSequence` order and delay passes, using a fake clock or ± 0.1 s in PlayMode. Lights toggle only from events. **Depends on:** P1.

## P3 — Sofi, interaction, Pluto

**Goal:** Sofi walks at child scale, and Pluto follows, assists, and bridges. **Scope:** In scope: `SimpleController`, which is a Rigidbody and capsule taking the intent struct, with a slight step bounce and the camera rig as a swappable child (Q15). `Interactor` (E → `IInteractable`). `Switch` (`requiresPluto`). `PlutoFollower` (offset follow, `isNear`, a sheen or colour change near an interactable). `PlutoAssist` (rise, flip, return). `PlutoStretch`, which arms after `SwitchFlipped`, stretches the sphere across the gap, joins the line, and raises `CircuitClosed`. The builder wires all of these. Out of scope: other Pluto forms, hold-to-interact, and the Q11 hint unless Raimonds answers it. **Deliverables:** the EditMode tests pass: camera height is 1.0 ± 0.01, and `Switch` does not fire with `requiresPluto` set and Pluto far away. In the Editor, a playthrough reaches `CircuitClosed`, and the stair lights climb bottom → top 0.5 s apart. Steering T5 asks whether the sphere stretch reads well enough or needs a cylinder swap. That answer is recorded as a finding. **Depends on:** P2.

## P4 — Tone, smoke, beacon, Web verification

**Goal:** The full loop runs unattended in a WebGL build in Chrome, and the build stays within budget. **Scope:** In scope: `TonePlayer`, which builds a 440 Hz / 0.5 s sine with `AudioClip.Create`, adds attack and release, plays on `StairLightsOn`, and raises `TonePlayed`. `TonePlayed` fires on the call, so smoke does not depend on browser audio unlock. `SmokeRunner`, which reads `?smoke=1` from `Application.absoluteURL` and a `-smoke` command-line or test flag in the Editor. It runs the seven `SmokeSteps` with a 5 s timeout per step and bypasses pointer lock. `Beacon` (Q10). A PlayMode smoke test. A forced-failure run. The WebGL build is loaded in Chrome for both a manual playthrough and a `?smoke=1` run. Out of scope: a real endpoint and the Q11 hint unless it is answered. **Deliverables:** the EditMode tone tests pass: sample count is rate × 0.5, peak ≤ 1.0, the ends are within 0.01 of 0, and the zero crossings match 440 Hz. The PlayMode smoke test passes. The failure beacon appears within 5 s. The Chrome manual checklist is dated. `?smoke=1` logs the success beacon. The compressed size is under 10 MB and recorded. **Depends on:** P3.

## P5 — Closeout

**Goal:** The evidence is re-checked, the docs match what was built, and the review context is idle. **Scope:** In scope: run `post-finish-gap-pass` against steering criteria 1–11. Make the Q16 corrections in `greybox-slice.md`: 15 + 2 files, `SmokeSuccess`, the tone trigger, the layout, the camera rule, and measured numbers. Change "14 scripts" in `docs/programs/README.md`. Append a "what broke / what surprised us" list at the end of `findings.md`. Fill in the README notes with the numbers from criteria 3–7. Re-list Q1, Q11, Q17, and Q20. Set `active_program` back to `null` with the mirror identical. Raise the **Q20 human gate**: Raimonds plays the build. Out of scope: editing `steering.md` or renaming index rows. **Deliverables:** a gap table in this folder. Each criterion passes or has a gap row. The hygiene and scope checks (criteria 8 and 9) are clean. Q20 is either recorded in Raimonds's words or listed as the blocker. **Depends on:** P4.

## P6 — Ship and Revy

**Goal:** Programs 01 and 02 ship together on the existing PR, and Revy has no open findings. **Scope:** In scope: run Bugbot once, clean, immediately before the push. Push `feat/01-docs-and-skills-align` when Raimonds says to. Never push while Revy is `pending` / `in_progress` / `queued`. Then run the `babysit-revy-pr` loop: fix valid findings, commit, and push until Revy is idle and clean. If any fix touches a P5 doc, re-tick it. Out of scope: opening a new PR and merging. **Deliverables:** Bugbot is clean. The branch is pushed. Revy is idle with every finding fixed or answered. The README checklist is fully ticked. **Depends on:** P5 and Raimonds's push word. **Ship:** `Push: remote` (same PR).

## Open

Q1 blocks P0 (Unity is not installed). Q20 blocks closing the program. Q11 (the click hint) and Q17 (index rows 02/03) stay with Raimonds. Neither blocks a phase: without Q11 the first click locks the pointer silently. The steering-vs-`AGENTS.md` Bugbot cadence needs a supervisor ruling. The only calibration items are the URP-or-Built-in outcome and the measured build size, both from P1.

**Next:** `architecture-peer-review` on this file, then `create-execution-plan` for `P0_EXECUTION.md` through `P6_EXECUTION.md`.
