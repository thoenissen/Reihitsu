# RH3002 and RH3003 report the constructs they name

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3002-001, RH3002-002, RH3002-004, RH3002-006, RH3002-011 (new), RH3002-012 (new), RH3003-001, RH3003-002 |

## What

RH3002 reports unnecessary parentheses in more positions, and RH3003 reports `""` in the `when` clause of a `case` label.

- **RH3002-001** — a pair around a whole expression is reported also in these positions: an attribute argument, positional or named; the condition of an `if`, `while`, `do`, or `for` statement; the expression of a `switch`, `lock`, or `yield return` statement; the collection after `in` of a `foreach` statement, its deconstructing form and `await foreach` included; the expression body of a lambda; the expression of a switch-expression arm; and the condition of the `when` clause of a switch-expression arm, a `case` label, or a `catch` clause. The expression of an interpolation, a branch of a conditional expression, and an initializer element stay unreported, now stated. Every other whole-expression position stays unspecified, and the requirement says so.
- **RH3002-002** — the content check that today decides a pair in front of `.`, `(`, `[`, and after `await` now also decides a pair that is the receiver of a conditional access (`?.`, `?[]`), either operand of a binary operator, the left operand of `is` (whatever pattern follows) or `as`, or the operand of a prefix `!`, `-`, `+`, `~`, `++`, or `--`. The contents it accepts gain `typeof(…)`, `default(…)`, `sizeof(…)`, `checked(…)`, `unchecked(…)`, an interpolated string, and an anonymous object creation, in every one of these positions, the operand of `await` included. A pair around any other content still stays, and the operand of a cast is none of these positions. Every other operator position stays unspecified, and the requirement says so.
- **RH3002-004** — a pair RH3002-002 now reports behind the `>` of a would-be generic name, such as `(7)` in `M((G < A), (B > (7)))`, is reported like any operand. The pair kept for the generic reading stays only while that pair is there; once the fix removes it, the kept pair is reported in the next pass. The rule that decides between two argument pairs does not change, and now also decides between two attribute arguments. A new paragraph keeps every pair that is, or begins, an operand of a `<` or the left operand of a `>`, when that `<` stands in front of that `>` in the same span and the token behind the `>` is `(`, `[`, `&`, or `^`: two such pairs can each go alone and still join into a generic name when Fix All removes both, as in `F(a < (b), (c) > (d + 1))` and `[a < (b), (c) > (d + 1)]`. Two operators are of the same span when they stand in the same innermost statement, member or accessor declaration, or attribute, and in the same innermost pair of `(` `)`, `[` `]`, or `{` `}` tokens, the parentheses of a parenthesized expression not counted; the tokens between them are not read.
- **RH3002-006** — the rule of nested pairs applies to the new operand positions as it applies to receivers: around a cast, the innermost pair stays; around content that needs a pair, the outermost stays.
- **RH3002-011** (new) — in the condition of an `#if` or `#elif` directive, a pair that is an operand of `!`, `&&`, `||`, `==`, or `!=` is reported as in code, and no fix is offered there; the pair around the directive's whole condition, `#if (DEBUG)`, stays unreported. Today only a pair directly inside another pair is reported there.
- **RH3002-012** (new) — the pair around the literal 2147483648 without a suffix, as the operand of a prefix `-`, is not reported, because removing it changes the literal's type.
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
using System.Threading.Tasks;

class C
{
    [Obsolete(("x"))]
    void A()
    {
    }

    [Obsolete(("x"), error: (false), DiagnosticId = ("D"))]
    void B()
    {
    }

    async Task N(IAsyncEnumerable<int> ys)
    {
        await foreach (var y in (ys))
        {
        }
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs, (int, int)[] ps)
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

        foreach (var (p, q) in (ps))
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
using System.Threading.Tasks;

class C
{
    [Obsolete({|RH3002:("x")|})]
    void A()
    {
    }

    [Obsolete({|RH3002:("x")|}, error: {|RH3002:(false)|}, DiagnosticId = {|RH3002:("D")|})]
    void B()
    {
    }

    async Task N(IAsyncEnumerable<int> ys)
    {
        await foreach (var y in {|RH3002:(ys)|})
        {
        }
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs, (int, int)[] ps)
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

        foreach (var (p, q) in {|RH3002:(ps)|})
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
using System.Threading.Tasks;

class C
{
    [Obsolete("x")]
    void A()
    {
    }

    [Obsolete("x", error: false, DiagnosticId = "D")]
    void B()
    {
    }

    async Task N(IAsyncEnumerable<int> ys)
    {
        await foreach (var y in ys)
        {
        }
    }

    IEnumerable<int> M(bool c, int a, object o, int[] xs, (int, int)[] ps)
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

        foreach (var (p, q) in ps)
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
        var x13 = (o) is string t;
        var x14 = (o) is not null;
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
        var x13 = {|RH3002:(o)|} is string t;
        var x14 = {|RH3002:(o)|} is not null;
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
        var x13 = o is string t;
        var x14 = o is not null;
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

### RH3002 — a receiver around a further primary expression, the receiver of a conditional access, and the operand of `await`

Input:

```csharp
using System.Threading.Tasks;

class C
{
    async Task M<T>(int a, string s, int[] xs)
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
        var r13 = (s?.Length)?.ToString();
        var r14 = (xs)?[0];
        await (default(ValueTask));
    }
}
```

Before: not reported.

After:

```csharp
using System.Threading.Tasks;

class C
{
    async Task M<T>(int a, string s, int[] xs)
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
        var r13 = (s?.Length)?.ToString();
        var r14 = {|RH3002:(xs)|}?[0];
        await {|RH3002:(default(ValueTask))|};
    }
}
```

After the code fix:

```csharp
using System.Threading.Tasks;

class C
{
    async Task M<T>(int a, string s, int[] xs)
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
        var r13 = (s?.Length)?.ToString();
        var r14 = xs?[0];
        await default(ValueTask);
    }
}
```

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

### RH3002 — an operand behind the `>` of a would-be generic name

Input:

```csharp
class C
{
    int G;
    int A;
    int B;

    void M(bool x, bool y)
    {
    }

    void Run(int a, int b, int c, int d)
    {
        M((G < A), (B > (A + 1)));
        M((G < A), (B > (7)));
        M((G < A), B > (7));
        M(a < (b), c > (d));
    }
}
```

Before: only `(G < A)` on the first two lines is reported; the fix gives `M(G < A, (B > (A + 1)))` and `M(G < A, (B > (7)))`.

After:

```csharp
class C
{
    int G;
    int A;
    int B;

    void M(bool x, bool y)
    {
    }

    void Run(int a, int b, int c, int d)
    {
        M({|RH3002:(G < A)|}, (B > (A + 1)));
        M({|RH3002:(G < A)|}, (B > {|RH3002:(7)|}));
        M((G < A), B > {|RH3002:(7)|});
        M(a < (b), c > {|RH3002:(d)|});
    }
}
```

After the code fix, in two passes: the first gives `M(G < A, (B > 7))`, `M((G < A), B > 7)`, and `M(a < (b), c > d)`, whose remaining pairs no longer keep a generic reading and are reported in the second:

```csharp
class C
{
    int G;
    int A;
    int B;

    void M(bool x, bool y)
    {
    }

    void Run(int a, int b, int c, int d)
    {
        M(G < A, (B > (A + 1)));
        M(G < A, B > 7);
        M(G < A, B > 7);
        M(a < b, c > d);
    }
}
```

### RH3002 — pairs that a `<` and a later `>` could join into a generic name

Input:

```csharp
using System;

class A : Attribute
{
    public A(bool x, bool y)
    {
    }
}

class C
{
    const int G = 1;
    const int X = 2;
    const int B = 3;
    const int Y = 4;

    int a;
    int b;
    int c;
    int d;

    void F(bool x, bool y)
    {
    }

    [A((G < X), (B > (Y + 1)))]
    void M(string s)
    {
        F(a < (b), (c) > (d + 1));
        F(a < (s).Length, (s).Length > (d + 1));
        F((a < b), (c) > (d + 1));
        F(a < (b), (c > (d + 1)));
    }
}
```

Before: on `main`, attribute arguments and operands are not reported. Each `(s)` is reported as a receiver, because removing it alone keeps the reading; Fix All removes both and writes `F(a < s.Length, s.Length > (d + 1))`, a generic invocation that does not compile, while a fix at a time stops after the first. `(a < b)` and `(c > (d + 1))` stay as arguments that could join.

After:

```csharp
using System;

class A : Attribute
{
    public A(bool x, bool y)
    {
    }
}

class C
{
    const int G = 1;
    const int X = 2;
    const int B = 3;
    const int Y = 4;

    int a;
    int b;
    int c;
    int d;

    void F(bool x, bool y)
    {
    }

    [A({|RH3002:(G < X)|}, (B > (Y + 1)))]
    void M(string s)
    {
        F(a < (b), (c) > (d + 1));
        F(a < (s).Length, (s).Length > (d + 1));
        F((a < b), (c) > (d + 1));
        F(a < (b), (c > (d + 1)));
    }
}
```

After the code fix, only the attribute changes: `[A(G < X, (B > (Y + 1)))]`.

### RH3002 — receivers that a `<` and a later `>` of one span could join

Input:

```csharp
using System.Linq;

class C
{
    int a;
    int d;

    void M(string s, int[] xs)
    {
        bool[] k = [a < (s).Length, (s).Length > (d + 1)];
        var o = from i in xs orderby a < (s).Length, (s).Length > (d + 1) select i;

        if (a < (s).Length && (s).Length > (d + 1))
        {
        }

        bool p = a < (s).Length, q = (s).Length > (d + 1);
        var r = a switch { 0 => a < (s).Length, _ => (s).Length > (d + 1) };
    }
}
```

Before: on `main`, operands are not reported, and each `(s)` is reported as a receiver. In the collection expression and the `orderby` clause, both pairs are reported in one pass, and Fix All writes `[a < s.Length, s.Length > (d + 1)]`, a generic invocation that does not compile, while a fix at a time stops after the first. In the last three statements, both pairs are reported and the fixes give `a < s.Length && s.Length > (d + 1)`, `bool p = a < s.Length, q = s.Length > (d + 1);`, and `a switch { 0 => a < s.Length, _ => s.Length > (d + 1) }`, which compile.

After: no pair is reported; the input stays as it is. The last three statements keep their pairs because the rule does not read the `&&`, the `=`, or the `=>` between the operators (*Decisions*). The same holds for operand pairs such as `(b)` and `(c)` there, which `main` does not report.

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

### RH3002 — the condition of a preprocessor directive

Input:

```csharp
#if !(DEBUG)
#endif
#if (DEBUG) && (TRACE)
#endif
#if ((DEBUG))
#endif
#if (DEBUG)
#elif (TRACE) || (RELEASE)
#endif
#if !(DEBUG && TRACE)
#endif
class C
{
}
```

Before: only the inner pair of `((DEBUG))` is reported, and no code fix is offered.

After, without `DEBUG` defined; no code fix is offered for any of them:

```csharp
#if !{|RH3002:(DEBUG)|}
#endif
#if {|RH3002:(DEBUG)|} && {|RH3002:(TRACE)|}
#endif
#if ({|RH3002:(DEBUG)|})
#endif
#if (DEBUG)
#elif {|RH3002:(TRACE)|} || {|RH3002:(RELEASE)|}
#endif
#if !(DEBUG && TRACE)
#endif
class C
{
}
```

### RH3002 — the negated literal 2147483648

Input:

```csharp
class C
{
    static string N(int x) => "int";

    static string N(long x) => "long";

    void M(int a)
    {
        var v = -(2147483648);
        var h = -(0x80000000);
        var n = N(-(2147483648));
        var d = -(-(2147483648));
        var w = -((2147483648));
        var l = -(2147483648L);
        var k = -(1);
        var r = a - (2147483648);
    }
}
```

Before: only the inner pair of `-((2147483648))` is reported.

After:

```csharp
class C
{
    static string N(int x) => "int";

    static string N(long x) => "long";

    void M(int a)
    {
        var v = -(2147483648);
        var h = -(0x80000000);
        var n = N(-(2147483648));
        var d = -(-(2147483648));
        var w = -({|RH3002:(2147483648)|});
        var l = -{|RH3002:(2147483648L)|};
        var k = -{|RH3002:(1)|};
        var r = a - {|RH3002:(2147483648)|};
    }
}
```

After the code fix:

```csharp
class C
{
    static string N(int x) => "int";

    static string N(long x) => "long";

    void M(int a)
    {
        var v = -(2147483648);
        var h = -(0x80000000);
        var n = N(-(2147483648));
        var d = -(-(2147483648));
        var w = -(2147483648);
        var l = -2147483648L;
        var k = -1;
        var r = a - 2147483648;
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

### Operands, `as` and `is`, conditional access, and directive conditions (maintainer, batch 2)

The maintainer answered the four further questions as recommended:

1. Operands, and the operand of `await`, are reported around the same contents as receivers, the contents batch 1 added included: `a * (sizeof(int))`, `"a" + ($"b{a}")`, `(typeof(int)) == t`, and `await (default(ValueTask))` are reported.
2. The left operand of `as` and `is` is reported like any other operand, whatever follows `is`: `(o) as string`, `(o) is string`, `(o) is null`, and `(o) is string t` are reported.
3. The receiver of `?.` and `?[]` is reported around the same contents as the receiver of `.` and `[]`: `(s)?.Length`, `(xs)?[0]`, and `(default(T))?.ToString()` are reported, and `(s?.Length)?.ToString()` stays, because its content is itself a conditional access.
4. In the condition of a directive, an operand pair is reported as in code, with no fix offered, as for `#if ((DEBUG))` today; the pair around the directive's whole condition, `#if (DEBUG)`, stays unreported (RH3002-011).

### An operand behind the `>` of a would-be generic name (maintainer, batch 3)

The maintainer answered A: `(7)` in `M((G < A), (B > (7)))` and `M((G < A), B > (7))` is reported like any operand of RH3002-002, and RH3002-004 does not exempt it; the skeptic's `F(a < (b), c > (d))` follows the same answer, so `(d)` is reported and `(b)` stays in the first pass. RH3002-004 itself is unchanged: it decides on the code as it stands, so the pair it keeps for the generic reading is reported once the pair behind `>` is gone. The question as asked gave `M(G < A, (B > 7))` as the end of the first line; the unchanged RH3002-001 and RH3002-004 already report the pair in `M(G < A, (B > 7))` on `main` (`scripts/apply-fix.sh`), so the fixes end in `M(G < A, B > 7)`, as on the second line. Keeping `(B > 7)` would need an exception in RH3002-004 that the answer does not ask for.

### Pairs that a `<` and a later `>` could join (RH3002-004, lead, audit 1)

The audit found that two pairs which each keep the parser's reading when removed alone can join into a generic name when Fix All removes both: `F(a < (b), (c) > (d + 1))` became `F(a < b, c > (d + 1))`, the generic invocation `a<b, c>(d + 1)`, in invocations, object creations, element accesses, tuples, attributes, and a single `<` … `>` chain. The class is refused by its cause, a cheap syntactic check, instead of by reading the code after every combination of removals: a pair that is, or begins, the left or right operand of a `<` or the left operand of a `>` is not reported while that `<` stands in front of that `>` in the same range and the token behind the `>` is `(`, `[`, `&`, or `^`, the tokens that can begin an operand and keep `<` … `>` a type argument list (checked by compiling each). The range of the operators was first stated as the outermost expression holding the operator, widened to the whole list for an argument, an attribute argument, or a tuple element; the second audit replaced it by tokens (next section). Two arguments, attribute arguments included, keep the rule RH3002-004 already states for arguments, judged as if every pair inside them were gone; together with the new paragraph, both pairs of a would-be generic name can stay, as in `F((a < b), (c) > (d + 1))`.

The token behind the `>` keeps the maintainer's answer to batch 3: in `M(a < (b), c > (d))`, `(d)` is reported and `(b)` stays in the first pass, because `(` follows the `>`; once `(d)` is gone, `(b)` is reported and the fixes still end in `M(a < b, c > d)`. Nothing the maintainer answered changes. The only output that changes from `main` is a receiver pair that begins such an operand, such as `(s)` in `F(a < (s).Length, (s).Length > (d + 1))`: `main` reports both and its Fix All writes code that does not compile; the rule now reports neither. The span stated by tokens after the second audit adds the receivers of the next section. Shapes like these are seldom written (`sdd/policy.md`, *Code-fix coverage*).

### The span of a `<` and a `>` stated by tokens (RH3002-004, lead, audit 2)

The second audit found the same class in lists the range did not name: a collection expression `[a < (b), (c) > (d + 1)]`, an `orderby` clause, and an array size `new int[p < (q), (r) > (z ?? p)]` each had both pairs reported, and Fix All wrote a generic invocation that does not compile. Naming one more list would leave the next one open, so the range is stated by tokens instead of by the node kinds of lists: a `<` and a `>` are of the same span when they stand in the same innermost statement, member or accessor declaration, or attribute, and in the same innermost pair of `(` and `)`, `[` and `]`, or `{` and `}` tokens. A type argument list holds only balanced pairs and ends no later than its statement, so operators of different spans cannot become its brackets. The parentheses of a parenthesized expression do not count as a pair, because the fixes may remove them: in `L(i => (a < b), (c) > (d + 1))`, the lambda body's pair is reported and `(c)` stays, since without that pair the `<` and the `>` share the argument list. This also keeps the outcomes of the first audit's members: `F((a < b), (c) > (d + 1))` still reports neither pair.

The rule does not read the tokens between the operators. A `&&`, `||`, `=`, or `=>` there keeps the parser from reading a type argument list, but telling those apart would model the parser's scan, which the refusal by cause avoids. So the operand and receiver pairs of `if (a < (b) && (c) > (d + 1))`, `bool p = a < (b), q = (c) > (d + 1);`, and `a switch { 0 => a < (b), _ => (c) > (d + 1) }` stay, although removing them would compile. The lead accepted this over-refusal for shapes seldom written; for receivers it changes what `main` reports (*Visible output changes*), and a `>>` is another token, so `FI(a < (b), (c) >> (d + 1))` is reported as before.

### The negated literal 2147483648 (RH3002-012)

`-(2147483648)` is a `long`, and `-2147483648` an `int`: C# gives the literal 2147483648 without a suffix the `int` meaning only directly behind a unary minus. Removing the pair changes the value's type, can pick another overload, and turns `-(-(2147483648))` into code that does not compile. RH3002 names parentheses that change neither meaning nor parsing, so these are not reported; this follows from the rule's own definition, which is unchanged. The exception is drawn by its cause, the literal's value without a suffix in any notation, so `-(1)`, `-(2147483648L)`, and `a - (2147483648)` are reported. Reporting the pair but withholding its fix was rejected: the diagnostic would ask for a removal that changes the code.

### Coverage of the positions

Both lists of positions are complete for what they decide, and each requirement says that every other position stays unspecified, naming examples: for whole expressions, the `using` resource, the content of `checked(…)` and `unchecked(…)`, query clauses, collection-expression elements, array sizes, `goto case`, and the value of an anonymous-object member; for operators, the prefix `&`, `*`, and `^`, a postfix operand, a range, the condition of `?:`, and the expression in front of `switch` and `with`. They are not reported today and stay so in this change.

### One content check for receivers and operands

The operand positions are written into RH3002-002 rather than into a requirement of their own: they use the same content check for the same reason — a primary expression binds as tightly as anything next to it — and one list of contents keeps receivers and operands from drifting apart. The `await` operand, already decided by that check, gains the added contents with it.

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
- **Operands and the `await` operand around the batch-1 contents only**, **`as` and `is` left unreported**, **no receiver of `?.` or `?[]` reported** — rejected by the maintainer's answers to batch 2: one list of contents for one reason, and `(o) is null` and `(s)?.Length` group nothing.
- **Nothing new reported in a directive's condition** — rejected by the maintainer's answer: the rule already reports `#if ((DEBUG))`, and an operand pair there is as redundant as in code.
- **Leave `(7)` unreported behind the `>` of a would-be generic name** — rejected by the maintainer's answer to batch 3: it would add an exception to the operand rule to keep a pair that RH3002-004 keeps only because of `(7)` itself.
- **Have the parse check also remove the pairs already reported in the same list** (the audit's first option) — rejected: it reads the parser's answer for one combination of removals, which the pairs visited later still change, and a refusal by cause ends the class with one syntactic check.
- **Refuse every operand pair of a `<` or a `>` that has the opposite operator in its list, whatever follows the `>`** — rejected: it would keep `(b)` in `M(a < (b), c > d)` for good, against the maintainer's answer to batch 3.
- **Name the collection expression, the `orderby` clause, and the array size as further lists of the range** — rejected: the range would stay a list of node kinds, and every list not named would keep the class open.
- **End the span also at `&&`, `||`, `=`, and `=>`** — rejected: it would model which tokens the parser's scan of a type argument list accepts, the work the refusal by cause avoids, to report pairs in shapes seldom written.
- **Count the parentheses of a parenthesized expression as a pair of the span** — rejected: a reported pair is removed by the same Fix All, so `L(i => (a < b), (c) > (d + 1))` would lose both pairs and become a generic invocation.
- **Refuse operand pairs only, not a receiver pair that begins an operand** — rejected: `(s)` in `a < (s).Length, (s).Length > (d + 1)` joins the same way, so the class would stay open.
- **Report `-(2147483648)` and withhold the fix** — rejected: the parentheses change the literal's type, so a diagnostic asking for their removal would be wrong.
- **Leave every numeric literal under a unary `-` unreported** — rejected: it would keep `-(1)` unreported to cover one value.
