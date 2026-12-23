Role: spec author
Commit: 6288008
Verdict: spec written

Only the code owners of `sdd/specs/shared/spacing-next-to-comments.md` and its row in `sdd/specs/README.md` changed, from `—` to `AdjacentTokenSpacingUtilities`, `SameLinePrecedingWhitespaceAnalysis`. No requirement, example, or `Uses` row changed.

Checked in the code, not taken from 06-implementer.md alone:

- `AdjacentTokenSpacingUtilities` holds the decision whether the whitespace next to a token ends at a comment (`TouchesCommentInFront`, `TouchesCommentBehind`), and decides each side on its own for RH6016 and RH6021.
- `SameLinePrecedingWhitespaceAnalysis` applies the decision to the run in front of a token; its callers are the analyzers of RH6003, RH6008, RH6011, RH6012, RH6014, RH6015, and RH6017.
- Every other caller of the two types is a spacing rule's analyzer or code fix, which its own spec owns. No other spec names either type.

`scripts/test.sh --configuration Debug --project architecture`, in a detached worktree of 6288008: 367 passed, 0 failed.

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

_None; no example changed._

## Output questions

_None._

## Internal choices

- `SameLinePrecedingWhitespaceAnalysis` is named as an owner beside `AdjacentTokenSpacingUtilities`, because seven analyzers get SHARED-SPACING-001 through it. Alternative: name only the type that holds the decision.

## Follow-up candidates

_None._
