# Program 02 — General plan

**Baseline:** [findings.md](findings.md) and [steering.md](steering.md), read 2026-12-12 on branch `feat/01-docs-and-skills-align`. The spec is `docs/game-design/greybox-slice.md`. Each phase below becomes one execution file with 3–6 subphases. **Revision 2** (2026-12-12) resolves [architecture review pass 1](reviews/architecture-peer-review/pass-01-2026-12-12.md), including its combined-PR addendum.

**Revision 3** (2026-12-12): [PR #2](https://github.com/raimondskrauklis/rocky-observatory/pull/2) merged Program 01 to `main` at `8792a463`. Program 02 now follows D-006 like any other program: its own branch `feat/02-unity-greybox-slice` and its own PR. The review context holds only the Program 02 entry. Push cadence is the `create-execution-plan` default, chosen by the product owner on 2026-12-12: P0 local, **P1 pushes and opens the Program 02 PR**, P2–P5 local, P6 `batch` (Revy fixes, Bugbot once, push, Revy loop). Bugbot runs once, immediately before the P6 push (D-008).

**Before P0:** done. Program 01 is merged, and `main` = `8792a463` is the scope base for AC8c and AC9.

**Global decisions:** [`docs/decisions.md`](../../decisions.md) — D-021 (keep Pluto simple and readable), D-022–D-027 (Unity), D-013 (done is measured). **Acceptance:** [`acceptance.sh`](acceptance.sh) holds steering criteria 1–12 as commands; `scripts/accept.sh docs/programs/02-unity-greybox-slice` writes `evidence.md`. Each phase below replaces the `pending` rows it owns.

**Locked, not reopened:** Q2, Q3 (URP first, Built-in escape), Q4, Q15, Q19. **Open and not decided here:** Q1, Q11, Q20. **Q17** is handled in the index: Program 01 marked row 03 as overlapping. Retiring that row is still the product owner's call.

## Proposed rows — rulings

| Q | Ruling |
|:---|:---|
| Q5 | **Accept.** Use the Input System package. `SimpleController` reads a `PlayerIntent` struct (move, look, interact), declared in `SimpleController.cs`. Keyboard and mouse fill the struct during play. Smoke mode and tests fill it in code. Legacy Input is a fallback only if P1 shows trouble on WebGL, and that is logged. |
| Q6 | **Accept.** The pivot is at the feet and the capsule is 1.2 m tall. A `CameraRig` child sits at local `(0, 1.0, 0)`, and the `Camera` is its child; the step bob moves only the `Camera`. A test, run at rest, asserts that rig world Y minus feet Y is 1.0 ± 0.01. |
| Q7 | **Decided:** see the Layout section below. |
| Q8 | **Accept.** `GameEvents` gets a sixth event, `StairLightsOn`, which `LightSequence` raises after its last light. `TonePlayer` plays on `StairLightsOn` and raises `TonePlayed`. `CircuitClosed` only starts the sequence. |
| Q9 | **Accept.** Smoke drives the real controller through `PlayerIntent`, steering along fixed waypoints with collisions on. Teleporting is allowed only if physics makes a step flaky, and that is logged. |
| Q10 | **Accept.** `Beacon` has a serialized endpoint. When it is empty, `Beacon` logs to the console as a mock. The `UnityWebRequest` POST path compiles for WebGL and sends `{event, version, step, elapsed_ms}`. No personal data. |
| D10 | **Accept.** `Beacon` reports for `SmokeRunner` and does not implement `ISmokeStep`. `Scripts/Core/SmokeSteps.cs` holds **six** step classes (slice steps 1–6). Slice step 7 is `SmokeRunner` itself: it raises `SmokeSuccess` and calls `Beacon`. |
| Q12 | **Accept.** `Assets/_Game/Editor/GreyboxSceneBuilder.cs` holds the menu item and the batch-callable `Build()` that write the scene. It also holds `BuildWebGL()`, the `-executeMethod` entry point for P1. Hand-written scene YAML is not allowed. |
| Q13 | **Accept.** Use the Unity Test Framework, with EditMode and PlayMode assemblies under `Assets/_Game/Tests/`. P1 records the build command; P2 records the test command, once real tests exist. Each command is run green once and then written in `apps/game-unity/README.md`. `.agent/manifest.json` `test_commands` changes only if the product owner says OK in P2. Until then the README commands are what `babysit-revy-pr` runs. |
| Q14 | **Accept.** `VersionDisplay` reads `Application.version` and draws it with `OnGUI`, so no UGUI/TMP package is needed. There is no `version.txt`. |
| Q16 | **Accept.** P5 corrects `greybox-slice.md`. The "14 scripts" fix in `docs/programs/README.md` was done by Program 01, so this program does not edit the index. |
| Q18 | **Done by Program 01.** |
| **New — Pluto starts idle** | Pluto waits at its idle point until Sofi comes within 2.0 m, or until `PlutoFollower.Call()` runs. After that it follows. Without this, steering criterion 5 ("E at the switch **without** Pluto does nothing") cannot be shown, because Pluto would always be next to Sofi. The smoke step "Move Pluto to Switch" calls `Call()`. P5 writes this deviation from the slice text ("follows Sofi") into `greybox-slice.md`. |

### File count (steering criterion 2)

| Where | Files | Counted |
|:---|:---|:---|
| `Assets/_Game/Scripts/` | the 15 from the slice table + `Core/SmokeSteps.cs` | **16** — `find apps/game-unity/Assets/_Game/Scripts -name '*.cs' \| wc -l` = 16 |
| `Assets/_Game/Editor/` | `GreyboxSceneBuilder.cs` (scene builder + `BuildWebGL()`) | approved extra, listed in README notes |
| `Assets/_Game/Tests/` | EditMode and PlayMode tests | not counted |
| `apps/game-unity/tools/` | `serve_webgl.py` (local server, see P1) | not counted; outside `Assets/` |
| anywhere | `.asmdef`, `.meta`, generated settings | not counted |

`PlayerIntent` lives in `SimpleController.cs`. There is no fake-clock file: the `LightSequence` timing test runs in PlayMode. Any other new `.cs` file needs a README note and a reason, written in the same commit.

### Asset paths (nothing under `Art/` or `Audio/`)

| Asset | Path |
|:---|:---|
| Scene | `Assets/_Game/Scenes/Greybox.unity` |
| Grey material (URP Lit, or Standard if Built-in) | `Assets/_Game/Scenes/Greybox_Grey.mat` |
| Event bus instance | `Assets/_Game/ScriptableObjects/GameEvents.asset` |
| URP pipeline asset and renderer | `Assets/_Game/Settings/` (new folder; removed if Q3 falls back to Built-in) |

## Tunables (defaults)

These are serialized fields on the components; the builder writes these values. Execution files and tests cite this table.

| Tunable | Value |
|:---|:---|
| Sofi walk speed | 2.0 m/s |
| Mouse look | 0.1 °/pixel; pitch clamp −80…80° |
| Step bob (`Camera` local Y only) | 0.02 m amplitude, 1.8 Hz, 0 when still |
| Interact range (`Interactor`) | Proximity check: the nearest `IInteractable` collider within **1.2 m** horizontally of Sofi's feet, at any height up to 2.2 m (a vertical capsule query, not a sphere at the feet, so the switch at y 1.6 is reachable). No aiming (the slice allows "raycast or trigger check"). |
| Pluto idle point | (−3.5, 0.8, 3.5). It wakes when Sofi is within 2.0 m, or on `Call()`. |
| Pluto follow offset | 0.5 m right, 0.8 m up, 0.6 m behind Sofi. Smooth time 0.3 s, max speed 4 m/s. |
| Pluto collider | Sphere, radius 0.25, **trigger**, kinematic. It never pushes Sofi. Clipping a doorway corner while following is accepted in the grey-box. |
| `Switch.requiresPluto` gate | `PlutoFollower.isNear(switch, 2.0)` |
| Near-interactable sheen | Pluto within 2.0 m of any `IInteractable` or the gap marker |
| Assist | rise 0.5 s → flip → return 0.5 s |
| Stretch | Arms after `SwitchFlipped`. It triggers when Pluto is within 2.0 m (horizontal) of the gap marker: move 0.4 s, stretch 0.8 s, line joins, `CircuitClosed`, then Pluto returns to follow. |
| Stair sequence | lights at +0.0, +0.5, +1.0 s after `CircuitClosed`, then `StairLightsOn` |
| Tone | 440 Hz, 0.5 s, 48 kHz (or the output rate), 20 ms attack and release |
| Smoke per-step timeout | 5 s |

## Layout (Q7)

The units are metres. The floor top is y = 0 and walls are 0.1 m thick. Sofi faces −z at spawn. The three boxes form a chain.

| Element | Position / size |
|:---|:---|
| Tower base | x −5…5, z −5…5, ceiling 4.0 (tall, so Sofi looks up) |
| Sofi spawn (feet) | (0, 0, 0) |
| Main light (point, off) | (0, 3.5, 0) |
| Switch | on the south wall at (2.5, 1.6, −4.9), adult chest height, above Sofi's 1.2 m capsule. The sketch's 2.0 m is head height, so it is lowered. Only `requiresPluto` keeps Sofi from using it; the geometry does not. |
| Doorway, tower base → generator room | south wall, x −0.6…0.6, height 2.2 |
| Generator room | x −3…3, z −11…−5, ceiling 3.0, dark |
| Generator box | centre (1.5, 0.5, −9), size 2 × 1 × 1 |
| Cable (LineRenderer, y 0.02) | (0.5, −9) → (−0.5, −9); **gap** from −0.5 to −1.5; (−1.5, −9) → (−2.9, −9.6) at the generator-room west wall (below the doorway); continues in the stairwell from (−3.1, 0.02, −9.6) up the shared wall to (−3.1, 4.0, −9.6) |
| CableGap marker | (−1.0, 0.02, −9) |
| Doorway, generator room → stairwell | west wall x = −3, z −9.1…−7.9, height 2.2 |
| Stairwell | x −6…−3, z −10…−7, ceiling 6.0 (tall and narrow) |
| Stair lights (point, off) | (−4.5, 1.0, −8.5), (−4.5, 2.5, −8.5), (−4.5, 4.0, −8.5) |

### Smoke waypoints and budget

Steps wait for an event **latched since the run started**, so an event raised during an earlier walk still counts. Every step must fit in 5 s with at least 30 % margin (≤ 3.85 s planned).

| Step | Action | Path / wait | Planned |
|:---|:---|:---|:---|
| 1 | Walk to switch | (0, 0) → stand point (2.5, −4.2): 4.9 m | 2.5 s |
| 2 | Pluto to switch | `Call()`; wait for `isNear(switch, 2.0)`, about 9 m at 4 m/s | 2.3 s |
| 3 | Interact | `PlayerIntent.interact`; wait for `SwitchFlipped` (assist rise 0.5 s) | 0.6 s |
| 4 | Walk to gap | (2.5, −4.2) → (0, −4.4) → doorway (0, −5.0) → (−1.0, −8.0): 6.3 m | 3.1 s |
| 5 | Circuit | wait for `CircuitClosed` (move 0.4 + stretch 0.8) | 1.2 s |
| 6 | Walk to stairwell | (−1.0, −8.0) → doorway (−3.0, −8.5) → centre (−4.5, −8.5): 3.6 m; wait for `TonePlayed` | 1.8 s |
| 7 | Report | `SmokeRunner` raises `SmokeSuccess` and calls `Beacon` | — |

The generator box (x 0.5…2.5, z −9.5…−8.5) is clear of every leg. The P4 PlayMode smoke test logs the measured time per step. Any step over 3.85 s is a finding to fix, not to accept.

## Cross-cutting

Every phase ships the items that apply to it. They are not a later phase.

- **RT-32 baseline:** the grey-box names nothing as a dome or optical telescope. There is no signage.
- **Unity 6.3 LTS C#:** `ProjectVersion.txt` pins `6000.3.x`. Scripts are small and boring. The only packages beyond Unity's built-in modules are URP, Input System, and Test Framework, plus the IDE integration packages.
- **Blender `bpy`:** not in this program. Nothing is added under `Art/` or `Audio/` besides `.gitkeep`/`.meta`. No images, models, or audio files.
- **WebGL2 budgets:** WebGL2, wasm32, threading off, Brotli, Managed Stripping High, heap 2048. Development builds have no LTO. The whole release output is under 10 MB; anything over 5 MB is investigated.
- **Manifest gates:** this program adds no assets, so there are no asset-manifest rows. `.agent/manifest.json` changes only under Q13.
- **Offline play:** playing needs no network call. The beacon is optional, and it only logs when the endpoint is empty.
- **No client trust / no secrets:** the beacon carries no personal data. The client holds no keys and no endpoint with credentials.
- **Hygiene:** Force Text serialization and visible meta files are on. `.meta` files are committed with their assets. Generated folders and `Build/` are never committed. Stage with explicit paths, never `git add -A` or `git add .`. The reference manifests are `.gitignore`d, but explicit staging is the rule anyway.
- **Event bus:** `GameEvents` uses plain C# events. Listeners subscribe in `OnEnable` and unsubscribe in `OnDisable`, so no subscriber survives between play sessions. Tests use `ScriptableObject.CreateInstance<GameEvents>()`.
- **Tone guard:** broken, not ruined. Nothing grim and no Cyrillic. Steering criterion 8's `perl \p{Cyrillic}` check runs in every phase gate.
- **Docs sync:** every phase that adds or renames a file updates `apps/game-unity/README.md` and this folder's README checklist in the same commit.
- **Review scope:** `programs[]` is replaced by the one Program 02 entry (`docs/agents/ORCHESTRATION.md`). Program 01 is merged.
- **Ship:** P1 is `first-push` (opens the Program 02 PR), P6 is `batch`, every other phase is `Push: local`.

## P0 — Prerequisite and program entry

**Goal:** `apps/game-unity/` is a real Unity 6000.3.x project, and the program is registered for review.

**Scope:**
- Replace `programs[]` in `.revy/review-context.json` with one entry, `02-unity-greybox-slice`, and copy the file to `.agent/`.
  - The entry's scope is `apps/game-unity/**`, `docs/programs/02-unity-greybox-slice/**`, `docs/game-design/greybox-slice.md`, `.agent/**`, `.revy/**`, and `.cursor/BUGBOT.md`.
  - The entry has `rule_packs: []`, and its paths list findings, steering, and the general plan.
- Set `active_program` to 02 and point `.cursor/BUGBOT.md` at it.
- Verify Q1: Unity Hub and a 6000.3.x editor with WebGL Build Support are installed.
- Create the project in place. Close the Editor first, then run `"<Unity>" -batchmode -quit -projectPath apps/game-unity -logFile -`. This generates `ProjectSettings/` and `Packages/` beside the existing `Assets/_Game/` tree [A]. The fallback is Hub → *Add project from disk*.
  - Do not create the project from a template into this folder.
  - Do not copy in template samples.
- Pin `ProjectVersion.txt`. Turn on Force Text serialization and visible meta files.
- Write a short `apps/game-unity/README.md`.
- **Out of scope:** URP, packages (both P1), and any hand-written or stubbed Unity file.

**If Unity is still missing:** P0 stops after the review-context subphase. The review context stays pointed at 02 while blocked, and the README notes ask the product owner for Q1.

**Deliverables:**
- `m_EditorVersion` starts with `6000.3.`.
- The project opens with zero console errors.
- `git status` shows no generated folders.
- The JSON is valid, the mirror matches, and `programs[]` holds only the 02 id.
- `acceptance.sh` `BASE` is set to `8792a463` (merged `main`), so AC8c and AC9 see only Program 02 changes. `scripts/accept.sh` → AC1 PASS.

**Depends on:** Q1 (Unity 6000.3.30f1 with Web Build Support, installed by the agent on the product owner's word, 2026-12-12; the license sign-in is the product owner's).

## P1 — Web build spike

**Goal:** Prove that an empty scene builds to WebGL2 within budget, and record the real build command.

**Scope:**
- **Packages:** add URP, Input System, and Test Framework. Remove template packages the slice does not use (for example Timeline, Visual Scripting, Multiplayer Center, Collab); keep the IDE packages.
- **Input:** set *Active Input Handling* to Input System, then restart the Editor before any batch run.
- **URP:** "installed" means the package is added, a pipeline asset and renderer exist under `Assets/_Game/Settings/`, and the asset is assigned in Graphics and in every Quality level. Remove unused Quality levels. If URP breaks the WebGL build or blows the budget, fall back to Built-in (Q3) and log why.
- **Player settings:** apply the Q4 settings.
- **Build command:** add `BuildWebGL()` to `GreyboxSceneBuilder.cs`. The build is a release build with Decompression Fallback **off** and output to `apps/game-unity/Build/WebGL/`. Record the exact `Unity -batchmode -quit -projectPath … -executeMethod … -logFile -` line. Batch runs fail while the Editor holds the project open; note that.
- **Local server:** add `apps/game-unity/tools/serve_webgl.py`, about 30 lines of Python standard library. It binds to `127.0.0.1` only. It serves `*.br` with `Content-Encoding: br` and the right `Content-Type` (`application/wasm`, `application/javascript`, `application/octet-stream`). Load the build in desktop Chrome. [A] If Chrome refuses Brotli over `http://localhost`, keep the measured build as is, make a second playtest build with Decompression Fallback on, and record both sizes.
- **Size:** measure the release build with `find apps/game-unity/Build/WebGL -type f -exec cat {} + | wc -c`. That covers the whole output folder, including `index.html` and `TemplateData/`.
- **Out of scope:** gameplay, and the test command (P2).

**Deliverables:**
- An empty-scene WebGL build loads in Chrome.
- The size in bytes, build time, Unity patch, and URP-or-Built-in outcome are recorded in the README notes.
- The steering criterion 4 settings are read from `ProjectSettings.asset` and recorded.
- The build command is run green once and written in `apps/game-unity/README.md`.
- `acceptance.sh`: AC3a `pending` is replaced with that build command, and AC4 `pending` is replaced with greps of the real keys and enum values in the generated `ProjectSettings.asset`. `scripts/accept.sh` → AC3a, AC3b, AC4 PASS.

**Depends on:** P0.

## P2 — Core, events, scene builder

**Goal:** `Greybox.unity` can be rebuilt from code, and the event and light backbone works.

**Scope:**
- Add assembly definitions for runtime, editor, EditMode tests, and PlayMode tests.
- Add `GameEvents`, a ScriptableObject with six events: `SwitchFlipped`, `CircuitClosed`, `StairLightsOn`, `TonePlayed`, `SmokeSuccess`, and `SmokeFailure`. Each has a `Raise…` method and a latched "raised since reset" flag for smoke.
- Add `IInteractable`, `ISmokeStep`, `VersionDisplay`, `LightGroup`, and `LightSequence`. `LightGroup_Main` subscribes to `SwitchFlipped` and turns on. `LightSequence_Stair` subscribes to `CircuitClosed`, plays, and raises `StairLightsOn`. No light is referenced by `Switch`.
- `GreyboxSceneBuilder.Build()`:
  - Writes the Q7 layout with crude cubes, the one grey material, lights off, and empty Sofi, Pluto, and Managers objects. Their components are wired as each one lands.
  - Creates `GameEvents.asset` and `Greybox_Grey.mat` **only if they are missing**, so their GUIDs never change.
  - Adds `Greybox.unity` to Build Settings as scene 0.
- Record the batch EditMode and PlayMode test commands. Ask the product owner about the Q13 manifest edit.
- **Out of scope:** player and Pluto behaviour.

**Deliverables:**
- An EditMode layout test (`GreyboxLayoutTests`) passes on a fresh build and again after a second `Build()`. It asserts the named objects, transforms from the Layout table, component wiring, and the scene in Build Settings.
- After the second `Build()`, `git diff --quiet` passes on `GameEvents.asset.meta` and `Greybox_Grey.mat.meta`.
- A PlayMode `LightSequence` test passes: lights turn on in order, 0.5 ± 0.1 s apart, then `StairLightsOn` fires.
- An EditMode test passes: raising `SwitchFlipped` on a fresh `GameEvents` turns on `LightGroup` lights, and disabling the listener stops it.
- The test commands are run green once and recorded.
- `acceptance.sh`: AC7 `pending` is replaced with the EditMode + PlayMode commands. AC2 is expected to fail until P4.

**Depends on:** P1.

## P3 — Sofi, interaction, Pluto

**Goal:** Sofi walks at child scale, and Pluto wakes, follows, assists, and bridges.

**Scope:**
- **`SimpleController`:** a Rigidbody and capsule driven by `PlayerIntent`. The camera rig and bob follow Q6, and the rig is a swappable child (Q15).
- **`Interactor`:** E triggers the proximity check from the Tunables table and calls `IInteractable.Interact`.
- **`Switch`:**
  - If `requiresPluto` is set and Pluto is not near, `Interact` does nothing.
  - If Pluto is near, it calls `PlutoAssist`, which flips the switch at the top of the rise.
  - Without `requiresPluto`, the switch flips directly.
  - A flip fires the `UnityEvent` `onFlipped`, which the builder wires to `GameEvents.RaiseSwitchFlipped`.
- **`PlutoFollower`:** handles idle, wake, and `Call()`; the follow offset; `isNear`; and the sheen.
- **`PlutoAssist`** and **`PlutoStretch`:** as in the Tunables table. The builder wires all of these.
- **Out of scope:** other Pluto forms, hold-to-interact, and the Q11 hint unless the product owner answers it.

**Deliverables:**
- EditMode tests pass:
  - At rest, camera rig height is 1.0 ± 0.01.
  - With `requiresPluto` set and Pluto 5 m away, `Switch` raises nothing.
  - With Pluto within 2.0 m, the assist starts.
- A dated Editor playthrough line goes in the README notes: E with Pluto idle does nothing; after Pluto wakes, the switch lights the room; the gap closes; the stair lights climb.
- Steering T5's question (does the sphere stretch read well, or is a cylinder swap needed?) is answered as a finding in the notes.

**Depends on:** P2.

## P4 — Tone, smoke, beacon, Web verification

**Goal:** The full loop runs unattended in a WebGL build in Chrome, within budget.

**Scope:**
- **`TonePlayer`:** builds the tone from the Tunables table with `AudioClip.Create` (`OnAudioFilterRead` is not used on WebGL), plays on `StairLightsOn`, and raises `TonePlayed` on the call, so smoke does not depend on the browser's audio unlock.
- **`SmokeRunner`:** reads `?smoke=1` from `Application.absoluteURL`, or a `-smoke` command-line flag or test flag in the Editor. It resets the latches, runs the six `SmokeSteps` from the waypoint table with a 5 s timeout each, then performs step 7. Smoke bypasses pointer lock.
- **`Beacon`:** as in Q10.
- **Tests and runs:**
  - A PlayMode smoke test that logs the time per step.
  - A forced-failure run, with one step disabled by a test flag.
  - The WebGL build in Chrome through `serve_webgl.py`: one manual playthrough and one `?smoke=1` run.
- **Out of scope:** a real endpoint, and the Q11 hint unless it is answered.

**Deliverables:**
- EditMode tone tests pass:
  - The sample count is rate × 0.5.
  - The peak is ≤ 1.0.
  - The first and last samples are within 0.01 of 0.
  - The zero-crossing rate matches 440 Hz.
- The PlayMode smoke test passes, with every step ≤ 3.85 s.
- The failure beacon appears within 5 s.
- The steering criterion 5 Chrome checklist is dated in the notes.
- `?smoke=1` logs the success beacon.
- The release build is under 10 MB, and the size is recorded with the P1 command.
- `acceptance.sh`: AC6 `pending` is replaced with the PlayMode smoke command (success and forced failure). `scripts/accept.sh` → AC1–AC4, AC6–AC9 PASS.

**Depends on:** P3.

## P5 — Closeout (local)

**Goal:** The evidence is re-checked, the docs match what was built, and the program is ready to push.

**Scope:**
- Run `scripts/accept.sh docs/programs/02-unity-greybox-slice` first; commit `evidence.md`. No `pending` row may remain.
- Run `post-finish-gap-pass`: every FAIL row in `evidence.md` becomes a row in `gap-table.md` (Gap, Severity, Action).
- Human rows (AC5, AC10–AC12) pass only from the product owner's words in `human-gates.md`. The agent asks; it never writes them.
- Make the Q16 corrections in `greybox-slice.md`:
  - the file list (15 + `SmokeSteps.cs` + `Editor/GreyboxSceneBuilder.cs`)
  - `SmokeSuccess`
  - the tone trigger
  - the layout
  - the camera rule
  - Pluto idle-until-met
  - proximity interact
  - the measured numbers
- Append "what broke / what surprised us" at the end of `findings.md`.
- Fill the README notes with the numbers from criteria 3–7. Re-list Q1, Q11, Q17, and Q20.
- Raise the **Q20 human gate**: the product owner plays the build.
- `active_program` **stays 02** until P6 ends, so Revy and Bugbot still have scope during the push.
- **Order:** the gap pass runs here, before the P6 push, so the batch push carries evidence and docs together. P6 re-checks anything Revy changes.
- **Out of scope:** editing `steering.md`, and editing `docs/programs/README.md` (Program 01 owns the index).

**Deliverables:**
- `evidence.md` shows every non-human row PASS; each human row is PASS or listed as a blocker.
- The hygiene and scope checks (criteria 8 and 9) are clean. For criterion 9, the review-context and `BUGBOT.md` edits count as program bookkeeping, under steering Scope item 5.
- Q20 is either recorded in the product owner's words or listed as the blocker.

**Depends on:** P4.

## P6 — Ship and Revy

**Goal:** Program 02 ships on its own PR (opened in P1), and Revy has no open findings.

**Scope:**
- Fetch and fix the Revy comments that piled up on the PR since P1.
- Run Bugbot once, clean, immediately before the first push of this phase.
- Push `feat/02-unity-greybox-slice`. Never push while Revy is `pending`, `in_progress`, or `queued`.
- Run the `babysit-revy-pr` loop: fix valid findings, commit, and push until Revy is idle and clean.
  - **Re-verify rule:** any fix under `apps/game-unity/` re-runs the recorded EditMode and PlayMode commands, the WebGL build, the size command, and a `?smoke=1` run before its push. The README numbers are updated in the same commit. A fix that touches a P5 doc re-ticks that row.
- When Revy is clean, make one final commit: set `active_program` to `null` (the 02 entry stays until merge), copy the mirror, point `.cursor/BUGBOT.md` at idle, and tick the README. Push it.
- **Out of scope:** opening a new PR, and merging.

**Deliverables:**
- Bugbot is clean.
- The branch is pushed.
- Revy is idle, with every finding fixed or answered.
- The review context is idle, with the mirror identical.
- `scripts/accept.sh` re-run on the final tip; `evidence.md` committed in the last commit.
- The README checklist is ticked, linking `evidence.md`.

**Depends on:** P5. **Ship:** `Push: batch` (the PR opened in P1).

## Open

- **Q1** (D-028): Unity 6000.3.30f1 with Web Build Support is being installed by the agent (2026-12-12). The Unity license sign-in (`unity auth login` or Hub) is the product owner's. Without it, P0 stops after P0.0.
- **Q20** blocks closing the program.
- **Q11** (the click hint) stays with the product owner. Without it, the first click locks the pointer silently.
- **Q17:** retiring index row 03 is the product owner's call. It does not block any phase.
- **Calibration:** the only items left to measure are the URP-or-Built-in outcome, the measured build size from P1, and the smoke step timings from P4.

**Next:** `P0_EXECUTION.md` through `P6_EXECUTION.md` are written (2026-12-12). The product owner went straight to execution plans without architecture pass 2. Next is `execution-peer-review`, then `phase-execution`.
