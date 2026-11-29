# RH1002 reports more methods and the query clauses

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH1002-001, RH1002-002, RH1002-005, RH1002-006 (new) |

## What

thoenissen/Reihitsu#1296:

- **More methods.** RH1002 also reports `CountBy`, `AggregateBy`, `LeftJoin`, `RightJoin`, and `FullJoin` of `Enumerable`, the factories `Create`, `CreateRange`, and `CreateBuilder` of `ImmutableHashSet`, `Create`, `CreateRange`, `CreateBuilder`, and `CreateRangeWithOverwrite` of `ImmutableDictionary`, and `Create` of `FrozenSet` and `FrozenDictionary` (RH1002-001). With the methods RH1002 already checks, the list holds every public static method of `Enumerable`, `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, and `FrozenDictionary` in .NET 11 that takes an `IEqualityComparer<T>` or creates a hash-based set or dictionary or a builder of one. A dictionary factory compares its first type argument, the key (RH1002-002).
- **Query clauses.** A `group … by` clause, a `join … on … equals …` clause, and a `join … into` clause that the compiler binds to `Enumerable.GroupBy`, `Enumerable.Join`, or `Enumerable.GroupJoin` are reported when their key lacks equality members (RH1002-006), on the `group` or `join` keyword (RH1002-005).

## Why

The maintainer decided both in question round 7b of thoenissen/Reihitsu#912 (thoenissen/Reihitsu#1249 Q1 and Q2). Each added method hashes its key through `EqualityComparer<T>.Default` unless a comparer is passed, exactly as the methods RH1002 already checks, and each query clause is compiled into a call RH1002 already reports when it is written as a call.

## Visible output changes

All inputs below use these declarations:

```csharp
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

struct S
{
}
```

### RH1002 · Types used for equality comparison must implement equality members — the added methods

Input:

```csharp
void M(IEnumerable<S> items, IEnumerable<KeyValuePair<S, int>> pairs, S item, KeyValuePair<S, int> pair)
{
    items.CountBy(x => x);
    items.AggregateBy(x => x, 0, (count, x) => count + 1);
    items.LeftJoin(items, x => x, x => x, (a, b) => a);
    items.RightJoin(items, x => x, x => x, (a, b) => b);
    items.FullJoin(items, x => x, x => x, (a, b) => 0);
    ImmutableHashSet.Create(item);
    ImmutableHashSet.CreateRange(items);
    ImmutableHashSet.CreateBuilder<S>();
    ImmutableDictionary.Create<S, int>();
    ImmutableDictionary.CreateRange(pairs);
    ImmutableDictionary.CreateBuilder<S, int>();
    ImmutableDictionary.CreateRangeWithOverwrite(pair);
    FrozenSet.Create(item);
    FrozenDictionary.Create(pair);
}
```

Before (`main`): not reported.

After:

```csharp
items.{|RH1002:CountBy|}(x => x);
items.{|RH1002:AggregateBy|}(x => x, 0, (count, x) => count + 1);
items.{|RH1002:LeftJoin|}(items, x => x, x => x, (a, b) => a);
items.{|RH1002:RightJoin|}(items, x => x, x => x, (a, b) => b);
items.{|RH1002:FullJoin|}(items, x => x, x => x, (a, b) => 0);
ImmutableHashSet.{|RH1002:Create|}(item);
ImmutableHashSet.{|RH1002:CreateRange|}(items);
ImmutableHashSet.{|RH1002:CreateBuilder<S>|}();
ImmutableDictionary.{|RH1002:Create<S, int>|}();
ImmutableDictionary.{|RH1002:CreateRange|}(pairs);
ImmutableDictionary.{|RH1002:CreateBuilder<S, int>|}();
ImmutableDictionary.{|RH1002:CreateRangeWithOverwrite|}(pair);
FrozenSet.{|RH1002:Create|}(item);
FrozenDictionary.{|RH1002:Create|}(pair);
```

Unchanged: a call that passes a custom comparer for the key, such as `ImmutableHashSet.Create(comparer, item)`, and a dictionary factory whose key is not such a struct, such as `ImmutableDictionary.Create<int, S>()`, are not reported.

### RH1002 · Types used for equality comparison must implement equality members — query clauses

Input:

```csharp
void M(IEnumerable<S> items, IEnumerable<int> numbers, IQueryable<S> query)
{
    var groups = from x in items group x by x;
    var joined = from a in items join b in items on a equals b select a;
    var grouped = from a in items join b in items on a equals b into g select g;
    var byNumber = from n in numbers group n by n;
    var queried = from x in query group x by x;
}
```

Before (`main`): not reported.

After:

```csharp
var groups = from x in items {|RH1002:group|} x by x;
var joined = from a in items {|RH1002:join|} b in items on a equals b select a;
var grouped = from a in items {|RH1002:join|} b in items on a equals b into g select g;
var byNumber = from n in numbers group n by n;
var queried = from x in query group x by x;
```

### Rule pages

`documentation/rules/RH1002.md` lists the added methods and factories and the `group … by` and `join` clauses, and says that a query clause cannot take a comparer.

## Decisions

### The method list is complete for .NET 11 (round 7b, 1A)

Decided in round 7b (thoenissen/Reihitsu#1249 Q1) for `CountBy`, `AggregateBy`, `LeftJoin`, `RightJoin`, `ImmutableHashSet.Create` and `CreateRange`, and `ImmutableDictionary.CreateRange`. The answer 1A of this run's first batch adds `FullJoin`, `ImmutableHashSet.CreateBuilder`, `ImmutableDictionary.Create`, `CreateBuilder`, and `CreateRangeWithOverwrite`, `FrozenSet.Create`, and `FrozenDictionary.Create`, so the list holds every such method of the five types in .NET 11. A method added by a later .NET version is a change of its own.

### Query clauses are reported at the clause keyword (round 7b, P21)

Decided in round 7b (thoenissen/Reihitsu#1249 Q2): the `group` and `join` clauses are reported at their keyword, which starts the clause and names the operation; a clause has no method name for RH1002-005's other locations. A clause that binds to another type, such as `Queryable`, is not reported, as RH1002-003 states for calls.

## Alternatives considered

- **Only the methods the issue names** — rejected by the answer 1A: the other factories and `FullJoin` hash the key the same way.
- **Report the whole query expression, or the `by` or `equals` key** — rejected by the maintainer in round 7b: the clause keyword is where the operation is named.
