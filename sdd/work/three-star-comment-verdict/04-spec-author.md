Role: spec author
Commit: e0d535ec
Verdict: change doc written

Amendment for rows 7 and 8 of `Decisions taken`. Change doc: `sdd/changes/2026-12/three-star-comments-are-ordinary.md`, now `Status: Accepted`: every visible change it lists follows a maintainer answer or an unchanged requirement (SHARED-FIX-003).

## Changed requirements

- RH3201-009 — A comment that keeps a detached comment from documenting a declaration withholds the fix — added (row 7)
- RH3201-002 — An empty line inside a block of comments is not reported — two members added to the `/***` example (row 8); its sentence on what RH3201 uses SHARED-COMMENT-001 for now also names RH3201-009
- RH3201-005, RH3201-007 — clarified: where they name RH3201-006 as what withholds the fix, they now name RH3201-009 as well; no output of their own changes

The rule page stays: a withheld fix in a corner case.

## Examples for the tests

RH3201-009 (both blocks: withheld, and offered with its result) and RH3201-002 (`_c` and `_d` of the `/***` example), besides those named in `02-spec-author.md`. Worth a test although only prose states it: with three documentation comments and an empty comment in each gap, both withheld when both are reported (a blank line in front of the first).

## Examples checked

"Clone" is a scratch clone outside the repository with the changed text test and a prototype of the RH3201-009 guard. LF and CRLF gave the same result. All 7 fixtures compile (`scripts/compile-fixture.sh`).

- RH3201-009, withheld: `scripts/apply-fix.sh RH3201`, with and without `--diagnostics-only` — the clone reports the 5 marked spans and offers no fix. This branch reports 4 of them (not `_d`) and removes them.
- RH3201-009, offered: the same commands — the reports and the result match the example, in the clone and on this branch.
- RH3201-002, `/***` example: the clone reports nothing; this branch reports all four.
- Change doc, both RH3201 sections: *Before* matches this branch, *After* matches the clone.
- Beyond the examples, in the clone: no fix for three documentation comments with an empty comment in each gap, for `/** A */ /**/ /** B */` and `/** A *//**//** B */` on the declaration's line, and for an empty comment on two lines followed by `/* */`.
- The existing RH3201 tests against the clone: 238 passed.
- Not run: the RH3201-009 examples and the new RH3201-002 members in the mode `None`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for RH3201-009 only, until the test implementer adds its test.

## Output questions

_None._

## Internal choices

- RH3201-009 looks at every empty comment between the detached comment and the documentation at once, as RH3201-006 does for two tokens. With three documentation comments and a reported empty comment in each gap, the first one is withheld too, although removing it alone changes nothing. Alternative: judge only the gap directly in front of the documentation; more precise for that shape.
- RH3201-009 reads documentation by SHARED-COMMENT-001, so it holds in the mode `None` as well, where SHARED-FIX-003 would not demand it. No known host passes `None` to a code fix. Alternative: exempt that mode; it needs an extra condition.

## Follow-up candidates

_None._
