# docs/programs/02-unity-greybox-slice/findings.md

# Program 02 — Unity Grey-Box Slice: findings

**Status:** baseline for the general plan. Written by the supervisor (Grok Bot), 2026-12-12 (Europe/Riga).
**Verified against:** the Mac checkout `~/projects/observatory`, branch `docs/readme-align`, read-only (`cat -n`, `find`, `ls`, `grep`) on 2026-12-12 ~19:00.
**Tags:** **[V]** verified by reading the file or running a read-only command; **[A]** assumption, general Unity knowledge, or not yet checked on this machine.
**Line numbers drift** with edits. Citations below are to `docs/game-design/greybox-slice.md` unless another file is named; re-read before relying on them.

---

## F1 — Current state of `apps/game-unity/` [V]

- It is a folder scaffold only. `find apps/game-unity -type f` returns 17 files, **all `.gitkeep`**:
  - `Assets/_Game/{Scenes,Prefabs,Audio,ScriptableObjects}/`
  - `Assets/_Game/Art/{Textures,Materials,Models,ImportPresets}/`
  - `Assets/_Game/Scripts/{Core,Pluto,Audio,Telemetry,Systems,Player}/`
  - `Assets/_Game/Tests/{PlayMode,EditMode}/`
  - `Assets/ThirdParty/`
- `ProjectSettings/` and `Packages/` are **empty directories** — no `ProjectVersion.txt`, no `manifest.json`. It is not yet a Unity project; the Editor must generate those (Q1, Q12).
- The scaffold's script folders match the slice doc's file table exactly (Core, Player, Pluto, Audio, Telemetry, Systems). `Art/` and `ThirdParty/` stay empty in this program.
- `.gitignore` already ignores `apps/game-unity/{Library,Temp,Obj,Logs,Build,Builds,UserSettings}/` plus the same names at root [V]. `.meta` files are therefore tracked by default and must be committed with their assets [A, standard Unity practice].
- Nothing else exists yet: no `tools/`, `packages/`, `infrastructure/`, `docs/adr/`, no `apps/api` [V] — so there is **no real telemetry endpoint** to hit (the slice expects a mock anyway, line 43).

## F2 — The slice, as the doc states it

| Topic | What `greybox-slice.md` says | Line |
|:---|:---|:---|
| Purpose | Smallest Unity Web build that proves every technical seam; "If Sofi and Pluto do not feel right as capsules, nothing else matters" | 7 |
| Rooms | Floor plane, four crude-cube walls, doorway to a smaller room; tower base, generator room, stairwell as three connected boxes | 11 |
| Sofi | Capsule/cube; WASD, mouse look, E to interact; slight bounce; camera exactly **1.0 m above the capsule's feet**; looks up at a tall ceiling | 12 |
| Pluto | Sphere following Sofi at a small offset; colour/sheen change near an interactable; no form changes | 13 |
| Switch | Cube on wall at adult chest height; E alone does nothing (Sofi too short) | 14 |
| Pluto assist | Near switch + E: Pluto lerps up, switch flips, Pluto returns ("grey-box Pluto-Hand") | 15 |
| Light | One point light, off by default; switch turns it on | 16 |
| Generator room | Dark box + LineRenderer cable with visible gap; Pluto near gap stretches (sphere → stretched sphere/cylinder); gap closes; "a second light turns on in the stairwell" | 17 |
| Stairwell | Tall narrow box, three point lights spaced vertically, on bottom→top, **0.5 s apart**, when the circuit closes | 18 |
| Tone | Single sine, **440 Hz, 0.5 s**, gentle attack/release, "when the stair lights are all on" | 19 |
| Smoke mode | `?smoke=1`; walk to switch, Pluto assist, flip, walk to generator room, stretch, walk into stairwell until tone; beacon success to `/api/v1/telemetry` (mock = console log); **5 s per step**, else beacon failure | 20 |
| Seams proved | Web build, child-scale controller, interaction, companion, assist, stretch, light-state group, tone, beacon, build-size baseline, "dark → light feeling" | 24–36 |
| Not in slice | No art/textures/Blender/Astra/GLB; no Pluto forms beyond stretched sphere; no voice/music; no real telemetry; no save/load/pause/UI beyond version text; no story/spider; no CI; no Docker/Droplet/deploy | 40–47 |
| Files | 1 scene + **15** C# files under `apps/game-unity/Assets/_Game/` (see F3) | 49–68 |
| Smoke steps | Seven numbered steps; each step 5 s timeout fires `SmokeFailure` | 118–126 |
| Tone method | `AudioClip.Create` with generated `float[]` sine; `TonePlayer.PlayTone(float frequency, float duration)`; hardcoded 440 Hz / 0.5 s call | 130 |
| Success criteria | Builds to WebGL and loads in Chrome locally; Sofi moves/looks, Pluto follows; assist flow; stretch + stair lights + tone; `?smoke=1` runs unattended and beacons success; **whole build compressed < 10 MB** (cubes + scripts should be < 2 MB; > 5 MB means wrong build settings) | 134–139 |
| Open questions in the doc | Exact 6000.3.x patch (pinned in `ProjectSettings/ProjectVersion.txt`); URP vs Built-in (URP planned, revert to Built-in and record a finding if it complicates Web); whether sphere-stretch is good enough or needs a cylinder swap | 143–145 |

## F3 — The files the slice needs [V] (all under `apps/game-unity/Assets/_Game/`)

Scene: `Scenes/Greybox.unity`.

C# (**15**, not 14 — see D1): `Player/SimpleController.cs`, `Player/Interactor.cs`, `Core/IInteractable.cs`, `Systems/Switch.cs`, `Pluto/PlutoFollower.cs`, `Pluto/PlutoAssist.cs`, `Pluto/PlutoStretch.cs`, `Systems/LightGroup.cs`, `Systems/LightSequence.cs`, `Audio/TonePlayer.cs`, `Core/GameEvents.cs` (ScriptableObject bus: `SwitchFlipped`, `CircuitClosed`, `TonePlayed`, `SmokeSuccess`, `SmokeFailure`), `Telemetry/Beacon.cs`, `Core/SmokeRunner.cs`, `Core/ISmokeStep.cs`, `Core/VersionDisplay.cs`. (Table, lines 53–68.)

Contracts in the doc:
- **Input / interaction:** `IInteractable.Interact(GameObject actor)`; `Interactor` raycasts or trigger-checks on E and calls it; `Switch` has `requiresPluto`; if true and Pluto not near → no-op, else fires a `UnityEvent` (lines 56–57).
- **Camera:** child of Sofi at local `(0, 1.0, 0)` (line 113) — see D2.
- **Companion:** `PlutoFollower` exposes `isNear(Vector3 target, float range)` (line 58); `PlutoAssist` lerps to switch, flips, lerps back (59); `PlutoStretch` bridges the cable gap and raises an event (60).
- **Lights:** `LightGroup.TurnOn()/TurnOff()`; `LightSequence.PlaySequence()` with configurable delay (61–62). Lights are toggled **by events, not by the switch directly** (line 32).
- **Smoke:** `SmokeRunner` reads `?smoke=1`, runs `ISmokeStep` list (`IEnumerator RunSmokeStep()`); `Beacon` also implements `ISmokeStep` (65–67).

## F4 — The machine [V]

- No Unity Hub, no Unity editor: `ls /Applications | grep -i unity` empty; `/Applications/Unity/Hub/Editor` missing; `find / -maxdepth 4 -iname "Unity*.app"` empty; no `~/Library/Application Support/Unity*`. (An editor could be elsewhere, but nothing is on standard paths.) → **Q1 is a hard prerequisite.**
- Present: Google Chrome and Safari (`/Applications`); 604 GiB free disk; Cursor.
- Git: branch `docs/readme-align`, uncommitted `.gitignore`, `assets/`, `docs/programs/…` changes belong to other work — Program 02 must not touch them.
- `.agent/manifest.json`: `apps/game-unity/**` is an *available* scope but `default_scope` is `["docs/**"]`; `test_commands` is `{}`; its note says "Do not invent pipenv/ruff or Unity batch commands" and "pack ADAPT has no C# recipe". So Unity test/build commands must be **discovered and run green once**, then recorded — not guessed (Q13). The manifest's `hosting.note` said "Private GitHub" when this was written; Program 01 P1 changed it to public (Q18, done).

## F5 — Platform constraints the slice must respect [V] (`docs/initial-planning/game-platform-base-plan_v2.1.md`)

- Unity **6.3 LTS (6000.3.x)**, pinned in `ProjectSettings/ProjectVersion.txt` and CI (lines 65, 116, 331). Do not use 6.0 LTS.
- WebGL 2 now, WebGPU later; wasm32, **threading off**, COOP/COEP off (lines 527, 594).
- Budgets (lines 352–372): initial download ≤ 50 MB (aim 30), Brotli, heap ≤ 2 GB (`Maximum Memory Size = 2048`), Managed Stripping High, LTO **release only**. The slice's own bar (< 10 MB) is stricter and is the one that applies here.
- Smoke mode definition (line 372): `?smoke=1` auto-plays to the main playable state and beacons success to `/api/v1/telemetry`.
- `docs/game-design/art-direction-prompt.md:17`: URP, WebGL 2 primary target.

## F6 — Source-of-truth tie-in to Episode 1 scenes [V]

The slice is the grey-box version of **Scene 1 "Power"** (`docs/game-design/episode-01/scenes/01-power.md`), borrowing only mechanics, never content:

| Slice element | Scene canon | Kept in slice? |
|:---|:---|:---|
| Switch too high; Pluto assists | Lever "at adult chest height, far above Sofi's head"; **Pluto: Hand**, player *holds* interact | Yes, but **press E** (slice line 12 wins) |
| Cable gap bridged by Pluto | **Pluto: Conductor** pours a strand across the cut cable | Yes, as stretched sphere/cylinder |
| Stair lights climb bottom→top ~0.5 s apart | "bulbs up the spiral stair… one at a time, bottom to top, about half a second apart" | Yes |
| Light groups | Three groups: lever-box lamp, stairwell, red dish rim light | **Two + main light only**; red dish light, lever-box lamp, hum, spider, second dead-end cable are **out** |
| Eye height 1.0 m | `opening.md` ("Sofi's eye height (1.0 m)"), `02-dish.md` ("The camera at 1.0 m makes the gear a wall") | Yes |
| Tone | `world.md` tone rules; Pluto's ripple tone is Pluto's voice, distinct from the Voice | The 440 Hz sine is a **synth seam test**, not language |

Scene 2 (crossword lock, drive room, gallery) and Scene 0 (forest, dish, Puddle/Walker/Lens) are **not** in the slice. `scenes/README.md`: crafting paused after Scene 2 because scenes 0–2 are "enough for the grey-box slice".

## F7 — Tone and public-repo rules [V]

- `corpus/viraclatvia/fiction-boundaries.md:11` — "No Cyrillic on screen." Line 14 — "The place is broken, not ruined. Everything can be fixed."
- `vision.md` decision 3 and the feeling loop: loneliness → curiosity → agency → wonder → pull; "The places are lonely, not frightening" (`world.md`).
- Slice line 36: "The dark → light feeling… should already feel like something." This is a human judgement (Q20).
- The repo is public: no secrets in the client (`.cursorrules`), no camera media, no personal data in the beacon payload.

---

## Discrepancies found in the slice doc (D) — need a ruling, not a guess

| # | Discrepancy | Where | Proposed ruling |
|:---|:---|:---|:---|
| D1 | Task and the programs index say "14 C# scripts"; the doc's table lists **15** C# files plus one scene | 53–68 | Count is 15; fix the number wherever it is quoted (Q16) |
| D2 | Camera "exactly 1.0 m above the **feet**" (line 12) vs scene sketch: Sofi root at y=1.0 and Camera local (0, 1.0, 0) (lines 93, 113). If the root is the capsule centre the camera ends at ~2.0 m | 12, 93, 113 | Rule is **world camera Y − feet Y = 1.0 m**; rig the pivot at the feet (Q6) |
| D3 | Layout contradictions: "second room behind a doorway" (17) but sketch puts the generator at (3, 0.5, −4) inside the 10×10 room; Sofi starts at z=5 which is the wall line of a ±5 room; stairwell is "a tall narrow box" but absent from the object list | 11, 17, 85, 93, 99 | IDE resolves a concrete layout in the general plan (Q7) |
| D4 | Tone trigger stated three ways: "when the stair lights are all on" (19); "on CircuitClosed" (130); smoke step 6 waits for `TonePlayed` after walking into the stairwell (123) | 19, 123, 130 | Fire after the **last stair light** (matches success criteria 137); needs a completion signal not in the 5-event bus (Q8) |
| D5 | "A second light turns on in the stairwell" vs three stair lights | 17, 18 | Three stair lights; line 17 is shorthand |
| D6 | "Three groups: room, stairwell" lists two | 32 | Two groups + the sequence; Scene-1's third (dish light) is out (Q19) |
| D7 | Typo `SmokSuccess` | 123 | `SmokeSuccess` as in the `GameEvents` list |
| D8 | Smoke step list (7 steps) never says how "Move Sofi to…" is done: teleport, scripted input, or navigation | 118–126 | Q9 |
| D9 | "No UI beyond the version text" vs browsers requiring a user click to lock the pointer and start audio | 44 | Q11 |
| D10 | `Beacon` implements `ISmokeStep`, but a beacon is the *reporter*, not a step | 65 | Keep `Beacon` a reporter called by `SmokeRunner`; `ISmokeStep` implemented by step classes (peer-review item) |
| D11 | Programs index (`docs/programs/README.md`, other worker) lists `02-unity-baseline` and `03-greybox-slice` separately; this folder is `02-unity-greybox-slice` and absorbs the baseline | — | Q17 |

---

## Verified vs assumption — what not to trust yet

| Claim | Tag |
|:---|:---|
| `apps/game-unity/` is only `.gitkeep` files; `ProjectSettings/`, `Packages/` empty | [V] |
| Unity is not installed in standard locations on the Mac | [V] (negative search) |
| 6000.3.x is the pinned line and supported to Dec 2027 | [V] in docs; [A] that it is current/available in Hub today |
| URP works in a Unity 6.3 WebGL2 build without extra pain at this scale | [A] — the slice itself says verify, fall back to Built-in |
| `Application.absoluteURL` exposes the page query string in WebGL (for `?smoke=1`); in the Editor it does not, so an Editor/command-line toggle is needed | [A] |
| Browsers need a user gesture for pointer lock and for starting WebAudio; smoke mode in an unattended browser may have neither | [A] |
| `AudioClip.Create` with a sine buffer works on WebGL | [A] — well-known, but prove it in this build |
| `UnityWebRequest` POST to a relative `/api/v1/telemetry` is possible from WebGL; CORS irrelevant same-origin, relevant if hit on another origin | [A] |
| A `< 10 MB` compressed build is achievable with cubes + scripts | [A] — slice says < 2 MB expected |
| Unity batch-mode build/test commands for this project | [A] — **not yet discovered**; do not invent (manifest note) |

---

## Decisions Registry

**locked** = do not reopen. **proposed** = supervisor leans this way; the IDE agent may accept or counter in `general-plan.md` with a reason; the product owner can veto. **open** = needs the product owner.

| Q | Question | Status | Answer / proposal |
|:---|:---|:---|:---|
| Q1 | Who installs Unity and creates the project in `apps/game-unity/`? Nothing is installed (F4); `ProjectSettings/` and `Packages/` are empty | **open — the product owner** | Proposal: the product owner installs Hub + a 6000.3.x LTS editor with WebGL Build Support and opens/creates the project **in place** (keeping `Assets/_Game/` and the `.gitkeep` tree), URP 3D template; IDE agent then verifies and pins. P0 of the plan is blocked until this is done |
| Q2 | Editor line | **locked** | 6000.3.x LTS; exact patch = what is installed, recorded in `ProjectVersion.txt` and the log (slice line 143; platform plan 116) |
| Q3 | URP or Built-in | **locked (with escape)** | Try URP first; if it complicates the WebGL build, revert to Built-in and record a finding (slice line 144) |
| Q4 | Web build settings | **locked** | WebGL2, wasm32, threading off, Brotli, Managed Stripping High, heap 2048, no LTO for dev builds (F5). Target < 10 MB compressed; > 5 MB → investigate before accepting |
| Q5 | Input API | proposed | **Input System package**, reading Keyboard/Mouse directly; the controller consumes an abstract "intent" (move, look, interact) so smoke mode and tests can drive it without fake devices. IDE may counter with Legacy Input if the package causes WebGL trouble — log it |
| Q6 | Camera height (D2) | proposed | World camera Y − feet Y = 1.0 m ± 0.01; capsule ~1.2 m tall for a ~7-year-old [A]; pivot at feet; an EditMode/PlayMode test asserts it |
| Q7 | Concrete room layout (D3) | proposed — IDE decides in general plan | Constraints: three connected boxes (tower base → generator room → stairwell); switch out of Sofi's reach at adult chest height (~2.0 m per sketch); generator + cable gap in the second room; stair lights at y≈1, 2.5, 4 (sketch line 89); Sofi starts inside the first room. Write the final coordinates into `general-plan.md` |
| Q8 | Tone trigger (D4) | proposed | `CircuitClosed` starts `LightSequence`; tone plays **after the last stair light**; add one completion signal (e.g. `StairLightsOn`) to `GameEvents` or a `LightSequence` UnityEvent. Smoke step 6 then waits for `TonePlayed` as written |
| Q9 | How smoke moves Sofi/Pluto (D8) | proposed | Drive the **real controller** through the intent abstraction (straight-line steering toward a waypoint, collisions on) so the walk is genuinely tested; fall back to teleport only if physics makes it flaky, and log it. Pluto's assist/stretch triggers via the real components |
| Q10 | Beacon realism | proposed | `Beacon` has a serialized endpoint URL; default **empty = console-log mock** (slice lines 20, 43). The `UnityWebRequest` POST path exists and compiles for WebGL, minimal JSON `{event, version, step, elapsed_ms}`, **no personal data**. Real endpoint is Program 14's |
| Q11 | Browser gestures vs "no UI" (D9) | **open — the product owner** (low stakes) | Proposal: allow one tiny, non-intrusive "click to look around" hint (and implicit audio unlock) that disappears after the first click; smoke mode bypasses it. Alternative: no hint, first click locks the pointer silently. Note the exception in `greybox-slice.md` if accepted |
| Q12 | Who authors `Greybox.unity` | proposed | Scene is **generated by code**: an `Editor/GreyboxSceneBuilder.cs` menu item (also callable from batch mode) so the scene is reproducible and reviewable ("assets are code", `asset-pipeline.md` principle). This is a **16th, editor-only C# file** — an approved addition to the doc's list. Hand-writing scene YAML is discouraged |
| Q13 | Test harness | proposed | Unity Test Framework. **EditMode:** tone buffer (sample count, peak amplitude, ~0 at first/last sample, 440 Hz via zero-crossings), `Switch` gating (`requiresPluto`), camera height, `LightSequence` order/delays (with a fake clock if possible). **PlayMode:** one smoke run. Discover the actual batch commands on the Mac, run them green, then record them in `.agent/manifest.json` `test_commands` **only on the product owner's OK** (manifest edit); otherwise document in the program log |
| Q14 | Version text source | proposed | `Application.version` (PlayerSettings bundle version) instead of a separate `version.txt`; the doc allows either "or hardcoded" (line 68) — one source, no extra file |
| Q15 | Camera mode | **locked for this slice** | First-person at 1.0 m (slice line 12). The real camera decision (first-person vs low third-person) is **Program 07**; keep the rig a swappable child object |
| Q16 | Fix the doc as we learn | proposed | At closeout the IDE agent edits `docs/game-design/greybox-slice.md`: 15 C# files (+ editor builder if kept), `SmokeSuccess` typo, tone trigger, resolved layout, camera rule, measured build size — and updates the programs index text that says "14 scripts" |
| Q17 | Index overlap: `02-unity-baseline` + `03-greybox-slice` vs this single program (D11) | **open — the product owner / index owner** | Proposal: Program 02 = baseline + greybox (baseline is its P0, too small to stand alone); index row 02 renamed `02-unity-greybox-slice`, row 03 retired or reused; Program 05 depends on 02 (and 04) |
| Q18 | Manifest said "Private GitHub" (F4) | **done — Program 01** | `.agent/manifest.json` hosting note now says public (Program 01 P1) |
| Q19 | Scene-1 extras (dish red light, lever-box lamp, hum, spider, dead-end cable, hold-to-interact) | **locked out** | Not in the slice; they belong to Programs 11/13 |
| Q20 | "Done when… the creator feels something" (roadmap Phase 2) | **open — the product owner** | Subjective gate: the product owner plays the build and says whether dark → light reads as wonder-with-a-hint-of-spooky (not grim, not sterile). Closeout is blocked on this word |

---

## Evidence commands (re-run before trusting the tables)

```bash
cd ~/projects/observatory
find apps/game-unity -type f | sort                                  # F1
ls apps/game-unity/ProjectSettings apps/game-unity/Packages           # F1 (empty)
cat -n docs/game-design/greybox-slice.md                              # F2/F3
sed -n 352,372p docs/initial-planning/game-platform-base-plan_v2.1.md # F5
ls /Applications | grep -i unity; ls /Applications/Unity/Hub/Editor   # F4
grep -n "Cyrillic\|not ruined" corpus/viraclatvia/fiction-boundaries.md
find apps/game-unity -type f -exec perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/' {} +   # must stay empty (macOS grep has no -P)
```


## What broke / what surprised us

2026-12-13, after P4 (agent):

- The empty URP scene is already 8.25 MB compressed (engine + URP shaders + UI Toolkit + Input System). The slice added only about 130 KB. The 5 MB "something is wrong" line in the slice doc assumed Built-in with no packages. With URP, about 8 MB is the floor unless engine modules are stripped.
- Disk Size + LTO saves about 0.5 MB but triples build time (about 5–6 min against 1:46). It is fine for release; development builds stay without LTO (D-024).
- Unity resolves a relative `-testResults` against the project folder, not the working directory. Results silently landed in `apps/game-unity/apps/game-unity/Logs/` until every command used `$PWD/…`.
- `EditorSceneManager.NewScene` unloads assets that nothing references yet, so the builder must load the material and `GameEvents` after it, not before.
- Persistent `UnityEvent` listeners added by `UnityEventTools` are Runtime Only, so they do not fire in EditMode tests. The tests check the wiring and the behaviour separately.
- Smoke bugs were in the harness, not the game. `WalkTo` compared the target's y with the feet's y instead of z. And the two PlayMode smoke tests share static latches on the `GameEvents` asset, so the second test read the first test's failure until it waited for its own run to start.
- In a background Chromium tab the smoke run still passes in game time (12.0 s), but wall clock stretched to about 38 s because the browser throttled frames. Smoke timings are game-time, so the 5 s timeouts still hold.
