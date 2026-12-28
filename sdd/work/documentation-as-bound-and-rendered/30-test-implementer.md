Role: test implementer
Commit: e728dcd
Verdict: tests written

Repair round 1, the answer of batch 4. No production code changed. The prompt carried the answer to test and no suspected cause or hoped-for verdict. The expected values come from `00-lead.md` and from SHARED-DOC-026, RH8101-001, and entry 8 of the change doc as eb2ed8f states them.

## Tests
In `PartialTypeDocumentationTests`, on `VerifyRule` with LF and CRLF. 35 new rows: 28 red, 7 green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyPartOfNestedTypeInMarkedOuterPartDoesNotCount`, RH8001 and RH8108: the example of batch 4 as it stands | SHARED-DIAG-001, SHARED-DOC-026 | `VerifyRule` | red: RH8001 1 for 2; RH8108 on the generated part |
| `VerifySpecificationExamplePartInsideMarkedTypeDeclarationDoesNotCount`, RH8001 and RH8108 | SHARED-DOC-026 | the same | red |
| `VerifySpecificationExampleMalformedPartInsideMarkedTypeDeclarationChangesNothing`, RH8101 | RH8101-001 | the same | red |
| `VerifyPartsOfNestedTypesInMarkedOuterPartForAllRules`, RH8001, RH8101, RH8108: entry 8 of the change doc | SHARED-DOC-026, RH8101-001 | the same | red |
| `VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount`, RH8001 to RH8010: the marked part in front of, between, and behind two hand-written ones; malformed XML alone, next to a summary, and next to a malformed hand-written part; the modifiers of the generated part still count | SHARED-DIAG-001, SHARED-DOC-026, SHARED-DOC-002 | the same | red, 10 rows |
| `VerifyTypeParameterOfNestedTypeInMarkedOuterPartDoesNotCount`, RH8108: the same three positions; a generated `<typeparam>` and `<inheritdoc>`, malformed XML, a comment only on the generated part; class, struct, interface, record, record struct | SHARED-DIAG-001, SHARED-DOC-026, RH8108-001 | the same | red |
| `VerifyMalformedPartInMarkedOuterPartChangesNothingForPrimaryConstructor`, RH8101: the same three positions; `<inheritdoc>`, `<param>` on two parts, and a malformed hand-written part, which still discards everything | SHARED-DOC-026, RH8101-001 | the same | red: 15 for 6 |
| `VerifyPartOfDeeplyNestedTypeInMarkedPartDoesNotCount`, RH8001, RH8101, RH8108: three levels, the attribute on the outermost or on the middle type, containers of other kinds | SHARED-DIAG-001, SHARED-DOC-026, RH8101-001 | the same | red |
| `VerifyPartOfNestedTypeInMarkedOuterPartOfOtherFileDoesNotCount`, RH8001 and RH8108, the marked file first and second | SHARED-DIAG-001, SHARED-DOC-026 | the same | red, except RH8108 with the marked file second: green |
| `VerifyNestedTypeWithoutHandWrittenPartIsNotReported`, RH8001 and RH8108: both parts lie in the marked part | SHARED-DIAG-001, SHARED-DOC-026 | the same | red: 2 for 0, 1 for 0 |
| `VerifyPartOfNestedTypeInUnmarkedOuterPartCounts`, RH8001, RH8101, RH8108: the same nesting without the attribute, and next to a marked part | SHARED-DOC-026, RH8101-001 | the same | green, 6 rows |

With the 51 red rows of `27-test-implementer.md`, 79 rows of the class are red. In a temporary clone in which a part inside a marked declaration counted as generated, all 35 new rows passed under LF and CRLF, and only those 51 stayed red. The clone served only to show that the tests compile and can pass; it is deleted.

**No existing test asserts the old output**, so none was changed: with an equivalent change in a first clone, every test under `Documentation` passed except those 51.

## Entry 8 of the change doc
*Before* was run on `main` (efa8bef) in a temporary clone, now deleted: all seven rows are right, each with its location. The three new examples compile. **No output differs from what the specs say.**

## Open questions
`29-spec-author.md` raises them, and SHARED-DOC-026 leaves both unspecified, so no test pins either:

1. RH8035 and RH8036 on a part inside a marked part.
2. RH8030 next to malformed XML in such a part.

An observation for the lead: in the first clone, rows for both with the outputs of option A passed without any further change. The one condition in `PartialTypeDocumentation` decides these rules together with RH8001 to RH8010, so option B needs extra code. If the answer is A, the tests to add are two rows (RH8035, RH8036) in `VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount`, with the case types on one hand-written part, and one type in `VerifyEmptySummaryIsReportedWithoutMalformedHandWrittenPart`.

## Not covered, and why
- A nested type in one part inside a marked part: SHARED-DOC-026 covers types in several parts only; RH8001 to RH8010 keep the known deviation (row 19 of *Decisions taken*).
- A `<param>` or `<inheritdoc>` for RH8101 that stands in a part inside a marked one: RH8101-001 leaves it out. `VerifyWellFormedGeneratedPartKeepsCountingForPrimaryConstructor` characterizes it for a marked part.
- The attribute on the nested part itself, and a part in a generated file: `VerifyPartWithGeneratedCodeAttributeInEveryPosition` and the tests of generated files pin them.
- Members inside such a part: `VerifyPartOfNestedTypeIsReportedOnlyInHandWrittenPart` pins them.
- Code-fix, formatter, and idempotency classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"
scripts/test.sh --configuration Debug --project architecture
```

122 passed, 79 failed; architecture tests 368 passed, 0 failed.

## Follow-up candidates
_None._
