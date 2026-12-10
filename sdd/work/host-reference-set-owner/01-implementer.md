Role: implementer
Commit: (see the commit that adds this file)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs` | Moved from `tests/Reihitsu.Analyzer.Test/Base/` (git rename), made `public`, namespace `Reihitsu.Formatter.Test.Helpers`. New `GetPaths()` returns the host paths with empty entries skipped (decision 2); `Create()` builds its references from `GetPaths()`. Summary no longer crefs the Analyzer.Test-only `TestReferenceAssemblies` | Issue #2082; lead decisions 1, 2 |
| 10 Analyzer.Test callers (`AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, `TargetAttributePlacementCodeFixProviderBaseCostTests.cs`, `SpeculativeRebindingHelperTests.cs`, `RH5048…AnalyzerTests.cs`, `RH5101…CodeFixCostTests.cs`, `RH5109…CodeFixCostTests.cs`, `RH4102…`, `RH4109…`, `RH4115…AnalyzerTests.cs`, `RuleDocumentationExampleVerifier.cs`) | Type alias `using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;`. A namespace import is not possible: `RequirementAttribute` exists in both `Reihitsu.Analyzer.Test.Base` and `Reihitsu.Formatter.Test.Helpers` (CS0104); the alias form follows the existing precedent in `RH6001KeywordsMustBeSpacedCorrectlyFormatterTests.cs`. Four files lost a `using Reihitsu.Analyzer.Test.Base;` that only served the moved helper | Decision 1 |
| `tests/Reihitsu.Formatter.Test/Unit/Pipeline/PipelineInvariantTests.cs` | `Compile` calls `HostMetadataReferences.Create()` instead of its copy | Decision 1 |
| `tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerViolationReportTests.cs` | `CreateCompilation` calls `HostMetadataReferences.Create()` | Decision 1 |
| `tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs` | `AddTrustedPlatformAssemblyReferences` iterates `HostMetadataReferences.GetPaths()` (it needs paths, not references) | Decision 1 |
| `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs` | Comment at the kept copy stating why it stays separate; the copy now also skips empty entries (`StringSplitOptions.RemoveEmptyEntries`), so its policy matches the owner's | Decision 1, 2 |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | Comment only at the kept copy (shipped tool must not reference a test project); it already skips empty entries | Decision 1 |

## Policy owners
`rg -n TRUSTED_PLATFORM_ASSEMBLIES --glob '*.cs'` after the change: the owner `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs`, and the two documented copies `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs` and `src/Reihitsu.Tooling/FixtureRunner.cs`. No other copy remains.

## Production diff size
`git diff --shortstat origin/main -- src`: 1 file changed, 3 insertions(+) (comment only). No new type; the moved helper is test code and became `public` with one new public member, `GetPaths()`, which decision 1 anticipated.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug` (default run): Analyzer.Test 14894 passed; Formatter.Test 9152 passed; Core.Test 1009 passed; Cli.Test 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling.Test 336 passed; Playground.Test 175 passed. No failures.
- `scripts/test.sh --configuration Debug --no-build --project selfhosting --filter "FullyQualifiedName~AnalyzerViolationReportTests"`: 10 passed.
- `scripts/test.sh --configuration Debug --no-build --project selfhosting --filter "Name~RH2008|FullyQualifiedName~LineCountSelfHostingTests"` (exercises `SelfHostingSolution`'s compilation and its no-error assertion): 15 passed.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.

## Disputed tests or scope
_None._ Small extension beyond the bare comment the lead named: the Core.Test copy was aligned to skip empty entries, so neither kept copy differs from the owner's policy (the drift the issue names). One-argument change in a test helper.

## Architecture findings
_None._

## Follow-up candidates
_None._
