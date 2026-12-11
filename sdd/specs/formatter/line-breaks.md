# Formatter — Line breaks

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakPhase`, `LineBreakBlockRewriter`, `LineBreakInitializerRewriter`, `LineBreakContainedBlockRewriter`, `LineBreakAssignmentRewriter`, `DeclarationSemicolonLineBreakRewriter`, `ListElementInteriorJoinRewriter`, `ListElementInteriorUtilities`, `AttachedPartLineStartRewriter`, `AttachedPartGapUtilities`, `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities`, `PatternLineStartUtilities`, `LineBreakListRewriter`, `PropertyLayoutLineBreakRewriter`, `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `SwitchCaseWhenLineBreakRewriter`, `BracePlacer`, `TokenGapNormalizer`, `AccessorListLayout`, `LineBreakDetection`, `LineBreakTriviaUtilities` |
| Uses | FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-003, FMT-BLANK-004, FMT-BLANK-005, FMT-BLANK-012, FMT-BLANK-018, FMT-CLEAN-001, FMT-CLEAN-010, FMT-DOC-001, FMT-INDENT-003, FMT-INDENT-012, FMT-INDENT-016, FMT-INDENT-019, FMT-INDENT-020, FMT-INDENT-022, FMT-INDENT-023, FMT-INDENT-026, FMT-INDENT-028, FMT-INDENT-032, FMT-INDENT-034, FMT-INDENT-035, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-003, FMT-PIPE-004, FMT-PIPE-008, FMT-PIPE-010, FMT-PIPE-014, FMT-PIPE-021, FMT-PIPE-024, FMT-PIPE-025, FMT-PIPE-026, FMT-PIPE-030, FMT-PIPE-034, FMT-SPACE-001, FMT-SPACE-002, FMT-SPACE-003, FMT-SPACE-008, FMT-SPACE-009, FMT-SPACE-017, FMT-SPACE-021, FMT-SPACE-022, FMT-SPACE-024, FMT-SPACE-026, FMT-SPACE-029, FMT-SPACE-030, FMT-SPACE-031, FMT-STRUCT-001, FMT-STRUCT-009, FMT-STRUCT-014, FMT-STRUCT-017, FMT-STRUCT-021, FMT-STRUCT-026, FMT-STRUCT-028, FMT-STRUCT-029, FMT-SWITCH-003, FMT-SWITCH-017, FMT-UNSUP-004, FMT-UNSUP-008, FMT-UNSUP-009, FMT-UNSUP-010, FMT-UNSUP-011, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-014, FMT-UNSUP-015, FMT-UNSUP-016, FMT-UNSUP-017, FMT-UNSUP-020, FMT-UNSUP-021, FMT-UNSUP-022, FMT-USING-003, RH5308-001, RH5419-003, RH5419-004, SHARED-ATTR-014, SHARED-ATTR-018, SHARED-BLANK-008, SHARED-CHAIN-001, SHARED-CHAIN-002, SHARED-CHAIN-003, SHARED-CHAIN-004, SHARED-CHAIN-005, SHARED-CHAIN-006, SHARED-COMMENT-012, SHARED-STMT-001 |

This spec covers `LineBreakPhase`, the phase of the pipeline that decides where lines break (its position in the phase order is FMT-PIPE-001): brace placement, one statement and one member per line, the line starts of extern alias directives, using directives, and file attribute lists, the layout of argument, parameter, attribute, and type-argument lists, initializers and patterns, the arms of switch expressions, assignments, operators, conditionals, chains, generic constraints, attribute lists, accessor lists, the lines that switch sections, their labels, and their first statements start, and `case … when` guards. The phase adds and removes line breaks and keeps the blank lines it finds (FMT-BREAK-030), and it changes tokens only where it shapes an accessor's attribute lists (FMT-BREAK-032). The columns the resulting lines start in are decided later by FMT-INDENT, and the spaces between tokens on a line by FMT-SPACE.

## Non-goals

- Indentation and alignment of the lines this phase produces — FMT-INDENT. Examples here show the final output, so they include its alignment.
- How many blank lines separate statements, members, comments, and directives — FMT-BLANK. This phase keeps the blank lines it finds (FMT-BREAK-030).
- Whether an `if`/`else` body gets braces, whether a member is expression-bodied, and whether an empty type becomes a semicolon declaration — FMT-STRUCT. Braces of switch sections — FMT-SWITCH.
- Starting a wrap because a line is long. The phase has no line-length limit: it only normalizes wraps the author made, apart from the shapes it always lays out over several lines (braces, object initializers, nested conditionals).
- Unbraced embedded statements (`while (a) Foo();`), enum member lists, and tuple expressions keep the line breaks the author wrote, the line break in front of a tuple expression's closing parenthesis included.
- The line breaks inside a switch-expression arm, between its pattern, its `when` clause, its `=>`, and its value: the requirements of the constructs in the arm decide them, such as FMT-BREAK-041 for the gaps in front of `when` and `=>`. Where each arm starts its line is FMT-BREAK-060's.

## Requirements

### FMT-BREAK-001 — Joins never cross comments, directives, or disabled text

Wherever this phase joins two tokens onto one line, it MUST refuse the join when a comment, a preprocessor directive, or disabled text sits in the gap between them, and leave that gap's line breaks as written. Where it breaks a line, it MUST insert the line break in front of the moved token, so a comment that trailed the previous token stays at the end of the previous line.

Why: A `//` comment ends its line, so joining across it would comment out code; a directive must start its own line; and moving a comment from behind one token to behind another changes what the comment is about (FMT-PIPE-002). Every requirement below that joins lines is subject to this guard and does not repeat it.

Example — neither the comment nor the directive lets the second argument join the first:

```csharp
class C
{
    void M()
    {
        Foo(out /* why */
            var value);
        Foo(a, // first
            b);
        Foo(a,
#if X
            b);
#else
            c);
#endif
    }
}
```

is left unchanged.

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

The condition on the comment is where it starts: a comment that starts on a line of its own leaves the statement behind its `*/` in every case, also where a blank-line requirement applies — the blank line then goes above the comment (FMT-BLANK-018). A `/** */` comment written behind code is such a comment: behind the previous statement or an opening brace, FMT-DOC-001 puts it on a line of its own before this phase runs, and behind a section's last label it moves with the first statement as FMT-BREAK-035 states, so the statement stays behind its `*/` and neither exception applies. The condition on the pair is the blank-line requirement: behind a comment that starts on the previous statement's line, a statement no requirement of FMT-BLANK separates from that statement stays behind the `*/`.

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

### FMT-BREAK-007 — One member per line

Every member of a compilation unit, a namespace, a file-scoped namespace, a type body — the body of a union declaration included —, or the body of an extension block MUST start its own line. A comment that trailed the previous member MUST stay on that member's line.

Why: As with statements, a member that shares a line with another is easily overlooked when reading or reviewing a type.

Example:

```csharp
class C
{
    int _a; /* c */ int _b;
    void M()
    {
    } void N()
    {
    }
}
```

```csharp
class C
{
    int _a; /* c */
    int _b;
    void M()
    {
    }
    void N()
    {
    }
}
```

Example — the members of a union declaration:

```csharp
union U(int, string)
{
    public int X => 1; public int Y => 2;
}
```

```csharp
union U(int, string)
{
    public int X => 1;
    public int Y => 2;
}
```

### FMT-BREAK-064 — Every extern alias, using directive, and file attribute list starts its own line

An extern alias directive, a using directive, or an attribute list of the compilation unit (`assembly:` or `module:`) MUST start its own line when it shares a line with the token in front of it, in a compilation unit, a namespace, and a file-scoped namespace. That token is the `;` that ends an extern alias directive, a using directive, or a file-scoped namespace's head, or the `]` of a file attribute list. A comment behind that token stays on its line, and the line break comes after the comment (FMT-BREAK-001). An element that already starts its line is not changed. The gap between two using directives is FMT-USING-003's, and the element behind a namespace's opening brace starts its line under FMT-BREAK-002.

These are all the elements of a header: a compilation unit holds its extern alias directives, its using directives, its attribute lists, and then its members; a namespace and a file-scoped namespace hold the same without attribute lists. The members start their lines under FMT-BREAK-007.

This requirement belongs to this phase, not to the using phase. The RH7201–RH7207 code fixes run the using phase alone (FMT-PIPE-030), so their output keeps the gap in front of the block and the gap behind it as written, for the reasons FMT-USING-003 states.

Why: Every other element of a header already starts its own line — a member, a using directive behind another, and the attribute list behind an attribute list — so the header reads as a list with one element per line. The code fixes that organize a using block change only the block they fix, so the decision is made where the whole document's line breaks are made.

Example:

```csharp
extern alias X;extern alias Y;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
extern alias X;
extern alias Y;
using System;
[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Example — the output above is left unchanged, because each element already starts its line.

Example — a comment behind the directive stays on the directive's line:

```csharp
using System; /* c */[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
using System; /* c */
[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Example — the using directive behind a file-scoped namespace's head:

```csharp
namespace N;using System;
class C
{
    int x;
}
```

```csharp
namespace N;
using System;
class C
{
    int x;
}
```

Example — the using directive behind an extern alias in a namespace:

```csharp
namespace N
{
    extern alias X;using System;
    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    extern alias X;
    using System;
    class C
    {
        int x;
    }
}
```

Example — the attribute list behind the directive that the using phase makes the block's last:

```csharp
using System.Text;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
using System;
using System.Text;
[assembly: CLSCompliant(true)]
class C
{
    int x;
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

### FMT-BREAK-060 — Every switch-expression arm starts its own line

Every arm of a switch expression MUST start its own line: a line break MUST stand in front of the first token of each arm, outside the text of a comment, as SHARED-BLANK-008 counts line breaks. A comma behind an arm that stands on the line on which the arm ends MUST stay there, and so MUST a trailing comma behind the last arm; the line break goes behind the comma, and behind a comment that trails the comma on its line (FMT-BREAK-001). This holds also when the arm in front ends on a later line than it starts — its value is a nested switch expression, an anonymous method, a lambda with a block body, or an object initializer —: the next arm starts the line behind the one on which that arm ends, and does not stay behind its closing brace. A comma that starts a line between two arms is moved behind the arm in front of it by FMT-BREAK-038.

An arm already on a line of its own keeps it, and the line breaks inside an arm are not this requirement's (Non-goals). Inside an interpolation of a non-verbatim interpolated string before C# 11, no line break is written, and the arms stay on their line (FMT-BREAK-044).

Why: The braces of a switch expression already start their own lines (FMT-BREAK-008), and every other construct laid out between braces on lines of their own — an object initializer (FMT-BREAK-021), a wrapped collection expression or pattern (FMT-BREAK-022) — gets one element per line. An arm behind another one is hidden at the end of a line, and one behind a closing brace reads as part of the arm above it. A comma ends its arm's line, as it ends an element's line in every other list (FMT-BREAK-012, FMT-BREAK-038). RH5206 does not report arms that share a line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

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

### FMT-BREAK-009 — Declaration semicolons stay on the declaration line

The terminating semicolon of a field, an event field, a delegate, and a property with an initializer MUST stay on the line that ends the declaration.

Why: A semicolon on a line of its own looks like an empty statement and splits a single declaration over lines for no reason. RH5113 reports the same shape.

Example:

```csharp
class C
{
    int _a
        ;
    event Action E
        ;
    int P { get; set; }
        = 5
        ;
}
delegate void D()
    ;
```

```csharp
class C
{
    int _a;
    event Action E;
    int P { get; set; } = 5;
}
delegate void D();
```

### FMT-BREAK-010 — The constructor initializer starts its own line

A constructor initializer (`: base(…)` or `: this(…)`) that shares the line of the parameter list MUST start its own line with its colon. This holds whether or not a line break follows the colon; a line break behind the colon is FMT-BREAK-055's.

Why: The initializer is a call that runs before the body; on its own line it is visibly separate from the parameters it receives.

Example:

```csharp
class C
{
    C(int a)
        : base(a)
    {
    }

    C() : this(1)
    {
    }
}
```

```csharp
class C
{
    C(int a)
        : base(a)
    {
    }

    C()
        : this(1)
    {
    }
}
```

### FMT-BREAK-055 — A constructor initializer wrapped behind its colon joins the colon's line

The formatter MUST remove the line breaks, and the blank lines with them, between the `:` of a constructor initializer and its `this` or `base` keyword, so that the keyword stands on the colon's line. This holds whether the colon ended the parameter list's line, which FMT-BREAK-010 then moves to a line of its own, or already stood on a line of its own. The gap in front of the colon is not this requirement's: the colon starts its own line by FMT-BREAK-010, and a line break that already separates it from the parameter list stays, with a comment behind the parameter list or without. The gap between the keyword and its argument list is FMT-BREAK-039's.

A comment, a directive, or disabled text in the gap behind the colon blocks the join (FMT-BREAK-001): the keyword then keeps its own line, a continuation line (FMT-INDENT-034).

In this requirement, a line break is one that SHARED-BLANK-008 counts: an end-of-line trivia, or the line break that ends a single-line comment, a `///` comment, or a directive. A line break inside the text of a multi-line comment (`/* … */`) is not one: a keyword that only such a comment puts on a later line of the text than the colon stands on the colon's line, so nothing is joined and the comment and the keyword stay as written. In `C(int a) : /* x⏎ y */ base(a)` the colon starts its own line (FMT-BREAK-010), and `base` stays behind the comment's closing line.

Why: A line break behind the colon leaves the colon with nothing behind it, and the `this` or `base` below it reads as a new line of the declaration rather than as the call the colon introduces. The line break structures nothing, as the one behind a base list's colon (FMT-BREAK-042) and the one behind a constraint clause's colon (FMT-BREAK-037), which are joined in the same way. A comment behind the colon cannot be crossed (FMT-BREAK-001); it is rare, so the keyword it keeps below the colon takes the continuation indent rather than a column of its own. No analyzer rule reports the wrap; the join is a formatter-only decision.

Example — a colon that ends the parameter list's line, a colon on its own line, and a blank line behind the colon:

```csharp
class C
{
    C(string s) :
        this(1)
    {
    }

    C(int a)
        :
        base()
    {
    }

    C(long a) :

        this(1)
    {
    }
}
```

```csharp
class C
{
    C(string s)
        : this(1)
    {
    }

    C(int a)
        : base()
    {
    }

    C(long a)
        : this(1)
    {
    }
}
```

Example — the join moves the initializer's argument list with it; its later arguments align under the first (FMT-INDENT-012):

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a) :
        base(a,
             2)
    {
    }
}
```

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a)
        : base(a,
               2)
    {
    }
}
```

Example — a comment behind the colon keeps the keyword on its own line, at the continuation indent; a comment in front of the colon is not in the gap, and the colon below it keeps its line:

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a) : // c
        base(a, 2)
    {
    }

    C(string s) // d
        : base(1, 2)
    {
    }
}
```

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a)
        : // c
            base(a, 2)
    {
    }

    C(string s) // d
        : base(1, 2)
    {
    }
}
```

### FMT-BREAK-011 — Parameter lists hug their declaration

A comma between parameters MUST stay at the end of the previous parameter's line, and the closing parenthesis MUST stay on the line of the last parameter. This holds for every parameter list — methods, constructors, operators, delegates, local functions, records, primary constructors, the case-type list of a union declaration (`union U(int, string)`), anonymous methods, parenthesized lambdas, and indexers, whose bracketed parameter list (`this[int a, int b]`) has its brackets in place of the parentheses (FMT-PIPE-014). The opening parenthesis MUST stay on the declaration line for every one of these parameter lists except a parenthesized lambda's; the opening bracket of an indexer's parameter list stays on the line of `this`. FMT-BREAK-058 joins a wrapped parameter list of an indexer onto one line; the commas and the closing bracket of one that stays on several lines are placed by this requirement.

The opening parenthesis of a parenthesized lambda is the lambda's first token unless a modifier or a return type stands in front of it, and this requirement does not move it: the requirement that owns the gap in front of the lambda decides it — inside a list element FMT-BREAK-015 joins it, as the first element of a list FMT-BREAK-012 does, and as an assignment's value FMT-BREAK-016 does — and where no requirement joins that gap, the phase leaves its line break and its blank lines as written (FMT-BREAK-030). When a modifier or a return type stands in front of the opening parenthesis, the gap in front of the parenthesis lies inside the lambda: behind a modifier FMT-BREAK-041 joins it, and behind a return type FMT-BREAK-045 does. A line break that another requirement inserts in front of the lambda — in front of an element of an initializer (FMT-BREAK-021) or of a collection expression (FMT-BREAK-022), or of a list element (FMT-BREAK-012) — stays, as in front of any other expression.

Why: A parenthesis or comma at the start of a line separates the declaration from its parameters or a parameter from its separator, which is easy to misread. RH5105, RH5106, and RH5107 report the same shapes. A parenthesized lambda has no name in front of its parameter list: its opening parenthesis starts an expression and is placed by the code around it, as RH5105 leaves it unreported. A rule that moved it would compete with the owner of the gap in front of the lambda; as an element of a wrapped list the lambda keeps its own line (FMT-BREAK-012).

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
- A list whose elements all start on one line, none of them spanning lines, is **single-line**, also when a line break stands behind its opening parenthesis or bracket. Its elements MUST stay on that line, and its first element MUST join the line of the opening parenthesis or bracket. The closing parenthesis of an argument list and of an attribute argument list is FMT-BREAK-059's; the closing parenthesis or bracket of a parameter list is FMT-BREAK-011's.
- A first element that a comment, a preprocessor directive, or disabled text keeps off the line of the opening parenthesis or bracket — one of them stands between the opening delimiter and the element's first token, and a line break separates the two — cannot join that line (FMT-BREAK-001). It MUST stay at the start of its own line, and the list is then **multi-line**, also when all its elements start on that one line: every element MUST start its own line, and the first element stays where it is. Whether a line break separates them is decided as SHARED-BLANK-008 counts line breaks: in `Foo( /* a⏎ b */ 1, 2)` the line break is inside the text of the comment, the first element is on the opening line, and the list stays single-line; in `Foo( // c⏎1, 2)` and `Foo(⏎/* c */⏎1, 2)` the first element is held, and the list becomes one element per line. A line break behind the opening delimiter with no comment, directive, or disabled text in the gap (`Foo(⏎1, 2)`) holds nothing, and the list is joined.

In a multi-line argument list and a multi-line attribute argument list, every comma MUST end the line of the element in front of it, as in a parameter list (FMT-BREAK-011): a comma that starts a line moves behind the element in front of it, and the element behind it starts its own line. A comment behind such a comma, on the comma's line, MUST move with the comma and stay behind it, as in a parameter list: `Foo(1⏎, /* c */ 2, 3)` becomes `Foo(1, /* c */⏎2,⏎3)`, and a `//` comment behind the comma keeps ending the line. This covers every comment the parser lets trail the comma: each `//` and `/* */` comment, and every comment in the documentation mode `None`, where `Foo(1⏎, /** c */ 2)` becomes `Foo(1, /** c */⏎2)`. A documentation comment (`/** */`, `///`) behind the comma in the documentation modes `Parse` and `Diagnose` is not covered: it is a documentation comment written behind code, which the documentation-comment phase places before the comma moves (FMT-PIPE-001; FMT-DOC-001 states that phase's relocation, and does not yet decide this position). It goes onto a line of its own in front of the element behind the comma, as it does for the same code written comma-last (`Foo(1, /** c */ 2,⏎3)`): `Foo(1⏎, /** c */ 2)` becomes `Foo(1,⏎⏎/** c */ 2)`, with the blank line in front of the comment that FMT-BLANK-012 gives a relocated documentation comment, and `Foo(1⏎, /// c⏎2)` becomes `Foo(1,⏎⏎/// c⏎2)`.

No comment, directive, or disabled text stands between an element and a comma on a later line: the formatter refuses an input that holds one there (FMT-UNSUP-009), so every comma that starts a line can move behind the element in front of it. A comment in front of a comma on the element's own line, such as `/* one */` in `Foo(1 /* one */, 2,⏎3)`, stays where it is.

Why: A partly wrapped list hides elements at the end of a line. Whether a list is wrapped is a question about its elements: a line break only behind the opening parenthesis puts every element on one line, so the list reads as a one-line list and is joined like one. A first element that a comment or a directive holds off the opening line already stands on a line of its own; joining it would cross the comment or the directive (FMT-BREAK-001), so the list is already wrapped at its first element and is laid out as a multi-line list around the held element. RH5102 and RH5109 do not report such a list when its elements all start on one line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). Such a list is rare: RH5035 and RH5038 report a comment inside a parameter or argument list. Keeping the first element on the opening line lets the remaining elements align under it (FMT-INDENT). A comma at the end of a line shows that the list continues, as it does in a parameter list (FMT-BREAK-011). A comment behind a comma stays behind it, as in a parameter list and in a constraint clause (FMT-BREAK-037), so it goes where the comma goes. A comma that a comment or a directive kept off the element's line could not move without crossing it (FMT-BREAK-001); the formatter refuses that shape instead of laying the list out around it (FMT-UNSUP-009). RH5101, RH5102, and RH5109 report partly wrapped lists.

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

### FMT-BREAK-013 — A multi-line element splits its list

When an element of an argument, parameter, or attribute argument list spans several lines — a nested wrapped list, a lambda with a block body, an initializer — the list MUST put every element on its own line, as if it were wrapped. A line break that a join of this phase removes inside the element does not make it span several lines (FMT-BREAK-063). The line break this phase writes behind a lambda's attribute list (FMT-BREAK-027) does: `P([A] (int x) => x, 1)` gets one argument per line, while a list that holds an index does not count that line break (FMT-BREAK-014). This holds for the bracketed parameter list of an indexer as for any other parameter list (FMT-BREAK-011): a parameter that spans several lines keeps FMT-BREAK-058 from joining the list.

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

### FMT-BREAK-063 — A line break a join removes counts by the construct around it

Where a construct is laid out by whether it, or one of its elements, spans several lines, a line break that a join of this phase removes inside that construct MUST count by the construct's kind, whichever requirement of this phase makes the join:

- **It does not count** for a list FMT-BREAK-012 lays out — an argument list, a parameter list, and an attribute argument list —, for a bracketed argument list that holds an index and an angle-bracket list FMT-BREAK-014 joins, for an indexer's parameter list FMT-BREAK-058 joins, for a conditional expression (FMT-BREAK-018), for an array initializer (FMT-BREAK-046), and for a constraint clause (FMT-BREAK-037). The construct is judged on the lines it has once the join is made, so a construct that spans several lines only because of the removed line break is laid out as the line it becomes: a list stays single-line, a conditional expression keeps `?` and `:` on its line, an array initializer keeps its braces on the line, and a clause stays unwrapped. For a list this holds wherever the join stands inside an element: directly in the element, inside a nested list at every depth, and inside a construct nested in the element whose lines FMT-BREAK-015 does not join, such as an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer, in a chain or not.
- **It counts** for a construct FMT-BREAK-022 decides — a collection expression, a list pattern, a property pattern clause, a parenthesized pattern, a positional pattern clause, and a complex element initializer: one that spans several lines only because of the removed line break gets one element per line, and the join is made inside its element. Such a construct nested in a construct of the first bullet passes the count on: it spans several lines, so a list FMT-BREAK-012 lays out around it becomes one element per line (FMT-BREAK-013), a conditional expression around it gets one branch per line, and an array initializer around it puts its braces on lines of their own.

The joins this covers are every join of this phase. Among them are a wrap inside a list element (FMT-BREAK-015), the line breaks around an assignment operator (FMT-BREAK-016, FMT-BREAK-047), a split member access (FMT-BREAK-020, SHARED-CHAIN-003, SHARED-CHAIN-006, FMT-BREAK-061), the line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line (FMT-BREAK-062), the line break in front of the opening parenthesis of an argument list (FMT-BREAK-039) and in front of its closing parenthesis (FMT-BREAK-059), the line break in front of an element access or a null-forgiving operator (FMT-BREAK-040), the continuations of FMT-BREAK-041, a lambda's return type (FMT-BREAK-045), a query clause's keyword (FMT-BREAK-048), a relational pattern's value (FMT-BREAK-049), a prefix operator's operand (FMT-BREAK-050), a name split at its `.` or `::` (FMT-BREAK-052), a postfix `++` or `--` (FMT-BREAK-053), an array rank specifier (FMT-BREAK-054), a declaration's type and the name it declares (FMT-BREAK-056), and the join of a nested single-line list behind its opening delimiter (FMT-BREAK-012) or of a nested index or angle-bracket list onto one line (FMT-BREAK-014).

The conditions, each with both sides:

- **A line break the join removes.** A line break that a comment, a directive, or disabled text keeps in the gap (FMT-BREAK-001) is not removed and counts for every construct: in `N(a // c⏎.Length, i)` the comment keeps the line break in front of `.Length`, so the argument spans two lines and the list gets one argument per line, while in `N(a⏎.Length, -⏎i)` both line breaks are removed and the list stays on one line.
- **Inside the construct.** The line break stands between the construct's first and last token. A line break in front of the construct's first token is not inside it and decides nothing about the construct: `M⏎(1, 2)` joins the `(` onto `M` (FMT-BREAK-039), and the list `(1, 2)` is single-line as written; `M(1,⏎2)` holds its line break inside the list, between two arguments, and gets one argument per line (FMT-BREAK-012).

This requirement decides only line breaks a join removes. A line break this phase keeps counts as written; a line break this phase writes counts as the requirement of the construct around it states (FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-018, FMT-BREAK-022, FMT-BREAK-061). This requirement specifies the count for the constructs it names and leaves every other construct to the requirements that lay it out.

Why: A list, an index, a conditional expression, an array initializer, and a constraint clause ask whether their parts are on one line. A line break that only split one part never separated two parts; once the phase joins it, the part is on one line, and keeping the construct wrapped would lay out a one-line construct as multi-line because of a line break that no longer exists. The first pass then already gives the construct its final layout, so formatting its output again leaves it unchanged (FMT-PIPE-004). The constructs of FMT-BREAK-022 keep the one-element-per-line layout their author's line breaks give them, whichever requirement later removes such a line break, as the maintainer decided for them (FMT-BREAK-022). One statement of the count keeps the requirements of the joins and of the constructs from naming the joins each on their own, which drifts as joins are added.

Example — the removed line breaks leave a list, an index list, a conditional expression, an array initializer, and a parameter list on one line, also in a nested list:

```csharp
using System;

class A : Attribute;

class C
{
    void M(int[] a, int[,] g, int i, bool b)
    {
        N(a
            .Length, -
            i);
        N(N(
            i, 1), 0);
        _ = g[N(i
            ),
            0];

        var x = b ? N
            (i) : i
            ++;
        var y = new[] { N
            (i), 0 };
    }

    void P([A]
        int a, int b = int
        .MaxValue)
    {
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    void M(int[] a, int[,] g, int i, bool b)
    {
        N(a.Length, -i);
        N(N(i, 1), 0);
        _ = g[N(i), 0];

        var x = b ? N(i) : i++;
        var y = new[] { N(i), 0 };
    }

    void P([A] int a, int b = int.MaxValue)
    {
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

Example — a collection expression and a list pattern still count the removed line break and get one element per line, and a collection expression in an argument makes its argument list one argument per line:

```csharp
class C
{
    void M(int i, int[] o)
    {
        int[] z = [N
            (i), 0];

        N(Sum([N
            (i), 0]), 0);
        _ = o is [>
            1, 2];
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }

    int Sum(int[] v)
    {
        return 0;
    }
}
```

```csharp
class C
{
    void M(int i, int[] o)
    {
        int[] z = [
                      N(i),
                      0
                  ];

        N(Sum([
                  N(i),
                  0
              ]),
          0);
        _ = o is [
                     > 1,
                     2
                 ];
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }

    int Sum(int[] v)
    {
        return 0;
    }
}
```

Example — a comment keeps the line break in front of the first link, which then counts, and the list gets one argument per line:

```csharp
class C
{
    void M(int[] a, int i)
    {
        N(a // c
            .Length, i);
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

```csharp
class C
{
    void M(int[] a, int i)
    {
        N(a // c
          .Length,
          i);
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

### FMT-BREAK-059 — The closing parenthesis of an argument list joins the last argument

When a line break separates the closing parenthesis of an argument list or of an attribute argument list from the token in front of it, the parenthesis MUST be joined onto that token's line: behind the last token of the last argument, or behind the opening parenthesis in a list without arguments. This holds for the argument list of an invocation, of an object creation and an implicit object creation, of a constructor initializer, of a primary-constructor base type, and of the `with(…)` element of a collection expression — every parenthesized argument list, the one syntax node kind those constructs share — and for the argument list of an attribute. It holds whatever the list's layout: on one line, one element per line (FMT-BREAK-012), and behind a last argument that spans several lines, such as a lambda or an anonymous method with a block body, an object initializer, a nested multi-line argument list, or a multi-line raw string literal, where the parenthesis joins the line on which that argument ends. Blank lines in the gap go with the join (FMT-BREAK-030).

Where a construct around the argument list is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, and a list FMT-BREAK-012 lays out, a bracketed argument list FMT-BREAK-014 joins, and a conditional expression (FMT-BREAK-018) are judged as the line they become, at every depth of nested argument lists.

A comment, a preprocessor directive, or disabled text in the gap between the token in front of the parenthesis and the parenthesis keeps the line break (FMT-BREAK-001): the parenthesis stays at the start of its line. That gap holds a `//` or a `/* */` comment behind the last argument on its line, and a comment or a directive on a line of its own in front of the parenthesis. A comment in front of the last argument, or inside it, is not in the gap and does not keep the parenthesis on its own line.

The bracketed argument list of an element access is joined by FMT-BREAK-014, and the closing parenthesis or bracket of a parameter list is placed by FMT-BREAK-011. This requirement specifies the closing parenthesis only of the argument lists it names and leaves every other parenthesized construct as the requirements that name it decide; a tuple expression keeps the line breaks the author wrote (Non-goals).

Why: A closing parenthesis alone on a line carries nothing and makes a call look unfinished on the line above it. A parameter list keeps its closing parenthesis on the line of the last parameter (FMT-BREAK-011), and the commas of an argument list already follow the parameter list (FMT-BREAK-012); the closing parenthesis follows them, so an argument list and a parameter list end alike. A `//` comment ends its line, and a directive must start one, so the parenthesis cannot join across either; a block comment in the gap stays where the author put it, as everywhere else this phase joins (FMT-BREAK-001). The removed line break counts for a surrounding construct as every join's does (FMT-BREAK-063), so an argument list split in front of either of its parentheses lays out alike; the maintainer decided this for the list around the argument list, at every depth. RH5102 does not report a closing parenthesis on its own line, and no rule reports it; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — in an invocation, an object creation, and a constructor initializer, behind a single-line and a multi-line list, in an empty list, and behind a last argument with a block body:

```csharp
using System;

class C
{
    C(int a, int b)
    {
    }

    C(int a)
        : this(a, 2
            )
    {
    }

    void M(int a, int b)
    {
        Foo(a, b
            );
        Foo(a,
            b
            );
        Foo(
            );
        var c = new C(a, b
            );
        Foo(a,
            () =>
            {
            }
            );
    }

    void Foo(params object[] values)
    {
    }
}
```

```csharp
using System;

class C
{
    C(int a, int b)
    {
    }

    C(int a)
        : this(a, 2)
    {
    }

    void M(int a, int b)
    {
        Foo(a, b);
        Foo(a,
            b);
        Foo();

        var c = new C(a, b);

        Foo(a,
            () =>
            {
            });
    }

    void Foo(params object[] values)
    {
    }
}
```

The blank lines around `var c` are FMT-BLANK-001's.

Example — a comment behind the last argument and a directive in front of the parenthesis keep it on its own line; a blank line in the gap goes with the join:

```csharp
class C
{
    void M(int a, int b)
    {
        Foo(a, b // c
            );
        Foo(a, b /* c */
            );
        Foo(a,
            b

            );
        Foo(a,
            b
#pragma warning disable CS0168
            );
#pragma warning restore CS0168
    }

    void Foo(params int[] values)
    {
    }
}
```

```csharp
class C
{
    void M(int a, int b)
    {
        Foo(a, b // c
            );
        Foo(a, b /* c */
            );
        Foo(a,
            b);
        Foo(a,
            b
#pragma warning disable CS0168
            );
#pragma warning restore CS0168
    }

    void Foo(params int[] values)
    {
    }
}
```

Example — attribute argument lists, an empty one included:

```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true
    )]
class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

[A(1, 2
    )]
[A(
    )]
class C;
```

```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

[A(1, 2)]
[A()]
class C;
```

Example — a primary-constructor base type's argument list, and a parenthesis behind an object initializer, a nested multi-line argument list, and a multi-line raw string literal:

```csharp
class B(int a);

class D(int a) : B(a
    )
{
    public int X { get; set; }

    int Bar(int a, int b)
    {
        return a + b;
    }

    void M()
    {
        Foo(new D(1)
            {
                X = 1
            }
            );
        Foo(Bar(1,
                2)
            );
        Foo("""
            x
            """
            );
    }

    void Foo(object value)
    {
    }
}
```

```csharp
class B(int a);

class D(int a) : B(a)
{
    public int X { get; set; }

    int Bar(int a, int b)
    {
        return a + b;
    }

    void M()
    {
        Foo(new D(1)
            {
                X = 1
            });
        Foo(Bar(1,
                2));
        Foo("""
            x
            """);
    }

    void Foo(object value)
    {
    }
}
```

Example — the other side: the closing parenthesis of a tuple expression is not an argument list's and keeps its line:

```csharp
class C
{
    (int, int) M(int a, int b)
    {
        var t = (a,
                 b
                 );

        return t;
    }
}
```

is left unchanged.

Example — an argument that spans lines only because of the line break in front of a nested argument list's closing parenthesis no longer spans lines once that parenthesis is joined, so the outer list stays on one line (FMT-BREAK-012):

```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1
            ), 2);
    }

    void Foo(params object[] values)
    {
    }
}
```

```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1), 2);
    }

    void Foo(params object[] values)
    {
    }
}
```

Example — the same at other depths and in the constructs around the argument list: inside an interpolation hole, in a bracketed argument list (FMT-BREAK-014), and in a conditional expression (FMT-BREAK-018) the removed line break does not count, and the construct stays on one line; a collection expression still counts it (FMT-BREAK-022) and gets one element per line:

```csharp
class C
{
    int this[int a, int b] => a + b;

    int Bar(int a)
    {
        return a;
    }

    void M(bool c)
    {
        Foo($"{Bar(1
            )}", 2);
        Baz([Bar(1
            )], 2);
        var x = this[Bar(1
            ),
            2];
        var y = c ? Bar(1
            ) : 2;
        int[] z = [Bar(1
            ), 2];
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

```csharp
class C
{
    int this[int a, int b] => a + b;

    int Bar(int a)
    {
        return a;
    }

    void M(bool c)
    {
        Foo($"{Bar(1)}", 2);
        Baz([
                Bar(1)
            ],
            2);

        var x = this[Bar(1), 2];
        var y = c ? Bar(1) : 2;
        int[] z = [
                      Bar(1),
                      2
                  ];
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

The blank line in front of `var x` is FMT-BLANK-001's.

### FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined

A wrapped bracketed argument list that holds an index, type argument list, type parameter list, and function-pointer parameter list MUST be joined onto one line, unless an element itself spans several lines. Whether an element of any of these lists spans several lines is judged on the element as this phase leaves it, for an angle-bracket list as for a bracketed argument list. A line break inside it that a join of this phase removes does not count (FMT-BREAK-063), such as a wrap inside the element that FMT-BREAK-015 joins (`m[i:⏎1,⏎2]`), the line breaks around an assignment operator that FMT-BREAK-016 joins (FMT-BREAK-047), the line breaks of a member access that FMT-BREAK-020 and the chain layout join (FMT-BREAK-061, `m[1,⏎int⏎.MaxValue]`), also inside an attribute argument of a type parameter (`class C<[A(int⏎.MaxValue)] T,⏎U>` becomes `class C<[A(int.MaxValue)] T, U>`), the line break behind a cast that FMT-BREAK-041 joins (`m[(int)⏎a,⏎2]`), and the line breaks in front of the closing parenthesis of an argument list or an attribute argument list that FMT-BREAK-059 joins. A line break the phase keeps inside the element counts, such as a binary operator wrap whose operator FMT-BREAK-017 moves to the start of the next line (`m[a +⏎b,⏎2]`). A line break the phase writes inside the element counts as well, also in an element written on one line: the line break the chain layout writes in front of a later link of a wrapped chain (`m[s⏎.Trim().Length,⏎2]`, SHARED-CHAIN-005), and the line breaks of a conditional expression with a nested conditional in a branch (`m[c ? 1 : d ? 2 : 3,⏎2]`, FMT-BREAK-018) or of an object or collection initializer (FMT-BREAK-021) keep their list wrapped.

In a list that holds an index, the line breaks a lambda's attribute list causes do not count: the element is judged as this phase would leave it if every attribute list of a lambda inside it (an `AttributeListSyntax` whose parent is a `LambdaExpressionSyntax`) that is written on the lambda's line stayed on that line. The line breaks this leaves out are the one the phase writes behind such a list, where FMT-BREAK-027 does not keep it on the lambda's line (FMT-BREAK-062), and every line break the phase writes in a construct of the element only because the lambda then spans two lines, at every depth and whatever construct stands between the index list and the lambda. Among them are the line breaks FMT-BREAK-013 writes between the elements of a list FMT-BREAK-012 lays out around the lambda, those of a conditional expression laid out one branch per line (FMT-BREAK-018), the braces of an array initializer on lines of their own (FMT-BREAK-046), and the one element per line of a collection expression (FMT-BREAK-022). So `this[[A] (int x) => x,⏎1]` becomes `this[[A]⏎(int x) => x, 1]`; `m[N(⏎[A] (int x) => x, 1),⏎2]` becomes `m[N([A]⏎(int x) => x,⏎1), 2]`, where the argument list of `N` gets one argument per line and the index list is joined; and in `m[c ? [A] (int y) => N(⏎y) : null,⏎1]` and `m[new Func<int, int>[] { null, [A] (int y) => N(⏎y) },⏎1]` the conditional gets one branch per line and the array initializer its braces on lines of their own, while the index list is joined behind `: null` and behind `}`. Because the element is judged with the lambda's attribute list on the lambda's line, the index list is joined whichever other line break inside the element a join removes (FMT-BREAK-063): `m[[A] (int x) => N(⏎x),⏎1]`, `m[[A] (int x) => x⏎.GetHashCode(),⏎1]`, and `m[[A] (int x, [A]⏎int y) => x,⏎1]` are joined as `m[[A] (int x) => x,⏎1]` is, for each of the three parents of an index list.

A line break with another cause counts as stated above, whichever construct inside the element holds it:

- A line break the author wrote and the phase keeps, behind the lambda's attribute list or anywhere else in the element: in `m[c ? [A]⏎(int y) => y : null,⏎1]` the conditional is laid out one branch per line and the index list stays wrapped, and in `m[N([A] (int x) => x,⏎1),⏎2]` the argument list of `N` is wrapped as written and the index list stays wrapped.
- A line break the phase writes whether or not the lambda's attribute list stays on its line: a conditional expression with a nested conditional in a branch gets one branch per line in any case (FMT-BREAK-018), so `m[c ? d ? [A] (int y) => y : null : null,⏎1]` stays wrapped.

This exception holds for a list that holds an index only: an argument list, a parameter list, and an attribute argument list count the line break behind a lambda's attribute list, and FMT-BREAK-013 gives them one element per line (`P([A] (int x) => x, 1)` becomes `P([A]⏎(int x) => x,⏎1)`); no lambda can stand in an angle-bracket list.

Because every element is judged as this phase leaves it, the first pass already gives the list its final layout, and formatting that output again leaves it unchanged (FMT-PIPE-004); a list that only a second pass joined would break that requirement, because formatting the first pass's output would still change it. The join only rewrites the gaps between the delimiters and the elements, so a comment behind the closing delimiter does not block it.

A bracketed argument list holds an index when its parent in the syntax tree is an `ElementAccessExpressionSyntax` (`m[1, 2]`, also behind a null-forgiving operator, `d![1, 2]`), the `ElementBindingExpressionSyntax` of a conditional element access (the `[1, 2]` of `c?[1, 2]`), or an `ImplicitElementAccessSyntax` (`[1, 2] = 3` in an object or dictionary initializer). Which of the three it is MUST NOT change whether the list is joined: `m[1,⏎2]`, `d![1,⏎2]`, and `c?[1,⏎2]` all become one line. The bracketed argument list of a fixed-size buffer's declarator (`fixed int b[3];`, parent `VariableDeclaratorSyntax`) holds a size, not an index, and this requirement does not decide it. For a conditional element access, this requirement owns the gaps from the list's `[` to its `]`; the gap in front of the `?` and the gap between the `?` and the `[` are FMT-BREAK-040's.

Why: These lists are short by nature and read as part of a name or an index; wrapping them breaks up a type or an access expression without making it clearer. The `?` of a conditional element access and the `!` of a null-forgiving operator in front of the brackets change what the access does when the receiver is null, not what its index is, so the index reads the same behind them. RH5307 reports a wrapped index list with the same guard. The maintainer decided that a list that holds an index judges a lambda's attribute list as if it stayed on the lambda's line, so neither the line break the phase writes behind it nor any line break that line break causes in the constructs around the lambda counts, while an argument list keeps counting it: this keeps the layout already decided for such a lambda in each list kind, and joins the index whichever other line break of the element the phase removes, so no wrapped index depends on a line break that no longer exists.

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

Example — an element is judged as the phase leaves it: a member access and a cast that the phase joins leave their lists on one line in the first pass; a binary operator wrap the phase keeps, a chain link the chain layout writes onto its own line, and a nested conditional the phase lays out one branch per line make their elements span several lines, so those lists stay wrapped; the line break the phase writes behind a lambda's attribute list does not count, and that list is joined:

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
        var v = this[[A]
                     (int x) => x, 1];

        return x + z + w + u + t + v;
    }
}
```

The blank line in front of `return` is FMT-BLANK-001's.

Example — a lambda whose attribute list the phase puts on its own line leaves a list that holds an index joined, for each of the three parents and whichever other line break inside the element a join removes, also when the lambda splits a nested argument list; a line break the author wrote between the arguments of the nested list keeps the index list wrapped, and an argument list around the lambda gets one argument per line:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i]
    {
        get => i;
        set { }
    }

    int this[int k, int i] => i;

    void M(C m)
    {
        _ = m[[A] (int x) => N(
            x),
            1];
        _ = m[[A] (int x) => x
            .GetHashCode(),
            1];
        _ = m?[[A] (int x) => N(
            x),
            1];
        _ = m[N(
            [A] (int x) => x, 1),
            2];
        _ = new C { [[A] (int x) => N(
            x),
            1] = 2 };
        _ = m[N([A] (int x) => x,
            1),
            2];
        P([A] (int x) => x, 1);
    }

    int N(int x)
    {
        return x;
    }

    int N(Func<int, int> f, int i)
    {
        return i;
    }

    void P(Func<int, int> f, int i)
    {
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i]
    {
        get => i;
        set
        {
        }
    }

    int this[int k, int i] => i;

    void M(C m)
    {
        _ = m[[A]
              (int x) => N(x), 1];
        _ = m[[A]
              (int x) => x.GetHashCode(), 1];
        _ = m?[[A]
               (int x) => N(x), 1];
        _ = m[N([A]
                (int x) => x,
                1), 2];
        _ = new C
            {
                [[A]
                 (int x) => N(x), 1] = 2
            };
        _ = m[N([A]
                (int x) => x,
                1),
              2];
        P([A]
          (int x) => x,
          1);
    }

    int N(int x)
    {
        return x;
    }

    int N(Func<int, int> f, int i)
    {
        return i;
    }

    void P(Func<int, int> f, int i)
    {
    }
}
```

Example — the line breaks a lambda's attribute list causes in a conditional expression and in an array initializer around the lambda do not count either: the conditional gets one branch per line and the array initializer its braces on lines of their own, while the index list is joined, for an implicit element access too; a line break the author wrote behind the lambda's attribute list counts, and so do the line breaks of a conditional with a nested conditional in a branch, so those index lists stay wrapped:

```csharp
using System;

class A : Attribute;

class C
{
    int this[object f, int i]
    {
        get => i;
        set { }
    }

    int N(int x)
    {
        return x;
    }

    void M(C m, bool c, bool d)
    {
        _ = m[c ? [A] (int y) => N(
            y) : null,
            1];
        _ = m[new Func<int, int>[] { null, [A] (int y) => N(
            y) },
            1];
        _ = new C { [new Func<int, int>[] { null, [A] (int y) => N(
            y) },
            1] = 2 };
        _ = m[c ? [A]
            (int y) => y : null,
            1];
        _ = m[c ? d ? [A] (int y) => y : null : null,
            1];
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    int this[object f, int i]
    {
        get => i;
        set
        {
        }
    }

    int N(int x)
    {
        return x;
    }

    void M(C m, bool c, bool d)
    {
        _ = m[c
                  ? [A]
              (int y) => N(y)
                  : null, 1];
        _ = m[new Func<int, int>[]
              {
                  null, [A]
                      (int y) => N(y)
              }, 1];
        _ = new C
            {
                [new Func<int, int>[]
                 {
                     null, [A]
                         (int y) => N(y)
                 }, 1] = 2
            };
        _ = m[c
                  ? [A]
              (int y) => y
                  : null,
              1];
        _ = m[c
                  ? d
                      ? [A]
              (int y) => y
                      : null
                  : null,
              1];
    }
}
```

This requirement decides the line breaks of this example; its columns are the indentation phase's (`indentation.md`).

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

### FMT-BREAK-058 — An indexer's parameter list is joined onto one line

The bracketed parameter list of an indexer whose `[` and `]` are on different lines MUST be joined onto one line: every parameter, every comma, and the closing bracket join the line of the opening bracket, which stays on the line of `this` (FMT-BREAK-011). Whatever puts the `]` on a later line than the `[` counts: two parameters that start on different lines, a line break behind the `[` or in front of the `]`, or a line break inside a parameter, also where every parameter starts on the line of the `[` (`int this[byte a, byte b = byte⏎.MaxValue]`). A list whose `[` and `]` stand on one line has nothing to join. A line break inside a parameter is not joined by this requirement but by the requirement of this phase that owns its gap, such as FMT-BREAK-019 for that member-access link; where none joins it, the parameter spans several lines and the first condition below keeps the list on several lines. This holds for every bracketed parameter list in the syntax tree (`BracketedParameterListSyntax`), whose parent is always an indexer declaration, so for every indexer, whatever its body and wherever and however it is declared; the rule does not look at the indexer's container or modifiers. For example, the indexer may have an expression body or an accessor list, may be declared in a class, a struct, a record, an interface, or an extension block (`extension(string s) { int this[int a, int b] => a; }`), may be abstract or partial — both the declaring and the implementing part — and may be an explicit interface implementation (`int I.this[int a, int b]`). The blank lines of a joined gap go with the join, as in every gap the phase joins (FMT-BREAK-030). Every other parameter list — of a method, a constructor, an operator, a delegate, a local function, a record, a union, an anonymous method, or a lambda — is not joined by this requirement and keeps the layout of FMT-BREAK-012.

Two conditions keep the list from being joined. A list that either of them holds is laid out as every other parameter list is, with one parameter per line (FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013):

- **A parameter that spans several lines.** Whether a parameter spans several lines is judged on the parameter as this phase leaves it: every line break inside it that a join of this phase removes does not count (FMT-BREAK-063), and every line break the phase keeps inside it does. The joins that do not count are not only those of FMT-BREAK-015 and FMT-BREAK-016: they include, for example, a member-access link the phase joins (`byte b = byte⏎.MaxValue`, FMT-BREAK-019) and a line break behind a parameter's attribute lists, which stay on the parameter's line (`[A]⏎ushort a`, FMT-BREAK-027). The line breaks that count include, for example, those of a multi-line raw string, of a binary operator wrap the phase keeps (`short b = 1 +⏎2`, FMT-BREAK-017), and of a tuple type or an attribute list inside the parameter that the phase keeps over several lines. A list is therefore decided in one pass (FMT-PIPE-004): a list joined only on a second pass, after the first pass had joined its parameters, would not be stable. A multi-line raw string as a default value keeps the list on several lines; a line break between a parameter's type and its name (`uint⏎a`), which FMT-BREAK-015 joins, does not.
- **A comment, a directive, or disabled text inside the list** — in the trivia of a token from the `[` through the `]`, other than the leading trivia of the `[` and the trailing trivia of the `]`. It keeps the whole list from being joined, wherever in the list it stands, also when it is a block comment on one line in a gap the join would not cross (`short a /* a */,⏎short b`). A comment in front of the `[`, such as `this /* c */ [`, is outside the list and does not keep it from being joined.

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

Example — a parameter that spans lines, a comment, and a directive inside the list keep it on several lines, one parameter per line; a wrap inside a parameter that FMT-BREAK-015 joins, and a comment in front of the `[`, do not:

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

    int this /* c */ [ulong a,
                      ulong b] => 1;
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

    int this /* c */ [ulong a, ulong b] => 1;
}
```

Example — a line break inside a parameter that the phase joins, such as a member-access link or the line break behind an attribute list, does not keep the list from being joined, in one pass, also where every parameter starts on the line of the `[`; a line break the phase keeps inside a parameter, such as a binary operator wrap, a tuple type, or an attribute list over several lines, keeps one parameter per line:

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

    int this[long a,
             (int X,
              int Y) b] => 1;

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

### FMT-BREAK-015 — Wraps inside a list element are joined

A line inside an element of an argument, parameter, function-pointer parameter, attribute argument, tuple, or type-argument list that starts at a token other than the element's first token MUST be joined onto the previous line. A gap whose layout another requirement owns MUST NOT be joined by this rule: list boundaries, the opening parenthesis of a parameter list other than that of a parenthesized lambda without an explicit return type (behind a lambda's return type, FMT-BREAK-045 joins it), the opening parenthesis of an argument list (FMT-BREAK-039), the gap in front of an element access, a conditional element access, or a null-forgiving operator and the gap inside a conditional element access (FMT-BREAK-040), operator wraps of binary, conditional, member-access, postfix, `is`-pattern, and assignment expressions (FMT-BREAK-016 to FMT-BREAK-020), multi-line literals, attribute placement, every line inside a nested braced, bracketed, or query construct, and the gaps FMT-BREAK-041 joins, which it joins inside a list element as anywhere else and of which it is the one owner — behind a lambda's modifier, so in front of the `(` of a lambda without a return type in `N(static⏎(int x) => x)`, in front of a lambda's `=>` in `Bar(x⏎=> x + 1)`, and behind a lambda's `=>` in `Bar(x =>⏎x + 1)`, among others. The same holds for the gaps FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-052, FMT-BREAK-053, FMT-BREAK-054, and FMT-BREAK-056 join, each the one owner of its gaps inside a list element as anywhere else: behind a relational pattern's operator (`N(o is >⏎1)`), behind a prefix operator (`N(-⏎a)`), next to the `.` or `::` of a name (`N(default(System.⏎String))`), in front of a postfix `++` or `--` (`N(i⏎++)`), in front of an array rank specifier (`void M(int⏎[] a)`), and between the type of a declaration expression and its designation (`N(out int⏎x)`, `(int⏎c, int d) = t`). The gap between a parameter's type and its name, and between a tuple element's type and its name in a tuple type (`(int⏎a, int b) t;`), is not a declaration FMT-BREAK-056 names: it stays a wrap inside the element, which this rule joins. The operator wrap of a postfix expression is the gap behind its `++`, `--`, or null-forgiving `!`: this rule does not join it, also where no other requirement joins it, as in front of the `..` of a range (`xs[i++⏎..j]` keeps its line break, while `xs[i⏎..j]` is joined); the gap in front of the operator is FMT-BREAK-053's or FMT-BREAK-040's. This rule joins the opening parenthesis of a parenthesized lambda without an explicit return type only where none of these owners decides its gap, as behind the `:` of a named argument (`N(f:⏎(x) => x)`). The `=` of a parameter's default value is not such an operator wrap: the gap in front of it is a wrap inside the element, and this rule joins it, in a bracketed parameter list as in a parenthesized one (FMT-BREAK-016 defers to it there). The gap behind it is not this rule's: FMT-BREAK-016 places the value, as for every equals-value clause.

Why: A wrap such as `out⏎var value` or `message:⏎"x"` splits one element over two lines without structuring anything. Joining runs before the list layout, so a list that was multi-line only because of such a wrap is laid out as the one-line list it becomes. No analyzer rule reports these wraps; the join is a formatter-only decision.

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

### FMT-BREAK-016 — Assignments keep target, operator, and value together

The operator of an assignment MUST stay on the line of its target, and the value MUST start on the line of the operator. This holds for every assignment operator — `=` and every compound assignment operator, such as `+=`, `-=`, `|=`, `<<=`, and `??=` — and for the `=` of a variable declarator, a property initializer, an enum member's value, a parameter's default value (FMT-PIPE-014), an anonymous-object member declarator (`new { A = 1 }`), a `let` clause of a query (`let y = x`), and a using alias (`using Text = System.Text;`, also with `global` and inside a namespace), whose name is its target and the namespace or type it names its value. A value that spans several lines starts on the operator line and keeps its own layout; a collection expression assigned to a target, and an initializer assigned inside an object initializer, keep their opening delimiter on the operator line. An initializer is assigned inside an object initializer when it is the right operand of an assignment that is an element of an object initializer, whether the assignment's target is a member (`Inner = { … }`) or an index (`[0] = { … }`), and whatever the initializer holds: a collection initializer (`Items = { 1 }`, `Headers = { { "a", "b" } }`), an object initializer that sets members (`Inner = { X = 1 }`) or entries through an index (`Headers = { ["a"] = "b" }`), or nothing (`Items = { }`). An initializer that belongs to an object creation behind the `=` (`Next = new D { X = 3 }`) is not one: the `new` is the value's first token and starts on the operator line, and FMT-BREAK-021 puts the creation's opening brace on a line of its own. This requirement is the one owner of the gap between the assignment operator and the opening brace of an initializer assigned inside an object initializer: it joins the brace onto the operator line, also when the author wrote the brace on a later line, and the blank lines of the gap go with the join (FMT-BREAK-030); FMT-BREAK-021, which lays out the elements and the closing brace of that initializer, leaves the gap to it. Inside a parameter list, this requirement does not decide the gap in front of a parameter's default `=`: FMT-BREAK-015 owns it and joins it as a wrap inside a list element, which gives the layout stated here. The value behind the `=` is placed by this requirement, for a parameter's default as for every equals-value clause, so a multi-line literal default starts on the `=` line (`string s = """`) although FMT-BREAK-015 does not join a multi-line literal. This requirement is the one owner of the gap behind a parameter's default `=`; FMT-BREAK-015 leaves that gap to it, whatever value stands behind the `=`.

A binary operator is not an assignment operator: `a⏎+ b` is laid out by FMT-BREAK-017, while `a⏎+= b` is joined by this requirement.

The join in front of and behind the `=` of an anonymous-object member declarator and of a `let` clause never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse these two joins. Neither does the join behind an assignment operator — `=` and every compound operator — or behind the `=` of a variable declarator, a property initializer, an enum member, or a parameter's default value: the formatter refuses an input that holds a comment, a directive, or disabled text there (FMT-UNSUP-020), and behind the `=` of a using alias as well (FMT-UNSUP-022), so no value behind an operator or an `=` is kept on a line of its own by one. The join in front of an assignment operator, and in front of the `=` of a variable declarator, a property initializer, an enum member, or a using alias, keeps FMT-BREAK-001's refusal: a comment in front of the operator or the `=` keeps it on a line of its own.

Why: Splitting the target from its value makes the reader search for what is assigned to what, whichever operator assigns it and whichever construct the `=` belongs to. RH5111 reports the same shapes for the `=` of an assignment, a declarator, a property, an enum member, and a parameter; the formatter lays out the compound assignment operators alike as well (FMT-PIPE-014). An anonymous-object member and a `let` clause name a value with `=` in the same way, so they are laid out as one syntax family with the others, as the maintainer decided; no rule reports them, which the formatter may do (P11). A using alias names a type with `=` as a declarator names a value, and its `=` on a line of its own read like a new directive, so it is laid out with the family as well, with its name, its `=`, and its target on one line, as the maintainer decided; no rule reports it either. The opening brace of an initializer assigned inside an object initializer is the value's first token behind the operator, like the `[` of a collection expression, so this requirement decides its line, and one owner decides the gap once. Its line does not depend on what the initializer holds or what its target is: an empty `{ }`, which the parser reads as an object initializer, an initializer that sets members, one that sets entries through an index, and one assigned to an index are laid out like a collection initializer, as the maintainer decided, so the same `{` does not move when an element is added or removed, and the two ways of writing the entries of a dictionary (`{ "a", "b" }` and `["a"] = "b"`) share one layout. A brace the author wrote below the `=` is joined like one written on the `=` line, as the maintainer decided, and RH5111 reports it below the `=`.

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

### FMT-BREAK-061 — A member access joined inside a list element does not wrap its list

A line break that this phase removes from a member access inside an element of an argument list, a parameter list, or an attribute argument list MUST NOT make the list multi-line (FMT-BREAK-012). These line breaks are:

- the line break behind the `.` of a member access or a member binding, which FMT-BREAK-020 joins (`e.⏎B`, `e?.⏎B`);
- the line break in front of the operator of a chain's first link, which SHARED-CHAIN-003 joins (`e⏎.B`, `e⏎?.B`, `e⏎!.B`);
- the line break inside the operator of a chain's first link, which SHARED-CHAIN-006 moves in front of the operator and SHARED-CHAIN-003 then joins (`e?⏎.B`).

The list is laid out on the lines its elements have once those joins are made, and once the line breaks this phase writes inside them are written. When no line break is left between two elements and no element spans several lines, the list is single-line, and its elements MUST stay on one line. This holds for every `ArgumentListSyntax` alike, whichever node owns it: a call, an object creation, an implicit object creation (`new(e.⏎B, y)`), a `base` or `this` constructor initializer, and the base type of a type with a primary constructor (`class D(E e) : B(e.⏎B, 1);`). It holds for every parameter list FMT-BREAK-012 lays out — of a method, a constructor, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record —, where the member access stands in a parameter's default value (`void P(int a = K⏎.V, int b = 0)`). It also holds for an indexer's bracketed parameter list that FMT-BREAK-058 keeps from being joined, which FMT-BREAK-012 lays out as every other parameter list: in `int this[int a = K⏎.V, /* c */ int b = 0]` the comment keeps FMT-BREAK-058 from joining the list, the member access is joined, and the parameters stay on one line. A list FMT-BREAK-058 joins is on one line anyway. It holds for every attribute argument list, whether the element is a positional argument or a named one (`[A(K.⏎V, 1)]`, `[A(K.⏎V, P = 1)]`).

A bracketed argument list that holds an index is decided by FMT-BREAK-014, which judges its elements once the same joins are made, for each of its three parents (an element access, the element binding of a conditional element access, and an implicit element access in an initializer) and each of the three line breaks above. So `e[e.⏎B,⏎y]`, `e[e⏎.B,⏎y]`, and `e?[e.⏎B,⏎y]` become `e[e.B, y]`, `e[e.B, y]`, and `e?[e.B, y]`, and the index list of `new E { [e.⏎B,⏎y] = 1 }` becomes `[e.B, y]`, in the first pass (FMT-PIPE-004).

The join leaves the element on one line wherever the member access stands in the element's expression, unless a construct between the element and the member access lays out its own lines. Examples are the member access as that expression (`M(e.⏎B, y)`), as the value of an assignment (`M(x = e.⏎B, y)`), inside parentheses, in a lambda's expression body, in a branch of a conditional expression, in an interpolation hole, inside an element access's index (`M(arr[e.⏎B], y)`), in an array initializer written on one line (`M(new[] { e.⏎B }, y)`), in a clause of a query expression (`M(from a in s select a.⏎B, y)`), and inside the argument list of a nested call, at every depth (`M(Id(e.⏎B), y)`, `M(Two(e.⏎B, y), y)`). The lines of a construct that lays out its own lines are decided by that construct's requirement. When the construct spans several lines, the element does too, and FMT-BREAK-013 makes the list multi-line. A collection expression is one such construct: FMT-BREAK-022 judges it on the lines it is written on, so `M([e.⏎B, y], y)` becomes one argument per line, with the collection expression one element per line.

The condition is the line break that remains once the join is made, on either side:

- A line break the join removes counts for nothing (FMT-BREAK-063): `M(e.⏎B, y)` and `M(e⏎.B, y)` become `M(e.B, y)`.
- A line break the join leaves between two elements is decided by FMT-BREAK-012: `M(e.⏎B,⏎y)` becomes `M(e.B,⏎y)`.
- A line break left inside the element is decided by FMT-BREAK-013. Such a line break remains, or is written, in three cases:
  - A later link of a wrapped chain that the author put on its own line keeps it (SHARED-CHAIN-002): in `M(e.F⏎.B, y)` the link `.B` stays on its own line.
  - The chain layout writes a line break in front of a later link of a wrapped chain (SHARED-CHAIN-005). A line break this phase writes counts as one the author wrote, as it does for FMT-BREAK-022: in `M(e⏎.G().H(), y)` the line break in front of `.G()` is joined, the chain stays wrapped, and `.H()` starts its own line, so the element spans two lines and the list is one argument per line.
  - A comment, a directive, or disabled text in front of the first link keeps that link on its line (SHARED-CHAIN-004).

This requirement decides only the line breaks of a member access named above. The other joins inside a list element are decided by their own requirements, such as FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, FMT-BREAK-059, and FMT-BREAK-062.

Why: FMT-BREAK-012 asks whether the elements of a list are on one line. A line break that only split a member access inside one element never separated two elements. Once the phase joins it, the element is on one line, and keeping the list wrapped would lay out a one-line list as multi-line because of a line break that no longer exists. The joins of FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, and FMT-BREAK-059 inside a list element already leave their list on one line, and a conditional expression is likewise judged once the member access is joined. The maintainer decided that the member access is laid out alike, and that this holds for parameter lists and attribute argument lists as it does for argument lists, since FMT-BREAK-012 lays out all three by one rule. No analyzer rule reports either layout ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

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

An attribute list of the lambda itself, in front of its parameter list, belongs to no parameter; what decides is whether FMT-BREAK-027 keeps it on the lambda's line:

- An own list whose target is `param:` or `typevar:` stays on the lambda's line (FMT-BREAK-027). The line break that join removes behind it counts for nothing, as behind a parameter's list, whatever token stands behind it — a modifier such as `static` or `async`, a return type, another attribute list of the lambda, or the parameter list — and with the same conditions (a comment, a directive, or disabled text in the gap keeps its line break). The lambda is then an element on one line of every list that holds it: `M([param: A]⏎(int a) => a, y)` becomes `M([param: A] (int a) => a, y)`, `M([param: A]⏎int (int a) => a, y)` becomes `M([param: A] int (int a) => a, y)`, and `M([param: A]⏎static (int a) => a, y)` becomes `M([param: A] static (int a) => a, y)`. A line break behind another own list is decided by that list's target, as in the next bullet: in `M([param: A]⏎[B]⏎(int a) => a, y)` the line break behind `[param: A]` is removed, the one behind `[B]` stays, and the lambda spans two lines.
- An own list of any other target — none, `return:`, `method:`, or a specifier the compiler does not know — is not kept on the lambda's line by FMT-BREAK-027, and this requirement does not decide the line break behind it. The phase keeps that line break, so the lambda spans two lines, and FMT-BREAK-013 makes its list one element per line: `M([A]⏎(int a) => a, y)` and `M([return: A]⏎(int a) => a, y)` get one argument per line. A list that holds an index does not count the line break the phase writes there, nor any line break it causes in the constructs around the lambda (FMT-BREAK-014).

The condition is the line break that remains in the parameter once the join is made, on either side:

- A line break the join removes counts for nothing (FMT-BREAK-063), and so does a blank line the join removes with it: `void P([A]⏎int a, int b)`, `void P([A]⏎⏎int a, int b)`, `void P(int a, [A]⏎int b)`, and `void P(⏎[A]⏎int a, int b)` become one line each.
- A comment, a directive, or disabled text in the gap keeps its line break (FMT-BREAK-001), which then counts: in `void P([A] // c⏎int a, int b)` and `void P([A]⏎/* c */ int a, int b)` the parameter spans two lines, and the list gets one parameter per line (FMT-BREAK-013).
- A line break inside an attribute list, from its `[` through its `]`, is not in the gap. One that this phase keeps there — between two attributes, in an attribute argument list that stays multi-line, or behind the `[` or in front of the `]` — counts: `void P([A(1,⏎2)] int a, int b)` and `void P([A,⏎B] int a, int b)` get one parameter per line. One that this phase removes there is decided by the requirement that removes it, not by this one; `void P([A(1⏎)] int a, int b)`, whose line break FMT-BREAK-059 joins, stays on one line (FMT-BREAK-012). Where lists of one target are merged, FMT-STRUCT-029 decides which line breaks inside them the merge keeps: `void P([A,⏎D] [B] int x, int y)` becomes `void P([A, D, B] int x, int y)`.
- A line break between two parameters is decided by FMT-BREAK-012: `void P([A]⏎int a,⏎int b)` becomes `void P([A] int a,⏎int b)`.

Why: FMT-BREAK-012 asks whether the elements of a list are on one line. A line break behind a parameter's attribute list never separated two parameters; once the phase joins it, the parameter is on one line, and keeping the list wrapped would lay out a one-line list as multi-line because of a line break that no longer exists. The joins of FMT-BREAK-015, FMT-BREAK-047, FMT-BREAK-059, and FMT-BREAK-061 inside a list element already leave their list on one line, and FMT-BREAK-058 and FMT-BREAK-014 already judge an indexer's parameter list and a type parameter list after this join. The maintainer decided that this join is laid out alike, for every parameter list, for every list around such a lambda, for a line break between two attribute lists of one parameter, and for the join of a lambda's own `param:` or `typevar:` list, which FMT-BREAK-027 keeps on the lambda's line as it keeps a parameter's list. A comment or a directive in the gap cannot be crossed (FMT-BREAK-001), and a line break this phase keeps inside an attribute list is not joined, so either still leaves the parameter on several lines. RH5523 and RH5524 report a parameter's attribute list off the parameter's line and a second list of one target, and their fixes already give the one-line list; no rule reports the wrapped list (RH5102, RH5109; [P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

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

Example — a lambda's own `param:` or `typevar:` list, in front of its parameter list and in front of its return type, as the first and as a later argument; an own list without a target or with `return:` keeps its line break (the input compiles with warning CS0657):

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
        M([A]
          (int a) => a,
          y);
        M([return: A]
          (int a) => a,
          y);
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

### FMT-BREAK-017 — Binary operators start the continuation line

When a binary expression is wrapped at its operator, the operator MUST start the continuation line instead of ending the previous one. The `is` of a type test (`o is string`, a binary expression) is the one exception: an `is` at the end of a line stays there, and the type behind it joins it (FMT-BREAK-041); an `is` that starts a line keeps its place. The `as` of a conversion and every other binary operator move. The formatter never wraps a binary expression the author wrote on one line.

A binary pattern is laid out as a chain. The chain of a binary pattern is the pattern together with every binary pattern that is its left or right operand, directly and not through a parenthesized pattern, and so on down; its combinators are the `and` and `or` of those patterns. A chain is wrapped when a line break stands next to one of its combinators — between the combinator and the last token of the pattern in front of it, or between the combinator and the first token of the pattern behind it — or when an operand next to one of its combinators is a property, list, or parenthesized pattern that spans several lines, or a recursive pattern whose positional pattern clause spans several lines (`(2,⏎3)` in `o is (1, 1) and (2,⏎3)`). In a wrapped chain, every combinator MUST start its own line, and the right pattern of each combinator MUST join it, except where FMT-BREAK-022 starts that pattern's first token on a line of its own, which keeps its own line below the combinator. FMT-BREAK-022 alone decides that exception, by its own conditions: it holds for the opening parenthesis of a parenthesized pattern and for the opening brace of a property pattern without a type, each when it spans several lines, unless a `case` label introduces that pattern (FMT-BREAK-022). In a pattern a `case` label introduces, that brace or parenthesis is a first token like any other and joins the combinator, wherever the author broke the line: `case 1 or⏎(2 or⏎3):` puts `or (` on one line. A chain that is not wrapped keeps its layout. This holds in an `is` expression, a `case` label, a switch-expression arm, and every other place a pattern stands. A parenthesized pattern starts a chain of its own: `x is 1 or (2 or 3)` holds two chains, and the inner one is wrapped or not by its own combinator.

The join of a right pattern onto its combinator never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one between a combinator and its right pattern (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse this join, and no line behind a combinator is left for FMT-INDENT-034 to place.

Why: An operator at the start of a line shows at a glance how the line continues the expression, and lines up the operands of a long condition. RH5302 reports the same shape for logical expressions. A pattern chain reads the same way: with each combinator at the start of its line, the combinators line up under the `is` or under the first pattern (FMT-INDENT-019), and every line shows how it continues the pattern, as the maintainer decided. A chain wrapped at one combinator is wrapped at all of them, as the maintainer decided, so that the patterns it tests stand one per line rather than some on a line and some apart; a binary expression keeps the author's choice of where to wrap, because its operands are expressions of any length. The `is` of a type test keeps its type on its line because it reads like the `is` of a pattern, which the maintainer joined with its pattern, and a reader cannot see which of the two the parser made of `o is string`. The join of the right operand onto its operator's line never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-011), so FMT-BREAK-001 never has to refuse this join. A combinator next to a multi-line property, list, positional, or parenthesized pattern starts its own line so that the delimited pattern reads as a block; FMT-BREAK-022 then keeps the pattern's opening delimiter on its own line below the combinator, as it does below the `is` (FMT-BREAK-041), outside a pattern a `case` label introduces. Where FMT-BREAK-022 leaves the brace of a property pattern or the parenthesis of a parenthesized pattern on the line it is written on — in a pattern a `case` label introduces — no requirement keeps it apart from the combinator, so it joins the combinator, as the maintainer's scheme decides for every gap where nothing stands; reading FMT-BREAK-022's condition rather than a copy of it gives one layout for one tree, wherever the author broke the line.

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

A conditional expression on one line MUST stay on one line. A conditional expression that spans several lines, and every conditional expression that contains a nested conditional in a branch, MUST put `?` and `:` at the start of their own lines, each followed by its branch; nested conditionals are laid out the same way.

A branch holds a nested conditional when the branch, once the parenthesized expressions that wrap it are taken away, is itself a conditional expression: the `false` branch of `a ? 1 : b ? 2 : 3`, the `true` branch of `a ? (b ? 1 : 2) : 3`, and the `false` branch of `a ? 1 : ((b ? 2 : 3))`. A conditional expression anywhere else inside the conditional is not a nested conditional of it, and does not by itself spread it:

- one that is an operand, an argument, or another part of an expression in a branch, such as `a ? (b ? 1 : 2) + 1 : 3` and `a ? N(b ? 1 : 2) : 3`;
- one in the condition, such as `(a ? b : c) ? 1 : 2`;
- one in the body of a lambda expression or an anonymous method in a branch, such as `a ? () => b ? 1 : 2 : null`.

Whether a conditional expression is on one line is judged on the lines the other requirements of this phase leave inside it:

- A line break this phase writes inside a branch counts as one the author wrote: a conditional written on one line whose branch this phase lays out over several lines — an initializer (FMT-BREAK-021), the block of a lambda or an anonymous method (FMT-BREAK-002, FMT-BREAK-006), a collection expression or a pattern FMT-BREAK-022 wraps — spans several lines and gets one branch per line, so `i > 0 ? new D { X = 1 } : null` puts `?` and `:` at the start of their own lines.
- A line break that a join of this phase removes inside a branch does not count: the conditional is judged as the line it becomes (FMT-BREAK-063), so `b ? x⏎=> x : null` stays on one line as `b ? x => x : null`.

Why: A partly wrapped conditional mixes the two shapes and hides a branch at the end of a line. A nested conditional on one line is hard to parse, so it is always spread out. Parentheses around a branch do not change what the reader has to parse: `a ? (b ? 1 : 2) : 3` makes the same two decisions as `a ? 1 : b ? 2 : 3`, so the maintainer decided that it is spread the same way; a conditional inside an operand, an argument, the condition, or a lambda body is a value inside a larger expression, not a further level of the decision, and stays on its line. A branch that the phase lays out over several lines already breaks the one-line shape, as a multi-line element splits its list (FMT-BREAK-013); keeping `?` and `:` on its lines would hide the other branch behind it; the maintainer decided that such a branch counts. Which of these shapes RH5308 reports is RH5308-001's to state; where this requirement spreads a conditional the rule does not report, such as one written on one line, the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The join of a branch onto its operator's line never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-008), so FMT-BREAK-001 never has to refuse this join.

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

The formatter MUST lay out member-access chains as the shared chain policy specifies: it never starts a wrap (SHARED-CHAIN-002), joins the first link to the root's line (SHARED-CHAIN-003) unless a comment, directive, or disabled text is in the way (SHARED-CHAIN-004), starts every later call of a wrapped chain on its own line, and the first call when the line the root ends on does not reach it (SHARED-CHAIN-005), and moves a line break out of a link operator (SHARED-CHAIN-006).

A link whose operator stands behind the closing `*/` of a comment that spans several lines does not start its line (SHARED-COMMENT-012). In a wrapped chain, the formatter MUST break the line in front of its operator as SHARED-CHAIN-005 asks, whatever column the comment's last line starts in — for a later link, and, by the exception SHARED-CHAIN-005 states, for a prefix link and for the first invoked link too.

The line break the formatter moves out of a link operator (SHARED-CHAIN-006) never has a comment, a directive, or disabled text beside it: the formatter refuses an input that holds one between the tokens of a link operator (FMT-UNSUP-015), so FMT-BREAK-001 never has to refuse that join, and every token of a link operator stands on the line of the operator's first token.

Why: The analyzer rules RH5112, RH5201, and RH5048 report against the same policy; a formatter that laid out chains differently would produce code those rules report. The other examples are in the shared spec.

Example — `.D` stands behind the comment's last line, so the line breaks in front of it and `.D` aligns with the other calls:

```csharp
class C
{
    object M(dynamic a)
    {
        var r = a.B()
                 .C()

                 /* x
        */ .D();

        return r;
    }
}
```

```csharp
class C
{
    object M(dynamic a)
    {
        var r = a.B()
                 .C()

                 /* x
        */
                 .D();

        return r;
    }
}
```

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

The initializer of an object creation (`new Foo { … }`, `new() { … }`), a collection initializer, an anonymous object creation, and the initializer of a `with` expression MUST put the opening brace, every element, and the closing brace on their own lines, also when the author wrote it on one line. An initializer assigned inside an object initializer (FMT-BREAK-016) — a collection initializer (`Items = { … }`), an object initializer that sets members or entries (`Inner = { … }`, `[0] = { … }`, `Headers = { ["a"] = … }`), or an empty one — keeps its opening brace on the `=` line, where FMT-BREAK-016 keeps or joins it, and puts every element and its closing brace on their own lines; this requirement does not decide the gap in front of that brace. Array initializers (`new int[] { 1, 2 }`, `int[] f = { 1, 2 }`) keep the author's layout, apart from the lines of their braces, which FMT-BREAK-046 decides, and a comma that starts a line, which FMT-BREAK-038 moves. The commas of every initializer this requirement names are FMT-BREAK-038's.

Why: An initializer sets several independent values; one per line makes each visible and gives each its own diff line. A `with` initializer sets values the same way. Array initializers are often long lists of literal data, for which one element per line would explode the file. Moving a comma that starts a line keeps the number of lines: only the side of the comma the line break stands on changes, so the array keeps its author's line count (FMT-BREAK-038). RH5301 reports the object initializer of an object creation, and RH5303 its collection initializer, also when it is written on one line. RH5304 reports a collection initializer assigned inside an object initializer when its target, its `=`, and its opening brace are not on one line, or when it is wrapped without being laid out as a block, so it does not report one written on one line (`L = { 1, 2 }`); and no rule reports an object initializer assigned inside an object initializer (`Inner = { X = 1 }`), an anonymous object creation, or the initializer of a `with` expression. The formatter lays out each of them over several lines nonetheless: it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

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

### FMT-BREAK-046 — A multi-line array initializer puts its braces on lines of their own

The array initializers are the initializer of an array creation (`new int[] { … }`, `new int[2] { … }`, `new int[,] { … }`), of an implicit array creation (`new[] { … }`), of a `stackalloc` array creation (`stackalloc int[] { … }`), and of an implicit `stackalloc` array creation (`stackalloc[] { … }`), the array initializer of a declaration (`int[] a = { … }`, the value of an equals-value clause), and a row of a multi-dimensional array (an array initializer whose parent is an array initializer). Each of them is judged on its own, also when it stands inside another one, and on the lines the other requirements of this phase leave inside it, not on the lines the author wrote; a line break a join of this phase removes inside it does not count (FMT-BREAK-063):

- **On one line** — once the other requirements of this phase have placed and removed their line breaks inside it, no line break stands in the text from the end of its opening brace to the start of its closing brace, in the trivia between its tokens or inside one of its tokens: the formatter MUST NOT break a line inside it. `{ 3, 4 }` inside a multi-line initializer is on one line, and so is `new[] { (int)⏎x }`, whose cast FMT-BREAK-041 joins onto `x`'s line; `{ 1,⏎2 }` is not, and neither is `{ "x", // c⏎"y" }`, whose `//` comment ends its line, nor `{ @"a⏎b" }`, whose verbatim string holds a line break, nor `new[] { new X { A = 1 } }`, whose object initializer FMT-BREAK-021 lays out over several lines.
- **Spanning several lines** — the formatter MUST put the opening brace on a line of its own: the brace starts its line, and the first element starts the line behind it. When the initializer is the value of a declaration's `=` (`int[,] b = { … }`), the opening brace instead stays on the line of the `=`, where FMT-BREAK-016 keeps or joins it, and still ends its line; with `new[]`, `new T[…]`, `stackalloc T[]`, or `stackalloc[]`, and for a row, the brace starts its own line, where FMT-INDENT-022 and FMT-INDENT-023 give it its column. The formatter MUST put the closing brace on a line of its own as well: the brace starts its line, and when the initializer is a row of a multi-dimensional array, the element behind the comma that follows the row starts the next line. Only a row moves the element behind it: in a jagged array, where the element is an array creation (`new[] { … }`, `new int[] { … }`) and not a row, the line break in front of the element behind a multi-line creation stays as written, so `{ new[] {⏎1⏎}, new[] { 2 } }` keeps `}, new[] { 2 }` on one line, while the row `{ {⏎1⏎}, { 2 } }` puts `{ 2 }` on the line below its `},`. A token behind the closing brace that is not an element of the enclosing initializer — the `,` or `}` of that initializer, the `;` of a declaration, a `)`, the `.` of a member access — stays on the brace's line.

Every other line break between the elements stays as written (FMT-BREAK-021), apart from a comma that starts a line (FMT-BREAK-038): the rule decides only the lines of the braces, so `{ 1,⏎2 }` keeps `1,` and `2` on lines of their own, and `{⏎1, 2⏎}` keeps `1, 2` on one line.

A comment keeps its line. A comment in front of an opening brace that starts its line — the comment leads the line, or it stands behind the token in front of the brace — stays where it is, and the brace moves onto the line below it: `/* c */ { 3,⏎4 }` as a row becomes `/* c */`, then `{` on the next line. A comment behind the opening brace stays on the brace's line, and the first element starts the line below it; a comment behind the last element stays on that element's line, and the closing brace starts the line below it.

Why: The maintainer decided that every array initializer is either on one line or laid out with its braces on lines of their own, judged for each initializer, so that a multi-line array reads like a block of rows: a brace that shares its line with an element or another brace (`{ {`, `}, {`, `} };`) hides where a row starts and ends. It is judged on the lines the other requirements leave, so the formatter decides the braces once: an initializer judged on the lines as written would get its braces moved again on the next pass when another requirement breaks or joins a line inside it (FMT-PIPE-004). The maintainer also decided that a comment in front of a row's brace leaves the brace on the line below it, so every brace of a multi-line initializer starts its line. A brace behind the `=` of a declaration stays there because it is the declaration's value: the `{` then starts the value on the line of the `=`, as the `[` of a collection expression does, and RH5111 reports a value that starts on a later line than the `=`. With `new` or `stackalloc` the brace goes below the creation, as a collection initializer's does (FMT-BREAK-021). The element lists themselves keep the author's layout, because array initializers are often long lists of literal data.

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

### FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line

A collection expression, a list pattern, a property pattern clause, a parenthesized pattern, the positional pattern clause of a recursive pattern (`(1, 2)` in `o is (1, 2)` and in `o is P(1, 2)`), and a complex element initializer (`{ 1, 2 }` inside a dictionary initializer) written on one line MUST stay on one line. When one of them spans several lines, every element MUST start its own line, the first element MUST start the line after the opening delimiter, and the closing delimiter MUST start its own line. The opening brace of a wrapped property pattern and the opening parenthesis of a wrapped parenthesized pattern MUST start their own line, except in a pattern a `case` label introduces, where this requirement leaves the brace or the parenthesis on the line it is written on. A `case` label introduces its own pattern, and every pattern reached from it through the operands of `and`, `or`, and `not` patterns, and only those: a pattern inside a parenthesized pattern, inside a subpattern of a property, list, or positional pattern, or in the label's `when` clause is not introduced by the label. For a node-level root, whether a `case` label introduces the root is the case-label pattern fact the entry point captures from the document (FMT-PIPE-024). A brace or a parenthesis this exception leaves in place is the pattern's first token like any other: behind a combinator or a `not` whose gap holds a line break, FMT-BREAK-017 and FMT-BREAK-041 join it onto that token's line. The opening parenthesis of a wrapped positional pattern clause stays on the line of the token in front of it — FMT-BREAK-041 joins it behind `is` and `not`, FMT-BREAK-043 behind the pattern's type —, as the opening bracket of a list pattern does. A comma that starts a line in one of them is FMT-BREAK-038's.

A `with(…)` element of a collection expression (`[with(comparer), "a"]`) is an element like any other: in a wrapped collection expression it starts its own line, the first line after the `[`.

Whether one of them spans several lines is judged on the line breaks inside it, whoever writes them and whether or not this phase later removes them:

- A line break the author wrote inside it counts, also when another requirement of this phase removes it (FMT-BREAK-063): the construct gets one element per line, and the join is made inside its element. This holds whichever requirement of this phase removes the line break, such as the join of a gap in front of a lambda's `=>` or behind `not`, `is`, a cast, `new`, or a modifier (FMT-BREAK-041), of an assignment operator (FMT-BREAK-016), of a wrap inside an argument (FMT-BREAK-015), of a split member access (FMT-BREAK-020), in front of an argument list (FMT-BREAK-039) or an element access (FMT-BREAK-040), in front of the closing parenthesis of an argument list (FMT-BREAK-059), of a prefix or postfix operator (FMT-BREAK-050, FMT-BREAK-053), of a relational pattern's value (FMT-BREAK-049), and of a declaration's type and the name it declares (FMT-BREAK-056): `[x⏎=> x]` becomes `[⏎x => x⏎]`, `[x⏎+= 1, y]` becomes `[⏎x += 1,⏎y⏎]`, `o is [not⏎null]` becomes `o is [⏎not null⏎]`, and `[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` become `[⏎Ov(out int z),⏎2⏎]` and `q is [⏎var y,⏎2⏎]`, while `[x => x]` written on one line stays on one line.
- A line break this phase writes inside an element counts as one the author wrote: an element that this phase lays out over several lines — an initializer (FMT-BREAK-021), the block of a lambda or an anonymous method (FMT-BREAK-002, FMT-BREAK-006), a conditional expression with a nested conditional in a branch (FMT-BREAK-018), also one in parentheses — makes the construct span several lines, so `[new D { X = 1 }]`, `[() => { return 1; }]`, `[a ? (b ? 1 : 2) : 3, 4]`, and the complex element initializer `{ "a", new D { X = 1 } }` get one element per line, also when they are written on one line.

Why: These constructs are expressions inside an expression; on one line they read as a value. Once wrapped, the same one-element-per-line rule as for initializers applies. The `case` exception keeps the pattern from being mistaken for the section body; the maintainer decided that the opening parenthesis of a parenthesized pattern follows the same exception as the brace, so `case` and the `(` of its pattern stay on one line as `case` and `{` do. It follows the label's pattern through its combinators and `not`, which stand on the label's lines, and stops at a parenthesized pattern and at a subpattern, whose own delimiters already set the pattern apart from the section body; one condition, stated here, decides it for this requirement and for the joins of FMT-BREAK-017 and FMT-BREAK-041 alike, so a pattern is never laid out by two readings. A positional pattern is a list of subpatterns like a list pattern, so once wrapped it gets the same layout; its opening parenthesis belongs to the type or the `is` in front of it, as the bracket of a list pattern belongs to its `is`. The `with(…)` element passes arguments to the collection's construction rather than adding an item, but it is written in the element list and separated by a comma like an item, so it is laid out like one. The maintainer decided that a line break inside one of these constructs counts whether the author wrote it or this phase writes it, and whichever requirement of this phase removes it: an author who wrapped the construct gets the one-element-per-line layout; an element laid out over several lines breaks the one-line shape, as it splits a list (FMT-BREAK-013); and the next pass, which finds the construct over several lines, gives the same layout (FMT-PIPE-004). RH5305 reports a collection expression that spans several lines and is not laid out this way, RH5306 such a list pattern when each of its inner patterns is on one line and no comment or directive stands in it, and RH5303 a complex element initializer that is not aligned. No rule reports a collection expression or a list pattern written on one line whose element this phase lays out over several lines, a list pattern with an inner pattern over several lines, a property pattern clause, a positional pattern clause, or a parenthesized pattern; the formatter lays each of them out nonetheless: it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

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

### FMT-BREAK-023 — Each generic constraint starts its own line

Every `where` clause of a type — a union declaration included —, extension block, method, local function, or delegate MUST start its own line, also on a member without a body and on a type declared with a semicolon.

Why: Constraints are part of the signature but not of its name or parameters; on their own lines they stay readable when there are several. RH5110 reports the same shape.

Example:

```csharp
class C<T> where T : class, new()
{
    void M<U, V>() where U : class where V : struct
    {
    }
}

interface I
{
    void M<T>() where T : class;
}
```

```csharp
class C<T>
    where T : class, new()
{
    void M<U, V>()
        where U : class
        where V : struct
    {
    }
}

interface I
{
    void M<T>()
        where T : class;
}
```

Example — the clauses of a union declaration:

```csharp
union U<T>(T, string)where T : class;

union V<T, S>(T, S) where T : class where S : struct
{
    public int X => 1;
}
```

```csharp
union U<T>(T, string)
    where T : class;

union V<T, S>(T, S)
    where T : class
    where S : struct
{
    public int X => 1;
}
```

Example — the clauses of an extension block, with its braces placed as FMT-BREAK-002 states:

```csharp
static class E
{
    extension<T>(T value)where T : class { public T Get => value; }

    extension<T, U>((T, U) pair) where T : class where U : struct
    {
        public T First => pair.Item1;
    }
}
```

```csharp
static class E
{
    extension<T>(T value)
        where T : class
    {
        public T Get => value;
    }

    extension<T, U>((T, U) pair)
        where T : class
        where U : struct
    {
        public T First => pair.Item1;
    }
}
```

### FMT-BREAK-024 — Simple auto-property accessor lists are on one line

The accessor list of a property or indexer whose accessors are all auto accessors without bodies, comments, or directives MUST be on one line, starting on the line the declaration ends on — the line of the token in front of the list's opening brace (`int P { get; set; }`) —, also when an initializer follows. An accessor list with an attribute on an accessor MUST stay on its line when the declaration is on one line and MUST otherwise be laid out over several lines; the spaces inside a list on one line are decided by FMT-SPACE-022.

An accessor without a body or an expression body counts as an auto accessor here wherever the member is declared: the `get;` and `set;` of an interface member and of an abstract member are laid out as those of an auto-property.

For the requirement's first sentence, which covers a list of auto accessors none of which carries an attribute, only the line the declaration ends on counts, never the lines in front of it, and the list joins that line whether it was written on it or over several lines:

- **A declaration the phase joins.** A line break inside the declaration that the phase joins — such as one in front of an indexer's opening bracket or in front of its closing bracket (FMT-BREAK-011), one between two parameters of an indexer (FMT-BREAK-058), or one between the declaration's type and its name (FMT-BREAK-056) — no longer shows in the output, and the list joins the line the joined declaration ends on.
- **A declaration that stays over several lines, for whatever reason.** Examples of such a reason are a line break the phase keeps behind a comment or a directive (FMT-BREAK-001), a wrap that another requirement lays out over several lines (an indexer's parameter list that a comment keeps from being joined, with one parameter per line, FMT-BREAK-012, FMT-BREAK-058), and a literal or a comment that itself spans several lines; the reasons are not limited to these. The list still joins the line the declaration ends on: `int this[int a, // a⏎         int b] { get; }`, not the list laid out over several lines below it.

This holds for that sentence only. For the requirement's second sentence, on an accessor list with an attribute on an accessor, whether a declaration that the phase joins onto one line counts as on one line is not decided by this requirement. Nor does this requirement decide a list with a comment, a directive, or disabled text in the gap between the token in front of its opening brace and the brace, whether that trivia keeps the brace off the token's line (`int R // r⏎{ get; set; }`) or not (`int Q /* q */ { get; set; }`).

Why: An auto-property is a single declaration; spreading `get;` and `set;` over four lines adds height without information. RH5408 reports the same shape. An interface or abstract member's accessors are written exactly like an auto-property's and read the same way. The list belongs to the end of the declaration, not to its whole height: a wrap in front of it, whether the phase removes it or keeps it, says nothing about the accessors, so it must not change how a list of auto accessors without attributes is laid out — the same declaration written without the wrap gets the one-line list, and so does the same list written over several lines. The maintainer decided that the list joins the line the declaration ends on also behind a declaration that stays over several lines, however the list was written.

Example:

```csharp
class C
{
    int P
    {
        get; set;
    } = 5;

    int Q { get;
        set; }
}
```

```csharp
class C
{
    int P { get; set; } = 5;

    int Q { get; set; }
}
```

Example — interface indexers whose declaration was wrapped in front of the opening bracket or the closing bracket of their parameter list: FMT-BREAK-011 joins the brackets, and the accessor list stays on, or joins, the declaration's line:

```csharp
interface I
{
    int this
        [int a] { get; }

    int this
        [string a]
    {
        get;
    }

    int this[long a
        ] { get; }
}
```

```csharp
interface I
{
    int this[int a] { get; }

    int this[string a] { get; }

    int this[long a] { get; }
}
```

Example — the same holds for an abstract indexer:

```csharp
abstract class C
{
    public abstract int this
        [int a] { get; set; }
}
```

```csharp
abstract class C
{
    public abstract int this[int a] { get; set; }
}
```

Example — a declaration that stays over several lines: a comment between the type and the name keeps its line break (FMT-BREAK-001, FMT-BREAK-056), and an indexer's parameter list that a comment keeps from being joined keeps one parameter per line (FMT-BREAK-012, FMT-BREAK-058); the list stays on, or joins, the line the declaration ends on:

```csharp
class C
{
    public int // c
        P { get; set; }

    public int // c
        Q
    {
        get;
        set;
    } = 5;
}

interface I
{
    int this[int a, // a
             int b] { get; }

    int this[long a, // a
             long b]
    {
        get;
        set;
    }
}
```

```csharp
class C
{
    public int // c
        P { get; set; }

    public int // c
        Q { get; set; } = 5;
}

interface I
{
    int this[int a, // a
             int b] { get; }

    int this[long a, // a
             long b] { get; set; }
}
```

### FMT-BREAK-025 — Other accessor lists put one accessor per line

Every other accessor list — of properties, indexers, and events with accessor bodies or expression bodies, or with a comment or directive inside — MUST have its braces on their own lines and each accessor starting its own line. A comment behind an accessor MUST stay on that accessor's line.

Why: Once an accessor has a body, the list is a block of members, and the Allman rule of FMT-BREAK-002 applies to it like to a type body.

Example:

```csharp
class C
{
    int R { get { return _r; } set { _r = value; } }

    event Action E { add { } remove { } }

    int Q
    {
        get; // c
        set;
    }
}
```

```csharp
class C
{
    int R
    {
        get => _r;
        set => _r = value;
    }

    event Action E
    {
        add
        {
        }
        remove
        {
        }
    }

    int Q
    {
        get; // c
        set;
    }
}
```

The accessor bodies of `R` become expression bodies by FMT-STRUCT-009.

### FMT-BREAK-026 — Expression-bodied properties, indexers, and accessors are on one line with their arrow

The `=>` of an expression-bodied property or indexer and the start of its expression MUST be on the line of the declaration, and the `=>` of an expression-bodied accessor and the start of its expression MUST be on the line of the accessor's keyword. An accessor is every `get`, `set`, `init`, `add`, or `remove` accessor, of a property, an indexer, or an event. Both gaps count: the one in front of the `=>` and the one behind it. The phase joins them with the separator of FMT-BREAK-031 and writes no other whitespace around the arrow, also where it joins nothing; the arrow is spaced by FMT-SPACE-017. An accessor with a block body has no arrow and is not laid out by this requirement; its braces start their own lines (FMT-BREAK-002).

The joins never meet a comment, a directive, or disabled text: the formatter refuses an input that holds one in front of or behind the `=>` of an expression body (FMT-UNSUP-012, FMT-UNSUP-013), the arrow of an accessor included.

Why: An expression-bodied property is a one-line declaration by intent (FMT-STRUCT-014 creates them from get-only properties); a wrapped arrow makes it look like a statement. RH5401 reports the same shape for properties, RH5419 for indexers. An expression-bodied accessor is a one-line accessor by the same intent — FMT-STRUCT-009 writes `get => _v;` on one line when it converts an accessor body —, so its arrow is laid out as a property's is, as the maintainer decided; no rule reports a wrapped accessor arrow, which the formatter may do (P11). The arrow of a property is spaced like every other arrow, so its spacing is not this phase's.

Example:

```csharp
class C
{
    int S
        => 5;

    int T =>
        5;

    int this[int i]
        => i;
}
```

```csharp
class C
{
    int S => 5;

    int T => 5;

    int this[int i] => i;
}
```

Example — the arrow of an accessor, and an expression written below it, join the accessor keyword's line, in a property, an indexer, and an event alike; an accessor with a block body keeps its braces on lines of their own:

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get
            => _v;
        set =>
            _v = value;
    }

    int this[int i]
    {
        get
            =>
            i;
        set
        {
            _v = i;
            _v += value;
        }
    }

    event Action E
    {
        add
            => _h += value;
        remove
            => _h -= value;
    }
}
```

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get => _v;
        set => _v = value;
    }

    int this[int i]
    {
        get => i;
        set
        {
            _v = i;
            _v += value;
        }
    }

    event Action E
    {
        add => _h += value;
        remove => _h -= value;
    }
}
```

### FMT-BREAK-027 — Attribute lists of declarations start their own line

Each attribute list of a type, member, accessor, or other declaration MUST start its own line, and the declaration MUST start its own line behind its last list. Attribute lists of parameters and type parameters MUST stay on the parameter's line; a line break this removes does not wrap a parameter list (FMT-BREAK-062). An attribute list of a parenthesized lambda itself, in front of its parameter list, whose target is `param:` or `typevar:` MUST likewise stay on the lambda's line: `Func<int, int> f = [param: A]⏎(int a) => a;` becomes `Func<int, int> f = [param: A] (int a) => a;`, and a line break this removes does not wrap a list around the lambda (FMT-BREAK-062). The attribute lists of an accessor whose accessor list stays on the declaration's line (FMT-BREAK-024) MUST stay on that line. How many attributes a list holds is decided before this phase (FMT-STRUCT-028, FMT-STRUCT-029), and for the lists of an accessor by FMT-BREAK-032. This requirement leaves the placement of a list with a comment or directive between its brackets unspecified, the placement of a `param:` or `typevar:` list on an owner other than a parameter, a type parameter, or a parenthesized lambda, and the placement of a lambda's own list of another target.

Why: A list on its own line keeps each attribute visible and diffable on declarations, while parameter attributes stay inline so that a parameter list keeps one parameter per line. The RH55xx attribute placement rules report the same shapes.

Example:

```csharp
class C
{
    [A, B] void M([C] int a, [D, E] int b) { }

    [return: F] [G] int N() { return 0; }
}
```

```csharp
class C
{
    [A]
    [B]
    void M([C] int a, [D, E] int b)
    {
    }

    [return: F]
    [G]
    int N()
    {
        return 0;
    }
}
```

### FMT-BREAK-028 — A `when` guard follows a one-line `case` pattern

The `when` clause of a `case` label MUST stay on the label's line when the pattern before it is on one line, and MUST start its own line when the pattern spans several lines.

Why: A short guard reads as part of its label; behind a multi-line pattern it would be lost at the end of the pattern's last line.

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

### FMT-BREAK-029 — Whitespace in front of a line break is left to the cleanup phase

The phase MUST NOT remove whitespace trivia that stands directly in front of a line break, in the trailing trivia of the token or comment that ends the line: neither where it writes a line break into the leading trivia of a token it moves onto a new line, nor where it also rewrites the trailing trivia of the token in front of that line break as it places the token behind it — a `}` behind `M();`, the brace of an object initializer behind its type —, nor in front of a line break it keeps. The cleanup phase removes that whitespace (FMT-CLEAN-001), so the final output holds none. This holds wherever the token in front of the line break stands, inside the node the phase lays out or outside it.

The condition is a line break that the gap holds after the phase. Where the phase joins two tokens onto one line, the gap holds no line break afterwards, and FMT-BREAK-031 decides its whitespace: the whitespace that stood in front of the removed line break goes with the join, as in an assignment whose `=` is followed by spaces and a line break in front of `Foo()`, which becomes `x =Foo()` in the phase's output and `x = Foo()` in the final output (FMT-SPACE-002). Whitespace that starts a line, in front of its first token or comment, is not decided by this requirement.

Why: Whitespace at the end of a line has one owner, the cleanup phase, which removes it in front of every line break (FMT-CLEAN-010). A second removal in this phase reaches only the tokens of the node it rewrites, so the phase's output would depend on where a node starts, and two components would own one decision. Whitespace that ends a line decides nothing in the phases between: the spacing phase leaves a gap with a line break as it is (FMT-SPACE-001), and the indentation phase places lines by their first token.

Example — in

```csharp
class C
{
    void M() {
        if (true) {
            M();
        }
    }
}
```

the phase moves both `{` onto lines of their own. Its output keeps the space behind `void M()` and the space behind `if (true)`; the final output holds neither:

```csharp
class C
{
    void M()
    {
        if (true)
        {
            M();
        }
    }
}
```

Example — the phase also rewrites the trailing trivia of the token in front of a line break it writes, and keeps its whitespace there too: in

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();   }

        var c = new C { X = 1 };
    }
}
```

the phase moves the `}` behind `M();` onto a line of its own and lays out the object initializer over several lines (FMT-BREAK-021). Its output keeps the three spaces behind `M();`, the space behind `new C`, the space behind `{`, and the space behind `X = 1`, each now in front of a line break; the final output holds none of them:

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();
        }

        var c = new C
                {
                    X = 1
                };
    }
}
```

### FMT-BREAK-030 — The phase keeps the blank lines of every gap it does not join

In every gap between two tokens that this phase leaves on separate lines, whether it inserts the line break or keeps one, it MUST leave the number of blank lines as it found it: it MUST NOT insert a blank line and MUST NOT remove one. Where it joins two tokens onto one line, the gap holds no line break afterwards, so its blank lines go with the join; whether it may join is decided by the requirements above and FMT-BREAK-001.

Why: Blank lines are decided by FMT-BLANK alone, in the blank-line phase, which runs after this phase (FMT-PIPE-001). A phase that also decided them would make one decision in two places (FMT-PIPE-025): the blank-line phase would have to undo a blank line this phase inserted, or restore one it removed. Keeping the count hands every blank line to FMT-BLANK as the author wrote it.

Example — run alone, this phase leaves the input below unchanged, with the blank line above the block statement and the blank line above the comment glued to the brace of the creation's initializer:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
        }

        {
        }

        var p = new P

                /* c */ {
                    X = 2
                };
    }
}
```

In the whole pipeline, FMT-BLANK keeps the first of these blank lines and removes the second after this phase runs.

### FMT-BREAK-031 — A join writes the minimal separator, and the phase writes no other space

Where the phase joins two tokens onto one line, it MUST leave the gap between them without whitespace, unless the two tokens written without whitespace would not read back as the same two tokens — they would read as one token, as another pair of tokens, or as the start of a comment; there it MUST write exactly one space. The phase MUST NOT write, remove, or change whitespace in any other gap between two tokens that are on the same line before and after the phase. The spaces of every gap on one line, a joined gap included, are decided by FMT-SPACE (FMT-SPACE-002).

This holds for every join of the phase: a list element's interior wrap (FMT-BREAK-015), a list, its delimiters, and its separators (FMT-BREAK-011 to FMT-BREAK-014), an assignment's operator and value (FMT-BREAK-016), the branch behind a `?` or `:` that moves to the next line (FMT-BREAK-018), a chain's member names (FMT-BREAK-019, FMT-BREAK-020), an argument list's opening parenthesis and the token in front of it (FMT-BREAK-039), an element access, a conditional element access, or a null-forgiving operator and the token in front of it (FMT-BREAK-040), a binary operator that moves to the start of the next line and the operand behind it, a pattern combinator and the pattern behind it, and the type behind the `is` of a type test (FMT-BREAK-017), the gaps FMT-BREAK-041 joins, the gaps next to a query clause's keywords (FMT-BREAK-048), a relational pattern's operator and its value (FMT-BREAK-049), a prefix operator and its operand (FMT-BREAK-050), a statement's `;` and the token in front of it (FMT-BREAK-051), the gaps next to the `.` or `::` of a name (FMT-BREAK-052), a postfix `++` or `--` and its operand (FMT-BREAK-053), an array rank specifier and the token in front of it (FMT-BREAK-054), a declaration's type and the name it declares (FMT-BREAK-056), the `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` keyword of a declaration head and the token behind it (FMT-BREAK-057), a constraint clause's `where` keyword and its type parameter, its type parameter and its colon, two tokens of one of its constraints, and the colon and the first constraint of a wrapped clause (FMT-BREAK-037), a base list's colon and its first base type (FMT-BREAK-042), a constructor initializer's colon and its `this` or `base` keyword (FMT-BREAK-055), an accessor list and its accessors (FMT-BREAK-024), the arrow and expression of a property, an indexer, or an accessor (FMT-BREAK-026), a `when` guard (FMT-BREAK-028), a declaration's semicolon (FMT-BREAK-009), and the token behind an attribute list (FMT-BREAK-027).

Why: A space chosen by the kind of the joined tokens is a spacing decision, which FMT-SPACE owns; when this phase made it, the same pair was spaced one way when joined and another way when written on one line, and the phase spaced constructs such as a property's arrow even where it joined nothing. Two tokens that would read as one are the exception, because the phase's text has to be its tree (FMT-PIPE-021) and the program must not change (FMT-PIPE-003): `protected` and `internal` joined without a space read as the identifier `protectedinternal`, `-` and `-b` as `--b`, and `/` and `*p` as the start of a comment. The structural transforms follow the same rule for the tokens they create (FMT-STRUCT-026).

Example — run alone, this phase turns

```csharp
class C
{
    public int P
        => 1;

    public int Q
    {
        get;
        protected
        internal set;
    }

    unsafe int M(bool b, int a, int* p)
    {
        N(name:
          a);

        var x = a -
                -a;
        var y = a /
                *p;

        return b ?
               1 :
               2;
    }
}
```

into a tree whose text holds `public int P=> 1;`, `public int Q{get;protected internal set;}`, `N(name:a);`, `var x = a` followed by `- -a;` on the next line, `var y = a` followed by `/ *p;`, and `return b` followed by `?1` and `:2` on lines of their own. The final output is spaced by FMT-SPACE:

```csharp
class C
{
    public int P => 1;

    public int Q { get; protected internal set; }

    unsafe int M(bool b, int a, int* p)
    {
        N(name: a);

        var x = a
                - -a;
        var y = a
                / *p;

        return b
                   ? 1
                   : 2;
    }
}
```

A gap the phase does not join keeps its whitespace: `public int R =>1;` and `public int S {get;set;}` written on one line leave the phase as they are.

One join is a recorded exception: where the phase merges the attribute lists of an accessor (FMT-BREAK-032), the shared merge that the attribute-list code fixes also use writes one space behind the merged list's `]` and behind a token it leaves touching a joined token. The spacing phase decides the same space for both pairs (FMT-SPACE-003, FMT-SPACE-008), so the final output does not depend on it. The exception is recorded as long as the phase merges the attribute lists of accessors. It covers only those two spaces: inside the merged list the merge writes no whitespace, and the gap behind each comma between two attributes, also behind a comma the first list held with a space in the input, is left without whitespace for the spacing phase (FMT-BREAK-032).

### FMT-BREAK-032 — The attribute lists of an accessor follow its accessor list's layout

In an accessor list that this phase lays out over several lines (FMT-BREAK-024, FMT-BREAK-025), an attribute list of an accessor that holds several attributes MUST be split into one list per attribute, as FMT-STRUCT-028 states for a declaration, with its conditions and with what it states a created list holds between its brackets. A list whose specifier is `param:` or `typevar:` is the exception there, as in FMT-STRUCT-028: it MUST NOT be split, and the accessor's `param:` lists and its `typevar:` lists MUST each be merged into the first of them, as FMT-STRUCT-029 states and with its conditions. In an accessor list that stays on the declaration's line (FMT-BREAK-024), the attribute lists of an accessor MUST NOT be split, and its lists of one target MUST be merged into the first of them, as FMT-STRUCT-029 states for a parameter and with its targets and conditions. In either layout, a merge of an accessor's lists keeps no line break of the stretch it rewrites, and the space it writes is FMT-BREAK-031's recorded exception. The merge MUST write every comma between two attributes of the merged list — a comma it creates between the attributes of two merged lists and a comma the first list already held — with no trivia in front of it or behind it, no whitespace and no elastic trivia (FMT-PIPE-034); the space behind each such comma is the horizontal-spacing phase's (FMT-SPACE-008), and the recorded exception does not cover it. A comma the first list already held lies in the stretch the merge rewrites, so it loses a space it had behind it in the input, and the spacing phase writes that space again; the final output is the same. The merge of the attribute-list code fixes is no part of this phase and keeps its output (SHARED-ATTR-018). Which of the two layouts an accessor list has is the layout this phase gives it, not the one it was written in: an accessor list written on one line that the phase lays out over several lines is split, and one written over several lines that the phase joins onto the declaration's line is merged. This holds for the accessors of properties, indexers, and events.

Why: The shape follows from where the lists stand. On lines of their own, each attribute gets a line, as on any other declaration; on the declaration's line, a second list only repeats the brackets, and the list-shape rules do not report it there (SHARED-ATTR-014). A `param:` or `typevar:` list keeps the parameter shape in either layout, as on every owner (FMT-STRUCT-029). Whether an accessor list stays on the declaration's line is decided by this phase, after it joins an initializer's value (FMT-BREAK-016) and lays out the accessor list, so the shape of its attribute lists is decided here, behind that layout; a structural transform would have to predict it.

Example:

```csharp
class C
{
    int P { [A] [B] get; [C, D] set; }

    int Q
    {
        [A, B] get;
        [C] [D] set;
    }

    int R { [A, B] get => 1; }

    int S { [A] [B] get; set; } =
        1;
}
```

```csharp
class C
{
    int P { [A, B] get; [C, D] set; }

    int Q
    {
        [A]
        [B]
        get;
        [C]
        [D]
        set;
    }

    int R
    {
        [A]
        [B]
        get => 1;
    }

    int S { [A, B] get; set; } = 1;
}
```

Example — in an accessor list over several lines, the `param:` lists of a setter are merged, not split:

```csharp
class C
{
    int _v;

    int T
    {
        get => _v;
        [param: A] [param: B] set => _v = value;
    }
}
```

```csharp
class C
{
    int _v;

    int T
    {
        get => _v;
        [param: A, B] set => _v = value;
    }
}
```

### FMT-BREAK-033 — Every switch section starts its own line

The first token of every switch section that follows another section of the same switch statement MUST start its own line, whatever statement ends the section before it. Whether the token starts its line is decided by SHARED-BLANK-008: a section behind a `//` comment or a directive starts its line and is kept; a section on the line of the previous section's last token, or behind the last line of a multi-line comment there, does not, and the phase MUST insert a line break in front of it, so a comment that trailed the previous section stays on that section's last line (FMT-BREAK-001). Comments in front of a token that moves move with it when they are the token's own leading trivia and stand on the token's line; a delimited comment stands on the line it starts on. On the line of the previous token, the C# parser ends the previous token's trailing trivia in front of the first documentation comment (`/** */`), so these are the comments from that first `/** */` comment up to the token, of any kind and however many: they MUST move with the token as written, in their order. An ordinary comment in front of that first `/** */` comment trails the previous token and MUST stay on its line (FMT-BREAK-001). The token starts its line when the first of the comments that move with it starts its line; where the phase inserts the line break, it MUST insert it in front of that comment, so the comments and the token start the new line together. FMT-BREAK-034 and FMT-BREAK-035 apply this rule to a label and a first statement. The first section of a switch statement starts its line behind the opening brace (FMT-BREAK-002). The phase inserts no blank line in front of a section (FMT-BREAK-030); the blank line behind a section that ends in `break` is FMT-BLANK-004's.

A section whose first token stands behind the closing `*/` of a delimited comment (`/* */` or `/** */`) that spans several lines, on that comment's last line, does not start its line (SHARED-COMMENT-012). Where the comment starts decides whether it moves:

- when the comment starts on the line of the token in front of it, behind that token — the last token of the previous section, or, for the first section, the switch statement's opening brace — the phase MUST insert the line break in front of the section, directly below the comment's last line, whatever statement ends the previous section;
- when the comment starts on a line of its own, the phase MUST leave the section behind the `*/`.

A `/** */` comment behind the previous token is among the comments that move with the token, as stated above, so it starts a line of its own and the section stays behind its `*/`. FMT-BREAK-034 applies the same placement to a label. The blank line that FMT-BLANK-004 asks for in front of a section behind a `break` statement goes below the comment's last line where the line breaks, and above the comment where the section stays behind it (FMT-BLANK-018).

This requirement, FMT-BREAK-034, and FMT-BREAK-035 decide the lines inside the node that a node-level entry point formats; the gap in front of the target itself is kept as FMT-PIPE-010 states.

Why: A switch is read by its labels: each section is one path, and its first label at the label column (FMT-INDENT-003) is where a reader finds it. A section that shares a line with the section before it hides its label in the middle of that line. Until now only a section behind a `break` statement got a line of its own, as a side effect of its blank line; behind `return`, `throw`, `goto`, or `continue` the sections stayed on one line. A `/** */` comment in front of a token is part of that token's leading trivia, and the formatter already keeps it in front of that token when it moves documentation off code (FMT-DOC-001); separating the two would leave the comment on a line above, away from what it documents. The comments behind it on the same line stand between the documentation and its token, so they move along and the comments keep their order; an ordinary comment in front of the documentation comment trails the previous token, as any trailing comment does. A section or a label behind a multi-line comment's closing line stays where the author put it, as a statement does (FMT-BREAK-006): the formatter leaves code behind a comment on its line in many places, and the maintainer accepted this placement for sections and labels as for statements (change doc *Line breaks are decided before switch braces and blank lines*, maintainer answer 3). It moves only where the comment starts behind the previous token: there the comment's first line belongs to that token's line, and a section or a label behind it would continue the line of the previous section, label, or brace.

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

### FMT-BREAK-034 — Each label of a switch section starts its own line

Every label of a switch section that follows another label of the same section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the label before it stays on that label's line (FMT-BREAK-001). The comments in front of the label move with it as FMT-BREAK-033 states: from the first `/** */` comment on the previous label's line up to the label, the line break goes in front of them, and an ordinary comment in front of them stays on the previous label's line. This holds for `case` labels, pattern labels with or without a `when` guard, and `default` labels alike. A label behind the closing `*/` of a delimited comment that spans several lines is placed as FMT-BREAK-033 places a section there: the line break goes in front of it when the comment starts on the previous label's line, behind that label, and the label stays behind the `*/` when the comment starts on a line of its own.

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

The first statement of a switch section MUST start its own line (SHARED-BLANK-008); when it does not, the phase MUST insert a line break in front of it, so a comment that trailed the section's last label stays on the label's line (FMT-BREAK-001). The comments in front of the statement move with it as FMT-BREAK-033 states: from the first `/** */` comment on the label's line up to the statement, the line break goes in front of them and the first of them starts the statement's line, and an ordinary comment in front of them stays on the label's line. This holds for every kind of statement, a `break` statement included; a block that forms the section's body has its braces placed by FMT-BREAK-008. An empty statement (`;`) that is the first statement of a section MUST be left as written, as FMT-BREAK-006 leaves it between statements, and a first statement behind the closing `*/` of a delimited comment that spans several lines is placed as FMT-BREAK-006 states.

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

### FMT-BREAK-037 — The constraints of a clause are on one line or one constraint per line

This requirement applies to every `where` clause, whichever declaration owns it — a type, a method, a local function, a delegate, or an extension block.

In this requirement, a line break is one that SHARED-BLANK-008 counts: an end-of-line trivia, or the line break that ends a single-line comment, a `///` comment, or a directive. A line break inside the text of a multi-line comment (`/* … */`) is not one: two tokens that only such a comment puts on different lines of the text are not separated by a line break, for the joins, for whether the clause is wrapped, and for whether the type parameter, a constraint, or the colon starts a line. A comma behind such a comment on a later line of the text is refused (FMT-UNSUP-009).

The phase MUST first join the line breaks inside a clause that structure nothing: the line breaks between the clause's `where` keyword and its type parameter MUST be removed, and the blank lines with them, so that the type parameter stands on the `where` keyword's line, a line break between the clause's type parameter and its colon MUST be joined, so that the colon stands on the type parameter's line, and a line break between two tokens of one constraint MUST be joined — in front of the `<` of a type argument list, in `new()`, `class?`, or `allows ref struct`. The gaps of a type argument list, from its `<` to its `>`, are not this requirement's: FMT-BREAK-014 and FMT-BREAK-015 join them; nor are the gaps next to the `.` or `::` of a qualified or alias-qualified name, which FMT-BREAK-052 joins wherever the name stands. A line break that those requirements, and the requirements of a type argument's own construct, keep — for example one inside a tuple type argument wrapped over two lines (`IEquatable<(int,⏎ string)>`) — stays, and the constraint then spans two lines.

The clause MUST then be judged as these joins and the other joins of this phase inside it, such as those of FMT-BREAK-014 and FMT-BREAK-052, leave it (FMT-BREAK-063). It is wrapped when a line break separates its colon from its first constraint, when a line break separates its colon from its type parameter because a comment, a directive, or disabled text keeps the join from happening, or when a line break separates two tokens of its constraints, from the first token of the first constraint to the last token of the last one — in front of or behind a comma between two constraints, or inside one constraint where the joins leave it. A line break between the `where` keyword and the type parameter that a comment, a directive, or disabled text keeps does not wrap the clause: the type parameter then starts a continuation line (FMT-INDENT-034), and the clause behind it is judged by the conditions above, as if it stood on the `where` keyword's line. A wrapped clause MUST become one constraint per line: its first constraint MUST move onto the line of the colon, every later constraint MUST start a line — a line break MUST separate it from the token in front of it — that no other constraint of the clause shares, and every comma between two constraints MUST stand at the end of the line of the constraint in front of it. Where a multi-line comment stands behind a comma, the later constraint behind the comment's closing line does not start a line, and the line break goes behind the comment, which stays behind the comma (FMT-BREAK-001). In a clause that is not wrapped, this requirement changes nothing beyond the joins of the first step, also where multi-line comments put its colon or its constraints on different lines of the text.

A join MUST NOT cross a comment, a directive, or disabled text (FMT-BREAK-001). Where one stands in a gap, the line break stays: a type parameter kept off the `where` keyword's line starts its own line, a colon kept off the type parameter's line starts its own line and wraps the clause, a first constraint kept off the colon's line starts its own line, and a line break inside a constraint that one keeps wraps the clause. A comment, a directive, or disabled text between a constraint and a comma on a later line is a shape the formatter refuses (FMT-UNSUP-009), so no comma is kept off the previous line. The phase keeps the blank lines of every gap it does not join (FMT-BREAK-030).

Why: A partly wrapped clause hides constraints at the end of a line, as a partly wrapped list hides elements (FMT-BREAK-012). With the first constraint on the colon's line and the commas at the end of the line, as in a parameter list (FMT-BREAK-011), the later constraints have a constraint to align under (FMT-INDENT-032). A wrap between the `where` keyword and the type parameter, between the type parameter and the colon, or inside one constraint, splits one part of the clause over two lines without structuring anything — behind the keyword it leaves `where` alone at the end of a line, as a line break behind a base list's colon leaves the colon (FMT-BREAK-042) — as FMT-BREAK-015 reasons for wraps inside a list element, and the clause is judged after those joins as a list is. A constraint that a comment or a directive keeps over several lines breaks the clause's one-line shape as a multi-line element breaks a list's (FMT-BREAK-013). A colon that one keeps on its own line already takes the clause off the line of its `where` keyword, so its constraints follow the one-per-line layout of every other wrapped clause instead of a shape of their own. A type parameter that one keeps below `where` takes the colon and the constraints along to its own line, so no constraint is hidden at the end of a line and the clause keeps the shape it has on the keyword's line. Whether a clause is wrapped, and whether a part of it starts a line, is decided on the same line-start facts as every other list (SHARED-BLANK-008): a line break inside a multi-line comment is part of the comment's text and does not wrap a parameter list either (FMT-BREAK-012; `void N(int a, /* x⏎ y */ int b, int c)` stays on one line), and in a wrapped list a parameter behind such a comment's closing line gets a line of its own behind the comment, as a constraint does here. RH5110 reports only the position of the `where` keyword, so this layout is a formatter-only decision.

Example — a clause wrapped between constraints, behind its colon, or in front of a comma becomes one constraint per line; a clause on one line stays:

```csharp
using System;

class C
{
    void M<T>()
        where T : class, IComparable<T>,
            IEquatable<T>, new()
    {
    }

    void N<T>()
        where T :
            IDisposable
    {
    }

    void O<T>()
        where T :
            class,
            new()
    {
    }

    void P<T>()
        where T : class
            , new()
    {
    }

    void Q<T>()
        where T : class, new()
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T : class,
                  IComparable<T>,
                  IEquatable<T>,
                  new()
    {
    }

    void N<T>()
        where T : IDisposable
    {
    }

    void O<T>()
        where T : class,
                  new()
    {
    }

    void P<T>()
        where T : class,
                  new()
    {
    }

    void Q<T>()
        where T : class, new()
    {
    }
}
```

Example — the colon joins the type parameter's line, and a wrap inside a constraint that nothing holds is joined before the clause is judged — the one inside `System.IDisposable` by FMT-BREAK-052 —, so these clauses end on one line:

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T
            : class, new()
    {
    }

    void N<T>()
        where T : class, IDictionary<int,
            string>, new()
    {
    }

    void O<T>()
        where T : class, System.
            IDisposable, new()
    {
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class, new()
    {
    }

    void N<T>()
        where T : class, IDictionary<int, string>, new()
    {
    }

    void O<T>()
        where T : class, System.IDisposable, new()
    {
    }
}
```

Example — a constraint that a comment keeps over two lines wraps its clause; the constraint's inner line follows the constraint:

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class, IDictionary<int, // c
            string>, new()
    {
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class,
                  IDictionary<int, // c
                              string>,
                  new()
    {
    }
}
```

Example — a colon that a comment keeps on its own line wraps its clause, also when its constraints are written on one line; a clause whose colon is joined is judged as usual:

```csharp
class C
{
    void M<T>()
        where T // c
            : class, new()
    {
    }

    void N<T>()
        where T
            : class, new()
    {
    }
}
```

```csharp
class C
{
    void M<T>()
        where T // c
            : class,
              new()
    {
    }

    void N<T>()
        where T : class, new()
    {
    }
}
```

Example — comments and directives block a join but not a split: a comment behind the type parameter keeps the colon on the next line, a comment or a directive behind the colon keeps the first constraint on the next line, and a comment behind a comma stays behind it:

```csharp
using System;

class C
{
    void M<T>()
        where T // c
            : class,
            new()
    {
    }

    void N<T>()
        where T : // c
            class,
            new()
    {
    }

    void O<T>()
        where T :
#if !X
            class,
#endif
            new()
    {
    }

    void R<T>()
        where T : class, /* c */ new(),
            IDisposable
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T // c
            : class,
              new()
    {
    }

    void N<T>()
        where T : // c
                  class,
                  new()
    {
    }

    void O<T>()
        where T :
#if !X
                  class,
#endif
                  new()
    {
    }

    void R<T>()
        where T : class, /* c */
                  new(),
                  IDisposable
    {
    }
}
```

Example — a line break inside a multi-line comment wraps nothing: the comment's closing line does not put the colon (`M`), the first constraint (`N`), or a later constraint (`P`) on a line of its own, so these clauses stay as written. In `S`, the line break in front of `IDisposable` wraps the clause; `new()` behind the comment's closing line does not start a line, so a line break goes behind the comment, which stays behind its comma:

```csharp
using System;

class C
{
    void M<T>()
        where T /* a
            b */ : class, new()
    {
    }

    void N<T>()
        where T : /* a
            b */ class, new()
    {
    }

    void P<T>()
        where T : class, /* a
            b */ new(), IDisposable
    {
    }

    void S<T>()
        where T : class, /* a
            b */ new(),
            IDisposable
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T /* a
            b */ : class, new()
    {
    }

    void N<T>()
        where T : /* a
            b */ class, new()
    {
    }

    void P<T>()
        where T : class, /* a
            b */ new(), IDisposable
    {
    }

    void S<T>()
        where T : class, /* a
            b */
                  new(),
                  IDisposable
    {
    }
}
```

Example — a type parameter wrapped below `where` joins the keyword's line, also across a blank line and in the clause of a type or a delegate; a clause wrapped between its constraints is then laid out as every other wrapped clause:

```csharp
class C
{
    void M<T>()
        where
            T : class, new()
    {
    }

    void N<T>()
        where

        T : class,
            new()
    {
    }
}

class D<T> where
    T : class
{
    int _a;
}

delegate void E<T>()
    where
    T : struct;
```

```csharp
class C
{
    void M<T>()
        where T : class, new()
    {
    }

    void N<T>()
        where T : class,
                  new()
    {
    }
}

class D<T>
    where T : class
{
    int _a;
}

delegate void E<T>()
    where T : struct;
```

Example — a comment behind `where` keeps the type parameter on its own line, at the continuation indent, and does not wrap the clause; a line break inside a multi-line comment is no line break, so the type parameter behind the comment's closing line stays there:

```csharp
class C
{
    void M<T>()
        where // c
            T : class, new()
    {
    }

    void N<T>()
        where /* a
            b */ T : class, new()
    {
    }
}
```

is left unchanged.

### FMT-BREAK-038 — A comma that starts a line in an initializer, a collection expression, a pattern, a switch expression, or a base list ends the element's line

This requirement covers the commas of an object, collection, anonymous-object, or `with` initializer and of a collection initializer assigned to a member (FMT-BREAK-021), of an array initializer (`new int[] { … }`, `new[] { … }`, `int[] a = { … }`, `stackalloc int[] { … }`), of a collection expression, a list pattern, a property pattern clause, a positional pattern clause, and a complex element initializer (FMT-BREAK-022), of the arms of a switch expression (FMT-BREAK-060), and of the base list of a type — the commas between two elements and a trailing comma behind the last element; an arm of a switch expression is an element here. A comma **starts a line** when it stands on a later line of the text than the line on which the token in front of it ends: every line break in the text between the two counts, as FMT-UNSUP-009 counts them. `X = 3⏎, Y = 4` starts a line; `X = 3, Y = 4` and `X = 3,⏎Y = 4` do not. No comment, directive, or disabled text stands in that gap: the formatter refuses an input that holds one there (FMT-UNSUP-009), so no line break inside the text of a comment is ever counted, and the count is the one SHARED-BLANK-008 gives as well.

A comma that starts a line MUST move to the end of the line of the token in front of it, and the line break that stood in front of it then stands behind it: the element behind the comma starts its own line, also in an array initializer, whose other line breaks stay as written (FMT-BREAK-021). A comma alone on its line leaves no line behind. A comment behind such a comma, on the comma's line, MUST move with the comma and stay behind it, as in an argument list (FMT-BREAK-012): a block comment followed by an element puts the line break behind the comment, and a `//` comment keeps ending the line. As in an argument list, this covers every comment the parser lets trail the comma — each `//` and `/* */` comment, and every comment in the documentation mode `None` (`X = 3⏎, /** c */ Y = 4` becomes `X = 3, /** c */⏎Y = 4`) — and not a documentation comment in the documentation modes `Parse` and `Diagnose`, which the documentation-comment phase places first (FMT-PIPE-001, FMT-DOC-001), as for the same code written comma-last: there `X = 3⏎, /** c */ Y = 4` becomes `X = 3,⏎⏎/** c */ Y = 4`, the comment in front of the element on a line of its own. A comma that does not start a line is not changed by this requirement.

Why: A comma at the end of a line shows that the list continues, as it does in a parameter, argument, or attribute argument list (FMT-BREAK-011, FMT-BREAK-012), and an element behind it then starts its line like every other element of the construct. A comma left alone between two element lines belongs to neither. In an array initializer the move keeps the number of lines and only changes which side of the comma the line break stands on, so the array keeps its author's line count (FMT-BREAK-021). A comment behind a comma goes where the comma goes, as in every other list. A documentation comment behind a comma is the exception in the modes that parse documentation: the documentation-comment phase runs first and moves it onto a line of its own, and keeping it behind the comma would only last until the next run, which moves it again (FMT-PIPE-004); so the comma-first form gives what the comma-last form gives. A comma that a comment or a directive kept off the element's line could not move without crossing it (FMT-BREAK-001); the formatter refuses that shape (FMT-UNSUP-009) rather than giving such a comma a line and a column of its own. Comma-first code is a style people write and no rule reports it in most of these constructs, so it gets a decided layout; only a comma that a comment or a directive holds is refused.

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

### FMT-BREAK-039 — An argument list starts on the line of the code in front of it

When a line break separates the opening parenthesis of an argument list from the token in front of it, the parenthesis MUST be joined onto that token's line. This holds for the argument list of an invocation, whatever expression is invoked (`Foo⏎(4)`, `(f ?? g)⏎(1)`, `Make(1)⏎(2)`), of an object creation (`new List<int>⏎(4)`) and an implicit object creation (`new⏎(4)`), of a constructor initializer (`: base⏎(1)`, `: this⏎()`), of a primary-constructor base type (`class E() : B⏎(1)`), and of the `with(…)` element of a collection expression (`[with⏎(4)]`), wherever the argument list stands: in a chain, inside a list element, inside a lambda's block, and everywhere else. This requirement is the one owner of that gap; FMT-BREAK-020 and FMT-BREAK-015 leave it to it. Blank lines in the gap go with the join (FMT-BREAK-030).

Where a construct around the argument list is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states for every join of this phase: a construct FMT-BREAK-022 decides still counts it, so one that spans several lines only because of it gets one element per line, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, wherever the argument list stands inside an element of the list (`Baz($"{Bar⏎(1)}", 2)` becomes `Baz($"{Bar(1)}", 2)`), while a collection expression nested in an element is judged as written.

This requirement specifies the outcome only for the argument lists it names. It does not decide the gap in front of the `[` of a bracketed argument list, nor in front of the `(` of an attribute argument list.

Why: An argument list belongs to the expression or keyword in front of it; on a line of its own it reads as a parenthesized expression that starts a new line, and no column the indentation phase can give it shows that it belongs to the code above. The phase already joined such an argument list in a chain (FMT-BREAK-020) and inside a list element (FMT-BREAK-015); this requirement makes the join everywhere and states it once. A surrounding construct counts the removed line break as it counts the phase's other joins inside it: the constructs of FMT-BREAK-022 keep the one-element-per-line layout their author's line breaks give them (FMT-BREAK-022), and lists and conditional expressions are judged as the line they become, as after a join of FMT-BREAK-015 inside a list and the joins of FMT-BREAK-015 and FMT-BREAK-020 inside a conditional expression. A list is judged so wherever the argument list stands in an element, also inside an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer of the element, so the line break the join removes never counts for the list itself; it reaches the list only through a construct of the first bullet nested in the element, such as a collection expression, which is judged as written. No analyzer rule reports such an argument list ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)); RH5105 reports the opening parenthesis of a parameter list only. The join never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-014), so FMT-BREAK-001 never has to refuse this join.

Example:

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int x)
    {
    }
}

class D : B
{
    public D()
        : base
        (1)
    {
    }
}

class E() : B
    (1);

class C
{
    void M(Func<int, int> f, Func<int, int> g)
    {
        Foo
        (4);

        var l = new List<int>
        (4);
        List<int> k = new

        (4);
        var r = (f ?? g)
        (1);
    }

    void Foo(int x)
    {
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int x)
    {
    }
}

class D : B
{
    public D()
        : base(1)
    {
    }
}

class E() : B(1);

class C
{
    void M(Func<int, int> f, Func<int, int> g)
    {
        Foo(4);

        var l = new List<int>(4);
        List<int> k = new(4);
        var r = (f ?? g)(1);
    }

    void Foo(int x)
    {
    }
}
```

Example — the argument list of a `with(…)` element and of an element joins its name; the collection expressions and the complex element initializer were written over several lines and keep one element per line:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<int> h = [with
        (4), 1, 2];
        int[] a = [Bar
        (4)];
        var e = new Dictionary<int, int> { { Bar
            (1), 2 } };
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<int> h = [
                             with(4),
                             1,
                             2
                         ];
        int[] a = [
                      Bar(4)
                  ];
        var e = new Dictionary<int, int>
                {
                    {
                        Bar(1),
                        2
                    }
                };
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — an argument list and a conditional expression that spanned several lines only because of the join are judged as the line they become:

```csharp
class C
{
    int M(bool a)
    {
        Baz(Bar
            (1), 2);

        var x = a ? Bar
        (1) : 2;

        return x;
    }

    void Baz(int x, int y)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
class C
{
    int M(bool a)
    {
        Baz(Bar(1), 2);

        var x = a ? Bar(1) : 2;

        return x;
    }

    void Baz(int x, int y)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — an argument list inside an interpolation hole, a query clause after the first, or an array initializer of a list element joins its name, in a chain or not, and the list is judged as the line it becomes:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(object x, List<int> list)
    {
        Baz($"{x.ToString
        ()}", 2);
        Baz($"{Bar
        (1)}", 2);
        Baz(from v in list select Bar
        (v), 2);
        Baz(new[] { x.GetHashCode
        () }, 2);
    }

    void Baz(object a, int b)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(object x, List<int> list)
    {
        Baz($"{x.ToString()}", 2);
        Baz($"{Bar(1)}", 2);
        Baz(from v in list select Bar(v), 2);
        Baz(new[] { x.GetHashCode() }, 2);
    }

    void Baz(object a, int b)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — a comment, a directive, or disabled text in the gap refuses the input as a whole (FMT-UNSUP-014):

```csharp
class C
{
    void M()
    {
        Foo // four
        (4);
        Foo /* four */
        (4);
        Foo
#if X
        (4);
#else
        (5);
#endif
    }

    void Foo(int x)
    {
    }
}
```

is returned unchanged and reported as unsupported.

### FMT-BREAK-040 — An element access or a null-forgiving operator starts on the line of the code in front of it

When a line break separates an element access, a conditional element access, or a null-forgiving operator — the attached parts of SHARED-CHAIN-001 other than an argument list — from the token in front of it, the part MUST be joined onto that token's line. The part's first token is the one joined: the `[` of an element access's bracketed argument list (`arr⏎[0]`, `this⏎[0]`, `d["k"]⏎[0]`, `(arr)⏎[0]`), the `?` of a conditional element access (`n⏎?[0]`), and the `!` of a null-forgiving operator (`Get()⏎!`, `s⏎! + ""`). A line break between the `?` and the `[` of a conditional element access MUST be removed as well (`n?⏎[0]` becomes `n?[0]`). This holds wherever the part stands: in a chain with links, in an expression without any link, inside a list element, inside an interpolation hole, inside a lambda, as an assignment's target, and everywhere else. This requirement is the one owner of these gaps; FMT-BREAK-020 and FMT-BREAK-015 leave them to it. Blank lines in the gap go with the join (FMT-BREAK-030).

A null-forgiving operator is an attached part only when no `.` or `?.` follows it (SHARED-CHAIN-001). In `s⏎!;` and `s⏎! + ""` the `!` is one and joins `s`; in `s⏎!.Length` the `!` is the first token of the link operator `!.`, whose gap is laid out as the gap in front of a link (FMT-BREAK-019), not by this requirement. The `[` this requirement joins is the opening bracket of the bracketed argument list of an `ElementAccessExpressionSyntax`, or of the `ElementBindingExpressionSyntax` that a conditional element access holds behind its `?`. Every other `[` is not the first token of an attached part, and this requirement does not decide the gap in front of it. For example: the bracketed argument list of an implicit element access (`ImplicitElementAccessSyntax`, the `["a"]` of `["a"] = 1` in an object or dictionary initializer), which has no element in front of it, only the initializer's `{` or a `,`; the `[` of an implicit array creation (`new[] { 1 }`) and of an implicit `stackalloc` array creation (`stackalloc [] { 1 }`), which belongs to the `new` or `stackalloc` expression itself and whose gap FMT-BREAK-041 joins; an array rank specifier (`new int[3]`, `stackalloc int[3]`, `int[]`), whose gap FMT-BREAK-054 joins; a collection expression; a list pattern; an attribute list; an indexer's parameter list; and a function pointer's calling-convention list.

Where a construct around the part is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become.

Why: An element access and a null-forgiving operator belong to the expression in front of them, as an argument list does (FMT-BREAK-039): `[0]` on a line of its own reads as a collection expression or an attribute list, and `!` as a negation of what follows, and no column the indentation phase can give the line shows that it belongs to the code above. The phase already joined these parts in a chain with at least one link, and a conditional element access everywhere; this requirement makes the join everywhere and states it once. The removed line break counts for a surrounding construct as every join's does (FMT-BREAK-063), so an attached part split from its element lays out alike whichever part it is. RH5115 reports such an element access or conditional element access, and RH5116 such a null-forgiving operator. Neither the join in front of the part's first token nor the removal of a line break between a conditional element access's `?` and `[` ever meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in either gap (FMT-UNSUP-014), so FMT-BREAK-001 never has to refuse it there.

Example:

```csharp
#nullable enable

class C
{
    void M(int[] arr, int[]? n, string? s)
    {
        var a = arr
        [0];
        var b = n
        ?[0];
        var c = Get()
        !;
        var d = s

        ! + "";
        arr
        [0] = 1;
    }

    object? Get()
    {
        return null;
    }
}
```

```csharp
#nullable enable

class C
{
    void M(int[] arr, int[]? n, string? s)
    {
        var a = arr[0];
        var b = n?[0];
        var c = Get()!;
        var d = s! + "";
        arr[0] = 1;
    }

    object? Get()
    {
        return null;
    }
}
```

Example — a list and a conditional expression that spanned several lines only because of the join are judged as the line they become; a collection expression written over several lines keeps one element per line:

```csharp
#nullable enable

class C
{
    int M(bool a, int[] arr, int[]? n, string? s)
    {
        Baz(s
            !, 2);
        Baz(n
            ?[0], 2);
        Baz($"{arr
        [0]}", 2);

        var x = a ? arr
        [0] : 2;
        int[] e = [arr
        [0], 2];

        return x;
    }

    void Baz(object? x, int y)
    {
    }
}
```

```csharp
#nullable enable

class C
{
    int M(bool a, int[] arr, int[]? n, string? s)
    {
        Baz(s!, 2);
        Baz(n?[0], 2);
        Baz($"{arr[0]}", 2);

        var x = a ? arr[0] : 2;
        int[] e = [
                      arr[0],
                      2
                  ];

        return x;
    }

    void Baz(object? x, int y)
    {
    }
}
```

Example — a `[` that is not the first token of an attached part is not joined by this requirement: the implicit element accesses of a dictionary initializer stay on their own lines, and the `[` of `new[]`, `new int[3]`, and `stackalloc []` belongs to the `new` or `stackalloc` expression or to an array rank specifier, whose gaps FMT-BREAK-041 and FMT-BREAK-054 decide. The input below is kept as written:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(int[] arr)
    {
        var d = new Dictionary<string, int>
                {
                    ["a"] = 1,
                    ["b"] = arr[0]
                };
        var e = new[] { 1, 2 };
        var f = new int[3];
        Span<int> g = stackalloc [] { 1, 2 };
        Span<int> h = stackalloc int[3];
    }
}
```

### FMT-BREAK-041 — A continuation behind a keyword, `is`, `not`, a modifier, a cast, an arm, a base list, a filter, a loop header, a lambda, or `with` joins its line

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the token in front of it:

- between the `return` of a return statement with an expression or of a `yield return` statement, the `throw` of a throw statement with an expression or of a throw expression, or the `await` of an await expression and the first token of the expression behind it;
- between the `await` of an `await foreach` statement, of an `await using` statement, or of an `await using` declaration and the `foreach` or `using` behind it;
- between the `new` of an object creation, an array creation, or an implicitly typed array creation and the token behind it: the first token of the created type, or the `[` of `new[]`;
- between the `stackalloc` of a `stackalloc` array creation or of an implicitly typed `stackalloc` array creation and the token behind it: the first token of the element type, or the `[` of `stackalloc []`;
- between the `is` of an `is` pattern expression and the first token of its pattern, and between the `is` of a type test (FMT-BREAK-017) and the first token of its type;
- between the `not` of a negated pattern and the first token of its pattern;
- between the last token of a switch-expression arm's pattern and the `when` of its `when` clause, and between the last token of the arm's pattern, or of its `when` clause, and the arm's `=>`;
- between the token in front of a base list's `:` and the `:`;
- between each modifier of a declaration and the token behind it — the next modifier, or the first token of what the modifiers precede, such as the type, the `class`, `struct`, `interface`, `record`, `enum`, `delegate`, or `event` keyword, a constructor's name, or the `implicit` or `explicit` of a conversion operator —, in a member, type, or delegate declaration, a local declaration, a local function, an accessor, a lambda, and an anonymous method;
- between the token in front of the `when` of a catch filter clause and the `when`;
- between each `;` of a `for` statement's header and the token behind it;
- between the token in front of the `in` of a `foreach` statement — the last token of the loop variable, or of the deconstruction that declares the loop variables — and the `in`, and between the `in` and the first token of the statement's expression;
- between the `)` of a cast expression and the first token of its operand;
- between the last token of a lambda's parameter list — the parameter of a simple lambda, or the `)` of a parenthesized lambda's parameter list — and the lambda's `=>`, whatever the lambda's body;
- between the `=>` of a lambda with an expression body and the first token of that expression;
- between the last token of the expression a `with` expression copies and the `with`.

The gaps are those FMT-UNSUP-017 names, with the same conditions on both sides, except those that other requirements join and FMT-UNSUP-017 still refuses: the gap between a pattern combinator (`and`, `or`) and its right pattern, which FMT-BREAK-017 joins; the gaps in front of and behind the `=` of an anonymous-object member and of a `let` clause, which FMT-BREAK-016 joins; and the gaps behind the modifiers of a parameter or of a function-pointer parameter (`delegate*<ref⏎int, void>`), which stand inside a list element whose wraps FMT-BREAK-015 joins; and the gaps FMT-BREAK-048, FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-051, FMT-BREAK-052, FMT-BREAK-053, and FMT-BREAK-054 join. Conversely, the gap behind the `is` of a type test is joined by this requirement and refused by FMT-UNSUP-011. A gap next to the same tokens but outside this list — such as the gap behind a switch arm's `=>`, behind a base list's `:` (FMT-BREAK-042 joins it), in front of the first modifier, behind the `(` of a `for` header, in front of a cast's `)`, behind the `=>` of a lambda with a block body, behind `with`, or between `return` or `throw` and the `;` of a statement without an expression (`return⏎;`, `throw⏎;`, which FMT-BREAK-051 joins) — is not joined by this requirement and keeps its line breaks unless another requirement joins it. A line that starts behind such a gap is a continuation line (FMT-INDENT-034). A comment, a directive, or disabled text behind a switch arm's `=>` is refused (FMT-UNSUP-021); a line break alone there is kept. The `new` of an anonymous object creation is not in the list: the opening brace behind it starts its own line (FMT-BREAK-021). The `(` behind the `new` of an implicit object creation (`new()`) is joined by FMT-BREAK-039.

The pattern behind `is` or `not` is not joined where FMT-BREAK-022 starts its first token on a line of its own, and only there; FMT-BREAK-022 alone decides it, by its own conditions, behind `not` as behind `is`. That token is the opening parenthesis of a parenthesized pattern and the opening brace of a property pattern without a type, each when it spans several lines, unless a `case` label introduces that pattern (FMT-BREAK-022); it keeps its own line below the `is` or the `not`. A `case` label introduces a pattern behind its `not` (FMT-BREAK-022), so there the brace or the parenthesis is a first token like any other and joins the `not`: `case not⏎{` becomes `case not {` and `case not⏎(` becomes `case not (`, while `o is not⏎{` and `o is not⏎(` keep the brace and the parenthesis below the `not`.

The join writes the minimal separator (FMT-BREAK-031); the `in` of a `foreach` statement joined onto the `)` of a deconstruction then gets its space from FMT-SPACE-029, as it does when written on one line. It never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-011, FMT-UNSUP-017), the gap in front of a lambda's `=>` included, so FMT-BREAK-001 never has to refuse this join. The join applies wherever the gap stands, also inside a list element, and in a node-level root as in a whole document. This requirement is the one owner of each gap of the list: inside a list element, FMT-BREAK-015 leaves it to it, as FMT-BREAK-015 states.

The join removes only the line breaks of the gap. The construct the gap stands in — the statement, expression, pattern, or declaration whose two tokens the gap separates — is then laid out by the requirements that lay that construct out when it is written on one line, which this requirement does not override: the initializer behind a joined `with` starts its own line (FMT-BREAK-021), the block of an anonymous method behind a joined modifier has its braces and statements on lines of their own (FMT-BREAK-002, FMT-BREAK-006), and an empty type behind a joined modifier becomes a semicolon declaration (FMT-STRUCT-017). A construct around that one that is laid out by whether it spans several lines counts the removed line break as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, so a collection expression or a pattern written over several lines only at the gap keeps one element per line (`[x⏎=> x]` becomes `[⏎x => x⏎]`); a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become (`N(x⏎=> x, 1)` becomes `N(x => x, 1)`).

Why: The token behind each of these gaps belongs to the token in front of it: a `return` and its value, an `await` and the loop or `using` it makes asynchronous, a `new` or a `stackalloc` and what it creates, a pattern or a type and its `is`, a `not` and its pattern, an arm and its guard and arrow, a type and its base list, a modifier and the declaration it modifies, a catch clause and its filter, the three parts of a `for` header, a `foreach` loop's variable, its `in`, and the collection it iterates, a cast and its operand, a lambda's parameter list and its arrow, a lambda and its body, an expression and the `with` that copies it. A line break there carries no meaning, and the line it leaves reads as a new statement or needs a column of its own; joining it makes the construct read as one, as the maintainer decided for every gap of the list. The arrow of a lambda belongs to its parameter list whatever the body is, so the gap in front of it is joined for a lambda with a block body too, whose block then gets the layout it has when written as `x => {`; a lambda inside an argument list was already joined there by FMT-BREAK-015, and a switch arm's arrow by this requirement. A comment, a directive, or disabled text in front of a lambda's `=>` is refused (FMT-UNSUP-017), as the maintainer decided, as in every other gap of the list: the join then needs no refusal of its own, and no `=>` is left alone on a continuation line behind a comment. A blank line there separates nothing, so it goes with the join, as for every join of this phase (FMT-BREAK-030). The gap in front of a `foreach` statement's `in` and the gaps behind `stackalloc` joined the list on the maintainer's answer, so that a loop header reads as one line on both sides of its `in`, as it already did behind it, and `stackalloc`, the `new` of an array on the stack, lays out as `new` does; a line break between the loop variable's type and its name is not in the list: FMT-BREAK-056 joins it. The opening delimiter of a multi-line property or parenthesized pattern starts its own line so that its content reads as a block below the `is` (FMT-INDENT-026); joining it onto the `is` would undo that layout. In a pattern a `case` label introduces, FMT-BREAK-022 leaves the brace of a property pattern where it is written, and then nothing stands in the gap behind `not`, so it joins like every other gap of the list, as the maintainer's scheme decides; reading FMT-BREAK-022's condition rather than a copy of it gives one layout for one tree.

Example:

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class B;

public
class D
: B
{
    private static
    readonly int _f = 1;

    public
    event Action E;

    public
    D()
    {
    }

    async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
    {
        var p = o is
        not
        null;
        var r = o switch
                {
                    int i
        when i > 0
        => 2,
                    _ => 0,
                };

        try
        {
        }
        catch (Exception e)
        when (e != null)
        {
        }

        for (var i = 0;
        i < 3;
        i++)
        {
        }

        foreach (var y in
        a)
        {
        }

        await
        foreach (var z in s)
        {
        }

        Func<int> u = () =>
        a.Length;
        var n = new
        List<int>();
        int[] m = new
        [] { 1 };
        var c = (long)
        x;
        var q = await
        t;

        if (x > 0)
        {
            throw
            new Exception();
        }

        return
        x;
    }

    IEnumerable<int> Y(int x)
    {
        yield return
        x;
    }
}

record R
{
    void M(R r)
    {
        var w = r
        with
        {
        };
    }
}
```

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class B;

public class D : B
{
    private static readonly int _f = 1;

    public event Action E;

    public D()
    {
    }

    async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
    {
        var p = o is not null;
        var r = o switch
                {
                    int i when i > 0 => 2,
                    _ => 0,
                };

        try
        {
        }
        catch (Exception e) when (e != null)
        {
        }

        for (var i = 0; i < 3; i++)
        {
        }

        foreach (var y in a)
        {
        }

        await foreach (var z in s)
        {
        }

        Func<int> u = () => a.Length;
        var n = new List<int>();
        int[] m = new[] { 1 };
        var c = (long)x;
        var q = await t;

        if (x > 0)
        {
            throw new Exception();
        }

        return x;
    }

    IEnumerable<int> Y(int x)
    {
        yield return x;
    }
}

record R
{
    void M(R r)
    {
        var w = r with
                  {
                  };
    }
}
```

Example — the `in` of a `foreach` statement joins the line of the loop variable, also behind a deconstruction, where it gets one space in front of it (FMT-SPACE-029), and across a blank line, and `stackalloc` joins what it allocates; the line break between the loop variable's type and its name is not one of the gaps; FMT-BREAK-056 joins it:

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x
            in xs)
        {
        }

        foreach (var (a, b)

            in ps)
        {
        }

        foreach (var
            y in xs)
        {
        }

        Span<int> s = stackalloc
            int[3];
        Span<int> t = stackalloc
            [] { 1 };
    }
}
```

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x in xs)
        {
        }

        foreach (var (a, b) in ps)
        {
        }

        foreach (var y in xs)
        {
        }

        Span<int> s = stackalloc int[3];
        Span<int> t = stackalloc [] { 1 };
    }
}
```

Example — after the join, the requirements that lay out the construct on one line decide its shape: the initializer behind `with` starts its own line, the block of the anonymous method spans several lines, and the empty type becomes a semicolon declaration:

```csharp
using System;

record R;

static class C
{
    public
    class N
    {
    }

    static void M(R r)
    {
        Func<int> g = static
            delegate { return 1; };
        var w = r
            with { };
    }
}
```

```csharp
using System;

record R;

static class C
{
    public class N;

    static void M(R r)
    {
        Func<int> g = static delegate
                             {
                                 return 1;
                             };
        var w = r with
                  {
                  };
    }
}
```

Example — a blank line in the gap goes with the join:

```csharp
class C
{
    int M(int x)
    {
        return

            x;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        return x;
    }
}
```

Example — the opening parenthesis of a parenthesized pattern that spans several lines keeps its own line below the `is`, and its content is indented as FMT-INDENT-026 states:

```csharp
class C
{
    bool M(object o)
    {
        return o is (
            int or long
        );
    }
}
```

```csharp
class C
{
    bool M(object o)
    {
        return o is
                 (
                     int or long
                 );
    }
}
```

Example — behind the `not` of a pattern a `case` label introduces, directly or behind a combinator, the brace of a multi-line property pattern without a type joins the `not`, because FMT-BREAK-022 leaves it on the line it is written on there; behind `is not`, FMT-BREAK-022 starts it on a line of its own, so it stays below the `not`:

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
            case not
            {
            A: 1
            }:
                break;

            case 1 or not
            {
            A: 2
            }:
                break;
        }

        return o is not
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
            case not {
                     A: 1
                 }:
                break;

            case 1
                 or not {
                     A: 2
                 }:
                break;
        }

        return o is not
                 {
                     A: 3
                 };
    }
}
```

The same input with each brace written behind its `not` (`case not {`, `or not {`, `o is not {`) gives the same output.

Example — inside an argument list, the gap behind a lambda's modifier and the gap behind a lambda's `=>` are joined by this requirement, as anywhere else:

```csharp
using System;

class C
{
    void M()
    {
        N(static
          (int x) => x);
        N(x =>
          x + 1);
    }

    void N(Func<int, int> f)
    {
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        N(static (int x) => x);
        N(x => x + 1);
    }

    void N(Func<int, int> f)
    {
    }
}
```

Example — the `=>` of a lambda joins the line of its parameter list, whatever the lambda's body, and an expression body behind it joins too; the block of a lambda with a block body then gets the layout of FMT-INDENT-028; a comment above the statement is outside the gap, and the `=>` below it joins as well:

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = ()
            =>
            1;
        Func<int, int> g = x
            => x + 1;
        Func<int, int> h = (int x)
            => {
                return x;
            };
        // c
        Func<int, int> k = x
            => x + 1;
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = () => 1;
        Func<int, int> g = x => x + 1;
        Func<int, int> h = (int x) =>
                           {
                               return x;
                           };

        // c
        Func<int, int> k = x => x + 1;
    }
}
```

### FMT-BREAK-048 — A query clause's keywords join the tokens next to them

The formatter MUST remove the line breaks, and the blank lines with them, from every gap between two neighbouring tokens of a query expression where one of the two tokens is a keyword of the innermost query clause that holds both, so that the token behind the gap stands on the line of the token in front of it. The clauses and their keywords are:

- a `from` clause: `from` and `in`;
- a `join` clause, its `into` part included: `join`, `in`, `on`, `equals`, and `into`;
- a `let` clause: `let`;
- a `where` clause: `where`;
- an `orderby` clause, its orderings included: `orderby`, and the `ascending` or `descending` of each ordering;
- a `select` clause: `select`;
- a `group` clause: `group` and `by`;
- a query continuation: its `into`.

The conditions, each with both sides:

- **Next to a keyword.** The gaps behind and in front of each keyword join, inside the clause: `from⏎int y`, `y⏎in arr`, `in⏎arr`, `join⏎b`, `x⏎equals b`, `equals⏎b`, `b⏎into g` and `into⏎g` of a `join` clause, `let⏎n`, `where⏎y > 0`, `orderby⏎y`, `y⏎descending`, `descending⏎, -y`, `select⏎n`, `group⏎y`, `y⏎by y`, and the `into⏎z` of a query continuation. A gap between two tokens of which neither is a keyword of the clause is not this requirement's, such as a wrap inside a clause's expression (`where y > 0⏎&& y < 9`, FMT-BREAK-017), the gap in front of or behind an ordering's comma where no `ascending` or `descending` stands next to it (`orderby y,⏎-y`), and the gap between a range variable's type and its name (`from int⏎y`), which FMT-BREAK-056 joins. The `=` of a `let` clause is no keyword: the gaps around it are FMT-BREAK-016's.
- **Inside one clause.** A gap between two clauses — between the last token of a clause and the keyword that starts the next one, or the `into` that starts a query continuation (`select x⏎into z`) — lies inside no clause and keeps its line breaks; a clause that starts a line is aligned by FMT-INDENT-035, and a gap between two clauses written on one line gets one space from FMT-SPACE-030 (`where (x > 0)select x` becomes `where (x > 0) select x`). A query continuation holds the clauses behind its name, but they are clauses of their own: the innermost clause that holds the continuation's name and the first token behind it is the continuation, whose only keyword is its `into`, so that gap keeps its line breaks too.
- **The clause's own keyword.** A keyword counts by the clause it belongs to in the syntax tree, not by its token kind: the `in` of a `foreach` statement, of a parameter modifier, or of a type parameter's variance is no keyword of a query clause, and in a query nested inside a clause's expression the nested query's clauses are the innermost ones. In `where (from y in ys⏎select y).Any()`, the gap in front of the nested `select` lies between two clauses of the nested query and keeps its line break, while `from⏎y` of the nested query joins as any `from`.

The join writes the minimal separator (FMT-BREAK-031) and applies wherever the query stands, also inside a list element; a keyword and a punctuation neighbour it joins then get one space between them from FMT-SPACE-030, as they do when written on one line (`select⏎(x, x)` becomes `select (x, x)`, `on F(x)⏎equals F(y)` becomes `on F(x) equals F(y)`). It never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: A query is read clause by clause, and a clause that starts a line aligns under the query's first token (FMT-INDENT-035). A line break next to one of a clause's keywords leaves a line that reads as part of no clause, at a column that relates it to none: the keywords and the tokens next to them are the frame of the clause. Joining every gap next to a keyword is one rule for the construct, as the maintainer chose, rather than joining the two gaps the first report named. A wrap inside a clause's expression is laid out by the requirements of that expression, and the line break between two clauses is where the author lays out the query.

Example — every gap next to a keyword inside one clause is joined; the line break in front of the query continuation's `into` lies between two clauses and stays, while the one behind it joins:

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
            join b in brr on x
                equals b
                into g
            let
                n = g.Count()
            select n;
        var r = from
                int y
            in arr
            where
                y > 0
            orderby y
                descending
                , -y
            group y
                by y
            into
                z
            select z;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b into g
                let n = g.Count()
                select n;
        var r = from int y in arr
                where y > 0
                orderby y descending, -y
                group y by y
                into z
                select z;
    }
}
```

Example — the other side: a wrap inside a clause's expression, and a query continuation's `into` that starts its own line, are not next to a keyword inside one clause; the input below is kept as written:

```csharp
using System.Linq;

class C
{
    void M(int[] arr)
    {
        var q = from x in arr
                where x > 0
                      && x < 9
                select x
                into z
                select z;
    }
}
```

### FMT-BREAK-049 — A relational pattern's value joins its operator

The formatter MUST remove the line breaks, and the blank lines with them, between the operator of a relational pattern — `<`, `<=`, `>`, or `>=` — and the first token of its value, wherever the pattern stands: behind `is`, behind `not`, `and`, or `or`, in a switch-expression arm, a `case` label, a property, positional, or list pattern, and everywhere else.

The gap in front of the operator is not this requirement's: behind `is` and `not` FMT-BREAK-041 joins it, and behind `and` and `or` FMT-BREAK-017 does. The operator of a relational expression (`x >⏎1`) is a binary operator, which FMT-BREAK-017 lays out, not the operator of a pattern.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The operator and its value are one pattern, as a `not` and its pattern are (FMT-BREAK-041); a value below its operator reads as an expression of its own, and the gap in front of the operator was already joined behind `is` and behind a combinator. The maintainer chose the join wherever the pattern stands.

Example:

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1 or >=

            9;

        return i switch
        {
            <
                0 => -1,
            _ => 0,
        };
    }
}
```

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is > 1;
        var m = o is <= 1 or >= 9;

        return i switch
               {
                   < 0 => -1,
                   _ => 0,
               };
    }
}
```

### FMT-BREAK-050 — A prefix operator's operand joins the operator

The formatter MUST remove the line breaks, and the blank lines with them, between the operator of a prefix unary expression — `+`, `-`, `!`, `~`, `++`, `--`, `^`, `&`, or `*` — and the first token of its operand, wherever the expression stands: a statement, a value, an argument, an index, a pattern's constant, and everywhere else. Where the operator and the operand's first token written without whitespace would read as one token, the join writes one space (FMT-BREAK-031): `-⏎-a` becomes `- -a`.

These are all the operators of a prefix unary expression. A keyword that takes an operand — `await`, `new`, `stackalloc`, `throw` — and a cast are FMT-BREAK-041's, a `not` pattern is FMT-BREAK-041's, and the range operator `..` is not a prefix unary operator and not this requirement's.

The join never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: A prefix operator and its operand are one expression; on a line of its own, the operator reads as the end of the line above, and the operand below it as a new expression. Inside a list element the join was already made (FMT-BREAK-015); the maintainer chose it wherever the expression stands.

Example — the blank lines around the expression statement `++a;` are FMT-BLANK's, as for the statement written on one line:

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;
        var v = -
            -a;
        ++
            a;
        var w = r[^
            1];
    }
}
```

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -a;
        var t = !b;
        var u = ~a;
        var v = - -a;

        ++a;

        var w = r[^1];
    }
}
```

The address-of `&` and the indirection `*` of an unsafe context join their operand alike: `int* q = &⏎a;` becomes `int* q = &a;`.

### FMT-BREAK-051 — A statement's `;` joins the line of the code in front of it

The formatter MUST remove the line breaks, and the blank lines with them, between the `;` that ends a statement and the token in front of it, so that the `;` stands at the end of the statement's last line. This holds for every statement whose syntax ends in a `;` of its own: an expression statement, a local declaration, a `using` declaration included, a `return`, `throw`, `break`, `continue`, `goto`, `yield return`, or `yield break` statement, a `do` statement, and a local function with an expression body.

The conditions, each with both sides:

- **A statement's own `;`.** An empty statement is not joined: its `;` is the whole statement, no token of the statement stands in front of it, and it keeps its line — also as the embedded statement of `while (x)⏎;`, `if (b)⏎;`, `for (;;)⏎;`, `foreach (…)⏎;`, `lock (o)⏎;`, or a label (`L:⏎;`), while the `;` that ends a `do` statement (`do { } while (x)⏎;`) is that statement's own and joins. The two `;` of a `for` header separate its parts and end no statement; FMT-BREAK-041 joins the gaps behind them. The `;` of a member declaration ends no statement: FMT-BREAK-009 decides the declarations it names.
- **Whatever stands in front of it.** The token in front of the `;` may close a construct written over several lines — the `}` of a lambda's block or of an initializer (`() =>⏎{⏎}⏎;`, `new C⏎{⏎}⏎;`) — and the `;` joins that token's line alike.
- **Wherever the statement stands.** A statement inside a block, a switch section, a lambda, a local function, or at the top level of a file joins alike.
- **A comment against a directive.** A comment in the gap is refused (FMT-UNSUP-004, FMT-UNSUP-017), so the join never meets one. A preprocessor directive or disabled text in the gap is supported — a conditional group or a `#pragma` pair that ends a statement has to close in front of the `;` both builds share —, and the join is refused across it (FMT-BREAK-001): the `;` keeps its line below the directive, where FMT-INDENT-034 places it.

The join writes the minimal separator (FMT-BREAK-031).

Why: A `;` alone on a line reads as an empty statement wherever it stands, which is why the formatter already keeps a declaration's `;` on its line (FMT-BREAK-009); the cause is the same for every statement, so the maintainer chose the join for all of them rather than for `return⏎;` and `throw⏎;` alone. A conditional tail of a statement, such as a call of a fluent chain that only one build makes, is written with its group closing in front of the `;`, because the `;` must stand outside the group for both builds to compile; it is the one way to write that tail without repeating the statement, so the maintainer kept it supported, with the `;` below the group as before, and refused only a comment in front of the `;`.

Example:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw
                ;
        }

        while (x > 0)
        {
            x = 1
                ;
            break
                ;
        }

        do
        {
        }
        while (x > 0)

            ;
        M(1)
            ;
        yield break
            ;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw;
        }

        while (x > 0)
        {
            x = 1;

            break;
        }

        do
        {
        }
        while (x > 0);
        M(1);

        yield break;
    }
}
```

Example — the other side: the `;` of an empty statement is the whole statement and keeps its line, while the `;` of `return` joins:

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return
                ;
        }

        ;
    }
}
```

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return;
        }

        ;
    }
}
```

Example — the other side: a conditional group that closes in front of a statement's `;` keeps the `;` on its line below the `#endif`, where FMT-INDENT-034 places it; the chain in front of the group is laid out as any chain:

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder()
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b.Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder().Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

### FMT-BREAK-052 — A name split at its `.` or `::` is joined

The formatter MUST remove the line breaks, and the blank lines with them, on both sides of the `.` of a qualified name, of the `::` of an alias-qualified name, and of the `.` that ends an explicit interface specifier: between the last token of the part in front of the separator and the separator, and between the separator and the token behind it — the first token of the next part, or, behind an explicit interface specifier, the member's name or its `this` or `operator` keyword. This holds wherever the name stands: in a using directive of every kind, a namespace name, a base list, a constraint, an attribute's name, the type of a member, a local, a parameter, or a pattern, a cast, `typeof`, `default`, `sizeof`, an object or array creation, a type argument, the explicit interface specifier of a method, a property, an event, an indexer, or an operator, and everywhere else. This requirement is the one owner of these gaps: FMT-BREAK-015 and FMT-BREAK-037 leave them to it.

The `.` of a member access or a member binding is not a name's separator but a link of a chain, which FMT-BREAK-019 and FMT-BREAK-020 lay out (`System⏎.Console.WriteLine()`, `nameof(System.⏎String)`). A name inside a documentation comment is part of the comment. The gaps of a type argument list are not this requirement's (FMT-BREAK-014, FMT-BREAK-015).

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it. The join removes only the line breaks of the gap; the construct around the name is then laid out by the requirements that lay it out when it is written on one line, such as a property's accessor list (FMT-BREAK-024).

Why: A name is one reference written as a sequence of identifiers, and a line break inside it has no reading: the part below the separator reads as a new line of code in whatever column it gets. The formatter already joined a name split at its dot inside a constraint, an attribute's name, and a list element; the maintainer chose the join in every position and on both sides of the separator.

Example — the using directives are ordered by their joined names (FMT-USING):

```csharp
using static System.
    Math;
using System
    .Text;
using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
        IDisposable
    {
        System.
            String P { get; set; }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;
            var d = default(global
                ::System.Int32);
            var e = o is System.
                String s;
        }
    }
}
```

```csharp
using System.Text;

using static System.Math;

using X = global::System.IO;

namespace A.B
{
    class C : System.IDisposable
    {
        System.String P { get; set; }

        void System.IDisposable.Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.String);
            var n = new System.Text.StringBuilder();
            var c = (System.Int32)o;
            var d = default(global::System.Int32);
            var e = o is System.String s;
        }
    }
}
```

### FMT-BREAK-053 — A postfix `++` or `--` joins its operand's line

The formatter MUST remove the line breaks, and the blank lines with them, between the last token of the operand of a postfix `++` or `--` and the operator, wherever the expression stands. The null-forgiving `!`, the only other postfix operator, is FMT-BREAK-040's.

The removed line break counts for a construct around the expression as FMT-BREAK-063 states: a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, and a construct FMT-BREAK-022 decides still counts it.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The operator belongs to its operand, as a null-forgiving `!` does (FMT-BREAK-040), and a `++` at the start of a line reads as the prefix operator of what follows. The line break split an argument list one argument per line for a single expression; the maintainer chose the join, with the list laid out as the one-line list it becomes, as for `!`.

Example — the collection expression was written over several lines and keeps one element per line (FMT-BREAK-022):

```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --, 2);
        int[] e = [i
            ++, 2];
    }

    void Baz(int a, int b)
    {
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        i++;
        Baz(i--, 2);

        int[] e = [
                      i++,
                      2
                  ];
    }

    void Baz(int a, int b)
    {
    }
}
```

### FMT-BREAK-054 — An array rank specifier joins the token in front of it

The formatter MUST remove the line breaks, and the blank lines with them, in front of the `[` of every array rank specifier, so that it stands on the line of the token in front of it — the last token of the element type, or the `]` of the rank specifier in front of it — wherever the array type stands: an array creation, a `stackalloc` array creation, the type of a field, a local, a parameter, or a member, a cast, `typeof`, `default`, a pattern, a type argument, and everywhere else.

No other `[` is this requirement's: the `[` of `new[]` and of `stackalloc []` belongs to the creation and FMT-BREAK-041 joins it, the `[` of an element access is FMT-BREAK-040's, and an attribute list, a collection expression, and a list pattern are not array types. Neither are the gaps inside a rank specifier (`[,⏎]`), or the other parts of a type such as the `?` of a nullable type and the `*` of a pointer type.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The brackets are part of the array type wherever it is written; `[3]` or `[]` on a line of its own reads as an attribute list, a collection expression, or an element access. The maintainer chose the join wherever the array type stands, not only in a creation behind `new`.

Example:

```csharp
class C
{
    int
        [] _a;

    void M(object o)
    {
        var f = new int
            [3];
        var g = new int[3]
            [];
        var t = typeof(int
            []);
        var c = (int
            [])o;
    }
}
```

```csharp
class C
{
    int[] _a;

    void M(object o)
    {
        var f = new int[3];
        var g = new int[3][];
        var t = typeof(int[]);
        var c = (int[])o;
    }
}
```

### FMT-BREAK-056 — A declaration's type and the name it declares are joined

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a declaration's type and the token behind it that starts what the declaration declares, so that this token stands on the line of the type. These are the declarations, each with the token behind its type:

- a variable declaration — of a field, an event field, a local declaration (a `const` local, a `ref` local, and a `using` declaration included), the initializer of a `for` statement, a `using` statement, and a `fixed` statement: the name of its first declarator;
- a property, an indexer, and an event declared with an accessor list: its name, its `this`, or the first token of its explicit interface specifier;
- a method, a local function, a delegate, and an operator: behind the return type, the name, the `operator` keyword, or the first token of the explicit interface specifier;
- a `foreach` statement that declares one loop variable: the variable's name;
- a `catch` declaration that has a name: the name;
- a declaration expression, wherever it stands — in an argument (`out int x`), in a deconstruction (`var (a, b) = t`, `(int c, int d) = t`), and as the loop variables of a `foreach` statement (`foreach (var (p, q) in ps)`): the first token of its designation;
- a declaration pattern (`o is int i`) and a `var` pattern (`o is var v`): the first token of its designation, behind the type or the `var`;
- a range variable that has a type, of a `from` or a `join` clause (`from int y in xs`): its name.

The conditions, each with both sides:

- **The first declarator.** The gap in front of a variable declaration's first declarator is joined. The gap in front of a later declarator stands behind a `,`; it is not this requirement's, and `int⏎x1 = 1,⏎x2 = 2;` becomes `int x1 = 1,⏎x2 = 2;`, the later declarator on its line.
- **A type in front of the name.** The token in front of the gap is the last token of the declaration's type, or the `var` of a `var` pattern. A designation behind a pattern that is no type — behind a recursive pattern (`o is { }⏎r`) or a list pattern (`o is [1]⏎f`) — is not this requirement's. A parameter's type and its name, and a tuple element's type and its name in a tuple type, are wraps inside a list element that FMT-BREAK-015 joins; a type declaration's keyword and its name (`class⏎C`) are not this requirement's either.
- **Only this gap.** The gaps in front of the type are other requirements': an attribute list (FMT-BREAK-027), a modifier (FMT-BREAK-041), and the keyword of a delegate, an event, or an operator head (FMT-BREAK-057). The gaps inside the type are decided as anywhere else, such as the gap in front of an array rank specifier (FMT-BREAK-054) or next to the `.` of a qualified name (FMT-BREAK-052), and so are the gaps behind the name, such as the one in front of a parameter list (FMT-BREAK-011).

A comment, a directive, or disabled text in the gap keeps its line breaks (FMT-BREAK-001), also on its own line, and the line behind it is a continuation line (FMT-INDENT-034); this requirement refuses no input. Inside a variable declaration, a comment in the gap refuses the input (FMT-UNSUP-004), and so does a directive or disabled text in a field declaration with several declarators (FMT-UNSUP-010); a directive or disabled text in any other variable declaration keeps the line breaks as well.

The join writes the minimal separator (FMT-BREAK-031): no whitespace behind a type that ends in `?`, `]`, `>`, `*`, or `)`, and one space behind a type that ends in an identifier or a keyword. The space between the type and the name is then FMT-SPACE-021's, the space between the `var` of a `var` pattern and an identifier written with `@` FMT-SPACE-031's, and the space between `var` and a parenthesized designation FMT-SPACE-024's, as when the declaration is written on one line. The join removes only the line breaks of the gap: the declaration is then laid out by the requirements that lay it out when it is written on one line, which this requirement does not override, so the accessor list of a simple auto-property joins the property's line (FMT-BREAK-024), and every field that the field split creates from one declaration (FMT-STRUCT-021) is joined as a field written alone. This requirement is the one owner of these gaps wherever they stand: inside a list element, FMT-BREAK-015 leaves them to it. The removed line break counts for a construct around the declaration as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, so `[Ov(out int⏎z), 2]` gets one element per line, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, so `N(Ov(out int⏎z), 2)` becomes `N(Ov(out int z), 2)`.

Why: A declaration's type and its name are the head of one declaration. The formatter already joined the gaps around them — every modifier gap in front of the type (FMT-BREAK-041), the type and the name of a parameter and of a tuple element (FMT-BREAK-015) — so the gap behind the type was the one place where a head stayed split, and the line it left behind read as a statement of its own. The maintainer decided to join it on every declaration kind, a long type included: the formatter has no line-length rule, and a long parameter type is joined as well. A comment in the gap is kept rather than refused, as the maintainer decided: the guard every join of the phase shares (FMT-BREAK-001) already keeps its line, and refusing the shape would let no special case go. A later declarator is a declaration of its own, separated from the one in front by a `,`; this requirement joins the head, not the list of declarators.

Example:

```csharp
using System;
using System.Linq;

class C
{
    private int
        _f;

    public event Action
        E;

    public int
        Get()
    {
        return 1;
    }

    int
        this[int i] => i;

    void M(int[] xs, object o, (int, int) t)
    {
        int
            x = 1;
        var

            y = 2;
        foreach (var
            z in xs)
        {
        }
        try
        {
        }
        catch (Exception
            e)
        {
        }
        if (o is int
            i)
        {
        }
        var
            (a, b) = t;
        var q = from int
                    w in xs
                select w;
        int
            Local() => 1;
    }
}
```

```csharp
using System;
using System.Linq;

class C
{
    private int _f;

    public event Action E;

    public int Get()
    {
        return 1;
    }

    int this[int i] => i;

    void M(int[] xs, object o, (int, int) t)
    {
        int x = 1;
        var y = 2;

        foreach (var z in xs)
        {
        }

        try
        {
        }
        catch (Exception e)
        {
        }

        if (o is int i)
        {
        }

        var (a, b) = t;

        var q = from int w in xs
                select w;
        int Local()
        {
            return 1;
        }
    }
}
```

Example — only the first declarator joins the type, and a designation behind a pattern that is no type is not this requirement's; a type that ends in `?` gets its space from FMT-SPACE-021:

```csharp
class C
{
    void M(object o)
    {
        int
            x1 = 1,
            x2 = 2;
        int?
            n = null;
        if (o is { }
            r)
        {
        }
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        int x1 = 1,
            x2 = 2;
        int? n = null;

        if (o is { }
            r)
        {
        }
    }
}
```

Example — a comment in the gap keeps the line break, and the name stays on a continuation line:

```csharp
class C
{
    public int // c
        Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        foreach (var /* c */
            z in xs)
        {
        }
    }
}
```

is left unchanged.

Example — after the join, the requirements that lay out the declaration on one line decide its shape: the accessor list of the auto-property joins its line, and each field of a split declaration is joined:

```csharp
using System.Collections.Generic;

class C
{
    public int
        P { get; set; }

    private Dictionary<string, List<int>>
        _map1, _map2 = new();
}
```

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }

    private Dictionary<string, List<int>> _map1;
    private Dictionary<string, List<int>> _map2 = new();
}
```

### FMT-BREAK-057 — The keyword of a delegate, an event, or an operator head joins the token behind it

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the keyword in front of it:

- between the `delegate` keyword of a delegate declaration and the first token of its return type;
- between the `event` keyword of an event field or of an event declared with an accessor list and the first token of its type;
- between the `implicit` or `explicit` keyword of a conversion operator and the token behind it: the `operator` keyword, or the first token of an explicit interface specifier;
- between the `operator` keyword of an operator or a conversion operator and the token behind it: the `checked` keyword, the operator token, or the first token of the conversion's type;
- between the `checked` keyword of a checked operator or a checked conversion operator and the token behind it: the operator token, or the first token of the conversion's type.

A gap next to the same keywords outside this list is not this requirement's: the gap between a modifier and the `delegate`, `event`, `implicit`, or `explicit` keyword behind it is FMT-BREAK-041's, the gap between an operator's return type and its `operator` keyword is FMT-BREAK-056's, the gap in front of a parameter list is FMT-BREAK-011's, the `.` of an explicit interface specifier is FMT-BREAK-052's, and the `delegate` of an anonymous method (`delegate⏎(int x) { }`) is not a declaration's keyword and is not joined by this requirement.

A comment, a directive, or disabled text in the gap keeps its line breaks (FMT-BREAK-001), and the line behind it is a continuation line (FMT-INDENT-034); this requirement refuses no input. Inside an event field, a comment in the gap refuses the input (FMT-UNSUP-004). The join writes the minimal separator (FMT-BREAK-031), and the spaces of the joined gap are FMT-SPACE's, as for the same tokens written on one line (FMT-SPACE-002). This requirement is the one owner of these gaps.

Why: The keyword of a delegate, an event, or an operator belongs to the declaration's head as much as its modifiers and its type do. With the gaps on both sides of it joined (FMT-BREAK-041, FMT-BREAK-056), a line break behind the keyword would be the one place where the head stays split, for no reason the reader sees; the maintainer decided to join it together with the gap behind the type, and to keep a comment there as in that gap.

Example:

```csharp
using System;

delegate
    int D();

class C
{
    public event
        Action E;

    public static C operator
        -(C a, C b)
    {
        return a;
    }

    public static implicit
        operator
        int(C c)
    {
        return 0;
    }
}
```

```csharp
using System;

delegate int D();

class C
{
    public event Action E;

    public static C operator -(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }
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

### FMT-BREAK-044 — No line break is written into a non-verbatim interpolation before C# 11

When the language version is C# 10 or earlier (FMT-PIPE-008), the formatter MUST NOT write a line break between two tokens that stand, at any depth, between the braces of an interpolation of an interpolated string that is not verbatim — one whose `InterpolatedStringExpressionSyntax` starts with `$"`, not with `$@"` or `@$"`. This takes precedence over every other requirement of this spec that would break a line there, such as the braces of a lambda or an anonymous method (FMT-BREAK-002), the statements of its block (FMT-BREAK-006), or an object initializer (FMT-BREAK-021). It binds every other phase that writes a line break as well, and takes precedence over that phase's requirements:

- *Structural transforms*: the brace transform of FMT-STRUCT-001 wraps no `if` or `else` body that stands there when an interpolation of a non-verbatim interpolated string that contains the body holds a documentation comment anywhere between its braces; such a body stays as written, at every depth of nesting, also when the comment stands nowhere near it. The condition is the comment in the interpolation, not a brace next to it: the separator FMT-STRUCT-026 writes between an inserted `{` or `}` and a comment behind it that leads the next token is a line break, and for a body nested in another body that next token depends on whether the outer body is wrapped, so the transform does not decide it brace by brace. Where no such interpolation holds a documentation comment, the body is braced as FMT-STRUCT-001 states, so `if (b) return 1;` is still braced there — also when only another interpolation of the same string holds one, and when the interpolation holds only ordinary comments. Any other transform that would write a line break there is not applied to that construct, which stays as written.
- *Documentation-comment phase*: it moves no documentation comment onto a new line there (FMT-DOC-001); the comment stays where it was written.
- *Switch-case brace phase*: it braces no switch there (FMT-SWITCH-017).
- *Blank-line phase*: since a blank line is written with a line break, it inserts no blank line there, and this takes precedence over every blank-line requirement that would insert one, such as the blank line in front of a `return` that is not the first statement of its block (FMT-BLANK-001), so `F(() => { var a = 1; return a; })` keeps its line.

This requirement is the one statement of the structural, documentation-comment, and blank-line parts. Every other requirement still applies inside the interpolation. The conditions are each needed:

- *Not verbatim*: an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains is laid out as the other requirements state, in every language version.
- *At any depth*: a token inside a verbatim interpolated string, a lambda, or a nested interpolated string that stands inside the interpolation of a non-verbatim one is covered as well; a token of a lambda or block that merely contains a non-verbatim interpolated string, outside its interpolations, is not.
- *C# 10 or earlier*: with C# 11 or later, the other requirements apply inside every interpolation.

This requirement only withholds line breaks; a line break the input already holds in such an interpolation is not its subject.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break, at any depth (CS8967), and the parser does not report it as a syntax error, so a line break written there turns a compiling file into one that does not compile (FMT-PIPE-003). The interpolations of a verbatim interpolated string accept line breaks in every language version. Code that compiles before C# 11 already has each such interpolation on one line, so the phase never has to join one. In such an interpolation, a documentation comment is the only trivia that can lead a token on the line: an ordinary delimited comment trails the token in front of it, and a single-line comment, a directive, or disabled text would end the line. A `/** … */` comment there is a rare input, so the structural and documentation-comment phases leave the construct as written rather than model a layout for it; the brace transform refuses the whole interpolation by that one cheap check, instead of deciding each brace from the comment next to it.

Example — the same input under C# 10 and under C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate { return 1; })} b";
        var b = $@"a {F(delegate { return 1; })} b";
        var c = $"a {$@"x {F(delegate { return 1; })}"} b";
        var d = $@"a {$"x {F(delegate { return 1; })}"} b";
        var e = F(delegate { return $"x {1}".Length; });

        return a + b + c + d + e;
    }
}
```

C# 10 — `a`, `c`, and `d` keep their interpolations on one line; `b` is verbatim only, and the anonymous method of `e` stands outside the interpolation:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate { return 1; })} b";
        var b = $@"a {F(delegate
                        {
                            return 1;
                        })} b";
        var c = $"a {$@"x {F(delegate { return 1; })}"} b";
        var d = $@"a {$"x {F(delegate { return 1; })}"} b";
        var e = F(delegate
                  {
                      return $"x {1}".Length;
                  });

        return a + b + c + d + e;
    }
}
```

C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate
                       {
                           return 1;
                       })} b";
        var b = $@"a {F(delegate
                        {
                            return 1;
                        })} b";
        var c = $"a {$@"x {F(delegate
                             {
                                 return 1;
                             })}"} b";
        var d = $@"a {$"x {F(delegate
                             {
                                 return 1;
                             })}"} b";
        var e = F(delegate
                  {
                      return $"x {1}".Length;
                  });

        return a + b + c + d + e;
    }
}
```

Example — a delimited documentation comment inside the interpolation, under C# 10 and under C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() => { var a = 1; /** d */ return a; })} b";
        var y = $"a {F(() => { if (b) /** d */ return 1; return 2; })} b";
        var z = $"a {F(() => { if (b) return 1; /** d */ return 2; })} b";
        var u = $"a {F(() => { if (b) if (!b) return 1; /** d */ return 2; })} b";
        var v = $"a {F(() => { if (b) return 1; return 2; }) /** d */} b";
        var t = $"a {F(() => { if (b) return 1; /* c */ return 2; })} b";
        var w = $"a {F(() => { if (b) return 1; return 2; })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

C# 10 — the comment of `x` stays behind `var a = 1;`. Every `if` of `y`, `z`, `u`, and `v` stays unbraced, because its interpolation holds a documentation comment: in `y` and `z` the comment stands next to a brace the transform would insert, in `u` next to the closing brace of the inner body, and in `v` next to no brace at all. The `if` of `t`, whose interpolation holds only an ordinary comment, and of `w`, where only another interpolation of the string holds one, is braced, with the spacing that FMT-SPACE-002 and FMT-SPACE-009 give inside the interpolation:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() => { var a = 1; /** d */ return a; })} b";
        var y = $"a {F(() => { if (b) /** d */ return 1; return 2; })} b";
        var z = $"a {F(() => { if (b) return 1; /** d */ return 2; })} b";
        var u = $"a {F(() => { if (b) if (!b) return 1; /** d */ return 2; })} b";
        var v = $"a {F(() => { if (b) return 1; return 2; }) /** d */} b";
        var t = $"a {F(() => { if (b) {return 1; /* c */ }return 2; })} b";
        var w = $"a {F(() => { if (b) {return 1; }return 2; })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() =>
                       {
                           var a = 1;

                           /** d */ return a;
                       })} b";
        var y = $"a {F(() =>
                       {
                           if (b)
                           {
                               /** d */ return 1;
                           }

                           return 2;
                       })} b";
        var z = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           /** d */ return 2;
                       })} b";
        var u = $"a {F(() =>
                       {
                           if (b)
                           {
                               if (!b)
                               {
                                   return 1;
                               }
                           }

                           /** d */ return 2;
                       })} b";
        var v = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       }) /** d */} b";
        var t = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /* c */
                           }

                           return 2;
                       })} b";
        var w = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

### FMT-BREAK-045 — A lambda's explicit return type joins its parameter list

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a parenthesized lambda's explicit return type (`ParenthesizedLambdaExpressionSyntax.ReturnType`) and the `(` of its parameter list, so that the `(` stands on the line of the return type's last token. This holds wherever the lambda stands — as the value of a declaration, an assignment, or a return statement, as a conditional branch, as an expression body, and as a list element — and in a node-level root as in a whole document. This requirement is the one owner of that gap; FMT-BREAK-015 leaves it to it inside a list element. A comment, a directive, or disabled text in the gap keeps the gap's line breaks as written (FMT-BREAK-001). The join writes the minimal separator (FMT-BREAK-031); the space between the return type and the `(` is FMT-SPACE-026's.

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

Example — a comment in the gap keeps the line break, and a lambda without a return type has no such gap:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> i = int // c
            (int x) => x;
        Func<int, int> j = (int x) => x;
    }
}
```

is left unchanged.
