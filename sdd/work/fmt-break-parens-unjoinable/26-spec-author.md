Role: spec author
Commit: eaddf48 (HEAD) merging 157172e (origin/main, thoenissen/Reihitsu#2131)
Verdict: spec written

Merge-conflict resolution only (lead decision 14). The only conflict was the `Uses` row of the header table of `sdd/specs/formatter/line-breaks.md`: this run adds FMT-INDENT-020, #2131 adds FMT-SPACE-031. The resolved row is origin/main's row with FMT-INDENT-020 inserted at its sorted position (between FMT-INDENT-019 and FMT-INDENT-022); a script checked that its ID set equals the union of both sides. Nothing else in the file or the merge was edited.

`scripts/test.sh --project architecture`: passed, 282 of 282.

The prompt carried no intended fix or hoped-for verdict to ignore.

## Changed requirements
_None._ (header `Uses` row merged: FMT-INDENT-020 and FMT-SPACE-031 both kept)

## Examples for the tests
_None._

## Examples checked
_None — no requirement or example changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
