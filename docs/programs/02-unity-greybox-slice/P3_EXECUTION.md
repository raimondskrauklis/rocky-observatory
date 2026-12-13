# docs/programs/02-unity-greybox-slice/P3_EXECUTION.md

# P3 — Sofi, interaction, Pluto (execution)

Phase **P3** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P3 only.**

**Goal:** Sofi walks at child scale; Pluto waits, wakes, follows, assists at the switch, and bridges the cable gap.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P3

- Shell setup (from P0): `U=apps/game-unity` and `UNITY=` from `ProjectVersion.txt`. Close the Editor before batch runs.
- Every number comes from the general plan **Tunables** table, as a serialized field with that default; the builder writes the same value. Tests cite the field, not a literal.
- Keep Pluto simple and readable (D-021): effort goes into how Pluto follows and reacts. No state machine framework, no forms beyond sphere and stretched sphere.
- `PlayerIntent` is a `public struct` declared in `SimpleController.cs`: `Vector2 move`, `Vector2 look`, `bool interact`. `SimpleController` has `public PlayerIntent? overrideIntent`; when null, it reads the Input System (WASD, mouse delta, E) each frame. Smoke and tests set `overrideIntent`.
- Camera (D-027, Q6): `Sofi` pivot at the feet; capsule 1.2 m tall, centre (0, 0.6, 0); `CameraRig` child at local (0, 1.0, 0); `Camera` child of the rig; step bob moves only `Camera` local Y. The rig is a swappable child (Q15).
- `Interactor`: on interact, `Physics.OverlapCapsule` from Sofi's feet to feet + 2.2 m up, radius 1.2 (so it covers her full reach height; the switch is at y 1.6), `QueryTriggerInteraction.Collide`. Keep colliders with an `IInteractable` whose horizontal (XZ) distance from the feet to `collider.ClosestPoint(feet + up * 1.6)` is ≤ 1.2 m; pick the nearest. No aiming, no sphere at the feet.
- `Switch`: `requiresPluto` (true in the scene); without Pluto near (`PlutoFollower.isNear(switch, 2.0)`), `Interact` does nothing; with Pluto near, it asks `PlutoAssist` to flip it at the top of the rise; without `requiresPluto`, it flips directly. A flip invokes the `UnityEvent onFlipped`, which the builder wires (persistent listener) to `GameEvents.RaiseSwitchFlipped`.
- `PlutoFollower`: idles at (−3.5, 0.8, 3.5) until Sofi is within 2.0 m or `Call()` runs, then follows with `Vector3.SmoothDamp`. Exposes `bool isNear(Vector3 target, float range)` (horizontal distance) and `bool isNear(Component target, float range)`. Sheen = colour lerp through a `MaterialPropertyBlock` on Pluto's renderer (`_BaseColor` for URP Lit, `_Color` for Standard) when within 2.0 m of any `IInteractable` or the `CableGap` marker. Never write `sharedMaterial` or `Greybox_Grey.mat`; the walls must not change colour and the tracked `.mat` must not change in Play mode. Sphere collider radius 0.25, trigger, kinematic Rigidbody: Pluto never pushes Sofi.
- `PlutoAssist` exposes `public bool IsAssisting { get; }` (true from rise start until return ends).
- `Greybox.unity` is generated (P2 rule): run `Build()` once per builder change in this phase and commit the regenerated scene here.
- `PlutoStretch`: arms after `SwitchFlipped`; triggers once when Pluto is within 2.0 m of `CableGap`: move 0.4 s, stretch 0.8 s, the `CableLine` joins (gap closed), `GameEvents.RaiseCircuitClosed()`, then back to follow.
- Q11 (click hint, D-029) stays open: no on-screen hint unless the product owner answers. First click locks the pointer silently.

## Out of scope for P3

- `TonePlayer`, `SmokeRunner`, `SmokeSteps`, `Beacon` → **P4**
- Other Pluto forms, hold-to-interact, any UI text besides the version
- Real art for the stretch (steering T5 asks only whether the sphere reads)

## P3.0 — Sofi

**What:** Write `Scripts/Player/SimpleController.cs` (with `PlayerIntent`): Rigidbody (freeze rotation X/Z, interpolate) + `CapsuleCollider`; walk 2.0 m/s from `move`; yaw on the body, pitch on `CameraRig` clamped −80…80° at 0.1 °/pixel; bob 0.02 m at 1.8 Hz on `Camera` local Y, 0 when still; pointer lock on first click (skipped when `overrideIntent` is set). Builder adds the components and `CameraRig`, and creates the `Camera` under `CameraRig` instead of the P2 root `Camera` (which the builder no longer writes).

**Files:** `Scripts/Player/SimpleController.cs` (+ `.meta`), `Editor/GreyboxSceneBuilder.cs`, `Scenes/Greybox.unity`

**Deliverable:** EditMode `Tests/EditMode/SofiCameraTests.cs` passes: at rest, `CameraRig` world Y − `Sofi` feet Y = 1.0 ± 0.01. Command: the EditMode line from `apps/game-unity/README.md` → exit 0.

## P3.1 — Interaction and switch

**What:** Write `Scripts/Player/Interactor.cs` and `Scripts/Systems/Switch.cs` per the locked decisions. Builder puts the switch cube at (2.5, 1.6, −4.9) with a `BoxCollider`, `Switch` (`requiresPluto = true`), and the persistent `onFlipped` → `GameEvents.RaiseSwitchFlipped` listener.

**Files:** `Scripts/Player/Interactor.cs`, `Scripts/Systems/Switch.cs` (+ `.meta`), `Editor/GreyboxSceneBuilder.cs`, `Scenes/Greybox.unity`

**Deliverable:** EditMode `Tests/EditMode/SwitchGatingTests.cs` passes, driving everything **through `Interactor`** with Sofi's feet at the smoke stand point (2.5, 0, −4.2) and the switch cube at (2.5, 1.6, −4.9) (call `Physics.SyncTransforms()` after placing objects). If physics queries return nothing in EditMode, move `SwitchGatingTests` to `Tests/PlayMode/` (same assertions, one `yield return new WaitForFixedUpdate()` after setup); do not weaken the test or bypass `Interactor`:

- `Interactor` finds the `Switch` (it is the selected interactable);
- with `requiresPluto` and Pluto 5 m away, interacting raises nothing (`SwitchFlippedRaised` false);
- with Pluto within 2.0 m, interacting starts the assist (`PlutoAssist.IsAssisting` true);
- with Sofi at spawn (0, 0, 0), `Interactor` finds nothing.

EditMode command → exit 0.

## P3.2 — Pluto follows, assists, stretches

**What:** Write `Scripts/Pluto/PlutoFollower.cs`, `Scripts/Pluto/PlutoAssist.cs` (rise 0.5 s to switch height → flip → return 0.5 s), `Scripts/Pluto/PlutoStretch.cs` per the locked decisions. Builder adds all three to `Pluto` at the idle point and wires references (Sofi, Switch, CableGap, CableLine, GameEvents). Rebuild the scene and re-check GUID stability.

**Files:** the three `.cs` files + `.meta`, `Editor/GreyboxSceneBuilder.cs`, `Scenes/Greybox.unity`, `Tests/EditMode/GreyboxLayoutTests.cs` (assert the new wiring)

```bash
"$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.Build -logFile $U/Logs/p3-build.log
```

**Deliverable:** build exits 0; `git diff --quiet -- $U/Assets/_Game/ScriptableObjects/GameEvents.asset.meta $U/Assets/_Game/Scenes/Greybox_Grey.mat.meta $U/Assets/_Game/Scenes/Greybox_Grey.mat` exits 0 (after the PlayMode run too, so the sheen never wrote the shared material); `find $U/Assets/_Game/Scripts -name '*.cs' | wc -l` → prints 12; EditMode and PlayMode commands → exit 0.

## P3.3 — Editor playthrough and T5 finding

**What:** Open the project in the Editor GUI, open `Greybox.unity`, press Play, and play the loop by hand: E at the switch with Pluto idle; walk to Pluto so it wakes; E at the switch with Pluto near; walk to the gap; watch the stair lights (no tone yet). Close the Editor afterwards.

**Files:** `docs/programs/02-unity-greybox-slice/README.md`

**Deliverable (manual):** one dated README Notes line, for example "2026-12-…, Unity <patch> Editor Play: E with Pluto idle did nothing; Pluto woke at <x> m; switch lit the room; gap closed; stair lights climbed bottom to top." Plus one Notes line answering steering T5: does the stretched sphere read as a bridge, or is a cylinder swap needed (finding, not a fix in this program unless it is a one-line scale change)? If the agent cannot drive the Editor by hand, write "NOT RUN by agent (<reason>)" for the playthrough and leave T5 for the product owner's P5.3 playtest; do not invent observations.

**Phase gate:**

```bash
scripts/check.sh
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform EditMode -testResults $PWD/$U/Logs/editmode-results.xml -logFile $U/Logs/editmode.log
"$UNITY" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testResults $PWD/$U/Logs/playmode-results.xml -logFile $U/Logs/playmode.log
! find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep .
```

API smoke: N/A.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh`, plus the recorded EditMode and PlayMode commands
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P3 Sofi interaction and Pluto`. Stage explicitly: `apps/game-unity/Assets/_Game` (only `.cs`, `.unity`, `.mat`, `.asset`, `.meta`, removed `.gitkeep`), `apps/game-unity/README.md` if changed, `docs/programs/02-unity-greybox-slice/README.md`. Not `evidence.md`. After staging, `git diff --name-only -- apps/game-unity/Assets apps/game-unity/ProjectSettings` and `git ls-files --others --exclude-standard -- apps/game-unity/Assets apps/game-unity/ProjectSettings` → no hits.
5. Do not push.
6. Set the P3 row in `docs/programs/02-unity-greybox-slice/README.md` to done, with the commit SHA and the test counts from the results XML. This edit rides in the P4 commit.
7. Open Next immediately.

**Next:** [P4_EXECUTION.md](./P4_EXECUTION.md)
