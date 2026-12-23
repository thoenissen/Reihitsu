Role: implementer
Commit: e6d03b0
Verdict: tests pass

No intended fix, cause, or hoped-for verdict was in my prompt beyond the recorded decisions 3, 4, and 10. Before the change the handed-over tests failed as 04-test-implementer.md says: formatter 29 of 440, analyzer 60 of 272. The red run of the cost tests was not repeated.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Formatter/Pipeline/RegionFormatting/Utilities/RegionNamingRewriter.cs` | Capitalization removed; summaries and remark follow | FMT-REGION-008, FMT-REGION-002 |
| `Reihitsu.Analyzer/Core/PrescribedRegionNameUtilities.cs` (new) | `IsPrescribed` (compiled members) and `IsPrescribedInAnyBranch` (adds the name of a base type or interface for an inactive directive); finds the type whose braces enclose the directive | SHARED-REGGROUP-007, SHARED-REGGROUP-008 |
| `Reihitsu.Analyzer/Core/OverrideMemberUtilities.cs` | Receives the walk over a type's members that collects override region names, now over a given member list | SHARED-REGGROUP-006, decisions 3 and 10 |
| `Reihitsu.Analyzer/Base/NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase.cs` | Private walk deleted; passes all members of the type to the shared one | SHARED-REGGROUP-006 (unchanged behavior) |
| `Reihitsu.Analyzer/Base/RegionDescriptionAnalyzerBase.cs` | RH7306 and RH7307 leave a prescribed name out | RH7306-005, RH7307-003 |
| `.../RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.cs` | Leaves a prescribed name out | RH7302-006 |
| `.../RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.cs` | Leaves members of a region with a prescribed name out; the region lookup also returns the directive | RH7308-004 |
| `.../RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.cs` | Groups regions by description ignoring case, then judges each group pair by pair in one pass | RH7311-004, RH7311-001 |
| `sdd/specs/shared/member-region-grouping.md`, `sdd/specs/README.md` | `PrescribedRegionNameUtilities` added to `Code owners` and to the index row | - |

How the binding decisions are met:

- **3:** one walk, `OverrideMemberUtilities.GetOverrideRegionNames(IEnumerable<ISymbol>)`, serves RH7405-RH7408 and the prescribed names.
- **4:** a member counts by its declaring syntax (method, property, indexer) or as an event, so positional properties, synthesized members, and operators prescribe nothing.
- **10:** RH7405-RH7408 pass every member of the type, the prescribed names only the checked ones.

The prescribed names of a type are kept in a static `ConditionalWeakTable` keyed by the type symbol, with strings as values, so the members are walked once per type. `SyntaxTreeErrorVerdictCache` instead creates its cache per compilation start; the weak table needs no registration change in five rules, and an entry does not outlive its compilation.

## Policy owners

`rg -n "CapitalizeFirstLetter|GetOverrideRegionNames\(|AllInterfaces|\.BaseType" src --type cs`

- Type an override comes from: `OverrideMemberUtilities` only.
- Interface an implementation comes from: `InterfaceImplementationUtilities`; reused. `CasingAnalyzerBase` and the fixes of RH8201 and the casing rules read `AllInterfaces` for other questions.
- Whether a name is that of any base type or interface: `RegionCategoryUtilities.GetRegionCategory`; reused for SHARED-REGGROUP-008.
- Type a directive belongs to: `RegionDirectiveUtilities.GetOwningTypeDeclaration` decides by the declaration's span, which includes its parameter and base list. SHARED-REGGROUP-007 asks for the braces, so the new class has its own loop.
- Capitalizing a region name: only RH7302's code fix is left.

## Production diff size

`9 files changed, 280 insertions(+), 77 deletions(-)`, one of them the README row of the spec author. New type: `PrescribedRegionNameUtilities` (internal, 157 lines). No new public member or dependency.

## Deleted special cases

_N/A._

## Tests run

All in Debug, with the timing-log prefix; `scripts/format.sh` ran over the changed `src` files first.

- `--project formatter`, filter of 04-test-implementer.md: 440 of 440 pass
- `--project analyzer --filter "FullyQualifiedName~RH730|FullyQualifiedName~RH731|FullyQualifiedName~RH740|FullyQualifiedName~RH741|FullyQualifiedName~AnalyzerPackageMetadataTests"`: 777 of 777 pass
- `--project cost --filter "FullyQualifiedName~RegionNameAnalysisCostTests"`: 2 of 2 pass
- `--project architecture`: 367 of 367 pass
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 of 16 pass

No Release build was run.

Probe without a test, `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF: for an operator implemented explicitly (`static C iAdd<C>.operator +(C a, C b)` in `#region iAdd`), RH7302 reports and RH7409 does not, as SHARED-REGGROUP-007 states for operators. The existing test covers the implicit form only.

## Disputed tests or scope

_None disputed._ Cost not covered by a test: `InterfaceImplementationUtilities` compares each checked member with each member of each interface, so collecting the names once takes time in proportion to checked members times interface members. RH7409-RH7412 already pay this for the same type; RH7302, RH7306, RH7307, RH7308, and RH7311 now pay it once per type, and only when they would otherwise report (RH7311: when two descriptions are equal ignoring case).

## Architecture findings

_None._

## Follow-up candidates

_None._
