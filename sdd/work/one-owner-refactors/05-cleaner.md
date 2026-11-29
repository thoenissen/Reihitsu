Role: cleaner
Commit: cf8d9c9
Verdict: clean

My prompt carried no intended fix or hoped-for verdict. The checks below cover all six issues together, because the run's changes share files.

## Formatted
_None._ `scripts/format.sh --force` over the 30 changed C# files: "Formatted 0 of 30 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- Formatter, filtered to `LineBreakResidueWhitespaceTests`, `ListElementInteriorJoin*` and `ReihitsuFormatterNodeBraceTests`: Passed 108, Failed 0.
- Core, whole project: Passed 937, Failed 0.
- Text-only proof: not applicable, since no comments were fixed.

## Follow-up candidates
_None._

## thoenissen/Reihitsu#1517
Nothing to clean. Verdict clean.

## thoenissen/Reihitsu#1519
Nothing to clean. Verdict clean.

## thoenissen/Reihitsu#1654
Nothing to clean. Verdict clean.

## thoenissen/Reihitsu#862
Nothing to clean. Verdict clean.

## thoenissen/Reihitsu#1937
Nothing to clean. Verdict clean.

## thoenissen/Reihitsu#1989
Nothing to clean. Verdict clean.

## Whole run
Format and Release build are clean; no files were changed by me.
