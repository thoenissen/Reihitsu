# A comment does not touch code

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH6025-001, RH6025-002, RH6025-003, RH6025-004, SHARED-TOUCH-001, SHARED-TOUCH-002, SHARED-TOUCH-003, SHARED-TOUCH-004, FMT-SPACE-046, FMT-SPACE-001, FMT-SPACE-002, FMT-SPACE-008, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-016, FMT-SPACE-019, FMT-SPACE-030, FMT-SPACE-033, FMT-SPACE-042, FMT-SPACE-045, FMT-PIPE-010, FMT-PIPE-017, FMT-PIPE-024, FMT-STRUCT-026, FMT-SWITCH-007, SHARED-FIX-007, SHARED-SPACING-001, RH5111-006 |
| Depends on | [Spacing rules do not report a gap that touches a comment](spacing-next-to-comments.md), [One space behind a comment that follows an opening bracket or a `->`](space-behind-bracket-comment.md) |

## What

- **A new rule, RH6025 "Comments must not touch code".** It reports a comment that shares a line with code and has no whitespace between itself and the token next to it. Its code fix, with Fix All, puts one space there.
- **The formatter does the same (FMT-SPACE-046).** Until now it only collapsed the whitespace in front of a comment and never inserted any, and it left a gap with a line break alone, such as the one in front of a `//` comment behind code.
- **One decision for both.** The new shared spec SHARED-TOUCH states when a comment touches code, and on which side of which token it may. A comment may touch a token on the side on which the token itself takes no space next to code (SHARED-TOUCH-002), or is usually written without one where the formatter keeps the author's spacing (SHARED-TOUCH-003).
- **A comma has no exception behind it (SHARED-TOUCH-004).** The formatter now spaces the comma of an interpolation's alignment and of a rank-only array specifier like any other comma when a comment stands behind it (FMT-SPACE-008).
- **A code fix that formats code writes the space only inside the code it changes (FMT-PIPE-010, SHARED-FIX-007).** A comment that touches that code from outside stays as written and keeps its own RH6025 diagnostic.

Not changed: whitespace that is there, however wide; the gap between two comments; a documentation comment that documents a declaration; a comment inside a directive; which files the formatter refuses; and what RH6001 to RH6024 report.

## Why

A comment glued to code is hard to read. Since the spacing rules stopped reporting a gap that touches a comment, no rule has reported the missing space. The maintainer asked for a rule of its own about the comment.

## Visible output changes

In each block below, RH6025 reports every comment that differs between *Before* and *After*, once per comment and located on it. *After* is what its code fix writes. The formatter writes the same, except in a file it refuses.

### RH6025 and the formatter — a comment next to a name, an operator, or a statement

Before:

```csharp
class C
{
    int M(int a, int b)
    {
        a = a/* c */+ b;
        a = a /* c */+ b;
        a = a/* one *//* two */ + b;
        a = a/* one *//* two */+ b;
        a = a /* c */ + b;    // wide
        /* c */M(a, b);
        M(a, b);/* open
        close */M(b, a);// c

        return a;
    }
}/* last */
```

After:

```csharp
class C
{
    int M(int a, int b)
    {
        a = a /* c */ + b;
        a = a /* c */ + b;
        a = a /* one *//* two */ + b;
        a = a /* one *//* two */ + b;
        a = a /* c */ + b;    // wide
        /* c */ M(a, b);
        M(a, b); /* open
        close */ M(b, a); // c

        return a;
    }
} /* last */
```

### RH6025 and the formatter — a comment next to a token that takes no space on that side

Before:

```csharp
using System.Collections.Generic;

class A : System.Attribute;

class C
{
    [return:/* c */A/* d */]
    int M(int/* c */? n = null, int b/* c */= 0)
    {
        return b;
    }

    void N(int a, int[] v, string s, object o)
    {
        M(/* c */a/* d */);
        M(/* c */);
        a = v[/* c */a/* d */];
        a = v[/* c */..2]/* d */.Length;
        a = v[1/* c */../* d */2].Length + v[1../* c */].Length;
        a = s/* c */./* d */Length;
        s = s/* c */?.Trim();
        a/* c */++;
        a = -/* c */-a;
        a = a -/* c */a;
        N/* c */(a, v, s, o);
        o = typeof/* c */(int);
        o = new/* c */List</* c */int/* d */>/* e */();
        M(n/* c */: 1, b:/* c */2);
        global/* c */::/* d */System.Console.WriteLine();
        L:/* c */;

        for (/* c */;;)
        {
            if/* c */(a > 1)
            {
                return/* c */;
            }
        }
    }
}
```

After:

```csharp
using System.Collections.Generic;

class A : System.Attribute;

class C
{
    [return: /* c */ A /* d */]
    int M(int /* c */? n = null, int b /* c */ = 0)
    {
        return b;
    }

    void N(int a, int[] v, string s, object o)
    {
        M(/* c */ a /* d */);
        M(/* c */);
        a = v[/* c */ a /* d */];
        a = v[/* c */ ..2] /* d */.Length;
        a = v[1 /* c */../* d */ 2].Length + v[1.. /* c */].Length;
        a = s /* c */./* d */ Length;
        s = s /* c */?.Trim();
        a /* c */++;
        a = -/* c */ -a;
        a = a - /* c */ a;
        N /* c */(a, v, s, o);
        o = typeof /* c */(int);
        o = new /* c */ List</* c */ int /* d */> /* e */();
        M(n /* c */: 1, b: /* c */ 2);
        global /* c */::/* d */ System.Console.WriteLine();
        L: /* c */ ;

        for (/* c */;;)
        {
            if /* c */ (a > 1)
            {
                return /* c */;
            }
        }
    }
}
```

The formatter refuses this file before and after the change, as it does every file with a comment in a gap it does not support.

### RH6025 and the formatter — a comment next to `~`, a label's colon, a cast, an interpolation's braces, and other tokens the formatter does not space

Before:

```csharp
class C
{
    ~/* c */C()
    {
    }

    void M<T>(int a, int b, object o, string s)
        where T : class/* c */?
    {
        switch (a)
        {
            case 1/* c */:
                break;
        }

        goto L;
        L/* c */: a = (int)/* c */b;
        s = $"{/* c */a/* d */}";
        s = $"{a/* c */:N2}";
        s = $"{a/* c */+ b}";
        o = o is P/* c */(1, 2);
    }
}

record P(int X, int Y);
```

After:

```csharp
class C
{
    ~/* c */ C()
    {
    }

    void M<T>(int a, int b, object o, string s)
        where T : class /* c */?
    {
        switch (a)
        {
            case 1 /* c */:
                break;
        }

        goto L;
        L /* c */: a = (int) /* c */ b;
        s = $"{/* c */ a /* d */}";
        s = $"{a /* c */:N2}";
        s = $"{a /* c */ + b}";
        o = o is P /* c */(1, 2);
    }
}

record P(int X, int Y);
```

The formatter refuses this file because of the cast; it writes the other lines as shown in a file without it.

### RH6025 and the formatter — a comment behind a comma that takes no space next to code

Before:

```csharp
class C
{
    void M(int a, object o, string s)
    {
        s = $"{a,/* c */5}";
        s = $"{a/* c */,5}";
        o = typeof(int[,/* c */]);
        o = typeof(int[/* c */,/* d */,]);
    }
}
```

After:

```csharp
class C
{
    void M(int a, object o, string s)
    {
        s = $"{a, /* c */ 5}";
        s = $"{a /* c */,5}";
        o = typeof(int[, /* c */]);
        o = typeof(int[/* c */, /* d */,]);
    }
}
```

Until now, the formatter also removed a space the author wrote behind such a comment: `{a, /* c */ 5}` became `{a, /* c */5}`. It now stays.

### RH6025 and the formatter — a comment in front of other brackets, and in front of an empty statement below its label

Before:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(int a, int[] v, object o, (int, int) t)
    {
        Span<int> s = stackalloc/* c */[] { 1 };
        Span<int> u = stackalloc int/* c */[3];
        v = new/* c */[] { 1 };
        o = new Dictionary<int, int> {/* c */[1] = 2 };
        var/* c */(x, y) = t;

        if (t is/* c */(1, 2) && v is/* c */[1])
        {
            M(/* c */(a), v, o, t);
        }

        goto L;
        L:
        /* c */;
    }
}
```

After:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(int a, int[] v, object o, (int, int) t)
    {
        Span<int> s = stackalloc /* c */ [] { 1 };
        Span<int> u = stackalloc int /* c */[3];
        v = new /* c */[] { 1 };
        o = new Dictionary<int, int> { /* c */ [1] = 2 };
        var /* c */ (x, y) = t;

        if (t is /* c */ (1, 2) && v is /* c */ [1])
        {
            M(/* c */ (a), v, o, t);
        }

        goto L;
        L:
        /* c */ ;
    }
}
```

The formatter refuses this file before and after the change, because of the comments behind `stackalloc`, `new`, `var`, and `is` and in front of the `[` of `int[3]`. In a file without those lines, it writes the call and the empty statement as shown, and the initializer on several lines, as before, with `{ /* c */` on its first line.

### RH6025 and the formatter — a comment in front of a declaration

Before:

```csharp
class C
{
    /** documents */int _a;

    /*** remark ***/int _b;
}
```

After:

```csharp
class C
{
    /** documents */int _a;

    /*** remark ***/ int _b;
}
```

### The formatter — a whole file

Input:

```csharp
using System;// a

/* b */class C// c
{
    int _x;// d

    ~/* e */C()
    {
    }

    int M(int a, int b)
    {
        int x = 1;// f
        int y = 2;    // wide
        x = a/* g */+ b;
        M(a/* h */, b);
        M(a,/* i */b);
        M(a,// j
          b/* k */);
        M( /* l */ a, b/* m *//* n */);
        /* o */M(a, b);
        int[] v = new[] {/* p */1/* q */};

        switch (x)
        {
            case 1/* r */:// s
                M(a, b);
                break;
        }

        return x;
    }
}
```

Before:

```csharp
using System;// a

/* b */class C// c
{
    int _x;// d

    ~/* e */C()
    {
    }

    int M(int a, int b)
    {
        int x = 1;// f
        int y = 2;    // wide
        x = a/* g */ + b;
        M(a/* h */, b);
        M(a,/* i */ b);
        M(a,// j
          b/* k */);
        M( /* l */ a, b/* m *//* n */);
        /* o */M(a, b);

        int[] v = new[] {/* p */ 1/* q */ };

        switch (x)
        {
            case 1/* r */:// s
                M(a, b);
                break;
        }

        return x;
    }
}
```

After:

```csharp
using System; // a

/* b */ class C // c
{
    int _x; // d

    ~/* e */ C()
    {
    }

    int M(int a, int b)
    {
        int x = 1; // f
        int y = 2;    // wide
        x = a /* g */ + b;
        M(a /* h */, b);
        M(a, /* i */ b);
        M(a, // j
          b /* k */);
        M( /* l */ a, b /* m *//* n */);
        /* o */ M(a, b);

        int[] v = new[] { /* p */ 1 /* q */ };

        switch (x)
        {
            case 1 /* r */: // s
                M(a, b);
                break;
        }

        return x;
    }
}
```

A line that becomes longer than the maximum line length by an inserted space is wrapped as any other such line (FMT-BREAK-077).

### Code fixes that format code

A code fix that formats code writes the space as the formatter does, but only inside the code it changes (SHARED-FIX-007). A comment that touches that code from outside, in front of its first token or behind its last one, stays as written, and RH6025 keeps reporting it (FMT-PIPE-010). RH3202, RH5111, and RH7101 are examples; every other fix that formats code changes the same way.

```csharp
class C
{
    int[] A { get; } = new int[1];

    private int _x = Offset(1/* c */), _y;

    int N(int a) => Offset(a/* c */);// d

    static int Offset(int value)
    {
        return value;
    }

    void M()
    {
        A[0/* i */]
            = 1;
    }
}
```

| Code fix | Before | After |
|---|---|---|
| RH3202, for `N` | `return Offset(a/* c */);` and `}// d` | `return Offset(a /* c */);` and `}// d` |
| RH5111, for the assignment | `A[0/* i */] = 1;` | `A[0 /* i */] = 1;` |
| RH7101, for `_x` and `_y` | `private int _x = Offset(1/* c */);` | `private int _x = Offset(1 /* c */);` |

### The RH5111 fix — a wrapped link behind a receiver with extra or missing spaces

The fix of an assignment behind a `?.` leaves the code in front of the assignment as written. A wrapped link now stands under the `?` where it is in the result; until now, it stood where the `?` would be after formatting that code as well. RH5111-006 demanded this before, so the change brings the fix back to it.

Input:

```csharp
class A
{
    public A B;
    public A this[int i, int j] => null;
    public int C;

    public static A operator +(A x, A y)
    {
        return x;
    }
}

class D
{
    void M(A a)
    {
        a  .B?.B
           .C =
            5;
        a[0,  1]?.B
           .C =
            5;
        (a+a)?.B
           .C =
            5;
        a/* c */ ?.B
           .C =
            5;
    }
}
```

Before:

```csharp
class A
{
    public A B;
    public A this[int i, int j] => null;
    public int C;

    public static A operator +(A x, A y)
    {
        return x;
    }
}

class D
{
    void M(A a)
    {
        a  .B?.B
           .C = 5;
        a[0,  1]?.B
               .C = 5;
        (a+a)?.B
               .C = 5;
        a/* c */ ?.B
                .C = 5;
    }
}
```

After:

```csharp
class A
{
    public A B;
    public A this[int i, int j] => null;
    public int C;

    public static A operator +(A x, A y)
    {
        return x;
    }
}

class D
{
    void M(A a)
    {
        a  .B?.B
             .C = 5;
        a[0,  1]?.B
                .C = 5;
        (a+a)?.B
             .C = 5;
        a/* c */ ?.B
                 .C = 5;
    }
}
```

### The texts of RH6025

| Text | Value |
|---|---|
| Title | `Comments must not touch code` |
| Message | `Comments must not touch code` |
| Code-fix title | `Fix comment spacing` |

The rule page `documentation/rules/RH6025.md` and the rule's row in the package's README are new. No other rule page changes.

## Decisions

### Every opening and closing bracket is an exception

The maintainer named a comment directly behind `(` and a `,` directly behind a comment as exceptions, and chose the same for every bracket: `(`, `[`, and the `<` of a type argument list, a type parameter list, or a function pointer in front of a comment, and `)`, `]`, and `>` behind one. A brace is none, because it has a space next to code: `new[] { /* c */ 1 /* d */ }`.

### The `;` is an exception, like the `,`

The maintainer chose `return /* c */;`. The `;` of an empty statement behind a label is no exception, because it has a space in front of it without a comment too: `L: /* c */ ;`. The maintainer excepted it without a condition, so the space is also needed where the comment or the `;` stands on a line below the label.

### Every token written without a space is an exception on that side

The maintainer chose the exception for the side on which a token takes no space next to code: `s /* c */./* c */ Length`, `a /* c */++`, `-/* c */ b`, `M /* c */(a)`. Two cases follow from this reason. The `..` of a range is an exception only on the side of a written operand; on the other side it starts or ends a value: `v[/* c */ ..2]` and `v[1.. /* c */]`. And the space of `- -a` only keeps two operators apart, which the comment does as well: `-/* c */ -a`.

### `~`, a label's colon, and other usual tight forms are exceptions, a cast is not

Where the formatter keeps the author's spacing next to code, the maintainer chose the exception for `~C()`, `case 1:`, and `L:`, because these are the usual forms, and none for a cast, which is written both ways: `(int) /* c */ b`. The same reason decides the other tokens whose spacing the formatter keeps: the `*` of a pointer type or a function pointer, the `?` of a `class?` constraint, and the `(` of a positional pattern behind its type.

### An interpolation's braces and its format colon are exceptions

The maintainer chose `{/* c */ a /* d */}` and `{a /* c */:N2}`: the braces enclose the value as brackets do.

### A comma that takes no space is spaced like any other in front of a comment

The maintainer chose `{a, /* c */ 5}` and `int[, /* c */]`, against the recommendation to leave both as written. This replaces, for a comment behind the comma, the decision that the alignment comma of an interpolation stays tight ([One space behind a comment that follows an opening bracket or a `->`](space-behind-bracket-comment.md)). Without a comment, `{a,5}` and `int[,]` stay tight.

### A code fix adds the space only inside the code it changes

The maintainer chose that a comment directly behind the code a fix changes stays glued to it: the RH3202 fix writes `return Offset(a /* c */);` and `}// d`. The fix leaves a comment outside the code it changes as the author wrote it, and that comment has its own diagnostic and its own fix. A comment directly in front of the changed code stays as well.

### In front of the code a fix changes, the spacing stays as written during the layout too

A fix that lays out its code as a part of the code around it writes back only its own part. When the formatter spaced the code in front of that part during the layout, a line of the part could be aligned to a space that is not written, the one a comment lacks included. It now leaves all spacing in front of the part alone, not only the space next to a comment, because the space a comma or an operator lacks misplaces the line in the same way (FMT-PIPE-017).

### The texts and the rule page

The maintainer chose `Comments must not touch code` as title and message, as the neighbouring spacing rules use their title as the message, and `Fix comment spacing` as the title of the code fix, and accepted the rule page as it is.

### A bracket that has a space in front of it next to code is no exception

The exception in front of a bracket covers the brackets in front of which a requirement removes the space, not every bracket that belongs to the code in front of it: `stackalloc [] { 1 }` is written with a space, so the comment gets one too, `stackalloc /* c */ [] { 1 }`.

### A comment that starts with `/***` is an ordinary comment

The compiler never reads such a comment as documentation, so RH6025 reports it and the formatter spaces it also in front of a declaration, whether or not the project parses documentation comments. The maintainer chose the same reading for RH5104 ([RH5104 treats every kind of comment alike](rh5104-comment-kinds.md)).

### Decided by the token, not by the pair

The formatter's spacing rules decide a pair of tokens, and a gap without a space can come from either one. Whether a comment may touch a token is decided by that token alone, so `M/* c */(a)` gets a space behind the `M` and none in front of the `(`. The tables of SHARED-TOUCH-002 and SHARED-TOUCH-003 name the tokens by the requirement that makes them tight.

### The fix does not format

The RH6025 fix inserts the space and lays out nothing, so it is offered also in a file the formatter refuses, and it changes only the gap its diagnostic is about.

## Alternatives considered

- **Only `(` and `,` are exceptions** — rejected by the maintainer: `M(a, b /* d */ )` and `s /* c */ . /* c */ Length` would space tokens that are tight everywhere else.
- **Closing brackets, the `;`, or tokens such as `.` and `++` are no exceptions** — rejected by the maintainer for the same reason.
- **A comment behind the alignment comma or in `int[,]` stays as written** — recommended, and rejected by the maintainer.
- **A code fix also adds the space in front of a comment behind the code it changes** — rejected by the maintainer: `} // d` would change a comment the fix is not about.
- **The message `A comment must be separated from the code next to it by a space`** — rejected by the maintainer in favour of the title.
- **The colon rule RH6021 reports the missing space** — rejected: a spacing rule does not report a gap that touches a comment.
- **Report whitespace that is too wide as well** — rejected: comments behind code are often aligned by hand, and the rule is about comments that touch code.
