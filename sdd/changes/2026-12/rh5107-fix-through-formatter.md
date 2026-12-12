# The RH5107 fix lays out the parameter list through the formatter

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5107-003 (changed), RH5107-004 (changed) |

## What

The RH5107 code fix no longer moves only the reported comma with a text edit of its own. It lays out the parameter list that holds the comma as the formatter lays it out in place, with the parameters as the parts that keep their own code (SHARED-FIX-013, FMT-PIPE-035), as the RH5109 fix does for the same construct (RH5109-003). Every comma of the list ends the line of the parameter in front of it, every parameter starts its own line aligned one column right of the opening parenthesis, the first parameter stands directly behind the opening parenthesis, and the closing parenthesis stands on the line on which the last parameter ends.

The fix is withheld when a comment or a preprocessor directive sits anywhere in that parameter list, as the RH5109 fix is (RH5109-004), instead of only when a comment stands behind the reported comma on its line. A comment behind the closing parenthesis, or on the line of the token in front of the opening parenthesis, still leaves the fix offered.

What RH5107 reports does not change. The rule page's *How to fix it* describes the fix's result for the whole list.

## Why

thoenissen/Reihitsu#1758 found that the fix computed a column of its own: it replaced the comma's line prefix with spaces up to the column of the list's first parameter, or removed a line that held only the comma and left the next parameter in whatever column it had. The formatter's line-break and indentation phases own the same decision (FMT-BREAK-011, FMT-BREAK-012, FMT-INDENT-012), so the fix and the formatter laid out one list twice, and on several inputs the two differed: formatting a fixed file still changed the parameter list.

Laying the list out through the formatter removes the fix's own layout decision. Formatting the result changes the list no further, and the RH5107 and RH5109 fixes give the same layout for the same list. The fix result is still not the whole-document formatting of the same code: each parameter keeps its own code apart from the joins inside it, an opening parenthesis that starts a line stays on it, and code outside the parameter list is not formatted. What holds is that formatting the fixed document changes the layout of the parameter list no further — where its parameters start, its commas, and its parentheses.

The maintainer decided (thoenissen/Reihitsu#1758, squad run batch 1): the fix lays out the whole parameter list through the formatter, as the RH5109 fix does, and a comment or a directive anywhere in the parameter list withholds the fix, as it does for RH5109; a comment right behind the comma stays withheld.

## Visible output changes

Each input below is reported by RH5107 on the comma that starts a line; `before` is the result of the RH5107 code fix applied until the diagnostic is gone, `after` the result this change specifies.

**1. A parameter behind a removed comma line is aligned**

```csharp
// input
class C
{
    void A(int a
           ,
        int b)
    {
    }
}
```

```csharp
// before
class C
{
    void A(int a,
        int b)
    {
    }
}
```

```csharp
// after
class C
{
    void A(int a,
           int b)
    {
    }
}
```

**2. A first parameter below the opening parenthesis joins it** (RH5108 also reports the list)

```csharp
// input
class C
{
    void B(
        int a
        , int b)
    {
    }
}
```

```csharp
// before
class C
{
    void B(
        int a,
        int b)
    {
    }
}
```

```csharp
// after
class C
{
    void B(int a,
           int b)
    {
    }
}
```

**3. Two parameters that share a line are split** (RH5109 also reports the list)

```csharp
// input
class C
{
    void D(int a, int b
           , int c)
    {
    }
}
```

```csharp
// before
class C
{
    void D(int a, int b,
           int c)
    {
    }
}
```

```csharp
// after
class C
{
    void D(int a,
           int b,
           int c)
    {
    }
}
```

**4. A closing parenthesis on its own line joins the last parameter** (RH5106 also reports it)

```csharp
// input
class C
{
    void E(int a
           , int b
        )
    {
    }
}
```

```csharp
// before
class C
{
    void E(int a,
           int b
        )
    {
    }
}
```

```csharp
// after
class C
{
    void E(int a,
           int b)
    {
    }
}
```

**5. A later parameter that is not aligned is aligned**

```csharp
// input
class C
{
    void F(int a
           , int b,
        int c)
    {
    }
}
```

```csharp
// before
class C
{
    void F(int a,
           int b,
        int c)
    {
    }
}
```

```csharp
// after
class C
{
    void F(int a,
           int b,
           int c)
    {
    }
}
```

**6. One application corrects every comma of the list**

```csharp
// input
class C
{
    void M(int a
           , int b
           , int c)
    {
    }
}
```

`before`: one application of the fix moves the comma it is invoked on; the other comma is still reported until its own fix is applied. `after`: one application gives the final result. The final text is the same:

```csharp
// before and after, final
class C
{
    void M(int a,
           int b,
           int c)
    {
    }
}
```

**7. The line breaks inside a parameter that formatting joins are joined** (FMT-PIPE-035 *Joins inside a part*): between a parameter's type and its name (`N`, FMT-BREAK-015), behind a parameter's attribute list (`M`, FMT-BREAK-062), around the `=` of a default value (`P`, FMT-BREAK-015, FMT-BREAK-016), and inside a member access in a default value (`Q`, FMT-BREAK-061)

```csharp
// input
using System;

class AAttribute : Attribute
{
}

class C
{
    const int K = 1;

    void N(int
               a
           , int b)
    {
    }

    void M([A]
           int a
           , int b)
    {
    }

    void P(int a
           , int b
           =
           1)
    {
    }

    void Q(int a
           , int b = C
               .K)
    {
    }
}
```

```csharp
// before
using System;

class AAttribute : Attribute
{
}

class C
{
    const int K = 1;

    void N(int
               a,
           int b)
    {
    }

    void M([A]
           int a,
           int b)
    {
    }

    void P(int a,
           int b
           =
           1)
    {
    }

    void Q(int a,
           int b = C
               .K)
    {
    }
}
```

```csharp
// after
using System;

class AAttribute : Attribute
{
}

class C
{
    const int K = 1;

    void N(int a,
           int b)
    {
    }

    void M([A] int a,
           int b)
    {
    }

    void P(int a,
           int b = 1)
    {
    }

    void Q(int a,
           int b = C.K)
    {
    }
}
```

**8. A parameter that spans lines moves as one piece**

```csharp
// input
class C
{
    void O(int a
           , int b = 1 +
                     2)
    {
    }
}
```

```csharp
// before: `int b` moves two columns to the left, `2` stays in its column
class C
{
    void O(int a,
           int b = 1 +
                     2)
    {
    }
}
```

```csharp
// after: the line of `2` moves with `int b`
class C
{
    void O(int a,
           int b = 1 +
                   2)
    {
    }
}
```

**8b. A parameter that spans lines and would move left of the indentation of the opening parenthesis's line is laid out with the list** (FMT-PIPE-035, *A part that cannot keep its lines*)

```csharp
// input
class C
{
    void K(int a
               , int b = 1 +
          2)
    {
    }

    void L(int a
               , int b = 1 +
         2)
    {
    }
}
```

```csharp
// before: `int b` moves six columns to the left, `2` stays in its column
class C
{
    void K(int a,
           int b = 1 +
          2)
    {
    }

    void L(int a,
           int b = 1 +
         2)
    {
    }
}
```

```csharp
// after: in `K` the line of `2` moves with `int b` and lands exactly in the column of `void`, keeping its code; in `L` it would land left of `void`, so the parameter is laid out as the formatter lays it out
class C
{
    void K(int a,
           int b = 1 +
    2)
    {
    }

    void L(int a,
           int b = 1
                   + 2)
    {
    }
}
```

**9. A blank line between a parameter and the comma behind it goes away**

```csharp
// input
class C
{
    void M(int a

           , int b)
    {
    }
}
```

```csharp
// before
class C
{
    void M(int a,

           int b)
    {
    }
}
```

```csharp
// after
class C
{
    void M(int a,
           int b)
    {
    }
}
```

A blank line between the comma and the parameter behind it stays, before and after.

**10. A comment that starts the line behind the comma's line withholds the fix**

```csharp
// input
class C
{
    void T(int a
           ,
           /* c */ int b)
    {
    }
}
```

```csharp
// before
class C
{
    void T(int a,
           /* c */ int b)
    {
    }
}
```

`after`: reported, no code fix is offered; the input stays as written. The same holds for a documentation comment there (`/** c */ int b`), in every documentation mode.

**11. A comment or a directive elsewhere in the list withholds the fix**

```csharp
// input
class C
{
    void W(int a, // c
           int b
           , int c)
    {
    }

    void X(int a
           , int b = 1 /* c */)
    {
    }

    void Y(int a
           , int b,
#pragma warning disable CS0168
           int c)
    {
    }

    void Z(int a
           , int b,
#if DEBUG
#endif
           int c)
    {
    }

    void O
        // c
        (int a
         , int b)
    {
    }
}
```

```csharp
// before
class C
{
    void W(int a, // c
           int b,
           int c)
    {
    }

    void X(int a,
           int b = 1 /* c */)
    {
    }

    void Y(int a,
           int b,
#pragma warning disable CS0168
           int c)
    {
    }

    void Z(int a,
           int b,
#if DEBUG
#endif
           int c)
    {
    }

    void O
        // c
        (int a,
         int b)
    {
    }
}
```

`after`: every comma is reported, no code fix is offered; the input stays as written.

**12. A tab in front of a line of a parameter that spans lines withholds the fix** (SHARED-FIX-013, *Withholding*)

```csharp
// input; the line of `2` is indented with five tabs and one space
class C
{
    void M(int a
           , int b = 1 +
					 2)
    {
    }
}
```

```csharp
// before
class C
{
    void M(int a,
           int b = 1 +
					 2)
    {
    }
}
```

`after`: reported, no code fix is offered; the input stays as written.

**13. A syntax error in the document withholds the fix** (SHARED-FIX-011)

```csharp
// input
class C
{
    void M(int a
           , int b)
    {
    }

    void N(
}
```

`before`: the fix moves the comma (`void M(int a,⏎           int b)`). `after`: reported, no code fix is offered.

**14. The rule page**

*How to fix it* in `documentation/rules/RH5107.md` before:

> Move the comma to the end of the preceding line. When another parameter stayed on the comma's own line, it is aligned under the first parameter of the list; when nothing did, the now-empty line is removed instead of left behind. The code fix applies this change automatically.

after:

> Move the comma to the end of the preceding line, so that every parameter starts its own line, aligned under the first parameter of the list. The code fix applies this change automatically to the whole parameter list: it moves every comma that starts a line, puts the first parameter directly behind the opening parenthesis and each further parameter on its own line, and puts the closing parenthesis on the line of the last parameter.

The page's example does not change.

Unchanged: what RH5107 reports; the result for a list whose parameters are already aligned under the first one (the RH5107-003 examples before this change, the lambda and the union of RH5107-001); a list whose opening parenthesis starts a line, which keeps it there and aligns the parameters to it; the code inside a parameter, such as `int  a`; a comment behind the reported comma on its line, which withholds the fix as before; and a comment behind the closing parenthesis or on the line of the token in front of the opening parenthesis, which leaves the fix offered.

## Decisions

### The fix lays out the whole parameter list

The maintainer chose to lay out the whole parameter list through the formatter, with the parameters as the parts (changes 1 to 5). It is the only way the fix result equals the formatter's layout of the node the fix formats; keeping today's results would need the fix's own column and line decision, which is what thoenissen/Reihitsu#1758 removes. Changes 6 to 9 (8b included), 12, and 13 follow from that construct and its parts: SHARED-FIX-013 and FMT-PIPE-035 state how the parts keep their code, when a tab withholds the fix, and SHARED-FIX-011 when a fix that formats through the formatter is offered.

### A comment or directive anywhere in the list withholds the fix

The maintainer chose that a comment or a preprocessor directive anywhere in the parameter list withholds the fix, as RH5109-004 does for the same list (changes 10 and 11). Laying out the list would move the comment or the directive; such a list is rare, because RH5035 reports every comment inside it.

### The rule page describes the result for the whole list

*How to fix it* described the old fix's alignment rule and its removed line, which no longer describe the result. The page states what the fix does to the list without naming the formatter.

## Alternatives considered

- **Keep the fix's results and leave the issue unimplemented** — rejected by the maintainer: the formatter cannot produce those results, so the fix would keep its own layout decision.
- **Keep today's narrower guard and rely on the formatter's refusal of unsupported shapes for other comments** — rejected: RH5109-004 already states the list-wide guard for the same construct, and two guards for one list would let the two fixes diverge.
- **Offer the fix when a comment stands behind the comma and accept the formatter's placement of it** — rejected: not asked for by the issue, and it would change the result for a rare class that RH5107-004 deliberately withholds.
- **Retire RH5107-003 and RH5107-004 and add new requirements** — rejected: the requirements keep their subject, the fix's result and when it is withheld; changing them in place keeps the tests that cover the unchanged cases tied to the same IDs.
