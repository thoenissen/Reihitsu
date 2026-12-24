# RH5308 checks and lays out a nested conditional in parentheses with the conditional around it

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5308-001, RH5308-002, RH5308-003, RH5308-004, RH5308-005, RH5308-008, and RH5308-007 (retired) |
| Depends on | [Parenthesized nested conditionals are spread, and a `case` label keeps the parenthesis of its pattern](parenthesized-conditionals-and-case-patterns.md), [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

RH5308 (conditional expressions should be formatted correctly) takes over the nested conditional of FMT-BREAK-018: a branch that is itself a conditional once the parenthesized expressions that wrap it are taken away.

- **It is checked with the conditional around it (RH5308-001, RH5308-002, RH5308-008).** Inside a conditional that spans several lines, a nested conditional in parentheses is checked at any depth, also when it stands on one line. Its operators are judged in the columns the formatter gives them, one level deeper than its own condition (FMT-INDENT-020). A conditional that is only a piece of a branch, or that lies in the condition, stays a conditional of its own, and an outermost conditional on one line stays unreported.
- **It shares the diagnostic of the conditional around it (RH5308-003).** One diagnostic stands on the first misplaced operator of the whole conditional.
- **It is laid out by the same fix (RH5308-004).** The construct the fix lays out includes the nested conditional and the parentheses around it; its condition and its branches are parts that keep their code. The fix is offered in a `for` header and in a tuple as well, so RH5308-007, which withheld the fix that formatted the conditional in parentheses alone, is retired.
- **A comment behind an operator withholds the one fix (RH5308-005).** This rule is unchanged, but the fix now always formats the outermost conditional, so such a comment there also withholds the fix of a diagnostic on an operator inside the parentheses.

## Why

`a ? (b ? 1 : 2) : 3` makes the same two decisions as `a ? b ? 1 : 2 : 3`, and the formatter spreads both. The rule reported only the form without parentheses, so it skipped a form of the construct it names ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11), *The rule's own gap*). With one diagnostic and one fix for the whole conditional, the form with parentheses behaves like the one without, and one fix finishes it.

## Visible output changes

Every *before* is the output of `main` (9d4b0ff), and every *after* that of a local build that carries the change, both from `scripts/apply-fix.sh RH5308` with and without `--diagnostics-only`. The formatter's output does not change, and neither does the result of any other rule's code fix.

### 1. A branch that is a one-line conditional in parentheses is reported

```csharp
// input
class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b)
    {
        var v = a
                    ? (b ? 1 : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b ? 2 : 3);
        var d = a
                    ? ((b ? 1 : 2))
                    : 3;
        var s = a
                    ? (b ? 1 : 2) + 1
                    : 3;
        var n = a
                    ? N(b ? 1 : 2)
                    : 3;
        var o = a ? (b ? 1 : 2) : 3;
    }
}
```

Before: nothing is reported.

After: `v`, `t`, and `d` are reported at the inner `?`; `s`, `n`, and `o` are not.

```csharp
// after, the diagnostics
        var v = a
                    ? (b {|RH5308:?|} 1 : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b {|RH5308:?|} 2 : 3);
        var d = a
                    ? ((b {|RH5308:?|} 1 : 2))
                    : 3;
```

```csharp
// after, the fix result
        var v = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        var d = a
                    ? ((b
                            ? 1
                            : 2))
                    : 3;
```

The same holds for a conditional nested deeper: in

```csharp
        var w = a
                    ? (b
                           ? (c ? 1 : 2)
                           : 3)
                    : 4;
```

nothing is reported before, and the `?` behind `c` after.

### 2. One diagnostic and one fix for the whole conditional

```csharp
// input
        var x = a ?
                1 :
                (b ? 2 : 3);
        var y = a ?
                1 :
                (b ?
                 2 :
                 3);
```

```csharp
// before, the diagnostics
        var x = a {|RH5308:?|}
                1 :
                (b ? 2 : 3);
        var y = a {|RH5308:?|}
                1 :
                (b {|RH5308:?|}
                 2 :
                 3);
```

```csharp
// before, the fix result
        var x = a
                    ? 1
                    : (b ? 2 : 3);
        var y = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
```

```csharp
// after, the diagnostics
        var x = a {|RH5308:?|}
                1 :
                (b ? 2 : 3);
        var y = a {|RH5308:?|}
                1 :
                (b ?
                 2 :
                 3);
```

```csharp
// after, the fix result
        var x = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        var y = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
```

`y` needed two fixes before and needs one after.

### 3. In a tuple and in a `for` header

```csharp
// input
        var p = (a
                     ? (b ? 1 : 2)
                     : 3, 1);

        for (var i = a ? c : (b
                                  ? 1 : 2); i < c; i++)
        {
        }
```

Before: `p` is not reported. The conditional in the `for` header has two diagnostics, on the outer `?` and on the inner `:`, and no fix is offered for the inner one; the outer fix leaves it reported:

```csharp
// before, the fix result
        for (var i = a
                         ? c
                         : (b
                                ? 1 : 2); i < c; i++)
        {
        }
```

After: `p` is reported at the inner `?`, the conditional in the `for` header once, on the outer `?`, and the fix is offered for both:

```csharp
// after, the fix result
        var p = (a
                     ? (b
                            ? 1
                            : 2)
                     : 3, 1);

        for (var i = a
                         ? c
                         : (b
                                ? 1
                                : 2); i < c; i++)
        {
        }
```

### 4. The code inside the parentheses

The condition and the branches of the nested conditional keep their code, as they do without parentheses; the gaps between them and the parentheses are laid out.

```csharp
// input
        var x = a ?
                c+1 :
                ( b==a ? c+2 : 3 );
```

```csharp
// before
        var x = a
                    ? c+1
                    : ( b==a ? c+2 : 3 );
```

```csharp
// after
        var x = a
                    ? c+1
                    : (b==a
                           ? c+2
                           : 3);
```

### 5. A line break the fix joins inside another branch

```csharp
// input
        var r = a ? s
            .Length : (b ? 1 : 2);
```

```csharp
// before
        var r = a
                    ? s.Length
                    : (b ? 1 : 2);
```

```csharp
// after
        var r = a
                    ? s.Length
                    : (b
                           ? 1
                           : 2);
```

### 6. A comment behind an operator of the conditional around it withholds the fix

```csharp
// input
        var k = a
                    ? /* note */ 1
                    : (b ? 2
                         : 3);
```

Before: reported at the inner `?`, and the fix gives:

```csharp
// before
        var k = a
                    ? /* note */ 1
                    : (b
                           ? 2
                           : 3);
```

After: reported at the inner `?`, and no fix is offered, as today without the parentheses. The same holds when the conditional in parentheses stands on one line, which was not reported before. The formatter already refuses this input (FMT-UNSUP-008).

### 7. The rule page of RH5308

The last sentence of *Description* changes.

Before:

```text
A conditional that fits on a single line is never reported.
```

After:

```text
A conditional that is itself a branch, with or without parentheses around it, is checked in the same way, even when it fits on a single line. A conditional that fits on a single line as a whole is never reported.
```

## Decisions

### Which conditionals in parentheses are reported

The maintainer decided that a branch that is a one-line conditional in parentheses, one pair or several, at any depth of nesting, is reported inside a conditional that spans several lines, and that the fix spreads it. A conditional that is only a piece of the branch, and a conditional written on one line as a whole, stay unreported (thoenissen/Reihitsu#2135, question 1, answer A). Changes 1 and 5 follow from it.

### One diagnostic and one fix

The maintainer decided that the whole conditional has one diagnostic, on the first misplaced operator, and one fix that lays out all of it, the parts in parentheses included, also in a tuple and in a `for` header (question 2, answer A). This replaces the outcome of [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md), change 7, for the conditional in parentheses, which the fix kept on one line there. Changes 2, 3, and 4 follow from it.

Change 6 follows from the same answer: its reason is that the form with parentheses behaves exactly like the one without, and without parentheses the fix is withheld for this input today. The input is rare, and the fix cannot lay out the whole conditional without moving the comment.

### Nested means the same for the rule and for the formatter

RH5308-001 refers to FMT-BREAK-018 for what a nested conditional is, instead of keeping a narrower term of its own. The columns still differ by the parentheses, as FMT-INDENT-020 states.

## Alternatives considered

- **Leave the conditional in parentheses unreported** — rejected by the maintainer: the rule would keep skipping a form of its own construct.
- **A diagnostic and a fix of its own for the part in parentheses** — rejected by the maintainer: one conditional would need several fixes, and none could be offered for the part in a tuple or a `for` header.
- **Fall back to a fix of the part in parentheses alone when a comment withholds the fix of the whole conditional** — rejected: the form with parentheses would behave differently from the one without, and the fix would need a second construct for a rare input.
