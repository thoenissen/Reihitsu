# `orderby` clauses and the parts of a type join their line, and a comment in front of such a part is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-073, FMT-BREAK-074, FMT-INDENT-041, FMT-UNSUP-017 (three rows), FMT-UNSUP-024 (keeps its reason where both refuse), FMT-UNSUP-018 (clarified), FMT-BREAK-014 (clarified), FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-BREAK-037 (clarified), FMT-BREAK-041 (clarified), FMT-BREAK-048 (clarified), FMT-BREAK-054 (clarified), FMT-BREAK-056 (clarified), FMT-BREAK-063 (clarified), FMT-INDENT-013 (clarified), FMT-INDENT-034 (clarified), FMT-INDENT-035 (clarified), FMT-PIPE-035 (clarified), RH3005-009 (clarified), RH5101-003 (clarified), RH5102-003 (clarified), RH5107-003 (clarified), RH5108-003 (clarified), RH5109-003 (clarified), RH5303-005 (clarified), RH5304-004 (clarified), RH5305-004 (clarified), RH5306-004 (clarified), RH5308-004 (clarified), RH5403-003 (clarified), RH5404-003 (clarified), RH5417-003 (clarified), RH5419-004 (clarified), RH6011-001 (reason only), RH6015-001 (reason only) |
| Depends on | [unowned-gap-joins.md](unowned-gap-joins.md), [unsupported-declaration-head-trivia.md](unsupported-declaration-head-trivia.md) |

## What

Two families of gaps that the line-break phase left as written are now laid out:

- **The orderings of an `orderby` clause** stand on one line or on one line each (FMT-BREAK-073). A clause whose orderings each fit on one line becomes one line, on whichever side of a comma its line breaks stand and whatever its length. A clause becomes one ordering per line when an ordering itself spans several lines, or when a comment, a directive, or disabled text keeps a line break behind a comma; its later orderings align under the first (FMT-INDENT-041).
- **The `?` of a nullable type, the `*` of a pointer type, and the `<` of a type argument list** join the token in front of them wherever the type stands, and the type arguments of a generic method call join its name alike (FMT-BREAK-074).

A comment, a directive, or disabled text in one of the three gaps of the second family is declared unsupported, also on one line (three rows of FMT-UNSUP-017). A comment behind the comma of an `orderby` clause stays supported.

## Why

An ordering behind a line break stood four columns right of `orderby`, below nothing it belongs to, although `orderby` has the short list of any other clause (thoenissen/Reihitsu#2105). A `?`, a `*`, or a `<int>` on a line of its own reads as a conditional expression, an indirection, or a comparison, while the array brackets and the name of the same type were joined already, and the three gaps themselves were joined inside a list element (thoenissen/Reihitsu#2106). The line break tells the reader nothing in either family.

## Visible output changes

Every *before* is the output of `main` (6890905), produced with `scripts/format.sh` or `scripts/apply-fix.sh`.

### An `orderby` clause whose orderings each fit on one line

The clause `d` is the other side: an ordinary comment on one line with both orderings changes nothing.

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y,
                -y
                select y;
        var b = from y in xs
                orderby y
                , -y descending,

                y + 2
                select y;
        var c = from y in xs
                orderby y
                ,
                -
                y
                select y;
        var d = from y in xs
                orderby y, /* c */ -y
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y,
                    -y
                select y;
        var b = from y in xs
                orderby y
                    , -y descending,

                    y + 2
                select y;
        var c = from y in xs
                orderby y
                    ,
                    -y
                select y;
        var d = from y in xs
                orderby y, /* c */ -y
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, -y
                select y;
        var b = from y in xs
                orderby y, -y descending, y + 2
                select y;
        var c = from y in xs
                orderby y, -y
                select y;
        var d = from y in xs
                orderby y, /* c */ -y
                select y;
    }
}
```

### An `orderby` clause with an ordering that spans several lines

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y
                        + 1,
                -y, y + 2
                select y;
        var b = from y in xs
                orderby y,
                y
                + 1
                select y;
        var c = from y in xs
                orderby xs.Count(z => { return z > y; }), -y
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y
                        + 1,
                    -y, y + 2
                select y;
        var b = from y in xs
                orderby y,
                    y
                    + 1
                select y;
        var c = from y in xs
                orderby xs.Count(z =>
                                 {
                                     return z > y;
                                 }), -y
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y
                        + 1,
                        -y,
                        y + 2
                select y;
        var b = from y in xs
                orderby y,
                        y
                        + 1
                select y;
        var c = from y in xs
                orderby xs.Count(z =>
                                 {
                                     return z > y;
                                 }),
                        -y
                select y;
    }
}
```

A clause with a multi-line literal or comment inside an ordering, or with a nested conditional expression, whose branches the formatter puts on lines of their own, is laid out alike.

### An `orderby` clause with a comment or a directive that keeps a line break

The build does not define `DEBUG`; where it does, `y + 2,` is an ordering like the others and starts in their column.

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                -y, /* d */ y + 2
                select y;
        var b = from y in xs
                orderby y,
#if DEBUG
                y + 2,
#endif
                -y, y + 3
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                    -y, /* d */ y + 2
                select y;
        var b = from y in xs
                orderby y,
#if DEBUG
                y + 2,
#endif
                    -y, y + 3
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                        -y, /* d */
                        y + 2
                select y;
        var b = from y in xs
                orderby y,
#if DEBUG
                y + 2,
#endif
                        -y,
                        y + 3
                select y;
    }
}
```

A line that starts inside a later ordering moves with it:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                -y,
                /* d */ y + 2,
                ( // e
                y + 3)
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                    -y,
                    /* d */ y + 2,
                    ( // e
                        y + 3)
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from y in xs
                orderby y, // c
                        -y,
                        /* d */ y + 2,
                        ( // e
                            y + 3)
                select y;
    }
}
```

A documentation comment behind a comma on one line is moved onto a new line already today, and so keeps a line break:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y, /** c */ -y, y + 2
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y,

                    /** c */ -y, y + 2
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y,

                        /** c */ -y,
                        y + 2
                select y;
    }
}
```

### An `orderby` clause longer than 150 characters

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y ascending,
                xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(),
                xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
                select y;
    }
}
```

Before:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y ascending,
                    xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(),
                    xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
                select y;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y ascending, xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(), xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
                select y;
    }
}
```

### A nullable type, a pointer type, and a type argument list on two lines

```csharp
using System;
using System.Collections.Generic;

class C : List
    <int>
{
    int
        ? _a;

    List
        <int> P { get; set; }

    unsafe void M(object o)
    {
        int
            * p = null;
        int
            *
            * q = null;
        var a = (int

            ?)o;
        var b = sizeof(int
            *);
        var c = new List
            <int>();
        var d = typeof(Dictionary
            <,>);
        var e = o as int
            ? ?? 1;
        var f = new int
            ?[3];
        var g = Array.Empty
            <int>();
    }
}
```

Before:

```csharp
using System;
using System.Collections.Generic;

class C : List
          <int>
{
    int
        ? _a;

    List
        <int> P { get; set; }

    unsafe void M(object o)
    {
        int
            * p = null;
        int
            *
            * q = null;
        var a = (int

            ?)o;
        var b = sizeof(int
            *);
        var c = new List
            <int>();
        var d = typeof(Dictionary
            <,>);
        var e = o as int
            ? ?? 1;
        var f = new int
            ?[3];
        var g = Array.Empty
            <int>();
    }
}
```

After:

```csharp
using System;
using System.Collections.Generic;

class C : List<int>
{
    int? _a;

    List<int> P { get; set; }

    unsafe void M(object o)
    {
        int* p = null;
        int** q = null;
        var a = (int?)o;
        var b = sizeof(int*);
        var c = new List<int>();
        var d = typeof(Dictionary<,>);
        var e = o as int? ?? 1;
        var f = new int?[3];
        var g = Array.Empty<int>();
    }
}
```

The `?` of a conditional expression behind a type test, the `<` of a type parameter list, and the `*` and the `<` of a function-pointer type are not joined; they are laid out as before.

### An argument list and an index list around a one-line interpolation before C# 11

A correction: the unchanged requirements FMT-BREAK-044, FMT-BREAK-012, FMT-BREAK-013, and FMT-BREAK-014 already demand this output. Before C# 11, the formatter writes no line break into an interpolation of a `$"..."` string. An element that holds an attributed local function in such an interpolation therefore stays on one line, alone or inside a list nested in the interpolation. The formatter counted the line break it would write behind the attribute list elsewhere, and so split the argument list or left the index list wrapped.

Input, formatted with `--lang-version 10`:

```csharp
using System;
using System.Linq;

class C
{
    int this[int a, int b] => a + b;

    void M(int[] xs)
    {
        var a = N($"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length, 1);
        var b = this[$"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length,
                     1];
        var c = N($"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length, 1);
        var d = this[$"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length,
                     1];
    }

    int N(int a, int b)
    {
        return a + b;
    }
}
```

Before (`main`, c4d9a26):

```csharp
using System;
using System.Linq;

class C
{
    int this[int a, int b] => a + b;

    void M(int[] xs)
    {
        var a = N($"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length,
                  1);
        var b = this[$"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length,
                     1];
        var c = N($"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length,
                  1);
        var d = this[$"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length,
                     1];
    }

    int N(int a, int b)
    {
        return a + b;
    }
}
```

After:

```csharp
using System;
using System.Linq;

class C
{
    int this[int a, int b] => a + b;

    void M(int[] xs)
    {
        var a = N($"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length, 1);
        var b = this[$"{xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })}".Length, 1];
        var c = N($"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length, 1);
        var d = this[$"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length, 1];
    }

    int N(int a, int b)
    {
        return a + b;
    }
}
```

An `orderby` clause with such an ordering is laid out as one with one-line orderings. An element whose line breaks are really written spans several lines as before: from C# 11 on, and in an interpolation of a `$@"..."` string that no `$"..."` interpolation contains.

### A comment, a directive, or disabled text in front of the `?`, the `*`, or the `<`

The file is left unchanged, and the CLI reports the first such place and exits with code 2, in the form `error: <file>(<line>,<column>): unsupported syntax: <reason>. The file was left unchanged.` The table is complete:

| Place | Reason |
|---|---|
| In front of the `?` of a nullable type | `a comment or directive in front of the ? of a nullable type` |
| In front of the `*` of a pointer type | `a comment or directive in front of the * of a pointer type` |
| In front of the `<` of a type argument list | `a comment or directive in front of the < of a type argument list` |

```csharp
using System;
using System.Collections.Generic;

class C
{
    unsafe void M(object o)
    {
        var a = (int /* c1 */ ?)o;
        var b = sizeof(int /* c2 */ *);
        var c = new List /* c3 */ <int>();
        var d = Array.Empty // c4
            <int>();
        var e = typeof(Dictionary /* c5 */ <,>);
        var f = new List
#if DEBUG
            <int>();
#else
            <long>();
#endif
    }
}
```

Before:

```csharp
using System;
using System.Collections.Generic;

class C
{
    unsafe void M(object o)
    {
        var a = (int /* c1 */?)o;
        var b = sizeof(int /* c2 */ *);
        var c = new List /* c3 */<int>();
        var d = Array.Empty // c4
            <int>();
        var e = typeof(Dictionary /* c5 */<,>);
        var f = new List
#if DEBUG
            <int>();
#else
            <long>();
#endif
    }
}
```

After: refused at `(8,22)`, `a comment or directive in front of the ? of a nullable type`. Each other comment alone, and the conditional group in every build, refuses the file as well, with the reason of its place.

In a declaration's type such a comment is refused on `main` already, and the reason stays: `int /* c */ ? Get()` gives `a comment or directive inside a declaration's type`, and `int /* c */ ? n = null;` gives `a comment between a variable declaration's own tokens`. The change declares nothing behind the `<`: a comment there stays supported in `new List</* c */ int>()`, and stays refused in a declaration's type (`List</* c */ int> P { get; set; }`, FMT-UNSUP-024) and in a list of omitted type arguments (FMT-UNSUP-018).

### Code fixes

A code fix writes these layouts only in the code it hands to the formatter, and how far depends on what its rule's spec keeps:

- A fix that formats a whole node, such as the block body RH3202 writes or the property RH5401 reports, writes these layouts for each `orderby` clause and each of the three gaps inside that node. Code outside the node stays as written.
- A fix that lays out a construct around its parts (SHARED-FIX-013), such as RH5403, RH5404, and RH5102, writes no line break into a part and removes only the ones a join removes there. The three gaps are joined. An `orderby` clause inside a part is joined when each of its orderings stands on one line as the fix leaves it, also where formatting the document would write a line break into one of them and so wrap the clause, apart from the exception FMT-PIPE-035 (*Joins inside a part*) states; an index list in a part is judged alike, before and after the change. Any other clause inside a part gets no new line break, keeps the ones behind its commas, and moves only with its part, except in a part that FMT-PIPE-035 does not let keep its code: that part is formatted as in the document.

The cases below were run with `scripts/apply-fix.sh`, on `main` for their *before* and with the change for their *after*.

RH5403 (statement must not be on a single line) lays out the statement that holds the reported block. Its header is a part, in which the line break behind the comma is joined:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y,
            -y select y) { M(xs); }
    }
}
```

Before: the header keeps its line break.

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y,
            -y select y)
        {
            M(xs);
        }
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y, -y select y)
        {
            M(xs);
        }
    }
}
```

The formatter would write the block of a lambda in an ordering over several lines, and a document with this clause keeps it wrapped (*An `orderby` clause with an ordering that spans several lines*). The fix leaves the block of the first statement on its line, so it joins the clause; the block of the second is written over several lines, so the line break behind it stays:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }),
            -y select y) { M(xs); }
        foreach (var x in from y in xs orderby y, xs.Count(z =>
            {
                return true;
            }),
            -y select y) { M(xs); }
    }
}
```

Before: both headers keep their line breaks.

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }),
            -y select y)
        {
            M(xs);
        }
        foreach (var x in from y in xs orderby y, xs.Count(z =>
            {
                return true;
            }),
            -y select y)
        {
            M(xs);
        }
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }), -y select y)
        {
            M(xs);
        }
        foreach (var x in from y in xs orderby y, xs.Count(z =>
            {
                return true;
            }),
            -y select y)
        {
            M(xs);
        }
    }
}
```

Apart from the exception FMT-PIPE-035 (*Joins inside a part*) states, the same holds for every ordering that is written on one line and that only the formatter would split, such as one with an anonymous method, a nested conditional expression, a switch expression, an initializer, or a `with` expression. A blank line behind the comma is removed with the line break. Formatting the document afterwards writes one ordering per line, without that blank line.

The same header with a comment behind the comma, `orderby y, // c⏎-y`, keeps its line break and the written column of `-y`, before and after the change (RH5403-003).

RH3202 (expression-style methods should not be used) formats only the block body it writes. Everything in front of the `=>` stays as written (SHARED-BODY-003), so the line break in the return type of `N` stays:

```csharp
using System.Linq;

class C
{
    int[] M(int[] xs) => (from y in xs orderby y,
                          -y select y).ToArray();

    int
        ? N() => 1;
}
```

Before:

```csharp
using System.Linq;

class C
{
    int[] M(int[] xs)
    {
        return (from y in xs orderby y,
            -y select y).ToArray();
    }

    int
        ? N()
    {
        return 1;
    }
}
```

After:

```csharp
using System.Linq;

class C
{
    int[] M(int[] xs)
    {
        return (from y in xs orderby y, -y select y).ToArray();
    }

    int
        ? N()
    {
        return 1;
    }
}
```

RH5404 (element must not be on a single line) lays out the type. Its members are parts, in which the line breaks in front of the `?` and the `<` are joined:

```csharp
using System.Collections.Generic;

class C { int
        ? P { get; set; } List
        <int> _a; }
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    int
  ? P { get; set; }

    List
        <int> _a;
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    int? P { get; set; }
    List<int> _a;
}
```

RH5102 (arguments should be on a single line or on separate lines) lays out the argument list, whose arguments are parts, so `N(1, from y in xs orderby y,⏎-y select y)` becomes `N(1, from y in xs orderby y, -y select y)`; on `main` it becomes one argument per line with the `-y` on a line of its own below `from`.

RH5401 (expression-style get-only properties should be single lined) and RH5419 (expression-style get-only indexers should be single lined) offer their fix only where the formatter puts the member on one line. A member whose type is split at one of the three gaps now gets it:

```csharp
using System.Collections.Generic;

class C
{
    List
        <int> B
        => null;
}
```

Before: reported, no fix offered.

After:

```csharp
using System.Collections.Generic;

class C
{
    List<int> B => null;
}
```

RH5419 on `int⏎? this[int a]⏎=> a;`, `List⏎<int> this[int a,⏎int b] => null;`, and `int I⏎<int>.this[int a,⏎int b] => 1;` changes alike (RH5419-004).

The correction for lists around a one-line interpolation before C# 11 reaches the fixes as well. A fix that formats a whole node, such as RH3202, writes the lists as shown there. RH5307 (indexer bracketed arguments should be single lined) reports the wrapped index lists `b` and `d` shown there; its fix changed nothing on `main` and now joins them. A fix that keeps the parts, such as RH5403, joins an index list or an `orderby` clause with such an element inside a part, where `main` kept the line break.

Every code fix whose formatted node holds a comment, a directive, or disabled text in one of the three gaps is withheld (SHARED-FIX-010); its diagnostic stays. RH5403 on this input is offered on `main` and is not offered after the change:

```csharp
using System;

class C
{
    int[] M(bool b)
    {
        if (b) { return Array.Empty /* c */ <int>(); }

        return null;
    }
}
```

RH3103 (use shorthand for nullable types) edits text and formats nothing, so its fix does not change: `typeof(Nullable<int /* b */>)` still becomes `typeof(int /* b */?)`. The formatter then refuses that result, as it already refuses the same comment in a declaration's type.

No diagnostic and no rule page changes. The fixes lose their action only for the refused shapes, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

## Special cases

The declaration is measured against the change without it: the joins of FMT-BREAK-074 with a comment, a directive, or disabled text in their gaps left supported.

### Deleted

- The refusal each of the three joins would need: without the declaration, the join of each gap needs a check for a comment, a directive, or disabled text in the gap (`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, FMT-BREAK-001), and the line kept behind the comment needs its column from FMT-INDENT-034. With it, the precheck refuses the input and the joins carry no check.
- Spec text: FMT-BREAK-037's own join in front of the `<` of a type argument list, with the comment that kept it, and RH6011-001's claim that the formatter removes the space between a comment and the `<` of a type argument list.

No code that exists on `main` serves only these gaps, so none is deleted; the maintainer chose to declare them on the special case they save.

### Checked and kept

- `ListElementInteriorJoinRewriter`'s refusal to join across a comment: it serves every other wrap inside a list element.
- `GenericConstraintLineBreakRewriter`'s refusal: it serves the type parameter, the colon, `new()`, `class?`, and `allows ref struct` of a constraint clause, where a comment stays supported.
- The alignment of a wrapped type argument list under its first argument (FMT-INDENT-015): a comment inside the list, behind its `<`, stays supported outside a declaration's type, as in `new List</* c */ int>()`.
- FMT-UNSUP-024, FMT-UNSUP-004, and FMT-UNSUP-010: they refuse a comment or a directive anywhere in a declaration's type or a variable declaration, a shape larger than the three gaps, and keep their reasons where both meet.
- The spacing of the `?` and the `<` (FMT-SPACE-005) and the place of a comment in a gap on one line (FMT-SPACE-013): they serve the gaps without a comment, the `<` of a type parameter list, and every other token pair.
- The check for a comment, a directive, or disabled text behind the comma of an `orderby` clause (FMT-BREAK-073): such a comment stays supported, and the check decides the clause's layout.

## Decisions

The maintainer answered each question of this change with the recommended option.

### An ordering behind a comma is joined (maintainer)

An ordering behind a comma on the next line is joined, `orderby y, -y`, as any other short list.

### The three gaps of a type are joined (maintainer)

A nullable type's `?`, a pointer type's `*`, and a type argument list are joined onto the token in front of them. It is one type, so the line break tells the reader nothing. The list of the three gaps is complete: the `<` of a type parameter list and the `*` and `<` of a function-pointer type are not part of it.

### A comma that starts the next line is joined as well (maintainer)

A comma that starts the next line, alone or with its ordering, is joined like a line break behind it. This replaces the part of answer 11A of [unowned-gap-joins.md](unowned-gap-joins.md) that kept `orderby n⏎, -n` as written: the same list would otherwise be laid out differently depending on the side of the comma the line break stands on.

### An ordering over several lines wraps the clause (maintainer)

The clause then gets one ordering per line, under the first one, as an argument list. A line break inside an ordering that the formatter removes does not count.

### A comment or a directive that keeps a line break wraps the clause (maintainer)

The layout is the same, one ordering per line under the first one. A comment on one line with the ordering behind it (`orderby y, /* c */ -y`) changes nothing. A documentation comment there (`orderby y, /** c */ -y`) already goes onto a new line before the line breaks are decided, so it keeps a line break and wraps the clause.

### A fix that keeps an ordering on one line joins its clause (maintainer)

A fix that keeps the parts of its construct judges each ordering as it leaves it. It joins an `orderby` clause whose orderings each stand on one line, also when the formatter would split one of them later, as it does for an index list; a blank line behind the comma is lost. An ordering written over several lines keeps the line break.

### An attributed local function in an ordering keeps the clause wrapped

The decision above does not reach a clause with an ordering on one line that holds a local function with an attribute list. A fix that keeps the parts treats it like a clause with an ordering written over several lines, so the line break behind a comma stays, and it does not join an index list with such an element either; FMT-PIPE-035 (*Joins inside a part*) states the cause. Such code is rare, and joining it would need the line-break phase to predict which of its own line breaks the part gives back. This does not hold where the local function stands in an interpolation that cannot hold a line break (next decision).

### A line break withheld from an interpolation does not count for any list

Before C# 11, whether an element holds a line break is judged without the ones FMT-BREAK-044 withholds from a `$"..."` interpolation, for an `orderby` clause, an argument list, and an index list alike. The clause needs it, since the change would otherwise split a clause that `main` leaves on one line. The two lists had the same defect on `main`; one judgment serves all three, and correcting it for the clause alone would have kept the defect in the lists. The unchanged requirements demand each output, so none was a question to the maintainer.

### The length of the joined line does not matter (maintainer)

The clause is joined whatever the length of the line, as every other join of the formatter is. Wrapping long lines is separate work that can cover every construct alike.

### The type arguments of a method call are joined too (maintainer)

`Array.Empty⏎<int>()` becomes `Array.Empty<int>()` everywhere, as it already did inside an argument list.

### A comment in front of the `?`, the `*`, or the `<` is unsupported (maintainer)

Declared in this change, with the three reasons above; the list is complete. Where such a comment is refused today, its reason stays.

### Where the requirements live

The two families are two requirements, FMT-BREAK-073 with the lists and FMT-BREAK-074 with the joins, since each has its own reason and boundary. The column of the later orderings is a requirement of its own, FMT-INDENT-041, instead of an exception inside FMT-INDENT-034. Each gap of FMT-BREAK-074 is decided by the node that owns the token, not by the kind of the token or by where the type stands. The refusals are rows of FMT-UNSUP-017, the requirement of the gaps the line-break phase joins.

## Alternatives considered

- **Keep the line break in front of an ordering's comma** — rejected by the maintainer: the layout would depend on the side of the comma.
- **Join an ordering that spans several lines, or leave its clause as written** — rejected by the maintainer: joined behind `+ 1,` or `}),`, the next ordering is easy to miss.
- **Join every other ordering where a comment keeps one line break** — rejected by the maintainer: a clause that cannot be one line reads best with its orderings under each other.
- **One ordering per line where the joined line would exceed the maximum line length** — rejected by the maintainer: it would be the first join to look at a length.
- **Leave the type arguments of a method call as written** — rejected by the maintainer: `<int>` on its own line reads as a comparison.
- **Leave a comment in front of the `?`, the `*`, or the `<` supported** — rejected by the maintainer: each join would need a refusal of its own, and the token behind the comment would stay alone on a line.
- **Keep the line break of a clause in a part where only the formatter would split an ordering** — rejected by the maintainer: the clause would differ from an index list in the same place.
