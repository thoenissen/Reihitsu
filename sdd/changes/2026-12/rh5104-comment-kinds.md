# RH5104 treats every kind of comment alike

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5104-001, RH5104-002, RH5104-003, RH5104-004, RH5104-008 |

## What

RH5104 decides which comments it reports by what a comment is, not by how it is written or how the project parses documentation:

- A `///` or `/** */` comment that documents nothing is an ordinary comment (SHARED-COMMENT-001). It is reported when it shares a line with code, whether or not documentation comments are parsed. Each `///` line counts as a comment of its own (SHARED-COMMENT-003).
- A `///` or `/** */` comment that documents a declaration is not reported, whether or not documentation comments are parsed.
- The exemption for interpolated strings that span several lines is stated by position. A comment between the first and the last token of the string is exempt. A comment in front of the string or behind it is reported.
- The new requirement RH5104-008 withholds the fix for a `///` or `/** */` comment that would document a declaration at its new place. Anywhere else, the fix moves such a comment as it moves every other one, with its text unchanged.

A comment behind an interpolated string that spans several lines gets no fix, because its line starts inside the string (RH5104-006, unchanged). A comment in front of the string is moved (RH5104-004).

## Why

The rule told comments apart by the kind of trivia the compiler makes of them. When documentation comments are parsed, as in the editor, a `///` behind a statement was not reported. In a build without a documentation file, the same comment was reported, and so was real documentation. The same source must give the same diagnostics whatever the project setting is.

The exemption for interpolated strings protects the string's text. It was stated by the token a comment belongs to, and the compiler attaches a comment in front of or behind a string to the string's own tokens. So comments outside the string were exempt although they share their line with code.

## Visible output changes

"Not parsed" is the documentation mode `None`, which `dotnet build` uses for a project without `GenerateDocumentationFile`. "Parsed" is the mode `Parse` or `Diagnose`, which the editor and a build with a documentation file use.

### RH5104 · Comments must be on their own line — a `///` or `/** */` that documents nothing

```csharp
class C
{
    void M()
    {
        M(); /// first
        /// second
        /** lead */ M();
    } /// third
}
```

Before: not reported when documentation comments are parsed. When they are not parsed, `/// first`, `/** lead */`, and `/// third` are reported.

After, in both cases:

```csharp
class C
{
    void M()
    {
        M(); {|RH5104:/// first|}
        /// second
        {|RH5104:/** lead */|} M();
    } {|RH5104:/// third|}
}
```

The fix, not offered before because nothing was reported in the editor, gives:

```csharp
class C
{
    void M()
    {
        /// first
        M();
        /// second
        /** lead */
        M();
    /// third
    }
}
```

### RH5104 · Comments must be on their own line — a `///` or `/** */` that the fix would turn into documentation

```csharp
class C
{
    void M() { } /// tail
}
```

Before: not reported when documentation comments are parsed; reported when they are not.

After, in both cases: reported, and no fix is offered, because the comment would document `M` above its line:

```csharp
class C
{
    void M() { } {|RH5104:/// tail|}
}
```

### RH5104 · Comments must be on their own line — a comment that documents a declaration

```csharp
class C
{
    int _a; /// Number of items.
    int _b;

    /** <summary>M</summary> */ void M() { }
}

enum E
{
    A, /// tail
    B
}
```

`/// Number of items.` documents `_b`, `/** <summary>M</summary> */` documents `M`, and `/// tail` documents `B`.

Before: not reported when documentation comments are parsed; each of the three comments is reported when they are not.

After: not reported in either case.

### RH5104 · Comments must be on their own line — a comment next to an interpolated string that spans several lines

```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M($"""
            {x /* inside */}
            """ /* behind */);
        M(
            /* in front */ $"""
                {x}
                """);
    }
}
```

Before: not reported.

After: the comments outside the string are reported, and the one inside is not:

```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M($"""
            {x /* inside */}
            """ {|RH5104:/* behind */|});
        M(
            {|RH5104:/* in front */|} $"""
                {x}
                """);
    }
}
```

The fix is offered only for `/* in front */`:

```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M($"""
            {x /* inside */}
            """ /* behind */);
        M(
            /* in front */
            $"""
                {x}
                """);
    }
}
```

The rule page does not change. It says that a comment must not share a line with code, which stays the normal case.

## Decisions

### A `///` behind code that documents the next member is not reported

The maintainer chose that a `///` or `/** */` comment behind code that documents the next member or enum member is not reported, whether or not documentation comments are parsed. The comment is documentation, not a remark on its line. RH8303 reports its position and moves it onto its own line above the declaration it documents.

### Documentation in front of its own member on the same line is not reported

The maintainer chose the same for a documentation comment in front of the declaration it documents, on the declaration's line. An ordinary comment there is still reported.

### No fix where the moved comment would become documentation

The maintainer chose to report a `///` or `/** */` comment that documents nothing without a fix where the fix would move it in front of a declaration that takes documentation, such as behind the last member of a type. Where the moved comment still documents nothing, the fix is offered and keeps the comment's text.

### `/** */` is covered together with `///`

SHARED-COMMENT-001 treats every kind of comment alike. The maintainer's decision for a `/** */` behind the last member, that it is reported like a block comment in every documentation mode, is recorded in thoenissen/Reihitsu#1117 (question 2), next to the one for `///` (question 3).

### Only a comment inside a multi-line interpolated string is exempt

thoenissen/Reihitsu#1117 (question 5) records that a comment behind an interpolated string that spans several lines is reported, because only a comment inside an interpolation is exempt. The same reason covers a comment in front of the string.

## Alternatives considered

- **Report a `///` behind code that documents the next member, without a fix** — rejected by the maintainer: the comment is documentation, and RH8303 already reports its position.
- **Report a documentation comment in front of its own member on the same line, and move it above** — rejected by the maintainer: it is documentation, not a remark on the line.
- **Let the fix move a `///` above the last member as written** — rejected by the maintainer: a fix that only moves a comment would change the documentation of the member.
- **Let the fix write such a comment as `//` or `/* */`** — rejected by the maintainer: rewriting documentation slashes is what RH8401 does.
- **Keep the exemption by the token a comment belongs to** — rejected: a comment in front of or behind the string belongs to the string's first or last token without being inside the string.
