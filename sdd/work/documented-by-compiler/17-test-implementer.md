Role: test implementer
Commit: c6b2b27
Verdict: tests written

Tests for answer 1B of batch 4. The prompt carried no intended fix or suspected cause.

## Tests

All in `PartialTypeDocumentationTests`, through `VerifyRule`, which runs LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyMalformedPartWithGeneratedCodeAttributeChangesNothingForPrimaryConstructor` | RH8101-001 | `VerifyRule` | fails: 5 reports instead of 1 |
| `VerifyMalformedPartInGeneratedFileChangesNothingForPrimaryConstructor` (header; `.g.cs` name) | RH8101-001 | `VerifyRule` | both rows fail: 5 reports instead of 2 |
| `VerifyMalformedGeneratedPartDoesNotDiscardWellFormedGeneratedPart` | none: answer 1B with decision 21; RH8101-001 leaves elements in a generated part uncovered | `VerifyRule` | fails: 2 reports instead of 1 |
| `VerifyMalformedHandWrittenPartNextToMalformedGeneratedPartIsStillReported` | RH8101-001 | `VerifyRule` | passes |
| `VerifyWellFormedGeneratedPartKeepsCountingForPrimaryConstructor` | none: guards the output the answer says was not asked and stays | `VerifyRule` | passes |
| `VerifyElementsInMalformedGeneratedPartDoNotCountForPrimaryConstructor` | none: decision 21; RH8101-001 leaves the case uncovered | `VerifyRule` | passes |

Each failure is only the additional RH8101 the answer removes. The other 54 cases of the class pass. No existing test asserts an output the answer changes.

The third test combines the two halves of the answer: malformed XML in a generated part changes nothing, and a well-formed generated part keeps its output. An implementation that reads only the hand-written parts as soon as one generated part is malformed fails it.

## Not covered, and why

- Only a hand-written part is malformed: pinned by `VerifySpecificationExampleParametersOfPrimaryConstructorNextToMalformedPartAreReported` and `VerifyEveryParameterOfPrimaryConstructorIsReportedWhereverTheMalformedPartStands`.
- The new spec example of RH8101-001 (16) was committed while these tests were written. Its shapes, `<inheritdoc/>`, a described parameter, and an undescribed one next to a malformed part with the attribute, are the types `First`, `Second`, and `InFront` of the first test.
- RH8203 calls `XmlDocumentationExpander.GetExpandedDocumentationOfAllParts` too, so a change inside that shared method can change RH8203. Observed on this branch: `<inheritdoc/>` on a hand-written part without a base type is reported next to a malformed generated part, because RH8203 reads the written element. By reading the code, not run: a part without a written `<inheritdoc>`, next to a hand-written part that has one and a malformed generated part, is silent now and would be reported if the shared method skipped the generated part. No answer names RH8203, so no test asserts either.
- Every kind of type: RH8101 has one call of `GetExpandedDocumentationOfAllParts` for all of them (`rg GetExpandedDocumentationOfAllParts src`); class and record struct are used here.
- RH8001 to RH8010, RH8030, and RH8108 next to a malformed generated part: existing tests of the class pin them, and the answer does not change them.
- Code fix and formatter classes: RH8101 has no code fix, and the change does not reach the formatter.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._
