Role: auditor
Commit: ef50ae409855af586b5a585db2fb6a351e153dba
Verdict: findings

## Scope
Full audit. Head `ef50ae409855af586b5a585db2fb6a351e153dba` (checked out, clean tree); `origin/main` `9be4ad2b9c65d558c1822536c309e10a1c84c310` (fetched; an ancestor of the head). The diff `origin/main...HEAD` is what `01-implementer.md` and `04-implementer.md` describe: the 10 `ReferenceAssemblies.Net.Net90` sites in 8 files and the 4 per-test `Net110ReferenceAssemblies.Value` assignments in RH1001/RH1002 now use `TestReferenceAssemblies.Value` (renamed from `Net110ReferenceAssemblies`), and the `scripts/README.md` paragraph and the `scripts/compile-fixture.sh` header are rewritten. No `src/` change. `scripts/lane-check.sh tooling`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Issue thoenissen/Reihitsu#2016 goals: no test names `ReferenceAssemblies.Net.Net90` (rg: none); the verifier-based tests compile against .NET 11 through one member (`Base/TestReferenceAssemblies.cs`); the only test that keeps its own set is `RH2001...VerifyNoFixIsOfferedForIntPropertiesWhenTargetingNetStandard20` (.NET Standard 2.0, named in the test and in the RH2001 spec example as the reason); the testing package was not changed; `scripts/README.md` names the shared .NET 11 framework and the one remaining difference. The validator's default run is the "default test run passes" item.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsAnalyzerTests.cs` lines 1378, 1409, 1442; `Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` line 938; `Base/UnionSupport.cs` summary (lines 9-12); `Ordering/RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests.cs` summaries of `IsClosedTypeAttributeSource` (lines 24-26), `ClosedTypes` (2062-2064), `ClosedTypesInFix` (2072-2074) | FC-031 (text describing the previous state); class: test workarounds justified by a gap of the replaced .NET 9 reference set | – | PR-introduced | The PR moved every verifier test to `Microsoft.NETCore.App.Ref` 11.0.0, whose `ref/net11.0/System.Runtime.dll` declares `UnionAttribute`, `IUnion`, and `IsClosedTypeAttribute` (checked in `/tmp/test-packages/microsoft.netcore.app.ref/11.0.0/`). Since then these comments state a false reason. (a) The four `// The .NET 9 reference assemblies lack the union runtime types (CS0518, CS0656), so compiler diagnostics are not verified` lines justify `test.CompilerDiagnostics = CompilerDiagnostics.None`. The tests no longer use .NET 9. With the comment and the `None` setting removed, all four pass with compiler diagnostics verified (focused run in a scratch copy of the head, filter `RH7101DoNotCombineFieldsAnalyzerTests.VerifyCombined\|RH5404ElementMustNotBeOnSingleLineAnalyzerTests`: 52 passed, 0 failed). So these four tests now verify less than they can, for a reason that no longer holds. (b) `UnionSupport`'s summary says the analyzer tests compile against the .NET 9 reference assemblies, which lack the union types; both statements are false now. (c) RH7105's three summaries say the verifier's reference assemblies do not declare `IsClosedTypeAttribute` and that the source declaration is needed for `closed` declarations to compile. With both helpers emptied, all 78 RH7105 tests pass (same scratch copy). No handover or `00-lead.md` decision names member (c). Decision 3 covers (a) and (b) as a follow-up, sized by `UnionSupport`'s 62 user files. Members that hold: `scripts/README.md`, the `scripts/compile-fixture.sh` header, `Base/TestReferenceAssemblies.cs`, `Base/CompiledAssemblyReference.cs`, the RH2001 .NET Standard 2.0 test, the RH8501 source-declared `UnconditionalSuppressMessageAttribute` test (deliberate: it models an older-framework library), and RH4109's `Lib(net9.0)` project label (a project name in a TPA-based ad-hoc solution, not a reference set) | Make the text true, at the smallest cost: (a) delete the four comments together with their `CompilerDiagnostics.None` (4 one-line edits in 2 files, verified green). (c) Delete the in-source `IsClosedTypeAttribute` declaration and the two helpers' additions, or at least the false sentences in the three summaries (one file, verified green with the additions gone). (b) Removing `UnionSupport` (62 files, 193 call sites) is the lead's to take in or keep as the decision-3 follow-up. If it stays, its summary still makes a false claim in the PR. |

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption; it changes only which reference set the test harness passes to the compiler._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The reference set verifier-based analyzer tests compile against (`rg -n "ReferenceAssemblies" tests src scripts`, plus `--hidden` for `.claude/` and `.github/`) | `tests/Reihitsu.Analyzer.Test/Base/TestReferenceAssemblies.cs` `TestReferenceAssemblies.Value`. Users: both `AnalyzerTestsBase` constructors, `CompiledAssemblyReference.CreateAsync`, `CodeFixInteractionTests` (3), `CodeFixWarningWaveCheckTests`, RH5115, RH5307, RH4102. One deliberate override: `RH2001...WhenTargetingNetStandard20` (`ReferenceAssemblies.NetStandard.NetStandard20`; the reason is in the test name and the RH2001 spec example) | One owner; holds |
| The reference set of ad-hoc compilations and workspaces (a different policy: the host's `TRUSTED_PLATFORM_ASSEMBLIES`, which includes Roslyn and Reihitsu) | Private helpers: `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs:609` `GetMetadataReferences`, `Core/SpeculativeRebindingHelperTests.cs:124`, `SelfHosting/Utilities/RuleDocumentationExampleVerifier.cs:272`, `Naming/RH4115LocalVariableCasingAnalyzerTests.cs:2660`, inline in `Naming/RH4102EventNameCasingAnalyzerTests.cs:1289`, `Naming/RH4109PublicFieldCasingAnalyzerTests.cs:610`, `Formatting/RH5048...AnalyzerTests.cs:657`. `Clarity/RH3002...AmbiguousShapeTests.cs:77` compiles with no references (syntax-only bound test) | Not this run's policy: these follow the host framework, so a framework change needs no edit there, and the issue scoped the `Net90` sites. The seven copies of one helper are pre-existing duplication; see *Follow-up candidates* |
| What `scripts/README.md` and `scripts/compile-fixture.sh` say about the tests' reference set | `scripts/README.md` line 103; `scripts/compile-fixture.sh` lines 8-12; `Base/TestReferenceAssemblies.cs` summary | Consistent: all three say the tests use .NET 11 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH1001 `test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview))` test (line ~1702), RH1002 tests at lines ~1549, ~1974, ~2020 (per-test .NET 11 assignment removed) | Their sources (`LeftJoin`, `RightJoin`, `FullJoin`, `CreateRangeWithOverwrite`, `FrozenDictionary.Create`, comparer-taking builders) compile through the base default, and the expected diagnostic counts (16, 34, none, 15) are unchanged | With the base default back on a .NET 9 set, these members do not exist (`01-implementer.md` and the issue). Compiler diagnostics stay verified (no `CompilerDiagnostics.None` in these calls), so the tests fail with compile errors. They therefore pin the shared member's framework | `AnalyzerTestsBase<TAnalyzer>.Verify` → `CSharpAnalyzerVerifierTest` | Adequate |
| The 10 re-pointed sites (bases, `CompiledAssemblyReference`, `CodeFixInteractionTests` ×3, `CodeFixWarningWaveCheckTests`, RH5115, RH5307, RH4102) | Same assertions as before, compiled against .NET 11 | Any expectation that depended on a .NET 9-only framework fact would have flipped. The implementer's full analyzer run at 3628e91 (12760 passed) shows none did, and later commits changed only comments and Markdown (FC-032 does not apply) | unchanged | Adequate |
| RH7101 ×3 and RH5404 ×1 union tests (unchanged lines, PR-affected justification) | The fix result is as expected | A fix output that does not compile is not caught, because `CompilerDiagnostics.None` is set. Compiler diagnostics could be verified now (verified green) | `Verify` with `CompilerDiagnostics.None` | Weaker than possible since the PR; part of Finding 1 |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044: no guard or predicate added or changed.
- FC-004, FC-005, FC-019, FC-020, FC-021 and the trivia matrices: no rewrite, phase, or code fix changed.
- FC-006, FC-022 to FC-029, FC-036 and their matrices: no production change. Test inputs and expected outputs are byte-identical apart from the reference set.
- FC-007 to FC-009, FC-018, FC-030, FC-043: no code fix changed.
- FC-010 to FC-014: no formatter or analyzer change.
- FC-038 to FC-042: no unsupported shape declared or touched.
- FC-015: checked under *Policy ownership*; one owner.
- FC-016: checked as Finding 1's class enumeration: every test-side workaround for a framework gap (`namespace System.*` declarations in test sources, `CompilerDiagnostics.None` with a framework reason, `ReferenceAssemblies` overrides).
- FC-017: checked under *Assertion adequacy*.
- FC-031: Finding 1. The changed summary of `TestReferenceAssemblies` and the changed script and README text describe the new state.
- FC-032: the implementer's suite results were gathered at 3628e91. Every later commit changes only `scripts/compile-fixture.sh` comments and `sdd/work/` Markdown, and the cleaner formatted 0 files.
- FC-033, FC-034, FC-035: no reproduction or new expected value.
- FC-037: the only comment-only change is in a Bash script. `verify-text-only.sh` covers C#, and the C# part of the diff is not claimed text-only.
- Check 10: no expected value of a visible surface added or changed. Check 11: no production special case. Check 9: every path is in the issue's scope or is the run's `sdd/work/`; the lane check confirms tooling.

## Architecture findings
_None._

## Hints
- `sdd/specs/analyzer/RH2001.md` line 254 ("declared `readonly` in the referenced framework, here `int` in .NET 9"): the example's test now compiles against .NET 11. The sentence is still true, since `int` is `readonly` in both, and line 512 already says "current .NET". Changing the spec is outside the tooling lane and not needed.
- `scripts/README.md` says "the tests do not reference Roslyn or the Reihitsu assemblies". That holds for the verifier path, which every spec-example test goes through. The TPA-based helpers listed under *Policy ownership* (for example the ad-hoc code-fix project in `AnalyzerTestsBase{TAnalyzer,TCodeFix}` and `RuleDocumentationExampleVerifier`) do reference them. The paragraph's conclusion, that such a fixture still fails in a test, still holds, because the verifier path fails.

## Follow-up candidates
- Seven private copies of the `TRUSTED_PLATFORM_ASSEMBLIES` metadata-reference helper in `tests/Reihitsu.Analyzer.Test` (paths under *Policy ownership*). Structural cause: one policy, the host reference set of ad-hoc compilations, is stated in seven places. This is pre-existing and unrelated to the run's policy.
- If the lead keeps decision 3: the `UnionSupport` follow-up should also name the RH7105 `IsClosedTypeAttribute` workaround (member (c) of Finding 1), unless that member is fixed in the run.
