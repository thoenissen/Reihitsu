Role: test implementer
Commit: 25adfe1 (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

One section, since thoenissen/Reihitsu#962, #1533, and #2111 share the code. Finding 12 of `48-auditor.md` only (decision 35). No red test on the head: the behavior exists, and the tests pin it.

## Tests

Both are in `UsingDirectiveAdjacentDocumentationCommentTests`. In each, a `<summary>` starts in the first `///` comment and ends in the second.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment`: the first comment below a blank line | FMT-USING-006, FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004; FC-003, FC-017 | `AssertRuleResult` | green |
| `HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment`, 2 rows: the first comment below `// c` and below `#pragma warning disable CS1` | FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004; FC-003, FC-017 | `AssertRuleResult` | green |

`AssertRuleResult` checks the exact output, the second run, the tree of every phase against its text, and each phase alone on the output, under LF and CRLF. The expected values follow from FMT-USING-010 (one comment), FMT-USING-002 (groups), and FMT-DOC-008 (the shape of a summary).

## Proof that they detect the defect

In a copy of the tree outside the repository, `.All(SyntaxTriviaUtilities.EndsLine)` in `JoinDocumentationComments` became `.Any() == false`, so two comments are joined only when nothing stands in front of the first. There the class has 3 failures, exactly the three new cases; the 26 older cases pass.

## Not covered, and why

- The other side of the condition, a first comment behind another comment on its line: pinned by `CommentBelowOneBehindADelimitedCommentStaysOnItsOwnInEveryPhase` and its neighbors.
- Nothing in front of the first comment: pinned by `HeaderAndLeadWithACommonElementBecomeOneComment`.

## Commands

`scripts/format.sh` changes nothing. Release build: no warning, no error.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirectiveAdjacentDocumentationCommentTests"`: 29 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

The run in the changed copy is in `timing.log` too, as a failed formatter run of this role.

## Follow-up candidates

_None._
