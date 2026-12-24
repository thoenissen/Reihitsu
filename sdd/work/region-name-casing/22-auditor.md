Role: auditor
Commit: 1918f5e27bc5a95b1298e192a54a3095eda40ea1
Verdict: pass

No intended fix, suspected cause, or hoped-for verdict was in my prompt. (The launch context held short maintainer replies to the lead; I did not use them.)

## Scope

Repair round 2, delta against 1b2797317917342a95d3f66b83b5575929359fc2. Head 1918f5e27bc5a95b1298e192a54a3095eda40ea1; `git ls-remote origin refs/heads/main` gives 2ad336e23ba83049e94fafbe83ddb0c38e549046, which is the merge base. The working tree is clean, and `scripts/lane-check.sh behavior-change` confirms the lane.

Outside `sdd/work/`, the delta is four files under `tests/Reihitsu.Analyzer.Test/`, as 19 describes: `AnalysisCostVerifier`, `RegionNameAnalysisCostTests`, and one removed test each in the RH7305 and RH7309 test classes. `src/`, the specs, the change doc, and `documentation/` are byte-identical to the tree of the second audit, so its results on them (18-auditor.md) stand. The scope did not grow.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1, 2, 3 | closed | As in 18-auditor.md; the code, the specs, and the change doc are unchanged since |
| 4 | closed | Both tests are gone, as decision 18 says. The RH7305 and RH7309 test files no longer differ from `origin/main`, and nothing outside `sdd/work/` names the tests. RH7402 `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` and RH7405 `OverrideRegionInTheHeaderIsARegionOfTheType` still pin the span of `GetOwningTypeDeclaration` |
| 5 | closed | The nested test now fails on the slower version that it passed in the second audit. Details below |

### Evidence for finding 5

Run by me with `scripts/test.sh --project cost` (Release) in a clone outside the repository. The slower version keeps the table per tree and replaces the binary search by a walk over the trivia of each region, as in the second audit.

| | Head | With the walk |
|---|---|---|
| `ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime` | passed | failed: ratio 54.8 (processor) and 56.3 (wall clock), bound 20 |
| `ManyRegionsAroundAnExcludedBranchAreComparedInLinearTime` | passed | failed: ratio 40.0 and 41.0 |
| The other three | passed | passed |

The other three are guards against other regressions; 19 shows each of them failing on its own (positions collected per region, names collected per region, comparison of all pairs). I did not repeat those runs.

## Findings

_None._

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

## Guard scope

_N/A — the round changes no predicate, guard, or exemption._ The one new condition is `readsSymbols` in the test helper: it selects the copy, and only `RegionNameAnalysisCostTests` passes `true`. The other cost tests (RH3201, RH5036, RH5038) keep their measurement; no analyzer they run stores anything per tree or per symbol (`rg ConditionalWeakTable src` finds only `PrescribedRegionNameUtilities` on the analysis path).

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| How an analysis is measured | `LinearCostVerifier` (ratio, rounds), `AnalysisCostVerifier` (input, compilation, copy) | unchanged split, one owner each |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Nested regions, RH7302 | time not proportional to the sum of the lengths | ratio above 20 | `AnalysisCostVerifier`, new tree per analysis | adequate, seen failing by me |
| Many regions around an excluded branch, RH7302 and RH7311 | one collection per tree | same | same | adequate; one copy per analysis still leaves one collection per tree on the head |
| Many regions with a prescribed name, RH7302 | one collection per type | same | same | adequate |
| Many regions with different names, RH7311, size now 5000 | no comparison of all pairs | same | same | adequate; 48.9 against 24.3 at the old size, which is the margin the cost matrix asks for |

`WithFilePath` returns a new tree because the parsed tree has an empty path and the copy has not; every analysis copies the original compilation, never an earlier copy, and `Assert.AreNotSame` guards it. The number of diagnostics is still asserted for both sizes.

Expected values of visible output (check 10): the round adds or changes none.

## Failure classes dismissed

- FC-001 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-045: no production code changes; the dismissals of 11-auditor.md and 18-auditor.md stand.
- FC-017, FC-046: see *Assertion adequacy*. The copy shares the parsed text, so parsing does not enter the measured time; compiling does, and the failing ratios show that it does not hide the regression.
- FC-031: the summary of the class, the description of `readsSymbols` on the entry point, and the summary of the new method describe the new measurement; the summaries of the five tests still hold.
- FC-032: the cleaner's build and focused runs follow 280b7dc, the last compiled change.
- FC-033, FC-034: the inputs of the tests are unchanged except for one size.
- FC-035: no expected value comes from the slower versions; they only show that a test can fail.
- FC-037: the diff is not claimed to be text only.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._ The ones in `00-lead.md` cover what I met.
