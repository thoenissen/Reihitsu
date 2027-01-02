Role: cleaner
Commit: 6bebbd2
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the 15 changed C# files: "Formatted 0 of 15 file(s)."

## Warnings resolved
_None._ The Release build reported no warning.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5126|FullyQualifiedName~RH5127"`: 304 passed, 0 failed, 0 skipped.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysisCostTests|FullyQualifiedName~AttributeArgumentListLayoutCodeFixCostTests"`: 25 passed, 0 failed, 0 skipped.
- `scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests"`: 7 passed, 0 failed, 0 skipped.

## Follow-up candidates
_None._
