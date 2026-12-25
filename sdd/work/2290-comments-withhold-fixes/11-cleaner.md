Role: cleaner
Commit: 797f177
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh <171 files> --force`: "Formatted 0 of 171 file(s)." (`--force` only answers the CLI's confirmation prompt, which a non-interactive shell cannot.) The files are those of `git diff --name-only --diff-filter=d origin/main...HEAD -- '*.cs'`.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-incremental` (Release): 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project analyzer`, whole project because 160 of the changed files are in it: Failed 0, Passed 21027, Skipped 0.
- `scripts/test.sh --no-build --project architecture`: Failed 0, Passed 368, Skipped 0. It ran while the spec author was editing the same tree.
- No C# file differs between dbc5260 and this commit; no C# file was changed by this stage.

## Follow-up candidates
_None._
