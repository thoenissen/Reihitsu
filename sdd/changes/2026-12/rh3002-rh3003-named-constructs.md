# RH3002 and RH3003 report the constructs they name

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH3002-001, RH3002-002, RH3002-006, RH3003-001, RH3003-002 |

## What

RH3002 reports unnecessary parentheses in more positions, and RH3003 reports `""` in the `when` clause of a `case` label.

- **RH3002-001** — a pair around a whole expression is reported also in these positions: an attribute argument; the condition of an `if`, `while`, `do`, or `for` statement; the expression of a `switch`, `lock`, or `yield return` statement; the collection after `in` of a `foreach` statement; the expression body of a lambda; the expression of a switch-expression arm; and the condition of the `when` clause of a switch-expression arm, a `case` label, or a `catch` clause. The expression of an interpolation, a branch of a conditional expression, and an initializer element stay unreported, now stated.
- **RH3002-002** — the content check that today decides a pair in front of `.`, `(`, `[`, and after `await` now also decides a pair that is the receiver of a conditional access (`?.`, `?[]`), either operand of a binary operator, the left operand of `is` or `as`, or the operand of a prefix `!`, `-`, `+`, `~`, `++`, or `--`. The contents it accepts gain `typeof(…)`, `default(…)`, `sizeof(…)`, `checked(…)`, `unchecked(…)`, an interpolated string, and an anonymous object creation, in every one of these positions. A pair around any other content still stays, and the operand of a cast is none of these positions.
- **RH3002-006** — the rule of nested pairs applies to the new operand positions as it applies to receivers: around a cast, the innermost pair stays; around content that needs a pair, the outermost stays.
- **RH3003-001, RH3003-002** — a literal in the `when` clause of a `case` label is reported, as in the `when` clause of a switch-expression arm or a `catch` clause. Only the label's value or pattern stays exempt, and a constant pattern inside the `when` clause stays exempt as every constant pattern does.

The code fixes do not change: RH3002's fix removes every newly reported pair as it removes the others (RH3002-008, RH3002-009), and RH3003's fix writes `string.Empty` (RH3003-004). The rule pages do not change; see *Decisions*.

## Why

Issue thoenissen/Reihitsu#1278 found both rules silent on forms of the very construct they name, a gap of the rule's own under P11 (`sdd/README.md`). RH3002 names parentheses that change neither meaning nor parsing, and `if ((c))`, `x => (x)`, `a + (a)`, and `(typeof(int)).Name` are such parentheses. RH3003 exempts `""` only where a constant is required, and the `when` clause of a `case` label requires none, while the same `""` in a switch-arm `when` is reported today.

The new whole-expression positions are those where the surrounding syntax delimits the expression on both sides, as it does in the positions already reported; reporting `while ((c))` but not `do … while ((c))` would read as a gap. The three positions left out need a look at the content to tell whether the pair is needed — a `:` in an interpolation, for example — so they are not the same case. In the operand and receiver positions, a primary expression is closed by its own name, keyword, parentheses, brackets, braces, or quotes, so it binds as tightly as any operator or access next to it.

## Visible output changes

"Before" is today's output on `main` (`scripts/apply-fix.sh`). Every reported pair gets the code fix, which removes the pair.

### RH3002 — a whole expression in a statement, a clause, a lambda, a switch-expression arm, or an attribute

Input:

```csharp
using System;
using System.Collections.Generic;

class C
{
    [Obsolete(("x"))]
    void A()
    {
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs)
    {
        if ((c))
        {
        }

        while ((c))
        {
        }

        do
        {
        }
        while ((c));

        for (; (c);)
        {
        }

        switch ((a))
        {
            case 1 when (c):
                break;
        }

        lock ((o))
        {
        }

        foreach (var x in (xs))
        {
        }

        try
        {
        }
        catch (Exception) when ((c))
        {
        }

        Func<int, int> f = x => (x);
        var s = a switch { 1 when (c) => 1, _ => (a) };

        yield return (a);

        var i = $"{(a)}";
        var k = c ? (a) : (a);
        int[] e = { (a) };
    }
}
```

Before: not reported.

After:

```csharp
using System;
using System.Collections.Generic;

class C
{
    [Obsolete({|RH3002:("x")|})]
    void A()
    {
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs)
    {
        if ({|RH3002:(c)|})
        {
        }

        while ({|RH3002:(c)|})
        {
        }

        do
        {
        }
        while ({|RH3002:(c)|});

        for (; {|RH3002:(c)|};)
        {
        }

        switch ({|RH3002:(a)|})
        {
            case 1 when {|RH3002:(c)|}:
                break;
        }

        lock ({|RH3002:(o)|})
        {
        }

        foreach (var x in {|RH3002:(xs)|})
        {
        }

        try
        {
        }
        catch (Exception) when ({|RH3002:(c)|})
        {
        }

        Func<int, int> f = x => {|RH3002:(x)|};
        var s = a switch { 1 when {|RH3002:(c)|} => 1, _ => {|RH3002:(a)|} };

        yield return {|RH3002:(a)|};

        var i = $"{(a)}";
        var k = c ? (a) : (a);
        int[] e = { (a) };
    }
}
```

After the code fix:

```csharp
using System;
using System.Collections.Generic;

class C
{
    [Obsolete("x")]
    void A()
    {
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs)
    {
        if (c)
        {
        }

        while (c)
        {
        }

        do
        {
        }
        while (c);

        for (; c;)
        {
        }

        switch (a)
        {
            case 1 when c:
                break;
        }

        lock (o)
        {
        }

        foreach (var x in xs)
        {
        }

        try
        {
        }
        catch (Exception) when (c)
        {
        }

        Func<int, int> f = x => x;
        var s = a switch { 1 when c => 1, _ => a };

        yield return a;

        var i = $"{(a)}";
        var k = c ? (a) : (a);
        int[] e = { (a) };
    }
}
```

### RH3002 — an operand

Input:

```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s, object o)
    {
        var x1 = a + (a);
        var x2 = (a) + a;
        var x3 = c && (d);
        var x4 = (s) ?? string.Empty;
        var x5 = a * (sizeof(int));
        var x6 = (o) as string;
        var x7 = (o) is string;
        var x8 = (o) is null;
        var x9 = !(c);
        var x10 = -(a);
        var x11 = +(a);
        var x12 = ~(a);
        ++(a);
        --(a);
        var y1 = a + (a * b);
        var y2 = -(-a);
        var y3 = (int)(a);
    }
}
```

Before: not reported.

After:

```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s, object o)
    {
        var x1 = a + {|RH3002:(a)|};
        var x2 = {|RH3002:(a)|} + a;
        var x3 = c && {|RH3002:(d)|};
        var x4 = {|RH3002:(s)|} ?? string.Empty;
        var x5 = a * {|RH3002:(sizeof(int))|};
        var x6 = {|RH3002:(o)|} as string;
        var x7 = {|RH3002:(o)|} is string;
        var x8 = {|RH3002:(o)|} is null;
        var x9 = !{|RH3002:(c)|};
        var x10 = -{|RH3002:(a)|};
        var x11 = +{|RH3002:(a)|};
        var x12 = ~{|RH3002:(a)|};
        ++{|RH3002:(a)|};
        --{|RH3002:(a)|};
        var y1 = a + (a * b);
        var y2 = -(-a);
        var y3 = (int)(a);
    }
}
```

After the code fix:

```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s, object o)
    {
        var x1 = a + a;
        var x2 = a + a;
        var x3 = c && d;
        var x4 = s ?? string.Empty;
        var x5 = a * sizeof(int);
        var x6 = o as string;
        var x7 = o is string;
        var x8 = o is null;
        var x9 = !c;
        var x10 = -a;
        var x11 = +a;
        var x12 = ~a;
        ++a;
        --a;
        var y1 = a + (a * b);
        var y2 = -(-a);
        var y3 = (int)(a);
    }
}
```

*Pending the maintainer's answer:* `x5` (an operand around `sizeof(…)`, one of the contents added for receivers), and `x6` to `x8` (the left operand of `as` and `is`).

### RH3002 — a receiver around a further primary expression, and the receiver of a conditional access

Input:

```csharp
class C
{
    void M<T>(int a, string s)
    {
        var r1 = (typeof(int)).Name;
        var r2 = (default(T))?.ToString();
        var r3 = (sizeof(int)).ToString();
        var r4 = (checked(a + 1)).ToString();
        var r5 = (unchecked(a + 1)).ToString();
        var r6 = ($"x{a}").Length;
        var r7 = (new { A = 1 }).A;
        var r8 = (s)?.Length;
        var r9 = (s!).Length;
        var r10 = (a++).ToString();
        var r11 = (new int[1]).Length;
        var r12 = (s?.Length).ToString();
    }
}
```

Before: not reported.

After:

```csharp
class C
{
    void M<T>(int a, string s)
    {
        var r1 = {|RH3002:(typeof(int))|}.Name;
        var r2 = {|RH3002:(default(T))|}?.ToString();
        var r3 = {|RH3002:(sizeof(int))|}.ToString();
        var r4 = {|RH3002:(checked(a + 1))|}.ToString();
        var r5 = {|RH3002:(unchecked(a + 1))|}.ToString();
        var r6 = {|RH3002:($"x{a}")|}.Length;
        var r7 = {|RH3002:(new { A = 1 })|}.A;
        var r8 = {|RH3002:(s)|}?.Length;
        var r9 = (s!).Length;
        var r10 = (a++).ToString();
        var r11 = (new int[1]).Length;
        var r12 = (s?.Length).ToString();
    }
}
```

After the code fix:

```csharp
class C
{
    void M<T>(int a, string s)
    {
        var r1 = typeof(int).Name;
        var r2 = default(T)?.ToString();
        var r3 = sizeof(int).ToString();
        var r4 = checked(a + 1).ToString();
        var r5 = unchecked(a + 1).ToString();
        var r6 = $"x{a}".Length;
        var r7 = new { A = 1 }.A;
        var r8 = s?.Length;
        var r9 = (s!).Length;
        var r10 = (a++).ToString();
        var r11 = (new int[1]).Length;
        var r12 = (s?.Length).ToString();
    }
}
```

*Pending the maintainer's answer:* `r8` (the receiver of a conditional access around a name).

### RH3002 — nested pairs around a cast as an operand

Input:

```csharp
class C
{
    int M(int a, object o)
    {
        return a * (((int)o));
    }
}
```

Before: not reported.

After:

```csharp
class C
{
    int M(int a, object o)
    {
        return a * {|RH3002:(((int)o))|};
    }
}
```

After the code fix:

```csharp
class C
{
    int M(int a, object o)
    {
        return a * ((int)o);
    }
}
```

### RH3003 — `""` in the `when` clause of a `case` label

Input:

```csharp
class C
{
    void M(string s)
    {
        switch (s)
        {
            case var x when x == "":
                break;
            case "" when s is "":
                break;
        }
    }
}
```

Before: not reported.

After:

```csharp
class C
{
    void M(string s)
    {
        switch (s)
        {
            case var x when x == {|RH3003:""|}:
                break;
            case "" when s is "":
                break;
        }
    }
}
```

After the code fix:

```csharp
class C
{
    void M(string s)
    {
        switch (s)
        {
            case var x when x == string.Empty:
                break;
            case "" when s is "":
                break;
        }
    }
}
```

### Rule pages

None change.

## Decisions

### The positions and contents RH3002 reports (maintainer, batch 1)

The maintainer answered the three shape questions as recommended:

1. The whole-expression positions are the issue's own and their statement and clause siblings, as listed under *What*; the list is complete. The expression of an interpolation, the branches of a conditional expression, and an initializer element stay unreported.
2. Either operand of a binary operator and the operand of a prefix `!`, `-`, `+`, `~`, `++`, or `--` are reported when their content is a primary expression RH3002 accepts as a receiver. `a + (a * b)` and `(int)(a)` stay unreported.
3. The receiver contents gain `typeof(…)`, `default(…)`, `sizeof(…)`, `checked(…)`, `unchecked(…)`, an interpolated string, and an anonymous object creation; the addition is complete. `s!`, `a++`, and array creations stay unreported, and `(s?.Length)` must stay, because removing it changes the meaning.

### `""` in the `when` clause of a `case` label (maintainer, batch 1)

The maintainer answered as recommended: RH3003 reports `""` in the `when` clause of a `case` label, and only the label's value or pattern stays exempt. The exemption exists for positions that need a constant, and no `when` clause needs one.

### One content check for receivers and operands

The operand positions are written into RH3002-002 rather than into a requirement of their own: they use the same content check for the same reason — a primary expression binds as tightly as anything next to it — and one list of contents keeps receivers and operands from drifting apart. The `await` operand, already decided by that check, gains the added contents with it (pending the maintainer's answer together with `x5` below).

### RH3001 and RH3002 on a negated pair

`!(c)` on a `bool` is reported by RH3001 and now by RH3002. Either fix first gives `c == false` after both: RH3001's fix writes `(c) == false`, whose pair RH3002 reports as an operand, and RH3002's fix writes `!c`, which RH3001 reports.

### The rule pages stay

Both rule pages already describe the rules in general terms that cover the new cases — RH3002 removes "parentheses that do not change meaning", and RH3003 replaces `""` "where a compile-time constant is not required" — so what a user reads about what is reported and how to fix it does not change.

## Alternatives considered

- **Only the issue's own positions for RH3002** (attribute argument, `if`, `while`, lambda body, switch-expression arm) — rejected by the maintainer's answer: `do … while ((c))` left unreported next to `while ((c))` reads as a gap.
- **Only binary operands, not prefix-unary ones** — rejected by the maintainer's answer: `!(c)` is the more common form of the same redundant pair.
- **Only `typeof(…)` among the added receiver contents** — rejected by the maintainer's answer: each added form is closed by its own delimiters, as `nameof(…)` and `new C()` are.
- **Exempt only the issue's `case var x when x == ""` shape in RH3003** — rejected: the exemption follows whether a constant is required, and that is a property of the position, not of the label's shape.
- **A separate requirement for operands** — rejected: it would restate RH3002-002's content list and its reason.
