Role: test implementer
Commit: the commit that adds this file
Verdict: reproduced

## Tests

All in `tests/Reihitsu.Tooling.Test/Unit/`. No spec covers the tool, so no test carries a requirement tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptLockedCliPackageTests.ScriptSucceedsWhileTheCliPackageIsLocked`, 8 rows: `trace.sh`, `format.sh`, `compile-fixture.sh`, `apply-fix.sh`, `trivia-free.sh`, `lane-check.sh` (Debug), `build.sh`, `test.sh` (Release) | issue, *Done when*, first half | `RepositoryScriptRunner`, `CliProjectProperties` (new) | fails, all 8 rows |
| `ReleaseWorkflowCliPackageTests.ReleaseWorkflowWritesTheCliPackageWhereItPublishesItFrom` | issue, *Done when*, second half | `CliProjectProperties` | passes, and must keep passing |

The first test is deterministic: instead of racing scripts, it holds an outdated package file open exclusively, in a temporary directory the build takes from the `PackageOutputPath` environment variable, and runs one script. It writes nothing into the repository's package directories.

The second reads `release.yml`, evaluates the project with the options of its `dotnet build` and `dotnet pack` commands without building, and compares the package path with the pushed globs. It does not read `env:` entries of the workflow.

`TextOnlyProofFixture.FindDotnet` moved unchanged to `RepositoryScriptRunner`, since both new tests need it.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Each of the 8 scripts while the package is locked and outdated | n/a | script | reproduced | exit code 2 (`format.sh`, `build.sh`, `test.sh`: 1) instead of 0 |

Seven rows print the issue's error, `The process cannot access the file '.../Reihitsu.Cli.1.8.0.nupkg' because it is being used by another process`. `lane-check.sh` prints only `The build failed` and `could not read the wording paths from the classifier`. The issue measured `trace.sh` alone; the other scripts are now shown to be affected too.

Check of the tests themselves, in a separate worktree, since removed: with `GeneratePackageOnBuild` set to `false` for every build, all 8 script rows pass and the release test fails. So the rows fail for the package alone, and the release test notices a lost package.

## Not covered, and why

- **Scripts really running in parallel.** Whether two builds collide is chance (10 of 24 at intake), so a permanent test would be unreliable. The tests do not show whether parallel builds collide on another shared file, so repeat the intake measurement after the change, with the package deleted before each round.
- **A real release build.** The release test evaluates properties and writes no package. Run the release workflow's build command once in a clean worktree and look for `src/Reihitsu.Cli/bin/Release/*.nupkg`.
- **`benchmark.sh`, `verify-text-only.sh`.** Their apps have no `#:project` directive, so they do not build the CLI project. `prepare.sh` and `usage.sh` build nothing.
- **Failure classes about syntax, trivia, fixes, and formatting.** No such code changes.

## Commands

`scripts/test.sh --project tooling --filter "FullyQualifiedName~CliPackageTests"` (about 40 s with current builds)

Also run: `TextOnlyProofPathClassTests` (13 of 13 pass) and `scripts/test.sh --project architecture` (331 of 331 pass).

`timing.log` holds one 614-second `test.sh` run. That was a defect of my first version, not of a script: MSBuild worker processes kept the output streams open. The test now sets `MSBUILDDISABLENODEREUSE`.

## Follow-up candidates

- `src/Reihitsu.Analyzer.Package` also sets `GeneratePackageOnBuild`, and a full `build.sh` writes its package. Two full solution builds at the same time may collide on that file; read from the project file and one build's output, not reproduced.
