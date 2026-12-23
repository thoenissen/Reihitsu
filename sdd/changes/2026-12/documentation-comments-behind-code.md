# A documentation comment behind code moves only when it documents a declaration

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-014 (added), FMT-DOC-001, FMT-DOC-002, FMT-DOC-003, FMT-DOC-012, FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-012, FMT-BLANK-018, FMT-BREAK-003, FMT-BREAK-006, FMT-BREAK-012, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-038, FMT-BREAK-044, FMT-BREAK-073, FMT-BREAK-075, FMT-INDENT-006, FMT-PIPE-026, FMT-PIPE-037, FMT-SPACE-014, FMT-SPACE-042, FMT-SPACE-045, FMT-STRUCT-026, FMT-SWITCH-007, FMT-USING-006, RH8301-002, RH8302-002, RH8303-001, RH8304-002, RH8305-002, RH8307-002 (all changed) |
| Depends on | [Every switch section, label, and first statement starts its own line](../2026-11/switch-section-line-start.md) |

## What

The formatter decides what happens to a documentation comment (`///` or `/** */`) written behind other text on its line by one question: does the comment document a declaration, as the compiler reads it (SHARED-COMMENT-001)?

- **It documents a declaration.** The comment starts its own line, whatever stands in front of it — a member, a brace, or an earlier comment — and in either form (FMT-DOC-001, FMT-DOC-002). Code behind a `/** */` comment stays behind it.
- **It documents nothing.** The comment stays where the author wrote it, with its text as written (FMT-DOC-003), and the code around it is laid out as around a `/* */` or `//` comment in the same place (FMT-DOC-014). Where the code behind it must start a new line, only that code moves.
- **It would document a declaration only because the formatter moved it.** A comment behind a using directive that sorting makes the last one, in front of a type, does not travel with that directive; it leads the directive that followed it, as before this change (FMT-USING-006).

The rules follow the formatter: RH8301, RH8302, RH8303, RH8304, RH8305, and RH8307 do not report a comment it leaves behind code (SHARED-DIAG-010).

## Why

The formatter moved a documentation comment in front of any node, also in front of a statement, an argument, an accessor, or a query clause, where the comment documents nothing. That tore expressions and lists apart and turned a remark on one line into a remark on the next. The opposite was missing too: a `/** */` comment behind a brace or behind another comment documents the member below it and stayed where it was, although the `///` form moved. Several requirements repeated the difference between `/* */` and `/** */` for their own position.

## Visible output changes

*Before* is the output on `main`, *After* the output of this change.

### 1. A comment that documents nothing stays on its line

```csharp
using System; /// a
using System.Linq;

class C
{
    int _a; /// documents _b
    int _b;

    int _c; /// detached
    // note
    /// documents _d
    int _d;

    int P { get; } /** e */ = 1;

    int N(int a, /** f */ int b)
    { /// g
        var x = 1; /// h
        var y = 2; /** i */
        x = N(x, /** j */ y);

        return N(x, /// k
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** l */ select x;
    }
}
```

Before:

```csharp
using System;

/// a
using System.Linq;

class C
{
    int _a;

    /// documents _b
    int _b;

    int _c;

    /// detached
    // note
    /// documents _d
    int _d;

    int P { get; }

        /** e */ = 1;

    int N(int a,

          /** f */ int b)
    {
        /// g
        var x = 1;

        /// h
        var y = 2;

        /** i */
        x = N(x,

              /** j */ y);

        return N(x,

                 /// k
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0)

               /** l */ select x;
    }
}
```

After:

```csharp
using System; /// a
using System.Linq;

class C
{
    int _a;

    /// documents _b
    int _b;

    int _c; /// detached

    // note
    /// documents _d
    int _d;

    int P { get; } /** e */ = 1;

    int N(int a, /** f */ int b)
    { /// g
        var x = 1; /// h
        var y = 2; /** i */
        x = N(x, /** j */ y);

        return N(x, /// k
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** l */ select x;
    }
}
```

### 2. The code behind such a comment starts the line, the comment does not

```csharp
using System;
using System.IO; /** a */ using System.Linq;

class C
{
    [Obsolete] /** b */ int P { get { return 1; } /** c */ set { } }

    void M(int a) { /** d */ a++; /** e */ a--; }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */ else
        {
            a--;
        }

        while (a > 0) /** g */ a--;
        if (a < 0) a++; /** h */
        if (a < 1) return; /** i */ a--;
    }
}
```

Before:

```csharp
using System;
using System.IO;

/** a */ using System.Linq;

class C
{
    [Obsolete]

    /** b */ int P
    {
        get => 1;

        /** c */ set
        {
        }
    }

    void M(int a)
    {
        /** d */ a++;

        /** e */ a--;
    }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        }

        /** f */ else
        {
            a--;
        }

        while (a > 0)

            /** g */ a--;

        if (a < 0)
        {
            a++;
        }

        /** h */
        if (a < 1)
        {
            return;
        }

        /** i */ a--;
    }
}
```

After:

```csharp
using System;
using System.IO; /** a */
using System.Linq;

class C
{
    [Obsolete] /** b */
    int P
    {
        get => 1; /** c */
        set
        {
        }
    }

    void M(int a)
    { /** d */
        a++; /** e */
        a--;
    }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */
        else
        {
            a--;
        }

        while (a > 0) /** g */
            a--;

        if (a < 0)
        {
            a++; /** h */
        }

        if (a < 1)
        {
            return; /** i */
        }

        a--;
    }
}
```

### 3. The same in a switch section

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1: return 1; /** a */ case 2: return 2;
            case 3: /** b */ case 4: /** c */ /* d */ return 3;
            case 5: x++; x++; /** e */ break; /// f
            default: return 5;
        }

        return 0;
    }
}
```

Before:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    return 1;
                }

            /** a */ case 2:
                {
                    return 2;
                }

            case 3:
            /** b */ case 4:
                {
                    /** c */ /* d */ return 3;
                }

            case 5:
                {
                    x++;
                    x++;
                }

                /** e */ break;

            /// f
            default:
                {
                    return 5;
                }
        }

        return 0;
    }
}
```

After:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    return 1; /** a */
                }

            case 2:
                {
                    return 2;
                }

            case 3: /** b */
            case 4: /** c */ /* d */
                {
                    return 3;
                }

            case 5:
                {
                    x++;
                    x++; /** e */
                }
                break; /// f

            default:
                {
                    return 5;
                }
        }

        return 0;
    }
}
```

### 4. The comment stays inside the braces inserted around the statement it trails

```csharp
class C
{
    void M(bool a)
    {
        if (a) M(a); /** x */ M(a);

        while (a) /** y */ a = false;
    }
}
```

Before:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            M(a);
        }

        /** x */ M(a);

        while (a)

            /** y */ a = false;
    }
}
```

After:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            M(a); /** x */
        }

        M(a);

        while (a) /** y */
            a = false;
    }
}
```

### 5. The comment travels with a using directive or a comma

```csharp
using System.Text; /// text
using System.Linq; /** linq */
using System; /** sys */ using System.IO;

namespace N;

class C
{
    int M(int a, int b)
    {
        return M(1
            , /** x */ 2);
    }
}
```

Before:

```csharp
/** linq */
using System;

/** sys */ using System.IO;

/// text
using System.Linq;
using System.Text;

namespace N;

class C
{
    int M(int a, int b)
    {
        return M(1,

                 /** x */ 2);
    }
}
```

After:

```csharp
using System; /** sys */
using System.IO;
using System.Linq; /** linq */
using System.Text; /// text

namespace N;

class C
{
    int M(int a, int b)
    {
        return M(1, /** x */
                 2);
    }
}
```

### 6. The text of a `///` comment and a blank line behind it stay as written

```csharp
class C
{
    void M(int a)
    {
        a++; ///<summary>x</summary>
        a--; /// one

        a++; /// two
        return;
    }
}
```

Before:

```csharp
class C
{
    void M(int a)
    {
        a++;

        /// <summary>
        /// x
        /// </summary>
        a--;

        /// one
        a++;

        /// two
        return;
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        a++; ///<summary>x</summary>
        a--; /// one

        a++; /// two

        return;
    }
}
```

### 7. A `///` comment behind an earlier comment is not split off when it documents nothing

```csharp
class C
{
    void M(int a)
    {
        a--;

        /* c */ /// d
        a++;
    }
}
```

Before:

```csharp
class C
{
    void M(int a)
    {
        a--;

        /* c */
        /// d
        a++;
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        a--;

        /* c */ /// d
        a++;
    }
}
```

### 8. A `/** */` comment behind an opening brace that documents the declaration below it starts its own line

```csharp
class C
{ /** a */
    int _a;
}

enum E
{ /** b */
    First
}
```

Before: unchanged. After:

```csharp
class C
{
    /** a */
    int _a;
}

enum E
{
    /** b */
    First
}
```

### 9. A `/** */` comment behind an earlier comment that documents a declaration starts its own line

```csharp
class C
{
    /* a */ /** b */
    int A;

    /** c */ /** d */
    int B;

    /* e */ /** f */ int D;
}
```

Before: unchanged. After:

```csharp
class C
{
    /* a */
    /** b */
    int A;

    /** c */
    /** d */
    int B;

    /* e */
    /** f */ int D;
}
```

### 10. A lambda in an interpolation, C# 11 and later

Before C# 11 nothing changes.

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() => { var a = 1; /** d */ return a; })} b";
        var y = $"a {F(() => { if (b) /** d */ return 1; return 2; })} b";
        var z = $"a {F(() => { if (b) return 1; /** d */ return 2; })} b";
        var u = $"a {F(() => { if (b) if (!b) return 1; /** d */ return 2; })} b";
        var v = $"a {F(() => { if (b) return 1; return 2; }) /** d */} b";
        var t = $"a {F(() => { if (b) return 1; /* c */ return 2; })} b";
        var w = $"a {F(() => { if (b) return 1; return 2; })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

Before:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() =>
                       {
                           var a = 1;

                           /** d */ return a;
                       })} b";
        var y = $"a {F(() =>
                       {
                           if (b)
                           {
                               /** d */ return 1;
                           }

                           return 2;
                       })} b";
        var z = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           /** d */ return 2;
                       })} b";
        var u = $"a {F(() =>
                       {
                           if (b)
                           {
                               if (!b)
                               {
                                   return 1;
                               }
                           }

                           /** d */ return 2;
                       })} b";
        var v = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       }) /** d */} b";
        var t = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /* c */
                           }

                           return 2;
                       })} b";
        var w = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

After:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() =>
                       {
                           var a = 1; /** d */

                           return a;
                       })} b";
        var y = $"a {F(() =>
                       {
                           if (b) /** d */
                           {
                               return 1;
                           }

                           return 2;
                       })} b";
        var z = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /** d */
                           }

                           return 2;
                       })} b";
        var u = $"a {F(() =>
                       {
                           if (b)
                           {
                               if (!b)
                               {
                                   return 1; /** d */
                               }
                           }

                           return 2;
                       })} b";
        var v = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       }) /** d */} b";
        var t = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /* c */
                           }

                           return 2;
                       })} b";
        var w = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

### 11. RH8301, RH8302, RH8303, RH8304, RH8305, and RH8307 do not report a comment that stays behind code

Before — each of the six rules reports at least one line here: RH8303 every comment, RH8301 the first, RH8302 the blank line, RH8304 and RH8305 the two comments with a summary between them, and RH8307 the last comment:

```csharp
class C
{
    void M(int a)
    {
        a++; ///x
        a++; /// x

        a++; /// x
        a++; /// <summary>S</summary><remarks>R</remarks>
        a++; /// <summary>S</summary>
        a++; /// <remarks>R
        /// S</remarks>
        a--;
    }
}
```

After: none of the six rules reports anything there.

### 12. Code fixes that format code holding such a comment

A code fix that lays out its result through the formatter gives the changed placement. These fixes format statements, expressions, lists, or members that can hold such a comment, so their results change as in entries 1, 2, 4, and 5: the expression-body fixes RH3202 to RH3208, the get-only-member fixes RH3209 and its siblings, the brace and construct-line fixes RH5101 to RH5109, RH5303 to RH5308, RH5403, RH5404, and RH5417, and the fixes RH5111, RH5205, RH5206, RH5301, RH5302, RH5401, RH5419, and RH7101. RH3004 keeps the lines its body has and does not change in the inputs checked.

RH5417:

```csharp
class C
{
    void M(int a) { a++; /** x */ a--; }
}
```

Before:

```csharp
class C
{
    void M(int a)
    {
        a++;
        /** x */ a--;
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        a++; /** x */
        a--;
    }
}
```

RH3202:

```csharp
class C
{
    int N(int a, int b) => N(1, /** x */ 2);
}
```

Before:

```csharp
class C
{
    int N(int a, int b)
    {
        return N(1,

                 /** x */ 2);
    }
}
```

After:

```csharp
class C
{
    int N(int a, int b)
    {
        return N(1, /** x */ 2);
    }
}
```

## Decisions

### Maintainer answers

The maintainer answered the run's first seven output questions "as recommended", which selects option A of each:

1. A `///` or `/** */` comment behind code that documents nothing stays where it was written and is laid out like a `//` or `/* */` comment. Its text stays as written, and RH8301, RH8303, RH8304, RH8305, and RH8307 no longer report it.
2. When the code behind such a comment must start a new line, the comment stays behind the code in front of it.
3. Answers 1 and 2 hold in a switch section too. This replaces the decisions recorded in [Every switch section, label, and first statement starts its own line](../2026-11/switch-section-line-start.md) (*Maintainer answers*, entry 6), by which a `/** */` comment moved with the section, the label, or the first statement behind it.
4. A `/** */` comment that documents a declaration and ends the line of an opening brace moves onto its own line, like a `///` comment.
5. A `/** */` comment with the declaration it documents behind it on its line keeps that declaration behind it: `class C { /** d */ int A; /** e */ int B; }` gives each comment and its member one line, with a blank line between them, as on `main`. The proposal to put every such declaration on the line below its comment is not followed.
6. A `/** */` comment that documents a declaration behind an earlier comment on its line starts its own line.
7. A comment between two query clauses is not declared unsupported; answer 1 decides it.

### The compiler's reading decides, not the position

SHARED-COMMENT-001 already states for the analyzers which comments document a declaration. The formatter uses the same statement, so a rule and the formatter cannot disagree about one comment, and no list of positions has to be kept complete. It also covers a comment in front of a member that an ordinary comment or a directive separates from the member's own documentation: it documents nothing and stays.

### Sorting never turns a remark into documentation

In the example of answer 1, a comment behind a using directive travelled to the end of the using block, in front of a class. There it documents the class, so the compiler's documentation changes and a second run moves the comment again, against FMT-PIPE-004. The spec therefore keeps today's output for exactly this case (FMT-USING-006). The maintainer has not confirmed this yet; until then it stands as the recommendation.

### Cases beside the answers

Written on the recommendation and put to the maintainer as output questions: RH8302 follows the formatter like the five rules of answer 1 (entry 11); a `///` comment behind a comment that starts the line stays there when it documents nothing (entry 7); and a get-only accessor or property with such a comment in front of its closing brace is not converted, as on `main` (FMT-DOC-014).

### A run of `///` lines stays one comment

The lines below a `///` comment that stays behind code are text of the same comment, so they keep their columns, as FMT-DOC-003 already decided. Two `//` lines would be two comments, and the second would be placed on its own.

## Alternatives considered

- **Keep moving every documentation comment.** Rejected by answer 1: the comment gains nothing in front of a statement, and lists and expressions are torn apart.
- **Move the comment together with the code behind it where that code starts a line.** Rejected by answers 2 and 3: it separates the remark from the code it was written behind.
- **Always put the declaration on the line below its `/** */` comment.** Rejected by answer 5: the author wrote the two on one line, and the layout is readable.
- **Declare the position between two query clauses unsupported.** Rejected by answer 7: a `/* */` comment there is supported.
- **Let the comment travel with its using directive in every case.** Not recommended: it makes a remark on a directive the documentation of a type.
- **Leave a using block with such a comment unsorted.** Not recommended: one remark would withhold the sorting of the whole block, which works today.
