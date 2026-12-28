Role: test implementer
Commit: 53dba04
Verdict: reproduced

Tests for SHARED-DOC-029 are in the three rule classes under `tests/Reihitsu.Analyzer.Test/Documentation/`: `RH8204DoNotUsePlaceholderElementsAnalyzerTests` (8204), `RH8202ValueTagMustNotBeUsedAnalyzerTests` (8202), `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests` (8107). `T` stands for the rule's tag. No existing test was changed.

## Tests

"Red" fails on the unchanged code, "green" passes. Unless noted, a test runs LF and CRLF, and a "no fix" test also `Parse` and `Diagnose`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| 8204, 8202, 8107 `VerifyNoCodeFixForEmptyElementWithoutClosingToken` (the reproductions) | SHARED-DOC-029, SHARED-FIX-003 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | red |
| 8204 `VerifySpecificationExampleWithholdsFixWhenClosingTokenIsNotWritten` | SHARED-DOC-029, RH8204-003 | same | red |
| 8204 `VerifySpecificationExampleWithholdsFixWhenTagIsClosedByLaterGreaterThanSign` | SHARED-DOC-029, RH8204-003 | same | red |
| 8204 `VerifySpecificationExampleWithholdsFixWhenAttributeQuoteIsNotClosed` | SHARED-DOC-029, RH8204-003 | same | red |
| 8204 `VerifySpecificationExampleWithholdsFixForAttributeValueWithoutQuotesAlone` | SHARED-DOC-029, RH8204-003 | `Verify` with kept diagnostics, then no fix on the result | red |
| 8204 `VerifySpecificationExampleFixesCompleteTagsBesideAndAroundRepairedOnes` | SHARED-DOC-029, RH8204-003 | same | red |
| 8204 `VerifyNoCodeFixWhenClosingTokenOfTagIsMissing` (13 rows) | SHARED-DOC-029, RH8204-003 | `VerifyNoCodeFixForElementIn` | red; the XML-comment and CDATA rows green (no fix today, it must stay so) |
| 8204 `VerifyNoCodeFixWhenTagWithWrittenClosingTokenIsRepaired` (7 rows) | SHARED-DOC-029, RH8204-003 | same | red |
| 8204 `VerifyNoCodeFixWhenAttributeQuoteIsClosedByLaterQuote` (4 rows) | SHARED-DOC-029, RH8204-003 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | red |
| 8204 `VerifyCodeFixForTagsReadWithoutRepair` (9 rows) | SHARED-DOC-029, RH8204-003; FC-003 | `VerifyCodeFixForElementIn` | green |
| 8204 `VerifyFixAllLeavesElementWithRepairedTagUnchanged` (3 rows: beside, around, behind) | SHARED-DOC-029, SHARED-FIX-003; FC-008, FC-027 | `Verify` with kept diagnostics, then no fix on the result | red |
| 8202, 8107 `VerifySpecificationExampleWithholdsFixForElementWithRepairedTag` | SHARED-DOC-029, RH8202-003 / RH8107-006 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | red |
| 8202, 8107 `VerifyNoCodeFixForElementWithRepairedTag` (7 rows each) | SHARED-DOC-029, RH8202-003 / RH8107-006 | same | red |
| 8202, 8107 `VerifyNoCodeFixForClosedElementWithRepairedTagInsideUnclosedOne` | SHARED-DOC-029, RH8202-004 / RH8107-007 | same | red |
| 8202, 8107 `VerifyCodeFixForTagsReadWithoutRepair` (4 rows each) | SHARED-DOC-029, RH8202-003 / RH8107-006; FC-003 | `VerifyCodeFixWithEndOfLine` | green |
| 8202, 8107 `VerifyFixAllLeavesElementWithRepairedTagUnchanged` (2 rows each) | SHARED-DOC-029, SHARED-DOC-018; FC-008, FC-027 | `Verify` with kept diagnostics, then no fix on the result | red |

The three classes: 422 cases, 55 failed, 367 passed. Of the 74 new cases, 55 are red and 19 green.

- Every red "no fix" test fails on `No code fix may be offered for the diagnostic at [...]`, after its marked spans matched.
- Every red `Verify` test fails on the source text after the fixes: the kept element and its text are gone.
- The marked spans of the expected results were checked too: in a temporary order that ran the check of the result first, all 9 cases got past the span check and failed on the offered fix.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `Reads <placeholder / the file`, next line `and the folder` | LF | RH8204 fix | reproduced | fix offered; expected none |
| `<value / the file`, next line `and the folder` | LF | RH8202 fix | reproduced | same |
| `<returns / the file`, next line `and the folder` | LF | RH8107 fix | reproduced | same |

The tests stop at the first failing arm, which is LF; their CRLF arms have not run yet. `00-lead.md` observed the same loss with CRLF.

## Not covered, and why

- `<T/>` alone on its line for RH8202 and RH8107: pinned by `VerifyCodeFixRemovesEmptyValueElement` and `VerifyCodeFixRemovesEmptyReturnsElement`.
- `<T>a</Tx the file`: the end tag has another name; `VerifyNoCodeFixForPlaceholderClosedByEndTagDifferingOnlyInCase` and its RH8202 and RH8107 counterparts pin that condition.
- The full list of repaired shapes for RH8202 and RH8107: `rg CanRewriteElement src` shows that all three providers decide through `DocumentationCommentCodeFixUtilities.CanRewriteElement` (RH8202 and RH8107 through `CanRemoveElement`). Each still has one row per kind of tag.
- Formatter, RH8205, RH8304, RH8305, RH8309, and RH8310: they must stay as they are, and no requirement of this run changes them.
- FC-046: no cost test. The matrix applies if the change walks nodes; the requirement needs only the element's own tags.
- FC-004 to FC-006, FC-019 to FC-026, FC-028, FC-029: the change only withholds a text edit inside a comment; it writes no new code and no layout. FC-010 to FC-014 and FC-038 to FC-043: no formatter phase or precheck is touched. FC-018, FC-036, FC-045: no rename and no type is read.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8204|FullyQualifiedName~RH8202|FullyQualifiedName~RH8107"
scripts/test.sh --project architecture
```

`architecture`: 368 passed, 0 failed; `EveryRequirementOfAnEnforcedSpecIsCovered` passes now.

## Follow-up candidates

_None._
