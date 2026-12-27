# A file that ends in a directive or a documentation comment ends without a line break

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-CLEAN-007, FMT-CLEAN-005 and FMT-CLEAN-006 (documentation comments and directives stated), FMT-STRUCT-031 (example), RH5603-001 to RH5603-004 (clarified) |

## What

The formatter removes the final line break of a file whatever the file ends with. Until now it kept the line break that ends a preprocessor directive on the last line, and the one that ends a `///` comment there. Both go, together with the blank lines behind them, also in a file that holds no code. The line break in front of the directive or the comment stays, so neither joins the line above.

RH5603 does not change. It already reports these files and its fix already removes the line break; its spec now says so, and also that a file of nothing but line breaks and whitespace is reported, as it is today.

Not part of this change:

- whitespace behind the content of a documentation comment's or an ordinary comment's last line, inside a tag that is not closed included, which stays as written, also where the comment ends the file;
- files with a syntax error, which the formatter leaves untouched as before; an active `#error` and a missing `#endif` are such errors;
- the blank lines in front of a trailing directive or comment.

## Why

The formatter writes files without a final line break (FMT-CLEAN-005), and RH5603 reports one. A file that ends in a directive or a `///` comment was the exception on the formatter's side only: `reihitsu-format` left a line break that RH5603 then reported on the formatted file. The reason for the exception, that a directive needs a line of its own, holds for the line break in front of the directive. The compiler accepts a directive or a documentation comment on the last line without a line break behind it.

## Visible output changes

`⏎` marks the line breaks at the end of the file; where a block shows none, the file ends with its last character. The Playground shows the same output as the CLI. `--check` now reports a file whose only difference is this line break and exits with code 1. Files with CRLF line breaks change the same way.

No code-fix result changes: a code fix formats a construct inside the file and writes back what follows it as it stands in the document (FMT-PIPE-010). The RH5404 fix on a class in front of a final `#pragma` line, for example, leaves that line and its line break alone.

### 1. A file that ends in a directive

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
⏎
```

Before:

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
```

After:

```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end
```

The same holds for every directive, with or without a comment on its line, except in a file with an active `#error`: the formatter does not format such a file at all, before and after this change. It holds for the `#endif` behind disabled text as well:

```csharp
class C
{
    int x;
}
#if NEVER
int ignored;
#endif⏎
```

Before, the input is unchanged. After:

```csharp
class C
{
    int x;
}
#if NEVER
int ignored;
#endif
```

It also holds where the formatter removes a semicolon behind the directive, because the output is that of the file without the semicolon:

```csharp
class A
{
    int _x;
}
#if X
#endif
;
```

Before:

```csharp
class A
{
    int _x;
}
#if X
#endif⏎
```

After:

```csharp
class A
{
    int _x;
}
#if X
#endif
```

### 2. A file that ends in a documentation comment

```csharp
class C
{
    int x;
}

/// x⏎
```

Before, the input is unchanged. After:

```csharp
class C
{
    int x;
}

/// x
```

A `//`, `/* */`, or `/** */` comment at the end of the file already loses the line break behind it.

### 3. A file that holds no code

```csharp
#nullable enable

#pragma warning restore CS1591⏎
⏎
⏎
```

Before:

```csharp
#nullable enable

#pragma warning restore CS1591⏎
```

After:

```csharp
#nullable enable

#pragma warning restore CS1591
```

The same holds for a file that stands as a whole inside `#if … #endif`. The CLI parses without preprocessor symbols, so to the formatter such a file holds no code:

```csharp
#if NEVER
int ignored;
#endif⏎
```

Before, the input is unchanged. After:

```csharp
#if NEVER
int ignored;
#endif
```

The same holds for a file that holds nothing but `/// x⏎`, and for a last line of whitespace without a line break; `···` stands for three spaces:

```csharp
#pragma warning disable CS1591
···
```

Before:

```csharp
#pragma warning disable CS1591⏎
```

After:

```csharp
#pragma warning disable CS1591
```

## Decisions

### Taken by the maintainer

The maintainer chose option A, as recommended, for all three visible output changes:

1. In a file that ends in a directive, the formatter removes the final line break, except in a file with an active `#error`, which is not formatted.
2. In a file that ends in a `///` comment, the formatter removes the final line break.
3. In a file that holds no code — only directives, only a `///` comment, or everything inside `#if … #endif` — the formatter removes the final line break.

RH5603 stays as it is in all three.

### Taken by the author

- **One rule for every file end.** FMT-CLEAN-005 states that the final line break goes whatever holds it in the syntax tree. The compiler reads the line break of a directive and of a `///` comment as part of that construct, and those are the two places where the formatter did not look. A list of directive kinds would miss members, such as a directive whose line ends in skipped text.
- **The earlier decision on files that hold only directives stands.** [Directive lines end without whitespace](directive-line-end-whitespace.md) (answer 4) decided that such a file is not left unchanged and loses the blank lines behind its last directive. This change goes one line break further.
- **RH5603-001 and RH5603-002 are widened, no requirement is added.** The report, its span, and its fix are the same decision for a directive as for a token.

## Alternatives considered

- **RH5603 accepts the line break behind a final directive or `///` comment, and the formatter keeps it** — rejected: files would end in two ways, depending on their last line, and a diff would again show a final line break that carries nothing.
- **The formatter stays as it is, and RH5603 keeps reporting** — rejected: formatted code would raise a diagnostic that formatting cannot clear.
- **A file without code keeps its final line break** — rejected: RH5603 reports that file as well, and whether code stands in front of the directive says nothing about the line break behind it.
