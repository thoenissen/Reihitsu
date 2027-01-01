Role: test implementer
Commit: b10067b (tests), on the production code of d7144ad
Verdict: tests written

The worklist's cause for item 1 was checked, not taken over: RH6026 and RH6027 register syntax-node actions, and `GetAnalyzerSyntaxDiagnosticsAsync` runs syntax-tree actions only. The dispute in `06-implementer.md` is right.

## Tests
Cost tests: `tests/Reihitsu.Analyzer.Test/Shared/SpacingAnalysisCostTests.cs`. None carries a requirement tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ManyKeywordsWithACommentInFrontAreAnalyzedInLinearTime`, `ManyRangeOperatorsWithCommentsAreAnalyzedInLinearTime` | FC-046 | now `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync`; same inputs, one diagnostic | green |
| `ChainedKeywordsAreAnalyzedInLinearTime` | FC-046 | now `AssertNodeAnalysisGrowsLinearlyAsync`; one wrong gap added, one diagnostic instead of none | green |
| `NestedOpeningParenthesesAreAnalyzedInLinearTime`, `NestedOpeningBracketsAreAnalyzedInLinearTime`, `NestedOpeningBracesAreAnalyzedInLinearTime` | FC-046 | unchanged helper; one wrong gap added, one diagnostic instead of none | green |
| `RuleSeverityTests.EditorConfigReportsLayoutOrSpacingRuleAsWarning`, rows RH6026 and RH6027 | no requirement | unchanged | green |

- **Same weakness elsewhere in the run.** The three nesting tests of RH6006, RH6007, and RH6009 did run their analyzers (syntax-tree actions), but expected no diagnostic, so they would have passed without them. They are corrected too. No other test file the run changed calls a diagnostics API itself (`rg "CompilationWithAnalyzers|SyntaxDiagnosticsAsync" tests` against the run's file list); the others go through the Roslyn verifiers, which run every kind of action.
- **Where the wrong gap of a nesting stands.** In a statement of its own behind the nesting. At the innermost level, the parenthesis and bracket tests failed in 4 of 4 runs, with a ratio of 25 to 29 against the bound of 20. The rules are not the cause: in a throwaway worktree, an analyzer without any code of this repository that reports one location at that place took 0.29, 0.82, 2.81, 10.45, and 32.29 ms at depth 100, 200, 400, 800, and 1600, while RH6006 on the nesting without a report took 0.74, 1.30, 2.31, 4.05, and 7.06 ms. The time is Roslyn's, for reporting a diagnostic deep in a nesting.

Mutations, in the same worktree, removed again:

| Mutation | Result |
|---|---|
| RH6006, RH6007, RH6009, RH6026, RH6027 register no action | all 10 cost tests of these rules fail, each with 0 diagnostics instead of 1; the RH6002 and RH6003 tests pass |
| RH6026 and RH6027 walk the whole tree once per node | the 3 tests of the two rules fail on the ratio: 62.6, 60.1, and 40.3 against 20 |

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **A wrong gap at the innermost level of a nesting**: see above; it measures Roslyn. That such a gap is reported is not a question of depth and is pinned by the rules' own test classes.
- **Further matrix cells**: this follow-up changes no production code; `05-test-implementer.md` holds the matrix.

## Commands
Results, Debug:

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~SpacingAnalysisCost"          # alone; 12 passed, 3 runs of 3
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~RuleSeverityTests"     # 26 passed
scripts/test.sh --project architecture                                                    # 375 passed
```

The timing log also holds 4 failing cost runs of this role; they are the innermost-gap version above.

## Follow-up candidates
_None._
