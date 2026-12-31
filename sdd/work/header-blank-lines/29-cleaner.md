Role: cleaner
Commit: ba8f9089
Verdict: clean

## Formatted
_None._ `scripts/format.sh --force` over the 8 C# files of `git diff --name-only 6f6bd2d1 HEAD` reported `Formatted 0 of 8 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`. The tree then also held the test implementer's uncommitted edits of the RH5020 and RH8303 analyzer test files, which this role did not format or stage.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH505"`: `Passed! - Failed: 0, Passed: 1014, Skipped: 0, Total: 1014`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests"`: `Passed! - Failed: 0, Passed: 138, Skipped: 0, Total: 138`

## Follow-up candidates
_None._
