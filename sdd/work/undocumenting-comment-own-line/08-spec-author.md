Role: spec author
Commit: 08b292f, with the open merge of a10fb12
Verdict: spec written

The document conflicts are resolved, keeping what both sides decided. The prompt carried no suspected cause and no hoped-for verdict. Nothing is committed; `src/` and `tests/` are untouched.

## Changed requirements

- RH3201-002 — conflict (clarified): a comment that documents a declaration is not an empty comment; an empty `///` or `/** */` that documents nothing is one. Main's sentence that no `///` or `/** */` comment is ever empty is gone. The examples of both sides stay.
- RH3201-009 — came from main (changed): it now also covers an empty `///` or `/** */` comment that documents nothing, in both parts:
  - between the older comment and the documentation, as an empty comment of its own and as a later line of the older `///` comment: no fix;
  - as the older comment itself: its own fix is offered, and the fix for the empty comment that detaches it is withheld until it is gone.
- RH3201-001 — `/***/` has the text `*` and is not reported (clarified).
- RH8302 — conflict in `Uses` only. RH8302-001 and RH8302-002 are this change's, RH8302-004 is main's; its new examples hold only comments that document a declaration.
- SHARED-BLANK-011 — conflict (clarified): names the RH8302 fix and, as on this branch, only FMT-BLANK-007 for the formatter. RH8302 reports the line only where the `///` comment documents a declaration.
- `comment-placement.md` — conflict in the header only: `CommentLineUtilities` stays a code owner, `Uses` holds FMT-BREAK-103 next to FMT-DOC-003 and FMT-DOC-014.

Change doc `comment-that-documents-nothing.md`, still `Accepted`: RH3201-009 in the header, the dependency on `three-star-comments-are-ordinary.md`, a case in entry 5, and two paragraphs under *Decisions*.

Merged without a conflict and checked, no edit needed: RH5022, RH5034, RH5104, RH7501, `line-breaks-statements.md`, `comment-spacing.md`, `empty-type-declarations.md`, and every document this branch changed. Main added FMT-BREAK-103 and RH3201-009, this branch SHARED-COMMENT-013: no ID clash, and the ledger is sorted.

## Examples for the tests

For the test implementer:

- RH3201-009: the three new examples (nothing offered; the two-step case with `///` above `//`; `_e` in the offered case). Main's `RH3201DetachedDocumentationCommentTests` has no case with an empty `///` or `/** */` that documents nothing. The two forms and both line endings need one each.
- In the first new example the blank lines matter: without them, the empty comments are a paragraph break (RH3201-002) and are not reported.
- RH3201-001: `/***/` is not reported.
- `RH3201EmptyLineBetweenCommentsTests`: both sides of the conflict hold valid tests. No expectation of either side contradicts the resolved spec.
- Decisions 14 and 15 of `00-lead.md` are still open.

For the implementer:

- RH3201-009 is decided per comment, and each `///` line is one. In a parsed tree several lines share one trivia, so the trivia's start is not the reported comment's start.
- RH3201-009 is the same in every documentation mode (SHARED-COMMENT-001). In `None`, an older comment written behind code (`int _x; /// First.`) is trailing trivia of the token in front. No caller known to pass `None` runs a code fix (`sdd/policy.md`, *Supported inputs*).
- SHARED-COMMENT-001 is main's text: `/***` is an ordinary comment for every caller, so one definition is enough.
- RH8302-004 applies only to runs RH8302-001 still reports.

## Examples checked

Run in copies outside the repository: `main` at a10fb12, and the merged tree with the conflicts in `src/` and `tests/` resolved provisionally. That resolution is mine and is not handed on; the results below therefore depend on it.

- RH3201, all 37 blocks, and RH8302, all 13: every marked and unmarked position matches `scripts/apply-fix.sh --diagnostics-only` under LF and CRLF, and every fixed block matches `scripts/apply-fix.sh`. All compile, except the unterminated comment of RH3201-003, which is meant not to (CS1035). The two-step example of RH3201-009 gives its middle block after one iteration and its last block at the end.
- Change doc, new case in entry 5: on `main` one report, after the merge two, no fix in either.
- RH5034 and RH7501, all blocks: diagnostics and fixed blocks match.
- FMT-BREAK-103 and the other blocks of `line-breaks-statements.md`, and `blank-lines.md`, `documentation-comments.md`, and SHARED-BLANK-011: `scripts/format.sh` gives the shown output and is stable in a second run. Three adjacent block pairs that are not before and after differ, as expected.
- The markers in the specs of RH5020, RH8301, RH8303, RH8304, RH8305, RH8307, RH8308, RH3102, and RH7004 match, except one RH7004-007 fixture that does not parse as written; the merge did not change it.
- Not run: the documentation mode `None` through the scripts, which cannot set it, and the examples of `empty-type-declarations.md`, which only main changed.
- `scripts/test.sh` in the merged copy: architecture 368 passed; core 1162 passed; formatter 14436 passed, 1 failed; analyzer, filtered to RH3201, RH5020, RH5034, RH7501, RH8302, RH8303, and the blank-line tests, 2039 passed, 1 failed. The two failures are the tests of decisions 14 and 15.

## Deferred register

Entries main changed or deleted, against this change's documents:

- `rh3201-fix-joins-detached-doc-comment.md` (changed): RH3201-009 decides it now. `05-test-implementer.md` and `07-implementer.md` still say that no spec does. The entry stays true.
- `rh5403-doc-comment-between-header-and-brace.md` (changed): its sighting of 2026-12-25, a blank line above `/** a */ {` on its own line below an `if`, `while`, or `switch` header, no longer occurs with this change (FMT-BLANK-018; change doc, entry 2). Run: `main` inserts the line, the merged copy does not, for all three headers. The entry's own input, `if (a > 0) /** c */ { a++; }`, gives no blank line on `main` either, so its *Output today* is out of date.
- `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` (deleted): settled by SHARED-COMMENT-001. The remark on the first in `07-implementer.md` no longer holds.
- `doc-comment-between-case-label-and-section-block.md` (deleted): settled by FMT-BREAK-103, which agrees with FMT-DOC-014.
- `rh8302-one-line-doc-comment-behind-block-comment.md` (new): RH8302-001 still requires the report, and the merged copy still gives none. Not affected.
- `line-start-token-behind-multi-line-comment-tail.md` (changed), `block-behind-empty-statement-on-its-line.md` and `block-open-brace-two-owners.md` (new): no statement of this change is affected.

`doc-comment-between-property-name-and-accessors.md`, which main did not change, is out of date too: `public int P3 /** d3 */ { get { return _r; } }` gets no blank lines, on `main` and in the merged copy.

## Output questions

_None._ RH3201-009 withholds a fix for a rare class, which puts no output in question (`sdd/policy.md`, *Code-fix coverage*); that the empty comment is reported is batch 1, answer 5.

## Internal choices

- **RH3201-009, an empty `///` or `/** */` between the two comments: withheld**, as main's sentence reads for every empty comment. Alternative: offer it, since removing it alone changes no documentation; that needs an exception in the requirement.
- **RH3201-009, an empty comment as the older one: the fix behind it is withheld** until it is gone. Alternative: offer both at once. Then removing the separator first would leave an empty `///` as documentation that RH3201 does not report. Consequence: Fix All needs a second run, which SHARED-FIX-002 allows. Name the class in the PR's `Review notes`.

## Follow-up candidates

None new.
