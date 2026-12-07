Role: auditor
Commit: d06d9c115de27b7859b07ffda57c253c4eb3b6d0
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. This audit covers the repair only: `git diff 41221ca HEAD -- . ':(exclude)sdd/work'`, 10 Markdown files, +62/−41. Every finding below is in process Markdown and cannot reach compiled behavior, diagnostics, or rule metadata. The verdict is still `findings`, not `pass, text cleanup`. Finding #11 is a wrong expected-output rule in a catalog matrix that later runs derive tests from, and it needs a choice, either a new source of cells or the removal of RH7309 from the matrix.

## thoenissen/Reihitsu#2157

### Scope
Repair delta against `41221ca`. See *Whole run*.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | (a) `lead.md` §3 now scopes the check to "where a repository script runs the issue's input or the issue is about text". A rule without a code fix gets no check, the lead records that, and the premise stays with the skeptic. (b) There is a new outcome for a spec, documentation, or tooling goal that already holds, asked as a close question. Escalation 4 names it. Both listed members now have a path. The gate's wording opens a gap for a member #1 did not list, reported as #12. |
| 2 | closed | `lead.md` §3: the intake pass writes the reproduction alone, then "the lane runs in its order from its first role, and the test implementer runs again at its place". `test-implementer.md` *Inputs* says the pass has no handover and writes no matrix, and that the second pass runs after the skeptic. *The test matrix* points to it. This agrees with the order in `lanes.md` (skeptic before test implementer) and with the bug-fix lane row. |
| 3 | closed | `maintainer.md` line 26 is the one statement of **resolved**. Spec-checker check 6 and auditor check 10 point to it without restating it. `lead.md` §5 and `sdd/README.md` point to the answered-pattern paragraph. See *Policy ownership*. |
| 4 | closed | `implementer.md` step 5 names the index row and *Keeping specs true*, and says to run the architecture project with step 7. That project is part of the default run (`scripts/README.md`), so step 7's exclusion sentence does not contradict it. `SpecStructureTests.SpecIndexListsEverySpecWithItsHeader` and `SpecConsistencyTests.EveryCodeOwnerNamesAnExistingType` exist. |
| 5 | closed | `sdd/README.md` line 116: "such a question too" now follows the question sentences directly. |
| 6 | closed | The change doc names both existing cases of escalation 4 and the three intake close questions. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 12 | low | `squad/lead.md` §3 *Intake check*, first sentence and the sentence "Where no script runs the input …"; the same sentence in the change doc's intake bullet | FC-016, by analogy | #1 | PR-introduced | The class is the same as #1: the surface the issue names × the result on `main`. #1 did not list the member *a tooling issue about how a script or tool behaves*. The repair's gate admits an issue only "where a repository script runs the issue's input or the issue is about text". The next sentence, the new outcome, and escalation 4 all say "specs, documentation, or tooling". Example: a tooling-lane issue saying `scripts/lane-check.sh` classifies some path wrongly. It is not text, which the lane-check table keeps apart from tooling, and §3 names no script for it (`format.sh`, `apply-fix.sh` only). One reading gives it "no intake check, and the premise stays with the skeptic". But the tooling lane runs no skeptic (`lanes.md`), so its premise has no owner. The other reading checks it by reading files, as the next sentence says. The text does not choose between them. The members that hold: formatter output, CLI behavior, a diagnostic with a fix, a rule without a fix in a lane that runs the skeptic, and a spec or documentation goal. | Use the same words in the gate as in the next sentence, "or the issue is about specs, documentation, or tooling", in `lead.md` and in the change doc. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether an issue gets an intake check | `lead.md` §3 gate: "a repository script runs the input or the issue is about text" | `lead.md` §3 "for an issue about specs, documentation, or tooling, read the files"; new outcome bullet; `maintainer.md` escalation 4; `lanes.md` (no skeptic in tooling) | "text" against "specs, documentation, or tooling". A non-text tooling issue falls to a skeptic that its lane does not run | finding #12 |
| A bug that does not show: who runs and when | `lead.md` §3 last bullet | `test-implementer.md` *Inputs*, *The test matrix*; `lanes.md` order; `lead.md` §4 table | Agree | holds |
| An output question is resolved | `maintainer.md` line 26 | line 13 (*in question*), line 24 (answered pattern), the auditor sentence at line 28, spec-checker check 6, auditor check 10, `lead.md` §4 table and §5 | Agree. Line 26 is defined as "no longer in question", so it cannot drift from line 13 | holds |
| A close answer at intake | `lead.md` §3 paragraph after the bullets | `github.md` PR row (`-f state=closed`); `lead.md` §4 *Not reproduced* | Agree for the three intake close questions. See *Hints* | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| When an output question is resolved | `rg -n "covered by a maintainer answer\|maintainer answer (covers\|already covers)\|answered pattern\|stated reason\|exactly one output\|is resolved\|resolved output\|Maintainer answers" squad sdd .claude AGENTS.md CLAUDE.md` (excluding `sdd/work`, `squad/notes`): definition only in `squad/maintainer.md:13,24,26`. Pointers in `squad/roles/spec-checker.md:28`, `squad/roles/auditor.md:41`, `squad/lead.md:92,131,136,194`, and `sdd/README.md:116`. Line 22 ("unless a maintainer answer already covers them", wording lane) predates the run and uses the same definition | one owner; the architecture finding of `07` is repaired |
| Intake check | `squad/lead.md:44-54` (sole statement); `squad/maintainer.md:37` (escalation 4 points); `squad/roles/test-implementer.md:28` (that role's side only); change doc | one owner; content gap #12 |
| Calls that close a pull request | `squad/github.md:27`, the one table of calls | one owner |
| Expected outputs of an ordering move | `sdd/specs/shared/ordering-move-safety.md` (RH7102, RH7103, RH7109, RH7107, RH7108; 007/008/011 for RH7309); `sdd/specs/analyzer/RH7309.md` RH7309-005 to RH7309-007 (RH7309) | the matrix cites only the first; finding #11 |

### Assertion adequacy
_N/A — the repair adds and changes no test._ The repair's architecture runs (282/282, in `08`, `09`, and `10`) cover the Markdown link and run-note guards. I did not re-run them because no finding turns on them. `grep` of the added lines for `TODO`, `#<digits>`, and run-note slugs found nothing.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The structure `07` named (one rule in four places) is repaired: `maintainer.md` holds it, and the checks point to it.

### Hints
- The close paragraph in `lead.md` §3 says "nothing of the run was written for it yet". That is true for the three intake close questions. *Not reproduced* (§4) also offers "accept the behavior and close the issue", after a characterization test was written. A reader may apply the §3 paragraph there and close the draft PR, dropping the test that *Not reproduced* keeps. Naming "the three intake close questions" in that sentence would remove the reading.
- `implementer.md` step 5 says that `scripts/test.sh --project architecture` "checks both". It checks that every named owner exists and that the index matches the header. It cannot see a new type that nobody named. The step itself still demands the naming, so the run's purpose holds.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Scope
Repair delta against `41221ca`. See *Whole run*.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 7 | closed | (a) The axes are now own type × converted type, so each cell fixes both types. (b) "None" is an own type, with the `null` literal and a lambda without a natural type as examples. (c) The row now names more than `object`/`dynamic`; its new wording is #13. I traced the cells against C#: `object`→`dynamic` (`dynamic d = new object();`), `dynamic`→another type (`int i = d;`, implicit dynamic conversion), another→`object`/`dynamic` (boxing), `int`→`long`, and none→each converted type (`object o = null;`, `string s = null;`) all compile. `object`→another type has no implicit conversion and is left out, as the text says. |
| 8 | closed | The trigger is now a change to a walk, a recursion, a comparison of node pairs, or a per-node call of a recursive API. "Holder" is gone. The bound is "no faster than the code it replaces, never quadratically or worse", so an O(n log n) sort passes. The FC-046 row agrees. The deep-end clause names CS8078. |
| 9 | closed | The cell rule now reads "the formatter keeps the token's column in analyzer-clean code unless P11 calls the rewrite intended". The P11 anchor resolves. |
| 10 | closed | Every member #10 listed holds now. A balanced conditional pair in a member fix's span is refused (008). The same pair keeps an accessor move (006). `#pragma warning`/`#nullable` pairs are covered (011/006). Lone `#line`/`#error`/`#warning` are covered (005/006). A directive in the crossed span is covered (`Place`). The member the enumeration missed, RH7309, fails and is reported as #11. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 11 | medium | `squad/failure-classes.md` matrix *A directive in the span an ordering fix moves* (`Fix` axis, `Place` axis, cell rule); the change doc's matching bullet | FC-017, FC-020, by analogy | #10 | PR-introduced | **For RH7309, the cell rule cites requirements that do not apply and omits the one that does.** The matrix puts RH7309 among the member fixes and derives every cell from SHARED-ORDER-003/004/005/006/008/011 "for the cell's fix". But `ordering-move-safety.md` applies 003 to 006 only to RH7102, RH7103, RH7109, RH7107, and RH7108. It says only "SHARED-ORDER-007, SHARED-ORDER-008, and SHARED-ORDER-011 also apply to the RH7309 fix", and it lists region reordering under *Non-goals*. RH7309's directive refusals are RH7309-005, which inspects "a region block, or the code between two consecutive region blocks", whether or not a block is moved across that code. `RH7309RegionsShouldFollowCategoryOrderCodeFixProvider.CanReorderSafely` checks every block and every gap the same way. **Counterexample in an enumerated cell:** RH7309, blocks `A B C D` reordered to `B A D C`, with instance fields in `C`. A lone `#pragma warning disable CS0168` stands in the code between `B` and `C`. Cell: `Fix` member; `Directive` lone `#pragma warning`; `Place` "in the reordered body in front of the spans" (008's third place, which for RH7309 includes code between stretches). The cited requirements refuse nothing there: 005/006 inspect only the spans, 008 concerns conditional directives only, and 011's *Nothing open in front* means, for RH7309, the text in front of the first block. So the cell rule expects the fix offered. RH7309-005 refuses it. A test written from the matrix asserts the wrong output. **A missing member of `Place`:** a block, or code between blocks, that no block is moved across, for example `C` in `A B C` → `B A C`. RH7309-005 refuses a lone directive there and keeps a conditional pair unless it stands in front of the reordered fields. The axis names that place only for instance-field reorders, and as "in front of the spans", which 008 says is not the test ("whether a directive stands in front of that member decides, not whether it stands in front of the first position of the spans"). The members that hold: RH7102, RH7103, RH7109, RH7107, and RH7108 in every cell, and RH7309's conditional cells in its moved and crossed spans (008 applies). `07` itself grouped RH7309 with the member fixes in #10's suggested change. | Either take RH7309 out of the `Fix` axis and name RH7309-005 to RH7309-007 as the source of its cells, or keep it and derive its cells from RH7309-005 with SHARED-ORDER-008 and -011, adding its `Place` member "a block, or code between two blocks, that no block is moved across". Change the change doc's bullet to match. |
| 13 | low | `squad/failure-classes.md` FC-045 row; the change doc's FC-045 sentence | – | #7 | PR-introduced | "The two differ at every implicit conversion" is literally false. An identity conversion is an implicit conversion (`int x = 1;`), and there the converted type is the own type, which is exactly the matrix's boundary cell. The row and the matrix therefore disagree on the boundary. | "the two differ wherever an expression is converted implicitly to another type, or has no type of its own — for example …". |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A directive cell holds | SHARED-ORDER-003/004/005/006/008/011 for the cell's fix | the ordering spec's scope statement; RH7309-005; `CanReorderSafely` (every block and every gap) | Agree for five fixes; disagree for RH7309 outside its moved and crossed spans | finding #11 |
| A converted-type cell is required | own type ≠ converted type, reached by compiling input | FC-045 row ("every implicit conversion") | The matrix's boundary cell is an implicit (identity) conversion | finding #13 |
| The cost matrix applies | change to a walk, recursion, pair comparison, per-node recursive call | preamble ("states the change it applies to"); `test-implementer.md` sizing line | Agree | holds |
| The cost cell holds | time against replaced code, never quadratic; no stack exhaustion; deep end below CS8078 | FC-046 row | Agree. The general LF/CRLF cell rule is left as decision 24 settles | holds |

### Policy ownership
See the *Expected outputs of an ordering move* row under #2157. FC IDs: no new, renumbered, or removed ID in the repair.

### Assertion adequacy
_N/A — no test._ Each matrix's cell rule is the assertion for later runs. #11 and #13 are weaknesses in them.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ #11 is a single matrix's cell rule naming the wrong owner for one fix. It is not two components deciding one thing.

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

### Scope
- Head `d06d9c115de27b7859b07ffda57c253c4eb3b6d0`, confirmed with `git rev-parse HEAD`. The working tree was clean before this handover.
- `origin/main` `ff4bd4588eb2a99df5f4aa9c1a29ed5ae9c4059b` (from the prompt) is an ancestor of HEAD (`git merge-base --is-ancestor`).
- Repair delta against `41221ca`. The changed files are `sdd/README.md`, the change doc, `squad/failure-classes.md`, `squad/github.md`, `squad/lead.md`, `squad/maintainer.md`, and `squad/roles/{auditor,implementer,spec-checker,test-implementer}.md`. This matches `08-implementer.md` (44ddb8e, 9 files) and `09-spec-author.md` (c025518, and the follow-up bbdefc4). `10-spec-checker.md`'s one finding (FC-045/FC-046 row edits unlisted in the change doc) is closed by bbdefc4. The scope did not grow beyond the worklist. `squad/github.md` is new to the run (decision 23). It is one table row in the file that `lead.md` makes the only route, so I audited it as part of the repair.
- `scripts/lane-check.sh tooling --base ff4bd45`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Decisions 18 to 24 are followed. Decision 19: gate, no-check path, and text close question (wording gap #12). Decision 20: the reproduction-only pass. Decision 21: one statement in `maintainer.md`. Decision 22: the *audits* origin line. Decision 23: `github.md` close call. Decision 24: the general cell rule left as is, not re-audited.
- Lead notes of `07`: 1 (close → claim) is addressed in `lead.md` §3; 2 (`csharp` blocks) in `lead.md` §8 step 6 (*Before*/*After* exist in `sdd/asking-the-maintainer.md` lines 37–38); 3 goes to the PR body (decision 18); 4 (parser limit) is in the cost matrix; 5 is in the *audits* origin line.

### Failure classes dismissed
The same as `07`, unchanged for the repair. FC-001, FC-002, FC-005 to FC-014, FC-018 to FC-030, FC-032 to FC-036, and FC-038 to FC-044 are dismissed because no production, test, or build file changed. FC-037 is dismissed because no `.cs` file is in the diff. Applied by analogy to process text: FC-016 (#12), FC-017 and FC-020 (#11), FC-003 (the FC-045 boundary, #13).

### Commands run
`git rev-parse HEAD`, `git merge-base --is-ancestor`, `git log`, `git diff` (plain and `--word-diff`), `scripts/lane-check.sh tooling --base ff4bd45`. `rg`/`grep` over `squad/`, `sdd/`, `.claude/`, `scripts/README.md`, `tests/Reihitsu.ArchitectureTests/Sdd/`, and `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7309RegionsShouldFollowCategoryOrderCodeFixProvider.cs`. I read `sdd/specs/shared/ordering-move-safety.md` (003–006, 008, 011, scope) and `sdd/specs/analyzer/RH7309.md` (RH7309-005). No test was re-run.
