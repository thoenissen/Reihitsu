Role: implementer
Commit: 8d5114f
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or verdict. I worked from `00-lead.md`, `03-skeptic.md`, `05-spec-author.md`, `06-test-implementer.md`, the accepted change doc, and FMT-BREAK-024.

Before the change, the handed-over formatter tests failed as `06-test-implementer.md` says: 28 failed and 114 passed in the four named classes.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs` | `Apply`: an unattributed auto-accessor list without interior trivia now collapses when the gap between the token in front of `{` and `{` holds no comment, directive, or disabled text (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`). Before, it also required `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`, which needs the whole signature on one line. The lines in front of the token no longer count. The gap condition is unchanged, so the case the requirement leaves undecided (trivia in front of `{`) keeps today's expanded layout, and the characterization tests pin it. I updated the class summary and the `Apply` remarks (FC-031). The collapse helpers did not change. | FMT-BREAK-024 |

## Policy owners
- `rg -n "WouldJoinAcrossUnjoinableTrivia" src` (31 hits): `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in Reihitsu.Core is the one owner of "a join cannot cross this gap". I reuse it. `CanJoinSignatureOntoAccessorList` called it for this same gap, so the gap decision is the one the formatter already used.
- `rg -n "CanJoinSignatureOntoAccessorList" src`: owner `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` (Core). Its only remaining consumer is `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.IsEligibleSimpleAutoProperty`. RH5408 keeps its decision (RH5408-002), as the skeptic's P11 reading says. Its summary does not claim a formatter consumer, so it needed no edit.
- `rg -n "AccessorListLayout|_accessorListLayout.Apply" src`: there is one layout owner with two call sites (property rewriter, indexer brace rewriter). I added no parallel path.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 10 insertions(+), 6 deletions(-). No new type, no new member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~AutoPropertyTrailingCommentTests|FullyQualifiedName~LineBreakRewriterTests"`: Passed: 142, Failed: 0
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests|FullyQualifiedName~RH5408SimpleAutoPropertiesShouldBeSingleLined"`: Passed: 199, Failed: 0
- `scripts/test.sh --configuration Debug --project formatter`: Passed: 8764, Failed: 0
- `scripts/test.sh --configuration Debug --project analyzer`: Passed: 13906, Failed: 0
- `scripts/test.sh --configuration Debug --project cli`: Passed: 482, Skipped: 1 (`OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, platform-conditional), Failed: 0
- `scripts/test.sh --configuration Debug --project core`: Passed: 1003, Failed: 0
- `scripts/test.sh --configuration Debug --project architecture`: Passed: 282, Failed: 0

`ListFollowedByACommentAndAnInitializerOnTheNextLineStaysOnTheNameLine` passes, so `= 5` keeps today's column (decision 10).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
