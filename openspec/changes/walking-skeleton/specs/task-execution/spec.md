## ADDED Requirements

### Requirement: Worktree location

The system SHALL create the worktree at `<worktrees_root>/<run id>-<task id>`, where `<run id>` is the name of the run directory.

#### Scenario: Two runs
- **WHEN** the same task runs twice
- **THEN** the two worktrees have different paths

### Requirement: Worktree base

The system SHALL fetch `origin` and create the worktree from `origin/<default branch>`, where the default branch is the one `gh repo view` reports.

#### Scenario: Stale local branch
- **WHEN** the local default branch is behind `origin`
- **THEN** the worktree starts from the `origin` commit

### Requirement: Branch name

The system SHALL name the task branch `dws/<issue>-<task id>`.

#### Scenario: Branch name
- **WHEN** task `a` of issue 12 starts
- **THEN** the worktree is on branch `dws/12-a`

#### Scenario: Branch exists
- **WHEN** the branch exists locally or on `origin`
- **THEN** the system exits with a non-zero code and does not touch the existing branch

### Requirement: Implementer run

The system SHALL start `claude -p` in the worktree with the `implementer` profile, the permission mode `acceptEdits` and a limited set of allowed shell commands. The prompt SHALL be sent on standard input and SHALL contain the task title, description, declared paths and the issue text. The prompt SHALL tell the implementer not to commit.

#### Scenario: Prompt size
- **WHEN** the issue text is 50 000 characters long
- **THEN** the implementer receives it in full

### Requirement: Implementer result

The system SHALL decide success or failure from the parsed result, not only from the exit code.

#### Scenario: Success
- **WHEN** the implementer finishes with a result of type success
- **THEN** the system moves to the paths check

#### Scenario: Error result with exit code 0
- **WHEN** the process exits with code 0 but the result reports an error
- **THEN** the system treats the run as failed and prints the result text

#### Scenario: Unparseable output
- **WHEN** the output is not valid JSON
- **THEN** the system treats the run as failed and prints the raw output

### Requirement: Changed files

The system SHALL compute the changed files against the base commit, counting modified, deleted, renamed (old and new path), untracked and already committed changes.

#### Scenario: Untracked file
- **WHEN** the implementer creates a new file
- **THEN** the file is in the changed set

#### Scenario: Implementer committed
- **WHEN** the implementer ran `git commit` despite the instruction
- **THEN** the committed files are in the changed set

### Requirement: Declared paths check

The system SHALL stop the run before commit when a changed file is outside the declared paths. A path matches a file when it equals the file path or is a directory prefix that ends at a `/` boundary.

#### Scenario: File outside paths
- **WHEN** the changed set has `src/Other.cs` and the task paths are `src/Cli/`
- **THEN** the system exits with a non-zero code, lists the extra file and does not commit

#### Scenario: Similar prefix
- **WHEN** the changed set has `src/Client/A.cs` and the task path is `src/Cli`
- **THEN** the file is outside the declared paths

### Requirement: Commit message and PR title

The system SHALL use the task title as the commit subject and the PR title. The Lead prompt SHALL require task titles in Conventional Commits format.

#### Scenario: Title reuse
- **WHEN** the task title is `feat: add config loader`
- **THEN** the commit subject and the PR title are `feat: add config loader`

#### Scenario: Implementer committed
- **WHEN** `HEAD` is ahead of the base commit when the publish step starts
- **THEN** the system resets softly to the base commit and creates one commit with the task title

### Requirement: Pull request

The system SHALL push the branch and open a PR against the default branch through `gh`, with `Closes #<issue>` in the body.

#### Scenario: PR opened
- **WHEN** the implementer changed files inside the declared paths
- **THEN** the branch is pushed, a PR is opened and its URL is printed

#### Scenario: Push fails
- **WHEN** `git push` fails
- **THEN** the system exits with a non-zero code, keeps the local branch and worktree and opens no PR

### Requirement: Empty diff

The system SHALL NOT commit and SHALL NOT open a PR when the changed set is empty.

#### Scenario: Empty diff
- **WHEN** the implementer changed nothing
- **THEN** the system exits with a non-zero code and opens no PR

### Requirement: No merge

The system SHALL NOT merge the PR.

#### Scenario: Checks green
- **WHEN** the PR was just opened
- **THEN** the system leaves it open
