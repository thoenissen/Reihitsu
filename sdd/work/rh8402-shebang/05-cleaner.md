Role: cleaner
Commit: 85c11ee
Verdict: clean

## Formatted
`src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs` (one call and one signature wrapped). The other three changed C# files were unchanged by the formatter.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None: the Release build reported no warning._

## Unresolved
_None._

## Checks
- `scripts/format.sh` on the 4 changed C# files, second run: `Formatted 0 of 4 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402|FullyQualifiedName~RH0001"`: `Failed: 0, Passed: 427, Skipped: 0, Total: 427`

## Follow-up candidates
_None._
