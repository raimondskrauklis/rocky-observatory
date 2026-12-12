# assets/reference/viraclatvia/README.md

# VIRAC (Irbene, Latvia): real-world reference media

Photographs and video from the product owner's own camera at VIRAC, Irbene, shot on 25 and 26 September 2026 (Europe/Riga). They are **reference material** for *The Lost Observatory* Episode 1: geometry, lighting, texture, props and story beats for the environment art. They are not game-ready assets and must not be shipped as-is.

Text sources for this place live in `corpus/viraclatvia/` (facts, fiction boundaries, source links). This folder is the media counterpart of that corpus entry; `corpus/viraclatvia/gallery.md` deliberately stores no images.

## Contents

- **50 curated files**: 41 photos (HEIC), 3 video clips (MOV), 6 stills extracted from the clips (JPG).
- **33 rejected files** in `_rejected/` (32 photos, 1 video), original filenames kept.
- All 77 original camera files are accounted for in the manifest (SHA-256 recorded).

## Folders (scene zones)

- `exterior/abandoned_town/` (2 files): The apartment blocks passed on the approach; forest reclaiming the town
- `exterior/capsule/` (2 files): The white capsule that is the tunnel entrance (confirmed by the product owner), sitting on the slab pad by the small dish
- `exterior/control_building/` (3 files): The small white command centre (tower with cupola) and its concrete apron
- `exterior/roof_views/` (8 files): Views from the control-building roof
- `exterior/rt32_dish/` (2 files): The 32 m RT-32 radio telescope
- `exterior/small_dish/` (3 files): The non-working small dish (dark truss underside, feed platform)
- `interior/basement_motor_room/` (4 files): Basement pumps and machinery
- `interior/corridor/` (2 files): Checkered-floor corridor with children's drawings of dishes
- `interior/equipment_racks/` (7 files): Rack shelves of measuring instruments, scopes, VLBI formatter and panels
- `interior/floor1_console_room/` (5 files): Floor 1 control room
- `interior/floor2_blue_room/` (7 files): Floor 2 blue-and-red room
- `interior/floor2_computer_room/` (3 files): Floor 2 small office with the CRT computer, typewriter and aged wallpaper
- `tunnel/` (2 files): The long dark underground passage, roughly 100-200 m, between the capsule and the main buildings
- `_rejected/`: culled frames, see its README.

## Manifest

- `manifest.csv` and `manifest.json`: one row per file with path, kind, scene, decision, original camera name, capture time (Europe/Riga, UTC+3), pixel size, duration, clip in/out, size, SHA-256, role, usage note, reason and review flags. Same data, two formats; regenerate both together.

## Naming

`<zone>_<subject>[_<detail>]_<IMG####>.<EXT>`, lowercase words with underscores. `<IMG####>` is the camera number; `tHHMMSS` (capture time) is used where the camera number is unknown. Video stills: `<zone>_<subject>_<IMG####>_tMMSS[pN].jpg` (time inside the clip, `p` = decimal point). The extension keeps the camera's uppercase `.HEIC` / `.MOV`.

## Usage cautions

- Some frames contain Russian labels, a bust, a mannequin in uniform, a plaque or a flag; the manifest `review_flags` column lists them. Re-create or paint these out; the game shows no Cyrillic or propaganda and no weapons.
- A few frames show people (bystanders, the tunnel walker). Crop or remove before any public use.
- Image/video metadata (EXIF, location) was not stripped. Strip it before publishing anywhere.

## Git / LFS note

Camera binaries (HEIC, MOV, JPG, etc.) are ignored by `.gitignore`; Git LFS stays off. Only this README and any other text files in `assets/reference/` are tracked. The manifests (`manifest.csv`, `manifest.json`) describe the local media but are not committed until the product owner accepts the column set.

## Adding another place or shoot

Create `assets/reference/<corpus-slug>/` with the same layout: scene folders, `_rejected/`, a README, and `manifest.csv` / `manifest.json` using the columns above. Use the same slug as `corpus/<slug>/` so text and media stay paired. Put new media types (audio, 3D scans) in their own scene or type folder and add rows with a new `kind`.
