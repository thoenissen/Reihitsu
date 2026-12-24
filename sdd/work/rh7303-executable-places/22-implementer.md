Role: implementer
Commit: eb92f55
Verdict: tests pass

Repair round 2: finding 1 and finding 4 of `20-auditor.md`, decision 28 of `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RegionDirectiveUtilities.cs`, `StandsBetweenDeclarations` | An ancestor's first token is looked up only when the ancestor starts at another position than the node below it. Equal starts mean the same first token, so a deep expression, call chain, or type name takes one lookup | Finding 1; SHARED-TYPEREGION-005 unchanged |
| The same file, `GetTypeRegions` | The pairs of the whole file, each with "is inside the top-level statements", are read once per syntax tree and kept in a `ConditionalWeakTable`, as `LineStartOwners` in the formatter does. This replaces the pairing per type and the walk over the file's members per type. Only positions are stored, no syntax nodes | Finding 1; SHARED-TYPEREGION-006, -008 unchanged |
| The same file | `IsWithinElementBody` is now `IsInsideElementOrTopLevelStatement` | Finding 4 |
| `src/Reihitsu.Analyzer/Rules/Organization/RH7310EmptyRegionsShouldBeRemovedAnalyzer.cs` | The content of the file is read once as sorted positions, and one forward pass over the pairs finds the last content in front of each `#endregion`. The four searches per pair are gone. A file without a region pair is left at once | Decision 28; RH7310-002 unchanged |
| `tests/Reihitsu.Core.Test/RegionDirectiveUtilitiesTests.cs` | The new name in two calls and in one test name; no assertion or input changed | Finding 4 |

**Output unchanged:** a throwaway program compared the assemblies before and after the repair.
- 6000 random inputs (3 seeds with random region directives, comments, and `#if` lines) through all RH71xx, RH73xx, and RH74xx analyzers: identical diagnostics. Only 248 of the inputs parse without an error.
- 40000 further inputs, 26228 of them without a syntax error, through `GetTypeRegions`, `GetDirectivesInsideElements`, and `StandsBetweenDeclarations` directly: identical results.

## Cost tests of the callers
No work moved into the calling rules, so no caller needs a cost test of its own.

The pairs of a file are kept per tree, and the cost verifier analyzes the same tree repeatedly. The RH7311 tests therefore time the work per type, not the one reading of the file. That reading uses the same two methods as RH7303, which keeps nothing and whose tests time them. Measured once with a fresh tree per run, `GetTypeRegions` over all types:

| Input | 500 types | 4000 | 16000 |
|---|---|---|---|
| Regions that end behind the type | 18 ms (first run in the process) | 33 ms | 69 ms |
| Types at the top level | 2 ms | 18 ms | 73 ms |
| Regions opened in each type, all closed at the end of the file | 2 ms | 15 ms | 64 ms |

## Policy owners
`rg "IsWithinElementBody|StandsBetweenDeclarations|GetTypeRegions|GetRegionPairs" src`: `RegionDirectiveUtilities` is the one owner. The content of an empty region has one owner in the analyzers, `RH7310EmptyRegionsShouldBeRemovedAnalyzer`.

## Production diff size
Run: 9 files changed, 582 insertions(+), 315 deletions(-). This round: 2 files, 96 insertions(+), 101 deletions(-). No new type and no new public member; one public member renamed.

## Deleted special cases
_N/A._

## Tests run
Release. Before the change, the 9 new cost tests failed and 4 passed, as `21-test-implementer.md` says.

| Command | Failed | Passed |
|---|---|---|
| `scripts/test.sh --project cost --filter "FullyQualifiedName~RegionDirectivePlacementCostTests"` | 0 | 13 |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7\|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` | 0 | 2990 |
| `scripts/test.sh --project core` | 0 | 1126 |
| `scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedRegionInsideMember"` | 0 | 101 |
| `scripts/test.sh --project architecture` | 0 | 367 |

`scripts/build.sh` (Release): 0 warnings, 0 errors. `scripts/format.sh` on the three files: nothing left to change.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

The prompt carried no intended fix beyond the auditor's suggestions, which it marks as such, and no hoped-for verdict.
