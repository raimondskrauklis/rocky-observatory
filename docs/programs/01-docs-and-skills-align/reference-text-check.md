# Reference text check — VIRAC reference media

Checked as part of Program 01, phase P5.

## Manifests

`assets/reference/viraclatvia/manifest.csv` and `assets/reference/viraclatvia/manifest.json` both contain the required columns/fields:

- `original_name` — e.g. `abandoned_living_spaces.HEIC` (CSV row `exterior/abandoned_town/town_apartment_blocks_8166.HEIC`)
- `capture_time_riga` — e.g. `2026-09-26T14:43:29+03:00`
- `review_flags` — e.g. `graffiti` on the town apartment-blocks plate; `people_small` on the capsule pad layout
- `usage_note` — e.g. `ENVIRONMENT PLATE: approach set dressing: block massing, window grid and overgrowth (paint out graffiti).`

These flags are the check that must pass before any reference media is committed or used in art briefs: review flags must be inspected and resolved (crop, paint out, or reject) before a frame becomes a public asset.

## Tracking status

- `assets/reference/viraclatvia/README.md` is text and is committed in the P5 ship gate.
- `manifest.csv` and `manifest.json` are ignored by `.gitignore` until the product owner accepts or strips the column set.
- Owner for resolving the `people*` and other `review_flags` rows: whichever program first uses a flagged frame in a brief (Program 06 or 09).
- Camera binaries (HEIC, MOV, JPG) and `_rejected/` are ignored by `.gitignore` and Git LFS stays off.
