Role: spec author
Commit: 163087b
Verdict: spec written

Repair round 2, after answer 17 (17B) and the standing instruction (`00-lead.md`, *Maintainer answers* items 6 and 7). My prompt quoted answer 17, which I checked against `00-lead.md`. It carried no suspected cause and no hoped-for verdict. I touched no tests, no code, and no rule page.

## thoenissen/Reihitsu#1927

### Changed requirements

- FMT-SPACE-030 — One space on each side of a query clause's keyword — changed (answer 17B). The normative paragraph adds a second sentence: one space between the keyword that starts a query clause or a query continuation and the token in front of it, which is the last token of the clause in front. It also names those keywords: every `from` but the query's first; `join`, `let`, `where`, `orderby`, `select`, `group`; a continuation's `into`. Per condition:
  - New first condition, *Inside a clause or between two clauses, not in front of the query*. Its other side is the gap in front of a query's first `from`. That gap belongs to the construct around the query: an earlier rule decides it, or it keeps the author's collapsed gap. Examples: `(from` (FMT-SPACE-004), `= from`, `=> from`, `new[] {from …}`, `$"{from …}"`. A query nested behind an outer clause's keyword stands in a gap inside the outer clause, which this rule decides.
  - *Whatever the neighbour* now lists the neighbours behind the clause in front: closing punctuation, a literal's end, and a postfix operator (`arr[0]++ where`, `s! into`).
  - *Written on one line or joined*: a gap between clauses is never joined. With a line break in it, FMT-SPACE-001 leaves it alone; on one line it gets the space.
  - *An earlier rule first*: no earlier rule decides a gap between clauses. FMT-SPACE-007 decides only the operand side of a postfix operator, and FMT-SPACE-009 only the gap in front of a brace. A probe with `arr[0]++   where` and `s!   into` collapses to one space at HEAD, so no implemented rule removes it.
  - *The clause's own keyword*: a nested query's gaps between its own clauses are its own. Example: `where (from y in ys select y).Any()select x` gives a space in front of the outer `select`, and `(from` stays tight.
  - The comment paragraph now says a comment in a gap between clauses stays supported, which FMT-UNSUP-017's *These gaps only* already lists. The space goes between the comment and the keyword (FMT-SPACE-013/014).
  - `Why:` adds the clause-boundary reason and why the first `from` is excluded.
  - A new example covers clause boundaries and the first-`from` side.
- FMT-BREAK-048 — clarified. *Inside one clause* now says that a gap between two clauses written on one line gets one space from FMT-SPACE-030 (`where (x > 0)select x` → `where (x > 0) select x`). No output of the join changes.

Change doc `sdd/changes/2026-12/unowned-gap-joins.md` (stays Accepted):
- *What*: the FMT-SPACE-030 sentence now covers the clause-boundary gap and the first-`from` exception.
- *Visible output changes*: new section *A query clause behind punctuation*. Before: unchanged on `main`. The After shows the boundary spaces, the comment case, and the first-`from` cases unchanged.
- *Code fixes*: RH5403 on `if (b) { var a = from x in xs where (x > 0)select x; }` gives `(x > 0)select x` on `main` and `(x > 0) select x` after.
- *Decisions*: item 17 (17B), with the comment case marked as decided under the standing instruction.
- *Alternatives considered*: 17A and 17C, both rejected.

No rule page changes. On the probe fixture (`/tmp/sa18/probe`: boundary gaps behind `)`, `]`, `}`, `"`, an interpolated string, `++`, `!`, a generic `>`, and a comment), `apply-fix.sh` for every rule from RH6001 to RH6024 reports no diagnostic.

### Examples for the tests

- FMT-SPACE-030: the new example (clause boundaries and the first-`from` side). The earlier two examples are unchanged. The text also names cases that need small tests: `arr[0]++ where` and `s! into` (postfix neighbours), the comment case `where (x > 0)/*c*/select x` → `where (x > 0)/*c*/ select x`, a clause on its own line kept, and the nested `where (from y in ys select y).Any()select x` → `.Any() select x` with `(from` tight.
- FMT-BREAK-048: no new example. The clarified sentence repeats FMT-SPACE-030's case.

### Examples checked

Fixtures are under `/tmp/sa18`. "main" is a worktree at c9a7d5d (`/tmp/sa18/main`).
- FMT-SPACE-030 new example (`ex3`):
  - `compile-fixture.sh`: 2 of 2 compile.
  - `format.sh` on the input at HEAD and on main: no change except the final newline, as noted in 17. This confirms that today the boundary gaps keep what the author wrote. The output's 17B spaces are not built yet.
  - `format.sh` on the output at HEAD: unchanged, apart from the final newline. So the unchanged parts match today's output, and a second pass is stable.
- Change doc *A query clause behind punctuation* (`cd`, which is `ex3` plus the comment line): compiles, 2 of 2. On main and at HEAD the input stays the input, which confirms "Before: unchanged". At HEAD the output is unchanged.
- Change doc RH5403 sentence (`rh5403`): `apply-fix.sh RH5403` at HEAD and on main gives the expanded block with `(x > 0)select x`, under LF and CRLF.
- Probes (`probe`, `probe3`):
  - At HEAD and on main, `arr[0]++where`, `s!into`, `"a"select`, `$"{s}"select`, `List<int>where`, and `)/*c*/select` keep their gaps.
  - Longer runs collapse to one space.
  - `select new { x }into t` lays the anonymous object out over several lines, which is unrelated and is why the spec does not use that case.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` with "FMT-SPACE-030: no test covers it". This is expected until the test implementer tags its tests, as in 17.

## Decided on recommendation

These were decided under the standing instruction (00-lead.md item 7).

- **A comment in a gap between two clauses.**
  - Input: `var g = from x in xs where (x > 0)/*c*/select x;`
  - Output: `var g = from x in xs where (x > 0)/*c*/ select x;`
  - Why: The gap is not one FMT-BREAK-048 joins, so FMT-UNSUP-017 does not refuse it. Its *These gaps only* already lists `where x > 0 /* c */ select x` as supported. Unchanged FMT-SPACE-013 applies every rule's decision between the comment and the right token, and only collapses the whitespace in front of the comment. This follows the run's scheme: keep a supported shape, and space a gap on one line the same way. On `main`, the input stays as written.
- **A postfix operator in front of a clause's keyword.**
  - Input: `let n = arr[0]++where n > 0`, `select s!into t`
  - Output: `let n = arr[0]++ where n > 0`, `select s! into t`
  - Why: FMT-SPACE-007 decides only the gap between the operand and the postfix operator. No earlier rule decides the gap behind the operator, and a run there already collapses to one space. 17B's "one space in front of the keyword" therefore applies as for `)`. On `main`, the input stays as written.

## Output questions

_None._

## Internal choices

- The clause-boundary gap is added to FMT-SPACE-030 and gets no requirement of its own. It is the same rule (one space next to a query keyword) with the same reason, and the answers 16A and 17B came together. The alternative was a separate FMT-SPACE-031.
- The first-`from` exception is stated by its cause: the gap lies in front of the query, so it is the surrounding construct's. The cases (`(from`, `= from`, `=> from`, `{from`, `$"{from`) are given only as explanation.

## Follow-up candidates

_None._

## thoenissen/Reihitsu#1905, #1875, #1876

Nothing in this round.

## Whole run

Files changed:
- `sdd/specs/formatter/horizontal-spacing.md`
- `sdd/specs/formatter/line-breaks.md`
- `sdd/changes/2026-12/unowned-gap-joins.md`
- this handover
