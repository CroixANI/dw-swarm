#!/usr/bin/env bash
# Mark every item of the tasks.md section whose heading ends with "(#N)" as done.
#   scripts/tick-task.sh <issue> <tasks.md>
set -euo pipefail

if ! [[ "${1:-}" =~ ^[0-9]+$ && -f "${2:-}" ]]; then sed -n '2,3p' "$0" | sed 's/^# \{0,1\}//'; exit 2; fi
n=$1; file=$2
tmp=$(mktemp)
trap 'rm -f "$tmp"' EXIT
awk -v n="$n" '
  /^## / { insec = ($0 ~ ("\\(#" n "\\)[ \t]*$")); if (insec) found = 1 }
  insec && /^- \[ \] / { sub(/^- \[ \] /, "- [x] ") }
  { print }
  END { if (!found) exit 3 }
' "$file" > "$tmp" || { echo "no section for #$n in $file" >&2; exit 3; }
cat "$tmp" > "$file"
