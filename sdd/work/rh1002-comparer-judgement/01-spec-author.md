Role: spec author
Commit: 44d062d7d5540a877b0f223bd5ba1512c74e9ff9
Verdict: #1290: shape question (none of its own; waits for the run's batch); #1295: shape question; #1296: shape question; #1297: shape question

No intended fix, suspected cause, or hoped-for verdict was carried in the prompt. The issues and the decision comments on thoenissen/Reihitsu#1247, #1248, and #1249 are agent text summarizing round 7a/7b of thoenissen/Reihitsu#912; they are read as the maintainer's decisions as the issue bodies record them, and the lead's maintainer answer 1 (one run, behavior-change lane) applies.

Three questions decide the shape of the full draft. Each is an output question within the run's issues, so only they are written here; no spec, change doc, or rule page is written yet. Today's outputs were taken by running the RH1001 and RH1002 analyzers built from the commit above over each input (a scratch Roslyn harness outside the repository, since `scripts/apply-fix.sh` refuses rules without a code-fix provider); every input compiles under `scripts/compile-fixture.sh` (`COMPILE-FIXTURE: 3 fixture(s) — 3 compiled, 0 with errors`).

## thoenissen/Reihitsu#1290

### Output questions

_None of its own._ The draft for this issue does not depend on the three questions below; it waits only so the full draft is written once.

## thoenissen/Reihitsu#1295

### Output questions

**2 · RH1001 · Types used as dictionary keys or in hash sets must implement equality members — where a collection expression is reported**

The maintainer decided that a collection expression converted to `HashSet<S>` counts as a creation without a comparer and is reported like `Take(new())`; where its diagnostic goes is not decided. A target-typed `new()` is reported on its `new` keyword.

Input:
```csharp
using System.Collections.Generic;

struct S
{
}

class C
{
    S _item;

    void Take(HashSet<S> set)
    {
    }

    void M()
    {
        Take([_item]);
        Take(new());
    }
}
```

Before (`main`): `Take([_item])` is not reported; `Take(new())` is reported on `new`, and the parameter type on its `S`.

After, A (recommended):
```csharp
void Take(HashSet<{|RH1001:S|}> set) { }

void M()
{
    Take({|RH1001:[|}_item]);
    Take({|RH1001:new|}());
}
```

After, B:
```csharp
void Take(HashSet<{|RH1001:S|}> set) { }

void M()
{
    Take({|RH1001:[_item]|});
    Take({|RH1001:new|}());
}
```

Both options keep the two neighbouring shapes unchanged: a collection expression that is the initial value of a declaration of the same type is covered by the declared type (`HashSet<{|RH1001:S|}> x = [_item];`, nothing on the `[`), and one whose `with(…)` passes a custom comparer is not reported (`Take([with(_comparer), _item]);`).

Why A: the opening bracket is the token that starts the creation, as `new` is for a target-typed creation, and a collection expression can span many lines and hold other diagnostics.

## thoenissen/Reihitsu#1296

### Output questions

**1 · RH1002 · Types used for equality comparison must implement equality members — the factory and join methods the issue does not name**

The maintainer decided to add `CountBy`, `AggregateBy`, `LeftJoin`, `RightJoin`, `ImmutableHashSet.Create`/`CreateRange`, and `ImmutableDictionary.CreateRange`. The same static classes declare further methods that hash a key the same way and take an optional comparer for it: `Enumerable.FullJoin` (new in .NET 11), `ImmutableHashSet.CreateBuilder`, `ImmutableDictionary.Create`, `ImmutableDictionary.CreateBuilder`, `ImmutableDictionary.CreateRangeWithOverwrite`, `FrozenSet.Create`, and `FrozenDictionary.Create`. (Listed from the public static methods of `Enumerable`, `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, and `FrozenDictionary` in the .NET 11 framework that take an `IEqualityComparer<T>` or build one of those hash-based collections; this is the complete list of them.)

Input:
```csharp
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;

struct S
{
}

class C
{
    void M(IEnumerable<S> items, IEnumerable<KeyValuePair<S, int>> pairs, S item)
    {
        var a = ImmutableHashSet.CreateRange(items);
        var b = ImmutableDictionary.CreateRange(pairs);
        var c = ImmutableDictionary.Create<S, int>();
        var d = ImmutableHashSet.CreateBuilder<S>();
        var e = ImmutableDictionary.CreateBuilder<S, int>();
        var f = FrozenSet.Create(item);
    }
}
```

Before (`main`): nothing is reported.

After, A (recommended) — the issue's list plus every method named above; the list is complete for .NET 11:
```csharp
var a = ImmutableHashSet.{|RH1002:CreateRange|}(items);
var b = ImmutableDictionary.{|RH1002:CreateRange|}(pairs);
var c = ImmutableDictionary.{|RH1002:Create<S, int>|}();
var d = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}();
var e = ImmutableDictionary.{|RH1002:CreateBuilder<S, int>|}();
var f = FrozenSet.{|RH1002:Create|}(item);
```
(and likewise `items.FullJoin(…)`, `ImmutableDictionary.CreateRangeWithOverwrite(…)`, `FrozenDictionary.Create(…)`)

After, B — only the issue's list; the list is complete:
```csharp
var a = ImmutableHashSet.{|RH1002:CreateRange|}(items);
var b = ImmutableDictionary.{|RH1002:CreateRange|}(pairs);
var c = ImmutableDictionary.Create<S, int>();
var d = ImmutableHashSet.CreateBuilder<S>();
var e = ImmutableDictionary.CreateBuilder<S, int>();
var f = FrozenSet.Create(item);
```

Why A: each of these methods builds the same hash-based collection as the ones the issue names, with the key hashed by its default equality unless a comparer is passed, so leaving them out leaves the same cost unreported.

## thoenissen/Reihitsu#1297

### Output questions

**3 · RH1002 · Types used for equality comparison must implement equality members — a value comparer of the same type as the key**

The maintainer decided that the value comparer of `ToImmutableDictionary(x => x, x => 0, null, valueComparer)` (an `IEqualityComparer<int>`) does not exempt the call. When the values have the key's type, the value comparer has the key's type argument too.

Input:
```csharp
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

struct S
{
}

class C
{
    void M(IEnumerable<S> items, IEqualityComparer<S> comparer)
    {
        items.ToImmutableDictionary(x => x, x => x, null, comparer);
        items.ToImmutableDictionary(x => x, x => x, comparer, null);
    }
}
```

Before (`main`): neither call is reported.

After, A (recommended) — a comparer counts only when it is passed to the parameter that compares the keys:
```csharp
items.{|RH1002:ToImmutableDictionary|}(x => x, x => x, null, comparer);
items.ToImmutableDictionary(x => x, x => x, comparer, null);
```

After, B — a comparer counts whenever its type argument is the key type:
```csharp
items.ToImmutableDictionary(x => x, x => x, null, comparer);
items.ToImmutableDictionary(x => x, x => x, comparer, null);
```

Why A: the keys are hashed through `EqualityComparer<S>.Default` in the first call, exactly as in the decided `int`-valued case; the value comparer never touches them.

## Whole run

### Changed requirements

_None yet._ The full draft follows the answers.

### Examples for the tests

_None yet._

### Examples checked

- Question 1 input (`q1.cs`), question 2 input (`q2.cs`), question 3 input (`q3.cs`): `scripts/compile-fixture.sh <dir>` — all three compile. Today's diagnostics from the scratch harness: `q1.cs` none; `q2.cs` RH1001 on the parameter's `S` and on `new` of `Take(new())`, nothing on `[_item]`; `q3.cs` none.

### Internal choices

- The full draft will state `default(T)` of a type parameter as a null comparer exactly when the type parameter is known to be a reference type (a `class` or `class?` constraint, or a class-type constraint), from the maintainer's criterion "a null comparer only when `T` is a reference type"; the change doc will list the class-type-constraint case as a visible output change so the lead can confirm it. Alternative: the `class` keyword only.
- The full draft will look through `Nullable<T>` and tuple types recursively (`(int, S)?`, `(int, (int, S))`), since each level compares through `EqualityComparer<T>.Default` of the level below; the change doc will list it as a visible output change. Alternative: one level only.
- The analyzer tests compile against the .NET 9 reference assemblies, which lack `LeftJoin`, `RightJoin` (.NET 10), and `FullJoin` (.NET 11); the spec examples will use them as the framework declares them, and the test implementer has to supply them. Recorded here so it is not mistaken for an example that does not compile.

### Follow-up candidates

_None._
