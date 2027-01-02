# Formatter — Tab replacement

| | |
|---|---|
| ID prefix | FMT-TAB |
| Status | Active |
| Code owners | `TabReplacementPhase` |
| Uses | FMT-CLEAN-011, FMT-CLEAN-012, FMT-CLEAN-013, FMT-DOC-003, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-005, FMT-PIPE-019, FMT-PIPE-044, FMT-RAW-007, FMT-RAW-010, FMT-REGION-002, FMT-REGION-004, FMT-REGION-007, FMT-REGION-008, FMT-INDENT-008, RH5601-001, RH5601-002 |

This spec covers `TabReplacementPhase`, the TabReplacement sub-phase that the preparation phase runs first (FMT-PIPE-001): the replacement of every tab in the whitespace of the code, between the tokens of a directive, and in the text of a `#region` or `#endregion` with four spaces, before any other phase runs, and the text in which tabs are kept.

## Non-goals

- The indentation of a line and the gaps between tokens on a line. FMT-INDENT and FMT-SPACE decide them later; this phase only replaces the tabs they would otherwise receive.
- Whitespace at the end of a line and the final line break — FMT-CLEAN.
- Tabs inside the text of a multi-line raw string literal. Aligning such a literal counts each of these tabs as one column (FMT-RAW-001), and the indentation phase writes those in the indentation the compiler strips as spaces (FMT-RAW-010).

## Requirements

### FMT-TAB-001 — Tabs in whitespace become four spaces each

The formatter MUST replace every tab character in the whitespace trivia of the code with four spaces. The replacement MUST NOT depend on the column the tab starts in. The whitespace of the code is the whitespace trivia that a token outside every documentation comment and directive carries in front of or behind it, wherever it stands: in front of a line's first token, between two tokens, in front of a comment, at the end of a line, and in the code of an interpolation hole. The whitespace in front of the `///` of every line of a `///` comment, a later line as well as the first, is whitespace of the code too, wherever the comment stands and whether or not it documents a declaration. Behind that marker, and everywhere inside a `/** */` comment, the whitespace is the comment's and keeps its tabs (FMT-TAB-003); the whitespace between the tokens of a directive follows FMT-TAB-002. The whitespace in front of a directive that FMT-PIPE-044 keeps as written keeps its tabs.

Why: The formatter's indentation unit is four spaces, and a tab renders at a width that depends on the reader's editor. All layout is computed in spaces, so the replacement runs before any phase measures a column; no phase has to count a tab's width (FMT-PIPE-019). A fixed width keeps the result independent of tab-stop settings. Every line of a `///` comment starts with a marker of its own, so the whitespace in front of it is the line's indentation, on a later line as on the first. Where such a comment starts behind code and documents nothing, its later lines keep their columns (FMT-DOC-003), so no later phase would write that whitespace, and RH5601 would report a tab left in it. The maintainer decided that the formatter writes four spaces there.

Example — not shown as an input block because the input contains tabs: in a class whose fields read `int z;`, a tab, `// e` and `int w;`, a space, a tab, a space, `// f`, the gaps become four and six spaces:

```csharp
class C
{
    int z;    // e
    int w;      // f
}
```

Example — `→` marks a tab. The later line of a comment that starts behind code and documents nothing; the line keeps its place otherwise, and the tab in its text stays:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
→/// two→three
        a--;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two→three
        a--;
    }
}
```

Example — a comment that documents a declaration; the indentation phase then gives each marker the column of the declaration (FMT-INDENT-008):

```csharp
class C
{
    /// <summary>
→→/// Doc.
    /// </summary>
    int _a;
}
```

```csharp
class C
{
    /// <summary>
    /// Doc.
    /// </summary>
    int _a;
}
```

### FMT-TAB-002 — Tabs inside directives become four spaces each

The formatter MUST replace every tab in the whitespace between the tokens of a preprocessor directive, in front of the text that follows them, and behind the last of them with four spaces, by the same rule as FMT-TAB-001. In a `#region` or an `#endregion`, it MUST replace every tab in the text behind the keyword in the same way: in the description of a `#region`, and in the text of an `#endregion`, whether or not its `#region` has a description, and whether or not a `//` or a quote stands in that text, and at the end of that text as well. This holds also in a branch the build does not compile, for every line that the compiler reads there as a `#region` or an `#endregion`. A directive in such a branch, a region directive or any other, keeps every tab of its line where FMT-PIPE-044 keeps the line as written, because a string can run over it in the build that compiles the branch.

In any other directive, a tab that the compiler does not read as whitespace in front of or behind one of the directive's tokens is part of a text the directive carries, and this replacement MUST NOT change it (RH5601-002). As explanation, these texts are the text of a comment behind the directive; the message of `#error` or `#warning`; a quoted string; text the compiler skips because it does not know it, such as the text of a pragma the compiler does not know, the whitespace between its words included; and the text behind `#:` or `#!`, from its first character that is not whitespace. A tab directly behind `#:` or `#!` is replaced. A tab at the end of such a text is not replaced either; it is whitespace at the end of the directive's line, which the cleanup phase removes (FMT-CLEAN-011).

Why: The tokens of a directive live in structured trivia, which the token-level replacement does not reach, so the directive interior gets its own pass. A region's name is only a heading in the source, which neither the program nor the compiler's output holds, so a tab in it is replaced like one between two tokens, and formatted code raises no RH5601 for it (RH5601-001). The text of any other directive is the author's (FMT-PIPE-002): the compiler prints the message of a `#warning` and uses the file name of a `#line`, and the text behind `#:` and `#!` configures how the program is built and started. The maintainer decided this. A line that can be part of a string in another build is the exception: there, the replacement would change the value of that string, so the maintainer decided that the formatter leaves it alone (FMT-PIPE-044).

Example — not shown as an input block because the input contains tabs: `#define`, a tab, `DEBUG` and `#pragma warning`, a tab, `disable CS1591` become

```csharp
#define    DEBUG
class C
{
#pragma warning    disable CS1591
    int x;
}
```

A tab between `#region` and its description is whitespace between the directive's tokens and becomes four spaces in this phase, as does a tab after the first word of the description. The region phase that runs later writes one space between `#region` and its description (FMT-REGION-007), so the four spaces do not reach the output. The region phase also ends the line at its text (FMT-REGION-004, FMT-REGION-007), so the four spaces this phase writes for a tab at the end of that text do not reach the output either: `#region Na` followed by a tab is `#region Na` followed by four spaces after this phase, and `#region Na` after the region phase. Through the whole pipeline, a region written as `#region`, a tab, `Bar` and one written as `#region`, a tab, `foo`, each closed by a bare `#endregion`, are both written with one space, and `foo` keeps its lower-case letter (FMT-REGION-008):

```csharp
class C
{
    #region Bar

    int y;

    #endregion // Bar

    #region foo

    int x;

    #endregion // foo
}
```

Example — `→` marks a tab, here and in the next example. Through the whole pipeline, a tab inside a description becomes four spaces, which the `#endregion` repeats (FMT-REGION-002), and so does one in the text behind the `#endregion` of a region without a description (FMT-REGION-004):

```csharp
class C
{
    #region→Baz→qux

    int _a;

    #endregion // Old→name

    #region

    int _b;

    #endregion // La→bel

#if NEVER
    #region Di→sabled
    int _c;
    #endregion // Di→sabled
#endif
}
```

```csharp
class C
{
    #region Baz    qux

    int _a;

    #endregion // Baz    qux

    #region

    int _b;

    #endregion // La    bel

#if NEVER
    #region Di    sabled
    int _c;
    #endregion // Di    sabled
#endif
}
```

Example — every other directive; the tabs between its words and in front of its text are replaced, the tabs in its text stay:

```csharp
#pragma warning→disable CS1591→// a→b

class C
{
#warning→a→b
#line 200→"a→b.cs"
    int _a;
#pragma→foo→a→b
}
```

```csharp
#pragma warning    disable CS1591    // a→b

class C
{
#warning    a→b
#line 200    "a→b.cs"
    int _a;
#pragma    foo→a→b
}
```

Example — the two directives of a file-based program, in a branch the build does not compile; only a tab directly behind `#:` or `#!` is replaced. The blocks show what the phase writes. The formatter writes it for the whole file only under a Roslyn version that reports no error for a `#!` line in such a branch; under Roslyn 5.12, which reports one, the file stays as written (FMT-PIPE-005). Without the `#!` line, the file is formatted as shown under either:

```csharp
class C
{
#if NEVER
#!→/usr/bin/env→dotnet
#:→package Foo
#:package→Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

```csharp
class C
{
#if NEVER
#!    /usr/bin/env→dotnet
#:    package Foo
#:package→Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

Example — region lines in a branch the build does not compile that are part of a string where the branch is compiled; the `@"` in the disabled text keeps them as written (FMT-PIPE-044):

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na→me
text
#endregion // Na→me
";
#endif
    int _a;
}
```

is left unchanged. With the regular string `"a"` in place of the verbatim one, the disabled text holds no opening, and the tabs are replaced:

```csharp
class C
{
#if NEVER
    string _s = "a";
#region Na→me
text
#endregion // Na→me
#endif
    int _a;
}
```

```csharp
class C
{
#if NEVER
    string _s = "a";
#region Na    me
text
#endregion // Na    me
#endif
    int _a;
}
```

### FMT-TAB-003 — Tabs in literals, comments, and disabled text are kept

The formatter MUST NOT replace a tab inside the text of a comment or of a documentation comment, a string or character literal (regular, verbatim, interpolated, or raw), or disabled text, apart from the tabs in the indentation that the compiler strips from a multi-line raw string literal, which are no part of its value and which the indentation phase writes as spaces (FMT-RAW-010). Apart from those, only the whitespace of the code (FMT-TAB-001), the whitespace between directive tokens, and the text of a `#region` or `#endregion` (FMT-TAB-002) are changed; the text behind an `#endregion` is no comment, also when it starts with `//`. A tab at the end of a comment's line, of a line of disabled text, or of the text of a directive other than `#region` and `#endregion` is not replaced either; the cleanup phase removes it (FMT-CLEAN-011, FMT-CLEAN-012, FMT-CLEAN-013). In an interpolated string, a tab in the literal's text is kept, while a tab in the whitespace of the code inside one of its holes is whitespace trivia and becomes four spaces (FMT-TAB-001). In the text of a documentation comment, every tab is kept, also one in the whitespace between the parts of an XML element, such as between `param` and `name` in `<param name="x">`. The text of a line of a `///` comment starts behind its `///`; the whitespace in front of that marker is whitespace of the code (FMT-TAB-001). A later line of a `/* */` or `/** */` comment is the comment's text from the start of the line, so this replacement keeps a tab there.

Why: These are user-authored content (FMT-PIPE-002). A tab inside a literal changes the program's value, and inside a comment or disabled text it may be deliberate alignment. The code inside an interpolation hole is code like any other, so its whitespace follows FMT-TAB-001.

Example — not shown as blocks because the content is tabs: in

```csharp
class C
{
    // a b
    /* c d */
    string s = "e f";
    string t = @"g h
line";
#if NEVER
    disabled text
#endif
}
```

when each space inside the comments, inside the text of the literals, and inside the disabled text is a tab, every one of those tabs is kept.

Example — a documentation comment; not shown as an input block because the input contains tabs: in

```csharp
class C
{
    /// <param name="x">b</param>
    void M(int x)
    {
    }
}
```

when the space between `param` and `name` is a tab, that tab is kept, while a tab written in front of `void` instead is whitespace of the code and becomes four spaces (FMT-TAB-001), which the indentation phase then replaces with the member's indentation.

Example — a hole of a multi-line interpolated raw string; the line `name` is indented with a tab followed by four spaces (not shown faithfully in Markdown), the content lines with four spaces:

```csharp
class C
{
    void M()
    {
        var name = "x";
        var a = $"""
    Hello {
        name
    }
    """;
    }
}
```

The tab is whitespace in the hole's code and becomes four spaces, so the line starts in column 8 like the lines around it, and it moves with the literal (FMT-RAW-007):

```csharp
class C
{
    void M()
    {
        var name = "x";
        var a = $"""
                 Hello {
                     name
                 }
                 """;
    }
}
```

A tab written between `Hello` and `{` instead is part of the literal's text and is kept.
