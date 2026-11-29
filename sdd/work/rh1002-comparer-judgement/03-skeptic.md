Role: skeptic
Commit: fe6ba85
Verdict: #1290: proceed; #1295: output question; #1296: proceed; #1297: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: thoenissen/Reihitsu#1290 (with its agent comment), #1295, #1296, #1297, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the three change docs under `sdd/changes/2026-11/`, and the diff of `sdd/specs/shared/struct-equality.md`, `sdd/specs/analyzer/RH1001.md`, `sdd/specs/analyzer/RH1002.md`, and `documentation/rules/RH100{1,2}.md` against `origin/main`.

How facts were taken. RH1001 and RH1002 have no code-fix provider, so `scripts/apply-fix.sh` refuses them, and no other repository script runs an analyzer by itself. Today's diagnostics come from the spec author's scratch harness. It compiles every `*.cs` file in a directory against the .NET 11 runtime assemblies under `LanguageVersion.Preview`, runs the RH1001 and RH1002 analyzers from `src/Reihitsu.Analyzer/bin/Release` (the analyzer source is unchanged on this branch), and prints how today's diagnostics differ from the `{|RH100x:…|}` markup. Command: `dotnet <scratchpad>/harness/out/harness.dll <fixture-dir>`. The markup in the fixtures below is the outcome the spec requires after the change. Each output line names a diagnostic that is expected but not reported today, or reported today but not expected. Facts about the .NET 11 API come from reflection run with `dotnet run <file>.cs`. All fixtures are in the session scratchpad, outside the repository.

## thoenissen/Reihitsu#1290

### Premise

Real, with one wrong instance. The analyzer is the caller: it runs on any compiled user code.

Fixture `p1290-rh1002.cs`, inside `void M(IEnumerable<S> items, IEqualityComparer<S> comparer, bool flag, bool other, int mode)` with `struct S { }`. Every line is marked `{|RH1002:Distinct|}` except the last two.

```csharp
items.Distinct(flag ? null : throw new InvalidOperationException());                 // line 13
items.Distinct((flag ? null : EqualityComparer<S>.Default));                         // 14
items.Distinct(flag ? null : EqualityComparer<S>.Default!);                          // 15
items.Distinct(flag ? (null) : EqualityComparer<S>.Default);                         // 16
items.Distinct(flag ? null : (EqualityComparer<S>.Default));                         // 17
items.Distinct(((flag ? null : EqualityComparer<S>.Default))!);                      // 18
items.Distinct((IEqualityComparer<S>)(flag ? null : EqualityComparer<S>.Default));   // 19
items.Distinct(flag ? null : (null as IEqualityComparer<S>));                        // 20
items.Distinct((null as IEqualityComparer<S>)!);                                     // 21
items.Distinct((IEqualityComparer<S>)null ?? (EqualityComparer<S>.Default));         // 22
items.Distinct(mode switch { 0 => (null), _ => EqualityComparer<S>.Default! });      // 23
items.Distinct(flag ? (other ? null : throw new InvalidOperationException()) : EqualityComparer<S>.Default); // 24
items.Distinct(mode switch { 0 => null, 1 => throw new InvalidOperationException(), _ => EqualityComparer<S>.Default }); // 25
items.Distinct((flag ? null : throw new InvalidOperationException()));               // 26
items.Distinct((default(IEqualityComparer<S>))!);                                    // 27
items.Distinct(EqualityComparer<S>.Default ?? throw new InvalidOperationException()); // 28
items.Distinct(flag ? comparer : throw new InvalidOperationException());             // not reported
items.Distinct((flag ? comparer : null));                                            // not reported
```

Output: `expected, not reported today` for lines 13, 14, 18, 21, 24, 25, 26. Every other line matches today's output.

- The issue says `Distinct(flag ? null : Default!)` is not reported today. That is **wrong**: line 15 is reported today, because there `!` applies only to `Default`. The form that is not reported today is `(…)!` around a whole composite expression (lines 18 and 21). The existing test `VerifyWrappedArgumentThatCanOnlyProduceNullOrDefaultComparerIsNotReported` already pins this as `(flag ? null : EqualityComparer<S>.Default)!`. The spec gets this right: SHARED-EQUAL-002's example and the change doc both keep `flag ? null : EqualityComparer<S>.Default!` reported and unchanged.
- The other instances in the issue hold: lines 13, 14, and 26 (RH1002), and the RH1001 fixture below.

Fixture `p1290-rh1001.cs`, inside class `C` with fields `IEqualityComparer<S> _comparer; bool _flag; int _mode;`:

```csharp
Dictionary<S, int> a = _flag ? new(_comparer) : throw new InvalidOperationException();                  // line 16
Dictionary<{|RH1001:S|}, int> b = new(comparer: _flag ? null : throw new InvalidOperationException());    // 17
Dictionary<S, int> d = (_flag ? new(_comparer) : throw new InvalidOperationException());                // 19
Dictionary<S, int> e = _flag ? (new(_comparer)) : throw new InvalidOperationException();                // 20
Dictionary<S, int> f = _mode switch { 0 => new(_comparer), 1 => (new(_comparer))!, _ => throw new InvalidOperationException() }; // 21
Dictionary<{|RH1001:S|}, int> g = new((null as IEqualityComparer<S>));                                    // 22
```

Output: `expected, not reported today` for lines 17 and 22; `reported today, not expected` for lines 16, 19, 20, and 21. Two further lines of the fixture passed a bare `null`-or-throw positionally. They hit `CS0121`, an ambiguity between `Dictionary(IEqualityComparer<S>)` and `Dictionary(IDictionary<S, int>)`, so they were dropped. A test has to pass the comparer by name, as the spec's `z` does.

`default(T)` (the agent comment, answer 4A): the existing test `VerifyDefaultOfTypeParameterNotConstrainedToValueTypeCountsAsNoComparer` pins today's output, which reports `default(TC)`, `default(TN)`, and `default(TR)` and does not report `default(TV)`. In `IsNullLikeDefaultType`, any type that is not a value type counts as `null`, and that includes every type parameter not constrained to `struct`.

### Mechanism and candidates

Three mechanisms, one per part:

- **Wrapped argument (RH1002 argument, RH1001 creation argument):** an argument whose outermost syntax is parentheses or `!` counts as not custom only when the form inside is a `null` constant or always produces `EqualityComparer<T>.Default`. Every form inside that mixes `null` and `Default` makes it custom. Probed members: conditional (14, 18), `switch` (below), null-conditional access with a `null` receiver (below), and `as` (21, and RH1001 line 22). Members that hold today: a parenthesized `??` that always produces `Default`, a cast of a parenthesized form (19), and parentheses or `!` nested inside a branch, arm, or operand (16, 17, 20, 22, 23).
- **`throw`:** a `throw` branch or arm counts as a form of neither list. It makes every conditional or `switch` that holds it custom, at any nesting level (13, 24, 25, 26; RH1001 17). It also leaves every RH1001 initial value that holds it reported (RH1001 16, 19, 20, 21).
- **`default(T)`:** `default` of any type parameter not constrained to `struct` counts as `null`.

Decision sites, all in `EqualityComparerArgumentUtilities` and `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer`:

- the syntax unwrap loop in `IsFrameworkDefaultEqualityComparerExpression`, which handles parentheses, `!`, and casts;
- `UnwrapOperation`, which handles conversions and parenthesized operations;
- the operation `switch` in `IsDefinitelyNonCustomEqualityComparerOperation`, `IsNullLikeOperation`, and `IsFrameworkDefaultEqualityComparerOperation` (coalesce, conditional, switch, conditional access);
- `IsNullLikeDefaultType`;
- RH1001's `HasExplicitEqualityComparerInitializer`, a syntax walk over parentheses, `!`, casts, conditional, switch, and the two creation forms.

Fixture `p-rh1002-parens.cs`. Every line is expected `{|RH1002:Distinct|}`:

```csharp
items.Distinct((mode switch { 0 => null, _ => EqualityComparer<S>.Default }));   // line 19
items.Distinct(((IEqualityComparer<S>)null ?? EqualityComparer<S>.Default));       // 20
items.Distinct((((Holder)null)?.Comparer));                                         // 21
items.Distinct((flag ? null : EqualityComparer<S>.Default)!);                       // 22
items.Distinct((IEqualityComparer<S>)(null as IEqualityComparer<S>));               // 23
```

Output: `expected, not reported today` for lines 19, 21, and 22. Lines 20 and 23 match today's output.

### Breaking inputs

Failure classes: FC-002 (the qualifier "at every level of the forms" must become a condition of the check, not hold only at the outermost level), FC-003 (one `throw` arm next to the boundary where every arm is `throw`, which stays unspecified), FC-016 and FC-015 (the same transparency rule in four places, see *Architecture findings*), FC-031 (the XML summaries of the helper and of the characterization tests describe today's behavior), FC-034 (the issue's `!` instance is a cousin of the real one), and FC-035.

Class matrix for the wrapped argument:

| Axis | Members |
|---|---|
| Wrapper | `( … )`; `( … )!`; `(( … ))`; a cast that is not user-defined around `( … )`, which holds today |
| Form inside | conditional over `null`/`Default`; `switch` over `null`/`Default`; null-conditional access with a `null` receiver; `null as X`; `??` that always produces `Default`, which holds today; constant `null`, which holds today |
| Surface | RH1002 argument; RH1001 explicit creation argument; RH1001 target-typed creation argument; RH1001 `with(…)` argument (thoenissen/Reihitsu#1295) |

Probed: RH1002 `( … )` and `( … )!` over conditional, `switch`, conditional access, and `as` all fail today, and `??` holds. RH1001 `new((null as …))` fails. The test implementer covers each failing member on RH1002 and at least one on each RH1001 surface.

Class matrix for `throw`:

| Axis | Members |
|---|---|
| Position | conditional branch; `switch` arm among two or more arms; nested conditional inside a branch; inside parentheses |
| Other branches | all not custom, so the operation is reported; one custom, so it is not reported, which holds today |
| Surface | RH1002 argument; RH1001 creation argument (named `comparer:`); RH1001 initial value of a declaration; RH1001 cast operand; RH1001 property initializer |

The boundary stays unspecified: a `switch` whose arms are all `throw`, and `null ?? throw`. Accepted as decision 3 of `00-lead.md`.

Matrix for `default(T)`, by constraint: none plus an interface; `notnull`; `struct`; `class`; `class?`; a class type; another type parameter that is a reference type. All seven are in SHARED-EQUAL-005's example. Surfaces: RH1002 argument and RH1001 creation argument. The RH1001 member is only in the change doc (`new(default(TC))`).

Existing tests that pin values this issue changes, so they are updated rather than duplicated:

- RH1002: `VerifyArgumentThatCanOnlyProduceNullOrThrowCountsAsCustom`, `VerifyWrappedArgumentThatCanOnlyProduceNullOrDefaultComparerIsNotReported`, `VerifyDefaultOfTypeParameterNotConstrainedToValueTypeCountsAsNoComparer`, and `VerifyFormOfArgumentDecidesWhetherComparerIsCustom` (whose example gained lines);
- RH1001: `VerifyCreationWithComparerArgumentThatCanOnlyProduceNullOrThrowIsNotReported`, `VerifyDeclarationPickingBetweenCustomComparerCreationAndThrowIsReported`, `VerifyCreationWithWrappedAsExpressionComparerArgumentIsNotReported`, and `VerifyCreationWithDefaultOfTypeParameterNotConstrainedToValueTypeIsReported`.

Still uncovered:

- `( … )!` over a conditional, which is pinned only as today's behavior;
- `( … )` over a `switch` and over a conditional access;
- a nested `throw` inside a branch;
- a `throw` arm in the middle of three arms;
- a property initializer with a `throw` branch;
- RH1001 `default(TC)`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH1002 analyzer, through `EqualityComparerArgumentUtilities` | must change |
| RH1001 analyzer (comparer argument through the helper; `HasExplicitEqualityComparerInitializer`) | must change |
| `StructEqualityPerformanceAnalyzerBase` | not involved |
| Code fix, Fix All | not involved: neither rule has one, and none is added (SHARED-EQUAL non-goal) |
| Formatter, `Reihitsu.Core` | not involved; `src/Reihitsu.Core` has no helper for SHARED-DIAG-005 (`rg` for unwrap or parenthesis helpers found only private copies in the analyzer project) |
| Rule pages | must stay (the change doc says so; the forms are corner cases) |
| Tests | the eight above change; the uncovered members above are added |

### Refuse option

Refusing means leaving the `throw`, wrapped, and `default(T)` forms as they are today. That costs nothing, but it contradicts the maintainer's P16 reading (round 7a) and SHARED-DIAG-005, which applies to every rule. The requested change is a few branches in an existing helper and in one RH1001 method, with no new type. The class is rare:

- RH3002 (on by default, with a fix) already reports parentheses around a whole argument and around a declaration's initial value, so every wrapped-argument input except `( … )!` and parentheses around a `switch` (exempted by RH3002-003) is rare by definition (`sdd/policy.md`, *Code-fix coverage*);
- a comparer argument that is either `null` or throws makes no sense as code;
- `default(T)` of an interface-constrained comparer type parameter is uncommon.

Declaring a shape unsupported is not an option: no formatter phase or code fix is involved. No simpler option.

### Output questions

_None._

### Internal choices

- **The change doc misses members of the wrapped class.** *RH1002 — a non-custom comparer argument in parentheses* lists only `(conditional)` and `(as)`. `((switch))`, `((((Holder)null)?.Comparer))`, `(conditional)!`, and `(null as …)!` change too, from not reported to reported. The requirement already decides them ("at every level"). I recommend that the spec author add them, or one sentence naming the class, to the change doc, and one `( … )!` line to SHARED-EQUAL-002's example, so the test implementer and the auditor see the full set. Nothing visible is in question.
- **`where T : System.Enum, IEqualityComparer<S>`.** Taken literally, SHARED-EQUAL-005's "a class type" covers `System.Enum`, which makes `default(T)` `null`, so the call is reported, as it is today (`p-rh1002-parens.cs` line 24 is reported today). Roslyn's notion of "known to be a reference type" excludes `Enum`, because `T` can then be an enum. No type argument satisfies both constraints (an enum implements no interface, and `System.Enum` does not implement `IEqualityComparer<S>`), so such a method can never be called. I recommend that SHARED-EQUAL-005 leave a `System.Enum` constraint unspecified (wording only), so that no test pins either outcome. If the lead prefers to decide it, it becomes an output question.

### Issue goals

- Drop the instance "`Distinct(flag ? null : Default!)` → reported; actual: not reported". It is reported today, and the spec keeps it unchanged. Its real counterpart is `(flag ? null : Default)!`. No visible output changes.
- The "Requirements" line names RH1002-001, which this issue does not change. Harmless.
- The agent comment's `default(T)` instance said "constraint `class`". Answer 4A widened it to `class`, `class?`, and class-type constraints. Already decided.

### Architecture findings

**One rule, four implementations.** SHARED-DIAG-005 decides which expression a wrapped comparer argument or initial value stands for. Four places implement that decision:

1. The syntax unwrap loop in `EqualityComparerArgumentUtilities.IsFrameworkDefaultEqualityComparerExpression` (parentheses, `!`, casts), together with `GetConstantValue`.
2. `EqualityComparerArgumentUtilities.UnwrapOperation` and the operation walks that build on it (conditional, `switch`, coalesce, conditional access), which serve every form that mixes `null` and `Default`.
3. `RH1001…Analyzer.HasExplicitEqualityComparerInitializer` (a downward syntax walk).
4. `RH1001…Analyzer.IsAnalyzedByTargetTypeReference` (an upward syntax walk over parentheses, `!`, conditional, `switch` arm, and cast).

The first two disagree inside one helper:

- `items.Distinct(((IEqualityComparer<S>)null ?? EqualityComparer<S>.Default))` is reported today, while `items.Distinct((flag ? null : EqualityComparer<S>.Default))` and `items.Distinct((mode switch { 0 => null, _ => EqualityComparer<S>.Default }))` are not (`p-rh1002-parens.cs` lines 19 and 20, `p1290-rh1002.cs` line 14);
- none of the four treats `throw` as no value.

This run changes all four: `throw` in places 2 and 3, and collection expressions in places 3 and 4 (thoenissen/Reihitsu#1295). The issue's own defect is this disagreement, so it reaches the run (`findings.md`, *Architecture findings*). Everything stays within the components the run already changes.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1295

### Premise

Real. Fixture `p1295-rh1001.cs`, with `struct S { public int Value; }` and `record struct R(S Inner);`:

```csharp
Dictionary<{|RH1001:S?|}, int> a;                                          // line 16
Dictionary<{|RH1001:(int, S)|}, int> b;                                    // 17
HashSet<{|RH1001:(int, int, int, int, int, int, int, S)|}> c;              // 18
HashSet<{|RH1001:System.ValueTuple<S>|}> d;                                // 19
HashSet<{|RH1001:System.Nullable<S>|}> e;                                  // 20
HashSet<R> f;                                                              // 21
HashSet<{|RH1001:KeyValuePair<int, S>|}> g;                                // 22
...
HashSet<S> h = [with(_comparer), _item];                                   // 34
Take({|RH1001:[|}_item]);                                                  // 35
Take({|RH1001:[|}.. items]);                                               // 36
TakeImmutable({|RH1001:[|}_item]);                                         // 37
TakeImmutable([with(_comparer), _item]);                                   // 38
List<HashSet<{|RH1001:S|}>> nested = [{|RH1001:[|}_item]];                 // 39
HashSet<{|RH1001:S|}> cond = items.Count > 0 ? [_item] : [];               // 40
ImmutableHashSet<S> imm = [with(_comparer), _item];                        // 41
```

Here `Take(HashSet<S>)` and `TakeImmutable(ImmutableHashSet<S>)` are methods of the class.

Output: `expected, not reported today` for lines 16–20, 35, 36, 37, and 39; `reported today, not expected` for lines 34 and 41. Line 21 (the record struct), line 22, line 38, and line 40 match today's output. The three instances in the issue reproduce.

Fixture `p1295-rh1002.cs`: `nullables.Distinct()` and `items.GroupBy(x => (x.Value, x))` are not reported today, and neither is a `join … on (a.Value, a) equals (b.Value, b)` clause. `items.GroupBy(x => new { x.Value, x })`, `records.Distinct()` over `IEnumerable<R>`, and `items.GroupBy(x => new R(x))` are not reported today either, and the spec keeps them unreported (see *Output questions*).

Runtime probe `eq.cs` (`dotnet run eq.cs`). `S` holds a field of a class `Probe` whose `Equals` and `GetHashCode` print, so the output shows when `ValueType.Equals` or `ValueType.GetHashCode` of `S` runs:

```
tuple: [ValueType.Equals of S reached Probe.Equals]
nullable: [ValueType.Equals of S reached Probe.Equals]
anonymous: [ValueType.Equals of S reached Probe.Equals]
record struct: [ValueType.Equals of S reached Probe.Equals]
record class: [ValueType.Equals of S reached Probe.Equals]
anonymous hash: [S hashed via ValueType.GetHashCode]
```

SHARED-EQUAL-003's Why holds for tuples and `Nullable<T>`. It holds just as much for anonymous types, record structs, and record classes, which SHARED-EQUAL-001 keeps excluded.

Facts from reflection over .NET 11 (`refl.cs`):

- `ImmutableHashSet<T>`, `ImmutableDictionary<TKey, TValue>`, `FrozenSet<T>`, and `FrozenDictionary<TKey, TValue>` carry `[CollectionBuilder]` (`ImmutableHashSet.Create`, `ImmutableDictionary.CreateRangeWithOverwrite`, `FrozenSet.Create`, `FrozenDictionary.Create`).
- `HashSet<T>`, `Dictionary<TKey, TValue>`, and `ConcurrentDictionary<TKey, TValue>` carry none, so they are built through a constructor.

The arguments of a `with(…)` element therefore bind to a builder method for four of the seven types and to a constructor for the other three. Line 41 shows that `with(comparer)` on a builder type compiles and is reported today.

Key-value elements (`[k: v]`) do not parse with this SDK's compiler, even under `Preview` (`CS1003`). `ISet<S>` and `IReadOnlySet<S>` targets are `CS9174` (not constructible), as the spec author's `probe/coll.cs` shows. So no collection expression creates a hash-based collection behind an interface type. Those cases are unreachable and are dropped.

### Mechanism and candidates

Behavior change; no mechanism sentence. Candidates come from the dispatch code:

- RH1001 registers `GenericName`, `IdentifierName` (alias uses), `ObjectCreationExpression`, and `ImplicitObjectCreationExpression`. The change adds collection expressions as a creation form, both reported and exempting (`with(…)`). The three syntax walks that must recognize them are `AreInitializerCreationsUsingExplicitEqualityComparers` (declaration, property, cast), `HasExplicitEqualityComparerInitializer`, and `IsAnalyzedByTargetTypeReference`. The alias path `AnalyzeAliasedTypeReference` calls the first of these too.
- The key judgement in `StructEqualityPerformanceAnalyzerBase.AreEqualityMembersImplemented`, called through RH1001's `ShouldReportDiagnostic` (`TypeKind.Structure` on the first type argument) and RH1002's `CheckIfDiagnosticShouldBeReported` (`TypeKind.Struct` on the compared type). Defining types: `System.Nullable<T>`, and the value tuples `ValueTuple<T1>` through `ValueTuple<T1, …, T7, TRest>`.

### Breaking inputs

Failure classes: FC-016 (the alias path and every syntax walk need the new form), FC-027 (parents of the collection expression), FC-002 ("at every level of nesting"), FC-003, FC-031, and FC-035.

Matrix *Parents of the handled node*, for a collection expression converted to a checked collection. The outcome follows RH1001-002 and RH1001-005, checked against how today's code treats a target-typed `new()` in the same parent:

| Parent | Expected |
|---|---|
| argument | `[` reported (spec) |
| initial value of a local or field of the same type | declared type only (spec) |
| property initializer `HashSet<S> P { get; } = [a];` | declared type only |
| expression body of a method or property | `[` (spec `CreateFrom`) |
| `return` statement | `[` |
| `yield return` into `IEnumerable<HashSet<S>>` | `[` |
| assignment | `[` (spec) |
| lambda expression body | `[` |
| cast operand | cast type only (spec) |
| branch of a conditional or arm of a `switch` in a declaration | declared type only (probe line 40) |
| the same inside an argument | `[` on each branch, as with `new()` |
| right operand of `??` in a declaration | declared type and `[`, as with `new()` (compiles: unverified, check first) |
| element of another collection expression | inner `[` (probe line 39) |
| tuple element `(HashSet<S>, int) t = ([a], 1);` | `[`, as with `new()` |
| object-initializer member | `[` |

Nesting: the expression at the top of its parent, and nested in another collection expression. Form: one line, and several lines with the `[` on its own line (the location must still be the `[` token only).

Other candidates:

- **Collection type:** each of the seven, split by creation kind. Constructor-based: `HashSet`, `Dictionary` (`[]` and `[with(comparer)]` compile for `Dictionary<S, int>`; `probe/coll.cs` from the spec author). Builder-based: `ImmutableHashSet`, `FrozenSet`, `ImmutableDictionary`, `FrozenDictionary`. For both kinds, `with(custom)` is exempt and `with(null)`, `with(EqualityComparer<S>.Default)`, or `with(capacity: n)` is reported. Probe line 41 is a builder-type member that is reported today and must be exempt.
- **`with(…)` argument forms:** positional, named `with(comparer: …)`, and every SHARED-EQUAL-002 form, including the thoenissen/Reihitsu#1290 `throw` and wrapped members.
- **Spread and empty:** `[.. items]` and `[]`.
- **Alias declarations:** with the collection-expression and `with(…)` forms, such as `using Set = HashSet<S>;` followed by `Set s = [with(_comparer), _item];`, which must be exempt. Also an alias of a nullable or tuple key, such as `using Map = Dictionary<(int, S), int>;`.
- **Nullable and tuple keys:** `S?`; `Nullable<S>` spelled out; `(int, S)`; `(int, S)?`; `(S?, int)`; `(int, (string, S))`; the 8-element tuple, whose eighth element sits in `TRest` (probe line 18); the 1-tuple `ValueTuple<S>` (line 19); a tuple of a record struct, enum, `int`, or type parameter, which is not reported; and a value-only `Dictionary<int, (int, S)>`, which is not reported.
- **RH1002 surfaces:** `nullables.Distinct()`; `GroupBy` with a tuple key; `ToDictionary` with a nullable key; a `join` clause with a tuple key (thoenissen/Reihitsu#1296).

Existing tests that pin values this issue changes:

- RH1001: `VerifyGenericStructsWithOwnEqualityMembersOverStructWithoutThemAreNotReported` (`S?` and `(int, S)`), `VerifyCollectionExpressionPassingCustomComparerThroughWithIsReported`, `VerifyCollectionExpressionArgumentIsNotReportedWhereTargetTypedCreationIs`, `VerifyEveryUseOfTheCollectionTypeIsReported`, and `VerifyCreationsAndDeclarationsWithCustomComparerAreNotReported` (examples that gained lines);
- RH1002: no existing test covers nullable or tuple compared types.

None found for builder-type `with(…)`, the 8-tuple, the 1-tuple, alias plus collection expression, or the parents in the matrix outside the spec's examples.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `StructEqualityPerformanceAnalyzerBase` (key judgement) | must change |
| RH1001 analyzer | must change |
| RH1002 analyzer | must change only through the shared judgement |
| `EqualityComparerArgumentUtilities` | involved for `with(…)` arguments; its form judgement must stay |
| Code fix, Fix All, formatter, `Reihitsu.Core` | not involved |
| Rule pages RH1001 and RH1002 | must change (done) |

### Refuse option

Refusing means keeping the outer-type-only judgement and leaving collection expressions unreported. The maintainer rejected that in round 7b (thoenissen/Reihitsu#1247 Q2, thoenissen/Reihitsu#1248 Q2 and Q3). The class is not rare enough to refuse: tuple keys in `GroupBy` and `ToDictionary` are common, though less so with a struct that lacks equality members. The requested cost is a recursive key judgement, a collection-expression form in RH1001's walks, and binding `with(…)` arguments for both creation kinds.

A narrower option is to exempt `with(comparer)` only on the constructor-based types. That leaves `ImmutableHashSet<S> x = [with(comparer), a];` reported, which is a false positive and a visible difference from the spec. I do not recommend it.

Declaring a shape unsupported: not an option (no formatter phase or code fix).

### Output questions

**shape · RH1001 · Types used as dictionary keys or in hash sets must implement equality members, and RH1002 · Types used for equality comparison must implement equality members — anonymous types and records that hold such a struct**

The maintainer decided that a nullable value type and a value tuple lack equality members when a type inside them does (round 7b, answer 5A): they compare through `EqualityComparer<T>.Default` of the types inside them. Anonymous types, record structs, and record classes compare their members the same way, as the probe above shows. SHARED-EQUAL-001 keeps record structs and classes excluded. Anonymous types are the documented C# idiom for composite keys in `GroupBy` and `join`.

Is answer 5A a principle (look through every type whose equality the compiler or the framework defines member by member) or one case (nullable value types and value tuples only)?

Input:

```csharp
using System.Collections.Generic;
using System.Linq;

struct S
{
    public int Value;
}

record struct Key(int Id, S Inner);

class C
{
    void M(IEnumerable<S> items)
    {
        items.GroupBy(x => (x.Value, x));
        items.GroupBy(x => new { x.Value, x });
        items.GroupBy(x => new Key(x.Value, x));
        var joined = from a in items join b in items on new { a.Value, K = a } equals new { b.Value, K = b } select a;
    }

    HashSet<Key> _keys;
}
```

Before (`main`): nothing is reported.

After, A (recommended): one case; only the tuple changes, as drafted.

```csharp
items.{|RH1002:GroupBy|}(x => (x.Value, x));
items.GroupBy(x => new { x.Value, x });
items.GroupBy(x => new Key(x.Value, x));
var joined = from a in items join b in items on new { a.Value, K = a } equals new { b.Value, K = b } select a;

HashSet<Key> _keys;
```

After, B: a principle; anonymous types and records without equality members of their own are looked through as well.

```csharp
items.{|RH1002:GroupBy|}(x => (x.Value, x));
items.{|RH1002:GroupBy|}(x => new { x.Value, x });
items.{|RH1002:GroupBy|}(x => new Key(x.Value, x));
var joined = from a in items {|RH1002:join|} b in items on new { a.Value, K = a } equals new { b.Value, K = b } select a;

HashSet<{|RH1001:Key|}> _keys;
```

Why A: round 7b asked about `Nullable<S>` and tuples only. B overturns SHARED-EQUAL-001's exclusions of classes and record structs, which have their own Why. It also needs a rule for records that declare their own `Equals`, and it reports a record key whose fix is on the struct inside it. Under A, the inconsistency between `(x.Value, x)` and `new { x.Value, x }` becomes an `agent-filed` follow-up that carries this question (see *Follow-up candidates*).

### Internal choices

- The 8-element tuple (`TRest`) and the 1-tuple `ValueTuple<S>` are not spelled out in SHARED-EQUAL-003. "A value tuple … when one of its element types lacks them" covers both. I recommend adding the 8-tuple to the example, so that "element type" is read as the tuple's elements, not only its type arguments. Wording only.

### Issue goals

All goals stand. "Each input behaves as stated and has a regression test": the issue's `Dictionary<S?, int>` and `Dictionary<(int, S), int>` are covered by SHARED-EQUAL-003's `HashSet`/`Dictionary` lines.

### Architecture findings

See thoenissen/Reihitsu#1290: the collection-expression form joins the same four walks.

### Follow-up candidates

- If the maintainer answers A to the shape question: an `agent-filed` follow-up, "RH1001/RH1002 look through anonymous types and records that hold a struct without equality members", carrying the question in the form above.

## thoenissen/Reihitsu#1296

### Premise

Real. The existing characterization tests `VerifyEqualityBasedMethodsOutsideTheListAreNotReported` and `VerifyQueryExpressionClausesAreNotReported` pin today's non-reports, and the spec author's harness run of RH1002-001, -002, and -006 confirms them.

Reflection over .NET 11 (`refl.cs`): these are the public static methods of `Enumerable`, `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, and `FrozenDictionary` that take an `IEqualityComparer<T>` or return a hash-based set, dictionary, lookup, or builder:

- `Enumerable`: `AggregateBy`, `Contains`, `CountBy`, `Distinct`, `DistinctBy`, `Except`, `ExceptBy`, `FullJoin`, `GroupBy`, `GroupJoin`, `Intersect`, `IntersectBy`, `Join`, `LeftJoin`, `RightJoin`, `SequenceEqual`, `ToDictionary`, `ToHashSet`, `ToLookup`, `Union`, `UnionBy`;
- `ImmutableHashSet`: `Create`, `CreateBuilder`, `CreateRange`, `ToImmutableHashSet`;
- `ImmutableDictionary`: `Create`, `CreateBuilder`, `CreateRange`, `CreateRangeWithOverwrite`, `ToImmutableDictionary`;
- `FrozenSet`: `Create`, `ToFrozenSet`;
- `FrozenDictionary`: `Create`, `ToFrozenDictionary`.

That equals RH1002-001's list exactly, so the completeness sentence holds.

### Mechanism and candidates

Behavior change; no mechanism sentence. Dispatch: RH1002 registers only `InvocationExpression`, with a name pre-filter (`_relevantMethodNames`) and a containing-type check. The change adds names to the pre-filter and adds the query clauses. Defining syntax types: `GroupClauseSyntax`; `JoinClauseSyntax`, with an optional `JoinIntoClauseSyntax`; and `QueryContinuationSyntax`, after which a further `group` clause can follow. The compared type comes from `GetEqualityComparisonType` (the `keySelector`/`outerKeySelector` parameter, otherwise the first type argument). Every added method has `keySelector` or `outerKeySelector` when it has a selector, and every factory's first type argument is the key or element (reflection above).

### Breaking inputs

Failure classes: FC-016 (the name pre-filter and the containing-type check must both admit the new names), FC-027 (parents of the query clause), and FC-031.

Matrix *Parents of the handled node*, for `group` and `join` clauses:

- **Parent:** the query as a local initial value; as an argument; as a `return`; as a lambda body; nested inside another query's `from` source or `let`; after a continuation (`… into g from y in g group y by y`, which gives two `group` clauses, each reported).
- **Nesting:** one or two clauses in one query.
- **Form:** one line, and several lines with `group` or `join` starting a line. The location is the keyword only.

Other candidates:

- **Key type:** a struct; `S?` or a tuple (thoenissen/Reihitsu#1295); `int` with a struct element, which is not reported (spec `byNumber`).
- **Binding:** over an `IQueryable<S>`, which is not reported (spec); over a type with its own `GroupBy` or `Join`, which is not reported (RH1002-003 by analogy); over `ParallelQuery<S>`, which binds to `ParallelEnumerable` and is not reported; a `join` with an explicitly typed range variable (`join S b in objects`), which binds through `Cast<S>`.
- **Factories:**
  - each overload with and without a key comparer;
  - `ImmutableHashSet.Create(comparer, item)` passing a custom comparer, which is not reported;
  - `ImmutableDictionary.Create<int, S>()`, which is not reported;
  - the type-argument location `{|RH1002:CreateBuilder<S>|}`;
  - a factory called through a `using static` import, which has no member access and so uses the `IdentifierName` location path.
- **`AggregateBy`:** both overloads (seed and `seedSelector`).

Existing tests that pin values this issue changes:

- `VerifyEqualityBasedMethodsOutsideTheListAreNotReported`;
- `VerifyQueryExpressionClausesAreNotReported`;
- `VerifyEveryListedMethodIsReported` (RH1002-001's example gained 14 lines);
- `VerifyComparedTypeIsTheSelectedOrPairKey` (RH1002-002's example);
- `VerifyDiagnosticLocationOnNameTypeArgumentsAndNullConditionalCall` (RH1002-005).

None found for continuations, nested queries, `ParallelQuery`, or `using static` factories.

Test risk, a fact rather than a fix: the analyzer tests use `ReferenceAssemblies.Net.Net90`. `LeftJoin`, `RightJoin` (.NET 10), and `FullJoin` (.NET 11) are not in those reference assemblies. A source stub named `System.Linq.Enumerable` would also be what `IsRelevantContainingType` looks up for every other line of the same test, so check its effect by running it before relying on it. One test class already overrides the reference assemblies for a single test (`RH4102EventNameCasingAnalyzerTests`, around line 1113).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH1002 analyzer | must change (names, query clauses, location) |
| RH1001, base class, comparer helper | not involved |
| RH3007 (`Do not use query syntax`, on by default, no fix) | must stay; it already reports every query, so RH1002-006 adds a second diagnostic on code RH3007 reports. No conflict: both are content rules, and SHARED-DIAG-010 does not apply |
| Code fix, formatter, `Reihitsu.Core` | not involved |
| Rule page RH1002 | must change (done) |

### Refuse option

Refusing means keeping the old list and not reporting query clauses. The maintainer rejected that in round 7b and widened the list with answer 1A. The requested cost is list entries and one clause handler. The query-clause class is uncommon in code Reihitsu governs, because RH3007 already reports every query expression by default. RH1002-006 therefore mainly serves users who disabled RH3007. That is a severity remark, not a reason to refuse. Declaring a shape unsupported: not an option.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

All goals stand. Answer 1A widened the list beyond the issue's.

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond the builder candidate already in `00-lead.md`.

## thoenissen/Reihitsu#1297

### Premise

Real; the spec author's harness confirms it (`q3.cs`: neither `ToImmutableDictionary` call is reported today). Mechanism, below, follows from `EqualityComparerArgumentUtilities.HasExplicitEqualityComparerArgument`: it accepts any parameter whose unbound type is `IEqualityComparer<>`, whatever its type argument. The existing test `VerifyValueComparerCountsAsCustomComparerForKey` pins today's non-report.

The issue's title and expected reason ("the comparer's type argument is the value type") prescribe judging by the type argument. Answer 3A replaced that with judging by the parameter, so the issue's framing is superseded.

### Mechanism and candidates

Mechanism: every argument passed to a parameter of type `IEqualityComparer<T>`, for any `T`, counts as the operation's comparer.

Candidates, from reflection over every method RH1002 checks (`refl.cs`) and every constructor of the seven RH1001 types (`ctor.cs`):

- the `valueComparer` parameter exists only on `ImmutableDictionary.ToImmutableDictionary` (both the `KeyValuePair` and the selector overloads), `ImmutableDictionary.Create`, `ImmutableDictionary.CreateBuilder`, and `ImmutableDictionary.CreateRange`;
- `CreateRangeWithOverwrite`, `FrozenDictionary.Create`, and `ToFrozenDictionary` take a key comparer only;
- every other comparer parameter is named `comparer`, `keyComparer`, or `equalityComparer` and compares the type the operation compares;
- the RH1001 constructors take only `comparer` of `TKey` or `T`, and `ImmutableDictionary`, `ImmutableHashSet`, `FrozenDictionary`, and `FrozenSet` have no public constructor;
- the collection-expression builder of `ImmutableDictionary<TKey, TValue>` is `CreateRangeWithOverwrite`, which has no value comparer.

SHARED-EQUAL-004's list is therefore exact, and no RH1001 surface takes a value comparer.

### Breaking inputs

Failure classes: FC-003 and FC-016. Matrix:

| Axis | Members |
|---|---|
| Method | `ToImmutableDictionary` (`KeyValuePair` source); `ToImmutableDictionary` (selectors); `Create`; `CreateBuilder`; `CreateRange` |
| Value comparer | custom of the key type (`IEqualityComparer<S>` with `S` keys and values); custom of another type; `null` |
| Key comparer | custom, which is not reported; `null` or `Default`, which is reported; absent (the overload without one) |
| Argument style | positional; named (`valueComparer: comparer, keyComparer: null`, in swapped order) |

The spec's SHARED-EQUAL-004 example covers `ToImmutableDictionary` with both sources and `Create<S, S>`. None found for `CreateBuilder` and `CreateRange` with a value comparer, or for named and swapped arguments. Existing tests to update: `VerifyValueComparerCountsAsCustomComparerForKey`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `EqualityComparerArgumentUtilities` (shared by RH1001 and RH1002) | must change |
| RH1002 analyzer | must change through the helper |
| RH1001 analyzer | must stay: no creation it judges has a value comparer, so the issue's "(and RH1001 where it takes a comparer)" has nothing to act on |
| Code fix, formatter, `Reihitsu.Core`, rule pages | not involved (the RH1002 page's "for the compared keys" already says it) |

### Refuse option

Refusing means keeping the false negative. Cost: none, but it contradicts round 7b and answer 3A. The requested change is a parameter test in one helper. The class is rare: an explicit `null` or `Default` key comparer next to a custom value comparer. Declaring a shape unsupported: not an option.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

Change the expected reason from "the comparer's type argument is the value type" to "the comparer is passed to the value-comparer parameter" (answer 3A). No visible output differs from the decided behavior. Drop "(and RH1001 where it takes a comparer)": no RH1001 surface has a value comparer.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- Every reported case is reachable: the analyzers run on any compiled user code, and no case depends on a direct method call.
- FC-013 and FC-014 do not apply: both rules are performance rules with no code fix, and the formatter does not judge their concern. P11: not involved.
- Question 10 (entry-point predictions): not involved, because no `ReihitsuFormatter` entry point or code fix is touched.
- All fixtures quoted above are in the session scratchpad, outside the repository: `sk/`, `sk2/`, `skrefl/`.
