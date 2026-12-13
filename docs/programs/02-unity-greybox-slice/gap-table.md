# Gap table — Program 02 closeout

Source: `evidence.md` from `scripts/accept.sh` on the P4 tip (`fc7390cb`): 12/16 pass. Only the human rows fail.

| Gap | Severity | Action |
|:---|:---|:---|
| AC5 — manual Chrome playthrough not confirmed by the product owner (the agent could not drive keys, mouse look, or pointer lock) | high (blocks closeout) | human |
| AC10 — commit per phase, Bugbot once before the last push, push on the product owner's word | high (blocks closeout) | human (asked in P6) |
| AC11 — README checklist ticked; open D-rows re-listed or answered | medium | human (asked in P6) |
| AC12 — feel gate: dark → light reads as wonder with a hint of spooky (Q20, D-031) | high (blocks closeout) | human |
| API smoke | N/A | no HTTP routes; beacon endpoint empty |
| T5 — product owner playtest 2026-12-13: "i see two kinda tubes are broken cable on floor … just gab between tubes" and did not see the sphere stretch. The bridge fired by itself, possibly while Sofi faced away | medium | fixed this commit: `PlutoStretch` waits until Sofi is within 3 m of the gap and facing it (±60°); `PlutoTests.StretchWaitsUntilSofiFacesTheGap` added. Slower hold, Pluto glow, and a cylinder swap were offered and not chosen. Re-check in the next playtest |
| Product owner playtest 2026-12-13: Pluto "kind not see following" (offset 0.6 m behind Sofi = off camera) | medium | fixed this commit on the product owner's choice: follow offset now 0.9 m **ahead** (0.5 right, 0.8 up). Differs from general-plan.md Tunables (0.6 m behind); the plan is not edited (supervisor baseline) |
| Product owner playtest 2026-12-13, round 2: 0.9 m ahead "covers some viewpoint", not natural | medium | fixed on the product owner's choice (supersedes the row above): trail behind the right shoulder (0.6 right, 0.9 up, 0.5 back) while walking, peek at 60 % scale low right after 1.5 s still, 0.5 m hold radius (Game AI Pro 2 ch. 35, Ellie). PlayMode tests cover trail/peek and hold |
| Product owner playtest: no keyboard look up/down | low | fixed this commit: R looks up, F looks down (60°/s); the mouse still works once the pointer is locked |
| Product owner playtest: at the gap "i walk nothing happens" | medium | partly fixed this commit: watch range 3 m. The bridge also needs the switch flipped first and Pluto awake; README Controls now says so. Re-check in the next playtest |
| A "ring" object seen in a corner on first look (product owner playtest) | low | follow-up: the scene builds no ring. Most likely Pluto's sphere at its idle point (−3.5, 0.8, 3.5), seen dark against the walls. Confirm in the next playtest |
| Smoke steps ≤ 3.85 s | — | met in P4: slowest is WalkToGap, 3.19 s in the editor and 3.33 s in the browser |
| Build over 5 MB (8,383,583 bytes) | low | follow-up: investigated in P1/P4 (D-024). The engine + URP floor is 8.25 MB. Levers are engine-module stripping and dropping UI Toolkit. It stays under the 10 MB budget |
| Q11 — "click to look around" hint vs no UI (D-029) | low | human |
| Q17 — retire or reuse programs-index row 03 (D-030) | low | human (index owner) |
| Q20 — feel gate (D-031) | high | human (same as AC12) |
| Product owner playtest 2026-12-13: left/right arrows sidestepped instead of turning | medium | fixed this commit: arrows set `PlayerIntent.turn` (120°/s) and A/D still sidestep; `SofiTurnTests` added |
| Smoke wall-clock in a background tab (about 38 s for 12 s of game time) | info | none: timeouts are game-time by design |
| Revy PR #3: `Interactor` overlap queries every layer | low | partly fixed: the query ignores triggers (Pluto's sphere is never a candidate) and interactables register in `OnEnable` (no scene scan). Deferred: a dedicated `Interactable` layer when the first real level adds many colliders |
| Revy PR #3 (INFO): unused built-in modules in `Packages/manifest.json` | low | deferred: engine-module stripping is the recorded size lever (P1 notes) if content pushes the build toward 10 MB |
| Revy PR #3 (INFO): `SimpleController` sets `linearVelocity` each physics tick | low | deferred: fine on the flat grey-box; switch to `MovePosition` or forces when stairs or slopes become walkable |
| Smoke in a hidden browser tab never starts (no animation frames) | info | none: run `?smoke=1` in a visible tab; a CI runner needs a headed browser |
