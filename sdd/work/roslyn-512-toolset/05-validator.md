Role: validator
Commit: 2c065e19
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ are not touched, but Directory.Build.props, binaries/*.dll, scripts/lib/dotnet-env.sh, scripts/proof/verify-text-only.cs and .github/workflows/{SonarCloud,deploy-pages,release}.yml are non-Markdown |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors. Log: /tmp/validator-roslyn/build.log |
| scripts/test.sh --no-build | failed | Reihitsu.Analyzer.Test: 9 failed, 28683 passed, 0 skipped of 28692. Formatter 15568, Core 1292, Cli 935 (4 skipped), ArchitectureTests 375, Tooling 653, Playground 332: all passed |
| line-count rows | not run | the diff adds no lines to a test file (numstat: tests/ untouched) |

## Failures
All nine are in Reihitsu.Analyzer.Test, verbatim from the captured log. Each row is one failed test; the exception is the first line of its assertion output.

1. Reihitsu.Analyzer.Test.Formatting.RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests.NoFixIsOfferedForATabRH5601ReportsOnTheLineOfAnotherDirective
   `System.InvalidOperationException: Mismatch between number of diagnostics returned, expected "1" actual "3"`
   Diagnostics of the actual run include: `error CS9378: '#!' must be the first characters on the first line of the file` (Test0.cs(4,1)) and `error CS9314: '#!' directives can be only used in scripts or file-based programs` (Test0.cs(4,2)), alongside the expected RH5103 at (9,14).
2. Reihitsu.Analyzer.Test.Formatting.RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests.FixIsOfferedForATabInTheTextOfADirective
   `System.InvalidOperationException: Context: Diagnostics of test state` / `Mismatch between number of diagnostics returned, expected "1" actual "3"`
3. Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration (LF)
   `System.InvalidOperationException: Context: Diagnostics of test state` / `Mismatch between number of diagnostics returned, expected "1" actual "3"`
4. Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration (CRLF)
   `System.InvalidOperationException: Context: Diagnostics of test state` / `Mismatch between number of diagnostics returned, expected "1" actual "3"`
5. Reihitsu.Analyzer.Test.Formatting.RH5601UseTabsCorrectlyDirectiveTests.SpecExampleTabsInTheTextOfDirectivesAreNotReported
   `System.InvalidOperationException: Mismatch between number of diagnostics returned, expected "0" actual "2"`
6. Reihitsu.Analyzer.Test.Formatting.RH5601UseTabsCorrectlyDirectiveTests.TheFixReplacesOnlyATabDirectlyBehindTheMarkerOfAFileBasedProgramDirective ("\n")
   `System.InvalidOperationException: Context: Diagnostics of test state` / `Mismatch between number of diagnostics returned, expected "2" actual "6"`
7. Reihitsu.Analyzer.Test.Formatting.RH5601UseTabsCorrectlyDirectiveTests.TheFixReplacesOnlyATabDirectlyBehindTheMarkerOfAFileBasedProgramDirective ("\r\n")
   `System.InvalidOperationException: Context: Diagnostics of test state` / `Mismatch between number of diagnostics returned, expected "2" actual "6"`
8. Reihitsu.Analyzer.Test.Formatter.Formatting.RH5601UseTabsCorrectlyFormatterTests.VerifyFormatterKeepsTheTabsInTheTextOfFileBasedProgramDirectivesAndTheyAreNotReported
   `System.InvalidOperationException: Mismatch between number of diagnostics returned, expected "2" actual "4"`
9. Reihitsu.Analyzer.Test.Formatter.Formatting.RH5601UseTabsCorrectlyFormatterTests.VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveFileBasedProgramDirective
   `System.InvalidOperationException: Mismatch between number of diagnostics returned, expected "1" actual "3"`

Every failure is a diagnostic-count mismatch on a file-based program with a `#!` shebang line. The run was not re-run and no cause is proposed here.

## Log
/tmp/validator-roslyn/test.log (full `scripts/test.sh --no-build` output); /tmp/validator-roslyn/build.log (`scripts/build.sh` output). Timing log: /home/user/Reihitsu/sdd/work/roslyn-512-toolset/timing.log
