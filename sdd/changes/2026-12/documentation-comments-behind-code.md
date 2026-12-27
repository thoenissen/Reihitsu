# A documentation comment behind code moves only when it documents a declaration

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-014, FMT-DOC-015 (both added), FMT-DOC-001, FMT-DOC-002, FMT-DOC-003, FMT-DOC-004, FMT-DOC-012, FMT-DOC-013, FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-012, FMT-BLANK-018, FMT-BREAK-003, FMT-BREAK-006, FMT-BREAK-012, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-038, FMT-BREAK-044, FMT-BREAK-073, FMT-BREAK-075, FMT-INDENT-006, FMT-PIPE-021, FMT-PIPE-026, FMT-PIPE-029, FMT-PIPE-030, FMT-PIPE-037, FMT-SPACE-008, FMT-SPACE-014, FMT-SPACE-042, FMT-SPACE-045, FMT-STRUCT-026, FMT-SWITCH-007, FMT-USING-005, FMT-USING-006, FMT-USING-007, FMT-USING-010, SHARED-USING-008, SHARED-USING-011, RH7207-001, RH7207-002, RH8301-002, RH8302-002, RH8303-001, RH8304-002, RH8305-002, RH8307-002 (all changed), SHARED-BLANK-011, FMT-STRUCT-006, FMT-USING-002, RH7201-004, RH7202-004, RH7203-004, RH7204-004, RH7205-004, RH7206-004, RH7207-004 (all clarified) |
| Depends on | [Every switch section, label, and first statement starts its own line](../2026-11/switch-section-line-start.md), [A comment does not touch code](comment-touches-code.md) |

## What

The formatter decides what happens to a documentation comment (`///` or `/** */`) written behind other text on its line by one question: does the comment document a declaration, as the compiler reads it (SHARED-COMMENT-001)?

- **It documents a declaration.** The comment starts its own line, whatever stands in front of it — a member, a brace, or an earlier comment — and in either form (FMT-DOC-001, FMT-DOC-002). Code behind a `/** */` comment stays behind it.
- **It documents nothing.** The comment stays where the author wrote it, with its text as written (FMT-DOC-003), and the code around it is laid out as around a `/* */` or `//` comment in the same place (FMT-DOC-014). Where the code behind it must start a new line, only that code moves.
- **It would document a declaration only because the formatter rewrote the code around it.** No rewrite turns such a comment into documentation (FMT-DOC-015). A comment behind a using directive that sorting makes the last one, in front of a type, gets its own line above its own directive (FMT-USING-006), and a get-only property with the comment in front of its closing brace is not converted (FMT-STRUCT-015). A semicolon removed behind a declaration's closing brace is the one exception (FMT-STRUCT-031).

The rules follow the formatter: RH8301, RH8302, RH8303, RH8304, RH8305, and RH8307 do not report a comment it leaves behind code (SHARED-DIAG-010), and RH7207 reads a comment behind a using directive as part of that directive's line (SHARED-USING-008).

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

The fixes of RH7201 to RH7207 place the comment behind a using directive the same way. Entry 13 shows the one case in which the comment does not stay behind its directive.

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

In front of a declaration, `/* c */ /// d` is still split onto two lines.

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

Before — each of the six rules reports at least one line here: RH8303 every `///` comment, RH8301 the first, RH8302 the two blank lines, one behind a `///` and one behind the `/** */` comment, RH8304 and RH8305 the two comments with a summary between them, and RH8307 the last `///` comment:

```csharp
class C
{
    int M(int a)
    {
        a++; ///x
        a++; /// x

        a++; /// x
        a++; /// <summary>S</summary><remarks>R</remarks>
        a++; /// <summary>S</summary>
        a++; /// <remarks>R
        /// S</remarks>
        a--; /** x */

        return a;
    }
}
```

After: none of the six rules reports anything there.

### 12. Code fixes that format code holding such a comment

A code fix that lays out its result through the formatter gives the changed placement. These fixes format statements, expressions, lists, or members that can hold such a comment, so their results change as in entries 1, 2, 4, 5, 14, and 15: the expression-body fixes RH3202 to RH3208, the get-only-member fixes RH3209 and its siblings, the brace and construct-line fixes RH5101 to RH5109, RH5303 to RH5308, RH5403, RH5404, and RH5417, and the fixes RH5111, RH5205, RH5206, RH5301, RH5302, RH5401, RH5419, and RH7101. The fixes of RH7201 to RH7207 run only the formatter's sorting of using directives; their results change as in entries 5, 13, 17, and 19. RH3004 keeps the lines its body has and does not change in the inputs checked.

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

### 13. A comment behind a using directive that sorting makes the last one, in front of a type

This holds for the formatter and for the fixes of RH7201 to RH7207.

```csharp
using System.Text; /// a
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
/// a
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After:

```csharp
using System.Linq;

/// a
using System.Text;

class C
{
    int _a;
}
```

In front of a namespace, or when the directive does not end up last, the comment stays behind its directive, as in entry 5.

An ordinary comment behind the documentation comment stays behind the directive, with one space in front of it:

```csharp
using System.Text; /** a */ // b
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
/** a */ // b
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After:

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

Several spaces in front of the documentation comment go with it, and those directly in front of the ordinary comment stay as written:

```csharp
using System.Text;    /** a */ // b
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
/** a */ // b
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After: the same output as for one space. With `/** a */    // b`, the four spaces stand in front of `// b`.

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

Where no space stands directly in front of the ordinary comment, the spaces in front of the documentation comment leave one:

```csharp
using System.Text;    /** a */// b
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
/** a */// b
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After: the same output as with one space in front of `/** a */`. With no space there either, the formatter writes one as well, because `// b` would touch the directive ([A comment does not touch code](comment-touches-code.md)), and the fixes, which only sort, write none.

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

Where an ordinary comment stands between two documentation comments, both move:

```csharp
using System.Text; /** a */ /* b */ /// c
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
/** a */ /* b */
/// c
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After:

```csharp
using System.Linq;

/** a */
/// c
using System.Text; /* b */

class C
{
    int _a;
}
```

### 14. Several spaces in front of a `/** */` comment that stays become one

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,    /** x */ 2);
        N(1    /** y */, 2);
        N(1,/** z */ 2);
        a++;    /** e */
    }
}
```

Before:

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,

          /** x */ 2);
        N(1    /** y */, 2);
        N(1,

          /** z */ 2);
        a++;    /** e */
    }
}
```

After: the spaces in front of a comment that ends its line stay, and a comment that touches code gets one space there, both as with a `/* */` comment.

```csharp
class C
{
    void N(int a, int b)
    {
        N(1, /** x */ 2);
        N(1 /** y */, 2);
        N(1, /** z */ 2);
        a++;    /** e */
    }
}
```

In an interpolation of a non-verbatim interpolated string before C# 11, nothing changes: `$"{F(1,    /** x */ 2)}"` keeps its spaces (FMT-BREAK-044).

### 15. Further `///` lines below a comment that stays keep their column

```csharp
class C
{
    void M(int a)
    {
    a++; /// one
    /// two
    a--;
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

        /// one
        /// two
        a--;
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two
        a--;
    }
}
```

### 16. RH7207 reads a comment behind a using directive as part of that directive's line

As with a `//` comment there, the blank line below the comment is the one between the two directives. It is reported between two directives of one group, and no longer between two groups:

```csharp
using System; /// x

using System.Linq; /** y */

using Microsoft.Win32;

class C
{
    int _a;
}
```

Before: RH7207 reports the block, because no blank line stands in front of `/** y */`. After: RH7207 reports it because of the blank line between `System` and `System.Linq`. Without that blank line, the block was reported before and is not reported any more. A block whose only fault is that blank line was not reported before and is reported now:

```csharp
using {|RH7207:System|}; /// x

using System.Linq;

class C
{
    int _a;
}
```

### 17. A using block with such comments and blank lines

The output for the first block of entry 16.

Before:

```csharp
using System;

/// x
using System.Linq;

/** y */
using Microsoft.Win32;

class C
{
    int _a;
}
```

After:

```csharp
using System; /// x
using System.Linq; /** y */

using Microsoft.Win32;

class C
{
    int _a;
}
```

A `/** */` comment that spans lines keeps the directive behind its last line there, as a `/* */` comment does:

```csharp
using System; /** first
   second */ using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
using System;

/** first
   second */ using System.Linq;

class C
{
    int _a;
}
```

After: unchanged from the input.

### 18. The blank line below a comment that moves off the opening brace, with an ordinary comment behind it

```csharp
class C
{ /** a */ // b

    int _a;
}
```

Before:

```csharp
class C
{ /** a */ // b
    int _a;
}
```

After: the comments start their own line, as in entry 8, and the blank line goes, as before.

```csharp
class C
{
    /** a */ // b
    int _a;
}
```

Unchanged by this: the blank line below `{ /** a */` alone goes too, and the one below `/** a */ // b` that the author wrote on a line of its own stays. The fix of RH5404, which formats a type whose closing brace stands behind code, gives the same layout.

### 19. Two `///` comments that sorting using directives brings together

Sorting puts `/// linq`, which stays behind its directive (entry 5), directly above `/// text`, and a blank line keeps the two comments apart, in the output of the formatter and of the fixes of RH7201 to RH7207. Behind an opening brace there is none, as shown below.

```csharp
using System.Linq; /// linq
using System.IO;
/// text
using System.Text;

namespace N;

class C
{
    int _a;
}
```

Before, for the fixes:

```csharp
/// linq
using System.IO;
using System.Linq; /// text
using System.Text;

namespace N;

class C
{
    int _a;
}
```

Before, for the formatter:

```csharp
/// linq
using System.IO;
using System.Linq;

/// text
using System.Text;

namespace N;

class C
{
    int _a;
}
```

After, for the fixes and the formatter alike:

```csharp
using System.IO;
using System.Linq; /// linq

/// text
using System.Text;

namespace N;

class C
{
    int _a;
}
```

The same holds in front of the block, behind an extern alias directive, and behind it, in front of a namespace or an attribute list:

```csharp
extern alias A; /// a
using System.Linq;
/// io
using System.IO;

class C
{
    int _a;
}
```

Before, for the fixes:

```csharp
extern alias A; /// a
/// io
using System.IO;
using System.Linq;

class C
{
    int _a;
}
```

Before, for the formatter:

```csharp
extern alias A;

/// a
/// io
using System.IO;
using System.Linq;

class C
{
    int _a;
}
```

After, for the fixes and the formatter alike:

```csharp
extern alias A; /// a

/// io
using System.IO;
using System.Linq;

class C
{
    int _a;
}
```

Behind the opening brace of a namespace, no blank line is written, because RH5022 reports it:

```csharp
namespace N
{ /// t
    using Microsoft.Win32;
    /// v
    using System.Text;

    class C
    {
        int _a;
    }
}
```

Before, for the formatter; the fixes write what is shown under *After*:

```csharp
namespace N
{
    /// t
    /// v
    using System.Text;

    using Microsoft.Win32;

    class C
    {
        int _a;
    }
}
```

After, for the fixes and the formatter alike:

```csharp
namespace N
{ /// t
    /// v
    using System.Text;

    using Microsoft.Win32;

    class C
    {
        int _a;
    }
}
```

A header that starts its line and has no blank line below it becomes one comment with the comment that leads the new first directive. Where an XML element spans both, the first run of the formatter now lays it out, as only the second did:

```csharp
/// <summary>h
using Microsoft.Win32;
/// v</summary>
using System;

class C
{
    int _a;
}
```

Before:

```csharp
/// <summary>h
/// v</summary>
using System;

using Microsoft.Win32;

class C
{
    int _a;
}
```

After:

```csharp
/// <summary>
/// h
/// v
/// </summary>
using System;

using Microsoft.Win32;

class C
{
    int _a;
}
```

## Decisions

### Maintainer answers

The maintainer answered five batches of output questions. Answers 1 to 7 are the first batch, answers 8 to 13 the second, 14 and 15 the third, 16 and 17 the fourth, and 18 the fifth; the first, the second, and the fourth were answered "as recommended":

1. A `///` or `/** */` comment behind code that documents nothing stays where it was written and is laid out like a `//` or `/* */` comment. Its text stays as written, and RH8301, RH8303, RH8304, RH8305, and RH8307 no longer report it.
2. When the code behind such a comment must start a new line, the comment stays behind the code in front of it.
3. Answers 1 and 2 hold in a switch section too. This replaces the decisions recorded in [Every switch section, label, and first statement starts its own line](../2026-11/switch-section-line-start.md) (*Maintainer answers*, entry 6), by which a `/** */` comment moved with the section, the label, or the first statement behind it.
4. A `/** */` comment that documents a declaration and ends the line of an opening brace moves onto its own line, like a `///` comment.
5. A `/** */` comment with the declaration it documents behind it on its line keeps that declaration behind it: `class C { /** d */ int A; /** e */ int B; }` gives each comment and its member one line, with a blank line between them, as on `main`. The proposal to put every such declaration on the line below its comment is not followed.
6. A `/** */` comment that documents a declaration behind an earlier comment on its line starts its own line.
7. A comment between two query clauses is not declared unsupported; answer 1 decides it.
8. A comment behind a using directive that sorts to the end, in front of a type, gets its own line above its own directive, with a blank line in front. In front of a namespace, or when the directive does not end up last, it stays behind its directive. This replaces the output that the first batch had shown for this case under answer 1, in which the comment stayed behind the last directive.
9. RH8302 does not report the blank line behind a comment that stays, `///` and `/** */` alike, and the formatter keeps that blank line.
10. `/* c */ /// d` in front of a statement stays on one line; in front of a declaration it is still split.
11. Neither a property nor an accessor with such a comment in front of its closing brace is converted to an expression body, as before this change.
12. Further `///` lines below a comment that stays belong to that comment and keep the column they were written in.
13. Several spaces in front of a `/** */` comment that stays become one, as with a `/* */` comment; no space is added where none was written.
14. The blank line below `{ /** a */ // b` of a type or an enum is removed once the comment has moved onto its own line. `{ /** a */` alone loses it as well; below `/** a */ // b` that the author wrote on a line of its own it stays.
15. When a documentation comment moves above its using directive and an ordinary comment stays behind the directive, one space stands in front of the ordinary comment, not the two from either side of the moved comment.
16. Several spaces in front of the comment that moves above its directive go with it, so `using System.Text;    /** a */ // b` leaves one space in front of `// b`. Spaces directly in front of `// b` stay as written.
17. Behind the opening brace of a type or an enum, the blank line below `{ /** a */ /* b */ /// c` is removed, also when a comment or a directive follows it, once `/// c` has moved onto its own line. This is the output on `main`.
18. Where several spaces stand in front of the comment that moves above its directive and none stands directly in front of the ordinary comment behind it, one space is left: `using System.Text;    /** a */// b` leaves `using System.Text; // b`, as with one space in front of the moved comment. Where no space stands in either place, none is written.

### The compiler's reading decides, not the position

SHARED-COMMENT-001 already states for the analyzers which comments document a declaration. The formatter uses the same statement, so a rule and the formatter cannot disagree about one comment, and no list of positions has to be kept complete. It also covers a comment in front of a member that an ordinary comment or a directive separates from the member's own documentation: it documents nothing and stays.

### No rewrite turns a remark into documentation

Behind the last using directive, in front of a class, a comment documents the class, so the compiler's documentation would change and a second run would move the comment again, against FMT-PIPE-004. Answer 8 keeps the comment at its own directive without that effect. What a comment would document is read on the result, so `/** a */ /* b */ /// c` behind such a directive moves both documentation comments: without `/// c` behind it, `/** a */` would document the class. The reason is stated once, for every rewrite of the formatter (FMT-DOC-015): it also keeps the accessor list of a get-only property (answer 11). An accessor block is kept for the reason that already holds for every comment in the trivia of a deleted brace (FMT-STRUCT-012).

A semicolon behind a declaration's closing brace is the exception. FMT-STRUCT-031 removes it and already decided that a comment in front of it then documents the next declaration; `} /** x */ ;` in front of a class therefore keeps its output. Whether a comment documents a declaration is read after the structural transforms for that reason.

### A moved comment does not keep the blank line below the brace

FMT-BLANK-007 removes the blank lines directly below an opening brace, also behind a comment there, and RH5022 reports them. Read on the lines the output keeps, the comment of answer 14 would stand on a line of its own and keep the blank line, so the requirement reads the line below the brace on the source. A region directive below that blank line keeps one above it, because SHARED-BLANK-005 asks for it wherever the directive does not stand directly below the brace's line.

SHARED-BLANK-011 keeps a blank line below `/* b */ /// c` on one line, because a directive directly below would not compile. Once `/// c` stands on a line of its own, the directive does compile, so answer 17 removes the line, and the requirement now says that the formatter reads the two comments on the lines the output keeps. Where `/// c` documents nothing and stays, the blank line stays too.

### RH7207 follows the formatter's layout

Answer 1 lays a comment behind a using directive out like a `//` comment. RH7207 counted the blank lines in front of the comment, so it would have reported `using System; /// x`, a blank line, and `using Microsoft.Win32;` for good, although the formatter writes exactly that. It now counts the blank lines behind the comment, as it does behind a `//` comment (entry 16).

### The spaces in front of a comment that ends its line

Answer 13 follows the `/* */` comment. In front of a `/* */` comment behind which the line ends in the output, the formatter keeps the spaces as written, so it keeps them in front of a `/** */` comment there too (entry 14).

### A comment that documents nothing does not touch code

[A comment does not touch code](comment-touches-code.md) puts one space between code and every ordinary comment that touches it, a `///` or `/** */` comment that documents nothing included. Answers 13 and 18 were given without it and left a comment without a space where the author wrote none. Answer 13 gave `/* */` as its model, and a `/* */` comment gets that space now, so the formatter writes `N(1, /** x */ 2)` for `N(1,/** x */ 2)` as well; RH6025 would report the other output. The same holds for the ordinary comment that stays behind a sorted using directive (answer 18). The fixes of RH7201 to RH7207 only sort and add no space there.

### Only sorting joins or separates two `///` comments

The compiler reads `///` lines directly below each other as one comment. When sorting puts a directive with `/// s` behind it directly above another one that `/// v` leads, `/// v` would leave its directive without a blank line between them, against FMT-USING-008. The sorting therefore writes that blank line itself, also next to the code in front of the block and behind it (FMT-USING-007, FMT-USING-010). Two comments that sorting puts in front of the same directive, without a blank line between them, become one where the first starts its line, so one run lays out their text (FMT-PIPE-004). Behind an opening brace, FMT-BLANK-007 and RH5022 allow no blank line, so none is written there. No answer was needed: unchanged requirements decide each case (entry 19).

Everywhere else two comments stay two, also where a phase removes the blank line or the token between them. Joined to a comment behind a brace or behind another comment, as in `/* l */ /// m`, the second would keep the column it was written in, although it has a line of its own and a `//` comment there is placed with the block. The tree then differs from the one its text parses back to, which FMT-PIPE-021 names as its one exception.

### An interpolation before C# 11 keeps its spaces

In an interpolation of a non-verbatim interpolated string before C# 11, no line may be broken, so the formatter does not lay out a documentation comment as an ordinary one there. The whitespace in front of it keeps today's output, and FMT-BREAK-044 states it; a comment that touches code gets its space there too. A documentation comment there is a rare input, the output is stable, and a rule of its own for these spaces would be a special case.

### A run of `///` lines stays one comment

The lines below a `///` comment that stays behind code are text of the same comment, so they keep their columns, as FMT-DOC-003 already decided in front of a closing brace and answer 12 confirms. Two `//` lines would be two comments, and the second would be placed on its own.

## Alternatives considered

- **Keep moving every documentation comment.** Rejected by answer 1: the comment gains nothing in front of a statement, and lists and expressions are torn apart.
- **Move the comment together with the code behind it where that code starts a line.** Rejected by answers 2 and 3: it separates the remark from the code it was written behind.
- **Always put the declaration on the line below its `/** */` comment.** Rejected by answer 5: the author wrote the two on one line, and the layout is readable.
- **Declare the position between two query clauses unsupported.** Rejected by answer 7: a `/* */` comment there is supported.
- **Let the comment travel with its using directive in every case.** Rejected by answer 8: it makes a remark on a directive the documentation of a type.
- **Let the comment lead the directive that followed it, as before this change.** Rejected by answer 8: a remark on one namespace ends up at another.
- **Leave a using block with such a comment unsorted.** Rejected: one remark would withhold the sorting of the whole block, which works today.
- **Keep RH8302's report of the blank line behind the comment.** Rejected by answer 9: its fix removes the blank line that the formatter inserts and RH5008 asks for.
- **Convert a property or an accessor as next to a `/* */` comment.** Rejected by answer 11: behind the converted property the comment would document the next member.
- **Treat each `///` line as a comment of its own, as with `//`.** Rejected by answer 12: it splits a comment that the parser reads as one.
- **Keep the blank line below a comment that moved off the brace, because it then stands on a line of its own.** Rejected by answer 14: RH5022 reports that line in the source.
- **Leave the spaces from either side of a moved comment in front of the ordinary comment behind it.** Rejected by answer 15: the author wrote one space on each side, not two in a row.
- **Keep several spaces in front of a moved comment as written, in front of the ordinary comment behind it.** Rejected by answer 16: they set off the comment that is gone.
- **Keep several spaces in front of a moved comment where none stands directly in front of the ordinary comment.** Rejected by answer 18: their width concerned the comment that is gone.
- **Let every space in front of a moved comment go with it, also where none stands directly in front of the ordinary comment.** Rejected by answer 18: the ordinary comment would be glued to the directive it was set off from.
- **Keep the blank line below `/** a */ /* b */ /// c` because a directive could follow it in the source.** Rejected by answer 17: in the output, `/// c` stands on its own line, and nothing depends on the blank line.
- **Keep several spaces in front of a `/** */` comment as written.** Rejected by answer 13: it is an exception to answer 1 without a reason.
