Role: spec author
Commit: 5259b63
Verdict: spec written

The third batch of answers is carried into the change doc (still `Accepted`) and the spec. One sentence of `documentation/cognitive-complexity.md` follows them. No code or test was touched. No intended fix or suspected cause was handed to me.

## Changed requirements

- PLAY-017 — The notes stand left of the output's code — changed: the margin is one tab stop, the up and down arrow keys move the current line of notes (answer 2)
- PLAY-024 — A line says that a total can differ — changed: two cases in which an operator is taken as one on enum flags (answer 1)

PLAY-012 and PLAY-025 speak of the keyboard and of cut notes too; both stay true.

## Examples for the tests

- PLAY-017: the new keyboard table, and the sentence below it about a page without a margin. Focus order, scrolling into view, and the marking need a browser; a test without one can cover markup and the reaction to key events.
- PLAY-024: the three new example blocks and the two single-method ones (`IsA`, `Settled`). Each method stands on its own.

## Examples checked

All in files outside the repository. *Declared*: the same code with `Kind` as a `[Flags]` enum and with `Order` and `Settings` declared. *Page*: `PlaygroundComplexityCounter` as built today, each method alone.

- PLAY-024 enum flags, `Number`, `Same`, `Members`, `Variables`, `Without`, `Unknown`, `Pattern`, and `IsA` — declared: `scripts/compile-fixture.sh` compiles, total 0 each. As written: total 0 each; the page shows the line for each today, so each is a failing test until the change is built.
- PLAY-024 other side, `Setting`, `Members`, `Mixed`, `Checked`, `Nested` — declared: compiles, totals 1, 1, 0, 1, 2. As written: total 0 each, and the page shows the line for each today, which must stay.
- PLAY-024 `Settled` — declared: compiles, total 1. As written: total 0; the page shows the line today, which must go.
- As written, all of them are parsed only: CS0246 on `Kind` and `Order`, CS0103 on `Kind` and `Settings`, CS1061 on `Kind.A` in `IsA`, all intended.
- `scripts/format.sh` on all of them removed only the final line break.
- PLAY-017 keyboard table — derived from the answer and from the page's order of input, output pane, margin, "Format"; not tried in a browser, as the maintainer was told.
- `scripts/test.sh --project architecture` — 368 passed of 368.

## Output questions

_None_ that blocks. The lead checks these cases, which the answers do not name:

| Case | Output | Follows |
|---|---|---|
| `Settings.Enabled & Settings.Visible`, `Settings` undeclared, both `bool` in the project | no line, although the total differs | answer 1: the text has the same form as `Kind.A \| Kind.B`, so the page cannot tell them apart. The price the maintainer was told names only a class that acts as a `bool`; this one is a further price, so tell them in the pull request |
| `Order.IsPaid & Order.IsOpen` with a property `Order Order`; `Settings.Current.A & Settings.Current.B` | no line | the same; needed for `(Kind & Kind.A) == Kind.A` with a property `Kind Kind` and for a nested enum `Order.Kind.A \| Order.Kind.B` |
| `~Kind.A`; `Kind.A \| Kind.B \| Kind.C`; `Kind?`; a cast or a declared method of the type `Kind` | values of the type `Kind`: no line | answer 1, its reason (enum flags) |
| `is 0`; operators inside the operands of an operator that is compared with a number | no line | answer 1, "compared with a number" |
| `(order.Kind & Kind.A) == Kind.A`; a variable declared with `var` from an unknown value | line | outside both cases of answer 1, so the second batch's answer 6 stays |
| `(kind & Kind.A) != 0 & strict`; `strict & (Settings.Enabled \| Settings.Visible)` | line, for the outer `&` | the outer operator is outside both cases, and the total differs in the project |
| The first visit starts at the first line of notes; at the last and first line the arrow keys change nothing; the current line is marked | as listed | answer 2 (moves "from one line of notes to the next") |

## Internal choices

- Two types are the same when the code writes the same name; `Model.Kind` and `Kind` are not matched, so the line shows. Alternative: resolve qualifiers, which the page cannot do for undeclared types.
- Which line is current when the user returns to the margin without new notes is not specified. Alternative: always the first.
- `documentation/cognitive-complexity.md`, line 5, promised a line wherever an unknown type can change a total. On the lead's correction it now says only what PLAY-024 guarantees and names the enum-flags exception; the change doc repeated the stronger claim under *What*, corrected too, and its decision on the line now says that a missing line promises nothing.

## Follow-up candidates

_None._
