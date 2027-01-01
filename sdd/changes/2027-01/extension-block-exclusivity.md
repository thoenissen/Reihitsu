# Types with extension blocks should only expose extensions

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | new spec: RH2112 (RH2112-001, RH2112-002, RH2112-003, RH2112-004, RH2112-005, RH2112-006) |

## What

A new rule, **RH2112**, reports the members that stand next to a C# 14 extension block (`extension(string value) { ... }`), can be used by code outside the class, and are not extensions themselves. It is in the Design category, a warning, on by default, and has no code fix.

In a class that declares at least one extension block, it reports:

- every `public` or `internal` constant, field, property, event, and ordinary method (RH2112-001);
- every `public`, `internal`, or `protected internal` nested `static` class (RH2112-005).

It does not report members that code outside the class cannot use and static constructors (RH2112-003), classic extension methods (RH2112-004), or any other nested type (RH2112-005). The class is judged over all its parts (RH2112-002). Each declaration gets one diagnostic, on its name (RH2112-006).

The specs of RH2005 and RH2101 name RH2112 as a neighbor in their non-goals. No requirement of theirs changes, and neither does any formatter output or code fix.

## Why

A class that holds extension blocks is there to offer extensions. Until now no rule looked at what else it offers: a public helper method or constant next to a block was accepted, although callers of the extensions never write the class's name and so do not find it there. thoenissen/Reihitsu#2026 asked whether such a class should hold extension blocks only. The maintainer decided on the purpose instead: what the class offers to other code consists of extensions, and what supports them in private may stay.

## Visible output changes

"Before" is today's output on `main`. The message of every new diagnostic is `Types with extension blocks should only expose extensions.`

### 1. RH2112 — members next to an extension block

Input:

```csharp
public static class Extensions
{
    private const int Limit = 10;

    public const int Maximum = 100;

    public static int Count;

    extension(string value)
    {
        public bool IsShort => value.Length < Limit;
    }

    public static string Trimmed(this string value)
    {
        return Cut(value.Trim());
    }

    internal static string Joined(string first, string second)
    {
        return first + second;
    }

    private static string Cut(string value)
    {
        return value.Substring(0, Limit);
    }
}
```

Before: RH2005 reports `Count`; no rule reports that the other members stand next to an extension block.

After: `Count` has both diagnostics, and no code fix is offered for RH2112.

```csharp
public static class Extensions
{
    private const int Limit = 10;

    public const int {|RH2112:Maximum|} = 100;

    public static int {|RH2112:Count|};

    extension(string value)
    {
        public bool IsShort => value.Length < Limit;
    }

    public static string Trimmed(this string value)
    {
        return Cut(value.Trim());
    }

    internal static string {|RH2112:Joined|}(string first, string second)
    {
        return first + second;
    }

    private static string Cut(string value)
    {
        return value.Substring(0, Limit);
    }
}
```

### 2. RH2112 — nested types next to an extension block

Input:

```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    public static class Limits
    {
        public const int Short = 10;
    }

    private static class Cache
    {
    }

    internal enum Mode
    {
        None
    }
}
```

Before: RH2107 reports `Mode`; no nested-type rule reports `Limits` or `Cache`.

After: `Limits` is reported. `Mode` keeps its one diagnostic, RH2107's.

```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    public static class {|RH2112:Limits|}
    {
        public const int Short = 10;
    }

    private static class Cache
    {
    }

    internal enum Mode
    {
        None
    }
}
```

### 3. RH2112 — a nested `static` class with a form of `protected`

Input:

```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    protected internal static class Helper
    {
    }

    protected static class Limits
    {
    }

    private protected static class Cache
    {
    }
}
```

Before: no nested-type rule reports any of the three.

After: only `Helper` is reported.

```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    protected internal static class {|RH2112:Helper|}
    {
    }

    protected static class Limits
    {
    }

    private protected static class Cache
    {
    }
}
```

### 4. RH2112 — an extension block in another part of the class

Input:

```csharp
public static partial class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }
}

public static partial class Extensions
{
    public static int First, Second;
}
```

Before: RH2005 reports the field declaration, on `First`.

After: RH2112 reports it as well, once, on `First`, also when the parts are in different files.

```csharp
public static partial class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }
}

public static partial class Extensions
{
    public static int {|RH2112:First|}, Second;
}
```

### 5. Unchanged — a class without an extension block

```csharp
public static class Extensions
{
    public const int Limit = 10;

    public static bool IsShort(this string value)
    {
        return value.Length < Limit;
    }
}
```

Before and after: not reported.

### 6. Rule page

A new page, `documentation/rules/RH2112.md`, describes the rule and how to fix what it reports: make the member `private`, make a method or property an extension, or move the member to another class.

## Decisions

### What the class offers decides, not what it contains

Maintainer's decision. Public and internal members are reported, and private ones are not. What decides is whether code outside the class can use the member. An extension block cannot hold a constant or a field, so what the extensions need has to stand next to the block.

### A public field is reported also where RH2005 reports it

Maintainer's decision. In general, this rule does not repeat what another rule reports; a public field is the one exception and gets both diagnostics. Making it `private`, as RH2005's code fix does, clears both.

### A classic extension method is an extension

Maintainer's decision. A method with a `this` parameter is not reported, whatever its accessibility.

### Of the nested types, only a static class is reported

Maintainer's decision. Every other nested type has a rule of its own that reports it. RH2101 leaves a nested `static` class alone, so a `public` or `internal` one is reported here.

### Of the forms of `protected`, only `protected internal` is reported

This follows from the maintainer's decision on what the class offers; the maintainer was not asked about these accessibilities separately. In a class that can hold an extension block, only a nested type can have them. The whole project can use a `protected internal` class, so it is part of what the class offers. `protected` and `private protected` open a class only to derived classes, and no class can derive from a `static` class, so no code outside the class can use it (CS0122).

### One diagnostic per declaration, over all parts of the class

Maintainer's decision. The diagnostic stands on the name of the member that has to change; a declaration with several names is reported once, on the first. An extension block in one part of a `partial` class counts for the members of every part.

### Title and message

Maintainer's decision: `Types with extension blocks should only expose extensions.`

### No code fix

Making a member `private` breaks the code outside the class that uses it, and moving it changes the name that code writes. Making it an extension is possible only for a method or property, and needs a type it belongs to. Which of the three is right, and where the member goes, is the author's choice, so no fix could be offered comprehensively (`sdd/policy.md`, *Code-fix coverage*).

## Alternatives considered

- **Report every member next to an extension block, private ones included** — rejected: a private constant or helper supports the extensions and offers nothing to other code, and a constant could only move to another class as a more widely accessible one.
- **Report only classic extension methods next to an extension block** — rejected: they are extensions, and ordinary logic would stay unreported.
- **Report every nested type** — rejected: the nested-type rules already report all but `static` classes.
- **Report every nested `static` class that is not `private`** — rejected: it would report `protected` and `private protected` classes, which offer nothing to other code.
- **Report only `public` and `internal` nested `static` classes** — rejected: a `protected internal` class, which the whole project can use, would stay unreported.
- **One diagnostic on the class** — rejected: it does not show what has to move, and one member could not be suppressed on its own.
- **Judge each part of a `partial` class on its own** — rejected: splitting a file would clear the diagnostic.
- **An order between extension blocks and other members** — rejected: it says nothing about what the class offers.
