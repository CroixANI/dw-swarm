## Why

dws has no code yet. A thin end-to-end path comes first: it proves the loop works and gives later steps (Copilot adapter, parallel slots, questions, review) something to attach to. The previous project failed by designing everything before running anything.

## What Changes

- Add the `dws run <issue>` command for a GitHub issue.
- Read the issue through `gh`, ask a Lead (`claude -p`) to split it into tasks and write `tasks.json`.
- Show the plan and wait for a yes or no in the terminal.
- Run the first task in a fresh git worktree with an implementer (`claude -p`), then commit, push and open a PR through `gh`.
- Read settings from a hand-written `machine.yaml`.
- Add the .NET 10 solution, CI build and test, and a smoke test against a fixture repository.

## Capabilities

### New Capabilities

- `machine-config`: location and content of `machine.yaml`.
- `work-item-run`: the `dws run` command and its flow.
- `task-plan`: shape and validation of `tasks.json`.
- `task-execution`: worktree, implementer run, commit, push and PR for one task.

### Modified Capabilities

None.

## Impact

New code under `src/` and `tests/`, a GitHub Actions workflow, and a usage section in README.md. Requires `git`, `gh` and `claude` on PATH.

## Out of Scope

Other harnesses and profiles, `assess`, parallel tasks and slots, worker questions, inbox and resume, review and checks steps, diff guard, auto-merge, Azure DevOps, Feature and Task inputs. `merge_policy` is not read; the PR is never merged by dws.
