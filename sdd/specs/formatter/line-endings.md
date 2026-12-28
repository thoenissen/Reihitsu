# Formatter — Line endings

| | |
|---|---|
| ID prefix | FMT-EOL |
| Status | Active |
| Code owners | `LineEndingNormalizationPhase` |
| Uses | FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-019, FMT-PIPE-043, FMT-PIPE-044 |

This spec covers `LineEndingNormalizationPhase`, the LineEndings sub-phase that the preparation phase runs after TabReplacement and before every other phase (FMT-PIPE-001): it rewrites every line break that is not the file's detected line ending (FMT-PIPE-007) — in code, in directives, in comments, and in disabled text — and leaves the line breaks inside literals alone, as well as those that can lie inside a literal of another build (FMT-PIPE-043, FMT-PIPE-044).

## Non-goals

- How the line ending is detected, and which line ending the other phases write — FMT-PIPE-007 and FMT-PIPE-019.
- Whether the file ends with a line break — FMT-CLEAN-005 to FMT-CLEAN-007.

## Requirements

### FMT-EOL-001 — Every line break between tokens uses the detected line ending

The formatter MUST rewrite every end-of-line trivia whose text differs from the detected line ending to that line ending. This MUST cover every line terminator C# recognizes: `\r\n`, `\n`, a lone `\r`, and the Unicode terminators U+0085, U+2028, and U+2029.

Why: A file with mixed line endings produces whole-file diffs and editor warnings (FMT-PIPE-007). The phase runs before every other phase, so no phase sees a line break of another kind and every phase that numbers lines counts the lines the tree holds (FMT-PIPE-019). An exotic terminator is a line break to the compiler but often not to other tools, so it is replaced like any other.

Example — the input has one `\r\n` among `\n` line breaks (`␍` marks a `\r`):

```csharp
class C
{
    int x;␍
    int y;
}
```

```csharp
class C
{
    int x;
    int y;
}
```

A lone `\r` is a line break of its own:

```csharp
class C
{
    int x;␍    int y;
}
```

```csharp
class C
{
    int x;
    int y;
}
```

The same holds when the terminator after `int x;` is U+0085, U+2028, or U+2029 (not shown as blocks because the characters are invisible).

### FMT-EOL-002 — Line breaks that end directives are normalized

The formatter MUST apply FMT-EOL-001 to the line break that ends a preprocessor directive, active or in a branch the build does not compile, apart from the directive lines FMT-PIPE-044 keeps as written.

Why: A directive's line break lives inside the directive's structured trivia, not between tokens, but it is a line of the file like any other. In a line that can be text of a string in another build, it can be part of the string's value (FMT-EOL-004).

Example:

```csharp
class C
{
#if DEBUG␍
    int x;
#endif
    int y;
}
```

```csharp
class C
{
#if DEBUG
    int x;
#endif
    int y;
}
```

Example — the `@"` in the disabled text keeps the line break of the `#pragma` line (FMT-PIPE-044):

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X␍
";
#endif
    int _a;
}
```

is left unchanged.

### FMT-EOL-003 — Line breaks inside documentation comments are normalized

The formatter MUST rewrite every line break inside a documentation comment — single-line `///` and delimited `/** */` — that differs from the detected line ending to that line ending.

Why: The lines of a documentation comment are separated by newline tokens of the documentation structure, not by end-of-line trivia, so they need their own pass; to the reader they are lines of the file like any other. The phase runs before the documentation-comment phase, so the separators that phase keeps (FMT-DOC) are already the detected line ending.

Example — a `\r\n` file in which one documentation line ends in `\n`:

```csharp
class C␍
{␍
    /// <summary>
    /// Gets the value.␍
    /// </summary>␍
    int A;␍
}␍
```

```csharp
class C␍
{␍
    /// <summary>␍
    /// Gets the value.␍
    /// </summary>␍
    int A;␍
}
```

### FMT-EOL-004 — Line breaks inside literals are kept

The formatter MUST NOT change a line break inside a string literal — verbatim, interpolated verbatim, or raw — even when it differs from the detected line ending.

Why: A line break inside a literal is part of the string's value (FMT-PIPE-002). Normalizing it would change what the program prints, compares, or hashes.

Example — a `\n` file whose verbatim and raw literals contain `\r\n`, left unchanged:

```csharp
class C
{
    string s = @"a␍
b";
    string t = $@"c␍
{1}";
    string u = """␍
               d␍
               """;
}
```

### FMT-EOL-005 — Line breaks inside block comments are normalized

The formatter MUST apply FMT-EOL-001 to every line break inside the text of a `/* */` comment, wherever the comment stands. This holds in every run of the preparation phase, also for the code a code fix formats. These line breaks count when the line ending is detected (FMT-PIPE-007).

Why: The compiler reads such a comment as one text, so its line breaks are no trivia of their own, but to the reader they end lines of the file like any other, as those of a documentation comment do (FMT-EOL-003). Unlike a line break in a string literal, they are part of no value, and keeping them would leave a formatted file with mixed line endings.

Example — a `\n` file whose comments hold a `\r\n` and a lone `\r` (`␍` marks a `\r`):

```csharp
class C
{
    /* a␍
       b */
    int x;

    int y; /* c␍ d */
}
```

```csharp
class C
{
    /* a
       b */
    int x;

    int y; /* c
 d */
}
```

The other side — not shown as blocks because the characters are invisible: in a file most of whose line breaks are `\r\n`, a `\n` inside a `/* */` comment becomes `\r\n`. Where the line breaks inside the comment are the majority of the file's, they decide the line ending of the whole file; FMT-PIPE-007 shows it.

### FMT-EOL-006 — Line breaks inside disabled text are normalized

Where FMT-PIPE-043 lets the line ends of disabled text be normalized, the formatter MUST apply FMT-EOL-001 to every line break of the disabled text, the one that ends its last line included. These line breaks then count when the line ending is detected (FMT-PIPE-007).

Why: Which branch a build compiles does not change what a line break is: a file whose excluded branch keeps another line ending is a file with mixed line endings. The line breaks of disabled text are found without parsing it, and outside a string that spans lines, which FMT-PIPE-043 excludes, they mean nothing in the build that compiles the branch.

Example — a `\n` file (`␍` marks a `\r`):

```csharp
class C
{
    int _a;
#if NEVER
    int   _b;␍
    string _s = "c";␍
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
