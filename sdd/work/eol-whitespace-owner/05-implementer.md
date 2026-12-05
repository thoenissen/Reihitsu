Role: implementer
Commit: d0b2763
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore for that reason.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs` | `MoveBeforeOwningToken` no longer removes the whitespace in front of the moved comment in the owning token's leading trivia. `RelocateOffPositionDocumentationComments` no longer removes the last whitespace of the previous token's trailing trivia; it only appends the line breaks. The count-zero registration for delimited comments did nothing but remove that whitespace, so it is deleted from `RegisterRelocation`. `previousToken`/`isPreviousTokenInRoot` are now computed after the delimited branch, where they are used. The summary, the `previousTokenRelocationCounts` parameter doc, and the inline comment are updated (FC-031). | FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ExpressionBodiedMethodTransform.cs` | The `RemoveTrailingWhitespace` on the parameter list's `)` is removed, along with the `using` that is now unused | FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ExpressionBodiedConstructorTransform.cs` | The removals on the parameter list's `)` and the initializer's `)` are removed, together with their stale comment, the initializer-only branch, and the unused `using` | FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/Utilities/EndOfLineWhitespace.cs` | The stale `<remarks>` is rewritten. The old text claimed node-level formatting calls this helper and that the documentation-comment phase trims the same whitespace. It now says the cleanup phase is its only caller and the pipeline's only remover. | FMT-CLEAN-010 (FC-031) |

## Policy owners
`rg -n "RemoveTrailingWhitespace|StripBeforeFollowingLineBreak|CleanWhitespaceBeforeEndOfLine" src` after the change finds these remaining sites:
- `CleanupPhase.cs:193/206`: the owner.
- `TargetWriteBackUtilities.cs:133/183/233`: the node-level write-back exception in FMT-CLEAN-010. Kept.
- `UsingTrailingTriviaBuilder`: the using-phase exception in FMT-CLEAN-010. Kept, not touched.
- `ExpressionBodyToBlockConverter.cs:140`: removes whitespace that starts a line. Out of scope under decision 2.
- `LineBreakTriviaUtilities.cs:227/386` and `TernaryLineBreakRewriter.cs:156`: joins (FMT-BREAK-031). Out of class.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 16 insertions(+), 57 deletions(-). No new type and no new member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~EndOfLineWhitespaceOwnerTests|FullyQualifiedName~ReihitsuFormatterNodeTrailingLineEndTests|FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests|FullyQualifiedName~DelimitedDocumentationRelocationPhaseTests|FullyQualifiedName~ExpressionBodiedTransformTests|FullyQualifiedName~PhaseCombinationTests|FullyQualifiedName~StructuralTransformPhaseIntegrationTests|FullyQualifiedName~PhaseTreeRoundTripTests"`: Passed, Failed 0, Passed 175. This includes the 45 tests that failed before.
- `scripts/test.sh --configuration Debug --project formatter`: Failed 0, Passed 8612.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 0, Passed 13870.
- `scripts/test.sh --configuration Debug --project cli`: Failed 0, Passed 482, Skipped 1. The skipped test is `OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, which runs only on Windows.
- `scripts/test.sh --configuration Debug --project architecture`: Failed 0, Passed 282.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. `scripts/format.sh` over the four files: formatted 0 of 4.

## Disputed tests or scope
_None._

## Architecture findings
_None._ This change removes the duplicate owners that skeptic 01 named in its architecture findings 1 and 2.

## Follow-up candidates
_None._
