Role: auditor
Commit: 5c1510c9f8c165bf85175ec9602266a6e2d1101f
Verdict: findings

My prompt named the decisions that settle the previous audit (25 to 30) as the measure of the repair. It carried no intended fix, suspected cause, or hoped-for verdict beyond that. This audit covers the architecture-finding repair only: `git diff d06d9c1 HEAD -- . ':(exclude)sdd/work'`, 5 Markdown files, +17/−17. The one finding below is in process Markdown and cannot reach compiled behavior, diagnostics, or rule metadata. The verdict is still `findings`, not `pass, text cleanup`, because #14 is the third audit finding of one class (#7, #13, #14). `findings.md` (*A repeated class is an architecture signal*) makes it the lead's decision, so this audit does not pass it as cleanup.

## thoenissen/Reihitsu#2157

### Scope
Repair delta against `d06d9c1`. See *Whole run*.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1–6 | closed | Closed in `11`. The repair changes their text only where #12 repeats #1 (below). |
| 12 | closed | `lead.md` §3 states the gate once: "a repository script runs its input, or … its goal is text — what a spec, a documentation page, the wording of a diagnostic or a code fix, or a tooling file says". The outcome bullet ("A text goal already holds"), escalation 4 in `maintainer.md` ("its text goal"), and the change doc's intake bullet and decision section use the same term. `rg "about text\|specs, documentation, or tooling"` over `squad`, `sdd`, `.claude`, `AGENTS.md`, and `CLAUDE.md` (excluding `sdd/work` and `squad/notes`) finds no hit. The enumeration is under *Guard scope*. Every member has an owner of its premise. |
| Hint 1 (`11`) | closed | The close paragraph now applies to "one of the three close questions above". It says that a close answer under *Not reproduced* (§4) is not one of them and keeps its characterization test and `Refs #<N>`. That matches §4 *Not reproduced* (line 113). The three bullets that ask to close are: tests pin it, a text goal holds, and the goal contradicts a change doc. |
| Hint 2 (`11`) | closed | `implementer.md` step 5 now says that the architecture run checks that every named owner exists (`SpecConsistencyTests.EveryCodeOwnerNamesAnExistingType`, "Spec code owners must name existing production types") and that the index row matches the header (`SpecStructureTests.SpecIndexListsEverySpecWithItsHeader`). It also says the run does not check that a new type is named. I read both tests in `tests/Reihitsu.ArchitectureTests/Sdd/`. The change doc's implementer line says the same. |

### Findings
_None for this issue._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether an issue gets an intake check | `lead.md` §3 gate: a script runs its input, or its goal is text (spec, documentation page, wording of a diagnostic or code fix, tooling file) | the no-check sentence ("Every other issue … Its lane runs the skeptic"); `lanes.md` (skeptic in tests, bug fix, behavior change; none in docs, wording, tooling); escalation 4; the change doc's intake bullet and decision section | Agree. Enumerated: formatter output and CLI behavior go through `format.sh`; a diagnostic with a fix goes through `apply-fix.sh`; a diagnostic without a fix gets no check, and its bug-fix, behavior-change, or tests lane runs the skeptic. A spec or documentation goal is read. A wording goal is read, which is decision 30; without it, the wording lane's premise would have no owner. A tooling goal is read, and that includes the case `11` #12 named (`lane-check.sh` classifying a path), which is also a script that runs its input. No docs-, wording-, or tooling-lane issue falls into the no-check case. | holds |
| A close answer drops the issue | `lead.md` §3 close paragraph: "one of the three close questions above" | `lead.md` §4 *Not reproduced* (characterization test, `Refs`); `github.md` PR close call | Agree | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Intake gate | `squad/lead.md:44` is the only statement. `squad/lead.md:49` and `squad/maintainer.md:37` use the term "text goal". `squad/roles/test-implementer.md:28` covers only the role's own side. The change doc lines 13, 17, and 79–81 record the change. | one owner |
| What the architecture run checks for owners | `squad/roles/implementer.md` step 5 is the only statement. The change doc records it. | one owner |

### Assertion adequacy
_N/A — the repair adds and changes no test._ The architecture run (282/282, in `12` and `13`) covers the Markdown link and run-note guards. I did not re-run it, because no finding turns on it.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The repair settles decision 26's structure: one gate wording, with the other places pointing to its term.

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Scope
Repair delta against `d06d9c1`. See *Whole run*.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 7–10 | closed | Closed in `11`. #13 repeated #7, and #11 repeated #10. |
| 11 | closed | The matrix preamble now limits the matrix to the fixes the scope statement of `ordering-move-safety.md` names. That statement lists the member fixes RH7102, RH7103, and RH7109 and the accessor fixes RH7107 and RH7108. The `Fix` axis points to it instead of listing IDs. A fix that reorders larger units takes its cells from its own spec, and RH7309 takes them from RH7309-005 to RH7309-007, also when a change touches only `OrderingMoveSafety`. This refuses by the cause, the unit the fix moves, as decision 25 settles. The counterexample of `11` (a lone `#pragma warning` between blocks `B` and `C` in `A B C D` → `B A D C`) now takes its expected output from RH7309-005, which refuses the fix. The missing `Place` member (code between blocks that no block is moved across) is RH7309-005's own span. The third `Place` member now uses SHARED-ORDER-008's own wording, "in the reordered body in front of the moved fields". Both members that `11` listed hold. The enumeration is under *Guard scope*. |
| 13 | closed | The member #13 listed now holds: for `int x = 1;` (an identity conversion where own type = converted type), the row no longer says the types differ. The row fails on members #13 did not list, reported as #14. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 14 | low | `squad/failure-classes.md` FC-045 row (line 42); the change doc's FC-045 sentence (line 43) | FC-003, FC-045 | #13 | PR-introduced | **The row draws the line by the kind of conversion, and the matrix draws it by type equality. The two lines disagree at identity conversions between distinct types.** The row says the two types "differ wherever an implicit conversion other than an identity conversion applies — for example where `object` or `dynamic` stands on one side". Decision 27 adds that "the identity cell stays the boundary". C# has identity conversions between types that are not the same type. Roslyn 5.12 (`GetTypeInfo` and `GetConversion`, checked in a throwaway console project outside the repository) shows this for four inputs. `dynamic d = new object();` gives own `object`, converted `dynamic`, `IsIdentity = true`. `object o2 = dd;` with `dd` dynamic gives own `dynamic`, converted `object`, identity. `(int a, int b) t = v;` with `v` typed `(int x, int y)` gives two different tuple types, identity. `List<dynamic> l = new List<object>();` gives `List<object>` against `List<dynamic>`, identity. In all four, `SymbolEqualityComparer.Default.Equals(Type, ConvertedType)` is `false`. The matrix (unchanged) requires the cells own `object` → converted `dynamic` and own `dynamic` → converted `object`, because the types differ there. Its boundary is "where the converted type is the own type", not identity. The row therefore implies that a rule reading the converted type agrees with the own type exactly where the matrix requires a differing cell. The row's own example ("`object` or `dynamic` on one side") includes those identity conversions. The members that hold: boxing (`object o = 1;`), implicit dynamic (`int i = d;`), numeric (`long n = i;`, which Roslyn reports as non-identity with differing types), no own type (`null`, a lambda without a natural type), and the same-type identity boundary (`int x = 1;`, where the types are equal). | Refuse by the cause the matrix already uses, type inequality, and drop the conversion kind from the row. For example: "…; the two differ wherever the converted type is not the own type — also at an identity conversion, such as `object` to `dynamic` or between tuple types whose element names differ — or where the expression has no type of its own, such as the `null` literal; a rule tested at one of them misses the others". Alternatively, the row can name the failure only and point to the matrix *Converted type and declared type* for where the types differ (see *Architecture findings*). Change the change doc's sentence to match. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which ordering fixes take directive cells from SHARED-ORDER | the matrix preamble ("as the scope statement … names them") and the `Fix` axis | the scope statement of `ordering-move-safety.md` (line 10); SHARED-ORDER-008 line 690 ("A member reordering fix — RH7102, RH7103, RH7109, or RH7309"); RH7309-005 | Agree. Every code fix that consumes the ordering helpers (`rg` for `OrderingMoveSafety`, `OrderingDeclarationUtilities`, `AccessorOrderingUtilities`, and `TypeMemberOrderingCodeFixProviderBase` in `src/Reihitsu.Analyzer.CodeFixes`) falls into exactly one bucket. RH7102, RH7103, RH7109, RH7107, and RH7108 are in the scope statement. RH7309 goes through `RegionBlockLayout`, reorders larger units, and is named. SHARED-ORDER-008 calls RH7309 a member fix too, but the preamble names it and resolves "as that scope statement names them" without ambiguity. The using-directive fixes (RH7201 to RH7207, `UsingDirectiveOrderingSafety`) and the modifier fixes (RH7105, RH7106) use none of these helpers and are not in the scope statement. They were outside the matrix before the repair, and they still are. | holds |
| A directive cell holds, member fix, third `Place` | "in the reordered body in front of the moved fields" | SHARED-ORDER-008 item *In the reordered body, in front of the moved fields* | Same wording and anchor. For a single-stretch member move, 008 makes it the body in front of the crossed span. | holds |
| Own type and converted type differ | FC-045 row: a non-identity implicit conversion | the matrix: the types are unequal, and the boundary is "converted type is the own type" | Disagree at identity conversions between distinct types | finding #14 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Expected outputs of an ordering move | `sdd/specs/shared/ordering-move-safety.md` for the five fixes of its scope statement, and `sdd/specs/analyzer/RH7309.md` RH7309-005 to -007 for RH7309. `rg RH7309 squad` (excluding `squad/notes`) finds one hit, the matrix's boundary sentence. | one owner per fix; the matrix restates neither |
| Where own type and converted type differ | `squad/failure-classes.md:42` (FC-045 row), `squad/failure-classes.md:168–177` (the matrix), and the change doc line 43 | the boundary is stated in three places, and the row disagrees with the matrix: finding #14 and *Architecture findings* |

FC IDs: the repair adds, renumbers, and removes no ID.

### Assertion adequacy
_N/A — no test._ A matrix's cell rule and a catalog row are what later runs derive tests from. #14 is a weakness in the row. The matrix's cells are unchanged and correct.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
**Where an expression's own type and its converted type differ is stated in more than one place, and the statements drift.** The FC-045 catalog row, the matrix *Converted type and declared type*, and the change doc's FC-045 sentence each state where the two types differ. The matrix states it by type equality. The row has now been worded three times: "object/dynamic" in #7, "every implicit conversion" in #13, and "other than an identity conversion" in #14. Each wording disagreed with the matrix on a member that the previous enumeration did not list. The places are `squad/failure-classes.md` line 42 against lines 168–177, and the change doc line 43. The input that shows the disagreement is `dynamic d = new object();` (own `object`, converted `dynamic`, identity conversion). This is the third finding of one class in the run, so `findings.md` makes it an architecture finding for the lead, not a repair round.

### Hints
- The preamble points RH7309 to "RH7309-005 to RH7309-007" for its directive cells. Only RH7309-005 states directive refusals: it pulls in SHARED-ORDER-008 and -011. RH7309-006 covers initializers, layout, and comments, and RH7309-007 covers line endings. The pointer is wider than the directive cells need, but it yields no wrong cell. Decision 25 took this range.

### Follow-up candidates
_None._

## Whole run

### Scope
- Head `5c1510c9f8c165bf85175ec9602266a6e2d1101f` (`git rev-parse HEAD`). The working tree was clean before this handover.
- `origin/main` `ff4bd4588eb2a99df5f4aa9c1a29ed5ae9c4059b` (from the prompt) is an ancestor of HEAD (`git merge-base --is-ancestor`).
- Repair delta against `d06d9c1`. The non-work changes are `d3c3c2c` (`squad/failure-classes.md`, `squad/lead.md`, `squad/maintainer.md`, `squad/roles/implementer.md`) and `eaa7f60` (the change doc). This matches `12-implementer.md` and `13-spec-author.md`. The other commits touch only `sdd/work/`. The scope did not grow, and the repair changes no spec, so the repair delta covers it fully.
- `scripts/lane-check.sh tooling --base ff4bd45`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Decision 25 holds (#11 closed), and so does decision 26 (#12 closed). Decision 27 is carried out as worded: the #13 member is closed. Its wording "the identity cell stays the boundary" is the source of #14. Decision 28 holds (both hints closed). Decision 29 is round accounting, with nothing to audit. Decision 30 holds: the wording goal is in the gate, and *Guard scope* shows it is needed.
- `14-spec-checker.md` found the change doc consistent with the diff. I confirm that, apart from #14, which the change doc repeats from the row.
- The added lines contain no `TODO`, no `#<digits>`, and no run-note slug (`grep` of the `+` lines). The new link `../sdd/specs/shared/ordering-move-safety.md` resolves.

### Failure classes dismissed
FC-001, FC-002, FC-004 to FC-016, FC-018 to FC-044, and FC-046 are dismissed because no production, test, or build file changed. FC-037 is dismissed because no `.cs` file is in the diff. I applied three classes to process text by analogy. FC-003 and FC-045: the boundary of the converted-type matrix (#14). FC-016: the intake gate's member enumeration, which holds. FC-017 and FC-020: the directive matrix's source of cells, which holds.

### Commands run
`git rev-parse HEAD`, `git merge-base --is-ancestor`, `git log`, `git diff`, `git show --stat`, and `scripts/lane-check.sh tooling --base ff4bd45`. I ran `rg` and `grep` over `squad/`, `sdd/`, `.claude/`, `src/Reihitsu.Analyzer.CodeFixes`, and `tests/Reihitsu.ArchitectureTests/Sdd/`. I read the scope statement of `ordering-move-safety.md`, the items of SHARED-ORDER-008 and -011, and RH7309-004 to -007. I ran one throwaway console project in `/tmp`, outside the repository and since deleted. It referenced `Microsoft.CodeAnalysis.CSharp` 5.12.0 from the local package cache and printed `GetTypeInfo` and `GetConversion` for the five initializers quoted in #14 and for `long n = i;`. Its only compile error was CS1980 (no `DynamicAttribute` reference for a `dynamic` parameter in the reduced reference set), which does not touch the conversions. No repository test was re-run.
