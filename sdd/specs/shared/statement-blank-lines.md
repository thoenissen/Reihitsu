# Shared — Blank line before a statement

| | |
|---|---|
| ID prefix | SHARED-STMT |
| Status | Active |
| Code owners | `StatementShouldBePrecededByABlankLineAnalyzerBase<TStatement>`, `StatementShouldBePrecededByABlankLineCodeFixProviderBase`, `BlankLineCodeFixUtilities` |
| Uses | SHARED-BLANK-001, FMT-BLANK-001, FMT-BLANK-011, FMT-BLANK-016, FMT-INDENT-003, SHARED-AFTERBRACE-001, SHARED-DIAG-011, SHARED-FIX-008 |

This spec covers the rules that ask for a blank line in front of one kind of statement: when such a statement is reported, which statements are never checked, and what the code fix inserts. Each rule that uses this spec names its statement kind, where its diagnostic is located, and any exception of its own. The formatter's counterpart is FMT-BLANK-001.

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

- When comments stand directly above the statement on lines of their own, the blank line MUST go above the first of them. When the gap holds a preprocessor directive, the first trivia of the statement's leading trivia that is neither whitespace nor a line break decides: when it is a comment, the blank line goes above that comment, and the directives and comments below it stay as written; when it is a directive, the blank line goes behind the last directive, above the comments below it (SHARED-STMT-006).
- When a comment that ends on the statement's line in front of the statement starts a line — the statement's own line, or an earlier line when the comment spans several lines — the blank line MUST go above the line on which that comment starts, and the comment stays in front of the statement. This holds for a block comment too.
- When a comment that ends on the statement's line in front of the statement starts behind the statement before it, so that every line break between the two statements lies inside that comment, the fix MUST move the statement to a new line below the comment's last line, with the blank line above it. The comment keeps its text and its place, and no whitespace stays at the end of its last line.

When the statement shares its line with the statement before it, the fix MUST move it to a new line. A statement the fix moves MUST be indented like the statements of its block or switch section:

- Outside an object initializer or anonymous object, it takes the column of its nesting depth, the column in which the formatter puts the statements of its block or switch section (FMT-INDENT-003).
- Inside an object initializer or anonymous object, it takes the column at which the statements of its block or switch section start their lines as written. The fix reads that column from the text and does not predict how the formatter lays out the initializer.

Both hold whether the statement it follows starts its line or not — also when the statement it follows stands behind a `case` label on the last line of that label, such as a label whose `when` clause continues on a second line: the moved statement then takes the column of the section's statements, such as the column of the `break;` below it, not a column read from the label's continuation line. Inserted line breaks MUST use the line ending SHARED-FIX-008 specifies.

Inside an object initializer or anonymous object, the fix reads that column from the line on which the statement it follows — the statement before it in the same block or switch section — starts. A token starts a line when nothing stands in front of it on that line but whitespace and comments whose text starts on that same line; a line's column is the column of its first character that is not whitespace. The fix gives a column only when one of these starts that line:

- the first token of a statement of the same block, or of a statement of any section of the same switch — the statement it follows or an earlier one: the moved statement takes that line's column;
- the first token of a label of any section of the same switch: the moved statement takes the column one indentation level deeper than that line's;
- a token inside a label of any section of the same switch behind the label's first token, so that the line is a continuation line of the label: the moved statement takes the column of another statement of its own switch section that starts its line, such as a `break;` below.

A statement counts here only when it is a statement of the block's or section's own list, not a statement nested inside one of them. In every other case the fix MUST NOT be offered for a statement it would move, and the diagnostic is still reported: when that line starts with the rest of a comment whose text starts on an earlier line, such as the last line of a multi-line block comment, with a wrapped continuation of an earlier statement, with a statement nested inside an earlier one such as the unbraced body of an `if`, or with the closing brace of an earlier block, and when it is a continuation line of a label and no statement of the reported statement's own section other than the reported one starts its line — a statement of another section does not count. A statement the fix does not move keeps the fix wherever it stands.

Why: A comment directly above the statement describes it, so it stays with the statement; putting the blank line between them would leave the comment describing the code above. A comment that starts behind the statement before it belongs to that statement's line, so the statement moves out from behind it, as the formatter does. The fix changes only the gap in front of the statement. The statement belongs to the same list as the one it follows, so it takes that list's column; a column read from a line that a label's continuation leads is the label's, not the list's. Inside an initializer, the formatter's column depends on how it anchors the whole initializer, which a fix of one gap cannot know without predicting the indentation phase; the column of the list as written is the one the reader sees next to the moved statement. Only a line that a statement or a label of the list starts holds the list's column as written — a comment that starts on that line in front of it belongs to that line and does not move it, and the sections of one switch share one column for their statements and one for their labels; the whitespace in front of anything else — the tail of a comment that starts on an earlier line, a wrapped argument, a nested statement, a closing brace, a label's continuation — is that construct's layout, and any column the fix derived from it would be a prediction. When the section's statements stand only behind a label that spans lines, the text holds no column of the section at all. The class is rare — the statement the fix would move shares its line with another statement, an RH5103 violation already — so the fix is withheld for the whole class, keyed on what starts the line, rather than taught to predict the formatter construct by construct (`sdd/policy.md`, *Code-fix coverage*).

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

Example — a comment that ends on the statement's line: a block comment that starts the statement's line, a comment that starts an earlier line, and a comment that starts behind the statement before it, for RH5002:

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

        a++; /* a
        b */ {|RH5002:if|} (a > 3) { }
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

        a++; /* a
        b */

        if (a > 3) { }
    }
}
```

Example — inside an object initializer, the statement follows a statement that stands behind a `case` label spanning two lines, for RH5029:

```csharp
class Holder
{
    public System.Action<int> A { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1); {|RH5029:var|} y = 1;
                        break;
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
    public System.Action<int> A { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1);

                        var y = 1;
                        break;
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

`var y = 1;` takes the column of the section's statements as written, the column of `break;`, not one level deeper than the label's continuation line. The same input in a method body, outside an initializer, gives the same column, there as the column of the statement's nesting depth.

Example — inside an object initializer, the statement follows a statement behind a `case` label's continuation line, and no other statement of the section starts its own line; the continuation is one level deeper than the label in the first section and in the label's column in the second. RH5029 reports both, and no code fix is offered:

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

Example — inside an object initializer, the statement follows a statement that starts on the last line of a block comment, so no statement or label starts that line. RH5002 reports the `if`, and no code fix is offered:

```csharp
class Holder
{
    public System.Action<int> A { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                value++; /* x
                        y */ value++; {|RH5002:if|} (value > 2) { }
            },
        };
    }
}
```

Had `value++; value++; if (value > 2) { }` stood on one line that `value++;` starts, or `/* x */ value++; value++; if (value > 2) { }` with a block comment that starts on that line, the fix would be offered and the `if` would take the column of that line.

Example — inside an object initializer, the statement follows a statement that starts a line behind a comment that starts on that line, and the line holds a label and a statement of another section. RH5029 reports the declaration, and the fix moves it to the column of the line on which `Method(1);` starts, one level deeper for a line that a label starts:

```csharp
internal class C
{
    private readonly Config _config = new Config
    {
        Handler = value =>
        {
            switch (value)
            {
                case 0:
                    /* note */ Method(1); {|RH5029:var|} y = 1;
                    break;
                case 1: break; case 2: Method(1); {|RH5029:var|} z = 1;
                    break;
            }
        }
    };

    private static void Method(int value)
    {
    }
}

internal sealed class Config
{
    public System.Action<int> Handler { get; set; }
}
```

After the fix:

```csharp
internal class C
{
    private readonly Config _config = new Config
    {
        Handler = value =>
        {
            switch (value)
            {
                case 0:
                    /* note */ Method(1);

                    var y = 1;
                    break;
                case 1: break; case 2: Method(1);

                    var z = 1;
                    break;
            }
        }
    };

    private static void Method(int value)
    {
    }
}

internal sealed class Config
{
    public System.Action<int> Handler { get; set; }
}
```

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

When the first trivia in the leading trivia of the reported statement's first token that is neither whitespace nor a line break is a preprocessor directive, the code fix MUST insert the line break of SHARED-STMT-004 directly behind the last directive trivia in that leading trivia — behind the line break that ends the directive's line — and MUST NOT insert a blank line directly in front of a directive. The blank line therefore stands below the last directive and above the comments between that directive and the statement; a statement whose last trivia in front of it is a directive is not reported (SHARED-STMT-003), so at least one comment always stands there. Everything in the leading trivia in front of the last directive — earlier directives, the disabled text of a branch the build does not compile, comments between two directives — stays as written, and no blank line is inserted among it. This holds for every directive kind, because the boundary is the directive trivia itself: a directive that ends a whole conditional group in front of the statement, such as `#endif` behind a branch the build compiles or one it does not; a directive that opens the branch the statement stands in, such as `#if`; and a directive that changes the compiler's state, such as `#pragma`.

The condition is read from the statement's leading trivia alone. A comment behind the previous statement on that statement's line is trailing trivia of the previous statement's last token, not part of the gap's leading trivia, so a directive on the next line still opens the gap. When the first such trivia is a comment on a line of its own, this requirement does not apply, also when a directive follows the comment: the blank line goes above that comment (SHARED-STMT-004), and the comments and directives below it stay as written. A gap whose leading trivia holds no directive is placed by SHARED-STMT-004 alone.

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

Example — RH5002, both sides of the condition: in `M` a comment on its own line opens the gap, so the blank line goes above it (SHARED-STMT-004); in `N` the comment `// t` is the previous statement's trailing trivia, the directive opens the gap, and the blank line goes behind it:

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
