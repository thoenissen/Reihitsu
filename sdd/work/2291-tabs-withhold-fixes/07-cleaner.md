Role: cleaner
Commit: 9a38648
Verdict: clean

My prompt carried no intended fix, cause, or verdict.

## Formatted
_None._ One `scripts/format.sh` run with `--force` over the 126 `.cs` files of `git diff --name-only origin/main`: "Formatted 0 of 126 file(s)." A first run without `--force` stopped at the confirmation prompt ("would format 126 file(s)") and changed nothing.

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): "Build succeeded. 0 Warning(s) 0 Error(s)".
- `scripts/test.sh --project analyzer --filter <the changed test classes, without the cost class>`: 5,201 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyMode|FullyQualifiedName~KeptPart|FullyQualifiedName~RawString"`: 218 passed, 0 failed.
- `scripts/test.sh --project core`: 1,126 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~ReportedTabCheckCostTests"`: 2 passed, 0 failed.

## Follow-up candidates
_None._
