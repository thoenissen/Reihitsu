Role: spec author
Commit: 30561f2
Verdict: shape question

The issue's options are proposals (`agent-filed`). The prompt carried no intended fix or hoped-for verdict. Before the full draft, two shape questions decide the requirement's reach: does keeping the lines in front of a part cover only the text of a comment or also its column, and does it cover directive lines too. Both change visible code-fix output, so they are output questions. I wrote no spec or change doc yet. The full draft follows the answer.

## Changed requirements

_None yet. The full draft waits for the shape answers._

## Examples for the tests

_None yet._

## Examples checked

Every *Before* below was measured on this branch (30561f2, which has the kept-part change) with `scripts/apply-fix.sh <rule> <dir>`, under LF and CRLF alike. The fixtures are under `/tmp/f2181/`. Every input and every *After* option compiles (`scripts/compile-fixture.sh /tmp/f2181/out`: 13 of 13 compiled). Each RH5404 *After* is not reported again (`apply-fix.sh RH5404 /tmp/f2181/outA`: no-diagnostic), and neither is the RH5305 *After* (`apply-fix.sh RH5305 /tmp/f2181/outB`: no-diagnostic).

- The issue's input (`/tmp/f2181/rh5404/a01_doc_one_line.cs`) reproduces on this branch: the one-line summary is spread over three lines.
- Other rules reach the same gap. A comment above a statement in the other block of an `if`/`else` (RH5403) and in the other accessor of a property (RH5417) is re-indented. A comment above an element of a collection expression (RH5305) and of a collection initializer (RH5303) is re-indented the same way.
- RH5101 and RH5102 withhold their fix for a comment inside the argument list (RH5101-004, RH5102-004). RH5308 withholds it for a comment in front of a branch (FMT-UNSUP-008). Those three rules never reach a comment in front of a part.
- Roslyn makes a `///` comment written behind code (`int _a; /// <summary>x</summary>` and `class K { /// …`) the leading trivia of the next part's first token. I checked this with a probe on Microsoft.CodeAnalysis.CSharp 4.14 in `/tmp/f2181/probe`. So "the part's leading trivia" alone would also cover a documentation comment written behind code. The boundary I propose (Internal choices) leaves that comment out.

## Output questions

**1 · RH5404 · Element must not be on a single line (and RH5303 to RH5306, RH5403, RH5417): the comment lines above a part — text and column**

Input (RH5404):
```csharp
class K { int _a;
        // c
    /// <summary>x</summary>
    int _b;
//  int _old;
    int _c; }
```

Before (this branch, same as `main`):
```csharp
class K
{
    int _a;
    // c
    /// <summary>
    /// x
    /// </summary>
    int _b;
    //  int _old;
    int _c;
}
```

After, A (recommended): the comment lines above a member stay as written, like the member's own code. They move with the member when it moves, and a line in column 0 stays there.
```csharp
class K
{
    int _a;
        // c
    /// <summary>x</summary>
    int _b;
//  int _old;
    int _c;
}
```

After, B: the comment text stays as written, but each comment line is indented to the member's column.
```csharp
class K
{
    int _a;
    // c
    /// <summary>x</summary>
    int _b;
    //  int _old;
    int _c;
}
```

After, C: as today (Before).

Both sides of the column boundary, where the member itself moves. Here it moves four columns left:
```csharp
class K { int _a;
          // c
        int _b; }
```
Before, and B:
```csharp
class K
{
    int _a;
    // c
    int _b;
}
```
A: the comment keeps its offset to the member and moves four columns left with it.
```csharp
class K
{
    int _a;
      // c
    int _b;
}
```

The same for an element that moves right (RH5305):
```csharp
class C
{
    int[] M() => [1,
            // c
        2];
}
```
Before, and B:
```csharp
class C
{
    int[] M() => [
                     1,

                     // c
                     2
                 ];
}
```
A:
```csharp
class C
{
    int[] M() => [
                     1,

                         // c
                     2
                 ];
}
```

These stay as today under every option, because none of them is a line above a part:

- A comment in front of the closing brace:
  ```csharp
  class K { int _a;
          // c
  }
  ```
  gives, under every option:
  ```csharp
  class K
  {
      int _a;

      // c
  }
  ```
- A documentation comment written behind the code in front of the member:
  ```csharp
  class K
  {
      int _a; /// <summary>x</summary>
      int _b; }
  ```
  gives, under every option:
  ```csharp
  class K
  {
      int _a;
      /// <summary>
      /// x
      /// </summary>
      int _b;
  }
  ```
- A comment behind a member on its line: `class K { int _a; /* c */ int _b; }` keeps `/* c */` behind `int _a;`, under every option.
- Blank lines: they stay as the earlier change decided. Between two members they stay as written. Between a brace or a comma and the comment, the formatter decides them, as in the blank line above `// c` in the RH5305 example.

The list of rules is complete: RH5101, RH5102, RH5303 to RH5308, RH5403, RH5404, and RH5417. RH5101, RH5102, and RH5308 never reach this case, because they withhold their fix for such a comment.

Why A: a comment above a part belongs to that part, the diagnostic is about where the braces and the parts start, and A applies the rule a part's own lines already follow: keep the code as written and move it as one piece.

**2 · RH5404 · Element must not be on a single line: directive lines above a member**

Input:
```csharp
class K { int _a;
        #region R
    int _b;
    #pragma warning disable CS0169
    int _c;
    #endregion
}
```

Before (this branch, same as `main`):
```csharp
class K
{
    int _a;
    #region R
    int _b;
#pragma warning disable CS0169
    int _c;

    #endregion
}
```

After, A (recommended): a directive line above a member stays as written, as it does inside a member. `#region` moves with the member when the member moves, and any other directive keeps its column.
```csharp
class K
{
    int _a;
        #region R
    int _b;
    #pragma warning disable CS0169
    int _c;

    #endregion
}
```

After, B: as today (Before). The formatter lays out directive lines above a member, and only comment lines follow question 1.

The `#endregion` in front of the closing brace is not above a member, so it is laid out as today under both options, blank line included.

Why A: with A, every line above a part follows one rule, the same rule as the lines inside the part, so a directive and a comment next to it are never treated differently.

## Internal choices

- Boundary of "above a part", in syntax-tree terms (for the draft): the lines of the leading trivia that the part's first token owns, from the first line that starts inside that trivia. A comment that starts on the line of the token in front belongs to no such line, so it is left out. That covers the documentation comment written behind code, which the formatter moves. The alternative, the whole leading trivia, would leave `/// …` behind `int _a;` or behind `{`, a shape the formatter relocates. I recommend the line-based boundary.
- Under A, I plan to classify the lines above a part as FMT-PIPE-035 (*The later lines of a part*) classifies a part's later lines: they move by the part's shift, a comment line in column 0 and a directive line other than `#region`/`#endregion` keep their column, and the later lines of a delimited comment keep their column. I would extend FMT-PIPE-035 and SHARED-FIX-013, plus the RH5404/RH5403/RH5417/RH5303–RH5306 wording ("the comments and directives in the gaps … are laid out as on `main`"), rather than add a rule-specific requirement. The alternative is one new requirement per rule, which would repeat the same rule eleven times.
- A tab in front of a comment line above a part that moves: I plan to put it under the existing SHARED-FIX-013 withholding (a tab in front of a moving line withholds the fix), so the withholding is the same as for the part's own lines.

## Follow-up candidates

_None._
