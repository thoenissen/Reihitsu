Role: implementer
Commit: a0e7b7d336dbcb044e5ebcf9499b57408dc5f619
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer.cs` | New analyzer: one symbol action per class, which judges the members of all its parts | RH2112-001 to RH2112-006 |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx` | `RH2112Title` and `RH2112MessageFormat`, both "Types with extension blocks should only expose extensions." | RH2112 header |
| `src/Reihitsu.Analyzer.Package/README.MD` | Row for RH2112, without code fix and formatter | RH2112 header |
| `Reihitsu.sln` | Entry for the rule page | none (repository convention) |
| `.editorconfig` | `dotnet_diagnostic.RH2112.severity = warning`, as every other rule has | none (repository convention) |

The rule page was already written by the spec author and is unchanged.

## Policy owners
- The part of a partial member that carries the diagnostic (SHARED-DIAG-012), `git grep -n "PartialMemberUtilities\." -- src`: one owner, `PartialMemberUtilities`; reused through `TryGetParts` and `SelectReportedPart`, as RH2004 does.
- Position of a member's name, `git grep -n "GetDiagnosticLocation" -- src`: `OrderingDeclarationUtilities.GetDiagnosticLocation`, reused. RH2004 holds a private copy, `GetDiagnosticLocation`, that predates this run.
- Recognizing an extension block, `git grep -n "IsExtension\b" -- src`: no helper; `ExtensionDocumentation` and RH4122 read the compiler's `INamedTypeSymbol.IsExtension`, and so does this rule.
- Static and accessibility of a nested partial class: read from the symbol, which combines all parts. `NestedTypeAnalyzerHelper.IsStaticType` maps a declaration to that same symbol and is not needed where the symbol is at hand.

## Production diff size
 3 files changed, 147 insertions(+). New type: `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer`. No new public member or shared helper besides it.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change, `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2112"`: build fails with CS0246 for the missing analyzer, as the test handover says.
- After it, the same command: 40 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH2112"`: 2 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer` with the RH2112 tests, `Reihitsu.Analyzer.Test.SelfHosting`, `AnalyzerResourcesTests`, `AnalyzerPackageMetadataTests`, and `RuleDocumentation`: 60 passed, 0 failed.
- The check for `IsImplicitlyDeclared` is needed: with it removed, 35 of the 40 tests fail. It was restored before the runs above that follow the first green one.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
