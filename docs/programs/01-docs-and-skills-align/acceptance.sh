#!/usr/bin/env bash
# Program 01 acceptance criteria (steering.md § Acceptance criteria) as commands.
# Run: scripts/accept.sh docs/programs/01-docs-and-skills-align  → writes evidence.md
source "$(git rev-parse --show-toplevel)/scripts/accept.sh"

S=.cursor/skills
absent  AC1 "Planning skills carry no KP leftovers" \
  grep -nEi 'pipenv|pytest|ruff|DATABASE_CONNECTION|file\.py|MV names|lineage|i18n|EN\+LV' \
  $S/create-findings/SKILL.md $S/create-general-plan/SKILL.md $S/create-execution-plan/SKILL.md
absent  AC2 "Legacy doc paths appear only as the docs/devops exception" \
  sh -c "grep -nE 'docs/<area>/|_FINDINGS\.md|_GENERAL_PLAN\.md' $S/create-findings/SKILL.md $S/create-general-plan/SKILL.md $S/create-execution-plan/SKILL.md | grep -v 'only.*docs/devops'"
absent  AC3 "No optical-telescope drift outside superseded notes" \
  sh -c "grep -nEi 'dome|optical|telescope tube|hero_telescope|fork mount' docs/game-design/episode-01/GDD.md docs/game-design/roadmap.md docs/game-design/asset-pipeline.md $S/craft-scene/SKILL.md $S/craft-scene/task-opening-scene.md docs/game-design/vision.md | grep -viE 'superseded'"
absent  AC4 "craft-scene no longer says facts.md is empty" \
  grep -n 'facts.md.*empty\|populate as needed' $S/craft-scene/SKILL.md $S/craft-scene/task-opening-scene.md
check   AC5 "Reference media path is linked from README, AGENTS, gallery" \
  sh -c "for f in README.md AGENTS.md corpus/viraclatvia/gallery.md; do grep -q 'assets/reference/viraclatvia' \$f || { echo \"missing in \$f\"; exit 1; }; done"
human   AC6 "Separate commits per area; nothing pushed before the product owner's word"
check   AC7 "Review context valid, idle, mirrored" \
  sh -c "python3 -c \"import json,sys; d=json.load(open('.revy/review-context.json')); sys.exit(d['active_program'] is not None)\" && cmp -s .revy/review-context.json .agent/review-context.json"
human   AC8 "Locked registry rows respected; Q9 and Q10 re-listed"
check   REPO "scripts/check.sh is green" scripts/check.sh
