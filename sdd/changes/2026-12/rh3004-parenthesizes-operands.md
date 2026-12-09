# The RH3004 fix parenthesizes a lambda that is a cast or binary operand

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH3004-005 (retired), RH3004-012 (added), RH3004-003 (changed: names RH3004-012 instead of RH3004-005) |

## What

Where an anonymous method is directly the operand of a cast or an operand of a binary operator, `??` included, the RH3004 code fix is now offered and writes the lambda inside one pair of parentheses. Until now the fix was withheld there (RH3004-005) and the diagnostic stood without a fix. The trivia around the anonymous method stays outside the pair, and the lambda inside it is laid out as every other lambda the fix writes. In every other position, nothing changes: the fix adds no parentheses there.

## Why

The fix was withheld in these positions because a lambda without parentheses is not a valid operand there: in front of an operator, its expression body takes in the rest of the expression (`() => 1 + h`), and a block body draws warning CS8848; behind a cast or an operator, the lambda does not parse as the operand. The anonymous method's own syntax ends at its block's closing brace, so it already stood as one operand; a pair of parentheses around the lambda gives it back exactly that grouping, which keeps the program's meaning (SHARED-FIX-003). The check that decides the position is the one the withheld fix already made — the anonymous method's parent is a cast expression or a binary expression — so the change adds no guard and no special case.

Parentheses around a lambda are never reported as unnecessary (RH3002-003), so the result is final: running RH3002 and RH3006 over the results below reports nothing.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH3004` on 22391d2. Each "after" is what this change specifies; the change is not built yet. Each "after" is the output today's fix gives for the same anonymous method written inside parentheses, it compiles, and whole-document formatting leaves the lines shown unchanged.

### 1. The operand of a cast

```csharp
using System;

class C
{
    void M()
    {
        var a = (Func<int, int>)delegate (int x) { return x + 1; };
        var b = (Func<int, int>)static delegate (int x) { return x; };
        var c = (Action<int>)delegate (int x) { Console.WriteLine(x); };
    }
}
```

Before: no fix offered; the diagnostics stay.

After:

```csharp
        var a = (Func<int, int>)((int x) => x + 1);
        var b = (Func<int, int>)(static (int x) => x);
        var c = (Action<int>)((int x) =>
                              {
                                  Console.WriteLine(x);
                              });
```

The block aligns under the parameter list's `(`, inside the added pair; the closing parenthesis follows the closing brace.

### 2. An operand of a binary operator, with an expression body

```csharp
using System;

class C
{
    void M(Func<int> p)
    {
        var c = delegate () { return 1; } + p;
        var d = p + delegate () { return 1; };
    }
}
```

Before: no fix offered; the diagnostics stay.

After:

```csharp
        var c = (() => 1) + p;
        var d = p + (() => 1);
```

### 3. An operand of a binary operator, with a block body

Left operand, an operand between two operators, and the right operand of `??`:

```csharp
using System;

class C
{
    void M(Action q)
    {
        var e = delegate () { } + q;
        var f = q + delegate () { Console.WriteLine(1); } + q;
        var g = q ?? delegate () { };
    }
}
```

Before: no fix offered; the diagnostics stay.

After:

```csharp
        var e = (() =>
                 {
                 }) + q;
        var f = q + (() =>
                     {
                         Console.WriteLine(1);
                     }) + q;
        var g = q ?? (() =>
                      {
                      });
```

### 4. A comment behind the operand

```csharp
using System;

class C
{
    void M(Action q)
    {
        var b = delegate () { } /* c */ + q;
    }
}
```

Before: no fix offered; the diagnostic stays.

After:

```csharp
        var b = (() =>
                 {
                 }) /* c */ + q;
```

The comment stays behind the closing parenthesis, between the operand and the operator, where it stood.

### Unchanged

An anonymous method already inside parentheses, the value of an assignment or a compound assignment, a branch of a conditional expression, and an argument are rewritten as before, without an added pair. The rule page `documentation/rules/RH3004.md` does not change: what is reported and how to fix it stay the same in the normal case.

## Decisions

### The pair encloses exactly the lambda

The parentheses wrap the lambda alone; the trivia in front of and behind the anonymous method stays outside them, where it separated the operand from the cast or the operator. The lambda's anchor stays `async`, otherwise the parameter list's `(` (FMT-INDENT-028), never the added `(`.

### Retire RH3004-005 and add RH3004-012

The decision reverses — the fix is offered where it was withheld — so RH3004-005 is retired and the new behavior gets its own ID, RH3004-012, instead of rewriting RH3004-005 into its opposite.

## Alternatives considered

- **Keep withholding the fix** (the issue's alternative): rejected. A diagnostic without a fix is a supported end state, but here a safe rewrite costs no guard beyond the check the withholding already made.
- **Parenthesize only where the lambda would not compile or would change meaning** — the left operand with an expression body, the right operand, the cast — and leave a block-body left operand, which compiles with warning CS8848, unparenthesized: rejected. It needs a second condition, and it writes code the compiler warns about.
- **Put the trivia inside the pair**, `(() => { } /* c */) + q`: rejected. The comment stood between the operand and the operator, not inside the operand.
