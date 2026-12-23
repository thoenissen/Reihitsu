Role: test implementer
Commit: 07e3b8b (production code unchanged from `origin/main`)
Verdict: tests written

Focused run on this commit, filter `FullyQualifiedName~RH3201`: 174 tests, 64 fail, 110 pass. Every failure is a differing number of RH3201 diagnostics on the starting code; none is a compile error. Both cost tests fail for the same reason: their diagnostics are asserted before any time is measured. Architecture tests: 367 pass.

Because a failing test stops at its first difference, what follows it has not run yet: the later line endings and documentation modes of a failing row, the fix results and the iteration counts of the failing fix tests, and the measured times of the cost tests.

## Tests

New class `RH3201EmptyLineBetweenCommentsTests` (`tests/Reihitsu.Analyzer.Test/Clarity/`). Its data rows run `Verify` under LF and CRLF, each with documentation mode `Parse` and `None`; the rows with a placeholder run once with `//` and once with `/* */`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyLineNextToAnOrdinaryCommentLineIsNotReported` (9 rows, neighbour above and below) | RH3201-002 | `Verify` | fail |
| `EmptyLineBetweenTwoOrdinaryCommentLinesOfOneKindIsNotReported` (9 rows) | RH3201-002 | `Verify` | fail |
| `EmptyLineNextToADocumentationCommentThatDocumentsNothingIsNotReported` (6 rows, above, below, both) | RH3201-002 | `Verify` | fail |
| `EmptyLineBelowADetachedDocumentationCommentIsNotReported` | RH3201-002 | `Verify` | fail |
| `EmptyLineAboveACommentWhoseLastLineHoldsASecondCommentInFrontOfCodeIsNotReported` | RH3201-002 | `Verify` | fail |
| `LinesOfNothingButEmptyCommentsBetweenCommentLinesAreNotReported` (11 rows) | RH3201-002 | `Verify` | fail |
| `EmptyLineBetweenCommentLinesIsNotReportedAnywhereInAFile` (6 rows) | RH3201-002 | `Verify` | fail |
| `EmptyLineNextToALineThatIsNoCommentLineIsReported` (18 rows) | RH3201-001; FC-003 | `Verify` | 2 rows with a last line that starts with `//` fail, 16 pass |
| `EmptyLineNextToACommentThatDocumentsADeclarationIsReported` (8 rows) | RH3201-001 | `Verify` | row "Last line with two slashes" fails, 7 pass |
| `EmptyLineNextToADirectiveIsReported` (8 rows) | RH3201-001; FC-005, FC-020 | `Verify` | pass |
| `EmptyLineBelowAStringLineThatStartsWithSlashesIsReported` (3 rows) | RH3201-001; FC-022 | `Verify` | fail |
| `EmptyLineAtAnEdgeIsReported` (5 rows) | RH3201-001; FC-003 | `Verify` | pass |
| `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines` (18 rows) | RH3201-001; FC-002, FC-020 | `Verify` | 6 rows fail (`//` behind code, a comment with text, an empty `/** */`, a pragma, `#if`, `#endif`), 12 pass |
| `FixRemovesASlashCommentThatSharesItsLineBetweenCommentLines` | RH3201-005, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `FixRemovesTheEmptyLineBelowACommentWhoseLastLineStartsWithSlashes` | RH3201-005, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `FixRemovesTheEmptyLineBelowAStringLineThatStartsWithSlashes` | RH3201-005 | `VerifyCodeFixWithEndOfLine` | fail |
| `SeveralEmptyBlockLinesAtTheEdgeOfACommentBlockAreRemovedInTwoApplications` | RH3201-001, RH3201-002, RH3201-005; FC-007, FC-008 | `Verify`, 5 single fixes, 2 Fix All applications | fail |
| `SeveralEmptySlashLinesAtTheEdgeOfACommentBlockAreRemovedInTwoApplications` | RH3201-001, RH3201-002, RH3201-005 | as above | pass (unchanged behavior) |
| `EmptyLineNextToAnEmptyCommentOnTwoLinesIsNotReported` | RH3201-001, RH3201-002; FC-007 | `Verify`, 3 single fixes, 2 Fix All applications | fail |
| `FixAllCorrectsEveryDiagnostic` (inherited, own scenario) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base) | `GetFixAllScenario` | fail |

New class `RH3201CommentsMustContainTextAnalysisCostTests`, entered in the expected list of `CostTestCategoryTests` (`Reihitsu.ArchitectureTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyLinesBetweenTripleSlashLinesAreAnalyzedInLinearTime` (1000 and 8000 `/// a` / `//` pairs in front of one declaration) | FC-046 | `LinearCostVerifier` | fail |
| `EmptyCommentsOnOneLineAreAnalyzedInLinearTime` (1000 and 8000 comments on each of three lines) | FC-046 | `LinearCostVerifier` | fail |

Changed in `RH3201CommentsMustContainTextAnalyzerTests`; an `rg` for `RH3201` finds no other test source that uses the rule:

| Test | Change | Requirement | Expected now |
|---|---|---|---|
| `EmptyCommentsNextToBlockCommentLinesAreNotReported` | was `...AreReportedAndRemoved`; output rewritten | RH3201-002 | fail |
| `EmptyLineAboveTripleSlashCommentInMethodBodyIsNotReported` | was `...IsReportedAndRemoved`; output rewritten | RH3201-002 | fail |
| `TrailingEmptyCommentBetweenCommentLinesIsReportedAndRemoved` | was `...IsNotReported`; output rewritten, LF and CRLF | RH3201-001, RH3201-005 | fail |
| `EmptyLineNextToADocumentationCommentIsReported` | tag moved from RH3201-002 | RH3201-001 | pass |

## Not covered, and why

- **Spec and change-doc examples**: covered as single rows, not as whole blocks. The first block of RH3201-001 is pinned by `EmptyCommentsAreReportedOverTheWholeComment`.
- **Rule page sentence**: `AnalyzerPackageMetadataTests` reads headings and table rows, not the description. No test pins it; the spec checker compares it.
- **Fix results for the reported rows**: RH3201-005 to RH3201-008 do not change, and the class's existing tests pin them.
- **Fix of `/*` line break `*/ //` alone on its lines between two comment lines**: only the diagnostics are tested. On unchanged code, one single fix leaves the `//`, which is then no longer reported. `DocumentOrderFixAllProvider` applies the fix of every starting diagnostic, so Fix All removes both (read, not run). By RH3201-001 and RH3201-002, the same holds after the change for `/* */` in place of the `//`, whose diagnostic today remains after the first fix. SHARED-FIX-002 demands both that every starting diagnostic is corrected and that the result equals the single fixes one after another, so it does not name one result here.
- **Classes that cannot reach the change**: no token is removed or moved, no name, type, or formatter phase is involved, so FC-004, FC-006, FC-010 to FC-014, FC-018, FC-023 to FC-030, FC-036, FC-038 to FC-045 do not apply. FC-015, FC-031 are for the review of the code.
- **`/* */` behind a directive**: a directive line admits only `//` comments.
- **Whether the cost tests exceed their bound on a quadratic analysis**: not shown, because no such analysis exists on this commit.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH3201"` (the formatter half matches no test, which is not a failure)
- `scripts/test.sh --project architecture`

## Output questions

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
