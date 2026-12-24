Role: validator
Commit: f0d5556cc87b3f3ec5dd1cb4ec8ee4d647efba2b
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | Diff under src/ and tests/ (e.g. src/Reihitsu.Analyzer/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.cs, src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5408SimpleAutoPropertiesShouldBeSingleLinedWrappedHeadTests.cs). Rule pages documentation/rules/RH5401.md, RH5408.md, RH5419.md also changed. Full run applies. |
| scripts/test.sh --project architecture | not run | Not a build-free diff |
| Analyzer self-hosting tests | not run | Covered by the default run, which includes Reihitsu.Analyzer.Test |
| scripts/build.sh | ok | Release build succeeded, 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer 18574 passed / 0 failed; Formatter 13590 / 0; Core 1122 / 0; Cli 703 passed / 0 failed / 1 skipped (OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory); Architecture 367 / 0; Tooling 623 passed / 6 failed / 0 skipped (629 total); Playground 179 / 0; SelfHosting (within default run) passed. Exit 1, names Reihitsu.Tooling.Test. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed (diff adds lines to test files) |

## Failures
All six failures are in one test method, Reihitsu.Tooling.Test.Unit.TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit, one per parameter set (lineLength, lineEnding, isAccepted). Assertion at tests/Reihitsu.Tooling.Test/Unit/TriviaFreeCommandAcceptedGapTests.cs:line 311 (accepted cases) and line 317 (rejected cases).

1. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (97,"\n",True)
2. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (150,"\n",True)
3. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (150,"\r\n",True)
4. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (151,"\n",False)
5. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (151,"\r\n",False)
6. ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit (187,"\n",False)

Assertion output, as printed for cases 1 to 3 (accepted, expects one accepted gap):
```
Assertion failed. Expected string to contain the specified substring.
expected substring: "TRIVIA-FREE: 1 / 1 passed (100.0 %), 1 accepted gaps"
actual:             "... passed: 1 / 1 (100.0 %) ... accepted gap classes: 0\n\nTRIVIA-FREE: 1 / 1 passed (100.0 %), 0 accepted gaps\n"
comparison:         Ordinal
Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 1 accepted gaps", output)
```

Assertion output, as printed for cases 4 to 6 (rejected, expects zero accepted gaps and 0 / 1 passed):
```
Assertion failed. Expected string to contain the specified substring.
expected substring: "TRIVIA-FREE: 0 / 1 passed (0.0 %), 0 accepted gaps"
actual:             "... passed: 1 / 1 (100.0 %) ... accepted gap classes: 0\n\nTRIVIA-FREE: 1 / 1 passed (100.0 %), 0 accepted gaps\n"
comparison:         Ordinal
Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 0 accepted gaps", output)
```

The tool reports the sample as passed in every case, while the tests expect the accepted-gap cases to count one accepted gap and the rejected cases to count none passed. Stated only as observed output; no diagnosis made.

Not checked against main: the lead has not asked for a Failure on main run, so none was performed.

## Log
/tmp/validator-test.log (full output of `scripts/test.sh --no-build`, outside the repository)
/tmp/validator-build.log (full output of `scripts/build.sh`)
/tmp/validator-linecount.log (line-count rows)
Timing log: /home/user/Reihitsu/sdd/work/rh5408-formatter-joined-heads/timing.log
