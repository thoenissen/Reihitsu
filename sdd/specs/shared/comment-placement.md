# Shared — Comment placement

| | |
|---|---|
| ID prefix | SHARED-COMMENT |
| Status | Active |
| Code owners | `CommentPositionAnalyzerBase`, `CommentRegionAnalyzerBase`, `CommentPositionUtilities`, `DocumentingCommentUtilities`, `FluentChainAnalysisHelper` |
| Uses | SHARED-BLANK-002, SHARED-CHAIN-004, FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034 |

This spec covers the rules that report a comment placed in a position inside a declaration or a statement: which comments they check, where the diagnostic is, and, for the rules that report every comment inside a delimited region such as an argument list or a statement header, which gaps of the region count and which comment positions inside it stay valid. Each rule that uses this spec states the positions it reports, or the regions it checks, and any exception of its own.

It also states, for the rules that list them under `Uses`, which comments are ordinary comments, every kind alike (SHARED-COMMENT-001) — the formatter reads the same statement of which comments document a declaration —, how a rule that checks where a line starts treats a line that starts with a comment (SHARED-COMMENT-011), and, for these rules and the formatter alike, which line a comment that spans several lines belongs to (SHARED-COMMENT-012).

## Non-goals

- Which positions or regions a rule checks, and its own exceptions — each rule's spec.
- A comment before the first member access of a wrapped chain — RH5048 and SHARED-CHAIN.
- Comments next to a token the parser inserted for a syntax error.
- Moving a comment. The rules that report a comment in a position have no code fix; only the author can decide what a comment refers to.

## Requirements

### SHARED-COMMENT-001 — Only ordinary comments are checked, every kind alike

A rule MUST check only ordinary comments, and MUST treat every kind of them alike: a `//` comment, a `/* */` comment, and a `///` or `/** */` comment that documents nothing. It MUST NOT report a documentation comment that documents a declaration. A `///` or `/** */` comment documents a declaration exactly when the compiler reads it as that declaration's documentation and does not report it as misplaced (CS1587). The compiler reads documentation only in front of a type, a delegate, a member, or an enum member, ahead of the declaration's attribute lists and modifiers; a `///` or `/** */` comment anywhere else documents nothing — behind an attribute list, inside an argument list or a statement, in front of a namespace, an accessor, a parameter, a local function, or a statement, or behind the last member of a type. In front of a declaration that takes documentation, a `///` or `/** */` comment also documents nothing when a later `///` or `/** */` comment follows it in the same leading trivia and an ordinary comment or a preprocessor directive stands between the two: only the comments from the later one on document the declaration. A blank line alone between two documentation comments does not detach the earlier one, and neither do ordinary comments that only follow it.

The verdict MUST NOT depend on whether the compiler parses documentation comments. When it does not, a comment counts as a `///` or `/** */` comment by its text — a `//` comment that starts with exactly three slashes, and a `/* */` comment that starts with `/**` and is not the empty comment `/**/` — and it documents a declaration exactly where it would if documentation comments were parsed.

Wherever a rule distinguishes a line that holds only a comment from a line that holds code, a line holding only a `/* */` comment MUST count like a line holding only a `//` comment.

Why: A documentation comment belongs to the declaration it documents; it is not a remark on the code around it. A `///` or `/** */` comment that documents nothing belongs to no declaration — the compiler discards it — so it is a remark like any other comment, however its delimiters are written. Whether the compiler parses documentation comments is a project setting; the same source must not change its diagnostics with it. A line that holds only a comment reads as a comment line whichever delimiters the comment uses.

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

### SHARED-COMMENT-006 — A gap that a nested construct lays out belongs to that construct

A comment in any other gap inside a region MUST NOT be reported when the token after the comment is a token of a construct, nested in the region, that lays out the lines of its own content. These constructs, and the tokens of each that count, are:

- a block or another brace-delimited body, an accessor list, an object, collection, or array initializer, a list pattern, a parenthesized pattern, and an interpolation — every token, from the opening delimiter on;
- a collection expression — every token after its own opening bracket; the opening bracket of a collection expression nested in it is one of its tokens;
- the clauses of a query after its first `from` clause — every token;
- an anonymous object — every token from its `{` on;
- a switch expression — every token from its `switch` keyword on;
- a property or positional pattern — every token from its `{` or `(` on.

The region that decides is the innermost region of the rule whose gap contains the comment, so a comment inside a region nested in such a construct is reported for that nested region.

This requirement and SHARED-COMMENT-004 do not cover a comment directly before the `new` of an anonymous object, before a token of the expression a switch expression switches on, or before a token of the type in front of a property or positional pattern, unless that token starts an element of the region (SHARED-COMMENT-005).

Why: A nested construct with its own lines, such as a lambda block, is laid out on its own terms; a comment above a statement in it describes that statement, not the region around it. A lambda's expression body, a type test, or an operand of an operator lays out no lines of its own, so a comment there still splits the element.

Example — RH5038:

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
        M(new
            // values
            {
                // first
                First = 1
            });
        M(o
            // classify
            switch
            {
                // text
                string => 1,
                _ => 2
            });
        M(from item in items
            // only positive
            where item > 0
            select item);
        M(from item
            {|RH5038:// source|}
            in items
            select item);
        M(items ?? [
            // first
            1]);
        M(items ??
            {|RH5038:// fallback|}
            [1]);
        M(jagged ?? [
            // inner
            [1]]);
        M((Func<int, int>)(value =>
            {|RH5038:// projection|}
            value));
    }
}
```

### SHARED-COMMENT-007 — What counts as a binary operator

A token MUST count as a binary operator exactly when it is the operator of a binary expression: an arithmetic, shift, relational, equality, bitwise, logical, or null-coalescing operator, and the `is` of a type test and the `as` of a conversion. The `is` of a pattern match, the operators inside a pattern, such as `and`, `or`, `not`, and `>`, and the `..` of a range MUST NOT count.

This requirement does not cover an `is` followed by a name that denotes a constant rather than a type, such as an enum member.

Why: A binary expression joins two operands, and a wrapped one breaks before its operator, so the operator starts the line of the operand it introduces. A pattern is not an operand, so its operators are not wrapped this way.

Example — RH5038, where a comment directly before a binary operator is not reported (SHARED-COMMENT-008):

```csharp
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
            // text check
            is string);
        M(o
            // conversion
            as string);
        M(o
            {|RH5038:// null check|}
            is null);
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

### SHARED-COMMENT-009 — Inside a region, a comment before a later call of a chain stays valid

A rule that checks a region MUST NOT report a comment directly before a later call of a member-access chain: a member access that is invoked, written with `.`, `?.`, or `!.`, and preceded in its chain by another invoked member access. The comment is directly before the first character of the operator: the `.`, the `?` of `?.`, or the `!` of `!.`. A comment between the `!` and the `.` of `!.`, a comment before the chain's first call, a comment before a later member access that is not invoked, and a comment before an element access are not kept valid by this requirement; SHARED-COMMENT-004 and SHARED-COMMENT-006 decide them like any other comment of the region.

This requirement and SHARED-COMMENT-004 cover a comment inside a member-access chain only when every conditional access of the chain in front of the comment, and a conditional access directly after it, is followed by a call, as in `?.Where(…)`, and the comment is not directly before the `!` of a `!?.` link. They do not cover a comment directly before or directly after a postfix `++` or `--` that a member access follows, nor a comment before a member access written with `->`.

Why: A wrapped fluent chain starts each later call on its own line, so a comment above that line describes the call that follows it. The first call stays on the line of the receiver, and a property read or an element access is part of the element before it, so a comment in front of them still splits the chain.

Example — RH5038:

```csharp
using System.Linq;

class C
{
    int M(params object[] values) => 0;

    void N(int[] items, object o)
    {
        M(items.Where(value => value > 0)
                // materialize
                .ToList());
        M(items?.Where(value => value > 0)
                 // materialize
                 ?.ToList());
        M(o.ToString()
           // text
           !.Trim());
        M(o.ToString()!
            {|RH5038:// text|}
            .Trim());
        M(items
            {|RH5038:// only positive|}
            .Where(value => value > 0)
            .ToList());
        M(items.Where(value => value > 0).ToList()
            {|RH5038:// size|}
            .Count);
        M(items.Where(value => value > 0).ToArray()
            {|RH5038:// first|}
            [0]);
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

- where a requirement of the formatter asks that token to start its own line, the formatter MUST break the line in front of the token. A statement, a switch section, and a switch label are the exceptions: whether the formatter breaks the line in front of one of them behind the closing `*/` or leaves it there is stated by FMT-BREAK-006 for a statement, and by FMT-BREAK-033 and FMT-BREAK-034 for a section and a label;
- a rule that checks where a line starts — whether a token starts its line, or in which column a line starts — MUST NOT take the comment's last line for a line of its own. When the token would start its line if the comment were not there, because only whitespace stands between the line break in front of the comment and the comment, and between the comment and the token, and the token is one the rule judges where it starts a line, such as an argument of a wrapped argument list for RH5203, the rule MUST report the token, whatever column it reaches, because the token does not start its line; the diagnostic is located where the rule's own requirements locate it. A token that stands behind code on the comment's first line is judged as the rule judges a token behind code on its line.

A delimited comment that starts and ends on the token's line is not covered; it is the line's first element when it starts its line, as SHARED-COMMENT-011 specifies. A `///` comment ends with its line, so a token on the next line starts that line. This requirement states for tokens what SHARED-BLANK-002 states for trivia behind such a comment.

Why: The author writes a comment that spans several lines as part of the line it starts on, and its last line continues that line rather than starting a new one. A token behind the closing `*/` sits where a reader does not look for the start of a statement, a member, or an argument, so it is placed by the line it continues: the formatter gives it a line of its own where one is required, and the rules that judge line starts report it there. Statements, switch sections, and switch labels are the exceptions for the formatter: it leaves code behind a comment on its line in many places, and a statement, a section, or a label there stays where the author put it unless its line has to end anyway (FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034). A rule and the formatter that took the comment's last line for a line of its own would disagree with those that do not, on the same code.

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
