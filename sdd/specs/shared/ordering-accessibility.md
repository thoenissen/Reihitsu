# Shared — Accessibility groups of the ordering rules

| | |
|---|---|
| ID prefix | SHARED-ORDACC |
| Status | Active |
| Code owners | `OrderingAccessibilityGroup` |
| Uses | FMT-BLANK-022, RH7103-009, RH7103-010, RH7110-005, RH7110-006 |

This spec covers which accessibility a member counts with when an ordering rule compares the members of a type, or of an extension block, by accessibility. It applies to RH7102 (constants before fields), RH7103 (static before instance), RH7109 (readonly before non-readonly), and RH7110 (accessibility order). The formatter counts the accessibility of a field or a field-like event in the same way when it decides whether a blank line stands between two of them (FMT-BLANK-022). Which members each rule compares, and what it reports, is that rule's own spec, except for the two declarations that no ordering rule compares at all: an extension block (SHARED-ORDACC-005) and a `partial` type declaration without a stated accessibility (SHARED-ORDACC-006).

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

- `private`, when the member is declared directly in a class, struct, record, record struct, union, or extension block;
- `public`, when the member is declared directly in an interface.

This holds for every member kind the rule compares, a `partial` method and a nested type declaration without the `partial` modifier included. A static constructor (SHARED-ORDACC-003), an explicit interface implementation (SHARED-ORDACC-004), an extension block (SHARED-ORDACC-005), and a `partial` type declaration (SHARED-ORDACC-006) do not count with a default accessibility.

Why: `int _a;` and `private int _c;` are both private, and `void Run();` in an interface is as public as `public static void Create()`. A rule that keeps a member without a modifier apart from members that state the same accessibility asks for an order C# does not see. C# makes a member of a class, struct, record, record struct, union, or extension block private and a member of an interface public, also when the member is a type nested in the interface. A type nested in an interface is an ordinary type declaration whose own members default to private. A member of an extension block without a modifier cannot be called from outside the class that contains the block.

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

Example — a method without a modifier in an extension block is private, so `Thrice` is in its group and the public `Half` follows both, for RH7110:

```csharp
public static class E
{
    extension(int value)
    {
        int Twice() => value * 2;

        private int Thrice() => value * 3;

        public int {|RH7110:Half|}() => value / 2;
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

### SHARED-ORDACC-005 — An extension block is not compared

An ordering rule MUST NOT put an extension block into an accessibility group, and MUST NOT compare it with any member: it is not reported, and it makes no later member reported.

The members inside an extension block are not members of the containing type: they are compared only with each other, as RH7103-010 and RH7110-006 state.

Why: An extension block cannot state an accessibility; each member inside it states its own. It is neither a static nor an instance member of its class, and counting it as `private` would ask for every public nested type in front of the extension blocks, a request no code fix could meet.

Example — neither the nested types after the extension block nor the block itself is reported, by RH7103 or RH7110:

```csharp
public static class E
{
    extension(string s)
    {
        public bool IsEmptyText => s.Length == 0;
    }

    public class Options
    {
    }

    static class Cache
    {
    }
}
```

is not reported.

### SHARED-ORDACC-006 — A `partial` type declaration without a stated accessibility is not compared

An ordering rule MUST NOT put a nested type declaration that carries the `partial` modifier and states no accessibility into an accessibility group, and MUST NOT compare it with any member: it is not reported, and it makes no later member reported. This holds whether or not another part of the type exists. A nested type declaration without the `partial` modifier and without an accessibility modifier counts as `private` or `public` (SHARED-ORDACC-002), and a `partial` type declaration that states an accessibility counts with it (SHARED-ORDACC-001).

Why: One part of a partial type may leave out the accessibility that another part states, so the declaration alone does not show the type's accessibility: in the example, `N` is public. Counting it as `private` would misplace a public type. Leaving the declaration out loses no needed report: the rule RH7104 already reports a `partial` type declaration without an accessibility modifier, and its fix writes out the accessibility the type has, after which the declaration counts with it (SHARED-ORDACC-001). Finding the accessibility from the other parts instead would need the semantic model for every member's group.

Example — `N` is public through its other part; neither `M` nor `S` is reported, by RH7103 or RH7110:

```csharp
public partial class Outer
{
    public partial class N
    {
    }
}

public partial class Outer
{
    partial class N
    {
    }

    public class M
    {
    }

    private static class S
    {
    }
}
```

is not reported.

Example — a single-part `partial` type is not compared either, for RH7103:

```csharp
public class C
{
    partial class N
    {
    }

    static class S
    {
    }
}
```

is not reported.

Example — the other side: a nested type without the `partial` modifier and without an accessibility modifier is private, for RH7103:

```csharp
public class C
{
    class N
    {
    }

    private static class {|RH7103:S|}
    {
    }
}
```
