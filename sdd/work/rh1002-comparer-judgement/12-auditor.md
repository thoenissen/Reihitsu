Role: auditor
Commit: 8081a2af18de3a737c0c2a6af86584e144636200
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: thoenissen/Reihitsu#1290, #1295, #1296, #1297 (read on GitHub), `00-lead.md` (maintainer answers 1–4, decisions 1–7), handovers `01`–`11`, the three change docs under `sdd/changes/2026-11/`, `sdd/specs/shared/struct-equality.md`, SHARED-DIAG-005 in `sdd/specs/shared/diagnostics.md`, `sdd/specs/analyzer/RH1001.md` and `RH1002.md`, the rule pages, and the diff `git diff af11578c40985d76222a1bfc99dedb4eb8c5c6b7...HEAD -- . ':(exclude)sdd/work'`.

## Scope

- Head `8081a2a` (checked out, clean tree). `git diff --stat 4e69a11 HEAD` touches only `sdd/work/rh1002-comparer-judgement/00-lead.md`, so the audited production, test, spec, and documentation content is that of `4e69a11`.
- Base: `git ls-remote origin refs/heads/main` = `af11578c40985d76222a1bfc99dedb4eb8c5c6b7`, which equals `origin/main`; `git merge-base --is-ancestor af11578 HEAD` holds.
- The diff is what the handovers describe: 4 production files (`EqualityComparerArgumentUtilities.cs`, `StructEqualityPerformanceAnalyzerBase.cs`, the RH1001 and RH1002 analyzers), 2 test classes plus `tests/Reihitsu.Analyzer.Test/Base/Net110ReferenceAssemblies.cs`, 3 change docs, 3 specs, `requirement-ids.txt`, and 2 rule pages. The cleaner's commit `4c63729` is form-only (nested ternary to `if`/`else`, same branches).
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Full audit. The diff touches no formatter phase, code fix, or CLI formatting flow, so `sdd/formatter-architecture.md` does not apply.
- Evidence: static tracing, plus a scratch Roslyn harness outside the repository (a copy of the spec author's harness, rebuilt into `<scratchpad>/aud/out`). It runs the RH1001 and RH1002 analyzers from `src/Reihitsu.Analyzer/bin/Release`, built at 18:55:19, after the last `src` commit `4c63729` (18:52:26), against the .NET 11 runtime under `LanguageVersion.Preview`. It prints how the diagnostics differ from the `{|RH100x:…|}` markup. Fixtures are in `<scratchpad>/aud/fx` and `<scratchpad>/aud/fx3`.

## thoenissen/Reihitsu#1290

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs`, XML summary of `IsNullLikeOperation` (lines 213–215) | FC-031 | – | PR-introduced | The run changed this method's conditional and `switch` handling, but its summary still says it evaluates the operation "after unwrapping semantics-preserving parentheses and built-in conversions". `UnwrapOperation` no longer unwraps parentheses (`IParenthesizedOperation` was dropped), and its own new summary says that parentheses and `!` produce no operation in C#. The summary describes the previous unwrap. This is comment-only and cannot reach compiled behavior or diagnostics: `IsNullLikeOperation`'s body is unaffected by the comment. | Change the summary to name only the built-in conversions, and say that a `throw` branch or arm is skipped, as `DoValueBranchesSatisfy` defines |

### Against the specs
- **SHARED-EQUAL-002 and SHARED-DIAG-005.**
  - `IsDefinitelyNonCustomEqualityComparerExpression` skips the transparent wrappers at the top level (`SkipTransparentWrappers`) and judges the operation. Inside the operation tree, C# produces no node for parentheses or `!`, so nested wrappers need no handling.
  - Conditionals and `switch` expressions go through `GetReachableBranches`, which gives the chosen branch when the condition is a constant, and `DoValueBranchesSatisfy`, which skips a `throw` branch and requires at least one branch that produces a value. All three walks use them: non-custom, null-like, and framework default.
  - The harness confirmed these probes, beyond the tests:
    - `((flag ? null : throw …))!`, reported;
    - `((Holder)null)?.Comparer!`, reported;
    - `true ? null : throw …`, reported;
    - `false ? null : comparer`, not reported;
    - `mode switch { 0 => (null), 1 => throw …, _ => ((EqualityComparer<S>.Default))! }`, reported;
    - `default!` and `(default(IEqualityComparer<S>))!`, reported.
- **RH1001-003.**
  - `HasExplicitEqualityComparerInitializer` unwraps through the shared owner, and its conditional and `switch` cases use `DoValueBranchesSatisfy`.
  - Probes that hold:
    - a property initializer with a `[with(c)]`-or-`throw` conditional, not reported;
    - a `switch` with a `throw` arm and a `([with(c), x])!` arm, not reported;
    - `((HashSet<S>)([with(c)]))!`, not reported;
    - `new((_flag ? null : throw …))` (compile error `CS0121`, so it was dropped, as `03-skeptic.md` found for the positional form).
- **SHARED-EQUAL-005.** `IsNullLikeDefaultType` returns `ITypeParameterSymbol.IsReferenceType`, which is the compiler's own criterion (answer 4; FC-044 avoided). The other paths agree with it: for a type parameter that is known to be a reference type, `default(T)` also carries a `null` constant, so `IsNullLikeOperation`'s constant check and the type check give the same answer. The tests cover all nine type parameters `TC`…`TZ` of the example and the chains.
- The issue's instances hold. The dropped instance `Distinct(flag ? null : Default!)` stays reported (decision 7), pinned by `VerifyFormOfArgumentDecidesWhetherComparerIsCustom` `#7`.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Transparency of parentheses and `!` (SHARED-DIAG-005) | `GetTransparentOperand`: one `ParenthesizedExpressionSyntax` or `SuppressNullableWarningExpression` level, applied in a loop downward (`SkipTransparentWrappers`) and upward (`GetOutermostTransparentWrapper`) | Operation path: no parentheses or `!` operations exist in C#, so only the top-level skip is needed before `GetOperation` | Both stop at the same node kinds; upward and downward use the same operand function, so a wrapper chain is climbed as far as it is descended | holds |
| A `throw` branch or arm produces no value | `DoValueBranchesSatisfy`: the syntax of each reachable branch or arm, after the transparent wrappers, is `ThrowExpressionSyntax` | SHARED-DIAG-005 names only conditional branches and `switch` arms; a `??` with a `throw` operand and a `switch` whose arms are all `throw` stay unspecified (decision 3) | The helper is used by exactly these two parent kinds, in both the operation walk and RH1001's syntax walk; a parenthesized `throw` does not compile, so the wrapper skip cannot widen it | holds |
| A constant condition picks one branch | Helper: `IConditionalOperation.Condition.ConstantValue`; RH1001: `semanticModel.GetConstantValue(conditional.Condition)` | Each serves its own requirement list (SHARED-EQUAL-002, RH1001-003); both were already there on `main` | Both read the compiler's constant for the same condition node | holds (two readers of one compiler value, not two models) |
| `default` of a type parameter is `null` | `IsNullLikeDefaultType` → `IsReferenceType` | The constant check in `IsNullLikeOperation` (a `null` constant exists exactly for type parameters known to be reference types) | Same compiler fact | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| SHARED-DIAG-005 transparency | `rg -n "SuppressNullableWarningExpression\|ParenthesizedExpressionSyntax\|ThrowExpressionSyntax" src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs src/Reihitsu.Analyzer/Rules/Performance/RH100*`: only `EqualityComparerArgumentUtilities.GetTransparentOperand` (lines 147–148) and `DoValueBranchesSatisfy` (line 70). RH1001's four former copies are gone (decision 5). `rg -l SHARED-DIAG-005 sdd/specs`: only struct-equality and RH1001 use the requirement; the other `SuppressNullableWarningExpression` hits in `src` (`FluentChain`, RH3002, RH5116, `AttachedPartGapUtilities`) belong to layout and clarity decisions | one owner |
| `default(T)` judgement | `IsNullLikeDefaultType` only; `IsKnownReferenceType` deleted (09) | one owner |
| A non-user-defined cast is transparent | `UnwrapOperation` (comparer value, SHARED-EQUAL-002) and RH1001's `CastExpressionSyntax` case (initial value, RH1001-003); both on `main` before the run | Two requirements, each with its own owner; both read `Conversion.IsUserDefined` | justified |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH1002 `VerifyFormOfArgumentDecidesWhetherComparerIsCustom`, `…ArgumentThatCanOnlyProduceNullOrThrowIsNotCustom`, `…ThrowBranchOrArmAtEveryLevel…`, `…WrappedArgumentThatCanOnlyProduceNullOrDefaultComparerIsReported`, `…NestedParenthesesAndNullForgivingOperator…`, `…WrappedArgumentWithCustomOperandIsNotReported` | Exactly the marked calls are reported, on the method name | A missing, extra, or moved RH1002 on any line | `Verify` with numbered markup locations, exact location and count | adequate |
| RH1002 `VerifyDefaultOfTypeParameterIsNoComparerOnlyWhenKnownToBeReferenceType`, `…ChainIsNoComparerOnlyWhenItReachesClassType`, `…InsideOtherFormsIsJudgedByItsConstraint`; RH1001 `VerifyCreationWithDefaultOfTypeParameterIsReportedOnlyWhenKnownToBeReferenceType` | `default(T)` is non-custom exactly for the compiler-known reference types, on both sides of the class versus class-type chain (FC-003) | `default(TU)` or `default(TZ)` reported, or `default(TW)` or `default(TY)` not reported | `Verify`, exact markup | adequate |
| RH1001 `…CreationWithComparerArgumentThatCanOnlyProduceNullOrThrowIsReported`, `…DeclarationPickingBetweenCustomComparerCreationAndThrowIsNotReported`, `…ThrowBranchOrArmAtEveryLevelOfTheInitialValue…`, `…CreationWithWrappedNonCustomComparerArgumentIsReported`, `…OnlyInitialValuesOfRecognizedCreationFormsExemptTheDeclaredType` | The declared, cast, or creation diagnostic follows the remaining branches; the reported counterpart of each shape is present | Any listed declaration flips | `Verify`, exact markup (Preview where `with` is used) | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The skeptic's finding (one rule, four implementations) is resolved by decision 5. `rg` confirms one owner (table above), and the changed walks agree (Guard scope).

## thoenissen/Reihitsu#1295

### Findings
_None._

### Against the specs
- **SHARED-EQUAL-001 and SHARED-EQUAL-003.** `LacksEqualityMembers` looks through `Nullable<T>` and through value tuples by `TupleElements`, which flattens `TRest` and covers `ValueTuple<S>`. Any other struct is judged by `AreEqualityMembersImplemented`. Classes, enums, interfaces, and type parameters are `false`. Record structs implement `IEquatable<T>`, so they are `false` too. Neither a nullable value type nor a tuple can contain itself, so the recursion ends. Both rules use this one judgement: RH1001 through `ShouldReportDiagnostic`, RH1002 through `CheckIfDiagnosticShouldBeReported`.
- **RH1001-002 and RH1001-005.**
  - `OnCollectionExpression` reports on `OpenBracketToken` unless `IsAnalyzedByTargetTypeReference` holds, which is the same upward walk a target-typed `new()` uses, or a `with(…)` element passes a custom comparer.
  - The created type comes from the operation, so the operand of a cast is covered.
  - Harness probes that hold:
    - an expression-bodied property whose two conditional branches are `[` (both reported);
    - `[.. _other]` as an initial value (declared type);
    - an array of collection expressions (`HashSet<S>[] g = [[with(c)], [_item]]`: the declared element type and the inner `[` without a comparer are reported);
    - an array creation initializer;
    - a lambda with a conditional body;
    - a `switch` argument;
    - a `#nullable enable` declared type `HashSet<S>?`, with and without `with(c)`;
    - a cast to `HashSet<S>?`.
- **RH1001-003, `with(…)`.** `HasExplicitEqualityComparer` maps the arguments of the `with(…)` element onto `ICollectionExpressionOperation.ConstructMethod.Parameters`, with the shared helper. The tests pin all seven types: constructor-based and builder-based, with a custom comparer exempt and with `null` or `EqualityComparer<S>.Default` reported. `ImmutableHashSet<S> a = [with(equalityComparer: c), x]` (named, builder) and `FrozenSet<S>` with `with(c)` are not reported (probe).
- **The issue's instances.** `Dictionary<S?, int>` and `Dictionary<(int, S), int>` are reported. `HashSet<S> set = [with(_comparer), _item];` is exempt. `Take([_item])` is reported on `[`. All hold (tests `VerifyNullableAndTupleKeysAreJudgedByTheTypesInside`, `…CollectionExpressionPassingCustomComparerThroughWithIsNotReported`, `…CollectionExpressionArgumentIsReportedWhereTargetTypedCreationIs`).
- **Answer 3A.** Anonymous types and records are not looked through (`VerifyAnonymousTypesAndRecordsHoldingSuchStructAreNotReported`).

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Who reports a collection expression: the declared or cast type, or the `[` | Upward: `IsAnalyzedByTargetTypeReference` climbs transparent wrappers, conditional branches, and `switch` arms to an `EqualsValueClause` of a variable or property declarator, or to a cast, and compares the declared or cast type with the created type | Downward: `AreInitializerCreationsUsingExplicitEqualityComparers` (variable declaration, property, cast) → `HasExplicitEqualityComparerInitializer` (wrappers, non-user-defined cast, conditional, `switch`, creation, collection expression) | The upward walk covers the same parent kinds the downward walk descends. Where the downward walk descends further (a cast to another type), the upward walk does not claim ownership, so the creation reports itself: one diagnostic or two, never none. Constant conditions: the upward walk claims both branches, and the downward walk judges only the chosen one. This agrees with RH1001-002, whose exception covers every branch, and was already so on `main` | holds |
| The created type of a collection expression | `GetCollectionExpressionOperation` strips conversions and reads `ICollectionExpressionOperation.Type` | Object creations: `GetTypeInfo(objectCreation).Type` | A collection expression has no natural type, so its operation type is the target type, the same type a target-typed `new()` reports | holds |
| The `with(…)` element | `Elements.OfType<WithElementSyntax>().FirstOrDefault()` | The language allows only one `with` element, as the first element | no second element to miss | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Look-through of nullable value types and tuples | `rg -n "IsTupleType\|System_Nullable_T\|IEquatable" src/Reihitsu.Analyzer`: only `StructEqualityPerformanceAnalyzerBase.LacksEqualityMembers`. Other hits (`CognitiveComplexityWalker`, RH3103, RH8306, `IsNullLikeDefaultType`) serve unrelated decisions | one owner |
| A struct lacks equality members | `AreEqualityMembersImplemented` is now called only from `LacksEqualityMembers`; the RH1001 `TypeKind.Structure` and RH1002 `TypeKind.Struct` copies are gone | one owner |
| A creation's comparer argument | `EqualityComparerArgumentUtilities.HasExplicitEqualityComparerArgument`, used by RH1001 (object creations and `with(…)`) and RH1002 (invocations) | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH1001 `VerifyNullableAndTupleKeysAreJudgedByTheTypesInside`, `…SpelledOutNullableAndTupleKeys…`; RH1002 `VerifyNullableAndTupleComparedTypes…`, `…NestedNullableAndTupleKeys…` | Every nesting level and the 8-tuple are reported; the same shapes over types with equality members are not | A missing diagnostic on a nested or `TRest` element, or one reported over `EqualsAndHash`, `int`, a record struct, an enum, or `T` | `Verify`, exact markup | adequate |
| RH1001 collection-expression tests (`…IsReportedInEveryParentThatDoesNotNameTheType`, `…MultiLine…OpeningBracketOnly`, `…OfEveryCollectionTypeIsJudgedByItsWithElement`, `…WithElementArgumentsAreJudgedAsCreationArguments`, `…InitialValueOfCollectionExpressionsIsExempt…`, `…ThroughAliases`, `…OfUncheckedCollectionOrKeyIsNotReported`, `VerifyEveryUseOfTheCollectionTypeIsReported`) | Location is exactly `[`, one per creation, owned by the declared or cast type where RH1001-002 says so | A span covering more than `[`, a double report, or a missing parent | `Verify`, exact markup; .NET 11 reference assemblies where the builder types need them; Preview for `with` | adequate |
| RH1002 `VerifyAnonymousTypesAndRecordsHoldingSuchStructAreNotReported` | Answer 3A | Any RH1002 in it | `Verify` without diagnostics, which fails on any unexpected one | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

## thoenissen/Reihitsu#1296

### Findings
_None._

### Against the specs
- **RH1002-001.** The name pre-filter gains the 14 names. The containing-type check is unchanged, so `ImmutableList`, `ImmutableArray`, `ImmutableSorted*`, and `Tuple` factories are not reported (`VerifyFactoriesOfOtherTypesAreNotReported`). The completeness sentence rests on the skeptic's reflection over .NET 11. I did not re-derive it.
- **RH1002-002.** The dictionary factories compare their first type argument, because they have no key selector. `CountBy`, `AggregateBy`, and the outer joins have `keySelector` or `outerKeySelector`. Tested.
- **RH1002-005 and RH1002-006.**
  - `OnQueryClause` binds a `group` clause through `GetSymbolInfo` and a `join` clause through `GetQueryClauseInfo(…).OperationInfo`. It reports on the keyword through `CheckIfDiagnosticShouldBeReported`, with `null` for the invocation, which skips argument judgement and the `Contains` delegation.
  - Harness probes that hold:
    - a tuple key `group x by (x, 1)`;
    - `let` followed by `group … into`;
    - `join … on (S?)a equals (S?)b into g`;
    - a continuation with a second `group`;
    - a query nested in a `select`;
    - `AsParallel()` and `AsQueryable()` sources, not reported.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which calls are candidates | `IsRelevantMethodName` (name of a member access, member binding, identifier, or generic name) | `IsRelevantContainingType` (the five types) and `_enumerableOnlyMethodNames` | Every added name is in both the pre-filter and the containing types it is checked against; `Create*` on other types fails the containing-type check | holds |
| Query clauses | `GroupClause` and `JoinClause` nodes only | RH1002-006 names `group … by`, `join`, and `join … into`; `orderby`, `select`, and `from` compare nothing | exact | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Compared type of a bound method | `GetEqualityComparisonType`, used for both invocations and query clauses | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyEveryListedMethodIsReported`, `VerifyComparedTypeIsTheSelectedOrPairKey`, `VerifyAddedMethodsAndFactoriesWith{Custom,NonCustom}KeyComparer…`, `VerifyFactoryCalledThroughUsingStaticImportIsReported` | Each listed method is reported on its name with type arguments, unless a custom key comparer is passed | A missing or extra report, or a location without `<S>` | `Verify` with .NET 11 reference assemblies (`Net110ReferenceAssemblies`: no stub of `Enumerable`, so `IsRelevantContainingType` sees the real type), exact markup | adequate |
| `VerifyQueryClausesAreReportedOnTheirKeyword`, `…InEveryEnclosingExpression`, `VerifyMultiLineQueryClauseIsReportedOnTheKeywordOnly`, `VerifyQueryClauseIsJudgedByItsKey`, `VerifyQueryClauseBindingToAnotherTypeIsNotReported` | Exactly the keyword token is reported, for `Enumerable` bindings only | A span wider than the keyword, or a report over `ParallelQuery` or a type's own `GroupBy` | `Verify`, exact markup | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

## thoenissen/Reihitsu#1297

### Findings
_None._

### Against the specs
SHARED-EQUAL-004 holds. `HasExplicitEqualityComparerArgument` skips a parameter named `valueComparer`. Of the methods and constructors these rules check, the requirement names exactly that parameter of `ToImmutableDictionary`, `Create`, `CreateBuilder`, and `CreateRange` as the value comparers, and no RH1001 constructor or collection-expression builder has one (`03-skeptic.md`, `ctor.cs`).

Harness probes that hold:
- named `keyComparer: null, valueComparer: comparer`, reported;
- swapped named `valueComparer: null, keyComparer: comparer`, not reported.

The issue's instance (an `int` value comparer) is reported, and a key comparer still exempts. Both are tested (`VerifyValueComparerDoesNotExemptTheOperation`, `…ForEveryDictionaryFactoryAndNamedArgument`).

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A comparer counts only for the compared type | The bound parameter's name (`not "valueComparer"`) and its unbound type `IEqualityComparer<>` | SHARED-EQUAL-004's list, which names the parameter, not a type argument | Same parameter set; the check applies to RH1001 and RH1002 alike, through the one helper | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comparer parameter counts | `rg -n "valueComparer" src`: only `EqualityComparerArgumentUtilities.cs:126` | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyValueComparerDoesNotExemptTheOperation`, `VerifyValueComparerIsJudgedByItsParameterForEveryDictionaryFactoryAndNamedArgument` | A value comparer never exempts; a key comparer does, positional or named in either order (FC-003, FC-016) | A report with a custom key comparer, or none with only a value comparer | `Verify`, exact markup | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

## Whole run

### Visible output is decided (check 10)
Every changed or added expected value in the two test classes is demanded by a requirement as the run changes it, under one of these decisions:
- the change docs' `Decisions`: P16 and round 7a for #1290; rounds 7b and 5A, 2A for #1295; rounds 7b and 1A, P21 for #1296; 3A for #1297;
- `00-lead.md` *Maintainer answers* 2 to 4 (batch 1, and answers 3 and 4).

The cells the tests add beyond the spec examples follow the normative sentences. Examples:
- a `??` right operand reports both the declared type and `[`: RH1001-002 exempts only an initial value or a cast operand, and RH1001-003 leaves `??` reported;
- a conditional argument reports each `[`;
- `using static` `Create(item)` is reported on its name.

The rule-page changes match the decided outputs: nullable and tuple keys, collection expressions and `with(comparer)`, the method list, the query clauses, and "for the compared keys". No undecided output.

### Cost of special cases (check 11)
The production code serves only behavior the maintainer decided. The added production code is about 20 lines net (`06-implementer.md`), with no new type. The run declares no shape unsupported, so FC-042 does not apply.

### Scope (check 9)
The diff stays within the four issues and the counterparts they name. `Net110ReferenceAssemblies` serves only the tests that need .NET 11 APIs.

### Comments (check 8)
`git diff af11578...HEAD -- src tests | grep -E "^\+.*(TODO|#[0-9]{3,}|issue [0-9])"`: none. Every changed method's summary describes the new code, except finding #1.

### Failure classes dismissed
- FC-001, FC-002, FC-003: checked, not dismissed (Guard scope tables). "At every level" is a condition of both walks, and both sides of each changed condition are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021, and the matrices *Both sides of a removed token*, *Trivia in a gap*, *Documentation-comment ownership*, and *Tokens that touch*: neither rule has a code fix, and no token, trivia, or line is edited. The guards inspect node kinds, never trivia. The multi-line form is tested for both new locations.
- FC-006, FC-022, FC-024, FC-025, FC-026, FC-029, FC-036: no rewrite, rename, or literal handling.
- FC-023: `FindParameterByName` compares `Identifier.ValueText`, which drops a verbatim `@`, and `IParameterSymbol.Name` carries no `@`, so the `valueComparer` check holds for verbatim names.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix.
- FC-010, FC-011, FC-012, FC-028, FC-038 to FC-042, and *Tab width across formatter phases*: no formatter or precheck change.
- FC-013, FC-014: content rules (performance) that the formatter does not judge. `rg` found no code fix or formatter phase in `src/Reihitsu.Analyzer.CodeFixes` or `src/Reihitsu.Formatter` that writes a collection expression or a query clause.
- FC-015, FC-016: checked (Policy ownership tables). There is one owner per policy, and the alias path, the name pre-filter, the containing-type check, and all seven collection types are covered.
- FC-027 with the matrix *Parents of the handled node*: checked for collection expressions and query clauses, against the tests and the harness probes above. Every cell holds.
- *Picking the last element*: the only pick by position is the `with(…)` element, which the language allows once, as the first element.
- FC-017, FC-033, FC-034, FC-035: the tests assert exact diagnostic spans and counts. Expected values come from the specs (`05-test-implementer.md`, which records failing counts before the implementation), and the issue's real shapes are tested. The `Default!` cousin stays reported next to the real `( … )!` shape. Line endings do not reach a token-span diagnostic.
- FC-031: finding #1.
- FC-032: the Release build is from after the last `src` commit. The cleaner's change is form-only and was followed by a filtered RH1001 and RH1002 run.
- FC-037: not a text-only change.
- FC-044: `default(T)` reads the compiler's `IsReferenceType`. Argument-to-parameter mapping by syntax position is the existing helper's approach, unchanged. Its reuse for `with(…)` maps onto `ConstructMethod.Parameters`, and the tests show it right for the constructor-based and the builder-based types. No checked method has an `IEqualityComparer<T>` `params` parameter, which the mapping could miss.

### Hints
- Pre-existing, unspecified: RH1002 reports a generic method called through `using static` without a member access, such as `CreateBuilder<S>()` after `using static System.Collections.Immutable.ImmutableHashSet;`, on the whole invocation. `OnInvocationExpression` has no `GenericNameSyntax` case. RH1002-005 names a location only for member access, null-conditional access, and query keywords, and the test implementer left it unpinned (`05-test-implementer.md`). The run's factories make the shape more reachable, because `CreateBuilder<S>()` always needs explicit type arguments.
- Pre-existing: the summary of RH1001's `OnImplicitObjectCreation` ("whose target collection type is referenced through an alias") did not describe the method before this run either. The run changed only its call arguments.

### Follow-up candidates
_None_ beyond those already in `00-lead.md`.
