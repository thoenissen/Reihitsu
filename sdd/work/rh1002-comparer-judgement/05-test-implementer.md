Role: test implementer
Commit: 70a5718
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: thoenissen/Reihitsu#1290, #1295, #1296, #1297, `00-lead.md`, `02-spec-author.md`, `03-skeptic.md`, `04-spec-author.md`, the three change docs under `sdd/changes/2026-11/`, and the spec diff. Every expected value comes from a spec example, a normative sentence, or a change doc's *After*; none was taken from running a patched analyzer (FC-035).

Files: `tests/Reihitsu.Analyzer.Test/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests.cs`, `tests/Reihitsu.Analyzer.Test/Performance/RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzerTests.cs`, and the new helper `tests/Reihitsu.Analyzer.Test/Base/Net110ReferenceAssemblies.cs`.

**Reference assemblies.** The analyzer tests compile against `ReferenceAssemblies.Net.Net90`, which lacks `LeftJoin`, `RightJoin`, `FullJoin`, `ImmutableDictionary.CreateRangeWithOverwrite`, `FrozenDictionary.Create`, and the comparer-taking collection builders. `Net110ReferenceAssemblies.Value` is `Microsoft.NETCore.App.Ref` 11.0.0, downloaded by the testing package as Net90 is; the tests that need it set `test.ReferenceAssemblies` to it. No source stub of `Enumerable` is used, so `IsRelevantContainingType` sees the real type. The `with(…)` element needs `LanguageVersion.Preview` (`CreateLanguageVersionTransform`), as the existing test that used it did.

**State on this head.** All 36 new or rewritten tests below compile (the verifier would report any compiler error as an unexpected diagnostic) and fail only on RH1001/RH1002 diagnostics: each failure was read, and every count difference is exactly the lines the change docs list as changing. The tests marked "passes" assert outputs that do not change and pass today. `scripts/test.sh --project architecture`: 281 passed, so `EveryRequirementOfAnEnforcedSpecIsCovered` now finds RH1002-006, SHARED-EQUAL-003, -004, and -005 covered.

## thoenissen/Reihitsu#1290

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1002 `VerifyFormOfArgumentDecidesWhetherComparerIsCustom` (updated to SHARED-EQUAL-002's example as written) | SHARED-EQUAL-002 | `Verify` | fails: 13 of 18 reported |
| RH1002 `VerifyArgumentThatCanOnlyProduceNullOrThrowIsNotCustom` (rewritten from the characterization `…CountsAsCustom`) | SHARED-EQUAL-002, SHARED-DIAG-005 | `Verify` | fails: 0 of 2 |
| RH1002 `VerifyThrowBranchOrArmAtEveryLevelLeavesTheOtherBranchesToDecide` (nested `throw`, middle of three arms, in parentheses; custom side of each; `Default ?? throw`) | SHARED-EQUAL-002, SHARED-DIAG-005; FC-002, FC-003 | `Verify` | fails: 1 of 4 |
| RH1002 `VerifyWrappedArgumentThatCanOnlyProduceNullOrDefaultComparerIsReported` (rewritten from `…IsNotReported`; the change doc's eight members) | SHARED-EQUAL-002, SHARED-DIAG-005 | `Verify` | fails: 0 of 8 |
| RH1002 `VerifyNestedParenthesesAndNullForgivingOperatorAroundNonCustomFormsAreReported` (`((…))!`, `((switch))`, cast of parentheses, wrappers on branches, arms, operands, parenthesized `??`) | SHARED-EQUAL-002, SHARED-DIAG-005; FC-002 | `Verify` | fails: 7 of 9 |
| RH1002 `VerifyWrappedArgumentWithCustomOperandIsNotReported` | SHARED-EQUAL-002, SHARED-DIAG-005; FC-003 | `Verify` | passes |
| RH1002 `VerifyDefaultOfTypeParameterIsNoComparerOnlyWhenKnownToBeReferenceType` (rewritten from `…NotConstrainedToValueTypeCountsAsNoComparer`; SHARED-EQUAL-005's example, under `#nullable enable` for `class?`) | SHARED-EQUAL-005 | `Verify` | fails: 6 reported, 4 expected |
| RH1002 `VerifyDefaultOfTypeParameterInsideOtherFormsIsJudgedByItsConstraint` | SHARED-EQUAL-005, SHARED-EQUAL-002; FC-002 | `Verify` | fails: 3 reported, 2 expected |
| RH1001 `VerifyCreationWithComparerArgumentThatCanOnlyProduceNullOrThrowIsReported` (rewritten from `…IsNotReported`; target-typed and explicit, custom side) | RH1001-003, SHARED-EQUAL-002, SHARED-DIAG-005 | `Verify` | fails: 1 of 3 |
| RH1001 `VerifyDeclarationPickingBetweenCustomComparerCreationAndThrowIsNotReported` (rewritten from `…IsReported`; `u` as the other side) | RH1001-003, SHARED-DIAG-005; FC-003 | `Verify` | fails: 3 reported, 1 expected |
| RH1001 `VerifyThrowBranchOrArmAtEveryLevelOfTheInitialValueLeavesTheOtherBranchesToDecide` (parentheses, nested conditional, middle arm, `(new(…))!` arm, cast operand, property initializer; each with its reported counterpart) | RH1001-003, SHARED-DIAG-005; FC-002, FC-003, FC-016 | `Verify` | fails: 11 reported, 4 expected |
| RH1001 `VerifyCreationWithWrappedNonCustomComparerArgumentIsReported` (rewritten from `VerifyCreationWithWrappedAsExpressionComparerArgumentIsNotReported`; explicit, target-typed declaration, target-typed argument) | RH1001-003, SHARED-EQUAL-002, SHARED-DIAG-005 | `Verify` | fails: 2 of 6 |
| RH1001 `VerifyCreationWithDefaultOfTypeParameterIsReportedOnlyWhenKnownToBeReferenceType` (rewritten from `…NotConstrainedToValueTypeIsReported`) | RH1001-003, SHARED-EQUAL-005 | `Verify` | fails: 4 reported, 2 expected |
| RH1001 `VerifyOnlyInitialValuesOfRecognizedCreationFormsExemptTheDeclaredType` (updated to RH1001-003's example as written, lines `x` to the second `Take`; also #1295) | RH1001-003 | `Verify`, Preview | fails: 20 reported, 19 expected |

### Not covered, and why

- `System.Enum` constraint, a `switch` whose arms are all `throw`, `null ?? throw`: unspecified (SHARED-EQUAL-005, SHARED-EQUAL-002, decision 3); no test pins either outcome.
- `Distinct(flag ? null : Default!)`: dropped goal (decision 7); pinned as reported by `VerifyFormOfArgumentDecidesWhetherComparerIsCustom` line `#7`.
- `( … )` around a `null` constant and around an always-`Default` `??`: pinned by `VerifyParenthesesNullForgivingOperatorAndThrowBranchDoNotChangeTheJudgedValue` (`(null)`, `((…)null)!`) and by the new nested test (`#7`).
- RH1001 `with(…)` surface of the wrapped and `throw` forms: in the #1295 tests below.

## thoenissen/Reihitsu#1295

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1001 `VerifyNullableAndTupleKeysAreJudgedByTheTypesInside` (rewritten from the characterization `VerifyGenericStructsWithOwnEqualityMembersOverStructWithoutThemAreNotReported`; SHARED-EQUAL-003's RH1001 example with the 8-tuple) | SHARED-EQUAL-003, RH1001-001 | `Verify` | fails: 0 of 7 |
| RH1001 `VerifySpelledOutNullableAndTupleKeysAreJudgedByTheTypesInside` (`Nullable<S>`, `ValueTuple<S>`, named tuple, `((S, int)?, int)`; record struct, enum, type parameter not reported) | SHARED-EQUAL-003, RH1001-001; FC-002 | `Verify` | fails: 0 of 4 |
| RH1001 `VerifyEveryUseOfTheCollectionTypeIsReported` (updated to RH1001-002's example as written) | RH1001-002, RH1001-005 | `Verify` | fails: 18 of 21 |
| RH1001 `VerifyCollectionExpressionArgumentIsReportedWhereTargetTypedCreationIs` (rewritten from `…IsNotReported…`; spread and empty added) | RH1001-002, RH1001-005 | `Verify` | fails: 2 of 5 |
| RH1001 `VerifyCollectionExpressionIsReportedInEveryParentThatDoesNotNameTheType` (field, property, `return`, `yield return`, lambda body, nested collection expression, tuple element, object-initializer member, `??` right operand, conditional initial value, conditional argument) | RH1001-002, RH1001-005; FC-016, FC-027 (*Parents of the handled node*) | `Verify` | fails: 12 of 21 |
| RH1001 `VerifyMultiLineCollectionExpressionIsReportedOnTheOpeningBracketOnly` | RH1001-005; FC-027 (form) | `Verify` | fails: 1 of 2 |
| RH1001 `VerifyCollectionExpressionPassingCustomComparerThroughWithIsNotReported` (rewritten from `…IsReported`; the change doc's input) | RH1001-003 | `Verify`, Preview | fails: 3 reported, 2 expected |
| RH1001 `VerifyWithElementArgumentsAreJudgedAsCreationArguments` (named, conditional with custom branch, capacity plus comparer; cast of `null`, capacity only, `null`-or-`throw`, `(null as …)`) | RH1001-003, RH1001-005, SHARED-EQUAL-002; FC-003 | `Verify`, Preview | fails: 1 of 5 |
| RH1001 `VerifyInitialValueOfCollectionExpressionsIsExemptOnlyWhenEveryOnePassesCustomComparer` (conditional, `switch`, `throw` branch, cast, `( … )!`; each with its reported counterpart) | RH1001-003; FC-003 | `Verify`, Preview | fails: 8 reported, 3 expected |
| RH1001 `VerifyCollectionExpressionOfEveryCollectionTypeIsJudgedByItsWithElement` (all seven types, constructor- and builder-based, with and without `with(comparer)`) | RH1001-002, RH1001-003, RH1001-005; FC-016 | `Verify`, .NET 11, Preview | fails: 8 of 16 |
| RH1001 `VerifyCollectionExpressionsAndTupleKeysAreJudgedThroughAliases` | RH1001-004, RH1001-003, SHARED-EQUAL-003; FC-016 (alias path) | `Verify`, Preview | fails: 3 of 4 |
| RH1001 `VerifyCollectionExpressionOfUncheckedCollectionOrKeyIsNotReported` | RH1001-001, RH1001-002 (stable code) | `Verify` | passes |
| RH1002 `VerifyNullableAndTupleComparedTypesAreJudgedByTheTypesInside` (SHARED-EQUAL-003's RH1002 example) | SHARED-EQUAL-003, RH1002-001 | `Verify` | fails: 1 of 4 |
| RH1002 `VerifyNestedNullableAndTupleKeysAreJudgedByTheTypesInside` (`(S?)` key, `(int, S)?`, nested tuple, nullable in tuple, 8-tuple; same shapes over a type with members) | SHARED-EQUAL-003, RH1002-002; FC-002 | `Verify` | fails: 0 of 5 |
| RH1002 `VerifyAnonymousTypesAndRecordsHoldingSuchStructAreNotReported` (maintainer answer 3 = A) | SHARED-EQUAL-001, SHARED-EQUAL-003 | `Verify` | passes |

### Not covered, and why

- Key-value elements `[k: v]` and `ISet<S>`/`IReadOnlySet<S>` targets: do not compile (skeptic, `CS1003`, `CS9174`); no caller reaches them.
- `KeyValuePair<int, S>`: pinned by `VerifyOnlyStructsWithoutTheirOwnEqualityMembersAreReported` (SHARED-EQUAL-001 example `j`); its outcome does not change.
- A collection expression as the initial value or cast operand of its own type, without a comparer: pinned by `VerifyEveryUseOfTheCollectionTypeIsReported` (`set`, `castSet`) and the conditional case in the parents test.
- Line endings: both rules report token spans and touch no layout; no formatter phase or code fix is involved, so LF and CRLF reach one code path (the multi-line tests cover the form axis).

## thoenissen/Reihitsu#1296

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1002 `VerifyEveryListedMethodIsReported` (updated to RH1002-001's example as written) | RH1002-001, RH1002-005 | `Verify`, .NET 11 | fails: 20 of 34 |
| RH1002 `VerifyComparedTypeIsTheSelectedOrPairKey` (updated to RH1002-002's example as written) | RH1002-002 | `Verify` | fails: 2 of 4 |
| RH1002 `VerifyAddedMethodsAndFactoriesWithCustomKeyComparerAreNotReported` (replaces the characterization `VerifyEqualityBasedMethodsOutsideTheListAreNotReported`; both `AggregateBy` overloads, every factory with a custom key comparer, `ImmutableDictionary.Create<int, S>()`) | RH1002-001, RH1002-002, SHARED-EQUAL-002; FC-003 | `Verify`, .NET 11 | passes |
| RH1002 `VerifyAddedMethodsAndFactoriesWithNonCustomKeyComparerAreReported` | RH1002-001, SHARED-EQUAL-002; FC-003 | `Verify`, .NET 11 | fails: 0 of 15 |
| RH1002 `VerifyFactoriesOfOtherTypesAreNotReported` (`ImmutableList`, `ImmutableArray`, `ImmutableSortedSet`, `ImmutableSortedDictionary`, `Tuple`) | RH1002-003; FC-016 (name pre-filter plus containing-type check) | `Verify` | passes |
| RH1002 `VerifyFactoryCalledThroughUsingStaticImportIsReported` | RH1002-001; FC-016 | `Verify` | fails: 0 of 2 |
| RH1002 `VerifyQueryClausesAreReportedOnTheirKeyword` (replaces the characterization `VerifyQueryExpressionClausesAreNotReported`; RH1002-006's example) | RH1002-006, RH1002-005 | `Verify` | fails: 0 of 3 |
| RH1002 `VerifyQueryClausesAreReportedInEveryEnclosingExpression` (argument, `return`, lambda body, nested `from` source, `let`, continuation with two `group` clauses) | RH1002-006, RH1002-005; FC-027 (*Parents of the handled node*) | `Verify` | fails: 0 of 7 |
| RH1002 `VerifyMultiLineQueryClauseIsReportedOnTheKeywordOnly` | RH1002-005; FC-027 (form) | `Verify` | fails: 0 of 2 |
| RH1002 `VerifyQueryClauseIsJudgedByItsKey` (tuple and nullable keys, `join S b in objects`, `int` keys) | RH1002-006, RH1002-002, SHARED-EQUAL-003 | `Verify` | fails: 0 of 4 |
| RH1002 `VerifyQueryClauseBindingToAnotherTypeIsNotReported` (`ParallelQuery<S>`, a type with its own `GroupBy`/`Join`) | RH1002-006 | `Verify` | passes |

### Not covered, and why

- The location of a generic factory called through `using static` (`CreateBuilder<S>()` without a member access): RH1002-005 names a location only for member access, null-conditional access, and query keywords. The non-generic `using static` call is asserted on its name, the method name RH1002-005 names; the generic one has no specified location, so no test pins it.
- `Contains`/`SequenceEqual` binding: unchanged; pinned by the existing RH1002-003/-004 tests.

## thoenissen/Reihitsu#1297

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1002 `VerifyValueComparerDoesNotExemptTheOperation` (replaces the characterization `VerifyValueComparerCountsAsCustomComparerForKey`; SHARED-EQUAL-004's example) | SHARED-EQUAL-004 | `Verify` | fails: 0 of 4 |
| RH1002 `VerifyValueComparerIsJudgedByItsParameterForEveryDictionaryFactoryAndNamedArgument` (`CreateBuilder`, `CreateRange`, `Create` with key comparer, named arguments in swapped order on both sides) | SHARED-EQUAL-004; FC-003, FC-016 | `Verify` | fails: 0 of 3 |

### Not covered, and why

- RH1001: no surface it judges takes a value comparer (skeptic, `ctor.cs`); nothing to test.
- `CreateRangeWithOverwrite`, `FrozenDictionary.Create`, `ToFrozenDictionary`: key comparer only; their key comparer side is covered by the #1296 factory tests.

## Whole run

### Existing tests changed or left

Changed (each pins a value the change docs change): RH1002 `VerifyEveryListedMethodIsReported`, `VerifyComparedTypeIsTheSelectedOrPairKey`, `VerifyFormOfArgumentDecidesWhetherComparerIsCustom`, `VerifyValueComparerCountsAsCustomComparerForKey`, `VerifyEqualityBasedMethodsOutsideTheListAreNotReported`, `VerifyArgumentThatCanOnlyProduceNullOrThrowCountsAsCustom`, `VerifyQueryExpressionClausesAreNotReported`, `VerifyWrappedArgumentThatCanOnlyProduceNullOrDefaultComparerIsNotReported`, `VerifyDefaultOfTypeParameterNotConstrainedToValueTypeCountsAsNoComparer`; RH1001 `VerifyEveryUseOfTheCollectionTypeIsReported`, `VerifyOnlyInitialValuesOfRecognizedCreationFormsExemptTheDeclaredType`, `VerifyGenericStructsWithOwnEqualityMembersOverStructWithoutThemAreNotReported`, `VerifyCreationWithComparerArgumentThatCanOnlyProduceNullOrThrowIsNotReported`, `VerifyDeclarationPickingBetweenCustomComparerCreationAndThrowIsReported`, `VerifyCollectionExpressionPassingCustomComparerThroughWithIsReported`, `VerifyCollectionExpressionArgumentIsNotReportedWhereTargetTypedCreationIs`, `VerifyCreationWithWrappedAsExpressionComparerArgumentIsNotReported`, `VerifyCreationWithDefaultOfTypeParameterNotConstrainedToValueTypeIsReported`. The skeptic's list was complete; `VerifyDiagnosticLocationOnNameTypeArgumentsAndNullConditionalCall` (named there) pins RH1002-005's unchanged example and is left as is; the query-keyword location is in the new query tests.

Left: `VerifyCreationsAndDeclarationsWithCustomComparerAreNotReported` (an older subset of RH1001-003's example, unchanged lines only), `VerifyParenthesesNullForgivingOperatorAndThrowBranchDoNotChangeTheJudgedValue`, and the `TestData` fixtures of both classes. `rg` over the fixtures for nullable or tuple keys, collection expressions, query clauses, the added names, value comparers, `throw`, and `default(T)` found no shape whose output changes (`Dictionary<(int First, int Second), int>` has an `int` tuple key; `List<…> … => []` is a `List`). `rg` over the other test projects for RH1001, RH1002, and these shapes found only formatter tests that run no analyzer.

### Failure classes and matrices

- Applied: FC-002 (every level), FC-003 (both sides of each changed condition), FC-016 (alias path, name pre-filter, every collection type, all four judgement sites), FC-027 with the *Parents of the handled node* matrix for collection expressions and query clauses (parent, nesting, multi-line form), FC-031 (every rewritten characterization's summary now states the decided behavior), FC-034 (the issue's `Default!` cousin kept as stable next to the real `( … )!` shape), FC-035.
- Not reachable: FC-004 to FC-012, FC-018 to FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-044 and the trivia, removed-token, documentation-comment, elastic-trivia, and tab matrices: neither rule has a code fix, and no formatter phase, rename, or rewrite is involved. FC-013/FC-014: performance content rules the formatter does not judge. *Picking the last element*: no rule picks by position. FC-017: no formatter or fix output to assert.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Performance.RH1001"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Performance.RH1002"
scripts/test.sh --project architecture
```

### Follow-up candidates

- The analyzer tests default to the .NET 9 reference assemblies, while the specs are written against .NET 11. `Net110ReferenceAssemblies` serves the tests that need newer APIs here; raising the default in `AnalyzerTestsBase` is a separate decision about every analyzer test (not filed as a defect; for the lead to judge).
- After the implementation, the self-hosting scan may report RH1001 on collection expressions or tuple keys in the repository's own code; that is the validator's check, noted so no one reads it as a test defect.
