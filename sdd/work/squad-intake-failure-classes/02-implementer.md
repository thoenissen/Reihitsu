Role: implementer
Commit: 03343b5
Verdict: #2157: tests pass; #2158: tests pass

The prompt carried no intended fix or verdict. No test handover exists in this lane; the only tests are the architecture tests (`Whole run`).

## thoenissen/Reihitsu#2157

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/lead.md` §3 | New **Intake check** paragraph before the lane is picked, with five outcomes as the change doc lists them; "you never close an issue yourself"; the "Done when" lane mismatch points to the existing lane rules. `00-lead.md` now records each issue's intake result | change doc, *Intake check against `main`* |
| `squad/lead.md` §4 table | The "output question about a case within the run's issues" row says a case an answered pattern covers is decided instead (section 5) | *Follow-up cases* |
| `squad/lead.md` §5 | "A case the answer does not name is a new question" now has the answered-pattern exception: decide without a stop, record as `maintainer.md` states plus a *Decisions taken* row naming the answer, list in the PR; neighbours of a batch are still asked. The carry-out paragraph adds that such a case is carried out like the answer it follows | *Follow-up cases*; decision 5 |
| `squad/lead.md` §8 step 6 | `Review notes` lists every answered-pattern case as input and output in `csharp` blocks, not a table | decision 5 |
| `squad/lead.md` *Never* | "decide an output question yourself" excepts a case an answered pattern covers | decision 5 |
| `squad/maintainer.md` | New paragraph defining the **answered pattern** (the one statement of the criterion and its three exclusions) and its record place; escalation 4 extended to the two intake questions that ask whether to close an issue; *Decisions taken* list names the answered-pattern case | *Follow-up cases*; *Intake check* |
| `squad/roles/auditor.md` check 10 | A case recorded as following an answered pattern counts as covered when the answer's reason gives one output; points to `maintainer.md` | decision 5 |
| `sdd/README.md` *Open questions* | One sentence: a case following an answered pattern is decided by that answer and recorded next to it, pointing to `squad/maintainer.md` | decision 5 |
| `sdd/asking-the-maintainer.md` last sentence | Adjacent fix: decisions are recorded under *Decisions taken* in `sdd/work/<slug>/00-lead.md`, summarized by the run's note; the PR carries only what a reviewer needs | decision 6 |
| `squad/roles/validator.md` | Run the default run in the background when it can outlast one foreground shell call; never split it (no ten-minute figure) | decision 7 |
| `squad/roles/test-implementer.md` | Matrix sized to the production change: every test the list above requires, none for surrounding behavior the change does not reach (lifts no required cell) | decision 7 |
| `squad/roles/implementer.md` | New step 5: a new type that implements shared behavior goes under `Code owners` of that shared spec, pointing to `sdd/README.md`, *Spec format*; old steps 5–6 renumbered 6–7 (`rg` found no reference to these step numbers) | decision 7 |

### Policy owners
- The answered-pattern criterion: `rg -n "does not name is a new|no maintainer answer covers|covered by a maintainer answer|decide an output question" squad sdd` — owners before the change: `squad/lead.md` §5 and *Never*, `squad/maintainer.md` lines 13 and 24, `squad/roles/auditor.md` check 10. The criterion is now stated once, in `squad/maintainer.md` *What reaches the maintainer*; `lead.md`, `auditor.md`, and `sdd/README.md` point to it.
- The intake check: stated once, in `squad/lead.md` §3; `squad/maintainer.md` escalation 4 points to it.
- Code owners: `sdd/README.md` *Spec format*, unchanged; `implementer.md` points to it.

### Production diff size
_N/A — no production code; process Markdown only._

### Deleted special cases
_N/A._

### Disputed tests or scope
These points depart from the change doc's literal text or fill a gap it leaves open. The lead decides each one. Where the lead keeps a departure, the change doc needs a matching amendment before the spec checker runs.

1. **Who writes the characterization test when a bug does not show at intake.** The change doc says the *Not reproduced* handling applies "moved forward to intake" and that "the run keeps a characterization test". At intake no test exists, and *Not reproduced* skips every remaining role, so nobody would write that test. `test-implementer.md` step 3 also calls green weak evidence and requires the LF/CRLF, counterpart-surface, code-fix, and sibling scenarios (FC-033) before `not reproduced`. I wrote: spawn the test implementer for the reproduction before any other role. When it reports `not reproduced`, *Not reproduced* applies. When it reproduces, the lane's other roles run in their order. This skips the spec author's pass in the not-reproduced case, which is the doc's purpose. The change doc's bullet should say the test implementer runs first.
2. **Escalation number for the two intake close questions.** The change doc names none, and `maintainer.md` lets the lead stop only for a listed escalation. I extended escalation 4 (the premise-does-not-hold escalation, which today only *Not reproduced* uses) instead of adding an eleventh. The numbering stays stable.
3. **Intake for several issues runs after the claim, yet `lead.md` §1 step 4 picks each issue's lane "as section 3 describes" before the claim.** Two effects:
   - Lanes picked at §1 step 4 can predate the intake check, so the tests-lane outcome can change a lane after the shared-lane check.
   - `scripts/format.sh` and `scripts/apply-fix.sh` need the SDK, which `scripts/prepare.sh` provides only at claim step 4.

   I left §1 unchanged. When an intake result changes one issue's lane, the existing lane-widening and split rules apply. Narrower fix candidate: have §1 step 4 say the intake check runs after the claim.
4. **`sdd/README.md` has no *Code owners* section.** The change doc and decision 7 call it a section. It is the **Code owners** bullet under *Spec format* (line 49), and the implementer line links `#spec-format`.
5. **Where the answered-pattern rule lives.** Decision 5 names `lead.md` §5 for it. I put the one statement of the criterion in `squad/maintainer.md` *What reaches the maintainer*, because that section defines "in question" and auditor check 10 reads `maintainer.md`. `lead.md` §5 holds only the lead's steps: decide, record, list in the PR.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/failure-classes.md` *Rewrites and semantics* | FC-045: the converted type read where the own type decides, or the reverse; `object`/`dynamic` on either side; origin *audits* | change doc, *Four failure-class matrices*; decision 8 |
| `squad/failure-classes.md` new section *Cost* | FC-046: cost on the analyzer path (super-linear walk, per-level recursion including a recursive Roslyn API such as `ReplaceNodes`, a time-bounded test too small or parser-dominated); origin *audits* | decision 8 |
| `squad/failure-classes.md` *Matrices for every change* | Four matrices after *Picking the last element*, each with `Classes:`, trigger, decision, components, axis table, and when a cell holds: *Converted type and declared type* (FC-003, FC-045); *Cost on the analyzer path* (FC-046, with the time-bounded test sizing rule in its cell rule); *What stands in front of an anchor token* (FC-013, FC-015, RH5110's `where` as the example); *A directive in the span an ordering fix moves* (FC-004, FC-020, `OrderingMoveSafety`, cells hold as SHARED-ORDER-003 and SHARED-ORDER-004 state) | decision 8 |

No skeptic or test-implementer trigger was added (decision 8): the *Matrices for every change* preamble already binds both roles to every applicable matrix.

**IDs are free.** `rg "FC-04[5-9]"` finds them only in this run's `sdd/work/` before my edit. `git grep "FC-04[5-9]" origin/main` (ff4bd45) finds nothing. The only open PR is this run's #2162. The highest ID in use before this run was FC-044.

The matrices name no run note and no note slug. They cite only durable names: RH5110, SHARED-ORDER-003/004, `ReplaceNodes`, and `OrderingMoveSafety`, which `rg` confirms exists in `src/Reihitsu.Core/OrderingMoveSafety.cs`.

### Policy owners
_N/A — catalog entries only; `rg -l "failure-classes|FailureClass" tests src scripts` finds no code that parses the catalog._

### Production diff size
_N/A._

### Deleted special cases
_N/A._

### Disputed tests or scope
1. **The cost matrix and the general cell rule.** The general rule of *Class matrices* (LF and CRLF, a second application) does not fit cost cells. The cost matrix therefore states its own "A cell holds when" sentence, as other matrices do. The preamble's general rule still applies on its face; it is harmless here, but a reader may find it odd.
2. **The new `## Cost` section.** FC-046 goes in a new section rather than *Guards and predicates*, because no existing section is about cost. The spec author offered either placement.

### Architecture findings
_None._

### Follow-up candidates
_None._

## Whole run

- Commit 03343b5 holds the process edits: 9 files, about 80 lines added.
- Lane: every changed path is under `squad/` or `sdd/` Markdown. No C# or build file changed.
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282` (`SquadNoteReferenceTests` included). It ran before a wording-only change to the test-implementer line, and again on the final tree with the same result (282 passed, 0 failed).

## Follow-up

Commit c7dea58 carries the lead's decision on item 3 (`00-lead.md`, rows 10–14). It adds one sentence to `squad/lead.md` section 1, step 4: the lane picked there is provisional, the intake check runs after the claim, and a result that changes an issue's lane is handled by section 3, either by widening or by a split asked as escalation 8. Items 1, 2, 4, 5, and 6 stand as written. `scripts/test.sh --project architecture`: 282 passed, 0 failed.
