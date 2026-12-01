Role: spec author
Commit: 8ac0a8a
Verdict: spec written

This is a follow-up that applies the skeptic's spec amendments 1–5 (`02-skeptic.md`, *Internal choices*), which the lead accepted (decision 3). I checked each amendment myself against the formatter's real output at 8ac0a8a, and every output is today's. My prompt held no intended fix, suspected cause, or hoped-for verdict. Following the escalation 10 answer (A), the spec does not declare the comment/directive shape unsupported. It states that the wrap is kept, which is today's output. No change doc is needed: this is a clarification with no behavior change. No rule page changes.

## Changed requirements

- FMT-BREAK-047 — An assignment joined inside an argument does not wrap its argument list — clarified (amended):
  - **Amendment 3 (owners).** The scope is now every `ArgumentListSyntax` whatever its owner: call, object creation, implicit object creation, `base`/`this` constructor initializer, and primary-constructor base type. The bracketed argument list of an element access is also covered, with FMT-BREAK-014 deciding it. `this[x⏎+= 1,⏎y]` becomes `this[x += 1, y]`. When a comment in front of the operator keeps an element spanning two lines, the list is not joined.
  - **Amendment 2 (nested constructs).** "Wherever the assignment stands" now has a stated exception: a construct between the argument and the assignment that lays out its own lines. The collection expression (FMT-BREAK-022, judged as written) and the switch expression (FMT-BREAK-008) are named. When that construct spans several lines, FMT-BREAK-013 makes the list multi-line. The positions that do join are listed: lambda expression body, conditional branch, parentheses, nested call.
  - **Amendment 4 (refer, not restate).** Bullets 2 and 3 now say the remaining break "is decided by FMT-BREAK-012" or "by FMT-BREAK-013", instead of restating those requirements' conditions.
  - **Amendment 5 (trivia).** Bullet 3 says "a comment, a directive, or disabled text" in front of the operator.
  - **Examples.** Example 2 gains a `#if DEBUG⏎#endif` directive case and the `M([x⏎+= 1, y], y)` collection-expression case. A new example 3 covers the owners (object creation, implicit object creation, `base` initializer, primary-constructor base type) and element access, joined and not joined.
- FMT-BREAK-012 — A list is on one line or one element per line — clarified (amendment 1). The pointer sentence now names FMT-BREAK-016 as the owner of the join, with FMT-BREAK-047 in parentheses. Before, it said FMT-BREAK-047 joins.
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — clarified (amendment 3). One pointer sentence: whether an element of a bracketed argument list spans several lines is judged once the FMT-BREAK-016 joins around an assignment operator are made (FMT-BREAK-047). No new example in FMT-BREAK-014; FMT-BREAK-047's example 3 holds it.

No new requirement ID. The ledger is unchanged.

## Examples for the tests

- FMT-BREAK-047 examples 1, 2, and 3, one focused regression test per statement or owner where practical. `AssertRuleResult` already gives the second pass and LF/CRLF.
- Further cells from `02-skeptic.md` that are covered by the prose but have no spec example. I re-verified them at 8ac0a8a and each is a test candidate:
  - `: this(x⏎*= 2, x)` → `: this(x *= 2, x)`
  - `M(x /* c */⏎+= 1, y)` and `M(x⏎/* c */ += 1, y)` keep the wrap, one argument per line
  - `#pragma warning disable` and disabled text (`#if FALSE⏎disabled⏎#endif`) in front of the operator keep the wrap, one argument per line
  - `M(c switch { true => x⏎+= 1, _ => 0 }, y)` → switch braces on their own lines, one argument per line
  - parenthesized, lambda body, conditional branch, middle argument, two joins in one list: as in `02-skeptic.md` rows 9 and 13
- The rows 10 and 14 cells (switch expression, collection expression) are now part of FMT-BREAK-047's text, as its stated boundary. The test implementer may tag them FMT-BREAK-047.

## Examples checked

- **FMT-BREAK-047 examples 1–3.** I extracted all six code blocks from `sdd/specs/formatter/line-breaks.md` into scratch fixtures.
  - `scripts/compile-fixture.sh` on the inputs and on the outputs: `3 compiled, 0 with errors` each.
  - `scripts/format.sh` on a copy of the inputs: `Formatted 3 of 3`. Each result equals its stated output except for the missing final newline, which is the cleanup phase's.
  - Pass 2: `Formatted 0 of 3 file(s).`
- **Verification fixture for amendments 2, 3, and 5.** One compiling file holding the primary-constructor base, `base`/`this` initializers, `new B(…)`, `new(…)`, `this[x⏎+= 1, y]`, `this[x⏎+= 1,⏎y]`, `this[x // c⏎+= 1, y]`, the collection expression, the switch expression, `/* c */` on either line, `#if DEBUG⏎#endif`, `#pragma`, and `#if FALSE` disabled text.
  - Formatted twice; pass 2 changed nothing.
  - Every output equals the corresponding row of `02-skeptic.md`'s table.
  - Additionally, `this[x // c⏎+= 1, y]` stays as written (`+= 1, y]` on the continuation line).
- **`scripts/test.sh --project architecture`:** 281 passed and 1 failed. The failure is the expected `EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-BREAK-047: no test covers it`, which the test implementer's tagged tests fix.
- **`scripts/lane-check.sh tests --head worktree`:** `LANE CHECK: confirmed — claimed tests, diff needs only docs`.

## Output questions

_None._ Every amendment states today's output.

## Internal choices

- **Element access goes into FMT-BREAK-047's scope, with a pointer sentence in FMT-BREAK-014.** The alternative was a pointer in FMT-BREAK-014 only. Keeping it in FMT-BREAK-047 means one tag covers every list an assignment join leaves on one line, and example 3 gives the test its seed.
- **The nested-construct boundary is stated by its cause.** The cause is a construct whose own requirement lays out its lines, so the assignment's join does not decide them. The collection expression and the switch expression are named as explanation only. The alternative, an exhaustive list of constructs, would miss members.

## Follow-up candidates

_None new._ The two candidates in `00-lead.md` (member access join, collection expression judged as written) stand unchanged. Amendment 2 writes the collection-expression case as today's boundary, citing FMT-BREAK-022, and does not decide that candidate's question. If the candidate is later answered with its reading A, FMT-BREAK-047's collection-expression sentence and example 2's last statement change with it.
