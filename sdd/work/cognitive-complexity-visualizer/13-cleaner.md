Role: cleaner
Commit: 5e24dd1 (base; this handover is the only change on top of it)
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Formatted
_None._ `scripts/format.sh <the 33 changed .cs files> --force`: "Formatted 0 of 33 file(s)." (`--force` answers the confirmation prompt, which a non-interactive shell cannot.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `--project playground --no-build`: 381 passed, 0 failed.
- `--project analyzer --no-build --filter "FullyQualifiedName~RH2009|FullyQualifiedName~RH2008"`: 343 passed, 0 failed.
- `--project architecture --no-build`: 368 passed, 0 failed.

## Follow-up candidates
_None._
