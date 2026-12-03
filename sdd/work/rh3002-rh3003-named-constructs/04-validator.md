Role: validator
Commit: f2461aa2de3893e9084397e4acda7315af860f50
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13302/13302 passed; Formatter 7951/7951; Core 1001/1001; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/282; Tooling 288/288; Playground 113/113. Exit 0. The first attempt was ended by my own 590 s shell timeout and was rerun in full, detached; only the completed rerun is reported |
| line-count rows (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`) | ok | 18 passed, 0 failed. Run because the diff adds lines to test files (AnalyzerTestsBase, RH3002 ambiguous-shape, RH3002 analyzer and receiver, RH3003 analyzer tests) |

Not run: the lead's requested `scripts/test.sh --project selfhosting --filter "Name~RH3002|Name~RH3003"`. The validator role allows `--filter` only for the line-count rows and for a Failure-on-main check, so I did not run it. If the RH3002/RH3003 self-hosting rows are wanted as evidence, the lead must decide that against the role file.

## Failures
None.

## Log
/tmp/validator-run/test.log (default run, exit 0), /tmp/validator-run/linecount.log (line-count rows, exit 0), /tmp/validator-run/build.log, /tmp/validator-run/prepare.log
