Role: cleaner
Commit: c47dfd0
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the 19 C# files of `origin/main...HEAD`: 0 of 19 changed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- Tests in Release, `--no-build` after that build:
  - `--project analyzer`, filter `RH5309`: 204 passed, 0 failed.
  - `--project cost`, filter `RH5309`: 5 passed, 0 failed.
  - `--project formatter`, filter `BinaryOperator`, `LineBreak`, `Pattern`, `Joined`, `Tuple`, `ForHeader`, `WidthWrap`, `NodeInDocument`, `Slice`: 5174 passed, 0 failed.
  - `--project architecture`: 375 passed, 0 failed.
  - `--project selfhosting`, filter `Name~RH5309|Name~RH2008|Name~RH2111`: 38 passed, 0 failed.

## Follow-up candidates
_None._
