Role: test implementer
Commit: 280b7dc
Verdict: tests written

Repair round 2. No intended fix or hoped-for verdict was in my prompt beyond row 18 of `Decisions taken`; the short maintainer replies in the launch context were not used. No production file changes.

## Finding 4

Removed, as row 18 decides: RH7305 `RegionThatOpensInTheHeaderOrganizesTheType` and RH7309 `RegionThatOpensInTheHeaderIsComparedWithTheRegionsOfTheType`. The span of the shared helper stays pinned by RH7402 `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` and RH7405 `OverrideRegionInTheHeaderIsARegionOfTheType`.

## Finding 5

- `AnalysisCostVerifier`: when the analyzer reads symbols, every analysis, the count included, now runs on a copy of the syntax tree in a new compilation. What a rule keeps per tree or per symbol is therefore collected within the measured time. The copy shares the parsed text, so nothing is parsed again. Only `RegionNameAnalysisCostTests` uses this mode; the measurement of the other cost tests is unchanged.
- `ManyRegionsWithDifferentNamesAreComparedInLinearTime`: base size raised from 2000 to 5000. At 2000, a comparison of all pairs exceeded the bound of 20 only narrowly (24.3).

Each cost test against a slower version, in a clone under /tmp, in Debug, with the changed tests. The slower version was selected there by an environment variable; without it, all five tests pass in the clone. Each failed on the time ratio (bound 20) under LF, the first line ending; CRLF is not reached after that.

| Test | Slower version | Ratio per analysis: processor / wall clock | Result |
|---|---|---|---|
| `ManyNestedRegions...AnalyzedInLinearTime` | walk over the trivia of each region | 43.2 / 50.8 | fails |
| same | scan of a list of all trivia for each region | 38.6 / 42.7 | fails |
| `ManyRegionsAroundAnExcludedBranchAreAnalyzedInLinearTime` | positions collected per region, not per tree | 75.9 / 70.2 | fails |
| `ManyRegionsAroundAnExcludedBranchAreComparedInLinearTime` | positions collected per region, not per tree | 81.4 / 83.7 | fails |
| same | comparison of all pairs | 49.6 / 50.9 | fails |
| `ManyRegionsWithDifferentNamesAreComparedInLinearTime` | comparison of all pairs | 48.9 / 51.5 (24.3 / 27.4 at size 2000) | fails |
| `ManyRegionsWithAPrescribedName...AnalyzedInLinearTime` | names collected per region, not per type | 55.3 / 57.7 | fails |

On the head, the cheaper of the two ratios was between 4.1 and 11.8 in every run.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| all five of `RegionNameAnalysisCostTests` | FC-017, FC-046 | AnalysisCostVerifier | green |

## Not covered, and why

- RH7305 and RH7309 on a region in a type's header: undecided output, a follow-up candidate in `00-lead.md`.
- A slower version whose extra cost is too small to show next to the compile time of the inputs: a ratio test cannot see it.

## Commands

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionNameAnalysisCostTests|FullyQualifiedName~CommentPositionAnalyzerBaseCostTests|FullyQualifiedName~RH3201"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7305|FullyQualifiedName~RH7309"
scripts/test.sh --project architecture
```

Results: cost 13 of 13 pass, analyzer 193 of 193, architecture 367 of 367.

## Follow-up candidates

_None._
