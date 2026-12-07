Role: validator
Commit: 4ad3e4e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13965/13965; Formatter 9072/9072; Core 1003/1003; Cli 482 passed, 1 skipped (483 total); ArchitectureTests 282/282; Tooling 288/288; Playground 175/175. 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

The diff adds lines to `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5307IndexerBracketedArgumentsShouldBeSingleLinedFormatterTests.cs` and `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexListElementJudgedAsThePhaseLeavesItTests.cs`, so the line-count rows were run.

The first attempt of the default run was cut short by a 590-second wrapper timeout of mine; its partial output is not a result. The reported run is a single complete run in the background (exit 0), not a rerun.

## Failures
None.

## Log
/tmp/validator-06/test-full.log (default run), /tmp/validator-06/linecount.log (line-count rows), /tmp/validator-06/build.log, /tmp/validator-06/prepare.log
