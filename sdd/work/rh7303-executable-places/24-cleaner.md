Role: cleaner
Commit: 83e08b3
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 7 C# files: "Formatted 0 of 7 file(s)")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- Worklist (decision 30): `RegionDirectivesInsideExecutableCodeAreReported` renamed to `RegionDirectivesInsideAnElementAreReported`; only that line changed.
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests"`: Passed, Failed 0, Passed 38, Total 38.

## Follow-up candidates
_None._
