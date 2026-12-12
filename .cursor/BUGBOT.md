# Bugbot — review contract

**Active program:** `02-unity-greybox-slice` — Unity grey-box slice (WebGL2)

**Scope:** `apps/game-unity/**`, `docs/programs/02-unity-greybox-slice/**`, `docs/game-design/greybox-slice.md`, `.agent/**`, `.revy/**`, `.cursor/BUGBOT.md`

**Program docs:** [execution table](../docs/programs/02-unity-greybox-slice/README.md#execution), [findings](../docs/programs/02-unity-greybox-slice/findings.md), [steering](../docs/programs/02-unity-greybox-slice/steering.md), [general plan](../docs/programs/02-unity-greybox-slice/general-plan.md)

**SSOT:** [.revy/review-context.json](../.revy/review-context.json) (mirror: [.agent/review-context.json](../.agent/review-context.json))

Default review authority: [.cursorrules](../.cursorrules) and [AGENTS.md](../AGENTS.md). Revy packs: [.revy/rules/](../.revy/rules/).

When a LOOP is running, set `active_program` and `programs[].scope` in `.revy/review-context.json` first, copy to the `.agent/` mirror, then point this file at that program’s findings, general plan, and current execution file.
