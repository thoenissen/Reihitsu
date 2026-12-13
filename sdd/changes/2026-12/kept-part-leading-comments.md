# The lines above a kept part stay with the part

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-PIPE-035, FMT-PIPE-037, SHARED-FIX-013, FMT-INDENT-009, FMT-INDENT-010, RH5303-005, RH5304-004, RH5404-003, RH3005-009 |
| Depends on | [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

- **The lines above a part stay with the part.** The layout fixes that keep the code of a construct's parts (SHARED-FIX-013) now also keep the lines above each part: the comment lines, the documentation comments, and the directive lines on their own lines between the line in front of the part and the part's first line. They keep their text as written, so a one-line `/// <summary>x</summary>` stays on one line, and they move with the part by the part's shift, so they keep their columns relative to the part. As for the part's own lines, a comment line in column 0, the line of a directive other than `#region` and `#endregion`, a later line of a comment that spans lines, and a line of disabled text keep their column; a `#region` or `#endregion` line moves with the part (FMT-PIPE-037).
- **The boundary is the trivia the part's first token owns.** The lines above a part are the lines of that token's leading trivia in front of its own line, where that trivia starts at the start of a line. A `///` comment written behind the code in front of the part, which the compiler also gives to the part's first token, is above no part, because it stands on the line of that code: the formatter still moves it onto a line of its own and lays it out, and so it does every line of the trivia behind it. A comment in front of the part's first token on the part's first line is no line above it either; the phases lay out that line, and the lines above the part move by the part's shift, the columns its first token moves.
- **A line above a part that would land left of the construct's line.** Where a line above a part that moves would, by the part's shift, start left of the indentation of the line the construct starts on, the lines above that part are laid out as before, and the part keeps its code.
- **A `///` comment whose markers do not line up.** Where two consecutive lines above a part each hold a `///` comment, the lines above that part stay with it only when each of the two markers is the first text on its line and both start in the same column. Where the markers start in different columns, or a comment such as `/* a */` stands in front of either marker, the lines above that part are laid out as before, and the part keeps its code, whether or not documentation comments are parsed.
- **RH5303 and RH5304 keep laying out the lines above an element.** Both rules report a comment above an element that does not start in the element's column (SHARED-INIT-001), so their fixes lay those lines out as before, to correct what they report.
- **New withholding for a rare class.** Where the lines above the parts stay with them, the fix is withheld when a line above a part that moves has a tab in the whitespace in front of it. A tab in front of a line above a part that keeps its column, such as an indented `#pragma` line, withholds nothing; that line keeps its column and its tab.
- **The layout-only mode of `FormatNodeInDocumentAsync`** keeps the lines above the parts where its caller asks for it (FMT-PIPE-037); every fix that lays out its construct under SHARED-FIX-013 asks for it, apart from those of RH5303 and RH5304.

The rules that reach the change are RH5305, RH5403, RH5404, and RH5417. RH5101 and RH5102 withhold their fix for a comment or a directive inside the argument list (RH5101-004, RH5102-004), RH5105, RH5106, RH5107, RH5108, and RH5109 withhold theirs for a comment or a directive inside the parameter list, one in front of a parameter included (RH5105-004, RH5106-004, RH5107-004, RH5108-004, RH5109-004), RH5306 and RH5307 do not report a list that holds a comment or a directive, and RH5308 withholds its fix for a comment between an operator and its branch (RH5308-005); a comment above a conditional's condition is the leading trivia of the construct itself, which stays as written already (FMT-PIPE-017). RH3005 withholds its fix for a comment or a directive inside the comparison (RH3005-006), so a line above its right operand is not reached, and a line above its left operand is the leading trivia of the comparison itself, which stays as written already (RH3005-009, FMT-PIPE-017).

What stays:

- The blank lines above a part: between two parts they stay as written, and between a brace or a comma and the part the formatter decides them, as before.
- A comment or a directive in front of a token of the construct, such as one in front of the closing brace of a type body, and the `#endregion` there.
- A comment behind a part on its line, and a comment that stands on the part's first line in front of its first token.
- The leading trivia of the construct itself (FMT-PIPE-017), also where the construct's first token is a part's first token, as for RH3005 and RH5308: its lines stay as written, and a tab in front of one of them withholds nothing.
- The whitespace trivia at the end of a line above a part is removed, as at the end of a part's own lines; the whitespace at the end of a comment's text stays, as before.
- Whole-document formatting: the formatter's own output does not change.

The callers that reach the change are the code fixes alone, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*).

## Why

A comment, a documentation comment, or a directive on its own lines above a part goes with that part: it describes or controls the code below it. The diagnostics of these rules are about where the construct's braces, delimiters, and parts start, not about those lines, yet the fixes rewrote them: a one-line documentation summary above a member of a reported type body was spread over three lines, and a comment written at another offset than its member was re-indented. The earlier change kept those lines out of its scope; this change applies the rule a part's own lines follow to the lines above it, so the piece the author wrote — the lines above and the part — keeps its code and moves as one.

## Visible output changes

Every change is a code-fix result. The "before" outputs were measured on this branch, which carries the earlier change, with `scripts/apply-fix.sh`, under LF and CRLF alike. The "after" outputs are derived from the requirements, because the change is not built yet; each was checked to compile and not to be reported again by its rule.

### 1. RH5404 · a documentation comment above a member

```csharp
// input
class K
{
    /// <summary>x</summary>
    int _a; }
```

```csharp
// before
class K
{
    /// <summary>
    /// x
    /// </summary>
    int _a;
}
```

```csharp
// after
class K
{
    /// <summary>x</summary>
    int _a;
}
```

### 2. RH5404 · the lines above a member that moves

```csharp
// input
class K { int _a;
            // c
          /// <summary>x</summary>
//  int _old;
          #region R
          #pragma warning disable CS0169
          int _b;
          #endregion
}
```

```csharp
// before
class K
{
    int _a;
    // c
    /// <summary>
    /// x
    /// </summary>
    //  int _old;
    #region R
#pragma warning disable CS0169
    int _b;

    #endregion
}
```

```csharp
// after
class K
{
    int _a;
      // c
    /// <summary>x</summary>
//  int _old;
    #region R
          #pragma warning disable CS0169
    int _b;

    #endregion
}
```

### 3. RH5404 · a comment that spans lines above a member

```csharp
// input
class K { int _a;
            /* c
               d */
        int _b; }
```

```csharp
// before
class K
{
    int _a;
    /* c
               d */
    int _b;
}
```

```csharp
// after
class K
{
    int _a;
        /* c
               d */
    int _b;
}
```

### 4. RH5404 · a line above a member that would land left of the declaration's line

```csharp
// input
namespace N
{
    class K { int _a;
  // c
        int _b = 1+2;
    // d
        int _c = 3+4; }
}
```

```csharp
// before
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1+2;
        // d
        int _c = 3+4;
    }
}
```

```csharp
// after
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1+2;
    // d
        int _c = 3+4;
    }
}
```

`// c` would start in column 2, left of the declaration's line, so it is laid out as before; `// d` starts in column 4, the indentation of that line, and stays.

### 5. RH5305 · a comment above an element

```csharp
// input
class C
{
    int[] M() => [1,
            // c
        2];
}
```

```csharp
// before
class C
{
    int[] M() => [
                     1,

                     // c
                     2
                 ];
}
```

```csharp
// after
class C
{
    int[] M() => [
                     1,

                         // c
                     2
                 ];
}
```

### 6. RH5403 · a comment above a statement of the other block

```csharp
// input
class C
{
    void M(bool b, int x)
    {
        if (b) { x++; }
        else
        {
                // c
            x--;
        }
    }
}
```

```csharp
// before
class C
{
    void M(bool b, int x)
    {
        if (b)
        {
            x++;
        }
        else
        {
            // c
            x--;
        }
    }
}
```

```csharp
// after
class C
{
    void M(bool b, int x)
    {
        if (b)
        {
            x++;
        }
        else
        {
                // c
            x--;
        }
    }
}
```

### 7. RH5417 · a comment above a statement of the other accessor

```csharp
// input
class C
{
    int _x;

    int P
    {
        get { return _x; }
        set
        {
                // c
            _x = value;
        }
    }
}
```

```csharp
// before
class C
{
    int _x;

    int P
    {
        get
        {
            return _x;
        }
        set
        {
            // c
            _x = value;
        }
    }
}
```

```csharp
// after
class C
{
    int _x;

    int P
    {
        get
        {
            return _x;
        }
        set
        {
                // c
            _x = value;
        }
    }
}
```

### 8. RH5404 · a tab in front of a line above a member

The whitespace in front of `// c` and of `#pragma` is one tab.

```csharp
// input
class K
{
	// c
    int _a; }
```

```csharp
// before
class K
{
    // c
    int _a;
}
```

After: the diagnostic is reported, and no code fix is offered.

```csharp
// input
class K
{
	#pragma warning disable CS0169
    int _a; }
```

```csharp
// before
class K
{
#pragma warning disable CS0169
    int _a;
}
```

```csharp
// after
class K
{
	#pragma warning disable CS0169
    int _a;
}
```

### 9. RH5404 · a comment in the member's column above a member written off its column

Today's fix leaves `// c` in column 4. Now it moves with the member by two columns to the left, and RH5204 then reports the comment line instead of the member, which it reported before the fix. The RH5204 fix moves the comment back to column 4.

```csharp
// input
class K
{
    // c
      private int _a; }
```

```csharp
// before
class K
{
    // c
    private int _a;
}
```

```csharp
// after
class K
{
  // c
    private int _a;
}
```

### 10. RH5404 · a `#region` in the member's column above a member written off its column

The `#region` line moves with `int _a;` by two columns to the left; RH5204 and RH7304 then report it. `#endregion` stands above `int _b;`, which does not move, so it keeps its column. The blank line between `#region R` and `int _a;` lies between the opening brace and the first member, where the formatter decides it, as before.

```csharp
// input
class K
{
    #region R
      int _a;
    #endregion
    int _b; }
```

```csharp
// before
class K
{
    #region R

    int _a;
    #endregion
    int _b;
}
```

```csharp
// after
class K
{
  #region R

    int _a;
    #endregion
    int _b;
}
```

### 11. RH5404 · a comment in front of the member's first token on its line

`/* d */` is laid out with its line, as before; `int` moves six columns to the left, and `// c` moves with it by those six columns.

```csharp
// input
class K { int _a;
            // c
          /* d */ int _b; }
```

```csharp
// before
class K
{
    int _a;
    // c
    /* d */ int _b;
}
```

```csharp
// after
class K
{
    int _a;
      // c
    /* d */ int _b;
}
```

### Unchanged

A `///` comment written behind the code in front of a member, and a comment in front of the closing brace:

```csharp
// input
class K { int _a; /// <summary>x</summary>
    int _b;
        // c
}
```

```csharp
// before and after
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;

    // c
}
```

A `///` comment above a member whose markers start in different columns:

```csharp
// input
class K { int _a;
            /// <summary>
          /// x
              /// </summary>
          int _b; }
```

```csharp
// before and after
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;
}
```

A `///` comment above a member whose first marker stands behind a `/* */` comment, with all markers in one column, where documentation comments are parsed:

```csharp
// input
class K { int _a;
          /* a */ /// <summary>
                  /// x
                  /// </summary>
          int _b = 1+2; }
```

```csharp
// before and after
class K
{
    int _a;
    /* a */
    /// <summary>
    /// x
    /// </summary>
    int _b = 1+2;
}
```

RH5303 and RH5304: a comment above an element is laid out as before, in the element's column (RH5303-005, RH5304-004).

## Decisions

### The lines above a part keep their text and move with the part

The maintainer chose that the comment lines above a part stay as written, like the part's own code: they move with the part by its shift, and a line in column 0 stays in column 0. The comment in front of a closing brace, a `///` written behind code, a trailing comment, and the blank lines stay as before.

### Directive lines above a member follow the same rule

The maintainer chose that a directive line above a member stays as written, as it does inside a member: a `#region` line moves with the member, and every other directive keeps its column. An `#endregion` in front of the closing brace is laid out as before.

### The boundary is the leading trivia that starts a line

The lines above a part are the lines of the part's first token's leading trivia in front of its line, where that trivia starts at the start of a line. A `///` comment written behind code, which the compiler hands to the next token, stands on the line of that code and not above the part, so it is left to the formatter, which moves it onto a line of its own; keeping it with the part would leave it behind the code in front. The boundary rests on where a line stands, not on what it holds: a line above a part that holds a `/* */` comment in front of a `///` comment stays with the part like any other, where no `///` line stands directly above or below it.

### A comment in front of the part's first token does not decide the shift

Where a comment stands in front of the part's first token on the part's first line, the phases lay out that line, and the lines above the part move by the columns the part's first token moves. This follows the maintainer's choice that the lines above move with the part by its shift; it needs no case of its own, because the shift is the part's.

### RH5303 and RH5304 lay out the lines above an element as before

The maintainer chose that the fixes of RH5303 and RH5304 keep laying out the comment lines above an element, in the element's column, as before. Both rules report a comment above an element that does not start in the element's column (SHARED-INIT-001), so keeping such a line with its element would leave the fix's own diagnostic in place (SHARED-FIX-001).

### A line above a part that would land left of the construct's line is laid out as before

The maintainer chose that where a line above a part that moves would start left of the indentation of the construct's line, only the lines above that part are laid out as before, and the part keeps its code. A comment above a part does not decide whether the part's own code is formatted.

### A `///` comment whose markers do not line up is laid out as before

Where the `///` markers of consecutive lines above a part start in different columns, or a comment stands in front of one of them on its line, the lines above that part are laid out as before, and the part keeps its code, as where a line above a part would land left of the construct's line. Where documentation comments are parsed, such a comment is one piece of trivia that starts at its first marker, and the formatter places its later markers from that start, while the lines above a part move by the part's shift; the two agree only where every marker is the first text on its line and all markers start in one column, so keeping the lines with the part otherwise would mean taking the formatter's placement apart. The input is rare, and the condition reads the markers on the lines, so the result does not depend on whether documentation comments are parsed.

### A tab in front of a moving line above a part withholds the fix

The withholding SHARED-FIX-013 states for a part's own lines extends to the lines above it, because the same lines move. A tab in front of a line is rare — RH5601 reports it — and withholding is a cheap check.

## Alternatives considered

- **Keep the text of the lines above a part, but indent them to the part's column** — rejected by the maintainer's choice: it rewrites the author's columns, which the part's own lines keep.
- **Leave the lines above a part to the formatter, as before** — rejected by the maintainer's choice.
- **Lay out the directive lines above a member as before, and keep only the comment lines** — rejected by the maintainer's choice: a directive and a comment next to it would follow two rules.
- **Treat the whole leading trivia of the part's first token as lines above it** — rejected: a `///` comment written behind the code in front of the part stands on that code's line, not above the part, and would stay behind that code.
- **Lay out the part in the formatter's other mode where a line above it would land left of the construct's line** — rejected: a comment would then decide whether the part keeps its code, which the diagnostic is not about.
- **Place each line of a `///` comment above a part by its own marker** — rejected: the formatter places the later markers of a parsed `///` comment from its first marker, and taking that apart for a rare input would add a case of its own.
- **Withhold the fix where the `///` markers above a part do not line up** — rejected: as for a line that would land left, a comment above a part does not decide whether the fix is offered or whether the part keeps its code.
- **Keep the lines above the elements of RH5303 and RH5304 too** — rejected: both rules report a comment above an element that does not start in the element's column, so the fix would leave its own diagnostic in place (SHARED-FIX-001).
