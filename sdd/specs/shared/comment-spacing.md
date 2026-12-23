# Shared — The space between a comment and code

| | |
|---|---|
| ID prefix | SHARED-TOUCH |
| Status | Active |
| Code owners | `CommentTouchUtilities`, `TightTokenUtilities` |
| Uses | FMT-SPACE-004, FMT-SPACE-005, FMT-SPACE-006, FMT-SPACE-007, FMT-SPACE-012, FMT-SPACE-016, FMT-SPACE-019, FMT-SPACE-024, FMT-SPACE-028, FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-036, FMT-SPACE-040, FMT-SPACE-042, FMT-SPACE-043, SHARED-COMMENT-001, SHARED-COMMENT-002 |

This spec states when a comment touches the code next to it, and on which side of which token it may. RH6025 reports a comment that touches code where it may not, and the formatter puts the missing space there, so both decide a gap alike.

The examples show the diagnostics of RH6025 and the code its fix writes. In them, a side of a comment that stays without a space is a side on which the comment may touch the token.

## Non-goals

- Whitespace that is there: a gap that is wider than one space, and a space on a side on which the comment may touch the token, such as `M( /* c */ a)` and `M(a /* c */ , b)`. No analyzer rule reports it; what the formatter writes there is FMT-SPACE-013's, FMT-SPACE-014's, and FMT-SPACE-045's.
- The gap between two comments. Both are remarks, and neither is code.
- Whether a comment may share a line with code at all — RH5104 and the comment-placement rules (SHARED-COMMENT).
- The spacing between two tokens with no comment between them — the spacing rules RH6001 to RH6024.

## Requirements

### SHARED-TOUCH-001 — A comment touches code where nothing stands between it and a token

A comment MUST count as touching code on a side — in front of it or behind it — when the character directly next to the comment on that side is the last or the first character of a token. It MUST NOT count as touching code on a side where whitespace of any width or kind, a line break, another comment, or the start or the end of the file stands next to it.

- **Each side on its own.** A comment can touch code in front of it, behind it, or on both sides. Of two comments with nothing between them, the first can touch code only in front of it and the second only behind it.
- **A comment on several lines.** What stands in front of the comment on its first line and behind it on its last line decides, as for a comment on one line.
- **Which comments.** The ordinary comments of SHARED-COMMENT-001 count, every kind alike, so a `///` or `/** */` comment that documents nothing counts, and one that documents a declaration does not. A comment inside a preprocessor directive does not count (SHARED-COMMENT-002).
- **A comment that starts with `/***`.** Whether a comment is a `/** */` comment is decided as the compiler reads it while it parses documentation comments. It reads a comment that starts with `/***` as a `/* */` comment, so such a comment counts wherever it stands, also in front of a declaration. This holds whether or not documentation comments are parsed, also where the comment's text alone would count as `/** */` under SHARED-COMMENT-001.

Why: A comment glued to code is hard to read: the eye has to find where the code ends and the remark starts. Any whitespace separates the two, so how much of it there is, is a different question. A documentation comment belongs to the declaration behind it and is no remark next to code. The compiler never reads a comment that starts with `/***` as documentation, so it documents nothing.

Example:

```csharp
class C
{
    int M(int a, int b)
    {
        a = a{|RH6025:/* c */|}+ b;
        a = a {|RH6025:/* c */|}+ b;
        a = a{|RH6025:/* one */|}/* two */ + b;
        a = a{|RH6025:/* one */|}{|RH6025:/* two */|}+ b;
        a = a /* c */ + b;    // wide
        {|RH6025:/* c */|}M(a, b);
        M(a, b);{|RH6025:/* open
        close */|}M(b, a);{|RH6025:// c|}

        return a;
    }
}{|RH6025:/* last */|}
```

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

Example — a comment that documents a declaration, and one that starts with `/***`:

```csharp
class C
{
    /** documents */int _a;

    {|RH6025:/*** remark ***/|}int _b;
}
```

```csharp
class C
{
    /** documents */int _a;

    /*** remark ***/ int _b;
}
```

### SHARED-TOUCH-002 — A token that takes no space on a side next to code may touch a comment on that side

A comment MUST be allowed to touch a token on the side on which that token itself takes no space next to code. On every other side, a comment that touches a token lacks a space, unless SHARED-TOUCH-003 allows it. The exception covers that one side: the comment's other side is decided by the token there.

What decides is the token next to the comment, not the token on the comment's other side. In `M(a)`, the `(` takes no space on either of its sides, while the `M` in front of it asks for nothing, so `M/* c */(a)` lacks a space behind the `M` and none in front of the `(`. The spacing requirements say which token takes no space on which side:

| Token | Side that may touch a comment | No space next to code by |
|---|---|---|
| `(` and `[`, whatever they open | behind | FMT-SPACE-004 |
| `)`, `]`, `,`, and `;` | in front | FMT-SPACE-004 |
| `<` of a type argument list, a type parameter list, or a function pointer's parameter list | both | FMT-SPACE-005 |
| `>` of such a list, and the `?` of a nullable type | in front | FMT-SPACE-005 |
| a member-access symbol: the `.` of a member access or a name, the `?` that opens a conditional access, and `->` | both | FMT-SPACE-006 |
| a prefix unary operator | behind | FMT-SPACE-007 |
| a postfix unary operator, the null-forgiving `!` included | in front | FMT-SPACE-007 |
| the colon of an attribute target | in front | FMT-SPACE-016 |
| a name colon | in front | FMT-SPACE-019 |
| a `(` or `[` in front of which one of these requirements removes the space because of what the bracket opens: arguments, parameters except a lambda's, an element access, an array rank, the brackets of `new[]`, or the parenthesis of `typeof`, `default`, `new()`, and their like | in front | FMT-SPACE-012, FMT-SPACE-028, FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-043 |
| `::` | both | FMT-SPACE-036 |
| the `..` of a range | the side of a written operand | FMT-SPACE-040 |

The other side of each boundary:

- **A bracket in front of which no requirement removes the space because of what it opens.** A comment in front of such a `(` or `[` needs its space, whatever the bracket opens and whether or not it belongs to the code in front of it: `if /* c */ (a)`, `a + /* c */ (b)`, `var /* c */ (x, y)`, `{ /* c */ [1] = 2 }`. The `[` of `stackalloc []` is one of them although it belongs to the `stackalloc`, because it has a space in front of it next to code (FMT-SPACE-024): `stackalloc /* c */ [] { 1 }`. Where such a bracket is tight next to code, as in `M((a))` and `-(a)`, the token in front of it asks for that, so the comment still needs its space in front of the bracket: `M(/* c */ (a))`. The `(` of a positional pattern behind its type is SHARED-TOUCH-003's.
- **The `;` of an empty statement behind a label's colon.** It is separate from the label next to code (FMT-SPACE-042), so the comment needs its space too: `L: /* c */ ;`. What decides is that the token in front of the `;` is a label's colon; the line the comment or the `;` stands on does not matter, so a comment on the line below the label needs the space as well.
- **A range without an operand on a side.** The `..` then starts or ends its value like any other token, so a comment on that side needs its space: `v[/* c */ ..2]` and `v[1.. /* c */]`. The `..` of a spread element or a slice pattern is no range.
- **A prefix operator in front of an operator it would merge with.** The space of `- -a` only keeps the two operators apart (FMT-SPACE-007), which the comment does as well, so the operator takes none in front of the comment: `-/* c */ -a`.
- **A token that has a space next to code.** A binary operator, `=`, `=>`, the colon of a base list or of a conditional expression, a brace outside an interpolation, a keyword, a name, and a literal take no exception on such a side.

Why: A bracket encloses a comment as it encloses code, and a comma or a semicolon belongs to what stands in front of it, whether that is code or a comment. The maintainer named the `(` in front of a comment and the `,` behind one as exceptions, and chose the same for every bracket, for the `;`, and for every other token on the side on which it is written without a space next to code, so one reason decides all of them.

Example:

```csharp
using System.Collections.Generic;

class A : System.Attribute;

class C
{
    [return:{|RH6025:/* c */|}A{|RH6025:/* d */|}]
    int M(int{|RH6025:/* c */|}? n = null, int b{|RH6025:/* c */|}= 0)
    {
        return b;
    }

    void N(int a, int[] v, string s, object o)
    {
        M({|RH6025:/* c */|}a{|RH6025:/* d */|});
        M(/* c */);
        a = v[{|RH6025:/* c */|}a{|RH6025:/* d */|}];
        a = v[{|RH6025:/* c */|}..2]{|RH6025:/* d */|}.Length;
        a = v[1{|RH6025:/* c */|}..{|RH6025:/* d */|}2].Length + v[1..{|RH6025:/* c */|}].Length;
        a = s{|RH6025:/* c */|}.{|RH6025:/* d */|}Length;
        s = s{|RH6025:/* c */|}?.Trim();
        a{|RH6025:/* c */|}++;
        a = -{|RH6025:/* c */|}-a;
        a = a -{|RH6025:/* c */|}a;
        N{|RH6025:/* c */|}(a, v, s, o);
        o = typeof{|RH6025:/* c */|}(int);
        o = new{|RH6025:/* c */|}List<{|RH6025:/* c */|}int{|RH6025:/* d */|}>{|RH6025:/* e */|}();
        M(n{|RH6025:/* c */|}: 1, b:{|RH6025:/* c */|}2);
        global{|RH6025:/* c */|}::{|RH6025:/* d */|}System.Console.WriteLine();
        L:{|RH6025:/* c */|};

        for (/* c */;;)
        {
            if{|RH6025:/* c */|}(a > 1)
            {
                return{|RH6025:/* c */|};
            }
        }
    }
}
```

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

Example — brackets on both sides of the boundary, and an empty statement below its label:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(int a, int[] v, object o, (int, int) t)
    {
        Span<int> s = stackalloc{|RH6025:/* c */|}[] { 1 };
        Span<int> u = stackalloc int{|RH6025:/* c */|}[3];
        v = new{|RH6025:/* c */|}[] { 1 };
        o = new Dictionary<int, int> {{|RH6025:/* c */|}[1] = 2 };
        var{|RH6025:/* c */|}(x, y) = t;

        if (t is{|RH6025:/* c */|}(1, 2) && v is{|RH6025:/* c */|}[1])
        {
            M({|RH6025:/* c */|}(a), v, o, t);
        }

        goto L;
        L:
        {|RH6025:/* c */|};
    }
}
```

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

### SHARED-TOUCH-003 — Where the author's spacing is kept, the token's usual form decides

A comment MUST be allowed to touch a token whose spacing next to code no spacing requirement decides, on the side on which the token is usually written without a space:

- behind the `~` of a finalizer: `~C()`;
- in front of a label's colon, of a switch label as of a labeled statement: `case 1:`, `L:`;
- behind the opening brace and in front of the closing brace of an interpolation, and in front of the colon of its format clause: `{a}`, `{a:N2}`;
- in front of the `*` of a pointer type or a function pointer, of the `?` of a `class?` constraint, and of the `(` of a positional pattern behind its type: `int*`, `delegate*<int, void>`, `class?`, `P(1, 2)`.

A token that is usually written both ways MUST NOT get this exception: behind the `)` of a cast, a comment needs its space, `(int) /* c */ b`.

Why: The formatter keeps both `case 1:` and `case 1 :`, so the reason of SHARED-TOUCH-002 does not decide these tokens. The maintainer chose the exception for the tokens whose tight form is the usual one: a label then reads like a name with its colon, and an interpolation's braces enclose the value as brackets do. A cast is written with and without a space, so the comment gets its normal one.

Example:

```csharp
class C
{
    ~{|RH6025:/* c */|}C()
    {
    }

    void M<T>(int a, int b, object o, string s)
        where T : class{|RH6025:/* c */|}?
    {
        switch (a)
        {
            case 1{|RH6025:/* c */|}:
                break;
        }

        goto L;
        L{|RH6025:/* c */|}: a = (int){|RH6025:/* c */|}b;
        s = $"{{|RH6025:/* c */|}a{|RH6025:/* d */|}}";
        s = $"{a{|RH6025:/* c */|}:N2}";
        s = $"{a{|RH6025:/* c */|}+ b}";
        o = o is P{|RH6025:/* c */|}(1, 2);
    }
}

record P(int X, int Y);
```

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

### SHARED-TOUCH-004 — A comma never has an exception behind it

A comment MUST NOT be allowed to touch the comma in front of it, also when the comma takes no space behind it next to code, as the comma of an interpolation's alignment (`{a,5}`), of a rank-only array specifier (`int[,]`), and of an unbound generic type (`Dictionary<,>`) do.

Why: Between a comma and code, the missing space shows that the comma is part of one format specification or one type name. With a comment behind the comma, that compact form is broken up anyway, and the maintainer chose to treat the comma like the comma of an argument list, `M(a, /* c */ b)`.

Example:

```csharp
class C
{
    void M(int a, object o, string s)
    {
        s = $"{a,{|RH6025:/* c */|}5}";
        s = $"{a{|RH6025:/* c */|},5}";
        o = typeof(int[,{|RH6025:/* c */|}]);
        o = typeof(int[/* c */,{|RH6025:/* d */|},]);
    }
}
```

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
