#!/usr/bin/env bash
# Program 02 acceptance criteria (steering.md § Acceptance criteria) as commands.
# Run: scripts/accept.sh docs/programs/02-unity-greybox-slice  → writes evidence.md
# `pending` rows must be replaced by the phase named in the comment (general-plan.md). None may remain at P5.
source "$(git rev-parse --show-toplevel)/scripts/accept.sh"

U=apps/game-unity
B=$U/Build/WebGL
PS=${P02_PS:-$U/ProjectSettings/ProjectSettings.asset}   # P02_PS points AC4 at an altered copy for the negative check
# Editor for AC3a/AC6/AC7. accept.sh runs a fresh bash, so the agent's shell UNITY is not inherited unless exported.
UNITY=${UNITY:-/Applications/Unity/Hub/Editor/$(sed -n 's/^m_EditorVersion: //p' $U/ProjectSettings/ProjectVersion.txt 2>/dev/null)/Unity.app/Contents/MacOS/Unity}
# Scope base for AC8c/AC9: main at the Program 01 merge (PR #2), where Program 02's branch starts.
BASE=${P02_BASE:-8792a463}

check  AC1  "Unity 6000.3.x pinned" \
  grep -q '^m_EditorVersion: 6000\.3\.' $U/ProjectSettings/ProjectVersion.txt
check  AC2  "16 runtime scripts + scene builder, each with .meta" \
  sh -c "n=\$(find $U/Assets/_Game/Scripts -name '*.cs' | wc -l | tr -d ' '); [ \"\$n\" = 16 ] || { echo \"Scripts/*.cs = \$n\"; exit 1; }
         test -f $U/Assets/_Game/Editor/GreyboxSceneBuilder.cs || { echo 'no GreyboxSceneBuilder.cs'; exit 1; }
         for f in \$(find $U/Assets/_Game/Scripts $U/Assets/_Game/Editor -name '*.cs'); do test -f \"\$f.meta\" || { echo \"no meta: \$f\"; exit 1; }; done"
# Same line as apps/game-unity/README.md Commands. BuildWebGL() never calls Build(), so it writes no tracked file.
check  AC3a "WebGL release build from the recorded batch command" \
  "$UNITY" -batchmode -quit -projectPath $U -executeMethod Observatory.Greybox.EditorTools.GreyboxSceneBuilder.BuildWebGL -logFile $U/Logs/build-webgl.log
# Portable byte count (wc -c works on macOS and Linux).
check  AC3b "Compressed WebGL build < 10 MB (10485760 bytes)" \
  sh -c "s=\$(find $B -type f -exec cat {} + | wc -c | tr -d ' '); echo \"\$s bytes\"; [ \"\${s:-0}\" -gt 0 ] && [ \"\$s\" -lt 10485760 ]"
# Values read from the file GreyboxSceneBuilder.ApplyProjectSettings() wrote (P1.1): Brotli = 0, OpenGLES3 = 0x0b, stripping High = 3.
check  AC4  "WebGL settings: WebGL2, Brotli, threading off, stripping High, heap 2048" \
  sh -c "f=$PS
         grep -A3 'm_BuildTarget: WebGLSupport' \$f | grep -q 'm_APIs: 0b000000\$' || { echo 'graphics APIs not OpenGLES3 only'; exit 1; }
         grep -A3 'm_BuildTarget: WebGLSupport' \$f | grep -q 'm_Automatic: 0' || { echo 'graphics APIs automatic'; exit 1; }
         grep -q '^  webGLCompressionFormat: 0\$' \$f || { echo 'compression not Brotli'; exit 1; }
         grep -q '^  webGLThreadsSupport: 0\$' \$f || { echo 'threads on'; exit 1; }
         grep -q '^  webGLDecompressionFallback: 0\$' \$f || { echo 'decompression fallback on'; exit 1; }
         grep -q '^  webGLMaximumMemorySize: 2048\$' \$f || { echo 'max memory not 2048'; exit 1; }
         grep -A3 '^  managedStrippingLevel:' \$f | grep -q '^    WebGL: 3\$' || { echo 'stripping not High'; exit 1; }"
human  AC5  "Manual Chrome playthrough (dated checklist in README notes)"
# Same line as apps/game-unity/README.md Commands. Smoke_Succeeds asserts every step <= 3.85 s and the smoke_success beacon;
# Smoke_ForcedFailure_BeaconsWithinTimeout disables step 3 and asserts the smoke_failure beacon within 5.5 s.
check  AC6  "?smoke=1 success beacon and forced-failure beacon within 5 s" \
  sh -c "\"$UNITY\" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testFilter Observatory.Greybox.Tests.PlayMode.SmokeTests -testResults \$PWD/$U/Logs/smoke-results.xml -logFile $U/Logs/smoke.log || { echo 'smoke tests failed'; exit 1; }
         grep -E '^\[smoke\] step [1-6] [A-Za-z]+ [0-9.]+\$' $U/Logs/smoke.log"
# Same lines as apps/game-unity/README.md Commands. -runTests without -quit: exit 0 = all pass, 2 = a test failed.
# -testResults must be absolute; Unity resolves a relative path against the project folder.
check  AC7  "EditMode + PlayMode tests green (tone, camera height, switch gating, light order)" \
  sh -c "\"$UNITY\" -batchmode -projectPath $U -runTests -testPlatform EditMode -testResults \$PWD/$U/Logs/editmode-results.xml -logFile $U/Logs/editmode.log || { echo 'EditMode failed'; exit 1; }
         \"$UNITY\" -batchmode -projectPath $U -runTests -testPlatform PlayMode -testResults \$PWD/$U/Logs/playmode-results.xml -logFile $U/Logs/playmode.log || { echo 'PlayMode failed'; exit 1; }"
absent AC8a "No generated Unity folders in git status" \
  sh -c "git status --short --untracked-files=all $U | grep -E '/(Library|Temp|Logs|UserSettings|Build)/'"
absent AC8b "No art or audio files added under Art/ or Audio/" \
  sh -c "git ls-files $U/Assets/_Game/Art $U/Assets/_Game/Audio | grep -vE '(\.gitkeep|\.meta)$'"
absent AC8c "No image, model, or audio file added by this program" \
  sh -c "git diff --name-only --diff-filter=A $BASE...HEAD | grep -iE '\.(png|jpe?g|tga|psd|exr|hdr|fbx|obj|glb|gltf|blend|wav|mp3|ogg|m4a)$'"
absent AC9  "Changes stay in scope (Unity app, this program, slice doc, review bookkeeping, repo checks)" \
  sh -c "git diff --name-only $BASE...HEAD | grep -vE '^(apps/game-unity/|docs/programs/02-unity-greybox-slice/|docs/game-design/greybox-slice.md|docs/game-design/ideas.md|\.revy/review-context.json|\.agent/review-context.json|\.agent/manifest.json|\.cursor/BUGBOT.md)'"   # manifest: Q13 approved 2026-12-13; ideas.md: product owner asked to push all on the branch, 2026-12-13
human  AC10 "Commit per phase; Bugbot clean once before the last push; pushed on the product owner's word"
human  AC11 "README checklist ticked; open D-rows re-listed or answered"
human  AC12 "Feel gate: dark to light reads as wonder with a hint of spooky (D-031)"
check  REPO "scripts/check.sh is green" scripts/check.sh
