#!/usr/bin/env bash
# Program 02 acceptance criteria (steering.md § Acceptance criteria) as commands.
# Run: scripts/accept.sh docs/programs/02-unity-greybox-slice  → writes evidence.md
# `pending` rows must be replaced by the phase named in the comment (general-plan.md). None may remain at P5.
source "$(git rev-parse --show-toplevel)/scripts/accept.sh"

U=apps/game-unity
B=$U/Build/WebGL
# Editor for AC3a/AC6/AC7. accept.sh runs a fresh bash, so the agent's shell UNITY is not inherited unless exported.
UNITY=${UNITY:-/Applications/Unity/Hub/Editor/$(sed -n 's/^m_EditorVersion: //p' $U/ProjectSettings/ProjectVersion.txt 2>/dev/null)/Unity.app/Contents/MacOS/Unity}
# Scope base for AC8c/AC9. P0 replaces this with the SHA Program 02 starts from (PR #2 also carries Program 01).
BASE=${P02_BASE:-origin/main}

check  AC1  "Unity 6000.3.x pinned" \
  grep -q '^m_EditorVersion: 6000\.3\.' $U/ProjectSettings/ProjectVersion.txt
check  AC2  "16 runtime scripts + scene builder, each with .meta" \
  sh -c "n=\$(find $U/Assets/_Game/Scripts -name '*.cs' | wc -l | tr -d ' '); [ \"\$n\" = 16 ] || { echo \"Scripts/*.cs = \$n\"; exit 1; }
         test -f $U/Assets/_Game/Editor/GreyboxSceneBuilder.cs || { echo 'no GreyboxSceneBuilder.cs'; exit 1; }
         for f in \$(find $U/Assets/_Game/Scripts $U/Assets/_Game/Editor -name '*.cs'); do test -f \"\$f.meta\" || { echo \"no meta: \$f\"; exit 1; }; done"
pending AC3a "WebGL release build from the recorded batch command"                  # P1 fills: "$UNITY" -batchmode … -executeMethod GreyboxSceneBuilder.BuildWebGL (never calls Build(); no tracked writes)
# Portable byte count (wc -c works on macOS and Linux).
check  AC3b "Compressed WebGL build < 10 MB (10485760 bytes)" \
  sh -c "s=\$(find $B -type f -exec cat {} + | wc -c | tr -d ' '); echo \"\$s bytes\"; [ \"\${s:-0}\" -gt 0 ] && [ \"\$s\" -lt 10485760 ]"
pending AC4  "WebGL settings: WebGL2, Brotli, threading off, stripping High, heap 2048" # P1 fills: grep the real keys/enum values in ProjectSettings.asset
human  AC5  "Manual Chrome playthrough (dated checklist in README notes)"
pending AC6  "?smoke=1 success beacon and forced-failure beacon within 5 s"         # P4 fills: PlayMode smoke test command
pending AC7  "EditMode + PlayMode tests green (tone, camera height, switch gating, light order)" # P2 fills; P3/P4 extend
absent AC8a "No generated Unity folders in git status" \
  sh -c "git status --short --untracked-files=all $U | grep -E '/(Library|Temp|Logs|UserSettings|Build)/'"
absent AC8b "No art or audio files added under Art/ or Audio/" \
  sh -c "git ls-files $U/Assets/_Game/Art $U/Assets/_Game/Audio | grep -vE '(\.gitkeep|\.meta)$'"
absent AC8c "No image, model, or audio file added by this program" \
  sh -c "git diff --name-only --diff-filter=A $BASE...HEAD | grep -iE '\.(png|jpe?g|tga|psd|exr|hdr|fbx|obj|glb|gltf|blend|wav|mp3|ogg|m4a)$'"
absent AC9  "Changes stay in scope (Unity app, this program, slice doc, review bookkeeping, repo checks)" \
  sh -c "git diff --name-only $BASE...HEAD | grep -vE '^(apps/game-unity/|docs/programs/02-unity-greybox-slice/|docs/programs/01-docs-and-skills-align/|docs/game-design/greybox-slice.md|\.revy/review-context.json|\.agent/review-context.json|\.cursor/BUGBOT.md)'"
human  AC10 "Commit per phase; Bugbot clean once before the last push; pushed on the product owner's word"
human  AC11 "README checklist ticked; open D-rows re-listed or answered"
human  AC12 "Feel gate: dark to light reads as wonder with a hint of spooky (D-031)"
check  REPO "scripts/check.sh is green" scripts/check.sh
