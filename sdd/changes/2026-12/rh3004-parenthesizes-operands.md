# The RH3004 fix parenthesizes a lambda that is a cast, binary, or null-forgiving operand

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3004-005 (retired), RH3004-012 (added), RH3004-013 (added), RH3004-003 (changed: names RH3004-012 instead of RH3004-005 for the parentheses and RH3004-013 among the requirements that withhold the fix, and states that the trivia behind the closing brace of such an operand is not part of the block) |

## What

Where an anonymous method is directly the operand of a cast or an operand of a binary operator, `??` included, the RH3004 code fix is now offered and writes the lambda inside one pair of parentheses. Until now the fix was withheld there (RH3004-005) and the diagnostic stood without a fix. Where the anonymous method is the operand of the null-forgiving operator `!`, the fix was already offered and wrote the lambda without parentheses, which moved the `!` into an expression body; it now writes the same pair there. Wherever the anonymous method stands, the fix is now withheld where the code around it would bind differently or would not compile with the lambda in its place — another user-defined operator, overload, or constructor, or an ambiguous one — as in `d + (delegate () { return 1; })` where `D` declares an operator that takes an expression tree; until now the fix rewrote several of these positions and changed the program. Where a user-defined operator binds the lambda as it bound the anonymous method, the fix is now offered. The trivia around the anonymous method stays outside the pair, and the lambda inside it is laid out as every other lambda the fix writes. In every other position, nothing changes: the fix adds no parentheses there.

## Why

The fix was withheld in these positions because a lambda without parentheses is not a valid operand there: in front of an operator, its expression body takes in the rest of the expression (`() => 1 + h`), and a block body draws warning CS8848; behind a cast or an operator, the lambda does not parse as the operand. The anonymous method's own syntax ends at its block's closing brace, so it already stood as one operand; a pair of parentheses around the lambda gives it back exactly that grouping, which keeps the program's meaning (SHARED-FIX-003). The check that decides the position is the one the withheld fix already made — the anonymous method's parent is a cast expression or a binary expression — widened by one parent kind, the postfix null-forgiving expression.

Behind the null-forgiving `!`, the lambda without parentheses compiles but regroups: `delegate () { return s; }!` became `() => s!`, so the `!` moved from the function onto `s` and silenced the compiler's nullability warning for `return s`, a warning the original code has. The pair keeps the `!` where the author wrote it. Every other parent where an anonymous method compiles — an argument, an assignment's value, a branch of a conditional expression, a parenthesized expression — keeps the grouping without a pair.

A lambda converts to an expression tree and an anonymous method does not (CS1946). Where the candidates the compiler chooses among for the anonymous method take an expression tree — user-defined operators, overloads, constructors — the lambda can bind another one, a silent change at run time, or make the choice ambiguous (CS9342, CS0121), which does not compile. The expressions that pass the anonymous method's conversion on to that choice are many: parentheses, the null-forgiving `!`, `checked` and `unchecked`, elements of collection expressions and tuples, arms of switch expressions, branches of conditional expressions, and the argument and compound-assignment positions themselves. A check that lists positions or wrappers missed members twice in this run, so the fix is withheld by the cause, read from the compiler: the code around the anonymous method is bound again with the lambda in its place, and the fix is withheld when it binds differently or gains an error (RH3004-013). RH3106-002 decides the same cause for removing an anonymous method's empty parameter list, on the same shared check. Fix All decides it on the code the earlier fixes produce (SHARED-FIX-002).

Parentheses around a lambda are never reported as unnecessary (RH3002-003), so the result is final: running RH3002 and RH3006 over the results below reports nothing.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH3004` on 22391d2, for entry 5 on 333d0bf, and for entries 6 to 9 on 2e9d7af. Each "after" is what this change specifies. In entries 1 to 5, each "after" is the output today's fix gives for the same anonymous method written inside parentheses, it compiles, and whole-document formatting leaves the lines shown unchanged.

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

### 6. An anonymous method whose lambda binds another member or does not compile

```csharp
using System;
using System.Linq.Expressions;

class D
{
    public static D operator +(D d, Delegate f) => d;

    public static D operator +(D d, Expression<Func<int>> f) => d;

    public static D operator -(Delegate f, D d) => d;

    public static D operator -(Expression<Func<int>> f, D d) => d;

    public static D operator +(D d, Delegate[] f) => d;

    public static D operator +(D d, Expression<Func<int>>[] f) => d;

    public static D operator +(D d, (Delegate, int) f) => d;

    public static D operator +(D d, (Expression<Func<int>>, int) f) => d;
}

class C
{
    void N(Func<int> f)
    {
    }

    void N(Expression<Func<int>> f)
    {
    }

    void O(Delegate f)
    {
    }

    void O(Expression<Func<int>> f)
    {
    }

    void M(D d, bool b, int x)
    {
        var c = d + (delegate () { return 1; });
        var e = d + delegate () { return 1; }!;
        var f = delegate () { return 1; }! - d;
        var g = d + checked(delegate () { return 1; });
        var i = d + [delegate () { return 1; }];
        var j = d + (delegate () { return 1; }, 1);
        var k = d + (x switch { _ => delegate () { return 1; } });
        var l = d + (b ? delegate () { return 1; } : null);
        d += delegate () { return 1; };
        N(delegate () { return 1; });
        O(delegate () { return 1; });
    }
}
```

Before: the fix is offered for each line and writes

```csharp
        var c = d + (() => 1);
        var e = d + () => 1!;
        var f = () => 1! - d;
        var g = d + checked(() => 1);
        var i = d + [() => 1];
        var j = d + (() => 1, 1);
        var k = d + (x switch { _ => () => 1 });
        var l = d + (b ? () => 1 : null);
        d += () => 1;
        N(() => 1);
        O(() => 1);
```

`c`, `g`, `i`, `j`, the compound assignment, and `O(() => 1)` compile and bind the member that takes an expression tree instead of the one that takes `Delegate`, which changes the program at run time without a diagnostic; `e` does not parse, and `f`, `k`, `l`, and `N(() => 1)` do not compile. `unchecked` behaves as `checked`, and an object creation `new P(delegate () { return 1; })` with constructors on `Delegate` and `Expression<Func<int>>` as `O`.

After: no fix offered; the diagnostics stay.

### 7. An operand of a user-defined operator that binds the lambda as before

```csharp
using System;

class E
{
    public static E operator +(E e, Delegate f) => e;
}

class C
{
    void M(E e)
    {
        var a = e + delegate () { return 1; };
    }
}
```

Before: no fix offered; the diagnostic stays.

After:

```csharp
        var a = e + (() => 1);
```

The operator takes no expression tree, so the lambda binds it as the anonymous method did, and the operand gets the pair of entry 2.

The same holds where the code already does not compile with the anonymous method and the lambda leaves the same error: with `operator +(D, F1)` and `operator +(D, F2)` for two delegate types `F1` and `F2` that both return `int`, `d + delegate () { return 1; }` is ambiguous (CS9342). Before: no fix offered. After: `d + (() => 1)`, with the same error.

### 8. Fix All over two anonymous methods that may not both become lambdas

```csharp
using System;
using System.Linq.Expressions;

class C
{
    void T(Func<int> a, Func<int> b)
    {
    }

    void T(Expression<Func<int>> a, Expression<Func<int>> b)
    {
    }

    void M()
    {
        T(delegate () { return 1; }, delegate () { return 2; });
    }
}
```

Before: Fix All writes `T(() => 1, () => 2);`, which is ambiguous (CS0121).

After: Fix All writes

```csharp
        T(() => 1, delegate () { return 2; });
```

and the second anonymous method stays reported without a fix: with only the first rewritten, the call binds `T(Func<int>, Func<int>)` as before.

### 9. An anonymous method the compiler reports no conversion for

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = delegate (int value) { return Increment(value); };
        Action<int> b = delegate (int value) { Log(value); };
        Func<string> c = delegate () { return 1; };
        Func<int> d = delegate (int value) { return 1; };
        object e = delegate (int value) { return null; };
    }
}
```

The code does not compile, and in these variable initializers the compiler reports no conversion for any of the anonymous methods: the bodies of `a` and `b` call methods that are not declared (CS0103), `c` returns an `int` where `Func<string>` returns a `string` (CS0029, CS1662), `d` has a parameter `Func<int>` does not take (CS1593), and `e` returns `null`, so it has no natural type that would convert to `object` (CS8917). An anonymous method with a natural type, `object e = delegate (int value) { return value; };`, converts to `object` and gets the fix as before.

Before: the fix is offered for each line and writes

```csharp
        Func<int, int> a = (int value) => Increment(value);
        Action<int> b = (int value) =>
                        {
                            Log(value);
                        };
        Func<string> c = () => 1;
        Func<int> d = (int value) => 1;
        object e = (int value) => null;
```

with the same errors.

After: no fix offered; the diagnostics stay. With the errors corrected, such as `Increment` and `Log` declared, the fix is offered as before.

The same holds where the target type does not bind or is not a delegate type:

```csharp
class C
{
    void M()
    {
        Func<int, int> a = delegate (int value) { return value + 1; };
        int b = delegate (int value) { return value + 1; };
    }
}
```

In these variable initializers, without `using System;`, `Func<int, int>` does not bind (CS0246), and `int` is not a delegate type (CS1660).

Before: the fix is offered for each line and writes

```csharp
        Func<int, int> a = (int value) => value + 1;
        int b = (int value) => value + 1;
```

with the same errors.

After: no fix offered; the diagnostics stay. With `using System;`, `a` gets the fix as before.

These lines are examples of the class, not its definition: the fix is withheld wherever the compiler reports no conversion for the lambda in the anonymous method's position, whatever error takes the conversion away (RH3004-013). Whether an error takes the conversion away depends on the position: in an argument, a cast operand, or the value of `+=`, an anonymous method whose body calls a method that is not declared still converts to its delegate type, and the fix is offered with the same error. `N(delegate () { Foo(); })` with `void N(Action a)` and `a += delegate () { Foo(); };` are fixed as before; the cast operand `(Action)delegate () { Foo(); }` gets the fix with the pair of entry 1.

### Unchanged

An operand of a user-defined binary operator that has a candidate taking an expression tree, such as `d + delegate () { return 1; }` with `D` from entry 6, is reported and gets no fix, as before. A cast between the anonymous method and such an operator, `d + (Func<int>)delegate () { return 1; }`, gives the operand its type, and the fix writes `d + (Func<int>)(() => 1)`.

An anonymous method already inside parentheses, the value of an assignment or a compound assignment, a branch of a conditional expression, and an argument are rewritten as before, without an added pair, where the lambda binds as the anonymous method did. What the rule page `documentation/rules/RH3004.md` states does not change: what is reported and how to fix it stay the same in the normal case. Its example gains `using System;`, so that it compiles and gets the fix (entry 9).

## Decisions

### The maintainer's answers

The maintainer answered the output questions of the run's first batch "as recommended":

1. Cast and binary operands (`+`, `??`, between two operators; expression and block bodies, `static` kept): the fix is offered and writes the lambda inside one pair of parentheses, as entries 1 to 3 show. Positions already in parentheses, the values of `=` and `+=`, the branches of `?:`, and arguments stay without a pair.
2. A comment between the operand and the operator, `delegate () { } /* c */ + q`: the comment stays behind the closing parenthesis, `(() => { }) /* c */ + q`, as entry 4 shows.
3. An anonymous method followed by the null-forgiving `!`: the pair is added, `(() => s)!` and `(() => { })!`, as entry 5 shows. The parents that get the pair — a cast, a binary operator, the null-forgiving `!` — are the complete list: no other parent where an anonymous method compiles makes the lambda regroup.

### A comment behind the closing brace of an operand

This case follows the maintainer's answers 1 and 2 (answered pattern); it was not asked. `delegate () { return 1; } /* c */ + h` — a comment behind the closing brace of a block that only returns a value, in an operand position — becomes `(() => 1) /* c */ + h`: the comment is the trivia behind the anonymous method, stands behind the closing parenthesis, and is not part of the block, so the block becomes an expression body (RH3004-012, RH3004-003 first item). Answer 1 took as the result what today's fix gives with the parentheses written by hand, and today's fix gives `(() => 1) /* c */ + h` for `(delegate () { return 1; }) /* c */ + h`; answer 2 puts the comment behind the pair, between the operand and the operator. A comment between the braces still keeps a block body.

### The fix is withheld where the lambda changes what the code binds to

The fix is withheld wherever the code around the anonymous method would bind differently or gain a compile error with the lambda in its place, stated as RH3004-013. The run first withheld the fix where the operator of the anonymous method's binary parent was user-defined, then also behind parentheses and `!`; both checks named positions, and each missed positions where the lambda still takes part in the choice of a member (entry 6). The cause is the outcome of that choice, so the check reads it from the compiler: the code around the anonymous method is bound again with the lambda, inside the pair of RH3004-012 where it gets one, and every member it binds, and the absence of new errors, must stay as before — the shared check RH3106-002 already uses for the same cause. It does not model overload resolution. A user-defined operator without a candidate that takes an expression tree binds the lambda as before, so its operand now gets the fix (entry 7). Code whose operator resolution is already ambiguous with the anonymous method gets the fix too where the lambda keeps the same error (entry 7): the fix adds no error, and withholding there would need a check beside the cause. Where the compiler reports no conversion for the anonymous method in its position, it reports none for the lambda either, and the shared check withholds the fix, whatever error takes the conversion away (entry 9); which errors take it away depends on the position — an error in the body takes it away in a variable's initializer and leaves it in an argument, a cast operand, or the value of `+=`, where the fix is offered with the same error. The class is code that does not compile, a rare class left to correction by hand, stated by the compiler's result rather than by a list of its errors, and offering the fix there would need a relative conversion check in the shared owner, which would also change RH3106 on code that does not compile. The same cause covers arguments and compound assignments, which the fix rewrote on `main` into code that binds another overload or does not compile. A cast is not affected: it gives the operand its type, and a cast to an expression tree type does not compile with an anonymous method (CS1946).

### The pair encloses exactly the lambda

The parentheses wrap the lambda alone; the trivia in front of and behind the anonymous method stays outside them, where it separated the operand from the cast or the operator. The lambda's anchor stays `async`, otherwise the parameter list's `(` (FMT-INDENT-028), never the added `(`.

### Retire RH3004-005 and add RH3004-012

The decision reverses — the fix is offered where it was withheld — so RH3004-005 is retired and the new behavior gets its own ID, RH3004-012, instead of rewriting RH3004-005 into its opposite.

## Alternatives considered

- **Keep withholding the fix** (the issue's alternative): rejected. A diagnostic without a fix is a supported end state, but here a safe rewrite costs no guard beyond the check the withholding already made.
- **Parenthesize only where the lambda would not compile or would change meaning** — the left operand with an expression body, the right operand, the cast — and leave a block-body left operand, which compiles with warning CS8848, unparenthesized: rejected. It needs a second condition, and it writes code the compiler warns about.
- **Leave the null-forgiving `!` as today, or withhold the fix there**: rejected by the maintainer's answer 3. Today's result moves the `!` onto the expression body and removes a nullability warning; withholding would leave a safe rewrite undone.
- **Withhold wherever the operator is user-defined, found by walking up from the anonymous method through a list of wrappers**: rejected. The list is not the cause: `checked`, collection and tuple elements, switch arms, and conditional branches pass the conversion on as well, and arguments and compound assignments have the same cause without an operator; it also withheld a fix that binds as before (entry 7).
- **Withhold only where a candidate takes an expression tree, decided by the fix**: rejected. It models overload resolution, which the compiler already decides; reading the compiler's result covers every candidate set.
- **Put the trivia inside the pair**, `(() => { } /* c */) + q`: rejected. The comment stood between the operand and the operator, not inside the operand.
