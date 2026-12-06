## ADDED Requirements

### Requirement: Machine config location

The system SHALL read machine settings from `machine.yaml` in the user config directory: `~/.config/dw-swarm/` on macOS and `%LOCALAPPDATA%\dw-swarm\` on Windows. The `DWS_CONFIG_DIR` environment variable SHALL override the directory.

#### Scenario: Default location on macOS
- **WHEN** `DWS_CONFIG_DIR` is not set and dws runs on macOS
- **THEN** the system reads `~/.config/dw-swarm/machine.yaml`

#### Scenario: Override
- **WHEN** `DWS_CONFIG_DIR` points to a directory
- **THEN** the system reads `machine.yaml` from that directory

#### Scenario: Missing file
- **WHEN** `machine.yaml` does not exist
- **THEN** the system exits with a non-zero code and prints the path it looked at

### Requirement: Machine config content

The system SHALL accept in `machine.yaml` a `worktrees_root` path and a `profiles` map. A profile SHALL have `harness`, `model` and `effort`. The skeleton SHALL support only the harness `claude`.

#### Scenario: Valid config
- **WHEN** `machine.yaml` defines `worktrees_root` and a profile with harness `claude`
- **THEN** the system loads the config without errors

#### Scenario: Unknown harness
- **WHEN** a profile names a harness other than `claude`
- **THEN** the system exits with a non-zero code and names the profile and the harness
