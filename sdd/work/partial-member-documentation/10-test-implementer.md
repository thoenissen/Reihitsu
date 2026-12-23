Role: test implementer
Commit: f48a93f99aa1e5b65ed7348fde31ed0cc7406ce7 (production code), specs of 3fa98a9; the tests are in the commit that adds this file
Verdict: tests written

Repair round 1, finding 1 of `08-auditor.md`: 13 methods with 109 rows added to `tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs`. 49 new rows fail and 60 pass; the 62 rows that were there still pass. No existing test changed.

Every new test also holds the same comments on a declaration in one part, so the expected value is checked in the same source: no failing row differs there.

"All separators" are six: `//`, `/* */`, `#pragma`, `#region` with `#endregion`, `#if` with `#endif` without and with disabled text.

## Tests
Names without the leading `Verify`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOrdinaryCommentBetweenDocumentationCommentsIsJudgedAsInOnePart` (RH8101) | SHARED-DOC-020 | `VerifyRule` | fails |
| `IncludedContentInFrontOfSeparatorDoesNotCountForEitherPart` (RH8101, RH8105, RH8108, RH8020; all separators) | SHARED-DOC-020 | `VerifyRule` | fails, 24 rows |
| `ElementsInFrontOfSeparatorDoNotCountForEitherPart` (RH8101, RH8105, RH8108, RH8020): in the first comment, between two separators | SHARED-DOC-020 | `VerifyRule` | fails, 4 rows |
| `FurtherCommentOrSeparatorDoesNotMakeElementsInFrontOfSeparatorCount` (same rules): in the second of two comments, with a separator behind the last comment | SHARED-DOC-020 | `VerifyRule` | fails, 4 rows |
| `DocumentationBehindSeparatorCountsForItsOwnPart` (same rules; all separators): direct, included | SHARED-DOC-020 | `VerifyRule` | passes, 24 rows |
| `FurtherCommentOrSeparatorDoesNotMakeDocumentationBehindSeparatorIgnored` (same rules; all separators): in the second of two comments, with a separator behind it | SHARED-DOC-020 | `VerifyRule` | passes, 24 rows |
| `IncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfNonPrivateConstructorsMethodsAndProperties` (RH8017, RH8020, RH8022) | SHARED-DOC-020 | `VerifyRule` | fails, 3 rows |
| `IncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfNonPrivateIndexersAndEvents` (RH8024, RH8028) | SHARED-DOC-020 | `VerifyRule` | fails, 2 rows |
| `IncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfPrivateConstructorsMethodsAndProperties` (RH8018, RH8021, RH8023) | SHARED-DOC-020 | `VerifyRule` | fails, 3 rows |
| `IncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfPrivateIndexersAndEvents` (RH8025, RH8029) | SHARED-DOC-020 | `VerifyRule` | fails, 2 rows |
| `IncludedInheritdocInFrontOfSeparatorIsNotReportedOnEitherPart` (RH8203; all separators; other part with and without a comment) | none: decision 12, which no requirement covers | `VerifyRule` | fails, 6 rows |
| `IncludedInheritdocBehindSeparatorIsReportedOnItsOwnPart` (same axes) | none: the other side of decision 12 | `VerifyRule` | passes, 6 rows |
| `InheritdocOfFirstCommentInFrontOfSeparatorIsReportedOnItsOwnPart` (same axes) | none: a direct element of the first comment stays reported | `VerifyRule` | passes, 6 rows |

Every failure is a wrong number of RH diagnostics, with no compiler error and no `AD0001`. The first 10 tests miss reports on parts that have both comments; RH8203 reports both parts of the member whose parts both have a comment. A failing row stops at LF, so its CRLF half has not run yet; the passing rows ran under both. The auditor's finding says CRLF gives the same result.

RH8101-001, RH8105-001, RH8108-001, and the summary rules' requirements are not tagged: they cover leading trivia only as far as SHARED-DOC-011, SHARED-DOC-012, or SHARED-DOC-004 does, and those leave a separator open. SHARED-DOC-020 alone decides it. RH8203-001 does not cover it either.

## Not covered, and why
- **`<inheritdoc/>` written directly in a later documentation comment, in front of the separator (RH8203)**: outside the run by decision 13, which keeps the report of `main`. No test expects anything about it. Run today (`scripts/apply-fix.sh --diagnostics-only RH8203`, LF and CRLF): reported on both parts, not on the declaration in one part.
- **Change-doc examples**: `Run`, `Stop`, `Close`, and `Reset` of the separator section and the RH8203 section are the shapes of the tests above, with the same marks.
- **All separators for the direct elements, the second of two comments, and the ten summary rules by member kind**: `// Note` only. All of them reach the one `XmlDocumentationExpander.GetExpandedDocumentation(MemberDeclarationSyntax, ...)`, where the included content is tested with every separator.
- **Documentation mode `None`, files, order of the parts, generated code**: not reached by the separator; pinned by the tests of `04-test-implementer.md`.
- **Rewrite, formatter, and code-fix classes**: nothing is rewritten or fixed.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests"
scripts/test.sh --project architecture
```

Architecture, which the spec author asked for: 367 passed, with the spec text of 3fa98a9 in the tree.

## Follow-up candidates
_None._
