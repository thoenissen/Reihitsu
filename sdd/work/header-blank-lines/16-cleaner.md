Role: cleaner
Commit: 75a2bcc1
Verdict: clean

Repair round 1: the files of `git diff --name-only 55b51d01 HEAD`.

## Formatted
_None._ (`scripts/format.sh --force` over the 12 changed `.cs` files: formatted 0 of 12.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine"`: Passed, 1399 of 1399.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH505|FullyQualifiedName~Formatting.RH3202"`: Passed, 1198 of 1198.

## Follow-up candidates
_None._
