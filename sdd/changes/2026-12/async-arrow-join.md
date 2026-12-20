# The arrow of every expression-bodied member joins the code in front of it and its expression

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-026, RH5110-003 |

## What

FMT-BREAK-026 put the `=>` of an expression-bodied property, indexer, and accessor on one line with the code in front of it and with the start of its expression. It now does so for the expression body of every member that can hold one: a method, a local function, a constructor, a finalizer, an operator, and a conversion operator as well. The line-break phase joins the gap in front of the `=>` onto the line of the token in front of it — the last token of the member's head — and the gap behind the `=>` onto the arrow's line, also across a blank line.

The formatter converts the expression body of these members into a block body (FMT-STRUCT-004, FMT-STRUCT-005), so the requirement reaches them only where the body is kept. The requirement is decided by the arrow the line-break phase receives, not by the reason the body was kept. The reasons known today are named only as explanation:

- an `async` method or local function whose return type is not written as a task type, such as an alias or a custom task type (FMT-STRUCT-025);
- a conditional group that the conversion would split (FMT-STRUCT-007);
- a part whose code the layout-only mode of a code fix keeps (FMT-PIPE-035).

Only the two gaps at the arrow are joined. A line break inside the head, in front of the token in front of the `=>`, stays as the other requirements of the phase lay it out. This covers a constraint clause on a line of its own, a constructor initializer on a line of its own, and a parameter list over several lines. The `=>` follows the head's last token. A line break inside the expression stays or is joined as the other requirements decide. A member in a branch of a conditional group that the build does not compile is disabled text, and it stays as written.

RH5110-003 lays out the gap in front of the code behind the last constraint clause as the formatter lays it out. It now states that an expression body's `=>` on a later line joins the line on which the last clause ends.

## Why

Issue thoenissen/Reihitsu#2098: an `async` method whose return type is an alias of `Task` keeps its expression body, because behind the alias the formatter cannot tell whether an expression statement or a `return` statement compiles. Its arrow was then left wherever the author wrapped it, unlike the arrow of every member whose expression body is the canonical form. The maintainer decided that such a wrap is joined (question 1, answer A). The maintainer also decided that the join holds for every member arrow the formatter keeps, whatever kept it (question 2, answer A). A rule keyed on the reasons would leave out the next reason a body is kept, while every arrow is one family (FMT-PIPE-014).

No analyzer rule reports a wrapped arrow of a method, a local function, a constructor, a finalizer, an operator, or a conversion operator. Each of these members is reported as a whole by RH3202, RH3203, RH3205, RH3206, RH3207, or RH3208, where the conversion applies. The formatter does more than the analyzers here, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. The result of the RH5110 code fix changes where the declaration it lays out has an expression body on a later line than its last constraint clause (last item). No rule page changes.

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

### A head that spans lines (covered by the answers to questions 1 and 2)

These shapes follow from the answers rather than from an example the maintainer saw. The wrap directly in front of the `=>` is joined, and the arrow follows the head's last token.

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    int _x;

    C(int x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T GoAsync(int a,
                    int b)
        => await T.Delay(a + b);

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0)
        =>
        _x = 0
#endif
        ;
}
```

Before:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    int _x;

    C(int x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T GoAsync(int a,
                    int b)
        => await T.Delay(a + b);

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0)
        =>
            _x = 0
#endif
        ;
}
```

After:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    int _x;

    C(int x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class => await T.Delay(1);

    async T GoAsync(int a,
                    int b) => await T.Delay(a + b);

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0) => _x = 0
#endif
        ;
}
```

### The RH5110 code fix on an expression body on a later line (covered by the answer to question 2)

The fix keeps the expression body as a part whose code stays, so its arrow reaches the line-break phase and is joined behind the last clause. This holds for every method and local function, not only for an `async` one. Formatting the whole document converts these bodies into block bodies as before.

```csharp
class D
{
    int M<T>() where T : class
        => 1+2;

    int N<T>() where T : class
                => 3+4;
}
```

Before (fix result):

```csharp
class D
{
    int M<T>()
        where T : class
        => 1+2;

    int N<T>()
        where T : class
        => 3+4;
}
```

After (fix result):

```csharp
class D
{
    int M<T>()
        where T : class => 1+2;

    int N<T>()
        where T : class => 3+4;
}
```

## Decisions

### A wrap at the arrow of an `async` method kept for its task type is joined

The maintainer answered question 1 with A: a wrap directly in front of or behind the `=>` of an `async` method or local function is joined when its expression body is kept because its return type is an alias or a custom task type. A wrap inside the expression stays, as it does behind a property's arrow.

### The join holds whatever kept the body

The maintainer answered question 2 with A: the join applies to every member arrow the formatter keeps, whatever kept it. This covers methods, local functions, constructors, finalizers, operators, and conversion operators. A branch of a conditional group that the build does not compile stays as written.

### One requirement carries the join

FMT-BREAK-026 is widened to every member that can hold an expression body, instead of a second requirement keyed on FMT-STRUCT-025 or FMT-STRUCT-007. The reasons a body is kept are named in it only as explanation, so a reason added later needs no change of the layout rule.

## Alternatives considered

- **Keep every wrap at the arrow of a kept method as written (question 1, B)** — rejected by the maintainer: an `async` method that keeps its arrow only because the formatter cannot see its task type would look different from every other expression-bodied member.
- **Join only the `async` case of FMT-STRUCT-025 (question 2, B)** — rejected by the maintainer: the next reason a body is kept would reopen the question, and a property in the same conditional-group shape is already joined.
- **A separate requirement keyed on FMT-STRUCT-025 and FMT-STRUCT-007** — rejected: it would list the reasons instead of stating the layout of the arrow once, and it would leave out a body kept by a code fix's kept part.
