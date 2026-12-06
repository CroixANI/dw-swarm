#!/usr/bin/env bash
# Pick the next ready Task issue. Requires gh, jq and git.
#   scripts/next-task.sh       print the next ready Task and the state of all open Tasks as JSON
#   scripts/next-task.sh <N>   same, but select Task N if it is ready
# A Task is ready when no issue that blocks it is open and nobody has started it.
# Started means an open PR with "Closes #N" or a remote branch named task/N-*.
set -euo pipefail

usage() { sed -n '2,6p' "$0" | sed 's/^# \{0,1\}//'; exit 2; }
target=
case "${1:-}" in
  "") ;;
  -h|--help) usage ;;
  *) [[ "$1" =~ ^[0-9]+$ ]] && [ $# -eq 1 ] && target=$1 || usage ;;
esac

issues=$(gh issue list --state open --label type:task --limit 200 --json number,title,body,milestone,blockedBy)
prs=$(gh pr list --state open --limit 200 --json number,headRefName,body)
branches=$(git ls-remote --heads origin 'task/*' | sed 's#.*refs/heads/##' | jq -R . | jq -s .)

jq -n --argjson issues "$issues" --argjson prs "$prs" --argjson br "$branches" --arg target "$target" '
  def slug: ascii_downcase | gsub("[^a-z0-9]+"; "-") | gsub("^-+|-+$"; "") | .[0:40] | gsub("-+$"; "");
  def change: ((.body // "") | capture("openspec/changes/(?<c>[a-z0-9-]+)") | .c) // null;
  def started($n):
    any($br[]; startswith("task/\($n)-"))
    or any($prs[]; ((.body // "") | test("(?i)closes\\s+#\($n)\\b")) or (.headRefName | startswith("task/\($n)-")));
  ($issues | map({
      number, title,
      change: change,
      branch: "task/\(.number)-\(.title | slug)",
      milestone_no: (.milestone.number // 999),
      open_blockers: [.blockedBy.nodes[] | select(.state == "OPEN") | .number],
      started: started(.number)
    })) as $tasks
  | ($tasks | map(select(.open_blockers == [] and (.started | not))) | sort_by([.milestone_no, .number])) as $ready
  | ($ready | map(select($target == "" or (.number | tostring) == $target))[0]) as $next
  | {
      next: ($next | if . == null then null else del(.milestone_no, .started, .open_blockers) end),
      ready: ($ready | map(.number)),
      started: ($tasks | map(select(.started) | {number, title})),
      blocked: ($tasks | map(select(.open_blockers != [] and (.started | not)) | {number, title, open_blockers}))
    }'
