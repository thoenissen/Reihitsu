Role: implementer
Commit: 0ecfe88
Verdict: tests pass

Repair round 1. No intended fix, cause, or hoped-for verdict was in my prompt beyond the recorded decisions; the short maintainer replies in the launch context were not used. Before the change, 28 of 465 analyzer tests failed, as 13-test-implementer.md says. The red run of the cost tests was not repeated.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/PrescribedRegionNameUtilities.cs` | `GetDirectiveType` asks `RegionDirectiveUtilities.GetOwningTypeDeclaration`; its own loop over the braces is gone | SHARED-REGGROUP-007, SHARED-TYPEREGION-006; decisions 14 and 15 |
| same | `IsPrescribedInAnyBranch` also accepts the name of a base type or interface for both directives of a region with an excluded branch between them | SHARED-REGGROUP-008; answer 7, decision 16 |
| `.../RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.cs` | Calls `IsPrescribedInAnyBranch` instead of `IsPrescribed` | RH7311-004 |

- RH7308 still calls `IsPrescribed`, so answer 7 does not reach it; answer 8 does.
- `RegionDirectiveUtilities` is unchanged, so its span stays (decision 14).
- An excluded branch is a `#if`, `#elif`, or `#else` directive whose `BranchTaken` is false. The compiler's own result is read; no condition is evaluated and no disabled text is parsed.
- The positions of the directives concerned are collected once per syntax tree, in a second `ConditionalWeakTable`, and only when a name already matches a base type or interface. Each region then takes one binary search.

## Policy owners

`rg -n "GetOwningTypeDeclaration|BranchTaken|GetRegionPairs\(|OpenBraceToken\.Span\.End" src --type cs`

- Type a region directive belongs to: `RegionDirectiveUtilities.GetOwningTypeDeclaration` only.
- Pairing of region directives: `RegionDirectiveUtilities.GetRegionPairs`; reused.
- Whether a branch is excluded: no other code in `src` reads `BranchTaken`.

## Production diff size

`9 files changed, 330 insertions(+), 77 deletions(-)`; delta of the round: 2 files, 65 insertions, 15 deletions. No new type, public member, or dependency in the round.

## Deleted special cases

_N/A._

## Tests run

All in Debug, with the timing-log prefix; `scripts/format.sh` ran over the two files first. The Debug build has 0 warnings.

- `--project analyzer --filter "FullyQualifiedName~RH730|FullyQualifiedName~RH731|FullyQualifiedName~RH740|FullyQualifiedName~RH741"`: 811 of 811 pass
- `--project cost --filter "FullyQualifiedName~RegionNameAnalysisCostTests"`: 5 of 5 pass
- `--project architecture`: 367 of 367 pass

No Release build was run. The formatter tests were not run: the round changes nothing the formatter uses.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
