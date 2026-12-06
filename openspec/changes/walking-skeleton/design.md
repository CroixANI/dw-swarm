## Context

This change implements the first roadmap step. The engine is deterministic and calls Claude Code twice per run: once as Lead, once as implementer. Everything else (git, `gh`, files) is plain code.

## Decisions

**Solution layout.** `src/Dws.Cli` (entry point and commands), `src/Dws.Core` (config, state, plan, harness, git, GitHub), `tests/Dws.Tests`. Core has no dependency on Spectre.Console, so a later `dws ui` can reuse it.

**Process boundary.** All external programs (`git`, `gh`, `claude`) go through one `IProcessRunner`. Tests replace it with a fake that returns recorded output. No test calls a real LLM.

**Harness adapter.** `IHarnessAdapter` with `BuildCommand` and `ParseResult`. The skeleton ships `ClaudeAdapter` only. It runs `claude -p --output-format json --model <model> --effort <effort>`. The Lead call adds `--json-schema` with the `tasks.json` schema. The adapter returns a typed result: success, error, or unparseable. An error result with exit code 0 is a failure.

**Lead output.** The Lead returns the plan as structured output and the engine writes `tasks.json` itself. The Lead never writes into the state directory.

**Plan approval in the skeleton.** A yes/no prompt through Spectre.Console. The full approve step with edits comes later.

**Branch names.** `dws/<issue>-<task id>` for tool-created branches. Task branches of this repository's own development use `task/<n>-<slug>`; the two do not collide.

**Worktrees.** Created per run under `worktrees_root` with `git worktree add -b`. No pool and no reuse yet. They are left in place after the run so a failed run can be inspected.

**Paths check.** Declared paths are prefix matches on repository-relative paths with `/` separators, on every OS.

**Libraries.** YamlDotNet for `machine.yaml`, Spectre.Console and Spectre.Console.Cli for the terminal, xUnit for tests.

## Risks

- The `claude -p` JSON shape may differ between versions. Parsing is isolated in `ClaudeAdapter` and tested with recorded fixtures.
- Windows path length: `worktrees_root` should be short. Not enforced in the skeleton.
- A Lead may produce tasks whose paths overlap. Overlap checks between tasks come with parallel execution.

## Open Questions

- Does `--resume` keep `--json-schema` in force, or must it be passed again? Needed for the plan retry.
- Which permission mode should the implementer use in a headless run so it can edit files and run build commands without prompts?
