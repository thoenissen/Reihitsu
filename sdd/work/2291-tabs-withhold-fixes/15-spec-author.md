Role: spec author
Commit: d321b9d
Verdict: spec written

No intended fix, suspected cause, or hoped-for verdict came with the task beyond the finding of `14-spec-checker.md`.

## Changed requirements
- SHARED-TYPEREGION-006 — clarified, wording only: the sentence that introduces the example with `A` and `B` now says that the region of `B` "ends directly behind the type". The normative text is unchanged; it already said "directly behind".
- `sdd/changes/2026-12/rh7303-regions-inside-elements.md`, *Decisions*, "A region that starts in the header of a type and ends in its body ..." (finding 1): "A region that starts in the header and ends directly behind the type counts for no rule, and RH7303 reports both of its directives with a fix."

The other sentences 8dfdfd8 added to the change doc and the specs were read for the same gap. The `Why:` of SHARED-TYPEREGION-006 keeps "ends behind the declaration" and "ends behind the type": it says only that such a region counts for no rule, which also holds for one that ends further behind, and nothing about what RH7303 reports.

## Examples for the tests
_None._ No example code changed.

## Examples checked
Not run: no example's input or output changed, and the task excludes test runs.

## Output questions
_None._

## Internal choices
- The sentence for `B` in SHARED-TYPEREGION-006 was true for its example, and is changed so that it names the condition under which RH7303 reports both directives. Alternative: leave it.

## Follow-up candidates
_None._
