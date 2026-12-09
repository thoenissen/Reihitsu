Role: cleaner
Commit: (this commit)
Verdict: clean

## Formatted
_None._ (`scripts/format.sh --force` over the 103 changed C# files: Formatted 0 of 103.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | – | – |

Finding #9 (decision 36): the `keepsColumn` param doc in `KeptPartLayout.PlaceCommentLines` now reads "outside every raw string literal of the part".

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `verify-text-only.sh --base fca4e999 --head worktree`: TEXT-ONLY PROOF: PASS, 1 C# comment/layout-only file, changed trivia: documentation.
- Focused tests not run: the only edit is a doc comment, proven text-only.

## Follow-up candidates
_None._
