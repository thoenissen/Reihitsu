Role: test implementer
Commit: 022f6f9ce2f7742072f8090e0da4ea66aa670d86
Verdict: tests written

For the amendment of batch 3 only (e198bb1). Changed files, both in `tests/Reihitsu.Analyzer.Test/Formatting/`: `RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzerTests.cs` (A) and `…CostTests.cs` (C). No assertion of an existing test changed; in C, the shared helpers now take the function that creates the source instead of the gap, and count only directives with the `alias` keyword. No prompt or handover carried an intended fix.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `NoDiagnosticBehindADirectiveWithoutItsSemicolon` (2 rows: file-scoped, block namespace) | RH5119-001; FC-003 | `Verify` | passes |
| A `NoDiagnosticForExternWithoutTheAliasKeyword` (5 rows) | RH5119-005; FC-003, FC-027 | `Verify` | 4 rows fail; the row of a file passes |
| A `NoDiagnosticBehindAnExternWithoutTheAliasKeyword` (3 rows) | RH5119-005; FC-003 | `Verify` | fails |
| A `DirectiveBehindADirectiveThatFollowsAnExternWithoutTheAliasKeywordIsMoved` | RH5119-001, RH5119-005; FC-003 | `Verify`, `ApplyCodeFixAsync` | fails |
| A `IncompleteDirectiveWithTheAliasKeywordIsMoved` (2 rows: no name, no semicolon) | RH5119-005; FC-003 | same | passes |
| A `DirectiveBehindADirectiveWithoutANameIsMoved` | RH5119-005; FC-003 | same | passes |
| A `IndentationIsNotTheOneOfAnExternWithoutTheAliasKeyword` (3 rows: one such `extern`, two, a directive without a name) | RH5119-005, SHARED-USING-010; FC-003 | same | the first 2 rows fail; the third passes |
| C `RegisteringTheFixBehindManyExternsWithoutTheAliasKeywordGrowsLinearly` | FC-046 | `LinearCostVerifier` | passes |

Where the helper is `Verify`, `ApplyCodeFixAsync`, the test runs under LF and CRLF and compares the raw text.

## Scenarios (bug fix)

_N/A._

## How the tests were checked

- On this commit: `RH5119` in the analyzer project, 10 failed, 72 passed of 82. The 10 are the rows above: 8 because of additional diagnostics on, or behind, an `extern` without `alias`, 2 because the moved directive gets no indentation instead of two spaces. Cost: 4 passed. Architecture: 368 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.
- Against a throwaway implementation in a separate worktree, since deleted and not copied anywhere: all 82 pass, so the tests do not contradict each other. With a walk over the block's directives for every registered fix, the new cost test fails (ratio 43, bound 20) and the other three pass.
- One expected value changed after a run: the row `extern alias X` without its semicolon first had code behind it. The parser then places the missing semicolon at the next token, so the reported span ends on a later line; RH5119-002 does not state where a span ends whose semicolon is missing. The row now ends the file, where both readings agree. No test pins the span for code behind such a directive.

## Not covered, and why

- Every example of RH5119-005 and the new example of RH5119-001 are covered.
- `extern` in front of other declarations or modifiers (`extern static void M();`), `extern;`, `extern @alias X;`: in each the `alias` keyword is missing, the condition the covered rows test.
- Comments, tabs, and skipped text in the gap: the amendment does not change the gap or its guard; the existing tests pin them.
- Fix All with an `extern` without `alias` in the block: `FixAllCorrectsEveryDiagnostic` and `EveryDirectiveMovesOntoItsOwnLine` pin the batch behavior, and the amendment changes only which directive is reported and which gives the indentation.
- `SyntaxTokenPositionUtilities.EndsHeaderElement` is shared with RH5114, `TargetAttributePlacementAnalyzerBase`, and the formatter's `MemberLineStartRewriter`. The amendment covers RH5119 and SHARED-USING-010 only. No existing test pins what those three do behind an `extern X;` without `alias`, and none was added, because no requirement of this run names it.
- FC-013: the amendment removes diagnostics only; it cannot make formatter output reported.

## Commands

```bash
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5119"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5119"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
