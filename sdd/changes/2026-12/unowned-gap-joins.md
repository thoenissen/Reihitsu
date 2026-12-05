# Gaps no rule owned join their line, and a comment in them is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-041, FMT-BREAK-048, FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-051, FMT-BREAK-052, FMT-BREAK-053, FMT-BREAK-054, FMT-UNSUP-017, FMT-UNSUP-012, FMT-STRUCT-006, FMT-UNSUP-014, FMT-UNSUP-015, FMT-SPACE-029, FMT-SPACE-030, FMT-SPACE-002 (rule order), FMT-UNSUP-011 (clarified), FMT-UNSUP-016 (clarified), FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-BREAK-037 (clarified), FMT-BREAK-040 (clarified), FMT-INDENT-013 (clarified), FMT-INDENT-034 (clarified), FMT-STRUCT-012 (clarified), SHARED-BODY-001 (clarified), SHARED-GETONLY-003 (clarified), SHARED-USING-004 (clarified), RH5419-004 (clarified), and FMT-INDENT-035, FMT-SPACE-001, FMT-DOC-003, FMT-PIPE-013, SHARED-BODY-003, and SHARED-USING-009 (examples only) |
| Depends on | [continuation-join.md](../2026-11/continuation-join.md), [join-arrow-alias-equals.md](join-arrow-alias-equals.md) |

## What

The line-break phase joins the line breaks of gaps that no requirement owned, each between two tokens of one construct where a line break has no reading. The line behind each such gap kept the author's line break and was a continuation line (FMT-INDENT-034); now it joins the line in front of it:

- **A `foreach` statement's `in`** joins the line of the loop variable (FMT-BREAK-041); the gap behind the `in` was already joined. A line break between the loop variable's type and its name stays.
- **A `stackalloc`** joins what it allocates — the element type, or the `[` of `stackalloc []` — as `new` already did (FMT-BREAK-041).
- **A query clause's keywords** join the tokens next to them inside the clause: behind `from`, `join`, `let`, `where`, `orderby`, `select`, `group`, and `into`, and on both sides of `in`, `on`, `equals`, `by`, `ascending`, and `descending` (FMT-BREAK-048). A wrap inside a clause's expression and a line break between two clauses stay.
- **A relational pattern's value** joins its `<`, `<=`, `>`, or `>=`, wherever the pattern stands (FMT-BREAK-049).
- **A prefix operator's operand** joins the operator, for `+`, `-`, `!`, `~`, `++`, `--`, `^`, `&`, and `*`, wherever the expression stands (FMT-BREAK-050); inside a list element it was already joined.
- **A statement's `;`** joins the line of the code in front of it, for every statement that ends in a `;` of its own (FMT-BREAK-051). An empty statement keeps its line, and the `;` of a `for` header is not a statement's. A `;` behind a conditional group or a `#pragma` pair that closes in front of it keeps its line below the group, as before.
- **A name split at its `.` or `::`** is joined on both sides of the separator — a qualified name, an alias-qualified name, and an explicit interface specifier — wherever the name stands (FMT-BREAK-052). Inside a constraint, an attribute's name, and a list element it was already joined.
- **A postfix `++` or `--`** joins its operand's line, and a list that spanned several lines only because of it is laid out as the one-line list it becomes, as for a null-forgiving `!` (FMT-BREAK-053).
- **An array rank specifier** joins the token in front of it wherever the array type stands (FMT-BREAK-054).

The horizontal-spacing phase writes one space in front of a `foreach` statement's `in` behind the `)` of a deconstruction, for the `in` the join brings onto that line and for one the author wrote there without a space (FMT-SPACE-029). It also writes one space between a query clause's keyword and each token next to it inside the clause, for a token the join brings next to the keyword and for one the author wrote there without a space, such as an opening parenthesis or a prefix operator behind the keyword, or a closing parenthesis in front of it, and between the keyword that starts a clause or a query continuation and the last token of the clause in front, such as `where (x > 0) select x`; the token in front of a query's first `from` keeps its gap (FMT-SPACE-030).

A comment — `//`, `/* */`, `///`, or `/** */` — a preprocessor directive, or disabled text in any of these gaps is declared unsupported (FMT-UNSUP-017), also on one line: the formatter leaves a file that holds one unchanged and reports it, with a reason per gap, and every code fix whose formatted node holds one is withheld (SHARED-FIX-010). In front of a statement's `;` only a comment is declared unsupported; a directive or disabled text there stays supported. A comment in front of the `;` of the expression body of a method, a constructor, a finalizer, an operator, or a conversion operator (`int M() => 1 /* c */;`) is declared unsupported as well, because the conversion of such a body into a block creates the `;` of a statement from it; a comment in front of the `;` of a property's, an indexer's, or an accessor's expression body, which the formatter keeps, stays supported. A comment above the statement or behind its line stays supported.

## Why

Each of these tokens belongs to the token in front of it, and on a line of its own it reads as something else: a `;` as an empty statement, a `++` as the prefix operator of what follows, `[3]` as an attribute list or an element access, the part of a name below its dot as a new line of code, a value below `>` as an expression of its own, a line inside a query clause as part of no clause. The formatter already joined the neighbouring gaps — behind a `foreach`'s `in`, behind `new`, behind `is` and a pattern combinator, a prefix operator or a qualified name inside a list element, a null-forgiving `!`, a declaration's `;` — so the same shape was joined in one place and kept in the next (thoenissen/Reihitsu#1927, thoenissen/Reihitsu#1905, thoenissen/Reihitsu#1875, thoenissen/Reihitsu#1876). The maintainer chose to join each of them wherever it stands, and to declare a comment, a directive, or disabled text in the new gaps unsupported, as it already is in every gap the line-break phase joins behind or in front of a keyword: none of the new joins then needs a refusal of its own, and no token is left alone on a continuation line behind a comment.

## Visible output changes

Every *before* below is the output of `main` (c9a7d5d), produced with `scripts/format.sh` or `scripts/apply-fix.sh`.

### A `foreach` statement's `in` and a `stackalloc` on the next line

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x
            in xs)
        {
        }

        foreach (var (a, b)

            in ps)
        {
        }

        foreach (var
            y in xs)
        {
        }

        Span<int> s = stackalloc
            int[3];
        Span<int> t = stackalloc
            [] { 1 };
    }
}
```

Before: unchanged — the input as written.

After:

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x in xs)
        {
        }

        foreach (var (a, b) in ps)
        {
        }

        foreach (var
            y in xs)
        {
        }

        Span<int> s = stackalloc int[3];
        Span<int> t = stackalloc [] { 1 };
    }
}
```

### A `foreach` statement's `in` behind a deconstruction's `)`

```csharp
class C
{
    void M((int, int)[] ps)
    {
        foreach (var (a, b)
            in ps)
        {
        }

        foreach (var (c, d)in ps)
        {
        }

        foreach ((int e, int f)in ps)
        {
        }
    }
}
```

Before (the first loop's line break is kept; the gaps written on one line are kept as written):

```csharp
class C
{
    void M((int, int)[] ps)
    {
        foreach (var (a, b)
            in ps)
        {
        }

        foreach (var (c, d)in ps)
        {
        }

        foreach ((int e, int f)in ps)
        {
        }
    }
}
```

After:

```csharp
class C
{
    void M((int, int)[] ps)
    {
        foreach (var (a, b) in ps)
        {
        }

        foreach (var (c, d) in ps)
        {
        }

        foreach ((int e, int f) in ps)
        {
        }
    }
}
```

Without the space, the join would write `foreach (var (a, b)in ps)`, since the minimal separator between `)` and `in` is none (FMT-BREAK-031). A loop variable's name in front of the `in` already has its space, and the `in` of a query clause always follows a range variable's name; neither changes.

### A query clause written over several lines

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
            join b in brr on x
                equals b
                into g
            let
                n = g.Count()
            select n;
        var r = from
                int y
            in arr
            where
                y > 0
            orderby y
                descending
                , -y
            group y
                by y
            into
                z
            select z;
    }
}
```

Before (the clauses below the first are aligned under `from`, the lines inside them are continuation lines):

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
                join b in brr on x
                    equals b
                    into g
                let
                    n = g.Count()
                select n;
        var r = from
            int y
            in arr
                where
                    y > 0
                orderby y
                    descending
                    , -y
                group y
                    by y
                into
                    z
                select z;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b into g
                let n = g.Count()
                select n;
        var r = from int y in arr
                where y > 0
                orderby y descending, -y
                group y by y
                into z
                select z;
    }
}
```

A wrap inside a clause's expression and a query continuation's `into` that starts its own line are not next to a keyword inside one clause; this input is unchanged before and after:

```csharp
using System.Linq;

class C
{
    void M(int[] arr)
    {
        var q = from x in arr
                where x > 0
                      && x < 9
                select x
                into z
                select z;
    }
}
```

### A query keyword next to punctuation

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs
                where
                    !b
                select b;
        var c = from x in xs
                orderby F(x)
                    descending
                select
                    (x, x);
        var d = from x in xs
                join y in ys on F(x)
                    equals F(y)
                select
                    -x;
        var e = from b in bs where!b select b;
        var f = from x in xs orderby F(x)descending select(x, x);
    }

    static int F(int x)
    {
        return x;
    }
}
```

Before: unchanged — the input as written.

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs
                where !b
                select b;
        var c = from x in xs
                orderby F(x) descending
                select (x, x);
        var d = from x in xs
                join y in ys on F(x) equals F(y)
                select -x;
        var e = from b in bs where !b select b;
        var f = from x in xs orderby F(x) descending select (x, x);
    }

    static int F(int x)
    {
        return x;
    }
}
```

Without the space, the join would write `where!b`, `F(x)descending`, `select(x, x)`, `F(x)equals`, and `select-x`, since the minimal separator between a word and punctuation is none (FMT-BREAK-031), and the same clauses written on one line would keep what the author wrote.

### A query clause behind punctuation

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var i = from x in xs where (x > 0)select x;
        var j = from x in xs select F(x)into z select z;
        var l = from x in xs let n = F(x)where n > 0 select n;
        var v = from x in xs where bs[0]select x;
        var w = from x in xs.ToArray()join y in ys on x equals y select x;
        var m = from x in xs from y in new[] { x }from z in ys select z;
        var g = from x in xs where (x > 0)/*c*/select x;
        var k = (from x in xs select x).ToArray();
        var u = new[] {from x in xs select x };
        var s = $"{from x in xs select x}";
    }

    static int F(int x)
    {
        return x;
    }
}
```

Before: unchanged — the input as written.

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var i = from x in xs where (x > 0) select x;
        var j = from x in xs select F(x) into z select z;
        var l = from x in xs let n = F(x) where n > 0 select n;
        var v = from x in xs where bs[0] select x;
        var w = from x in xs.ToArray() join y in ys on x equals y select x;
        var m = from x in xs from y in new[] { x } from z in ys select z;
        var g = from x in xs where (x > 0)/*c*/ select x;
        var k = (from x in xs select x).ToArray();
        var u = new[] {from x in xs select x };
        var s = $"{from x in xs select x}";
    }

    static int F(int x)
    {
        return x;
    }
}
```

The keyword that starts a clause or a query continuation gets one space in front of it, also behind a comment, which stays where it was. The gap in front of a query's first `from` is the construct's around the query and keeps what it had: `(from`, `{from` inside an initializer's braces, and `{from` inside an interpolation hole.

### A relational pattern's value below its operator

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1 or >=

            9;

        return i switch
        {
            <
                0 => -1,
            _ => 0,
        };
    }
}
```

Before:

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1 or >=

                9;

        return i switch
               {
                   <
                       0 => -1,
                   _ => 0,
               };
    }
}
```

After:

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is > 1;
        var m = o is <= 1 or >= 9;

        return i switch
               {
                   < 0 => -1,
                   _ => 0,
               };
    }
}
```

### A prefix operator and its operand on two lines

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;
        var v = -
            -a;
        ++
            a;
        var w = r[^
            1];
    }
}
```

Before (the operand inside the index was already joined; the blank lines around `++` are those of any expression statement between declarations):

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;
        var v = -
            -a;

        ++
            a;

        var w = r[^1];
    }
}
```

After:

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -a;
        var t = !b;
        var u = ~a;
        var v = - -a;

        ++a;

        var w = r[^1];
    }
}
```

The address-of `&` and the indirection `*` of an unsafe context join alike: `int* q = &⏎a;` becomes `int* q = &a;`.

### A statement's `;` on a line of its own

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw
                ;
        }

        while (x > 0)
        {
            x = 1
                ;
            break
                ;
        }

        do
        {
        }
        while (x > 0)

            ;
        M(1)
            ;
        yield break
            ;
    }
}
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw
                ;
        }

        while (x > 0)
        {
            x = 1
                ;

            break
                ;
        }

        do
        {
        }
        while (x > 0)

            ;
        M(1)
            ;

        yield break
            ;
    }
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw;
        }

        while (x > 0)
        {
            x = 1;

            break;
        }

        do
        {
        }
        while (x > 0);
        M(1);

        yield break;
    }
}
```

The `;` of an empty statement is the whole statement and keeps its line:

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return
                ;
        }

        ;
    }
}
```

After:

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return;
        }

        ;
    }
}
```

A `;` behind a conditional group that closes in front of it keeps its line below the `#endif`, before and after alike; the input below:

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder()
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

is formatted to this, before and after alike:

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b.Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder().Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

### A name split at its `.` or `::`

```csharp
using static System.
    Math;
using System
    .Text;
using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
        IDisposable
    {
        System.
            String P { get; set; }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;
            var d = default(global
                ::System.Int32);
            var e = o is System.
                String s;
        }
    }
}
```

Before (the base type aligns under the first base type, and the property's accessor list spans several lines):

```csharp
using System
    .Text;

using static System.
    Math;

using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
              IDisposable
    {
        System.
            String P
        {
            get;
            set;
        }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;
            var d = default(global
                ::System.Int32);
            var e = o is System.
                String s;
        }
    }
}
```

After:

```csharp
using System.Text;

using static System.Math;

using X = global::System.IO;

namespace A.B
{
    class C : System.IDisposable
    {
        System.String P { get; set; }

        void System.IDisposable.Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.String);
            var n = new System.Text.StringBuilder();
            var c = (System.Int32)o;
            var d = default(global::System.Int32);
            var e = o is System.String s;
        }
    }
}
```

### A postfix `++` or `--` below its operand

```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --, 2);
        int[] e = [i
            ++, 2];
    }

    void Baz(int a, int b)
    {
    }
}
```

Before (the argument list is split one argument per line because of it):

```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --,
            2);

        int[] e = [
                      i
                          ++,
                      2
                  ];
    }

    void Baz(int a, int b)
    {
    }
}
```

After:

```csharp
class C
{
    void M(int i)
    {
        i++;
        Baz(i--, 2);

        int[] e = [
                      i++,
                      2
                  ];
    }

    void Baz(int a, int b)
    {
    }
}
```

### An array rank specifier on the next line

```csharp
class C
{
    int
        [] _a;

    void M(object o)
    {
        var f = new int
            [3];
        var g = new int[3]
            [];
        var t = typeof(int
            []);
        var c = (int
            [])o;
    }
}
```

Before: unchanged — the input as written.

After:

```csharp
class C
{
    int[] _a;

    void M(object o)
    {
        var f = new int[3];
        var g = new int[3][];
        var t = typeof(int[]);
        var c = (int[])o;
    }
}
```

### A comment, a directive, or disabled text in one of the new gaps

Every *After* below that says "refused" means: the file is unchanged, and the CLI reports `error: <file>(<line>,<column>): unsupported syntax: <reason>. The file was left unchanged.` with the position of the first comment, directive, or disabled text in such a gap, and exits with code 2. In the two gaps in front of a `;` only a comment refuses the file. The reason names the gap:

| Gap | Reason |
|---|---|
| Behind `stackalloc` | `a comment or directive between stackalloc and what follows it` |
| In front of a `foreach` statement's `in` | `a comment or directive in front of the in of a foreach statement` |
| Next to a query clause's keyword | `a comment or directive next to a keyword of a query clause` |
| Behind a relational pattern's operator | `a comment or directive between a relational pattern's operator and its value` |
| Behind a prefix operator | `a comment or directive between a prefix operator and its operand` |
| In front of a postfix `++` or `--` | `a comment or directive in front of a postfix ++ or --` |
| In front of a statement's `;` (a comment only) | `a comment in front of the ; of a statement` |
| In front of the `;` of the expression body of a method, a constructor, a finalizer, an operator, or a conversion operator (a comment only) | `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator` |
| Next to the `.` or `::` of a name | `a comment or directive next to the . or :: of a name` |
| In front of an array rank specifier | `a comment or directive in front of the [ of an array rank specifier` |

Where FMT-UNSUP-004 refuses the same comment — in front of a local declaration's `;`, inside its qualified type, or in front of a rank specifier of its type — the reason is FMT-UNSUP-004's, as today.

```csharp
using System;
using System.Linq;

class C : System. // c1
    IDisposable
{
    public void Dispose()
    {
    }

    int M(int[] xs, object o, int i)
    {
        foreach (var x /* c2 */ in xs)
        {
        }

        var q = from y in xs
                where /* c3 */ y > 0
                select y;
        var k = o is > /* c4 */ 1;
        var n = - /* c5 */ i;
        i /* c6 */ ++;
        var a = new int /* c7 */ [3];
        Span<int> s = stackalloc /* c8 */ int[3];

        return n /* c9 */;
    }
}
```

Before: every comment keeps its place, and the lines behind `// c1` are continuation lines.

```csharp
using System;
using System.Linq;

class C : System. // c1
          IDisposable
{
    public void Dispose()
    {
    }

    int M(int[] xs, object o, int i)
    {
        foreach (var x /* c2 */ in xs)
        {
        }

        var q = from y in xs
                where /* c3 */ y > 0
                select y;
        var k = o is > /* c4 */ 1;
        var n = - /* c5 */i;

        i /* c6 */++;

        var a = new int /* c7 */ [3];
        Span<int> s = stackalloc /* c8 */ int[3];

        return n /* c9 */;
    }
}
```

After: refused at `(4,19)`, `a comment or directive next to the . or :: of a name`. Each other comment alone refuses the file as well, with the reason of its gap.

A directive between the parts of a name refuses the file in every build:

```csharp
using X = System.
#if NET
    Text;
#else
    IO;
#endif

class C
{
}
```

Before: unchanged apart from the empty class, which becomes `class C;` (FMT-STRUCT-017).

After: refused at `(2,1)`, `a comment or directive next to the . or :: of a name`.

A comment in front of the `;` of a method's expression body:

```csharp
class C
{
    int M() => 1 /* c */;
}
```

Before: the method becomes a block, and the comment stands in front of the `;` of the created `return` statement.

```csharp
class C
{
    int M()
    {
        return 1 /* c */;
    }
}
```

After: refused at `(3,18)`, `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator`.

A comment in front of the `;` of a property's, an indexer's, or an accessor's expression body, which the formatter keeps, and a conditional group that closes in front of the `;` of a method's expression body stay supported; the group travels into the created statement. This input:

```csharp
class C
{
    private int _v;

    int P => 1 /* c */;

    int this[int i] => i /* c */;

    int Q
    {
        get => _v /* c */;
        set => _v = value /* c */;
    }

    int Get() => 42
#if DEBUG
        + 1
#endif
        ;
}
```

is formatted to this, before and after alike:

```csharp
class C
{
    private int _v;

    int P => 1 /* c */;

    int this[int i] => i /* c */;

    int Q
    {
        get => _v /* c */;
        set => _v = value /* c */;
    }

    int Get()
    {
        return 42
#if DEBUG
        + 1
#endif
            ;
    }
}
```

Comments next to the new gaps but outside them stay supported — above or behind a statement, behind a base type, behind an ordering's comma, inside an operand, inside a rank specifier; this input is formatted, before and after alike:

```csharp
using System;
using System.Linq;

class C : IDisposable // c1
{
    public void Dispose()
    {
    }

    int M(int[] xs, object o, int i)
    {
        // c2
        foreach (var x in xs) // c3
        {
        }

        var q = from y in xs
                where y > 0 // c4
                orderby y, /* c5 */ -y
                select y;
        var k = o is > 1 /* c6 */ and < 9;
        var n = -(/* c7 */i);

        i++; // c8

        var a = new int[/* c9 */3];

        return n; // c10
    }
}
```

### Code fixes

A code fix formats its node as whole-document formatting does, so every fix whose formatted node holds one of the new gaps joins it in its result. The direct cases below were run with `scripts/apply-fix.sh`.

RH5403 (statement must not be on a single line) formats the statement that holds the reported block, its header included:

```csharp
class C
{
    void M(int[] xs, object o, int i)
    {
        foreach (var x
            in xs) { M(xs, o, x); }

        if (o is >
            1) { M(xs, o, -i); }

        do { i--; } while (i > 0)
            ;
    }
}
```

Before:

```csharp
class C
{
    void M(int[] xs, object o, int i)
    {
        foreach (var x
            in xs)
        {
            M(xs, o, x);
        }

        if (o is >
            1)
        {
            M(xs, o, -i);
        }

        do
        {
            i--;
        }
        while (i > 0)
            ;
    }
}
```

After:

```csharp
class C
{
    void M(int[] xs, object o, int i)
    {
        foreach (var x in xs)
        {
            M(xs, o, x);
        }

        if (o is > 1)
        {
            M(xs, o, -i);
        }

        do
        {
            i--;
        }
        while (i > 0);
    }
}
```

RH5404 (element must not be on a single line) formats the type, and with it the names and array types of its members:

```csharp
class C : System.IDisposable { System.
        String P { get; set; } int
        [] _a; void System.IDisposable.
        Dispose() { } }
```

Before:

```csharp
class C : System.IDisposable
{
    System.
        String P
    {
        get;
        set;
    }
    int
        [] _a;
    void System.IDisposable.
        Dispose()
    {
    }
}
```

After:

```csharp
class C : System.IDisposable
{
    System.String P { get; set; }
    int[] _a;
    void System.IDisposable.Dispose()
    {
    }
}
```

RH5102 (arguments should be on a single line or on separate lines) formats the argument list, which now becomes one line:

```csharp
class C
{
    void M(int i)
    {
        Baz(1, i
            --);
    }

    void Baz(int a, int b)
    {
    }
}
```

Before: `Baz(1,⏎i⏎--);`, one argument per line with the `--` below `i`. After: `Baz(1, i--);`.

RH5403 on `foreach (var (c, d)in ps) { M(ps); }` gives the loop with its block on lines of their own and its header as written, `foreach (var (c, d)in ps)`, on `main`; after, the header is `foreach (var (c, d) in ps)` (FMT-SPACE-029). Every other fix whose formatted node holds such a loop header writes the space alike. RH5403 on `if (b) { var a = from x in xs select(x, x); }` gives the block on lines of its own with `select(x, x)` as written on `main`; after, it writes `select (x, x)` (FMT-SPACE-030), and every other fix whose formatted node holds a query writes the spaces next to its keywords alike. The same fix on `if (b) { var a = from x in xs where (x > 0)select x; }` keeps `(x > 0)select x` on `main`; after, it writes `(x > 0) select x`.

RH5419 (expression-style get-only indexers should be single-lined) on an indexer whose explicit interface specifier is split at its `.`, `int I.⏎this[int a,⏎int b] => a;` or `int I⏎.this[int a,⏎int b] => a;`, is reported and its fix withheld on `main`, because the formatted indexer still spans lines; after, the name joins (FMT-BREAK-052) and the fix is offered, writing `int I.this[int a, int b] => a;` (RH5419-004).

Every code fix whose formatted node holds a comment, a directive, or disabled text in one of the new gaps is withheld (SHARED-FIX-010); its diagnostic stays. RH5403 on `do { i--; } while (i > 0) /* c */ ;` and RH5404 on `class C { System. /* c */ String P { get; set; } }` are offered on `main` and give `while (i > 0) /* c */;` and `System. /* c */String P { get; set; }` on lines of their own; after, neither fix is offered. RH3202 (expression-style methods should not be used) on `int M() => 1 /* c */;` gives `return 1 /* c */;` on `main`; after, it is reported and its fix is not offered (SHARED-BODY-001). RH3209 (get-only properties should use an expression body) on `public int B { get { return _value /* d */; } }` gives `public int B => _value /* d */;` on `main`; after, it is reported and its fix is not offered, because the getter as written holds a comment in front of a statement's `;` (SHARED-GETONLY-006); RH3210 does the same for an indexer. A member whose conditional group closes in front of the `;` is reported and fixed as on `main`. The same holds for every other fix that formats through the formatter wherever the node it formats holds the shape.

No diagnostic and no rule page changes: the fixes lose their action only for the refused shapes, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix"). Analyzers do not consult the precheck.

## Decisions

### The joins (maintainer, this run)

Asked with the inputs of the first batch, the maintainer chose the recommended option of each question ("as recommended"):

1. The `in` of a `foreach` statement joins the loop variable's line; a line break between the variable's type and its name stays (1A).
2. Every gap next to a query keyword joins — behind each clause's keyword and on both sides of `in`, `on`, `equals`, `by`, `ascending`, and `descending` — not only the two gaps the issue named (2B).
3. A relational pattern's value joins its operator wherever the pattern stands (3A).
4. A prefix operator's operand joins the operator for every prefix operator wherever it stands (4A).
5. The terminating `;` of every statement joins, not only that of `return;` and `throw;`; an empty statement and a `for` header's `;` are out (5B).
6. A line break on either side of `.` or `::` inside every name — qualified, alias-qualified, explicit interface specifier — joins, in every position (6A).
7. A postfix `++` or `--` joins its operand, and a list split only by it is laid out as the one-line list it becomes (7A).
8. Every array rank specifier joins the token in front of it wherever the array type stands, and so do the gaps behind `stackalloc`; `int⏎?` stays (8A).

### A comment in the new gaps is unsupported (maintainer, escalation 10)

Asked with the comment cases of the first batch, the maintainer chose to declare a comment, a directive, or disabled text in every gap the joins above add unsupported, in this work (9A): a row of FMT-UNSUP-017 per gap, each with its reason, also on one line.

### The second batch (maintainer, this run)

Asked with the inputs of the second batch, the maintainer chose the recommended option of each question ("as recommended"):

10. A comment in front of the `;` of an expression body is declared unsupported, in this work (escalation 10), but only for the members the formatter converts into a block — methods, constructors, finalizers, operators, and conversion operators — whose `;` becomes the `;` of the created statement (10A, narrowed by 12B and 13A'). RH3202, RH3203, RH3205, RH3206, and RH3207 keep reporting such a member, and their fix is withheld (SHARED-BODY-001, SHARED-FIX-010); a local function's `;` is a statement's (FMT-BREAK-051), so RH3208 meets the statement's row. FMT-STRUCT-006's clause that kept such a comment in front of the created statement's `;` is replaced by the refusal.
11. The principle of answer 2 holds for the gaps its list did not name: the name behind `let` (`let⏎n`), the `into` of a `join` clause (`equals b⏎into g`), and the comma behind `descending` (`descending⏎, -n`) join; `orderby n⏎, -n` and a query continuation's `into` that starts its own line (`select x⏎into z`) stay (11A). The same holds for the `into` below `group y⏎by y`: the line break in front of it lies between the `group` clause and the continuation and stays, while `into⏎z` joins (`group y by y⏎into z`); the After of *A query clause written over several lines* first showed `group y by y into z`, which contradicted this answer, and was corrected.
12. A preprocessor directive or disabled text — a conditional group or a `#pragma` pair — in front of a statement's `;` stays supported: the join of the `;` is refused across it, and the `;` keeps its line below the group, as on `main`; only a comment there is refused (12B). Hence a directive in front of the `;` of an expression body travels into the created statement as on `main`, and FMT-STRUCT-007, FMT-STRUCT-024, and FMT-INDENT-034's `;` behind a conditional group stay as they were.
13. A comment in front of the `;` of a property's, an indexer's, or an accessor's expression body stays supported: the formatter keeps these bodies (FMT-STRUCT-008), so the comment never reaches a statement (13A').
14. The CLI's reason texts are the table under *Visible output changes*, with the two `;` rows worded for the narrowed shapes: `a comment in front of the ; of a statement`, and `a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator` (14A).

### A getter block's `return` with a comment in front of its `;` (follows from 9A)

A get-only property or indexer whose getter block returns an expression with a delimited comment in front of the `return` statement's `;`, such as `public int B { get { return _value /* d */; } }`, is reported by RH3209 and RH3210 as on `main`, and its fix is no longer offered. No new rule decides this: the gap in front of a statement's `;` is one of the gaps answer 9 declares unsupported, so the getter as written holds a refused shape, and unchanged SHARED-GETONLY-006 withholds the fix for such a getter; SHARED-GETONLY-003 now states it for this comment and shows it as a no-fix case. Answer 13 does not reach it: it keeps a comment in front of the `;` of an expression body supported, the `;` the fix would write, but the fix is decided by the getter as written, whose `;` is a statement's.

### The space in front of a `foreach` statement's `in` (maintainer, this run)

15. The `in` of a `foreach` statement behind the `)` of a deconstruction gets one space in front of it: for the join (`foreach (var (a, b)⏎in ps)` becomes `foreach (var (a, b) in ps)`) and for code already on one line (`foreach (var (c, d)in ps)` becomes `foreach (var (c, d) in ps)`), as a new spacing rule (15B). The join alone would have written `(a, b)in`, and keeping it would have left the two forms of the same loop header spaced differently, depending on where the author broke the line.

### The space next to a query clause's keyword (maintainer, this run)

16. A query clause's keyword gets one space on each side of it inside its clause, for a token the join brings next to it and for code already on one line, as a new spacing rule (16A): `where⏎!b` and `where!b` become `where !b`, `orderby F(x)⏎descending` and `orderby F(x)descending` become `orderby F(x) descending`, `select⏎(x, x)` and `select(x, x)` become `select (x, x)`, `on F(x)⏎equals F(y)` becomes `on F(x) equals F(y)`, and `select⏎-x` becomes `select -x`. The join alone would have glued the keyword to a punctuation neighbour, and the same clause written on one line would have kept the author's spacing.

### A query keyword at a clause boundary (maintainer, this run)

17. The keyword that starts a query clause or a query continuation also gets one space in front of it, behind the last token of the clause in front (17B): `where (x > 0)select x` becomes `where (x > 0) select x`, `select F(x)into z` becomes `select F(x) into z`, `let n = F(x)where` becomes `let n = F(x) where`, and `where bs[0]select x` becomes `where bs[0] select x`. The token in front of a query's first `from` keeps its gap as on `main`: `new[] {from x in xs select x }` and `$"{from x in xs select x}"` are unchanged, and `(from` stays tight. Answer 16 covered only the gaps inside a clause; a keyword glued to the clause in front reads the same way, while the gap in front of the first `from` belongs to the construct around the query. A comment in a gap between two clauses stays supported, and the space is written between it and the keyword, as every spacing rule's decision is (FMT-SPACE-013): `where (x > 0)/*c*/select x` becomes `where (x > 0)/*c*/ select x` (decided on the role's recommendation under the maintainer's standing instruction in this run).

### Where the requirements live

The gap in front of a `foreach` statement's `in` and the gaps behind `stackalloc` are gaps of FMT-BREAK-041, next to the gap behind the `in` and the gaps behind `new`. Every other family is a requirement of its own, FMT-BREAK-048 to FMT-BREAK-054, one per answer, since each has its own reason and its own boundary in the syntax tree. Their refusals are rows of FMT-UNSUP-017, the requirement of the gaps the line-break phase joins, read from one place with the joins; no FMT-UNSUP requirement is added. The space in front of a `foreach` statement's `in` is a spacing decision, which the horizontal-spacing phase owns for every gap on one line, joined or written so (FMT-BREAK-031, FMT-SPACE-002), so it is a requirement of its own there, FMT-SPACE-029, and not part of the join; the space next to a query clause's keyword is FMT-SPACE-030 for the same reason. FMT-BREAK-015, FMT-BREAK-037, and FMT-BREAK-040 name the new owners of gaps they used to join or to list; FMT-INDENT-013, FMT-INDENT-034, and FMT-UNSUP-016 lose the comment-kept line inside a qualified name, which can no longer occur.

## Special cases

The declaration is measured against the run's plan without it: the joins of FMT-BREAK-041 and FMT-BREAK-048 to FMT-BREAK-054, with a comment, a directive, or disabled text in their gaps left supported.

### Deleted

- The refusal each new join would need: without the declaration, the join of each new gap would need a call of `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in the join that owns it (FMT-BREAK-001), or the join would write `i // c++;` and comment out code, and the line kept behind the comment would need its column from FMT-INDENT-034. With it, the precheck refuses every such gap, and the joins carry no refusal, as the joins of FMT-BREAK-041 already do — except the join of a statement's `;`, which keeps the refusal for a directive or disabled text in front of the `;` (answer 12) and needs none for a comment.
- The carry of a comment from in front of an expression body's `;` to the `;` of the created statement, in the conversion of an expression body into a block (`ExpressionBodyToBlockConverter`): every converted body — a method's, a constructor's, a finalizer's, an operator's, a conversion operator's, or a local function's — refuses such a comment, through the expression-body row of FMT-UNSUP-017 or its statement row, so the carry serves no input. The carry of a directive or disabled text there stays (answer 12).
- Spec text: FMT-STRUCT-006's clause that carries a comment from in front of the removed `;` into the created statement (the clause now carries only a directive or disabled text there, and a comment behind the `;` as before); FMT-INDENT-034's comment-kept line inside a qualified name and its example; FMT-INDENT-013's line inside an enum's underlying type and its qualified-name examples, since no line can start inside a name any more; FMT-UNSUP-016's pointer to FMT-INDENT-013 for the continuation of a qualified name; FMT-BREAK-041's listing of the gap in front of a `foreach`'s `in`, `return⏎;`, and `throw⏎;` among the gaps it keeps; FMT-UNSUP-017's and FMT-UNSUP-012's listing of `foreach (var y /* c */ in a)`, `return /* c */;`, `throw /* c */;`, and, for a method, `=> 1 /* c */;` among the comments that refuse nothing.

### Checked and kept

- `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and FMT-BREAK-001's refusal: they serve every join whose gaps the precheck does not refuse — the new join of a statement's `;`, across a directive or disabled text in front of it, which stays supported (answer 12), the joins of a list, a chain, and a constraint clause (`LineBreakListRewriter`, `ChainLineBreakRewriter`, `GenericConstraintLineBreakRewriter`), the `;` of a field (`DeclarationSemicolonLineBreakRewriter`, FMT-BREAK-009), and the `=` of a declarator.
- `ListElementInteriorJoinRewriter.CanJoin` and its refusal: they serve every other wrap inside a list element. The gaps of the new requirements inside a list element pass to their owners, as FMT-BREAK-041's do.
- `GenericConstraintLineBreakRewriter`'s refusal: it serves the colon, `new()`, `class?`, and the `<` of a constraint, where a comment stays supported.
- `BaseTypeListContributor` (FMT-INDENT-013): a line inside a base type still starts inside its type argument list behind a comment (`IEquatable< // c⏎B>`). It holds no code for an enum's underlying type of its own; only its documentation comment names that case.
- FMT-INDENT-034's continuation indent: it places every other line a comment or a line break no requirement joins keeps, such as the name behind a loop variable's type (`foreach (var⏎y in xs)`).
- FMT-UNSUP-004 and FMT-UNSUP-010: they refuse a comment or a directive anywhere in a variable or field declaration, a shape larger than these gaps, and keep their reason where both meet.
- RH5113's analyzer and fix: they serve the `;` of a member declaration, which FMT-BREAK-009 owns; analyzers do not consult the precheck.
- The conversion of an expression body into a block and `ExpressionBodyRewriteUtilities.BlocksRewrite` (FMT-STRUCT-007): with a comment in front of the `;` refused, the conversion needs no case for it, and its comment case is deleted (above); a balanced conditional group there still travels into the created statement, where a directive in front of the `;` is supported, and the predicate keeps serving the split conditional groups it decides; the analyzer rules decide by it as before.
- FMT-INDENT-034's `;` behind a conditional group: it places the `;` that a directive keeps below the group, for a statement as for a member declaration.

## Alternatives considered

- **Keep each line break as a continuation line** (option B or C of each question, the output of `main`) — rejected by the maintainer.
- **Join only the gaps the issues named** (option A of questions 2 and 5, option B of questions 6 and 8) — rejected by the maintainer: the same cause holds for the sibling gaps.
- **Leave a comment in the new gaps supported, the line kept behind it on a continuation line** (option B of question 9) — rejected by the maintainer: each join would need a refusal of its own.
- **Keep an expression body whose `;` follows a comment** (FMT-STRUCT-007, option B of question 10) — rejected by the maintainer: a guard in the conversion and in the analyzer rules' predicate for a rare input.
- **Refuse a directive or disabled text in front of a statement's `;` as well** (option A of question 12) — rejected by the maintainer: it refuses the conditional tail of a statement, which people write, to save one call in one join.
- **Refuse a comment in front of the `;` of every expression body, properties, indexers, and accessors included** (option A of question 13) — rejected by the maintainer: these bodies are kept, so the refusal deletes nothing.
- **Space a query keyword only inside its clause** (option A of question 17) — rejected by the maintainer: `where (x > 0)select x` glues the keyword as `select(x, x)` did.
- **Space every side of every query keyword, the gap in front of a query's first `from` included** (option C of question 17) — rejected by the maintainer: that gap belongs to the construct around the query, and `$"{ from x in xs select x}"` would be spaced on one side of the query only.
- **Join only the query gaps answer 2's list named** (option B of question 11) — rejected by the maintainer: `let⏎n`, `equals b⏎into g`, and `descending⏎, -n` share the cause.
- **All new gaps in FMT-BREAK-041** — not chosen: the requirement's list would mix families with different reasons, and its title already names eleven.
- **One change doc per issue** — not chosen: the four issues share one cause, a line break in a gap no requirement owned, and one declaration.
