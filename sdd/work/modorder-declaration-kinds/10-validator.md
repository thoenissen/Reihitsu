Role: validator
Commit: 21fe989
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.100 under $HOME/.dotnet), nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 12942 passed / 0 failed / 0 skipped; Formatter 7749 / 0 / 0; Core 938 / 0 / 0; Cli 473 / 0 / 1; ArchitectureTests 281 / 0 / 0; Tooling 288 / 0 / 0; Playground 103 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed. Run because the diff adds 1231 and 582 lines to two analyzer test files |

Note on the default run: the first attempt was stopped by the background-command time limit while the Playground project was running, so it did not finish. The whole default run was repeated once, with a longer limit, and that repeat is the one reported above. No project was rerun on its own. The one skipped Cli test is a skip, not a failure.

## Failures
None.

## Log
- Build: /root/validator-modorder-build.log
- Default run (complete, reported): /root/validator-modorder-test2.log
- Interrupted first default run (superseded, not reported): /root/validator-modorder-test.log
- Line-count rows: /root/validator-modorder-linecount.log
