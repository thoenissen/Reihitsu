# RH3201: an empty line between two comment lines is a paragraph break, whatever kind the comments are

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3201-001, RH3201-002 |

## What

RH3201 does not report an empty comment that is the paragraph break of a comment block. Until now, only an empty `//` between two lines that start with `//` was such a break. RH3201-002 now covers every ordinary comment as SHARED-COMMENT-001 defines it:

- the empty line may be a `//` or a `/* */` comment;
- the lines around it may hold `//` comments, `/* */` comments, and `///` or `/** */` comments that document nothing, on one line or as part of a comment that spans several lines.

In return, the exception reaches only a line that holds nothing but empty comments, each of which starts and ends on it, and the empty comments that form such a line once the empty comments that span several lines in front of them are removed. An empty `//` behind code, behind a directive, or behind a comment that has text is reported by RH3201-001 also when the lines above and below it are `//` comments. A neighbouring comment that follows code or shares its last line with code does not count.

RH3201-001 reports every empty comment that RH3201-002 does not exempt, so the boundary is stated once.

## Why

The empty line separates two paragraphs of one piece of prose. That does not depend on the delimiters the author uses, and SHARED-COMMENT-001 already treats every kind of ordinary comment alike for other rules. An empty comment that shares its line with something that is not empty separates no paragraphs, and RH3201 already reports it everywhere except between two `//` lines.

## Visible output changes

`{|RH3201:…|}` marks a reported comment. The code fix removes each reported comment as before; its rules (RH3201-005 to RH3201-008) do not change.

### Diagnostic — an empty line next to a `/* */` comment, and an empty `/* */` line

```csharp
class C
{
    /* First. */
    //
    // Second.
    int _a;

    /* First. */
    //
    /* Second. */
    int _b;

    // First.
    /* */
    // Second.
    int _c;

    /* First. */
    /* */
    /* Second. */
    int _d;
}
```

Before, all four empty comments are reported, and the fix removes their lines:

```csharp
class C
{
    /* First. */
    {|RH3201://|}
    // Second.
    int _a;

    /* First. */
    {|RH3201://|}
    /* Second. */
    int _b;

    // First.
    {|RH3201:/* */|}
    // Second.
    int _c;

    /* First. */
    {|RH3201:/* */|}
    /* Second. */
    int _d;
}
```

After: none is reported; the code stays as the input shows it.

### Diagnostic — an empty line next to a comment that spans several lines

```csharp
class C
{
    /* First,
       continued. */
    //
    // Second.
    int _a;

    // First.
    //
    /* Second,
       continued. */
    int _b;
}
```

Before, both are reported, and the fix removes their lines:

```csharp
class C
{
    /* First,
       continued. */
    {|RH3201://|}
    // Second.
    int _a;

    // First.
    {|RH3201://|}
    /* Second,
       continued. */
    int _b;
}
```

After: neither is reported; the code stays as the input shows it.

### Diagnostic — an empty line next to a `///` comment that documents nothing

```csharp
class C
{
    void M()
    {
        // First.
        //
        /// Second.
        M();

        /// First.
        //
        /// Second.
        M();
    }
}
```

Before, both are reported, and the fix removes their lines:

```csharp
class C
{
    void M()
    {
        // First.
        {|RH3201://|}
        /// Second.
        M();

        /// First.
        {|RH3201://|}
        /// Second.
        M();
    }
}
```

After: neither is reported; the code stays as the input shows it.

The same holds for a `///` comment in front of a declaration that a later `///` comment detaches from it. Input:

```csharp
class C
{
    /// <summary>Old.</summary>
    //
    // Note.
    /// <summary>New.</summary>
    int _a;
}
```

Before, the `//` is reported, and the fix removes its line:

```csharp
class C
{
    /// <summary>Old.</summary>
    {|RH3201://|}
    // Note.
    /// <summary>New.</summary>
    int _a;
}
```

After: not reported; the code stays as the input shows it.

### Diagnostic and code fix — an empty `//` that shares its line, between two `//` lines

```csharp
class C
{
    // First.
    int _a; //
    // Second.
    int _b;

    // Third.
    /* a */ //
    // Fourth.
    int _c;

    // Fifth.
#pragma warning disable CS0169 //
    // Sixth.
    int _d;
}
```

Before: none is reported.

After, all three are reported:

```csharp
class C
{
    // First.
    int _a; {|RH3201://|}
    // Second.
    int _b;

    // Third.
    /* a */ {|RH3201://|}
    // Fourth.
    int _c;

    // Fifth.
#pragma warning disable CS0169 {|RH3201://|}
    // Sixth.
    int _d;
}
```

and the fix removes them:

```csharp
class C
{
    // First.
    int _a;
    // Second.
    int _b;

    // Third.
    /* a */
    // Fourth.
    int _c;

    // Fifth.
#pragma warning disable CS0169
    // Sixth.
    int _d;
}
```

### Diagnostic — an empty line next to a line that holds several comments, and several empty lines in a row

```csharp
class C
{
    /* a */ // First.
    //
    // Second.
    int _a;

    // First.
    /* */
    //
    // Second.
    int _b;
}
```

Before, all three are reported. The fix removes the first one's line and the empty `/* */` line; the last `//` then stands between two `//` lines and stays:

```csharp
class C
{
    /* a */ // First.
    {|RH3201://|}
    // Second.
    int _a;

    // First.
    {|RH3201:/* */|}
    {|RH3201://|}
    // Second.
    int _b;
}
```

After: none is reported; the code stays as the input shows it.

### Diagnostic — several empty comments on one line

```csharp
class C
{
    // First.
    /* */ /* */
    // Second.
    int _a;

    // First.
    /* */ //
    // Second.
    int _b;
}
```

Before, the `//` is not reported and the other three are:

```csharp
class C
{
    // First.
    {|RH3201:/* */|} {|RH3201:/* */|}
    // Second.
    int _a;

    // First.
    {|RH3201:/* */|} //
    // Second.
    int _b;
}
```

and the fix removes them:

```csharp
class C
{
    // First.
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;
}
```

After: none is reported; the code stays as the input shows it.

### Diagnostic — several empty `/* */` lines at the edge of a comment block

```csharp
class C
{
    /* */
    /* */
    /* */
    int _a;

    // First.
    /* */
    /* */
    int _b;
}
```

Before, all five are reported:

```csharp
class C
{
    {|RH3201:/* */|}
    {|RH3201:/* */|}
    {|RH3201:/* */|}
    int _a;

    // First.
    {|RH3201:/* */|}
    {|RH3201:/* */|}
    int _b;
}
```

After, an empty line that has a comment line on both sides is not reported:

```csharp
class C
{
    {|RH3201:/* */|}
    /* */
    {|RH3201:/* */|}
    int _a;

    // First.
    /* */
    {|RH3201:/* */|}
    int _b;
}
```

The fix removes the reported lines. The one left over then stands next to code, is reported in turn, and is removed by a second application, as it already was for `//` lines. The result is the same before and after:

```csharp
class C
{
    int _a;

    // First.
    int _b;
}
```

### Diagnostic — an empty line next to an empty comment that spans several lines

```csharp
class C
{
    /*
    */
    //
    // Second.
    int _a;

    // First.
    /*
    */
    //
    // Second.
    int _b;
}
```

Before, all four are reported:

```csharp
class C
{
    {|RH3201:/*
    */|}
    {|RH3201://|}
    // Second.
    int _a;

    // First.
    {|RH3201:/*
    */|}
    {|RH3201://|}
    // Second.
    int _b;
}
```

After, only the comments that span several lines are reported:

```csharp
class C
{
    {|RH3201:/*
    */|}
    //
    // Second.
    int _a;

    // First.
    {|RH3201:/*
    */|}
    //
    // Second.
    int _b;
}
```

The fix removes their lines. The `//` of `_a` then stands next to code, is reported in turn, and is removed by a second application; the `//` of `_b` stands between two comment lines and stays:

```csharp
class C
{
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;
}
```

### Diagnostic and code fix — empty comments behind an empty comment that spans several lines

```csharp
class C
{
    // First.
    /*
    */ /* */
    // Second.
    int _a;

    // First.
    /*
    */ //
    // Second.
    int _b;

    // First.
    /*
    */ /* */ //
    // Second.
    int _c;

    // First.
    /*
    */ /*
    */ /* */
    // Second.
    int _d;

    // First.
    /* */ /*
    */ /* */
    // Second.
    int _e;
}
```

Before, every empty comment is reported:

```csharp
class C
{
    // First.
    {|RH3201:/*
    */|} {|RH3201:/* */|}
    // Second.
    int _a;

    // First.
    {|RH3201:/*
    */|} {|RH3201://|}
    // Second.
    int _b;

    // First.
    {|RH3201:/*
    */|} {|RH3201:/* */|} {|RH3201://|}
    // Second.
    int _c;

    // First.
    {|RH3201:/*
    */|} {|RH3201:/*
    */|} {|RH3201:/* */|}
    // Second.
    int _d;

    // First.
    {|RH3201:/* */|} {|RH3201:/*
    */|} {|RH3201:/* */|}
    // Second.
    int _e;
}
```

and Fix All removes them all. The single fixes, applied one after another from the top, give the same result for `_a`, `_d`, and `_e`, but leave the `//` of `_b` and of `_c`, which then stands between two `//` lines:

```csharp
class C
{
    // First.
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;

    // First.
    //
    // Second.
    int _c;

    // First.
    // Second.
    int _d;

    // First.
    // Second.
    int _e;
}
```

After, the comments behind the last one that spans several lines are not reported:

```csharp
class C
{
    // First.
    {|RH3201:/*
    */|} /* */
    // Second.
    int _a;

    // First.
    {|RH3201:/*
    */|} //
    // Second.
    int _b;

    // First.
    {|RH3201:/*
    */|} /* */ //
    // Second.
    int _c;

    // First.
    {|RH3201:/*
    */|} {|RH3201:/*
    */|} /* */
    // Second.
    int _d;

    // First.
    {|RH3201:/* */|} {|RH3201:/*
    */|} /* */
    // Second.
    int _e;
}
```

and the single fixes and Fix All give the same result, which holds the paragraph break that is left:

```csharp
class C
{
    // First.
    /* */
    // Second.
    int _a;

    // First.
    //
    // Second.
    int _b;

    // First.
    /* */ //
    // Second.
    int _c;

    // First.
    /* */
    // Second.
    int _d;

    // First.
    /* */
    // Second.
    int _e;
}
```

### Diagnostic — an empty line below a comment whose last line starts with `//`

```csharp
class C
{
    /* First,
    // continued. */ int _a;
    //
    // Second.
    int _b;

    int _c; /* First,
    // continued. */
    //
    // Second.
    int _d;

    /** <summary>First,
    // continued.</summary> */
    //
    // Second.
    int _e;
}
```

Before: none is reported, because the line above each empty comment starts with the characters `//`.

After, all three are reported, because the comment above shares its last line with code, starts behind code, or documents a declaration:

```csharp
class C
{
    /* First,
    // continued. */ int _a;
    {|RH3201://|}
    // Second.
    int _b;

    int _c; /* First,
    // continued. */
    {|RH3201://|}
    // Second.
    int _d;

    /** <summary>First,
    // continued.</summary> */
    {|RH3201://|}
    // Second.
    int _e;
}
```

and the fix removes their lines:

```csharp
class C
{
    /* First,
    // continued. */ int _a;
    // Second.
    int _b;

    int _c; /* First,
    // continued. */
    // Second.
    int _d;

    /** <summary>First,
    // continued.</summary> */
    // Second.
    int _e;
}
```

### Diagnostic — an empty line below a string whose last line starts with `//`

```csharp
class C
{
    void M()
    {
        var x = @"
// text";
        //
        // Second.
        M();
    }
}
```

Before: not reported, because the last line of the string starts with the characters `//`.

After, it is reported, and the fix removes its line:

```csharp
class C
{
    void M()
    {
        var x = @"
// text";
        {|RH3201://|}
        // Second.
        M();
    }
}
```

RH3201-001 already required this report: the line above the comment does not start with a comment.

### Rule page — `documentation/rules/RH3201.md`, last sentence of the description

Before:

```text
An empty `//` line between two other `//` lines is a paragraph break and is not reported.
```

After:

```text
An empty comment line between two other comment lines is a paragraph break and is not reported, unless one of the two belongs to the documentation comment of a declaration.
```

## Decisions

### `//` and `/* */` count alike (answer 1A)

The maintainer decided that both kinds count alike, as the empty line and as the lines around it. A line next to the empty one that holds code does not count, and an empty comment that spans several lines stays reported. A line that holds several comments and no code counts like any other comment line, and several empty lines in a row are judged one by one, as two empty `//` lines already were; both follow from this answer, also where the empty lines stand at the edge of a comment block.

### A comment that spans several lines counts (answer 2A)

The maintainer decided that such a comment counts like one on a single line, unless it shares its last line with code. This includes a comment that is empty itself: it is reported, and the empty line next to it is not.

### A comment that starts behind code does not count

The maintainer decided that an empty line next to a comment that starts behind code stays reported. Such a comment is a remark on the code in front of it, not a paragraph of the prose below it.

A second comment that starts on the last line of such a comment follows this answer: it continues the remark on the code, and the formatter separates it from the comment below with a blank line in the same way, after which the empty comment is reported anyway. The empty line below it therefore stays reported:

```csharp
class C
{
    int _a; /* First,
               continued. */ /* More,
                                continued. */
    {|RH3201://|}
    // Second.
    int _b;
}
```

### A line of several empty comments is one empty line

The maintainer decided that a line that holds nothing but empty comments, each starting and ending on it, counts as an empty line, and that none of its comments is reported between comment lines. The line separates the two paragraphs, and the result does not depend on whether the comments are fixed together or one at a time. A `///` or `/** */` comment is not an empty comment in the sense of RH3201-001, so a line that holds one is not such a line.

### Behind an empty comment that spans several lines, the empty comments are the paragraph break that is left

The maintainer left this choice to the run's recommendation, which was taken: between comment lines, only the comment that spans several lines is reported, and the empty comments that follow it on its last line are not, for `/* */` and `//` alike. They are the paragraph break that is left once it is gone, and Fix All and the single fixes then give the same result, as SHARED-FIX-002 requires. All empty comments stay reported where the lines also hold code or a comment that has text, or where the line above or below is no comment line of the block; there, the comments left over separate no paragraphs.

Several such comments in a row (`_d` under *empty comments behind an empty comment that spans several lines*) follow for the same reason: each is removed in turn, and what stands behind the last one is left.

An empty comment in front of the one that spans several lines stays reported. Where empty comments also follow behind (`_e`), those are not reported: the fixes remove everything in front of them, so any other answer would make Fix All and the single fixes differ.

### A `///` comment that documents nothing counts, one that documents a declaration does not (answer 3A)

The maintainer decided that the first is an ordinary comment. SHARED-COMMENT-001 states which comments document a declaration, so RH3201 refers to it instead of defining it again.

### An empty comment that shares its line is reported (answer 4A)

The maintainer decided that an empty `//` behind code or behind another comment is reported and removed, also between two `//` lines. The same reason, that such a comment separates no paragraphs, covers an empty `//` behind a preprocessor directive.

### The rule page names the documentation comment

The maintainer decided the sentence shown under *Rule page*, with its exception for the documentation comment of a declaration.

## Alternatives considered

- **Keep the exception for `//` lines alone** — rejected by the maintainer. A comment block written with `/* */` would lose its paragraph breaks.
- **Let `/* */` lines count around an empty `//`, but always report an empty `/* */`** — rejected by the maintainer. The kinds would count alike on one side only.
- **Count only comments that start and end on the neighbouring line** — rejected by the maintainer. A longer paragraph would then lose the break behind it.
- **Report an empty line next to every `///` or `/** */` comment** — rejected by the maintainer. One that documents nothing is a remark, not documentation.
- **Leave an empty `//` behind code unreported between two `//` lines** — rejected by the maintainer. It would be reported or not depending on lines it has nothing to do with.
- **Do not count a line next to the empty one only when that line itself holds code** — rejected by the maintainer. A remark that starts behind code would then count as a paragraph as soon as it runs on to the next line.
- **Report every empty comment that shares its line with another empty one** — rejected by the maintainer. Fixing one of the two would leave the other as an unreported paragraph break, while Fix All would remove both.
- **Report the empty comments behind an empty comment that spans several lines as well** — rejected with the recommendation the maintainer left the choice to. The single fixes would leave them as an unreported paragraph break, while Fix All would remove them.
- **Say on the rule page only that an empty line between two comment lines is not reported** — rejected by the maintainer. The sentence would promise that for a line next to a `/// <summary>` line, which is reported.
