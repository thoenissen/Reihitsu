# RH3002 reports redundant parentheses in the remaining delimited and operator positions

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH3002-001, RH3002-002, RH3002-006, RH3002-013 (new), RH3002-014 (new) |
| Depends on | [RH3002 and RH3003 report the constructs they name](rh3002-rh3003-named-constructs.md) |

## What

RH3002 reports unnecessary parentheses in the positions its two coverage sentences left unspecified.

- **RH3002-001** — a pair around a whole expression is reported, around any content, also in these positions: the resource of a `using` statement, `await using` included; the content of `checked(…)` and `unchecked(…)`; the expression of every query clause — after `in` of `from` and `join`, the value of `let`, the condition of `where`, an ordering of `orderby`, the expression of `select`, the expression of `group` and its key after `by`, and either side of `equals`; an element of a collection expression and the operand of a spread `..` in it; every size of an array creation or a `stackalloc`; the expression of `goto case`; and the value of a member of an anonymous object creation. The coverage sentence keeps every other whole-expression position unspecified, naming the value of a `case` label and the operand of `ref`. An element of a collection or array initializer, `{ (a) }`, stays unreported.
- **RH3002-002** — the content check of receivers and operands also decides the condition of a conditional expression, the operand of a prefix `&`, `*`, or `^`, either operand of a range, the expression in front of `switch` and `with`, and the operand of a postfix `++`, `--`, or `!`. A pair there is reported around a primary expression and stays around any other content. The coverage sentence keeps every other operator position unspecified.
- **RH3002-006** — of nested pairs around content that needs a pair, the outermost stays also for the two new exceptions below.
- **RH3002-013** (new) — a pair that is an element of a collection expression stays when its content, through the pairs inside it, starts with `..`: `[(..a)]` holds a range, and `[..a]` would spread `a`.
- **RH3002-014** (new) — a pair directly in front of the `into` of a query continuation or a `join` clause stays when its content ends, along its rightmost operand, in a query expression: without it, the inner query would take the continuation in.

The code fix does not change: it removes every newly reported pair as it removes the others (RH3002-008, RH3002-009). The rule page does not change (*Decisions*).

## Why

Issue thoenissen/Reihitsu#2076 asks to decide the positions that the earlier change ([RH3002 and RH3003 report the constructs they name](rh3002-rh3003-named-constructs.md)) left unspecified. On `main` (268afcf, 6a445dd), none of them is reported (`scripts/apply-fix.sh --diagnostics-only RH3002`).

The new whole-expression positions are delimited on both sides — by a keyword, a parenthesis, a bracket, a brace, a comma, or the next clause keyword of a query — as the positions RH3002-001 already names are, so a pair there groups nothing. The new operator positions bind no more tightly than a postfix operator, and a primary expression binds as tightly as one, so a pair around a primary expression groups nothing there either; a pair around other content keeps the grouping it has today. Two shapes in the new positions change meaning without their pair, and the rule names only parentheses that change neither meaning nor parsing, so those pairs stay (RH3002-013, RH3002-014).

## Visible output changes

"Before" is the output on `main`, observed with `scripts/apply-fix.sh --diagnostics-only RH3002` at 6a445dd: none of the inputs below is reported, apart from the pairs directly inside another pair in the last two sections, which RH3002-001 reports today and which keep being reported. "After" marks what is reported; every reported pair gets the code fix, which gives the code shown below it.

### RH3002 — a whole expression in a `using` resource, `checked` and `unchecked`, query clauses, collection expressions, array sizes, `goto case`, and anonymous object members (question 1)

Input:

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;

class C
{
    async Task N(IAsyncDisposable ad)
    {
        await using ((ad))
        {
        }
    }

    void M(IDisposable d, int a, int b, int[] xs, int[] ys, bool c)
    {
        using ((d))
        {
        }

        var k = checked((a + b));
        var u = unchecked((a));
        var q = from x in (xs) let y = (x + a) where (c) orderby (x) select (x + y);
        var j = from x in xs join y in (ys) on (x) equals (y) group (x) by (x % 2);
        int[] e = [(a), (a + b), .. (c ? xs : ys)];
        var n = new int[(a), (b)];
        Span<int> s = stackalloc int[(a)];
        var o = new { V = (a + b) };

        switch (a)
        {
            case 1:
                goto case (2);
            case 2:
                break;
        }
    }
}
```

Before: not reported.

After: every pair is reported, and the fix gives:

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;

class C
{
    async Task N(IAsyncDisposable ad)
    {
        await using (ad)
        {
        }
    }

    void M(IDisposable d, int a, int b, int[] xs, int[] ys, bool c)
    {
        using (d)
        {
        }

        var k = checked(a + b);
        var u = unchecked(a);
        var q = from x in xs let y = x + a where c orderby x select x + y;
        var j = from x in xs join y in ys on x equals y group x by x % 2;
        int[] e = [a, a + b, .. c ? xs : ys];
        var n = new int[a, b];
        Span<int> s = stackalloc int[a];
        var o = new { V = a + b };

        switch (a)
        {
            case 1:
                goto case 2;
            case 2:
                break;
        }
    }
}
```

An initializer element stays unreported, before and after:

```csharp
class C
{
    void M(int a)
    {
        int[] f = { (a) };
    }
}
```

### RH3002 — the condition of `?:`, the prefix `^`, range operands, the expression in front of `switch` and `with`, and postfix operands (questions 2 to 6)

Input:

```csharp
class C
{
    string? Get() => "";

    R GetR() => new R();

    void M(bool c, int a, int b, int[] arr, int[] xs)
    {
        var x = (c) ? 1 : 2;
        int[] z = (c) ? [1] : [2];
        var i = arr[^(a)];
        var r1 = arr[(a)..(b)];
        var r2 = arr[..(b)];
        var r3 = arr[(1)..(2)];
        var s = (a) switch { 1 => 1, _ => 2 };
        var w1 = (GetR()) with { };
        var w2 = (new R()) with { };
        (a)++;
        (xs[0])--;
        var n = (Get())!.Length;
    }
}

record R;
```

Before: not reported.

After: every pair is reported, and the fix gives:

```csharp
class C
{
    string? Get() => "";

    R GetR() => new R();

    void M(bool c, int a, int b, int[] arr, int[] xs)
    {
        var x = c ? 1 : 2;
        int[] z = c ? [1] : [2];
        var i = arr[^a];
        var r1 = arr[a..b];
        var r2 = arr[..b];
        var r3 = arr[1..2];
        var s = a switch { 1 => 1, _ => 2 };
        var w1 = GetR() with { };
        var w2 = new R() with { };
        a++;
        xs[0]--;
        var n = Get()!.Length;
    }
}

record R;
```

### RH3002 — the operand of a prefix `&` or `*` (question 3)

Input, compiled with unsafe code allowed:

```csharp
class C
{
    unsafe void M(int a, int* p)
    {
        int* q = &(a);
        int v = *(p);
    }
}
```

Before: not reported.

After: both pairs are reported, and the fix gives:

```csharp
class C
{
    unsafe void M(int a, int* p)
    {
        int* q = &a;
        int v = *p;
    }
}
```

### RH3002 — around other content in the new operator positions (questions 2 to 6)

Input:

```csharp
class C
{
    void M(int a, int b, int[] arr, R r, string? s)
    {
        var x = (a > 0) ? 1 : 2;
        var i = arr[^(a + 1)];
        var r1 = arr[(a + 1)..b];
        var r2 = arr[(^1)..];
        var t = (a + b) switch { 1 => 1, _ => 2 };
        var w1 = (r!) with { };
        var w2 = ((r)) with { };
        var n = ((s))!.Length;
    }
}

record R;
```

Before: not reported. After: not reported. In the last two lines, removing either pair would leave `(r) with` or `(s)!`, which the parser reads as a cast (RH3002-004).

### RH3002 — a collection-expression element that starts with `..` (RH3002-013)

Input:

```csharp
using System;

class C
{
    void M(int a, int b)
    {
        Range[] r = [(..a), ((..a)), (..(b)), (a..b)];
    }
}
```

Before: only the inner pair of `((..a))` is reported (RH3002-001).

After: `(..a)` stays; the inner pair of `((..a))`, `(b)`, and `(a..b)` are reported, and the fix gives:

```csharp
using System;

class C
{
    void M(int a, int b)
    {
        Range[] r = [(..a), (..a), (..b), a..b];
    }
}
```

### RH3002 — a query in front of `into` (RH3002-014)

Input:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool c)
    {
        var q1 = from a in xs select (from b in ys select b) into g select g.Count();
        var q2 = from a in xs group a by (from b in ys select b) into g select g.Key;
        var q3 = from a in xs select (c ? xs : from b in ys select b) into g select g.Count();
        var q4 = from a in xs select ((from b in ys select b)) into g select g.Count();
        var r1 = from a in xs select (a) into g select g;
        var r2 = from a in xs select (c ? xs : ys) into g select g.Count();
        var r3 = from a in xs select (from b in ys select b);
    }
}
```

Before: only the inner pair of `q4` is reported (RH3002-001).

After: the pairs of `q1`, `q2`, and `q3` and the outer pair of `q4` stay; the inner pair of `q4` and the pairs of `r1`, `r2`, and `r3` are reported, and the fix gives:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool c)
    {
        var q1 = from a in xs select (from b in ys select b) into g select g.Count();
        var q2 = from a in xs group a by (from b in ys select b) into g select g.Key;
        var q3 = from a in xs select (c ? xs : from b in ys select b) into g select g.Count();
        var q4 = from a in xs select (from b in ys select b) into g select g.Count();
        var r1 = from a in xs select a into g select g;
        var r2 = from a in xs select c ? xs : ys into g select g.Count();
        var r3 = from a in xs select from b in ys select b;
    }
}
```

### Rule page

None changes.

## Decisions

### The positions and contents RH3002 reports (maintainer, batch 1)

The maintainer answered the six shape questions as recommended:

1. The delimited positions are the issue's — the `using` resource, `checked` and `unchecked`, query clauses, collection-expression elements, array sizes, and anonymous-object member values — and their siblings: the operand of a spread `..`, a `stackalloc` size, every size of a multi-dimensional array, and `goto case`. A pair there is reported around any content, as in the positions RH3002-001 already names. `[(..a)]` and an initializer element `{ (a) }` stay unreported. The list is complete.
2. The condition of `?:` is reported around a primary expression only: `(c) ? 1 : 2` is reported, `(a > 0) ? 1 : 2` stays.
3. The operand of a prefix `&`, `*`, or `^` is reported around a primary expression, as for the other prefix operators.
4. Either operand of a range is reported around a primary expression.
5. The expression in front of `switch` and `with` is reported around a primary expression.
6. The operand of a postfix `++`, `--`, or `!` is reported around a primary expression, like the operand of a prefix `++` and `--`. This departs from the issue's proposal, which left the postfix operand unreported: `(a)++` is the same redundant pair as `++(a)`, and the receiver rule the issue gave as its reason keeps a pair that holds a postfix operator, `(a++).ToString()`, not one that is its operand.

### A query in front of `into` (RH3002-014)

The answer to question 1 reports a query clause's pair around any content and keeps `[(..a)]` because the element changes meaning without its pair. The same reason gives one output for `select (from b in ys select b) into g`: without the pair, the inner query takes in `into g …`, and the code compiles with another meaning (`scripts/compile-fixture.sh`), so the pair stays. RH3002 names parentheses that change neither meaning nor parsing, as RH3002-005 keeps the pair in front of an assignment operator for the same cause. Only `into` can continue a query that ends in a `select` or `group` clause, so the exception is drawn by that token: a pair in front of any other clause keyword, or a query that no `into` follows, is reported. Nothing changes from `main` for these pairs, which are not reported there.

### Two requirements for the two exceptions

`[(..a)]` and the query in front of `into` are requirements of their own, RH3002-013 and RH3002-014, rather than readings added to RH3002-004: each has its own cause — a spread element, a query continuation — while RH3002-004 decides casts, declarations, member initializers, and generic names, whose causes its own text states.

### One list per requirement

The new whole-expression positions are written into RH3002-001 and the new operator positions into RH3002-002, as the earlier change did, so each list of positions keeps one reason and RH3002-002 keeps one list of contents.

### The rule page stays

The rule page describes RH3002 as removing "parentheses that do not change meaning", which covers the new positions, so what a user reads about what is reported and how to fix it does not change.

## Alternatives considered

- **Question 1, B — only around a primary expression in the delimited positions** — rejected by the maintainer's answer: these positions are delimited on both sides like `return (a + b);`, which RH3002-001 reports around any content.
- **Question 1, C, and questions 2 to 5, B — leave the positions unreported** — rejected by the maintainer's answers.
- **Question 6, A — leave the postfix operand unreported, as the issue proposed** — rejected by the maintainer's answer: `++(a)` is reported and `(a)++` would read as a gap.
- **Report `[(..a)]` or the query in front of `into` and withhold the fix** — rejected: the diagnostic would ask for a removal that changes the code.
