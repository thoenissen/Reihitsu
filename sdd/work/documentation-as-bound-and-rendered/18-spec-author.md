Role: spec author
Commit: f2cdf82
Verdict: spec written

Repair round 1, finding 3 of `17-auditor.md`. The prompt carried the worklist's decision (state the shapes as not covered), which is the lead's in `00-lead.md`; it carried no hoped-for verdict. No output changes, so no test or code follows from this.

## Changed requirements
- SHARED-DOC-010 — A summary without text — clarified: the paragraph on what it does not cover names two more causes: an `<include>` that uses a namespace prefix declared only outside it, and a line-start `*` that the compiler keeps in an `<include>` it leaves in place
- The requirement that applies SHARED-DOC-010 to `<param>`, `<typeparam>`, and `<returns>` covers what SHARED-DOC-010 covers, so it needs no edit
- Change doc: two bullets under *What counts as text* claimed both shapes without a limit; each now names it. The list of neighbours for which nothing changes gains the class, not reported as before

## Examples for the tests
_None._

## Examples checked
- Nothing was run: this part of the round may not build. That both shapes are not reported, on the branch and on `main`, is the auditor's result in `17-auditor.md`.
- The architecture tests were not run either; they are due after this commit. No requirement ID, `Uses` row, or code owner changed.

## Output questions
_None._

## Internal choices
- The second cause is the `*` the compiler keeps, not the comment style `**` the auditor names. From memory of the compiler's source, not run, it also keeps a single `*` when the lines of the comment do not all start alike; the wording covers that as well. Alternative: name `**` only.
- No example in the requirement, since a shape that is not covered has no specified output. Alternative: a block that shows today's output.

## Follow-up candidates
_None._
