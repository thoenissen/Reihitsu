Role: test implementer
Commit: d790973905f88e0fc988c0b34ac4ce22a4bfd134
Verdict: reproduced

Repair round 2, the tests' part of finding 1 of 10-auditor.md, against RH8309-010 as 11-spec-author.md changed it. All tests are in `tests/Reihitsu.Analyzer.Test/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests.cs`: one new method and 16 new data rows. No existing expected value changed; two summaries now name the typographic quote. The prompt carried no intended fix or suspected cause; 10-auditor.md suggests one, and no expected value comes from it.

## Tests

"Red" fails today and must pass after the change; "green" passes today and must stay so. A row runs LF and then CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleWithholdsFixThatWouldMoveAValueWithTypographicQuotes` (LF, CRLF), new | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyNoCodeFixForReportedElementWithAnUnclosedValue`: `x=“1 the text`, `x=”1 the text`, `x=‘1’>…`, `x=’1’>…`, `x= “1”>…`, `x=“`, `<include file=“a.xml” path=“x”/>` | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| The same: `x="1”>S</summary>`, a typographic quote does not close a `"` | RH8309-010 | `VerifyNoCodeFixIsOffered` | green |
| `VerifyNoCodeFixWhenAnotherElementThatMovesHasAnUnclosedValue`: `<custom x=“1”/>` in `///`; `<returns x=“…` in `/** */` on one line and on several | RH8309-010 | `VerifyNoCodeFixIsOffered` | red |
| `VerifyFixSortsElementsInFrontOfABlockWithAnUnclosedValue`: `<remarks x=“1”>K</remarks>` keeps its position | RH8309-004, RH8309-010 | `VerifyCodeFixWithEndOfLine` | green |
| `VerifyFixMovesATagTheParserCompletesWithoutAnUnclosedValue`: `x=“1">S</summary>` (closed), `<param name=“a the text`, `<exception cref=“T:System.Exception the text`, and `x= 1 the text` (a space, but no quote, in front of the value) | RH8309-004, RH8309-010 | `VerifyCodeFixWithEndOfLine` | green |

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Specification example, `<summary x=“1”>S</summary>` behind `<returns>` | LF, CRLF | code fix | reproduced | One fix is registered; none may be offered |
| The ten other red rows | LF | code fix | reproduced | The same; a red row stops at LF, so its CRLF part was not seen failing |

Every red test fails on "No code fix may be offered for the diagnostic at ...", after the marked diagnostics matched.

## Not covered, and why

- **What stands behind the comment (field on one line, directive, later documentation comment) with a typographic quote:** `RegisterCodeFixesCoreAsync` decides through the one call of `WouldMoveUnclosedAttributeValue(documentationComment)`, which reads only the content of the comment. The existing `"` rows of `VerifyNoCodeFixThatWouldTurnTheDeclarationIntoCommentText` and `VerifyNoCodeFixThatWouldTurnACommentOrDirectiveIntoCommentText` and the new rows reach that same call.
- **Fix All around a withheld comment:** pinned by `VerifyFixAllSortsTheCommentsAroundAnUnclosedValue`; it runs only on registered actions, whichever quote withheld one.
- **A kept position in a `/** */` comment:** pinned with a `"` by `VerifySpecificationExampleSortsElementsInFrontOfAnUnclosedValueThatKeepsItsPosition`; the position is compared by block span, in both comment forms alike.
- **Other failure classes:** as in 03-test-implementer.md; this round adds only the opening quote as a dimension (FC-001, FC-002, FC-003).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests"
scripts/test.sh --project architecture
```

Results on this head: 12 failed (every row marked red above, the new method twice), 53 passed; architecture 368 passed. The typographic quotes in the file are the bytes E2 80 98, E2 80 99, E2 80 9C, and E2 80 9D, and no other character of the file is outside ASCII.

## Follow-up candidates

_None._
