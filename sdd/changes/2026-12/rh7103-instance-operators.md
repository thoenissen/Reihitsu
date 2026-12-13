# An operator without `static` is an instance member for RH7103

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7103-002, RH7103-006, RH7103-008, RH7103-010 |

## What

RH7103 decides whether an operator or a conversion operator is static the same way it decides it for every other member: by whether it carries the `static` modifier. Until now RH7103-002 counted every operator and every conversion operator as static.

C# 14 compiles compound-assignment operators (`operator +=`, `operator checked +=`, and the others) and increment and decrement operators (`operator ++`, `operator --`) without `static`. These are instance members. With this change, a static operator that follows such an instance operator of the same group is reported, and the existing code fix moves it in front of the first such instance operator (RH7103-006, RH7103-008). This holds in a class, struct, interface, record, record struct, or union declaration, for explicit interface implementations among themselves (SHARED-ORDACC-004), and inside an extension block (RH7103-010).

An operator or conversion operator that C# requires to be `static` but that is written without it does not compile (CS0558). The analyzer still runs on such code, and it counts the operator as an instance member too.

The kinds stay as they are: an operator is compared only with operators, and a conversion operator only with conversion operators.

No other rule changes. `OrderingDeclarationUtilities.IsStatic` also feeds the move guard of the shared ordering fixes, through its initializer and layout-field checks. An operator has no initializer and no backing field, so the outcome of those checks is unchanged for every input. No formatter output changes, because the formatter does not judge member order. The rule page `documentation/rules/RH7103.md` names no member kinds and stays unchanged: "static members before instance members of the same kind" now holds for operators without an exception.

## Why

Issue thoenissen/Reihitsu#2072 found that the statement "operators are always static" no longer holds under C# 14. A static method after an instance method is reported, but a static operator after an instance operator is not. The maintainer decided that an operator without `static` counts as an instance member (see *Decisions*).

## Visible output changes

### A static operator after an instance compound-assignment operator

```csharp
public class C
{
    public int V;

    public void operator +=(int x) { V += x; }

    public static C operator +(C a, int x) => a;
}
```

Before: not reported.

After: `operator +` is reported, and the fix gives:

```csharp
public class C
{
    public int V;

    public static C operator +(C a, int x) => a;

    public void operator +=(int x) { V += x; }
}
```

### The same in a struct, an interface, an explicit interface implementation, and an extension block

Before, none of these is reported. After, each is reported on the marked token, and the fix moves the operator in front of the instance operator.

```csharp
public struct S
{
    public int V;

    public void operator ++() { V++; }

    public static S operator {|RH7103:+|}(S a, S b) => a;
}
```

```csharp
public interface I<T>
    where T : I<T>
{
    void operator +=(int x);

    static abstract T operator {|RH7103:+|}(T a, int x);
}
```

```csharp
public class C : I<C>
{
    void I<C>.operator +=(int x)
    {
    }

    static C I<C>.operator {|RH7103:+|}(C a, int x) => a;
}
```

```csharp
public static class E
{
    extension(C c)
    {
        public void operator +=(int x) { c.V += x; }

        public static C operator {|RH7103:+|}(C a, int x) => a;
    }
}
```

### `checked` operators and Fix All

```csharp
public class C
{
    public int V;

    public void operator checked +=(int x) { V = checked(V + x); }

    public void operator +=(int x) { V += x; }

    public static C operator checked {|RH7103:+|}(C a, int x) => a;

    public static C operator {|RH7103:+|}(C a, int x) => a;
}
```

Before: not reported. After: both static operators are reported, and Fix All gives:

```csharp
public class C
{
    public int V;

    public static C operator checked +(C a, int x) => a;

    public static C operator +(C a, int x) => a;

    public void operator checked +=(int x) { V = checked(V + x); }

    public void operator +=(int x) { V += x; }
}
```

### A static increment operator after an instance compound-assignment operator

```csharp
public class C
{
    public int V;

    public void operator +=(int x) { V += x; }

    public static C operator {|RH7103:++|}(C a) => a;
}
```

Before: not reported. After: reported, and the fix moves `operator ++` in front of `operator +=`.

### An operator written without the `static` that C# requires (CS0558)

```csharp
public class C
{
    public C operator -(C a, C b) => a;

    public static C operator +(C a, C b) => a;
}
```

Before: not reported. After: `operator +` is reported, and the fix gives:

```csharp
public class C
{
    public static C operator +(C a, C b) => a;

    public C operator -(C a, C b) => a;
}
```

### Unchanged

None of these is reported before or after:
- a static operator in front of an instance operator;
- an instance operator followed by a static method, which is another kind;
- an instance operator followed by a conversion operator, which is another kind.

```csharp
public class C
{
    public int V;

    public static C operator +(C a, int x) => a;

    public void operator +=(int x) { V += x; }

    public static C Create() => new C();

    public static implicit operator int(C c) => c.V;
}
```

## Decisions

### An operator without `static` is an instance member

The maintainer chose this option (B) over keeping every operator static (A). Under C# 14 an operator without `static` really is an instance member, so it is ordered like every other instance member. This covers every case listed under *Visible output changes*.

### The `static` modifier alone decides, also for code that does not compile

The maintainer chose this option (B1) over counting only compound-assignment, increment, and decrement operators without `static` as instance members (B2). A member is static exactly when it carries `static`, the same rule as for every other member kind. That needs no list of operator kinds, and a list could miss one that a later C# version allows as an instance member. As a result, the CS0558 input above is reported.

## Alternatives considered

- **Keep every operator static (A)** — rejected by the maintainer: instance compound-assignment and increment operators would never be ordered against static operators.
- **Count only the operator kinds C# 14 allows as instance members (B2)** — rejected by the maintainer: it needs a list of operator kinds that has to follow the language.
