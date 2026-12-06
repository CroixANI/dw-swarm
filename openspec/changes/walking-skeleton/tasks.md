## 1. Solution scaffold and CI

- [ ] 1.1 Create the .NET 10 solution with `Dws.Cli`, `Dws.Core` and `Dws.Tests`, `global.json` and shared build props
- [ ] 1.2 Add a GitHub Actions workflow that builds and tests on ubuntu, macos and windows

## 2. Process runner and directories

- [ ] 2.1 Add `IProcessRunner` with a real implementation (stdout, stderr, exit code, cancellation) and a test fake
- [ ] 2.2 Resolve config and state directories per OS, with the `DWS_CONFIG_DIR` override

## 3. Machine config

- [ ] 3.1 Load and validate `machine.yaml` (`worktrees_root`, profiles, harness `claude` only)
- [ ] 3.2 Report a missing file with the looked-up path

## 4. Run state

- [ ] 4.1 Add the state model and `state.json` store with atomic writes
- [ ] 4.2 Create one directory per run

## 5. GitHub client

- [ ] 5.1 Read an issue (number, title, body) through `gh issue view --json`
- [ ] 5.2 Create a PR through `gh pr create` and return its URL

## 6. Claude adapter

- [ ] 6.1 Build the `claude -p` command from a profile, prompt, working directory and optional schema
- [ ] 6.2 Parse the JSON result and classify success, error and unparseable output, with recorded fixtures

## 7. Task plan

- [ ] 7.1 Add the plan model, JSON schema and parser
- [ ] 7.2 Validate required fields, duplicate ids, unknown dependencies and cycles

## 8. Lead step

- [ ] 8.1 Add the Lead role prompt as an embedded resource
- [ ] 8.2 Run the Lead through the adapter, write `tasks.json`, retry once on an invalid plan

## 9. Worktree and paths check

- [ ] 9.1 Create a worktree and branch from the default branch
- [ ] 9.2 List changed files and compare them with declared task paths

## 10. Implementer and publish

- [ ] 10.1 Run the implementer in the worktree with the task prompt
- [ ] 10.2 Commit, push and open a PR with `Closes #<issue>`, reject an empty diff

## 11. Run command

- [ ] 11.1 Wire `dws run <issue>` with Spectre.Console.Cli
- [ ] 11.2 Print the plan, ask for confirmation, pick the first task without dependencies

## 12. End-to-end check

- [ ] 12.1 Smoke test on a fixture repository with fake `gh` and `claude`
- [ ] 12.2 Add usage and prerequisites to README.md
