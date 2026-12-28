Role: cleaner
Commit: ba7e66b
Verdict: clean

`Commit` is the commit this work started from. Cleanup after the merge of `origin/main`, since `2d80517`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over the 18 changed `.cs` files: `Formatted 0 of 18 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
All in Release, one run after the other; the tests with `--no-build` on the output of the solution build.

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Documentation|FullyQualifiedName~GeneratedCodeTests|FullyQualifiedName~RH0001"`: `Passed! - Failed: 0, Passed: 5098, Skipped: 0, Total: 5098`
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Documentation"`: analyzer `Passed: 48, Failed: 0`; formatter `Passed: 2, Failed: 0`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Documentation"`: `Passed! - Failed: 0, Passed: 2429, Skipped: 0, Total: 2429`
- `scripts/test.sh --project core`: `Passed! - Failed: 0, Passed: 1234, Skipped: 0, Total: 1234`
- Text-only proof: not applicable, no comment fix.

## Follow-up candidates
_None._
