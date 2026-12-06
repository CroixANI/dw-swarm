## 1. Solution scaffold and CI (#7)

- [ ] 1.1 Create the .NET 10 solution with `Dws.Cli`, `Dws.Core` and `Dws.Tests`, `global.json` and shared build props
- [ ] 1.2 Add a GitHub Actions workflow that builds and tests on ubuntu, macos and windows

## 2. Process runner (#8)

- [ ] 2.1 Add `IProcessRunner` with a real implementation: `ArgumentList`, stdin, concurrent stdout and stderr, exit code, cancellation
- [ ] 2.2 Resolve executables on Windows: prefer `.exe`, fail with a clear message when only a `.cmd` or `.bat` shim exists
- [ ] 2.3 Add a test fake that returns recorded output

## 3. Directories and machine config (#9)

- [ ] 3.1 Resolve config and state directories per OS with the `DWS_CONFIG_DIR` and `DWS_STATE_DIR` overrides
- [ ] 3.2 Load and validate `machine.yaml`: `worktrees_root` with `~` expansion, required profiles `lead` and `implementer`, harness `claude` only
- [ ] 3.3 Report a missing file with the looked-up path and a malformed file with the parser error

## 4. Run state (#10)

- [ ] 4.1 Add the run directory naming with a numeric suffix on collision and the `state.json` model with the status values
- [ ] 4.2 Add the store with atomic writes and persisted failure state

## 5. GitHub client (#11)

- [ ] 5.1 Read an issue (number, title, body) through `gh issue view --json`
- [ ] 5.2 Read the default branch through `gh repo view`
- [ ] 5.3 Create a PR through `gh pr create` and return its URL

## 6. Claude adapter (#12)

- [ ] 6.1 Build the `claude -p` command from a profile, working directory, permission mode, `--tools` set, `--allowedTools` patterns, optional schema and optional resume id
- [ ] 6.2 Parse the JSON result (`session_id`, `result`, `structured_output`) and classify success, error and unparseable output, with recorded fixtures

## 7. Task plan (#13)

- [ ] 7.1 Add the plan model, JSON schema and parser
- [ ] 7.2 Validate required fields, id format, path format (non-empty list, no `.`, `..` or backslash), duplicate ids, unknown dependencies, cycles and an empty plan

## 8. Lead step (#14)

- [ ] 8.1 Add the Lead role prompt as an embedded resource, including the Conventional Commits rule for task titles
- [ ] 8.2 Run the Lead read-only through the adapter and write `tasks.json`
- [ ] 8.3 Resume the session once with the validation errors and the schema

## 9. Worktree (#15)

- [ ] 9.1 Fetch `origin` and create the worktree and branch from the default branch
- [ ] 9.2 Fail on an existing local or remote branch

## 10. Changed files and paths check (#16)

- [ ] 10.1 Compute the changed set against the base commit
- [ ] 10.2 Compare it with the declared paths on whole segments

## 11. Implementer step (#17)

- [ ] 11.1 Build the implementer prompt and send it on stdin
- [ ] 11.2 Run the implementer with `acceptEdits` and the allow list, and map the result to success or failure

## 12. Publish step (#18)

- [ ] 12.1 Reject an empty changed set, soft-reset to the base if `HEAD` moved, commit with the task title, push
- [ ] 12.2 Open the PR with `Closes #<issue>` and keep state on push or PR failure

## 13. Run workflow (#19)

- [ ] 13.1 Orchestrate git repository check (resolve the root), config load, run directory, issue read, Lead step and task selection in `Dws.Core`
- [ ] 13.2 Orchestrate implementer and publish steps and persist each state transition

## 14. Run command (#20)

- [ ] 14.1 Wire `dws run <issue>` with Spectre.Console.Cli and argument checks
- [ ] 14.2 Print the plan, ask for confirmation and print the tasks that were not executed

## 15. End-to-end check (#21)

- [ ] 15.1 Smoke test on a fixture repository with fake `gh` and `claude`
- [ ] 15.2 Add usage and prerequisites to README.md
