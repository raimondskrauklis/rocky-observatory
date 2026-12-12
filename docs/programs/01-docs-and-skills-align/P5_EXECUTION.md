# docs/programs/01-docs-and-skills-align/P5_EXECUTION.md

# P5 — Reference library (execution)

Phase **P5** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P5 only.**

**Goal:** The VIRAC reference library is findable from the docs, and tracked reference text is checked before it is committed.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P5

- Reference photos stay vibe.
- Git LFS stays off. Camera binaries and `_rejected/` stay untracked.
- `.gitignore` commits on its own, in P5.2, before the docs commit.
- The manifests already contain `original_name`, `capture_time_riga`, `review_flags`, and `usage_note`. Do not commit `manifest.csv`, `manifest.json`, camera binaries, or `_rejected/`.
- `assets/reference/viraclatvia/README.md` is text. The ship gate commits that one file with the other pointers.
- Do not push. Do not run Bugbot.

## Out of scope for P5

- Accepting or stripping the manifest columns (product owner). Until that exists, the manifests stay untracked.
- Enabling Git LFS

## P5.0 — Pointers

**What:** Add a row for `assets/reference/viraclatvia/` in the root README "What's here" table. Mention that path in the `AGENTS.md` layout. Point `corpus/viraclatvia/gallery.md` at it. Add it to the art-reference step in `craft-scene`. In `assets/reference/viraclatvia/README.md`, replace the sentences that say nothing is committed and that Git LFS must be decided before the first commit. The replacement says binaries stay ignored, LFS stays off, and the text files are the part that can be tracked.

**Files:** `README.md`, `AGENTS.md`, `corpus/viraclatvia/gallery.md`, `.cursor/skills/craft-scene/SKILL.md`, `assets/reference/viraclatvia/README.md`

**Deliverable:** `grep -n 'assets/reference/viraclatvia' README.md AGENTS.md corpus/viraclatvia/gallery.md .cursor/skills/craft-scene/SKILL.md` hits in each file, and `grep -n 'Nothing here is committed' assets/reference/viraclatvia/README.md` exits 1.

## P5.1 — Content check

**What:** Read `assets/reference/viraclatvia/manifest.csv`, `manifest.json`, and the READMEs under `assets/reference/viraclatvia/`. Write `reference-text-check.md` in this folder. List that `original_name`, `capture_time_riga`, `review_flags`, and `usage_note` are present, with one example row for people-in-frame or tone. State that the manifests stay untracked and that `assets/reference/viraclatvia/README.md` is committed in the ship gate.

**Files:** `docs/programs/01-docs-and-skills-align/reference-text-check.md`

**Deliverable:** `test -f docs/programs/01-docs-and-skills-align/reference-text-check.md` exits 0, and `grep -n 'original_name' docs/programs/01-docs-and-skills-align/reference-text-check.md` hits.

## P5.2 — Ignore-rules commit

**What:** Commit `.gitignore` alone. Do not `git add` anything under `assets/` in this subphase. The library README is committed in the ship gate, not here.

**Files:** `.gitignore`

**Deliverable:** this commit exists, and `git status --short assets/` still shows `assets/` untracked. Run:

```bash
git add .gitignore
git commit -m "$(cat <<'EOF'
chore(01-docs-and-skills-align): ignore reference media binaries

EOF
)"
git status --short assets/
```

The status line for `assets/` stays untracked through this subphase. The ship gate must not add `.gitignore`, `manifest.csv`, `manifest.json`, camera binaries, or `_rejected/`. It does add `assets/reference/viraclatvia/README.md`.

**Phase gate:**

```bash
grep -n 'assets/reference/viraclatvia' README.md AGENTS.md corpus/viraclatvia/gallery.md .cursor/skills/craft-scene/SKILL.md
if grep -n 'Nothing here is committed' assets/reference/viraclatvia/README.md; then
  exit 1
fi
test -f docs/programs/01-docs-and-skills-align/reference-text-check.md
git status --short assets/ | grep -q '^??'
```

API smoke: N/A. No HTTP routes in this phase.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green
4. Set the P5 row in `docs/programs/01-docs-and-skills-align/README.md` to done, then commit only that README, `README.md`, `AGENTS.md`, `corpus/viraclatvia/gallery.md`, `.cursor/skills/craft-scene/SKILL.md`, `assets/reference/viraclatvia/README.md`, and `docs/programs/01-docs-and-skills-align/reference-text-check.md`: `feat(01-docs-and-skills-align): P5 reference library pointers`. Do not stage `.gitignore`, `manifest.csv`, `manifest.json`, camera binaries, or `_rejected/`.
5. Do not push.
6. Do not edit the README after this commit. The P5 row is already done.
7. Open Next immediately.

**Next:** [P6_EXECUTION.md](./P6_EXECUTION.md)
