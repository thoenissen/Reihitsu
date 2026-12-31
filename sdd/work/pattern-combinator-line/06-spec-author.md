Role: spec author
Commit: ebcd131
Verdict: spec written

Carries out decision 8. No test was changed.

## Changed requirements

- RH5309-006 — The fix lays out the whole chain — clarified: the pair with the lone combinator no longer shows a comment in front of it, and its introduction no longer says "also behind a comment that starts the line".
- RH5309-007 — The fix is withheld where the formatter refuses the chain — clarified: the sentence about a comment in front of a combinator is limited to this requirement, and SHARED-FIX-017 applies in addition. The offered pair holds only comments on lines the fix leaves as they are. A new example shows the three former shapes as reported without a fix.
- `Uses` gains SHARED-FIX-017.

Checked for the same contradiction, nothing to change: every other example and sentence of RH5309, the change doc (its one comment example is withheld), and the rule page (it shows no comment).

## Examples for the tests

RH5309-006 and RH5309-007. The existing tests already cover all of them: `FixJoinsALoneCombinatorAndMovesOneAboveABrace`, `FixIsOfferedForACommentOutsideTheRefusedPlaces`, and `CommentOnALineTheFixWouldChangeWithholdsTheFix`. In the first one the brace case is called `c`; in the spec it is now `b`.

## Examples checked

- RH5309-006 and RH5309-007, every C# block: `scripts/compile-fixture.sh` — 14 of 14 compile.
- RH5309-006, the changed pair: `scripts/format.sh`, twice — gives the example's output, stable.
- RH5309-007, the changed pair and the new example: compiled, and compared by reading with the expected results in the tests. The fix and its withholding cannot be run before the rule exists.
- Not run, because the project does not build yet: `scripts/test.sh --project architecture`, which also checks the changed `Uses` row.

## Output questions

_None._

## Internal choices

- The three contradicting inputs stay in RH5309-007 as an example without a fix; the alternative was to delete them.

## Follow-up candidates

_None._
