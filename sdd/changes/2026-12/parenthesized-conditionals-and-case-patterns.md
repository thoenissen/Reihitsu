# Parenthesized nested conditionals are spread, and a `case` label keeps the parenthesis of its pattern

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-018, FMT-BREAK-022, FMT-BREAK-017, FMT-BREAK-041, FMT-PIPE-024, FMT-INDENT-020 (clarified), and FMT-INDENT-026 (example only) |

## What

Two line-break decisions of round 9 of thoenissen/Reihitsu#912 (items 17 and 18), filed as thoenissen/Reihitsu#1442:

- **A parenthesized nested conditional is a nested conditional (FMT-BREAK-018).** A branch holds a nested conditional when the branch, once the parenthesized expressions that wrap it are taken away, is itself a conditional expression. `a ? (b ? 1 : 2) : 3` and `a ? 1 : ((b ? 2 : 3))` are now spread like `a ? 1 : b ? 2 : 3`, and a parenthesized nested conditional inside a conditional that already spans several lines gets one branch per line too. A conditional elsewhere inside the conditional is not nested in it: in an operand or an argument of a branch (`a ? (b ? 1 : 2) + 1 : 3`, `a ? N(b ? 1 : 2) : 3`), in the condition (`(a ? b : c) ? 1 : 2`), or in the body of a lambda or an anonymous method in a branch (`a ? () => b ? 1 : 2 : null`). Since such a conditional is laid out over several lines, a collection expression or a pattern that holds one as an element gets one element per line (FMT-BREAK-022).
- **The columns of a conditional in parentheses stay as they are (FMT-INDENT-020, clarified).** A conditional in parentheses is the outermost conditional of a stair of its own: its `?` and `:` stand one level deeper than the first token of its own condition, as the formatter already places them.
- **A `case` label keeps the opening parenthesis of its pattern (FMT-BREAK-022).** The opening parenthesis of a wrapped parenthesized pattern a `case` label introduces — the label's own pattern and every pattern reached from it through `and`, `or`, and `not` — stays on the line it is written on, as the opening brace of a property pattern already does there. Behind a combinator or a `not`, it joins that token's line (FMT-BREAK-017, FMT-BREAK-041). The pattern inside the parentheses keeps the one-element-per-line layout, and its columns are FMT-INDENT-026's, unchanged. A parenthesized pattern the label does not introduce — inside another parenthesized pattern, in a subpattern, or behind the `is` of the label's `when` clause — keeps its opening parenthesis on a line of its own. FMT-PIPE-024 names the parenthesis among the things the case-label pattern fact decides for a node-level root.

Item 15 of the issue, an accessor list that cannot be joined, is not changed here. Its first half, `public⏎int B { get; }`, already gives `public int B { get; }` on `main` (FMT-BREAK-041, FMT-BREAK-024). Its remaining shape — a comment, a directive, or disabled text between the token in front of an accessor list's `{` and the `{` — is to be declared unsupported in a change of its own, as the maintainer decided; until then it keeps today's output.

## Why

`a ? (b ? 1 : 2) : 3` makes the same two decisions as `a ? 1 : b ? 2 : 3`, and the parentheses do not make it easier to parse, yet only the bare form was spread. A conditional in an operand, an argument, the condition, or a lambda body is a value inside a larger expression rather than a further level of the decision, so it stays on its line, as the maintainer decided.

`case⏎(` puts the label's keyword on a line of its own, above the only pattern it holds, where the brace of a property pattern already stays on the label's line for the same reason: the pattern is the label's, and a lone `case` reads like a cut-off line.

## Visible output changes

Every *before* below is the output of `main` (1cab3f5), produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* was produced by the same commands on a local build that carries the change, except the collection expression, whose *after* is `main`'s output for the same expression written with a line break inside its conditional.

### A branch that is a conditional in parentheses

```csharp
// input
using System;

class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b, bool c)
    {
        var x = a ? (b ? 1 : 2) : 3;
        var y = a ? 1 : ((b ? 2 : 3));
        var v = a
            ? (b ? 1 : 2)
            : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        Func<int> f = a ? () => b ? 1 : 2 : null;
    }
}
```

```csharp
// before
        var x = a ? (b ? 1 : 2) : 3;
        var y = a ? 1 : ((b ? 2 : 3));
        var v = a
                    ? (b ? 1 : 2)
                    : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        Func<int> f = a ? () => b ? 1 : 2 : null;
```

```csharp
// after
        var x = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var y = a
                    ? 1
                    : ((b
                            ? 2
                            : 3));
        var v = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var s = a ? (b ? 1 : 2) + 1 : 3;
        var t = a ? N(b ? 1 : 2) : 3;
        var u = (a ? b : c) ? 1 : 2;
        Func<int> f = a ? () => b ? 1 : 2 : null;
```

### A collection expression that holds such a conditional

```csharp
// input
class C
{
    void M(bool a, bool b)
    {
        int[] e = [a ? (b ? 1 : 2) : 3, 4];
    }
}
```

```csharp
// before
        int[] e = [a ? (b ? 1 : 2) : 3, 4];
```

```csharp
// after
        int[] e = [
                      a
                          ? (b
                                 ? 1
                                 : 2)
                          : 3,
                      4
                  ];
```

### RH5308 (conditional expressions should be formatted correctly): the fix result

```csharp
// input
class C
{
    int M(bool a, bool b)
    {
        var q = a ?
                (b ? 1 : 2) :
                3;

        return q;
    }
}
```

```csharp
// before
        var q = a
                    ? (b ? 1 : 2)
                    : 3;
```

```csharp
// after
        var q = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
```

RH5308 still reports what it reports today: neither the *before* nor the *after* is reported, and `var x = a ? (b ? 1 : 2) : 3;` on one line is not reported.

### RH3202 (expression style methods should not be used): the fix result

```csharp
// input
class C
{
    int M(bool a, bool b) => a ? (b ? 1 : 2) : 3;
}
```

```csharp
// before
    int M(bool a, bool b)
    {
        return a ? (b ? 1 : 2) : 3;
    }
```

```csharp
// after
    int M(bool a, bool b)
    {
        return a
                   ? (b
                          ? 1
                          : 2)
                   : 3;
    }
```

Every other code fix that formats a node holding such a conditional changes the same way, as it already spreads `a ? 1 : b ? 2 : 3`.

### A parenthesized pattern a `case` label introduces

```csharp
// input
class C
{
    void M(int i)
    {
        switch (i)
        {
            case (1 or
                  2):
                break;

            case 5 or (6 or
                       7):
                break;

            case not (3 or
                      4):
                break;
        }
    }
}
```

```csharp
// before
            case
                (
                    1
                    or 2
                ):
                break;

            case 5
                 or
                 (
                     6
                     or 7
                 ):
                break;

            case not
                 (
                     3
                     or 4
                 ):
                break;
```

```csharp
// after
            case (
                     1
                     or 2
                 ):
                break;

            case 5
                 or (
                        6
                        or 7
                 ):
                break;

            case not (
                         3
                         or 4
                 ):
                break;
```

Unchanged: a parenthesized pattern written below `case` (`case⏎(8 or⏎9):`) keeps its parenthesis there; the one behind the `is` of a `when` clause and the one in a subpattern (`case P { A: (12 or⏎13) }:`) keep their parenthesis on a line of its own; and no code fix of the repository formats a `case` label, so no fix result changes (RH7501 and RH5014 were checked: both leave the label as written).

## Decisions

### Which conditionals count as nested

The maintainer decided that only a branch that is itself a conditional counts, with or without parentheses around it; a conditional in an operand or an argument of a branch, the condition, and a lambda body do not (thoenissen/Reihitsu#1442, first batch of questions, answer A).

### The columns of a conditional in parentheses

A parenthesized conditional keeps the columns the formatter gives it today, one level deeper than its own condition, which is what the outputs of the maintainer's chosen answer showed. FMT-INDENT-020 now says so, so that its "nested in a branch" is not read as including the parenthesized branches FMT-BREAK-018 now spreads.

### The opening parenthesis behind `case`

Round 9 of thoenissen/Reihitsu#912, item 18 (b), decided that the parenthesis follows the same `case` exception as the brace of a property pattern. FMT-BREAK-022's existing condition for which patterns a `case` label introduces decides it for the parenthesis as for the brace; it is not restated.

### The columns inside a parenthesis behind `case not` or a combinator

FMT-INDENT-026 is unchanged: the pattern inside the parentheses stands four columns right of the opening parenthesis, and the closing parenthesis under the first token of the label's pattern.

### Item 15

The maintainer decided to declare the remaining shape of item 15 unsupported in a change of its own (first batch of questions, answer C), so this change leaves it at today's output.

## Alternatives considered

- **Count every conditional inside a branch as nested, except in a lambda body** — rejected by the maintainer: it would spread `a ? (b ? 1 : 2) + 1 : 3` and `a ? N(b ? 1 : 2) : 3`, where the inner conditional is a value inside an operand or an argument.
- **Indent a parenthesized nested conditional one level deeper than the outer operators** — rejected: its operators would stand one column right of its condition and no longer read as part of the parenthesized expression, and the maintainer's chosen outputs showed today's columns.
- **Keep `case⏎(`** — rejected in round 9 of thoenissen/Reihitsu#912.
- **Lay out a list behind a comment in front of `{` on one line, or leave it as written (item 15)** — rejected by the maintainer in favour of declaring the shape unsupported in a change of its own.
