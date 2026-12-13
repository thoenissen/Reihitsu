# RH3002 reports redundant parentheses in the remaining delimited and operator positions

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3002-001, RH3002-002, RH3002-004, RH3002-006, RH3002-013 (new), RH3002-014 (new), RH3002-015 (new) |
| Depends on | [RH3002 and RH3003 report the constructs they name](rh3002-rh3003-named-constructs.md) |

## What

RH3002 reports unnecessary parentheses in the positions its two coverage sentences left unspecified.

- **RH3002-001** — a pair around a whole expression is reported, around any content, also in these positions: the resource of a `using` statement, `await using` included; the content of `checked(…)` and `unchecked(…)`; the expression of every query clause — after `in` of `from` and `join`, the value of `let`, the condition of `where`, an ordering of `orderby`, the expression of `select`, the expression of `group` and its key after `by`, and either side of `equals`; an element of a collection expression and the operand of a spread `..` in it; every size of an array creation or a `stackalloc`; the expression of `goto case`; and the value of a member of an anonymous object creation. The coverage sentence keeps every other whole-expression position unspecified, naming the value of a `case` label and the operand of `ref`. An element of a collection or array initializer, `{ (a) }`, stays unreported.
- **RH3002-002** — the content check of receivers and operands also decides the condition of a conditional expression, the operand of a prefix `&`, `*`, or `^`, either operand of a range, the expression in front of `switch` and `with`, and the operand of a postfix `++`, `--`, or `!`. A pair there is reported around a primary expression and stays around any other content. The coverage sentence keeps every other operator position unspecified. A receiver or an operand at the start of a collection-expression element is also decided by RH3002-013, and a new example shows a pair around a member access whose receiver is a pair, in front of `with` and `!`.
- **RH3002-006** — of nested pairs around content that needs a pair, the outermost stays also for the three new exceptions below.
- **RH3002-013** (new) — a pair whose `(` is the first token of a collection-expression element stays when its content, read past every pair it starts with, starts with `..` or with the keyword `with` and `(`: `[(..a)]` holds a range, and `[..a]` would spread `a`; `[(with(5))]` holds the value of a method `with`, and `[with(5)]` would be a `with` element.
- **RH3002-014** (new) — a pair directly in front of the `into` of a query continuation or a `join` clause stays when a query expression ends at the last token of its content or at a token reached by reading past the pairs the content ends with, whatever construct holds the query: without it, the inner query would take the continuation in.
- **RH3002-015** (new) — a pair around a simple name as the expression of `select`, or as the grouped element of `group`, stays: without it, the compiler drops the `Select` call or calls another `GroupBy`.

The code fix does not change: it removes every newly reported pair as it removes the others (RH3002-008, RH3002-009). The rule page does not change (*Decisions*).

## Why

Issue thoenissen/Reihitsu#2076 asks to decide the positions that the earlier change ([RH3002 and RH3003 report the constructs they name](rh3002-rh3003-named-constructs.md)) left unspecified. On `main` (268afcf, 6a445dd), none of them is reported (`scripts/apply-fix.sh --diagnostics-only RH3002`).

The new whole-expression positions are delimited on both sides — by a keyword, a parenthesis, a bracket, a brace, a comma, or the next clause keyword of a query — as the positions RH3002-001 already names are, so a pair there groups nothing. The new operator positions bind no more tightly than a postfix operator, and a primary expression binds as tightly as one, so a pair around a primary expression groups nothing there either; a pair around other content keeps the grouping it has today. Three shapes in the new positions change meaning without their pair, and the rule names only parentheses that change neither meaning nor parsing, so those pairs stay (RH3002-013, RH3002-014, RH3002-015).

## Visible output changes

"Before" is the output on `main`, observed with `scripts/apply-fix.sh --diagnostics-only RH3002` at 6a445dd and, for the `with (` element, the `select` and `group` names, and the nested pairs, at 6bbedfe, where the analyzer equals `main`: none of the inputs below is reported, apart from the pairs each section names, which keep being reported unless it says otherwise. "After" marks what is reported; every reported pair gets the code fix, which gives the code shown below it.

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
        var j = from x in xs join y in (ys) on (x) equals (y) group (x + a) by (x % 2);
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
        var j = from x in xs join y in ys on x equals y group x + a by x % 2;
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

### RH3002 — a collection-expression element that starts with `with (` (RH3002-013)

Input, with a method named `with` in scope:

```csharp
using System.Collections.Generic;

class C
{
    static int with(int x) => x;

    void M(bool c)
    {
        List<int> a = [(with(5))];
        List<string> b = [(with(5)).ToString()];
        List<int> d = [(with(5)) + 1];
        List<int> e = [1 + (with(5))];
        List<string> f = [(c).ToString()];
        List<string> g = [((with(5)).ToString())];
        List<int> i = [(\u0077ith(5))];
        List<int> j = [(@with(5))];
        List<string> k = [(@with(5)).ToString()];
        List<string> l = [(\u0077ith(5)).ToString()];
    }
}
```

Before: `(with(5))` in `e`, `(c)`, the inner pair of `g`, and the pairs of `k` and `l` are reported; the pairs of `a`, `b`, `d`, `i`, and `j` and the outer pair of `g` stay.

After: the same, and the pairs of `i` and `j` are reported, newly decided positions whose content starts with a name written with a Unicode escape or with `@`, which the parser does not read as the keyword. The fix gives `[1 + with(5)]`, `[c.ToString()]`, `[(with(5).ToString())]`, `[\u0077ith(5)]`, `[@with(5)]`, `[@with(5).ToString()]`, and `[\u0077ith(5).ToString()]`. The pairs of `b` and `d`, which RH3002-002 as written on `main` asked to report, stay as the code on `main` keeps them.

In a statement nested so deeply that the analyzer cannot read it again without a pair — one of thousands of binary operators, such as `var s = F([(with(5)).ToString(), (with(5)) + 1]) + a + a + …` with 100 000 terms — `main` reports the pairs of `b` and `d`, and the outer pair of `[((with(5))).ToString()]`, although removing them changes what the element means or breaks the parse. They now stay, as at every other depth (*A statement too deep to read again*).

### RH3002 — a pair around a receiver or an operand at the start of an element (RH3002-013)

Input:

```csharp
using System.Collections.Generic;

class C
{
    static int with(int x) => x;

    void M(int a)
    {
        List<int> t1 = [((..a).ToString()).Length];
        List<int> t2 = [((with(5) + 1).ToString()).Length];
        List<string> t3 = [((..a).ToString()) + "x"];
    }
}
```

Before: the outer pair of each element is reported (RH3002-002), at every depth, and the fix gives `[(..a).ToString().Length]`, `[(with(5) + 1).ToString().Length]`, and `[(..a).ToString() + "x"]`, with the same meaning.

After: none is reported. The content of each outer pair, read past the pair it starts with, starts with `..` or `with (`, so RH3002-013 keeps the outer pair, although the inner pair stays and removing the outer one would change nothing (*A collection-expression element that would start with `with (`*). The maintainer chose this output (*A pair around a receiver or an operand at the start of an element*, batch 3).

### RH3002 — a query in front of `into` (RH3002-014)

Input:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool c, IEnumerable<int> e, Func<int, IEnumerable<int>> f)
    {
        var q1 = from a in xs select (from b in ys select b) into g select g.Count();
        var q2 = from a in xs group a by (from b in ys select b) into g select g.Key;
        var q3 = from a in xs select (c ? xs : from b in ys select b) into g select g.Count();
        var q4 = from a in xs select ((from b in ys select b)) into g select g.Count();
        var q5 = from a in xs select (e = from b in ys select b) into g select g.Count();
        var q6 = from a in xs select (f = y => from b in ys select b) into g select g;
        var q7 = from a in xs select (c ? xs : (from b in ys select b)) into g select g.Count();
        var q8 = from a in xs select (e ?? (from b in ys select b)) into g select g.Count();
        var q9 = from a in xs select (e = (from b in ys select b)) into g select g.Count();
        var r1 = from a in xs select (a + 1) into g select g;
        var r2 = from a in xs select (c ? xs : ys) into g select g.Count();
        var r3 = from a in xs select (from b in ys select b);
        var r4 = from a in xs select (xs.Concat(from b in ys select b)) into g select g.Count();
    }
}
```

Before: only the inner pairs of `q4` and `q9` are reported (RH3002-001).

After: the pairs of `q1`, `q2`, `q3`, `q5`, `q6`, `q7`, and `q8` and the outer pairs of `q4` and `q9` stay; the inner pairs of `q4` and `q9` and the pairs of `r1`, `r2`, `r3`, and `r4` are reported, and the fix gives:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool c, IEnumerable<int> e, Func<int, IEnumerable<int>> f)
    {
        var q1 = from a in xs select (from b in ys select b) into g select g.Count();
        var q2 = from a in xs group a by (from b in ys select b) into g select g.Key;
        var q3 = from a in xs select (c ? xs : from b in ys select b) into g select g.Count();
        var q4 = from a in xs select (from b in ys select b) into g select g.Count();
        var q5 = from a in xs select (e = from b in ys select b) into g select g.Count();
        var q6 = from a in xs select (f = y => from b in ys select b) into g select g;
        var q7 = from a in xs select (c ? xs : (from b in ys select b)) into g select g.Count();
        var q8 = from a in xs select (e ?? (from b in ys select b)) into g select g.Count();
        var q9 = from a in xs select (e = from b in ys select b) into g select g.Count();
        var r1 = from a in xs select a + 1 into g select g;
        var r2 = from a in xs select c ? xs : ys into g select g.Count();
        var r3 = from a in xs select from b in ys select b;
        var r4 = from a in xs select xs.Concat(from b in ys select b) into g select g.Count();
    }
}
```

### RH3002 — a simple name in `select` or the grouped element of `group` (RH3002-015, batch 2)

Input:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int y)
    {
        var a = from x in xs where x > 0 select (x);
        var b = from x in xs group (x) by x % 2;
        var c = from x in xs select (x);
        var d = from x in xs select (y);
        var e = from x in xs where x > 0 select ((x));
        var f = from x in xs where x > 0 select (x + 1);
        var g = from x in xs group (x + 1) by (x);
    }
}
```

Before: only the inner pair of `e` is reported (RH3002-001).

After: the pairs of `a`, `b`, `c`, and `d` and the outer pair of `e` stay; the inner pair of `e`, the pair of `f`, and both pairs of `g` are reported, and the fix gives:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int y)
    {
        var a = from x in xs where x > 0 select (x);
        var b = from x in xs group (x) by x % 2;
        var c = from x in xs select (x);
        var d = from x in xs select (y);
        var e = from x in xs where x > 0 select (x);
        var f = from x in xs where x > 0 select x + 1;
        var g = from x in xs group x + 1 by x;
    }
}
```

### RH3002 — nested pairs in the new operator and query positions (RH3002-002, RH3002-004, RH3002-006)

Input:

```csharp
using System.Linq;

class C
{
    C _t;
    R _v;
    string? _s;
    int[] _seq;
    int _i;

    void M()
    {
        var w = ((_t)._v) with { P = 1 };
        var n = ((_t)._s)!.Length;
        var m = ((this._s))!.Length;
        var q = from x in ((_seq)) select x;
        var s = ((_i)) switch { 1 => 1, _ => 2 };
    }
}

record R
{
    public int P { get; init; }
}
```

Before: the inner pairs of `m`, `q`, and `s` are reported (RH3002-001), and the fix gives `(this._s)!.Length`, `from x in (_seq) select x`, and `(_i) switch`; the pairs of `w` and `n` are not reported.

After: both pairs of `m`, `q`, and `s` and the outer pairs of `w` and `n` are reported. The inner pairs of `w` and `n` stay in that pass, because removing them would leave the cast `(_t._v) with` (RH3002-004); once the outer pair is gone, each is a receiver and is reported in the next pass, so Fix All takes two iterations. The fixes give:

```csharp
using System.Linq;

class C
{
    C _t;
    R _v;
    string? _s;
    int[] _seq;
    int _i;

    void M()
    {
        var w = _t._v with { P = 1 };
        var n = _t._s!.Length;
        var m = this._s!.Length;
        var q = from x in _seq select x;
        var s = _i switch { 1 => 1, _ => 2 };
    }
}

record R
{
    public int P { get; init; }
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

### A simple name in `select` or the grouped element of `group` (maintainer, batch 2; RH3002-015)

The maintainer answered the question about the range variable alone in `select` or `group` as recommended: a pair around a simple name as the expression of `select`, or around the grouped element of `group`, stays unreported — also with no clause in front, and for any other simple name — while `select (x.Name)`, `select (x + 1)`, and `group (x.Name) by` are reported, and so is the key after `by`. The list is complete. Without the pair, the compiler drops the `Select` call behind another clause and calls `GroupBy(k)` instead of `GroupBy(k, x => x)`; with a query source that has query methods of its own, the code then calls other methods or does not compile (CS1936, CS1501, `scripts/compile-fixture.sh`). The rule is drawn by the content alone, because telling the range variable behind another clause apart from every other name would take modelling the compiler's translation.

### A pair around a receiver or an operand at the start of an element (maintainer, batch 3; RH3002-013)

The maintainer answered the question about an outer pair around a receiver or an operand at the start of a collection-expression element, whose content starts with a pair that itself starts with `..` or `with (`, as recommended: the outer pairs of `[((..a).ToString()).Length]`, `[((with(5) + 1).ToString()).Length]`, and `[((..a).ToString()) + "x"]` are kept, at every depth, although `main` reports them. RH3002-013 reads the content past every pair it starts with, so its decision rests on the tokens of the content alone and is the same at every depth; reading past only the pairs the fix removes would make it depend on each inner pair's own decision. A content whose leading pairs do not lead to `..` or `with (` is decided as before: the outer pair of `[((a).ToString()).Length]` stays reported (RH3002-002).

### A collection-expression element that would start with `with (` (RH3002-013)

The parser reads a collection-expression element that starts with `with (` as a `with` element, at every language version (before C# 15 it reports the feature as unavailable, `scripts/compile-fixture.sh --lang-version 12`), so `[(with(5))]` holds the value of a method named `with` and `[with(5)]` is an empty collection created with the argument `5`. The answer to question 1 keeps `[(..a)]` because the element changes meaning without its pair, and that reason gives one output here: the pair stays. RH3002-013 is drawn by this cause — the `(` of the pair is the element's first token, and the content starts with `..` or with `with (` — so it covers the element itself and a receiver or an operand at its start, `[(with(5)).ToString()]` and `[(with(5)) + 1]`. Those two are existing receiver and operand positions that RH3002-002 as written on `main` asked to report, while the code keeps them, because their removal changes the parse; the requirement closes that gap with the code's output.

The parser reads the `with` element only where `with` is written exactly so: `[\u0077ith(5)]` and `[@with(5)]` are invocations of the method (`scripts/compile-fixture.sh`, on fixtures whose bytes were checked to hold the escape: `int[] a = [\u0077ith(5)];`, `int[] a = [@with(5)];`, and `string[] a = [\u0077ith(5).ToString()];` compile, at the newest language version and at C# 12, while `int[] a = [with(5)];` gives CS9355). The requirement follows the parser and compares the identifier's written text, so `[(\u0077ith(5))]` and `[(@with(5))]` are reported, and so are the receivers `(\u0077ith(5))` and `(@with(5))` at the start of an element, as on `main`.

The fix removes the pairs it reports together, so the content is read past every pair it starts with: in `[((with(5)).ToString())]` the inner pair is a receiver around an invocation and is reported, and only the outer pair is left to keep the element from starting with `with (`. Reading past only the pairs the fix removes would make RH3002-013 depend on the decision of every inner pair, which itself depends on other requirements; reading past every pair keeps the decision to the tokens of the content, so it is the same at every depth. It also keeps an outer pair whose inner pair stays, such as `[((..a) + b)]` and the receivers and operands of *A pair around a receiver or an operand at the start of an element*, which `main` reports; that shape stacks two pairs at the start of an element, so the requirement keeps the outer pair rather than modelling which inner pairs the fix removes.

### How far a query in front of `into` reaches (RH3002-014)

RH3002-014 first followed the content as RH3002-005 does, which stops at a conditional expression and an assignment and does not enter a lambda, so its text did not give its own example `select (c ? xs : from b in ys select b) into g`, and later listed the constructs a query can end — the right operand of a binary operator, the false branch of a conditional, the right side of an assignment, the expression body of a lambda — which missed others, such as a prefix `-` and the right operand of a range. It is now drawn by its cause: a query expression ends at the last token of the content or at a token reached by reading past the pairs the content ends with, whatever construct holds the query. Every token reached is checked, the content's own last token first, because a query may itself end with a pair: in `select (from b in ys select (b + 1)) into g` the query ends at the `)` of `(b + 1)`, so the outer pair stays and `(b + 1)` is reported as the expression of a `select` clause, a position `main` does not report; comparing only the token past every pair, `1`, would report the outer pair, and the fix would let the inner query take in the `into`. Without the pair, each such content compiles with the continuation in another place or does not compile (CS0411 for the assignment, `scripts/compile-fixture.sh`). The fix removes the pairs it reports together, and a pair at the end of the content may be one of them, as the right side of `select (e = (from b in ys select b)) into g` is, so the content is read past every pair it ends with, as RH3002-013 reads past every pair an element starts with. That also keeps an outer pair whose inner pair stays, such as `select (c ? xs : (from b in ys select b)) into g` and `select (a + (from b in ys select b)) into g`; `main` does not report these either. A query that the `)` of an argument list, a `]`, or a `}` closes ends there, so `select (xs.Concat(from b in ys select b)) into g` is reported.

### Nested pairs around a member access in front of `with` and `!`

`((_t)._v) with { P = 1 }` and `((_t)._s)!.Length` are decided by answers 5 and 6 and the unchanged RH3002-004: the inner pair keeps the parser from reading the cast `(_t._v) with`, so it stays and the outer pair is reported; once the outer pair is gone, the inner pair is a receiver and is reported in the next pass. The result is listed under *Visible output changes* with the other nested pairs whose output changes, and RH3002-002 gains it as an example.

### A query in front of `into` (RH3002-014)

The answer to question 1 reports a query clause's pair around any content and keeps `[(..a)]` because the element changes meaning without its pair. The same reason gives one output for `select (from b in ys select b) into g`: without the pair, the inner query takes in `into g …`, and the code compiles with another meaning (`scripts/compile-fixture.sh`), so the pair stays. RH3002 names parentheses that change neither meaning nor parsing, as RH3002-005 keeps the pair in front of an assignment operator for the same cause. Only `into` can continue a query that ends in a `select` or `group` clause, so the exception is drawn by that token: a pair in front of any other clause keyword, or a query that no `into` follows, is reported. Nothing changes from `main` for these pairs, which are not reported there.

### A `using` resource that starts like a declaration (RH3002-004)

The resource of a `using` statement is a new whole-expression position, and the declaration reading of RH3002-004 decides it from the same token shape as at the start of a statement: a name, any number of `*` tokens, and an identifier. In a resource, the parser reads a local declaration of a type that starts with a name only when an `=` follows the identifier, so `using (a * b)`, `using (a.b * b)`, `using (a * b.b)`, and `using (a < b > c)` compile as expressions when a user-defined `*`, `<`, or `>` returns a disposable (`scripts/compile-fixture.sh`). That is a rare input class (`sdd/policy.md`, *Code-fix coverage*), so RH3002-004 now states that the pair whose `(` is the first token of such a resource stays, whatever follows the identifier, instead of the check modelling the parser's lookahead for the `=`. The output equals `main`, where a pair whose `(` is the first token of a resource is not reported; a pair further inside, such as `(b)` in `using (a * (b))`, is reported there and here.

### A statement too deep to read again (RH3002-013, RH3002-014)

Where the code around a pair is nested more deeply than the analyzer's stack allows, as in a statement of thousands of binary operators, the analyzer cannot read the code again without the pair. RH3002-013 and RH3002-014 are read from the tokens of the content alone — the first token past the pairs the content starts with, and the tokens from its last token past the pairs it ends with — so they give the same answer at that depth as at any other. Every other pair in these two positions is decided by the requirement of its position, as at any other depth.

The outputs against `main`, observed with `scripts/apply-fix.sh --diagnostics-only RH3002` on `main` 268afcf for a statement of 100 000 terms and for one of 2:

- A pair `main` reports at both depths, such as `(a)` in `[(a).ToString()]` and `[(a) + b]`, `(@with(5))` in `[(@with(5)).ToString()]`, `(\u0077ith(5))` in `[(\u0077ith(5)).ToString()]` and `[(\u0077ith(5)) + 1]`, or `(p)` in `select a + (p) into g`, `select -(p) into g`, and `join … equals b + (q) into g`, is reported at every depth, except the outer receivers and operands of *A pair around a receiver or an operand at the start of an element*, which now stay at every depth.
- A pair in a position new in this change, such as `[(a)]`, `[(@with(5))]`, `[(\u0077ith(5))]`, `select (p + 1) into g`, or `(p)` in `select a..(p) into g`, is reported at every depth, as listed in the sections above.
- A pair the two requirements keep stays at every depth, such as `[(with(5))]`, the outer pair of `[((with(5)).ToString())]`, and `select (-from q in ys select q) into g` with a user-defined `-`. On `main` it is not reported either, except a receiver or an operand at the start of an element whose content starts with `with (`, which `main` keeps in a statement of ordinary depth and reports in a deep one (the section on `with (` elements above). Removing it changes what the element means or breaks the parse, so that difference from `main` is the fix of a defect, not a choice.

### Three requirements for the three exceptions

`[(..a)]` and `[(with(5))]`, the query in front of `into`, and a simple name in `select` or `group` are requirements of their own, RH3002-013, RH3002-014, and RH3002-015, rather than readings added to RH3002-004: each has its own cause — an element kind of a collection expression, a query continuation, a query translation — while RH3002-004 decides casts, declarations, member initializers, and generic names, whose causes its own text states.

### One list per requirement

The new whole-expression positions are written into RH3002-001 and the new operator positions into RH3002-002, as the earlier change did, so each list of positions keeps one reason and RH3002-002 keeps one list of contents.

### The rule page stays

The rule page describes RH3002 as removing "parentheses that do not change meaning", which covers the new positions, so what a user reads about what is reported and how to fix it does not change.

## Alternatives considered

- **Question 1, B — only around a primary expression in the delimited positions** — rejected by the maintainer's answer: these positions are delimited on both sides like `return (a + b);`, which RH3002-001 reports around any content.
- **Question 1, C, and questions 2 to 5, B — leave the positions unreported** — rejected by the maintainer's answers.
- **Question 6, A — leave the postfix operand unreported, as the issue proposed** — rejected by the maintainer's answer: `++(a)` is reported and `(a)++` would read as a gap.
- **Report `[(..a)]` or the query in front of `into` and withhold the fix** — rejected: the diagnostic would ask for a removal that changes the code.
- **Batch 2, A — report a simple name in `select` and `group` as any other content** — rejected by the maintainer's answer: with a query source of its own, the fixed code calls other methods or does not compile.
- **A `with` element as another reading of RH3002-004** — rejected: RH3002-013 already holds the cause, an element kind that the element's first tokens decide.
- **A `with (` rule only at C# 15 and later** — rejected: the parser reads the `with` element at every language version.
- **RH3002-014 following the content as RH3002-005 does** — rejected: it contradicts the requirement's own example, and RH3002-005's terminal kinds answer another question, which operator an assignment would join.
- **In a statement too deep to read again, keep every pair at the start of an element or in front of `into`, whatever its content** — rejected: it hides receivers and operands that `main` reports, such as `(a)` in `[(a).ToString()]` and `(p)` in `select a + (p) into g`.
- **In a statement too deep to read again, keep every pair, in every position** — rejected: it changes outputs that `main` reports in deep statements of any shape.
- **RH3002-013 and RH3002-014 decided by the analyzer reading the code again without the pairs, with a syntactic stand-in where the statement is too deep** — rejected: the stand-in listed the constructs and spellings the re-reading covers and missed some, so a deep statement and a shallow one gave different outputs; the two requirements are now syntactic at every depth.
- **Reading past only the pairs at the start or end of the content that are reported themselves** — rejected: the decision would depend on the decision of every inner pair, and through it on the other requirements, while the wider reading keeps only outer pairs in shapes that stack two pairs at the start of an element or the end of a query.
- **`with` by the identifier's value, so that an escaped spelling such as `\u0077ith` counts as the keyword** — rejected: the parser reads `[\u0077ith(5)]` as an invocation, so the requirement would keep pairs `main` reports and whose removal changes nothing, such as `(\u0077ith(5))` in `[(\u0077ith(5)).ToString()]`.
