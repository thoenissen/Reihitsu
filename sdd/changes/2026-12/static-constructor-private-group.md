# A static constructor always belongs to the private documentation group

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-DOC-002, RH8017-001, RH8018-001 (all changed) |

## What

The documentation rules split the declarations of one kind into a private and a non-private group (SHARED-DOC-002). A static constructor now always belongs to the private group, whichever type declares it: RH8018 (private constructors) checks it, and RH8017 (non-private constructors) never does. Until now, its group followed the default accessibility of the members of the type that declares it, so the static constructor of an interface was checked by RH8017 and that of a class, struct, record, or union by RH8018.

What decides is that the constructor declaration has the `static` modifier. Every other declaration keeps its group, a static method without an access modifier in an interface included.

SHARED-DOC-002 left the static constructor of an interface uncovered; that exception is removed. RH8017-001 and RH8018-001 also define a constructor declaration in the same words, as a constructor declared in the body of a type, and leave the kinds of containing declaration to SHARED-DOC-001. That covers a union as well, and writes down what the code already does.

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

### 2. A static constructor that C# rejects

Every constructor declaration with the `static` modifier follows change 1, also where C# rejects the declaration, so a declaration of this kind that RH8017 reported is now reported by RH8018. This appears only while the code is being written. An example is an access modifier, which C# does not allow here (CS0515):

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

### 3. The rule pages of RH8017 and RH8018

One sentence under *Description* changes on each page.

```text
before
RH8017: In a class, struct, or record, a constructor without an access modifier, including a static constructor, is private and handled by RH8018 instead.
RH8018: In a class, struct, or record, a constructor is private when it is declared `private` or has no access modifier, which includes a static constructor.
```

```text
after
RH8017: A constructor without an access modifier, including every static constructor, is private and handled by RH8018 instead.
RH8018: A constructor is private when it is declared `private` or has no access modifier, which includes every static constructor.
```

## Decisions

The maintainer answered both output questions of this change, each with option A. The answers were given in the chat of the session that implemented thoenissen/Reihitsu#1448, not on the issue.

### RH8018 reports every undocumented static constructor (maintainer, question 1: A)

The maintainer chose visible output changes 1 and 2 over keeping RH8017 for the static constructor of an interface and for one with an access modifier such as `public static C()`. A static method without an access modifier in an interface, such as `static void Run()`, stays with RH8020.

### The `static` modifier alone decides

The group of a static constructor depends neither on the type that declares it nor on any other modifier it has. A modifier that C# rejects gives the constructor no accessibility, so it does not give it another rule either.

### The ordering rules are not affected

SHARED-ORDACC-003 puts a static constructor into no accessibility group for the rules that order members. That stays as it is: an ordering rule can leave a member uncompared, while a documentation rule pair has to check every constructor by exactly one of its two rules.

### The rule pages say "every static constructor" (maintainer, question 2: A)

The maintainer chose the texts of visible output change 3 over leaving both pages unchanged. The pages limited the sentence to a class, struct, or record only because the static constructor of an interface was handled by the other rule. A user who gets RH8018 on such a constructor now finds the reason on the page.

## Alternatives considered

- **Keep the group derived from the default accessibility of the containing type's members** (question 1, B) — rejected by the maintainer: it checks one construct by two rules, although nothing about its visibility differs.
- **Check a static constructor by neither rule** — rejected: it would drop the diagnostic for the static constructors of classes, structs, records, and unions, which RH8018 reports today.
- **Leave the rule pages unchanged** (question 2, B) — rejected by the maintainer: the restriction to a class, struct, or record has lost its reason.
