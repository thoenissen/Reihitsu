# Playground — Formatting in the browser

| | |
|---|---|
| ID prefix | PLAY |
| Status | Active |
| Code owners | `Home`, `MainLayout`, `PlaygroundFormatter`, `PlaygroundFormatResult`, `PlaygroundHighlighter`, `PlaygroundHighlighting`, `PlaygroundHighlightedLine`, `PlaygroundVersion`, `PlaygroundTypeInformation`, `PlaygroundComplexityCounter`, `PlaygroundComplexity`, `PlaygroundComplexityNote`, `PlaygroundComplexityMargin`, `PlaygroundUnknownNames` |
| Uses | CLI-008, CLI-021, FMT-PIPE-004, FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-008, FMT-PIPE-007, FMT-PIPE-033, FMT-UNSUP-001, FMT-UNSUP-002, RH2009-001, RH2009-002, RH2009-003, RH2009-004, RH2009-005, RH2009-006, RH2009-007, SHARED-GEN-002 |

This spec covers the user-visible behavior of the Reihitsu Playground, a Blazor WebAssembly page that formats pasted C# with the Reihitsu formatter: what it shows, when it formats, what it does with input it cannot format, and how it shows the cognitive complexity that RH2009 computes for the code.

## Non-goals

- The formatting itself — FMT-PIPE and the phase specs.
- Analyzer diagnostics. The Playground shows the cognitive complexity that RH2009 computes, and whether RH2009 reports it at the default limit (PLAY-020), but no rule's diagnostics and no other rule's result.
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

The page MUST show a checkbox "Show cognitive complexity" next to the "Format" button. It MUST be unticked whenever the page loads. Ticking it MUST show the complexity notes of PLAY-017 for the code the output pane shows, and unticking it MUST remove them, at once and without a press of "Format"; only the first download of PLAY-023 delays the notes. Neither MUST change the text of the input or of the output, the message box (PLAY-013), or the marks in the input (PLAY-014).

Why: RH2009 reports one number for a member; the notes show where it comes from. A user who only formats sees the page as before, and one who wants the notes for the code on the screen need not format it again.

Example — on load, the checkbox is unticked, and the output shows the example of PLAY-003 without notes. Ticking it shows, once the download of PLAY-023 is done, the note `Add: total 0` left of the line `    public int Add(int a, int b)`; unticking it removes the note.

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
- the operator that is counted, for a sequence of logical operators or of pattern combinators, such as `&&`, `||`, `&`, or `or`; the token is the operator that starts the sequence;
- `goto`, in each form of the statement; the token is the `goto`;
- `recursion` for a member that calls itself; the token is the name of the called method in the first such call, the one whose name comes first in the source.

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
class Node
{
    public Node Parent;

    public Node Next()
    {
        return this;
    }

    public int Depth(int start)
    {
        return Parent.Next()
                     .Next()
                     .Depth(start + 1);
    }

    public int Kind(bool first, bool second, bool third)
    {
        return first
               && second
               || third
                   ? 1
                   : 0;
    }

    public int Choose(int value)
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
        return Parent.Walk(1)
                     .Walk(steps);
    }
}
```

The lines that carry notes:

```text
Next: total 0       |     public Node Next()
Depth: total 1      |     public int Depth(int start)
+1 recursion        |                      .Depth(start + 1);
Kind: total 3       |     public int Kind(bool first, bool second, bool third)
+1 &&               |                && second
+1 ||               |                || third
+1 ?:               |                    ? 1
Choose: total 1     |     public int Choose(int value)
+1 switch           |                      .Kind(true, false, true) switch
Fib: total 2        |     public int Fib(int n)
+1 recursion, +1 ?: |         return Fib(n - 1) > 0 ? 1 : 0;
Any: total 2        |     public bool Any(bool first, bool second, bool third)
+1 ||, +1 &&        |         return (first || second) && third;
Walk: total 1       |     public Node Walk(int steps)
+1 recursion        |         return Parent.Walk(1)
```

`Walk` calls itself twice; the one point stands at the call whose name comes first.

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
- on code that RH2009 does not judge because the compiler treats it as generated for its `[GeneratedCode]` attribute.

Code marked with `[GeneratedCode]` that RH2009 judges all the same MUST show its notes. The page MUST take this from what RH2009 does, not from a definition of its own.

For input that the formatter leaves unchanged because it holds unsupported syntax (PLAY-008) or code hidden in another build configuration (PLAY-009), the output pane MUST show the notes of the unchanged code. The message box MUST be the same as without the checkbox.

When the input has no syntax error and is not marked as generated, and the code holds no member that RH2009 judges, the page MUST show the line "This code has no member that RH2009 scores." Input with a syntax error or marked as generated MUST show only its message box, and none of the lines of this requirement, PLAY-023, and PLAY-024.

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

Example — the first inputs of PLAY-006 and of PLAY-015 show their message, no notes, and no line, also while the .NET types are downloading and after that download has failed (PLAY-023).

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

### PLAY-022 — The totals are those RH2009 computes for the code alone

The increments and totals MUST be those that RH2009 computes (RH2009-003) for the code the output shows, compiled as a file of its own:

- with the options of PLAY-005;
- against the .NET base class library that the page brings along;
- with the implicit usings of a .NET console project, and no others: `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Threading`, and `System.Threading.Tasks`.

The count depends on this compilation in two places: whether a `&`, `|`, or `^` is the logical operator of `bool`, and whether a call reaches the member itself. Where the compiler binds such an operator or call as it does in the user's project, it MUST count as it does there; where it cannot bind it, it MUST NOT count. A name is *unknown* to the page when an error of the compiler marks it and the compiler gives no declaration for it, or more than one that it cannot choose between. An error marks a name when it stands at the name itself or, in an expression, at a member access that ends in it, as `order.IsPaid`, also in parentheses or before a `!`. An error at the whole of a type `T.Item`, where `T` is a type parameter, or at the whole of `value?.Refresh`, where `value` has no type, marks no name. For a name that has to match another declaration — of an override, of an explicit interface implementation, or in a positional pattern on a type that is no tuple —, the error that nothing matches is enough.

What the error says, and whether the mistake is in the code itself, MUST make no difference: `override string Text(int i)` over a virtual `Text()` is an unknown name, and so is a member of a value without a type where an error marks that member. A name that no error marks is not unknown, whatever it stands for. This is a limit: where the compiler rejects an expression only as a whole, as a lambda on the right side of `??=`, it reports nothing for the names inside, so a declaration that only the page lacks goes unnoticed.

Why: The visualizer explains RH2009's number, so it has to show that number. RH2009 needs the types of the code to tell a logical `&` from a bit operation and to recognize a call of the member itself; the page can know the types of .NET, but not what stands outside the code it was given: the types of a package, of another framework such as ASP.NET Core, or of another file, the other part of a partial type, the project's own global usings, and its preprocessor symbols. Most projects have the implicit usings, so pasted code often lacks those `using` directives.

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

Example — `Framework` also has the total 1 without any `using` directive, because of the implicit usings:

```csharp
class C
{
    bool Framework(List<int> values, bool strict)
    {
        return values.Any() & strict;
    }
}
```

Example — `Timer` is a type of `System.Timers` and of the implicit using `System.Threading`, so the name is ambiguous and unknown:

```csharp
using System.Timers;

class C
{
    bool Tick(Timer timer, bool strict)
    {
        return timer.Enabled & strict;
    }
}
```

shows `Tick: total 0` and the line of PLAY-024; RH2009 counts 1 in a project without implicit usings.

### PLAY-023 — The .NET types are downloaded when they are first needed

The page MUST NOT download the .NET type information of PLAY-022 before the checkbox of PLAY-016 is ticked for the first time, and MUST NOT download it again while it is downloading or after it has been loaded, until the page is loaded anew. It MUST come from the site that serves the page, not from another origin.

From the tick that starts the download until the notes are shown or the download fails, the page MUST show the line "Loading .NET type information…" and no notes; the notes MUST appear without a further action. The page MUST stay usable during the download; the first count behind it may block the page, as formatting does. When the download fails, the page MUST show the line "The .NET type information could not be loaded, so the complexity is not shown." and no notes, and ticking the checkbox again MUST start the download again.

The page MUST NOT show either line where no notes would follow: input with a syntax error or marked as generated shows its message box alone (PLAY-021), and code without any member that has a body or an initializer to score (RH2009-002, RH2009-005, RH2009-007) shows only the line "This code has no member that RH2009 scores." Whether `[GeneratedCode]` keeps a member from being scored is known only with the type information, so code whose members are all marked MUST show the line of this requirement first, and that of PLAY-021 once the type information is there.

Why: The type information is a few megabytes that a visitor who only formats never needs. Notes without it would show wrong totals, so none are shown until it is there, and the line says why, also while the first count runs. A line about the download is of no use where no notes would follow it. Fetching it from the page's own site tells no third party that the page is used (PLAY-001).

Example — ticking the checkbox for the first time shows the line "Loading .NET type information…" below the button. While it is shown, the user can edit the input and press "Format", which replaces the output as usual. When the download is done, the line stays until the notes of the code the output then shows appear. Unticking and ticking the checkbox afterwards shows the notes at once.

Example — the download fails: the line "The .NET type information could not be loaded, so the complexity is not shown." replaces the first one. Unticking the checkbox removes it; ticking it again shows "Loading .NET type information…" again.

Example — while the type information is downloading, and after the download has failed:

| Input | Shown below the button |
|---|---|
| the first input of PLAY-006 or of PLAY-015 | the message box only |
| the last example of PLAY-021, without a member to score | only "This code has no member that RH2009 scores." |
| the first example of PLAY-021 without `Second`, so that every member is marked | the line of this requirement; once the type information is there, "This code has no member that RH2009 scores." |
| the input of PLAY-008's example | the message box, and the line of this requirement below it |

### PLAY-024 — A line says that a total can differ

While the page shows complexity notes, it MUST show the line "Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project." exactly when both hold:

- the code uses an unknown name (PLAY-022), anywhere in it;
- the scored part of a member that RH2009 judges holds a `&`, `|`, or `^`, or a call by the member's own name, that the compiler does not resolve and that is under none of the five exceptions below.

The compiler *resolves* an operator or a call when it reports the one operator or method that is used, or leaves that choice to run time because a value is `dynamic`. A *call by the member's own name* is an invocation whose method name is the one by which a call reaches the judged method or local function, on any receiver or none. An explicit interface implementation has no such name: a call reaches only the method of the interface, so no call in it is one by its own name. Why the operator or call is not resolved, whether it has to do with the unknown name, and whether a declaration of that name would change the total MUST make no difference: in doubt, the line is shown.

The exceptions go by the type the compiler reports for an operand and by how the operand or the call is written:

- **An operand that cannot be a `bool`.** An operator does not cause the line when the compiler reports for one of its operands a built-in type of C# other than `bool` — a numeric type, `char`, `string`, `object`, or `dynamic` —, an enum that it knows, or the nullable form of such a type. `~` on such an operand gives such an operand again, and so does each of the three operators that has one. Any other reported type, such as a class, a struct, or a type parameter, MUST NOT count as one that cannot be a `bool`.
- **Both operands are values of the same undeclared type**, as enum flags are. An operand is a value of the undeclared type `T` when the compiler reports the type `T` or `T?` for it, as for a variable declared with it, or when it is written as `T.Member` with an unknown name `T`, also where a variable or property of the code has the same name as its type. `~` on such a value, and one of the three operators on two of them, gives such a value again. The type goes by its name: the name the compiler reports for a variable's type, and the name the code writes in front of the `.` in `T.Member`. Two operands have the same undeclared type only where these names are equal; where they differ, the line is shown in doubt, also when both names mean one type.
- **The result is compared with a number**, by `==`, `!=`, `<`, `<=`, `>`, `>=`, or an `is` or `is not` with a constant. A `&`, `|`, or `^` that is itself an operand of the compared one, directly or through parentheses, `~`, and other such operators, belongs to the same test and does not cause the line either; one that stands elsewhere inside an operand, as in the argument of a call or in a lambda, is not excepted by it.
- **The recursion counts already.** A call does not cause the line when the compiler resolves another call in the scored part to the member itself, because recursion gives one point however many calls there are.
- **The call is on `base`.** A call does not cause the line when its receiver is the keyword `base` itself, as in `base.OnLoad(e)`. A call on a value that comes from `base`, as in `base.Child.Load(id)`, is not such a call.

Each operator is judged on its own: one that has an excepted operator, or a comparison of its result, as an operand causes the line unless it is under an exception itself.

Why: An unneeded line does little harm, and a wrong total without one misleads. Whether a declaration that the page does not have would change a total can only be guessed by predicting what the compiler would make of it, and such a guess fails for one shape after the other. What the compiler reports for the one operator or call, and how its operands are written, can be read off. Without an unknown name, an operator or call that is not resolved is a mistake in the code itself, which the project has too, except within the limit that PLAY-022 states for a name that no error marks, or where the code uses a missing declaration without writing its name, as an indexer in the other part of a partial type. The total can be too low, and, where an operator that is not resolved splits a sequence, too high.

The exceptions keep the line away from common code whose total never differs, or, for the second one, hardly ever: `&` with a number, the usual ways to test and combine enum flags, whose enum often stands in another file, and an override that calls the method of its base class, which often comes from a package. A call on `base` never reaches the member itself, whatever the base class declares. The page cannot tell an undeclared enum from an undeclared class with static members of type `bool`, or from one that acts as a `bool`; for such a class, the line is missing although the total can differ. That is rare, and the line at every test of a flag would not be read. A class or a struct is not under the first exception, because it can have a conversion to `bool`, also one from a base type the page does not know; a type parameter is not, because the compiler also reports it for a generic call whose type argument it could not infer.

Example — `Order` and `Entity` are not declared in the code; `Package` in the example of PLAY-022 shows the line, and so does each of these methods on its own:

```csharp
using System.Collections.Generic;

class C : Entity
{
    private Order _order;

    int Find(Order order)
    {
        return order.Find(1);
    }

    void Visit(Order order)
    {
        Visit(order.Next);
    }

    bool Extended(List<int> values, bool strict)
    {
        return values.IsSorted() & strict;
    }

    bool Inherited(bool strict)
    {
        return IsPaid & strict;
    }

    bool Higher(Order order, bool a, bool b, bool c, bool d)
    {
        return (a & b) & order.IsPaid & (c & d);
    }

    bool Compared(Order order)
    {
        return (order.Lines == 0) & (order.Open > 1);
    }
}
```

- `Find`: a call by the member's own name on an object of unknown type.
- `Visit`: the argument has an unknown type, so the call is not resolved; the total is 0, while RH2009 counts 1 in the project.
- `Extended`: `IsSorted` is an extension method that the code does not declare.
- `Inherited`: `IsPaid` comes from the unknown base class.
- `Higher`: the total is 2, while RH2009 counts 1 in a project whose `Order.IsPaid` is a `bool`, because there all `&` are one sequence.
- `Compared`: the comparisons are the operands of the `&`; its own result is not compared with a number.

Example — the unknown name can stand far from the operator or call. `Collection` is unknown without `using System.Collections.ObjectModel;`, so this code shows the line and `Mark: total 1`; with the directive, it shows `Mark: total 2` and no line:

```csharp
class Node
{
    public NodeCollection Children { get; }

    bool Mark(bool strict)
    {
        foreach (var child in Children)
        {
            child.Mark(strict);
        }

        return strict;
    }
}

class NodeCollection : Collection<Node>;
```

Example — what the simple rule costs: each of these methods on its own shows the line, although no declaration of `Order` changes its total:

```csharp
class C
{
    private Order _order;

    bool Same(Order order, bool a, bool b)
    {
        return (a & b) & order.IsPaid;
    }

    int Text(int value)
    {
        return Text("a");
    }

    int Load(int id)
    {
        return _order.Load(id, true);
    }
}
```

- `Same`: with `IsPaid` as a `bool`, both `&` are one sequence, so the total is 1 either way.
- `Text`: the call has a wrong argument, and the unknown names stand elsewhere in the code.
- `Load`: a call with two arguments cannot reach the method, which has one parameter.

Example — without an unknown name in the code, an operator or a call that is not resolved does not cause the line:

```csharp
class C
{
    int Text(int value)
    {
        return Text("a");
    }

    object Empty(bool strict)
    {
        var value = null;

        return value & strict;
    }
}
```

The compiler cannot infer the type of `value`, but it finds its declaration, so the name is not unknown.

The same holds for a member of such a value where no error marks it. This code does not show the line, because the compiler reports its error where `value` is declared and none for `Refresh`:

```csharp
class C
{
    object Read(bool strict)
    {
        var value = null;

        value.Refresh();

        return value & strict;
    }
}
```

With `"a".Refresh();` in place of `value.Refresh();`, the code shows the line: the compiler knows the type `string` and reports that it finds no `Refresh`. With `value.Refresh;`, it shows the line too, in doubt: the compiler reports at `value.Refresh` that this is no statement.

Example — the limit of PLAY-022: with `Settings` in another file, this code shows `Set: total 0` and not the line, although RH2009 counts 1 where `Settings.Enabled` is a `bool`. The compiler reports only that `??=` does not fit the lambda:

```csharp
using System;

class C
{
    private Func<string, bool> _isOn;

    void Set(bool strict)
    {
        _isOn ??= name => Settings.Enabled & strict;
    }
}
```

With `=` in place of `??=`, the compiler reports `Settings`, and the code shows the line.

Example — the code

```csharp
class C
{
    private Order _order;

    int Count(Order order)
    {
        return order.Lines;
    }

    bool And(Order order, bool a, bool b)
    {
        return order.IsPaid && (a & b);
    }

    object Late(Order order, dynamic item, bool strict)
    {
        return item & strict;
    }

    int Find(int id)
    {
        return Find(id - 1) + _order.Find(id);
    }
}
```

does not show the line:

- `Count` uses an unknown type, but holds neither such an operator nor a call by its own name.
- `And`: the `&` is resolved, and `&&` counts whatever its operands are.
- `Late`: the compiler leaves the operator to run time, as it does in the project.
- `Find`: its first call already gives the one point for recursion.

Example — an operand that cannot be a `bool`: `Order` is not declared, and none of these methods shows the line:

```csharp
using System;

class C
{
    bool Flag(Order order)
    {
        return (order.Flags & 4) != 0;
    }

    object Number(Order order, int mask)
    {
        return mask & order.Flags;
    }

    object Chain(Order order)
    {
        return order.Flags & 4 | order.More;
    }

    object Day(Order order, DayOfWeek day)
    {
        return day | order.Day;
    }
}
```

- `Flag`, `Number`: a `&` with a number is never the logical operator of `bool`, whatever `Flags` is.
- `Chain`: `order.Flags & 4` has the operand 4, so it cannot be a `bool` either, and is an operand of the `|`.
- `Day`: the compiler knows `DayOfWeek` as an enum.

The other side: `Order` and `Entity` are not declared, and each of these methods on its own shows the line:

```csharp
using System;

class C : Entity
{
    object Date(Order order, DateTime date)
    {
        return date & order.Date;
    }

    object Based(C other, bool strict)
    {
        return other & strict;
    }

    object Generic<T>(T own, Order order)
    {
        return own & order.IsPaid;
    }

    object Unknown(Order order)
    {
        return order.Flags & order.Mask;
    }
}
```

- `Date`: `DateTime` is a struct, not one of the built-in types.
- `Based`: the compiler knows `C`, but its unknown base class can declare a conversion to `bool`.
- `Generic`: the compiler reports a type parameter.
- `Unknown`: the compiler reports no type for either operand, and the result is not compared.

Example — the other side of the recursion that counts already: the compiler resolves no call of `Next`, so two calls by its name show the line, with the total 0:

```csharp
class C
{
    private Order _order;

    int Next(int id)
    {
        return _order.Next(id) + _order.Next(id + 1);
    }
}
```

Example — a call on `base`: `Window` is not declared, and the code shows `OnLoad: total 0` and not the line:

```csharp
using System;

class C : Window
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
    }
}
```

The other side: `Window` and `Order` are not declared, and each of these methods on its own shows the line, with the total 0:

```csharp
class C : Window
{
    private Order _order;

    void Load(int id)
    {
        _order.Load(id);
    }

    void Open(int id)
    {
        base.Child.Open(id);
    }

    void Show(Order order)
    {
        base.Show(order);
        Show(order.Next);
    }
}
```

- `Load`: the receiver is a value of unknown type, not `base`.
- `Open`: the receiver is `base.Child`, a value of unknown type, which can be a `C`.
- `Show`: the call on `base` causes no line, but the second call does; its argument has an unknown type.

Example — an explicit interface implementation: `Order` is not declared, and the code shows `IOrders.Find: total 0` and not the line:

```csharp
interface IOrders
{
    int Find(int id);
}

class C : IOrders
{
    private Order _order;

    int IOrders.Find(int id)
    {
        return _order.Find(id);
    }
}
```

The other side: with `public int Find(int id)` in place of `int IOrders.Find(int id)`, the code shows the line, because a call by the name `Find` can reach the method.

Example — enum flags: neither `Kind` nor `Order` is declared, and none of these methods shows the line. Each has the total 0, as in a project where `Kind` is an enum:

```csharp
class C
{
    bool Number(Kind kind)
    {
        return (kind & Kind.A) != 0;
    }

    bool Same(Kind kind)
    {
        return (kind & Kind.A) == Kind.A;
    }

    Kind Members()
    {
        return Kind.A | Kind.B | Kind.C;
    }

    Kind Variables(Kind first, Kind second)
    {
        return first ^ second;
    }

    Kind Without(Kind kind)
    {
        return kind & ~(Kind.A | Kind.B);
    }

    bool Unknown(Order order)
    {
        return ((order.Flags | order.More) & order.Mask) != 0;
    }

    bool Pattern(Kind kind)
    {
        return (kind & Kind.A) is 0;
    }
}
```

- `Number`, `Pattern`: the result is compared with a number.
- `Same`: `kind` is a variable of the type `Kind`, and `Kind.A` a member of it.
- `Members`: `Kind.A | Kind.B` is a value of `Kind` again, and so is `Kind.C`.
- `Variables`: both are variables of the type `Kind`.
- `Without`: `~` on a value of `Kind` gives a value of `Kind`.
- `Unknown`: nothing says which type `order.Flags` has, but the result of the `&` is compared with a number, and the `|` is its operand.

The line is not shown either where a property has the name of its type:

```csharp
class C
{
    public Kind Kind { get; set; }

    bool IsA()
    {
        return (Kind & Kind.A) == Kind.A;
    }
}
```

Example — the other side of enum flags: `Kind`, `Order`, and `Settings` are not declared, and each of these methods on its own shows the line, with the total 0:

```csharp
class C
{
    bool Setting(bool strict)
    {
        return strict & Settings.Enabled;
    }

    bool Members(Order order)
    {
        return order.IsPaid & order.IsOpen;
    }

    bool Mixed(Order order)
    {
        return (order.Kind & Kind.A) == Kind.A;
    }

    bool Checked(Kind kind, bool strict)
    {
        return (kind & Kind.A) != 0 & strict;
    }

    bool Nested(bool strict)
    {
        return strict & (Settings.Enabled | Settings.Visible);
    }

    bool Argument(Order order, bool strict)
    {
        return (order.Get(strict & order.IsPaid) & order.Mask) != 0;
    }
}
```

- `Setting`: the compiler reports `bool` for `strict`, so the operands are not of the same undeclared type; RH2009 counts 1 where `Settings.Enabled` is a `bool`.
- `Members`: `order` is a variable and not a type, so nothing says that its two members have the same type; RH2009 counts 1 where both are a `bool`.
- `Mixed`: nothing says that `order.Kind` has the type `Kind`, and `Kind.A` is not a number.
- `Checked`: the first `&` is compared with a number, but the second combines that comparison with a `bool`; RH2009 counts 1 for it in the project.
- `Nested`: the `|` alone causes no line, but the `&` has a `bool` as its other operand; RH2009 counts 2 where both settings are a `bool`.
- `Argument`: the second `&` is compared with a number, but the first stands in the argument of a call and is not its operand; RH2009 counts 1 where `IsPaid` is a `bool`.

Example — two names for one undeclared type: `Kind` is not declared, and this code shows the line, although the total is 0 where `Kind` is an enum. The compiler reports the type of `kind` as `Kind`, and the code writes `global::Kind`:

```csharp
class C
{
    bool IsA(Kind kind)
    {
        return (kind & global::Kind.A) == global::Kind.A;
    }
}
```

With `Kind.A` in place of `global::Kind.A`, the code does not show the line. An alias of the undeclared type, and a namespace that the code writes only in part, also give two names.

Example — what the exception for values of the same undeclared type costs: with `Settings` in another file, this code shows `Settled: total 0` and not the line, although RH2009 counts 1 where both members are a `bool`:

```csharp
class C
{
    bool Settled()
    {
        return Settings.Enabled & Settings.Visible;
    }
}
```

Example — a total that differs without an unknown name does not cause the line: another file holds the other part of `C`, with `int Get(string value)`.

```csharp
partial class C
{
    int Get(object value)
    {
        return Get("a");
    }
}
```

shows `Get: total 1` and not the line, although RH2009 counts 0 in the project; the page cannot see that anything is missing. The same holds for code that `#if NET` excludes on the page and not in the project.

Example — an operator, a call, or a type that the compiler reports is taken as reported, also where a missing declaration makes it choose another overload. `Order` is not declared:

```csharp
class C
{
    T Id<T>(T value)
    {
        return value;
    }

    int Pick(object value)
    {
        return 1;
    }

    bool Pick(bool value)
    {
        return value;
    }

    object Chosen(Order order, bool strict)
    {
        return Pick(Id(order.IsPaid)) & strict;
    }
}
```

shows `Chosen: total 0` and not the line, although RH2009 counts 1 where `IsPaid` is a `bool`: the compiler resolves the call to `Pick(object)`, so it reports `int` for the first operand.

### PLAY-025 — The lines about the complexity stand below the button

The lines of PLAY-021, PLAY-023, and PLAY-024 MUST be shown below the "Format" button, only while the checkbox of PLAY-016 is ticked, and outside the message box of PLAY-013; when the message box is shown too, the line MUST stand below it. The lines MUST be announced to assistive technology as a status, not as an alert, and assistive technology MUST be able to read every note in full, also one that the margin cuts off (PLAY-017). The margin MUST have the accessible name `Cognitive complexity`, so that a screen reader says it together with the current line of notes when the margin gets the focus.

Why: The message box says that the input was left unchanged, which these lines do not; they explain what the notes show or why there are none. Such a line answers something the user just did and need not interrupt a screen reader. That the input was left unchanged matters most, so the message box comes first. Without a name for the margin, a screen reader would say `+1 if` without telling what it is about.

Example — with the checkbox ticked, the code of PLAY-024's first example shows the line below the button and no message box. Unticking the checkbox removes the line.

Example — in the first example of PLAY-017, the second press of Tab from the input makes a screen reader say `Cognitive complexity` and `_step: total 0`; its own words for the kind of element can stand between them.

Example — with the checkbox ticked, the input of PLAY-008's example with a further method `bool Package(Order order, bool strict) { return order.IsPaid & strict; }` shows the message box, and the line of PLAY-024 below it.
