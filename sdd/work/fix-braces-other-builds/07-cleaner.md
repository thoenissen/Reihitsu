Role: cleaner
Commit: 544ea8b923c632eb361bffd4857ee1cd8691d33a
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 11 changed C# files: "Formatted 0 of 11 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer` (RH5405, RH5406, RH5407, RH7107): Failed 0, Passed 397, Total 397.
- `scripts/test.sh --project core` (SyntaxTriviaUtilities): Failed 0, Passed 122, Total 122.
- `scripts/test.sh --project formatter` (EmbeddedStatement, DirectivePreservation, ControlFlowBrace, FollowedByIfDirective, FMT-STRUCT-001 and -003): Failed 0, Passed 112, Total 112.

## Follow-up candidates
_None._
