# RH8203 matches constructors as the compiler does

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8203-001 (changed), RH8203-003 (added) |

## What

RH8203 reports `<inheritdoc/>` on a constructor when the base type has no matching constructor. Until now, RH8203-001 compared the parameter types only, and left uncovered every base type with a `private` constructor and every constructor that differs from a base constructor only in `ref`, `in`, `out`, or `params` or in nullable annotations. Now RH8203-003 states what matches: an accessible instance constructor of the base type with the same parameter types and the same reference kinds, where two types are the same when the compiler treats them as one signature, and `in` and `ref readonly` are one reference kind.

## Why

`<inheritdoc/>` on a constructor promises the documentation of the base constructor that it repeats. A constructor that the derived type cannot call, or that takes its value by another kind of reference, is not that constructor, so the rule missed a broken promise there. The rule also reported a constructor whose parameter only renames tuple elements or writes `dynamic` for `object`, although the compiler sees one signature.

## Visible output changes

### New diagnostic: the base constructor is not accessible

```csharp
class B
{
    protected B() { }

    private B(int count) { }
}

class D : B
{
    /// <inheritdoc/>
    public D(int count) { }
}
```

Before: not reported.

After: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    protected B() { }

    private B(int count) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D(int count) { }
}
```

The same holds for every base constructor that is not accessible within the derived type. When the base type is in another assembly whose internals the derived type does not see, these are its `private`, `internal`, and `private protected` constructors, which are now always reported. Before, the result depended on the constructor and on the reference the analyzer ran with:

| Base constructor | Reference to the project's compilation | Reference to the compiled assembly |
|---|---|---|
| `private`, `internal` | not reported | reported |
| `private protected` | not reported | not reported |

A type nested in `B` that repeats `B(int)` can access it and stays unreported.

### New diagnostic: another reference kind

```csharp
class B
{
    protected B() { }

    protected B(ref int count) { }

    protected B(in long size) { }

    protected B(ref readonly double factor) { }
}

class D : B
{
    /// <inheritdoc/>
    public D(int count) { }

    /// <inheritdoc/>
    public D(ref long size) { }

    /// <inheritdoc/>
    public D(ref double factor) { }
}
```

Before: not reported.

After: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    protected B() { }

    protected B(ref int count) { }

    protected B(in long size) { }

    protected B(ref readonly double factor) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D(int count) { }

    /// {|RH8203:<inheritdoc/>|}
    public D(ref long size) { }

    /// {|RH8203:<inheritdoc/>|}
    public D(ref double factor) { }
}
```

The same holds for every two different reference kinds except `in` and `ref readonly`: `D(in long)` over `B(ref readonly long)`, and the reverse, stay unreported.

### New diagnostic: only a static constructor of the base type has no parameters

```csharp
class B
{
    static B() { }

    protected B(int count) { }
}

class D : B
{
    /// <inheritdoc/>
    public D()
        : base(0)
    {
    }
}
```

Before: not reported.

After: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    static B() { }

    protected B(int count) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D()
        : base(0)
    {
    }
}
```

### New diagnostic: only one of the two constructors takes an `__arglist`

The constructor of the base type takes it:

```csharp
class B
{
    public B(int count) { }

    public B(__arglist) { }
}

class D : B
{
    /// <inheritdoc/>
    public D()
        : base(0)
    {
    }
}
```

Before: not reported.

After: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    public B(int count) { }

    public B(__arglist) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D()
        : base(0)
    {
    }
}
```

The constructor with the `<inheritdoc/>` takes it:

```csharp
class B
{
    public B() { }
}

class D : B
{
    /// <inheritdoc/>
    public D(__arglist) { }
}
```

Before: not reported.

After: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    public B() { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D(__arglist) { }
}
```

The same holds for `D(__arglist)` in a class without a base list, whose base type `object` has only `object()`, and for an `__arglist` next to other parameters: `D(int)` over `B(int, __arglist)`, and the reverse.

### Removed diagnostic: the same types to the compiler

```csharp
class B
{
    protected B() { }

    protected B((int X, int Y) point) { }

    protected B(object value) { }
}

class D : B
{
    /// <inheritdoc/>
    public D((int A, int B) point) { }

    /// <inheritdoc/>
    public D(dynamic value) { }
}
```

Before: reported on each marked `<inheritdoc/>`:

```csharp
class B
{
    protected B() { }

    protected B((int X, int Y) point) { }

    protected B(object value) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D((int A, int B) point) { }

    /// {|RH8203:<inheritdoc/>|}
    public D(dynamic value) { }
}
```

After: not reported.

The same holds for every two parameter types that the compiler refuses to tell apart in two constructors of one class. Among them are:

- `nint` and `IntPtr`, and `nuint` and `UIntPtr`, where the target framework makes them two types, such as .NET Standard 2.0: `D(nint)` over `B(IntPtr)` was reported there, and not on .NET 11;
- function pointers that differ only in which of `ref`, `in`, `out`, and `ref readonly` a parameter has, or in `ref` against `ref readonly` on the return: `D(delegate*<out int, void>)` over `B(delegate*<ref int, void>)`, and `D(delegate*<ref readonly long>)` over `B(delegate*<ref long>)`.

`D((int X, long Y))` over `B((int X, int Y))` and `D(int?)` over `B(int)` stay reported.

### Unchanged

A constructor that differs from an accessible base constructor only in nullable annotations of reference types, or in anything about a parameter other than its type and its reference kind — its name, default value, attributes, `params`, or `scoped` — stays unreported.

## Decisions

### Constructors are matched the way the compiler resolves them

Maintainer answer (thoenissen/Reihitsu#1200, Q2, option A; round 7b, 2026-10-20): the reference kind and the accessibility count, and nullability is ignored. From this reason follow:

- the accessibility is the compiler's answer for the derived type, so a `private` constructor counts for a type nested in the base type, and an `internal` or `private protected` one of another assembly counts only when its internals are visible;
- a static constructor never matches, since no constructor can call it;
- an `__arglist` counts, since the compiler accepts `B()` and `B(__arglist)` in one class;
- nothing else about a parameter counts — its name, default value, attributes, `params`, or `scoped` — since the compiler refuses two constructors of one class that differ only in it. The output does not change for these.

### `in` and `ref readonly` match each other

Maintainer answer (output question 1, option A): the two match in both directions; every other two reference kinds of a parameter stay different. Both pass a read-only reference, and the compiler accepts one as an override of the other.

### Two parameter types are the same when the compiler treats them as one signature

Maintainer answer (output question 2, option A): two parameter types are the same when the compiler refuses two constructors in one class that differ only in them, so parameter types that differ only in tuple element names or in `dynamic` against `object` match. The same rule decides `nint` against `IntPtr` and the reference kinds inside a function pointer, which are part of the parameter's type.

## Alternatives considered

- **Compare the parameter types only, as before** — rejected by the maintainer's answer: it accepts a constructor that the derived type cannot call or that takes its value differently.
- **Keep `in` and `ref readonly` apart** — rejected by the maintainer (question 1, option B).
- **Keep tuple element names and `dynamic` against `object` apart** — rejected by the maintainer (question 2, option B).
- **Leave out every `private` base constructor** — rejected: a type nested in the base type can call it, so its `<inheritdoc/>` has a constructor to take the documentation from.
