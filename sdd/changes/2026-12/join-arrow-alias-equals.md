# A lambda's arrow, an accessor's arrow, and a using alias's `=` join their line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-016, FMT-BREAK-026, FMT-BREAK-041, FMT-UNSUP-017, FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-INDENT-034 (clarified), FMT-PIPE-014 (clarified), FMT-UNSUP-013 (clarified), FMT-UNSUP-022 (rationale only) |
| Depends on | [continuation-join.md](../2026-11/continuation-join.md), [continuation-indent.md](../2026-11/continuation-indent.md) |

## What

Three tokens that the author wrote at the start of a line of their own now join the line of the code they belong to:

- **A lambda's `=>`** joins the line of the lambda's parameter list — the parameter of a simple lambda, or the `)` of a parenthesized lambda's parameter list — whatever the lambda's body (FMT-BREAK-041). The gap behind the `=>` of a lambda with an expression body was already joined; a lambda with a block body keeps its block below the arrow, aligned as FMT-INDENT-028 states.
- **An accessor's `=>`** and the start of its expression join the line of the accessor's keyword, for every `get`, `set`, `init`, `add`, and `remove` accessor of a property, an indexer, or an event (FMT-BREAK-026), as the arrow of a property and an indexer already did.
- **A using alias's `=`** and the start of its target join the line of the alias name, also with `global` and inside a namespace (FMT-BREAK-016), as the `=` of a declarator already did.

A comment, a directive, or disabled text between the last token of a lambda's parameter list and its `=>` is declared unsupported (FMT-UNSUP-017), also on one line (`x /* c */ => x`): the formatter leaves a file that holds one unchanged and reports it, and every code fix whose formatted node holds one is withheld (SHARED-FIX-010). A comment above the statement stays supported. A comment in front of a using alias's `=` is not refused: the join is not made across it (FMT-BREAK-001), and the `=` keeps its line, a continuation line (FMT-INDENT-034), as the `=` of a declarator does. A comment in either gap of an accessor's arrow, and behind a using alias's `=`, was already refused (FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-022).

## Why

Each of the three tokens belongs to the code in front of it. Standing alone at the start of a line, an arrow or an alias's `=` reads like the start of a new statement or directive, and the formatter lays out the other members of the same family on one line: the arrow of a property, an indexer, and a switch arm, the arrow of a lambda inside an argument list, and the `=` of every declarator, property, enum member, parameter, anonymous-object member, and `let` clause (FMT-PIPE-014). Since the continuation indent (FMT-INDENT-034), these three tokens were kept on their own line, indented one level; the maintainer chose the join for each (thoenissen/Reihitsu#1648, thoenissen/Reihitsu#1863, thoenissen/Reihitsu#1646). Every other gap the line-break phase joins around an arrow refuses a comment, a directive, or disabled text — in front of a switch arm's `=>`, behind the `=>` of a lambda with an expression body, and on both sides of a member's or an accessor's `=>` — so the maintainer declared the new gap in front of a lambda's `=>` as well, rather than leave its `=>` alone on a continuation line behind a comment.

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

### A comment, a directive, or disabled text in front of a lambda's `=>`

Every *After* below that says "refused" means: the file is unchanged, the CLI reports `error: <file>(<line>,<column>): unsupported syntax: a comment or directive in front of the => of a lambda. The file was left unchanged.` with the position of the first comment, directive, or disabled text in the gap, and exits with code 2.

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = x // add one
            => x + 1;
        Func<int, int> b = x
            // add one
            => x + 1;
        Func<int, int> c = x /* add one */ => x + 1;
        // add one
        Func<int, int> d = x
            => x + 1;
    }
}
```

Before (`main`): `a`, `b`, and `c` keep their arrow where it is written, and FMT-BLANK-011 puts a blank line above the comment of `b`.

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = x // add one
            => x + 1;
        Func<int, int> b = x

            // add one
            => x + 1;
        Func<int, int> c = x /* add one */ => x + 1;

        // add one
        Func<int, int> d = x
            => x + 1;
    }
}
```

After: refused at `(7,30)`. `c` alone, on one line, is refused as well. `d` alone, whose comment stands above the statement, is formatted:

```csharp
using System;

class C
{
    void M()
    {
        // add one
        Func<int, int> d = x => x + 1;
    }
}
```

The same holds inside an argument list and for a directive in the gap:

```csharp
using System;

class C
{
    void N(Func<int, int> f)
    {
    }

    void M()
    {
        N(x // add one
            => x + 1);
        Func<int, int> e = (int x)
#if DEBUG
            => x;
#else
            => -x;
#endif
    }
}
```

Before (`main`): the arrow behind the comment aligns in the argument's column, and the conditional group keeps its arrows.

```csharp
using System;

class C
{
    void N(Func<int, int> f)
    {
    }

    void M()
    {
        N(x // add one
          => x + 1);

        Func<int, int> e = (int x)
#if DEBUG
            => x;
#else
            => -x;
#endif
    }
}
```

After: refused at `(11,13)`. `e` alone is refused in every build: at `#if DEBUG` where `DEBUG` is defined, and at the disabled text and `#else` where it is not.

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

Every code fix whose formatted node holds a comment, a directive, or disabled text in front of a lambda's `=>` is withheld (SHARED-FIX-010); its diagnostic stays. RH5205 formats the lambda:

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> h = x // c
            =>
            {
                return x;
            };
    }
}
```

Before (`main`, `scripts/apply-fix.sh RH5205`): the fix is offered and aligns the block under `x`, the `=>` kept on its line.

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> h = x // c
            =>
                           {
                               return x;
                           };
    }
}
```

After: no fix offered; the diagnostic stays. RH5417 formats the member that holds such a lambda:

```csharp
using System;

class C
{
    void M() { Func<int, int> f = x /* c */ => x + 1; }
}
```

Before (`main`, `scripts/apply-fix.sh RH5417`): the fix is offered and gives

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> f = x /* c */ => x + 1;
    }
}
```

After: no fix offered; the diagnostic stays. The same holds for RH5404, which formats a type, and for every other fix that formats through the formatter wherever the node it formats holds the shape.

No code fix result changes for a using alias: the RH7201–RH7207 fixes organize a using block through an entry point that runs the using-directive phase alone (FMT-PIPE-030), and no other fix formats a node that holds a using directive.

No diagnostic and no rule page changes: the fixes above lose their action only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix"). RH5104 (`Comments must be on their own line`) still reports the comments of `a` and `c` in the first example above, and its fix, which does not format through the formatter, is offered as before: it moves each comment above its statement (`// add one⏎Func<int, int> a = x⏎=> x + 1;`, `/* add one */⏎Func<int, int> c = x => x + 1;`), which takes the comment out of the gap. Analyzers do not consult the precheck.

## Decisions

### The three joins (maintainer, this run)

Asked with the inputs above, the maintainer chose option A for each question ("1A 2A 3A"):

1. A lambda's `=>` joins the line of its parameter list for every lambda, also one with a block body — not only a lambda with an expression body (B), and not left as written (C).
2. An accessor's `=>` and the start of its expression both join the accessor keyword's line, for every accessor kind — not only the gap in front of the arrow (B), and not left as written (C).
3. A using alias's `=` and the start of its target both join the alias name's line, also with `global` and inside a namespace — not only the gap in front of the `=` (B), and not left as written (C).

### A comment in front of a lambda's `=>` is unsupported (maintainer, escalation 10)

The run first planned to leave a comment in front of a lambda's `=>` supported: FMT-BREAK-001's refusal would keep the `=>` on a continuation line behind it, the layout `main` gives. The skeptic showed that this needs a refusal of its own in the join that owns FMT-BREAK-041's gaps, which refuses nothing because the precheck refuses every other gap of its list, and three exception clauses in the specs for this one gap; and that the maintainer had rejected, for FMT-BREAK-041's gaps, keeping the join refusal and leaving the lines a comment keeps as continuation lines ([continuation-join.md](../2026-11/continuation-join.md)). Asked with the examples under *Visible output changes*, the maintainer chose to declare the shape in this run (option A):

- the shape is a comment — `//`, `/* */`, `///`, or `/** */`, in every documentation mode — a preprocessor directive, or disabled text between the last token of a lambda's parameter list and its `=>`, in the trailing trivia of that token or the leading trivia of the `=>`, whatever the lambda's body, and also on one line (`x /* c */ => x`);
- the formatter leaves a file that holds it unchanged and reports it, with the reason `a comment or directive in front of the => of a lambda`, and every code fix whose formatted node holds it is withheld, RH5205, RH5404, and RH5417 among them;
- a comment above the statement stays supported, and so does one inside a parenthesized lambda's parameter list in front of its last token.

The shape is a row of FMT-UNSUP-017, the requirement of the gaps FMT-BREAK-041 joins, not a requirement of its own: the gap is one more gap of that list, it is stated in the one place the precheck and the join read their gaps from, and its reason pairs with the rows for the gap behind a lambda's `=>` and the gap in front of a switch arm's `=>`.

### The code-fix results (maintainer, this run)

Asked with the RH5205 and RH5417 examples under *Visible output changes*, the maintainer accepted both results as listed (option A): RH5205's fix joins `x =>` as whole-document formatting does, and RH5417's fix joins a sibling accessor's wrapped arrow as whole-document formatting does.

### Where the requirements live

The lambda's gap is one more gap of FMT-BREAK-041, which already joins the gap behind a lambda's `=>`, and its refusal one more row of FMT-UNSUP-017; the accessor's arrow widens FMT-BREAK-026, the one-line rule of a member's arrow; the alias's `=` joins the list of `=` tokens of FMT-BREAK-016. No requirement is added. FMT-BREAK-015 names the new gap among those FMT-BREAK-041 owns inside a list element, FMT-BREAK-031 names the accessor's arrow among its joins, and FMT-UNSUP-013 sends a comment in front of a lambda's `=>` to FMT-UNSUP-017; these are clarifications.

## Special cases

The declaration is measured against the run's plan without it: the join of FMT-BREAK-041 and the specs as the first draft of this change wrote them. On `main`, no code joins the gap outside an argument list, so no code there handles a comment in it.

### Deleted

- The refusal the join of the gap in front of a lambda's `=>` would need: `ContinuationJoinRewriter`, which owns FMT-BREAK-041's joins, refuses no gap, because the precheck refuses a comment, a directive, or disabled text in every other gap of its list (FMT-UNSUP-017), and `LineBreakTriviaUtilities.JoinGaps` joins every gap it is given. Without the declaration, this one gap would need a call of `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in that rewriter, or the join would write `x // c=> x + 1` and comment out code. With it, the gap is one more `JoinedGap` that the precheck and the join both read from `JoinedGapUtilities.GetGap`, and the join stays without a refusal.
- Spec text: FMT-BREAK-041's exception that the gap in front of a lambda's `=>` is joined but refused by no requirement, its statement that FMT-BREAK-001 has to refuse the join there, and the comment case of its lambda example; FMT-INDENT-034's exception that a `=>` kept behind a comment in front of it starts a continuation line; FMT-UNSUP-013's statement that no requirement refuses a comment there; FMT-UNSUP-017's listing of `() /* c */ => 1` among the comments outside its gaps.

### Checked and kept

- `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and FMT-BREAK-001's refusal: the joins of the phase whose gaps the precheck does not refuse use it, such as the gap in front of a declarator's or a using alias's `=` (`LineBreakAssignmentRewriter`, FMT-BREAK-016), the joins of a list, of a chain, and of a constraint clause (`LineBreakListRewriter`, `ChainLineBreakRewriter`, `GenericConstraintLineBreakRewriter`).
- `ListElementInteriorJoinRewriter.CanJoin` and its refusal: they serve every other wrap inside a list element. The rewriter leaves every gap `JoinedGapUtilities.GetGap` names to its owner (`IsOwnedGap`), so the gap in front of a lambda's `=>` inside an argument, which it joined until now, passes to `ContinuationJoinRewriter`.
- FMT-INDENT-034's continuation indent: it places every other line a comment keeps, such as a `=>` kept behind a comment in front of a using alias's `=` or a declarator's `=`.
- `LambdaAlignmentContributor`: its anchor for a block body is the parameter, the `(`, or the `async`, which the gap does not touch, and it holds no case for a comment.
- The documentation-comment phase's handling of a `///` written behind code (`DocumentationCommentUtilities.IsWrittenBehindSource`): it serves every token, not this gap.
- FMT-BLANK-011's blank line above a comment on a line of its own: it serves every such comment.
- RH5104's analyzer and fix: analyzers do not consult the precheck, and its fix moves the comment out of the gap without formatting through the formatter.

## Alternatives considered

- **Join only a lambda with an expression body** (option B of question 1) — rejected by the maintainer: the arrow belongs to the parameter list whatever the body is.
- **Join only the gap in front of an accessor's arrow or a using alias's `=`** (option B of questions 2 and 3) — rejected by the maintainer: a property's arrow and a declarator's `=` join both gaps.
- **Keep the token on its own line with the continuation indent** (option C, the output of `main`) — rejected by the maintainer.
- **Leave a comment in front of a lambda's `=>` supported, the `=>` kept on a continuation line** (the run's first plan) — rejected by the maintainer: it needs a refusal of its own in the join and three exception clauses, and it leaves this the one arrow gap the formatter joins without refusing a comment there.
- **A requirement of its own for the lambda's gap** — not chosen: the gap is one of FMT-BREAK-041's, whose refusals FMT-UNSUP-017 lists in one table read from one place.
- **One change doc per issue** — not chosen: the three share one cause, a token at the start of its own line that is not joined onto the code it belongs to.
