Role: cleaner
Commit: 41c6ada6a2d0afc7188f4152eea2fff7531ddcd3
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was received.

## Formatted
_None._ All 168 changed C# files (`git diff --name-only --diff-filter=d origin/main...HEAD -- '*.cs'`) went into one `scripts/format.sh --force` call.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh --force <168 files>`: `Formatted 0 of 168 file(s).` (`--force` answers the confirmation prompt, which a non-interactive shell cannot; without it the script exits 2 and formats nothing.)
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- No focused test run: the cleaner changed no file.

## Follow-up candidates
_None._
