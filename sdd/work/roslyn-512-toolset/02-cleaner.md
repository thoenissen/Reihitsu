Role: cleaner
Commit: 0328389c (tree checked; this handover is the only change on top)
Verdict: clean

## Formatted
_None._ The only changed C# file, `scripts/proof/verify-text-only.cs`, was skipped by `scripts/format.sh` as having syntax errors (the `#:` directives of a file-based app).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-incremental`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project architecture`: Passed, 375 of 375, 0 failed, 0 skipped.

## Follow-up candidates
_None._
