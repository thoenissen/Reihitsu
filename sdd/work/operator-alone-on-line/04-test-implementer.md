Role: test implementer
Commit: d433779
Verdict: tests written

No prompt or handover text named an intended fix. Expected values come from the spec examples, the change doc, and handover 03; no patched analyzer was used.

## Tests

Classes: `L2` = `RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`, `L8` = `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests` (both new, `tests/Reihitsu.Analyzer.Test/Formatting/`), `F2`/`F8` = the `…FormatterTests` of the two rules (`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`), `J` = `LoneOperatorJoinBlankLineTests` (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/`). Every test runs under LF and CRLF, except the two Fix All scenarios.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `L2.SpecExampleOperatorWithoutItsRightOperandOnItsLineIsReported` | RH5302-006 | `Verify` | fail |
| `L2.SpecExampleCommentBehindALoneOperatorWithholdsTheFix` | RH5302-005, RH5302-006 | `VerifyNoCodeFixIsOffered` | fail |
| `L2.FixJoinsALoneOperatorWithItsRightOperand` (15 rows: operator, chain position, binding, blank line, trivia in front, operand over lines, parents) | RH5302-004, RH5302-006; FC-004, FC-007, FC-021, FC-027 | `VerifyCodeFixWithEndOfLine` | fail |
| `L2.FixJoinsALoneOperatorInAMember` (5 rows) | RH5302-004, RH5302-006; FC-027 | `VerifyCodeFixWithEndOfLine` | fail |
| `L2.LoneOperatorOutsideItsColumnIsReportedOnce` | RH5302-003, RH5302-006 | `VerifyCodeFixWithEndOfLine` | pass (RH5302-002 reports it today) |
| `L2.SpecExampleFixJoinsEveryLoneOperatorOfTheChain` | RH5302-004, RH5302-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `L2.SpecExampleFixWritesTheChainOnOneLineInAForHeaderAndInATuple` | RH5302-004, RH5302-006; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `L2.TriviaBehindALoneOperatorWithholdsTheFix` (12 rows) | RH5302-005, RH5302-006; FC-019, FC-020, FC-021 | `VerifyNoCodeFixIsOffered` | fail |
| `L2.OperatorWithACommentBesideItAndItsRightOperandOnItsLineIsNotReported` (4 rows) | RH5302-006; FC-003 | `Verify` | pass |
| `L2.FixAllCorrectsEveryDiagnostic` (inherited; overlapping `a && (b \|\| c)`, a chain, and a sibling) | SHARED-FIX-001, SHARED-FIX-002; FC-008 | `GetFixAllScenario` | fail |
| `L8.SpecExampleOperatorWithoutItsBranchOnItsLineIsReported` | RH5308-008 | `Verify` | fail |
| `L8.SpecExampleCommentBehindALoneOperatorWithholdsTheFix` | RH5308-005, RH5308-008 | `VerifyNoCodeFixIsOffered` | fail |
| `L8.FixJoinsALoneOperatorWithItsBranch` (20 rows: each operator, nested in each branch, blank line, trivia in front, parenthesized branch, parents) | RH5308-003, RH5308-004, RH5308-008; FC-004, FC-007, FC-021, FC-027 | `VerifyCodeFixWithEndOfLine` | fail |
| `L8.FixJoinsALoneOperatorInAMember` (5 rows) | RH5308-004, RH5308-008; FC-027 | `VerifyCodeFixWithEndOfLine` | fail |
| `L8.LoneOperatorOutsideItsColumnIsReportedOnce` | RH5308-003, RH5308-008 | `VerifyCodeFixWithEndOfLine` | pass (RH5308-002 reports it today) |
| `L8.SpecExampleFixJoinsBothLoneOperators` | RH5308-003, RH5308-004, RH5308-008 | `VerifyCodeFixWithEndOfLine` | fail |
| `L8.FixWritesTheConditionalOnOneLineInAForHeaderAndInATuple` | RH5308-004, RH5308-008; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `L8.LoneOperatorOfABranchInParenthesesInAForHeaderOrATupleGetsNoFix` | RH5308-007, RH5308-008 | `VerifyNoCodeFixIsOffered` | fail |
| `L8.TriviaBehindALoneOperatorWithholdsTheFix` (12 rows, each for `?` and `:`) | RH5308-005, RH5308-008; FC-019, FC-020, FC-021 | `VerifyNoCodeFixIsOffered` | fail |
| `L8.OperatorWithACommentBesideItAndItsBranchOnItsLineIsNotReported` (4 rows) | RH5308-008; FC-003 | `Verify` | pass |
| `L8.TabInFrontOfABranchThatSpansLinesWithholdsTheFix` | RH5308-008, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fail |
| `L8.TabInFrontOfABranchOnOneLineDoesNotWithholdTheFix` | RH5308-008, SHARED-FIX-013; FC-003 | `VerifyCodeFixWithEndOfLine` | fail |
| `L8.FixAllCorrectsEveryDiagnostic` (inherited; overlapping conditionals and siblings) | SHARED-FIX-001, SHARED-FIX-002; FC-008 | `GetFixAllScenario` | fail |
| `F2.VerifyFormatterJoinsLoneOperatorsWithTheirRightOperands` | RH5302-006, FMT-BREAK-017; FC-010, FC-013 | `VerifyFormatter` | fail (report missing) |
| `F2.VerifyRightOperandThatSpansLinesBehindItsOperatorIsNotReported` | RH5302-006; FC-003, FC-013, FC-022 | `VerifyFormatter` | pass |
| `F8.VerifyFormatterJoinsLoneOperatorsWithTheirBranches` | RH5308-003, RH5308-008, FMT-BREAK-018; FC-010, FC-013 | `VerifyFormatter` | fail (report missing) |
| `F8.VerifyBranchThatSpansLinesBehindItsOperatorIsNotReported` | RH5308-008; FC-003, FC-013, FC-022 | `VerifyFormatter` | pass |
| `J.LoneOperatorIsJoinedAcrossTheBlankLineBehindIt` | FMT-BREAK-017 | `AssertRuleResult` | pass |

Test cases (every row counted, the inherited `CodeFixProvidesFixAllProvider` of both classes included): 112 new, 95 fail, 17 pass. Every failure is `Mismatch between number of diagnostics returned, expected "N" actual "0"`: the lone operator is not reported.

How the parts behind the missing report were checked: a temporary copy of `L2` and `L8` with each reported operator (or the comment in front of it) one column further right, which today's analyzers report, passed 107 of 107, so the fix results, the withheld fixes, and the Fix All results of these fixtures are what the shipped fixes write. The copy was replaced by the committed files. The formatter output of `F2` and `F8` was checked with `scripts/format.sh`.

## Not covered, and why

- Existing tests with an output the change alters: none. No analyzer, code-fix, or CLI test holds a `&&`, `||`, conditional `?`, or conditional `:` alone on its line (`rg` over the raw strings and the `\n` rows of the test projects), so no existing test was changed. The 187 existing RH5302 and RH5308 cases pass.
- Formatter joins of a lone `&&`, `||`, `?`, `:`, with a comment behind the left operand or on the line above: pinned by `LoneOperatorJoinBlankLineTests`. Refusal of trivia behind a lone operator: pinned by `UnsupportedBinaryOperatorCommentTests` and `UnsupportedConditionalOperatorCommentTests`.
- The other examples of RH5302-004, RH5302-005, RH5308-004, RH5308-005, and RH5308-007: unchanged and pinned by the existing classes. That the outer conditional of a parenthesized branch keeps its fix in a header or a tuple: pinned by `FixOfTheOutermostConditionalIsOffered`.
- The `for` header and the tuple position by position: `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests` pins the fix in every position; one header and one tuple per rule are enough for the report.
- Rule-page texts: `AnalyzerPackageMetadataTests` checks the pages; titles and messages do not change.
- FC-046: the change adds no walk that a requirement asks for; whether the written condition adds one is for the audit. FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045: nothing is renamed, bound, or typed. FC-011, FC-012, FC-014, FC-028, FC-038 to FC-043: no formatter phase, entry point, or declared shape changes.
- A missing operand: a syntax error (handover 02).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5302|FullyQualifiedName~RH5308"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LoneOperatorJoinBlankLineTests"
scripts/test.sh --project architecture
```

Observed: analyzer 203 passed, 95 failed; formatter 15 passed; architecture 367 passed, so `EveryRequirementOfAnEnforcedSpecIsCovered` is green now.

## Follow-up candidates

_None._

## Architecture findings

_None._
