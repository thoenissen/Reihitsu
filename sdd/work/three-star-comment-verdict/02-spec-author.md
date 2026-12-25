Role: spec author
Commit: c2c95343
Verdict: change doc written

Change doc: `sdd/changes/2026-12/three-star-comments-are-ordinary.md`, `Status: Draft`, with the four answers under `Decisions`.

## Changed requirements

- SHARED-COMMENT-001 — Only ordinary comments are checked, every kind alike — changed: a `/** */` comment is what the compiler reads as one while it parses documentation comments, in every mode
- RH5034-001 — A comment after the documentation comment of a declaration is reported — changed output
- RH3201-001 — An empty comment is reported — new example; output changed through RH3201-002
- RH3201-002 — An empty line inside a block of comments is not reported — changed output
- RH7501-004 — The fix moves the `break` behind the block — changed: `/***` does not withhold the fix
- SHARED-EMPTY-008 — No fix for a documentation comment between the closing brace and the semicolon — changed: `/***` does not withhold the fix
- SHARED-EMPTY-012 — No fix for a documentation comment behind the semicolon — changed: `/***` does not withhold the fix
- RH5104-009, SHARED-TOUCH-001 — clarified: they refer to SHARED-COMMENT-001 instead of stating an exception from it; no output changes

No ID is new. No formatter output changes, and no rule page changes (corner cases only).

## Examples for the tests

SHARED-COMMENT-001, RH5034-001, RH3201-001, RH3201-002, RH7501-004, SHARED-EMPTY-008, SHARED-EMPTY-012 — each example that holds a `/***` comment, in the modes `Parse` and `None`.

One existing test pins the old output: `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` (RH7501, 4 rows). In the scratch build below it was the only failure among the tests of RH3201, RH5033, RH5034, RH5047, RH5048, RH5104, RH5412 to RH5416, RH5418, RH6025, and RH7501 (1221 passed, 4 failed). No other test was run against that build.

## Examples checked

"After" was observed, not derived: a clone outside the repository in which `IsMultiLineDocumentationText` also refuses `/***`. "Before" is this branch. Both ran under LF and CRLF with the same result. The inputs compile (`scripts/compile-fixture.sh`: 12 fixtures, 0 with errors).

- SHARED-COMMENT-001, RH5034-001: `apply-fix.sh --diagnostics-only RH5034` — the clone's reports match the marked spans; also run in `None`, `Parse`, and `Diagnose` with a throwaway analyzer driver, with the same result.
- RH3201-001, RH3201-002: `apply-fix.sh RH3201`, with and without `--diagnostics-only` — the clone's reports match, and match in all three modes.
- RH7501-004: `apply-fix.sh RH7501` — the clone's fix result matches the second block. In mode `None`, the pinned test above shows that the clone offers a fix for the comment above the `break` and behind it; the written result in `None`, and `case 3` in `None`, were not run.
- SHARED-EMPTY-008, SHARED-EMPTY-012: `apply-fix.sh RH5412` — the clone's fix result matches. Not run in `None`, and not run for RH5413 to RH5416 and RH5418, which share the fix's base class.
- The change doc's inputs: *Before* on this branch and *After* in the clone match.
- The definition: the parser read `/**/`, `/***/`, `/****/`, `/*** x ***/`, and a `/***` comment on two lines as ordinary comments, and `/** x */`, `/**x*/`, and a `/**` comment on two lines as documentation comments.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._ Three visible changes in the change doc were not shown in the questions. I read each as decided by the answers; the lead confirms and records them:

- RH5034: an ordinary comment between documentation and a `/***` comment is newly reported (`N` in the example). It follows 1A: it separates the declaration from its documentation.
- RH3201: an empty comment behind a `/***` comment is no longer reported (`_b` in the change doc). It follows 2A: a paragraph break between two remarks.
- RH3201: an empty comment behind a `///` comment is newly reported, and removed by the fix, when a `/***` comment stands further down (`_d` in the change doc). This one goes in the opposite direction to 2A. It follows from 1A, by which that `///` comment documents the declaration, and from the condition of RH3201-002, which this change leaves as it is; `/* */` in the place of `/***` gives the same report today.

## Internal choices

- RH5104-009 and SHARED-TOUCH-001 keep their statement about `/***` and refer to SHARED-COMMENT-001 for the definition. Alternative: retire RH5104-009 and drop the bullet; their tests would then need other tags.
- SHARED-COMMENT-001 names the text that gives the compiler's verdict (`/**` with neither `*` nor `/` behind it), because analyzers run in mode `None`. Alternative: state only the compiler's verdict.

## Follow-up candidates

_None._ For the implementer, not a follow-up: `CommentTouchUtilities.IsReadAsDocumentation` holds a private exception for `/***` that the changed definition makes unnecessary.
