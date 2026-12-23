Role: spec author
Commit: 458ca16
Verdict: spec written

Wording correction for decision 14 only. No visible output changes, so the change doc stays as it is. The decision named the outcome; I checked it against the code by reading. Nothing was built or run, as the task required: the statements about output rest on the comparison in `11-implementer.md`, and the architecture tests are still to be run on this commit.

## thoenissen/Reihitsu#2229

Both issues share the mechanism; everything is in *Whole run*.

## thoenissen/Reihitsu#2230

See *Whole run*.

## Whole run

### Changed requirements

- FMT-PIPE-042 — A document wrapped by width is laid out by the phases again — clarified. The prohibition stays, with one exception: the wrap may conclude that a part of a line over the maximum stays too long in every column, and may break it in the same run, in the order of FMT-BREAK-079, 080, 081, and 098. It must not conclude that a line fits, must leave the undecided parts to the next run, and must give the output it gives without the bound. The `Why` has one new sentence, and the `Uses` row the four IDs.
- FMT-BREAK-077 — A line over the maximum line length is wrapped at its break points — clarified. *A line that another break moves* said that such a line MUST NOT be wrapped while a line in front of it still has a break to make. The code breaks it already when it is too long in every column, so the bullet names that case and refers to FMT-PIPE-042.
- `sdd/formatter-architecture.md` — the break points that break in the same run need not be nested, `OverlongLine` selects them too, and a moved line does not wait when it is too long in every column. "The number of runs does not grow with the nesting" now excepts nested queries with a wrapped `orderby` clause (`11-implementer.md`, *Not repaired*).

Read and left unchanged:

- FMT-BREAK-078 states only how a length is counted.
- FMT-BREAK-079, 080, 081, and 098 break a later break point only when the resulting line is still too long. The bound proves exactly that, and `OverlongLine.SelectFirst` applies their order to every part.
- FMT-PIPE-001 and FMT-PIPE-025 restrict phases; the wrap is none, and the phases still run again behind it.
- No spec and no change doc states "one break per line and run".

### Does the clause hold in the code?

Yes, in `OverlongLine.SelectBreakPoints`, `RemoveSelected`, `CreatePiece`, and `WidthWrapper.Break`:

- Only lines that a complete run left over the maximum are looked at, and a part counts only characters of such a line.
- A part that is not longer than the maximum by the bound is skipped, so it is measured behind the next run. Nothing is concluded to fit.
- The part that keeps the start of an unmoved line keeps its measured column.

Two points differ from how the decision or `11-implementer.md` puts it:

- **The bound also reaches further than nested constructs.** It breaks a break point side by side with the first one, and a line that a break in front can move. The clause covers both, since the code does them under the same condition.
- **The column of the bound is taken from the layout.** `11-implementer.md` says that no column is predicted. The leftmost column is the number of brace pairs around the line times the indent size (`OverlongLine.MinimumColumn`), so the bound relies on code between braces being indented by at least one level per pair. I found no indentation code that subtracts a level.

### Examples for the tests

None new; no output changes.

### Examples checked

None: no example was added or changed.

### Output questions

_None._

### Internal choices

- The clause is a permission (MAY), since the code leaves some parts that are certain to the next run, for example next to an `orderby` clause or a `for` header. Alternative: a MUST, which the code would not meet.
- FMT-BREAK-077 gets a sentence although decision 14 names only FMT-PIPE-042, because its literal text forbade what the code does. Alternative: leave the contradiction.

### Follow-up candidates

_None._ For the owner of the code in this run: the summary of `WidthWrapper.Wrap` says that the number of runs does not grow with the nesting, without the exception for nested `orderby` clauses.
