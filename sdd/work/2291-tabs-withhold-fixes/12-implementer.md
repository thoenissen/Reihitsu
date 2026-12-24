Role: implementer
Commit: ab42c31, plus the production change committed with this file
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RegionDirectiveUtilities.cs` | The body of `GetTypeRegions` moved to the private `ReadTypeRegions(typeDeclaration, includeHeaderRegions)`. With the flag, it also accepts a `#region` of the type that stands in front of the type's `{` (new private `IsRegionInHeader`), paired with an `#endregion` of the type that is not inside an element. An unclosed `#region` in the header is left out. `GetTypeRegions` passes `true`; `GetTopLevelRegions` has a new optional parameter `includeHeaderRegions`, `false` by default | SHARED-TYPEREGION-006 |
| `src/Reihitsu.Analyzer/Rules/Organization/RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.cs` | Calls `GetTopLevelRegions` with `includeHeaderRegions: true` | SHARED-TYPEREGION-006 |

Who counts the pair, by call:

- Counts: every caller of `GetTypeRegions` (RH7308, `MembersShouldBeGroupedByRegionsAnalyzerBase` for RH7401–RH7404 and RH7409–RH7412, `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` for RH7405–RH7408), and RH7311.
- Does not count: every other caller of `GetTopLevelRegions` (`TypesOrganizedWithRegionsAnalyzerBase` for RH7305 and RH7305A; the analyzers of RH7102, RH7103, RH7109, RH7110, and RH7309; the code fixes of RH7102, RH7103, RH7109, and RH7309). These call sites are unchanged.

## Policy owners

`git grep -nE "GetTypeRegions|GetTopLevelRegions|ReadTypeRegions|IsRegionInHeader" -- src`: the decision which regions belong to a type is made only in `RegionDirectiveUtilities.ReadTypeRegions`. A rule only states whether the header pair counts for it.

## Production diff size

Round: 2 files changed, 76 insertions, 40 deletions (most of it the moved method body). No new type. `git diff --shortstat origin/main...HEAD -- src` before this commit: 42 files changed, 374 insertions, 588 deletions.

## Deleted special cases

_N/A._

## Tests run

Before the change, RH7308, RH7311, RH7401, RH7402, RH7405, and RH7406: 17 failed, 165 passed, the 17 results of `11-test-implementer.md`.

After it, all with `--configuration Debug`:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH7302|…"` for RH7302–RH7311 (RH7305A included), RH7401–RH7412, RH7102, RH7103, RH7109, and RH7110: 1704 passed, 0 failed.
- `scripts/test.sh --project core`: 1122 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Region"`: 356 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Region"`, run alone: 18 passed, 0 failed, all in the Analyzer project; the Formatter project has no cost test of that name.
- `scripts/format.sh` on both files: `RegionDirectiveUtilities.cs` reformatted, before the runs above.

The four shapes of decision 32, run with `scripts/apply-fix.sh --diagnostics-only` on the input of `10-spec-author.md`: RH7311 and RH7406 report nothing, RH7402 reports `Name` of `X`, `Y`, and `Z`. That is column A, as on `main`.

Not run, left to CI: the whole default run, the self-hosting scans, the other cost tests, and a Release build (the cleaner's).

Other consumers of the changed code:

- Outside the callers listed under *Changes*, `src` has no caller of the changed methods; the rules of all those callers were run.
- `RegionDirectiveUtilities` is also used by RH7302, RH7303, RH7304, RH7306, RH7307, and RH7310 and by the formatter (`PrecheckPhase`, `RegionNamingRewriter`). They call members this change does not touch. The rules were run whole; the formatter by its region tests, the rest by CI's default run.
- The self-hosting scan runs the changed rules over the repository's own source.

## Disputed tests or scope

- `RegionDirectiveUtilities.GetTopLevelRegions` has a new optional parameter. It is a public member of `Reihitsu.Core`, which is not packed as a package of its own. No Core test passes `true`; the RH7311 tests cover it.

## Architecture findings

_None._

## Follow-up candidates

_None._
