Role: spec author
Commit: 427583e
Verdict: spec written

## Changed requirements
- PLAY-024 — A line says that a total can differ — changed: a fifth exception, a call whose receiver is the keyword `base` itself

Also changed: the change doc (*What*, section 5, two decisions) and line 5 of `documentation/cognitive-complexity.md`.

## Examples for the tests
PLAY-024, the block "a call on `base`": `OnLoad` (no line, total 0); the other side `Load`, `Open`, `Show` (each alone: line, total 0). `OnLoad` left the block "what the simple rule costs", which no longer needs the unknown base class `Window`; `Same`, `Text`, and `Load` there keep the line.

## Examples checked
- `scripts/compile-fixture.sh`, run in a copy outside the repository: all three changed blocks are parsed only. Errors: CS0246 for `Window` and `Order`, and the intended CS1503 in `Text`. With both types declared, the two `base` blocks compile.
- `scripts/format.sh`: only the final line break differs.
- The page's totals and lines were not run for the new block: the rule is not built yet. They follow from PLAY-024.

## Output questions
_None._

## Internal choices
- The exception covers only `base` as the direct receiver. `base.Child.Open(id)` shows the line, because it is a call on another unknown value, as the sixth batch says.

## Follow-up candidates
_None._
