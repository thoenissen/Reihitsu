Role: implementer
Commit: the commit that adds this file, on top of a184259
Verdict: tests pass

Repair round 2, decision 26. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's decision itself.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | `KeepsSemicolonBehindClosingBrace` also keeps a semicolon that is the last token of its tree when a comment, a directive, or disabled text lies in front of it. The removal transform and the empty-type conversion already ask this method, so neither changes. The check of that gap moved out of `HasMeaningfulTriviaInFrontOfSemicolon` into the private `HasMeaningfulTriviaInGap`, which both use. `KeepsBracesForAnotherBuild` (private) is now `KeepsBracesForSemicolon`, since another build is no longer the only reason. Summaries updated | FMT-STRUCT-031, FMT-STRUCT-018, RH5110-003 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | Comments only: the second kept case | FMT-STRUCT-031 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | Comment only: formatting the declaration no longer removes that semicolon, so the reason names what a removal would do | RH5404-004 |

No code changed for FMT-INDENT-040: `ContinuationLineContributor.IsScopeToken` places every semicolon that stays behind such a brace.

**Whole-document formatting does not change.** In a compilation unit the end-of-file token follows every semicolon (`GetNextToken(includeZeroWidth: true)`), so the new clause is never true there. The same holds for the empty-type analyzers and fixes, which ask about a declaration in its document.

**Context entry point.** With `FormatNodeInDocumentWithContextAsync`, the clause asks about the last token of the context, not of the target. A context that ends in such a semicolon keeps it while the target is formatted. The only caller that passes a type as context (RH7101) writes back only the field, so nothing of this reaches the output (`21-spec-author.md`).

## Policy owners
`rg -n "HasMeaningfulTriviaInGap|KeepsSemicolonBehindClosingBrace\(" src -g '*.cs'`
- Which semicolon behind a closing brace stays: `KeepsSemicolonBehindClosingBrace`, one owner; asked by `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon` and `KeepsBracesForSemicolon`.
- Whether text lies in the gap: `HasMeaningfulTriviaInGap`, one owner; asked by the method above and by `HasMeaningfulTriviaInFrontOfSemicolon` (RH5404 and the empty-type fixes).

## Production diff size
- This round: 3 files, 37 insertions, 18 deletions. Of these, 11 lines of code added and 5 removed; the rest is comments and one blank line. No new type, no new public member.
- Whole run (`git diff --shortstat origin/main -- src`): 41 files changed, 374 insertions(+), 543 deletions(-).

## Deleted special cases
_N/A._

## Tests run
Red first, both as `22-test-implementer.md` says: `ReihitsuFormatterNodeClosingBraceSemicolonTests` 6 failed, 11 passed; `TextAroundTheSemicolonTests` 121 failed, 33 passed.

After the change, all in Debug, on one build (0 warnings), run at the same time with `--no-build`:
- `scripts/test.sh --project formatter` (whole project, as the prompt asks) — 13477 passed
- `scripts/test.sh --project analyzer --filter` with `FullyQualifiedName~` for RH5110, RH5404, RH5412 to RH5416, and RH5418, which includes `TextAroundTheSemicolonTests` — 1271 passed
- `scripts/test.sh --project core --filter "FullyQualifiedName~EmptyTypeDeclarationSemicolon"` — 30 passed
- `scripts/test.sh --project architecture` — 367 passed

`scripts/format.sh` on the three files: 0 of 3 changed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
