Role: auditor
Commit: f4024c8661c30c8bd8e950bfddee9665afb0fd72
Verdict: pass

My prompt named decisions 31 and 32 as the settlement of `15-auditor.md` and gave the diff range. It carried no intended fix, suspected cause, or hoped-for verdict beyond that. This audit covers the FC-045 architecture-finding repair only: `git diff 5c1510c f4024c8 -- . ':(exclude)sdd/work'`, 2 Markdown files, +6/−6. It confirms no finding.

## thoenissen/Reihitsu#2157

_N/A — the repair touches only #2158's text, and no line of it reaches the intake text of #2157. Previous findings #1–#6 and #12 were closed in `11` and `15`, and the repair does not touch them._

## thoenissen/Reihitsu#2158

### Scope
Repair delta against `5c1510c`. See *Whole run*.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 7–11, 13 | closed | Closed in `11` and `15`. The repair changes only the FC-045 row, the FC-045 matrix's cell rule, and the RH7309 pointer. It leaves the `Fix`, `Place`, and `Partner` axes of the directive matrix and the converted-type axes byte-identical, so the evidence of `15` still holds. |
| 14 | closed | Decision 31 holds in all three places. (1) The FC-045 row (`squad/failure-classes.md:42`) names only the failure: "reads an expression's converted type where its own type decides, or the reverse, and is tested only where the two agree or at one of the inputs where they differ". It points to the matrix through `#converted-type-and-declared-type`, which matches the heading at line 168. It names no conversion kind and no example types. (2) The matrix's cell rule (line 177) is now the one statement. The types differ wherever the converted type is not the same type as the own type, "also at an identity conversion between unequal types", and wherever the expression has no own type. The boundary is "the same type as the own type". This is type inequality, the cause `15` named, and not the conversion kind. (3) In the change doc, line 38 requires "every cell where the two types differ … plus the one boundary cell the matrix names" and says that it does not restate where the types differ. Line 43 names the failure and points to the matrix. Every member of #14's enumeration now holds against the one statement. `dynamic d = new object();`, `object o2 = dd;`, `(int a, int b) t = v;` with `v` typed `(int x, int y)`, and `List<dynamic> l = new List<object>();` are identity conversions with types that are not the same, so they are differing cells; the matrix names the first and third by example. Boxing `object o = 1;`, implicit dynamic `int i = d;`, numeric `long n = i;`, `null`, and a lambda without a natural type are differing cells. `int x = 1;` is the boundary. The Roslyn results that `15` recorded for these inputs are reused unchanged. |
| Hint (`15`, RH7309 pointer) | closed | Decision 32 holds. The catalog (line 203) and the change doc (line 41) both point to RH7309-005 alone. I checked that this narrowing is exact. RH7309-005 is the requirement titled "The fix is withheld when a directive would be moved across", and it pulls in SHARED-ORDER-008 and -011. `rg -i "directive\|#if\|#pragma\|#nullable"` over `sdd/specs/analyzer/RH7309.md` finds no hit from RH7309-006 (line 762) onward. So -006 (initializers, layout, comments, documentation) and -007 (line endings) state no directive refusal, and the narrowing drops no cell. `rg "RH7309-00[67]"` over `squad` and `sdd/changes/2026-12` finds no hit. |

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Where an expression's own type and its converted type differ | the cell rule under *Converted type and declared type* (`squad/failure-classes.md:177`) | the FC-045 row (line 42) and the change doc lines 38 and 43, which now only point to it; the matrix axes (lines 174–175) | One statement, and both counterparts point to it. Enumeration: same-type identity → boundary. Identity between unequal types (`object`↔`dynamic`, tuple names, `List<object>`→`List<dynamic>`) → differ. Boxing, implicit dynamic, numeric, nullable value (`int`→`int?`), constant (`byte b = 1;`), interpolated string to `FormattableString` → differ. No own type (`null`, lambda) → differ. `object` implicitly to an axis "another type" → left out as unreachable, which is still true (only `dynamic` is reachable from `object` implicitly, and the matrix names it). | holds |
| Which RH7309 requirement supplies directive cells | the directive matrix preamble (line 203) and the change doc line 41 | RH7309-005 to -007 in `sdd/specs/analyzer/RH7309.md` | Only -005 states directive refusals | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Where own type and converted type differ | `rg -n -i "identity conversion\|own type\|converted type"` over `squad`, `sdd/changes`, `sdd/README.md`, `sdd/policy.md`, `.claude`, `AGENTS.md`, `CLAUDE.md` (excluding `squad/notes`). In this run's text it finds `squad/failure-classes.md:177` as the statement, line 42 as a pointer, and the change doc lines 38 and 43 as pointers. Line 58 is in *Why* and records that the audit found `dynamic`; it states no boundary. The other hits are other change docs (RH1003 and others) about their own rules. | one owner |
| Directive cells of RH7309 | the catalog line 203 and the change doc line 41, both pointing to RH7309-005, which owns them | one owner |

The repair adds, renumbers, and removes no FC ID.

### Assertion adequacy
_N/A — the repair adds and changes no test._ The implementer and the spec author each ran the architecture project, 282/282, which covers the Markdown link and run-note guards. No finding turns on it, so I did not re-run it.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The structure that `15` reported (three statements of one boundary) is removed: one statement remains, and the other places point to it.

### Hints
- Nullable reference annotations are not named in the cell rule. `string? s = "a";` has the own type `string` and the converted type `string?`. By the language, and by Roslyn's `SymbolEqualityComparer.Default`, these are the same type, so the input is the boundary cell. Only a reader who compares with `SymbolEqualityComparer.IncludeNullability` would call it a differing cell. Both of the usual readings give the same cell, so no wrong cell results. No change is suggested. I record it so that a later audit does not count it as a missed member of #14's class.
- Decision 18 sends lead note 3 (what FC-045 and FC-046 prevent) to the PR body. The draft body of thoenissen/Reihitsu#2162 is still a placeholder (read with `gh api`). If that note states where the two types differ, it becomes a fourth copy of the boundary that decision 31 removed. Pointing to the matrix keeps one owner.

### Follow-up candidates
_None._

## Whole run

### Scope
- Head `f4024c8661c30c8bd8e950bfddee9665afb0fd72` (`git rev-parse HEAD`). The working tree was clean before this handover.
- `origin/main` `ff4bd4588eb2a99df5f4aa9c1a29ed5ae9c4059b` (from the prompt) is an ancestor of HEAD (`git merge-base --is-ancestor`).
- Repair delta against `5c1510c`. The commits that touch files outside `sdd/work` are `e318e7b` (`squad/failure-classes.md`, +3/−3) and `202c5a0` (the change doc, +3/−3). This matches `16-implementer.md` and `17-spec-author.md`. The other commits (3052161, 288b2b9, 3c94c04, dcf5063, 532a20b, f4024c8) touch only `sdd/work/`. The scope did not grow, and the repair changes no spec.
- `scripts/lane-check.sh tooling --base ff4bd45`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- The added lines contain no `TODO` and no `#<digits>` (`grep` of the `+` lines). They contain no run-note slug: I grepped them against the file names under `squad/notes`.
- Decisions 31 and 32 are carried out as worded (#14 closed, hint closed).

### Failure classes dismissed
FC-001, FC-002, FC-004 to FC-014, FC-016 to FC-044, and FC-046 are dismissed because no production, test, or build file changed. FC-037 is dismissed because no `.cs` file is in the diff. Two classes apply to process text by analogy. FC-003 and FC-045: the boundary cell and the differing cells of the converted-type matrix, which hold (*Guard scope*). FC-015: one owner of the boundary, which holds (*Policy ownership*).

### Commands run
`git rev-parse HEAD`, `git merge-base --is-ancestor`, `git log`, `git diff`, `scripts/lane-check.sh tooling --base ff4bd45`, `rg` over `squad`, `sdd`, `.claude`, `AGENTS.md`, `CLAUDE.md`, and `sdd/specs/analyzer/RH7309.md`, and `gh api repos/thoenissen/Reihitsu/pulls/2162` (read only). No test was re-run.
