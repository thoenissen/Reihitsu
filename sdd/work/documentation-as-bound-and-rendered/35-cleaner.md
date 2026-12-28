Role: cleaner
Commit: d763286
Verdict: clean

`Commit` is the commit this work started from. Cleanup of repair round 1, since `ca0ac26`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over the 11 changed `.cs` files: `Formatted 0 of 11 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
All tests in Release, one run after the other.

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation|FullyQualifiedName~GeneratedCodeTests"`: `Passed! - Failed: 0, Passed: 3251, Skipped: 0, Total: 3251`
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`: `Passed! - Failed: 0, Passed: 34, Skipped: 0, Total: 34`
- Text-only proof: not applicable, no comment fix.

## Follow-up candidates
_None._
