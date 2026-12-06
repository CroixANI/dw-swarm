# dw-swarm

`dws` is a command-line tool that hands a work item (Feature, PBI or Task) to a lead agent. The lead splits it into tasks that do not touch the same files, runs each task in a headless coding agent (Claude Code, GitHub Copilot CLI, others later) and opens one small pull request per task. Questions from agents go up to the lead, and only the lead asks the human.

Status: design phase. No code yet.

## Planned usage

```
dws run 101        # start work on issue 101 in this terminal
dws status         # all running items, slots and pending questions
dws inbox          # unanswered questions
dws answer <id>
dws resume 101
```

## Development

- Changes are specified with [OpenSpec](https://github.com/Fission-AI/openspec) under `openspec/`.
- Pull requests stay small: up to 15 changed files and about 400 changed lines.
- `main` is protected. All changes go through pull requests.
- Code, commits and documentation in this repository are in English.
