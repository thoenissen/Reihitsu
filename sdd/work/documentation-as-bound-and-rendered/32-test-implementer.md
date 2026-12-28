Role: test implementer
Commit: 29fb995
Verdict: tests written

Repair round 1, the answers of batch 5, and the examples of 2e97539 (`31-spec-author.md`), which nobody had compiled. No production code changed. The prompt carried the answers and no suspected cause or hoped-for verdict. The expected values come from `00-lead.md`, SHARED-DOC-026, RH8030-001, and entry 8 of the change doc.

## Tests
In `PartialTypeDocumentationTests`, on `VerifyRule` with LF and CRLF. 25 new rows: 17 red, 8 green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyPartOfNestedUnionInMarkedOuterPartDoesNotCount`, RH8035 and, with private unions, RH8036: question 1 as it stands, which is also the union input of entry 8 | SHARED-DIAG-001, SHARED-DOC-026, RH8035-002, RH8036-002 | `VerifyRule` | red: 1 for 2, on the generated part |
| `VerifyEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported`, RH8001 and RH8030: question 2 as it stands, which is also the second new input of entry 8 | SHARED-DOC-026, RH8030-001 | the same | red: RH8001 1 for 0, RH8030 0 for 1 |
| `VerifyIncludedEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported`, RH8030: the sentence of entry 8 on `<include>` | SHARED-DOC-026, RH8030-003 | the same | red: 0 for 1 |
| `VerifySpecificationExampleUnionPartInsideMarkedTypeDeclarationDoesNotCount`, RH8035, RH8036, RH8108 | SHARED-DOC-026 | the same | red |
| `VerifySpecificationExampleEmptySummaryNextToMalformedGeneratedPartIsReported`, RH8001 and RH8030 | RH8030-001 | the same | red: RH8001 1 for 0, RH8030 1 for 2 |
| `VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount`, extended: rows for RH8035 and RH8036 on unions, and for RH8030 on classes and unions; two new types, an empty summary next to malformed XML in the generated part alone, and also in a hand-written part, where RH8030 stays silent | SHARED-DIAG-001, SHARED-DOC-026, SHARED-DOC-002, RH8030-001 | the same | red, 4 new rows |
| `VerifyPartOfDeeplyNestedTypeInMarkedPartDoesNotCount`, extended: RH8030 and RH8035 | SHARED-DIAG-001, SHARED-DOC-026, RH8101-001, RH8030-001 | the same | red, 2 new rows: 0 for 2 each |
| `VerifyNestedTypeWithoutHandWrittenPartIsNotReported`, extended: RH8035 | SHARED-DIAG-001, SHARED-DOC-026 | the same | red: 1 for 0 |
| `VerifyPartOfNestedTypeInUnmarkedOuterPartCounts`, extended: RH8030, written and included, RH8035, RH8036, without the attribute and next to a marked part | SHARED-DOC-026, RH8101-001, RH8030-001, RH8030-003 | the same | green, 6 new rows |
| `VerifyNestedUnionWithParameterElementInMarkedOuterPartIsNotJudged`, RH8035 and RH8036 | SHARED-DOC-019, SHARED-DOC-026 | the same | green, 2 rows |

The class now has 96 red rows: these 17 and the 79 of `30-test-implementer.md`. In a temporary clone in which a part inside a marked declaration counted as generated, all 25 new rows passed, and only the 51 red rows of `27-test-implementer.md` stayed red. The clone served only to show that the tests can pass; no expected value comes from it.

## Before outputs and examples
Run on `main` (efa8bef) in a temporary clone with its own timing log; clone and log are deleted.

| Input | Output on `main` | Change doc |
|---|---|---|
| Union input of entry 8 (question 1), RH8035 | on `Shape` in the marked part only | the same |
| The same with private unions, RH8036 | on `Shape` in the marked part only | the same |
| Second new input of entry 8 (question 2), RH8001 | on `Nested` in the marked part | the same |
| The same, RH8030 | not reported | the same |
| The same with an `<include>` of an empty summary, RH8030 | not reported | the same |

The new examples of SHARED-DOC-026 and RH8030-001 and both new inputs of entry 8 compile. **No output differs from what the specs and the change doc say.** RH8030 on `Service` in the example of RH8030-001 is today's output, as `31-spec-author.md` read from the code.

## Open questions
_None._

## Not covered, and why
- The type that `30-test-implementer.md` suggested for `VerifyEmptySummaryIsReportedWithoutMalformedHandWrittenPart`: the question input and the three positions in `VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount` hold it.
- RH8030, RH8035, and RH8036 with the marked part in another file: `VerifyPartOfNestedTypeInMarkedOuterPartOfOtherFileDoesNotCount` pins it for RH8001 and RH8108. All these rules reach a part's origin only through `PartialTypeDocumentation.Create` (`rg GetGeneratedPartPredicate src` gives its one call).
- An empty summary inside the marked part: `VerifyElementWithoutTextOnPartOfNestedTypeIsReportedOnlyInHandWrittenPart` pins it.
- Code-fix, formatter, and idempotency classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"
scripts/test.sh --configuration Debug --project architecture
```

130 passed, 96 failed; architecture tests 368 passed, 0 failed.

## Follow-up candidates
_None._
