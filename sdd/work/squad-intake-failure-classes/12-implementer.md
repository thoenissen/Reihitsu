Role: implementer
Commit: d3c3c2c
Verdict: #2157: tests pass; #2158: tests pass

These are the architecture-finding repairs of `11-auditor.md`, decisions 25 to 28 in `00-lead.md`. They are not a repair round (decision 29). My prompt carried no intended fix or verdict beyond those binding decisions. I re-derived each repair from the files, from `sdd/specs/shared/ordering-move-safety.md` (scope statement, SHARED-ORDER-008), and from `sdd/specs/analyzer/RH7309.md` (RH7309-005 to RH7309-007). Commit d3c3c2c holds all of them and changes four process Markdown files, +9/−9. I did not edit the change doc.

## thoenissen/Reihitsu#2157

### Changes
| Item | File | Repair | Decision |
|---|---|---|---|
| #12 (repeats #1): the intake gate's wording | `squad/lead.md` §3 *Intake check* | The gate is now stated once. An issue is checked when a repository script runs its input, or when its goal is text: what a spec, a documentation page, the wording of a diagnostic or a code fix, or a tooling file says. A text goal is read in the files it names on `main`. Every other issue has an input that no script runs, such as a diagnostic of a rule without a code fix. It gets no intake check, `00-lead.md` records that, and its lane runs the skeptic, which keeps the premise check. The outcome bullet now reads "A text goal already holds on `main`", which points back to the gate's definition instead of repeating a second list. | 26 |
| #12: escalation 4 | `squad/maintainer.md` escalation 4 | "its goal for specs, documentation, or tooling" became "its text goal", the term §3 defines. | 26 |
| Hint 1: the close paragraph vs *Not reproduced* | `squad/lead.md` §3, paragraph after the bullets | The paragraph now applies to "one of the three close questions above". It adds: "A close answer under *Not reproduced* (section 4) is not one of them: that issue keeps its characterization test and its `Refs #<N>` line." | 28 |
| Hint 2: implementer step 5 "checks both" | `squad/roles/implementer.md` step 5 | The step now says the architecture run checks that every named owner exists (`SpecConsistencyTests.EveryCodeOwnerNamesAnExistingType`) and that the index row matches the spec's header (`SpecStructureTests.SpecIndexListsEverySpecWithItsHeader`). It also says the run does not check that a new type is named at all. I verified both test names in `tests/Reihitsu.ArchitectureTests/Sdd/`. | 28 |

**Why the gate also names wording.** Decision 26 names "spec, documentation, or tooling text". Its stated goal is that the no-check case covers only an input no script runs, in a lane that runs a skeptic. The wording lane also runs no skeptic (`squad/lanes.md`). The goal of a wording issue is what a diagnostic or a code fix says, which lives partly in `.resx` files. That is neither spec nor documentation, so a wording issue would have fallen into the no-check case with no premise owner. That is the same gap as #12. I added "the wording of a diagnostic or a code fix" to the text goal, so the no-check case keeps only issues whose lanes run the skeptic: bug fix, behavior change, and tests. The lead decides whether to keep this.

### Policy owners
- Intake gate: `rg -n "about text|specs, documentation, or tooling" squad sdd/README.md .claude` (excluding `squad/notes`) found no hit after the repair. `squad/lead.md` §3 is the only statement. `squad/maintainer.md` escalation 4 and `squad/roles/test-implementer.md` *Inputs* refer to it. The change doc still carries the old wording; see *Whole run*.
- What the architecture run checks: stated only in `implementer.md` step 5.

### Production diff size
_N/A — process Markdown only._

### Deleted special cases
_N/A._

### Disputed tests or scope
- The gate names wording as well as the three kinds of text decision 26 lists (above).

### Architecture findings
_None new._ Decision 26 is repaired: one wording, with no premise left without an owner.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changes
| Item | File | Repair | Decision |
|---|---|---|---|
| #11 (repeats #10): the directive matrix vs RH7309 | `squad/failure-classes.md`, matrix *A directive in the span an ordering fix moves* | **Refused by the cause, stated once at the end of the matrix's preamble.** The matrix covers the fixes that move one declaration in front of an earlier sibling, as the scope statement of `ordering-move-safety.md` names them, and their directive guards are that spec's. A fix that reorders larger units states its directive refusals in its own spec and takes its cells from there, also when a change touches only `OrderingMoveSafety`. RH7309, which reorders region blocks, takes its cells from RH7309-005 to RH7309-007. The cause is the unit the fix moves, not a list of cells. The `Fix` axis no longer lists rule IDs. It reads "a member reordering fix; an accessor reordering fix — as that scope statement names them", so the spec's scope statement remains the only list of the fixes. The third `Place` member now uses SHARED-ORDER-008's own name, "in the reordered body in front of the moved fields", instead of "in front of the spans". 008 itself says that the first position of the spans does not decide. | 25 |
| #13 (repeats #7): the FC-045 row vs its boundary cell | `squad/failure-classes.md` FC-045 row | "the two differ at every implicit conversion" became "the two differ wherever an implicit conversion other than an identity conversion applies". The identity cell remains the matrix's boundary (FC-003), so the row and the matrix now agree. | 27 |

### Policy owners
- Expected outputs of an ordering move: `rg -n "RH7309" squad .claude` (excluding `squad/notes`) has one hit, the boundary sentence. The fixes are listed only in the spec's scope statement. RH7309's directive refusals are stated only in `RH7309.md`. The matrix restates neither of them.
- `OrderingMoveSafety` consumers (`rg "OrderingMoveSafety\." src`): `TypeMemberOrderingCodeFixProviderBase`, `RH7309RegionsShouldFollowCategoryOrderCodeFixProvider`, `AccessorOrderingUtilities`, and `OrderingDeclarationUtilities`. A change to it therefore reaches RH7309. That is why the boundary sentence says "also when a change touches only `OrderingMoveSafety`".

### Production diff size
_N/A._

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None new._

### Follow-up candidates
_None._

## Whole run

- Commit d3c3c2c changes `squad/failure-classes.md`, `squad/lead.md`, `squad/maintainer.md`, and `squad/roles/implementer.md`.
- No run note or run-note slug was added.
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

### For the spec author (change doc amendment)
`sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` now needs to say:
1. **Intake gate (decision 26).** An issue is checked when a script runs its input, or when its goal is text: a spec, a documentation page, the wording of a diagnostic or a code fix, or a tooling file, read on `main`. Every other issue has an input no script runs. It gets no intake check, and its lane runs the skeptic, which keeps the premise. The intake bullet's "where a repository script runs the issue's input or the issue is about text" and the outcome "specs, documentation, or tooling" need the same wording. So does the heading *The intake check runs only where a script runs the input*.
2. **Close answers (decision 28).** Closing drops an issue from the run only for the three intake close questions. A close answer under *Not reproduced* keeps the characterization test and the `Refs` line.
3. **Directive matrix (decision 25).** The matrix covers only the fixes that move one declaration in front of an earlier sibling, as the shared ordering spec's scope statement names them. RH7309 takes its directive cells from RH7309-005 to RH7309-007, also for a change only to `OrderingMoveSafety`. The `Fix` axis now points to the scope statement instead of listing IDs. Any change-doc bullet that lists RH7309 among the matrix's fixes needs to change.
4. **FC-045 row (decision 27).** The types differ wherever an implicit conversion other than an identity conversion applies. The identity cell is the boundary.
5. **Implementer step 5 (decision 28).** If the change doc describes what the architecture run checks, it should say the run checks that named owners exist and that the index row matches the header, not that a new type is named.
