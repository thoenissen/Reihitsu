# The arrow of every expression-bodied member joins its expression, and the code in front of it unless a clause or an initializer ends the head

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-026, FMT-PIPE-014, FMT-PIPE-035, RH5110-003 |

## What

FMT-BREAK-026 put the `=>` of an expression-bodied property, indexer, and accessor on one line with the code in front of it and with the start of its expression. It now lays out the arrow of every member that can hold an expression body: a method, a local function, a constructor, a finalizer, an operator, and a conversion operator as well. The line-break phase joins the gap behind the `=>` onto the arrow's line, also across a blank line. The gap in front of the `=>` depends on the token in front of it, the last token of the member's head: behind the last token of a constraint clause or of a constructor initializer (`: this(…)`, `: base(…)`) the `=>` starts a line of its own, one level deeper than the member, also where it was written on the clause's or the initializer's line; behind every other token — a name, an accessor keyword, a `]`, or the `)` of a parameter list, also one that spans lines — the `=>` joins that token's line.

The formatter converts the expression body of these members into a block body (FMT-STRUCT-004, FMT-STRUCT-005), so the requirement reaches them only where the body is kept. The requirement is decided by the arrow the line-break phase receives, not by the reason the body was kept. The reasons known today are named only as explanation:

- an `async` method or local function whose return type is not written as a task type, such as an alias or a custom task type (FMT-STRUCT-025);
- a conditional group that the conversion would split (FMT-STRUCT-007);
- a part whose code the layout-only mode of a code fix keeps (FMT-PIPE-035).

Only the two gaps at the arrow are laid out. A line break inside the head, in front of the token in front of the `=>`, stays as the other requirements of the phase lay it out: a constraint clause and a constructor initializer start their own lines, and a parameter list over several lines keeps its lines. A line break inside the expression stays or is joined as the other requirements decide. A member in a branch of a conditional group that the build does not compile is disabled text, and it stays as written.

RH5110-003 lays out the gap in front of the code behind the last constraint clause as the formatter lays it out. It now states that the `=>` of an expression body and the gaps on both sides of it are the formatter's: the `=>` starts a line below the last clause, and the expression joins the arrow's line, while the expression itself keeps its code and its lines.

## Why

Issue thoenissen/Reihitsu#2098: an `async` method whose return type is an alias of `Task` keeps its expression body, because behind the alias the formatter cannot tell whether an expression statement or a `return` statement compiles. Its arrow was then left wherever the author wrapped it, unlike the arrow of every member whose expression body is the canonical form. The maintainer decided that such a wrap is joined (question 1, answer A). The maintainer also decided that the join holds for every member arrow the formatter keeps, whatever kept it (question 2, answer A), and that no `=>` stands on the line of a constraint clause or a constructor initializer, in the formatter and in the RH5110 fix result alike, while behind a parameter list that spans lines the `=>` follows the `)` (questions 3, 4, and 6). A rule keyed on the reasons would leave out the next reason a body is kept, while every arrow is one family (FMT-PIPE-014).

No analyzer rule reports a wrapped arrow of a method, a local function, a constructor, a finalizer, an operator, or a conversion operator. Each of these members is reported as a whole by RH3202, RH3203, RH3205, RH3206, RH3207, or RH3208, where the conversion applies. The formatter does more than the analyzers here, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. The result of the RH5110 code fix changes where the declaration it lays out has an expression body whose `=>` stands on the line of its last constraint clause, or whose expression starts on a later line than its `=>` (last item); and whether that fix is offered changes for a tab on the line of the first token of the code it keeps (the item after it). No rule page changes.

### An `async` method or local function whose return type is an alias (question 1)

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync()
        => await T.Delay(1);

    async T StartAsync() =>
        await T.Delay(1);

    async T GoAsync()

        => await T.Delay(1);

    void M()
    {
        async T LocalAsync()
            => await T.Delay(1);
    }
}
```

Before: unchanged.

After:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() => await T.Delay(1);

    async T StartAsync() => await T.Delay(1);

    async T GoAsync() => await T.Delay(1);

    void M()
    {
        async T LocalAsync() => await T.Delay(1);
    }
}
```

### A wrap inside the expression stays (question 1, the neighbouring shape)

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync()
        => await (_first
                  ?? _second);
}
```

Before:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync()
        => await (_first
                      ?? _second);
}
```

After:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync() => await (_first
                                     ?? _second);
}
```

### A member kept for a conditional group (question 2)

```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() =>
        0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() =>
        _x = 0
#endif
        ;
}
```

Before: unchanged. The CLI defines no `DEBUG`, so the `#else` branches are the code the build compiles.

After:

```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() => 0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() => _x = 0
#endif
        ;
}
```

A finalizer, an operator, and a conversion operator in the same shape are joined alike; FMT-BREAK-026 shows them.

### A head that spans lines (questions 3, 4, and 6)

Behind a constraint clause and behind a constructor initializer, `: this(…)` or `: base(…)`, the `=>` starts a line of its own, and the expression joins it; behind the `)` of a parameter list over several lines, the `=>` joins the `)`. A constraint clause and a constructor initializer written on the declaration's line already start their own lines on `main` (FMT-BREAK-023, FMT-BREAK-010), so the `=>` behind them always starts a line. A blank line in front of such an arrow is removed, as a blank line at the arrow is removed by the join (question 1).

```csharp
using T = System.Threading.Tasks.Task;

class B
{
    protected B(int x)
    {
    }
}

class C : B
{
    int _x;

    C(int x)
        : base(x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u) where U : class => await T.Delay(1);

    async T StartAsync<U>(U u)
        where U : class

        =>
        await T.Delay(1);

    async T GoAsync(int a,
                    int b)
        => await T.Delay(a + b);

    void M()
    {
        async T LocalAsync<U>(U u) where U : class
            => await T.Delay(1);
    }

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C() : this(0) =>
        _x = 0
#endif
        ;

#if DEBUG
    C(string s)
        : base(1)
        => _x = 1
#else
    C(string s)
        : base(0) => _x = 0
#endif
        ;
}
```

Before:

```csharp
using T = System.Threading.Tasks.Task;

class B
{
    protected B(int x)
    {
    }
}

class C : B
{
    int _x;

    C(int x)
        : base(x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class => await T.Delay(1);

    async T StartAsync<U>(U u)
        where U : class

        =>
            await T.Delay(1);

    async T GoAsync(int a,
                    int b)
        => await T.Delay(a + b);

    void M()
    {
        async T LocalAsync<U>(U u)
            where U : class
            => await T.Delay(1);
    }

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0) =>
            _x = 0
#endif
        ;

#if DEBUG
    C(string s)
        : base(1)
        => _x = 1
#else
    C(string s)
        : base(0) => _x = 0
#endif
        ;
}
```

After:

```csharp
using T = System.Threading.Tasks.Task;

class B
{
    protected B(int x)
    {
    }
}

class C : B
{
    int _x;

    C(int x)
        : base(x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T StartAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T GoAsync(int a,
                    int b) => await T.Delay(a + b);

    void M()
    {
        async T LocalAsync<U>(U u)
            where U : class
            => await T.Delay(1);
    }

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0)
        => _x = 0
#endif
        ;

#if DEBUG
    C(string s)
        : base(1)
        => _x = 1
#else
    C(string s)
        : base(0)
        => _x = 0
#endif
        ;
}
```

### The RH5110 code fix on an expression body behind the last clause (questions 4 and 6)

The fix keeps the expression behind the `=>` with its code and its lines, and lays out the `=>` and the gaps on both sides of it as the formatter does: the `=>` starts a line one level deeper than the declaration, and the expression joins it. This holds for every method and local function, not only for an `async` one; formatting the whole document converts these bodies into block bodies as before. An arrow written on a later line, with its expression on its line (`O`), is placed as on `main`. A later line of the expression keeps its offset to the expression's first token (`P`); because the `=>` now moves to the left edge of the clause's indentation, an expression whose later lines would then start left of the declaration's line is laid out as formatting the declaration lays it out, a block body, as on `main` for a later line further left.

```csharp
class D
{
    int M<T>() where T : class => 1+2;

    int N<T>() where T : class
        =>
        3+4;

    int O<T>() where T : class
        => 5+6;

    int P<T>() where T : class => Foo(1,
                                      2);

    int Foo(int a, int b) => a;
}
```

Before (fix result):

```csharp
class D
{
    int M<T>()
        where T : class => 1+2;

    int N<T>()
        where T : class
        =>
        3+4;

    int O<T>()
        where T : class
        => 5+6;

    int P<T>()
        where T : class => Foo(1,
                               2);

    int Foo(int a, int b) => a;
}
```

After (fix result):

```csharp
class D
{
    int M<T>()
        where T : class
        => 1+2;

    int N<T>()
        where T : class
        => 3+4;

    int O<T>()
        where T : class
        => 5+6;

    int P<T>()
        where T : class
        => Foo(1,
               2);

    int Foo(int a, int b) => a;
}
```

### When the RH5110 code fix is offered: a tab on the line of the first token of kept code (decisions 11, 12, and 15)

The code the fix keeps — the code in front of the first clause, and the code behind the last clause, which for an expression body now starts behind the `=>` — keeps the offset of its later lines to its first token. Whether the fix is offered therefore changes for a tab in front of that first token on its line, which RH5601 reports (`→` is one tab in the inputs below): it is offered for kept code on one line, also where `main` withheld it, and withheld for kept code that spans lines, also where `main` offered it. This holds for the expression of an expression body, for the code in front of the first clause, and for a body.

An expression on one line behind a `=>` written alone on its line, with a tab in front of the expression, was withheld and is now offered. The expression keeps no later line, so no tab count decides its result:

```csharp
class D
{
    int M<T>() where T : class =>
	1+2;
}
```

Before: no code fix is offered; the diagnostic stays.

After (fix result):

```csharp
class D
{
    int M<T>()
        where T : class
        => 1+2;
}
```

An expression that spans lines, with a tab on the line of its first token in front of that token, is no longer offered a fix wherever that tab stands: in front of a `where` keyword that starts the line (`N`), between the `=>` and the expression (`O`), or between two tokens of the declaration in front of the expression (`R`). With a tab in front of a `=>` that starts the line (`M`) the fix was already withheld on `main`, and stays withheld. The later lines keep their offset to the expression's first token, and with a tab in front of that token the offset depends on how many columns the tab counts, so the fix is withheld (RH5110-003):

```csharp
class C
{
    int M<T>() where T : class
	=> Foo(1,
               2);

    int N<T>()
	where T : class => Foo(1,
                              2);

    int O<T>() where T : class
        =>	Foo(1,
               2);

    int R<T>()	where T : class => Foo(1,
                                  2);

    int Foo(int a, int b) => a;
}
```

Before (fix result for `N`, `O`, and `R`; `M` had none; `O` keeps its tab):

```csharp
    int N<T>()
        where T : class => Foo(1,
                                     2);

    int O<T>()
        where T : class
        =>	Foo(1,
               2);

    int R<T>()
        where T : class => Foo(1,
                           2);
```

After: no code fix is offered for any of them; the diagnostics stay.

The same holds for the code in front of the first clause and for a body that spans lines, whatever the tab stands in on that line: whitespace between a member and the declaration that shares its line (`B`), or a comment in front of the opening brace of a method body (`D`) or of a type body (`E`). `main` offered the fix for each:

```csharp
class C
{
    int x;	int B<T>(int a,
                   int b) where T : class => a;

    void D<T>() where T : class
    /*	*/ {
        Foo();
    }

    void Foo() { }
}

class E<T> where T : class
/*	*/ {
    int x;
}
```

Before (fix result):

```csharp
class C
{
    int x;
    int B<T>(int a,
                   int b)
        where T : class => a;

    void D<T>()
        where T : class
    /*	*/ {
        Foo();
    }

    void Foo() { }
}

class E<T>
    where T : class
/*	*/ {
    int x;
}
```

After: no code fix is offered for any of them; the diagnostics stay.

## Decisions

### A wrap at the arrow of an `async` method kept for its task type is joined

The maintainer answered question 1 with A: a wrap directly in front of or behind the `=>` of an `async` method or local function is joined when its expression body is kept because its return type is an alias or a custom task type. A wrap inside the expression stays, as it does behind a property's arrow.

### The join holds whatever kept the body

The maintainer answered question 2 with A: the join applies to every member arrow the formatter keeps, whatever kept it. This covers methods, local functions, constructors, finalizers, operators, and conversion operators. A branch of a conditional group that the build does not compile stays as written.

### No arrow on the line of a constraint clause or a constructor initializer

The maintainer answered question 3 with A (the arrow follows the head's last line) and then stated, for question 4, that no `=>` stands on the line of a `where` clause, so it stands below it. Asked back as question 6, the maintainer decided per head kind: behind a `where` clause, a `: this(…)`, and a `: base(…)` initializer the `=>` starts a line of its own, in the formatter and in the RH5110 fix result alike; behind a parameter list that spans lines it does not, so `int b) => await T.Delay(a + b);` stays as answer 3A gave it. A header on one line keeps answer 2A. In the RH5110 fix result, the arrow behind the last clause is placed the same way for an arrow written on the clause's line, on a later line, or alone on its line with the expression below it, so the fix gives `where T : class⏎        => 1+2;` for each.

### The fix's arrow is not part of the code it keeps

The fix keeps the code behind the last clause (RH5110-003, FMT-PIPE-038). For an expression body that code is the expression, not the `=>`: the arrow and the gaps on both sides of it are the formatter's, so the answer's layout holds whatever line the arrow was written on, and the expression's later lines keep their offset to its first token, as every kept part keeps its lines.

### A later line of the expression keeps its offset to the expression's first token

The maintainer answered question 7 with A: where the `=>` moves below the last clause and the expression behind it spans lines, a later line of the expression keeps its offset to the expression's first token, not to the `=>`. This holds also where the `=>` was written alone on its line with the expression below it: `int M<T>() where T : class⏎        =>⏎        Foo(1,⏎            2);` gives `        => Foo(1,⏎               2);`, with `2);` under `1` in column 15. An expression whose later line would then start left of the declaration's line is laid out as formatting the declaration lays it out, a block body (RH5110-003, *Code that cannot keep its lines*).

### A tab in front of kept code withholds the fix only where that code spans lines

The lead decided (decisions 11, 12, and 15 of the run) that the RH5110 fix is withheld for a rare input class rather than modelling how many columns a tab counts: a tab on the line of the first token of kept code that spans lines, in front of that token, withholds the fix, whatever starts that line and whatever the tab stands in. This holds for every part the fix keeps — the code in front of the first clause, a body, and the expression of an expression body — since each keeps its later lines' offset to its first token. Code on one line keeps no offset, so a tab in front of it withholds nothing, and the fix that `main` withheld for an expression there is offered.

### Neither shape is declared unsupported

The maintainer answered question 5 with A: neither an `async` method or local function whose return type is not written as a task type, nor a conditional group that crosses an expression body, is declared unsupported. Both are formatted with the layout above.

### One requirement carries the join

FMT-BREAK-026 is widened to every member that can hold an expression body, instead of a second requirement keyed on FMT-STRUCT-025 or FMT-STRUCT-007. The reasons a body is kept are named in it only as explanation, so a reason added later needs no change of the layout rule.

## Alternatives considered

- **Keep every wrap at the arrow of a kept method as written (question 1, B)** — rejected by the maintainer: an `async` method that keeps its arrow only because the formatter cannot see its task type would look different from every other expression-bodied member.
- **Join only the `async` case of FMT-STRUCT-025 (question 2, B)** — rejected by the maintainer: the next reason a body is kept would reopen the question, and a property in the same conditional-group shape is already joined.
- **The arrow joins the last token of the head in every case (question 3, the draft's reading of 3A)** — rejected by the maintainer in questions 4 and 6: it put the `=>` on the line of a constraint clause or a constructor initializer, behind code that is not the member's signature.
- **The arrow starts a line behind every head that spans lines, a wrapped parameter list included (question 6)** — rejected by the maintainer: behind a parameter list the `=>` follows the `)`, as on a head on one line.
- **In the RH5110 fix, join the arrow behind the clause and let the expression hang below it, or keep an arrow alone on its line as written (skeptic's options A and C)** — rejected by the maintainer's rule: the arrow stands below the clause with its expression on its line.
- **In the RH5110 fix, a later line of an expression behind a `=>` that moves below the clause keeps its offset to the `=>` (question 7, B)** — rejected by the maintainer: the expression moves as one piece with its first token, so `2);` stays under `1` (column 15) rather than moving with the arrow to column 12, as every kept part keeps its lines.
- **Declare an `async` member with an alias or custom task type, or a conditional group across an expression body, unsupported (question 5, B)** — rejected by the maintainer: both are code people write, and the formatter lays them out.
- **A separate requirement keyed on FMT-STRUCT-025 and FMT-STRUCT-007** — rejected: it would list the reasons instead of stating the layout of the arrow once, and it would leave out a body kept by a code fix's kept part.
