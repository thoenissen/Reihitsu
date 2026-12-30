# Shared — Blank line before a statement

| | |
|---|---|
| ID prefix | SHARED-STMT |
| Status | Active |
| Code owners | `StatementShouldBePrecededByABlankLineAnalyzerBase<TStatement>`, `StatementShouldBePrecededByABlankLineCodeFixProviderBase`, `BlankLineCodeFixUtilities` |
| Uses | RH5103-001, RH5104-002, SHARED-BLANK-001, SHARED-BLOCK-001, FMT-BLANK-001, FMT-BLANK-011, FMT-BLANK-016, FMT-BREAK-033, FMT-INDENT-001, FMT-INDENT-002, FMT-INDENT-003, FMT-INDENT-028, FMT-UNSUP-026, SHARED-AFTERBRACE-001, SHARED-DIAG-011, SHARED-FIX-006, SHARED-FIX-008, SHARED-FIX-016, SHARED-FIX-017, SHARED-COMMENT-013 |

This spec covers the rules that ask for a blank line in front of one kind of statement: when such a statement is reported, which statements are never checked, and what the code fix inserts. It also states the column the statement blank-line fixes give a statement of a block or switch section that they move to a line of its own (SHARED-STMT-007), which the RH3208, RH5103, and RH5011 fixes use as well. Each rule that uses this spec names its statement kind, where its diagnostic is located, and any exception of its own. The formatter's counterpart is FMT-BLANK-001.

## Non-goals

- Which statement kinds a rule checks, where its diagnostic is located, and its own exceptions — each rule's spec.
- A blank line after a statement that ends with a closing brace — SHARED-BLANK-003.
- More than one blank line in a row — RH5023.
- Whether a comment above the statement needs a blank line of its own — RH5020.

## Requirements

### SHARED-STMT-001 — A statement that follows another statement needs a blank line

A rule that uses this spec MUST report a statement of its kind whose parent is a block or a switch section and that is not the first statement there — the token before the statement is neither `{` nor the `:` of a case label — when the trivia between that token and the statement contains no blank line as SHARED-BLANK-001 defines it. A statement on the same line as the one before it is reported too. Comments between the two do not count as a blank line.

Why: The statements these rules name start a new step in the control flow — a decision, a loop, a protected region, a jump; the blank line makes that step visible. The first statement of a block or section needs no separator, because the brace or the case label already is one.

Example — RH5002, for `if` statements:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
        }
        a++;
        {|RH5002:if|} (a > 1)
        {
        }
        a++;
        // note
        {|RH5002:if|} (a > 3)
        {
        }
        a++; {|RH5002:if|} (a > 5) { }
        switch (a)
        {
            case 1:
                if (a > 8) { }
                a++;
                {|RH5002:if|} (a > 9) { }
                break;
        }
    }
}
```

### SHARED-STMT-002 — A statement that is not part of a statement list is not checked

A rule that uses this spec MUST NOT report a statement whose parent is not a block or a switch section: a top-level statement, the `if` of an `else if`, and a statement that is the embedded body of another statement, such as an unbraced `if`, `while`, or `for` body.

Why: An `else if` continues the chain of the `if` above it, and an embedded statement is bound to its header; a blank line in either place would tear a single statement apart. The formatter never puts a blank line in front of a top-level statement, so reporting one would leave a diagnostic that formatted code keeps.

Example:

```csharp
class C
{
    void M(int a)
    {
        if (a > 1)
        {
        }
        else if (a > 2)
        {
        }

        while (a > 3)
            if (a > 4)
                a--;
    }
}
```

is not reported by RH5002.

### SHARED-STMT-003 — A directive directly above the statement is a separator

A rule that uses this spec MUST NOT report a statement when the last trivia in front of it, apart from whitespace and line breaks, is a preprocessor directive.

Why: A directive line already sets the statement apart from the code above it, and inserting a blank line between a directive and the code it governs would separate them instead. The formatter makes the same decision.

Example:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if DEBUG
        a--;
#endif
        if (a > 6)
        {
        }
    }
}
```

is not reported by RH5002.

### SHARED-STMT-004 — The fix inserts one blank line above the statement and its comments

The code fix MUST make exactly one blank line appear in front of the reported statement, in front of its first token — for an `await using` or `await foreach` statement, in front of `await`, wherever the rule puts its diagnostic. Where that blank line goes depends on the comments in front of the statement:

- When comments stand directly above the statement on lines of their own, the blank line MUST go above the first of them. When the gap holds a preprocessor directive, the first element of the gap that is neither whitespace, nor a line break, nor a comment behind the statement before it decides: when it is a comment, the blank line goes above that comment, and the directives and comments below it stay as written; when it is a directive, the blank line goes behind the last directive, above the comments below it (SHARED-STMT-006).
- When a comment that ends on the statement's line in front of the statement starts a line — the statement's own line, or an earlier line when the comment spans several lines — the blank line MUST go above the line on which that comment starts, and the comment stays in front of the statement. This holds for a block comment too.
- When a comment that ends on the statement's line in front of the statement starts behind the statement before it, so that every line break between the two statements lies inside that comment, the fix MUST move the statement to a new line below the comment's last line, with the blank line above it. The comment keeps its text and its place, and no whitespace stays at the end of its last line.

A comment that starts behind the statement before it is never one of the comments above the statement, whatever its delimiters are (SHARED-COMMENT-013): it keeps its text and its place, and the blank line goes below it.

When the statement shares its line with the statement before it, the fix MUST move it to a new line. A statement the fix moves, here or below a comment as the last bullet states, is indented as SHARED-STMT-007 states. Inserted line breaks MUST use the line ending SHARED-FIX-008 specifies.

Why: A comment directly above the statement describes it, so it stays with the statement; putting the blank line between them would leave the comment describing the code above. A comment that starts behind the statement before it belongs to that statement's line, so the statement moves out from behind it. The formatter does the same behind a comment that starts and ends on one line, and refuses a document with a statement behind the closing line of a comment that spans several lines (FMT-UNSUP-026), so there the fix alone decides where the statement goes. The fix changes only the gap in front of the statement.

Example — RH5002:

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH5002:if|} (a > 1)
        {
        }

        a++;
        // note
        {|RH5002:if|} (a > 3)
        {
        }

        a++; {|RH5002:if|} (a > 5) { }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        if (a > 1)
        {
        }

        a++;

        // note
        if (a > 3)
        {
        }

        a++;

        if (a > 5) { }
    }
}
```

Example — comments behind the statement before it, on lines of their own above the statement, and both, for RH5002:

```csharp
class C
{
    void M(int a)
    {
        a++; /// other
        {|RH5002:if|} (a > 1) { }

        a++; /** other */
        // own line
        {|RH5002:if|} (a > 2) { }

        a++;
        /// own line
        {|RH5002:if|} (a > 3) { }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /// other

        if (a > 1) { }

        a++; /** other */

        // own line
        if (a > 2) { }

        a++;

        /// own line
        if (a > 3) { }
    }
}
```

Example — a comment that ends on the statement's line: a block comment that starts the statement's line, and a comment that starts an earlier line, for RH5002. The blank line goes above the comment's first line, and no line that holds a comment changes (SHARED-FIX-017):

```csharp
class C
{
    void M(int a)
    {
        a++;
        /* block */ {|RH5002:if|} (a > 1) { }

        a++;
        /* a
        b */ {|RH5002:if|} (a > 2) { }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        /* block */ if (a > 1) { }

        a++;

        /* a
        b */ if (a > 2) { }
    }
}
```

Example — a comment that starts behind the statement before it and ends on the reported statement's line, in an interpolated string that spans lines, where RH5104 does not report the comment (RH5104-002), for RH5002:

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M(int a) => $"""
        {N(() => { a++; /* a
        b */ {|RH5002:if|} (a > 3) { } return a; })}
        """;
}
```

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M(int a) => $"""
        {N(() => { a++; /* a
        b */

            if (a > 3) { } return a; })}
        """;
}
```

Outside such a string, moving the statement off the comment's last line changes that line:

```csharp
class C
{
    void M(int a)
    {
        a++; /* a
        b */ {|RH5002:if|} (a > 3) { }
    }
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

### SHARED-STMT-005 — A statement inside a non-verbatim interpolation is not reported before C# 11

A rule that uses this requirement MUST NOT report a statement that stands, at any depth, inside an interpolation of an interpolated string that is not verbatim — one that starts with `$"`, not with `$@"` or `@$"` — when the code is compiled with C# 10 or earlier. This holds also when a verbatim interpolated string lies between the statement and that interpolation. A statement inside an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains, a statement that only contains an interpolated string, and every statement when the code is compiled with C# 11 or later MUST be reported as the rule's own requirements state.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break (CS8967), so no blank line can be written between two statements of a lambda or anonymous-method block inside it, and the change the rule asks for cannot be written there (SHARED-DIAG-011). An interpolation of a verbatim interpolated string accepts line breaks in every language version, and an interpolated string inside the statement does not hold the gap in front of it.

Example — RH5008:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $"a {F(() => { var a = 1; return a; })} b";

    string N() => $@"x {$"a {F(() => { var a = 1; return a; })} b"} y";

    int O()
    {
        var a = 1;
        {|RH5008:return|} $"{a}".Length;
    }
}
```

is reported only at `O` when the code is compiled with C# 10 or earlier. When it is compiled with C# 11 or later, the `return` statements in `M` and `N` are reported as well (`O` unchanged):

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $"a {F(() => { var a = 1; {|RH5008:return|} a; })} b";

    string N() => $@"x {$"a {F(() => { var a = 1; {|RH5008:return|} a; })} b"} y";
}
```

In an interpolation of a verbatim interpolated string, the statement is reported in every language version:

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M() => $@"a {F(() => { var a = 1; {|RH5008:return|} a; })} b";
}
```

### SHARED-STMT-006 — The fix inserts the blank line after the last directive when a directive opens the gap

When the first trivia in the leading trivia of the reported statement's first token that is neither whitespace, nor a line break, nor a comment that starts behind the previous statement (SHARED-COMMENT-013) is a preprocessor directive, the code fix MUST insert the line break of SHARED-STMT-004 directly behind the last directive trivia in that leading trivia — behind the line break that ends the directive's line — and MUST NOT insert a blank line directly in front of a directive. The blank line therefore stands below the last directive and above the comments between that directive and the statement; a statement whose last trivia in front of it is a directive is not reported (SHARED-STMT-003), so at least one comment always stands there. Everything in the leading trivia in front of the last directive — earlier directives, the disabled text of a branch the build does not compile, comments between two directives — stays as written, and no blank line is inserted among it. This holds for every directive kind, because the boundary is the directive trivia itself: a directive that ends a whole conditional group in front of the statement, such as `#endif` behind a branch the build compiles or one it does not; a directive that opens the branch the statement stands in, such as `#if`; and a directive that changes the compiler's state, such as `#pragma`.

A comment behind the previous statement on that statement's line belongs to that line, whatever its delimiters are and whichever token's trivia holds it (SHARED-COMMENT-013), so a directive on the next line still opens the gap. When the first such trivia is a comment on a line of its own, this requirement does not apply, also when a directive follows the comment: the blank line goes above that comment (SHARED-STMT-004), and the comments and directives below it stay as written. A gap whose leading trivia holds no directive is placed by SHARED-STMT-004 alone.

Why: A directive opens or closes a conditional region, or changes the compiler's state for the code behind it. A blank line inserted in front of it lands inside the region of the directive above — inside the `#else` branch in front of `#endif`, for example — or separates the directive from the code the author grouped with it. Behind the last directive, the blank line separates what the rule asks it to separate: the statement, with the comments that describe it, from what comes before. For a gap that a directive opens, the formatter puts the blank line it inserts in front of the statement in the same place (FMT-BLANK-016), and so do the fixes that insert a blank line after a closing brace (SHARED-AFTERBRACE-001). A gap that a comment opens is different: the formatter separates that comment with a blank line above it (FMT-BLANK-011), which already separates the statement, so it inserts none behind the directive; the fix's blank line above the comment is the same one, so the fix gives the formatter's output, clears RH5020 on that comment, and the gap ends with one blank line whichever of the RH5020 and statement fixes runs first.

Example — RH5002, behind a conditional group whose branch the build does not compile, behind an `#endif` that closes the branch the previous statement stands in, and inside the branch an `#if` opens:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if NEVER
        a--;
#endif
        // why
        {|RH5002:if|} (a > 0)
        {
        }
    }

    void N(int a)
    {
#if NEVER
        a--;
#else
        a++;
#endif
        // why
        {|RH5002:if|} (a > 0)
        {
        }
    }

    void O(int a)
    {
        a++;
#if !NEVER
        // why
        {|RH5002:if|} (a > 0)
        {
        }
#endif
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;
#if NEVER
        a--;
#endif

        // why
        if (a > 0)
        {
        }
    }

    void N(int a)
    {
#if NEVER
        a--;
#else
        a++;
#endif

        // why
        if (a > 0)
        {
        }
    }

    void O(int a)
    {
        a++;
#if !NEVER

        // why
        if (a > 0)
        {
        }
#endif
    }
}
```

Example — RH5002, both sides of the condition: in `M` a comment on its own line opens the gap, so the blank line goes above it (SHARED-STMT-004); in `N` and `O` the comments `// t` and `/// t` belong to the previous statement's line, the directive opens the gap, and the blank line goes behind it:

```csharp
class C
{
    void M(int a)
    {
        a++;
        // first
#pragma warning disable CS0168
        // second
        {|RH5002:if|} (a > 0)
        {
        }
    }

    void N(int a)
    {
        a++; // t
#pragma warning restore CS0168
        // second
        {|RH5002:if|} (a > 0)
        {
        }
    }

    void O(int a)
    {
        a++; /// t
#pragma warning restore CS0168
        // second
        {|RH5002:if|} (a > 0)
        {
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        // first
#pragma warning disable CS0168
        // second
        if (a > 0)
        {
        }
    }

    void N(int a)
    {
        a++; // t
#pragma warning restore CS0168

        // second
        if (a > 0)
        {
        }
    }

    void O(int a)
    {
        a++; /// t
#pragma warning restore CS0168

        // second
        if (a > 0)
        {
        }
    }
}
```

Example — RH5008:

```csharp
class C
{
    int M(int a)
    {
        a++;
#pragma warning disable CS0168
        // result
        {|RH5008:return|} a;
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        a++;
#pragma warning disable CS0168

        // result
        return a;
    }
}
```

### SHARED-STMT-007 — A moved statement takes the column one level below the line its list opens on

The statement blank-line fixes (SHARED-STMT-004), the RH3208 fix where it moves the statement behind the converted local function, the RH5103 fix, and the RH5011 fix where it moves the statement off the `break` line MUST indent a statement of a block or of a switch section that they move to the start of a new line with the whitespace that stands in front of the first character of the line on which the statement's list opens that is not whitespace, as that line stands in the document and copied as SHARED-FIX-016 states, followed by one indentation level, four spaces (FMT-INDENT-001). The moved statement starts four columns right of that line's first character that is not whitespace. The line on which the list opens is:

- for a statement of a block, the line on which the block's `{` stands, whatever stands in front of the `{` on that line: the header of the `if` whose body the block is, a lambda's parameters and `=>`, a sibling of the block's owner, or a `case` label in front of the owner;
- for a statement of a switch section, the line on which the section's first label starts — the line of its `case` or `default` keyword — also when that label continues on further lines, and whatever stands in front of that keyword on its line: a label or a statement of another section, or the `switch` statement's `{`.

The first character of a line that is not whitespace is taken whatever it belongs to: code of the list's own nesting level, code of another nesting level — the `case` label in front of a block's owner, a statement of another section, the `switch` statement in front of its `{` —, a comment that starts on that line, the rest of a comment that starts on an earlier line, or the rest of a verbatim, raw, or interpolated string literal that starts on an earlier line. The column depends on nothing else — not on the line on which the statement in front of the moved one starts, not on the columns of the list's other statements, and not on whether the list lies inside an object initializer or an anonymous object — so these fixes are never withheld for lack of a column. The fix moves no other line (SHARED-FIX-006): a statement of the list that stands in another column keeps it. Each rule's spec states when its fix moves a statement and when it is withheld. Other fixes that put a statement on a line of its own, such as those that lay a block out through the formatter, are not covered here; their specs state the column.

Why: Every statement list opens on a line, and a fix that moves one statement changes only the gap in front of it, never that line, so the column exists for every input. Where that line starts with the block's `{`, the block's owner, or the section's first label, laid out as the formatter lays them out, one level below it is where the formatter puts the list's statements (FMT-INDENT-002, FMT-INDENT-003). Where it starts with code of another nesting level, or inside a string literal that started on an earlier line, the formatter's column for the list differs, and where it starts inside a comment that started on an earlier line, the formatter gives the list no column, because it refuses the document (FMT-UNSUP-026); the moved statement still follows the line as written, whatever starts it, because finding the list's column from that code would count nesting levels as the formatter does and repeat its indentation in the fix, and these lines are rare: RH5402 reports the `{` of a block that SHARED-BLOCK-001 names when it stands behind other code on its line and the block spans several lines, the formatter puts a section that follows another section on a line of its own (FMT-BREAK-033), although RH5103 does not report the label or the statement behind it in `break; case 2: M();` (RH5103-001), and a block that opens behind the end of a multi-line comment or string needs both on one line. The maintainer decided this. The line on which the statement in front of the moved one starts holds no column of the list: it may start with the embedded statement of an `if`, the rest of a comment, a wrapped argument, a nested statement, a closing brace, or a label's continuation, each with a layout of its own, and a statement of the list that stands off the list's column would pass its error on to the moved one. The line is read as it stands rather than as formatting the document would place it, because the fix does not move it, and the moved statement stays next to the code the reader sees. The whitespace is copied from that line, because one mechanism serves every line. The maintainer decided this.

Example — inside an object initializer, behind two statements on one line and next to a statement that stands two columns right of the list's column, for RH5002:

```csharp
class Holder
{
    public System.Action<int> A { get; set; }

    public System.Action<int> B { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                value++; value++; {|RH5002:if|} (value > 2) { }
            },
            B = value =>
            {
                  value++; {|RH5002:if|} (value > 2) { }
            },
        };
    }
}
```

```csharp
class Holder
{
    public System.Action<int> A { get; set; }

    public System.Action<int> B { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                value++; value++;

                if (value > 2) { }
            },
            B = value =>
            {
                  value++;

                if (value > 2) { }
            },
        };
    }
}
```

Both `if` statements take column 16, one level below the line of their block's `{`.

Example — `→` marks a tab. A line on which the list opens that begins inside a comment, behind a tab, in an interpolated string that spans lines, where RH5104 does not report the comment (RH5104-002), for RH5002:

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M(int a) => $"""
        {N(() => /* a
→*/ { a++; {|RH5002:if|} (a > 0) { } return a; })}
        """;
}
```

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M(int a) => $"""
        {N(() => /* a
→*/ { a++;

     if (a > 0) { } return a; })}
        """;
}
```

The moved `if` starts behind five spaces: one for the tab (SHARED-FIX-016), and the four of one indentation level.

Example — a lambda's block laid out under the lambda (FMT-INDENT-028), a block whose `{` stands behind the `if` that owns it, a section whose first label stands behind another section's label, and a section whose first label stands behind the `switch` statement's `{`, for RH5002:

```csharp
using System;

class C
{
    void M(int a)
    {
        Action<int> f = value =>
                        {
                            value++; {|RH5002:if|} (value > 0) { }
                        };

        if (a > 0) {
            a++; {|RH5002:if|} (a > 1) { }
        }

        switch (a)
        {
            case 1: break; case 2: a++; {|RH5002:if|} (a > 2) { }
                break;
        }

        switch (a) { case 3: a++; {|RH5002:if|} (a > 3) { } break; }
    }
}
```

```csharp
using System;

class C
{
    void M(int a)
    {
        Action<int> f = value =>
                        {
                            value++;

                            if (value > 0) { }
                        };

        if (a > 0) {
            a++;

            if (a > 1) { }
        }

        switch (a)
        {
            case 1: break; case 2: a++;

                if (a > 2) { }
                break;
        }

        switch (a) { case 3: a++;

            if (a > 3) { } break; }
    }
}
```

Example — inside an object initializer, statements that stand behind a `case` label that continues on a second line, with the continuation one level deeper than the label in the first section and in the label's column in the second; the column follows the line on which each label starts, for RH5029:

```csharp
class Holder
{
    public System.Func<int, int> F { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            F = value =>
            {
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1); {|RH5029:var|} y = 1; return y;
                    case 2 when
                    Check(value): Method(2); {|RH5029:var|} z = 2; return z;
                    default:
                        return 0;
                }
            },
        };
    }

    static bool Check(int value)
    {
        return value > 0;
    }

    static void Method(int value)
    {
    }
}
```

```csharp
class Holder
{
    public System.Func<int, int> F { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            F = value =>
            {
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1);

                        var y = 1; return y;
                    case 2 when
                    Check(value): Method(2);

                        var z = 2; return z;
                    default:
                        return 0;
                }
            },
        };
    }

    static bool Check(int value)
    {
        return value > 0;
    }

    static void Method(int value)
    {
    }
}
```

Example — lines on which a list opens that start with code of another nesting level, with the rest of a block comment, and with the rest of a verbatim string, for RH5002:

```csharp
using System;

class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1: if (a > 0) {
                a++; {|RH5002:if|} (a > 1) { }
            }
                break;
        }

        /* note
  end */ if (a > 0) {
            a++; {|RH5002:if|} (a > 2) { }
        }

        var s = @"abc
  def" + F(() => {
            int value = 1; {|RH5002:if|} (value > 0) { }
        });
    }

    static string F(Action a) => "";
}
```

```csharp
using System;

class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1: if (a > 0) {
                a++;

                if (a > 1) { }
            }
                break;
        }

        /* note
  end */ if (a > 0) {
            a++;

      if (a > 2) { }
        }

        var s = @"abc
  def" + F(() => {
            int value = 1;

      if (value > 0) { }
        });
    }

    static string F(Action a) => "";
}
```

The first `if` takes column 16, one level below the column of `case` (12), whatever stands behind the label on that line. The second and third take column 6, one level below the column of `end` and of `def` (2), the first characters of their lines that are not whitespace.
