## Why

dws has no code yet. A thin end-to-end path comes first: it shows that the loop works and gives later steps (more harnesses, parallel slots, questions, review) something to attach to. Designing everything before running anything is the main risk of this project.

## What Changes

- Add the `dws run <issue>` command for a GitHub issue.
- Read the issue through `gh` and ask a Lead (`claude -p`) to split it into tasks. The engine validates the Lead's structured output and writes `tasks.json`.
- Show the plan and wait for a yes or no in the terminal.
- Run the first task in a fresh git worktree with an implementer (`claude -p`), then commit, push and open a PR through `gh`.
- Read settings from a hand-written `machine.yaml`.
- Add the .NET 10 solution, CI build and test on Windows, macOS and Linux, and a smoke test against a fixture repository.

## Capabilities

### New Capabilities

- `machine-config`: location and content of `machine.yaml`.
- `work-item-run`: the `dws run` command, its flow and run state.
- `task-plan`: shape and validation of `tasks.json`, and the Lead call.
- `task-execution`: worktree, implementer run, paths check, commit, push and PR for one task.

### Modified Capabilities

None.

## Impact

New code under `src/` and `tests/`, a GitHub Actions workflow, and a usage section in README.md. Requires `git`, `gh` and `claude` on PATH.

## Out of Scope

Other harnesses and profiles, complexity assessment, parallel tasks and slots, worker questions, inbox and resume, review and checks steps, a guard for protected files (agent instructions, CI config), auto-merge, Azure DevOps, Feature and Task inputs. The PR is never merged by dws.
