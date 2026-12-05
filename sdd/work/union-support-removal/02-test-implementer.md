Role: test implementer
Commit: 9390c43f48938daa90e6ee0b108df249fb93a01c
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. This is a tests-lane run with no implementer, so the change itself is test code: I removed the helper, its call sites, and the `CompilerDiagnostics.None` sites, and I added the new expectations. I made no production change.

## What changed

- **Deleted** `tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs`. All 62 user files no longer reference it. I removed 196 `var unionSupport = await UnionSupport.GetReferenceAsync();` lines, every `AdditionalReferences.Add(unionSupport)` and `AdditionalReferences.Add(UnionSupport.GetReference())`, and the configure argument wherever it became empty. Where a block lambda was left with one statement, I turned it into an expression lambda. `rg -i unionsupport tests` finds nothing.
- **Kept** `CompiledAssemblyReference` (decision 3).
- **Covered all 57 `CompilerDiagnostics.None` sites** in methods that referenced the helper (decision 1). I removed all 57, ran the 8 classes, and decided each site by the result (`/tmp` run, 36 failed, 138 passed, matching the skeptic's lists exactly):
  - **21 removed:** green with compiler errors verified.
  - **26 CS1569-only sites, plus the 5 default-mode CS0260/CS0101 sites (31):** CS1569 has no location and a Roslyn-internal NRE message, so these call the new shared helper `UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics`. Its XML summary is the one statement of the reason (CS1569 is a compiler defect in the documentation-comment writer, not an outcome of the analyzer). This applies decision 2 as "one statement" for the whole test project instead of one per file, so there are no 8 private copies (FC-016). The 5 default-mode CS0260/CS0101 sites also hit CS1569, so they cannot verify compiler errors either, and they use the same helper.
  - **5 parse-mode CS0260/CS0101 sites:** `None` was removed and the compiler error is expected explicitly, with location and arguments, via `DiagnosticResult.CompilerError(...)` (decision 2).
- No `CompilerDiagnostics.None` remains in the 8 files (RH8030, RH8035, RH8036, RH8108, RH8109, RH8110, RH8111, RH8203).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8035 `VerifyNoDiagnosticForUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElementInParseMode`, now expects `CS0260` at (2,14)-(2,19), `Shape` | FC-017 (tags unchanged: RH8035-001, SHARED-DOC-019) | `Verify(source, onConfigure, expected)` | pass |
| RH8035 `VerifyNoDiagnosticForUnionDeclaredTwiceWithoutPartialModifierWhoseOtherDeclarationHoldsParamElementInParseMode`, now expects `CS0101` at `/0/Test1.cs` (2,14)-(2,19), `Shape`, `<global namespace>` | FC-017 (tags unchanged) | same | pass |
| RH8036 `VerifyNoDiagnosticForPrivateUnionWithoutPartialModifierWhosePartialDeclarationHoldsParamrefElementInParseMode`, now expects `CS0260` at (7,19)-(7,24), `Inner` | FC-017 (tags unchanged) | same | pass |
| RH8108 `VerifyNoDiagnosticForUndocumentedTypeParameterOfUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElementInParseMode`, now expects `CS0260` at (4,14)-(4,20), `Result` | FC-017 (tags unchanged) | same | pass |
| RH8203 `VerifyNoDiagnosticForInheritdocOnUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElementInParseMode`, now expects `CS0260` at (2,14)-(2,19), `Shape` | FC-017 (tags unchanged) | same | pass |
| The 21 removable sites (the skeptic's list in 01-skeptic.md), now verifying compiler errors | FC-017 | `Verify` | pass |
| The 31 CS1569 sites (the skeptic's 26 + 5 default-mode CS0260/CS0101), now via the helper | FC-031 (reason stated) | `Verify` + `UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics` | pass |
| All tests in the 62 former helper users | FC-033 | unchanged | pass |

I added no new test method and changed no `Requirement` tag. The 5 expectations are new assertions on existing tests. Each was red before it was added (the run without `None` reported an unexpected `CS0260`/`CS0101` at exactly these spans) and green after. The 31 helper sites were red with only CS1569 (or CS1569 plus the deliberate CS0260/CS0101) before the helper was applied.

## Scenarios (bug fix)
_N/A._ This run is not a bug fix.

## Not covered, and why
- **The union tests without the helper:** pinned by the existing tests. The full analyzer project passes without `UnionSupport` (13824/13824), so I wrote no new test (`coverage-first.md`).
- **The CS1569 expectation as a `DiagnosticResult`:** deliberately not written (decision 2). It has no location, and its message text is a `NullReferenceException` string from inside Roslyn.
- **Matrices, line endings, Fix All, formatter idempotency:** not applicable. No analyzer, code fix, or formatter changes. The two Fix All scenarios (RH4012, RH5418) only lost their reference configuration and pass.
- **FC-031:** `rg -i "union support|support assembly|runtime support|IUnion|UnionAttribute"` over `tests`, `sdd/specs`, `documentation`, `scripts`, and `squad` (excluding `squad/notes`) finds no stale statement. The only `UnionAttribute` hits are formatter test names about union attribute lists.
- **Unused usings:** every changed file that keeps `using Microsoft.CodeAnalysis.Testing;` still uses a type from it. The Release build has 0 warnings, 0 errors.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8030Element|FullyQualifiedName~RH8035NonPrivateUnions|FullyQualifiedName~RH8036PrivateUnions|FullyQualifiedName~RH8108Generic|FullyQualifiedName~RH8109Generic|FullyQualifiedName~RH8110Generic|FullyQualifiedName~RH8111Generic|FullyQualifiedName~RH8203Inheritdoc"
scripts/test.sh --project analyzer
scripts/test.sh --project architecture
```
Results on the working tree: 174/174, 13824/13824, 282/282. `scripts/build.sh`: 0 warnings, 0 errors. I ran `scripts/format.sh --force` over all changed files; it changed only the new helper file.

## Follow-up candidates
_None._ CS1569 is a Roslyn defect outside this repository (01-skeptic.md).
