Role: implementer
Commit: 6de626a
Verdict: tests pass

This is the second architecture refusal pass. It covers lead decisions 17 and 19 of `00-lead.md`, finding #5 of `23-auditor.md`, RH7501-004 as changed in f47a610, and the tests of 314cd27. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond those recorded decisions.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs` | `CanMoveBreak` now withholds the fix when the block's closing brace does not end its line: its trailing trivia hold no trivia for which `SyntaxTriviaUtilities.EndsLine` holds. A multi-line `/* */` comment is not a line end, so `} /* a` / `b */ case 6:` is withheld. In Parse mode, a documentation comment behind `}` goes to the next token's leading trivia, so `}`'s trailing trivia end no line and the fix is withheld. | RH7501-004 (second condition); decisions 17, 19 |
| same | The documentation-comment check adds a fifth place, `GetTriviaBehindTokenOnItsLine(closeBraceToken)`, through the shared `CommentPositionUtilities.IsDocumentationComment`. This place decides None mode, where `} /// …` and `} /** … */` are ordinary trailing trivia that end the line. A non-documentation comment behind `}` (`//`, `////`, `/* */`, `/**/`, multi-line `/* */` followed by a line end) stays fixable. | RH7501-004 (fifth condition) |
| same | The summary of `CanMoveBreak` now names both new checks. `ApplyCodeFixAsync`, `GetTriviaBehindTokenOnItsLine`, and the other helpers are unchanged. | FC-031 |

## Policy owners

- Line end: `rg -n "static bool EndsLine" src` finds only `SyntaxTriviaUtilities.EndsLine` (Core), which is reused here.
- Documentation comment in every mode: `rg -n "bool IsDocumentationComment\w*\(" src` finds `CommentPositionUtilities.IsDocumentationComment`, which is reused here. It builds on `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` and `DocumentationAnalysisUtilities.IsDocumentationLine`. No private copy.
- Trivia behind a token on its line: the existing private `GetTriviaBehindTokenOnItsLine`, now used at a fifth place. No new helper.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src` after this commit: 1 file changed, 144 insertions(+), 13 deletions(-). Before this pass it was 139/12.
- Delta of this pass: 12 insertions(+), 8 deletions(-). Most of that is the reflowed summary. The code adds one condition and one `Concat`.
- No new type and no new method.

## Deleted special cases

_N/A._ No shape is declared unsupported.

## Tests run

- Red on 6de626a: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"` gave Failed: 24, Passed: 140, Total: 164. This matches `25-test-implementer.md`.
- `scripts/format.sh <provider>`: Formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks|FullyQualifiedName~RuleDocumentation"`: Passed! Failed: 0, Passed: 171, Total: 171.
- `scripts/build.sh --configuration Debug`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 14702, Total: 14702.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282.

## Disputed tests or scope

_None._

## Architecture findings

_None._ This pass resolves finding #5 of `23-auditor.md` by its cause: one check on the end of `}`'s line, through the shared line-end owner.

## Follow-up candidates

_None._
