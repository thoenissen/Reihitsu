# Layout fixes keep the code of the parts inside the construct they lay out

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007, SHARED-FIX-013, RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, RH5417-003 |
| Depends on | [A layout fix changes only its code](../2026-11/fix-layout-scope.md) |

## What

- **A part keeps its own code.** The fixes of RH5101, RH5102, RH5303 to RH5308, RH5403, RH5404, and RH5417 still lay out the construct their diagnostic is about through the formatter, but each part inside it now keeps its own code: an argument, an element, an inner pattern, the condition and the branches of a conditional, a statement of a block or a body, and a member of a type body. Only the construct's delimiters and the gaps between them and the parts are laid out as the formatter lays out the construct. SHARED-FIX-013 states this once. Each rule spec names its construct and its parts, and SHARED-FIX-007 points to SHARED-FIX-013 for the lines of a part.
- **A part that spans lines moves as one piece.** Its first token goes where the formatter's layout puts it, and every later line moves by the same number of columns. A raw string literal moves with the part. A line inside another string literal that spans lines, inside a comment that spans lines, or in disabled text keeps its column.
- **The construct's shape follows the parts as they stay.** A part written over several lines counts as spanning lines, also where formatting the document would first join its lines. So an argument list with such an argument gets one argument per line instead of being joined onto one line.
- **Blank lines between two parts stay as written.** The fix inserts none and removes none between two parts.
- **Nested constructs of the same rule.** A construct inside a part keeps its code with the part. After one application of the outer fix it stays reported until its own fix runs, and a Fix All corrects both in one application (SHARED-FIX-002, unchanged).
- **New withholding for a rare class.** The fix is withheld when a part that spans lines has a tab in front of one of its lines, or when a later line of a part has less whitespace in front of it than its shift to the left removes.

What stays:

- The header of RH5403 and RH5404, the header of an `else if`, and the signature of the RH5417 member are laid out as on `main`. Narrowing them is tracked on thoenissen/Reihitsu#1140 together with RH5110.
- The comments and directives in the gaps between parts and delimiters, such as a comment or a documentation comment on its own line above a member of a reported type body, are laid out as on `main`.
- Every existing withholding of these fixes is kept, such as RH5101-004 and RH5102-004 for a comment inside the argument list.

The callers that reach the change are the code fixes alone, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*).

## Why

The diagnostics of these rules are about the layout of a construct: where its parts start and where its delimiters go. Formatting the whole construct also formats the code inside each part. That changes code the diagnostic is not about, which SHARED-FIX-006 forbids, and hides the correction in a diff of unrelated changes. `fix-layout-scope.md` kept that behavior only until a shared step could write the parts back into the formatter's layout. The maintainer has answered how the parts look (Decisions), and this change builds that step.

## Visible output changes

Every change is a code-fix result. The "before" outputs were measured on `main` (f487f27d) with `scripts/apply-fix.sh`, under LF and CRLF alike. The "after" outputs are derived from the requirements, because the step is not built yet.

### 1. RH5101, RH5102 · the spacing inside an argument

```csharp
// input
        M(
            1+2,
            3);
        M(1+2, 3,
          4);
```

```csharp
// before
        M(1 + 2,
          3);
        M(1 + 2,
          3,
          4);
```

```csharp
// after
        M(1+2,
          3);
        M(1+2,
          3,
          4);
```

### 2. RH5101, RH5102 · an argument that spans lines

```csharp
// input
        M(
            a+b
                + c,
            3);
        Q(
            x =>
            {
                int  y = x;
                return y;
            },
            3);
        M(a, b +
                 a, 3);
```

```csharp
// before
        M(a + b
          + c,
          3);
        Q(x =>
          {
              int y = x;

              return y;
          },
          3);
        M(a,
          b
          + a,
          3);
```

```csharp
// after
        M(a+b
              + c,
          3);
        Q(x =>
          {
              int  y = x;
              return y;
          },
          3);
        M(a,
          b +
              a,
          3);
```

The same rule holds for an element of RH5303 to RH5306, a branch of RH5308, and a member of RH5404 (change 7). A reported RH5307 list has no argument that spans lines (RH5307-002).

### 3. RH5101 · a verbatim string in an argument — unchanged

```csharp
// input
        M(
            @"a
b",
            2);
```

```csharp
// before and after
        M(@"a
b",
          2);
```

The line inside the string keeps its column, before and after. The lines of a raw string literal move with its first line, before and after, as the RH5101 example under SHARED-FIX-007 shows.

### 4. RH5101, RH5102 · a line break inside an argument that formatting the document would join

```csharp
// input
        F(
            out
            var v, 1);
        M(x
            += 1, y, y);
```

```csharp
// before
        F(out var v, 1);
        M(x += 1, y, y);
```

```csharp
// after
        F(out
          var v,
          1);
        M(x
            += 1,
          y,
          y);
```

This is the same for `M(e⏎.B, y, y)`, which becomes `M(e⏎.B,⏎y,⏎y)`, and for every other line break inside an argument that FMT-BREAK-015, FMT-BREAK-047, or FMT-BREAK-061 would join. These outputs follow answer 1A, read as "the part keeps its line breaks"; see *Decisions*.

### 5. RH5303 to RH5307 · the code inside an element, an inner pattern, or an index argument

```csharp
// input
        var  x=new List<int> { 1+2,
            3 };
                    L =
                    {
                        1+2,
                        2
                    }
        int[] a = [1+2,
                   2];
        var b = v is [>  1, .. var  rest
                     ];
        var c = m[1+2,
                  2];
```

```csharp
// before
        var  x=new List<int>
               {
                   1 + 2,
                   3
               };
                    L = {
                            1 + 2,
                            2
                        }
        int[] a = [
                      1 + 2,
                      2
                  ];
        var b = v is [
                         > 1,
                         .. var rest
                     ];
        var c = m[1 + 2, 2];
```

```csharp
// after
        var  x=new List<int>
               {
                   1+2,
                   3
               };
                    L = {
                            1+2,
                            2
                        }
        int[] a = [
                      1+2,
                      2
                  ];
        var b = v is [
                         >  1,
                         .. var  rest
                     ];
        var c = m[1+2, 2];
```

Each line was measured in its own fixture (RH5303, RH5304, RH5305, RH5306, RH5307 in turn), with the variable names adapted here; the `L =` assignment stands in an object initializer.

### 6. RH5308 · a branch, and a conditional in parentheses

```csharp
// input
        var  r=a ? b+1
            : 2;
        var x = a ?
                c+1 :
                (b ? 2 : 3);
```

```csharp
// before
        var  r=a
                   ? b + 1
                   : 2;
        var x = a
                    ? c + 1
                    : (b
                           ? 2
                           : 3);
```

```csharp
// after
        var  r=a
                   ? b+1
                   : 2;
        var x = a
                    ? c+1
                    : (b ? 2 : 3);
```

A conditional that is itself a branch, without parentheses, is still laid out with the outer one, as RH5308-001 checks it with the outer one.

### 7. RH5404 · the members of a type body

```csharp
// input
class C { int  _x; int M() => _x; [System.Obsolete] void N() { } }

class D { int M(int a,
            int  b) => a; }

class K
{
    int  _a;


    [System.Obsolete, System.CLSCompliant(false)]
    void M() { var x = 1; }

    int P => _a;
    int _y; }
```

```csharp
// before
class C
{
    int _x;
    int M()
    {
        return _x;
    }
    [System.Obsolete]
    void N()
    {
    }
}

class D
{
    int M(int a,
          int b)
    {
        return a;
    }
}

class K
{
    int _a;

    [System.Obsolete]
    [System.CLSCompliant(false)]
    void M()
    {
        var x = 1;
    }

    int P => _a;
    int _y;
}
```

```csharp
// after
class C
{
    int  _x;
    int M() => _x;
    [System.Obsolete] void N() { }
}

class D
{
    int M(int a,
      int  b) => a;
}

class K
{
    int  _a;


    [System.Obsolete, System.CLSCompliant(false)]
    void M() { var x = 1; }

    int P => _a;
    int _y;
}
```

The two blank lines between `_a` and the attribute stay.

### 8. RH5403, RH5417 · the statements of a block or a body

```csharp
// input
        if (a > 0) { int  y = a; a++; }
    int M(int a) { int  y = a; return y; }
```

```csharp
// before
        if (a > 0)
        {
            int y = a;

            a++;
        }
    int M(int a)
    {
        int y = a;

        return y;
    }
```

```csharp
// after
        if (a > 0)
        {
            int  y = a;
            a++;
        }
    int M(int a)
    {
        int  y = a;
        return y;
    }
```

### 9. RH5403, RH5404 · a nested construct of the same rule, one application of the outer fix

```csharp
// input
        if (a > 0) { if (a > 1) { a++; } }
class A { class B { int  _x; } }
```

```csharp
// before
        if (a > 0)
        {
            if (a > 1)
            {
                a++;
            }
        }
class A
{
    class B
    {
        int _x;
    }
}
```

```csharp
// after
        if (a > 0)
        {
            if (a > 1) { a++; }
        }
class A
{
    class B { int  _x; }
}
```

The inner construct is still reported. Its own fix, or a Fix All over the document, gives the "before" layout of the braces, with `int  _x;` kept. The same holds for an argument list in an argument, an object creation in an element, and the other rules.

### 10. RH5101, RH5102 · withheld for a part that cannot move

```csharp
// input
        M(1, a
+ b);
```

```csharp
// before
        M(1,
          a
          + b);
```

```csharp
// after
no fix offered
```

The argument `a⏎+ b` moves three columns to the left, and its second line, in column 0, cannot. The same holds for a part that spans lines with a tab in front of one of its lines. Before, the fix was offered and replaced the tab (measured: `a⏎→→→→+ b` became `a⏎  + b` under the argument). Both inputs are rare: RH5601 reports a tab.

## Decisions

### Answers of the maintainer

- **The parts keep their own code** — answered in the run of `fix-layout-scope.md` (its *Decisions*, "The code inside the reported construct"): a list element keeps its spacing; the members of a reported type body and the statements of a reported block keep their own shape, with no blank line inserted between them. Changes 1, 5, 6, 7, and 8 follow from it.
- **Where the later lines of a part that spans lines go** — answered in this run: A. The part keeps its code, and its later lines move by as many columns as its first line. A raw string moves with the part; a line inside a verbatim string, a multi-line comment, or disabled text keeps its column; a later line that cannot move far enough to the left withholds the fix. Changes 2, 3, and 10 follow from it.
- **The shared write-back step** — answered in this run: build it.

### Cases decided by an answered pattern

- **Nested constructs (change 9)** follow the first answer: the inner construct is a statement, a member, or the code of a part, and it keeps its shape.
- **Blank lines between two parts stay** (change 7, `K`) — the first answer's reason, together with SHARED-FIX-006 (*Blank lines*): the blank lines between parts are not what the diagnostic is about.
- **A line break inside an argument that formatting would join (change 4)** — decided by answer A's reason in this draft: one shift for the whole part, with no line mapping, keeps every line break of the part. The construct's shape then follows the part as it stays, which is the only shape the rule does not report again. If the lead asks this case instead, it is an open output question until answered.

### A part's code is its tokens

A part runs from its first token to its last token, with the trivia between them. The trivia in front of and behind it belongs to the gaps, which the construct's layout owns. This puts the boundary where the syntax tree puts it, and it leaves the comments in the gaps as they are on `main`.

### The construct and its parts for each rule

Each rule spec names its own parts: the subtrees whose layout the rule does not check. The branches of RH5308 that are conditional expressions, and the complex element initializers of RH5303 and RH5304, are checked by those rules (RH5308-001, SHARED-INIT-002). They therefore belong to the construct, not to its parts, so that one application of the fix still corrects the diagnostic (SHARED-FIX-001).

## Alternatives considered

- **B: the fix lays out a part's later lines in the columns formatting the document gives them** — rejected by the maintainer's answer. It needs a line-by-line mapping that does not exist where the formatter joins, splits, or adds lines inside a part.
- **C: keep `main`'s output** — rejected by the maintainer's answer to build the step.
- **Computing each part's columns inside every fix** — rejected, as in `fix-layout-scope.md`: it predicts the indentation phase.
- **Joining the line breaks inside a part that the formatter's list layout joins (FMT-BREAK-015, FMT-BREAK-047, FMT-BREAK-061), and keeping the rest of the part** — not chosen. The part's line structure would then change, which brings back the mapping that answer A rules out. If the maintainer prefers this output for change 4, it replaces that change only.
- **Withholding the fix for every part with a verbatim string, a comment, or disabled text that spans lines** — rejected by answer A. Those lines keep their column, as on `main`.
- **Counting a tab as one column when a part moves, as a member move does (SHARED-FIX-007)** — not chosen. A tab in front of a part's lines is rare (RH5601), and withholding is a cheap check.
- **Keeping the leading comments of a part, such as a documentation comment above a member of a reported type body** — left to a change of its own. Those comments are trivia in a gap, laid out as on `main`.
