Role: spec author
Commit: 22391d2
Verdict: change doc written

The prompt carried no intended fix or verdict to ignore. Issue thoenissen/Reihitsu#1436 has no comments. The linked thoenissen/Reihitsu#1226 and #1279 carry only agent-written comments (Claude Code footer). Under `sdd/policy.md` (*Issue intake*) they are proposals, not maintainer answers, and nothing below relies on them.

Change doc: `sdd/changes/2026-12/rh3004-parenthesizes-operands.md` (Status: Draft). Its `Visible output changes` has four entries: cast operand; binary operand with an expression body; binary operand with a block body (left, middle, right of `??`); and a comment behind the operand. Goal 1 of the issue (`static`/`async`) is left out, as `00-lead.md` decision #1 says. It shows up only as `static` inside a cast in entry 1.

No shape question. The sibling set is closed by the position check that RH3004-005 already used: the parent is a `CastExpressionSyntax` or a `BinaryExpressionSyntax`. The new requirement flips withholding to parenthesizing over exactly that set. `as`/`is` are binary expressions in the tree, but an anonymous method as their operand does not compile (CS0837), so no caller reaches it.

## Changed requirements

- RH3004-005 — An operand of a cast or a binary operator withholds the fix — retired. Its tests tag it, so they must be retagged or replaced (RH3004-012).
- RH3004-012 — The lambda of a cast or binary operand is written in parentheses — added (ledger updated).
- RH3004-003 — The fix writes a lambda — changed. The withholding list drops RH3004-005, and the sentence names "inside parentheses where RH3004-012 states it".
- Non-goal added: the cast or operator around an operand stays as written, also a cast the lambda would not need.
- `Uses` gains RH3002-003, which RH3004-012's `Why:` cites.
- Rule page `documentation/rules/RH3004.md` is not changed: what is reported and how to fix it stay the same in the normal case.

## Examples for the tests

- RH3004-012: three example pairs.
  - The operands block: cast, cast with `static`, binary left/right with an expression body, block-body left, middle, and `??` right.
  - Block body behind a cast, and a trailing comment `/* c */` behind the operand.
  - The other side (no added pair): already parenthesized cast operand, `+=` value, conditional branch, argument.
- The ten tests in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxAnalyzerTests.cs` tagged `RH3004-005` (lines 711 to 955) now assert a withheld fix that RH3004-012 replaces with a fix. That includes `FixAllLeavesABinaryOperandReported`.

## Examples checked

- RH3004-012 inputs, `/tmp/rh3004ex/in` (Operands.cs, Trivia.cs):
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/apply-fix.sh RH3004` on 22391d2: `no-fix-offered`, LF and CRLF. This is the "before".
- RH3004-012 outputs, `/tmp/rh3004ex/out`:
  - Equal to what `scripts/apply-fix.sh RH3004` produces today for the same anonymous methods written inside parentheses (`/tmp/rh3004ex/sim`): `fixed`, LF and CRLF, diff matches line for line.
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/format.sh` twice on a copy: no change except the formatter's usual dropped final newline.
  - `apply-fix.sh --diagnostics-only` RH3002 and RH3006: 0 diagnostics.
- RH3004-012 other side, `/tmp/rh3004ex/other`:
  - `apply-fix.sh`: `fixed` (today's behavior), result as in the spec.
  - Compiles.
  - Whole-document formatting also adds a blank line before and after the `N(() => { })` statement. That is the blank-line phase, outside the fix's code, and it matches how the existing RH3004-003 examples show adjacent block lambdas.
- `Why:` claims of RH3004-012, checked in `/tmp/rh3004why`:
  - `compile-fixture.sh`: `(Func<int, int>)(int x) => x + 1` fails to parse (CS1525 among others), `() => 1 + p` gives CS0019, and `q + () => { }` fails to parse (CS1525).
  - `dotnet build` of `() => { } + q`: warning CS8848.
- Change doc entries 1 to 4: the "before" and "after" are the inputs and outputs above, the same runs.
- Not used as an example: whole-document formatting refuses a comment between a binary operator and its right operand (`unsupported syntax: a comment or directive between a binary operator and its right operand`). That is why entry 4 has the comment behind a left operand.
- `scripts/test.sh --project architecture`: 280 passed, 2 failed. Both failures are expected and belong to the test implementer:
  - `EveryRequirementOfAnEnforcedSpecIsCovered`: RH3004-012 has no test yet.
  - `EveryRequirementReferenceNamesAnActiveRequirement`: the RH3004-005 tags are now retired.
  - The spec-structure tests (`Uses`, ledger, index) pass.

## Output questions

_None_ beyond the four visible output changes the change doc lists, which the lead turns into output questions.

## Internal choices

- Retire RH3004-005 and add RH3004-012, instead of rewriting RH3004-005 into its opposite. Alternative: change RH3004-005 in place and keep its tags.
- The boundary is stated by the cause in tree terms: the parent is the cast expression or the binary expression, `??` included. The non-cases are listed only as the other side's example.

## Follow-up candidates

_None._
