# RH5310: an analyzer rule for the braces of multi-line array initializers

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | the new spec RH5310; FMT-BREAK-046 (its reason names the rule, no change of output) |

## What

A new layout rule, RH5310 — Braces of multi-line array initializers should be on their own lines, reports each brace of an array initializer that spans several lines when

- the opening brace of a `new` or `stackalloc` array creation, or of a row of a multi-dimensional array, does not start its line,
- the first element stands on the line of the opening brace,
- the closing brace does not start its line, or
- the element behind a row that spans several lines does not start its line; the row's closing brace is reported.

It is a warning, enabled by default. Its code fix supports Fix All and lays out the braces of the whole array, its rows included, as the formatter does; the elements and the rows on one line keep their code. The formatter's output does not change.

## Why

The formatter puts the braces of a multi-line array initializer on lines of their own (FMT-BREAK-046), but no rule reported a brace that stands elsewhere, so code that is not run through the formatter could keep it. RH5303 puts every element of a collection initializer on a line of its own, while an array keeps the rows its author arranged; an array initializer is a different construct with a different layout, so it gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, RH5310 does not exist: none of the marked braces below is reported. The message of every diagnostic is `Braces of multi-line array initializers should be on their own lines.`, and the code fix is titled `Put the braces of the array initializer on their own lines`.

### RH5310 — braces that share a line with an element or another brace

```csharp
class C
{
    void M()
    {
        int[,] b = {|RH5310:{|} {|RH5310:{|}
            1, 2
        {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
        var d = new[]
                {
                    1,
                    2 {|RH5310:}|};
    }
}
```

After the code fix, applied once to each array:

```csharp
class C
{
    void M()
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
    }
}
```

An initializer on one line, rows on one line that share a line, and an array creation behind the closing brace of another one are not reported:

```csharp
class C
{
    void M()
    {
        var a = new[] { 1, 2 };
        int[,] b = {
                       { 1, 2 }, { 3, 4 },
                       { 5, 6 }
                   };
        int[][] c = {
                        new[]
                        {
                            1
                        }, new[] { 2 }
                    };
    }
}
```

### RH5310 — an opening brace behind `new` or `stackalloc`

```csharp
class C
{
    void M()
    {
        var e = new[] {|RH5310:{|}
            1, 2
        };
        int[] f = {
                      1, 2
                  };
    }
}
```

After the code fix:

```csharp
class C
{
    void M()
    {
        var e = new[]
                {
                    1, 2
                };
        int[] f = {
                      1, 2
                  };
    }
}
```

The brace behind the `=` of `f` is not reported.

### RH5310 — the opening brace of a declaration below the `=`

```csharp
class C
{
    void M()
    {
        int[] a =
        {|RH5310:{|} 1,
          2
        };
    }
}
```

After the code fix, the brace joins the `=`:

```csharp
class C
{
    void M()
    {
        int[] a = {
                      1,
                      2
                  };
    }
}
```

With the first element on the line below the brace, RH5310 reports nothing; RH5111 reports the brace below the `=`, as before.

### RH5310 — an initializer the formatter puts on one line

```csharp
class C
{
    void M(int y)
    {
        var a = new[] {|RH5310:{|} (int)
                          y {|RH5310:}|};
        (int, int[]) b = (1, new[] {|RH5310:{|} 1,
                                     2 {|RH5310:}|});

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
    void M(int y)
    {
        var a = new[] { (int)y };
        (int, int[]) b = (1, new[] { 1, 2 });

        for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
        {
        }
    }
}
```

### RH5310 — comments and directives next to a brace

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|}
            // one
            1,
            2
        };
        var b = new[] {|RH5310:{|}
#pragma warning disable CS0618
            1,
#pragma warning restore CS0618
            2
        };
        var c = new[] {|RH5310:{|} // numbers
            1
        };
    }
}
```

After the code fix, which is offered for `a` and `b` and withheld for `c`, where the comment shares the line of the brace:

```csharp
class C
{
    void M()
    {
        var a = new[]
                {
                    // one
                    1,
                    2
                };
        var b = new[]
                {
#pragma warning disable CS0618
                    1,
#pragma warning restore CS0618
                    2
                };
        var c = new[] {|RH5310:{|} // numbers
            1
        };
    }
}
```

## Decisions

### One diagnostic per brace

The diagnostic marks the brace that has to move and not the whole initializer, because an array can be long and most of its lines may be in order. One application of the fix corrects every brace of the array and its rows.

### The fix lays out the whole array

The column of a row depends on the braces around it, so the fix lays out the outermost array initializer with its rows as one piece. An array creation inside an element is a construct of its own. For a declaration, the piece starts at the `=`, because the opening brace belongs on its line.

### The lines as written decide

Whether an initializer spans several lines is read from the code as written, as for RH5305, also where the formatter would remove the only line break inside it. The fix then writes the initializer on one line.

## Alternatives considered

- **Widening RH5303 to array initializers** — rejected: RH5303 puts every element on a line of its own, which the formatter does not do for an array (FMT-BREAK-021), and a rule is not widened to a different construct.
- **Leaving the layout to the formatter alone** — rejected: P11 allows it, but code that only the analyzer checks then keeps the layout the formatter rejects.
- **Reporting columns as well** — rejected: the issue asks for the lines of the braces only; the formatter corrects the columns.
