## ADDED Requirements

### Requirement: Run command

The system SHALL provide `dws run <issue>`, where `<issue>` is a GitHub issue number in the repository of the current directory. The command SHALL read the title and body through `gh`.

#### Scenario: Issue found
- **WHEN** the user runs `dws run 12` and issue 12 exists
- **THEN** the system prints the issue title and starts the Lead

#### Scenario: Issue not found
- **WHEN** `gh` reports that the issue does not exist
- **THEN** the system exits with a non-zero code and prints the `gh` error

### Requirement: Plan approval

After a valid plan is produced, the system SHALL print the tasks and ask the user to confirm before any code is changed.

#### Scenario: Declined
- **WHEN** the user answers no
- **THEN** the system exits with code 0 without creating a worktree

### Requirement: First task only

The skeleton SHALL execute one task: the first task in the plan that has no dependencies. It SHALL print the remaining tasks as not executed.

#### Scenario: Plan with several tasks
- **WHEN** the plan has tasks `a`, `b` depending on `a`, and `c` without dependencies
- **THEN** the system runs `a` and prints `b` and `c` as not executed

### Requirement: Run state

The system SHALL keep run state in `state.json` under the state directory (`~/.local/state/dw-swarm/` on macOS, `%LOCALAPPDATA%\dw-swarm\state\` on Windows), one subdirectory per run. Writes SHALL be atomic: write a temp file, then rename.

#### Scenario: Interrupted write
- **WHEN** the process stops during a state write
- **THEN** `state.json` holds either the previous or the new content, never a partial file
