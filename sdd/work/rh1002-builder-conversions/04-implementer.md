Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/rh1002-builder-conversions/04-implementer.md`)
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Performance/RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.cs` | New private `IsBuilderConversion(Compilation, IMethodSymbol)`: true when the unreduced method is `ToImmutableHashSet`/`ToImmutableDictionary` with exactly one parameter whose type is the nested `Builder` of `ImmutableHashSet`1` / `ImmutableDictionary`2` (compared by original definition). `CheckIfDiagnosticShouldBeReported` returns false for it right after the containing-type checks. The decision reads only the bound overload, so extension, static, named-argument, null-conditional, and explicit-type-argument forms are covered alike. | RH1002-007 |

FC-031: `CheckIfDiagnosticShouldBeReported`'s summary ("Check if the diagnostic should be reported") stays accurate; the new helper carries its own summary stating why the overloads are exempt.

## Policy owners
`rg -n "Builder\b|\.Builder|ReducedFrom" src/Reihitsu.Analyzer src/Reihitsu.Core` (excluding `StringBuilder`): no existing owner of a builder-overload decision; the only hits are an unrelated `ImmutableArray.CreateBuilder` in `DocumentationAnalysisUtilities`, the `ReducedFrom` unwrap in `CognitiveComplexityWalker`, and the RH1002 analyzer itself (name list and `IsDelegatedToDictionaryKeyLookup`'s `ReducedFrom` unwrap, which the new helper mirrors). The policy has one owner: the RH1002 analyzer.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 32 insertions(+). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembers"`: Passed 89, Failed 0 (the 9 failing tests from 03 now pass).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13631, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on the changed file: formatted 0 of 1.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
