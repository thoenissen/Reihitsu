Role: cleaner
Commit: 34f3ef3
Verdict: clean

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over every changed C# file against `origin/main`: "Formatted 0 of 21 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None; the Release build had no warning._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --no-build --filter "FullyQualifiedName~RH5127|...RH5128|...RH5129|...RH5130|...SelfHosting|...ResourcesTests|...PackageMetadata"`: 733 passed, 0 failed.
- `scripts/test.sh --project architecture --no-build`: 375 passed, 0 failed.
- `scripts/test.sh --project cost --no-build --filter "FullyQualifiedName~ConstraintClauseLayoutCodeFixCost|FullyQualifiedName~WrappedListAnalysisCost"`: 31 passed, 0 failed (no matching test in the Formatter part).

## Follow-up candidates
_None._
