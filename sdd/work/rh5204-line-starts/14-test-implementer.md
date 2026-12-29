Role: test implementer
Commit: the commit that adds this file; parent 9d6335f
Verdict: tests written

Decision 13 is carried out. The three RH5204 cost tests moved from `RH5204IndentationMustUseFourSpacesPerScopeLevelLineStartTests` to the new class `RH5204IndentationMustUseFourSpacesPerScopeLevelAnalysisCostTests`, which carries `[DoNotParallelize]` and `[TestCategory("Cost")]` like the other cost test classes. Inputs, base sizes, expected diagnostic counts, and bounds are unchanged; the calls gained `.ConfigureAwait(false)`, and an unused lambda parameter became `_`. The old class lost its `TestContext` property, which only these tests used. `CostTestCategoryTests` lists every cost class by name, so the new class is added there.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StatementThatStartsWithALongWrappedChainIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | pass |
| `MemberBehindManyAttributeListsIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | pass |
| `LongRunsOfCommentLinesAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | pass |

## Scenarios (bug fix)
_Not a bug fix._

## Not covered, and why
No new behavior: the tests only moved, so none was watched failing again.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5204"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5204"
scripts/test.sh --project architecture
```

Results, run one after another: 158, 3, and 368 passed, none failed or skipped. The 158 and 3 add up to the 161 of 07. The cost selection also runs `Reihitsu.Formatter.Test`, where the filter matches no test; the script exits with 0.

## Follow-up candidates
_None._
