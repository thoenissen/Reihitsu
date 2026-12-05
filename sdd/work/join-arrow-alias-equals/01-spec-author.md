Role: spec author
Commit: 3d1d3e4
Verdict: #1648: shape question; #1863: shape question; #1646: shape question

The full draft is not written yet: for each issue, the answer decides both whether intended behavior changes at all (option A or B against today's output, which is the issues' option B for #1863 and #1646) and how far the requirement reaches (a sibling body kind or a second gap of the same token). Every Before below is today's output at 3d1d3e4, produced with `scripts/format.sh`; every After was formatted twice and is a fixpoint, and every input and output compiles (see *Whole run*). The prompt carried no intended fix or suspected cause beyond the issues and the coordinator notes; the notes were verified, not taken as given.

## thoenissen/Reihitsu#1648

### Changed requirements

_None yet_ — written on the answer to question 1. On A or B, FMT-BREAK-041's list gains the gap in front of a lambda's `=>` (for every lambda on A, for a lambda with an expression body on B); FMT-UNSUP-017 then names that gap too, since the join must not meet a comment (today a comment there is formatted and keeps the arrow on its line, FMT-BREAK-001).

### Examples for the tests

_Not yet._

### Examples checked

Question 1: input, Before, After A and After B formatted with `scripts/format.sh` (After A and B: twice, unchanged both times); `scripts/compile-fixture.sh` compiles all four.

### Output questions

The coordinator note is right: the gap *behind* a lambda's `=>` is already joined (FMT-BREAK-041), so the issue's Before (`=>` and `1` each alone) is outdated; today `=>` and the body stand together on a continuation line below the parameter list. A lambda inside an argument list is already joined on both sides of the arrow (FMT-BREAK-015 joins wraps inside a list element), and a switch arm's `=>` is already joined onto its pattern (FMT-BREAK-041). The shape part of the question: does the join cover a lambda with a block body as well?

**1 · Formatter — a lambda's `=>` written below its parameter list**

Input:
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

Before (`main`):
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

After, A (recommended) — the arrow joins the parameter list's line for every lambda, whatever its body:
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

After, B — only a lambda with an expression body is joined; a lambda with a block body keeps its arrow on its own line:
```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = () => 1;
        Func<int, int> g = x => x + 1;
        Func<int, int> h = x
            =>
                           {
                               return x;
                           };
    }
}
```

After, C: unchanged (Before).

Why A: the arrow belongs to the parameter list whatever the body is, a lambda in an argument list and a switch arm's arrow already join this way, and the block then gets the layout it has when written as `x => {`.

### Internal choices

_None yet._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1863

### Changed requirements

_None yet_ — written on the answer to question 2. On A, FMT-BREAK-026 is widened from properties and indexers to accessors (both gaps of the arrow); on B, only the gap in front of the arrow. No refusal is needed: a comment in either gap of an accessor's arrow is already refused (FMT-UNSUP-012, FMT-UNSUP-013).

### Examples for the tests

_Not yet._

### Examples checked

Question 2: input, After A and After B formatted with `scripts/format.sh` (the input is unchanged by it, which is the Before; After A and B: twice, unchanged both times); `scripts/compile-fixture.sh` compiles all three.

### Output questions

The coordinator note is right: the issue's Before (`=>` in the accessor keyword's column) is outdated; today the arrow keeps its own line with a continuation indent, which is the issue's option B. The issue shows only the gap in front of the arrow; the gap behind it (`set =>⏎_v = value;`) is not joined today either, and that is the shape part of the question. The list of accessors in A and B is complete: `get`, `set`, `init`, `add`, and `remove`, of a property, an indexer, or an event.

**2 · Formatter — an accessor's `=>` or its expression written on a line of its own**

Input:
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

Before (`main`): unchanged — the input as written.

After, A (recommended) — the arrow and the start of its expression join the accessor keyword's line:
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

After, B — only the arrow joins the keyword's line; an expression written below the arrow stays there:
```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get => _v;
        set =>
            _v = value;
    }

    event Action E
    {
        add => _h += value;
        remove => _h -= value;
    }
}
```

After, C: unchanged (Before).

Why A: it is the one-line layout a property's and an indexer's arrow already get, and the form the formatter itself writes when it turns an accessor body into an arrow (`get => _v;`).

### Internal choices

_None yet._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1646

### Changed requirements

_None yet_ — written on the answer to question 3. On A, FMT-BREAK-016's list gains the `=` of a using alias (both gaps, as for every other `=` it names); on B, only the gap in front of the `=`. A comment behind the `=` is already refused (FMT-UNSUP-022); one in front of it keeps the `=` on its line (FMT-BREAK-001), as for a declarator's `=`.

### Examples for the tests

_Not yet._

### Examples checked

Question 3: input, After A and After B formatted with `scripts/format.sh` (the input is unchanged by it, which is the Before; After A and B: twice, unchanged both times); `scripts/compile-fixture.sh` compiles all three.

### Output questions

The coordinator note is right: the issue's Before (`= System.String;` at column 0) is outdated; today the `=` line keeps a continuation indent, which is the issue's option B. The issue shows only the gap in front of the `=`; the gap behind it (`using Other =⏎System.Text.StringBuilder;`) is not joined today either, and that is the shape part of the question. A and B cover every using alias, also with `global` and inside a namespace.

**3 · Formatter — the `=` of a using alias, or its target, written on the next line**

Input:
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

Before (`main`): unchanged — the input as written.

After, A (recommended) — the `=` and the start of the target join the alias name's line:
```csharp
using Alias = System.String;
using Other = System.Text.StringBuilder;

namespace N
{
    using Inner = System.Int32;
}
```

After, B — only the `=` joins the name's line; a target written below the `=` stays there:
```csharp
using Alias = System.String;
using Other =
    System.Text.StringBuilder;

namespace N
{
    using Inner = System.Int32;
}
```

After, C: unchanged (Before).

Why A: an alias names a type with `=` as a declarator names a value, and every other `=` keeps its name, the `=`, and the value on one line.

### Internal choices

_None yet._

### Follow-up candidates

**Formatter — a wrap behind `global` or behind `using static` in a using directive.** Outside the run's issues (neither token is an `=` or an arrow). Reachable through the CLI and whole-document formatting.

Input:
```csharp
global
    using System;
using static
    System.Math;
```

Real output (`main`): unchanged — each directive keeps its wrap, and its second line a continuation indent.

Why it looks wrong: a directive that names one namespace or type is a one-line declaration; the wrap carries no meaning, and the modifier gaps of a member declaration are already joined (FMT-BREAK-041).

Requirement IDs: FMT-BREAK-041 (its modifier gaps cover declarations, not using directives), FMT-INDENT-034.

Readings — A (recommended), joined:
```csharp
global using System;
using static System.Math;
```

B: unchanged, as today.

Recommendation: A, as an `agent-filed` follow-up issue carrying this question.

## Whole run

- Fixtures: `/tmp/jaae/q/in`, `/tmp/jaae/q/afterA`, `/tmp/jaae/q/afterB` (one file per question). `scripts/format.sh` on a copy of each, twice: `in` gives the Before blocks above; `afterA` and `afterB` are unchanged by both runs apart from the final newline the formatter drops. `scripts/compile-fixture.sh` on each directory: `3 fixture(s) — 3 compiled, 0 with errors`.
- Internal choice for the full draft (recommended, to be confirmed by the lead): one change doc, `sdd/changes/2026-12/join-arrow-alias-equals.md`, covering all three issues, since they share one cause — a token that starts its own line, an arrow or an alias `=`, is not joined onto the line of the code it belongs to. Alternative: one change doc per issue.
- The code fixes that format an affected node, with their changed results, are named in the full draft (role step 7), once the answers fix what changes.
