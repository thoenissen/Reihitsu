Role: skeptic
Commit: 138e0956aa05ea8c0edec9d81e2bcdd1d3fa0a55
Verdict: proceed narrower

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside.

## Premise

thoenissen/Reihitsu#2037 makes two claims, and they have different outcomes.

**Claim 1: `UnionSupport` is dead weight. Real.** I tested it in a throwaway `git worktree` of the commit above, outside `/home/user/Reihitsu`, and deleted the worktree afterwards. I replaced the source of `UnionSupport.SupportSource` with `namespace SkepticEmpty { }`, so every one of the 62 users referenced an assembly that declares neither `IUnion` nor `UnionAttribute`. In the same run I deleted the `test.CompilerDiagnostics = CompilerDiagnostics.None;` lines of RH8030 and RH8108. Then I ran `scripts/test.sh --project analyzer`:

```
Failed!  - Failed:     8, Passed: 13816, Skipped:     0, Total: 13824 - Reihitsu.Analyzer.Test.dll (net11.0)
```

The 8 failures are exactly the RH8030/RH8108 tests whose `None` I had removed (see claim 2). Every other union test passes against the `Microsoft.NETCore.App.Ref` 11.0.0 reference assemblies alone. That includes both Fix All scenarios that use the synchronous `UnionSupport.GetReference()`: `RH4012UnionNameCasingAnalyzerTests` and `RH5418EmptyUnionsShouldUseSemicolonDeclarationsAnalyzerTests`.

The helper's footprint today: 62 user files. They hold 196 `await UnionSupport.GetReferenceAsync()` calls, each with one `test.TestState.AdditionalReferences.Add(unionSupport)`, plus the 2 `UnionSupport.GetReference()` calls in the Fix All scenarios. No production code references `IUnion` or `UnionAttribute` (`rg` over `src/`). `CompiledAssemblyReference` must stay, because the RH4102, RH4103, RH4112, RH4113, RH4114, RH4116, and RH4120 tests use it too.

**Claim 2: the `CompilerDiagnostics.None` settings in RH8030/RH8108 "may rest on the same premise". False.** None of them depends on `UnionSupport`. I ran a second pair of runs in two worktrees, both with `CompilerDiagnostics.None` removed from every test method that references `UnionSupport`:
- one with `UnionSupport` intact;
- one with it emptied as above.

Both ran `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8030Element|FullyQualifiedName~RH8035NonPrivateUnions|FullyQualifiedName~RH8036PrivateUnions|FullyQualifiedName~RH8108Generic|FullyQualifiedName~RH8109Generic|FullyQualifiedName~RH8110Generic|FullyQualifiedName~RH8111Generic|FullyQualifiedName~RH8203Inheritdoc"`. The results were identical:

```
Failed!  - Failed:    36, Passed:   138, Skipped:     0, Total:   174 - Reihitsu.Analyzer.Test.dll (net11.0)
```

Each of the 36 failures reports one or more of these compiler errors, never anything about the union runtime types:

- `// error CS1569: Error writing to XML documentation file: Object reference not set to an instance of an object.` This is Roslyn's documentation-comment writer failing, under the default (Diagnose) documentation mode, on a union whose documentation comment holds a `<param>`/`<paramref>` element. It is a compiler-internal failure.
- `// /0/Test0.cs(4,14): error CS0260: Missing partial modifier on declaration of type 'Result'; another partial declaration of this type exists`. The shape is deliberate: the tests named `...WithoutPartialModifier...`.
- `// /0/Test1.cs(2,14): error CS0101: The namespace '<global namespace>' already contains a definition for 'Shape'`. Also deliberate: the tests named `...DeclaredTwiceWithoutPartialModifier...`.

So the reasons still hold for 36 sites, and 21 sites pass with compiler errors verified (the test framework's default is `CompilerDiagnostics.Errors`; no base class changes it).

Reachability (`sdd/policy.md`, *Supported inputs*) does not apply: the run changes only test infrastructure, and no shipped surface or caller is involved.

## Mechanism and candidates

_N/A._ This is not a bug.

The issue's list of `None` sites is a partial enumeration of its own class (FC-016). The issue names RH8030 and RH8108, but the class "`CompilerDiagnostics.None` in a test method that references `UnionSupport`" has 57 sites in 8 files. I derived it by splitting every test file under `tests/` into methods and keeping each method that holds both `UnionSupport`/`unionSupport` and `CompilerDiagnostics.None`:

| File (`tests/Reihitsu.Analyzer.Test/Documentation/`) | Sites | Still needed | Removable |
|---|---|---|---|
| `RH8030ElementDocumentationMustHaveSummaryTextAnalyzerTests.cs` | 1 | 1 | 0 |
| `RH8035NonPrivateUnionsMustBeDocumentedAnalyzerTests.cs` | 20 | 11 | 9 |
| `RH8036PrivateUnionsMustBeDocumentedAnalyzerTests.cs` | 10 | 7 | 3 |
| `RH8108GenericTypeParametersMustBeDocumentedAnalyzerTests.cs` | 11 | 7 | 4 |
| `RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzerTests.cs` | 1 | 1 | 0 |
| `RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzerTests.cs` | 1 | 1 | 0 |
| `RH8111GenericTypeParameterDocumentationMustHaveTextAnalyzerTests.cs` | 1 | 1 | 0 |
| `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzerTests.cs` | 12 | 7 | 5 |
| **Total** | 57 | 36 | 21 |

None of the 57 carries a comment today. Union-source test files that never used the helper (`RH7101DoNotCombineFieldsAnalyzerTests.cs`, which was already cleaned up, and formatter, CLI, and tooling tests that parse only) hold no `None` that rests on this premise.

## Breaking inputs

Failure classes that reach this change:
- FC-016: the sibling `None` sites above.
- FC-031: a comment or summary that states the old reason.
- FC-033/FC-017: a test that stops verifying something it verified before.

No matrix of *Matrices for every change* applies: nothing removes tokens in production, and there is no code fix or formatter phase.

Every site below with its result, as line numbers on the commit above (method name; `P` = the test applies `ApplyDocumentationModeParseToTestProject`).

**Removable: passes with compiler errors verified (21)**
- RH8035 347 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsParamElementInParseMode` (P)
- RH8035 400 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsParamElementWithoutName`
- RH8035 508 `VerifyNoDiagnosticForPartialUnionWhoseOtherPartHoldsParamElement`
- RH8035 567 `VerifyNoDiagnosticForPartialUnionWhosePartInAnotherFileHoldsParamElement`
- RH8035 643 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCaseInParseMode` (P)
- RH8035 694 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsPrefixedParamElement`
- RH8035 725 `VerifyNoDiagnosticForPartialUnionWhosePartInAnotherFileHoldsUpperCaseParamrefElement`
- RH8035 785 `VerifyNoDiagnosticForUnionWhoseIncludedDocumentationHoldsSummaryAndParamElement`
- RH8035 821 `VerifyDiagnosticForUnionWhoseIncludedDocumentationHoldsOnlyParamElement`
- RH8036 346 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsParamrefElementInParseMode` (P)
- RH8036 469 `VerifyNoDiagnosticForPrivatePartialUnionWhoseOtherPartHoldsParamrefElement`
- RH8036 562 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsParamElementInAnotherLetterCaseInParseMode` (P)
- RH8108 465 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsParamElementInParseMode` (P)
- RH8108 562 `VerifyNoDiagnosticForPartialUnionWhoseOtherPartHoldsParamElement`
- RH8108 638 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCaseInParseMode` (P)
- RH8108 695 `VerifyNoDiagnosticForUndocumentedTypeParameterOfUnionWhoseDocumentationHoldsParamElementInAnotherLetterCaseInParseMode` (P)
- RH8203 1934 `VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParameterElementInParseMode` (P)
- RH8203 2036 `VerifyNoDiagnosticForInheritdocOnPartialUnionWhoseOtherPartHoldsParamElement`
- RH8203 2067 `VerifyNoDiagnosticForInheritdocOnPartialUnionWhosePartInAnotherFileHoldsParamrefElement`
- RH8203 2143 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCaseInParseMode` (P)
- RH8203 2201 `VerifyNoDiagnosticForInheritdocOnPartialUnionWhosePartInAnotherFileHoldsParamElementInAnotherLetterCase`

**Still needed: CS1569 only (26)**
- RH8030 759 `VerifyDiagnosticForUnionWithEmptySummaryWhoseDocumentationHoldsParamElement`
- RH8035 322 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsParamElement`
- RH8035 375 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsNestedParamrefElement`
- RH8035 429 `VerifyNoDiagnosticForUnionWhoseLaterDocumentationCommentHoldsParamElement`
- RH8035 480 `VerifyDiagnosticForUndocumentedUnionInBodyOfUnionWhoseDocumentationHoldsParamElement`
- RH8035 536 `VerifyNoDiagnosticForPartialUnionWhoseFirstPartHoldsParamrefElement`
- RH8035 605 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCase`
- RH8035 669 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsUpperCaseParamElement`
- RH8036 315 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsParamrefElement`
- RH8036 378 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsParamElement`
- RH8036 435 `VerifyDiagnosticForUndocumentedUnionInBodyOfUnionWhoseDocumentationHoldsParamElement`
- RH8036 500 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsMixedCaseParamrefElement`
- RH8036 531 `VerifyNoDiagnosticForPrivateUnionWhoseDocumentationHoldsParamElementInAnotherLetterCase`
- RH8108 437 `VerifyNoDiagnosticForUnionWhoseDocumentationHoldsParamElement`
- RH8108 495 `VerifyNoDiagnosticForUnionWhoseSummaryHoldsParamrefElement`
- RH8108 531 `VerifyDiagnosticForMethodInBodyOfUnionWhoseDocumentationHoldsParamElement`
- RH8108 600 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCase`
- RH8108 667 `VerifyNoDiagnosticForUndocumentedTypeParameterOfUnionWhoseDocumentationHoldsParamElementInAnotherLetterCase`
- RH8109 361 `VerifyDiagnosticsForUnionTypeParamElementsInWrongOrderWhoseDocumentationHoldsParamElement`
- RH8110 281 `VerifyDiagnosticForUnionTypeParamElementWithoutNameWhoseDocumentationHoldsParamElement`
- RH8111 296 `VerifyDiagnosticForUnionTypeParamElementWithoutTextWhoseDocumentationHoldsParamElement`
- RH8203 1901 `VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParameterElement`
- RH8203 1970 `VerifyNoDiagnosticForInheritdocOnUnionWhoseLaterDocumentationCommentHoldsParamElement`
- RH8203 2007 `VerifyDiagnosticForInheritdocOnUnionWithoutParameterElementAndInBodyOfRefusedUnion`
- RH8203 2105 `VerifyNoDiagnosticForUnionsWhoseParameterElementsAreWrittenInAnotherLetterCase`
- RH8203 2170 `VerifyNoDiagnosticForInheritdocOnUnionWhoseDocumentationHoldsParamElementInAnotherLetterCase`

**Still needed: CS0260, plus CS1569 in Diagnose mode (8)**
- RH8035 854 `VerifyNoDiagnosticForUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElement`
- RH8035 886 `...InParseMode` (P, CS0260 only)
- RH8036 598 `VerifyNoDiagnosticForPrivateUnionWithoutPartialModifierWhosePartialDeclarationHoldsParamrefElement`
- RH8036 633 `...InParseMode` (P, CS0260 only)
- RH8108 730 `VerifyNoDiagnosticForUndocumentedTypeParameterOfUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElement`
- RH8108 764 `...InParseMode` (P, CS0260 only)
- RH8203 2258 `VerifyNoDiagnosticForInheritdocOnUnionWithoutPartialModifierWhosePartialDeclarationInAnotherFileHoldsParamElement`
- RH8203 2290 `...InParseMode` (P, CS0260 only)

**Still needed: CS0101, plus CS1569 in Diagnose mode (2)**
- RH8035 919 `VerifyNoDiagnosticForUnionDeclaredTwiceWithoutPartialModifierWhoseOtherDeclarationHoldsParamElement`
- RH8035 951 `...InParseMode` (P, CS0101 only)

26 + 8 + 2 = 36 still needed; 21 + 36 = 57.

Other candidate inputs the test implementer must cover:
- **The union tests without the helper.** Already pinned: all 62 files' existing tests passed with the helper emptied (run 1 above). No new test is needed (`coverage-first.md`).
- **Stale statements of the old fact (FC-031).** `rg -i "support assembly|support types|runtime support|IUnion|UnionAttribute"` over `tests`, `scripts`, `sdd/specs`, `documentation`, and `squad` (outside `squad/notes/`) finds nothing besides `UnionSupport.cs` itself. `squad/notes/2026-11-29-net11-reference-assemblies.md` is a historical run note and is not a statement of current behavior.
- **Unused `using` directives once the helper calls and `None` lines go**, for example `Microsoft.CodeAnalysis.Testing` in a file that only used it for `CompilerDiagnostics`. The previous run's note (`squad/notes/2026-11-29-net11-reference-assemblies.md`, *Suggestions*) records that this class cost two audits. None found yet, because nothing is removed yet; the cleaner's IDE0005 check covers it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer (`src/Reihitsu.Analyzer`) | not involved |
| Code fixes, Fix All | not involved |
| Formatter phase | not involved |
| `Reihitsu.Core` | not involved |
| Rule docs, specs | not involved: no requirement or `Requirement` tag changes |
| `tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs` | must change (deleted) |
| The 62 user files (196 async + 2 sync call sites) | must change |
| The `None` sites in the 8 files above | must change: remove the 21, keep the 36 (see *Internal choices*) |
| `tests/Reihitsu.Analyzer.Test/Base/CompiledAssemblyReference.cs` | must stay (7 other users) |

## Refuse option

Not making the change at all costs nothing visible: the helper is redundant but harmless, and every test passes with it.

The requested change is test-only:
- removing about 200 call-site pairs and 1 file;
- 21 one-line `None` removals;
- comments or expectations on 36 sites.

A narrower option is to remove the helper and leave every `None` untouched. That drops the second "Done when" item, which rests on a false premise. The class is not about rare inputs; no `sdd/policy.md` *Code-fix coverage* trade-off applies. Declaring a shape unsupported is not an option: no formatter or code-fix shape is involved.

## Output questions

_None._ The run changes only tests of unchanged analyzer behavior. Every expected analyzer diagnostic stays as it is.

## Internal choices

1. **Scope of the `None` revisit: RH8030/RH8108 only (12 sites), or the whole class (57 sites in 8 files).** The issue's restriction to RH8030/RH8108 is an artefact of a partial enumeration. The other 45 sites rest on exactly the same reasons and sit next to the same helper calls that this run removes anyway. Recommend the whole class (FC-016).
2. **How to state the reason for each still-needed `None` (36 sites).**
   - (a) Keep `CompilerDiagnostics.None` and add a comment naming the compiler error(s) that hold: CS1569 under the default documentation mode for a union whose documentation holds a parameter element; CS0260/CS0101 for the deliberate missing-`partial`/duplicate shapes. This is the issue's own choice. It stays silent when Roslyn fixes CS1569, and `None` keeps hiding any other compiler error in the input.
   - (b) Verify compiler errors and add the expected compiler diagnostics instead. For CS0260 and CS0101 that means `DiagnosticResult.CompilerError("CS0260").WithSpan(...).WithArguments(...)`, which states the deliberate shape exactly and still catches any other error in the input. For CS1569, the expectation would have no location, and its message text is a `NullReferenceException` string from Roslyn internals, so a Roslyn bump could break the test.
   - Recommend (b) for the CS0260/CS0101 sites and (a) for the CS1569 sites. A sibling option for CS1569 is to apply `ApplyDocumentationModeParseToTestProject`, but that changes what the Diagnose-mode tests verify (they exist alongside `...InParseMode` twins), so I advise against it.
3. **Comment placement.** One shared comment per file (or a private helper per class that sets `None` with a summary that names the reason) instead of 36 inline repetitions. Recommend whichever keeps one statement per reason per file. Both are internal.

## Issue goals

- **"`UnionSupport` and every reference to it are gone, the union tests still pass with the .NET 11 reference assemblies alone."** Keep. It is confirmed by run 1.
- **"Each remaining `CompilerDiagnostics.None` in the RH8030 and RH8108 tests is either removed ... or carries a comment that states a reason that still holds."** Change it:
  - its premise (that they rest on the missing union types) is false;
  - its scope misses 45 sibling sites.

  Restated: every `None` in a test that references the helper today is removed where compiler errors verify green (21), and otherwise states the compiler error that still requires it (36). No visible output changes either way.
- **The issue's figures.** "62 test files (about 193 call sites)": 62 files is right; the call sites are 198 (196 async + 2 sync). Informational only.

## Architecture findings

_None._

## Follow-up candidates

- CS1569 comes from Roslyn's documentation-comment writer throwing a `NullReferenceException`. It happens under the default documentation mode, on a union whose doc comment holds `<param>`/`<paramref>`. It is a compiler defect outside this repository, and nothing in Reihitsu decides it. Not a follow-up for this tracker. Mentioned only so that whoever writes the comment does not attribute it to Reihitsu.
