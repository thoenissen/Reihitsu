Role: spec author
Commit: f1b528c
Verdict: spec written

Repair round 1, Decision 14 of `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decision itself.

## Precondition: the wrappers match

The prompt asked for the change only if the wrappers that SHARED-DIAG-005 defines are exactly the ones RH3004-012 needs. They are.

- SHARED-DIAG-005 (`sdd/specs/shared/diagnostics.md`) names two wrappers: an expression in parentheses, and an expression behind the null-forgiving operator `!`. Its `throw`-branch clause is about conditional and `switch` branches. It is not a wrapper, and RH3004-012 does not refer to it.
- RH3004-012's walk used the same two: a parenthesized expression and a postfix null-forgiving expression.
- The owner's code, `ValueTransparencyUtilities.GetTransparentOperand`, accepts exactly `ParenthesizedExpressionSyntax` and `SuppressNullableWarningExpression`. `GetOutermostTransparentWrapper` steps up only while the node is the wrapper's operand. The RH3004 code fix already calls that method.

## Changed requirements

- RH3004-012 — The lambda of a cast, binary, or null-forgiving operand is written in parentheses — clarified (spec text only, no change in behavior):
  - **Second paragraph:** the walk now goes "through the wrappers that SHARED-DIAG-005 judges as the expression inside them". The check steps to the parent while the parent is such a wrapper of the node it steps from. The paragraph no longer gives its own list of parenthesized and null-forgiving expressions.
  - **What stays:** the sentence with the concrete examples (`d + (delegate…)`, `d + delegate…!`, and the others), the cast stop, and the candidate clause.
  - **`Why:`** now starts its pass-through sentence with "The wrappers of SHARED-DIAG-005 pass their operand on as it is". It used to restate "Parentheses and the null-forgiving `!`".
- RH3004 header: `Uses` gains SHARED-DIAG-005, in sorted position.
- No change doc amendment. Nothing visible changes.
- The rule page is unchanged.

## Examples for the tests

None new. The RH3004-012 examples and their tests are unchanged.

## Examples checked

- No example changed, so no fixture was run.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed. This covers the new `Uses` row.

## Output questions

_None._

## Internal choices

- **I left the wrappers out of the normative sentence.** The concrete examples right after it still show `( )` and `!` as illustration. The alternative was to keep the list in parentheses beside the reference. That would state the rule in two places again.
- **SHARED-DIAG-005's normative scope is "a rule that judges the value an expression produces."** RH3004-012 judges operator resolution, not a value. It refers only to the wrappers that SHARED-DIAG-005 defines. The `Why:` explains why those wrappers are transparent for operator resolution as well. The alternative was to widen SHARED-DIAG-005's wording. I did not do that: that is a shared-spec change outside this decision, and nothing requires it.

## Follow-up candidates

_None._
