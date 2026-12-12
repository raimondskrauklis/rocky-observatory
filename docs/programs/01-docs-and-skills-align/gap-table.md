# Gap table — Program 01 closeout

## Grep output

### Planning-skill KP leftovers (`crit1`)

Clean — no hits in `create-findings`, `create-general-plan`, `create-execution-plan`.

### Architecture-peer-review legacy terms (`crit1` + `wide`)

Clean — no hits for `market_calculator`, `monolith`, `CALC-02`, `precedent wave`, or KP leftovers.

### RT-32 stale wording

```
docs/game-design/episode-01/GDD.md:50:**Superseded in part by Scene 0 (accepted).** VIRAC is a radio dish; there is no dome or optical telescope. The chain becomes **power → dish drive (the dish turns) → receiver → antenna**, and is re-crafted scene by scene in `scenes/`. The table below is the pre-VIRAC draft, kept until each row is replaced.
```

This is the explicit superseded-history note in the GDD; green.

### craft-scene empty-corpus wording

Clean — no `facts.md.*empty`, `populate as needed`, or `currently empty`.

### GitHub visibility private wording

Clean — no `private` around `raimondskrauklis/rocky-observatory` in `.cursorrules`, `.agent/manifest.json`, or the devops/bootstrap docs.

## Gap table

| Gap | Severity | Action |
|:---|:---|:---|
| API smoke | N/A | no HTTP routes in this program |
| `docs/programs/01-docs-and-skills-align/steering.md` is referenced by the README and the planning workflow but does not exist in this folder | low | supervisor — create steering when the next prompt is written |
| `docs/game-design/art-direction.md` still contains dome/telescope/optical references (lines 17, 41, 73, 74, 87, 93) | low | Program 06 — lock the look / art-direction refresh |
| `docs/game-design/episodes.md` Episode 1 row still says "Power, dome, telescope, old receiver" | low | Program 06 or 08 — episode map refresh after scenes 3–5 are crafted |
| `docs/game-design/places.md` VIRAC row says "RT-32 radio antenna + optical" and the learning ladder still lists optical-telescope lessons for Episode 1 | low | Program 06 or 08 — places / learning ladder refresh |
| Q9 (public-vs-private workflow) stays open | low | supervisor — decide with Raimonds when the first supervisor-side routine needs to read the Mac disk |
| Q10 is locked public; P1 completed the visibility edits | — | done — no action |
| Reference text (`manifest.csv`/`manifest.json`) is uncommitted; `reference-text-check.md` records the required columns | — | done — no action; manifests stay untracked until Raimonds accepts the column set |

## Doc changes

| Doc | Change |
|:---|:---|
| `.cursorrules` | "Private GitHub" → "Public GitHub" |
| `.agent/manifest.json` | Hosting note: "Private GitHub" → "Public GitHub" |
| `docs/devops/README.md` | "Product git is private GitHub" → "public GitHub" |
| `docs/devops/DEVOPS_FINDINGS.md` | Q9: "private" → "public" |
| `docs/devops/DEVOPS_GENERAL_PLAN.md` | Push line: "private" → "public" |
| `docs/skills-bootstrap/README.md` | "private GitHub" → "public GitHub" |
| `docs/programs/README.md` | Removed `status.md` contract; checklist in README is now the poll target |
| `AGENTS.md` | Added Programs row and Reference media row |
| `.cursor/skills/create-findings/SKILL.md` | Default path → program folder; removed KP build principles and DB/MV refs |
| `.cursor/skills/create-general-plan/SKILL.md` | Default path → program folder; Observatory cross-cutting list |
| `.cursor/skills/architecture-peer-review/SKILL.md` | Removed calculator/monolith checks; added Observatory checks; default paths → program folder |
| `.cursor/skills/create-execution-plan/SKILL.md` | Default names → `general-plan.md`/`P<n>_EXECUTION.md`; scope mapping for Unity/Blender |
| `.cursor/skills/phase-execution/SKILL.md` | After last file: tick README.md checkbox |
| `docs/game-design/episode-01/GDD.md` | RT-32 wording; scenes 0–2 accepted; scenes 3–5 TBD Program 08 |
| `docs/game-design/roadmap.md` | Hero-prop example → Scene 1 generator |
| `docs/game-design/asset-pipeline.md` | Example brief/provenance → Scene 1 generator |
| `.cursor/skills/craft-scene/SKILL.md` | Scene map → scenes README; opening accepted; reference media pointer |
| `.cursor/skills/craft-scene/task-opening-scene.md` | Opening accepted; corpus populated |
| `docs/game-design/vision.md` | Episode 1 candidate map → VIRAC RT-32; chain → power/dish drive/receiver/antenna |
| `docs/game-design/README.md` | Scene status row updated |
| `README.md` | Added `assets/reference/` row |
| `corpus/viraclatvia/gallery.md` | Points at `assets/reference/viraclatvia/` |
| `assets/reference/viraclatvia/README.md` | States binaries ignored, LFS off, text files tracked |
| `docs/programs/01-docs-and-skills-align/reference-text-check.md` | New — manifest column check |
