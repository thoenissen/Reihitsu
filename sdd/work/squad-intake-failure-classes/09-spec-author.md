Role: spec author
Commit: 44ddb8e (statements derived from, with `git diff 41221ca 44ddb8e`); amendment committed in c025518
Verdict: change doc written

Repair round 2. Worklist: auditor finding #6, and amending the change doc `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` to match the process files after 44ddb8e (`00-lead.md` decisions 18–24; the closing list of `08-implementer.md`). Nothing else changed. `Status: Accepted` is kept. The doc names no run note or run-note slug; a grep for the issues' note slugs and `squad/notes/2` in the doc found nothing. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2157

### Changed requirements
None — process change. The amendment changes these parts of the doc:
- *What*, intake bullet (decision 19): the check runs only where a repository script runs the input or the issue is about text. `format.sh` now covers formatter output and CLI behavior, and `apply-fix.sh` covers a diagnostic of a rule that has a code fix. Where no script runs the input, there is no intake check, `00-lead.md` records that, and the skeptic keeps the premise check. "Requested behavior" now reads "requested behavior of the code". New outcome: a specs, documentation, or tooling goal that already holds on `main` is a close question (escalation 4).
- *What*, bug outcome (decision 20): the intake pass writes only the reproduction, needs no handover, and writes no matrix. After a reproduction, the lane runs in its order, and the test implementer runs again after the skeptic for the matrix. `test-implementer.md` *Inputs* states both passes.
- *What*, new paragraph (lead note 1, decision 23): an answer to close drops the issue from the run. A single-issue run closes its draft PR, the branch stays, and `squad/github.md` gains the close call.
- *What*, escalation 4 paragraph (**finding #6**): it now names both existing cases, a bug that does not reproduce and a report with no testable scenario, and the three intake close questions.
- *What*, follow-up cases: the PR lists answered-pattern cases in the *Before*/*After* form of `Output questions`. A new paragraph (decision 21) says `squad/maintainer.md` states once when an output question is resolved. Spec-checker check 6 and auditor check 10 point to that statement, so both count an answered-pattern case as resolved. The sentence that credited only the auditor's check was replaced.
- *What*, implementer line: it adds the spec index row, *Keeping specs true*, and the architecture test run.
- *Decisions*: two new sections. *The intake check runs only where a script runs the input* gives the reason for decision 19: `apply-fix.sh` fails for a rule without a code fix (`CodeFixTargetResolver`, "no code fix provider declares '<ID>' as fixable"), and there is no new script. *When an output question is resolved is stated once* gives the reason for decision 21 and auditor finding #3.

### Examples for the tests
None.

### Examples checked
None — the doc holds no C# example.

### Output questions
_None._

### Internal choices
- The close-and-drop handling (lead note 1) goes under the intake bullet in *What* and gets no *Decisions* section. It follows from "the lead never closes an issue" and needs no rejected alternative. The alternative was a *Decisions* section of its own.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changed requirements
None — process change. In *What*, the four matrix bullets now match `squad/failure-classes.md`:
- FC-045: own type × converted type. "None" is an own type. Every differing cell that a compiling input reaches is covered, plus one boundary cell.
- FC-046: the trigger is a change to a walk, recursion, pair comparison, or per-node recursive API call. The axis is parentheses, brackets, and braces. The deep end stays below CS8078. The bound is no faster than the replaced code and never quadratic.
- Anchor token: the cell rule now holds in both directions, keeping the token's column, subject to P11.
- Ordering directive: the trigger and axes are `Fix`, `Directive`, `Place`, `Token`, and `Partner`. The cell rule is derived from SHARED-ORDER-003, -004, -005, -006, -008, and -011, with the member/accessor contrast.

The origin *audits* now also names the audits of squad runs (decision 22).

### Examples for the tests
None.

### Examples checked
None.

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## Whole run

- Amendment commit: c025518 (one file). Handover commit: this file.
- Decision 24 needs no doc change, because the doc does not restate the general cell rule or the FC-045 examples beyond those the catalog gives.
- Output questions: _None._ Follow-up candidates: _None._

## Follow-up

This follow-up fixes the low finding in `10-spec-checker.md` (head 926604b), committed in bbdefc4. I added one passage to the four-matrices bullet in *What*. It covers the catalog row edits in `squad/failure-classes.md`:
- The FC-045 row now covers every implicit conversion, the `null` literal included.
- The FC-046 row now has the bound "quadratically or worse, or faster than the code it replaces".

Nothing else changed. `Status: Accepted` is kept, and the doc names no run note. `scripts/test.sh --project architecture`: 282 passed, 0 failed.
