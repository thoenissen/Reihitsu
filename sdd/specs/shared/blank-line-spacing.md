# Shared — Blank-line spacing

| | |
|---|---|
| ID prefix | SHARED-BLANK |
| Status | Active |
| Code owners | `BlankLineSpacingPolicy`, `TokenGapAnalysis`, `SyntaxTokenPositionUtilities`, `RegionDirectiveBlankLineUtilities`, `FormattingTextAnalysisUtilities` |
| Uses | FMT-BLANK-001, FMT-BLANK-002, FMT-BLANK-004, FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-018, FMT-BREAK-006, FMT-DOC-001, FMT-DOC-002, FMT-INDENT-002, FMT-INDENT-034, FMT-PIPE-002, RH5022-004, RH8302-004, SHARED-DIAG-010, SHARED-FIX-007 |

This spec covers the blank-line rules that analyzer, code fixes, and formatter decide through the same `Reihitsu.Core` code: what counts as a blank line and as the start of a line, the blank line after a closing brace, the exemption of a switch section's terminal `break`, which statements count as local declarations, which line lies directly below an opening brace, which blank line is never removed, and the blank lines around `#region` and `#endregion`. The formatter's own blank-line decisions are specified in FMT-BLANK.

## Non-goals

- The statement-kind rules (blank line before `if`, `return`, local declarations, and so on, RH5001–RH5019, RH5021, RH5029), comment boundaries (RH5020), and blank lines next to braces (RH5022, RH5024–RH5028). Each analyzer and the formatter implement these separately; the formatter's side is FMT-BLANK. Two decisions are the exception and stated once here: which statements these rules count as local declarations (SHARED-BLANK-009), and which line lies directly below an opening brace (SHARED-BLANK-010).
- Collapsing consecutive blank lines (RH5023 and FMT-BLANK). The analyzer and the formatter do not share code for it.
- Where a code fix or the formatter writes the inserted line break, beyond what a requirement here states.

## Requirements

### SHARED-BLANK-001 — A blank line holds nothing but whitespace

Analyzer and formatter MUST count as a blank line only a line between two tokens that holds nothing but whitespace before its line break. A line inside the text of a comment MUST NOT count, even when it is empty; a line inside disabled text — the code of an inactive `#if`, `#elif`, or `#else` branch — MUST NOT count either. The line directly below a trivia whose own text ends with its line break — a `///` documentation comment or a preprocessor directive — is not inside that trivia's text: it MUST count as blank when it holds nothing but whitespace, whether it is empty or holds spaces, unless it is itself inside disabled text, as the first line of an inactive branch is.

Why: A blank line is a visual separator the reader sees between pieces of code. An empty line inside a multi-line block comment belongs to the comment's text and separates nothing; counting it would let a comment satisfy a rule that asks for a separator in front of the code that follows. A `///` comment and a directive carry the line break that ends their own line, so the line below them starts behind that line break like any other line. An empty line in an inactive branch belongs to the text the compiler skips, like the text of a comment, and analyzer and formatter both read that text as one piece of content. `TokenGapAnalysis` is the one measure, used by the formatter's blank-line phase and by the analyzers of RH5001–RH5019, RH5021, and RH5029 to decide whether a blank line is there.

Example — the empty line inside the block comment does not separate the following comment:

```csharp
class C
{
    void M()
    {
        var x = 1; /* a

        b */
        // next
        x++;
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = 1; /* a

        b */

        // next
        x++;
    }
}
```

Example — the line below the `///` comment is blank, so RH5002 and RH5011 report nothing; the same holds when that line holds spaces before its line break:

```csharp
class C
{
    void M(int a)
    {
        while (a > 0)
        {
            a--;

            break;
            /// doc

            if (a > 1)
            {
            }
        }
    }
}
```

is not reported.

Example — the line below `#endif` is blank, so RH5002 reports nothing; the same holds when that line holds spaces before its line break:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if DEBUG
        a--;
#endif

        // note
        if (a > 1)
        {
        }
    }
}
```

is not reported.

Example — the empty line below `#if NEVER_DEFINED` is the first line of an inactive branch and lies inside disabled text, so it does not count, and RH5002 reports the `if` behind the comment, unlike the `#endif` example above, where the blank line lies below the closing directive:

```csharp
class C
{
    void M(int a)
    {
        a++;
#if NEVER_DEFINED

#endif
        // note
        {|RH5002:if|} (a > 1)
        {
        }
    }
}
```

### SHARED-BLANK-002 — Trivia starts its line only after a line break that ends the previous content

Analyzer and formatter MUST treat a comment or other trivia as starting its line only when a line break follows the last content in front of it — the preceding token or earlier trivia. A line break inside the text of a comment MUST NOT count, so trivia behind a multi-line comment that ends on its line does not start that line; a single-line comment or a directive in front of it does end the previous line. Without a preceding token (the start of a file or of a detached formatting root), trivia starts its line when nothing but whitespace precedes it.

Why: Rules about "a comment on its own line" — whether it needs a blank line above it, or how it is indented (RH5204 and the formatter's indentation) — must agree on which comments are on their own line. A comment behind `b */` sits on a line the author already filled with code and comment text; treating it as line-starting would make the formatter break the line, which is a placement decision, not spacing.

Example — the documentation comment behind `b */` does not start its line and is left unchanged:

```csharp
class C
{
    void M(int a)
    {
        var x = 1; /* a
        b */ /// stray
    }
}
```

while a comment on the next line does start its line and is separated (SHARED-BLANK-001 example, and):

```csharp
class C
{
    void M()
    {
        var x = 1; /* a
        b */
        // next
        x++;
    }
}
```

```csharp
class C
{
    void M()
    {
        var x = 1; /* a
        b */

        // next
        x++;
    }
}
```

### SHARED-BLANK-003 — A blank line follows a statement that ends with a closing brace

When a statement whose last token is `}` is followed by another statement in the same block or switch section, analyzer and formatter MUST require a blank line between them. No blank line is required when one is already there, or when the following statement is the terminal `break` of SHARED-BLANK-004. A preprocessor directive between the two does not exempt the pair. The analyzer and code fixes MUST NOT require the blank line when both statements share one line.

Why: A closing brace ends a visual block, and the blank line marks where the next unit of work starts. The same-line exemption keeps RH5030 from reporting compact code such as `if (x) { } Consume();`, whose layout is a line-break question; the formatter splits such a line anyway (FMT-BREAK) and then separates the statements (FMT-BLANK). RH5030 reports through this policy, and RH3208's code fix uses it to decide whether the block it creates needs a blank line after it.

Example:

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
        while (a > 0)
        {
            a--;
        }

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

        while (a > 0)
        {
            a--;
        }

        a++;
    }
}
```

The blank line before `while` comes from its own statement-kind rule (FMT-BLANK-001), not from this requirement.

### SHARED-BLANK-004 — The terminal `break` of a switch section is exempt

Analyzer and formatter MUST treat a `break` statement as exempt from the "blank line before `break`" rule and from SHARED-BLANK-003 only when it is the last statement owned directly by a switch section. A `break` that is not the section's last statement, or that sits inside a block the section owns, MUST NOT be exempt.

Why: The terminal `break` closes its section; separating it from the section's body by a blank line would split the section visually from its own end. The canonical braced section `case 1: { … } break;` depends on this, so the switch-section brace rewriting (FMT-SWITCH) keeps such a `break` outside the block it creates by the same predicate. A `break` inside a block, or in the middle of a section, ends a path like any other jump statement and keeps its blank line. RH5010 and RH5030 apply the exemption through `BlankLineSpacingPolicy`.

Example:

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
            case 2:
                {
                    a++;
                    break;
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
        switch (a)
        {
            case 1:
                {
                    a++;
                }
                break;

            case 2:
                {
                    a++;

                    break;
                }
        }
    }
}
```

The blank line before `case 2:` is FMT-BLANK-004.

### SHARED-BLANK-005 — A blank line precedes each region directive

Analyzer and formatter MUST require the line directly above an active `#region` or `#endregion` directive to be blank. No blank line is required when the directive is on the first line, or when the directive stands on the line directly below an opening brace `{` that ends its line, with or without a comment behind the brace (SHARED-BLANK-010). Only the single line directly above counts: a comment there does not satisfy the requirement, and a blank line further up does not either. A comment on a line of its own directly below the brace, and a switch-label line, exempt nothing.

Why: Regions structure a file into sections; a blank line above the directive makes the section boundary visible. Right after an opening brace the brace itself is the boundary, so a blank line there would only add the empty line RH5022 forbids. A comment behind the brace belongs to the brace's line, so the brace is the boundary there as well: `{ // note` behaves like `{`. RH5031 reports this, its code fix inserts the line, and the formatter's blank-line phase applies the same rule.

Example:

```csharp
class C
{
    #region Fields
    private int _x;
    #endregion // Fields
    #region Methods
    void M()
    {
    }
    #endregion // Methods
}
```

```csharp
class C
{
    #region Fields

    private int _x;

    #endregion // Fields

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

A comment directly above the directive does not count as the blank line:

```csharp
class C
{
    int _a;
    // header
    #region R

    int _b;

    #endregion // R
}
```

```csharp
class C
{
    int _a;

    // header

    #region R

    int _b;

    #endregion // R
}
```

A comment behind the brace changes nothing: a directive directly below the brace's line needs no blank line, and the formatter removes one that stands there (FMT-BLANK-007). A comment on a line of its own is the line above the directive, so the blank line is required behind it:

```csharp
class C
{ // note

    #region R
    int _x;

    #endregion // R
}

class D
{ /* a
     b */
    #region R

    int _x;

    #endregion // R
}

class E
{ // note
    // own line
    #region R

    int _x;

    #endregion // R
}
```

```csharp
class C
{ // note
    #region R

    int _x;

    #endregion // R
}

class D
{ /* a
     b */
    #region R

    int _x;

    #endregion // R
}

class E
{ // note
    // own line

    #region R

    int _x;

    #endregion // R
}
```

### SHARED-BLANK-006 — A blank line follows each region directive

Analyzer and formatter MUST require the line directly below an active `#region` or `#endregion` directive to be blank. No blank line is required when the directive is on the last line, or when it is an `#endregion` whose next line starts with a closing brace `}`. The closing-brace exemption applies to `#endregion` only.

Why: The blank line below a directive separates the section header or footer from the code it frames. An `#endregion` that closes the last section of a type is already framed by the type's closing brace. RH5032 reports this and its code fix inserts the line. The example under SHARED-BLANK-005 shows both sides, including the `#endregion` before `}` that keeps no blank line.

### SHARED-BLANK-007 — Region directives in disabled code are not considered

Analyzer and formatter MUST apply SHARED-BLANK-005 and SHARED-BLANK-006 only to region directives the compiler keeps. A region directive inside a branch of `#if` that is not taken MUST NOT be reported or padded.

Why: Inside a skipped branch the directive and the lines around it are disabled text, of which the formatter may change nothing but the end of its lines (FMT-PIPE-002). A line break inserted next to such a directive merges into that text where no blank-line query finds it again, so every later run would insert another one.

Example:

```csharp
class C
{
#if NEVER
    #region R
    int _x;
    #endregion // R
#endif
    int _y;
}
```

is left unchanged.

### SHARED-BLANK-008 — A token starts its line after the same line breaks as trivia

Analyzer and formatter MUST treat a token as starting its line exactly when the token has text and nothing but whitespace stands between it and the last line break in front of it, whichever trivia carries that line break: an end-of-line trivia, or the line break that ends a single-line comment, a single-line documentation comment (`///`), or a directive in front of the token. A line break inside the text of a multi-line comment MUST NOT count (SHARED-BLANK-002). A token without text, such as an omitted type argument (`Dictionary<,>`) or an omitted array size, MUST NOT be treated as starting its line; the line starts at the next token or trivia with text on it. This includes the end of the file: trivia in front of it, such as a comment or an `#endregion` behind the last closing brace, starts its line as SHARED-BLANK-002 decides, whether or not the file ends with a line break. Without a preceding token (the start of a file or of a detached formatting root) and without a line break in front of it, a token with text starts its line when nothing but whitespace precedes it; a `///` comment or a directive in front of it ends its line like anywhere else.

Why: Whether a line starts at a token decides which rules place that line — its indentation, its alignment, whether a list or a chain counts as wrapped, and whether a gap is a same-line gap — and every analyzer and every formatter phase must agree on it, and with SHARED-BLANK-002, or a line is placed by none of them or by two. The line break of a `///` comment is part of the comment's structure, not an end-of-line trivia, yet the line behind it starts as any other. A token without text has no column, so a line it would start offers nothing to place.

Example — the closing brace behind a `///` comment written behind code starts its line, so RH5204 reports it:

```csharp
class C
{
    int A; /// <summary>end</summary>
          {|RH5204:}|}
```

and the formatter indents it like any other closing brace (FMT-INDENT-002):

```csharp
class C
{
    int A; /// <summary>end</summary>
}
```

A closing brace behind the last line of a multi-line comment does not start its line and is not reported:

```csharp
class C
{
    int A; /* a
    b */ }
```

A comma behind a `///` comment starts its line, and a comma in front of one ends its line, so neither is reported for the gap the comment breaks (RH6002):

```csharp
class C
{
    void M(int a, int b)
    {
        M(a /// stray
          , b);
        M(a,   /// stray
          b);
    }
}
```

Behind the omitted array size of a rank specifier that a comment keeps wrapped, the closing `]` starts its line, and the line is a continuation line (FMT-INDENT-034):

```csharp
class C
{
    void M()
    {
        var type = typeof(int[, // c
]);
    }
}
```

```csharp
class C
{
    void M()
    {
        var type = typeof(int[, // c
            ]);
    }
}
```

A comment behind the last closing brace of a file starts its line in front of the end of the file and is indented (the blank line above it is FMT-BLANK's):

```csharp
class C
{
    int _a;
}
    // end
```

```csharp
class C
{
    int _a;
}

// end
```

At the start of a file, the first token behind a `///` comment starts its line and is indented, and RH5204 reports it:

```csharp
/// <summary>C</summary>
    {|RH5204:public|} class C
{
    int _a;
}
```

```csharp
/// <summary>
/// C
/// </summary>
public class C
{
    int _a;
}
```

### SHARED-BLANK-009 — A deconstruction that holds a declaration is a local declaration

Analyzer and formatter MUST count as a local declaration, wherever a blank-line rule decides by whether a statement is one — RH5021, RH5029, and FMT-BLANK-002, for the statement in question and for the statement in front of it alike —, a local declaration statement, a `const` or `using` declaration included, and a deconstruction declaration. A deconstruction declaration is an expression statement whose expression is a simple assignment (`=`) whose left side is a declaration expression, such as `var (b, c)`, or a tuple expression that holds a declaration expression as an element, directly or inside a nested tuple expression, such as `(int e, int g)`, `(var h, f)`, or `(f, (var i, _))`. What the declaration expression designates does not matter: `var (_, _)` and `(var _, f)` declare no variable and are deconstruction declarations all the same. An expression statement whose assignment has no declaration expression on its left side, such as `(a, f) = t;`, `(_, _) = t;`, or `a = 1;`, is not a local declaration. A labeled statement is not an expression statement: a deconstruction declaration behind a label, such as `L: var (b, c) = t;`, is a labeled statement and MUST NOT count as a local declaration, neither as the statement in question nor as the statement in front of it.

Why: A deconstruction declaration introduces local state as a declaration statement does, and declarations are to stand out from the actions around them; a run of declarations reads as one unit, whichever syntax declares its variables. A left side that mixes declarations with existing variables still declares, so it stands out too, and a left side written in a declaration form reads as a declaration whether or not its elements are discards. The maintainer decided both. The left side's syntax alone decides, so analyzer and formatter, which reads no semantic model, count the same statements. `BlankLineSpacingPolicy` decides it once, from the statement itself rather than from its syntax kind, which is the same for a deconstruction declaration and for `a++;`; RH5029, RH5021, and the formatter's blank-line phase (FMT-BLANK-002) and line-break phase (FMT-BREAK-006) read that one decision. A label hides the statement it holds from every rule that decides by the statement's kind — a labeled `if` or `return` gets no blank line of its own either — so a labeled deconstruction is placed as any other labeled statement.

Example — the formatter separates every deconstruction declaration as a local declaration, and leaves the two deconstructing assignments that declare nothing as expression statements:

```csharp
class C
{
    void M(int a, int f, (int, int) t, (int, (int, int)) n)
    {
        a++;
        var (b, c) = t;
        var d = b + c;
        M(d, f, t, n);
        (int e, int g) = t;
        M(e + g, f, t, n);
        (var h, f) = t;
        M(h + f, f, t, n);
        (f, (var i, _)) = n;
        M(i, f, t, n);
        var (_, _) = t;
        M(a, f, t, n);
        (a, f) = t;
        M(a, f, t, n);
        (_, _) = t;
        M(a, f, t, n);
    }
}
```

```csharp
class C
{
    void M(int a, int f, (int, int) t, (int, (int, int)) n)
    {
        a++;

        var (b, c) = t;
        var d = b + c;

        M(d, f, t, n);

        (int e, int g) = t;

        M(e + g, f, t, n);

        (var h, f) = t;

        M(h + f, f, t, n);

        (f, (var i, _)) = n;

        M(i, f, t, n);

        var (_, _) = t;

        M(a, f, t, n);
        (a, f) = t;
        M(a, f, t, n);
        (_, _) = t;
        M(a, f, t, n);
    }
}
```

Example — a deconstruction declaration behind a label is a labeled statement, not a local declaration: `L: var (b, c) = t;` gets no blank line after `a++;`, and `var d` follows a statement that is not a local declaration, so RH5029 reports `var d` and RH5021 reports `M`, and the formatter separates both:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        L: var (b, c) = t;
        var d = b + c;
        M(d, t);
    }
}
```

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        L: var (b, c) = t;

        var d = b + c;

        M(d, t);
    }
}
```

### SHARED-BLANK-010 — A comment behind an opening brace belongs to the brace's line

Analyzer, code fixes, and formatter MUST treat an opening brace `{`, whatever it opens, as ending its line when nothing but whitespace and comments, of any kind, stands between the brace and the line break that ends its line, and MUST take the line behind that line break as the line directly below the brace. The line break that ends the brace's line is the first one behind the brace that does not stand inside the text of a delimited comment (`/* */` or `/** */`), so behind a delimited comment that spans lines, the line directly below the brace is the one below the comment's last line. A `///` comment ends with its line, so a line that starts with `///` below the brace's line is a line of its own, also where the parser reads both lines as one documentation comment. When code stands behind the brace before that line break, also behind a comment, the brace does not end its line. A brace that the parser inserts because incomplete code lacks it is not an opening brace.

Why: The content of the construct starts on the line below the brace, whether or not the author wrote a comment behind it. RH5022, the exemption of region directives below a brace (SHARED-BLANK-005), and the code fixes that remove directive lines (SHARED-FIX-007) all ask which line that is; read differently, one of them would leave or insert a blank line another one reports. The text decides, not the syntax tree, because the parser attaches a documentation comment to the token behind it and joins consecutive `///` lines only in some documentation modes, and the same text has to give the same answer in each. A brace that does not stand in the text has no line, so nothing is reported below it while the code is being typed.

Example — the blank line directly below the brace is reported (RH5022) behind each kind of comment; in `H`, a `///` line of its own stands directly below the brace, so the blank line is not directly below it, and RH5022 does not report it:

```csharp
class C
{ // note
{|RH5022:
|}    int _x;
}

class D
{ /* a */ // b
{|RH5022:
|}    int _x;
}

class E
{ /* a

     b */
{|RH5022:
|}    int _x;
}

class F
{ /** a */
{|RH5022:
|}    int _x;
}

class G
{ /// a
{|RH5022:
|}    int _x;
}

class H
{ /// a
  /// b

    int _x;
}
```

Behind the documentation comments of `F`, `G`, and `H`, RH8302 reports the blank line as well.

Example — the same line decides the exemption of a region directive (RH5031): in `C`, `D`, and `E`, the directive stands directly below the brace; in `F` and `G`, it does not:

```csharp
class C
{ // note
    #region R

    int _x;

    #endregion // R
}

class D
{ /* a
     b */
    #region R

    int _x;

    #endregion // R
}

class E
{ /// a
    #region R

    int _x;

    #endregion // R
}

class F
{ /// a
  /// b
    {|RH5031:#region R|}

    int _x;

    #endregion // R
}

class G
{ /* a */ int _x;
    {|RH5031:#region R|}

    int _y;

    #endregion // R
}
```

Example — incomplete code: the brace of `C` is missing, so RH5022 does not report the blank line:

```csharp
class C
// note

int x; }
```

### SHARED-BLANK-011 — A blank line that keeps a directive valid is not removed

When a `///` comment ends the line above a run of blank lines, and an ordinary delimited comment (`/* */`) stands in front of that `///` comment in the leading trivia of the same token, with no line break between the two except inside the text of a comment, and a directive, a comment, or disabled text follows the run in that leading trivia, the RH5022 fix (RH5022-004), the RH8302 fix (RH8302-004), the formatter's removal behind an opening brace (FMT-BLANK-007), and the start-of-body removal of the fixes that remove directive lines (SHARED-FIX-007) MUST leave a blank line there. Where the token itself follows the run, with no such trivia in between, this requirement keeps nothing, and the blank lines go as those requirements state. The formatter has one exception: where FMT-BLANK-018 removes the blank lines above a comment glued to a token, it removes them also here; the fixes leave the blank line there too. The fixes read the two comments where they stand in the source, the formatter on the lines the output keeps: where FMT-DOC-001 and FMT-DOC-002 start a new line in front of the `///` comment, that line break stands between the two comments, and this requirement keeps nothing. What follows the run is read on the result, without the directive lines the fix removes. RH5022, and RH8302 where the `///` comment documents a declaration, still report the line (SHARED-DIAG-010).

Why: The compiler accepts a directive only where nothing but whitespace stands in front of it on its line. An ordinary delimited comment in a token's leading trivia ends that state, and the line break of a `///` comment does not restore it, because it belongs to the comment's text. Without the blank line, a directive on the next line is the compiler error CS1040. A comment between the run and a directive can carry the state on: a `///` line there joins the comment above it. Any comment therefore keeps the line, so one cheap check of the trivia serves every reader; the shape is rare. Directly in front of the token, no directive can follow, so the removal is safe. Above a glued comment, the formatter's removal is safe as well, because FMT-BLANK-018 removes nothing when a directive or disabled text stands in the gap. Below a `///` comment that the formatter puts on a line of its own, the removal is safe because the line break in front of the comment restores the state, so a directive on the next line compiles. The fixes do not tell a glued comment from another one, since the shape is rare. A comment that is the brace's own trailing trivia, as in `{ /* b */ /// c`, does not have this effect.

Example — in `M`, RH5022 reports the blank line and offers no fix; the formatter leaves the code unchanged:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
{|RH5022:
|}#if NEVER
        a--;
#endif
    }

    void N(int a)
    {
        a++;

        /* b */ /// c

#if NEVER
        a--;
#endif
    }
}
```

Example — the other side: only the closing brace follows the run, so the RH5022 fix and the formatter both remove the blank line:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
{|RH5022:
|}    }
}
```

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
    }
}
```

Example — a comment glued to the closing brace follows the run: RH5022 reports the blank line and offers no fix, and the formatter removes it (FMT-BLANK-018):

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
{|RH5022:
|}    /* d */ }
}
```

After formatting:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
    /* d */ }
}
```

Example — `/// c` documents the member below the brace, so the formatter moves it onto a line of its own (FMT-DOC-001) and removes the blank line, in front of a comment and in front of a directive; RH5022 reports both blank lines and offers no fix:

```csharp
class C
{ /** a */ /* b */ /// c
{|RH5022:
|}    // d
    int _c;
}

enum E
{ /** a */ /* b */ /// c
{|RH5022:
|}#pragma warning disable CS0618
    First
}
```

After formatting:

```csharp
class C
{ /** a */ /* b */
    /// c
    // d
    int _c;
}

enum E
{ /** a */ /* b */
    /// c
#pragma warning disable CS0618
    First
}
```

Example — the other side: in `M`, the ordinary comment is the brace's trailing trivia, and in front of `_c`, a line break stands between the two comments, so this requirement keeps neither blank line. The formatter removes both, the second because `/// c` documents `_c` (FMT-BLANK-010), and the RH5022 fix the one in `M`:

```csharp
class C
{
    void M(int a)
    { /* b */ /// c
{|RH5022:
|}#pragma warning disable CS0168
    }

    int _a;

    /* b */
    /// c

#pragma warning disable CS0168
    int _c;
}
```

```csharp
class C
{
    void M(int a)
    { /* b */ /// c
#pragma warning disable CS0168
    }

    int _a;

    /* b */
    /// c
#pragma warning disable CS0168
    int _c;
}
```
