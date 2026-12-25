Role: cleaner
Commit: c19f6c9cf933723976e60f7ceb004e13aacbfe8e
Verdict: clean

## Formatted
_None._ (one `scripts/format.sh` call over the 12 changed C# files: `Formatted 0 of 12 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): `Build succeeded. 0 Warning(s) 0 Error(s)`.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveBlankLineTests|FullyQualifiedName~DirectiveBelowCommentBlankLineTests|FullyQualifiedName~HeaderElementLineStartTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~BlankLinePhaseDirectiveGapCostTests"`: Passed, 212 of 212.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests"`: Passed, 101 of 101.
- No text-only proof: no file was changed.

## Follow-up candidates
_None._
