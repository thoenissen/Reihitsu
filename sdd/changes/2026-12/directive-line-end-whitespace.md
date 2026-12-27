# Directive lines end without whitespace

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-CLEAN-011 (added), FMT-CLEAN-001 (reference added), FMT-CLEAN-004, FMT-CLEAN-005, FMT-CLEAN-007, FMT-CLEAN-010 (reference added), FMT-TAB-002, FMT-TAB-003, FMT-PIPE-002 (example added), FMT-PIPE-015 (reference added), FMT-PIPE-035, FMT-PIPE-037, SHARED-FIX-003, SHARED-DIAG-003, RH5602-001 (clarified) |

## What

The formatter removes the whitespace at the end of a preprocessor directive's line: behind the directive's last token, behind its message text, such as that of `#warning` and `#error`, behind text the compiler skips, behind a `//` comment on the line, and at the end of a token's own text, such as a string that is not closed (FMT-CLEAN-011). A character that is part of an identifier's text is not such whitespace and stays. It does so for active directives and for directives in a branch the build does not compile, with or without a line break behind the line. The cleanup phase owns this, for whole documents and for the code a code fix formats. It replaces the part of the cleanup spec's non-goal that left directive lines alone.

`#region` and `#endregion` lines do not change: the region phase already ends them at their text in a whole document (FMT-REGION-004, FMT-REGION-007), and a code fix does not remove the whitespace at their end (FMT-PIPE-028).

RH5602 does not change. Its spec now also says that the rule reports the whitespace at the end of every directive line, as it already does, and SHARED-DIAG-003, which keeps rules from reporting inside the text of a comment or a literal, names it as an exception there.

A file that holds only directives does not change apart from this whitespace. The formatter already removes the blank lines behind its last directive, and FMT-CLEAN-007, which said that such a file is left unchanged, now says so.

## Why

Whitespace at the end of a line carries no meaning and shows up in diffs. The formatter removes it from code lines and `#region` lines, but it stood in the structure of a directive, where the cleanup phase did not look. A tab there even became four spaces. RH5602 reports the whitespace on every directive line (RH5602-001), so a formatted file still raised its diagnostic.

## Visible output changes

`···` stands for three spaces, `····` for four, and `→` for a tab at the end of a line. The Playground shows the same output as the CLI, and `--check` now reports a file whose only difference is this whitespace.

### 1. Behind a directive and its message text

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

Before, the whitespace is kept, and the tab becomes four spaces:

```csharp
#if DEBUG···
#warning Revisit   this···
#endif····

class C
{
#pragma warning disable CS0169···
    int _x;
#pragma warning restore CS0169
}
```

After:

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

The compiler's message for `#warning` loses the trailing spaces with the text. A file that ends in a directive without a line break behind it loses the whitespace as well.

### 2. Behind a comment on a directive's line

```csharp
class C
{
#if DEBUG // why···
    int _x;
#endif // DEBUG···
    int _y; // note···
}
```

Before, the input is unchanged. After:

```csharp
class C
{
#if DEBUG // why
    int _x;
#endif // DEBUG
    int _y; // note···
}
```

### 3. In code that a code fix formats

The RH5404 fix on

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

Before:

```csharp
class C
{
    int _a;
    #region R···
#pragma warning disable CS0169···
    int _b;
#pragma warning restore CS0169→
    int _c;

    #endregion
}
```

After:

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

The same holds for every code fix that formats a construct with a directive line behind the construct's first token, and that is offered for it. Where a directive inside the construct withholds a fix (SHARED-FIX-010), nothing changes. The RH5205 fix, which formats a whole lambda, writes the `#if` and `#pragma` lines of the lambda's body the same way:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
            {
#if DEBUG···
                M();···
#endif···
#pragma warning disable CS0168 // c···
                M();
            };
    }
}
```

Before, when `DEBUG` is not defined:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
#if DEBUG···
                M();···
#endif···
#pragma warning disable CS0168 // c···
                       M();
                   };
    }
}
```

After — the line between `#if` and `#endif` is disabled text and stays as written:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
#if DEBUG
                M();···
#endif
#pragma warning disable CS0168 // c
                       M();
                   };
    }
}
```

A directive line above the construct a fix formats stays as written, because the fix writes the construct's leading trivia back as it stands (FMT-PIPE-018).

### 4. Inside a directive token's own text

The compiler reads the whitespace as part of a token where a string is not closed, and behind `#:` in a branch the build does not compile:

```csharp
#if NEVER
#:package x···
#endif

class C
{
#pragma foo "a···
    int _x;
}
```

Before, the input is unchanged. After:

```csharp
#if NEVER
#:package x
#endif

class C
{
#pragma foo "a
    int _x;
}
```

## Decisions

### Taken by the maintainer

1. Whitespace is removed behind every directive, message text included. An earlier answer decides this: trailing whitespace is always removed, and directives other than region directives are the follow-up to it ([one space in a region line](../2026-11/region-directive-separator.md), answer 7).
2. The whitespace behind a `//` comment on a directive's line is removed; a comment behind code keeps it. `#endif // DEBUG` is then treated as `#endregion // old` is, and RH5602 reports the whitespace on the directive's line but not behind the code's comment.
3. In a construct that a code fix formats, directive lines lose the whitespace as code lines do. The whitespace at the end of `#region` and `#endregion` lines is not removed, and the directive lines above the construct stay as written.
4. In a file that holds only directives, the blank lines behind the last directive are removed, as today; the file is not left unchanged:

   ```csharp
   #nullable enable
   #pragma warning restore CS0169


   ```

   becomes

   ```csharp
   #nullable enable
   #pragma warning restore CS0169
   ```

5. The whitespace inside a directive token's own text, as in `#pragma foo "a···` and in `#:package x···` in a branch the build does not compile, is removed like any other at the end of a directive's line. RH5602 reports these lines, as before.

### Taken by the author

- **The rule names the end of the line, not a list of directives.** The compiler keeps the whitespace in different places — behind a token, in the message, behind a skipped token, in a comment — and a list of directives misses `#pragma foo` or an `#error` in an inactive branch.
- **A character of an identifier's text stays as written.** The compiler reads a `U+FEFF` directly behind an identifier, as in `#pragma warning disable CS0169` followed by `U+FEFF`, as the identifier's last character, although it reads the same character as whitespace between two tokens. The identifier keeps it, as before, and only whitespace behind it is removed. The class is rare, and decision 5 does not reach it: its reason is that RH5602 reports the line, and RH5602 does not report a `U+FEFF`.
- **The region phase keeps the end of region lines.** The cleanup phase runs for code fixes too, where FMT-PIPE-028 keeps the region phase's requirements from region lines.
- **The whitespace at the end of a directive's line is layout for a code fix** (SHARED-FIX-003). Without this, a fix that formats such a line would change the directive's text and would have to be withheld.
- **RH5602-001 is clarified in the same change.** RH5602 is the analyzer counterpart of the requirement, and its spec named only code tokens and `/* */` comments, although the rule reports directive lines too.
- **SHARED-DIAG-003 names RH5602 as an exception.** The text of a comment or a literal is content for a rule about code, but at the end of a directive's line the formatter removes the whitespace in every text, and RH5602 reports it.

## Alternatives considered

- **Keep the message text of `#warning` and `#error` as written**, as user-authored text — rejected: the whitespace at its end carries no information, and trailing whitespace is always removed.
- **Leave a comment on a directive's line to the change that removes the whitespace from every comment** — rejected by the maintainer (decision 2).
- **Change directive lines only when a whole document is formatted** — rejected by the maintainer (decision 3).
- **Leave a file of directives only unchanged** — rejected by the maintainer (decision 4).
- **Keep the whitespace inside a token's own text**, because removing it rewrites the token — rejected by the maintainer (decision 5): RH5602 would go on reporting the formatted line.
- **Let the cleanup phase cover region lines too** — rejected: a code fix would then change region lines, which FMT-PIPE-028 excludes.
