Role: test implementer
Commit: b86ad97
Verdict: tests written

Tests for answer 1B of batch 4. The prompt carried no intended fix or suspected cause.

## Tests

All in `PartialTypeDocumentationTests`, through `VerifyRule`, which runs LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyMalformedPartWithGeneratedCodeAttributeChangesNothingForPrimaryConstructor` | RH8101-001 | `VerifyRule` | fails: 5 reports instead of 1 |
| `VerifyMalformedPartInGeneratedFileChangesNothingForPrimaryConstructor` (header; `.g.cs` name) | RH8101-001 | `VerifyRule` | both rows fail: 5 reports instead of 2 |
| `VerifyMalformedGeneratedPartDoesNotDiscardWellFormedGeneratedPart` | RH8101-001 | `VerifyRule` | fails: 2 reports instead of 1 |
| `VerifyMalformedHandWrittenPartNextToMalformedGeneratedPartIsStillReported` | RH8101-001 | `VerifyRule` | passes |
| `VerifyWellFormedGeneratedPartKeepsCountingForPrimaryConstructor` | none: guards the output the answer says was not asked and stays | `VerifyRule` | passes |

Each failure is only the additional RH8101 the answer removes. The other 52 cases of the class pass. No existing test asserts an output the answer changes.

The third test combines the two halves of the answer: malformed XML in a generated part changes nothing, and a well-formed generated part keeps its output. An implementation that reads only the hand-written parts as soon as one generated part is malformed fails it.

## Not covered, and why

- Only a hand-written part is malformed: pinned by `VerifySpecificationExampleParametersOfPrimaryConstructorNextToMalformedPartAreReported` and `VerifyEveryParameterOfPrimaryConstructorIsReportedWhereverTheMalformedPartStands`.
- The malformed generated part itself holds a `<param>` or `<inheritdoc>` element, such as `<param name="a">a & b</param>`, and nothing else describes the parameter. The answer shows no such input, and "as if not malformed" can be read either way. SHARED-DOC-012 and SHARED-DOC-025 say that discarded documentation describes nothing, which gives a report, as on the branch now. For the spec author to state; no test asserts it.
- Every kind of type: `rg GetExpandedDocumentationOfAllParts src` shows one call in RH8101 for all of them; class and record struct are used here.
- RH8001 to RH8010, RH8030, and RH8108 next to a malformed generated part: existing tests of the class pin them, and the answer does not change them.
- Code fix and formatter classes: RH8101 has no code fix, and the change does not reach the formatter.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._
