Role: test implementer
Commit: c68bb32 (the tree this round started from)
Verdict: tests written

Final round, worklist item 2: the row for decision 19, the rows of `27-spec-author.md`, and finding 5 of `26-auditor.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. No production code changed.

## Tests

`CodeFixTests`, `WithheldFixTests`, and `AnalysisCostTests` stand for `RH5309PatternCombinatorsShouldBeFormattedCorrectly…`. Every test runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WithheldFixTests.SpecExampleQueryInAnInterpolatedStringWithholdsTheFix` (new) | RH5309-008 | `VerifyNoCodeFixIsOffered` | green |
| `CodeFixTests.FixPlacesAClosingDelimiterUnderTheOpeningDelimiterOnTheLineOfTheIs` (new; positional pattern, list pattern) | RH5309-006 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `AnalysisCostTests.ChainsNextToMultiLinePatternsInOneConditionInATupleAreCheckedInLinearTime` (changed: a new tree per analysis) | FC-046, FC-017 | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` | green |
| `AnalysisCostTests.ChainsNestedInParenthesesInATupleAreCheckedInLinearTime` (changed in the same way) | FC-046, FC-017 | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` | green |

## The cost tests against quadratic analyzers

Measured in a worktree outside the repository, now deleted. Bound 20; the ratios are per analysis, the lower of processor time and wall clock. Both changed analyzers alter `IsInJoinedConstruct` only and keep the answer of each chain, so a repeated call on the same tree is cheap.

| Analyzer | Chains in one condition, 1200 and 9600 | Nested chains, 1200 and 9600 |
|---|---|---|
| This head (2 measured runs, both line endings) | passes, 4.5 to 7.9 | passes, 6.4 to 8.5 |
| A: keeps the answer of the chain only (the auditor's) | fails in 2 of 2 runs, 40.6 and 41.7 | passes: each chain stops at the chain around it, so this input stays linear |
| B: as A, and looks only the chain itself up, so every chain walks to the tuple | fails, 44.5 | fails, 65.4 |

- All 8 cost tests as they stood before this round pass on analyzer B, so the nested test had the same weakness as the one of finding 5.
- Base size 1200, not 600: at 600, analyzer A passed the LF half of the condition test with a ratio of 19.9 and failed only under CRLF.
- The other six RH5309 cost tests do not have the weakness. The table is the only thing the rule keeps between calls, and it is asked only with no line break next to a combinator and a multi-line pattern next to one. Their inputs have a line break next to a combinator, stand on one line, or span lines only in comments between the patterns. They keep replaying the recorded calls.

## Not covered, and why

- The query in a verbatim or raw interpolated string, and one inside a lambda there: `KeepsColumnOfIs` formats the detached `is` expression and reads nothing of the string around it, so one test covers the kinds.
- A brace or a parenthesis as the first token: pinned by `CodeFixTests.SpecExampleFixKeepsAnOpeningDelimiterOnTheLineOfTheIs` and `FixKeepsAnOpeningDelimiterOnItsOwnLine`.
- The expected texts of the two new rows are the outputs in `27-spec-author.md`, with `o` and `s` of the test class as the tested expressions.
- An analyzer exception on the two large tuple inputs: the replay let it fail the test, and the shared verifier does not show it. Both tests now assert only that nothing is reported. The analyzer tests cover the correctness of tuples on small inputs.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5309"`: 307 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5309"`: 8 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/build.sh`: 0 warnings, 0 errors.

## Follow-up candidates

_None._
