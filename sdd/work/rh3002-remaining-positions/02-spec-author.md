Role: spec author
Commit: 74c3447
Verdict: spec written

Full draft on the maintainer's batch-1 answers (1A, 2A, 3A, 4A, 5A, 6B, recorded in `00-lead.md`). Change doc: `sdd/changes/2026-12/rh3002-remaining-positions.md` (`Status: Draft`), with the answers under `Decisions`. Spec: `sdd/specs/analyzer/RH3002.md`; ledger: `sdd/specs/requirement-ids.txt`. My prompt carried no intended fix or verdict.

## Changed requirements

- RH3002-001 — Parentheses around a whole expression are reported — changed: adds the `using` resource (`await using` included), the content of `checked`/`unchecked`, every query-clause expression (`from`/`join` … `in`, `let`, `where`, `orderby` ordering, `select`, `group` and its `by` key, both sides of `equals`), a collection-expression element and a spread operand, every size of an array creation or `stackalloc`, `goto case`, and an anonymous-object member value; "unless" now also names RH3002-013 and RH3002-014; the coverage sentence now names the value of a `case` label and the operand of `ref` as unspecified; new example block.
- RH3002-002 — Parentheses around a receiver or an operand are reported only around a primary expression — changed: adds the prefix `&`, `*`, `^`, the postfix `++`, `--`, `!` operand, either range operand, the `?:` condition, and the expression in front of `switch` and `with`; "range" is added to the list of non-primary contents; the coverage sentence no longer names examples and says the branches of `?:` are not such operands (RH3002-001); `Why:` gains one sentence; three new example blocks (positive, unsafe positive, negative) and one negative block for `((r)) with { }` and `((s))!.Length`, which RH3002-004's cast reading keeps.
- RH3002-006 — Of nested pairs, one stays — changed: the second bullet also names the element of RH3002-013 and the pair in front of `into` of RH3002-014.
- RH3002-013 — Parentheses that keep a collection-expression element from becoming a spread are not reported — added.
- RH3002-014 — Parentheses in front of `into` that keep a query from taking in the continuation are not reported — added.

## Examples for the tests

RH3002-001 (new example block "the positions of a resource, …"), RH3002-002 (the three new blocks after the operand example, and the two new negative blocks after the cast example), RH3002-013, RH3002-014. The `&`/`*` block needs unsafe code allowed in the test compilation.

## Examples checked

Fixtures under `/tmp/sa2076b/ex` (`in/` inputs, `out/` outputs) and `/tmp/sa2076b/cd`.

- RH3002-001 new block: `scripts/compile-fixture.sh` — input and output compile; `scripts/apply-fix.sh --diagnostics-only RH3002` at 74c3447 — input not reported today (change not built), output not reported.
- RH3002-002 positive block: input and output compile; input not reported today, output not reported.
- RH3002-002 `&`/`*` block: parsed only — input and output fail only with CS0227 (unsafe code needs `/unsafe`); not reported today.
- RH3002-002 negative blocks (other content; `((r)) with { }`, `((s))!.Length`): compile; not reported today, and none of these pairs is to be reported after.
- RH3002-013: input and output compile; today the inner pair of `((..a))` is the one diagnostic (RH3002-001), which matches the example; `(..(b))`'s `(b)` and `(a..b)` are the new ones.
- RH3002-014: input and output compile; today the inner pair of `q4` is the one diagnostic, which matches. Without the pair, `from a in xs select from b in ys select b into g select g` compiles with another meaning (the inner query takes `into g select g`), and with `g.Count()` instead of `g` it fails with CS0411 (`/tmp/sa2076b/p/P1b.cs`, `P1c.cs`).
- Change doc's initializer block `int[] f = { (a) };`: compiles, not reported.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered` names RH3002-013 and RH3002-014 as uncovered, which the test implementer's tests close. No other spec-structure finding.

Facts for later roles, checked with `scripts/compile-fixture.sh`:
- `using (a * b)` with a user-defined `operator *` returning an `IDisposable` compiles as an expression resource (`/tmp/sa2076b/p/P2.cs`).
- `(rs[0]) with { }`, `(new { A = 1 }) with { A = 2 }`, `(default(R)) with { }`, `(this.Get()) with { }` compile, as do their forms without the pair (`P3.cs`).
- `[(with(5))]` and `[with(5)]` both compile with a static method named `with` at the newest language version the tooling uses (`P4.cs`, `P5.cs`).
- `ref int x = ref (a);` and `case (1):` compile and are not reported today (`/tmp/sa2076b/t/T1.cs`); both stay unspecified.

## Output questions

_None._

## Internal choices

- RH3002-014 (query in front of `into`) is decided as following the answered pattern of question 1: the answer kept `[(..a)]` because the element changes meaning without its pair, and that reason gives exactly one output here — keep the pair, because removal compiles with another meaning. Nothing changes from `main` (not reported there). The lead decides whether it records this as an answered-pattern case (`squad/maintainer.md`); the alternative would be an output question, whose other reading reports a pair whose removal changes the program.
- The two exceptions are new requirements RH3002-013 and RH3002-014, not readings added to RH3002-004's list; alternative: extend RH3002-004's "as a cast, …" list. 01 proposed a requirement of its own for `[(..a)]` only; the `into` case was found while writing the draft.
- RH3002-013 is drawn by its cause in tokens: the content, through the pairs inside it, has `..` as its first token — so `((..a))` keeps the outer pair and reports the inner one, while `((..a) == r)` would be reported. Alternative: "a range without a left operand", which misses a binary content starting with such a range.
- RH3002-014 is drawn by the `into` token and reuses RH3002-005's "along its rightmost operand"; a query in front of any other clause keyword ends before it (checked: `from x in from y in ys select y select x` compiles, 01).
- RH3002-002's coverage sentence no longer lists examples: every operator position the issue named is decided; alternative: name the operand of `ref`, which is not an operator.
- Rule page `documentation/rules/RH3002.md` left unchanged: it describes the rule in general terms ("parentheses that do not change meaning") that cover the new positions.
- No code fix of another rule formats the affected nodes; RH3002's own fix (RH3002-008) is unchanged. `rg` over the specs found no example in another spec that these changes make stale (formatter examples such as `from z in (xs) select z` are formatter outputs, not RH3002 results, and RH3007's `from y in (from z in ys select z)` is an RH3007 example run with RH3007 only).

## Follow-up candidates

_None._
