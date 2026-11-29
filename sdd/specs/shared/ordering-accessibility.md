# Shared — Accessibility groups of the ordering rules

| | |
|---|---|
| ID prefix | SHARED-ORDACC |
| Status | Active |
| Code owners | — |
| Uses | RH7103-009, RH7110-005 |

This spec covers which accessibility a member counts with when an ordering rule compares the members of a type by accessibility. It applies to RH7102 (constants before fields), RH7103 (static before instance), RH7109 (readonly before non-readonly), and RH7110 (accessibility order). Which members each rule compares, and what it reports, is that rule's own spec.

## Non-goals

- Which members a rule compares and in which order — each rule's own spec.
- Whether a member should state its accessibility — RH2004.
- The accessibility of the containing types. A member's group depends on its own declaration and the kind of type that directly contains it, not on whether that type is itself public.

## Requirements

### SHARED-ORDACC-001 — A stated accessibility decides the group

An ordering rule MUST put a member whose modifiers state an accessibility into the group of that accessibility: `public`, `protected internal`, `private protected`, `internal`, `protected`, or `private`. `protected internal` and `private protected` MUST each be one group regardless of the order of their two modifiers.

This requirement specifies the group only for these six accessibilities. A member that carries `file`, which C# allows only on top-level types, is left unspecified.

Why: The accessibility is what the ordering rules group by, and the order in which two keywords are written does not change the accessibility they state.

Example — `internal protected` and `protected internal` are one group, for RH7103:

```csharp
class C
{
    internal protected int A;
    protected internal static int {|RH7103:B|};
}
```

### SHARED-ORDACC-002 — A member without a stated accessibility counts with its default accessibility

An ordering rule MUST put a member whose modifiers state no accessibility into the group of the accessibility C# gives it, decided by the kind of type declaration that directly contains it:

- `private`, when the member is declared directly in a class, struct, record, record struct, or union;
- `public`, when the member is declared directly in an interface.

This holds for every member kind the rule compares, a `partial` method included. A static constructor (SHARED-ORDACC-003) and an explicit interface implementation (SHARED-ORDACC-004) do not count with a default accessibility.

Why: `int _a;` and `private int _c;` are both private, and `void Run();` in an interface is as public as `public static void Create()`. A rule that keeps a member without a modifier apart from members that state the same accessibility asks for an order C# does not see. C# makes a member of a class, struct, record, record struct, or union private and a member of an interface public, also when the member is a type nested in the interface. A type nested in an interface is an ordinary type declaration whose own members default to private.

Example — a field without a modifier in a class, and a method without a modifier in an interface, for RH7103:

```csharp
class C
{
    int _a;
    private static int {|RH7103:_b|};
}

interface I
{
    void Run();

    public static void {|RH7103:Create|}()
    {
    }
}
```

Example — "directly" contains: a method of the interface `I` is public, and a method of the class `N` nested in `I` is private, for RH7110:

```csharp
interface I
{
    private void Helper()
    {
    }

    void {|RH7110:Run|}();

    class N
    {
        private void Helper()
        {
        }

        void Run()
        {
        }
    }
}
```

Example — a `partial` method without a modifier is private, for RH7103:

```csharp
partial class C
{
    partial void Log();

    private static void {|RH7103:Create|}()
    {
    }
}
```

### SHARED-ORDACC-003 — A static constructor has no accessibility group

An ordering rule MUST NOT put a static constructor into an accessibility group. The spec of each rule that compares constructors states how it treats a static constructor (RH7103-009, RH7110-005).

Why: A static constructor cannot state an accessibility, and no code calls it. It runs once, before the type is first used, whatever the accessibility of the instance constructors.

Example — RH7110 does not compare the static constructor with the public instance constructor:

```csharp
class C
{
    static C()
    {
    }

    public C()
    {
    }
}
```

is not reported.

### SHARED-ORDACC-004 — Explicit interface implementations form a group of their own

An ordering rule MUST put every explicit interface implementation of a method, property, indexer, event, operator, or conversion operator into one group of its own per type declaration. That group MUST NOT hold any member that is not an explicit interface implementation, and it has no place in the accessibility order (RH7110-005).

Why: An explicit interface implementation cannot state an accessibility, and code reaches it only through the interface. It is neither a private member of the type nor part of the type's own public surface.

Example — the explicit implementation is compared with neither the public method nor the private static method, for RH7103 and RH7110:

```csharp
using System;

class C : IDisposable
{
    void IDisposable.Dispose()
    {
    }

    public void Close()
    {
    }

    private static void Log()
    {
    }
}
```

is not reported.

Example — a static explicit implementation after an instance explicit implementation, for RH7103:

```csharp
interface I
{
    void M();
}

interface J
{
    static abstract void S();
}

class C : I, J
{
    void I.M()
    {
    }

    static void J.{|RH7103:S|}()
    {
    }
}
```
