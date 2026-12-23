Role: test implementer
Commit: 1742d8cb9d3d3721e7ff2644a7109b4cb3905edd (production code as in `13-test-implementer.md`); the tests are in the commit that adds this file
Verdict: tests written

Repair round 1, batch 2 answer. 5 methods with 19 rows added to `tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs`: 7 rows fail and 12 pass. With the 19 failing rows of `13-test-implementer.md`, 26 rows of the focused run fail.

Expected values follow the answer: every part gets the verdict of a declaration in one part with the same comments. Every test holds the comments on a declaration in one part, on a defining part, and on an implementing part; the other part has a summary or no comment.

**Existing tests:** none holds a value the answer changes. A search of the fixtures of both files that name RH8203 found one with more than one `<inheritdoc>` on a declaration, `VerifyInheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt`, which already expects the answer; none has malformed XML. The tests of `13-test-implementer.md` that were provisional there stay as they are.

## Tests
Names without the leading `Verify`; helper `VerifyRule`, rule RH8203. "plain" is `<inheritdoc/>`, "cref" is `<inheritdoc cref="C"/>`, "," separates two documentation comments by a blank line, "+" joins two elements in one comment.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FirstOfSeveralInheritdocInFirstCommentIsReportedOnEitherPart`, on the element | none: batch 2 answer | `VerifyRule` | fails: plain, cref; plain, cref, plain. Passes: plain, plain; plain, plain, cref; plain + cref |
| `FirstOfSeveralInheritdocInLaterCommentIsReportedOnEitherPart`, on the name | none: FC-003 | `VerifyRule` | passes: remarks, plain, cref; remarks, plain, plain; remarks, plain + cref |
| `InheritdocBehindOneWithCrefIsNotReportedOnEitherPart` | none: FC-003 | `VerifyRule` | passes: cref, plain; cref, plain, cref; remarks, cref, plain; cref + plain |
| `InheritdocOfLaterCommentNextToMalformedXmlIsNotReportedOnEitherPart` | none: batch 2 answer | `VerifyRule` | fails, 4 rows: malformed XML in front of the plain element (unclosed tag; bare `&`), in its own comment, and behind it |
| `InheritdocOfFirstCommentNextToMalformedXmlIsReportedOnEitherPart`, on the element | none: batch 2 answer; FC-003 | `VerifyRule` | fails: plain, unclosed tag, cref. Passes: plain, unclosed tag; plain + unclosed tag, summary |

In each failing row the declaration in one part already has the expected result, and only the 4 parts differ: 1 diagnostic instead of 5, or 4 instead of 0. No compiler error, no `AD0001`. A failing row stops at LF; the passing rows ran under LF and CRLF.

No test is tagged: RH8203-001 covers neither more than one `<inheritdoc>` nor malformed XML.

The row "plain, unclosed tag, cref" adds a report on a part. The change doc shows the two halves of it, not the combination.

## Not covered, and why
- **More than one `<inheritdoc>` with a separator** (`Stop` in the last RH8203 section of the change doc): pinned by the existing test named above.
- **Properties, indexers, and events**: `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.OnDeclaration` reads every member kind in one path; the kinds are pinned with a later comment.
- **Malformed XML next to an `<include>`**: not run; `GetInheritdocOfPart` already drops the later element when the expansion fails, as on a declaration in one part.
- **Rewrite, formatter, and code-fix classes**: RH8203 has no code fix.

## Commands
```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~PartialMemberDocumentationTests|FullyQualifiedName~RH8203"
scripts/test.sh --project architecture --configuration Debug
```

Focused run: 285 tests, 26 failed, 259 passed. Architecture: 367 passed.

The default Release configuration does not build on this head: `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs(251,26)` is reported as error RH7110 (order by accessibility). Both runs above are therefore in Debug.

## Follow-up candidates
_None._
