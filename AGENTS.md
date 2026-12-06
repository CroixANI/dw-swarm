# AGENTS.md

Rules for coding agents and humans working in this repository. See README.md for what `dws` is.

## Language

Everything that goes into git is in English: code, comments, commit messages, PR and issue text, OpenSpec files, this file. Keep it short and plain. No marketing tone, no filler phrases, no emoji. This includes PR descriptions and generated-by footers.

## Stack

C# on .NET 10, Spectre.Console for the terminal UI. Must work on Windows (PowerShell), macOS and Linux. Trackers and forges are reached through the `gh` and `az` CLIs only. The program stores no secrets.

## Specs and planning

- Behavior is specified with OpenSpec under `openspec/`.
- `openspec/specs/` describes behavior that already exists. Planned behavior lives in `openspec/changes/<name>/`, and moves into specs when the change is archived.
- What and why live in OpenSpec. Status lives in GitHub.

## Work tracking

- Milestone is a release. Feature is a parent issue, PBI is a sub-issue (one per OpenSpec change), Task is a sub-issue of a PBI (one Task is one PR).
- Issue type is set by the labels `type:feature`, `type:pbi` and `type:task`.
- Each PBI and Task body links to its OpenSpec change. `tasks.md` of a change lists the Task issue numbers.
- `/next-task` picks the next open Task whose blockers are closed, implements it on a `task/<issue>-<slug>` branch, gets a review from another model and opens the PR. Settings are in `.claude/next-task.json`.

## Branches and pull requests

- `main` is protected. Never push to it. Open a PR; PRs are squash-merged.
- Task branches are named `task/<issue>-<slug>`. Other branches use `chore/`, `docs/` or `fix/` prefixes.
- Keep PRs small: up to 15 changed files and about 400 changed lines, with small files. If generated output exceeds this, say so in the PR description.
- Task PRs contain `Closes #<issue>`.
- Commit messages and PR titles follow Conventional Commits (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`, `test:`), subject in imperative mood, under 72 characters.
- Only the repository owner merges.

## Before opening a PR

- Build and tests pass.
- Do not edit agent instructions, CI config or test settings to make a check pass.
- Do not add work-specific details (company names, internal URLs, product configs). This repository is public.
