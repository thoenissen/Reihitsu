Role: implementer
Commit: 44ddb8e
Verdict: #2157: tests pass; #2158: tests pass

Repair round 2. My prompt carried no intended fix or verdict. It did name where decision 21's statement lives, which `00-lead.md` row 21 already records. I re-derived every repair from the files and the specs. I did not copy the auditor's suggested changes. All repairs are in commit 44ddb8e, which changes process Markdown only. I did not edit the change doc.

## thoenissen/Reihitsu#2157

### Changes
| Finding | File | Repair | Requirement |
|---|---|---|---|
| #1 (a) | `squad/lead.md` §3 *Intake check* | The check runs only where a repository script runs the issue's input (`format.sh` for formatter output and CLI behavior, `apply-fix.sh` for a diagnostic of a rule that has a code fix), or where the issue is about text. Where no script runs the input, for example a rule without a code fix, the issue gets no intake check: `00-lead.md` records that, and the skeptic keeps the premise check. | decision 19 |
| #1 (b) | `squad/lead.md` §3; `squad/maintainer.md` escalation 4 | New outcome: "A goal for specs, documentation, or tooling already holds on `main`" asks whether to close, naming the files (escalation 4). The two "already holds" bullets now say "behavior of the code", so the tests-lane outcome no longer covers text. Escalation 4's wording names the new case. | decision 19 |
| #2 | `squad/lead.md` §3 last bullet; `squad/roles/test-implementer.md` *Inputs* and *The test matrix* | The intake spawn writes the reproduction only, with no handover from another role and no matrix. When the bug reproduces, the lane runs in order from its first role, and the test implementer runs again at its place in that order for the matrix, continued or fresh per the §4 table. The statement is in `test-implementer.md` *Inputs*. *The test matrix* opening points to it ("after the skeptic when the reproduction came from an intake pass"). | decision 20 |
| #3 / architecture finding | `squad/maintainer.md` *What reaches the maintainer*; `squad/roles/spec-checker.md` check 6; `squad/roles/auditor.md` check 10 | New paragraph in `maintainer.md`, the one statement of when an output question is **resolved**: an unchanged requirement demands the output, or a recorded maintainer answer decides it (change doc `Decisions` or `Maintainer answers`), or the case follows an answered pattern and is recorded as such. Check 6 now counts a question as routed when it is "resolved, as `maintainer.md` … states". Check 10 says "decided as `maintainer.md` … states for a resolved output question" and no longer restates the criterion. The auditor sentence at the end of that section now points to the paragraph. I moved the answered-pattern paragraph and the new paragraph behind "Each of these is an **output question** …". Before the move, that sentence's "these" followed the answered-pattern paragraph and no longer pointed at the list (the same kind of defect as #5). | decision 21 |
| #4 | `squad/roles/implementer.md` step 5 | Step 5 now names the code-owner entry in the spec header and the spec's row in the `sdd/specs/README.md` index, and links *Keeping specs true*. It says `scripts/test.sh --project architecture` checks both and is run with step 7. `SpecConsistencyTests` checks that the owner exists. `SpecStructureTests` checks the index. | finding #4 |
| #5 | `sdd/README.md` *Open questions*, first bullet | Moved the answered-pattern sentence behind "… are such a question too." | finding #5 |
| Lead note 1 | `squad/lead.md` §3; `squad/github.md` *Calls* | When the maintainer answers a close question with "close", the issue leaves the run, and nothing has been written for it yet. Its `Closes #<N>` line is dropped from the draft PR. If it was the run's only issue, the lead closes the draft PR and ends the run, and the branch stays, because no session deletes a branch. In `github.md`, the "Change its title or body" row became "…, or close it" with `-f state=closed`. | lead note 1 |
| Lead note 2 | `squad/lead.md` §8 step 6 | Answered-pattern cases are listed in the form that *Before* and *After* take in `sdd/asking-the-maintainer.md`, *Output questions*. That form covers a diagnostic (marked span, or one line). The old wording required `csharp` blocks for every surface. | lead note 2 |

### Policy owners
- When an output question is resolved: `rg -n "covered by a maintainer answer|maintainer answer covers|answered pattern|stated reason|exactly one output" squad sdd .claude --glob '!sdd/work/**'`. After the repair, `squad/maintainer.md` holds the definition (lines 13, 24, 26). `lead.md` (lines 92, 131, 136, 160, 194), spec-checker check 6, auditor check 10, and `sdd/README.md` point to it. The change doc's hits describe the change. No other copy remains.
- Intake check: stated once in `squad/lead.md` §3. Escalation 4 points to it. `test-implementer.md` *Inputs* holds that role's side of the intake pass.
- Closing a pull request: `squad/github.md` *Calls* is the one table of calls.

### Production diff size
_N/A — process Markdown only._ This round: 9 files, +37/−29 (`git diff --stat 565c3f4 44ddb8e`).

### Deleted special cases
_N/A._

### Disputed tests or scope
- **`squad/github.md` is a file this run had not changed.** Lead note 1 needs a call to close a PR. `github.md` is the one table of calls, and `lead.md` forbids any other route. I extended one row instead of writing the call into `lead.md`.

### Architecture findings
_None new._ The auditor's architecture finding is repaired as decision 21 directs (above).

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changes
| Finding | File | Repair | Requirement |
|---|---|---|---|
| #7 | `squad/failure-classes.md` FC-045 row and matrix *Converted type and declared type* | The axes are now `Own type` {`object`, `dynamic`, another type, none (such as the `null` literal, or a lambda without a natural type)} × `Converted type` {`object`, `dynamic`, another type different from the own type}. Every cell where the two types differ is required. A cell no compiling input reaches is left out, for example `object` converted implicitly to another type. One further cell, where the two types agree, is the boundary (FC-003). The FC-045 row says the types differ at every implicit conversion, giving `object`/`dynamic` and the `null` literal as examples. | finding #7 |
| #8 | `squad/failure-classes.md` FC-046 row and matrix *Cost on the analyzer path* | The trigger now describes the change: a walk over nodes, a recursion, a comparison of node pairs, or a per-node call of a recursive Roslyn API, added or changed. Dropped "holder"; the size axis now reads "the nesting depth of parentheses, brackets, and braces". The bound is now "no faster along the axis than in the code the change replaces, where there is such code, and never quadratically or worse". The FC-046 row says the same. | finding #8 |
| Lead note 4 | same matrix | The deep end is deep enough for a quadratic path or a recursion per level to show. It is shallow enough that the parser reads it without reporting CS8078, so the fixture fails in the rule and not in the parser. | lead note 4 |
| #9 | `squad/failure-classes.md` matrix *What stands in front of an anchor token* | Cell rule: the formatter's output is analyzer-clean, and the formatter keeps the token's column in analyzer-clean code unless P11 calls the rewrite intended (FC-013). I scoped the second clause to the token's column, the matrix's decision, not to "unchanged". | finding #9 |
| #10 | `squad/failure-classes.md` matrix *A directive in the span an ordering fix moves* | Re-derived from `sdd/specs/shared/ordering-move-safety.md`. **Trigger**: a change to what an ordering fix moves or refuses (the spans, the trivia that travels, `OrderingMoveSafety`). **Axes**: `Fix` {member: RH7102, RH7103, RH7109, RH7309; accessor: RH7107, RH7108}, using SHARED-ORDER-008's grouping. `Directive` {`#region` pair; `#if`/`#endif`, with and without `#elif`/`#else`; `#pragma warning` pair; `#nullable` pair; a lone directive: `#pragma warning`, `#nullable`, `#line`, `#error`, `#warning`}, covering 004, 003/008, 011, and 005/006. `Place` {moved span; crossed span; for an instance-field move, the three places outside both spans that SHARED-ORDER-008 names}. `Token` {a declaration's first token; a later token}, which separates SHARED-ORDER-005 from SHARED-ORDER-011. `Partner` {same span; other span; outside both}. **Cell rule**: cells hold as SHARED-ORDER-003, -004, -005, -006, -008, and -011 state for the cell's fix. The rule names the member-versus-accessor split for a balanced conditional pair (008 against 006) as the reason expected outputs are never carried from one fix to the other. | finding #10 |
| Lead note 5 | `squad/failure-classes.md` *Origin* | *audits* now also names "the audits of squad runs". | decision 22 (adjacent fix) |

### Policy owners
- Expected outputs of an ordering move: `sdd/specs/shared/ordering-move-safety.md` remains the owner. The matrix cites the requirements and restates none of them, except the one contrast (008/006) that the cell rule needs as its reason.
- FC IDs: unchanged; no new ID.

### Production diff size
_N/A._

### Deleted special cases
_N/A._

### Disputed tests or scope
- **Own type of other typeless expressions.** I listed only the `null` literal and a lambda without a natural type as examples of "none". I did not verify how `SemanticModel.GetTypeInfo` reports a `default` literal, a target-typed `new()`, or a method group, so I left them out rather than state a guess. The axis member is "none", and these are only examples.
- **Cost cells and the general cell rule.** *Class matrices* still requires every cell to hold "under LF and under CRLF alike" with a second application. That condition does not fit a cost cell. I raised this in `02-implementer.md`. It is not in this worklist, and I left it as it stands.

### Architecture findings
_None._

### Follow-up candidates
_None._

## Whole run

- Commit 44ddb8e holds all repairs: `sdd/README.md`, `squad/failure-classes.md`, `squad/github.md`, `squad/lead.md`, `squad/maintainer.md`, `squad/roles/auditor.md`, `squad/roles/implementer.md`, `squad/roles/spec-checker.md`, `squad/roles/test-implementer.md`.
- No run note or run-note slug was added. `rg` of the changed files for the issues' note slugs found nothing new.
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282` (includes `SquadNoteReferenceTests`, `SpecConsistencyTests`, `SpecStructureTests`).
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

### For the spec author (change doc amendment)
`sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` now needs to say:
1. The intake check runs only where a repository script runs the issue's input, or where the issue is about text. Otherwise, for example for a rule without a code fix, the skeptic keeps the premise check (decision 19).
2. There is a new intake outcome: a spec, documentation, or tooling goal that already holds on `main` is a close question under escalation 4 (decision 19). Escalation 4 now covers three intake cases, besides a bug that does not reproduce and a report without a testable scenario (finding #6).
3. At intake, the test implementer writes only the reproduction and needs no skeptic handover. After a reproduction, the lane runs in its normal order, and the test implementer runs again after the skeptic for the matrix (decision 20).
4. `squad/maintainer.md` now states once when an output question is resolved, and spec-checker check 6 and auditor check 10 point to it (decision 21). Check 6 counts an answered-pattern case as routed.
5. A close answer to an intake question drops the issue from the run. A single-issue run closes its draft PR and keeps the branch. `squad/github.md` gains the call for that.
6. The PR lists answered-pattern cases in the *Before*/*After* form of *Output questions*, not only as `csharp` blocks.
7. The implementer's code-owner line also names the spec index and the architecture test run.
8. Matrices:
   - FC-045's axes are now own type × converted type, with "none" as an own type.
   - FC-046's trigger is a change to a walk, recursion, pair comparison, or recursive API call. The bound is no worse than the replaced code and never quadratic, and the deep end stays below the parser's CS8078 limit.
   - The anchor-token cell rule is now two-directional, keeping the token's column, subject to P11.
   - The ordering-directive matrix is derived from SHARED-ORDER-003, -004, -005, -006, -008, and -011, with the axes `Fix`, `Directive`, `Place`, `Token`, and `Partner`.
9. Origin *audits* now also names the audits of squad runs (decision 22).
