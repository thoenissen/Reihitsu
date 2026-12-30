# Field groups are also separated by accessibility

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-022 |
| Depends on | [Blank lines between members, types, and switch sections, and behind the file header](blank-lines-members-types.md) |

## What

A field group is decided by the kind of a declaration and its accessibility (FMT-BLANK-022). The kinds stay the five there were: constants, static fields, instance fields, instance field-like events, and static field-like events. New is the accessibility: where two neighbouring declarations of one kind differ in it, they are of two groups, so one blank line stands between them (FMT-BLANK-021), as between two kinds.

Each of the six accessibilities — `public`, `internal`, `protected internal`, `protected`, `private protected`, and `private` — is its own group. A declaration without an accessibility modifier counts with the accessibility C# gives it, `private` in a class or struct and `public` in an interface, as the ordering rules count it (SHARED-ORDACC-001, SHARED-ORDACC-002). `readonly`, `volatile`, `new`, `required`, and every other modifier still start no group.

A gap between two fields of one kind and different accessibility is no longer a gap inside a group, so everything that holds between two groups holds there: an existing blank line is kept instead of removed, one is inserted behind a field with a comment in front of it as well, and in a gap that holds a directive it goes where FMT-BLANK-026 puts it. The formatter moves no declaration: a type whose accessibilities alternate gets a blank line at each change.

## Why

The formatter wrote `public` and `private` fields of one kind as one block, and removed a blank line the author had written between them. The change that introduced the field groups left open whether accessibility should separate them as well (thoenissen/Reihitsu#2362 took that up), and the maintainer decided that it does: the fields other code can reach are set apart from the type's own state. RH7110 already asks for the members of a type in the order of the six accessibilities, so each step of that order becomes one block per kind, where the declarations of that kind stand together.

No analyzer rule reports a missing blank line here. The formatter does more than the analyzers, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. One code fix changes with it (last item). No diagnostic and no rule page changes. In every block, *before* is the output of the formatter without this change.

### A change of accessibility between two fields of one kind

```csharp
class C
{
    public int A;

    private int _b;
    public static int S;
    private static int _t;
}
```

Before:

```csharp
class C
{
    public int A;
    private int _b;

    public static int S;
    private static int _t;
}
```

After:

```csharp
class C
{
    public int A;

    private int _b;

    public static int S;

    private static int _t;
}
```

### Constants and field-like events

```csharp
using System;

class C
{
    public const int Max = 1;
    private const int Min = 0;

    public event EventHandler Opened;
    private event EventHandler Closed;

    public static event EventHandler Started;
    private static event EventHandler Stopped;
}
```

Before: unchanged.

After:

```csharp
using System;

class C
{
    public const int Max = 1;

    private const int Min = 0;

    public event EventHandler Opened;

    private event EventHandler Closed;

    public static event EventHandler Started;

    private static event EventHandler Stopped;
}
```

### The six accessibilities

```csharp
class C
{
    public int A;
    internal int B;
    protected internal int D;
    internal protected int E;
    protected int F;
    private protected int G;
    private int _h;
}
```

Before: unchanged.

After:

```csharp
class C
{
    public int A;

    internal int B;

    protected internal int D;
    internal protected int E;

    protected int F;

    private protected int G;

    private int _h;
}
```

### A field without an accessibility modifier

```csharp
class C
{
    public int A;
    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;
    private static int _u;
}
```

Before: unchanged.

After:

```csharp
class C
{
    public int A;

    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;

    private static int _u;
}
```

### `readonly` and `volatile` start no group

```csharp
class C
{
    public readonly int A;
    public int B;
    private readonly int _c;
    private int _d;
    private volatile int _e;
}
```

Before: unchanged.

After:

```csharp
class C
{
    public readonly int A;
    public int B;

    private readonly int _c;
    private int _d;
    private volatile int _e;
}
```

### A comment in front of the first field, and directives in the gap

```csharp
class C
{
    // about A
    public int A;
    private int _b;
#if !NEVER
    public int D;
#endif
    private int _e;
#pragma warning disable CS0169
    public int F;
}
```

Before: unchanged.

After:

```csharp
class C
{
    // about A
    public int A;

    private int _b;

#if !NEVER
    public int D;
#endif

    private int _e;

#pragma warning disable CS0169
    public int F;
}
```

### The fields of a split declaration

The fields a split makes have the same accessibility and stay together. The author's blank line behind the last of them was removed when the next field was of the same kind; it now stays when that field has another accessibility:

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private int _first;
}
```

Before:

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;
    private int _first;
}
```

After:

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private int _first;
}
```

### Code fixes

The RH5404 fix lays out a type declaration around its members. The gap between two members that both keep their code stays without a blank line, but behind or in front of a member that cannot keep its code, the fix writes the blank line formatting the document writes (RH5404-003), so it now writes one there between two fields of different accessibility, and also between those of a nested type that cannot keep its code. It is the only fix that formats a node holding a gap between two fields and writes that gap back: the RH7101 fix writes back only the fields it splits, which are of one group, and one line break without a blank line towards a member on the declaration's line (RH7101-004). Every other fix that formats code formats a part of a member, a single member, or a type around a header or body it keeps as written.

RH5404 · Element must not be on a single line:

```csharp
class H { public int[] A = {
    1,
  2
}; private int _b;
  private int  _c;
}
```

Before:

```csharp
class H
{
    public int[] A = {
                         1,
                         2
                     };
    private int _b;
    private int  _c;
}
```

After:

```csharp
class H
{
    public int[] A = {
                         1,
                         2
                     };

    private int _b;
    private int  _c;
}
```

## Decisions

### Which fields a blank line separates

The maintainer answered the open points on 2026-12-30:

- **A change of accessibility starts a new group.** A gap with a comment or a directive between two such fields is laid out as between two kinds.
- **All five kinds are split:** constants, static fields, instance fields, instance field-like events, and static field-like events.
- **Each of the six accessibilities is its own group,** `protected internal` and `private protected` included.
- **A declaration without an accessibility modifier** counts with the accessibility C# gives it: `private` in a class or struct, `public` in an interface.
- **`readonly` starts no group,** nor does any other modifier.

This replaces the part of the earlier decision under which accessibility started no group; the rest of that decision stands.

The split declaration and the RH5404 fix follow from these answers through requirements that do not change. The fields of a split declaration are read as written after the split, and the gap behind them is decided like any other gap between two fields (FMT-BLANK-022). The RH5404 fix gives a member that cannot keep its code, and the gaps around it, the layout formatting the document gives (RH5404-003).

### One statement of the accessibility

FMT-BLANK-022 refers to SHARED-ORDACC-001 and SHARED-ORDACC-002 for the accessibility of a declaration instead of stating it again. RH7110 and the formatter then agree on which fields have the same accessibility, and the fields of one kind in RH7110's order form one block per accessibility.

## Alternatives considered

- **Groups by kind only, as before** — rejected: the maintainer decided that a change of accessibility separates two fields.
- **Only some kinds split by accessibility**, without the events, or without the events and the constants — rejected: the maintainer decided one rule for all five kinds.
- **Four groups, with `protected internal` counted as `internal` and `private protected` as `protected`, or two, with `private` on one side and the other five on the other** — rejected: the maintainer decided that each of the six is its own group.
- **The written modifier decides, so a field without one is a group of its own** — rejected: `int _b;` and `private int _c;` are equally private.
- **`readonly` as a group within each accessibility** — rejected: it leaves many groups of a single field.
- **Keep the author's blank line at a change of accessibility and insert none** — rejected: the formatter decides the gaps between members itself (`sdd/policy.md`, *Formatter completeness*).
