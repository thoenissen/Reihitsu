Role: validator
Commit: 04305c8f
Verdict: #1291: pass; #2099: pass (the run is one whole tree, reported once under Whole run)

## thoenissen/Reihitsu#1291

No validator result belongs to this issue alone; the build and test results apply to the whole tree and are under `## Whole run`.

## thoenissen/Reihitsu#2099

No validator result belongs to this issue alone; the build and test results apply to the whole tree and are under `## Whole run`.

## Whole run

### Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | `dotnet` 11.0.100 already present in `$HOME/.dotnet`; nothing installed |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13907/13907, Formatter 8782/8782, Core 1003/1003, Cli 482 passed + 1 skipped of 483 (skip: `OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, platform-specific), ArchitectureTests 282/282, Tooling 288/288, Playground 175/175; 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: Selfhosting 18/18 passed. Run because the diff adds 467 lines to `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LineBreakRequirementTests.cs` |

### Failures
None.

### Log
- Default run: `/tmp/validator-line-breaks/test.log`
- Build: `/tmp/validator-line-breaks/build.log`
- Prepare: `/tmp/validator-line-breaks/prepare.log`
- Line-count rows: `/tmp/validator-line-breaks/linecount.log`

Note: a first foreground attempt of the default run hit the tool's 10-minute foreground limit and was killed with no test failure recorded; the reported result is from a single complete background run (`--no-build`, same tree), not a rerun chosen for its outcome.
