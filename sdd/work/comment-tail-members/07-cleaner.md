Role: cleaner
Commit: b757ed4
Verdict: clean

The prompt held no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh <51 changed C# files> --force`: "Formatted 0 of 51 file(s)." `--force` only answers the confirmation prompt, which a non-interactive run cannot.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer` (whole project, which holds every changed test class): Failed 0, Passed 25230, Skipped 0, Total 25230.
- `scripts/test.sh --project architecture`: Failed 0, Passed 368, Skipped 0, Total 368.

## Follow-up candidates
_None._
