Role: spec author
Commit: 0dc47d8436a2af443dddb03bdb4fb3ed52903ac0
Verdict: spec written

Both findings of `26-spec-checker.md`. The prompt carried no intended fix beyond the findings, no suspected cause, and no hoped-for verdict.

## Changed requirements

- FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own — clarified. An initializer stands in a tuple or a `for` header, and a tuple in a `for` header, only when no braces of a block, of an initializer FMT-BREAK-021 always lays out over several lines, or of a switch expression stand between the two (*Code between braces* in FMT-BREAK-099 and FMT-BREAK-100). "outside a `for` header" became "that stands in no `for` header", so that this condition applies to it as well.

In the change doc `rh5310-array-initializer-braces.md`, the row `Affected requirements` now also names the tuple exception. The behavior exists and no output changes; "no change of the requirement" still holds.

## Conditions of FMT-BREAK-046 against RH5310-005 and FMT-BREAK-100

Each was formatted with `scripts/format.sh`; "stays" and "removed" are about the line break between two elements on one level. The array holds a string over several lines unless stated.

| Condition | FMT-BREAK-046 | RH5310-005 | FMT-BREAK-099/100 | Real output |
|---|---|---|---|---|
| In a tuple, can stand on one line (`{ 1,⏎2 }`) | on one line (first bullet) | on one line | 100: joined | one line |
| In a tuple, cannot stand on one line | removed | removed | 100: removed | removed |
| The same, gap with a comment, a directive, or disabled text | stays; the other gaps are removed | same | 100: same | same, all three |
| An array of arrays, or the rows of `int[,]`, in a tuple | removed; array braces are not among the named braces | same | 100: same | removed |
| Lambda block between tuple and initializer (the finding's input) | stays | not covered by the tuple sentence, so stays | 100: as anywhere else | stays |
| Object initializer between them | stays | same | 100: same | stays |
| Switch expression between them | stays | same | 100: same | stays |
| In a `for` header, can stand on one line | on one line | on one line | 099: joined | one line |
| In a `for` header, cannot | one element per line | same | 099: same | one per line |
| In a tuple in a `for` header, cannot | one element per line | same | 099, 100: same | one per line |
| Lambda block between `for` header and initializer | stays | same | 099: as anywhere else | stays |
| `for` header, tuple, lambda block, initializer | stays | same | 099, 100: same | stays |
| `for` header, lambda block, tuple, initializer | removed: the tuple stands in no `for` header | same, by the same braces | 100: removed | removed |

## Examples for the tests

_None._ No behavior changes.

## Examples checked

- FMT-BREAK-046, `(1, () => { return new[] { 1,⏎2 }; })`, and the inputs of the table: `scripts/compile-fixture.sh` — they compile; `scripts/format.sh` — the output is as stated. The inputs of the table gave the same text in a second run.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed. It ran once, before a last rewording of the start of the new sentence, which touched no requirement ID, `Uses` row, or code owner.

## Output questions

_None._

## Internal choices

- **The condition is stated for the `for` header as well as for the tuple.** The finding names the tuple only, but the `for` header exception in the same sentence lacked the same condition, and the output shows it. Alternative: the tuple alone, which would leave the same false statement beside it.
- **RH5310-005, FMT-BREAK-099, and FMT-BREAK-100: unchanged.** They already state the condition.

## Follow-up candidates

_None._
