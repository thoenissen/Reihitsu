Role: auditor
Commit: 41221ca98144daddae11800a2fb73cdcd6272b42
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every finding below is in process Markdown and cannot reach compiled behavior, diagnostics, or rule metadata. The verdict is still `findings`, not `pass, text cleanup`: findings #1, #2, #3, #7, #8, and #10 are process-design defects whose repair needs a choice, not a wording fix.

## thoenissen/Reihitsu#2157

### Scope
Full audit, see *Whole run*.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `squad/lead.md` §3 *Intake check*; `squad/maintainer.md` escalation 4 | FC-016 (sibling shapes), by analogy | – | PR-introduced | The intake class has two axes: the surface the issue names, and the result on `main`. Two members have no path. **(a) A diagnostic of a rule without a code fix.** That is 121 of the 354 rules in `src/Reihitsu.Analyzer.Package/README.MD`, for example a false positive in RH0001. The text names `scripts/apply-fix.sh` "for a diagnostic and its code fix", but `CodeFixTargetResolver` fails before any fixture runs: "no code fix provider declares '<ID>' as fixable", exit 2. No other script runs an analyzer alone, and the issue's "or the analyzer" was dropped. The lead cannot run the input, and the text does not say what follows. **(b) A spec, documentation, or tooling issue whose goal already holds on `main`**, for example a spec clarification the spec already states. That is the kind of run behind the change doc's *Why*. No outcome fits: "requested behavior already holds, no test pins it → tests lane" claims a tests lane with nothing to test, and "existing tests pin it" does not apply to text. Escalation 4 names neither case, so the lead cannot ask whether to close the issue. The members that hold: formatter output (`format.sh`), a diagnostic with a fix (`apply-fix.sh`: `fixed` or `no-diagnostic`), CLI behavior (`format.sh` passes options through), and a text goal that does not hold yet. | Name what the lead does when no script reaches the surface. For example: the check is skipped and recorded, and the run goes on. Give a text goal that already holds its own outcome, a close question under escalation 4, and extend escalation 4's wording to match. |
| 2 | medium | `squad/lead.md` §3, bullet "A reported bug does not show"; `squad/roles/test-implementer.md` (*Inputs*, *When you run*, *The test matrix*) | FC-015 (two statements of one decision drift), by analogy | – | PR-introduced | The bullet spawns the test implementer "for the reproduction before any other role", so it runs before the skeptic. When the bug reproduces, "the lane's other roles run in their order". Read literally, "other" excludes the test implementer, so nobody writes the matrix from the skeptic's `Breaking inputs` and catalog cells, and the implementer starts on the reproduction alone. Read the other way, the role is spawned twice, and `squad/README.md` says one agent per role for the whole run. Lead.md section 4's continue-or-fresh table does not cover this either. `test-implementer.md` is unchanged: its *Inputs* require the skeptic's handover, which does not exist yet, its *When you run* has no reproduction-only pass, and its *The test matrix* section ("Then, before the implementer starts …") follows the reproduction in the same pass. A test implementer that follows its role file therefore writes the matrix in that same pass, without the skeptic's inputs. | State that the intake spawn is the reproduction only. State that after a reproduction the test implementer is continued, or spawned fresh, after the skeptic for the matrix. Add a matching line to `test-implementer.md` *When you run*, and say that the skeptic's handover is missing in that pass. |
| 3 | medium | `squad/roles/spec-checker.md` check 6; `squad/roles/auditor.md` check 10 | FC-015, by analogy | – | PR-introduced | Spec-checker check 6 was not updated. Every output question in the spec author's or skeptic's handover still has to be answered under `Maintainer answers` or be still open for the batch before the auditor. A case the lead decides by an answered pattern is neither: lead.md §5 records it as a `Decisions taken` row and where the answer is recorded, not under `Maintainer answers`. Example: a skeptic raises Q2, a neighbour that the reason of the answer to Q1 decides. The lead decides Q2 without a stop, as the new rule allows. Check 6 then reports Q2 as unrouted, which costs a repair round or forces the lead to re-ask. Auditor check 10 restates the criterion itself ("covered when the answer's stated reason gives exactly one output") and leaves out the exclusion `maintainer.md` states for an answer whose rule is not yet confirmed. Read alone, check 10 accepts such a case. `maintainer.md` holds the definition, and only `lead.md` §5 and `sdd/README.md` point to it without restating it. | In spec-checker check 6, count a case recorded as following an answered pattern, as `maintainer.md` (*What reaches the maintainer*) defines it, as routed. In auditor check 10, replace the restated criterion with that same pointer. |
| 4 | low | `squad/roles/implementer.md` step 5 | – | – | PR-introduced | The line tells the implementer to add the new type under `Code owners` in the spec header. `sdd/README.md` also requires the spec index, `sdd/specs/README.md`, to list each spec's code owners (*Checks*, line 162; *Keeping specs true*, line 182), and `SpecConsistencyTests` enforces it. The implementer's step 7 does not run the architecture project. An implementer who follows step 5 alone fails that test at the validator, not at its own stage. `spec-author.md` lines 48 and 57 state the index sync and the architecture run for the same edit. | Name the index entry and the architecture run in step 5, or point to *Keeping specs true*. |
| 5 | low | `sdd/README.md` line 116 (*Open questions*, first bullet) | FC-031, by analogy | – | PR-introduced | The new sentence stands between the question sentences and "Two readings that give different output for the same input are such a question too." "Such a question" now follows a sentence about a decided case, which is not a question, so its referent changes. | Move the new sentence behind "… are such a question too." |
| 6 | low | `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` line 20 | – | – | PR-introduced | "Escalation 4, which so far covered only a bug that does not reproduce" is wrong. Escalation 4 also covered "the report carries no scenario concrete enough to test" (`squad/maintainer.md` escalation 4, unchanged part). | Name both existing cases. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Intake outcome for an issue | The issue's input run through `format.sh` or `apply-fix.sh`; for specs, documentation, or tooling, the files it names on `main` | `maintainer.md` escalation 4 (the close questions); lead.md §4 *Not reproduced*; `sdd/policy.md` *Issue intake*, last bullet | A bug that does not show matches *Not reproduced* and policy. A rule without a fix and a text goal that already holds are outside both | finding #1 |
| A bug that does not show: who runs and when | lead.md §3 last bullet | `test-implementer.md` *Inputs* and *When you run*; `lanes.md` order (skeptic before test implementer); `README.md` one agent per role | Disagree on the order and on the skeptic input | finding #2 |
| An output question is resolved | `maintainer.md` line 22 (answered pattern: reason gives one output; three exclusions) | auditor check 10; spec-checker check 6; lead.md §5; `sdd/README.md` *Open questions* | lead.md §5 and `sdd/README.md` point to the definition. Check 10 restates it without one exclusion. Check 6 keeps the old rule | finding #3 |
| The lane picked before the claim | lead.md §1 step 4 (provisional) | lead.md §3 widening; `several-issues.md`; escalation 8 | Agree | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Answered-pattern criterion | `squad/maintainer.md:22` (definition); `squad/roles/auditor.md:41` (restates part); `squad/lead.md:131` and `sdd/README.md:116` (point) | finding #3 |
| When an output question counts as routed or answered | `squad/roles/spec-checker.md:28` (old rule); `squad/lead.md:135`; `squad/maintainer.md:13,22` | finding #3 |
| Intake check | `squad/lead.md:44-52` (sole statement); `squad/maintainer.md:35` (escalation 4, points to it); change doc | one owner; content gap is finding #1 |
| Code owners of a new type | `sdd/README.md:31,49,162,182`; `squad/roles/spec-author.md:48,57`; `squad/roles/implementer.md:36` (points to *Spec format* only) | finding #4 |
| Validator default run in the background | `squad/roles/validator.md:21` only (`rg -i "in the background\|foreground" squad scripts/README.md AGENTS.md CLAUDE.md`) | one owner |
| Decisions recorded in `00-lead.md`, not the PR | `squad/maintainer.md:49`; `sdd/asking-the-maintainer.md:72` (adjacent fix, now agrees); `squad/lead.md` §8 step 6 | agree |

### Assertion adequacy
_N/A — the diff adds and changes no test._ `SquadNoteReferenceTests` is the guard on run-note names, and its result is reported in `01`, `02`, `03`, and `05` (282/282). My `rg` of every added line for the issues' note slugs and for `#<n>` and `TODO` found only the change doc's `thoenissen/Reihitsu#2157`/`#2158`. Other change docs under `sdd/changes/2026-12/` link their issues the same way.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
The rule "when an output question is resolved" is stated in four places: `squad/maintainer.md` (*What reaches the maintainer*), `squad/roles/auditor.md` check 10, `squad/roles/spec-checker.md` check 6, and `squad/lead.md` §5. This is the structural cause "one rule stated in more than one place" (`findings.md`, *Architecture findings*). The run updated three of the four. Check 6 now contradicts the others, and check 10 restates the definition only in part (finding #3). The defect is PR-introduced, and the narrow repair is to have both checks point to `maintainer.md`.

### Hints
- When the maintainer answers an intake close question (escalation 4) with "close", lead.md says nothing about the claim already made: the draft PR and the branch.
- lead.md §8 step 6 lists answered-pattern cases "in `csharp` blocks". A case on a diagnostic or CLI surface has no C# output. `sdd/asking-the-maintainer.md` shows a diagnostic as marked code or as one line, and that form may be what is meant.
- `failure-classes.md` requires the PR that adds a class to name the failure it prevents. FC-045 and FC-046 need that line in the PR's `Summary`.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Scope
Full audit, see *Whole run*.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | medium | `squad/failure-classes.md` FC-045 row and matrix *Converted type and declared type* | FC-003, FC-017, by analogy | – | PR-introduced | **(a) The cells do not fix an input.** The axes are `Side` × `Type`, so a cell sets the type on one side and leaves the other side open. The cell "converted type: `object`" is met by `object o = new object();`, where both types are `object`. A rule reads the same type either way there, so the cell cannot catch the class it exists for. The note "Every combination puts `object` and `dynamic` on each side" does not fix this. **(b) The `Type` axis has no member for an expression without a type of its own.** The null literal (`string s = null;`) and a lambda without a natural type (`Func<int, int> f = x => x;`) have a null `TypeInfo.Type` and a non-null `ConvertedType`. A rule that switches from the converted type to the expression's own type meets this case first. **(c) FC-045's row reads as if the two types differed only at `object` or `dynamic`.** They also differ at every other implicit conversion. | Use the axes `Own type` {`object`, `dynamic`, another type, none} × `Converted type` {`object`, `dynamic`, another type}. Every cell where the two types differ is required, plus one cell where they agree, as the boundary. Change the FC-045 row to "for example where …". |
| 8 | medium | `squad/failure-classes.md` matrix *Cost on the analyzer path* (and FC-046) | – | – | PR-introduced | **The trigger describes the rule, not the change.** The preamble of *Matrices for every change* says "Each one states the change it applies to". This trigger is "Applies when a rule … walks or compares nodes", so any change to most analyzers, even a message change, meets it. Each such change then needs four axes × two sizes of deep-input tests, under LF and CRLF by the general cell rule. This contradicts the same run's new `test-implementer.md` line, "no test for surrounding behavior the change does not reach". **"Holder" is undefined** in "bracket and holder nesting depth" and appears nowhere else in the catalog. **The cell rule "grows no faster than the input"** is linear. An O(n log n) sort of members, which an ordering rule may use, fails it literally. | Trigger on a change that adds or changes a walk, a recursion, a comparison of node pairs, or a per-node call of a recursive Roslyn API. Define or drop "holder". State the bound as "no worse than the walk the change replaces, and never quadratic". |
| 9 | low | `squad/failure-classes.md` matrix *What stands in front of an anchor token*, cell rule | FC-017, by analogy | – | PR-introduced | In "… and analyzer-clean code that the formatter keeps stays unreported", the second clause is a tautology: analyzer-clean code is unreported by definition. The cell rule therefore checks only that the formatter's output is analyzer-clean. It does not check the other direction, that the formatter keeps analyzer-clean code at the column the analyzer accepts. That direction is the `VerifyFormatter(source)` helper's guarantee. | "… and analyzer-clean code stays unchanged by the formatter, unless P11 calls the rewrite intended". |
| 10 | medium | `squad/failure-classes.md` matrix *A directive in the span an ordering fix moves* | FC-017, FC-020, by analogy | – | PR-introduced | **The cell rule is weaker than the spec.** It derives expected outputs from SHARED-ORDER-003/004 only: "keeps every directive with its partner … or it is not offered". For a member fix (RH7102, RH7103, RH7109, RH7309), SHARED-ORDER-008 refuses every `#if`/`#elif`/`#else`/`#endif` in the moved or crossed span, wherever its partner is. Example: RH7103 moving a static method whose body holds a balanced `#if DEBUG … #endif` (cell: `#if`, partner inside the moved span). A test that expects the fix offered with the pair moved intact meets this cell rule, but SHARED-ORDER-008 forbids it. For the accessor fixes (RH7107, RH7108), the same input keeps the move (SHARED-ORDER-006). **The class has members the axes leave out.** The fix kind (member versus accessor) decides the output. `#pragma warning` and `#nullable` pairs are cases of SHARED-ORDER-006 and SHARED-ORDER-011. A lone `#line`, `#error`, or `#warning` is a case of SHARED-ORDER-005. A directive that stands in the crossed span is also missing, because the `Partner` axis places only the partner, relative to a directive in the moved span. The members that hold: `#region` pairs under SHARED-ORDER-004, and conditional pairs whose partner lies outside the span under SHARED-ORDER-003. | Derive cells from SHARED-ORDER-003 to SHARED-ORDER-006, SHARED-ORDER-008, and SHARED-ORDER-011. Add the axes `Fix` {member, accessor} and `Directive position` {moved span, crossed span}, and the members `#pragma warning` pair, `#nullable` pair, and a lone position-sensitive directive. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A matrix applies | Each matrix's `Applies when` | Preamble of *Matrices for every change* ("states the change it applies to"); `test-implementer.md` sizing line | Three matrices trigger on a change. The cost matrix triggers on a property of the rule | finding #8 |
| A directive cell holds | SHARED-ORDER-003/004 | SHARED-ORDER-005, 006, 008, 011 (`sdd/specs/shared/ordering-move-safety.md`) | Disagree for member fixes with a balanced conditional pair | finding #10 |
| A converted-type cell holds | One side's type | FC-045's own statement that the two types differ | A cell can be met with both types equal | finding #7 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| FC-045, FC-046 IDs | `rg "FC-04[5-9]"` outside `sdd/work`: only `squad/failure-classes.md` (lines 42, 81, 170, 181) | one owner, IDs free |
| Expected outputs of an ordering move | `sdd/specs/shared/ordering-move-safety.md` (owner); the new matrix cites two of its six relevant requirements | finding #10 |

### Assertion adequacy
_N/A — no test added or changed._ Each matrix's cell rule acts as the assertion for later runs. Weak cell rules are findings #7, #9, and #10.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
- The cost matrix's "deep end" needs a bound below the Roslyn parser's own nesting limit. Otherwise a fixture fails in the parser, not in the rule.
- `failure-classes.md` defines Origin *audits* as "findings of the former preflight audit and Behavior Contract gate". FC-045 and FC-046 were learned in squad audits. They follow the precedent of earlier classes marked *audits*, but the definition does not describe them.

### Follow-up candidates
_None._

## Whole run

### Scope
- Head `41221ca98144daddae11800a2fb73cdcd6272b42`, confirmed with `git rev-parse HEAD`; the working tree was clean before this handover.
- `origin/main` is `ff4bd4588eb2a99df5f4aa9c1a29ed5ae9c4059b`, from `git ls-remote origin refs/heads/main`, and is an ancestor of HEAD (`git merge-base --is-ancestor`).
- Full audit of `git diff ff4bd45...HEAD -- . ':(exclude)sdd/work'`: 10 Markdown files, +176/−15. The diff matches `02-implementer.md` (with its follow-up c7dea58), `03-spec-author.md`, and `05-spec-author.md`. No `.cs` or build file changed.
- `scripts/lane-check.sh tooling --base ff4bd45`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Issue coverage. #2157 "Done when": the intake check with its outcomes and a close question, the answered-pattern rule with the PR listing, and the three role-file lines are all present. Departures are recorded in `00-lead.md` rows 4, 5, 7, and 10 to 14, and in the change doc's *Decisions*. #2158 "Done when": the four matrices are present, each with a trigger and inputs. Findings #1 to #10 concern how complete and correct that content is, not whether it exists.

### Failure classes dismissed
- FC-001, FC-002, FC-005 to FC-014, FC-018 to FC-030, FC-032 to FC-036, FC-038 to FC-044: no production, test, or build file changed. There is no guard, rewrite, phase, code fix, or test these classes can reach.
- FC-004, FC-019 to FC-021 are not dismissed as content: finding #10 audits the new matrix that cites FC-004 and FC-020, against the ordering spec.
- FC-037: no `.cs` file is in the diff, so no text-only proof is needed.
- Applied by analogy to process text: FC-003 (#7), FC-015 (#2, #3), FC-016 (#1), FC-017 (#7, #9, #10), FC-031 (#5).

### Commands run
`git rev-parse HEAD`, `git ls-remote origin refs/heads/main`, `git merge-base --is-ancestor`, `git diff`/`--stat`, `scripts/lane-check.sh tooling --base ff4bd45`, `rg`/`grep` over `squad/`, `sdd/`, `scripts/README.md`, and `src/Reihitsu.Tooling/CodeFixTargetResolver.cs`. No test was re-run: no finding turns on one.
