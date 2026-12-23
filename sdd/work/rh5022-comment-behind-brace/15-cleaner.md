Role: cleaner
Commit: 5aa2f14
Verdict: clean

Repair round 1. No prompt or handover carried an intended fix or a hoped-for verdict that I used.

## Formatted
_None._ The format command left all 28 changed C# files of `origin/main...HEAD` as they were (`Formatted 0 of 28 file(s).`).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): `Build succeeded. 0 Warning(s) 0 Error(s)`.
- Analyzer, RH5022 to RH5028, RH5031, RH5032, RH5301, RH5404, RH6004, RH7303, RH7310, RH8302: 996 passed, 0 failed.
- Formatter, `BlankLine`, `CommentBehindOpeningBraceTests`, `Region`: 1309 passed, 0 failed.
- Core, `TokenGapAnalysis`, `FormattingTextAnalysis`, `Region`: 68 passed, 0 failed.
- Architecture: 367 passed, 0 failed.
- Cost, RH5022, run alone: 3 passed, 0 failed.

## Follow-up candidates
_None._
