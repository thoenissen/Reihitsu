Role: implementer
Commit: 00ed10b
Verdict: tests pass

Repair round 2. The worklist is lead decisions 11–14 of `00-lead.md`, RH7501-004 as changed in e017af0, and the tests of bdef5ed. The prompt named Decision 12 and the Core helper the auditor names. That is a recorded lead decision, not a suspected cause. No other intended fix or hoped-for verdict came with the prompt. Decision 13 is change-doc text, which the spec author handled in e017af0. It needs no code.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider.cs` | `CanMoveBreak` now decides multi-line `/* */` and `/** */` comments through `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines(breakStatement, span)`. The span starts at the first moving trivia, or at the keyword when nothing moves, and ends at `breakStatement.FullSpan.End`. The private `SpansSeveralLines` (with its `///` line-end trimming) is deleted. | RH7501-004 (third condition); decision 12 |
| same | `CanMoveBreak` withholds the fix when an `IsDocumentationCommentLine` trivia stands in any of four places. (1) Behind the token in front of the `break` on its line. (2) In the moving trivia. (3) In the statement's trivia behind the keyword. (4) Behind the `break`'s last token on its line. "Behind a token on its line" is new `GetTriviaBehindTokenOnItsLine`: the token's trailing trivia and, when they end no line, the first line of the next token's leading trivia. That is where a parsed `///` behind code lands. So `break; /// x` (Parse mode, the `}`'s leading trivia) and `A(); /// note` (Parse mode, the `break`'s leading trivia, also when a blank line follows and the line would otherwise stay) are both caught. `HoldsConsecutiveDocumentationCommentLines` is deleted. | RH7501-004 (fourth condition); decisions 11, 14 |
| same | Summaries of `CanMoveBreak`, `IsDocumentationCommentLine`, and `UpdateLeadingTriviaIndentation` describe the new code. The `///` alignment note is removed because no `///` moves any more. `UpdateLeadingTriviaIndentation` keeps reading line ends through `SyntaxTriviaUtilities.EndsLine` (decision 2). | FC-031 |

## Policy owners

- A comment that spans lines withholds a line-moving fix: `rg -n "GetStringsAndCommentsSpanningLines" src --type cs` finds `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` (Core). It is used by `SyntaxIndentationUtilities`, RH3004, and now RH7501. The private copy is removed.
- A `///` line read as text: `DocumentationAnalysisUtilities.IsDocumentationLine`, reused, as in round 1.
- Line end: `SyntaxTriviaUtilities.EndsLine` (Core), reused in `SplitIntoLines` and `GetTriviaBehindTokenOnItsLine`.
- Blank line: `TokenGapAnalysis.IsBlankLine`, unchanged.
- How `///` lines group in mode None: the text emulation is removed. No second owner is left (auditor #3).

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 154 insertions(+), 12 deletions(-). Before this round it was 183/12.
- Round delta (`git diff --shortstat 00ed10b~1 00ed10b -- src`): 30 insertions(+), 59 deletions(-).
- No new type. New private method: `GetTriviaBehindTokenOnItsLine`. Deleted: `HoldsConsecutiveDocumentationCommentLines`, `SpansSeveralLines`.

## Deleted special cases

_N/A._ No shape is declared unsupported. The `///` grouping emulation and the line-end trimming were removed by decision 11.

## Tests run

- `scripts/format.sh <provider>`: Formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks|FullyQualifiedName~RuleDocumentation"`: Passed! Failed: 0, Passed: 121, Total: 121. All 18 that failed on bdef5ed now pass.
- `scripts/build.sh --configuration Debug`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 14652, Total: 14652.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282.
- Probe `scripts/apply-fix.sh RH7501 /tmp/imp1437/in` (Parse mode) on `A(); /// note`, then a blank line, then `break;`: no-fix-offered under LF and CRLF, as RH7501-004 requires. See below.

## Disputed tests or scope

- Test gap, not a dispute: in Parse mode, `A(); /// note` followed by a blank line and then `break;` puts the `///` on a line that `SplitLeadingTrivia` would keep in the block. RH7501-004 says that comment withholds the fix (behind the token in front, on its line). The code withholds it, and the probe above confirms this. Without the blank line, the case is pinned by `NoCodeFixWhenADocumentationCommentStandsAtTheBreak`, which covers `A(); ///` with no blank line. No test pins the case with the blank line. The test implementer could add it.

## Architecture findings

_None._ Auditor findings #2 and #3 are resolved by the change above.

## Follow-up candidates

_None._
