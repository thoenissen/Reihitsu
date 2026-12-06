Role: implementer
Commit: c7bf289
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows FMT-BREAK-058, the accepted change doc `sdd/changes/2026-12/indexer-parameter-list-join.md`, the maintainer's answers 1A to 5A, and the tests of `06-test-implementer.md`.

## thoenissen/Reihitsu#1889

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | `VisitBracketedParameterList` first joins the list onto one line when it is multi-line and `CanSafelyCollapseInteriorList` allows it (no comment, directive, or disabled text inside it, `InteriorContainsCommentOrDirective`; no parameter that spans lines both as written and as this pass emits it). Only a list it does not join goes through the existing FMT-BREAK-011/012/013 sequence. | FMT-BREAK-058, FMT-BREAK-011, FMT-BREAK-012 |
| same file | The join itself is the existing interior-scoped collapse of the angle-bracket lists, split off as `JoinDelimitedListOntoOneLine` (the gaps only) from `CollapseDelimitedListToSingleLine` (the decision plus the join; renamed from `CollapseAngleBracketListToSingleLine`, since it no longer serves only angle brackets). The indexer list needs the split because a list whose parameters all start on one line but one of them is wrapped inside (`[A]⏎[B] int i, int j`) has no gap to join, and must still skip the one-parameter-per-line fallback. | FMT-BREAK-058 |
| same file | `CanSafelyCollapseInteriorList` takes the "spans lines as emitted" predicate as a parameter. Index lists and angle-bracket lists keep `IsMultiLineAfterAttributeFormatting` (unchanged behavior); the indexer list uses the new `IsMultiLineAfterLaterIndexerParameterJoins`, which also runs `ChainLineBreakRewriter` over the parameter, so `byte b = byte⏎.MaxValue` and `nameof(System⏎.String)` count as one line (one-pass judgment, answer 3A). `CanSafelyCollapseInteriorList` and `JoinDelimitedListOntoOneLine` are static and moved in front of the instance members (S2325, RH7103). | FMT-BREAK-058, FMT-PIPE-004 |

XML summaries and inline comments of every changed method were updated (FC-031). RH5417 and RH5110 are unchanged code; their results follow through the formatter (answer 4A).

### Policy owners

- `rg -n "InteriorContainsCommentOrDirective" src --glob '*.cs'`: the comment/directive guard has one owner, `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` (Core), reached here through the existing `CanSafelyCollapseInteriorList`, the one interior-collapse decision of this rewriter (FMT-BREAK-014 and now FMT-BREAK-058). RH5419's code fix keeps its own `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` (pre-existing, unchanged; the run's follow-up on RH5419 alignment covers it).
- `rg -n "BracketedParameterList" src --glob '*.cs'`: the only line-break owner of the bracketed parameter list is `LineBreakListRewriter.VisitBracketedParameterList`; `ArgumentAlignmentContributor` (indentation) aligns a list that stays split and is unchanged.
- The join gaps reuse `CollapseFirstElementToSameLine` and `LineBreakTriviaUtilities.CollapseTokenToSameLine`, the same as the index-list and angle-bracket joins. No new copy.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 160 insertions(+), 102 deletions(-). About 60 of the deleted/inserted lines are the two static helpers moved in front of the instance members unchanged; the net growth is about 58 lines. No new type, no new public member.

### Deleted special cases

_N/A._ (answer 5A: no shape declared unsupported)

### Tests run

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~IndexerParameterListLayoutTests|FullyQualifiedName~GetOnlyMemberExpressionBodyTests|FullyQualifiedName~ListWrapByElementsTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~ParameterContinuationLineAlignmentTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests"` — before: 25 failed as the handover says; after: `Passed! - Failed: 0, Passed: 259`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"` — `Passed! - Failed: 0, Passed: 267`.
- Whole projects (Debug, before the static move): formatter `Passed: 8956`, analyzer `Passed: 13941`, core `Passed: 1003`, cli `Passed: 482, Skipped: 1`, architecture `Passed: 282`, tooling `Passed: 288`, all `Failed: 0`.
- After the static move: `scripts/build.sh` (Release, with the repository's line-limit rules) `0 Warning(s), 0 Error(s)`; `scripts/test.sh --project formatter` `Passed: 8956, Failed: 0`; `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419|FullyQualifiedName~RH5110|FullyQualifiedName~RH5417|FullyQualifiedName~RH5307"` `Passed: 486, Failed: 0`.
- Probe outside the repository (`/tmp/impl07/`, `format.sh` twice): `bool c = true⏎? false⏎: true` keeps the list split; `int b = C⏎.K`, `C.⏎K`, `(⏎1)`, `-⏎1`, and `List<int⏎>` as a parameter all join; the second pass is unchanged.

### Disputed tests or scope

_None._ The change stays in the one component the handovers name.

### Architecture findings

- **`LineBreakListRewriter` predicts later rewriters of the same pass for the indexer-list decision.** The decision whether a parameter spans lines must be taken on the parameter as the pass leaves it (FMT-BREAK-058, answer 3A), but `AttributeTargetFormattingRewriter` and `ChainLineBreakRewriter` run after `LineBreakListRewriter` in `LineBreakPhase`. `IsMultiLineAfterLaterIndexerParameterJoins` therefore runs both rewriters over the detached parameter to read it as emitted. It runs the components themselves rather than copying their rules, extending the existing `IsMultiLineAfterAttributeFormatting` pattern by one rewriter, but it is a prediction of another component's result. Inputs that need it: `int this[byte a, byte b = byte⏎.MaxValue]`, `int this[byte a, string b = nameof(System⏎.String)]` (chain), `int this[[A]⏎[B] int i, int j]`, `int this[ulong a, [A] [B]⏎int b]` (attributes). Rewriters after `LineBreakListRewriter` that are not run (`BinaryOperatorLineBreakRewriter`, both `TernaryLineBreakRewriter` passes, `SwitchCaseWhenLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `PropertyLayoutLineBreakRewriter`, `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter`) keep or move a line break inside a constant default value, or do not reach one; the ternary probe above holds. I made the narrowest change; the structural alternative (deciding the list after the later rewriters have run, or ordering the chain join before the list rewriter) is the lead's decision.
- FMT-BREAK-014's index-list join uses only the attribute prediction, so `m[1,⏎int⏎.MaxValue]` (second element on its own line, spanning only by a chain link) stays split on the first pass and is joined on the second (probed). It is a pre-existing defect with the same structural cause, outside FMT-BREAK-058; I did not change it, and list it as a follow-up candidate.

### Follow-up candidates

- FMT-BREAK-014 is not stable in one pass (FMT-PIPE-004) when an index element spans lines only by a chain link: `var x = m[1,⏎int⏎.MaxValue];` becomes `m[1,⏎int.MaxValue]` on the first `format.sh` pass and `m[1, int.MaxValue]` on the second (probed on c7bf289; the code path is `main`'s). The angle-bracket lists share the decision and likely the defect. Cause: the index-list and angle-bracket joins judge a spanning element without the chain join that runs later in the pass. Pre-existing, not exposed by this change; size small (give those joins the chain-aware predicate), with a visible output change of FMT-BREAK-014 (first-pass output only).

## thoenissen/Reihitsu#2123

### Changes

Covered by the one change under #1889: `VisitBracketedParameterList` handles every `BracketedParameterListSyntax`, whatever the indexer's body or container, so accessor-list, interface, abstract, extension-block, partial, and explicit-interface indexers are joined by the same code. The accessor list joins the joined line through the existing FMT-BREAK-024 layout, unchanged.

### Policy owners

See #1889.

### Production diff size

See #1889.

### Deleted special cases

_N/A._

### Tests run

See #1889; the #2123 cells listed in `06-test-implementer.md` are in the same runs and pass.

### Disputed tests or scope

_None._

### Architecture findings

See #1889.

### Follow-up candidates

_None._
