# An indexer's wrapped parameter list is joined onto one line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-058 (new), FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-024, FMT-PIPE-014, SHARED-DIAG-010, RH5419-003 |

## What

The line-break phase now joins an indexer's bracketed parameter list onto one line when its `[` and its `]` are on different lines (FMT-BREAK-058): when two of its parameters start on different lines, and also when every parameter starts on the line of the `[` and a line break stands behind the `[`, in front of the `]`, or inside a parameter. This applies to every indexer: one with an expression body, one with an accessor list, an interface or abstract indexer, an indexer in an extension block, both parts of a partial indexer, and an explicit interface implementation. Before this change, such a list got one parameter per line, as a method's parameter list does (FMT-BREAK-011, FMT-BREAK-012).

Two conditions keep the list on several lines, with one parameter per line as before:

- a parameter that spans several lines, judged on the parameter as the line-break phase leaves it: a line break inside it that the phase joins does not count — not only the wraps of FMT-BREAK-015 and FMT-BREAK-016, but also, for example, a member-access link (`byte⏎.MaxValue`) or the line break behind the parameter's attribute lists — and a line break the phase keeps does, so the list is decided in one pass;
- a comment, a directive, or disabled text anywhere between the list's `[` and `]`. A comment in front of the `[`, such as `this /* c */ [`, is outside the list and does not count.

Every other parameter list keeps its layout. That covers methods, constructors, operators, delegates, local functions, records, unions, anonymous methods, and lambdas. FMT-PIPE-014 now names the indexer join as a choice of its own inside the parameter-list family, like the join of a function-pointer parameter list (FMT-BREAK-014).

RH5419 reports the same indexers as before. Formatting now clears its diagnostic for every expression-bodied indexer whose list holds no comment, no directive, and no parameter that spans lines. The RH5419 exception in SHARED-DIAG-010 narrows to the lists the formatter keeps. RH5419's own requirements and its fix do not change; only the reasoning of RH5419-003 and the spec's non-goal now point at FMT-BREAK-058. The fix keeps joining more than the formatter: a list that a parameter spanning lines only through line breaks in trivia keeps on several lines, such as `int this[int a,⏎int b = 1 +⏎2]`, is joined by the fix, the parameter included, and kept on several lines by the formatter. Where the parameter spans lines through a literal, such as a multi-line raw string, the fix stays withheld (RH5419-004).

## Why

thoenissen/Reihitsu#1889 found that RH5419 asks for an expression-bodied indexer on one line, its parameter list included, while the formatter kept a wrapped list one parameter per line. A `reihitsu-format` run therefore left the diagnostic on its own output, and SHARED-DIAG-010 had to record an exception for it. thoenissen/Reihitsu#2123 asked the same for indexers with an accessor list and asked whether methods follow.

An indexer's signature is short and reads like the index it takes. The formatter already always joins the index list of an element access (`m[1,⏎2]`, FMT-BREAK-014). The maintainer decided that every indexer gets its parameter list on one line, whatever its body, while methods keep one parameter per line.

## Visible output changes

Every *before* below is the output of `main` at 8756aec, produced with `scripts/format.sh` or `scripts/apply-fix.sh`; the two sections on parameters that span lines and on extension-block and partial indexers were produced at 7b3b9a2, whose production code is `main`'s, and RH5404's at `main` 6e1f798. Every *after* is derived from the requirement; it is not built yet. Each *after* was checked to compile and to be left unchanged by today's formatter.

### Formatter — wrapped indexer parameter lists are joined

Input:

```csharp
interface I
{
    int this[int a,
             int b] { get; }

    int this[long a,

             long b] { get; set; }

    void M(int a,
           int b);
}

class C : I
{
    int this[byte a
             , byte b] => a;

    int this[
        short a,
        short b
        ]
    {
        get => a;
        set
        {
        }
    }

    int I.this[int a,
               int b] => a;

    int I.this[long a,
               long b]
    {
        get => 1;
        set
        {
        }
    }

    void M(int a,
           int b)
    {
    }

    void I.M(int a, int b)
    {
    }
}
```

Before:

```csharp
interface I
{
    int this[int a,
             int b] { get; }

    int this[long a,

             long b] { get; set; }

    void M(int a,
           int b);
}

class C : I
{
    int this[byte a,
             byte b] => a;

    int this[short a,
             short b]
    {
        get => a;
        set
        {
        }
    }

    int I.this[int a,
               int b] => a;

    int I.this[long a,
               long b]
    {
        get => 1;
        set
        {
        }
    }

    void M(int a,
           int b)
    {
    }

    void I.M(int a, int b)
    {
    }
}
```

After:

```csharp
interface I
{
    int this[int a, int b] { get; }

    int this[long a, long b] { get; set; }

    void M(int a,
           int b);
}

class C : I
{
    int this[byte a, byte b] => a;

    int this[short a, short b]
    {
        get => a;
        set
        {
        }
    }

    int I.this[int a, int b] => a;

    int I.this[long a, long b]
    {
        get => 1;
        set
        {
        }
    }

    void M(int a,
           int b)
    {
    }

    void I.M(int a, int b)
    {
    }
}
```

### Formatter — what keeps a list on several lines, and what does not

Input:

```csharp
class C
{
    int this[int a,
             string s = """
                 x
                 """] => a;

    int this[long a, // a
             long b] => 1;

    int this[short a /* a */,
             short b] => 1;

    int this[byte a,
#if DEBUG
             byte b
#else
             int b
#endif
             ] => 1;

    int this[uint
                 a,
             uint b = 1] => 1;

    int this /* c */ [ulong a,
                      ulong b] => 1;
}
```

Before:

```csharp
class C
{
    int this[int a,
             string s = """
                        x
                        """] => a;

    int this[long a, // a
             long b] => 1;

    int this[short a /* a */,
             short b] => 1;

    int this[byte a,
#if DEBUG
             byte b
#else
             int b
#endif
             ] => 1;

    int this[uint a,
             uint b = 1] => 1;

    int this /* c */ [ulong a,
                      ulong b] => 1;
}
```

After — the first four indexers are unchanged; the last two are joined:

```csharp
class C
{
    int this[int a,
             string s = """
                        x
                        """] => a;

    int this[long a, // a
             long b] => 1;

    int this[short a /* a */,
             short b] => 1;

    int this[byte a,
#if DEBUG
             byte b
#else
             int b
#endif
             ] => 1;

    int this[uint a, uint b = 1] => 1;

    int this /* c */ [ulong a, ulong b] => 1;
}
```

### Formatter — a line break inside a parameter that the phase joins does not keep the list split

Input:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[byte a, byte b = byte
                 .MaxValue] => 1;

    int this[[A]
             ushort a, ushort b] => 1;

    int this[sbyte a, [A]
                 [B]
                 int b] => 1;

    int this[decimal a, int b = 1, int c = int
                 .MaxValue] => 1;

    int this[short a, short b = 1 +
                 2] => 1;

    int this[long a, (int X,
                      int Y) b] => 1;

    int this[uint a, [A,
                      B] uint b] => 1;
}
```

Before:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[byte a,
             byte b = byte.MaxValue] => 1;

    int this[[A] ushort a,
             ushort b] => 1;

    int this[sbyte a,
             [A, B] int b] => 1;

    int this[decimal a,
             int b = 1,
             int c = int.MaxValue] => 1;

    int this[short a,
             short b = 1
                       + 2] => 1;

    int this[long a,
             (int X,
              int Y) b] => 1;

    int this[uint a,
             [A,
              B] uint b] => 1;
}
```

After — the first four lists are joined in one pass; the last three, whose parameter still spans lines, are unchanged:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[byte a, byte b = byte.MaxValue] => 1;

    int this[[A] ushort a, ushort b] => 1;

    int this[sbyte a, [A, B] int b] => 1;

    int this[decimal a, int b = 1, int c = int.MaxValue] => 1;

    int this[short a,
             short b = 1
                       + 2] => 1;

    int this[long a,
             (int X,
              int Y) b] => 1;

    int this[uint a,
             [A,
              B] uint b] => 1;
}
```

### Formatter — indexers of an extension block and partial indexers

Input (C# 15), also the output before — today's formatter leaves it unchanged:

```csharp
static class E
{
    extension(string s)
    {
        public int this[int a,
                        int b] => a;
    }
}

partial class P
{
    public partial int this[int a,
                            int b] { get; }

    public partial int this[int a,
                            int b] => a;
}
```

After:

```csharp
static class E
{
    extension(string s)
    {
        public int this[int a, int b] => a;
    }
}

partial class P
{
    public partial int this[int a, int b] { get; }

    public partial int this[int a, int b] => a;
}
```

### Code fixes

A code fix that formats a whole indexer, or a node that holds one, through the formatter now joins the indexer's wrapped parameter list. Every code fix that calls the formatter was checked for the node it formats, and the candidates were run with `scripts/apply-fix.sh` on an indexer whose list was written with a leading comma, which today's formatter moves. These three fixes reformat that list today, so their results change:

RH5417, on an accessor of an indexer. Input:

```csharp
class C
{
    int this[int a,
             int b]
    {
        get { return a; }
        set
        {
        }
    }
}
```

Before:

```csharp
class C
{
    int this[int a,
             int b]
    {
        get
        {
            return a;
        }
        set
        {
        }
    }
}
```

After:

```csharp
class C
{
    int this[int a, int b]
    {
        get
        {
            return a;
        }
        set
        {
        }
    }
}
```

RH5110, on a generic type that declares an indexer. The fix formats the whole type. Input:

```csharp
class C<T> where T : class
{
    int this[int a,
             int b] => a;
}
```

Before:

```csharp
class C<T>
    where T : class
{
    int this[int a,
             int b] => a;
}
```

After:

```csharp
class C<T>
    where T : class
{
    int this[int a, int b] => a;
}
```

RH5404, on a type whose `{` shares its line with its first member, an indexer. The fix formats the whole type (RH5404-003). Input:

```csharp
class C
{ int this[int a,
           int b] => a;
}
```

Before:

```csharp
class C
{
    int this[int a,
             int b] => a;
}
```

After:

```csharp
class C
{
    int this[int a, int b] => a;
}
```

These fixes keep the indexer's list as written and do not change: RH3210 (it takes only the formatter's body, SHARED-GETONLY-005), RH5515 and RH5516 (indexer attribute lists), RH5530 (accessor attribute lists), and RH5505 and RH5521 (attribute lists of the type that holds the indexer). RH5419's result does not change: its fix already joins the list. RH5408 and RH5113 do not report the wrapped indexers that were tried.

### Diagnostics and rule pages

No diagnostic changes: RH5419 reports the same indexers, and the parameter-list layout rules RH5105 to RH5109 do not check an indexer's bracketed list. No rule page changes.

## Decisions

### Which declarations are joined

The maintainer chose option A of the run's first question: every indexer joins a wrapped parameter list, whether it has an expression body or an accessor list. Methods and every other parameter list stay one parameter per line. A list that holds a comment, a directive, or disabled text stays as it is laid out today.

### A parameter that spans lines

The maintainer chose option A of the run's second question: a list with a parameter that spans lines keeps one parameter per line. FMT-BREAK-014 draws the same boundary for the index list of an element access and for type argument lists.

A parameter spans lines when it still does once the line-break phase has joined every gap inside it that the phase joins, not only the wraps of FMT-BREAK-015 and FMT-BREAK-016. Judging it after those two alone would keep `int this[byte a, byte b = byte⏎.MaxValue]` split on the first pass, with the parameter joined, and join the list on the second, which FMT-PIPE-004 forbids. The one-pass judgment is the only stable reading of the maintainer's answer, and it is the one the index-list join already makes in the code.

The maintainer confirmed this reading as option A of the run's third question: a parameter counts as spanning lines only if it still does after the formatter's own joins, so the list is decided in one pass.

### Code fixes that format an indexer

The maintainer chose option A of the run's fourth question: the results of RH5417 and RH5110 join a wrapped indexer parameter list as the formatter does, as *Code fixes* under *Visible output changes* shows. Both fixes format the indexer, or the type that holds it, through the formatter, so they follow FMT-BREAK-058 without a change of their own. RH5404's fix, found later, formats the whole type it reports through the formatter in the same way (RH5404-003), so its result joins the list for the same reason.

### A comment, a directive, or disabled text inside the list is not declared unsupported

The maintainer chose option A of the run's fifth question: a comment, a directive, or disabled text inside a wrapped indexer parameter list stays a supported input. The formatter leaves such a list as written, with the layout `main` gives it, and the run declares no shape unsupported, so this change doc has no `Special cases` section.

### The guard covers the whole list

A comment, a directive, or disabled text anywhere between the `[` and the `]` keeps the whole list from being joined. It does so even in a gap the join would not cross, such as a block comment in front of a comma on a parameter's own line. FMT-BREAK-014 applies this cheap check to an index list, and RH5419-004 applies it to the same brackets to decide whether its fix is offered. Using the same check means the formatter and RH5419's fix agree on which lists a comment, a directive, or disabled text keeps from being joined. They do not agree on every list that a parameter spanning lines keeps on several lines: where the parameter spans lines only through line breaks in trivia, RH5419's fix, unchanged, joins the list with the parameter onto one line (RH5419-003), and the formatter keeps it split; where a literal inside the parameter spans lines, the fix is withheld (RH5419-004). That disagreement leaves no diagnostic behind, because the fix's result is one line, which the formatter keeps; this run does not change the fix. A list the guard refuses keeps the layout `main` gives it, so its output does not change.

### RH5419 keeps reporting the lists the formatter keeps

RH5419 still reports an expression-bodied indexer whose list a comment, a directive, or a parameter that spans lines keeps on several lines (RH5419-001). Its fix stays as it is: withheld where a comment, a directive, or disabled text stands inside the list, or where a parameter spans lines through a literal (RH5419-004), and offered where a parameter that spans lines only through line breaks in trivia keeps the list split, joining the list and the parameter (RH5419-003). SHARED-DIAG-010 keeps an RH5419 exception for these lists only. thoenissen/Reihitsu#1889 expected the exception to go away completely, which would mean no longer reporting these lists. That changes a diagnostic nobody asked for, so the run adjusts that goal: the exception narrows.

## Alternatives considered

- **Only expression-bodied indexers join** (thoenissen/Reihitsu#1889 alone) — rejected by the maintainer: an indexer with an accessor list would keep a layout that the same signature loses behind `=>`.
- **Every parameter list joins, methods included** — rejected by the maintainer: it changes every wrapped parameter list in every file for a request about indexers.
- **No formatter change; only RH5419's fix joins** — rejected by the maintainer: the diagnostic would keep surviving formatting.
- **A list with a parameter that spans lines joins too**, with the remaining lines of the parameter aligned on the joined line — rejected by the maintainer: it continues the list on a line that the multi-line parameter has already broken (FMT-BREAK-013).
- **RH5419's fix stops joining a list that a parameter spanning lines through line breaks in trivia keeps split**, so the fix and the formatter draw the same boundary — not taken in this run: it withholds a fix that is offered today and changes RH5419-003 and RH5419-004, and neither issue asks for it. It is left to a follow-up that lets the fix delegate the join to the formatter.
- **A guard per gap instead of for the whole list** — rejected: it would join lists that RH5419-004 withholds its fix for, so the formatter and the fix would disagree on the same brackets, and it is not the check FMT-BREAK-014 uses.
