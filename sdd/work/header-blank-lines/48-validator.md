Role: validator
Commit: 76e1191acd70384f4bc15254ab45b31046cbe72b
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | `src/` and `tests/` paths changed (for example `src/Reihitsu.Analyzer.CodeFixes/Base/HeaderElementBlankLineCodeFixProviderBase.cs`, `tests/Reihitsu.Analyzer.Test/Formatting/HeaderElementBlankLineTestsBase{TAnalyzer,TCodeFix}.cs`); the check printed no error |
| scripts/test.sh --project architecture | not run | not used: the diff is not build-free |
| Analyzer self-hosting tests | not run | not separately run; the line-count rows below cover the self-hosting scan this run needed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors, 53.17 s |
| scripts/test.sh --project <each default project> | see below | seven projects, all run; the default set in `scripts/test.sh` `all)` branch and `scripts/README.md` ("The default test run") agree |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Default run, per project (head 76e1191a, Release, each with `scripts/test.sh --project <name>`):

| Project | Passed | Failed | Skipped | Result |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | 26546 | 0 | 0 | ok |
| Reihitsu.Formatter.Test | 15459 | 1 | 0 | failed |
| Reihitsu.Core.Test | 1280 | 0 | 0 | ok |
| Reihitsu.Cli.Test | 934 | 0 | 4 | ok |
| Reihitsu.ArchitectureTests | 375 | 0 | 0 | ok |
| Reihitsu.Tooling.Test | 642 | 0 | 0 | ok |
| Reihitsu.Playground.Test | 332 | 0 | 0 | ok |

Line-count rows (Reihitsu.SelfHosting.Test, filtered): 16 passed, 0 failed, 0 skipped.

Default run list compared with `scripts/README.md`: seven projects, the same as the `all)` branch of `scripts/test.sh`. `Reihitsu.SelfHosting.Test` is outside the default run by design and is covered only by the line-count rows.

## Failures
Reihitsu.Formatter.Test, 1 failure:

Reihitsu.Formatter.Test.Regression.Indentation.CommentLedFirstTokenAnchorTests.LambdaBlockAlignsToLambdaBehindCommentThatLeadsTheLine

```
Assertion failed. Expected value to be null.
The formatter must not refuse the input as unsupported: text the parser skips

actual: Reihitsu.Formatter.UnsupportedSyntax

Assert.IsNull(unsupported)
  Stack Trace:
     at Reihitsu.Formatter.Test.Helpers.FormatterPass.AssertNotRefused(UnsupportedSyntax unsupported) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Helpers/FormatterPass.cs:line 126
   at Reihitsu.Formatter.Test.Helpers.FormatterPass.Format(String text, String endOfLine, CSharpParseOptions parseOptions, Int32 maximumLineLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Helpers/FormatterPass.cs:line 49
   at Reihitsu.Formatter.Test.Helpers.FormatterTestsBase.AssertRuleResult(String input, String expected, String endOfLine, CSharpParseOptions parseOptions, Int32 maximumLineLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Helpers/FormatterTestsBase.cs:line 670
   at Reihitsu.Formatter.Test.Helpers.FormatterTestsBase.AssertRuleResult(String input, String expected, CSharpParseOptions parseOptions, Int32 maximumLineLength) in /home/user/Reihitsu/tests/Reihitsu.Formatter.Test/Helpers/FormatterTestsBase.cs:line 387
```

## Log
Full captured output, outside the repository: /tmp/val/analyzer.log, /tmp/val/formatter.log, /tmp/val/core.log, /tmp/val/cli.log, /tmp/val/architecture.log, /tmp/val/tooling.log, /tmp/val/playground.log, /tmp/val/linecount.log. Build output: /tmp/val-build.log. Timing lines: sdd/work/header-blank-lines/timing.log.
