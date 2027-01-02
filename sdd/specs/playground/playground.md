# Playground — Formatting in the browser

| | |
|---|---|
| ID prefix | PLAY |
| Status | Active |
| Code owners | `Home`, `MainLayout`, `PlaygroundFormatter`, `PlaygroundFormatResult`, `PlaygroundHighlighter`, `PlaygroundHighlighting`, `PlaygroundHighlightedLine`, `PlaygroundVersion`, `PlaygroundComplexityCounter`, `PlaygroundComplexity`, `PlaygroundComplexityNote`, `PlaygroundComplexityMargin` |
| Uses | CLI-008, CLI-021, FMT-PIPE-004, FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-008, FMT-PIPE-007, FMT-PIPE-033, FMT-UNSUP-001, FMT-UNSUP-002, RH2009-001, RH2009-002, RH2009-003, RH2009-004, RH2009-005, RH2009-006, RH2009-007, RH2009-008, SHARED-GEN-002 |

This spec covers the user-visible behavior of the Reihitsu Playground, a Blazor WebAssembly page that formats pasted C# with the Reihitsu formatter: what it shows, when it formats, what it does with input it cannot format, and how it shows the cognitive complexity that RH2009 computes for the code.

## Non-goals

- The formatting itself — FMT-PIPE and the phase specs.
- Analyzer diagnostics. The Playground shows the cognitive complexity that RH2009 computes, and whether RH2009 reports it at the default limit (PLAY-020), but no rule's diagnostics and no other rule's result.
- What counts toward the cognitive complexity, and how much — RH2009.
- Setting a limit of the cognitive complexity, or reading a `reihitsu.json` — the Playground has neither.
- The cognitive complexity of the input as typed; the notes belong to the output (PLAY-017).
- Hosting and deployment (`deploy-pages.yml`), styling, and the framework's loading and error screens.
- Choosing a language version, sharing a link to the input, and download or upload of files — the Playground has none of these.
- Semantic highlighting. The Playground highlights without a compilation, also while it shows the cognitive complexity, so its highlighting tells types, methods, and variables apart only as far as the syntax tree does (PLAY-010).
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

When the input is marked as generated as FMT-PIPE-006 defines it — its header holds the marker of SHARED-GEN-002 — and has no syntax error, the Playground MUST show the input unchanged as the output and show the message "The input is marked as generated and was left unchanged." below the button. It MUST decide this by the definition of FMT-PIPE-006, not by a definition of its own; a marker that does not count there — in another casing, in a documentation comment, or anywhere else in the input — does not mark it, and such input is formatted as any other input is. The message MUST be shown whether or not formatting would change the input. Input with a syntax error shows the message of PLAY-006 instead. Input marked as generated that also holds a hiding carrier (FMT-PIPE-033) MUST show this message and not PLAY-009's, and input marked as generated that also holds a shape the formatter refuses as unsupported MUST show this message and not PLAY-008's: the formatter does not refuse input it leaves unchanged as generated (FMT-UNSUP-002). The message MUST disappear on the next format that does not show it: a format of input that is not marked as generated, or of input marked as generated that has a syntax error, which shows the message of PLAY-006.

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

Example — input whose marker is written in another casing:

```csharp
// <Auto-Generated/>
class C{ int x; }
```

The input is formatted, and no message is shown:

```csharp
// <Auto-Generated/>
class C
{
    int x;
}
```

With `/// <auto-generated/>` or `/** <auto-generated/> */` as the first line, the input is formatted the same way below that line, and no message is shown.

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

The page MUST show a checkbox "Show cognitive complexity" next to the "Format" button. It MUST be unticked whenever the page loads. Ticking it MUST show the complexity notes of PLAY-017 for the code the output pane shows, and unticking it MUST remove them, at once and without a press of "Format"; the first count may block the page, as formatting does. Neither MUST change the text of the input or of the output, the message box (PLAY-013), or the marks in the input (PLAY-014).

Why: RH2009 reports one number for a member; the notes show where it comes from. A user who only formats sees the page as before, and one who wants the notes for the code on the screen need not format it again.

Example — on load, the checkbox is unticked, and the output shows the example of PLAY-003 without notes. Ticking it shows the note `Add: total 0` left of the line `    public int Add(int a, int b)`; unticking it removes the note.

### PLAY-017 — The notes stand left of the output's code

While the checkbox of PLAY-016 is ticked, the output pane MUST show the complexity notes in a margin to the left of the code, each on the line of the token it belongs to (PLAY-018, PLAY-019); notes that belong to one line MUST be shown in the order of their tokens in the source, separated by a comma and a space. The notes MUST always be those of the code the output pane shows: a change of the input MUST NOT change them, and the next "Format" MUST replace them together with the output. A note MUST NOT become part of the output's text: selecting and copying the output MUST still give exactly the code (PLAY-002).

The margin MUST be as wide as its widest line of notes, and at most 40 % of the output pane. Notes of a line that are wider than the margin MUST be cut off with `…`, and MUST be shown in full, without widening the margin, when they are pointed at or tapped, or are the current line of the keyboard. When the pane is scrolled sideways (PLAY-012), the margin MUST stay in place and only the code MUST move; when it is scrolled up or down, both MUST move together. When no line has a note, the page MUST show no margin, and the code MUST start at the left edge of the pane.

The margin MUST be one stop in the keyboard's tab order, between the output pane (PLAY-012) and the "Format" button, however many lines have notes. While it has the focus, exactly one line of notes MUST be the current one, marked as such and shown in full. Whenever the margin appears, and after every "Format", also one that gives the same notes again, the current line MUST be the first line of notes, so unticking the checkbox and ticking it again starts at the first line too. Otherwise the current line MUST stay the same, also while the focus is elsewhere, until an arrow key changes it or the user clicks or taps a line of notes, which MUST make that line the current one. The down and up arrow keys MUST make the next and the previous line of notes the current one, passing over lines without notes, and MUST scroll it into view when it is outside the pane; at the last and the first line of notes they MUST change nothing.

Why: The points stand on the code they come from, so nobody counts lines, and they can never describe another text than the one next to them. The user copies the output into a file, where a note would be a syntax error. One long name would otherwise push all code out of a narrow pane, and a note that scrolls away no longer explains the code; a cut note stays readable for a user with a mouse, a touch screen, or only a keyboard. A long code has notes on dozens of lines; a tab stop on each would put them all between the output and the "Format" button. A user who leaves the margin and comes back goes on reading where they stopped, and the arrow keys go on from the line the user pointed out last.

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

The lines of the output that carry notes, with the margin on the left. This block and those of the requirements below give the notes in full, also where the margin cuts them off:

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

Example — the order on one line: `return Fib(n - 1) > 0 ? 1 : 0;` in a method `Fib` shows `+1 recursion, +1 ?:`, because `Fib` stands in front of the `?`; `return (first || second) && third;` shows `+1 ||, +1 &&`.

Example — the output pane is 570 pixels wide, so the margin takes at most 228. The note `Validate: total 17, not reported: nothing is nested` (PLAY-020) needs about 430: the margin shows its start, followed by `…`, and the whole note when the user points at it, taps it, or moves to its line with the arrow keys. The note `+1 if` in the same margin is not cut off. Scrolled to the right, the code moves, and the notes stay.

Example — the keyboard, in the first example of this requirement, which has notes on seven lines:

| The user presses | Result |
|---|---|
| Tab in the input | the output pane has the focus, and the arrow keys scroll it (PLAY-012) |
| Tab again | the margin has the focus; `_step: total 0` is the current line |
| the down arrow key | `Sum: total 10` is the current line |
| the down arrow key again | `+1 foreach` is the current line; the lines without notes between the two are passed over |
| the up arrow key | `Sum: total 10` is the current line again |
| Tab, from any line of notes | the "Format" button has the focus: the third press of Tab since the input, as with notes on a hundred lines |
| Shift+Tab, after Tab was pressed on `Sum: total 10` | the margin has the focus again; `Sum: total 10` is still the current line |
| a click or tap on `+1 else`, then the down arrow key | `+1 else` is the current line, then `+3 ?: (nesting 2)` |
| the space bar on the checkbox twice, then Tab until the margin has the focus | `_step: total 0` is the current line |

With the checkbox unticked, or without any note, there is no margin, and the second press of Tab reaches the "Format" button.

### PLAY-018 — One note per counted structure names its increment

Each increment that RH2009-003 counts toward a member's cognitive complexity MUST have one note, `+<increment> <structure>`, on the line of the token that the increment is for. When the increment holds nesting points, the note MUST end in ` (nesting <level>)`, with the nesting level of RH2009-003; a structure at nesting level 0, and an increment without nesting points, MUST NOT name a level. `<structure>` MUST be:

- the keyword of an `if`, `switch`, `for`, `foreach`, `while`, `do`, or `catch`, for a `switch` statement and a `switch` expression alike; the token is that keyword;
- `else if` or `else` for an `else` clause; the token is the `else`;
- `?:` for a conditional expression, also one that continues a chain; the token is its `?`;
- the operator that is counted, for a sequence of logical operators or of pattern combinators, such as `&&`, `||`, or `or`; the token is the operator that starts the sequence;
- `goto`, in each form of the statement; the token is the `goto`;
- `recursion` for a member that holds a call by its own name; the token is the name in the first such call, the one whose name comes first in the source.

A lambda expression and an anonymous method, which add no increment (RH2009-005), MUST NOT have a note.

Why: One line can hold several structures, so a bare number would not say which one costs what. The nesting level explains an increment above 1, and shows what a lambda costs at the code inside it; a note at every short lambda would hide the notes that carry points. In wrapped code, the point stands next to the operator or word it is for, not where a long expression happens to begin.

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
+1 ?:                    |                    ? 10
+1 ?:                    |                        ? 20
+1 recursion             |                        : M(value - 1, first, second, third);
```

Example — structures that start on another line than their token; the code the output shows:

```csharp
using System;

class Node
{
    public Node Parent;

    public Node Next()
    {
        return this;
    }

    public int Depth(int start)
    {
        return Math.Max(start,
                        Depth(start + 1));
    }

    public int Kind(bool first, bool second, bool third)
    {
        return first
               && second
               || third
                   ? 1
                   : 0;
    }

    public Node Choose(Node first, Node second)
    {
        return first ?? second;
    }

    public int Pick(int value)
    {
        return Parent.Next()
                     .Next()
                     .Kind(true, false, true) switch
               {
                   1 => value,
                   _ => 0
               };
    }

    public int Fib(int n)
    {
        return Fib(n - 1) > 0 ? 1 : 0;
    }

    public bool Any(bool first, bool second, bool third)
    {
        return (first || second) && third;
    }

    public Node Walk(int steps)
    {
        return Choose(Walk(1),
                      Walk(steps));
    }
}
```

The lines that carry notes:

```text
Next: total 0       |     public Node Next()
Depth: total 1      |     public int Depth(int start)
+1 recursion        |                         Depth(start + 1));
Kind: total 3       |     public int Kind(bool first, bool second, bool third)
+1 &&               |                && second
+1 ||               |                || third
+1 ?:               |                    ? 1
Choose: total 0     |     public Node Choose(Node first, Node second)
Pick: total 1       |     public int Pick(int value)
+1 switch           |                      .Kind(true, false, true) switch
Fib: total 2        |     public int Fib(int n)
+1 recursion, +1 ?: |         return Fib(n - 1) > 0 ? 1 : 0;
Any: total 2        |     public bool Any(bool first, bool second, bool third)
+1 ||, +1 &&        |         return (first || second) && third;
Walk: total 1       |     public Node Walk(int steps)
+1 recursion        |         return Choose(Walk(1),
```

`Walk` holds two calls by its own name; the one point stands at the call whose name comes first.

In the example of PLAY-017, the lambda passed to `ForEach` has no note, and the `if` inside it shows `+2 if (nesting 1)`.

### PLAY-019 — Every scored member shows its total

Every member that RH2009 judges (RH2009-002, RH2009-005, RH2009-007) MUST have a note `<name>: total <total>` on the line of the token where RH2009-006 locates its diagnostic, where `<total>` is its cognitive complexity, also when that is 0. A member that RH2009 does not judge MUST NOT have a total. Which members are judged, and by which body or initializer, MUST be what RH2009 decides, not a definition of the page's own.

`<name>` MUST be the text of that token as the code writes it: the name of a member that has one, an `@` in front of it included, and otherwise its keyword or operator, such as `this`, `get`, or `+`. Where the code next to the token tells the member from another one with the same token, `<name>` MUST include it:

- the `~` of a finalizer, in front of the name;
- the type of a conversion operator, behind the `operator` that is its token;
- the `checked` of an operator, in front of the operator, or in front of the type of a conversion operator;
- the interface that a member implements explicitly, with its type arguments and a period, in front of all of these.

Type parameters of the member itself MUST NOT be part of `<name>`.

Why: A total of 0 says that the member was scored; without it, simple code such as the page's own example would show nothing, as if the checkbox did not work. The total names the member as the code next to it does, so several totals on one line, a finalizer and a constructor, or a method and its explicit implementation stay apart; type parameters would only add length.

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

Example — the names; the code the output shows:

```csharp
interface I
{
    int Get();
}

interface I<T>
{
    int Count { get; }

    int this[int index] { get; }

    int Get();
}

class C : I, I<int>
{
    ~C()
    {
    }

    public static implicit operator int(C value)
    {
        return 0;
    }

    public static explicit operator byte(C value)
    {
        return 0;
    }

    public static explicit operator checked byte(C value)
    {
        return 0;
    }

    public static C operator +(C left, C right)
    {
        return left;
    }

    public static C operator checked +(C left, C right)
    {
        return left;
    }

    int I.Get()
    {
        return 0;
    }

    int I<int>.Get()
    {
        return 0;
    }

    int I<int>.Count => 0;

    int I<int>.this[int index] => index;

    int @default()
    {
        return 0;
    }

    TItem Same<TItem>(TItem item)
    {
        return item;
    }
}
```

The totals, in the order of the code; no other line carries a note:

```text
~C: total 0
operator int: total 0
operator byte: total 0
operator checked byte: total 0
+: total 0
checked +: total 0
I.Get: total 0
I<int>.Get: total 0
I<int>.Count: total 0
I<int>.this: total 0
@default: total 0
Same: total 0
```

Example — an operator that implements an interface explicitly:

```csharp
interface IAdd<TSelf>
    where TSelf : IAdd<TSelf>
{
    static abstract TSelf operator +(TSelf left, TSelf right);
}

class C : IAdd<C>
{
    static C IAdd<C>.operator +(C left, C right)
    {
        return left;
    }
}
```

The only note is `IAdd<C>.+: total 0`, on the line of `static C IAdd<C>.operator +(C left, C right)`.

### PLAY-020 — A total above the limit says whether RH2009 reports it

A total MUST be compared with the default limit of RH2009-001, 15:

- the total of a member that RH2009 reports at that limit MUST read `<name>: total <total>, above the limit of 15`, and the note MUST be shown in red;
- the total of a member that is above the limit and that RH2009 does not report (RH2009-004) MUST NOT be shown in red, and MUST read
  - `<name>: total <total>, not reported: only lambdas nest` when one of its increments holds nesting points, which then come from lambda expressions or anonymous methods alone;
  - `<name>: total <total>, not reported: nothing is nested` when none of its increments holds nesting points;
- a total that is not above the limit MUST read as PLAY-019 states.

Whether RH2009 reports the member, and the default limit, MUST be what RH2009 decides, not a definition of the page's own.

Why: The number alone does not say whether the rule objects, and a total above the limit without a report looks like a mistake. The Playground reads no configuration file, so the limit is the default. The reason for a missing report agrees with the notes next to it: "nothing is nested" would contradict a `(nesting 1)` a few lines below, and holds where no note names a level.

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

        if (age < 18 && country == "US")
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

Example — the code the output shows; the structures of `Load` are nested in a lambda alone, and `Mark` has points inside an `if`, but none that nesting makes higher:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void Load(List<int> values)
    {
        values.ForEach(value =>
                       {
                           if (value > 0 && value < 10)
                           {
                               Console.WriteLine(1);
                           }

                           if (value > 10 && value < 20)
                           {
                               Console.WriteLine(2);
                           }

                           if (value > 20 && value < 30)
                           {
                               Console.WriteLine(3);
                           }

                           if (value > 30 && value < 40)
                           {
                               Console.WriteLine(4);
                           }

                           if (value > 40 && value < 50)
                           {
                               Console.WriteLine(5);
                           }

                           if (value > 50)
                           {
                               Console.WriteLine(6);
                           }
                       });
    }

    bool Mark(bool active, bool a, bool b, bool c)
    {
        var last = false;

        if (active)
        {
            last = a && b || a && c || b && c;
            last = a && c || b && a || last && c;
            last = b && c || a && c || last && b;
            last = last && a;
        }

        return last;
    }
}
```

The totals, neither of them red:

```text
Load: total 17, not reported: only lambdas nest |     void Load(List<int> values)
Mark: total 17, not reported: nothing is nested |     bool Mark(bool active, bool a, bool b, bool c)
```

The `if` statements of `Load` show `+2 if (nesting 1)`. With the lambda written as an anonymous method, `delegate (int value) { … }`, the notes are the same.

### PLAY-021 — Code has notes exactly where RH2009 judges it

While the checkbox of PLAY-016 is ticked, the output pane MUST show no notes:

- for input with a syntax error (PLAY-006);
- for input marked as generated (PLAY-015);
- on code that RH2009 does not judge because the compiler treats it as generated for its `[GeneratedCode]` attribute, and therefore drops every diagnostic of RH2009 on it. That includes a member for which the analyzer computes a complexity before the compiler drops the diagnostic, such as an accessor of a marked property, indexer, or event, and a local function in that accessor. PLAY-022 names the marks that the page cannot see.

`[GeneratedCode]` is the attribute `System.CodeDom.Compiler.GeneratedCodeAttribute` of .NET, however the code names it: through a `using` directive, by its full name, or by an alias. An attribute of another type with that name, and a `[GeneratedCode]` for which the code lacks the `using` directive, mark nothing, and the code under them MUST show its notes. Code marked with `[GeneratedCode]` that RH2009 judges all the same MUST show its notes. The page MUST take this from what becomes of a diagnostic of RH2009 on the member, not from a definition of its own.

For input that the formatter leaves unchanged because it holds unsupported syntax (PLAY-008) or code hidden in another build configuration (PLAY-009), the output pane MUST show the notes of the unchanged code. The message box MUST be the same as without the checkbox.

When the input has no syntax error and is not marked as generated, and the code holds no member that RH2009 judges, the page MUST show the line "This code has no member that RH2009 scores." Input with a syntax error or marked as generated MUST show only its message box, and not this line.

Why: Notes appear where RH2009 would compute a reliable score. Code that does not parse has none, and RH2009 computes none for generated code; code the formatter refuses is valid C# that RH2009 judges like any other. Where the notes are missing, the message box or the line says why.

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

A marked property or field has no notes either.

Example — a mark on a property, an indexer, or an event covers its accessors and the local functions in them, also when it stands on the other part of a `partial` one; a mark on one accessor covers that accessor alone:

```csharp
using System;
using System.CodeDom.Compiler;

partial class C
{
    private int _value;
    private Action _done;

    [GeneratedCode("tool", "1.0")]
    public int Block
    {
        get
        {
            return Positive(_value);

            int Positive(int value)
            {
                return value > 0 ? value : 0;
            }
        }
        set => _value = value;
    }

    [GeneratedCode("tool", "1.0")]
    public int this[int index]
    {
        get => index > 0 ? _value : 0;
        set => _value = value;
    }

    [GeneratedCode("tool", "1.0")]
    public event Action Done
    {
        add => _done += value;
        remove => _done -= value;
    }

    [GeneratedCode("tool", "1.0")]
    public partial int Split { get; set; }

    public int Half
    {
        [GeneratedCode("tool", "1.0")]
        get => _value > 0 ? 1 : 0;
        set => _value = value;
    }
}

partial class C
{
    public partial int Split
    {
        get => _value > 0 ? 1 : 0;
        set => _value = value;
    }
}
```

The only note is `set: total 0`, on the line of the `set` accessor of `Half`. Without `Half`, the page shows no notes and the line "This code has no member that RH2009 scores."

Example — the attribute goes by the type it names; the code the output shows holds no `using System.CodeDom.Compiler;`:

```csharp
using Tool = System.CodeDom.Compiler.GeneratedCodeAttribute;

class C
{
    [Tool("tool", "1.0")]
    int Alias(int value)
    {
        return value > 0 ? 1 : 0;
    }

    [System.CodeDom.Compiler.GeneratedCode("tool", "1.0")]
    int Full(int value)
    {
        return value > 0 ? 1 : 0;
    }

    [GeneratedCode("tool", "1.0")]
    int Missing(int value)
    {
        return value > 0 ? 1 : 0;
    }
}
```

The lines that carry notes; the name in front of `Missing` stands for no type here:

```text
Missing: total 1 |     int Missing(int value)
+1 ?:            |         return value > 0 ? 1 : 0;
```

Example — marked code that RH2009 judges, `A` in a type with several parts and the local function `L`, and marked code that it does not judge, `B` in a type with one part:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("tool", "1.0")]
partial class C
{
    int A(int value)
    {
        return value > 0 ? 1 : 0;
    }
}

partial class C
{
    int M(int value)
    {
        return L(value);

        [GeneratedCode("tool", "1.0")]
        int L(int other)
        {
            return other > 0 ? 1 : 0;
        }
    }
}

[GeneratedCode("tool", "1.0")]
class D
{
    int B(int value)
    {
        return value > 0 ? 1 : 0;
    }
}
```

The lines that carry notes:

```text
A: total 1 |     int A(int value)
+1 ?:      |         return value > 0 ? 1 : 0;
M: total 0 |     int M(int value)
L: total 1 |         int L(int other)
+1 ?:      |             return other > 0 ? 1 : 0;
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

shows no notes, and the line "This code has no member that RH2009 scores." So does the first example of this requirement without `Second`, where every member is marked.

### PLAY-022 — The totals are those RH2009 computes

The increments and totals MUST be those that RH2009 computes (RH2009-003) for the code the output shows, parsed with the options of PLAY-005. They follow from that code alone (RH2009-008), so they MUST be the same whether or not the code uses types, `using` directives, or parts of a type that it does not hold. The page MUST NOT load anything in order to show them, and MUST NOT say that a type is unknown.

What a project adds to its code can still make RH2009 decide otherwise than the page shows:

- **Preprocessor symbols.** The page reads every `#if` with no symbol but those that the code itself defines. A project that defines further symbols compiles other branches: code that `#if NET` holds counts as absent on the page, and code behind its `#else` counts.
- **The configuration.** The page compares a total with the default limit (PLAY-020), whatever the project's `reihitsu.json` sets, and does not know when the project switches RH2009 off.
- **Which code is generated.** The page sees neither the project's file names and `generated_code` settings nor a declaration outside the code: another part of a type marked with `[GeneratedCode]`, or a global `using` that makes `[GeneratedCode]` known. Of the types of .NET it knows only the attribute, those that have a C# keyword, such as `int`, and the base types that these need, `System.Attribute` and `System.ValueType`. This matters for a `partial` member whose part without a body alone is marked: the mark covers the part with the body when the compiler matches the two parts, and it matches them by the types of their parameters. Where the parts write the type of a parameter in two ways, and the page cannot see that both name one type, as for `System.Collections.Generic.List<int>` and `List<int>`, the page MUST show the notes of the part with the body. How the parts write a return type or the type of a property makes no difference, and neither does an alias that the code declares for the full name.

Why: The notes explain RH2009's number, so they have to show that number. The count needs only the code that is pasted, so the page has it at once, without a download that a visitor waits for, and without a doubt about names from other files.

Example — the code the output shows; `Order` is declared nowhere in it, and it lacks its `using` directives:

```csharp
class C
{
    private Order _order;

    bool Flags(Order order, bool strict)
    {
        return order.IsPaid & strict;
    }

    bool Both(Order order, bool strict)
    {
        return order.IsPaid && strict;
    }

    int Own(List<int> values)
    {
        return Own(values.Skip(1).ToList());
    }

    int Find(int id)
    {
        return _order.Find(id);
    }
}
```

The lines that carry notes, and no line below the "Format" button:

```text
Flags: total 0 |     bool Flags(Order order, bool strict)
Both: total 1  |     bool Both(Order order, bool strict)
+1 &&          |         return order.IsPaid && strict;
Own: total 1   |     int Own(List<int> values)
+1 recursion   |         return Own(values.Skip(1).ToList());
Find: total 0  |     int Find(int id)
```

RH2009 computes the same totals in a project that declares `Order`.

Example — preprocessor symbols; on the page, `M` has the total 1 with the note `+1 while`, and `N`, whose symbol the code defines, has 1 with `+1 if`. In a project that defines `NET`, as one for .NET does, RH2009 counts the `if` of `M` instead of the `while`:

```csharp
#define LOCAL

class C
{
    int M(int value)
    {
#if NET
        if (value > 0)
        {
            return 1;
        }
#else
        while (value > 0)
        {
            value--;
        }
#endif

        return 0;
    }

    int N(int value)
    {
#if LOCAL
        if (value > 0)
        {
            return 1;
        }
#endif

        return 0;
    }
}
```

Example — `partial` members whose part without a body alone is marked:

```csharp
using System.CodeDom.Compiler;
using System.Collections.Generic;

partial class C
{
    [GeneratedCode("tool", "1.0")]
    public partial C(System.Collections.Generic.List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial int this[System.Collections.Generic.List<int> values] { get; }

    [GeneratedCode("tool", "1.0")]
    public partial int Same(List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial int Other(System.Collections.Generic.List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial System.Collections.Generic.List<int> Result(int value);
}

partial class C
{
    public partial C(List<int> values)
    {
    }

    public partial int this[List<int> values] => values == null ? 0 : 1;

    public partial int Same(List<int> values)
    {
        return values == null ? 0 : 1;
    }

    public partial int Other(List<int> values)
    {
        return values == null ? 0 : 1;
    }

    public partial List<int> Result(int value)
    {
        return value > 0 ? new List<int>() : null;
    }
}
```

The lines that carry notes; RH2009 judges none of these members in a project:

```text
C: total 0           |     public partial C(List<int> values)
this: total 1, +1 ?: |     public partial int this[List<int> values] => values == null ? 0 : 1;
Other: total 1       |     public partial int Other(List<int> values)
+1 ?:                |         return values == null ? 0 : 1;
```

`Same` and `Result` have no notes: the parts of `Same` write the type of the parameter alike, and those of `Result` differ in the return type alone. With `get` and `set` accessors in place of the `=>`, the indexer shows the notes of its accessors.

### PLAY-023 — The .NET types are downloaded when they are first needed

Status: Retired — RH2009 counts without type information (RH2009-008), so the page needs no .NET types and downloads none (PLAY-022).

### PLAY-024 — A line says that a total can differ

Status: Retired — no unknown name can change a total (RH2009-008), so there is nothing to say about one (PLAY-022).

### PLAY-025 — The line about the complexity stands below the button

The line of PLAY-021 MUST be shown below the "Format" button, only while the checkbox of PLAY-016 is ticked, and outside the message box of PLAY-013; when the message box is shown too, the line MUST stand below it. The line MUST be announced to assistive technology as a status, not as an alert, and assistive technology MUST be able to read every note in full, also one that the margin cuts off (PLAY-017). The margin MUST have the accessible name `Cognitive complexity`, so that a screen reader says it together with the current line of notes when the margin gets the focus.

Why: The message box says that the input was left unchanged, which this line does not; it explains why there are no notes. It answers something the user just did and need not interrupt a screen reader. That the input was left unchanged matters most, so the message box comes first. Without a name for the margin, a screen reader would say `+1 if` without telling what it is about.

Example — with the checkbox ticked, the last example of PLAY-021 shows the line below the button and no message box. Unticking the checkbox removes the line.

Example — in the first example of PLAY-017, the second press of Tab from the input makes a screen reader say `Cognitive complexity` and `_step: total 0`; its own words for the kind of element can stand between them.

Example — with the checkbox ticked, this input, which PLAY-008 leaves unchanged and which holds no member that RH2009 judges, shows the message box, and the line of PLAY-021 below it:

```csharp
class C
{
    private int /* c */ _value;
}
```
