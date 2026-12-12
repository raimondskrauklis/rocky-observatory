# docs/programs/02-unity-greybox-slice/P1_EXECUTION.md

# P1 — Web build spike (execution)

Phase **P1** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md), [steering.md](./steering.md). **P1 only.**

**Goal:** An empty scene builds to WebGL2 within budget from a recorded batch command, and loads in Chrome.

**Push:** first-push

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately. A Deliverable is green only when you ran its command in this session and saw the expected result.

## Decisions locked for P1

- Shell setup (from P0): `U=apps/game-unity` and `UNITY=` built from `ProjectVersion.txt`. Close the Editor before every batch run. Logs go to `apps/game-unity/Logs/`.
- URP first; fall back to Built-in only if URP breaks the WebGL build or the budget, and log why in README Notes (D-023). On fallback, delete `Assets/_Game/Settings/` and use the Standard shader for the grey material later.
- Web build: WebGL2 only (no WebGPU), wasm32, threading off, Brotli, Managed Stripping High, max memory 2048, Decompression Fallback **off**, release build, no LTO for development builds (D-024).
- Project settings are applied **by code**: `GreyboxSceneBuilder.ApplyProjectSettings()` uses `PlayerSettings`, `GraphicsSettings`, and `QualitySettings` APIs (or `SerializedObject` on the settings asset where no API exists, such as Active Input Handling). No hand edits to `ProjectSettings/*.asset` (D-025 applies the same rule to settings). `Packages/manifest.json` may be edited by hand; it is a plain dependency list.
- `Assets/_Game/Editor/GreyboxSceneBuilder.cs` is the only editor script (approved extra, general plan file-count table). Namespace `Observatory.Greybox.EditorTools`, `public static class GreyboxSceneBuilder`. All entry points are `public static void` and call `EditorApplication.Exit(0|1)` only when `Application.isBatchMode`.
- In P1, `Build()` writes a near-empty `Assets/_Game/Scenes/Greybox.unity` (one `Camera` at the origin, nothing else) and puts it at Build Settings index 0. P2 replaces its body with the full layout.
- Until P2 adds assembly definitions, `GreyboxSceneBuilder.cs` compiles into the default editor assembly, which already sees URP and Input System.
- `apps/game-unity/tools/serve_webgl.py`: Python standard library only, about 30 lines, binds `127.0.0.1` only, serves `*.br` with `Content-Encoding: br` and the right `Content-Type` for the uncompressed name (`.wasm` → `application/wasm`, `.js` → `application/javascript`, `.data` → `application/octet-stream`).
- Push opens the Program 02 PR (D-007: the product owner chose this cadence on 2026-12-12).

## Out of scope for P1

- Gameplay, scene layout, `GameEvents` → **P2**
- Test assemblies and the test command → **P2**
- `.agent/manifest.json` → asked in **P2** (Q13)

## P1.0 — Packages

**What:** In `apps/game-unity/Packages/manifest.json`, add `com.unity.render-pipelines.universal`, `com.unity.inputsystem`, and `com.unity.test-framework` (if missing), at the versions the 6000.3 editor offers (use the version Unity resolves into `packages-lock.json`; do not guess a version that does not resolve). Remove template packages the slice does not use if present: `com.unity.timeline`, `com.unity.visualscripting`, `com.unity.multiplayer.center`, `com.unity.collab-proxy`, `com.unity.ai.navigation`, `com.unity.ugui` (`VersionDisplay` uses `OnGUI`). Keep `com.unity.ide.*` and `com.unity.modules.*`. Run one batch open to resolve.

**Files:** `apps/game-unity/Packages/manifest.json`, `apps/game-unity/Packages/packages-lock.json`

```bash
"$UNITY" -batchmode -quit -projectPath $U -logFile $U/Logs/p1-packages.log
```

**Deliverable:** the first three exit 0, the last two print nothing.

```bash
grep -q '"com.unity.render-pipelines.universal"' $U/Packages/manifest.json
grep -q '"com.unity.inputsystem"' $U/Packages/manifest.json
grep -q '"com.unity.test-framework"' $U/Packages/manifest.json
grep -nE '"com\.unity\.(timeline|visualscripting|multiplayer\.center|collab-proxy|ai\.navigation|ugui)"' $U/Packages/manifest.json
grep -nE 'error CS|Compilation failed|Cannot resolve' $U/Logs/p1-packages.log
```

## P1.1 — Project settings by code

**What:** Create `Assets/_Game/Editor/GreyboxSceneBuilder.cs` with `ApplyProjectSettings()`. It:

- sets Active Input Handling to **Input System Package (New)** only;
- creates `Assets/_Game/Settings/Greybox_URP.asset` and `Assets/_Game/Settings/Greybox_URP_Renderer.asset` **only if missing**, assigns the pipeline asset in Graphics settings and in every Quality level, and leaves one Quality level (remove the rest through `SerializedObject` on `QualitySettings`, or log in README Notes why not);
- applies D-024 for WebGL: graphics APIs = `OpenGLES3` only with automatic off; compression Brotli; threads off; decompression fallback off; `ManagedStrippingLevel.High` for `NamedBuildTarget.WebGL`; maximum memory 2048; `PlayerSettings.WebGL.linkerTarget` wasm; development build off.

Run it, then a second batch open, because Active Input Handling needs an Editor restart before later batch runs.

**Files:** `apps/game-unity/Assets/_Game/Editor/GreyboxSceneBuilder.cs` (+ `.meta`), `apps/game-unity/Assets/_Game/Editor.meta`, `apps/game-unity/Assets/_Game/Settings/**`, `apps/game-unity/ProjectSettings/*.asset`

```bash
"$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.ApplyProjectSettings -logFile $U/Logs/p1-settings.log
"$UNITY" -batchmode -quit -projectPath $U -logFile $U/Logs/p1-reopen.log
```

**Deliverable:** both runs exit 0; then read the generated keys and record them.

```bash
grep -nE 'activeInputHandler|webGLCompressionFormat|webGLThreadsSupport|webGLDecompressionFallback|webGLMaximumMemorySize|webGLMemorySize|webGLLinkerTarget|managedStrippingLevel|WebGL' $U/ProjectSettings/ProjectSettings.asset
ls $U/Assets/_Game/Settings/Greybox_URP.asset $U/Assets/_Game/Settings/Greybox_URP_Renderer.asset
```

Copy the printed lines into README Notes and map each value to its enum (for example `WebGLCompressionFormat.Brotli`, `ManagedStrippingLevel.High`, `GraphicsDeviceType.OpenGLES3`) from the Unity scripting reference for this patch. Do not trust remembered enum numbers.

## P1.2 — AC4 from the real file

**What:** Replace the `pending AC4` line in `acceptance.sh` with a `check AC4` that greps the exact keys and values P1.1 printed: WebGL graphics API list = OpenGLES3 only (no WebGPU) with automatic off, Brotli, threads off, stripping High for WebGL, memory 2048, decompression fallback off. Prove the check can fail: run it once against a temp copy with one value changed.

**Files:** `docs/programs/02-unity-greybox-slice/acceptance.sh`

**Deliverable:** AC4 passes on the real file and fails on the altered copy.

```bash
scripts/accept.sh docs/programs/02-unity-greybox-slice; grep -E '^\| AC4 \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md
```

Then copy `$U/ProjectSettings/ProjectSettings.asset` to `/tmp/ps.asset`, change the compression value, point the AC4 greps at `/tmp/ps.asset` by hand once, and see exit 1. Write one Notes line: "AC4 negative check: failed as expected on altered copy, <date>".

## P1.3 — Build command and empty scene

**What:** Add `Build()` (P1 version: empty `Greybox.unity` with one `Camera`, saved, Build Settings index 0) and `BuildWebGL()` to `GreyboxSceneBuilder.cs`. `BuildWebGL()` calls `Build()` first, then `BuildPipeline.BuildPlayer` for `BuildTarget.WebGL` with the Build Settings scenes to `Build/WebGL` (relative to the project), `BuildOptions.None`, and exits 1 unless `report.summary.result == BuildResult.Succeeded`. Time the run.

**Files:** `apps/game-unity/Assets/_Game/Editor/GreyboxSceneBuilder.cs`, `apps/game-unity/Assets/_Game/Scenes/Greybox.unity` (+ `.meta`), `apps/game-unity/ProjectSettings/EditorBuildSettings.asset`, `apps/game-unity/README.md`, `docs/programs/02-unity-greybox-slice/acceptance.sh`

```bash
time "$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.BuildWebGL -logFile $U/Logs/build-webgl.log
```

**Deliverable:** the build exits 0, and both checks pass.

```bash
ls $U/Build/WebGL/index.html $U/Build/WebGL/Build/*.wasm.br
find $U/Build/WebGL -type f -exec cat {} + | wc -c    # → prints N < 10485760
```

Then: write the exact build line into `apps/game-unity/README.md` **Commands**, and replace the `pending AC3a` line in `acceptance.sh` with `check AC3a` running that same command (it must still exit non-zero on a failed build). Copy the byte count, the `real` time, the Unity patch, and "URP" or "Built-in (reason)" into README Notes from the command output. Over 5 MB (5242880): investigate and write what you found (D-024).

## P1.4 — Local server and Chrome

**What:** Write `apps/game-unity/tools/serve_webgl.py` per the locked decision. Serve the build, check the headers, load it in desktop Chrome (or the Cursor browser tab; read its console through CDP `Runtime.evaluate` / `Log.enable`). If Chrome refuses Brotli over `http://127.0.0.1`, keep the measured build, make a second playtest build with Decompression Fallback on (a `BuildWebGLPlaytest()` entry point that does not touch the measured settings), and record both sizes.

**Files:** `apps/game-unity/tools/serve_webgl.py`, `apps/game-unity/README.md`, `docs/programs/02-unity-greybox-slice/README.md`

```bash
python3 $U/tools/serve_webgl.py $U/Build/WebGL 8765 &
sleep 1
curl -sI "http://127.0.0.1:8765/Build/$(basename $(ls $U/Build/WebGL/Build/*.wasm.br))" | grep -iE 'content-encoding: br|content-type: application/wasm'
kill %1
```

**Deliverable:** curl prints both header lines, and the server refuses a non-loopback bind (`grep -n "127.0.0.1" $U/tools/serve_webgl.py` hits; no `0.0.0.0`). Manual: one dated README Notes line, "2026-12-…: empty-scene WebGL build loaded in Chrome <version>, no console errors, <N> bytes, Brotli direct | fallback build".

**Phase gate:**

```bash
scripts/check.sh
scripts/accept.sh docs/programs/02-unity-greybox-slice; grep -cE '^\| (AC1|AC3a|AC3b|AC4|AC8a|AC8b|AC8c|AC9) \|.*\| PASS \|' docs/programs/02-unity-greybox-slice/evidence.md   # → prints 8
find apps/game-unity docs/programs/02-unity-greybox-slice -type f -not -path '*/Library/*' -not -path '*/Build/*' -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} + | grep . && exit 1 || true
```

API smoke: N/A. No HTTP routes (the local server is a dev tool, not an API).

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.
Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main; the program's own `feat/02-unity-greybox-slice` (one program = one PR, D-006)
2. Lint: `scripts/check.sh` (`.agent/manifest.json` `test_commands["**"]`, D-014)
3. Phase gate above — green (run now, not remembered)
4. Commit: `feat(02-unity-greybox-slice): P1 web build spike`. Stage explicitly: `apps/game-unity/Packages`, `apps/game-unity/ProjectSettings`, `apps/game-unity/Assets/_Game/Editor`, `apps/game-unity/Assets/_Game/Editor.meta`, `apps/game-unity/Assets/_Game/Settings`, `apps/game-unity/Assets/_Game/Settings.meta`, `apps/game-unity/Assets/_Game/Scenes`, `apps/game-unity/tools`, `apps/game-unity/README.md`, `docs/programs/02-unity-greybox-slice/acceptance.sh`, `docs/programs/02-unity-greybox-slice/README.md`. Not `Build/`, not `evidence.md`.
5. No PR yet — skip Revy.
6. Push (opens PR; includes P0 commit): `git push -u origin feat/02-unity-greybox-slice`, then `gh pr create --base main --title "feat(02-unity-greybox-slice): Unity grey-box slice builds for WebGL" --body "<goal, link to docs/programs/02-unity-greybox-slice/README.md, P0–P1 done, P2–P6 follow on this PR>"`. Use ship-changes **from Push onward** (already committed — do not commit again).
7. Confirm PR URL. Write it in this folder's README Notes in the P2 commit. Revy starts — do not fetch or fix comments yet.
8. Open Next immediately.

Set the P1 row in `docs/programs/02-unity-greybox-slice/README.md` to done with the commit SHA and the byte count; this edit rides in the P2 commit.

**Next:** [P2_EXECUTION.md](./P2_EXECUTION.md)
