Role: cleaner
Commit: e53a8c3f386031fce63ba8d95c3d630728cf9874
Verdict: behavior finding

Formatting and the Release build are clean. One self-hosting test fails on this tree; it is not a warning and was left as it is.

## Formatted
_None._ (10 changed C# files passed to `scripts/format.sh`, 0 formatted.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
No unresolved warning.

Failing test, for the lead:

- `AnalyzerViolationReportTests.AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly` (`tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerViolationReportTests.cs`, line 87, file not changed by the run): "Analyzers the compiler loads but no row runs: RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer".
- The test compares the analyzers the compiler loads with `AnalyzerSelfHostingTests.AnalyzerNames`. On this branch that property leaves out the names in `_exemptedAnalyzerNames`, which holds RH2010 (the run's change for escalation 6).
- Resolving it changes a test or the exemption in a test, which this role does not do.

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `--project analyzer`, filter RH2010, RH0001, Test.SelfHosting: 376 passed, 0 failed.
- `--project cost`, filter RH2010: 3 passed, 0 failed.
- `--project architecture`: 368 passed, 0 failed.
- `--project selfhosting`, unfiltered: 7931 passed, 2 failed. One is the test above. The other is `WorkingDocumentsDirectoryContainsNoFiles`, which fails while `sdd/work/` holds this run's files.

## Follow-up candidates
_None._
