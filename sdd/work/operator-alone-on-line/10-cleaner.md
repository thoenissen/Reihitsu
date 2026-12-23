Role: cleaner
Commit: 0c74d94
Verdict: clean

No prompt or handover text named an intended fix.

## Formatted
_None._ `scripts/format.sh` over the seven files of `git diff --name-only origin/main -- '*.cs'` reported `Formatted 0 of 7 file(s).`

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5302|FullyQualifiedName~RH5308"`: 299 passed, 0 failed, 0 skipped.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LoneOperatorJoinBlankLineTests"`: 15 passed, 0 failed, 0 skipped.

## Follow-up candidates
_None._
