Role: implementer
Commit: 716d38d
Verdict: test disputed

Every handed-over test passes except four data rows, one Fix All scenario, and one cost test, all disputed below. What was checked in place of each is stated there; of the four data rows, only the first was run in its corrected form.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RegionDirectiveUtilities.cs` | `StandsBetweenDeclarations(token)`: the one place decision, read by the precheck too. `GetDirectivesInsideElements(root, pairs)`: the file-wide decision with the partner and the top-level statements. `IsWithinElementBody`: one directive judged alone. `GetTypeRegions`: leaves a crossing pair out as a whole; a `#region` that nothing in the file closes still encloses what follows | SHARED-TYPEREGION-005 to -008 |
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | `RemoveDirectiveLines`: start and end of the file. `WouldRemovalLeaveCommentAboveCode`: the comment check, moved here from the RH7310 fix, now over every comment of the line. `GetAdjacentRegionDirectives`: the directive lines passed over from an `#endregion` | SHARED-FIX-007, RH7303-006, RH7310-005 (decisions 5, 13, 14, 16 to 18) |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.RegionInsideMember.cs` | Reads the Core helper; its own copy deleted | FMT-UNSUP-023 (decision 8) |
| RH7303, RH7304, RH7310 analyzers | Pair the file once per analysis. RH7310 is a syntax-tree action now. RH7304 looks its skipped pairs up by binary search | RH7303-001, -002, RH7304-005, RH7310-001, -002 (decision 15) |
| RH7303, RH7310 code fixes | One list of removable regions serves the offer and the application. Fix All removes the lines of all regions in one step | RH7303-004 to -006, RH7310-004, -005, SHARED-FIX-002 |
| RH7309 code fix | Withheld for an unbalanced region directive between two blocks, through `ContainsUnbalancedRegionDirectives` | RH7309-005 (decision 4) |

Fix All of RH7303 and RH7310 no longer uses the batch fixer. It merges the changes of the single fixes, so two nested regions at the end of a file left a line break that neither fix alone leaves (`CodeFixIsOfferedForACommentAboveTheEndRegionsOfNestedRegionsAtTheEndOfTheFile` failed on it). `DocumentOrderFixAllProvider` does not serve either: it analyzes again when a fix removes the partner's diagnostic and then applied a fix that was withheld on the starting code (`CodeFixIsWithheldForACommentThatWouldHeadTheRegionBelow`). Both providers use the base's `CreateFixAllProvider`.

## Policy owners
- `rg "StandsBetweenMembers|IsWithinElementBody|StandsBetweenDeclarations" src`: the place decision has one owner, `RegionDirectiveUtilities`; readers are the precheck and the callers in the same class.
- `rg "StartsLineDirectlyBelowComment|WouldRemovalLeaveCommentAboveCode" src`: one owner, `RegionDirectiveBlankLineUtilities`; readers are the RH7303 and RH7310 fixes.
- `rg "ContainsUnbalancedRegionDirectives" src`: owner `SyntaxTriviaUtilities`; readers are `OrderingMoveSafety` and the RH7309 fix.

## Production diff size
 9 files changed, 526 insertions(+), 242 deletions(-). No new type. New public members, all in `Reihitsu.Core`: `StandsBetweenDeclarations`, `GetDirectivesInsideElements`, `WouldRemovalLeaveCommentAboveCode`, `GetAdjacentRegionDirectives`.

## Deleted special cases
_N/A._

## Tests run
All in Debug. Before the change, the first command without the self-hosting tests and limited to RH730x, RH731x, RH7401, and RH7110 gave 195 failed, 633 passed.

| Command (`scripts/test.sh --configuration Debug`) | Failed | Passed |
|---|---|---|
| `--project analyzer --filter "FullyQualifiedName~RH7\|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` | 5 (disputed) | 2947 |
| `--project cost --filter "FullyQualifiedName~Region\|FullyQualifiedName~CostTestCategory"` | 1 (disputed) | 3 |
| `--project core` | 0 | 1126 |
| `--project formatter --filter "FullyQualifiedName~UnsupportedRegionInsideMember"` | 0 | 101 |
| `--project architecture` | 0 | 367 |

`scripts/format.sh` ran over the changed files. The Release build was not run.

## Disputed tests or scope
1. **`RH7303…PlacementTests.RegionThatEndsDirectlyBehindItsElementIsReportedAndRemoved`, rows "Last member of a type", "Last enum member without a comma", "Last enum member with a comma", "Header of an extension block".** Each input has `[E]\n}`, and `[E]` already ends with a line break, so a blank line stands between the `#endregion` and the closing brace. The tests expect that blank line to stay. RH7303-004 and SHARED-FIX-007 (*Removed directive line*) remove it at the end of a body, as `main` does. With `[E]}` in place of `[E]\n}`, the input has no blank line. The first row was run in that form with `scripts/apply-fix.sh`: both lines go and nothing else.
2. **`RH7309…RegionDirectiveTests.FixAllCorrectsEveryDiagnostic`.** It passes the unformatted `MessageFormat`, so it expects a message with a literal `{0}`; the analyzer gives `The region 'Methods' …`, unchanged from `main`. The other RH7309 class formats the message with the region's name. The diagnostics' places match, and `scripts/apply-fix.sh` on the scenario's input gives its expected output.
3. **`RegionDirectivePlacementCostTests.RegionsInManyMembersAreJudgedInLinearTime`.** Its members all have the signature `int M(int a)`. With that input the compiler's analyzer driver itself is quadratic in the reported diagnostics: a throwaway analyzer that only reports every region directive took 17 ms, 742 ms, and 12144 ms for 500, 4000, and 16000 members. With distinct names it took 7, 63, and 248 ms, and RH7303 took 10, 99, and 372 ms.
4. **Scope: a lone `#endregion` is reported for the first time.** The row "#endregion inside a statement" and the text of RH7303-001 and SHARED-TYPEREGION-008 ask for it, so it is built (`IsUnopenedEndRegion`). Decision 7 calls the result "as on `main`", but `main` does not report it: the parser files an `#endregion` that no `#region` opens as a bad directive (CS1028). The report applies in every element, a method body included. The change doc does not list it. The lead decides whether it stays.
5. **Scope: Fix All of RH7310.** Changed for the same reason as RH7303's, though no test pins it. `scripts/apply-fix.sh` applies the fixes one by one and gives the right result for two empty regions at the end of a file; the Fix All path for that input was not run. A test with one Fix All application would pin it.

## Architecture findings
_None._

## Follow-up candidates
_None._

The prompt carried no intended fix and no hoped-for verdict.
