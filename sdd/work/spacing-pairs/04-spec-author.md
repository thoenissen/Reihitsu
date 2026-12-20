Role: spec author
Commit: ef72c26b8f52083fc50ee338f38bc6e4fe395dce
Verdict: spec written

The maintainer's batch-1 answer "1A, 2A, 3A" (00-lead.md, *Maintainer answers*) is carried into the spec `sdd/specs/formatter/horizontal-spacing.md` and the change doc `sdd/changes/2026-12/token-pair-spacing.md`, which is now `Status: Accepted` at the lead's word. No requirement ID was added or removed, so the ledger is unchanged. No rule page changes. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the answers themselves.

## thoenissen/Reihitsu#1440

- **Q1 A, FMT-SPACE-034.** The first sentence now names the argument lists of a constructor initializer and a primary-constructor base type next to those of invocations and object creations. A new condition, *Whatever constructor the arguments are passed to*, gives `: this (0)` → `: this(0)`, `: base (1)` → `: base(1)`, and `class D(int a) : B (a);` → `class D(int a) : B(a);`, and leaves the colon to FMT-SPACE-009. The Why gains the constructor reason and the FMT-BREAK-039 join. There is a second example pair. The coverage sentence stays generic, so an attribute's argument list stays unspecified without being named (follow-up F1).
- **Q2 A, FMT-SPACE-035**, retitled *No space between a keyword and the parenthesis it owns*. It is stated by its cause: the keyword's own expression node holds the `(`. That covers `typeof`, `default`, `sizeof`, `checked`, `unchecked`, `__makeref`, `__reftype`, and `__refvalue`. The other side of the boundary: the operator-head `checked (int, int)` keeps its space (FMT-SPACE-032), a `checked` statement's brace belongs to FMT-SPACE-009, and `nameof` and `__arglist` are invocations, which FMT-SPACE-034 decides with the same output. I checked that Roslyn 5.13 parses `__arglist (1)` as `InvocationExpression(ArgListExpression, ArgumentList)` and `__makeref (a)` as `MakeRefExpression`. FMT-SPACE-034 now names `__arglist (a)` as an invocation. The stale pointers were updated in FMT-SPACE-002's order ("a keyword's own parenthesis"), in FMT-SPACE-024's keyword sentence, and in its "keep their gap" line, which now says those gaps stay tight under FMT-SPACE-035 and FMT-SPACE-034.

## thoenissen/Reihitsu#2179

- **Q3 A, FMT-SPACE-039**, retitled *One space in front of a switch expression's `switch`*. The `)`/`]` condition and the coverage sentence are gone. The rule is stated by its cause, the last token of the governing expression, whatever it is, and the token kinds that need no whitespace are listed as explanation. A second example pair holds the 13-row Q3 fixture. The Why cites `when` and `case` and says the rule decides before FMT-SPACE-040.
- **FMT-SPACE-040** has a boundary sentence: the gap between a range's `..` and the `switch` that switches on the range belongs to FMT-SPACE-039, which decides first (`r.End.. switch`). FMT-SPACE-002's order already listed FMT-SPACE-039 before FMT-SPACE-040, so the order needed no change.

## thoenissen/Reihitsu#2153

No change.

## Whole run

Change doc: `Status: Accepted`.
- The *What* bullets for FMT-SPACE-034, 035, and 039 are reworded.
- New visible-output sections: *constructor initializers and primary-constructor base types (FMT-SPACE-034)*, and *a keyword's own parenthesis (FMT-SPACE-035)*, which replaces the `typeof`-only section. The FMT-SPACE-039 section is renamed and gains the 13-row block.
- *Decisions* gains *Answers of the run's question batch*, which records 1A, 2A, and 3A.
- *Alternatives considered* gains the three B options, each marked as rejected by the maintainer.

An `rg` over `sdd/specs/` for `this (`, `base (`, `default (`, `sizeof (`, `checked (`, `unchecked (`, a base type with a spaced argument list, and a token glued to `switch` found no other stale example. The `checked (int, int)` of FMT-SPACE-032 is the operator head, which is unchanged.

`scripts/test.sh --project architecture`: 310 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-SPACE-034 to 041, which have no covering test yet. It is expected, as in 01 and 03.

## Changed requirements

- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed (order entry "a keyword's own parenthesis")
- FMT-SPACE-024 — One space behind a modifier or prefix keyword in front of its operand — changed (pointers to FMT-SPACE-035 and FMT-SPACE-034)
- FMT-SPACE-034 — No space in front of an argument list or an element access's brackets — changed (constructor initializer, primary-constructor base type, `__arglist`; second example)
- FMT-SPACE-035 — No space between a keyword and the parenthesis it owns — changed (retitled; widened from `typeof` to every keyword that owns its parenthesis)
- FMT-SPACE-039 — One space in front of a switch expression's `switch` — changed (retitled; every token that ends the governing expression; second example)
- FMT-SPACE-040 — No space on either side of a range operator — changed (boundary with FMT-SPACE-039)

All other changes of 01 and 03 stand.

## Examples for the tests

As in 01 and 03, plus:
- FMT-SPACE-034's second example (`: this(0)`, `B(a)`, `: base(1)`);
- FMT-SPACE-035's widened example (all eight keywords), plus the boundaries `operator checked (int, int)`, which keeps its space, and `nameof` and `__arglist (a)` under FMT-SPACE-034;
- FMT-SPACE-039's second example, all 13 rows, row `n` included: `r.End.. switch` must keep its space against FMT-SPACE-040.

## Examples checked

Fixtures are in `/tmp/sa4/in` (inputs), `/tmp/sa4/fmt` (today's `scripts/format.sh --force` output), and `/tmp/sa4/out` (stated outputs). The spec and change-doc blocks were inserted from these files byte for byte.
- FMT-SPACE-034, second example: input and output compile. Today the input differs from the stated output only at `this (0)`, `base (1)`, and `B (a)`; the line break in front of `:` is already today's. The output is a fixed point of today's formatter.
- FMT-SPACE-035: input and output compile (`__makeref`, `__reftype`, `__refvalue`, and `sizeof(int)` included, no `/unsafe` needed). Today's output only collapses `typeof  (`, which matches the change doc's Before block. The output is a fixed point today.
- FMT-SPACE-039, second example: input and output compile. Today's output keeps every gap tight, which matches the change doc's Before block. The output is a fixed point today.
- Repeated runs of the new rules are not checked, because the change is not built.

## Output questions

_None._ Q1 to Q3 are answered.

## Internal choices

- **FMT-SPACE-035 is retitled** to *No space between a keyword and the parenthesis it owns*, and FMT-SPACE-039 to *One space in front of a switch expression's `switch`*. The old titles named the narrower scope. The alternative was to keep them, but they would now be wrong.
- **`__arglist (a)` is placed under FMT-SPACE-034**, not FMT-SPACE-035, because the compiler parses it as an invocation (verified above). The output is the same either way. The alternative was to list it among FMT-SPACE-035's keywords, which would state a cause the code cannot decide by.
- **FMT-SPACE-039's token list is given as explanation of the cause**, "the last token of the governing expression, whatever it is", and not as the rule's condition. The alternative was a closed list, which role step 6 rules out.
- **The new examples are second example pairs** next to the existing ones, which stay unchanged. The alternative was to merge them into one block, which would churn examples that are already checked.

## Follow-up candidates

None new. F1 (it now includes the attribute argument list `[Obsolete ("x")]`, left out by answer 1A) and F2 of 01, and F1 widened, F3, F4, and F5 of 02, stand.
