# A static constructor always belongs to the private documentation group

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-DOC-002, RH8017-001, RH8018-001 (all changed) |

## What

The documentation rules split the declarations of one kind into a private and a non-private group (SHARED-DOC-002). A static constructor now always belongs to the private group, whichever type declares it: RH8018 (private constructors) checks it, and RH8017 (non-private constructors) never does. Until now, its group followed the default accessibility of the members of the type that declares it, so the static constructor of an interface was checked by RH8017 and that of a class, struct, record, or union by RH8018.

What decides is that the constructor declaration has the `static` modifier. Every other declaration keeps its group, a static method without an access modifier in an interface included.

SHARED-DOC-002 left the static constructor of an interface uncovered; that exception is removed. RH8017-001 and RH8018-001 also name a union among the types whose constructors they check, which writes down what the code already does.

## Why

The two rules exist so that a project can require documentation for what other code uses and decide separately about implementation details. No code can call a static constructor, and C# allows no access modifier on one, in an interface as little as in a class. The static constructor of an interface is therefore no more visible to other code than that of a class, and one construct is checked by one rule.

## Visible output changes

### 1. The static constructor of an interface

```csharp
// input
/// <summary>
/// Contract
/// </summary>
public interface I
{
    static I()
    {
    }
}
```

```csharp
// before: RH8017, "Non-private constructors must be documented"
/// <summary>
/// Contract
/// </summary>
public interface I
{
    static {|RH8017:I|}()
    {
    }
}
```

```csharp
// after: RH8018, "Private constructors must be documented"
/// <summary>
/// Contract
/// </summary>
public interface I
{
    static {|RH8018:I|}()
    {
    }
}
```

The location stays the same, and neither rule has a code fix. A project that configures or suppresses the two rules differently sees the result of the RH8018 setting: with RH8018 turned off, the constructor is no longer reported; with only RH8017 turned off, or suppressed at this constructor, it is reported now.

### 2. A static constructor with an access modifier, which does not compile

C# rejects the modifier (CS0515), so this appears only while the code is being written:

```csharp
// input
class C
{
    public static C()
    {
    }
}
```

```csharp
// before: RH8017
class C
{
    public static {|RH8017:C|}()
    {
    }
}
```

```csharp
// after: RH8018
class C
{
    public static {|RH8018:C|}()
    {
    }
}
```

## Decisions

### The `static` modifier alone decides

The group of a static constructor depends neither on the type that declares it nor on any other modifier it has. A modifier that C# rejects gives the constructor no accessibility, so it does not give it another rule either.

### The ordering rules are not affected

SHARED-ORDACC-003 puts a static constructor into no accessibility group for the rules that order members. That stays as it is: an ordering rule can leave a member uncompared, while a documentation rule pair has to check every constructor by exactly one of its two rules.

### The rule pages stay as they are

The pages of RH8017 and RH8018 say which constructors of a class, struct, or record are private, a static constructor included. That stays true. The static constructor of an interface is a corner case that the pages do not describe.

## Alternatives considered

- **Keep the group derived from the default accessibility of the containing type's members** — rejected: it checks one construct by two rules, although nothing about its visibility differs.
- **Check a static constructor by neither rule** — rejected: it would drop the diagnostic for the static constructors of classes, structs, records, and unions, which RH8018 reports today.
