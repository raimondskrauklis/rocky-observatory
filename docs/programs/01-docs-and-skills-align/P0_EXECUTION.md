# docs/programs/01-docs-and-skills-align/P0_EXECUTION.md

# P0 — Review context (execution)

Phase **P0** of [general-plan.md](./general-plan.md). Baseline: [findings.md](./findings.md). **P0 only.**

**Goal:** The program entry lists every path this program edits.

**Push:** local

Do not ask Continue?. After each Deliverable, next heading. After the ship gate, open Next immediately.

## Decisions locked for P0

- One `programs[]` entry. `rule_packs: []`. Keep `rule_packs_catalog`.
- Scope lists `docs/**` and `.cursorrules` plus the widened paths below. Manifest `default_scope` stays `docs/**` and is not a substitute.
- The three docs are `findings.md`, `steering.md`, and `general-plan.md`.
- `active_program` is `01-docs-and-skills-align` here and returns to `null` only in P6.
- Do not run Bugbot. Q9 stays open. Q10 is carried out in P1.

## Out of scope for P0

- Visibility wording → **P1**
- Handoff index → **P2**
- Skill rewrites → **P3**

## P0.0 — Write the entry

**What:** Edit `.revy/review-context.json` first. One program. Copy the file onto `.agent/review-context.json` so the two match. Do not ask which packs.

**Files:** `.revy/review-context.json`, `.agent/review-context.json`

**Deliverable:** `python3 -m json.tool .revy/review-context.json` exits 0, and `diff -q .revy/review-context.json .agent/review-context.json` prints nothing.

```json
{
  "active_program": "01-docs-and-skills-align",
  "programs": [
    {
      "id": "01-docs-and-skills-align",
      "scope": [
        "docs/**",
        ".cursorrules",
        ".cursor/skills/**",
        "corpus/**",
        "assets/**/*.md",
        "assets/**/manifest.csv",
        "assets/**/manifest.json",
        "AGENTS.md",
        "README.md",
        ".cursor/BUGBOT.md",
        ".gitignore",
        ".agent/**",
        ".revy/**"
      ],
      "rule_packs": [],
      "paths": [
        { "path": "docs/programs/01-docs-and-skills-align/findings.md", "description": "findings" },
        { "path": "docs/programs/01-docs-and-skills-align/steering.md", "description": "steering" },
        { "path": "docs/programs/01-docs-and-skills-align/general-plan.md", "description": "general plan" }
      ]
    }
  ],
  "rule_packs_catalog": {
    "platform": ".revy/rules/platform.md",
    "backend": ".revy/rules/backend.md",
    "frontend": ".revy/rules/frontend.md"
  }
}
```

## P0.1 — Point Bugbot at the entry

**What:** `.cursor/BUGBOT.md` names program `01-docs-and-skills-align` and points at the three docs. Do not invoke `review-bugbot`.

**Files:** `.cursor/BUGBOT.md`

**Deliverable:** `grep -n '01-docs-and-skills-align' .cursor/BUGBOT.md` hits, `grep -n 'findings.md' .cursor/BUGBOT.md` hits, and `grep -nE 'Active program:\*+ none' .cursor/BUGBOT.md` exits 1. The idle heading is `**Active program:** none`, so the pattern has to match the asterisks after the colon.

## P0.2 — Scope check

**What:** Confirm the entry lists `docs/**` and `.cursorrules`, and `rule_packs` is empty.

**Files:** `.revy/review-context.json`

**Deliverable:** both commands exit 0.

```bash
python3 -c 'import json; p=json.load(open(".revy/review-context.json")); s=p["programs"][0]["scope"]; assert "docs/**" in s and ".cursorrules" in s and ".cursor/BUGBOT.md" in s and ".gitignore" in s; assert p["programs"][0]["rule_packs"]==[]; assert p["active_program"]=="01-docs-and-skills-align"'
diff -q .revy/review-context.json .agent/review-context.json
```

**Phase gate:** the P0.2 command. API smoke: N/A. No HTTP routes in this phase.

## LOOP ship gate

Do not ask Continue?. After this gate, open the Next file immediately.

Pause LOOP only if a subphase above said Pause LOOP (migration).

1. Branch — not main
2. Lint: `scripts/check.sh` (the `"**"` entry in `.agent/manifest.json` `test_commands`, D-014). When this program ran, `test_commands` was still `{}`.
3. Phase gate above — green
4. Set the P0 row in `docs/programs/01-docs-and-skills-align/README.md` to done, then commit only that README, `.revy/review-context.json`, `.agent/review-context.json`, and `.cursor/BUGBOT.md`: `feat(01-docs-and-skills-align): P0 review context`. Do not stage `.gitignore` or `assets/`.
5. Do not push.
6. Do not edit the README after this commit. The P0 row is already done.
7. Open Next immediately.

**Next:** [P1_EXECUTION.md](./P1_EXECUTION.md)
