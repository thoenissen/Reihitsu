# RH5309: an analyzer rule for wrapped `and` and `or` patterns

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | the new spec RH5309; FMT-BREAK-017 (its reason only) |

## What

A new layout rule, RH5309 — Pattern combinators should be formatted correctly, reports an `and` or `or` pattern combinator that

- ends its line,
- starts its line outside its column, which is that of the `is` keyword or, where the pattern does not belong to an `is`, that of the pattern in front of the combinator,
- stands on a line without the pattern behind it, or
- stands in the middle of a line while its chain is wrapped at another combinator.

It is a warning, enabled by default, and applies wherever a pattern stands: behind `is`, in a `case` label, in a switch-expression arm, and inside another pattern. Its code fix supports Fix All and lays out the whole chain as the formatter does. The formatter's output does not change.

## Why

The formatter already starts every line of a wrapped pattern chain with its combinator (FMT-BREAK-017), but no rule reported a chain that departs from that layout, so code that is not run through the formatter could keep it. RH5302 reports the same mistakes for `&&` and `||`; a pattern combinator is a different construct, so it gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, RH5309 does not exist: none of the marked combinators below is reported. Each *after* is the result of one application of the fix per chain.

### RH5309 — a combinator that ends its line

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1 {|RH5309:or|}
            2 {|RH5309:or|}
            3;

        switch (x)
        {
            case > 1 {|RH5309:and|}
                < 5:
                break;
        }

        var b = x switch
                {
                    1 {|RH5309:or|}
                    2 => 3,
                    _ => 0
                };
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
                  or 2
                  or 3;

        switch (x)
        {
            case > 1
                 and < 5:
                break;
        }

        var b = x switch
                {
                    1
                    or 2 => 3,
                    _ => 0
                };
    }
}
```

A chain on one line, such as `x is 1 or 2 or 3`, is not reported.

### RH5309 — a combinator alone on its line

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
                  {|RH5309:or|}
                  2;
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
                  or 2;
    }
}
```

The combinator that the formatter itself leaves alone above the brace or the parenthesis of a pattern that spans several lines is not reported:

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class C
{
    void M(object o, int x)
    {
        var a = o is P
                  and
                  {
                      A: 1,
                      B: 2
                  };
        var b = x is 1
                  or
                  (
                      2
                      or 3
                  );
    }
}
```

In a `case` label and in a tuple, the formatter joins that brace onto the combinator, so there the combinator is reported:

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class C
{
    void M(object o, int x)
    {
        switch (o)
        {
            case P
                 {|RH5309:and|}
                 {
                     A: 1,
                     B: 2
                 }:
                break;
        }
    }
}
```

After the code fix:

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class C
{
    void M(object o, int x)
    {
        switch (o)
        {
            case P
                 and {
                     A: 1,
                     B: 2
                 }:
                break;
        }
    }
}
```

### RH5309 — a combinator that starts its line in another column

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
            {|RH5309:or|} 2
            {|RH5309:or|} 3;
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
                  or 2
                  or 3;
    }
}
```

### RH5309 — a combinator in the middle of a line, in a chain wrapped at another combinator

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1 {|RH5309:or|} 2
                  or 3;
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1
                  or 2
                  or 3;
    }
}
```

### RH5309 — a comment behind the combinator

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is 1 {|RH5309:or|} // one
            2;
    }
}
```

The combinator is reported, and no code fix is offered. The same holds for a directive or disabled text there, and for such a gap behind any other combinator of the chain.

### RH5309 — a chain in a `for` header or a tuple

```csharp
class C
{
    void M(object o, int x)
    {
        for (var i = 0; x is 1 {|RH5309:or|}
                             2; i++)
        {
        }

        var a = (x is 1 {|RH5309:or|}
                     2, 1);
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        for (var i = 0; x is 1 or 2; i++)
        {
        }

        var a = (x is 1 or 2, 1);
    }
}
```

### RH5309 — a chain inside a parenthesized pattern

The fix lays out the chain and leaves the parentheses and the code around them as written:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is not (1 {|RH5309:or|}
            2);
    }
}
```

After the code fix:

```csharp
class C
{
    void M(object o, int x)
    {
        var a = x is not (1
                          or 2);
    }
}
```

### Texts

| Text | Before | After |
|---|---|---|
| Title and message | none | `Pattern combinators should be formatted correctly.` |
| Code-fix title | none | `Fix the alignment of the pattern combinator` |

The rule gets a page and a row in the package's rule table. The page's *Description* and *How to fix it*:

```text
This rule ensures that a chain of patterns that spans multiple lines places every pattern combinator (`and`, `or`) at the beginning of its own line, followed by its pattern and aligned with the `is` keyword or, where there is none, with the first pattern. A chain on a single line is not reported.
```

```text
Start a new line in front of every combinator of the chain, and put the pattern it introduces behind it on that line. The code fix reformats the whole chain automatically.
```

## Decisions

### The rule exists and covers `and` and `or` wherever a pattern stands

The maintainer decided that the rule exists, as a warning that is enabled by default, with a Fix All code fix, for `and` and `or` behind `is`, in a `case` label, in a switch-expression arm, and inside another pattern; the list is complete. A chain on one line is not reported.

### A combinator alone on its line is reported, unless the formatter leaves it there

The maintainer decided that such a combinator is reported and that the fix joins it with its pattern, but not the combinator the formatter itself leaves alone above the brace of a pattern that spans several lines. The parenthesis of a parenthesized pattern that spans several lines follows this answer: the formatter gives it the same line of its own (FMT-BREAK-022), so a report there could never be corrected (SHARED-DIAG-010). Where the formatter joins the brace, in a `case` label, a `for` header, or a tuple, the exception's reason does not hold, and the combinator is reported.

### A combinator in another column is reported

The maintainer decided that a combinator that starts its line in another column than the formatter's is reported, as RH5302 does for `&&` and `||`, although that adds a warning for every chain that is indented by one level only.

### A combinator in the middle of a line is reported in a chain wrapped at another one

The maintainer decided this because a chain wrapped at one combinator is wrapped at all of them (FMT-BREAK-017).

### A comment behind the combinator does not silence the report

The maintainer decided that a combinator that ends its line with a comment behind it is reported and that no code fix is offered. A directive and disabled text follow this answer: the formatter refuses all three there (FMT-UNSUP-017), so the fix is withheld for each (SHARED-FIX-010).

### In a `for` header and in a tuple, the fix writes the chain on one line

The maintainer decided that the wrapped chain is reported there and that the fix writes it on one line, as the formatter does (FMT-BREAK-099, FMT-BREAK-100).

### The fix changes only the chain

A fix formats only the node its diagnostic is about (SHARED-FIX-006). The parentheses around a chain, the tested expression, and the line break behind the `is` therefore stay as written, also where formatting the document would lay out a parenthesized pattern over several lines or join the pattern with its `is`.

## Alternatives considered

- **No rule; only the formatter lays the chain out** — rejected by the maintainer: a combinator at the end of a line is as easy to miss as `&&` there, which RH5302 reports.
- **Extend RH5302 to the pattern combinators** — rejected: they are a non-goal of RH5302 and a construct of their own, with another column and another rule about where a chain is wrapped.
- **Report only a combinator that ends its line** — rejected by the maintainer: the other three layouts hide the combinator or break its column just the same.
