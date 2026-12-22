# RH3201: an empty line between two comment lines is a paragraph break, whatever kind the comments are

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH3201-001, RH3201-002 |

## What

RH3201 does not report an empty comment that is the paragraph break of a comment block. Until now, only an empty `//` between two lines that start with `//` was such a break. RH3201-002 now covers every ordinary comment as SHARED-COMMENT-001 defines it:

- the empty line may be a `//` or a `/* */` comment;
- the lines around it may hold `//` comments, `/* */` comments, and `///` or `/** */` comments that document nothing, on one line or as part of a comment that spans several lines.

In return, the exception reaches only an empty comment that stands alone on its line. An empty `//` behind code, behind a directive, or behind a comment that has text is reported by RH3201-001 also when the lines above and below it are `//` comments. RH3201-001 now names the cases in which an empty comment is reported, so that it and RH3201-002 agree on both sides of each condition.

## Why

The empty line separates two paragraphs of one piece of prose. That does not depend on the delimiters the author uses, and SHARED-COMMENT-001 already treats every kind of ordinary comment alike for other rules. An empty comment that shares its line with something else separates no paragraphs, and RH3201 already reports it everywhere except between two `//` lines.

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
An empty comment line between two other comment lines is a paragraph break and is not reported.
```

## Decisions

### `//` and `/* */` count alike (answer 1A)

The maintainer decided that both kinds count alike, as the empty line and as the lines around it. A line next to the empty one that holds code does not count, and an empty comment that spans several lines stays reported. A line that holds several comments and no code counts like any other comment line, and several empty lines in a row are judged one by one, as two empty `//` lines already were; both follow from this answer.

### A comment that spans several lines counts (answer 2A)

The maintainer decided that such a comment counts like one on a single line, unless it shares its last line with code.

### A `///` comment that documents nothing counts, one that documents a declaration does not (answer 3A)

The maintainer decided that the first is an ordinary comment. SHARED-COMMENT-001 states which comments document a declaration, so RH3201 refers to it instead of defining it again.

### An empty comment that shares its line is reported (answer 4A)

The maintainer decided that an empty `//` behind code or behind another comment is reported and removed, also between two `//` lines. The same reason, that such a comment separates no paragraphs, covers an empty `//` behind a preprocessor directive.

## Alternatives considered

- **Keep the exception for `//` lines alone** — rejected by the maintainer. A comment block written with `/* */` would lose its paragraph breaks.
- **Let `/* */` lines count around an empty `//`, but always report an empty `/* */`** — rejected by the maintainer. The kinds would count alike on one side only.
- **Count only comments that start and end on the neighbouring line** — rejected by the maintainer. A longer paragraph would then lose the break behind it.
- **Report an empty line next to every `///` or `/** */` comment** — rejected by the maintainer. One that documents nothing is a remark, not documentation.
- **Leave an empty `//` behind code unreported between two `//` lines** — rejected by the maintainer. It would be reported or not depending on lines it has nothing to do with.
