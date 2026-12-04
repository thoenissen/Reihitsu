Role: skeptic
Commit: 284424d57338072a12d0446cad870e64a3ec108c
Verdict: proceed

## Premise

Real. My prompt carried no intended fix or hoped-for verdict, so there was nothing to set aside. The issue is test maintenance, not a behavior report, so *Supported inputs* reachability does not apply: no production caller is involved and no visible surface reaches these helpers. The premise is that seven private copies of one reference policy exist in `tests/Reihitsu.Analyzer.Test`. `rg TRUSTED_PLATFORM_ASSEMBLIES tests/Reihitsu.Analyzer.Test` confirms exactly the seven files the issue lists, and no others in that project:

| Site | Shape | Null `TRUSTED_PLATFORM_ASSEMBLIES` | Result |
|---|---|---|---|
| `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs:644` `GetMetadataReferences()` | method | `?? []` (empty) | lazy `IEnumerable<MetadataReference>` |
| `Core/SpeculativeRebindingHelperTests.cs:124` `GetMetadataReferences()` | method | `?? []` | `MetadataReference[]` (materialized) |
| `SelfHosting/Utilities/RuleDocumentationExampleVerifier.cs:272` `GetMetadataReferences()` | method, 2 callers (lines 214, 264) | `?? []` | lazy `IEnumerable` |
| `Naming/RH4115LocalVariableCasingAnalyzerTests.cs:2660` `GetMetadataReferences()` | method, 4 callers (2347, 2413, 2514, 2599) | `?? []` | lazy `IEnumerable` (`static` lambda) |
| `Naming/RH4102EventNameCasingAnalyzerTests.cs:1288` in `CreateEventSolution` | inline | `?? []` | lazy `IEnumerable` |
| `Naming/RH4109PublicFieldCasingAnalyzerTests.cs:610` in `ApplyFixInMultiTargetSolutionAsync` | inline | `?? []` | `List`, materialized once and shared by every `ProjectInfo` of a multi-project solution |
| `Formatting/RH5048...AnalyzerTests.cs:657` in `GetAnalyzerDiagnosticsAsync` | inline | hard cast, so it throws `NullReferenceException` | lazy `IEnumerable` |

None of the differences is on purpose. Every site states the same policy: split the host's `TRUSTED_PLATFORM_ASSEMBLIES` on `Path.PathSeparator` (none uses `RemoveEmptyEntries`) and call `MetadataReference.CreateFromFile` per path. They differ only in null handling and in whether the result is materialized. Those are the drift the issue predicts, with no comment at any site that explains a difference. So no site "must differ" in the sense of the Done-when item.

The one difference a consolidation must keep is RH4109's. It materializes the set once and hands the same `MetadataReference` instances to every project of a linked-document, multi-target solution. Whether per-project instances would change Roslyn's result there is not established (I did not run it). The consolidated site must therefore still pass one materialized set to all projects of that solution, for example a helper that returns a materialized collection which the site calls once per solution.

The other policy in the project, `TestReferenceAssemblies.Value` (`Base/TestReferenceAssemblies.cs`, .NET 11 reference assemblies used by the verifier and `Base/CompiledAssemblyReference.cs`), is a different policy and stays separate, as the issue says.

## Mechanism and candidates

_N/A._ This is not a bug. It is a rule stated in seven places.

## Breaking inputs

No production code changes, so no failure class from `failure-classes.md` reaches the changed code. Coverage-first: the existing tests that go through each of the seven sites already pin their behavior. Each one compiles through the host reference set and asserts diagnostics, fixed text, or compile errors. The consolidation needs no new test, and the analyzer test project's full pass is the check, because it exercises every site:

- `AnalyzerTestsBase{TAnalyzer,TCodeFix}`: every derived test that uses the ad-hoc code-fix helper near line 602.
- `SpeculativeRebindingHelperTests`: its own tests.
- `RuleDocumentationExampleVerifier`: the rule-documentation self-hosting tests.
- RH4115, RH4102, RH4109, RH5048: the tests of those classes that call the named methods.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | not involved |
| Formatter phase | not involved |
| Code fix / Fix All | not involved |
| `Reihitsu.Core` | not involved |
| Rule doc / spec | not involved |
| Tests (`tests/Reihitsu.Analyzer.Test`) | must change: one helper in `Base/`, seven sites call it |

## Refuse option

Refusing means leaving the seven copies as they are. It costs nothing now, but the next change to the policy needs seven edits, and the copies have already drifted (two null behaviors, two result shapes). The requested change is small: one internal static helper of a few lines next to `TestReferenceAssemblies` in `Base/`, with each site losing two to five lines. No production lines and no new mechanism. Declaring a shape unsupported does not apply, because no shape is involved. A simpler option would be to reuse an existing helper. `rg` finds none in `tests/Reihitsu.Analyzer.Test` or `src/Reihitsu.Core`, and `src/Reihitsu.Tooling/FixtureRunner.cs:521` is production tooling, not a test helper to depend on. _None._

## Output questions

_None._ Nothing visible is involved.

## Internal choices

1. **Null `TRUSTED_PLATFORM_ASSEMBLIES`.** Six sites return an empty set and RH5048 throws. On CoreCLR under `dotnet test` the value is always set, so neither branch runs. I recommend the majority behavior (`?? []`) so that the change stays a pure consolidation. The alternative is to throw a clear `InvalidOperationException`, which would fail loudly instead of compiling without a corlib. Either choice is fine because the case is unreachable in this test host.
2. **Result shape.** I recommend that the helper return a materialized collection (array or `ImmutableArray`), not a lazy `IEnumerable`. That keeps RH4109's one-set-per-solution sharing without a site-side `.ToList()`, and it makes every caller's enumeration count irrelevant. Every current consumer (`ProjectInfo.Create`, `AddMetadataReferences`, `AddReferences`, `CSharpCompilation.Create`) accepts `IEnumerable<MetadataReference>`, so call sites compile unchanged.
3. **Caching the set in a static field.** I recommend against it. It would change how many times files are opened and how long they stay mapped across the whole test run. That is more than the issue asks, and a fresh set per call is what every site does today.

## Issue goals

- "One helper owns the host-reference-set policy": keep.
- "the seven sites call it (or a site that must differ says why)": keep. No site must differ (see Premise). RH4109's single materialization per solution is kept by the call pattern, not by a separate policy.
- "the analyzer test project passes": keep.

None of these changes visible output.

## Architecture findings

_None for the run._ The issue itself is the structural cause ("one rule is stated in more than one place"), and the run removes it within its own scope.

## Follow-up candidates

- The same policy is copied in five more places outside `Reihitsu.Analyzer.Test`:
  - `tests/Reihitsu.Formatter.Test/Unit/Pipeline/PipelineInvariantTests.cs:277`
  - `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:773`
  - `tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerViolationReportTests.cs:234` (the only copy using `RemoveEmptyEntries`)
  - `tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:534`
  - `src/Reihitsu.Tooling/FixtureRunner.cs:521`

  They live in separate assemblies. `Reihitsu.Formatter.Test` is referenced by `Reihitsu.Analyzer.Test` and `Reihitsu.SelfHosting.Test`, so it could in principle host one public helper for three projects. Core.Test and the Tooling project could not share it without a new shared test project. I rate this low value and do not recommend filing it unless the lead wants cross-project consolidation. It is out of this run's scope either way.
