Role: cleaner
Commit: e2ba5ed5
Verdict: clean

## Formatted
_None._ The 44 changed C# files (`git diff --name-only origin/main -- '*.cs'`) were passed to `scripts/format.sh`: `--check` reports 0 of 44 need formatting, and the run with `--force` formatted 0 of 44. Without an option the script stops at its confirmation prompt for this many files on non-interactive input.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `--project formatter`: Passed 15420, Failed 0, Skipped 0
- `--project analyzer` (`.RH505`, `RH5114`, `RH550`, `AnalyzerResourcesTests`, `AnalyzerPackageMetadataTests`, `CostTestCategoryTests`, `SelfHosting`): Passed 1206, Failed 0, Skipped 0
- `--project cost --filter "FullyQualifiedName~RH5051"`: Passed 4, Failed 0, Skipped 0
- `--project architecture`: Passed 375, Failed 0, Skipped 0

## Follow-up candidates
_None._
