# Cursor agent workflow — quick ref

Short map. Detail: [agents/README.md](../agents/README.md).

| Who | File |
|-----|------|
| Any new chat | [AGENTS.md](../../AGENTS.md) |
| Flow flags | [.agent/manifest.json](../../.agent/manifest.json) |
| Master — LOOP | [agents/README.md](../agents/README.md) |
| Bugbot (pre-push) | [.cursor/BUGBOT.md](../../.cursor/BUGBOT.md) |
| Roles + verbs | [agents/prompts/ROLES.md](../agents/prompts/ROLES.md) |

```text
Human    → judgment, pause, when to push
Master   → only agent you talk to; implement; block ship until gates green
Reviewer → Bugbot subagent; one task per spawn
```

```text
implement → Deliverable command → scripts/check.sh → commit (every phase)
last execution file only: scripts/accept.sh → evidence.md → LOCAL BUGBOT → push only if hosting + ship gate
```

One program = one branch = one PR. Global rules: [decisions.md](../decisions.md).

Bugbot runs once, immediately before the last push, and only when that file's ship gate says so ([AGENTS.md](../../AGENTS.md) default gate).

**Do not push** with open Bugbot blockers. Skills: `phase-execution` · `ship-changes` · `babysit-revy-pr`. Never push while Revy is `pending` / `in_progress` / `queued`.

Pack SSOT: sibling `../agent-workflow` (`pack_source` in the manifest).
