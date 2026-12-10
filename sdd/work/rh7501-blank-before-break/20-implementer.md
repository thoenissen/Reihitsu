Role: implementer
Commit: 17b8bca
Verdict: tests pass

This is the architecture refusal pass. It covers lead decisions 15 and 16 of `00-lead.md`, finding #4 of `17-auditor.md`, RH7501-004 as changed in 7b7f498, and the tests of ed0fdfd. The prompt named the shared predicate of decision 15. That is a recorded lead decision, not a suspected cause. No other intended fix or hoped-for verdict came with the prompt.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs` | `CanMoveBreak` now withholds the fix through the shared `CommentPositionUtilities.IsDocumentationComment`. That predicate covers `///` and `/** */` by kind, or by text when documentation comments are not parsed. `/**/` is not a documentation comment, and `/***` is one. The check still covers the same four places through `GetTriviaBehindTokenOnItsLine`, the moving trivia, and the statement trivia. The private `IsDocumentationCommentLine` (`///` only) is deleted. | RH7501-004 (fourth condition); decisions 15, 16 |
| same | Summaries of `CanMoveBreak` and `GetTriviaBehindTokenOnItsLine` now name both forms and the shared predicate. | FC-031 |

## Policy owners

- A trivia is a documentation comment in every documentation mode. `rg -n "bool IsDocumentationComment\w*\(|IsDocumentationLine\(" src --type cs` finds the following:
  - `CommentPositionUtilities.IsDocumentationComment` (Analyzer/Core) is the owner, and RH7501 now reuses it.
  - It builds on `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` (Core, kind only) and `DocumentationAnalysisUtilities.IsDocumentationLine` (text of a `///` line, also used by RH3201 and RH8301-RH8303).
  - No private copy is left in RH7501.
- Line end: `SyntaxTriviaUtilities.EndsLine`, unchanged. Blank line: `TokenGapAnalysis.IsBlankLine`, unchanged. Multi-line comment: `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines`, unchanged.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 139 insertions(+), 12 deletions(-). Before this pass it was 154/12.
- Delta of this pass: 7 insertions(+), 22 deletions(-).
- No new type and no new method. Deleted: `IsDocumentationCommentLine`.

## Deleted special cases

_N/A._ No shape is declared unsupported. The `///`-only predicate is replaced by the shared one, which decision 15 asks for.

## Tests run

- `scripts/format.sh <provider>`: Formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks|FullyQualifiedName~RuleDocumentation"`: Passed! Failed: 0, Passed: 139, Total: 139. The 12 rows that failed on ed0fdfd now pass.
- `scripts/build.sh --configuration Debug`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 14670, Total: 14670.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282.

## Disputed tests or scope

_None._

## Architecture findings

_None._ This pass resolves finding #4 of `17-auditor.md` by using the shared predicate.

## Follow-up candidates

_None._
