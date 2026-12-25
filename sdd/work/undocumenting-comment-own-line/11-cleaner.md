Role: cleaner
Commit: d17df244e9a6f7c19c6ee61f92cb10d20dd75bd3
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 95 changed C# files of `git diff origin/main...HEAD`, tests included: "Formatted 0 of 95 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s).
- Test classes of the changed `*Tests.cs` files, by class-name filter:
  - analyzer (42 classes): Failed 0, Passed 2716, Skipped 0
  - formatter (17 classes): Failed 0, Passed 933, Skipped 0
  - core (1 class): Failed 0, Passed 146, Skipped 0
- No C# file was changed by this step, so no text-only proof applies.

## Follow-up candidates
_None._
