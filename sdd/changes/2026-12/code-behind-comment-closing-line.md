# Code behind the closing line of a comment that spans several lines is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-UNSUP-026 (new); SHARED-COMMENT-012, SHARED-CHAIN-005, SHARED-CHAIN-007, FMT-BREAK-002, FMT-BREAK-006, FMT-BREAK-012, FMT-BREAK-019, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-037, FMT-BREAK-055, FMT-BREAK-065, FMT-BREAK-073, FMT-BREAK-074, FMT-BREAK-075, FMT-BREAK-103, FMT-BLANK-018, FMT-BLANK-020, FMT-BLANK-021, FMT-SPACE-001, FMT-SPACE-042, FMT-SPACE-045, FMT-INDENT-030, FMT-PIPE-007, FMT-PIPE-025, FMT-PIPE-029, FMT-USING-013 (changed: what they said about code behind such a comment is replaced by the refusal); FMT-UNSUP-005, FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026, FMT-USING-005, FMT-USING-007 (changed: a phase that puts code behind such a comment writes a line break between the two); RH3202-002, RH5417-003 (changed: an example's fix is withheld); RH3004-011 (changed: where a parameter or the closing parenthesis stands behind such a comment, no fix is offered); RH5110-006 (changed: the document its fix leaves is refused where such a comment has code behind it); SHARED-STMT-004, SHARED-STMT-007, SHARED-AFTERBRACE-002, SHARED-FIX-007, SHARED-USING-010, RH3208-003, RH5403-003 (clarified: what they say the formatter does with code behind such a comment); FMT-PIPE-039, RH7101-008 (clarified: leaving out a member never makes the input hold the shape) |
| Depends on | [Line breaks are decided before switch braces and blank lines](../2026-11/phase-order-line-breaks.md), [The opening brace of a switch section's block behind a comment](section-block-brace-behind-comment.md) |

## What

The formatter declares code on the closing line of a delimited comment (`/* */` or `/** */`) that spans several lines, behind the comment's `*/`, unsupported (FMT-UNSUP-026): wherever the comment starts — behind code, on a line of its own, or at the start of the file —, whatever the code is, and also when a comment that starts and ends on that line stands between the `*/` and the code.

Every formatting entry point refuses an input that holds the shape, returns it unchanged, and reports it with the reason `code behind the closing line of a comment that spans several lines` and the location of the comment; the CLI leaves the file unchanged and reports it; every code fix whose formatted node holds the shape is withheld (SHARED-FIX-010), its diagnostic staying. A comment that another requirement refuses as well keeps that requirement's reason. A node-level input holds the shape only when it holds both the comment and the code behind it (FMT-UNSUP-003).

SHARED-COMMENT-012 keeps saying that such a comment belongs to the line it starts on and that the token behind its `*/` starts no line: the analyzer rules read it so, and they report what they report today. Its rule for the formatter, and what each requirement of the formatter said about code behind such a `*/`, go.

The formatter wrote the shape itself from inputs that do not hold it, wherever a phase puts code behind such a comment without a line break between the two: a phase took the line break in the comment's text for the end of the line, or did not look. A phase that puts code there now writes the line break (FMT-UNSUP-005). Four cases are known, sections 7 to 10:

- an accessor block or a get-only accessor list becomes an expression body, and code stands behind the removed brace;
- a using directive with such a comment becomes the last one, and code stands on the line of the original last directive;
- the last using directive moves up, and no line break moves with its comment: the comment ends the file without a final line break, or a documentation comment of the type below stands behind it on its line;
- an `if` or `else` body gets braces, and the comment behind it ends the file without a final line break.

A formatted file has no final line break (FMT-CLEAN-005), so an input whose comment ends the file is not an odd one.

Not refused, and formatted as today: code on the line below the `*/`, code behind a comment that starts and ends on one line, and a comment that spans several lines with nothing but comments or the end of the file behind it.

No analyzer rule is added or changed, no diagnostic changes, and no rule page changes.

## Why

thoenissen/Reihitsu#1572 reported that SHARED-COMMENT-012 asks the formatter to break the line in front of every token behind such a `*/`, with a list of exceptions, while the formatter leaves many of them where they are. Neither reading held for all constructs. Today a parameter, a constraint of a wrapped clause, an enum member, a collection element, and a link of a wrapped chain get a line of their own; a using directive, a type member, an accessor, a brace, and an operator stay; and a statement, a switch section, a label, and the brace of a section's block move or stay by where the comment starts and by which blank lines are asked for. thoenissen/Reihitsu#1864 and thoenissen/Reihitsu#2074 list further constructs, with the opposite proposal.

The shape is rare: neither this repository's `src/` nor `thoenissen/Scruffy` holds one. The maintainer declared it unsupported instead of deciding a layout for each construct (`sdd/policy.md`, *Special cases do not grow the source*).

## Visible output changes

Every *before* below is the output of `main` at f1eb98c, produced with `scripts/format.sh` for the formatter and with `scripts/apply-fix.sh` for the code fixes. The final newline that the formatter removes is left out. The CLI's line has the form it prints today for the other unsupported shapes; as for them, the run then counts the file as skipped with unsupported syntax and exits with 2.

### 1. A directive, a member, a statement, or a switch part behind such a comment refuses the file

Input:

```csharp
/* license
 */ using System;

class C
{
    int _a; /* a
             b */ int _b;

    int M(int a, bool b)
    {
        M(1, b); /* c
                    d */ a++;
        a++; /* e
                f */ return a;
    }

    int N(int a, bool b)
    {
        switch (a)
        {
            case 1: /* g
                       h */ case 2: /* i
                                       j */ M(1, b);
                return 1; /* k
                             l */ default:
                return 2;
        }
    }
}
```

Before:

```csharp
/* license
 */ using System;

class C
{
    int _a; /* a
             b */ int _b;

    int M(int a, bool b)
    {
        M(1, b); /* c
                    d */ a++;
        a++; /* e
                f */

        return a;
    }

    int N(int a, bool b)
    {
        switch (a)
        {
            case 1: /* g
                       h */
            case 2: /* i
                                       j */
                {
                    M(1, b);

                    return 1; /* k
                             l */
                }

            default:
                {
                    return 2;
                }
        }
    }
}
```

After: the file is unchanged, and the CLI reports `error: <path>(1,1): unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged.`

### 2. A parameter, an argument, a chain link, or an enum member behind such a comment refuses the file

Input:

```csharp
class C
{
    int M(int a, /* a
                    b */ int b,
        int c)
    {
        var r = M(1, /* c
                        d */ 2, 3);

        return r;
    }

    void N(dynamic x)
    {
        var s = x.A()
                 .B()

                 /* e
                    f */ .C();
    }

    enum E
    {
        A, /* g
              h */ B
    }
}
```

Before:

```csharp
class C
{
    int M(int a, /* a
                    b */
          int b,
          int c)
    {
        var r = M(1, /* c
                        d */ 2, 3);

        return r;
    }

    void N(dynamic x)
    {
        var s = x.A()
                 .B()

                 /* e
                    f */
                 .C();
    }

    enum E
    {
        A, /* g
              h */
        B
    }
}
```

After: the file is unchanged, and the CLI reports `error: <path>(3,18): unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged.`

### 3. A comment another requirement refuses keeps its reason

`Foo(1 /* a⏎b */, 2)` is refused today, because a comment stands between a list element and a comma on a later line (FMT-UNSUP-009), and `int a = /* a⏎b */ 1;`, because it stands inside a variable declaration (FMT-UNSUP-004). Before and after, the CLI gives those requirements' reasons at the same location.

Where a file holds the new shape in front of another one, the CLI now reports the new shape, because it starts first in the text (FMT-UNSUP-001). The file was refused before as well.

### 4. Neighbours that stay formatted

Before and after, unchanged:

```csharp
/* license
 */
using System;

class C
{
    void M(int a)
    {
        M(1); /* a
                 b */
        M(2);
        M( /* c */ 3); /* d
                          e */ // f
        /* g */ M(4);
    }
} /* h
     i */
```

### 5. Code fixes that format a node holding the shape are withheld

Their diagnostics stay (SHARED-FIX-010). The node a fix formats decides, so this holds for every fix that lays out its result with the formatter. Examples:

RH3202 (`Expression style methods should not be used`), which formats the method with its comment; input:

```csharp
class C
{
    int _a;

    /** a
       b */ int Get() => _a; int _y;
}
```

Before: the fix is offered and gives

```csharp
class C
{
    int _a;

    /** a
       b */ int Get()
    {
        return _a;
    } int _y;
}
```

After: no fix offered. RH5417 (`Function and accessor body braces must not share a line`) is withheld in the same way for `/** a⏎b */ void M() { }` (RH5417-003).

RH7101 (`Do not combine fields`), which formats the field with the member that shares its line; input:

```csharp
class C
{
    private int _x, _y; /** c
       d */ private int _q;
}
```

Before: the fix is offered and gives

```csharp
class C
{
    private int _x;
    private int _y;
    /** c
       d */ private int _q;
}
```

After: no fix offered. Such a comment in a member on lines of its own does not withhold the fix, as today (FMT-PIPE-039). Neither does such a comment in front of a member on lines of its own, although the fix formats the field without that member: for

```csharp
class C
{ /* p
     q */ /** e */
    private int _a;
    private int _b, _c;
}
```

the fix is offered and splits `_b, _c`, as today (FMT-PIPE-039, RH7101-008).

RH5110 (`Generic type constraints should be on their own line with proper indentation`), which formats the type; input:

```csharp
class C<T> where T : class
{
    int _a; /* x
             y */ int _b;
}
```

Before: the fix is offered and gives

```csharp
class C<T>
    where T : class
{
    int _a; /* x
             y */ int _b;
}
```

After: no fix offered.

RH5301 (`Object initializer should be formatted correctly`), which formats the object creation; input:

```csharp
class C
{
    int P { get; set; }

    object M()
    {
        return new C
               {
                   P = 1
            /* one
            two */ };
    }
}
```

Before: the fix is offered and gives

```csharp
class C
{
    int P { get; set; }

    object M()
    {
        return new C
               {
                   P = 1
                   /* one
            two */ };
    }
}
```

After: no fix offered. RH5303 (`Collection initializer should be formatted correctly`) is withheld in the same way for the `}` of an element. RH5303 stays offered where only the object creation as a whole stands behind the comment, which it does not hold (RH5303-005).

RH5302 (`Logical expressions should be formatted correctly`), RH5308 (`Conditional expressions should be formatted correctly`), RH5110, and RH5206 (`Switch expression braces should be anchored`) are offered today for an operator, a `where`, or a brace behind such a `*/` and change nothing. After: no fix offered. RH5302, input:

```csharp
class C
{
    bool M(bool a, bool b)
    {
        return a
               /* one
                  two */ && b;
    }
}
```

No rule page changes: the rules lose their fix only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

### 6. Code fixes that stay

A fix that does not format, or whose formatted node holds only the comment or only the code behind it, stays offered or withheld as today. The RH7201–RH7207 fixes and the RH5114 fix refuse no input (FMT-UNSUP-002), so they still move a directive with such a comment in front of it, and a directive that stood behind such a comment of its neighbor in the source stays there when the two stay neighbors (FMT-USING-005, FMT-USING-013).

### 7. Code behind an accessor block that becomes an expression body starts the line below the comment

The formatter removes the closing brace of the block. Where a comment over several lines trails the statement or that brace, and more code stands behind the removed brace on its line, the formatter writes the shape itself today.

Input:

```csharp
class C
{
    private int _value;

    int Value
    {
        get { return _value; }
        set { _value = value; /* stored
            as given */
        } }

    int Count { get { return _value; /* read
        only */
    } } int Size => 1;
}
```

Before:

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */ }

    int Count => _value; /* read
        only */ int Size => 1;
}
```

After: the code behind the removed brace starts the next line, as it does behind a `//` comment there.

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */
    }

    int Count => _value; /* read
        only */

    int Size => 1;
}
```

A documentation comment in front of that code, on the brace's line, starts the next line together with the code, as it does behind a `//` comment there. Input:

```csharp
class C
{
    private int _value;

    int Value
    {
        get { return _value; }
        set { _value = value; /* stored
            as given */
        } /** d */ }
}
```

Before:

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */ /** d */ }
}
```

After:

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */
    /** d */ }
}
```

For this input, the change decides only the line break. Whether a block with a comment behind the statement and a documentation comment behind the brace should become an expression body at all remains an open question: FMT-STRUCT-012 keeps the block when both carry a comment, and FMT-DOC-014 treats a documentation comment that documents nothing as one that trails the text in front of it, but the formatter converts the block. It does so before and after this change, also where both comments stand on one line (`/* a */` and `/** d */`).

Where no code stands behind the removed brace on its line, which is how such code is usually written, the output is the same before and after, also when a documentation comment stands there. RH3209 and RH3210 are not affected: their fixes are withheld for a comment on the line of the code they change (SHARED-FIX-017).

### 8. A using directive that becomes the last one keeps code off its comment's last line

Where the sort moves a directive with a trailing comment over several lines to the end of the block, and the code behind the block stands on the line of the original last directive, the formatter writes the shape itself today.

Input:

```csharp
using System.Linq; /* queries
                      only */
using System; class C
{
    int x;
}
```

Before:

```csharp
using System;
using System.Linq; /* queries
                      only */ class C
{
    int x;
}
```

After: the code starts the next line, as it does behind a `//` comment there.

```csharp
using System;
using System.Linq; /* queries
                      only */

class C
{
    int x;
}
```

Where the code behind the block starts a line of its own, the output is the same before and after. It is also the same where a documentation comment of the type stands in front of the code on the line of the original last directive (`using System; /** d */ class C`): the comment gets a line of its own today already (FMT-DOC-001).

The RH7201–RH7207 fixes write the same without the blank line. RH7203 (`Using directives must be ordered alphabetically by namespace`) is withheld for this input today, because it would change the comment's last line (SHARED-FIX-017); after, it no longer changes that line, so the fix is offered and gives

```csharp
using System;
using System.Linq; /* queries
                      only */
 class C
{
    int x;
}
```

with the space the author wrote in front of `class C`, as behind a `//` comment today. With `/** d */` in front of `class C` on that line, RH7203 is withheld today as well; after, the fix is offered, and `/** d */ class C` starts the next line.

### 9. A last using directive that moves up keeps the next directive off its comment's last line

Where the last directive has a trailing comment over several lines, the sort moves the directive up, and no line break moves with it, the formatter writes the shape itself today. No line break moves with the directive in two cases:

- its comment ends the file without a final line break;
- a documentation comment stands behind its comment on the comment's last line and documents the type below the block. It stays in front of the type, and the line break behind it stays with it (FMT-USING-006).

Input of the first case, with nothing behind the `*/`:

```csharp
using System.Linq;
using System; /* core
                 types */
```

Before:

```csharp
using System; /* core
                 types */ using System.Linq;
```

After: the next directive starts its line, as it does behind a `//` comment there and in the same file with a final line break.

```csharp
using System; /* core
                 types */
using System.Linq;
```

Input of the second case:

```csharp
using System.Linq;
using System; /* core
                 types */ /** d */
class C
{
    int x;
}
```

Before:

```csharp
using System; /* core
                 types */ using System.Linq;

/** d */
class C
{
    int x;
}
```

After:

```csharp
using System; /* core
                 types */
using System.Linq;

/** d */
class C
{
    int x;
}
```

A `///` comment in place of `/** d */` gives the same.

Both cases hold for `global using` directives and in a file-scoped namespace as well, the second also in a block namespace. With a line break directly behind the `*/`, the output is the same before and after. It is also the same where the documentation comment does not document a type, such as in front of a namespace, an attribute list of the file, or a statement: the comment then moves up with its directive, and its line break with it.

RH7203 (`Using directives must be ordered alphabetically by namespace`) is withheld for the first input today, as in section 8; after, the fix is offered and gives the same output as formatting. The fixes of RH7201, RH7202, and RH7204 to RH7207 sort the block in the same way, so what holds for RH7203 in sections 8 and 9 holds for them; the list is complete. For an input of the second case, all seven fixes are withheld before and after.

### 10. The braces around an `if` or `else` body at the end of the file

Where the comment over several lines behind an unbraced body ends the file without a final line break, which only a program with top-level statements can hold, the formatter writes the shape itself today.

Input, with nothing behind the `*/`:

```csharp
if (args.Length > 0)
    System.Console.Write(2); /* a
               b */
```

Before:

```csharp
if (args.Length > 0)
{
    System.Console.Write(2); /* a
               b */ }
```

After: the created `}` starts its line, as it does with a final line break behind the `*/`.

```csharp
if (args.Length > 0)
{
    System.Console.Write(2); /* a
               b */
}
```

The same holds where another comment stands behind the `*/` on its line and ends the file, such as `/* c */` or `/** d */`: it stays behind the `*/`, and the `}` starts the next line. With a line break behind the last comment, or with a comment on one line, the output is the same before and after, also when that last comment is a documentation comment, which the parser gives to the code below. The RH5405 (`Braces must not be omitted`) fix does not change: it writes this result today.

## Special cases

### Deleted

Every formatting entry point refuses the shape, on exactly the node the phases receive (FMT-UNSUP-002), so no phase meets a gap that holds such a comment and the code behind it in an input. A gap in which a phase puts code there itself gets a line break from that phase (FMT-UNSUP-005, sections 7 to 10), so no later phase meets one either.

- **The second placement of a statement** — `LineBreakBlockRewriter.EnsureStatementsStartOnSeparateLines` breaks the line behind such a comment where a blank-line requirement separates the two statements, in a branch of its own beside the break for a gap without a line break. In every other gap that reaches the branch, the statement starts its line already (FMT-BREAK-006).
- **The separate placement of a switch section, a label, a section's first statement, and the opening brace of a section's block** — what FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-002, and FMT-BREAK-103 said about where the comment starts, and the part of `TokenGapNormalizer.EnsureTokenStartsLine` that tells a line break in a comment's text from any other.
- **The line break in front of a chain link behind such a comment** — the branch of `ChainLineBreakRewriter.EnsureLineBreak` that asks `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail` (FMT-BREAK-019, SHARED-CHAIN-005).
- **The enum member's and the constraint's placement by the comment's start** — the clauses of FMT-BREAK-065 and FMT-BREAK-037 that told a comment behind the comma from one on a line of its own, and FMT-BREAK-055's clause for a `this` or `base` behind such a comment.
- **The embedded statement and the `while` of a `do` that stay behind such a comment** — the clauses of FMT-BREAK-073 and FMT-BREAK-074.
- **The two kinds of line breaks in a gap** — the formatter no longer has to choose, gap by gap, between `TokenGapUtilities.HasLineBreakBetween`, which counts a line break in a comment's text, and `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`, which does not. Between two tokens with text of an input that is formatted, both give the same answer. In front of a token that a phase creates or moves, they do not: the counting form is why the `}` of section 10 and the directive of section 9 stood behind the `*/`. Those places decide by line-break trivia now (FMT-UNSUP-005), so inside the formatter the counting form is not needed; the using phase keeps its own count for two neighbors of the source (below).
- **The comment that starts on an earlier line and is glued to a token** — FMT-BLANK-018's rule for such a comment and for the comments in front of it on its first line, the sentence of FMT-BLANK-021 on a member behind one, and the sentence of FMT-BLANK-018 on a chain link that the line-break phase moves off one.
- **The gap of the field split that such a comment fills** — FMT-PIPE-029's placement of a member behind one, with five examples.
- **The formatter's rule in SHARED-COMMENT-012**, with its list of exceptions.

### Checked and kept

- **`SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail`** — RH5201 reads it to report a link behind such a `*/` (RH5201-002). Only the formatter's use goes.
- **SHARED-COMMENT-012's rule for the analyzer rules, SHARED-CHAIN-005's exception, and SHARED-CHAIN-007's count** — RH5110, RH5201, and RH5203 report by them, and no diagnostic changes.
- **`TokenGapUtilities.HasLineBreakBetween`** — the member fixes read it outside the formatter, through `BlankLineCodeFixUtilities`, to tell whether a member shares its line with a sibling (SHARED-FIX-007, SHARED-GETONLY-008), on documents that no precheck has seen.
- **The using phase's rules for a directive behind such a comment** (FMT-USING-013, and FMT-USING-005 with the check of `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` for two directives that were neighbors in the source; for two that the sort brings together, the line break inside a comment no longer counts) — the RH7201–RH7207 and RH5114 fixes run that phase alone, and that entry point refuses no input (FMT-UNSUP-002).
- **The column of a node-level target behind such a comment** (FMT-PIPE-017, FMT-PIPE-036, FMT-PIPE-041, FMT-INDENT-030, FMT-INDENT-034) — the token in front of the target owns the comment, so the input does not hold it (FMT-UNSUP-003). The RH5303 and RH5304 fixes format such a target.
- **The read of the field split's place, and the second layout of a first field that keeps it** (FMT-PIPE-029, `TargetWriteBackUtilities.StartsLineInLayout`) — the refused shape was not the only input that reached them. Where the structural phase removes the `;` behind the closing brace of a type in front of the target, and an ordinary comment stands behind that `;`, the field keeps its place, and its other lines are laid out from its document column (FMT-PIPE-017). The output for such an input does not change.
- **The lines inside a comment's text** — that they keep their columns (FMT-INDENT-007) and count for the file's line ending (FMT-PIPE-007) has nothing to do with code behind the comment.
- **FMT-UNSUP-009's count of the line breaks in a comment's text** — the comma behind such a comment keeps its reason.
- **The fixes that move a statement, a label, or a member without formatting it together with the comment** (SHARED-STMT-004, SHARED-AFTERBRACE-002, RH3208-003, RH5403-003, RH7304-001) — they decide on the document, before or without the formatter.

## Decisions

### Declare the shape (maintainer, this change, first batch, answer 1A)

Asked whether the formatter keeps the code behind the `*/`, breaks the line in front of it, or refuses the input, the maintainer chose to declare the shape unsupported, in this change. The answer covers code on the closing line of a comment that spans several lines, wherever the comment starts and in every position, the first directive behind a license comment included; the CLI's reason, at the comment's start, with exit code 2; and the code fixes that are withheld while their diagnostics stay. Code on the line below the `*/` and code behind a comment on one line stay formatted.

### The answer replaces two earlier ones for this shape

[Line breaks are decided before switch braces and blank lines](../2026-11/phase-order-line-breaks.md) (answers 2 and 3) and [The opening brace of a switch section's block behind a comment](section-block-brace-behind-comment.md) recorded where a statement, a section, a label, and the brace of a section's block go behind such a comment. Those inputs are now refused. What the two docs decide for a comment that starts and ends on one line stays.

### A line break is written behind the comment (maintainer, this change, second batch, answer 2)

The answer above does not cover an input that does not hold the shape, and the formatter must not write a shape it refuses (FMT-UNSUP-005), so the outputs of sections 7 to 10 had to change. Asked for each of the four whether the line break is written or the construct stays as written, the maintainer chose the line break in all four, with the results of the RH7201–RH7207 fixes that sections 8 and 9 show. The reason: it is the layout the formatter gives a `//` comment in the same place, or the same file with a final line break.

The second case of section 9, a documentation comment of the type behind the comment, and the documentation comment of section 7 were found after that batch. They follow the same answer: the reason, the layout behind a `//` comment in the same place, gives exactly the line breaks shown. For the documentation comment of section 7, the answer covers only that line break: the formatter converts such a block already, and whether it should is left open, so no requirement states the conversion as intended.

### The line break is stated once, by its cause

FMT-UNSUP-005 states it for every phase that puts code behind such a comment, and the requirements of the transforms and of the using phase point there. A clause for each construct is how sections 9 and 10 were missed at first.

### Another requirement's reason wins at the same comment

A comment that another requirement refuses gives that requirement's reason, as today: it names the construct, which tells the author more than the comment's shape does, and no message that exists today changes for a file with one unsupported comment.

### The second of two comments is the shape's

In `/* a⏎b */ /* c⏎d */ Foo();` the code stands on the closing line of the second comment only, so the location is the second comment. A comment that starts and ends on the closing line does not take the code off it.

## Alternatives considered

- **Keep the code behind the `*/` in every construct, or in every construct whose comment starts its own line** — not chosen by the maintainer. It needs the placement stated for each construct.
- **Break the line in front of the code in every construct**, as thoenissen/Reihitsu#1864 and thoenissen/Reihitsu#2074 propose — not chosen by the maintainer. It needs a break in every rewriter that has none today.
- **Refuse only the constructs whose output has a special case** — rejected: the answer covers every position, and a list of constructs would put the special cases into the precheck.
- **Refuse the inputs of sections 7 to 10 as well** — rejected: they do not hold the shape, and the comment stands where an author would write it.
- **Keep the accessor block, leave the using directives unsorted, or leave the body without braces, in sections 7 to 10** — not chosen by the maintainer. RH3209, RH3210, RH7203, and RH5405 would keep reporting the formatter's output, and behind a `//` comment, or with a final line break, the formatter converts, sorts, and braces.
- **Leave the line break to the line-break phase** — rejected: the phase that puts the code there would hand on a tree that holds the shape, and the using phase, which the RH7201–RH7207 fixes run alone, has no later phase.
- **Report the location of the code instead of the comment's** — rejected: every other shape is located at its comment, and the comment is what the author moves.
