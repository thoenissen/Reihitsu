Role: test implementer
Commit: 7e66ebc
Verdict: tests written

Repair round 2, findings 1 to 3 of `20-auditor.md`. No production code changed. The 9 new cost tests all fail on the present code, each with a time ratio of 33 or more against the bound of 20, never on a count of diagnostics. The 4 existing cost tests of the class pass.

**Finding 2 differs from the audit:** RH7310 does not grow linearly on the branch. It pairs a file once now, but its analyzer still looks for the content of each pair from the root of the file. Many regions therefore take quadratic time, also regions that hold a member.

## Tests

All new tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RegionDirectivePlacementCostTests.cs`, class FC-046, no requirement tag. "Base" and "large" are the wall-clock times under LF of 8 runs on the base input and 1 run on the input 8 times as large; the ratio is per run and is the lower of processor and wall-clock time.

| Test | Finding | Rule measured | Sizes | Base, large | Ratio | Expected now |
|---|---|---|---|---|---|---|
| `RegionInFrontOfADeepExpressionIsJudgedInLinearTime` | 1 | RH7303 | 1000, 8000 operands | 91 ms, 700 ms | 61 | fails in 7 s |
| `RegionInFrontOfALongCallChainIsJudgedInLinearTime` | 1 | RH7303 | 500, 4000 calls | 85 ms, 656 ms | 57 | fails in 7 s |
| `RegionInFrontOfAMemberWithALongTypeNameIsJudgedInLinearTime` | 1, further shape | RH7303 | 500, 4000 parts | 29 ms, 213 ms | 58 | fails in 2 s |
| `RegionsOfATypeWithADeepExpressionAreReadInLinearTime` | 1 | RH7311 | 1500, 12000 operands | 267 ms, 1674 ms | 50 | fails in 18 s |
| `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` | 1 | RH7311 | 125, 1000 types | 342 ms, 2658 ms | 62 | fails in 25 s |
| `RegionsOfManyTypesAtTheTopLevelAreReadInLinearTime` | 1 | RH7311 | 500, 4000 types, 8 empty namespaces per type | 281 ms, 1360 ms | 33 | fails in 14 s |
| `RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime` | 1, further shape | RH7311 | 500, 4000 types, 8 statements per type | 508 ms, 2313 ms | 36 | fails in 25 s |
| `EmptyRegionsBetweenManyMembersAreFoundInLinearTime` | 2 | RH7310 | 500, 4000 regions | 111 ms, 651 ms | 47 | fails in 6 s |
| `RegionsAroundManyMembersAreFoundNotEmptyInLinearTime` | 2, further shape | RH7310 | 1000, 8000 regions | 60 ms, 319 ms | 42 | fails in 3 s |
| `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.RegionsWithContentOrInsideAnElementAreNotReported` (renamed from `…InsideExecutableCode…`, summary corrected) | 3 | RH7310 | – | – | – | passes; tags unchanged: RH7310-002, SHARED-TYPEREGION-005 |

- **Bound:** the unchanged one of `AnalysisCostVerifier`, a ratio of two times taken in alternating rounds, not a fixed time.
- **Helper:** `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` is new. The type rules register a syntax-node action, which the existing method does not run. The existing method behaves as before; 11 cost tests of two other classes that use it pass.
- **Namespaces in the top-level test:** with types alone (2000 and 16000) the ratio was only 22, because the compiler's own work per type hides the walk over the members. Empty namespaces lengthen the member list cheaply.

### The tests can pass

The 7 tests of finding 1 were run once on `origin/main` (`2ad336e`) in a throwaway worktree, now removed. 6 passed. `RegionInFrontOfADeepExpressionIsJudgedInLinearTime` failed there only on the number of diagnostics, since `main` does not report that place; in a separate program `main` took 1 to 3 ms from 1000 to 8000 operands.

The 2 tests of RH7310 have not been seen passing on any code: `main` is quadratic on the empty regions as well, 16.2 s at 4000 regions against 1.1 s on the branch (single runs).

## Not covered, and why

Measured with RH7303, RH7304, RH7310, and RH7311 in a throwaway program, at 8 times the size:

- **One rule per helper:** `GetDirectivesInsideElements` is called by the RH7303, RH7304, and RH7310 analyzers and the RH7303 fix, `GetTypeRegions` by every type rule, directly or through `GetTopLevelRegions` (`rg "RegionDirectiveUtilities\.(GetTopLevelRegions|GetTypeRegions|GetDirectivesInsideElements)" src`). On the inputs of finding 1 the rules that read the same helper took similar times. This holds only while the file-wide work stays inside the helper; if the repair moves it to the callers, each caller needs its own test.
- **Types with regions that end behind them, nested in one type instead of a namespace:** same call, same time (1435 ms against 1517 ms at 1000 types).
- **Long lists of enum members with a region up to behind the comma, array elements, statements, using directives:** linear for all four rules.
- **A region in front of a long top-level call chain:** linear; the range of the statements decides it first.
- **A region in each of many parameters:** RH7303 grows by 27 from 500 to 4000 parameters. RH7304 and RH7310, which read the same helper, stay linear, and on `main` RH7311 shows the same growth when it reports that many diagnostics there. So the growth comes with the diagnostics reported in one parameter list, not from the helper.
- **A region in front of each operand of one long expression:** grows by 26 (58 ms at 1000 regions). `main` walks the ancestors of each directive too and took 175 ms.
- **Many empty regions in one gap, and deeply nested empty regions, for RH7310:** the audit lists them under *Hints* as pre-existing and rare; no test was asked for. They run through the same content checks of the analyzer as the two RH7310 tests.
- **CRLF:** each test measures LF first and stops at the first failure, so no CRLF failure has been seen.

## Commands

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionDirectivePlacementCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7310"
scripts/test.sh --project architecture
```

Results: cost 9 failed, 4 passed (1 min 57 s in total); analyzer 102 passed; architecture 367 passed. Two entries of `timing.log` from 2026-12-24T00:06Z to 00:07Z are the run on `main`.

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict. The audit's column *Suggested change* was not used for the tests.
