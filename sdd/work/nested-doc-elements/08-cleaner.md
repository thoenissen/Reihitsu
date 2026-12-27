Role: cleaner
Commit: 492739a
Verdict: clean

## Formatted
_None._ One run of `scripts/format.sh` over the 13 changed C# files: `Formatted 0 of 13 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project analyzer`, RH8310 and RH8307: 180 passed, 0 failed
- `--project formatter`, `Documentation`: 2429 passed, 0 failed
- `--project core`, `DocumentationCommentUtilities`: 107 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed
- `--project cost`, RH8310: 2 passed, 0 failed
- Text-only proof: not applicable.

`origin/main` holds commits that the branch does not contain, so a two-dot diff against it also lists files the run did not change. The file list above is from `origin/main...HEAD`.

## Follow-up candidates
_None._
