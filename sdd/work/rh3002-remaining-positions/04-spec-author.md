Role: spec author
Commit: 6bbedfe
Verdict: spec written

Amendment on the maintainer's batch-2 answer and decisions 3 to 5 of `00-lead.md`. Change doc `sdd/changes/2026-12/rh3002-remaining-positions.md` is now `Status: Accepted`. Spec: `sdd/specs/analyzer/RH3002.md`; ledger: `sdd/specs/requirement-ids.txt` (RH3002-015 added). My prompt asked me to re-derive the skeptic's suggestions rather than copy them, and carried no intended fix or hoped-for verdict.

## Changed requirements

- RH3002-001 — Parentheses around a whole expression are reported — changed: "unless" also names RH3002-015; the example's `group (x) by` is now `group (x + a) by`, because `(x)` stays under RH3002-015.
- RH3002-002 — Parentheses around a receiver or an operand are reported only around a primary expression — changed: "unless" also names RH3002-013 (a receiver or operand at the start of a collection element); new example of a member access whose receiver is a pair, in front of `with` and `!` (`((_t)._v) with { P = 1 }`, `((_t)._s)!.Length`): pass 1 reports the outer pair, pass 2 the inner one (decision 5).
- RH3002-006 — Of nested pairs, one stays — changed: the second bullet also names a pair at the start of an element (RH3002-013) and a simple name in `select` or `group` (RH3002-015).
- RH3002-013 — now "… from becoming a spread or a `with` element are not reported" — changed (decision 3): drawn by its cause. A pair whose `(` is the element's first token stays when its content, through the pairs inside it, starts with `..` or with the identifier `with` followed by `(`. This covers the element and any receiver or operand at its start. New example block with a method named `with`.
- RH3002-014 — Parentheses in front of `into` … — changed (decision 4): no longer "as RH3002-005 follows it". The pair stays when, through the pairs inside it, a query expression ends at the last token of its content. That covers the right operand of a binary operator, the false branch of a conditional, the right side of an assignment, and a lambda's expression body, at any depth. Examples gain `q5` (assignment) and `q6` (lambda body). `r1` is now `select (a + 1) into g`, because `select (a)` stays under RH3002-015.
- RH3002-015 — Parentheses around a simple name in `select` or around the grouped element of `group` are not reported — added (batch 2, answer B). The content, through the pairs inside it, is an identifier without type arguments. This holds whatever the name refers to and whether or not a clause stands in front. The key after `by` is still reported.

## Examples for the tests

RH3002-002 (the new three-block receiver-chain example), RH3002-013 (both blocks), RH3002-014 (both blocks), RH3002-015 (both blocks), and RH3002-001's changed `j` line. The change doc's section on nested pairs also lists the expected values that change in existing tests:
- `((this._s))!.Length` gives `this._s!.Length`.
- `from x in ((_seq)) select x` gives `from x in _seq select x`.
- `((_i)) switch` gives `_i switch`.
- `((_t)._v) with`, `((_t)._s)!` take two Fix All iterations.

Two facts for the test compilation:
- The `with (` block compiles at the default language version.
- The parser reads `[with(5)]` as a `with` element even at C# 12. That version reports CS9202 "feature not available" for it, not an invocation.

## Examples checked

Fixtures under `/tmp/sa04` (left in place; outside the repository). `compile` = `scripts/compile-fixture.sh`, `diag` = `scripts/apply-fix.sh --diagnostics-only RH3002`, both at 6bbedfe, where the analyzer equals `main`.

- Every changed or new spec block was extracted with its markup stripped (`/tmp/sa04/ex`, 12 blocks). `compile`: all 12 compile. The final pass-2 forms of the RH3002-002 chain compile as `/tmp/sa04/n/N1.cs` and `N2.cs`.
- RH3002-002 chain: `diag` reports nothing on the input today. On the pass-1 result it reports `(_t)` twice, which matches the example's pass 2.
- RH3002-013 `with` block: `diag` today reports exactly the two marked pairs, `(with(5))` in `1 + (with(5))` and `(c)`, so the example matches today's output. The language version was checked with `compile --lang-version 12`, `13`, `14`, and `latest` on `[with(5)]` (`/tmp/sa04/w`).
- RH3002-013 range block: unchanged. Today it reports only the inner pair of `((..a))`.
- RH3002-014: inputs and outputs compile. Today only the inner pair of `q4` is reported, which matches, and `q5` and `q6` are not reported. The assignment form without the pair fails with CS0411 (`/tmp/sa04/q/Q14q5after.cs`).
- RH3002-015: inputs and outputs compile. Today only the inner pair of `((x))` is reported, which matches. The positive block is not reported today (change not built).
- The translation claim in RH3002-015's `Why` was verified with a custom query source (`/tmp/sa04/v`). `select x` and `group x by` compile; `select (x)` gives CS1936 and `group (x) by` gives CS1501.
- Change doc: every C# block except the unsafe one (`/tmp/sa04/cd`, 15 blocks) compiles. Each stated "Before" matches `diag`, including the nested-pairs section: today only the inner pairs of `m`, `q`, and `s` are reported.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH3002-013, RH3002-014, and RH3002-015 as uncovered; the test implementer's tests close this. There is no other spec-structure finding.

## Output questions

_None._

## Internal choices

- RH3002-015 is a requirement of its own, not an exception written into RH3002-001. The alternative was an "unless" clause inside RH3002-001's list. A requirement of its own keeps the pattern of RH3002-013 and RH3002-014: one cause per requirement.
- RH3002-015's "simple name" means an identifier without type arguments. A generic name cannot be the value of a `select`.
- RH3002-013's `with (` condition is token-drawn at every language version, because the parser reads the `with` element at every version (checked). This agrees with the parse check, so it adds no guard. The skeptic's alternative was a version-dependent sentence; that would misstate the parse.
- RH3002-013 restates "any other content" as "decided by the requirement of the pair's position", because receiver and operand pairs at the element's start now fall under it as well.
- RH3002-014's follow is stated by its cause, "a query expression ends at the last token of the content", with the four constructs as explanation. The alternative was the skeptic's list of extra kinds added to RH3002-005's follow; a list misses members.
- The change doc's nested-pairs section also lists `((this._s))!`, `from x in ((_seq))`, and `((_i)) switch`, besides decision 5's two receiver chains. Their expected values in existing tests change, so they are visible output changes of the same cause.
- Rule page `documentation/rules/RH3002.md` left unchanged. Its general wording ("parentheses that do not change meaning") covers the three exceptions.

## Follow-up candidates

_None._ FC-046 is already recorded in `00-lead.md`.
