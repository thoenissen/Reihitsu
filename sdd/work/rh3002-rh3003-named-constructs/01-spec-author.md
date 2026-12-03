Role: spec author
Commit: ba7f9c5
Verdict: shape question

The issue's goals for RH3002 name single instances of three kinds of position. Each kind has siblings the issue does not name, and covering them or not changes which diagnostics are reported, so the scope of each new requirement is an output question. Below are only these questions and their inputs; the full draft (change doc, spec diff, rule pages) follows on the answers.

Premise checked on `ba7f9c5` with `scripts/apply-fix.sh RH3002` and `RH3003` on fixtures under `/tmp`: none of the issue's seven RH3002 inputs is reported today. In the RH3003 case, the `""` in `case string x when x == "":` is not reported, but the same `""` in a switch-arm `when` or a `catch ... when` is reported and fixed. Every input below compiles (`scripts/compile-fixture.sh`: 3 of 3 compiled) and gets no RH3002 diagnostic today.

RH3003 needs no shape question. A `case` label's `when` clause is not a constant position, so the change is one principle: a literal in a `case` label's `when` clause is reported like a literal anywhere else, and only the label's value or pattern stays exempt, as RH3003-002 already states. It is still a visible output change, so the change doc will list it and the lead asks it as an output question in the next batch.

## Changed requirements

_None yet; the full draft follows the answers._

## Examples for the tests

_None yet._

## Examples checked

- Shape-question inputs q1, q2, q3 (below): `scripts/compile-fixture.sh /tmp/rh-shape`: all compile. `scripts/apply-fix.sh RH3002 /tmp/rh-shape`: `no-diagnostic` for all three, under LF and CRLF.

## Output questions

**1 · RH3002 · Statement must not use unnecessary parentheses — which positions around a whole expression are reported**

The issue names an attribute argument, the condition of `if` and `while`, a lambda's expression body, and a switch-expression arm. The question is whether the other positions where the code around them already delimits the expression get the same treatment.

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

        Func<int, int> f = x => (x);
        var s = a switch { _ => (a) };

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

        var t = a switch { 1 when (c) => 1, _ => 2 };

        yield return (a);

        var i = $"{(a)}";
        var k = c ? (a) : (a);
        int[] e = { (a) };
    }
}
```

Before (`main`): not reported.

After, A (recommended). The issue's positions and their statement and clause siblings are reported. This list is complete: the attribute argument; the condition of `if`, `while`, `do … while`, and `for`; the expression of a `switch` statement, of `lock`, and after `in` in `foreach`; `yield return`; a lambda's expression body; a switch-expression arm; and the `when` clause of a switch-expression arm, a `case` label, and a `catch`. The last three lines stay unreported (interpolation hole, conditional branches, initializer element). Each reported pair is fixed by removing it.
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

        Func<int, int> f = x => {|RH3002:(x)|};
        var s = a switch { _ => {|RH3002:(a)|} };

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

        var t = a switch { 1 when {|RH3002:(c)|} => 1, _ => 2 };

        yield return {|RH3002:(a)|};

        var i = $"{(a)}";
        var k = c ? (a) : (a);
        int[] e = { (a) };
    }
}
```

After, B. Only the issue's own positions are reported: the attribute argument, the condition of `if` and `while`, a lambda's expression body, and a switch-expression arm. This list is complete. Every other pair in the input stays unreported, `do … while` included.
```csharp
    [Obsolete({|RH3002:("x")|})]
    ...
        if ({|RH3002:(c)|})
        ...
        while ({|RH3002:(c)|})
        ...
        Func<int, int> f = x => {|RH3002:(x)|};
        var s = a switch { _ => {|RH3002:(a)|} };
        // everything from `do … while ((c));` on: not reported
```

Why A: in each listed position the surrounding syntax delimits the expression on both sides, exactly as in the issue's positions, so a pair there is just as redundant, and reporting `while ((c))` but not `do … while ((c))` would read as a gap. The three positions left out need a content check (a `:` in an interpolation hole, an assignment in a conditional branch, a member initializer in an initializer element), so they are not the same case.

**2 · RH3002 · Statement must not use unnecessary parentheses — parentheses around an operand**

The issue names `a + (a)`. Both options report an operand pair only when its content is one of the expressions RH3002 already accepts as a receiver: a name, a literal, `this`, `base`, an invocation, a member access, an element access, or an object creation. A pair around an operator, such as `a + (a * b)`, stays unreported in both, and so does the operand of a cast, `(int)(a)`.

Input:
```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s)
    {
        var x1 = a + (a);
        var x2 = (a) + a;
        var x3 = c && (d);
        var x4 = (s) ?? string.Empty;
        var x5 = !(c);
        var x6 = -(a);
        var x7 = a + (a * b);
        var x8 = (int)(a);
    }
}
```

Before (`main`): not reported.

After, A (recommended). Either operand of a binary operator, and the operand of a prefix unary operator (`!`, `-`, `+`, `~`, `++`, `--`), is reported:
```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s)
    {
        var x1 = a + {|RH3002:(a)|};
        var x2 = {|RH3002:(a)|} + a;
        var x3 = c && {|RH3002:(d)|};
        var x4 = {|RH3002:(s)|} ?? string.Empty;
        var x5 = !{|RH3002:(c)|};
        var x6 = -{|RH3002:(a)|};
        var x7 = a + (a * b);
        var x8 = (int)(a);
    }
}
```

After, B. Only the operands of a binary operator are reported. `!(c)` and `-(a)` stay unreported:
```csharp
class C
{
    void M(bool c, bool d, int a, int b, string s)
    {
        var x1 = a + {|RH3002:(a)|};
        var x2 = {|RH3002:(a)|} + a;
        var x3 = c && {|RH3002:(d)|};
        var x4 = {|RH3002:(s)|} ?? string.Empty;
        var x5 = !(c);
        var x6 = -(a);
        var x7 = a + (a * b);
        var x8 = (int)(a);
    }
}
```

Why A: a pair around a single name or call groups nothing whichever operator it stands next to, and `!(c)` is the more common way to write it than `a + (a)`.

**3 · RH3002 · Statement must not use unnecessary parentheses — receivers: `typeof` and its relatives**

The issue names `(typeof(int)).Name`. Today a receiver's pair is reported around a name, a literal, `this`, `base`, an invocation (which includes `nameof(…)`), a member access, an element access, or an object creation. The question is which further content of the same primary kind counts.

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
        var r5 = ($"x{a}").Length;
        var r6 = (new { A = 1 }).A;
        var r7 = (s!).Length;
        var r8 = (a++).ToString();
        var r9 = (new int[1]).Length;
        var r10 = (s?.Length).ToString();
    }
}
```

Before (`main`): not reported.

After, A (recommended). The receiver is reported also around `typeof(…)`, `default(…)`, `sizeof(…)`, `checked(…)`, `unchecked(…)`, an interpolated string, and an anonymous object creation. This addition is complete. `s!`, `a++`, and array creations stay unreported, and `(s?.Length)` must stay, because removing it changes the meaning:
```csharp
class C
{
    void M<T>(int a, string s)
    {
        var r1 = {|RH3002:(typeof(int))|}.Name;
        var r2 = {|RH3002:(default(T))|}?.ToString();
        var r3 = {|RH3002:(sizeof(int))|}.ToString();
        var r4 = {|RH3002:(checked(a + 1))|}.ToString();
        var r5 = {|RH3002:($"x{a}")|}.Length;
        var r6 = {|RH3002:(new { A = 1 })|}.A;
        var r7 = (s!).Length;
        var r8 = (a++).ToString();
        var r9 = (new int[1]).Length;
        var r10 = (s?.Length).ToString();
    }
}
```

After, B. Only `typeof(…)` is added; `r2` to `r10` stay unreported:
```csharp
        var r1 = {|RH3002:(typeof(int))|}.Name;
        // r2 to r10: not reported
```

Why A: each added form is closed by its own parentheses, braces, or quotes, so it binds exactly as tightly as the `nameof(…)` and `new C()` that are already reported. Array creations stay out because `(new int[1])[0]` would read as a jagged array once the pair is gone. `s!` and `a++` stay out because an operator in front of the `.` reads less clearly without the pair.

## Internal choices

- RH3003 is written as one principle: the `when` clause of a `case` label is reported, and the label's value and pattern stay exempt. Alternative: exempt only the issue's `case var x when x == ""` shape. Rejected, because the exemption exists only for positions that need a constant, and no `when` clause needs one.
- The issue's "Blocked by #1161" is not re-checked; `00-lead.md` records that #1161 is closed.

## Follow-up candidates

_None yet._ If question 1 is answered A, the three positions it leaves out (interpolation hole, conditional branch, initializer element) are candidates for follow-ups in the full draft.
