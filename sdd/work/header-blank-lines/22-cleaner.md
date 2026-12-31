Role: cleaner
Commit: 1ba862a2
Verdict: clean

Repair round 1: the files of `git diff --name-only b989051a HEAD`.

## Formatted
_None._ (`scripts/format.sh --force` over the 4 changed `.cs` files: formatted 0 of 4.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine"`: Passed, 1436 of 1436.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH505"`: Passed, 915 of 915.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH3202"`: Passed, 291 of 291.

## Follow-up candidates
_None._
