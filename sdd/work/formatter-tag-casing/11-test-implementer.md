Role: test implementer
Commit: 485c6f7674d9186160ce1cc5bccd4e173833d55a
Verdict: tests written

Repair round 1, rows 11 and 12 of *Decisions taken*. No production code, assertion, input size, or bound changed. My prompt carried no intended fix or hoped-for verdict.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationElementNestingCostTests.DeeplyNestedElementsAreReadAtLinearCost` (row 11, 4 cases) | FC-046, no tag | `DeepSourceParser` (new) | green |
| `RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` (row 12, 2 cases) | FC-046, no tag | `AnalysisCostVerifier`, which now parses through `DeepSourceParser` | green |

- `tests/Reihitsu.Formatter.Test/Helpers/DeepSourceParser.cs` parses on a thread with a 64 MB stack and passes an exception of the parser on to the caller. `Reihitsu.Analyzer.Test` already references that project, so both rows share it.
- `AnalysisCostVerifier.Parse` serves every cost test that uses the verifier, so all of them parse this way now. It also passes the test's cancellation token on.
- The parse is not part of any measured time, so what the ratios can detect is unchanged. The depth stays 4000: a depth that fits a small stack would bring the ratio of a walk that reads the ancestors close to the bound of 4 (it was 9.8 at depth 4000 in no namespace).
- The two comments that said the parser does not exhaust the stack are corrected.

## Results

| Run | `ulimit -s` | Before | After |
|---|---|---|---|
| Row 11 | 1536 | `Stack overflow.`, run aborted | 4 passed |
| Row 11 | 2048 | aborted (`10-auditor.md`) | 4 passed |
| Row 12, whole class | 1536 | `Stack overflow.` in the parser (the nested test alone) | 6 passed |
| Row 12, whole class | 2048 | not run | 6 passed |
| Row 11 | default (8192) | not run | 4 passed |
| Every class that uses `AnalysisCostVerifier`, and the RH8205 code-fix cost tests | default (8192) | not run | 48 passed |
| Architecture tests | default (8192) | not run | 368 passed |

## Finding: further cost tests on a small stack

Run with `ulimit -s 1536`. Both are pre-existing, in the `Cost` category outside the default run, and in no row of the worklist, so I left them.

- `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` ends the test host with `Stack overflow.` in the parser, as rows 11 and 12 did: its nested input is also 4000 deep. It belongs to the same rule. `DeepSourceParser` does not fit in directly, because the workspace parses the document. Its comment on `FixBaseDepth` makes the claim corrected above.
- `LongExpressionCostTests`: 4 of 39 fail with `InsufficientExecutionStackException` (`ParenthesizedConditionalChainGrowsLinearly`, `ChainWrappedByWidthGrowsLinearly`, `OperatorChainWrappedByWidthGrowsLinearly`, `NestedOrderByClausesCostAboutAsMuchAsNestedWhereClauses`). They fail one by one; the host goes on. I did not look into where the exception comes from.
- The other cost tests of `Reihitsu.Analyzer.Test` pass there (115). For `Reihitsu.Formatter.Test` I have no result for the cost classes other than `LongExpressionCostTests`, because I cut off the output of that run.

## Not covered, and why

- No test pins the stack size itself: a test that overflows ends the host, and no script limits the stack of the runs. The check is the `ulimit` run below.
- macOS and Windows were not run; the limits above stand in for them.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationElementNestingCostTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests"
(ulimit -s 1536; <either command>)
```

## Follow-up candidates

- Tests: the two classes under *Finding*.
- Cleanup: `RH3002…`, `RH5022…`, `RH5104…`, and `RH5308…AnalysisCostTests` each hold a private copy of the parse on a 64 MB thread, which `DeepSourceParser` now offers. They agree today.
