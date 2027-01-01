Role: spec author
Commit: 7d8f41f
Verdict: change doc written

The change doc of `04-spec-author.md` moved to `sdd/changes/2027-01/spacing-rules-cover-token-pairs.md`, because the run merges in January 2027. Its `Date` is now `2027-01`, and its two links point to `../2026-12/`; both targets exist. Nothing else in it changed. Outside `sdd/work/` no file named the old path.

**Left to the lead:** `scripts/test.sh --project architecture` was not run, on the coordinator's instruction, because the cost tests need an idle machine. The lead runs it once the other agent has finished.

## Changed requirements
_None._

## Names in the specs
Checked with `rg`, without a build:

- `sdd/specs/` holds no `InitializerBraceSpacingRule`; `horizontal-spacing.md` and `sdd/specs/README.md` name `OpeningBraceSpacingRule`.
- Every code owner in `horizontal-spacing.md`, in the specs of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, and RH6027, and in their rows of `sdd/specs/README.md` is a type declared under `src/`.
- No spec needed an edit.

## Examples for the tests
_None._

## Examples checked
_None; no example changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._

The test class `InitializerBraceSpacingTests` (formatter regression tests) keeps its name. It is not a spec name, and whether it still fits is the test implementer's decision.
