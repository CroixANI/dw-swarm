## ADDED Requirements

### Requirement: Plan file

The Lead SHALL write its plan to `tasks.json` in the run state directory. The file SHALL hold a `tasks` array. Each task SHALL have `id`, `title`, `description`, `paths` (files or directories the task may change) and `depends_on` (task ids).

#### Scenario: Valid plan
- **WHEN** `tasks.json` has one task with all required fields
- **THEN** the system accepts the plan

#### Scenario: Missing field
- **WHEN** a task has no `paths`
- **THEN** the system rejects the plan and reports the task id and the field

### Requirement: Plan consistency

The system SHALL reject a plan with duplicate task ids, a `depends_on` entry that names no task, or a dependency cycle.

#### Scenario: Unknown dependency
- **WHEN** task `b` depends on `x` and no task has id `x`
- **THEN** the system rejects the plan

#### Scenario: Cycle
- **WHEN** task `a` depends on `b` and `b` depends on `a`
- **THEN** the system rejects the plan

### Requirement: Invalid plan retry

When the plan is rejected, the system SHALL send the validation errors back to the Lead session once and read the plan again.

#### Scenario: Second attempt fails
- **WHEN** the Lead returns an invalid plan twice
- **THEN** the system exits with a non-zero code and prints the validation errors
