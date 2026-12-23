Role: test implementer
Commit: 5b70dd4 (production code unchanged from 2732875)
Verdict: tests written

Repair round 1, findings 1 and 2 of `09-auditor.md`. On this commit, filter `FullyQualifiedName~RH3201`: 215 tests, 16 fail, each on the RH3201 diagnostics of the starting code. Cost tests: 8, 6 fail. Architecture tests: 367 pass.

A failing test stops at its first difference, so the fix results behind the 16 failures have not run on this commit. To check the tests themselves, they ran once in a deleted copy outside the repository, with a throwaway implementation of RH3201-002 as now written and the cost change `09-auditor.md` suggests: all of them passed there, the fix results under both line endings included. The expected values come from the spec and the change doc, not from that copy.

## Tests

`RH3201EmptyLineBetweenCommentsTests` (`tests/Reihitsu.Analyzer.Test/Clarity/`). The diagnostics run under LF and CRLF, each with documentation mode `Parse` and `None`. `VerifySingleFixesAndFixAll` then applies the single fixes and one real Fix All application (document, project, solution) and expects one text for both, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyCommentsBehindAnEmptyCommentOnSeveralLinesAreLeftAsTheParagraphBreak` (12 rows) | RH3201-002, SHARED-FIX-002; FC-003, FC-008 | `VerifySingleFixesAndFixAll` | fail |
| `EmptyCommentBehindAnEmptyCommentOnTwoLinesIsNotReportedNextToACommentLine` (3 rows, each with `/* */` and `//`) | RH3201-002 | `VerifyDiagnostics` | fail |
| `FixesOfSeveralBlocksLeaveTheEmptyCommentsBehindEmptyCommentsOnTwoLines` (the change doc's block, `_a` to `_e`) | RH3201-002, SHARED-FIX-002 | `VerifySingleFixesAndFixAll` | fail |
| `EmptyCommentsOnTheLinesOfAnEmptyCommentOnTwoLinesAreReportedAndRemoved` (23 rows: other content in front, between, behind; none behind the last; each kind of line above and below) | RH3201-001, SHARED-FIX-002; FC-003 | `VerifySingleFixesAndFixAll` | pass |
| `EmptyCommentBehindAnEmptyCommentOnTwoLinesIsReportedAtAnEdgeOfTheFile` (3 rows) | RH3201-001; FC-003 | `VerifyDiagnostics` | pass |
| `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines` | RH3201-001 | `VerifyDiagnostics` | pass; stale row "Slash comment behind an empty comment on two lines" removed, its new value is a row of the first test; summary corrected |

Cost tests, base size against eight times the size, bound 20, LF and CRLF. "Linear" is the largest ratio in the copy with the suggested change, each the smaller of processor and wall-clock time.

| Test | Requirement / failure class | Helper | Expected now | Ratio now | Linear |
|---|---|---|---|---|---|
| `CommentPositionAnalyzerBaseCostTests.DelimitedDocumentationCommentsInAnArgumentListAreAnalyzedInLinearTime` (RH5038, `Parse`) | FC-046 | `AnalysisCostVerifier` | fail | 63 | 7.3 |
| `CommentPositionAnalyzerBaseCostTests.TripleSlashLinesInAnArgumentListAreAnalyzedInLinearTime` (RH5038, `None`) | FC-046 | `AnalysisCostVerifier` | fail | 61 | 7.8 |
| `CommentPositionAnalyzerBaseCostTests.TripleSlashLinesInFrontOfAStatementAreAnalyzedInLinearTime` (RH5036, `None`) | FC-046 | `AnalysisCostVerifier` | fail | 62 | 7.8 |
| `RH3201CommentsMustContainTextAnalysisCostTests.TripleSlashLinesInACallChainAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fail | 63 | 6.4 |
| `RH3201CommentsMustContainTextAnalysisCostTests.DelimitedDocumentationCommentsInASumAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fail | 62 | 5.8 |
| `RH3201CommentsMustContainTextAnalysisCostTests.EmptyCommentsBehindJoinedEmptyCommentsOnTwoLinesAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fail, on the number of diagnostics | not reached | 7.8 |
| the two older tests of that class | FC-046 | `AnalysisCostVerifier` | pass | – | 6.5 |

The sixth guards the new rule: lines that many comments join must not be walked again for each empty comment.

`AnalysisCostVerifier` (`tests/Reihitsu.Analyzer.Test/Base/`) holds what the RH3201 cost class did itself, for both classes. It compares the number of diagnostics and their ID; the older tests compared the list of IDs, which is the same check. `CostTestCategoryTests` lists the new class.

## Not covered, and why

- **The other rules on `CommentPositionAnalyzerBase`, and RH5048**: each asks `CommentPositionUtilities.IsOrdinaryComment` for every comment (`OnSyntaxTree` of the base; `rg "IsOrdinaryComment|IsDocumentingComment" src/Reihitsu.Analyzer`), so RH5036 and RH5038 stand for them.
- **RH5036 on a call chain with a `///` line per call**: quadratic on `main` as well (`09-auditor.md`), so this run did not introduce it. The RH3201 chain test reaches the same `GetDeclarationStartingWith`.
- **`/*` break `*/ /* */` in front of an empty line at an edge of the block**: decision 6 settles the second application; `SeveralEmptyBlockLinesAtTheEdgeOfACommentBlockAreRemovedInTwoApplications` pins the pattern.
- **An unterminated comment behind the joined ones**: it runs to the end of the file, so no line below exists; the edge rows pin that.
- **An empty multi-line comment alone, and `/* */` in front of it**: the diagnostics stay pinned by two rows of `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines`.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH3201|FullyQualifiedName~CommentPositionAnalyzerBase"` (alone; about 3 minutes while the tests fail, seconds once they pass)
- `scripts/test.sh --project architecture`

## Output questions

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
