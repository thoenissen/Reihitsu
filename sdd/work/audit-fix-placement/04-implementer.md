Role: implementer
Commit: 8dc1854
Verdict: test disputed

My prompt named no intended fix, suspected cause, or hoped-for verdict.

The production change is complete. 38 of the 41 handed-over failing test cases now pass. The other 3 fail only because of how the test harness reads the expected text, and they pass once that is corrected (see *Disputed tests or scope*). I changed no test.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | New `ContainsDirectiveWithPartnerOutside(root, span)`. It returns true when the span holds an unbalanced conditional or region directive (reusing `ContainsUnbalancedConditionalDirectives` and `ContainsUnbalancedRegionDirectives`), or when a `#pragma warning`, `#nullable`, or `#line` directive (`LineDirectiveTrivia` and `LineSpanDirectiveTrivia` count as one kind) starts inside the span while a directive of the same kind starts outside it. Directives are compared by kind, not paired. A private helper, `GetPositionSensitiveDirectiveKind`, classifies the kinds | SHARED-BRACE-003, SHARED-BODY-005 (decision 4) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | `TryCreateChanges` refuses when the helper reports a split over the span from the body's first token through its last token. Directives in the first token's leading trivia are already refused as the header–body gap | SHARED-BRACE-003 (RH5405–RH5407) |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ExpressionBodyCodeFixUtilities.cs` | New `BracesWouldSplitDirectivePair(root, member)`. It runs the helper over the span from the expression's first token through the `;` | SHARED-BODY-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs` | The registration withholds the fix when `BracesWouldSplitDirectivePair` reports a split (RH3205–RH3208). The guard is fix-side only; `BlocksRewrite` is untouched (decision 2) | SHARED-BODY-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3202…CodeFixProvider.cs`, `RH3203…CodeFixProvider.cs` | Same registration guard. These two rules do not derive from the shared base, so each registers on its own | SHARED-BODY-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7310EmptyRegionsShouldBeRemovedCodeFixProvider.cs` | Registration withholds the fix when `WouldLeaveCommentAboveCode` holds: the line below `#endregion` holds more than whitespace (read from the source text), and `StartsLineDirectlyBelowComment` finds a comment starting the line directly above `#region`. That second check walks the leading trivia that holds the directive. A `///` comment carries its own line break; a comment behind code belongs to the previous token's trailing trivia and does not count | RH7310-005 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | `CanWrap` also refuses a statement whose span holds an unbalanced conditional directive (`ContainsUnbalancedConditionalDirectives(statement, statement.Span)`). The check is textual inside the node, so it works on the detached node the rewriter visits | FMT-STRUCT-003 (decision 5, answer 2A) |

I updated the XML summaries and inline comments of every changed method (`CanWrap`, the three registrations, `TryCreateChanges` comment).

## Policy owners

`rg -n "PragmaWarningDirectiveTrivia|NullableDirectiveTrivia" src --type cs` found these owners:

- **`SyntaxTriviaUtilities.SplitsDirectivePair` with `DirectivePairSplitScan`.** It is used by RH7004. It *pairs* directives (by warning code and nullable setting) to decide whether inserted braces split a pair.
- **`OrderingMoveSafety`.** It pairs `#pragma warning`/`#nullable` around moves.
- **`SyntaxTriviaUtilities.GetPositionSensitiveDirectives`.** It lists the same kinds for block moves.
- **The new `ContainsDirectiveWithPartnerOutside`.** It compares by kind, as decision 1 and the spec require.

`rg -n "ContainsUnbalancedConditionalDirectives|ContainsRegionDirectives" src` shows that the conditional and region checks are reused, not copied.

`SplitsDirectivePair` could not be reused. The tests `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` (RH3202) and `NoFixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` (RH5406) require the kind comparison, and pairing would keep the fix there. See *Architecture findings*.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 8 files changed, 197 insertions(+), 10 deletions(-).

- No new type.
- New members:
  - public `SyntaxTriviaUtilities.ContainsDirectiveWithPartnerOutside` (Core);
  - internal-class public `ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair`;
  - private helpers in `SyntaxTriviaUtilities` and the RH7310 provider.

## Deleted special cases

_N/A._ No shape is declared unsupported.

## Tests run

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "<the handover's filter for RH3202–RH3208, RH5406, RH5407, RH7310, RH7203>"
```
Result: `Failed! - Failed: 3, Passed: 581, Total: 584`. The 3 failures are the disputed Fix All tests below.

```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DirectivePreservationTests"
```
Result: `Passed! - Failed: 0, Passed: 9`.

Full projects in Debug:

| Project | Result |
|---|---|
| analyzer | `Failed: 3, Passed: 12553, Total: 12556`; the same 3 tests |
| formatter | `Passed: 7674` |
| core | `Passed: 935` |
| architecture | `Passed: 247` |

Check of the dispute: I added `MarkupMode.Allow` to each of the 3 tests temporarily, in the working tree only, and reverted it before committing. All 3 then passed: `Passed: 1` for RH5406, and `Passed: 2` for RH3202 and RH7310.

## Disputed tests or scope

**Three Fix All tests cannot pass as written.** Their expected text marks the remaining diagnostic with `{|RHxxxx:…|}`, but they call `Verify(source, fixedSource)` with the default fixed-state markup handling. The testing library ignores markup for fixable diagnostic IDs in the fixed and batch-fixed states, so it expects 0 remaining diagnostics and reports `Context: Diagnostics of fixed state — expected "0" actual "1"`. The diagnostic it finds is the withheld one, at exactly the marked span.

| Test | File |
|---|---|
| `RH3202…Tests.FixAllConvertsTheMethodBesideAMethodWithASplitPragmaWarningPair` | `tests/Reihitsu.Analyzer.Test/Formatting/RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs` |
| `RH5406…Tests.FixAllBracesTheBodyBesideABodyWithASplitPragmaWarningPair` | `tests/Reihitsu.Analyzer.Test/Formatting/RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.cs` |
| `RH7310…Tests.FixAllRemovesTheRegionBesideARegionWithACommentDirectlyAboveIt` | `tests/Reihitsu.Analyzer.Test/Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.cs` |

- **What they assert:** the fixed text, plus the remaining diagnostic marked in it. Both match the spec.
- **What is wrong:** only the harness configuration. The existing pattern, used for example in `RH8309…Tests` near line 1283, passes `test => { test.FixedState.MarkupHandling = MarkupMode.Allow; test.BatchFixedState.MarkupHandling = MarkupMode.Allow; }` to `Verify`.
- **Why the test implementer did not see it:** before the fix, these tests also failed, for the stated reason, so the harness issue was hidden.
- **Route:** back to the test implementer for that one-line configuration. No expected output changes.

**Scope.** Decision 4 asked for one shared Core check, so I added one public Core method and one code-fix utility method. Production paths stay within the handovers' list. RH7004 is left on its own pairing guard, as decision 4 says.

## Architecture findings

There are now two statements of "inserted braces must not split a directive pair":

- `SyntaxTriviaUtilities.SplitsDirectivePair` / `DirectivePairSplitScan` (RH7004) pairs `#pragma warning` by warning code and `#nullable` by setting.
- `ContainsDirectiveWithPartnerOutside` (RH3202–RH3208, RH5405–RH5407) compares by kind, as SHARED-BRACE-003 and SHARED-BODY-005 now state.

The skeptic's FC-044 argument ("pairing would model what the compiler computes") overlooked that a pairing owner already exists in Core. The two policies decide the same question differently. For example, RH7004 keeps its fix with an unrelated `#pragma warning` outside the braced span, and RH5406 withholds its fix for the same input. Unifying them is a lead decision; either the spec's kind comparison or RH7004's pairing would win. I made no structural change.

## Follow-up candidates

- Unify the two brace/directive-pair policies above (lead's call; may be a spec question rather than code).
