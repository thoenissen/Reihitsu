Role: cleaner
Commit: 8a7029db3ec7391abc7b2db7fd8419bfb43ec52c
Verdict: clean

## Formatted
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` (line wrapping of one signature and one argument list)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh` over the 4 changed C# files: formatted 1 of 4
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`: Passed 388, Failed 0
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH3201"`: Passed 8, Failed 0
- `scripts/test.sh --project architecture`: Passed 368, Failed 0

## Follow-up candidates
_None._
