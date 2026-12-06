## ADDED Requirements

### Requirement: Machine config location

The system SHALL read `machine.yaml` from `~/.config/dw-swarm/` on macOS and Linux and from `%LOCALAPPDATA%\dw-swarm\` on Windows.

#### Scenario: Default location on macOS and Linux
- **WHEN** `DWS_CONFIG_DIR` is not set and dws runs on macOS or Linux
- **THEN** the system reads `~/.config/dw-swarm/machine.yaml`

#### Scenario: Default location on Windows
- **WHEN** `DWS_CONFIG_DIR` is not set and dws runs on Windows
- **THEN** the system reads `machine.yaml` from `%LOCALAPPDATA%\dw-swarm\`

#### Scenario: Missing file
- **WHEN** `machine.yaml` does not exist
- **THEN** the system exits with a non-zero code and prints the path it looked at

#### Scenario: Malformed YAML
- **WHEN** `machine.yaml` is not valid YAML
- **THEN** the system exits with a non-zero code and prints the parser error with the line number

### Requirement: Config directory override

The system SHALL use the directory in the `DWS_CONFIG_DIR` environment variable instead of the default when the variable is set.

#### Scenario: Override
- **WHEN** `DWS_CONFIG_DIR` points to a directory
- **THEN** the system reads `machine.yaml` from that directory

### Requirement: Machine config content

The system SHALL accept `worktrees_root` and a `profiles` map in `machine.yaml`. Each profile SHALL have `harness`, `model` and `effort`.

#### Scenario: Valid config
- **WHEN** `machine.yaml` defines `worktrees_root` and the profiles `lead` and `implementer`
- **THEN** the system loads the config without errors

#### Scenario: Missing field
- **WHEN** a profile has no `model`
- **THEN** the system exits with a non-zero code and names the profile and the field

### Requirement: Required profiles

The system SHALL require the profiles `lead` and `implementer`.

#### Scenario: Missing profile
- **WHEN** `machine.yaml` has no `implementer` profile
- **THEN** the system exits with a non-zero code and names the missing profile

### Requirement: Supported harness

The system SHALL accept only the harness `claude` in a profile.

#### Scenario: Unknown harness
- **WHEN** a profile names a harness other than `claude`
- **THEN** the system exits with a non-zero code and names the profile and the harness

### Requirement: Home directory expansion

The system SHALL expand a leading `~` in `worktrees_root` to the user's home directory.

#### Scenario: Tilde path
- **WHEN** `worktrees_root` is `~/dws-worktrees`
- **THEN** the system uses the `dws-worktrees` directory inside the home directory
