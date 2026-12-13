# A lambda's attribute-list line break no longer keeps an index list wrapped

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-014, FMT-BREAK-013, FMT-BREAK-062 |

## What

The line-break phase puts a lambda's attribute list without a `param:` or `typevar:` target on its own line (FMT-BREAK-027), so a lambda written as `[A] (int x) => x` becomes `[A]⏎(int x) => x`. Whether that line break makes a list element span several lines now depends on the list kind:

- **A bracketed argument list that holds an index** — of an element access, a conditional element access, or an implicit element access (FMT-BREAK-014). This list does not count the line breaks a lambda's attribute list causes: the element is judged as the phase would leave it if every attribute list of a lambda inside it that is written on the lambda's line stayed on that line. That leaves out the line break the phase writes behind the attribute list, and every line break the phase writes in a construct of the element only because the lambda then spans two lines, at every depth: the line breaks FMT-BREAK-013 writes between the elements of a list FMT-BREAK-012 lays out around the lambda, those of a conditional expression laid out one branch per line (FMT-BREAK-018), the braces of an array initializer on lines of their own (FMT-BREAK-046), and the one element per line of a collection expression (FMT-BREAK-022). So the index list is joined whichever other line break inside the element a join removes (FMT-BREAK-063). Examples: a wrapped call in the lambda's body (`N(⏎x)`), a member access split in front of its `.` (`x⏎.GetHashCode()`), a line break behind a parameter's attribute list (`(int x, [A]⏎int y)`), a call around the lambda whose arguments the phase puts one per line (`N(⏎[A] (int x) => x, 1)`), and a conditional or an array initializer around the lambda (`c ? [A] (int y) => N(⏎y) : null`).
- **An argument list, a parameter list, and an attribute argument list.** These keep counting the line break, unchanged: `P([A] (int x) => x, 1)` becomes `P([A]⏎(int x) => x,⏎1)` (FMT-BREAK-013). No lambda can stand in an angle-bracket list.

Before this change, FMT-BREAK-014 exempted only the one line break behind the lambda's attribute list, and every line break the phase writes inside the element counted. An index list whose element held such a lambda was therefore joined only when no other line break was involved (`m[[A] (int x) => x,⏎1]` was already joined). It stayed wrapped when the element held a line break the phase removes, such as a wrapped call in the lambda's body, or a call that the lambda splits. With such a line break in the lambda's body, it also stayed wrapped when a conditional or an array initializer around the lambda was laid out over several lines because of the lambda. So the index list's layout depended on line breaks that were no longer in the output.

Some line breaks still count, as before:

- **A line break the author wrote and the phase keeps.** This holds behind the lambda's attribute list and between the arguments of a list around the lambda. `m[N([A] (int x) => x,⏎1),⏎2]` keeps the argument list of `N` wrapped as written, and the index list stays wrapped.
- **A line break a construct around the lambda writes whether or not the lambda's attribute list stays on its line.** A conditional expression with a nested conditional in a branch gets one branch per line in any case (FMT-BREAK-018), so `m[c ? d ? [A] (int y) => y : null : null,⏎1]` stays wrapped.

FMT-BREAK-013 and FMT-BREAK-062 only gain a sentence each, pointing at FMT-BREAK-014 for an index list. Their behavior does not change.

The same run makes two other spec edits that are not changes of intended behavior, so this doc does not list them:

- FMT-BREAK-063, which states how a line break a join removes counts. It is a clarification of existing behavior.
- A repair of FMT-BREAK-014 for angle-bracket lists. `class C<[A(int⏎.MaxValue)] T,⏎U>` was joined only on a second pass and is now joined on the first. That is a bug fix against the unchanged FMT-BREAK-014 and FMT-PIPE-004.

## Why

thoenissen/Reihitsu#2149 asks for one judgment of whether a list element spans lines after the line-break phase, the same for every list kind. The only remaining difference between list kinds was this line break behind a lambda's attribute list. It counted in an argument list and was exempt in an index list. The exemption also stopped at the one line break: a line break the phase wrote because of it, between the arguments of a nested call, counted again. The maintainer decided that in an index list the line break and the splits it causes do not count, while an argument list keeps counting it, and then that this covers every line break the lambda's attribute list causes in a construct around the lambda: in an index, the attribute list is judged as if it stayed on the lambda's line. This keeps the layout already decided for such a lambda in each list kind. It also joins an index whichever other line break of the element the phase removes, so no wrapped index depends on a line break that no longer exists.

## Visible output changes

Every *before* below is the output of `main` at 962b685. Every *after* is the output of this run's branch at b2f9952; the source of the formatter is the same at fc92caf, where the section on a conditional or an array initializer was produced. Both were produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Formatting each output a second time leaves it unchanged.

### Formatter — an index list around a lambda with an attribute list is joined

Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i]
    {
        get => i;
        set { }
    }

    int this[int k, int i] => i;

    void M(C m)
    {
        _ = m[[A] (int x) => N(
            x),
            1];
        _ = m[[A] (int x) => x
            .GetHashCode(),
            1];
        _ = m?[[A] (int x) => N(
            x),
            1];
        _ = m[N(
            [A] (int x) => x, 1),
            2];
        _ = new C { [[A] (int x) => N(
            x),
            1] = 2 };
        _ = m[N([A] (int x) => x,
            1),
            2];
        P([A] (int x) => x, 1);
    }

    int N(int x)
    {
        return x;
    }

    int N(Func<int, int> f, int i)
    {
        return i;
    }

    void P(Func<int, int> f, int i)
    {
    }
}
```

Before (only the body of `M` is shown; the rest of the file is the same before and after):

```csharp
    void M(C m)
    {
        _ = m[[A]
              (int x) => N(x),
              1];
        _ = m[[A]
              (int x) => x.GetHashCode(),
              1];
        _ = m?[[A]
               (int x) => N(x),
               1];
        _ = m[N([A]
                (int x) => x,
                1),
              2];
        _ = new C
            {
                [[A]
                 (int x) => N(x),
                    1] = 2
            };
        _ = m[N([A]
                (int x) => x,
                1),
              2];
        P([A]
          (int x) => x,
          1);
    }
```

After:

```csharp
    void M(C m)
    {
        _ = m[[A]
              (int x) => N(x), 1];
        _ = m[[A]
              (int x) => x.GetHashCode(), 1];
        _ = m?[[A]
               (int x) => N(x), 1];
        _ = m[N([A]
                (int x) => x,
                1), 2];
        _ = new C
            {
                [[A]
                 (int x) => N(x), 1] = 2
            };
        _ = m[N([A]
                (int x) => x,
                1),
              2];
        P([A]
          (int x) => x,
          1);
    }
```

The first five index lists change. The sixth, whose nested call the author wrapped, and the argument list of `P` keep their layout.

### Formatter — the same for a line break behind a lambda parameter's attribute list

Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int, int> f, int i] => i;

    void M(C m)
    {
        _ = m[[A] (int x, [A]
            int y) => x,
            1];
    }
}
```

Before:

```csharp
        _ = m[[A]
              (int x, [A] int y) => x,
              1];
```

After:

```csharp
        _ = m[[A]
              (int x, [A] int y) => x, 1];
```

### Formatter — the same for a conditional or an array initializer around the lambda (answer 3A)

Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[object f, int i]
    {
        get => i;
        set { }
    }

    int N(int x)
    {
        return x;
    }

    void M(C m, bool c, bool d)
    {
        _ = m[c ? [A] (int y) => N(
            y) : null,
            1];
        _ = m[new Func<int, int>[] { null, [A] (int y) => N(
            y) },
            1];
        _ = new C { [new Func<int, int>[] { null, [A] (int y) => N(
            y) },
            1] = 2 };
        _ = m[c ? [A]
            (int y) => y : null,
            1];
        _ = m[c ? d ? [A] (int y) => y : null : null,
            1];
    }
}
```

Before (only the body of `M` is shown; the rest of the file is the same before and after):

```csharp
    void M(C m, bool c, bool d)
    {
        _ = m[c
                  ? [A]
              (int y) => N(y)
                  : null,
              1];
        _ = m[new Func<int, int>[]
              {
                  null, [A]
                      (int y) => N(y)
              },
              1];
        _ = new C
            {
                [new Func<int, int>[]
                 {
                     null, [A]
                         (int y) => N(y)
                 },
                    1] = 2
            };
        _ = m[c
                  ? [A]
              (int y) => y
                  : null,
              1];
        _ = m[c
                  ? d
                      ? [A]
              (int y) => y
                      : null
                  : null,
              1];
    }
```

After:

```csharp
    void M(C m, bool c, bool d)
    {
        _ = m[c
                  ? [A]
              (int y) => N(y)
                  : null, 1];
        _ = m[new Func<int, int>[]
              {
                  null, [A]
                      (int y) => N(y)
              }, 1];
        _ = new C
            {
                [new Func<int, int>[]
                 {
                     null, [A]
                         (int y) => N(y)
                 }, 1] = 2
            };
        _ = m[c
                  ? [A]
              (int y) => y
                  : null,
              1];
        _ = m[c
                  ? d
                      ? [A]
              (int y) => y
                      : null
                  : null,
              1];
    }
```

The first three index lists change: the conditional and the array initializers span several lines only because the lambda's attribute list is on its own line. The fourth, whose line break behind `[A]` the author wrote, and the fifth, whose nested conditional gets one branch per line in any case, stay wrapped. An element written on one line, such as `m[c ? [A] (int y) => y : null,⏎1]` or `m[new Func<int, int>[] { null, [A] (int y) => y },⏎1]`, was already joined before and stays joined.

### Code fixes that format such an index list

A code fix that formats a node through the formatter gives the formatter's new layout. Two such fixes were run on an index list of this kind.

RH3202 (an expression-bodied method becomes a block body). Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i] => i;

    int this[int k, int i] => i;

    int M(C m) => m[[A] (int x) => N(
        x),
        1];

    int K(C m) => m[N(
        [A] (int x) => x, 1),
        2];

    int N(int x)
    {
        return x;
    }

    int N(Func<int, int> f, int i)
    {
        return i;
    }
}
```

Before:

```csharp
    int M(C m)
    {
        return m[[A]
                 (int x) => N(x),
                 1];
    }

    int K(C m)
    {
        return m[N([A]
                   (int x) => x,
                   1),
                 2];
    }
```

After:

```csharp
    int M(C m)
    {
        return m[[A]
                 (int x) => N(x), 1];
    }

    int K(C m)
    {
        return m[N([A]
                   (int x) => x,
                   1), 2];
    }
```

RH5111 (an assignment's line breaks). Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[Func<int, int> f, int i] => i;

    void M(C m)
    {
        int y;
        y
            = m[[A] (int x) => N(
            x),
            1];
    }

    int N(int x)
    {
        return x;
    }
}
```

Before:

```csharp
        int y;
        y = m[[A]
              (int x) => N(x),
              1];
```

After:

```csharp
        int y;
        y = m[[A]
              (int x) => N(x), 1];
```

RH3202 on a conditional around the lambda (answer 3A). Input:

```csharp
using System;

class A : Attribute;

class C
{
    int this[object f, int i] => i;

    int M(C m, bool c) => m[c ? [A] (int y) => N(
        y) : null,
        1];

    int N(int x)
    {
        return x;
    }
}
```

Before:

```csharp
    int M(C m, bool c)
    {
        return m[c
                     ? [A]
                 (int y) => N(y)
                     : null,
                 1];
    }
```

After:

```csharp
    int M(C m, bool c)
    {
        return m[c
                     ? [A]
                 (int y) => N(y)
                     : null, 1];
    }
```

RH5307 does not report these lists: an argument spans several lines in the input. RH5513's fix puts the lambda's attribute list on its own line and gives the same result before and after.

No diagnostic, rule page, or CLI behavior changes.

## Decisions

### An index list does not count a lambda's attribute-list line break or the splits it causes (answer 1A)

The maintainer chose option A of the run's first batch of output questions. In an index list (element access, conditional element access, implicit element access), two kinds of line break never count:

- the line break the phase writes behind a lambda's attribute list;
- the splits that line break causes in a nested call.

So the index is joined. Argument lists keep counting the line break, unchanged. The outputs above are the outputs of option A.

### Line breaks a lambda's attribute list causes in other constructs do not count either (answer 3A)

Answer 1A named the line break behind the attribute list and the splits it causes in a nested call. The audit found that a conditional expression or an array initializer around the lambda also spans several lines only because of that line break, and that the spec stated the rule twice — as those two kinds of line break, and as "the element is judged as it would be with the lambda on one line" — with different outputs for such an element. The maintainer chose option A of the run's second batch: the line breaks other constructs write because the lambda's attribute list moved to its own line do not count, and the index is joined (`: null, 1]`, `}, 1]`). The reason is that in an index a lambda's attribute list is judged as if it stayed on the lambda's line. FMT-BREAK-014 now states the rule once, by that cause, and the line breaks it leaves out are named only as explanation. The outputs of the section on a conditional or an array initializer above are the outputs of this answer.

### A lambda's attribute list on the lambda's line is a separate change (answer "D later")

The maintainer also wondered whether a lambda with an expression body should keep its attribute list on its own line at all. That was option D: `Func<int, int> f = [A] (int x) => x;` and `P([A] (int x) => x, 1);` would stay on one line. The maintainer deferred it to its own follow-up issue. It changes FMT-BREAK-027 and the analyzers and code fixes of RH5513, RH5527, and RH5528 together, and their rule pages. If it is accepted, it removes the exception this change adds to FMT-BREAK-014. This change keeps FMT-BREAK-027 as it is.

### A lambda attribute list inside an index is not declared unsupported (answer 2A)

The maintainer declined to declare the shape unsupported. The formatter keeps formatting an index that holds a lambda with an attribute list.

### A collection expression around the lambda is judged by the same cause

An index can hold a collection expression whose element is a lambda with an attribute list, such as `m[(Func<int, int>[])[null, [A] (int x) => x],⏎1]`. The run first decided that the line breaks FMT-BREAK-022 writes for that collection expression count, so that the index list stays wrapped. Answer 3A states the cause those line breaks share with a conditional's and an array initializer's: the collection expression spans several lines only because the lambda's attribute list is on its own line. So FMT-BREAK-014 does not count them, and the index list is joined behind the collection expression's `]`, which is also what `main` and this branch give (`], 1]`). The collection expression itself still needs a second pass to get one element per line, on `main` as on this branch; that is a separate defect of FMT-BREAK-022 and FMT-PIPE-004, left to its own issue.

## Alternatives considered

- **B — the index list counts every line break the phase writes behind a lambda's attribute list** — rejected by the maintainer. The index lists above would stay wrapped, including `m[[A] (int x) => x,⏎1]`, which `main` already joins. A list wrapped only before its `]` would also keep the `]` on its own line.
- **C — every list kind leaves the line break uncounted** — rejected by the maintainer. `P([A] (int x) => x, 1)` would give `P([A]⏎(int x) => x, 1)`. That changes the layout already decided for an argument list, where a multi-line element puts every argument on its own line (FMT-BREAK-013).
- **The second batch's other option — the line breaks of a conditional or an array initializer around the lambda count** — rejected by the maintainer. The first three index lists of the section on a conditional or an array initializer would stay wrapped, as `main` keeps them, and FMT-BREAK-014 would have to name the constructs whose line breaks the lambda causes instead of the cause, so every construct it did not name would be decided differently.
- **Keep exempting only the one line break** (`main`'s rule) — rejected. An index list's layout would still depend on line breaks the phase removes: the first five index lists of the example above would stay wrapped although no line break the author wrote is left between their elements.
