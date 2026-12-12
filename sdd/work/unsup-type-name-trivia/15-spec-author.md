Role: spec author
Commit: cf4c09d
Verdict: text written

Repair of documentation finding 1 of 14-auditor.md (b3e5440). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond naming the finding.

## Change

`sdd/formatter-architecture.md`, `PrecheckPhase` row, closing clause. It no longer claims that every gap of the eleventh shape (FMT-UNSUP-017) is joined through `JoinedGapUtilities.GetGap`. It now names the two exceptions: the gap between an indexer's this and its `[`, and the gap in front of a parameter list's `(`. These are joined by `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine`, which reaches them through its owner visits in `LineBreakListRewriter` and `DeclarationBraceLineBreakRewriter`. The clause also states the invariant: the owners `GetGap` names for those gaps (`GetParameterListOpenParenGap` and the indexer case of `GetGapInFrontOf`) must cover every owner those visits join. I checked the names against the source with `rg`.

## Changed requirements
_None._ No spec or requirement text changed. Markdown only.

## Examples for the tests
_None._

## Examples checked
_None._ The change has no examples. `scripts/test.sh --project architecture` passed 295 tests with 0 failures. `scripts/lane-check.sh docs --head worktree` compares against the base, so it reports the run's whole behavior-change diff. This commit adds only the one Markdown line and this handover.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._ The auditor's hint about the `ListElementInteriorJoinRewriter` comments (FMT-BREAK-057 is missing from them) is a C# comment. It is routed to the cleaner and is outside this repair.
