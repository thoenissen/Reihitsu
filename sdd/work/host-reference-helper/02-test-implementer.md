Role: test implementer
Commit: 009183cfdd7d771f059855aa37d51431d55b2cc7
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. The lane is tests and there is no implementer, so the consolidation is in this commit. It changes test code only, under `tests/Reihitsu.Analyzer.Test/`.

## Change

- New `tests/Reihitsu.Analyzer.Test/Base/HostMetadataReferences.cs`: `internal static MetadataReference[] Create()`. It splits `AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string` on `Path.PathSeparator`, uses `?? []` when the variable is missing (decision 1), and returns a materialized array (decision 2) with no static cache (decision 3). Its doc comment says that this set is separate from `TestReferenceAssemblies`.
- The seven sites now call it, and none needed to state an exception (decision 4):
  - The private `GetMetadataReferences()` was removed and its callers were redirected in four files: `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs` (1 caller), `Core/SpeculativeRebindingHelperTests.cs` (1), `SelfHosting/Utilities/RuleDocumentationExampleVerifier.cs` (2), and `Naming/RH4115LocalVariableCasingAnalyzerTests.cs` (4).
  - The inline copy was replaced with `var references = HostMetadataReferences.Create();` in three files: `Naming/RH4102EventNameCasingAnalyzerTests.cs`, `Naming/RH4109PublicFieldCasingAnalyzerTests.cs`, and `Formatting/RH5048CommentsMustNotBePlacedBeforeFirstCallOfWrappedChainAnalyzerTests.cs`.
  - RH4109 still calls the helper once per solution and passes that one array to every `ProjectInfo`, so it keeps sharing one reference set across the solution.
  - RH5048 used to throw when the variable was missing. It now gets `?? []` like the other sites; under `dotnet test` the variable is always set.
- `using` directives the change left unused were removed, and `using Reihitsu.Analyzer.Test.Base;` was added where needed. Each removal was confirmed by a build: the ones a build rejected were restored.
- `rg TRUSTED_PLATFORM_ASSEMBLIES tests/Reihitsu.Analyzer.Test` now finds only `Base/HostMetadataReferences.cs`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| _No new test._ The existing tests through all seven sites pin the behavior (see below) | — | — | — |

## Scenarios (bug fix)
_N/A_: this is not a bug fix.

## Not covered, and why
- **No new test.** This follows coverage-first, as `01-skeptic.md` *Breaking inputs* says. Every site is exercised by existing tests that compile through the host reference set and assert diagnostics, fixed text, or compile errors:
  - the ad-hoc code-fix path of `AnalyzerTestsBase`;
  - `SpeculativeRebindingHelperTests`;
  - the rule-documentation self-hosting tests through `RuleDocumentationExampleVerifier`;
  - the RH4115, RH4102, RH4109 (multi-target solution), and RH5048 tests that call the changed methods.

  The full analyzer test project passes: 13484 passed, 0 failed.
- **No failure classes.** No production code changes, so none from the catalog can reach the changed code.
- **Missing `TRUSTED_PLATFORM_ASSEMBLIES` branch.** No test covers it. The test host never takes it, and a test would have to change process-wide `AppContext` data.
- **No requirement tags.** The run adds no spec.

## Commands
- `scripts/build.sh` (the Release build has 0 warnings and 0 errors)
- `scripts/format.sh` over the eight changed files, which formatted 0 of 8
- `scripts/test.sh --project analyzer`: 13484 passed, 0 failed

## Follow-up candidates
_None_ beyond the five cross-project copies that `00-lead.md` already lists.
