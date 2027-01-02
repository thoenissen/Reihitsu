# RH5126 and RH5127: the arguments of an attribute start on the line of the opening parenthesis and are on one line or one per line

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | the new specs RH5126 and RH5127; FMT-BREAK-012 and FMT-BREAK-061 (their `Why` names the new rules, no output change) |

## What

Two new layout rules for the argument list of an attribute, both warnings that are enabled by default and both with a code fix that supports Fix All:

- **RH5126 — The first attribute argument should be on the same line as the opening parenthesis** reports a first argument below the opening parenthesis, as RH5101 does for a call.
- **RH5127 — Attribute arguments should either all be on one line or each on its own line** reports a list that spans several lines and in which two neighbouring arguments share a line, as RH5102 does for a call, and in addition an argument behind the last line of a multi-line argument.

Either fix lays out the whole list as the formatter does and keeps the code of each argument.

## Why

The formatter already lays out the argument list of an attribute this way (FMT-BREAK-012, FMT-BREAK-013), but no rule reported a list that departs from it, so code that is not run through the formatter could keep it. RH5101 and RH5102 name the argument lists of calls and object creations. An attribute argument list is a different construct, so the maintainer decided not to widen them but to add rules of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). RH5118, RH5124, and RH5125 already cover its parentheses and its commas.

## Visible output changes

Before this change, neither rule exists: none of the marked places below is reported by them. Each *after* of a fix is the result of one application per list. The formatter's output does not change.

### RH5126 — which first arguments are reported

```csharp
using System;

class C
{
    [A(
        {|RH5126:1|})]
    void M1()
    {
    }

    [A(
        {|RH5126:P = 1|})]
    void M2()
    {
    }

    [A(
        {|RH5126:1|},
        2)]
    void M3()
    {
    }

    [A(1,
       2)]
    void M4()
    {
    }

    [A(
      )]
    void M5()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

The same holds for an attribute on every other target, such as an assembly, a type, a parameter, or a lambda.

### RH5127 — which lists are reported

```csharp
using System;

class C
{
    [A{|RH5127:(1, 2,
       3)|}]
    void M1()
    {
    }

    [A{|RH5127:(
        {|RH5126:1|}, 2,
        3)|}]
    void M2()
    {
    }

    [A{|RH5127:(1, new[]
       {
           2,
           3
       })|}]
    void M3()
    {
    }

    [A{|RH5127:(new[]
       {
           1,
           2
       }, 3)|}]
    void M4()
    {
    }

    [A{|RH5127:("""
       a
       """, 1)|}]
    void M5()
    {
    }

    [A{|RH5127:(int
           .MaxValue, 1)|}]
    void M6()
    {
    }

    [A(1, 2, 3)]
    void M7()
    {
    }

    [A(1,
       2,
       3)]
    void M8()
    {
    }

    [A(
        {|RH5126:1|}, 2)]
    void M9()
    {
    }

    [A(1
       , 2)]
    void M10()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

The comma of the last list is RH5125's.

### RH5126 and RH5127 — a comment or a directive behind the opening parenthesis

```csharp
using System;

class C
{
    [A( // c
        1)]
    void M1()
    {
    }

    [A( // c
        1, 2)]
    void M2()
    {
    }

    [A(
#pragma warning disable CS0168
        1, 2)]
    void M3()
    {
    }

    [A{|RH5127:( // c
        1, 2,
        3)|}]
    void M4()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

RH5126 reports none of these lists, and RH5127 only the last one, which has a line break between its arguments. RH5038 reports the comments.

### RH5126 and RH5127 — a file with a syntax error

Neither rule reports anything while the file holds a syntax error, wherever the error is:

```csharp
using System;

class C
{
    int _broken = ;

    [A(
        1, 2,
        3)]
    void M1()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

### RH5126 and RH5127 — what the fix writes

Input:

```csharp
using System;

class C
{
    [A(
        {|RH5126:1+2|})]
    void M1()
    {
    }

    [A(
        {|RH5126:1|}, 2)]
    void M2()
    {
    }

    [A{|RH5127:(
        {|RH5126:1|}, 1+2,
        P = 3
      )|}]
    void M3()
    {
    }

    [A{|RH5127:(new[]
       {
           1+2,
           3
       }, 4)|}]
    void M4()
    {
    }

    [A{|RH5127:(int
           .MaxValue, 1)|}]
    void M5()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

After:

```csharp
using System;

class C
{
    [A(1+2)]
    void M1()
    {
    }

    [A(1, 2)]
    void M2()
    {
    }

    [A(1,
       1+2,
       P = 3)]
    void M3()
    {
    }

    [A(new[]
       {
           1+2,
           3
       },
       4)]
    void M4()
    {
    }

    [A(int.MaxValue, 1)]
    void M5()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

Both fixes give the same result for the third list. The code inside an argument stays as written, apart from a line break that formatting joins, as in the last list. An argument that would land left of its line when moved as one piece is formatted instead, as behind the fixes of RH5102, RH5118, and RH5125. Input:

```csharp
using System;

class C
{
    [A{|RH5127:(1, new[]
    {
        1+2,
        3
    })|}]
    void M1()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

After:

```csharp
using System;

class C
{
    [A(1,
       new[]
       {
           1 + 2,
           3
       })]
    void M1()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

In the header of a `for` statement and in a tuple, where an attribute can stand on a lambda, the list stands on one line, as behind the RH5118 and RH5125 fixes.

### RH5126 and RH5127 — a comment in the list

A comment or a directive between the arguments withholds the fix. Each of these is reported, before and after:

```csharp
using System;

class C
{
    [A(
        {|RH5126:1|}, // one
        2)]
    void M1()
    {
    }

    [A{|RH5127:(1, 2,
#pragma warning disable CS0168
       3)|}]
    void M2()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

One inside an argument does not. Input:

```csharp
using System;

class C
{
    [A(
        {|RH5126:new[]
        {
            1, // one
            2
        }|})]
    void M1()
    {
    }

    [A{|RH5127:(new[]
       {
           1, // one
           2
       }, 3)|}]
    void M2()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

After:

```csharp
using System;

class C
{
    [A(new[]
       {
           1, // one
           2
       })]
    void M1()
    {
    }

    [A(new[]
       {
           1, // one
           2
       },
       3)]
    void M2()
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A(params object[] values) : Attribute
{
    public int P { get; set; }
}
```

### Texts

| Text | Before | After |
|---|---|---|
| RH5126 title and message | none | `The first attribute argument should be on the same line as the opening parenthesis` |
| RH5126 code fix | none | `Move the first argument to the same line` |
| RH5127 title and message | none | `Attribute arguments should either all be on one line or each on its own line` |
| RH5127 code fix | none | `Place each argument on its own line` |

Both rules get a rule page and a row in the package's rule table.

## Decisions

### Two rules

The maintainer decided that the first argument and the lines of the arguments get a rule each, as calls have with RH5101 and RH5102 and parameters with RH5108 and RH5109: each rule can be turned off alone. RH5126 reports the first argument, RH5127 the whole list, and a list that breaks both gets both diagnostics; either fix writes the same code.

### An argument behind the last line of a multi-line argument is reported

The maintainer decided that RH5127 reports a multi-line list whenever two neighbouring arguments share a line, also the last line of the one in front: in `}, 3)`, the `3` is neither on one line with the whole list nor on a line of its own, and the formatter moves it. RH5102 reports two arguments that start on one line only, so a call with that layout stays unreported. A list whose only flaw is a comma that starts a line stays RH5125's.

It follows from that answer that `[A(int⏎.MaxValue, 1)]` is reported, whose line break the fix joins: `1` shares a line with the end of the argument in front of it, and the formatter changes the list.

### One change for both rules

The rules share their cause, their fix, and most boundaries, so one change doc covers both.

## Alternatives considered

- **Widen RH5101 and RH5102 to attribute argument lists** — rejected by the maintainer: a different construct gets its own rule (P11).
- **One rule for both mistakes, reported on the whole list** — rejected by the maintainer: a project could not turn one half off alone, and attributes would differ from calls and parameters.
- **Report two arguments only when they start on the same line, as RH5102 does** — rejected by the maintainer: `}, 3)` would stay unreported although it is no layout the rule's title allows.
- **Report the column of a wrapped attribute argument as well** — not part of this change: it is another mistake, which RH5203 reports for a call in a rule of its own.
