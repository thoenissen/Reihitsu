Role: spec author
Commit: c55e37df001ccf92c7ec6b040945514d326d8dd1
Verdict: shape question

No spec, change doc, or documentation is written yet. The answers decide whether the requirement is a principle ("the end of a line is not content", with one refusal) or a list of comment kinds, and which phases and runs it reaches.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Every input below was formatted with `scripts/format.sh`, or fixed with `scripts/apply-fix.sh RH5404` (question 5), and compiles with `scripts/compile-fixture.sh`. Each *Before* is that real output. The RH8305 fix gives the same expanded summary as question 2 (`scripts/apply-fix.sh RH8305`). No *After* is built, so none has been run.

## Output questions

In every example, `···` stands for three spaces and `·` for one space at the end of a line, and `␍` for a `\r` in front of the line break.

**1 · Formatter — whitespace at the end of a comment line: which comments**

Input:
```csharp
class C
{
    // one···
    int _a; // two···

    /* three···
       four */
    int _b;

    /// <summary>
    /// Five···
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

Before (`main`): the input unchanged.

After, A (recommended) — every comment, whatever its kind and wherever it stands, the lines of a `<code>` sample included:
```csharp
class C
{
    // one
    int _a; // two

    /* three
       four */
    int _b;

    /// <summary>
    /// Five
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

After, B — only the kinds the issue names: `//`, `/* */`, and `///` documentation the formatter lays out. The list is complete: `/** */` comments, documentation with a missing end tag, and `///` comments that document nothing keep the whitespace:
```csharp
class C
{
    // one
    int _a; // two

    /* three
       four */
    int _b;

    /// <summary>
    /// Five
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

Why A: the whitespace is invisible in every comment, so no kind has a reason to keep it, and no text is laid out by removing it.

**2 · Formatter — a documentation line with nothing but one space behind `///`**

Input:
```csharp
class C
{
    /// <summary></summary>
    int _a;

    /// <summary>
    /// One
    ///·
    /// Two
    /// </summary>
    int _b;
}
```

Before (`main`) — two or more spaces are already removed; a single one is kept, and is also written into an empty summary:
```csharp
class C
{
    /// <summary>
    ///·
    /// </summary>
    int _a;

    /// <summary>
    /// One
    ///·
    /// Two
    /// </summary>
    int _b;
}
```

After, A (recommended):
```csharp
class C
{
    /// <summary>
    ///
    /// </summary>
    int _a;

    /// <summary>
    /// One
    ///
    /// Two
    /// </summary>
    int _b;
}
```

After, B — only the line the formatter adds is bare; a single space the author wrote stays:
```csharp
class C
{
    /// <summary>
    ///
    /// </summary>
    int _a;

    /// <summary>
    /// One
    ///·
    /// Two
    /// </summary>
    int _b;
}
```

The RH8305 fix writes the empty summary as the chosen option shows it. Why A: one space at the end of a line is as invisible as three, and every empty line then looks the same.

**3 · Formatter — line ends inside disabled text**

Input — a file whose other line breaks are `\n`:
```csharp
class C
{
    /* a␍
       b */
    int _a;
#if NEVER
    int   _b;···
    string _s = "c";␍
#endif
}
```

Before (`main`): the input unchanged.

After, A (recommended) — the whitespace at the line ends and the foreign line breaks go; everything else in the disabled text stays:
```csharp
class C
{
    /* a
       b */
    int _a;
#if NEVER
    int   _b;
    string _s = "c";
#endif
}
```

After, B — only the line breaks are normalized:
```csharp
class C
{
    /* a
       b */
    int _a;
#if NEVER
    int   _b;···
    string _s = "c";
#endif
}
```

After, C — disabled text stays as written; only the comment changes:
```csharp
class C
{
    /* a
       b */
    int _a;
#if NEVER
    int   _b;···
    string _s = "c";␍
#endif
}
```

Why A: a file then has one kind of line break and no whitespace at a line end, whichever branch the build compiles; question 4 shows the exception that keeps this safe.

**4 · Formatter — line ends inside disabled text that holds a verbatim or raw string** (only when 3 is A or B; the options are shown for 3 A)

Input — the string runs over three lines in a build that defines `NEVER`:
```csharp
class C
{
#if NEVER
    string _s = @"a···
b␍
c";
    int _b;···
#endif
    int _c;
#if OTHER
    int _d;···
#endif
}
```

Before (`main`): the input unchanged.

After, A (recommended) — when disabled text anywhere in the file holds the opening of a verbatim or raw string (`@"`, `@$"`, or `"""`; the list is complete), all disabled text of the file stays as written; here, the input unchanged. A string on one line, such as `@"C:\temp"`, counts as well. An ordinary `"c"` does not, as question 3 shows. Comments in the file still lose the whitespace.

After, B — disabled text is always normalized:
```csharp
class C
{
#if NEVER
    string _s = @"a
b
c";
    int _b;
#endif
    int _c;
#if OTHER
    int _d;
#endif
}
```

Why A: B changes the value of `_s` in a build that defines `NEVER`, and where such a string ends cannot be told without compiling that build.

**5 · Code fixes — comments and disabled text inside the code a fix formats** (RH5404 · Element must not be on a single line, as the example for every fix that formats a construct)

Input:
```csharp
class C { int _a;
    // one···
    int _b;···
    int _c; // two···
#if NEVER
    int _d;···
#endif
}
```

Before (`main`):
```csharp
class C
{
    int _a;
    // one···
    int _b;
    int _c; // two···
#if NEVER
    int _d;···
#endif
}
```

After, A (recommended) — comments lose the whitespace as code lines and directive lines do; disabled text stays as written until the whole file is formatted:
```csharp
class C
{
    int _a;
    // one
    int _b;
    int _c; // two
#if NEVER
    int _d;···
#endif
}
```

The fix is still offered: removing only the whitespace behind `// two` does not count as changing the line on which that comment stands with code. Comments above the construct stay as written, as today.

After, B — a code fix leaves comments and disabled text as written: the output of *Before*. Only formatting the whole file removes the whitespace.

Why A: a fix already removes the whitespace from the other lines it formats, and a comment line that kept it would change again on the next format; disabled text needs a look at the whole file, which a fix does not take.

## Internal choices

- The issue's goals are proposals (`agent-filed`), and so are the decisions it links, which carry the agent footer. Questions 1 to 3 therefore ask for them instead of treating them as answered. One maintainer statement bears on them, answer 7 of `sdd/changes/2026-11/region-directive-separator.md`: trailing whitespace is always removed. It was given for region directives, and a later accepted change (`directive-line-end-whitespace.md`, decision 2) still kept the whitespace behind a comment on a code line, so it does not settle these cases.
- Question 4 is not in the issue. The issue and its linked decision say that a line terminator in disabled text carries no meaning; that is wrong for a string another build compiles (FMT-PIPE-003, FMT-EOL-004; SHARED-FIX-003 counts every build configuration for fixes).
- The refusal in 4 A is stated for the file, not for one `#if` group: a string opened in one group can continue behind its `#endif` into a later group (the last example of FMT-PIPE-033). It is a search for three openings, no parsing, so it stays within *Special cases do not grow the source*; the alternative, tracking where the string ends, does not. Declaring the shape unsupported is not offered: it would delete no special case, and verbatim strings in `#if DEBUG` branches are common code.
- Planned for the draft: "whitespace" is every character the compiler reads as whitespace, a tab and `U+FEFF` included, as FMT-CLEAN-011 already decides for comments on directive lines.
- Planned for the draft: line-ending detection (FMT-PIPE-007) goes on counting only the line breaks it counts today, so no file changes its detected line ending.
- Planned for the draft on 5 A: SHARED-FIX-003 and SHARED-FIX-017 each gain the whitespace at the end of a comment's line as layout; without it, the fix in question 5 would be withheld because of `// two`.
- Planned for the draft: RH5602 and RH5604 keep not reporting line ends inside comments and disabled text; the issue does not ask for it, and the formatter may do more than the rules (P11). Their rule pages do not change.
- Corpus: this repository's `src/` and `thoenissen/Scruffy` hold no `//`, `///`, or `/* */` comment line and no line between `#if` and `#endif` that ends in whitespace, and no file with mixed line endings (text search with a script of my own, not a parse).

## Follow-up candidates

_None._
