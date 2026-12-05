# Shared — Struct equality members

| | |
|---|---|
| ID prefix | SHARED-EQUAL |
| Status | Active |
| Code owners | `StructEqualityPerformanceAnalyzerBase`, `EqualityComparerArgumentUtilities` |
| Uses | SHARED-DIAG-005 |

This spec covers the rules that report a struct that is compared for equality, or hashed, through its default equality behavior. It defines when a type has its own equality members and when an `IEqualityComparer<T>` argument replaces them. Each rule that uses this spec states which operations it checks, which type of the operation it checks, and where its diagnostic is located.

## Non-goals

- Which operations a rule checks and which of their types is compared — each rule's spec.
- Whether the equality members a struct declares are correct or fast. Only their presence is checked.
- A code fix: no rule of this kind offers one, because the equality of a struct depends on what its fields mean.

## Requirements

### SHARED-EQUAL-001 — A struct without its own equality members

A rule MUST treat a type as lacking equality members exactly when it is a struct, including a generic struct constructed with type arguments, that neither implements `IEquatable<T>` of itself, directly or through another interface, nor declares overrides of both `Equals(object)` and `GetHashCode()`, or when it is a nullable value type or a value tuple that SHARED-EQUAL-003 treats as lacking them. A type that is not a struct — a class, an interface, an enum, or a type parameter — MUST NOT be treated as lacking equality members, and neither MUST a record struct, whose compiler-generated members implement `IEquatable<T>`.

This requirement covers a struct that implements `IEquatable<T>` of itself only when the struct also overrides `GetHashCode()`. For a generic struct that has its own equality members, other than a nullable value type, a value tuple, and a record struct, which SHARED-EQUAL-006 decides, it covers only one none of whose type arguments is a struct that lacks equality members.

Why: A struct that declares no equality members falls back to `ValueType.Equals` and `ValueType.GetHashCode`, which box the value and may inspect its fields through reflection on every call. Equality-based operations call them many times, so the cost adds up. Overriding only `Equals(object)` still leaves the slow `GetHashCode`, so both overrides are needed. An enum, a class, and a type parameter do not use `ValueType`'s members this way, or their equality is not known at the place of use.

Example — RH1001:

```csharp
using System;
using System.Collections.Generic;

struct Plain
{
}

struct EqualsAndHash
{
    public override bool Equals(object obj) => true;

    public override int GetHashCode() => 0;
}

struct EqualsOnly
{
    public override bool Equals(object obj) => true;
}

interface IEquatableThroughInterface : IEquatable<Equatable>
{
}

struct Equatable : IEquatableThroughInterface
{
    public bool Equals(Equatable other) => true;

    public override int GetHashCode() => 0;
}

record struct Point(int X);

enum Color
{
}

class C<T>
    where T : struct
{
    HashSet<{|RH1001:Plain|}> a;
    HashSet<EqualsAndHash> b;
    HashSet<{|RH1001:EqualsOnly|}> c;
    HashSet<Equatable> d;
    HashSet<Point> e;
    HashSet<Color> f;
    HashSet<T> g;
    HashSet<int> h;
    HashSet<string> i;
    HashSet<{|RH1001:KeyValuePair<int, int>|}> j;
}
```

### SHARED-EQUAL-002 — A custom comparer argument replaces the equality members

A rule MUST treat an operation as not using the compared type's equality members when one of its arguments, positional or named, is passed to a comparer parameter that SHARED-EQUAL-004 counts and is a custom comparer. The rule decides by the form of the argument expression. At every level of the forms below, it judges an expression in parentheses or behind the null-forgiving operator `!`, and a conditional expression or a `switch` expression with a `throw` branch or arm, as SHARED-DIAG-005 states.

An argument MUST count as not custom when its expression has one of these forms, each of which can only produce `null` or `EqualityComparer<T>.Default`:

- a constant with the value `null` — the literal `null`, a cast of it, or a `const` field or local initialized with `null` — or `default` of a reference type, of a nullable value type, or of a type parameter that SHARED-EQUAL-005 counts as a reference type;
- `EqualityComparer<T>.Default`;
- one of these forms converted by a cast that is not a user-defined conversion, or converted by the `as` operator;
- a `??` expression whose two operands have one of these forms, or whose left operand has one of these forms and always produces `EqualityComparer<T>.Default`, so that its right operand is never used;
- a conditional expression whose two branches have one of these forms, or, when its condition is a constant, whose chosen branch has one;
- a `switch` expression that has at least one arm other than a `throw` expression and whose arms all have one of these forms;
- a null-conditional access whose receiver has a form of the first item.

An argument MUST count as custom when its expression has one of these forms:

- a variable, a field that is not a constant, a property other than `EqualityComparer<T>.Default`, a method call, or an object creation, whatever value it has at run time, also a local variable that is not a `const` and is initialized with `null`;
- `default` of a non-nullable value type that implements `IEqualityComparer<T>`, which is a comparer, or of a type parameter that SHARED-EQUAL-005 does not count as a reference type;
- a cast with a user-defined conversion, whatever its operand;
- one of these forms converted by a cast that is not a user-defined conversion, or converted by the `as` operator;
- a `??` expression whose left operand has one of these forms;
- a conditional expression whose condition is not a constant and one of whose branches has one of these forms, or whose condition is a constant and whose chosen branch has one;
- a `switch` expression one of whose arms has one of these forms;
- a null-conditional access, such as `holder?.Comparer`, whose receiver is a variable, a field that is not a constant, a property, or a method call.

This requirement specifies the outcome only for the argument forms the two lists name, and leaves every other form unspecified. Among the forms it leaves out are a `switch` expression without arms, or whose arms are all `throw` expressions, and a `??` expression whose left operand has a form of the first list that does not always produce `EqualityComparer<T>.Default` and whose right operand is a `throw` expression.

Why: A comparer passed to the operation does the comparing and hashing itself, so the type's own members are never called. `null` and `EqualityComparer<T>.Default` both fall back to the type's own equality behavior, so passing them changes nothing, however the expression is written. A constant's value is known where it is used, so a constant holding `null` is the same as the literal. The rule does not follow a variable or a call to the value it produces, and a conversion operator can return any comparer, so such an argument may be a real comparer. A value-type comparer is boxed into a real instance and is used.

Example — RH1002:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

struct S
{
}

class Token
{
}

class SComparer : IEqualityComparer<S>
{
    public bool Equals(S x, S y) => true;

    public int GetHashCode(S obj) => 0;

    public static implicit operator SComparer(Token token) => new SComparer();
}

struct ValueComparer : IEqualityComparer<S>
{
    public bool Equals(S x, S y) => true;

    public int GetHashCode(S obj) => 0;
}

class Holder
{
    public IEqualityComparer<S> Comparer { get; set; }
}

class C
{
    void M(IEnumerable<S> items, IEqualityComparer<S> comparer, Holder holder, bool flag, int mode)
    {
        IEqualityComparer<S> none = null;

        items.Distinct(new SComparer());
        items.Distinct(comparer: comparer);
        Enumerable.Distinct(source: items, comparer);
        items.Distinct((comparer));
        items.Distinct(comparer!);
        items.Distinct(comparer ?? null);
        items.Distinct(flag ? comparer : null);
        items.Distinct(flag ? comparer : throw new InvalidOperationException());
        items.Distinct(mode switch { 0 => comparer, _ => null });
        items.Distinct(holder?.Comparer);
        items.Distinct((SComparer)(Token)null);
        items.Distinct(none);
        items.Distinct(default(ValueComparer));
        items.{|RH1002:Distinct|}(null);
        items.{|RH1002:Distinct|}(default);
        items.{|RH1002:Distinct|}(EqualityComparer<S>.Default);
        items.{|RH1002:Distinct|}(((IEqualityComparer<S>)null)!);
        items.{|RH1002:Distinct|}(flag ? null : EqualityComparer<S>.Default);
        items.{|RH1002:Distinct|}((flag ? null : EqualityComparer<S>.Default));
        items.{|RH1002:Distinct|}((flag ? null : EqualityComparer<S>.Default)!);
        items.{|RH1002:Distinct|}(flag ? null : EqualityComparer<S>.Default!);
        items.{|RH1002:Distinct|}(flag ? null : throw new InvalidOperationException());
        items.{|RH1002:Distinct|}(true ? null : comparer);
        items.{|RH1002:Distinct|}((IEqualityComparer<S>)null ?? EqualityComparer<S>.Default);
        items.{|RH1002:Distinct|}(EqualityComparer<S>.Default ?? comparer);
        items.{|RH1002:Distinct|}(mode switch { 0 => null, _ => EqualityComparer<S>.Default });
        items.{|RH1002:Distinct|}(mode switch { 0 => null, _ => throw new InvalidOperationException() });
        items.{|RH1002:Distinct|}(null as IEqualityComparer<S>);
        items.{|RH1002:Distinct|}((null as IEqualityComparer<S>));
        items.{|RH1002:Distinct|}(((Holder)null)?.Comparer);
        items.{|RH1002:Distinct|}(default(ValueComparer?));
    }
}
```

### SHARED-EQUAL-003 — A nullable value type or a tuple lacks equality members when a type inside it does

A rule MUST treat a nullable value type `T?` as lacking equality members when `T` lacks them, and a value tuple `(T1, T2, …)` as lacking them when one of its element types lacks them, each as SHARED-EQUAL-001 and this requirement define it, so that the rule looks through nullable value types and tuples at every level of nesting: `S?`, `(int, S)`, `(int, S)?`, `(S?, int)`, and `(int, (string, S))` lack equality members when `S` does. A nullable value type or a value tuple none of whose types inside it lacks equality members MUST NOT be treated as lacking them.

Why: `Nullable<T>` and the value tuples have their own equality members, but they compare and hash their value or their elements through the equality members of those types. A `S?` or a `(int, S)` whose struct `S` has no equality members of its own calls `ValueType.Equals` and `ValueType.GetHashCode` of `S` on each comparison, at the same cost as `S` itself. A nullable value type or a tuple inside another one passes each comparison on in the same way.

Example — RH1001:

```csharp
using System.Collections.Generic;

struct S
{
}

struct EqualsAndHash
{
    public override bool Equals(object obj) => true;

    public override int GetHashCode() => 0;
}

class C
{
    HashSet<{|RH1001:S?|}> a;
    HashSet<{|RH1001:(int, S)|}> b;
    HashSet<{|RH1001:(int, S)?|}> c;
    HashSet<{|RH1001:(int, (string, S))|}> d;
    HashSet<{|RH1001:(S?, int)|}> e;
    Dictionary<{|RH1001:(int, S)|}, int> f;
    HashSet<int?> g;
    HashSet<(int, string)> h;
    HashSet<EqualsAndHash?> i;
    HashSet<(int, EqualsAndHash)> j;
    Dictionary<int, (int, S)> k;
    HashSet<{|RH1001:(int, int, int, int, int, int, int, S)|}> l;
}
```

Example — RH1002:

```csharp
using System.Collections.Generic;
using System.Linq;

struct S
{
    public int Value;
}

class C
{
    void M(IEnumerable<S?> nullables, IEnumerable<S> items)
    {
        nullables.{|RH1002:Distinct|}();
        items.{|RH1002:GroupBy|}(x => (x.Value, x));
        items.{|RH1002:ToHashSet|}().Select(x => (x, 1)).{|RH1002:Distinct|}();
        items.GroupBy(x => (x.Value, x.Value));
    }
}
```

### SHARED-EQUAL-004 — Only a comparer of the compared type counts

A rule MUST count an argument as a comparer of the operation only when it is passed to a parameter of type `IEqualityComparer<T>` through which the operation compares the type it compares: the comparer of the elements of a set or a sequence, or of the keys of a dictionary, a lookup, a grouping, or a join. An argument passed to the value comparer of a dictionary MUST NOT count, whatever its form and also when the values have the type the operation compares, so it never exempts the operation.

Of the methods and constructors the rules that use this spec check, the value comparers are the `valueComparer` parameters of `ImmutableDictionary.ToImmutableDictionary`, `ImmutableDictionary.Create`, `ImmutableDictionary.CreateBuilder`, and `ImmutableDictionary.CreateRange`; every other parameter of type `IEqualityComparer<T>` of them compares the type the operation compares.

Why: A value comparer compares the values of the dictionary, never its keys, so the keys are still hashed and compared through their own equality members, exactly as when no comparer is passed. A comparer whose type argument is the key type is no different when it is passed as the value comparer: the parameter decides what it compares, not its type.

Example — RH1002:

```csharp
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

struct S
{
}

class C
{
    void M(IEnumerable<S> items, IEnumerable<KeyValuePair<S, S>> pairs, IEqualityComparer<S> comparer, IEqualityComparer<int> numbers)
    {
        items.ToImmutableDictionary(x => x, x => x, comparer, null);
        items.ToImmutableDictionary(x => x, x => x, comparer);
        pairs.ToImmutableDictionary(comparer, null);
        items.{|RH1002:ToImmutableDictionary|}(x => x, x => x, null, comparer);
        items.{|RH1002:ToImmutableDictionary|}(x => x, x => 0, null, numbers);
        pairs.{|RH1002:ToImmutableDictionary|}((IEqualityComparer<S>)null, comparer);
        ImmutableDictionary.{|RH1002:Create<S, S>|}(null, comparer);
    }
}
```

### SHARED-EQUAL-005 — `default` of a type parameter

A rule MUST count `default` of a type parameter, passed as a comparer, as not custom when the compiler knows the type parameter to be a reference type — constrained with `class` or `class?`, or with a class type, directly or through another type parameter that is itself constrained with a class type — and as custom otherwise, such as when the type parameter has no constraint, only the constraints `struct`, `notnull`, or an interface, or only another type parameter that is constrained with `class` or `class?` but with no class type.

This requirement leaves a type parameter constrained with `System.Enum` unspecified: such a type parameter can be an enum, so it is not known to be a reference type, but no enum implements `IEqualityComparer<T>`, so a method that passes `default` of it as a comparer can never run.

Why: `default` of a type parameter that the compiler knows to be a reference type is always `null`, which falls back to the compared type's own equality behavior. Any other type parameter can be a struct that implements `IEqualityComparer<T>`; `default` of it is then a real comparer, boxed when it is passed, and the operation compares through it, as with `default` of such a struct. The rule does not see the type argument at the place of use, so it counts such an argument as custom, as it does for any other value it cannot know. A type parameter constrained only with another type parameter that has the `class` constraint is such a type parameter: an interface type satisfies `class`, so the other type parameter can be `IEqualityComparer<T>`, and a struct that implements it satisfies the first; a class-type constraint, in contrast, is satisfied only by classes, also when it is reached through another type parameter.

Example — RH1002:

```csharp
using System.Collections.Generic;
using System.Linq;

struct S
{
}

class SComparer : IEqualityComparer<S>
{
    public bool Equals(S x, S y) => true;

    public int GetHashCode(S obj) => 0;
}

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
        items.{|RH1002:Distinct|}(default(TR));
        items.{|RH1002:Distinct|}(default(TQ));
        items.{|RH1002:Distinct|}(default(TK));
        items.Distinct(default(TU));
        items.{|RH1002:Distinct|}(default(TW));
    }
}
```

### SHARED-EQUAL-006 — An anonymous type or a record is not looked through

A rule MUST NOT treat an anonymous type, a record class, or a record struct as lacking equality members, also when one of its properties or fields has a type that lacks them as SHARED-EQUAL-001 and SHARED-EQUAL-003 define it, including a generic record struct constructed with such a type argument, and also when it is an element of a value tuple or the value of a nullable value type that SHARED-EQUAL-003 looks through. A value tuple or a nullable value type that holds such a struct other than through an anonymous type or a record, at any level of nesting, still lacks equality members as SHARED-EQUAL-003 states, so `(x.Value, x)` is reported and `new { x.Value, x }` is not.

Why: Anonymous types, record classes, and record structs compare their members through `EqualityComparer<T>.Default` too, so a struct without equality members inside one of them costs the same on each comparison as it does inside a tuple. They are still not looked through: an anonymous type and a record class are classes, and a record struct has compiler-generated equality members, so SHARED-EQUAL-001 treats each of them as having equality members of its own. A record can also declare its own `Equals`, which looking through would have to tell apart, and the report would point at the record or the anonymous type while the fix lies on the struct inside it. `Nullable<T>` and the value tuples, in contrast, are structs with equality members of their own that SHARED-EQUAL-001 would otherwise accept, so SHARED-EQUAL-003 names them as exceptions and looks through them; that exception does not reach a class such as `System.Tuple<T1, T2>`, which SHARED-EQUAL-001 treats as having equality members.

Example — RH1001:

```csharp
using System;
using System.Collections.Generic;

struct S
{
}

record struct KeyStruct(int Id, S Inner);

record class KeyClass(int Id, S Inner);

record struct GenericKey<T>(T Inner);

class C
{
    HashSet<KeyStruct> a;
    HashSet<KeyClass> b;
    Dictionary<KeyStruct, int> c;
    HashSet<KeyStruct?> d;
    HashSet<(int, KeyClass)> e;
    HashSet<GenericKey<S>> f;
    HashSet<Tuple<int, S>> g;
    HashSet<{|RH1001:(int, S)|}> h;
}
```

Example — RH1002:

```csharp
using System.Collections.Generic;
using System.Linq;

struct S
{
    public int Value;
}

record struct KeyStruct(int Id, S Inner);

record class KeyClass(int Id, S Inner);

class C
{
    void M(IEnumerable<S> items)
    {
        items.GroupBy(x => new { x.Value, x });
        items.GroupBy(x => new KeyStruct(x.Value, x));
        items.GroupBy(x => new KeyClass(x.Value, x));
        items.Select(x => new { x }).Distinct();
        items.GroupBy(x => (x.Value, new { x }));
        var joined = from a in items join b in items on new { a.Value, K = a } equals new { b.Value, K = b } select a;
        items.{|RH1002:GroupBy|}(x => (x.Value, x));
    }
}
```
