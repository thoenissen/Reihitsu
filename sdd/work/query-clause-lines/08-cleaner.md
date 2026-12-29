Role: cleaner
Commit: 8fff70f
Verdict: clean

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the 52 C# files of `git diff origin/main` (at c2cfb76) formatted 0 of them. It was run with `--force`, because the CLI refuses that many files without a confirmation when standard input is not interactive.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project formatter`, filtered to the changed test classes (the cost class apart): 1002 passed, 0 failed.
- `scripts/test.sh --no-build --project analyzer`, filtered to the changed test classes: 1057 passed, 0 failed.
- `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~LongExpressionCostTests"`, run alone: 40 passed, 0 failed (the filter selects no test of the analyzer project).

## Follow-up candidates
_None._
