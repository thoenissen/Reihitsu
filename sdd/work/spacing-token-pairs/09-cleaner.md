Role: cleaner
Commit: 0dc1adc
Verdict: clean

## Formatted
_None._ `scripts/format.sh <the 41 changed C# files> --force`: "Formatted 0 of 41 file(s)." (`--force` answers the confirmation prompt, which cannot be answered without a terminal.) The deleted `InitializerBraceSpacingRule.cs` was not passed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None: the build reported no warning._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `--project analyzer`, filter RH60, Shared.Spacing, RH3202, RemoveWhitespaceRun: Passed 1584, Failed 0
- `--project formatter`, filter Spacing, NonVerbatim: Passed 1072, Failed 0
- `--project selfhosting`, filter RuleSeverityTests: Passed 26, Failed 0
- `--project architecture`: Passed 375, Failed 0
- `--project cost`, filter SpacingAnalysisCost, alone: Passed 12, Failed 0
- All test runs: Release, `--no-build`, after the build above. No code changed, so no text-only proof applies.

## Follow-up candidates
_None._
