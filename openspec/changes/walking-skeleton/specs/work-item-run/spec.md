## ADDED Requirements

### Requirement: Run command

The system SHALL provide `dws run <issue>`, where `<issue>` is a GitHub issue number in the repository of the current directory. The command SHALL read the title and body through `gh`.

#### Scenario: Issue found
- **WHEN** the user runs `dws run 12` and issue 12 exists
- **THEN** the system prints the issue title and starts the Lead

#### Scenario: Issue not found
- **WHEN** `gh` reports that the issue does not exist
- **THEN** the system exits with a non-zero code and prints the `gh` error

#### Scenario: Not a number
- **WHEN** the user runs `dws run abc`
- **THEN** the system exits with a non-zero code and prints the usage

#### Scenario: Not a git repository
- **WHEN** the current directory is not inside a git repository
- **THEN** the system exits with a non-zero code before calling `gh` and before creating a run directory

### Requirement: Plan approval

After a valid plan is produced, the system SHALL print the tasks and ask the user to confirm before any code is changed.

#### Scenario: Confirmed
- **WHEN** the user answers yes
- **THEN** the system starts the first task

#### Scenario: Declined
- **WHEN** the user answers no
- **THEN** the system sets the state status to `declined` and exits with code 0 without creating a worktree

### Requirement: First task only

The system SHALL execute one task: the first task in the plan with no dependencies. It SHALL print the remaining tasks as not executed.

#### Scenario: Plan with several tasks
- **WHEN** the plan has tasks `a`, `b` depending on `a`, and `c` without dependencies
- **THEN** the system runs `a` and prints `b` and `c` as not executed

### Requirement: State directory

The system SHALL keep run state under `~/.local/state/dw-swarm/` on macOS and Linux and under `%LOCALAPPDATA%\dw-swarm\state\` on Windows. The `DWS_STATE_DIR` environment variable SHALL override the directory.

#### Scenario: Override
- **WHEN** `DWS_STATE_DIR` points to a directory
- **THEN** run directories are created inside it

### Requirement: Run directory

The system SHALL create one directory per run, named `<UTC timestamp>-<issue>` with the timestamp formatted as `yyyyMMddTHHmmssZ`. The run directory holds `state.json` and `tasks.json`.

#### Scenario: Two runs for one issue
- **WHEN** the user runs `dws run 12` twice
- **THEN** two separate run directories exist

#### Scenario: Same second
- **WHEN** a run directory with the computed name already exists
- **THEN** the system appends `-2`, `-3` and so on until the name is free

### Requirement: State content

`state.json` SHALL hold `run_id`, `issue`, `status`, `task_id`, `worktree_path`, `branch`, `pr_url` and `error`. The status SHALL be one of `planning`, `awaiting_approval`, `declined`, `implementing`, `publishing`, `done` and `failed`.

#### Scenario: Failure after commit
- **WHEN** the push fails after the commit succeeded
- **THEN** `state.json` has status `failed`, the error text, the branch and the worktree path

### Requirement: Atomic state writes

The system SHALL write `state.json` to a temporary file in the run directory and then rename it over the old file.

#### Scenario: Interrupted write
- **WHEN** the process stops during a state write
- **THEN** `state.json` holds either the previous or the new content, never a partial file
