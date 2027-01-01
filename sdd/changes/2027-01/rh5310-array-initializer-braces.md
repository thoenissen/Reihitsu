# RH5310: an analyzer rule for the braces of multi-line array initializers

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | the new spec RH5310; FMT-BREAK-046 (its reason names the rule, and it names the line terminators it already covers; no change of the requirement) |

## What

A new layout rule, RH5310 — Braces of multi-line array initializers should be on their own lines, reports each brace of an array initializer that spans several lines when

- the opening brace of a `new` or `stackalloc` array creation, or of a row of a multi-dimensional array, does not start its line,
- the first element stands on the line of the opening brace,
- the closing brace does not start its line, or
- the element behind a row that spans several lines does not start its line; the row's closing brace is reported.

It is a warning, enabled by default. Its code fix supports Fix All and lays out the braces of the whole array, its rows included, as the formatter does; the elements and the rows on one line keep their code, and the comma behind the last element goes.

The formatter's requirement does not change. One bug against it is fixed with the rule, because the rule and the formatter would otherwise disagree for good: FMT-BREAK-046 puts the braces on lines of their own when a line break stands inside a token, but the formatter did not see U+0085, U+2028, or U+2029 inside a string that can span lines, so it left `new[] { @"a⏎b" }` on one line when `⏎` is one of the three.

## Why

The formatter puts the braces of a multi-line array initializer on lines of their own (FMT-BREAK-046), but no rule reported a brace that stands elsewhere, so code that is not run through the formatter could keep it. RH5303 puts every element of a collection initializer on a line of its own, while an array keeps the rows its author arranged; an array initializer is a different construct with a different layout, so it gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, RH5310 does not exist: none of the marked braces below is reported, and no other rule reports the line of a brace, apart from RH5111, which reports a value below the `=`. The message of every diagnostic is `Braces of multi-line array initializers should be on their own lines.`, and the code fix is titled `Put the braces of the array initializer on their own lines`.

### 1. A new rule for braces that share a line with an element or another brace

```csharp
class C
{
    void M(int y)
    {
        int[,] b = {|RH5310:{|} {|RH5310:{|}
            1, 2
        {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
        var d = new[]
                {
                    1,
                    2, {|RH5310:}|};
        int[][] e = {|RH5310:{|} new[] {|RH5310:{|} 1,
                              2 {|RH5310:}|} {|RH5310:}|};
    }
}
```

After the code fix; the array creation inside `e` is fixed by an application of its own, every other array by one application:

```csharp
class C
{
    void M(int y)
    {
        int[,] b = {
                       {
                           1, 2
                       },
                       { 3, 4 }
                   };
        var d = new[]
                {
                    1,
                    2
                };
        int[][] e = {
                        new[]
                        {
                            1,
                            2
                        }
                    };
    }
}
```

An initializer on one line, rows on one line that share a line, and an array creation behind the closing brace of another one are not reported:

```csharp
class C
{
    void M(int y)
    {
        var a = new[] { 1, 2 };
        int[,] c = {
                       { 1, 2 }, { 3, 4 },
                       { 5, 6 }
                   };
        int[][] f = {
                        new[]
                        {
                            1
                        }, new[] { 2 }
                    };
    }
}
```

The code fix of RH5301 writes an object initializer over several lines and leaves the braces of the array around it, so RH5310 reports them afterwards. From `var g = new[] { new X { A = 1 } };`, which RH5310 does not report, it gives:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    void M(int y)
    {
        var g = new[] {|RH5310:{|} new X
                        {
                            A = 1
                        } {|RH5310:}|};
    }
}
```

### 2. An opening brace behind `new` or `stackalloc`

```csharp
class C
{
    void M(int y)
    {
        var e = new[] {|RH5310:{|}
            1, 2
        };
        System.Span<int> s = stackalloc int[] {|RH5310:{|}
            1, 2
        };
        var g = new int[] {|RH5310:{|}
        };
        int[] f = {
                      1, 2
                  };
        int[] h = {
        };
    }
}
```

After the code fix:

```csharp
class C
{
    void M(int y)
    {
        var e = new[]
                {
                    1, 2
                };
        System.Span<int> s = stackalloc int[]
                             {
                                 1, 2
                             };
        var g = new int[]
                {
                };
        int[] f = {
                      1, 2
                  };
        int[] h = {
        };
    }
}
```

The braces behind the `=` of `f` and `h` are not reported.

### 3. The opening brace of a declaration below the `=`

```csharp
class C
{
    void M(int y)
    {
        int[] a =
        {|RH5310:{|} 1,
          2
        };
        int[] b =
        {
            1,
            2
        };
    }
}
```

After the code fix, the brace of `a` joins the `=`:

```csharp
class C
{
    void M(int y)
    {
        int[] a = {
                      1,
                      2
                  };
        int[] b =
        {
            1,
            2
        };
    }
}
```

RH5310 does not report `b`. RH5111 reports the value below the `=` in `a` and `b`, as before.

### 4. An initializer the formatter puts on one line

```csharp
class C
{
    void Use(params object[] values)
    {
    }

    void M(int y)
    {
        var a = new[] {|RH5310:{|} (int)
                          y {|RH5310:}|};
        (int, int[]) b = (1, new[] {|RH5310:{|} 1,
                                     2 {|RH5310:}|});
        Use(new[]
            {|RH5310:{|} (int)
              y {|RH5310:}|}, 3);

        for (int[] c = {|RH5310:{|} 1,
                         2 {|RH5310:}|}; c.Length > 0; c = new int[0])
        {
        }
    }
}
```

After the code fix:

```csharp
class C
{
    void Use(params object[] values)
    {
    }

    void M(int y)
    {
        var a = new[] { (int)y };
        (int, int[]) b = (1, new[] { 1, 2 });
        Use(new[] { (int)y }, 3);

        for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
        {
        }
    }
}
```

A line break the formatter does not remove keeps the array on several lines:

```csharp
class C
{
    void M(int y)
    {
        var d = new[] {|RH5310:{|} y +
                        2 {|RH5310:}|};
        (int, string[]) e = (1, new[] {|RH5310:{|} @"a
b" {|RH5310:}|});
    }
}
```

After the code fix:

```csharp
class C
{
    void M(int y)
    {
        var d = new[]
                {
                    y +
                    2
                };
        (int, string[]) e = (1, new[]
                                {
                                    @"a
b"
                                });
    }
}
```

### 5. Comments and directives

```csharp
class C
{
    void M(int y)
    {
        var a = new[] {|RH5310:{|}
            // one
            1
        };
        var b = new[] {|RH5310:{|}
#pragma warning disable CS0618
            1
        };
        var c = new[] {|RH5310:{|} // numbers
            1
        };
        var d = new[] {|RH5310:{|}
            1,
            // two
            2
        };
        var e = new[] {|RH5310:{|}
            1,
            2, // two
        };
        int[] f = { // numbers
                      1 {|RH5310:}|};
    }
}
```

After the code fix, which is offered for `a`, `b`, `d`, and `f` and withheld for `c` and `e`, where the fix would change the line the comment shares with code:

```csharp
class C
{
    void M(int y)
    {
        var a = new[]
                {
                    // one
                    1
                };
        var b = new[]
                {
#pragma warning disable CS0618
                    1
                };
        var c = new[] {|RH5310:{|} // numbers
            1
        };
        var d = new[]
                {
                    1,

                    // two
                    2
                };
        var e = new[] {|RH5310:{|}
            1,
            2, // two
        };
        int[] f = { // numbers
                      1
                  };
    }
}
```

Where the formatter does not support the shape, as for a region inside a member, the brace is reported and no code fix is offered:

```csharp
class C
{
    void M(int y)
    {
        var g = new[] {|RH5310:{|}
            1,
#region Two
            2
#endregion // Two
        };
    }
}
```

### 6. Two closing braces on one line

```csharp
class C
{
    void M(int y)
    {
        int[,] a = {
                       {
                           1, 2
                       } {|RH5310:}|};
        int[,] c = {
                       {
                           1, 2
                       {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
    }
}
```

Only the last brace of `a` is reported. In `c`, the row's brace is reported as well, because the next row starts behind it. After the code fix:

```csharp
class C
{
    void M(int y)
    {
        int[,] a = {
                       {
                           1, 2
                       }
                   };
        int[,] c = {
                       {
                           1, 2
                       },
                       { 3, 4 }
                   };
    }
}
```

### 7. The code inside a row on one line

```csharp
class C
{
    void M(int y)
    {
        int[,] b = {|RH5310:{|} {1,2+3}, {4,5,}, {|RH5310:{|}6,
                                       7+8{|RH5310:}|} {|RH5310:}|};
    }
}
```

After the code fix, the rows on one line keep their spacing and their trailing comma:

```csharp
class C
{
    void M(int y)
    {
        int[,] b = {
                       {1,2+3}, {4,5,},
                       {
                           6,
                           7+8
                       }
                   };
    }
}
```

### 8. An initializer with a missing brace

Unfinished code, which does not compile; `a`, `b`, and the outer initializer of `c` have no closing brace:

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|} 1,
                        2;
        var b = new[] {|RH5310:{|}
            1,
            2;
        int[,] c = {|RH5310:{|} {|RH5310:{|}
            1, 2
        {|RH5310:}|}, { 3, 4 };
    }
}
```

Each written brace is judged as in complete code, and the missing brace is never marked. No code fix is offered, because the formatter leaves a file with a syntax error unchanged.

### 9. The title of the code fix

The editor offers the fix under this title:

```text
Put the braces of the array initializer on their own lines
```

### 10. A missing closing brace behind code on one line

Unfinished code, which does not compile; `a` and `c` have no closing brace:

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|} 1, 2
        var b = 3;
        var c = new[] { 1, 2;
        var d = new[] { 1, 2 };
    }
}
```

The brace of `a` is reported, because the line ends before the array is closed. `c`, whose `;` stands on the same line, and the complete `d` are not reported. The brace is also reported when the line is the last statement of a method, because the compiler then reads the closing brace of the method as the one of the array:

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|} 1, 2
    }
}
```

No code fix is offered in any of these cases, because the formatter leaves a file with a syntax error unchanged.

### 11. A comma without an element in front of it

Code with a stray comma, which does not compile; the closing brace of `d` is missing:

```csharp
class C
{
    void M()
    {
        var a = new[]
                {
                    , 1
                };
        int[] b = {
                      , 1
                  };
        int[,] c = {
                       {
                           1
                       },
                       , { 2 }
                   };
        var d = new[]
                {
                    , 1;
    }
}
```

No brace is reported, because the comma starts its line. When the comma stands on the line of the brace, the brace is reported:

```csharp
class C
{
    void M()
    {
        var a = new[]
                {|RH5310:{|} , 1
                };
        int[,] b = {
                       {
                           1
                       {|RH5310:}|},,
                       { 2 }
                   };
    }
}
```

No code fix is offered in any of these cases, because the formatter leaves a file with a syntax error unchanged.

## Decisions

The maintainer decided the eleven cases of *Visible output changes*; the numbers below are the numbers there.

### 1. The rule, with one diagnostic per brace

RH5310 is a new rule, a warning enabled by default. The diagnostic marks each brace that has to move and not the whole initializer, because an array can be long and most of its lines may be in order.

One application of the fix corrects an array with all its rows: the column of a row depends on the braces around it, so the fix lays out the outermost array initializer with its rows as one piece. An array creation inside an element is a construct of its own. For a declaration, the piece starts at the `=`, because the opening brace belongs on its line.

### 2. An opening brace at the end of the line of `new` or `stackalloc` is reported

The formatter moves this brace, and RH5303 reports the same brace of a collection initializer. A brace behind the `=` of a declaration is in order and not reported. Reporting an opening brace only when it shares its line with an element or another brace was rejected.

### 3. The fix joins a declaration's reported brace to the `=`

When the opening brace stands below the `=` and is reported, the fix moves it behind the `=`, which is the formatter's layout and the one the fix of RH5111 gives. Withholding the fix until the RH5111 fix is applied was rejected.

### 4. An array the formatter puts on one line is reported

Whether an initializer spans several lines is read from the code as written, also where the formatter would remove every line break inside it. The fix then writes the initializer on one line. RH5305 treats a collection expression the same way. Leaving these arrays unreported was rejected.

### 5. A comment or a directive on a line of its own does not withhold the fix

It keeps its place between the same two tokens when the brace next to it moves, and a comment above the first element is common. The fix stays withheld where it would change a line that a comment shares with code, and where the formatter does not support the shape. Withholding it also for a comment or directive directly next to a brace that moves was rejected.

### 6. Of `} }`, only the last brace is reported

When the first brace starts its line, moving the last one corrects the code. Reporting both was rejected.

### 7. The fix leaves the code of a row on one line as written

Nothing is out of place in such a row, and the spacing rules report its spacing. Correcting its spaces and removing its last comma was rejected.

### 8. An initializer with a missing brace is no exception

Each written brace of it and of its rows is judged as in complete code, and the missing brace itself is never marked. RH5303 and RH5305 report unfinished code too, and the rule needs no exception. Reporting neither such an initializer nor its rows was rejected.

### 9. The title of the code fix

The title is `Put the braces of the array initializer on their own lines`.

### 10. An unclosed array whose line ends is reported

When the line of an array ends before its closing brace is written, the written opening brace is reported, whatever stands on the next line. An array without a closing brace is not reported when everything written of it and the next token, such as a `;`, share one line. RH5305 treats an unclosed collection expression the same way. Not reporting the brace, because everything written of the array stands on one line, was rejected.

### 11. A stray comma on a line of its own does not make a brace reported

Where an element is missing in front of a comma, the comma is judged in the element's place. A brace on a line of its own is fine, and moving it could not remove the report. A stray comma on the brace's own line is still reported. Reporting the brace in both cases was rejected.

### A comment in front of the array counts as for a collection expression

The fix is withheld for a comment in front of the array that another rule reports at its place, such as one between `=` and `new[]` (SHARED-FIX-019), as the fix of RH5305 is for a collection expression. This is a rare input class, so it follows from the code-fix policy and not from an answer.

## Alternatives considered

- **Widening RH5303 to array initializers** — rejected: RH5303 puts every element on a line of its own, which the formatter does not do for an array (FMT-BREAK-021), and a rule is not widened to a different construct.
- **Leaving the layout to the formatter alone** — rejected: P11 allows it, but code that only the analyzer checks then keeps the layout the formatter rejects.
- **Reporting columns as well** — rejected: the issue asks for the lines of the braces only; the formatter corrects the columns.
