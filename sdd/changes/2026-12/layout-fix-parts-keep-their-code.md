# Layout fixes keep the code of the parts inside the construct they lay out

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-PIPE-035, SHARED-FIX-007, SHARED-FIX-013, RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, RH5404-004, RH5417-003 |
| Depends on | [A layout fix changes only its code](../2026-11/fix-layout-scope.md) |

## What

- **A part keeps its own code.** The fixes of RH5101, RH5102, RH5303 to RH5308, RH5403, RH5404, and RH5417 still lay out the construct their diagnostic is about through the formatter, but each part inside it now keeps its own code: an argument, an element, an inner pattern, the head of an object creation, the target of a nested initializer assignment, a condition and a branch of a conditional, a statement of the construct's own blocks or bodies, and a member of a type body. Only the construct's own tokens and the gaps between them and the parts are laid out as the formatter lays out the construct. SHARED-FIX-013 states this for the fixes, and each rule spec names its construct and its parts.
- **The formatter's node-level entry point gets a layout-only mode.** `FormatNodeInDocumentAsync` lays out a target around the parts its caller names, and makes the decisions that depend on the parts on the parts as kept: whether the construct stays on one line, and the columns of the lines laid out from a token behind a part (FMT-PIPE-035). The fixes use this mode.
- **A line break that formatting would join is joined.** Inside a part, a line break the formatter removes by a join is removed, as before, and the rest of the part keeps its code. A line break the formatter moves across one token, such as one behind a binary operator, stays, also where the formatter moves the next line break of the same construct across a longer operand: `s.Length +⏎s.Length +⏎c` keeps both line breaks behind the `+`. A line break the formatter moves across more than one token and across one token on neither side, such as one behind a `?.` link that the chain layout moves in front of it, keeps nothing: the part that holds it is laid out as on `main`.
- **A part that spans lines moves as one piece.** Its first token goes where the layout puts it, and every later line moves by the same number of columns. A later line laid out from a token that a join inside the part moves keeps its offset to that token instead of moving with the part's first token: a line written in that token's column stays aligned with it, as formatting leaves it, and a line written at another offset keeps that offset. A raw string literal moves with the part, with every line inside it, also a line in a hole of an interpolated string that stands in one of its holes; inside it, only a line in the text of a nested string literal that is not raw, a line inside a comment that spans lines, and a comment line in column 0 keep their column. Outside raw string literals, a line inside another string literal that spans lines, inside a comment that spans lines, or in disabled text keeps its column.
- **A part whose later lines would land left of its construct's line is laid out as before.** When a later line of a part would start left of the indentation of the line the construct starts on, the part is formatted with the construct, as before; the other parts keep their code. A content line of a raw string literal that holds only whitespace counts, at the end of its whitespace; an empty one does not.
- **The construct's shape follows the parts as they stay.** A part written on one line keeps its line, so an argument list or a conditional is judged on it as written, once the joins are made.
- **Blank lines between two parts stay as written.** Between two statements or two members, the fix inserts no blank line and removes none.
- **Nested constructs of the same rule.** A construct inside a part keeps its code with the part, apart from the joins. After one application of the outer fix it stays reported until its own fix runs, and a Fix All corrects both in one application (SHARED-FIX-002, unchanged).
- **New withholding for a rare class.** The fix is withheld when a part that spans lines has a tab in front of one of its lines that moves. A tab in front of a line that keeps its column, such as an indented directive line, withholds nothing; that line keeps its column and its tab.

What stays:

- The header of RH5403 and RH5404, the header of an `else if`, a lambda or an anonymous method in such a header, and the signature of the RH5417 member are laid out as on `main`. Narrowing them is tracked on thoenissen/Reihitsu#1140 together with RH5110.
- The comments and directives in the gaps between parts and delimiters, such as a comment or a documentation comment on its own line above a member of a reported type body, are laid out as on `main`.
- The blank lines between a part and a delimiter, such as a comma, a `?`, a `:`, or a brace, are laid out as on `main`.
- Every existing withholding of these fixes is kept, such as RH5101-004 and RH5102-004 for a comment inside the argument list, and SHARED-FIX-010 for an unsupported shape inside the formatted node, also where that shape lies inside a part.

The callers that reach the change are the code fixes alone, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*). The layout-only mode has no other caller.

## Why

The diagnostics of these rules are about the layout of a construct: where its parts start and where its delimiters go. Formatting the whole construct also formats the code inside each part. That changes code the diagnostic is not about, which SHARED-FIX-006 forbids, and hides the correction in a diff of unrelated changes. `fix-layout-scope.md` kept that behavior only until the parts could be written back into the formatter's layout. Two decisions of that layout depend on the parts — whether the construct stays on one line, and the columns of lines laid out from a token behind a part — and both belong to formatter phases. A step after the formatter would have to predict them, so the formatter's node-level entry point makes them itself, in a mode in which the parts are kept. The maintainer has answered how the parts look (Decisions).

## Visible output changes

Every change is a code-fix result. The "before" outputs were measured on `main` (f487f27d) with `scripts/apply-fix.sh`, under LF and CRLF alike. The "after" outputs are derived from the requirements, because the mode is not built yet; each was checked to compile and not to be reported again by its rule.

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

The same rule holds for an element of RH5303 to RH5306, a branch of RH5308, a member of RH5404 (change 8), and a statement of RH5403 and RH5417 (change 9). A reported RH5307 list has no argument that spans lines (RH5307-002). Change 11 shows the parts whose lines would land left of their construct's line.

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

### 4. RH5101, RH5102, RH5303 to RH5305, RH5308, RH5403, RH5404, RH5417 · a line break inside a part that formatting would join

```csharp
// input
        F(
            out
            var v, 1+2);
        M(x
            += 1+2, y, y);
        var r = a ? s
            .Length : 1+2;
        var x = new  List<int>( 1 ) { s
            .Length, 1+2 };
        int[] a = [s
            .Length, 1+2];
```

```csharp
// before
        F(out var v, 1 + 2);
        M(x += 1 + 2, y, y);
        var r = a ? s.Length : 1 + 2;
        var x = new List<int>(1)
                {
                    s.Length,
                    1 + 2
                };
        int[] a = [
                      s.Length,
                      1 + 2
                  ];
```

```csharp
// after
        F(out var v, 1+2);
        M(x += 1+2, y, y);
        var r = a ? s.Length : 1+2;
        var x = new  List<int>( 1 )
                {
                    s.Length,
                    1+2
                };
        int[] a = [
                      s.Length,
                      1+2
                  ];
```

The line break is joined as before, and the rest of the part keeps its code. The construct's shape follows: an argument list or a conditional whose only line break the join removes is laid out on one line, as before. Each line was measured in its own fixture (RH5101, RH5102, RH5308, RH5303, RH5305 in turn). The same holds for the parts of RH5304, RH5403, RH5404, and RH5417 (*Decisions*, the answer for these four rules):

```csharp
// input
class C { int _x
        = 1+2; }
                    L =
                    {
                        s
                            .Length,
                        1+2
                    }
        if (a > 0) { a++; } else {
            a = s
                .Length+1;
        }
```

```csharp
// before
class C
{
    int _x = 1 + 2;
}
                    L = {
                            s.Length,
                            1 + 2
                        }
        if (a > 0)
        {
            a++;
        }
        else
        {
            a = s.Length + 1;
        }
```

```csharp
// after
class C
{
    int _x = 1+2;
}
                    L = {
                            s.Length,
                            1+2
                        }
        if (a > 0)
        {
            a++;
        }
        else
        {
            a = s.Length+1;
        }
```

A later line laid out from a token that a join moves keeps its offset to that token, and does not move with the part's first token (*Decisions*, the answer on such lines). In the RH5101 lines, the argument `Inner(…)` moves nine columns and the join puts `"a"` eleven columns to the right; the RH5404 member moves six columns to the left, and `"a"` six to the right:

```csharp
// input
        return Outer(
            Inner(
                "a",
                "b"
                    +"x"),
            "c");
        return Outer(
            Inner(
                "a",
                () =>
                {
                    return  1;
                }),
            () => 2);
        return Outer(
            Inner(
                "a",
                 "b"),
            "c");
class C { string _x
        = "a"
            +"b"; }
```

```csharp
// before
        return Outer(Inner("a",
                           "b"
                           + "x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                           {
                               return 1;
                           }),
                     () => 2);
        return Outer(Inner("a",
                           "b"),
                     "c");
class C
{
    string _x = "a"
                + "b";
}
```

```csharp
// after
        return Outer(Inner("a",
                           "b"
                               +"x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                           {
                               return  1;
                           }),
                     () => 2);
        return Outer(Inner("a",
                            "b"),
                     "c");
class C
{
    string _x = "a"
                  +"b";
}
```

Each line was measured in its own fixture. The line written exactly under `"a"` is change 10's last block, which does not change.

A line break that formatting moves rather than joins stays where it is written: `b +⏎a` keeps its line break behind `+` (change 2). A move across one token decides before anything formatting writes further away, so the same holds where one rule moves two line breaks of a construct with an operand of several tokens between them: `s.Length +⏎s.Length +⏎c` keeps both line breaks behind the `+`, `o is int or⏎System.String or⏎long` both behind `or`, `F(s.Length⏎, s.Length⏎, c)` both in front of the commas, and `a ?⏎s.Length :⏎c` its line breaks behind `?` and `:` (FMT-PIPE-035, *Joins inside a part*).

### 5. RH5101, RH5102 · an argument written on one line keeps the list on one line

```csharp
// input
        Q(
            x => { return x; }, 1);
```

```csharp
// before
        Q(x =>
          {
              return x;
          },
          1);
```

```csharp
// after
        Q(x => { return x; }, 1);
```

The lambda keeps its one-line block, so no argument spans lines, and the list stays on one line, which RH5101 and RH5102 do not report.

### 6. RH5303 to RH5307 · the code inside an element, an inner pattern, or an index argument, and the head and the target around them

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

The head of an RH5303 object creation and the target of an RH5304 assignment keep their code too; the head is shown in change 4. Behind a target that keeps its code, the brace and the lines laid out from it follow the target as kept:

```csharp
// input, in an object initializer
                    [1+2] =
                    {
                        1,
                        2
                    }
```

```csharp
// before
                    [1 + 2] = {
                                  1,
                                  2
                              }
```

```csharp
// after
                    [1+2] = {
                                1,
                                2
                            }
```

### 7. RH5308 · a branch, and a conditional in parentheses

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

A conditional that is itself a branch, without parentheses, is still laid out with the outer one, as RH5308-001 checks it with the outer one. Its condition is a part and keeps its code:

```csharp
// input
        var r = a ? 1
            : b==c ? 2 : 3;
```

```csharp
// before
        var r = a
                    ? 1
                    : b == c
                        ? 2
                        : 3;
```

```csharp
// after
        var r = a
                    ? 1
                    : b==c
                        ? 2
                        : 3;
```

### 8. RH5404 · the members of a type body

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

A field with several declarators stays one declaration:

```csharp
// input
class C { int  a, b; int M() => a; }
```

```csharp
// before
class C
{
    int a;
    int b;
    int M()
    {
        return a;
    }
}
```

```csharp
// after
class C
{
    int  a, b;
    int M() => a;
}
```

### 9. RH5403, RH5417 · the statements of a block or a body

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

A statement that spans lines, in the block of an `else` (RH5403) or in the body of another accessor (RH5417), moves as one piece:

```csharp
// input
        if (a > 0) { a++; } else {
                N(1,
                    2);
        }
    int P { get { return _x; } set {
                _x = N(1,
                    2);
            } }
```

```csharp
// before
        if (a > 0)
        {
            a++;
        }
        else
        {
            N(1,
              2);
        }
    int P
    {
        get
        {
            return _x;
        }
        set
        {
            _x = N(1,
                   2);
        }
    }
```

```csharp
// after
        if (a > 0)
        {
            a++;
        }
        else
        {
            N(1,
                2);
        }
    int P
    {
        get
        {
            return _x;
        }
        set
        {
            _x = N(1,
                2);
        }
    }
```

### 10. RH5101, RH5403, RH5404 · a nested construct of the same rule, one application of the outer fix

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

The inner construct is still reported. Its own fix, or a Fix All over the document, gives the "before" layout of the braces, with `int  _x;` kept. The same holds for an object creation in an element and the other rules whose inner layout adds line breaks.

A nested type with a comment in front of its own semicolon keeps its code with the semicolon. It stays reported, and its own fix stays withheld (RH5404-004), so a Fix All gives the same result:

```csharp
// input
class H { class I { int _x; } /* c */; }
```

```csharp
// before
class H
{
    class I
    {
        int _x;
    } /* c */
}
```

```csharp
// after
class H
{
    class I { int _x; } /* c */;
}
```

A nested argument list whose correction is a join is corrected with the outer one, because the line breaks formatting would join are joined inside a part (change 4). This output follows the answer on joins (*Decisions*, *Cases decided by an answered pattern*):

```csharp
// input
        M(
            P(
                1, 2), 3);
```

```csharp
// before and after
        M(P(1, 2), 3);
```

A join that moves a token further than the part's first token keeps the line written under that token aligned with it, as before. This output follows the answer on such lines (*Decisions*):

```csharp
// input
        return Outer(
            Inner(
                "a",
                "b"),
            "c");
```

```csharp
// before and after
        return Outer(Inner("a",
                           "b"),
                     "c");
```

### 11. RH5102, RH5303, RH5404, and every rule whose parts span lines · a part whose later lines would land left of its construct's line — unchanged

```csharp
// input
        return d.GetOrAdd(key, k =>
        {
            return  k.Length;
        });
        var x = new List<int> { N(1,
            2), 3 };
        M(1, a
+ b);
class E { void M()
    {
        M();
    } }
```

```csharp
// before and after
        return d.GetOrAdd(key,
                          k =>
                          {
                              return k.Length;
                          });
        var x = new List<int>
                {
                    N(1,
                      2),
                    3
                };
        M(1,
          a
          + b);
class E
{
    void M()
    {
        M();
    }
}
```

Each of these parts moves to the left, and one of its later lines would then start left of the line the construct starts on: the lambda's `{` in column 3, left of `return`; `2),` in column 0, left of `var`; `+ b` in column -3; `{` of `M` in column -2. Such a part is laid out as before, its code formatted, and the other parts keep their code. The lines are from the RH5102, RH5303, RH5102, and RH5404 fixtures.

The other side of the boundary: a later line that lands exactly in the column of the line the construct starts on keeps its code:

```csharp
// input
        M(a, b +
           c, 3);
```

```csharp
// before
        M(a,
          b
          + c,
          3);
```

```csharp
// after
        M(a,
          b +
        c,
          3);
```

### 12. Every rule whose parts span lines · withheld for a part with a tab in front of one of its lines

```csharp
// input; → is a tab
        M(1, a
→→→→+ b);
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

The part `a⏎+ b` spans lines and has a tab in front of its second line. Before, the fix was offered and replaced the tab (measured). The input is rare: RH5601 reports a tab.

### 13. Every rule whose parts hold a raw string literal · a raw string whose lines do not stand under its opening quotes

```csharp
// input
        M(1, """
            a
            """);
```

```csharp
// before
        M(1,
          """
          a
          """);
```

```csharp
// after
        M(1,
          """
         a
         """);
```

The raw string is the second argument of the RH5102 fix, and it moves with its first line: its opening quotes move from column 13 to column 10, so `a` and the closing quotes move three columns to the left as well, from column 12 to column 9, and keep their columns relative to the opening quotes. Before, the whole argument was formatted, and the formatter aligned its lines under the opening quotes (FMT-RAW-001). The string's value is unchanged, because the content line and the closing quotes move together. A raw string whose lines stand in the column of its opening quotes gives the same result before and after, as change 3 says. The same holds for a raw string in a part of every other rule of this change, such as the statement `var s = """⏎    text⏎    """;` in a block RH5403 reports, whose first token does not move: `text` and the closing quotes keep their columns, where the formatter aligned them under the opening quotes before. Both outputs were measured with `scripts/apply-fix.sh` under LF and CRLF alike, before on `main` (179e7fbb) and after on this change.

### 14. Every rule whose parts span lines · a directive line inside a part

```csharp
// input; → is a tab
        if (a > 0) { a++; }
        else {
          if (b)
          {
→#pragma warning disable CS0168
              a += 2;
          }
        }
```

```csharp
// before
        if (a > 0)
        {
            a++;
        }
        else
        {
            if (b)
            {
#pragma warning disable CS0168
                a += 2;
            }
        }
```

```csharp
// after; → is a tab
        if (a > 0)
        {
            a++;
        }
        else
        {
            if (b)
            {
→#pragma warning disable CS0168
                a += 2;
            }
        }
```

The `#pragma` line lies inside the `if (b)` statement, a part of the RH5403 fix. Before, the part was formatted and the directive line went to column 0 (FMT-INDENT-009). After, it keeps its column and the whitespace in front of it, here a tab; the part's other lines move with its first token. The tab withholds nothing, unlike the tab of change 12, because the directive line does not move (SHARED-FIX-013). A directive line indented with spaces keeps its column the same way: written with four spaces in front of it, it moved to column 0 before and stays in column 4 after. `#region` and `#endregion` lines move with the part, before and after. Both outputs were measured with `scripts/apply-fix.sh` under LF and CRLF alike, before on `main` (179e7fbb) and after on this change.

### 15. Every rule whose parts span lines · a line break the formatter moves across more than one token — the part laid out as before

```csharp
// input
        if (b) { b = !b; } else {
            var r = l
                .Where(x => x != null)
                .FirstOrDefault()?.
                ToString();
            return  r;
        }
```

```csharp
// before
        if (b)
        {
            b = !b;
        }
        else
        {
            var r = l.Where(x => x != null)
                     .FirstOrDefault()
                     ?.ToString();

            return r;
        }
```

```csharp
// after
        if (b)
        {
            b = !b;
        }
        else
        {
            var r = l.Where(x => x != null)
                     .FirstOrDefault()
                     ?.ToString();

            return  r;
        }
```

The chain layout moves the line break behind `?.` in front of the `?`, across the two tokens of the link operator (FMT-BREAK-019). That is neither a move across one token on either side of the removed line break, which the part keeps, nor a join, which the part makes, so the statement that holds it is laid out as before, its code formatted, as change 11 lays out a part that cannot keep its lines; `return  r;` keeps its code, and the blank line in front of it is laid out as before, because the statement in front of it is no longer kept. The same holds for `!.`. A line break behind a `.` link moves across one token and stays where it is written: `.FirstOrDefault().⏎ToString();` keeps its line break, where it became `.FirstOrDefault()⏎.ToString();` before. The lines are from an RH5403 fixture. The before output was measured with `scripts/apply-fix.sh` on `main` (179e7fbb) under LF and CRLF alike; the after output is derived from FMT-PIPE-035.

### 16. Every rule whose parts hold a raw string literal · a line in a hole of the literal, and a content line that holds only whitespace

```csharp
// input
        Q.M(
  $$"""
    a{{F($"x{
  y}z")}}b
    """,
  2);
```

```csharp
// before and after
        Q.M($$"""
              a{{F($"x{
            y}z")}}b
              """,
            2);
```

The line `y}z")}}b` starts in a hole of the non-raw `$"x{…}z"`, which stands in a hole of the raw string. It moves with the raw string, ten columns to the right, before and after (RH5101).

```csharp
// input
        if (b) { b = !b; } else {
        var s = $$"""
            a{{F(
// c
            y)}}b
            """;
        return  s;
        }
```

```csharp
// before
        if (b)
        {
            b = !b;
        }
        else
        {
            var s = $$"""
                      a{{F(
                           // c
                           y)}}b
                      """;

            return s;
        }
```

```csharp
// after
        if (b)
        {
            b = !b;
        }
        else
        {
            var s = $$"""
                a{{F(
// c
                y)}}b
                """;
            return  s;
        }
```

The statement `var s = …` moves four columns to the right, and the lines of its raw string with it, as change 13 states; the comment line in column 0 inside the hole keeps its column, as such a line does elsewhere in a part (RH5403).

```csharp
// input; the line between a and b holds eleven spaces
        M(1, """
            a
           
            b
            """);
```

```csharp
// after
        M(1,
          """
         a
        
         b
         """);
```

The argument moves three columns to the left, and the line that holds only whitespace with it, to eight spaces: it starts in the column of `M`, so the argument keeps its code, as change 13 states. With ten spaces, it would start one column left of `M`, so the argument is laid out as before, as change 11 states; an empty line does not count (RH5102). Before, the argument was formatted in each case, its lines aligned under the opening quotes.

The before outputs were measured with `scripts/apply-fix.sh` on `main` (179e7fbb) under LF and CRLF alike; the after outputs are derived from FMT-PIPE-035.

## Decisions

### Answers of the maintainer

- **The parts keep their own code** — answered in the run of `fix-layout-scope.md` (its *Decisions*, "The code inside the reported construct"): a list element keeps its spacing; the members of a reported type body and the statements of a reported block keep their own shape, with no blank line inserted between them. Changes 1, 6, 7, 8, and 9 follow from it.
- **Where the later lines of a part that spans lines go** — answered in this run: A. The part keeps its code, and its later lines move by as many columns as its first line. A raw string moves with the part; a line inside a verbatim string, a multi-line comment, or disabled text keeps its column. Changes 2 and 3 follow from it.
- **A part whose later lines would land left of its construct's line** — answered in this run: M. Such a part is laid out as on `main`, its code formatted; every other part keeps its code as the previous answer states. Change 11 follows from it; it replaces the withholding the previous answer gave a later line that cannot move far enough to the left.
- **A line break inside a part that formatting would join** — answered in this run: B. It is joined, as on `main`, and the rest of the part keeps its code. The answer named RH5101, RH5102, RH5303, RH5305, and RH5308. Change 4, first block, follows from it.
- **A line break inside a part that formatting would join, in RH5304, RH5403, RH5404, and RH5417** — answered in this run: A. It is joined as in the five rules above, and the rest of the part keeps its code: `int _x⏎= 1+2;` becomes `int _x = 1+2;`, an element `s⏎.Length` becomes `s.Length`, and a statement `a = s⏎.Length+1;` becomes `a = s.Length+1;`. With the previous answer, this covers all nine rules whose parts reach the case; the parts of RH5306 and RH5307 never hold such a line break. Change 4, second block, follows from it.
- **A later line aligned with a token that a join inside the part moves** — answered in this run: A. In the RH5101 fix of `return Outer(⏎Inner(⏎"a",⏎"b"),⏎"c");`, the join puts `"a"` behind `Inner(`, eleven columns right of where it is written, while the part moves nine; `"b"`, written under `"a"`, stays under it in column 27, as on `main`, and does not move by the part's shift to column 25. The rule written from it is narrower than the reason the question gave ("a part whose line breaks are joined is laid out as on `main`"), which would also format `1+2` in `int _x⏎= 1+2;` against the previous answer: the join is made, a later line that the indentation phase aligns with a token the join moves, and that is written in that token's column, takes that token's column, and the code inside the part stays (FMT-PIPE-035). Change 10, last block, follows from it. The next answer states the rule for every line laid out from such a token; this case is its offset 0.
- **A later line laid out from a token that a join inside the part moves, at an offset or not in that token's column** — answered in this run: A. Such a line follows the token it hangs from and keeps the offset to it that it is written with, and so does every line laid out from such a line, such as the block of a lambda and the lines inside it; its code stays (FMT-PIPE-035). In the RH5101 fix, `"b"⏎    +"x"` gives `+"x"` four columns right of the realigned `"b"`, a lambda written under `"a"` stays under it with its block, and a `"b"` written one column right of `"a"` stays one column right of it; in the RH5404 fix, `string _x⏎        = "a"⏎            +"b"` gives `+"b"` two columns right of `"a"`. It holds for RH5101, RH5102, RH5303 to RH5305, RH5308, RH5403, RH5404, and RH5417, whose parts reach a join. The previous answer is its case with offset 0, so the two give one rule. Change 4, third block, follows from it.
- **The shared write-back step** — answered in this run: build it, and build it as a layout-only mode of the formatter's node-level entry point, in which the phases lay out the construct around the parts as kept and each part's code is written back (FMT-PIPE-035).

### Cases decided by an answered pattern

- **Nested constructs (change 10)** follow the first answer: the inner construct is a statement, a member, or the code of a part, and it keeps its shape. A nested type keeps the semicolon behind it with a comment in front of it; its own fix stays withheld for that rare class (RH5404-004).
- **The condition of a nested conditional (change 7)** follows the first answer: it is the interior of an element, which stays as written.
- **The head of an object creation and the target of a nested initializer assignment (changes 4 and 6)** follow the first answer: only the line breaks of the list change. Behind a kept target, the brace and the lines laid out from it follow the target as kept; laying them out in the columns of the formatted target would be reported again.
- **An argument written on one line keeps the list on one line (change 5)** follows the first answer: the lambda is the interior of an element, so it keeps its one-line block, and the list is judged on it.
- **Blank lines between two parts stay** (change 8, `K`) — the first answer's reason, together with SHARED-FIX-006 (*Blank lines*): the blank lines between statements or members are not what the diagnostic is about. The blank lines between a part and a delimiter are laid out as on `main`.
- **A statement that spans lines in RH5403 and RH5417 (change 9)** follows the answer on later lines.
- **A nested argument list whose correction is a join (change 10, last block)** follows the answer on joins in the five rules: the line breaks of the inner list `P(⏎1, 2)` lie inside a part of the outer list, and formatting would join them, so they are joined. A line break formatting would remove is not a layout the author intended. `M(⏎P(⏎1, 2), 3);` therefore becomes `M(P(1, 2), 3);`, as on `main`.
- **A line laid out from a token that a join moves, and that would start left of the construct's line** follows the answer M: it counts like a line that moves by the shift, at the column the token it hangs from gives it, so a part with such a line is laid out as on `main`. A line written in the column of that token never starts left of it, because the token stands behind the part's first token on its line.
- **A raw string literal that starts on a line laid out from a token that a join moves** follows the answer on later lines: a raw string moves with the line it starts on, so its lines move by as many columns as that line.
- **A raw string whose lines do not stand under its opening quotes (change 13)** follows the answer on later lines: a raw string moves with its first line, so its lines keep their columns relative to its opening quotes, also where they do not stand under them, and the formatter's alignment under the opening quotes does not apply inside a part (FMT-PIPE-035).
- **A line break moved across more than one token (change 15)** is refused by its cause: a part in which the line-break phase removes a line break that is moved across one token on neither side and not joined is laid out as on `main`, the fallback the answer M gives a part that cannot keep its lines. A move across one token on either side decides first, whatever the phase writes on the other side: a rule that moves the line breaks of one construct in a single pass, as in `s.Length +⏎s.Length +⏎c`, writes the next line break across the operand between them, and refusing that would withhold the answer on the later lines of a part (A), which keeps the part's code, from code people commonly write. A line break behind a `?.` or `!.` link is rare in a chain that otherwise starts its links on their lines, and no further moves are modelled.
- **The lines inside a raw string literal (change 16)** follow the answer on later lines: a raw string moves with its first line as one piece, so a line in one of its holes moves with it, also where it starts in a hole of a non-raw interpolated string nested there; the lines that keep their column are the ones the answer and SHARED-FIX-007 keep — a line inside the text of a verbatim string or a comment that spans lines, and a comment line in column 0.
- **A content line of a raw string literal that holds only whitespace (change 16)** follows the answer M: it is text of the literal and moves with it, so it counts where it would start left of the construct's line, measured at the end of its whitespace; an empty line does not move and does not count.
- **A directive line inside a part (change 14)** follows the answer on later lines: like a line inside a verbatim string, a multi-line comment, or disabled text, a directive line other than `#region` and `#endregion` keeps its column, as SHARED-FIX-007 classifies it, and keeps the whitespace in front of it, a tab included (FMT-PIPE-035, SHARED-FIX-013).

### A part's code is its tokens

A part runs from its first token to its last token, with the trivia between them. The trivia in front of and behind it belongs to the gaps, which the construct's layout owns. This puts the boundary where the syntax tree puts it, and it leaves the comments in the gaps as they are on `main`.

### The construct and its parts for each rule

Each rule spec names its own parts: the runs of tokens whose layout the rule does not check. A part is usually one node, such as an argument, an element, a statement, or a member, but it need not be: the head of an object creation of RH5303, from `new` through the token in front of the initializer's opening brace, is a run of tokens that is no single node. So the layout-only mode takes each part as a run of whole tokens, not as a node (FMT-PIPE-035). The branches of RH5308 that are conditional expressions, and the complex element initializers of RH5303 and RH5304, are checked by those rules (RH5308-001, SHARED-INIT-002). They therefore belong to the construct, not to its parts, so that one application of the fix still corrects the diagnostic (SHARED-FIX-001). The parts of RH5403 and RH5417 are the statements of the construct's own blocks and bodies; a statement in a block of the header, such as the body of a lambda in an `if` condition, belongs to the header, which stays as on `main`.

### The decisions that depend on the parts belong to the formatter

Whether a list or a conditional stays on one line is decided in the line-break phase, and the column of a line laid out from a token behind a part in the indentation phase. Both are made on the parts as kept, inside the formatter's layout-only mode, and every line's column stays final after the indentation phase (FMT-PIPE-017), the lines of the parts included.

## Alternatives considered

- **Laying out a part's later lines in the columns formatting the document gives them** — rejected by the maintainer's answer A. It needs a line-by-line mapping that does not exist where the formatter joins, splits, or adds lines inside a part.
- **Keeping `main`'s output** — rejected by the maintainer's answer to build the step.
- **Keeping every later line of a part on its shift, also left of its construct's line** — rejected by the maintainer's answer M: it puts the block body of a lambda left of its own statement, and withholds the fix for a member on the line of a type's opening brace, the shape RH5404-005 reports.
- **Keeping a line break inside a part that formatting would join, so the list puts each argument on its own line** — rejected by the maintainer's answer B, and for RH5304, RH5403, RH5404, and RH5417 by the answer A that followed it.
- **A write-back step in the code-fix layer, after the formatter** — rejected by the maintainer's answer on the step: it reads the one-line decision and the anchored columns from a layout made for the formatted parts, so it gives no progress for `a ? s⏎.Length : 2` and a re-reported layout behind `[1+2] =`, or it predicts the formatter's phases.
- **Computing each part's columns inside every fix** — rejected, as in `fix-layout-scope.md`: it predicts the indentation phase.
- **Moving a later line laid out from a token that a join moves by the part's shift, unless it is written exactly in that token's column** — rejected by the maintainer's answer A on such lines: it puts the block of a lambda two columns left of its own `(`, and an operator line far left of the value it continues.
- **Laying out such a line in the column the indentation phase gives it, with its code kept** — rejected by the same answer: it resets lines the author laid out, which the answer on later lines keeps.
- **Withholding the fix for every part with a verbatim string, a comment, or disabled text that spans lines** — rejected by answer A. Those lines keep their column, as on `main`.
- **Keeping a line break that the formatter moves across two tokens, such as one behind `?.`** — not chosen. Keeping it would need the layout-only mode to model each move the line-break phase makes; the move across one token is read from the phase's result, and the rarer moves across more tokens lay out the part as on `main` (change 15).
- **Classifying a line inside a raw string literal by the innermost literal it starts in** — not chosen. It kept a line in a hole of a non-raw interpolated string nested in a raw string's hole in its column, while the raw string's own move moved it, so two rules decided one line's column; the raw string literal now decides for every line inside it (change 16).
- **Counting a tab as one column when a part moves, as a member move does (SHARED-FIX-007)** — not chosen. A tab in front of a part's lines is rare (RH5601), and withholding is a cheap check.
- **Keeping the leading comments of a part, such as a documentation comment above a member of a reported type body** — left to a change of its own. Those comments are trivia in a gap, laid out as on `main`.
