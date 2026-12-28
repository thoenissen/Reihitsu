Role: test implementer
Commit: 7f3cf53544ca5b16780939e58920f5964e1550db
Verdict: reproduced

All new tests are in `tests/Reihitsu.Analyzer.Test/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests.cs`. A class of its own, because the existing `AnalyzerTests` class would pass the 3000-line limit (RH2111). The prompt carried no intended fix or suspected cause.

## Tests

"Red" means it fails today and must pass after the change; "green" means it passes today and must stay so.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValue` (LF, CRLF); its first comment is the issue's | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValueOfADelimitedComment` (LF, CRLF) | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifySpecificationExampleSortsElementsInFrontOfAnUnclosedValueThatKeepsItsPosition` (LF, CRLF) | RH8309-004, RH8309-010 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `VerifySpecificationExampleMovesValuesThatDoNotRunToTheEndOfTheComment` (LF, CRLF) | RH8309-004, RH8309-010 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `VerifyNoCodeFixForReportedElementWithAnUnclosedValue` (11 forms) | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixWhenAnotherElementThatMovesHasAnUnclosedValue` (5 comments) | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixWhenALaterQuoteClosesTheFirstOne` (LF, CRLF) | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixThatWouldTurnTheDeclarationIntoCommentText` (field, type, enum member) | RH8309-010, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixThatWouldTurnACommentOrDirectiveIntoCommentText` (`//`, `/* */`, `#pragma`, `#if`) | RH8309-010, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixForAnUnclosedValueInFrontOfALaterDocumentationComment` (LF, CRLF) | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyFixSortsElementsInFrontOfABlockWithAnUnclosedValue` (custom element, equal rank) | RH8309-004, RH8309-010 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyFixMovesATagTheParserCompletesWithoutAnUnclosedValue` (6 forms) | RH8309-004, RH8309-010 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyFixAllSortsTheCommentsAroundAnUnclosedValue` (LF, CRLF) | RH8309-004, RH8309-010 | `Verify` with markup in the fixed state | red |
| `GetFixAllScenario` (base-class tests) | no tag | `BatchCodeFixTestsBase` | green |

A test whose rows are not line endings runs LF first and then CRLF in the same row.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `<returns>` in front of `<summary x="1 the text` (the issue) | LF, CRLF | code fix | reproduced | A fix is registered; none may be offered |
| The same between two sortable comments | LF, CRLF | iterative code-fix application | reproduced | `/// <returns>R</returns>    int Stop() => 0;`, the declaration is comment text; the third comment stays unsorted. Expected: outer comments sorted, this one unchanged and reported |
| `/** */` comments, one line and several | LF, CRLF | code fix | reproduced | A fix is registered; none may be offered |

Every red "no fix" test fails on "No code fix may be offered for the diagnostic at ..."; the marked diagnostics match first. The two withheld spec examples stop at their first comment, and a row stops at LF, so the later comments and CRLF of those rows were not seen failing on their own. Other rows cover a custom element, a prefixed `cref`, and a `/** */` comment over several lines, each seen failing.

## Not covered, and why

- **Existing tests with a changed output:** none. A search of `tests` for documentation lines that end inside an open quote finds, for RH8309, nothing; the hits are formatter, RH8204, and RH8401 tests, which the change does not reach.
- **Elements without an end tag, text beside the elements, long element lists:** pinned by `VerifySpecificationExampleWithholdsFixForElementsWithoutEndTag`, `VerifyNoCodeFixForDelimitedCommentWithAnElementWithoutAnEndTagOfItsOwn`, `VerifyNoCodeFixForTextAfterTheLastElement`, and the RH8309 `CodeFixCostTests` (FC-046).
- **Picking the last element:** two and three or more elements are covered, with a last block that moves and one that stays, and of equal rank. A single element is never reported.
- **Formatter classes (FC-010 to FC-014, FC-028, FC-038 to FC-043):** the fix does not call the formatter. **Renamer (FC-018, FC-036):** the fix renames nothing.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests|FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzerTests"
scripts/test.sh --project architecture
```

Results on this head: 33 failed (every row marked red above), 138 passed (the existing RH8309 class is green); the architecture tests passed (368, `EveryRequirementOfAnEnforcedSpecIsCovered` included), before one data row and one summary text of the new class were changed.

## Follow-up candidates

_None._
