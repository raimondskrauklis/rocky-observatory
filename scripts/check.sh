#!/usr/bin/env bash
# Repo-wide sanity checks (docs/decisions.md D-014). Fast, no network, no Unity.
# Runs as the pre-commit hook (.githooks/pre-commit) and as manifest test_commands["**"].
# Usage: scripts/check.sh            # all checks, exit 1 on any failure
set -u
cd "$(git rev-parse --show-toplevel)" || exit 2

fail=0
pass() { printf '  ok    %s\n' "$1"; }
bad()  { printf '  FAIL  %s\n' "$1"; fail=1; }
section() { printf '%s\n' "$1"; }

# Text files only; reference media is never tracked (D-016).
tracked_text() {
  # Tracked + new (not ignored) files that git considers text; NUL-separated (portable on macOS).
  git grep --untracked -I -l -z -e '' 2>/dev/null
}

section "1. Markdown relative links resolve"
# Skill files hold example links that point into the consuming repo; skip them.
out=$(python3 - <<'PY'
import os, re, subprocess
files = subprocess.run(['git', 'ls-files', '--cached', '--others', '--exclude-standard', '*.md'],
                       capture_output=True, text=True).stdout.split()
for f in files:
    if f.startswith('.cursor/skills/') or not os.path.exists(f):
        continue
    txt = open(f, encoding='utf-8', errors='replace').read()
    txt = re.sub(r'```.*?```', '', txt, flags=re.S)
    txt = re.sub(r'`[^`\n]*`', '', txt)
    for m in re.finditer(r'\]\(([^)\s]+)\)', txt):
        t = m.group(1)
        if re.match(r'^(https?:|mailto:|#|<)', t):
            continue
        p = t.split('#')[0]
        if p and not os.path.exists(os.path.normpath(os.path.join(os.path.dirname(f), p))):
            print(f'{f} -> {t}')
PY
)
if [ -z "$out" ]; then pass "no broken links"; else bad "broken links:"; printf '%s\n' "$out" | sed 's/^/        /'; fi

section "2. Review context valid and mirrored"
ssot=.revy/review-context.json; mirror=.agent/review-context.json
if python3 -m json.tool "$ssot" >/dev/null 2>&1; then pass "$ssot is valid JSON"; else bad "$ssot is not valid JSON"; fi
if cmp -s "$ssot" "$mirror"; then pass "$mirror is identical"; else bad "$mirror differs from $ssot (copy .revy -> .agent)"; fi
if python3 -m json.tool .agent/manifest.json >/dev/null 2>&1; then pass ".agent/manifest.json is valid JSON"; else bad ".agent/manifest.json is not valid JSON"; fi

section "3. Public-repo hygiene (D-015, D-017)"
# corpus/ is research and may quote original names as facts; everything else is game or repo text.
cyr=$(tracked_text | xargs -0 perl -CSD -ne 'print "$ARGV:$.\n" if /\p{Cyrillic}/; close ARGV if eof' 2>/dev/null \
  | grep -v '^corpus/')
if [ -z "$cyr" ]; then pass "no Cyrillic outside corpus/"; else bad "Cyrillic found:"; printf '%s\n' "$cyr" | sed 's/^/        /'; fi
# Personal name and local home paths. The GitHub owner slug 'raimondskrauklis' is allowed (no dot, no space).
# Allowed exception: the contact line in the root README (product owner's choice to publish it).
pii=$(tracked_text | xargs -0 grep -nIE '/Users/[A-Za-z]|\bRaimonds\b|raimonds\.krauklis' 2>/dev/null \
  | grep -v '^README.md:[0-9]*:- Email: ' \
  | grep -v '^scripts/check.sh:')
if [ -z "$pii" ]; then pass "no personal name or home path"; else bad "personal name or home path:"; printf '%s\n' "$pii" | sed 's/^/        /'; fi

section "4. Sensitive files stay untracked (D-016)"
ref=$(git ls-files assets/reference | grep -v '/README.md$' | grep -v '^assets/reference/README.md$')
if [ -z "$ref" ]; then pass "only READMEs tracked under assets/reference/"; else bad "tracked reference files:"; printf '%s\n' "$ref" | sed 's/^/        /'; fi
uncovered=""
for probe in assets/reference/x/manifest.csv assets/reference/x/manifest.json assets/reference/x/a.jpg \
             assets/reference/x/a.HEIC assets/reference/x/a.mov .env; do
  git check-ignore -q "$probe" || uncovered="$uncovered $probe"
done
if [ -z "$uncovered" ]; then pass ".gitignore covers manifests, media, .env"; else bad ".gitignore does not cover:$uncovered"; fi
unity=$(git ls-files apps/game-unity | grep -E '^apps/game-unity/(Library|Temp|Obj|Logs|Build|Builds|UserSettings)/')
if [ -z "$unity" ]; then pass "no generated Unity folders tracked"; else bad "generated Unity files tracked:"; printf '%s\n' "$unity" | sed 's/^/        /'; fi

section "5. Decision IDs are unique (docs/decisions.md)"
dups=$(grep -oE '^\| D-[0-9]{3} ' docs/decisions.md | sort | uniq -d)
if [ -z "$dups" ]; then pass "$(grep -cE '^\| D-[0-9]{3} ' docs/decisions.md) unique IDs"; else bad "duplicate IDs: $dups"; fi
undef=$(tracked_text | xargs -0 grep -ohE '\bD-[0-9]{3}\b' 2>/dev/null | sort -u | while read -r id; do
  grep -qE "^\| $id " docs/decisions.md || echo "$id"; done)
if [ -z "$undef" ]; then pass "every cited D-ID exists"; else bad "cited but undefined: $(echo $undef)"; fi

section "6. Ticked closeouts have evidence (D-013)"
# A ticked 'close Program' box must sit in a program folder that has evidence.md with a recorded result.
miss=""
for readme in docs/programs/[0-9][0-9]-*/README.md; do
  dir=$(dirname "$readme")
  if grep -qiE '^- \[x\].*close program' "$readme"; then
    if [ ! -f "$dir/evidence.md" ] || ! grep -qE '^\*\*Result:\*\* (PASS|FAIL)' "$dir/evidence.md"; then
      miss="$miss $dir"
    fi
  fi
done
if [ -z "$miss" ]; then pass "every closed program has evidence.md"; else bad "closed without evidence.md:$miss"; fi

echo
if [ $fail -eq 0 ]; then echo "check.sh: all green"; else echo "check.sh: FAILED"; fi
exit $fail
