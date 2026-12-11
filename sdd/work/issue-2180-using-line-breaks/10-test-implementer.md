Role: test implementer
Commit: 489687534cee4be028bf0763c4a5722c550e7cd9
Verdict: tests written

Repair round 1, finding #1 of `09-auditor.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. I re-derived the change from the requirements instead of copying the auditor's suggestion.

The guarantee the test lacked comes from FMT-PIPE-002, which says comment text survives, not deleted and not changed. FMT-DOC-012 adds that the text of a `/** */` comment is never rewritten. So the test now asserts, under LF and CRLF:

- `/** c */` occurs in the output exactly once, with its text unchanged;
- it stands behind `using System;` and in front of `[assembly: CLSCompliant(true)]`;
- only whitespace stands between the comment and the list. The comment is leading trivia of the list's `[`, so no token can come between them.

The line the comment ends up on, and any blank lines around it, are still not asserted, because no requirement decides them. The whitespace-only check allows both "on the list's line" and "on a line above". It still rejects a dropped comment, a duplicated comment, and a comment moved behind the list or in front of the directive.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/HeaderElementLineStartTests.cs` `DelimitedDocumentationCommentInFrontOfAttributeListLeavesTheDirectivesLine` (strengthened; tag `FMT-PIPE-002` added next to `FMT-BREAK-064`) | FMT-BREAK-064, FMT-PIPE-002; FC-017, FC-040 | custom: `FormatWithPipeline` under LF and CRLF, then `AssertSecondPassIsStable` | passes |

I checked that the new assertions can fail, using two temporary mutations of the test that I then reverted:
- expecting the comment text `/** d */` fails with "lost the documentation comment or changed its text";
- putting a non-whitespace character into the span between the comment and the list fails with "Only whitespace may stand between…".

## Not covered, and why
- **Comment cells on the `;` gap of the file-scoped-namespace head** (the auditor's hint, not a finding). That gap goes through the same `FollowsHeaderSemicolon` arm and `NormalizeGapBeforeToken` path as the tested using and extern-alias gaps, so I added no test. The arms differ only in which parent kind is matched, and that matching is already covered by `UsingBehindFileScopedNamespaceHeadStartsItsOwnLine`.
- Everything else is unchanged from `03-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.HeaderElementLineStartTests"
scripts/test.sh --project architecture
```

Results on this head:
- `HeaderElementLineStartTests`: 31 passed.
- Architecture: 281 passed and 1 failed. The failure is `UsesListsExactlyTheReferencedRequirements`: `formatter/line-breaks.md: FMT-USING-007 is in Uses but not referenced outside the non-goals`. It comes from the spec author's uncommitted edit to `line-breaks.md` in this tree (finding #2), not from this test change. The spec author's repair has to settle the `Uses` row.

## Follow-up candidates
_None._
