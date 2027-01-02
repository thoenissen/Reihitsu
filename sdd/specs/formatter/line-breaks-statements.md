# Formatter — Line breaks: statements

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakBlockRewriter`, `LineBreakContainedBlockRewriter`, `SwitchCaseWhenLineBreakRewriter` |
| Uses | FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-003, FMT-BLANK-004, FMT-BLANK-005, FMT-DOC-001, FMT-DOC-003, FMT-DOC-014, FMT-INDENT-003, FMT-INDENT-004, FMT-PIPE-010, FMT-PIPE-025, FMT-PIPE-026, FMT-PIPE-045, FMT-STRUCT-001, FMT-STRUCT-003, FMT-STRUCT-017, FMT-SWITCH-001, FMT-SWITCH-003, FMT-UNSUP-026, SHARED-BLANK-008, SHARED-BLANK-009, SHARED-STMT-001 |

This spec covers the line breaks of blocks, statements, and switch statements: brace placement, chained keywords, one statement per line, switch braces, the lines that switch sections, their labels, and their first statements start, comments behind a block statement's head, and `case … when` guards. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.
- The body of an `if` or an `else` that FMT-STRUCT-001 leaves without braces keeps the line breaks the author wrote, and an `else if` stays on its `else`'s line. FMT-BREAK-073 and FMT-BREAK-074 decide the embedded statements of the other statements that have one.
- The line break between a label's colon and the statement it labels is kept as the author wrote it: a statement behind a label stays on the label's line, and a statement below it stays there (FMT-SPACE-042). The opening brace of a block behind a label starts its own line (FMT-BREAK-002).

## Requirements

### FMT-BREAK-002 — Braces start their own line

The opening and the closing brace of every namespace, type — a union declaration included —, extension block, member body, accessor body, statement block, lambda or anonymous-method block, local function, and switch statement MUST each start their own line, and the first token after an opening brace MUST start a new line. An empty body MUST therefore span two lines. Behind a comment, the opening brace of a block that is the first statement of a switch section goes where FMT-BREAK-103 states, on its own line or not.

This holds for the node a node-level entry point formats as it holds for a document: when the target is a member body, a block, or an event's accessor list, its braces are placed, whether the declaration that owns it lies inside the formatted node or not.

Why: The repository uses Allman style throughout: a brace on its own line makes the extent of every scope visible at the left margin. An empty `{ }` is expanded too, so a body looks the same before and after its first statement is added. A node-level entry point formats its target as part of a document (FMT-PIPE-010), so the braces of a body it is given are its own to place, as they are when the whole file is formatted.

Example:

```csharp
namespace N {
    class C {
        void M() {
            Action a = () => { Foo(); };
        }

        void N() { }
    }
}
```

```csharp
namespace N
{
    class C
    {
        void M()
        {
            Action a = () =>
                       {
                           Foo();
                       };
        }

        void N()
        {
        }
    }
}
```

Example — `FormatNodeInDocumentAsync` with the body block of `M` as target:

```csharp
class C
{
    void M()
    { Foo(); }
}
```

```csharp
class C
{
    void M()
    {
        Foo();
    }
}
```

The same holds for the body of a constructor and of a local function, and for the accessor list of an event, each as the target.

Example — a union declaration's braces are placed as a class's are, and its members start their own lines (FMT-BREAK-007):

```csharp
union U(int, string) { public int X => 1; }
```

```csharp
union U(int, string)
{
    public int X => 1;
}
```

Example — an extension block's braces are placed as a class's are, whether they share a line with its header, its members, or both, and its members start their own lines (FMT-BREAK-007):

```csharp
static class E
{
    extension(string s) { public int Len => s.Length; }

    extension(int value) {
        public int Twice => value * 2;
        public int Thrice => value * 3; }
}
```

```csharp
static class E
{
    extension(string s)
    {
        public int Len => s.Length;
    }

    extension(int value)
    {
        public int Twice => value * 2;

        public int Thrice => value * 3;
    }
}
```

Example — an empty extension block spans two lines; FMT-STRUCT-017 does not turn it into a semicolon:

```csharp
static class E
{
    extension(long value) { }
}
```

```csharp
static class E
{
    extension(long value)
    {
    }
}
```

### FMT-BREAK-003 — A comment behind an opening brace stays there

When a comment follows an opening brace on the same line, the formatter MUST keep it on the brace's line and break the line behind it. This holds for an ordinary comment and for a documentation comment that documents nothing (FMT-DOC-003). A documentation comment that documents the declaration behind the brace does not stay: FMT-DOC-001 moves it onto a line of its own before this phase runs. A comment between a declaration and its opening brace MUST stay where it is and the brace MUST start the next line.

Why: Moving the brace onto its own line is a layout decision; moving the comment would be a content decision the formatter cannot make (FMT-BREAK-001). A comment that documents the first member of a type belongs to that member and not to the brace.

Example:

```csharp
class C
{
    void M() /* c */ {
        Foo();
    }

    void O() { /* c */ }

    void P() { /** d */ Foo(); }

    void Foo()
    {
    }
}
```

```csharp
class C
{
    void M() /* c */
    {
        Foo();
    }

    void O()
    { /* c */
    }

    void P()
    { /** d */
        Foo();
    }

    void Foo()
    {
    }
}
```

The other side — both comments document the member behind the brace:

```csharp
class C
{ /** a */
    int _a;
}

class D { /** b */ int _b; }
```

```csharp
class C
{
    /** a */
    int _a;
}

class D
{
    /** b */ int _b;
}
```

### FMT-BREAK-004 — Chained keywords start their own line

`else`, `catch`, `finally`, and the `while` of a `do` statement that follows a block's closing brace MUST start their own line. An `else` behind a body of its `if` that gets no braces (FMT-STRUCT-003, FMT-PIPE-045) MUST start its own line as well; the body keeps the author's line breaks.

Why: With Allman braces, `} else {` would put a keyword between two braces on one line; each part of a compound statement starts at the left margin instead, like its braces.

Example:

```csharp
class C
{
    void M(bool a)
    {
        if (a) {
            Foo();
        } else {
            Bar();
        }

        try {
            Foo();
        } catch (Exception) {
            Bar();
        } finally {
            Baz();
        }

        do {
            Foo();
        } while (a);
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            Foo();
        }
        else
        {
            Bar();
        }

        try
        {
            Foo();
        }
        catch (Exception)
        {
            Bar();
        }
        finally
        {
            Baz();
        }

        do
        {
            Foo();
        }
        while (a);
    }
}
```

Example — an `else` behind a body that a conditional group keeps without braces:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a) M(a,
#if !X
                 b); else b++;
#else
                 0); else b--;
#endif
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a) M(a,
#if !X
                 b);
        else
        {
            b++;
        }
#else
                 0); else b--;
#endif
    }
}
```

### FMT-BREAK-005 — A comment behind an `if` condition moves above the `if`

Status: Retired — the maintainer decided that a comment behind the condition of an `if` stays where the author wrote it, as it does behind the head of every other block statement; FMT-BREAK-036 states the rule.

### FMT-BREAK-006 — One statement per line

Every statement other than an empty statement (`;`) that follows another statement of the same list — the statements of a block, the statements of a switch section, or the top-level statements of a file — MUST start its own line, also when the statement in front of it is an empty statement. A comment that trailed the previous statement MUST stay on that statement's line. An empty statement behind another statement, an empty one included, MUST be left as written, so empty statements in a row on one line stay together, unless a requirement of FMT-BLANK asks for a blank line between the two (FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-003, FMT-BLANK-004, FMT-BLANK-005): then it MUST start its own line too. The line break carries no blank line; where a requirement of FMT-BLANK asks for one, the blank-line phase, which runs after this phase, adds only the blank line. The first statement of a block starts its line behind the opening brace (FMT-BREAK-002), and the first statement of a switch section behind the section's labels (FMT-BREAK-035), and the first top-level statement that is not empty starts its line as every member of the compilation unit does (FMT-BREAK-007).

No statement stands behind the closing `*/` of a comment that spans several lines, on that comment's last line: the formatter refuses such an input (FMT-UNSUP-026). A `/** */` comment written behind code documents nothing in front of a statement and stays behind that code (FMT-DOC-003), as a `/* */` comment does (FMT-DOC-014).

Why: One statement per line keeps every statement visible at the left margin and gives each its own line in diffs and stack traces. A statement behind an empty one is a statement like every other, and behind a stray `;` it is as easily overlooked, so the maintainer decided that it starts its own line. An empty statement behind another statement is left alone because splitting it off only moves a stray `;` around. The maintainer decided the same for an empty statement behind an empty one: a line that holds nothing but a `;` helps nobody. Where a statement rule asks for a blank line between the two, the pair is separated anyway — the analyzer rules that use SHARED-STMT-001 report a statement on its predecessor's line too, and a blank line can stand only between two lines — and the line break is this phase's, so the blank-line phase writes no line break that ends a statement's line and the switch-brace phase measures the section on the lines it keeps (FMT-SWITCH-003, FMT-PIPE-025). Which pairs a statement rule separates is read from the one statement of that rule that the blank-line phase applies, not from a copy of it.

Example:

```csharp
class C
{
    void M()
    {
        Foo(); Qux();
        Bar(); /* d */ Baz();
        ; Foo();
    }
}
```

```csharp
class C
{
    void M()
    {
        Foo();
        Qux();
        Bar(); /* d */
        Baz();
        ;
        Foo();
    }
}
```

Example — an empty statement behind another statement stays, and what stands behind it starts its own line: a local function with its attribute list, a block, a statement behind a comment, and the statement of a switch section, whose empty first statement stays on the label's line (FMT-BREAK-035):

```csharp
class C
{
    void M(int i)
    {
        i++; ;
        i++; ; i--;
        ; /* c */ i++;
        ; { i--; }

        ; [A]
        void L()
        {
        }

        ; void N()
        {
        }

        switch (i)
        {
            case 1: ; break;
        }
    }
}

class AAttribute : System.Attribute;
```

```csharp
class C
{
    void M(int i)
    {
        i++;;
        i++;;
        i--;
        ; /* c */
        i++;
        ;
        {
            i--;
        }

        ;
        [A]
        void L()
        {
        }

        ;
        void N()
        {
        }

        switch (i)
        {
            case 1: ;
                break;
        }
    }
}

class AAttribute : System.Attribute;
```

Example — empty statements in a row stay together, and only other code behind them starts its own line; two that already stand on lines of their own stay there. The braces of the switch are FMT-SWITCH-001's, because an empty statement counts as a statement of its section (FMT-SWITCH-003):

```csharp
class C
{
    void M(int i)
    {
        ; ;
        i++; ; ;
        i--; ; ; i++;
        ;
        ;

        switch (i)
        {
            case 1:
                i++; ; ; break;
            case 2: ; ; break;
        }
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        ;;
        i++;;;
        i--;;;
        i++;
        ;
        ;

        switch (i)
        {
            case 1:
                {
                    i++;;;
                }
                break;

            case 2:
                {
                    ;;
                }
                break;
        }
    }
}
```

Example — empty top-level statements in a row, in front of a statement and of a type (FMT-BREAK-007):

```csharp
using System;

Console.WriteLine("a"); ; ;
Console.WriteLine("b"); ; ; Console.WriteLine("c");
; ; class C;
```

```csharp
using System;

Console.WriteLine("a");;;
Console.WriteLine("b");;;
Console.WriteLine("c");
;;

class C;
```

Example — top-level statements:

```csharp
using System;

Console.WriteLine("a"); Console.WriteLine("b");
Console.WriteLine("c"); /* d */ Console.WriteLine("e");
; Console.WriteLine("f");
```

```csharp
using System;

Console.WriteLine("a");
Console.WriteLine("b");
Console.WriteLine("c"); /* d */
Console.WriteLine("e");
;
Console.WriteLine("f");
```

Where a statement rule asks for a blank line between an empty statement and its neighbour, the blank-line phase adds the blank line in the same run, in a block and in a switch section alike, and an empty statement behind such a neighbour starts its own line:

```csharp
class C
{
    int M(int a)
    {
        a++;
        ; return a;
    }

    void N(bool a)
    {
        if (a) { } ;
    }

    int O(int x)
    {
        switch (x)
        {
            case 1:
                ; return 1;
            default:
                return 0;
        }
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        a++;
        ;

        return a;
    }

    void N(bool a)
    {
        if (a)
        {
        }

        ;
    }

    int O(int x)
    {
        switch (x)
        {
            case 1:
                {
                    ;

                    return 1;
                }

            default:
                {
                    return 0;
                }
        }
    }
}
```

Example — a deconstruction declaration is a local declaration for FMT-BLANK-002 (SHARED-BLANK-009), so it gets a blank line behind an empty statement as a local declaration statement does: `var (b, c) = t;` starts its own line below one. `var (d, e) = t;` follows a local declaration, so nothing asks for a blank line between the two:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        ; var (b, c) = t;
        var (d, e) = t; M(a + b + c + d + e, t);
    }
}
```

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        ;

        var (b, c) = t;
        var (d, e) = t;

        M(a + b + c + d + e, t);
    }
}
```

Example — a `/** */` comment behind a statement or a brace is placed as a `/* */` comment there:

```csharp
class C
{
    int M(int a)
    {
        A(); /** x */ B();
        a++; /** z */ return a;
    }

    void A() { /** p */ B(); }

    void B()
    {
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        A(); /** x */
        B();
        a++; /** z */

        return a;
    }

    void A()
    { /** p */
        B();
    }

    void B()
    {
    }
}
```

### FMT-BREAK-008 — Switch braces start their own line

The braces of a switch statement and of a switch expression MUST each start their own line, and a block that forms a switch section's body MUST have its braces on their own lines; FMT-BREAK-103 states where the opening brace of such a block goes behind a comment. Every arm of a switch expression starts its own line (FMT-BREAK-060).

Why: The same Allman rule as FMT-BREAK-002, applied to the two switch forms; a switch expression laid out over several lines reads like the statement it replaces.

Example:

```csharp
class C
{
    int M(int a)
    {
        switch (a) {
            case 1: { Foo(); break; }
        }

        return a switch { _ => 3 };
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        switch (a)
        {
            case 1:
                {
                    Foo();

                    break;
                }
        }

        return a switch
               {
                   _ => 3
               };
    }
}
```

### FMT-BREAK-028 — A `when` guard follows a one-line `case` pattern

The `when` clause of a `case` label MUST stay on the label's line when the pattern before it is on one line, and MUST start its own line when the pattern spans several lines.

The pattern is judged on the lines it has once the line-break phase's joins are made: a line break that FMT-BREAK-056 or FMT-BREAK-067 removes in front of the pattern's designation does not make it span several lines (`case int⏎i when i > 0:` becomes `case int i when i > 0:`), while a pattern that FMT-BREAK-022 lays out over several lines, also because a join removed a line break inside it (FMT-BREAK-063), spans several lines.

Why: A short guard reads as part of its label; behind a multi-line pattern it would be lost at the end of the pattern's last line. A designation the formatter joins onto its pattern was never a line of the pattern's own, so the label is judged as the one line it becomes, and the same label written over two lines and on one line gets the same layout.

Example:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case int i
                when i > 0:
                break;
        }
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case int i when i > 0:
                break;
        }
    }
}
```

Example — a designation joined onto its type keeps the guard on the label's line:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case int
                i when i > 0:
                break;
        }
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case int i when i > 0:
                break;
        }
    }
}
```

### FMT-BREAK-033 — Every switch section starts its own line

The first token of every switch section that follows another section of the same switch statement MUST start its own line, whatever statement ends the section before it. Whether the token starts its line is decided by SHARED-BLANK-008: a section behind a `//` comment or a directive starts its line and is kept; a section on the line of the previous section's last token does not, and the phase MUST insert a line break in front of it, so a comment that trailed the previous section stays on that section's last line (FMT-BREAK-001). Every comment that starts on the line of the previous token, behind it, stays on that line, of any kind and however many: a `/** */` comment there documents nothing, since it stands in front of a section, a label, or a statement, so it stays behind the previous token like a `/* */` comment (FMT-DOC-003, FMT-DOC-014). A comment that starts its own line and has the token behind it on that line keeps the token there. FMT-BREAK-034 and FMT-BREAK-035 apply this rule to a label and a first statement. The first section of a switch statement starts its line behind the opening brace (FMT-BREAK-002). The phase inserts no blank line in front of a section (FMT-BREAK-030); the blank line behind a section that ends in `break` is FMT-BLANK-004's.

No section, label, or statement stands behind the closing `*/` of a comment that spans several lines, on that comment's last line: the formatter refuses such an input (FMT-UNSUP-026).

This requirement, FMT-BREAK-034, and FMT-BREAK-035 decide the lines inside the node that a node-level entry point formats; the gap in front of the target itself is kept as FMT-PIPE-010 states.

Why: A switch is read by its labels: each section is one path, and its first label at the label column (FMT-INDENT-003) is where a reader finds it. A section that shares a line with the section before it hides its label in the middle of that line. Until now only a section behind a `break` statement got a line of its own, as a side effect of its blank line; behind `return`, `throw`, `goto`, or `continue` the sections stayed on one line. A comment behind the previous token trails it, and a `/** */` comment there documents nothing, so it is a remark like any other and one rule places every kind.

Example:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1; case 2:
                goto case 1; /* c */ case 3:
                throw null;
            default:
                return 0;
        }
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1;
            case 2:
                goto case 1; /* c */
            case 3:
                throw null;
            default:
                return 0;
        }
    }
}
```

Example — behind a `/* */` comment that trails the previous section, a section does not start its line and is moved; behind a `//` comment, it starts its line and is kept:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1; /* a */ case 2:
                return 2; // c
            default:
                return 3;
        }
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1; /* a */
            case 2:
                return 2; // c
            default:
                return 3;
        }
    }
}
```

Example — a `/** */` or `///` comment behind the brace or the previous section's last statement stays there, and the section starts the next line:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        { /** a */ case 1:
                return 1; /** b */ case 2:
                return 2; /* c */ /** d */ case 3:
                return 3; /** e */ case 4:
                return 4; /// f
            default:
                break; /** g */ case 5:
                break;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        { /** a */
            case 1:
                return 1; /** b */
            case 2:
                return 2; /* c */ /** d */
            case 3:
                return 3; /** e */
            case 4:
                return 4; /// f
            default:
                break; /** g */

            case 5:
                break;
        }

        return 0;
    }
}
```

The other side — a `/** */` comment that starts its own line keeps the section behind it:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1;

            /** d */ case 2:
                return 2;
        }

        return 0;
    }
}
```

is left unchanged.

### FMT-BREAK-034 — Each label of a switch section starts its own line

Every label of a switch section that follows another label of the same section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the label before it stays on that label's line (FMT-BREAK-001). Every comment behind the previous label on its line stays there, a `/** */` comment included, as FMT-BREAK-033 states. This holds for `case` labels, pattern labels with or without a `when` guard, and `default` labels alike.

Why: Stacked labels select one shared body, and each of them names a value the section handles. One label per line puts every value at the label column, where FMT-BREAK-033 puts the first label of every section, and gives each label its own line in diffs.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: case 2:
                A();
                break;
            case 3: /* c */ default:
                B();
                break;
            case 4: /** f */ case 5:
                B();
                break;
        }
    }

    void A()
    {
    }

    void B()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
            case 2:
                A();
                break;

            case 3: /* c */
            default:
                B();
                break;

            case 4: /** f */
            case 5:
                B();
                break;
        }
    }

    void A()
    {
    }

    void B()
    {
    }
}
```

Example — several comments behind a label stay on its line, whatever their kinds and order:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* c */ /** d */ case 2:
                A();
                break;

            case 3: /** a */ /** b */ case 4:
                A();
                break;

            case 5: /** a */ case 6: /// c
            case 7:
                A();
                break;
        }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* c */ /** d */
            case 2:
                A();
                break;

            case 3: /** a */ /** b */
            case 4:
                A();
                break;

            case 5: /** a */
            case 6: /// c
            case 7:
                A();
                break;
        }
    }

    void A()
    {
    }
}
```

### FMT-BREAK-035 — The first statement of a switch section starts its own line

The first statement of a switch section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the section's last label stays on the label's line (FMT-BREAK-001). Every comment behind the label on its line stays there, a `/** */` comment included, as FMT-BREAK-033 states. This holds for every kind of statement, a `break` statement included; a block that forms the section's body has its braces placed by FMT-BREAK-008, and its opening brace behind a comment by FMT-BREAK-103. An empty statement (`;`) that is the first statement of a section MUST be left as written, as FMT-BREAK-006 leaves it behind another statement; a statement behind it starts its own line unless it is empty too (FMT-BREAK-006).

Why: The label introduces the section's statements and is not one of them. A statement on the label's line stands at the label column instead of the statement column (FMT-INDENT-003), so the section's statements do not line up, and the first one is easily overlooked when another is added below it. Every later statement of a section already starts its own line (FMT-BREAK-006); the first one now does too. An empty statement is left alone for FMT-BREAK-006's reason: moving it only moves a stray `;` around.

Example:

```csharp
class C
{
    void M(int x, object o)
    {
        switch (x)
        {
            case 1: A(); break;
            case 2: /** d */ A();
                break;
            default: break;
        }

        switch (o)
        {
            case int i when i > 0: /* c */ A();
                break;
        }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x, object o)
    {
        switch (x)
        {
            case 1:
                A();
                break;

            case 2: /** d */
                A();
                break;

            default:
                break;
        }

        switch (o)
        {
            case int i when i > 0: /* c */
                A();
                break;
        }
    }

    void A()
    {
    }
}
```

Example — several comments behind a label stay on its line, whatever their kinds and order, a `///` comment included:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* c */ /** d */ A();
                break;

            case 2: /** d */ /* c */ A();
                break;

            case 3: /// e
                break;
        }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* c */ /** d */
                A();
                break;

            case 2: /** d */ /* c */
                A();
                break;

            case 3: /// e
                break;
        }
    }

    void A()
    {
    }
}
```

Example — the empty first statement stays on the label's line, and `break` behind it starts its own line (FMT-BREAK-006):

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: ; break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: ;
                break;
        }
    }
}
```

### FMT-BREAK-036 — A comment behind the head of a block statement stays there

When the phase puts the opening brace of the body of an `if`, `else if`, `else`, `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement on its own line, a comment that trails the token in front of that brace — the closing parenthesis of the head, or the `else` or `do` keyword — MUST stay behind that token, on its line. This holds whether the brace stood on the next line or on the line of the comment, and also when the brace is one FMT-STRUCT-001 inserts.

This requirement specifies the outcome only for the statements it names and leaves every other statement unspecified.

Why: The author put the comment on the line of the head, so it describes the head: the condition, the loop, or the resource. The brace starts its own line below it (FMT-BREAK-002), so the comment stands neither between head and brace nor glued to the brace. Moving it onto a line of its own above the statement would make it the only comment the formatter takes off the line it was written on, and the blank-line phase decides the blank line above a comment on the line the comment ends up on (FMT-PIPE-026).

Example:

```csharp
class C
{
    void M(bool a, bool b, int[] xs)
    {
        while (b)
            if (a) // why
            {
                Foo();
            }

        if (a) /* m */ { Foo(); }
        else if (b) // c
        {
            Bar();
        }

        foreach (var x in xs) /* f */ { Foo(); }
    }
}
```

```csharp
class C
{
    void M(bool a, bool b, int[] xs)
    {
        while (b)
        {
            if (a) // why
            {
                Foo();
            }
        }

        if (a) /* m */
        {
            Foo();
        }
        else if (b) // c
        {
            Bar();
        }

        foreach (var x in xs) /* f */
        {
            Foo();
        }
    }
}
```

Example — behind the head of a `fixed` and behind `do`, also where the braces are inserted:

```csharp
class C
{
    unsafe void M(bool a, int[] xs)
    {
        fixed (int* p = xs) /* f */ { a = false; }
        do // d
        { a = false; } while (a);
        fixed (int* q = xs) // g
            a = false;
        do /* e */ a = false; while (a);
    }
}
```

```csharp
class C
{
    unsafe void M(bool a, int[] xs)
    {
        fixed (int* p = xs) /* f */
        {
            a = false;
        }

        do // d
        {
            a = false;
        }
        while (a);

        fixed (int* q = xs) // g
        {
            a = false;
        }

        do /* e */
        {
            a = false;
        }
        while (a);
    }
}
```

### FMT-BREAK-073 — The unbraced embedded statement of a loop, `using`, `lock`, or `fixed` starts its own line

The embedded statement of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement that FMT-STRUCT-001 leaves without braces MUST start its own line when it stands on the line on which its owner's header ends: the line of the closing parenthesis of the header, or of the `do` keyword. The line break MUST go in front of the embedded statement's first token, so a comment between the header and the embedded statement stays behind the header, on its line (FMT-BREAK-001). A `/** */` comment there documents nothing and stays behind the header as well (FMT-DOC-003). FMT-INDENT-004 places the embedded statement one level deeper than its owner, and a label in front of the owner does not change that: the embedded statement stands one level deeper than the label.

The conditions, each with both sides:

- **Left without braces.** FMT-STRUCT-001 braces every embedded statement except those FMT-STRUCT-003 and FMT-BREAK-044 refuse. An embedded statement refused for a directive in front of it starts its line already, and FMT-BREAK-044 allows no line break in the interpolations it states, so the statement this requirement moves is one that FMT-STRUCT-003 refuses for a conditional directive in its owner's header or inside it, for an `#if` directly behind it, or, as the `;` of a `while (…) ;`, for a conditional directive in front of that `while`. In the layout-only mode, no body in the target gets braces when the target's embedded statement is a part (FMT-PIPE-045), so this requirement moves that embedded statement as well, and every such body inside a part that does not keep its code; the RH5120 fix formats the owner so. Its kind does not matter: a `using`, `lock`, or `fixed` statement stands one level deeper than its owner like any other embedded statement and not in its owner's column. A block as the body, inserted or written by the author, starts its line by FMT-BREAK-002.
- **The owners named.** The requirement decides the embedded statement of the seven statements it names, an `await foreach` and an `await using` statement included. The other constructs that hold an embedded statement are an `if` statement, its `else` clause, and a labeled statement, and the requirement does not decide them: a body of an `if` or an `else` that FMT-STRUCT-001 leaves without braces keeps the author's line breaks, an `else if` included. A statement behind a label stays on the label's line. Both are non-goals of this spec.
- **On the line on which the header ends.** The gap between the token that ends the header and the embedded statement's first token holds no line break. A header that spans several lines ends on the line of its closing parenthesis. An embedded statement that already starts a line below the header keeps that line, and only its column is decided (FMT-INDENT-004).

Why: Without braces, only the line and the indentation show what a loop or a resource statement controls. On the header's line, the embedded statement reads as part of the header. A nested `using`, `lock`, or `fixed` is an embedded statement like any other, and indenting it keeps the indentation a true picture of the nesting. The maintainer decided each of these: the line break for every embedded statement of the seven statements; the indented, not stacked, nested resource statements; the comment that stays behind the header; the label, behind which the statement keeps its line and its body moves one level deeper than the label; and that this layout stays for the bodies that get no braces. RH5120 reports an embedded statement on the line of its owner's header, apart from an empty statement, which the maintainer left to RH3102.

Example — bodies with a conditional group that ends behind them: of a loop, of a `using` whose body is another `using`, and behind a comment that trails the header:

```csharp
using System.IO;

class C
{
    void M(bool a, int b)
    {
        while (a) M(a,
#if !X
              b);
#else
              0);
#endif

        using (var m = new MemoryStream()) using (var n = new MemoryStream()) M(a,
#if !X
                  b);
#else
                  0);
#endif

        foreach (var c in "s") /* c */ M(a,
#if !X
              b);
#else
              0);
#endif

        while (a) /** d */ M(a,
#if !X
              b);
#else
              0);
#endif
    }
}
```

```csharp
using System.IO;

class C
{
    void M(bool a, int b)
    {
        while (a)
            M(a,
#if !X
              b);
#else
              0);
#endif

        using (var m = new MemoryStream())
            using (var n = new MemoryStream())
                M(a,
#if !X
                  b);
#else
                  0);
#endif

        foreach (var c in "s") /* c */
            M(a,
#if !X
              b);
#else
              0);
#endif

        while (a) /** d */
            M(a,
#if !X
              b);
#else
              0);
#endif
    }
}
```

Example — a body with a conditional group that starts in the header and ends inside it:

```csharp
class C
{
    void M(bool a, int b)
    {
        while (b > (1
#if !X
            + 1)) M(a,
#else
            + 2)) M(!a,
#endif
            b);
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        while (b > (1
#if !X
                    + 1))
            M(a,
#else
            + 2)) M(!a,
#endif
              b);
    }
}
```

Example — a body with a conditional group wholly inside it, and a body that ends in an `if` with an `#if` directly behind it (FMT-STRUCT-003):

```csharp
class C
{
    void M(bool a, int b)
    {
        while (a) lock (this)
#if X
                M(a, 1);
#endif
                M(a, 2);

        foreach (var c in "s") if (a) M(a, b);
#if X
            else M(a, 1);
#endif
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        while (a)
            lock (this)
#if X
                M(a, 1);
#endif
                M(a, 2);

        foreach (var c in "s")
            if (a)
            {
                M(a, b);
            }
#if X
            else M(a, 1);
#endif
    }
}
```

Example — behind a label, the statement keeps the label's line, and its embedded statement stands one level deeper than the label:

```csharp
class C
{
    void M(bool a, int b)
    {
    W: while (a) M(a,
#if !X
              b);
#else
              0);
#endif
    end: ;
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        W: while (a)
            M(a,
#if !X
              b);
#else
              0);
#endif
        end: ;
    }
}
```

Example — the other side: a header that spans lines ends on its closing parenthesis, so the body of the first loop moves; an embedded statement below its header keeps its line; and a body that gets braces is FMT-BREAK-002's:

```csharp
class C
{
    void M(bool a, int b)
    {
        while (a &&
            b > 0) M(a,
#if !X
              b);
#else
              0);
#endif

        while (a)
        M(a,
#if !X
              b);
#else
              0);
#endif

        while (a) b--;
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        while (a
               && b > 0)
            M(a,
#if !X
              b);
#else
              0);
#endif

        while (a)
            M(a,
#if !X
              b);
#else
              0);
#endif

        while (a)
        {
            b--;
        }
    }
}
```

### FMT-BREAK-074 — The `while` of a `do` whose body is not a block starts its own line

The `while` keyword of a `do` statement whose embedded statement FMT-STRUCT-001 leaves without braces MUST start its own line when it stands on the line on which the embedded statement ends. The line break MUST go in front of the `while` keyword, so a comment behind the embedded statement stays on that statement's line (FMT-BREAK-001). The `while` takes the column of its `do` (FMT-INDENT-004), also behind a label, where that is the label's column.

The conditions, each with both sides:

- **Left without braces.** FMT-STRUCT-001 braces every embedded statement except those FMT-STRUCT-003 and FMT-BREAK-044 refuse. FMT-BREAK-044 allows no line break in the interpolations it states, so the `while` this requirement moves is one behind an embedded statement FMT-STRUCT-003 refuses, whichever of its conditions holds. In the layout-only mode, it is also the one behind an embedded statement that gets no braces there, as in FMT-BREAK-073. Behind a block, inserted or written by the author, FMT-BREAK-004 gives the `while` its own line.
- **On the line on which the embedded statement ends.** The gap between the embedded statement's last token and the `while` keyword holds no line break. This holds wherever the embedded statement stands: behind the `do` keyword, where FMT-BREAK-073 moves it, or on a line of its own. A `while` that already starts its line keeps it.

Why: Once the body has a line of its own (FMT-BREAK-073), a `while (x);` behind it reads as a loop of its own with an empty body. On its own line in the `do`'s column, it reads as the footer of the `do`, as it does behind a block (FMT-BREAK-004). The maintainer decided this together with FMT-BREAK-073.

Example — a body with a conditional group that ends behind the `do` statement, and bodies behind a directive, the last of them behind a label:

```csharp
class C
{
    void M(bool a, int b)
    {
        do M(a,
#if !X
              b); while (a);
#else
              0); while (a);
#endif

        do
#pragma warning disable CS0618
            a = b > 3; /* d */ while (a);
#pragma warning restore CS0618
    D: do
#pragma warning disable CS0618
            a = b > 4; while (a);
#pragma warning restore CS0618
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        do
            M(a,
#if !X
              b);
        while (a);
#else
              0); while (a);
#endif

        do
#pragma warning disable CS0618
            a = b > 3; /* d */
        while (a);
#pragma warning restore CS0618
        D: do
#pragma warning disable CS0618
            a = b > 4;
        while (a);
#pragma warning restore CS0618
    }
}
```

Example — a body with a conditional group that starts in front of the `do` and ends inside the body:

```csharp
class C
{
    void M(bool a, int b)
    {
#if !X
        do M(a,
#else
        do M(!a,
#endif
            b); while (a);
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
#if !X
        do
            M(a,
#else
        do M(!a,
#endif
              b);
        while (a);
    }
}
```

Example — the other side: a `while` that already starts its line keeps it, and the `while` behind a body that gets braces is FMT-BREAK-004's:

```csharp
class C
{
    void M(int a)
    {
        do
#pragma warning disable CS0618
            a++;
#pragma warning restore CS0618
        while (a < 4);

        do a++; while (a < 5);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        do
#pragma warning disable CS0618
            a++;
#pragma warning restore CS0618
        while (a < 4);

        do
        {
            a++;
        }
        while (a < 5);
    }
}
```

### FMT-BREAK-103 — The opening brace of a switch section's block behind a comment

Where the first statement of a switch section is a block and a comment stands between the colon of the section's last label and the block's opening brace, the line breaks between that colon and the brace decide where the brace goes. The line break that ends a `//` comment, a `///` comment, or a directive counts like any other. A line break inside the text of a comment decides nothing: only comments follow on the closing line of a comment that spans several lines, because the formatter refuses an input with code there (FMT-UNSUP-026), so a line break outside the comments' text stands between that line and the brace as well.

- When there is no such line break, every comment there stands on the label's line. The phase MUST insert a line break directly in front of the brace, so the comments stay where they are and the brace starts the line below the last of them (FMT-BREAK-001).
- When there is such a line break, the phase MUST leave the brace where it stands: on a line of its own, or behind the comments that stand in front of it on its line.

This requirement decides only the opening brace of a block that is the first statement of a switch section. Every other brace behind a comment, the closing brace of such a block included, follows the requirements that place it, such as FMT-BREAK-002 and FMT-BREAK-008.

Why: A comment that starts behind the label is part of the label's line. The brace would continue that line, away from the column of its closing brace, so it starts a line of its own, as a first statement does there (FMT-BREAK-006). A comment on a line below the label was put in front of the brace by the author, and the formatter leaves code behind such a comment on its line, as it does for a statement, a section, and a label behind a comment that starts its line.

Example — every comment belongs to the label's line, so the brace starts the line below the last comment:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* a */ /** b */ { A(); break; }
            case 2: /** c */ { A(); break; }
            default: /* d */ { A(); break; }
        }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* a */ /** b */
                {
                    A();

                    break;
                }

            case 2: /** c */
                {
                    A();

                    break;
                }

            default: /* d */
                {
                    A();

                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Example — a line break outside the comments' text stands behind the label, so the brace stays where it stands, behind the comments on its line (`case 1` to `case 4` and `default`) or on a line of its own (`case 5`):

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                /* a */ /** b */ { A(); break; }
            case 2: /* c */
                /* d */ { A(); break; }
            case 3: // e
                /* f */ { A(); break; }
            case 4: /* h
                i */
                /* j */ { A(); break; }
            case 5: // k
                { A(); break; }
            default:
#pragma warning disable CS0168
                /** l */ { A(); break; }
        }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                /* a */ /** b */ {
                    A();

                    break;
                }

            case 2: /* c */
                /* d */ {
                    A();

                    break;
                }

            case 3: // e
                /* f */ {
                    A();

                    break;
                }

            case 4: /* h
                i */
                /* j */ {
                    A();

                    break;
                }

            case 5: // k
                {
                    A();

                    break;
                }

            default:
#pragma warning disable CS0168
                /** l */ {
                    A();

                    break;
                }
        }
    }

    void A()
    {
    }
}
```
