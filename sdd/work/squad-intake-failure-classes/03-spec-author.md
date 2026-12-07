Role: spec author
Commit: 5076f13 (statements derived from); amendment committed in 03d76da
Verdict: change doc written

The change doc `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` is amended to match `00-lead.md` *Decisions taken* rows 10–14 and the process files as they stand on the branch. `Status: Accepted` is kept, and the doc still names no run note or note slug. Nothing else in the doc changed. `scripts/test.sh --project architecture`: 282 passed, 0 failed.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2157

### Changed requirements
None — process change. The amendment touches these parts of the doc:
- *What*, intake bullet for a bug that does not show (row 10): the lead spawns the test implementer for the reproduction before any other role. `not reproduced` triggers *Not reproduced*. If the test reproduces the bug, the lane's other roles run.
- *What*, the two close-the-issue outcomes (row 11): each is now marked escalation 4. A new paragraph says escalation 4 now covers both questions.
- *What*, the same new paragraph (row 12): the lane picked before the claim in `squad/lead.md` section 1 is provisional. An intake result that changes it is handled as a widening, or as a split asked as escalation 8.
- *What*, implementer line (row 13): *Code owners* is now *Spec format*.
- *What*, follow-up cases (row 14): the criterion is stated once, in `squad/maintainer.md` *What reaches the maintainer*. `squad/lead.md` section 5 and the auditor's check point to it.
- *Decisions*, the bug decision (row 10): one sentence on why the test implementer runs first.
- *Decisions*, the close-as-question decision (row 11): one sentence on why both questions use escalation 4.
- *Decisions*, *The lead runs the intake input itself* (row 10): one sentence saying the bug reproduction is the exception, because it is the test implementer's work.

### Examples for the tests
None.

### Examples checked
None — the doc holds no C# example.

### Output questions
_None._

### Internal choices
- Rows 10 and 11 are also reflected in *Decisions*, not only in *What*, so that each departure from the issue's text keeps its reason. The alternative was to edit *What* only.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changed requirements
None. The four-matrices part of the doc already matches the implementer's `squad/failure-classes.md` edits (decision 8), so it is unchanged.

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

- Amendment commit: 03d76da. It changes one file, 10 lines added and 8 removed.
- Architecture tests pass (282/282), `SquadNoteReferenceTests` included.
- Output questions: _None._ Follow-up candidates: _None._
