Role: spec author
Commit: 820fa2bb9fd57d636ba50fae6946b33924031043
Verdict: spec written

Follow-up stage after batch 1 (`1a 2a 3a`). Worked from `00-lead.md` (Maintainer answers, decision row 3), `01-spec-author.md`, and `02-skeptic.md`.

## Changed requirements
- FMT-BREAK-055 — A constructor initializer wrapped behind its colon joins the colon's line — clarified: a new paragraph refers to SHARED-BLANK-008 for which line breaks count, in the wording of FMT-BREAK-037 (lead decision 3). A line break inside a multi-line comment's text is not one; `C(int a) : /* x⏎ y */ base(a)` keeps `base` behind the comment's closing line, the colon starting its own line by FMT-BREAK-010.

Change doc `sdd/changes/2026-12/header-wrap-joins.md`: `Status: Accepted`; `Decisions` gains *The maintainer's answers* — Q1 join behind the initializer colon, Q2 join behind `where` for every clause owner, Q3 sibling gaps (`operator`, `implicit operator`, `event`, `delegate`) unchanged in this run, the two gaps being the complete list.

## Examples for the tests
FMT-BREAK-055 (unchanged examples from 01, plus the inline multi-line-comment case of the new paragraph), FMT-BREAK-037 (as in 01).

## Examples checked
- FMT-BREAK-055 inline case `C(int a) : /* x⏎ y */ base(a)` (with a base class `B(int a)`): `scripts/format.sh` twice on a copy at 820fa2b — output moves the colon to its own line, keeps `/* x⏎ y */ base(a)` as written, second run unchanged. This is today's output and stays so under the requirement.

## Output questions
_None._

## Internal choices
- The SHARED-BLANK-008 paragraph of FMT-BREAK-055 names the multi-line-comment case with an inline example only, not a fenced before/after block; alternative: a full example block. The case keeps today's output.

## Follow-up candidates
_None new._ The sibling header gaps stay the lead's follow-up candidate (00-lead.md).

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, FMT-BREAK-055 has no `[Requirement]` test yet; the test implementer's stage closes it.
