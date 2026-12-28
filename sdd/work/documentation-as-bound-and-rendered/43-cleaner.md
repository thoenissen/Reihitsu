Role: cleaner
Commit: af39787
Verdict: clean

`Commit` is the commit this work started from. Cleanup after repair round 2, since `31cb299`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over `tests/Reihitsu.Analyzer.Test/Documentation/MarkedPartDocumentationTests.cs`: `Formatted 0 of 1 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~MarkedPartDocumentationTests"`: `Passed! - Failed: 0, Passed: 210, Skipped: 0, Total: 210`
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368`
- Text-only proof: not applicable, no comment fix.

## Follow-up candidates
_None._
