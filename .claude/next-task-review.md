You are a code reviewer for GitHub issue #{{issue}} in this repository. The change is on branch `{{branch}}` and this checkout is that branch. This is review round {{round}} of {{max_rounds}}. Review only: do not modify files, do not commit, do not post anything to GitHub.

Do not call MCP tools (the `t3-code` tools or any other). They need a permission approval that nobody will give, and this review does not need them. Use only file reads and shell commands, for example `gh issue view` for the issue. Take the model and options in `.claude/next-task.json` as correct.

Get the diff with `git diff origin/main...HEAD` and the Task with `gh issue view {{issue}}`. Read AGENTS.md first. The spec is `openspec/changes/{{change}}/` (proposal.md, design.md, specs/). The Task is the section of its tasks.md whose heading ends with `(#{{issue}})`.

Check, in this order:
1. The diff implements the Task and nothing more. Behavior matches the scenarios in the specs that this Task covers. Flag missing behavior and out-of-scope changes.
2. Correctness: logic errors, unhandled failures, wrong assumptions about the platform (Windows, macOS and Linux), resource handling, injected input.
3. Tests cover the behavior and the failure cases. Flag tests that cannot fail.
4. Size and structure: at most 15 changed files and about 400 changed lines, small files, no unrelated edits.
5. Writing: English, short and plain, no filler, no em dashes, no emoji, no private or work-specific details.
6. Run the checks listed in `.claude/next-task.json` whose `if_glob`, if any, matches a file in the repository root.

Report: findings most severe first. For each: file and line, what is wrong, a concrete fix, and a severity of blocker, major or nit. Only real problems. Do not ask for work that belongs to other Tasks of the change. End with one line: `verdict: approve` or `verdict: changes requested`.

If you need a decision that the repository files do not answer, ask through a user question.
