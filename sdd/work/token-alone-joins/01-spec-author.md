Role: spec author
Commit: 6713b47
Verdict: shape question

The issue comments that record a "maintainer decision, 1.9.0 question round" carry the agent footer, so they are proposals, not answers (`00-lead.md`); every question below is open. No spec or change doc is written yet: the questions decide the shape of all three requirements, so the full draft waits for the answers (role file, *Before the full draft*).

Every *Before* below is today's output of `scripts/format.sh` on `main` (a3b5b25 + run commits, no code changed), run on fixtures under `/tmp/tok-sa/`. Every *After* of a join option is the output of `scripts/format.sh` on the input written with the gap already joined, so it holds every other phase's decision as it stands today. Inputs carry an author's continuation indent (four spaces deeper) where they wrap; the formatter does not write it except where a *Before* shows it.

## thoenissen/Reihitsu#2103

### Output questions

**1 · Formatter · `yield` and its `return` or `break` on two lines** (the issue's question)

Input:
```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M()
    {
        yield
            return 1;
        yield
            break;
    }
}
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M()
    {
        yield return 1;
        yield break;
    }
}
```

After, B: unchanged, as today.

Why A: the two keywords are one statement keyword; a blank line between them is joined alike (`yield⏎⏎break;` → `yield break;`), as every other joined gap is.

**2 · Formatter · the other keyword pairs that open one statement or directive, split over two lines** (neighbours of question 1)

These are all the keyword pairs of a statement or directive head that the formatter leaves split today; the list is complete. `await⏎foreach`, `await⏎using`, `ref⏎readonly`, `record⏎struct`, and `record⏎class` are already joined today and are not in question. `else⏎if` is not a pair: the `if` is a statement of its own.

| Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| `goto⏎case 2;` in a switch section | unchanged; the section is multi-line, so it gets braces: `case 1:⏎{⏎goto⏎case 2;⏎}` | `case 1:⏎goto case 2;` (no braces: the section is one line) | as A | unchanged, as today |
| `goto⏎default;` in a switch section | as the row above | `case 2:⏎goto default;` | as A | unchanged |
| `extern⏎alias Foo;` | `extern⏎alias Foo;` with `alias` at column 0 | `extern alias Foo;` | unchanged | unchanged |
| `global⏎using System;` | unchanged | `global using System;` | unchanged | unchanged |
| `using⏎static System.Math;` | unchanged | `using static System.Math;` | unchanged | unchanged |
| `using⏎X = System.Text;` | unchanged | `using X = System.Text;` | unchanged | unchanged |

Whole-file view of the `goto` rows, input:
```csharp
class C
{
    void N(int x)
    {
        switch (x)
        {
            case 1:
                goto
                    case 2;
            case 2:
                goto
                    default;
            default:
                break;
        }
    }
}
```

Before (`main`):
```csharp
class C
{
    void N(int x)
    {
        switch (x)
        {
            case 1:
                {
                    goto
                        case 2;
                }

            case 2:
                {
                    goto
                        default;
                }

            default:
                break;
        }
    }
}
```

After, A and B:
```csharp
class C
{
    void N(int x)
    {
        switch (x)
        {
            case 1:
                goto case 2;
            case 2:
                goto default;
            default:
                break;
        }
    }
}
```

Why A: each pair is one keyword of its statement or directive, exactly like `yield return`, and `extern` alone at the start of a line with `alias` at column 0 is the same token-alone shape the run removes.

**3 · Formatter · a comment or directive between the two keywords** (the gaps joined under questions 1 and 2)

Input:
```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M()
    {
        yield // c
            return 1;
        yield /* c */ break;
    }
}
```

Before (`main`): unchanged.

After, A (recommended): the input unchanged, and the file is refused:
```text
error: <path>(7,15): unsupported syntax: a comment or directive between the keywords of yield return, yield break, goto case, or goto default. The file was left unchanged.
```
Every code fix that formats a node holding the comment — the yield statement or a node around it, such as RH5019's fix on the statement — is no longer offered on that code. Declared in this work. (The reason names the pairs questions 1 and 2 join; a directive head of question 2 gets the same refusal.)

After, B: the join is refused where the gap holds the comment or directive, and the line break stays: `yield // c⏎return 1;` unchanged; `yield /* c */ break;` unchanged (one line).

Why A: every other joined keyword gap — `yield return /* c */ x;`, `await /* c */ t`, `return // c⏎x;` — is refused the same way, so a comment never decides whether a statement head is laid out.
Special cases it deletes: none that exist today; it spares the new join a comment guard, as the earlier declared gaps did.

## thoenissen/Reihitsu#2104

### Output questions

**4 · Formatter · a range operator `..` on its own line or wrapped outside a list** (the issue's question)

The rows show both sides of the boundary: every wrapped place of a range expression's `..`. Ranges inside an argument list or an element access (`N(1⏎..⏎2)`, `xs[1⏎..⏎2]`) are already joined today to `N(1..2)` and `xs[1..2]` and are not in question. The list is complete for range expressions.

| Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| `var r = 1⏎    ..⏎    2;` | unchanged | `var r = 1..2;` | `var r = 1⏎        ..2;` (`..` under the `1`, as a binary operator) | unchanged |
| `var a = 1⏎    ..2;` | unchanged | `var a = 1..2;` | `var a = 1⏎        ..2;` | unchanged |
| `var b = 1..⏎    2;` | unchanged | `var b = 1..2;` | `var b = 1⏎        ..2;` | unchanged |
| `var c = ..⏎    2;` (no left operand) | unchanged | `var c = ..2;` | `var c = ..2;` | unchanged |
| `var d = 1⏎    ..;` (no right operand) | unchanged | `var d = 1..;` | `var d = 1..;` | unchanged |
| `var j = (1⏎    ..⏎    2);` | unchanged | `var j = (1..2);` | `var j = (1⏎         ..2);` | unchanged |

Whole-file view of the first row, input:
```csharp
class C
{
    void M()
    {
        var r = 1
            ..
            2;
    }
}
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
class C
{
    void M()
    {
        var r = 1..2;
    }
}
```

After, B:
```csharp
class C
{
    void M()
    {
        var r = 1
                ..2;
    }
}
```

After, C: unchanged.

Why A: the range operator is written without spaces (`1..2`), so it reads as one operand, not as an operator chain to wrap; it is already joined inside an index and an argument list.

**5 · Formatter · the `..` of a spread element and of a slice pattern, split from what follows** (neighbours of question 4: the same token, other constructs)

Input:
```csharp
class C
{
    void M(int[] xs, object o)
    {
        int[] g = [1, ..
            xs];
        var h = o is [1, ..
            var rest];
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int[] xs, object o)
    {
        int[] g = [
                      1,
                      ..
                          xs
                  ];
        var h = o is [
                         1,
                         ..
                             var rest
                     ];
    }
}
```

After, A (recommended) — the `..` joins what follows; the list stays one element per line, because it was written over several lines:
```csharp
class C
{
    void M(int[] xs, object o)
    {
        int[] g = [
                      1,
                      ..xs
                  ];
        var h = o is [
                         1,
                         ..var rest
                     ];
    }
}
```

After, B: unchanged from today.

Why A: `..xs` and `..var rest` are one element each, and `..` alone on its line is the shape the run removes. `..var rest` without a space is today's output for that pattern written on one line; its spacing is not in question here.

**6 · Formatter · a comment or directive next to a range's `..`** (the gaps joined under question 4, and under question 5 if chosen)

Input:
```csharp
class C
{
    void M()
    {
        var r = 1 /* c */ ..2;
        var s = 1.. // c
            2;
    }
}
```

Before (`main`):
```csharp
class C
{
    void M()
    {
        var r = 1 /* c */..2;
        var s = 1.. // c
            2;
    }
}
```

After, A (recommended): the input unchanged, and the file is refused:
```text
error: <path>(5,19): unsupported syntax: a comment or directive next to the .. of a range. The file was left unchanged.
```
Every code fix that formats a node holding the comment is no longer offered on that code. Declared in this work. The first line, a comment on one line with no line break, is refused too, as the other joined gaps are on any line.

After, B: the join is refused where the gap holds the comment or directive; both lines stay as today's output shows.

Why A: every other joined operator gap — a prefix operator, a binary operator's right operand, a postfix `++` — is refused the same way, on any line.
Special cases it deletes: none that exist today; it spares the new join a comment guard.

## thoenissen/Reihitsu#2108

### Output questions

**7 · Formatter · which `;` that ends a declaration or a directive is joined onto the line in front of it** (the issue's question, with its neighbours)

Already joined today and not in question: a field, an event field, a delegate, a property with an initializer, an accessor without a body (`get⏎;`), and every statement's `;`. A type's `;` behind its `}` (`class F { }⏎;`) is removed by the formatter today and not in question. An empty statement's `;` keeps its line under every option. The rows are complete: they are every other `;` that ends a declaration or a directive.

| Row | Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| a | `using System⏎    ;` (also `global`, `static`, alias) | unchanged | `using System;` | as A | as A |
| b | `extern alias Foo⏎    ;` | `extern alias Foo⏎;` (`;` moves to column 0) | `extern alias Foo;` | as A | unchanged, as today |
| c | `namespace N⏎    ;` | unchanged | `namespace N;` | as A | unchanged |
| d | a method without a body — abstract, interface, extern, partial: `public abstract void M()⏎        ;` | unchanged | `public abstract void M();` | as A | as A |
| e | a constructor, finalizer, operator, or conversion without a body: `public extern C()⏎        ;` | unchanged | `public extern C();` | as A | unchanged |
| f | a type declared with `;` — record, record struct, class, struct, interface, union: `record R(int X)⏎    ;`, `class D⏎    ;` | unchanged | `record R(int X);`, `class D;` | as A | `record R(int X);` only for a record; others unchanged |
| g | the `;` behind an expression body the formatter keeps — property, indexer, accessor, and a method kept with its arrow: `public int P => 1⏎        ;`, `add => M()⏎            ;` | unchanged; RH5401 and RH5419 report the wrapped property or indexer and offer no fix | `public int P => 1;`, `add => M();`; RH5401 and RH5419 then offer their fix on such a property or indexer, with that output | unchanged, as today | unchanged |
| h | a local function without a body: `static extern void X()⏎            ;` | unchanged | `static extern void X();` | as A | unchanged |

Whole-file view, input:
```csharp
extern alias Foo
    ;
using System
    ;

namespace N
    ;

abstract class C
{
    public abstract void M()
        ;

    public extern C()
        ;

    public int P => 1
        ;

    public event Action E
    {
        add => M()
            ;
        remove => M()
            ;
    }
}

record R(int X)
    ;

class D
    ;
```

Before (`main`): unchanged, except that the first `;` moves to column 0.

After, A (recommended):
```csharp
extern alias Foo;
using System;

namespace N;

abstract class C
{
    public abstract void M();

    public extern C();

    public int P => 1;

    public event Action E
    {
        add => M();
        remove => M();
    }
}

record R(int X);

class D;
```

After, B: as A, except that `public int P => 1⏎        ;`, `add => M()⏎            ;`, and `remove => M()⏎            ;` stay as written.

After, C: only `using System;`, `public abstract void M();`, and `record R(int X);` are joined; everything else stays as today.

Why A: a `;` alone on a line reads as an empty statement wherever it ends a declaration, the same cause for which a statement's and a field's `;` are already joined; B keeps the exception the RH5113 rule page states for an expression body ("allowed to wrap onto its own line"), which the formatter need not follow.

**8 · Formatter · a comment or a directive in front of such a `;`** (the issue's "Done when"; for every row question 7 joins)

| Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| `public abstract void M() // c⏎        ;` | unchanged | refused: `unsupported syntax: a comment in front of the ; of a declaration or a directive`; file unchanged | unchanged (join refused) | refused, as A |
| `public abstract void O() /* c */;` (one line) | unchanged | refused, as above | unchanged | refused |
| `using System // c⏎    ;` | unchanged | refused | unchanged | refused |
| `delegate void D() // c⏎    ;` (already joined without the comment) | unchanged | refused | unchanged | refused |
| `public abstract void N()⏎#if X⏎        ;⏎#else⏎        ;⏎#endif` | unchanged | unchanged: the join is refused across the directive and the `;` stays below it | unchanged | refused: `unsupported syntax: a comment or directive in front of the ; of a declaration or a directive` |

A comment in front of the `;` of a field or an event field is refused today already (a comment inside a variable declaration) and stays so under every option. Under A and C, every code fix that formats the declaration holding the comment — such as RH5113's fix on a delegate — is no longer offered on that code. Declared in this work.

Why A: it is the rule the maintainer chose for a statement's `;` — a comment in front of it is refused, while a conditional group that closes in front of the `;` stays supported, because the `;` must stand outside the group for both builds to compile.
Special cases it deletes: none that exist today; under A and C a comment never reaches the new joins, so they need no comment guard.

## Whole run

### Internal choices

- One change doc for all three issues (shared cause: a line break that leaves a token alone on its line, joined by the line-break phase), with one requirement per issue in `sdd/specs/formatter/line-breaks-joins.md`, and FMT-BREAK-009 widened or a new requirement beside it for #2108 depending on question 7. Alternative: three change docs.
- `else⏎if` is not treated as a neighbour of question 1: the `if` is a statement of its own, not a keyword of the `else`.

### Follow-up candidates

_None._ (The `extern alias Foo⏎;` placement of `;` at column 0 and the `extern⏎alias` placement of `alias` at column 0 are inside the run, rows 7b and 2c.)
