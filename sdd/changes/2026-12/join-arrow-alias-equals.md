# A lambda's arrow, an accessor's arrow, and a using alias's `=` join their line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-016, FMT-BREAK-026, FMT-BREAK-041, FMT-INDENT-034 (clarified), FMT-PIPE-014 (clarified), FMT-UNSUP-013 and FMT-UNSUP-022 (rationale only) |
| Depends on | [continuation-join.md](../2026-11/continuation-join.md), [continuation-indent.md](../2026-11/continuation-indent.md) |

## What

Three tokens that the author wrote at the start of a line of their own now join the line of the code they belong to:

- **A lambda's `=>`** joins the line of the lambda's parameter list — the parameter of a simple lambda, or the `)` of a parenthesized lambda's parameter list — whatever the lambda's body (FMT-BREAK-041). The gap behind the `=>` of a lambda with an expression body was already joined; a lambda with a block body keeps its block below the arrow, aligned as FMT-INDENT-028 states.
- **An accessor's `=>`** and the start of its expression join the line of the accessor's keyword, for every `get`, `set`, `init`, `add`, and `remove` accessor of a property, an indexer, or an event (FMT-BREAK-026), as the arrow of a property and an indexer already did.
- **A using alias's `=`** and the start of its target join the line of the alias name, also with `global` and inside a namespace (FMT-BREAK-016), as the `=` of a declarator already did.

A comment in front of a lambda's `=>` or in front of a using alias's `=` is not refused: the join is not made across it (FMT-BREAK-001), and the token keeps its line, a continuation line (FMT-INDENT-034). A comment in either gap of an accessor's arrow, and behind a using alias's `=`, was already refused (FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-022).

## Why

Each of the three tokens belongs to the code in front of it. Standing alone at the start of a line, an arrow or an alias's `=` reads like the start of a new statement or directive, and the formatter lays out the other members of the same family on one line: the arrow of a property, an indexer, and a switch arm, the arrow of a lambda inside an argument list, and the `=` of every declarator, property, enum member, parameter, anonymous-object member, and `let` clause (FMT-PIPE-014). Since the continuation indent (FMT-INDENT-034), these three tokens were kept on their own line, indented one level; the maintainer chose the join for each (thoenissen/Reihitsu#1648, thoenissen/Reihitsu#1863, thoenissen/Reihitsu#1646).

## Visible output changes

Every *before* below is the output of `main` (4ed267c), produced with `scripts/format.sh` or `scripts/apply-fix.sh`.

### A lambda's `=>` below its parameter list

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = ()
            =>
            1;
        Func<int, int> g = x
            => x + 1;
        Func<int, int> h = x
            => {
                return x;
            };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = ()
            => 1;
        Func<int, int> g = x
            => x + 1;
        Func<int, int> h = x
            =>
                           {
                               return x;
                           };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = () => 1;
        Func<int, int> g = x => x + 1;
        Func<int, int> h = x =>
                           {
                               return x;
                           };
    }
}
```

### An accessor's `=>` or its expression on a line of its own

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get
            => _v;
        set =>
            _v = value;
    }

    event Action E
    {
        add
            => _h += value;
        remove
            => _h -= value;
    }
}
```

Before: unchanged — the input as written.

After:

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get => _v;
        set => _v = value;
    }

    event Action E
    {
        add => _h += value;
        remove => _h -= value;
    }
}
```

### A using alias's `=` or its target on the next line

```csharp
using Alias
    = System.String;
using Other =
    System.Text.StringBuilder;

namespace N
{
    using Inner
        = System.Int32;
}
```

Before: unchanged — the input as written.

After:

```csharp
using Alias = System.String;
using Other = System.Text.StringBuilder;

namespace N
{
    using Inner = System.Int32;
}
```

### Code fixes

A code fix formats its node as whole-document formatting does, so every fix whose formatted node holds one of these gaps joins it in its result. The fixes that format a lambda or a member with accessors are among them; the two below are the direct cases.

RH5205 (statement lambda opening braces should be aligned) formats the lambda whose brace it reports:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> h = x
            =>
            {
                return x;
            };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> h = x
            =>
                           {
                               return x;
                           };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> h = x =>
                           {
                               return x;
                           };
    }
}
```

RH5417 (function and accessor body braces must not share a line) formats the member that holds the reported accessor, so a sibling accessor's wrapped arrow joins too:

```csharp
class C
{
    private int _v;

    int V
    {
        get
            => _v;
        set { _v = value; }
    }
}
```

Before:

```csharp
class C
{
    private int _v;

    int V
    {
        get
            => _v;
        set
        {
            _v = value;
        }
    }
}
```

After:

```csharp
class C
{
    private int _v;

    int V
    {
        get => _v;
        set
        {
            _v = value;
        }
    }
}
```

No code fix result changes for a using alias: the RH7201–RH7207 fixes organize a using block through an entry point that runs the using-directive phase alone (FMT-PIPE-030), and no other fix formats a node that holds a using directive.

No diagnostic and no rule page changes.

## Decisions

### The three joins (maintainer, this run)

Asked with the inputs above, the maintainer chose option A for each question ("1A 2A 3A"):

1. A lambda's `=>` joins the line of its parameter list for every lambda, also one with a block body — not only a lambda with an expression body (B), and not left as written (C).
2. An accessor's `=>` and the start of its expression both join the accessor keyword's line, for every accessor kind — not only the gap in front of the arrow (B), and not left as written (C).
3. A using alias's `=` and the start of its target both join the alias name's line, also with `global` and inside a namespace — not only the gap in front of the `=` (B), and not left as written (C).

### No refusal for a comment in front of a lambda's `=>` (lead, this run)

A comment in front of a lambda's `=>` is not declared unsupported. Declaring a shape must delete a special case (`sdd/policy.md`, *Special cases do not grow the source*), and it would delete none: FMT-BREAK-001's general refusal of a join across a comment, which the other joins of the line-break phase need as well, already keeps the arrow on its own line. That layout is the one `main` gives the input today.

### Where the requirements live

The lambda's gap is one more gap of FMT-BREAK-041, which already joins the gap behind a lambda's `=>`; the accessor's arrow widens FMT-BREAK-026, the one-line rule of a member's arrow; the alias's `=` joins the list of `=` tokens of FMT-BREAK-016. No requirement is added.

## Alternatives considered

- **Join only a lambda with an expression body** (option B of question 1) — rejected by the maintainer: the arrow belongs to the parameter list whatever the body is.
- **Join only the gap in front of an accessor's arrow or a using alias's `=`** (option B of questions 2 and 3) — rejected by the maintainer: a property's arrow and a declarator's `=` join both gaps.
- **Keep the token on its own line with the continuation indent** (option C, the output of `main`) — rejected by the maintainer.
- **Declare a comment in front of a lambda's `=>` unsupported** — rejected: it deletes no special case.
- **One change doc per issue** — not chosen: the three share one cause, a token at the start of its own line that is not joined onto the code it belongs to.
