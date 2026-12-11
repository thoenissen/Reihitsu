Role: implementer
Commit: f4cafb9
Verdict: #2149: tests pass, except the three collection-expression cells (decision 10, see *Disputed tests or scope*); #2146: tests pass

The prompt named the inputs and the decision rows that set the scope. It carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2149

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | One judgment, `SpansLinesAfterThisPass(element, countsLambdaAttributeLineBreaks)`, replaces `IsMultiLineAfterAttributeFormatting` and `IsMultiLineAfterLaterJoins`. It checks the element as this pass leaves it: attribute placement predicted, then the chain layout. Every list kind asks it: argument, attribute-argument, and parameter lists through `HasElementSplitSignal`, and index, indexer-parameter, and angle-bracket lists through `CanSafelyCollapseInteriorList`. | FMT-BREAK-063, FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-058 |
| same | `CanSafelyCollapseInteriorList` loses its "multi-line as written **and** after the joins" rule, its `writtenElements` parameter, and its predictor delegate. An element now blocks the join only when it spans lines after this pass. Angle-bracket lists now predict the chain join too, which is the D1 fix (decision 6). | FMT-BREAK-014, FMT-PIPE-004 |
| same | Answer 1A, for a list that holds an index only (`countsLambdaAttributeLineBreaks: false`): (a) The prediction marks the first token behind each lambda attribute list that shares the list's line, runs the attribute formatter, and then removes the line break that formatter wrote in front of a marked token. A line break the author wrote there still counts. (b) When `EnsureSeparatorsHaveEndOfLine` splits a list only because of such a line break (no separator line break exists and `HasElementSplitSignal(list, false)` is false), it marks the separators it writes with a rewriter-private `SyntaxAnnotation`. The index judgment takes those line breaks out again before it predicts. This holds at every depth, because the nested check uses the same judgment. | FMT-BREAK-014 (answer 1A) |
| same | `CollapseBracketedArgumentsToSingleLine` now calls the existing `JoinDelimitedListOntoOneLine` and drops its own line-for-line copy of the join. `CollapseDelimitedListToSingleLine` and the visitors lose the `originalNode` parameter they no longer need. | FMT-BREAK-014 |

Output changes only in the cells the tests reproduce: D1, and the D2 cells under answer 1A. I also checked that more shapes are idempotent and match 1A, using `scripts/format.sh` twice on a scratch file: `m[[A] async (int x) => x,⏎1]`, `m[[A][A] (int x) => x,⏎1]`, `m[P(N([A] (int x) => x, 1), 2),⏎3]` (the index is joined, and `N` and `P` get one argument per line), `P(m[[A] (int x) => x,⏎1], 2)` (the argument list counts the line break, so `P` gets one argument per line), and `m[N(…) + N(…),⏎3]`. All were stable on the second pass.

### Policy owners

- "Does a list element span lines after the phase": `rg -n "new AttributeTargetFormattingRewriter\(|new ChainLineBreakRewriter\(" src` finds the phase's own instances in `LineBreakPhase.cs` and the two predictor instances in `LineBreakListRewriter`, nothing else. `rg -n "IsMultiLineAfterLaterJoins|IsMultiLineAfterAttributeFormatting|HasElementSplitSignal|CanSafelyCollapseInteriorList" src sdd` finds only `LineBreakListRewriter`. The single owner is now `SpansLinesAfterThisPass`.
- Joining a delimited list onto one line: `JoinDelimitedListOntoOneLine` is now the only implementation in the file. The bracketed-argument copy is gone.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 102 insertions(+), 137 deletions(-). The net change is −35 lines, and most of the insertions are XML documentation. No new type. There is a new private field (`SyntaxAnnotation`), but no new public member and no new dependency.

### Deleted special cases

_N/A._ (No shape is declared unsupported; answer 2A.) The "as written on entry" condition is removed as part of the one-owner structure (decision 5). It is not a deletion that a change doc lists.

### Tests run

```shell
scripts/build.sh --configuration Debug                       # Build succeeded, no warnings
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~TypeParameterAttributeArgumentChainJoinTests|FullyQualifiedName~IndexListLambdaAttributeLineBreakTests|FullyQualifiedName~CollectionExpressionAttributedLambdaTests|FullyQualifiedName~LongExpressionCostTests"
#   Failed: 3, Passed: 33, Total: 36 — the three CollectionExpressionAttributedLambdaTests (before: Failed 13)
scripts/test.sh --configuration Debug --project formatter    # Failed: 3, Passed: 9175, Total: 9178 — the same three
scripts/test.sh --configuration Debug --project architecture # Passed: 282
scripts/test.sh --configuration Debug --project analyzer     # Passed: 14895
scripts/lane-check.sh bug-fix                                # confirmed — claimed bug-fix, diff needs bug-fix
```

`LongExpressionCostTests.IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter` now passes, which meets decision 11. It needed no work beyond the one judgment. Under answer 1A every level of the nested index lists is joined, so the output has the same lines as the control.

### Disputed tests or scope

- **Decision 10, the collection-expression cells, not fixed.** These three tests still fail with output unchanged from `main`:
  - `CollectionExpressionAttributedLambdaTests.CollectionExpressionWithAnAttributedLambdaGetsOneElementPerLineInOnePass`
  - `…CollectionExpressionArgumentWithAnAttributedLambdaGetsOneElementPerLineInOnePass`
  - `…CollectionExpressionWithAnAttributedLambdaInsideAnIndexKeepsTheIndexListWrapped`

  The defect is outside the component this run changes. FMT-BREAK-022's "spans several lines" decision is made in `LineBreakInitializerRewriter.LayOutDelimitedList` (rewriter 3 of the phase). That happens before `LineBreakListRewriter` and `AttributeTargetFormattingRewriter` write their line breaks. A fix would have to predict, inside the initializer rewriter, both the lambda attribute line break (FMT-BREAK-027) and the nested-list splits it causes (FMT-BREAK-013), for example `[N([A] (int x) => x, 1), 2]`. That is a prediction of two other components, which is the structural cause under *Architecture findings* in `findings.md`. Decision 10 sends it to a `bug` follow-up in that case.

  The index cell's output is not changed by this run. `scripts/format.sh` on the test input still gives `m[(Func<int, int>[])[null, [A]⏎(int x) => x], 1]` on the first pass, as on `main` (`04-test-implementer.md`). The index judgment under 1A joins that element exactly as the old "as written" condition did, so the run does not newly expose the non-idempotent output. The three tests leave the run with the follow-up, or stay red if the lead chooses otherwise; I changed no assertion.

### Architecture findings

_None_ for this run's component: the three judgments of decision 5 are now one. The collection-expression defect above has a structural cause, but it lies outside this run's component and is not exposed by the change. Per `findings.md`, it is a follow-up candidate that names that cause, listed below.

### Follow-up candidates

- **`bug`: a collection expression (and a complex element initializer) whose element holds an attributed lambda is not idempotent.** Examples: `Func<int, int>[] g = [null, [A] (int x) => x];`, `P([null, [A] (int x) => x], 1);`, and the index cell. The first pass gives `[null, [A]⏎(int x) => x]`, and the second spreads one element per line. Structural cause: `LineBreakInitializerRewriter` decides FMT-BREAK-022 before the attribute formatter and the list rewriter write line breaks inside the element, so it would have to predict them. The three `CollectionExpressionAttributedLambdaTests` reproduce it. Source: `00-lead.md` decision 10.
- The quadratic whole-document cost follow-up in `00-lead.md` stands unchanged.

## thoenissen/Reihitsu#2146

Nothing to implement: the issue is a spec clarification, and its code goal belongs to #2149. `RemovedLineBreakCountsByConstructTests` (3 tests) passes in the full formatter run above.

## Whole run

- Build (Debug): succeeded, no warnings.
- Formatter: 9175 passed, 3 failed (the decision-10 cells). Architecture: 282 passed. Analyzer: 14895 passed.
- Lane check: confirmed bug-fix.
