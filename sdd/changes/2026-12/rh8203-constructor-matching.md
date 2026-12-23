# RH8203 matches constructors by reference kind and accessibility

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8203-001, RH8203-003 |

## What

RH8203 reports `<inheritdoc/>` on a constructor that has no base constructor to take the documentation from. Until now a base constructor counted when its parameter types were the same, and RH8203-001 left the constructors out that differ only in a modifier or a nullable annotation, and every base type with a `private` constructor. Now RH8203-003 decides them: a base constructor counts when each parameter has the same type and the same reference kind, and when it is accessible within the derived type. Nullable annotations, `params`, `scoped`, default values, and parameter names do not count.

## Why

A parameter passed by reference has another contract than one passed by value, and a `private` constructor is not one the derived type can repeat. An `<inheritdoc/>` that RH8203 accepted on such a match promised documentation of a constructor that is unrelated to the one it stands on.

## Visible output changes

Every change is a new diagnostic; none is removed.

A base constructor that is not accessible:

```csharp
class B
{
    protected B() { }
    private B(int a) { }
}

class D : B
{
    /// <inheritdoc/>
    public D(int a) { }
}
```

Before: not reported.

After:

```csharp
class B
{
    protected B() { }
    private B(int a) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D(int a) { }
}
```

An accessible base constructor whose parameter has another reference kind:

```csharp
class B
{
    protected B() { }
    protected B(ref int a) { }
}

class D : B
{
    /// <inheritdoc/>
    public D(int a) { }
}
```

Before: not reported.

After:

```csharp
class B
{
    protected B() { }
    protected B(ref int a) { }
}

class D : B
{
    /// {|RH8203:<inheritdoc/>|}
    public D(int a) { }
}
```

Unchanged, and now required: a constructor that differs from an accessible base constructor only in nullable annotations, such as `D(string?)` over `B(string)`, or only in `params`, such as `D(int[])` over `B(params int[])`, is not reported; neither is a constructor of a type nested in its base type that repeats a `private` base constructor.

## Decisions

### Reference kind and accessibility count, nullability does not

Maintainer answer, thoenissen/Reihitsu#1200 Q2 option A (round 7b, 2026-10-20): constructors are matched the way the compiler resolves them; the reference kind and the accessibility count, and nullability is ignored.

### Accessibility is the compiler's answer for the derived type

The declared modifier alone does not decide. A `private` constructor is accessible within a type nested in the base type, and an `internal` one is not accessible from every assembly, so the question asked is whether the derived type can access the constructor.

### `params` does not count

`params` is not a reference kind and is not part of a signature: the compiler treats `int[]` and `params int[]` as the same parameter type. The output does not change.

## Alternatives considered

- **Compare the parameter types only, as before** — rejected by the maintainer in round 7b: it accepts a constructor that the derived type cannot call or that takes its value differently.
- **Leave out every `private` base constructor** — rejected: a type nested in the base type can call it, and its `<inheritdoc/>` has a constructor to take the documentation from.
