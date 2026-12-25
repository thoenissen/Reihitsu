Role: cleaner
Commit: 3c51bae83edd60607c212b8ab007868659aab76a
Verdict: clean

## Formatted
_None._ (one `scripts/format.sh` call over the 4 C# files changed since 7ac4d4d: `Formatted 0 of 4 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): `Build succeeded. 0 Warning(s) 0 Error(s)`.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~HeaderGapDirectiveBlankLineTests|FullyQualifiedName~MemberGapDirectiveBlankLineTests"`: Passed, 52 of 52.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLinePhaseDirectiveGapCostTests"`, alone: Passed, 2 of 2.
- No text-only proof: no file was changed.

## Follow-up candidates
_None._
