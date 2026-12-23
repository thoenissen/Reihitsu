Role: test implementer
Commit: 9779c94e6b02b071effb41ed46e4da4231921c06 (production code of 556d9801); the tests are in the commit that adds this file
Verdict: tests written

Repair round 1, decision 14: 5 methods with 45 rows added to `tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs`. 19 new rows fail and 26 pass; the 171 rows that were there pass. No existing test changed.

The expected values follow decision 14. `00-lead.md` calls it provisional since f651c113: with answer B, the two failing tests below have to be turned to `main`'s output, and the three passing ones stay.

Every test holds the same comments on a declaration in one part, on a defining part, and on an implementing part. In the first four tests, the other part also occurs without a comment; in the last, it always has one. "All separators" are the six of `10-test-implementer.md`. "Include" means: no `<include>`, one in the first comment, one in the last comment; it brings in a summary.

## Tests
Names without the leading `Verify`; helper `VerifyRule`, rule RH8203.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InheritdocOfLaterCommentInFrontOfSeparatorIsNotReportedOnEitherPart` (all separators; include) | none: decision 14, which no requirement covers | `VerifyRule` | fails, 18 rows |
| `InheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt` (`// Note`): `<inheritdoc cref="C"/>` in front and `<inheritdoc/>` behind is reported, the reverse is not | none: decision 14 | `VerifyRule` | fails, 1 row |
| `InheritdocBehindSeparatorIsReportedOnItsOwnPart` (all separators; include) | none: FC-003, the other side of decision 14 | `VerifyRule` | passes, 18 rows |
| `InheritdocOfLaterCommentNextToIncludeIsReportedOnItsOwnPart` (no separator; an `<include>` in the first and in the last comment) | RH8203-001, RH8203-002 | `VerifyRule` | passes, 2 rows |
| `InheritdocOfLastCommentInFrontOfSeparatorIsReportedOnItsOwnPart` (all separators, behind the last comment) | RH8203-001, RH8203-002, SHARED-DOC-004 | `VerifyRule` | passes, 6 rows |

The 18 rows fail with 4 diagnostics where 0 are expected: the 4 parts, never the declaration in one part. The other row fails because the first part is not reported; the declaration in one part is reported as expected. No compiler error, no `AD0001`. A failing row stops at LF; the passing rows ran under LF and CRLF.

## Observed, for the lead
`scripts/apply-fix.sh --diagnostics-only RH8203` on today's code, LF and CRLF alike, both parts with the same comment:

| Comment | One part | Either part |
|---|---|---|
| later `<inheritdoc cref="C"/>`, separator, `<inheritdoc/>` | reported | not reported |
| later `<inheritdoc/>`, separator, `<inheritdoc cref="C"/>` | not reported | reported |
| `<summary>a & b</summary>` (malformed), blank line, `<inheritdoc/>`, no separator | not reported | reported |

With "the verdict of a declaration in one part", the first row adds a report that today's code does not make (`main` was not run), and the third changes an output without any separator.

## Not covered, and why
- **Direct `<inheritdoc/>` in a later comment, no separator, no `<include>`**: pinned by `VerifyInheritdocInLaterCommentOfPartial{Method,Property,Indexer,Event}PartIsJudgedPartByPart` and `VerifyDiagnosticIsOnNameOfDeclarationsDocumentedByLaterComment` in the RH8203 test class; with `cref` by `VerifyInheritdocWithCrefInLaterCommentOfPartialMethodPartIsNotReported`.
- **`<inheritdoc/>` in the first comment, and one from an `<include>` in front of or behind a separator**: pinned by the RH8203 tests of `10-test-implementer.md`.
- **Malformed XML, and more than one `<inheritdoc>` without a separator**: outside this worklist, and part of the open output question.
- **Properties, indexers, and events with a separator**: `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.OnDeclaration` reads every member kind in one path (`PartialMemberUtilities.TryGetParts`, `XmlDocumentationExpander.GetExpandedDocumentation`); the member kinds are pinned without a separator.
- **Rewrite, formatter, and code-fix classes**: RH8203 has no code fix.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests"
scripts/test.sh --project architecture
```

Both ran in Debug. Architecture: 367 passed, with the tests in the tree.

## Follow-up candidates
_None._
