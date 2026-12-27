# Comment rules anchor on a chain's first link, and a construct owns only what stands between its delimiters

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-COMMENT-009 (changed: a comment before a link of a chain is valid once any link stands in front of it, a call or not; the exclusions are decided), SHARED-COMMENT-007 (changed: `is` and `as` never count as binary operators; the exclusion is decided), SHARED-COMMENT-006 (changed: a nested construct owns only the comments between its delimiters; the exclusions are decided), SHARED-COMMENT-004 and SHARED-COMMENT-008 (text unchanged; they reach further or less far with the three above), RH5049-001 (changed: a comment behind every form of `is` and `as` is reported), FMT-BREAK-015 (changed: the line breaks in front of a construct's opening delimiter are joined), FMT-BREAK-046 (changed: inside a list element, the opening brace of an array initializer on one line joins the line in front of it), FMT-BREAK-063 (changed: it names that join), FMT-PIPE-024 (changed: the list-element fact follows the narrower boundary), FMT-INDENT-013 (clarified: it states its own, wider boundary; the output does not change), FMT-UNSUP-011 (clarified: it names `is` and `as` itself; the inputs it refuses do not change) |

## What

**Region rules, chains** (SHARED-COMMENT-009). Inside a region, a comment directly before a link of a member-access chain is not reported once the chain has an anchor: at least one link in front of the comment, a call or not. A link operator is `.`, `?.`, `!.`, `!?.`, or `->`. An element access, plain or conditional, and a postfix `++` or `--` are no links. The dots of a dotted name in an expression are links whether the name denotes a namespace, a type, or a value; those of a name where only a type can stand, or of a name anywhere in a pattern, are none. A comment before the first link is reported. Before, only a comment before an invoked link behind another invoked link was specified as valid.

**Region rules and RH5049, `is` and `as`** (SHARED-COMMENT-007, RH5049-001). `is` and `as` do not count as binary operators in any form. The region rules report a comment directly before them, and RH5049 reports one directly behind them. Before, the `is` of a type test and `as` counted, the `is` of a pattern did not, and an `is` in front of a constant's name was unspecified.

**Region rules, nested constructs** (SHARED-COMMENT-006). A nested construct that lays out its own lines keeps a comment valid only between its opening and its closing delimiter, wherever the comment stands there; a query keeps the comments in its clauses behind the first `from` clause valid. Every comment in front of the opening delimiter or behind the closing one is reported. Before, every token of the construct's syntax kept the comment in front of it valid, such as `switch`, the opening brace, or a pattern's name.

**Formatter** (FMT-BREAK-015, FMT-BREAK-046). The formatter joins the line breaks inside a list element with the same boundary: a line inside an element that starts in front of a nested construct's opening delimiter is joined like every other line inside the element, a `switch` behind a string over several lines included. A brace that another requirement places on a line of its own keeps it. The opening brace of an array initializer is decided together with its other lines: on one line, judged on the lines the other joins leave, the brace is joined; on several lines, it starts its own line.

**Formatter, node-level entry points** (FMT-PIPE-024). A code fix that formats a node in front of a construct's opening delimiter, or the construct itself, inside a list element gets the same joins as formatting the document.

The region rules are RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, and RH5047; the list is complete.

## Why

The exemption for a chain exists so that a comment does not separate a chain from its anchor, the link its other links align with. Any link is an anchor, and an element access or a `++` is part of the element in front of it. The analyzer counted calls, every conditional access, and every postfix operator instead, so comments in like positions got different verdicts.

Whether a name behind `is` denotes a type or a constant is not visible in the syntax, so `o is Color.Red` was treated as a type test and `o is null` as a pattern. One verdict for every `is` and `as` removes the difference and keeps the rules syntax-only.

A construct lays out the lines between its delimiters. What stands in front of them is an ordinary part of the element, and a comment there splits the element as a comment in front of any other operand does. The formatter's join read the same table, so it left line breaks there that structure nothing.

## Visible output changes

Each comment stands inside an argument list and is shown with RH5038. The other region rules give the same verdict for a comment in the same place inside their region. Each *before* is today's output from `scripts/apply-fix.sh --diagnostics-only` or `scripts/format.sh`, and each *after* was checked on the change applied to a copy of the repository.

### 1 · Region rules — a comment inside a chain

The first five comments are no longer reported, and the last five are new reports.

```csharp
// before
class P
{
    public int Q;

    public P Next;

    public P B() => this;

    public P this[int index] => this;
}

class C
{
    object Use(params object[] values) => values;

    void M(P a)
    {
        Use(a.B()
            {|RH5038:// name|}
            .Next);
        Use(a.Next
            {|RH5038:// call|}
            .B());
        Use(a.B()
            {|RH5038:// null-forgiving|}
            !?.B());
        Use(a.B().Q++
            {|RH5038:// text|}
            .ToString());
        Use(System.Math
            {|RH5038:// type prefix|}
            .Abs(1));
        Use(a.B()
            // index
            ?[0]);
        Use(a?[0]
            // link
            ?.B());
        Use(a?[0]
            // link
            .B());
        Use(a.B().Q
            // increment
            ++.ToString());
        Use(a.B()!
            // inside the operator
            ?.B());
    }
}
```

```csharp
// after
class P
{
    public int Q;

    public P Next;

    public P B() => this;

    public P this[int index] => this;
}

class C
{
    object Use(params object[] values) => values;

    void M(P a)
    {
        Use(a.B()
            // name
            .Next);
        Use(a.Next
            // call
            .B());
        Use(a.B()
            // null-forgiving
            !?.B());
        Use(a.B().Q++
            // text
            .ToString());
        Use(System.Math
            // type prefix
            .Abs(1));
        Use(a.B()
            {|RH5038:// index|}
            ?[0]);
        Use(a?[0]
            {|RH5038:// link|}
            ?.B());
        Use(a?[0]
            {|RH5038:// link|}
            .B());
        Use(a.B().Q
            {|RH5038:// increment|}
            ++.ToString());
        Use(a.B()!
            {|RH5038:// inside the operator|}
            ?.B());
    }
}
```

These neighbours keep their verdict:

```csharp
namespace Shapes
{
    enum Color
    {
        Red
    }
}

class P
{
    public P Next;

    public P B() => this;
}

unsafe struct S
{
    public S* A() => null;

    public S* B() => null;
}

unsafe class C
{
    object Use(params object[] values) => values;

    int UsePointer(S* value) => 0;

    void M(P a, S* p, object o)
    {
        Use(a
            {|RH5038:// first|}
            .B());
        Use(a?.Next
            // later
            ?.Next);
        Use(a.B()!
            {|RH5038:// inside the operator|}
            .B());
        Use(System
            {|RH5038:// first|}
            .Math.Abs(1));
        Use(new System.Text
            {|RH5038:// type|}
            .StringBuilder());
        Use(typeof(System.Text
            {|RH5038:// type|}
            .StringBuilder));
        Use(o is Shapes.Color
            {|RH5038:// after is|}
            .Red);
        Use(o is not Shapes.Color
            {|RH5038:// after not|}
            .Red);
        Use(o is null or Shapes.Color
            {|RH5038:// after or|}
            .Red);
        UsePointer(p
            {|RH5038:// first|}
            ->A());
        UsePointer(p->A()
            // later
            ->B());
    }
}
```

### 2 · Region rules — a comment before `is` or `as`

The first three comments are new reports; `is null` and `+` keep their verdict.

```csharp
// before
enum Color
{
    Red
}

class C
{
    object Use(params object[] values) => values;

    void M(object o, int a, int b)
    {
        Use(o
            // type
            is string);
        Use(o
            // constant
            is Color.Red);
        Use(o
            // conversion
            as string);
        Use(o
            {|RH5038:// null|}
            is null);
        Use(a
            // operand
            + b);
    }
}
```

```csharp
// after
enum Color
{
    Red
}

class C
{
    object Use(params object[] values) => values;

    void M(object o, int a, int b)
    {
        Use(o
            {|RH5038:// type|}
            is string);
        Use(o
            {|RH5038:// constant|}
            is Color.Red);
        Use(o
            {|RH5038:// conversion|}
            as string);
        Use(o
            {|RH5038:// null|}
            is null);
        Use(a
            // operand
            + b);
    }
}
```

### 3 · RH5049 · Comments must not be placed after a binary operator — a comment behind `is`

The first three comments are new reports; the others keep their verdict. The rule's title and message do not change.

```csharp
// before
enum Color
{
    Red
}

class C
{
    void M(object o)
    {
        _ = o is /* c */ null;
        _ = o is /* c */ { };
        _ = o is /* c */ not null;
        _ = o is not /* c */ null;
        _ = o is {|RH5049:/* c */|} Color.Red;
        _ = o as {|RH5049:/* c */|} string;
    }
}
```

```csharp
// after
enum Color
{
    Red
}

class C
{
    void M(object o)
    {
        _ = o is {|RH5049:/* c */|} null;
        _ = o is {|RH5049:/* c */|} { };
        _ = o is {|RH5049:/* c */|} not null;
        _ = o is not /* c */ null;
        _ = o is {|RH5049:/* c */|} Color.Red;
        _ = o as {|RH5049:/* c */|} string;
    }
}
```

### 4 · Region rules — a comment in front of a construct's delimiters or behind them

Every marked comment is a new report.

```csharp
// before
using System;

record Point(int X, int Y);

class C
{
    object Use(params object[] values) => values;

    void M(object o, int[] items, Point q)
    {
        Use(o ??
            // c
            new { First = 1 });
        Use(new
            // c
            { First = 1 });
        Use(new[]
            // c
            { 1 });
        Use(o
            // c
            switch
            // c
            { _ => 1 });
        Use(1, items
            // c
            .Length switch { _ => 1 });
        Use(o is
            // c
            string
            // c
            { Length: 1 }
            // c
            text);
        Use((Func<int>)(() =>
            // c
            {
                return 1;
            }));
        Use(items is
            // c
            [1]);
        Use(o is
            // c
            (int or long));
        Use(q is Point
            // c
            (1, 2)
            // c
            { X: 1 });
    }
}
```

```csharp
// after
using System;

record Point(int X, int Y);

class C
{
    object Use(params object[] values) => values;

    void M(object o, int[] items, Point q)
    {
        Use(o ??
            {|RH5038:// c|}
            new { First = 1 });
        Use(new
            {|RH5038:// c|}
            { First = 1 });
        Use(new[]
            {|RH5038:// c|}
            { 1 });
        Use(o
            {|RH5038:// c|}
            switch
            {|RH5038:// c|}
            { _ => 1 });
        Use(1, items
            {|RH5038:// c|}
            .Length switch { _ => 1 });
        Use(o is
            {|RH5038:// c|}
            string
            {|RH5038:// c|}
            { Length: 1 }
            {|RH5038:// c|}
            text);
        Use((Func<int>)(() =>
            {|RH5038:// c|}
            {
                return 1;
            }));
        Use(items is
            {|RH5038:// c|}
            [1]);
        Use(o is
            {|RH5038:// c|}
            (int or long));
        Use(q is Point
            {|RH5038:// c|}
            (1, 2)
            {|RH5038:// c|}
            { X: 1 });
    }
}
```

An object, collection, or `with` initializer and the block of an anonymous method behave as the array initializer and the lambda's block shown here.

A comment between the delimiters, or in a query's clauses behind the first `from` clause, is not reported, before and after:

```csharp
using System;
using System.Linq;

class C
{
    object Use(params object[] values) => values;

    void M(object o, int[] items)
    {
        Use(new
        {
            // in front of an element
            First = 1,
            Second = new
                // in front of an inner construct
                {
                    Third = 1
                }
            // in front of the closing brace
        });
        Use(o switch
        {
            // in front of an arm
            _ => 1
        });
        Use((Func<int>)(() =>
        {
            return items
                // inside a statement
                .Length;
        }));
        Use(from i in items
            // in front of a clause
            where
                // inside a clause
                i > 0
            select i);
    }
}
```

### 5 · Formatter — a line break in front of a construct's delimiters inside a list element

```csharp
// input, and before: unchanged
class C
{
    void M(object o)
    {
        Use(o
            switch
            {
                _ => 1
            });
        Use(o is string
            { Length: 1 });
        Use(new[]
            { 1 });
        Use(value:
            new
            {
                First = 1
            });
        Use(checked
            ((int)o) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// after
class C
{
    void M(object o)
    {
        Use(o switch
            {
                _ => 1
            });
        Use(o is string { Length: 1 });
        Use(new[] { 1 });
        Use(value: new
                   {
                       First = 1
                   });
        Use(checked((int)o) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

A `switch` behind a closing brace joins the brace's line, also when the brace closes another switch expression:

```csharp
// input, and before: unchanged
class D
{
    public int A;
}

class C
{
    void M(object o)
    {
        Use(new D
            {
                A = 1
            }
            switch
            {
                _ => 1
            });
        Use(o switch
            {
                _ => 1
            }
            switch
            {
                _ => 2
            });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// after
class D
{
    public int A;
}

class C
{
    void M(object o)
    {
        Use(new D
            {
                A = 1
            } switch
            {
                _ => 1
            });
        Use(o switch
            {
                _ => 1
            } switch
            {
                _ => 2
            });
    }

    void Use(object value)
    {
    }
}
```

A `switch` behind a string over several lines — verbatim, raw, or interpolated; the list is complete — joins the line on which the string ends. The line break in front of such a string stays, as the last statement shows, and the join does not change the string's own lines:

```csharp
// input, and before: unchanged
class C
{
    void M(int a)
    {
        Use("""
            a
            """
            switch
            {
                _ => 1
            });
        Use(@"a
b"
            switch
            {
                _ => 1
            });
        Use($@"a{a}
b"
            switch
            {
                _ => 1
            });
        Use(value:
            """
            a
            """);
    }

    void Use(object value)
    {
    }
}
```

```csharp
// after
class C
{
    void M(int a)
    {
        Use("""
            a
            """ switch
            {
                _ => 1
            });
        Use(@"a
b" switch
            {
                _ => 1
            });
        Use($@"a{a}
b" switch
            {
                _ => 1
            });
        Use(value:
            """
            a
            """);
    }

    void Use(object value)
    {
    }
}
```

The brace of an array initializer is judged on the lines the other joins leave, and so is the list around it. A joined line that is longer than the maximum line length is then broken like any other line of that length:

```csharp
// input
class C
{
    void M(object a, object b)
    {
        Use(new object[]
            { Get(
                a) }, b);
        Use(a is string
            { Length: 1000000000 or 1000000001 or 1000000002 or 1000000003 or 1000000004 or 1000000005 or 1000000006 or 1000000007 or 100000 });
    }

    object Get(object value)
    {
        return value;
    }

    void Use(params object[] values)
    {
    }
}
```

```csharp
// before
class C
{
    void M(object a, object b)
    {
        Use(new object[]
            { Get(a) },
            b);
        Use(a is string
            { Length: 1000000000 or 1000000001 or 1000000002 or 1000000003 or 1000000004 or 1000000005 or 1000000006 or 1000000007 or 100000 });
    }

    object Get(object value)
    {
        return value;
    }

    void Use(params object[] values)
    {
    }
}
```

```csharp
// after
class C
{
    void M(object a, object b)
    {
        Use(new object[] { Get(a) }, b);
        Use(a is string
              {
                  Length: 1000000000
                          or 1000000001
                          or 1000000002
                          or 1000000003
                          or 1000000004
                          or 1000000005
                          or 1000000006
                          or 1000000007
                          or 100000
              });
    }

    object Get(object value)
    {
        return value;
    }

    void Use(params object[] values)
    {
    }
}
```

The same line breaks are joined inside every list whose elements the formatter joins: arguments, parameters, attribute arguments, tuples, and type arguments. These stay as they are: the brace of a switch expression, a block, or an object, collection, or `with` initializer, and of an anonymous object; the brace of a property pattern or an array initializer that spans several lines; a string over several lines behind a line break; a line that a comment or a directive keeps apart; and the same line breaks outside a list element.

### 6 · Code fixes that format the affected code

A code fix that lays out its result through the formatter now joins such a line break when it stands inside the code the fix formats. These fixes were run on code that holds one, and each result changed that way: RH3004, RH3005, RH3202, RH3203, RH3205, RH3206, RH3207, RH3208, RH3209, RH2001, RH5101, RH5102, RH5106, RH5107, RH5108, RH5111, RH5112, RH5201, RH5205, RH5206, RH5301, RH5302, RH5303, RH5304, RH5305, RH5308, RH5401, RH5404, RH5419, and RH7101. The list names the fixes that were run; it is not claimed complete.

The first example is a fix that formats a statement around such a line break:

```csharp
// input — RH5111 reports the assignment
class C
{
    object M()
    {
        var value
            = Use(new[]
                      { 1 });

        return value;
    }

    object Use(params object[] values)
    {
        return values;
    }
}
```

```csharp
// before — the fix's result
class C
{
    object M()
    {
        var value = Use(new[]
                        { 1 });

        return value;
    }

    object Use(params object[] values)
    {
        return values;
    }
}
```

```csharp
// after
class C
{
    object M()
    {
        var value = Use(new[] { 1 });

        return value;
    }

    object Use(params object[] values)
    {
        return values;
    }
}
```

A fix can also format only the construct, or a node in front of its opening delimiter. Its result then equals the one of formatting the document as well. RH5206 formats the switch expression itself:

```csharp
// input — RH5206 reports both switch expressions
class C
{
    void M(object o)
    {
        Use(o
            switch {
                _ => 1 });
        Use(checked
            ((int)o) switch {
                _ => 1 });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// before — the fix's result
class C
{
    void M(object o)
    {
        Use(o
            switch
            {
                _ => 1
            });
        Use(checked
            ((int)o) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// after
class C
{
    void M(object o)
    {
        Use(o switch
            {
                _ => 1
            });
        Use(checked((int)o) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

RH5302 and RH5308 format an operator chain and a conditional expression, here in the expression a `switch` switches on:

```csharp
// input — RH5302 reports the first argument, RH5308 the second
class C
{
    void M(long a, long b, bool f)
    {
        Use((a == 1 &&
             checked
             ((int)b) == 2) switch
            {
                _ => 1
            });
        Use((f ? checked
             ((int)a)
             : 2) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// before — the results of the two fixes
class C
{
    void M(long a, long b, bool f)
    {
        Use((a == 1
             && checked
                 ((int)b) == 2) switch
            {
                _ => 1
            });
        Use((f
                 ? checked
               ((int)a)
                 : 2) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

```csharp
// after
class C
{
    void M(long a, long b, bool f)
    {
        Use((a == 1
             && checked((int)b) == 2) switch
            {
                _ => 1
            });
        Use((f
                 ? checked((int)a)
                 : 2) switch
            {
                _ => 1
            });
    }

    void Use(object value)
    {
    }
}
```

RH5401 and RH5419 offer their fix only when the result is one line (RH5401-004, RH5419-004). Where such a line break was all that kept the result on several lines, the fix was withheld and is now offered.

```csharp
// input — RH5401 reports the property
class C
{
    object P
        => Use(new[]
                   { 1 });

    static object Use(params object[] values)
    {
        return values;
    }
}
```

Before: no fix offered.

```csharp
// after
class C
{
    object P => Use(new[] { 1 });

    static object Use(params object[] values)
    {
        return values;
    }
}
```

### 7 · Rule page of RH5049

`documentation/rules/RH5049.md`, *Description*, first sentence.

Before:

```text
This rule reports a comment placed directly after a binary operator, between the operator and its right operand.
```

After:

```text
This rule reports a comment placed directly after a binary operator, between the operator and its right operand, or directly after `is` or `as`.
```

No other rule page changes: the pages of the region rules describe their region, not these positions.

## Decisions

### The anchor of a chain

The maintainer decided that a comment before a chain link is not reported once at least one link stands in front of it, a call or not, that a comment between the receiver and the first link is reported, that the link operators are `.`, `?.`, `!.`, `!?.`, and `->`, and that an element access and a postfix `++` or `--` are no links. The comment rules state this model themselves (SHARED-COMMENT-009) and deliberately differ from SHARED-CHAIN-001, whose prefix ends at the first call and which knows no `->`.

A comment between the `!` and the `?` of `!?.` stands inside the operator and not in front of the link, so it is reported, as one between the `!` and the `.` of `!.` already is.

"Any link" includes the dots of a namespace or a type in front of a static member, as in the argument `System.Math.Abs(1)`: the rules read only the syntax, which does not tell `System.Math` from a chain of properties. A name where only a type can stand, as behind `new` or in `typeof`, is a different syntax and no chain, so a comment in it stays reported.

The maintainer decided that a comment inside a dotted name anywhere in a pattern stays reported, behind `is`, `not`, and `or` alike, for all seven region rules: a dotted name in a pattern is a name, not a chain. Whether it denotes a type or a constant cannot be seen there, so every form gets one verdict, as was decided for `is` itself.

### `is` and `as`

The maintainer decided that `is` and `as` never count as binary operators for the comment rules, in any form, that a comment before them is reported by the region rules and one behind them by RH5049, and that the exemption before a real binary operator stays.

The maintainer also decided that the first sentence of the RH5049 page's *Description* names `is` and `as`, so a reader who gets the diagnostic behind an `is` finds the case there, and that the rule's title and message stay.

FMT-UNSUP-011 took its list of operators from SHARED-COMMENT-007. It now names the `is` of a type test and `as` itself, so the formatter refuses the same inputs as before.

### What a construct owns

The maintainer decided that a construct owns only what is inside its braces or arms, and answered the questions this left:

- Everything between the opening and the closing delimiter belongs to the construct, not only a comment directly in front of an element.
- The clauses of a query behind its first `from` clause count like the arms of a switch expression.
- A comment outside the delimiters is also reported for a lambda's block, a list pattern, a parenthesized pattern, a positional pattern, and a pattern's name behind the closing brace.
- The formatter joins a line break in front of `switch`, in front of a one-line `{ … }`, and in front of a construct behind an argument's name, inside every list whose elements it joins.
- It also joins the line break between a string over several lines and `switch`, for verbatim, raw, and interpolated strings alike. The line break in front of such a string stays, and the string's own lines do not change.

### Who decides the brace of an array initializer

FMT-BREAK-046 decides both cases, the joined brace and the brace on a line of its own, on the lines the other requirements leave (FMT-BREAK-063). FMT-BREAK-015 joins earlier, on lines another requirement still changes: it would leave the brace of `new object[]⏎{ Get(⏎a) }` in the first pass and join it in the second, against FMT-PIPE-004. A property pattern needs no such judgment, because a line break inside it counts also when a join removes it.

### A code fix's node follows the same boundary

FMT-PIPE-024 denied a node the joins of the list element around it when a construct such as a switch expression stood between the two, or was the node itself. It now denies them only to a node between the construct's delimiters, so a fix's result and the formatted document do not differ (RH5206-003).

### The indentation of a kept line does not change

The indentation of a line inside a list element (FMT-INDENT-013) read the same table as the analyzer and the join. It keeps today's boundary: with the narrowed one, the content of a lambda's block in an argument moved to a wrong column, and no line that a comment keeps apart needs it. FMT-INDENT-013 now states that boundary itself.

## Alternatives considered

- **Specify the behavior as it was** — rejected by the maintainer for all three parts: like positions got different verdicts.
- **Follow SHARED-CHAIN-001 for the chain exemption** — rejected by the maintainer: its prefix ends at the first call, but a property link anchors a chain as well.
- **Count only a real type test as a binary operator** — rejected by the maintainer: it needs the semantic model, which these rules do not use.
- **Take a dotted name behind `not` or `or` as a chain, as the parser reads it** — rejected by the maintainer: the same name behind `is` would get another verdict.
- **Exempt only a comment directly in front of an element, an arm, or a statement** — rejected by the maintainer: a comment inside a lambda's block or behind the last member of an initializer describes the code there.
- **Change only the analyzer and leave the formatter's join** — rejected by the maintainer: the line breaks in front of the delimiters structure nothing.
- **Leave a `switch` behind a string over several lines on its own line** — rejected by the maintainer: a string that ends on that line does not differ from a closing brace that does.
- **Leave the brace of an array initializer as written when another line break inside the initializer is joined** — rejected: the next formatting would join it (FMT-PIPE-004).
