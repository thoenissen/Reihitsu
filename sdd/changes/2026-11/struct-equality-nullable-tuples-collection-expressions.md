# RH1001 and RH1002 look through nullable value types and tuples, and RH1001 judges collection expressions

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | SHARED-EQUAL-001, SHARED-EQUAL-003 (new), RH1001-001, RH1001-002, RH1001-003, RH1001-005, RH1002-001 |

## What

thoenissen/Reihitsu#1295:

- **Nullable value types and tuples.** A nullable value type `S?` lacks equality members when `S` does, and a value tuple lacks them when one of its element types does, at every level of nesting (SHARED-EQUAL-003). RH1001 reports a hash-based collection keyed by such a type, and RH1002 an operation that compares one. Before, only the outer type was judged, and `Nullable<T>` and the value tuples have equality members of their own.
- **A collection expression that creates a collection RH1001 checks** is reported like a target-typed `new()`, on its opening bracket `[` (RH1001-002, RH1001-005); in the initial value of a declaration of the same type, or as the operand of a cast to it, the declared or cast type stays the one reported.
- **A collection expression whose `with(…)` element passes a custom comparer** is exempt like a creation that passes one: it is not reported, and neither is the declared type it initializes (RH1001-003).

## Why

The maintainer decided these cases in question round 7b of thoenissen/Reihitsu#912 (thoenissen/Reihitsu#1247 Q2, thoenissen/Reihitsu#1248 Q2 and Q3) and reads them as new diagnostics, a specialized extension of both rules. `Nullable<T>` and the value tuples compare and hash through the equality members of the types inside them, so `S?` and `(int, S)` cost as much as `S`. A collection expression is the same creation as `new()` in another syntax, and its `with(…)` element passes its arguments to the constructor or factory that creates the collection.

## Visible output changes

All inputs below use these declarations:

```csharp
using System.Collections.Generic;
using System.Linq;

struct S
{
    public int Value;
}
```

### RH1001 · Types used as dictionary keys or in hash sets must implement equality members — a nullable or tuple key

Input:

```csharp
class C
{
    HashSet<S?> a;
    Dictionary<(int, S), int> b;
    HashSet<(int, S)?> c;
    HashSet<(int, (string, S))> d;
    HashSet<(int, string)> e;
}
```

Before (`main`): not reported.

After:

```csharp
class C
{
    HashSet<{|RH1001:S?|}> a;
    Dictionary<{|RH1001:(int, S)|}, int> b;
    HashSet<{|RH1001:(int, S)?|}> c;
    HashSet<{|RH1001:(int, (string, S))|}> d;
    HashSet<(int, string)> e;
}
```

### RH1002 · Types used for equality comparison must implement equality members — a nullable or tuple compared type

Input:

```csharp
void M(IEnumerable<S?> nullables, IEnumerable<S> items)
{
    nullables.Distinct();
    items.GroupBy(x => (x.Value, x));
    items.GroupBy(x => (x.Value, x.Value));
}
```

Before (`main`): not reported.

After:

```csharp
nullables.{|RH1002:Distinct|}();
items.{|RH1002:GroupBy|}(x => (x.Value, x));
items.GroupBy(x => (x.Value, x.Value));
```

### RH1001 · Types used as dictionary keys or in hash sets must implement equality members — a collection expression that creates the collection

Input:

```csharp
class C
{
    void Take(HashSet<S> set)
    {
    }

    HashSet<S> Create(S item) => [item];

    void M(S item)
    {
        Take([item]);
        HashSet<S> set = [item];
        set = [item];
    }
}
```

Before (`main`):

```csharp
class C
{
    void Take(HashSet<{|RH1001:S|}> set)
    {
    }

    HashSet<{|RH1001:S|}> Create(S item) => [item];

    void M(S item)
    {
        Take([item]);
        HashSet<{|RH1001:S|}> set = [item];
        set = [item];
    }
}
```

After:

```csharp
class C
{
    void Take(HashSet<{|RH1001:S|}> set)
    {
    }

    HashSet<{|RH1001:S|}> Create(S item) => {|RH1001:[|}item];

    void M(S item)
    {
        Take({|RH1001:[|}item]);
        HashSet<{|RH1001:S|}> set = [item];
        set = {|RH1001:[|}item];
    }
}
```

### RH1001 · Types used as dictionary keys or in hash sets must implement equality members — a collection expression with `with(comparer)`

Input:

```csharp
class C
{
    IEqualityComparer<S> _comparer;
    S _item;

    void Take(HashSet<S> set)
    {
    }

    void M()
    {
        HashSet<S> set = [with(_comparer), _item];
        HashSet<S> other = [with(EqualityComparer<S>.Default), _item];
        Take([with(_comparer), _item]);
    }
}
```

Before (`main`):

```csharp
HashSet<{|RH1001:S|}> set = [with(_comparer), _item];
HashSet<{|RH1001:S|}> other = [with(EqualityComparer<S>.Default), _item];
Take([with(_comparer), _item]);
```

After:

```csharp
HashSet<S> set = [with(_comparer), _item];
HashSet<{|RH1001:S|}> other = [with(EqualityComparer<S>.Default), _item];
Take([with(_comparer), _item]);
```

The parameter type of `Take` is reported before and after.

### Rule pages

`documentation/rules/RH1001.md` adds that a nullable struct or a tuple key is checked through the struct inside it, that a collection expression is reported like `new()`, and that `with(comparer)` in a collection expression is exempt. `documentation/rules/RH1002.md` adds that a nullable struct or a tuple is checked through the struct inside it.

## Decisions

### Look through nullable value types and tuples (round 7b, 5A)

Decided in round 7b (thoenissen/Reihitsu#1247 Q2): RH1001 and RH1002 look through `Nullable<S>` and tuples. The answer 5A of this run's first batch extends it to every level of nesting, so `(int, S)?` and `(int, (string, S))` are judged like `(int, S)`. The rule is stated once, in SHARED-EQUAL-003, and both rules use it through RH1001-001 and RH1002-001. Other generic structs that have equality members of their own stay judged by those members, as SHARED-EQUAL-001 states; only nullable value types and value tuples were decided.

### A collection expression is a creation (round 7b)

Decided in round 7b (thoenissen/Reihitsu#1248 Q2 and Q3): `with(comparer)` counts as a comparer, and `[_item]` converted to `HashSet<S>` counts as a creation without a comparer. RH1001-002 reports it wherever it reports a target-typed `new()`, and RH1001-003 exempts it wherever it exempts a creation with a comparer; the arguments of its `with(…)` element are the creation's arguments, judged by SHARED-EQUAL-002.

### A collection expression is reported on its opening bracket (2A)

The answer 2A of this run's first batch: the opening bracket `[` is the token that starts the creation, as `new` is for a target-typed creation, and a collection expression can span many lines and hold other diagnostics.

## Alternatives considered

- **Judge only the outer type** — rejected by the maintainer in round 7b: `S?` and `(int, S)` hash `S` at its full cost.
- **Look through one level only** — rejected by the answer 5A: each level passes the comparison on in the same way.
- **Report the whole collection expression** — rejected by the answer 2A: the span can cover many lines and other diagnostics.
- **Leave collection expressions unreported because the parameter type is reported** — rejected by the maintainer in round 7b: a target-typed `new()` is reported in the same place.
