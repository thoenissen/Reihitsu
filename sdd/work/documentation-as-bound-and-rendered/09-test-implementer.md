Role: test implementer
Commit: c07752e
Verdict: tests written

No production code changed. `BaseExtensionDepth` is 1000 with a corrected comment, no bound changed, and two contents are new in `DocumentationTextTests`. All tests are green on this head.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationTextAnalysisCostTests.NestedElementsWithoutTextOnExtensionDeclarationAreAnalyzedInLinearTime` (changed: depth 1000 and 8000 instead of 250 and 2000) | FC-046 | `AnalysisCostVerifier` | green |
| `DocumentationTextTests`, new content `<see cref="string"><?pi ?></see>`: `VerifySummaryWithoutTextIsReported`, `VerifyEveryRuleJudgesTextAlike`, `VerifyIncludedSummaryIsJudgedAsWrittenOne` | the tags these tests had: SHARED-DOC-010; SHARED-DOC-010, SHARED-DOC-014; SHARED-DOC-010, RH8030-003, RH8031-002 | `VerifyRule`, LF and CRLF | green |
| `DocumentationTextTests`, new content `<see cref="string" xml:space="preserve"> </see>`: the same three tests | the same | `VerifyRule`, LF and CRLF | green |

Both contents are expected without text because SHARED-DOC-010 counts the attribute only "when nothing, not even white space, stands between its tags". The implementation existed already, so they were red only against the variants below.

## The cost class, Release

Five runs in a row with `--no-build`, no other build running: 7 passed, 0 failed, each time. The ratio compared with the bound of 20 (the smaller of processor and wall-clock), runs 1 to 5:

| Test | LF | CRLF |
|---|---|---|
| `NestedElementsWithoutText...` | 6.8, 7.1, 7.4, 7.8, 7.1 | 8.2, 8.3, 12.6, 7.6, 6.0 |
| `NestedElementsWithoutTextOnExtensionDeclaration...` | 3.1, 4.6, 3.8, 3.4, 5.3 | 6.5, 7.1, 5.5, 3.5, 5.6 |
| `ManySummariesWithoutText...` | 7.9, 4.9, 8.1, 7.0, 4.5 | 5.0, 6.2, 4.0, 5.8, 4.8 |
| `ManyIncludeElementsOfOneDeclaration...` | 7.9, 7.7, 8.1, 7.0, 7.9 | 7.8, 5.4, 6.8, 4.2, 8.4 |
| `ManyIncludeElementsOfOneSummary...` | 8.8, 7.7, 7.9, 5.2, 7.8 | 10.8, 7.7, 8.0, 7.4, 9.8 |
| `ManyDescriptionsWithIncludeElement...` | 7.5, 8.0, 7.3, 6.6, 8.7 | 8.0, 7.2, 9.3, 8.4, 8.4 |
| `ManyDeclarationsWithIncludeElement...` | 9.6, 9.6, 10.2, 6.4, 7.9 | 10.5, 10.6, 10.6, 10.7, 9.9 |

With `XElement.Parse` put back (in a temporary clone), five runs: the extension test at depth 1000 failed 5 of 5, under LF, with ratios 22.9 to 27.4. `NestedElementsWithoutTextAreAnalyzedInLinearTime` failed 1 of 5 there (CRLF, 20.6), so the extension test is the one that reliably guards the reading.

## Coverage of `ParseDocumentation`

Checked in the temporary clone by leaving out one kind of node at a time and running `DocumentationTextTests`, `DocumentationTagNameTests`, `SummaryWithoutTextTests`, `ExtensionDeclarationDocumentationTests`, `MalformedDocumentationTests`, and `XmlDocumentationExpanderTests` (262 tests, the new contents included). The clone is deleted; it never touched this tree.

| Left out | Result |
|---|---|
| Text | red in many tests |
| White space | red: `VerifyIncludedSummaryIsJudgedAsWrittenOne` (RH8030, RH8031) |
| White space under `xml:space="preserve"` (`SignificantWhitespace`) | red through the new content alone: one diagnostic of 62 missing |
| CDATA section | red: `VerifyIncludedSummaryIsJudgedAsWrittenOne` |
| XML comment | red: `VerifyIncludedSummaryIsJudgedAsWrittenOne` |
| Processing instruction | red through the new content alone: one diagnostic of 62 missing |
| Attributes | red in many tests |
| Namespace of an element | red in many tests |
| Special handling of `xmlns="..."` | red in many tests |
| Namespace declarations as attributes | green, see below |

Start and end tags were not varied; every test that reads documentation needs them.

## Not covered, and why

- A namespace declaration read as an attribute: it changes a result only for an element such as `<see xmlns:x="urn:x"/>`, which is open for batch 3 (`00-lead.md`). No test until it is answered.
- A document type or an XML declaration: neither is well-formed inside the `<member>` element the compiler writes, so `ParseDocumentation` never receives one. Reasoned, not run.
- Malformed documentation: `MalformedDocumentationTests` covers the path.
- Many attributes on one element: accepted cost (`00-lead.md`, decision 10).

## Correction to `05-test-implementer.md`

The last bullet of *What the compiler writes* names a wrong cause: `08-implementer.md` measured the compiler's own time as linear and `XElement.Parse` as the quadratic part.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~DocumentationTextTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"
scripts/test.sh --project architecture
```

Results: 133 passed; 7 passed, five times; 368 passed. `scripts/format.sh` changed nothing in the two files. The timing log also holds the runs in the temporary clone.

## Follow-up candidates
_None._
