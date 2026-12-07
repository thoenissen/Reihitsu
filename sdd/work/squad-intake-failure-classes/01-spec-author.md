Role: spec author
Commit: a415e5b (statements derived from); change doc committed in 34b3215
Verdict: change doc written

One process change doc covers both issues: `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md`, with `Status: Draft` and `Affected requirements: none — process change`. Why one doc: `sdd/README.md` lets one change doc cover the issues of a run that share a cause. Both issues come from the same run-note evaluation of 2026-11-27 to 2026-12-07, change only squad process files, and answer the same cost: a pass or an audit spent on something a cheaper, earlier check would have found. The doc names no run note or note slug. Its reasons are stated in their own terms. `scripts/test.sh --project architecture` passes (282 tests, including `SquadNoteReferenceTests`).

The prompt carried no intended fix or verdict.

## thoenissen/Reihitsu#2157

### Changed requirements
None — process change.

### Examples for the tests
None — no tests run in this lane.

### Examples checked
None — the doc holds no C# example.

### Output questions
_None._

### Internal choices
These are departures from the issue's text or additions to it. The doc is written on each recommendation below. The lead decides each one.

1. **The intake outcome "tests-only run whose PR closes the issue" does not make sense for a bug report as written.**
   - Conflict: it contradicts `sdd/policy.md` (*Issue intake*, last bullet) and `squad/lead.md` (*Not reproduced*). Under both, a bug that does not reproduce gets a `Refs` link, and the maintainer decides how to proceed (escalation 4).
   - Recommendation, written into the doc: a reported bug that does not show on `main` keeps the existing *Not reproduced* handling, moved forward to intake. The tests-only outcome that closes the issue applies only to a requested behavior that already holds.
   - Alternative: the issue's text, which would also change `sdd/policy.md`. That policy is the maintainer's, and this run should not change it.
2. **The issue names "a change doc had already answered" as a cause but gives it no outcome.** Recommendation, written into the doc: ask the maintainer whether to close the issue, naming the change doc, as for a behavior that existing tests pin. Alternative: drop the goal as an `agent-filed` proposal. That fits only `agent-filed` issues.
3. **The issue names a lane mismatch with "Done when" as a cause.** `squad/lead.md` section 3 already covers it: an issue whose "Done when" allows a characterization test is claimed as tests. The doc gives this cause no new outcome.
4. **The intake check needs a definition for issues that have no input to run.** These are spec, documentation, and tooling issues. Recommendation: check the goal against those files on `main`. Alternative: exempt such issues, but some of the nine runs behind the change were spec-clarification issues.
5. **"Follows a pattern" needs a criterion.** Recommendation: the answer's stated reason gives exactly one output for the case. A case that the reason leaves open between two readings, a case no answered pattern covers, and an answer whose rule is still unconfirmed all remain output questions. The "neighbours in the same batch" rule of `squad/lead.md` section 5 stays. Alternative: resemblance between the cases. Rejected, because it lets the lead extend an answer the maintainer meant as complete.
6. **Where a case decided by a pattern is recorded.**
   - The issue says only "the pull request lists it". That conflicts with two rules:
     - `sdd/README.md` (*Open questions*): an answer is never recorded only in a pull-request description.
     - `squad/roles/auditor.md` check 10 (*Visible output is decided*): an expected value must be covered by a maintainer answer in the change doc's `Decisions` or `00-lead.md` `Maintainer answers`. Otherwise it is a high finding.
   - Recommendation, written into the doc: record the case where its answer is recorded (the change doc's `Decisions` section or the spec), add a *Decisions taken* row that names the answer, and have auditor check 10 count the case as covered.
   - **This needs `squad/roles/auditor.md` edited too. The issue's "Files or areas" does not list it**, and neither does `sdd/README.md` unless the implementer finds it needs a sentence. Both are tooling paths.
7. **These further process lines conflict with item 2 and need adjusting together:**
   - `squad/lead.md` section 5, "A case the answer does not name is a new question, not a reading."
   - `squad/lead.md` *Never*, "decide an output question yourself", which needs the exception.
   - `squad/maintainer.md` *What reaches the maintainer*: "in question … no maintainer answer covers it". A pattern-decided case counts as covered.
   - `sdd/asking-the-maintainer.md` *A new rule is confirmed*, which stays. Its last sentence ("the lead decides every other question and records it in the pull request") is already inaccurate: decisions go to `00-lead.md` and the note, and the PR carries only what a reviewer needs. This is an adjacent fix candidate in a file the run edits anyway.
   - `squad/lead.md` section 8 step 6: the PR body "carries no table". The listed cases should be input/output code blocks under `Review notes`, not a table.
8. **Validator line, worded tool-neutrally.** Recommended wording: "when the default test run can outlast one foreground shell call, run it in the background and wait for it; never split it". The ten-minute limit belongs to Claude Code's Bash tool, and `squad/roles/*` are not Claude-specific text. The doc's `Why` names the ten-minute limit only as the evidence. The *Must not* list already forbids narrowing with `--project`.
9. **The test-implementer line overlaps rules that already exist.** These rules already bound the matrix:
   - the test-implementer *Test matrix* rules: coverage-first, and one test per dimension that provably reaches one call site;
   - "walk the catalog, keep what applies".

   The new line must not lift any cell the catalog requires. Recommended wording: the matrix covers the conditions the production change adds, removes, or moves, and the catalog cells those conditions reach. It adds no tests for surrounding behavior that the change does not reach. Alternative: a numeric cap. Rejected, because no evidence supports a number.
10. **Implementer line.** `sdd/README.md` (*Code owners*, line 49) already states the rule. The line should point there, not restate it. `squad/roles/implementer.md` carries nothing on code owners today.
11. **The lead's authority for item 2.** The issue says the maintainer "accepted" these changes. That text is agent-written, and the only comment is agent text too. Item 2 narrows what reaches the maintainer. Recommendation: name it under the PR's `Review notes` as a decision the maintainer could reasonably overrule.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changed requirements
None — process change.

### Examples for the tests
None.

### Examples checked
I checked that SHARED-ORDER-003 (conditional directive not torn from its partner) and SHARED-ORDER-004 (region scope) exist in `sdd/specs/shared/ordering-move-safety.md`. No C# examples.

### Output questions
_None._

### Internal choices
1. **New failure-class IDs.**
   - `squad/failure-classes.md` says each matrix lists the `Classes:` it spans, and a class is added only by a PR that names the failure it prevents.
   - Recommendation: two new classes with the next free IDs (FC-045, FC-046 at `a415e5b`; the implementer confirms they are free), both with Origin *audits*:
     - the converted type versus the declared type (`object` and `dynamic`), under *Rewrites and semantics*;
     - cost on the analyzer path (size axes, recursion per node, sizing of time-bounded tests), in a new section or under *Guards and predicates*.
   - The other two matrices span existing classes: anchor token, FC-013 and FC-015; directive in the moved span, FC-004 and FC-020.
   - Alternative: fold everything into existing classes. Rejected, because no existing class names a performance or stack-depth failure.
2. **Role files.** Neither `squad/roles/skeptic.md` nor `squad/roles/test-implementer.md` needs a new trigger. The catalog's *Matrices for every change* preamble already requires the skeptic to list every applicable cell, and the test implementer and the auditor to cover them.
3. **The time-bounded-test rule.** It belongs in the cost matrix as part of the rule for when a cell holds, not as a separate class.
4. **Origin wording.** Matrix origins and text must not cite run notes or slugs. The issue's slugs must not be copied. RH5110's `where` and SHARED-ORDER-003 and SHARED-ORDER-004 are durable names and may appear.

### Follow-up candidates
_None._

## Whole run

- One change doc for both issues. It must stay `Draft` until the lead accepts it. It lists no visible output changes, so no output questions arise, and the lead can accept it directly (tooling lane, no skeptic).
- Files the implementer should expect beyond those the issues list:
  - `squad/roles/auditor.md` (check 10);
  - possibly `sdd/README.md` (*Open questions*), if the record rule needs a sentence;
  - the adjacent fix to the last sentence of `sdd/asking-the-maintainer.md`.
- If the implementer's process-file edits depart from a decision in the change doc, the doc must be amended to match before the spec checker runs.
- Output questions: _None._ Follow-up candidates: _None._
