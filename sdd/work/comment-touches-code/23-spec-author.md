Role: spec author
Commit: ed3e543
Verdict: change doc written

Documentation repair for finding 1 of `22-spec-checker.md`, as row 16 of `00-lead.md` decides. In `sdd/changes/2026-12/comment-touches-code.md`:

- the section on the RH5111 fix is removed from *Visible output changes*; its full input and output stay in the examples of RH5111-006;
- *What* names it, in a paragraph of its own, as a bug fix without a change of intended behavior;
- the entry "In front of the code a fix changes, the spacing stays as written during the layout too" under *Decisions* says that, for the RH5111 fix, this is that bug fix.

*Affected requirements* stays as it is: RH5111-006 is listed because the run clarifies it. The RH5111 row under "Code fixes that format code" stays: it shows the comment's space, not this fix.

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None: no example is added or changed._

## Output questions
_None._

## Internal choices
- The bug fix stands under *What*, not under a heading of its own, because the template has no section for one.

## Follow-up candidates
_None._
