# Formatter — Line breaks: lists and expressions

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`, `ListElementInteriorJoinRewriter`, `ListElementInteriorUtilities`, `PatternLineStartUtilities`, `PatternChainUtilities`, `LineBreakListRewriter`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `QueryClauseLineBreakRewriter` |
| Uses | FMT-BLANK-001, FMT-DOC-001, FMT-DOC-003, FMT-DOC-014, FMT-INDENT-012, FMT-INDENT-016, FMT-INDENT-019, FMT-INDENT-020, FMT-INDENT-022, FMT-INDENT-023, FMT-INDENT-026, FMT-INDENT-028, FMT-INDENT-034, FMT-INDENT-035, FMT-INDENT-041, FMT-PIPE-004, FMT-PIPE-014, FMT-PIPE-024, FMT-PIPE-035, FMT-PIPE-042, FMT-SPACE-026, FMT-STRUCT-019, FMT-STRUCT-029, FMT-SWITCH-001, FMT-UNSUP-008, FMT-UNSUP-009, FMT-UNSUP-011, FMT-UNSUP-015, FMT-UNSUP-016, FMT-UNSUP-017, FMT-UNSUP-020, FMT-UNSUP-022, FMT-UNSUP-026, RH5302-001, RH5302-002, RH5302-006, RH5308-001, RH5308-008, RH5419-003, RH5419-004, SHARED-BLANK-008, SHARED-CHAIN-001, SHARED-CHAIN-002, SHARED-CHAIN-003, SHARED-CHAIN-004, SHARED-CHAIN-005, SHARED-CHAIN-006, SHARED-COMMENT-006, SHARED-JOIN-004 |

This spec covers the line breaks of lists and expressions: argument, parameter, attribute, and type-argument lists, list elements, the clauses of a query and the orderings of an `orderby` clause, assignments, operators, conditionals, chains, initializers, collection expressions, patterns, the arms of switch expressions, base lists, and lambda return types. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.
- The line breaks inside a switch-expression arm, between its pattern, its `when` clause, its `=>`, and its value: the requirements of the constructs in the arm decide them, such as FMT-BREAK-041 for the gaps in front of `when` and `=>`. Where each arm starts its line is FMT-BREAK-060's.

## Requirements

### FMT-BREAK-011 — Parameter lists hug their declaration

A comma between parameters MUST stay at the end of the previous parameter's line, and the closing parenthesis MUST stay on the line of the last parameter. This holds for every parameter list — methods, constructors, operators, delegates, local functions, records, primary constructors, the case-type list of a union declaration (`union U(int, string)`), anonymous methods, parenthesized lambdas, and indexers, whose bracketed parameter list (`this[int a, int b]`) has its brackets in place of the parentheses (FMT-PIPE-014). The opening parenthesis MUST stay on the declaration line for every one of these parameter lists except a parenthesized lambda's; the opening bracket of an indexer's parameter list stays on the line of `this`. A comment, a directive, or disabled text between the opening parenthesis and the token of the declaration in front of it — the name, the `>` of a type parameter list, the operator's token, the last token of a conversion operator's type, the `delegate` of an anonymous method, or the `extension` keyword — refuses the input, and so does one between `this` and the `[` (FMT-UNSUP-017), on a line of its own and on one line alike, so the join of the opening parenthesis or bracket never meets one where the input holds the declaration. FMT-BREAK-058 joins a wrapped parameter list of an indexer onto one line; the commas and the closing bracket of one that stays on several lines are placed by this requirement.

The opening parenthesis of a parenthesized lambda is the lambda's first token unless a modifier or a return type stands in front of it, and this requirement does not move it: the requirement that owns the gap in front of the lambda decides it — inside a list element FMT-BREAK-015 joins it, as the first element of a list FMT-BREAK-012 does, and as an assignment's value FMT-BREAK-016 does — and where no requirement joins that gap, the phase leaves its line break and its blank lines as written (FMT-BREAK-030). When a modifier or a return type stands in front of the opening parenthesis, the gap in front of the parenthesis lies inside the lambda: behind a modifier FMT-BREAK-041 joins it, and behind a return type FMT-BREAK-045 does. A line break that another requirement inserts in front of the lambda — in front of an element of an initializer (FMT-BREAK-021) or of a collection expression (FMT-BREAK-022), or of a list element (FMT-BREAK-012) — stays, as in front of any other expression.

Why: A parenthesis or comma at the start of a line separates the declaration from its parameters or a parameter from its separator, which is easy to misread. RH5107 reports such a comma and RH5106 such a closing parenthesis in every parameter list in parentheses, a union's case-type list and a parenthesized lambda's list included; RH5105 reports the opening parenthesis of the same lists except a parenthesized lambda's. The three report the brackets and commas of an indexer without an expression body as well (SHARED-JOIN-004); for an indexer with one, RH5419 reports a parameter list that spans several lines, and a line break between `this` and the `[`. The formatter also joins the list of an indexer with accessors that has one parameter per line and its commas last (FMT-BREAK-058), which no rule reports; it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). A parenthesized lambda has no name in front of its parameter list: its opening parenthesis starts an expression and is placed by the code around it, as RH5105 leaves it unreported. A rule that moved it would compete with the owner of the gap in front of the lambda; as an element of a wrapped list the lambda keeps its own line (FMT-BREAK-012).

Example:

```csharp
class C
{
    void M
        (int a
         , int b)
    {
    }

    void N(int a, int b
        )
    {
    }
}
```

```csharp
class C
{
    void M(int a,
           int b)
    {
    }

    void N(int a, int b)
    {
    }
}
```

Example — an indexer's opening bracket joins `this` and its closing bracket joins the last parameter; a list wrapped between its parameters is joined onto one line (FMT-BREAK-058), and one that a comment keeps on several lines has its commas at the ends of their lines and its closing bracket on the last parameter's line, as a method's has:

```csharp
class C
{
    int this
        [int a] => a;

    int this[int a
             , int b] => a;

    int this[string a, string b
        ] => 0;

    int this[long a, // a
             long b
        ] => 1;
}
```

```csharp
class C
{
    int this[int a] => a;

    int this[int a, int b] => a;

    int this[string a, string b] => 0;

    int this[long a, // a
             long b] => 1;
}
```

Example — a union's case-type list is laid out as a primary constructor's parameter list: its opening parenthesis joins the union's name, its commas end their lines, its closing parenthesis joins the last case type, and a wrapped list keeps one case type per line (FMT-BREAK-012), aligned under the first (FMT-INDENT-012):

```csharp
union U1
    (int, string);

union U2(int
         , string
         , long
    );
```

```csharp
union U1(int, string);

union U2(int,
         string,
         long);
```

Example — the opening parenthesis of an anonymous method moves onto the `delegate` line; a parenthesized lambda's comma and closing parenthesis are placed like any other, while a lambda argument on its own line keeps that line and the blank line above it:

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] items)
    {
        Func<int, int, int> f = delegate
            (int a, int b) { return a; };
        var total = items.Aggregate(0,
                                    (sum
                                     , item
                                    ) => sum + item);
        var other = items.Aggregate(0,

                                    (sum, item) => sum + item);
    }
}
```

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] items)
    {
        Func<int, int, int> f = delegate(int a, int b)
                                {
                                    return a;
                                };
        var total = items.Aggregate(0,
                                    (sum,
                                     item) => sum + item);
        var other = items.Aggregate(0,

                                    (sum, item) => sum + item);
    }
}
```

Example — a lambda element of a collection initializer and of a wrapped collection expression starts its own line like any other element:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M()
    {
        var list = new List<Func<int, int>> { (x) => x, (x) => x };
        Func<int, int>[] col = [(x) => x,
                                (x) => x];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M()
    {
        var list = new List<Func<int, int>>
                   {
                       (x) => x,
                       (x) => x
                   };
        Func<int, int>[] col = [
                                   (x) => x,
                                   (x) => x
                               ];
    }
}
```

### FMT-BREAK-012 — A list is on one line or one element per line

An argument list, a parameter list — the bracketed parameter list of an indexer included (FMT-BREAK-011) where FMT-BREAK-058 does not join it onto one line — and an attribute argument list MUST either have all its elements on one line or put every element on its own line. Which of the two a list gets is decided by its elements alone, with lines counted as SHARED-BLANK-008 counts them:

- A list is **multi-line** when two of its elements start on different lines — a line break in front of a comma separates the elements on either side of it — or when an element spans several lines (FMT-BREAK-013). Whether an element spans several lines is judged once every join of this phase inside it is made: a line break such a join removes does not count (FMT-BREAK-063). A multi-line list MUST become one element per line, with the first element on the line of the opening parenthesis or bracket, unless a comment, a directive, or disabled text holds it off that line (third bullet).
- A list whose elements all start on one line, none of them spanning lines, is **single-line**, also when a line break stands behind its opening parenthesis or bracket. Its elements MUST stay on that line, unless the line is longer than the maximum line length and the wrap by width breaks the list (FMT-BREAK-077), and its first element MUST join the line of the opening parenthesis or bracket. The closing parenthesis of an argument list and of an attribute argument list is FMT-BREAK-059's; the closing parenthesis or bracket of a parameter list is FMT-BREAK-011's.
- A first element that a comment, a preprocessor directive, or disabled text keeps off the line of the opening parenthesis or bracket — one of them stands between the opening delimiter and the element's first token, and a line break separates the two — cannot join that line (FMT-BREAK-001). It MUST stay at the start of its own line, and the list is then **multi-line**, also when all its elements start on that one line: every element MUST start its own line, and the first element stays where it is. Whether a line break separates them is decided as SHARED-BLANK-008 counts line breaks: in `Foo( /* a */ 1, 2)` no line break separates them, the first element is on the opening line, and the list stays single-line; in `Foo( // c⏎1, 2)` and `Foo(⏎/* c */⏎1, 2)` the first element is held, and the list becomes one element per line. A line break behind the opening delimiter with no comment, directive, or disabled text in the gap (`Foo(⏎1, 2)`) holds nothing, and the list is joined.

In a multi-line argument list and a multi-line attribute argument list, every comma MUST end the line of the element in front of it, as in a parameter list (FMT-BREAK-011): a comma that starts a line moves behind the element in front of it, and the element behind it starts its own line. A comment behind such a comma, on the comma's line, MUST move with the comma and stay behind it, as in a parameter list: `Foo(1⏎, /* c */ 2, 3)` becomes `Foo(1, /* c */⏎2,⏎3)`, and a `//` comment behind the comma keeps ending the line. This covers a comment of every kind: a documentation comment (`/** */`, `///`) behind the comma documents nothing, so it stays behind the comma as well (FMT-DOC-003, FMT-DOC-014): `Foo(1⏎, /** c */ 2)` becomes `Foo(1, /** c */⏎2)`, and in `Foo(1, /** c */ 2)` on one line it wraps nothing.

No comment, directive, or disabled text stands between an element and a comma on a later line: the formatter refuses an input that holds one there (FMT-UNSUP-009), so every comma that starts a line can move behind the element in front of it. A comment in front of a comma on the element's own line, such as `/* one */` in `Foo(1 /* one */, 2,⏎3)`, stays where it is.

Why: A partly wrapped list hides elements at the end of a line. Whether a list is wrapped is a question about its elements: a line break only behind the opening parenthesis puts every element on one line, so the list reads as a one-line list and is joined like one. A first element that a comment or a directive holds off the opening line already stands on a line of its own; joining it would cross the comment or the directive (FMT-BREAK-001), so the list is already wrapped at its first element and is laid out as a multi-line list around the held element. RH5102, RH5109, and RH5127 do not report such a list when its elements all start on one line, none of them spanning lines; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). Such a list is rare: RH5035 and RH5038 report a comment inside a parameter or argument list. Keeping the first element on the opening line lets the remaining elements align under it (FMT-INDENT). A comma at the end of a line shows that the list continues, as it does in a parameter list (FMT-BREAK-011). A comment behind a comma stays behind it, as in a parameter list and in a constraint clause (FMT-BREAK-037), so it goes where the comma goes. A comma that a comment or a directive kept off the element's line could not move without crossing it (FMT-BREAK-001); the formatter refuses that shape instead of laying the list out around it (FMT-UNSUP-009). RH5101 and RH5102 check this layout for an argument list, RH5108 and RH5109 for a parameter list, and RH5126 and RH5127 for an attribute argument list; RH5107 and RH5125 report a comma that starts a line.

Example:

```csharp
[Bar(
    1,
    2)]
class C
{
    void M(int a, int b,
           int c)
    {
        Foo(a, b,
            c);
        Foo(
            a,
            b);
        Foo(
            a, b);
        Foo(a, b, c);
    }
}
```

```csharp
[Bar(1,
     2)]
class C
{
    void M(int a,
           int b,
           int c)
    {
        Foo(a,
            b,
            c);
        Foo(a,
            b);
        Foo(a, b);
        Foo(a, b, c);
    }
}
```

Example — a comma at the start of a line makes the list multi-line and moves behind the element in front of it, in an argument list and in an attribute argument list:

```csharp
using System;

[AttributeUsage(AttributeTargets.All
    , AllowMultiple = true, Inherited = false)]
class C
{
    void M()
    {
        Foo(1
            , 2, 3);
        Foo(1
            , 2,
            3);
        Foo(a
            , b);
        Foo(Bar(1
                , 2), 3);
    }
}
```

```csharp
using System;

[AttributeUsage(AttributeTargets.All,
                AllowMultiple = true,
                Inherited = false)]
class C
{
    void M()
    {
        Foo(1,
            2,
            3);
        Foo(1,
            2,
            3);
        Foo(a,
            b);
        Foo(Bar(1,
                2),
            3);
    }
}
```

Example — a comment behind a comma that moves goes with the comma, and a block comment in front of a comma on the element's own line keeps nothing:

```csharp
class C
{
    void M()
    {
        Foo(1
            , /* c */ 2, 3);
        Foo(1
            , // c
            2, 3);
        Foo(1 /* one */, 2,
            3);
    }
}
```

```csharp
class C
{
    void M()
    {
        Foo(1, /* c */
            2,
            3);
        Foo(1, // c
            2,
            3);
        Foo(1 /* one */,
            2,
            3);
    }
}
```

Example — a first element that a comment or a directive keeps off the line of the opening parenthesis stays on its own line, and the list becomes one element per line:

```csharp
class C
{
    void N( // c
        int a, int b)
    {
    }

    void M()
    {
        Foo( // c
            1, 2);
        Foo(
#pragma warning disable CS0168
            1, 2);
#pragma warning restore CS0168
    }
}
```

```csharp
class C
{
    void N( // c
           int a,
           int b)
    {
    }

    void M()
    {
        Foo( // c
            1,
            2);
        Foo(
#pragma warning disable CS0168
            1,
            2);
#pragma warning restore CS0168
    }
}
```

Example — an indexer's parameter list that a comment keeps from being joined (FMT-BREAK-058) and that is wrapped between two of its parameters gets one parameter per line, and one wrapped only behind its opening bracket is joined, by FMT-BREAK-058:

```csharp
class C
{
    int this[int a, int b, // b
             int c] => a;

    int this[
        string a, string b] => 0;
}
```

```csharp
class C
{
    int this[int a,
             int b, // b
             int c] => a;

    int this[string a, string b] => 0;
}
```

Example — a documentation comment behind a comma, for a comma that starts a line, a list on several lines, and a list on one line:

```csharp
class C
{
    void Foo(int a, int b, int c)
    {
        Foo(1
            , /** a */ 2, 3);
        Foo(1
            , /// b
            2, 3);
        Foo(1, /** c */ 2,
            3);
        Foo(1, /** d */ 2, 3);
    }
}
```

```csharp
class C
{
    void Foo(int a, int b, int c)
    {
        Foo(1, /** a */
            2,
            3);
        Foo(1, /// b
            2,
            3);
        Foo(1, /** c */
            2,
            3);
        Foo(1, /** d */ 2, 3);
    }
}
```

### FMT-BREAK-013 — A multi-line element splits its list

When an element of an argument, parameter, or attribute argument list spans several lines — a nested wrapped list, a lambda with a block body, an initializer — the list MUST put every element on its own line, as if it were wrapped. A line break that a join of this phase removes inside the element does not make it span several lines (FMT-BREAK-063). A lambda's own attribute lists stay on the lambda's line (FMT-BREAK-027), so they do not make it span several lines: `P([A] (int x) => x, 1)` stays on one line, as `P((int x) => x, 1)` does, while a lambda with a block body spans several lines with or without them. This holds for the bracketed parameter list of an indexer as for any other parameter list (FMT-BREAK-011): a parameter that spans several lines keeps FMT-BREAK-058 from joining the list.

Why: An element that spans lines already breaks the list's one-line shape; continuing the list on the element's last line would hide the following elements behind it.

Example:

```csharp
class C
{
    void M()
    {
        Foo(a, Bar(b,
                   c));
        Foo(x => { Bar(); }, b);
    }
}
```

```csharp
class C
{
    void M()
    {
        Foo(a,
            Bar(b,
                c));
        Foo(x =>
            {
                Bar();
            },
            b);
    }
}
```

### FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined

A wrapped bracketed argument list that holds an index, type argument list, type parameter list, and function-pointer parameter list MUST be joined onto one line, unless an element itself spans several lines. Whether an element of any of these lists spans several lines is judged on the element as this phase leaves it, for an angle-bracket list as for a bracketed argument list. A line break inside it that a join of this phase removes does not count (FMT-BREAK-063), such as a wrap inside the element that FMT-BREAK-015 joins (`m[i:⏎1,⏎2]`), the line breaks around an assignment operator that FMT-BREAK-016 joins (FMT-BREAK-047), the line breaks of a member access that FMT-BREAK-020 and the chain layout join (FMT-BREAK-061, `m[1,⏎int⏎.MaxValue]`), also inside an attribute argument of a type parameter (`class C<[A(int⏎.MaxValue)] T,⏎U>` becomes `class C<[A(int.MaxValue)] T, U>`), the line break behind a cast that FMT-BREAK-041 joins (`m[(int)⏎a,⏎2]`), the line breaks between an array type's brackets or inside a function-pointer type that FMT-BREAK-102 joins (`Func<int[⏎],⏎string>` becomes `Func<int[], string>`), and the line breaks in front of the closing parenthesis of an argument list or an attribute argument list that FMT-BREAK-059 joins. A line break the phase keeps inside the element counts, such as a binary operator wrap whose operator FMT-BREAK-017 moves to the start of the next line (`m[a +⏎b,⏎2]`). A line break the phase writes inside the element counts as well, also in an element written on one line: the line break the chain layout writes in front of a later link of a wrapped chain (`m[s⏎.Trim().Length,⏎2]`, SHARED-CHAIN-005), and the line breaks of a conditional expression with a nested conditional in a branch (`m[c ? 1 : d ? 2 : 3,⏎2]`, FMT-BREAK-018), of an object or collection initializer (FMT-BREAK-021), or between the clauses of a query (FMT-BREAK-104) keep their list wrapped. In a part that the layout-only mode keeps, FMT-PIPE-035 (*Joins inside a part*) decides which line breaks count.

Because every element is judged as this phase leaves it, the first pass already gives the list its final layout, and formatting that output again leaves it unchanged (FMT-PIPE-004); a list that only a second pass joined would break that requirement, because formatting the first pass's output would still change it. The join only rewrites the gaps between the delimiters and the elements, so a comment behind the closing delimiter does not block it.

A bracketed argument list holds an index when its parent in the syntax tree is an `ElementAccessExpressionSyntax` (`m[1, 2]`, also behind a null-forgiving operator, `d![1, 2]`), the `ElementBindingExpressionSyntax` of a conditional element access (the `[1, 2]` of `c?[1, 2]`), or an `ImplicitElementAccessSyntax` (`[1, 2] = 3` in an object or dictionary initializer). Which of the three it is MUST NOT change whether the list is joined: `m[1,⏎2]`, `d![1,⏎2]`, and `c?[1,⏎2]` all become one line. The bracketed argument list of a fixed-size buffer's declarator (`fixed int b[3];`, parent `VariableDeclaratorSyntax`) holds a size, not an index, and this requirement does not decide it. For a conditional element access, this requirement owns the gaps from the list's `[` to its `]`; the gap in front of the `?` and the gap between the `?` and the `[` are FMT-BREAK-040's.

Why: These lists are short by nature and read as part of a name or an index; wrapping them breaks up a type or an access expression without making it clearer. The `?` of a conditional element access and the `!` of a null-forgiving operator in front of the brackets change what the access does when the receiver is null, not what its index is, so the index reads the same behind them. RH5307 reports a wrapped index list with the same guard.

Example:

```csharp
class C<T,
        U>
{
    void M()
    {
        var x = m[1,
                  2];
        var l = new List<int,
                         string>();
    }
}
```

```csharp
class C<T, U>
{
    void M()
    {
        var x = m[1, 2];
        var l = new List<int, string>();
    }
}
```

Example — the list of an element access behind a null-forgiving operator and the list of a conditional element access, with an opening bracket on its own and a list behind another conditional element access, are joined alike; a comment between the brackets keeps the list as written (FMT-BREAK-001):

```csharp
#nullable enable

class C
{
    void M(int[,]? c, int[,] d, int[,][,]? e)
    {
        var a = c?[1,
                   2];
        var g = c?[
            1, 2];
        var i = e?[0,
                   1]?[1,
                       2];
        var h = c?[1, // note
                   2];
        var b = d![1,
                   2];
    }
}
```

```csharp
#nullable enable

class C
{
    void M(int[,]? c, int[,] d, int[,][,]? e)
    {
        var a = c?[1, 2];
        var g = c?[1, 2];
        var i = e?[0, 1]?[1, 2];
        var h = c?[1, // note
                   2];
        var b = d![1, 2];
    }
}
```

Example — an element is judged as the phase leaves it: a member access and a cast that the phase joins leave their lists on one line in the first pass; a binary operator wrap the phase keeps, a chain link the chain layout writes onto its own line, and a nested conditional the phase lays out one branch per line make their elements span several lines, so those lists stay wrapped; a lambda's attribute list stays on the lambda's line (FMT-BREAK-027), so the lambda is an element on one line, and that list is joined:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i] => i;

    int M(int[,] m, int a, int b, string s, bool c, bool d)
    {
        var x = m[1,
                  int
                  .MaxValue];
        var z = m[(int)
                  a,
                  2];
        var w = m[a +
                  b,
                  2];
        var u = m[s
                  .Trim().Length,
                  2];
        var t = m[c ? 1 : d ? 2 : 3,
                  2];
        var v = this[[A] (int x) => x,
                     1];
        return x + z + w + u + t + v;
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i] => i;

    int M(int[,] m, int a, int b, string s, bool c, bool d)
    {
        var x = m[1, int.MaxValue];
        var z = m[(int)a, 2];
        var w = m[a
                  + b,
                  2];
        var u = m[s.Trim()
                   .Length,
                  2];
        var t = m[c
                      ? 1
                      : d
                          ? 2
                          : 3,
                  2];
        var v = this[[A] (int x) => x, 1];

        return x + z + w + u + t + v;
    }
}
```

The blank line in front of `return` is FMT-BLANK-001's.

Example — the chain join inside an attribute argument of a type parameter leaves the type parameter list joined in the first pass; a comment in front of the link keeps its line break, which counts (FMT-BREAK-001), and that list stays wrapped:

```csharp
using System;

class A : Attribute
{
    public A(int x)
    {
    }
}

class C<[A(int
    .MaxValue)] T,
    U>
{
    void M<[A(int
        .MaxValue)] V,
        W>()
    {
    }
}

class D<[A(int // c
    .MaxValue)] T,
    U>;
```

```csharp
using System;

class A : Attribute
{
    public A(int x)
    {
    }
}

class C<[A(int.MaxValue)] T, U>
{
    void M<[A(int.MaxValue)] V, W>()
    {
    }
}

class D<[A(int // c
           .MaxValue)] T,
        U>;
```

### FMT-BREAK-015 — Wraps inside a list element are joined

A line inside an element of an argument, parameter, function-pointer parameter, attribute argument, tuple, or type-argument list that starts at a token other than the element's first token MUST be joined onto the previous line. A gap whose layout another requirement owns MUST NOT be joined by this rule: list boundaries, the opening parenthesis of a parameter list other than that of a parenthesized lambda without an explicit return type (behind a lambda's return type, FMT-BREAK-045 joins it), the opening parenthesis of an argument list (FMT-BREAK-039) and of an attribute argument list (FMT-BREAK-107), the gap in front of an element access, a conditional element access, or a null-forgiving operator and the gap inside a conditional element access (FMT-BREAK-040), operator wraps of binary, conditional, member-access, postfix, `is`-pattern, and assignment expressions (FMT-BREAK-016 to FMT-BREAK-020), the gap in front of a string over several lines — a verbatim, a raw, or an interpolated one — and every line break inside such a string, attribute placement, a line that starts inside a nested construct that lays out its own lines, the opening brace of a nested construct other than a property pattern clause on one line, and the gaps FMT-BREAK-041 joins, which it joins inside a list element as anywhere else and of which it is the one owner — behind a lambda's modifier, so in front of the `(` of a lambda without a return type in `N(static⏎(int x) => x)`, in front of a lambda's `=>` in `Bar(x⏎=> x + 1)`, and behind a lambda's `=>` in `Bar(x =>⏎x + 1)`, among others. The same holds for the gaps FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-052, FMT-BREAK-053, FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-066, FMT-BREAK-067, FMT-BREAK-071, FMT-BREAK-076, and FMT-BREAK-102 join, each the one owner of its gaps inside a list element as anywhere else: behind a relational pattern's operator (`N(o is >⏎1)`), behind a prefix operator (`N(-⏎a)`), next to the `.` or `::` of a name (`N(default(System.⏎String))`), in front of a postfix `++` or `--` (`N(i⏎++)`), in front of an array rank specifier (`void M(int⏎[] a)`), between the type of a declaration expression and its designation (`N(out int⏎x)`, `(int⏎c, int d) = t`), between a recursive or list pattern and its designation (`N(o is { }⏎r)`), on either side of a range's `..` (`xs[1⏎..⏎2]`), and in front of a nullable type's `?`, a pointer type's `*`, or a type argument list's `<` (`N((int⏎?)o)`), and inside a function-pointer type or between an array type's brackets (`N((int[⏎])o)`). The gap between a parameter's type and its name is not one of a declaration FMT-BREAK-056 names: it stays a wrap inside the element, which this rule joins. The gaps of a tuple type, such as the one between an element's type and its name (`(int⏎a, int b) t;`), are FMT-BREAK-100's. The operator wrap of a postfix expression is the gap behind its `++`, `--`, or null-forgiving `!`: this rule does not join it. Where a range's `..` stands behind it, FMT-BREAK-071 joins that gap (`xs[i++⏎..j]` becomes `xs[i++..j]`); the gap in front of the operator is FMT-BREAK-053's or FMT-BREAK-040's. This rule joins the opening parenthesis of a parenthesized lambda without an explicit return type only where none of these owners decides its gap, as behind the `:` of a named argument (`N(f:⏎(x) => x)`). The `=` of a parameter's default value is not such an operator wrap: the gap in front of it is a wrap inside the element, and this rule joins it, in a bracketed parameter list as in a parenthesized one (FMT-BREAK-016 defers to it there). The gap behind it is not this rule's: FMT-BREAK-016 places the value, as for every equals-value clause.

A line starts inside a nested construct that lays out its own lines when its first token stands where SHARED-COMMENT-006 takes a comment in front of that token to stand inside the construct: behind the construct's opening delimiter, up to and including its closing delimiter, or in the clauses of a query behind its first `from` clause. The tokens in front of the opening delimiter are not inside the construct, so a line that starts at one of them MUST be joined like any other line inside the element, unless one of the owners above decides its gap:

- **In front of the construct.** The construct's first token behind other code of the element, such as the `new` of an anonymous object or the first token of a switched-on expression behind the `:` of a named argument.
- **Between the first token and the opening delimiter.** The `switch` keyword of a switch expression, also behind the closing brace of another construct (`} switch`) and behind a string over several lines (`""" switch`), and every token of the switched-on expression or of a pattern's type whose gap no owner above decides, such as the `(` in `checked⏎(a) switch { … }`.
- **The opening brace itself.** This requirement joins the brace of a property pattern clause that stands on one line, judged on the lines the author wrote: a line break inside the clause counts also when a join removes it (FMT-BREAK-063), so FMT-BREAK-022 lays out `{ Length:⏎1 }` over several lines and its brace is not joined. Every other opening brace has another owner, which decides its line: the brace of an array initializer is FMT-BREAK-046's, which joins it when the initializer stands on one line and puts it on a line of its own otherwise, judged on the lines the other requirements leave; the brace of a block is FMT-BREAK-002's, of a switch expression FMT-BREAK-008's, of an object, collection, or `with` initializer and of an anonymous object FMT-BREAK-021's, and of a property pattern clause that spans several lines FMT-BREAK-022's.

A line that a comment, a directive, or disabled text keeps apart is not joined (FMT-BREAK-001), and FMT-INDENT keeps its column. The same line breaks outside a list element are not this requirement's.

Why: A wrap such as `out⏎var value` or `message:⏎"x"` splits one element over two lines without structuring anything. A line break in front of `switch`, or between a type and the one-line braces behind it, does the same: only the part between the delimiters has lines of its own, and the rules that report comments draw the same boundary (SHARED-COMMENT-006). A string that ends on the line in front of `switch` does not differ from a closing brace that does. Joining runs before the list layout, so a list that was multi-line only because of such a wrap is laid out as the one-line list it becomes. No analyzer rule reports these wraps; the join is a formatter-only decision.

Example:

```csharp
class C
{
    void M()
    {
        Foo(out
            var value, message:
            "x");
        Bar(x =>
            x + 1);
        Foo(a
            + b, c);
    }
}
```

```csharp
class C
{
    void M()
    {
        Foo(out var value, message: "x");
        Bar(x => x + 1);
        Foo(a
            + b,
            c);
    }
}
```

The arrow of the lambda behind `Bar(` is joined by FMT-BREAK-041, not by this rule; the line breaks behind `out` and behind `message:` are this rule's.

Example — line breaks in front of a construct's opening delimiter are joined — the one in front of the array initializer's brace by FMT-BREAK-046 —, and the braces that another requirement places on a line of their own keep it:

```csharp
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
        Use(o is string
              {
                  Length: 1
              });
    }

    void Use(object value)
    {
    }
}
```

```csharp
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
        Use(o is string
              {
                  Length: 1
              });
    }

    void Use(object value)
    {
    }
}
```

Example — a `switch` behind a string over several lines joins the line on which the string ends; the line break in front of such a string and the lines of its text stay:

```csharp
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

Example — the other side: a line that a comment keeps apart, and the same line breaks outside a list element, stay:

```csharp
class C
{
    bool M(object o)
    {
        Use(o // classify
            switch
            {
                _ => 1
            });

        var value = o is string
            { Length: 1 };

        return value;
    }

    void Use(object value)
    {
    }
}
```

### FMT-BREAK-016 — Assignments keep target, operator, and value together

The operator of an assignment MUST stay on the line of its target, and the value MUST start on the line of the operator. This holds for every assignment operator — `=` and every compound assignment operator, such as `+=`, `-=`, `|=`, `<<=`, and `??=` — and for the `=` of a variable declarator, a property initializer, an enum member's value, a parameter's default value (FMT-PIPE-014), an anonymous-object member declarator (`new { A = 1 }`), a `let` clause of a query (`let y = x`), and a using alias (`using Text = System.Text;`, also with `global` and inside a namespace), whose name is its target and the namespace or type it names its value. A value that spans several lines starts on the operator line and keeps its own layout; a collection expression assigned to a target, and an initializer assigned inside an object initializer, keep their opening delimiter on the operator line. An initializer is assigned inside an object initializer when it is the right operand of an assignment that is an element of an object initializer, whether the assignment's target is a member (`Inner = { … }`) or an index (`[0] = { … }`), and whatever the initializer holds: a collection initializer (`Items = { 1 }`, `Headers = { { "a", "b" } }`), an object initializer that sets members (`Inner = { X = 1 }`) or entries through an index (`Headers = { ["a"] = "b" }`), or nothing (`Items = { }`). An initializer that belongs to an object creation behind the `=` (`Next = new D { X = 3 }`) is not one: the `new` is the value's first token and starts on the operator line, and FMT-BREAK-021 puts the creation's opening brace on a line of its own. This requirement is the one owner of the gap between the assignment operator and the opening brace of an initializer assigned inside an object initializer: it joins the brace onto the operator line, also when the author wrote the brace on a later line, and the blank lines of the gap go with the join (FMT-BREAK-030); FMT-BREAK-021, which lays out the elements and the closing brace of that initializer, leaves the gap to it. Inside a parameter list, this requirement does not decide the gap in front of a parameter's default `=`: FMT-BREAK-015 owns it and joins it as a wrap inside a list element, which gives the layout stated here. The value behind the `=` is placed by this requirement, for a parameter's default as for every equals-value clause, so a multi-line literal default starts on the `=` line (`string s = """`) although FMT-BREAK-015 does not join a multi-line literal. This requirement is the one owner of the gap behind a parameter's default `=`; FMT-BREAK-015 leaves that gap to it, whatever value stands behind the `=`.

A binary operator is not an assignment operator: `a⏎+ b` is laid out by FMT-BREAK-017, while `a⏎+= b` is joined by this requirement.

The join in front of and behind the `=` of an anonymous-object member declarator and of a `let` clause never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse these two joins. Neither does the join behind an assignment operator — `=` and every compound operator — or behind the `=` of a variable declarator, a property initializer, an enum member, or a parameter's default value: the formatter refuses an input that holds a comment, a directive, or disabled text there (FMT-UNSUP-020), and behind the `=` of a using alias as well (FMT-UNSUP-022), so no value behind an operator or an `=` is kept on a line of its own by one. The join in front of an assignment operator, and in front of the `=` of a variable declarator, a property initializer, an enum member, or a using alias, keeps FMT-BREAK-001's refusal: a comment in front of the operator or the `=` keeps it on a line of its own.

Why: Splitting the target from its value makes the reader search for what is assigned to what, whichever operator assigns it and whichever construct the `=` belongs to. RH5111 reports an operator below its target and a value below its operator for an assignment expression, whichever assignment operator it has and wherever it stands, and an `=` below its target and a value below its `=` for a variable declarator, a property initializer, an enum member, and a parameter, also where a comment or a directive in one of the two gaps makes the formatter keep the line break or refuse the input. An anonymous-object member and a `let` clause name a value with `=` in the same way, so they are laid out as one syntax family with the others, as the maintainer decided; no rule reports them, which the formatter may do ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). A using alias names a type with `=` as a declarator names a value, and its `=` on a line of its own read like a new directive, so it is laid out with the family as well, with its name, its `=`, and its target on one line, as the maintainer decided; no rule reports it either. The opening brace of an initializer assigned inside an object initializer is the value's first token behind the operator, like the `[` of a collection expression, so this requirement decides its line, and one owner decides the gap once. Its line does not depend on what the initializer holds or what its target is: an empty `{ }`, which the parser reads as an object initializer, an initializer that sets members, one that sets entries through an index, and one assigned to an index are laid out like a collection initializer, as the maintainer decided, so the same `{` does not move when an element is added or removed, and the two ways of writing the entries of a dictionary (`{ "a", "b" }` and `["a"] = "b"`) share one layout. A brace the author wrote below the `=` is joined like one written on the `=` line, as the maintainer decided, and RH5111 reports it below the `=`.

Example:

```csharp
class C
{
    void M()
    {
        var x =
            Foo();
        x
            = Bar();

        var w =
            """
            a
            """;
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = Foo();
        x = Bar();

        var w = """
                a
                """;
    }
}
```

Example — a compound assignment, an enum member's value, and a parameter's default value are laid out as an assignment with `=` is, while a wrapped binary operator keeps its wrap; the parameter list, wrapped only inside its elements, becomes the one-line list it is once they are joined (FMT-BREAK-015 in front of each `=`, this requirement behind it):

```csharp
enum E
{
    A
        = 1,
    B =
        2
}

class C
{
    void M(int a
               = 1, string s =
                   null)
    {
        a
            += 1;
        s ??=
            "x";
        a = a
            + 1;
    }
}
```

```csharp
enum E
{
    A = 1,
    B = 2
}

class C
{
    void M(int a = 1, string s = null)
    {
        a += 1;
        s ??= "x";
        a = a
            + 1;
    }
}
```

Example — a parameter's default value that is a multi-line raw string literal starts on the `=` line:

```csharp
class C
{
    void M(string s =
               """
               a
               """)
    {
    }
}
```

```csharp
class C
{
    void M(string s = """
                      a
                      """)
    {
    }
}
```

Example — the `=` of an anonymous-object member and of a `let` clause joins the name in front of it and the value behind it; the query's clauses align under `from` (FMT-INDENT-035):

```csharp
using System.Linq;

class C
{
    object M(int[] arr)
    {
        var w = new
                {
                    A
                        = 1,
                    B =
                        2
                };
        var q = from x in arr
                let y
                    = x
                let z =
                    y
                select z;

        return q;
    }
}
```

```csharp
using System.Linq;

class C
{
    object M(int[] arr)
    {
        var w = new
                {
                    A = 1,
                    B = 2
                };
        var q = from x in arr
                let y = x
                let z = y
                select z;

        return q;
    }
}
```

Example — the opening brace of a collection initializer assigned to a member joins the `=`, also across a blank line; FMT-BREAK-021 then puts every element and the closing brace on lines of their own:

```csharp
using System.Collections.Generic;

class C
{
    List<int> Items { get; } = new List<int>();

    void M()
    {
        var c = new C
                {
                    Items =
                    {
                        1,
                        2
                    }
                };
        var d = new C
                {
                    Items =

                        { 1, 2 }
                };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    List<int> Items { get; } = new List<int>();

    void M()
    {
        var c = new C
                {
                    Items = {
                                1,
                                2
                            }
                };
        var d = new C
                {
                    Items = {
                                1,
                                2
                            }
                };
    }
}
```

Example — an empty initializer, an initializer that sets members, one that sets entries through an index, and one assigned to an index join the `=` like a collection initializer, also when the author wrote the brace on a later line; the opening brace of an object creation behind the `=` starts its own line:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    List<int> Items { get; } = new List<int>();

    D Inner { get; } = new D();

    D Next { get; set; }

    Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    void M()
    {
        var a = new C { Items = { }, Inner = { X = 1 }, Next = new D { X = 3 } };
        var b = new C
                {
                    Inner =
                    {
                        X = 1
                    },
                    Map = { [0] = { X = 2 } },
                    Headers = { ["a"] = "b" }
                };
    }
}
```

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    List<int> Items { get; } = new List<int>();

    D Inner { get; } = new D();

    D Next { get; set; }

    Dictionary<int, D> Map { get; } = new Dictionary<int, D>();

    Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

    void M()
    {
        var a = new C
                {
                    Items = {
                            },
                    Inner = {
                                X = 1
                            },
                    Next = new D
                           {
                               X = 3
                           }
                };
        var b = new C
                {
                    Inner = {
                                X = 1
                            },
                    Map = {
                              [0] = {
                                        X = 2
                                    }
                          },
                    Headers = {
                                  ["a"] = "b"
                              }
                };
    }
}
```

Example — the `=` of a using alias, and a target written below it, join the alias name's line, also with `global` and inside a namespace; a comment in front of the `=` keeps it on a line of its own (FMT-BREAK-001), which FMT-INDENT-034 indents as a continuation line:

```csharp
global using Number
    = System.Int32;
using Alias
    = System.String;
using Other =
    System.Text.StringBuilder;
using Kept // c
    = System.Uri;

namespace N
{
    using Inner
        = System.Int64;
}
```

```csharp
global using Number = System.Int32;

using Alias = System.String;
using Kept // c
    = System.Uri;
using Other = System.Text.StringBuilder;

namespace N
{
    using Inner = System.Int64;
}
```

### FMT-BREAK-017 — Binary operators start the continuation line

When a binary expression is wrapped at its operator, the operator MUST start the continuation line instead of ending the previous one. The `is` of a type test (`o is string`, a binary expression) is the one exception: an `is` at the end of a line stays there, and the type behind it joins it (FMT-BREAK-041); an `is` that starts a line keeps its place. The `as` of a conversion and every other binary operator move. The right operand MUST follow its operator on the operator's line: the line break and the blank lines between the two are removed, also when the operator already stands alone on its line. The formatter MUST NOT wrap a binary expression the author wrote on one line, unless one of its lines is longer than the maximum line length and the wrap by width breaks it (FMT-BREAK-089), or the expression stands in a `for` header and cannot stand on one line (FMT-BREAK-099).

A binary pattern is laid out as a chain. The chain of a binary pattern is the pattern together with every binary pattern that is its left or right operand, directly and not through a parenthesized pattern, and so on down; its combinators are the `and` and `or` of those patterns. A chain is wrapped when a line break stands next to one of its combinators — between the combinator and the last token of the pattern in front of it, or between the combinator and the first token of the pattern behind it — or when an operand next to one of its combinators is a property, list, or parenthesized pattern that spans several lines, or a recursive pattern whose positional pattern clause spans several lines (`(2,⏎3)` in `o is (1, 1) and (2,⏎3)`), or one `not` in front of such a pattern (`o is not {⏎A: 1⏎} or null`). In a wrapped chain, every combinator MUST start its own line, and the right pattern of each combinator MUST join it, except where FMT-BREAK-022 starts that pattern's first token on a line of its own, which keeps its own line below the combinator. FMT-BREAK-022 alone decides that exception, by its own conditions: it holds for the opening parenthesis of a parenthesized pattern and for the opening brace of a property pattern without a type, each when it spans several lines, unless a `case` label introduces that pattern (FMT-BREAK-022). In a pattern a `case` label introduces, that brace or parenthesis is a first token like any other and joins the combinator, wherever the author broke the line: `case 1 or⏎(2 or⏎3):` puts `or (` on one line. A chain that is not wrapped keeps its layout, unless one of its lines is longer than the maximum line length and the wrap by width breaks it (FMT-BREAK-092), or the chain stands in a `for` header and cannot stand on one line (FMT-BREAK-099). This holds in an `is` expression, a `case` label, a switch-expression arm, and every other place a pattern stands. A parenthesized pattern starts a chain of its own: `x is 1 or (2 or 3)` holds two chains, and the inner one is wrapped or not by its own combinator.

The join of a right pattern onto its combinator never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one between a combinator and its right pattern (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse this join, and no line behind a combinator is left for FMT-INDENT-034 to place.

Why: An operator at the start of a line shows at a glance how the line continues the expression, and lines up the operands of a long condition. Which of these shapes RH5302 reports is RH5302-001's, RH5302-002's, and RH5302-006's to state, and which layouts of a pattern combinator are reported is RH5309's; where this requirement moves an operator or a combinator that neither rule reports, the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). A pattern chain reads the same way: with each combinator at the start of its line, the combinators line up under the `is` or under the first pattern (FMT-INDENT-019), and every line shows how it continues the pattern, as the maintainer decided. A chain wrapped at one combinator is wrapped at all of them, as the maintainer decided, so that the patterns it tests stand one per line rather than some on a line and some apart; a binary expression keeps the author's choice of where to wrap, because its operands are expressions of any length. The `is` of a type test keeps its type on its line because it reads like the `is` of a pattern, which the maintainer joined with its pattern, and a reader cannot see which of the two the parser made of `o is string`. The join of the right operand onto its operator's line never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-011), so FMT-BREAK-001 never has to refuse this join. A combinator next to a multi-line property, list, positional, or parenthesized pattern starts its own line so that the delimited pattern reads as a block; FMT-BREAK-022 then keeps the pattern's opening delimiter on its own line below the combinator, as it does below the `is` (FMT-BREAK-041), outside a pattern a `case` label introduces. Where FMT-BREAK-022 leaves the brace of a property pattern or the parenthesis of a parenthesized pattern on the line it is written on — in a pattern a `case` label introduces — no requirement keeps it apart from the combinator, so it joins the combinator, as the maintainer's scheme decides for every gap where nothing stands; reading FMT-BREAK-022's condition rather than a copy of it gives one layout for one tree, wherever the author broke the line.

Example:

```csharp
class C
{
    void M()
    {
        var x = a &&
                b;
        var z = a + b
                + c * d;
        var y = a
                +

                b;
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = a
                && b;
        var z = a + b
                + c * d;
        var y = a
                + b;
    }
}
```

Example — every combinator at the end of a line moves to the start of the next one; the pattern behind `is` joins the `is` (FMT-BREAK-041), and the combinators align under the `is` or under the first pattern of a `case` label or an arm (FMT-INDENT-019):

```csharp
class C
{
    int M(int x)
    {
        var k = x is
        1 or
        2 or
        3;

        switch (x)
        {
            case 1 or
            2:
                break;
        }

        return x switch
               {
                   1 or
                   3 => 4,
                   _ => 0,
               };
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        var k = x is 1
                  or 2
                  or 3;

        switch (x)
        {
            case 1
                 or 2:
                break;
        }

        return x switch
               {
                   1
                   or 3 => 4,
                   _ => 0,
               };
    }
}
```

Example — a chain wrapped at one combinator is wrapped at every combinator; a combinator in front of a property pattern that spans several lines starts its own line, and the pattern's opening brace keeps its own line below it (FMT-BREAK-022); the type behind the `is` of a type test joins the `is`:

```csharp
class C
{
    bool M(int x, object o, string s)
    {
        var k = x is 1 or 2 or
        3;
        var a = s is null or
        {
        Length: 2
        };
        var t = o is
        string;

        return k && a && t;
    }
}
```

```csharp
class C
{
    bool M(int x, object o, string s)
    {
        var k = x is 1
                  or 2
                  or 3;
        var a = s is null
                  or
                  {
                      Length: 2
                  };
        var t = o is string;

        return k && a && t;
    }
}
```

Example — in a `case` label, the brace of a multi-line property pattern without a type is the right pattern's first token and joins its combinator, as FMT-BREAK-022 leaves it on the line it is written on there; behind `is`, FMT-BREAK-022 starts it on a line of its own, so it stays below the combinator:

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    bool M(object o)
    {
        switch (o)
        {
            case P and
            {
            A: 1
            }:
                break;

            case 1 or
            {
            A: 2
            }:
                break;
        }

        return o is P and
        {
        A: 3
        };
    }
}
```

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    bool M(object o)
    {
        switch (o)
        {
            case P
                 and {
                     A: 1
                 }:
                break;

            case 1
                 or {
                     A: 2
                 }:
                break;
        }

        return o is P
                 and
                 {
                     A: 3
                 };
    }
}
```

The same input with each brace written behind its combinator (`case P and {`, `case 1 or {`, `o is P and {`) gives the same output.

Example — a positional pattern that spans several lines next to a combinator wraps the chain, as a list pattern does; its opening parenthesis stays on the combinator's line (FMT-BREAK-022):

```csharp
class C
{
    bool M(object o)
    {
        return o is (1, 1) and (2,
            3);
    }
}
```

```csharp
class C
{
    bool M(object o)
    {
        return o is (1, 1)
                 and (
                         2,
                         3
                     );
    }
}
```

Example — the other side: a chain with no line break next to a combinator keeps its layout, and a type-test `is` that starts its line keeps its place:

```csharp
class C
{
    bool M(int x, object o)
    {
        var k = x is 1 or 2 or 3;
        var t = o
                is string;

        return k && t;
    }
}
```

is left unchanged.

### FMT-BREAK-018 — Conditional expressions are on one line or one branch per line

A conditional expression on one line MUST stay on one line, unless the line is longer than the maximum line length and the wrap by width breaks the expression (FMT-BREAK-091). A conditional expression that spans several lines, and every conditional expression that contains a nested conditional in a branch, MUST put `?` and `:` at the start of their own lines, each followed by its branch; nested conditionals are laid out the same way.

A branch holds a nested conditional when the branch, once the parenthesized expressions that wrap it are taken away, is itself a conditional expression: the `false` branch of `a ? 1 : b ? 2 : 3`, the `true` branch of `a ? (b ? 1 : 2) : 3`, and the `false` branch of `a ? 1 : ((b ? 2 : 3))`. A conditional expression anywhere else inside the conditional is not a nested conditional of it, and does not by itself spread it:

- one that is an operand, an argument, or another part of an expression in a branch, such as `a ? (b ? 1 : 2) + 1 : 3` and `a ? N(b ? 1 : 2) : 3`;
- one in the condition, such as `(a ? b : c) ? 1 : 2`;
- one in the body of a lambda expression or an anonymous method in a branch, such as `a ? () => b ? 1 : 2 : null`.

Whether a conditional expression is on one line is judged on the lines the other requirements of this phase leave inside it:

- A line break this phase writes inside a branch counts as one the author wrote: a conditional written on one line whose branch this phase lays out over several lines — an initializer (FMT-BREAK-021), the block of a lambda or an anonymous method (FMT-BREAK-002, FMT-BREAK-006), a collection expression or a pattern FMT-BREAK-022 wraps — spans several lines and gets one branch per line, so `i > 0 ? new D { X = 1 } : null` puts `?` and `:` at the start of their own lines.
- A line break that a join of this phase removes inside a branch does not count: the conditional is judged as the line it becomes (FMT-BREAK-063), so `b ? x⏎=> x : null` stays on one line as `b ? x => x : null`.

Why: A partly wrapped conditional mixes the two shapes and hides a branch at the end of a line. A nested conditional on one line is hard to parse, so it is always spread out. Parentheses around a branch do not change what the reader has to parse: `a ? (b ? 1 : 2) : 3` makes the same two decisions as `a ? 1 : b ? 2 : 3`, so the maintainer decided that it is spread the same way; a conditional inside an operand, an argument, the condition, or a lambda body is a value inside a larger expression, not a further level of the decision, and stays on its line. A branch that the phase lays out over several lines already breaks the one-line shape, as a multi-line element splits its list (FMT-BREAK-013); keeping `?` and `:` on its lines would hide the other branch behind it; the maintainer decided that such a branch counts. Which of these shapes RH5308 reports is RH5308-001's and RH5308-008's to state; where this requirement spreads a conditional the rule does not report, such as one written on one line, the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The join of a branch onto its operator's line never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-008), so FMT-BREAK-001 never has to refuse this join.

Example:

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a ? 1 : 2;
        var y = a ?
                1 :
                2;

        return a ? 1 : b ? 2 : 3;
    }
}
```

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a ? 1 : 2;
        var y = a
                    ? 1
                    : 2;

        return a
                   ? 1
                   : b
                       ? 2
                       : 3;
    }
}
```

Example — a conditional written on one line whose branch this phase lays out over several lines gets one branch per line, while a branch that a join returns to one line leaves the conditional on one line:

```csharp
using System;

class D
{
    public int X { get; set; }
}

class C
{
    void M(int i, bool b)
    {
        var t = i > 0 ? new D { X = 1 } : null;
        Func<int> f = b ? () => { return 1; } : null;
        Func<int, int> g = b ? x
            => x : null;
    }
}
```

```csharp
using System;

class D
{
    public int X { get; set; }
}

class C
{
    void M(int i, bool b)
    {
        var t = i > 0
                    ? new D
                      {
                          X = 1
                      }
                    : null;
        Func<int> f = b
                          ? () =>
                            {
                                return 1;
                            }
                          : null;
        Func<int, int> g = b ? x => x : null;
    }
}
```

Example — a branch that is a conditional in parentheses is a nested conditional, and the conditional in it is laid out the same way; a conditional in an operand or an argument of a branch, in the condition, or in a lambda body is not, and leaves the conditional on one line:

```csharp
using System;

class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b, bool c)
    {
        var x = a ? (b ? 1 : 2) : 3;
        var y = a ? 1 : ((b ? 2 : 3));
        var v = a
            ? (b ? 1 : 2)
            : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        Func<int> f = a ? () => b ? 1 : 2 : null;
    }
}
```

```csharp
using System;

class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b, bool c)
    {
        var x = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var y = a
                    ? 1
                    : ((b
                            ? 2
                            : 3));
        var v = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        Func<int> f = a ? () => b ? 1 : 2 : null;
    }
}
```

The columns of a conditional in parentheses are FMT-INDENT-020's.

### FMT-BREAK-019 — Chains follow the shared chain layout

The formatter MUST lay out member-access chains as the shared chain policy specifies: it starts a wrap only in a chain on a line longer than the maximum line length (SHARED-CHAIN-002, FMT-BREAK-082), joins the first link to the root's line (SHARED-CHAIN-003) unless a comment, directive, or disabled text is in the way (SHARED-CHAIN-004), starts every later call of a wrapped chain on its own line, and the first call when the line the root ends on does not reach it (SHARED-CHAIN-005), and moves a line break out of a link operator (SHARED-CHAIN-006).

No link stands behind the closing `*/` of a comment that spans several lines, on that comment's last line: the formatter refuses such an input (FMT-UNSUP-026).

The line break the formatter moves out of a link operator (SHARED-CHAIN-006) never has a comment, a directive, or disabled text beside it: the formatter refuses an input that holds one between the tokens of a link operator (FMT-UNSUP-015), so FMT-BREAK-001 never has to refuse that join, and every token of a link operator stands on the line of the operator's first token.

Why: The analyzer rules RH5112, RH5201, and RH5048 report against the same policy; a formatter that laid out chains differently would produce code those rules report. The examples are in the shared spec.

### FMT-BREAK-020 — Split member names are rejoined, and split attached parts are no wrap

A member name separated from its dot by a line break MUST be joined back to the dot, and such a split MUST NOT count as a wrap of the chain. The attached parts of a chain (SHARED-CHAIN-001) are joined onto the line of the element in front of them by FMT-BREAK-039 (an argument list) and FMT-BREAK-040 (an element access, a conditional element access, a null-forgiving operator), in a chain as everywhere else, and a line break in front of an attached part MUST NOT count as a wrap of the chain either.

The join of a member name onto its dot never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one between the `.` of a simple member access or a member binding and its name (FMT-UNSUP-016), so FMT-BREAK-001 never has to refuse this join, and no member name of a link starts a line.

Inside an element of a list that FMT-BREAK-012 lays out, the line break this join removes does not make the list multi-line, and neither does the line break in front of a chain's first link that SHARED-CHAIN-003 joins (FMT-BREAK-061). Inside a construct FMT-BREAK-022 decides, it counts (FMT-BREAK-022).

Why: `items.⏎Where` and `Where⏎(x)` split a single step of the chain rather than separating two steps. Treating the trailing dot as a wrap would turn a stray line break into a fully wrapped chain. The join of an attached part is stated once, for chains and every other expression, by the requirements that own its gap.

Example — the argument list behind `Where` in `b` is joined by FMT-BREAK-039:

```csharp
class C
{
    void M()
    {
        var a = items.
            Where(x => x.A);
        var b = items.Where
                    (x => x.A)
                     .Select(x => x.B);
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A);
        var b = items.Where(x => x.A)
                     .Select(x => x.B);
    }
}
```

### FMT-BREAK-021 — Object initializers are always laid out over several lines

The initializer of an object creation (`new Foo { … }`, `new() { … }`), a collection initializer, an anonymous object creation, and the initializer of a `with` expression MUST put the opening brace, every element, and the closing brace on their own lines, also when the author wrote it on one line. An initializer assigned inside an object initializer (FMT-BREAK-016) — a collection initializer (`Items = { … }`), an object initializer that sets members or entries (`Inner = { … }`, `[0] = { … }`, `Headers = { ["a"] = … }`), or an empty one — keeps its opening brace on the `=` line, where FMT-BREAK-016 keeps or joins it, and puts every element and its closing brace on their own lines; this requirement does not decide the gap in front of that brace. Array initializers (`new int[] { 1, 2 }`, `int[] f = { 1, 2 }`) keep the author's layout, apart from the lines of their braces, which FMT-BREAK-046 decides, an initializer with an element that spans several lines, which gets one element per line (FMT-BREAK-108), a comma that starts a line, which FMT-BREAK-038 moves, an initializer with a line longer than the maximum line length, which FMT-BREAK-095 breaks into one element per line, and an initializer in a `for` header, which FMT-BREAK-099 lays out. The commas of every initializer this requirement names are FMT-BREAK-038's.

Why: An initializer sets several independent values; one per line makes each visible and gives each its own diff line. A `with` initializer sets values the same way. Array initializers are often long lists of literal data, for which one element per line would explode the file, so outside a `for` header they get it only where a line is too long or an element spans several lines (FMT-BREAK-108). Moving a comma that starts a line keeps the number of lines: only the side of the comma the line break stands on changes, so the array keeps its author's line count (FMT-BREAK-038). RH5301 reports the object initializer of an object creation, and RH5303 its collection initializer, also when it is written on one line. RH5304 reports a collection initializer assigned inside an object initializer when its target, its `=`, and its opening brace are not on one line, or when it is wrapped without being laid out as a block, and RH5301 an object initializer assigned inside an object initializer when it is wrapped without being laid out as a block, so neither reports one written on one line (`L = { 1, 2 }`, `Inner = { X = 1 }`); and no rule reports an anonymous object creation, or the initializer of a `with` expression. The formatter lays out each of them over several lines nonetheless: it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
class C
{
    void M()
    {
        var a = new List<int> { 1, 2 };
        var b = new Foo { A = 1 };
        var d = new { A = 1 };
        var c = new int[] { 1, 2, 3 };
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = new List<int>
                {
                    1,
                    2
                };
        var b = new Foo
                {
                    A = 1
                };
        var d = new
                {
                    A = 1
                };
        var c = new int[] { 1, 2, 3 };
    }
}
```

A `with` initializer, also in an expression-bodied property:

```csharp
class C
{
    R P => _r with { A = 1, B = 2 };

    void M()
    {
        var q = p with { X = 1, Y = 2 };
    }
}
```

```csharp
class C
{
    R P => _r with
              {
                  A = 1,
                  B = 2
              };

    void M()
    {
        var q = p with
                  {
                      X = 1,
                      Y = 2
                  };
    }
}
```

Example — an initializer assigned inside an object initializer and written on one line keeps its opening brace on the `=` line and puts its elements and its closing brace on their own lines, though no rule reports it:

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    public List<int> L { get; } = new List<int>();

    public D Inner { get; } = new D();

    void M()
    {
        var o = new C
                {
                    L = { 1, 2 },
                    Inner = { X = 1 }
                };
    }
}
```

```csharp
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    public List<int> L { get; } = new List<int>();

    public D Inner { get; } = new D();

    void M()
    {
        var o = new C
                {
                    L = {
                            1,
                            2
                        },
                    Inner = {
                                X = 1
                            }
                };
    }
}
```

### FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line

A collection expression, a list pattern, a property pattern clause, a parenthesized pattern, the positional pattern clause of a recursive pattern (`(1, 2)` in `o is (1, 2)` and in `o is P(1, 2)`), and a complex element initializer (`{ 1, 2 }` inside a dictionary initializer) written on one line MUST stay on one line, unless the line is longer than the maximum line length and the wrap by width breaks the construct (FMT-BREAK-093) or one inside it. When one of them spans several lines, every element MUST start its own line, the first element MUST start the line after the opening delimiter, and the closing delimiter MUST start its own line. The opening brace of a wrapped property pattern and the opening parenthesis of a wrapped parenthesized pattern MUST start their own line, except in a pattern a `case` label introduces, where this requirement leaves the brace or the parenthesis on the line it is written on, and except where the brace or the parenthesis is the first token of a slice pattern's pattern, which FMT-BREAK-072 joins onto the slice's `..`. The brace or the parenthesis is the first token of the slice's pattern when it opens that pattern itself or, reached from it through the left operands of `and` and `or` patterns only, the pattern that starts it (`.. {⏎Length: 2⏎} or null`); it is not when a `not` pattern, the right operand of an `and` or an `or` pattern, a parenthesized pattern, or a subpattern stands between it and the slice's `..`, so that brace or parenthesis starts its own line (`.. not⏎{`, `.. null or⏎{`). A `case` label introduces its own pattern, and every pattern reached from it through the operands of `and`, `or`, and `not` patterns, and only those: a pattern inside a parenthesized pattern, inside a subpattern of a property, list, or positional pattern, or in the label's `when` clause is not introduced by the label. For a node-level root, whether a `case` label introduces the root is the case-label pattern fact the entry point captures from the document (FMT-PIPE-024). A brace or a parenthesis this exception leaves in place is the pattern's first token like any other: behind a combinator or a `not` whose gap holds a line break, FMT-BREAK-017 and FMT-BREAK-041 join it onto that token's line. The opening parenthesis of a wrapped positional pattern clause stays on the line of the token in front of it — FMT-BREAK-041 joins it behind `is` and `not`, FMT-BREAK-043 behind the pattern's type —, as the opening bracket of a list pattern does. A comma that starts a line in one of them is FMT-BREAK-038's.

A `with(…)` element of a collection expression (`[with(comparer), "a"]`) is an element like any other: in a wrapped collection expression it starts its own line, the first line after the `[`.

Whether one of them spans several lines is judged on the line breaks inside it, whoever writes them and whether or not this phase later removes them:

- A line break the author wrote inside it counts, also when another requirement of this phase removes it (FMT-BREAK-063): the construct gets one element per line, and the join is made inside its element. This holds whichever requirement of this phase removes the line break, such as the join of a gap in front of a lambda's `=>` or behind `not`, `is`, a cast, `new`, or a modifier (FMT-BREAK-041), of an assignment operator (FMT-BREAK-016), of a wrap inside an argument (FMT-BREAK-015), of a split member access (FMT-BREAK-020), in front of an argument list (FMT-BREAK-039), an attribute argument list (FMT-BREAK-107), or an element access (FMT-BREAK-040), in front of the closing parenthesis of an argument list (FMT-BREAK-059), of a prefix or postfix operator (FMT-BREAK-050, FMT-BREAK-053), of a relational pattern's value (FMT-BREAK-049), next to a range's `..` (FMT-BREAK-071), behind a spread's or a slice's `..` (FMT-BREAK-072), and of a declaration's type and the name it declares (FMT-BREAK-056): `[x⏎=> x]` becomes `[⏎x => x⏎]`, `[x⏎+= 1, y]` becomes `[⏎x += 1,⏎y⏎]`, `o is [not⏎null]` becomes `o is [⏎not null⏎]`, and `[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` become `[⏎Ov(out int z),⏎2⏎]` and `q is [⏎var y,⏎2⏎]`, while `[x => x]` written on one line stays on one line.
- A line break this phase writes inside an element counts as one the author wrote: an element that this phase lays out over several lines — an initializer (FMT-BREAK-021), the block of a lambda or an anonymous method (FMT-BREAK-002, FMT-BREAK-006), a conditional expression with a nested conditional in a branch (FMT-BREAK-018), also one in parentheses — makes the construct span several lines, so `[new D { X = 1 }]`, `[() => { return 1; }]`, `[a ? (b ? 1 : 2) : 3, 4]`, and the complex element initializer `{ "a", new D { X = 1 } }` get one element per line, also when they are written on one line.

Why: These constructs are expressions inside an expression; on one line they read as a value. Once wrapped, the same one-element-per-line rule as for initializers applies. The `case` exception keeps the pattern from being mistaken for the section body; the maintainer decided that the opening parenthesis of a parenthesized pattern follows the same exception as the brace, so `case` and the `(` of its pattern stay on one line as `case` and `{` do. The maintainer decided that the pattern of a slice pattern joins its `..` with its brace or its parenthesis as well: the `..` and its pattern are one element of the list pattern, and a `..` alone on its line is the shape FMT-BREAK-072 removes; behind `is` and `not` the brace and the parenthesis keep their own line. A brace or a parenthesis that opens the left operand of an `and` or `or` pattern is the slice's first token all the same, so it joins the `..` as well; behind `not` it is not the first token, and it keeps its own line as behind any `not` (FMT-BREAK-041). One condition, the first token of the slice's pattern, decides the slice exception for this requirement and for FMT-BREAK-072's join alike, so the line-break phase never starts the brace on its own line and then joins it back. The `case` exception follows the label's pattern through its combinators and `not`, which stand on the label's lines, and stops at a parenthesized pattern and at a subpattern, whose own delimiters already set the pattern apart from the section body; one condition, stated here, decides it for this requirement and for the joins of FMT-BREAK-017 and FMT-BREAK-041 alike, so a pattern is never laid out by two readings. A positional pattern is a list of subpatterns like a list pattern, so once wrapped it gets the same layout; its opening parenthesis belongs to the type or the `is` in front of it, as the bracket of a list pattern belongs to its `is`. The `with(…)` element passes arguments to the collection's construction rather than adding an item, but it is written in the element list and separated by a comma like an item, so it is laid out like one. The maintainer decided that a line break inside one of these constructs counts whether the author wrote it or this phase writes it, and whichever requirement of this phase removes it: an author who wrapped the construct gets the one-element-per-line layout; an element laid out over several lines breaks the one-line shape, as it splits a list (FMT-BREAK-013); and the next pass, which finds the construct over several lines, gives the same layout (FMT-PIPE-004). RH5305 reports a collection expression and RH5306 a list pattern that spans several lines and whose brackets or elements are not laid out this way, and RH5303 a complex element initializer that is not aligned. No rule reports a collection expression or a list pattern written on one line whose element this phase lays out over several lines, a property pattern clause, a positional pattern clause, or a parenthesized pattern; the formatter lays each of them out nonetheless: it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
class C
{
    bool M(object o)
    {
        int[] e = [1, 2, 3];
        int[] f = [1,
                   2];

        return o is Point { X: 1,
                            Y: 2 } or null;
    }
}
```

```csharp
class C
{
    bool M(object o)
    {
        int[] e = [1, 2, 3];
        int[] f = [
                      1,
                      2
                  ];

        return o is Point
                 {
                     X: 1,
                     Y: 2
                 }
                 or null;
    }
}
```

Example — a `case` label introduces its pattern and the patterns behind its `and` and `not`, so the brace there stays on the line it is written on; the pattern behind the `is` of a `when` clause and a subpattern are not introduced by the label, so their brace starts its own line:

```csharp
class P
{
    public int A { get; set; }

    public P B { get; set; }
}

class C
{
    void M(object o)
    {
        switch (o)
        {
            case P and {
            A: 1
            }:
                break;

            case not {
            A: 2
            }:
                break;

            case P p when p.B is not {
            A: 3
            }:
                break;

            case P { B: not {
            A: 4
            } }:
                break;
        }
    }
}
```

```csharp
class P
{
    public int A { get; set; }

    public P B { get; set; }
}

class C
{
    void M(object o)
    {
        switch (o)
        {
            case P
                 and {
                     A: 1
                 }:
                break;

            case not {
                     A: 2
                 }:
                break;

            case P p when p.B is not
                              {
                                  A: 3
                              }:
                break;

            case P {
                     B: not
                     {
                         A: 4
                     }
                 }:
                break;
        }
    }
}
```

Example — the opening parenthesis of a parenthesized pattern a `case` label introduces, directly or behind a combinator or a `not`, stays on the line it is written on, and behind a combinator or a `not` it joins that token's line; the pattern inside it is laid out as in any other wrapped parenthesized pattern. The parenthesized pattern behind the `is` of a `when` clause and the one in a subpattern are not introduced by the label, so their opening parenthesis starts its own line:

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    void M(object o, int i)
    {
        switch (i)
        {
            case (1 or
                  2):
                break;

            case 5 or (6 or
                       7):
                break;

            case
                (8 or
                 9):
                break;

            case > 9 when i is (10 or
                                11):
                break;

            case not
                (3 or
                 4):
                break;
        }

        switch (o)
        {
            case P { A: (12 or
                         13) }:
                break;
        }
    }
}
```

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    void M(object o, int i)
    {
        switch (i)
        {
            case (
                     1
                     or 2
                 ):
                break;

            case 5
                 or (
                        6
                        or 7
                 ):
                break;

            case
                (
                    8
                    or 9
                ):
                break;

            case > 9 when i is
                            (
                                10
                                or 11
                            ):
                break;

            case not (
                         3
                         or 4
                 ):
                break;
        }

        switch (o)
        {
            case P {
                     A:
                     (
                         12
                         or 13
                     )
                 }:
                break;
        }
    }
}
```

The columns are FMT-INDENT-026's: the pattern inside the parentheses stands four columns right of the opening parenthesis, and the closing parenthesis under the first token of the label's pattern.

Example — a wrapped positional pattern, with and without a type, gets one subpattern per line and keeps its opening parenthesis on the line of its type or its `is`; one written on one line stays on one line:

```csharp
class P
{
    public void Deconstruct(out int a, out int b)
    {
        a = 0;
        b = 0;
    }
}

class C
{
    bool M(object o, (int, int) t)
    {
        var a = o is P(1,
            2);
        var b = t is (
            1,
            2
            );
        var c = t is (1, 2);

        return a && b && c;
    }
}
```

```csharp
class P
{
    public void Deconstruct(out int a, out int b)
    {
        a = 0;
        b = 0;
    }
}

class C
{
    bool M(object o, (int, int) t)
    {
        var a = o is P(
                          1,
                          2
                      );
        var b = t is (
                         1,
                         2
                     );
        var c = t is (1, 2);

        return a && b && c;
    }
}
```

Example — a wrapped collection expression that starts with a `with(…)` element:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<string> s = [with(StringComparer.Ordinal),
                             "a", "b"];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<string> s = [
                                with(StringComparer.Ordinal),
                                "a",
                                "b"
                            ];
    }
}
```

Example — a collection expression and a list pattern written over several lines only at a gap this phase joins keep one element per line, and the join is made inside the element:

```csharp
using System;

class C
{
    void M(object[] o, int x, int y, C e)
    {
        Func<int, int>[] a = [x
            => x];
        Func<int, int>[] b = [x => x];
        var c = o is [not
            null];
        int[] d = [x
            += 1, y];
        int[] f = [Ov(out
            var z), y];
        int[] g = [e.
            B, y];
    }

    int B => 0;

    int Ov(out int v)
    {
        v = 0;

        return v;
    }
}
```

```csharp
using System;

class C
{
    void M(object[] o, int x, int y, C e)
    {
        Func<int, int>[] a = [
                                 x => x
                             ];
        Func<int, int>[] b = [x => x];
        var c = o is [
                         not null
                     ];
        int[] d = [
                      x += 1,
                      y
                  ];
        int[] f = [
                      Ov(out var z),
                      y
                  ];
        int[] g = [
                      e.B,
                      y
                  ];
    }

    int B => 0;

    int Ov(out int v)
    {
        v = 0;

        return v;
    }
}
```

Example — a collection expression and a complex element initializer written on one line get one element per line when this phase lays out one of their elements over several lines:

```csharp
using System;
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    void M()
    {
        D[] d = [new D { X = 1 }];
        Func<int>[] f = [() => { return 1; }];
        var g = new Dictionary<string, D> { { "a", new D { X = 1 } } };
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class D
{
    public int X { get; set; }
}

class C
{
    void M()
    {
        D[] d = [
                    new D
                    {
                        X = 1
                    }
                ];
        Func<int>[] f = [
                            () =>
                            {
                                return 1;
                            }
                        ];
        var g = new Dictionary<string, D>
                {
                    {
                        "a",
                        new D
                        {
                            X = 1
                        }
                    }
                };
    }
}
```

### FMT-BREAK-038 — A comma that starts a line in an initializer, a collection expression, a pattern, a switch expression, a base list, or an enum ends the element's line

This requirement covers the commas of an object, collection, anonymous-object, or `with` initializer and of a collection initializer assigned to a member (FMT-BREAK-021), of an array initializer (`new int[] { … }`, `new[] { … }`, `int[] a = { … }`, `stackalloc int[] { … }`), of a collection expression, a list pattern, a property pattern clause, a positional pattern clause, and a complex element initializer (FMT-BREAK-022), of the arms of a switch expression (FMT-BREAK-060), of the base list of a type, and of the members of an enum (FMT-BREAK-065) — the commas between two elements and a trailing comma behind the last element, which in an enum stays only where FMT-STRUCT-019 keeps it; an arm of a switch expression and an enum member are elements here. A comma **starts a line** when it stands on a later line of the text than the line on which the token in front of it ends: every line break in the text between the two counts, as FMT-UNSUP-009 counts them. `X = 3⏎, Y = 4` starts a line; `X = 3, Y = 4` and `X = 3,⏎Y = 4` do not. No comment, directive, or disabled text stands in that gap: the formatter refuses an input that holds one there (FMT-UNSUP-009), so no line break inside the text of a comment is ever counted, and the count is the one SHARED-BLANK-008 gives as well.

A comma that starts a line MUST move to the end of the line of the token in front of it, and the line break that stood in front of it then stands behind it: the element behind the comma starts its own line, also in an array initializer, whose other line breaks stay as written (FMT-BREAK-021) unless one of its elements spans several lines (FMT-BREAK-108). A comma alone on its line leaves no line behind. A comment behind such a comma, on the comma's line, MUST move with the comma and stay behind it, as in an argument list (FMT-BREAK-012): a block comment followed by an element puts the line break behind the comment, and a `//` comment keeps ending the line. As in an argument list, this covers a documentation comment that documents nothing (FMT-DOC-003), as one behind a comma does in every construct of this requirement but an enum: `X = 3⏎, /** c */ Y = 4` becomes `X = 3, /** c */⏎Y = 4`. Behind the comma of an enum, a documentation comment that documents the member behind it does not stay behind the comma: FMT-DOC-001 gives it a line of its own, as for the same code written comma-last (FMT-BREAK-065), and `A⏎, /** x */ B` becomes `A,⏎⏎/** x */ B`. A comma that does not start a line is not changed by this requirement.

Why: A comma at the end of a line shows that the list continues, as it does in a parameter, argument, or attribute argument list (FMT-BREAK-011, FMT-BREAK-012), and an element behind it then starts its line like every other element of the construct. A comma left alone between two element lines belongs to neither. In an array initializer the move keeps the number of lines and only changes which side of the comma the line break stands on, so the array keeps its author's line count (FMT-BREAK-021). A comment behind a comma goes where the comma goes, as in every other list; the documentation of an enum member belongs to the member and not to the comma. A comma that a comment or a directive kept off the element's line could not move without crossing it (FMT-BREAK-001); the formatter refuses that shape (FMT-UNSUP-009) rather than giving such a comma a line and a column of its own. Comma-first code is a style people write and no rule reports it in most of these constructs, so it gets a decided layout; only a comma that a comment or a directive holds is refused.

Example — a comma that starts a line ends the line of the element in front of it, a comment behind it goes with it, and a comma alone on its line leaves no line behind:

```csharp
class C
{
    void M(object o, P p)
    {
        var a = new D(1, 2) { X = 3
            , };
        var b = new D { X = 3
            , /* c */ Y = 4
            , // d
            Z = 5 };
        int[] d = [1
            , 2];
        var h = new { A = 1
            , B = 2 };
        var q = p with { X = 1
            , Y = 2 };
        var r = o is P { X: 1
            , Y: 2 };
    }
}
```

```csharp
class C
{
    void M(object o, P p)
    {
        var a = new D(1, 2)
                {
                    X = 3,
                };
        var b = new D
                {
                    X = 3, /* c */
                    Y = 4, // d
                    Z = 5
                };
        int[] d = [
                      1,
                      2
                  ];
        var h = new
                {
                    A = 1,
                    B = 2
                };
        var q = p with
                  {
                      X = 1,
                      Y = 2
                  };
        var r = o is P
                  {
                      X: 1,
                      Y: 2
                  };
    }
}
```

Example — in an array initializer the comma moves and the element behind it starts the next line; the array's other line breaks between the elements stay as written, and its braces take lines of their own because it spans several lines (FMT-BREAK-046):

```csharp
class C
{
    void M()
    {
        var e = new int[]
        {
            1
            , 2
        };
        var f = new int[]
        {
            1, 2
            , 3, 4
        };
        int[] y = { 1
            , 2 };
    }
}
```

```csharp
class C
{
    void M()
    {
        var e = new int[]
                {
                    1,
                    2
                };
        var f = new int[]
                {
                    1, 2,
                    3, 4
                };
        int[] y = {
                      1,
                      2
                  };
    }
}
```

Example — in a positional pattern and in a base list, a comma that starts a line moves behind the element in front of it; the positional pattern is then wrapped and gets one subpattern per line (FMT-BREAK-022):

```csharp
interface I1;

interface I2;

class C : I1
    , I2
{
    bool M((int, int) t)
    {
        return t is (1
            , 2);
    }
}
```

```csharp
interface I1;

interface I2;

class C : I1,
          I2
{
    bool M((int, int) t)
    {
        return t is (
                        1,
                        2
                    );
    }
}
```

Example — between the members of an enum, a comma that starts a line moves behind the member in front of it, a comment behind it goes with it, and the member behind it starts its own line (FMT-BREAK-065):

```csharp
enum E
{
    A
    , B
    , // c
    C
}
```

```csharp
enum E
{
    A,
    B, // c
    C
}
```

Example — between the arms of a switch expression, a comma that starts a line moves behind the arm in front of it, a comment behind it goes with it, and the arm behind it starts its own line (FMT-BREAK-060):

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
        {
            1 => 2
            , 2 => 3
            , /* c */ _ => 4
        };

        return s;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2,
                    2 => 3, /* c */
                    _ => 4
                };

        return s;
    }
}
```

Example — a documentation comment behind a comma stays behind it:

```csharp
class D
{
    public int X;
    public int Y;
    public int Z;
}

class C
{
    object M()
    {
        return new D
               {
                   X = 3
                   , /** c */ Y = 4, /** d */ Z = 5
               };
    }
}
```

```csharp
class D
{
    public int X;
    public int Y;
    public int Z;
}

class C
{
    object M()
    {
        return new D
               {
                   X = 3, /** c */
                   Y = 4, /** d */
                   Z = 5
               };
    }
}
```

The other side — in an enum, the comments document the members behind the commas:

```csharp
enum E
{
    A
    , /** x */ B
    , /// y
    D
}
```

```csharp
enum E
{
    A,

    /** x */ B,

    /// y
    D
}
```

### FMT-BREAK-042 — A first base type wrapped behind the colon joins the colon's line

The formatter MUST remove the line breaks, and the blank lines with them, between the `:` of a base list and the first token of its first base type, so that the first base type stands on the colon's line — in the base list of a class, struct, record, interface, and enum alike, and for a base type with an argument list (`record R(int X) :⏎Q(X)`). A comment, a directive, or disabled text in that gap blocks the join (FMT-BREAK-001): the first base type then keeps its own line, a continuation line (FMT-INDENT-034), and the later base types align under it (FMT-INDENT-016). The line breaks in front of the later base types are not changed by this requirement; a comma that starts a line is FMT-BREAK-038's.

Why: A base list wrapped directly behind its colon leaves the colon at the end of a line with nothing behind it, and the base types below it read as a new line of the declaration. The first constraint of a `where` clause wrapped below its colon is joined onto the colon's line in the same way (FMT-BREAK-037), and the later base types then align under the first (FMT-INDENT-016). A comment behind the colon cannot be crossed (FMT-BREAK-001); it is rare, since RH5043 reports a comment inside a base list, so the base types it keeps below the colon keep the continuation indent rather than a column of their own.

Example:

```csharp
interface I1;

interface I2;

class C :
    I1, I2
{
    int _x;
}

class D :
    I1,
    I2
{
    int _x;
}

enum E :
    int
{
    A
}

record R(int X) :
    Q(X);

record Q(int X);
```

```csharp
interface I1;

interface I2;

class C : I1, I2
{
    int _x;
}

class D : I1,
          I2
{
    int _x;
}

enum E : int
{
    A
}

record R(int X) : Q(X);

record Q(int X);
```

and a comment behind the colon keeps the first base type on its own line, at the continuation indent:

```csharp
interface I1;

class C : // c
    I1
{
    int _x;
}
```

```csharp
interface I1;

class C : // c
    I1
{
    int _x;
}
```

### FMT-BREAK-043 — The positional pattern clause starts on the line of its type

The formatter MUST remove the line breaks, and the blank lines with them, between the last token of the type of a recursive pattern and the `(` of its positional pattern clause, so that the clause starts on the type's line (`o is P⏎(1, 2)` becomes `o is P(1, 2)`). A comment, a directive, or disabled text in that gap blocks the join (FMT-BREAK-001); the `(` then keeps its own line, which FMT-INDENT-034 places as a continuation line. A positional pattern clause without a type follows the `is`, `not`, or combinator in front of it (FMT-BREAK-041, FMT-BREAK-017).

Why: The positional pattern clause belongs to its type as an argument list belongs to the name it calls, which FMT-BREAK-039 joins onto the line of the code in front of it; a line break there carries no meaning.

Example:

```csharp
class P
{
    public void Deconstruct(out int a, out int b)
    {
        a = 0;
        b = 0;
    }
}

class C
{
    bool M(object o)
    {
        return o is P
            (1, 2);
    }
}
```

```csharp
class P
{
    public void Deconstruct(out int a, out int b)
    {
        a = 0;
        b = 0;
    }
}

class C
{
    bool M(object o)
    {
        return o is P(1, 2);
    }
}
```

### FMT-BREAK-045 — A lambda's explicit return type joins its parameter list

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a parenthesized lambda's explicit return type (`ParenthesizedLambdaExpressionSyntax.ReturnType`) and the `(` of its parameter list, so that the `(` stands on the line of the return type's last token. This holds wherever the lambda stands — as the value of a declaration, an assignment, or a return statement, as a conditional branch, as an expression body, and as a list element — and in a node-level root as in a whole document. This requirement is the one owner of that gap; FMT-BREAK-015 leaves it to it inside a list element. A comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one. The join writes the minimal separator (FMT-BREAK-031); the space between the return type and the `(` is FMT-SPACE-026's.

The gap is the one between the return type and the parameter list, and only that one. The gap between a lambda's modifier and its return type is FMT-BREAK-041's, which joins it as the gap behind every modifier; the gap in front of the lambda's first token belongs to the code around the lambda (FMT-BREAK-011). A parenthesized lambda without a return type has no such gap: behind a modifier its `(` is joined by FMT-BREAK-041, and as its first token it is placed as FMT-BREAK-011 states.

Why: The return type belongs to the lambda as a method's return type belongs to its declaration. A line break between it and the parameter list structures nothing; it leaves `(int x) => x` on a line of its own, which reads like a new expression and needs a continuation column of its own (FMT-INDENT-034). The same gap is joined behind a modifier (FMT-BREAK-041), and inside a list element it is a wrap that structures nothing, as the wraps FMT-BREAK-015 joins are; one owner for the gap wherever the lambda stands keeps a single guard and a single writer for it. A blank line there separates nothing, so it goes with the join, as for every join of this phase (FMT-BREAK-030).

Example — as a declaration's value, behind a modifier and across a blank line, in a conditional branch, as an expression body, and with a block body, whose braces then align under the joined `(` (FMT-INDENT-028):

```csharp
using System;

class C
{
    void M(bool b)
    {
        Func<int, int> i = int
            (int x) => x;
        Func<int, int> h = static int

            (int x) => x;
        Func<int, int> g = b
            ? int
                (int x) => x
            : static int (int x) => x;
        Func<int, int> m = int
            (int x) =>
            {
                return x;
            };
    }

    Func<int, int> P() => int
        (int x) => x;
}
```

```csharp
using System;

class C
{
    void M(bool b)
    {
        Func<int, int> i = int (int x) => x;
        Func<int, int> h = static int (int x) => x;
        Func<int, int> g = b
                               ? int (int x) => x
                               : static int (int x) => x;
        Func<int, int> m = int (int x) =>
                               {
                                   return x;
                               };
    }

    Func<int, int> P()
    {
        return int (int x) => x;
    }
}
```

Example — a lambda without a return type has no such gap, and its parameter list is left where it is:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> j = (int x) => x;
    }
}
```

is left unchanged.

### FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own

The array initializers are the initializer of an array creation (`new int[] { … }`, `new int[2] { … }`, `new int[,] { … }`), of an implicit array creation (`new[] { … }`), of a `stackalloc` array creation (`stackalloc int[] { … }`), and of an implicit `stackalloc` array creation (`stackalloc[] { … }`), the array initializer of a declaration (`int[] a = { … }`, the value of an equals-value clause), and a row of a multi-dimensional array (an array initializer whose parent is an array initializer). Each of them is judged on its own, also when it stands inside another one, and on the lines the other requirements of this phase leave inside it, not on the lines the author wrote; a line break a join of this phase removes inside it does not count (FMT-BREAK-063):

- **On one line** — once the other requirements of this phase have placed and removed their line breaks inside it, no line break stands in the text from the end of its opening brace to the start of its closing brace, in the trivia between its tokens or inside one of its tokens: the formatter MUST NOT break a line inside it. `{ 3, 4 }` inside a multi-line initializer is on one line, and so is `new[] { (int)⏎x }`, whose cast FMT-BREAK-041 joins onto `x`'s line; `{ 1,⏎2 }` is not, and neither is `{ "x", // c⏎"y" }`, whose `//` comment ends its line, nor `{ @"a⏎b" }`, whose verbatim string holds a line break, nor `new[] { new X { A = 1 } }`, whose object initializer FMT-BREAK-021 lays out over several lines. Each line terminator C# recognizes is a line break, also inside a token: `\r\n`, `\n`, a lone `\r`, U+0085, U+2028, and U+2029; an escape sequence such as `\u2028` in a string is none. When the line is longer than the maximum line length, the wrap by width may break it (FMT-BREAK-095).

  A line break in front of the opening brace does not stand inside the initializer and decides nothing about this. When the initializer stands inside an element of a list FMT-BREAK-015 names, and its opening brace does not start a line inside a nested construct that lays out its own lines, as FMT-BREAK-015 defines it, the formatter MUST join that line break, so `Use(new[]⏎{ 1 })` becomes `Use(new[] { 1 })`; the blank lines of the gap go with the join, and a comment, a directive, or disabled text in the gap keeps it (FMT-BREAK-001). The list and every other construct around the initializer is judged on the lines this join leaves (FMT-BREAK-063). Everywhere else — outside a list element, and between the delimiters of a nested construct inside one, such as an enclosing array initializer — the line break in front of the brace stays as written.
- **Spanning several lines** — the formatter MUST put the opening brace on a line of its own: the brace starts its line, and the first element starts the line behind it. When the initializer is the value of a declaration's `=` (`int[,] b = { … }`), the opening brace instead stays on the line of the `=`, where FMT-BREAK-016 keeps or joins it, and still ends its line; with `new[]`, `new T[…]`, `stackalloc T[]`, or `stackalloc[]`, and for a row, the brace starts its own line, where FMT-INDENT-022 and FMT-INDENT-023 give it its column. The formatter MUST put the closing brace on a line of its own as well: the brace starts its line. When the initializer is an element of another one, as a row or as the initializer of an array creation, that element spans several lines, and FMT-BREAK-108 gives the elements around it their lines. A token behind the closing brace that is not an element of the enclosing initializer — the `,` or `}` of that initializer, the `;` of a declaration, a `)`, the `.` of a member access — stays on the brace's line.

Every other line break between the elements stays as written (FMT-BREAK-021), apart from an initializer with an element that spans several lines, which gets one element per line (FMT-BREAK-108), from a comma that starts a line (FMT-BREAK-038), from an initializer the wrap by width breaks (FMT-BREAK-095), from an initializer in a `for` header, which gets one element per line when it cannot stand on one line (FMT-BREAK-099), and from an initializer in a tuple that stands in no `for` header, which then keeps, of these line breaks, only those in a gap that holds a comment, a directive, or disabled text (FMT-BREAK-100): the rule decides only the lines of the braces, so `{ 1,⏎2 }` keeps `1,` and `2` on lines of their own, and `{⏎1, 2⏎}` keeps `1, 2` on one line. In the last two exceptions, an initializer or a tuple stands in a `for` header, and an initializer in a tuple, only when no braces of a block, of an initializer FMT-BREAK-021 always lays out over several lines, or of a switch expression stand between the two: the code between such braces is laid out as anywhere else (*Code between braces* in FMT-BREAK-099 and FMT-BREAK-100), so the array in `(1, () => { return new[] { 1,⏎2 }; })` keeps `1,` and `2` on lines of their own.

A comment keeps its line. A comment in front of an opening brace that starts its line — the comment leads the line, or it stands behind the token in front of the brace — stays where it is, and the brace moves onto the line below it: `/* c */ { 3,⏎4 }` as a row becomes `/* c */`, then `{` on the next line. A comment behind the opening brace stays on the brace's line, and the first element starts the line below it; a comment behind the last element stays on that element's line, and the closing brace starts the line below it.

Why: The maintainer decided that every array initializer is either on one line or laid out with its braces on lines of their own, judged for each initializer, so that a multi-line array reads like a block of rows: a brace that shares its line with an element or another brace (`{ {`, `}, {`, `} };`) hides where a row starts and ends. It is judged on the lines the other requirements leave, so the formatter decides the braces once: an initializer judged on the lines as written would get its braces moved again on the next pass when another requirement breaks or joins a line inside it (FMT-PIPE-004). The maintainer also decided that a comment in front of a row's brace leaves the brace on the line below it, so every brace of a multi-line initializer starts its line. A brace behind the `=` of a declaration stays there because it is the declaration's value: the `{` then starts the value on the line of the `=`, as the `[` of a collection expression does, and RH5111 reports a value that starts on a later line than the `=`. RH5310 reports the braces of a multi-line initializer that share a line with an element, another brace, or the creation in front of them. With `new` or `stackalloc` the brace goes below the creation, as a collection initializer's does (FMT-BREAK-021). Inside a list element, a line break in front of the brace of a one-line initializer splits the element without structuring anything, like the other line breaks FMT-BREAK-015 joins there. This requirement joins it, not FMT-BREAK-015, because the brace's line depends on the same judgment as the braces of a multi-line initializer: decided earlier, on lines another requirement still joins, the brace would move only on the next pass (FMT-PIPE-004). The lines of the elements are not this requirement's: an array of elements that each stand on one line keeps the author's layout, because array initializers are often long lists of literal data (FMT-BREAK-021).

Example:

```csharp
class C
{
    int[] F = { 1,
    2 };

    void M()
    {
        int[,] b = { {
        1, 2
        }, { 3, 4 } };
        var e = new[] {
        1, 2
        };
        var f = new int[,] { { 1, 2 }, {
        3, 4
        } };
        int[,] g = { { 1,
        2 }, { 3, 4 } };
        int[,] a = { { 1, 2 }, { 3, 4 } };
        var h = new[] { 1, 2 };
    }
}
```

```csharp
class C
{
    int[] F = {
                  1,
                  2
              };

    void M()
    {
        int[,] b = {
                       {
                           1, 2
                       },
                       { 3, 4 }
                   };
        var e = new[]
                {
                    1, 2
                };
        var f = new int[,]
                {
                    { 1, 2 },
                    {
                        3, 4
                    }
                };
        int[,] g = {
                       {
                           1,
                           2
                       },
                       { 3, 4 }
                   };
        int[,] a = { { 1, 2 }, { 3, 4 } };
        var h = new[] { 1, 2 };
    }
}
```

Example — a verbatim string that holds U+2028, written here as `⏎`:

```text
class C
{
    void M()
    {
        var a = new[] { @"a⏎b" };
    }
}
```

```text
class C
{
    void M()
    {
        var a = new[]
                {
                    @"a⏎b"
                };
    }
}
```

The same holds with U+0085 or U+2029 in place of U+2028.

Example — the braces are decided on the lines the other requirements leave, for `stackalloc` as for `new`, and a comment in front of a row's opening brace keeps its line:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    int[,] F = {
                   /* c */ { 3,
                   4 }
               };

    void M(int y)
    {
        var x = new[] { new X { A = 1 } };
        var c = new[] { (int)
            y };
        System.Span<int> s = stackalloc int[] { 1,
        2 };
        System.Span<int> t = stackalloc[] { 1,
        2 };
    }
}
```

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    int[,] F = {
                   /* c */
                   {
                       3,
                       4
                   }
               };

    void M(int y)
    {
        var x = new[]
                {
                    new X
                    {
                        A = 1
                    }
                };
        var c = new[] { (int)y };
        System.Span<int> s = stackalloc int[]
                             {
                                 1,
                                 2
                             };
        System.Span<int> t = stackalloc []
                             {
                                 1,
                                 2
                             };
    }
}
```

Example — inside a list element, the opening brace of an initializer on one line joins the line in front of it, also when a line break inside it is one that a join removes, and the list is judged on the joined line; the brace of an initializer on several lines starts its line, and a line break inside an enclosing initializer or outside a list element stays:

```csharp
class C
{
    void M(object a, object b)
    {
        Use(new object[]
            { Get(
                a) }, b);
        Use(new int[,]
            { { 1 }, { 2 } });
        Use(new[]
            { 1,
              2 });
        Use(new[] { new[]
            { 1 } });

        var x = new[]
                { 1 };

        Use(x);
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
class C
{
    void M(object a, object b)
    {
        Use(new object[] { Get(a) }, b);
        Use(new int[,] { { 1 }, { 2 } });
        Use(new[]
            {
                1,
                2
            });
        Use(new[]
            {
                new[]
                { 1 }
            });

        var x = new[]
                { 1 };

        Use(x);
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

### FMT-BREAK-047 — An assignment joined inside an argument does not wrap its argument list

A line break that FMT-BREAK-016 joins inside an argument of an argument list — in front of or behind the operator of an assignment expression, `=` or a compound assignment operator such as `+=` or `??=` — MUST NOT make the list multi-line (FMT-BREAK-012). The list is laid out on the lines its arguments have once that join is made: when no line break is left between two arguments and no argument spans several lines, the list is single-line, and its arguments MUST stay on one line. This holds for every `ArgumentListSyntax` alike, whichever node owns it: a call, an object creation, an implicit object creation (`new(x⏎+= 1, y)`), a `base` or `this` constructor initializer, and the base type of a type with a primary constructor (`class D(int x, int y) : B(x⏎+= 1, y);`). It holds for the bracketed argument list of an element access as well, with FMT-BREAK-014 deciding that list instead of FMT-BREAK-012: whether an element spans several lines is judged once the join is made, so `this[x⏎+= 1,⏎y]` becomes `this[x += 1, y]`, and a list with an element that a comment in front of the operator keeps spanning two lines is not joined.

The join leaves the argument on one line wherever the assignment stands in the argument's expression — as that expression (`M(x⏎+= 1, y)`), inside parentheses, in a lambda's expression body, in a branch of a conditional expression, or inside the argument list of a nested call (`M(Length(s⏎??= "a"), y)`) — unless a construct between the argument and the assignment lays out its own lines. Such a construct's lines are decided by its own requirement, and when it spans several lines, the argument does, and FMT-BREAK-013 makes the list multi-line. A collection expression is one: FMT-BREAK-022 judges it on the lines it is written on, so a wrap inside one of its elements makes it one element per line although the join removes that wrap (FMT-BREAK-063), and `M([x⏎+= 1, y], y)` becomes one argument per line with the collection expression one element per line. A switch expression is another: its braces start their own lines (FMT-BREAK-008), whether or not the join is made.

The condition is the line break that remains once the join is made, on either side:

- A line break the join removes counts for nothing (FMT-BREAK-063): `M(x⏎+= 1, y)` and `M(x +=⏎1, y)` become `M(x += 1, y)`.
- A line break the join leaves between two arguments is decided by FMT-BREAK-012: `M(x⏎+= 1,⏎y)` becomes `M(x += 1,⏎y)`.
- A line break the join leaves inside the argument is decided by FMT-BREAK-013. The join leaves one when a comment, a directive, or disabled text stands in front of the operator, which keeps the operator on its own line (FMT-BREAK-016, FMT-BREAK-001), and when the value spans several lines, which starts on the operator line and keeps its own lines (FMT-BREAK-016).

This requirement decides only the line breaks FMT-BREAK-016 joins around the operator of an assignment expression; the wraps inside a list element that FMT-BREAK-015 joins are its own, and a wrapped binary operator keeps its wrap (FMT-BREAK-017), so its list stays multi-line, as FMT-BREAK-015's example shows.

Why: FMT-BREAK-012 asks whether the arguments of a list are on one line, and a wrap that only split an assignment inside one argument never separated two arguments. Once FMT-BREAK-016 joins it, the argument is on one line, and keeping the list wrapped would lay out a one-line list as multi-line because of a line break that no longer exists. A compound assignment is laid out as an assignment with `=` is (FMT-PIPE-014), and the wraps FMT-BREAK-015 joins inside a list element already leave their list one line; a wrap around an assignment operator is handled alike, so the same argument list does not get two layouts depending on which owner joined the wrap inside it.

Example — a wrap in front of or behind an assignment operator inside an argument, also inside a nested call, leaves its list on one line:

```csharp
class C
{
    void M(int a, int b)
    {
    }

    int Length(string s)
    {
        return s.Length;
    }

    void N(int x, int y, string s)
    {
        M(x
            += 1, y);
        M(x +=
            1, y);
        M(y, x
            = 2);
        M(Length(s
                 ??= "a"), y);
    }
}
```

```csharp
class C
{
    void M(int a, int b)
    {
    }

    int Length(string s)
    {
        return s.Length;
    }

    void N(int x, int y, string s)
    {
        M(x += 1, y);
        M(x += 1, y);
        M(y, x = 2);
        M(Length(s ??= "a"), y);
    }
}
```

Example — a line break between two arguments, a comment or a directive in front of the operator, a value that spans several lines, and a collection expression wrapped inside an element keep the list one argument per line:

```csharp
class C
{
    void M(int a, int b)
    {
    }

    void M(int[] a, int b)
    {
    }

    int Add(int a, int b)
    {
        return a + b;
    }

    void N(int x, int y)
    {
        M(x
            += 1,
          y);
        M(x // c
            += 1, y);
        M(x
#if DEBUG
#endif
            += 1, y);
        M(x +=
            Add(y,
                2), y);
        M([x
            += 1, y], y);
    }
}
```

```csharp
class C
{
    void M(int a, int b)
    {
    }

    void M(int[] a, int b)
    {
    }

    int Add(int a, int b)
    {
        return a + b;
    }

    void N(int x, int y)
    {
        M(x += 1,
          y);
        M(x // c
          += 1,
          y);
        M(x
#if DEBUG
#endif
          += 1,
          y);
        M(x += Add(y,
                   2),
          y);
        M([
              x += 1,
              y
          ],
          y);
    }
}
```

Example — the argument list of an object creation, an implicit object creation, a constructor initializer, and a primary constructor's base type, and the bracketed argument list of an element access, are judged once the join is made; a comment in front of the operator keeps an element of an element access spanning two lines (FMT-BREAK-014):

```csharp
class B
{
    public B(int a, int b)
    {
    }
}

class D(int x, int y) : B(x
    += 1, y);

class E : B
{
    public E(int x, int y)
        : base(x
            += 1, y)
    {
    }

    int this[int a, int b] => a + b;

    void N(int x, int y)
    {
        var d = new B(x
            += 1, y);
        B e = new(x
            += 1, y);
        var i = this[x
            += 1,
            y];
        var k = this[x // c
            += 1, y];
    }
}
```

```csharp
class B
{
    public B(int a, int b)
    {
    }
}

class D(int x, int y) : B(x += 1, y);

class E : B
{
    public E(int x, int y)
        : base(x += 1, y)
    {
    }

    int this[int a, int b] => a + b;

    void N(int x, int y)
    {
        var d = new B(x += 1, y);
        B e = new(x += 1, y);
        var i = this[x += 1, y];
        var k = this[x // c
                     += 1, y];
    }
}
```

### FMT-BREAK-058 — An indexer's parameter list is joined onto one line

The bracketed parameter list of an indexer whose `[` and `]` are on different lines MUST be joined onto one line: every parameter, every comma, and the closing bracket join the line of the opening bracket, which stays on the line of `this` (FMT-BREAK-011). Whatever puts the `]` on a later line than the `[` counts: two parameters that start on different lines, a line break behind the `[` or in front of the `]`, or a line break inside a parameter, also where every parameter starts on the line of the `[` (`int this[byte a, byte b = byte⏎.MaxValue]`). A list whose `[` and `]` stand on one line has nothing to join. A line break inside a parameter is not joined by this requirement but by the requirement of this phase that owns its gap, such as FMT-BREAK-019 for that member-access link; where none joins it, the parameter spans several lines and the first condition below keeps the list on several lines. This holds for every bracketed parameter list in the syntax tree (`BracketedParameterListSyntax`), whose parent is always an indexer declaration, so for every indexer, whatever its body and wherever and however it is declared; the rule does not look at the indexer's container or modifiers. For example, the indexer may have an expression body or an accessor list, may be declared in a class, a struct, a record, an interface, or an extension block (`extension(string s) { int this[int a, int b] => a; }`), may be abstract or partial — both the declaring and the implementing part — and may be an explicit interface implementation (`int I.this[int a, int b]`). The blank lines of a joined gap go with the join, as in every gap the phase joins (FMT-BREAK-030). Every other parameter list — of a method, a constructor, an operator, a delegate, a local function, a record, a union, an anonymous method, or a lambda — is not joined by this requirement and keeps the layout of FMT-BREAK-012.

Two conditions keep the list from being joined. A list that either of them holds is laid out as every other parameter list is, with one parameter per line (FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013):

- **A parameter that spans several lines.** Whether a parameter spans several lines is judged on the parameter as this phase leaves it: every line break inside it that a join of this phase removes does not count (FMT-BREAK-063), and every line break the phase keeps inside it does. The joins that do not count are not only those of FMT-BREAK-015 and FMT-BREAK-016: they include, for example, a member-access link the phase joins (`byte b = byte⏎.MaxValue`, FMT-BREAK-019), a line break inside a tuple type (`(int X,⏎int Y) b`, FMT-BREAK-100) or between an array type's brackets (`int[⏎] b`, FMT-BREAK-102), and a line break behind a parameter's attribute lists, which stay on the parameter's line (`[A]⏎ushort a`, FMT-BREAK-027). The line breaks that count include, for example, those of a multi-line raw string, of a binary operator wrap the phase keeps (`short b = 1 +⏎2`, FMT-BREAK-017), and of an attribute list inside the parameter that the phase keeps over several lines. A list is therefore decided in one pass (FMT-PIPE-004): a list joined only on a second pass, after the first pass had joined its parameters, would not be stable. A multi-line raw string as a default value keeps the list on several lines; a line break between a parameter's type and its name (`uint⏎a`), which FMT-BREAK-015 joins, does not.
- **A comment, a directive, or disabled text inside the list** — in the trivia of a token from the `[` through the `]`, other than the leading trivia of the `[` and the trailing trivia of the `]`. It keeps the whole list from being joined, wherever in the list it stands, also when it is a block comment on one line in a gap the join would not cross (`short a /* a */,⏎short b`). A comment, a directive, or disabled text in front of the `[`, between `this` and the `[`, is outside the list; the formatter refuses it (FMT-UNSUP-017).

Why: An indexer's signature is short and reads like the index it takes, which the formatter already always joins in an element access (FMT-BREAK-014); the maintainer decided that every indexer gets one line for its parameter list, whatever its body, while methods and the other parameter lists keep one parameter per line. RH5419 asks for an expression-bodied indexer on one line, its parameter list included; formatting now gives that layout for every list without a comment, a directive, or a parameter that spans lines. A parameter that spans lines cannot be put on one line with the others, and continuing the list on its last line would hide the parameters behind it (FMT-BREAK-013), the same boundary FMT-BREAK-014 draws for an index list. A join must not cross a comment, a directive, or disabled text (FMT-BREAK-001); refusing the whole list for one inside it is the cheap check FMT-BREAK-014 applies to an index list. A list that a comment keeps from being joined is rare: RH5035 reports a comment inside a parameter list. RH5419's fix formats the indexer through the formatter alone and removes no line break of its own (RH5419-003), and it is offered only where the formatted indexer stands on one line (RH5419-004), so the fix puts no list on one line that the formatter keeps on several lines. A list the fix puts on one line is not only one this requirement joins: a list that a block comment keeps from being joined still ends on one line where every line break in it is one the formatter removes — behind the `[` (FMT-BREAK-012), in front of the `]` (FMT-BREAK-013), or inside a parameter (FMT-BREAK-015, FMT-BREAK-019) — as in `int this[⏎int a, /* c */ int b] => a;`, and the fix gives that result.

Example — wrapped parameter lists of expression-bodied indexers, of indexers with an accessor list, and of explicit interface implementations are joined, also across a blank line; the methods keep one parameter per line:

```csharp
interface I
{
    int this[int a,
             int b] { get; }

    int this[long a,

             long b] { get; set; }

    void M(int a,
           int b);
}

class C : I
{
    int this[byte a
             , byte b] => a;

    int this[
        short a,
        short b
        ]
    {
        get => a;
        set
        {
        }
    }

    int I.this[int a,
               int b] => a;

    int I.this[long a,
               long b]
    {
        get => 1;
        set
        {
        }
    }

    void M(int a,
           int b)
    {
    }

    void I.M(int a, int b)
    {
    }
}
```

```csharp
interface I
{
    int this[int a, int b] { get; }

    int this[long a, long b] { get; set; }

    void M(int a,
           int b);
}

class C : I
{
    int this[byte a, byte b] => a;

    int this[short a, short b]
    {
        get => a;
        set
        {
        }
    }

    int I.this[int a, int b] => a;

    int I.this[long a, long b]
    {
        get => 1;
        set
        {
        }
    }

    void M(int a,
           int b)
    {
    }

    void I.M(int a, int b)
    {
    }
}
```

The accessor lists of the interface indexers join the line the joined declaration ends on (FMT-BREAK-024).

Example — a parameter that spans lines, a comment, and a directive inside the list keep it on several lines, one parameter per line; a wrap inside a parameter that FMT-BREAK-015 joins does not:

```csharp
class C
{
    int this[int a,
             string s = """
                 x
                 """] => a;

    int this[long a, // a
             long b] => 1;

    int this[short a /* a */,
             short b] => 1;

    int this[byte a,
#if DEBUG
             byte b
#else
             int b
#endif
             ] => 1;

    int this[uint
                 a,
             uint b = 1] => 1;
}
```

```csharp
class C
{
    int this[int a,
             string s = """
                        x
                        """] => a;

    int this[long a, // a
             long b] => 1;

    int this[short a /* a */,
             short b] => 1;

    int this[byte a,
#if DEBUG
             byte b
#else
             int b
#endif
             ] => 1;

    int this[uint a, uint b = 1] => 1;
}
```

Example — a line break inside a parameter that the phase joins, such as a member-access link, the line break behind an attribute list, or one inside a tuple type, does not keep the list from being joined, in one pass, also where every parameter starts on the line of the `[`; a line break the phase keeps inside a parameter, such as a binary operator wrap or an attribute list over several lines, keeps one parameter per line:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[byte a, byte b = byte
                 .MaxValue] => 1;

    int this[[A]
             ushort a, ushort b] => 1;

    int this[sbyte a, [A]
                 [B]
                 int b] => 1;

    int this[decimal a, int b = 1, int c = int
                 .MaxValue] => 1;

    int this[short a, short b = 1 +
                 2] => 1;

    int this[long a, (int X,
                      int Y) b] => 1;

    int this[uint a, [A,
                      B] uint b] => 1;
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[byte a, byte b = byte.MaxValue] => 1;

    int this[[A] ushort a, ushort b] => 1;

    int this[sbyte a, [A, B] int b] => 1;

    int this[decimal a, int b = 1, int c = int.MaxValue] => 1;

    int this[short a,
             short b = 1
                       + 2] => 1;

    int this[long a, (int X, int Y) b] => 1;

    int this[uint a,
             [A,
              B] uint b] => 1;
}
```

Example — the indexers of an extension block and both parts of a partial indexer are joined like any other (C# 15):

```csharp
static class E
{
    extension(string s)
    {
        public int this[int a,
                        int b] => a;
    }
}

partial class P
{
    public partial int this[int a,
                            int b] { get; }

    public partial int this[int a,
                            int b] => a;
}
```

```csharp
static class E
{
    extension(string s)
    {
        public int this[int a, int b] => a;
    }
}

partial class P
{
    public partial int this[int a, int b] { get; }

    public partial int this[int a, int b] => a;
}
```

### FMT-BREAK-060 — Every switch-expression arm starts its own line

Every arm of a switch expression MUST start its own line: a line break MUST stand in front of the first token of each arm, outside the text of a comment, as SHARED-BLANK-008 counts line breaks. A comma behind an arm that stands on the line on which the arm ends MUST stay there, and so MUST a trailing comma behind the last arm; the line break goes behind the comma, and behind a comment that trails the comma on its line (FMT-BREAK-001). This holds also when the arm in front ends on a later line than it starts — its value is a nested switch expression, an anonymous method, a lambda with a block body, or an object initializer —: the next arm starts the line behind the one on which that arm ends, and does not stay behind its closing brace. A comma that starts a line between two arms is moved behind the arm in front of it by FMT-BREAK-038.

An arm already on a line of its own keeps it, and the line breaks inside an arm are not this requirement's (Non-goals). Inside an interpolation of a non-verbatim interpolated string before C# 11, no line break is written, and the arms stay on their line (FMT-BREAK-044).

Why: The braces of a switch expression already start their own lines (FMT-BREAK-008), and every other construct laid out between braces on lines of their own — an object initializer (FMT-BREAK-021), a wrapped collection expression or pattern (FMT-BREAK-022) — gets one element per line. An arm behind another one is hidden at the end of a line, and one behind a closing brace reads as part of the arm above it. A comma ends its arm's line, as it ends an element's line in every other list (FMT-BREAK-012, FMT-BREAK-038). RH5117 reports an arm that starts on the line on which the arm in front of it ends. No rule reports an arm because it stands behind the opening brace or behind a comma that starts the line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — arms that share a line, a trailing comma, a `when` clause, and arms behind a nested switch expression and an anonymous method:

```csharp
using System;

class C
{
    int M(int a, int v)
    {
        var s = a switch { 1 => 2, _ => 3 };
        var t = a switch { 1 when v > 0 => 2, _ => 3, };
        var u = a switch { 1 => a switch { 2 => 3, _ => 4 }, _ => 5 };

        return s + t + u;
    }

    object N(int v)
    {
        return P(v switch { 1 => delegate { return 1; }, _ => null });
    }

    object P(Func<int> f)
    {
        return f;
    }
}
```

```csharp
using System;

class C
{
    int M(int a, int v)
    {
        var s = a switch
                {
                    1 => 2,
                    _ => 3
                };
        var t = a switch
                {
                    1 when v > 0 => 2,
                    _ => 3,
                };
        var u = a switch
                {
                    1 => a switch
                         {
                             2 => 3,
                             _ => 4
                         },
                    _ => 5
                };

        return s + t + u;
    }

    object N(int v)
    {
        return P(v switch
                 {
                     1 => delegate
                          {
                              return 1;
                          },
                     _ => null
                 });
    }

    object P(Func<int> f)
    {
        return f;
    }
}
```

Example — a comment behind a comma stays behind it, a comment in front of a comma on the arm's line stays in front of it, and a `//` comment behind the trailing comma keeps ending its line:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
        {
            1 => 2, /* c */ 2 => 3,
            3 => 4 /* d */, _ => 5, // e
        };

        return s;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2, /* c */
                    2 => 3,
                    3 => 4 /* d */,
                    _ => 5, // e
                };

        return s;
    }
}
```

Example — the other side: inside an interpolation of a non-verbatim interpolated string compiled with C# 10, the switch expression stays on its line (FMT-BREAK-044):

```csharp
class C
{
    string M(int x)
    {
        return $"a {x switch { 1 => "one", _ => "other" }} b";
    }
}
```

is left unchanged with C# 10. With C# 11 or later, the braces and the arms start their own lines:

```csharp
class C
{
    string M(int x)
    {
        return $"a {x switch
                    {
                        1 => "one",
                        _ => "other"
                    }} b";
    }
}
```

### FMT-BREAK-104 — Every query clause starts its own line

Every clause of a query expression behind its first `from` clause MUST start its own line: a line break MUST stand in the gap between the first token of the clause and the token in front of it, as SHARED-BLANK-008 counts line breaks. The clauses are the `from`, `join`, `let`, `where`, `orderby`, `select`, and `group` clauses of the query's bodies, those behind the name of a query continuation included. The gap between two clauses decides, not the length of the line, the number of clauses, or the lines the author wrote; since a query has at least two clauses, it always spans several lines, apart from the places the last two bullets name. The conditions, each with both sides:

- **Between two clauses.** The gap in front of the query's first `from` belongs to the construct around the query and is not this requirement's: `return⏎from x in xs` joins (FMT-BREAK-041), and the line break in `(⏎from x in xs` stays as written. The gaps inside one clause are not this requirement's either: FMT-BREAK-048 joins those next to a keyword. The `into` that starts a query continuation starts no line of its own (FMT-BREAK-105), while the clause behind the continuation's name does. In a query nested inside a clause, the nested query's clauses start their own lines as well.
- **A line that is too long.** The clauses get their lines whatever the length, so the wrap by width measures the line of each clause (FMT-PIPE-042) and breaks a construct inside a clause only when that clause's own line is longer than the maximum line length (FMT-BREAK-077). A clause whose line holds no break point, such as a long `join` clause, stays long.
- **A gap that holds a line break.** The line break stays, and so do the blank lines of the gap (FMT-BREAK-030), except in a gap whose authored line breaks the header of a `for` statement or a tuple joins (FMT-BREAK-099, FMT-BREAK-100). The line break of such a gap is the one this requirement writes, not the author's, so its blank lines are removed. A gap inside a header or a tuple that these do not join keeps its blank lines like any other: one that holds a comment, a directive, or disabled text (FMT-BREAK-001), and one in the code between braces (FMT-BREAK-099 and FMT-BREAK-100, *Code between braces*), such as in a lambda's block. A clause behind a comment that starts its line keeps its place on that line.
- **A gap without a line break.** A comment in the gap stays on the line of the clause in front of it, and the line break goes behind the comment (FMT-BREAK-001).
- **The constructs around the query.** Every requirement that lays a construct out by whether something in it spans several lines, as the line-break phase leaves it, counts the query as such, and gives the layout it states for that case. For example, an argument list gets one argument per line (FMT-BREAK-013), a wrapped index list keeps its line breaks (FMT-BREAK-014), a conditional expression gets one branch per line (FMT-BREAK-018), a collection expression one element per line (FMT-BREAK-022), an array initializer puts its braces on lines of their own (FMT-BREAK-046) and gets one element per line (FMT-BREAK-108), an `orderby` clause with a query in one of its orderings gets one ordering per line (FMT-BREAK-075), and a `for` header and a tuple get one part and one element per line (FMT-BREAK-099, FMT-BREAK-100). This requirement itself writes no line break behind the query: where no other requirement breaks the line there, the code behind the query's last token stays on the line of the last clause, such as a second element of an index list or a later declarator of a local declaration.
- **Not inside an interpolated string.** FMT-BREAK-106 decides the clauses of a query there.
- **Not in a part a code fix keeps.** The layout-only mode writes no line break into a part, so no line break is written between any two clauses there: clauses that share a line, all of them or only some, still share it (FMT-PIPE-035).

Why: A query is read clause by clause, from top to bottom, and a clause behind the end of another one is easy to miss, most of all behind a wrapped condition or a closing brace. The maintainer decided that every query has this one layout, so that it does not depend on how the query was typed or how long it is. The maintainer also decided the order on a line that is too long: the clauses are the outer structure of the query, and breaking between them first often makes a wrap inside a clause unnecessary, as breaking the outermost construct first does elsewhere (FMT-BREAK-079). No rule reports clauses that share a line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — queries on one line, a nested query, a query in a lambda, in an argument list, and in the header of a `foreach` statement:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, List<string> names)
    {
        var a = from x in xs select x;
        var b = from x in xs where x > 0 orderby x select x;
        var c = from x in xs where (from y in ys where y > x select y).Any() select x;
        var d = names.Select(name => from letter in name where letter > 'a' select letter).ToList();

        N(from x in xs where x > 0 select x, 1);

        foreach (var item in from x in xs where x > 0 select x)
        {
        }
    }

    void N(IEnumerable<int> a, int b)
    {
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, List<string> names)
    {
        var a = from x in xs
                select x;
        var b = from x in xs
                where x > 0
                orderby x
                select x;
        var c = from x in xs
                where (from y in ys
                       where y > x
                       select y).Any()
                select x;
        var d = names.Select(name => from letter in name
                                     where letter > 'a'
                                     select letter).ToList();

        N(from x in xs
          where x > 0
          select x,
          1);

        foreach (var item in from x in xs
                             where x > 0
                             select x)
        {
        }
    }

    void N(IEnumerable<int> a, int b)
    {
    }
}
```

Example — queries over several lines whose clauses share a line:

```csharp
using System.Linq;

class Customer
{
    public int Id { get; set; }
}

class C
{
    void M(int[] xs)
    {
        var a = from x in xs
                where x > 0 select x;
        var b = from x in xs where x > 0
                                   && x < 9 select x;
        var c = from x in xs select new Customer { Id = x };
    }
}
```

```csharp
using System.Linq;

class Customer
{
    public int Id { get; set; }
}

class C
{
    void M(int[] xs)
    {
        var a = from x in xs
                where x > 0
                select x;
        var b = from x in xs
                where x > 0
                      && x < 9
                select x;
        var c = from x in xs
                select new Customer
                       {
                           Id = x
                       };
    }
}
```

Example — with the maximum line length 80; the orderings of `a` fit on the line of their clause, the condition of `b` does not, and the `join` clause of `c` has no break point:

```csharp
using System.Collections.Generic;
using System.Linq;

class Customer
{
    public string LastName { get; set; }

    public string FirstName { get; set; }

    public int Id { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Customer> customers)
    {
        var a = from customer in customers orderby customer.LastName, customer.FirstName, customer.Id select customer;
        var b = from customer in customers where customer.IsActive && customer.LastName.Length > 0 && customer.Id > 0 select customer.Id;
        var c = from customer in customers join other in customers on customer.LastName equals other.FirstName select other;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class Customer
{
    public string LastName { get; set; }

    public string FirstName { get; set; }

    public int Id { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Customer> customers)
    {
        var a = from customer in customers
                orderby customer.LastName, customer.FirstName, customer.Id
                select customer;
        var b = from customer in customers
                where customer.IsActive
                      && customer.LastName.Length > 0
                      && customer.Id > 0
                select customer.Id;
        var c = from customer in customers
                join other in customers on customer.LastName equals other.FirstName
                select other;
    }
}
```

Example — comments, blank lines, and a directive between two clauses, shown as parsed in a build that does not define `DEBUG`:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs /* c */ where x > 0 select x; // d
        var b = from x in xs // c
                /* d */ where x > 0 select x;
        var c = from x in xs

                where x > 0 select x;
        var d = from x in xs
#if DEBUG
                where x > 0
#endif
                where x < 9 select x;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs /* c */
                where x > 0
                select x; // d
        var b = from x in xs // c
                /* d */ where x > 0
                select x;
        var c = from x in xs

                where x > 0
                select x;
        var d = from x in xs
#if DEBUG
                where x > 0
#endif
                where x < 9
                select x;
    }
}
```

Example — the `where` clause of `a` stands behind a comment, and the queries of `b` and `c` stand between braces, so the tuple joins none of these gaps and their blank lines stay; FMT-BREAK-100 shows the blank line of a gap a tuple joins:

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = (from x in xs

                 // c
                 where x > 0 select x, 1);
        var b = (new { A = from x in xs

                           where x > 0 select x }, 1);
        var c = (F(() =>
                   {
                       return (from x in xs

                               where x > 0 select x).Count();
                   }), 1);
    }

    int F(Func<int> f)
    {
        return f();
    }
}
```

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = (from x in xs

                 // c
                 where x > 0
                 select x,
                 1);
        var b = (new
                 {
                     A = from x in xs

                         where x > 0
                         select x
                 },
                 1);
        var c = (F(() =>
                   {
                       return (from x in xs

                               where x > 0
                               select x).Count();
                   }),
                 1);
    }

    int F(Func<int> f)
    {
        return f();
    }
}
```

Example — an index list and a second declarator behind a query:

```csharp
using System.Collections.Generic;
using System.Linq;

class D
{
    public int this[IEnumerable<int> a, int b] => b;
}

class C
{
    void M(D c, int[] xs)
    {
        var a = c[from x in xs select x,
                  1];
        var b = c[from x in xs select x, 1];
        IEnumerable<int> d = from x in xs select x, e = xs;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class D
{
    public int this[IEnumerable<int> a, int b] => b;
}

class C
{
    void M(D c, int[] xs)
    {
        var a = c[from x in xs
                  select x,
                  1];
        var b = c[from x in xs
                  select x, 1];
        IEnumerable<int> d = from x in xs
                             select x, e = xs;
    }
}
```

Example — constructs around a query; the query behind an `in` ends in front of the rest of the outer clause, which stays on that line (FMT-BREAK-048), and the statement over several lines gives every section of the switch a block (FMT-SWITCH-001):

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool b, int k)
    {
        var c = b ? from x in xs select x : null;
        IEnumerable<int>[] d = [from x in xs select x, ys];
        IEnumerable<int>[] e = { from x in xs select x, ys };
        var f = from x in xs orderby (from y in ys select y).Count(), x select x;
        var g = from x in from y in ys select y join z in from y in ys select y on x equals z select x;

        switch (k)
        {
            case 1:
                k = (from x in xs select x).Count();
                break;
            default:
                k = 2;
                break;
        }
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool b, int k)
    {
        var c = b
                    ? from x in xs
                      select x
                    : null;
        IEnumerable<int>[] d = [
                                   from x in xs
                                   select x,
                                   ys
                               ];
        IEnumerable<int>[] e = {
                                   from x in xs
                                   select x,
                                   ys
                               };
        var f = from x in xs
                orderby (from y in ys
                         select y).Count(),
                        x
                select x;
        var g = from x in from y in ys
                          select y
                join z in from y in ys
                          select y on x equals z
                select x;

        switch (k)
        {
            case 1:
                {
                    k = (from x in xs
                         select x).Count();
                }
                break;

            default:
                {
                    k = 2;
                }
                break;
        }
    }
}
```


### FMT-BREAK-106 — The gaps between the clauses of a query in an interpolated string stay as written

In a query that stands, at any depth, inside an interpolated string, the formatter MUST NOT write a line break between two clauses, nor remove one, apart from the line breaks that the header of a `for` statement or a tuple joins (FMT-BREAK-099, FMT-BREAK-100): neither in the gaps FMT-BREAK-104 decides nor in front of the `into` of a query continuation (FMT-BREAK-105). This holds in every language version, whether or not the string is verbatim or raw, and also when only some of the clauses have a line of their own. A code fix that formats a node inside such a string follows it too: the entry point tells the phase that the root lies inside one (FMT-PIPE-024). The conditions, each with both sides:

- **Inside the string.** A query around the string is laid out as any other, also when one of its clauses holds the string.
- **Between two clauses.** Every other requirement applies inside the string as it does today, such as the join next to a clause's keyword (FMT-BREAK-048) and the column of a clause that starts a line (FMT-INDENT-035).
- **A gap a tuple or a `for` header joins.** Where FMT-BREAK-099 or FMT-BREAK-100 joins the gap between two clauses, or the gap in front of the `into`, its line break is removed inside a string as well, whether the string stands in the tuple or the header, or the tuple or the header in the string. Since no line break is written there, a query of which every gap is joined stands on one line. A gap they do not join stays as written: one that holds a comment, a directive, or disabled text (FMT-BREAK-001), and one in the code between braces, such as in the block of a lambda in the tuple.

Why: A string reads as one piece, the reason for which nothing inside one is wrapped because of its length (FMT-BREAK-085). The maintainer decided that no clause is broken there and that the line breaks an author wrote between clauses stay. The output is then the same for every language version, although a line break in a hole of a string that is not verbatim compiles only from C# 11 on (FMT-BREAK-044). A tuple and a `for` header never keep a line break because an author wrote it there, so they join one inside a string as they do outside, and the maintainer's advance answer keeps that layout as it was.

Example:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = $"{(from x in xs where x > 0 select x).Count()} items";
        var b = $@"{(from x in xs where x > 0 select x).Count()} items";
        var c = $"{(from x in xs
                    where x > 0 select x).Count()} items";
        var d = $"{(from x in xs
                    group x by x % 2
                    into y
                    select y).Count()} items";
    }
}
```

is left unchanged.

Example — a query around an interpolated string, and an interpolated string in a tuple:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs where $"{(from y in xs select y).Count()}".Length > x select x;
        var b = ($"{(from x in xs
                     where x > 0 select x).Count()} items", 1);
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs
                where $"{(from y in xs select y).Count()}".Length > x
                select x;
        var b = ($"{(from x in xs where x > 0 select x).Count()} items", 1);
    }
}
```

Example — in `a` and `b`, the tuple and the `for` header stand inside the string and join the query; in `c`, the string stands in the block of a lambda in the tuple, whose code the tuple does not join:

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = $"{(from x in xs
                    where x > 0
                    select x, 1)} items";
        var b = $"{F(() =>
                     {
                         for (var i = (from x in xs
                                       select x).Count(); i < 3; i++)
                         {
                         }

                         return 1;
                     })} items";
        var c = (F(() =>
                   {
                       return $"{(from x in xs
                                  where x > 0 select x).Count()} items".Length;
                   }), 1);
    }

    int F(Func<int> f)
    {
        return f();
    }
}
```

```csharp
using System;
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = $"{(from x in xs where x > 0 select x, 1)} items";
        var b = $"{F(() =>
                     {
                         for (var i = (from x in xs select x).Count(); i < 3; i++)
                         {
                         }

                         return 1;
                     })} items";
        var c = (F(() =>
                   {
                       return $"{(from x in xs
                                  where x > 0 select x).Count()} items".Length;
                   }),
                 1);
    }

    int F(Func<int> f)
    {
        return f();
    }
}
```


### FMT-BREAK-061 — A member access joined inside a list element does not wrap its list

A line break that this phase removes from a member access inside an element of an argument list, a parameter list, or an attribute argument list MUST NOT make the list multi-line (FMT-BREAK-012). These line breaks are:

- the line break behind the `.` of a member access or a member binding, which FMT-BREAK-020 joins (`e.⏎B`, `e?.⏎B`);
- the line break in front of the operator of a chain's first link, which SHARED-CHAIN-003 joins (`e⏎.B`, `e⏎?.B`, `e⏎!.B`);
- the line break inside the operator of a chain's first link, which SHARED-CHAIN-006 moves in front of the operator and SHARED-CHAIN-003 then joins (`e?⏎.B`).

The list is laid out on the lines its elements have once those joins are made, and once the line breaks this phase writes inside them are written. When no line break is left between two elements and no element spans several lines, the list is single-line, and its elements MUST stay on one line. This holds for every `ArgumentListSyntax` alike, whichever node owns it: a call, an object creation, an implicit object creation (`new(e.⏎B, y)`), a `base` or `this` constructor initializer, and the base type of a type with a primary constructor (`class D(E e) : B(e.⏎B, 1);`). It holds for every parameter list FMT-BREAK-012 lays out — of a method, a constructor, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record —, where the member access stands in a parameter's default value (`void P(int a = K⏎.V, int b = 0)`). It also holds for an indexer's bracketed parameter list that FMT-BREAK-058 keeps from being joined, which FMT-BREAK-012 lays out as every other parameter list: in `int this[int a = K⏎.V, /* c */ int b = 0]` the comment keeps FMT-BREAK-058 from joining the list, the member access is joined, and the parameters stay on one line. A list FMT-BREAK-058 joins is on one line anyway. It holds for every attribute argument list, whether the element is a positional argument or a named one (`[A(K.⏎V, 1)]`, `[A(K.⏎V, P = 1)]`).

A bracketed argument list that holds an index is decided by FMT-BREAK-014, which judges its elements once the same joins are made, for each of its three parents (an element access, the element binding of a conditional element access, and an implicit element access in an initializer) and each of the three line breaks above. So `e[e.⏎B,⏎y]`, `e[e⏎.B,⏎y]`, and `e?[e.⏎B,⏎y]` become `e[e.B, y]`, `e[e.B, y]`, and `e?[e.B, y]`, and the index list of `new E { [e.⏎B,⏎y] = 1 }` becomes `[e.B, y]`, in the first pass (FMT-PIPE-004).

The join leaves the element on one line wherever the member access stands in the element's expression, unless a construct between the element and the member access lays out its own lines. Examples are the member access as that expression (`M(e.⏎B, y)`), as the value of an assignment (`M(x = e.⏎B, y)`), inside parentheses, in a lambda's expression body, in a branch of a conditional expression, in an interpolation hole, inside an element access's index (`M(arr[e.⏎B], y)`), in an array initializer written on one line (`M(new[] { e.⏎B }, y)`), and inside the argument list of a nested call, at every depth (`M(Id(e.⏎B), y)`, `M(Two(e.⏎B, y), y)`). The lines of a construct that lays out its own lines are decided by that construct's requirement. When the construct spans several lines, the element does too, and FMT-BREAK-013 makes the list multi-line. A collection expression is one such construct: FMT-BREAK-022 judges it on the lines it is written on, so `M([e.⏎B, y], y)` becomes one argument per line, with the collection expression one element per line. A query is another: its clauses stand on lines of their own (FMT-BREAK-104), so `M(from a in s select a.⏎B, y)` becomes one argument per line, with `select a.B` on one line.

The condition is the line break that remains once the join is made, on either side:

- A line break the join removes counts for nothing (FMT-BREAK-063): `M(e.⏎B, y)` and `M(e⏎.B, y)` become `M(e.B, y)`.
- A line break the join leaves between two elements is decided by FMT-BREAK-012: `M(e.⏎B,⏎y)` becomes `M(e.B,⏎y)`.
- A line break left inside the element is decided by FMT-BREAK-013. Such a line break remains, or is written, in three cases:
  - A later link of a wrapped chain that the author put on its own line keeps it (SHARED-CHAIN-002): in `M(e.F⏎.B, y)` the link `.B` stays on its own line.
  - The chain layout writes a line break in front of a later link of a wrapped chain (SHARED-CHAIN-005). A line break this phase writes counts as one the author wrote, as it does for FMT-BREAK-022: in `M(e⏎.G().H(), y)` the line break in front of `.G()` is joined, the chain stays wrapped, and `.H()` starts its own line, so the element spans two lines and the list is one argument per line.
  - A comment, a directive, or disabled text in front of the first link keeps that link on its line (SHARED-CHAIN-004).

This requirement decides only the line breaks of a member access named above. The other joins inside a list element are decided by their own requirements, such as FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, FMT-BREAK-059, and FMT-BREAK-062.

Why: FMT-BREAK-012 asks whether the elements of a list are on one line. A line break that only split a member access inside one element never separated two elements. Once the phase joins it, the element is on one line, and keeping the list wrapped would lay out a one-line list as multi-line because of a line break that no longer exists. The joins of FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, and FMT-BREAK-059 inside a list element already leave their list on one line, and a conditional expression is likewise judged once the member access is joined. The maintainer decided that the member access is laid out alike, and that this holds for parameter lists and attribute argument lists as it does for argument lists, since FMT-BREAK-012 lays out all three by one rule. RH5102, RH5109, and RH5127 report neither layout, the list on one line or one element per line. Of the lists that such a line break wraps, they report one only when two of its elements share a line, as each of these rules counts it, so a list with one element is not reported; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — a member access split inside one argument, also inside a nested call, a lambda, or a conditional expression, leaves its list on one line:

```csharp
using System;

class E
{
    public int B;
}

class C
{
    int x;

    public C(int a, int b)
    {
    }

    void M(int a, int b)
    {
    }

    void M(Func<E, int> a, int b)
    {
    }

    int Id(int a)
    {
        return a;
    }

    void N(E e, int y, bool c)
    {
        M(e.
            B, y);
        M(e
            .B, y);
        M(e
            ?.B ?? 0, y);
        M(e?
            .B ?? 0, y);
        M(x = e.
            B, y);
        M(Id(e.
            B), y);
        M(z => z.
            B, y);
        M(c ? e.
            B : 0, y);
        var n = new C(e
            .B, y);
    }
}
```

```csharp
using System;

class E
{
    public int B;
}

class C
{
    int x;

    public C(int a, int b)
    {
    }

    void M(int a, int b)
    {
    }

    void M(Func<E, int> a, int b)
    {
    }

    int Id(int a)
    {
        return a;
    }

    void N(E e, int y, bool c)
    {
        M(e.B, y);
        M(e.B, y);
        M(e?.B ?? 0, y);
        M(e?.B ?? 0, y);
        M(x = e.B, y);
        M(Id(e.B), y);
        M(z => z.B, y);
        M(c ? e.B : 0, y);

        var n = new C(e.B, y);
    }
}
```

Example — a parameter list and an attribute argument list are judged alike:

```csharp
using System;

class A : Attribute
{
    public A(int a, int b)
    {
    }
}

class K
{
    public const int V = 1;
}

class C
{
    [A(K.
        V, 1)]
    void P(int a = K
        .V, int b = 0)
    {
    }
}
```

```csharp
using System;

class A : Attribute
{
    public A(int a, int b)
    {
    }
}

class K
{
    public const int V = 1;
}

class C
{
    [A(K.V, 1)]
    void P(int a = K.V, int b = 0)
    {
    }
}
```

Example — the other side: a line break between two arguments, a chain that stays wrapped at a later link the author wrapped, a chain whose later call the chain layout puts on its own line, a comment in front of the first link, and a collection expression wrapped inside an element keep the list one argument per line:

```csharp
class E
{
    public int B;

    public E F;

    public E G()
    {
        return this;
    }

    public int H()
    {
        return 0;
    }
}

class C
{
    void M(int a, int b)
    {
    }

    void M(int[] a, int b)
    {
    }

    void N(E e, int y)
    {
        M(e.
            B,
            y);
        M(e.F
            .B, y);
        M(e
            .G().H(), y);
        M(e // c
            .B, y);
        M([e.
            B, y], y);
    }
}
```

```csharp
class E
{
    public int B;
    public E F;

    public E G()
    {
        return this;
    }

    public int H()
    {
        return 0;
    }
}

class C
{
    void M(int a, int b)
    {
    }

    void M(int[] a, int b)
    {
    }

    void N(E e, int y)
    {
        M(e.B,
          y);
        M(e.F
           .B,
          y);
        M(e.G()
           .H(),
          y);
        M(e // c
          .B,
          y);
        M([
              e.B,
              y
          ],
          y);
    }
}
```

### FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list

A line break that this phase removes behind an attribute list of a parameter, where FMT-BREAK-027 keeps the parameter's attribute lists on the parameter's line, MUST NOT make the parameter list multi-line (FMT-BREAK-012), and MUST NOT make the parameter span several lines (FMT-BREAK-013). These line breaks stand in the gap between the `]` of one of the parameter's attribute lists and the token behind it: the `[` of the parameter's next attribute list, or the parameter's first token behind its attribute lists — a modifier such as `ref` or `this`, or its type. The list is laid out on the lines its parameters have once those line breaks are removed. When no line break is left between two parameters and no parameter spans several lines, the list is single-line, and its parameters MUST stay on one line.

This holds for every parameter list FMT-BREAK-012 lays out — of a method, a constructor, an operator, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record — and for the attribute lists of any of its parameters, not only of the first. It holds whatever the target of the lists, and also where lists of one target were merged before this phase (FMT-STRUCT-029): `void P([A]⏎[B] int x, int y)` becomes `void P([A, B] int x, int y)`. An indexer's bracketed parameter list and a type parameter list are joined onto one line by FMT-BREAK-058 and FMT-BREAK-014, which already do not count this line break.

A parenthesized lambda whose parameter list this requirement leaves on one line is an element on one line of every list that holds it, at every depth — every list FMT-BREAK-012 lays out, and an index list FMT-BREAK-014 joins, which judges its elements as this phase leaves them: `M(([A]⏎int a) => a, y)` becomes `M(([A] int a) => a, y)`, in `M(z => N(([A]⏎int a) => a, 1), y)` both argument lists stay on one line, and `this[([A]⏎int x, int z) => x, y]` becomes `this[([A] int x, int z) => x, y]`. Where a construct between the list and the lambda lays out its own lines, that construct's requirement decides them, such as FMT-BREAK-022 for a collection expression.

An attribute list of the lambda itself, in front of its parameter list, belongs to no parameter; FMT-BREAK-027 keeps it on the lambda's line whatever its specifier — none, a known target such as `method:`, `return:`, `param:`, `typevar:`, or `field:`, or one the compiler does not know. The line break that join removes behind it counts for nothing, as behind a parameter's list, whatever token stands behind it — a modifier such as `static` or `async`, a return type, another attribute list of the lambda, or the parameter list — and with the same conditions (a comment, a directive, or disabled text in the gap keeps its line break). The lambda is then an element on one line of every list that holds it: `M([A]⏎(int a) => a, y)` becomes `M([A] (int a) => a, y)`, `M([return: A]⏎(int a) => a, y)` becomes `M([return: A] (int a) => a, y)`, `M([param: A]⏎int (int a) => a, y)` becomes `M([param: A] int (int a) => a, y)`, and `M([param: A]⏎static (int a) => a, y)` becomes `M([param: A] static (int a) => a, y)`. In `M([param: A]⏎[B]⏎(int a) => a, y)` both line breaks are removed, and the lambda stays on one line. A list that holds an index judges such a lambda in the same way (FMT-BREAK-014): `this[[A]⏎(int x) => x,⏎1]` becomes `this[[A] (int x) => x, 1]`.

The condition is the line break that remains in the parameter once the join is made, on either side:

- A line break the join removes counts for nothing (FMT-BREAK-063), and so does a blank line the join removes with it: `void P([A]⏎int a, int b)`, `void P([A]⏎⏎int a, int b)`, `void P(int a, [A]⏎int b)`, and `void P(⏎[A]⏎int a, int b)` become one line each.
- A comment, a directive, or disabled text in the gap keeps its line break (FMT-BREAK-001), which then counts: in `void P([A] // c⏎int a, int b)` and `void P([A]⏎/* c */ int a, int b)` the parameter spans two lines, and the list gets one parameter per line (FMT-BREAK-013).
- A line break inside an attribute list, from its `[` through its `]`, is not in the gap. One that this phase keeps there — between two attributes, in an attribute argument list that stays multi-line, or one that a comment, a directive, or disabled text keeps behind the `[`, around the specifier's colon, or in front of the `]` (FMT-BREAK-001, FMT-BREAK-068) — counts: `void P([A(1,⏎2)] int a, int b)`, `void P([A,⏎B] int a, int b)`, and `void P([ // c⏎A] int a, int b)` get one parameter per line. One that this phase removes there is decided by the requirement that removes it, not by this one; `void P([A(1⏎)] int a, int b)`, whose line break FMT-BREAK-059 joins, and `void P([⏎A] int a, int b)` and `void P([A⏎] int a, int b)`, whose line breaks FMT-BREAK-068 joins, stay on one line (FMT-BREAK-012). Where lists of one target are merged, FMT-STRUCT-029 decides which line breaks inside them the merge keeps: `void P([A,⏎D] [B] int x, int y)` becomes `void P([A, D, B] int x, int y)`.
- A line break between two parameters is decided by FMT-BREAK-012: `void P([A]⏎int a,⏎int b)` becomes `void P([A] int a,⏎int b)`.

Why: FMT-BREAK-012 asks whether the elements of a list are on one line. A line break behind a parameter's attribute list never separated two parameters; once the phase joins it, the parameter is on one line, and keeping the list wrapped would lay out a one-line list as multi-line because of a line break that no longer exists. The joins of FMT-BREAK-015, FMT-BREAK-047, FMT-BREAK-059, and FMT-BREAK-061 inside a list element already leave their list on one line, and FMT-BREAK-058 and FMT-BREAK-014 already judge an indexer's parameter list and a type parameter list after this join. The maintainer decided that this join is laid out alike, for every parameter list, for every list around such a lambda, for a line break between two attribute lists of one parameter, and for the join of a lambda's own `param:` or `typevar:` list, which FMT-BREAK-027 keeps on the lambda's line as it keeps a parameter's list; a lambda's own lists of every other target are kept on its line in the same way (FMT-BREAK-027), so the line break behind them counts for nothing either. A comment or a directive in the gap cannot be crossed (FMT-BREAK-001), and a line break this phase keeps inside an attribute list is not joined, so either still leaves the parameter on several lines. RH5523 and RH5524 report a parameter's attribute list off the parameter's line and a second list of one target, and their fixes already give the one-line list; no rule reports the wrapped list (RH5102, RH5109; [P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — the parameter lists of a delegate, a record, a constructor, a method, and a local function, with the line break behind the attribute list of their first or a later parameter, behind the opening parenthesis, and with a blank line behind the attribute list:

```csharp
using System;

class A : Attribute;

delegate void Del([A]
    int a, int b);

record R([property: A]
    int Id, int Other);

class C
{
    public C([A]
        int a, int b)
    {
    }

    void P([A]
        ref int a, int b)
    {
    }

    void Q(int a, [A]
        int b)
    {
    }

    void S(
        [A]
        int a, int b)
    {
    }

    void U([A]

        int a, int b)
    {
    }

    void M()
    {
        void L([A]
            int a, int b)
        {
        }
    }
}
```

```csharp
using System;

class A : Attribute;

delegate void Del([A] int a, int b);

record R([property: A] int Id, int Other);

class C
{
    public C([A] int a, int b)
    {
    }

    void P([A] ref int a, int b)
    {
    }

    void Q(int a, [A] int b)
    {
    }

    void S([A] int a, int b)
    {
    }

    void U([A] int a, int b)
    {
    }

    void M()
    {
        void L([A] int a, int b)
        {
        }
    }
}
```

Example — a lambda's parameter list, and the argument lists and the index list around the lambda, at every depth:

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    int N(Func<int, int> f, int b)
    {
        return b;
    }

    int this[Func<int, int, int> f, int b] => b;

    void O(int y)
    {
        M(([A]
            int a) => a, y);
        M(z => N(([A]
            int a) => a, 1), y);
        Func<int, int, int> g = ([A]
            int a, int b) => a;
        var v = this[([A]
            int x, int z) => x, y];
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    int N(Func<int, int> f, int b)
    {
        return b;
    }

    int this[Func<int, int, int> f, int b] => b;

    void O(int y)
    {
        M(([A] int a) => a, y);
        M(z => N(([A] int a) => a, 1), y);

        Func<int, int, int> g = ([A] int a, int b) => a;
        var v = this[([A] int x, int z) => x, y];
    }
}
```

Example — a lambda's own `param:` or `typevar:` list, in front of its parameter list and in front of its return type, as the first and as a later argument, and an own list without a target or with `return:`, are all kept on the lambda's line (the input compiles with warning CS0657):

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    void N(int b, Func<int, int> f)
    {
    }

    void O(int y)
    {
        M([param: A]
            (int a) => a, y);
        M([typevar: A]
            (int a) => a, y);
        M([param: A]
            int (int a) => a, y);
        N(y, [param: A]
            (int a) => a);
        M([A]
            (int a) => a, y);
        M([return: A]
            (int a) => a, y);
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    void N(int b, Func<int, int> f)
    {
    }

    void O(int y)
    {
        M([param: A] (int a) => a, y);
        M([typevar: A] (int a) => a, y);
        M([param: A] int (int a) => a, y);
        N(y, [param: A] (int a) => a);
        M([A] (int a) => a, y);
        M([return: A] (int a) => a, y);
    }
}
```

Example — a line break between two attribute lists of one parameter, of one target that FMT-STRUCT-029 merges or of different targets, and a line break inside a list that the merge drops:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class D : Attribute;

record R([property: A]
    [B] int Id, int Other);

class C
{
    void P([A]
        [B] int x, int y)
    {
    }

    void Q([A] [B]
        int x, int y)
    {
    }

    void S([A,
        D] [B] int x, int y)
    {
    }

    void M(Func<int, int, int> f, int b)
    {
    }

    void N(int y)
    {
        M(([A]
            [B] int x, int z) => x, y);
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class D : Attribute;

record R([property: A] [B] int Id, int Other);

class C
{
    void P([A, B] int x, int y)
    {
    }

    void Q([A, B] int x, int y)
    {
    }

    void S([A, D, B] int x, int y)
    {
    }

    void M(Func<int, int, int> f, int b)
    {
    }

    void N(int y)
    {
        M(([A, B] int x, int z) => x, y);
    }
}
```

Example — the other side of the condition: a line break inside an attribute list, a comment in the gap, and a line break between two parameters keep one parameter per line:

```csharp
using System;

class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

class B : Attribute;

class C
{
    void P([A(1,
        2)] int a, int b)
    {
    }

    void Q([A,
        B] int a, int b)
    {
    }

    void R([A]
        int a,
        int b)
    {
    }

    void S([A] // c
        int a, int b)
    {
    }

    void T([A]
        /* c */ int a, int b)
    {
    }
}
```

```csharp
using System;

class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

class B : Attribute;

class C
{
    void P([A(1,
              2)] int a,
           int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    void R([A] int a,
           int b)
    {
    }

    void S([A] // c
           int a,
           int b)
    {
    }

    void T([A]
           /* c */ int a,
           int b)
    {
    }
}
```

### FMT-BREAK-075 — An `orderby` clause is on one line or one ordering per line

The orderings of an `orderby` clause MUST either all stand on the clause's line or each stand on a line of their own. Which of the two the clause gets is decided by its orderings and the gaps behind its commas alone, with line breaks counted as SHARED-BLANK-008 counts them:

- **Wrapped.** The clause is wrapped when one of its orderings spans several lines, or when a line break and a comment, a directive, or disabled text stand together in the gap between a comma and the ordering behind it, so that the line break stays (FMT-BREAK-001). A line break MUST then stand between every comma and the ordering behind it; where the gap has none, it goes in front of the ordering, behind a comment that stands behind the comma on its line. A gap that already has one is left as written, blank lines included (FMT-BREAK-030).
- **On one line.** In every other clause, the line breaks, and the blank lines with them, MUST be removed from every gap behind a comma, whatever the length of the line this gives. When a document is formatted and that line is longer than the maximum line length, the wrap by width puts every ordering on a line of its own, and this phase keeps the line breaks the wrap wrote (FMT-BREAK-088).

In both cases the line breaks in front of a comma MUST be removed, so that the comma stands at the end of the ordering in front of it. Behind an `ascending` or a `descending`, FMT-BREAK-048 joins that gap already.

The conditions, each with both sides:

- **An ordering spans several lines.** An ordering, its `ascending` or `descending` included, spans several lines when its last token ends on a later line of the text than the one its first token starts on, judged as this phase leaves the ordering, as for an element of an argument list (FMT-BREAK-013). A line break that a join of this phase removes inside it does not count (FMT-BREAK-063): `orderby -⏎y,⏎y + 2` becomes `orderby -y, y + 2`. One the phase keeps counts (`y⏎+ 1`), and so does one the phase writes, also in a clause written on one line, such as the block of a lambda or the branches of a nested conditional expression. In a part that the layout-only mode keeps, the phase writes none, so such an ordering stays on one line and does not wrap the clause, apart from the exception FMT-PIPE-035 (*Joins inside a part*) states. A line break inside a multi-line literal counts as well.
- **A comment, a directive, or disabled text keeps a line break behind a comma.** Both have to stand in the same gap. A comment behind a comma on the line of the ordering behind it keeps nothing: `orderby y, /* c */ -y` stays on one line, and `orderby y⏎, /* c */ -y` becomes that line. A documentation comment there documents nothing and is a comment like any other (FMT-DOC-014), so `orderby y, /** c */ -y` stays on one line as well. A line break with none of them in its gap is removed. In front of a comma on a later line, none of them can stand: the formatter refuses the input (FMT-UNSUP-009).
- **The clause's own orderings.** In a query nested inside an ordering, an `orderby` clause is decided on its own; whether it is wrapped reaches the outer clause only through the lines the ordering that holds it spans.

The first ordering stands on the line of the `orderby` (FMT-BREAK-048), and the later orderings of a wrapped clause align under it (FMT-INDENT-041). A join writes the minimal separator (FMT-BREAK-031), and FMT-SPACE spaces the comma.

Why: The orderings of a clause are a short list, and a line break between two of them left the later one on a continuation line that related it to nothing. The maintainer chose to join it on whichever side of the comma it stands, as any other short list, and whatever the length of the line, since no join of this phase looks at a length; a line that is too long is wrapped afterwards (FMT-BREAK-088). Where an ordering spans several lines, an ordering joined behind its last line is easy to miss, and where a comment or a directive keeps one ordering on a line of its own, the clause cannot be one line; for both, the maintainer chose the layout of a multi-line argument list, one per line (FMT-BREAK-012). Unlike an argument list, a clause whose orderings each fit on one line is not wrapped by a line break its author wrote between two of them.

Example — a line break behind a comma, in front of one, and on both sides is joined, blank lines included, and a comment that shares the line with both orderings changes nothing:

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

Example — an ordering that spans several lines puts every ordering on a line of its own, also in a clause written on one line:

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

Example — a comment or a directive that keeps a line break behind a comma puts every ordering on a line of its own; the comment behind a comma stays behind it. The clause of `b` is shown as parsed in a build that does not define `DEBUG`:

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

Example — a `/** */` comment behind a comma wraps nothing, whether the comma ends or starts its line:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y, /** c */ -y, y + 2
                select y;
        var r = from y in xs
                orderby y
                        , /** c */ -y
                select y;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y, /** c */ -y, y + 2
                select y;
        var r = from y in xs
                orderby y, /** c */ -y
                select y;
    }
}
```

Example — orderings with several calls are joined like any other; the joined line has 141 characters, within the maximum line length of 150, and FMT-BREAK-088 shows a clause over the maximum:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y ascending,
                xs.Where(z => z > y).OrderBy(z => z).Count(),
                xs.Where(z => z < y).Select(z => z - y).Count() descending
                select y;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var q = from y in xs
                orderby y ascending, xs.Where(z => z > y).OrderBy(z => z).Count(), xs.Where(z => z < y).Select(z => z - y).Count() descending
                select y;
    }
}
```

Example — a query inside an argument is laid out alike: the orderings are joined, and every clause starts its own line (FMT-BREAK-104), which gives the list one argument per line (FMT-BREAK-013):

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        N(1, from y in xs orderby y,
             -y select y);
    }

    void N(int a, object b)
    {
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        N(1,
          from y in xs
          orderby y, -y
          select y);
    }

    void N(int a, object b)
    {
    }
}
```

### FMT-BREAK-108 — An element that spans several lines gives every element of its array initializer a line of its own

When an element of an array initializer, as FMT-BREAK-046 names them, spans several lines, every element of that initializer MUST start its own line: where no line break stands in the gap between an element and the element in front of it, the formatter writes one behind the comma. Where no element spans several lines, this requirement writes no line break, and the initializer keeps the author's rows (FMT-BREAK-021). The conditions, each with both sides:

- **An element that spans several lines.** An element spans several lines when a line break stands in the text from the start of its first token to the end of its last one, in the trivia between its tokens or inside one of them, on the lines the other requirements of this phase leave inside it; a line terminator counts as in FMT-BREAK-046. Neither the kind of the element nor who wrote the line break decides anything. So `new X { A = 1 }` spans several lines also when it is written on one (FMT-BREAK-021), as do a lambda with a block, a switch expression, a query, and a larger element around one of them; and so do a call with a wrap this phase keeps, a verbatim string with a line break in it, and a row or an inner array creation that is not on one line. An element whose line breaks a join of this phase removes does not (FMT-BREAK-063): `1, (int)⏎k, 3` stays on one line.
- **Inside the element, not next to it.** A line break between two elements, which a `//` comment, a directive, or disabled text can need as well, is in no element: `1, 2, // c⏎3, 4` keeps its rows. Disabled text is no element, so an object creation in it gives no other element a line, and the elements in it stay as written when one outside it does.
- **Each initializer on its own.** A row and an inner array creation are elements of the initializer around them and have elements of their own, which their own lines decide: an array with the row `{ 1, 2,⏎3 }` gives every row its line, and the row itself keeps `1, 2,`.
- **A comment keeps its line.** A comment in a gap without a line break stays on the line of the comma, and the element behind it starts the line below it, as in a collection initializer: of `1, /* c */ 2`, `2` goes to the next line. An element behind a comment that starts its line already stands behind a line break, so the two stay together. Only the opening brace of a row that spans several lines goes to the line below such a comment (FMT-BREAK-046). A comment between an element and its comma is not inside the element and stays there, and the comma ends the line.
- **In a part a code fix keeps.** In the layout-only mode, an element that is a part counts with the line breaks its code has once the joins are made; one the phase would only write, which the part does not get, does not count (FMT-PIPE-035).

No line break is written where FMT-BREAK-044 forbids it, and in a `for` header and a tuple the line breaks are those FMT-BREAK-099 and FMT-BREAK-100 leave, with this requirement deciding the elements of an array there too.

Why: An element behind the last line of another one is easy to miss, whatever the first one is, and it starts in a column that depends on where that line ends. The maintainer decided that every kind of element counts, and that one such element gives every element of its array a line: a collection initializer, a collection expression, and an argument list already do so (FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-013), and rows such as `1, 2,` read as a table only while nothing breaks them up. An array whose elements each stand on one line keeps its rows, since it is often a long list of literal data. The element is judged on the lines the other requirements leave, so the first pass gives the final layout (FMT-PIPE-004). A comment that starts the line of an element usually labels it, so the two are not separated. No rule reports elements that share a line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — elements that span several lines, because of what this phase lays out, a wrap it keeps, or a string; in `e` and `f` no element does, since the line break behind the cast is joined:

```csharp
class X
{
    public int A { get; set; }

    public static int Make(int a, int b)
    {
        return a + b;
    }
}

class C
{
    void M(int k, bool b)
    {
        var a = new[] { new X { A = 1 }, new X { A = 2 } };
        var c = new[] { k switch { 1 => 2, _ => 3 }, 4 };
        var d = new[] { X.Make(1,
                               2), X.Make(3, 4) };
        var g = new[] { @"one
two", "three" };
        var e = new[] { 1, (int)
            k, 3 };
        var f = new[]
                {
                    1, 2,
                    3, 4
                };
    }
}
```

```csharp
class X
{
    public int A { get; set; }

    public static int Make(int a, int b)
    {
        return a + b;
    }
}

class C
{
    void M(int k, bool b)
    {
        var a = new[]
                {
                    new X
                    {
                        A = 1
                    },
                    new X
                    {
                        A = 2
                    }
                };
        var c = new[]
                {
                    k switch
                    {
                        1 => 2,
                        _ => 3
                    },
                    4
                };
        var d = new[]
                {
                    X.Make(1,
                           2),
                    X.Make(3, 4)
                };
        var g = new[]
                {
                    @"one
two",
                    "three"
                };
        var e = new[] { 1, (int)k, 3 };
        var f = new[]
                {
                    1, 2,
                    3, 4
                };
    }
}
```

Example — the other elements of such an array, a multi-dimensional array with a row over several lines, a row that keeps its own elements' rows, and arrays inside arrays:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    void M(int k)
    {
        var a = new object[] { 1, 2,
                               3, new X { A = 1 }, 4, 5 };
        int[,] b = { { 1,
                       2 }, { 3, 4 }, { 5, 6 } };
        int[,] c = { { 1, 2,
                       3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        var d = new[] { new[] { new X { A = 1 } }, new[] { new X(), new X() } };
        var e = (k, new[] { new X { A = 1 }, new X(), new X() });
    }
}
```

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    void M(int k)
    {
        var a = new object[]
                {
                    1,
                    2,
                    3,
                    new X
                    {
                        A = 1
                    },
                    4,
                    5
                };
        int[,] b = {
                       {
                           1,
                           2
                       },
                       { 3, 4 },
                       { 5, 6 }
                   };
        int[,] c = {
                       {
                           1, 2,
                           3
                       },
                       { 4, 5, 6 },
                       { 7, 8, 9 }
                   };
        var d = new[]
                {
                    new[]
                    {
                        new X
                        {
                            A = 1
                        }
                    },
                    new[] { new X(), new X() }
                };
        var e = (k,
                 new[]
                 {
                     new X
                     {
                         A = 1
                     },
                     new X(),
                     new X()
                 });
    }
}
```

Example — comments and inactive code; in `c` the only element over several lines is inactive, and in `d` the comment stands between the elements:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    void M()
    {
        var a = new object[] { 1, /* name */ "a", new X { A = 1 } /* one */, 2, // two
                               /* three */ 3 };
        int[,] r = { { 1,
                       2 },
                     /* second */ { 3, 4 }, { 5, 6 } };
        var b = new object[]
                {
                    new X { A = 1 }, 2,
#if DEBUG
                    3, 4,
#endif
                    5, 6
                };
        var c = new object[]
                {
                    1, 2,
#if DEBUG
                    new X { A = 1 },
#endif
                    5, 6
                };
        var d = new[]
                {
                    1, 2, // c
                    3, 4
                };
    }
}
```

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    void M()
    {
        var a = new object[]
                {
                    1, /* name */
                    "a",
                    new X
                    {
                        A = 1
                    } /* one */,
                    2, // two
                    /* three */ 3
                };
        int[,] r = {
                       {
                           1,
                           2
                       },
                       /* second */ { 3, 4 },
                       { 5, 6 }
                   };
        var b = new object[]
                {
                    new X
                    {
                        A = 1
                    },
                    2,
#if DEBUG
                    3, 4,
#endif
                    5,
                    6
                };
        var c = new object[]
                {
                    1, 2,
#if DEBUG
                    new X { A = 1 },
#endif
                    5, 6
                };
        var d = new[]
                {
                    1, 2, // c
                    3, 4
                };
    }
}
```
