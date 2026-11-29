# RH1001 and RH1002 judge a comparer argument through parentheses, `!`, `throw`, its parameter, and type-parameter defaults

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | SHARED-EQUAL-002, SHARED-EQUAL-004 (new), SHARED-EQUAL-005 (new), RH1001-003 |

## What

The judgement of a comparer argument that RH1001 and RH1002 share (SHARED-EQUAL-002), and RH1001's judgement of the initial value of a declaration (RH1001-003), change in four ways:

- **Parentheses, `!`, and `throw` (thoenissen/Reihitsu#1290).** Both judgements follow SHARED-DIAG-005 at every level of the forms they name: an expression in parentheses or behind the null-forgiving operator `!` is judged as the expression inside, and a `throw` branch of a conditional expression or a `throw` arm of a `switch` expression produces no value, so the other branches or arms alone decide. Before, a `throw` branch or arm made a comparer argument custom and left a declared type reported, and parentheses or `!` around the whole argument made some forms of a non-custom comparer custom.
- **Only a comparer of the compared type counts (thoenissen/Reihitsu#1297).** A comparer counts only when it is passed to the parameter through which the operation compares the type it compares; the value comparer of a dictionary never exempts the operation, whatever its type argument (SHARED-EQUAL-004). Before, any argument passed to any `IEqualityComparer<T>` parameter counted.
- **`default` of a type parameter (thoenissen/Reihitsu#1290, comment).** `default(T)` passed as a comparer is `null`, so not custom, exactly when the compiler knows `T` to be a reference type: constrained with `class` or `class?`, or with a class type, directly or through another type parameter constrained with a class type. Every other type parameter can be a struct comparer, so `default` of it counts as custom (SHARED-EQUAL-005) — also a type parameter constrained only with another type parameter that has the `class` constraint, which an interface satisfies. Before, `default` of every type parameter that is not constrained to a value type counted as `null`.

## Why

The maintainer decided these cases in question rounds 7a and 7b of thoenissen/Reihitsu#912 (thoenissen/Reihitsu#1247 Q3–Q6, thoenissen/Reihitsu#1248 Q1) and reads the first as an extension of the rules, principle P16, which SHARED-DIAG-005 states for every rule. SHARED-EQUAL-002 and RH1001-003 left these forms unspecified, and the analyzers judged them against P16: an argument that can only produce `null` or throw is no comparer, parentheses change no value, a value comparer never touches the keys, and `default` of a type parameter that can be a struct comparer is a real comparer.

## Visible output changes

All inputs below use these declarations:

```csharp
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

struct S
{
}

class SComparer : IEqualityComparer<S>
{
    public bool Equals(S x, S y) => true;

    public int GetHashCode(S obj) => 0;
}

class Holder
{
    public IEqualityComparer<S> Comparer { get; set; }
}
```

### RH1002 · Types used for equality comparison must implement equality members — a comparer argument that can only be `null` or throw

Input:

```csharp
void M(IEnumerable<S> items, bool flag, int mode)
{
    items.Distinct(flag ? null : throw new InvalidOperationException());
    items.Distinct(mode switch { 0 => null, _ => throw new InvalidOperationException() });
}
```

Before (`main`): not reported.

After:

```csharp
items.{|RH1002:Distinct|}(flag ? null : throw new InvalidOperationException());
items.{|RH1002:Distinct|}(mode switch { 0 => null, _ => throw new InvalidOperationException() });
```

Unchanged: `items.Distinct(flag ? comparer : throw new InvalidOperationException());` with a comparer variable is not reported.

### RH1002 · Types used for equality comparison must implement equality members — a non-custom comparer argument in parentheses

The class that changes is every argument whose outermost syntax is parentheses, or `!` around parentheses, holding a form of SHARED-EQUAL-002's first list that is neither a `null` constant nor always produces `EqualityComparer<T>.Default`: a conditional expression or a `switch` expression over `null` and `EqualityComparer<T>.Default`, a null-conditional access whose receiver is `null`, and an `as` conversion of `null`. The input lists each member.

Input:

```csharp
void M(IEnumerable<S> items, bool flag, int mode)
{
    items.Distinct((flag ? null : EqualityComparer<S>.Default));
    items.Distinct((mode switch { 0 => null, _ => EqualityComparer<S>.Default }));
    items.Distinct((((Holder)null)?.Comparer));
    items.Distinct((null as IEqualityComparer<S>));
    items.Distinct((flag ? null : EqualityComparer<S>.Default)!);
    items.Distinct((mode switch { 0 => null, _ => EqualityComparer<S>.Default })!);
    items.Distinct((((Holder)null)?.Comparer)!);
    items.Distinct((null as IEqualityComparer<S>)!);
}
```

Before (`main`): not reported.

After:

```csharp
items.{|RH1002:Distinct|}((flag ? null : EqualityComparer<S>.Default));
items.{|RH1002:Distinct|}((mode switch { 0 => null, _ => EqualityComparer<S>.Default }));
items.{|RH1002:Distinct|}((((Holder)null)?.Comparer));
items.{|RH1002:Distinct|}((null as IEqualityComparer<S>));
items.{|RH1002:Distinct|}((flag ? null : EqualityComparer<S>.Default)!);
items.{|RH1002:Distinct|}((mode switch { 0 => null, _ => EqualityComparer<S>.Default })!);
items.{|RH1002:Distinct|}((((Holder)null)?.Comparer)!);
items.{|RH1002:Distinct|}((null as IEqualityComparer<S>)!);
```

Unchanged: the same arguments without the parentheses are reported, and so is `flag ? null : EqualityComparer<S>.Default!`. A parenthesized `null` constant, such as `((IEqualityComparer<S>)null)!`, and a parenthesized `??` expression that always produces `EqualityComparer<T>.Default`, such as `((IEqualityComparer<S>)null ?? EqualityComparer<S>.Default)`, are reported before and after.

### RH1001 · Types used as dictionary keys or in hash sets must implement equality members — a creation whose comparer argument can only be `null` or throw

Input:

```csharp
class C
{
    bool _flag;

    void M()
    {
        Dictionary<S, int> map = new(comparer: _flag ? null : throw new InvalidOperationException());
        Dictionary<S, int> other = new((null as IEqualityComparer<S>));
    }
}
```

Before (`main`): not reported.

After:

```csharp
Dictionary<{|RH1001:S|}, int> map = new(comparer: _flag ? null : throw new InvalidOperationException());
Dictionary<{|RH1001:S|}, int> other = new((null as IEqualityComparer<S>));
```

### RH1001 · Types used as dictionary keys or in hash sets must implement equality members — an initial value that creates with a custom comparer or throws

Input:

```csharp
class C
{
    IEqualityComparer<S> _comparer;
    bool _flag;
    int _mode;

    void M()
    {
        Dictionary<S, int> a = _flag ? new(_comparer) : throw new InvalidOperationException();
        Dictionary<S, int> b = _mode switch
        {
            0 => new(_comparer),
            _ => throw new InvalidOperationException(),
        };
    }
}
```

Before (`main`):

```csharp
Dictionary<{|RH1001:S|}, int> a = _flag ? new(_comparer) : throw new InvalidOperationException();
Dictionary<{|RH1001:S|}, int> b = _mode switch
{
    0 => new(_comparer),
    _ => throw new InvalidOperationException(),
};
```

After: not reported.

Unchanged: `Dictionary<{|RH1001:S|}, int> u = _flag ? new() : throw new InvalidOperationException();`, whose other branch passes no comparer, stays reported.

### RH1002 · Types used for equality comparison must implement equality members — a value comparer

Input:

```csharp
void M(IEnumerable<S> items, IEqualityComparer<S> comparer, IEqualityComparer<int> numbers)
{
    items.ToImmutableDictionary(x => x, x => 0, null, numbers);
    items.ToImmutableDictionary(x => x, x => x, null, comparer);
    ImmutableDictionary.Create<S, S>(null, comparer);
    items.ToImmutableDictionary(x => x, x => x, comparer, null);
}
```

Before (`main`): not reported.

After:

```csharp
items.{|RH1002:ToImmutableDictionary|}(x => x, x => 0, null, numbers);
items.{|RH1002:ToImmutableDictionary|}(x => x, x => x, null, comparer);
ImmutableDictionary.{|RH1002:Create<S, S>|}(null, comparer);
items.ToImmutableDictionary(x => x, x => x, comparer, null);
```

`ImmutableDictionary.Create` is reported at all only through [RH1002 reports more methods and the query clauses](rh1002-more-methods-and-query-clauses.md).

### RH1002 and RH1001 — `default` of a type parameter passed as a comparer

Input:

```csharp
class C
{
    void M<TC, TN, TV, TR, TQ, TK, TU, TW>(IEnumerable<S> items)
        where TC : IEqualityComparer<S>
        where TN : notnull, IEqualityComparer<S>
        where TV : struct, IEqualityComparer<S>
        where TR : class, IEqualityComparer<S>
        where TQ : class?, IEqualityComparer<S>
        where TK : SComparer
        where TU : TR
        where TW : TK
    {
        items.Distinct(default(TC));
        items.Distinct(default(TN));
        items.Distinct(default(TV));
        items.Distinct(default(TR));
        items.Distinct(default(TQ));
        items.Distinct(default(TK));
        items.Distinct(default(TU));
        items.Distinct(default(TW));
        Dictionary<S, int> map = new(default(TC));
    }
}
```

Before (`main`):

```csharp
items.{|RH1002:Distinct|}(default(TC));
items.{|RH1002:Distinct|}(default(TN));
items.Distinct(default(TV));
items.{|RH1002:Distinct|}(default(TR));
items.{|RH1002:Distinct|}(default(TQ));
items.{|RH1002:Distinct|}(default(TK));
items.{|RH1002:Distinct|}(default(TU));
items.{|RH1002:Distinct|}(default(TW));
Dictionary<{|RH1001:S|}, int> map = new(default(TC));
```

After:

```csharp
items.Distinct(default(TC));
items.Distinct(default(TN));
items.Distinct(default(TV));
items.{|RH1002:Distinct|}(default(TR));
items.{|RH1002:Distinct|}(default(TQ));
items.{|RH1002:Distinct|}(default(TK));
items.Distinct(default(TU));
items.{|RH1002:Distinct|}(default(TW));
Dictionary<S, int> map = new(default(TC));
```

### Rule pages

None. The rule pages already say that `null` and `EqualityComparer<T>.Default` are not a custom comparer; the forms this change decides are corner cases the specs record.

## Decisions

### Parentheses, `!`, and a `throw` branch do not change a comparer or an initial value (P16)

Decided by principle P16 in question round 7a of thoenissen/Reihitsu#912 (thoenissen/Reihitsu#1247 Q4 and Q5, thoenissen/Reihitsu#1248 Q1), which SHARED-DIAG-005 states for every rule that judges a value; the maintainer reads it as an extension of the rules. SHARED-EQUAL-002 and RH1001-003 reference SHARED-DIAG-005 instead of naming parentheses and `!` themselves, and drop the coverage sentences that left these forms out. A `switch` expression whose arms are all `throw` expressions, and a `??` expression whose right operand is a `throw` expression, stay unspecified: SHARED-DIAG-005 names only branches and arms, and no form of them was asked.

### A comparer counts only when passed to the key comparer (round 7b, 3A)

Decided in round 7b (thoenissen/Reihitsu#1247 Q3) for a value comparer of another type, and by the answer 3A of this run's first batch for a value comparer whose type argument is the key type: the parameter decides what a comparer compares, not its type argument. SHARED-EQUAL-004 states it and names the value-comparer parameters of the methods the rules check.

### `default(T)` is a null comparer when the compiler knows `T` to be a reference type (round 7b, 4A; batch 3, A)

Decided in round 7b (thoenissen/Reihitsu#1247 Q6): a null comparer only when `T` is a reference type, otherwise a real comparer, so neither the struct-constrained nor the unconstrained case is reported. The answer 4A of this run's first batch settles which constraints make `T` a reference type: `class`, `class?`, and a class-type constraint all count. The answer A of this run's third batch settles a type parameter constrained with another type parameter: it counts as a reference type only when the compiler knows it to be one. A chain that reaches a class-type constraint (`TW : TK`, `TK : SComparer`) does, and stays reported. A type parameter constrained only with another type parameter that has the `class` constraint (`TU : TR`, `TR : class, IEqualityComparer<S>`) does not: an interface satisfies `class`, so `TR` can be `IEqualityComparer<S>` and `TU` a struct that implements it, and `default(TU)` is then a real comparer. It is reported before and not after this change, like an unconstrained type parameter. A type parameter constrained with `System.Enum` stays unspecified: it can be an enum, which implements no interface, so only another type parameter with the same constraints satisfies that constraint together with `IEqualityComparer<T>`, and a method declared with them can never run.

## Alternatives considered

- **Keep a `throw` branch as an unknown value** — rejected by the maintainer (P16): a `throw` produces no comparer and no collection.
- **Judge a comparer by its type argument** — rejected by the answer 3A: a value comparer whose type argument is the key type still never compares the keys.
- **Count a type parameter constrained with another type parameter that has the `class` constraint as a reference type** — rejected by the answer A of the third batch: the compiler does not know it to be one, and a struct comparer can satisfy it.
- **Count only the `class` keyword as a reference-type constraint** — rejected by the answer 4A: `class?` and a class-type constraint make `default(T)` just as surely `null`.
