## ADDED Requirements

### Requirement: Worktree per task

The system SHALL run the implementer in a new git worktree under `worktrees_root`, created from the default branch of the repository, on a branch named `dws/<issue>-<task id>`.

#### Scenario: Worktree created
- **WHEN** task `a` of issue 12 starts
- **THEN** a worktree exists on branch `dws/12-a` based on the default branch

#### Scenario: Branch exists
- **WHEN** the branch name is already taken
- **THEN** the system exits with a non-zero code and does not touch the existing branch

### Requirement: Implementer run

The system SHALL start `claude -p` in the worktree with the task title, description, declared paths and the issue text, and SHALL parse the final result from the JSON output. The failure type SHALL be decided from the result content, not only from the exit code.

#### Scenario: Success
- **WHEN** the implementer finishes with a result of type success
- **THEN** the system moves to commit and push

#### Scenario: Error result with exit code 0
- **WHEN** the process exits with code 0 but the result reports an error
- **THEN** the system treats the run as failed and prints the result text

### Requirement: Declared paths check

After the implementer finishes, the system SHALL compare the changed files with the task paths. Files outside the declared paths SHALL stop the run before commit.

#### Scenario: File outside paths
- **WHEN** the diff touches `src/Other.cs` and the task paths are `src/Cli/`
- **THEN** the system exits with a non-zero code, lists the extra file and does not commit

### Requirement: Commit and pull request

The system SHALL commit the changes, push the branch and open a PR through `gh` with `Closes #<issue>` in the body. The system SHALL NOT merge the PR. The system SHALL NOT commit when the diff is empty.

#### Scenario: PR opened
- **WHEN** the implementer changed files inside the declared paths
- **THEN** the branch is pushed, a PR is opened and its URL is printed

#### Scenario: Empty diff
- **WHEN** the implementer changed nothing
- **THEN** the system exits with a non-zero code and opens no PR
