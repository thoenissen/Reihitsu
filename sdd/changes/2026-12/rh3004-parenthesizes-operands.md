# The RH3004 fix parenthesizes a lambda that is a cast, binary, or null-forgiving operand

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3004-005 (retired), RH3004-012 (added), RH3004-003 (changed: names RH3004-012 instead of RH3004-005, also among the requirements that withhold the fix, and states that the trivia behind the closing brace of such an operand is not part of the block) |

## What

Where an anonymous method is directly the operand of a cast or an operand of a binary operator, `??` included, the RH3004 code fix is now offered and writes the lambda inside one pair of parentheses. Until now the fix was withheld there (RH3004-005) and the diagnostic stood without a fix. Where the anonymous method is the operand of the null-forgiving operator `!`, the fix was already offered and wrote the lambda without parentheses, which moved the `!` into an expression body; it now writes the same pair there. Where the binary operator is a user-defined operator, the fix stays withheld, as before, and it is now also withheld where the anonymous method reaches that operator through parentheses or the null-forgiving `!`, as in `d + (delegate () { return 1; })`. The trivia around the anonymous method stays outside the pair, and the lambda inside it is laid out as every other lambda the fix writes. In every other position, nothing changes: the fix adds no parentheses there.

## Why

The fix was withheld in these positions because a lambda without parentheses is not a valid operand there: in front of an operator, its expression body takes in the rest of the expression (`() => 1 + h`), and a block body draws warning CS8848; behind a cast or an operator, the lambda does not parse as the operand. The anonymous method's own syntax ends at its block's closing brace, so it already stood as one operand; a pair of parentheses around the lambda gives it back exactly that grouping, which keeps the program's meaning (SHARED-FIX-003). The check that decides the position is the one the withheld fix already made — the anonymous method's parent is a cast expression or a binary expression — widened by one parent kind, the postfix null-forgiving expression.

Behind the null-forgiving `!`, the lambda without parentheses compiles but regroups: `delegate () { return s; }!` became `() => s!`, so the `!` moved from the function onto `s` and silenced the compiler's nullability warning for `return s`, a warning the original code has. The pair keeps the `!` where the author wrote it. Every other parent where an anonymous method compiles — an argument, an assignment's value, a branch of a conditional expression, a parenthesized expression — keeps the grouping without a pair.

A lambda converts to an expression tree and an anonymous method does not. Where a user-defined binary operator has a candidate that takes an expression tree, the lambda can bind another operator — a silent change at run time — or make operator resolution ambiguous (CS9342). That class is rare, and finding out whether such a candidate exists would model overload resolution, so the fix stays withheld wherever the operator the compiler bound is user-defined. Parentheses and the null-forgiving `!` pass their operand on as it is, so an anonymous method behind them still takes part in that operator resolution, and its lambda binds the expression-tree candidate as a direct operand would: `d + (delegate () { return 1; })` binds `operator +(D, Delegate)`, and `d + (() => 1)` binds `operator +(D, Expression<Func<int>>)`. The check therefore steps from the anonymous method through parentheses and `!` to the binary expression before it reads the operator. A cast gives its operand the cast's type, so the walk stops there.

Parentheses around a lambda are never reported as unnecessary (RH3002-003), so the result is final: running RH3002 and RH3006 over the results below reports nothing.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH3004` on 22391d2, for entry 5 on 333d0bf, and for entry 6 on 2e9d7af. Each "after" is what this change specifies. In entries 1 to 5, each "after" is the output today's fix gives for the same anonymous method written inside parentheses, it compiles, and whole-document formatting leaves the lines shown unchanged.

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

Where the block only returns a value, a comment behind its closing brace stands behind the closing parenthesis in the same way, and the block becomes an expression body:

```csharp
        var a = delegate () { return 1; } /* c */ + p;
```

Before: no fix offered; the diagnostic stays. After:

```csharp
        var a = (() => 1) /* c */ + p;
```

### 5. The operand of the null-forgiving `!`

```csharp
#nullable enable
using System;

class C
{
    void M(string? s)
    {
        Func<string> f = delegate () { return s; }!;
        Action a = delegate () { }!;
    }
}
```

Before: the fix is offered and writes

```csharp
        Func<string> f = () => s!;
        Action a = () =>
                   {
                   }!;
```

The `!` moves from the function onto `s`, and the compiler's warning "possible null reference return" for `return s` disappears.

After:

```csharp
        Func<string> f = (() => s)!;
        Action a = (() =>
                    {
                    })!;
```

### 6. An operand of a user-defined operator behind parentheses or `!`

```csharp
using System;
using System.Linq.Expressions;

class D
{
    public static D operator +(D d, Delegate f) => d;

    public static D operator +(D d, Expression<Func<int>> f) => d;

    public static D operator -(Delegate f, D d) => d;

    public static D operator -(Expression<Func<int>> f, D d) => d;
}

class C
{
    void M(D d)
    {
        var b = d + (delegate () { return 1; });
        var c = d + delegate () { return 1; }!;
        var e = d + (delegate () { return 1; }!);
        var f = delegate () { return 1; }! - d;
    }
}
```

Before: the fix is offered for each line and writes

```csharp
        var b = d + (() => 1);
        var c = d + () => 1!;
        var e = d + (() => 1!);
        var f = () => 1! - d;
```

`b` and `e` compile and bind `operator +(D, Expression<Func<int>>)` instead of `operator +(D, Delegate)`, which changes the program at run time without a diagnostic; `c` does not parse, and `f` does not compile.

After: no fix offered; the diagnostics stay.

### Unchanged

An operand of a user-defined binary operator, such as `d + delegate () { return 1; }` where `D` declares `operator +`, is reported and gets no fix, as before. A cast between the anonymous method and such an operator, `d + (Func<int>)delegate () { return 1; }`, fixes the operand's type, and the fix is offered as before: `d + (Func<int>)(() => 1)`.

An anonymous method already inside parentheses, the value of an assignment or a compound assignment, a branch of a conditional expression, and an argument are rewritten as before, without an added pair. The rule page `documentation/rules/RH3004.md` does not change: what is reported and how to fix it stay the same in the normal case.

## Decisions

### The maintainer's answers

The maintainer answered the output questions of the run's first batch "as recommended":

1. Cast and binary operands (`+`, `??`, between two operators; expression and block bodies, `static` kept): the fix is offered and writes the lambda inside one pair of parentheses, as entries 1 to 3 show. Positions already in parentheses, the values of `=` and `+=`, the branches of `?:`, and arguments stay without a pair.
2. A comment between the operand and the operator, `delegate () { } /* c */ + q`: the comment stays behind the closing parenthesis, `(() => { }) /* c */ + q`, as entry 4 shows.
3. An anonymous method followed by the null-forgiving `!`: the pair is added, `(() => s)!` and `(() => { })!`, as entry 5 shows. The parents that get the pair — a cast, a binary operator, the null-forgiving `!` — are the complete list: no other parent where an anonymous method compiles makes the lambda regroup.

### A comment behind the closing brace of an operand

This case follows the maintainer's answers 1 and 2 (answered pattern); it was not asked. `delegate () { return 1; } /* c */ + h` — a comment behind the closing brace of a block that only returns a value, in an operand position — becomes `(() => 1) /* c */ + h`: the comment is the trivia behind the anonymous method, stands behind the closing parenthesis, and is not part of the block, so the block becomes an expression body (RH3004-012, RH3004-003 first item). Answer 1 took as the result what today's fix gives with the parentheses written by hand, and today's fix gives `(() => 1) /* c */ + h` for `(delegate () { return 1; }) /* c */ + h`; answer 2 puts the comment behind the pair, between the operand and the operator. A comment between the braces still keeps a block body.

### A user-defined operator withholds the fix

Where the anonymous method is an operand of a binary expression whose bound operator is user-defined, the fix is withheld, stated as a clause of RH3004-012. The anonymous method is such an operand also behind parentheses and the null-forgiving `!`, in any order and number: the check steps from it to its parent as long as the parent is a parenthesized expression or a postfix null-forgiving expression, and asks about the binary expression that is the parent of the node where it stops. A narrower check, on the direct parent alone, let the fix rewrite `d + (delegate () { return 1; })` and `d + delegate () { return 1; }!`, whose lambdas bind another operator (entry 6). Where the binary expression did not bind, such as an ambiguous user-defined operator, the check reads the candidate operators the compiler names, so code that does not compile gets no fix either. The check reads the operator the compiler bound; it does not model overload resolution to find out whether a candidate takes an expression tree. This withholds the fix also for a user-defined operator without such a candidate, which costs nothing visible: the fix was withheld there before. The built-in delegate `+` and `-`, and `??`, are not user-defined. A cast is not affected: it does no overload resolution, and a cast to an expression tree type does not compile with an anonymous method (CS1946).

### The pair encloses exactly the lambda

The parentheses wrap the lambda alone; the trivia in front of and behind the anonymous method stays outside them, where it separated the operand from the cast or the operator. The lambda's anchor stays `async`, otherwise the parameter list's `(` (FMT-INDENT-028), never the added `(`.

### Retire RH3004-005 and add RH3004-012

The decision reverses — the fix is offered where it was withheld — so RH3004-005 is retired and the new behavior gets its own ID, RH3004-012, instead of rewriting RH3004-005 into its opposite.

## Alternatives considered

- **Keep withholding the fix** (the issue's alternative): rejected. A diagnostic without a fix is a supported end state, but here a safe rewrite costs no guard beyond the check the withholding already made.
- **Parenthesize only where the lambda would not compile or would change meaning** — the left operand with an expression body, the right operand, the cast — and leave a block-body left operand, which compiles with warning CS8848, unparenthesized: rejected. It needs a second condition, and it writes code the compiler warns about.
- **Leave the null-forgiving `!` as today, or withhold the fix there**: rejected by the maintainer's answer 3. Today's result moves the `!` onto the expression body and removes a nullability warning; withholding would leave a safe rewrite undone.
- **Withhold only where a user-defined operator has a candidate that takes an expression tree**: rejected. Deciding that needs overload resolution modelled by the fix; the class of user-defined operators on delegates is rare, and the fix was withheld there before.
- **Put the trivia inside the pair**, `(() => { } /* c */) + q`: rejected. The comment stood between the operand and the operator, not inside the operand.
