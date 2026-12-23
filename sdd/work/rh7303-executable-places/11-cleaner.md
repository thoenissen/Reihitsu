Role: cleaner
Commit: 4d088b2
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 24 changed C# files, and again over the three files edited here, changed none.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| IDE0005 | `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.RegionInsideMember.cs:2` | Removed the unused `using Microsoft.CodeAnalysis.CSharp;` |
| S3267 | `RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider.cs`, `ApplyCodeFixAsync` and `RegisterCodeFixesCoreAsync` | The `if` in each loop became a `Where` over the looped sequence |
| S3267 | `RH7310EmptyRegionsShouldBeRemovedCodeFixProvider.cs`, `ApplyCodeFixAsync` and `RegisterCodeFixesCoreAsync` | The same |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303|FullyQualifiedName~RH7310"`: Failed 0, Passed 307 (Release)
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedRegionInsideMember"`: Failed 0, Passed 101 (Release)

## Follow-up candidates
_None._

The prompt carried no intended fix and no hoped-for verdict.
