Role: spec author
Commit: 6a445dd
Verdict: shape question

The issue's "Done when" leaves each group of positions to the maintainer, and the answers decide which requirements the draft adds and which content check each position uses. So this handover carries only the shape questions and the facts behind them. The full draft (change doc, spec diff, IDs) follows once they are answered. My prompt carried no intended fix or verdict.

## Changed requirements

_None yet_ (shape question).

## Examples for the tests

_None yet._

## Examples checked

- Today's output: `scripts/apply-fix.sh --diagnostics-only RH3002` at 6a445dd on two fixtures (`/tmp/sa2076/today`) that hold every position below: `using ((d))`, `checked((a))`, `unchecked((a + b))`, every query clause (`from … in`, `let`, `where`, `orderby`, `select`, `join … in … on … equals`, `group … by`), `[(a), b]`, `[.. (xs)]`, `new int[(a)]`, `new int[(a), (b)]`, `stackalloc int[(a)]`, `new { V = (a) }`, `goto case (2)`, `&(a)`, `*(p)`, `arr[^(a)]`, `arr[(a)..(a)]`, `arr[..(a)]`, `arr[(1)..(2)]`, `(c()) ? 1 : 2`, `(true) ? 1 : 2`, `(a) switch {…}`, `(r.Get()) with { }`, `(r!) with { }`, `(new R()) with { }`, and `(a)++`. Result: none of them is reported. The one diagnostic in the fixtures is `new D { P = (a) }`, which RH3002-001 already reports as a side of an assignment. Every fixture compiles (`scripts/compile-fixture.sh`); the unsafe method fails only with CS0227, because the fixture is not compiled with `/unsafe`.
- `(r) with { }` and `(r.Inner) with { }` do not compile (CS0118, CS1002), because the parser reads the pair as a cast of the identifier `with`. So in compiling code, a pair in front of `with` never holds a name or a member access. Checked with `scripts/compile-fixture.sh`.
- The code after the removals compiles (`/tmp/sa2076/after`, `/tmp/sa2076/q`): `c ? [1] : [2]`, `arr[1..2]`, `new R() with { }`, `r.Get() with { }`, `[.. c ? xs : ys]`, `a switch {…}`, and every query clause with an unparenthesized conditional, nested query, or assignment as its expression (`from x in c ? xs : ys select x`, `from x in from y in ys select y select x`, `select a = x`, …).
- One removal changes the meaning: `Range[] rs = [(..a)];` compiles, and `[..a]` turns the element into a spread (CS9212). Any answer that reports collection-expression elements has to keep that pair (question 1).
- `(s)!.Length` does not compile (CS0118, CS1525): the pair is read as a cast. `(a)++`, `(xs[0])--`, and `(Get())!.Length` compile, and of these four lines only `++(a)` is reported today (`/tmp/sa2076/qs/Q6.cs`). The inputs of questions 2, 4, and 5 compile and are not reported (`/tmp/sa2076/qs`).
- `new { (d.P) }` does not compile (CS0746). So in compiling code, the only anonymous-object member that can hold a pair is a named one, `new { V = (a) }`.

## Output questions

All six questions share one input class, unreported today. Wherever an option reports a pair, the existing code fix removes it (RH3002-008), and RH3002-003 to RH3002-006 and RH3002-009 to RH3002-012 keep applying unchanged. Below, "primary content" means the contents RH3002-002 accepts around a receiver or an operand: a name, a generic name, a literal, `this`, `base`, an invocation, a member access, an element access, an object creation, an anonymous object creation, an interpolated string, a `typeof`, `default`, `sizeof`, `checked`, or `unchecked` expression, or a pair that is not reported itself.

**1 · RH3002 · Statement must not use unnecessary parentheses — delimited positions**

The issue's six positions, plus their direct siblings: the operand of a spread `..` in a collection expression, a `stackalloc` array size, every size of a multi-dimensional array, and `goto case`, which the spec's coverage sentence names next to them. `await using` is the same statement as `using`. The list is complete; every other position stays unspecified.

Input:
```csharp
using System;
using System.Linq;

class C
{
    void M(IDisposable d, int a, int b, int[] xs, int[] ys, bool c)
    {
        using ((d))
        {
        }

        var k = checked((a + b));
        var q = from x in (xs) let y = (x) where (c) orderby (x) select (x + 1);
        int[] e = [(a), (a + b), .. (xs)];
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

Before (`main`): not reported.

After, A (recommended): every pair above is reported, around any content, as in the positions RH3002-001 already names. The fix gives:
```csharp
        using (d)
        {
        }

        var k = checked(a + b);
        var q = from x in xs let y = x where c orderby x select x + 1;
        int[] e = [a, a + b, .. xs];
        var n = new int[a, b];
        Span<int> s = stackalloc int[a];
        var o = new { V = a + b };
        ...
                goto case 2;
```

After, B: reported only around primary content, as for a receiver or an operand. `(a + b)` in `checked`, in `select`, in the collection expression, and in the anonymous member stays; the other pairs are removed as in A.

After, C: not reported, as today.

Both sides of the boundary, under A and B:
```csharp
Range[] r = [(..a)];   // stays: without the pair, the element becomes a spread
int[] f = { (a) };     // stays: an initializer element, already decided unreported
```

Why A: in each of these positions the code on both sides already delimits the expression, the same reason RH3002-001 reports `return (a + b);` and `if ((c))`. The maintainer already asked for that list to read without gaps (`do … while ((c))` next to `while ((c))`).

**2 · RH3002 · Statement must not use unnecessary parentheses — the condition of `?:`**

Input:
```csharp
class C
{
    bool F() => true;

    void M(bool c, int a)
    {
        var x = (c) ? 1 : 2;
        var y = (F()) ? 1 : 2;
        int[] z = (c) ? [1] : [2];
        var w = (a > 0) ? 1 : 2;
    }
}
```

Before (`main`): not reported.

After, A (recommended): reported around primary content only.
```csharp
        var x = c ? 1 : 2;
        var y = F() ? 1 : 2;
        int[] z = c ? [1] : [2];
        var w = (a > 0) ? 1 : 2;
```

After, B: not reported, as today.

Why A: a primary expression binds as tightly as anything next to it, so the pair around it groups nothing. `(a > 0) ? …` keeps the pair that many people write to mark the condition.

**3 · RH3002 · Statement must not use unnecessary parentheses — the operand of a prefix `&`, `*`, or `^`**

Input:
```csharp
class C
{
    unsafe void M(int a, int* p, int[] arr)
    {
        int* q = &(a);
        int v = *(p);
        var i = arr[^(a)];
        var j = arr[^(a + 1)];
    }
}
```

Before (`main`): not reported.

After, A (recommended): reported around primary content, as for the prefix `!`, `-`, `+`, `~`, `++`, and `--`.
```csharp
        int* q = &a;
        int v = *p;
        var i = arr[^a];
        var j = arr[^(a + 1)];
```

After, B: not reported, as today.

Why A: these are prefix operators like the six RH3002 already checks, so `^(a)` reads as redundant as `-(a)`.

**4 · RH3002 · Statement must not use unnecessary parentheses — the operands of a range**

Input:
```csharp
class C
{
    void M(int a, int b, int[] arr)
    {
        var r1 = arr[(a)..(b)];
        var r2 = arr[..(b)];
        var r3 = arr[(1)..(2)];
        var r4 = arr[(a + 1)..(b)];
    }
}
```

Before (`main`): not reported.

After, A (recommended): either operand is reported around primary content.
```csharp
        var r1 = arr[a..b];
        var r2 = arr[..b];
        var r3 = arr[1..2];
        var r4 = arr[(a + 1)..b];
```

After, B: not reported, as today.

Why A: a range operand is an operand like either side of a binary operator. `arr[1..2]` compiles as written.

**5 · RH3002 · Statement must not use unnecessary parentheses — the expression in front of `switch` and `with`**

Input:
```csharp
class C
{
    R Get() => new R();

    void M(int a, int b, R r)
    {
        var s1 = (a) switch { 1 => 1, _ => 2 };
        var s2 = (a + b) switch { 1 => 1, _ => 2 };
        var w1 = (Get()) with { };
        var w2 = (new R()) with { };
        var w3 = (r!) with { };
    }
}

record R;
```

Before (`main`): not reported.

After, A (recommended): reported around primary content.
```csharp
        var s1 = a switch { 1 => 1, _ => 2 };
        var s2 = (a + b) switch { 1 => 1, _ => 2 };
        var w1 = Get() with { };
        var w2 = new R() with { };
        var w3 = (r!) with { };
```

After, B: not reported, as today.

In front of `with`, a pair around a name or a member access does not occur in compiling code, because `(r) with { }` is read as a cast. `(r!)` holds a postfix `!`, a content RH3002-002 never accepts.

Why A: `switch` and `with` bind as tightly as a postfix operator, so a primary expression in front of them needs no pair, and `(a + b)` keeps the one it does need.

**6 · RH3002 · Statement must not use unnecessary parentheses — the operand of a postfix `++`, `--`, or `!`**

The issue proposes leaving this position unreported. It names the position, so the run has to decide it.

Input:
```csharp
class C
{
    string? Get() => "";

    void M(int a, int[] xs)
    {
        (a)++;
        (xs[0])--;
        var n = (Get())!.Length;
        ++(a);
    }
}
```

Before (`main`): `++(a)` is reported (RH3002-002); the other three are not.

After, A: not reported, as today. `++(a)` stays reported, `(a)++` stays unreported.

In front of a postfix `!`, a pair around a name or a member access does not occur in compiling code, because `(s)!` is read as a cast of `!`.

After, B (recommended): reported around primary content, like the prefix operand.
```csharp
        a++;
        xs[0]--;
        var n = Get()!.Length;
        ++a;
```

Why B: `(a)++` is the same redundant pair as `++(a)`. The issue gives "like the receivers' postfix rule" as its reason, but that rule keeps a pair that holds a postfix operator (`(a++).ToString()`), not a pair that is the postfix operator's operand.

## Internal choices

- Siblings for question 1: I put the spread operand, the `stackalloc` size, the multi-dimensional sizes, and `goto case` into question 1 rather than leaving them unspecified, because each one is the same construct as a position the issue names. The alternative is to ask only for the issue's six positions and keep the coverage sentence naming the siblings. The value of a `case` label is not added; it stays unspecified.
- The draft will extend RH3002-001 (delimited positions) and RH3002-002 (operator positions) and narrow their coverage sentences, rather than adding new requirements. That way one list of positions and one content check keep one reason each, which is the choice the earlier change doc `rh3002-rh3003-named-constructs.md` made for operands. The `[(..a)]` exception will get its own requirement, because its reason is its own (the change from range to spread). This is my recommendation, to be confirmed in the draft.

## Follow-up candidates

_None._
