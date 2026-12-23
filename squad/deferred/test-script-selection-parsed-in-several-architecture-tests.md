# The project selections of `scripts/test.sh` parsed in several architecture tests

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.ArchitectureTests` — `CostTestCategoryTests`, `TestScriptProjectSelectionTests` |

## Input

- The regex that extracts a `case` branch body of `scripts/test.sh` appears three times: `CostTestCategoryTests.BranchBody`, `TestScriptProjectSelectionTests.AllBranchBody`, and inline in `TestScriptProjectSelectionTests.ShellAllIncludesEverySolutionTestProjectExceptSelfHosting`.
- The project paths of a branch are extracted twice: `CostTestCategoryTests.AssemblyNames` and `TestScriptProjectSelectionTests.ProjectPaths`.

## Output today

The copies agree on the current `scripts/test.sh`: every architecture test that uses them passes (311 passed in `--project architecture`). Checked by the run's audit, which read each copy.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | test-duration | #2351 |
