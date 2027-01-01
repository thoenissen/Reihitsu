Role: spec author
Commit: cd0361227ba6d2c397c61c96b285255185d94843
Verdict: spec written

Worklist item 1 of repair round 3: decisions 13 and 15.

## Changed requirements

- RH5309-008 — The fix is withheld when the `is` would not keep its column — changed. Cause: the `is` stands on a later line than the first token of the tested expression, as written or as the formatter lays out the `is` expression, without a maximum line length. On one line in both, the fix is not withheld under this requirement.
- RH5309-006 — The fix lays out the whole chain — clarified: the first token of the chain stays on its line and in its column; example for decision 15.
- `Uses`: FMT-INDENT-026, FMT-PIPE-017, and SHARED-FIX-014 added.
- Change doc: a pair for decision 15, an entry and the decision for RH5309-008, the sentence on the first token under *The fix changes only the chain*, and the last rejected alternative.

## Examples for the tests

- RH5309-006: the new pair `p is {` … `or null` and `x is (1` … `or 4`. Same output on the code of today.
- RH5309-008, withheld because of the formatter's layout: `a` switch expression, `b` object initializer (also a combinator that starts its line in a wrong column), `c` block lambda, `d` nested conditional, `e` the switch expression in a tuple. New tests, red on the code of today. The further members are the *Fail* axis of `20-auditor.md`.
- RH5309-008, offered: the call (pinned), the expression-bodied lambda, and the single conditional. The further members are the auditor's *Hold* axis; add a tested expression whose line is longer than 150 characters.
- RH5309-008, chain in parentheses, offered: `a` (pinned) and the new `b` behind the switch expression.
- The withheld example with the `is` below as written is unchanged and pinned.

## Examples checked

Every C# block of the spec and the change doc (69) was run with `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only RH5309`, and `scripts/apply-fix.sh RH5309`, the last two under LF and CRLF.

- All 69 compile, and the reported positions equal the marked ones in each, under both line endings.
- Every before/after pair: the output of `apply-fix.sh` equals the block shown, both pairs of decision 15 included.
- RH5309-008 second withheld example, and `b` of the change doc's new entry: reported as marked, but the code of today still offers the fix (`no-progress`, finding 1); not built yet.
- `scripts/format.sh` on the tested expressions of RH5309-008: the withheld ones are written on several lines, also in a tuple and in a `for` header; the offered ones stay on their line.
- A tested expression on a line longer than 150 characters: fixed in one iteration.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

No other example or sentence of the spec and the change doc was made stale. The rule page is unchanged: corner cases only.

## Output questions

_None._

## Internal choices

- RH5309-008 also withholds the fix in a tuple and in a `for` header. The fix of today converges there behind a one-line switch expression, because the chain ends up on one line. Withholding keeps one condition, and an `is` that stands below as written is already withheld there, with a test. Alternative: exempt a chain the fix writes on one line, which needs a second condition.
- An `is` on a later line as written withholds the fix also where the formatter would leave it in its column or join the lines, as before. Alternative: compare the columns only.
- The first token's place is stated for every chain behind an `is`, so it also covers a brace or parenthesis on a line of its own outside the column of the `is`, a member of finding 3. There the delimiter stays in its written column, the `}` or `)` stands under the `is`, and the content of a parenthesis stands four columns right of the `(`. It has no example of its own. Alternative: a third pair.
- The guard must be exact on both sides: a syntactic check that also refuses a tested expression the formatter leaves on its line would violate RH5309-008. Reading the formatter's layout of the `is` expression decides it without a list.
- The summary of `StandsBelowTestedExpression` in the code-fix provider repeats the old cause; the implementer updates it with the guard.

## Follow-up candidates

_None._
