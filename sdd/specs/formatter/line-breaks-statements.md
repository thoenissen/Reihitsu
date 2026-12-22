# Formatter — Line breaks: statements

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakBlockRewriter`, `LineBreakContainedBlockRewriter`, `SwitchCaseWhenLineBreakRewriter` |
| Uses | FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-003, FMT-BLANK-004, FMT-BLANK-005, FMT-BLANK-012, FMT-BLANK-018, FMT-DOC-001, FMT-INDENT-003, FMT-INDENT-004, FMT-PIPE-010, FMT-PIPE-025, FMT-PIPE-026, FMT-STRUCT-001, FMT-STRUCT-017, FMT-SWITCH-001, FMT-SWITCH-003, SHARED-BLANK-008, SHARED-BLANK-009, SHARED-COMMENT-012, SHARED-STMT-001 |

This spec covers the line breaks of blocks, statements, and switch statements: brace placement, chained keywords, one statement per line, switch braces, the lines that switch sections, their labels, and their first statements start, comments behind a block statement's head, and `case … when` guards. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.
- The body of an `if` or an `else` that FMT-STRUCT-001 leaves without braces keeps the line breaks the author wrote, and an `else if` stays on its `else`'s line. FMT-BREAK-073 and FMT-BREAK-074 decide the embedded statements of the other statements that have one.
- The line break between a label's colon and the statement it labels is kept as the author wrote it: a statement behind a label stays on the label's line, and a statement below it stays there (FMT-SPACE-042). The opening brace of a block behind a label starts its own line (FMT-BREAK-002).

## Requirements

### FMT-BREAK-002 — Braces start their own line

The opening and the closing brace of every namespace, type — a union declaration included —, extension block, member body, accessor body, statement block, lambda or anonymous-method block, local function, and switch statement MUST each start their own line, and the first token after an opening brace MUST start a new line. An empty body MUST therefore span two lines. A first statement behind the closing `*/` of a delimited comment that spans several lines is placed as FMT-BREAK-006 states, and the first section of a switch statement there as FMT-BREAK-033 states.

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

When a comment follows an opening brace on the same line, the formatter MUST keep it on the brace's line and break the line behind it. A comment between a declaration and its opening brace MUST stay where it is and the brace MUST start the next line.

Why: Moving the brace onto its own line is a layout decision; moving the comment would be a content decision the formatter cannot make (FMT-BREAK-001).

Example:

```csharp
class C
{
    void M() /* c */ {
        Foo();
    }

    void O() { /* c */ }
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
}
```

### FMT-BREAK-004 — Chained keywords start their own line

`else`, `catch`, `finally`, and the `while` of a `do` statement that follows a block's closing brace MUST start their own line.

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

### FMT-BREAK-005 — A comment behind an `if` condition moves above the `if`

Status: Retired — the maintainer decided that a comment behind the condition of an `if` stays where the author wrote it, as it does behind the head of every other block statement; FMT-BREAK-036 states the rule.

### FMT-BREAK-006 — One statement per line

Every statement in a block or a switch section that follows another statement of the same list MUST start its own line. A comment that trailed the previous statement MUST stay on that statement's line. An empty statement (`;`) and the statement next to it MUST be left as written, unless a requirement of FMT-BLANK asks for a blank line between the two (FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-003, FMT-BLANK-004, FMT-BLANK-005): then the second of them MUST start its own line too, and the blank-line phase, which runs after this phase, adds only the blank line. The first statement of a block starts its line behind the opening brace (FMT-BREAK-002), and the first statement of a switch section behind the section's labels (FMT-BREAK-035).

A statement that stands behind the closing `*/` of a delimited comment (`/* */` or `/** */`) that spans several lines, on that comment's last line, does not start its line (SHARED-COMMENT-012). The formatter MUST leave such a statement behind the `*/`, with two exceptions, in which it MUST start its own line, directly below the comment's last line:

- the statement follows another statement, a requirement of FMT-BLANK asks for a blank line between the two (FMT-BLANK-001 to FMT-BLANK-005), and the comment starts on the previous statement's line, behind its code;
- the statement is the first statement of a block or a switch section, and the comment starts on the line of the opening brace or of the section's last label, behind it.

The condition on the comment is where it starts: a comment that starts on a line of its own leaves the statement behind its `*/` in every case, also where a blank-line requirement applies — the blank line then goes above the comment (FMT-BLANK-018). In the documentation modes `Parse` and `Diagnose`, a `/** */` comment written behind code is such a comment: behind the previous statement or an opening brace, FMT-DOC-001 puts it on a line of its own before this phase runs, and behind a section's last label it moves with the first statement as FMT-BREAK-035 states, so the statement stays behind its `*/` and neither exception applies. In the documentation mode `None` it is an ordinary comment (FMT-BREAK-033), which starts on the line of the code in front of it, and the exceptions apply to it as to a `/* */` comment. The condition on the pair is the blank-line requirement: behind a comment that starts on the previous statement's line, a statement no requirement of FMT-BLANK separates from that statement stays behind the `*/`.

Why: One statement per line keeps every statement visible at the left margin and gives each its own line in diffs and stack traces. Empty statements are left alone because splitting them off only moves a stray `;` around; they are rare and usually deliberate. Where a statement rule asks for a blank line next to one, the pair is separated anyway — the analyzer rules that use SHARED-STMT-001 report a statement on its predecessor's line too, and a blank line can stand only between two lines — and the line break is this phase's, so the blank-line phase writes no line break that ends a statement's line and the switch-brace phase measures the section on the lines it keeps (FMT-SWITCH-003, FMT-PIPE-025). Which pairs a statement rule separates is read from the one statement of that rule that the blank-line phase applies, not from a copy of it. A statement behind a multi-line comment's closing line stays where the author put it, as the formatter leaves code behind a comment on its line in many places; the maintainer accepted this placement (change doc *Line breaks are decided before switch braces and blank lines*, maintainer answer 2). It moves only where a line must end anyway: where a blank line is required and the comment's first line belongs to the previous statement, a blank line can stand only below that line, and a first statement behind a comment that starts behind the brace or the label would continue the line that FMT-BREAK-002 and FMT-BREAK-035 keep free of statements.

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
        ; Foo();
    }
}
```

Where a statement rule asks for a blank line between an empty statement and its neighbour, the two are split, in a block and in a switch section alike, and the blank-line phase adds the blank line in the same run:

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

Behind the closing line of a comment that spans several lines, a statement stays behind the `*/` unless a blank-line requirement separates it from a statement whose line the comment starts on (`return a;` in `M`), or it is the first statement of a section whose label line the comment starts on (`A();` in `O`). `B();` in `M` has no blank-line requirement, and the comments in front of `return a;` in `N` and `B();` in `O` start on lines of their own; the blank line in `N` goes above the comment:

```csharp
class C
{
    int M(int a)
    {
        A(); /* x
        */ B();
        a++; /* y
        */ return a;
    }

    int N(int a)
    {
        a++;
        /* z
        */ return a;
    }

    void O(int a)
    {
        switch (a)
        {
            case 1: /* p
            */ A();
                break;
            case 2:
                /* q
                */ B();
                break;
        }
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        A(); /* x
        */ B();
        a++; /* y
        */

        return a;
    }

    int N(int a)
    {
        a++;

        /* z
        */ return a;
    }

    void O(int a)
    {
        switch (a)
        {
            case 1: /* p
            */
                A();
                break;

            case 2:
                /* q
                */ B();
                break;
        }
    }
}
```

Example — a deconstruction declaration is a local declaration for FMT-BLANK-002 (SHARED-BLANK-009), so the empty-statement clause and the first exception apply to it as to a local declaration statement: `var (b, c) = t;` is split from the empty statement in front of it, `var (d, e) = t;` starts its own line below a comment that starts behind `a++;`, and so does `M(…);` below a comment that starts behind `var (f, g) = t;`. `var (f, g) = t;` follows a local declaration, so nothing separates the two:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        ; var (b, c) = t;
        a++; /* x
        */ var (d, e) = t;
        var (f, g) = t; /* y
        */ M(a + b + c + d + e + f + g, t);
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

        a++; /* x
        */

        var (d, e) = t;
        var (f, g) = t; /* y
        */

        M(a + b + c + d + e + f + g, t);
    }
}
```

### FMT-BREAK-008 — Switch braces start their own line

The braces of a switch statement and of a switch expression MUST each start their own line, and a block that forms a switch section's body MUST have its braces on their own lines. Every arm of a switch expression starts its own line (FMT-BREAK-060).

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

The first token of every switch section that follows another section of the same switch statement MUST start its own line, whatever statement ends the section before it. Whether the token starts its line is decided by SHARED-BLANK-008: a section behind a `//` comment or a directive starts its line and is kept; a section on the line of the previous section's last token, or behind the last line of a multi-line comment there, does not, and the phase MUST insert a line break in front of it, so a comment that trailed the previous section stays on that section's last line (FMT-BREAK-001). Comments in front of a token that moves move with it when they are the token's own leading trivia and stand on the token's line; a delimited comment stands on the line it starts on. Where the documentation mode makes a `/** */` comment a documentation comment, as stated below, the C# parser ends the previous token's trailing trivia on its line in front of the first such comment, so these are the comments from that first `/** */` comment up to the token, of any kind and however many: they MUST move with the token as written, in their order. An ordinary comment in front of that first `/** */` comment trails the previous token and MUST stay on its line (FMT-BREAK-001). The token starts its line when the first of the comments that move with it starts its line; where the phase inserts the line break, it MUST insert it in front of that comment, so the comments and the token start the new line together. FMT-BREAK-034 and FMT-BREAK-035 apply this rule to a label and a first statement. The first section of a switch statement starts its line behind the opening brace (FMT-BREAK-002). The phase inserts no blank line in front of a section (FMT-BREAK-030); the blank line behind a section that ends in `break` is FMT-BLANK-004's.

Whether a `/** */` comment moves with the token behind it depends on the documentation mode the input is parsed with, because the mode decides which token's trivia holds the comment:

- in the documentation modes `Parse` and `Diagnose`, a delimited comment that starts with `/**` is a documentation comment and moves as stated above;
- in the documentation mode `None`, the parser produces no documentation comment: the same comment is an ordinary comment, which trails the previous token when it starts on that token's line, and it MUST stay on that line, alone or among other comments.

The empty comment `/**/` and a comment that starts with `/***` are ordinary comments in every documentation mode. Where this requirement, FMT-BREAK-034, or FMT-BREAK-035 names a `/** */` comment or shows one in an example, it means the modes `Parse` and `Diagnose` unless it names the mode `None`.

A section whose first token stands behind the closing `*/` of a delimited comment (`/* */` or `/** */`) that spans several lines, on that comment's last line, does not start its line (SHARED-COMMENT-012). Where the comment starts decides whether it moves:

- when the comment starts on the line of the token in front of it, behind that token — the last token of the previous section, or, for the first section, the switch statement's opening brace — the phase MUST insert the line break in front of the section, directly below the comment's last line, whatever statement ends the previous section;
- when the comment starts on a line of its own, the phase MUST leave the section behind the `*/`.

A `/** */` comment behind the previous token is among the comments that move with the token, as stated above, so it starts a line of its own and the section stays behind its `*/`; in the documentation mode `None` it stays behind the previous token, and the line break goes directly below its last line, as for a `/* */` comment. FMT-BREAK-034 applies the same placement to a label. The blank line that FMT-BLANK-004 asks for in front of a section behind a `break` statement goes below the comment's last line where the line breaks, and above the comment where the section stays behind it (FMT-BLANK-018).

This requirement, FMT-BREAK-034, and FMT-BREAK-035 decide the lines inside the node that a node-level entry point formats; the gap in front of the target itself is kept as FMT-PIPE-010 states.

Why: A switch is read by its labels: each section is one path, and its first label at the label column (FMT-INDENT-003) is where a reader finds it. A section that shares a line with the section before it hides its label in the middle of that line. Until now only a section behind a `break` statement got a line of its own, as a side effect of its blank line; behind `return`, `throw`, `goto`, or `continue` the sections stayed on one line. A `/** */` comment in front of a token is part of that token's leading trivia, and the formatter already keeps it in front of that token when it moves documentation off code (FMT-DOC-001); separating the two would leave the comment on a line above, away from what it documents. The comments behind it on the same line stand between the documentation and its token, so they move along and the comments keep their order; an ordinary comment in front of the documentation comment trails the previous token, as any trailing comment does. In the documentation mode `None`, nothing marks the comment as documentation: it is trailing trivia of the previous token like a `/* */` comment, and it stays with that token for the same reason. A formatter that is given a syntax tree does not choose the mode: a code fix formats a document of the user's project as its host parsed it, and the C# command-line compiler parses with `None` when it is not asked for a documentation file. A section or a label behind a multi-line comment's closing line stays where the author put it, as a statement does (FMT-BREAK-006): the formatter leaves code behind a comment on its line in many places, and the maintainer accepted this placement for sections and labels as for statements (change doc *Line breaks are decided before switch braces and blank lines*, maintainer answer 3). It moves only where the comment starts behind the previous token: there the comment's first line belongs to that token's line, and a section or a label behind it would continue the line of the previous section, label, or brace.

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

Example — behind the last line of a multi-line comment, a section does not start its line and is moved; behind a `//` comment, it starts its line and is kept:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1; /* a
                b */ case 2:
                return 2; // c
            case 3:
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
                return 1; /* a
                b */
            case 2:
                return 2; // c
            case 3:
                return 3;
        }
    }
}
```

Example — behind the closing line of a multi-line comment, a section or a label moves when the comment starts behind the token in front of it (`case 1:` behind the opening brace, `case 3:` behind `return 2;`, `case 4:` behind `case 3:`), and stays behind the `*/` when the comment starts on a line of its own (`case 2:`, `case 5:`):

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        { /* a
          */ case 1:
                return 1;
            /* b
            */ case 2:
                return 2; /* c
                */ case 3: /* d
            */ case 4:
            /* e
            */ case 5:
                return 5;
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
        { /* a
          */
            case 1:
                return 1;
            /* b
            */ case 2:
                return 2; /* c
                */
            case 3: /* d
            */
            case 4:
            /* e
            */ case 5:
                return 5;
        }
    }
}
```

Example — a `/** */` comment in front of a section keeps its place in front of the label. Behind a statement, FMT-DOC-001 already moves it onto a line of its own before this phase runs, so the section starts its line behind the comment and is kept; the blank line of FMT-BLANK-012 in front of the comment is added after this phase:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return 1; /** d */ case 2:
                return 2;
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

            /** d */ case 2:
                return 2;
        }
    }
}
```

Example — the documentation mode decides where a `/** */` comment behind a label or a statement goes, while `/**/` and a comment that starts with `/***` stay on their line in every mode:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1: /** a */ return 1; /** b */ case 2: /** c */ case 3:
                return 3; /** d
                e */ case 4: /**/ case 5: /*** f */ return 5;
        }

        return 0;
    }
}
```

In the documentation modes `Parse` and `Diagnose`:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                /** a */ return 1;

            /** b */ case 2:
            /** c */ case 3:
                return 3;

            /** d
                e */ case 4: /**/
            case 5: /*** f */
                return 5;
        }

        return 0;
    }
}
```

In the documentation mode `None`:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1: /** a */
                return 1; /** b */
            case 2: /** c */
            case 3:
                return 3; /** d
                e */
            case 4: /**/
            case 5: /*** f */
                return 5;
        }

        return 0;
    }
}
```

### FMT-BREAK-034 — Each label of a switch section starts its own line

Every label of a switch section that follows another label of the same section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the label before it stays on that label's line (FMT-BREAK-001). The comments in front of the label move with it as FMT-BREAK-033 states: from the first `/** */` comment on the previous label's line up to the label, the line break goes in front of them, and an ordinary comment in front of them — in the documentation mode `None`, every `/** */` comment there is one — stays on the previous label's line. This holds for `case` labels, pattern labels with or without a `when` guard, and `default` labels alike. A label behind the closing `*/` of a delimited comment that spans several lines is placed as FMT-BREAK-033 places a section there: the line break goes in front of it when the comment starts on the previous label's line, behind that label, and the label stays behind the `*/` when the comment starts on a line of its own.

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

            case 4:
            /** f */ case 5:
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

Example — two `/** */` comments in front of a label move with it together; an ordinary comment in front of the first `/** */` comment stays on the previous label's line:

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
            case 1: /* c */
            /** d */ case 2:
                A();
                break;

            case 3:
            /** a */ /** b */ case 4:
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

The first statement of a switch section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the section's last label stays on the label's line (FMT-BREAK-001). The comments in front of the statement move with it as FMT-BREAK-033 states: from the first `/** */` comment on the label's line up to the statement, the line break goes in front of them and the first of them starts the statement's line, and an ordinary comment in front of them — in the documentation mode `None`, every `/** */` comment there is one — stays on the label's line. This holds for every kind of statement, a `break` statement included; a block that forms the section's body has its braces placed by FMT-BREAK-008. An empty statement (`;`) that is the first statement of a section MUST be left as written, as FMT-BREAK-006 leaves it between statements, and a first statement behind the closing `*/` of a delimited comment that spans several lines is placed as FMT-BREAK-006 states.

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

            case 2:
                /** d */ A();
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

Example — which comments move with the first statement: everything from the first `/** */` comment on, as written and in order, including the whole of a `/** */` comment that spans lines; an ordinary comment in front of the first `/** */` comment stays on the label's line:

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

            case 3: /** a
                b */ A();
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
            case 1: /* c */
                /** d */ A();
                break;

            case 2:
                /** d */ /* c */ A();
                break;

            case 3:
                /** a
                b */ A();
                break;
        }
    }

    void A()
    {
    }
}
```

Example — a `/** */` comment behind the label, when the documentation mode is `None`: it is an ordinary comment and stays on the label's line, and the statement moves without it, also from behind its closing line (FMT-BREAK-006):

```csharp
class C
{
    void M(int x)
    {
        switch (x) { case 1: /** d */ A(); break; case 2: /** e
            f */ A(); break; }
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
            case 1: /** d */
                A();
                break;

            case 2: /** e
            f */
                A();
                break;
        }
    }

    void A()
    {
    }
}
```

In the documentation modes `Parse` and `Diagnose`, the comment moves with the statement, which stays behind it:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                /** d */ A();
                break;

            case 2:
                /** e
            f */ A();
                break;
        }
    }

    void A()
    {
    }
}
```

Example — run alone, this phase leaves the input below unchanged: the empty first statement stays on the label's line, and `break` stays next to it (FMT-BREAK-006):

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

### FMT-BREAK-036 — A comment behind the head of a block statement stays there

When the phase puts the opening brace of the body of an `if`, `else if`, `else`, `while`, `for`, `foreach`, `using`, or `lock` statement on its own line, a comment that trails the token in front of that brace — the closing parenthesis of the head, or the `else` keyword — MUST stay behind that token, on its line. This holds whether the brace stood on the next line or on the line of the comment.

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
            if (a) // why
            {
                Foo();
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

### FMT-BREAK-073 — The unbraced embedded statement of a loop, `using`, `lock`, or `fixed` starts its own line

The embedded statement of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement MUST start its own line when it is not a block and stands on the line on which its owner's header ends: the line of the closing parenthesis of the header, or of the `do` keyword. The line break MUST go in front of the embedded statement's first token, so a comment between the header and the embedded statement stays behind the header, on its line (FMT-BREAK-001). The gap is judged as the phases before the line-break phase leave it: when documentation comments are parsed, a `/** */` comment in it is a documentation comment, which the documentation-comment phase has already moved onto a line of its own in front of the embedded statement, so the gap holds a line break and this requirement adds none; when they are not parsed, it is a comment like any other and stays behind the header. FMT-INDENT-004 places the embedded statement one level deeper than its owner, and a label in front of the owner does not change that: the embedded statement stands one level deeper than the label. The line break is one that FMT-SWITCH-003 counts: a switch section that holds such a statement is multi-line once it is added, and FMT-SWITCH-001 braces every section of that switch.

The conditions, each with both sides:

- **Not a block.** Every other statement is such an embedded statement, whatever its kind: an expression statement, an empty statement (`;`), another loop, an `if`, a `try`, a `switch`, and a `using`, `lock`, or `fixed` statement, which stands one level deeper than its owner like any other embedded statement and not in its owner's column. The empty statement is not left as written here: FMT-BREAK-006 leaves an empty statement as written only as a statement of a block or a switch section. A block as the body starts its line by FMT-BREAK-002, as in `while (a) { … }`.
- **The owners named.** The requirement decides the embedded statement of the seven statements it names, an `await foreach` and an `await using` statement included. The other constructs that hold an embedded statement are an `if` statement, its `else` clause, and a labeled statement, and the requirement does not decide them: FMT-STRUCT-001 braces the body of an `if` and an `else`, and a body it leaves without braces keeps the author's line breaks, an `else if` included. A statement behind a label stays on the label's line. Both are non-goals of this spec.
- **On the line on which the header ends.** The gap between the token that ends the header and the embedded statement's first token holds no line break, outside a comment or inside one. A header that spans several lines ends on the line of its closing parenthesis, so `while (a > 0` ⏎ `&& b) a--;` puts `a--;` on a line of its own. An embedded statement that already starts a line below the header keeps that line, and only its column is decided (FMT-INDENT-004). An embedded statement behind the closing `*/` of a delimited comment that starts on the header's line and spans several lines does not stand on that line (SHARED-COMMENT-012): it stays behind the `*/`, as a statement behind such a comment does in a block (FMT-BREAK-006).

Why: Without braces, only the line and the indentation show what a loop or a resource statement controls. On the header's line, the embedded statement reads as part of the header, `while (x)x = false;` even without a space. Input written without trivia, such as generated code, kept that shape, since no requirement gave the gap a line break or a space. An empty statement on a line of its own shows that the loop's body is empty, instead of looking like the loop's terminator. A nested `using`, `lock`, or `fixed` is an embedded statement like any other, and indenting it keeps the indentation a true picture of the nesting, as the repository's own sources write it. The maintainer decided each of these: the line break for every embedded statement of the seven statements, the empty statement included; the indented, not stacked, nested resource statements; the comment that stays behind the header; the label, behind which the statement keeps its line and its body moves one level deeper than the label; and the switch section, which the split statement makes multi-line like any other statement that spans lines, so its switch is braced. A statement behind a multi-line comment's closing line stays there for the reason FMT-BREAK-006 gives. No analyzer rule reports an embedded statement on its owner's line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
using System.IO;

class C
{
    unsafe void M(bool x, string s, int[] xs)
    {
        while (x)x = false;
        foreach (var c in s) x = false;
        lock (this) x = false;
        using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
        fixed (int* p = xs) fixed (int* q = xs) { }
        for (;;) x = false;
    }
}
```

```csharp
using System.IO;

class C
{
    unsafe void M(bool x, string s, int[] xs)
    {
        while (x)
            x = false;

        foreach (var c in s)
            x = false;

        lock (this)
            x = false;

        using (var m = new MemoryStream())
            using (var n = new MemoryStream())
            {
            }

        fixed (int* p = xs)
            fixed (int* q = xs)
            {
            }

        for (;;)
            x = false;
    }
}
```

Example — an embedded `if` with its `else if`, a nested loop, an empty statement, and a comment behind the header:

```csharp
class C
{
    void M(bool a, bool b, bool x, bool y, string s)
    {
        while (b) if (x) { } else if (y) { M(a, b, x, y, s); }
        while (a) while (b) x = false;
        while (a) ;
        foreach (var c in s) /* c */ x = false;
    }
}
```

```csharp
class C
{
    void M(bool a, bool b, bool x, bool y, string s)
    {
        while (b)
            if (x)
            {
            }
            else if (y)
            {
                M(a, b, x, y, s);
            }

        while (a)
            while (b)
                x = false;

        while (a)
            ;

        foreach (var c in s) /* c */
            x = false;
    }
}
```

Example — in a switch section, the line break makes the section multi-line, so every section of the switch is braced:

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1: while (a) a = false; break;
            case 2: a = true; break;
        }
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1:
                {
                    while (a)
                        a = false;
                }
                break;

            case 2:
                {
                    a = true;
                }
                break;
        }
    }
}
```

Example — behind a label, the statement keeps the label's line, and its embedded statement stands one level deeper than the label; an empty statement behind a label is the label's statement, not an embedded statement, and stays:

```csharp
class C
{
    void M(bool a)
    {
    W: while (a) a = false;
    end: ;
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        W: while (a)
            a = false;
        end: ;
    }
}
```

Example — the other side: a header that spans lines ends on its closing parenthesis, so `a--;` moves; an embedded statement below its header keeps its line; a statement behind the closing line of a multi-line comment stays behind it; and a block body is FMT-BREAK-002's:

```csharp
class C
{
    void M(int a, bool b)
    {
        while (a > 0 &&
            b) a--;
        while (a > 1)
        a--;
        while (a > 2) /* p
        q */ a--;
        while (a > 3) { a--; }
    }
}
```

```csharp
class C
{
    void M(int a, bool b)
    {
        while (a > 0
               && b)
            a--;

        while (a > 1)
            a--;

        while (a > 2) /* p
        q */ a--;

        while (a > 3)
        {
            a--;
        }
    }
}
```

### FMT-BREAK-074 — The `while` of a `do` whose body is not a block starts its own line

The `while` keyword of a `do` statement whose embedded statement is not a block MUST start its own line when it stands on the line on which the embedded statement ends. The line break MUST go in front of the `while` keyword, so a comment behind the embedded statement stays on that statement's line (FMT-BREAK-001). The `while` takes the column of its `do` (FMT-INDENT-004), also behind a label, where that is the label's column.

The conditions, each with both sides:

- **Not a block.** Behind a block, FMT-BREAK-004 gives the `while` its own line.
- **On the line on which the embedded statement ends.** The gap between the embedded statement's last token and the `while` keyword holds no line break, outside a comment or inside one. This holds wherever the embedded statement stands: behind the `do` keyword, where FMT-BREAK-073 moves it, or on a line of its own, as in `do` ⏎ `x = false; while (x);`. A `while` that already starts its line keeps it. A `while` behind the closing `*/` of a delimited comment that starts on the embedded statement's line and spans several lines does not stand on that line (SHARED-COMMENT-012): it stays behind the `*/`, for the reason FMT-BREAK-073 gives.

Why: Once the body has a line of its own (FMT-BREAK-073), a `while (x);` behind it reads as a loop of its own with an empty body. On its own line in the `do`'s column, it reads as the footer of the `do`, as it does behind a block (FMT-BREAK-004). The maintainer decided this together with FMT-BREAK-073.

Example:

```csharp
class C
{
    void M(bool a, bool x)
    {
        do x = false; while (x);
        do x = false; /* d */ while (x);
    D: do a = false; while (a);
    }
}
```

```csharp
class C
{
    void M(bool a, bool x)
    {
        do
            x = false;
        while (x);

        do
            x = false; /* d */
        while (x);
        D: do
            a = false;
        while (a);
    }
}
```

Example — the other side: a `while` that already starts its line, and a `while` behind the closing line of a multi-line comment, keep their lines; the embedded statement still moves off the `do`'s line:

```csharp
class C
{
    void M(int a)
    {
        do a++;
        while (a < 4);
        do a++; /* x
        */ while (a < 5);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        do
            a++;
        while (a < 4);

        do
            a++; /* x
        */ while (a < 5);
    }
}
```
