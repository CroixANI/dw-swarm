## ADDED Requirements

### Requirement: Lead call

The system SHALL run the Lead with the `lead` profile, the issue text and a JSON schema for the plan, with write tools disabled. The Lead returns the plan as structured output.

#### Scenario: Lead cannot edit files
- **WHEN** the Lead runs
- **THEN** the repository working tree is unchanged after the call

### Requirement: Plan file

The system SHALL write the validated plan to `tasks.json` in the run directory. The file SHALL hold a `tasks` array. Each task SHALL have `id`, `title`, `description`, `paths` and `depends_on`.

#### Scenario: Valid plan
- **WHEN** the Lead returns one task with all required fields
- **THEN** the system writes `tasks.json` and accepts the plan

#### Scenario: Missing field
- **WHEN** a task has no `paths`
- **THEN** the system rejects the plan and reports the task id and the field

### Requirement: Task id format

A task `id` SHALL match `^[a-z0-9][a-z0-9-]*$`.

#### Scenario: Unsafe id
- **WHEN** a task id is `../x`
- **THEN** the system rejects the plan

### Requirement: Declared paths format

Each entry in `paths` SHALL be a repository-relative path with `/` separators, without `..` segments and not absolute.

#### Scenario: Parent segment
- **WHEN** a task path is `../outside`
- **THEN** the system rejects the plan

#### Scenario: Absolute path
- **WHEN** a task path is `/etc/hosts` or `C:/x`
- **THEN** the system rejects the plan

### Requirement: Plan consistency

The system SHALL reject a plan that has no tasks, duplicate task ids, a `depends_on` entry that names no task, or a dependency cycle.

#### Scenario: Empty plan
- **WHEN** the `tasks` array is empty
- **THEN** the system rejects the plan

#### Scenario: Duplicate ids
- **WHEN** two tasks have the id `a`
- **THEN** the system rejects the plan

#### Scenario: Unknown dependency
- **WHEN** task `b` depends on `x` and no task has id `x`
- **THEN** the system rejects the plan

#### Scenario: Cycle
- **WHEN** task `a` depends on `b` and `b` depends on `a`
- **THEN** the system rejects the plan

### Requirement: Invalid plan retry

When the plan is rejected, the system SHALL resume the Lead session once with the validation errors and the same schema. Output that cannot be parsed counts as a rejected plan.

#### Scenario: Second attempt succeeds
- **WHEN** the first plan is invalid and the second is valid
- **THEN** the system continues with the second plan

#### Scenario: Second attempt fails
- **WHEN** the Lead returns an invalid plan twice
- **THEN** the system exits with a non-zero code and prints the validation errors
