Role: spec author
Commit: d8c0604
Verdict: spec written

Decision 13 is stated in PLAY-024 and in the change doc. No code or test was touched. No intended fix or suspected cause was handed to me beyond the lead's decision.

## Changed requirements

- PLAY-024 — A line says that a total can differ — changed: next to an operator compared with a number, only operators that are its operands, directly or through parentheses, `~`, and other such operators, are excused. One elsewhere inside an operand (call argument, lambda) stays under the first paragraph.

The change doc says the same in the decision on enum flags, and its list of code that shows the line has one row more.

## Examples for the tests

- PLAY-024: `Argument` in the block "the other side of these two cases" shows the line. `Unknown` is unchanged in code and output; only its bullet is reworded.

## Examples checked

- `Argument`, with `Order` declared: `scripts/compile-fixture.sh` compiles. RH2009 counts 1: `scripts/apply-fix.sh --diagnostics-only RH2009`, with `if` statements worth 15 added, reports 16.
- `Argument`, as written: parsed only, CS0246 on `Order`, intended. RH2009 with the same 15 points added reports nothing, so its total is 0. The line itself was not tried on the page.
- `scripts/format.sh` removes only the final line break.

## Output questions

_None._

## Internal choices

- A cast is not among the exceptions of decision 13, so `((int)(order.A & order.B) & 4) != 0` shows the line, for its inner `&`. Alternative: look through casts too, which needs a further decision.

## Follow-up candidates

_None._
