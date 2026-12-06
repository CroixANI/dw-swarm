## Context

This change implements the first roadmap step. The engine is deterministic and calls Claude Code at two decision points: a Lead (with one retry on an invalid plan) and an implementer. Everything else (git, `gh`, files) is plain code.

## Decisions

**Solution layout.** `src/Dws.Cli` (entry point and commands), `src/Dws.Core` (config, state, plan, harness, git, GitHub), `tests/Dws.Tests`. Core has no dependency on Spectre.Console, so a later `dws ui` can reuse it.

**Process boundary.** All external programs (`git`, `gh`, `claude`) go through one `IProcessRunner`. Arguments go through `ArgumentList`, never through a single command string. Stdout and stderr are read concurrently. Long prompts go to `claude -p` on standard input, which avoids the command-line length limit on Windows. On Windows the runner prefers `.exe` over `.cmd` and `.bat` when resolving from PATH. Arguments with JSON (`--json-schema`) do not survive `cmd.exe` quoting, so when only a shim is found the runner fails with a message that names it. Tests replace the runner with a fake that returns recorded output. No test calls a real LLM.

**Harness adapter.** `IHarnessAdapter` with `BuildCommand` and `ParseResult`. The skeleton ships `ClaudeAdapter` only. It runs `claude -p --output-format json --model <model> --effort <effort>`. The result carries `session_id`, the `result` text and `structured_output`. The adapter classifies the output as success, error or unparseable. An error result with exit code 0 is a failure.

**Lead.** The Lead call adds `--json-schema` with the plan schema and runs with write tools disabled (`--tools` limited to read-only tools). The engine validates the structured output and writes `tasks.json` itself. On an invalid plan with a parsed `session_id` the engine calls `--resume <session_id>` and passes `--json-schema` again: checked with Claude Code 2.1.337, a resumed call without the flag returns no `structured_output`.

**Implementer.** `--permission-mode acceptEdits` plus `--allowedTools` with shell command patterns (`dotnet`, read-only `git`). `bypassPermissions` is not used. The prompt tells the implementer not to commit. If `HEAD` moved ahead of the base anyway, the publish step runs `git reset --soft <base>` and then commits everything with the task title, so the history holds one commit.

**Profiles.** `machine.yaml` has two required profiles, `lead` and `implementer`. They can point to the same model. Keeping them separate lets a later step put review on a different profile.

**Plan approval in the skeleton.** A yes/no prompt through Spectre.Console. The full approve step with edits comes later.

**Branch names.** `dws/<issue>-<task id>` for tool-created branches. Task branches of this repository's own development use `task/<n>-<slug>`; the two do not collide.

**Worktrees.** One per run at `<worktrees_root>/<run id>-<task id>`, made with `git worktree add -b` from `origin/<default branch>` after `git fetch`. No pool and no reuse yet. They stay after the run so a failed run can be inspected.

**Changed set.** Computed against the base commit: `git diff --name-status <base>` for committed and uncommitted changes (renames list both paths) plus `git status --porcelain=v1 -uall` for untracked files, with `core.quotepath=false`. Declared paths match on whole segments, with `/` separators on every OS.

**State.** `state.json` is written to a temp file in the same directory and renamed, so the rename stays on one volume. Every status change is persisted, including `failed` with the error text, so a failed run can be understood from disk.

**Paths.** .NET does not expand `~`, and `SpecialFolder.LocalApplicationData` on macOS is not `~/.config`. Config and state directories are built from the user profile directory on macOS and Linux, and from `LocalApplicationData` on Windows.

**Libraries.** YamlDotNet for `machine.yaml`, Spectre.Console and Spectre.Console.Cli for the terminal, xUnit for tests.

## Risks

- The `claude -p` JSON shape may differ between versions. Parsing is isolated in `ClaudeAdapter` and tested with recorded fixtures.
- Windows path length: `worktrees_root` should be short. Not enforced in the skeleton.
- A Lead may produce tasks whose paths overlap. Overlap checks between tasks come with parallel execution.
- Native `claude.exe` on Windows is assumed. Verify on a Windows machine in the end-to-end task.
- The allow list for the implementer may be too tight for some repositories. It is a fixed list in the skeleton.
