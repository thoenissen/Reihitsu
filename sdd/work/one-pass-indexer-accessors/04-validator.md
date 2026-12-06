Role: validator
Commit: d1416df
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | analyzer 13907/13907, formatter 8775/8775, core 1003/1003, cli 482 passed + 1 skipped of 483, architecture 282/282, tooling 288/288, playground 175/175; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexerSignatureJoinedAfterAccessorListLayoutTests.cs` and `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests.cs`) |

## Failures
None.

## Log
/tmp/validator-one-pass/test.log (default run), /tmp/validator-one-pass/linecount.log (line-count rows), /tmp/validator-one-pass/build.log, /tmp/validator-one-pass/prepare.log
