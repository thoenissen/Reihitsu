# Shared — Blank line inserted after a closing brace

| | |
|---|---|
| ID prefix | SHARED-AFTERBRACE |
| Status | Active |
| Code owners | — |
| Uses | RH5104-002, SHARED-BLANK-003, FMT-BLANK-005, FMT-PIPE-010, FMT-UNSUP-026, SHARED-FIX-008, SHARED-FIX-017, SHARED-STMT-004, SHARED-STMT-007, RH5030-003, SHARED-COMMENT-013 |

This spec covers where a code fix puts the blank line that SHARED-BLANK-003 requires between a statement ending with `}` and the next statement of the same block or switch section — the RH5030 fix, which inserts it for the diagnostic it corrects, and the RH3208 fix, which inserts it after the block it creates. Whether the blank line is needed is SHARED-BLANK-003; each rule's spec states when its fix inserts one.

## Non-goals

- Whether a blank line is required — `shared/blank-line-spacing.md`.
- Blank lines that code fixes insert in other places, such as in front of a statement of a particular kind — `shared/statement-blank-lines.md`.

## Requirements

### SHARED-AFTERBRACE-001 — The blank line goes directly before the next statement

When a line break outside any comment stands between the closing brace and the next statement, the code fix MUST insert one line break, in the line ending SHARED-FIX-008 specifies, directly behind the first of those line breaks, or directly after the last preprocessor directive between the two when there is one. A comment that starts behind the brace belongs to the brace's line, whatever its delimiters are (SHARED-COMMENT-013): it stays behind the brace as written, with the later lines of a `///` comment, and the blank line goes below it. Only the RH3208 fix, which formats the code it writes, changes the end of the comment's lines, as FMT-PIPE-010 states. A comment on a line of its own between the brace and the statement stays directly above the statement, below the new blank line, and a directive stays directly below the brace's line.

Why: A comment on a line of its own describes the statement that follows it, so it stays with that statement; a comment behind the brace is a remark on the block that ends there. A blank line in front of a directive would land inside the region the directive opens or closes; behind the directive it separates the statement without moving the directive (FMT-BLANK-005 makes the same choice).

Example — RH5030:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        {|RH5030:}|}
        a++;
        if (a > 0)
        {
            a++;
        {|RH5030:}|} // note
        // next
        a++;
        if (a > 0)
        {
        {|RH5030:}|}
#pragma warning disable CS0168
        a++;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }

        a++;
        if (a > 0)
        {
            a++;
        } // note

        // next
        a++;
        if (a > 0)
        {
        }
#pragma warning disable CS0168

        a++;
    }
}
```

Example — `///` and `/** */` comments behind the brace and on a line of their own, for RH5030:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        {|RH5030:}|} /// note
        a++;
        if (a > 0)
        {
            a++;
        {|RH5030:}|} /** note */
        /// next
        a++;
        if (a > 0)
        {
            a++;
        {|RH5030:}|}
        /** next */
        a++;
        if (a > 0)
        {
        {|RH5030:}|} /// note
#pragma warning disable CS0168
        a++;
    }
}
```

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
        if (a > 0)
        {
            a++;
        } /** note */

        /// next
        a++;
        if (a > 0)
        {
            a++;
        }

        /** next */
        a++;
        if (a > 0)
        {
        } /// note
#pragma warning disable CS0168

        a++;
    }
}
```

Example — a `///` comment behind the converted local function, for RH3208, in an interpolated string that spans lines, where RH5104 does not report the comment (RH5104-002):

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M(int a) => $"""
        {F(() =>
        {
            int L(int x) {|RH3208:=> x|}; /// local
            return L(a);
        })}
        """;
}
```

```csharp
using System;

class C
{
    static int F(Func<int> f) => f();

    string M(int a) => $"""
        {F(() =>
        {
            int L(int x)
            {
                return x;
            } /// local

            return L(a);
        })}
        """;
}
```

Outside such a string, the fix would split the line that the comment shares with the function:

```csharp
class C
{
    int F(int a)
    {
        int L(int x) {|RH3208:=> x|}; /// local
        return L(a);
    }
}
```

is reported, and no code fix is offered (SHARED-FIX-017).

Example — RH3208, after the block its fix creates:

```csharp
class C
{
    int M()
    {
        int Twice(int x) {|RH3208:=> x * 2|};
        // Use it.
        return Twice(1);
    }

    int N()
    {
        int Twice(int x) {|RH3208:=> x * 2|};
#pragma warning disable CS0168
        return Twice(1);
    }
}
```

```csharp
class C
{
    int M()
    {
        int Twice(int x)
        {
            return x * 2;
        }

        // Use it.
        return Twice(1);
    }

    int N()
    {
        int Twice(int x)
        {
            return x * 2;
        }
#pragma warning disable CS0168

        return Twice(1);
    }
}
```

### SHARED-AFTERBRACE-002 — A statement behind a comment that holds every line break moves below it

When at least one line break stands between the closing brace and the next statement and every such line break lies inside a comment, so that the statement starts behind the comment on the comment's last line, the RH3208 code fix MUST move the statement onto a new line below the comment's last line, with exactly one blank line in front of it, with the indentation SHARED-STMT-007 states. The comment keeps its text and its place behind the brace, and no whitespace stays at the end of its last line. Inserted line breaks MUST use the line ending SHARED-FIX-008 specifies. The RH5030 code fix withholds itself there instead (RH5030-003).

Why: Inserting only a line break in front of the statement would land behind the comment, leave whitespace at the end of its line, and start the statement at the first column. Moving the statement out from behind the comment gives the output that the statement blank-line fixes give for a statement behind a comment that starts behind the statement before it (SHARED-STMT-004). The formatter gives no layout to follow here: it refuses a document with code behind the closing line of a comment that spans several lines (FMT-UNSUP-026). The moved statement is indented as the statements the statement blank-line fixes move do (SHARED-STMT-007).

Example — RH3208, in an interpolated string that spans lines, where RH5104 does not report the comment (RH5104-002):

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M() => $"""
        {N(() => { int L() {|RH3208:=> 1|}; /* a
        b */ return L(); })}
        """;
}
```

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M() => $"""
        {N(() => { int L()
                   {
                       return 1;
                   } /* a
        b */

            return L(); })}
        """;
}
```

Outside such a string, the comment shares its last line with the statement, which the fix would move:

```csharp
class C
{
    void M()
    {
        int L() {|RH3208:=> 1|}; /* a
        b */ L();
    }
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

A gap with no line break at all is outside this requirement, even when a comment stands in it: the statement stays behind the comment on the closing brace's line.

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M() => $"""
        {N(() => { int L() {|RH3208:=> 1|}; /* a */ return L(); })}
        """;
}
```

```csharp
using System;

class C
{
    static int N(Func<int> f) => f();

    string M() => $"""
        {N(() => { int L()
                   {
                       return 1;
                   } /* a */ return L(); })}
        """;
}
```

Example — inside an object initializer, the local function stands on the continuation line of a wrapped argument list; the moved statement takes column 20, one level below the line of its block's `{`, for RH3208:

```csharp
using System;

class Holder
{
    public Func<int, string> F { get; set; }
}

class C
{
    static int N(Func<int> f) => f();

    Holder Create()
    {
        return new Holder
        {
            F = value => $"""
                {N(() =>
                {
                    var a = Add(value,
                                1); int M() {|RH3208:=> 1|}; /* a
                    b */ M();

                    return a;
                })}
                """,
        };
    }

    static int Add(int left, int right)
    {
        return left + right;
    }
}
```

```csharp
using System;

class Holder
{
    public Func<int, string> F { get; set; }
}

class C
{
    static int N(Func<int> f) => f();

    Holder Create()
    {
        return new Holder
        {
            F = value => $"""
                {N(() =>
                {
                    var a = Add(value,
                                1); int M()
                                    {
                                        return 1;
                                    } /* a
                    b */

                    M();

                    return a;
                })}
                """,
        };
    }

    static int Add(int left, int right)
    {
        return left + right;
    }
}
```
