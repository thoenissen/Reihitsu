# RH5309: an analyzer rule for wrapped `and` and `or` patterns

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | the new spec RH5309; FMT-BREAK-017 (its wording and its reason, no change of output) |

## What

A new layout rule, RH5309 — Pattern combinators should be formatted correctly, reports an `and` or `or` pattern combinator that

- ends its line,
- starts its line outside its column, which is that of the `is` keyword or, where the pattern does not belong to an `is`, that of the pattern in front of the combinator,
- stands on a line without the pattern behind it, unless that pattern spans several lines and the formatter starts its brace or parenthesis on a line of its own, or
- stands in the middle of a line while its chain is wrapped at another combinator or, outside a `for` header and a tuple, next to a pattern that spans several lines.

It is a warning, enabled by default, and applies wherever a pattern stands: behind `is`, in a `case` label, in a switch-expression arm, and inside another pattern. Its code fix supports Fix All and lays out the whole chain, with the code inside its patterns, as the formatter does. The formatter's output does not change.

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

The combinator alone above the brace or the parenthesis of a pattern that spans several lines, as the formatter writes it, is not reported, in a `for` header and in a tuple either:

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
        var c = (o is P
                   and
                   {
                       A: 1,
                       B: 2
                   }, 1);
    }
}
```

Above a pattern on one line the combinator is reported everywhere, and in a `case` label, where the formatter joins the brace onto the combinator, also above one that spans several lines:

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
        var a = (o is P
                   {|RH5309:and|}
                   { A: 1 }, 1);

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
        var a = (o is P and { A: 1 }, 1);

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

### RH5309 — a combinator in the middle of a line, next to a pattern that spans several lines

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
                  {
                      A: 1,
                      B: 2
                  } {|RH5309:or|} null;

        switch (o)
        {
            case P {|RH5309:and|} {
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
        var a = o is P
                  {
                      A: 1,
                      B: 2
                  }
                  or null;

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

Every combinator in the middle of a line of such a chain is reported, also one that does not stand next to the pattern:

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class Q
{
}

class C
{
    void M(object o)
    {
        var a = o is P
                  {
                      A: 1,
                      B: 2
                  } {|RH5309:or|} null {|RH5309:or|} Q;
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

class Q
{
}

class C
{
    void M(object o)
    {
        var a = o is P
                  {
                      A: 1,
                      B: 2
                  }
                  or null
                  or Q;
    }
}
```

The patterns that count are a property, list, positional, or parenthesized pattern that spans several lines, also behind one `not`; the list is complete. Such a pattern on one line is no reason for a report, and neither is one that spans several lines in a tuple or a `for` header. Without a line break next to a combinator, neither chain is reported:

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
        var a = o is P { A: 1, B: 2 } or null;
        var b = (o is P and {
                                A: 1,
                                B: 2
                            }, 1);
    }
}
```

### RH5309 — the code inside the patterns

The fix formats the patterns of the chain as well:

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
        var a = x is >  1 {|RH5309:or|}
            2;
        var b = o is P {|RH5309:and|} { A: 1,
                             B: 2 };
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
        var a = x is > 1
                  or 2;
        var b = o is P
                  and
                  {
                      A: 1,
                      B: 2
                  };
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

When the comment spans several lines and the pattern stands behind its end, the pattern is on the combinator's line, so that place alone is no reason for a report. The combinator is still reported when it starts its line outside its column, or when it stands in the middle of a line and its chain is wrapped elsewhere. When the pattern stands on a line of its own below the comment, the combinator ends its line and is reported:

```csharp
class C
{
    void M(int x, int y)
    {
        var a = x is 1 or /* one
                             two */ 2;
        var b = x is 1
                  or /* one
                        two */ 2;
        var c = x is 1 {|RH5309:or|} /* one
                             two */
                  2;
        var d = x is 1 {|RH5309:or|} /* one
                             two */ 2
                  or 3;
        var e = x is 1
                    {|RH5309:or|} /* one
                          two */ 2;
    }
}
```

`a` and `b` are not reported. `c`, `d`, and `e` are reported, and no code fix is offered for any of them.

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

A combinator that starts its line in the right column, followed by its pattern, is not reported there:

```csharp
class C
{
    void M(object o, int x)
    {
        for (var i = 0; x is 1
                          or 2; i++)
        {
        }

        var a = (x is 1
                   or 2, 1);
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

### RH5309 — a first pattern that opens its brace or parenthesis on the line of the `is`

The opening delimiter stays on its line, and the lines behind it are laid out:

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class C
{
    void M(P p, int x)
    {
        var a = p is {
            A: 1,
            B: 2
        } {|RH5309:or|} null;
        var b = x is (1
                      or 2) {|RH5309:or|}
            4;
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
    void M(P p, int x)
    {
        var a = p is {
                      A: 1,
                      B: 2
                  }
                  or null;
        var b = x is (
                         1
                         or 2
                  )
                  or 4;
    }
}
```

### RH5309 — a tested expression in which the formatter moves the `is`

```csharp
using System.Linq;

class C
{
    void M(int x)
    {
        var a = System.Math
                      .Max(1, x) is 1 {|RH5309:or|}
            2;
        var b = x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}
            2;
        var c = $"{(from v in new[] { 1, 2 } select v).Count() is 1 {|RH5309:or|}
            2}";
    }
}
```

All three combinators are reported, and no code fix is offered for any of them: in `a` the `is` stands on a later line than the start of the tested expression, in `b` the formatter would write the `switch` expression on several lines and move the `is` with it, and in `c` it would do so with the query when it lays out the `is` expression by itself, although it leaves the query on its line inside an interpolated string. Behind a tested expression that stays on one line, such as `System.Math.Max(1, x)`, the fix is offered.

### Texts

| Text | Before | After |
|---|---|---|
| Title and message | none | `Pattern combinators should be formatted correctly.` |
| Code-fix title | none | `Fix the alignment of the pattern combinator` |

The rule gets a page and a row in the package's rule table. The page's *Description* and *How to fix it*:

```text
This rule ensures that a chain of patterns that spans multiple lines places every pattern combinator (`and`, `or`) at the beginning of its own line, followed by its pattern and aligned with the `is` keyword or, where there is none, with the pattern in front of it. A chain on a single line is not reported.
```

```text
Start a new line in front of every combinator of the chain, and put the pattern it introduces behind it on that line. The code fix reformats the whole chain automatically.
```

## Decisions

### The rule exists and covers `and` and `or` wherever a pattern stands

The maintainer decided that the rule exists, as a warning that is enabled by default, with a Fix All code fix, for `and` and `or` behind `is`, in a `case` label, in a switch-expression arm, and inside another pattern; the list is complete. A chain on one line is not reported.

### A combinator alone on its line is reported, unless the formatter leaves it there

The maintainer decided that such a combinator is reported and that the fix joins it with its pattern, but not the combinator the formatter itself leaves alone above the brace of a pattern that spans several lines. The parenthesis of a parenthesized pattern that spans several lines follows this answer: the formatter gives it the same line of its own (FMT-BREAK-022), so a report there could never be corrected (SHARED-DIAG-010). In a `case` label, the formatter joins the brace, so the combinator is reported.

The maintainer decided that a combinator above the brace of a pattern that spans several lines is not reported in a tuple or a `for` header either: the formatter itself writes this shape in a header that is too long for one line and in a tuple whose pattern holds a comment. Above a pattern on one line, the combinator is reported there.

### A combinator in another column is reported

The maintainer decided that a combinator that starts its line in another column than the formatter's is reported, as RH5302 does for `&&` and `||`, although that adds a warning for every chain that is indented by one level only.

### A combinator in the middle of a line is reported in a wrapped chain

The maintainer decided this for a chain that is wrapped at another combinator, because a chain wrapped at one combinator is wrapped at all of them (FMT-BREAK-017), and for a combinator next to a property, list, positional, or parenthesized pattern that spans several lines, also behind one `not`, because the formatter gives that combinator a line of its own as well. The list of patterns is complete. A second combinator further along such a chain, as in `… } or null or Q`, follows this answer: a wrapped chain is wrapped at all of its combinators, so the formatter gives that one a line of its own too, and both are reported. Such a pattern alone is no reason for a report in a tuple or a `for` header, where the formatter writes the chain on one line.

### A comment behind the combinator does not silence the report

The maintainer decided that a combinator that ends its line with a comment behind it is reported and that no code fix is offered. A directive and disabled text follow this answer: the formatter refuses all three there (FMT-UNSUP-017), so the fix is withheld for each (SHARED-FIX-010).

The maintainer decided that a comment that spans several lines behind a combinator is no reason to report it when its pattern stands behind the end of that comment, whether the combinator starts its line or stands behind code. Such a comment belongs to the line it starts on (SHARED-COMMENT-012), so the pattern is on the combinator's line, and the chain is not wrapped there. The combinator is judged like any other whose pattern follows on its line: it is reported when it starts its line outside its column, and when it stands in the middle of a line in a chain that is wrapped elsewhere. A pattern on a line of its own below the comment is not on the combinator's line, so the combinator is reported.

### In a `for` header and in a tuple, a misplaced combinator is reported, and the fix writes the chain on one line

The maintainer decided that a chain with a misplaced combinator is reported there and that the fix writes it on one line, as the formatter does (FMT-BREAK-099, FMT-BREAK-100). A combinator that starts its line in the right column, followed by its pattern, is not reported there: it stands where the rule asks for it, and RH5302 is silent on an operator there too.

### The fix formats the patterns of the chain

The maintainer decided that the fix formats the code inside the patterns of the chain as well. A brace that moves with its combinator would otherwise leave its content out of line, and no rule reports the result.

### The fix changes only the chain

A fix formats only the node its diagnostic is about (SHARED-FIX-006). The parentheses around a chain, the tested expression, and the line break behind the `is` therefore stay as written, also where formatting the document would lay out a parenthesized pattern over several lines or join the pattern with its `is`.

The first token of the chain stays where it is written for the same reason. An opening delimiter on the line of the `is` therefore stays there, also where formatting the document would give it a line of its own, and every other line of the chain gets the column the formatter gives it from there (FMT-PIPE-017).

### The fix is withheld when the `is` would not keep its column

The combinators stand under the `is`. When the tested expression spans several lines, or the formatter would write it on several lines, the formatter can move the `is`, while the fix keeps the tested expression as written, so the combinators of a chain that stays wrapped could still be reported. The layout that decides is that of the `is` expression by itself, without the code around it. The fix is therefore also withheld for a chain that stands behind such a tested expression in a `for` header or a tuple, where the fix would write it on one line, and behind a query in an interpolated string, which the formatter leaves on its line there (FMT-BREAK-106), so that one condition decides without an exception. The class is rare, so the fix is withheld for it as a whole, without a new fact in the formatter ([Code-fix coverage](../../policy.md#code-fix-coverage)); the diagnostic stays.

### The texts

The maintainer accepted the title, the message, the code-fix title, and the rule page's texts as listed above.

## Alternatives considered

- **Report a combinator as one that ends its line also when its pattern stands behind the end of a comment that spans several lines** — rejected by the maintainer: RH5309 would need an exception to SHARED-COMMENT-012, which RH5305 and RH5306 follow for a comma behind such a comment.
- **No rule; only the formatter lays the chain out** — rejected by the maintainer: a combinator at the end of a line is as easy to miss as `&&` there, which RH5302 reports.
- **Extend RH5302 to the pattern combinators** — rejected: they are a non-goal of RH5302 and a construct of their own, with another column and another rule about where a chain is wrapped.
- **Report only a combinator that ends its line** — rejected by the maintainer: the other three layouts hide the combinator or break its column just the same.
- **The fix keeps the code inside each pattern and moves the pattern as one piece** — rejected by the maintainer: the lines behind a moved brace would stand out of line, and nothing would report them.
- **Report every wrapped chain in a `for` header or a tuple** — rejected by the maintainer: the combinators in the right column stand where the rule asks for them, and the formatter itself breaks a header that is too long, so the rule and the formatter would undo each other.
- **Give the formatter the column of the `is` as a fact of its own, so that the fix covers a tested expression that spans several lines or that the formatter writes on several lines** — rejected: a special case in the formatter for a shape people seldom write.
