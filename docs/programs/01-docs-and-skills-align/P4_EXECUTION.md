# docs/programs/01-docs-and-skills-align/P4_EXECUTION.md

# P4 — Design docs match the RT-32 (execution)

Phase **P4** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P4 only.**

**Goal:** Current design text describes the RT-32 dish.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P4

- Scene 0 chain is power → dish drive → receiver → antenna. Anything past Scenes 0–2 is the words `TBD — Program 08`.
- The ten general decisions in `vision.md` stay. Edit candidate-map row 1, and the Episode 1 sentence that says "power, dome, telescope, receiver".
- The hero-prop example is the Scene 1 generator, flagged for the product owner in this folder's README note. It is a template slot: the class line stays a template, and the example must not change the generator's scene budget (set piece, ≤ 3,000 tris). The GDD set-piece row stays as Scene 1 wrote it.
- `docs/story/` stays untouched. No new scenes, Voice name, or camera choice.
- Do not push. Do not run Bugbot.

## Out of scope for P4

- `art-direction.md`, `episodes.md`, and `places.md` → recorded in **P6**
- Reference-library pointers → **P5**
- Steering edits

## P4.0 — GDD

**What:** Replace dome and optical-telescope wording that is still current. Keep the superseded-history note. Where the text describes work past Scenes 0–2, write `TBD — Program 08`.

**Files:** `docs/game-design/episode-01/GDD.md`

**Deliverable:** the phase-gate grep on this file shows hits only in the superseded-history note.

## P4.1 — Roadmap and pipeline example

**What:** Hero-prop lines in the roadmap and the worked example in the asset pipeline use the Scene 1 generator under the template rule above. Rewrite the silhouette line for that example slot. Do not move the generator off the GDD set-piece row.

**Files:** `docs/game-design/roadmap.md`, `docs/game-design/asset-pipeline.md`, `docs/game-design/episode-01/GDD.md`

**Deliverable:** `grep -nE 'hero_telescope|telescope tube|fork mount' docs/game-design/roadmap.md docs/game-design/asset-pipeline.md` exits 1.

## P4.2 — craft-scene

**What:** Replace the dome-room example and the four-space list with the scenes README map. Delete the sentence that the opening scene is not on the current list. State that `corpus/viraclatvia/facts.md` is populated, with `fiction-boundaries.md` beside it. `task-opening-scene.md` matches that, including the "currently empty" lines, and treats `opening.md` as accepted.

**Files:** `.cursor/skills/craft-scene/SKILL.md`, `.cursor/skills/craft-scene/task-opening-scene.md`

**Deliverable:** `grep -nE 'facts.md.*empty|populate as needed|currently empty' .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md` exits 1.

## P4.3 — Vision row and scene status

**What:** Candidate-map row 1 describes the RT-32, not a small optical observatory. The Episode 1 contract sentence becomes power → dish drive → receiver → antenna. The game-design README scene-status row matches the scenes README (opening accepted).

**Files:** `docs/game-design/vision.md`, `docs/game-design/README.md`

**Deliverable:** `grep -n 'power, dome, telescope, receiver' docs/game-design/vision.md` exits 1, and the ten numbered general decisions are unchanged.

**Phase gate:**

```bash
grep -nEi 'dome|optical|telescope tube|hero_telescope|fork mount' \
  docs/game-design/episode-01/GDD.md \
  docs/game-design/roadmap.md \
  docs/game-design/asset-pipeline.md \
  .cursor/skills/craft-scene/SKILL.md \
  .cursor/skills/craft-scene/task-opening-scene.md \
  docs/game-design/vision.md \
  docs/game-design/README.md
echo '--- criterion 4 ---'
if grep -nE 'facts.md.*empty|populate as needed|currently empty' .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md; then
  exit 1
fi
if grep -n 'opening scene is not on the current list' .cursor/skills/craft-scene/SKILL.md .cursor/skills/craft-scene/task-opening-scene.md; then
  exit 1
fi
```

The ship gate is green only after a hand review of the first grep. A hit is green only when the line is an explicit superseded or history note. Any other hit fails the gate. The script's exit code alone is not green. API smoke: N/A. No HTTP routes in this phase.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green, including the hand review of every `dome` / `optical` hit
4. Set the P4 row in `docs/programs/01-docs-and-skills-align/README.md` to done, and add a one-line note that the hero-prop example is the Scene 1 generator, pending confirm. Then commit only that README, `docs/game-design/episode-01/GDD.md`, `docs/game-design/roadmap.md`, `docs/game-design/asset-pipeline.md`, `.cursor/skills/craft-scene/SKILL.md`, `.cursor/skills/craft-scene/task-opening-scene.md`, `docs/game-design/vision.md`, and `docs/game-design/README.md`: `feat(01-docs-and-skills-align): P4 RT-32 design docs`. Do not stage `.gitignore` or `assets/`.
5. Do not push.
6. Do not edit the README after this commit. The P4 row is already done.
7. Open Next immediately.

**Next:** [P5_EXECUTION.md](./P5_EXECUTION.md)
