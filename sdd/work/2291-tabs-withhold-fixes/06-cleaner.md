Role: cleaner
Commit: 44d0edfae8427b796d3b31cf735a12d5f2c42215
Verdict: behavior finding

The finding is a failing test that `origin/main` (59db1c6) fails too. The tree itself is clean.

## Formatted
The 12 C# files this branch changes that also changed since bc0e8e3: none needed formatting.
`tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs` was formatted after the warning fix, which also wrapped three further calls in it.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S1172 (error) | `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs`, `GetAllDiagnosticsAsync`, line 202 | The method is now a lambda with a discard at its only use |

The file came unchanged from `origin/main`. It was fixed because neither accepts it: `scripts/build.sh` failed on it here (Release, `--no-incremental`), and on 59db1c6 the `build-and-test`, `selfhosting`, and `cost` checks failed on the same error (job logs). The `sonarcloud` job builds past it.

## Unresolved
`RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzerTests.RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType` fails: expected 1 diagnostic, got 0. The `sonarcloud` job of 59db1c6 fails it too, together with `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` and `OverrideRegionInTheHeaderIsARegionOfTheType`; those two pass here. The test file and the rule are not among the changes this pass covered. The cause was not investigated.

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- analyzer, classes of the changed test files: Passed 1458, Failed 0.
- architecture: Passed 367, Failed 0.
- formatter, `ReihitsuFormatterLayoutOnlyModeTests`: Passed 9, Failed 0.
- cost, classes using `AnalysisCostVerifier`: Passed 41, Failed 0.
- analyzer, RH7308: Passed 43, Failed 1 (above).
- The full default test run was not run.

## Follow-up candidates
`origin/main` is red at 59db1c6 (S1172 and the three tests above); no newer commit on `origin/main` at the time of this pass.
