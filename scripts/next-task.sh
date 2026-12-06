#!/usr/bin/env bash
# Pick the next ready Task issue. Requires gh, jq and git.
#   scripts/next-task.sh       print the next ready Task and the state of all open Tasks as JSON
#   scripts/next-task.sh <N>   same, but select Task N if it is ready
# A Task is ready when no issue that blocks it is open and nobody has started it.
# Started means an open PR with "Closes #N" or a remote branch named task/N-*.
set -euo pipefail

usage() { sed -n '2,6p' "$0" | sed 's/^# \{0,1\}//'; exit 2; }
target=
if [ $# -gt 1 ]; then usage; fi
if [ $# -eq 1 ]; then
  case "$1" in -h|--help) usage ;; esac
  [[ "$1" =~ ^[1-9][0-9]*$ ]] || usage
  target=$1
fi

limit=200
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT

gh issue list --state open --label type:task --limit "$limit" --json number,title,body,milestone,blockedBy > "$tmp/issues.json"
gh pr list --state open --limit "$limit" --json number,headRefName,body > "$tmp/prs.json"
git ls-remote --heads origin 'task/*' | sed 's#.*refs/heads/##' | jq -R . | jq -s . > "$tmp/branches.json"

for f in issues prs; do
  count=$(jq length "$tmp/$f.json")
  count=${count%$'\r'}
  if [ "$count" -ge "$limit" ]; then
    echo "$f: $limit or more open items; the list may be incomplete" >&2; exit 4
  fi
done

jq -n --slurpfile issues "$tmp/issues.json" --slurpfile prs "$tmp/prs.json" --slurpfile br "$tmp/branches.json" \
  --arg target "$target" '
  $issues[0] as $issues | $prs[0] as $prs | $br[0] as $br
  | def slug: ascii_downcase | gsub("[^a-z0-9]+"; "-") | gsub("^-+|-+$"; "") | .[0:40] | gsub("-+$"; "");
  def change: ((.body // "") | capture("openspec/changes/(?<c>[a-z0-9-]+)") | .c) // null;
  def started($n):
    any($br[]; startswith("task/\($n)-"))
    or any($prs[]; ((.body // "") | test("(?i)\\bcloses\\s+#\($n)\\b")) or (.headRefName | startswith("task/\($n)-")));
  ($issues | map({
      number, title,
      change: change,
      branch: "task/\(.number)-\(.title | slug)",
      has_milestone: (.milestone != null),
      milestone_no: (.milestone.number // 0),
      open_blockers: [(.blockedBy.nodes // [])[] | select(.state == "OPEN") | .number],
      started: started(.number)
    })) as $tasks
  | ($tasks | map(select(.open_blockers == [] and (.started | not))) | sort_by([(.has_milestone | not), .milestone_no, .number])) as $ready
  | ($ready | map(select($target == "" or (.number | tostring) == $target))[0]) as $next
  | {
      next: ($next | if . == null then null else del(.has_milestone, .milestone_no, .started, .open_blockers) end),
      ready: ($ready | map(.number)),
      started: ($tasks | map(select(.started) | {number, title})),
      blocked: ($tasks | map(select(.open_blockers != [] and (.started | not)) | {number, title, open_blockers}))
    }'
