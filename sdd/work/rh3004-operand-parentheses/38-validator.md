Role: validator
Commit: cfbb288
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 14638 passed; Formatter 9150 passed; Core 1009 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (run because the diff adds lines to tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs) |

## Failures
None.

## Log
- /tmp/rh3004-validator/prepare.log
- /tmp/rh3004-validator/build.log
- /tmp/rh3004-validator/test.log (default run)
- /tmp/rh3004-validator/linecount.log (line-count rows)
