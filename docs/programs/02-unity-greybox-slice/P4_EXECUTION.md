# docs/programs/02-unity-greybox-slice/P4_EXECUTION.md

# P4 — Tone, smoke, beacon, Web verification (execution)

Phase **P4** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P4 only.**

**Goal:** The full loop runs unattended in a WebGL build in Chrome, within budget, and beacons success or failure.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P4

- Shell setup (from P0): `U=apps/game-unity` and `UNITY=` from `ProjectVersion.txt`. Close the Editor before batch runs.
- `TonePlayer` (`Scripts/Audio/TonePlayer.cs`): `PlayTone(float frequency, float duration)` builds a sine with `AudioClip.Create` (not `OnAudioFilterRead`, which WebGL does not run): 440 Hz, 0.5 s, `AudioSettings.outputSampleRate` (48 kHz expected), 20 ms linear attack and release. A static `public static float[] BuildSamples(float freq, float dur, int rate, float ramp)` holds the math, so tests need no audio device. Subscribes to `StairLightsOn`. On the call it raises `TonePlayed` **first**, then builds and plays the clip inside a try/catch that logs a warning on failure (browser audio unlock or a batch-mode null audio device must not block smoke). Sample rate: `AudioSettings.outputSampleRate`, or 48000 when that is ≤ 0.
- `SmokeRunner` (`Scripts/Core/SmokeRunner.cs`): active when `Application.absoluteURL` has `smoke=1`, or the command line has `-smoke`, or `SmokeRunner.ForceEnable` (static, tests). Calls `GameEvents.ResetLatches()`, runs the six steps in order, 5 s timeout each, then step 7: `RaiseSmokeSuccess()` and `Beacon.Send("smoke_success", …)`. On timeout: `RaiseSmokeFailure()`, `Beacon.Send("smoke_failure", …)` with the step index, and stop. Smoke bypasses pointer lock. `SmokeRunner.DisableStep` (static int, 0 = none) skips the action of step N so the forced-failure run times out. Steps are **1-based** everywhere: logs, `DisableStep`, and the beacon `step` field, matching the waypoint table.
- `Greybox.unity` is generated (P2 rule): run `Build()` once per builder change in this phase and commit the regenerated scene here. Evidence runs and tests must leave `apps/game-unity/Assets` and `ProjectSettings` unchanged.
- `SmokeSteps.cs` (`Scripts/Core/SmokeSteps.cs`, approved extra) holds six `ISmokeStep` classes in one file, matching the general plan **Smoke waypoints and budget** table: walk to switch; Pluto `Call()` and wait `isNear(switch, 2.0)`; interact and wait `SwitchFlippedRaised`; walk to gap via waypoints; wait `CircuitClosedRaised`; walk to stairwell and wait `TonePlayedRaised`. Walking drives `SimpleController.overrideIntent` toward each waypoint with collisions on. Waits read latches set since the run started.
- `Beacon` (`Scripts/Telemetry/Beacon.cs`): not an `ISmokeStep` (general plan D10). Serialized `string endpoint` empty by default. Empty → `Debug.Log("[beacon] " + json)`. Non-empty → `UnityWebRequest.Post` with JSON `{event, version, step, elapsed_ms}`. No personal data, no credentials (D-004).
- Every step must plan ≤ 3.85 s. A measured step over 3.85 s is a finding to fix in this phase, not to accept.
- Offline play: the build makes no network call when `endpoint` is empty (D-004).
- Script count after this phase: 16 under `Scripts/` (general plan file-count table).

## Out of scope for P4

- A real telemetry endpoint, `apps/api`, CI
- Q11 hint (D-029) unless answered
- Closeout docs and `greybox-slice.md` corrections → **P5**

## P4.0 — Tone

**What:** Write `Scripts/Audio/TonePlayer.cs`. Builder adds it with an `AudioSource` under `Managers/TonePlayer`, wired to `GameEvents`. EditMode `Tests/EditMode/ToneTests.cs` on `BuildSamples(440, 0.5f, 48000, 0.02f)`: length = 48000 × 0.5; max abs ≤ 1.0; first and last sample abs ≤ 0.01; zero crossings in the steady middle match 440 Hz within 1 %.

**Files:** `Scripts/Audio/TonePlayer.cs`, `Tests/EditMode/ToneTests.cs` (+ `.meta`), `Editor/GreyboxSceneBuilder.cs`, `Scenes/Greybox.unity`

**Deliverable:** the EditMode command from `apps/game-unity/README.md` → exit 0, and `grep -c 'ToneTests' $U/Logs/editmode-results.xml` → prints ≥ 1.

## P4.1 — Beacon, smoke runner, smoke steps

**What:** Write `Scripts/Telemetry/Beacon.cs`, `Scripts/Core/SmokeRunner.cs`, `Scripts/Core/SmokeSteps.cs` per the locked decisions. Builder adds `Beacon` and `SmokeRunner` under `Managers` and wires them. Rebuild the scene.

**Files:** those three `.cs` files + `.meta`, `Editor/GreyboxSceneBuilder.cs`, `Scenes/Greybox.unity`, `Tests/EditMode/GreyboxLayoutTests.cs`

```bash
"$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.Build -logFile $U/Logs/p4-build.log
```

**Deliverable:** every line exits 0 / prints as stated.

```bash
find $U/Assets/_Game/Scripts -name '*.cs' | wc -l      # → prints 16
git diff --quiet -- $U/Assets/_Game/ScriptableObjects/GameEvents.asset.meta $U/Assets/_Game/Scenes/Greybox_Grey.mat.meta
! grep -rnE 'class .*Beacon.*ISmokeStep' $U/Assets/_Game/Scripts
```

## P4.2 — PlayMode smoke test (success and forced failure)

**What:** `Tests/PlayMode/SmokeTests.cs` loads `Greybox` (scene index 0), sets `SmokeRunner.ForceEnable = true`, and:

- `Smoke_Succeeds`: waits up to 40 s for `SmokeSuccessRaised`; asserts `SmokeFailureRaised` false; logs `[smoke] step <i> <name> <seconds>` for each step; asserts every step ≤ 3.85 s; asserts the `[beacon]` log line with `smoke_success` (`LogAssert` or a log listener).
- `Smoke_ForcedFailure_BeaconsWithinTimeout`: sets `SmokeRunner.DisableStep = 3` (interact, 1-based); asserts `SmokeFailureRaised` becomes true within 5 s + 0.5 s of step 3 starting, and the `[beacon]` line with `smoke_failure` appears. Resets the statics in `TearDown`.

Then replace `pending AC6` in `acceptance.sh` with a `check AC6` that runs the PlayMode command filtered to these tests (`-testFilter Observatory.Greybox.Tests.PlayMode.SmokeTests`) and requires exit 0. Record that line in `apps/game-unity/README.md`.

**Files:** `Tests/PlayMode/SmokeTests.cs` (+ `.meta`), `docs/programs/02-unity-greybox-slice/acceptance.sh`, `apps/game-unity/README.md`

```bash
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testFilter Observatory.Greybox.Tests.PlayMode.SmokeTests -testResults $PWD/$U/Logs/smoke-results.xml -logFile $U/Logs/smoke.log
grep -E '\[smoke\] step' $U/Logs/smoke.log
```

**Deliverable:** the test run exits 0, and the grep prints six step lines, each ≤ 3.85 s. Copy the six timings into README Notes from that output.

## P4.3 — WebGL build, size, Chrome

**What:** Run the recorded build command. Measure size. Serve with `serve_webgl.py` (or the fallback playtest build if P1 needed it). In Chrome (or the Cursor browser tab with CDP console reads):

1. Load `/?smoke=1`, read the console: `[beacon]` line with `smoke_success` within about 20 s.
2. Load `/` and play by hand: the steering criterion 5 checklist.

**Files:** `docs/programs/02-unity-greybox-slice/README.md`

```bash
time "$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.BuildWebGL -logFile $U/Logs/build-webgl.log
find $U/Build/WebGL -type f -exec cat {} + | wc -c    # → prints N < 10485760
```

**Deliverable:** build exits 0; the size prints N < 10485760 (over 5242880: investigate and write what you found, D-024). Manual, dated README Notes lines copied from what was seen:

- "2026-12-…, Chrome <version>, `?smoke=1`: console `[beacon] {"event":"smoke_success",…}` after <s> s; no console errors."
- "2026-12-…, Chrome <version>, manual: Sofi moves and looks; Pluto idles then follows; E at switch without Pluto: nothing; with Pluto: room light on; gap closes with Pluto; stair lights climb bottom to top; tone after the last light." Mark any item that failed as FAILED, not omitted.
- Size N bytes and build time, from the command output.

The `?smoke=1` console read is required. The manual line needs keyboard, mouse, and pointer lock; browser automation tools may not be able to drive them (CDP `Input.*` is denied). If the agent cannot drive an item, write "NOT RUN by agent (<reason>)" for it rather than guessing; AC5 then rests on the product owner in P5.3.

## P4.4 — Acceptance snapshot

**What:** Run the acceptance script. Every non-human row must pass now; human rows (AC5, AC10, AC11, AC12) fail until P5/P6.

**Files:** none (do not stage `evidence.md` until P5)

**Deliverable:**

```bash
scripts/accept.sh docs/programs/02-unity-greybox-slice; true
grep -cE '^\| (AC1|AC2|AC3a|AC3b|AC4|AC6|AC7|AC8a|AC8b|AC8c|AC9|REPO) \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md   # → prints 12
grep -c 'pending: command not recorded' docs/programs/02-unity-greybox-slice/evidence.md   # → prints 0
git diff --name-only -- $U/Assets $U/ProjectSettings    # → no hits once the P4 files are staged
git ls-files --others --exclude-standard -- $U/Assets $U/ProjectSettings    # → no hits
```

**Phase gate:**

```bash
scripts/check.sh
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform EditMode -testResults $PWD/$U/Logs/editmode-results.xml -logFile $U/Logs/editmode.log
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testResults $PWD/$U/Logs/playmode-results.xml -logFile $U/Logs/playmode.log
! find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep .
```

API smoke: N/A. The beacon posts only when an endpoint is set; none is in this program.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh`, plus the recorded EditMode and PlayMode commands
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P4 tone smoke beacon and web verification`. Stage explicitly: `apps/game-unity/Assets/_Game` (only `.cs`, `.unity`, `.mat`, `.asset`, `.meta`, removed `.gitkeep`), `apps/game-unity/README.md`, `docs/programs/02-unity-greybox-slice/acceptance.sh`, `docs/programs/02-unity-greybox-slice/README.md`. Not `Build/`, not `evidence.md`.
5. Do not push.
6. Set the P4 row in `docs/programs/02-unity-greybox-slice/README.md` to done, with the commit SHA, build bytes, and the slowest smoke step, copied from command output. This edit rides in the P5 commit.
7. Open Next immediately.

**Next:** [P5_EXECUTION.md](./P5_EXECUTION.md)
