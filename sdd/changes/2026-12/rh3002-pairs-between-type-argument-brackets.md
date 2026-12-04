# RH3002 keeps every pair between a `<` and a `>` that could bracket a type argument list

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH3002-004 |
| Depends on | [RH3002 and RH3003 report the constructs they name](rh3002-rh3003-named-constructs.md) |

## What

RH3002-004 keeps, without reading the code after the removals, the operand pairs of a `<` that stands in front of a `>` of the same span when the token behind that `>` is `(`, `[`, `&`, or `^`. That set grows: every parenthesized expression whose `(` stands between such a `<` and such a `>` is not reported either, wherever it stands there — as an argument, a tuple element, or a receiver of its own, or inside another construct between the operators, such as a tuple or an argument list.

A pair inside another pair the paragraph applies to is not kept by it and is decided by the other requirements, as RH3002-004 already said for a pair inside an operand pair: the outer pair stays, so the inner one can go.

Unchanged: the span of the operators, the tokens that may follow the `>`, the first paragraph of RH3002-004, the left operand of the `<`, the pairs in front of the `<` and behind the `>`, and the decision again on the code the fixes leave. The code fix does not change (RH3002-008, RH3002-009). The rule page does not change (*Decisions*).

## Why

Issue thoenissen/Reihitsu#2075 found that Fix All writes a generic invocation from pairs that each can go alone. In `F(a < b, (x).Length, (z).Length, c > (d + 1))`, removing `(x)` or `(z)` alone keeps the reading, because the other receiver is no type; removing both turns the arguments into `a<b, x.Length, z.Length, c>(d + 1)`, which does not compile. RH3002-004 already refuses this class for the operand pairs next to the `<` and the `>`, by its cause; the pairs between the operators are the same cause in other positions. The same holds for pairs inside a construct between them: in `G(a < b, ((a), (b)), c > (d + 1))`, both element pairs are reported on `main`, and Fix All writes the tuple type `(a, b)` into a type argument list.

Telling which pairs between the operators could end up in a type would take reading the code after every combination of removals. Shapes with a `<` and a later `>` of one span, with `(`, `[`, `&`, or `^` behind the `>`, are seldom written (`sdd/policy.md`, *Special cases do not grow the source*), so every pair between them stays.

## Visible output changes

"Before" is the output on `main` at 56f1fcd, observed by running the analyzer pass by pass and removing every reported pair in one rewrite, as Fix All does, and with `scripts/apply-fix.sh RH3002`, which applies one fix at a time. Every reported pair gets the code fix.

### Receivers in middle arguments (the issue's input)

Input:

```csharp
class C
{
    void F(bool a, int x, int z, bool c)
    {
    }

    void M(int a, int b, string x, string z, int c, int d)
    {
        F(a < b, (x).Length, (z).Length, c > (d + 1));
    }
}
```

The issue's own input declares `a` and `b` as `bool`, which makes `a < b` fail with CS0019; the input above uses `int`.

Before: `(x)` and `(z)` are reported in one pass. Fix All writes

```csharp
        F(a < b, x.Length, z.Length, c > (d + 1));
```

which does not compile (CS0307, CS0118). One fix at a time removes `(x)`, after which `(z)` is no longer reported.

After: neither pair is reported; the input stays as it is.

### A name as the middle argument (the issue's `(C)` case)

Input:

```csharp
public class Test
{
    private int G;
    private int A;
    private int B;
    private int C;

    private void M3(bool x, int c, bool y)
    {
    }

    public void Run()
    {
        M3((G < A), (C), (B > (7)));
    }
}
```

Before: the first pass reports `(G < A)`, `(C)`, and `(7)`, and Fix All writes `M3(G < A, C, (B > 7));`; the second pass reports `(B > 7)`, and the fixes end in

```csharp
        M3(G < A, C, B > 7);
```

After: the first pass reports `(G < A)` and `(7)`, and Fix All writes `M3(G < A, (C), (B > 7));`; with `7` behind the `>`, the paragraph no longer applies, the second pass reports `(C)` and `(B > 7)`, and the fixes end in the same code:

```csharp
        M3(G < A, C, B > 7);
```

The diagnostic on `(C)` moves from the first pass to the second; the fixed code does not change.

### A literal and a member access as the middle argument

Input — `Test` as above, with a field `private Test _t;`:

```csharp
        M3((G < A), (1), (B > (7)));
        M3((G < A), ((_t).B), (B > (7)));
```

Before: the first pass reports `(G < A)`, `(1)`, `(B > (7))`, and `(7)` on the first line, and `(G < A)`, `((_t).B)`, `(_t)`, and `(7)` on the second.

After: the first pass reports `(G < A)` and `(7)` on the first line, and `(G < A)`, `(_t)`, and `(7)` on the second; `(1)`, `(B > (7))`, and `((_t).B)` stand between the operators. `(_t)` stands inside `((_t).B)`, to which the paragraph applies, so RH3002-002 still reports it. After `M3(G < A, (1), (B > 7));` and `M3(G < A, (_t.B), (B > 7));`, the second pass reports `(1)`, `(_t.B)`, and both `(B > 7)`. The fixes end, before and after, in

```csharp
        M3(G < A, 1, B > 7);
        M3(G < A, _t.B, B > 7);
```

### Pairs inside a tuple or an argument list between the operators

Input:

```csharp
class C
{
    int a;
    int b;
    int c;
    int d;

    int K(int x) => x;

    void G(bool w, (int, int) t, bool z)
    {
    }

    void H(bool w, int x, bool z)
    {
    }

    void M()
    {
        G(a < b, ((a), (b)), c > (d + 1));
        H(a < b, K((a)), c > (d + 1));
    }
}
```

Before: `(a)` and `(b)` in the tuple are reported in one pass, and Fix All writes `G(a < b, (a, b), c > (d + 1));`, which does not compile (CS0307, CS0246); one fix at a time writes `G(a < b, (a, (b)), c > (d + 1));` and stops. `(a)` in `K((a))` is reported, and the fix writes `H(a < b, K(a), c > (d + 1));`, which compiles.

After: no pair is reported; the input stays as it is. `K(a)` could never be part of a type, but the rule does not read what lies between the operators.

### A pair that stays for good when nothing behind the `>` releases it

Input — `Test` from the `(C)` case:

```csharp
        M3((G < A), (C), (B > (A + 1)));
```

Before: `(G < A)` and `(C)` are reported, and the fix writes

```csharp
        M3(G < A, C, (B > (A + 1)));
```

After: only `(G < A)` is reported. `(A + 1)` is never reported (RH3002-002), so `(` stays behind the `>` and `(C)` stays:

```csharp
        M3(G < A, (C), (B > (A + 1)));
```

### Rule page

None. `documentation/rules/RH3002.md` does not change (*Decisions*).

## Decisions

### Every pair between the operators, by its cause

The paragraph keeps a pair by where its `(` stands — between a `<` and a `>` of the span the paragraph already defines — not by the pair's position kind or content. A receiver, a whole argument, a tuple element, and a pair inside a tuple or an argument list are all kept: the issue's receivers and the tuple elements are the members that make Fix All write code that does not compile, and a list of position kinds would leave the next one open, as the earlier lists of argument kinds did (*The span of a `<` and a `>` stated by tokens* in the change doc this one depends on). The check reads only token positions the paragraph already computes.

### A pair inside a kept pair is decided by the other requirements

A pair the paragraph keeps stays between the operators, and a single parenthesized expression is no type, so a pair inside it can go without changing the reading. RH3002-004 already said this for a pair inside an operand pair ("still reported under RH3002-001"); it now holds for every pair the paragraph keeps, with RH3002-002 deciding a receiver inside it, as in `((_t).B)`. On `main`, `(s)` in `H(a < b, ((s).Length), c > (d + 1))` is reported and the outer pair is not; that stays so.

### The rule page stays

The rule page describes RH3002 as removing parentheses that do not change meaning; that a pair between a `<` and a `>` is kept narrows the report in a corner case and changes nothing a user reads about what is reported or how to fix it.

## Alternatives considered

- **Only the receiver pairs of the issue** — rejected: the element pairs of a tuple between the operators make Fix All write a tuple type into a type argument list, by the same cause, and would stay a defect.
- **Only the pairs whose innermost bracket pair is the operators' span, or a chain of tuple parentheses up to it** — rejected: it would keep `(a)` in `K((a))` reported, but it models which constructs can become part of a type, which the refusal by cause avoids; the shape is seldom written.
- **Have the parse check also remove the pairs already reported in the same span** — rejected for the reason the change doc this one depends on gives: it reads the parser's answer for one combination of removals, which the pairs visited later still change.
- **Report the pairs and withhold the fix** — rejected: the diagnostic would ask for a removal that, together with the others, changes how the code parses.
