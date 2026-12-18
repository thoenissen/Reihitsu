Role: spec author
Commit: 25f11522
Verdict: change doc written

Follow-up pass: records the maintainer's batch-1 answers (`00-lead.md`, `Maintainer answers`: 1 A, 2 B) in `sdd/changes/2026-12/rh7101-fix-type-shapes.md`, and sets its `Status: Accepted`, as the lead asked (`sdd/README.md` gives the lead that step; the lead delegated it). No spec, rule page, or requirement ID changed.

Change doc edits:
- `Decisions`: an opening line with both answers. A decision for question 1 (A), which offers the fix whatever the members on lines of their own hold, states that it reverses the earlier answer A to question 8 of `sdd/changes/2026-11/binary-operator-comment-unsupported.md`, and links that doc. A decision for question 2 (B, escalation 10) not to declare the shared-line shape unsupported. The two existing decisions are kept unchanged.
- `Alternatives considered`: "Keep the type-wide refusal" is now marked as rejected by the maintainer (question 1, B). A new entry records the rejected declaration (escalation 10; question 2, A) and the special cases it would have deleted.
- The earlier change doc `binary-operator-comment-unsupported.md` is not edited. Its question-8 answer is a record of that run, and the lead's instruction said to change nothing else.

Skeptic points for the spec author (`02-skeptic.md`): none needs a spec edit.
- Internal choice "location of a refused shape in the reduced input": the skeptic recommends option 1, which keeps FMT-UNSUP-007's caller-tree location clause and tests it. That is what the spec already states, so nothing changes. The test implementer still has to cover it (skeptic item 7).
- Issue goals, stale IDs: already noted in `01-spec-author.md`. Nothing visible changes.

`scripts/test.sh --project architecture`: 301 passed, 1 failed. The failing test is `EveryRequirementOfAnEnforcedSpecIsCovered`. RH7101-008 and FMT-PIPE-039 have no `[Requirement]` test yet. This failure dates from commit 0b646f2a, and the test implementer's stage clears it.

## Changed requirements
_None._

## Examples for the tests
Unchanged from `01-spec-author.md`.

## Examples checked
_None in this pass: no example changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._

Memory: I used none and wrote none.
