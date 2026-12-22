Role: validator
Commit: c362a1fa1aa6a86e3b48a42eeab7bde058fb2752
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths and non-Markdown sdd/specs/requirement-ids.txt and many .cs files changed; documentation/rules untouched |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | 1 of 7 projects failed: Reihitsu.Cli.Test (1 failed, 682 passed, 1 skipped). Analyzer 17236/0, Formatter 12237/0, Core 1071/0, ArchitectureTests 331/0, Tooling 542/0, Playground 175/0 all passed |
| line-count rows | ok | 16 passed, 0 failed |

## Failures
- Reihitsu.Cli.Test.EndToEnd.CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported
  Error Message: Assertion failed. Expected values to be equal. expected: 0 actual: 1
  Assert.AreEqual(ExitCodes.Success, exitCode)
  at Reihitsu.Cli.Test.EndToEnd.CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported() in tests/Reihitsu.Cli.Test/EndToEnd/CliTokenAloneGapEndToEndTests.cs:line 190

## Log
/tmp/val-test.log (default run, --no-build); /tmp/val-build.log (build); /tmp/val-linecount.log (line-count rows); /tmp/val-prepare.log (prepare)
