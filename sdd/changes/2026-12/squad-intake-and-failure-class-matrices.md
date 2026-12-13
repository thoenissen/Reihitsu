# The squad checks an issue against `main` at intake, decides follow-up cases of an answered pattern, and enumerates four more failure-class matrices

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — process change |

## What

This change applies thoenissen/Reihitsu#2157 and thoenissen/Reihitsu#2158. It changes the squad's process files only.

- **Intake check against `main`.** At the claim, before the spec author is spawned, the lead checks every issue's goal against `main`. An issue is checked when a repository script runs its input, or when its goal is text: what a spec, a documentation page, the wording of a diagnostic or a code fix, or a tooling file says. For a script's input, the lead runs the issue's own input through the surface the issue names: `scripts/format.sh` for formatter output and CLI behavior, `scripts/apply-fix.sh` for a diagnostic of a rule that has a code fix. Fixtures live outside the repository. A text goal is read in the files it names on `main`. Every other issue has an input no script runs, as for a diagnostic of a rule without a code fix, and has no intake check: the lead records that in `00-lead.md`. Its lane runs the skeptic, which keeps the premise check as before. The check has these outcomes:
  - The goal does not hold yet: the run goes on as before.
  - A requested behavior of the code already holds and no test pins it (`squad/coverage-first.md`): the run is claimed in the tests lane, and its pull request closes the issue.
  - A requested behavior of the code already holds and existing tests pin it: the lead asks the maintainer whether to close the issue without a run, and names those tests (escalation 4). The lead never closes an issue on its own.
  - A text goal already holds on `main`: the lead asks the maintainer whether to close the issue without a run, and names the files that already state it (escalation 4).
  - The goal contradicts what an accepted change doc decided: the lead asks the maintainer whether to close the issue, and names the change doc (escalation 4).
  - A reported bug does not show on `main`: the lead spawns the test implementer for the reproduction alone, before any other role. That pass needs no other role's handover and writes no matrix. When it reports `not reproduced`, the existing *Not reproduced* handling applies: the run keeps the characterization test, the pull request links the issue with `Refs`, and the lead asks escalation 4. When it reproduces the bug, the lane runs in its order from its first role, and the test implementer runs again at its place in that order, after the skeptic, for the matrix. `squad/roles/test-implementer.md` (*Inputs*) states both passes.

  When the maintainer answers one of the three intake close questions with closing, the issue leaves the run, and its `Closes` line is dropped from the draft pull request. When it was the run's only issue, the lead closes the draft pull request and ends the run, and the branch stays, because no session deletes a branch. A close answer under *Not reproduced* is not one of them: that issue keeps its characterization test and its `Refs` line. `squad/github.md` gains the call that closes a pull request.

  Escalation 4 so far covered a bug that does not reproduce and a report that carries no scenario concrete enough to test. It now also covers the three intake questions whether to close an issue. For a run of several issues, the lane each issue gets before the claim (`squad/lead.md`, section 1) is provisional: the intake check runs after the claim, and a result that changes an issue's lane is handled as a widening, or as a split asked as escalation 8.
- **Follow-up cases of an answered pattern.** The lead may now decide a case itself when the case follows a pattern the maintainer answered earlier in the same run. It decides the case as that answer gives and does not stop for it. Until now, `squad/lead.md` said that a case the answer does not name is a new question. Three conditions apply:
  - The answer's stated reason has to give exactly one output for the case. A case for which the answer can be read two ways is still an output question.
  - So is a case no answered pattern covers, and an answer whose rule is still unconfirmed (`sdd/asking-the-maintainer.md`, *A new rule is confirmed*).
  - The rule that a batch asks about neighbours together (`squad/lead.md`, section 5) still holds for every batch.

  The criterion and its exclusions are stated once, in `squad/maintainer.md` (*What reaches the maintainer*), which defines what is in question; `squad/lead.md` section 5 points to it. The lead records each such case where the answer it follows is recorded: in the change doc's `Decisions` section or in the spec, and as a row under *Decisions taken* that names the answer. The pull request lists every such case under `Review notes`, with its input and output in the *Before* and *After* form of `Output questions` (`sdd/asking-the-maintainer.md`), so the maintainer can overrule it in review.

  `squad/maintainer.md` now also states once when an output question is resolved: an unchanged requirement demands the output, a recorded maintainer answer decides it, or the case follows an answered pattern and is recorded as above. The spec checker's check *Open questions are routed* and the auditor's check *Visible output is decided* point to that statement instead of restating it, so both count a case that follows an answered pattern as resolved.
- **Three role-file lines.**
  - **Validator.** When the default test run can outlast one foreground shell call, the validator runs it in the background and waits for it to finish. It does not split the run.
  - **Test implementer.** The test matrix is sized to the production change. It covers the conditions the change adds, removes, or moves, and the cells the catalog requires for them. It does not add tests for the surrounding behavior that the change does not reach.
  - **Implementer.** A new type that implements a shared principle becomes a code owner of that shared spec and is named in that spec's row of the index `sdd/specs/README.md`. `sdd/README.md` already requires both (*Spec format*, *Keeping specs true*). The implementer runs `scripts/test.sh --project architecture`, which checks that every named owner exists and that the index row matches the spec's header, not that a new type is named at all.
- **Adjacent fix in `sdd/asking-the-maintainer.md`.** Its last sentence said the lead records every question it decides in the pull request. It now says the lead records it under *Decisions taken* in the run's `00-lead.md`, which the run's note summarizes, and that the pull request carries only what a reviewer needs, as `squad/maintainer.md` (*Decisions taken*) already states.
- **Four failure-class matrices.** `squad/failure-classes.md` gains four matrices under *Matrices for every change*. Each one names its trigger condition and the inputs it requires:
  - **Converted type and declared type.** Trigger: a rule changes whether it reads an expression's converted type or the expression's own type. Axes: the own type (`object`, `dynamic`, another type, or none, such as the `null` literal) and the converted type (`object`, `dynamic`, or another type). Required inputs: every cell where the two types differ and a compiling input reaches it, plus the one boundary cell the matrix names. The matrix in `squad/failure-classes.md` alone states where the two types differ; this doc does not restate it.
  - **Cost on the analyzer path.** Trigger: a change adds or changes a walk over nodes, a recursion, a comparison of node pairs, or a per-node call of a recursive Roslyn API. Required inputs: a small input and the deep end of every size axis, namely list length, expression nesting depth, the nesting depth of parentheses, brackets, and braces, and the depth of every recursive Roslyn API the change calls per node. The deep end is deep enough for a quadratic path or a recursion per level to show, and shallow enough that the parser does not report CS8078. A cell holds when the time grows no faster than in the code the change replaces, and never quadratically or worse, and the stack is not exhausted. A time-bounded test is sized so that the regression it guards exceeds the bound by a wide margin. The parser must not dominate the measured time.
  - **What stands in front of an anchor token.** Trigger: an analyzer and the formatter both compute a column from one token. Required inputs: everything that can stand in front of that token on its line. A cell holds in both directions: the formatter's output is analyzer-clean, and the formatter keeps the token's column in analyzer-clean code unless P11 calls the rewrite intended.
  - **A directive in the span an ordering fix moves.** Trigger: a change to what an ordering fix moves or refuses — the moved or the crossed span, the trivia that travels, or `OrderingMoveSafety`. The matrix covers the fixes that move one declaration in front of an earlier sibling, as the scope statement of `sdd/specs/shared/ordering-move-safety.md` names them, and its `Fix` axis points to that statement instead of listing rule IDs. A fix that reorders larger units states its directive refusals in its own spec and takes its cells from there, also when a change touches only `OrderingMoveSafety`: RH7309, which reorders region blocks, takes them from RH7309-005. Axes: the fix (a member or an accessor reordering fix), the directive (paired and lone), its place, the token whose trivia holds it, and its partner. The expected outputs are derived from SHARED-ORDER-003, -004, -005, -006, -008, and -011 for the cell's fix, never carried over from the other fix, because a member fix and an accessor fix treat a balanced conditional pair differently.

  A matrix whose failure no existing class names gets a class of its own, with the next free ID and the origin *audits*. Two such classes are added, and their catalog rows state the failure as the matrices bound it. The FC-045 row names a rule that reads an expression's converted type where its own type decides, or the reverse, and is tested only where the two agree or at one of the inputs where they differ; for where they differ, it points to the matrix *Converted type and declared type*. The FC-046 row names a cost that grows quadratically or worse with the input, or faster than in the code the change replaces, and a recursion once per nesting level. The catalog's description of the origin *audits* now also names the audits of squad runs, beside the former preflight audit and Behavior Contract gate.

## Why

The run notes from 2026-11-27 to 2026-12-07 cover 52 runs. They show where those runs spent effort on work that a cheaper check, made earlier, would have saved.

- **Intake.** Nine runs claimed an issue for one of three reasons: its goal already held on `main`, an accepted change doc had already answered it, or its lane did not match its "Done when". Each of these runs paid a full spec-author pass before the skeptic found the problem. Running the issue's own input on `main` costs one script call. The outcomes reuse rules that already exist:
  - a tests-only run when coverage is missing (`squad/coverage-first.md`);
  - the *Not reproduced* handling for bug reports (`sdd/policy.md`, *Issue intake*);
  - the maintainer's authority over closing an issue.
- **Follow-up cases.** In seven runs, a second question batch mostly asked about neighbours of the first batch: punctuation and literals beside a join, inserted as well as removed line breaks, invalid-first inputs, and operand and receiver neighbours. In those runs, 96 % of the 160 questions were answered as recommended. Each extra batch stops the run until the maintainer answers. A case the answered pattern already decides costs that stop and adds no information. Listing the case in the pull request with its input and output keeps the decision visible and easy to reverse.
- **Validator.** In three runs, the default test run took longer than one foreground shell call, which is limited to ten minutes. The foreground call was cut off before the run finished.
- **Test implementer.** It is the most expensive role, at about a fifth of a run's cost. In one run, a three-line fix received 37 tests and about 1,500 test lines.
- **Implementer.** A new type that implemented a shared principle was left out of that shared spec's code owners, so a later check had to find the gap.
- **Matrices.** In these runs, each audit found the next member of a class that the skeptic and the test implementer had enumerated only in part:
  - The skeptic enumerated `object` as the read type, and the audit found `dynamic`.
  - One run needed three audits to find three members of one cost class, one of them a recursion inside Roslyn's `ReplaceNodes`. A time-bounded test of a quadratic path passed at 11 s under a 30 s bound and failed only under CI coverage.
  - The things that can stand in front of RH5110's `where` took three audits to enumerate.
  - A directive that became the moved member's leading trivia was found in an audit.

  The catalog exists so that the skeptic enumerates a known class completely at the start, before an audit has to find each member.

## Visible output changes

None — no output an end user sees changes. The change is to the squad's process files.

## Decisions

### A bug that does not show on `main` keeps its existing handling

The issue proposes that a run whose goal already holds and that no test pins becomes a tests-only run, and that its pull request closes the issue. For a bug report, `sdd/policy.md` (*Issue intake*) and the *Not reproduced* handling decide otherwise: the pull request links the issue with `Refs`, and the maintainer decides how to proceed, because the reporter's environment can differ from the one checked. The intake check moves that handling forward to intake and does not replace it. At intake no test exists yet, so the test implementer runs first and writes the characterization test; its `not reproduced` triggers the handling, and the spec author's pass is saved. The tests-only outcome that closes the issue applies to a requested behavior that already holds.

### An answer an accepted change doc already gives is asked as a close

An issue whose goal contradicts an accepted change doc asks for an output the maintainer has already decided against. The lead cannot implement that goal, and it cannot drop the goal on the maintainer's behalf when the goal is binding. It therefore asks whether to close the issue, as for a behavior that existing tests pin. Both questions are escalation 4, the escalation for an issue whose premise does not hold, so the escalations keep their numbers.

### The intake check runs where a script runs the input or the goal is text

The check is worth running because it costs one script call or one read. No repository script runs a rule without a code fix alone: `scripts/apply-fix.sh` stops when no code fix declares the rule fixable. A new script for that case is not part of this change; the check is meant to stay one call on scripts that already exist. For such an issue, the premise check stays with the skeptic, as it was before this change. The gate names every text goal — a spec, a documentation page, the wording of a diagnostic or a code fix, a tooling file — because the docs, wording, and tooling lanes run no skeptic (`squad/lanes.md`): an issue of those lanes left without an intake check would have no role that checks its premise. The issues left without a check are those whose input no script runs, and their lanes run the skeptic.

### The lead runs the intake input itself

The check runs one script on the issue's own input, with its fixtures outside the repository. It writes no repository file and enumerates no class, so it is not the skeptic's or the test implementer's work. The lead already runs scripts such as `scripts/prepare.sh` and `scripts/lane-check.sh`. A bug that does not show is the exception: its reproduction is a characterization test in the repository, which is the test implementer's work.

### When an output question is resolved is stated once

Until now, the spec checker's and the auditor's role files each stated on their own when an output question counts as resolved. The spec checker's version knew only a recorded answer, so it would have reported a case decided by an answered pattern as unrouted, and the auditor's version restated the pattern criterion without its exclusion of an unconfirmed rule. Fixing each in place would have added another copy. `squad/maintainer.md` defines what is in question, so it now also holds the one statement of when a question is resolved, and the checks point to it. A later change to those conditions is made in one place.

### A case is decided by a pattern only when the answer's reason gives one output

What makes a case a follow-up of a pattern is the answer's reason, not resemblance between the cases. When the reason, applied to the case, can give two outputs, the case is still an output question. This keeps the existing guard against reading an answer two ways (`sdd/asking-the-maintainer.md`) intact. It also keeps the lead from extending an answer the maintainer meant as complete.

### A case decided by a pattern is recorded where its answer is

`sdd/README.md` (*Open questions*) forbids recording an answer only in a pull-request description. The auditor accepts an expected value only when a maintainer answer, or an unchanged requirement, covers it. Recording the case next to the answer it follows satisfies both rules. The pull request's list adds a way to overrule the case in review, but it is not the record.

### Four matrices, with classes where none exists

The catalog adds a failure class only when a pull request names the failure that the class prevents. The cost on the analyzer path, and the choice between the converted type and the declared type, match no existing class, so each gets its own ID. The two other matrices span existing classes: the analyzer and the formatter disagreeing about a column, and trivia or directives carried by a move. No role file needs a new trigger. The catalog's preamble already makes the skeptic list every cell of every applicable matrix, and makes the test implementer and the auditor cover them.

## Alternatives considered

- **Keep every follow-up case an output question.** Rejected: the extra batches stopped runs without changing the outcome, and the pull-request list keeps every decision reversible.
- **Let the lead close an issue whose goal already holds.** Rejected: closing an issue is the maintainer's decision. A pinned behavior may still hide a case the reporter saw.
- **Have the skeptic run the intake check.** Rejected: the skeptic runs only after the spec author, which is the pass the check exists to save.
- **Add the four classes as prose in the skeptic's role file.** Rejected: the catalog is the one place the skeptic, the test implementer, and the auditor all read for classes. A second copy would drift from it.
