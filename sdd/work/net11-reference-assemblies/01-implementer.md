Role: implementer
Commit: 3628e914d499449b2fd8f909f831c6db0f097661
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.Analyzer.Test/Base/TestReferenceAssemblies.cs` (renamed from `Net110ReferenceAssemblies.cs`) | The one shared reference set: class `TestReferenceAssemblies`, member `Value` (`net11.0`, `Microsoft.NETCore.App.Ref` 11.0.0, `ref/net11.0`). Renamed to a framework-neutral name so the next framework change is a one-line change; summary rewritten | Issue #2016 goal 1, 2 |
| `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer}.cs`, `AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, `Base/CompiledAssemblyReference.cs`, `Shared/CodeFixInteractionTests.cs` (3 sites), `Verifiers/CodeFixWarningWaveCheckTests.cs` (+ `using Reihitsu.Analyzer.Test.Base;`), `Formatting/RH5115...Tests.cs`, `Formatting/RH5307...Tests.cs`, `Naming/RH4102...Tests.cs` | `ReferenceAssemblies.Net.Net90` replaced by `TestReferenceAssemblies.Value` at all 10 sites | Goal 1, 2 |
| `tests/Reihitsu.Analyzer.Test/Performance/RH1001...Tests.cs` (1 site), `RH1002...Tests.cs` (3 sites) | Per-test `test.ReferenceAssemblies = Net110ReferenceAssemblies.Value` removed; the base default now supplies the same set. Inputs, expected diagnostics, and the RH1001 language-version transform unchanged | Goal 2 |
| `scripts/README.md`, *The fixture compiler* | States that the tooling and the analyzer tests share the .NET 11 framework; the one remaining difference is the Roslyn and Reihitsu references, which do not matter for spec examples | Goal 3 |

The testing package (`Microsoft.CodeAnalysis.*.Testing` 1.1.4) was not changed: the existing explicit `ReferenceAssemblies` declaration already resolves the 11.0.0 pack, so raising the package was not the simpler path. No test needs a different set, so no site keeps its own.

## Policy owners
`rg -n "ReferenceAssemblies\.Net\.|Net110ReferenceAssemblies|new ReferenceAssemblies\(" tests src` — after the change the only owner is `tests/Reihitsu.Analyzer.Test/Base/TestReferenceAssemblies.cs`; every other hit is a `TestReferenceAssemblies.Value` use.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no production change). No new type; one renamed test type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 12760, Skipped: 0, Total: 12760`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281, Skipped: 0, Total: 281`
- `scripts/build.sh` (Release): 0 warnings, 0 errors

No test changed outcome on .NET 11.

## Disputed tests or scope
- Adjacent-fix candidate (stale test comments and helper, not changed): the .NET 11 reference pack's `System.Runtime.dll` declares the union runtime types (`System.Runtime.CompilerServices.UnionAttribute`, `IUnion`), and `scripts/compile-fixture.sh` compiles `public union U7(int, string) { ... }` on .NET 11 without error. So the premise of `tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs` (its summary says the .NET 9 reference assemblies lack those types) and of four comments — `Formatting/RH7101DoNotCombineFieldsAnalyzerTests.cs` lines 1378, 1409, 1442 and `Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` line 938, each "The .NET 9 reference assemblies lack the union runtime types (CS0518, CS0656), so compiler diagnostics are not verified" next to `test.CompilerDiagnostics = CompilerDiagnostics.None` — no longer holds. The tests still pass (the core library's types win over the duplicate support assembly). Removing `UnionSupport` touches its users in about 60 test files, and turning compiler diagnostics back on in those four tests changes test configuration; both are the test implementer's or a follow-up's, not mine. Size: the four comments plus `CompilerDiagnostics.None` are 4 small edits; `UnionSupport` removal is ~60 files.

## Architecture findings
_None._

## Follow-up candidates
- Remove `UnionSupport` and the `CompilerDiagnostics.None` workarounds for unions in the analyzer tests now that the .NET 11 reference assemblies carry the union runtime types (unless the lead takes it as the adjacent fix above).
