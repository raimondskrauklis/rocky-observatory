# docs/programs/02-unity-greybox-slice/steering.md

# Program 02 — Unity Grey-Box Slice: steering

**Owner:** The product owner. **Written by:** supervisor (Grok Bot), 2026-12-12. **Evidence:** [findings.md](findings.md).
Change this file only on the product owner's word. (2026-12-12: Bugbot cadence and push rules updated on the product owner's word to match `AGENTS.md` and the shared PR #2.) The IDE agent never edits it; it records disagreement in the `README.md` checklist notes instead.

## Goal

A Unity 6.3 LTS **WebGL2** build of `docs/game-design/greybox-slice.md` exists in `apps/game-unity/`: Sofi (capsule) walks and looks at a 1.0 m eye height, Pluto (sphere) follows and helps, one switch lights the room, Pluto bridges a cable gap, three stair lights climb with a tone, and `?smoke=1` plays the whole thing unattended and beacons success. Every technical seam in the slice's "What this proves" table is proven or has a recorded finding, and the measured compressed build size is on record.

## Scope

**In**

1. Unity project baseline in `apps/game-unity/`: pinned 6000.3.x, URP-or-Built-in decision, Input System decision, WebGL2 player settings per the budgets, `.gitignore`/`.meta` hygiene (T1, T2).
2. The 15 C# files and `Scenes/Greybox.unity` from the slice doc, plus the approved editor-only scene builder if Q12 stands (T3–T6).
3. Tests for pure logic and one smoke PlayMode run; discovery of real Unity build/test commands (T7).
4. Measured build size and a "what broke" record; doc corrections to `greybox-slice.md` (T8).
5. Program bookkeeping: `general-plan.md`, `P*_EXECUTION.md`, README checklist, review-context entry per the Program 01 pattern.

**Out**

- Any Blender, Astra, GLB/FBX import, textures, final shaders, post-processing, skyboxes beyond Unity defaults.
- Pluto forms beyond sphere/stretched sphere (no Lens, Puddle, Walker, Hand, Ladder as forms); no spider; no dish red light, lever-box lamp, hum or second dead-end cable (Q19).
- Voice, music, any audio file; the only sound is the generated tone. No text on screen except the version (and the Q11 hint if approved).
- Real telemetry endpoint, `apps/api`, `apps/web`, CI, Docker, Droplet, deploy, Sentry.
- Save/load, pause menu, settings, dialogue, story, scenes 0, 2–5.
- The camera-mode decision (Program 07), art direction (Program 06), asset import (Program 05).
- Editing `vision.md`, `docs/programs/README.md`, `.agent/manifest.json` (unless the product owner approves the `test_commands` change in Q13), or anything outside this program's folder and `apps/game-unity/` — **except** the `greybox-slice.md` corrections in T8.
- Pushing without the product owner's word, opening new PRs, enabling Git LFS, committing `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/` output.

## Locked decisions

Do not reopen: **Q2, Q3 (with its escape), Q4, Q15, Q19**. Proposed rows (**Q5–Q10, Q12–Q14, Q16, Q18**) may be accepted or countered in `general-plan.md` with a one-line reason. **Open and not yours to decide: Q1, Q11, Q17, Q20** — raise them in the checklist notes if they block you.

Tone guard (public repo): *broken, not ruined*; child-lens wonder, slightly spooky, never grim; no Cyrillic, no Soviet propaganda or militaristic imagery on screen or in any file. The grey-box has no signage, so the guard is mostly about not inventing any.

## Cross-cutting (every phase ships these)

- Offline play and Web build budgets are not weakened (platform plan lines 352–372). No network call is required to play.
- No secrets, personal data, or camera media in the client or the repo.
- Facts are sourced or marked invented; scene-derived behaviour cites `01-power.md`, never copies story content into the slice.
- Docs sync: whatever is added or renamed updates `apps/game-unity` README (create a short one if useful), `docs/game-design/greybox-slice.md`, and this program's README in the same commit.
- Bugbot runs once, immediately before the last push, only when that execution file says so (`AGENTS.md`). Push only on the product owner's word, on PR #2 with Program 01 (product owner, 2026-12-12).
- Unity-specific: commit `.meta` files with their assets; never commit generated folders; scene and prefab serialisation stays text (Force Text) so diffs are reviewable [A].
- Keep scripts small and boring; no frameworks, no DI containers, no third-party packages beyond Unity's own (Input System, Test Framework, URP).

## Inputs to read, in order

1. `AGENTS.md`, `.cursorrules`, `.agent/manifest.json`
2. [../README.md](../README.md) — convention + index (read-only)
3. This file, then [findings.md](findings.md)
4. `docs/game-design/greybox-slice.md` (all of it — it is the spec)
5. `docs/game-design/vision.md` — "General decisions", "The feeling loop", "What this means for the platform"
6. `docs/game-design/episode-01/scenes/01-power.md` (mechanics only), `opening.md` and `02-dish.md` (eye height 1.0 m only)
7. `docs/game-design/world.md` — tonal language rules (so the test tone is not mistaken for the language)
8. `docs/initial-planning/game-platform-base-plan_v2.1.md` lines 331 and 352–372 (editor pin, Web Build Budgets, smoke mode)
9. `corpus/viraclatvia/fiction-boundaries.md` (tone rules)
10. The planning skills: `create-general-plan`, then later `architecture-peer-review`, `create-execution-plan`, `phase-execution`

## Tasks (outcomes, not steps)

| # | Outcome |
|:---|:---|
| T1 | **Prereq verified.** A Unity 6000.3.x editor with WebGL Build Support is installed, `apps/game-unity/` is a valid project (Q1), `ProjectSettings/ProjectVersion.txt` pins the version, the project opens with zero errors, and the `Assets/_Game/` scaffold is intact. If Unity is still missing the agent stops with a clear note — no fake or hand-written project files |
| T2 | **Baseline build.** Render pipeline decided (Q3), Input System decided (Q5), WebGL2 settings match Q4, an empty scene builds to `Build/` and loads in Chrome from a local server, and its compressed size is recorded. The real batch/CLI build command is discovered and recorded (not invented) |
| T3 | **Greybox scene.** `Greybox.unity` contains the three connected boxes (tower base, generator room, stairwell) per the layout fixed in the general plan (Q7): crude cubes, one dark-grey material, a doorway, switch at adult chest height, generator box, cable line with a visible gap, three stair point lights, one main point light (off), Sofi, Pluto, camera, managers. Preferably generated by the editor builder (Q12) so it is reproducible |
| T4 | **Sofi and interaction.** WASD, mouse look, slight step bounce, camera at world 1.0 m above her feet (Q6), E interaction through `Interactor` → `IInteractable`. `Switch` with `requiresPluto` does nothing for Sofi alone |
| T5 | **Pluto and the circuit.** Follower with near-interactable sheen/colour change; assist (rise, flip, return); stretch across the gap (sphere → stretched sphere/cylinder; Q-note on whether it reads); `LightGroup` and `LightSequence` driven by `GameEvents`, not by the switch directly; stair lights bottom→top 0.5 s apart |
| T6 | **Tone, smoke and beacon.** `TonePlayer` generates the 440 Hz / 0.5 s sine with gentle attack/release and plays it after the last stair light (Q8); `SmokeRunner` reads `?smoke=1` (Editor/CLI toggle for non-WebGL runs), runs the seven steps with a 5 s per-step timeout through the real components (Q9); `Beacon` reports success or failure to the mock (log) and has a compile-clean POST path (Q10); version text in a corner |
| T7 | **Verification.** EditMode tests for tone buffer, switch gating, camera height, sequence order; one PlayMode smoke test; a manual Chrome playthrough of the loop; a deliberate failure run (disable one step) that beacons failure inside the timeout. Real Unity test commands discovered, run green once, then recorded per Q13 |
| T8 | **Close the loop.** Measured numbers (compressed build size, build time, load-to-playable time, Unity patch, URP/Built-in) written into the README notes and `greybox-slice.md`; doc corrections per Q16; a short "what broke / what surprised us" list added to the end of this program's `findings.md` log by the IDE agent (supervisor owns the rest of the file); review-context entry returned to `active_program: null`; open Q rows re-listed |

## Acceptance criteria (pass/fail)

1. `apps/game-unity/ProjectSettings/ProjectVersion.txt` exists and its `m_EditorVersion` starts with `6000.3.`.
2. Every file in the slice doc's table exists at its stated path under `apps/game-unity/Assets/_Game/` with its `.meta`; any addition (e.g. `Editor/GreyboxSceneBuilder.cs`) is listed in the README notes. `find apps/game-unity/Assets/_Game/Scripts -name '*.cs' | wc -l` equals 15 plus approved extras.
3. WebGL build completes without errors from a documented command or documented Editor steps; **total compressed build output < 10 MB** (investigate and log if > 5 MB); the number is in the README notes.
4. Settings check: WebGL2 (no WebGPU), threading off, Brotli, Managed Stripping High, wasm32 heap 2048 — verified by reading `ProjectSettings/ProjectSettings.asset` (or the editor builder's settings code) and recorded.
5. Manual: in desktop Chrome from a local server, Sofi moves and looks; Pluto follows; pressing E at the switch **without** Pluto does nothing; **with** Pluto the room light turns on; walking to the gap with Pluto closes the cable and the stair lights climb bottom→top; the tone plays after the last one. Recorded as a dated checklist in the notes.
6. `?smoke=1` runs the entire sequence with no input and logs the success beacon; the forced-failure run logs the failure beacon within the 5 s step timeout.
7. Tests: EditMode tests pass for — tone buffer has `44100 × 0.5` (or the chosen rate × 0.5) samples, peak ≤ 1.0, first and last samples within 0.01 of 0, and a 440 Hz zero-crossing rate; camera world Y − feet Y = 1.0 ± 0.01; `Switch` with `requiresPluto=true` and Pluto far away does not fire its event; `LightSequence` turns lights on in list order with the configured delay (± 0.1 s in PlayMode or exact with a fake clock). The commands used are recorded.
8. Hygiene: `git status --short` shows no `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/`; no file under `Assets/_Game/Art/` or `Audio/` other than `.gitkeep`/`.meta`; no image, model or audio file added by this program; `find apps/game-unity docs/programs/02-unity-greybox-slice -type f -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} +` → no hits.
9. Scope check: nothing outside `apps/game-unity/`, `docs/programs/02-unity-greybox-slice/`, and the T8 doc corrections changed; `.agent/manifest.json` changed only if the product owner approved Q13.
10. `git log --oneline` shows a local commit per phase; Bugbot clean once, immediately before the last push; pushed only on the product owner's word.
11. README checklist fully ticked, notes carry the numbers from criteria 3–7, and Q1, Q11, Q17, Q20 are re-listed as open or marked answered with the product owner's words.
12. **Human gate (Q20):** The product owner plays the build and says the dark → light moment feels right. The program is not closed without that word.

## Handoff instructions

- Prompt 01 asks for `general-plan.md` only. After supervisor review: prompt 02 (`architecture-peer-review`), 03 (`create-execution-plan`), 04 (`phase-execution` loop). The supervisor writes each prompt after reading the previous result.
- At start and end of every prompt: update the checklist in this folder's [README.md](README.md). Tick only your own boxes under **### IDE Agent** and rewrite the **Notes** line (date, one line, commit SHA, open questions). No `status.md` file, no log tables.
- Blocked (typically Q1: no Unity)? Leave the box unticked, write one Notes line saying what you need and from whom, and stop. Do not stub Unity files by hand to get past it. Do not guess on Q1, Q11, Q17, Q20.
- A routine can poll progress with: `grep -n '^- \[' docs/programs/02-unity-greybox-slice/README.md`.
- Push only when the product owner says so, on the existing PR #2. Never push while Revy is `pending` / `in_progress` / `queued`.

