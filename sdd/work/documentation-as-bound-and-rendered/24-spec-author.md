Role: spec author
Commit: 1f5b260
Verdict: change doc written

Repair round 1, rows 17 and 18 of *Decisions taken*. The prompt carried the lead's decision to record a correction; it carried no hoped-for verdict.

## Changed requirements
_None._ SHARED-DIAG-001 and SHARED-DOC-026 already demand the output, and the requirements of RH8030, RH8031, RH8104, RH8106, and RH8111 state nothing else, so no spec was amended.

Change doc: a bullet under *What*, entry 7 under *Visible output changes*, a decision, a rejected alternative, and SHARED-DIAG-001 in the header row as not changed.

## Examples for the tests
Entry 7 of the change doc, for SHARED-DIAG-001.

## Examples checked
- Entry 7: not run and not compiled, because this part of the round may not build. *Before* and *After* are taken from the tables in `22-implementer.md` (members, nested types, extension declarations) and `21-test-implementer.md` (the part itself). The exact declarations of the entry were not in those probes, so its test has to compile them.
- The architecture tests were not run; they are due after this commit. No requirement ID was added to or removed from a spec, and no `Uses` row or code owner changed.

## Output questions
_None._

## Internal choices
- The worklist names written elements only. `22-implementer.md` shows one more difference from `main`: on an extension declaration in a marked part, a top-level `<include>` that brings in an empty summary is reported by RH8031 on `main` and no longer afterwards. Entry 7 lists it. That the `main` report stands on the `extension` keyword is taken from entry 3, not from the implementer's table. Alternative: written elements only, which would leave a visible change out.
- The change doc limits the correction to elements without text and makes no statement about other reports in a marked part, which are the candidate already in `00-lead.md`.

## Follow-up candidates
_None._
