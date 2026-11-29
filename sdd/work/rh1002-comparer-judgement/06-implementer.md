Role: implementer
Commit: a1dae1e
Verdict: tests pass

Inputs: `00-lead.md` (decision 5 included), `03-skeptic.md`, `05-test-implementer.md`, the three change docs under `sdd/changes/2026-11/`, and the spec diff. The prompt carried no intended fix, suspected cause, or hoped-for verdict. It pointed only to decision 5, which is the lead's recorded decision in `00-lead.md`, and this handover carries it out. No test assertion, input, or expected output was changed.

## thoenissen/Reihitsu#1290

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs` | New single owner of SHARED-DIAG-005: `GetTransparentOperand` (private) is the one statement of which syntax is transparent (parentheses, `!`); `SkipTransparentWrappers` (downward), `GetOutermostTransparentWrapper` (upward), and `DoValueBranchesSatisfy` (a `throw` branch or arm produces no value; at least one value branch must exist) build on it. The comparer judgement now unwraps the argument once through the owner and judges the operation; the syntax unwrap loop (`IsFrameworkDefaultEqualityComparerExpression`, `IsFrameworkDefaultEqualityComparerProperty`), `IsNullLikeExpression`, `IsNullLikeDefaultExpression`, and the three per-walk conditional helpers are deleted. The three operation walks (`IsDefinitelyNonCustom…`, `IsNullLike…`, `IsFrameworkDefault…`) share `GetReachableBranches` (constant condition picks one branch) and `DoValueBranchesSatisfy`. `UnwrapOperation` no longer unwraps `IParenthesizedOperation`, which C# never produces | SHARED-DIAG-005, SHARED-EQUAL-002 |
| same | `IsNullLikeDefaultType`: a type parameter is null-like only when `IsKnownReferenceType` (Roslyn `IsReferenceType`, or a constraint type parameter that is known to be a reference type) | SHARED-EQUAL-005 |
| `src/Reihitsu.Analyzer/Rules/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.cs` | `HasExplicitEqualityComparerInitializer` unwraps through the owner and decides conditional and `switch` branches through `DoValueBranchesSatisfy`. `AreSwitchExpressionArmsUsingExplicitEqualityComparers` is deleted. `IsAnalyzedByTargetTypeReference` walks parentheses and `!` through `GetOutermostTransparentWrapper` and no longer has its own copy of them | RH1001-003, SHARED-DIAG-005 |

Decision 5 is carried out. All four places that `03-skeptic.md` names now use the one owner, and the rule is stated in one place: (1) the syntax unwrap loop is gone, (2) the operation walks use `DoValueBranchesSatisfy`, (3) and (4) use `SkipTransparentWrappers` and `GetOutermostTransparentWrapper`. The owner is about 90 lines in an existing type, with no new type, so there is no escalation 9.

## thoenissen/Reihitsu#1295

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Base/StructEqualityPerformanceAnalyzerBase.cs` | New `LacksEqualityMembers`, which looks through `Nullable<T>` and value tuples (`TupleElements`, which covers 8+ element tuples and `ValueTuple<S>`) recursively and otherwise judges a struct by `AreEqualityMembersImplemented` | SHARED-EQUAL-001, SHARED-EQUAL-003 |
| `RH1001…Analyzer.cs` | `ShouldReportDiagnostic` uses `LacksEqualityMembers`. New `OnCollectionExpression` (registered for `SyntaxKind.CollectionExpression`) reports on `[` unless the target type reference owns the expression or its `with(…)` element passes a custom comparer. `HasExplicitEqualityComparer` covers object creations and collection expressions. The arguments of a `with(…)` element are mapped onto `ICollectionExpressionOperation.ConstructMethod.Parameters` (constructor or builder method). The created type of a collection expression is taken from its operation, because `GetTypeInfo` reports no type for a collection expression that is a cast operand | RH1001-001, -002, -003, -005 |
| `RH1002…Analyzer.cs` | The compared type is judged by `LacksEqualityMembers` instead of `TypeKind.Struct` plus `AreEqualityMembersImplemented` | RH1002-001, SHARED-EQUAL-003 |

## thoenissen/Reihitsu#1296

### Changes

| File | What changed | Requirement |
|---|---|---|
| `RH1002…Analyzer.cs` | The name pre-filter gains `CountBy`, `AggregateBy`, `LeftJoin`, `RightJoin`, `FullJoin`, `Create`, `CreateRange`, `CreateBuilder`, and `CreateRangeWithOverwrite`. The containing-type check is unchanged and still excludes `ImmutableList.Create` and similar methods. New `OnQueryClause` (for `GroupClause` and `JoinClause`) binds the clause (`GetSymbolInfo` for `group`, `GetQueryClauseInfo(…).OperationInfo` for `join`) and reports on the keyword through the shared `CheckIfDiagnosticShouldBeReported`, which accepts a `null` invocation (no arguments, no dictionary `Contains` delegation). The private wrapper `HasExplicitEqualityComparerArgument` is inlined | RH1002-001, -002, -005, -006 |

## thoenissen/Reihitsu#1297

### Changes

| File | What changed | Requirement |
|---|---|---|
| `EqualityComparerArgumentUtilities.cs` | `HasExplicitEqualityComparerArgument` skips a parameter named `valueComparer`, which is the parameter name SHARED-EQUAL-004 uses for the value comparers of the checked methods. It now takes `BaseArgumentListSyntax` and accepts `null` | SHARED-EQUAL-004 |

## Whole run

### Policy owners

- Transparency of parentheses, `!`, and `throw` (SHARED-DIAG-005). I ran `rg -n "SuppressNullableWarningExpression|ThrowExpressionSyntax|IThrowOperation|ParenthesizedExpressionSyntax|IParenthesizedOperation" src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs src/Reihitsu.Analyzer/Base/StructEqualityPerformanceAnalyzerBase.cs src/Reihitsu.Analyzer/Rules/Performance/`. It finds only the owner (`EqualityComparerArgumentUtilities.cs` lines 70, 147, 148) and RH1003's own parentheses handling, which belongs to another rule and judges no value under SHARED-DIAG-005. Before this change, the same search across `src` found the copies in RH1001 (two) and in the helper's syntax loop. No other analyzer had a shared SHARED-DIAG-005 owner to reuse.
- Look-through of nullable value types and tuples. I ran `rg -n "IsTupleType|System_Nullable_T" src/Reihitsu.Analyzer --type cs`. The only owner is `StructEqualityPerformanceAnalyzerBase.LacksEqualityMembers`. The other hits (`CognitiveComplexityWalker`, RH8306, RH3103, and the `IsNullLikeDefaultType` nullable check) belong to unrelated decisions.
- Comparer judgement: `EqualityComparerArgumentUtilities.HasExplicitEqualityComparerArgument` is still the only entry point and is used by RH1001 (creations and `with(…)`) and RH1002 (calls).

### Production diff size

The output of `git diff --shortstat origin/main...HEAD -- src` is `4 files changed, 295 insertions(+), 275 deletions(-)`, a net increase of 20 lines. No new type was added. The new internal members of the existing `EqualityComparerArgumentUtilities` are `SkipTransparentWrappers`, `GetOutermostTransparentWrapper`, and `DoValueBranchesSatisfy`. The new protected member of `StructEqualityPerformanceAnalyzerBase` is `LacksEqualityMembers`.

### Deleted special cases

_N/A._ The run declares no shape unsupported.

### Tests run

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Performance.RH100"
# Passed!  - Failed: 0, Passed: 118, Skipped: 0, Total: 118   (before the change: Failed: 36, Passed: 82, matching 05-test-implementer.md)
scripts/test.sh --configuration Debug --project analyzer
# Passed!  - Failed: 0, Passed: 12593, Skipped: 0, Total: 12593
scripts/test.sh --configuration Debug --project architecture
# Passed!  - Failed: 0, Passed: 281, Skipped: 0, Total: 281
```

`scripts/format.sh` over the four production files reported `Formatted 0 of 4 file(s).` A temporary probe test was used to read Roslyn's `GetTypeInfo` and `GetOperation` results for a collection expression that is a cast operand. It was deleted before the commit and was never committed.

### Disputed tests or scope

- **SHARED-EQUAL-005: a type parameter constrained with another type parameter that has the `class` constraint.** The test RH1002 `VerifyDefaultOfTypeParameterIsNoComparerOnlyWhenKnownToBeReferenceType`, line `#3`, asserts `items.{|RH1002:Distinct|}(default(TU))` with `where TR : class, IEqualityComparer<S>` and `where TU : TR`. This follows SHARED-EQUAL-005 ("with another type parameter that is known to be a reference type") and `00-lead.md` decision 2, and the code implements it (`IsKnownReferenceType`), so the test passes. The spec's reasoning ("`default` of a type parameter that is known to be a reference type is always `null`") does not hold for this chain, however. The `class` constraint is satisfied by an interface type, so `TR` can be `IEqualityComparer<S>` and `TU` a struct that implements it. `default(TU)` is then a real comparer, boxed when it is passed. Roslyn's own `ITypeParameterSymbol.IsReferenceType` is `false` for `TU` for this reason. A chain through a class-type constraint (`TU : TK`, `TK : SComparer`) is sound. The output is unchanged from `main`, which also reported `default(TU)`, so the change introduces no regression. The output in question, though, is a possible false positive that the spec states as required behavior. It is for the lead to judge whether this is an output question.

### Architecture findings

_None._ The finding from `03-skeptic.md` is resolved by decision 5, carried out above. I found no new one.

### Follow-up candidates

_None._
