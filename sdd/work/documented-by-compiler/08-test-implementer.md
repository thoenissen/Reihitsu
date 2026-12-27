Role: test implementer
Commit: d33fe9ad8b9f97e6820ea245322f2a9edbfa16e0
Verdict: tests written

Every test of this handover passes on the branch. The prompts carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

`Before` is the result on `src/` of 8ee5a14, before the implementation; `Now` is the result on this commit. Every failure in `Before` is a missing, extra, or displaced diagnostic.

| Test | Requirement / failure class | Helper | Before | Now |
|---|---|---|---|---|
| `PartialMemberDocumentationTests.VerifySpecificationExampleOrdinaryCommentBetweenDocumentationCommentsIsJudgedAsInOnePart` (disputed row 1) | SHARED-DOC-022 | `VerifyRule` | RH8020 fails | passes |
| `PartialTypeDocumentationTests.VerifySpecificationExampleModifiersOfEveryPartDecideTheGroup` (disputed row 2) | SHARED-DOC-002, SHARED-DOC-025 | `VerifyRule` | fails (2 rows) | passes |
| `PartialMemberInheritdocTests.VerifyImplementingPartOfConstructorIsJudgedAsInOnePart` (disputed row 3) | RH8203-004 | `VerifyRule` | fails (2 rows) | passes |
| `PartialMemberInheritdocTests.VerifyInheritdocOfLaterCommentIsReportedOnNameOfImplementingPartOfConstructor` | RH8203-004 | `VerifyRule` | passes | passes |
| `PartialTypeDocumentationTests.VerifySpecificationExampleEmptySummaryNextToMalformedPartIsNotReported` | RH8030-001 | `VerifyRule` | RH8030 fails, RH8001 passes | passes |
| `PartialTypeDocumentationTests.VerifyEmptySummaryIsNotReportedWhereverTheMalformedPartStands` | RH8030-001 | `VerifyRule` | fails | passes |
| `PartialTypeDocumentationTests.VerifySpecificationExampleEmptySummaryOfUnjudgedUnionNextToMalformedPartIsReported` | RH8030-001 | `VerifyRule` | RH8030 reported at the marked place (observed with the replaced test); RH8035 not run | passes |
| `PartialTypeDocumentationTests.VerifyEmptySummaryIsReportedWithoutMalformedHandWrittenPart` | none (FC-003, guard) | `VerifyRule` | passes | passes |
| `PartialTypeDocumentationTests.VerifySpecificationExampleParametersOfPrimaryConstructorNextToMalformedPartAreReported` | RH8101-001 | `VerifyRule` | fails | passes |
| `PartialTypeDocumentationTests.VerifyEveryParameterOfPrimaryConstructorIsReportedWhereverTheMalformedPartStands` | RH8101-001 | `VerifyRule` | fails | passes |
| `PartialTypeDocumentationTests.VerifyDocumentationOfPrimaryConstructorCountsWithoutMalformedPart` | none (FC-003, guard) | `VerifyRule` | passes | passes |
| `ExtensionDeclarationDocumentationTests.VerifySpecificationExampleEmptySummaryOfMergedDeclarationIsTheOnlyReport` | RH8031-001, RH8031-002 | `VerifyRule` | fails | passes |
| `ExtensionDeclarationDocumentationTests.VerifyWrittenEmptySummaryCountsForEveryMergedDeclaration` | RH8031-001, RH8031-002 | `VerifyRule` | fails | passes |
| `ExtensionDeclarationDocumentationTests.VerifyEmptySummaryNextToMalformedMergedDeclaration` | RH8031-001, RH8031-002, SHARED-DOC-013 | `VerifyRule` | fails | passes |
| `XmlDocumentationExpanderTests` (6 tests) | none (unit tests of a helper) | `Assert` | not run: `HasTag(XElement, string)` does not exist there | passes |
| `DocumentationAnalysisUtilitiesTests` (8 tests) | none (unit tests of a helper) | `Assert` | passes | passes |

### The union that is not judged

An earlier state of this handover had `VerifyEmptySummaryOfUnionWithParameterElementNextToMalformedPartIsNotReported`, which failed. Decision 19 and the example `Shape` of RH8030-001 (09-spec-author.md) state the opposite: RH8030 reports the summary. The test above replaces it; it holds the example as written and also runs RH8035, which reports nothing. The same union without the `<param>` element is not reported by RH8030 (last union of `VerifyEmptySummaryIsNotReportedWhereverTheMalformedPartStands`).

### What changed in existing tests

- Row 3: the marked comments are now inserted before the comments of the defining parts. `VerifyInheritdocOfLaterComment…` had the same order of replacements, which wrote the first comment twice into the defining parts; it is corrected the same way and its verdict did not change.
- Row 2: the test held the RH8002 example of SHARED-DOC-002 before. The RH8001 and RH8002 test classes already pin its declarations one by one: explicit, implicit, `private protected`, `protected`, and in a struct.
- Decision 18: the 14 helper tests keep their inputs and expected results. They compile the source and call `HasTag(XElement, string)` on the compiler's documentation, and `HasRequiredDocumentation` with a semantic model. The names lost `WithoutSemanticModel`.

For the implementer: no test calls `HasTag(DocumentationCommentTriviaSyntax, XElement, string)` or passes a null semantic model to `HasRequiredDocumentation` any more. In `src/Reihitsu.Analyzer`, the only other checks for a null semantic model are the two in `IsUnjudgedUnion`; no analyzer test passes a null one.

## Not covered, and why

- RH8101 when the malformed part is generated code: the open output question of 07.
- RH8101 on a primary constructor whose own part has no documentation comment: RH8101-001 leaves it open.
- A union that SHARED-DOC-019 leaves unjudged because the compiler's expansion fails, next to a malformed part: the condition is one shared method, `IsUnjudgedUnion`, called at one place in `IsDocumentationDiscarded`.
- RH8030 with a malformed generated part is in the guard test without a tag, because RH8030-001 names hand-written parts only; expected value from 07, *Internal choices* 3.
- RH8001 on the type of the RH8030 example in other shapes: pinned by `PartialTypeDocumentationTests` (SHARED-DOC-025).
- SHARED-DOC-024 and SHARED-DOC-025 changed only by pointers to RH8030-001 and RH8101-001.
- Failure classes of fixes, formatter, and token gaps: the changed requirements have no code fix and touch no formatter code. LF and CRLF both run in `VerifyRule`.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Core.XmlDoc|FullyQualifiedName~Test.Core.DocumentationAn|FullyQualifiedName~PartialMember|FullyQualifiedName~PartialTypeDoc|FullyQualifiedName~ExtensionDeclarationDoc"`: 412 passed, 1 failed (the replaced test).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"`, with the replacement: 51 passed.
- `scripts/test.sh --project architecture`, after the spec change of 09: 368 passed.
- The `Before` column: the same classes without `XmlDocumentationExpanderTests`, in a temporary worktree with `src/` of 8ee5a14, removed afterwards. Its runs are in the timing log too; two of them stopped at compile errors of my setup.

## Follow-up candidates

_None._
