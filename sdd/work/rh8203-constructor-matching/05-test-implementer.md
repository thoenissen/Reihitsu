Role: test implementer
Commit: 508fa7a69 (no production code differs from `main`; the tests are in the commit that adds this file)
Verdict: tests written

New classes in `tests/Reihitsu.Analyzer.Test/Documentation/`: `RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests` (`AnalyzerTestsBase<TAnalyzer>.Verify`) and `RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorCostTests` (`LinearCostVerifier`), the second one also listed in `CostTestCategoryTests` of `Reihitsu.ArchitectureTests`.

Results on the current code: 127 cases of the first class, 79 fail and 48 pass; 6 cost cases, 3 fail and 3 pass. No failure comes from a compiler error; each is a missing or an extra RH8203, and in the cost class a comparison that does not match.

## Tests

`Verify…` is left out of the names. Every test of the first class is tagged `[Requirement("RH8203-003")]`; the cost tests carry no tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleComparesReferenceKinds` | RH8203-003 | `Verify` | fails: 5 diagnostics missing |
| `EveryPairOfReferenceKinds`, 25 pairs | RH8203-003 | `Verify` | the 18 pairs that differ fail, the 7 that match pass |
| `ReferenceKindIsComparedAtEveryPosition`, 3 rows | RH8203-003 | `Verify` | fails |
| `OneMatchingBaseConstructorIsEnoughAtEveryPosition`, 3 rows | RH8203-003 | `Verify` | fails: `private B(long)` is taken as a match |
| `SpecificationExampleComparesParameterTypes` | RH8203-003 | `Verify` | fails: 2 extra diagnostics |
| `ParameterTypesMatchWhenTheCompilerRefusesTwoConstructors`, 28 rows | RH8203-003 | `VerifyParameterTypes` | 11 rows with tuple names, `ValueTuple`, or `dynamic` fail, 17 pass |
| `SpecificationExampleComparesFunctionPointerTypes` | RH8203-003 | `Verify`, unsafe | fails: 2 extra diagnostics |
| `FunctionPointerTypesMatchWhenTheCompilerRefusesTwoConstructors`, 36 rows | RH8203-003 | `VerifyParameterTypes` | 19 of the 20 matching rows fail; `string`/`string?` and the 16 different rows pass |
| `SpecificationExampleMatchesNativeIntegerAndPointerStructure` | RH8203-003 | `Verify`, .NET Standard 2.0 | fails: 1 extra diagnostic |
| `NativeIntegerTypesOnFrameworkThatMakesThemTwoTypes`, 12 rows | RH8203-003 | `VerifyParameterTypes`, .NET Standard 2.0 | the 8 matching rows fail, the 4 different ones pass |
| `ConstructorsOfSubstitutedBaseType` | RH8203-003 | `Verify` | fails |
| `SpecificationExampleJudgesAccessibilityAndStaticConstructor` | RH8203-003 | `Verify` | fails: 3 diagnostics missing |
| `ConstructorRepeatingPrivateBaseConstructorIsReported` | RH8203-003 | `Verify` | fails |
| `ConstructorOfTypeNestedInBaseTypeMatchesPrivateConstructor` | RH8203-003 | `Verify` | fails: only on its `ref int` constructor |
| `ConstructorsTheCompilerAddsMatch` | RH8203-003 | `Verify` | fails: only on its `ref R` constructor |
| `PrimaryAndPartialBaseConstructors` | RH8203-003 | `Verify` | fails |
| `SpecificationExampleMatchesInternalConstructorsInSameAssembly` | RH8203-003 | `Verify` | passes |
| `SpecificationExampleReportsInternalConstructorsOfAnotherAssembly`, project and compiled reference | RH8203-003 | `VerifyAcrossAssemblies` | both fail |
| `PrivateAndProtectedInternalConstructorsOfAnotherAssembly`, project and compiled reference | RH8203-003 | `VerifyAcrossAssemblies` | both fail |
| `ConstructorsOfAnotherAssemblyWhoseInternalsAreVisible`, project and compiled reference | RH8203-003 | `VerifyAcrossAssemblies` | the project reference fails (`private`), the compiled one passes |
| `SpecificationExampleIgnoresOtherParameterDifferences` | RH8203-003 | `Verify` | passes |
| `SpecificationExampleComparesArgumentLists` | RH8203-003 | `Verify` | fails |
| `ArgumentListCountsNextToOtherParametersAndInBothDirections` | RH8203-003 | `Verify` | fails |
| `ManyBaseConstructorsAreComparedInLinearTime`, `ManyParametersAreComparedInLinearTime` | FC-046 | `LinearCostVerifier` | pass |
| `DeeplyNestedParameterTypeIsComparedInLinearTime`, 4 rows, depth 25 and 200 | FC-046 | `LinearCostVerifier` | `object`/`object` passes; `dynamic`, tuple names, and `ref`/`in` in a function pointer at the deepest level fail, because they do not match yet |

`VerifyParameterTypes` first asserts that the compiler reports exactly CS0111 for two constructors of one class with the two types, or no error, so the expected value of each row comes from the compiler and not from the analyzer. This held for all 76 rows.

The cost tests call `DocumentationAnalysisUtilities.CanInheritDocumentation(declaration, semanticModel, cancellationToken)` directly, because binding the source would dominate the time of a whole analysis.

## Scenarios (bug fix)

_N/A_ — behavior change. The issue's example does not compile; the tests use it with an accessible base constructor (decision 10 of `00-lead.md`).

## Not covered, and why

- Constructors of a type without a base list, of a struct, and static constructors: pinned by `VerifyDiagnosticForDestructorAndStaticConstructor`. That test, the example of RH8203-001, and the rest of the existing RH8203 class need no change: the whole class passes, and none has a base constructor that stops or starts matching.
- RH8201: registers no constructor declaration (`03-skeptic.md`); its tests are untouched.
- LF and CRLF apart: the rule reads symbols and no layout; `02-spec-author.md` and `04-spec-author.md` record equal results for both.
- The remaining failure classes and matrices need a rewrite, a formatter phase, a token gap, or a changed node dispatch; the change has none.
- Constructors of a base type compared with every constructor of the derived type grow with the product of the two counts, as today; the cost tests measure one constructor.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8203InheritdocMustBeUsedWithInheritingClass"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorCostTests"
scripts/test.sh --project architecture
```

`--project architecture`: 367 passed; `EveryRequirementOfAnEnforcedSpecIsCovered` is green now.

## Follow-up candidates

_None._
