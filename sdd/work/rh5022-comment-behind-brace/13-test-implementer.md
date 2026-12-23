Role: test implementer
Commit: 8793cee
Verdict: tests written

Repair round 1. `10-auditor.md` suggests changes for its findings; I did not use them. The expected values come from the spec examples and requirements.

On this head, 50 test cases fail and wait for the repair: 27 of 204 in the focused analyzer run, 20 of 23 in the focused formatter run, and the 3 cost tests. Observed differences: a fix that is offered, an RH5022 diagnostic below a missing brace, a cost ratio above the bound, or the kept blank line missing (with it, CS1040 where a directive follows). The formatter's input and expected text differ only in blank lines, and where a failing test shows the output, it differs only in the kept line.

## Tests

`A/` is `tests/Reihitsu.Analyzer.Test/Formatting/`, `AF/` is `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`, `F/` is `tests/Reihitsu.Formatter.Test/Regression/BlankLines/`. Every test covers LF and CRLF unless noted.

New class `A/RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBlankLineThatDirectiveNeedsIsReportedWithoutFix` (4 comment shapes in front of `#if`; `#pragma`, `#nullable`, `#region`, and four kinds of comment below) | RH5022-001, RH5022-004, SHARED-BLANK-011, SHARED-DIAG-010 | `VerifyNoCodeFixIsOffered` | 11 of 11 fail |
| `VerifyRunOfBlankLinesThatDirectiveNeedsIsReportedOnceWithoutFix` (`#endregion`) | RH5022-003, RH5022-004, SHARED-BLANK-011 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixIsWithheldInDocumentationModeDiagnose` (one line ending) | RH5022-004, SHARED-BLANK-011 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixDeletesBlankLineThatDirectiveDoesNotNeed` (6 comment shapes outside the class, in front of `#if`) | RH5022-004, SHARED-BLANK-011 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixDeletesBlankLinesDirectlyInFrontOfToken` (closing brace, two blank lines, code, code with a directive below it) | RH5022-004, SHARED-BLANK-011 | `VerifyCodeFixWithEndOfLine` | passes |
| `GetFixAllScenario` (withheld line between two fixable ones; one line ending) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base test) | `BatchCodeFixTestsBase` | fails |

New class `A/RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests` (category `Cost`, listed in `CostTestCategoryTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BracesAlongOneCallChainAreAnalyzedInLinearTime` (1000 and 8000) | FC-046, no tag | `LinearCostVerifier` | fails, ratio 54.0 |
| `BracesAlongAnElseIfChainAreAnalyzedInLinearTime` (400 and 3200) | FC-046, no tag | `LinearCostVerifier` | fails, ratio 58.1 |
| `BracesOfNestedBlocksAreAnalyzedInLinearTime` (400 and 3200) | FC-046, no tag | `LinearCostVerifier` | fails, ratio 53.5 |

The bound is 20. The same class, copied into a worktree of `main`, passes with ratios from 2.6 to 6.8, so the inputs separate the replaced linear code from the head. On the head, each test stops at LF.

In existing classes:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `A/RH5022…CommentBehindBraceTests.VerifyBlankLineBelowMissingBraceIsNotReported` (5 inputs) | RH5022-001, SHARED-BLANK-010 | `Verify` without compiler diagnostics | 4 fail; `class C // note` with one blank line passes |
| `AF/RH5022…FormatterTests.VerifyFormatterKeepsReportedBlankLineThatDirectiveNeeds` (first example, `M` and `N`) | FMT-BLANK-007, SHARED-BLANK-011, SHARED-DIAG-010 | `VerifyFormatterKeepsReportedShape` | fails |
| `A/RH7303…VerifyFixKeepsBlankLineThatTheLineBehindTheRegionNeeds` (3 comment shapes with `#pragma`, one with a comment behind the region) | SHARED-FIX-007, SHARED-BLANK-011 | `Verify` | fails |
| `A/RH7303…VerifyFixRemovesBlankLineInFrontOfCodeBelowDocumentationCommentBehindOrdinaryComment` | SHARED-FIX-007, SHARED-BLANK-011 | `Verify` | passes |
| `A/RH7310…CodeFixKeepsTheBlankLineThatTheLineBehindTheRegionNeeds` (the same 4 shapes) | SHARED-FIX-007, SHARED-BLANK-011 | `VerifyCodeFixWithEndOfLine` | fails |
| `A/RH7310…CodeFixRemovesTheBlankLineInFrontOfCodeBelowADocumentationCommentBehindAnOrdinaryComment` | SHARED-FIX-007, SHARED-BLANK-011 | `VerifyCodeFixWithEndOfLine` | passes |

New class `F/BlankLineThatDirectiveNeedsTests`, all with `AssertRuleResult` (LF, CRLF, second pass):

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `BlankLineInFrontOfConditionalDirectiveStays` (first example; `N` is decision 14) | FMT-BLANK-007, FMT-BLANK-010, SHARED-BLANK-011 | fails |
| `BlankLineBelowCommentsBehindBraceStaysInFrontOfTrivia` (8 rows, one and two blank lines) | FMT-BLANK-007, SHARED-BLANK-011 | fails |
| `BlankLineBetweenCommentsBehindBraceAndRegionDirectiveStays` (`#region`, `#endregion`; one and two blank lines) | FMT-BLANK-007, SHARED-BLANK-011 | fails |
| `BlankLineBelowCommentsOnTheirOwnLineStaysInFrontOfTrivia` (decision 14; 8 rows, one and two blank lines) | FMT-BLANK-010, SHARED-BLANK-011 | fails |
| `BlankLineInFrontOfDirectiveAtTheEndOfTheFileStays` | FMT-BLANK-010, SHARED-BLANK-011 | fails |
| `BlankLinesDirectlyInFrontOfClosingBraceAreRemoved` (behind the brace and on a line of its own; one and two blank lines) | FMT-BLANK-007, SHARED-BLANK-011 | passes |
| `BlankLineThatDirectiveDoesNotNeedIsRemoved` (third example, and two shapes outside the class) | FMT-BLANK-007, FMT-BLANK-010, SHARED-BLANK-011 | passes |

## Not covered, and why

- RH5031, RH5032, and the region fixes with a missing brace: they read the brace lines through the one call `FormattingTextAnalysisUtilities.GetOpeningBraceLineEndIndices`, as RH5022 does (`rg GetOpeningBraceLineEndIndices src`: four callers, no other line form). The formatter leaves code with syntax errors unchanged. The same call is why the cost tests measure RH5022 alone.
- The class in the documentation mode `None`: there, no comment behind the brace is leading trivia, so SHARED-BLANK-011 keeps nothing, and no caller passes `None` to a code fix. The report in `None` is tested for neighboring comments by `VerifyDocumentationModeDoesNotChangeTheReportedLine`, not for this exact shape.
- Disabled text directly behind the run: a directive always stands in front of it, and the directive rows cover that.
- Code fixes that format through the formatter, such as RH5301 and RH5404: not run for this class; the formatter tests cover the removals they use.
- Comments on a line of their own in front of `#region`: SHARED-BLANK-005 requires that blank line anyway, and the formatter already keeps it (run with `scripts/format.sh`).
- F5, the RH8302 fix: its own issue.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5022|FullyQualifiedName~RH7303|FullyQualifiedName~RH7310"
scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLineThatDirectiveNeedsTests|FullyQualifiedName~CommentBehindOpeningBraceTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5022"
scripts/test.sh --project architecture
```

Run the cost command alone; it needs an idle machine. The architecture tests pass (367 of 367), `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

_None._
