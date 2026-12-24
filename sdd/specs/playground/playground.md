# Playground — Formatting in the browser

| | |
|---|---|
| ID prefix | PLAY |
| Status | Active |
| Code owners | `Home`, `MainLayout`, `PlaygroundFormatter`, `PlaygroundFormatResult`, `PlaygroundHighlighter`, `PlaygroundHighlighting`, `PlaygroundHighlightedLine`, `PlaygroundVersion` |
| Uses | CLI-008, CLI-021, FMT-PIPE-004, FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-008, FMT-PIPE-007, FMT-PIPE-033, FMT-UNSUP-001, FMT-UNSUP-002, RH2009-001, RH2009-002, RH2009-003, RH2009-004, RH2009-005, RH2009-006, RH2009-007, SHARED-DIAG-001 |

This spec covers the user-visible behavior of the Reihitsu Playground, a Blazor WebAssembly page that formats pasted C# with the Reihitsu formatter: what it shows, when it formats, what it does with input it cannot format, and how it shows the cognitive complexity that RH2009 computes for the code.

## Non-goals

- The formatting itself — FMT-PIPE and the phase specs.
- Analyzer diagnostics. The Playground shows the cognitive complexity that RH2009 computes, and whether it is above the default limit (PLAY-020), but runs no analyzer and shows no other rule's result.
- What counts toward the cognitive complexity, and how much — RH2009.
- Setting a limit of the cognitive complexity, or reading a `reihitsu.json` — the Playground has neither.
- The cognitive complexity of the input as typed; the notes belong to the output (PLAY-017).
- Hosting and deployment (`deploy-pages.yml`), styling, and the framework's loading and error screens.
- Choosing a language version, sharing a link to the input, and download or upload of files — the Playground has none of these.
- Semantic highlighting. The Playground highlights without a compilation, also where it builds one to count the cognitive complexity (PLAY-022), so its highlighting tells types, methods, and variables apart only as far as the syntax tree does (PLAY-010).
- Marks in the output pane, and marks or list entries for parser warnings. Only the input carries marks, and only errors are listed and marked (PLAY-006, PLAY-014).

## Requirements

### PLAY-001 — Formatting runs in the browser

The Playground MUST format the input inside the browser and MUST NOT send the input anywhere. The page MUST say so above the editors: "Paste C# source below and format it with the Reihitsu formatter. Formatting runs entirely in your browser; nothing is uploaded anywhere."

Why: Users paste proprietary code to try the formatter; the promise that it stays local is what makes that acceptable, and it is true because the formatter is compiled to WebAssembly and runs client-side.

### PLAY-002 — Input on the left, read-only output on the right

The page MUST show an editable "Input" text area and a read-only "Formatted output" code view side by side, with a "Format" button below them. The input MUST keep the browser's own editing, selection, and undo of a text area. The output MUST NOT be editable, and its text MUST be selectable and copy as exactly the output text. Spell checking MUST be off in the input.

Why: Before and after next to each other is what a user compares; the output is a result, not a second editor, and the user copies it into a file.

### PLAY-003 — The page opens with a formatted example

On load, the input MUST contain the example `public class Sample{public int Add(int a,int b){return a+b;}}` and the output MUST already show it formatted.

Why: A first-time visitor sees what the formatter does without typing anything.

Example — the output on load:

```csharp
public class Sample
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}
```

### PLAY-004 — The output changes only on "Format"

The Playground MUST format the current input and replace the output when the "Format" button is pressed, and MUST NOT format while the user types.

Why: Formatting on every keystroke would rewrite the output for half-typed code that does not parse yet and would flash the syntax error message constantly.

### PLAY-005 — The whole input is formatted as one file

The Playground MUST parse the input as one C# file with Roslyn's default parse options — the default language version, no preprocessor symbols — and format it with `ReihitsuFormatter.FormatSyntaxTree`, so the result equals the formatter's document-level output for that text (FMT-PIPE-008 for the language version). Line breaks in the input decide the line ending of the output (FMT-PIPE-007), and the result is idempotent (FMT-PIPE-004).

Why: The Playground is a window onto the formatter, not a second formatter; it must show what `reihitsu-format` would write for the same file.

### PLAY-006 — Input with syntax errors is shown unchanged with a message

When the input has a syntax error, the Playground MUST show the input unchanged as the output and show the message "The input contains syntax errors and was left unchanged." below the button. Below that sentence, the message MUST list every error the parser reports for the input, one line each, as `line <line>, column <column> — <ID>: <message>`, where `<line>` and `<column>` are the one-based line and column of the first character of the error's span, counted as in PLAY-008, `<ID>` is the diagnostic ID, and `<message>` is the parser's message in English. The errors MUST be listed by the position of their span's first character, and errors at the same position in the order the parser reports them; an error reported twice at one position, such as two missing `}`, is listed twice. A diagnostic that is not an error, such as a warning, MUST NOT be listed. The Playground MUST decide whether the input has a syntax error, and which diagnostics it lists, by the definition of FMT-PIPE-005, not by a definition of its own. The message MUST disappear on the next successful format.

Why: The formatter never formats code it cannot parse (FMT-PIPE-005); without the message the unchanged output would look like the formatter had nothing to do, and without the list the user has to find the error in the input by hand. Only errors stop the formatter, so only errors are listed; a definition of its own could list errors on an input the formatter formats, or show the message with an empty list.

Example — input:

```csharp
public class Sample{ int x }
```

The output is the same text, and the message is:

```text
The input contains syntax errors and was left unchanged.
line 1, column 28 — CS1002: ; expected
```

Example — input:

```csharp
public class Sample{public int Add(int a,int b){return a+b}
```

The message is:

```text
The input contains syntax errors and was left unchanged.
line 1, column 59 — CS1002: ; expected
line 1, column 60 — CS1513: } expected
```

### PLAY-007 — The page shows the formatter version

The footer MUST show the informational version of the `Reihitsu.Formatter` assembly the page runs, as `v<version>`, and the header MUST link to the GitHub repository.

Why: A user who reports a formatting result from the Playground needs to say which version produced it.

### PLAY-008 — Input with unsupported syntax is shown unchanged with a message

When the formatter refuses the input as unsupported (FMT-UNSUP-001), the Playground MUST show the input unchanged as the output and show the message "The input contains syntax the formatter does not support and was left unchanged: line <line>, column <column> — <reason>." below the button, where `<line>` and `<column>` are the one-based line and column of the first character of the shape the formatter reports, and `<reason>` is the reason it gives. The message MUST disappear on the next format of an input the formatter does not refuse.

Why: Without the message the unchanged output would look like the formatter had nothing to do, the reason PLAY-006 gives for syntax errors; the line and the column lead the user to the code to rewrite by hand.

Example — input:

```csharp
class C
{
    void M()
    {
        int /* c */ a = 1;
    }
}
```

The output is the same text, and the message "The input contains syntax the formatter does not support and was left unchanged: line 5, column 13 — a comment between a variable declaration's own tokens." is shown.

### PLAY-009 — Input whose text another build compiles as code is shown unchanged with a message

When the input holds a hiding carrier as FMT-PIPE-033 defines it — a string literal or a delimited comment that spans lines, starts inside a conditional group, and holds a line that another build reads as an `#elif`, `#else`, or `#endif` directive — the Playground MUST show the input unchanged as the output and show the message "The input contains code hidden in another build configuration and was left unchanged." below the button. It MUST decide this by the definition of FMT-PIPE-033, not by a definition of its own. Input with a syntax error shows the message of PLAY-006 instead. Input marked as generated (FMT-PIPE-006) MUST NOT show this message, also when it holds a hiding carrier: it shows the message of PLAY-015 instead. Input that also holds a shape the formatter refuses as unsupported shows this message, not PLAY-008's: FMT-PIPE-033 applies before the formatter's precheck (FMT-UNSUP-002). The message MUST disappear on the next successful format.

Why: The formatter leaves such input as written (FMT-PIPE-033); without the message the unchanged output would look like the formatter had nothing to do, the reason PLAY-006 gives for syntax errors. A syntax error is named before a generated marker, and a generated marker before a hiding carrier, the order in which `reihitsu-format` names a file it leaves alone (CLI-008, CLI-021), so the Playground and the command-line tool give the same reason for the same text.

Example — input:

```csharp
class C
{
    void M()
    {
#if !A
        /*
#else
        var s = @"
        */
        int  x = 1; //";
#endif
    }
}
```

The output is the same text, and the message is shown.

Example — the same input with `// <auto-generated/>` as its first line:

```csharp
// <auto-generated/>
class C
{
    void M()
    {
#if !A
        /*
#else
        var s = @"
        */
        int  x = 1; //";
#endif
    }
}
```

The output is the same text, and the message of PLAY-015 is shown instead of this one, as for `// <auto-generated/>` followed by `class G { void M( ) { } }`. With a syntax error added, such as `class X {` as its last line, the message of PLAY-006 is shown instead.

### PLAY-010 — Both panes are highlighted by the C# syntax tree

The Playground MUST colour the text of the input and of the output by the C# syntax tree that Roslyn parses from that text with the options of PLAY-005, in these categories:

- **keyword** — a token the parser gives a keyword kind, also a contextual keyword the parser reads as a keyword, such as `partial`, `async`, `await`, `get`, `set`, or `where` in a constraint;
- **identifier** — an identifier token, also when its text can be a contextual keyword, such as `var`, `nameof`, `dynamic`, or `value` where the parser gives it an identifier token;
- **string** — a string or character literal, and the text parts and the opening and closing delimiters of an interpolated or raw string literal, but not an interpolation hole: its braces keep the normal text colour, and its code is coloured by its own tokens;
- **number** — a numeric literal;
- **comment** — a single-line or delimited comment trivia, and a documentation comment trivia as a whole, with every token inside it: a keyword or a name inside a documentation comment, such as `int` in `<see cref="int"/>`, is a comment;
- **preprocessor directive** — a directive trivia's tokens and its message trivia, such as a `#region`'s name, but not a comment trivia behind the directive, such as `// Methods` behind `#endregion`, which is a comment;
- **disabled text** — the text of a branch the conditional directives exclude.

The category is decided by the kind of the token or trivia the parser produces, never by the characters of the text: an identifier token is an identifier whatever its text, and text the parser reads as a directive's message, such as `/* c */` behind `#region X` or `// b` behind `#error a`, is a directive although it looks like a comment.

Each category MUST have its own colour, in each colour scheme the page supports; every other token and trivia — punctuation, operators, and whitespace — MUST keep the page's normal text colour. The highlighted text MUST be exactly the text it colours: no character is added, dropped, or changed. The colouring MUST be computed in the page and MUST NOT load an editor library or any script or stylesheet from another origin.

Why: Colour makes the formatted code readable; the syntax tree is already in the page, because the formatter needs it, so the colouring needs no new dependency, and nothing leaves the browser (PLAY-001).

Example — input:

```csharp
public class Sample{public int Add(int a,int b){return a+b;}}
```

`public`, `class`, `int`, and `return` are keywords, `Sample`, `Add`, `a`, and `b` identifiers; the braces, parentheses, `,`, `;`, and `+` keep the normal text colour.

Example — input:

```csharp
#region Methods
#if DEBUG
inactive text
#endif
// comment
class C { string s = $"a{n}b"; char c = 'x'; const int n = 42; }
#endregion // Methods
```

`#region Methods`, `#if DEBUG`, `#endif`, and `#endregion` are preprocessor directives, `// Methods` behind `#endregion` a comment, `inactive text` disabled text — the Playground defines no preprocessor symbol (PLAY-005) — `// comment` a comment, `$"a`, `b"`, and `'x'` strings, the `n` inside the hole an identifier, and `42` a number.

Example — input:

```csharp
/// <summary>Uses <see cref="int"/>.</summary>
partial class C { int P { set { var x = nameof(value); dynamic d = x; } } }
```

The whole documentation comment, `int` and `see` included, is a comment; `partial`, `class`, `int`, and `set` are keywords; `C`, `P`, `var`, `x`, `nameof`, `value`, `dynamic`, and `d` are identifiers, because the parser gives `var`, `nameof`, `value`, and `dynamic` identifier tokens here.

### PLAY-011 — The input is highlighted while the user types

The input's colours MUST follow its text on every change, also while the text does not parse, and MUST stay under the characters they colour while the input is scrolled in either direction. Typing MUST NOT change the output (PLAY-004). Assistive technology MUST read the input's text once: a coloured copy of the text shown with the input MUST be hidden from assistive technology.

Why: The colours of a text the user edits help only when they match what is on the screen; misaligned or stale colours are worse than none. Colouring is cheap and shows no message, so it does not have the problem PLAY-004 avoids for formatting.

Example — typing `class C{` into an empty input colours `class` as a keyword and `C` as an identifier at once, while the output keeps its text and its colours.

### PLAY-012 — Lines do not wrap

The panes MUST NOT wrap a line: each line of the text MUST stay on one visual line, and a pane whose text is wider than the pane MUST scroll horizontally. The output pane MUST be a stop in the keyboard's tab order, so a user without a pointer can reach it and scroll it; the input text area is one already.

Why: Where the formatter breaks a line is its main output; a soft wrap in a pane looks like a line break the formatter wrote.

Example — input:

```csharp
public class Sample { public int Add(int first, int second, int third, int fourth, int fifth, int sixth, int seventh) { return first + second + third + fourth + fifth + sixth + seventh; } }
```

The input shows one line and scrolls horizontally; the output's line `    public int Add(int first, int second, int third, int fourth, int fifth, int sixth, int seventh)` stays one line too. Pressing Tab from the input reaches the output pane, and the arrow keys then scroll it.

### PLAY-013 — The message is an alert box

The messages of PLAY-006, PLAY-008, PLAY-009, and PLAY-015 MUST be shown in a box below the button that sets them apart from the page's text, and the box MUST be announced to assistive technology as an alert. When there is no message, the page MUST NOT show the box.

Why: A line of red text below the button is easy to miss, and the user must notice that the output is the input unchanged.

Example — the PLAY-006 example's input shows the box with its two lines; the PLAY-003 example shows no box.

### PLAY-014 — Error locations are marked in the input

When "Format" shows the message of PLAY-006, the input MUST mark the span of each error that message lists with a red wavy underline; when it shows the message of PLAY-008, the input MUST mark the span of the shape the formatter reports in the same way. When it shows the message of PLAY-009 or PLAY-015, the input MUST show no mark, because the formatter reports no location for that input. A format that shows no message MUST remove every mark.

An error whose span is empty MUST be marked one character wide, by what follows its position in the text:

- an ordinary character, one that is not a line break — that character is marked;
- a line break — the place directly behind the line's last character is marked, in the column after it, and the line break itself is not;
- the end of the text — the place directly behind the text's last character is marked.

A mark MUST NOT add, drop, or change a character of the input (PLAY-010).

Every mark MUST disappear at the first change of the input's text after the format that set it, and marks MUST come back only with a later format that shows the message of PLAY-006 or PLAY-008. Editing the input MUST NOT change or remove the message box; it stays until the next format (PLAY-013).

Why: The line and the column in the message say where the problem is; the mark shows it, in the text the user has to change. A mark that stays after an edit can point at code it was not about, which is worse than no mark, and recomputing marks while typing would flash errors for half-typed code, which PLAY-004 avoids.

Example — the input of PLAY-006's second example: the `}` at column 59 is marked, and the place behind it, at the end of the text, one character wide.

Example — input:

```csharp
class C
{
    int x
}
```

The message lists `line 3, column 10 — CS1002: ; expected`, whose span is empty at the line break behind `x`; the place directly behind `x`, in column 10 of line 3, is marked one character wide, and the text does not change.

Example — input:

```csharp
class C { /* open
```

The message lists `line 1, column 11 — CS1035: End-of-file found, '*/' expected` and `line 1, column 18 — CS1513: } expected`, both with empty spans; the `/` in front of which the first one sits is marked, and the place behind the text's last character for the second.

Example — after "Format" on the input of PLAY-006's second example, the user types `int y;` at the start of the input: both marks disappear at the first typed character, the message box keeps its two lines, and the next "Format" sets the marks of the new input.

Example — the input of PLAY-008's example: `/* c */` is marked.

Example — the input of PLAY-009's example: no mark.

Example — the input of PLAY-015's first example: no mark.

### PLAY-015 — Input marked as generated is shown unchanged with a message

When the input is marked as generated as FMT-PIPE-006 defines it — a comment in the leading trivia of the input's first token contains `<auto-generated` or `<autogenerated`, in any case — and has no syntax error, the Playground MUST show the input unchanged as the output and show the message "The input is marked as generated and was left unchanged." below the button. It MUST decide this by the definition of FMT-PIPE-006, not by a definition of its own; a marker anywhere else in the input does not mark it, and such input is formatted as any other input is. The message MUST be shown whether or not formatting would change the input. Input with a syntax error shows the message of PLAY-006 instead. Input marked as generated that also holds a hiding carrier (FMT-PIPE-033) MUST show this message and not PLAY-009's, and input marked as generated that also holds a shape the formatter refuses as unsupported MUST show this message and not PLAY-008's: the formatter does not refuse input it leaves unchanged as generated (FMT-UNSUP-002). The message MUST disappear on the next format that does not show it: a format of input that is not marked as generated, or of input marked as generated that has a syntax error, which shows the message of PLAY-006.

Why: The formatter leaves generated input unchanged (FMT-PIPE-006); without the message the unchanged output would look like the formatter had nothing to do, the reason PLAY-006 gives for syntax errors. Telling the user that the input is unchanged because of its marker also when it is already formatted keeps the message about the cause, not about whether the text looked formatted. A syntax error is named before a generated marker, and a generated marker before a hiding carrier and an unsupported shape, the order in which `reihitsu-format` names a file it leaves alone (CLI-008, CLI-021), so the Playground and the command-line tool give the same reason for the same text.

Example — input:

```csharp
// <auto-generated/>
public class Sample{public int Add(int a,int b){return a+b;}}
```

The output is the same text, and the message is shown.

Example — input that is already formatted:

```csharp
// <auto-generated/>
public class Sample
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}
```

The output is the same text, and the message is shown.

Example — input whose marker is not in the leading trivia of its first token, `using`:

```csharp
using System;
// <auto-generated/>
public class Sample{public int Add(int a,int b){return a+b;}}
```

The input is formatted, and no message is shown:

```csharp
using System;

// <auto-generated/>
public class Sample
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}
```

Example — input marked as generated that holds a shape the formatter refuses as unsupported (FMT-UNSUP-001):

```csharp
// <auto-generated/>
class C
{
    void M()
    {
        int /* c */ a = 1;
    }
}
```

The output is the same text, the message of this requirement is shown, not PLAY-008's, and no mark is shown. The input of PLAY-009's second example shows this message too; with a syntax error added, the message of PLAY-006.

### PLAY-016 — A checkbox shows the cognitive complexity

The page MUST show a checkbox "Show cognitive complexity" next to the "Format" button. It MUST be unticked whenever the page loads. Ticking it MUST show the complexity notes of PLAY-017 for the code the output pane shows, and unticking it MUST remove them, at once and without a press of "Format". Neither MUST change the text of the input or of the output, the message box (PLAY-013), or the marks in the input (PLAY-014).

Why: RH2009 reports one number for a member; the notes show where it comes from. A user who only formats sees the page as before, and one who wants the notes for the code on the screen need not format it again.

Example — on load, the checkbox is unticked, and the output shows the example of PLAY-003 without notes. Ticking it shows the note `Add: total 0` left of the line `    public int Add(int a, int b)`; unticking it removes the note.

### PLAY-017 — The notes stand left of the output's code

While the checkbox of PLAY-016 is ticked, the output pane MUST show the complexity notes in a margin to the left of the code, each on the line of the code it belongs to; notes that belong to one line MUST be shown in source order, separated by a comma and a space. The notes MUST always be those of the code the output pane shows: a change of the input MUST NOT change them, and the next "Format" MUST replace them together with the output. A note MUST NOT become part of the output's text: selecting and copying the output MUST still give exactly the code (PLAY-002).

Why: The points stand on the code they come from, so nobody counts lines, and they can never describe another text than the one next to them. The user copies the output into a file, where a note would be a syntax error.

Example — input, with the checkbox ticked, after "Format"; the output is the same text:

```csharp
using System.Collections.Generic;

class C
{
    private readonly int _step = 2;

    int Sum(List<int> values, bool strict)
    {
        var total = 0;

        foreach (var value in values)
        {
            if (value > 0 && strict)
            {
                total += value;
            }
            else
            {
                total += value > 9 ? 1 : _step;
            }
        }

        values.ForEach(value =>
                       {
                           if (value > 0)
                           {
                               total--;
                           }
                       });

        return total;
    }
}
```

The lines of the output that carry notes, with the margin on the left:

```text
_step: total 0           |     private readonly int _step = 2;
Sum: total 10            |     int Sum(List<int> values, bool strict)
+1 foreach               |         foreach (var value in values)
+2 if (nesting 1), +1 && |             if (value > 0 && strict)
+1 else                  |             else
+3 ?: (nesting 2)        |                 total += value > 9 ? 1 : _step;
+2 if (nesting 1)        |                            if (value > 0)
```

Every other line has no note. Selecting the whole output and copying it gives the code above. Typing `int x;` into the input leaves the notes as they are until the next "Format".

### PLAY-018 — One note per counted structure names its increment

Each increment that RH2009-003 counts toward a member's cognitive complexity MUST have one note, `+<increment> <structure>`, on the line where the structure starts. When the increment holds nesting points, the note MUST end in ` (nesting <level>)`, with the nesting level of RH2009-003; a structure at nesting level 0, and an increment without nesting points, MUST NOT name a level. `<structure>` MUST be:

- the keyword of an `if`, `switch`, `for`, `foreach`, `while`, `do`, or `catch`, for a `switch` statement and a `switch` expression alike;
- `else if` or `else` for an `else` clause;
- `?:` for a conditional expression, also one that continues a chain;
- the operator that is counted, for a sequence of logical operators or of pattern combinators, such as `&&`, `||`, `&`, or `or`;
- `goto`, in each form of the statement;
- `recursion` for a member that calls itself; the structure is the first such call in source order.

A structure starts at its first token: an `else if` and an `else` at the `else`, a conditional expression at its condition, a `switch` expression at the expression in front of `switch`, and a call at its receiver. A lambda expression and an anonymous method, which add no increment (RH2009-005), MUST NOT have a note.

Why: One line can hold several structures, so a bare number would not say which one costs what. The nesting level explains an increment above 1, and shows what a lambda costs at the code inside it; a note at every short lambda would hide the notes that carry points.

Example — the code the output shows:

```csharp
class C
{
    int M(int value, bool first, bool second, bool third)
    {
        while (value is 1 or 2)
        {
            if (first)
            {
                if (second)
                {
                    goto done;
                }
                else if (first && second || third)
                {
                    value--;
                }
                else
                {
                    value++;
                }
            }
        }

        done:
        return value == 1
                   ? 10
                   : value == 2
                       ? 20
                       : M(value - 1, first, second, third);
    }
}
```

The lines that carry notes:

```text
M: total 15              |     int M(int value, bool first, bool second, bool third)
+1 while, +1 or          |         while (value is 1 or 2)
+2 if (nesting 1)        |             if (first)
+3 if (nesting 2)        |                 if (second)
+1 goto                  |                     goto done;
+1 else if, +1 &&, +1 || |                 else if (first && second || third)
+1 else                  |                 else
+1 ?:                    |         return value == 1
+1 ?:                    |                    : value == 2
+1 recursion             |                        : M(value - 1, first, second, third);
```

In the example of PLAY-017, the lambda passed to `ForEach` has no note, and the `if` inside it shows `+2 if (nesting 1)`.

### PLAY-019 — Every scored member shows its total

Every member that RH2009 judges (RH2009-002, RH2009-005, RH2009-007) MUST have a note `<name>: total <total>` on the line of the token where RH2009-006 locates its diagnostic, where `<total>` is its cognitive complexity, also when that is 0. `<name>` MUST be the member's name — of a method, a constructor, a local function, a property, or a variable of a field or event declaration — and, for a member without a name, its keyword or operator: `this` for an indexer, `get`, `set`, `init`, `add`, or `remove` for an accessor, and the operator for an operator. A member that RH2009 does not judge MUST NOT have a total.

Why: A total of 0 says that the member was scored; without it, simple code such as the page's own example would show nothing, as if the checkbox did not work. The name tells several totals on one line apart.

Example — the code the output shows:

```csharp
using System;

abstract class C
{
    private int _count;
    private int _step = 2;
    public Func<int, int> Next = value =>
                                 {
                                     if (value > 0)
                                     {
                                         return value;
                                     }

                                     return 0;
                                 };

    public int Total { get; set; }

    public int Value
    {
        get => _count > 0 ? _count : 0;
        set => _count = value;
    }

    public int this[int index] => index > 0 ? index : 0;

    public abstract void Run();

    public int Add(int left)
    {
        return Twice(left) + _step;

        int Twice(int value)
        {
            return value > 0 ? value * 2 : 0;
        }
    }

    public static bool operator !(C value)
    {
        return value == null || value._count == 0;
    }
}
```

The lines that carry notes:

```text
_step: total 0       |     private int _step = 2;
Next: total 2        |     public Func<int, int> Next = value =>
+2 if (nesting 1)    |                                      if (value > 0)
get: total 1, +1 ?:  |         get => _count > 0 ? _count : 0;
set: total 0         |         set => _count = value;
this: total 1, +1 ?: |     public int this[int index] => index > 0 ? index : 0;
Add: total 0         |     public int Add(int left)
Twice: total 1       |         int Twice(int value)
+1 ?:                |             return value > 0 ? value * 2 : 0;
!: total 1           |     public static bool operator !(C value)
+1 ||                |         return value == null || value._count == 0;
```

`_count`, `Total`, its accessors, `Value` itself, and `Run` have no total. The points of the local function `Twice` do not count toward `Add`.

### PLAY-020 — A total above the limit says whether RH2009 reports it

A total MUST be compared with the default limit of RH2009-001, 15:

- the total of a member that RH2009 reports at that limit MUST read `<name>: total <total>, above the limit of 15`, and the note MUST be shown in red;
- the total of a member that is above the limit and that RH2009 does not report, because none of its structures lies inside another structure or a lambda expression or anonymous method (RH2009-004), MUST read `<name>: total <total>, not reported: nothing is nested`, and MUST NOT be shown in red;
- a total that is not above the limit MUST read as PLAY-019 states.

Why: The number alone does not say whether the rule objects, and a total above the limit without a report looks like a mistake. The Playground reads no configuration file, so the limit is the default.

Example — the code the output shows:

```csharp
class C
{
    int Score(int[] values)
    {
        int total = 0;

        foreach (var value in values)
        {
            if (value > 0)
            {
                if (value % 2 == 0)
                {
                    for (int i = 0; i < value; i++)
                    {
                        if (i % 3 == 0)
                        {
                            total += i;
                        }
                        else if (i % 5 == 0)
                        {
                            total -= i;
                        }
                    }
                }
            }
        }

        return total;
    }

    int Limit(int[] values)
    {
        int total = 0;

        foreach (var value in values)
        {
            if (value > 0)
            {
                if (value % 2 == 0)
                {
                    for (int i = 0; i < value; i++)
                    {
                        if (i % 3 == 0)
                        {
                            total += i;
                        }
                    }
                }
            }
        }

        return total;
    }
}
```

The totals:

```text
Score: total 16, above the limit of 15 |     int Score(int[] values)
Limit: total 15                        |     int Limit(int[] values)
```

The first note is red. Without the `else if`, which scores 1, `Limit` reaches the limit exactly and is not above it.

Example — the code the output shows; nothing is nested in it:

```csharp
class C
{
    string Validate(string name, int age, string email, string country, string zip, string phone)
    {
        if (name == null || name.Length == 0)
        {
            return "name";
        }

        if (age < 0 || age > 150)
        {
            return "age";
        }

        if (age < 18 & country == "US")
        {
            return "minor";
        }

        if (email != null && !email.Contains('@'))
        {
            return "email";
        }

        if (country is not ("DE" or "AT" or "CH"))
        {
            return "country";
        }

        if (zip.Length != 5 && country == "DE")
        {
            return "zip";
        }

        if (phone != null && phone.Length < 6 || phone == "")
        {
            return "phone";
        }

        return email == null
                   ? "ok"
                   : email.EndsWith(".test")
                       ? "test"
                       : "ok";
    }
}
```

The total is `Validate: total 17, not reported: nothing is nested`, and it is not red.

### PLAY-021 — Code that RH2009 does not judge has no notes

While the checkbox of PLAY-016 is ticked, the output pane MUST show no notes:

- for input with a syntax error (PLAY-006);
- for input marked as generated (PLAY-015);
- on a type or member marked with `[GeneratedCode]`, and on everything inside it (SHARED-DIAG-001).

For input that the formatter leaves unchanged because it holds unsupported syntax (PLAY-008) or code hidden in another build configuration (PLAY-009), the output pane MUST show the notes of the unchanged code. The message box MUST be the same as without the checkbox.

When the input has no syntax error and is not marked as generated, and the code holds no member that RH2009 judges, the page MUST show the line "This code has no member that RH2009 scores."

Why: Notes appear where RH2009 would compute a reliable score. Code that does not parse has none, and RH2009 never analyzes generated code; code the formatter refuses is valid C# that RH2009 judges like any other. Where the notes are missing, the message box or the line says why.

Example — the code the output shows:

```csharp
using System.CodeDom.Compiler;

class C
{
    [GeneratedCode("tool", "1.0")]
    int First(int value)
    {
        return value > 0 ? 1 : 0;
    }

    int Second(int value)
    {
        return value > 0 ? 1 : 0;
    }
}
```

The lines that carry notes; `First` has none:

```text
Second: total 1 |     int Second(int value)
+1 ?:           |         return value > 0 ? 1 : 0;
```

Example — input that PLAY-008 leaves unchanged:

```csharp
class C
{
    int M(int value)
    {
        int /* c */ a = 1;

        return value > 0 ? a : 0;
    }
}
```

The message of PLAY-008 is shown, and the output shows the unchanged code with `M: total 1` on the line of `M` and `+1 ?:` on the line of the `return`.

Example — the first inputs of PLAY-006 and of PLAY-015 show their message, no notes, and no line.

Example — the code

```csharp
interface I
{
    void M();
}

class C
{
    public int Total { get; set; }
}
```

shows no notes, and the line "This code has no member that RH2009 scores."

### PLAY-022 — The totals equal those of RH2009 for code that uses only .NET types

The increments and totals MUST be those that RH2009 computes (RH2009-003) for the code the output shows, compiled with the options of PLAY-005 against the .NET base class library that the page brings along. For code whose types are all declared in the code itself or in that library, the totals MUST therefore equal the ones RH2009 computes in a project. A type from anywhere else, such as a NuGet package, another file, or another .NET framework such as ASP.NET Core, is unknown to the page: `&`, `|`, and `^` on an operand of such a type are not counted, and neither is a call that cannot be resolved because of one.

Why: The visualizer explains RH2009's number, so it has to show that number. RH2009 needs the types of the code to tell a logical `&` from a bit operation and to recognize a call of the member itself; the page can know the types of .NET, but not those of code it was not given.

Example — the code the output shows; `Order` is declared nowhere in it:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    bool Simple(bool first, bool second)
    {
        return first & second;
    }

    bool Framework(List<int> values, bool strict)
    {
        return values.Any() & strict;
    }

    bool Package(Order order, bool strict)
    {
        return order.IsPaid & strict;
    }

    int Own(int depth)
    {
        return Own(depth - 1);
    }

    int OwnFramework(List<int> values)
    {
        return OwnFramework(values.Skip(1).ToList());
    }
}
```

`Simple`, `Framework`, `Own`, and `OwnFramework` have the total 1, as in a project. `Package` has the total 0, while RH2009 counts 1 in a project whose `Order.IsPaid` is a `bool`; PLAY-024 says so on the page.

### PLAY-023 — The .NET types are downloaded when they are first needed

The page MUST NOT download the .NET type information of PLAY-022 before the checkbox of PLAY-016 is ticked for the first time, and MUST NOT download it again after it has been loaded, until the page is loaded anew. It MUST come from the site that serves the page, not from another origin.

While it is downloading, the page MUST show the line "Loading .NET type information…" and no notes, and MUST stay usable; the notes MUST appear when the download is done, without a further action. When the download fails, the page MUST show the line "The .NET type information could not be loaded, so the complexity is not shown." and no notes, and ticking the checkbox again MUST start the download again.

Why: The type information is a few megabytes that a visitor who only formats never needs. Notes without it would show wrong totals, so none are shown until it is there, and the line says why. Fetching it from the page's own site tells no third party that the page is used (PLAY-001).

Example — ticking the checkbox for the first time shows the line "Loading .NET type information…" below the button. While it is shown, the user can edit the input and press "Format", which replaces the output as usual. When the download is done, the line disappears, and the notes of the code the output shows then appear. Unticking and ticking the checkbox afterwards shows the notes at once.

Example — the download fails: the line "The .NET type information could not be loaded, so the complexity is not shown." replaces the first one. Unticking the checkbox removes it; ticking it again shows "Loading .NET type information…" again.

### PLAY-024 — A line says that a total can be too low

While the page shows complexity notes, it MUST show the line "Some types in this code are unknown here, so a total can be lower than the one RH2009 computes in your project." when an unknown type (PLAY-022) can change one of the totals: at a `&`, `|`, or `^` with an operand of unknown type, or at a call by the member's own name that cannot be resolved. Using an unknown type anywhere else MUST NOT cause the line.

Why: The user learns that a number is uncertain when it is. Most pasted code uses some unknown type without any effect on the totals, and a line that is nearly always there is not read.

Example — `Order` is not declared in the code: `Package` in the example of PLAY-022 shows the line, and so does a call of the member's own name on an object of unknown type:

```csharp
class C
{
    int Find(Order order)
    {
        return order.Find(1);
    }
}
```

Example — the code

```csharp
class C
{
    int Count(Order order)
    {
        return order.Lines;
    }
}
```

shows `Count: total 0` and not the line: it uses an unknown type, but nothing whose count depends on it.

### PLAY-025 — The lines about the complexity stand below the button

The lines of PLAY-021, PLAY-023, and PLAY-024 MUST be shown below the "Format" button, only while the checkbox of PLAY-016 is ticked, and outside the message box of PLAY-013. They MUST be announced to assistive technology as a status, not as an alert, and the notes MUST be readable by assistive technology.

Why: The message box says that the input was left unchanged, which these lines do not; they explain what the notes show or why there are none. Such a line answers something the user just did and need not interrupt a screen reader.

Example — with the checkbox ticked, the code of PLAY-024's first example shows the line below the button and no message box. Unticking the checkbox removes the line.
