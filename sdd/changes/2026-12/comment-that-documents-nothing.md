# A comment that documents nothing is an ordinary comment, wherever it stands

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-003, FMT-DOC-004, FMT-DOC-013, FMT-DOC-014, FMT-BLANK-010, FMT-BLANK-011, FMT-BLANK-018, FMT-BLANK-020, FMT-CLEAN-006, FMT-SWITCH-007, FMT-USING-006, FMT-USING-010, SHARED-BLANK-011, RH3201-001, RH3201-002, RH3201-003, RH3201-004, RH3201-005, RH3201-009, RH5020-001, RH5020-002, RH5020-003, RH5020-004, RH5020-005, RH8301-001, RH8301-002, RH8302-001, RH8302-002, RH8303-001, RH8303-002, RH8304-001, RH8304-002, RH8305-001, RH8305-002, RH8307-001, RH8307-002, RH8308-001, RH8308-002, RH5306-001, RH5203-003, RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004, RH7004-004, RH7004-007, RH3102-004, RH3103-004, RH3103-005, SHARED-ORDER-009, SHARED-AFTERBRACE-001 (all changed), SHARED-COMMENT-013 (added), FMT-BLANK-012, RH5030-003, RH5114-003, RH5306-002, RH8304-004, SHARED-AFTERBRACE-002, SHARED-BRACE-002, SHARED-STMT-004, SHARED-STMT-006 (all clarified) |
| Depends on | [A documentation comment behind code moves only when it documents a declaration](documentation-comments-behind-code.md), [A comment that starts with three stars is an ordinary comment for every rule](three-star-comments-are-ordinary.md), [End tags behind the content and elements directly behind another one move, and inline elements and code samples keep their line breaks](documentation-element-tags-and-inline-elements.md) |

## What

A `///` or `/** */` comment that documents no declaration, as the compiler reads it (SHARED-COMMENT-001), is an ordinary comment for the formatter and for the rules named below. This held for a comment written behind code; now it holds wherever the comment stands, such as on a line of its own in a method body, behind an attribute list, or in front of a parameter.

- **The blank lines below it** are decided as below a `//` or `/* */` comment: the author's stay, collapsed to one, and go in front of a closing brace (FMT-BLANK-010). RH8302 does not report them.
- **The blank line above a `/** */` comment that shares its line with the code behind it** is decided as above a `/* */` comment there (FMT-BLANK-018).
- **The text of a `///` comment** stays as written (FMT-DOC-003). RH8301, RH8304, RH8305, RH8307, and RH8308 do not report it.
- **RH5020 asks for the blank line above it**, where it asks for one above a `//` or `/* */` comment, in every documentation mode. It never asks for one above a comment that documents a declaration, nor above a later line of a `///` comment behind code. RH8303 reports only a comment that documents a declaration.
- **RH3201 reports it when it is empty**, on a line of its own and behind code.
- **RH5306 leaves a list pattern that holds it alone**, as one that holds a `//` comment.
- **A code fix that places, moves, or guards such a comment** treats it as a `//` or `/* */` comment in the same place: behind code it belongs to that code's line (SHARED-COMMENT-013), and on a line of its own to the code below it. Where the fix takes code along by the token that holds the comment, and the parser gives the comment to another token than an ordinary one, the fix is withheld instead; the spec of each such fix states it. The parser does so only in the documentation modes `Parse` and `Diagnose`. In `None`, the fix is offered as for a `//` or `/* */` comment.

A comment that documents a declaration is laid out and reported as before.

## Why

The compiler ignores such a comment, so it is a remark like any other. The formatter and the rules treated it as documentation as soon as it stood on a line of its own: they removed the blank line the author left below it, rewrote its text into the layout of a documentation header, and asked for a blank line where the same remark in `/* */` gets none. The same comment behind code was already treated as an ordinary one, so the result depended on the line it stood on.

## Visible output changes

*Before* is the output on `main`, *After* the output of this change.

### 1. The blank line below the comment stays

Input:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// y

        a++;

        /// first

        /// second
        a--;
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */

    int _b;
}
```

Before:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */
        a--;

        /// y
        a++;

        /// first
        /// second
        a--;
    }

    [Obsolete]

    /** z */
    void A()
    {
    }

    int N(int a,

          /** v */
          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

RH8302 reports the blank line below each of the six comments of the input.

After — RH8302 reports only the one below `/** documents _b */`:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// y

        a++;

        /// first

        /// second
        a--;
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

### 2. No blank line above a `/** */` comment that shares its line with the code behind it

Input:

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;

        /** b */ }

        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;
    /** documents _b */ int _b;
}
```

Before:

```csharp
using System;

class C
{
    [Obsolete]

    /** x */ void M(int a)
    {
        a++;

        /** y */ a--;
        N(a,

          /** z */ 2);

        if (a > 0)
        {
            a++;

        /** b */ }

        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;

    /** documents _b */ int _b;
}
```

After:

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;
        /** b */ }
        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;

    /** documents _b */ int _b;
}
```

### 3. The text of a `///` comment stays as written

Input:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    ///<summary>Documents _b.</summary>
    int _b;
}
```

Before:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /// w
        a--;

        /// <summary>
        /// Local.
        /// </summary>
        a++;

        /// <summary>
        /// One.
        /// </summary>
        /// <remarks>
        /// Two
        /// three
        /// </remarks>
        a--;
    }

    [Obsolete]

    /// <summary>
    /// Behind the attribute list.
    /// </summary>
    void A()
    {
    }

    /// <summary>
    /// Documents _b.
    /// </summary>
    int _b;
}
```

RH8301 reports `///w` and both `///<summary>` lines, RH8305 all four summaries, and RH8304 and RH8307 the `<remarks>` element.

After — RH8301 and RH8305 report only the comment that documents `_b`, and RH8304 and RH8307 nothing:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    /// <summary>
    /// Documents _b.
    /// </summary>
    int _b;
}
```

A comment that sorting puts above its using directive (FMT-USING-006) keeps its text as well. Input:

```csharp
using System.Text; ///<summary>a</summary>
using System.Linq;

class C
{
    int _a;
}
```

Before:

```csharp
using System.Linq;

/// <summary>
/// a
/// </summary>
using System.Text;

class C
{
    int _a;
}
```

After:

```csharp
using System.Linq;

///<summary>a</summary>
using System.Text;

class C
{
    int _a;
}
```

Whitespace behind `///` on a line without other text stays too, as behind `//`.

### 4. RH5020 reports the comment instead of RH8303

Before:

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH8303:///|} <c>x</c>
        /// more
        a--;
        {|RH8303:/**|} y */
        a++;
        {|RH8303:/**|} z */ a--;

        switch (a)
        {
            case 1:
                {|RH8303:/**|} first */
                a++;
                break;
        }
    }

    int _a;
    {|RH8303:/**|} documents _b */
    int _b;
}
```

After — the comment behind the `case` label is no longer reported, because the formatter writes no blank line there:

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH5020:/// <c>x</c>|}
        /// more
        a--;
        {|RH5020:/** y */|}
        a++;
        {|RH5020:/** z */|} a--;

        switch (a)
        {
            case 1:
                /** first */
                a++;
                break;
        }
    }

    int _a;
    {|RH8303:/**|} documents _b */
    int _b;
}
```

The fix inserts one blank line above the reported comment, as the fix of RH8303 did.

### 5. RH3201 reports an empty comment that documents nothing

Before, RH3201 reports nothing here. After:

```csharp
class C
{
    void M(int a)
    {
        a++; {|RH3201:///|}
        a--;

        {|RH3201:///|}
        a++;

        {|RH3201:/** */|}
        a--;
    }

    /** */
    int _a;
}
```

The fix removes the three comments:

```csharp
class C
{
    void M(int a)
    {
        a++;
        a--;

        a++;

        a--;
    }

    /** */
    int _a;
}
```

An empty line of such comments between two comment lines is a paragraph break and is not reported, as with `//`.

Where empty comments keep an older comment from documenting a declaration, no fix is offered for any of them, as for `//` before this change. Input:

```csharp
class C
{
    /// <summary>First.</summary>
    ///

    //
    /// <summary>Second.</summary>
    int _a;
}
```

Before, RH3201 reports the `//` without a fix. After, it reports the empty `///` as well, also without a fix:

```csharp
class C
{
    /// <summary>First.</summary>
    {|RH3201:///|}

    {|RH3201://|}
    /// <summary>Second.</summary>
    int _a;
}
```

An empty `///` that is itself the detached comment can be removed, and the fix for the `//` behind it is offered once it is gone.

### 6. Code fixes that lay out code around the comment

Every code fix that lays out a node through the formatter gives a comment inside it the layout above. As far as known, these are the fixes of RH3202 to RH3209, RH5101 to RH5109, RH5111, RH5205, RH5206, RH5301 to RH5308, RH5401, RH5403, RH5404, RH5417, RH5419, and RH7101. The fixes of RH7201 to RH7207 only sort directives and never changed the text of a comment.

RH3202, input:

```csharp
class C
{
    int N(int a, int b) => N(1,
        /** x */ 2);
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
        return N(1,
                 /** x */ 2);
    }
}
```

RH5303, input:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<int> { 1,
            /// x

            2 };
    }
}
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<int>
                {
                    1,

                    /// x
                    2
                };
    }
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<int>
                {
                    1,

                    /// x

                    2
                };
    }
}
```

The fix of RH5205 lays out a statement lambda. A comment in front of a local function in it documents nothing, so its elements stay as written, as FMT-DOC-003 states. Input:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
        {
            /// <remarks>
            /// First line.
            /// Second line.</remarks>
            void L()
            {
            }

            L();
        };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
                       /// <remarks>
                       /// First line.
                       /// Second line.
                       /// </remarks>
                       void L()
                       {
                       }

                       L();
                   };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
                       /// <remarks>
                       /// First line.
                       /// Second line.</remarks>
                       void L()
                       {
                       }

                       L();
                   };
    }
}
```

### 7. RH5114 splits a line with `/** */` comments between two directives

`using System; /** first */ using System.Linq;` is reported on `main` without a fix, although RH5114-003 names no exception; several comments between the directives, such as `/** a */ /* b */`, give no fix either. The fix now gives the output the requirement always demanded; only its text and example grew:

```csharp
using System; /** first */
using System.Linq;
```

### 8. RH8308 does not report text in a comment that documents nothing

Input:

```csharp
class C
{
    void M(int a)
    {
        a++; /// <remarks>x</remarks> tail
        a--;

        /// <remarks>x</remarks> tail
        a--;

        /** <remarks>x</remarks> tail */
        a--;
    }

    int _a; /// <remarks>x</remarks> tail
    int _b;
}
```

Before, RH8308 reports `tail` in the three `///` comments, and its fix deletes it. After, it reports only the comment that documents `_b`, and the fix gives:

```csharp
class C
{
    void M(int a)
    {
        a++; /// <remarks>x</remarks> tail
        a--;

        /// <remarks>x</remarks> tail
        a--;

        /** <remarks>x</remarks> tail */
        a--;
    }

    int _a; /// <remarks>x</remarks>
    int _b;
}
```

The `/** */` comment is not reported before or after.

### 9. RH5020 in a build that does not parse documentation, and below a comment behind code

Before, in the documentation mode `None`:

```csharp
class C
{
    int _a;
    {|RH5020:/** documents _b */|}
    int _b;

    void M(int a)
    {
        a++;
        {|RH5020:/** y */|}
        a--;
        a++; /// one
             {|RH5020:/// two|}
        a--;
        a++; // three
        {|RH5020:/// four|}
        a--;
    }
}
```

After, in every documentation mode:

```csharp
class C
{
    int _a;
    /** documents _b */
    int _b;

    void M(int a)
    {
        a++;
        {|RH5020:/** y */|}
        a--;
        a++; /// one
             /// two
        a--;
        a++; // three
        {|RH5020:/// four|}
        a--;
    }
}
```

Where documentation is parsed, RH8303 reports the comment of `_b`, before and after.

### 10. RH5306 does not report a list pattern with the comment

Input:

```csharp
class C
{
    bool M(int[] v)
    {
        return v is [
            /// first
            1,
            2
        ];
    }

    bool N(int[] v)
    {
        return v is
               /** own line */
               [1,
                2];
    }

    bool O(int[] v)
    {
        return v is [1,
                     2] /** behind */;
    }

    bool P(int[] v)
    {
        return v is /** same line */
               [1,
                2];
    }
}
```

Before, all four list patterns are reported, and the fix lays each of them out, the one in `M` as:

```csharp
class C
{
    bool M(int[] v)
    {
        return v is [
                        /// first
                        1,
                        2
                    ];
    }
}
```

After, only the one in `P` is reported and laid out, as with a `//` or `/* */` comment in each place. Formatting the document still lays out the one in `M`; it leaves a document that holds one of the other three unchanged and reports it as unsupported, as before.

### 11. The RH5203 fix moves the comment with its argument

Input:

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
            /// two
            2);
        M(1,
            /** two */
            2);
        M(1, /// one
            2);
    }
}
```

Before:

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
            /// two
          2);
        M(1,
            /** two */
          2);
        M(1, /// one
          2);
    }
}
```

After:

```csharp
class C
{
    void M(int a, int b)
    {
        M(1,
          /// two
          2);
        M(1,
          /** two */
          2);
        M(1, /// one
          2);
    }
}
```

### 12. The RH5030 and RH3208 fixes keep the comment behind the closing brace

Input:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } /// note
        a++;
        if (a > 1)
        {
            a++;
        }
        /// next
        a++;
    }

    int F(int a)
    {
        int L(int x) => x; /// local
        return L(a);
    }
}
```

Before (`·` marks a space at the end of a line):

```text
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }·

/// note
        a++;
        if (a > 1)
        {
            a++;
        }

        /// next
        a++;
    }

    int F(int a)
    {
        int L(int x)
        {
            return x;
        }·
/// local
        return L(a);
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        } /// note

        a++;
        if (a > 1)
        {
            a++;
        }

        /// next
        a++;
    }

    int F(int a)
    {
        int L(int x)
        {
            return x;
        } /// local

        return L(a);
    }
}
```

### 13. Statement blank-line fixes and brace fixes keep the comment on its line

Every code fix that inserts a blank line in front of a statement (SHARED-STMT-004) or wraps a body in braces (SHARED-BRACE-002) decided by the token that holds the comment. On `main`, the first kind tears a comment behind the statement in front off its line, and the second inserts an empty line, or gives no fix for a body that spans lines below `if (b) /// head`. Both requirements always demanded the output below, so these are bug fixes.

RH5002, input:

```csharp
class C
{
    void M(int a)
    {
        a++; /// other
        if (a > 1) { }
    }
}
```

Before (`·` marks a space at the end of a line):

```text
class C
{
    void M(int a)
    {
        a++;·

/// other
        if (a > 1) { }
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    {
        a++; /// other

        if (a > 1) { }
    }
}
```

RH5405, input:

```csharp
class C
{
    int M(bool b)
    {
        if (b)
            return 1; /// one
        else
            return 2;
    }
}
```

Before:

```csharp
class C
{
    int M(bool b)
    {
        if (b)
        {
            return 1; /// one

        } else
        {
            return 2;
        }
    }
}
```

After:

```csharp
class C
{
    int M(bool b)
    {
        if (b)
        {
            return 1; /// one
        }
        else
        {
            return 2;
        }
    }
}
```

### 14. Two fixes that misplaced the comment are withheld

This entry describes the documentation modes `Parse` and `Diagnose`; its last paragraph covers `None`.

- RH3102 removed the `;` of `; /// done` and left the comment in column 1. RH3102-004 always demanded that no fix is offered there, as for `; // done` in every documentation mode.
- RH7004 moved a comment behind a using declaration that ends its block behind the new block: `using var s = new MemoryStream(); /** resource */` became a `using` statement with `} /** resource */`. No fix is offered there now, as already where statements follow the declaration.

These rules offer no fix for such a comment before and after, although they give one for a `//` or `/* */` comment in the same place: RH5101, RH5102, RH5107, RH5108, and RH5109 with the comment in front of the opening parenthesis, RH7004 with the comment behind the declaration or the block's last statement, RH3103 with it in front of the type or inside the angle brackets, RH3102 with it behind the token in front of the `;`, and every fix that moves a declaration or an accessor (SHARED-ORDER-009), such as RH7102, with it behind the moved code. Their specs state it now.

In the documentation mode `None`, nothing in this entry changes the output: RH7004 and the fixes of the paragraph above are offered before and after, and treat the comment as a `//` or `/* */` comment in the same place, and RH3102 offers no fix for `; /// done` before and after.

## Decisions

### Maintainer answers

All questions, asked in two batches, were answered "as recommended". Each answer holds for every position in which the comment documents nothing.

1. The blank line below such a comment stays, for `///` and `/** */` alike, collapsed to one, and RH8302 does not report it. Directly in front of a closing brace it goes, as below a `//` comment.
2. The blank line above a `/** */` comment that documents nothing and shares its line with the code behind it is decided as for `/* */`.
3. The text of a `///` comment on its own line that documents nothing stays as written, also when sorting moves the comment above its using directive. RH8301, RH8304, RH8305, and RH8307 do not report it. RH8401 is unchanged.
4. RH5020 reports such a comment wherever it reports a `//` or `/* */` comment. RH8303 reports only a comment that documents a declaration.
5. RH3201 reports an empty `///` or `/** */` comment that documents nothing, on its own line and behind code, and not one that documents a declaration.
6. RH8308 reports only a comment that documents a declaration, and never a `/** */` comment, as before.
7. RH5020 does not report a comment that documents a declaration in any documentation mode, and reports one that documents nothing in every mode.
8. RH5020 never reports a later line of a `///` comment that starts behind code. In `a++; // three` with `/// four` on the next line, `/// four` is a comment of its own and is reported.
9. RH5306 does not report a list pattern with a `///` or `/** */` comment inside, as with a `//` comment.
10. The RH5203 fix moves a `///` or `/** */` line above the argument with it. A comment behind the comma stays there.
11. The RH5030 and RH3208 fixes keep a `///` or `/** */` comment behind the closing brace on the brace's line, with the blank line below it. A comment on its own line below the brace stays directly above the statement, with the blank line above it. These two rules are the complete list of this answer.

Three cases follow these answers. RH5306 treats a comment in front of the opening bracket on a line of its own, and one behind the closing bracket on its line, as RH5306-001 states for every comment (answer 9). A later line of a `///` comment behind a comma stays with that comment in the RH5203 fix (answers 8 and 10), and one behind a closing brace stays with it in the RH5030 and RH3208 fixes (answers 8 and 11); the formatter keeps both there.

### Which line the comment belongs to has one statement

SHARED-COMMENT-013 says that such a comment behind code belongs to that code's line, together with the later lines of a `///` comment. The statement fixes, the brace fixes, RH5020, RH5030, RH3208, and RH5203 refer to it instead of each reading it from the token that holds the comment.

### Fixes that stay withheld

Where a fix takes code along by its tokens, the parser's choice of the token behind the comment decides what the fix would leave behind. The parser makes that choice only in the documentation modes `Parse` and `Diagnose`; in `None`, the comment belongs to the token in front of it, the result is the one a `//` or `/* */` comment gets, and the fix stays offered. The input is rare, and the withheld fix damages nothing, so these fixes are not taught to carry the comment; entry 14 names them.

### The cause decides, not the place

The requirements ask one question, whether the comment documents a declaration. Where the comment stands still decides its line: one behind code stays there, and one on a line of its own stays on that line. A second set of requirements for comments on their own line would repeat the first.

### The element layout holds for documentation only

The requirements that lay out an element's tags and separate neighbouring elements (FMT-DOC-008 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020) do not apply to a comment that documents nothing: answer 3 keeps its text in every such position. This includes a comment in front of a local function, which the compiler does not read as documentation. The example with two local functions in [the change doc of that layout](documentation-element-tags-and-inline-elements.md), entry 9, shows the output before this decision; what the entry states, that a code fix writes such a comment as the formatter does, still holds. In front of a member of a type, nothing changes.

### Two comments that sorting joins keep their text

Two `///` comments that sorting brings together in front of one directive are one comment to the parser (FMT-USING-010, FMT-PIPE-021). They document nothing, so an XML element that spans both is not laid out any more; the two lines stay as written.

### A directive below `/* b */` and `/// c`

SHARED-BLANK-011 keeps a blank line only where a directive would not compile without it. Below two comments on two lines, the blank line went because `/// c` is a documentation comment. It now goes only when `/// c` documents a declaration.

### What counts as empty

RH3201 reads a `/** */` comment as it reads a `/* */` one: only whitespace and line breaks make it empty. A comment whose later lines hold a `*` has text and is not reported, in either form. `/***/` is a `/* */` comment with the text `*`, so it is not empty either.

### An empty comment between a remark and documentation

RH3201-009 withholds the fix for every empty comment that keeps an older comment from documenting a declaration. An empty `///` or `/** */` comment that documents nothing is now an empty comment too, so the requirement covers it in both parts: as one of the empty comments between the two, and as the older comment. Without its separator, an empty older comment would become documentation without text, which RH3201 does not report, so the result would depend on which fix runs first. Such code is rare, and the withheld fix damages nothing.

## Alternatives considered

- **Keep the blank line only below a `/** */` comment and remove it below `///`.** Rejected by answer 1: the two forms would differ without a reason, and the formatter keeps the blank line below both behind code.
- **Keep removing the blank line below every such comment.** Rejected by answer 1: it detaches no documentation.
- **Keep inserting the blank line above a `/** */` comment in front of code on its line.** Rejected by answer 2: a `/* */` comment there gets none.
- **Keep laying out the text of a `///` comment on its own line.** Rejected by answer 3: the text is no documentation, and behind code it already stays.
- **Let RH8303 keep asking for the blank line above the comment.** Rejected by answer 4: RH5020 is the rule for ordinary comments.
- **Let no rule ask for that blank line.** Rejected by answer 4: the formatter still inserts it, and a `//` comment in the same place is reported.
- **Let RH8308 keep reporting such a comment.** Rejected by answer 6: its fix deletes words of a remark.
- **Let RH5020 report documentation in a build that does not parse it.** Rejected by answer 7: the same source would give another report with a project setting.
- **Let RH5020 report a later line of a `///` comment behind code.** Rejected by answer 8: the formatter never writes the blank line it would ask for.
- **Keep RH5306 reporting a list pattern with such a comment.** Rejected by answer 9: a `//` comment there leaves the pattern alone.
- **Keep the comment's column in the RH5203 fix.** Rejected by answer 10: the formatter aligns it with the argument.
- **Withhold the RH5030 and RH3208 fixes for a comment behind the brace.** Rejected by answer 11: a `//` comment there gets a fix.
- **Repair the withheld fixes too.** Rejected: more code for a rare input that nothing damages.
- **Withhold them in the documentation mode `None` as well.** Rejected: the reason for withholding them does not exist there, and a `//` or `/* */` comment in the same place gets the fix.
- **Leave an empty `///` or `/** */` comment to the documentation rules.** Rejected by answer 5: no rule reports an empty `/** */` comment in a method body.
