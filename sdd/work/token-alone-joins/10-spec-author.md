Role: spec author
Commit: e62d1c5
Verdict: spec written

The prompt named the change (decision 14 of `00-lead.md`, *Disputed tests or scope* of `08-implementer.md`); both are recorded routing, not a hoped-for verdict. I checked each against the code before editing.

## Changed requirements

None. Two document fixes:

- `sdd/formatter-architecture.md`, `PrecheckPhase` row: the clause on the `;` joins now says `DeclarationSemicolonLineBreakRewriter` is the one join of a declaration's or a directive's `;`, the accessor's included, and finds it through `GetGap`; `AccessorListLayout` lays out the gaps around an accessor list's accessors and joins no `;`. Checked against the code at e3f62e1: `DeclarationSemicolonLineBreakRewriter` reads `JoinedGapUtilities.GetGap` (`DeclarationSemicolon` or `ExpressionBodySemicolon`); `AccessorListLayout` holds no `Semicolon` or `GetGap` reference. The row's sentence "stated once in `JoinedGapUtilities.GetGap` ... except for two" stays true: the `;` join reads `GetGap`, and the two exceptions are unchanged.
- `sdd/specs/formatter/horizontal-spacing.md`: `FMT-UNSUP-009` added to `Uses`, at its sorted position. A `comm` of the `Uses` row against every foreign ID the file references shows no other difference.

FMT-BREAK-009 ("The one owner of the gap", the accessor's `;` included) and FMT-BREAK-024 ("The gap in front of an accessor's `;` is FMT-BREAK-009's") already state the single owner; no change needed. Code owners in `sdd/specs/README.md` are unchanged (`AccessorListLayout` still owns FMT-BREAK-024's layout).

## Examples for the tests

_None._ No example changed.

## Examples checked

_None._ No example changed. `scripts/test.sh --project architecture` was not run, as the prompt asked (a test implementer builds in parallel); `SpecConsistencyTests.UsesListsExactlyTheReferencedRequirements` should now pass for `horizontal-spacing.md` — the validator's run confirms it.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
