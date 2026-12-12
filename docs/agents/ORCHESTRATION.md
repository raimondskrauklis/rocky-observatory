# Agent orchestration

**Index:** [README.md](./README.md) · **Prompts:** [PROMPTS.md](./PROMPTS.md)

**Roles:** [prompts/ROLES.md](./prompts/ROLES.md) — human talks to master only; master compiles briefs for Bugbot.

---

## Golden rule: Bugbot once, before the last push

Master **blocks that push** until the gate is green. Earlier phases commit without Bugbot.

```text
implement → tests → lint → phase gate → commit
  → local: next phase
  → first-push: push/PR if hosting allows
  → batch (last file): fetch review bot first when GitHub+Revy → Bugbot → one push
```

**Cadence:** P0 local; P1 first-push; mid phases local; last batch. Bugbot only on that last file, immediately before its push. A last file with `Push: local` does not run Bugbot.

**Closeout:** final phase = gap pass (`post-finish-gap-pass`) + doc sync — not optional.

---

## Review context wiring (first LOOP iteration)

Read `.agent/manifest.json` before wiring. SSOT = `review_context.ssot`.

On program switch: edit `.revy/review-context.json` first, copy to `.agent/review-context.json`, replace `programs[]` with a single new entry, update `BUGBOT.md`.

---

## Parent agent discipline

| Do | Don't |
|----|-------|
| Read **only** current phase execution file | Re-read entire findings every subphase |
| Deliverable green, then next heading immediately | Implement several subphases then test once |
| Run Bugbot only when the current file's ship gate includes it | Ask “Continue?” mid-LOOP |
| `feat/<topic>` from default branch | Implement on `main` / `master` |
| Pause only after a migration subphase | Stop between ordinary subphases |

**Sequential:** code complete → commit. On the last file only, immediately before its push: Bugbot → fix → re-Bugbot if blockers → push.
