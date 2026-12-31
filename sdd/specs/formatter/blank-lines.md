# Formatter — Blank lines

| | |
|---|---|
| ID prefix | FMT-BLANK |
| Status | Active |
| Code owners | `BlankLinePhase`, `BlankLineTokenCleanupRewriter`, `BlankLineTriviaBoundaryRewriter`, `BlankLineRegionDirectiveRewriter`, `BlankLineMemberSpacingRewriter`, `BlankLineStatementSpacingRewriter`, `BlankLineBreakSpacingRewriter`, `BlankLineCollapser`, `BlankLineEditor`, `GapSeparationPoints`, `BraceBlankLinePolicy` |
| Uses | FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-022, FMT-BREAK-030, FMT-BREAK-033, FMT-BREAK-059, FMT-BREAK-064, FMT-BREAK-099, FMT-BREAK-100, FMT-DOC-001, FMT-DOC-002, FMT-DOC-003, FMT-DOC-014, FMT-INDENT-025, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-005, FMT-PIPE-025, FMT-STRUCT-021, FMT-STRUCT-022, FMT-STRUCT-030, FMT-UNSUP-020, FMT-UNSUP-023, FMT-UNSUP-026, RH5011-002, SHARED-BLANK-001, SHARED-BLANK-002, SHARED-BLANK-003, SHARED-BLANK-004, SHARED-BLANK-005, SHARED-BLANK-006, SHARED-BLANK-007, SHARED-BLANK-009, SHARED-BLANK-010, SHARED-BLANK-011, SHARED-COMMENT-001, SHARED-DIAG-010, SHARED-ORDACC-001, SHARED-ORDACC-002, SHARED-USING-011 |

This spec covers `BlankLinePhase`: where the formatter inserts a blank line (before statements and comments, after closing braces and `break`, around region directives, between members, behind the extern alias directives, the using block, the file attribute lists, and the head of a file-scoped namespace), where it removes one (next to braces, closing brackets, chained keywords, and comments that document a declaration, between a comment and the brace or bracket behind it, and between two fields of one group), and how it collapses runs of blank lines. The phase runs after the line-break and switch-brace phases (FMT-PIPE-001), so it decides every blank line on the lines the output keeps. An ordinary comment in this spec is one as SHARED-COMMENT-001 defines it, so a `///` or `/** */` comment that documents nothing is one, wherever it stands (FMT-DOC-014). What counts as a blank line, the closing-brace and terminal-`break` rules, and the region-directive rules are shared with the analyzer and specified in SHARED-BLANK.

## Non-goals

- Blank lines between the members of an enum and between the accessors of an accessor list. The phase neither inserts nor removes them; it only collapses runs (FMT-BLANK-014) and separates comments (FMT-BLANK-011, FMT-BLANK-012).
- Line breaks that are not blank lines — braces, statements, switch sections, and members on their own lines are FMT-BREAK. This phase writes no line break that ends the line of a statement or a switch section: every blank line it inserts goes between lines that the line-break phase has already broken (FMT-PIPE-025). Where FMT-BREAK-044 forbids a line break — inside an interpolation of a non-verbatim interpolated string before C# 11 — this phase inserts no blank line either; that requirement states this phase's part and takes precedence over the requirements of this spec.
- Moving documentation comments written behind code, single-line or delimited, onto a new line (FMT-DOC-001) and deciding which of them document nothing (FMT-DOC-003). This phase inserts no line break in front of a documentation comment; it only decides the blank lines around one that starts its line.
- The node-level preservation of a target's surrounding trivia (FMT-PIPE-010).

## Requirements

### FMT-BLANK-001 — Jump and compound statements are preceded by a blank line

The formatter MUST insert one blank line before a `try`, `if`, `while`, `do`, `using`, `foreach`, `for`, `return`, `goto`, `continue`, `throw`, `switch`, `checked`, `unchecked`, `fixed`, or `lock` statement that is not the first statement of its block or switch section. An existing blank line MUST be kept, not doubled.

Why: These statements start a new step of control flow; the blank line makes that step visible. The formatter mirrors RH5001–RH5009 and RH5012–RH5018, so formatted code raises none of them. The first statement of a block needs no separator — the opening brace is one (FMT-BLANK-007).

Example:

```csharp
class C
{
    void M(int a)
    {
        a++;
        if (a > 0)
        {
            a--;
        }
        a++;
        return;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        if (a > 0)
        {
            a--;
        }

        a++;

        return;
    }
}
```

The blank line before the second `a++` is SHARED-BLANK-003.

### FMT-BLANK-002 — Local declarations are separated from other statements

The formatter MUST insert a blank line before a local declaration whose preceding statement is not a local declaration, and before an expression statement that is not a local declaration whose preceding statement is a local declaration, unless that expression statement is an assignment. Which statements are local declarations is SHARED-BLANK-009.

Why: A run of declarations reads as one unit — the setup of the code that follows. The assignment exception lets a declaration be followed directly by the statement that completes its initialization. The formatter mirrors RH5029 and RH5021.

Example:

```csharp
class C
{
    void M(int a)
    {
        a++;
        var b = 1;
        var c = 2;
        a++;
        var d = 3;
        a = 4;
        var e = 5;
        M(e);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        var b = 1;
        var c = 2;

        a++;

        var d = 3;
        a = 4;

        var e = 5;

        M(e);
    }
}
```

Example — deconstruction declarations are local declarations, and a deconstructing assignment without a declaration is an assignment (SHARED-BLANK-009):

```csharp
class C
{
    void M(int a, int f, (int, int) t)
    {
        a++;
        var (b, c) = t;
        var d = b + c;
        M(d, f, t);
        var g = a;
        (a, f) = t;
        (var h, f) = t;
        M(h, f, t);
    }
}
```

```csharp
class C
{
    void M(int a, int f, (int, int) t)
    {
        a++;

        var (b, c) = t;
        var d = b + c;

        M(d, f, t);

        var g = a;
        (a, f) = t;

        (var h, f) = t;

        M(h, f, t);
    }
}
```

### FMT-BLANK-003 — `yield` statements are separated from other statements

The formatter MUST insert a blank line before a `yield return` or `yield break` statement whose preceding statement is not itself a `yield` statement.

Why: Consecutive `yield` statements form one sequence of produced values and stay together; the sequence as a whole is separated from the surrounding logic. The formatter mirrors RH5019.

Example:

```csharp
class C
{
    System.Collections.Generic.IEnumerable<int> M(int a)
    {
        a++;
        yield return 1;
        yield return 2;
        a++;
        yield break;
    }
}
```

```csharp
class C
{
    System.Collections.Generic.IEnumerable<int> M(int a)
    {
        a++;

        yield return 1;
        yield return 2;
        a++;

        yield break;
    }
}
```

### FMT-BLANK-004 — `break` is separated on both sides

The formatter MUST insert a blank line before a `break` statement that is not the first statement of its block or switch section and not exempt under SHARED-BLANK-004, and after a `break` statement that is followed by another statement in the same list. It MUST insert a blank line before a switch section whose preceding section ends in a `break` statement, unless a directive directly precedes the section (FMT-BLANK-006); a section whose last statement ends with a closing brace gets it under FMT-BLANK-025, and a section ending in any other statement gets none. Every section starts its own line before this phase runs (FMT-BREAK-033), so the phase adds only the blank line in front of it.

Why: `break` leaves the enclosing loop or switch, so it is set off from the work before it, and code after it is a new path. Sections that end in `break` are the common case and are separated so each case reads as its own unit; sections ending in `return` or `throw` get no blank line between them because only the `break` rule (RH5011) and the closing brace (FMT-BLANK-025) ask for the line, and they still start their own lines (FMT-BREAK-033). The line break in front of a section is the line-break phase's, which runs before this phase and inserts no blank line (FMT-BREAK-030); this phase only adds the blank line, in the same run (FMT-PIPE-025).

Example:

```csharp
class C
{
    void M(int a)
    {
        a++;
        while (true)
        {
            a++;
            break;
        }
        foreach (var x in new int[0])
        {
            break;
            a++;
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

        while (true)
        {
            a++;

            break;
        }

        foreach (var x in new int[0])
        {
            break;

            a++;
        }
    }
}
```

Switch sections:

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
            case 2:
                return;
            case 3:
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;

            case 2:
                return;
            case 3:
                break;
        }
    }
}
```

A section on the line of the `break` statement gets its own line (FMT-BREAK-033) and the blank line in the same run:

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break; case 2:
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;

            case 2:
                break;
        }
    }
}
```

### FMT-BLANK-005 — The blank line after a closing brace goes behind a directive

The formatter MUST apply SHARED-BLANK-003. When directives stand between the closing brace and the next statement, it MUST insert the blank line after the last of those directives: directly before the statement, or, when comments stand between that directive and the statement, in front of those comments (FMT-BLANK-016). A pair the author wrote on one line stands on separate lines when this phase runs (FMT-BREAK-006) and gets the blank line like any other pair.

Why: SHARED-BLANK-003 has no directive exemption, but a blank line inserted at the start of the gap would land inside the conditional region the directive opens or closes. Placing it after the last directive keeps it outside.

Example:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
        }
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
        }
#pragma warning disable CS0168

        a++;
    }
}
```

A same-line pair:

```csharp
class C
{
    void M(int a)
    {
        a++;
        if (a > 0) { a++; } a++;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        if (a > 0)
        {
            a++;
        }

        a++;
    }
}
```

### FMT-BLANK-006 — A directive directly before a statement or a switch section suppresses its blank line

The formatter MUST NOT insert the blank line of FMT-BLANK-001 to FMT-BLANK-004 before a statement whose first token is directly preceded by a preprocessor directive, and MUST NOT insert the blank line FMT-BLANK-004 asks for in front of a switch section whose first token is directly preceded by a preprocessor directive. A token is directly preceded by a directive when the last trivia in front of it, apart from whitespace and line breaks, is a directive; a whole conditional group, with the disabled text between its directives, ends with its `#endif` and so counts as directly preceding. A comment between the last directive and the token means the token is not directly preceded: the blank line is inserted, after the last directive (FMT-BLANK-016). The blank lines FMT-BLANK-021 and FMT-BLANK-023 to FMT-BLANK-025 ask for are not suppressed by a directive: FMT-BLANK-026 decides where they go in a gap that holds one.

Why: The directive already separates the statement or section from what precedes it, and a blank line inserted in front of the directive would change which code the author grouped with the condition. The analyzer rules apply the same exemption; RH5011 does not report a `break` whose next trivia is a directive (RH5011-002), in front of a statement and in front of a section alike. SHARED-BLANK-003 is not affected (FMT-BLANK-005).

Example — no blank line before `if` or `return`, but one after `#endif` because the `if` statement ends with a closing brace:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        if (a > 0)
        {
        }
#endif
        a++;
#pragma warning disable CS0168
        return;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        if (a > 0)
        {
        }
#endif

        a++;
#pragma warning disable CS0168
        return;
    }
}
```

A directive, or a whole conditional group whose branch the build does not compile, directly in front of a switch section behind a section that ends in `break` gets no blank line, so this switch is left unchanged:

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
#pragma warning disable CS0168
            case 2:
                a--;
                break;
#if NEVER
            case 3:
                break;
#endif
            case 4:
                a++;
                break;
        }
    }
}
```

With a comment between the directive and the section, the section is not directly preceded by the directive, and the blank line goes after the directive, in front of the comment (FMT-BLANK-016):

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
#pragma warning disable CS0168
            // two
            case 2:
                a--;
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
#pragma warning disable CS0168

            // two
            case 2:
                a--;
                break;
        }
    }
}
```

### FMT-BLANK-007 — No blank lines inside braces or at the start of a file

The formatter MUST remove every blank line directly after an opening brace, also one below a comment that stands behind the brace on its line (SHARED-BLANK-010), directly before a closing brace, and before the first line of the file. A blank line that SHARED-BLANK-011 keeps stays.

Which line stands directly below an opening brace is read on the source, before FMT-DOC-001 moves a documentation comment from behind the brace onto a line of its own: the blank lines below the brace's line go with that move too, also where an ordinary comment stands behind the documentation comment on its line and moves with it. The one exception is an active `#region` or `#endregion` directive below those blank lines: once the comment has moved, the directive no longer stands directly below the brace's line, so one blank line stays above it (SHARED-BLANK-005, FMT-BLANK-010). Whether SHARED-BLANK-011 keeps a blank line is read on the lines the output keeps, so it keeps none below a `///` comment that moves off the brace.

Why: Braces already delimit their content; a blank line next to them adds height without separating anything. The formatter mirrors RH5022, RH5024, and RH5028. RH5022 reports the blank line below a comment behind the brace, so the formatter removes it whether the comment stays there or moves.

Example:

```csharp
class C
{

    void M(int a)
    {

        a++;

    }

}
```

```csharp
class C
{
    void M(int a)
    {
        a++;
    }
}
```

At the start of a file:

```csharp


// header
namespace N;
```

```csharp
// header
namespace N;
```

Directly after an opening brace that a region directive follows; the blank line between the two directives stays (SHARED-BLANK-006):

```csharp
class C
{
    #region A
    #endregion // A
}
```

```csharp
class C
{
    #region A

    #endregion // A
}
```

Below a comment behind the brace, whatever follows the blank line; the blank line below a comment on a line of its own stays:

```csharp
class C
{ // note

    #region A

    int _a;

    #endregion // A

    void M(int a)
    { /* a
         b */

        a++;
    }

    void N(int a)
    { // note
        // own line

        a++;
    }
}
```

```csharp
class C
{ // note
    #region A

    int _a;

    #endregion // A

    void M(int a)
    { /* a
         b */
        a++;
    }

    void N(int a)
    { // note
        // own line

        a++;
    }
}
```

Several comments behind the brace are no exception, also when an ordinary comment follows a documentation comment, and neither is a `///` comment that documents nothing (FMT-DOC-003):

```csharp
class C
{ /* a */ // b

    int _x;

    void M(int a)
    { /** a */ /* b */

        a++;
    }

    void N(int a)
    { /// a

        a++;
    }
}
```

```csharp
class C
{ /* a */ // b
    int _x;

    void M(int a)
    { /** a */ /* b */
        a++;
    }

    void N(int a)
    { /// a
        a++;
    }
}
```

Below a documentation comment that moves off the brace, whatever comment follows it on its line; the blank line below such comments on a line of their own in the source stays (`D`), and so does the one in front of a region directive (`F`):

```csharp
class C
{ /** a */ // b

    int _a;
}

enum E
{ /* x */ /** a */ /* b */

    First
}

class D
{
    /** a */ // b

    int _a;
}

class F
{ /** a */ // b

    #region R

    int _a;

    #endregion // R
}
```

```csharp
class C
{
    /** a */ // b
    int _a;
}

enum E
{ /* x */
    /** a */ /* b */
    First
}

class D
{
    /** a */ // b

    int _a;
}

class F
{
    /** a */ // b

    #region R

    int _a;

    #endregion // R
}
```

### FMT-BLANK-008 — No blank line before an opening brace or a chained keyword

The formatter MUST remove the blank lines directly before an opening brace and before the `else`, `catch`, `finally`, and do-statement `while` keywords. This does not apply to the opening brace of a block statement that follows another statement (FMT-BLANK-017).

Why: These tokens continue the statement above them; a blank line would visually detach the continuation from the part it belongs to. The formatter mirrors RH5025, RH5026, and RH5027.

Example:

```csharp
class C
{
    void M(int a)
    {
        try
        {
            a++;
        }

        catch
        {
        }

        finally
        {
        }
        if (a > 0)
        {
        }

        else
        {
        }
        do
        {
        }

        while (a > 0);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        try
        {
            a++;
        }
        catch
        {
        }
        finally
        {
        }

        if (a > 0)
        {
        }
        else
        {
        }

        do
        {
        }
        while (a > 0);
    }
}
```

### FMT-BLANK-009 — Around a directive, only the blank line next to the token is removed

When a non-region directive or disabled text stands in the gap before a brace or a chained keyword covered by FMT-BLANK-007 or FMT-BLANK-008 — not the opening brace of a block statement that FMT-BLANK-017 names — or before a closing bracket or parenthesis covered by FMT-BLANK-019, the formatter MUST keep the blank line before the directive, collapsed to one, and MUST remove the blank lines between the last directive and the token when nothing but whitespace stands between the two. When a comment stands between the last directive and the token, the blank lines between the directive and the comment are kept, and FMT-BLANK-020 decides the ones between the comment and the token. The formatter MUST NOT insert a blank line in front of the first non-region directive or disabled text of such a gap when the author wrote none, also when a region directive ends the gap and FMT-BLANK-013 inserts the blank line between the two. A region directive ends such a gap only in front of the closing brace of a type or a namespace: inside a member, in front of a block's closing brace, a closing bracket, or a closing parenthesis, the formatter refuses it (FMT-UNSUP-023). In front of a directive that stands directly below a region directive, FMT-BLANK-013 decides (SHARED-BLANK-006).

Why: The blank line above the directive is the author's separator in front of the conditional code, not a blank line next to the brace, and the analyzer rules do not report it. Only the blank line that actually touches the token is the one RH5024–RH5027 forbid. No rule asks for a blank line in front of the directive; one inserted there would separate the directive from the code the author grouped with it, as FMT-BLANK-016 states for the blank lines the statement rules insert. A region directive at the end of the gap is framed by its own blank lines and does not change that.

Example:

```csharp
class C
{
    void M(bool flag)
    {
        if (flag)
        {
        }

#pragma warning disable CA1801
        else
        {
        }
        if (flag)
        {
        }
#pragma warning disable CA1801

        else
        {
        }
    }
}
```

```csharp
class C
{
    void M(bool flag)
    {
        if (flag)
        {
        }

#pragma warning disable CA1801
        else
        {
        }

        if (flag)
        {
        }
#pragma warning disable CA1801
        else
        {
        }
    }
}
```

Before a closing brace:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if DEBUG
        a++;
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
#if DEBUG
        a++;
#endif
    }
}
```

Before the closing bracket of a collection expression, the blank line above the directive stays and the one below it is removed:

```csharp
class C
{
    int[] F = [
        1,

#if DEBUG
        2,
#endif

    ];
}
```

```csharp
class C
{
    int[] F = [
                  1,

#if DEBUG
        2,
#endif
              ];
}
```

With a comment behind the directive, the blank line between the directive and the comment stays:

```csharp
class C
{
    void M(int a)
    {
#if NEVER
        a++;
#endif

        // c
    }
}
```

is left unchanged.

When a region directive ends the gap, no blank line is inserted in front of the first directive; the blank line between the two is the region's, kept where the author wrote it and inserted where the author wrote none:

```csharp
class C
{
    #region Fields

#pragma warning disable CS0169
    int x;
#pragma warning restore CS0169

    #endregion // Fields
}

class D
{
    #region R

    int _a;
#pragma warning disable CS0168
    #endregion // R
}
```

```csharp
class C
{
    #region Fields

#pragma warning disable CS0169
    int x;
#pragma warning restore CS0169

    #endregion // Fields
}

class D
{
    #region R

    int _a;
#pragma warning disable CS0168

    #endregion // R
}
```

### FMT-BLANK-010 — No blank line after a comment that documents a declaration

The formatter MUST remove the blank lines between a documentation comment that documents a declaration (SHARED-COMMENT-001) and the next line of its token's leading trivia, whether that line holds the documented code or another comment. The blank lines behind a documentation comment that documents nothing MUST be decided as behind an ordinary comment in the same place, wherever the comment stands (FMT-DOC-014): the author's stay, collapsed to one (FMT-BLANK-014), except where another requirement removes them, such as FMT-BLANK-020 in front of a closing brace. When the line behind a comment that documents a declaration is an active `#region` or `#endregion` directive, the formatted output MUST have exactly one blank line between the documentation comment and the directive, the line SHARED-BLANK-005 requires above the directive (FMT-BLANK-013), whether the input has none, one, or several there. This holds behind an opening brace as well: FMT-DOC-001 moves the comment from behind the brace onto a line of its own, so the directive no longer stands directly below the brace's line. A directive below a brace whose comment documents nothing does (SHARED-BLANK-010): SHARED-BLANK-005 requires no blank line there, so the blank lines go, as everywhere else directly after an opening brace (FMT-BLANK-007).

Why: A documentation comment belongs to the code below it; a blank line would visually detach it. A comment that documents nothing belongs to no declaration, so a blank line below it detaches no documentation; it separates remarks as the author wrote them, as below a `//` comment. The formatter mirrors RH8302. The blank line above a region directive belongs to the directive, not to the comment, and RH8302 does not report it either; without it, the output would carry the shape RH5031 reports.

Example:

```csharp
class C
{
    /// <summary>
    /// Doc
    /// </summary>

    // comment
    void M()
    {
    }
}
```

```csharp
class C
{
    /// <summary>
    /// Doc
    /// </summary>
    // comment
    void M()
    {
    }
}
```

Example — a region directive keeps its blank line above it:

```csharp
class C
{
    int _a;

    /// <summary>
    /// Doc
    /// </summary>
    #region A

    void M()
    {
    }

    /// <summary>
    /// Doc
    /// </summary>


    #endregion // A

    int B;
}
```

```csharp
class C
{
    int _a;

    /// <summary>
    /// Doc
    /// </summary>

    #region A

    void M()
    {
    }

    /// <summary>
    /// Doc
    /// </summary>

    #endregion // A

    int B;
}
```

Example — a documentation comment that documents nothing, behind the opening brace of a type without members, stays on the brace's line, so the directive below it needs no blank line; behind a statement and inside a chain, the author's blank line below such a comment stays, collapsed to one (FMT-BLANK-014):

```csharp
class C
{ /** Doc */

    #region A

    #endregion // A
}

class D
{
    object M(string s, int a)
    {
        a++; /// x


        a--;

        return s.Trim() /// y

                .Trim();
    }
}
```

```csharp
class C
{ /** Doc */
    #region A

    #endregion // A
}

class D
{
    object M(string s, int a)
    {
        a++; /// x

        a--;

        return s.Trim() /// y

                .Trim();
    }
}
```

Example — on lines of their own, the comments that document nothing keep the author's blank line below them, behind an attribute list, inside a parameter list, and between two of them as well; the one in front of the closing brace of `M` goes (FMT-BLANK-020), and the one below the comment that documents `_b` goes too:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */


        a--;

        /// first

        /// second
        a--;

        /// last

    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */

    int _b;
}
```

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// first

        /// second
        a--;

        /// last
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

Example — `/// detached` documents nothing, because an ordinary comment stands between it and the documentation of `_b`, so its blank line stays; the one below `/// b` goes:

```csharp
class C
{
    int _a;

    /// detached

    // note
    /// b

    int _b;
}
```

```csharp
class C
{
    int _a;

    /// detached

    // note
    /// b
    int _b;
}
```

Example — a comment behind the opening brace that documents the member below it, `///` or `/** */`, moves onto a line of its own (FMT-DOC-001), so the directive below it has the blank line:

```csharp
class C
{ /// a
    #region R

    int _x;

    #endregion // R
}
```

```csharp
class C
{
    /// a

    #region R

    int _x;

    #endregion // R
}
```

### FMT-BLANK-011 — A comment on its own line is preceded by exactly one blank line

The formatter MUST ensure exactly one blank line before the first comment in a token's leading trivia that is not glued to the token — a comment on its own line, or a documentation comment that documents a declaration and starts the token's line, in the positions FMT-BLANK-018 classifies every comment into (SHARED-BLANK-002) — counted as SHARED-BLANK-001 defines it. It MUST NOT insert one when the comment is the first content behind an opening token or the first content of a switch section, or when a preprocessor directive directly precedes the comment. The comment is the first content behind an opening token when the token in front of the token that owns the comment is an opening brace `{` of any construct — a block, a type, namespace, or enum body, an accessor list, an initializer, an anonymous object, a property pattern, a switch expression —, an opening parenthesis `(` or an opening bracket `[` of any construct, or the `<` that opens a type parameter list, a type argument list, or a function pointer parameter list. A `<` that is an operator opens nothing. A comment behind a comma, an operator, or any other token that opens nothing gets the blank line, also inside a parenthesized or bracketed list. This requirement inserts no blank line behind an opening token and removes none: behind an opening brace FMT-BLANK-007 removes the author's, and behind an opening parenthesis, bracket, or `<` the author's blank line is kept. When the first comment of the gap is glued to the token, whatever that token is, this requirement inserts no blank line in the gap; FMT-BLANK-018 decides the blank lines above that comment. This applies to ordinary and documentation comments alike, including a comment before a closing brace. A comment that leads a using directive of the same group as the directive above it is no exception; the using rules accept the blank line above it (SHARED-USING-011). In a gap in front of a member, a header element, or a switch section that holds text the parser skips, this requirement inserts no blank line, as FMT-BLANK-026 states; the gap between two using directives is not one of these gaps.

Why: A comment introduces the code below it; the blank line groups it with that code instead of with the code above. Behind an opening token nothing stands above the comment within its construct: the opening brace, parenthesis, bracket, or `<`, or the case label, already provides the boundary, and a blank line there would only detach the comment from the element it describes. Behind a comma the comment follows an earlier element of the same list, which the blank line separates it from. After a directive the comment belongs to the directive's group. The formatter mirrors RH5020 and RH8303.

Example:

```csharp
class C
{
    void M(int a)
    {
        a++;
        // comment
        a++;


        // second
        a++;
#pragma warning disable CS0168
        // after directive
        a++;
    }
    // trailing
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        // comment
        a++;

        // second
        a++;
#pragma warning disable CS0168
        // after directive
        a++;
    }

    // trailing
}
```

First in a block or a switch section:

```csharp
class C
{
    void M(int a)
    {
        // first in block
        a++;
        switch (a)
        {
            case 1:
                // first in section
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        // first in block
        a++;

        switch (a)
        {
            case 1:
                // first in section
                break;
        }
    }
}
```

First behind the opening brace of an anonymous object, as behind any other opening brace:

```csharp
class C
{
    object M()
    {
        return new
        {
            // first
            A = 1,
        };
    }
}
```

```csharp
class C
{
    object M()
    {
        return new
               {
                   // first
                   A = 1,
               };
    }
}
```

First behind an opening parenthesis or bracket — of a record's parameter list, a union's case-type list, a method's parameter list, an argument list, a collection expression, and a list pattern:

```csharp
public record R(
    // first
    int A,
    int B);

public union U(
    // first
    int,
    string);

class C
{
    int M(
        // first
        int a,
        int b)
    {
        return M(
            // first
            a,
            b);
    }

    int[] F = [
        // first
        1,
        2
    ];

    bool N(int[] a)
    {
        return a is [
            // first
            1,
            ..
        ];
    }
}
```

```csharp
public record R(
                // first
                int A,
                int B);

public union U(
               // first
               int,
               string);

class C
{
    int M(
          // first
          int a,
          int b)
    {
        return M(
                 // first
                 a,
                 b);
    }

    int[] F = [
                  // first
                  1,
                  2
              ];

    bool N(int[] a)
    {
        return a is [
                        // first
                        1,
                        ..
                    ];
    }
}
```

The same holds for a documentation comment that starts its line as the first content behind an opening token:

```csharp
public record R(
    /// <summary>first</summary>
    int A,
    int B);

class C
{
    void M(
        /** first */ int a, int b)
    {
    }
}
```

```csharp
public record R(
                /// <summary>first</summary>
                int A,
                int B);

class C
{
    void M(
           /** first */ int a,
           int b)
    {
    }
}
```

A comment behind a comma is not the first content behind the opening parenthesis and gets the blank line; a blank line the author wrote behind the opening parenthesis is kept:

```csharp
class C
{
    void M(int a,
           // second
           int b)
    {
    }

    void N(

           // first
           int a,
           int b)
    {
    }
}
```

```csharp
class C
{
    void M(int a,

           // second
           int b)
    {
    }

    void N(

           // first
           int a,
           int b)
    {
    }
}
```

A comment that leads a using directive of the same group as the directive above it, with or without a blank line in the input, a single-line comment and a documentation comment alike:

```csharp
using System;
// About Linq
using System.Linq;

/** About Text */
using System.Text;

class C
{
    int x;
}
```

```csharp
using System;

// About Linq
using System.Linq;

/** About Text */
using System.Text;

class C
{
    int x;
}
```

### FMT-BLANK-012 — Documentation moved off code is separated from it

The formatter MUST give a documentation comment that FMT-DOC-001 moved onto a new line, single-line or delimited, the blank line of FMT-BLANK-011 in the same run, like a comment the author wrote on its own line: one blank line above it, none when it is the first content of a type, enum, or namespace body or stands behind another comment that starts its line (FMT-DOC-002). A documentation comment that FMT-DOC-003 keeps behind code does not start its line and gets no blank line; once the author put it on a line of its own, FMT-BLANK-011 applies.

Why: Once a documentation comment stands at the start of its line it is a comment like any other and needs the separation of FMT-BLANK-011. FMT-DOC-001 moves it before this phase runs, so this phase only adds the blank line and never decides where the comment starts its line. A stranded comment sits on a line the author already filled; it is not separated from code it shares a line with.

Example:

```csharp
class C
{
    int A; /// <inheritdoc/>
    int B;
}
```

```csharp
class C
{
    int A;

    /// <inheritdoc/>
    int B;
}
```

A delimited documentation comment:

```csharp
enum E
{
    First, /** doc */
    Second
}
```

```csharp
enum E
{
    First,

    /** doc */
    Second
}
```

A comment moved off an opening brace is the first content of the type body and gets no blank line:

```csharp
class C
{ /// <inheritdoc/>
    void M()
    {
    }
}
```

```csharp
class C
{
    /// <inheritdoc/>
    void M()
    {
    }
}
```

A comment that documents nothing gets no blank line above it, also where another statement follows; the blank line in front of `return` is FMT-BLANK-001's:

```csharp
class C
{
    void M(int a)
    {
        a++; /** stray */
        a--;
        a++; /// stray

        a--;
        a++; /// stray
        return;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /** stray */
        a--;
        a++; /// stray

        a--;
        a++; /// stray

        return;
    }
}
```

The same comment on its own line is separated:

```csharp
class C
{
    void M()
    {
        var x = 1;
        /// stray
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = 1;

        /// stray
    }
}
```

### FMT-BLANK-013 — Region directives are framed by blank lines

The formatter MUST apply SHARED-BLANK-005, SHARED-BLANK-006, and SHARED-BLANK-007, inserting the missing blank line directly above or below the directive. It MUST remove the blank lines between an `#endregion` and a closing brace that follows it.

Why: The rules are shared so the formatter never produces a region that RH5031 or RH5032 reports. The blank line before the closing brace is FMT-BLANK-007's rule; it is stated here because the `#endregion` sits between the two and would otherwise hide the gap from it.

Example:

```csharp
class C
{
    int _a;
    #region R

    int _b;

    #endregion // R

}
```

```csharp
class C
{
    int _a;

    #region R

    int _b;

    #endregion // R
}
```

A region directive inside a member — below a switch label, in a block, or in an initializer — reaches no phase: the formatter refuses the input (FMT-UNSUP-023).

A comment that is the first content after an opening brace needs no blank line above it (FMT-BLANK-011), but it does not stand in for the blank line above a region directive below it:

```csharp
class C
{
    // c
    #region A
    #endregion // A
}
```

```csharp
class C
{
    // c

    #region A

    #endregion // A
}
```

### FMT-BLANK-014 — Runs of blank lines collapse to one

The formatter MUST replace two or more consecutive blank lines with a single blank line wherever they occur between tokens, including after a directive or a documentation comment.

Why: One blank line is enough to separate two units; more only spreads the code out. The formatter mirrors RH5023. The rules above that keep a blank line keep exactly one.

Example:

```csharp
class C
{
    void M(int a)
    {

        a++;


        a++;



        a--;

    }

}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        a++;

        a--;
    }
}
```

After a directive:

```csharp
class C
{
    void M(int a)
    {
        a++;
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
        a++;
#pragma warning disable CS0168

        a++;
    }
}
```

### FMT-BLANK-015 — Blank lines inside literals, comments, and disabled text are kept

The formatter MUST NOT add, remove, or collapse blank lines inside a string literal, a multi-line comment, or disabled text.

Why: Those lines are part of the literal's value, the comment's text, or code the current build does not compile (FMT-PIPE-002). The phase only edits whitespace and line-break trivia between tokens.

Example — only the blank line before the block comment is inserted (FMT-BLANK-011):

```csharp
class C
{
    void M(int a)
    {
        a++;
#if NEVER
        a++;



        a++;
#endif
        var s = @"x



y";
        /* one


           two */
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
        a++;



        a++;
#endif
        var s = @"x



y";

        /* one


           two */
    }
}
```

### FMT-BLANK-016 — A blank line the statement rules require goes after directives, never directly in front of one

When the formatter inserts a blank line that FMT-BLANK-001 to FMT-BLANK-005 ask for into a gap that holds a preprocessor directive, it MUST insert the blank line after the last directive of the gap, in front of the comments that stand between that directive and the code behind it, and it MUST NOT insert a blank line directly in front of a directive. This holds for every gap in front of a statement or a switch section, whichever of these requirements asks for the blank line: the gap in front of a compound or jump statement (FMT-BLANK-001), a local declaration or the statement behind one (FMT-BLANK-002), a `yield` statement (FMT-BLANK-003), a `break` statement, the statement behind a `break`, and the switch section behind a section that ends in `break` (FMT-BLANK-004), and the statement behind a closing brace (FMT-BLANK-005), also when the gap holds a whole conditional group, with the disabled text between its directives. Whether such a gap needs the blank line at all is decided by the requirement that asks for it, together with FMT-BLANK-006 for a directive directly in front of a statement or a switch section. This requirement covers only the blank lines the formatter inserts; a blank line the author wrote in front of a directive is decided by the other requirements, such as FMT-BLANK-009. The blank lines FMT-BLANK-021 and FMT-BLANK-023 to FMT-BLANK-025 ask for are not placed by this requirement: FMT-BLANK-026 places them, also in front of an `#if` or a directive such as `#pragma warning disable`.

Why: A directive opens or closes a conditional region, or changes the compiler's state for the code behind it. A blank line inserted in front of it lands inside the region of the directive above, or separates the directive from code the author grouped with it. Behind the last directive, the blank line separates what the requirement asks it to separate: the code that follows, with the comments that describe it, from what comes before.

Example — no blank line is inserted in front of `#if` or `#pragma`, and the blank line after the `if` statement's closing brace goes after `#endif`:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        if (a > 0)
        {
        }
#endif
        a++;
#pragma warning disable CS0168
        return;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        if (a > 0)
        {
        }
#endif

        a++;
#pragma warning disable CS0168
        return;
    }
}
```

A comment between the last directive and the statement stays with the statement, so the blank line goes in front of the comment:

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
        }
#pragma warning disable CS0168
        // why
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
        }
#pragma warning disable CS0168

        // why
        a++;
    }
}
```

A gap that holds a conditional group whose branch the build does not compile gets the blank line after its `#endif`, in front of the comment that leads the `if` statement (FMT-BLANK-001):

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
}
```

The blank line in front of a local declaration (FMT-BLANK-002) and the one behind a `break` (FMT-BLANK-004) go after the directive, in front of the comment that leads the statement; the `while` statement directly behind `#endif` gets none (FMT-BLANK-006):

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        // setup
        var b = a;
#endif
        while (a > 0)
        {
            break;
#if !NEVER
            // scope
            {
                a++;
            }
#endif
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
#if !NEVER

        // setup
        var b = a;
#endif
        while (a > 0)
        {
            break;
#if !NEVER

            // scope
            {
                a++;
            }
#endif
        }
    }
}
```

### FMT-BLANK-017 — The opening brace of a block statement that follows a statement keeps the statement rules

The formatter MUST decide the blank lines above the opening brace of a block statement that follows another statement of the same block or switch section as it decides them above any other statement: it MUST insert the blank line of SHARED-BLANK-003 after a statement that ends with `}` (placed as FMT-BLANK-005 and FMT-BLANK-016 state) and the blank line of FMT-BLANK-004 after a `break` statement, and after any other statement it MUST keep a blank line the author wrote, collapsed to one (FMT-BLANK-014), and MUST NOT insert one. FMT-BLANK-008, FMT-BLANK-009, and FMT-BLANK-020 do not apply to that brace; behind a comment above it, the blank lines between the comment and the brace are kept as the author wrote them, collapsed to one, as between a comment and any other statement. A block statement is a block that stands in the statement list of a block or a switch section. A block that does not follow another statement of its list — the first statement of a block or a switch section — stays under FMT-BLANK-007 and FMT-BLANK-008, and so does a block that is not in such a list, such as the body of an `if` statement or a method.

Why: The opening brace of a block statement starts a statement; it continues no header above it, which is what FMT-BLANK-008 protects. Deciding the blank line above it by the statement rules gives the output that RH5030 and RH5011 ask for, and RH5025 does not report it. The first statement of a list has its boundary in the brace or the case label above it, which FMT-BLANK-007 and FMT-BLANK-008 keep tight.

Example — after a statement that ends with `}`:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            A();
        }
        {
            B();
        }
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
            A();
        }

        {
            B();
        }
    }
}
```

After a statement that does not end with `}`, the author's blank line is kept and none is inserted:

```csharp
class C
{
    void M()
    {
        A();

        {
            B();
        }

        A();
        {
            B();
        }
    }
}
```

is left unchanged.

After a `break` statement:

```csharp
class C
{
    void M(int a)
    {
        while (a > 0)
        {
            break;
            {
                a++;
            }
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        while (a > 0)
        {
            break;

            {
                a++;
            }
        }
    }
}
```

Behind a directive, the blank line of SHARED-BLANK-003 goes after the directive, and a blank line the author wrote between a directive and the brace is kept:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
        }
#if !NEVER
        {
            B();
        }
#endif
        A();
#pragma warning disable CS0168

        {
            B();
        }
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
        }
#if !NEVER

        {
            B();
        }
#endif

        A();
#pragma warning disable CS0168

        {
            B();
        }
    }
}
```

The first statement of a switch section and the body of an `if` statement are not block statements that follow a statement; their blank lines are removed:

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:

                {
                    a++;
                }
                break;
        }

        if (a > 0)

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
        switch (a)
        {
            case 1:
                {
                    a++;
                }
                break;
        }

        if (a > 0)
        {
        }
    }
}
```

### FMT-BLANK-018 — A comment glued to a token belongs to the token's line

A documentation comment that FMT-DOC-003 keeps behind the code of the previous token's line trails that code, and so does every comment behind it on that line, although the parser puts them into the leading trivia of the token behind them; they are outside the gap this requirement classifies (FMT-DOC-014). Every other comment in the leading trivia of a token stands in exactly one of two positions relative to that token:

- **On the token's line** when no line break stands between the comment and the token. In front of a token with text, every such comment starts and ends on the token's line: the formatter refuses an input in which code stands behind the closing `*/` of a comment that spans several lines, on that comment's last line (FMT-UNSUP-026).
- **On its own line** when a line break stands between the comment and the token. Such a comment shares its line with no token: the leading trivia starts behind the line break that ends the previous token's line, and a comment that trails the previous token is in that token's trailing trivia, not in this gap.

One case puts a comment on its own line although no such line break stands behind it: the end-of-file token has no text and starts no line, so every comment in front of it is on its own line.

The comments on the token's line are glued to it when the first of them is an ordinary comment, a `/** */` comment that documents nothing included (SHARED-COMMENT-001). When the first of them documents a declaration, none of them is glued, and FMT-BLANK-011 applies above it as above a comment on its own line. The formatter MUST NOT insert the blank line of FMT-BLANK-011 above a comment glued to a token, and MUST decide the blank lines above the first glued comment as it decides the blank lines directly before that token:

- where FMT-BLANK-007, FMT-BLANK-008, or FMT-BLANK-019 removes the blank lines directly before the token — every opening and closing brace other than the opening brace of a block statement that follows another statement, the `else`, `catch`, `finally`, and do-statement `while` keywords, the closing bracket of a collection expression or a list pattern, and the closing parenthesis of a parenthesized pattern or a positional pattern clause — it MUST remove the blank lines above the glued comment, also below a `///` comment where SHARED-BLANK-011 otherwise keeps one;
- above the opening brace of a block statement that follows another statement, FMT-BLANK-017 decides, and above the first token of any other statement, the statement requirements decide: the blank line they insert goes above the glued comment, and the author's blank line is kept where they insert none;
- above the first token of a member declaration, of the element behind a using block or behind the head of a file-scoped namespace, and of a switch section behind a section that ends with a closing brace, FMT-BLANK-021 to FMT-BLANK-025 decide: the blank line they insert goes above the glued comment — FMT-BLANK-022 inserts one above a comment glued to a field or a field-like event behind a declaration of its own group too —, and where none of them inserts one, the author's are kept, collapsed to one (FMT-BLANK-014), apart from those FMT-BLANK-007 removes behind an opening brace;
- above any other token — such as the closing parenthesis of an argument list — no requirement decides the blank lines directly before the token, so none is inserted and the author's are kept, collapsed to one (FMT-BLANK-014).

Which token the comment is glued to decides, and only its kind and the construct it belongs to: never the layout of that construct, and never another comment on the token's line. When a preprocessor directive or disabled text stands in the gap before the comment, this requirement removes no blank line of that gap: the line below a region directive starts with the comment, not with a closing brace, so SHARED-BLANK-006 requires it to be blank and FMT-BLANK-013 inserts it, and every other blank line of such a gap is kept as written, collapsed to one (FMT-BLANK-014).

FMT-BLANK-011 and FMT-BLANK-020 read the same two positions: FMT-BLANK-011 applies above the first comment of a gap unless that comment is glued, and FMT-BLANK-020 applies behind an ordinary comment on its own line, never behind a comment on the token's line. No comment is in both positions, and none is in neither, so no comment shape falls to a requirement that was not written for it.

Why: A comment that shares its line with code is not a comment that introduces the code below it; it belongs to the line of the token it is glued to, so the blank lines above it are the blank lines above that token. Such a comment is not wanted: the author is expected to move it by hand — RH5020 keeps reporting it — and the formatter gives it no layout of its own, so the rule names no construct and reads no layout another phase changes. A `/** */` comment in front of the declaration it documents introduces that declaration whether or not the two share a line, so it is separated like documentation on a line of its own; one that documents nothing introduces nothing and is glued like a `/* */` comment. A directive in the gap closes conditional code or a region in front of the glued line; the blank line below a region directive is the region's (SHARED-BLANK-006), and the others are the author's, as they have been in the formatter's output.

Example — no blank line is inserted above a comment glued to the brace of an initializer, a block statement, or a closing brace, and the author's blank line above a comment glued to an initializer's brace is removed:

```csharp
class C
{
    void M()
    {
        var p = new P

                /* c */ {
                    X = 2
                };
    }
}
```

```csharp
class C
{
    void M()
    {
        var p = new P
                /* c */ {
                    X = 2
                };
    }
}
```

Without a blank line in the input, nothing changes:

```csharp
class C
{
    void M()
    {
        A();
        /* a */ {
            B();
        }

        var p = new P
                /* c */ {
                    X = 2
                /* d */ };
    }
}
```

is left unchanged.

Above a comment glued to an array initializer's brace or to a chained keyword, the author's blank line is removed, as directly before those tokens; above a comment glued to a statement or the closing parenthesis of an argument list, none is inserted and the author's is kept, and above a comment glued to a field behind a field of its group, one is inserted (FMT-BLANK-022):

```csharp
class C
{
    int H;
    /* m */ int I;

    int[] M(int a)
    {
        a++;

        /* s */ a++;
        Foo(1,
            2
            /* e */ );

        if (a > 0)
        {
            a++;
        }

        /* k */ else
        {
            a--;
        }

        return new int[]

            /* b */ { 1, 2 };
    }
}
```

```csharp
class C
{
    int H;

    /* m */ int I;

    int[] M(int a)
    {
        a++;

        /* s */ a++;
        Foo(1,
            2
            /* e */ );

        if (a > 0)
        {
            a++;
        }
        /* k */ else
        {
            a--;
        }

        return new int[]
               /* b */ { 1, 2 };
    }
}
```

The opening brace of a complex element initializer is decided like any other opening brace, whether the element stays on one line or spans several:

```csharp
class C
{
    Dictionary<int, int> D = new()
                             {
                                 { 1, 2 },
                                 /* c1 */ {
                                     3,
                                     4
                                 },

                                 /* c2 */ { 5, 6 }
                             };
}
```

```csharp
class C
{
    Dictionary<int, int> D = new()
                             {
                                 { 1, 2 },
                                 /* c1 */ {
                                              3,
                                              4
                                          },
                                 /* c2 */ { 5, 6 }
                             };
}
```

So is the closing brace of a collection initializer, whether or not it is assigned to a member:

```csharp
class C
{
    void M()
    {
        var p = new P
                {
                    L = {
                            1

                        /* l */ }
                };
        var q = new List<int>
                {
                    1

                /* m */ };
    }
}
```

```csharp
class C
{
    void M()
    {
        var p = new P
                {
                    L = {
                            1
                        /* l */ }
                };
        var q = new List<int>
                {
                    1
                /* m */ };
    }
}
```

A `/** */` comment in front of a brace documents nothing, so it is glued to the brace, behind another comment and as the first comment of the line, and the author's blank line above it goes:

```csharp
public class TestClass

/* x */ /** Doc */ {
}

public class TestClass2

/** Doc */ {
}
```

```csharp
public class TestClass
/* x */ /** Doc */ {
}

public class TestClass2
/** Doc */ {
}
```

The same comment is glued to a method behind its attribute list, a statement, an argument, a closing brace, and an `else`; the comment in front of `_b` documents a declaration, so it is not glued, and FMT-BLANK-011 separates it:

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;

        /** b */ }

        /** e */ else
        {
            a--;
        }

        a++;

        /** f */ a--;
    }

    void N(int a, int b)
    {
    }

    int _a;
    /** documents _b */ int _b;
}
```

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;
        /** b */ }
        /** e */ else
        {
            a--;
        }

        a++;

        /** f */ a--;
    }

    void N(int a, int b)
    {
    }

    int _a;

    /** documents _b */ int _b;
}
```

Behind a region directive, the blank line SHARED-BLANK-006 requires is inserted above the glued comment; behind another directive, the blank lines are kept as written, and none is inserted in front of the directive:

```csharp
class D
{
    #region R

    int _a;

    #endregion // R
/* d */ }

class C
{
    void N(int a)
    {
        a++;
#pragma warning disable CS0168

    /* e */ }
}
```

```csharp
class D
{
    #region R

    int _a;

    #endregion // R

/* d */ }

class C
{
    void N(int a)
    {
        a++;
#pragma warning disable CS0168

    /* e */ }
}
```

Above a comment glued to a block statement's brace, FMT-BLANK-017 decides, as above the brace itself: after a statement that ends with `}`, the blank line of SHARED-BLANK-003 goes above the comment, and after any other statement the author's blank line is kept:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
        }
        /* c */ {
            B();
        }

        A();

        /* d */ {
            B();
        }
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
        }

        /* c */ {
            B();
        }

        A();

        /* d */ {
            B();
        }
    }
}
```

Several comments in front of a token on its line are glued together, before a statement as before a brace. A comment in front of the end-of-file token is on its own line; FMT-BLANK-011 inserts the blank line above it:

```csharp
class C
{
    void M()
    {
        M();
        /* a */ M();
        /* b */ /* c */ M();
    }

    void N(int a)

    /* d */ {
        a++;

        /* e */ /* f */ }
}
// trailing
```

```csharp
class C
{
    void M()
    {
        M();
        /* a */ M();
        /* b */ /* c */ M();
    }

    void N(int a)
    /* d */ {
        a++;
    /* e */ /* f */ }
}

// trailing
```

### FMT-BLANK-019 — No blank line before the closing bracket of a collection expression or pattern

The formatter MUST remove the blank lines directly before the closing bracket of a collection expression or a list pattern, before the closing parenthesis of a parenthesized pattern, and before the closing parenthesis of the positional pattern clause of a recursive pattern — `(1, 2)` in `o is (1, 2)` and in `o is P(1, 2)`, wherever the pattern stands, for example behind `is`, in a switch expression arm, in a `case` label, behind `not`, or nested in another subpattern. The kind of the token and the node that owns it decide, never the context of that node: a closing parenthesis owned by any other node, such as the argument list of an invocation, is not named here; no requirement decides the blank lines directly before it, so they are kept, collapsed to one (FMT-BLANK-014), unless the line-break phase joins the parenthesis onto the line in front of it, as it does for a `for` header (FMT-BREAK-099) and for a tuple expression, a tuple type, and the names behind a `var` (FMT-BREAK-100), or gives a `for` header without an incrementor one line per part, where the parenthesis starts a line without a blank line in front of it (FMT-BREAK-099). The closing parenthesis of an argument list starts a line here only where a comment, a directive, or disabled text in front of it keeps it there; every other one the line-break phase has joined onto the line of the last argument, and the blank lines in front of it with it (FMT-BREAK-059). A blank line behind the opening bracket or parenthesis is kept, unless it is also directly before the closing one, as in a construct with no element such as `P(⏎⏎)` or `[⏎⏎]`, where it is removed. A region directive never stands in the leading trivia of one of these closing tokens in an input the phases receive, so this requirement never meets the blank line below one: the token is never the first token of the input, of a member, or of a using directive, and never a type's or a namespace's closing brace, so a region directive in front of it is one inside a member, which the formatter refuses (FMT-UNSUP-023). Behind another directive, FMT-BLANK-009 decides which blank lines are removed, and behind a comment that ends its line, FMT-BLANK-020.

Why: The closing token ends a construct that FMT-BREAK-022 lays out one element per line; a blank line in front of it adds height without separating two elements, as a blank line before a closing brace does (FMT-BLANK-007). The positional pattern clause is laid out like a list pattern (FMT-BREAK-022, FMT-INDENT-025), so a blank line before its `)` separates no two subpatterns either. The blank line behind the opening token is the author's, and no rule has removed it.

Example:

```csharp
class C
{
    int[] F = [
        1,
        2

    ];

    void M(object o)
    {
        if (o is [
                1,
                2

            ])
        {
        }
    }
}
```

```csharp
class C
{
    int[] F = [
                  1,
                  2
              ];

    void M(object o)
    {
        if (o is [
                     1,
                     2
                 ])
        {
        }
    }
}
```

Example — the positional pattern clause, with and without a type and in a switch expression arm:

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
    void M(object o, (int, int) t)
    {
        var a = o is P(
            1,
            2

        );
        var b = t is (
            1,
            2

        );
        var c = o switch
        {
            P(
                1,
                2

            ) => 1,
            _ => 0,
        };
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
    void M(object o, (int, int) t)
    {
        var a = o is P(
                          1,
                          2
                      );
        var b = t is (
                         1,
                         2
                     );
        var c = o switch
                {
                    P(
                         1,
                         2
                     ) => 1,
                    _ => 0,
                };
    }
}
```

Example — a construct with no element:

```csharp
class P
{
    public void Deconstruct()
    {
    }
}

class C
{
    void M(object o, int[] arr)
    {
        var a = o is P(

        );
        var b = arr is [

        ];
    }
}
```

```csharp
class P
{
    public void Deconstruct()
    {
    }
}

class C
{
    void M(object o, int[] arr)
    {
        var a = o is P(
                      );
        var b = arr is [
                       ];
    }
}
```

The closing parenthesis of an argument list is not named; where a comment keeps it on its own line, the blank line in front of it is kept:

```csharp
class C
{
    void M()
    {
        var b = N(1,
                  2 // c

                  );
    }

    bool N(int a, int b)
    {
        return true;
    }
}
```

is left unchanged.

### FMT-BLANK-020 — Behind a comment on its own line, no blank line before a brace, closing bracket, or chained keyword

When the last content in the gap before one of the following tokens is an ordinary comment on its own line, as FMT-BLANK-018 classifies it, the formatter MUST remove the blank lines between that comment and the token:

- an opening or closing brace, whatever construct it belongs to — a type, a block, an accessor list, a switch statement, an initializer of any kind, an array initializer and a nested element of one included, an anonymous object, a switch expression, a property pattern, an extension block, and the closing brace of an interpolation — other than the opening brace of a block statement that follows another statement, above which FMT-BLANK-017 decides the blank lines, comments included;
- the `else`, `catch`, `finally`, and do-statement `while` keywords;
- the closing bracket of a collection expression or a list pattern;
- the closing parenthesis of a parenthesized pattern or of the positional pattern clause of a recursive pattern.

These are the tokens FMT-BLANK-007, FMT-BLANK-008, and FMT-BLANK-019 remove a blank line directly in front of.

What stands in front of the comment on its line does not matter: a line that holds `/* a */ /* b */`, `/** d */ // c`, or the end of a multi-line comment followed by `// c` ends with an ordinary comment like a line that holds `// c` alone. The kind of the token decides, and for an opening brace whether it opens a block statement that follows another statement, never the layout of the construct: the opening brace of a complex element initializer is named whether the element stays on one line or spans several, and the closing brace of a collection initializer assigned to a member is named like that of any other collection initializer; a comment on its own line above the opening brace of one stands behind the `=` of the assignment, which the formatter refuses (FMT-UNSUP-020). The blank lines above that comment are decided by the other requirements, such as FMT-BLANK-011 for the first comment of the gap. A comment that trails the previous token on its line is not in the gap's own lines; the blank lines behind it are directly before the token (FMT-BLANK-007, FMT-BLANK-008). A comment on the token's line is FMT-BLANK-018's (`// c⏎⏎/* x */ }`: FMT-BLANK-018 removes the blank line above `/* x */`). A `///` or `/** */` comment in front of one of these tokens documents nothing, so it is an ordinary comment here (SHARED-COMMENT-001).

Why: The comment describes the token below it, or the end of the construct the token closes; a blank line between the two detaches it, as a blank line directly before the token would (FMT-BLANK-007, FMT-BLANK-008, FMT-BLANK-019). The formatter mirrors RH5024, RH5025, RH5026, and RH5027, which report such a blank line before a closing brace, an opening brace, `else`, `catch`, or `finally`, and a do-statement's `while`, whatever construct the brace belongs to; one set of tokens for the blank line directly in front of them and behind a comment keeps the formatter's output free of their reports. The set is decided by syntax alone, because a layout that the line-break phase changes later cannot decide a blank line the blank-line phase writes.

Example — before a closing bracket, the opening brace of an object initializer, and a closing brace; the blank line between two comments stays, and FMT-BLANK-011 puts one above the first comment of each gap:

```csharp
class C
{
    int[] F = [
        1
        // end of list

    ];

    void M(int a)
    {
        var p = new P
        // initializer

        {
            X = 1
        };
        a++;
        // c

        // d

    }
}
```

```csharp
class C
{
    int[] F = [
                  1

                  // end of list
              ];

    void M(int a)
    {
        var p = new P

                // initializer
                {
                    X = 1
                };

        a++;

        // c

        // d
    }
}
```

Before the first statement of a block, which is not a block statement that follows a statement:

```csharp
class C
{
    void M()
    {
        // c

        {
            B();
        }
    }
}
```

```csharp
class C
{
    void M()
    {
        // c
        {
            B();
        }
    }
}
```

Behind two comments on a line of their own, and behind a comment above the opening brace of a complex element initializer that stays on one line:

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var d = new Dictionary<int, int>
                {
                    { 1, 2 },

                    // e

                    { 3, 4 }
                };
        a++;

        /* a */ /* b */

    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var d = new Dictionary<int, int>
                {
                    { 1, 2 },

                    // e
                    { 3, 4 }
                };

        a++;

        /* a */ /* b */
    }
}
```

Behind a comment on its own line in front of the braces of an array initializer, a nested element of one, an extension block, a property pattern, and a collection initializer assigned to a member, in front of the closing brace of an interpolation, and in front of `else`, `catch`, `finally`, and a do-statement's `while`. FMT-BLANK-011 puts a blank line above each comment, as above any other comment that starts its own line:

```csharp
using System.Collections.Generic;

static class E
{
    extension(int i)
    // g

    {
        public int D => i;
        // h

    }
}

class P
{
    public List<int> L { get; } = new();
}

class C
{
    int[] G =
    {
        1
        // d

    };

    int[,] H =
    {
        { 1 },
        // e

        { 2 }
    };

    void M(object o, int a)
    {
        int[] g;
        g = new int[]
            // c

            {
                1,
                2
                // d

            };

        if (o is C
            // e

            { })
        {
        }

        var p = new P
                {
                    L =
                    {
                        1
                        // d

                    }
                };

        var s = $$"""
            {{
                a
                // f

            }}
            """;

        if (a > 0)
        {
            a++;
        }
        // c

        else
        {
            a--;
        }

        try
        {
            a++;
        }
        // t

        catch
        {
        }
        // u

        finally
        {
        }

        do
        {
            a++;
        }
        // f

        while (a > 0);
    }
}
```

```csharp
using System.Collections.Generic;

static class E
{
    extension(int i)

    // g
    {
        public int D => i;

        // h
    }
}

class P
{
    public List<int> L { get; } = new();
}

class C
{
    int[] G = {
                  1

                  // d
              };
    int[,] H = {
                   { 1 },

                   // e
                   { 2 }
               };

    void M(object o, int a)
    {
        int[] g;
        g = new int[]

            // c
            {
                1,
                2

                // d
            };

        if (o is C

            // e
            { })
        {
        }

        var p = new P
                {
                    L = {
                            1

                            // d
                        }
                };

        var s = $$"""
                  {{
                      a

                      // f
                  }}
                  """;

        if (a > 0)
        {
            a++;
        }

        // c
        else
        {
            a--;
        }

        try
        {
            a++;
        }

        // t
        catch
        {
        }

        // u
        finally
        {
        }

        do
        {
            a++;
        }

        // f
        while (a > 0);
    }
}
```

Behind a comment that trails the previous token, the blank line is directly before the token:

```csharp
class C
{
    void M(int a)
    {
        a++; // c

    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; // c
    }
}
```

Before the opening brace of a block statement that follows a statement, FMT-BLANK-017 decides, and the author's blank line behind the comment is kept:

```csharp
class C
{
    void M()
    {
        A();

        // c

        {
            B();
        }
    }
}
```

is left unchanged.

### FMT-BLANK-021 — Two members are separated by a blank line

The formatter MUST insert one blank line between two members that follow each other in one of the member lists FMT-BREAK-007 names — of the compilation unit, a namespace or a file-scoped namespace, a type body, or the body of an extension block — when the gap between them holds no blank line. An existing blank line MUST be kept, not doubled. A member is every declaration such a list holds: a field, an event, a property, an indexer, a method, a constructor, a finalizer, an operator, a conversion operator, a type declaration of any kind, a delegate, an extension block, and a namespace. Two pairs are excepted: between two declarations of one field group, FMT-BLANK-022 decides, and between two top-level statements, the statement requirements decide; the declaration behind the last top-level statement — a type, a delegate, or a namespace — gets the blank line. The members of an enum are not members of such a list, and this requirement inserts no blank line between them.

The blank line goes directly above the second member's first line: above the first comment of the gap that stands on its own line, where FMT-BLANK-011 puts one as well; above an ordinary comment glued to the member's first token (FMT-BLANK-018); otherwise directly above the member's first token, its attribute lists included. A comment that trails the first member stays on that member's line, and the blank line goes behind it. In a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where it goes, and in which gaps more than one goes or none. Every member starts its own line before this phase runs (FMT-BREAK-007), so the phase adds only the blank line.

This requirement decides only the gap between two members of one list. The gap in front of a list's first member is FMT-BLANK-007's behind an opening brace, FMT-BLANK-023's behind a using block, FMT-BLANK-024's behind the head of a file-scoped namespace, FMT-BLANK-027's behind a file attribute list, and FMT-BLANK-028's behind an extern alias directive.

Why: A member is a unit of its own — a field, a method, a type — and a blank line between two of them shows where one ends and the next begins. The maintainer decided this for every two members of a type, a nested type included, and for every two type declarations, nested or not, and decided that a namespace is separated like a type and that the declaration behind the top-level statements is separated from them; the field groups of FMT-BLANK-022 are the one exception the maintainer made. No analyzer rule reports the missing blank line: the formatter does more than the analyzers here.

Example — members of a type, a nested type, a delegate, and types in a namespace; the members of the enum stay as they are:

```csharp
namespace N
{
    class A
    {
        int _a;
        public int P { get; }
        void M()
        {
        }
        class Nested
        {
        }
        delegate void D();
    }
    class B
    {
    }
    enum E
    {
        X,
        Y
    }
}
```

```csharp
namespace N
{
    class A
    {
        int _a;

        public int P { get; }

        void M()
        {
        }

        class Nested;

        delegate void D();
    }

    class B;

    enum E
    {
        X,
        Y
    }
}
```

Example — the blank line goes behind a comment that trails the first member, above a comment on its own line, and above a comment glued to the second member; an existing blank line is kept, not doubled:

```csharp
class C
{
    void M()
    {
    } // m
    void N()
    {
    }
    // about O
    void O()
    {
    }
    /* p */ void P()
    {
    }

    void Q()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    } // m

    void N()
    {
    }

    // about O
    void O()
    {
    }

    /* p */ void P()
    {
    }

    void Q()
    {
    }
}
```

Example — the members of an interface, an extension block, a static class, and a record struct:

```csharp
interface I
{
    void M();
    void N();
}
static class E
{
    extension(int i)
    {
        public int A => i;
        public int B => i;
    }
    public static int C => 1;
}
record struct R(int X)
{
    public int Y => X;
    public int Z => X;
}
```

```csharp
interface I
{
    void M();

    void N();
}

static class E
{
    extension(int i)
    {
        public int A => i;

        public int B => i;
    }

    public static int C => 1;
}

record struct R(int X)
{
    public int Y => X;

    public int Z => X;
}
```

Example — namespaces, and a type declaration behind the top-level statements:

```csharp
namespace A
{
    class C
    {
    }
    namespace B
    {
        class D
        {
        }
    }
}
namespace E
{
    class F
    {
    }
}
```

```csharp
namespace A
{
    class C;

    namespace B
    {
        class D;
    }
}

namespace E
{
    class F;
}
```

```csharp
using System;

Console.WriteLine(new P(1));
record P(int X);
```

```csharp
using System;

Console.WriteLine(new P(1));

record P(int X);
```

### FMT-BLANK-022 — Two fields of one group are not separated by a blank line

The formatter MUST NOT insert a blank line between two declarations of one field group that follow each other in the member list of a type, other than the one above a comment in front of the second declaration that this requirement names below. The group of a declaration is decided by its kind and its accessibility, and by nothing else: two declarations of the same kind and the same accessibility are of one group. There are five kinds, which the declaration and its `const` and `static` modifiers decide: constants (a field declaration with `const`), static fields (a field declaration with `static`), instance fields (every other field declaration, a fixed-size buffer included), instance field-like events (an event declared without accessors, `event EventHandler E;`, without `static`), and static field-like events (with `static`). The accessibility is the one SHARED-ORDACC-001 and SHARED-ORDACC-002 state: one of the six C# has, whatever the order of its two modifiers, and for a declaration without an accessibility modifier the one C# gives it. Every other modifier, such as `readonly`, `volatile`, `new`, or `required`, attribute lists, and the number of lines a declaration spans start no group. Two declarations of different groups, and a field or field-like event next to any other member, are separated by FMT-BLANK-021. A group is a property of the two neighbouring declarations only: the formatter moves no declaration, so a kind whose accessibilities alternate gets a blank line at each change. The fields FMT-STRUCT-021 makes of one declaration have its modifiers, so they are of one group.

The declarations this requirement reads are those of the member list after the structural phase has split the field declarations with several declarators (FMT-STRUCT-021), never the declaration the author wrote. A comment in front of a declaration that is split stays in front of its first field (FMT-STRUCT-022), so it is in front of that field only: the later fields have no comment in front of them, and the gap behind the last of them is read as a gap behind a field without one. The comment in front of the split declaration is therefore no reason to keep the author's blank lines in that gap: when the next declaration is of the same group, the next paragraph decides that gap as it decides any gap behind a field without a comment in front of it, and when it is of another group, or is another member, FMT-BLANK-021 keeps one. A declaration that keeps its documentation comment and is not split (FMT-STRUCT-030) is one declaration with a comment in front of it, so the author's blank line behind it is kept.

Between two declarations of one group, the formatter MUST remove the blank lines when neither declaration has a comment in front of its first token — a documentation comment or an ordinary one, on its own line or glued to the token (FMT-BLANK-018) — and the gap holds no preprocessor directive and no disabled text. A comment that trails the first declaration stays on its line and keeps no blank line. Where a comment stands in front of the second declaration and the gap holds no directive and no disabled text, the formatter MUST ensure one blank line above the first comment of the gap: FMT-BLANK-011 puts it above a comment on its own line, and this requirement above an ordinary comment glued to the declaration's first token, which starts the declaration's line. Where a comment stands in front of the first declaration and none in front of the second, the author's blank lines between them are kept, collapsed to one (FMT-BLANK-014), and none is inserted. In a gap that holds a directive or disabled text, this requirement inserts and removes none: the author's blank lines are kept, apart from those the region rules require (FMT-BLANK-013) and the collapse of runs (FMT-BLANK-014), and FMT-BLANK-026 inserts none there either.

Why: The maintainer decided that fields which follow each other form one block — the state of the type, read together — so the blank line that separates two members (FMT-BLANK-021) does not separate them, and a blank line between two undocumented fields is removed. The maintainer also decided which fields form one block: constants, static fields, and instance fields are the groups kept apart, and field-like events are grouped the same way, the static ones apart from the others. The maintainer decided that a change of accessibility splits every one of these kinds as well, so the fields other code can reach are set apart from the type's own state; whether a field is read-only does not split them, because splitting by both would leave many groups of a single field. The accessibility is counted as the ordering rules count it: RH7110 gives each of the six its own place in the order, so each place becomes one block per kind, where the declarations of that kind stand together, and `int _b;` and `private int _c;` are equally private. A comment in front of a declaration introduces it: a documentation comment makes RH8303 ask for a blank line in front of it, an ordinary comment on its own line makes RH5020 ask for one (FMT-BLANK-011), and a comment glued to the declaration starts its line and reads the same way, which RH5020 reports too. The blank line behind a declaration with a comment in front of it ends what the comment describes, so it is the author's to keep. A directive groups the code the author put behind it, so the blank lines around it stay the author's, as they do in front of a directive elsewhere (FMT-BLANK-009). The maintainer decided that the fields of a split declaration are read as written after the split: the comment introduced the declaration, which is now its first field, and the fields behind it are fields like any other, so the blank-line phase needs no record of which fields a split created.

Example — the five kinds, each split by accessibility; `readonly` and `volatile` start no group:

```csharp
using System;

class C
{
    public const int A = 1;
    private const int B = 2;
    private const int D = 3;
    public static int s_a;
    private static readonly int s_b = 1;
    private static int s_c;
    public int _c;
    private readonly int _d;
    private volatile int _e;
    public event EventHandler E1;
    private event EventHandler E2;
    private event EventHandler E3;
    public static event EventHandler S1;
    private static event EventHandler S2;
}
```

```csharp
using System;

class C
{
    public const int A = 1;

    private const int B = 2;
    private const int D = 3;

    public static int s_a;

    private static readonly int s_b = 1;
    private static int s_c;

    public int _c;

    private readonly int _d;
    private volatile int _e;

    public event EventHandler E1;

    private event EventHandler E2;
    private event EventHandler E3;

    public static event EventHandler S1;

    private static event EventHandler S2;
}
```

Example — each of the six accessibilities is a group of its own; `protected internal` and `internal protected` state the same one:

```csharp
class C
{
    public int A;
    internal int B;
    protected internal int D;
    internal protected int E;
    protected int F;
    private protected int G;
    private int _h;
}
```

```csharp
class C
{
    public int A;

    internal int B;

    protected internal int D;
    internal protected int E;

    protected int F;

    private protected int G;

    private int _h;
}
```

Example — a field without an accessibility modifier is private in a class and public in an interface:

```csharp
class C
{
    public int A;
    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;
    private static int _u;
}
```

```csharp
class C
{
    public int A;

    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;

    private static int _u;
}
```

Example — the blank lines between undocumented fields are removed, also behind a trailing comment; a field behind a documentation comment, an ordinary comment, or a glued comment gets the blank line above the comment, and the blank line the author wrote behind such a field is kept; the fields a split creates are not separated:

```csharp
class C
{
    private int _a;

    private int _b; // b

    private int _c;
    /// <summary>D</summary>
    private int _d;

    private int _e;
    // f
    private int _f;

    private int _g;
    /* h */ private int _h;
    private int _i, _j;
}
```

```csharp
class C
{
    private int _a;
    private int _b; // b
    private int _c;

    /// <summary>
    /// D
    /// </summary>
    private int _d;

    private int _e;

    // f
    private int _f;

    private int _g;

    /* h */ private int _h;
    private int _i;
    private int _j;
}
```

Example — the fields of a split declaration with a comment in front of it are read as written after the split: the author's blank line behind the last of them is removed when the next field is of the same group, and kept when it is of another group, here because of its accessibility or because it is static:

```csharp
class C
{
    // The coordinates
    private int _x, _y;

    private int _first;
}
```

```csharp
class C
{
    // The coordinates
    private int _x;
    private int _y;
    private int _first;
}
```

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private int _first;
}
```

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private int _first;
}
```

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private static int s_first;
}
```

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private static int s_first;
}
```

Example — a field that spans several lines, and a field with an attribute list, is a field like any other:

```csharp
class C
{
    private int[] _a = new[]
                       {
                           1,
                           2
                       };

    [System.NonSerialized]
    private int _b;
}
```

```csharp
class C
{
    private int[] _a = new[]
                       {
                           1,
                           2
                       };
    [System.NonSerialized]
    private int _b;
}
```

Example — an event declared like a field is of another group than the fields around it:

```csharp
using System;

class C
{
    private int _a;
    public event EventHandler E;
    private int _b;
}
```

```csharp
using System;

class C
{
    private int _a;

    public event EventHandler E;

    private int _b;
}
```

Example — a directive in the gap between two fields of one group keeps the author's blank line, and none is inserted behind `#endif`:

```csharp
class C
{
    private int _a;

#if DEBUG
    private int _b;
#endif
    private int _c;
}
```

is left unchanged.

Example — the other side: the same kind of gap between two fields of different accessibility is a gap between two groups, so FMT-BLANK-021 separates them, also behind a field with a comment in front of it, and FMT-BLANK-026 decides where the blank line goes around a directive:

```csharp
class C
{
    // about A
    public int A;
    private int _b;
#if !NEVER
    public int D;
#endif
    private int _e;
#pragma warning disable CS0169
    public int F;
}
```

```csharp
class C
{
    // about A
    public int A;

    private int _b;

#if !NEVER
    public int D;
#endif

    private int _e;

#pragma warning disable CS0169
    public int F;
}
```

### FMT-BLANK-023 — The using block is followed by a blank line

The formatter MUST insert one blank line behind the last using directive of a compilation unit, a namespace, or a file-scoped namespace when another element of the same scope follows it — a member, a top-level statement included, or a file attribute list — and the gap between them holds no blank line. An existing blank line MUST be kept, not doubled. The blank line goes where FMT-BLANK-021 puts the blank line in front of a member, and in a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where, and in which gaps more than one goes or none. Behind the last using directive of a namespace with a body, its closing brace may follow, in front of which FMT-BLANK-007 removes every blank line; at the end of the file, nothing follows.

Why: The using directives are the header of the file or the namespace; the maintainer decided that a blank line separates them from the code they serve. The blank lines between two using directives are the using phase's (FMT-USING, SHARED-USING-011); this requirement decides only the gap behind the block. The element behind the block starts its own line before this phase runs (FMT-BREAK-064), so the phase adds only the blank line.

Example:

```csharp
using System;
namespace N
{
    using System.Text;
    class C
    {
        StringBuilder _b;
    }
}
```

```csharp
using System;

namespace N
{
    using System.Text;

    class C
    {
        StringBuilder _b;
    }
}
```

Example — a top-level statement behind the block:

```csharp
using System;
Console.WriteLine();
```

```csharp
using System;

Console.WriteLine();
```

### FMT-BLANK-024 — The head of a file-scoped namespace is followed by a blank line

The formatter MUST insert one blank line between the `;` that ends the head of a file-scoped namespace and the element behind it — an extern alias directive, a using directive, or a member — when the gap between them holds no blank line. An existing blank line MUST be kept, not doubled. The blank line goes where FMT-BLANK-021 puts the blank line in front of a member, and in a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where, and in which gaps more than one goes or none.

Why: The head of a file-scoped namespace names the namespace of the whole file; the maintainer decided that a blank line sets it apart from the code it covers. A namespace with a body has its opening brace there instead, behind which FMT-BLANK-007 removes every blank line. The element behind the head starts its own line before this phase runs (FMT-BREAK-064), so the phase adds only the blank line.

Example — the blank line behind the head, and the one behind the using block (FMT-BLANK-023):

```csharp
namespace N;
using System;
class C
{
    int _a;
}
```

```csharp
namespace N;

using System;

class C
{
    int _a;
}
```

### FMT-BLANK-025 — A switch section behind a section that ends with a closing brace is preceded by a blank line

The formatter MUST insert one blank line before a switch section when the last statement of the section in front of it ends with a closing brace `}` — a block, as in a braced section, or any other statement whose last token is `}` — and the gap between the two sections holds no blank line. An existing blank line MUST be kept, not doubled. The section in front ends with its last statement: a section whose block is followed by a `break` ends in `break`, and FMT-BLANK-004 gives it the blank line; a section that ends in any other statement, such as `return` or `throw`, gets none. The blank line goes where FMT-BLANK-021 puts the blank line in front of a member, and in a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where, and in which gaps more than one goes or none.

Why: A closing brace ends a visual block, and the blank line marks where the next unit starts, as SHARED-BLANK-003 asks for between two statements. A directive in the gap does not take the place of the blank line: the maintainer decided that a section behind a closing brace is separated as a member is (FMT-BLANK-026). A braced section whose `break` stands inside its block ends with the block's brace; without the blank line, it would read differently from the same section with its `break` behind the block, which FMT-BLANK-004 separates. The maintainer decided it; no analyzer rule asks for it.

Example — the sections that end with a block's brace, and the section that ends in `break` behind its block, are separated; the switch-case brace phase braces the last unbraced section too:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }
            case 2:
                {
                    M(3);
                }
                break;
            case 3:
                {
                    return;
                }
            case 4:
                return;
            default:
                {
                    M(3);

                    break;
                }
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
            case 1:
                {
                    M(2);

                    break;
                }

            case 2:
                {
                    M(3);
                }
                break;

            case 3:
                {
                    return;
                }

            case 4:
                {
                    return;
                }

            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
```

Example — sections that end in `return` get no blank line:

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
                return 2;
            default:
                return 0;
        }
    }
}
```

is left unchanged.

### FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards

When FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-027, or FMT-BLANK-028 asks for a blank line in a gap that holds a preprocessor directive or disabled text, the formatter MUST insert it at the separation points of the gap, as stated below, unless the gap holds text the parser skips; FMT-BLANK-006 and FMT-BLANK-016 do not apply to these gaps. A directive that is neither a conditional directive nor a region directive is of one of two kinds:

- A **restoring directive** is `#pragma warning restore`, `#nullable restore`, or `#line default`, whatever stands behind these words on its line. This list is complete.
- A **switching directive** is every other one, such as `#pragma warning disable`, `#pragma checksum`, `#nullable enable`, `#nullable disable`, `#line hidden`, `#line 200`, `#warning`, or `#error`.

The directive's own words decide its kind, never another directive of the file: `#nullable enable` behind a `#nullable disable` is a switching directive.

Only active directives count. A directive inside code the build does not compile, a nested conditional directive included, is part of the disabled text around it: it is neither a restoring nor a switching directive nor the `#if` or `#endif` of a group, and no blank line is inserted next to it. A conditional group is **whole** in the gap when its `#if` and its `#endif` both stand there, whatever stands between them.

The lines of the gap are read from the code in front of it to the code behind it, blank lines aside:

- A line **ends** what stands above it when it is the last line of the code in front — the first member, the last extern alias directive, using directive, or file attribute list of its block, the head of the namespace, or the section in front —, an `#endif`, or a restoring directive that does not stand below a comment, as stated below. A switching directive ends what stands above it only when the line directly below it is a comment on its own line or an `#if`.
- A line **starts** what stands below it when it is an `#if`, a comment on its own line, a switching directive, or the first line of the code behind, which includes every comment on the line of its first token.
- A **separation point** lies between a line that ends and the line that starts directly below it.

So the blank line goes in front of a switching directive and behind a restoring one, and none goes between two directives of one kind or between a switching directive and a restoring one directly below it. No separation point lies directly behind an `#if`, `#elif`, or `#else`, directly in front of an `#elif`, `#else`, or `#endif`, or next to disabled text: a conditional directive stays on the line next to the code it guards, whether the build compiles that code or not. None lies between an `#endif` and a restoring directive directly below it either: both end what stands above them. A region directive neither ends nor starts: FMT-BLANK-013 frames it with blank lines of its own.

**Below a comment.** A comment on its own line starts everything below it, and keeps the directives below it together. A restoring directive below a comment on its own line, with no `#endif` between the two, therefore ends what stands above it only when the line directly below it is a comment on its own line or an `#if`, as a switching directive does. The directives between the two, a region directive or an `#if` included, change nothing about that. An `#endif` between the two closes a group, and a restoring directive below it ends what stands above it as elsewhere.

Which separation points get the blank line depends on the gap:

- In the gap between two members (FMT-BLANK-021) and in front of a switch section (FMT-BLANK-025), the formatter MUST insert one blank line at every separation point that holds none. A whole conditional group is so separated from the code on both of its sides, as a member is.
- Behind a block of the header — the using block (FMT-BLANK-023), the file attribute lists (FMT-BLANK-027), or the extern alias directives (FMT-BLANK-028) —, it MUST insert one at every separation point that holds none and has no `#endif` of the gap below it: a conditional group at the end of the block stays with the block in one piece, whatever the group holds, and so does everything in front of the group, a comment below a directive included. The blank line above a comment that stands on its own line directly behind the last directive or list of the block is not one of these: FMT-BLANK-011 asks for it, and it is inserted in front of a group as well.
- Behind the head of a file-scoped namespace (FMT-BLANK-024), it MUST insert one at every separation point that holds none and has no `#if` of a whole conditional group above it: the group stays with the code behind it in one piece, and so does everything below the group, a comment below a directive included.

**Text the parser skips.** When the gap holds text the parser skips — tokens it has no use for, which the syntax tree keeps as trivia —, wherever in the gap that text stands, the formatter MUST NOT insert any blank line there that FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-027, or FMT-BLANK-028 asks for, nor a line break in its place. The same holds for the blank line above a comment on its own line that FMT-BLANK-011 asks for, in every gap in front of a member, a header element, or a switch section, also where none of those requirements asks for a blank line, as between two file attribute lists or two extern alias directives; the gap between two using directives is not one of these gaps. It holds whether the comment stands above or below the skipped text, whatever else stands on the line of that text, and also when the gap already holds a blank line elsewhere. The blank lines that frame a region directive (FMT-BLANK-013) are not among those withheld. The skipped text decides, not a compiler error or a directive next to it. Text on the line of a directive, such as the `foo` of `#pragma foo`, text inside a comment, and disabled text belong to the directive, the comment, or the disabled text; they are not text the parser skips.

A blank line the author wrote at a separation point is kept, not doubled. One the author wrote elsewhere in the gap is kept as well, but does not stand in for the blank line of a separation point; the other requirements, such as FMT-BLANK-009, FMT-BLANK-010, FMT-BLANK-011, FMT-BLANK-013, and FMT-BLANK-014, decide it. Where none of FMT-BLANK-021 to FMT-BLANK-025, FMT-BLANK-027, and FMT-BLANK-028 asks for a blank line — between two declarations of one field group (FMT-BLANK-022), between two using directives, two file attribute lists, or two extern alias directives, or in front of a section behind one that ends in `return` or in a `break` outside a block — this requirement inserts none, in front of a directive or behind it.

Why: The maintainer decided where the blank line goes when a conditional directive stands in front of a member: in front of the `#if`, none between the `#if` and the member it guards, and one behind the `#endif`; the same for switch sections; and a conditional group at the end of the using block stays with the block, with the blank line behind its `#endif`. An `#if` opens the group of the code behind it and an `#endif` closes the group of the code in front of it, so each stays on the side of its code, and the blank line goes between the groups. The formatter does not read disabled text, so a group whose code the build does not compile is separated by its directives alone, as a member of its own. The maintainer decided that the other directives read the same way in all these gaps: one that switches something for the code below stays with that code, as an `#if` does, and one that restores it stays with the code above, as an `#endif` does, so a pair visibly encloses the code it is about. The directive's own words decide, so the layout of a gap never depends on a directive elsewhere in the file; a `#warning` or `#error` is normally written above the code it is about. A comment behind a switching directive introduces the code below it and gets its blank line, as the maintainer had decided before, and the blank line in front of the directive keeps the directive from sticking to the code above. A comment above such directives introduces them and the code together, and a blank line below a directive would cut a documentation comment off from its member; the maintainer decided that the comment keeps all of them together, down to the next comment, `#if`, or `#endif`. Next to a whole conditional group at the end of the using block or behind the head of a file-scoped namespace, the maintainer decided that the directives stay with the group, so it stays in one piece with the using block or the code it belongs to. The maintainer decided the same for a group behind the file attribute lists and behind the extern alias directives: a list or a directive inside an `#if` is part of its block, and separated from it, the layout would change with the build that is formatted. A group behind the extern alias directives that holds a using directive stays with them as well, because the formatter does not read what the group holds. Apart from such a group, the same lines read the same in all these gaps, also with a comment above a directive and another one below it. The statement rules keep their own placement (FMT-BLANK-006, FMT-BLANK-016). Text the parser skips belongs neither to the code in front of the gap nor to the code behind it, so nothing says on which side of it a blank line goes, and the code behind can stand on its line, so that inserting one there would take two passes. The compiler nearly always reports an error about such text, and the formatter then returns the file unchanged (FMT-PIPE-005); what is left, such as text below a directive the compiler warns about, is rare, and the gap is left as written there. That includes the blank line above a comment: one check on the skipped text answers for the whole gap, instead of a placement of its own for a comment next to such text. RH5020 and RH8303 can therefore report a comment that the formatter leaves in such a gap (SHARED-DIAG-010). The gap between two using directives is laid out by the using rules, which accept the blank line above a comment there (SHARED-USING-011), so it is not part of this refusal.

Example — a conditional group at the end of the using block stays with it; the fields of one group get no blank line around the directives; an `#if` in front of a member gets the blank line in front of it, and the member behind an `#endif` gets one behind it:

```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif
namespace N;
class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    private int _c;
    void M()
    {
    }
#if !NET
    void N()
    {
    }
#endif
    void O()
    {
    }
}
```

```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif

namespace N;

class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    private int _c;

    void M()
    {
    }

#if !NET
    void N()
    {
    }
#endif

    void O()
    {
    }
}
```

Example — a whole conditional group whose code the build does not compile is separated on both sides; a comment behind an `#if` stays with it, and a comment behind an `#endif` gets the blank line above it:

```csharp
class C
{
    void M()
    {
    }
#if NEVER
    void N()
    {
    }
#endif
    void O()
    {
    }
#if !NEVER
    // about P
    void P()
    {
    }
#endif
    // about Q
    void Q()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#if NEVER
    void N()
    {
    }
#endif

    void O()
    {
    }

#if !NEVER
    // about P
    void P()
    {
    }
#endif

    // about Q
    void Q()
    {
    }
}
```

Example — between two members, a switching directive gets the blank line in front of it, a restoring one behind it, and a restoring directive directly above a switching one gets it between the two; directives of one kind stay together:

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#pragma warning restore CA1801
#pragma warning restore CA1822
    void O()
    {
    }
#pragma warning restore CA1822
#pragma warning disable CA1801
    void P()
    {
    }
#pragma warning disable CA1822
#pragma warning restore CA1801
    void Q()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#pragma warning restore CA1801
#pragma warning restore CA1822

    void O()
    {
    }
#pragma warning restore CA1822

#pragma warning disable CA1801
    void P()
    {
    }

#pragma warning disable CA1822
#pragma warning restore CA1801

    void Q()
    {
    }
}
```

Example — the same behind the using block and behind the head of a file-scoped namespace, in front of a switching directive and behind a restoring one:

```csharp
using System;
#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130
class C
{
    Action _a;
}
```

```csharp
using System;

#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130

class C
{
    Action _a;
}
```

```csharp
using System;
#nullable restore
namespace N;
#nullable enable
class C
{
    Action _a;
}
```

```csharp
using System;
#nullable restore

namespace N;

#nullable enable
class C
{
    Action _a;
}
```

Example — the same in front of a switch section behind a section that ends with a closing brace; the section behind a `break` without braces gets no blank line next to the directive (FMT-BLANK-006):

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162
            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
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
            case 1:
                {
                    break;
                }

#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162

            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
    }
}
```

Example — the directive's own words decide: `#nullable enable` behind a `#nullable disable`, `#line hidden`, and `#warning` are switching directives, `#nullable restore` and `#line default` are restoring ones:

```csharp
class C
{
    void M()
    {
    }
#nullable disable
    void N()
    {
    }
#nullable enable
    void O()
    {
    }
#nullable restore
    void P()
    {
    }
#line 200 "Other.cs"
    void Q()
    {
    }
#line hidden
    void R()
    {
    }
#line default
    void S()
    {
    }
#warning T is slow
    void T()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#nullable disable
    void N()
    {
    }

#nullable enable
    void O()
    {
    }
#nullable restore

    void P()
    {
    }

#line 200 "Other.cs"
    void Q()
    {
    }

#line hidden
    void R()
    {
    }
#line default

    void S()
    {
    }

#warning T is slow
    void T()
    {
    }
}
```

Example — a comment on its own line or an `#if` directly below a switching directive: a blank line on both sides of the directive; below a restoring directive, only the one between the two; a comment glued to the member's first token changes nothing:

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    // about N
    void N()
    {
    }
#pragma warning disable CA1822
    /// <summary>
    /// About O
    /// </summary>
    void O()
    {
    }
#pragma warning disable CA1822
#if !NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822
    // about Q
    void Q()
    {
    }
#pragma warning disable CA1822
    /* r */ void R()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822

    // about N
    void N()
    {
    }

#pragma warning disable CA1822

    /// <summary>
    /// About O
    /// </summary>
    void O()
    {
    }

#pragma warning disable CA1822

#if !NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822

    // about Q
    void Q()
    {
    }

#pragma warning disable CA1822
    /* r */ void R()
    {
    }
}
```

Example — a comment on its own line above a directive, with nothing but the directive between it and the member: the only blank line goes above the comment, whichever kind the directive is; a second comment behind the directive gets its own:

```csharp
class C
{
    void M()
    {
    }
    /// <summary>
    /// About N
    /// </summary>
#pragma warning restore CA1822
    void N()
    {
    }
    // about O
#pragma warning disable CA1822
    void O()
    {
    }
    // about the pragma
#pragma warning restore CA1822
    // about P
    void P()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

    /// <summary>
    /// About N
    /// </summary>
#pragma warning restore CA1822
    void N()
    {
    }

    // about O
#pragma warning disable CA1822
    void O()
    {
    }

    // about the pragma
#pragma warning restore CA1822

    // about P
    void P()
    {
    }
}
```

Example — a comment on its own line keeps every directive below it together, up to the next comment: no blank line between a restoring directive and a switching one there, also below a documentation comment and across a region directive, which keeps its own blank lines:

```csharp
class C
{
    void M()
    {
    }
    // about N
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
    /// <summary>
    /// About O
    /// </summary>
#pragma warning restore CA1801
#pragma warning disable CA1822
    void O()
    {
    }
    // about the directives
#pragma warning restore CA1822
#pragma warning disable CA1801
    // about P
    void P()
    {
    }
    // about the region
    #region R
#pragma warning restore CA1801
#pragma warning disable CA1822
    void Q()
    {
    }
    #endregion
}
```

```csharp
class C
{
    void M()
    {
    }

    // about N
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }

    /// <summary>
    /// About O
    /// </summary>
#pragma warning restore CA1801
#pragma warning disable CA1822
    void O()
    {
    }

    // about the directives
#pragma warning restore CA1822
#pragma warning disable CA1801

    // about P
    void P()
    {
    }

    // about the region

    #region R

#pragma warning restore CA1801
#pragma warning disable CA1822
    void Q()
    {
    }

    #endregion // R
}
```

Example — the same across an `#if`: a restoring directive behind it still stands below the comment. An `#if` directly below a directive gets its blank line, and behind an `#endif` a restoring directive is placed as without the comment:

```csharp
class C
{
    void M()
    {
    }
    // about N
#if !NEVER
#pragma warning restore CA1822
    void N()
    {
    }
#endif
    // about the pragma
#pragma warning disable CA1822
#if !NEVER
#pragma warning restore CA1801
    void O()
    {
    }
#endif
    // about the group
#if NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822
    void Q()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

    // about N
#if !NEVER
#pragma warning restore CA1822
    void N()
    {
    }
#endif

    // about the pragma
#pragma warning disable CA1822

#if !NEVER
#pragma warning restore CA1801
    void O()
    {
    }
#endif

    // about the group
#if NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822

    void Q()
    {
    }
}
```

Example — the same behind the using block and behind the head of a file-scoped namespace:

```csharp
using System;
// about N
#pragma warning restore CS0105
#pragma warning disable IDE0130
namespace N;
// about C
#pragma warning restore IDE0130
#pragma warning disable CS0169
class C
{
    Action _a;
}
```

```csharp
using System;

// about N
#pragma warning restore CS0105
#pragma warning disable IDE0130
namespace N;

// about C
#pragma warning restore IDE0130
#pragma warning disable CS0169
class C
{
    Action _a;
}
```

Example — the same in front of a switch section:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
            // about 2
#pragma warning restore CS0162
#pragma warning disable CS0164
            case 2:
                {
                    break;
                }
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
            case 1:
                {
                    break;
                }

            // about 2
#pragma warning restore CS0162
#pragma warning disable CS0164
            case 2:
                {
                    break;
                }
        }
    }
}
```

Example — behind an `#endif`, a restoring directive stays with the group above it, and a switching one is separated from it; a comment above the `#endif` belongs to the group, not to the directive behind it:

```csharp
class C
{
    void M()
    {
    }
#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822
    void O()
    {
    }
#if !NEVER
    void P()
    {
    }
#endif
#pragma warning disable CA1822
    void Q()
    {
    }
#if !NEVER
    void R()
    {
    }

    // end of the group
#endif
#pragma warning restore CA1822
    void S()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822

    void O()
    {
    }

#if !NEVER
    void P()
    {
    }
#endif

#pragma warning disable CA1822
    void Q()
    {
    }

#if !NEVER
    void R()
    {
    }

    // end of the group
#endif
#pragma warning restore CA1822

    void S()
    {
    }
}
```

Example — behind an `#if`, a switching directive stays with the member the `#if` guards, and a restoring one gets the blank line behind it:

```csharp
class C
{
    void M()
    {
    }
#if !NEVER
#pragma warning disable CA1822
    void N()
    {
    }
#endif
#if !NEVER
#pragma warning restore CA1822
    void O()
    {
    }
#endif
}
```

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
#pragma warning disable CA1822
    void N()
    {
    }
#endif

#if !NEVER
#pragma warning restore CA1822

    void O()
    {
    }
#endif
}
```

Example — a blank line the author wrote is kept, and one on the other side of the directive does not stand in for the missing one:

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning disable CA1801

    void O()
    {
    }

#pragma warning restore CA1801
    void P()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }

#pragma warning disable CA1801

    void O()
    {
    }

#pragma warning restore CA1801

    void P()
    {
    }
}
```

Example — a region directive between the directive and the member keeps its own blank lines, and the directive gets its blank line as elsewhere:

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    #region R
    void N()
    {
    }
    #endregion
#pragma warning restore CA1822
    void O()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822

    #region R

    void N()
    {
    }

    #endregion // R

#pragma warning restore CA1822

    void O()
    {
    }
}
```

Example — two fields of one group get no blank line around a directive (FMT-BLANK-022):

```csharp
class C
{
    private int _a;
#pragma warning disable CS0169
    private int _b;
#pragma warning restore CS0169
    private int _c;
}
```

is left unchanged.

Example — switch sections behind a section that ends with a closing brace:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#if NEVER
            case 2:
                {
                    break;
                }
#endif
            case 3:
                {
                    break;
                }
#if !NEVER
            case 4:
                {
                    break;
                }
#endif
            default:
                {
                    break;
                }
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
            case 1:
                {
                    break;
                }

#if NEVER
            case 2:
                {
                    break;
                }
#endif

            case 3:
                {
                    break;
                }

#if !NEVER
            case 4:
                {
                    break;
                }
#endif

            default:
                {
                    break;
                }
        }
    }
}
```

Example — behind the head of a file-scoped namespace, the blank line goes directly behind the head, and the conditional using directive stays with the using block:

```csharp
namespace N;
#if NEVER
using System.Text;
#endif
using System;
class C
{
    Action _a;
}
```

```csharp
namespace N;

#if NEVER
using System.Text;
#endif
using System;

class C
{
    Action _a;
}
```

Example — a directive next to a whole conditional group: in front of the group at the end of the using block, it stays with the block, and behind the group that follows the head of a file-scoped namespace, it stays with the code behind; no other blank line is inserted there:

```csharp
using System;
#pragma warning restore CS0105
#if NEVER
using System.Text;
#endif
namespace N;
#if NEVER
using System.Text;
#endif
#pragma warning restore CS0105
using System.Linq;
class C
{
    Action _a;
}
```

```csharp
using System;
#pragma warning restore CS0105
#if NEVER
using System.Text;
#endif

namespace N;

#if NEVER
using System.Text;
#endif
#pragma warning restore CS0105
using System.Linq;

class C
{
    Action _a;
}
```

Example — a comment directly behind the last using directive gets the blank line FMT-BLANK-011 asks for; the directive and the group below it stay with the comment:

```csharp
using System;
// about Text
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
namespace N;
class C
{
    Action _a;
}
```

```csharp
using System;

// about Text
#pragma warning disable CS0105
#if NET
using System.Text;
#endif

namespace N;

class C
{
    Action _a;
}
```

Example — a switching directive in front of the group at the end of the using block stays with it as well; the restoring directive behind the group ends it:

```csharp
using System;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
#pragma warning restore CS0105
namespace N;
class C
{
    Action _a;
}
```

```csharp
using System;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
#pragma warning restore CS0105

namespace N;

class C
{
    Action _a;
}
```

Example — a comment directly below a directive next to such a group gets no blank line either:

```csharp
using System;
#pragma warning disable CS0105
// about the import
#if NET
using System.Text;
#endif
namespace N;
#if NET
using System.Text;
#endif
#pragma warning disable CA1822
/// <summary>
/// About C
/// </summary>
class C
{
    Action _a;
}
```

```csharp
using System;
#pragma warning disable CS0105
// about the import
#if NET
using System.Text;
#endif

namespace N;

#if NET
using System.Text;
#endif
#pragma warning disable CA1822
/// <summary>
/// About C
/// </summary>
class C
{
    Action _a;
}
```

Example — the other side of the boundary: a switching directive behind the group at the end of the using block, and one directly behind the head in front of a group, are placed as elsewhere:

```csharp
using System;
#if NET
using System.Text;
#endif
#pragma warning disable IDE0130
// about N
namespace N;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
using System.Linq;
class C
{
    Action _a;
}
```

```csharp
using System;
#if NET
using System.Text;
#endif

#pragma warning disable IDE0130

// about N
namespace N;

#pragma warning disable CS0105

#if NET
using System.Text;
#endif
using System.Linq;

class C
{
    Action _a;
}
```

Example — a group is whole whatever stands between its `#if` and its `#endif`, so behind the head no blank line goes inside or below it:

```csharp
namespace N;
#if !NEVER
#pragma warning disable CS0169
// about the group
#endif
#pragma warning restore CS0169
class C
{
    int _a;
}
```

```csharp
namespace N;

#if !NEVER
#pragma warning disable CS0169
// about the group
#endif
#pragma warning restore CS0169
class C
{
    int _a;
}
```

Example — an `#endif` whose `#if` stands in front of the head closes no whole group of the gap, so the restoring directive behind it is placed as elsewhere:

```csharp
#if NEVER
namespace A;
#else
namespace N;
#endif
#pragma warning restore IDE0130
class C
{
    int _a;
}
```

```csharp
#if NEVER
namespace A;
#else
namespace N;
#endif
#pragma warning restore IDE0130

class C
{
    int _a;
}
```

Example — behind the head, a comment below a directive gets its blank line also when a comment stands above the directive, whichever kind the directive is:

```csharp
namespace N;
// The entry point of the tool
#pragma warning disable CA1822
/// <summary>
/// About C
/// </summary>
class C
{
    int _a;
}
```

```csharp
namespace N;

// The entry point of the tool
#pragma warning disable CA1822

/// <summary>
/// About C
/// </summary>
class C
{
    int _a;
}
```

```csharp
namespace N;
// The entry point of the tool
#pragma warning restore CA1822
// about C
class C
{
    int _a;
}
```

```csharp
namespace N;

// The entry point of the tool
#pragma warning restore CA1822

// about C
class C
{
    int _a;
}
```

Example — the same with an `#if` below the directive:

```csharp
namespace N;
// The entry point of the tool
#pragma warning disable CA1822
#if !NEVER
class C
{
    int _a;
}
#endif
```

```csharp
namespace N;

// The entry point of the tool
#pragma warning disable CA1822

#if !NEVER
class C
{
    int _a;
}
#endif
```

Example — the same lines behind the using block; with nothing between the directive and the code, only the blank line above the comment is inserted:

```csharp
using System;
// The namespace of the tool
#pragma warning disable IDE0130
// about N
namespace N;
// The entry point of the tool
#pragma warning disable CA1822
class C
{
    Action _a;
}
```

```csharp
using System;

// The namespace of the tool
#pragma warning disable IDE0130

// about N
namespace N;

// The entry point of the tool
#pragma warning disable CA1822
class C
{
    Action _a;
}
```

Example — directives inside code the build does not compile get no blank line, neither between a restoring and a switching one nor between two nested groups:

```csharp
class C
{
    void M()
    {
    }
#if NEVER
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#if X
#endif
#if Y
#endif
#endif
    void O()
    {
    }
}
```

```csharp
class C
{
    void M()
    {
    }

#if NEVER
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#if X
#endif
#if Y
#endif
#endif

    void O()
    {
    }
}
```

Example — a comment or an `#if` directly below a switching directive, behind the using block and behind the head:

```csharp
using System;
#pragma warning disable IDE0130
// about N
namespace N;
#pragma warning disable CS0169
#if !NEVER
class C
{
    Action _a;
}
#endif
```

```csharp
using System;

#pragma warning disable IDE0130

// about N
namespace N;

#pragma warning disable CS0169

#if !NEVER
class C
{
    Action _a;
}
#endif
```

Example — a conditional group behind a file attribute list or an extern alias directive stays with the block above it, whatever it holds:

```csharp
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif
class C;
```

```csharp
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif

class C;
```

```csharp
extern alias X;
#if NEVER
extern alias Y;
#endif
class C;
```

```csharp
extern alias X;
#if NEVER
extern alias Y;
#endif

class C;
```

```csharp
extern alias X;
#if NEVER
using System.Text;
#endif
using System;

class C;
```

```csharp
extern alias X;
#if NEVER
using System.Text;
#endif

using System;

class C;
```

Example — the other side: the build compiles the using directive inside the group, so that directive is the code behind the gap, and the gap holds only the `#if`:

```csharp
extern alias X;
#if !NEVER
using System.Text;
#endif
using System;

class C;
```

```csharp
extern alias X;

#if !NEVER
using System.Text;
#endif
using System;

class C;
```

Example — a switching directive in front of a file attribute list and a restoring one behind it:

```csharp
#pragma warning disable CS3021
[assembly: System.CLSCompliant(true)]
#pragma warning restore CS3021
class C;
```

```csharp
#pragma warning disable CS3021
[assembly: System.CLSCompliant(true)]
#pragma warning restore CS3021

class C;
```

Example — the parser skips the `)` with only a warning about the unknown `#pragma`, so the file compiles: behind a file attribute list, with the code behind on a line of its own and on the line of the skipped text; behind the using block; and between two members:

```csharp
[assembly: System.CLSCompliant(true)]
#pragma foo
)
class C;
```

```csharp
[assembly: System.CLSCompliant(true)]
#pragma foo
) class C;
```

```csharp
using System;
#pragma foo
)
class C;
```

```csharp
class A;
#pragma foo
)
class B;
```

is left unchanged.

Example — the same in front of a switch section behind a section that ends with a closing brace:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma foo
)
            case 2:
                break;
        }
    }
}
```

is left unchanged.

Example — a comment on its own line in such a gap gets no blank line above it either, below the skipped text, above it, below a line that holds more than the skipped text, and with a blank line elsewhere in the gap:

```csharp
using System;
#pragma foo
)
// c
class C;
```

```csharp
class A;
// c
#pragma foo
)
class B;
```

```csharp
[assembly: System.CLSCompliant(true)]
#pragma foo
) // note
// c
class C;
```

```csharp
using System;

#pragma foo
)
// c
class C;
```

is left unchanged.

Example — the same between two file attribute lists:

```csharp
[assembly: System.CLSCompliant(true)]
#pragma foo
) // note
// c
[module: System.CLSCompliant(true)]

class C;
```

is left unchanged.

Example — the gap between two using directives is not one of these gaps, so a comment below the skipped text gets its blank line (FMT-BLANK-011):

```csharp
using System;
#pragma foo
)
// c
using System.Text;

class C;
```

```csharp
using System;
#pragma foo
)

// c
using System.Text;

class C;
```

Example — a region directive below the skipped text gets its blank lines (FMT-BLANK-013):

```csharp
using System;
#pragma foo
)
#region R
class C;
#endregion // R
```

```csharp
using System;
#pragma foo
)

#region R

class C;

#endregion // R
```

Example — the other side: the gap holds the same directive and no text the parser skips, and a gap whose documentation comment holds a malformed reference:

```csharp
class A;
#pragma foo
class B;
```

```csharp
class A;

#pragma foo
class B;
```

```csharp
using System;
/// <summary>
/// <see cref="A B"/>
/// </summary>
class C;
```

```csharp
using System;

/// <summary>
/// <see cref="A B"/>
/// </summary>
class C;
```

### FMT-BLANK-027 — The file attribute lists are followed by a blank line

The formatter MUST insert one blank line behind the last attribute list of a compilation unit (`assembly:` or `module:`) when a member follows it, a top-level statement and a namespace included, and the gap between them holds no blank line. An existing blank line MUST be kept, not doubled. Between two file attribute lists, whatever their targets are, this requirement MUST NOT insert a blank line; one the author wrote there is kept. The blank line goes where FMT-BLANK-021 puts the blank line in front of a member, and in a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where, and in which gaps more than one goes or none. At the end of the file, nothing follows.

Why: A file attribute list applies to the assembly or the module, not to the code behind it; the maintainer decided that a blank line separates the two, whatever that code is, as behind the using directives. The lists form one block, as the using directives do, so none goes between two of them. The gap in front of the first list is FMT-BLANK-023's behind a using directive and FMT-BLANK-028's behind an extern alias directive. The member behind the lists starts its own line before this phase runs (FMT-BREAK-007), so the phase adds only the blank line.

Example — an `assembly:` and a `module:` list stay together; the blank line in front of them is FMT-BLANK-023's:

```csharp
using System;
[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]
class C;
```

```csharp
using System;

[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]

class C;
```

Example — a blank line the author wrote between two lists is kept:

```csharp
[assembly: System.CLSCompliant(true)]

[module: System.CLSCompliant(true)]
class C;
```

```csharp
[assembly: System.CLSCompliant(true)]

[module: System.CLSCompliant(true)]

class C;
```

Example — a namespace and a top-level statement behind the list:

```csharp
[assembly: System.CLSCompliant(true)]
namespace N;

class C;
```

```csharp
[assembly: System.CLSCompliant(true)]

namespace N;

class C;
```

```csharp
[assembly: System.CLSCompliant(true)]
System.Console.WriteLine();
```

```csharp
[assembly: System.CLSCompliant(true)]

System.Console.WriteLine();
```

Example — a comment behind the list stays on its line, and the blank line goes above a comment on its own line:

```csharp
[assembly: System.CLSCompliant(true)] // note
// about C
class C;
```

```csharp
[assembly: System.CLSCompliant(true)] // note

// about C
class C;
```

### FMT-BLANK-028 — The extern alias directives are followed by a blank line

The formatter MUST insert one blank line behind the last extern alias directive of a compilation unit, a namespace, or a file-scoped namespace when another element of the same scope follows it — a using directive, a file attribute list, or a member, a top-level statement included — and the gap between them holds no blank line. An existing blank line MUST be kept, not doubled. Between two extern alias directives, this requirement MUST NOT insert a blank line; one the author wrote there is kept. The blank line goes where FMT-BLANK-021 puts the blank line in front of a member, and in a gap that holds a preprocessor directive, disabled text, or text the parser skips, FMT-BLANK-026 decides where, and in which gaps more than one goes or none. Behind the last extern alias directive of a namespace with a body, its closing brace may follow, in front of which FMT-BLANK-007 removes every blank line; at the end of the file, nothing follows.

Why: The maintainer decided that the parts of a header are separated from each other and that the extern alias directives are a part of their own, not one block with the using directives: they name the assemblies a reference stands for, and the using directives import what those assemblies hold. The element behind the block starts its own line before this phase runs (FMT-BREAK-064, FMT-BREAK-007), so the phase adds only the blank line. The using phase, which orders the using directives, runs before this phase and moves no extern alias directive, so the gap lies in front of the directive that takes the block's first position.

Example — in front of a using directive, a file attribute list, and a type; two extern alias directives stay together:

```csharp
extern alias X;
using System;

class C;
```

```csharp
extern alias X;

using System;

class C;
```

```csharp
extern alias X;
[assembly: System.CLSCompliant(true)]
class C;
```

```csharp
extern alias X;

[assembly: System.CLSCompliant(true)]

class C;
```

```csharp
extern alias X;
extern alias Y;
class C;
```

```csharp
extern alias X;
extern alias Y;

class C;
```

Example — in a namespace with a body, and in a file-scoped namespace, where the blank line behind the head is FMT-BLANK-024's:

```csharp
namespace N
{
    extern alias X;
    using System;

    class C;
}
```

```csharp
namespace N
{
    extern alias X;

    using System;

    class C;
}
```

```csharp
namespace N;
extern alias X;
using System;
class C;
```

```csharp
namespace N;

extern alias X;

using System;

class C;
```

Example — a blank line the author wrote between two directives is kept, and the blank line goes above a comment on its own line:

```csharp
extern alias X;

extern alias Y; // note
// about the import
using System;

class C;
```

```csharp
extern alias X;

extern alias Y; // note

// about the import
using System;

class C;
```

Example — the using phase moves another directive to the block's first position, and the blank line stands in front of it:

```csharp
extern alias X;
using Microsoft.Win32;
using System;

class C;
```

```csharp
extern alias X;

using System;

using Microsoft.Win32;

class C;
```
