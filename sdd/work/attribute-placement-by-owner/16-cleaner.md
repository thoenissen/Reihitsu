Role: cleaner
Commit: a3f95e1
Verdict: clean

## Formatted
_None._ (`scripts/format.sh --force` over the 15 `.cs` files changed both since 11e618c and by the run against `origin/main`: formatted 0 of 15. The other `.cs` files changed since 11e618c are not part of the run's diff; the Release build covers them.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project analyzer`, filter `.RH550`, `.RH551`, `.RH552`, `.RH5530`, `.RH5531`, `TargetAttribute`: Passed 1017, Failed 0.
- `scripts/test.sh --no-build --project architecture`: Passed 368, Failed 0.
- The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Follow-up candidates
_None._
