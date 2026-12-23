Role: cleaner
Commit: 8407f970c42389856f2cce9c1f6a91a9711181eb (tree checked; this run changes only this handover)
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 16 changed C# files against `origin/main` 2ad336e: "Formatted 0 of 16 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded. 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`: Passed, Failed: 0, Passed: 1519, Skipped: 0, Total: 1519.
- `scripts/test.sh --project architecture`: Passed, Failed: 0, Passed: 367, Skipped: 0, Total: 367.

## Follow-up candidates
_None._
