Role: test implementer
Commit: 3b2097a
Verdict: tests written

Repair round 3, findings 5 and 6 of `25-auditor.md`. No production code changed.

- **Finding 5:** `AnalysisCostVerifier.AnalyzeAsync` now makes a new tree from the parsed root with `CSharpSyntaxTree.Create`, and a new compilation, for every run: the run that counts the diagnostics, the warm-up, and each measured run. Parsing stays outside the measurement. No test source, size, count, or bound changed.
- **Finding 6:** the summary of `RegionDirectiveUtilitiesTests.IsInsideElementOrTopLevelStatementDistinguishesTypeAndMethodBodyRegions` now says that a region between the members of a type is not inside an element and that a region in a method body is.

## Tests

`AnalysisCostVerifier`'s two measuring methods are used by 21 tests in three classes; all are FC-046 without a requirement tag. All 21 pass on the branch, and each fails with a quadratic path put into the production code it measures. The bound is 20; ratios are processor / wall-clock per analysis under LF, single runs. No failure was one of a diagnostic count.

### Per-file reading of the regions (finding 5)

| RH7311 test | Branch | Quadratic `ReadFileRegions` | Change to `ReadFileRegions` |
|---|---|---|---|
| `RegionsOfManyTypesAtTheTopLevelAreReadInLinearTime` | 4.2 / 7.5, passes | 35.5 / 39.2, fails | `GetTopLevelStatementRange(syntaxRoot)` once per pair, the audit's counterexample |
| `RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime` | 13.5 / 10.9, passes | 48.5 / 38.8, fails | the same |
| `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` | 7.1 / 7.1, passes | 37.8 / 47.2, fails | a walk over all nodes of the file once per pair |

### The other tests of the verifier

| Tests | Quadratic path | Ratios with it |
|---|---|---|
| All 9 cost tests of round 2 | production code before their repair (`eb92f55^`) | 35.4 to 77.0, all fail |
| `RegionsInManyMembers…`, `RegionsAroundManyTopLevelStatements…`, `DeeplyNestedRegions…`, `AlignmentOfRegions…` | `GetDirectivesInsideElements` compares each pair with every pair | 44.6 to 102.9, all fail |
| 3 tests of `CommentPositionAnalyzerBaseCostTests` | the comments in front of a token are scanned before the token is checked | 63.5 to 79.6, all fail |
| 5 tests of `RH3201CommentsMustContainTextAnalysisCostTests` | a scan per comment; a first-token lookup per ancestor | 37.9 to 93.0, all fail |

### Time

The 21 tests took 29.1 s before the change and 31.7 s and 36.4 s after it. The slowest is `RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime`, 7 s against 6 s. The largest ratio of any single measure in the two passing runs was 13.6; the test passes on the lower of the two measures.

## Not covered, and why

- **A cheap walk per pair over the types of one namespace:** `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` still passes when `ReadFileRegions` visits only the 1000 types of the namespace once per pair. At this size that walk is small beside the compiler's work. The branch has no such walk, and a walk over the nodes of the file fails.
- **The remaining users of `AnalysisCostVerifier`:** the cost tests of RH8203 and RH8309 call only `Repeat` or `LinearCostVerifier` directly, neither of which changed, so they were not run. RH8309's analysis test analyzes one compilation repeatedly; no analyzer it runs keeps a value per tree (`25-auditor.md`, finding 5).
- **CRLF with a quadratic path:** each test stops at its first failure, which is LF.

## Commands

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionDirectivePlacementCostTests|FullyQualifiedName~CommentPositionAnalyzerBaseCostTests|FullyQualifiedName~RH3201CommentsMustContainTextAnalysisCostTests"
scripts/test.sh --project core --filter "FullyQualifiedName~RegionDirectiveUtilitiesTests"
scripts/test.sh --project architecture
```

Results: cost 21 passed; core 13 passed; architecture 367 passed; none failed or skipped. `scripts/format.sh` on the two changed files: 0 of 2 changed. `scripts/build.sh`: Release, 0 warnings, 0 errors.

The throwaway worktree is removed. The failed builds and tests in `timing.log` of this round come from it; two test runs there were stopped at their time limit, and three attempts did not compile.

## Follow-up candidates

_None._

The audit's column *Suggested change* names the way finding 5 was closed; it was checked by the runs above rather than taken over. The prompt carried no hoped-for verdict.
