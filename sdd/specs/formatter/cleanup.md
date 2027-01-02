# Formatter — Cleanup

| | |
|---|---|
| ID prefix | FMT-CLEAN |
| Status | Active |
| Code owners | `CleanupPhase`, `EndOfLineWhitespace` |
| Uses | FMT-BLANK-007, FMT-BLANK-008, FMT-BREAK-029, FMT-BREAK-031, FMT-DOC-001, FMT-DOC-003, FMT-DOC-006, FMT-DOC-011, FMT-DOC-012, FMT-DOC-013, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-005, FMT-PIPE-010, FMT-PIPE-018, FMT-PIPE-023, FMT-PIPE-028, FMT-PIPE-029, FMT-PIPE-030, FMT-PIPE-032, FMT-PIPE-035, FMT-PIPE-037, FMT-PIPE-043, FMT-PIPE-044, FMT-REGION-004, FMT-REGION-007, FMT-SPACE-001, FMT-STRUCT-004, FMT-STRUCT-021, FMT-STRUCT-026, FMT-STRUCT-028, FMT-STRUCT-031, FMT-TAB-001, FMT-TAB-002, FMT-TAB-003, FMT-USING-013, RH5602-001, RH5603-001 |

This spec covers `CleanupPhase`: the removal of whitespace that ends a line, a line of a directive, of a comment, and of disabled text included, and the removal of the line breaks and whitespace at the end of a file, whatever the file ends with.

## Non-goals

- Collapsing runs of blank lines (FMT-BLANK-014) and deciding where blank lines go — the phase only removes whitespace on a blank line, never the line itself, except at the end of the file.
- Indentation and the gaps between tokens on a line — FMT-INDENT and FMT-SPACE decide them before this phase runs.
- Replacing tabs — FMT-TAB replaces those in the whitespace of the code, between the tokens of a directive, and in the text of a `#region` or `#endregion` in the preparation phase. A tab at the end of the text of any other directive, of a line of a comment, or of a line of disabled text is not replaced there; this phase removes it (FMT-CLEAN-011, FMT-CLEAN-012, FMT-CLEAN-013).
- The separator between `///` and the text behind it (FMT-DOC-005).
- Which character sequence a line break uses (FMT-PIPE-007, FMT-EOL).
- Comments and disabled text that a code fix writes back as they stand in the document: those above the construct it formats (FMT-PIPE-018), disabled text inside it (FMT-PIPE-043), and the comments of a using block (FMT-PIPE-030).

## Requirements

### FMT-CLEAN-001 — No whitespace before a line break

The formatter MUST remove the whitespace trivia between a token and the line break that ends its line, and the whitespace on a line that holds nothing else. This MUST hold whether the line break is part of the token's own trailing trivia or the first trivia of the following token.

Which component removes it is FMT-CLEAN-010. The end of a directive's line is FMT-CLEAN-011, that of a comment's line FMT-CLEAN-012, and that of a line of disabled text FMT-CLEAN-013.

Why: Trailing whitespace is invisible, carries no meaning, and shows up as noise in every diff that touches the line. A line break an earlier phase moved into the next token's leading trivia must not let the whitespace in front of it escape.

Example — not shown as blocks because the difference is trailing whitespace: in

```csharp
class C
{
    void M()
    {
        int x = 1;

        int y = 2;
    }
}
```

when `int x = 1;` is followed by three spaces and the blank line consists of eight spaces, both runs of spaces are removed and the blank line stays as an empty line.

### FMT-CLEAN-002 — Tabs in whitespace become four spaces each

Status: Retired — tabs in whitespace are replaced in the first phase of the pipeline, before any phase measures a column; FMT-TAB-001 states the unchanged rule.

### FMT-CLEAN-003 — Tabs inside directives become four spaces each

Status: Retired — tabs between the tokens of a directive are replaced in the first phase of the pipeline; FMT-TAB-002 states the unchanged rule.

### FMT-CLEAN-004 — Literals and the text inside comments and disabled text are not cleaned

The formatter MUST NOT remove whitespace that is part of the text of a string or character literal (regular, verbatim, interpolated, or raw), also at the end of a line, apart from the whitespace at the end of a directive's line that is part of the text of a literal that is not closed (FMT-CLEAN-011). Inside a comment, a documentation comment, or disabled text, it MUST NOT remove whitespace that has other text behind it on its line; the whitespace at the end of a line there is decided by FMT-CLEAN-011, FMT-CLEAN-012, and FMT-CLEAN-013. That tabs inside such text are kept is FMT-TAB-003.

Why: These are user-authored content (FMT-PIPE-002). A run of spaces inside a literal is part of the program's value, wherever on its line it stands, and inside a comment or disabled text it may be deliberate alignment. At the end of a line of a comment or of disabled text there is nothing to align.

Example — `···` stands for three spaces at the end of a line; those of the literal stay, and so does every run of spaces inside a line:

```csharp
class C
{
    // a   b···
    /* c   d···
       e   f */
    string s = "g   h";
    string t = @"i   j···
k";
}
```

```csharp
class C
{
    // a   b
    /* c   d
       e   f */
    string s = "g   h";
    string t = @"i   j···
k";
}
```

### FMT-CLEAN-005 — The file does not end with a line break or whitespace

The formatter MUST remove the line breaks and whitespace-only lines that end a file and the whitespace trivia that ends the file, so the file ends with the text of its last token, or of the comment or directive that follows it (FMT-CLEAN-006, FMT-CLEAN-007). Whitespace in front of a comment that follows the last token, such as the space in `} /* c */`, does not end the file and stays. Whitespace trivia that ends the file MUST be removed whether or not a line break follows it: a file without a final line break gives the same output as the same file with one.

The removal does not depend on what holds a line break in the syntax tree. A line break that ends the file is removed as trivia behind the last token or comment, as the line break that ends a directive (FMT-CLEAN-007), and as the line break that ends the last line of a `///` comment (FMT-CLEAN-006) alike, in a file with tokens and in one without.

This holds wherever that whitespace trivia stands: directly behind the last token, behind a block comment that follows the last token on its line, and behind a block comment on a line of its own after the last token, also in a file that holds no token but comments. The file then ends with the comment's text, and the line breaks in front of a comment on a line of its own stay (FMT-CLEAN-006). A byte order mark at the start of the text stays (FMT-CLEAN-009).

The condition is that nothing but whitespace trivia and line breaks follows the whitespace up to the end of the file. Whitespace between two tokens or between a token and a comment on a line that continues is not covered; the gaps on a line are FMT-SPACE's. Whitespace that is part of a comment's or a directive's text is not whitespace trivia and is not covered either, and neither is whitespace inside a `///` comment that the compiler reads as trivia, such as that inside a tag that is not closed. Whitespace at the end of a directive's line is FMT-CLEAN-011's, and that at the end of a comment's line FMT-CLEAN-012's, also where that line ends the file.

Why: The formatter applies one fixed end-of-file shape, so a file never differs from its formatted form only in its trailing newlines or the invisible whitespace in front of them.

Example:

```csharp
class C
{
    int x;
}


```

```csharp
class C
{
    int x;
}
```

Example — not shown as blocks because the difference is trailing whitespace and the missing final line break: in

```csharp
class C
{
    int x;
}
```

when the file ends with `}` followed by three spaces and no line break, the three spaces are removed and the file ends with `}`, exactly as when `}` is followed by three spaces and a line break. The same holds in a file with CRLF line breaks, and when the three spaces are a tab, which the preparation phase has already replaced with four spaces (FMT-TAB-001). When the last line is `} /* c */` followed by three spaces and no line break, the file ends with `} /* c */`; when the file ends with `}`, a blank line, and `/* end */` followed by three spaces and no line break, it ends with `}`, the blank line, and `/* end */`; a file that holds nothing but `/* only */` followed by three spaces ends with `/* only */`.

On the other side of the condition: in `int y = x + 1;` as the last statement of a method, the space behind `=`, which ends the trailing whitespace trivia of `=` with code following on the line, and every other gap on the line stay, and in a file that ends with `}`, a blank line, and `// a  b`, the two spaces inside the comment stay (FMT-CLEAN-004).

### FMT-CLEAN-006 — A trailing comment keeps its own line

When comments follow the last token of a file, the formatter MUST keep the line breaks between that token and the comments and MUST remove only the line breaks after the last comment. This holds for every kind of comment, documentation comments included: the line break that ends the last line of a `///` comment at the end of the file is removed as the one behind a `//` comment is, although the compiler reads it as part of the documentation comment, and the line breaks between the lines of the comment stay. The whitespace at the end of the comment's last line is FMT-CLEAN-012's, whichever part of the comment holds it — its text, or a tag, an attribute, or another piece of XML that is not closed there. A last line that holds nothing but whitespace behind `///` stays as a bare `///`: only the line breaks behind the comment are removed, never one of its lines.

Why: Removing the last token's line break would join the comment onto the code line, which turns a block comment into a trailing comment and, for a single-line comment, changes what the reader sees as belonging to the last line of code. The line break behind the last comment separates it from nothing, whichever kind the comment is; a `///` comment that kept its own would be the one file end that RH5603 reports on formatted code.

Example:

```csharp
class C
{
    int x;
}

// end

```

```csharp
class C
{
    int x;
}

// end
```

Example — a documentation comment that ends the file; `⏎` marks the line breaks at the end of the file, and the second block ends with `y`:

```csharp
class C
{
    int x;
}

/// x
/// y⏎
⏎
```

```csharp
class C
{
    int x;
}

/// x
/// y
```

Example — not shown as blocks because the difference is the final line break: a file that holds nothing but `/// x` and a line break ends with `/// x`. A file whose last line is `/// x`, `/// <summary`, or `///`, followed by three spaces and a line break, ends with `/// x`, `/// <summary`, or `///`.

### FMT-CLEAN-007 — A directive that ends a file keeps its own line but not its line break

When a preprocessor directive is the last thing in a file apart from whitespace and line breaks, the formatter MUST remove the line break that ends that directive, together with the blank lines after it, so the file ends with the last character of the directive's line. It MUST keep the line break in front of the directive — behind the file's last token, a comment, another directive, or disabled text — and every directive in front of the last one MUST keep its line break.

This holds for every directive, whatever its line ends with: a token, message text, text the compiler skips, or a `//` comment. It holds in the same way in a file that contains no token: it does not matter whether code stands in front of the directive. A file with a syntax error stays untouched, the line breaks at its end included (FMT-PIPE-005). An active `#error` is such an error, and so is a missing `#endif`; disabled text therefore never ends a file the formatter changes. The whitespace at the end of a directive's line is FMT-CLEAN-011's.

Why: A directive needs a line of its own, but the end of the file ends that line as well as a line break does: the compiler accepts a directive on the last line without one. Only the line break in front of the directive separates it from other text; without it, a trailing `#pragma` would join the closing brace, which the compiler rejects. So the final line break of a directive carries no more than that of a token, and the file ends as every other file does (FMT-CLEAN-005). RH5603 reports the line break there too (RH5603-001), so keeping it would leave a diagnostic on formatted code.

Example — in every example of this requirement, `⏎` marks the line breaks at the end of the file; where a block shows none, the file ends with its last character. The directive's line break and the blank lines behind it are removed, and the blank line in front of the directive stays:

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591⏎
⏎
⏎
```

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591
```

Example — a comment on the directive's line ends the file:

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
```

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end
```

Example — an `#endif` behind disabled text; the line breaks in front of `#if`, in front of the disabled text, and in front of `#endif` stay:

```csharp
class C
{
    int x;
}
#if NEVER
int ignored;
#endif⏎
```

```csharp
class C
{
    int x;
}
#if NEVER
int ignored;
#endif
```

Example — a file that holds only directives; the line break and the blank line between the two stay:

```csharp
#nullable enable

#pragma warning restore CS1591⏎
⏎
⏎
```

```csharp
#nullable enable

#pragma warning restore CS1591
```

Example — not shown as blocks because the difference is whitespace: a file that holds `#pragma warning disable CS1591`, a line break, and a last line of three spaces without a line break ends with `CS1591`.

Example — an active `#error` is a syntax error, so the file is returned unchanged:

```csharp
class C
{
    int x;
}

#error Text⏎
⏎
```

### FMT-CLEAN-008 — A node-level root does not end with a line break

When `FormatNode`, `FormatNodeInDocumentAsync`, or `FormatNodeInDocumentWithContextAsync` formats a root other than a compilation unit, the formatter MUST remove the line breaks at the end of the root's last token. This holds for every such root, also for a node that `FormatNode` is given while it is part of a tree, because each of them is formatted as a root without a parent (FMT-PIPE-023). The end of a compilation unit is the end of its file, which FMT-CLEAN-005 covers.

Why: A detached root has no following token, so it is treated like the end of a file. The caller of `FormatNode` inserts the node into its target and decides what follows it. The node-in-document entry points restore the target's original trailing trivia instead (FMT-PIPE-010).

Example — `FormatNode` on the statement `Call(1, 2);` inside a method body returns `        Call(1, 2);` without the line break that ends the statement's line in the tree.

### FMT-CLEAN-009 — The byte order mark is kept

The formatter MUST keep a byte order mark at the start of the text. This holds also when the first line holds nothing but the byte order mark and white space: the blank lines before the first line are removed (FMT-BLANK-007), and the byte order mark stays at the start of the text.

Only a `U+FEFF` at the start of the text is a byte order mark. A `U+FEFF` on a line that holds nothing but white space anywhere else in the text is white space of that line: it is removed with the line's white space (FMT-CLEAN-001), and with the line itself where the formatter removes that blank line, such as a blank line directly before a closing brace (FMT-BLANK-007) or before `else` (FMT-BLANK-008).

This requirement covers a `U+FEFF` at the start of the text and one on a line that holds nothing but white space; a `U+FEFF` that starts the white space in front of a token on a later line is not covered.

Why: Removing or adding a byte order mark changes the file's encoding signature, which tools and compilers may depend on; cleanup only removes whitespace and line breaks. The byte order mark is not white space of the first line, even where the parser reads it as white-space trivia. Anywhere else, `U+FEFF` is no encoding signature but the zero-width no-break space, which the parser reads as white space, so a blank line that holds it is still a blank line.

Example — the text `U+FEFF`, a line break, and `class C{int x;}` becomes `U+FEFF` followed directly by `class C`, then `{`, `    int x;`, and `}` on lines of their own. The same holds when white space follows the byte order mark on the first line or further blank lines follow that line, and a text that holds nothing but the byte order mark and a line break keeps the byte order mark.

Example — elsewhere in the text: in `int x = 0;`, a line holding only `U+FEFF`, `x++;` inside a method body, the line stays an empty line without the `U+FEFF`; in `}`, a line holding only `U+FEFF`, `else`, the line is removed together with the `U+FEFF`, and `else` follows `}` directly.

### FMT-CLEAN-010 — The cleanup phase alone removes whitespace in front of a line break in the pipeline

Within a run of the formatting pipeline, `CleanupPhase` MUST be the only phase that removes the whitespace FMT-CLEAN-001 removes behind a token or a comment: whitespace trivia that stands directly in front of an end-of-line trivia in the same trivia list, or last in a token's trailing trivia when the leading trivia of the token behind it starts with an end-of-line trivia, in a gap that holds a line break in the pipeline's output. Every phase before it — the structural transforms and the documentation-comment phase included — MUST keep that whitespace, whether the line break is in the phase's input, is written by the phase itself, or is written only by a later phase. The one exception inside the pipeline is the using-directive phase, below.

The condition is a line break that the gap holds in the pipeline's output. A gap that holds no line break there is not decided by this requirement: a phase that removes a line break together with the whitespace in front of it joins two lines (FMT-BREAK-031), and the spaces in a gap on one line are the horizontal-spacing phase's (FMT-SPACE-001). Whitespace that starts a line, in front of its first token or comment, whitespace on a line that holds nothing else, and whitespace inside a directive or the text of a comment are not decided by this requirement either; the whitespace at the end of a directive's line is FMT-CLEAN-011's, and that at the end of a comment's line FMT-CLEAN-012's.

Nor is whitespace that a requirement of the structural phase removes together with a token the phase removes, also where a line break stands in that gap in the output: the requirement that removes the token decides what goes with it. That is the removed token's own trivia — the whitespace behind a removed `=>` (FMT-STRUCT-026), behind the `,` between two declarators of a split field (FMT-STRUCT-021), and around the `,` between two attributes of a split list (FMT-STRUCT-028) — and the whitespace that the removal takes from the gap in front of the token, as the whitespace behind a closing brace, or behind a comment, in front of a semicolon that FMT-STRUCT-031 removes from a later line. Whitespace in a gap whose tokens all stay is decided here. In

```csharp
class D
{
    int _x;
}
;

class E
{
    int _y;
}
```

with three spaces behind each closing brace, the structural phase removes the semicolon behind `D` and the three spaces behind its brace with it (FMT-STRUCT-031), so its output ends that line with `}`; it keeps the three spaces behind the brace of `E`, where no token is removed, and the cleanup phase removes them.

Two components remove the same whitespace themselves, because no cleanup phase runs after them on the path that needs it, and they keep doing so:

- The using-directive phase, when it rebuilds the trailing trivia of a directive in the block it orders, removes the whitespace at the end of that trivia in front of the line break it writes behind the directive, as in `using Foo;   using System;`. When it writes the line break of FMT-USING-013 in front of a comment that leads the block's new first directive, it removes the whitespace in front of that line break too, also behind the token in front of the block, as in `{ using Foo;`. `OrganizeUsingDirectivesInDocumentAsync` runs this phase alone, so its output is the block's final layout (FMT-PIPE-030); the phase removes the whitespace in every run, also inside the pipeline, where the cleanup phase would remove it too.
- The node-level entry points remove the whitespace in front of the line break that ends the target's trailing trivia, and in front of the line break that FMT-PIPE-029 writes behind the member in front of a split target. They write that trivia back after the pipeline has run, from the document rather than from the pipeline's output (FMT-PIPE-010, FMT-PIPE-029).

Why: One decision has one owner. A phase that removes the whitespace in front of a line break it writes, or in front of one a later phase will write, decides what the cleanup phase decides, and in the second case it predicts a later phase's line break (FMT-PIPE-001). Whitespace that ends a line decides nothing in the phases between: the spacing phase leaves the whitespace of a gap with a line break as it is (FMT-SPACE-001), and the indentation phase places lines by their first token. FMT-BREAK-029 states the same for the line-break phase. A component whose output no cleanup phase follows has to remove the whitespace itself, or it would be left in the output.

Example — not shown as blocks because the difference is trailing whitespace: in

```csharp
class C
{
    int A;   /// <summary>B</summary>
    int B;

    void M() => N();

    void N()
    {
    }
}
```

the documentation-comment phase moves the comment behind `int A;` onto a line of its own (FMT-DOC-001); its output keeps the three spaces behind `int A;`. The structural phase gives `M` a block body (FMT-STRUCT-004) and keeps the space behind `void M()`, in front of the `{` that the line-break phase later moves onto a line of its own. The final output holds neither:

```csharp
class C
{
    int A;

    /// <summary>
    /// B
    /// </summary>
    int B;

    void M()
    {
        N();
    }

    void N()
    {
    }
}
```

Example — not shown as blocks because the difference is trailing whitespace: the RH7201 code fix on `using Foo;   using System;`, followed by a blank line and `class C`, takes the output of `OrganizeUsingDirectivesInDocumentAsync`, which writes `using System;`, a blank line, and `using Foo;` on lines of their own; the three spaces behind `using Foo;` are not left at the end of its line, although no cleanup phase runs on that path.

### FMT-CLEAN-011 — No whitespace at the end of a directive line

The formatter MUST remove the whitespace between the last character of a preprocessor directive's line that is not whitespace and the end of that line, whether a line break or the end of the file ends it. Whitespace is every character the compiler reads as whitespace between two tokens, unless the character is part of an identifier's text (the third condition). What the last character belongs to does not matter: a token of the directive, the message text of the directive, text the compiler skips, or a `//` comment on the directive's line. Nor does it matter whether the compiler reads the whitespace as part of a text: whitespace at the end of a message, of a comment, or of the text of a token that is not an identifier is removed too. The spaces behind `"a` in a pragma the compiler does not know, whose string is not closed, are part of a token's own text, and so are the spaces behind `x` in `#:package x` in a branch the build does not compile, where everything behind `#:` is one token. Whitespace in front of that character — between two words of a message, or in front of a comment — is not covered.

The conditions are:

- **A directive's line.** The line holds a directive as the compiler reads it, active or in a branch the build does not compile. The directives in a conditional branch are directives, not disabled text; the lines between them are disabled text, which FMT-CLEAN-013 decides, and a line that only looks like a directive inside a comment or a literal belongs to that comment (FMT-CLEAN-012) or literal (FMT-CLEAN-004).
- **Not a region directive.** The end of a `#region` or `#endregion` line is the region phase's (FMT-REGION-004, FMT-REGION-007), which runs only when a whole document or syntax tree is formatted; the node-level entry points do not remove the whitespace at the end of these lines (FMT-PIPE-028).
- **Not a line a string can run over.** A directive in a branch the build does not compile keeps the whitespace at the end of its line where FMT-PIPE-044 keeps the line as written, in every run of the pipeline.
- **Not a character of an identifier.** A character that the compiler reads as part of an identifier's text belongs to the identifier and MUST stay as written, also where the same character is whitespace between two tokens. `U+FEFF` is such a character: directly behind an identifier, as in `#pragma warning disable CS0169` followed by `U+FEFF`, it is the identifier's last character and stays; behind a space, a number, or a string, or at the end of a message or a comment, it is no part of an identifier and is removed. Whitespace behind the identifier's last character is removed.

This holds in every run of the pipeline, also through the node-level entry points, for every directive in the code they write back from the pipeline's output. The leading trivia of their target is written back as it stands in the document, its directive lines included (FMT-PIPE-018).

`CleanupPhase` MUST be the one phase that removes this whitespace, and every phase before it MUST keep it: the preparation phase turns a tab behind the directive's last token into four spaces and keeps a tab at the end of the directive's text — a message, a comment, text the compiler skips, or a token's own text (FMT-TAB-002) —, and the cleanup phase removes both. The text of a region directive is none of these: the end of its line is the region phase's, as the second condition states.

Why: Whitespace at the end of a line is invisible, carries no meaning, and shows up as noise in every diff that touches the line, whatever the line holds (FMT-CLEAN-001). In a directive it stands in structured trivia, with no line break behind it in the same list, or at the end of a text, so removing whitespace trivia in front of line breaks does not reach it. The rule names the end of the line and not a list of directives, so a directive line reads like a `#region` line, which ends at its text. A comment on a directive's line follows the line it stands on, as the text behind `#endregion` does; the end of a comment on any other line is FMT-CLEAN-012's. The end of the text of a string that is not closed is no exception: such a string on a directive's line has no value a program reads, and RH5602 reports the whitespace there as on every directive line (RH5602-001), so a formatted file would otherwise keep its diagnostic. An identifier is a name, and its last character is part of that name; RH5602 does not report a `U+FEFF`, so none of its diagnostics remains where one stays.

Example — in every example of this requirement, `···` stands for three spaces and `→` for a tab at the end of a line. The spaces inside the message stay:

```csharp
#if DEBUG···
#warning Revisit   this···
#endif→

class C
{
#pragma warning disable CS0169···
    int _x;
#pragma warning restore CS0169
}
```

```csharp
#if DEBUG
#warning Revisit   this
#endif

class C
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}
```

Example — a comment on a directive's line loses the whitespace at its end; the comment behind code loses it by FMT-CLEAN-012:

```csharp
class C
{
#if DEBUG // why···
    int _x;
#endif // DEBUG···
    int _y; // note···
}
```

```csharp
class C
{
#if DEBUG // why
    int _x;
#endif // DEBUG
    int _y; // note
}
```

Example — text the compiler skips, and a branch the build does not compile, whose directives lose the whitespace as well; its disabled text loses it by FMT-CLEAN-013:

```csharp
class C
{
#pragma foo bar···
#if NEVER···
#error Not   supported···
    int _x;···
#else···
    int _y;
#endif
}
```

```csharp
class C
{
#pragma foo bar
#if NEVER
#error Not   supported
    int _x;
#else
    int _y;
#endif
}
```

Example — the other side: the disabled text holds an `@"`, so the `#pragma` line in the branch keeps the whitespace (FMT-PIPE-044), and the `#endif` that closes the branch loses it:

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
";
#endif···
    int _x;
}
```

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
";
#endif
    int _x;
}
```

Example — the whitespace is removed also where it is part of a token's own text, behind `#:package x` and in the string that is not closed, and at the end of the message text behind `#!`. The blocks show what the phase writes. The formatter writes it for the whole file only under a Roslyn version that reports no error for a `#!` line in a branch the build does not compile; under Roslyn 5.12, which reports one, the file stays as written (FMT-PIPE-005). Without the `#!` line, the file is formatted as shown under either:

```csharp
#if NEVER
#:package x···
#!abc···
#endif

class C
{
#pragma foo "a···
    int x;
}
```

```csharp
#if NEVER
#:package x
#!abc
#endif

class C
{
#pragma foo "a
    int x;
}
```

Example — not shown as blocks because the difference is trailing whitespace: a file that ends with `#pragma warning restore CS0169` followed by three spaces and no line break ends with `CS0169`, and no line break is added.

Example — not shown as blocks because `U+FEFF` is invisible: the line `#pragma warning disable CS0169` followed directly by `U+FEFF` stays as written, and with three spaces behind the `U+FEFF` it loses only the spaces. With a space between `CS0169` and the `U+FEFF`, the line ends with `CS0169`; `#pragma warning disable 0169` followed directly by `U+FEFF` ends with `0169`, and `#pragma foo "a` followed directly by `U+FEFF` ends with `"a`.

Example — a code fix: the RH5404 fix formats `C` with its members as parts. The `#pragma` lines lose the whitespace as the line of `int _b;` does, and the `#region` line keeps it:

```csharp
class C { int _a;
    #region R···
#pragma warning disable CS0169···
    int _b;···
#pragma warning restore CS0169→
    int _c;
    #endregion
}
```

```csharp
class C
{
    int _a;
    #region R···
#pragma warning disable CS0169
    int _b;
#pragma warning restore CS0169
    int _c;

    #endregion
}
```

### FMT-CLEAN-012 — No whitespace at the end of a comment's line

The formatter MUST remove the whitespace at the end of every line of a comment: the whitespace between the last character of the line that is not whitespace and the end of the line, whether a line break inside the comment, the line break behind it, or the end of the file ends the line. A line inside a `/* */` or `/** */` comment that holds only whitespace becomes an empty line, and a `///` line that holds only whitespace behind the marker becomes a bare `///`; no line is removed.

Whitespace in the text of a comment is every character that Unicode defines as white space, such as a space, a tab, or a no-break space. Every other character is text like a letter and MUST stay, also at the end of a line, where it keeps the whitespace in front of it as well, and also where the compiler reads the same character as whitespace between two tokens: `U+FEFF` and `U+001A` are such characters. The text of a comment decides, not its line: whitespace behind a closing `*/` is no part of the comment, and FMT-CLEAN-001 removes it as behind a token. The blank lines FMT-CLEAN-009 describes are lines of code, not lines inside a comment.

What decides is that the line ends inside or directly behind a comment, not which comment it is. So the requirement holds for `//`, `/* */`, `///`, and `/** */` comments wherever they stand, for a documentation comment that documents nothing (FMT-DOC-003), one with an element without an end tag (FMT-DOC-013), and a delimited one (FMT-DOC-012), whose text no phase lays out, and for the lines of a `<code>` sample, an attribute value, or a CDATA section inside a documentation comment. The conditions are:

- **A comment as the compiler reads it.** Text that only looks like a comment inside a literal belongs to the literal (FMT-CLEAN-004), and inside a branch the build does not compile to the disabled text (FMT-CLEAN-013). A comment on a directive's line is FMT-CLEAN-011's.
- **The end of a line.** Whitespace with other text of the comment behind it on its line, such as that between two words or in front of a closing `*/`, stays (FMT-CLEAN-004).

This holds in every run of the pipeline, also through the node-level entry points, for every comment inside the code they write back from the pipeline's output, those inside and above a part of the layout-only mode included (FMT-PIPE-035, FMT-PIPE-037). The comments in the leading trivia of their target are written back as they stand in the document (FMT-PIPE-018), and a comment behind the target follows FMT-PIPE-010.

`CleanupPhase` MUST remove this whitespace in the pipeline. The documentation-comment phase writes the lines it lays out without it as well (FMT-DOC-006, FMT-DOC-011), because the entry point that lays out one documentation element runs no cleanup phase (FMT-PIPE-032).

Why: The end of a line is no content. The whitespace there is invisible in every comment and shows up as noise in every diff that touches the line, as it does behind code (FMT-CLEAN-001), so no kind of comment has a reason to keep it; the maintainer decided this for every kind. Removing it lays out no text: every visible character stays in its line and column. A character that is not white space is part of what the author wrote, whether or not an editor shows it, and the maintainer decided that none gets a treatment of its own. In the XML documentation file the compiler generates, the text of a line ends without the whitespace as well, and a bare `///` changes the other lines of its comment as FMT-DOC-006 states. A code fix removes it because it already removes the whitespace at the end of the other lines it formats, and a comment line that kept it would change again when the file is formatted.

Example — in every example of this requirement, `···` stands for three spaces and `·` for one space at the end of a line. Every kind of comment, the `<summary>` without an end tag and the comment that documents nothing included:

```csharp
class C
{
    // one···
    int _a; // two···

    /* three···
···
       four   */
    int _b;

    /// <summary>
    /// Five···
    ///·
    /// <code>
    /// M();···
    /// </code>
    /// </summary>
    int _c;

    /**
     * <summary>Six</summary>···
     */
    int _d;

    /// <summary>Seven···
    int _e;

    void M()
    {
        /// eight···
        M();
    }
}
```

```csharp
class C
{
    // one
    int _a; // two

    /* three

       four   */
    int _b;

    /// <summary>
    /// Five
    ///
    /// <code>
    /// M();
    /// </code>
    /// </summary>
    int _c;

    /**
     * <summary>Six</summary>
     */
    int _d;

    /// <summary>Seven
    int _e;

    void M()
    {
        /// eight
        M();
    }
}
```

Example — not shown as blocks because the difference is trailing whitespace: a file that ends with `// end` followed by three spaces, with or without a line break behind them, ends with `// end`, and `// end` followed by a tab or a no-break space ends with `// end` as well.

Example — the other side, not shown as blocks because the characters are invisible: `int _a; // two` followed directly by `U+FEFF` or `U+001A` stays as written, with three spaces behind that character it loses only the spaces, and with three spaces in front of it and nothing behind it, it stays as written. A line inside a `/* */` comment that holds nothing but `U+FEFF` stays as written too. In `int _b; /* c */` followed directly by `U+FEFF`, the character stands behind the comment and is removed (FMT-CLEAN-001).

Example — a code fix: the RH5404 fix formats `C` with its members as parts. The comments inside `C` and the one behind its closing brace lose the whitespace, and the comment above `C` keeps it:

```csharp
// zero···
class C { int _a;
    // one···
    int _b;···
    int _c; // two···
} // three···
```

```csharp
// zero···
class C
{
    int _a;
    // one
    int _b;
    int _c; // two
} // three
```

### FMT-CLEAN-013 — No whitespace at the end of a line of disabled text

Where FMT-PIPE-043 lets the line ends of disabled text be normalized, the formatter MUST remove the whitespace at the end of every line of disabled text, with whitespace as FMT-CLEAN-012 defines it. A line of disabled text that holds only whitespace becomes an empty line and stays. Everything else in the disabled text MUST stay as written: the indentation of its lines, the whitespace inside them, and its blank lines. The whitespace in front of a directive starts that directive's line and ends no line of disabled text, so it stays too. A character that is not whitespace by that definition stays at the end of a line as well: `int _b;` followed directly by `U+FEFF` or `U+001A` stays as written in disabled text, although the formatter removes the character behind the same code outside it (FMT-CLEAN-001).

`CleanupPhase` MUST be the one phase that removes this whitespace.

Why: Disabled text is not parsed, so the formatter lays none of it out, but the end of a line needs no parsing: whitespace there means nothing in the build that compiles the branch, unless it stands inside a string that spans lines, which FMT-PIPE-043 excludes. Without this requirement, a file would keep whitespace at the end of its lines in whichever branch the current build does not compile.

Example — `···` stands for three spaces at the end of a line; the spaces inside the line of `_b` stay:

```csharp
class C
{
    int _a;
#if NEVER
    int   _b;···
···
    string _s = "c";···
#endif
}
```

```csharp
class C
{
    int _a;
#if NEVER
    int   _b;

    string _s = "c";
#endif
}
```
