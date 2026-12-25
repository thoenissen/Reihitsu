# Shared — Comment placement

| | |
|---|---|
| ID prefix | SHARED-COMMENT |
| Status | Active |
| Code owners | `CommentPositionAnalyzerBase`, `CommentRegionAnalyzerBase`, `CommentPositionUtilities`, `CommentLineUtilities`, `DocumentingCommentUtilities`, `FluentChainAnalysisHelper`, `ConstructDelimiterUtilities` |
| Uses | SHARED-BLANK-002, SHARED-CHAIN-004, FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-103, FMT-DOC-003, FMT-DOC-014 |

This spec covers the rules that report a comment placed in a position inside a declaration or a statement: which comments they check, where the diagnostic is, and, for the rules that report every comment inside a delimited region such as an argument list or a statement header, which gaps of the region count and which comment positions inside it stay valid. Each rule that uses this spec states the positions it reports, or the regions it checks, and any exception of its own.

It also states, for the rules that list them under `Uses`, which comments are ordinary comments, every kind alike (SHARED-COMMENT-001) — the formatter reads the same statement of which comments document a declaration —, how a rule that checks where a line starts treats a line that starts with a comment (SHARED-COMMENT-011), and, for these rules and the formatter alike, which line a comment that spans several lines belongs to (SHARED-COMMENT-012). For the rules, the code fixes, and the shared specs that list it under `Uses`, it states which line a `///` or `/** */` comment behind code belongs to (SHARED-COMMENT-013).

## Non-goals

- Which positions or regions a rule checks, and its own exceptions — each rule's spec.
- A comment before the first member access of a wrapped chain — RH5048 and SHARED-CHAIN.
- Comments next to a token the parser inserted for a syntax error.
- Moving a comment. The rules that report a comment in a position have no code fix; only the author can decide what a comment refers to.

## Requirements

### SHARED-COMMENT-001 — Only ordinary comments are checked, every kind alike

A rule MUST check only ordinary comments, and MUST treat every kind of them alike: a `//` comment, a `/* */` comment, and a `///` or `/** */` comment that documents nothing. It MUST NOT report a documentation comment that documents a declaration. A `///` or `/** */` comment documents a declaration exactly when the compiler reads it as that declaration's documentation and does not report it as misplaced (CS1587). The compiler reads documentation only in front of a type, a delegate, a member, or an enum member, ahead of the declaration's attribute lists and modifiers; a `///` or `/** */` comment anywhere else documents nothing — behind an attribute list, inside an argument list or a statement, in front of a namespace, an accessor, a parameter, a local function, or a statement, or behind the last member of a type. In front of a declaration that takes documentation, a `///` or `/** */` comment also documents nothing when a later `///` or `/** */` comment follows it in the same leading trivia and an ordinary comment or a preprocessor directive stands between the two: only the comments from the later one on document the declaration. A blank line alone between two documentation comments does not detach the earlier one, and neither do ordinary comments that only follow it.

A comment is a `///` or `/** */` comment exactly when the compiler reads it as one while it parses documentation comments. The verdict MUST NOT depend on whether the compiler parses them: when it does not, a comment counts as what the compiler would read it as if it did, and it documents a declaration exactly where it would then. The text of a comment gives this verdict: a `///` comment starts with exactly three slashes, and a `/** */` comment starts with `/**`, with neither a `*` nor a `/` behind it. So the empty comment `/**/` and a comment that starts with `/***`, `/***/` included, are `/* */` comments: each is an ordinary comment wherever it stands, also in front of a declaration, and between two documentation comments it detaches the earlier one like any other ordinary comment.

Wherever a rule distinguishes a line that holds only a comment from a line that holds code, a line holding only a `/* */` comment MUST count like a line holding only a `//` comment.

Why: A documentation comment belongs to the declaration it documents; it is not a remark on the code around it. A `///` or `/** */` comment that documents nothing belongs to no declaration — the compiler discards it — so it is a remark like any other comment, however its delimiters are written. Whether the compiler parses documentation comments is a project setting; the same source must not change its diagnostics with it. The compiler never reads a comment that starts with `/***`, such as a banner, as documentation, so it documents nothing, and a verdict that took it for documentation would disagree with the documentation the declaration has. A line that holds only a comment reads as a comment line whichever delimiters the comment uses.

Example — RH5033, which reports the empty block comment because `/**/` is not a `/** */` comment:

```csharp
using System;

class C
{
    [Obsolete]
    {|RH5033:/**/|}
    void M()
    {
    }
}
```

With documentation comments not parsed (`DocumentationMode.None`), RH5033 reports the same comment, and it reports `//// note` in the same position, because it starts with four slashes.

Example — RH5034, where both documentation comments document `M`:

```csharp
class C
{
    /// <summary>M</summary>
    /** <remarks>M</remarks> */
    void M()
    {
    }
}
```

is not reported, whether or not documentation comments are parsed.

Example — RH5034, where `// note` separates `/// a` from the later documentation comment `/// b`, so `/// a` documents nothing:

```csharp
class C
{
    /// a
    // note
    /// b
    void N()
    {
    }
}
```

is not reported, whether or not documentation comments are parsed: `/// a` and `// note` are ordinary comments in front of the documentation comment of `N`, which RH5034 does not report.

Example — RH5034, where a comment that starts with `/***` is an ordinary comment behind the documentation of `M`:

```csharp
class C
{
    /// <summary>M</summary>
    {|RH5034:/*** note ***/|}
    void M()
    {
    }
}
```

is reported, whether or not documentation comments are parsed.

### SHARED-COMMENT-002 — A comment inside a preprocessor directive is not checked

A rule MUST NOT report a comment that is part of a preprocessor directive line, such as the comment behind `#if DEBUG`.

Why: The comment belongs to the directive, not to the code around it, and a directive cannot be moved out of the position it controls.

Example — RH5033:

```csharp
using System;

class C
{
    [Obsolete]
#if DEBUG // note
#endif
    void M()
    {
    }
}
```

is not reported.

### SHARED-COMMENT-003 — Each comment is reported on its own

A rule MUST report one diagnostic for each comment in a position it reports, located on that comment, whether the comment stands on a line of its own or shares a line with code. Two comments in the same gap MUST be reported separately. A comment in a position that several rules report MUST be reported by each of them, each rule deciding on its own.

Each line of a `///` comment that documents nothing (SHARED-COMMENT-001) is a comment of its own: a run of consecutive `///` lines in a position the rule reports MUST be reported with one diagnostic per line, whether or not documentation comments are parsed. A diagnostic on a `///` line MUST start at that line's `///` and end at the end of that line's text. A diagnostic on a `/** */` comment MUST start at its `/**` and end at the end of the comment's text on its last line, also when the comment spans several lines. Neither diagnostic includes the line break behind the text.

Why: Each comment has to be moved on its own, and the author may want to move one and delete the other. A comment behind code on the same line is just as misplaced as one on its own line. A comment inside, say, an argument list that is itself inside a statement header splits both constructs. A `///` line that documents nothing is an ordinary comment that ends with its line, like a `//` line, and the number of diagnostics must not change with the project setting that decides whether documentation comments are parsed. The `///` or `/**` is where the comment starts, and the line break behind a `///` comment belongs to the line, not to the comment's text.

Example — RH5038:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N()
    {
        M(1, {|RH5038:// first|}
          {|RH5038:/* second */|} 2);
    }
}
```

Example — RH5038 and RH5039, which both report the comment:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N()
    {
        if (M(
            {|RH5038:// value|}
            1) > 0)
        {
        }
    }
}
```

RH5039 reports the same comment, because the argument list is part of the `if` header.

Example — RH5038, whose diagnostics on a `///` and a `/** */` comment cover the comment's text from its `///` or `/**` on, and not the line break behind it:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N()
    {
        M(
            {|RH5038:/// first value|}
            1,
            {|RH5038:/** second value */|}
            2);
    }
}
```

Example — RH5038, which reports each line of a run of `///` lines that documents nothing on its own, and a `/** */` comment that spans two lines once:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N()
    {
        M(
            {|RH5038:/// first|}
            {|RH5038:/// second|}
            1,
            {|RH5038:/** third
                fourth */|}
            2);
    }
}
```

The diagnostics are the same whether or not documentation comments are parsed.

### SHARED-COMMENT-004 — A comment inside a region is reported

A rule that checks a region MUST report a comment when the token before the comment is the region's first token or a later one, and the token after the comment is the region's last token or an earlier one, except where SHARED-COMMENT-006, SHARED-COMMENT-008, or SHARED-COMMENT-009 keeps the comment valid. A comment before the region's first token or after its last token MUST NOT be reported, unless the rule's own spec reports it.

Why: A comment inside a single construct leaves it unclear which part of the construct it describes, and it splits the construct across lines, so its layout can no longer be kept consistent. A comment in front of or behind the construct describes the construct as a whole.

Example — RH5038, whose region is an argument list from its opening to its closing parenthesis:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N()
    {
        M(
            {|RH5038:// first|}
            1,
            2
            {|RH5038:// last|}
            );
        M
            // before the list
            (1)
            // after the list
            ;
    }
}
```

### SHARED-COMMENT-005 — A gap at a region boundary or before an element belongs to the region

The gap directly before one of the region's own tokens — such as its delimiters, its keywords, and the separators between its elements — and the gap directly before the first token of one of its elements MUST belong to the region, even when the element starts with a construct that lays out its own lines (SHARED-COMMENT-006).

Why: A comment in front of an element or a separator stands between the elements of the region itself, not inside a nested construct, so it splits the region like any other comment there.

Example — RH5038:

```csharp
class C
{
    int M(params object[] values) => 0;

    void N(object o)
    {
        M(
            {|RH5038:// values|}
            new { First = 1 });
        M(1,
            {|RH5038:// classify|}
            o switch
            {
                _ => 1
            });
        M(
            {|RH5038:// items|}
            [1]);
        M(new { First = 1 }
            {|RH5038:// separator|}
            , 2);
    }
}
```

### SHARED-COMMENT-006 — A comment between the delimiters of a nested construct belongs to that construct

A comment in any other gap inside a region MUST NOT be reported when it stands inside a construct, nested in the region, that lays out the lines of its own content. A comment stands inside such a construct when the token before the comment is the construct's opening delimiter or a later token, and the token after the comment is its closing delimiter or an earlier one. Where the comment stands between the delimiters does not matter: in front of an element, an arm, or a statement, inside one, in front of the opening delimiter of an inner construct, or directly in front of the closing delimiter. These constructs, and their delimiters, are:

- a block, another brace-delimited body, or an accessor list — its `{` and `}`;
- an anonymous object, and the initializer of an object creation, a collection, an array, or a `with` expression — its `{` and `}`;
- a switch expression — the `{` and `}` around its arms;
- the property clause of a pattern — its `{` and `}` — and the positional clause of a pattern — its `(` and `)` —, each a construct of its own;
- a list pattern — its `[` and `]` — and a parenthesized pattern — its `(` and `)`;
- a collection expression — its `[` and `]`;
- an interpolation — its `{` and `}`.

A query has no delimiters: a comment stands inside it when the token after the comment is a token of the query's clauses behind its first `from` clause.

A comment in front of the opening delimiter of such a construct, or behind its closing delimiter, does not stand inside that construct, so SHARED-COMMENT-004 reports it unless another construct around the comment, SHARED-COMMENT-008, or SHARED-COMMENT-009 keeps it valid. That holds for every token in front of the opening delimiter, whether or not it belongs to the construct's syntax: the `new` of an anonymous object, the expression a switch expression switches on and its `switch` keyword, the type in front of a pattern's clause, and the `=>` in front of a lambda's block.

The region that decides is the innermost region of the rule whose gap contains the comment, so a comment inside a region nested in such a construct is reported for that nested region.

Why: A nested construct lays out the lines between its delimiters on its own terms; a comment above a statement of a lambda block or behind the last member of an initializer describes the code there, not the region around it. The code in front of the opening delimiter is an ordinary part of the element, so a comment there splits the element like a comment in front of any other operand. The clauses of a query stand on lines of their own as the arms of a switch expression do. A lambda's expression body, a type test, or an operand of an operator lays out no lines of its own.

Example — RH5038, where every comment between a construct's delimiters is not reported:

```csharp
using System;
using System.Linq;

class C
{
    int M(params object[] values) => 0;

    void N(object o, int[] items, int[][] jagged)
    {
        M((Func<int>)(() =>
        {
            // explanation
            return M(
                {|RH5038:// inner|}
                1);
        }));
        M((Func<int>)(() =>
        {
            return items
                // inside a statement
                .Length;
            // end of the block
        }));
        M(new
            {
                // first
                First = 1,
                Second = new
                    // in front of an inner construct
                    {
                        Third = 1
                    }
                // end of the object
            });
        M(o switch
            {
                // text
                string => 1,
                _ => 2
            });
        M(o is string
            {
                // one character
                Length: 1
            });
        M(from item in items
            // only positive
            where
                // inside a clause
                item > 0
            select item);
        M(from item
            {|RH5038:// source|}
            in items
            select item);
        M(items ?? [
            // first
            1]);
        M(jagged ?? [
            // inner
            [1]]);
    }
}
```

Example — RH5038, where every comment in front of an opening delimiter, or behind a closing one, is reported:

```csharp
using System;

record Point(int X, int Y);

class D
{
    public int A;
}

class C
{
    int M(params object[] values) => 0;

    void N(object o, int[] items, D d)
    {
        M(o ??
            {|RH5038:// object|}
            new { First = 1 });
        M(new
            {|RH5038:// members|}
            { First = 1 });
        M(new D
            {|RH5038:// members|}
            { A = 1 });
        M(new[]
            {|RH5038:// numbers|}
            { 1 });
        M(o
            {|RH5038:// classify|}
            switch
            {|RH5038:// arms|}
            { _ => 1 });
        M(1, items
            {|RH5038:// count|}
            .Length switch { _ => 1 });
        M(o is
            {|RH5038:// type|}
            string
            {|RH5038:// members|}
            { Length: 1 }
            {|RH5038:// name|}
            text);
        M(o is Point
            {|RH5038:// positions|}
            (1, 2)
            {|RH5038:// members|}
            { X: 1 });
        M(items is
            {|RH5038:// list|}
            [1]);
        M(o is
            {|RH5038:// numbers|}
            (int or long));
        M((Func<int>)(() =>
            {|RH5038:// block|}
            {
                return 1;
            }));
        M(items ??
            {|RH5038:// fallback|}
            [1]);
        M((Func<int, int>)(value =>
            {|RH5038:// projection|}
            value));
    }
}
```

### SHARED-COMMENT-007 — What counts as a binary operator

A token MUST count as a binary operator exactly when it is the operator of a binary expression and neither `is` nor `as`: an arithmetic, shift, relational, equality, bitwise, logical, or null-coalescing operator. An `is` and an `as` MUST NOT count in any form, whatever stands behind them — a type, a name that denotes a constant, such as an enum member, `null`, another constant, or a pattern. The operators inside a pattern, such as `and`, `or`, `not`, and `>`, and the `..` of a range MUST NOT count either.

Why: A binary expression joins two operands, and a wrapped one breaks before its operator, so the operator starts the line of the operand it introduces. An `is` or an `as` introduces no second operand: it tests or converts the operand in front of it, so a comment next to it splits that one operand. One verdict for every form of `is` also needs nothing but the syntax, which does not tell a type from a constant behind it. A pattern is not an operand, so its operators are not wrapped this way.

Example — RH5038, where a comment directly before a binary operator is not reported (SHARED-COMMENT-008):

```csharp
enum Color
{
    Red
}

class C
{
    int M(params object[] values) => 0;

    void N(object o, int x)
    {
        M(x
            // shifted
            << 2);
        M(o
            // fallback
            ?? x);
        M(o
            {|RH5038:// text check|}
            is string);
        M(o
            {|RH5038:// red|}
            is Color.Red);
        M(o
            {|RH5038:// null check|}
            is null);
        M(o
            {|RH5038:// conversion|}
            as string);
        M(o is int
            {|RH5038:// or long|}
            or long);
        M(x
            {|RH5038:// end|}
            ..2);
    }
}
```

### SHARED-COMMENT-008 — Inside a region, a comment before a binary operator stays valid

A rule that checks a region MUST NOT report a comment directly before a binary operator, as SHARED-COMMENT-007 defines it. A comment directly after a binary operator is not kept valid by this requirement; SHARED-COMMENT-004 and SHARED-COMMENT-006 decide it like any other comment of the region.

Why: A wrapped binary expression starts each continuation line with its operator, so a comment above that line describes the operand that follows it, the same way a comment above a statement describes the statement.

Example — RH5039, whose region is a statement header:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a
            // why b
            && b)
        {
        }

        if (a &&
            {|RH5039:// why b|}
            b)
        {
        }
    }
}
```

### SHARED-COMMENT-009 — Inside a region, a comment before an anchored link of a chain stays valid

A rule that checks a region MUST NOT report a comment directly before a link of a member-access chain when at least one other link of the same chain stands in front of the comment. That earlier link is the chain's anchor, whether or not it is a call. For this requirement:

- A link is a member access or a member binding together with its operator `.`, `?.`, `!.`, `!?.`, or `->`. The comment is directly before the link when it stands before the first character of the operator: the `.`, the `?` of `?.`, the `!` of `!.` and `!?.`, or the `-` of `->`.
- The dots of a dotted name are link operators where the name is, or starts, an expression that stands in no pattern, such as an argument or the receiver of a call: in `System.Math.Abs(1)`, `System` is the root and `.Math` the first link, whether a name denotes a namespace, a type, or a value. They are none where the syntax takes only a type, such as behind `new`, in `typeof`, in a cast, or in a type argument, and none anywhere in what an `is` tests for or in any other pattern: directly behind `is`, behind `not`, `and`, or `or`, behind the operator of a relational pattern, and inside an expression of the pattern. In a pattern it does not matter whether the syntax tree holds the name as a type or as a member access. The `::` behind an alias is no link operator: `global::System` is a root.
- An argument list and an element access, plain (`[0]`) or conditional (`?[0]`), belong to the element in front of them and are not links, and neither is a null-forgiving `!` that no link operator contains.
- A postfix `++` or `--` is an operator and not a link. The chain goes on behind it, so a link in front of it still anchors a link behind it.
- A chain starts at its root, the expression in front of its first link that is itself no member access, no argument list, no element access, and no postfix operator, such as a name, `this`, an object creation, or an expression in parentheses. A link inside the root, inside an argument, or inside an index belongs to another chain and anchors nothing here.

A comment between the root and the first link, a comment directly before an argument list, an element access, a null-forgiving `!` that no link operator contains, or a postfix `++` or `--`, a comment between two tokens of a link operator, and a comment between the operator and the member name are not kept valid by this requirement; SHARED-COMMENT-004 and SHARED-COMMENT-006 decide them like any other comment of the region.

Why: A wrapped chain aligns its links with the anchor on the first line, so a comment above a later link's line describes that link and leaves the anchor in place. A comment in front of the first link separates the receiver from the anchor and destroys the chain's layout. An element access or a postfix operator is part of the element before it, so a comment in front of it splits that element. Whether a name in an expression denotes a namespace, a type, or a value is not visible in the syntax, so its dots count alike; a name where only a type can stand is one name and no chain. In a pattern, whether a name denotes a type or a constant cannot be seen either, and the syntax tree holds the name behind `is` as a type and the same name behind `not` or `or` as a member access, so a dotted name in a pattern is one name everywhere, and a comment in it gets one verdict.

Example — RH5038:

```csharp
#nullable enable
using System.Linq;

class P
{
    public int Q;

    public P? Next;

    public P B() => this;
}

class C
{
    int M(params object?[] values) => 0;

    void N(int[] items, P p)
    {
        M(items
            {|RH5038:// only positive|}
            .Where(value => value > 0)
            // materialize
            .ToList()
            // size
            .Count);
        M(p.Next
           // next
           ?.Next);
        M(p.Next
           // next
           !.B());
        M(p.Next
           // next
           !?.B());
        M(p.Next!
            {|RH5038:// inside the operator|}
            .B());
        M(items.Where(value => value > 0).ToArray()
            {|RH5038:// first|}
            [0]);
        M(items?.ToArray()
            {|RH5038:// first|}
            ?[0]);
        M(items?[0]
            {|RH5038:// text|}
            .ToString());
        M(items.ToArray()[0]
               // text
               .ToString());
        M(p.B().Q
            {|RH5038:// increment|}
            ++.ToString());
        M(p.B().Q++
           // text
           .ToString());
        M((p.B())
            {|RH5038:// next|}
            .Next);
    }
}
```

Example — RH5038, for dotted names:

```csharp
namespace Shapes
{
    enum Color
    {
        Red
    }
}

class C
{
    int M(params object[] values) => 0;

    void N(object o, int x)
    {
        M(System.Math
                // absolute
                .Abs(x));
        M(System
            {|RH5038:// first|}
            .Math.Abs(x));
        M(global::System.Math
                        // absolute
                        .Abs(x));
        M(global::System
            {|RH5038:// first|}
            .Math.Abs(x));
        M(new System.Text
            {|RH5038:// type|}
            .StringBuilder());
        M(typeof(System.Text
            {|RH5038:// type|}
            .StringBuilder));
        M(Shapes.Color
                // argument
                .Red);
        M(o is Shapes.Color
            {|RH5038:// after is|}
            .Red);
        M(o is not Shapes.Color
            {|RH5038:// after not|}
            .Red);
        M(o is null or Shapes.Color
            {|RH5038:// after or|}
            .Red);
        M(x is > System.Int32
            {|RH5038:// after an operator|}
            .MinValue);
    }
}
```

Example — RH5038, for links written with `->`:

```csharp
unsafe struct S
{
    public S* A() => null;

    public S* B() => null;
}

unsafe class C
{
    int M(S* value) => 0;

    void N(S* p)
    {
        M(p
            {|RH5038:// first|}
            ->A());
        M(p->A()
           // second
           ->B());
    }
}
```

### SHARED-COMMENT-010 — What a statement header is

The header of an `if`, `while`, `for`, `foreach`, `using`, `lock`, or `fixed` statement MUST run from the statement keyword — or from the `await` keyword of an `await foreach` or `await using` statement — to the closing parenthesis, and the statement's embedded statement MUST count as its body. A `foreach` statement that deconstructs its element counts too. Other statements and clauses MUST NOT count as having a header, such as a `switch` statement, a `catch` clause, the `while` of a `do` statement, `else`, `try`, `finally`, `checked`, and `unchecked`.

Why: These statements put a condition, a loop declaration, or a resource between a keyword and an embedded statement, and that pair reads as one line of thought. The other statements either have no header, or follow it with something other than an embedded statement, such as the sections of a `switch` or the block of a `catch`.

Example — RH5039, which checks the header, and RH5036, which checks the gap between header and body:

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;

class C
{
    async Task M(bool a, IAsyncEnumerable<int> values, (int, int)[] pairs)
    {
        await {|RH5039:/* each */|} foreach (var value in values) {|RH5036:// body|}
        {
        }

        foreach (var (first, second) in pairs) {|RH5036:// body|}
        {
        }

        switch (/* value */ a) // body
        {
            default:
                break;
        }
    }
}
```

The comments of the `switch` statement are not reported.

### SHARED-COMMENT-011 — A line that starts with a comment is not judged by the token behind it

A rule that checks where a line starts — whether a token starts its line, or in which column a line starts — MUST take a comment of any kind that starts its line (SHARED-BLANK-002) as the first element of that line. When such a comment stands where the rule asks the line to start, the first token behind it on the comment's first line MUST NOT be reported for its position: neither for not starting its line nor for its column. Only that first token is exempt; a later token on the same line is judged by the rule's own requirements. When the comment stands anywhere else, the line is out of place, and the rule MUST report it as it reports a line whose first token stands where the comment stands, whatever column the token behind the comment reaches; the diagnostic is located where the rule's own requirements locate it. A requirement that keeps the rule from reporting because a comment stands in that place still applies: under SHARED-CHAIN-004, RH5112 does not report a chain whose first link stands behind a comment that starts the link's line. A comment that does not start its line, such as one behind code on the line above, does not make the line start with a comment.

Why: A rule that checks where a line starts judges the line's first element, and a comment there is the line's first element as much as a token would be. So a comment in the right place keeps the line in place, and a comment in the wrong place puts the line out of place, wherever the token behind it lands. Whether the comment may stand there at all is for the rules that report comments to decide, not for the rule that places the line. A requirement that exempts a comment in that place has already made that decision: the comment, not the line, is what the author has to move, and another rule reports it.

Example — RH5201 and RH5204:

```csharp
using System.Linq;

class C
{
    /* a */   private int _a;

    /** <summary>B</summary> */   private int _b;

    object N(int[] items)
    {
        var list = items.Where(x => x > 0)
                        /* all */   .ToList();

        return list;
    }
}
```

is not reported, whether or not documentation comments are parsed. A comment that starts its line in another column than the one the line belongs in puts the line out of place, so RH5204 reports both lines below, also the second, where `private` happens to stand in the member column:

```csharp
class C
{
      /* a */ {|RH5204:private|} int _a;
/**/{|RH5204:private|} int _b;
}
```

A comment between the root and the first link of a chain keeps RH5112 from reporting the chain (SHARED-CHAIN-004), also when that comment starts the link's line, where RH5112 asks no line to start, so

```csharp
class C
{
    string M(string s)
    {
        var x = s
/* c */ .Trim();

        return x;
    }
}
```

is not reported by RH5112. A later token on the comment's line is not the token behind the comment, so RH5201 and RH5303 still report it:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    object N(int[] items)
    {
        var list = items.Where(x => x > 0)
                        /* all */ .Select(x => x){|RH5201:.|}ToList();

        var values = new List<int>()
                     {
                         /* a */ 1, {|RH5303:2|}
                     };

        return list;
    }
}
```

A comment that does not start the argument's line — behind code on the line above, or on a line of its own above it — leaves the argument to RH5203:

```csharp
class C
{
    void N()
    {
        P(1, /* one */
            {|RH5203:2|});
        P(1,
          // two
            {|RH5203:2|});
    }

    void P(params int[] values)
    {
    }
}
```

### SHARED-COMMENT-012 — A comment that spans several lines belongs to the line it starts on

A delimited comment — `/* */` or `/** */` — whose closing `*/` stands on a later line than its opening MUST belong to the line on which it starts. The first token behind the closing `*/` on the comment's last line MUST NOT count as starting a line, whatever stands in front of the comment:

- where a requirement of the formatter asks that token to start its own line, the formatter MUST break the line in front of the token. A statement, a switch section, a switch label, and the opening brace of a block that is the first statement of a switch section are the exceptions: whether the formatter breaks the line in front of one of them behind the closing `*/` or leaves it there is stated by FMT-BREAK-006 for a statement, by FMT-BREAK-033 and FMT-BREAK-034 for a section and a label, and by FMT-BREAK-103 for that brace;
- a rule that checks where a line starts — whether a token starts its line, or in which column a line starts — MUST NOT take the comment's last line for a line of its own. When the token would start its line if the comment were not there, because only whitespace stands between the line break in front of the comment and the comment, and between the comment and the token, and the token is one the rule judges where it starts a line, such as an argument of a wrapped argument list for RH5203, the rule MUST report the token, whatever column it reaches, because the token does not start its line; the diagnostic is located where the rule's own requirements locate it. A token that stands behind code on the comment's first line is judged as the rule judges a token behind code on its line.

A delimited comment that starts and ends on the token's line is not covered; it is the line's first element when it starts its line, as SHARED-COMMENT-011 specifies. A `///` comment ends with its line, so a token on the next line starts that line. This requirement states for tokens what SHARED-BLANK-002 states for trivia behind such a comment.

Why: The author writes a comment that spans several lines as part of the line it starts on, and its last line continues that line rather than starting a new one. A token behind the closing `*/` sits where a reader does not look for the start of a statement, a member, or an argument, so it is placed by the line it continues: the formatter gives it a line of its own where one is required, and the rules that judge line starts report it there. Statements, switch sections, switch labels, and the opening brace of a section's block are the exceptions for the formatter: it leaves code behind a comment on its line in many places, and a statement, a section, a label, or such a brace there stays where the author put it unless its line has to end anyway (FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-103). A rule and the formatter that took the comment's last line for a line of its own would disagree with those that do not, on the same code.

Example — the formatter breaks the line in front of `Foo();`, which the block asks to start its own line:

```csharp
class C
{
    void M()
    {
        { /* p
        q */ Foo(); }
    }
}
```

```csharp
class C
{
    void M()
    {
        { /* p
        q */
            Foo();
        }
    }
}
```

Example — RH5203 reports the argument behind the comment's last line: without the comment, `2` would start its line, and behind the comment it does not:

```csharp
class C
{
    void N()
    {
        P(1,
          /* a
          b */ {|RH5203:2|});
    }

    void P(params int[] values)
    {
    }
}
```

### SHARED-COMMENT-013 — A comment that documents nothing and starts behind code belongs to that code's line

A `///` or `/** */` comment that documents nothing (SHARED-COMMENT-001) and starts behind code on its line MUST belong to that line, as a `//` or `/* */` comment there does, in every documentation mode — also in `Parse` and `Diagnose`, where the parser gives it to the token behind it. A comment on a line of its own belongs to the code below it, whatever its delimiters are.

Consecutive `///` lines are one comment when nothing but whitespace stands in front of each later line's `///` and no blank line stands between them. When the first line of such a comment starts behind code, its later lines MUST belong to that code's line with it. A blank line, or a comment of another kind, ends the comment, so what stands below it does not belong to that line. The line break that ends the last `///` line stands outside the comment, as the one behind a `//` comment does; a line break inside a `/** */` comment stands inside it.

This requirement applies to the rules, the code fixes, and the shared requirements that name it. For the formatter, FMT-DOC-003 and FMT-DOC-014 state the same. A rule that reports a comment's position still reports each `///` line on its own (SHARED-COMMENT-003).

Why: A remark behind code is about that code, however its delimiters are written, and which token's trivia holds it is a detail of the parser that a reader does not see. A fix that read the comment from that token would tear it off its line, or put the blank line it inserts between the comment and the code it stands behind. The later lines of a `///` comment continue the remark, and the formatter keeps them with its first line, so a rule or a fix that separated them would disagree with it.

Example — the RH5002 fix puts its blank line below every line of the comment behind `a++;`, and above a comment on a line of its own:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
             /// two
        {|RH5002:if|} (a > 0) { }

        a++; /** three */
        /// four
        {|RH5002:if|} (a > 1) { }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
             /// two

        if (a > 0) { }

        a++; /** three */

        /// four
        if (a > 1) { }
    }
}
```
