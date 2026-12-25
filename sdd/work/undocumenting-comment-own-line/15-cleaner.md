Role: cleaner
Commit: 47d6ead8b3e27cf5f5984baeaa66f148756ff406
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 97 changed C# files of `git diff origin/main...HEAD`, tests included: "Formatted 0 of 97 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s).
- Test classes of the changed `*Tests.cs` files, by class-name filter:
  - analyzer (44 classes): Failed 0, Passed 2927, Skipped 0
  - formatter (17 classes): Failed 0, Passed 935, Skipped 0
  - core (1 class): Failed 0, Passed 146, Skipped 0
- No C# file was changed by this step, so no text-only proof applies.

## Follow-up candidates
_None._
